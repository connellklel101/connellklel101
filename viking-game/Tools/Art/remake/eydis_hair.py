"""Her hair: locks combed back over a filler from a soft hairline, four sunk scalp braids that run into one long plait with gold bands, and loose strands, baby hairs and brows.
All in the head frame of eydis.py (mm). Locks and braids -> EydisHair.obj; single hairs -> Strands/EydisHair.obj (the game drops those far off)."""
from eydis import *
CEN = np.array((0., 26., 22.)); BUN = np.array((0., -36., -44.)); rng = np.random.default_rng(23)
F = lambda p: H.field(p.astype('f4'), ears=False)
def grad(p, h=.6):
    g = np.column_stack([F(p + d) - F(p - d) for d in np.eye(3) * h]); return g / np.maximum(np.linalg.norm(g, axis=1, keepdims=True), 1e-6)
def lift(p, h, it=4):
    """Moves points to h mm above the skin. p: (..., 3); h broadcastable."""
    s = p.shape; q = p.reshape(-1, 3).copy(); h = np.broadcast_to(h, s[:-1]).ravel()
    for _ in range(it): q -= grad(q) * (F(q) - h)[:, None] * .95
    return q.reshape(s)
def comb(root, n, end=BUN, t0=0.):
    """Paths over the skull from each root to the bun: great circles, kept above the ears."""
    a, b = root - CEN, np.broadcast_to(end - CEN, root.shape); la, lb = np.linalg.norm(a, axis=1), np.linalg.norm(b, axis=1); a, b = a / la[:, None], b / lb[:, None]; t = np.linspace(t0, 1, n)[None, :, None]
    m = a + b + np.array((0, 1.1, -.1)) * step(root[:, 1:2], -12, 30) + a * (.25, 0, 0); m /= np.linalg.norm(m, axis=1, keepdims=True); d = (1 - t) ** 2 * a[:, None] + 2.4 * t * (1 - t) * m[:, None] + t * t * b[:, None]
    p = d / np.linalg.norm(d, axis=2, keepdims=True) * (la[:, None, None] * (1 - t) + lb[:, None, None] * t) + CEN
    over = step(np.abs(p[..., 0]), 40, 58) * np.exp(-((p[..., 2] - 8) / 26) ** 2) * (root[:, 1] > 0)[:, None] * np.minimum(t[..., 0] * 5, 1); p[..., 1] += np.maximum(36 - p[..., 1], 0) * over; return p
def vol(p):
    """How high the combed hair stands off the skull (mm): nothing at the hairline, most at the crown."""
    q = p.reshape(-1, 3); y, z = q[:, 1], q[:, 2]; return (step(hairline(q), -1, 46) ** .9 * (3.2 + 5.2 * step(y, 26, 82) + 6.8 * step(z, 62, -15) * step(y, -30, 45))).reshape(p.shape[:-1])
def frame(P, up=None):
    T = np.gradient(P, axis=-2); T /= np.maximum(np.linalg.norm(T, axis=-1, keepdims=True), 1e-9)
    N = grad(P.reshape(-1, 3)).reshape(P.shape) if up is None else np.broadcast_to(up, P.shape); N = N - (N * T).sum(-1, keepdims=True) * T; N /= np.maximum(np.linalg.norm(N, axis=-1, keepdims=True), 1e-9); return T, N, np.cross(T, N)
