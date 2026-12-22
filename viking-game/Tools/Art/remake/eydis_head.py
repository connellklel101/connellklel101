"""Eydis's head as one signed distance field: skull, muscle and cartilage as soft-joined solids, in millimetres.
Frame: x = side (the field is mirrored), y = up from the pupils, z = ahead (Unity's). Pupils sit at (31, 0) as before.
blender -b --factory-startup -P eydis_head.py -- <voxel mm>   writes head.npz (dense sculpt: v, quads)"""
import numpy as np, sys, os
from concurrent.futures import ThreadPoolExecutor
EYE = np.array((31., 0., 103.4)); BALL = 13.0; Y0 = 1702.
A = lambda *k: np.array(k, 'f4')

def smin(a, b, k):
    h = np.maximum(k - np.abs(a - b), 0) / k; return np.minimum(a, b) - h * h * k * .25
smax = lambda a, b, k: -smin(-a, -b, k)
def ell(p, c, r, turn=None):
    q = p - A(*c)
    if turn is not None: q = q @ turn
    r = A(*r); k0 = np.linalg.norm(q / r, axis=1); return k0 * (k0 - 1) / np.maximum(np.linalg.norm(q / (r * r), axis=1), 1e-6)
def cap(p, a, b, ra, rb, flat=None):
    """Round cone from a to b."""
    a, b = A(*a), A(*b); d = b - a; q = p - a; t = np.clip(q @ d / (d @ d), 0, 1)
    return np.linalg.norm(q - t[:, None] * d, axis=1) - (ra + (rb - ra) * t)
def tube(p, pts, rad):
    """Polyline sweep with a radius at each point."""
    best = np.full(len(p), 1e6, 'f4')
    for a, b, ra, rb in zip(pts[:-1], pts[1:], rad[:-1], rad[1:]): best = np.minimum(best, cap(p, a, b, ra, rb))
    return best
def spline(pts, n):
    """Catmull-Rom through pts (any dimension), n samples."""
    P = np.array(pts, float); P = np.vstack((2 * P[0] - P[1], P, 2 * P[-1] - P[-2])); m = len(P) - 3
    t = np.linspace(0, m - 1e-6, n); i = t.astype(int); f = (t - i)[:, None]; a, b, c, d = P[i], P[i + 1], P[i + 2], P[i + 3]
    return .5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f ** 3)
def turn(ax, deg):
    c, s = np.cos(np.radians(deg)), np.sin(np.radians(deg)); m = np.eye(3); i, j = [(1, 2), (2, 0), (0, 1)][ax]
    m[i, i] = m[j, j] = c; m[i, j] = -s; m[j, i] = s; return m.astype('f4')
bell = lambda x, w: np.exp(-(x / w) ** 2)

# ---- curves shared with the lids, lashes, paint and keys ----
MED, LAT = -15.4, 14.4                                    # corners of the eye, from the pupil's middle
def lids(ex):
    """Height of the upper and lower lid edge at ex (mm outward from the pupil)."""
    u = np.clip((ex - MED) / (LAT - MED), 0, 1); base = -2.4 + 3.2 * u
    pk = lambda p, q: (u ** p * (1 - u) ** q) / ((p / (p + q)) ** p * (q / (p + q)) ** q)
    return base + 5.0 * pk(.80, .92), base - 4.9 * pk(1.05, .74), u
def lipline(x):
    """Where the lips meet: (y, z of the lip front)."""
    a = np.abs(x); return -63.2 + .6 * bell(a - 7, 5) - .7 * bell(a, 4) + .0003 * a * a, 128.5 - .0165 * a * a - .00001 * a ** 4
MOUTH = 22.8                                              # half width

