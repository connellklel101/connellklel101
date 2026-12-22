"""The king's hall, 16 x 16 x 5 m to the plate, open to -z; its middle is (0,0,21) in the level. People stand in |x| < 4.2 up to z +5.2: kept clear."""
from house import *
F = (-7, -3.8, -.6, 2.6, 5.8); WX, WZ, H = 8., 8., 5.; HEARTH = (4.0, .90, -.30, 2.50)
def smoky(P): return np.clip((P[..., 1]-3.6)/8, 0, .62)
def face(s, p, n, y0, y1, w, row, at=0, out=.012):
    """A carved upright panel on a post's face; p foot point on the face, n outward."""
    s.strip(p+UP*y0, p+UP*y1, w, np.cross(n, UP), row, at, out)
def beasthead(s, p, f, k=1., mat='Oak', tone=.5):
    """A carved wolf's head on a post top, looking along f."""
    f = unit(f); up = UP; side = np.cross(up, f); q = lambda a, b, c=0: p+(f*a+up*b+side*c)*k
    s.pole([q(-.01, -.06), q(-.02, .07), q(.03, .17), q(.12, .215), q(.22, .19), q(.32, .15)], [.075*k, .072*k, .078*k, .078*k, .056*k, .034*k], mat=mat, k=12, lump=.02, tone=tone); s.pole([q(.10, .15), q(.20, .115), q(.30, .10)], [.05*k, .038*k, .02*k], mat=mat, k=8, lump=.02, tone=tone*.8)
    for g in (-1, 1):
        s.pole([q(.04, .23, g*.045), q(.0, .30, g*.066), q(-.04, .37, g*.07)], [.032*k, .024*k, .006*k], mat=mat, k=6, tone=tone); s.ball(q(.155, .235, g*.052), .015*k, 'Iron', 8); s.pole([q(.10, .262, g*.05), q(.16, .262, g*.055), q(.205, .235, g*.045)], .012*k, .008*k, mat, k=5, tone=.7)
        t = np.linspace(0, 1, 12)
        if s.q == 0: s.pole([q(-.02+.045*(1-.6*a)*np.cos(a*8), .06+.045*(1-.6*a)*np.sin(a*8), g*.077) for a in t], .009*k, .007*k, mat, k=5, tone=.75)
def cloth(s, a, d, out, W, Hh, pic, key=0, drop=.10, sag=.02):
    """A hanging: a its top-left corner on the rail (as the reader sees it), d along the rail, out into the room."""
    n, m = (30, 14) if s.q == 0 else (10, 4) if s.q == 1 else (3, 2); g = rng('cloth', key); u, v = np.linspace(0, 1, n+1), np.linspace(0, 1, m+1); U, K = np.meshgrid(u, v, indexing='ij'); ph = g.random(3)*6; fold = np.sin(U*2*np.pi*5.3+ph[0]+.5*np.sin(U*9+ph[1]))*.6+np.sin(U*2*np.pi*11+ph[2]+K*1.3)*.22; loops = 7; dip = sag*np.abs(np.sin(U*np.pi*loops))*(1-K)**3
    P = np.asarray(a, float)+d*((U+(.004*np.cos(U*33)))*W)[..., None]-UP*(drop+K*Hh+dip+.012*np.sin(U*7+ph[1])*K)[..., None]+out*(.045+(.030*fold)*(.35+.65*K)+.02*K*K)[..., None]; r, c = divmod(pic, 2); uv = np.stack([c*2.7+U*2.69+.005, 5.4-(r+K)*1.8], -1); f = np.dot(np.cross(d, -UP), out) < 0; s.grid(P, uv, 'Cloth', flip=f, tone=.5+.10*fold, soot=np.clip(.22*(1-K)-.02, 0, 1)); s.grid(P-out*.008, uv, 'Cloth', flip=not f, tone=.2, soot=.3)
    s.pole([np.asarray(a)-d*.12, np.asarray(a)+d*(W*.5)-UP*.012, np.asarray(a)+d*(W+.12)], .022, .022, 'Oak', k=8, tone=.45); s.q < 2 and [s.ball(np.asarray(a)+d*q, .036, 'Iron', 8) for q in (-.14, W+.14)]
    if s.q == 0:
        for i in range(loops+1): c_ = np.asarray(a)+d*(W*np.clip(i/loops, .012, .988)); L = np.linspace(-.6, 1.0, 7)*np.pi; Q = np.stack([[c_+d*e*.028+UP*(.030*np.sin(q)*-1-(.085 if j in (0, 6) else 0))+out*(.032*np.cos(q)*1+.03*(j in (0, 6))) for e in (-1, 1)] for j, q in enumerate(L)]); uvq = np.stack([np.stack([np.full(7, uv[0, 0, 0]+.04), np.full(7, 5.4-r*1.8-.04)-np.arange(7)*.004], 1)]*2, 1); s.grid(Q, uvq, 'Cloth', tone=.45); s.grid(Q, uvq, 'Cloth', flip=True, tone=.3)
        t = np.arange(.006, .996, .0075)
        for q in t: e = P[int(q*n), -1]*(1-(q*n) % 1)+P[min(int(q*n)+1, n), -1]*((q*n) % 1); ww = d*.004*W; b = e-UP*(.055+.02*g.random())+d*g.normal(0, .006); Q = np.stack([e-ww, e+ww, b+ww*.6, b-ww*.6]); s.quads((Q[::-1] if f else Q)[None], np.broadcast_to(out, (4, 3)), np.broadcast_to(uv[0, -1]+[.03, .02], (1, 4, 2)), 'Cloth', tone=float(g.uniform(.4, .8)))
def candle(s, p, h=.13):
    s.pole([p, p+UP*h], .017, .014, 'Wax', k=7, lump=.04, tone=.5); s.q == 0 and s.ball(p+UP*(h+.035), (.010, .030, .010), 'Flame', 7)
