"""The town's houses: four timber ones, a stone one, two open sheds. Same footprint rules as the old boxes: walls on x=+-w/2, z=+-d/2, door in the -z gable."""
from town_lib import *
X, Y, Z = V(1, 0, 0), V(0, 1, 0), V(0, 0, 1)

class Roof:
    """A thatched (or shingled) roof as one soft height field, with thickness, rolled lips, a ragged fringe and a bound ridge."""
    def __init__(r, w, d, h, tan=.88, over=.60, verge=.62, thick=.30, hip=(0, 0), hiptan=1.5, soft=.10, sag=.07, seed=0, lean=0, cut=None):
        r.w, r.d, r.h, r.tan, r.over, r.verge, r.thick, r.hip, r.hiptan, r.soft, r.sag, r.seed, r.cut = w, d, h, tan, over, verge, thick, hip, hiptan, soft, sag, seed, cut; r.X = w/2+over; r.Z = d/2+verge; r.ridge = h+.04+w/2*tan+thick; r.eave = r.ridge-r.X*tan
    def under(r, x): return r.h+.04+(r.w/2-abs(x))*r.tan
    def top(r, x, z, rough=1):
        side = r.eave+(r.X-np.abs(x))*r.tan; y = side; end = np.zeros(np.shape(side))
        for s, drop in ((-1, r.hip[0]), (1, r.hip[1])):
            if drop: e = r.ridge-drop+(r.Z-s*z)*r.hiptan; end = np.where(e < side, s, end); k = np.clip(.5+.5*(e-y)/.16, 0, 1); y = e*(1-k)+y*k-.16*k*(1-k)
        crown = np.maximum(r.X-np.abs(x)-(r.X-r.soft*1.6), 0); y = y-crown*r.tan*.5; mid = 1-(z/r.Z)**2; p = np.stack([x, 0*x, z], -1)
        return y-r.sag*mid*np.clip((y-r.eave)/(r.ridge-r.eave), 0, 1)+rough*(.030*wave(p, .32, r.seed)+.016*wave(p, 1.1, r.seed+1)), end
    def build(r, s, mat='Thatch', fringe=True, moss=.5, roll=True, soot=None):
        q = s.q; nx = 2*max(2, int(r.X/(.34, .75, 1.7)[q])); nz = max(2, int(2*r.Z/(.36, .9, 2.4)[q])); x = np.linspace(-r.X, r.X, nx+1); z = np.linspace(-r.Z, r.Z, nz+1); gx, gz = np.meshgrid(x, z, indexing='ij'); y, end = r.top(gx, gz); P = np.stack([gx, y, gz], -1); e = .01; N = np.stack([-(r.top(gx+e, gz)[0]-r.top(gx-e, gz)[0])/(2*e), np.ones_like(gx), -(r.top(gx, gz+e)[0]-r.top(gx, gz-e)[0])/(2*e)], -1); sl = np.hypot(1, r.tan); he = np.hypot(1, r.hiptan)
        # moss lies in drifts, thick to the north and low down; soot comes from the ridge vents
        drift = wave(P, .22, r.seed+5)*.5+wave(P, .6, r.seed+6)*.3; low = 1-(y-r.eave)/(r.ridge-r.eave); ms = np.clip(moss*(.34+drift+.25*low+.14*np.sign(gx)), 0, 1); so = np.clip(.26*np.exp(-((np.abs(gz)-r.Z+.2)/.8)**2)*(1-low)+.10*(1-low)**3, 0, 1); c = lambda A: np.stack([A[:-1, :-1], A[:-1, 1:], A[1:, 1:], A[1:, :-1]], 2).reshape(-1, 4, *A.shape[2:]); p = c(P); f = end.astype(float); f = np.sign(c(f).sum(1)); keep = np.ones(len(p), bool)
        if r.cut: m = p.mean(1); keep = ~((np.abs(m[:, 0]) < r.cut[0]) & (m[:, 2] > r.cut[1]) & (m[:, 2] < r.cut[2]))
        sd = np.where(p[..., 0].mean(1) < 0, 1, -1)[:, None]; U = np.where((f == 0)[:, None, None], np.stack([p[..., 2]*sd, (r.X-np.abs(p[..., 0]))*sl], -1), np.stack([p[..., 0]*-f[:, None], (r.Z-np.abs(p[..., 2]))*he], -1)); tn = .5+.16*wave(P, .2, r.seed+8)
        s.quads(p[keep], unit(c(N))[keep], U[keep], mat, tone=c(tn)[keep], moss=c(ms)[keep], soot=c(so)[keep])
        T = r.thick*sl
        if q < 2 or r.cut or True:                                  # the underside, seen from within and below
            Pu = P-V(0, 1, 0)*T; pu = c(Pu)[:, ::-1]; Uu = U[:, ::-1]; s.quads(pu[keep], -unit(c(N))[keep][:, ::-1], Uu[keep], mat if mat == 'Thatch' else 'OakGrey', tone=.35, moss=0, soot=np.full((keep.sum(), 4), .30 if soot is None else soot))
        ends = {}
        def lip(E, out, u, thk):                                    # E the edge outline, wound so that 'out' faces the reader
            a = np.linspace(0, 1, (4, 3, 2)[q]); R = E[None]-UP*(a[:, None, None]*thk)+out*(np.sin(np.pi*a)[:, None, None]*(.075 if mat == 'Thatch' else .01)); n = unit(out+UP*(np.cos(np.pi*a)*.9)[:, None, None]*np.ones(E.shape)); return R, np.broadcast_to(n, R.shape), a
        for sx in (-1, 1):
            E = P[0 if sx < 0 else -1]; R, n, a = lip(E, X*sx, None, T); ends[sx] = R; U_ = np.stack(np.broadcast_arrays(E[None, :, 2]*-sx, -a[:, None]*T), -1); s.grid(R, U_, mat if mat == 'Thatch' else 'OakGrey', N=n, flip=sx > 0, tone=.42, soot=.10+.25*a[:, None]*np.ones(nz+1))
        for sz in (-1, 1):
            E = P[:, 0 if sz < 0 else -1]; R, n, a = lip(E, Z*sz, None, T)
            for i, sx in ((0, -1), (-1, 1)): A, B_ = ends[sx][:, 0 if sz < 0 else -1], R[:, i]; M = (A+B_)/2+unit(V(sx, 0, sz))*np.sin(np.pi*a)[:, None]*.022; G = np.stack([A, M, B_], 1); s.grid(G, np.stack([np.stack([0*a, .04+0*a, .08+0*a], 1), -np.stack([a*T]*3, 1)], -1), mat if mat == 'Thatch' else 'OakGrey', flip=sx*sz > 0, tone=.42, soot=.2)
            U_ = np.stack(np.broadcast_arrays(E[None, :, 0]*sz, -a[:, None]*T), -1); s.grid(R, U_, mat if mat == 'Thatch' else 'OakGrey', N=n, flip=sz < 0, tone=.45, soot=.08+.25*a[:, None]*np.ones(nx+1))
        if fringe and mat == 'Thatch' and q == 0:
            g = rng('fringe', r.seed)
            for sx in (-1, 1):
                m = int(2*r.Z*30); zz = g.uniform(-r.Z, r.Z, m); wd = g.uniform(.010, .034, m); ln = g.uniform(.09, .24, m); lv = g.random(m); yy, _ = r.top(np.full(m, sx*r.X), zz); base = np.stack([sx*(r.X+.035+.03*lv), yy-T*(.25+.7*lv), zz], 1); tip = base+np.stack([sx*g.uniform(.0, .07, m), -ln*(.55+.45*lv), g.normal(0, .03, m)], 1)
                p_ = np.stack([base-Z*wd[:, None], base+Z*wd[:, None], tip+Z*wd[:, None]*.25, tip-Z*wd[:, None]*.25], 1); p_ = p_ if sx > 0 else p_[:, ::-1]; o = p_[..., 2]+g.random((m, 1))*2; s.quads(p_, np.broadcast_to(X*sx*.9+UP*.4, p_.shape), np.stack([o, p_[..., 1]*1.], -1), 'Thatch', tone=np.clip(g.normal(.55, .2, m), 0, 1), soot=.05)
        if roll: r.bind(s)
    def bind(r, s):
        """The ridge: a fat roll of straw, pegged down with crossed hazel."""
        a, b = -r.Z-.03, r.Z+.03
        if r.hip[0]: a = -r.Z+r.hip[0]/r.hiptan-.05
        if r.hip[1]: b = r.Z-r.hip[1]/r.hiptan+.05
        n = max(3, int((b-a)/(.4, 1.2, 3)[s.q])); z = np.linspace(a, b, n+1); y, _ = r.top(0*z, z, 0); th = np.linspace(-1, 1, (9, 5, 3)[s.q])*.86; w = .40; g = 1+.06*wave(np.stack([0*z, y, z], 1), .9, r.seed+3)
        x_ = np.sin(th)*w*1.12; edge = np.abs(x_).max(); under = lambda x, z: r.top(np.asarray(x, float), np.asarray(z, float), 0)[0]; bulge = lambda x: .26*np.sqrt(np.clip(1-(np.abs(x)/edge)**2.2, 0, 1))-.045      # stands on the thatch, its edges tucked in
        P = np.stack([x_[None]*g[:, None], under(*np.broadcast_arrays(x_[None]*g[:, None], z[:, None]))+bulge(x_)[None], np.broadcast_to(z[:, None], (n+1, len(th)))], -1); U = np.stack(np.broadcast_arrays(z[:, None], -np.abs(th)[None]*w*1.4), -1); s.grid(P, U, 'Thatch', tone=.62, soot=.12, moss=np.clip(.25+.3*wave(P, .4, r.seed+9), 0, 1), flip=False)
        if s.q == 0:
            for e, f in ((0, -1), (-1, 1)):
                c = P[e].mean(0); q = [np.stack([c, P[e, i], P[e, i+1], P[e, i+1]]) for i in range(len(th)-1)]
                for k in q: k = k if f > 0 else k[::-1]; s.quads(k[None], np.broadcast_to(Z*f, (4, 3)), k[None][..., :2], 'Thatch', tone=.4, soot=.2)
            zz = np.arange(a+.25, b-.2, .52)
            for i, q in enumerate(zz):
                for f in (-1, 1):
                    for g_ in (0, 1): on = lambda x: float(under(x, q)+max(bulge(x), 0))+.016; s.pole([V(f*x, on(x), q+(.26*(1-k) if g_ else .26*k)) for x, k in ((.10, 0), (.20, .33), (.29, .66), (.40, 1))], .011, .009, 'Oak', k=5, tone=.6)
        if s.q < 2:
            for f in (-1, 1): s.pole([V(f*.24, float(under(.24, q)+bulge(.24))+.014, q) for q in np.linspace(a+.05, b-.05, 6)], .014, .014, 'Oak', k=5, tone=.55)

