"""Anatomy: the lying wolfhound and the standing wolf as signed-distance parts. Head parts are in centimetres in the head's
own frame: u forward along the muzzle, v to the side, w up, origin midway between the eyes."""
import numpy as np
from hound_sdf import *
G = .02                                                      # the old model rests here, not at 0

class Head:
    def __init__(s, o, u, scale=.01): s.f = Frame(o, u); s.s = scale
    def p(s, u, v, w): return s.f.w(u*s.s, v*s.s, w*s.s)
    def dir(s, u, v, w): return unit(np.array([u, v, w], float) @ s.f.A)
    def ell(s, c, r, turn=None):
        A = s.f.A
        if turn is not None:                                 # first axis along turn
            a = unit(turn); b = unit(np.cross((0, 0, 1), a)); A = np.array([a, b, np.cross(a, b)]) @ s.f.A
        return ell(s.p(*c), np.array(r, float)*s.s, A)
    def cap(s, a, b, ra, rb, flat=None): return cap(s.p(*a), s.p(*b), ra*s.s, rb*s.s, flat)
    def loft(s, u, *t, n=2.2): return loft(s.f, np.array(u)*s.s, *(np.array(x, float)*s.s for x in t), n=n)

class Eye:
    """Ball, gaze axes and the almond between the lids. az, el: radians round the ball."""
    def __init__(s, H, c, gaze, R, tilt, az, up, dn, side):
        s.c = H.p(*c); s.R = R*H.s; s.g = H.dir(*gaze); upv = H.dir(0, 0, 1); lat = unit(np.cross(upv, s.g))*1.
        lat = lat if lat @ H.dir(0, side, 0) > 0 else -lat   # points to the outer corner
        t = np.radians(tilt); u0 = unit(np.cross(s.g, lat)); u0 = u0 if u0 @ upv > 0 else -u0
        s.a = np.cos(t)*lat+np.sin(t)*u0; s.b = -np.sin(t)*lat+np.cos(t)*u0; s.side = side
        s.az, s.up, s.dn = np.radians((az, up, dn))
    def sph(s, P):
        q = [P[k]-s.c[k] for k in range(3)]; d = lambda n: sum(q[k]*n[k] for k in range(3))
        x, y, z = d(s.a), d(s.b), d(s.g); r = np.sqrt(x*x+y*y+z*z)+1e-9
        return np.arctan2(x, z), np.arcsin(np.clip(y/r, -1, 1)), r
    def edge(s, az):
        q = np.clip(np.abs(az)/s.az, 0, 1); lean = 1-.18*np.clip(az/s.az, -1, 1)          # fuller toward the inner corner
        k = np.clip(1-q**2.3, 0, 1); return s.up*k*lean, -s.dn*k*(2-lean)
    def opening(s):
        def f(P):
            az, el, r = s.sph(P); U, L = s.edge(az); d = np.maximum(el-U, L-el)*np.minimum(r, s.R*1.6)
            return np.maximum(np.maximum(d, (np.abs(az)-s.az)*s.R), np.maximum(s.R*.8-r, r-s.R*1.75))
        e = np.full(3, s.R*2.2); return f, s.c-e, s.c+e
    def point(s, az, el, r): az, el, r = (np.asarray(x, float)[..., None] for x in (az, el, r)); return s.c+r*(np.cos(el)*np.sin(az)*s.a+np.sin(el)*s.b+np.cos(el)*np.cos(az)*s.g)

def ear(H, mid, wide, hw, side, thick=.26, cup=.45, tag='ear'):
    """A leaf along mid (points), wide = its width direction at each point; two tilted halves make the cup."""
    from numpy import interp
    m = np.array(mid, float)*(1, side, 1); wd = np.array(wide, float)*(1, side, 1); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(m, axis=0), axis=1))]
    n = 34; C = np.stack([smooth_table(L, m[:, k], 400)[1][np.linspace(0, 399, n).astype(int)] for k in range(3)], 1); q = np.linspace(0, L[-1], n)
    W = np.stack([interp(q, L, wd[:, k]) for k in range(3)], 1); H2 = smooth_table(L, np.array(hw, float), 400)[1][np.linspace(0, 399, n).astype(int)]
    T = np.gradient(C, axis=0); out = []
    for c, w, h, t in zip(C, W, H2, T):
        t = unit(t); w = unit(w-t*(w@t)); n = np.cross(t, w)*side
        for e in (-1, 1):
            a = unit(w*np.cos(cup)*e+n*np.sin(cup)); b = np.cross(t, a)
            out.append(ell(H.p(*(c+a*h*.48)), np.array([max(h*.58, .3), thick, 1.3])*H.s, np.array([a, b, t]) @ H.f.A))
    return [(f, a, b) for f, a, b in out]

