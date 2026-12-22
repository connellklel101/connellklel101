"""The coat: which way the hair lies, how long it is and what colour, from guides at landmarks; cards and strands that walk along the skin."""
import numpy as np
from concurrent.futures import ThreadPoolExecutor
from hound_sdf import *

class Guides:
    """Each guide: place, comb direction, length (m), lift (radians), cling (1 lies on the skin, 0 hangs free), grey share, reach (m)."""
    def __init__(s): s.r = []
    def add(s, p, d, L, lift=.2, cling=1., grey=.25, reach=.05): s.r.append((*p, *unit(d), L, lift, cling, grey, reach))
    def done(s): s.a = np.array(s.r, F); return s
    def __call__(s, p):
        def part(q):
            d2 = ((q[:, None, :]-s.a[None, :, :3])**2).sum(2)/(2*s.a[:, 10]**2); w = np.exp(d2.min(1, keepdims=True)-d2)*(1/s.a[:, 10]); w /= w.sum(1, keepdims=True); return w @ s.a[:, 3:10]
        p = p.astype(F); n = 40000
        with ThreadPoolExecutor(12) as ex: return np.concatenate(list(ex.map(part, [p[i:i+n] for i in range(0, len(p), n)])))

def combs(B, g):
    """Adders for guides in the head's (cm), the world's and the neck's frames; a guide off the middle is mirrored."""
    H = B['H']; N = B['neck']; sides = lambda q: (1, -1) if q else (1,)
    def h(q, d, L, lift=.2, cling=1., grey=.2, reach=.022):
        for s in sides(q[1]): g.add(H.p(q[0], q[1]*s, q[2]), H.dir(d[0], d[1]*s, d[2]), L, lift, cling, grey, reach)
    def b(x, f, z, d, L, lift=.2, cling=1., grey=.25, reach=.06):
        for s in sides(x): g.add(at(x*s, f, z), (d[0]*s, -d[1], d[2]), L, lift, cling, grey, reach)
    def n(q, d, L, lift=.24, cling=1., grey=.25, reach=.05):
        for s in sides(q[1]): g.add(N.w(q[0], q[1]*s, q[2]), np.array([d[0], d[1]*s, d[2]]) @ N.A, L, lift, cling, grey, reach)
    return h, b, n

