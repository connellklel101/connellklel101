"""Every painted map of the Sea-Wolf except the baked head. blender -b -t 8 -P ship_paint.py -- [hull timber post rope sail shield]
Base colour is sRGB, _Normal is OpenGL (+Y), _Finish is R metallic, G occlusion, A smoothness (B: the sail's freedom to move)."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ship_lib import *
import time
F = np.float32
def noise(h, w, lx, ly, seed):
    """Periodic noise, about -1..1 (sigma .5), with features lx wide and ly tall in pixels."""
    r = np.random.default_rng(seed); q = np.fft.rfft2(r.standard_normal((h, w)).astype(F)); fy = np.fft.fftfreq(h)[:, None]; fx = np.fft.rfftfreq(w)[None]
    q *= np.exp(-2*(np.pi**2)*((fx*lx*.35)**2+(fy*ly*.35)**2)); q[0, 0] = 0; a = np.fft.irfft2(q, (h, w)).astype(F); return a/(2*a.std())
def save(name, a, srgb=False):
    h, w = a.shape[:2]; im = bpy.data.images.new(name, w, h, alpha=True, is_data=True); im.alpha_mode = 'CHANNEL_PACKED'
    if a.shape[2] == 3: a = np.concatenate([a, np.ones((h, w, 1), F)], 2)
    im.pixels.foreach_set(np.clip(a, 0, 1).astype(F).ravel()); im.file_format = 'PNG'; im.filepath_raw = FINAL+name+'.png'; im.save(); bpy.data.images.remove(im)
def normals(H, px, py):
    """H metres; px, py pixels a metre."""
    gx = (np.roll(H, -1, 1)-np.roll(H, 1, 1))*.5*px; gy = np.gradient(H, axis=0)*py; n = np.stack([-gx, -gy, np.ones_like(H)], 2); return n/np.linalg.norm(n, axis=2, keepdims=True)*.5+.5
def finish(ao, rough, metal=0., b=0.): return np.stack([np.broadcast_to(np.asarray(x, F), ao.shape) for x in (metal, ao, b, 1-rough)], 2)
mix = lambda a, c, t: a+(np.asarray(c, F)-a)*np.clip(t, 0, 1)[..., None].astype(F)
sm = lambda x, a, b: (lambda q: q*q*(3-2*q))(np.clip((x-a)/(b-a), 0, 1))
def wood(v, n1, n2, ring=.0042, pith=-.05, deep=.03):
    """Latewood 0..1 of a sawn face: v metres across, n1 and n2 slow noises along the grain."""
    r = np.sqrt((v-pith+.016*n1)**2+(deep+.022*n2)**2)/ring; s = r-np.floor(r); return np.where(s < .74, (s/.74)**1.5*.55, 1-(s-.74)/.26).astype(F)
def cracks(n, mask, wide=.05): return (np.clip(1-np.abs(n)/wide, 0, 1)*np.clip(mask*2.2-.75, 0, 1)).astype(F)

def hull():
    W, R = 8192, 2048; ph = R/10; rng = np.random.default_rng(12); r = np.arange(R); j = np.minimum((r+.5)//ph, 9).astype(int); v = (((r+.5)/ph-j)-.03)/.94; s = ((np.arange(W)+.5)/W*2-1)*HALF
    px, py = 4096/HALF, ph*.94/.27; N_ = lambda lx, ly, k: noise(R, W, lx*px, ly*py, k)
    T = np.zeros((10, W), F); Y = np.zeros((2, 10, W), F); vis = np.zeros(10); RS = np.full((10, W), 9., F); UP = np.full((10, W), 9., F); plk = np.zeros((10, W), int); scarf = np.full((R, W), 9., F)
    riv = []
    for k in range(10):
        a, c = plank(k); t, L = run(k); T[k] = np.sign(s)*np.interp(np.abs(s), L, t); Y[0, k] = surf(T[k], a)[:, 1]; Y[1, k] = surf(T[k], c)[:, 1]; vis[k] = (GB[k+1]-LAP/GIRTH-a)/(c-a) if k < 9 else 1.02
        q = np.arange(RIVET/2, L[-1]-.10, RIVET); riv.append(np.interp(q, L, t)); q = np.r_[-q[::-1], q]; i = np.clip(np.searchsorted(q, s), 1, len(q)-1); RS[k] = np.minimum(np.abs(s-q[i-1]), np.abs(s-q[i]))
        cuts = np.sort([-4.1+(k*1.9)%2.3+rng.normal(0, .15), -.6+(k*1.35) % 2.2-.7+rng.normal(0, .15), 2.9+(k*1.7) % 2.1+rng.normal(0, .1)]); plk[k] = np.searchsorted(cuts, s)+k*5
        m = j == k
        for x0 in cuts: scarf[m] = np.minimum(scarf[m], np.abs(s[None]-x0-.085*(v[m, None]-.5)*2))
    for k in range(9):                                            # where the strake above has its rivets, on this strake's own metres
        t, L = run(k); q = np.interp(riv[k+1], t, L); q = np.r_[-q[::-1], q]; i = np.clip(np.searchsorted(q, s), 1, len(q)-1); UP[k] = np.minimum(np.abs(s-q[i-1]), np.abs(s-q[i]))
    V = np.broadcast_to(v[:, None], (R, W)).astype(F); y = (Y[0][j]*(1-V)+Y[1][j]*V).astype(F); pk = plk[j]; tone = rng.normal(0, 1, 60).astype(F)[pk]; hue = rng.normal(0, 1, 60).astype(F)[pk]
    vm = V*.27+rng.uniform(0, .2, 60).astype(F)[pk]; slow1, slow2 = N_(1.3, .5, 1), N_(.9, .4, 2); late = wood(vm, slow1, slow2, pith=.1); fib = N_(.12, .0035, 3); fib2 = N_(.5, .008, 4); blot = N_(.45, .22, 5); blot2 = N_(.12, .08, 6); fine = N_(.02, .02, 7); drip = N_(.028, 2.5, 8); drip2 = N_(.10, 3., 9)
    ck = cracks(N_(.7, .012, 10), N_(.5, .05, 11), .06); adze = N_(.075, .05, 12)
    vi = vis[j][:, None].astype(F); lapd = np.clip(vi-V, 0, 1)*.27; under = np.exp(-lapd/.016)*(V < vi+.02)*(j[:, None] < 9); hid = V > vi+.02
    rv = np.hypot(RS[j], (V-RV)*.27); on = sm(rv, .0135, .0105); ring_ = np.exp(-((rv-.017)/.006)**2); paint_riv = on*(j[:, None] < 2)
    groove = np.exp(-(((V-.185)*.27)/.0022)**2)+np.exp(-(((V-.225)*.27)/.0022)**2); sc = np.exp(-(scarf/.0028)**2)
    # frieze cut into the sheer strake towards stem and stern
    top = (j == 9)[:, None]; b = (V-.55)/.27; am = sm(np.abs(s), 5.0, 5.05)[None]*sm(-np.abs(s), -7.22, -7.17)[None]; kn = braid(np.abs(np.broadcast_to(s, (R, W))).astype(F), b/.92, L=.25, w=.155); inside = top*am*sm(-np.abs(b), -1.04, -1.0); line = top*am*np.exp(-((np.abs(b)-1.12)/.055)**2)
    H = .00030*fib+.00045*(late-.4)+.0009*adze*.6+.0004*fine*.3-.0016*ck-.0016*groove*(1-inside)-.0022*sc-.0012*ring_+.0035*on*(j[:, None] < 2)-.0042*inside*(1-kn)-.003*line-.0008*(blot2 > .7)
    wet = sm(-(y+.045*drip+.05*blot+.02*fine), -.02, .10); weed = sm(-(y+.10*blot+.06*blot2), .17, .36); salt = np.exp(-((y-.10-.05*blot-.05*drip2)/.085)**2)*np.clip(.55+.6*fine+.5*drip+.45*blot2, 0, 1); high = sm(y, .15, .75)
    col = np.tile(np.array([.435, .325, .225], F), (R, W, 1)); col *= (1+.085*tone+.10*fib2*.7+.13*fib*.6-.24*(late-.35))[..., None]; col = col*(1+hue[..., None]*np.array([.02, 0, -.03], F))
    tar = np.clip(.50+.45*blot+.28*drip2+.45*under-.42*high+.25*wet, 0, 1); col = mix(col, [.175, .125, .090], tar*.86); col = mix(col, [.56, .505, .43], np.clip(high*.42+.35*blot2-.05, 0, .55)*(1-tar*.6)*np.clip(1-late*.6, 0, 1))
    rust = np.exp(-(UP[j]/.012)**2)*np.exp(-np.clip(vi-V, 0, 1)/.30)*(~hid)*np.clip(.55+.6*drip2, 0, 1)*(j[:, None] < 9); col = mix(col, [.245, .115, .060], np.clip(rust*.62+ring_*.55, 0, .8)); col = mix(col, [.17, .15, .14], paint_riv)
    col = mix(col, [.60, .50, .37], np.exp(-((V-.012)/.022)**2)*np.clip(.5+.9*fib2+.4*blot2, 0, 1)*.42*(1-wet))       # rubbed lower edges
    red = inside*(kn > .45)*np.clip(.55+.8*blot2+.5*fine, 0, 1); col = mix(col, [.12, .085, .065], inside*(1-kn)*.85+line*.6); col = mix(col, [.52, .19, .115], red*.62)
    col = mix(col, [.66, .63, .585], salt*.55); col *= (1-.42*wet)[..., None]; col = mix(col, [.135, .150, .080], weed*np.clip(.55+.6*fine+.4*drip, 0, 1)*.8); barn = sm(N_(.018, .018, 21)+.6*N_(.5, .3, 22), 1.15, 1.35)*weed; col = mix(col, [.56, .54, .47], barn*.8); H = H+.003*barn
    ao = 1-.62*under-.30*np.clip(groove, 0, 1)*.6-.5*sc-.55*ck-.55*inside*(1-kn); ao = np.clip(ao, .12, 1); col *= (.62+.38*ao)[..., None]
    rough = np.clip(.74-.12*tar-.30*wet*(1-weed*.5)+.10*salt+.06*fine-.10*fib2*.3, .22, .95); rough = np.where(paint_riv > .5, .55, rough)
    fold = lambda A: np.concatenate([A[:, W//2:], A[:, :W//2][:, ::-1]])
    save('ShipHull', fold(col)); save('ShipHull_Finish', finish(fold(ao.astype(F)), fold(rough.astype(F)), fold(paint_riv.astype(F))*.6)); save('ShipHull_Normal', normals(fold(H), px, py))

def timber():
    S = 4096; P = S/SHEET; N_ = lambda lx, ly, k: noise(S, S, lx*P, ly*P, k); v = (np.arange(S)+.5)/S; px = P; py = S/_tot
    slow1, slow2 = N_(1.3, .4, 31), N_(.9, .35, 32); fib = N_(.10, .0028, 33); fib2 = N_(.45, .007, 34); blot = N_(.35, .20, 35); blot2 = N_(.09, .07, 36); fine = N_(.012, .012, 37); ck = cracks(N_(.7, .012, 38), N_(.55, .06, 39), .055); adze = N_(.07, .045, 40)
    col = np.zeros((S, S, 3), F); H = np.zeros((S, S), F); ao = np.ones((S, S), F); rough = np.full((S, S), .7, F); metal = np.zeros((S, S), F); u = (np.arange(S)+.5)/P; rg = np.random.default_rng(5)
    base = {'deck': (.485, .415, .325), 'benc': (.50, .405, .295), 'in': (.315, .235, .165), 'fram': (.375, .285, .20), 'tar': (.150, .115, .090), 'rail': (.40, .30, .205), 'carv': (.38, .28, .19), 'spar': (.52, .40, .265), 'end': (.42, .32, .225)}
    for name, (a, b, w) in STRIP.items():
        q = (v >= a) & (v < b); c = ((v[q]-a)/(b-a)); C = np.broadcast_to(c[:, None], (q.sum(), S)).astype(F); k = next(k for k in base if name.startswith(k)); pith = rg.uniform(-.08, w+.08); late = wood(C*w, slow1[q], slow2[q], rg.uniform(.0036, .0055), pith)
        if name == 'end': R_ = np.hypot(((u[None] % .5)-.25)+.01*blot2[q], (C-.5)*w-.09+.01*blot2[q])/.0042; f = R_-np.floor(R_); late = np.where(f < .7, f*.7, 1-(f-.7)/.3)
        edge = np.minimum(C, 1-C)*w; co = np.tile(np.array(base[k], F), (q.sum(), S, 1))*(1+rg.normal(0, .05)); f1 = 1+.10*fib2[q]*.8+.15*fib[q]*.6-.30*(late-.35)+.07*blot[q]; co *= f1[..., None]; h = .00028*fib[q]+.0005*(late-.4)+.0006*adze[q]*.5-.0015*ck[q]; o = 1-.55*ck[q]; ro = .74+.05*fine[q]-.05*fib2[q]*.4
        if k in ('deck', 'benc'):
            wear = np.clip(.45+.6*blot[q], 0, 1)*sm(edge, .02, .07); co = mix(co, [.60, .54, .455], wear*.42*(1-late*.5)); dirt = np.clip(np.exp(-edge/.011)*.75+np.clip(blot2[q]*.8-.25, 0, .5), 0, .9); co = mix(co, [.20, .165, .13], dirt*.75); ro -= .10*wear; o -= .45*np.exp(-edge/.006)
            salt = np.clip(blot2[q]+.6*fine[q]-.55, 0, 1); co = mix(co, [.66, .64, .60], salt*.28)
        if k in ('in', 'fram', 'rail', 'carv'):
            t_ = np.clip(.45+.55*blot[q]+.3*np.exp(-edge/.02), 0, 1); co = mix(co, [.165, .120, .085], t_*.72); ro -= .10*t_; co = mix(co, [.55, .46, .345], np.exp(-edge/.006)*np.clip(.4+.8*fib2[q], 0, 1)*.4)
        if k == 'in':                                             # roves of the lap rivets, 22 to the sheet
            du = np.abs((u*22/SHEET) % 1-.5)*SHEET/22; d = np.hypot(du[None], (C-.90)*w); rv = sm(d, .0125, .0100); h += .0030*rv+.002*sm(d, .0055, .004); co = mix(co, [.23, .125, .075], np.exp(-(du[None]/.016)**2)*np.exp(-np.abs(.90-C)/.16)*(C < .92)*.55); co = mix(co, [.20, .17, .15], rv); metal[q] = rv*.55; ro = ro*(1-rv)+.6*rv; o -= .3*np.exp(-((d-.015)/.004)**2)
        if k == 'tar': co = mix(co, [.26, .20, .15], np.clip(blot2[q]*.7+fib2[q]*.4-.15, 0, .5)); ro = .52+.12*blot[q]+.05*fine[q]
        if k == 'rail': pol = np.clip(.5+.5*blot[q], 0, 1)*sm(edge, .01, .05); co = mix(co, [.47, .35, .235], pol*.5); ro -= .18*pol
        if k == 'spar': co = mix(co, [.30, .215, .145], np.clip(blot[q]*.5+blot2[q]*.35-.05, 0, .6)); co = mix(co, [.60, .54, .45], np.clip(-blot[q]*.5, 0, .4)); ro = .66+.06*fine[q]
        if k == 'carv': kn = braid(np.broadcast_to((u*16/SHEET*.25)[None], C.shape), (C-.5)/.40*.92, L=.25, w=.155); m = (np.abs(C-.5) < .42); h -= .0035*(1-kn)*m; co = mix(co, [.11, .085, .065], (1-kn)*m*.8); co = mix(co, [.50, .19, .12], (kn > .45)*m*np.clip(.5+blot2[q]*.7, 0, 1)*.5); o -= .5*(1-kn)*m
        if name == 'end': co *= .78; ro += .1
        co = mix(co, [.09, .07, .055], ck[q]*.8); o = np.clip(o, .1, 1); col[q] = co*(.66+.34*o)[..., None]; H[q] = h; ao[q] = o; rough[q] = np.clip(ro, .25, .95)
    save('ShipTimber', col); save('ShipTimber_Finish', finish(ao, rough, metal)); save('ShipTimber_Normal', normals(H, px, py))

def posts():
    from ship_hull import SHOT
    S = 2048; ph = S/5; px, py = S/SHOT, ph/.60; N_ = lambda lx, ly, k: noise(S, S, lx*px, ly*py, k); r = np.arange(S); row = np.minimum((r+.5)//ph, 4).astype(int); c = np.clip(((r+.5)/ph-row-.012)/.976, 0, 1); u = (np.arange(S)+.5)/S*SHOT
    D = u[None]+np.where(row < 2, row, row-2)[:, None]*SHOT; C = np.broadcast_to(c[:, None], (S, S)).astype(F); y = np.zeros((S, S), F); LN = {}
    for w, m in (('bow', row < 2), ('stern', row >= 2)): P, d, _ = post(w, 400, 5); LN[w] = d[-1]; y[m] = np.interp(D[m], d, P[:, 0, 1])
    end = np.where(row < 2, LN['bow'], LN['stern'])[:, None]; slow1, slow2 = N_(1.2, .3, 51), N_(.8, .3, 52); late = wood((C-.5)*.5, slow1, slow2, .0045, -.1, .06); fib = N_(.09, .004, 53); fib2 = N_(.4, .012, 54); blot = N_(.35, .25, 55); blot2 = N_(.08, .07, 56); fine = N_(.012, .012, 57); ck = cracks(N_(.6, .02, 58), N_(.5, .07, 59), .06); adze = N_(.05, .05, 60)
    side = np.where(C < .5, C-.25, C-.75); b = side/.130; lo = np.where(row < 2, 2.10, 2.10)[:, None]; hi = np.where(row < 2, 9., end[:, 0]-.10)[:, None]; pan = sm(D, lo, lo+.02)*sm(-D, -hi, -hi+.03); taper = np.clip((end-D)/1.2, .55, 1); kn = braid(D.astype(F), b*.92, L=.25, w=.155); ins = pan*sm(-np.abs(b), -1.03, -.99); line = np.exp(-((np.abs(b)-1.14)/.06)**2)*sm(D, 1.7, 1.75)
    H = .0003*fib+.0005*(late-.4)+.0007*adze*.6-.0018*ck-.0055*ins*(1-kn)-.0028*line; wet = sm(-(y+.05*blot+.03*blot2), -.02, .10); weed = sm(-(y+.10*blot), .18, .38); salt = np.exp(-((y-.13-.07*blot)/.10)**2)*np.clip(.5+.7*fine+.5*blot2, 0, 1); up = sm(y, .5, 1.3)
    col = np.tile(np.array([.44, .345, .25], F), (S, S, 1))*(1+.09*fib2+.09*fib-.26*(late-.35))[..., None]; tar = np.clip(.75-.62*up+.35*blot+.2*wet, 0, 1); col = mix(col, [.165, .120, .088], tar*.85); col = mix(col, [.575, .52, .445], np.clip(up*.35+.35*blot2-.05, 0, .5)*(1-.6*tar))
    col = mix(col, [.13, .095, .072], ins*(1-kn)*.88+line*.6); col = mix(col, [.52, .185, .115], ins*(kn > .45)*np.clip(.5+.8*blot2+.4*fine, 0, 1)*.6); edgew = np.exp(-((np.abs(np.abs(C-.5)-.5)-.0)/.02)**2)+np.exp(-((C-.5)/.03)**2); col = mix(col, [.58, .47, .345], edgew*np.clip(.4+.6*fib2, 0, 1)*.35*up)
    col = mix(col, [.66, .63, .585], salt*.5); col *= (1-.42*wet)[..., None]; col = mix(col, [.135, .150, .080], weed*np.clip(.6+.6*fine, 0, 1)*.8); col = mix(col, [.09, .07, .055], ck*.8); ao = np.clip(1-.55*ck-.6*ins*(1-kn)-.35*line, .1, 1); col *= (.62+.38*ao)[..., None]; rough = np.clip(.74-.12*tar-.28*wet+.08*salt+.05*fine-.08*ins*kn, .25, .95)
    save('ShipPost', col); save('ShipPost_Finish', finish(ao.astype(F), rough.astype(F))); save('ShipPost_Normal', normals(H, px, py))

def rope():
    S = 1024; u = (np.arange(S)+.5)/S; U, V = np.meshgrid(u, u); q = (3*U+V) % 1; d = np.abs(q-.5)*2; h = np.sqrt(np.clip(1-d**2, 0, 1)); fib = noise(S, S, 60, 5, 71); y_ = np.arange(S); fr = np.empty((S, S), F)
    for k in range(S): fr[k] = np.roll(fib[k], -int(k*1.2) % S)                       # fibres run nearly along the rope, across the lay of the strands
    n = noise(S, S, 90, 90, 72); col = np.tile(np.array([.545, .445, .315], F), (S, S, 1))*(1+.17*fr+.10*n)[..., None]; col = mix(col, [.20, .15, .10], (1-h)**1.6*.9); H = .0028*h+.00025*fr; ao = np.clip(.25+.8*h, 0, 1)
    save('ShipRope', col); save('ShipRope_Finish', finish(ao.astype(F), np.full((S, S), .86, F))); save('ShipRope_Normal', normals(H, S/.09, S/.065))

def inside_poly(X, Y, pts):
    p = np.asarray(pts, float); q = np.roll(p, -1, 0); o = np.zeros(X.shape, bool)
    for (x0, y0), (x1, y1) in zip(p, q):
        if y0 == y1: continue
        o ^= ((y0 > Y) != (y1 > Y)) & (X < (x1-x0)*(Y-y0)/(y1-y0)+x0)
    return o
def soft(a, n=2):
    for _ in range(n): a = (a+np.roll(a, 1, 0)+np.roll(a, -1, 0)+np.roll(a, 1, 1)+np.roll(a, -1, 1))/5
    return a
def segd(X, Y, pts):
    d = np.full(X.shape, 9., F); p = np.asarray(pts, float)
    for a, b in zip(p[:-1], p[1:]): e = b-a; t = np.clip(((X-a[0])*e[0]+(Y-a[1])*e[1])/(e@e), 0, 1); d = np.minimum(d, np.hypot(X-a[0]-t*e[0], Y-a[1]-t*e[1]))
    return d
def emblem(X, Y):
    """Two wolves back to back in an oath-ring: the two bloods. X, Y in ring radii; returns paint 0..1."""
    x = np.abs(X); head = [(0, .33), (.045, .47), (.10, .70), (.205, .50), (.30, .475), (.385, .40), (.60, .335), (.715, .315), (.745, .255), (.70, .195), (.52, .165), (.36, .105), (.285, .045), (.40, .035), (.56, .035), (.635, .085), (.665, .005), (.60, -.065), (.44, -.105), (.32, -.155), (.385, -.285), (.255, -.255), (.31, -.42), (.185, -.375), (.21, -.545), (.10, -.475), (.055, -.66), (0, -.56)]
    a = soft(inside_poly(x, Y, head).astype(F)); a = np.maximum(a, soft(inside_poly(x, Y, [(.625, .19), (.60, .085), (.565, .18)]).astype(F))); a = np.maximum(a, soft(inside_poly(x, Y, [(.50, .03), (.525, .115), (.56, .03)]).astype(F))); a = np.maximum(a, soft(inside_poly(x, Y, [(.475, .16), (.455, .10), (.43, .14)]).astype(F)))
    cut = lambda pts, w: np.clip((segd(x, Y, pts)-w)/.006, 0, 1)
    eye = np.clip((np.hypot((x-.345)/1.5, Y-.335+.25*(x-.345))-.020)/.006, 0, 1); a *= eye
    for pts, w in (([(.025, .30), (.025, -.50)], .010), ([(.10, .585), (.125, .47), (.19, .43), (.27, .42)], .007), ([(.42, .30), (.56, .265), (.68, .255)], .006), ([(.10, .30), (.16, .12), (.12, -.08), (.17, -.27)], .008), ([(.185, -.02), (.215, -.14), (.27, -.22)], .008), ([(.09, .06), (.075, -.18), (.105, -.36)], .008)): a *= cut(pts, w)
    t = np.linspace(.3, 9.5, 40); a *= cut(np.stack([.225+.060*(1-t/11)*np.cos(t), .175+.060*(1-t/11)*np.sin(t)], 1), .006)
    R = np.hypot(X, Y); an = np.arctan2(X, Y); kn = braid((an+np.pi).astype(F)*8/np.pi*.25, ((R-.93)/.115*.92).astype(F), L=.25, w=.17); ring = (np.abs(R-.93) < .125)*sm(kn, .30, .5); ring = np.maximum(ring, np.maximum(sm(-np.abs(R-1.075), -.018, -.010), sm(-np.abs(R-.785), -.015, -.008))); return np.maximum(a, ring)
STRIPES = 9
def sail():
    S = 2048; W_, H_ = 6.2, 3.55; px, py = S/W_, S/H_; u = (np.arange(S)+.5)/S; U, V = np.meshgrid(u, u); U = U.astype(F); V = V.astype(F); N_ = lambda lx, ly, k: noise(S, S, lx*px, ly*py, k)
    q = U*STRIPES; k = np.minimum(q.astype(int), STRIPES-1); e = np.minimum(q-k, k+1-q)*W_/STRIPES; blot, blot2, blot3 = N_(.9, .7, 81), N_(.22, .2, 82), N_(2.2, 1.6, 83); weft, warp = N_(.10, .006, 84), N_(.006, .10, 85); drip = N_(.05, 1.6, 86); fine = N_(.012, .012, 87); wob = .004*N_(.05, .25, 88)
    red = (k % 2 == 0); rg = np.random.default_rng(3); tone = rg.normal(0, .045, STRIPES)[k]; col = np.where(red[..., None], np.array([.500, .150, .105], F), np.array([.735, .655, .520], F)).astype(F)
    fade = np.clip(.40+.42*blot3+.30*blot+.35*(V-.5), 0, 1); col = np.where(red[..., None], mix(col, [.615, .330, .245], fade*.62), mix(col, [.785, .735, .635], fade*.6)); col *= (1+tone+.075*weft+.075*warp+.05*blot2)[..., None]
    col = mix(col, [.36, .275, .205], np.clip(.30*(1-V)+.33*blot-.05+.22*drip*(V < .75), 0, .42)); col = mix(col, [.80, .77, .71], np.exp(-((V-.12-.05*blot2)/.05)**2)*np.clip(.3+.5*fine+.5*drip, 0, 1)*.30)
    Xm, Ym = (U-.5)*W_, (V-.545)*H_; ground = sm(-np.hypot(Xm, Ym)/1.22, -.80, -.775)*np.clip(.80+.45*blot2+.4*fine+.3*blot, .15, 1); col = mix(col, np.array([.72, .645, .51])*(1+.07*(weft+warp))[..., None], ground*.88)      # a worn cream field under the wolves
    paint = emblem(Xm/1.22, Ym/1.22)*np.clip(.86+.42*blot2+.35*blot+.35*fine-.18*np.abs(weft), .12, 1); col = mix(col, [.145, .105, .095], paint*.86)
    seam = np.exp(-((e+wob)/.0075)**2); st = np.exp(-(((e-.017))/.0030)**2)*(np.sin(V*H_*2*np.pi/.028) > -.2); H = .0022*seam+.0010*st+.00035*(weft+warp)*.5+.0035*N_(.5, .9, 89)*.5+.0016*blot2*.4
    bands = np.zeros_like(U)
    for y0, h in ((.045, .035), (.255, .030), (.470, .030), (.962, .035)): d = np.abs(V-y0)*H_; b_ = sm(-d, -h*1.05, -h*.95); bands = np.maximum(bands, b_); H += .0022*b_; s2 = np.exp(-((d-h*.80)/.0032)**2)*(np.sin(U*W_*2*np.pi/.028) > -.2); st = np.maximum(st, s2)
    col = mix(col, col*.80, bands); col = mix(col, [.24, .18, .13], st*.60); col *= (1-.30*np.exp(-((e+wob)/.012)**2))[..., None]
    for cx, cy, w, h, a in ((.235, .36, .20, .15, .12), (.705, .195, .16, .19, -.2), (.83, .66, .14, .12, .3)):       # mends, sewn on by hand
        x_, y_ = (U-cx)*W_, (V-cy)*H_; X_, Y_ = x_*math.cos(a)+y_*math.sin(a), -x_*math.sin(a)+y_*math.cos(a); d = np.maximum(np.abs(X_)/w, np.abs(Y_)/h)+.05*blot2; m = sm(-d, -1.02, -.98); r_ = np.exp(-((d-.90)/.022)**2)*(np.sin((X_+Y_)*2*np.pi/.035) > -.1); col = mix(col, col.mean((0, 1))*np.array([.80, .86, .92]), m*.55); H += .0018*m; col = mix(col, [.20, .15, .11], r_*.7)
    free = np.sin(np.pi*np.clip(U, 0, 1))**.6*np.clip((1-V)/.55, 0, 1)**.8*(1-.55*np.clip(1-V/.10, 0, 1)*np.abs(2*U-1)); ao = np.clip(1-.35*seam-.35*st, .3, 1)
    save('ShipSail', col); save('ShipSail_Finish', finish(ao.astype(F), np.clip(.90+.04*fine-.05*paint, 0, 1).astype(F), 0, free.astype(F))); save('ShipSail_Normal', normals(H.astype(F), px, py))

def shield():
    S = 2048; u = (np.arange(S)+.5)/S; U, V = np.meshgrid(u, u); R0 = .285; M_ = R0/.43; P = S*M_; N_ = lambda lx, ly, k: noise(S, S, lx*P, ly*P, k)
    fr = np.hypot(U-.29, V-.29) < .30; X = np.where(fr, U-.29, U-.71)/M_; Y = np.where(fr, V-.29, V-.71)/M_; r = np.hypot(X, Y); an = np.arctan2(Y, X); xb = X+.42; w = .12; b = np.clip((xb/w).astype(int), 0, 6); e = np.minimum(xb-b*w, (b+1)*w-xb); rg = np.random.default_rng(8)
    slow1, slow2 = N_(.15, .8, 91), N_(.12, .6, 92); late = wood(xb+rg.uniform(0, .4, 7)[b], slow1*.6, slow2*.6, .0032, -.1, .02); fib = N_(.0022, .07, 93); fib2 = N_(.006, .3, 94); blot, blot2, fine = N_(.16, .16, 95), N_(.045, .05, 96), N_(.008, .008, 97); chips = N_(.012, .055, 98); tone = rg.normal(0, .06, 7)[b]
    woodc = np.tile(np.array([.50, .385, .265], F), (S, S, 1))*(1+tone+.13*fib+.10*fib2-.28*(late-.35))[..., None]; gap = np.exp(-(e/.0016)**2)
    whirl = (an/(2*np.pi)*6+r*1.55) % 1; arm = sm(np.abs(whirl-.5), .245, .255); rimline = sm(-np.abs(r-.375), -.0075, -.0055); near = sm(r, .115, .135)
    edgew = np.exp(-(e/.006)**2)*.35+np.clip((r-.30)/.10, 0, 1)*.18+np.exp(-((r-.13)/.02)**2)*.2; wear = sm(chips*.62+blot*.36+edgew, .50, .66)*fr; cuts = np.zeros((S, S), F)
    for _ in range(13): a0, r0, l0 = rg.uniform(0, 6.28), rg.uniform(.16, .36), rg.uniform(.05, .15); x0, y0 = .29+M_*r0*math.cos(a0), .29+M_*r0*math.sin(a0); a1 = rg.uniform(0, 3.14); cuts = np.maximum(cuts, np.clip(1-segd(U, V, [(x0, y0), (x0+M_*l0*math.cos(a1), y0+M_*l0*math.sin(a1))])/(.0022*M_), 0, 1))
    H = .00018*fib+.0003*(late-.4)-.0022*gap+.0004*(1-wear)*fr-.0018*cuts+.0006*blot2*.4; ao = np.clip(1-.55*gap-.5*cuts, .1, 1)
    boss = np.hypot(U-.875, V-.125) < .125; rimz = (V > .955); rb = np.hypot(U-.875, V-.125)/.12; dents = N_(.03, .03, 99)
    def cover(paint_a, paint_b):
        c = np.where(arm[..., None] > .5, np.array(paint_a, F), np.array(paint_b, F))*(1+.10*blot+.05*fib2+.04*fine)[..., None]; c = mix(c, np.array(paint_b)*.9, rimline*.9); c = np.where(fr[..., None], mix(c, woodc.astype(F), wear), woodc*.72); c = mix(c, [.70, .60, .44], cuts*.6); c = mix(c, [.12, .09, .07], gap*.85); c = mix(c, [.24, .17, .12], np.clip(blot*.30+np.clip((r-.34)/.09, 0, 1)*.30, 0, .5)); c *= (.7+.3*ao)[..., None]
        iron = np.array([.40, .385, .37], F)*(1+.14*blot2+.10*fine)[..., None]; iron = mix(iron, [.30, .175, .11], np.clip(blot2*.8+rb*.35-.30, 0, .7)); c = np.where(boss[..., None], iron, c); hide = np.array([.40, .29, .195], F)*(1+.15*blot2+.12*fine)[..., None]; return np.where(rimz[..., None], hide, c)
    H = np.where(boss, .0009*dents*.5+.0002*fine, np.where(rimz, .0010*blot2*.5+.0003*fine, H)); rough = np.where(boss, .42+.10*blot2+.12*np.clip(blot2*.8, 0, 1), np.where(rimz, .62, np.where(fr, .60+.16*wear+.04*fine, .74)))
    save('ShipShield', cover([.565, .125, .090], [.735, .655, .515])); save('ShipShieldBlue', cover([.150, .225, .300], [.735, .655, .515])); save('ShipShield_Finish', finish(np.where(boss | rimz, 1, ao).astype(F), np.clip(rough, .2, .95).astype(F), np.where(boss, .85-.5*np.clip(blot2*.8+rb*.35-.30, 0, 1), 0).astype(F))); save('ShipShield_Normal', normals(H.astype(F), P, P))
from ship_lib import _tot
if __name__ == '__main__':
    a = sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []; t0 = time.time()
    for n, f in (('hull', hull), ('timber', timber), ('post', posts), ('rope', rope), ('sail', sail), ('shield', shield)):
        if not a or n in a: f(); print('PAINT', n, round(time.time()-t0, 1))
