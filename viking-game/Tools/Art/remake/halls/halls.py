"""The halls and farms outside the king's town, on the town's own shop (../town). Footprints are those of the levels' boxes: walls on x=+-w/2, z=+-d/2.
Haldwick: Saxon oak and daub, blue and gilt boars. Sigtrygg: tarred Danish staves, hogback roofs, red dragon gables. Mercia: plain daub farms."""
import sys, os; sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'town'))
from hall import *
from mathutils.geometry import tessellate_polygon
from mathutils import Vector

def band(s, p, q, w, up, out, row=0, at=0., lift=.012, mat='Carved', **k):
    p, q = np.asarray(p, float), np.asarray(q, float)
    if np.dot(np.cross(q-p, up), out) < 0: p, q = q, p
    s.strip(p, q, w, up, row, at, lift, mat, **k)
def cutout(s, pts, o, x, y, t, mat='Gilt', tone=.6, bevel=.02, k=1., **paint):
    """A figure sawn from a board: outline pts (metres, times k) in the plane x,y at o; t thick; its edges eased."""
    p = np.array(pts, float)*k; o, x, y = np.asarray(o, float), unit(x), unit(y); z = np.cross(x, y); area = np.sum(p[:, 0]*np.roll(p[:, 1], -1)-np.roll(p[:, 0], -1)*p[:, 1])
    if area < 0: p = p[::-1]
    e = np.roll(p, -1, 0)-np.roll(p, 1, 0); n = unit(np.stack([e[:, 1], -e[:, 0]], 1)); inn = p-n*bevel*k; tri = tessellate_polygon([[Vector((a, b, 0)) for a, b in p]]); at = lambda q, h: o+x*q[..., :1]+y*q[..., 1:]+z*h
    for g in (1, -1):
        for a in tri:
            a = list(a); q = inn[a]; f = np.cross(q[1]-q[0], q[2]-q[0]) > 0; a = a if f == (g > 0) else a[::-1]; q = inn[a+[a[2]]]; s.quads(at(q, g*t/2)[None], np.broadcast_to(z*g, (4, 3)), (q*1.7)[None], mat, tone=tone, **paint)
    j = np.roll(np.arange(len(p)), -1); N3 = x*n[:, :1]+y*n[:, 1:]; h0 = t/2-bevel*k*.8; L = np.r_[0, np.cumsum(np.linalg.norm(np.roll(p, -1, 0)-p, axis=1))]
    for a, ha, b, hb, na, nb in ((p, -h0, p, h0, 0, 0), (p, h0, inn, t/2, .3, .9), (inn, -t/2, p, -h0, -.9, -.3)):
        P = np.stack([at(a, ha), at(a[j], ha), at(b[j], hb), at(b, hb)], 1); Q = np.stack([N3+z*na, N3[j]+z*na, N3[j]+z*nb, N3+z*nb], 1); s.quads(P, unit(Q), np.stack([np.stack([L[:-1], 0*L[1:]+ha], 1), np.stack([L[1:], 0*L[1:]+ha], 1), np.stack([L[1:], 0*L[1:]+hb], 1), np.stack([L[:-1], 0*L[1:]+hb], 1)], 1), mat, tone=tone, **paint)
BOAR = [(-.98, .30), (-1.02, .22), (-.90, .13), (-.76, .08), (-.62, .02), (-.52, -.06), (-.50, -.22), (-.56, -.42), (-.44, -.44), (-.34, -.26), (-.24, -.12), (.10, -.10), (.34, -.12), (.42, -.24), (.38, -.42), (.50, -.44), (.60, -.24), (.70, -.02), (.80, .20), (.92, .28), (.88, .36), (.76, .32), (.66, .46), (.50, .55), (.38, .50), (.26, .62), (.14, .54), (.02, .68), (-.10, .58), (-.24, .72), (-.36, .60), (-.50, .66), (-.56, .52), (-.66, .58), (-.70, .44), (-.84, .38)]
def boar(s, o, x, k=1., t=.06, mat='Gilt'):
    """The boar of Haldwick, snout towards -x, with its tusk, eye and a coil on the shoulder."""
    o = np.asarray(o, float); x = unit(x); z = np.cross(x, UP); cutout(s, BOAR, o, x, UP, t, mat, k=k)
    if s.q == 0:
        for g in (-1, 1):
            q = lambda a, b, c=0: o+x*a*k+UP*b*k+z*g*(t/2+c); s.pole([q(-.90, .17, .01), q(-.95, .27, .02), q(-.90, .36, .012)], .024*k, .006*k, 'Daub', k=6, tone=.9); s.ball(q(-.70, .33, .004), .032*k, 'Iron', 8); a = np.linspace(0, 1, 16)
            for cx, cy, r in ((-.40, .26, .17), (.50, .20, .14)): s.pole([q(cx+r*(1-.75*b)*np.cos(b*9), cy+r*(1-.75*b)*np.sin(b*9), .004) for b in a], .020*k, .012*k, mat, k=5, tone=.95)
DRAGON = [(-.13, -.6), (-.14, -.1), (-.17, .25), (-.13, .55), (.0, .80), (.16, .93), (.12, 1.08), (.22, 1.02), (.30, 1.14), (.36, 1.00), (.52, 1.00), (.72, .93), (.86, .97), (.90, .87), (.80, .80), (.62, .80), (.76, .70), (.80, .60), (.66, .64), (.48, .70), (.36, .66), (.24, .52), (.17, .30), (.15, .0), (.14, -.6)]
def dragon(s, o, x, k=1., t=.13, mat='Tar'):
    """A gable dragon: neck, open jaws, a crest; looks along x."""
    o = np.asarray(o, float); x = unit(x); z = np.cross(x, UP); cutout(s, DRAGON, o, x, UP, t, mat, k=k, bevel=.035)
    if s.q == 0:
        for g in (-1, 1):
            q = lambda a, b, c=0: o+x*a*k+UP*b*k+z*g*(t/2+c); s.ball(q(.40, .90, .0), .045*k, 'Gilt', 8); a = np.linspace(0, 1, 14); s.pole([q(.20+.10*(1-.7*b)*np.cos(b*8), .82+.10*(1-.7*b)*np.sin(b*8), .006) for b in a], .018*k, .010*k, 'Red', k=5, tone=.7)
            for y in np.linspace(-.35, .5, 6): s.pole([q(-.12, y, .0), q(.0, y+.07, .008), q(.13, y, .0)], .012*k, .012*k, 'Red', k=5, tone=.7)
        for i in range(4): s.pole([o+x*(.60+i*.07)*k+UP*.80*k, o+x*(.61+i*.07)*k+UP*.745*k], .014*k, .003*k, 'Daub', k=5, tone=.9)

# ---- walls that take openings: (t0, t1, y0, y1) along the wall
def framed(u, h, holes=(), gap=1.7, y0=.24, mid=1.25, key=0, post=.22, oak='OakGrey', sill=True, rail=None, plain=False, soot=None):
    """Oak posts and daub, braces bent as they grew."""
    s = u.s; hs = sorted(holes); n = max(1, round(u.L/gap)); xs = [x for x in np.linspace(0, u.L, n+1) if not any(a-.35 < x < b+.35 for a, b, *_ in hs)]+[x for a, b, *_ in hs for x in (a-post*.4, b+post*.4)]; xs = sorted(set([0., u.L]+[float(min(max(x, 0), u.L)) for x in xs])); g = rng('frame', key)
    if sill:
        x = -.06
        for a, b, lo, hi in [q for q in hs if q[2] < .2]+[(u.L+.06, 0, 0, 0)]:
            if a-x > .15: n0 = mark(s); s.board(u.at(x, y0-.05, .02), u.at(a, y0-.05, .02), .26, .28, UP, oak, ch=.025, tone=.38, seg=max(1, int((a-x)/1.3))); grime(s, n0, None, .4)
            x = b
    for i, x in enumerate(xs): x = min(max(x, .10), u.L-.10); foot = 0 if any(q[2] < .2 and abs(x-e) < .3 for q in hs for e in q[:2]) else y0; n0 = mark(s); s.board(u.at(x, foot, .035), u.at(x, h, .035), post, .25, u.d, oak, ch=.022, tone=.36, seed=(key, i)); grime(s, n0, soot)
    s.board(u.at(-.1, h-.03, .05), u.at(u.L+.1, h-.03, .05), .25, .28, UP, oak, ch=.024, tone=.42, seg=max(2, int(u.L/1.6)))
    for i, (a, b) in enumerate(zip(xs, xs[1:])):
        a_, b_ = a+post*.42, b-post*.42; c = (a+b)/2
        if b_-a_ < .08: continue
        q = [k for k in hs if k[0] <= c <= k[1]]
        if q:
            if q[0][2] > .3: panel(u, a_, b_, y0+.05, q[0][2]+.03, -.02, key=hash_(key, i, 1), soot=soot)
            if q[0][3] < h-.2: panel(u, a_, b_, q[0][3]-.03, h-.1, -.02, .01, key=hash_(key, i, 2), soot=soot)
            continue
        panel(u, a_, b_, y0+.05, h-.1, -.02, key=hash_(key, i), uvo=g.random()*3, soot=soot)
        if plain or b_-a_ < .7: continue
        sty = 0 if i % 2 else 1
        if sty == 0: s.board(u.at(a_-.05, mid, .05), u.at(b_+.05, mid, .05), .17, .12, UP, oak, tone=.45)
        else: f = 1 if c < u.L/2 else -1; p0, p1 = (a_, b_) if f > 0 else (b_, a_); s.board(u.at(p0, y0+.12, .05), u.at(p1, h-.35, .05), .19, .10, u.d, oak, tone=.4, bow=u.d*(-.18*f)+UP*.10)
