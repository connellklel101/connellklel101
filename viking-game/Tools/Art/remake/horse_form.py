"""Stage 1: outlines -> lofted parts -> OpenVDB distance fields -> soft unions -> one skin. Saves form.blend."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from horse_lib import *
import openvdb as vdb
VOX = .004; LO = np.array([-.04, -.06, -1.02]); HI = np.array([.44, 2.36, 1.62]); DIM = np.ceil((HI-LO)/VOX).astype(int)+1
start()

def field(v, q, t, band=.15):
    """Exact signed distance of a closed loft, as a dense array, over just its own box."""
    lo = np.maximum(np.floor((v.min(0)-band-LO)/VOX), 0).astype(int); hi = np.minimum(np.ceil((v.max(0)+band-LO)/VOX), DIM-1).astype(int)
    o = LO + lo*VOX; xf = vdb.createLinearTransform(voxelSize=VOX)
    g = vdb.FloatGrid.createLevelSetFromPolygons((v-o).astype('f'), triangles=t.astype('u4'), quads=q.astype('u4'), transform=xf, halfWidth=band/VOX)
    a = np.empty(hi-lo+1, 'f'); g.copyToArray(a, ijk=(0, 0, 0)); return a, lo, hi
F = np.full(DIM, 1., 'f')
def union(part, k):
    a, lo, hi = field(*part); s = tuple(slice(l, h+1) for l, h in zip(lo, hi)); b = F[s]
    h = np.maximum(k-abs(a-b), 0)/k; F[s] = np.minimum(a, b) - h*h*k*.25

# --- torso: z, top, bottom, half width, height of the widest line, squareness above and below
T = np.array([
 [-.860, 1.415, 1.080, .120, 1.25, 2.0, 2.0],
 [-.800, 1.490, .985, .225, 1.24, 2.0, 2.0],
 [-.700, 1.540, .930, .295, 1.22, 2.1, 2.0],
 [-.600, 1.570, .905, .330, 1.22, 2.1, 2.1],
 [-.500, 1.580, .885, .345, 1.21, 2.1, 2.1],
 [-.400, 1.567, .858, .342, 1.20, 2.1, 2.1],
 [-.300, 1.528, .826, .333, 1.18, 2.2, 2.1],
 [-.200, 1.500, .802, .331, 1.16, 2.3, 2.1],
 [-.100, 1.491, .787, .333, 1.15, 2.3, 2.1],
 [ .000, 1.489, .777, .334, 1.14, 2.3, 2.1],
 [ .100, 1.489, .772, .332, 1.14, 2.3, 2.1],
 [ .200, 1.489, .771, .323, 1.13, 2.2, 2.1],
 [ .300, 1.504, .776, .306, 1.12, 2.0, 2.1],
 [ .380, 1.566, .788, .284, 1.11, 1.8, 2.1],
 [ .460, 1.588, .812, .262, 1.11, 1.7, 2.1],
 [ .540, 1.570, .838, .248, 1.12, 1.7, 2.2],
 [ .620, 1.505, .880, .235, 1.13, 1.9, 2.2],
 [ .700, 1.400, .945, .205, 1.15, 2.0, 2.2],
 [ .760, 1.330, 1.020, .150, 1.16, 2.0, 2.0],
 [ .795, 1.250, 1.110, .070, 1.17, 2.0, 2.0]])
def torso():
    q = np.linspace(-.860, .795, 420); R = pchip(T[:, 0], T[:, 1:], q); out = []
    for z, (top, bot, w, c, eu, ed) in zip(q, R):
        s = section(w, w, top-c, c-bot, eu, ed); out.append(np.c_[s[:, 0], c+s[:, 1], np.full(128, z)])
    return loft(out)

# --- neck: crest and underline points, half width, where the widest line sits (0 = underline), squareness
K = np.array([# y,z crest       y,z under      w    at   up   down
 [1.460, .270, 1.000, .640, .225, .42, 1.8, 2.2],
 [1.575, .395, 1.110, .765, .226, .40, 1.7, 2.2],
 [1.680, .490, 1.240, .826, .206, .40, 1.7, 2.2],
 [1.795, .592, 1.365, .846, .180, .40, 1.75, 2.2],
 [1.898, .700, 1.485, .862, .155, .41, 1.8, 2.2],
 [1.984, .812, 1.595, .876, .134, .43, 1.85, 2.1],
 [2.046, .922, 1.700, .890, .116, .46, 1.9, 2.1],
 [2.070, 1.012, 1.795, .915, .102, .50, 2.0, 2.0],
 [2.062, 1.070, 1.880, .970, .090, .50, 2.0, 2.0]])
def neck():
    R = pchip(np.arange(len(K)), K, np.linspace(0, len(K)-1, 320)); out = []
    for cy, cz, uy, uz, w, at, eu, ed in R:
        a = np.array([uy, uz]); b = np.array([cy, cz]); L = np.linalg.norm(b-a); d = (b-a)/L; c = a+d*L*at
        s = section(w, w, L*(1-at), L*at, eu, ed); p = c+s[:, 1:]*d; out.append(np.c_[s[:, 0], p])
    return loft(out)

# --- head: s, top, bottom, half width, height of the widest line, squareness
H = np.array([[-.035, -.055, -.150, .050, -.100, 2.0, 2.0],
 [ .000, -.004, -.200, .080, -.085, 2.1, 2.0],
 [ .050,  .010, -.250, .096, -.075, 2.2, 2.0],
 [ .100,  .017, -.284, .105, -.068, 2.3, 1.9],
 [ .150,  .020, -.300, .111, -.066, 2.4, 1.9],
 [ .200,  .017, -.299, .113, -.066, 2.5, 1.9],
 [ .250,  .011, -.281, .107, -.070, 2.5, 1.9],
 [ .300,  .005, -.256, .096, -.075, 2.5, 2.0],
 [ .350,  .001, -.229, .084, -.078, 2.5, 2.1],
 [ .400, -.001, -.206, .0745, -.081, 2.4, 2.2],
 [ .450, -.001, -.189, .0675, -.083, 2.4, 2.3],
 [ .500,  .000, -.178, .0650, -.084, 2.4, 2.4],
 [ .550, -.004, -.173, .0670, -.084, 2.4, 2.4],
 [ .595, -.010, -.170, .0680, -.086, 2.4, 2.5],
 [ .628, -.022, -.164, .0610, -.092, 2.4, 2.4],
 [ .645, -.038, -.153, .0490, -.096, 2.3, 2.3],
 [ .655, -.056, -.141, .0400, -.100, 2.1, 2.1]])
def head():
    q = np.linspace(-.035, .655, 360); R = pchip(H[:, 0], H[:, 1:], q); out = []
    for s, (top, bot, w, c, eu, ed) in zip(q, R):
        k = section(w, w, top-c, c-bot, eu, ed); out.append(head_to(s, c+k[:, 1], k[:, 0]))
    return loft(out)

# --- legs on level planes: y, front z, back z, inner x, outer x, squareness
FORE = np.array([
 [1.300, .700, .420, .060, .235, 2.0],
 [1.200, .752, .395, .045, .272, 2.0],
 [1.120, .772, .375, .045, .290, 2.1],
 [1.030, .757, .368, .060, .292, 2.1],
 [ .950, .722, .362, .080, .290, 2.1],
 [ .890, .684, .374, .102, .281, 2.1],
 [ .840, .655, .402, .119, .273, 2.1],
 [ .780, .633, .434, .135, .260, 2.1],
 [ .720, .616, .455, .146, .254, 2.1],
 [ .660, .600, .474, .155, .249, 2.2],
 [ .620, .597, .477, .158, .250, 2.4],
 [ .585, .600, .468, .155, .254, 2.7],
 [ .550, .602, .463, .154, .255, 2.8],
 [ .515, .598, .472, .157, .252, 2.6],
 [ .475, .586, .484, .165, .243, 2.3],
 [ .430, .577, .490, .171, .237, 2.2],
 [ .350, .573, .492, .174, .234, 2.2],
 [ .270, .573, .488, .173, .235, 2.2],
 [ .215, .579, .477, .169, .239, 2.2],
 [ .170, .587, .467, .164, .244, 2.2],
 [ .140, .597, .474, .165, .243, 2.2],
 [ .110, .613, .503, .169, .239, 2.2],
 [ .080, .630, .520, .166, .242, 2.2],
 [ .050, .640, .525, .164, .244, 2.2]])
HIND = np.array([[1.480, -.480, -.740, .010, .200, 2.0],
 [1.400, -.415, -.812, .010, .275, 2.0],
 [1.300, -.375, -.866, .010, .322, 2.0],
 [1.200, -.350, -.890, .012, .346, 2.05],
 [1.100, -.335, -.892, .018, .355, 2.1],
 [1.010, -.330, -.878, .034, .349, 2.1],
 [ .940, -.336, -.858, .056, .335, 2.1],
 [ .880, -.350, -.834, .076, .317, 2.1],
 [ .820, -.383, -.808, .096, .299, 2.1],
 [ .760, -.429, -.783, .113, .283, 2.1],
 [ .700, -.476, -.762, .128, .268, 2.1],
 [ .640, -.521, -.748, .141, .257, 2.1],
 [ .590, -.554, -.752, .149, .251, 2.1],
 [ .550, -.574, -.777, .153, .249, 2.2],
 [ .515, -.587, -.788, .153, .252, 2.4],
 [ .470, -.596, -.775, .151, .256, 2.6],
 [ .420, -.603, -.752, .152, .255, 2.5],
 [ .370, -.613, -.733, .160, .246, 2.3],
 [ .330, -.622, -.721, .168, .239, 2.2],
 [ .270, -.627, -.716, .172, .235, 2.2],
 [ .215, -.622, -.726, .169, .239, 2.2],
 [ .170, -.612, -.739, .164, .244, 2.2],
 [ .140, -.601, -.732, .165, .243, 2.2],
 [ .110, -.585, -.700, .169, .239, 2.2],
 [ .080, -.567, -.680, .166, .242, 2.2],
 [ .050, -.557, -.674, .164, .244, 2.2]])
def leg(A):
    A = A.copy(); k = .11*np.exp(-((A[:, 0]-.33)/.13)**2); m = (A[:, 1:2]+A[:, 2:3])/2; A[:, 1:3] = m+(A[:, 1:3]-m)*(1+.7*k[:, None]); m = (A[:, 3:4]+A[:, 4:5])/2; A[:, 3:5] = m+(A[:, 3:5]-m)*(1+1.2*k[:, None])
    q = np.linspace(A[-1, 0], A[0, 0], 420); R = pchip(A[::-1, 0], A[::-1, 1:], q); out = []
    for y, (f, b, i, o, e) in zip(q, R):
        s = section((o-i)/2, (o-i)/2, (f-b)*.5, (f-b)*.5, e, e); out.append(np.c_[(i+o)/2+s[:, 0], np.full(128, y), (f+b)/2+s[:, 1]])
    return loft(out)
def hoof(front):
    """A trimmed hoof: sloped wall, straight toe, lower heels, flat sole. Its ring follows the coronet's slope."""
    toe, heel, x = (.628, .522, .204) if front else (-.570, -.676, .204); out = []
    for t in np.linspace(0, 1, 40):
        w = .048 + .016*t**.9; f = toe + .064*t; b = heel - .014*t + .008*(1-t)
        s = section(w, w*1.03, (f-b)*.56, (f-b)*.44, 2.15, 2.6); c = b+(f-b)*.44
        y = (.086 - .036*(1-(s[:, 1]+(f-b)*.44)/(f-b)))*(1-t) - .012*t
        out.append(np.c_[x+s[:, 0], y, c+s[:, 1]])
    return loft(out[::-1], 0)