def paw(m, o, fwd, size, side, tag, front=True, spread=1., turn=0.):
    """o: under the middle of the paw, on the ground. Units: size = 1 for a 10.5 cm paw. Returns claws."""
    f = np.array([fwd[0], -fwd[1], 0]); fr = Frame(o, f); s = .01*size; W = lambda *q: fr.w(*(np.array(q, float)*s))
    m.add(ell(W(-3.2, 0, 3.5), np.array([4.4, 3.0, 2.5])*s, fr.A), k=.018, tag=tag); claws = []
    for lat, back in ((-1.33, .25), (1.33, 0), (-3.15, 2.1), (3.15, 1.8)):
        l = lat*spread*(1 if front else .9); K = (1.75-back, l*.97, 3.95-abs(lat)*.12); T = (4.0-back, l*1.04, 1.5); r = 1.36 if abs(lat) < 2 else 1.24
        toe = Model(); toe.k = .006*size
        toe.add(cap(W(-2.6, l*.62, 3.4), W(*K), 1.25*s, r*s), cap(W(*K), W(*T), r*s, r*.93*s), ell(W(T[0]-.35, T[1], 1.05), np.array([1.65, 1.15, 1.05])*s, fr.A))
        lo = np.min([p[2] for p in toe.parts], 0); hi = np.max([p[3] for p in toe.parts], 0)
        def whole(P, parts=toe.parts):
            d = None
            for op, g, a, b, k, _ in parts: e = g(P).astype(F); d = e if d is None else Model.join('+', d, e, k)
            return d
        m.add((whole, lo, hi), k=.0035*size, tag=tag)
        claws.append((W(T[0]+.75, T[1], 1.75), W(T[0]+1.75, T[1]*1.02, 1.35), W(T[0]+2.3, T[1]*1.03, .45), .42*s))
    m.add(ell(W(-1.2, 0, 1.05), np.array([1.9, 2.1, 1.05])*s, fr.A), k=.006, tag=tag)
    if front: m.add(ell(W(-7.2, .5*side, 1.4), np.array([.9, .8, .8])*s, fr.A), k=.008, tag=tag)          # stopper pad
    return claws

