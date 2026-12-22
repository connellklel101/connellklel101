"""Stage 3: coat masks on the dense horse, game mesh, UVs. Saves low.blend (objects hi, eyes, low)."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from horse_lib import *
import bmesh, time; t0 = time.time()
bpy.ops.wm.open_mainfile(filepath=OUT+'hi.blend'); hi = bpy.data.objects['hi']; Fz = np.load(OUT+'frames.npz')
bpy.ops.ed.undo_push(message='init')

# --- eyes: ball, clear bulge, iris and level pupil are painted; the back is never seen
def eyeball(sg, na=28, nr=10):
    FE, c, r = Fz['FE'], Fz['eye'], EYE['r']-.0008; v = [[0, 0, r+.0021]]; f = []
    for i in range(1, nr+1):
        a = np.radians(86*i/nr); bulge = .0021*np.exp(-(a/.62)**4)
        for j in range(na): b = 2*np.pi*j/na; v.append([(r+bulge)*np.sin(a)*np.cos(b), (r+bulge)*np.sin(a)*np.sin(b), (r+bulge)*np.cos(a)])
    for j in range(na): f.append((0, 1+j, 1+(j+1) % na))
    for i in range(nr-1): f += [(1+i*na+j, 1+(i+1)*na+j, 1+(i+1)*na+(j+1) % na, 1+i*na+(j+1) % na) for j in range(na)]
    v = np.array(v); w = (c + v@FE)*[sg, 1, 1]; flip = (np.linalg.det(FE) > 0) == (sg < 0)                         # frames may be left-handed
    ob = make(f'eye{sg}', w, [g[::-1] for g in f] if flip else f)
    uv = ob.data.uv_layers.new(name='UVMap'); vi = np.array([l.vertex_index for l in ob.data.loops]); q = v[vi, :2]/(r*2.15)*[Fz['fwd'], 1]
    uv.data.foreach_set('uv', (q+.5).astype('f').ravel()); store(ob, 'eye', np.ones(len(v))); store(ob, 'local', np.c_[v[:, 0]*Fz['fwd'], v[:, 1], v[:, 2]]/r)
    p, no = get(ob); m = ((p-c*[sg, 1, 1])*no).sum(1).mean(); assert m > 0, 'eye inside out'; return ob
eyes = [eyeball(1), eyeball(-1)]

# --- coat: which way the hair lies, and where it is dark, pale, bare or muddy
P, NO = get(hi); E = edges(hi); n = len(P); ax = abs(P[:, 0]); sg = np.sign(P[:, 0]); x, y, z = P.T; hs, hh = head_from(P)
G = np.array([  # z, y, x  ->  direction z, y, x(outward)   reach
 [.95, 1.95, .1, -.45, -.9, .1, .14], [.80, 1.75, .13, -.40, -.92, .1, .16], [.62, 1.55, .16, -.45, -.9, .1, .16], [.72, 1.35, .2, -.35, -.95, .1, .14], [.55, 1.25, .28, -.35, -.95, 0, .13],
 [.50, 1.0, .28, -.15, -1, 0, .12], [.35, 1.35, .28, -.75, -.65, 0, .14], [.15, 1.25, .33, -.93, -.35, 0, .16], [-.10, 1.2, .33, -.95, -.30, 0, .16], [.15, .95, .3, -.8, -.6, 0, .14], [-.15, .9, .28, -.85, -.5, 0, .14],
 [.1, 1.48, .1, -.95, -.1, .5, .14], [-.2, 1.48, .1, -.95, -.1, .5, .14], [-.27, 1.12, .33, -.6, .5, 0, .07], [-.30, 1.28, .33, -.5, .75, 0, .07], [-.40, 1.30, .33, .3, .9, 0, .06], [-.42, 1.12, .34, .2, -.8, 0, .07],
 [-.50, 1.50, .2, -.8, -.4, .4, .13], [-.62, 1.35, .3, -.6, -.75, .1, .14], [-.80, 1.30, .22, -.4, -.9, 0, .13], [-.65, 1.05, .33, -.25, -.97, 0, .14], [-.45, .95, .3, -.3, -.95, 0, .11], [-.60, .75, .26, -.45, -.9, 0, .12]])
def flow_at(p, sgn):
    a = np.c_[p[:, 2], p[:, 1], abs(p[:, 0])]; d = np.zeros((len(p), 3)); W = np.zeros(len(p))+1e-9
    for g in G: w = np.exp(-(((a-g[:3])/g[6])**2).sum(1)); d += w[:, None]*g[[5, 4, 3]]; W += w
    low = smooth(.90, .72, p[:, 1])*50*W.max(); d = d/W[:, None]; k = smooth(.92, .74, p[:, 1])[:, None]; d = d*(1-k)+k*np.array([0, -1, -.04])
    front = np.exp(-(((p-[0, 1.16, .78])/[.16, .16, .10])**2).sum(1)); r = np.c_[abs(p[:, 0]), p[:, 1]-1.16, 0*p[:, 0]]+[0, -.03, 0]; r /= np.linalg.norm(r, axis=1)[:, None]+1e-6; d = d*(1-front[:, None])+r*front[:, None]      # whorl on the breast
    s, h = head_from(p); up = head_to(0, 0)-head_to(1, 0); up /= np.linalg.norm(up); dn = head_to(0, -1)-head_to(0, 0)
    hd = smooth(-.02, .05, s)*smooth(-.40, -.33, h)*(p[:, 2] > .9); c = np.array([.165, .0]); wh = np.c_[abs(p[:, 0]), s-c[0]]; q = wh/(np.linalg.norm(wh, axis=1)[:, None]+1e-6)     # whorl between the eyes
    face = -up*q[:, 1:]+np.array([1, 0, 0])*q[:, :1]*.8; cheek = up*.55+dn*.8; m = smooth(-.02, -.10, h)[:, None]*smooth(.52, .40, s)[:, None]; f = face*(1-m)+cheek*m
    d = d*(1-hd[:, None])+f*hd[:, None]; b, Le, axx, fr, sdv = ear_frame(); t = (p*[1, 1, 1]*np.c_[sgn, np.ones((len(p), 2))]-b)@axx/Le; e = smooth(.05, .2, t)*(p[:, 1] > 2.0)*(p[:, 2] > 1.0); d = d*(1-e[:, None])+axx*e[:, None]
    return d*np.c_[sgn, np.ones((len(p), 2))]
F = flow_at(P, sg); F -= NO*(F*NO).sum(1)[:, None]; F /= np.linalg.norm(F, axis=1)[:, None]+1e-6; F = blur(F, E, n, 6); F /= np.linalg.norm(F, axis=1)[:, None]+1e-6; store(hi, 'flow', F)
q = P*np.c_[sg, np.ones((n, 2))]; n1 = vnoise(P*5, 1); n2 = vnoise(P*14, 2); n3 = vnoise(P*40, 3)
bare = np.maximum.reduce([smooth(.555, .64, hs+.02*n2*.5)*(hh > -.23)*(z > 1.1)*.85, np.exp(-(np.linalg.norm(q-EYE_AT, axis=1)/.031)**6), smooth(.026, .010, np.linalg.norm(q-Fz['eye'], axis=1)*0+1)])
from_eye = np.linalg.norm(q-EYE_AT, axis=1)
hoof = (y < .086-.036*np.clip(np.where(z > 0, (.628-z)/.106, (-.570-z)/.106), 0, 1)+.0015*n3).astype(float); hoof = blur(hoof*(y < .1), E, n, 5)
leg = smooth(.98, .56, y+.05*n1)*(1-smooth(.62, .9, y)*0); muz = smooth(.36, .57, hs+.03*n1)*(z > 1.1)
pale = np.maximum.reduce([.95*np.exp(-(((z+.30)/.17)**2+((y-1.02)/.13)**2)), .75*smooth(1.0, .82, y)*(abs(z) < .45)*smooth(.4, .3, abs(z-.0)), .6*np.exp(-(((z-.38)/.08)**2+((y-.93)/.1)**2)), .7*np.exp(-(((hs-.27)/.10)**2+((hh+.17)/.05)**2))*(z > .9), .55*np.exp(-(((hs-.215)/.05)**2+((hh+.085)/.03)**2))*(z > .9), .5*np.exp(-(((z+.86)/.06)**2+((y-1.08)/.13)**2))])
back = smooth(1.36, 1.5, y)*(z < .5)*(z > -.75)*.55 + .25*smooth(-.03, 0, hh)*(hs > .02)*(z > .9)
mud = np.clip(smooth(.26, .02, y+.10*n2+.05*n3)*.62*smooth(-.35, .6, n3+.5*n2) + .5*smooth(.93, .80, y)*(abs(z) < .5)*smooth(.45, .8, n3), 0, 1)*(1-.0*hoof)
body = np.array([.088, .037, .0165]); paler = np.array([.175, .092, .046]); dark = np.array([.0155, .0108, .0092]); skin = np.array([.022, .017, .0165]); rich = np.array([.060, .026, .013])
C = body*(1+.16*n1+.07*n2)[:, None]; C = C+(paler-C)*(pale*(.8+.2*n2))[:, None]; C = C+(rich-C)*np.clip(back, 0, 1)[:, None]
C = C+(dark-C)*np.clip(np.maximum(leg*.96, muz*.9), 0, 1)[:, None]; C = C+(skin-C)*bare[:, None]
eb, Le, axx, fr, sdv = ear_frame(); te = (q-eb)@axx/Le; inear = smooth(.0, .5, (NO*np.c_[sg, np.ones((n, 2))])@fr)*smooth(.05, .3, te)*(y > 2.02)*(z > 1.0); C = C+(np.array([.05, .032, .026])-C)*(inear*.8)[:, None]; C *= (1-.6*smooth(.55, .95, te)*(y > 2.05)*(z > 1.0))[:, None]
store(hi, 'base', C); store(hi, 'bare', bare); store(hi, 'mud', mud); store(hi, 'hoof', hoof); store(hi, 'eye', np.zeros(n)); store(hi, 'fur', np.clip(1-bare-.55*muz-.08*leg-.5*inear, .12, 1)*(1-hoof))
print('masks', time.time()-t0)

# --- game mesh: collapse where it is flat, keep the head and the joints dense
lo = hi.copy(); lo.data = hi.data.copy(); lo.name = 'low'; bpy.context.collection.objects.link(lo)
for a in list(lo.data.attributes):
    if a.name in ('flow', 'base', 'bare', 'mud', 'eye', 'fur', 'local'): lo.data.attributes.remove(a)
g = lo.vertex_groups.new(name='thin'); keep = np.maximum.reduce([.72*(hs > -.05)*(hh > -.36)*(z > .86), .90*(from_eye < .046), .86*(hs > .5)*(z > 1.1), .60*(y < .70), .66*(y < .26), .80*(y < .018)]); keep = blur(np.maximum(keep, .30), E, n, 6)
lv = np.rint((1-keep)*20).astype(int)
for k in np.unique(lv):
    if k: g.add(np.where(lv == k)[0].tolist(), float(k/20), 'REPLACE')
only(lo); m = lo.modifiers.new('t', 'TRIANGULATE'); bpy.ops.object.modifier_apply(modifier='t'); T = len(lo.data.polygons)
m = lo.modifiers.new('d', 'DECIMATE'); m.ratio = 55500/T; m.vertex_group = 'thin'; m.vertex_group_factor = 4.; m.use_symmetry = True; m.symmetry_axis = 'X'; m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier='d'); lo.vertex_groups.clear()
# even out the triangles: slide along the skin, turn bad edges, stay on the dense surface
from mathutils.bvhtree import BVHTree
hp, _ = get(hi); hq_ = np.empty(len(hi.data.loops), 'i'); hi.data.loops.foreach_get('vertex_index', hq_); hs_ = np.empty(len(hi.data.polygons), 'i'); hi.data.polygons.foreach_get('loop_start', hs_); tree = BVHTree.FromPolygons(hp.tolist(), [a.tolist() for a in np.split(hq_, hs_[1:])])
for turn in range(3):
    p, no = get(lo); e = edges(lo); nn = len(p); ln = np.linalg.norm(p[e[:, 0]]-p[e[:, 1]], axis=1); bend = np.zeros(nn); np.maximum.at(bend, e.ravel(), np.repeat(1-(no[e[:, 0]]*no[e[:, 1]]).sum(1), 2)); slide = .6*smooth(.75, .25, bend)[:, None]
    for _ in range(5):
        d = blur(p, e, nn, 1, 1.)-p; d -= no*(d*no).sum(1)[:, None]; p = p+slide*d
    p = np.array([tree.find_nearest(v)[0] for v in p.tolist()]); p0 = get(lo)[0]; f = np.empty(len(lo.data.polygons)*3, 'i'); lo.data.polygons.foreach_get('vertices', f); f = f.reshape(-1, 3)
    def facing(v): g = np.cross(v[f[:, 1]]-v[f[:, 0]], v[f[:, 2]]-v[f[:, 0]]); return g/(np.linalg.norm(g, axis=1)[:, None]+1e-12)
    want = facing(p0); vn = no[f].mean(1)
    for _ in range(30):                                                                          # take back every step that turns a face over
        bad = ((facing(p)*want).sum(1) < .5) | (((facing(p)*vn).sum(1) < .2) & ((want*vn).sum(1) >= .2))
        if not bad.any(): break
        p[f[bad]] = p0[f[bad]]
    print('steps taken back', (p == p0).all(1).sum(), 'faces against their neighbours', ((facing(p)*vn).sum(1) < 0).sum()); put(lo, p)
    if turn < 2: only(lo); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.beautify_fill(angle_limit=np.radians(35)); bpy.ops.object.mode_set(mode='OBJECT')
p, _ = get(lo); p[:, 1] = np.where(p[:, 1] < -.0055, -.012, p[:, 1]); put(lo, p)                        # flat, clean soles
print('game mesh', T, '->', len(lo.data.polygons), time.time()-t0)

# --- slots and islands: cut by part, so each opens flat; the coat is solid noise, so cuts do not show
me = lo.data; me.materials.clear(); P, NO = get(lo); nf = len(me.polygons); fv = np.empty(nf*3, 'i'); me.polygons.foreach_get('vertices', fv); fv = fv.reshape(-1, 3); c = P[fv].mean(1)
fn = np.cross(P[fv[:, 1]]-P[fv[:, 0]], P[fv[:, 2]]-P[fv[:, 0]]); fn /= np.linalg.norm(fn, axis=1)[:, None]+1e-12; s, h = head_from(c); sd = c[:, 0] > 0; q = c*np.c_[np.where(sd, 1, -1), np.ones((nf, 2))]; qn = fn*np.c_[np.where(sd, 1, -1), np.ones((nf, 2))]
te = (q-eb)@axx/Le; isear = (te > .12) & (c[:, 1] > 2.02) & (c[:, 2] > 1.0); head = (s > -.01) & (h > -.36) & (c[:, 2] > .90) & ~isear & ((h > -.31) | (s > .1))
hv = np.empty(len(P), 'f'); me.attributes['hoof'].data.foreach_get('value', hv); hoof = (hv[fv].mean(1) > .5)
muzzle = head & (s > .515); part = np.where(c[:, 1] < (.80 if True else 0), np.where(c[:, 2] > 0, 3, 4), 2)
part[head] = 1; part[isear] = 5; part[isear & (qn@fr > .0)] = 6; part[muzzle] = 7; part[hoof] = np.where(c[hoof, 2] > 0, 8, 9); part[hoof & (fn[:, 1] < -.7)] += 2
slot = np.zeros(nf, 'i'); slot[hoof] = 1; slot[muzzle] = 2; label = part*2+sd
for nm in ('Hide', 'Hooves', 'Muzzle'): me.materials.append(bpy.data.materials.new(nm))
me.polygons.foreach_set('material_index', slot)
bm = bmesh.new(); bm.from_mesh(me); bm.edges.ensure_lookup_table(); cut = 0
for e in bm.edges:
    f = e.link_faces
    if len(f) != 2: continue
    a, b = f[0].index, f[1].index; e.seam = bool(label[a] != label[b]); mid = (e.verts[0].co+e.verts[1].co)/2
    if part[a] in (3, 4, 8, 9) and label[a] == label[b]:                                        # open leg tubes and hoof walls along the inside
        inside = .204; za, zb = c[a], c[b]; mz = .53 if za[2] > 0 else np.interp(mid.z, [.1, .2, .45, .55, .8], [-.62, -.672, -.68, -.665, -.60]); mz = np.interp(mid.z, [0, .1, .2, .6, .8], [.60, .57, .525, .535, .535]) if za[2] > 0 else mz
        if abs(mid.x) < inside and (za[2]-mz)*(zb[2]-mz) < 0: e.seam = True; cut += 1
bm.to_mesh(me); bm.free(); print('leg seams', cut, 'faces a part', dict(zip(*np.unique(part, return_counts=True))), 't', time.time()-t0)
# the zigzag seam is fine, but stray one-face islands are not: give lone faces to their neighbours
if 'UVMap' not in me.uv_layers: me.uv_layers.new(name='UVMap')
bpy.context.scene.tool_settings.use_uv_select_sync = True                                      # UV tools then work on the picked faces only
only(lo); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_mode(type='FACE')
for k, dens in ((0, None), (1, None), (2, None)):
    bpy.ops.mesh.select_all(action='DESELECT'); lo.active_material_index = k; bpy.ops.object.material_slot_select()
    bpy.ops.uv.unwrap(method='ANGLE_BASED', margin=.001); print('unwrapped', k, time.time()-t0); bpy.ops.uv.average_islands_scale()
bpy.ops.object.mode_set(mode='OBJECT')
uv = np.empty(nf*6, 'f'); me.uv_layers.active.data.foreach_get('uv', uv); uv = uv.reshape(-1, 3, 2)
big = {1: 1.62, 5: 1.25, 6: 1.25}                                                                # the face gets more texels
for k, v in big.items(): i = part == k; uv[i] = uv[i]*v
me.uv_layers.active.data.foreach_set('uv', uv.astype('f').ravel())
bpy.ops.object.mode_set(mode='EDIT')
for k, mar in ((0, .0035), (1, .012), (2, .008)):
    bpy.ops.mesh.select_all(action='DESELECT'); lo.active_material_index = k; bpy.ops.object.material_slot_select()
    bpy.ops.uv.pack_islands(rotate=True, rotate_method='ANY', scale=True, margin_method='FRACTION', margin=mar, shape_method='CONCAVE')
bpy.ops.object.mode_set(mode='OBJECT')
# eyes share the muzzle's map: shrink that layout and stand the two eyes in a strip on the right
uv = np.empty(nf*6, 'f'); me.uv_layers.active.data.foreach_get('uv', uv); uv = uv.reshape(-1, 3, 2); i = slot == 2; uv[i] = uv[i]*[.80, .80]*1.0; me.uv_layers.active.data.foreach_set('uv', uv.astype('f').ravel())
for k, e in enumerate(eyes):
    a = np.empty(len(e.data.loops)*2, 'f'); e.data.uv_layers[0].data.foreach_get('uv', a); a = a.reshape(-1, 2)*.185+[.808, .02+.30*k]; e.data.uv_layers[0].data.foreach_set('uv', a.astype('f').ravel())
area = lambda k: abs(np.cross(np.c_[uv[slot == k][:, 1]-uv[slot == k][:, 0]], np.c_[uv[slot == k][:, 2]-uv[slot == k][:, 0]])).sum()/2 if False else (abs((uv[slot == k][:, 1, 0]-uv[slot == k][:, 0, 0])*(uv[slot == k][:, 2, 1]-uv[slot == k][:, 0, 1])-(uv[slot == k][:, 1, 1]-uv[slot == k][:, 0, 1])*(uv[slot == k][:, 2, 0]-uv[slot == k][:, 0, 0])).sum()/2)
[print('uv box', k, uv[slot == k].reshape(-1, 2).min(0), uv[slot == k].reshape(-1, 2).max(0)) for k in range(3)]
wa = np.linalg.norm(np.cross(P[fv[:, 1]]-P[fv[:, 0]], P[fv[:, 2]]-P[fv[:, 0]]), axis=1)/2
for k, sz in ((0, 4096), (1, 1024), (2, 2048)): print('slot', k, 'faces', (slot == k).sum(), 'fill %.2f' % area(k), 'px/cm %.1f' % (sz*np.sqrt(area(k)/wa[slot == k].sum())/100))
bpy.ops.object.select_all(action='DESELECT'); me.shade_smooth()
bpy.ops.wm.save_as_mainfile(filepath=OUT+'low.blend'); print('done', time.time()-t0)