# ---- walls: a wall runs from a to b along the ground, facing 'out'
class Wall:
    def __init__(w, s, a, b, out, top): w.s, w.a, w.b, w.out = s, np.asarray(a, float), np.asarray(b, float), unit(out); w.L = np.linalg.norm(w.b-w.a); w.d = (w.b-w.a)/w.L; w.top = top if callable(top) else (lambda t: top+0*np.asarray(t, float))
    def at(w, t, y, o=0): return w.a+w.d*t+UP*y+w.out*o
    def side(w): return w.d
def mud(P): return None
def staves(w, wid=.32, t=.09, o=0., y0=.2, holes=(), mat='OakGrey', soot=None, key=0, ch=.014, moss=.0, both=False):
    """Upright hewn boards, every other one standing a little proud; holes: (t0,t1,y0,y1)."""
    s = w.s; g = rng('staves', key); x = 0.; i = 0
    if s.q == 2:
        P = np.stack([np.stack([w.at(q, y0, o+t/2), w.at(q, w.top(q), o+t/2)]) for q in np.linspace(0, w.L, 3)]); U = np.stack([np.stack([V(q, y0), V(q, w.top(q))]) for q in np.linspace(0, w.L, 3)]); f = np.dot(np.cross(w.d, UP), w.out) < 0; s.grid(P, U, mat, flip=f, soot=np.array([[.25, .02]]*3)); return
    while x < w.L-.05:
        b = min(wid*g.uniform(.72, 1.3), w.L-x); b = w.L-x if w.L-x-b < .14 else b; stop = [e for h_ in holes for e in h_[:2] if x+.01 < e < x+b+.10]; b = min(stop)-x if stop else b; c = x+b/2; hi = float(w.top(x)+w.top(x+b))/2; cuts = [(y0, hi)]
        for h0, h1, l0, l1 in holes:
            if c > h0-.02 and c < h1+.02: cuts = [k for a_, b_ in cuts for k in ((a_, min(b_, l0)), (max(a_, l1), b_)) if k[1]-k[0] > .08]
        off = o+(.012 if i % 2 else -.012)+g.normal(0, .004); tn = float(np.clip(g.normal(.5, .2), .04, .96))
        for a_, b_ in cuts:
            foot = a_ < .4 and s.q == 0; ks = ([a_, min(a_+.45, b_), b_] if foot and b_-a_ > .7 else [a_, b_])
            for k0, k1 in zip(ks, ks[1:]):
                n0 = sum(len(f[0]) for f in s.f); s.board(w.at(c, k0, off), w.at(c, k1, off), b-.006, t, w.d, mat, ch=ch, seed=('st', key, i), tone=tn, ends=k1 == b_ or both, seg=max(1, int((k1-k0)/1.2)), warp=.004); grime(s, n0, soot, moss)
        x += b; i += 1
