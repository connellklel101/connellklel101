"""Shared bits for the horse. Points are kept in the game's axes: x across, y up, z forward (metres)."""
import sys, os, bpy, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bk
from bk import *

OUT = 'C:/Users/conne/AppData/Local/Temp/claude/s/938216955856/scratchpad/remake/horse/'
ART = 'C:/Users/conne/Documents/WolfOfTwoBloods/viking-game/unity/Assets/_Wolf/Art/'

def pchip(x, y, q):
    """Monotone cubic through (x, y): no overshoot, so a table reads as the drawn outline."""
    x = np.asarray(x, float); y = np.asarray(y, float); y = y.reshape(len(x), -1)
    h = np.diff(x)[:, None]; d = np.diff(y, axis=0) / h; m = np.zeros_like(y)
    w1 = 2*h[1:] + h[:-1]; w2 = h[1:] + 2*h[:-1]
    with np.errstate(divide='ignore', invalid='ignore'):
        m[1:-1] = np.where(d[1:]*d[:-1] > 0, (w1+w2) / (w1/d[:-1] + w2/d[1:]), 0)
    m[0] = d[0]; m[-1] = d[-1]
    q = np.clip(np.asarray(q, float), x[0], x[-1]); i = np.clip(np.searchsorted(x, q, 'right')-1, 0, len(x)-2)
    t = ((q-x[i])/(x[i+1]-x[i]))[:, None]; H = h[i]
    return (2*t**3-3*t**2+1)*y[i] + (t**3-2*t**2+t)*H*m[i] + (3*t**2-2*t**3)*y[i+1] + (t**3-t**2)*H*m[i+1]

def smooth(a, b, x):
    t = np.clip((np.asarray(x, float)-a)/(b-a), 0, 1); return t*t*(3-2*t)

def loft(rings, dome=.55):
    """Closed skin over rings of equal length, with rounded ends."""
    def cap(r, inner):
        c = r.mean(0); d = c-inner.mean(0); d /= max(np.linalg.norm(d), 1e-9); k = dome*np.linalg.norm(r-c, axis=1).min()
        return [c+(r-c)*np.cos(a)+d*k*np.sin(a) for a in np.radians([18, 36, 54, 70, 82])]
    if dome: rings = cap(rings[0], rings[1])[::-1] + rings + cap(rings[-1], rings[-2])
    """rings: list of (n,3) arrays, same n. Closed, capped quads/tris."""
    k = len(rings); n = len(rings[0]); v = np.concatenate(rings + [rings[0].mean(0)[None], rings[-1].mean(0)[None]])
    i = np.arange(n); j = (i+1) % n; q = np.concatenate([np.c_[r*n+i, r*n+j, (r+1)*n+j, (r+1)*n+i] for r in range(k-1)])
    t = np.concatenate([np.c_[np.full(n, k*n), j, i], np.c_[np.full(n, k*n+1), (k-1)*n+i, (k-1)*n+j]])
    return v, q, t

def section(a_in, a_out, up, down, eu, ed, n=128):
    """Superellipse with its own size in each quarter. Returns (n,2): across, up."""
    t = np.arange(n)*2*np.pi/n; c, s = np.cos(t), np.sin(t)
    e = np.where(s > 0, eu, ed)
    return np.c_[np.where(c > 0, a_out, a_in)*np.sign(c)*abs(c)**(2/e), np.where(s > 0, up, down)*np.sign(s)*abs(s)**(2/e)]

# --- reading and writing meshes in game axes
def get(ob):
    me = ob.data; n = len(me.vertices); a = np.empty(n*3, 'f'); me.vertices.foreach_get('co', a); a = a.reshape(-1, 3).astype('f8')
    b = np.empty(n*3, 'f'); me.vertex_normals.foreach_get('vector', b); b = b.reshape(-1, 3).astype('f8')
    return np.c_[a[:, 0], a[:, 2], -a[:, 1]], np.c_[b[:, 0], b[:, 2], -b[:, 1]]