WIDE = np.array((.83, 1, 1), 'f4')                         # the ball is wider than tall: white reaches both corners
def field(p, ears=True):
    p = p.copy(); p[:, 0] = np.sqrt(p[:, 0] ** 2 + 2.) - .4                # rounds the seam between the halves
    x, y, z = p.T
    # --- big masses ---
    d = ell(p, (0, 40, 36), (70, 73, 93))                                 # cranium
    d = smin(d, ell(p, (0, 34, 72), (56, 50, 58.5)), 22)                  # forehead, squarer than the cranium
    d = smin(d, ell(p, (0, -12, 12), (59, 38, 62)), 28)                   # base of the skull and mastoid
    d = smin(d, ell(p, (0, -26, 60), (50, 59, 58)), 24)                   # middle of the face
    d = smin(d, ell(p, (0, -57, 82), (31, 33, 44)), 16)                   # tooth barrel
    d = smin(d, ell(p, (0, -49, 107), (22, 14, 21.5)), 12)                  # upper jaw under the nose
    d = smin(d, tube(p, spline([(53, -12, 36), (47.5, -44, 38), (42, -63, 46), (32.5, -77, 68), (21.5, -87.5, 89), (9, -93.5, 103)], 16), np.interp(np.arange(16), (0, 6, 15), (6.5, 8, 8.8))), 23)   # jaw: one sweep from the ear to the chin
    d = smin(d, ell(p, (32, -40, 77), (18, 26, 29)), 20)                  # cheek muscle
    d = smin(d, tube(p, spline([(27, -24, 106), (42, -18, 97), (54, -12, 76), (57, -8, 52)], 9), np.linspace(9.5, 4.5, 9)), 27)   # cheekbone
    d = smin(d, ell(p, (27, -36, 100), (13, 16, 14)), 14)                 # soft front of the cheek
    d = smin(d, ell(p, (0, -91.5, 109.5), (12.5, 10.8, 13.6)), 20)                  # chin
    # --- neck ---
    d = smin(d, cap(p, (0, -50, 8), (0, -128, 2), 42, 46), 24)
    d = smin(d, cap(p, (0, -128, 2), (0, -205, -4), 46, 40), 10)
    d = smin(d, cap(p, (50, -30, 16), (10, -185, 38), 7.5, 5), 16)      # the long neck muscle
    d = smin(d, cap(p, (0, -112, 46), (0, -190, 38), 5, 4), 22)
    # --- brow and socket ---
    brow = spline([(5, 15, 122), (18, 17.5, 121), (33, 19.5, 114.5), (46, 15, 102), (53, 4, 89)], 9)
    d = smin(d, tube(p, brow, np.array([4.4, 5.0, 5.4, 5.6, 5.6, 5.5, 5.3, 5.0, 4.6])), 10)
    d = smax(d, -ell(p, (28, -1, 121), (17, 11.5, 15), turn(1, -14)), 11)  # socket
    d = smax(d, -ell(p, (15.5, 1, 122.5), (5, 7, 8)), 8)                   # deep corner beside the bridge
    # --- nose ---
    n = tube(p, spline([(0, 14, 117.5), (0, 5, 118.5), (0, -9, 128), (0, -23, 134.5)], 9), np.linspace(8.2, 7.2, 9))
    n = smin(n, tube(p, [(4.5, 0, 113), (8, -20, 118)], [6, 8]), 9)        # its side walls
    d = smin(d, n, 9)
    tip = smin(ell(p, (0, -29.5, 136.5), (8, 7.4, 9.2)), ell(p, (3.6, -30, 139), (4.8, 5.4, 6)), 4)
    d = smin(d, tip, 7)
    d = smin(d, tube(p, spline([(5, -30.5, 138), (9.0, -31.5, 133), (11.6, -34.5, 125.5), (11.2, -38.5, 119.5)], 9), np.linspace(4.6, 3.8, 9)), 3.6)   # wing, one piece with the tip
    d = smin(d, cap(p, (0, -41.5, 124), (0, -37, 137), 3.2, 3.5), 3.5)           # columella
    d = smax(d, -tube(p, spline([(13.4, -25, 129.5), (16, -28.5, 126), (17.2, -34, 122), (17.4, -38.5, 121)], 9), np.linspace(-.6, -3.2, 9)), 8)   # crease behind the wing
    d = smax(d, -tube(p, [(5.4, -43.6, 131.5), (6.7, -39.5, 127.8), (6.6, -31, 123)], [2.2, 2.4, 2.0]), 2.4)            # nostril, from below
    # --- mouth: lips are rolls swept along the bite line ---
    a = np.minimum(np.abs(x), MOUTH); ly, lz = lipline(a); s = a / MOUTH; fade = np.sqrt(np.maximum(1 - s ** 2, 0))
    over = np.maximum(np.abs(x) - MOUTH, 0)
    bow = .9 * bell(a - 5.2, 4) - .8 * bell(a, 2.8)
    ru, rl = 4.3 * fade ** 1.15 + .3, 5.7 * fade ** 1.15 + .3
    up = np.sqrt((y - ly - ru * .92 - .5 * bow) ** 2 + ((z - (lz - ru * .78)) * .86) ** 2 + over ** 2) - ru * (1 + .12 * bow)
    lo = np.sqrt((y - ly + rl * .93) ** 2 + ((z - (lz - .9 - rl * .85)) * .88) ** 2 + over ** 2) - rl * (1 + .10 * bell(a - 6, 5))
    d = smin(d, smin(up, lo, .8), 3.4)
    d = smax(d, -np.sqrt((np.abs(x) - 24.2) ** 2 + (y + 63.4) ** 2 * .5 + (z - 119.5) ** 2) + .8, 7)          # tucked corner
    d = smax(d, -cap(p, (0, -44, 134.6), (0, -56.5, 137.6), 1.9, 2.2), 5.5)                                      # philtrum
    d = smax(d, -tube(p, [(0, -78.5, 131.6), (12, -77, 128), (19, -74, 122)], [4.2, 3.6, 2]), 8)               # under the lower lip
    slit = np.maximum(np.maximum(np.abs(y - ly) - .06 - .34 * np.clip((21.8 - a) / 9, 0, 1) ** .7 - .10 * np.maximum(lz - z, 0), a - 21.4 + over * 2), 100 - z)
    d = smax(d, -slit, .7)
    d = smax(d, -ell(p, (0, -62, 104), (22, 11, 17)), 1.5)                                                      # inside the mouth
    # --- lids over the ball ---
    e = p - A(*EYE); r = np.linalg.norm(e * WIDE, axis=1); hi, low, u = lids(e[:, 0])
    lid = np.maximum(r - 15.0 - .5 * bell(e[:, 1] - hi - 1, 2.2), -(z - EYE[2]) + 1)
    d = smin(d, lid, 4.6)
    d = smin(d, tube(p, spline([(17.5, 11.5, 113), (27, 14.6, 115.6), (38, 14, 112), (48, 6, 99)], 8), np.array([3, 4, 4.6, 5, 5, 4.6, 4, 3])), 4)   # fold over the lid
    crease = hi + 4.3 * np.clip(u * 3.4, .25, 1) * np.clip((1.12 - u) * 3, .3, 1)
    groove = np.sqrt((e[:, 1] - crease) ** 2 + ((r - 15.6) * .8) ** 2) - .55 + np.interp(u, (.45, .80, .985), (0, .7, 3.4))
    groove = np.where((z > EYE[2]) & (u > .02) & (u < .99), groove, 9)
    d = smax(d, -groove, 2.6)
    hole = np.maximum(np.maximum(e[:, 1] - hi, low - e[:, 1]) * .93, np.maximum(MED - e[:, 0], e[:, 0] - LAT))
    d = smax(d, -np.maximum(hole, EYE[2] + 2 - z), .9)
    d = np.where(z > EYE[2] - 3, smax(d, BALL + .28 - r, .3), d)
    d = smin(d, ell(p, (EYE[0] - 14.4, -2.7, EYE[2] + 5.6), (2.6, 1.9, 4.6)), 1.2)       # the pink corner
    # --- ear ---
    near = np.abs(p - EAR).max(1) < 46
    if ears and near.any(): d[near] = ear(p[near], d[near])
    return d

