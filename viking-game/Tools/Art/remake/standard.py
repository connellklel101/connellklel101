"""The wolf standard's embroidery: ochre in R, linen in G, the stitches' light and shade in B.
Laid over the cloth's own UVs (u 0..1.45, v -.36..2.45). Then, in Blender, `standard_mesh.py` puts all the cloth on one dye."""
import math, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, '../../../unity/Assets/_Wolf/Art/Field/WolfStandard_Stitch.png')
W, H, S = 1024, 1984, 2
U0, V0, UW, VH = 0, -.36, 1.45, 2.81
k = W * S / UW
kv = H * S / VH
R, G = Image.new('L', (W * S, H * S)), Image.new('L', (W * S, H * S))
D = {'o': ImageDraw.Draw(R), 'l': ImageDraw.Draw(G)}
px = lambda p: ((p[0] - U0) * k, (VH - (p[1] - V0)) * kv)

def put(points, ch):
    pts = [px(p) for p in points]
    for c, d in D.items(): d.polygon(pts, fill=255 if c == ch else 0)

def stroke(points, w, ch, gap=0):
    pts = [px(p) for p in points]
    def run(d, width, fill):
        d.line(pts, fill=fill, width=max(1, int(width * k)), joint='curve')
        r = width * k / 2
        for x, y in (pts[0], pts[-1]): d.ellipse((x - r, y - r, x + r, y + r), fill=fill)
    if gap:
        for d in D.values(): run(d, w + 2 * gap, 0)
    for c, d in D.items(): run(d, w, 255 if c == ch else 0)

def curve(ctrl, closed=False, n=10):
    P = list(ctrl); m = len(P); out = []
    for i in range(m if closed else m - 1):
        a, b, c, d = (P[(i + j) % m] if closed else P[min(m - 1, max(0, i + j))] for j in (-1, 0, 1, 2))
        for s in range(n):
            t = s / n
            out.append(tuple(.5 * (2 * b[q] + (c[q] - a[q]) * t + (2 * a[q] - 5 * b[q] + 4 * c[q] - d[q]) * t * t + (3 * b[q] - a[q] - 3 * c[q] + d[q]) * t ** 3) for q in (0, 1)))
    return out + ([] if closed else [P[-1]])

C = UW / 2
def both(points): return [[(C + x, y) for x, y in points], [(C - x, y) for x, y in points]]

# plaits: two strands, one over the other by turns
def plait(a, b, amp, turns):
    dx, dy = b[0] - a[0], b[1] - a[1]; L = math.hypot(dx, dy); nx, ny = -dy / L, dx / L
    def at(t, s):
        o = s * amp * math.sin(math.pi * turns * t)
        return a[0] + dx * t + nx * o, a[1] + dy * t + ny * o
    for h in range(turns):                    # strand halves between crossings; the one drawn last lies on top
        for s, ch in ((1, 'l'), (-1, 'o')):
            stroke([at((h + i / 12) / turns, s) for i in range(13)], .017, ch)
    for h in range(turns + 1):
        s, ch = ((1, 'l'), (-1, 'o'))[h % 2]
        t0 = max(0, h - .3) / turns; t1 = min(turns, h + .3) / turns
        stroke([at(t0 + (t1 - t0) * i / 8, s) for i in range(9)], .017, ch, .008)

for x in (.115, 1.335): plait((x, .06), (x, 2.40), .032, 26)
for y in (.115, 2.325): plait((.235, y), (1.215, y), .036, 11)
for x in (.018, .200, 1.25, 1.432): stroke([(x, .02), (x, 2.43)], .024, 'o', .006)
for y in (.018, .215, 2.215, 2.432): stroke([(.018, y), (1.432, y)], .024, 'o', .006)
for x in (.232, 1.218): stroke([(x, .25), (x, 2.18)], .007, 'l')
for y in (.247, 2.183): stroke([(.232, y), (1.218, y)], .007, 'l')

# the wolf's head
half = [(0, 1.545), (.05, 1.60), (.115, 1.615), (.18, 1.655), (.27, 1.80), (.345, 1.925), (.375, 1.76), (.372, 1.60), (.425, 1.50), (.375, 1.505), (.425, 1.385), (.355, 1.40),
        (.375, 1.285), (.29, 1.315), (.275, 1.215), (.205, 1.255), (.145, 1.165), (.115, 1.055), (.06, 1.005), (0, .995)]