def ear():
    """Just the solid outside; stage 2 hollows the front."""
    base, L, ax, fr, sd = ear_frame(); out = []; a = np.arange(128)*2*np.pi/128
    for t in np.linspace(-.12, 1, 160):
        w = ear_wide(t); d = np.interp(t, [-.12, 0, .2, .5, .8, 1], [.032, .031, .029, .023, .013, .003])
        out.append(base + ax*L*t - fr*ear_mid(t) + np.outer(np.cos(a)*w, sd) + np.outer(np.sin(a)*d, fr))
    return loft(out)

def dock():
    c = pchip([0, 1, 2, 3], [[1.43, -.74, .040], [1.43, -.83, .038], [1.385, -.895, .032], [1.295, -.918, .022]], np.linspace(0, 3, 60)); d = np.gradient(c[:, :2], axis=0); d /= np.linalg.norm(d, axis=1)[:, None]
    a = np.arange(128)*2*np.pi/128; return loft([np.c_[np.cos(a)*r, y+np.sin(a)*r*-dz, z+np.sin(a)*r*dy] for (y, z, r), (dy, dz) in zip(c, d)])

def orient(p):
    v, q, t = p; a, b, c = v[q[:, 0]], v[q[:, 1]], v[q[:, 2]]; vol = np.einsum('ij,ij->', np.cross(b-a, c-a), a - v.mean(0))
    return (v, q, t) if vol > 0 else (v, q[:, ::-1], t[:, ::-1])
