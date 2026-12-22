"""Colour: fur tones by zone, bare skin (nose, lids, lips, ears), and the small painted tiles for eyes, claws, leather and bronze. Linear values."""
import numpy as np
from hound_sdf import *
def lin(*c): c = np.array(c, float)/255; return np.where(c <= .04045, c/12.92, ((c+.055)/1.055)**2.4)
def srgb(a): a = np.clip(a, 0, 1); return np.where(a <= .0031308, a*12.92, 1.055*a**(1/2.4)-.055)
def mix(a, b, t): return a*(1-t)+b*t

# One ramp of hair colour a beast, pale to dark. The skin's map and the cards both read it, so that a tuft is the shade of the skin it grows from.
RAMP = {'dog': ((0, .35, .7, 1), [lin(243, 233, 213), lin(233, 217, 190), lin(209, 191, 164), lin(170, 154, 134)]),
        'wolf': ((0, .25, .5, .75, 1), [lin(204, 192, 170), lin(168, 153, 130), lin(121, 109, 95), lin(76, 70, 65), lin(44, 41, 40)])}
SHADES = 12
def ramp(who, t): x, c = RAMP[who]; c = np.array(c); return np.stack([np.interp(t, x, c[:, k]) for k in range(3)], -1)
def tone(who, p, grey):
    """Where on the ramp the coat is at skin points: soft-edged markings, a little broken up."""
    a = fbm(p*7, 3, seed=3); b = fbm(p*24, 3, seed=9)
    if who == 'dog': return np.clip(.10+.62*grey+.22*a+.12*b+.30*ease((.12-p[:, 2])/.11)*(.6+.5*b), 0, 1)
    return np.clip(grey+.09*a+.07*b*(.4+grey), 0, 1)

def bare(B, p):
    """Skin that shows: returns colour, how bare (1 no hair), and where the nose's pebbles go."""
    who = B['who']; H = B['H']; q = np.stack(H.f.to([p[:, k] for k in range(3)]), 1)/H.s; u, v, w = q.T; n = B['p']['nose']
    pink = lin(150, 116, 104); dark = lin(19, 16, 16); skin = mix(pink, lin(92, 80, 76), (.55 if who == 'dog' else .9)); C = np.tile(skin, (len(p), 1)); bald = np.zeros(len(p)); near = u > -14
    d = np.full(len(p), 1.); d[near] = B['m'].at(p[near], {'nose'})
    x = n[0]-.85; peb = ease((.0030-d)/.0022)*ease((u-x-.25*np.abs(v)+.35*(w < n[1]-.6*n[4]))/.45); C = mix(C, dark, peb[:, None]); bald = np.maximum(bald, peb)
    for E in B['eyes']:
        az, el, r = E.sph([p[:, k] for k in range(3)]); U, L = E.edge(az); out = np.maximum(el-U, L-el)*E.R; out = np.maximum(out, (np.abs(az)-E.az)*E.R)
        k = ease(1-(out-.0004)/.0017)*(r < E.R+.012)*(np.abs(az) < 1.7); C = mix(C, lin(30, 24, 22), k[:, None]); bald = np.maximum(bald, k)
        t = ease(1-np.hypot((az+E.az*1.15)/.35, (el+.10)/.16))*(r < E.R+.012); C = mix(C, lin(52, 40, 36), .8*t[:, None]); bald = np.maximum(bald, t)      # tear corner
    lu, lw = B['p']['lip']; lip = ease(1-(np.abs(w-np.interp(u, lu, lw))-(.12 if who == 'dog' else .19))/(.16 if who == 'dog' else .09))*ease((u-lu[0]+.6)/.8)*(np.abs(v) < 6)*(u < lu[-1]+3); C = mix(C, lin(38, 31, 30) if who == 'wolf' else lin(178, 158, 142), lip[:, None])
    if who == 'wolf': J = B['p']['jaw']; C = mix(C, lin(90, 56, 52), (lip*ease((np.interp(u, J[0], J[4])-.35-np.abs(v))/.3)*ease((12.9-u)/.4))[:, None])      # the mouth's lining
    if who == 'wolf': bald = np.maximum(bald, lip)                               # the hound's lips lie under its beard
    inner = np.zeros(len(p))
    for a, b, ra, rb in B['p'].get('concha', []):
        for s in (-1, 1): f, _, _ = H.cap((a[0], a[1]*s, a[2]), (b[0], b[1]*s, b[2]), ra, rb); inner = np.maximum(inner, ease(1-f([p[:, k] for k in range(3)])/.004))
    C = mix(C, lin(204, 178, 168) if who == 'dog' else lin(120, 84, 76), inner[:, None]*.8); bald = np.maximum(bald, inner*.25)
    foot = np.zeros(len(p))
    if B['claws']:
        base = np.array([c[0] for c in B['claws']]); dd = np.sqrt(((p[:, None, :]-base[None])**2).sum(2)).min(1) if len(p) < 3e5 else np.concatenate([np.sqrt(((x[:, None, :]-base[None])**2).sum(2)).min(1) for x in np.array_split(p, 24)])
        foot = ease(1-(dd-.002)/.0045)+ease((B['ground']+.0065-p[:, 2])/.004)*(dd < .12); foot = np.clip(foot, 0, 1)
    C = mix(C, lin(44, 38, 36), foot[:, None]); return C, np.maximum(bald, foot), peb

