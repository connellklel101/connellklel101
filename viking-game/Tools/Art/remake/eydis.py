"""Eydis, remade. Stages, each saved so the next can run alone:
blender -b --factory-startup -P eydis.py -- mesh|skin|cloth|hair|pack|after
Head frame: millimetres, x side, y up from the pupils, z ahead (Unity's axes, left-handed), before eydis_head.warp."""
import bpy, sys, os, time
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from eydis_io import *
import eydis_head as H
from eydis_head import EYE, BALL, WIDE, Y0, MOUTH, lids, lipline, ell, cap, tube, spline, smin, smax, bell
from mathutils.kdtree import KDTree
SPAN = .625                                              # the body's old 0..1 UVs fill this much of the new atlas (_BaseMap_ST)
step = lambda x, a, b: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
world = lambda p: H.warp(p) * 1e-3 + (0, Y0 * 1e-3, 0)     # head frame -> Unity metres
T0 = time.time(); say = lambda *k: print(*k, round(time.time() - T0, 1), 's', flush=True)

def tris(o):
    m = o.data; m.calc_loop_triangles(); t = np.empty(len(m.loop_triangles) * 3, 'i4'); m.loop_triangles.foreach_get('vertices', t); return t.reshape(-1, 3)
def verts(o): v = np.empty(len(o.data.vertices) * 3, 'f4'); o.data.vertices.foreach_get('co', v); return v.reshape(-1, 3)
def only(o):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; return o
def raw(name, v, f):
    m = bpy.data.meshes.new(name); m.from_pydata(np.asarray(v, float).tolist(), [], np.asarray(f).tolist()); o = bpy.data.objects.new(name, m); bpy.context.scene.collection.objects.link(o); return only(o)
def reduce(v, q, count, weight=None):
    """Quadric collapse to count triangles; weight 1 keeps detail, 0 lets go."""
    o = raw('r', v, q); d = o.modifiers.new('d', 'DECIMATE'); d.ratio = count / (2 * len(q)); d.use_collapse_triangulate = True
    if weight is not None:
        g = o.vertex_groups.new(name='w'); lv = np.round((1 - .93 * weight) * 20).astype(int)
        for k in range(21): g.add(np.flatnonzero(lv == k).tolist(), k / 20, 'REPLACE')
        d.vertex_group = 'w'; d.vertex_group_factor = 6
    bpy.ops.object.modifier_apply(modifier='d'); v2, t = verts(o), tris(o); bpy.data.objects.remove(o); return v2, t
def unfold(v, t):
    """Flips the long edge of needle triangles: one lying over its neighbour opens like a splinter when the face moves."""
    t = np.array(t); N = lambda i: np.cross(v[i[1]] - v[i[0]], v[i[2]] - v[i[0]]); far = lambda i: max(np.linalg.norm(v[i[a]] - v[i[a - 1]]) for a in range(3)); q = lambda i: np.linalg.norm(N(i)) / far(i) ** 2
    done = 0
    for _ in range(4):
        E = {(t[i, a], t[i, (a + 1) % 3]): i for i in range(len(t)) for a in range(3)}; f = v[t]; h = np.linalg.norm(np.cross(f[:, 1] - f[:, 0], f[:, 2] - f[:, 0]), axis=1) / np.maximum((np.linalg.norm(f - np.roll(f, -1, 1), axis=2).max(1)) ** 2, 1e-12); used = set()
        for i in np.flatnonzero(h < .14):
            a = int(np.argmax([np.linalg.norm(v[t[i, k]] - v[t[i, (k + 1) % 3]]) for k in range(3)])); p, r, c = t[i, a], t[i, (a + 1) % 3], t[i, (a + 2) % 3]; j = E.get((r, p))
            if j is None or i in used or j in used: continue
            d = next(x for x in t[j] if x not in (p, r)); new = (c, p, d), (c, d, r)
            if (c, d) in E or (d, c) in E or min(map(q, new)) <= h[i] or min(N(k) @ N(t[j]) for k in new) <= 0: continue
            t[i], t[j] = new; used |= {i, j}; done += 1
    say('needles turned', done); return t
def smooth_normals(v, t):
    f = np.cross(v[t[:, 1]] - v[t[:, 0]], v[t[:, 2]] - v[t[:, 0]]); n = np.zeros_like(v, 'f8')
    for k in range(3): np.add.at(n, t[:, k], f)
    return n / np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-12)
def near(src, val, at, k=1, soft=None):
    """Values of the k nearest points of src, distance weighted."""
    kd = KDTree(len(src)); [kd.insert(p, i) for i, p in enumerate(src.tolist())]; kd.balance(); out = np.empty((len(at),) + val.shape[1:], 'f8')
    for i, p in enumerate(np.asarray(at, float).tolist()):
        r = kd.find_n(p, k); j = [a[1] for a in r]; w = np.exp(-(np.array([a[2] for a in r]) / soft) ** 2) + 1e-6 if soft else np.ones(k); out[i] = (val[j] * (w / w.sum())[:, None]).sum(0)
    return out

# ------------------------------------------------------------------ blend shapes, as motion of points in the head frame
def lid_close(p):
    d = np.zeros_like(p, 'f8')
    for s in (-1, 1):
        e = p * (s, 1, 1) - EYE; on = (np.abs(e[:, 0]) < 19) & (np.abs(e[:, 1]) < 24) & (e[:, 2] > 1) & (np.linalg.norm(e * WIDE, axis=1) < 27)
        q = e[on]; hi, lo, u = lids(q[:, 0]); R = np.sqrt(np.maximum(15.0 ** 2 - (q[:, 0] * WIDE[0]) ** 2, 20))
        ph, pl = np.arcsin(np.clip(hi / R, -1, 1)), np.arcsin(np.clip(lo / R, -1, 1)); meet = pl + .22 * (ph - pl)
        up = q[:, 1] > (hi + lo) / 2; w = np.where(up, 1 - step(q[:, 1] - hi, .6, 11.5), 1 - step(lo - q[:, 1], .6, 7))
        a = np.where(up, meet - ph, meet - pl) * w; c, sn = np.cos(a), np.sin(a); f = 1 + .02 * w * up
        m = np.zeros_like(q); m[:, 1] = (q[:, 1] * c + q[:, 2] * sn) * f - q[:, 1]; m[:, 2] = (q[:, 2] * c - q[:, 1] * sn) * f - q[:, 2]; d[on] += m
    return d
def jaw(p):
    x, y, z = p.T; a = np.abs(x); ly = lipline(np.minimum(a, MOUTH))[0]; s = .25 + np.maximum(a - 20.8, 0) * 1.0
    w = 1 - step(y, ly - s, ly + s); w *= 1 - .8 * step(a, 7, 25) * np.exp(-((y - ly) / 13) ** 2); w *= step(z, 34, 78) * (1 - step(-y, 104, 150) * (1 - step(z, 70, 100))); return w
def speech(p, w=None):
    w = jaw(p) if w is None else w; an = np.radians(6.4) * w; c, s = np.cos(an), np.sin(an); y, z = p[:, 1] + 16, p[:, 2] - 26
    d = np.zeros_like(p, 'f8'); d[:, 1] = y * c - z * s - y; d[:, 2] = z * c + y * s - z; return d
