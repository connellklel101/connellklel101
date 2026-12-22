"""Four barks, made from noise that wraps both ways: height, colour, normal, light. python bark.py -> out/bark.npz
Left half of each sheet is one kind and the right half another; each half wraps in u by itself."""
import numpy as np, os
from scipy.spatial import cKDTree
from scipy.ndimage import gaussian_filter, map_coordinates
HERE = os.path.dirname(os.path.abspath(__file__)); H, W = 2048, 1024
r = np.random.default_rng(5)
def lin(*c): c = np.array(c, float)/255; return np.where(c <= .04045, c/12.92, ((c+.055)/1.055)**2.4)
def noise(fu, fv, p=1.8, seed=0):
    """Wrapping noise; fu, fv: about how many features across and along."""
    g = np.random.default_rng(seed); s = np.fft.rfft2(g.normal(size=(H, W))); v = np.fft.fftfreq(H, 1/H)[:, None]/fv; u = np.fft.rfftfreq(W, 1/W)[None]/fu; q = np.sqrt(u*u+v*v); a = np.fft.irfft2(s*q*q/(1+q**(2+p*2)), (H, W)); return a/a.std()
def step(a, b, x): t = np.clip((x-a)/(b-a), 0, 1); return t*t*(3-2*t)
U, V = np.meshgrid(np.arange(W), np.arange(H))
def warp(a, du, dv): return map_coordinates(a, [(V+dv) % H, (U+du) % W], order=1, mode='grid-wrap')
def cells(nu, nv, stretch, seed, jit=.85):
    """Wrapping Voronoi: distance to the crack, a number for each plate."""
    g = np.random.default_rng(seed); iu, iv = np.meshgrid(np.arange(nu), np.arange(nv)); off = (iv % 2)*.5
    p = np.stack([(iu+off+.5+g.uniform(-.5, .5, iu.shape)*jit)/nu*W, (iv+.5+g.uniform(-.5, .5, iu.shape)*jit)/nv*H], -1).reshape(-1, 2); k = len(p)
    P = np.concatenate([p+[a*W, b*H] for a in (-1, 0, 1) for b in (-1, 0, 1)])*[1, stretch]; t = cKDTree(P); wu, wv = noise(9, 9, 1.6, seed+1)*7, noise(9, 9, 1.6, seed+2)*9
    d, i = t.query(np.stack([(U+wu).ravel(), ((V+wv)*stretch).ravel()], 1), k=2, workers=-1); a, b = P[i[:, 0]], P[i[:, 1]]; q = np.stack([(U+wu).ravel(), ((V+wv)*stretch).ravel()], 1)
    e = np.abs(((a+b)/2-q)*((b-a)/np.linalg.norm(b-a, axis=1, keepdims=True))).sum(1) if False else np.einsum('ij,ij->i', (a+b)/2-q, (b-a)/np.linalg.norm(b-a, axis=1, keepdims=True))
    return e.reshape(H, W), g.random(k)[i[:, 0] % k].reshape(H, W)
