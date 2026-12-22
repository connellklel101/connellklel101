"""Pictures of the Sea-Wolf put together as the game does it (ShipBuilder.Hull, HouseFinish.ShipFittings/Sweeps, LevelDetail.Rigging).
blender -b -t 8 -P ship_look.py -- old|new [views,comma] [samples] [nowater] [grey]"""
import bpy, sys, os, math, re
from mathutils import Vector, Matrix
A = sys.argv[sys.argv.index('--')+1:]; SET = A[0]; NEW = SET == 'new'
ART = 'C:/Users/conne/Documents/WolfOfTwoBloods/viking-game/unity/Assets/_Wolf/Art/'
ROOT = 'C:/Users/conne/AppData/Local/Temp/claude/s/938216955856/scratchpad/remake/ship/'; FINAL = ROOT+'final/'
WATER = -.15
b = lambda x, y, z: Vector((-x, -z, y))              # a point in Unity's ship space (x starboard) -> Blender
VIEWS = {'bow': ((-5.6, 2.1, 11.6), (0, 1.0, 3.0), 35), 'title': ((8, 4.3, 9.5), (0, 1.9, 0), 32), 'side': ((-15.5, 2.2, 0), (0, 2.6, 0), 32),
         'prow': ((-2.1, 2.5, 9.6), (0, 1.95, 6.9), 45), 'prowside': ((-2.6, 2.3, 7.3), (0, 2.05, 7.1), 45), 'deck': ((.6, 2.7, -5.6), (0, .3, 1.2), 24),
         'stern': ((4.6, 2.3, -10.5), (0, 1.1, -4), 38), 'waist': ((-4.2, 1.5, 3.6), (0, .35, 1.6), 35), 'under': ((-5, -3.4, 7), (0, -.2, 1), 30),
         'bench': ((.2, 1.9, .9), (-.6, .25, 3.6), 28), 'top': ((0, 15, .01), (0, 0, 0), 35), 'sail': ((-2.5, 3.0, 5.2), (0, 4.1, -2.4), 30),
         'headfront': ((-.35, 2.55, 9.0), (0, 2.3, 7.2), 60), 'inside': ((.9, 1.25, -1.0), (-1.2, .1, 2.2), 26)}
bpy.ops.wm.read_factory_settings(use_empty=True); s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.device = 'GPU'
p = bpy.context.preferences.addons['cycles'].preferences; p.compute_device_type = 'OPTIX'; p.refresh_devices()
for d in p.devices: d.use = d.type == 'OPTIX'
s.cycles.samples = int(A[2]) if len(A) > 2 else 96; s.cycles.use_denoising = True; s.cycles.denoiser = 'OPTIX'
s.view_settings.view_transform = 'AgX'; s.view_settings.look = 'AgX - Medium High Contrast'; s.render.resolution_x, s.render.resolution_y = 1600, 1000
MATS = {}
def img(path, data):
    i = bpy.data.images.load(path, check_existing=True)
    if data: i.colorspace_settings.name = 'Non-Color'
    return i
def cull(m):
    """Hide faces seen from behind, as the game does."""
    t = m.node_tree; N = t.nodes.new; g = N('ShaderNodeNewGeometry'); x = N('ShaderNodeMixShader'); t.links.new(g.outputs['Backfacing'], x.inputs[0]); t.links.new(t.nodes['Principled BSDF'].outputs[0], x.inputs[1]); t.links.new(N('ShaderNodeBsdfTransparent').outputs[0], x.inputs[2]); t.links.new(x.outputs[0], t.nodes['Material Output'].inputs[0]); return m