def gable(u, r, h, style, key=0, oak='OakGrey', soot=True, struts=True):
    """The triangle over an end wall, up under the thatch."""
    s = u.s; w = u.L; rake = lambda t: h+.04+np.minimum(t, w-t)*r.tan; u.top = rake; so = (lambda P: .65*np.exp(-((r.ridge-.7-P[..., 1])/.9)**2)*np.exp(-(((P-u.at(w/2, 0))@u.d)/1.3)**2)+.18*np.clip((P[..., 1]-h-.8)/3, 0, 1)) if soot else None
    if style == 'stave': b = Wall(s, u.a, u.b, u.out, rake); staves(b, .30, .08, .02, h-.02, mat=oak, key=(key, 'g'), soot=so)
    else: panel(u, .05, w-.05, h+.08, lambda t: np.maximum(rake(t), h+.1), -.03, .0, soot=so, key=21+hash_(key) % 50, uvo=1.3, mat='Stone' if style == 'rubble' else 'Daub', cell=.24 if style != 'rubble' else .4)
    if not struts: return
    top = r.ridge-.42; ys = [h+(top-h)*k for k in ((.42,) if w < 9 else (.36, .68))]; s.board(u.at(w/2, h+.1, .03), u.at(w/2, top, .03), .22, .2, u.d, oak, tone=.35, soot=.2)
    for y in ys: x = (y-h)/r.tan; s.board(u.at(x-.1, y, .06), u.at(w-x+.1, y, .06), .20, .16, UP, oak, tone=.42, soot=.1, seg=max(1, int(w/3)))
    for f in (-1, 1):
        x = (ys[0]-h)/r.tan; s.board(u.at(w/2+f*(w/2-x*.55), h+.10, .045), u.at(w/2+f*w*.12, ys[0]-.05, .045), .18, .11, u.d, oak, tone=.4, bow=u.d*f*.16+UP*.10); s.board(u.at(w/2+f*(w/2+.02), h-.10, .06), u.at(w/2, top, .06), .22, .13, u.d, oak, tone=.4, seg=4)
        if w > 9: n = 3; [s.board(u.at(w/2+f*w*.5*k, h+.1, .035), u.at(w/2+f*w*.5*k, min(ys[0], h+(w/2-w*.5*k)*r.tan-.1), .035), .17, .12, u.d, oak, tone=.38) for k in (.34, .62)]
def barges(s, r, ends=(-1, 1), wide=.26, mat='OakGrey', horn='', carve=None, carved='Carved', k=1.):
    """Boards down the gable's edge, crossed at the top; horn: 'boar', 'dragon' or plain tips."""
    for f in (-1, 1):
        for sz in ends:
            e = sz*(r.Z+.05); run = .46*k; a, b = V(f*(r.X+.03), r.eave-.24, e+f*.02), V(-f*run, r.ridge+run*r.tan-.22, e+f*.02); n0 = mark(s); s.board(a, b, wide, .07, UP, mat, ch=.012, tone=.5, seg=max(4, int(r.X/1.1))); d = unit(b-a); up = unit(UP-d*np.dot(UP, d))
            if carve is not None and s.q < 2: band(s, a+d*.25, b-d*run*1.5, wide*.74, up, V(0, 0, sz), carve, .2, .035+f*sz*.0+.012, carved)
            if horn == 'dragon': dragon(s, b+d*.10+UP*(.40*k), V(-f, 0, 0), .95*k, .11, mat)
            elif horn == 'boar': beasthead(s, b-d*.05, V(-f*1., .15, 0), 2.1*k, 'Gilt', .55)
            elif s.q == 0 and horn != 'none': s.board(b-d*.05, b+d*.02+V(-f*.10, .28, 0)*k, wide*.8, .055, X, mat, taper=.35, tone=.5)
def rafters(s, w, d, h, r, mat='OakGrey', gap=1.1):
    if s.q > 1: return
    for f in (-1, 1):
        for z in np.linspace(-d/2, d/2, max(3, int(d/gap))): s.board(V(f*(w/2-.1), h+.02, z), V(f*(r.X-.10), h+.02-r.over*r.tan, z), .10, .12, Z, mat, tone=.35)
def ridgeboards(s, r, mat='OakGrey'):
    n = max(1, int(r.Z*2/1.1)) if s.q < 2 else 1; zs = np.linspace(-r.Z, r.Z, n+1); y = lambda z: r.top(np.array(.1), np.array(z), 0)[0]
    for a, b in zip(zs, zs[1:]):
        for f in (-1, 1): s.board(V(f*.11, float(y(a))+.03, a), V(f*.11, float(y(b))+.03, b), .28, .045, unit(V(f, -r.tan, 0)), mat, ch=.006, ends=s.q == 0, moss=.35)
def lit(u, c, y, wd, ht, o=.1):
    """What shows in an unshuttered window at night."""
    s = u.s; p = [u.at(c-wd/2, y, o-.075), u.at(c+wd/2, y, o-.075), u.at(c+wd/2, y+ht, o-.075), u.at(c-wd/2, y+ht, o-.075)]; p = p if np.dot(np.cross(p[1]-p[0], p[3]-p[0]), u.out) > 0 else p[::-1]; s.quads(np.array(p)[None], np.broadcast_to(u.out, (4, 3)), np.array([[[0, 0], [1, 0], [1, 1], [0, 1]]], float), 'Glow', tone=.5)

def build(q, w, d, h, wall='daub', roof='Thatch', tan=.88, doors=(), wins=(), oak='OakGrey', hip=(0, 0), sag=.07, moss=.5, thick=None, over=.6, verge=.6, seed=0, gap=1.7, horn='', carve=None, carved='Carved', wide=.24, row=None, barge=True, barges_mat=None, mid=1.25):
    """One house. doors: (side, along, width, height); wins: (side, along, sill, width, height, open 0/1). 'along' is x for front/back, z for left/right."""
    s = Shop(q); W = shell(s, w, d, h); thick = thick or (.30 if roof == 'Thatch' else .13); r = Roof(w, d, h, seed=seed, tan=tan, hip=hip, over=over, verge=verge, thick=thick, sag=sag); r.build(s, roof, moss=moss, roll=roof == 'Thatch')
    t_of = dict(front=lambda x: x+w/2, back=lambda x: w/2-x, right=lambda z: z+d/2, left=lambda z: d/2-z)
    for k, u in W.items():
        end = k in ('front', 'back'); ds = [(t_of[k](c), a, b) for kk, c, a, b in doors if kk == k]; ws = [(t_of[k](c), y, a, b, o) for kk, c, y, a, b, o in wins if kk == k]; holes = [(c-a/2-.19, c+a/2+.19, 0, b+.22) for c, a, b in ds]+[(c-a/2-.10, c+a/2+.10, y-.08, y+b+.10) for c, y, a, b, o in ws]
        if wall == 'daub': framed(u, h, holes, gap, key=(seed, k), oak=oak, mid=mid)
        elif wall == 'stave':
            staves(u, .30, .09, .03, .16, holes, mat=oak, key=(seed, k), moss=.2); x = -.08
            for a, b, lo, hi in sorted([q_ for q_ in holes if q_[2] == 0])+[(u.L+.08, 0, 0, 0)]:
                if a-x > .1: n0 = mark(s); s.board(u.at(x, .13, .04), u.at(a, .13, .04), .27, .28, UP, oak, ch=.03, tone=.36, seg=max(1, int((a-x)/1.4))); grime(s, n0, None, .4)
                x = b
            s.board(u.at(-.15, h-.03, .05), u.at(u.L+.15, h-.03, .05), .26, .28, UP, oak, ch=.022, tone=.42, seg=max(2, int(u.L/1.6)))
            for x in np.linspace(.07, u.L-.07, max(2, round(u.L/2.6)+1)):
                if not any(a-.1 < x < b+.1 for a, b, *_ in holes): n0 = mark(s); s.board(u.at(x, 0, .06), u.at(x, h, .06), .26, .28, u.d, oak, ch=.03, tone=.36, seed=(k, x)); grime(s, n0, None, .3)
        else:
            stone(u, 0, u.L, 0, h, key=(seed, k), skip=holes, quoins=True)
            if end: s.board(u.at(-.05, h+.06, .02), u.at(u.L+.05, h+.06, .02), .26, .22, UP, oak, ch=.02, tone=.42, seg=4)
        if end and hip[0 if k == 'front' else 1] == 0: gable(u, r, h, {'daub': 'daub', 'stave': 'stave'}.get(wall, 'rubble'), (seed, k), oak, struts=wall != 'rubble')
        elif end:
            i = 0 if k == 'front' else 1; lid = r.ridge-hip[i]+r.verge*r.hiptan-r.thick*1.5; g = Wall(s, u.a, u.b, u.out, lambda t: np.minimum(h+.04+np.minimum(t, w-t)*tan, lid)); u.top = g.top
            if wall == 'stave': staves(g, .30, .08, .02, h-.02, mat=oak, key=(seed, k, 'g'))
            else: panel(u, .05, w-.05, h+.08, lambda t: np.maximum(g.top(t), h+.1), -.03, 0, key=33)
        for i, (c, a, b) in enumerate(ds): door(u, c, a, b, .2 if wall != 'stave' else .22, key=(seed, k, i), row=row)
        for i, (c, y, a, b, o) in enumerate(ws):
            window(u, c, y, a, b, .10, (seed, k, i), open=1.9 if o else 0)
            if o: lit(u, c, y, a, b)
    if roof == 'Thatch': rafters(s, w, d, h, r, oak)
    else: ridgeboards(s, r, oak)
    if barge: barges(s, r, [e for e, z in ((-1, hip[0]), (1, hip[1])) if not z], wide, barges_mat or oak, horn, carve, carved)
    return s, W, r

# ================================================================== Haldwick
def weave(s, a, d, out, W, Hh, uv, key=0):
    """A length of the boar hanging on its rod; uv = (u0, v0, u1, v1) of the tapestry."""
    n, m = ((26, 10), (10, 3), (3, 1))[s.q]; g = rng('weave', key); U, K = np.meshgrid(np.linspace(0, 1, n+1), np.linspace(0, 1, m+1), indexing='ij'); ph = g.random(3)*6; fold = np.sin(U*2*np.pi*4.3+ph[0]+.5*np.sin(U*8+ph[1])); P = np.asarray(a, float)+d*(U*W)[..., None]-UP*(.07+K*Hh+.02*np.sin(U*np.pi*6)**2*(1-K))[..., None]+out*(.05+.024*fold*(.3+.7*K))[..., None]
    f = np.dot(np.cross(d, -UP), out) < 0; s.grid(P, np.stack([uv[0]+(uv[2]-uv[0])*(U if True else 1-U), uv[3]-(uv[3]-uv[1])*K], -1), 'Weave', flip=f); s.pole([np.asarray(a)-d*.12, np.asarray(a)+d*(W+.12)], .024, .024, 'Oak', k=8, tone=.45)
    if s.q == 0: [s.pole([np.asarray(a)+d*(W*e)+UP*.03, np.asarray(a)+d*(W*e)+out*.04-UP*.0, np.asarray(a)+d*(W*e)-UP*.09+out*.05], .012, .012, 'Gilt', k=5) for e in np.linspace(.02, .98, 7)]