def grime(s, n0, soot=None, moss=0):
    """Mud thrown up at the foot, soot where told; repaints everything added since face n0."""
    k = 0
    for P, N, U, C, M in s.f:
        if k >= n0:
            y = P[..., 1]; C[..., 2] = np.maximum(C[..., 2], .62*np.exp(-np.maximum(y-.05, 0)/.24)); C[..., 1] = np.maximum(C[..., 1], moss*np.exp(-np.maximum(y-.1, 0)/.5))
            if soot is not None: C[..., 2] = np.maximum(C[..., 2], np.clip(soot(P), 0, 1))
        k += len(P)
def mark(s): return sum(len(f[0]) for f in s.f)
def panel(w, t0, t1, y0, y1, o=0., bulge=.03, soot=None, key=0, mat='Daub', cell=.24, moss=0, uvo=0):
    """Daub (or rubble) between timbers: a soft uneven sheet. y0,y1 numbers or functions of t."""
    s = w.s; Y0 = y0 if callable(y0) else (lambda t: y0+0*t); Y1 = y1 if callable(y1) else (lambda t: y1+0*t); hi = max(Y1(np.linspace(t0, t1, 9)))-min(Y0(np.linspace(t0, t1, 9))); cell = cell*(1, 2.4, 9)[s.q]; na, nb = max(1, int((t1-t0)/cell)), max(1, int(hi/cell)); t = np.linspace(t0, t1, na+1); k = np.linspace(0, 1, nb+1); T, K = np.meshgrid(t, k, indexing='ij'); H = Y0(T)+(Y1(T)-Y0(T))*K; B = w.at(0, 0)+T[..., None]*w.d+H[..., None]*UP; e = np.minimum(np.minimum(T-t0, t1-T), np.minimum(K, 1-K)*hi); D = o+bulge*np.clip(e/.25, 0, 1)**.6+(.016*wave(B, .9, key)+.007*wave(B, 2.6, key+1))*np.clip(e/.12, 0, 1); P = B+D[..., None]*w.out
    n0 = mark(s); f = np.dot(np.cross(w.d, UP), w.out) < 0; s.grid(P, np.stack([T+uvo, H], -1), mat, flip=f, tone=.5+.12*wave(B, .35, key+3), soot=np.clip(.10*(1-np.clip(e/.14, 0, 1)), 0, 1)); grime(s, n0, soot, moss)
def wattle(w, t0, t1, y0, y1, o=0., key=0):
    """Hazel woven round uprights."""
    s = w.s; g = rng('wattle', key)
    if s.q: panel(w, t0, t1, y0, y1, o, 0, mat='OakGrey', key=key); return
    st = np.linspace(t0+.06, t1-.06, max(3, int((t1-t0)/.24)+1))
    for q in st: s.pole([w.at(q, y0-.05, o), w.at(q, y1+.08+g.random()*.07, o)], .019, .015, 'Oak', k=5, tone=.3)
    for i, y in enumerate(np.arange(y0+.03, y1, .047)):
        k = np.linspace(t0, t1, len(st)*2+1); s.pole([w.at(q, y+g.normal(0, .004), o+.024*np.sin((q-st[0])/(st[1]-st[0])*np.pi+(i % 2)*np.pi+np.pi/2)) for q in k], g.uniform(.013, .019), g.uniform(.010, .015), 'Oak' if g.random() < .4 else 'OakGrey', k=5, tone=float(np.clip(g.normal(.42, .16), 0, 1)), cap=False)
def strap(s, a, b, o, w=.055, curl=True):
    """A forged strap hinge with nails, from the hanging side out."""
    a, b = np.asarray(a, float), np.asarray(b, float); d = unit(b-a); u = unit(np.cross(o, d)); s.board(a+o*.008, b+o*.008, w, .012, u, 'Iron', ch=.003, tone=.5, warp=0, taper=.6)
    if s.q == 0:
        for k in np.linspace(.08, .92, 5): s.ball(a+(b-a)*k+o*.016, (.012,)*3, 'Iron', 6)
        if curl:
            for g in (-1, 1): t = np.linspace(0, 1, 9); s.pole([b-d*.06+o*.012+d*(.10*q+.03*np.sin(q*5))+u*g*(.075*np.sin(q*2.6)) for q in t], .008, .004, 'Iron', k=5)
