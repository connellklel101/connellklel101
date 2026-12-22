"""One fixed studio for before-and-after pictures: same lens, lights and exposure for every model.
import studio; studio.setup(); studio.shoot(objects, "out/prefix", views, size)"""
import bpy, math
from mathutils import Vector

ART = 'C:/Users/conne/Documents/WolfOfTwoBloods/viking-game/unity/Assets/_Wolf/Art/'

def setup():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene
    s.render.engine = 'CYCLES'; s.cycles.device = 'GPU'
    p = bpy.context.preferences.addons['cycles'].preferences
    p.compute_device_type = 'OPTIX'; p.refresh_devices()
    for d in p.devices: d.use = d.type == 'OPTIX'
    assert any(d.use for d in p.devices), 'no OptiX device'
    s.cycles.samples = 160; s.cycles.seed = 7
    s.cycles.use_denoising = True; s.cycles.denoiser = 'OPTIX'
    s.view_settings.view_transform = 'AgX'; s.view_settings.look = 'AgX - Medium High Contrast'
    w = bpy.data.worlds.new('Studio'); s.world = w
    w.node_tree.nodes['Background'].inputs[0].default_value = (.16, .175, .2, 1)
    return s

def surface(name, base=None, normal=None, rough=.6, metal=0, colour=(1, 1, 1), strength=1.0, alpha=False):
    m = bpy.data.materials.new(name); t = m.node_tree; b = t.nodes['Principled BSDF']
    b.inputs['Roughness'].default_value = rough; b.inputs['Metallic'].default_value = metal
    if base:
        i = t.nodes.new('ShaderNodeTexImage'); i.image = bpy.data.images.load(base, check_existing=True)
        x = t.nodes.new('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1
        x.inputs[7].default_value = (*colour, 1)
        t.links.new(i.outputs[0], x.inputs[6]); t.links.new(x.outputs[2], b.inputs['Base Color'])
        if alpha: t.links.new(i.outputs[1], b.inputs['Alpha'])
    else: b.inputs['Base Color'].default_value = (*colour, 1)
    if normal:
        i = t.nodes.new('ShaderNodeTexImage'); i.image = bpy.data.images.load(normal, check_existing=True)
        i.image.colorspace_settings.name = 'Non-Color'
        n = t.nodes.new('ShaderNodeNormalMap'); n.inputs[0].default_value = strength
        t.links.new(i.outputs[0], n.inputs[1]); t.links.new(n.outputs[0], b.inputs['Normal'])
    return m

def bounds(objects):
    p = [o.matrix_world @ Vector(c) for o in objects for c in o.bound_box]
    lo = Vector(map(min, zip(*p))); hi = Vector(map(max, zip(*p)))
    return lo, hi

def shoot(objects, out, views, size=(1200, 900), floor=True):
    """views: name -> (direction to the camera, (target as 0..1 of the bounds), share of the height framed)."""
    s = bpy.context.scene; s.render.resolution_x, s.render.resolution_y = size
    lo, hi = bounds(objects); span = hi - lo; r = max(span)
    made = []
    def link(o): s.collection.objects.link(o); made.append(o); return o
    if floor:
        me = bpy.data.meshes.new('floor'); k = r * 14
        me.from_pydata([(-k, -k, lo.z), (k, -k, lo.z), (k, k, lo.z), (-k, k, lo.z)], [], [(0, 1, 2, 3)])
        link(bpy.data.objects.new('floor', me)).data.materials.append(surface('floor', colour=(.10, .095, .09), rough=.85))
    cam = link(bpy.data.objects.new('cam', bpy.data.cameras.new('cam'))); s.camera = cam; cam.data.lens = 85
    lamps = [link(bpy.data.objects.new(n, bpy.data.lights.new(n, 'AREA'))) for n in ('key', 'fill', 'rim')]
    for name, (d, at, share) in views.items():
        c = Vector(lo[i] + span[i] * at[i] for i in range(3)); d = Vector(d).normalized()
        side = d.cross(Vector((0, 0, 1))).normalized(); frame = r * share
        cam.location = c + d * frame * 85 / 36 * size[0] / max(size) * 1.0
        cam.rotation_euler = (c - cam.location).to_track_quat('-Z', 'Y').to_euler()
        # Key 45 degrees round and 35 up, fill two stops lower, rim behind.
        for lamp, (a, up, power, wide, tint) in zip(lamps, ((-.8, .75, 1, .9, (1, .93, .84)), (1.1, .3, .25, 1.6, (.8, .88, 1)), (.55, .9, 1.25, .8, (.86, .92, 1)))):
            back = -1.1 if lamp.name.startswith('rim') else .9
            v = (d * back + side * -a + Vector((0, 0, up))).normalized()
            lamp.location = c + v * frame * 1.9
            lamp.rotation_euler = (c - lamp.location).to_track_quat('-Z', 'Y').to_euler()
            lamp.data.size = frame * wide; lamp.data.energy = power * 90 * frame ** 2; lamp.data.color = tint
        s.render.filepath = f'{out}_{name}.png'; bpy.ops.render.render(write_still=True)
    for o in made: bpy.data.objects.remove(o)