BW, BD, BH, BT = 15.2, 42., 4.5, .70; BZ = .9                       # the hall and the passage behind it share one roof; the model's middle is world z .9
def burhroof(): return Roof(BW, BD, BH, tan=BT, over=.60, verge=.75, thick=.32, sag=.10, seed=867, soft=.10, cut=(.62, -2.1, .3))
def burh_out(q):
    s = Shop(q); r = burhroof(); r.build(s, 'Thatch', moss=.42, roll=False, soot=.5); y = BH
    zc = lambda z: z-BZ
    for a, b in ((-r.Z-.03, -2.35), (.55, r.Z+.03)):                # the ridge roll stops at the smoke hole
        k = Roof(BW, BD, BH, tan=BT, over=.60, verge=.75, thick=.32, sag=.10, seed=867); half = (b-a)/2; mid = (a+b)/2; sub = Shop(q); full = r.top; k.Z = half; k.top = lambda x, z, rough=1, m=mid: full(x, np.asarray(z)+m, rough); k.bind(sub)
        for i, m in enumerate([sub.names[j] for f in sub.f for j in [int(f[4][0])]]): P, N, U, C, M = sub.f[i]; s.f.append((P+V(0, 0, mid), N, U, C, np.full(len(P), s.m(m))))
    W = shell(s, BW, BD, BH); fr = W['front']; framed(fr, y, [(BW/2-1.62, BW/2+1.62, 0, 2.62)], 1.62, .26, 1.3, key='bf', post=.27); gable(fr, r, y, 'daub', 'bf')
    s.board(V(-7.8, y+.02, -21.16), V(7.8, y+.02, -21.16), .36, .22, UP, 'OakGrey', ch=.03, tone=.45, seg=8); band(s, V(-7.6, y+.02, -21.27), V(7.6, y+.02, -21.27), .28, UP, -Z, 3, 0, .012, 'Gilded')
    c = V(0, 6.30, -21.24); a = np.linspace(0, 2*np.pi, 33)[:-1]; cutout(s, [(1.02*np.cos(t), 1.02*np.sin(t)) for t in a], c, -X, UP, .10, 'Blue', .5, .02); s.pole([c+V(np.cos(t)*1.0, np.sin(t)*1.0, -.06) for t in a], .045, .045, 'Gilt', k=6, closed=True, tone=.6); boar(s, c+V(.02, -.08, -.09), -X, .80, .07)
    if q == 0: [s.ball(c+V(np.cos(t)*.90, np.sin(t)*.90, -.055), .026, 'Gilt', 6) for t in a[::2]]
    framed(W['right'], y, [], 2.0, .26, 1.3, key='br'); bk = W['back']; framed(bk, y, [], 2.2, .26, 1.3, key='bb'); gable(bk, r, y, 'daub', 'bb')
    for zz in np.linspace(-20, 20, 11): u = W['right']; n0 = mark(s); s.board(u.at(zz+21, 0, .40), u.at(zz+21, y-.25, .12), .24, .22, u.d, 'OakGrey', ch=.03, tone=.38, seed=('prop', zz), seg=4); grime(s, n0, None, .4)
    u = W['left']; t = lambda z: 21-zc(z); framed(u, y, [(t(21.55), t(20.30), 0, 3.3)], 2.0, .26, 1.3, key='bl')    # inside the kitchen passage
    # ---- the kitchen passage: a long outshot under the hall's eave
    k = Wall(s, V(-10.95, 0, zc(21.95)), V(-10.95, 0, zc(-20.2)), -X, 3.62); tk = lambda z: zc(21.95)-zc(z); hole = [(tk(-15.1), tk(-17.1), 0, 2.75)]; framed(k, 3.62, hole, 2.1, .24, 1.2, key='kit'); kin = Wall(s, V(-10.55, 0, zc(-20.2)), V(-10.55, 0, zc(21.95)), X, 3.62); tin = lambda z: zc(z)-zc(-20.2); framed(kin, 3.62, [(tin(-17.1), tin(-15.1), 0, 2.75)], 2.1, .24, 1.2, key='kin')
    for z in (-17.03, -15.17): s.board(V(-10.75, 0, zc(z)), V(-10.75, 2.65, zc(z)), .20, .54, Z, 'OakGrey', tone=.4)
    s.board(V(-10.75, 2.66, zc(-17.2)), V(-10.75, 2.66, zc(-15.0)), .22, .54, UP, 'OakGrey', tone=.42)
    nb = Wall(s, V(-7.6, 0, 21), V(-10.95, 0, 21), Z, lambda q_: 4.05-.13*q_); framed(nb, 3.6, [], 1.7, .24, 1.2, key='kn'); m = (90, 24, 4)[q]; kz = (12, 4, 2)[q]
    zz, kk = np.meshgrid(np.linspace(-21.65, 21.65, m+1), np.linspace(0, 1, kz+1), indexing='ij'); x = -7.65-3.85*kk; P = np.stack([x, 4.30-.52*kk, zz], -1); P[..., 1] += .02*wave(P, .7, 3)-.04*kk**6; U = np.stack([zz, -kk*3.9], -1); s.grid(P, U, 'Thatch', flip=False, moss=np.clip(.45+.4*wave(P, .3, 5), 0, 1), tone=.5+.1*wave(P, .3, 6)); s.grid(P-UP*.24, U, 'Thatch', flip=True, tone=.35, soot=.35)
    for e, o in ((P[:, -1], -X), ): s.grid(np.stack([e, e-UP*.24+o*-.02], 1), np.stack([np.stack([zz[:, 0], 0*zz[:, 0]], 1), np.stack([zz[:, 0], 0*zz[:, 0]-.24], 1)], 1), 'Thatch', N=np.broadcast_to(o, (m+1, 2, 3)), flip=False, tone=.42)
    e = P[0]; s.grid(np.stack([e, e-UP*.24], 1), np.stack([np.stack([-kk[0]*3.9, 0*kk[0]], 1), np.stack([-kk[0]*3.9, 0*kk[0]-.24], 1)], 1), 'Thatch', N=np.broadcast_to(-Z, (kz+1, 2, 3)), flip=True, tone=.42)
    if q < 2:
        for z in np.linspace(-21, 21, 22): s.board(V(-7.7, 4.02, z), V(-11.35, 3.53, z), .11, .12, Z, 'OakGrey', tone=.36)
    for x in (-10.72, -7.90): n0 = mark(s); s.board(V(x, 0, -21.08), V(x, 3.6, -21.08), .26, .26, X, 'OakGrey', ch=.025, tone=.42); grime(s, n0)
    s.board(V(-10.95, 2.62, -21.08), V(-7.7, 2.62, -21.08), .24, .24, UP, 'OakGrey', tone=.42); so = Wall(s, V(-10.95, 0, -21.08), V(-7.7, 0, -21.08), -Z, 3.6); panel(so, .1, 3.2, 2.72, lambda q_: 3.52+.13*q_, -.02, .01, key=9); so2 = Wall(s, V(-7.7, 0, -21.06), V(-10.95, 0, -21.06), Z, 3.6); panel(so2, .1, 3.2, 2.72, lambda q_: 3.95-.13*q_, -.02, .01, key=8)
    barges(s, r, (-1, 1), .34, 'OakGrey', 'boar', 0, 'Gilded', 1.3); rafters(s, BW, BD, BH, r, gap=1.3)
    # the smoke hole's own little roof, 2.4 m of the ridge over the fire
    for f in (-1, 1):
        for z in (-2.08, -.9, .28): s.board(V(f*.60, r.ridge-.70, z), V(f*.60, r.ridge+.52, z), .13, .13, X, 'OakGrey', tone=.4, soot=.3)
        s.board(V(f*.60, r.ridge+.50, -2.4), V(f*.60, r.ridge+.50, .6), .12, .12, X, 'OakGrey', tone=.4, soot=.2); s.board(V(f*.61, r.ridge-.52, -2.12), V(f*.61, r.ridge-.52, .32), .42, .06, UP, 'OakGrey', tone=.4, soot=.4)
        z6 = np.linspace(-2.6, .8, 6); a = np.stack([np.stack([V(0, r.ridge+1.12, z), V(f*.98, r.ridge+.42, z)]) for z in z6]); U = np.stack([np.stack([V(z, 0), V(z, -1.2)]) for z in z6]); s.grid(a, U, 'Shingle', flip=f < 0, moss=.35); s.grid(a-UP*.06, U, 'OakGrey', flip=f > 0, soot=.6); s.board(V(f*.09, r.ridge+1.12, -2.65), V(f*.09, r.ridge+1.12, .85), .22, .045, unit(V(f, -.7, 0)), 'OakGrey')
    for z in (-2.1, .3): s.board(V(-.62, r.ridge-.52, z), V(.62, r.ridge-.52, z), .40, .06, UP, 'OakGrey', tone=.4, soot=.4)
    return s