def lip_round(p):
    x, y, z = p.T; a = np.abs(x); ly = lipline(np.minimum(a, MOUTH))[0]
    g = np.exp(-((y - ly) / 11) ** 2) * (1 - step(a, 22, 42)) * step(z, 92, 112); d = np.zeros_like(p, 'f8')
    d[:, 0] = -np.sign(x) * 4 * g * np.minimum(a / 20, 1); d[:, 2] = 3 * g * (1 - .5 * np.minimum(a / 26, 1)); d[:, 1] = .5 * g * np.sign(ly - y) * (1 - step(np.abs(y - ly), 0, .5) * 0) * 0; return d

# ------------------------------------------------------------------ small parts
def eyeball(s):
    """Front of one eye: rings about the gaze; the cornea stands proud. UV is polar, mirrored for her left."""
    n, ring = 40, np.r_[0, np.linspace(5, 34, 11), 40, 48, 58, 70, 82]; v, uv, t = [], [], []
    for th in np.radians(ring):
        ph = np.arange(n) / n * 2 * np.pi; r = BALL + .85 * np.sqrt(np.maximum(1 - (np.minimum(th / np.radians(31), 1)) ** 2, 0)) ** 1.0
        v.append(np.column_stack((np.sin(th) * np.cos(ph) * r / WIDE[0] ** min(1, th / .5), np.sin(th) * np.sin(ph) * r, np.cos(th) * r + 0 * ph)))
        uv.append(np.column_stack((np.cos(ph), np.sin(ph))) * th / np.radians(82) * .5 + .5)
    for i in range(len(ring) - 1):
        for j in range(n):
            a, b, c, e = i * n + j, i * n + (j + 1) % n, (i + 1) * n + j, (i + 1) * n + (j + 1) % n; t += [(a, c, b), (b, c, e)]
    v = np.concatenate(v) * (s, 1, 1) + EYE * (s, 1, 1); t = np.array(t); t = t[~((t[:, 0] < n) & (t[:, 2] < n))]      # the first ring collapses to the pole
    return v, orient(v, t, EYE * (s, 1, 1)), np.concatenate(uv)
def orient(v, t, c):
    """Wind outward from c, for Unity (clockwise seen from outside = cross product outward in left-handed axes)."""
    n = np.cross(v[t[:, 1]] - v[t[:, 0]], v[t[:, 2]] - v[t[:, 0]]); f = np.einsum('ij,ij->i', n, v[t].mean(1) - c) < 0; t = t.copy(); t[f] = t[f][:, ::-1]; return t
def lashes(rng):
    V, T, L = [], [], []
    for s in (-1, 1):
        for top, count in ((True, 74), (False, 40)):
            for k in range(count):
                u = (k + rng.uniform(.1, .9)) / count; u = .10 + (.79 if top else .84) * u; ex = H.MED + u * (H.LAT - H.MED); hi, lo, _ = lids(np.array([ex]))
                ey = hi[0] - .1 if top else lo[0] + .1; ez = np.sqrt(max(14.75 ** 2 - (ex * WIDE[0]) ** 2 - ey ** 2, 9)); out = (u - .42) * 1.15 + rng.normal(0, .10)
                ln = (3.6 + 4.2 * u ** 1.2) * rng.uniform(.72, 1.05) if top else (2.0 + 1.9 * u) * rng.uniform(.6, 1.05); clump = .10 * np.sin(k * 1.9)
                d0 = np.array((out + clump, -.10 if top else -.42, 1.)); d1 = np.array((out * 1.25 + clump, .95 if top else -.75, .62)); d0 /= np.linalg.norm(d0); d1 /= np.linalg.norm(d1)
                p0 = np.array((ex, ey, ez)); mid = p0 + d0 * ln * .45; end = mid + d1 * ln * .55; w = (.17 if top else .11) * rng.uniform(.8, 1.15); side = np.cross(d0 + d1, (0, .3, 1)); side = np.array((1, 0, -out)); side = side / np.linalg.norm(side) * w
                q = np.array((p0 - side, p0 + side, mid - side * .72, mid + side * .72, end)) * (s, 1, 1) + EYE * (s, 1, 1); b = len(V) * 5
                V.append(q); f = np.array(((0, 1, 2), (1, 3, 2), (2, 3, 4))) + b; T += [f, f[:, ::-1]]; L += [ex, top] and [(s, ex, ey, top)] * 5
    return np.concatenate(V), np.concatenate(T), L
def teeth(p, lower=False):
    x, y, z = p.T; d = np.full(len(p), 1e3, 'f4'); arc = lambda t: (t, (117.2 if not lower else 115.0) - .034 * t * t - .00002 * t ** 4)
    w = [8.3, 6.4, 7.4, 6.8, 6.8] if not lower else [5.4, 5.8, 6.6, 6.8, 7]; at = 0.
    for i, k in enumerate(w):
        cx, cz = arc((at + k / 2) * (1 - .014 * i * i)); at += k; sl = np.arctan(-.068 * cx); long = (5.2 if not lower else 4.6) * (1, .92, 1.03, .9, .85)[i]
        cy = -65.0 + long if not lower else -66.2 - long; q = p - np.array((cx, cy, cz), 'f4'); q = np.column_stack((q[:, 0] * np.cos(sl) - q[:, 2] * np.sin(sl) * -1, q[:, 1], q[:, 2] * np.cos(sl) - q[:, 0] * np.sin(sl)))
        b = np.abs(q) - np.array((k / 2 - 1.35, long - 1.3, .9), 'f4'); d = np.minimum(d, np.linalg.norm(np.maximum(b, 0), axis=1) + np.minimum(b.max(1), 0) - 1.25)
    gum = tube(p, [(t, (-54.5 if not lower else -76.), arc(t)[1] - .6) for t in (0, 7, 14, 21, 27)], [3.6] * 5); return smin(d, gum, 1.6)
def tongue(p): return smin(ell(p, (0, -71, 96), (17, 6, 18)), ell(p, (5, -69.5, 99), (9, 5, 15)), 5)
def wrap(p):
    """A wool neck wrap: two loose turns, folded, higher at the back; it closes the gap the old ponytail hid."""
    x, y, z = p.T; th = np.arctan2(x, z - 1); back = .5 - .5 * np.cos(th); r = np.hypot(x / 1.02, (z - 1) / 1.10)
    d = np.full(len(p), 1e3, 'f4')
    for R, h, a, b, ph in ((57.5, -139, 8.5, 12.5, .3), (62.5, -151, 9, 12, 2.1)):
        yc = h + 24 * back ** 1.3 + 2.6 * np.sin(2 * th + ph) + 1.2 * np.sin(5 * th + 2 * ph); rc = R + 5 * back + 1.5 * np.sin(3 * th + ph)
        an = np.arctan2(y - yc, r - rc); fold = .85 * np.sin(4 * an + 3 * th + ph) + .6 * np.sin(7 * an - 5 * th + 1.7 * ph + 1.3 * np.sin(2 * th))
        q = np.hypot((r - rc) / a, (y - yc) / b); d = smin(d, (q - 1) * a * .8 - fold * np.clip(q, 0, 1), 2.2)
    hood = tube(np.column_stack((np.abs(x), y, z)), spline([(72, -132, -26), (70, -114, -62), (40, -106, -96), (0, -104, -108)], 14), np.interp(np.arange(14), (0, 5, 13), (10, 21, 22)))
    rr = np.hypot(x, z - 4); lay = ell(np.column_stack((x, y + .17 * np.maximum(rr - 72, 0), z)), (0, -122, -104), (104, 23, 84)); lay = lay - 2.6 * np.sin(rr * .16 + 1.6 * np.sin(3 * th + .6)) - 1.5 * np.sin(rr * .33 - 5 * th) - 2 * np.sin(4 * th + .05 * rr); d = smin(d, lay * .8, 6)
    fill_ = tube(np.column_stack((np.abs(x), y, z)), spline([(60, -147, 14), (70, -138, -18), (68, -128, -50), (44, -120, -80), (0, -116, -92)], 14), np.linspace(11, 17, 14)); d = smin(d, fill_, 9)
    edge = tube(p, spline([(-84, -122, -34), (-96, -104, -62), (-104, -100, -88), (-88, -100, -112)], 10), np.full(10, 15.)); d = smin(d, tube(p, spline([(-70, -128, 6), (-82, -108, -14), (-92, -106, -44)], 8), np.full(8, 10.)), 7); d = smin(d, edge - 1.2 * np.sin(.3 * x + .2 * z), 9)                       # under the fur's open edge on her left
    return smin(d, hood - 1.6 * np.sin(.23 * y + 3.2 * th + 1.1 * np.sin(4 * th)) - .9 * np.sin(.41 * z - 9 * th), 5)

