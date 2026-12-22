"""Shape keys as smooth moves of space, so that skin, cards, collar and eyes all follow alike. Each: (points, anchors, part) -> points.
Anchors are the skin points each vertex belongs to (a card's root), so that a tuft goes where its skin goes."""
import numpy as np
from hound_sdf import *

def spin(p, o, axis, a):
    """Rotate points about an axis through o by per-point angles."""
    a = np.broadcast_to(a, len(p))[:, None]; k = unit(axis); q = p-o; return o+q*np.cos(a)+np.cross(k, q)*np.sin(a)+k*(q @ k)[:, None]*(1-np.cos(a))

def lids(B, p, an, part):
    """Both lids close on a line a little above the lower one, riding over the ball."""
    out = p.copy(); skin = part == 0
    for E in B['eyes']:
        i = np.flatnonzero(skin & (((an-E.c)**2).sum(1) < (E.R*2.4)**2)); az, el, r = E.sph([p[i, k].astype(float) for k in range(3)]); U, L = E.edge(az); mid = L+.5*(U-L); shut = L+.24*(U-L); top = np.radians(78)
        side = ease((1.5*E.az-np.abs(az))/(.5*E.az)); near = ease((E.R*2.1-r)/(E.R*.75)); up = el >= mid
        tu = np.clip((top-el)/(top-U), 0, 1.0)**1.3; tl = np.clip((top+el)/(top+L), 0, 1.0)**1.3
        e2 = np.where(up, el+tu*(shut-.035-U), el+tl*(shut+.035-L)); m = side*near; e2 = el+(e2-el)*m
        r2 = np.maximum(r, E.R+np.where(up, .0016, .0009)*np.clip(np.abs(e2-el)/.08, 0, 1)); out[i] = E.point(az, e2, r2)
    return out

def ear_share(B, an, side):
    """0 at the ear's root to 1 along the leaf; 0 off the ear."""
    m = np.array(B['p']['ear'][0])*(1, side, 1); H = B['H']; a, b = H.p(*m[0]), H.p(*m[min(3, len(m)-1)]); t = ease((an-a) @ unit(b-a)/np.linalg.norm(b-a)*1.25-.08)
    d = B['m'].at(an.astype(float), {'earR' if side < 0 else 'earL'}); return t*ease(1-(d-.002)/.010), a

def dog_keys(B, p, an, part):
    x, y, z = p.T; f = -y; H = B['H']; N = B['neck']
    ribs = np.exp(-((f-.02)/.24)**2)*ease((z-.07)/.16); inhale = p+np.stack([x*.052*ribs, -.002*ribs, .010*ribs*ease((z-.15)/.2)], 1)
    u = N.to([p[:, k] for k in range(3)])[0]; ahead = ease((u+.0)/.34)*ease((f-.14)/.16)*ease((z-.27)/.13); o = at(0, .17, .4)
    listen = p.copy(); lift = []
    for s in (1, -1):
        w, a = ear_share(B, an, s); lift.append((w, a)); listen = np.where(w[:, None] > 0, spin(listen, a, H.dir(-.25, -s, 0), -.34*s*0-w*.34), listen)
    listen = spin(listen, o, (0, 0, 1), ahead*.17); listen = spin(listen, o, at(0, 1, 0), ahead*.045)+np.stack([0*x, 0*x, ahead*.012], 1)
    w, a = lift[0]; twitch = np.where(w[:, None] > 0, spin(p, a, H.dir(.9, 0, .45), w*.5), p)
    return dict(Inhale=inhale, Listen=listen, Twitch=twitch, Blink=lids(B, p, an, part))

# ---- the wolf: bones over the parts it was built from, posed in the plane it runs in ----------------------------------------
def turn(o, a):
    """3x4 matrix: rotate about the side axis through o = (forward, up); + swings what hangs below forward."""
    c, s = np.cos(np.radians(a)), np.sin(np.radians(a)); f, z = o; M = np.eye(4)                  # y = -f
    M[1, 1:4] = c, s, -(f-f*c+z*s); M[2, 1:4] = -s, c, z-f*s-z*c; return M
def move(f, z): M = np.eye(4); M[1, 3] = -f; M[2, 3] = z; return M
def hit(M, p): return tuple((lambda q: (-q[1], q[2]))(M @ (0, -p[0], p[1], 1)))

def weights(B, p, an, part):
    names = ['front', 'mid', 'rear', 'head', 'jaw', 'tail']; tags = [b+q for q in 'LR' for b in ('blade', 'hum', 'arm', 'past', 'fem', 'tib', 'met')]; m = B['m']; a = an.astype(float); f = -a[:, 1]
    near = lambda t: 1/(np.maximum(m.at(a, t), 0)+.007)**3
    raw = {t: near({t}) for t in tags}; body = near({'body', 'neck', 'head', 'jaw', 'nose', 'earL', 'earR'}); tail = near({'tail'})*ease((-.395-f)/.05)
    for q, s in (('L', 1), ('R', -1)):
        for b in ('blade', 'hum', 'arm', 'past', 'fem', 'tib', 'met'): raw[b+q] = raw[b+q]*(a[:, 0]*s > -.01)
    x = ease((f+.30)/.28); y = ease((f-.0)/.26); H = B['H']; u, v, w = (c/H.s for c in H.f.to([a[:, k] for k in range(3)])); lu, lw = B['p']['lip']; L = np.interp(u, lu, lw)
    soft = np.maximum(.06, (lu[0]-u)*.9); share = ease((L-w)/soft*.5+.5)*ease((u+8.5)/7.5); share = np.where((part == 6) | (part == 8), 1, np.where(part == 7, 0, share)); 
    s = np.where(part >= 6, 1, ease(B['neck'].to([p[:, k] for k in range(3)])[0]/.40)); head = body*s; body = body*(1-s)      # one long swell from shoulders to skull, by each point's own place, so skin and fur shear together
    raw.update(front=body*y, mid=body*x*(1-y), rear=body*(1-x), head=head*(1-share), jaw=head*share, tail=tail); W = np.stack([raw[n] for n in names+tags], 1); return names+tags, W/W.sum(1, keepdims=True)

