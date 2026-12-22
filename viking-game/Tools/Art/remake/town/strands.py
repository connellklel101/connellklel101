"""Thatch and floor rushes: real stems laid in Blender and photographed from above, tiling every 2 m.
blender -b --factory-startup --python-exit-code 1 --python strands.py -- thatch|rush"""
import bpy, sys, os, math, numpy as np
kind = sys.argv[-1]; HERE = os.path.dirname(os.path.abspath(__file__)); OUT = HERE+'/tex/'; SIZE = 2048; T = 2.0; r = np.random.default_rng(11 if kind == 'thatch' else 12)
def smooth(k, seed):
    q = np.random.default_rng(seed); w = [(q.integers(-4, 5), q.integers(-4, 5), q.random()*6.28, q.random()) for _ in range(14)]
    return lambda x, y: sum(a*np.sin(2*np.pi*(i*x+j*y)/T+p) for i, j, p, a in w)/2.6
n1, n2, n3 = smooth(4, 1), smooth(4, 2), smooth(4, 3)
if kind == 'thatch':
    N = 46000; y = r.random(N)*T; x = r.random(N)*T; L = r.uniform(.28, .55, N); a = .055*n1(x, y)+r.normal(0, .045, N); d = r.uniform(.0021, .0038, N)
    z = .020*(1-((y/.333) % 1))+r.normal(0, .0045, N)+.006*n2(x, y)            # the butts of each course stand proud: 6 courses in 2 m
    p0 = np.stack([x, y, z+.012], 1); D = np.stack([np.sin(a), np.cos(a), -(.055+r.normal(0, .012, N))], 1); bend = r.normal(0, .006, N)
    c = np.array([.60, .47, .29])*np.exp(r.normal(0, .20, (N, 1))); grey = np.clip(.45+.30*n3(x, y)+r.normal(0, .25, N), 0, 1)[:, None]; c = c*(1-grey)+np.array([.41, .375, .315])*np.exp(r.normal(0, .18, (N, 1)))*grey; dark = r.random(N) < .07; c[dark] *= .45
else:
    N = 5200; x, y = r.random(N)*T, r.random(N)*T; L = r.uniform(.18, .62, N); a = 1.3*n1(x, y)+r.normal(0, .75, N); d = r.uniform(.0018, .0036, N); z = r.random(N)*.016+.004
    p0 = np.stack([x, y, z], 1); D = np.stack([np.sin(a), np.cos(a), r.normal(0, .010, N)], 1); bend = r.normal(0, .035, N)
    c = np.array([.56, .47, .27])*np.exp(r.normal(0, .22, (N, 1))); g = r.random(N) < .28; c[g] = np.array([.37, .39, .20])*np.exp(r.normal(0, .2, (g.sum(), 1))); c[r.random(N) < .12] *= .5
S = 5; K = 5; s = np.linspace(0, 1, S+1); side = np.stack([D[:, 1], -D[:, 0], 0*a], 1); side /= np.linalg.norm(side, axis=1, keepdims=True)
c0 = p0[:, None]+D[:, None]*(s[None, :, None]*L[:, None, None])+side[:, None]*(bend[:, None]*np.sin(np.pi*s)[None])[..., None]
th = np.linspace(0, np.pi, K); ring = c0[:, :, None]+side[:, None, None]*(np.cos(th)[None, None, :, None]*d[:, None, None, None])+np.array([0, 0, 1.])*(np.sin(th)[None, None, :, None]*(d*(1.0 if kind == 'thatch' else .45))[:, None, None, None])
V = ring.reshape(-1, 3); i = np.arange(N*(S+1)*K).reshape(N, S+1, K); F = np.stack([i[:, :-1, :-1], i[:, :-1, 1:], i[:, 1:, 1:], i[:, 1:, :-1]], -1).reshape(-1, 4)
shade = 1-.28*np.exp(-s[None]*9) if kind == 'thatch' else np.ones((1, S+1)); C = np.repeat((c[:, None]*(shade*np.exp(r.normal(0, .06, (N, S+1))))[..., None])[:, :, None], K, 2).reshape(-1, 3)
me = bpy.data.meshes.new('stems'); me.vertices.add(len(V)); me.vertices.foreach_set('co', V.astype('f').ravel()); me.loops.add(len(F)*4); me.loops.foreach_set('vertex_index', F.astype('i').ravel()); me.polygons.add(len(F)); me.polygons.foreach_set('loop_start', np.arange(0, len(F)*4, 4, dtype='i')); me.update(); me.shade_smooth()
A = me.color_attributes.new('Col', 'FLOAT_COLOR', 'POINT'); A.data.foreach_set('color', np.c_[C, np.ones(len(C))].astype('f').ravel())
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
sc = bpy.context.scene
for i in (-1, 0, 1):
    for j in (-1, 0, 1): o = bpy.data.objects.new('s', me); o.location = (i*T, j*T, 0); sc.collection.objects.link(o)