def unwrap(v, t, label, density):
    """One island per connected label, least-stretch, upright. Returns split verts index, triangles, list of (vertex ids, uv in px, label)."""
    o = raw('u', v, t); m = o.data; n = len(t); ed = {}
    for f in range(n):
        for a, b in ((0, 1), (1, 2), (2, 0)): ed.setdefault((min(t[f, a], t[f, b]), max(t[f, a], t[f, b])), []).append(f)
    m.uv_layers.new(name='UVMap')
    for e in m.edges:
        f = ed[tuple(sorted(e.vertices))]; e.use_seam = bool(len(f) == 2 and label[f[0]] != label[f[1]])
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.unwrap(method='MINIMUM_STRETCH', fill_holes=True, iterations=30, no_flip=True); bpy.ops.object.mode_set(mode='OBJECT')
    lt = np.empty(len(m.loops), 'i4'); m.loops.foreach_get('vertex_index', lt); uv = np.empty(len(m.loops) * 2, 'f4'); m.uv_layers[0].data.foreach_get('uv', uv); uv = uv.reshape(-1, 3, 2).astype('f8'); lt = lt.reshape(-1, 3)
    # islands: triangles joined over unseamed edges
    par = np.arange(n)
    def root(i):
        while par[i] != i: par[i] = par[par[i]]; i = par[i]
        return i
    for f in ed.values():
        if len(f) == 2 and label[f[0]] == label[f[1]]: par[root(f[0])] = root(f[1])
    isl = np.array([root(i) for i in range(n)]); bpy.data.objects.remove(o); out = []
    for k in np.unique(isl):
        f = np.flatnonzero(isl == k); ids, inv = np.unique(lt[f], return_inverse=True); inv = inv.reshape(-1, 3); q = np.zeros((len(ids), 2)); q[inv.ravel()] = uv[f].reshape(-1, 2)
        A = np.abs(np.cross(v[lt[f, 1]] - v[lt[f, 0]], v[lt[f, 2]] - v[lt[f, 0]])); B = np.abs(np.linalg.det(np.stack((q[inv[:, 1]] - q[inv[:, 0]], q[inv[:, 2]] - q[inv[:, 0]]), 1)))
        q *= np.sqrt(np.linalg.norm(A, axis=1).sum() / max(B.sum(), 1e-9)) / density[label[f[0]]]; c = q - q.mean(0); yy = v[ids, 1] - v[ids, 1].mean()
        g = np.linalg.lstsq(c, yy, rcond=None)[0]; an = np.arctan2(g[0], g[1]); R = np.array(((np.cos(an), -np.sin(an)), (np.sin(an), np.cos(an)))); q = c @ R.T; out.append((ids, inv, q - q.min(0), label[f[0]]))
    return out

def write_obj(path, name, v, t, uv, n):
    """Unity mirrors x on import, so the file is written mirrored."""
    os.makedirs(os.path.dirname(path), exist_ok=True); v, n = v * (-1, 1, 1), n * (-1, 1, 1); t = np.asarray(t)[:, ::-1] + 1
    with open(path, 'w', newline='\n') as f:
        f.write(f'o {name}\n'); np.savetxt(f, v, 'v %.6f %.6f %.6f'); np.savetxt(f, uv, 'vt %.5f %.5f'); np.savetxt(f, n, 'vn %.4f %.4f %.4f'); np.savetxt(f, np.repeat(t, 3, 1), 'f %d/%d/%d %d/%d/%d %d/%d/%d')
def stage_hair():
    import eydis_hair; eydis_hair.build(); say('hair'); preview()