def tree(s, p, h=1.62, key=0):
    """An iron candle-tree on three feet."""
    p = np.asarray(p, float); s.pole([p+UP*.18, p+UP*h], .016, .013, 'Iron', k=7, lump=0)
    for i in range(3): a = i*2.094+key; c = V(np.cos(a), 0, np.sin(a)); s.pole([p+UP*.30, p+c*.12+UP*.22, p+c*.22+UP*.05, p+c*.29+UP*.018], .012, .009, 'Iron', k=6)
    for i in range(5): a = i*1.2566+key; c = V(np.cos(a), 0, np.sin(a)); s.pole([p+UP*(h-.26), p+c*.14+UP*(h-.30), p+c*.23+UP*(h-.20), p+c*.235+UP*(h-.10)], .009, .008, 'Iron', k=6); s.lathe(p+c*.235+UP*(h-.10), [(.006, 0), (.036, .012), (.046, .026), (.040, .026)], 'Iron', 10); candle(s, p+c*.235+UP*(h-.085), .10+.05*((i*7+int(key*3)) % 3)/2)
    s.lathe(p+UP*(h-.02), [(.006, 0), (.04, .014), (.05, .03), (.043, .03)], 'Iron', 10); candle(s, p+UP*h, .16); t = np.linspace(0, 6.283, 13)[:-1]; s.pole([p+V(np.cos(a), 0, np.sin(a))*.14+UP*(h-.30) for a in t], .007, .007, 'Iron', k=5, closed=True)
def crown(s, p, top, r=.52):
    """A ring of lamps on three chains."""
    p = np.asarray(p, float); t = np.linspace(0, 6.283, 25)[:-1]
    for dy, k in ((0, .014), (.07, .009)): s.pole([p+V(np.cos(a)*r, dy, np.sin(a)*r) for a in t], k, k, 'Iron', k=6, closed=True)
    for i in range(3): a = i*2.094; e = p+V(np.cos(a)*r, .07, np.sin(a)*r); s.pole([e, (e+p+UP*.75)/2+UP*.0, p+UP*.75], .006, .006, 'Iron', k=5)
    s.pole([p+UP*.75, V(p[0], top, p[2])], .008, .008, 'Iron', k=5); s.ball(p+UP*.75, .028, 'Iron', 8)
    for i in range(6): a = i*1.047+.5; e = p+V(np.cos(a)*r, .0, np.sin(a)*r); s.lathe(e-UP*.035, [(.01, 0), (.045, .012), (.058, .042), (.050, .046)], 'Iron', 10); candle(s, e+UP*.005, .085)
def bench(s, p, L, d, w=.42, h=.50, key=0):
    p = np.asarray(p, float); d = unit(d); o = np.cross(d, UP); s.board(p-d*L/2+UP*h, p+d*L/2+UP*h, w, .075, o, 'Oak', ch=.018, tone=.55, seed=('bench', key), warp=.004)
    for e in (-1, 1):
        for g in (-1, 1): s.board(p+d*e*(L/2-.34)+o*g*(w/2-.09)+UP*(h-.03), p+d*e*(L/2-.20)+o*g*(w/2+.02), .075, .075, o, 'Oak', ch=.014, tone=.4, taper=.8, seed=('bl', key, e, g))
def table(q):
    s = Shop(q); g = rng('table'); e = np.array([-.5, -.17, .16, .5])
    for i in range(3): s.board(V(-1.49, .855, (e[i]+e[i+1])/2), V(1.49, .855, (e[i]+e[i+1])/2), e[i+1]-e[i]-.005, .06, Z, 'Oak', ch=.010, seg=6, tone=(.42, .60, .5)[i], seed=('top', i), warp=.0025)
    for f in (-1, 1):
        s.board(V(f*1.52, .855, -.505), V(f*1.52, .855, .505), .09, .062, X, 'Oak', ch=.012, tone=.38); s.board(V(f*1.12, .785, -.44), V(f*1.12, .785, .44), .11, .085, X, 'Oak', ch=.014, tone=.35); s.board(V(f*1.12, .02, -.40), V(f*1.12, .02, .40), .10, .07, X, 'Oak', ch=.014, tone=.32)
        for g_ in (-1, 1): s.board(V(f*1.12, .03, g_*.34), V(f*1.12, .76, g_*.20), .10, .075, Z, 'Oak', ch=.016, tone=.42, bow=V(0, 0, -g_*.035))
        s.pole([V(f*1.10-.12*f, .36, 0), V(f*1.24, .36, 0)], .016, .016, 'Oak', k=6, tone=.6)
    s.board(V(-1.2, .36, 0), V(1.2, .36, 0), .13, .05, UP, 'Oak', ch=.012, tone=.45); return s
def chest(s, p, d, L=1.05, w=.46, h=.50):
    p = np.asarray(p, float); d = unit(d); o = np.cross(d, UP)
    for y in (.17, .38): [s.board(p+o*g*(w/2)-d*L/2+UP*y, p+o*g*(w/2)+d*L/2+UP*y, .205, .035, UP, 'Oak', tone=.4+y*.3) for g in (-1, 1)]
    for e in (-1, 1): s.board(p+d*e*(L/2-.02)+UP*.0, p+d*e*(L/2-.02)+UP*h, w, .04, o, 'Oak', tone=.4)
    s.board(p-d*(L/2+.04)+UP*(h+.02), p+d*(L/2+.04)+UP*(h+.02), w+.07, .055, o, 'Oak', ch=.018, tone=.55)
    for e in (-.32, 0, .32): s.board(p+d*e*L+o*(w/2+.02)+UP*.06, p+d*e*L+o*(w/2+.02)+UP*(h-.01), .04, .008, d, 'Iron', ch=.002); s.board(p+d*e*L-o*(w/2+.03)+UP*(h+.052), p+d*e*L+o*(w/2+.035)+UP*(h+.052), .04, .008, d, 'Iron', ch=.002)
    s.ball(p+o*(w/2+.035)+UP*(h-.09), (.05, .055, .05), 'Iron', 10)