def mat(name):
    """'medieval_wood_C79C75_24' is a Field material; '@Hull' is a Ship<name> set of the new maps."""
    if name in MATS: return MATS[name]
    m = MATS[name] = bpy.data.materials.new(name); t = m.node_tree; q = t.nodes['Principled BSDF']; N = t.nodes.new; L = t.links.new
    if 'grey' in A: q.inputs['Base Color'].default_value = (.4, .4, .4, 1); q.inputs['Roughness'].default_value = .6; return m
    def tex(path, data=False): n = N('ShaderNodeTexImage'); n.image = img(path, data); return n
    def bump(path):
        n = N('ShaderNodeNormalMap'); L(tex(path, True).outputs[0], n.inputs[1]); L(n.outputs[0], q.inputs['Normal'])
    if name[0] == '@':
        base, _, colour = name[1:].partition(':'); f = FINAL+'Ship'+base
        c = tex(FINAL+'Ship'+(colour or base)+'.png'); fin = tex(f+'_Finish.png', True); sp = N('ShaderNodeSeparateColor'); L(fin.outputs[0], sp.inputs[0])
        x = N('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = .6; L(c.outputs[0], x.inputs[6]); L(sp.outputs[1], x.inputs[7])
        L(x.outputs[2], q.inputs['Base Color']); L(sp.outputs[0], q.inputs['Metallic'])
        i = N('ShaderNodeMath'); i.operation = 'SUBTRACT'; i.inputs[0].default_value = 1; L(fin.outputs[1], i.inputs[1]); L(i.outputs[0], q.inputs['Roughness']); bump(f+'_Normal.png')
        if base == 'Sail': q.inputs['Transmission Weight'].default_value = 0; q.inputs['Subsurface Weight'].default_value = .25; q.inputs['Subsurface Radius'].default_value = (.02, .012, .008)
    else:
        r = re.match(r'(.*)_([0-9A-F]{6})_(\d+)$', name); base = r[1]; col = [(int(r[2][i:i+2], 16)/255)**2.2 for i in (0, 2, 4)]
        c = tex(ART+'Field/'+base+'.png'); x = N('ShaderNodeMix'); x.data_type = 'RGBA'; x.blend_type = 'MULTIPLY'; x.inputs[0].default_value = 1; x.inputs[7].default_value = (*col, 1)
        L(c.outputs[0], x.inputs[6]); L(x.outputs[2], q.inputs['Base Color']); q.inputs['Roughness'].default_value = 1-int(r[3])/100; q.inputs['Metallic'].default_value = .8 if 'iron' in base else 0
        n = ART+'Field/'+base+'_Normal'; bump(n+('.png' if os.path.exists(n+'.png') else '.jpg'))
    return cull(m)
W = {'oak': 'medieval_wood_C79C75_24', 'bark': 'knotted_pine_bark_78614F_25', 'iron': 'shield_iron_52524F_37', 'rope': 'brown_leather_C9966E_42', 'brass': 'shield_iron_FCB25C_41',
     'pale': 'medieval_wood_C7AD8A_29', 'amber': 'medieval_wood_C9AB7A_29', 'dark': 'knotted_pine_bark_3D2B21_13', 'bone': 'medieval_wood_DBCCA8_26', 'coal': 'mossy_rock_24211F_14',
     'steel': 'shield_iron_C2CFDB_45', 'hide': 'brown_leather_8A5C38_21', 'red': 'poly_wool_herringbone_8C1712_21', 'cream': 'poly_wool_herringbone_F7E6B5_21'}
O = lambda s: [W.get(k, k) for k in s.split()]
SLOTS = {'WolfStem': 'oak coal brass bone', 'Clinker': 'oak pale amber dark iron', 'HullDeck': 'oak pale amber dark iron', 'SeaChest': 'bark oak iron steel hide brass coal',
         'Spar': 'oak bark iron rope brass', 'Passage': 'red cream hide rope', 'Sweep': 'bone hide steel'}
if NEW: SLOTS.update({'WolfStem': '@Post coal brass @Prow', 'Clinker': '@Hull @Timber @Timber @Timber iron @Post', 'HullDeck': '@Timber @Timber @Timber @Timber iron @Rope',
                      'Spar': '@Timber @Timber iron @Rope brass', 'Passage': '@Sail @Sail hide @Rope', 'Sweep': '@Timber hide iron'})
SRC = {}
def place(name, at, scale=1, rot=None, mats=None):
    """at: Unity ship space. The OBJ importer of Unity mirrors x, and so does b()."""
    if name not in SRC:
        path = FINAL+name+'.obj'
        if not (NEW and os.path.exists(path)): path = ART+'Houses/'+name+'.obj'; new = False
        else: new = True
        bpy.ops.wm.obj_import(filepath=path, forward_axis='NEGATIVE_Z', up_axis='Y'); o = bpy.context.selected_objects[0]; o.data.transform(o.matrix_world); SRC[name] = o.data
        slots = O(SLOTS[name]) if new or not NEW else O({'SeaChest': 'bark oak iron steel hide brass coal'}.get(name, 'oak '*len(o.data.materials)))
        if not new and NEW: slots = (slots*9)[:len(o.data.materials)]
        assert len(o.data.materials) == len(slots), (name, len(o.data.materials)); 
        for i, m in enumerate(slots): o.data.materials[i] = mat(m)
        bpy.data.objects.remove(o)
    o = bpy.data.objects.new(name, SRC[name]); s.collection.objects.link(o); o.matrix_world = Matrix.Translation(b(*at)) @ (rot or Matrix()) @ Matrix.Diagonal((scale, 1, 1, 1)); return o
place('WolfStem', (0, 1.42, 5.966)); place('Clinker', (0, 0, 0)); place('HullDeck', (0, 0, 0)); place('SeaChest', (0, 0, 0)); place('Spar', (0, 0, -2.8)); place('Passage', (0, 0, 0))
for i, (side, z) in enumerate(((-1, -3.92), (1, -3.92), (-1, 3.92), (1, 3.92))):
    place('Sweep', (side*1.59, .66, z), side, Matrix.Rotation(math.radians(side*13), 4, 'Y'))
# shields
if NEW and os.path.exists(FINAL+'SeaShield.obj'):
    SLOTS['SeaShield'] = '@Shield'
    for side in (-1, 1):
        for i in range(-4, 5):
            end = abs(i) == 4; o = place('SeaShield', (side*(1.62 if end else 1.69), .47, i*1.12), 1, Matrix.Rotation(math.radians(-90*side)+(math.radians(9)*side*(1 if i > 0 else -1) if end else 0), 4, 'Z') @ Matrix.Rotation(math.radians(37*i*i+20*side), 4, 'Y'))
            if i % 2: o.data = SRC.get('b') or SRC.setdefault('b', o.data.copy()); o.data.materials[0] = mat('@Shield:ShieldBlue')
else:
    bpy.ops.wm.obj_import(filepath=ART+'Models/ShieldBound.obj', forward_axis='NEGATIVE_Z', up_axis='Y'); parts = bpy.context.selected_objects[:]; [o.data.transform(o.matrix_world) for o in parts]
    red, blue, bone, brass, iron, hide = (mat(k) for k in ('medieval_wood_8C1712_26', 'medieval_wood_26386B_26', 'medieval_wood_DBCCA8_26', W['brass'], W['steel'], W['hide']))
    for side in (-1, 1):
        for i in range(-4, 5):
            for o in parts:
                n = o.name.split('.')[0]; q = bpy.data.objects.new(n, o.data); s.collection.objects.link(q); q.matrix_world = Matrix.Translation(b(side*1.69, .47, i*1.12)) @ Matrix.Rotation(math.radians(-90*side), 4, 'Z')
                if not o.data.materials: o.data.materials.append(None)
                q.material_slots[0].link = 'OBJECT'; q.material_slots[0].material = ((red if i % 2 == 0 else blue) if int(n[5])%2 == 0 else bone) if n[:5] == 'board' else {'boss': iron, 'studs': brass}.get(n, hide)
    for o in parts: bpy.data.objects.remove(o)
# rigging, as LevelDetail.Rigging draws it
def beam(a, c, r, m):
    a, c = b(*a), b(*c); bpy.ops.mesh.primitive_cylinder_add(vertices=8, radius=r/2, depth=(c-a).length, location=(a+c)/2); o = bpy.context.object
    o.rotation_euler = (c-a).to_track_quat('Z', 'Y').to_euler(); o.data.materials.append(mat(m))
for k in (-1, 1):
    beam((k*1.42, .57, 3.71), (0, 6.7, -2.8), .045, W['rope'])
    for i in range(4):
        z = -2.78 if i == 1 else -4+i*2.63
        beam((k*1.44, .61, z), (0, 6.2 if i < 2 else 6.78, -2.8), .026, W['rope'])
        beam((k*1.43, .54, z), (k*1.43, .24 if NEW else 0, z), .135, W['bark'])
# stand-ins: rowers sit as Sweeps places them, hips .44 lower than standing; one stands at the helm
def man(x, y, z, seated):
    m = MATS.get('man') or bpy.data.materials.new('man'); MATS['man'] = m; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (.12, .10, .08, 1); m.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value = .9
    hip = y+(.50 if seated else .94)
    def limb(p, q, r):
        p, q = b(*p), b(*q); bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=10, radius=1, location=(p+q)/2); o = bpy.context.object; o.scale = (r, r, (q-p).length/2+r*.6); o.rotation_euler = (q-p).to_track_quat('Z', 'Y').to_euler(); o.data.materials.append(m); bpy.ops.object.shade_smooth()
    limb((x, hip, z), (x, hip+.5, z), .17); limb((x, hip+.68, z), (x, hip+.74, z), .10)
    for k in (-1, 1): limb((x+k*.12, hip-.02, z), (x+k*.2, y+.06, z-(.44 if seated else 0)), .075)
