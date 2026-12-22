"""The Sea-Wolf's lines, and a small mesh builder. Everything is in the OBJ's own space: x port, y up, z to the bow, metres
(Unity's OBJ importer mirrors x, so x here is minus x in the game). Blender point = (x, -z, y)."""
import bpy, sys, os, math
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hound_sdf import smooth_table
ROOT = 'C:/Users/conne/AppData/Local/Temp/claude/s/938216955856/scratchpad/remake/ship/'; FINAL = ROOT+'final/'; WORK = ROOT+'work/'

# ---------------------------------------------------------------- the lines of the hull
LAP, TH, N = .04, .030, 10                                       # overlap, plank thickness, strakes a side
_x, _y = np.array([.05, .52, 1.02, 1.38, 1.555, 1.615]), np.array([-.80, -.715, -.53, -.17, .22, .568])
_k = np.r_[0, np.cumsum(np.hypot(np.diff(_x), np.diff(_y)))]
def _dense(k, v): return smooth_table(k/k[-1], v, 400)
_g, _mx = _dense(_k, _x); _, _my = _dense(_k, _y)
RZ, RY = np.array([5.15, 5.80, 6.30, 6.68, 6.94, 7.10]), np.array([-.80, -.60, -.24, .22, .74, 1.30])   # the rabbet of stem and stern
_r = np.r_[0, np.cumsum(np.hypot(np.diff(RZ), np.diff(RY)))]
_h, _rz = _dense(_r, RZ); _, _ry = _dense(_r, RY)
GIRTH = _k[-1]; RABBET = _r[-1]
def rabbet(h): return np.interp(h, _h, _ry), np.interp(h, _h, _rz)
def surf(t, g):
    """Skin of the hull: t -1..1 stern to bow along a plank line, g 0..1 keel to sheer (port side)."""
    t, g = np.broadcast_arrays(np.asarray(t, float), np.asarray(g, float)); u = np.abs(t); q = np.clip(g, 0, 1)
    ry, rz = rabbet(q**.92); mx = np.interp(q, _g, _mx); my = np.interp(q, _g, _my)
    a = 3.2+3.0*q**.7; b = 1.55-.38*q; f = (1-u**a)**b
    x = .040+(mx-.040)*f; y = my+(ry-my)*u**(4.6+1.4*q**3)
    over = np.maximum(g-1, 0)*GIRTH                              # a little past the sheer: straight up
    return np.stack([x, y+over, t*rz], -1)
def normal(t, g, e=1e-3):
    a = surf(np.clip(t+e, -1, 1), g)-surf(np.clip(t-e, -1, 1), g); g2 = np.clip(g, e, 1-e); b = surf(t, g2+e)-surf(t, g2-e)
    n = np.cross(b, a); n /= np.maximum(np.linalg.norm(n, axis=-1, keepdims=True), 1e-9); return n
_T = np.linspace(-1, 1, 801); _G = np.linspace(0, 1, 161); _S = surf(_T[:, None], _G[None])
def half(z, y, inset=0.):
    """Half width inside the skin at a station z and height y."""
    z, y = np.broadcast_arrays(np.asarray(z, float), np.asarray(y, float)); out = np.zeros(z.shape)
    for i in np.ndindex(z.shape):
        xs = np.array([np.interp(z[i], _S[:, k, 2], _S[:, k, 0], 0, 0) for k in range(0, 161, 4)]); ys = np.array([np.interp(z[i], _S[:, k, 2], _S[:, k, 1]) for k in range(0, 161, 4)])
        ok = np.abs(z[i]) < np.abs(_S[-1, ::4, 2]); out[i] = np.interp(y[i], ys[ok], xs[ok], 0) if ok.sum() > 1 else 0
    return np.maximum(out-inset, 0)
def rail(z):
    """The sheer line at a station: x, y."""
    return np.interp(z, _S[:, -1, 2], _S[:, -1, 0]), np.interp(z, _S[:, -1, 2], _S[:, -1, 1])

