"""Mast and yard (Spar.obj, origin at the mast foot 0,0,-2.8), the set sail (Passage.obj, ship space), an oar (Sweep.obj, origin at its thole) and a shield (SeaShield.obj).
blender -b -t 8 -P ship_rig.py"""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ship_lib import *
YARD = np.array([0, 5.76, .175]); ROPE = .09
def sag(a, c, n, drop=0.): t = np.linspace(0, 1, n)[:, None]; p = np.asarray(a, float)+(np.asarray(c, float)-a)*t; p[:, 1] -= drop*4*(t*(1-t))[:, 0]; return p
def ring(c, r, n, axis, squash=(1, 1)):
    a = np.linspace(0, 2*math.pi, n); z = np.asarray(axis, float); z /= np.linalg.norm(z); x = np.cross(z, (0, 1, 0) if abs(z[1]) < .9 else (1, 0, 0)); x /= np.linalg.norm(x); y = np.cross(z, x); return np.asarray(c, float)+r*(np.cos(a)[:, None]*x*squash[0]+np.sin(a)[:, None]*y*squash[1])
def coil(b, c, r0, r1, turns, r, up, mat='Rope'):
    k = np.linspace(0, 1, int(turns*18)+1); a = k*turns*2*math.pi; R = r0+(r1-r0)*(.5-.5*np.cos(k*math.pi*2)); b.tube(np.stack([c[0]+R*np.cos(a), c[1]+up*k+.006*np.sin(a*3.1), c[2]+R*np.sin(a)*.86], 1), r, mat, segs=6, uvscale=ROPE)
def spar():
    b = Build('Spar', ['Wood', 'Bark', 'Iron', 'Rope', 'Brass']); y = np.linspace(-.02, 7.2, 24); b.tube(np.stack([.006*np.sin(y*1.3), y, .005*np.sin(y*.9)], 1), np.interp(y, [0, 1.2, 5, 7.2], [.122, .118, .098, .070]), 'Wood', segs=18, up=(0, 0, 1))
    z = np.linspace(-.60, .60, 13); f = 1-np.abs(z/.62)**2.2; b.bar(np.stack([0*z, .02+.05*f, z], 1), .14+.36*f, .05+.10*f, 'Bark', 'bench1', bevel=.022)           # the mast fish on the deck
    for s in (-1, 1): b.bar([(s*.135, .10, -.17), (s*.135, .20, -.02), (s*.135, .235, .12)], .05, [.05, .07, .04], 'Bark', 'frame0', bevel=.008)
    for h, r in ((.42, .128), (5.42, .108), (6.86, .084)): b.tube([(0, h-.030, 0), (0, h-.026, 0), (0, h+.026, 0), (0, h+.030, 0)], [r-.006, r, r, r-.006], 'Iron', segs=18, uvscale=.4, caps=False)
    x = np.linspace(-3.12, 3.12, 25); u = np.abs(x)/3.12; b.tube(np.stack([x, YARD[1]+.035*(1-u**2)-.02, 0*x+YARD[2]], 1), .100-.045*u**1.3, 'Wood', segs=14)
    for s in (-1, 1): b.tube([(s*2.90, 5.742, .175), (s*2.93, 5.742, .175)], .066, 'Iron', segs=14, uvscale=.4, caps=False)
    for k in range(5): b.tube(ring((0, 5.74+(k-2)*.026, .087), .19, 25, (0, 1, .16*(k-2)*.3), (1, 1.12)), .012, 'Rope', segs=6, caps=False, uvscale=ROPE)                     # parrel
    for k in range(4): b.tube(ring((0, 5.76, .175), .114, 17, (1, .25*(k % 2-.5), 0)), .011, 'Rope', segs=6, caps=False, uvscale=ROPE)
    b.tube(sag((0, 5.87, .17), (0, 6.72, .10), 4), .015, 'Rope', segs=6, uvscale=ROPE); b.tube(sag((.02, 6.72, -.10), (.06, 1.22, -.145), 8, .0), .013, 'Rope', segs=6, uvscale=ROPE); b.tube([(0, 6.72, .11), (0, 6.80, .06), (0, 6.80, -.06), (.02, 6.72, -.105)], .014, 'Rope', segs=6, uvscale=ROPE)
    b.bar([(-.0, 6.72, -.07), (.0, 6.72, .07)], .05, .10, 'Bark', 'frame1', bevel=.02)
    for s in (-1, 1):
        b.tube(sag((s*.05, 6.90, 0), (s*2.94, 5.80, .175), 7, .05), .009, 'Rope', segs=5, uvscale=ROPE); b.tube(sag((s*2.98, 5.74, .16), (s*1.42, .66, -2.36), 9, .18), .010, 'Rope', segs=5, uvscale=ROPE)     # lifts and braces
        b.tube(ring((s*2.98, 5.742, .175), .070, 13, (1, 0, 0)), .011, 'Rope', segs=5, caps=False, uvscale=ROPE)
        th = np.linspace(0, math.pi, 9); b.bar([(s*.13-.0, 1.16, -.12+.0), (s*.24, 1.20, -.12)], .035, .035, 'Bark', 'frame1', side=(0, 0, 1), bevel=.008)
    b.bar([(0, 1.18, -.10), (0, 1.18, -.20)], .30, .045, 'Bark', 'frame0', bevel=.012); q = np.linspace(0, 1, 60); a = q*5*2*math.pi; b.tube(np.stack([.045+.095*np.sin(a)*(1-.12*np.sin(q*9)), 1.02+.19*np.cos(a)*(1+.10*np.sin(q*7)), -.185-.045*q], 1), .012, 'Rope', segs=6, uvscale=ROPE)
    coil(b, (.62, .014, -.28), .23, .10, 6, .012, .045); coil(b, (-.70, .014, .30), .19, .08, 5, .012, .04)
    b.tube([(0, 7.19, 0), (0, 7.25, 0), (0, 7.62, 0), (0, 7.66, 0)], [.018, .014, .011, .004], 'Iron', segs=8, uvscale=.4)                                               # a gilded wind-vane
    a = np.linspace(0, math.pi/2, 9); out = np.stack([0*a, 7.29+.30*np.sin(a), -.02-.40*np.cos(a)], 1); piv = np.tile([[0, 7.585, -.02]], (9, 1)); 
    for s in (-1, 1): b.grid(np.stack([piv+(s*.003, 0, 0), (piv+out)/2+(s*.003, 0, 0), out+(s*.003, 0, 0)]), np.stack(np.broadcast_arrays(np.arange(3)[:, None]*.1, a[None]*.2), -1), 'Brass', flip=s < 0)
    b.tube(out, .007, 'Brass', segs=6, uvscale=.3); b.tube([(0, 7.29, -.42), (0, 7.29, .0)], .006, 'Brass', segs=6, uvscale=.3); b.tube([(0, 7.59, -.02), (0, 7.63, .10), (0, 7.70, .13)], [.008, .010, .003], 'Brass', segs=6, uvscale=.3)
    return b