class Bag:
    def __init__(s): s.v, s.t, s.uv, s.n, s.c = [], [], [], [], 0
    def add(s, v, t, uv, n): s.v.append(v.reshape(-1, 3)); s.uv.append(uv.reshape(-1, 2)); s.n.append(n.reshape(-1, 3)); s.t.append(t + s.c); s.c += v.size // 3
    def grid(s, V, UV, N, wrap=False):
        """V: rows along, columns across."""
        a, b = V.shape[:2]; i, j = np.meshgrid(np.arange(a - 1), np.arange(b if wrap else b - 1), indexing='ij'); k = (j + 1) % b; q = i * b + j, i * b + k, (i + 1) * b + j, (i + 1) * b + k
        t = np.concatenate((np.stack((q[0], q[1], q[2]), -1).reshape(-1, 3), np.stack((q[1], q[3], q[2]), -1).reshape(-1, 3))); v, n = V.reshape(-1, 3), N.reshape(-1, 3)
        f = np.einsum('ij,ij->i', np.cross(v[t[:, 1]] - v[t[:, 0]], v[t[:, 2]] - v[t[:, 0]]), n[t[:, 0]]) < 0; t[f] = t[f][:, ::-1]; s.add(V, t, UV, N)
    def save(s, path):
        v, t, uv, n = (np.concatenate(k) for k in (s.v, s.t, s.uv, s.n)); w = world(v); write_obj(path, 'EydisHair', w, t, uv, n / np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-9)); return len(v), len(t)
def drape(p, n, gap=15.):
    """A path pulled onto her neck, wool and fur until its middle rides gap mm above them."""
    import eydis_pack; from mathutils.bvhtree import BVHTree; from mathutils import Vector
    r = eydis_pack.read(); q = r['v'].astype(float) * 1000; q[:, 1] -= Y0; tree = BVHTree.FromPolygons([Vector(k) for k in q], [tuple(map(int, k)) for k in r['tri']]); P = spline(p, n); side = P[:, 0].copy(); Z = np.arange(-200., -60, 4)
    top = [max((h[0].y for x in range(-12, 21, 4) if (h := tree.ray_cast(Vector((x, 40, z)), Vector((0, -1, 0))))[0]), default=-999) for z in Z]      # the cloth's height, so it spans the hollow under the fur
    for turn in range(400):
        if turn < 380: P[3:-1] += .3 * ((P[2:-2] + P[4:]) / 2 - P[3:-1])
        for i in range(3, n):
            c, _, _, d = tree.find_nearest(Vector(P[i])); P[i] += (P[i] - np.array(c)) / max(d, 1e-6) * np.clip(gap - d, -.9, 3) * (.5 if turn < 380 else .3)
        if turn < 380: s = np.r_[0, np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]; P = np.column_stack([np.interp(np.linspace(0, s[-1], n), s, P[:, k]) for k in range(3)])
        P[3:, 0] = side[3:]; k = (P[:, 2] > -200) & (P[:, 2] < -64); P[k, 1] = np.maximum(P[k, 1], np.interp(P[k, 2], Z, top) + 12)                              # held on its line, so it never slides off the spine
    d = np.array([tree.find_nearest(Vector(k))[3] for k in P]); print('plait above the cloth, mm: least', d[8:].min().round(1), 'most', d[8:].max().round(1), 'end', P[-1].round()); return P
COLS = 9                                                     # tone columns in the texture: 0-5 locks light to dark, 6 braids, 7 single hairs, 8 gold
def lock(bag, P, width, thick, tone, up=None, v0=.02):
    """A flattened, rounded lock: arc of 5 across."""
    T, N, B = frame(P, up); k = np.linspace(-1, 1, 4); u0 = (tone + .06) / COLS; du = .88 / COLS; m = len(P)
    V = P[:, None] + B[:, None] * (k[None, :, None] * width[:, None, None]) + N[:, None] * ((1 - k ** 2)[None, :, None] * thick[:, None, None] - .35 * thick[:, None, None])
    No = N[:, None] + B[:, None] * (k[None, :, None] * .85); UV = np.stack(np.broadcast_arrays(u0 + du * (k * .5 + .5)[None], np.linspace(v0, .98, m)[:, None]), -1); bag.grid(V, UV, No)