def disc(n):
    y, x = np.mgrid[0:n, 0:n].astype('f'); x = (x+.5)/n*2-1; y = (y+.5)/n*2-1; return x, y, np.hypot(x, y)

def eye_tile(who, n=256):
    x, y, r = disc(n); a = np.arctan2(y, x); P = np.stack([np.cos(a).ravel()*9, np.sin(a).ravel()*9, r.ravel()*2.5], 1); fib = fbm(P, 3, seed=2).reshape(n, n)
    iris, edge, pup = (lin(80, 46, 25), .85, .38) if who == 'dog' else (lin(170, 126, 58), .84, .25)
    C = np.empty((n, n, 3)); C[:] = lin(98, 76, 62); k = ease((edge-r)/.05); body = iris*(1+.55*fib[..., None])*mix(.75, 1.25, ease(r/edge))[..., None]*(1+.45*ease(-y/.6))[..., None]
    C = mix(C, body, k[..., None]); C *= mix(1, .25, ease(1-np.abs(r-edge)/.10))[..., None]; C = mix(C, lin(7, 5, 5), ease((pup-r)/.05)[..., None])
    C *= mix(.45, 1, ease((.66-y)/.5))[..., None]           # the upper lid's shadow
    g = ease(1-np.hypot(x+.16, (y-.27)*1.15)/.115); C = mix(C, np.array([.80, .84, .90]), .92*g[..., None]); C += .05*ease(1-np.hypot(x-.18, (y+.32)*1.5)/.34)[..., None]*np.array([1, .8, .6])
    return C

def leather_tile(w=2048, h=256):
    """v: 0-.62 the outer face, the rest edges and back."""
    y, x = np.mgrid[0:h, 0:w].astype('f'); P = np.stack([x.ravel()/w*128, y.ravel()/h*8, np.zeros(x.size)], 1); a = fbm(P*np.array([1, 1, 1]), 5, seed=4).reshape(h, w); f = fbm(P*np.array([.25, .5, 1]), 3, seed=8).reshape(h, w)
    cr = np.abs(fbm(P*np.array([1.6, .8, 1]), 4, seed=12).reshape(h, w)); cr = ease(1-cr/.035)*ease((f+.1)/.4); H = .35*a-1.0*cr
    t = y/h/.62; ed = np.minimum(t, 1-t); C = mix(lin(74, 44, 28), lin(110, 70, 44), ease(.5+a*.9+f*.5)[..., None]); C = mix(C, lin(128, 90, 60), (.5*ease(1-ed/.07)*ease(.4+a))[..., None]*(t < 1)[..., None]); C *= (1-.5*cr)[..., None]
    pitch = w/110; s = (x/pitch) % 1; on = ease((.36-np.abs(s-.5))/.1)
    for c in (.14, .86):
        k = on*ease(1-np.abs(t-c)/.028); H += 1.6*k-.9*ease(1-np.abs(t-c)/.055); C = mix(C, lin(176, 152, 112), .85*k[..., None]); C *= (1-.35*ease(1-np.abs(t-c)/.05)*(1-k))[..., None]
    return C, H

def bronze_tile(n=128):
    x, y, r = disc(n); P = np.stack([x.ravel()*5, y.ravel()*5, 0*x.ravel()], 1); a = fbm(P, 4, seed=6).reshape(n, n)
    C = mix(lin(120, 82, 38), lin(196, 150, 82), ease(.75-r*.7+a*.4+.25*y)[..., None]); return mix(C, lin(52, 50, 36), (ease((r-.72)/.2)*.8)[..., None]), .5*a

def normal_from(H, k):
    gy, gx = np.gradient(H); n = np.stack([-gx*k, -gy*k, np.ones_like(H)], 2); return n/np.linalg.norm(n, axis=2, keepdims=True)