def put(ob, p):
    ob.data.vertices.foreach_set('co', np.c_[p[:, 0], -p[:, 2], p[:, 1]].astype('f').ravel()); ob.data.update()
def edges(ob):
    e = np.empty(len(ob.data.edges)*2, 'i'); ob.data.edges.foreach_get('vertices', e); return e.reshape(-1, 2)
def make(name, v, faces, smooth_shade=True):
    me = bpy.data.meshes.new(name); v = np.asarray(v, float)
    me.from_pydata(np.c_[v[:, 0], -v[:, 2], v[:, 1]], [], [tuple(map(int, f)) for f in faces]); me.update()
    ob = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(ob)
    if smooth_shade: me.shade_smooth()
    return ob
def store(ob, name, v):
    v = np.asarray(v); kind = 'FLOAT' if v.ndim == 1 else 'FLOAT_VECTOR'
    a = ob.data.attributes.get(name) or ob.data.attributes.new(name, kind, 'POINT')
    a.data.foreach_set('value' if v.ndim == 1 else 'vector', v.astype('f').ravel())
def load(ob, name):
    a = ob.data.attributes[name]; k = a.data_type == 'FLOAT_VECTOR'; v = np.empty(len(a.data)*(3 if k else 1), 'f')
    a.data.foreach_get('vector' if k else 'value', v); return v.reshape(-1, 3) if k else v
def blur(v, e, n, count=1, w=.5):
    d = np.maximum(np.bincount(e.ravel(), minlength=n), 1)
    for _ in range(count):
        if v.ndim == 1: s = np.bincount(e[:, 0], v[e[:, 1]], n) + np.bincount(e[:, 1], v[e[:, 0]], n); v = (1-w)*v + w*s/d
        else: v = np.stack([blur(v[:, k], e, n, 1, w) for k in range(v.shape[1])], 1)
    return v

def refine(ob, pick, rounds=4):
    """Split the picked quads in four; faces beside them become n-gons. pick(points) -> bool. Far lighter than OpenSubdiv."""
    me = ob.data; P, _ = get(ob); nf = len(me.polygons); tot = np.empty(nf, 'i'); me.polygons.foreach_get('loop_total', tot)
    lv = np.empty(len(me.loops), 'i'); me.loops.foreach_get('vertex_index', lv); le = np.empty(len(me.loops), 'i'); me.loops.foreach_get('edge_index', le)
    st = np.r_[0, np.cumsum(tot)[:-1]]; fc = np.add.reduceat(P[lv], st)/tot[:, None]; sel = (tot == 4) & pick(fc); ev = edges(ob)
    lf = np.repeat(np.arange(nf), tot); cut = np.zeros(len(ev), bool); cut[le[sel[lf]]] = True
    n = len(P); mid = np.full(len(ev), -1); mid[cut] = n+np.arange(cut.sum()); cen = np.full(nf, -1); cen[sel] = n+cut.sum()+np.arange(sel.sum())
    Q = np.concatenate([P, P[ev[cut]].mean(1), fc[sel]]); V = lv[st[sel][:, None]+np.arange(4)]; M = mid[le[st[sel][:, None]+np.arange(4)]]; c = cen[sel]
    new = np.concatenate([np.stack([V[:, k], M[:, k], c, M[:, k-1]], 1) for k in range(4)])
    # untouched faces, with any new midpoint put in after its edge's first corner
    keep = ~sel[lf]; a = np.stack([lv, mid[le]], 1)[keep]; f2 = lf[keep]; ok = a >= 0; cnt = np.bincount(np.repeat(f2, 2)[ok.ravel()], minlength=nf)[~sel]; loops = np.concatenate([a.ravel()[ok.ravel()], new.ravel()]); size = np.concatenate([cnt, np.full(len(new), 4)])
    m2 = bpy.data.meshes.new(ob.name); m2.vertices.add(len(Q)); m2.loops.add(len(loops)); m2.polygons.add(len(size))
    m2.loops.foreach_set('vertex_index', loops.astype('i')); m2.polygons.foreach_set('loop_start', np.r_[0, np.cumsum(size)[:-1]].astype('i')); m2.update(calc_edges=True)
    ob.data = m2; bpy.data.meshes.remove(me); m2.shade_smooth(); E = edges(ob); w = np.zeros(len(Q)); w[np.unique(new)] = 1; w = blur(w, E, len(Q), 2)[:, None]
    for _ in range(rounds): Q = Q+w*.6*(blur(Q, E, len(Q), 1, 1.)-Q); Q = Q-w*.62*(blur(Q, E, len(Q), 1, 1.)-Q)
    put(ob, Q); assert not m2.validate(), 'bad mesh'; return ob

