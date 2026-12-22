"""Quick looks. args: blend, prefix, views (comma), optional stride phase; clay unless 'tex'."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, studio
from mathutils import Vector
from horse_lib import *
a = sys.argv[sys.argv.index('--')+1:]
V = {'side': ((5, -.3, 1.15), (0, -.3, 1.15), 2.75), 'front': ((0, -5, 1.15), (0, 0, 1.15), 2.5), 'back': ((0, 5, 1.0), (0, 0, 1.0), 2.2), 'top': ((0, -.3, 6), (0, -.3001, 0), 2.7),
     'q': ((4, -3.4, 1.9), (0, -.35, 1.12), 2.6), 'rear': ((3.6, 3.6, 1.8), (0, -.1, 1.0), 2.4), 'under': ((3, -2, .1), (0, -.1, .85), 1.9),
     'hside': ((5, -1.2, 1.87), (0, -1.2, 1.87), .86), 'hq': ((3.5, -4.2, 2.1), (.02, -1.22, 1.87), .8), 'hfront': ((.0, -5, 2.6), (0, -1.2, 1.88), .75), 'hlow': ((3, -5, 1.0), (0, -1.25, 1.8), .7),
     'legs': ((4, -2.5, .5), (0, -.55, .42), .95), 'hind': ((4.5, 2.2, .6), (.1, .66, .45), 1.0), 'hindside': ((5, .66, .42), (0, .66, .42), .95), 'foreside': ((5, -.54, .42), (0, -.54, .42), .95),
     'eye': ((3, -3.4, 2.1), tuple(EYE_AT[[0, 2, 1]]*[1, -1, 1]), .2), 'nose': ((3, -3.8, 1.75), (.03, -1.44, 1.7), .28), 'flank': ((5, -.6, 1.6), (.3, .25, 1.1), .6), 'chest': ((2.5, -5, 1.6), (.1, -.7, 1.15), .6), 'poll': ((3, -2, 3), (.0, -1.05, 2.05), .4), 'hooves': ((3, -3, .7), (.2, -.58, .1), .38)}
def look(prefix, views, res=640, samples=24, sil=False):
    s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.device = 'GPU'; p = bpy.context.preferences.addons['cycles'].preferences
    p.compute_device_type = 'OPTIX'; p.refresh_devices()
    for d in p.devices: d.use = d.type == 'OPTIX'
    s.cycles.samples = samples; s.cycles.use_denoising = True; s.cycles.denoiser = 'OPTIX'; s.view_settings.view_transform = 'AgX'; s.view_settings.look = 'AgX - Medium High Contrast'
    w = bpy.data.worlds.new('w'); s.world = w; w.node_tree.nodes['Background'].inputs[0].default_value = (.20, .22, .25, 1)
    s.render.resolution_x = s.render.resolution_y = res
    cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); s.collection.objects.link(cam); s.camera = cam; cam.data.type = 'ORTHO'
    sun = bpy.data.objects.new('s', bpy.data.lights.new('s', 'SUN')); s.collection.objects.link(sun); sun.data.energy = 3.4; sun.data.angle = .1
    for n in views:
        at, to, k = V[n]; at = Vector(at); to = Vector(to); cam.location = to+(at-to).normalized()*5; d = (to-at).normalized()
        cam.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler(); cam.data.ortho_scale = k
        r = d.cross(Vector((0, 0, 1))); r = r.normalized() if r.length > .01 else Vector((1, 0, 0))
        sun.rotation_euler = (d*.55 + r*.75 - Vector((0, 0, .85))).to_track_quat('-Z', 'Y').to_euler()
        s.render.filepath = f'{OUT}{prefix}_{n}.png'; bpy.ops.render.render(write_still=True)
    sheet([f'{OUT}{prefix}_{n}.png' for n in views], f'{OUT}{prefix}.png')
def sheet(files, out, cols=2):
    a = []
    for f in files:
        i = bpy.data.images.load(f, check_existing=False); w, h = i.size; a.append(pixels(i).reshape(h, w, 4))
    while len(a) % cols: a.append(np.zeros_like(a[0]))
    rows = [np.concatenate(a[k:k+cols], 1) for k in range(0, len(a), cols)]; b = np.concatenate(rows[::-1], 0)
    i = bpy.data.images.new('sheet', b.shape[1], b.shape[0]); i.pixels.foreach_set(b.astype('f').ravel()); save_png(i, out)
if __name__ == '__main__':
    bpy.ops.wm.open_mainfile(filepath=OUT+a[0]+'.blend')
    if 'tex' not in a[3:]:
        m = bpy.data.materials.new('clay'); b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (.36, .33, .30, 1); b.inputs['Roughness'].default_value = .5
        for o in bpy.context.scene.objects:
            if o.type == 'MESH' and not o.hide_render: o.data.materials.clear(); o.data.materials.append(m)
    else:
        for o in bpy.context.scene.objects:
            if o.type == 'MESH' and o.name.split('.')[0] == 'Kolfaxi': coated(o)
            if o.name.split('.')[0] == 'KolfaxiHair' and 'cards' not in a: haired(o)
    for x in a[3:]:
        if x.startswith('stride'):
            for o in bpy.context.scene.objects:
                if o.type == 'MESH' and o.name.split('.')[0] in ('form', 'hi', 'low', 'Kolfaxi'): m3 = np.array(o.matrix_world.to_3x3()); w = np.array([v.co[:] for v in o.data.vertices])@m3.T; g = stride_pose(np.c_[w[:, 0], w[:, 2], -w[:, 1]], float(x[6:]), 1., 'walk' not in a, 'fade' in a); o.data.vertices.foreach_set('co', (np.c_[g[:, 0], -g[:, 2], g[:, 1]]@m3).astype('f').ravel()); o.data.update()
    look(a[1], a[2].split(','))
