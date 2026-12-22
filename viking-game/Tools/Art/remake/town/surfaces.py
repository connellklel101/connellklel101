"""Cyneburh's own painted surfaces: hewn oak (inside and weathered), lime daub, shingles, embers, moss. Tileable; no scans.
surfaces.py [name...] writes tex/Town<Name>{,_Normal,_Finish}.png. Finish: R occlusion, G height, A smoothness."""
import sys, os, numpy as np
from PIL import Image
from scipy import ndimage as nd
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = HERE+'/tex/'

def noise(n, fx, fy, seed, power=1.0):
    """Tileable noise, sd 1: features about n/fx pixels wide and n/fy tall."""
    r = np.random.default_rng(seed); f = np.fft.rfft2(r.standard_normal((n, n)))
    ky = np.fft.fftfreq(n)[:, None]*n/fy; kx = np.fft.rfftfreq(n)[None]*n/fx
    k = np.sqrt(kx**2+ky**2); f *= np.exp(-.5*k**2) if power == 1 else 1/(1+k**2)**power
    f[0, 0] = 0; a = np.fft.irfft2(f, (n, n)); return a/a.std()
def fractal(n, base, seed, octaves=5, gain=.55, stretch=1):
    return norm(sum(gain**i*noise(n, base*2**i, base*2**i/stretch, seed+i) for i in range(octaves)))
def norm(a): return (a-a.mean())/a.std()
def step(a, b, x): t = np.clip((x-a)/(b-a), 0, 1); return t*t*(3-2*t)
def blur(a, s): return nd.gaussian_filter(a, s, mode='wrap')
def mix(a, b, t): return a+(b-a)*t[..., None]
def col(*c): return np.array(c, float)/255
def sample(a, y, x): return nd.map_coordinates(a, [y, x], order=1, mode='grid-wrap')
def cells(n, k, seed, jitter=.9, sx=1, sy=1):
    """Tiled Voronoi: nearest and second distances (in cell units) and the nearest's id. k cells across, sx/sy stretch."""
    r = np.random.default_rng(seed); kx, ky = int(k*sx), int(k*sy); g = np.stack(np.meshgrid(np.arange(kx), np.arange(ky)), -1).reshape(-1, 2)+.5+(r.random((kx*ky, 2))-.5)*jitter
    p = np.concatenate([g+(i*kx, j*ky) for i in (-1, 0, 1) for j in (-1, 0, 1)]); ids = np.tile(np.arange(kx*ky), 9)
    from scipy.spatial import cKDTree
    y, x = np.mgrid[:n, :n]; q = np.stack([(x+.5)/n*kx, (y+.5)/n*ky], -1).reshape(-1, 2); d, i = cKDTree(p).query(q, 2, workers=8)
    return d[:, 0].reshape(n, n), d[:, 1].reshape(n, n), ids[i[:, 0]].reshape(n, n)
def occlusion(h, px):
    """h in pixels of height."""
    a = sum(np.clip(blur(h, s)-h, 0, None)/s*w for s, w in ((3*px, .9), (9*px, 1.1), (27*px, 1.2))); return np.exp(-1.5*a)