EAR = A(61.5, -9.5, 22); ES = .87                           # the hole, and the scale of the whole ear: brow line to nose base
def earframe(p):
    """Head point -> ear plane: a = back, b = up, c = out of the plane. Leans back, lies close to the skull."""
    q = (p - EAR) / ES; th, ph = np.radians(13), np.radians(8); a, b, c = q @ A(np.sin(th), 0, -np.cos(th)), q[:, 1], q @ A(np.cos(th), 0, np.sin(th))
    return np.column_stack((a * np.cos(ph) - b * np.sin(ph), a * np.sin(ph) + b * np.cos(ph), c)).astype('f4')
def ear(p, d):
    e = earframe(p); d = d / ES
    shell = ell(e, (11, 4, 1.0), (16.5, 27, 3.0))
    shell = smin(shell, ell(e, (4.5, -23.5, .8), (7, 9.5, 3.0)), 5)                                                              # lobe
    rim = tube(e, spline([(5, 2, 1.0), (0.5, 5, 3.2), (.8, 14, 4.6), (4, 24.5, 5.4), (12, 31, 5.6), (21.5, 28, 5.4), (26.5, 16.5, 5.2), (25.5, 3, 4.6), (20, -10, 3.6), (12, -20, 2.4)], 26), np.interp(np.arange(26), (0, 4, 16, 25), (1.5, 2.0, 2.05, 1.5)))
    shell = smin(shell, rim, 1.6)                                                                                                # helix, rooted in the bowl
    shell = smax(shell, -tube(e, spline([(5.5, 20, 5.4), (11.5, 26, 5.4), (19, 24.3, 5.4), (22.3, 15, 5.2), (21.4, 3, 4.8), (17, -8, 4.4)], 14), np.linspace(1.9, 1.7, 14)), 1.3)      # scapha
    shell = smin(shell, tube(e, spline([(12.8, 22, 3.6), (14.6, 13, 4.8), (17, 4, 5.2), (14.6, -6, 5.0), (9, -13, 4.6), (3.5, -13.4, 4.4)], 16), np.interp(np.arange(16), (0, 5, 15), (1.5, 2.1, 2.2))), 1.8)      # antihelix down to the antitragus
    shell = smin(shell, tube(e, spline([(14.6, 13.5, 4.6), (10, 17, 3.8), (5, 18.5, 3.2)], 6), np.linspace(1.9, 1.3, 6)), 1.8)      # its second leg
    shell = smax(shell, -ell(e, (7, -2.5, 5.4), (7.6, 9, 7.6)), 1.6)                                                              # concha
    d = smin(d, shell, 3)
    d = smin(d, ell(e, (-2.4, -3.5, 4.2), (2.8, 5.2, 3.2)), 2.6)                                                                   # tragus
    return smax(d, -ell(e, (3.4, -3.5, -1), (3.0, 3.8, 8)), 1.6) * ES