def head(m, H, p):
    """p: the numbers that make a hound or a wolf."""
    m.k = .012*H.s*100; m.tag = 'head'
    m.add(H.loft(*p['skull'], n=2.15))
    m.tag = 'jaw'; m.add(H.loft(*p['jaw'], n=2.2), k=p.get('jawk', .004)); m.tag = 'head'
    for sd in (-1, 1):
        for c, r, turn, k in p['bumps']: m.add(H.ell((c[0], c[1]*sd, c[2]), r, None if turn is None else (turn[0], turn[1]*sd, turn[2])), k=k)
    # Nose leather, pushed into the muzzle's end, wings round the nostrils
    n = p['nose']; m.tag = 'nose'
    m.add(H.ell((n[0], 0, n[1]), (n[2], n[3], n[4])), H.ell((n[0]-1., 0, n[1]+.25), (n[2], n[3]*.9, n[4]*.95)), k=.0045)
    for sd in (-1, 1):
        m.add(H.ell((n[0]+.35*n[2], sd*n[3]*.56, n[1]-.12), (n[2]*.75, n[3]*.5, n[4]*.78)), k=.004)
        x = n[0]+n[2]; h = n[4]; y = n[3]*sd
        m.cut(*[H.cap((x-.02, y*.40, n[1]-.02*h), (x-.28, y*.62, n[1]+.16*h), .19*h, .17*h),
                H.cap((x-.28, y*.62, n[1]+.16*h), (x-.75, y*.88, n[1]-.02*h), .16*h, .10*h),
                H.cap((x-.75, y*.88, n[1]-.02*h), (x-1.45, y*1.10, n[1]-.22*h), .11*h, .10*h),
                H.cap((x-.15, y*.46, n[1]+.02*h), (x-1.5, y*.42, n[1]+.1*h), .17*h, .13*h)], k=.002)
    x = n[0]+n[2]; m.cut(H.cap((x+.1, 0, n[1]+.1), (x-.1, 0, n[1]-n[4]*.9), .11, .11), k=.002); m.groove(H.cap((x-.1, 0, n[1]-n[4]*.8), (p['skull'][0][-1]-.1, 0, p['lip'][1][-1]), .5, .4, ((0, 1, 0), .22)), k=.002)
    m.tag = 'head'
    # Lids: a shell just over the ball, an almond cut through it
    eyes = []
    for sd in (-1, 1):
        e = p['eye']; E = Eye(H, (e['c'][0], e['c'][1]*sd, e['c'][2]), (e['gaze'][0], e['gaze'][1]*sd, e['gaze'][2]), e['R'], e['tilt'], e['az'], e['up'], e['dn'], sd)
        eyes.append(E); m.add(ell(E.c, (E.R+.0021,)*3), k=.006)
        m.cut(ell(E.c, (E.R+.0002,)*3), k=.0006); m.cut(E.opening(), k=.0012)
    # Mouth line
    lu, lw = p['lip']; t = p.get('gap', .09)
    def slab(P):
        u, v, w = H.f.to(P); u = u/F(H.s); w = w/F(H.s); L = np.interp(u, lu, lw).astype(F)
        return np.maximum(np.abs(w-L)-t*ease((u-lu[0])/1.5), lu[0]-u)*F(H.s)
    c = np.array([H.p(u, v, w) for u in (lu[0], lu[-1]+2) for v in (-6, 6) for w in (min(lw)-.3, max(lw)+.3)])
    m.parts.append((p.get('mouth', 'g'), slab, c.min(0), c.max(0), .0016, 'head'))
    for sd in (-1, 1): m.add(*ear(H, *p['ear'], sd, p.get('leaf', .26)), k=.004, tag='earL' if sd > 0 else 'earR')
    if 'concha' in p:
        for sd in (-1, 1):
            for a, b, ra, rb in p['concha']: m.cut(H.cap((a[0], a[1]*sd, a[2]), (b[0], b[1]*sd, b[2]), ra, rb), k=.005)
    return eyes

DOG = dict(
    #        u: occiput ................ eyes ........ stop ............... muzzle end
    skull=((-14.2, -12.5, -9, -5, -1.5, 1.2, 3.4, 6, 10, 13.5, 15.9, 17.0, 17.5),
           (1.6, 3.5, 4.9, 5.1, 4.5, 3.4, 2.45, 2.0, 1.6, 1.25, .9, .1, -1.6),
           (.2, .3, .4, .2, -.1, -.6, -1.0, -1.3, -1.6, -1.7, -1.8, -2.1, -2.3),
           (-3, -4.4, -5, -5, -5, -4.9, -4.8, -4.7, -4.6, -4.5, -4.3, -3.8, -3.0),
           (2.4, 4.1, 5.5, 5.6, 4.9, 4.0, 3.3, 2.95, 2.75, 2.7, 2.35, 1.7, .6)),
    jaw=((-8, -5.5, -2, 2, 6, 10, 13, 14.8, 15.6), (-2, -2, -2.4, -3.4, -4.1, -4.1, -4.1, -4.1, -4.3), (-4, -4.3, -4.6, -4.8, -4.8, -4.75, -4.7, -4.7, -4.7),
         (-5.5, -7.2, -7.6, -7.2, -6.6, -6.25, -6.0, -5.7, -5.1), (3.2, 4.0, 3.7, 3.1, 2.5, 2.15, 1.95, 1.6, .8)),
    bumps=[((-2.6, 4.7, -1.0), (3.9, 1.1, 1.15), (1, -.22, -.05), .012), ((-7.5, 3.9, 2.4), (3.8, 2.0, 2.6), None, .02), ((-5.2, 4.0, -3.4), (3.3, 1.5, 3.1), None, .016),
           ((.6, 3.05, 2.35), (1.9, 1.5, .85), (1, .5, -.25), .010), ((12.6, 1.75, -3.0), (3.1, 1.15, 1.6), None, .010), ((3.6, 2.5, -1.3), (3.2, .9, 1.2), (1, -.18, -.1), .012), ((-.6, 3.5, -3.2), (3.6, 1.05, 2.0), (1, -.2, 0), .02)],
    nose=(15.9, -.25, 1.6, 2.05, 1.42), lip=((.5, 4, 9, 13, 16.5), (-5.6, -5.0, -4.6, -4.55, -4.35)),
    eye=dict(c=(.3, 3.42, .7), gaze=(.85, .52, .04), R=1.36, tilt=8, az=55, up=28, dn=29),
    ear=([(-6.6, 4.3, 3.6), (-7.8, 5.3, 5.3), (-10, 6.3, 5.9), (-12.7, 6.9, 4.6), (-15.0, 6.9, 2.4), (-16.6, 6.6, .6)],
         [(1, .1, -.5), (.75, .3, -.6), (.3, .55, -.8), (-.2, .5, -.8), (-.5, .35, -.75), (-.6, .3, -.7)], [1.9, 2.6, 2.75, 2.4, 1.6, .5]),
    concha=[((-5.25, 5.57, 4.27), (-5.5, 5.5, 4.15), .75, .6)], gap=.045)      # a dip, not a hole: a dark one reads as a second eye