base = bpy.data.meshes.new('b'); base.from_pydata([(-9, -9, -.012), (9, -9, -.012), (9, 9, -.012), (-9, 9, -.012)], [], [(0, 1, 2, 3)]); b = bpy.data.objects.new('b', base); sc.collection.objects.link(b); b.pass_index = 1
cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); cam.data.type = 'ORTHO'; cam.data.ortho_scale = T; cam.location = (T/2, T/2, 1); sc.camera = cam
sc.render.engine = 'CYCLES'; p = bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type = 'OPTIX'; p.refresh_devices()
for q in p.devices: q.use = q.type == 'OPTIX'
sc.cycles.device = 'GPU'; sc.cycles.use_denoising = False; sc.render.resolution_x = sc.render.resolution_y = SIZE; sc.view_settings.view_transform = 'Raw'; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGB'; sc.render.image_settings.color_depth = '16'; sc.display_settings.display_device = 'sRGB'
def look(what, samples, ground):
    m = bpy.data.materials.new(what); t = m.node_tree; t.nodes.clear(); o = t.nodes.new('ShaderNodeOutputMaterial'); e = t.nodes.new('ShaderNodeEmission'); t.links.new(e.outputs[0], o.inputs[0]); g = t.nodes.new('ShaderNodeNewGeometry')
    if what == 'colour': a = t.nodes.new('ShaderNodeAttribute'); a.attribute_name = 'Col'; t.links.new(a.outputs[0], e.inputs[0])
    if what == 'normal': v = t.nodes.new('ShaderNodeVectorMath'); v.operation = 'MULTIPLY_ADD'; v.inputs[1].default_value = (.5,)*3; v.inputs[2].default_value = (.5,)*3; t.links.new(g.outputs['Normal'], v.inputs[0]); t.links.new(v.outputs[0], e.inputs[0])
    if what == 'height': x = t.nodes.new('ShaderNodeSeparateXYZ'); q = t.nodes.new('ShaderNodeMath'); q.operation = 'MULTIPLY_ADD'; q.inputs[1].default_value = 10; q.inputs[2].default_value = .4; t.links.new(g.outputs['Position'], x.inputs[0]); t.links.new(x.outputs[2], q.inputs[0]); t.links.new(q.outputs[0], e.inputs[0])
    if what == 'mask': e.inputs[0].default_value = (1, 1, 1, 1)
    if what == 'shade': a = t.nodes.new('ShaderNodeAmbientOcclusion'); a.samples = 1; a.inputs['Distance'].default_value = .05; t.links.new(a.outputs['AO'], e.inputs[0])
    bm = m
    if ground is not None: bm = bpy.data.materials.new('g'+what); bt = bm.node_tree; bt.nodes.clear(); bo = bt.nodes.new('ShaderNodeOutputMaterial'); be = bt.nodes.new('ShaderNodeEmission'); bt.links.new(be.outputs[0], bo.inputs[0]); be.inputs[0].default_value = (*ground, 1)
    me.materials.clear(); me.materials.append(m); base.materials.clear(); base.materials.append(bm); sc.cycles.samples = samples; sc.cycles.pixel_filter_type = 'BOX'; sc.cycles.filter_width = 1; sc.render.filepath = OUT+f'raw_{kind}_{what}.png'; bpy.ops.render.render(write_still=True)
look('colour', 24, (.05, .035, .02)); look('normal', 24, (.5, .5, 1)); look('height', 16, None); look('shade', 96, None)
if kind == 'rush':
    look('mask', 24, (0, 0, 0))