def vnoise(p, seed=0):
    i = np.floor(p).astype(np.int64); f = p - i; f = f*f*f*(f*(f*6-15)+10)
    def h(dx, dy, dz):
        n = ((i[:, 0]+dx)*374761393 + (i[:, 1]+dy)*668265263 + (i[:, 2]+dz)*1440662683 + seed*974711) & 0xFFFFFFFF
        n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
        return ((n ^ (n >> 16)) & 0xFFFF) / 32767.5 - 1
    m = lambda a, b, t: a + (b-a)*t
    x, y, z = f.T
    return m(m(m(h(0,0,0), h(1,0,0), x), m(h(0,1,0), h(1,1,0), x), y), m(m(h(0,0,1), h(1,0,1), x), m(h(0,1,1), h(1,1,1), x), y), z)

# --- head frame: s runs from the poll to the muzzle, h stands off the forehead line
P0 = np.array([2.045, 1.065]); D = np.array([-.656, .755]); N = np.array([.755, .656]); SC = .945     # (y, z)
def head_to(s, h, x=0):
    s, h, x = np.broadcast_arrays(np.asarray(s, float), h, x); p = P0 + s[..., None]*SC*D + h[..., None]*N
    return np.stack([x, p[..., 0], p[..., 1]], -1)
def head_from(p):
    q = p[:, 1:] - P0; return q@D/SC, q@N
EYE = dict(s=.212, h=-.062, x=.098, r=.0295)
EYE_AT = head_to(EYE['s'], EYE['h'], EYE['x'])

EAR = dict(base=head_to(.024, -.022, .056), tip=np.array([.094, 2.206, 1.112]), front=np.array([.62, -.1, 1.]))
def ear_frame():
    b, t = EAR['base'], EAR['tip']; ax = t-b; L = np.linalg.norm(ax); ax = ax/L; f = EAR['front']-ax*(EAR['front']@ax); f /= np.linalg.norm(f)
    return b, L, ax, f, np.cross(ax, f)
def ear_mid(t): return .007*np.sin(np.pi*np.clip(t, 0, 1))                        # how far the middle bows back
def ear_wide(t): return np.interp(t, [-.12, 0, .12, .25, .4, .55, .7, .82, .92, .97, 1], [.027, .031, .036, .040, .0405, .036, .028, .0195, .011, .006, .002])

# --- the game's leg skinning, from Yule.BindHorse and Yule.Stride
JOINTS = {}
def rx(deg):
    a = np.radians(deg); c, s = np.cos(a), np.sin(a); return np.array([[1, 0, 0], [0, c, -s], [0, s, c]])       # Unity: +x turns z down
