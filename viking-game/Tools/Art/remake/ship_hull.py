"""Hull (Clinker.obj) and deck (HullDeck.obj). blender -b -t 8 -P ship_hull.py"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ship_lib import *
rng = np.random.default_rng(794)
SHOT = 2.45                                                       # rows of the post sheet: metres of post along U
THOLES = (-3.92, -2.35, -.75, .60, 2.07, 3.92)
def post_uv(row, d, c): return np.stack(np.broadcast_arrays((d-row*SHOT)[:, None]/SHOT, (row+.012+.976*c[None])/5), -1)
def post_part(b, which, mat, rows):
    P, d, c = post(which, 260 if which == 'stern' else 130, 26)
    if which == 'stern': P = P[:, ::-1]
    for k, r in enumerate(rows):                                  # the long stern post is folded into rows of the sheet
        i = np.where((d >= k*SHOT-1e-6) & (d <= (k+1)*SHOT+(d[1]-d[0])*.99))[0]
        if len(i) < 2: continue
        q = d[i].copy(); q[-1] = min(q[-1], (k+1)*SHOT); Q = P[i].copy()
        if q[-1] == (k+1)*SHOT: f = (q[-1]-q[-2])/(d[i[-1]]-d[i[-2]]); Q[-1] = Q[-2]+(Q[-1]-Q[-2])*f
        if k: q = np.r_[k*SHOT, q]; j = i[0]; f = (k*SHOT-d[j-1])/(d[j]-d[j-1]); Q = np.concatenate([(P[j-1]+(P[j]-P[j-1])*f)[None], Q])
        uv = np.stack(np.broadcast_arrays((q-k*SHOT)[:, None]/SHOT, (r+.012+.976*(c if which == 'bow' else c[::-1])[None])/5), -1); b.grid(Q, uv, mat)
    return P, d

if __name__ == '__main__':
    clear(); b = Build('Clinker', ['Oak', 'Pale', 'Amber', 'Dark', 'Iron', 'Stern'])
    t = np.linspace(-1, 1, 113); t = np.sign(t)*(1-(1-np.abs(t))**1.25); fade = np.clip((1-np.abs(t))/.03, 0, 1)
    def skin(t, g, off): f = np.clip((1-np.abs(t))/.03, .12, 1); return surf(t, g)+normal(t, g)*(off*f)[..., None]
    for j in range(N):
        a, c = plank(j); T, L = run(j); sm = np.interp(np.abs(t), T, L); wob = .0022*np.sin(sm*1.7*np.sign(t)+j*2.1)+.0014*np.sin(sm*4.3+j)
        rows = [(-.02, 0.), (0., TH-.005), (.035, TH*.965), (.25, TH*.75), (.55, TH*.45), (1., 0.)]
        P = np.stack([skin(t, np.full_like(t, a+(c-a)*max(v, 0)), o+wob*(v >= 0)) for v, o in rows], 1)
        for sgn, r0 in ((1, 0), (-1, 10)):                        # bow half, stern half: two rows of the sheet
            i = np.where(t*sgn >= -1e-9)[0]; s = sm[i]; row = r0+j
            uv = np.stack(np.broadcast_arrays((s/HALF)[:, None], np.array([(row+.03+.94*max(v, -.022))/20 for v, _ in rows])[None]), -1); st = len(b.v); b.grid(P[i], uv, 'Oak', flip=True); b.mirror(st)
        inner = np.stack([skin(t, np.full_like(t, a+(c-a)*v), o) for v, o in ((0, 0.), (.5, -TH*.5), (1, -TH))], 1); st = len(b.v)
        b.grid(inner, strip(f'in{j%3}', np.array([0, .5, 1])[None], (sm*np.sign(t)+j*1.37)[:, None]), 'Pale'); b.mirror(st)
        if j >= 2:                                                # rivets along the lap; the deep ones are only painted
            for sgn in (1, -1):
                s = np.arange(RIVET/2, L[-1]-.10, RIVET)+rng.normal(0, .006, len(np.arange(RIVET/2, L[-1]-.10, RIVET))); u = sgn*np.interp(s, L, T); g = np.full_like(u, a+(c-a)*RV)
                p = skin(u, g, np.full_like(u, TH*.9)); st = len(b.v); b.dome(p, normal(u, g), rng.uniform(.0095, .0125, len(u)), 'Iron', 5, .42); b.mirror(st)
    # keel, and the inboard stem apron
    z = np.linspace(-4.75, 4.75, 40); b.bar(np.stack([z*0, np.full_like(z, -.862), z], 1), .12, .13, 'Dark', 'tar', bevel=.018)
    _, _ = post_part(b, 'stern', 'Stern', (2, 3, 4))
    # gunwale: a rounded cap astride the sheer strake
    u = np.linspace(-.992, .992, 121); r = surf(u, 1.); st = len(b.v); w = np.interp(np.abs(u), [0, .7, 1], [.092, .088, .055]); r = r+np.stack([-.012+0*u, .006+0*u, 0*u], 1)
    side = normal(u, .9)*(1, 0, 1); b.bar(r, w, .048, 'Amber', 'rail', side=side, bevel=.014, u0=0)
    # shield batten outside, inwale and rising stringer inside
    k = np.linspace(-.80, .80, 81); b.bar(surf(k, .915)+normal(k, .915)*(TH*.6+.014), .036, .042, 'Amber', 'frame0', side=normal(k, .915), bevel=.007)
    k = np.linspace(-.90, .90, 81); b.bar(surf(k, .955)-normal(k, .955)*(TH+.018), .036, .06, 'Amber', 'frame1', side=normal(k, .955), bevel=.007)
    # ribs above the deck, joggled close to the planks
    for zz in np.r_[np.arange(-5.85, 6, .78)]:
        y0 = -.12; ys = np.linspace(y0, rail(zz)[1]-.035, 9); x = half(np.full(9, zz), ys)-TH-.026; q = np.stack([x, ys, np.full(9, zz)+rng.normal(0, .004, 9)], 1)
        if x[0] < .12: continue
        b.bar(q, .072+rng.normal(0, .004), .062, 'Amber', f'frame{rng.integers(2)}', side=(0, 0, 1), bevel=.012, ends=False)
        b.dome(np.stack([q[1::2, 0]-.031, q[1::2, 1], q[1::2, 2]], 1), (-1, 0, 0), .011, 'Iron', 5, .25)
    # tholes: a chafing block with a rising horn on its forward side, and a rope grommet round the loom
    for zz in THOLES:
        x, y = 1.59, float(rail(zz)[1])+.029
        q = np.stack([np.full(7, float(rail(zz)[0])-.012), np.full(7, y), np.linspace(zz-.24, zz+.24, 7)], 1); b.bar(q, .066, [.004, .016, .022, .022, .024, .018, .004], 'Amber', 'frame0', side=(1, 0, 0), bevel=.005)
        h = np.array([(0, .0, .105), (0, .06, .098), (0, .12, .085), (0, .175, .055), (0, .205, .012)])+(float(rail(zz)[0])-.012, y, zz); b.bar(h, .05, [.085, .070, .056, .044, .026], 'Amber', 'frame1', side=(1, 0, 0), bevel=.009)
    b.mirror(st)
    o = b.object(); export(o)

    d = Build('HullDeck', ['Oak', 'Pale', 'Amber', 'Dark', 'Iron', 'Rope']); r = d.r
    beams = np.arange(-5.46, 5.5, .78)+.39; beams = np.r_[-5.85, beams[beams < 5.8], 5.85]
    for zz in beams:
        hw = float(half(zz, -.02))-TH
        if hw > .1: d.bar([(-hw, -.035, zz), (0, -.031, zz), (hw, -.035, zz)], .115, .07, 'Dark', 'frame0', side=(0, 0, 1), bevel=.010, ends=False)
    nails = []
    for a, c in zip(beams[:-1], beams[1:]):                       # loose boards between the beams, trimmed to the planking
        a += .060; c -= .060; zs = np.linspace(a, c, 4); hw = half(zs, 0.)-TH-.004; x = -hw.max(); 
        while x < hw.max()-.02:
            w = r.uniform(.17, .25); x1 = min(x+w, hw.max()); x1 = hw.max() if hw.max()-x1 < .07 else x1
            L, R = np.clip(np.full(4, x+.002), -hw, hw), np.clip(np.full(4, x1-.002), -hw, hw)
            if (R-L).max() > .03:
                y = -.002-abs(r.normal(0, .0025)); tilt = r.normal(0, .0016); e = r.normal(0, .003, 2); z2 = zs+np.interp(np.arange(4), [0, 3], e); k = r.integers(5); u0 = r.random()*4; m = ('Oak', 'Pale', 'Amber')[r.integers(3)]; B = .005
                pts = np.stack([np.stack([L, 0*L+y-tilt-.028, z2], 1), np.stack([L, 0*L+y-tilt-B, z2], 1), np.stack([np.minimum(L+B, R), 0*L+y-tilt, z2], 1), np.stack([np.maximum(R-B, L), 0*L+y+tilt, z2], 1), np.stack([R, 0*L+y+tilt-B, z2], 1), np.stack([R, 0*L+y+tilt-.028, z2], 1)], 1)
                cc = (pts[..., 0]-x)/.25; cc[:, 0] -= .06; cc[:, -1] += .06; d.grid(pts, strip(f'deck{k}', np.clip(cc, 0, 1), (z2+u0)[:, None]), m)
                for q in (0, -1): d.grid(np.stack([pts[q, 1:5]+(0, -.028, 0), pts[q, 1:5]]), strip('end', np.array([[.2], [.5]]), (pts[q, 1:5, 0]+u0)[None]), m, flip=q != 0)
                if R[0]-L[0] > .1: nails += [((L[0]+R[0])/2+s, y, zs[0]+.035) for s in (-.05, .05)]
                if R[-1]-L[-1] > .1: nails += [((L[-1]+R[-1])/2+s, y, zs[-1]-.035) for s in (-.05, .05)]
            x = x1
    d.dome(nails, (0, 1, 0), .0085, 'Iron', 5, .25)
    for i, zz in enumerate((-4.6, -3.6, -2.0, 2.5, 3.6, 4.4)):    # thwarts where Sweeps seats the rowers: top at .38
        hw = float(half(zz, .34))-TH-.012; x = np.linspace(-hw, hw, 13); sag = -.004*(1-(x/hw)**2)
        d.bar(np.stack([x, .355+sag, 0*x+zz+.004*np.sin(x*3+i)], 1), .29+.008*np.sin(x*2+i), .05, ('Pale', 'Oak')[i % 2], f'bench{i%2}', side=(0, 0, 1), bevel=.012)
        for s in (-1, 1):
            d.bar([(s*.62, -.01, zz), (s*.62, .16, zz), (s*.62, .331, zz)], [.10, .075, .11], .06, 'Dark', 'frame1', side=(1, 0, 0), bevel=.010, ends=False)
            k = np.array([(hw+.01, .60), (hw-.045, .52), (hw-.10, .445), (hw-.20, .398), (hw-.34, .384)]); d.bar(np.stack([s*k[:, 0], k[:, 1], 0*k[:, 0]+zz-.09], 1), .055, [.05, .062, .066, .045, .016], 'Dark', 'frame0', side=(0, 0, 1), bevel=.008)
        d.dome([(s*(hw-f), .378, zz+o) for s in (-1, 1) for f in (.06, .45) for o in (-.06, .06)], (0, 1, 0), .011, 'Iron', 5, .3)
    for s in (-1, 1):                                             # the riser the thwarts rest on
        z = np.linspace(-5.0, 5.0, 61); x = half(z, .30)-TH-.072; d.bar(np.stack([s*x, 0*z+.300, z], 1), .034, .055, 'Dark', 'frame1', side=(1, 0, 0), bevel=.006)
    st = len(d.v)
    for zz in THOLES:
        a = np.linspace(0, 2*math.pi, 13); c0 = np.array([float(rail(zz)[0])-.012, .655, zz+.035]); d.tube(np.stack([c0[0]+.03*np.sin(a*1), c0[1]+.052*np.sin(a), c0[2]+.078*np.cos(a)], 1), .0085, 'Rope', segs=6, caps=False, uvscale=.08)
    d.mirror(st)
    # steering oar on the starboard quarter (x is minus in this space)
    zz = -5.05; hw = float(rail(zz)[0]); st = len(b.v); top = np.array([-(hw+.16), 1.52, zz-.02]); foot = np.array([-(float(half(zz, -.05))+.20), -.05, zz-.26]); ax = (foot-top)/np.linalg.norm(foot-top)
    d.tube([top+ax*q for q in (0, .1, .5, 1.0, 1.55)], [.038, .040, .043, .047, .050], 'Dark', 'spar', 12); lng = np.linspace(1.45, 3.05, 17); f = (lng-1.45)/1.6
    chord = np.interp(f, [0, .12, .35, .75, .94, 1], [.052, .11, .185, .215, .19, .12]); thick = np.interp(f, [0, .15, .6, 1], [.050, .034, .022, .010]); aft = np.cross(ax, (1, 0, 0)); aft = aft if aft[2] < 0 else -aft
    a = np.linspace(0, 2*math.pi, 21); C = top+ax*lng[:, None]; C = C+aft*(chord*.28)[:, None]
    P = C[:, None]+aft*(np.cos(a)[None]*chord[:, None])[..., None]+np.cross(aft, ax)*(np.sin(a)[None]*thick[:, None])[..., None]; d.grid(P, strip('bench0', .5+.48*np.cos(a)[None], lng[:, None]), 'Dark'); d.grid(np.stack([np.repeat(C[-1:], 21, 0), P[-1]]), strip('end', .5+.4*np.cos(np.stack([a*0+1.57, a])), 1+.2*np.stack([a*0, np.sin(a)])), 'Dark', flip=True)
    til = top+ax*.09; d.tube([til, til+(.25, .02, .05), til+(.62, .05, .16), til+(.98, .06, .28)], [.030, .024, .021, .025], 'Amber', 'spar', 10)
    boss = top+ax*1.12; hx = float(half(boss[2], boss[1]))+.02; d.tube([(-hx+.03, boss[1], boss[2]), (-hx-.03, boss[1], boss[2]), (boss[0]+.035, boss[1], boss[2])], [.105, .10, .060], 'Dark', 'spar', 14)
    for k in range(5):
        a = np.linspace(0, 2*math.pi, 15); o = (k-2)*.021; d.tube(np.stack([boss[0]+.058*np.cos(a), boss[1]+o+.012*np.sin(a), boss[2]+.060*np.sin(a)], 1), .0105, 'Rope', segs=6, caps=False, uvscale=.09)
    y = 1.52-.75; p = top+ax*((1.52-y)/-ax[1]); rx = float(rail(zz)[0])
    for k in range(4):
        a = np.linspace(0, 2*math.pi, 19); cx = (p[0]-rx+.02)/2; d.tube(np.stack([cx+(abs(p[0])-rx+.13)/2*np.cos(a), y-.02+(k-1.5)*.02+0*a, p[2]+.055*np.sin(a)], 1), .010, 'Rope', segs=6, caps=False, uvscale=.09)
    o2 = d.object(); export(o2)
