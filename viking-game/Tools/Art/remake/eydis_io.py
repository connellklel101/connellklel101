"""Eydis: reads the mesh the game wears (Resources/HandBodies/Eydis.asset, text YAML) and dresses her for the studio.
Unity world is (x right, y up, z ahead), left-handed. Blender here is (-x, -z, y), so pictures aren't mirrored.
OBJ files import straight into the same frame, because Unity flips their x."""
import bpy, os, sys, re
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
WOLF = 'C:/Users/conne/Documents/WolfOfTwoBloods/viking-game/unity/Assets/_Wolf/'
ART = WOLF + 'Art/'
OUT = 'C:/Users/conne/AppData/Local/Temp/claude/s/938216955856/scratchpad/remake/eydis/'

def asset(path):
    """Unity text mesh -> dict: v, n (world metres), uv, bi, bw, tri, and keys {name: (ids, deltas)}."""
    s = open(path).read()
    count = int(re.search(r'm_VertexCount: (\d+)', s)[1])
    raw = bytes.fromhex(re.search(r'_typelessdata: ([0-9a-f]+)', s)[1])
    tri = np.frombuffer(bytes.fromhex(re.search(r'm_IndexBuffer: ([0-9a-f]+)', s)[1]), '<u4' if 'm_IndexFormat: 1' in s else '<u2').reshape(-1, 3).astype(int)
    a = 0; parts = []
    for size in (40, 8, 32):                                    # position normal tangent | uv | weights bones
        parts.append(np.frombuffer(raw, np.uint8, size * count, a).reshape(count, size)); a = -(-(a + size * count) // 16) * 16
    assert a == len(raw) or a - len(raw) < 16, (a, len(raw))
    f = lambda p, i, k, t='<f4': np.frombuffer(p[:, i:i + 4 * k].tobytes(), t).reshape(count, k)
    world = lambda p: np.column_stack((p[:, 0], p[:, 2], -p[:, 1]))
    d = dict(v=world(f(parts[0], 0, 3)) * 100., n=world(f(parts[0], 12, 3)), uv=f(parts[1], 0, 2), bw=f(parts[2], 0, 4), bi=f(parts[2], 16, 4, '<i4'), tri=tri, keys={})
    num = r'(-?[\d.e+-]+)'
    rows = re.findall(rf'- vertex: {{x: {num}, y: {num}, z: {num}}}\s+normal: .*\s+tangent: .*\s+index: (\d+)', s)
    shape = re.findall(r'- firstVertex: (\d+)\s+vertexCount: (\d+)\s+hasNormals', s)
    for name, (first, n) in zip(re.findall(r'- name: (\w+)\s+nameHash', s), shape):
        r = rows[int(first):int(first) + int(n)]
        d['keys'][name] = (np.array([int(q[3]) for q in r]), world(np.array([[float(k) for k in q[:3]] for q in r])) * 100)
    return d

blend = lambda p: np.column_stack((-p[:, 0], -p[:, 2], p[:, 1])).astype('f4')      # Unity world -> Blender
unity = lambda p: np.column_stack((-p[:, 0], p[:, 2], -p[:, 1])).astype('f4')      # and back

def mesh(name, p, tri, uv=None, normals=None):
    """p, normals in Blender axes; tri wound as Unity's, turned here because the axes mirror."""
    m = bpy.data.meshes.new(name); m.from_pydata(np.asarray(p, float).tolist(), [], np.asarray(tri)[:, ::-1].tolist()); m.update()
    m.polygons.foreach_set('use_smooth', np.ones(len(m.polygons), bool))
    if uv is not None:
        ids = np.empty(len(m.loops), 'i4'); m.loops.foreach_get('vertex_index', ids)
        m.uv_layers.new(name='UVMap').data.foreach_set('uv', np.asarray(uv, 'f4')[ids].ravel())
    if normals is not None: m.normals_split_custom_set_from_vertices(np.asarray(normals, float).tolist())
    o = bpy.data.objects.new(name, m); bpy.context.scene.collection.objects.link(o); return o

def obj(path):
    bpy.ops.wm.obj_import(filepath=path); o = bpy.context.selected_objects[0]; o.data.materials.clear(); return o

def lit(name, base, normal=None, bump=1., gloss=.5, gloss_map=None, colour=(1, 1, 1), st=None, alpha=False, cut=.5, sss=0., ao=None):
    """URP Lit as near as Principled gets: smoothness = gloss_map alpha * gloss, metallic = its red."""
    m = bpy.data.materials.new(name); t = m.node_tree; b = t.nodes['Principled BSDF']; N = t.nodes.new; L = t.links.new
    def tex(path, data):
        i = N('ShaderNodeTexImage'); i.image = bpy.data.images.load(path, check_existing=True)
        if data: i.image.colorspace_settings.name = 'Non-Color'; i.image.alpha_mode = 'CHANNEL_PACKED'
        if st:
            mp = N('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (st[0], st[1], 1); mp.inputs['Location'].default_value = (st[2], st[3], 0)
            L(N('ShaderNodeUVMap').outputs[0], mp.inputs[0]); L(mp.outputs[0], i.inputs[0])
        return i
    i = tex(base, False); L(i.outputs[0], b.inputs['Base Color'])
    if alpha:
        c = N('ShaderNodeMath'); c.operation = 'GREATER_THAN'; c.inputs[1].default_value = cut; L(i.outputs[1], c.inputs[0]); L(c.outputs[0], b.inputs['Alpha'])
    if normal:
        k = tex(normal, True); q = N('ShaderNodeNormalMap'); q.inputs[0].default_value = bump; L(k.outputs[0], q.inputs[1]); L(q.outputs[0], b.inputs['Normal'])
    if gloss_map:
        k = tex(gloss_map, True); r = N('ShaderNodeMath'); r.operation = 'MULTIPLY_ADD'; r.inputs[1].default_value = -gloss; r.inputs[2].default_value = 1
        L(k.outputs[1], r.inputs[0]); L(r.outputs[0], b.inputs['Roughness'])
        sp = N('ShaderNodeSeparateColor'); L(k.outputs[0], sp.inputs[0]); L(sp.outputs[0], b.inputs['Metallic'])
    else: b.inputs['Roughness'].default_value = 1 - gloss
    if sss: b.inputs['Subsurface Weight'].default_value = sss; b.inputs['Subsurface Radius'].default_value = (1, .45, .25); b.inputs['Subsurface Scale'].default_value = .002
    return m

def wear(o, m): o.data.materials.clear(); o.data.materials.append(m); return o

# The same two cameras for before and after, fixed in metres, not by the model's bounds.
def shoot(out, views=('full', 'face'), samples=None, size=(1200, 900), clay=False):
    import studio
    box = [bpy.data.objects.new('box', None)]
    from mathutils import Vector
    studio.bounds = lambda _o: (Vector((-.55, -.25, 0)), Vector((.55, .25, 1.83)))
    V = {'full': ((-.55, -1, .12), (.5, .5, .5), 1.45), 'face': ((-.5, -1, .06), (.5, .4, .905), .30),
         'front': ((0, -1, 0), (.5, .4, .918), .22), 'three': ((-.75, -1, .03), (.5, .4, .918), .22), 'side': ((-1, 0, 0), (.5, .5, .918), .22),
         'other': ((.8, -1, .05), (.5, .4, .918), .22), 'back': ((-.6, 1, .25), (.5, .6, .9), .3), 'eyes': ((-.25, -1, 0), (.5, .3, .931), .055), 'mouth': ((-.5, -1, 0), (.5, .3, .897), .06)}
    s = bpy.context.scene
    if samples: s.cycles.samples = samples
    s.view_layers[0].material_override = CLAY() if clay else None
    for k in views: studio.shoot(box, out, {k: V[k]}, (900, 1200) if k == 'full' else size)
    s.view_layers[0].material_override = None

def CLAY():
    m = bpy.data.materials.get('clay') or bpy.data.materials.new('clay'); b = m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value = (.42, .40, .38, 1); b.inputs['Roughness'].default_value = .55; return m