def braid(bag, P, r, up=None, pitch=5.2, side=1.55, flat=.95, tone=6, sides=6, v1=.98):
    """Three strands: across = side r sin u, out = flat r sin 2u, for u = along/pitch + 2 pi k/3."""
    s = np.r_[0, np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]; m = max(int(s[-1] / 3.4), 8); q = np.linspace(0, s[-1], m); at = lambda a: np.column_stack([np.interp(q, s, a[:, i]) for i in range(a.shape[1])])
    N0 = frame(P, up)[1]; P2, N2 = at(P), at(N0); T, N, B = frame(P2, N2); R = np.interp(q, s, r)
    for k in range(3):
        u = np.cumsum(np.r_[0, np.diff(q)] / (pitch * R)) * 2 * np.pi / 1.0 + 2 * np.pi * k / 3
        C = P2 + B * (side * .62 * R * np.sin(u))[:, None] + N * (flat * .5 * R * np.sin(2 * u))[:, None]; t2, n2, b2 = frame(C, N); a = np.arange(sides + 1) / sides * 2 * np.pi
        w, h = .74 * R, .56 * R; V = C[:, None] + b2[:, None] * (np.cos(a)[None, :, None] * w[:, None, None]) + n2[:, None] * (np.sin(a)[None, :, None] * h[:, None, None]); No = b2[:, None] * (np.cos(a) * .75)[None, :, None] + n2[:, None] * np.sin(a)[None, :, None]
        UV = np.stack(np.broadcast_arrays((tone + .06 + .88 * np.arange(sides + 1) / sides)[None] / COLS, (.05 + (v1 - .05) * q / q[-1])[:, None]), -1); bag.grid(V, UV, No)
def hair(bag, P, w, dark=.5, up=None):
    """Single hairs as thin ribbons facing out. P: (count, points, 3); w: half width per hair at the root."""
    c, m = P.shape[:2]; T = np.gradient(P, axis=1); T /= np.maximum(np.linalg.norm(T, axis=2, keepdims=True), 1e-9); N = up if up is not None else np.broadcast_to((P.mean(1) - CEN)[:, None], P.shape); B = np.cross(T, N); B /= np.maximum(np.linalg.norm(B, axis=2, keepdims=True), 1e-9); N = np.cross(B, T)
    tw = rng.uniform(-.9, .9, c)[:, None, None]; S = (B * np.cos(tw) + N * np.sin(tw)) * (np.asarray(w)[:, None] * (1 - .85 * np.linspace(0, 1, m) ** 2))[..., None]; V = np.stack((P - S, P + S), 2).reshape(-1, 3); No = np.repeat((N + .5 * B * 0)[:, :, None], 2, 2).reshape(-1, 3)
    i = (np.arange(c)[:, None] * m + np.arange(m - 1)).ravel() * 2; t = np.concatenate((np.column_stack((i, i + 1, i + 2)), np.column_stack((i + 1, i + 3, i + 2)))); f = np.einsum('ij,ij->i', np.cross(V[t[:, 1]] - V[t[:, 0]], V[t[:, 2]] - V[t[:, 0]]), No[t[:, 0]]) < 0; t[f] = t[f][:, ::-1]
    u = (7 + np.clip(np.broadcast_to(dark, c) + rng.normal(0, .14, c), .06, .94)) / COLS; UV = np.stack(np.broadcast_arrays(u[:, None, None], np.linspace(.05, .95, m)[None, :, None] + np.zeros((1, 1, 2))), -1); bag.add(V, t, UV, No)
