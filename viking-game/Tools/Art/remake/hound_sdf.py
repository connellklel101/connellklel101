"""A small numpy modeller: signed-distance parts with soft joins, evaluated on a grid (meshed by OpenVDB) or at points.
World is Blender's: x to the side, -y forward, z up, metres. A part is a function (X, Y, Z) -> distance."""
import numpy as np
from concurrent.futures import ThreadPoolExecutor
F = np.float32

def V(*a): return np.array(a, dtype=float)
def unit(v): v = np.asarray(v, float); return v / np.linalg.norm(v)
def at(x, f, z): return V(x, -f, z)                          # f: metres forward
def ease(q): q = np.clip(q, 0, 1); return q * q * (3 - 2 * q)

def vnoise(p, seed=0):
    """Smooth value noise, about -1..1. p: (n,3) in cells."""
    i = np.floor(p).astype(np.int64); f = (p - i).astype(F); f = f*f*f*(f*(f*6-15)+10)
    def h(dx, dy, dz):
        n = ((i[:, 0]+dx)*374761393 + (i[:, 1]+dy)*668265263 + (i[:, 2]+dz)*1440662683 + seed*974711) & 0xFFFFFFFF
        n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
        return (((n ^ (n >> 16)) & 0xFFFF) / 32767.5 - 1).astype(F)
    m = lambda a, b, t: a + (b-a)*t
    x, y, z = f.T
    return m(m(m(h(0,0,0),h(1,0,0),x), m(h(0,1,0),h(1,1,0),x), y), m(m(h(0,0,1),h(1,0,1),x), m(h(0,1,1),h(1,1,1),x), y), z)

def fbm(p, octaves=4, gain=.5, seed=0):
    return sum(vnoise(p*2.03**o + 17.3*o, seed+o)*gain**o for o in range(octaves)) / sum(gain**o for o in range(octaves))

class Frame:
    """origin + axes (rows). to(P) gives local coordinates, w(u,v,w) world points."""
    def __init__(s, o, u, up=(0, 0, 1)):
        s.o = np.asarray(o, float); u = unit(u); side = unit(np.cross(u, up)); s.A = np.array([u, side, np.cross(side, u)])
    def to(s, P): return [sum((P[k]-s.o[k]).astype(F)*F(s.A[i, k]) for k in range(3)) for i in range(3)]
    def w(s, *q): return s.o + np.asarray(q, float) @ s.A

def ell(c, r, A=np.eye(3)):
    c = np.asarray(c, float); r = np.asarray(r, float); fr = Frame.__new__(Frame); fr.o = c; fr.A = np.asarray(A, float)
    def f(P):
        q = fr.to(P); a = sum((q[i]/F(r[i]))**2 for i in range(3)); b = sum((q[i]/F(r[i]**2))**2 for i in range(3))
        a = np.sqrt(a); return a*(a-1)/np.maximum(np.sqrt(b), 1e-6)
    e = np.sqrt(((np.asarray(A)*r[:, None])**2).sum(0)); return f, c-e, c+e

def cap(a, b, ra, rb, flat=None):
    """Round cone from a to b. flat=(axis, share): squash across that axis."""
    a = np.asarray(a, float); b = np.asarray(b, float); ab = b-a; L = ab @ ab
    if flat is not None: n = unit(flat[0]); s = 1/flat[1]-1
    def f(P):
        p = [(P[k]-a[k]).astype(F) for k in range(3)]; t = np.clip(sum(p[k]*F(ab[k]/L) for k in range(3)), 0, 1)
        q = [p[k]-t*F(ab[k]) for k in range(3)]; g = 1
        if flat is not None:
            m = sum(q[k]*F(n[k]) for k in range(3)); q = [q[k]+m*F(n[k]*s) for k in range(3)]; g = F(flat[1]**.5)
        return (np.sqrt(sum(x*x for x in q)) - (F(ra)+t*F(rb-ra)))*g
    r = max(ra, rb); return f, np.minimum(a, b)-r, np.maximum(a, b)+r

def chain(pts, radii, flat=None): return [cap(pts[i], pts[i+1], radii[i], radii[i+1], flat) for i in range(len(pts)-1)]

def smooth_table(x, y, n=200):
    """Monotone-ish cubic through the stations, sampled densely."""
    x = np.asarray(x, float); y = np.asarray(y, float); q = np.linspace(x[0], x[-1], n); d = np.diff(y)/np.diff(x)
    m = np.r_[d[0], np.where(d[1:]*d[:-1] > 0, 2*d[1:]*d[:-1]/np.where(abs(d[1:]+d[:-1]) < 1e-9, 1, d[1:]+d[:-1]), 0), d[-1]]
    i = np.clip(np.searchsorted(x, q, 'right')-1, 0, len(x)-2); h = x[i+1]-x[i]; t = (q-x[i])/h
    return q, (2*t**3-3*t*t+1)*y[i]+(t**3-2*t*t+t)*h*m[i]+(-2*t**3+3*t*t)*y[i+1]+(t**3-t*t)*h*m[i+1]

