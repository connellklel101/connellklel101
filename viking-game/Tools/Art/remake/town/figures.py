"""Carved oak bands and figured wall-hangings for the king's hall, all drawn here. figures.py [carved|cloth]"""
import sys, numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd
from surfaces import OUT, col, mix, step, fractal, noise, norm, blur, save
pi = np.pi

# ---- carving: 2 m x 1 m, four bands of 25 cm, each running round ----
def carved():
    W, H = 2048, 1024; h = np.zeros((H, W)); deep = np.ones((H, W))
    def stroke(band, x, y, z, w, groove=.34, round_=1.):
        """A strand: x along (wraps), y from the band's middle, z over or under (-1..1), w half width; px."""
        x, y, z = map(np.asarray, (x, y, z)); w = np.broadcast_to(w, x.shape); cy = band*256+128
        for X, Y, Z, w_ in zip(x, y, z, w):
            r = int(w_)+2; x0, y0 = int(np.floor(X)), int(np.floor(cy+Y)); gy, gx = np.mgrid[-r:r+1, -r:r+1]; d = np.hypot(gx-(X-x0), gy-(cy+Y-y0))/max(w_, .5)
            p = np.where(d < 1, .0085*round_*np.sqrt(np.clip(1-d**2.6, 0, 1))+.0032*(Z+1), -1); yy = np.clip(gy+y0, band*256+20, band*256+235); xx = (gx+x0) % W; cur = h[yy, xx]; new = np.maximum(cur, p); h[yy, xx] = new; tag[yy, xx] = np.where(p >= cur-1e-9, d, tag[yy, xx])
    tag = np.ones((H, W)); t = lambda a, b, n: np.linspace(a, b, n)
    # 1: a four-strand plait
    for k in range(3):
        for e in (-9, 9): s = t(0, 6*2*pi, 2600); u = s+k*2*pi/3; stroke(0, s/(12*pi)*W, 72*np.sin(u)+e, np.sin(2*u), 8.5)
    # 2: rings through rings, a bar through all
    for i in range(16):
        a = t(0, 2*pi, 620); stroke(1, i*128+64+82*np.cos(a), 82*np.sin(a), np.sin(2*a), 16)
    s = t(0, W, 2600); stroke(1, s, 0*s, np.cos(pi*(s-64-82)/128*2)*.9, 13)
    for i in range(16): a = t(0, 2*pi, 90); stroke(1, i*128+128+7*np.cos(a), 7*np.sin(a), 0*a+1.4, 13)
    # 3: a vine, a curl in each bend with fruit or leaf
    P = 512; s = t(0, W, 2800); stroke(2, s, 58*np.sin(2*pi*s/P), 0*s+.2, 11+2*np.sin(s*.12))
    for i in range(8):
        cx = P/2*i+P/4; up = -1 if i % 2 else 1; a = t(0, 2.25*pi, 700); r = 74*(1-a/(2.25*pi)*.72); th = up*(-pi*.5)+up*a*1.0+pi; X = cx+r*np.cos(th)*1.1; Y = -up*12+r*np.sin(th)*.92; stroke(2, X, Y, .5-0*a, 10-4*a/a.max())
        for q in range(9): b = t(0, 2*pi, 26); gx, gy = cx+[-15, 0, 15, -8, 8, 0, -8, 8, 0][q], -up*12+[-11, -13, -11, 1, 1, 13, -1, 3, 0][q]; stroke(2, gx+3*np.cos(b), gy+3*np.sin(b), 0*b+.9, 7, round_=.8)
        for q in (0, 1):
            b = t(0, 1, 90); lx = cx+(1 if q else -1)*(104+20*b); stroke(2, lx+(1 if q else -1)*18*b, up*(-66+34*b)+0*b, 0*b+.3, 2+17*np.sin(pi*b**.7))
    # 4: long beasts, each with the next one's tail in its jaws
    for i in range(4):
        for m in (1, -1):
            b = t(0, 1, 1500); X = i*512+b*470+(256 if m < 0 else 0)+26*np.sin(8*pi*b); Y = m*70*np.sin(4*pi*b+.3)*(1-.25*b); wd = 4+15*np.sin(pi*np.clip(b*1.02, 0, 1))**.7*(.5+.5*b); stroke(3, X, Y, m*np.cos(4*pi*b+.3)*1.2, wd)
            hx, hy = X[-1], Y[-1]; b = t(0, 1, 120); stroke(3, hx+4+38*b, hy-m*(6+16*b), 0*b+1.2, 17*(1-b*.72)); stroke(3, hx+4+34*b, hy+m*(6+13*b**2), 0*b+.9, 11*(1-b*.65)); a = t(0, 2*pi, 40); stroke(3, hx+6+2*np.cos(a), hy-m*7+2*np.sin(a), 0*a+2.2, 6)
            for q, off in ((.38, 1), (.84, -1)):       # a spiral at each haunch, a leg that crosses the body
                j = int(q*1499); a = t(0, 3.2*pi, 260); stroke(3, X[j]+(19*(1-a/12))*np.cos(a), Y[j]+(19*(1-a/12))*np.sin(a), 0*a+1.5, 5); b = t(0, 1, 160); stroke(3, X[j]+46*b*off, Y[j]*(1-1.7*b), 0*b+(1 if q < .5 else -.2), 8-3.5*b)
    cut = tag > .999; body = ~cut; h += np.where(body, -.0022*np.exp(-(tag/.16)**2), 0)      # a line down the middle of each strand
    y = np.arange(H) % 256; edge = np.minimum(y, 255-y).astype(float); rail = (.0125*np.sqrt(np.clip(1-((edge-9)/9.)**2, 0, 1)))[:, None]*np.ones((1, W)); h = np.maximum(h, np.where(edge[:, None] < 19, rail, 0))
    ox = np.asarray(Image.open(OUT+'TownOak.png').convert('RGB'), float)/255; wood = np.rot90(ox)[:H, :W]; r = blur(noise(2048, 260, 260, 3)[:H], .6); h = blur(h, 1.1)+.00025*r+.0004*fractal(2048, 40, 8, 4)[:H]
    worn = step(.006, .0135, h); ground = step(.0035, .0006, h)*(np.minimum(edge, 60) > 19)[:, None]; chip = step(-.6, 1.1, fractal(2048, 14, 5, 5)[:H])
    rgb = wood*(.72+.50*worn)[..., None]; rgb = mix(rgb, col(88, 38, 26)*(.5+1.1*wood.mean(-1, keepdims=True)), ground*(.42+.34*chip)); yel = (np.arange(H)//256 % 2 == 1)[:, None]*body; rgb = mix(rgb, col(186, 138, 60), yel*(1-worn)*chip*.35)
    save('Carved', rgb, h, .22+.16*worn, 2.0, 1.0)

# ---- hangings: six pictures, 3 : 2, each to be about 2.7 m wide ----
RED, DEEP, BLUE, NAVY, CREAM, GOLD, GREEN, BROWN, PINK = [tuple(c) for c in ((138, 38, 28), (92, 26, 24), (58, 86, 104), (33, 48, 66), (206, 188, 150), (188, 138, 54), (82, 96, 56), (70, 46, 32), (176, 98, 72))]
S = 12                                                              # supersampled picks
class Cloth:
    def __init__(s, field): s.im = Image.new('RGB', (150*S, 100*S), field); s.d = ImageDraw.Draw(s.im)
    def poly(s, p, c, line=None, w=.7):
        q = [(x*S, y*S) for x, y in p]; s.d.polygon(q, c)
        if line: s.d.line(q+q[:2], line, int(w*S), joint='curve')
    def limb(s, pts, wid, c, line=BROWN, lw=.65):
        """A tapering stroke through pts, its outline round it."""
        pts = np.array(pts, float); n = len(pts); t = np.linspace(0, n-1, 90*(n-1)+1); from_ = lambda a: nd.map_coordinates(nd.spline_filter1d(np.asarray(a, float), mode='nearest', order=2) if n > 2 else np.asarray(a, float), [t], order=2 if n > 2 else 1, prefilter=False, mode='nearest')
        x, y, w = from_(pts[:, 0]), from_(pts[:, 1]), np.maximum(from_(wid), .25)
        for e, k in ((lw, line), (0, c)) if line else ((0, c),):
            for a, b, r in zip(x, y, w/2+e): s.d.ellipse([(a-r)*S, (b-r)*S, (a+r)*S, (b+r)*S], k)
    def ring(s, x, y, r, c, w=1.): s.d.ellipse([(x-r)*S, (y-r)*S, (x+r)*S, (y+r)*S], outline=c, width=int(w*S))
    def dot(s, x, y, r, c, line=None): s.d.ellipse([(x-r)*S, (y-r)*S, (x+r)*S, (y+r)*S], c, line, int(.5*S))
    def curl(s, x, y, r, c, turn=1, a0=0, w=1.): a = np.linspace(0, 3.4*pi, 60); q = r*(1-a/(3.4*pi)*.85); s.d.line([((x+k*np.cos(turn*b+a0))*S, (y+k*np.sin(turn*b+a0))*S) for b, k in zip(a, q)], c, int(w*S), joint='curve')
    def beast(s, x, y, k, f, c, trim, kind):
        """Hoof line at y, k in size, f +1 faces right."""
        P = lambda *q: [(x+f*a*k, y-b*k) for a, b in q]; W = lambda *w: [v*k for v in w]; dog = kind in ('wolf', 'hound'); far = tuple(int(v*.72) for v in c)
        g = {'stag': (20, 5), 'horse': (20, 6.4), 'boar': (13.5, 8.6), 'wolf': (15, 5), 'hound': (14, 3.8)}[kind]; bh, bw = g; L = 13
        run = kind in ('hound', 'horse', 'stag')
        def leg(a, front, c_, lift):
            q = P((a, bh-1), (a+(1.5 if front else -2.6), bh*.55), (a+(4.6 if front else -4.4)*lift, bh*.30), (a+(3.2 if front else -5.5)*lift, .8)); s.limb(q, W(bw*.72, bw*.36, bw*.25, bw*.24), c_); s.limb([q[-1], (q[-1][0]+f*1.7*k, q[-1][1]+.2*k)], W(1.5, 1.2), BROWN, None)
        leg(L-4, True, far, 1.6 if run else .7); leg(-L+3, False, far, -.4 if run else .1); s.limb(P((-L, bh+.5), (-L*.4, bh+1.2), (L*.35, bh+.8), (L, bh+1.6)), W(bw*1.65, bw*1.45, bw*1.6, bw*1.85), c); leg(L-1, True, c, 1. if run else -.1); leg(-L, False, c, .9 if run else .5)
        if kind == 'stag':
            s.limb(P((L, bh+2), (L+5, bh+9), (L+7, bh+14)), W(8, 5, 4.2), c); s.limb(P((L+6, bh+15), (L+13, bh+12.6)), W(5, 2.4), c)
            for q in (-2.2, 1.2):
                s.limb(P((L+6+q*.3, bh+17), (L+3+q*2, bh+24), (L+7+q*3, bh+31)), W(1.5, 1.3, .7), GOLD)
                for b, h_ in ((21, 5), (25, 6), (28, 4.5)): s.limb(P((L+4.2+q*1.8, bh+b), (L+4.2+q*1.8+h_*.8, bh+b+h_*.75)), W(1.1, .5), GOLD)
            s.limb(P((L+4.6, bh+16), (L+.6, bh+18.4)), W(2, .7), c); s.limb(P((-L-3, bh+3), (-L-6.6, bh+1)), W(2.6, 1), CREAM); hx, hy = L+8, bh+15
        elif kind == 'horse':
            s.limb(P((L, bh+2), (L+5.5, bh+9), (L+7.5, bh+13.6)), W(9.5, 6.4, 5), c); s.limb(P((L+7, bh+14), (L+14, bh+9)), W(5.4, 3), c); s.limb(P((L+6, bh+16), (L+6.6, bh+19)), W(1.8, .5), c); s.limb(P((L-1, bh+7), (L+2.6, bh+12.4), (L+5, bh+16.6)), W(3, 2.4, 1.2), trim, None); s.limb(P((-L-3, bh+3), (-L-9, bh+1), (-L-11, bh-8)), W(2.4, 3.6, .8), trim); hx, hy = L+8.6, bh+13.6
        elif kind == 'boar':
            s.limb(P((L-2, bh+1.6), (L+7, bh-.4), (L+13, bh-4)), W(13, 9, 3.4), c); s.limb(P((L+10, bh-4), (L+11.8, bh-.2)), W(1.2, .4), CREAM); s.limb(P((L+3, bh+5), (L+2, bh+9)), W(3, .7), c); s.limb(P((-L-3, bh+3), (-L-7, bh+5), (-L-6, bh+1)), W(1.2, 1, .7), c); hx, hy = L+7, bh+.6
            for q in np.linspace(-L, L+2, 15): s.limb(P((q, bh+6.6), (q-1.2, bh+11)), W(1.2, .4), trim, None)
        else:
            up = kind == 'wolf'; s.limb(P((L-1, bh+1.6), (L+5, bh+5.5+up*3)), W(7.4, 5.2), c); hy_ = bh+7+up*4; s.limb(P((L+4.4, hy_), (L+9.5, hy_-.6+up*4.4)), W(5.4, 2.6), c); s.limb(P((L+6, hy_-2+up*1.4), (L+11.6, hy_-2.6+up*4.6)), W(2.2, 1), c)
            s.limb(P((L+3.6, hy_+2), (L+1.6, hy_+5.6)), W(2.4, .5), c); s.limb(P((-L-2, bh+2), (-L-8, bh+(5 if kind == 'hound' else -1)), (-L-11, bh+(10 if kind == 'hound' else -7))), W(3+up, 2.4+up*2.4, .7), c); hx, hy = L+5.6, hy_+.6
            if kind == 'hound': s.limb(P((L+1.5, bh+2.6), (L+4.4, bh+6.4)), W(1.4, 1.4), GOLD, None)
        e = P((hx, hy))[0]; s.dot(e[0], e[1], .95*k, CREAM); s.dot(e[0], e[1], .45*k, BROWN)
        for a, t_ in ((-L, 1), (L-1, -1)): q = P((a, bh+.6))[0]; s.curl(q[0], q[1], bw*.62*k, trim, t_*f, 0, .85*k)
        for a in np.linspace(-L*.45, L*.45, 4): q = P((a, bh+.8))[0]; s.dot(q[0], q[1], .8*k, trim)
    def bird(s, x, y, k, f, c, trim):
        P = lambda *q: [(x+f*a*k, y-b*k) for a, b in q]; W = lambda *w: [v*k for v in w]
        for q in (-1, 2.4): s.limb(P((q, 6), (q+.6, .4)), W(1, .9), GOLD, None); s.limb(P((q-1, .2), (q+3, .2)), W(.8, .8), GOLD, None)
        for j, (a, b) in enumerate(((-15, 14), (-17, 10.5), (-16.4, 7))): s.limb(P((-4, 8.6), (-10, 11-j), (a, b)), W(3, 2.6, 1), trim if j % 2 else c)
        s.limb(P((-5, 9), (0, 9), (5, 12), (7, 17)), W(5, 9, 7, 4), c); s.limb(P((-7, 10), (-1, 10.4), (3, 11.6)), W(1.6, 5.4, 3), trim); s.curl(*P((1.4, 11.2))[0], 1.9*k, CREAM, f, 0, .7*k); s.limb(P((8.4, 17.6), (12.6, 16)), W(2, .5), GOLD); s.dot(*P((7.4, 17.8))[0], .8*k, CREAM); s.dot(*P((7.4, 17.8))[0], .35*k, BROWN); s.limb(P((5.6, 19), (3.6, 22.4)), W(1.6, .5), GOLD, None)
    def tree(s, x, y, k, c, fruit):
        s.limb([(x, y), (x-1*k, y-12*k), (x+.6*k, y-26*k)], [4*k, 2.6*k, 1.6*k], BROWN, NAVY)
        for a, b, m in ((-1, 10, 13), (1, 13, 14), (-1, 18, 11), (1, 21, 10), (-1, 25, 6), (1, 27, 6)):
            tip = (x+a*m*k, y-(b+7)*k); s.limb([(x, y-b*k), (x+a*m*.55*k, y-(b+2)*k), tip], [1.6*k, 1.3*k, .8*k], BROWN, None)
            for q in (.45, .72, 1): lx, ly = x+a*m*q*k, y-(b+1+6*q*q)*k; s.limb([(lx, ly), (lx+a*2.6*k, ly-3.8*k)], [3*k, .6*k], c, NAVY, .4); s.limb([(lx, ly), (lx+a*2.6*k, ly+2.6*k)], [2.6*k, .6*k], c, NAVY, .4)
            s.dot(tip[0], tip[1], 1.7*k, fruit, BROWN)
    def scroll(s, y, amp, per, c, leaf, fruit, x0=0, x1=150):
        q = np.linspace(x0, x1, 400); s.d.line([(a*S, (y+amp*np.sin(2*pi*a/per))*S) for a in q], c, int(1.5*S), joint='curve')
        for i in range(int((x1-x0)/per*2)+1):
            cx = x0+per*(i/2+.25); u = 1 if i % 2 == 0 else -1; s.curl(cx, y-u*amp*.15, amp*.86, c, u, -u*pi/2+pi, 1.1); s.dot(cx, y-u*amp*.15, amp*.24, fruit, BROWN)
            for d in (-1, 1): lx = cx+d*per*.25; s.limb([(lx, y), (lx+d*per*.05, y+u*amp*.45), (lx+d*per*.02, y+u*amp*.95)], [.5, amp*.3, .4], leaf, NAVY, .4)
    def border(s, field, a, b, kind):
        w = 9
        for box in ((0, 0, 150, w), (0, 100-w, 150, 100), (0, 0, w, 100), (150-w, 0, 150, 100)): s.d.rectangle([v*S for v in box], field)
        for r in (w, w-1.6): s.d.rectangle([r*S, r*S, (150-r)*S, (100-r)*S], outline=a, width=int(.8*S))
        run = [(x, w/2-.8, 0) for x in np.arange(4.5, 150, 6.13)]+[(x, 100-w/2+.8, 0) for x in np.arange(4.5, 150, 6.13)]+[(w/2-.8, y, 1) for y in np.arange(10, 94, 6.2)]+[(150-w/2+.8, y, 1) for y in np.arange(10, 94, 6.2)]
        for i, (x, y, t) in enumerate(run):
            if kind == 0: s.poly([(x-3, y), (x, y-2.6), (x+3, y), (x, y+2.6)], a if i % 2 else b); s.dot(x, y, .8, field)
            elif kind == 1:
                for q in (-1, 1): s.limb([(x-3, y-q*2) if not t else (x-q*2, y-3), (x+3, y+q*2) if not t else (x+q*2, y+3)], [1.4, 1.4], a if q > 0 else b, field, .4)
            else: s.curl(x, y, 2.6, a if i % 2 else b, 1 if i % 2 else -1, i, .9)
    def rider(s, x, y, k, f, coat):
        s.beast(x, y, k, f, CREAM if coat == RED else GOLD, coat, 'horse'); P = lambda *q: [(x+f*a*k, y-b*k) for a, b in q]; W = lambda *w: [v*k for v in w]
        s.limb(P((-3, 25), (2, 19), (1, 11)), W(5, 3.6, 2), BLUE if coat == RED else RED); s.limb(P((-3, 25), (-3, 38)), W(6.5, 7.4), coat); s.limb(P((-3.4, 36), (-10, 32), (-13, 24)), W(6, 7, 1), NAVY); s.dot(*P((-2, 44.4))[0], 3.2*k, PINK, BROWN); s.limb(P((-4.6, 47), (-2, 48.6), (1, 46.6)), W(1.6, 3, 1), GOLD); s.limb(P((-3, 38), (3, 35), (7, 37)), W(3, 2.4, 1.8), coat); s.limb(P((-16, 30.4), (24, 43)), W(.9, .9), BROWN, None); s.limb(P((24, 43), (30, 45)), W(2.8, .3), CREAM)
        s.dot(*P((-.6, 31))[0], 5.6*k, RED if coat != RED else GOLD, BROWN); s.ring(*P((-.6, 31))[0], 3.6*k, CREAM, .8*k); s.dot(*P((-.6, 31))[0], 1.2*k, CREAM)
    def done(s, seed):
        a = np.asarray(s.im.resize((512, 341), Image.BOX), float)/255; pal = np.array([RED, DEEP, BLUE, NAVY, CREAM, GOLD, GREEN, BROWN, PINK], float)/255; k = ((a[:, :, None]-pal)**2).sum(-1).argmin(-1); r = np.random.default_rng(seed); a = pal[k]
        a *= 1+.055*r.standard_normal((341, 512, 1))+.045*r.standard_normal((341, 1, 1))                          # each pick its own dip of dye
        a = np.repeat(np.repeat(a, 2, 1), 2, 0); return np.pad(a, ((0, 1), (0, 0), (0, 0)), 'edge')[:682+1], np.repeat(np.repeat(k, 2, 1), 2, 0)

def cloth():
    c = []
    a = Cloth(BLUE)                                                                                               # the ship
    for j in range(4):
        x = np.linspace(0, 150, 300); y = 76+j*5+2.3*np.sin(x*.42+j*1.6); a.poly(list(zip(x, y))+[(150, 100), (0, 100)], (NAVY, GREEN, NAVY, DEEP)[j], CREAM, .8)
    for x, y, f in ((26, 85, 1), (72, 88, -1), (118, 84, 1)): a.limb([(x-f*7, y), (x, y-1), (x+f*7, y)], [.8, 4.6, 1.4], CREAM); a.limb([(x-f*7, y), (x-f*10.5, y-2.6)], [.8, 2.4], CREAM); a.limb([(x-f*7, y), (x-f*10.5, y+2.6)], [.8, 2.4], CREAM); a.dot(x+f*5, y-.8, .7, NAVY)
    hull = [(27, 55), (36, 64), (52, 69), (75, 71), (98, 69), (114, 64), (123, 55), (118, 72), (104, 79), (75, 81), (46, 79), (32, 72)]; a.poly(hull, GOLD, BROWN, 1.1)
    for q in (.33, .66): a.d.line([((x1*(1-q)+x2*q)*S, (y1*(1-q)+y2*q)*S) for (x1, y1), (x2, y2) in zip(hull[:7], hull[:6:-1]+[hull[7]])][1:6], BROWN, int(.8*S))
    for f in (1, -1): cx = 75+f*48; a.limb([(cx, 57), (cx+f*4.6, 44), (cx+f*1, 34), (cx-f*3, 31)], [5, 3.6, 3, 3.6], GOLD); a.limb([(cx-f*1, 31), (cx+f*7, 32.4)], [4, 1], GOLD); a.dot(cx+f*1, 30.8, .8, NAVY); a.curl(cx-f*4, 27.6, 2.2, RED, f)
    a.limb([(75, 70), (75, 15)], [2, 1.6], BROWN, NAVY)
    sail = [(48, 20), (61, 17.6), (75, 17), (89, 17.6), (102, 20), (99, 36), (103, 52), (89, 55.6), (75, 56.4), (61, 55.6), (47, 52), (51, 36)]; a.poly(sail, CREAM, BROWN, 1)
    for i in range(3): x = 54+i*15.4; a.poly([(x, 18.4), (x+7, 17.6), (x+7, 55.8), (x, 54.6)], RED)
    for x in (39, 111): a.d.line([(75*S, 16*S), (x*S, 65*S)], NAVY, int(.7*S))
    for i in range(9):
        x = 42+i*8.2; y = 66.5+3.6*(1-((i-4)/4.4)**2); a.limb([(x+1, y-10), (x+1, y-3)], [4.4, 5], (RED, GREEN, CREAM)[i % 3]); a.dot(x+1, y-13.4, 2.4, PINK, BROWN); a.dot(x, y, 4.3, (RED, CREAM, GREEN)[i % 3], BROWN); a.dot(x, y, 1.3, GOLD)
    a.dot(24, 24, 6, GOLD, BROWN); a.ring(24, 24, 3.4, RED, .9)
    for q in range(12): t = q*pi/6; a.limb([(24+8*np.cos(t), 24+8*np.sin(t)), (24+11.5*np.cos(t), 24+11.5*np.sin(t))], [1.6, .4], GOLD, None)
    a.bird(126, 24, .62, -1, CREAM, RED); a.border(DEEP, GOLD, CREAM, 1); c.append(a)
    a = Cloth(DEEP)                                                                                               # the hart and the hounds
    a.poly([(0, 82), (30, 79), (70, 82), (110, 79), (150, 82), (150, 100), (0, 100)], GREEN, GOLD, .8); a.tree(20, 82, 1.35, GREEN, GOLD); a.tree(132, 82, 1.35, GREEN, GOLD); a.beast(80, 81, 1.18, 1, CREAM, RED, 'stag'); a.beast(40, 84, .80, 1, BLUE, GOLD, 'hound'); a.beast(112, 64, .62, -1, BLUE, GOLD, 'hound') if 0 else None; a.beast(62, 89, .62, 1, GOLD, DEEP, 'hound')
    for x, y in ((47, 24), (58, 36), (118, 22), (40, 46), (66, 18), (108, 34)): [a.dot(x+2*np.cos(t), y+2*np.sin(t), 1.2, PINK) for t in np.arange(0, 6.2, pi/2)]; a.dot(x, y, 1, GOLD)
    a.border(NAVY, CREAM, GOLD, 0); c.append(a)
    a = Cloth(CREAM); a.scroll(37, 17, 43, GREEN, GREEN, RED, 9, 141)                                              # the vine and its birds
    for x in (30, 73.5, 117): a.bird(x, 89, .92, 1 if x < 74 else -1, BLUE if x != 73.5 else RED, GOLD)
    a.d.rectangle([9*S, 60*S, 141*S, 63*S], RED); [a.dot(x, 61.5, .9, GOLD) for x in np.arange(11, 141, 4)]; a.border(RED, GOLD, CREAM, 2); c.append(a)
    a = Cloth(NAVY); a.poly([(0, 84), (60, 80), (150, 85), (150, 100), (0, 100)], GREEN, GOLD, .8); a.tree(75, 84, 1.9, GREEN, GOLD); a.beast(39, 85, 1.12, 1, BROWN, GOLD, 'boar'); a.beast(112, 85, 1.12, -1, RED, GOLD, 'boar')    # boars at the oak
    a.bird(38, 46, .74, 1, CREAM, RED); a.bird(112, 46, .74, -1, CREAM, RED); a.border(RED, CREAM, GOLD, 1); c.append(a)
    a = Cloth(RED); a.poly([(0, 85), (75, 82), (150, 85), (150, 100), (0, 100)], DEEP, GOLD, .8); a.rider(45, 85, .98, 1, BLUE); a.rider(103, 85, .98, 1, GREEN); [a.bird(x, 34, .62, 1, CREAM, BLUE) for x in (26, 74, 122)]; [(a.dot(x, 24, 3.4, GOLD, BROWN), a.dot(x, 24, 1.3, DEEP)) for x in (50, 98)]; a.border(NAVY, GOLD, CREAM, 0); c.append(a)                  # the king's riders
    a = Cloth(GOLD)                                                                                                # wolves in rings
    for j in range(2):
        for i in range(3):
            x, y = 31+i*44, 30+j*41; a.dot(x, y, 19, NAVY if (i+j) % 2 else DEEP, BROWN); a.ring(x, y, 19, CREAM, 1.4); a.ring(x, y, 16.8, GOLD, .7); a.beast(x-(1 if (i+j) % 2 else -1)*1.4, y+11.4, .60, 1 if (i+j) % 2 else -1, CREAM, RED, 'wolf')
    for i in range(4):
        for j in range(3): x, y = 9+i*44, 9.5+j*41; [a.limb([(x, y), (x+5.5*np.cos(t), y+5.5*np.sin(t))], [1, 3.4], RED) for t in np.arange(pi/4, 6.2, pi/2)]; a.dot(x, y, 1.8, CREAM, BROWN)
    a.border(DEEP, GOLD, CREAM, 2); c.append(a)
    n = 2048; rgb = np.zeros((n, n, 3)); h = np.zeros((n, n))
    for i, k in enumerate(c):
        p, ink = k.done(i); y, x = (i//2)*683, (i % 2)*1024; m = min(p.shape[0], n-y, ink.shape[0]); rgb[y:y+m, x:x+1024] = p[:m]; h[y:y+m, x:x+1024] = np.array([0, 0, 0, 0, 1, 1.1, .8, .3, 1])[ink[:m]]*.0011
    fade = fractal(n, 4, 3, 5); rgb = mix(rgb, np.broadcast_to(col(150, 128, 98), rgb.shape), .20+.06*np.clip(fade, -1, 2)); rgb *= .92*(1+.05*fractal(n, 12, 9, 4))[..., None]
    save('Cloth', rgb, blur(h, 1)+.0002*noise(n, 300, 60, 4), .07, 5.4)
for k in sys.argv[1:] or ('carved', 'cloth'): globals()[k]()