WID, HEAD, FOOT = 3.0, 5.665, 2.30
def cloth(u, v):
    """The set sail: u -1..1 across, v 0 at the yard .. 1 at the foot. Ship space."""
    u, v = np.broadcast_arrays(np.asarray(u, float), np.asarray(v, float)); a = np.abs(u); full = np.sin(np.pi*np.clip(v*.76, 0, 1))**.82*(1-a**2.7); y = HEAD+(FOOT-HEAD)*v+.34*(1-a**2)*v**4+.0
    x = u*(WID+.06*v-.17*np.sin(np.pi*v)); z = -2.60+1.20*full-.20*np.clip(v, 0, None)**1.6*a**2; q = (u*.5+.5)*9
    y = y-.030*np.abs(np.sin(np.pi*(u*.5+.5)*14))*(1-v)**6; z = z+.026*np.sin((u*.5+.5)*14*2*np.pi+.6)*np.exp(-v/.16)*np.minimum(1, v*30)      # scallops and gathers between the lashings
    z = z+.022*np.abs(np.sin(np.pi*q))**.7*full                                                                                              # each width of cloth bellies a little by itself
    for s in (-1, 1):                                                                                                                        # strain folds fanning out of the clews
        dx, dy = (1-s*u)*WID, (1-v)*3.3; r = np.hypot(dx, dy); an = np.arctan2(dy, dx); z = z+.050*np.sin(an*15+1.3*s)*np.exp(-((r-.75)/.62)**2)*np.clip(np.sin(an*2), 0, 1)
    z = z+.035*np.sin(u*5.2+v*3.1)*v*(1-a**2); return np.stack([x, y, z], -1)
def cnormal(u, v, e=2e-3):
    n = np.cross(cloth(np.asarray(u)+e, v)-cloth(np.asarray(u)-e, v), cloth(u, np.asarray(v)-e)-cloth(u, np.asarray(v)+e)); return n/np.linalg.norm(n, axis=-1, keepdims=True)      # to the bow