head = [(C + x, y) for x, y in half] + [(C - x, y) for x, y in half[-2:0:-1]]
put(head, 'l'); stroke(head + head[:2], .020, 'o')
for ear in both([(.262, 1.715), (.328, 1.835), (.340, 1.66), (.285, 1.60)]): put(ear, None); stroke(ear + ear[:1], .008, 'o')
for eye in both(curve([(.075, 1.415), (.12, 1.462), (.19, 1.485), (.225, 1.50), (.205, 1.445), (.15, 1.405)], True)): put(eye, None); stroke(eye + eye[:1], .013, 'o')
for e in (C - .148, C + .148): x, y = px((e, 1.447)); D['o'].ellipse((x - .020 * k, y - .024 * k, x + .020 * k, y + .024 * k), fill=255)
for brow in both(curve([(.045, 1.445), (.10, 1.505), (.19, 1.535), (.27, 1.56)])): stroke(brow, .012, None); stroke(brow, .007, 'o')
for line in both(curve([(.062, 1.40), (.080, 1.28), (.098, 1.18), (.085, 1.12)])): stroke(line, .013, None)
for tuft in both([(.30, 1.44), (.345, 1.45)]) + both([(.27, 1.365), (.315, 1.355)]) + both([(.215, 1.30), (.25, 1.285)]): stroke(tuft, .008, 'o')
stroke([(C, 1.535), (C, 1.43)], .009, 'o')
nose = curve([(C - .068, 1.158), (C, 1.176), (C + .068, 1.158), (C + .042, 1.108), (C, 1.082), (C - .042, 1.108)], True); put(nose, None); stroke(nose + nose[:1], .010, 'o')
stroke([(C, 1.082), (C, 1.045)], .010, None)
for lip in both(curve([(0, 1.045), (.04, 1.032), (.085, 1.068)])): stroke(lip, .010, None)

# the looped square below it, over and under by turns
cx, cy, a, r = C, .625, .115, .088
def knot():
    pts = []
    for q in range(4):
        th = math.pi / 2 * q; cs, sn = math.cos(th), math.sin(th)
        turn = lambda x, y: (cx + x * cs - y * sn, cy + x * sn + y * cs)
        pts += [turn(-a + 2 * a * i / 16, -a) for i in range(17)]
        # out past the corner, round, and back down the next side
        pts += [turn(a + r - r * math.cos(t + math.pi / 2), -a - r + r * math.sin(t + math.pi / 2)) for t in np.linspace(0, 1.5 * math.pi, 28)]
    return pts
K = knot(); stroke(K + K[:2], .044, 'o'); stroke(K + K[:2], .010, 'l')
for q in range(4):
    th = math.pi / 2 * q; cs, sn = math.cos(th), math.sin(th)
    turn = lambda x, y: (cx + x * cs - y * sn, cy + x * sn + y * cs)
    seg = [turn(a - .05 + .1 * i / 6, -a) for i in range(7)]
    pts = [px(p) for p in seg]
    for d in D.values(): d.line(pts, fill=0, width=int(.062 * k))
    seg = [turn(a - .062 + .124 * i / 6, -a) for i in range(7)]; pts = [px(p) for p in seg]
    D['o'].line(pts, fill=255, width=int(.044 * k)); D['o'].line(pts, fill=0, width=int(.010 * k)); D['l'].line(pts, fill=255, width=int(.010 * k))
for s in (-1, 1):
    x0 = C + s * .30
    dia = [(x0, .70), (x0 + .05, .625), (x0, .55), (x0 - .05, .625)]; stroke(dia + dia[:2], .014, 'l')
    stroke([(x0 + s * .08, .625), (x0 + s * .16, .625)], .012, 'o')
sun = [(C + .055 * math.cos(t), 2.055 + .055 * math.sin(t)) for t in np.linspace(0, 2 * math.pi, 40)]
stroke(sun, .012, 'o')
for i in range(12):
    t = i * math.pi / 6; stroke([(C + .078 * math.cos(t), 2.055 + .078 * math.sin(t)), (C + (.115 if i % 3 else .135) * math.cos(t), 2.055 + (.115 if i % 3 else .135) * math.sin(t))], .010, 'l')
x, y = px((C, 2.055)); D['l'].ellipse((x - .022 * k, y - .022 * k, x + .022 * k, y + .022 * k), fill=255)

# the tails' bands
for i, y in enumerate((-.155, -.23, -.135, -.09, -.20, -.21, -.10, -.12, -.23, -.17, -.08)):
    u = i * .1318; put([(u, y), (u + .1318, y), (u + .1318, y - .022), (u, y - .022)], 'o'); put([(u, y - .034), (u + .1318, y - .034), (u + .1318, y - .044), (u, y - .044)], 'l')

r8, g8 = (np.asarray(i.resize((W, H), Image.LANCZOS), np.float32) / 255 for i in (R, G))
any_ = np.clip(r8 + g8, 0, 1)
yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
rng = np.random.default_rng(7); wob = np.asarray(Image.fromarray((rng.random((62, 32)) * 255).astype(np.uint8)).resize((W, H), Image.BICUBIC), np.float32) / 255
stitch = .5 + .5 * np.sin((xx * .62 + yy * .78) * 1.15 + wob * 9)          # satin stitches lie across the shapes
soft = np.asarray(Image.fromarray((any_ * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(3.2)), np.float32) / 255
raised = np.clip((soft - .5) * 2, 0, 1)                                     # full in the middle, falling at the hem
shade = np.where(any_ > .5, .60 + .24 * raised + .16 * stitch, 1 - .55 * np.clip(soft * 1.7, 0, 1))  # and a thin shadow on the cloth
Image.fromarray((np.dstack([r8, g8, np.clip(shade, 0, 1)]) * 255).astype(np.uint8)).save(OUT)
if len(sys.argv) > 2:
    c = np.array([.42, .05, .05]) * (1 - any_)[..., None] + np.array([.9, .62, .2]) * r8[..., None] + np.array([.92, .86, .7]) * g8[..., None]
    Image.fromarray((np.clip(c * shade[..., None], 0, 1) * 255).astype(np.uint8)).save(sys.argv[2])