def leaf(s, w, t0, t1, y0, y1, o, boards=4, key=0, hinge=-1, open=0., straps=2, ring=True, mat='OakGrey'):
    """A boarded door or shutter hung on one side; open in radians."""
    c0 = t0 if hinge < 0 else t1; L = t1-t0; di = w.d*(1 if hinge < 0 else -1); ax = di*np.cos(open)+w.out*np.sin(open); no = unit(np.cross(ax, UP)); no = no if np.dot(no, w.out) > 0 or abs(np.dot(no, w.out)) < .02 and np.dot(no, di) < 0 else -no; base = w.at(c0, 0, o); g = rng('leaf', key); e = np.r_[0, np.cumsum(g.uniform(.8, 1.2, boards))]; e = e/e[-1]*L; n0 = mark(s)
    for i in range(boards): c = (e[i]+e[i+1])/2; s.board(base+ax*c+UP*(y0+g.random()*.012), base+ax*c+UP*(y1-g.random()*.012), e[i+1]-e[i]-.006, .042, ax, mat, ch=.007, seed=('leaf', key, i), seg=1, warp=.002)
    for y in np.linspace(y0+(y1-y0)*.17, y1-(y1-y0)*.17, straps): strap(s, base+ax*.01+UP*y+no*.021, base+ax*L*.80+UP*y+no*.021, no, .05 if L > 1 else .034, L > .9)
    if ring and s.q == 0: c = base+ax*L*.86+UP*(y0+(y1-y0)*.5)+no*.03; k = np.linspace(0, 2*np.pi, 13)[:-1]; s.pole([c+ax*.055*np.cos(q)+UP*(-.05+.055*np.sin(q)) for q in k], .008, .008, 'Iron', k=5, closed=True); s.ball(c, (.018,)*3, 'Iron', 6)
    grime(s, n0)
def window(w, c, y, wd=.70, ht=.78, o=.1, key=0, open=0., carved=False):
    """A shuttered opening in an oak frame."""
    s = w.s; t0, t1 = c-wd/2, c+wd/2; f = .11; P = np.stack([np.stack([w.at(t0, y, o-.09), w.at(t0, y+ht, o-.09)]), np.stack([w.at(t1, y, o-.09), w.at(t1, y+ht, o-.09)])]); s.grid(P, P[..., :2]*0+.1, 'OakGrey', flip=np.dot(np.cross(w.d, UP), w.out) < 0, soot=1.)
    if s.q == 2: P = P+w.out*.13; s.grid(P, np.array([[[0, 0], [0, 1]], [[1, 0], [1, 1]]])*.8, 'OakGrey', flip=np.dot(np.cross(w.d, UP), w.out) < 0, tone=.35); return
    for x in (t0-f/2, t1+f/2): s.board(w.at(x, y-.05, o-.02), w.at(x, y+ht+.05, o-.02), f, .13, w.d, 'OakGrey', ch=.012, tone=.38)
    s.board(w.at(t0-.24, y+ht+f/2, o), w.at(t1+.24, y+ht+f/2, o), f+.03, .16, UP, 'OakGrey', tone=.40); s.board(w.at(t0-.26, y-f/2, o+.03), w.at(t1+.26, y-f/2, o+.03), f-.02, .21, UP, 'OakGrey', tone=.45); g = rng('win', key)
    if s.q == 0:
        for x in np.linspace(t0+.1, t1-.1, 4): s.pole([w.at(x, y, o-.05), w.at(x, y+ht, o-.05)], .014, .014, 'Oak', k=6, tone=.25)
    leaf(s, w, t0, c, y+.01, y+ht-.01, o+.055, 2, (key, 1), -1, open, 2, False); leaf(s, w, c, t1, y+.01, y+ht-.01, o+.055, 2, (key, 2), 1, open*.55 if open else 0, 2, False)
def door(w, c, wd=1.36, ht=2.06, o=.2, key=0, row=None):
    """The gable door where the old one stood, its posts and head round it."""
    s = w.s; f = .19
    for g in (-1, 1): s.board(w.at(c+g*(wd/2+f/2), 0, o-.05), w.at(c+g*(wd/2+f/2), ht+.05, o-.05), f, .24, w.d, 'OakGrey', ch=.02, tone=.42, seed=('dp', key, g))
    s.board(w.at(c-wd/2-f-.12, ht+.14, o-.02), w.at(c+wd/2+f+.12, ht+.14, o-.02), .22, .28, UP, 'OakGrey', ch=.022, tone=.46, bow=UP*.03)
    if row is not None and s.q < 2:
        fl = np.dot(np.cross(w.d, UP), w.out) < 0; A, B = (c-wd/2-f, c+wd/2+f); a, b = (w.at(B, ht+.15, o+.125), w.at(A, ht+.15, o+.125)) if fl else (w.at(A, ht+.15, o+.125), w.at(B, ht+.15, o+.125)); s.strip(a, b, .17, UP, row, at=.3, out=.012)
        for g in (-1, 1): x = c+g*(wd/2+f/2); p, q = w.at(x, .35, o+.07), w.at(x, ht-.02, o+.07); s.strip(p, q, .15, w.d*(-1 if fl else 1)*-1 if np.dot(np.cross(UP, w.d*(-1 if fl else 1)*-1), w.out) > 0 else w.d*(-1 if fl else 1), row, at=.1, out=.012)
    s.board(w.at(c-wd/2-.05, .06, o), w.at(c+wd/2+.05, .06, o), .30, .12, w.out, 'OakGrey', ch=.02, tone=.5, soot=.4); leaf(s, w, c-wd/2, c+wd/2, .13, ht+.02, o, 5, ('door', key), -1, 0, 3)