def jar(s, p, r=.13, h=.30, k=0): s.lathe(np.asarray(p, float), [(r*.55, 0), (r*.92, h*.22), (r, h*.48), (r*.82, h*.74), (r*.52, h*.88), (r*.62, h), (r*.50, h*.97), (r*.42, h*.86)], 'Daub', 16, tone=.12+.1*k, soot=.45)
def spear(s, foot, top, key=0):
    foot, top = np.asarray(foot, float), np.asarray(top, float); d = unit(top-foot); s.pole([foot, top], .015, .012, 'Oak', k=7, tone=.62, lump=.02); w = unit(np.cross(d, V(0, 0, 1) if abs(d[2]) < .7 else X)); n = np.cross(d, w); s.pole([top-d*.10, top+d*.03], .017, .012, 'Iron', k=7)
    L = [(0, .010), (.05, .028), (.11, .026), (.28, .001)]
    for g in (1, -1):
        P = np.stack([np.stack([top+d*(a+.02)-w*b, top+d*(a+.02)+n*g*.006, top+d*(a+.02)+w*b]) for a, b in L]); s.grid(P, P[..., :2]*2, 'Iron', flip=g > 0, tone=.75)
def floor(s):
    g = rng('floor'); xs = np.r_[-7.86, np.cumsum(g.uniform(.24, .36, 60))-7.86]; xs = np.r_[xs[xs < 7.7], 7.86]; m = (24, 6, 2)[s.q]
    for i, (a, b) in enumerate(zip(xs, xs[1:])):
        brk = g.uniform(-5, 5); zs = np.sort(np.r_[np.linspace(-7.98, 7.9, m), brk]); sec = np.array([a+.002, a+.012, b-.012, b-.002]); dy = np.array([-.010, 0, 0, -.010])+g.normal(0, .0015); P = np.stack([np.broadcast_to(sec, (len(zs), 4)), .0265+np.broadcast_to(dy, (len(zs), 4)), np.broadcast_to(zs[:, None], (len(zs), 4))], -1); x, z = P[..., 0], P[..., 2]; tn = np.where(zs[:, None] < brk, g.normal(.42, .12), g.normal(.42, .12))+0*x
        path = np.exp(-(x/1.35)**2)+np.exp(-((np.hypot(np.maximum(np.abs(np.abs(x)-HEARTH[0])-.45, 0), np.maximum(np.abs(z-1.1)-1.4, 0)))/.42)**2)+np.exp(-((z+8.2)/.9)**2)*.7+np.exp(-((z-7)/.8)**2)*np.exp(-(x/1.9)**2); cov = np.clip(.66+.42*wave(P, .23, 41)+.22*wave(P, .7, 42)+.10*np.clip(np.abs(x)-4.8, 0, 2)-1.05*path, 0, 1); s.grid(P, np.stack([x+g.random()*0, z+g.random()*2], -1), 'Boards', N=np.broadcast_to(UP, P.shape), tone=np.clip(tn, 0, 1), moss=cov, soot=np.clip(.18+.3*path*.35+.12*wave(P, .3, 44), 0, 1))
    if s.q == 0:                                            # stems lying loose where the rushes are deep
        for i in range(900):
            x, z = g.uniform(-7.7, 7.7), g.uniform(-7.4, 7.6)
            if abs(x) < 2.2 or abs(abs(x)-4) < 1.0 and -.9 < z < 3.1: continue
            a = g.random()*6.28; L = g.uniform(.12, .36); c = V(x, .031+g.random()*.012, z); d = V(np.cos(a), g.normal(0, .05), np.sin(a)); w = V(-np.sin(a), 0, np.cos(a))*.0035; P = np.stack([c-d*L/2-w, c-d*L/2+w, c+d*L/2+w*.6, c+d*L/2-w*.6]); P = P if np.cross(P[1]-P[0], P[3]-P[0])[1] > 0 else P[::-1]; s.quads(P[None], np.broadcast_to(UP, (4, 3)), np.array([[[.1, 0], [.11, 0], [.11, L], [.1, L]]])+g.random()*2, 'Thatch', tone=float(g.uniform(.5, 1)))
def hearth(s, sx):
    x0, w, z0, z1 = HEARTH; c = sx*x0; g = rng('hearth', sx); n = 9 if s.q < 2 else 1
    for i in range(n):
        a, b = z0+(z1-z0)*i/n, z0+(z1-z0)*(i+1)/n
        for e in (-1, 1): s.board(V(c+e*(w/2-.07), .05, a+.006), V(c+e*(w/2-.07), .05, b-.006), g.uniform(.13, .16), g.uniform(.17, .21), X, 'Stone', ch=.03, tone=float(g.uniform(.3, .7)), soot=.35, warp=.008, seg=1)
    for z in (z0+.07, z1-.07):
        for i in range(3): s.board(V(c-w/2+.13+i*.215, .05, z), V(c-w/2+.13+(i+1)*.215-.008, .05, z), .15, .19, Z, 'Stone', ch=.03, tone=float(g.uniform(.3, .7)), soot=.4, warp=.008, seg=1)
    m = (30, 10, 3)[s.q]; k = (10, 4, 2)[s.q]; Zg, Xg = np.meshgrid(np.linspace(z0+.13, z1-.13, m+1), np.linspace(c-w/2+.13, c+w/2-.13, k+1), indexing='ij'); u = (Xg-c)/(w/2-.13); v = (Zg-(z0+z1)/2)/((z1-z0)/2-.13); hot = np.clip(1.15-(np.abs(u)**2.4+np.abs(v)**5), 0, 1); P = np.stack([Xg, 0*Xg, Zg], -1); P[..., 1] = .045+.085*hot+.022*wave(P, 1.6, 3)*hot; s.grid(P, np.stack([Xg, Zg], -1), 'Embers', tone=.5, moss=np.clip(hot*1.1+.3*wave(P, .9, 8)*hot, 0, 1), flip=False)
    for i in range(7 if s.q < 2 else 0): z = z0+.36+i*.34; a = g.uniform(-.5, .5); L = .29; s.pole([V(c-L*np.cos(a), .135+g.random()*.03, z-L*np.sin(a)), V(c, .175, z), V(c+L*np.cos(a), .14+g.random()*.05, z+L*np.sin(a))], .046, .040, 'Oak', k=7, lump=.12, tone=.15, soot=.9, seed=i)