def stage_mesh():
    import studio; studio.setup(); rng = np.random.default_rng(5); vox = .45
    hv, hq = H.surface(vox); keep = (hv[hq][:, :, 1] > -186).all(1); hq = hq[keep]; say('high', len(hv), len(hq))
    hn = smooth_normals(world(hv), np.concatenate((hq[:, :3], hq[:, [0, 2, 3]])))
    c = world(hv).mean(0); s = np.sign(np.median(np.einsum('ij,ij->i', hn, world(hv) - c))); hq = hq[:, ::int(s)]; hn *= s; say('outward', s)
    used = np.unique(hq); hq = np.searchsorted(used, hq); hv, hn = hv[used], hn[used]
    # density: eyes and lips most, then nose and ear, then face, then what hair hides
    a = np.abs(hv[:, 0]); e = hv * np.where(hv[:, :1] < 0, (-1, 1, 1), (1, 1, 1)) - EYE; eye = 1 - step(np.linalg.norm(e * (.9, 1.1, .8), axis=1), 15, 25)
    lip = np.exp(-((hv[:, 1] + 63) / 11) ** 2) * (1 - step(a, 25, 38)) * step(hv[:, 2], 104, 112); nose = np.exp(-((hv[:, 1] + 34) / 14) ** 2) * (1 - step(a, 18, 28)) * step(hv[:, 2], 108, 116)
    ear = step(a, 64, 70) * (np.abs(hv[:, 1] + 2) < 38) * (np.abs(hv[:, 2] - 10) < 34); face = step(hv[:, 2], 25, 70) * (hv[:, 1] < 75) * (hv[:, 1] > -110)
    hidden = (e[:, 2] > -4) & (np.linalg.norm(e * WIDE, axis=1) < 13.5) & (np.linalg.norm(e[:, :2], axis=1) > 9) & (e[:, 2] < 8)
    w = np.clip(np.maximum.reduce((eye, .95 * lip, .75 * nose, .6 * ear, .42 * face, np.full(len(a), .12))), 0, 1); w[hidden] = .05
    v, t = reduce(hv, hq, 22000, w); t = t if np.median(np.einsum('ij,ij->i', smooth_normals(v, t), near(hv[::9], hn[::9], v))) > 0 else t[:, ::-1]; t = unfold(v, t); say('low', len(v), len(t))
    # charts
    m = v[t].mean(1); am = np.abs(m[:, 0]); ly, lz = lipline(np.minimum(am, MOUTH)); em = m * np.where(m[:, :1] < 0, (-1, 1, 1), (1, 1, 1)) - EYE
    lab = np.where(m[:, 2] - 24 - np.maximum(m[:, 1] - 45, 0) * 1.3 > 0, 0, 1)                                                     # face, scalp and nape
    lab[H.field(m.astype('f4'), ears=False) > 1.0] = 2                                                                              # ears
    lab[(am < 24.5) & (np.abs(m[:, 1] - ly) < 13) & (m[:, 2] < lz - 7.5) & (H.field((m + (0, 0, 6)).astype('f4')) < .5) & (m[:, 2] > 84)] = 3   # mouth
    lab[(np.linalg.norm(em * WIDE, axis=1) < 13.75) & (em[:, 2] > -5)] = 4                                                           # sockets
    P = dict(v=[], t=[], uv=[], n=[], kind=[], rest=[]); boxes = []; n0 = 0
    def add(v, t, uv, n, kind):
        nonlocal n0
        P['v'].append(v); P['t'].append(np.asarray(t) + n0); P['uv'].append(uv); P['n'].append(n); P['kind'].append(np.full(len(v), kind)); n0 += len(v)
    isl = unwrap(v, t, lab, {0: .2, 1: .40, 2: .22, 3: .4, 4: .5}); say('islands', [(k[3], len(k[1]), np.ceil(k[2].max(0)).astype(int).tolist()) for k in isl if len(k[1]) > 20], 'small', sum(len(k[1]) <= 20 for k in isl))
    nv = near(hv, hn, v); nv /= np.linalg.norm(nv, axis=1, keepdims=True); parts = [(v[i], f, q, nv[i], int(k)) for i, f, q, k in isl]
    for f, lo, hi, count, kind, half, dens in ((lambda p: teeth(p), (0, -72, 78), (34, -44, 124), 1100, 5, True, .16), (lambda p: teeth(p, True), (0, -84, 78), (34, -60, 124), 1000, 6, True, .16), (tongue, (0, -82, 72), (24, -58, 120), 260, 7, True, .3), (wrap, (-124, -190, -214), (124, -76, 92), 7600, 8, False, .42)):
        a, b = H.solid(f, .5 if kind != 8 else .9, lo, hi, half); a2, t2 = reduce(a, b, count); n2 = smooth_normals(a2, t2)
        c = a2.mean(0) if kind != 8 else None; out = (a2 - c) if c is not None else np.column_stack((a2[:, 0], 0 * a2[:, 0], a2[:, 2])) * np.where(np.hypot(a2[:, 0], a2[:, 2]) > 63, 1, 0)[:, None]
        if np.sum(np.einsum('ij,ij->i', n2, out)) < 0: t2, n2 = t2[:, ::-1], -n2
        mm = a2[t2].mean(1); fn = n2[t2].mean(1)
        lb = np.zeros(len(t2), int) if kind in (5, 6, 7) else ((np.einsum('ij,ij->i', fn[:, [0, 2]], mm[:, [0, 2]]) > 0) * 4 + (np.floor((np.arctan2(mm[:, 0], mm[:, 2]) / np.pi + 1) * 2).astype(int) % 4))
        if kind in (5, 6, 7): lb = (fn[:, 2] < 0).astype(int)
        for i, fcs, q, k in unwrap(a2, t2, lb, {j: dens for j in range(9)}): parts.append((a2[i], fcs, q, n2[i], kind))
        say('part', kind, len(a2), len(t2))
    # shelves in the freed L of a 4096 atlas: right column first (face), then the top strip
    S = 4096; x0 = int(S * SPAN) + 12; free = [(x0, 12, S - 12, S - 12), (12, x0, x0 - 24, S - 12)]; pos = []
    order = sorted(range(len(parts)), key=lambda i: -parts[i][2][:, 1].max()); cur = [[a, b, 0] for a, b, _, _ in free]
    eyeb = 460; reserve = {'eye': (S - 12 - eyeb, S - 12 - eyeb), 'lash': (S - 12 - eyeb - 60, S - 60)}; full = np.zeros((S // 4, S // 4), bool); full[:x0 // 4, :x0 // 4] = True; full[(S - 24 - eyeb) // 4:, (S - 80 - eyeb) // 4:] = True
    for i in order:
        w4, h4 = (np.ceil((parts[i][2].max(0) + 14) / 4)).astype(int); I = np.pad(np.cumsum(np.cumsum(full, 0), 1), ((1, 0), (1, 0)))
        s = I[h4:, w4:] - I[:-h4, w4:] - I[h4:, :-w4] + I[:-h4, :-w4]; z = np.argwhere(s == 0); assert len(z), ('atlas full', i, parts[i][4], w4 * 4, h4 * 4)
        z = z[np.argmin(z[:, 0] * 1.0 + z[:, 1] * .25)] if parts[i][4] else z[np.argmin(z[:, 0] + z[:, 1])]; full[z[0]:z[0] + h4, z[1]:z[1] + w4] = True; v_, t_, q_, n_, k_ = parts[i]; add(v_, t_, (q_ + z[::-1] * 4 + 7) / S, n_, k_)
    say('atlas used', full.mean())
    for s in (-1, 1):
        ev, et, eu = eyeball(s); add(ev, et, (eu * eyeb + reserve['eye']) / S, smooth_normals(ev, et), 9)
    lv, lt, info = lashes(rng); base = np.tile((0, 0, .5, .5, 1), len(lv) // 5); luv = np.column_stack((np.full(len(lv), reserve['lash'][0] + 20.), reserve['lash'][1] + base * 34)) / S
    ln = lv - EYE * np.where(lv[:, :1] < 0, (-1, 1, 1), (1, 1, 1)); ln = ln / np.linalg.norm(ln, axis=1, keepdims=True); add(lv, lt, luv, ln, 10)
    v, t, uv, n, kind = (np.concatenate(P[k]) for k in ('v', 't', 'uv', 'n', 'kind'))
    # shapes
    keys = dict(Speech=speech(v), LidClose=lid_close(v), LipRound=lip_round(v)); keys['Speech'][np.isin(kind, (5, 8, 9, 10))] = 0; k = np.isin(kind, (6, 7)); keys['Speech'][k] = speech(v[k], np.ones(k.sum()))
    keys['LipRound'][kind > 4] = 0; keys['LidClose'][(kind > 4)] = 0; keys['LidClose'][kind == 4] *= 1
    for i, (s, ex, ey, top) in enumerate(info):                                                                                     # a lash turns with the edge it grows from
        j = np.flatnonzero(kind == 10)[i]; hi, lo, _ = lids(np.array([ex])); R = np.sqrt(15.0 ** 2 - (ex * WIDE[0]) ** 2); ph, pl = np.arcsin(hi[0] / R), np.arcsin(lo[0] / R); an = (pl + .22 * (ph - pl)) - (ph if top else pl)
        q = v[j] * (s, 1, 1) - EYE; an *= 1.12 if top else 1; keys['LidClose'][j] = (0, q[1] * np.cos(an) + q[2] * np.sin(an) - q[1], q[2] * np.cos(an) - q[1] * np.sin(an) - q[2])
    # skinning from the old head and neck
    g = np.load(OUT + 'game.npz'); W = np.zeros((len(g['v']), 21)); np.add.at(W, (np.arange(len(W))[:, None], g['bi']), g['bw']); W /= W.sum(1, keepdims=True); P3 = world(v); up = (g['v'][:, 1] > 1.48)
    ww = near(g['v'][up], W[up], P3, 10, .02); ww[(v[:, 1] > -84) | ((kind >= 4) & (kind != 8))] = np.eye(21)[4]; f = step(v[:, 1], -118, -84)[:, None]; ww = ww * (1 - f) + np.eye(21)[4] * f
    ww[kind < 4] = np.where(np.arange(21) < 5, ww[kind < 4], 0); ww /= ww.sum(1, keepdims=True); bi = np.argsort(-ww, 1)[:, :4]; bw = np.take_along_axis(ww, bi, 1); bw /= bw.sum(1, keepdims=True)
    dy = v[:, 1] - lipline(np.minimum(np.abs(v[:, 0]), MOUTH))[0]; shut = .8 * np.exp(-(dy / 1.3) ** 2) * (kind <= 3) * (np.abs(v[:, 0]) < MOUTH + 1) * step(v[:, 2], 108, 114); v[:, 1] -= dy * shut         # the lips meet at rest; the sculpt keeps them a hair apart
    np.savez(OUT + 'low.npz', v=v, t=t, uv=uv, n=n, kind=kind, bi=bi, bw=bw, **{'key_' + k: d for k, d in keys.items()})
    np.savez(OUT + 'high.npz', v=hv.astype('f4'), q=hq.astype('i4')); say('total', len(v), len(t), {int(k): int((kind[t[:, 0]] == k).sum()) for k in np.unique(kind)})
    for name, shift in (('open', None), ('blink', 'LidClose'), ('talk', 'Speech'), ('round', 'LipRound')):
        for o in list(bpy.data.objects): bpy.data.objects.remove(o)
        q = v + (keys[shift] if shift else 0); x = wear(mesh(name, blend(world(q)), t, uv, blend(n) if not shift else None), CLAY())
        shoot(OUT + 'm_' + name, ('front', 'eyes', 'mouth') if name == 'open' else (('eyes',) if name == 'blink' else ('mouth',)), 24, (700, 700), clay=True)
    say('done')

# ------------------------------------------------------------------ paint
def hairline(p):
    """mm inside the hair (+) or on bare skin (-)."""
    x, y, z = p.T; a = np.abs(x); front = y - (60 - .0048 * a * a + 1.6 * np.exp(-((a - 28) / 10) ** 2) - 2.2 * np.exp(-(a / 7) ** 2))
    side = np.interp(y, (-56, -38, -22, -10, 0, 14, 30, 46, 60), (-44, -20, -5, 34, 40, 48, 62, 78, 92)) - z; h = np.maximum(front, side)
    h = h + (2.6 * noise(p, 1 / 13, 91, 2) + 1.2 * noise(p, 1 / 4, 93)) * step(z, 0, 30); ea = np.where(a > 52, (np.hypot((z - 9 + .14 * (y + 8)) / 14, (y + 8) / 28) - 1) * 20, 99); h = np.minimum(h, ea)
    return np.minimum(h, np.where(z < 34, y + 52 + .012 * a * a * step(z, -60, 0), 99))
BROW = spline([(9.5, 15.6), (20, 18.8), (32, 21.4), (43, 20.8), (54, 15.4)], 40)
def brow(p):
    """Along the brow 0..1 and across it -1..1 (outside: >1)."""
    q = np.column_stack((np.abs(p[:, 0]), p[:, 1])); u = np.interp(q[:, 0], BROW[:, 0], np.linspace(0, 1, 40)); c = np.interp(q[:, 0], BROW[:, 0], BROW[:, 1]); w = 4.1 - 2.5 * u ** 1.5
    out = np.maximum(BROW[0, 0] - q[:, 0], q[:, 0] - BROW[-1, 0]); return u, np.where(p[:, 2] > 60, np.hypot((q[:, 1] - c) / w, np.maximum(out, 0) / 2.5) * np.sign(q[:, 1] - c), 9)
_h = np.random.default_rng(11).random(1 << 16).astype('f4')
def hsh(i, seed=0): return _h[(i[:, 0] * 73856093 ^ i[:, 1] * 19349663 ^ i[:, 2] * 83492791 ^ seed * 2654435761 % 2147483647) & 65535]
def noise(p, f, seed=0, oct=1):
    """Value noise -1..1."""
    out, amp = 0, 1.
    for o in range(oct):
        q = p * f * 2 ** o + 1000.3 + o * 17.7; i = np.floor(q).astype(np.int64); t = q - i; t = (t * t * (3 - 2 * t)).astype('f4'); v = 0
        for k in range(8):
            c = np.array((k & 1, k >> 1 & 1, k >> 2)); v = v + hsh(i + c, seed + o) * np.prod(np.where(c, t, 1 - t), 1)
        out = out + amp * (v * 2 - 1); amp *= .5
    return out / (2 - .5 ** (oct - 1))
def spots(p, cell, seed, rmin, rmax):
    """Round soft dots, at most one a cell: strength 0..1 and each dot's own dice."""
    q = p / cell + 500 + seed * .37; i = np.floor(q).astype(np.int64); c = np.column_stack([hsh(i, seed + k) for k in (1, 2, 3)]) * .4 + .3; d = np.linalg.norm(q - i - c, axis=1) * cell
    ro = rmin + (rmax - rmin) * hsh(i, seed + 4) ** 2; return 1 - step(d, ro * .45, ro * 1.25), hsh(i, seed + 5)
def fill(img, ok):
    """Push-pull: every empty texel takes its islands' colour."""
    if ok.all(): return img
    h, w = ok.shape
    if min(h, w) < 2 or h % 2 or w % 2: return np.where(ok[..., None], img, img[ok].mean(0) if ok.any() else 0)
    k = ok.reshape(h // 2, 2, w // 2, 2).sum((1, 3)); s = (img * ok[..., None]).reshape(h // 2, 2, w // 2, 2, -1).sum((1, 3)) / np.maximum(k, 1)[..., None]
    s = fill(s, k > 0); return np.where(ok[..., None], img, np.repeat(np.repeat(s, 2, 0), 2, 1)).astype('f4')
def grab(im): w, h = im.size; a = np.empty(w * h * 4, 'f4'); im.pixels.foreach_get(a); return a.reshape(h, w, 4)
def png(path, a, srgb=True, depth='8'):
    """a: h w 3|4, already display values."""
    h, w = a.shape[:2]; b = np.ones((h, w, 4), 'f4'); b[..., :a.shape[2]] = np.clip(a, 0, 1); im = bpy.data.images.new('p', w, h, alpha=True, is_data=not srgb); im.alpha_mode = 'CHANNEL_PACKED'
    im.pixels.foreach_set(b.ravel()); im.filepath_raw = path; im.file_format = 'PNG'; im.save(); bpy.data.images.remove(im)
def attr(o, name, val):
    a = o.data.color_attributes.new(name, 'FLOAT_COLOR', 'POINT'); b = np.ones((len(val), 4), 'f4'); b[:, :val.shape[1]] = val; a.data.foreach_set('color', b.ravel())
def emit(o, name):
    m = bpy.data.materials.new(name); t = m.node_tree; e = t.nodes.new('ShaderNodeEmission'); a = t.nodes.new('ShaderNodeVertexColor'); a.layer_name = name; t.links.new(a.outputs[0], e.inputs[0]); t.links.new(e.outputs[0], t.nodes['Material Output'].inputs[0]); return wear(o, m)
def bake(o, kind, size, data=True, **k):
    im = bpy.data.images.new('b' + kind, size, size, float_buffer=True, is_data=True, alpha=True); im.pixels.foreach_set(np.zeros(size * size * 4, 'f4'))
    t = o.active_material.node_tree; n = t.nodes.new('ShaderNodeTexImage'); n.image = im; t.nodes.active = n; bpy.context.view_layer.objects.active = o; o.select_set(True)
    bpy.context.scene.render.bake.margin = 0; bpy.ops.object.bake(type=kind, margin=0, use_clear=False, **k); a = grab(im); t.nodes.remove(n); bpy.data.images.remove(im); return a

def stage_bake():
    import studio; studio.setup(); s = bpy.context.scene; L = np.load(OUT + 'low.npz'); G = np.load(OUT + 'high.npz'); S = 4096; v, t, uv, kind = L['v'], L['t'], L['uv'], L['kind']
    o = mesh('low', blend(world(v)), t, uv, blend(L['n'])); attr(o, 'rest', v / 400 + .5); attr(o, 'kind', np.column_stack((kind / 16. + .03, uv)))
    s.cycles.samples = 1; bpy.ops.object.select_all(action='DESELECT'); emit(o, 'rest'); pos = bake(o, 'EMIT', S); emit(o, 'kind'); kd = bake(o, 'EMIT', S); say('position')
    hi = mesh('high', blend(world(G['v'])), G['q']); hi.data.materials.append(bpy.data.materials.new('h')); wear(o, bpy.data.materials.new('n'))
    head = kind[t[:, 0]] < 5; lo = mesh('cage', blend(world(v)), t[head], uv, blend(L['n'])); wear(lo, bpy.data.materials.new('n2')); bpy.ops.object.select_all(action='DESELECT'); hi.select_set(True)
    nor = bake(lo, 'NORMAL', S, use_selected_to_active=True, cage_extrusion=.0008, max_ray_distance=.002); say('normal')
    bpy.data.objects.remove(hi); bpy.data.objects.remove(lo)
    d = np.load(OUT + 'game.npz'); k = cut(d); b = mesh('body', blend(d['v']), d['tri'][~k]); wear(b, bpy.data.materials.new('b')); wear(o, bpy.data.materials.new('ao')); bpy.ops.object.select_all(action='DESELECT')
    s.cycles.samples = 48; s.world.light_settings.distance = .05; ao = bake(o, 'AO', 2048); say('ao')
    np.savez(OUT + 'bake.npz', pos=pos.astype('f4'), kind=kd[..., :3].astype('f4'), nor=nor[..., :3].astype('f4'), nok=nor[..., 3] > .5, ao=ao[..., 0].astype('f4'))
def cut(d):
    """Old triangles that go: the head, the ponytail fused into it, and the neck skin inside the collar."""
    v, tri = d['v'] * 1000, d['tri']; hw = (d['bw'] * (d['bi'] == 4)).sum(1); skin = np.load(OUT + 'space.npz')['skin']; r = np.hypot(v[:, 0], v[:, 2] - 5)
    nw = (d['bw'] * (d['bi'] == 3)).sum(1) + hw; y = v[tri][:, :, 1].min(1)
    back = (v[tri][:, :, 2].max(1) < 6) & (y > 1562) & (r[tri].max(1) < 90)
    q = np.column_stack((v[:, 0], v[:, 1] - Y0, v[:, 2])); inside = np.zeros(len(v), bool); k = (q[:, 1] > -150) & (q[:, 1] < -60) & (r < 150); inside[k] = wrap(q[k].astype('f4')) < 1.2
    gone = back | inside[tri].any(1) | (hw[tri] > .5).any(1) | ((skin | (r < 54))[tri].sum(1) >= 2) & (y > 1525) & ((r[tri].max(1) < 84) | (nw[tri].max(1) > .3) & (np.abs(v[tri][:, :, 0]).max(1) < 80))
    # scraps left hanging at the collar go too
    w = np.unique(np.round(v, 2), axis=0, return_inverse=True)[1].ravel()[tri]; lab = np.arange(w.max() + 1); keep = w[~gone]
    while True:
        m = lab[keep].min(1); new = lab.copy(); [np.minimum.at(new, keep[:, i], m) for i in range(3)]; new = new[new]
        if (new == lab).all(): break
        lab = new
    size = np.bincount(lab[keep][:, 0], minlength=len(lab)); return gone | (size[lab[w[:, 0]]] < 80) & (y > 1550) & (r[tri].max(1) < 160)

SKIN = dict(base=(200, 154, 128), red=(192, 106, 86), gold=(216, 176, 142), cool=(178, 148, 138), under=(192, 134, 114), lip=(178, 92, 82), vein=(180, 96, 84), fleck=(142, 86, 56), root=(74, 42, 28), rim=(196, 120, 108))
def stage_skin():
    B = np.load(OUT + 'bake.npz'); S = 4096; ok = B['pos'][..., 3] > .5; P = ((B['pos'][ok][:, :3] - .5) * 400).astype('f4'); K = np.round((B['kind'][ok][:, 0] - .03) * 16).astype(int); uvt = B['kind'][ok][:, 1:3]
    C = {k: np.array(c, 'f4') / 255 for k, c in SKIN.items()}; x, y, z = P.T; a = np.abs(x); n = len(P); col = np.tile(C['base'], (n, 1)); hgt = np.zeros(n, 'f4'); smo = np.full(n, .5, 'f4'); say('texels', n)
    mix = lambda c, w: col.__iadd__((np.asarray(c, 'f4') - col) * np.clip(w, 0, 1)[:, None]); g = lambda cx, cy, wx, wy, q=None: np.exp(-(((a if q is None else q) - cx) / wx) ** 2 - ((y - cy) / wy) ** 2)
    f = K <= 1; ear = K == 2; front = step(z, 40, 85); big = noise(P, 1 / 34, 1, 3); mid = noise(P, 1 / 9, 2, 3); small = noise(P, 1 / 2.2, 3, 3); fine = noise(P, 1 / .7, 4, 2)
    # colour zones: gold brow, wind-burnt nose, cheeks and ears, cooler jaw and sockets
    mix(C['gold'], .30 * step(y, 12, 34) * front); mix(C['cool'], .10 * (1 - step(y, -88, -58)) * front + .15 * (1 - step(y, -118, -96)))
    burn = np.maximum.reduce((.88 * g(0, -29, 13, 9) * step(z, 116, 128), .50 * g(36, -20, 24, 15) * (1 + .6 * mid), .54 * g(14, -17, 17, 11), .30 * g(0, -94, 13, 9), .20 * g(0, 40, 34, 14))) * front
    mix(C['red'], burn * (1 + .3 * small)); ez = np.clip(1.25 - np.hypot((z - 10) / 26, (y + 6) / 42), 0, 1) * step(a, 58, 70); mix(C['red'], .8 * np.minimum(ez * 2.2, .5) * (1 + .4 * mid)); ef = H.earframe(P * np.where(x[:, None] < 0, (-1, 1, 1), (1, 1, 1)).astype('f4')); mix(C['red'], ear * .68 * step(np.hypot((ef[:, 0] - 11) / 17, (ef[:, 1] - 3) / 29), .68, .98)); mix(C['under'], .22 * g(27, -11.5, 13, 4.2) * front)
    mix(C['vein'], .13 * step(noise(P, 1 / 1.7, 8, 3), .28, .6) * np.maximum(g(16, -34, 7, 8), .7 * g(42, -22, 15, 11)) * front); col *= (1 + .035 * big + .035 * mid + .03 * small)[:, None]; col[:, 0] *= 1 + .02 * mid
    # freckles: clustered over nose and cheeks, thin on brow and neck
    dens = np.clip(np.maximum.reduce((1.25 * g(26, -16, 30, 15), 1.1 * g(0, -12, 16, 15), .34 * g(20, 34, 42, 20), .42 * g(20, -60, 42, 34), .16 * (y > -190))) + .28 * mid, 0, 1) * front
    for cell, seed, r0, r1, st in ((2.6, 21, .28, .85, .52), (2.1, 31, .22, .60, .42), (4.1, 41, .4, 1.3, .46), (1.7, 51, .18, .46, .46), (1.9, 61, .2, .5, .42), (2.4, 71, .25, .7, .42)): s1, dice = spots(P + .5 * mid[:, None], cell, seed, r0, r1); mix(C['fleck'], s1 * (dice < dens * .85) * st * 1.35 * (.6 + dice))
    # lips
    al = np.minimum(a, MOUTH); ly, lz = lipline(al); fade = np.sqrt(np.maximum(1 - (al / MOUTH) ** 2, 0)); bow = .9 * bell(al - 5.2, 4) - .8 * bell(al, 2.8); ru, rl = 4.3 * fade ** 1.15 + .3, 5.7 * fade ** 1.15 + .3
    edge = np.where(y > ly, (ly + 1.62 * ru + .75 * bow) - y, y - (ly - 1.60 * rl)) + .35 * small; lip = step(edge, -1.3, 1.6) * (a < MOUTH + .8) * step(z, 100, 108) * (K != 2)
    mix(C['lip'], lip * .84); col *= (1 - .10 * lip * step(-np.abs(y - ly), -2.2, -.2) - .10 * lip * (y > ly))[:, None]; line = noise(np.column_stack((x * 1.25, y * .16, z * .1)), 1, 61, 2); col *= (1 - .07 * lip * line)[:, None]
    mix(C['gold'] * 1.02, .25 * step(edge, -2.2, -.6) * (1 - lip) * (y > ly) * (a < 14) * (z > 110)); mix(C['lip'] * .72, .5 * np.exp(-((a - MOUTH) / 1.7) ** 2 - ((y - ly) / 1.3) ** 2) * (z > 100))
    # lids: warm, thin; wet rim; shade along the lash roots
    e = P * np.where(x[:, None] < 0, (-1, 1, 1), (1, 1, 1)).astype('f4') - EYE.astype('f4'); rr = np.linalg.norm(e * WIDE, axis=1); hi, lo, u = lids(e[:, 0]); eye = (e[:, 0] > -17) & (e[:, 0] < 17) & (e[:, 2] > 0) & (rr < 17.5) & (np.abs(e[:, 1]) < 14)
    soft = (1 - step(e[:, 0], 11, 16.8)) * step(e[:, 0], -16.8, -13); up = e[:, 1] - hi; dn = lo - e[:, 1]; mix(C['under'] * (1.02, .99, .97), eye * soft * .55 * (1 - step(up, 2, 8)) * (up > -1)); mix(C['rim'], eye * .75 * step(-rr, -14.75, -14.15) * (np.minimum(np.abs(up), np.abs(dn)) < 2.2))
    lash = eye * (rr > 14.1) * (np.exp(-((up - .35) / .75) ** 2) * .52 + np.exp(-((dn - .3) / .55) ** 2) * .12) * step(u, .06, .2) * step(H.LAT + .6 - e[:, 0], 0, 1.2); mix((.16, .09, .07), lash); mix((.76, .42, .38), 1.0 * (np.linalg.norm((e - (-14.4, -2.6, 6.5)) / (3, 2.4, 6), axis=1) < 1) * (rr < 16.5))
    # brow shade under the real hairs, a small old scar through the left one, down the cheekbone
    bu, bv = brow(P); mix((.37, .21, .13), .74 * (1 - step(np.abs(bv), .1, 1.3)) * (.85 + .35 * noise(P * (1.2, .4, .4), 1, 71)) * step(bu, 0, .16) * (K <= 1))
    sc = np.array(((-36., 30.), (-38.6, 24.), (-39.6, 18.), (-42.4, 12.))); s2 = np.array(((-44.8, -10.5), (-47.2, -14.), (-47.6, -19.))); q = np.column_stack((x, y)); ds = np.full(n, 9., 'f4')
    for L in (sc, s2):
        for p0, p1 in zip(L[:-1], L[1:]): dd = p1 - p0; tt = np.clip((q - p0) @ dd / (dd @ dd), 0, 1); ds = np.minimum(ds, np.linalg.norm(q - p0 - tt[:, None] * dd, axis=1))
    ds = np.where(z > 40, ds + .45 * small + .3 * mid, 9); scar = 1 - step(ds, .1, .8); mix((.84, .66, .57), .55 * scar); mix(C['red'], .22 * (1 - step(ds, 1, 2.6)) * (1 - scar))
    # scalp darkens into the hair
    hl = hairline(P); strand = noise(np.column_stack((x * .55, y * .10, z * .10)), 1, 81, 2); hw = step(hl + 2.2 * strand + 1.4 * small, -1.5, 7) * (K <= 1); off = K <= 1; hw[off] *= 1 - step(H.field(P[off].astype('f4'), ears=False), .0, .85); mix(C['root'], .90 * hw); mix(C['root'], .40 * step(hl + 5 * strand + 1.5 * small, -11, 2) ** 1.6 * (1 - hw) * (K <= 1))
    # relief in mm: pores, fine lines, lip creases, scar
    pit, _ = spots(P, .95, 91, .16, .34); pore = np.clip(.30 + .9 * g(0, -26, 15, 14) + .75 * g(26, -22, 20, 15) + .3 * g(0, 40, 40, 22), 0, 1.2) * front
    crease = lambda fx, fy, seed: 1 - np.abs(noise(np.column_stack((x * fx, y * fy, z * fx)), 1, seed, 2)) * 3.2
    hgt += -.055 * pit * pore + .030 * small * (1 - lip) + .016 * fine - .075 * np.clip(crease(.018, .11, 101), 0, 1) * g(0, 40, 38, 16) - .06 * np.clip(crease(.05, .55, 102), 0, 1) * (np.exp(-((e[:, 1] + 11) / 5) ** 2 - (e[:, 0] / 17) ** 2) + .8 * np.exp(-((e[:, 0] - 20) / 6) ** 2 - ((e[:, 1] + 1) / 8) ** 2)) * front
    hgt += lip * (-.11 * np.clip(line * 1.6, 0, 1) + .03 * fine) - .16 * scar + .05 * (1 - step(ds, .9, 1.9)) * (1 - scar); hgt *= 1 - .8 * hw; hgt += hw * .16 * strand
    # shine: forehead and nose oily, cheeks drier, lips and lids moist
    rough = .55 - .11 * g(0, 40, 34, 20) * front - .15 * g(0, -22, 12, 18) * front - .06 * g(38, -14, 14, 10) * front - .20 * lip + .05 * mid + .05 * small + .08 * pit * pore; rough[ear] = .52; rough = np.where(eye & (rr < 14.7), .26, rough); rough += .20 * eye * soft * (up > .4) * (1 - step(up, 5, 9)); rough += .22 * hw; smo = 1 - rough
    # mouth, teeth, tongue, sockets
    m = K == 3; col[m] = np.array((.34, .13, .12)) * (.25 + .75 * step(z[m], 96, 118))[:, None]; smo[m] = .6; hgt[m] = 0; m = K == 4; col[m] = np.array((.62, .33, .30)) * (.30 + .7 * step(z[m] - EYE[2], 4, 10))[:, None]; smo[m] = .7; hgt[m] = 0
    for k, gy in ((5, -56.6), (6, -74.6)): m = K == k; gum = step((y[m] - gy) * (1 if k == 5 else -1) + .8 * np.cos(x[m] * .85), -.5, .5)[:, None]; col[m] = (np.array((.80, .73, .62)) * (1 + .05 * small[m][:, None]) * (1 - gum) + np.array((.58, .30, .29)) * gum) * (.45 + .55 * step(z[m], 90, 114))[:, None]; smo[m] = .74; hgt[m] = 0
    m = K == 7; col[m] = (.60, .32, .30) + .05 * small[m][:, None]; smo[m] = .55; hgt[m] = .08 * small[m]
    col[K <= 2] *= (1.075, .985, .975)                                                                                              # peach: hall light is dim and blue
    # wool wrap
    m = K == 8; tw = noise(P[m] * (1, .5, 1), 1 / 1.3, 111, 2); col[m] = np.array((.155, .225, .225)) * (1 + .30 * mid[m] + .22 * tw + .16 * fine[m])[:, None]; fz = step(noise(P[m], 1 / 14, 112, 2), .1, .6)[:, None] * .20; col[m] = col[m] * (1 - fz) + np.array((.34, .33, .29)) * fz; smo[m] = .16; hgt[m] = .12 * tw + .06 * fine[m]
    # eyes: grey-green, a warm ring round the pupil, a soft edge, never white
    m = K == 9; q = uvt[m] * 4096; b0 = 4096 - 12 - 460; q = (q - b0) / 460 * 2 - 1; th = np.hypot(q[:, 0], q[:, 1]) * 82; ph = np.arctan2(q[:, 1], q[:, 0]); ring = np.column_stack((np.cos(ph) * 9, np.sin(ph) * 9, th * .045)); fib = noise(ring * 1.9, 1, 121, 3); fib2 = noise(ring * 4.5, 1, 122, 2)
    IR, PU = 26.6, 9.4; wh = np.array((.735, .690, .655)) * (1 - .10 * step(th, 30, 70))[:, None]; pk = step(th, 34, 74)[:, None]; wh = wh * (1 - .40 * pk) + np.array((.70, .43, .39)) * .40 * pk
    vv = np.clip(1 - np.abs(noise(np.column_stack((q * 5.5, 0 * th)), 1, 123, 3)) * 7, 0, 1)[:, None] * step(th, 30, 62)[:, None] * .30; wh = wh * (1 - vv) + np.array((.62, .24, .20)) * vv
    r1 = np.clip((th - PU) / (IR - PU), 0, 1)[:, None]; iris = np.array((.33, .36, .29)) * (1 - r1) + np.array((.25, .305, .285)) * r1; warm = np.exp(-((r1 - .16 - .06 * fib[:, None]) / .17) ** 2); iris = iris * (1 - .55 * warm) + np.array((.43, .33, .17)) * .55 * warm
    iris *= (1 + .55 * fib + .30 * fib2)[:, None] * (1 - .60 * step(th, IR - 6.5, IR - .5))[:, None] * 1.05; pu = step(th + .5 * fib, PU - 1.0, PU + .9)[:, None]; iris = iris * pu + .012 * (1 - pu); w = step(th, IR - 1.7, IR + 1.9)[:, None]
    ec = iris * (1 - w) + wh * w; ec *= (1 - .26 * step(q[:, 1] * 82, 4, 21))[:, None] * (1 - .12 * step(-q[:, 1] * 82, 14, 26))[:, None]; col[m] = ec; smo[m] = .93; hgt[m] = 0
    m = K == 10; col[m] = (.105, .060, .042); smo[m] = .12; hgt[m] = 0
    say('painted')
    # textures: normals = sculpt bake plus relief, both as slopes along u and v
    full = lambda v, d=0: (lambda A: (A.__setitem__(ok, v), A)[1])(np.full((S, S) + np.shape(v)[1:], d, 'f4')); Hm = fill(full(hgt)[..., None], ok)[..., 0]; mm = full(np.array((.2, .4, .22, .4, .5, .16, .16, .3, .42, 1, 1), 'f4')[K], 1)
    nb = B['nor'] * 2 - 1; good = B['nok'] & ok & (nb[..., 2] > .25); sx = np.where(good, nb[..., 0] / np.maximum(nb[..., 2], .25), 0); sy = np.where(good, nb[..., 1] / np.maximum(nb[..., 2], .25), 0)
    sx -= (np.roll(Hm, -1, 1) - np.roll(Hm, 1, 1)) / (2 * mm); sy -= (np.roll(Hm, -1, 0) - np.roll(Hm, 1, 0)) / (2 * mm); N = np.stack((sx, sy, np.ones_like(sx)), -1); N /= np.linalg.norm(N, axis=2, keepdims=True); N[~ok] = (0, 0, 1)
    aok = ok.reshape(2048, 2, 2048, 2).all((1, 3)); ao = np.repeat(np.repeat(fill(B['ao'][..., None], aok)[..., 0], 2, 0), 2, 1); ao = np.where(full((K == 10) * 1.) > 0, 1, ao); bare = full(np.where(K == 0, step(z, 30, 60) * (hw < .5), np.isin(K, (4, 9)))); ao = 1 - (1 - ao) * (1 - .5 * bare); shade = (1 - .38 * (1 - bare) * (1 - np.clip(ao * 1.15, 0, 1)))[..., None] ** np.array((.82, 1.0, 1.05)); skinny = full((~np.isin(K, (9, 10, 5, 6, 7)))[:, None] * 1.)
    base = full(col) * (shade * skinny + 1 - skinny); base, sm, aa, N = fill(base, ok), fill(full(smo)[..., None], ok), fill(ao[..., None], ok), fill(N, ok); say('filled')
    k = slice(S - 72, S), slice(S - 530, S - 478); base[k], sm[k], aa[k], N[k] = (.105, .060, .042), .12, 1, (0, 0, 1)                     # lashes sample one line here, too thin to bake
    np.savez(OUT + 'skin.npz', base=base.astype('f2'), smooth=sm[..., 0].astype('f2'), ao=aa[..., 0].astype('f2'), normal=N.astype('f2'), wool=full((K == 8) * 1.).astype('f2')); preview()
def preview(views=('face', 'front', 'three', 'side', 'back', 'eyes', 'mouth'), n=40):
    import studio; z = np.load(OUT + 'skin.npz'); png(OUT + 'p_base.png', z['base'].astype('f4')); png(OUT + 'p_normal.png', z['normal'].astype('f4') * .5 + .5, False); png(OUT + 'p_gloss.png', np.concatenate((np.zeros(z['base'].shape, 'f4'), z['smooth'][..., None].astype('f4')), 2), False)
    studio.setup(); L = np.load(OUT + 'low.npz'); d = np.load(OUT + 'game.npz'); b = mesh('body', blend(d['v']), d['tri'][~cut(d)], d['uv'], blend(d['n'])); wear(b, lit('b', OUT + 'old_Eydis.png', gloss=.3))
    if os.path.exists(OUT + 'EydisHair.obj'):
        h = lit('hair', OUT + 'EydisHair.png', OUT + 'EydisHair_normal.png', 1, .38)
        for f in ('EydisHair.obj', 'Strands/EydisHair.obj'): wear(obj(OUT + f), h)
    o = mesh('head', blend(world(L['v'])), L['t'], L['uv'], blend(L['n'])); wear(o, lit('skin', OUT + 'p_base.png', OUT + 'p_normal.png', 1, 1, OUT + 'p_gloss.png')); shoot(OUT + 'p', views, n, (900, 900)); say('shown')

if __name__ == '__main__':
    sys.modules['eydis'] = sys.modules['__main__']; globals()['stage_' + sys.argv[sys.argv.index('--') + 1]]()