def bend(p, W, mats): 
    q = np.c_[p, np.ones(len(p))]; return sum(W[:, i:i+1]*(q @ M.T)[:, :3] for i, M in enumerate(mats))

def pose(B, names, lift=(0, 0), front=0, rear=0, neck=0, head=0, thrust=0, jaw=0, tail=0, fore=None, hind=None, plant=False):
    """Angles in degrees, each on top of its parent's. fore: blade, humerus, forearm, paw; hind: thigh, shin, foot. plant: feet stay put, limbs fold to suit."""
    M = {}; O = move(*lift); C = (-.05, .69); M['mid'] = O; M['front'] = O @ turn(C, front); M['rear'] = O @ turn(C, rear); H = B['H']; pt = lambda q: (-q[1], q[2])
    M['neck'] = M['front'] @ move(thrust*.4, 0) @ turn((.24, .68), neck); nh = pt(H.p(-8.5, 0, -1)); M['head'] = M['neck'] @ move(thrust*.6, 0) @ turn(nh, head); M['jaw'] = M['head'] @ turn(pt(H.p(-6.8, 0, -3.4)), -jaw); M['tail'] = M['rear'] @ turn((-.40, .71), tail)
    ang = lambda a, b: np.degrees(np.arctan2(b[1]-a[1], b[0]-a[0])); dist = lambda a, b: np.hypot(b[0]-a[0], b[1]-a[1])
    def reach(S0, E0, W0, S, W, back):                       # two bones from S to the fixed W, the joint kept on its own side
        a, b, c = dist(S0, E0), dist(E0, W0), np.clip(dist(S, W), .02, dist(S0, E0)+dist(E0, W0)-1e-4); k = np.degrees(np.arccos(np.clip((a*a+c*c-b*b)/(2*a*c), -1, 1))); t = ang(S, W)+back*k; E = (S[0]+a*np.cos(np.radians(t)), S[1]+a*np.sin(np.radians(t))); return E, t-ang(S0, E0), ang(E, W)-ang(E0, W0)
    put = lambda a0, a, th: move(a[0]-a0[0], a[1]-a0[1]) @ turn(a0, th)
    for q, sg in (('L', 1), ('R', -1)):
        J = B['joints'][q]
        if plant:
            Bm = M['front'] @ turn(J['blade'], fore[0]); S = hit(Bm, J['hum']); E, t1, t2 = reach(J['hum'], J['arm'], J['past'], S, J['past'], -1); M['blade'+q] = Bm; M['hum'+q] = put(J['hum'], S, t1); M['arm'+q] = put(J['arm'], E, t2); M['past'+q] = np.eye(4)
            S = hit(M['rear'], J['fem']); E, t1, t2 = reach(J['fem'], J['tib'], J['met'], S, J['met'], 1); M['fem'+q] = put(J['fem'], S, t1); M['tib'+q] = put(J['tib'], E, t2); M['met'+q] = np.eye(4)
        else:
            A = M['front']
            for b, t in zip(('blade', 'hum', 'arm', 'past'), fore): A = A @ turn(J[b], t+(sg*fore[4] if b == 'hum' else 0)); M[b+q] = A
            A = M['rear']
            for b, t in zip(('fem', 'tib', 'met'), hind): A = A @ turn(J[b], t+(sg*hind[3] if b == 'fem' else 0)); M[b+q] = A
    return [M[n] for n in names]

def wolf_keys(B, p, an, part):
    x, y, z = p.T; f = -y; names, W = weights(B, p, an, part); H = B['H']; ribs = np.exp(-((f-.04)/.20)**2)*ease((z-.36)/.12)*(np.abs(x) < .2); inhale = p+np.stack([x*.050*ribs, 0*x, -.008*ribs*ease((.62-z)/.15)], 1)
    def ears(q, a):
        for s in (1, -1): w, o = ear_share(B, an, s); q = np.where(w[:, None] > 0, spin(q, o, H.dir(-.1, 1, 0), w*a), q)
        return q
    back = ears(p, .62); half = ears(p, .30)
    k = dict(Inhale=inhale, Blink=lids(B, p, an, part))
    k['Gather'] = bend(half, W, pose(B, names, (0, .035), front=-13, rear=27, neck=7, head=7, tail=-52, fore=(-14, -16, -36, -58, 5), hind=(34, -6, 10, 7)))
    k['Reach'] = bend(half, W, pose(B, names, (0, -.02), front=6, rear=-11, neck=-14, head=6, tail=-62, fore=(16, 42, 8, -12, 6), hind=(-34, -8, -16, 6)))
    k['Snap'] = bend(half+(part == 8)[:, None]*H.dir(0, 0, 1)*.006, W, pose(B, names, (.03, -.005), front=-1, neck=-9, head=13, thrust=.05, jaw=34, fore=(0,), plant=True))
    k['Lower'] = bend(back, W, pose(B, names, (0, -.012), front=-8, neck=-19, head=17, thrust=.02, tail=8, fore=(-4,), plant=True)); return k
KEYS = {'dog': dog_keys, 'wolf': wolf_keys}
