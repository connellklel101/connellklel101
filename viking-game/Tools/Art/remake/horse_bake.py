"""Stage 4: coat shader on the dense horse, baked to the game mesh. Saves the nine PNGs and baked.blend (object Kolfaxi)."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from horse_lib import *
import time; t0 = time.time(); QUICK = 'quick' in sys.argv
bpy.ops.wm.open_mainfile(filepath=OUT+'low.blend'); hi, lo = bpy.data.objects['hi'], bpy.data.objects['low']; eyes = [bpy.data.objects[f'eye{s}'] for s in (1, -1)]
s = bpy.context.scene; s.render.engine = 'CYCLES'; pr = bpy.context.preferences.addons['cycles'].preferences; pr.compute_device_type = 'OPTIX'; pr.get_devices()
for d in pr.devices: d.use = d.type == 'OPTIX'
s.cycles.device = 'GPU'

# --- shader, written as sums: V() makes a node, the rest is arithmetic on sockets
mat = bpy.data.materials.new('dense'); nt = mat.node_tree; nt.nodes.clear(); L = nt.links.new
def node(kind, out=0, **k):
    n = nt.nodes.new('ShaderNode'+kind)
    for a, v in k.items():
        if a[0] == 'i' and a[1:].isdigit():
            i = n.inputs[int(a[1:])]
            if isinstance(v, bpy.types.NodeSocket): L(v, i)
            else: i.default_value = v
        else: setattr(n, a, v)
    return n.outputs[out]
def m(op, a, b=0., c=0.): return node('Math', operation=op, i0=a, i1=b, i2=c)
def add(a, b): return m('ADD', a, b)
def mul(a, b): return m('MULTIPLY', a, b)
def ramp(v, a, b, c=0., d=1.): return node('MapRange', interpolation_type='SMOOTHSTEP', i0=v, i1=a, i2=b, i3=c, i4=d)
def attr(n, vec=False): return node('Attribute', 1 if vec else 2, attribute_name=n)
def noise(v, scale, detail=1.): return node('TexNoise', i0=v, i2=scale, i3=detail)
def mixc(f, a, b, blend='MIX'):
    n = nt.nodes.new('ShaderNodeMix'); n.data_type = 'RGBA'; n.blend_type = blend
    for i, v in ((0, f), (6, a), (7, b)):
        if isinstance(v, bpy.types.NodeSocket): L(v, n.inputs[i])
        else: n.inputs[i].default_value = v if i == 0 else (*v, 1)
    return n.outputs[2]
pos = node('TexCoord', 3); flow = attr('flow', True)
def vm(op, a, b=(0, 0, 0), k=1.):
    n = nt.nodes.new('ShaderNodeVectorMath'); n.operation = op
    for i, v in ((0, a), (1, b)):
        if isinstance(v, bpy.types.NodeSocket): L(v, n.inputs[i])
        else: n.inputs[i].default_value = v
    if op == 'SCALE': (L(k, n.inputs[3]) if isinstance(k, bpy.types.NodeSocket) else setattr(n.inputs[3], 'default_value', k))
    return n.outputs[0]
wob = vm('SCALE', vm('SUBTRACT', node('TexNoise', 1, i0=pos, i2=38., i3=1.), (.5, .5, .5)), k=.55)          # hairs do not lie perfectly parallel
lay = vm('ADD', flow, wob)
def hairs(scale, length, steps):
    """Noise smeared along the lie of the coat (line integral convolution): reads as hair, needs no curves."""
    t = 0.
    for i in range(steps): t = add(t, noise(vm('ADD', pos, vm('SCALE', lay, k=length*(i/(steps-1)-.5))), scale))
    k = .5*steps; dev = .30*steps**.5; return ramp(t, k-dev, k+dev)
fine = hairs(640., .032, 14); lock = hairs(210., .060, 11); wisp = hairs(66., .15, 9)
fur, bare, mud, hoof, eye = (attr(n) for n in ('fur', 'bare', 'mud', 'hoof', 'eye')); base = attr('base', True)
# coat
tone = add(.36, add(mul(wisp, .30), add(mul(fine, .66), mul(lock, .36)))); coat = vm('SCALE', base, k=add(1., mul(fur, add(tone, -1.))))
coat = mixc(mul(mul(ramp(fine, .72, 1.), fur), .16), coat, (.30, .19, .11))
clod = mul(mud, ramp(add(mul(noise(pos, 70., 4.), .8), mul(fine, .3)), .42, .72)); coat = mixc(mul(clod, .82), coat, (.135, .092, .058))
# bare skin: pores and fine wrinkles
pore = node('TexVoronoi', 0, i0=pos, i2=430.); crease = noise(vm('MULTIPLY', pos, (1, 1, 2.2)), 160., 3.)
# horn: grain down the wall, growth rings round it
sx = node('SeparateXYZ', 2, i0=pos); grain = noise(vm('MULTIPLY', pos, (1, 1, .07)), 420., 2.); rings = noise(node('CombineXYZ', i2=add(sx, mul(noise(pos, 9.), .006))), 210., 1.)
horn = mixc(ramp(grain, .32, .68), (.034, .027, .022), (.072, .056, .043)); horn = mixc(ramp(rings, .35, .7, 0., .22), horn, (.028, .023, .020)); horn = mixc(mul(ramp(noise(pos, 45., 4.), .40, .62), ramp(sx, .055, .0)), horn, (.125, .088, .058))
# eye: brown iris with fine spokes, level pupil, dark white
loc = attr('local', True); u = node('SeparateXYZ', 0, i0=loc); v = node('SeparateXYZ', 1, i0=loc); rho = m('SQRT', add(mul(u, u), mul(v, v)))
pup = m('SQRT', add(m('POWER', m('ABSOLUTE', m('DIVIDE', u, .38)), 2.), m('POWER', m('ABSOLUTE', m('DIVIDE', v, .20)), 2.)))
spoke = noise(node('CombineXYZ', i0=mul(m('ARCTAN2', v, u), 3.), i1=mul(rho, .8)), 9., 3.)
iris = mixc(ramp(add(rho, mul(spoke, .25)), .45, .95), (.016, .0065, .003), (.040, .016, .0065)); iris = mixc(ramp(spoke, .35, .75, 0., .5), iris, (.045, .018, .007))
iris = mixc(ramp(rho, .74, .83), iris, (.030, .020, .016)); iris = mixc(ramp(pup, 1.02, .84), iris, (.0025, .003, .004))
horn = mixc(ramp(hoof, .5, 1., .75, 0.), horn, (.020, .015, .013)); col = mixc(ramp(hoof, .4, .6), coat, horn); col = mixc(eye, col, iris)
rough = add(.70, mul(fine, -.10)); rough = add(rough, mul(bare, -.20)); rough = add(rough, mul(clod, .32)); rough = node('Mix', i0=hoof, i2=rough, i3=add(.42, mul(grain, .22))); rough = node('Mix', i0=eye, i2=rough, i3=.04)
high = mul(fur, add(mul(fine, .00042), mul(lock, .00045))); high = add(high, mul(clod, .0007)); high = add(high, mul(bare, add(mul(ramp(pore, 0., .7), .00022), mul(crease, .0007))))
high = node('Mix', i0=ramp(hoof, .4, .6), i2=high, i3=add(mul(grain, .0005), mul(rings, .0008))); high = mul(high, add(1., mul(eye, -1.)))
bump = node('Bump', i0=1., i1=1.); L(high, next(i for i in bump.node.inputs if i.name == 'Height'))
ao = nt.nodes.new('ShaderNodeAmbientOcclusion'); ao.samples = 16; ao.inputs['Distance'].default_value = .16
bs = nt.nodes.new('ShaderNodeBsdfPrincipled'); L(bump, bs.inputs['Normal']); em = nt.nodes.new('ShaderNodeEmission'); out = nt.nodes.new('ShaderNodeOutputMaterial')
for o in (hi, *eyes): o.data.materials.clear(); o.data.materials.append(mat)

# --- the game mesh takes the eyes in
parts = [lo]
for e in eyes:
    c = e.copy(); c.data = e.data.copy(); bpy.context.collection.objects.link(c); c.data.materials.clear()
    for a in ('eye', 'local'): c.data.attributes.remove(c.data.attributes[a])
    for k in ('Hide', 'Hooves', 'Muzzle'): c.data.materials.append(bpy.data.materials[k])
    c.data.polygons.foreach_set('material_index', np.full(len(c.data.polygons), 2, 'i')); parts.append(c)
only(*parts); bpy.ops.object.join(); lo.name = lo.data.name = 'Kolfaxi'; lo.data.shade_smooth()
apply(lo, 'TRIANGULATE')
for a in [a.name for a in lo.data.attributes if a.name in ('hoof', 'sharp_edge', 'sharp_face')]: lo.data.attributes.remove(lo.data.attributes[a])
tri = len(lo.data.polygons); assert tri < 60000 and [x.name for x in lo.data.materials] == ['Hide', 'Hooves', 'Muzzle'], tri

SIZE = {'Hide': ('KolfaxiCoat', 4096), 'Hooves': ('KolfaxiHorn', 1024), 'Muzzle': ('KolfaxiMuzzle', 2048)}
if QUICK: SIZE = {k: (n, z//2) for k, (n, z) in SIZE.items()}
def run(tag, kind, samples, data):
    ims = {}
    for k, (nm, z) in SIZE.items():
        im = new_image(nm+tag, z, data); im.generated_color = (.5, .5, 1, 1) if kind == 'NORMAL' else (.02, .015, .012, 1) if tag == '' else (0, 1, 0, .4); t = bpy.data.materials[k].node_tree
        n = t.nodes.get('BakeTarget') or t.nodes.new('ShaderNodeTexImage'); n.name = 'BakeTarget'; n.image = im; n.select = True; t.nodes.active = n; ims[k] = im
    s.cycles.samples = samples; only(lo, hi, *eyes); bpy.context.view_layer.objects.active = lo
    bpy.ops.object.bake(type=kind, normal_space='TANGENT', normal_r='POS_X', normal_g='POS_Y', normal_b='POS_Z', use_selected_to_active=True, use_cage=False, cage_extrusion=.0035, max_ray_distance=.012, margin=24, margin_type='EXTEND', use_clear=False)
    print('baked', tag or 'colour', kind, round(time.time()-t0, 1)); return ims
L(bs.outputs[0], out.inputs[0]); nor = run('_Normal', 'NORMAL', 6, True)
for k, im in nor.items(): save_png(im, OUT+im.name+'.png')
L(em.outputs[0], out.inputs[0]); shade = node('Mix', i0=ao.outputs['AO'], i2=.45, i3=1.)
L(vm('SCALE', col, k=shade), em.inputs[0]); c = run('', 'EMIT', 8, False)
for k, im in c.items(): save_png(im, OUT+im.name+'.png')
L(node('CombineXYZ', i0=0., i1=ao.outputs['AO'], i2=rough), em.inputs[0]); f = run('_Finish', 'EMIT', 8, True)
for k, im in f.items():
    p = pixels(im); p[:, 3] = np.clip((1-p[:, 2])*1.25, 0, 1); p[:, 0] = p[:, 2] = 0; p = p.astype('f'); im.alpha_mode = 'CHANNEL_PACKED'; im.pixels.foreach_set(p.ravel()); im.update(); save_png(im, OUT+im.name+'.png')
for o in (hi, *eyes): bpy.data.objects.remove(o)
bpy.ops.wm.save_as_mainfile(filepath=OUT+'baked.blend'); print('triangles', tri, 'done', time.time()-t0)