def firewood(s, p, d, up=5, n=9, out=X, L=.42, key=0):
    """Split logs stacked along d, ends to 'out'."""
    if s.q == 2: return
    g = rng('wood', key); out = unit(out); d = unit(d)
    for j in range(up):
        for i in range(n-(j % 2)):
            if s.q and (i+j) % 2: continue
            r = g.uniform(.055, .08); c = np.asarray(p, float)+d*((i+(j % 2)*.5)*.145)+UP*(.075+j*.122); a = c-out*L/2+g.normal(0, .012, 3); b = c+out*L/2+g.normal(0, .015, 3); s.pole([a, b], r, r*.94, 'OakGrey' if g.random() < .5 else 'Oak', k=6, lump=.14, tone=float(g.uniform(.2, .8)), seed=(key, i, j))
def lean(s, w, t0, t1, hi, lo, deep=1.05, key=0, roof='Thatch'):
    """An outshot against a wall: posts, hurdle or boards, its own bit of roof."""
    n = max(2, int((t1-t0)/1.5)+1)
    for q in np.linspace(t0+.1, t1-.1, n): s.board(w.at(q, 0, deep), w.at(q, lo, deep), .15, .15, w.d, 'OakGrey', tone=.4, seed=(key, 'l', q))
    s.board(w.at(t0, lo+.05, deep), w.at(t1, lo+.05, deep), .15, .13, UP, 'OakGrey', tone=.45)
    k = (4, 2, 1)[s.q]; m = max(2, int((t1-t0)/(.3, .8, 3)[s.q])); T, K = np.meshgrid(np.linspace(t0-.25, t1+.25, m+1), np.linspace(0, 1, k+1), indexing='ij'); D = .1+K*(deep+.25); H = hi-(hi-lo-.12)*(K*(deep+.35)/(deep+.1))+.12; P = w.at(0, 0)+T[..., None]*w.d+D[..., None]*w.out+UP*H[..., None]; P = P+UP*(.02*wave(P, .8, key if isinstance(key, int) else 7))[..., None]; sl = np.hypot(deep, hi-lo); f = np.dot(np.cross(w.d, w.out), UP) < 0; ms = np.clip(.35+.5*wave(P, .4, 5), 0, 1); s.grid(P, np.stack([T, -K*sl], -1), roof, flip=f, moss=ms); s.grid(P-UP*.16, np.stack([T, -K*sl], -1), roof, flip=not f, tone=.3, soot=.3)
    for e, fl in ((P[:, -1], f),): s.grid(np.stack([e, e-UP*.16+w.out*.02], 1), np.stack([np.stack([T[:, 0], 0*T[:, 0]], 1), np.stack([T[:, 0], 0*T[:, 0]-.16], 1)], 1), roof, flip=fl, tone=.4)
    for e, g in ((P[0], 1), (P[-1], 0)): s.grid(np.stack([e, e-UP*.16], 1), np.stack([np.stack([K[0]*sl, 0*K[0]], 1), np.stack([K[0]*sl, 0*K[0]-.16], 1)], 1), roof, flip=bool(g) == (not f), tone=.4)