def torso(m, rows, fr=None, n=2.3, k=.05, tag='body'):
    r = np.array(rows, float); fr = fr or Frame((0, 0, 0), (0, -1, 0)); m.add(loft(fr, r[:, 0], r[:, 1], r[:, 2], r[:, 3], r[:, 4], n=n), k=k, tag=tag)

def dog():
    m = Model(); m.tag = 'body'
    torso(m, [(-.635, .27, .21, .15, .03), (-.60, .325, .22, .115, .07), (-.53, .395, .25, .095, .105), (-.43, .445, .28, .09, .118), (-.32, .472, .30, .095, .118),
              (-.20, .482, .29, .065, .132), (-.08, .480, .27, .038, .150), (.05, .482, .27, .030, .145), (.15, .487, .27, .045, .125), (.24, .44, .27, .12, .096), (.31, .36, .27, .19, .05)])
    N = Frame(at(0, .11, .345), at(0, .325, .28))            # neck, rising to the skull
    torso(m, [(-.08, .10, 0, -.13, .07), (.0, .118, 0, -.155, .092), (.10, .105, 0, -.13, .086), (.20, .086, 0, -.098, .072), (.30, .076, 0, -.083, .064), (.375, .07, 0, -.075, .058), (.42, .045, 0, -.05, .035)], N, k=.06, tag='neck')
    claws = []
    for s, ahead in ((1, .015), (-1, -.015)):
        a = ahead; X = lambda x, f, z: at(s*x, f, z)
        m.k = .035; m.tag = 'fore'
        m.add(cap(X(.05, .155, .445), X(.098, .285, .29), .050, .056, ((1, 0, 0), .62)))                                      # shoulder blade
        m.add(cap(X(.100, .285, .275), X(.128, .24+a, .095), .062, .044, ((1, 0, 0), .8)), cap(X(.10, .15, .30), X(.128, .205+a, .105), .058, .034, ((1, 0, 0), .6)))
        m.add(ell(X(.133, .205+a, .082), (.022, .03, .026)), k=.018)                                                          # point of the elbow
        m.add(*chain([X(.130, .245+a, .070), X(.130, .33+a, .064), X(.126, .44+a, .050), X(.122, .555+a, .047)], [.043, .038, .0275, .0245]), k=.007)
        m.add(ell(X(.122, .57+a, .050), (.029, .034, .025)), k=.014); m.add(ell(X(.127, .53+a, .042), (.012, .016, .014)), k=.012)   # wrist and its pad
        m.add(cap(X(.122, .575+a, .049), X(.120, .635+a, .050), .024, .026), k=.014)
        claws += paw(m, at(s*.121, .682+a, G), (s*(.10 if s > 0 else .04), 1), 1.0, s, 'fore')
        m.k = .04; m.tag = 'hind'
        m.add(cap(X(.066, -.44, .335), X(.150, -.225, .205), (.112), .074, ((1, 0, .25), .62)), k=.065)                                # thigh
        m.add(cap(X(.075, -.565, .25), X(.150, -.36, .115), (.074), .050, ((1, 0, 0), .75)), k=.06)                                      # hamstrings
        m.add(ell(X(.158, -.205, .205), (.040, .042, .045)), k=.03)                                                            # stifle
        m.add(*chain([X(.160, -.225, .185), X(.170, -.36, .125), X(.176, -.50, .072)], [.056, .044, .023]), k=.03)
        m.add(cap(X(.172, -.40, .15), X(.177, -.535, .075), .018, .013), k=.02)                                                # Achilles
        m.add(ell(X(.178, -.535, .062), (.019, .026, .025)), k=.012)
        m.add(cap(X(.180, -.515, .048), X(.190, -.33, .044), .024, .022, ((0, 0, 1), .9)), k=.014)
        claws += paw(m, at(s*.194, -.255, G), (s*.16, 1), .93, s, 'hind', front=False)
    m.k = .03; m.tag = 'tail'
    T = [(0, -.585, .31), (-.02, -.645, .215), (-.075, -.665, .105), (-.17, -.640, .052), (-.265, -.565, .043), (-.325, -.46, .041), (-.352, -.35, .038), (-.355, -.27, .034)]
    m.add(*chain([at(*q) for q in T], [.047, .037, .030, .026, .023, .019, .014, .007]), k=.005)
    H = Head(at(0, .528, .650), at(0, .978, -.21)); eyes = head(m, H, DOG)
    return dict(m=m, H=H, p=DOG, eyes=eyes, claws=claws, neck=N, lo=at(-.41, .80, .0), hi=at(.29, -.71, .80), tail=[at(*q) for q in T], ground=G, collar=.262, cutn=N.A[0], cut=N.w(.272, 0, 0))