import time; t0 = time.time()
union(orient(torso()), .01); union(orient(leg(HIND)), .075); union(orient(leg(FORE)), .085)
union(orient(dock()), .045); union(orient(neck()), .13); union(orient(head()), .035); union(orient(ear()), .022)
hf, hb = orient(hoof(True)), orient(hoof(False)); union(hf, .012); union(hb, .012)
# mirror about x = 0, so the skin is exactly even
i0 = int(round(-LO[0]/VOX)); half = F[i0:]; full = np.concatenate([half[:0:-1], half]); g = vdb.FloatGrid(1.); g.copyFromArray(np.clip(full, -.02, .02)); print('field', time.time()-t0)
pts, quads = g.convertToQuads(isovalue=0.)
v = pts*VOX + np.array([-(half.shape[0]-1)*VOX, LO[1], LO[2]])
ob = make('form', v, quads); e = edges(ob); keep = smooth(.05, .075, v[:, 1])[:, None]      # hooves stay crisp
for _ in range(14): v = v + keep*(blur(v, e, len(v), 1, .6)-v); v = v - keep*.63*(blur(v, e, len(v), 1, 1.)-v)*.98     # Taubin: smooth without shrinking
put(ob, v); print('skin', len(v), len(quads))
bpy.ops.wm.save_as_mainfile(filepath=OUT+'form.blend'); print('done', time.time()-t0)