def passage():
    b = Build('Passage', ['Russet', 'Cream', 'Hide', 'Twine']); u = np.linspace(-1, 1, 46); v = np.linspace(0, 1, 31); P = cloth(u[None], v[:, None]); n = cnormal(u[None], v[:, None]); uv = np.stack(np.broadcast_arrays(u[None]*.5+.5, 1-v[:, None]), -1)
    b.grid(P, uv, 'Russet', flip=False); b.grid(P-n*.004, uv, 'Cream', flip=True)
    edge = [cloth(u, 0*u), cloth(0*v+1, v)[1:], cloth(u[::-1], 0*u+1)[1:], cloth(0*v-1, v[::-1])[1:]]; e = np.concatenate(edge); b.tube(e, .015, 'Twine', segs=5, caps=False, uvscale=ROPE)
    for k in np.linspace(-.985, .985, 15):                         # lashed to the yard
        p = cloth(k, 0.); yc = np.array([p[0], 5.74+.035*(1-(p[0]/3.12)**2), -2.8+.175]); q = ring(yc, 1, 12, (1, .10, 0)); d = q-yc; r = .115-.045*(abs(p[0])/3.12)**1.3; down = np.clip(-d[:, 1], 0, 1)**3; b.tube(yc+d*(r+.0*down)[:, None]+np.outer(down, p-yc)*.55, .0085, 'Twine', segs=4, caps=False, uvscale=ROPE)
    for vv in (.532, .748):                                        # reef points on the bands
        for k in (np.arange(18)+.5)/18*2-1:
            p = cloth(k, vv); m = cnormal(k, vv)
            for s, l in ((1, .30), (-1, .26)):
                m2 = cnormal(k, vv+.045); p2 = cloth(k, vv+.045); p3 = cloth(k+.006*s, vv+l/3.3); b.tube([p-m*.002*s, p+m*.016*s, p2+m2*.013*s, p3+cnormal(k, vv+l/3.3)*.016*s], [.007, .0075, .0065, .0075], 'Twine', segs=3, uvscale=ROPE, caps=False)
    for su, sv in ((-1, 0), (1, 0), (-1, 1), (1, 1)):               # hide in the corners
        k = np.linspace(0, 1, 5); A, B = np.meshgrid(k, k, indexing='ij'); l = .30; uu = su*(1-A*l/WID); vv = np.abs(sv-B*l/3.3*(1.0-A*.75))
        for s in (1, -1): Q = cloth(uu, vv)+cnormal(uu, vv)*(.004 if s > 0 else -.008); b.grid(Q, np.stack([A*.3, B*.3], -1), 'Hide', flip=(su*(1 if sv else -1)*s > 0))
    for s in (-1, 1):                                              # clew rings and sheets
        c = cloth(s*1., 1.)+(s*.03, -.035, -.01); b.tube(ring(c, .042, 13, (0, .3, 1)), .011, 'Twine', segs=6, caps=False, uvscale=ROPE); end = np.array([s*1.40, .66, -4.75]); b.tube(sag(c+(0, -.04, -.01), end, 10, .10), .0125, 'Twine', segs=6, uvscale=ROPE)
        for k in range(3): b.tube(ring(end+(0, -.03+.022*k, 0), .062, 11, (0, 1, 0)), .0115, 'Twine', segs=5, caps=False, uvscale=ROPE)
    return b
def sweep():
    b = Build('Sweep', ['Ash', 'Hide', 'Iron']); x = np.array([1.08, 1.065, 1.0, .80, .72, .66, .3, 0, -.6, -1.4, -2.05]); b.tube(np.stack([x, 0*x, 0*x], 1), [.020, .0255, .0245, .0235, .026, .033, .035, .035, .033, .030, .030], 'Ash', segs=10, u0=0)
    x = np.linspace(-2.05, -3.23, 13); f = (-2.05-x)/1.18; w = np.interp(f, [0, .10, .30, .62, .90, .97, 1], [.030, .045, .078, .096, .093, .080, .055]); t = np.interp(f, [0, .1, .4, 1], [.030, .027, .017, .008]); a = np.linspace(0, 2*math.pi, 13); ca, sa = np.cos(a), np.sin(a)
    P = np.stack(np.broadcast_arrays(x[:, None], ca[None]*w[:, None], np.sign(sa)[None]*np.abs(sa)[None]**1.25*t[:, None]), -1); b.grid(P, strip('bench1', .5+.46*ca[None]*(w/.096)[:, None], -x[:, None]), 'Ash'); b.grid(np.stack([np.repeat(P[-1].mean(0)[None], 13, 0), P[-1]]), strip('end', .5+.4*np.stack([ca*0, ca]), 1+.05*np.stack([sa*0, sa])), 'Ash', flip=True)
    k = np.array([-.175, -.170, .165, .170]); b.tube(np.stack([k, 0*k, 0*k], 1), [.036, .0395, .0395, .036], 'Hide', segs=12, uvscale=.35, caps=False)
    for c in (-.15, -.05, .05, .15): b.tube(ring((c, 0, 0), .0400, 13, (1, .06, .05)), .0030, 'Hide', segs=4, caps=False, uvscale=.35)
    b.tube([(-2.16, 0, 0), (-2.165, 0, 0), (-2.195, 0, 0), (-2.20, 0, 0)], [.040, .0505, .052, .042], 'Iron', segs=12, uvscale=.3, caps=False, flat=(1, 1) if False else (.62, 1.0), up=(0, 1, 0)); return b