WOLF = dict(                                                 # broad flat skull, hardly any stop, a deep strong muzzle half the head's length
    skull=((-13, -11.5, -8.5, -5, -1.5, 1.0, 3.2, 6, 9.5, 12.0, 13.4, 14.2, 14.8),
           (1.5, 3.5, 5.0, 5.2, 4.6, 3.8, 3.1, 2.6, 2.2, 1.9, 1.5, .5, -1.75),
           (.2, .2, .2, 0, -.3, -.7, -1, -1.2, -1.4, -1.5, -1.6, -1.9, -2.1),
           (-3.2, -4.6, -5.2, -5.3, -5.2, -5.1, -4.9, -4.7, -4.5, -4.4, -4.2, -3.7, -2.45),
           (2.6, 4.8, 6.3, 6.5, 5.6, 4.6, 3.85, 3.4, 3.15, 2.95, 2.45, 1.7, .25)),
    jaw=((-8, -5.5, -2, 2, 5.5, 9, 11.5, 13.2, 14.0), (-2, -2, -2.4, -3.4, -4.1, -4.1, -4.1, -4.1, -4.4), (-4, -4.3, -4.6, -4.8, -4.8, -4.75, -4.7, -4.7, -4.7),
         (-5.8, -7.6, -8.0, -7.6, -7.0, -6.6, -6.3, -5.9, -4.95), (3.8, 5.0, 4.7, 3.8, 3.1, 2.65, 2.35, 1.85, .35)),
    bumps=[((-2.4, 5.6, -1.1), (3.9, 1.3, 1.3), (1, -.24, -.05), .012), ((-6.8, 4.8, 2.4), (3.8, 2.2, 2.7), None, .02), ((-5.0, 5.0, -3.5), (3.5, 1.8, 3.2), None, .016),
           ((.4, 3.4, 2.35), (2.0, 1.2, .62), (1, .35, -.35), .014), ((11.4, 2.05, -3.0), (3.0, 1.25, 1.7), None, .010), ((3.4, 2.9, -1.3), (3.2, 1.0, 1.4), (1, -.18, -.1), .012), ((-.6, 4.3, -3.2), (3.6, 1.2, 2.1), (1, -.2, 0), .02)],
    nose=(13.9, -.15, 1.7, 2.25, 1.55), lip=((-.4, 3.5, 8, 11.5, 14.4), (-5.4, -4.9, -4.5, -4.45, -4.25)), mouth='-', gap=.095, jawk=.003,
    eye=dict(c=(.1, 3.75, .55), gaze=(.86, .50, .02), R=1.3, tilt=20, az=54, up=24, dn=27),
    ear=([(-6.4, 4.2, 3.6), (-6.9, 4.9, 5.5), (-7.3, 5.4, 7.4), (-7.5, 5.8, 9.2), (-7.5, 6.0, 10.6)], [(.6, -.8, .1)]*5, [2.7, 3.0, 2.6, 1.7, .6]), leaf=.42,
    concha=[((-4.7, 5.2, 4.7), (-5.5, 6.1, 7.0), 1.0, .6)])