def stride_pose(p, phase, amount, trot, fade=False):
    hip = np.array([[(-.2 if i % 2 == 0 else .2), 1.14, (-.55 if i < 2 else .55)] for i in range(4)])
    q = p.copy(); y, z = p[:, 1], p[:, 2]; leg = np.where(z < 0, 0, 2) + np.where(p[:, 0] < 0, 0, 1)
    inv = lambda a, b, v: np.clip((v-a)/(b-a), 0, 1); ss = lambda t: t*t*(3-2*t)
    pos = {'root': p}; w = np.zeros((len(p), 3))                       # weight of leg, knee, ankle; the rest is the body
    foot = y < .26; mid = ~foot & (y < .68); top = y >= .68
    t = ss(inv(.24, .09, y)); w[foot, 2] = t[foot]; w[foot, 1] = 1-t[foot]
    t = ss(inv(.12, -.12, y - np.where(leg < 2, .437, .56))); w[mid, 1] = t[mid]; w[mid, 0] = 1-t[mid]
    t = ss(inv(1.17, .68, y)*np.clip((abs(z)-.19)*6, 0, 1)*(np.clip(abs(p[:, 0])*11, 0, 1) if fade else 1)); w[top, 0] = t[top]
    for i in range(4):
        front = i >= 2; x = -.21 if i % 2 == 0 else .21
        knee = np.array([x, .56 if front else .437, .535 if front else -.67]); ank = np.array([x, .155, .53 if front else -.666])
        t = phase + (i % 2)*np.pi + ((np.pi if trot else np.pi*.5) if front else 0)
        swing = max(0, -np.cos(t)); lift = swing*swing*amount; flex = (1 if front else -1)*(48 if trot else 29)*lift
        reach = (31 if trot else 14)*np.sin(t)*amount; upper = reach - flex*(.49 if front else .38)
        A = rx(upper); B = A@rx(flex); C = B@rx(14*lift-upper-flex); h = hip[i].copy()
        k2 = h + A@(knee-hip[i]); a2 = k2 + B@(ank-knee); dy = .155 + lift*(.19 if trot else .105) - a2[1]; up = np.array([0, dy, 0])
        m = leg == i; v = p[m]
        L = h + up + (v-hip[i])@A.T; K = k2 + up + (v-knee)@B.T; F = a2 + up + (v-ank)@C.T; ww = w[m]
        q[m] = L*ww[:, :1] + K*ww[:, 1:2] + F*ww[:, 2:] + v*(1-ww.sum(1))[:, None]
    return q

def coated(ob, folder=OUT):
    """The baked maps on the game mesh, roughly as URP will read them (_Finish: G occlusion, A smoothness x .69)."""
    import studio
    for i, k in enumerate(ob.data.materials):
        t = 'Kolfaxi'+{'Hide': 'Coat', 'Hooves': 'Horn', 'Muzzle': 'Muzzle'}[k.name.split('.')[0]]; m = studio.surface(k.name, folder+t+'.png', folder+t+'_Normal.png', strength=.94)
        n = m.node_tree; f = n.nodes.new('ShaderNodeTexImage'); f.image = bpy.data.images.load(folder+t+'_Finish.png', check_existing=True); f.image.colorspace_settings.name = 'Non-Color'; f.image.alpha_mode = 'CHANNEL_PACKED'
        r = n.nodes.new('ShaderNodeMath'); r.operation = 'MULTIPLY_ADD'; r.inputs[1].default_value = -.69; r.inputs[2].default_value = 1; n.links.new(f.outputs[1], r.inputs[0]); n.links.new(r.outputs[0], n.nodes['Principled BSDF'].inputs['Roughness']); ob.data.materials[i] = m

def haired(ob, folder=OUT):
    """Strand map on the hair, tinted per material: the look with the HouseFinish lines changed as reported."""
    import studio
    for i, k in enumerate(ob.data.materials):
        t = {'Coal': (.08, .054, .042), 'Umber': (.16, .108, .081), 'Amber': (.265, .18, .108)}[k.name.split('.')[0]]; ob.data.materials[i] = studio.surface(k.name, folder+'KolfaxiMane.png', folder+'KolfaxiMane_Normal.png', .75, colour=[(c/12.92 if c < .04045 else ((c+.055)/1.055)**2.4)*1.6 for c in t], strength=.45, alpha=True)