def smoke2(P): return np.clip((P[..., 1]-3.4)/8, 0, .60)
def burh_in(q):
    """Inside: wainscot, a gilded rail, painted boards; twelve carved posts, the frame of the roof, planks and rushes."""
    s = Shop(q); r = burhroof(); zc = lambda z: z-BZ; h = BH; rake = lambda t: h+.04+np.minimum(t, 14.5-t)*BT+.25*BT
    E, Wt = V(7.36, 0, zc(21.75)), V(-7.36, 0, zc(-19.9)); ins = [(Wall(s, V(7.36, 0, zc(19.85)), V(7.36, 0, zc(-19.85)), -X, h), []), (Wall(s, V(-7.36, 0, zc(-19.85)), V(-7.36, 0, zc(19.85)), X, h), []), (Wall(s, V(-7.4, 0, zc(19.86)), V(7.4, 0, zc(19.86)), -Z, h), [(12.98, 14.65, 0, 2.3)]), (Wall(s, V(7.4, 0, zc(-19.86)), V(-7.4, 0, zc(-19.86)), Z, h), [(6.24, 8.56, 0, 2.3)])]
    for i, (u, hs) in enumerate(ins):
        rail = 2.02; low = Wall(s, u.a, u.b, u.out, rail); staves(low, .32, .06, .075, .04, [(a, b, 0, 9) for a, b, *_ in hs], mat='Oak', key=('w', i), ch=.012); staves(Wall(s, u.a, u.b, u.out, h), .42, .05, .055, rail, hs, mat='Oak', key=('o', i), soot=lambda P: .10+smoke2(P)*.7, ch=.01)
        cuts = [0]+[x for a, b, *_ in hs for x in (a, b)]+[u.L]
        for a, b in zip(cuts[::2], cuts[1::2]):
            if b-a < .2: continue
            s.board(u.at(a, .13, .10), u.at(b, .13, .10), .22, .07, UP, 'Oak', ch=.014, tone=.32, seg=max(1, int((b-a)/2)), soot=.2); s.board(u.at(a, rail+.04, .085), u.at(b, rail+.04, .085), .24, .07, UP, 'Oak', ch=.016, tone=.42, seg=max(1, int((b-a)/2))); n = max(1, int((b-a)/5)); e = np.linspace(a+.03, b-.03, n+1); [band(s, u.at(p, rail+.04, .12), u.at(p_, rail+.04, .12), .17, UP, u.out, (0, 0, 3, 3)[i], p, .008, 'Gilded') for p, p_ in zip(e, e[1:])]
        if i > 1: g = Wall(s, u.a, u.b, u.out, rake); staves(g, .42, .05, .05, h-.05, mat='Oak', key=('g', i), soot=lambda P: .2+smoke2(P), ch=.01); s.board(u.at(0, h, .09), u.at(u.L, h, .09), .30, .10, UP, 'Oak', ch=.02, tone=.4, seg=6, soot=.2)
    # wall posts, one behind each pillar
    for z in (-18, -15, -9, -3, 3, 9, 15):
        for f in (-1, 1): s.board(V(f*7.22, .0, zc(z)), V(f*7.22, h, zc(z)), .26, .16, Z, 'Oak', ch=.03, tone=.38, seed=('wp', z, f), seg=5, soot=.08)
    # behind the hall: the passage, plain boards
    for u in (Wall(s, V(-7.4, 0, zc(20.14)), V(7.3, 0, zc(20.14)), Z, h), Wall(s, V(7.4, 0, zc(21.6)), V(-10.6, 0, zc(21.6)), -Z, h), Wall(s, V(7.36, 0, zc(21.6)), V(7.36, 0, zc(20.1)), -X, h)): staves(u, .34, .06, .06, .04, [(12.98, 14.65, 0, 2.3)] if u.out[2] > 0 else [], mat='Oak', key=('p', u.L), soot=.12*0+.0 if False else None)
    for x in (5.86, 7.24): s.board(V(x, 0, zc(20)), V(x, 2.3, zc(20)), .20, .52, X, 'Oak', ch=.025, tone=.4)
    s.board(V(5.7, 2.38, zc(20)), V(7.4, 2.38, zc(20)), .18, .54, UP, 'Oak', ch=.025, tone=.42); [band(s, V(5.8, 2.38, zc(20-.27)), V(7.3, 2.38, zc(20-.27)), .13, UP, -Z, 0, .3, .01, 'Gilded')]
    for x in (-1.24, 1.24): s.board(V(x, 0, zc(-19.98)), V(x, 2.34, zc(-19.98)), .18, .40, X, 'Oak', ch=.025, tone=.4)
    s.board(V(-1.6, 2.42, zc(-19.98)), V(1.6, 2.42, zc(-19.98)), .22, .42, UP, 'Oak', ch=.025, tone=.42); band(s, V(-1.5, 2.42, zc(-19.77)), V(1.5, 2.42, zc(-19.77)), .16, UP, Z, 0, .1, .01, 'Gilded')
    # ---- the frame: twelve posts where the round ones stood
    F6 = (-15, -9, -3, 3, 9, 15)
    for j, z0 in enumerate(F6):
        z = zc(z0)
        for f in (-1, 1):
            x = f*3.8; s.board(V(x, 0, z), V(x, .26, z), .62, .62, X, 'Stone', ch=.06, tone=.45, warp=.004, seg=1); s.board(V(x, .22, z), V(x, 4.10, z), .44, .44, X, 'Oak', ch=.09, tone=.46, seed=('post', j, f), seg=6, warp=.004)
            for y, w_, m in ((.36, .52, 'Oak'), (1.30, .475, 'Gilt'), (3.02, .475, 'Gilt'), (3.42, .475, 'Gilt'), (3.98, .56, 'Oak'), (4.10, .66, 'Oak')): s.board(V(x-w_/2, y, z), V(x+w_/2, y, z), .12 if m == 'Oak' else .055, w_, UP, m, ch=.03 if m == 'Oak' else .008, tone=.52, seg=1, warp=.002)
            for n, row in ((-X*f, 2), (X*f, 0), (-Z, (0, 1, 3)[j % 3]), (Z, (1, 3, 0)[j % 3])): band(s, V(x, 1.36, z)+n*.22, V(x, 2.97, z)+n*.22, .24, np.cross(n, UP), n, row, .37*j, .010); band(s, V(x, 3.06, z)+n*.22, V(x, 3.38, z)+n*.22, .25, np.cross(n, UP), n, 1, .1*j, .008, 'Blue' if s.q else 'BlueCarved')
            for g, L in ((-X*f, 1.35), (X*f, 1.0)): s.board(V(x, 3.50, z)+g*.18, V(x, 4.36, z)+g*L, .22, .17, Z, 'Oak', ch=.03, tone=.40, bow=(g*.12-UP*.12)*-.9, seg=5, soot=.08)
            for g in (-1, 1): s.board(V(x, 3.50, z+g*.18), V(x, 4.48, z+g*1.35), .20, .16, X, 'Oak', ch=.025, tone=.40, bow=V(0, .11, -g*.11), seg=5, soot=.08)
            hi = r.under(3.8)-.25; s.board(V(x, 4.75, z), V(x, hi, z), .28, .28, X, 'Oak', ch=.03, tone=.4, soot=.2); s.board(V(x, 5.5, z), V(f*2.3, 7.62, z), .18, .15, Z, 'Oak', ch=.02, tone=.4, bow=V(f*.14, .12, 0), soot=.25)
            u = lambda q_: r.under(q_)-.17; s.board(V(f*7.4, u(7.4), z), V(f*.05, u(.05), z), .28, .24, Z, 'Oak', ch=.03, tone=.36, seg=8, soot=.35)
        s.board(V(-7.3, 4.42, z), V(7.3, 4.42, z), .32, .30, UP, 'Oak', ch=.045, tone=.45, seg=10, bow=UP*.07, seed=('tie', j), soot=.10)
        for n in (-1, 1):
            e = np.linspace(-3.4, 3.4, 5); up = .07*np.sin(np.pi*(e+7.3)/14.6); [band(s, V(e[i], 4.42+up[i], z+n*.15), V(e[i+1], 4.42+up[i+1], z+n*.15), .22, UP, V(0, 0, n), (0, 3)[j % 2], e[i], .011, 'Gilded') for i in range(4)]
        s.board(V(-3.3, 7.52, z), V(3.3, 7.52, z), .26, .22, UP, 'Oak', ch=.03, tone=.40, seg=4, soot=.34); s.board(V(0, 7.6, z), V(0, r.under(0)-.1, z), .22, .22, X, 'Oak', ch=.03, tone=.36, soot=.42)
    for f in (-1, 1):
        s.board(V(f*3.8, 4.62, zc(-19.8)), V(f*3.8, 4.62, zc(19.8)), .26, .28, UP, 'Oak', ch=.04, tone=.42, seg=16, soot=.1)
        for x_ in (6., 3.8, 1.7): s.board(V(f*x_, r.under(x_)-.12, -21.2), V(f*x_, r.under(x_)-.12, 21.2), .20, .20, unit(V(f, -BT, 0)), 'Oak', ch=.025, tone=.36, soot=.35, seg=14)
        if q < 2:
            for z in np.linspace(-21.3, 21.3, 62 if q == 0 else 22): hi_ = .66 if -2.2 < z < .4 else 0.; s.pole([V(f*7.7, r.under(7.7), z), V(f*(7.7+hi_)/2, r.under((7.7+hi_)/2)-.01, z), V(f*hi_, r.under(hi_), z)], .062, .05, 'Oak', k=6, tone=.32, soot=.45, cap=False, seed=z)
    for z0, z1 in ((-21.3, -2.15), (.35, 21.3)): s.board(V(0, r.under(0)-.16, z0), V(0, r.under(0)-.16, z1), .24, .20, UP, 'Oak', ch=.03, tone=.36, soot=.45, seg=8)
    # ---- blue wool between the shields, the boar in gold on each
    for i, z in enumerate((-8., 0., 7.5)):
        for f in (-1, 1): L = 2.5; weave(s, V(f*7.27, 4.02, zc(z)+(L/2 if f > 0 else -L/2)), Z*(-1 if f > 0 else 1), -X*f, L, 1.62, (.325, .12, .675, .90) if i == 1 else (.035, .12, .315, .90) if (i == 0) else (.685, .12, .965, .90), key=(i, f))
    # ---- the floor: planks the long way, rushes where nobody walks; the dais
    g = rng('floor2'); xs = np.r_[-7.3, np.cumsum(g.uniform(.26, .38, 70))-7.3]; xs = np.r_[xs[xs < 7.1], 7.3]; m = (64, 16, 2)[q]
    for a, b in zip(xs, xs[1:]):
        zs = np.sort(np.r_[np.linspace(zc(-20.2), zc(16.), m), zc(g.uniform(-14, 10))]); sec = np.array([a+.002, a+.012, b-.012, b-.002]); dy = np.array([-.010, 0, 0, -.010])+g.normal(0, .0015); P = np.stack([np.broadcast_to(sec, (len(zs), 4)), .032+np.broadcast_to(dy, (len(zs), 4)), np.broadcast_to(zs[:, None], (len(zs), 4))], -1); x, z = P[..., 0], P[..., 2]+BZ
        path = np.exp(-(np.abs(np.abs(x)-1.9)/.9)**2)+np.exp(-((z+20)/1.6)**2)*np.exp(-(x/2)**2)+np.exp(-(np.maximum(np.abs(x)-.8, 0)**2+np.maximum(np.abs(z)-4, 0)**2)/.3); cov = np.clip(.52+.42*wave(P, .23, 41)+.22*wave(P, .7, 42)-.95*path, 0, 1); s.grid(P, np.stack([x+g.random()*0+a*3, P[..., 2]+a*7], -1), 'Boards', flip=False, tone=float(np.clip(g.normal(.5, .16), .1, .9)), moss=cov, soot=np.clip(.12+.2*wave(P, .4, 43)+.25*np.exp(-np.maximum(np.abs(z)-4, 0)**2)*np.exp(-np.maximum(np.abs(x)-.8, 0)**2/.2), 0, .5))
    for i in range(12): z = zc(16.17+i*.318); s.board(V(-7.3, .242, z), V(7.3, .242, z), .312, .04, Z, 'Boards', ch=.008, tone=float(g.uniform(.35, .65)), seg=8, seed=('dais', i), warp=.002)
    s.board(V(-7.3, .135, zc(15.985)), V(7.3, .135, zc(15.985)), .25, .05, UP, 'Oak', ch=.012, tone=.4, seg=6); band(s, V(-7.2, .135, zc(15.955)), V(7.2, .135, zc(15.955)), .18, UP, -Z, 0, 0, .008, 'Gilded')
    for a, b, c0, c1 in ((-7.3, 7.3, 20.2, 21.6), (-10.6, -7.7, -20.2, 21.6)):
        n = int((b-a)/.34); [s.board(V(a+(i+.5)*(b-a)/n, .024, zc(c0)), V(a+(i+.5)*(b-a)/n, .024, zc(c1)), (b-a)/n-.006, .03, X, 'Boards', ch=.006, tone=float(g.uniform(.3, .6)), seg=(max(1, int((c1-c0)/4))), warp=.001) for i in range(n)]
    return s