def warp(v):
    """Small honest asymmetry (mm in, mm out), applied to everything on the head."""
    v = np.array(v, 'f8'); x, y, z = v.T.copy(); g = lambda cx, cy, wx, wy: np.exp(-((x - cx) / wx) ** 2 - ((y - cy) / wy) ** 2)
    f = np.clip((z - 60) / 40, 0, 1)
    v[:, 0] += f * (.9 * g(0, -26, 16, 20) - .8 * g(4, -95, 34, 16) + .5 * g(0, -62, 30, 9))        # nose, chin, mouth lean
    v[:, 1] += f * (1.1 * g(34, 17, 22, 8) - .5 * g(-34, 15, 22, 7) + .9 * g(-24, -63, 9, 9) - .3 * g(24, -64, 9, 9))   # one brow and one corner of the mouth higher
    v[:, 2] += f * (.8 * g(-46, -24, 18, 16) - .4 * g(12, -14, 9, 12)); return v

def sample(f, vox, lo, hi, half=True):
    """f on a grid, evaluated only near its surface; half = mirrored about x = 0. Returns array and its origin."""
    n = [int(np.ceil((b - a) / vox / 8)) * 8 for a, b in zip(lo, hi)]; lo = np.array(lo, 'f4')
    g = np.stack(np.meshgrid(*[np.arange(k // 8) for k in n], indexing='ij'), -1).reshape(-1, 3)
    run = lambda P: np.concatenate(list(pool.map(f, np.array_split(P.astype('f4'), max(1, len(P) // 200000)))))
    with ThreadPoolExecutor(12) as pool:
        mid = run(lo + (g + .5) * 8 * vox); keep = np.abs(mid) < 8 * vox * .87 + 3
        o = np.stack(np.meshgrid(*[np.arange(8)] * 3, indexing='ij'), -1).reshape(-1, 3)
        full = np.repeat(np.repeat(np.repeat(np.clip(mid, -4, 4).reshape([k // 8 for k in n]), 8, 0), 8, 1), 8, 2)
        P = (g[keep][:, None] * 8 + o[None]).reshape(-1, 3); val = run(lo + P * vox); full[P[:, 0], P[:, 1], P[:, 2]] = np.clip(val, -4, 4)
    if half: full = np.concatenate((full[:0:-1], full), 0); lo = np.array((-(n[0] - 1) * vox, lo[1], lo[2]), 'f4')
    return full, lo

def solid(f, vox, lo=(0, -200, -72), hi=(98, 120, 154), half=True):
    """-> vertices (mm), quads wound outward in Unity's left-handed frame."""
    import openvdb
    a, o = sample(f, vox, lo, hi, half); g = openvdb.FloatGrid(4.0); g.copyFromArray(np.ascontiguousarray(a, 'f4'))
    v, t, q = g.convertToPolygons(isovalue=0, adaptivity=0); return v * vox + o, q
surface = lambda vox: solid(field, vox)

if __name__ == '__main__':
    import time, bpy; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); t0 = time.time()
    vox = float(sys.argv[sys.argv.index('--') + 1])
    v, q = surface(vox); print('surface', len(v), len(q), v.min(0), v.max(0), round(time.time() - t0, 1), 's')
    import studio; studio.setup(); from eydis_io import *
    v = warp(v)
    p = np.column_stack((-v[:, 0], -v[:, 2], v[:, 1] + Y0)) / 1000
    h = mesh('head', p, q)
    a = p[q[0]]; n = np.cross(a[1] - a[0], a[2] - a[0])
    if np.median(np.einsum('ij,ij->i', np.array([f.normal for f in h.data.polygons]), np.array([f.center for f in h.data.polygons]) - p.mean(0))) < 0: h.data.flip_normals()
    for s in (-1, 1):
        bpy.ops.mesh.primitive_uv_sphere_add(radius=BALL / 1000, segments=64, ring_count=24, location=(s * EYE[0] / 1000, -EYE[2] / 1000, (EYE[1] + Y0) / 1000)); bpy.context.object.scale[0] = 1 / WIDE[0]; bpy.ops.object.shade_smooth()
    if '--body' in sys.argv:
        d = np.load(OUT + 'game.npz'); k = np.load(OUT + 'space.npz')['drop']
        b = mesh('body', blend(d['v']), d['tri'][~k], d['uv'], blend(d['n'])); wear(b, lit('b', ART + 'Cast/Eydis.png', gloss=.3))
        wear(h, CLAY()); shoot(OUT + 'fit', ('front', 'three', 'side', 'back', 'face', 'other'), 24, (700, 700)); sys.exit()
    shoot(OUT + 'clay', ('front', 'three', 'side', 'eyes', 'mouth', 'back'), 24, (700, 700), clay=True); print(round(time.time() - t0, 1), 's')