def shell(s, w, d, h): return dict(front=Wall(s, V(-w/2, 0, -d/2), V(w/2, 0, -d/2), -Z, h), back=Wall(s, V(w/2, 0, d/2), V(-w/2, 0, d/2), Z, h), right=Wall(s, V(w/2, 0, -d/2), V(w/2, 0, d/2), X, h), left=Wall(s, V(-w/2, 0, d/2), V(-w/2, 0, -d/2), -X, h))
def closed(q, kind, w=6., d=7., h=2.95):
    s = Shop(q); W = shell(s, w, d, h); r = Roof(w, d, h, seed=kind*13, tan=(.88, .84, .94, .86, .80)[kind], hip=((0, 0), (0, 0), (1.15, 1.15), (0, 1.5), (0, 0))[kind], verge=.62 if kind != 4 else .42, thick=.30 if kind != 4 else .13, over=.60 if kind != 4 else .5, sag=(.07, .11, .06, .09, .03)[kind]); r.build(s, 'Shingle' if kind == 4 else 'Thatch', moss=(.35, .75, .5, .9, .8)[kind], roll=kind != 4)
    gable = lambda P: .85*np.exp(-((r.ridge-.55-P[..., 1])/.75)**2)*np.exp(-(P[..., 0]/1.1)**2)+.30*np.clip((P[..., 1]-h-.6)/2, 0, 1); post = .24
    for k, u in W.items():
        end = k in ('front', 'back'); hp = r.hip[0 if k == 'front' else 1]; lid = r.ridge-hp+r.verge*r.hiptan-r.thick*1.5 if hp else 99; rake = lambda t, u=u, lid=lid: np.minimum(h+.04+np.minimum(t, w-t)*r.tan, lid)
        dr = [(w/2-.92, w/2+.92, 0, 2.38)] if k == 'front' else []; wins = {'front': [(.19*w, 1.22), (.81*w, 1.22)], 'left': [(d*.36, 1.25)], 'right': [], 'back': []}[k] if kind != 2 else {'front': [(.81*w, 1.25)], 'left': [(d*.3, 1.25), (d*.72, 1.25)], 'right': [], 'back': []}[k]
        ww, wh = (.70, .78) if kind != 4 else (.5, .85); holes = dr+[(c-ww/2-.09, c+ww/2+.09, y-.08, y+wh+.08) for c, y in wins]
        if kind in (0, 3):                                                              # ---- timber frame and daub
            y0 = .24 if kind == 0 else .86; xs = {True: [0, .335*w, .665*w, w], False: [0, d*.21, d*.51, d*.76, d]}[end]
            if kind == 3: stone(u, 0, u.L, 0, .84, key=(kind, k), skip=dr)
            s.board(u.at(-.06, y0-.02, .02), u.at(u.L+.06, y0-.02, .02), .24, .30, UP, 'OakGrey', ch=.025, tone=.38, seg=5, soot=.3 if kind == 0 else 0) if not dr else [s.board(u.at(a, y0-.02, .02), u.at(b, y0-.02, .02), .24, .30, UP, 'OakGrey', ch=.025, tone=.38, seg=2, soot=.3 if kind == 0 else 0) for a, b in ((-.06, w/2-.78), (w/2+.78, w+.06))]
            for i, x in enumerate(xs):
                x = min(max(x, .10), u.L-.10); s.board(u.at(x, y0, .03), u.at(x, h, .03), post, .27, u.d, 'OakGrey', ch=.022, tone=.36, seed=(kind, k, i))
            s.board(u.at(-.12 if end else -.25, h-.03, .05), u.at(u.L+(.12 if end else .25), h-.03, .05), .25, .30, UP, 'OakGrey', ch=.024, tone=.42, seg=5)
            mid = 1.02 if kind == 0 else 1.62
            for a, b in zip(xs, xs[1:]):
                a_, b_ = a+post/2-.02, b-post/2+.02; hs = [q_ for q_ in holes if q_[0] < b_ and q_[1] > a_]
                if any(q_[2] == 0 for q_ in hs):
                    panel(u, a_, b_, 2.34, h-.1, -.02, .02, key=11); continue
                if hs: panel(u, a_, b_, y0+.1, hs[0][2]+.05, -.02, key=hash_(kind, k, a)); panel(u, a_, b_, hs[0][3]-.05, h-.1, -.02, .015, key=hash_(kind, k, a, 1)); panel(u, a_, hs[0][0]+.05, hs[0][2]+.03, hs[0][3]-.03, -.02, .0, key=3); panel(u, hs[0][1]-.05, b_, hs[0][2]+.03, hs[0][3]-.03, -.02, .0, key=4); continue
                g = rng('bay', kind, k, a); sty = int(g.integers(0, 3)); panel(u, a_, b_, y0+.1, h-.1, -.02, key=hash_(kind, k, a), uvo=g.random()*3)
                if sty == 0: s.board(u.at(a_-.05, mid, .055), u.at(b_+.05, mid, .055), .17, .13, UP, 'OakGrey', tone=.45)
                else: f = 1 if (x := (a+b)/2) < u.L/2 else -1; p0, p1 = (a_-.02, b_+.02) if f > 0 else (b_+.02, a_-.02); s.board(u.at(p0, y0+.12, .055), u.at(p1, h-.35, .055), .19, .11, u.d, 'OakGrey', tone=.4, bow=u.d*(-.16*f)+UP*.08)
            if end:                                          # gable frame
                top = rake; panel(u, .05, w-.05, h+.08, lambda t: np.maximum(top(t), h+.1), -.03, .0, soot=gable, key=21+kind, uvo=1.3); s.board(u.at(w/2, h+.1, .03), u.at(w/2, min(r.ridge-.42, lid), .03), .20, .2, u.d, 'OakGrey', tone=.35, soot=.3); y2 = min(h+w*.5*r.tan*.46, lid-.12); x2 = (y2-h)/r.tan
                s.board(u.at(x2-.1, y2, .05), u.at(w-x2+.1, y2, .05), .19, .17, UP, 'OakGrey', tone=.42, soot=.12)
                for f in (-1, 1): s.board(u.at(w/2+f*w*.33, h+.12, .045), u.at(w/2+f*.12, y2-.05, .045), .16, .12, u.d, 'OakGrey', tone=.4, bow=u.d*f*.10); s.board(u.at(w/2+f*(w/2+.02), h-.10, .06), u.at(w/2+f*(0 if not hp else w/2-(lid-h)/r.tan), min(r.ridge-.42, lid), .06), .22, .14, u.d, 'OakGrey', tone=.4, seg=4)
        elif kind in (1, 2):                                                            # ---- all oak: upright staves, or boards laid between posts
            if end or kind == 1: staves(u, .34 if kind == 1 else .27, .09, .03, .16, holes, key=(kind, k), soot=gable if end else None, moss=.25) if not end else (setattr(u, 'top', rake), staves(u, .34 if kind == 1 else .27, .09, .03, .16, holes, key=(kind, k), soot=gable, moss=.2))
            else:
                y = .2; g = rng('laid', k); i = 0
                while y < h-.05:
                    b = min(g.uniform(.24, .36), h-y); b = h-y if h-y-b < .12 else b; sp = [(0, u.L)]
                    for q_ in holes:
                        if y+b/2 > q_[2] and y+b/2 < q_[3]: sp = [z for a_, b_ in sp for z in ((a_, q_[0]), (q_[1], b_)) if z[1]-z[0] > .1]
                    n0 = mark(s); [s.board(u.at(a_, y+b/2, .02+(i % 2)*.012), u.at(b_, y+b/2, .02+(i % 2)*.012), b-.007, .09, UP, 'OakGrey', seed=(k, i, a_), seg=5, warp=.004) for a_, b_ in sp]; grime(s, n0, None, .25); y += b; i += 1
            for a, b in ([(-.08, u.L+.08)] if not dr else [(-.08, w/2-.78), (w/2+.78, w+.08)]): n0 = mark(s); s.board(u.at(a, .13, .04), u.at(b, .13, .04), .27, .30, UP, 'OakGrey', ch=.03, tone=.36, seg=4); grime(s, n0, None, .4)
            s.board(u.at(-.1 if end else -.3, h-.03, .05), u.at(u.L+(.1 if end else .3), h-.03, .05), .24, .27, UP, 'OakGrey', ch=.022, tone=.42, seg=5)
            if kind == 1 and not end:                                                    # raking props outside, as great halls had
                for q_ in np.linspace(.35, u.L-.35, 4 if k == 'left' else 3): n0 = mark(s); s.board(u.at(q_, .0, .42), u.at(q_, h-.12, .13), .19, .17, u.d, 'OakGrey', ch=.02, tone=.38, seed=(k, q_)); grime(s, n0, None, .3)
            else:
                for q_ in ((0.07, u.L-.07) if end else np.linspace(.07, u.L-.07, 4)): n0 = mark(s); s.board(u.at(q_, 0, .05), u.at(q_, h, .05), .27, .30, u.d, 'OakGrey', ch=.03, tone=.36, seed=(k, q_)); grime(s, n0, None, .3)
            if end:
                y2 = h+w*.25*r.tan; s.board(u.at(w*.25-.1, y2, .09), u.at(w*.75+.1, y2, .09), .20, .10, UP, 'OakGrey', tone=.42, soot=.15)
        else:                                                                           # ---- rubble with dressed corners
            setattr(u, 'top', rake); stone(u, 0, u.L, 0, h, key=(kind, k), skip=holes, quoins=True)
            if end: panel(u, .0, w, h-.02, lambda t: np.maximum(h+.04+np.minimum(t, w-t)*r.tan, h), .02, .0, soot=gable, key=31, mat='Stone', cell=.4)
        for i, (c, y) in enumerate(wins): window(u, c, y, ww, wh, .10, (kind, k, i), open=(1.9 if (kind+i) % 2 == 0 else 0))
        if dr: door(u, w/2, key=kind, row=(0, None, 2, 1, 1)[kind])
    if kind != 4:                                                                        # rafter feet, barge boards
        for f in (-1, 1):
            if q < 2:
                for z in np.linspace(-d/2, d/2, 8): s.board(V(f*(w/2-.1), h+.02, z), V(f*(r.X-.10), h+.02-(r.over)*r.tan, z), .10, .12, Z, 'OakGrey', tone=.35, ends=True)
            if kind == 1:
                for sz in (-1, 1):
                    e = sz*(r.Z+.05); n0 = mark(s); s.board(V(f*(r.X+.02), r.eave-.26, e), V(-f*.46, r.ridge+.46*r.tan-.22, e), .23, .06, UP, 'OakGrey', ch=.012, tone=.5, seg=6)
                    if q == 0: a = V(-f*.44, r.ridge+.44*r.tan-.2, e); s.board(a, a+V(-f*.12, .30, 0), .20, .055, X, 'OakGrey', taper=.35, tone=.5); s.board(a+V(-f*.04, .20, 0), a+V(-f*.26, .22, 0), .10, .05, UP, 'OakGrey', taper=.4, tone=.45)
    else:
        for i in range(14 if q < 2 else 1):
            z0, z1 = (-r.Z+i*2*r.Z/14, -r.Z+(i+1)*2*r.Z/14) if q < 2 else (-r.Z, r.Z); y = r.ridge-.02
            for f in (-1, 1): s.board(V(f*.10, y-.05, z0), V(f*.10, y-.05, z1), .24, .04, unit(V(f, -r.tan, 0)), 'OakGrey', ch=.006, ends=q == 0, moss=.4)
    # what gathers round a house; +x is away from the street, -x is the street
    R, Lf, F, Bk = W['right'], W['left'], W['front'], W['back']
    if kind == 0: firewood(s, Lf.at(d*.53, 0, .36), Lf.d, 6, 13, -X, key=1); lean(s, R, 1.0, 4.6, 2.35, 1.55, 1.05, key=2); wattle(R, 1.05, 4.5, .06, 1.5, 1.05, key=2)
    if kind == 1: lean(s, R, .4, 6.6, 2.5, 1.6, 1.15, key=3); Rw = Wall(s, R.at(.45, 0, 1.15), R.at(6.5, 0, 1.15), X, 1.58); staves(Rw, .3, .06, -.02, .04, key=77, moss=.4); firewood(s, F.at(.35, 0, .38), F.d, 4, 6, -Z, key=5)
    if kind == 2:
        firewood(s, R.at(1.2, 0, .40), R.d, 7, 22, X, key=6)
        if q == 0:                                                                       # a ladder on its pegs, a yoke and a sieve
            for y in (1.30, 1.62): s.pole([Lf.at(1.0+.0, y-.12, .20), Lf.at(1.0+.0, y-.12, .20)+Lf.d*0+UP*.0-X*.0+Z*.001], .01, .01, 'Oak')
            for y in (2.18, 2.52): s.pole([Lf.at(.9, y, .22), Lf.at(4.3, y+.03, .22)], .030, .026, 'Oak', k=7, tone=.55)
            for t in np.linspace(1.1, 4.1, 10): s.pole([Lf.at(t, 2.14, .22), Lf.at(t, 2.56, .22)], .016, .016, 'Oak', k=6, tone=.6)
            for t in (1.4, 3.7): s.pole([Lf.at(t, 2.14, .06), Lf.at(t, 2.15, .30)], .02, .016, 'Oak', k=6)
    if kind == 3: lean(s, R, 2.6, 6.2, 2.3, 1.5, 1.0, key=4, roof='Thatch'); firewood(s, R.at(2.8, 0, .5), R.d, 7, 21, X, .6, key=8); wattle(F, .06, 1.5, .02, .95, .55, key=9)
    if kind == 4: firewood(s, R.at(1.5, 0, .4), R.d, 5, 16, X, key=10)
    return s