def feast(q, L=6., w=1.1, top=.80):
    """A long board on trestles; 'top' is the level things stand on."""
    s = Shop(q); n = 3; e = np.linspace(-w/2, w/2, n+1); y = top-.034
    for i in range(n): s.board(V((e[i]+e[i+1])/2, y, -L/2), V((e[i]+e[i+1])/2, y, L/2), e[i+1]-e[i]-.005, .068, X, 'Oak', ch=.012, seg=int(L/.8), tone=(.42, .60, .5)[i], seed=('ft', i), warp=.002)
    for z in np.linspace(-L*.4, L*.4, 2 if L < 7 else 3):
        s.board(V(-w/2+.05, y-.075, z), V(w/2-.05, y-.075, z), .10, .09, UP, 'Oak', ch=.014, tone=.35); s.board(V(-w*.40, .035, z), V(w*.40, .035, z), .10, .08, Z, 'Oak', ch=.016, tone=.32)
        for f in (-1, 1): s.board(V(f*w*.34, .05, z), V(f*w*.20, y-.10, z), .11, .08, X, 'Oak', ch=.018, tone=.42, bow=V(-f*.05, 0, 0))
        s.board(V(-w*.27, .40, z), V(w*.27, .40, z), .09, .05, UP, 'Oak', ch=.01, tone=.5)
    s.board(V(0, .40, -L*.42), V(0, .40, L*.42), .12, .05, UP, 'Oak', ch=.012, tone=.45, seg=4)
    for f in (-1, 1): band(s, V(f*w/2, y, -L/2+.05), V(f*w/2, y, L/2-.05), .05, UP, X*f, 0, 0, .004)
    return s
def form(q, L=6., w=.45, h=.44):
    s = Shop(q); s.board(V(0, h-.04, -L/2), V(0, h-.04, L/2), w, .08, X, 'Oak', ch=.02, tone=.55, seg=7, warp=.004)
    for z in np.linspace(-L*.44, L*.44, 4): s.board(V(0, .0, z), V(0, h-.07, z), w*.86, .07, X, 'Oak', ch=.014, tone=.42, seed=('fm', z)); 
    for f in (-1, 1): s.board(V(f*(w/2-.05), h-.14, -L*.47), V(f*(w/2-.05), h-.14, L*.47), .10, .035, UP, 'Oak', ch=.008, tone=.4, seg=4)
    return s
def bake(q):
    """The bakehouse: rubble, thatch, a door in the long south wall (local +x) and one through to the kitchen (local back)."""
    s, W, r = build(q, 8.25, 10., 3.9, 'rubble', tan=.86, seed=12, moss=.7, barge=True); return s
def bakehouse(q):
    w, d, h = 8.25, 9.9, 4.5; s = Shop(q); W = shell(s, w, d, h); r = Roof(w, d, h, seed=12, tan=.80, sag=.09, thick=.30, verge=.55); r.build(s, 'Thatch', moss=.7, soot=.4)
    # world x = local z - 15.65, world z = -16 - local x
    dz = -15.4+15.65; holes = dict(right=[(dz-.62+d/2, dz+.62+d/2, 0, 2.5)], back=[(w/2-1.02, w/2+.82, 0, 2.7)])
    for k, u in W.items():
        hs = holes.get(k, []); stone(u, 0, u.L, 0, h, key=('bk', k), skip=hs, quoins=k != 'back'); inn = Wall(s, u.at(u.L, -.42), u.at(0, -.42), -u.out, h); mir = [(u.L-b, u.L-a, lo, hi) for a, b, lo, hi in hs]; stone(inn, .4, u.L-.4, 0, h, key=('bi', k), skip=mir, o=.0)
        if k in ('front', 'back'): gable(u, r, h, 'rubble', k, struts=False); inn.top = lambda t: h+.04+np.minimum(t, w-t)*r.tan; panel(inn, 0, w, h-.02, inn.top, 0, 0, key=6, mat='Daub', cell=.5)
        for a, b, lo, hi in hs:
            for x in (a-.02, b+.02): s.board(u.at(x, 0, -.19), u.at(x, hi, -.19), .16, .58, u.d, 'OakGrey', ch=.02, tone=.4)
            s.board(u.at(a-.3, hi+.10, -.19), u.at(b+.3, hi+.10, -.19), .26, .62, UP, 'OakGrey', ch=.025, tone=.42)
        s.board(u.at(-.1, h, -.1), u.at(u.L+.1, h, -.1), .20, .5, UP, 'OakGrey', tone=.4, seg=4)
    for z in np.linspace(-3.3, 3.3, 3):
        s.board(V(-4.1, h+.05, z), V(4.1, h+.05, z), .26, .24, UP, 'OakGrey', tone=.4, bow=UP*.06, soot=.2)
        for f in (-1, 1): s.board(V(f*4.1, r.under(4.1)-.12, z), V(0, r.under(0)-.12, z), .2, .18, Z, 'OakGrey', tone=.38, soot=.35, seg=3)
    rafters(s, w, d, h, r); barges(s, r, (-1,)); m = (20, 8, 2)[q]; x, z = np.meshgrid(np.linspace(-3.95, 4.1, m+1), np.linspace(-4.7, 4.9, m+1), indexing='ij'); P = np.stack([x, .025+.008*wave(np.stack([x, 0*x, z], -1), .5, 3), z], -1); s.grid(P, P[..., [0, 2]], 'Earth', flip=True, tone=.45, soot=.3)
    if q < 2: firewood(s, V(1.2, 0, -4.25), X, 6, 14, Z, .5, key=5)
    return s
def oven(q):
    """A domed clay oven on a stone plinth, where the grey box stood: 2.4 m square, 1.6 m high, its mouth to world -z."""
    s = Shop(q)
    for u in shell(s, 2.4, 2.4, .72).values(): stone(u, 0, 2.4, 0, .72, key=('ov', u.out[0]), quoins=True)
    s.board(V(0, .74, -1.22), V(0, .74, 1.22), 2.46, .09, X, 'Flag', ch=.02, tone=.5, seg=3); a = np.linspace(0, 1, 9); prof = [(1.10*np.cos(t*np.pi/2)**.55, .78+.86*np.sin(t*np.pi/2)) for t in a[:-1]]+[(.12, 1.64)]; s.lathe(V(0, 0, .04), prof, 'Daub', 22, tone=.35, soot=.25)
    t = np.linspace(0, np.pi, 10); c = V(0, .80, -1.04); s.pole([c+V(.40*np.cos(b), .52*np.sin(b), 0) for b in t], .075, .075, 'Stone', k=7, lump=.10, tone=.5, soot=.3); cutout(s, [(.36*np.cos(b), .48*np.sin(b)) for b in t], c+V(0, 0, .0), -X, UP, .05, 'Iron', .2, .01, soot=1.); 
    for i in range(4 if q < 2 else 0): s.ball(V(-.6+i*.35, .84, -1.0-.02*(i % 2)), (.12, .06, .10), 'Thatch', 8, tone=.3) if i in (0, 3) else None
    return s
def burhhouse(q):
    """Bower and weaving shed: 6 x 8 x 3.2, oak and daub, the door in the gable, lamplight in its windows."""
    s, W, r = build(q, 6., 8., 3.2, 'daub', tan=.92, doors=[('front', 0, 1.36, 2.06)], wins=[('front', -2.05, 1.25, .62, .72, 0), ('front', 2.05, 1.25, .62, .72, 1), ('right', -2.0, 1.25, .75, .80, 1), ('right', 2.0, 1.25, .75, .80, 1), ('left', .2, 1.25, .75, .80, 0)], seed=41, moss=.55, horn='', carve=0, carved='Gilded', row=0, gap=1.5); boar(s, V(0, 4.52, -4.14), -X, .42, .05); return s
def stable(q):
    """14 m of stable: wide half-doors to the yard (local +x), hay in the loft gable."""
    s, W, r = build(q, 6., 14., 3.4, 'daub', tan=.80, doors=[('front', 0, 1.36, 2.06)], wins=[('front', 0, 3.95, .9, .8, 0)] and [], seed=43, moss=.8, hip=(0, 1.5), gap=1.75, sag=.12); u = W['right']; b = Wall(s, u.at(0, 0, .13), u.at(14, 0, .13), X, 3.4)
    for i, z in enumerate((2.0, 5.4, 8.9, 12.2)):
        for g in (-1, 1): s.board(b.at(z+g*.86, 0, -.02), b.at(z+g*.86, 2.5, -.02), .19, .2, Z, 'OakGrey', ch=.02, tone=.4)
        s.board(b.at(z-1.1, 2.55, 0), b.at(z+1.1, 2.55, 0), .22, .24, UP, 'OakGrey', ch=.02, tone=.44); leaf(s, b, z-.76, z+.76, .10, 1.28, .04, 5, ('sl', i), -1 if i % 2 else 1, 0, 2, True); leaf(s, b, z-.76, z+.76, 1.34, 2.42, .04, 5, ('su', i), -1 if i % 2 else 1, 2.3 if i in (1, 2) else 0, 2, False)
        if i in (1, 2): p = [b.at(z-.76, 1.3, -.05), b.at(z+.76, 1.3, -.05), b.at(z+.76, 2.44, -.05), b.at(z-.76, 2.44, -.05)]; p = p if np.dot(np.cross(p[1]-p[0], p[3]-p[0]), X) > 0 else p[::-1]; s.quads(np.array(p)[None], np.broadcast_to(X, (4, 3)), np.array([[[0, 0], [1, 0], [1, 1], [0, 1]]])*.3, 'OakGrey', soot=1.)
    return s