def seat(s):
    """The high seat: carved posts with wolves' heads, a panelled back, on a low dais."""
    for i in range(6): s.board(V(-1.72, .065, 6.22+i*.29), V(1.72, .065, 6.22+i*.29), .285, .05, Z, 'Oak', ch=.010, tone=.42+.06*(i % 3), seed=('dais', i))
    s.board(V(-1.74, .05, 6.06), V(1.74, .05, 6.06), .10, .05, UP, 'Oak', ch=.012, tone=.35); s.strip(V(1.72, .055, 6.033), V(-1.72, .055, 6.033), .075, UP, 0, 0, .004)
    b = .09
    for f in (-1, 1):
        for z, h in ((6.62, 1.02), (7.42, 2.36)):
            x = f*.86; s.board(V(x, b, z), V(x, b+h, z), .15, .15, X, 'Oak', ch=.022, tone=.42, seed=('seat', f, z)); face(s, V(x, b, z-.075), -Z, .10, h-.06, .12, 0 if z < 7 else 2, .2*f); face(s, V(x+f*.075, b, z), X*f, .10, h-.06, .12, 1, .1); beasthead(s, V(x, b+h+.03, z), V(f*.35, 0, -1), 1.15 if z > 7 else .8)
        s.board(V(f*.86, b+.86, 6.62), V(f*.86, b+.92, 7.42), .13, .07, X, 'Oak', ch=.022, tone=.55); s.board(V(f*.86, b+.62, 6.70), V(f*.86, b+.62, 7.36), .36, .035, UP, 'Oak', ch=.006, tone=.4); p, q_ = V(f*.88, b+.62, 6.71), V(f*.88, b+.62, 7.34); s.strip(*((p, q_) if f < 0 else (q_, p)), .30, UP, 3, .1, .006)
    s.board(V(-.80, b+.47, 7.02), V(.80, b+.47, 7.02), .80, .07, Z, 'Oak', ch=.016, tone=.5); s.board(V(-.80, b+.28, 6.66), V(.80, b+.28, 6.66), .34, .04, UP, 'Oak', ch=.008, tone=.4); s.strip(V(.79, b+.28, 6.638), V(-.79, b+.28, 6.638), .28, UP, 1, .3, .006)
    for i in range(5): x = -.62+i*.31; s.board(V(x, b+.5, 7.43), V(x, b+2.16-.28*abs(x)**1.6, 7.43), .30, .05, X, 'Oak', ch=.008, tone=.40+.05*(i % 2), seed=('back', i)); s.strip(V(x, b+.72, 7.403), V(x, b+1.80, 7.403), .235, np.cross(-Z, UP), (2, 0, 3, 0, 2)[i], .37*i, .008)
    k = np.linspace(-.80, .80, 9); s.pole([V(x, b+2.20-.30*abs(x)**1.7, 7.42) for x in k], .062, .062, 'Oak', k=10, tone=.6, lump=.02); s.strip(V(.80, b+1.95, 7.392), V(-.80, b+1.95, 7.392), .20, UP, 1, 0, .012)
    t, u = np.meshgrid(np.linspace(0, 1, 13), np.linspace(0, 1, 9), indexing='ij'); e = np.clip(np.minimum(np.minimum(t, 1-t)*7, np.minimum(u, 1-u)*4), 0, 1)**.5; P = np.stack([-.62+1.24*t, b+.505+.085*e+.008*np.sin(t*21)*e, 6.70+.60*u], -1); s.grid(P, np.stack([.45+t*1.24, .75+u*.5], -1), 'Cloth', flip=True, tone=.5, soot=.05)