def finish(h, c, deep, gloss, soft=6):
    """Height in pixels -> normal and cavity."""
    gu = (np.roll(h, -1, 1)-np.roll(h, 1, 1))/2; gv = (np.roll(h, -1, 0)-np.roll(h, 1, 0))/2; n = np.stack([-gu, -gv, np.ones_like(h)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True)
    cav = h-gaussian_filter(h, 22, mode='wrap'); fine = h-gaussian_filter(h, soft, mode='wrap'); ao = np.clip(1+cav*deep/20+fine*deep/12, .22, 1); return dict(tint=np.clip(c*(.50+.50*ao[..., None]), 0, 1), normal=n, shade=ao, gloss=np.clip(gloss, 0, 1))
def oak(fine=1):
    """Long plates lapped like shingles on end, deep and ragged between; the crest worn grey, the furrow brown."""
    w = noise(16, 14, 1.4, 1)*7+noise(60, 40, 1.1, 2)*3.2; v = noise(12, 9, 1.4, 3)*20+noise(70, 40, 1.1, 4)*5
    e, k = cells(int(17*fine), int(11*fine), .20, 11, 1.); e2, k2 = cells(int(34*fine), int(40*fine), .42, 13, 1.); e, k, e2, k2 = (warp(q, w, v) for q in (e, k, e2, k2))
    wide = np.clip(9+4.5*noise(14, 5, 1.4, 5), 3.5, 22)/fine; g = noise(150, 34, .9, 6); s = noise(210, 150, .8, 7); m = noise(34, 20, 1.2, 8)
    ridge = 1-np.exp(-np.maximum(e, 0)/wide*1.25); split = 1-np.exp(-np.maximum(e2, 0)/3.4); rough = .5+.5*np.tanh(m+.5*g)
    h = 13*ridge*(.72+.28*k)+3.4*split*ridge*(.35+k2)+2.4*rough*ridge+1.0*g*(.3+.7*ridge)+.7*s
    t = np.clip(.62*ridge*(.75+.25*split)+.26*rough*ridge+.12*k2, 0, 1)[..., None]; c = lin(56, 44, 34)*(1-t)+lin(142, 130, 114)*t; c = c*(1+.11*g+.10*s+.06*m)[..., None]
    lich = (step(.9, 2.3, noise(9, 7, 1.3, 9)+.55*noise(70, 60, 1, 10)+.25*s)*ridge)[..., None]*.42; c = c*(1-lich)+lin(140, 148, 124)*lich
    return finish(h, c, 1.15, .14+.10*ridge)
def birch():
    w = noise(5, 9, 1.7, 21); base = noise(3, 26, 1.5, 22); h = 1.4*warp(base, 0, w*10)+.35*noise(120, 60, 1, 23); lent = np.zeros((H, W)); g = np.random.default_rng(24)
    for _ in range(330):
        u, v, l, t = g.integers(W), g.integers(H), g.lognormal(3.6, .55), g.uniform(1.6, 5.0); du = (U-u+W/2) % W-W/2; row = slice(None); dv = (V-v+H/2) % H-H/2+3*np.sin(du*.05+u); lent = np.maximum(lent, np.exp(-(np.abs(du/l)**3+np.abs(dv/t)**2.2)))
    crack = step(1.55, 2.1, warp(noise(3.5, 5, 1.6, 25), 0, 0)+.35*np.abs(noise(24, 10, 1.4, 26))); peel = step(1.1, 1.35, base); h = h-3.0*lent-9*crack*(.6+.4*noise(40, 14, 1.3, 27))+1.6*peel
    c = lin(222, 214, 198)*(1+.045*noise(4, 30, 1.4, 28)+.02*noise(100, 60, 1, 29))[..., None]; p = step(.2, 1.6, noise(4, 7, 1.5, 30))[..., None]*.42; c = c*(1-p)+lin(196, 170, 146)*p; c = c*(1-peel[..., None]*.25)+lin(214, 180, 150)*peel[..., None]*.25
    c = c*(1-lent[..., None]*.80)+lin(70, 58, 50)*lent[..., None]*.80; c = c*(1-crack[..., None])+lin(46, 41, 38)*crack[..., None]; return finish(h, c, 1.0, .34-.2*crack)
def spruce():
    e, k = cells(20, 30, .85, 41); e2, k2 = cells(46, 74, .8, 43); s = .35+.65*step(-1, 10, e); s2 = step(0, 5, e2); g = noise(110, 80, 1, 45); h = 7*s*(.7+.6*k)+2.6*s2*(.4+k2)+.6*g+2.2*noise(5, 3, 1.5, 46)
    m = (.35*k+.35*k2+.3*(.5+.5*np.tanh(noise(5, 4, 1.5, 47))))[..., None]; c = lin(84, 64, 50)*(1-m)+lin(134, 116, 98)*m; c = c*(1+.09*g)[..., None]*(.42+.58*(s*(.6+.4*s2)))[..., None]; return finish(h, c, 1.5, .18+0*h)
def pine():
    w, v = noise(14, 14, 1.4, 60)*9+noise(60, 60, 1.1, 67)*3, noise(14, 14, 1.4, 68)*12+noise(60, 60, 1.1, 69)*4; e, k = cells(11, 12, .42, 61, 1.); e2, k2 = cells(26, 40, .6, 63, 1.); e, k, e2, k2 = (warp(q, w, v) for q in (e, k, e2, k2))
    d = np.clip(8+5*noise(12, 6, 1.5, 65), 3, 20); s = 1-np.exp(-np.maximum(e, 0)/d*1.2); s2 = 1-np.exp(-np.maximum(e2, 0)/3); g = noise(70, 90, 1.1, 66); f = noise(190, 150, .8, 70); h = 10*s*(.7+.3*k)+3.6*s2*s*(.3+k2)+.9*g*s+.6*f
    m = np.clip(.45*k2+.35*k+.12*g+.1, 0, 1)[..., None]; c = (lin(122, 88, 66)*(1-m)+lin(172, 142, 118)*m)*(1+.09*g+.08*f)[..., None]*(.42+.58*s*(.70+.30*s2))[..., None]; return finish(h, c, 1.1, .2+0*h)
A = {k: f() for k, f in dict(oak=oak, birch=birch, spruce=spruce, pine=pine, limb=lambda: oak(1.3)).items()}
np.savez(HERE+'/out/bark.npz', **{f'{k}_{q}': v.astype('f2') for k, d in A.items() for q, v in d.items()})
from PIL import Image
S = np.concatenate([np.concatenate([np.clip(A[k]['tint'], 0, 1)**(1/2.2) for k in A], 1), np.concatenate([A[k]['normal']*.5+.5 for k in A], 1)], 0); Image.fromarray((S[::-1]*255).clip(0, 255).astype('u1')).resize((1700, 1360), 3).save(HERE+'/out/bark_view.png')