GB = np.r_[0, np.cumsum([1.02, .97, 1.06, 1.03, .95, .98, .93, 1.02, 1.0, 1.04])]; GB /= GB[-1]       # plank widths: never equal
HALF = 7.75                                                      # metres of plank per row of the hull sheet, midships to stem
def plank(j): return GB[j]-(LAP/GIRTH if j else 0), GB[j+1]
def run(j, n=600):
    """t and metres from midships along strake j (its middle line)."""
    a, b = plank(j); t = np.linspace(0, 1, n); p = surf(t, (a+b)/2); return t, np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]
RIVET, RV = .18, .085                                            # rivet spacing; how far up the plank they sit

# ---------------------------------------------------------------- stem and stern posts: one swept timber each
def curve(pts, n):
    p = np.asarray(pts, float); k = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]
    o = np.stack([smooth_table(k, p[:, i], 3000)[1] for i in range(p.shape[1])], 1); d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(o[:, :2], axis=0), axis=1))]
    q = np.linspace(0, d[-1], n); return np.stack([np.interp(q, d, o[:, i]) for i in range(o.shape[1])], 1), q
# z (from midships), y, half depth, half width
_low = [(4.70, -.862, .062, .060), (5.15, -.835, .080, .062)]+[(float(z)+.03, float(y)-.02, d, w) for z, y, d, w in zip(RZ[1:5], RY[1:5], (.105, .115, .120, .120), (.066, .070, .074, .078))]
BOW = _low+[(7.17, 1.20, .125, .084), (7.23, 1.335, .1275, .0875)]
_curl = [(6.83+r*math.cos(q), 2.27+r*.98*math.sin(q), .100-.066*k, .064-.026*k) for k in np.linspace(0, 1, 40) for q, r in [(-.25+k*9.6, .455*(1-k)**.85+.055)]]
STERN = _low+[(7.17, 1.22, .118, .076), (7.27, 1.66, .108, .070)]+_curl[2:]
def post(which, n=240, m=28):
    """Surface points (n, m, 3) and (metres along, around 0..1). Around starts at the middle of the inboard face."""
    c, d = curve(BOW if which == 'bow' else STERN, n); T = np.gradient(c[:, :2], axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True); O = np.stack([T[:, 1], -T[:, 0]], 1)      # O points outboard
    a = np.linspace(0, 2*np.pi, m); ca, sa = -np.cos(a), np.sin(a); k = (np.abs(ca)**3.4+np.abs(sa)**3.4)**(-1/3.4); dd, ww = ca*k, sa*k
    ww = ww*(1-.30*np.clip(dd, 0, 1)**2)                          # finer at the cutwater
    p = c[:, None, :2]+O[:, None]*(dd[None]*c[:, 2:3])[..., None]; x = ww[None]*c[:, 3:4]; s = 1 if which == 'bow' else -1
    return np.stack([x, p[..., 1], s*p[..., 0]], -1), d, a/(2*np.pi)

# ---------------------------------------------------------------- the timber sheet: strips across V, 4 m of grain along U
STRIPS = [('deck0', .26), ('deck1', .26), ('deck2', .26), ('deck3', .26), ('deck4', .26), ('bench0', .30), ('bench1', .30), ('in0', .26), ('in1', .26), ('in2', .26),
          ('frame0', .15), ('frame1', .15), ('tar', .20), ('rail', .16), ('carved', .12), ('spar', .36), ('end', .13)]
_tot = sum(h for _, h in STRIPS); SHEET = 4.0; STRIP = {}; _v = 0
for _n, _w in STRIPS: STRIP[_n] = (_v/_tot, (_v+_w)/_tot, _w); _v += _w
def strip(name, across, along):
    """across 0..1 over the strip, along in metres."""
    a, b, _ = STRIP[name]; m = .0016; return np.stack(np.broadcast_arrays(np.asarray(along)/SHEET, a+m+(b-a-2*m)*np.asarray(across)), -1)