for x, z in ((-.74, -3.56), (.74, -3.56), (-.74, 4.39), (.74, 4.39)): man(x, 0, z, True)
if 'nocrew' not in A: man(-.41, 0, -.62, False)
# sea and dawn
if 'nowater' not in A:
    bpy.ops.mesh.primitive_plane_add(size=1, location=(0, 0, WATER)); o = bpy.context.object; m = o.modifiers.new('sea', 'OCEAN'); m.geometry_mode = 'GENERATE'; m.repeat_x = m.repeat_y = 5; m.spatial_size = 40; m.resolution = 16; m.viewport_resolution = 16
    m.wave_scale = .35; m.choppiness = .8; m.wind_velocity = 7; o.location = (-100, -100, WATER); m.random_seed = 3; bpy.ops.object.shade_smooth()
    w = bpy.data.materials.new('water'); q = w.node_tree.nodes['Principled BSDF']; q.inputs['Base Color'].default_value = (.008, .035, .045, 1); q.inputs['Roughness'].default_value = .12; o.data.materials.append(w); m = o.material_slots
    dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data = me; me.materials.clear(); me.materials.append(w); me.shade_smooth()
wd = bpy.data.worlds.new('w'); s.world = wd; t = wd.node_tree; bg = t.nodes['Background']; sky = t.nodes.new('ShaderNodeTexSky'); sky.sun_disc = False; sky.sun_elevation = math.radians(9); sky.sun_rotation = math.radians(-130)
t.links.new(sky.outputs[0], bg.inputs[0]); bg.inputs[1].default_value = .32
L = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); s.collection.objects.link(L); L.data.energy = 4.2; L.data.color = (1, .78, .55); L.data.angle = .012
for name in (A[1].split(',') if len(A) > 1 and A[1] != 'all' else VIEWS):
    at, to, lens = VIEWS[name]; cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); s.collection.objects.link(cam); s.camera = cam; cam.data.lens = lens; cam.data.clip_end = 400
    cam.location = b(*at); d = b(*to)-b(*at); cam.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler()
    # the sun stays over the camera's right shoulder, low
    h = Vector((d.x, d.y, 0)).normalized(); r = Vector((h.y, -h.x, 0)); sun = (h*.75-r*.75-Vector((0, 0, .42))) if name != 'under' else d; L.rotation_euler = sun.to_track_quat('-Z', 'Y').to_euler()
    s.render.filepath = f'{ROOT}look/{SET}_{name}{"_grey" if "grey" in A else ""}.png'; bpy.ops.render.render(write_still=True)