def sea_shield():
    b = Build('SeaShield', ['Shield']); n = 48; a = np.linspace(0, 2*math.pi, n+1); ca, sa = np.cos(a), np.sin(a); M_ = .285/.43; r = np.array([.070, .18, .30, .41, .428]); zf = np.array([.012, .0115, .010, .008, .004])
    disc = lambda z: np.stack(np.broadcast_arrays(r[:, None]*ca, r[:, None]*sa, np.asarray(z)[:, None]), -1); D = disc(zf); uv = lambda D, c: np.stack([c+D[..., 0]*M_, c+D[..., 1]*M_], -1); b.grid(D, uv(D, .29), 'Shield'); D = disc([-.002, -.002, -.002, -.002, .002]); r[0] = .0; D = disc([-.002, -.002, -.002, -.002, .002]); b.grid(D, uv(D, .71), 'Shield', flip=True)
    p = np.linspace(0, 2*math.pi, 7); R = .4275+.0095*np.cos(p)*.9; z = .004+.0085*np.sin(p); T = np.stack(np.broadcast_arrays(R[:, None]*ca, R[:, None]*sa, z[:, None]), -1); b.grid(T, np.stack(np.broadcast_arrays(a[None]/(2*math.pi)*3, .960+.035*(p/(2*math.pi))[:, None]), -1), 'Shield', flip=True)
    q = np.linspace(0, 2*math.pi, 25); br = np.array([.0, .022, .042, .058, .068, .072, .080, .100, .104, .105]); bz = np.array([.086, .083, .074, .058, .038, .020, .0155, .0145, .0125, .008]); B = np.stack(np.broadcast_arrays(br[:, None]*np.cos(q), br[:, None]*np.sin(q), bz[:, None]), -1); b.grid(B, np.stack([.875+B[..., 0]*1.12, .125+B[..., 1]*1.12], -1), 'Shield')
    k = np.arange(6)*math.pi/3+.3; b.dome(np.stack([.090*np.cos(k), .090*np.sin(k), 0*k+.0145], 1), (0, 0, 1), .0075, 'Shield', 6, .5, uv=(.875, .125))
    k = np.arange(24)*math.pi/12; b.dome(np.stack([.395*np.cos(k), .395*np.sin(k), 0*k+.0086], 1), (0, 0, 1), .0045, 'Shield', 5, .4, uv=(.875, .125))
    h = np.linspace(-.40, .40, 9); P = np.stack([0*h, h, -.004-.030*np.exp(-(h/.10)**4)], 1); th = np.linspace(0, 2*math.pi, 9); G = P[:, None]+np.stack([.014*np.cos(th), 0*th, .010*np.sin(th)], -1)[None]; b.grid(G, np.stack(np.broadcast_arrays(h[:, None]*1.5, .960+.035*(th/(2*math.pi))[None]), -1), 'Shield', flip=False); return b
if __name__ == '__main__':
    clear()
    for f in (spar, passage, sweep, sea_shield): export(f().object(40))
    # the sail must stay clear of the shrouds and stays that LevelDetail.Rigging draws in front of it
    uu, vv = np.meshgrid(np.linspace(-1, 1, 121), np.linspace(0, 1, 121)); S = cloth(uu, vv).reshape(-1, 3); least = 9
    for s in (-1, 1):
        for a, c in (((1.42, .57, 3.71), (0, 6.7, -2.8)), ((1.44, .61, 1.26), (0, 6.78, -2.8)), ((1.44, .61, 3.89), (0, 6.78, -2.8))):
            for p in sag((s*a[0], a[1], a[2]), c, 200):
                if p[1] < 5.55: m = np.argmin(np.hypot(S[:, 0]-p[0], S[:, 1]-p[1])); least = min(least, p[2]-S[m, 2]) if np.hypot(*(S[m, :2]-p[:2])) < .1 else least
    print('ROPE CLEARANCE', round(least, 3)); assert least > .12