def king(q):
    s = Shop(q); r = Roof(16, 16, H, tan=.80, over=.75, verge=.85, thick=.15, sag=.05, seed=77, soft=.02, cut=(.62, -.34, 2.34)); r.build(s, 'Shingle', moss=.55, roll=False, soot=.55); lo = np.linspace(-WZ, WZ, 2)
    # ---- the outside: staves, props, the great door, carved barge boards
    W = shell(s, 16, 16, H); rake = lambda t: H+.04+np.minimum(t, 16-t)*.80
    for k in ('left', 'right', 'back'):
        u = W[k]; u.top = rake if k == 'back' else u.top; staves(u, .36, .11, .06, .2, key=('hall', k), moss=.35, soot=None); n0 = mark(s); s.board(u.at(-.15, .16, .08), u.at(16.15, .16, .08), .32, .34, UP, 'OakGrey', ch=.035, tone=.36, seg=8); grime(s, n0, None, .4); s.board(u.at(-.2, H-.05, .08), u.at(16.2, H-.05, .08), .32, .34, UP, 'OakGrey', ch=.03, tone=.42, seg=8)
        if k != 'back':
            for z in np.linspace(.5, 15.5, 6): n0 = mark(s); s.board(u.at(z, 0, .62), u.at(z, H-.25, .17), .28, .26, u.d, 'OakGrey', ch=.03, tone=.38, seed=(k, z), seg=6); grime(s, n0, None, .4)
        else: s.board(u.at(3.8, H+3.1, .12), u.at(12.2, H+3.1, .12), .28, .14, UP, 'OakGrey', tone=.42)
    fr = W['front']
    for f in (-1, 1):
        a, b = (0, 5.5) if f < 0 else (10.5, 16); u = Wall(s, fr.at(a, 0), fr.at(b, 0), -Z, H); staves(u, .36, .11, .06, .2, key=('hf', f), moss=.3); n0 = mark(s); s.board(u.at(-.1, .16, .08), u.at(5.5, .16, .08), .32, .34, UP, 'OakGrey', ch=.035, tone=.36, seg=4); grime(s, n0, None, .4)
        x = f*2.76; n0 = mark(s); s.board(V(x, 0, -8.06), V(x, H-.05, -8.06), .52, .50, X, 'OakGrey', ch=.045, tone=.44, seg=6, seed=('great', f)); grime(s, n0); p = V(x, 0, -8.31); face(s, p-X*.115, -Z, .55, 4.35, .21, 3, .2); face(s, p+X*.115, -Z, .55, 4.35, .21, 0, .7); face(s, V(f*2.5, 0, -8.06), -X*f, .55, 4.35, .30, 2, 0)
        t0, t1 = sorted((8+f*3.12, 8+f*5.42)); leaf(s, fr, t0, t1, .16, 4.28, .24, 7, ('gate', f), 1 if f < 0 else -1, 0, 4, True); c = V(f*(16.2/2-.0), 0, -8.1); s.board(c, c+UP*H, .42, .42, X, 'OakGrey', ch=.04, tone=.38, seg=5)
        c = V(f*8.1, 0, 8.05); s.board(c, c+UP*H, .42, .42, X, 'OakGrey', ch=.04, tone=.38, seg=5)
        for sz in (-1, 1):
            e = sz*(r.Z+.07); a, b = V(f*(r.X+.05), r.eave-.24, e), V(-f*.62, r.ridge+.62*.8-.20, e); s.board(a, b, .36, .08, UP, 'OakGrey', ch=.014, tone=.5, seg=8, moss=.12); d = unit(b-a); n = np.cross(d, UP*1.); up = unit(UP-d*np.dot(UP, d)); p, q_ = (a+d*.4, b-d*1.2); out = V(0, 0, sz); nn = np.cross(unit(q_-p), up); (p, q_) = (p, q_) if np.dot(nn, out) > 0 else (q_, p); s.strip(p+out*.042, q_+out*.042, .26, up, 3 if sz < 0 else 0, 0, .01); beasthead(s, b+d*.02-UP*.08, V(-f, .25, 0), 2.6, 'OakGrey')
    fr.top = rake; hi = Wall(s, fr.at(0, 0), fr.at(16, 0), -Z, H); hi.top = rake; staves(hi, .36, .11, .06, H+.1, key='gable', moss=0, soot=lambda P: .7*np.exp(-((P[..., 1]-10.6)/1.1)**2)*np.exp(-(P[..., 0]/1.4)**2)+.15*np.clip((P[..., 1]-6)/4, 0, 1))
    s.board(V(-8.2, H+.02, -8.08), V(8.2, H+.02, -8.08), .44, .42, UP, 'OakGrey', ch=.04, tone=.45, seg=8, bow=UP*.05); s.strip(V(8., H+.04, -8.29), V(-8., H+.04, -8.29), .34, UP, 3, 0, .014); s.board(V(-4.3, 8.15, -8.10), V(4.3, 8.15, -8.10), .30, .16, UP, 'OakGrey', tone=.42); s.strip(V(4.0, 8.15, -8.18), V(-4.0, 8.15, -8.18), .24, UP, 1, 0, .01)
    for i in range(16 if q < 2 else 1):
        n = 16 if q < 2 else 1; z0, z1 = -r.Z+i*2*r.Z/n, -r.Z+(i+1)*2*r.Z/n
        if q < 2 and z1 > -.34 and z0 < 2.34: continue
        for f in (-1, 1): s.board(V(f*.12, r.ridge-.02, z0), V(f*.12, r.ridge-.02, z1), .30, .05, unit(V(f, -.8, 0)), 'OakGrey', ch=.008, moss=.4)
    # ---- the smoke hole: a little roof stood up on posts
    for f in (-1, 1):
        for z in (-.32, 1.0, 2.32): s.board(V(f*.60, r.ridge-.75, z), V(f*.60, r.ridge+.52, z), .13, .13, X, 'OakGrey', tone=.4, soot=.3)
        s.board(V(f*.60, r.ridge+.50, -.6), V(f*.60, r.ridge+.50, 2.6), .12, .12, X, 'OakGrey', tone=.4, soot=.2); s.board(V(f*.61, r.ridge-.60, -.36), V(f*.61, r.ridge-.60, 2.36), .34, .06, UP, 'OakGrey', tone=.4, soot=.4)
        a = np.stack([np.stack([V(0, r.ridge+1.17, z), V(f*.98, r.ridge+.42, z)]) for z in np.linspace(-.8, 2.8, 6)]); U = np.stack([np.stack([V(z, 0), V(z, -1.24)]) for z in np.linspace(-.8, 2.8, 6)]); s.grid(a, U, 'Shingle', flip=f < 0, moss=.35); s.grid(a-UP*.06, U, 'OakGrey', flip=f > 0, soot=.6); s.board(V(f*.09, r.ridge+1.14, -.85), V(f*.09, r.ridge+1.14, 2.85), .22, .04, unit(V(f, -.8, 0)), 'OakGrey', tone=.45)
    for z in (-.34, 2.34): s.board(V(-.62, r.ridge-.62, z), V(.62, r.ridge-.62, z), .30, .06, UP, 'OakGrey', tone=.4, soot=.4)
    # ---- inside: wainscot below, wide boards above, a carved rail between
    ins = [Wall(s, V(8, 0, 8), V(8, 0, -8), -X, H), Wall(s, V(-8, 0, -8), V(-8, 0, 8), X, H), Wall(s, V(-8, 0, 8), V(8, 0, 8), -Z, H), Wall(s, V(8, 0, -8), V(2.5, 0, -8), Z, H), Wall(s, V(-2.5, 0, -8), V(-8, 0, -8), Z, H)]
    for i, u in enumerate(ins):
        rail = 1.52 if i == 2 else 2.36; low = Wall(s, u.a, u.b, u.out, rail); n0 = mark(s); staves(low, .30, .07, .125, .05, mat='Oak', key=('wains', i), ch=.012); staves(Wall(s, u.a, u.b, u.out, H), .40, .06, .10, rail, mat='Oak', key=('over', i), soot=lambda P: .16+smoky(P)*.8, ch=.010)
        s.board(u.at(.05, .10, .17), u.at(u.L-.05, .10, .17), .20, .08, UP, 'Oak', ch=.014, tone=.32, seg=6, soot=.2); s.board(u.at(.0, rail+.05, .16), u.at(u.L, rail+.05, .16), .27, .10, UP, 'Oak', ch=.018, tone=.42, seg=6); a, b = u.at(.05, rail+.05, .21), u.at(u.L-.05, rail+.05, .21); f = np.dot(np.cross(u.d, UP), u.out) > 0; s.strip(*((a, b) if f else (b, a)), .21, UP, (2, 2, 0, 1, 1)[i], 0, .01); s.board(u.at(0, rail+.20, .19), u.at(u.L, rail+.20, .19), .13, .035, u.out, 'Oak', ch=.008, tone=.55, seg=5)
    for z, o in ((7.90, -Z), (-7.90, Z)): g = Wall(s, *((V(-8, 0, 8), V(8, 0, 8)) if z > 0 else (V(8, 0, -8), V(-8, 0, -8))), o, H); g.top = rake; staves(g, .40, .06, .06, H-.1, mat='Oak', key=('ig', z), soot=lambda P: .2+smoky(P), ch=.01)
    s.board(V(-2.6, H-.02, -7.86), V(2.6, H-.02, -7.86), .34, .12, UP, 'Oak', tone=.4, soot=.2)
    # ---- the frame
    for j, z in enumerate(F):
        for f in (-1, 1):
            x = f*6.8; s.board(V(x, .0, z), V(x, .34, z), .60, .60, X, 'Stone', ch=.05, tone=.45, warp=.004, seg=1); s.board(V(x, .30, z), V(x, 4.62, z), .42, .42, X, 'Oak', ch=.055, tone=.44, seed=('post', j, f), seg=7, warp=.004)
            for y, w in ((.46, .50), (3.50, .49), (4.40, .56), (4.53, .64)): s.board(V(x-w/2, y, z), V(x+w/2, y, z), .11 if y < 4 else .12, w, UP, 'Oak', ch=.03, tone=.52, seg=1, warp=.002)
            for n, row in ((-X*f, (2, 3, 0, 2, 3)[j]), (-Z, (0, 1, 2, 0, 1)[j]), (Z, (1, 0, 3, 1, 0)[j])): face(s, V(x, 0, z)+n*.21, n, .58, 3.38, .27, row, .31*j, .012); face(s, V(x, 0, z)+n*.21, n, 3.62, 4.30, .27, 1, .1*j, .010)
            for g, dst in ((-X*f, 1.75), (X*f, .9)): s.board(V(x, 3.62, z)+g*.12, V(x, 4.92, z)+g*dst, .24, .17, Z, 'Oak', ch=.03, tone=.40, bow=(g*.14-UP*.14)*(-1)*(1 if dst > 1 else .6), seg=6, soot=.08)
            for g in (-1, 1):
                if abs(z+g*1.2) < 7.9: s.board(V(x, 3.62, z+g*.12), V(x, 4.62, z+g*1.25), .20, .15, X, 'Oak', ch=.025, tone=.40, bow=V(0, .10, -g*.10), seg=5, soot=.08)
            u = lambda q_: r.under(q_)-.17; s.board(V(f*7.95, u(7.95), z), V(f*.05, u(.05), z), .30, .24, Z, 'Oak', ch=.03, tone=.36, seg=8, soot=.35); s.board(V(f*3.5, 5.2, z), V(f*3.5, u(3.5), z), .24, .24, X, 'Oak', ch=.03, tone=.40, soot=.25); face(s, V(f*3.5, 0, z-.12), -Z, 5.4, u(3.5)-.3, .17, 0, .2*j, .01)
            s.board(V(f*3.5, 6.6, z), V(f*2.2, 8.10, z), .17, .15, Z, 'Oak', ch=.02, tone=.4, bow=V(f*.12, .10, 0), soot=.3)
        s.board(V(-7.98, 5.08, z), V(7.98, 5.08, z), .38, .32, UP, 'Oak', ch=.045, tone=.45, seg=10, bow=UP*.08, seed=('tie', j), soot=.10)
        for n in (-1, 1): a, b = V(-6.4, 5.10, z+n*.16), V(6.4, 5.10, z+n*.16); m = 6; k = np.linspace(0, 1, m+1); up = .08*np.sin(np.pi*(k*12.8+1.6)/16); [s.strip(*((lambda p, q_: (p, q_) if n > 0 else (q_, p))(a+(b-a)*k[i]+UP*up[i], a+(b-a)*k[i+1]+UP*up[i+1])), .25, UP, (3, 2, 0, 3, 2)[j], (k[i] if n > 0 else 1-k[i+1])*12.8*1.0, .012, soot=.06) for i in range(m)]
        s.board(V(-4.2, 8.22, z), V(4.2, 8.22, z), .28, .24, UP, 'Oak', ch=.03, tone=.40, seg=5, soot=.34); s.board(V(0, 5.3, z), V(0, 8.1, z), .30, .30, X, 'Oak', ch=.075, tone=.42, soot=.18); s.board(V(0, 8.3, z), V(0, r.under(0)-.1, z), .22, .22, X, 'Oak', ch=.03, tone=.36, soot=.42)
        for y, w in ((5.40, .44), (7.75, .42), (7.90, .52)): s.board(V(-w/2, y, z), V(w/2, y, z), .12, w, UP, 'Oak', ch=.03, tone=.5, seg=1, soot=.15)
        for f in (-1, 1): s.board(V(f*.12, 6.9, z), V(f*1.25, 8.10, z), .15, .14, Z, 'Oak', ch=.02, tone=.4, bow=V(f*.12, -.12, 0)*-1, soot=.3)
    for f in (-1, 1):
        x = f*6.8; s.board(V(x, 4.76, -7.9), V(x, 4.76, 7.9), .36, .34, UP, 'Oak', ch=.04, tone=.42, seg=10); a, b = V(x-f*.17, 4.76, -7.8), V(x-f*.17, 4.76, 7.8); s.strip(*((a, b) if f > 0 else (b, a)), .22, UP, 0, 0, .012) if np.dot(np.cross(b-a if f > 0 else a-b, UP), -X*f) > 0 else s.strip(*((b, a) if f > 0 else (a, b)), .22, UP, 0, 0, .012)
        for x_ in (6.8, 3.5, 1.55): s.board(V(f*x_, r.under(x_)-.12, -8.6), V(f*x_, r.under(x_)-.12, 8.6), .20, .20, unit(V(f, -.8, 0)), 'Oak', ch=.025, tone=.36, soot=.35, seg=8) if x_ > .7 else None
        if q < 2:
            for z in np.linspace(-8.55, 8.55, 34 if q == 0 else 12):
                hi_ = .66 if -.4 < z < 2.4 else .0; s.pole([V(f*(r.X-.15), r.under(r.X-.15)-.0, z), V(f*(r.X-.15+hi_)/2, r.under((r.X-.15+hi_)/2)-.01, z), V(f*hi_, r.under(hi_)-.0, z)], .062, .05, 'Oak', k=7, tone=.32, soot=.45, cap=False, seed=z)
    for z0, z1 in ((-8.6, -.36), (2.36, 8.6)): s.board(V(0, r.under(0)-.16, z0), V(0, r.under(0)-.16, z1), .24, .20, UP, 'Oak', ch=.03, tone=.36, soot=.45, seg=5)
    # ---- what makes it a king's
    i = 0
    for f in (-1, 1):
        for j, (a, b) in enumerate(zip(F, F[1:])): c = (a+b)/2; L = 2.45; p = V(f*7.80, 4.42, c-f*L/2*-1 if f > 0 else c-L/2); d = Z*(-1 if f > 0 else 1); p = V(f*7.80, 4.40, c+(L/2 if f > 0 else -L/2)); cloth(s, p, d, -X*f, L, L/1.5, (0, 2, 4, 3, 1, 5, 2, 0)[i], key=i); i += 1
    for f, pic in ((-1, 1), (1, 0)): L = 3.9; cloth(s, V(f*4.25+L/2*-1, 4.52, 7.80), X, -Z, L, L/1.5, pic, key=20+f)
    cloth(s, V(-1.35, 4.62, 7.80), X, -Z, 2.7, 1.8, 5, key=30); seat(s); floor(s)
    for f in (-1, 1):
        hearth(s, f)
        for k, z in enumerate((-5, -2, 1)): bench(s, V(f*5.82, 0, z), 2.8, Z, key=(f, k))
        tree(s, V(f*2.08, .03, 7.25), 1.72, .3*f); tree(s, V(f*4.6, .03, -7.35), 1.66, 1+.4*f); chest(s, V(f*7.35, .03, 6.9), Z*(-f)); jar(s, V(f*7.4, .03, 5.75), .17, .42); jar(s, V(f*7.05, .03, 5.45), .12, .28, 1); jar(s, V(f*7.35, .60, 7.0), .09, .20, 2)
        for z in (-3.8, 2.6): crown(s, V(f*3.4, 3.95, z), 4.92)
        for k in range(5): z = -5.9+k*.24; spear(s, V(f*(7.35-.02*k), .03, z), V(f*7.74, 2.02+.05*(k % 3), z+.06), k)
    return s