def hash_(*k): return zlib.crc32(repr(k).encode()) % 9973
def stone(u, t0, t1, y0, y1, key=0, skip=(), quoins=False, o=.02):
    """Rubble laid in lime: an uneven sheet broken at the openings, with real blocks at foot and corners."""
    s = u.s; hs = sorted([q for q in skip], key=lambda q: q[0]); x = t0
    for a, b, lo, hi in hs+[(t1, t1, 0, 0)]:
        if a > x: panel(u, x, a, y0, y1, o, .015, key=hash_(key, x), mat='Stone', cell=.3, moss=.45, uvo=0)
        if b > a:
            if lo > y0+.1: panel(u, a, b, y0, min(lo, y1), o, 0, key=2, mat='Stone', moss=.45)
            if hi < y1-.05: panel(u, a, b, hi, y1, o, 0, key=2, mat='Stone')
        x = max(x, b)
    if s.q == 2: return
    g = rng('quoin', key); xs = [t0+.02, t1-.02] if quoins else [t0+.02, t1-.02]
    for e, x in enumerate(xs):
        y = y0; i = 0
        while y < y1-.08:
            b = min(g.uniform(.24, .36), y1-y); L = (.52 if (i+e) % 2 else .30)*g.uniform(.9, 1.1); f = 1 if e == 0 else -1; n0 = mark(s); s.board(u.at(x-f*.06, y+b/2, o+.0), u.at(x+f*L, y+b/2, o+.0), b-.02, .13, UP, 'Stone', ch=.022, tone=float(g.uniform(.5, .85)), warp=.008, seg=1); grime(s, n0, None, .4); y += b; i += 1