def wolf():
    m = Model(); m.tag = 'body'
    torso(m, [(-.455, .67, .62, .55, .025), (-.41, .745, .62, .52, .072), (-.32, .775, .64, .495, .104), (-.20, .785, .645, .48, .108), (-.06, .778, .63, .445, .118), (.06, .782, .61, .405, .126),
              (.16, .80, .60, .375, .126), (.24, .812, .60, .375, .117), (.32, .785, .61, .41, .100), (.40, .71, .61, .47, .062)])
    N = Frame(at(0, .21, .665), at(0, .358, .115))           # carried low, just above the line of the back
    torso(m, [(-.08, .09, 0, -.14, .07), (0, .118, 0, -.185, .108), (.10, .108, -.01, -.172, .106), (.20, .097, -.01, -.142, .100), (.30, .078, 0, -.102, .080), (.37, .06, 0, -.07, .058), (.42, .04, 0, -.045, .035)], N, k=.06, tag='neck')
    claws = []; J = {}
    for s, a, b in ((1, .022, -.035), (-1, -.022, .030)):    # fore and hind feet a little apart, as an animal really stands
        X = lambda x, f, z: at(s*x, f, z); q = 'L' if s > 0 else 'R'; m.k = .03
        S, E_, W_ = (.345, .545), (.232+a*.3, .432), (.262+a, .150); P_ = (.292+a, .052)                                  # joints in the plane of the walk
        m.add(cap(X(.040, .205, .765), X(.080, *S), .034, .044, ((1, 0, 0), .55)), tag='blade'+q); m.add(cap(X(.080, *S), X(.086, *E_), .049, .042, ((1, 0, 0), .75)), tag='hum'+q)
        m.add(cap(X(.075, .15, .60), X(.086, E_[0]-.01, E_[1]+.02), .055, .032, ((1, 0, 0), .55)), tag='hum'+q); m.add(ell(X(.086, E_[0]-.012, E_[1]-.002), (.021, .026, .029)), k=.018, tag='arm'+q)
        m.k = .006; m.add(*chain([X(.085, E_[0]+.018, E_[1]-.012), X(.082, E_[0]*.55+W_[0]*.45+.012, .31), X(.078, W_[0]-.002, .195), X(.077, *W_)], [.044, .036, .0265, .026]), tag='arm'+q)
        m.add(ell(X(.077, W_[0]+.002, W_[1]), (.027, .028, .032)), k=.014, tag='arm'+q); m.add(ell(X(.078, W_[0]-.024, W_[1]-.012), (.011, .013, .015)), k=.012, tag='past'+q)
        m.add(cap(X(.077, *W_), X(.078, *P_), .0255, .028), k=.012, tag='past'+q); claws += paw(m, at(s*.079, P_[0]+.018, 0), (s*.10, 1), 1.06, s, 'past'+q)
        H_, K_, C_ = (-.295, .665), (-.205+b*.4, .435), (-.415+b, .228); M_ = (-.392+b, .060); m.k = .035
        m.add(cap(X(.052, *H_), X(.088, *K_), .098, .058, ((1, 0, .1), .58)), k=.06, tag='fem'+q); m.add(cap(X(.055, -.375, .60), X(.086, -.285+b*.6, .40), .066, .034, ((1, 0, 0), .7)), k=.05, tag='fem'+q)
        m.add(ell(X(.090, K_[0]+.004, K_[1]-.005), (.032, .034, .040)), k=.03, tag='fem'+q)
        md = (K_[0]*.5+C_[0]*.5+.006, .325); m.k = .012; m.add(*chain([X(.088, K_[0]-.01, K_[1]-.015), X(.086, *md), X(.083, C_[0]+.014, C_[1]+.012)], [.052, .038, .024]), tag='tib'+q)
        m.add(cap(X(.085, md[0]-.016, .37), X(.083, C_[0]-.012, C_[1]+.022), .020, .0115), k=.03, tag='tib'+q); m.add(ell(X(.083, C_[0]-.008, C_[1]), (.0165, .024, .027)), k=.012, tag='met'+q)
        m.add(cap(X(.083, C_[0]+.004, C_[1]-.012), X(.083, *M_), .0245, .026), k=.010, tag='met'+q); claws += paw(m, at(s*.084, M_[0]+.026, 0), (s*.10, 1), .97, s, 'met'+q, front=False)
        J[q] = dict(blade=(.215, .755), hum=S, arm=E_, past=W_, fem=H_, tib=K_, met=C_)
    m.k = .02; T = [(0, -.405, .715), (.004, -.468, .660), (.010, -.500, .560), (.016, -.510, .455), (.022, -.505, .355), (.028, -.490, .275)]
    m.add(*chain([at(*q) for q in T], [.038, .042, .046, .043, .032, .010]), k=.006, tag='tail')
    H = Head(at(0, .672, .795), at(0, .96, -.27), .0108); eyes = head(m, H, WOLF)
    return dict(m=m, H=H, p=WOLF, eyes=eyes, claws=claws, neck=N, lo=at(-.20, .88, -.03), hi=at(.20, -.56, .99), tail=[at(*q) for q in T], ground=0., collar=None, cutn=N.A[0], cut=N.w(.272, 0, 0),
                joints=J, paw=at(.079, .33, .05), hindpaw=at(.085, -.40, .15), extra=mouth)