def front(s, w, d, h, st):
    """The two front pieces of a siege hall and its great opening of 5 m."""
    r = -Z
    for f in (-1, 1):
        a, b = (-w/2, -2.5) if f < 0 else (2.5, w/2); u = Wall(s, V(a, 0, -d/2), V(b, 0, -d/2), -Z, h); inn = Wall(s, V(b, 0, -d/2), V(a, 0, -d/2), Z, h)
        if st: stone(u, 0, u.L, 0, h, key=('f', f), quoins=True); panel(inn, 0, u.L, 0, h, .09, .01, key=5, mat='Flag', cell=.5)
        else: staves(u, .34, .10, .04, .16, key=('f', f), moss=.3)
        n0 = mark(s); s.board(V(f*2.72, 0, -d/2-.05), V(f*2.72, h, -d/2-.05), .46, .46, X, 'OakGrey', ch=.04, tone=.42, seg=5); grime(s, n0); face(s, V(f*2.72, 0, -d/2-.28), -Z, .5, h-.55, .30, 0, 0)
    tan = .80 if st else .78; ga = Wall(s, V(-w/2, 0, -d/2), V(w/2, 0, -d/2), -Z, h); ga.top = lambda t: h+.04+np.minimum(t, w-t)*tan
    if st: panel(ga, 0, w, h-.02, ga.top, .02, 0, key=8, mat='Stone', cell=.5)
    else: staves(ga, .34, .10, .04, h, key='fg')
    s.board(V(-w/2-.1, h, -d/2-.08), V(w/2+.1, h, -d/2-.08), .40, .36, UP, 'OakGrey', ch=.035, tone=.45, seg=6); s.strip(V(w/2-.1, h, -d/2-.26), V(-w/2+.1, h, -d/2-.26), .30, UP, 1, 0, .012); return s