def braid(a, b, L=.21, w=.150):
    """Height 0..1 of a three-strand plait with double contour, a along (m), b across -1..1; background 0."""
    best = np.zeros_like(a); top = np.full_like(a, -9.)
    for k in range(3):
        q = 2*np.pi*(a/L+k/3); y = .66*np.sin(q); slope = .66*2*np.pi/L*np.cos(q)*.10; d = np.abs(b-y)/np.sqrt(1+slope**2); z = np.sin(2*q); inside = d < w*1.32
        prof = np.clip((w-d)/(w*.28), 0, 1); prof = prof*prof*(3-2*prof)-.42*np.exp(-((d-w*.52)/(w*.13))**2); val = np.where(d < w, .80+.20*z, 0)*prof
        take = inside & (z > top); best = np.where(take, val, best); top = np.where(take, z, top)
    return np.clip(best, 0, 1)

class Build:
    def __init__(s, name, slots): s.name = name; s.slots = slots; s.v = []; s.f = []; s.uv = []; s.m = []; s.n = 0; s.r = np.random.default_rng(abs(hash_(name)))
    def grid(s, P, UV, mat, flip=False, wrap=False):
        """P (n, m, 3), UV (n, m, 2). Faces wind so that (dn x dm) points out; wrap closes m (give the seam its own UV column)."""
        P = np.asarray(P, float); n, m = P.shape[:2]; i = np.arange(n*m).reshape(n, m)+s.n
        q = np.stack([i[:-1, :-1], i[1:, :-1], i[1:, 1:], i[:-1, 1:]], -1).reshape(-1, 4); j = q-s.n
        if flip: q = q[:, ::-1]; j = j[:, ::-1]
        s.v.append(P.reshape(-1, 3)); s.n += n*m; s.f.append(q); s.uv.append(np.asarray(UV, float).reshape(-1, 2)[j]); s.m.append(np.full(len(q), s.slots.index(mat)))
    def mirror(s, start):
        """Repeat every part added since `start` (len(s.v)) on the other side of the keel."""
        for k in range(start, len(s.v)):
            v = s.v[k]*(-1, 1, 1); base = sum(len(a) for a in s.v[:k]); s.f.append(s.f[k][:, ::-1]-base+s.n); s.uv.append(s.uv[k][:, ::-1]); s.m.append(s.m[k]); s.v.append(v); s.n += len(v)
    def tube(s, path, r, mat, name='spar', segs=10, caps=True, u0=None, flat=None, turns=1, uvscale=None, up=(0, 1, 0)):
        """Round (or flat=(a,b) elliptic) rod along path; r scalar or per point. uvscale: free UVs (rope) of metres per tile."""
        P = np.asarray(path, float); n = len(P); r = np.broadcast_to(np.asarray(r, float), (n,)); T = np.gradient(P, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True)
        A = np.zeros((n, 3)); a = np.cross(T[0], up); a = a if np.linalg.norm(a) > .05 else np.cross(T[0], (1, 0, .3)); a /= np.linalg.norm(a)
        for i in range(n): a = a-T[i]*(a@T[i]); a /= np.linalg.norm(a); A[i] = a
        B = np.cross(T, A); th = np.linspace(0, 2*math.pi, segs+1); fa, fb = flat or (1, 1)
        ring = P[:, None]+r[:, None, None]*(np.cos(th)[None, :, None]*fa*A[:, None]+np.sin(th)[None, :, None]*fb*B[:, None])
        d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]+(s.r.random()*4 if u0 is None else u0); c = th/(2*math.pi)
        uv = np.stack(np.broadcast_arrays(d[:, None]/uvscale, c[None]*turns), -1) if uvscale else strip(name, 1-np.abs(2*c[None]-1), d[:, None])      # mirrored round the back: no seam
        s.grid(ring, uv, mat, flip=True)
        if caps:
            for e, k in ((0, 1), (-1, 0)):
                R = np.stack([np.repeat(P[e][None], segs+1, 0), ring[e]]); w = strip('end', .5+.45*np.stack([np.zeros(segs+1), np.sin(th)]), 1+s.r.random()*2+.06*np.stack([np.zeros(segs+1), np.cos(th)])) if not uvscale else np.zeros((2, segs+1, 2))
                s.grid(R, w, mat, flip=bool(k))
    def bar(s, path, w, h, mat, name, side=(1, 0, 0), bevel=.008, u0=None, ends=True, across=(0, 1)):
        """A squared timber along path. side: direction of its width (one, or one per point); w, h may vary along it. The top face gets most of the strip."""
        P = np.asarray(path, float); n = len(P); w = np.broadcast_to(np.asarray(w, float), (n,)); h = np.broadcast_to(np.asarray(h, float), (n,)); T = np.gradient(P, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True)
        S = np.broadcast_to(np.asarray(side, float), (n, 3)); S = S-T*(S*T).sum(1, keepdims=True); S = S/np.linalg.norm(S, axis=1, keepdims=True); U = np.cross(S, T)
        b = np.minimum(bevel, np.minimum(w, h)*.35); d = np.r_[0, np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))]+(s.r.random()*4 if u0 is None else u0)
        # going round: top (+U), side (+S), bottom, side
        cs = [(-1, 1, 1, 0), (1, 1, -1, 0), (1, 1, 0, -1), (1, -1, 0, 1), (1, -1, -1, 0), (-1, -1, 1, 0), (-1, -1, 0, 1), (-1, 1, 0, -1), (-1, 1, 1, 0)]
        ring = np.stack([P+S*((x*w/2+i*b)[:, None])+U*((y*h/2+j*b)[:, None]) for x, y, i, j in cs], 1)
        for (i, j, a0, a1) in ((0, 1, 0, 1), (1, 2, .97, 1), (2, 3, .0, .5), (3, 4, .5, .53), (4, 5, 0, 1), (5, 6, 0, .03), (6, 7, .5, 1), (7, 8, 0, .03)):
            lo, hi = across; s.grid(ring[:, [i, j]], strip(name, lo+(hi-lo)*np.broadcast_to([a0, a1], (n, 2)), d[:, None]+(.0 if i in (0, 1, 7) else .37*i)), mat, flip=True)
        if ends:
            for e in (0, -1):
                r = ring[e, :8]; c = r.mean(0); o = np.array([w[e], h[e]]); k = np.array([[x, y] for x, y, _, _ in cs[:8]]+[[-1, 1]]); u = s.r.random()*3
                R = np.stack([np.repeat(c[None], 9, 0), ring[e]]); uv = strip('end', .5+.45*np.stack([np.zeros(9), k[:, 1]]), u+.5*np.stack([np.zeros(9), k[:, 0]*o[0]])); s.grid(R, uv, mat, flip=e == 0)
    def dome(s, at, n, r, mat, segs=6, high=.5, uv=(.5, .5)):
        """Many small round heads at once: at (k,3), n (k,3)."""
        at = np.asarray(at, float).reshape(-1, 3); n = np.broadcast_to(np.asarray(n, float), at.shape); n = n/np.linalg.norm(n, axis=1, keepdims=True); a = np.cross(n, (.31, .2, .93)); a /= np.linalg.norm(a, axis=1, keepdims=True); b = np.cross(n, a)
        th = np.arange(segs)*2*math.pi/segs; r = np.broadcast_to(np.asarray(r, float), (len(at),))[:, None, None]; c = (np.cos(th)[None, :, None]*a[:, None]+np.sin(th)[None, :, None]*b[:, None])
        V = np.concatenate([at[:, None]+c*r, at[:, None]+c*r*.62+n[:, None]*r*high*.8, (at+n*r[:, 0]*high)[:, None]], 1); K = V.shape[1]; i = np.arange(segs); j = (i+1) % segs
        quad = np.stack([i, j, j+segs, i+segs], 1); tri = np.stack([i+segs, j+segs, np.full(segs, 2*segs), np.full(segs, 2*segs)], 1); F = np.concatenate([quad, tri])
        off = (np.arange(len(at))*K)[:, None, None]+s.n; loc = np.stack([np.r_[np.cos(th), np.cos(th)*.6, 0], np.r_[np.sin(th), np.sin(th)*.6, 0]], 1)*.12+np.array(uv)
        f = (F[None]+off).reshape(-1, 4); s.v.append(V.reshape(-1, 3)); s.n += len(at)*K; s.f.append(f); s.uv.append(np.tile(loc[F], (len(at), 1, 1))); s.m.append(np.full(len(f), s.slots.index(mat)))
    def object(s, angle=38):
        V = np.concatenate(s.v); F = np.concatenate(s.f); U = np.concatenate(s.uv); M = np.concatenate(s.m); B = np.stack([V[:, 0], -V[:, 2], V[:, 1]], 1)
        me = bpy.data.meshes.new(s.name); faces = [tuple(f) if f[2] != f[3] else tuple(f[:3]) for f in F.tolist()]; me.from_pydata(B.tolist(), [], faces)
        uv = me.uv_layers.new(name='UVMap'); flat = np.concatenate([u if f[2] != f[3] else u[:3] for f, u in zip(F, U)]); uv.data.foreach_set('uv', flat.astype('f').ravel())
        for k in s.slots: me.materials.append(bpy.data.materials.get(k) or bpy.data.materials.new(k))
        me.polygons.foreach_set('material_index', M.astype('i')); me.validate()
        import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_area() < 1e-9], context='FACES'); bm.to_mesh(me); bm.free()
        me.shade_smooth(); me.set_sharp_from_angle(angle=math.radians(angle)); o = bpy.data.objects.new(s.name, me); bpy.context.scene.collection.objects.link(o); return o