def thin(p, gap):
    """Keeps points at least gap apart."""
    cell, out = {}, []
    for i in rng.permutation(len(p)):
        c = tuple((p[i] // gap).astype(int)); near_ = [j for a in (-1, 0, 1) for b in (-1, 0, 1) for d in (-1, 0, 1) for j in cell.get((c[0] + a, c[1] + b, c[2] + d), ())]
        if all(((p[i] - p[j]) ** 2).sum() > gap * gap for j in near_): cell.setdefault(c, []).append(i); out.append(i)
    return p[out]
def texture():
    """Strand streaks in 8 tone columns, 2048 square; darker roots, sun at the ends, and its relief."""
    S = 2048; y, x = np.mgrid[0:S, 0:S].astype('f4'); u = x / S * COLS; c = np.floor(u).astype(int); f = u - c; v = y / S; q = lambda fx, fy, sd, o: noise(np.column_stack((x.ravel() * fx + 7 * np.sin(v.ravel() * 5 + c.ravel()), y.ravel() * fy, c.ravel() * 9.)), 1, sd, o).reshape(S, S)
    big, st, fi = q(.035, .0022, 1, 2), q(.16, .0040, 2, 2), q(.50, .010, 3, 2); tone = np.array((1.12, 1.0, .90, .82, .72, .70, .92, .9, 1))[np.minimum(c, 8)]; h = .45 * big + .7 * st + .7 * fi
    k = np.clip(.45 + .50 * h + .20 * (v - .3), 0, 1)[..., None]; col = np.array((52, 25, 15)) / 255. * (1 - k) + np.array((142, 72, 41)) / 255. * k; col = col * tone[..., None]; col *= np.array((.66, .60, .56)) + np.array((.34, .40, .44)) * step(v, 0, .16)[..., None]
    edge = np.minimum(f, 1 - f) * 2; col *= np.where((c < 7), .55 + .45 * step(edge, .02, .38), 1)[..., None]; one = c == 7; tn = (.55 + .9 * f)[..., None]; col = np.where(one[..., None], (np.array((66, 31, 18)) / 255. * (1 - f)[..., None] + np.array((138, 72, 42)) / 255. * f[..., None]) * (.75 + .25 * step(v, 0, .2))[..., None], col)
    gold = c >= 8; col = np.where(gold[..., None], np.array((196, 142, 58)) / 255. * (.62 + .30 * np.abs(np.sin(v * 60)) + .10 * st)[..., None], col)
    png(OUT + 'EydisHair.png', col); hh = np.where(one | gold, 0, h) * 2.8; sx, sy = -(np.roll(hh, -1, 1) - np.roll(hh, 1, 1)) * .5, -(np.roll(hh, -1, 0) - np.roll(hh, 1, 0)) * .5; n = np.stack((np.clip(sx, -1.1, 1.1), sy, np.ones_like(sx)), -1); n /= np.linalg.norm(n, axis=2, keepdims=True); png(OUT + 'EydisHair_normal.png', n * .5 + .5, False)
def build():
    G = np.load(OUT + 'high.npz')['v'][::2].astype('f8'); G = G[(G[:, 1] > -75) & (F(G) < .4)]; hl = hairline(G); big, fine = Bag(), Bag(); shrink = lambda t, a: np.minimum(t / a, 1)
    KNOT = lift(BUN[None], np.array([14.]))[0]; ends = lambda H0, t: H0 * (1 - t ** 5) + 14 * t ** 5
    # filler: the scalp itself, raised, so nothing shows between the locks
    L = np.load(OUT + 'low.npz'); tr = L['t'][(L['kind'][L['t']] == 1).all(1)]; c = L['v'].astype('f8'); tr = tr[(hairline(c)[tr] > .5).any(1)]; ids, tr = np.unique(tr, return_inverse=True); tr = tr.reshape(-1, 3); c = c[ids]; q = c - BUN; dist = np.linalg.norm(q, axis=1)
    az = np.arctan2(q[:, 0], q[:, 1]) / np.pi * 7; big.add(lift(c, vol(c) - 1.3 + 1.1 * step(hairline(c), 3, 9)), tr, np.column_stack(((5.08 + .84 * np.abs((az % 2) - 1)) / COLS, np.clip(1 - dist / 215, .04, .96))), grad(c))
    # scalp braids: two a side, sunk between the locks, from behind the hairline into the plait
    braids = []
    for s in (-1, 1):
        for root, r0 in (((s * 21, 66, 97), 5.9), ((s * 50, 45, 78), 6.7)):
            R = np.array([root], float); n = 26; t = np.linspace(0, 1, n); P = comb(R, n)[0]; P[:, 1] += np.sin(t * np.pi) * (3 if abs(root[0]) > 30 else 0); P[:, 0] += s * np.sin(t * np.pi) * (13 if abs(root[0]) < 30 else 0); r = r0 * (.14 + .86 * step(t, 0, .28)) * (1 - .22 * t)
            P = lift(P[None], ends(vol(P) + 1.6 - 3.6 * (1 - step(t, .02, .25)), t)[None])[0]; braid(big, P, r); braids.append(P[2:-2])
            for _ in range(22):                                                                # hairs that worked loose from it
                a = rng.integers(1, n - 7); q = P[a:a + 6] + rng.normal(0, 1, 3) * (r0 * .3); hair(fine, (q + np.linspace(0, 1, 6)[:, None] ** 2 * rng.normal(0, 2.4, 3) + grad(q) * (r0 * .42 + np.linspace(0, 1, 6)[:, None] * rng.uniform(0, 1.4)))[None], [rng.uniform(.17, .24)], .6)
    along = np.concatenate(braids); trough = lambda P: 3.8 * np.exp(-((np.sqrt(((P[..., None, :] - along) ** 2).sum(-1)).min(-1) - 5) / 6).clip(0) ** 2)
    # locks. layer 1: from the hairline; 2: from the scalp behind it, broader and higher; 3: finer round the ear
    ax = np.abs(G[:, 0]); ear = (ax > 48) & (G[:, 1] < 26) & (G[:, 2] > -6) & (G[:, 2] < 40 + 24 * (G[:, 1] < 13)); nigh = (ax > 34) & (G[:, 1] < 46) & (G[:, 2] > -46); edge = thin(G[(hl > -.8) & (hl < 8) & ~ear], 2.5); low = thin(G[(hl > 4) & nigh & ~ear], 6.2); mid = thin(G[(hl > 7) & ~ear & ~nigh & (np.linalg.norm(G - BUN, axis=1) > 45)], 8.5); print('roots', len(edge), len(mid), len(low))
    for R, h0, wd, tones in ((edge, .5, 2.7, (0, 1, 1, 2)), (mid, 1.3, 4.6, (0, 1, 2, 3)), (low, .8, 3.8, (0, 1, 2, 3))):
        n = 8 if R is low else 10; P = comb(R, n); t = np.linspace(0, 1, n); j = np.arange(len(R)); wob = rng.normal(0, 1, (len(R), 3)); T = np.gradient(P, axis=1); side = np.cross(T / np.linalg.norm(T, axis=2, keepdims=True), P - CEN); side /= np.linalg.norm(side, axis=2, keepdims=True)
        P += side * (np.sin(t * np.pi) * 2.6 * wob[:, :1] + np.sin(t * 2 * np.pi) * 1.8 * wob[:, 1:2])[..., None]; H0 = ends((h0 + rng.uniform(0, 2.4, len(R)))[:, None] * step(t, 0, .24) + .25 + vol(P) + .9 * np.sin(t * 9 + wob[:, 2:] * 3) * step(t, .1, .4), t) - trough(lift(P, vol(P), 2)) * step(t, .05, .2) * (1 - t ** 6); P = lift(P, H0 - .35 * (t == 0) - (2.6 * (1 - step(t, 0, .16)) if R is mid else 0))
        for i in j: sz = rng.uniform(.7, 1.25); lock(big, P[i], wd * sz * (.22 + .78 * step(t, 0, .15)) * (1 - .5 * t ** 3), 1.6 * sz * (.12 + .88 * step(t, 0, .24)) * np.ones(n), rng.choice(tones), v0=.02 if R is edge else .20)
        k = np.repeat(j, 2); Q = P[k] + side[k] * rng.normal(0, 3.4, (len(k), 1, 1)); rise = np.abs(rng.normal(0, .45, len(k)))[:, None] * np.sin(t * np.pi) * rng.uniform(.4, 1.9, (len(k), 1))
        Q = lift(Q, H0[k] + 1.25 * shrink(t, .15) + rise, 3) + rng.normal(0, .16, Q.shape); keep = (np.linalg.norm(Q - P[k], axis=2)[:, 1:-1].max(1) < 9) & ((F(Q.reshape(-1, 3)).reshape(Q.shape[:2]) - H0[k]).max(1) < 3.5); Q, k = Q[keep], k[keep]; hair(fine, Q[:, np.r_[0:n:2, n - 1]], rng.uniform(.18, .28, len(k)), rng.uniform(.25, .85, len(k)))
    # the long plait: low at the nape, down the neck, over the collar and down the spine, gold at both ends
    P = drape(np.array((KNOT + (0, 8, 6), KNOT + (0, -8, 0), (0, -68, -58), (0, -83, -68), (2, -74, -100), (6, -78, -170), (9, -112, -226), (11, -170, -240), (12, -240, -262), (11, -318, -240))), 90); T = np.gradient(P, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True); up = np.column_stack((0 * P[:, 0], -T[:, 2], T[:, 1])); q = np.linspace(0, 1, 90)
    r = np.interp(q, (0, .07, .16, .45, .9, 1), (7.5, 7.0, 11.2, 11.6, 8.2, 6.2)); braid(big, P, r, up=up, pitch=4.6, sides=8)
    a, b = np.meshgrid(np.linspace(0, np.pi, 9), np.linspace(0, 2 * np.pi, 19), indexing='ij'); D = np.stack((np.sin(a) * np.cos(b), np.sin(a) * np.sin(b), -np.cos(a)), -1); big.grid(KNOT + (0, 1, 3) + D * (15, 13, 11), np.stack((4.06 / COLS + .88 / COLS * np.abs((b / np.pi * 2) % 2 - 1), a / np.pi * .6 + .3), -1), D)
    def band(i, wide):
        B = np.array((1., 0, 0)); o, g = np.meshgrid(np.linspace(0, 2 * np.pi, 25), np.linspace(0, 2 * np.pi, 7), indexing='ij'); R = r[i]
        for f in np.linspace(-1, 1, 4) * wide:
            m = np.cos(o)[..., None] * B * (1.72 * R) + np.sin(o)[..., None] * up[i] * (1.12 * R); m1 = np.cos(o)[..., None] * B / 1.72 + np.sin(o)[..., None] * up[i] / 1.12; m1 /= np.linalg.norm(m1, axis=2, keepdims=True); d = m1 * np.cos(g)[..., None] + T[i] * np.sin(g)[..., None]; big.grid(P[i] + T[i] * f + m + d * 1.35, np.stack((8.1 / COLS + .8 / COLS * o / 6.3, .1 + g * .05), -1), d)
    band(6, 3.6); band(88, 3.0)
    for i in range(16):                                                                         # the tuft below it
        o = rng.normal(0, 1, 2); s7 = np.linspace(0, 1, 7); Q = P[-1] + np.outer(s7 * rng.uniform(26, 44), T[-1]) + np.outer(3 + 4 * s7 - 5 * s7 ** 2, (o[0], 0, o[1])) + np.outer(s7 ** 2, (0, 0, -5 * i / 16)); lock(big, Q, 3.6 * (1 - .85 * s7 ** 2), 1.6 * (1 - .8 * s7), rng.integers(0, 4), up=np.array((o[0], 0, o[1] - 1.2)))
    i = rng.integers(2, 78, 110)[:, None] + np.arange(0, 12, 2); i = np.minimum(i, 89); k = len(i); o = rng.uniform(0, np.pi * 2, (k, 1)); t = np.linspace(0, 1, 6)[None]; o = o + t * rng.normal(0, .5, (k, 1)); w = 1 + .18 * t * rng.uniform(0, .7, (k, 1)); Q = P[i] + np.array((1., 0, 0)) * (np.cos(o) * 1.70 * r[i] * w)[..., None] + up[i] * (np.sin(o) * 1.10 * r[i] * w)[..., None]; hair(fine, Q + rng.normal(0, 2.2, (k, 1, 3)) * t[..., None] ** 2, rng.uniform(.17, .24, k), .6, up=up[i] + np.array((1., 0, 0)) * np.cos(o)[..., None])
    # baby hairs along the hairline
    R = thin(G[(hl > -6.5) & (hl < 5) & (rng.random(len(G)) < .012 + .3 * np.clip((hl + 6.5) / 6, 0, 1) ** 2)], 1.9); D = comb(R, 14)[:, 2] - R; D /= np.linalg.norm(D, axis=1, keepdims=True); k = len(R); ln = (rng.uniform(8, 34, k) * np.where(rng.random(k) < .35, .5, 1))[:, None]; t = np.linspace(0, 1, 4); w = rng.normal(0, .20, (k, 3)); Q = R[:, None] + D[:, None] * (ln * t)[..., None] + w[:, None] * (ln * t ** 1.7)[..., None]
    hair(fine, lift(Q, .02 + 3.2 * t[None] * rng.uniform(.3, 1.2, (k, 1)), 3), rng.uniform(.12, .18, k), .5); print('baby', k)
    # nape wisps, and a few strands loose at each temple
    R = thin(G[(np.abs(hl) < 2.5) & (G[:, 2] < 10) & (G[:, 1] < -30)], 3.4); k = len(R); ln = rng.uniform(7, 16, k)[:, None]; Q = R[:, None] + np.array((0, -1, -.15)) * (ln * t)[..., None] + rng.normal(0, .22, (k, 1, 3)) * (ln * t ** 1.6)[..., None]; hair(fine, lift(Q, .1 + 2.2 * t[None], 3), rng.uniform(.14, .20, k), .4)
    for s in (-1, 1):                                                                           # two soft locks before each ear, thick enough to hold together at game size
        for pts, w in ((((50, 54, 62), (57, 38, 58), (62, 18, 50), (65, -4, 45.5), (65.5, -20, 44.5), (64, -34, 46), (62, -46, 49)), 3.7), (((55, 42, 52), (61, 24, 48), (65, 2, 42.5), (66, -15, 41), (65, -31, 45)), 2.7)):
            t9 = np.linspace(0, 1, 13); c = spline(np.array(pts) + rng.normal(0, 1, 3) * (0, 1.5, 1.2), 13)
            for off, wide, tone, end in ((0, 1, 0, 1), (2.2, .60, 0, .86), (-2.0, .66, 1, .93), (3.4, .36, 1, .70), (-3.3, .34, 0, .76)):
                q = c.copy(); q[:, 2] += off * (.75 + .55 * np.sin(t9 * 3.4 + off)) + 1.3 * np.sin(t9 * 5.5 + s); q = np.column_stack([np.interp(t9 * end, t9, q[:, k]) for k in range(3)])
                q = lift(q, np.maximum(vol(q) - 1.6, 0) * (1 - step(t9, .12, .45)) + .5 + .35 * wide, 5); lock(big, q * (s, 1, 1), w * wide * (.15 + .85 * step(t9, 0, .3)) * (1 - .94 * t9 ** 2), (.45 + .5 * wide) * (1 - .75 * t9), tone, v0=.15)
    # brows: up at the inner end, swept out along it, folding down from above
    for s in (-1, 1):
        k = 135; u = rng.beta(1.25, 1.25, k); v = np.clip(rng.normal(0, .46, k), -1, 1); i = u * 39; bx = np.interp(i, np.arange(40), BROW[:, 0]); by = np.interp(i, np.arange(40), BROW[:, 1]) + v * (4.1 - 2.5 * u ** 1.5) * .92; zz = np.interp(bx, (0, 20, 35, 45, 56), (128, 126, 119, 111, 97)); R = lift(np.column_stack((bx, by, zz)), 0., 8)
        an = np.interp(u, (0, .12, .35, .7, 1), (70, 50, 26, 4, -22)) - v * 24 + rng.normal(0, 9, k); d = np.column_stack((np.cos(np.radians(an)), np.sin(np.radians(an)), 0 * an)); g = grad(R); d -= (d * g).sum(1, keepdims=True) * g; ln = rng.uniform(5.0, 8.5, k) * (1 - .30 * u); t5 = np.linspace(0, 1, 5); Q = R[:, None] + d[:, None] * (ln[:, None] * t5)[..., None]; Q[..., 1] -= (ln[:, None] * t5 ** 2) * .13
        Q = lift(Q, .05 + .75 * np.sin(t5 * 2.2)[None] * rng.uniform(.5, 1.1, (k, 1)), 3) * (s, 1, 1); hair(fine, Q, rng.uniform(.16, .22, k), .30, up=np.repeat((g * (s, 1, 1))[:, None], 5, 1))
    texture(); print('locks', big.save(OUT + 'EydisHair.obj'), 'strands', fine.save(OUT + 'Strands/EydisHair.obj'))