def cellar(q):
    """The low oak front over the cellar steps: 6 m wide, a door 1.5 m wide in its middle, its lock at z -.1."""
    s = Shop(q); h = 2.05; tan = .30; g = rng('cellar')
    sides = [Wall(s, V(-3, 0, -.12), V(-.80, 0, -.12), -Z, h), Wall(s, V(.80, 0, -.12), V(3, 0, -.12), -Z, h), Wall(s, V(3, 0, -.1), V(3, 0, 1.25), X, h), Wall(s, V(-3, 0, 1.25), V(-3, 0, -.1), -X, h), Wall(s, V(3, 0, 1.25), V(-3, 0, 1.25), Z, h)]
    for i, u in enumerate(sides): n0 = mark(s); staves(u, .30, .09, .04, .12, key=('cellar', i), moss=.4); s.board(u.at(0, .10, .06), u.at(u.L, .10, .06), .20, .22, UP, 'OakGrey', ch=.025, tone=.36, seg=4); grime(s, n0, None, .4)
    for x in (-3, -.88, .88, 3): n0 = mark(s); s.board(V(x, 0, -.13), V(x, h+.05, -.13), .22, .24, X, 'OakGrey', ch=.025, tone=.42, seg=4, seed=('cp', x)); grime(s, n0, None, .4)
    for i in range(5): x = -.76+i*.304; s.board(V(x+.152, .05, -.045), V(x+.152, 1.98, -.045), .296, .07, X, 'Oak', ch=.008, tone=.38+.05*(i % 3), seed=('cd', i))
    for y in (.38, 1.62): s.board(V(-.74, y, -.086), V(.55, y, -.086), .055, .012, UP, 'Iron', ch=.003)
    s.board(V(-3.15, h+.10, -.16), V(3.15, h+.10, -.16), .22, .26, UP, 'OakGrey', ch=.03, tone=.44, seg=6); s.strip(V(1.15, h+.10, -.292), V(-1.15, h+.10, -.292), .17, UP, 0, 0, .008); y = lambda z: h+.62-(z+.55)*tan
    P = np.stack([np.stack([V(x, y(z), z) for z in np.linspace(-.55, 1.6, 6)]) for x in np.linspace(-3.4, 3.4, 9)]); U = np.stack([np.stack([V(x, -z*1.05) for z in np.linspace(-.55, 1.6, 6)]) for x in np.linspace(-3.4, 3.4, 9)]); s.grid(P, U, 'Shingle', flip=True, moss=.6); s.grid(P-UP*.07, U, 'OakGrey', soot=.3)
    for x in np.linspace(-3.2, 3.2, 8): s.board(V(x, y(-.58)-.13, -.58), V(x, y(1.6)-.13, 1.6), .10, .11, X, 'OakGrey', tone=.4)
    s.board(V(-3.45, y(-.55)-.045, -.57), V(3.45, y(-.55)-.045, -.57), .16, .05, UP, 'OakGrey', ch=.01, tone=.5, seg=6)
    for x in (-3, 3): s.board(V(x, h+.2, .0), V(x, y(-.4)-.15, -.38), .10, .10, X, 'OakGrey', tone=.4)
    return s
