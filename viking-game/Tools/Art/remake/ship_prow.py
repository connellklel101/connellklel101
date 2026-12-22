"""The wolf's head: a signed-distance carving, brought down to a game mesh and baked. blender -b -t 8 -P ship_prow.py [-- nobake]
Writes WolfStem.obj (origin as before: ship point 0, 1.42, 5.966) and ShipProw*.png."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ship_lib import *; from ship_hull import post_part
import bk, time
from hound_sdf import *
AT = np.array([0, 1.42, 5.966]); VOX = .0025; t0 = time.time()
# ---- the neck, a swept bar that carries on from the stem: (z, y, half depth, half width)
NECK = [(7.23, 1.20, .1265, .0865), (7.235, 1.42, .128, .088), (7.235, 1.62, .131, .092), (7.205, 1.82, .137, .098), (7.155, 2.02, .146, .104), (7.125, 2.20, .150, .106), (7.15, 2.36, .13, .10)]
C, D0 = curve(NECK, 160); T_ = np.gradient(C[:, :2], axis=0); T_ /= np.linalg.norm(T_, axis=1, keepdims=True); O_ = np.stack([T_[:, 1], -T_[:, 0]], 1); LEN = D0[-1]
def neck_pt(v, phi, lift=0.):
    """v metres up from the collar; phi 0 front (throat) .. pi back (crest), on the x >= 0 side. Returns a Blender point."""
    c = [np.interp(v+.13, D0, C[:, i]) for i in range(4)]; o = [np.interp(v+.13, D0, O_[:, i]) for i in range(2)]; ca, sa = math.cos(phi), math.sin(phi); k = (abs(ca)**2.8+abs(sa)**2.8)**(-1/2.8)
    d = ca*k*c[2]; w = sa*k*c[3]; n = math.hypot(d, w); d *= 1+lift/n; w *= 1+lift/n; return at(w, c[0]+o[0]*d, c[1]+o[1]*d)
def neck_part():
    def f(P):
        x, y, z = P; f_ = -y; best = None
        for i in range(0, len(C)-1, 3):
            j = min(i+3, len(C)-1); a, b_ = C[i], C[j]; ab = b_[:2]-a[:2]; L = ab@ab; t = np.clip(((f_-a[0])*F(ab[0])+(z-a[1])*F(ab[1]))/F(L), 0, 1); o = np.array([ab[1], -ab[0]])/math.sqrt(L)
            q0 = f_-a[0]-t*F(ab[0]); q1 = z-a[1]-t*F(ab[1]); d = (q0*F(o[0])+q1*F(o[1])); e = np.abs(q0*F(o[1])-q1*F(o[0])); hd = F(a[2])+t*F(b_[2]-a[2]); hw = F(a[3])+t*F(b_[3]-a[3])
            hw = hw*(1-F(.22)*np.clip(d/hd, 0, 1)**2); k = ((np.abs(d)/hd)**F(2.8)+(np.abs(x)/hw)**F(2.8))**F(1/2.8); s_ = (k-1)*F(.9)*np.minimum(hd, hw); s_ = np.maximum(s_, e-F(.004)) ; best = s_ if best is None else np.minimum(best, s_)
        return best
    return f, np.array([-.13, -7.45, 1.20]), np.array([.13, -6.9, 2.42])
M = Model(); M.k = .03
M.add(neck_part(), tag='neck')
fwd = unit((0, -math.cos(math.radians(7)), -math.sin(math.radians(7)))); O0 = at(0, 7.225, 2.40); UP = np.cross(np.array([1., 0, 0]), fwd); UP = UP if UP[2] > 0 else -UP
H = lambda a, s, u: O0+fwd*a+np.array([1., 0, 0])*s+UP*u; AX = np.array([fwd, [1, 0, 0], UP]); SIDE = np.array([1., 0, 0])
E = lambda c, r: ell(H(*c), r, AX)
ch = lambda pts, r, flat=None: chain([H(*p) for p in pts], r, flat)
def smoothpts(p, n):
    p = np.asarray(p, float); k = np.linspace(0, 1, len(p)); q = np.linspace(0, 1, n); return np.stack([smooth_table(k, p[:, i], 400)[1][np.clip((q*399).astype(int), 0, 399)] for i in range(p.shape[1])], 1)
M.tag = 'head'
M.add(E((-.01, 0, .005), (.165, .112, .128)), k=.05)
M.add(E((-.10, 0, .0), (.13, .098, .13)), k=.05)                 # occiput, running into the crest
M.add(*ch([(.05, 0, .066), (.18, 0, .040), (.26, 0, .026), (.38, 0, .024), (.500, 0, .024)], (.076, .052, .046, .044, .042), (SIDE, .9)), k=.03)
for q in (.022, -.004): M.add(*ch([(.20, .034, q), (.34, .031, q-.002), (.475, .025, q-.002)], (.036, .031, .027)), k=.014)   # flat cheeks to the muzzle
M.add(*ch([(.10, .036, .0), (.28, .026, -.008), (.46, .016, -.008)], (.060, .046, .038)), k=.03)
M.add(E((.03, .070, -.050), (.115, .052, .088)), k=.035)          # jaw muscle
M.add(*ch([(-.01, .045, -.105), (.10, .042, -.142), (.25, .030, -.178), (.40, .012, -.200)], (.050, .040, .033, .030)), k=.025)
M.add(*ch([(.36, 0, -.205), (.425, 0, -.198)], (.026, .030)), k=.02)           # chin
M.cut(*ch([(.115, 0, -.090), (.26, 0, -.108), (.42, 0, -.118), (.56, 0, -.12)], (.026, .038, .044, .05), (SIDE, 2.2)), k=.008)
# lips: a carved cord round the mouth, turning up behind it in a scroll
lip = smoothpts([(.500, .022, -.030), (.44, .044, -.046), (.33, .058, -.056), (.20, .078, -.060), (.115, .098, -.068), (.085, .104, -.090), (.115, .092, -.114), (.21, .066, -.142), (.33, .044, -.164), (.43, .022, -.172)], 34)
M.add(*chain([H(*p) for p in lip], np.full(34, .0115)), k=.006)
M.add(E((.520, 0, .030), (.040, .037, .034)), k=.012, tag='nose')
M.cut(*ch([(.560, .015, .028), (.540, .030, .034), (.512, .038, .026)], (.0085, .0095, .005)), k=.004, tag='nose')
M.groove(*ch([(.560, 0, .035), (.558, 0, -.010), (.525, 0, -.040)], (.004, .004, .004)), k=.003)
# brows: heavy, low at the root of the nose and sweeping up into the ears
M.add(*chain([H(*p) for p in smoothpts([(.238, .020, .072), (.190, .048, .092), (.12, .084, .108), (.04, .108, .112), (-.045, .108, .125)], 14)], np.interp(np.arange(14), [0, 4, 9, 13], [.013, .023, .024, .012])), k=.012)
M.cut(E((.142, .090, .052), (.052, .030, .026)), k=.012)
EYE = H(.140, .068, .050)
M.add(ell(EYE, (.030,)*3), k=.003, tag='eye')
for u, bow in ((1, .0265), (-1, -.021)):
    M.add(*chain([H(.140+.052*math.cos(a), .083+.018*math.sin(a)-.012*max(0, math.cos(a)), .050+bow*math.sin(a)+.010*(-math.cos(a))) for a in np.linspace(0, math.pi, 11)], np.interp(np.arange(11), [0, 5, 10], [.004, .0075, .004])), k=.004)
M.groove(*ch([(.196, .062, .034), (.25, .054, .014), (.33, .050, -.006)], (.005, .005, .002)), k=.004)
# laid on the surface: snarl folds, a contour from nostril to cheek, the cord of the brow
def drop(p, lift=0.):
    p = np.asarray(p, float)
    for _ in range(12):
        d = M.at(p); e = .002; g = np.stack([M.at(p+e*a)-M.at(p-e*a) for a in np.eye(3)], 1); g /= np.maximum(np.linalg.norm(g, axis=1), 1e-9)[:, None]; p = p-g*np.clip(d, -.01, .01)[:, None]
    return p+g*lift
def laid(pts, r, n=11, lift=0., k=.004): q = drop(np.array([H(*p) for p in smoothpts(pts, n)]), lift); return chain(list(q), r if np.ndim(r) else np.full(n, r))
folds = [laid([(a+.030, .001, .09), (a+.014, .030, .078), (a-.014, .062, .036), (a-.040, .070, .004)], np.interp(np.arange(11), [0, 5, 10], [.0105, .0115, .003])) for a in (.235, .283, .331, .379, .427)]
cont = [laid([(.485, .05, .010), (.40, .07, -.020), (.28, .09, -.030), (.17, .12, -.022), (.085, .14, -.002)], np.interp(np.arange(16), [0, 8, 15], [.004, .0085, .006]), 16)]
for q in folds+cont: M.add(*q, k=.0035)
for g_ in ([(.225, .026, .102), (.180, .050, .124), (.115, .086, .140), (.040, .114, .142), (-.030, .116, .152)], [(.236, .036, .086), (.200, .062, .100), (.140, .100, .112), (.060, .130, .112)],
           [(.200, .000, .110), (.120, .000, .135), (.020, .000, .150)], [(.170, .014, .108), (.100, .026, .130), (.020, .040, .142), (-.030, .044, .146)], [(.130, .030, .118), (.080, .048, .130), (.020, .062, .136)]):
    M.groove(*laid(g_, np.interp(np.arange(13), [0, 3, 9, 12], [.002, .0052, .0052, .002]), 13), k=.003)      # cut lines on brow and forehead
# ears: broad, laid well back, hollowed, with a rolled edge
ear = [(-.030, .066, .090), (-.075, .092, .150), (-.135, .112, .205), (-.215, .122, .262)]; q = smoothpts(ear, 12); an_ = unit(np.array([.62, 0, 0])+fwd*.50+UP*.45)
M.add(*chain([H(*p) for p in q], np.interp(np.arange(12), [0, 4, 8, 11], [.052, .060, .040, .005]), (an_, .40)), k=.018)
M.cut(*chain([H(a+.016, s+.028, u+.014) for a, s, u in q[1:10]], np.interp(np.arange(9), [0, 3, 8], [.024, .036, .008]), (an_, .55)), k=.005)
# teeth and tongue
M.tag = 'teeth'
def tooth(a, s, u, h, r, lean=0.): M.add(*ch([(a, s, u), (a+lean*.4, s+.002, u+h*.55), (a-.006+lean, s, u+h)], (r, r*.72, .0025)), k=.003)
tooth(.452, .036, -.046, -.088, .0155, .010); tooth(.418, .026, -.172, .082, .0145, .012)
for s, a in ((.007, .505), (.021, .492)): tooth(a, s, -.034, -.030, .0085)
for s, a in ((.006, .442), (.017, .434)): tooth(a, s, -.172, .026, .0075)
for i, a in enumerate((.395, .350, .303, .254, .204, .160)):
    y = np.interp(a, [.12, .33, .44], [.076, .050, .040]); tooth(a, y, np.interp(a, [.12, .33, .44], [-.060, -.054, -.044]), -(.034+.008*(i % 3 == 1)), .0125)
    if a < .37: tooth(a+.020, y-.012, np.interp(a, [.12, .33, .44], [-.112, -.158, -.168]), .031+.006*(i % 2), .0115)
M.tag = 'tongue'; M.add(*ch([(.08, 0, -.110), (.20, 0, -.135), (.32, 0, -.140), (.40, 0, -.118), (.455, 0, -.112)], (.030, .028, .024, .018, .008), (SIDE, 1.5)), k=.006)
# nape: tufts that break the outline down the back of the neck
M.tag = 'tuft'
for p, r in (([(.00, 0, .115), (-.10, 0, .150), (-.20, 0, .150), (-.285, 0, .118)], .040), ([(-.09, 0, .07), (-.18, 0, .075), (-.25, 0, .045), (-.305, 0, -.012)], .040)):
    M.add(*chain([H(*x) for x in smoothpts(p, 9)], r*np.interp(np.arange(9), [0, 3, 8], [.9, 1, .10])), k=.012)
for v in (.80, .64, .49): M.add(*chain([neck_pt(v-x, math.pi-.001, l) for x, l in ((-.08, -.045), (.0, -.018), (.07, .004), (.13, .028), (.165, .050))], (.042, .040, .030, .016, .003)), k=.012)
# cheek whorl
th = np.linspace(.4, 5.0*math.pi, 46); rad = .048*(1-th/(5.0*math.pi)*.86); M.groove(*chain([H(.010+r*math.cos(a), .20, -.050+r*math.sin(a)) for a, r in zip(th, rad)], np.full(46, .0045)), k=.003, tag='x')
M.parts = [p for p in M.parts if p[5] != 'x']                     # the whorl is laid on as relief below, where it can follow the cheek

lo, hi = np.array([0, -7.83, 1.25]), np.array([.215, -6.86, 2.80]); G, lo = M.grid(VOX, lo, hi); X = (hi[0]-lo[0]); print('grid', G.shape, round(time.time()-t0, 1))
D2 = np.concatenate([G[:0:-1], G]); lo2 = np.array([-VOX*(G.shape[0]-1), lo[1], lo[2]]); P, Q = mesh_of(D2, lo2, VOX); print('dense', len(P), len(Q))
clear(); bk.start()
# ---- relief: ring-chain interlace on the neck, whorl on the cheek
co = P; f_ = -co[:, 1]; i = np.argmin((f_[:, None]-C[None, ::4, 0])**2+(co[:, 2][:, None]-C[None, ::4, 1])**2, 1)*4 if len(co) < 3e6 else None
q = np.stack([f_, co[:, 2]], 1)-C[i, :2]; dd = (q*O_[i]).sum(1)/C[i, 2]; along = D0[i]+(q*T_[i]).sum(1); sidew = np.abs(co[:, 0])/C[i, 3]
V3 = Volume(D2, lo2, VOX); nr = V3.n(co)
panel = np.clip((along-.165)/.012, 0, 1)*np.clip((.60-along)/.012, 0, 1)*np.clip((np.abs(nr[:, 0])-.62)/.16, 0, 1)
tags = {k: M.at(co*[1, 1, 1]*np.where(co[:, :1] < 0, [[-1, 1, 1]], [[1, 1, 1]]), (k,)) for k in ('tuft', 'teeth', 'tongue', 'eye', 'nose')}
# ---- mane: overlapping locks as relief round the neck, each an S that tapers to its tip; upper rows lie over lower ones
arc = np.arctan2(np.abs(co[:, 0]), dd*C[i, 2])/np.pi; arc = np.where(dd*C[i, 2] >= 0, arc, arc)*.42; mane = np.zeros(len(co)); mgroove = np.zeros(len(co)); mid_ = np.full(len(co), -1.)
loc = (np.abs(co*[1, 0, 0])+co*[0, 1, 1]-O0)@AX.T; behind = np.clip((-.015-loc[:, 0]-.55*np.clip(loc[:, 2], -.2, 0)-.10*np.clip(-loc[:, 2]-.13, 0, .1)*0)/.03, 0, 1)*np.clip((.115-loc[:, 2])/.03, 0, 1); behind = np.where(loc[:, 2] < -.20, 1, behind)
for row, (v0, n) in enumerate(((.80, 5), (.92, 5), (1.04, 5), (1.16, 5))):
    for k_ in range(-1, n+1):
        c0 = (k_+.5+.5*(row % 2))/n*.42; ln = .245+.02*math.sin(row*5+k_*3); k = (v0-along)/ln; ok = (k > 0) & (k < 1); kk = np.clip(k, 0, 1); wv = 1 if row % 2 else -1
        w = .062*np.clip(kk/.22, 0, 1)**.5*np.clip(1-kk, 0, 1)**.62+1e-5; q = (arc-c0-wv*(.020*np.sin(kk*4.4)+.018*kk**3))/w; ins = ok & (np.abs(q) < 1)
        h = (.0035+.0125*kk**.7)*np.clip(1-np.abs(q)**3.2, 0, 1)**.5; g = np.exp(-((np.abs(q)-.38)/.085)**2)+.8*np.exp(-(q/.07)**2)*(kk > .12); take = ins & (h > mane); mane = np.where(take, h, mane); mgroove = np.where(take, g, mgroove); mid_ = np.where(take, row*9+k_, mid_)
mane *= behind; mgroove *= behind; free = np.clip((.004-mane)/.004, 0, 1)*np.clip((tags['tuft']-.004)/.006, 0, 1); panel *= free
hh = braid(along, dd/.86); frame = np.clip((np.abs(dd)-.80)/.03, 0, 1); hh = np.where(np.abs(dd) > .80, frame*(1-.5*np.exp(-((np.abs(dd)-.90)/.02)**2)), hh)
band = np.exp(-((along-.172)/.007)**2)+np.exp(-((along-.60)/.007)**2)*free; depth = -.0085*(1-hh)*panel+mane-.0030*mgroove*np.clip(mane/.006, 0, 1)
r = np.hypot(loc[:, 0]-.012, loc[:, 2]+.052); an = np.arctan2(loc[:, 2]+.052, loc[:, 0]-.012); ph = (an/(2*np.pi)+r/.017) % 1
onc = np.clip((np.abs(nr[:, 0])-.55)/.2, 0, 1)*np.clip((.052-r)/.006, 0, 1)*(np.abs(co[:, 0]) > .06); depth -= onc*.0045*np.exp(-((ph-.5)/.17)**2)
gx = np.where((along < LEN-.18)[:, None], np.stack([along, dd*.12, co[:, 0]], 1), np.stack([loc[:, 0]+LEN, loc[:, 2], co[:, 0]], 1))
rough = fbm(co*np.array([55, 55, 55]), 3, seed=4); tool = np.clip(fbm(gx*np.array([16., 60, 60]), 2, seed=9), -1, 1); split = fbm(gx*np.array([5., 95, 95]), 2, seed=31)
crack = np.clip(1-np.abs(split)/.035, 0, 1)*np.clip(fbm(gx*np.array([3., 14, 14]), 2, seed=5)*3-.55, 0, 1)*(tags['teeth'] > .004)*(tags['eye'] > .004)
depth += .0007*tool+.00035*rough-.0032*crack
co = co+nr*depth[:, None]
me = bpy.data.meshes.new('hi'); me.from_pydata(co.tolist(), [], Q.tolist()); me.shade_smooth(); hi_ = bpy.data.objects.new('hi', me); bpy.context.scene.collection.objects.link(hi_); me.update()
no = np.empty(len(co)*3, 'f'); me.vertex_normals.foreach_get('vector', no); no = no.reshape(-1, 3); ed = np.empty(len(me.edges)*2, 'i'); me.edges.foreach_get('vertices', ed); ed = ed.reshape(-1, 2)
def convex(blur):
    a, b = ed.T; d = co[b]-co[a]; d /= np.maximum(np.linalg.norm(d, axis=1), 1e-9)[:, None]; n = np.maximum(np.bincount(ed.ravel(), minlength=len(co)), 1)
    s = np.stack([np.bincount(a, d[:, k], len(co))-np.bincount(b, d[:, k], len(co)) for k in range(3)], 1); c = -(no*(s/n[:, None])).sum(1)
    for _ in range(blur): c = .4*c+.6*(np.bincount(a, c[b], len(co))+np.bincount(b, c[a], len(co)))/n
    return c
cv = convex(2); wide = convex(14); s1, s2 = np.percentile(np.abs(cv), 92), np.percentile(np.abs(wide), 92); edge = np.clip(cv/s1, 0, 1); pit = np.clip(-cv/s1, 0, 1); deep = np.clip(-wide/s2, 0, 1); high = np.clip(wide/s2, 0, 1)
rad = np.hypot(gx[:, 1]+.05+.010*vnoise(gx*[2., 9, 9], 3), gx[:, 2]+.02+.010*vnoise(gx*[2., 9, 9], 8))/.0062; ring = rad-np.floor(rad); late = np.where(ring < .72, ring/.72*.5, 1-(ring-.72)/.28)
mixv = lambda a, b, t: a+(np.asarray(b)-a)*np.clip(t, 0, 1)[:, None]
col = np.tile([.300, .205, .125], (len(co), 1)).astype(float); col *= (1-.30*late)[:, None]*(1+.16*fbm(gx*[4., 30, 30], 3, seed=2))[:, None]
grey = np.clip(.5+.9*fbm(co*7, 3, seed=6)+.35*no[:, 2], 0, 1)*.55; col = mixv(col, [.33, .29, .245], grey)      # sea-bleached
bg = np.maximum(panel*(1-hh)**1.5, .7*mgroove*np.clip(mane/.006, 0, 1)); col *= (1+.13*np.sin(mid_*2.4))[:, None]; col = mixv(col, [.052, .040, .032], np.clip(deep*.75+pit*.35+bg*.85, 0, .93)); col = mixv(col, [.47, .375, .26], np.clip(edge*.42+high*.20, 0, .6))
red = np.clip(panel*(hh > .5)*np.clip(.55+1.6*fbm(co*30, 3, seed=12), 0, 1), 0, 1); col = mixv(col, [.29, .062, .040], red*.60*(1-edge*.7))                    # what is left of the paint
for k, c0, w in (('teeth', (.60, .54, .42), .9), ('tongue', (.30, .065, .045), .85), ('nose', (.045, .038, .034), .85)): on = np.clip(1-(tags[k]-.0005)/.0025, 0, 1); wear = np.clip(.72+1.1*fbm(co*45, 3, seed=14), .25, 1); col = mixv(col, np.array(c0), on*w*wear); 
teeth = np.clip(1-(tags['teeth']-.0005)/.0025, 0, 1); col = mixv(col, [.16, .11, .07], teeth*np.clip(pit+deep*.6, 0, 1)*.7)
inmouth = np.clip(1-np.hypot((loc[:, 0]-.26)/.24, (loc[:, 2]+.108)/.055), 0, 1)*(teeth < .5)*(tags['tongue'] > .002); col = mixv(col, [.10, .028, .022], np.clip(inmouth*3, 0, .8))
col = mixv(col, [.015, .012, .010], crack*.9); salt = np.clip(fbm(co*[14., 14, 9], 4, seed=18)*2.4-.55, 0, 1)*np.clip((2.2-co[:, 2])/1.0, .1, 1); col = mixv(col, [.50, .49, .46], salt*.30)
col = mixv(col, [.17, .105, .062], .30*(1-teeth)); col *= (.60+.26*np.clip(1-(tags['teeth']-.0005)/.0025, 0, 1))[:, None]          # sits with the tarred hull
col = mixv(col, [.075, .044, .027], .45*np.clip((.75-along)/.6, 0, 1))          # tar creeps up from the stem
rgh = np.clip(.70-.16*edge-.05*high+.10*deep+.05*rough-.22*teeth-.30*np.clip(1-(tags['nose'])/.003, 0, 1), .25, .95)
for n_, v_ in (('rgh', rgh),): me.attributes.new(n_, 'FLOAT', 'POINT').data.foreach_set('value', v_.astype('f'))
me.attributes.new('col', 'FLOAT_VECTOR', 'POINT').data.foreach_set('vector', col.astype('f').ravel()); me.attributes.new('gx', 'FLOAT_VECTOR', 'POINT').data.foreach_set('vector', gx.astype('f').ravel())
m = bpy.data.materials.new('hi'); me.materials.append(m); t = m.node_tree; bs = t.nodes['Principled BSDF']; NN = t.nodes.new; L_ = t.links.new
at_ = {k: NN('ShaderNodeAttribute') for k in ('col', 'gx', 'rgh')}; [setattr(v, 'attribute_name', k) for k, v in at_.items()]
mp = NN('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (14, 420, 420); L_(at_['gx'].outputs[1], mp.inputs[0]); nz = NN('ShaderNodeTexNoise'); nz.inputs['Scale'].default_value = 1; nz.inputs['Detail'].default_value = 3; L_(mp.outputs[0], nz.inputs[0])
mr = NN('ShaderNodeMapRange'); [setattr(mr.inputs[i], 'default_value', v) for i, v in ((1, .3), (2, .7), (3, .60), (4, 1.32))]; L_(nz.outputs[0], mr.inputs[0]); mu = NN('ShaderNodeVectorMath'); mu.operation = 'SCALE'; L_(at_['col'].outputs[1], mu.inputs[0]); L_(mr.outputs[0], mu.inputs[3]); L_(mu.outputs[0], bs.inputs['Base Color'])
L_(at_['rgh'].outputs[2], bs.inputs['Roughness']); bp = NN('ShaderNodeBump'); bp.inputs['Strength'].default_value = 1; bp.inputs['Distance'].default_value = .0006; L_(nz.outputs[0], bp.inputs['Height']); L_(bp.outputs[0], bs.inputs['Normal'])
print('painted', round(time.time()-t0, 1))
# ---- game mesh
low = hi_.copy(); low.data = me.copy(); low.name = 'low'; bpy.context.scene.collection.objects.link(low); low.data.materials.clear()
import bmesh; bm = bmesh.new(); bm.from_mesh(low.data); bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z < 1.285], context='VERTS'); bm.to_mesh(low.data); bm.free()
bk.apply(low, 'DECIMATE', ratio=34500/(2*len(Q)), use_collapse_triangulate=True); print('low', tris(low), round(time.time()-t0, 1))
bk.only(low); low.data.shade_smooth(); low.data.uv_layers.new(name='UVMap')
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(62), island_margin=.004, area_weight=.3); bpy.ops.uv.average_islands_scale(); bpy.ops.uv.pack_islands(rotate=True, margin_method='FRACTION', margin=.0035, shape_method='AABB'); bpy.ops.object.mode_set(mode='OBJECT'); print('uv', round(time.time()-t0, 1))
if 'nobake' not in sys.argv:
    S = 2048; s = bpy.context.scene; ims = {}
    for k, kind in (('n', 'NORMAL'), ('ao', 'AO')): ims[k] = bk.new_image(k, S); bk.bake(low, hi_, ims[k], kind, cage=.005, samples=1 if k == 'n' else 48, margin=12)
    for k, sock in (('c', 'Base Color'), ('r', 'Roughness')): ims[k] = bk.new_image(k, S, deep=True); bk.bake_channel(low, hi_, ims[k], sock, cage=.005, margin=12)
    c = bk.pixels(ims['c'])[:, :3]; a = bk.pixels(ims['ao'])[:, 0]; rr = bk.pixels(ims['r'])[:, 0]; c = np.clip(c*(.55+.45*a[:, None]), 0, 1); srgb = np.where(c < .0031308, c*12.92, 1.055*np.maximum(c, 1e-9)**(1/2.4)-.055)
    def save(name, px): im = bpy.data.images.new(name, S, S, alpha=px.shape[1] == 4, is_data=True); im.alpha_mode = 'CHANNEL_PACKED'; im.pixels.foreach_set(np.concatenate([px, np.ones((len(px), 4-px.shape[1]))], 1).astype('f').ravel()); bk.save_png(im, FINAL+name+'.png')
    save('ShipProw', srgb); save('ShipProw_Finish', np.stack([0*a, a, 0*a, 1-rr], 1)); bk.save_png(ims['n'], FINAL+'ShipProw_Normal.png'); print('baked', round(time.time()-t0, 1))
# ---- put the stem together: lower stem, carving, eyes, collar
b = Build('WolfStem', ['Oak', 'Tar', 'Brass', 'Carved']); post_part(b, 'bow', 'Oak', (0, 1))
co, d_ = curve(NECK, 160); 
for y, r_ in ((1.30, 1.075), (1.345, 1.075)):                      # two bronze straps over the joint of stem and neck
    k = np.interp(y, C[:, 1], np.arange(160)); c = np.array([np.interp(k, np.arange(160), C[:, i]) for i in range(4)]); a = np.linspace(0, 2*np.pi, 33); ca, sa = np.cos(a), np.sin(a); kk = (np.abs(ca)**3+np.abs(sa)**3)**(-1/3)
    ring = [np.stack([sa*kk*(c[3]+o)*(1-.22*np.clip(ca*kk, 0, 1)**2), y+dy+0*a, c[0]+ca*kk*(c[2]+o)], 1) for dy, o in ((-.016, -.004), (-.016, .008), (-.008, .012), (.008, .012), (.016, .008), (.016, -.004))]
    b.grid(np.stack(ring), np.stack(np.broadcast_arrays(a[None]*.1, np.arange(6)[:, None]*.02), -1), 'Brass', flip=True)
    p = np.stack(ring)[2:4].mean(0)[:-1:2]; b.dome(p, (p-[0, y, c[0]])*[1, 0, 1], .0065, 'Brass', 6, .6)
e = EYE; ee = np.array([e[0], e[2], -e[1]])                        # Blender -> ship
fw = np.array([.80, .10, .59])
for s_ in (-1, 1):
    n = fw*[s_, 1, 1]/np.linalg.norm(fw); c = ee*[s_, 1, 1]; g = np.linspace(0, .62, 7)*math.pi; a = np.linspace(0, 2*np.pi, 17); u = np.cross(n, (0, 1, 0)); u /= np.linalg.norm(u); w = np.cross(n, u); R = .0312
    ball = c+R*(np.cos(g)[:, None, None]*n+np.sin(g)[:, None, None]*(np.cos(a)[None, :, None]*u+np.sin(a)[None, :, None]*w)); b.grid(ball, np.stack(np.broadcast_arrays(a[None]*.05, g[:, None]*.05), -1), 'Brass', flip=False)
    b.dome([c+n*(R-.0012)], n, .0115, 'Tar', 12, .28)
o = b.object(30)
bm = bmesh.new(); bm.from_mesh(o.data); lay = bm.loops.layers.uv.active; tm = bmesh.new(); tm.from_mesh(low.data); tl = tm.loops.layers.uv.active; vs = [bm.verts.new(v.co) for v in tm.verts]; tm.faces.ensure_lookup_table()
for f in tm.faces:
    try: g = bm.faces.new([vs[v.index] for v in f.verts])
    except ValueError: continue                                   # decimation can leave a doubled sliver
    g.material_index = 3; g.smooth = True
    for x, y in zip(g.loops, f.loops): x[lay].uv = y[tl].uv
bm.to_mesh(o.data); bm.free(); o.data.transform(__import__('mathutils').Matrix.Translation((0, AT[2], -AT[1]))); export(o); print('done', round(time.time()-t0, 1))