def paving(s, w, d, stonewall):
    """What is underfoot: worn flags in the church, beaten earth in a barn."""
    g = rng('paving', w)
    if not stonewall or s.q == 2:
        n, m = ((26, 28), (8, 9), (2, 2))[s.q]; x, z = np.meshgrid(np.linspace(-w/2, w/2, n+1), np.linspace(-d/2-.25, d/2, m+1), indexing='ij'); P = np.stack([x, 0*x, z], -1); k = wave(P, .5, 3); P[..., 1] = .030+.008*k; s.grid(P, P[..., [0, 2]], 'Flag' if stonewall else 'Earth', flip=True, tone=.45+.12*k, soot=.25); return
    z = -d/2-.2; i = 0
    s.grid(np.array([[V(-w/2, .042, -d/2-.2), V(-w/2, .042, d/2)], [V(w/2, .042, -d/2-.2), V(w/2, .042, d/2)]]), np.array([[[0, 0], [0, d]], [[w, 0], [w, d]]]), 'Earth', tone=.3, soot=.5)
    while z < d/2-.1:
        deep = min(g.uniform(.62, .95), d/2-z); x = -w/2
        while x < w/2-.05:
            L = g.uniform(.55, 1.25); L = L if w/2-x-L > .4 else w/2-x; s.board(V(x+.006, .026, z+deep/2), V(x+L-.006, .026, z+deep/2), deep-.012, .046+.008*g.random(), Z, 'Flag', ch=.010, seg=1, warp=.002, tone=float(g.uniform(.3, .8)), soot=float(g.uniform(.12, .4)), seed=('flag', i)); x += L; i += 1
        z += deep
def shed(q, w=8., d=9., h=3.4, stonewall=False, floor=False):
    """Open to -z: posts, three walls, the underside of the roof on show."""
    s = Shop(q); floor and paving(s, w, d, stonewall); W = shell(s, w, d, h); r = Roof(w, d, h, seed=91+stonewall, tan=.78 if not stonewall else .80, sag=.12 if not stonewall else .04, thick=.30 if not stonewall else .13, over=.60 if not stonewall else .5, verge=.6 if not stonewall else .42); r.build(s, 'Shingle' if stonewall else 'Thatch', moss=.7, roll=not stonewall, soot=.22)
    for k in ('back', 'right', 'left'):
        u = W[k]
        if k == 'back': u.top = lambda t: h+.04+np.minimum(t, w-t)*r.tan
        if stonewall:
            stone(u, 0, u.L, 0, h, key=('sh', k), quoins=True); inn = Wall(s, u.at(u.L, 0), u.at(0, 0), -u.out, h); panel(inn, 0, u.L, 0, h, .09, .01, key=5, mat='Flag', cell=.5)
            if k == 'back': panel(u, 0, w, h-.02, u.top, .02, 0, key=6, mat='Stone', cell=.5); panel(inn, 0, w, h-.02, u.top, .09, 0, key=7, mat='Flag', cell=.5)
        else: staves(u, .33, .09, .02, .14, key=('shed', k), moss=.3)
        n0 = mark(s); s.board(u.at(-.1, .11, .03), u.at(u.L+.1, .11, .03), .24, .28, UP, 'OakGrey', ch=.03, tone=.36, seg=5) if not stonewall else None; grime(s, n0, None, .4); s.board(u.at(-.3, h, .04), u.at(u.L+.3, h, .04), .24, .27, UP, 'OakGrey', ch=.022, tone=.42, seg=5)
    nb = 5; zs = np.linspace(-d/2, d/2, nb)
    for i, z in enumerate(zs):
        for f in (-1, 1): n0 = mark(s); s.board(V(f*(w/2+(.03 if not stonewall else -.12)), 0, z), V(f*(w/2+(.03 if not stonewall else -.12)), h, z), .27, .28, X, 'OakGrey', ch=.03, tone=.36, seed=('sp', i, f)); grime(s, n0, None, .3); s.board(V(f*(w/2-.1), h*.66, z), V(f*(w/2-1.15), h-.02, z), .15, .14, Z, 'OakGrey', tone=.4, bow=V(f*.10, .10, 0)); s.board(V(f*(w/2+.02), h+.02, z), V(0, r.ridge-r.thick*1.27-.06, z), .15, .16, Z, 'OakGrey', tone=.36, soot=.2, seg=4)
        s.board(V(-w/2-.1, h+.05, z), V(w/2+.1, h+.05, z), .26, .22, UP, 'OakGrey', ch=.022, tone=.4, bow=UP*.07, soot=.12); s.board(V(0, h+.1, z), V(0, r.ridge-r.thick*1.27-.05, z), .16, .15, X, 'OakGrey', tone=.38, soot=.2)
    if q < 2:
        for f in (-1, 1):
            for k in (.36, .68): x = f*w/2*(1-k); s.board(V(x, r.under(x)-.05, -r.Z+.1), V(x, r.under(x)-.05, r.Z-.1), .11, .11, X, 'OakGrey', tone=.33, soot=.2, seg=5)
            for z in np.linspace(-d/2-.4, d/2+.4, 15 if q == 0 else 8): s.pole([V(f*(r.X-.12), r.under(r.X-.12)+.03, z), V(0, r.under(0)+.0, z)], .042, .034, 'Oak', k=6, tone=.3, soot=.3, cap=False)
    return s