def mouth(P, B, strip, GUM, CLAW, TOOTH):
    """Tongue and teeth. Part 6 goes with the lower jaw, 7 with the skull, 8 is the tongue; shut away inside the flesh while the mouth is closed."""
    H = B['H']
    def cone(a, d, r, L, part, seg=6):
        a = np.array(a, float); d = unit(d); x = unit(np.cross(d, (0, 1, .1))); y = np.cross(d, x); w = np.linspace(0, 2*np.pi, seg, endpoint=False); rows = [(0, 1), (.45, .78), (.8, .4), (1, .06)]
        v = np.concatenate([a+d*L*t+d*0+np.array([-.22*L*t*t, 0, 0])+(np.cos(w)[:, None]*x*1.25+np.sin(w)[:, None]*y)*r*k for t, k in rows]); q = np.array([(i*seg+j, i*seg+(j+1) % seg, (i+1)*seg+(j+1) % seg, (i+1)*seg+j) for i in range(3) for j in range(seg)])
        v = np.array([H.p(*z) for z in v]); c = v.mean(0); q = q if np.cross(v[q[7][1]]-v[q[7][0]], v[q[7][3]]-v[q[7][0]]) @ (v[q[7][0]]-c) > 0 else q[:, ::-1]
        P.add(v, q, strip(*TOOTH, np.stack([np.stack([(q % seg)/seg, np.array([z[0] for z in rows])[q//seg]], -1)], 0)[0]), part)
    for s in (-1, 1):
        cone((11.9, 1.95*s, -4.2), (.05, -.12*s, -1), .40, 1.75, 7); cone((12.6, 1.35*s, -4.7), (.02, .10*s, 1), .36, 1.5, 6)
        for i in range(3): cone((13.0-.17*i*i, (.26+.46*i)*s, -4.0), (.12, 0, -1), .21, .62, 7, 5); cone((12.5-.2*i, (.2+.34*i)*s, -5.0), (.12, 0, 1), .16, .55, 6, 5)
        for i in range(4): cone((9.8-1.75*i, (1.65+.16*i)*s, -4.2), (0, 0, -1), .33+.05*i, .55+.13*i, 7, 5); cone((10.0-1.75*i, (1.4+.2*i)*s, -4.95), (0, 0, 1), .27+.04*i, .62+.12*i, 6, 5)
    u = np.linspace(-1, 11.8, 9); hw = np.array([1.5, 1.7, 1.75, 1.7, 1.6, 1.5, 1.4, 1.1, .3]); a = np.linspace(0, 2*np.pi, 10, endpoint=False); v = np.array([H.p(x, w*np.cos(t), np.interp(x, *B['p']['lip'])-.5+(.42 if np.sin(t) > 0 else .3)*np.sin(t)*(1-.35*np.exp(-(np.cos(t)/.25)**2))) for x, w in zip(u, hw) for t in a])
    q = np.array([(i*10+j, i*10+(j+1) % 10, (i+1)*10+(j+1) % 10, (i+1)*10+j) for i in range(8) for j in range(10)]); q = q if np.cross(v[q[32][1]]-v[q[32][0]], v[q[32][3]]-v[q[32][0]]) @ H.dir(0, 0, 1) > 0 else q[:, ::-1]
    P.add(v, q, strip(*GUM, np.full((len(q), 4, 2), .5)), 8)

BEASTS = {'dog': dog, 'wolf': wolf}