def shaft():
    """Where the light falls from the smoke hole: a leaning soft-edged column."""
    s = Shop(0); th = np.linspace(0, 2*np.pi, 25); k = np.linspace(0, 1, 9); top, foot = V(0, 11.6, 1.0), V(-1.1, .05, .2); se = lambda c: np.sign(c)*np.abs(c)**.75; P = foot+(top-foot)*k[:, None, None]+np.stack([(1.0-.42*k[:, None])*se(np.cos(th)), 0*th+0*k[:, None], (1.75-.45*k[:, None])*se(np.sin(th))], -1); N = unit(np.stack(np.broadcast_arrays(np.cos(th)[None]*1.6, 0*k[:, None], np.sin(th)[None]), -1)); s.grid(P, np.stack(np.broadcast_arrays(th[None]/6.283, k[:, None]), -1), 'Shaft', N=N, flip=True); return s
def screen(s, w, h, st):
    """A cross wall that parts off the back of a siege hall: behind it the river bank comes in."""
    z = .30; u = Wall(s, V(-w/2+.1, 0, z), V(w/2-.1, 0, z), -Z, h)
    if st: panel(u, 0, u.L, 0, h, 0, .02, key=71, mat='Flag', cell=.5)
    else: staves(u, .36, .07, 0, .18, key=('screen', w), moss=.1)
    for i in range(5): x = -w/2+.25+i*(w-.5)/4; s.board(V(x, 0, z-.09), V(x, h, z-.09), .20, .16, X, 'OakGrey', ch=.025, tone=.42, seg=4, seed=('scr', i))
    for y in (.09, 1.15, h-.06): s.board(V(-w/2+.1, y, z-.10), V(w/2-.1, y, z-.10), .16, .14, UP, 'OakGrey', ch=.02, tone=.45, seg=6)
    return s
def church(s):
    """Candle-trees by the altar end and along the nave, for the king at his prayers."""
    if s.q < 2:
        for x, z in ((-3.3, 5.2), (3.3, 5.2), (-4.25, -.6), (4.25, -.6)): tree(s, V(x, .04, z), 1.75, x)
    return s
def make(name):
    if name == 'KingHall': return [king(q) for q in range(3)], 30
    if name == 'SiegeHall': return [screen(front(shed(q, 11, 7, 5), 11, 7, 5, False), 11, 5, False) for q in range(3)], 14
    if name == 'SiegeHallStone': return [screen(front(shed(q, 12, 7, 5, True), 12, 7, 5, True), 12, 5, True) for q in range(3)], 14
    if name == 'Minster': return [church(shed(q, 10, 14, 6, True, True)) for q in range(3)], 12
    if name == 'Table': return [table(q) for q in range(2)], 2
    if name == 'Cellar': return [cellar(q) for q in range(3)], 5
    if name == 'HallShaft': return [shaft()], 5
def views(name, T, shot):
    if name != 'KingHall': shot(T+f'k_{name}_a.jpg', *((-3.5, 1.7, -5.5), (0, 1.2, 0), 60) if name == 'Cellar' else ((-9, 2.2, -13), (0, 3.4, -3), 50)); return
    fire = [((f*4, .75, 1.1), 330, (1, .55, .24), .3) for f in (-1, 1)]+[((f*2.35, 2.0, 6.6), 40, (1, .7, .4), .05) for f in (-1, 1)]+[((f*3.4, 4.0, z), 40, (1, .7, .4), .2) for f in (-1, 1) for z in (-3.8, 2.6)]
    shot(T+'h_a.jpg', (0, 1.7, -7.4), (0, 2.6, 8), 72, lamps=fire); shot(T+'h_b.jpg', (4.2, 1.7, -4), (-7, 2.4, 3.4), 65, lamps=fire); shot(T+'h_c.jpg', (0, 1.5, 3.4), (0, 1.7, 8), 58, lamps=fire); shot(T+'h_d.jpg', (-9, 2, -21), (0, 4.6, -8), 50)