def hash_(t):
    import zlib; return zlib.crc32(t.encode())
def tris(o): return sum(len(p.vertices)-2 for p in o.data.polygons)
def report(o):
    n = {}
    for p in o.data.polygons: k = o.data.materials[p.material_index].name; n[k] = n.get(k, 0)+len(p.vertices)-2
    print('MESH', o.name, sum(n.values()), n); assert len(n) == len(o.data.materials), 'an empty slot would shift the game\'s sub-meshes'
def export(o, name=None):
    co = np.empty(len(o.data.vertices)*3); o.data.vertices.foreach_get('co', co); assert np.isfinite(co).all(), o.name+' has NaN points'
    bpy.context.view_layer.update()
    for x in bpy.context.view_layer.objects: x.select_set(False)
    o.select_set(True)
    bpy.context.view_layer.objects.active = o
    bpy.ops.wm.obj_export(filepath=FINAL+(name or o.name)+'.obj', export_selected_objects=True, forward_axis='NEGATIVE_Z', up_axis='Y', export_triangulated_mesh=True, export_materials=True, export_material_groups=False, path_mode='STRIP', apply_modifiers=True)
    report(o)
def clear():
    bpy.ops.wm.read_factory_settings(use_empty=True)
if __name__ == '__main__':
    p = surf(np.array([0, .3, .6]), 1.); assert abs(p[0, 0]-1.615) < .01; assert half(0, 0) > 1.4 and half(6.9, 0) == 0
    n = normal(0., .9); assert n[0] > .9, n
    for z in (0, 2.07, 3.0, 3.92, 4.48, 4.9, 5.65, 6.5): print(z, 'rail', [round(float(v), 3) for v in rail(z)], 'deck half', round(float(half(z, 0.)), 3), 'bench half', round(float(half(z, .36)), 3))
    print('girth', GIRTH, 'rabbet', RABBET, 'strips', _tot)