def kennel(q):
    """Low, of hurdles and turf: 4 x 6 x 2, three dark mouths to the yard (local +x)."""
    s = Shop(q); w, d, h = 4., 6., 2.; W = shell(s, w, d, h); r = Roof(w, d, h, seed=47, tan=.78, over=.5, verge=.45, thick=.26, sag=.12); r.build(s, 'Thatch', moss=.95)
    for k, u in W.items():
        n = max(2, round(u.L/1.5)); xs = np.linspace(.08, u.L-.08, n+1)
        for x in xs: n0 = mark(s); s.board(u.at(x, 0, .02), u.at(x, h+.02, .02), .17, .17, u.d, 'OakGrey', tone=.4, seed=(k, x)); grime(s, n0, None, .3)
        s.board(u.at(-.1, h-.02, .04), u.at(u.L+.1, h-.02, .04), .19, .2, UP, 'OakGrey', tone=.42, seg=3)
        for i, (a, b) in enumerate(zip(xs, xs[1:])):
            if k == 'right' and i in (0, 1, 3): wattle(u, a+.08, b-.08, 1.12, h-.12, .02, key=hash_(k, i) % 90); p = [u.at(a, .02, -.12), u.at(b, .02, -.12), u.at(b, 1.15, -.12), u.at(a, 1.15, -.12)]; p = p if np.dot(np.cross(p[1]-p[0], p[3]-p[0]), u.out) > 0 else p[::-1]; s.quads(np.array(p)[None], np.broadcast_to(u.out, (4, 3)), np.array([[[0, 0], [1, 0], [1, 1], [0, 1]]])*.3, 'OakGrey', soot=1.); s.board(u.at(a, 1.12, .05), u.at(b, 1.12, .05), .13, .12, UP, 'OakGrey', tone=.45)
            else: panel(u, a, b, .02, h-.1, -.03, .03, key=5, mat='Daub')
        if k in ('front', 'back'): gable(u, r, h, 'daub', k, struts=False)
    rafters(s, w, d, h, r); barges(s, r, (-1, 1), .17); return s
def cross(s, c, k=1., mat='Gilt', ax=X):
    s.board(c, c+UP*1.1*k, .10*k, .07*k, ax, mat, ch=.012, tone=.6); s.board(c+UP*.72*k-ax*.34*k, c+UP*.72*k+ax*.34*k, .10*k, .07*k, UP, mat, ch=.012, tone=.6); a = np.linspace(0, 2*np.pi, 17)[:-1]; s.pole([c+UP*.72*k+ax*np.cos(b)*.21*k+UP*np.sin(b)*.21*k for b in a], .022*k, .022*k, mat, k=5, closed=True, tone=.6)
