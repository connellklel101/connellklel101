"""The atlases as the game reads them. python pack.py -> Assets/_Wolf/Art/Field
_Light: R light let through the leaf, G shelter, B gloss."""
import numpy as np, os, sys
from PIL import Image
from scipy.ndimage import zoom, gaussian_filter
HERE = os.path.dirname(os.path.abspath(__file__)); ART = os.path.abspath(HERE+'/../../Assets/_Wolf/Art/Field')+'/'
B = np.load(HERE+'/out/bark.npz'); N = 2048
def bark(k, w=1024):
    d = {q: B[f'{k}_{q}'].astype('f') for q in ('tint', 'normal', 'shade', 'gloss')}
    if w != 1024: d = {q: v.reshape(N, w, 1024//w, *v.shape[2:]).mean(2) for q, v in d.items()}
    n = d['normal']*[1024/w*.8, 1, 1]; return d['tint'], np.ones((N, w), 'f'), n/np.linalg.norm(n, axis=-1, keepdims=True), np.stack([0*d['shade'], d['shade'], d['gloss']], -1)
def twigs(k):
    d = np.load(HERE+f'/out/{k}.npz'); a = np.clip(d['alpha'].astype('f'), 0, 1); s = np.clip(d['shade'].astype('f'), 0, 1); g = d['data'].astype('f')
    hit = (a > .3).astype('f'); c, n, l = d['tint'].astype('f'), d['normal'].astype('f'), np.stack([g[..., 0], s, g[..., 1]], -1)
    # Bleed colour outward, so that no mip level mixes in the empty sheet.
    out = []
    for v in (c, n, l):
        r = v*hit[..., None]; w = hit.copy()
        for q in (1.5, 4, 12, 40, 160): b = np.stack([gaussian_filter(v[..., i]*hit, q, truncate=3) for i in range(3)], -1); m = gaussian_filter(hit, q, truncate=3); t = (w == 0) & (m > 1e-4); r[t] = b[t]/m[t][:, None]; w[t] = 1
        out.append(r)
    n = out[1]; return out[0], a, n/np.maximum(np.linalg.norm(n, axis=-1, keepdims=True), 1e-6), out[2]
def side(*p): return [np.concatenate([q[i] for q in p], 1) for i in range(4)]
def right(p): return [q[:, N//2:] for q in p]
def write(name, p, bump='.png'):
    c, a, n, l = p; c = np.clip(c, 0, 1); c = np.where(c <= .0031308, c*12.92, 1.055*c**(1/2.4)-.055)
    def png(f, v, **k): Image.fromarray((np.clip(v, 0, 1)[::-1]*255+.5).astype('u1')).save(ART+f, **k)
    png(name+'.png', np.concatenate([c, a[..., None]], -1)); png(name+'_Normal'+bump, n*.5+.5, **({'quality': 95, 'subsampling': 0} if bump == '.jpg' else {})); png(name+'_Light.png', l)
write('fir_sapling_medium_branches', side(bark('spruce'), bark('pine'))); write('fir_sapling_medium_twigs', twigs('fir'))
write('tree_small_02', side(bark('oak'), bark('birch')), '.jpg'); write('tree_small_02_branch', side(bark('limb', 512), bark('birch', 512), right(twigs('bare')))); write('tree_small_02_leaves', twigs('leaf'))