def loft(fr, u, top, mid, bot, hw, n=2.2):
    """Bilateral body along fr's first axis: cross sections with a top, widest height, bottom and half width."""
    q, T = smooth_table(u, top); M, B, W = (smooth_table(u, t)[1] for t in (mid, bot, hw)); q = q.astype(F)
    def f(P):
        a, s, w = fr.to(P); sh = np.broadcast_shapes(a.shape, s.shape, w.shape); ii = lambda t: np.interp(a, q, t).astype(F)
        m = ii(M); h = np.where(w > m, ii(T)-m, m-ii(B)); hh = ii(W)
        y = np.abs(s)/hh; z = np.abs(w-m)/np.maximum(h, 1e-4); k = (y**F(n)+z**F(n))**F(1/n); k = np.maximum(k, 1e-3)
        g = np.sqrt(((y/k)**F(n-1)/hh)**2+((z/k)**F(n-1)/np.maximum(h, 1e-4))**2)
        d = (k-1)/np.maximum(g, 1e-3); return np.maximum(d, np.maximum(q[0]-a, a-q[-1]))
    c = np.array([fr.w(x, sy*wd, zz) for x, wd, t, b in zip(q[::6], W[::6], T[::6], B[::6]) for sy in (-1, 1) for zz in (t, b)])
    return f, c.min(0)-.002, c.max(0)+.002

class Model:
    def __init__(s): s.parts = []; s.k = .01; s.tag = 'body'
    def add(s, *prims, k=None, tag=None):
        for f, lo, hi in prims: s.parts.append(('+', f, lo, hi, s.k if k is None else k, tag or s.tag))
    def cut(s, *prims, k=.002, tag=None):
        for f, lo, hi in prims: s.parts.append(('-', f, lo, hi, k, tag or s.tag))
    def groove(s, *prims, k=.002, tag=None):
        for f, lo, hi in prims: s.parts.append(('g', f, lo, hi, k, tag or s.tag))
    @staticmethod
    def join(op, d, b, k):
        if op == 'g': b = np.maximum(b, -d-F(.004)); op = '-'                            # a groove: only skin deep
        h = np.maximum(k-np.abs(d-b if op == '+' else d+b), 0)/F(k)
        return np.minimum(d, b)-h*h*F(k/4) if op == '+' else np.maximum(d, -b)+h*h*F(k/4)
    def grid(s, vox, lo, hi, skip=()):
        lo = np.asarray(lo, float); n = np.ceil((np.asarray(hi)-lo)/vox).astype(int)+1; ax = [(lo[k]+vox*np.arange(n[k])).astype(F) for k in range(3)]
        D = np.full(n, .03, F)
        def slab(i0):
            i1 = min(i0+12, n[0]); X = ax[0][i0:i1]
            for op, f, a, b, k, tag in s.parts:
                if tag in skip: continue
                pad = k+3*vox; r = []
                for c, A in enumerate((X, ax[1], ax[2])):
                    u, v = np.searchsorted(A, (a[c]-pad, b[c]+pad)); r.append(slice(u, v))
                if any(q.start >= q.stop for q in r): continue
                d = D[i0:i1][tuple(r)]
                d[...] = s.join(op, d, f((X[r[0]][:, None, None], ax[1][r[1]][None, :, None], ax[2][r[2]][None, None, :])).astype(F), k)
        with ThreadPoolExecutor(16) as ex: list(ex.map(slab, range(0, n[0], 12)))
        return D, lo
    def at(s, p, tags=None):
        """Distance at points; tags: only those parts."""
        P = [p[:, k].astype(F) for k in range(3)]; d = np.full(len(p), 1., F)
        for op, f, a, b, k, tag in s.parts:
            if tags and (tag not in tags or op == '-'): continue
            d = s.join(op, d, f(P).astype(F), k)
        return d

def mesh_of(D, lo, vox):
    import openvdb
    g = openvdb.FloatGrid(1.0); g.copyFromArray(D/vox); p, q = g.convertToQuads(isovalue=0)
    return p*vox+lo, q                                       # already wound outward

class Volume:
    """Trilinear lookups into a grid: distance, normal, and dropping points onto the surface."""
    def __init__(s, D, lo, vox): s.D = D; s.lo = lo; s.v = vox
    def d(s, p):
        q = np.clip((p-s.lo)/s.v, 0, np.array(s.D.shape)-1.001); i = q.astype(int); f = (q-i).astype(F); r = 0
        for c in range(8):
            o = [(c >> k) & 1 for k in range(3)]; w = 1
            for k in range(3): w = w*(f[:, k] if o[k] else 1-f[:, k])
            r = r+w*s.D[i[:, 0]+o[0], i[:, 1]+o[1], i[:, 2]+o[2]]
        return r
    def n(s, p, e=None):
        e = e or s.v*1.5; g = np.stack([s.d(p+e*a)-s.d(p-e*a) for a in np.eye(3)], 1); return g/np.maximum(np.linalg.norm(g, axis=1), 1e-9)[:, None]
    def drop(s, p, steps=4):
        for _ in range(steps): p = p-s.n(p)*np.clip(s.d(p), -.01, .01)[:, None]
        return p

if __name__ == '__main__':                                   # self-check: python inside Blender
    m = Model(); m.add(ell((0, 0, 0), (.1, .1, .1))); D, lo = m.grid(.004, (-.13,)*3, (.13,)*3); p, q = mesh_of(D, lo, .004)
    assert abs(np.linalg.norm(p, axis=1)-.1).max() < .001; a, b, c = p[q[:, 0]], p[q[:, 1]], p[q[:, 2]]
    assert (np.einsum('ij,ij->i', np.cross(b-a, c-a), a) > 0).mean() > .99; v = Volume(D, lo, .004)
    assert abs(np.linalg.norm(v.drop(np.array([[.12, 0, .01]])), axis=1)-.1).max() < .002; print('sdf ok')