def dog_guides(B):
    g = Guides(); h, b, n = combs(B, g)
    # Muzzle: short on the bridge, a moustache along the lips, a beard under the chin
    h((16.5, 1.6, .9), (-1, .3, .1), .007, .15); h((13, .9, 1.4), (-1, .5, .05), .012, .2); h((9, 1.1, 1.8), (-1, .6, .05), .017, .25); h((5, 1.1, 2.4), (-.9, .75, .1), .024, .35, .8)
    h((15.5, 2.3, -2.6), (-.75, .35, -.55), .024, .4, .7); h((12, 2.8, -2.6), (-.75, .3, -.6), .032, .4, .6); h((7.5, 3.1, -2.6), (-.8, .25, -.55), .036, .38, .6); h((3.5, 3.6, -2.8), (-.85, .2, -.5), .034, .3, .8)
    h((15, .9, -5.2), (-.35, .15, -1), .042, .9, .1, .3); h((11, 1.4, -6.1), (-.5, .12, -1), .052, .9, .1, .3); h((5, 1.8, -6.8), (-.65, .15, -.85), .05, .7, .2, .3); h((-1, 1.8, -7.4), (-.8, .15, -.6), .05, .5, .5)
    # Brows: stand forward over the eyes; short hair round the lids
    h((1.6, 2.9, 3.0), (.75, .5, .22), .034, .55, .35, .25, .009); h((.2, 4.2, 2.6), (.35, .9, .1), .028, .5, .4, .25, .009)
    h((3.0, 3.4, .2), (-.5, .7, -.4), .009, .15, reach=.012); h((.6, 5.0, -.6), (-.8, .3, -.5), .011, .15, reach=.012); h((-2.2, 5.1, .9), (-.95, .1, -.25), .014, .15, reach=.014)
    h((-2.5, 1.5, 4.8), (-1, .35, .1), .028, .3); h((-7, 1.8, 5.3), (-1, .4, 0), .032, .3); h((-12, 1.5, 4), (-1, .3, -.5), .04, .3, reach=.03)
    h((-6, 5.4, 1), (-.9, .2, -.4), .026, .25); h((-3.5, 5.3, -2.6), (-.8, .25, -.6), .036, .32); h((-7, 4.8, -4.5), (-.75, .25, -.7), .045, .32); h((-9, 0, -6), (-.7, 0, -.7), .05, .3)
    h((-4.0, 5.2, 3.6), (-1, .2, .25), .036, .3, .7, reach=.013); h((-5.2, 5.3, 4.2), (-1, .1, .2), .034, .3, .7, reach=.012)      # from the ear's front edge back over its opening
    e = B['p']['ear'][0]
    for i in range(len(e)-1):
        d = np.array(e[i+1])-np.array(e[i]); h(e[i], d, (.016, .018, .022, .026, .028)[i], .22, 1., (.35, .5, .6, .7, .75)[i], .013)
    # Neck and body
    n((.32, .02, .08), (-1, .3, 0), .045); n((.2, .025, .09), (-1, .35, -.1), .052, .17); n((.05, .03, .12), (-1, .35, -.1), .060, .17)
    n((.28, .065, 0), (-.85, .15, -.5), .05); n((.14, .085, -.02), (-.8, .15, -.6), .062, .26); n((.3, 0, -.08), (-.8, 0, -.6), .052, .3); n((.14, 0, -.12), (-.75, 0, -.65), .066, .34); n((.02, 0, -.16), (-.6, 0, -.8), .07, .34)
    b(.03, .14, .49, (.4, -1, -.15), .060, .15, grey=.35); b(.03, -.08, .485, (.42, -1, -.2), .054, .13, grey=.4); b(.03, -.28, .475, (.4, -1, -.2), .052, .13, grey=.4); b(.03, -.46, .43, (.35, -1, -.4), .054, .15, grey=.35)
    b(.12, -.05, .39, (.25, -.8, -.6), .062, grey=.3); b(.12, -.27, .40, (.25, -.8, -.6), .058, grey=.3); b(.15, -.08, .25, (.1, -.75, -.75), .066, .24, grey=.2); b(.13, -.10, .12, (0, -.75, -.7), .072, .3, .8, .2); b(.04, -.10, .04, (0, -.8, -.5), .06, .2)
    b(0, .325, .30, (0, .1, -1), .072, .34, .8, .1); b(.06, .32, .22, (.12, 0, -1), .062, .3, grey=.1); b(0, .26, .13, (0, -.35, -1), .066, .34, .7, .1)
    b(.115, .26, .33, (.12, -.4, -.9), .05, .22, grey=.2); b(.14, .23, .19, (.1, -.45, -.9), .044, .22, grey=.2, reach=.04); b(.13, .15, .16, (.12, -.75, -.6), .055, .3, .8, .2, .04); b(.145, .17, .07, (.25, -.9, -.2), .05, .35, .7, .3, .03)
    b(.135, .30, .10, (.25, 1, -.35), .027, .2, grey=.2, reach=.035); b(.13, .42, .08, (.25, 1, -.35), .022, .2, grey=.2, reach=.035); b(.10, .40, .045, (-.35, .75, -.3), .032, .35, .7, .3, .03)
    b(.123, .56, .078, (.1, 1, -.25), .017, .2, grey=.2, reach=.03); b(.122, .66, .07, (.03, 1, -.15), .013, .2, grey=.15, reach=.025); b(.122, .72, .045, (0, .8, -.6), .010, .22, grey=.2, reach=.018)
    b(.135, -.36, .33, (.2, -.75, -.7), .056, .22, grey=.25); b(.17, -.24, .24, (.15, -.7, -.75), .046, .22, grey=.2, reach=.045); b(.16, -.45, .2, (.12, -.7, -.75), .056, .26, grey=.25); b(.09, -.62, .27, (.2, -.6, -.9), .068, .32, .8, .2)
    b(.12, -.57, .15, (.15, -.7, -.7), .062, .32, .8, .3, .04); b(.185, -.36, .14, (.15, -.8, -.45), .04, .24, grey=.25, reach=.035); b(.185, -.47, .10, (.15, -.8, -.3), .036, .28, grey=.35, reach=.03); b(.185, -.54, .065, (.2, -.5, -.5), .028, .3, grey=.4, reach=.02)
    b(.195, -.43, .065, (.12, 1, -.2), .019, .2, grey=.25, reach=.025); b(.198, -.32, .062, (.1, 1, -.25), .015, .2, grey=.2, reach=.025); b(.2, -.23, .06, (.06, 1, -.35), .011, .2, grey=.15, reach=.02)
    T = B['tail']
    for i in range(len(T)-1):
        c = (T[i]+T[i+1])/2; g.add(c, T[i+1]-T[i]+(0, 0, -.012), (.06, .062, .058, .05, .046, .042, .036)[i], .3, .85, .35, .028)
    return g.done()

