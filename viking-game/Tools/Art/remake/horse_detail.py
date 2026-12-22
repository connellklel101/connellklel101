"""Stage 2: anatomy on the skin. Every mark is a stroke in side view (z, y), head view (s, h) or a local frame. Saves hi.blend."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from horse_lib import *
from mathutils.bvhtree import BVHTree
import time; t0 = time.time()
bpy.ops.wm.open_mainfile(filepath=OUT+'form.blend'); ob = bpy.data.objects['form']; ob.name = 'hi'
P, NO = get(ob); E = edges(ob); n = len(P)

def dist(q, pts, r, along=False):
    """Distance from 2D/3D points to a polyline whose radius may change along it, in radii."""
    pts = np.atleast_2d(np.asarray(pts, float)); r = np.broadcast_to(np.asarray(r, float), len(pts))
    if len(pts) == 1: e = np.linalg.norm(q-pts[0], axis=1)/r[0]; return (e, np.full(len(q), .5)) if along else e
    best = np.full(len(q), 9.); at = np.zeros(len(q)); m = len(pts)-1
    for i, (a, b, ra, rb) in enumerate(zip(pts[:-1], pts[1:], r[:-1], r[1:])):
        d = b-a; t = np.clip((q-a)@d/(d@d), 0, 1); e = np.linalg.norm(q-a-t[:, None]*d, axis=1)/(ra+(rb-ra)*t); k = e < best; best[k] = e[k]; at[k] = ((i+t)/m)[k]
    return (best, at) if along else best
SHAPE = {'soft': lambda d: np.where(d < 1, (1-d*d)**2, 0), 'sharp': lambda d: np.where(d < 1, (1-d)**2*(1+d*.6), 0)}
def spline(pts, k=7):
    pts = np.atleast_2d(np.asarray(pts, float)); return pts if len(pts) < 3 else pchip(np.arange(len(pts)), pts, np.linspace(0, len(pts)-1, (len(pts)-1)*k+1))
class Skin:
    """Collects strokes on a set of vertices, then moves them along the normal once."""
    def __init__(s, q, mask): s.q, s.m, s.d = q, mask, np.zeros(len(q))
    def __call__(s, pts, r, amp, shape='soft', ease=True):
        pts = spline(pts); r = np.max(r) if np.ndim(r) == 0 else pchip(np.arange(len(r)), r, np.linspace(0, len(r)-1, len(pts)))[:, 0]
        lo, hi = pts.min(0)-np.max(r), pts.max(0)+np.max(r); i = np.where(((s.q > lo) & (s.q < hi)).all(1) & (s.m > 0))[0]
        d, t = dist(s.q[i], pts, r, True); w = SHAPE[shape](d)
        if ease and len(pts) > 1: w = w*smooth(0, .3, t)*smooth(1, .7, t)*1.12
        s.d[i] += amp*w*s.m[i]
    def blob(s, c, rad, amp, turn=0):
        a = np.radians(turn); q = s.q-c; q = np.c_[q[:, 0]*np.cos(a)+q[:, 1]*np.sin(a), -q[:, 0]*np.sin(a)+q[:, 1]*np.cos(a)]/rad; d = np.linalg.norm(q, axis=1)
        s.d += amp*SHAPE['soft'](d)*s.m

# ---------------------------------------------------------------- body, on the 4 mm skin
side = np.sign(P[:, 0]); lat = NO[:, 0]*side
hs, hh = head_from(P); is_head = smooth(-.05, .02, hs)*smooth(-.36, -.31, hh)*(P[:, 2] > .86)
zy = P[:, [2, 1]]
out = Skin(zy, smooth(.08, .5, lat)*(1-is_head)); inn = Skin(zy, smooth(.08, .5, -lat)*(1-is_head)*(P[:, 1] < .9)*(abs(P[:, 0]) > .06))
S = out
# shoulder
S([(.42, 1.50), (.53, 1.36), (.665, 1.17)], [.03, .038, .034], .0060)                       # spine of the shoulder blade
S([(.49, 1.545), (.61, 1.44), (.715, 1.31), (.775, 1.19)], [.045, .044, .042, .03], -.0085)   # where the neck meets the shoulder
S.blob((.475, 1.115), (.105, .15), .015, 18)                                                # triceps
S([(.395, 1.40), (.375, 1.24), (.375, 1.08), (.398, .96)], [.035, .045, .042, .025], -.0095)   # behind the shoulder
S([(.685, 1.17), (.61, 1.075), (.535, .985), (.475, .92)], [.024, .034, .032, .02], -.0070) # under the triceps
S([(.425, 1.33), (.475, 1.235), (.56, 1.17)], .026, -.0045)
S([(.757, 1.135)], .085, .009); S([(.665, 1.06)], .07, .006)                                 # point of the shoulder, upper arm
S([(.395, .94)], .055, .0095)                                                                # elbow
S([(.612, .90), (.60, .80), (.585, .69)], [.036, .034, .018], .0075)                         # forearm extensor
S([(.462, .85), (.474, .75), (.486, .67)], [.026, .024, .014], .0055)                         # forearm flexor
big = out.d.copy(); out.d[:] = 0
for K in (out, inn):
    S = K
    S([(.538, .90), (.532, .78), (.524, .66)], [.014, .016, .012], -.0055)
    S([(.565, .60), (.572, .535)], .016, .0025); S([(.474, .57)], .019, .0065); S([(.512, .60), (.505, .55), (.51, .50)], .012, -.004)
    S([(.523, .50), (.520, .38), (.521, .235)], .0105, -.0048, 'sharp'); S([(.504, .48), (.501, .38), (.500, .25)], .008, -.0026, 'sharp')      # bone, ligament, tendon
    S([(.478, .17)], .018, .005); S([(.532, .172)], .024, .0035); S([(.505, .165), (.515, .13)], .010, -.0025)
    # hind leg
    S([(-.652, .76), (-.690, .665), (-.712, .585)], [.016, .026, .017], -.0065)                # hollow before the hamstring tendon
    S([(-.774, .535)], .022, .005); S([(-.722, .545), (-.708, .49)], .015, -.0048); S([(-.632, .475)], .024, .0045); S([(-.69, .435)], .020, .003)
    S([(-.673, .385), (-.671, .30), (-.671, .23)], .0105, -.0048, 'sharp'); S([(-.692, .37), (-.692, .25)], .008, -.0026, 'sharp')
    S([(-.728, .172)], .018, .005); S([(-.668, .172)], .024, .0035); S([(-.70, .165), (-.685, .13)], .010, -.0025)
fine = blur(out.d+inn.d, E, n, 8); out.d[:] = 0; S = out
# barrel
for i in range(9):
    z = .235-.066*i; k = 1-.35*abs(i-5)/5; S([(z, 1.33), (z-.03, 1.18), (z-.045, 1.04), (z-.02, .93)], .026, .0010*k)
S([(.33, .92), (.12, .885), (-.10, .905), (-.26, .99)], .035, -.0035)
S.blob((-.33, 1.30), (.12, .18), -.0065, -8)                                               # hollow of the flank
S([(-.335, .935), (-.285, .955), (-.235, 1.02)], [.05, .05, .04], .0075)            # fold from belly to stifle
S([(-.43, 1.43)], .11, .005); S([(-.375, 1.50), (-.20, 1.455)], .05, .003)                     # point of the hip
# quarters
S.blob((-.565, 1.375), (.15, .10), .009, -28)
S([(-.735, 1.475), (-.790, 1.33), (-.790, 1.17), (-.735, 1.0), (-.672, .87)], [.028, .042, .046, .040, .024], -.0095)
S([(-.455, 1.40), (-.505, 1.24), (-.49, 1.08), (-.435, .955)], [.03, .05, .05, .03], -.0040)
S([(-.60, 1.13), (-.615, .98), (-.60, .87)], .04, .0045); S([(-.385, .925)], .065, .009); S([(-.445, .885), (-.50, .80)], .022, -.0045)
S([(-.515, .80), (-.575, .69), (-.615, .60)], [.034, .028, .016], .0065); S([(-.60, .80), (-.65, .69)], .016, -.004)
# neck
S([(.945, 1.74), (.868, 1.62), (.840, 1.47), (.810, 1.33), (.755, 1.225)], [.022, .032, .036, .036, .028], -.0100)   # jugular groove
S([(.93, 1.86), (.80, 1.66), (.745, 1.45), (.70, 1.30)], [.03, .045, .05, .04], .0065)
S([(.93, 1.985), (.79, 1.86), (.665, 1.695), (.56, 1.56)], [.03, .038, .042, .03], -.0070)
S([(.98, 2.02), (.80, 1.93), (.64, 1.775), (.50, 1.62)], .042, .005)
D0 = big + out.d
# chest and quarters seen from the front and from behind
fr = Skin(P[:, [0, 1]], smooth(.2, .7, NO[:, 2])*(P[:, 2] > .5)*(1-is_head)); bk_ = Skin(P[:, [0, 1]], smooth(.15, .7, -NO[:, 2])*(P[:, 2] < -.6))
un = Skin(P[:, [0, 2]], smooth(.3, .8, -NO[:, 1])*(P[:, 1] > .7)*(P[:, 1] < 1.25))
fr([(0, 1.27), (0, 1.10), (0, .92)], [.03, .050, .04], -.0085)
for x in (-1, 1):
    fr([(x*.075, 1.08), (x*.09, .98)], .075, .006); fr([(x*.165, 1.18), (x*.155, 1.03), (x*.125, .92)], .022, -.008)
bk_([(0, 1.33), (0, 1.15), (0, .98)], [.018, .034, .05], -.034)
un([(0, .72), (0, .45)], .035, -.010); un([(0, .2), (0, -.2)], .04, .003)
D0 += fr.d + bk_.d + un.d
P = P + NO*(blur(D0*1.15, E, n, 70) + fine)[:, None]
# even, large unevenness so that it was not turned on a lathe
P += NO*(.0022*vnoise(P*[7, 7, 7]+3, 5)*smooth(.7, 1., P[:, 1])*(1-is_head))[:, None]

# ---------------------------------------------------------------- the saddle sits on this back
bpy.ops.wm.obj_import(filepath=ART+'Houses/KolfaxiSaddle.obj'); sd = bpy.context.selected_objects[0]
me = sd.data; sp = np.array([sd.matrix_world@v.co for v in me.vertices]); sp = np.c_[sp[:, 0], sp[:, 2], -sp[:, 1]]
bv = BVHTree.FromPolygons([tuple(x) for x in sp], [tuple(f.vertices) for f in me.polygons]); Z = np.linspace(-.48, .32, 81); A = np.radians(np.linspace(-14, 90, 53)); R = np.full((81, 53), np.nan)
for i, z in enumerate(Z):
    for j, a in enumerate(A):
        h = [bv.ray_cast(Vector((0, 1.15, z)), Vector((sx*np.cos(a), np.sin(a), 0)))[3] for sx in (1, -1)]; h = [x for x in h if x and x < .335+.13*max(0, np.sin(a))**2+.035]
        if h: R[i, j] = min(h)
print('blanket covers', np.isfinite(R).mean(), 'r', np.nanmin(R), np.nanmax(R)); bpy.data.objects.remove(sd); bpy.context.view_layer.update()
for _ in range(60):                                                                             # fill the gaps from their neighbours
    m = np.isnan(R)
    if not m.any(): break
    pad = np.pad(R, 1, constant_values=np.nan); near = np.stack([pad[2:, 1:-1], pad[:-2, 1:-1], pad[1:-1, 2:], pad[1:-1, :-2]]); c = np.isfinite(near).sum(0)
    R[m & (c > 0)] = (np.nansum(near, 0)/np.maximum(c, 1))[m & (c > 0)]
for _ in range(6): q = np.pad(R, 1, mode='edge'); R = np.minimum((q[2:, 1:-1]+q[:-2, 1:-1]+q[1:-1, 2:]+q[1:-1, :-2])/4, R+.002)
print('back line under the blanket', dict(zip(Z[::10].round(2), (1.15+R[::10, -1]).round(3))))
ang = np.arctan2(P[:, 1]-1.15, abs(P[:, 0])); rad = np.hypot(P[:, 0], P[:, 1]-1.15)
fi = np.clip((P[:, 2]-Z[0])/(Z[1]-Z[0]), 0, 79.999); fj = np.clip((ang-A[0])/(A[1]-A[0]), 0, 51.999); i, j = fi.astype(int), fj.astype(int); u, v = fi-i, fj-j
env = (R[i, j]*(1-u)*(1-v)+R[i+1, j]*u*(1-v)+R[i, j+1]*(1-u)*v+R[i+1, j+1]*u*v) - .0065
w = (P[:, 2] > -.48)*(P[:, 2] < .32)*(ang > np.radians(-13))*(abs(P[:, 0]) < .5); gap = env-rad
print('before the fit: body to blanket', np.percentile(gap[w > 0], [1, 25, 50, 75, 99]).round(4))
# move the whole barrel by a smooth map of the gap, fading out far beyond the blanket so that no step shows
GZ = np.linspace(-.48, .32, 21); GA = np.radians(np.linspace(-12, 90, 13)); ok = (w > 0) & (abs(gap) < .05)
ia = np.clip(np.rint((P[ok, 2]-GZ[0])/(GZ[1]-GZ[0])), 0, 20).astype(int)*13 + np.clip(np.rint((ang[ok]-GA[0])/(GA[1]-GA[0])), 0, 12).astype(int)
G = (np.bincount(ia, gap[ok], 273)/np.maximum(np.bincount(ia, minlength=273), 1)).reshape(21, 13)
for _ in range(5): q = np.pad(G, 1, mode='edge'); G = .4*G+.15*(q[2:, 1:-1]+q[:-2, 1:-1]+q[1:-1, 2:]+q[1:-1, :-2])
fi = np.clip((P[:, 2]-GZ[0])/(GZ[1]-GZ[0]), 0, 19.999); fj = np.clip((ang-GA[0])/(GA[1]-GA[0]), 0, 11.999); i, j = fi.astype(int), fj.astype(int); u, v = fi-i, fj-j
move = (G[i, j]*(1-u)*(1-v)+G[i+1, j]*u*(1-v)+G[i, j+1]*(1-u)*v+G[i+1, j+1]*u*v)*smooth(-.80, -.46, P[:, 2])*smooth(.52-.13*smooth(.6, 1.2, ang), .30, P[:, 2])*smooth(np.radians(-75), np.radians(-10), ang)*(abs(P[:, 0]) < .5)
print('smooth fit moves', move.min().round(4), move.max().round(4))
over = np.maximum(rad+move-env, 0)*w; move -= blur(over, E, n, 6)*1.05                                       # tuck in what still pokes through the cloth
k = 1+move/np.maximum(rad, .05); P[:, 0] *= k; P[:, 1] = 1.15+(P[:, 1]-1.15)*k
# hooves: a clean wall and a flat trimmed sole
hf = P[:, 1] < .06
for _ in range(10): B = blur(P, E, n, 1, 1.); P[hf] += .5*(B-P)[hf]*[1, 0, 1]
P[:, 1] += (-.012-P[:, 1])*smooth(-.003, -.009, P[:, 1])
put(ob, P)

# ---------------------------------------------------------------- 2 mm skin, then the head
def on_head(p): s, h = head_from(p); return (s > -.07) & (h > -.35) & (p[:, 2] > .86)
refine(ob, on_head)
P, NO = get(ob); E = edges(ob); n = len(P); print('2 mm skin', n, time.time()-t0)
hs, hh = head_from(P); side = np.sign(P[:, 0]); lat = NO[:, 0]*side
near = (hs > -.06) & (hh > -.36) & (P[:, 2] > .8); sh = np.c_[hs, hh]
H = Skin(sh, near*smooth(.12, .5, lat)); C = Skin(sh, near*smooth(.1, .5, abs(NO[:, 0])))
H([(.238, -.112), (.31, -.120), (.395, -.118)], [.015, .016, .012], .0080)                        # facial crest
H([(.262, -.152), (.33, -.150), (.42, -.140)], .030, -.0030)
H.blob((.145, -.205), (.098, .088), .0085); H([(.236, -.150), (.250, -.205), (.236, -.262)], .015, -.0070)   # jowl and the groove before it
H([(.03, -.235), (.09, -.285), (.17, -.296), (.25, -.270), (.33, -.225)], .014, .0035)                                # rim of the jaw
H.blob((.138, -.026), (.046, .030), -.0065, 8)                                                                       # hollow above the eye
H([(.178, -.058), (.115, -.070), (.05, -.066)], .020, .0055); H([(.165, -.032), (.205, -.022), (.245, -.040)], .014, .0075)  # cheek arch, brow
H([(.285, -.028), (.38, -.026), (.47, -.030)], .012, .0028); H([(.285, -.070), (.37, -.072), (.485, -.068)], [.022, .027, .022], -.0042)   # nasal bone and the dip beside it
H([(.51, -.040), (.545, -.050)], .02, -.0022); H([(.06, -.10), (.075, -.17)], .03, -.0025)
P += NO*blur(H.d*1.2, E, n, 45)[:, None]

Hv = Skin(sh, near*smooth(.12, .5, lat))                                                              # face veins
Hv([(.262, -.225), (.295, -.185), (.312, -.145), (.350, -.125), (.42, -.108), (.47, -.085)], .0055, .0017); Hv([(.312, -.145), (.300, -.105), (.275, -.080)], .0045, .0012); Hv([(.350, -.125), (.40, -.135), (.45, -.125)], .0045, .0012)
P += NO*blur(Hv.d, E, n, 3)[:, None]

def frame(c, w, up):
    """Local axes at c: w outward, v up, u across. Returns coordinates of every vertex for the +x side."""
    w = np.array(w, float); w /= np.linalg.norm(w); v = np.array(up, float); v -= w*(v@w); v /= np.linalg.norm(v); return np.stack([np.cross(v, w), v, w])
def mirrored(f):
    for sg in (1, -1):
        q = P*[sg, 1, 1]; i = f(q, NO*[sg, 1, 1])
        if i is not None: P[i[0]] = i[1]*[sg, 1, 1]

def finest(p):
    q = p*np.c_[np.sign(p[:, 0]), np.ones((len(p), 2))]; s, h = head_from(p); return (np.linalg.norm(q-EYE_AT, axis=1) < .062) | ((s > .485) & (h > -.205))
put(ob, P); refine(ob, finest); P, NO = get(ob); E = edges(ob); n = len(P); hs, hh = head_from(P); side = np.sign(P[:, 0]); lat = NO[:, 0]*side; sh = np.c_[hs, hh]; print('finest', n)
# mouth, chin and lips (both sides at once, in head view)
P0_ = P.copy(); put(ob, P); _, NO = get(ob); hs, hh = head_from(P); sh = np.c_[hs, hh]; near = (hs > .40)
L = Skin(sh, near*np.ones(n)); MOUTH = [(.700, -.127), (.640, -.1285), (.600, -.1330), (.560, -.1345), (.525, -.1300), (.512, -.1275)]
low = Skin(sh, near*smooth(-.128, -.138, hh)); up = Skin(sh, near*smooth(-.136, -.128, hh))
low([(.66, -.158), (.60, -.170), (.575, -.170)], .034, .008); low([(.535, -.178), (.525, -.170)], .026, -.0045)        # chin, and the groove behind it
up([(.655, -.10), (.60, -.112), (.55, -.115)], .024, .003); L([(.505, -.120), (.495, -.135)], .012, .0035)             # upper lip, pad at the corner
P += NO*blur(L.d+low.d+up.d, E, n, 60)[:, None]; put(ob, P); _, NO = get(ob)
L = Skin(sh, near*np.ones(n)); L(MOUTH, [.0085, .0085, .0080, .0075, .0065, .003], -.0105, 'sharp'); L([(.700, -.119), (.60, -.1245), (.52, -.122)], .007, .0016)
P += NO*L.d[:, None]; put(ob, P); _, NO = get(ob)

# nostril: a comma, open forward and out, with a raised outer rim
def skin_at(s, h):
    i = np.where((abs(sh[:, 0]-s) < .006) & (abs(sh[:, 1]-h) < .006) & (P[:, 0] > 0))[0]; j = i[np.argmax(P[i, 0])]; return P[j], NO[j]
c, nn = skin_at(.592, -.071); FN = frame(c, nn*.6+np.array([.55, .0, .45]), head_to(0, 1)-head_to(0, 0)); print('nostril at', c.round(3))
def nostril(q, no):
    d = (q-c)@FN.T; i = np.where((np.linalg.norm(d[:, :2], axis=1) < .05) & (abs(d[:, 2]) < .045))[0]; d = d[i]; uv = d[:, :2]
    line = spline([(-.006, .026), (.0065, .017), (.0085, .002), (.0015, -.013), (-.008, -.019)]); sg = 1 if FN[0]@np.array([0, D[0], D[1]]) > 0 else -1; line = line*[sg, 1]
    rr = pchip(np.arange(5), [.0040, .0085, .0110, .0102, .0055], np.linspace(0, 4, len(line)))[:, 0]; e = dist(uv, line, rr)
    rim = np.exp(-((e-1.7)/.62)**2)*.0048*(1+.5*np.clip(-uv[:, 0]*sg/.012, -1, 1)); pit = -.024*(1-smooth(.35, 1.12, e))
    q2 = q[i] + FN[2]*(rim+pit)[:, None] + (FN[0]*(-sg*.004)+FN[1]*.003)*(1-smooth(.2, 1.1, e))[:, None]; return i, q2
mirrored(nostril)

# eye: skin drawn over the ball, an almond cut to the ball, thick lids and two folds
c = EYE_AT; FE = frame(c, (.90, .10, .36), head_to(-.14, 1)-head_to(0, 0)); R0 = EYE['r']; fwd = np.sign(FE[0]@np.array([0, D[0], D[1]]))
def almond(u, v):
    """Signed distance-like value: below 0 inside the opening. u runs toward the nose."""
    a = .0278; t = np.clip(u/a, -1, 1); skew = np.clip(t*.9+.1, -1, 1)
    top = .0170*(1-abs(skew-.12*(1-t*t))**2.3)**.75*(abs(t) < 1); bot = -.0118*(1-abs(t)**2.0)**.85
    e = np.where(v > 0, v-top, bot-v); return np.where(abs(u) > a, np.hypot(np.maximum(abs(u)-a, 0), v), e), top, bot
def eye(q, no):
    d = (q-c)@FE.T; rho = np.hypot(d[:, 0], d[:, 1]); i = np.where((rho < .075) & (d[:, 2] > -.02) & (no@FE[2] > -.2))[0]; d = d[i]; rho = rho[i]; u, v = d[:, 0]*fwd, d[:, 1]
    lid = np.sqrt(np.maximum((R0+.0042)**2-rho**2, 0)) - .5*np.maximum(rho-.022, 0)**1.15; k = .010; w0 = d[:, 2]
    h = np.clip(k-abs(w0-lid), 0, None)/k; w1 = np.maximum(w0, lid)+h*h*k*.25; w1 = np.where(rho < .045, w1, w0+(w1-w0)*smooth(.075, .045, rho))
    e, _, _ = almond(u, v+.0015*np.sin(u*90))
    above = smooth(-.006, .006, v); inner = smooth(.034, .018, abs(u))
    w1 += .0014*np.exp(-((e-.0030)/.0026)**2)                                                      # rounded lid edge
    w1 -= (.0006+.0013*above)*inner*np.exp(-((e-.0095)/.0021)**2); w1 += .0010*above*inner*np.exp(-((e-.0130)/.0026)**2)
    w1 -= (.0005+.0008*above)*inner*np.exp(-((e-.0180)/.0028)**2)
    ball = np.sqrt(np.maximum((R0-.0065)**2-rho**2, 0)); t = smooth(.0012, -.0016, e); w1 = w1*(1-t)+np.minimum(w1, ball)*t
    w1 -= .004*np.exp(-(((u-.030)/.006)**2+((v+.003)/.004)**2))                                      # tear duct corner
    return i, c + np.c_[d[:, :2], w1]@FE
mirrored(eye)

# ear: hollow the front, leave a thin edge that rolls in at the base
b, Le, ax, f, sdv = ear_frame()
def ear(q, no):
    d = q-b; t = d@ax/Le; i = np.where((t > -.02) & (t < 1.03) & (np.linalg.norm(d-np.outer(d@ax, ax), axis=1) < .06))[0]; d = d[i]; t = t[i]
    a = (d@sdv)/np.maximum(ear_wide(t), .002); z = d@f + ear_mid(t); face = smooth(-.15, .35, no[i]@f)*smooth(.0, .36, t)*smooth(1.0, .9, t)
    back = -np.interp(t, [-.12, 0, .2, .5, .8, 1], [.032, .031, .029, .023, .013, .003])*np.sqrt(np.clip(1-a*a, 0, 1)); z2 = back+.0052+.004*(1-smooth(.05, .3, t))
    return i, q[i] + np.outer((np.minimum(z2, z)-z)*face*smooth(1.0, .86, abs(a)), f)
mirrored(ear)
# a thumb-wide dip down the middle of the upper lip
i = (hs > .60) & (abs(P[:, 0]) < .012); P[i] -= NO[i]*(.0014*np.exp(-(P[i, 0]/.005)**2)*smooth(.60, .635, hs[i])*smooth(-.125, -.115, hh[i]))[:, None]
put(ob, P); P, NO = get(ob); hd = smooth(.0, .05, hs)*(P[:, 2] > .85)
for _ in range(2): P = P+.4*hd[:, None]*(blur(P, E, n, 1, 1.)-P)*(1-.7*smooth(.05, .03, np.linalg.norm(P*[1, 1, 1]-EYE_AT*np.c_[side, np.ones(n), np.ones(n)], axis=1)))[:, None]
put(ob, P)
np.savez(OUT+'frames.npz', FE=FE, eye=c, fwd=fwd, FN=FN)
bpy.ops.wm.save_as_mainfile(filepath=OUT+'hi.blend'); print('done', time.time()-t0)