def chapel(q):
    """6 x 12 x 4.5 of rubble under oak shingles; an oak porch and a bell on the west end (local front)."""
    s, W, r = build(q, 6., 12., 4.5, 'rubble', 'Shingle', tan=1.12, doors=[('front', 0, 1.5, 2.3)], wins=[('right', z, 2.2, .42, 1.25, 1) for z in (-3.6, 0, 3.6)]+[('left', z, 2.2, .42, 1.25, 1) for z in (-3.6, 0, 3.6)]+[('front', 0, 4.6, .5, .9, 1)], seed=53, moss=.6, over=.42, verge=.35, sag=.03, wide=.26, carve=1); f = -6.
    for g in (-1, 1): s.board(V(g*1.22, 0, f-1.5), V(g*1.22, 2.35, f-1.5), .20, .20, X, 'OakGrey', ch=.025, tone=.42); wattle(Wall(s, V(g*1.22, 0, f-1.42), V(g*1.22, 0, f-.05), X*g, 1), 0, 1.36, .04, 1.0, 0, key=g); s.board(V(g*1.22, 2.34, f-1.75), V(g*1.22, 2.34, f), .18, .18, UP, 'OakGrey', tone=.42); face(s, V(g*1.22, 0, f-1.60), -Z, .4, 2.0, .15, 2, .3*g); s.board(V(g*1.14, 1.75, f-1.5), V(g*.35, 2.35, f-1.5), .13, .10, Z, 'OakGrey', bow=V(g*.08, .08, 0))
    s.board(V(-1.4, 2.42, f-1.5), V(1.4, 2.42, f-1.5), .2, .2, UP, 'OakGrey', tone=.44)
    for g in (-1, 1):
        zz = np.linspace(f-1.95, f+.05, 4); a = np.stack([np.stack([V(0, 3.75, z), V(g*1.62, 2.28, z)]) for z in zz]); U = np.stack([np.stack([V(z, 0), V(z, -2.15)]) for z in zz]); s.grid(a, U, 'Shingle', flip=g < 0, moss=.5); s.grid(a-UP*.07, U, 'OakGrey', flip=g > 0, soot=.3); s.board(V(g*1.66, 2.22, f-1.97), V(-g*.12, 3.84, f-1.97), .20, .05, UP, 'OakGrey', tone=.5)
    ga = Wall(s, V(-1.4, 0, f-1.55), V(1.4, 0, f-1.55), -Z, 3); panel(ga, 0, 2.8, 2.5, lambda t: 2.5+np.minimum(t, 2.8-t)*.88, 0, 0, key=3)
    y = r.ridge-.5
    for x in (-.55, .55):
        for z in (f+.35, f+1.45): s.board(V(x, y-.6, z), V(x, y+1.55, z), .15, .15, X, 'OakGrey', tone=.4)
    for g in (-1, 1): s.board(V(-.7, y+1.5, f+.9+g*.55), V(.7, y+1.5, f+.9+g*.55), .14, .14, UP, 'OakGrey', tone=.42); s.board(V(g*.55, y+1.5, f+.2), V(g*.55, y+1.5, f+1.6), .14, .14, UP, 'OakGrey', tone=.42); s.board(V(g*.62, y+.62, f+.3), V(g*.62, y+.62, f+1.5), .34, .05, UP, 'OakGrey', tone=.5); s.board(V(-.6, y+.62, f+.9+g*.62), V(.6, y+.62, f+.9+g*.62), .34, .05, UP, 'OakGrey', tone=.5)
    t = V(0, y+2.75, f+.9); c = [V(a*.92, y+1.55, f+.9+b*.92) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    for i in range(4): a, b = c[i], c[(i+1) % 4]; P = np.array([[a, a*.5+t*.5, t], [b, b*.5+t*.5, t]]); n = unit(np.cross(b-a, t-a)); n = n if n[1] > 0 else -n; s.grid(P, np.array([[[0, 0], [.46, .7], [.92, 1.4]], [[1.84, 0], [1.38, .7], [.92, 1.4]]]), 'Shingle', N=np.broadcast_to(n, P.shape), flip=np.dot(np.cross(P[1, 0]-P[0, 0], P[0, 1]-P[0, 0]), n) < 0, moss=.4)
    s.lathe(V(0, y+.78, f+.9), [(.30, 0), (.27, .05), (.21, .16), (.17, .34), (.12, .44), (.03, .48)], 'Gilt', 14, tone=.3, soot=.3); cross(s, V(0, y+2.7, f+.9), .9); cross(s, V(0, r.ridge-.05, 6.1), 1.); return s
def stakes(q, L=3.):
    """Three metres of palisade: ten hewn trunks, two rails and their pegs. The yard's side is -z."""
    s = Shop(q); n = 10; g = rng('stakes')
    for i in range(n):
        x = -L/2+(i+.5)*L/n; r = g.uniform(.160, .180); h = g.uniform(3.88, 4.18); dx, dz = g.normal(0, .012), g.normal(0, .035); tn = float(np.clip(g.normal(.48, .18), .1, .9)); foot, top = V(x, -.05, dz), V(x+dx, h, dz+g.normal(0, .02)); m = (foot+top)/2+V(g.normal(0, .012), 0, g.normal(0, .02)); n0 = mark(s)
        s.pole([foot, foot+UP*.5, m, top] if q == 0 else [foot, top], [r*1.05, r*1.02, r, r*.96] if q == 0 else r, r*.96, 'OakGrey', k=(9, 10, 3)[q], lump=.045, tone=tn, cap=False, seed=i); s.pole([top, top+UP*.20, top+UP*.46+V(g.normal(0, .015), 0, 0)], [r*.96, r*.60, .012], mat='OakGrey', k=(9, 10, 3)[q], lump=.03, tone=min(tn+.25, .98), cap=False, seed=i+50); grime(s, n0, None, .45)
    for y in (1.15, 3.15): s.board(V(-L/2-.02, y, -.20), V(L/2+.02, y, -.20), .19, .13, UP, 'OakGrey', ch=.02, tone=.4, seg=4, seed=('rl', y)); s.board(V(-L/2-.02, y, .20), V(L/2+.02, y, .20), .17, .12, UP, 'OakGrey', ch=.02, tone=.4, seg=3, seed=('rb', y))
    if q == 0:
        for i in range(0, n, 2): x = -L/2+(i+.5)*L/n; [s.pole([V(x, y+.01, -.24), V(x+.004, y, -.31)], .020, .017, 'Oak', k=6, tone=.6) for y in (1.15, 3.15)]
    return s
def gate(q):
    """The burh's gate: two leaves 4 m wide and as high between carved posts, a watch-house over them, the boar above. The yard's side is +z."""
    s = Shop(q); u = Wall(s, V(2.0, 0, 0), V(-2.0, 0, 0), Z, 4); out = Wall(s, V(-2.0, 0, 0), V(2.0, 0, 0), -Z, 4)
    for w_ in (u, out): leaf(s, w_, 0, 1.985, .06, 3.86, .10, 6, ('gt', w_.out[2]), -1, 0, 4, True); leaf(s, w_, 2.015, 4, .06, 3.86, .10, 6, ('gu', w_.out[2]), 1, 0, 4, True)
    s.board(V(-1.7, 1.75, .27), V(1.7, 1.75, .27), .22, .16, UP, 'OakGrey', ch=.025, tone=.42, seg=4); [s.board(V(x, 1.55, .25), V(x, 1.98, .25), .10, .26, X, 'Iron', ch=.006) for x in (-1.1, 1.1)]
    for f in (-1, 1):
        for z in (-.05,):
            n0 = mark(s); x = f*2.32; s.board(V(x, 0, z), V(x, 6.55 if z < 1 else 6.35, z), .50 if z < 1 else .32, .50 if z < 1 else .32, X, 'OakGrey', ch=.045, tone=.44, seg=7, seed=('gp', f, z)); grime(s, n0, None, .4)
        band(s, V(f*2.32, .7, .20), V(f*2.32, 3.7, .20), .34, X, Z, 2, .1*f, .012); band(s, V(f*2.32, .7, -.30), V(f*2.32, 3.7, -.30), .34, X, -Z, 2, .1*f, .012)
        for y in (.55, 3.85): s.board(V(f*2.32-.28, y, -.05), V(f*2.32+.28, y, -.05), .10, .56, UP, 'Iron' if y < 1 else 'Gilt', ch=.01, tone=.5)
        s.board(V(f*2.32, 2.5, .15), V(f*2.32, 4.15, 2.1), .22, .20, X, 'OakGrey', bow=V(0, -.12, .12), tone=.4, seg=5); s.board(V(f*2.32, 4.3, 2.3), V(f*2.32, 6.35, 2.3), .30, .30, X, 'OakGrey', ch=.03, tone=.42)
        s.board(V(f*2.32, 4.22, -.7), V(f*2.32, 4.22, 2.6), .26, .24, UP, 'OakGrey', tone=.42, seg=4)
    s.board(V(-2.75, 4.12, -.05), V(2.75, 4.12, -.05), .40, .46, UP, 'OakGrey', ch=.04, tone=.46, seg=6); band(s, V(-2.1, 4.12, .18), V(2.1, 4.12, .18), .30, UP, Z, 3, 0, .012, 'Gilded'); band(s, V(-2.1, 4.12, -.28), V(2.1, 4.12, -.28), .30, UP, -Z, 3, 0, .012, 'Gilded'); s.board(V(-2.6, 4.12, 2.3), V(2.6, 4.12, 2.3), .26, .24, UP, 'OakGrey', tone=.42, seg=5)
    for i in range(10): z = -.62+i*.32; s.board(V(-2.6, 4.38, z), V(2.6, 4.38, z), .31, .06, Z, 'OakGrey', ch=.008, tone=.35+.03*(i % 5), seg=4)
    for a, b, o, k in ((V(-2.55, 0, -.55), V(2.55, 0, -.55), -Z, 'f'), (V(2.55, 0, 2.5), V(-2.55, 0, 2.5), Z, 'b'), (V(2.55, 0, -.55), V(2.55, 0, 2.5), X, 'r'), (V(-2.55, 0, 2.5), V(-2.55, 0, -.55), -X, 'l')): w_ = Wall(s, a, b, o, 5.4); staves(w_, .26, .06, .0, 4.38, key=('gw', k), both=True); inn = Wall(s, b, a, -o, 5.4); s.board(w_.at(-.05, 5.42, 0), w_.at(w_.L+.05, 5.42, 0), .11, .16, UP, 'OakGrey', tone=.45, seg=3)
    r = Roof(4.7, 3.1, 6.5, tan=.86, over=.55, verge=.5, thick=.26, sag=.04, seed=59); sub = Shop(q); r.build(sub, 'Thatch', moss=.5); rafters(sub, 4.7, 3.1, 6.5, r); barges(sub, r, (-1, 1), .22, 'OakGrey', '', 0, 'Gilded')
    for g_, o in ((-1, -Z), (1, Z)): w_ = Wall(sub, V(-2.35*-g_*-1, 0, g_*1.5), V(2.35*-g_*-1, 0, g_*1.5), o, 6.5) if g_ < 0 else Wall(sub, V(2.35, 0, 1.5), V(-2.35, 0, 1.5), Z, 6.5); gable(w_, r, 6.5, 'stave', g_, struts=False); sub.board(w_.at(-.1, 6.5, .03), w_.at(4.8, 6.5, .03), .24, .22, UP, 'OakGrey', tone=.42, seg=4); boar(sub, V(0, 7.18, g_*1.66), -X*-g_ if g_ > 0 else -X, .62, .06)
    for P, N, U, C, M in sub.f: s.f.append((P+V(0, 0, 1.0), N, U, C, np.full(len(P), s.m(sub.names[int(M[0])]))))
    return s

# ================================================================== Sigtrygg's Danes
DW, DD, DH, DT = 12.2, 45.2, 6., .60
def danehall(q):
    """12 x 45 x 6, its open end to -z; the model's middle is world z 22.5. Tarred staves, a hogback of shingles, dragons."""
    s = Shop(q); r = Roof(DW, DD, DH, tan=DT, over=.72, verge=1.15, thick=.15, sag=-.55, seed=875, soft=.02); r.build(s, 'Shingle', moss=.35, roll=False, soot=.45); W = shell(s, DW, DD, DH); oak = 'Tar'; rake = lambda t: DH+.04+np.minimum(t, DW-t)*DT
    for k in ('left', 'right', 'back'):
        u = W[k]; staves(u, .36, .10, .02, .2, mat=oak, key=('dh', k), moss=.2); n0 = mark(s); s.board(u.at(-.12, .16, .05), u.at(u.L+.12, .16, .05), .34, .30, UP, oak, ch=.035, tone=.36, seg=int(u.L/2)); grime(s, n0, None, .3)
        for y, w_ in ((DH-.05, .32), (3.1, .22)): s.board(u.at(-.15, y, .06), u.at(u.L+.15, y, .06), w_, .22, UP, oak, ch=.03, tone=.44, seg=int(u.L/2))
        for i, x in enumerate(np.linspace(.12, u.L-.12, 16 if k != 'back' else 5)):
            n0 = mark(s); s.board(u.at(x, 0, .14), u.at(x, DH-.1, .10), .30, .26, u.d, oak, ch=.04, tone=.40, seed=(k, i), seg=5); grime(s, n0)
            if k != 'back' and s.q < 2: band(s, u.at(x, DH-1.5, .245), u.at(x, DH-.3, .235), .20, u.d, u.out, 2, .1*i, .012, 'Reds')
    fr = W['front']
    for f in (-1, 1):
        a, b = (0, 3.62) if f < 0 else (DW-3.62, DW); u = Wall(s, fr.at(a, 0), fr.at(b, 0), -Z, DH); staves(u, .34, .10, .02, .2, mat=oak, key=('df', f)); n0 = mark(s); s.board(u.at(0, .16, .05), u.at(3.62, .16, .05), .34, .26, UP, oak, ch=.03, tone=.36, seg=3); grime(s, n0, None, .3); c = V(f*6.12, 0, -22.62); s.board(c, c+UP*DH, .36, .36, X, oak, ch=.04, tone=.4, seg=5)
        x = f*2.72; n0 = mark(s); s.board(V(x, 0, -22.66), V(x, 4.75, -22.66), .46, .56, X, oak, ch=.05, tone=.44, seg=6, seed=('dg', f)); grime(s, n0); band(s, V(x, .45, -22.94), V(x, 4.3, -22.94), .36, X, -Z, 2, .3*f, .014, 'Reds'); band(s, V(f*2.49, .45, -22.66), V(f*2.49, 4.0, -22.66), .36, Z, -X*f, 1, .3*f, .012, 'Reds')
        for y in (.36, 4.42): s.board(V(x-.26, y, -22.66), V(x+.26, y, -22.66), .10, .62, UP, 'Gilt', ch=.01, tone=.5)
        dragon(s, V(f*2.95, 4.70, -22.92), V(f, 0, 0), .75, .14, 'Tar')
    s.board(V(-3.1, 4.28, -22.68), V(3.1, 4.28, -22.68), .50, .50, UP, oak, ch=.045, tone=.46, seg=6, bow=UP*.0); band(s, V(-2.4, 4.28, -22.93), V(2.4, 4.28, -22.93), .38, UP, -Z, 3, 0, .014, 'Reds'); s.board(V(-2.5, 4.04, -22.5), V(2.5, 4.04, -22.5), .10, .40, UP, oak, tone=.4)
    hi = Wall(s, fr.at(0, 0), fr.at(DW, 0), -Z, rake); staves(hi, .34, .10, .02, 4.50, [(0, 3.6, 4, 6.0), (DW-3.6, DW, 4, 6.0)], mat=oak, key='dgab', soot=lambda P: .5*np.exp(-((P[..., 1]-9.3)/.9)**2)*np.exp(-(P[..., 0]/1.4)**2)); s.board(V(-6.3, DH+.04, -22.74), V(6.3, DH+.04, -22.74), .36, .30, UP, oak, ch=.04, tone=.45, seg=7); band(s, V(-6.1, DH+.04, -22.89), V(6.1, DH+.04, -22.89), .27, UP, -Z, 0, 0, .012, 'Reds')
    s.board(V(-3.3, 7.75, -22.72), V(3.3, 7.75, -22.72), .26, .14, UP, oak, tone=.42); bk = W['back']; g = Wall(s, bk.a, bk.b, Z, rake); staves(g, .34, .10, .02, DH, mat=oak, key='dgb'); s.board(bk.at(2.8, 7.75, .1), bk.at(DW-2.8, 7.75, .1), .26, .14, UP, oak, tone=.42)
    ridgeboards(s, r, oak); barges(s, r, (-1, 1), .40, 'Tar', 'dragon', 0, 'Reds', 1.45)
    # ---- inside: boards above and below a red rail, posts where the beams stood, rafters over the trusses already there
    z0 = 22.5; ins = [Wall(s, V(5.98, 0, 22.4), V(5.98, 0, -22.4), -X, DH), Wall(s, V(-5.98, 0, -22.4), V(-5.98, 0, 22.4), X, DH), Wall(s, V(-6, 0, 22.44), V(6, 0, 22.44), -Z, DH), Wall(s, V(6, 0, -22.44), V(2.55, 0, -22.44), Z, DH), Wall(s, V(-2.55, 0, -22.44), V(-6, 0, -22.44), Z, DH)]
    sm = lambda P: np.clip((P[..., 1]-4)/9, 0, .5)+.05
    for i, u in enumerate(ins):
        staves(Wall(s, u.a, u.b, u.out, 1.15), .34, .05, .06, .04, mat='Oak', key=('dl', i), ch=.01); staves(u, .42, .05, .04, 1.15, mat='Oak', key=('do', i), soot=sm, ch=.01); s.board(u.at(0, 1.17, .07), u.at(u.L, 1.17, .07), .16, .06, UP, 'Oak', ch=.014, tone=.42, seg=max(2, int(u.L/2.5))); n = max(1, int(u.L/5)); e = np.linspace(.03, u.L-.03, n+1); [band(s, u.at(p, 1.17, .10), u.at(p_, 1.17, .10), .11, UP, u.out, 0, p, .008, 'Reds') for p, p_ in zip(e, e[1:])]
    for z, o in ((22.44, -Z), (-22.44, Z)): g = Wall(s, *((V(-6, 0, z), V(6, 0, z)) if z > 0 else (V(6, 0, z), V(-6, 0, z))), o, lambda t: DH+.04+np.minimum(t, 12-t)*DT+.06); staves(g, .40, .05, .04, DH-.1 if z > 0 else 4.1, [] if z > 0 else [(0, 3.45, 4, 5.9), (8.55, 12, 4, 5.9)], mat='Oak', key=('dig', z), soot=sm, ch=.01)
    for i in range(7):
        z = 3+6*i-22.5
        for f in (-1, 1):
            x = f*5.6; s.board(V(x, 0, z), V(x, .24, z), .56, .56, X, 'Stone', ch=.05, tone=.45, warp=.004, seg=1); s.board(V(x, .2, z), V(x, 5.95, z), .40, .40, X, 'Oak', ch=.075, tone=.44, seed=('dp', i, f), seg=7, warp=.004)
            for y in (.44, 1.60, 3.30): s.board(V(x-.22, y, z), V(x+.22, y, z), .06, .44, UP, 'Gilt', ch=.008, tone=.5, seg=1, warp=.001)
            for n, row in ((-X*f, 2), (-Z, 1), (Z, 3)): band(s, V(x, 1.66, z)+n*.20, V(x, 3.24, z)+n*.20, .24, np.cross(n, UP), n, row, .3*i, .010, 'Reds'); band(s, V(x, 3.6, z)+n*.20, V(x, 5.0, z)+n*.20, .22, np.cross(n, UP), n, 0, .2*i, .008)
            for g in (-1, 1): s.board(V(x, 4.75, z+g*.16), V(x, 5.88, z+g*1.25), .20, .16, X, 'Oak', ch=.025, tone=.4, bow=V(0, .1, -g*.1), seg=4, soot=.1)
            u = lambda q_: r.under(q_)-.17; s.board(V(f*6., u(6.), z), V(f*.05, u(.05), z), .26, .22, Z, 'Oak', ch=.03, tone=.36, seg=6, soot=.35)
        s.board(V(-3.0, 7.75, z), V(3.0, 7.75, z), .24, .20, UP, 'Oak', ch=.03, tone=.4, seg=4, soot=.3)
    for f in (-1, 1):
        s.board(V(f*5.6, 6.0, -22.3), V(f*5.6, 6.0, 22.3), .24, .28, UP, 'Oak', ch=.03, tone=.42, seg=16, soot=.15)
        for x_ in (3.4, 1.5): s.board(V(f*x_, r.under(x_)-.12, -23.4), V(f*x_, r.under(x_)-.12, 23.4), .18, .18, unit(V(f, -DT, 0)), 'Oak', ch=.025, tone=.36, soot=.35, seg=12)
        if q < 2:
            for z in np.linspace(-23.4, 23.4, 60 if q == 0 else 20): s.pole([V(f*6.5, r.under(6.5), z), V(f*3.2, r.under(3.2)-.01, z), V(0, r.under(0), z)], .058, .048, 'Oak', k=6, tone=.32, soot=.4, cap=False, seed=z)
    s.board(V(0, r.under(0)-.16, -23.4), V(0, r.under(0)-.16, 23.4), .22, .20, UP, 'Oak', ch=.03, tone=.36, soot=.4, seg=8)
    return s
def danecroft(q):
    """7 x 10 x 3: tarred staves under thatch, hogbacked; the door in the long side (local +x), dragons small on the gable."""
    s, W, r = build(q, 7., 10., 3., 'stave', tan=.86, doors=[('right', 0, 1.4, 2.0)], wins=[('right', -3.75, 1.2, .7, .75, 1), ('right', 3.75, 1.2, .7, .75, 1)], oak='Tar', sag=-.32, moss=.7, seed=61, horn='dragon', carve=0, carved='Reds', row=2, verge=.7, over=.62, wide=.24); return s
def danelong(q):
    """The jarl's hall of 871 from outside: 10 x 26 x 4.8, its great door 4 x 3.2 in the long side (local +x)."""
    s, W, r = build(q, 10., 26., 4.8, 'stave', 'Shingle', tan=.80, wins=[('right', z, 1.7, .8, .9, 1) for z in (-10.6, -6.6, 6.6, 10.6)]+[('front', -2.6, 1.7, .8, .9, 1), ('front', 2.6, 1.7, .8, .9, 1), ('back', -2.6, 1.7, .8, .9, 0), ('back', 2.6, 1.7, .8, .9, 0)], oak='Tar', sag=-.62, moss=.4, seed=67, horn='dragon', carve=0, carved='Reds', wide=.36, over=.75, verge=1.); u = W['right']; c = 13.
    leaf(s, u, c-2, c-.01, .10, 3.2, .17, 6, 'dl1', -1, 0, 4, True, 'Oak'); leaf(s, u, c+.01, c+2, .10, 3.2, .17, 6, 'dl2', 1, 0, 4, True, 'Oak')
    for f in (-1, 1): p = u.at(c+f*2.2, 0, .16); n0 = mark(s); s.board(p, p+UP*3.6, .40, .40, Z, 'Tar', ch=.04, tone=.44, seg=5); grime(s, n0); band(s, p+X*.20+UP*.35, p+X*.20+UP*3.2, .30, Z, X, 2, .2*f, .014, 'Reds'); dragon(s, p+UP*3.75+X*.05, V(0, 0, f), .62, .12, 'Tar'); s.board(p+UP*.28-Z*.22, p+UP*.28+Z*.22, .09, .44, UP, 'Gilt', ch=.01)
    s.board(u.at(c-2.6, 3.45, .18), u.at(c+2.6, 3.45, .18), .42, .40, UP, 'Tar', ch=.04, tone=.46, seg=5); band(s, u.at(c-2.0, 3.45, .38), u.at(c+2.0, 3.45, .38), .32, UP, X, 3, 0, .014, 'Reds'); return s
# ================================================================== the Mercian farm
def farmlong(q):
    s, W, r = build(q, 8., 16., 3.2, 'daub', tan=.62, thick=.24, doors=[('front', 0, 1.5, 2.1), ('right', 1.2, 1.36, 2.05)], wins=[('front', -2.6, 1.25, .7, .75, 1), ('front', 2.6, 1.25, .7, .75, 1), ('right', -4.6, 1.25, .7, .75, 1), ('right', 5.2, 1.25, .7, .75, 0)], seed=71, moss=.85, hip=(0, 2.2), gap=1.75, sag=.14); return s
def farmbarn(q):
    s, W, r = build(q, 8., 9., 3.2, 'stave', tan=.86, wins=[('front', -2.7, 1.3, .6, .7, 0), ('front', 2.7, 1.3, .6, .7, 0)], doors=[('front', 0, 2.2, 2.3)], seed=73, moss=.9, sag=.12, verge=.65); return s
def farmstore(q):
    s, W, r = build(q, 8., 6., 3.2, 'daub', tan=.86, doors=[('front', 0, 1.5, 2.1)], wins=[('front', -2.6, 1.25, .7, .75, 1), ('front', 2.6, 1.25, .7, .75, 0)], seed=79, moss=.6, hip=(0, 0), gap=1.6); return s
# ================================================================== St Cuthred's
def abbey(q):
    """Shingles over the nave and both cloister walks, at the old roofs' pitch; the model's middle is world z 22. A slinger stands on the east walk's eave: it stays low."""
    s = Shop(q)
    for x, z, w, d, h, tan, over, verge, seed in ((0, 8, 10., 9., 6.02, .42, .42, .78, 91), (-10, -7, 7.2, 16.2, 3.98, .36, .38, .40, 92), (10, -7, 7.2, 16.2, 3.98, .36, .38, .40, 93)):
        b = Shop(q); r = Roof(w, d, h, tan=tan, over=over, verge=verge, thick=.11, sag=.05, seed=seed); r.build(b, 'Shingle', moss=.5 if x else .25, roll=False, soot=.2 if x else .5); ridgeboards(b, r); barges(b, r, (-1, 1), .24, 'OakGrey', 'none', 1, 'Carved')
        for f in (-1, 1):
            b.board(V(f*(r.X-.06), r.eave-.10, -r.Z+.05), V(f*(r.X-.06), r.eave-.10, r.Z-.05), .20, .07, UP, 'OakGrey', ch=.012, tone=.45, seg=int(d/1.5))
            if q < 2:
                for zz in np.linspace(-d/2+.2, d/2-.2, int(d/.8)): b.board(V(f*(w/2-.1), r.eave-.02, zz), V(f*(r.X-.12), r.eave-.10, zz), .12, .12, Z, 'OakGrey', tone=.36, soot=.2)
        if x:
            for k, u in shell(b, w, d, h).items():
                if k in ('front', 'back'): gable(u, r, h, 'rubble', (seed, k), struts=False); b.board(u.at(-.05, h+.06, .04), u.at(w+.05, h+.06, .04), .20, .16, UP, 'OakGrey', ch=.02, tone=.42, seg=4)
            cross(b, V(0, r.ridge-.05, -r.Z+.12), .62)
        for P, N, U, C, M in b.f: s.f.append((P+V(x, 0, z), N, U, C, np.full(len(P), s.m(b.names[int(M[0])]))))
    for f in (-1, 1):                                                # an oak eave and a shingle lip over the arcade's stone band
        z = np.linspace(-14.75, .75, (20, 6, 2)[q]+1); a = np.stack([np.stack([V(f*6.6, 4.25, k), V(f*5.7, 4.17, k), V(f*4.60, 4.03, k)]) for k in z]); a[..., 1] += .012*wave(a, .6, 4); U = np.stack([np.stack([V(k, 0), V(k, -.9), V(k, -2.0)]) for k in z]); up = np.dot(np.cross(a[1, 0]-a[0, 0], a[0, 1]-a[0, 0]), UP) > 0; s.grid(a, U, 'Shingle', flip=not up, moss=.4); s.grid(a-UP*.07, U, 'OakGrey', flip=bool(up), soot=.2)
        e = a[:, -1]; s.grid(np.stack([e, e-UP*.07], 1), np.stack([np.stack([z, 0*z], 1), np.stack([z, 0*z-.07], 1)], 1), 'Shingle', N=np.broadcast_to(-X*f, (len(z), 2, 3)), flip=np.dot(np.cross(Z, -UP), -X*f) < 0)
        s.board(V(f*4.84, 3.83, -14.7), V(f*4.84, 3.83, .7), .26, .12, UP, 'OakGrey', ch=.02, tone=.42, seg=12); band(s, V(f*4.78, 3.83, -14.6), V(f*4.78, 3.83, .6), .19, UP, -X*f, 1, 0, .010)
        if q < 2:
            for k in np.linspace(-14.5, .5, 19): s.board(V(f*4.95, 3.99, k), V(f*4.64, 3.96, k), .09, .10, Z, 'OakGrey', tone=.4)
    return s
KIT = dict(AbbeyRoofs=(abbey, 9), BurhHall=(burh_out, 18), BurhHallIn=(burh_in, 14), FeastTable=(feast, 2), HighTable=(lambda q: feast(q, 10., 1.1, .80), 2), FeastBench=(form, 1.5), Bakehouse=(bakehouse, 9), Oven=(oven, 3), BurhHouse=(burhhouse, 8), Stable=(stable, 9), Kennel=(kennel, 5), Chapel=(chapel, 9), Palisade=(stakes, 5), BurhGate=(gate, 7), DaneHall=(danehall, 14), DaneCroft=(danecroft, 8), DaneLonghall=(danelong, 12), FarmLonghouse=(farmlong, 9), FarmBarn=(farmbarn, 8), FarmStore=(farmstore, 8))