def walk(vol, G, root, n, L, lift, cling, steps, wild, seed, base=-.0015):
    """Lines of hair from root points: each step follows the comb along the skin and rises by the lift. Returns points, normals."""
    P = [root+n*base]; Nn = [n]; q = root.copy(); h0 = np.full(len(q), base); L = L[:, None]; twist = wild[:, None]; hang = np.array([0, 0, -1.])
    for i in range(steps):
        t = (i+1)/steps; g = G(q)[:, :3]; nn = vol.n(q); g = g+.30*np.stack([vnoise(q*26+k*31, seed+k) for k in range(3)], 1)
        g = g-nn*np.einsum('ij,ij->i', g, nn)[:, None]*cling[:, None]; g = g/np.maximum(np.linalg.norm(g, axis=1), 1e-6)[:, None]
        s = np.cross(nn, g); g = g*np.cos(twist)+s*np.sin(twist); g = g+hang*((1-cling)*.5*t)[:, None]; g /= np.linalg.norm(g, axis=1)[:, None]
        q = q+g*L/steps; d = vol.d(q); nn = vol.n(q); want = base+L[:, 0]*np.sin(lift)*t*(1.25-.35*t); free = d > want
        q = q+nn*np.where(free, (want-d)*cling, want-d)[:, None]; P.append(q); Nn.append(nn)
    return np.stack(P, 1), np.stack(Nn, 1)

def scatter(p, tri, density, seed):
    """Points on triangles; density (per m2) given at the vertices."""
    rng = np.random.default_rng(seed); a, b, c = p[tri[:, 0]], p[tri[:, 1]], p[tri[:, 2]]; ar = np.linalg.norm(np.cross(b-a, c-a), axis=1)/2*density[tri].mean(1)
    n = rng.poisson(ar); i = np.repeat(np.arange(len(tri)), n); r1 = np.sqrt(rng.random(len(i)))[:, None]; r2 = rng.random(len(i))[:, None]
    return a[i]*(1-r1)+b[i]*r1*(1-r2)+c[i]*r1*r2

def thin(p, r, seed):
    """Dart throwing: drop points closer than r (per point) to one already kept, so that roots never crowd or line up."""
    o = np.random.default_rng(seed).permutation(len(p)); cell = float(np.median(r)); grid = {}; keep = []
    for i in o:
        c = tuple(np.floor(p[i]/cell).astype(int)); k = int(np.ceil(r[i]/cell)); ok = True
        for x in range(-k, k+1):
            for y in range(-k, k+1):
                for z in range(-k, k+1):
                    for j in grid.get((c[0]+x, c[1]+y, c[2]+z), ()):
                        if ((p[i]-p[j])**2).sum() < r[i]**2: ok = False; break
                    if not ok: break
                if not ok: break
            if not ok: break
        if ok: grid.setdefault(c, []).append(i); keep.append(i)
    return np.array(keep)

