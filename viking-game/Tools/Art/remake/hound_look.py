"""Contact sheets: several views in one picture, so that one look judges the whole animal."""
import bpy, os, numpy as np
from mathutils import Vector

def mesh(name, p, q, mat=None):
    me = bpy.data.meshes.new(name); n = len(q); k = q.shape[1]
    me.vertices.add(len(p)); me.vertices.foreach_set('co', np.asarray(p, 'f').ravel()); me.loops.add(n*k); me.loops.foreach_set('vertex_index', np.asarray(q, 'i').ravel())
    me.polygons.add(n); me.polygons.foreach_set('loop_start', np.arange(0, n*k, k, dtype='i')); me.update(calc_edges=True); me.shade_smooth()
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    if mat: me.materials.append(mat)
    return o

def clay(colour=(.42, .40, .38), rough=.62):
    m = bpy.data.materials.new('clay'); b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (*colour, 1); b.inputs['Roughness'].default_value = rough; return m

def sheet(path, views, cols=3, size=(640, 520), samples=24, floor=None, sun=2.6):
    """views: (direction to the camera, target point, width in metres)."""
    s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.device = 'GPU'; s.cycles.samples = samples; s.cycles.use_denoising = True; s.cycles.denoiser = 'OPTIX'
    s.render.resolution_x, s.render.resolution_y = size; s.view_settings.view_transform = 'AgX'; s.view_settings.look = 'AgX - Medium High Contrast'
    w = bpy.data.worlds.new('w'); s.world = w; w.node_tree.nodes['Background'].inputs[0].default_value = (.30, .32, .36, 1)
    made = []
    def link(o): s.collection.objects.link(o); made.append(o); return o
    if floor is not None:
        me = bpy.data.meshes.new('fl'); me.from_pydata([(-9, -9, floor), (9, -9, floor), (9, 9, floor), (-9, 9, floor)], [], [(0, 1, 2, 3)]); link(bpy.data.objects.new('fl', me)).data.materials.append(clay((.12, .11, .10), .9))
    cam = link(bpy.data.objects.new('cam', bpy.data.cameras.new('cam'))); s.camera = cam; cam.data.lens = 85; cam.data.clip_start = .01
    lamp = link(bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN'))); lamp.data.energy = sun; lamp.data.angle = .12; pics = []
    for i, (d, c, wide) in enumerate(views):
        d = Vector(d).normalized(); c = Vector(c); cam.location = c+d*wide*85/36; cam.rotation_euler = d.to_track_quat('Z', 'Y').to_euler()
        side = Vector((0, 0, 1)).cross(d).normalized(); lamp.rotation_euler = (d*.55-side*.8+Vector((0, 0, .8))).to_track_quat('Z', 'Y').to_euler()
        f = f'{path}_{i}.png'; s.render.filepath = f; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(f)
        a = np.empty(size[0]*size[1]*4, 'f'); im.pixels.foreach_get(a); pics.append(a.reshape(size[1], size[0], 4)); bpy.data.images.remove(im); os.remove(f)
    while len(pics) % cols: pics.append(np.ones_like(pics[0]))
    big = np.concatenate([np.concatenate(pics[i:i+cols], 1) for i in range(0, len(pics), cols)][::-1], 0)
    im = bpy.data.images.new('sheet', big.shape[1], big.shape[0]); im.pixels.foreach_set(big.ravel()); im.file_format = 'PNG'; im.filepath_raw = path+'.png'; im.save(); bpy.data.images.remove(im)
    for o in made: bpy.data.objects.remove(o)