def save(name, rgb, h, smooth, metres, depth=1, wrap=True):
    """h: height in metres. Normal is OpenGL (+y up the picture)."""
    n = h.shape[0]; w = h.shape[1]; px = metres/w; H = h/px*depth
    if wrap: dx = (np.roll(H, -1, 1)-np.roll(H, 1, 1))/2; dy = (np.roll(H, -1, 0)-np.roll(H, 1, 0))/2
    else: dy, dx = np.gradient(H)
    N = np.stack([-dx, dy, np.ones_like(H)], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True)
    ao = occlusion(H, 1); rgb = np.clip(rgb, 0, 1)*(.55+.45*ao[..., None])
    q = lambda a: (np.clip(a, 0, 1)*255+.5).astype(np.uint8); os.makedirs(OUT, exist_ok=True)
    Image.fromarray(q(rgb)).save(OUT+f'Town{name}.png'); Image.fromarray(q(N*.5+.5)).save(OUT+f'Town{name}_Normal.png')
    hh = (h-h.min())/max(float(np.ptp(h)), 1e-9); f = np.stack([ao, hh, 0*ao, np.broadcast_to(smooth, ao.shape)], -1)
    Image.fromarray(q(f)).resize((w//2, n//2), Image.BOX).save(OUT+f'Town{name}_Finish.png')
    print(name, 'mean', rgb.reshape(-1, 3).mean(0).round(3), 'relief mm', round(float(np.ptp(h))*1000, 1))

def oak(n=2048, seed=3):
    """2 m of hewn oak, grain up the picture: height (m), ring tone, checks, facets."""
    y, x = np.mgrid[:n, :n]/n; bend = .020*noise(n, 3, 1.2, seed)+.006*noise(n, 9, 2.5, seed+1)
    r = np.random.default_rng(seed)
    knots = [(r.random(), r.random(), .010+.012*r.random()) for _ in range(9)]; near = np.zeros((n, n)); push = np.zeros((n, n))
    for kx, ky, s in knots:
        dx = (x-kx+.5)%1-.5; dy = ((y-ky+.5)%1-.5)*.38; d = np.hypot(dx, dy); near = np.maximum(near, np.exp(-(d/s)**2*1.2)); push += np.sign(dx)*s*1.5*np.exp(-(d/(s*2.6))**2)*(1-np.exp(-(d/s)**2))
    u = x+bend-push; phase = u*150+1.6*noise(n, 5, .8, seed+2)
    whole = np.round(1.6*0); ring = .5+.5*np.sin(2*np.pi*(np.round(150)*x+(phase-150*x))); ring = ring**1.6
    fibre = noise(n, 420, 7, seed+3)*.6+noise(n, 170, 3.2, seed+4)*.5
    ray = np.clip(noise(n, 230, 30, seed+5)-1.5, 0, 2)
    a = noise(n, 105, 2.6, seed+6)+.55*noise(n, 30, 1.6, seed+7); check = step(2.25, 3.2, a)
    d1, d2, idc = cells(n, 1, seed+8, .8, 15, 8); tilt = np.random.default_rng(seed+9).standard_normal((3, idc.max()+1))
    facet = blur(np.minimum(d1, .72)**2*1.0+.10*tilt[0][idc], 2.2)
    h = .0021*facet-.00045*ring*(1-near)+.00022*fibre-.0052*check-.0018*step(.55, .9, near)+.0012*step(.15, .5, near)
    return h, ring, fibre, check, near, ray, facet, idc
def planks():
    """Fine figure of real oak: the project's own scanned boards (dark_wooden_planks) with their joints cut away, eight side by side, as a factor round 1."""
    a = np.asarray(Image.open(HERE+'/../../../../unity/Assets/_Wolf/Art/Field/dark_wooden_planks.png').convert('RGB'), float).mean(-1)/255; n = 2048; m = blur(a, 1).mean(1); lo = m-nd.gaussian_filter1d(m, 40, mode='wrap'); cut = []
    for i in np.argsort(lo):
        if all(min(abs(i-c), n-abs(i-c)) > 150 for c in cut): cut.append(int(i))
        if len(cut) == 9: break
    cut = sorted(cut); rows = [np.roll(a, -c-16, 0)[:(d-c)%n-32] for c, d in zip(cut, cut[1:]+cut[:1])]; rows = sorted(rows, key=len)[-8:]; over = 26; out = np.zeros((n, n)); w = np.zeros((n, 1))
    for k, r in enumerate(rows):
        hh = 256+2*over; r = nd.zoom(r, (hh/len(r), 1), order=1); r = r/nd.gaussian_filter(r, (60, 160), mode=('nearest', 'wrap')); f = np.clip(np.minimum(np.arange(hh)+1, hh-np.arange(hh))/(2*over), 0, 1)[:, None]; at = (np.arange(hh)+k*256-over) % n
        out[at] += r*f; w[at] += f
    return (out/w).T
def oak_pair():
    h, ring, fibre, check, near, ray, facet, idc = oak(); n = 2048; big = fractal(n, 3, 41, 4); D = np.clip(planks(), .35, 1.7); ring = .5+(ring-.5)*(.22+.22*step(-.5, 1.5, noise(n, 6, 2, 88))); h = h+.0016*np.clip(D-1, -.6, .4)
    warm = mix(mix(col(148, 109, 72), col(98, 68, 43), ring*.75), col(170, 130, 90), step(.4, 2.2, fibre)*.35); warm = mix(warm, col(60, 36, 22), step(.35, .85, near)); warm = mix(warm, col(196, 152, 104), np.clip(ray, 0, 1)*.35)
    warm *= ((1+.10*big+.05*norm(facet))*D**1.15)[..., None]; warm = mix(warm, col(24, 15, 10), check*.92)
    save('Oak', warm, h, .30+.10*ring-.12*check+.05*big*.3, 2)
    grey = mix(mix(col(146, 133, 115), col(104, 92, 78), ring*.6), col(172, 162, 146), step(.2, 2, fibre)*.5); grey = mix(grey, col(122, 98, 72), step(.0, 1.9, big)*.35); grey = mix(grey, col(58, 48, 40), step(.35, .85, near)); grey *= ((1+.09*fractal(n, 5, 77, 4, stretch=4)+.04*norm(facet))*D**1.3)[..., None]; grey = mix(grey, col(26, 22, 19), check*.95)
    save('OakGrey', grey, h*1.35-.0004*ring, .14+.05*ring, 2)

def daub(n=2048, metres=3.):
    lump = fractal(n, 5, 11, 4); trowel = noise(n, 26, 10, 15)*.5+noise(n, 9, 30, 16)*.5; grit = noise(n, 500, 500, 17)
    d1, d2, _ = cells(n, 1, 18, 1, 13, 11); yy, xx = np.mgrid[:n, :n]; e = d2-d1; e = sample(e, yy+9*noise(n, 40, 40, 19)+3*noise(n, 150, 150, 29), xx+9*noise(n, 40, 40, 39)+3*noise(n, 150, 150, 49)); wob = e; area = step(.1, 1.1, fractal(n, 3, 20, 3)); crack = np.exp(-(wob/.012)**2)*area; hair = np.exp(-(wob/.035)**2)*area
    lost = fractal(n, 4, 31, 6, .62); gone = step(1.36, 1.46, lost); edge = np.exp(-((lost-1.40)/.07)**2)
    straw = np.zeros((n, n)); r = np.random.default_rng(5)
    for a in (0, 25, 60, 100, 140): straw = np.maximum(straw, step(2.7, 3.4, nd.rotate(noise(n, 300, 16, 50+a), a, reshape=False, mode='grid-wrap', order=1)))
    h = .0040*lump+.0011*trowel+.00030*grit-.0045*crack-.0060*gone+.0012*edge*(1-gone)+.0014*straw*(.35+.65*gone)
    lime = mix(col(205, 190, 160), col(180, 160, 126), step(-.6, 1.6, fractal(n, 6, 61, 5))); lime = mix(lime, col(222, 212, 188), step(.3, 1.8, trowel)*.6); clay = mix(col(150, 112, 74), col(118, 84, 54), step(-1, 1, fractal(n, 12, 71, 5)))
    rgb = mix(lime, clay, gone*.96); rgb = mix(rgb, col(196, 164, 98), straw*(.25+.6*gone)); rgb = mix(rgb, col(92, 70, 50), np.clip(crack*.8+hair*.18, 0, 1)); rgb *= (1+.05*lump+.025*grit)[..., None]
    save('Daub', rgb, h, .10+.05*(1-gone), metres)

def shingle(n=2048, metres=2.4):
    """16 courses of cleft oak shingles; each its own cut of the oak."""
    h0, ring, fibre, check, near, ray, _, _ = oak(n, 23); D = np.clip(planks(), .35, 1.7); ring = np.clip(.5+(ring-.5)*.35+(1-D)*1.3, 0, 1); y, x = np.mgrid[:n, :n]; rows = 14; H = n/rows; r = np.random.default_rng(9); h = np.zeros((n, n)); tone = np.zeros((n, n)); tint = np.zeros((n, n)); gap = np.zeros((n, n)); chk = np.zeros((n, n))
    for j in range(rows):
        w = r.uniform(.8, 1.3, 17); e = np.r_[0, np.cumsum(w)]/w.sum()*n+r.random()*n; y0, y1 = int(j*H), int((j+1)*H); band = slice(y0, y1); yy = np.arange(y0, y1)[:, None]; xx = (x[band]-e[0]) % n+e[0]
        k = np.clip(np.searchsorted(e, xx, 'right')-1, 0, 16); left = xx-e[k]; right = e[k+1]-xx; cut = r.uniform(-9, 9, 17)[k]+1.6*np.sin(xx*.05+k*2.1)+1.1*np.sin(xx*.21+k); t = (yy-y0)/H                 # t 0 top of picture = up the roof
        g = step(1.5, 5, np.minimum(left, right)); below = step(0, 5, (y1-yy)-10-cut)       # the butt end, ragged
        src = (r.integers(0, n, 17)[k], r.integers(0, n, 17)[k]); hh = sample(h0, (yy*1.1+src[0]) % n, (xx+src[1]) % n)
        lift = .009*t+r.uniform(-.0015, .003, 17)[k]+hh*.9+r.uniform(-.02, .02, 17)[k]*(xx-(e[k]+e[k+1])/2)/n*.9
        h[band] = np.where(below > .5, lift*g*below, 0)-(1-g)*.004; tone[band] = sample(ring, (yy*1.1+src[0]) % n, (xx+src[1]) % n); chk[band] = sample(check, (yy*1.1+src[0]) % n, (xx+src[1]) % n); tint[band] = r.uniform(-1, 1, 17)[k]; gap[band] = 1-g*below
    big = fractal(n, 4, 91, 5); rgb = mix(col(138, 126, 110), col(96, 85, 73), tone*.8); rgb = mix(rgb, col(128, 94, 62), step(.3, 1, tint)*.35); rgb *= (1+.16*tint+.07*big)[..., None]; rgb = mix(rgb, col(30, 25, 21), np.clip(gap*.85+chk*.8, 0, 1))
    save('Shingle', rgb, blur(h, .7), .15, metres)

def embers(n=1024, metres=1.):
    """Charred oak breaking into coals, with the fire showing between: base, normal, and what glows."""
    d1, d2, idc = cells(n, 1, 7, .95, 15, 11); e = d2-d1+.04*noise(n, 40, 40, 8); s1, s2, _ = cells(n, 1, 9, .9, 46, 34); fine = s2-s1; r = np.random.default_rng(3); up = r.random(idc.max()+1)[idc]
    h = .030*step(0, .45, e)*(.4+.6*up)+.003*step(0, .25, fine)+.0012*noise(n, 160, 160, 10); ash = step(.2, 1.3, noise(n, 14, 14, 12)+.9*up); big = step(-.9, 1.0, fractal(n, 3, 13, 3))
    rgb = mix(np.broadcast_to(col(26, 22, 20), (n, n, 3)).copy(), col(150, 143, 134), ash*.45*step(.1, .5, e)*(.55+.45*step(-1, 1, noise(n, 90, 90, 21)))); rgb *= (1+.12*noise(n, 200, 200, 14))[..., None]
    heat = np.clip(np.exp(-(e/.13)**2)+.50*np.exp(-(fine/.07)**2)*(1-up)+.38*(1-up)**2, 0, 1)*big*(1-.6*ash*step(.1, .5, e)); glow = np.stack([heat**.8, heat**1.9*.42, heat**3.6*.09], -1)
    save('Embers', rgb, h, .12, metres); Image.fromarray((np.clip(glow, 0, 1)*255).astype(np.uint8)).save(OUT+'TownEmbers_Glow.png')

def moss(n=1024, metres=1.):
    a = fractal(n, 7, 5, 6, .6); d1, _, _ = cells(n, 1, 6, 1, 44, 44); c1, _, _ = cells(n, 1, 16, 1, 120, 120); tuft = 1-np.clip(d1, 0, 1); fine = 1-np.clip(c1, 0, 1); h = .010*step(-1.2, 1.6, a)+.004*tuft+.0018*fine
    rgb = mix(col(72, 82, 32), col(118, 124, 52), np.clip(.55*tuft+.6*fine-.25, 0, 1)); rgb = mix(rgb, col(122, 104, 54), step(.4, 1.9, noise(n, 6, 6, 8))*.6); rgb = mix(rgb, col(160, 164, 140), step(1.7, 2.2, noise(n, 18, 18, 9))*.7)
    save('Moss', rgb, h, .08, metres)

def rubble(n=2048, metres=2.6):
    """Field stones laid in lime, in rough courses."""
    y, x = np.mgrid[:n, :n]; wx = x+16*noise(n, 9, 9, 1)+5*noise(n, 34, 34, 2); wy = y+12*noise(n, 9, 9, 3)+5*noise(n, 34, 34, 4); d1, d2, idc = cells(n, 1, 5, .62, 9, 15); e = sample(d2-d1, wy, wx); c = idc[wy.astype(int) % n, wx.astype(int) % n]; r = np.random.default_rng(6); k = idc.max()+1; a, b, g = r.random((3, k)); tilt = r.normal(0, 1, (2, k))
    face = fractal(n, 9, 11, 7, .62); dome = step(.03, .36, e)**.7; h = dome*(.022+.014*a[c])+.0030*face*dome+.0012*noise(n, 260, 260, 12)*(1-dome)+.006*(1-dome); h += dome*.0035*(tilt[0][c]*np.sin(x/n*2*np.pi*4)+tilt[1][c]*np.sin(y/n*2*np.pi*5))*.5
    base = mix(np.broadcast_to(col(124, 118, 106), (n, n, 3)).copy(), col(98, 98, 98), a[c]*.8); base = mix(base, col(142, 118, 84), step(.62, .95, b[c])*.7); base = mix(base, col(74, 72, 70), step(.8, 1, g[c])*.7); base *= (1+.13*face+.05*noise(n, 300, 300, 13)+.10*(g[c]-.5))[..., None]
    lime = mix(col(170, 158, 134), col(132, 118, 94), step(-1, 1, fractal(n, 14, 15, 5))); rgb = mix(lime, base, step(.06, .16, e)); lich = step(1.2, 1.9, fractal(n, 13, 19, 6, .65))*dome; rgb = mix(rgb, col(168, 168, 142), lich*.6)
    save('Stone', rgb, blur(h, .8), .15, metres)

def flag(n=1024, metres=2.):
    """Limestone worn by feet: pale, pocked, scratched, dark where wax and mud were trodden in."""
    a = fractal(n, 5, 41, 7, .6); f = fractal(n, 40, 42, 5, .6); pock = step(1.25, 2.1, noise(n, 90, 90, 43))*step(-.6, .9, noise(n, 9, 9, 44)); scr = step(1.7, 2.4, noise(n, 6, 160, 45))+step(1.8, 2.5, noise(n, 150, 7, 46)); h = .0035*a+.0007*f-.0030*pock-.0006*scr
    rgb = mix(col(150, 143, 126), col(112, 107, 97), step(-1.4, 1.4, a)); rgb = mix(rgb, col(140, 118, 84), step(.6, 2, noise(n, 7, 7, 47))*.5); rgb *= (1+.06*f-.28*pock+.07*scr)[..., None]; save('Flag', rgb, h, .30, metres)
def earth(n=1024, metres=2.):
    """Beaten earth with chaff and small stones trodden in."""
    a = fractal(n, 5, 51, 7, .62); f = fractal(n, 50, 52, 5, .65); d1, _, idc = cells(n, 1, 53, 1, 38, 38); r = np.random.default_rng(54).random(idc.max()+1); peb = step(.30, .16, d1)*(r[idc] > .90); r = np.random.default_rng(55); straw = np.zeros((n, n)); tone = np.zeros((n, n))
    for i in range(1500): x, y, t, L = r.random()*n, r.random()*n, r.random()*np.pi, r.uniform(12, 60); k = np.arange(-L/2, L/2, .5); X, Y = (x+k*np.cos(t)).astype(int) % n, (y+k*np.sin(t)).astype(int) % n; straw[Y, X] = 1; tone[Y, X] = r.random()
    straw = np.clip(blur(straw, .8)*1.6, 0, 1); h = .008*a+.0012*f+.004*peb+.0014*straw; rgb = mix(col(98, 78, 56), col(66, 51, 37), step(-1.4, 1.4, a)); rgb = mix(rgb, col(120, 112, 98), peb*.5); rgb = mix(rgb, mix(np.broadcast_to(col(150, 122, 70), (n, n, 3)), col(98, 80, 50), blur(tone, 1)), straw*.75)*(1+.10*f)[..., None]; save('Earth', rgb, h, .12, metres)

JOBS = dict(flag=flag, earth=earth, rubble=rubble, oak=oak_pair, daub=daub, shingle=shingle, embers=embers, moss=moss)
if __name__ == '__main__':
    for k in sys.argv[1:] or JOBS: JOBS[k]()