def wolf_guides(B):
    """Winter coat: grey is the pattern, 0 cream, .5 fawn, 1 the dark saddle."""
    g = Guides(); h, b, n = combs(B, g)
    h((13, 1.2, 1.0), (-1, .3, .1), .006, .14, grey=.50); h((9, 1.2, 1.9), (-1, .4, .05), .009, .16, grey=.55); h((4.5, 1.4, 2.9), (-1, .5, .1), .013, .18, grey=.55); h((1, 1.2, 3.9), (-1, .4, .1), .020, .2, grey=.62)
    h((12.5, 2.4, -2.6), (-1, .2, -.35), .009, .2, grey=.08); h((8, 3.1, -2.3), (-1, .2, -.35), .012, .2, grey=.14); h((3.5, 3.8, -2.4), (-1, .25, -.4), .018, .22, grey=.12); h((7, 2.9, .4), (-1, .4, -.1), .010, .16, grey=.42)
    h((10, 1.2, -6.2), (-.9, .1, -.4), .011, .25, grey=.02); h((3, 1.5, -7.2), (-.9, .1, -.5), .024, .3, grey=.02); h((-4, 1.8, -8), (-.9, .1, -.6), .042, .34, grey=.05)
    h((2.6, 3.6, .6), (-.7, .6, -.2), .008, .15, grey=.35, reach=.011); h((.2, 4.2, 2.6), (-.7, .7, .35), .013, .25, grey=.10, reach=.010); h((-.4, 5.2, -.8), (-.95, .25, -.3), .014, .18, grey=.22, reach=.013)
    h((-3, 1.5, 5.3), (-1, .25, .1), .026, .22, grey=.72); h((-7, 1.6, 5.3), (-1, .2, 0), .032, .22, grey=.70); h((-11.5, 1.6, 4), (-1, .2, -.3), .042, .24, grey=.75, reach=.03)
    h((-3.5, 6.4, -2), (-.8, .6, -.35), .036, .42, grey=.10); h((-6.5, 6.4, -3.6), (-.7, .7, -.5), .056, .52, grey=.08); h((-7, 6.2, .5), (-.85, .6, -.2), .044, .42, grey=.45); h((-9, 5, -5.5), (-.8, .35, -.6), .055, .36, grey=.12)
    e = B['p']['ear'][0]
    for i in range(len(e)-1):
        d = np.array(e[i+1])-np.array(e[i]); h(e[i], d, (.018, .016, .014, .012, .010)[i], .2, 1., (.45, .55, .6, .7, .8)[i], .013)
        q = np.array(e[i])+(1.3, 1.0, 0); h(q, d+(0, -.3, 0), .016, .3, 1., .05, .008)                       # pale hair in the bowl
    n((.32, .02, .08), (-1, .25, 0), .050, .24, grey=.80); n((.2, .025, .09), (-1, .25, -.1), .066, .24, grey=.90); n((.05, .03, .12), (-1, .25, -.1), .076, .24, grey=.98)
    n((.28, .065, 0), (-.9, .25, -.45), .056, .3, grey=.40); n((.14, .085, -.02), (-.9, .2, -.5), .066, .28, grey=.55); n((.3, 0, -.08), (-.85, 0, -.5), .058, .34, grey=.06); n((.14, 0, -.12), (-.8, 0, -.6), .072, .36, grey=.12); n((.02, 0, -.16), (-.7, 0, -.7), .070, .34, grey=.18)
    b(.02, .20, .80, (.2, -1, -.05), .076, .22, grey=1.); b(.02, .02, .77, (.2, -1, -.05), .062, .17, grey=.95); b(.02, -.18, .775, (.2, -1, -.08), .056, .16, grey=.90); b(.02, -.36, .76, (.2, -1, -.25), .058, .18, grey=.92)
    b(.10, .14, .68, (.15, -.95, -.35), .062, .2, grey=.72); b(.10, -.05, .68, (.12, -.95, -.35), .054, .18, grey=.62); b(.09, -.24, .70, (.12, -.95, -.35), .050, .18, grey=.62)
    b(.10, .04, .55, (.08, -.92, -.45), .052, .19, grey=.40); b(.09, -.14, .56, (.08, -.92, -.45), .048, .19, grey=.36); b(.04, .10, .43, (0, -.95, -.25), .050, .24, grey=.08); b(.03, -.12, .49, (0, -.95, -.25), .048, .24, grey=.06)
    b(.09, .27, .62, (.12, -.7, -.7), .054, .22, grey=.55); b(.10, .30, .52, (.1, -.6, -.8), .042, .22, grey=.40, reach=.045); b(0, .37, .58, (0, -.2, -1), .066, .34, grey=.16); b(0, .30, .46, (0, -.6, -.8), .056, .3, grey=.10)
    b(.10, .20, .44, (.1, -.6, -.8), .030, .22, grey=.30, reach=.035); b(.085, .27, .34, (.05, .1, -1), .017, .18, grey=.28, reach=.035); b(.08, .22, .33, (0, -.5, -1), .028, .26, grey=.14, reach=.03); b(.08, .27, .20, (.03, .1, -1), .012, .16, grey=.18, reach=.035); b(.08, .32, .07, (0, .8, -.7), .010, .16, grey=.10, reach=.03)
    b(.10, -.28, .60, (.08, -.75, -.7), .046, .2, grey=.52); b(.10, -.22, .46, (.08, -.6, -.8), .032, .2, grey=.36, reach=.045); b(.06, -.42, .58, (.1, -.5, -.95), .056, .28, grey=.24, reach=.045); b(.05, -.38, .42, (0, -.4, -1), .036, .28, grey=.10, reach=.035)
    b(.09, -.29, .34, (.05, -.7, -.8), .020, .18, grey=.36, reach=.035); b(.09, -.42, .24, (.02, -.3, -1), .015, .18, grey=.32, reach=.03); b(.085, -.41, .13, (.02, .1, -1), .011, .16, grey=.18, reach=.03); b(.085, -.36, .04, (0, .85, -.6), .010, .16, grey=.10, reach=.03)
    T = B['tail']
    for i in range(len(T)-1):
        c = (T[i]+T[i+1])/2
        for k in (1, -1): g.add(c+at(0, -.02*k, .008*k), T[i+1]-T[i]+at(0, -.018*k, 0), (.058, .066, .070, .068, .058)[i], (.34, .40, .42, .42, .4)[i], .95, (.88, .78, .72, .88, 1.)[i] if k > 0 else (.4, .38, .45, .75, 1.)[i], .024)
    def zone(r):                                             # lengths and markings by place: short flat shingles on the barrel, long at the ruff, breeches and tail
        x, y, z = r[:3]; f = -y; L, lift, cling, grey = r[6:10]; tail = f < -.44 and abs(x) < .04
        if -.42 < f < .16 and z > .42: L = min(L*.84, .046); lift = min(lift, .10)
        if f > .16 and f < .5 and z > .72: L = min(L, .060); lift = .17 if f < .3 else .12                # a slight hackle at the shoulders
        if z < .43 and not tail: grey *= .30
        if tail: L *= 1.12
        return (*r[:6], L, lift, cling, grey, r[10])
    g.r = [zone(r) for r in g.r]
    return g.done()

GUIDES = {'dog': dog_guides, 'wolf': wolf_guides}
