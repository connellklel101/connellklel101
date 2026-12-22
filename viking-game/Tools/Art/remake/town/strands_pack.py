"""The photographs from strands.py packed as Town textures."""
import numpy as np, subprocess
from PIL import Image
from surfaces import OUT, fractal, step
def raw(k, w):
    a = np.asarray(Image.open(OUT+f'raw_{k}_{w}.png').convert('RGB'), float)/255; return a
q = lambda a: (np.clip(a, 0, 1)*255+.5).astype(np.uint8)
for k, name in (('thatch', 'Thatch'), ('rush', 'Rush')):
    c, n, h, s = (raw(k, w) for w in ('colour', 'normal', 'height', 'shade')); s = s[..., 0]; h = h[..., 0]; N = c.shape[0]; big = fractal(N, 3, 8, 5)
    c = c*((.42+.58*s)*(1+.07*big))[..., None]
    if k == 'thatch':                      # bundles of one tone read as brickwork from across a street: even them out
        f = np.fft.fftfreq(N)[:, None]**2+np.fft.rfftfreq(N)[None]**2; soft = np.stack([np.fft.irfft2(np.fft.rfft2(c[..., i])*np.exp(-2*(np.pi*55)**2*f), (N, N)) for i in range(3)], -1); c = c*(c.mean((0, 1))/np.maximum(soft, .02))**.78
    if k == 'rush': m = raw(k, 'mask')[..., 0]; Image.fromarray(q(np.dstack([c/np.maximum(m, .25)[..., None], m])), 'RGBA').save(OUT+'TownRush.png')
    else: Image.fromarray(q(c)).save(OUT+f'Town{name}.png')
    v = n*2-1; v[..., :2] *= .85; v /= np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-6); Image.fromarray(q(v*.5+.5)).save(OUT+f'Town{name}_Normal.png')
    hh = (h-np.percentile(h, 1))/(np.percentile(h, 99)-np.percentile(h, 1)); Image.fromarray(q(np.dstack([s, hh, 0*s, .13+.10*s]))).resize((N//2, N//2), Image.BOX).save(OUT+f'Town{name}_Finish.png'); print(name, c.mean((0, 1)))
