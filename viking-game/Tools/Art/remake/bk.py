#@ start
import bpy, os, sys, math, time
import numpy as np
from mathutils import Vector
from bpy_extras.view3d_utils import location_3d_to_region_2d

def start(gpu=True):
    """Call first in every headless script."""
    sys.stdout.reconfigure(line_buffering=True)      # else a crash eats all prints
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    bpy.ops.ed.undo_push(message='init')             # else sculpt operators crash Blender
    s = bpy.context.scene
    s.render.engine = 'CYCLES'
    if gpu:
        p = bpy.context.preferences.addons['cycles'].preferences
        p.compute_device_type = 'OPTIX'; p.get_devices()
        for d in p.devices: d.use = d.type == 'OPTIX'
        s.cycles.device = 'GPU'

def only(*obs):
    """Select just these; the first is active."""
    for x in bpy.context.view_layer.objects: x.select_set(False)
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]

def evaluated(ob):
    return ob.evaluated_get(bpy.context.evaluated_depsgraph_get())

def apply(ob, kind, **props):
    """Add a modifier, set it, apply it."""
    only(ob); m = ob.modifiers.new('tmp', kind)
    for k, v in props.items(): setattr(m, k, v)
    bpy.ops.object.modifier_apply(modifier=m.name)
#@ assets
def essentials(file, name):
    """Append a bundled node group. file is e.g. 'procedural_hair_node_assets.blend'."""
    if name in bpy.data.node_groups: return bpy.data.node_groups[name]
    path = os.path.join(bpy.utils.resource_path('LOCAL'), 'datafiles', 'assets', 'nodes', file)
    with bpy.data.libraries.load(path, link=False) as (src, dst):
        assert name in src.node_groups, src.node_groups
        dst.node_groups = [name]
    return dst.node_groups[0]

def gn(ob, group, values):
    """Add a Geometry Nodes modifier and set inputs by their shown name (5.2 API)."""
    m = ob.modifiers.new(group.name, 'NODES'); m.node_group = group
    for name, v in values.items():
        for it in group.interface.items_tree:
            if it.item_type != 'SOCKET' or it.in_out != 'INPUT' or it.name != name: continue
            sock = getattr(m.properties.inputs, it.identifier)
            try: sock.value = v; break
            except TypeError: pass                   # same name, other type (Surface: object or geometry)
        else: raise KeyError(name)
    return m

def new_tree(name):
    t = bpy.data.node_groups.new(name, 'GeometryNodeTree'); t.is_modifier = True
    t.interface.new_socket('Geometry', in_out='INPUT', socket_type='NodeSocketGeometry')
    t.interface.new_socket('Geometry', in_out='OUTPUT', socket_type='NodeSocketGeometry')
    return t, t.nodes.new('NodeGroupInput'), t.nodes.new('NodeGroupOutput')
#@ sdf
def sdf_skin(ob, voxel=.02, blend=.06, fillet=8):
    """Overlapping parts in one mesh -> one watertight skin with soft joins."""
    t, i, o = new_tree('SDF skin'); prev = i.outputs[0]
    for kind, sock, val in (('GeometryNodeMeshToSDFGrid', 'Voxel Size', voxel),
                            ('GeometryNodeSDFGridOffset', 'Distance', blend),
                            ('GeometryNodeSDFGridFillet', 'Iterations', fillet),
                            ('GeometryNodeSDFGridOffset', 'Distance', -blend),
                            ('GeometryNodeSDFGridMean', 'Iterations', 1),
                            ('GeometryNodeGridToMesh', 'Threshold', 0.0)):
        n = t.nodes.new(kind); n.inputs[sock].default_value = val
        if 'Band Width' in n.inputs: n.inputs['Band Width'].default_value = math.ceil(blend / voxel) + 3
        t.links.new(prev, n.inputs[0]); prev = n.outputs[0]
    t.links.new(prev, o.inputs[0])
    gn(ob, t, {}); only(ob); bpy.ops.object.modifier_apply(modifier=ob.modifiers[-1].name)
    ob.data.materials.clear()                        # node-made meshes carry an empty slot
#@ sculpt
def sculpt_filter(ob, kind, strength=.3, iterations=1):
    only(ob); bpy.ops.object.mode_set(mode='SCULPT')
    bpy.ops.sculpt.mesh_filter(type=kind, strength=strength, iteration_count=iterations)
    bpy.ops.object.mode_set(mode='OBJECT')

def stroke(ob, brush, points, radius, strength=.5):
    """A real brush stroke along object-space points on the surface. radius in metres."""
    only(ob); bpy.ops.object.mode_set(mode='SCULPT')
    w = bpy.context.window_manager.windows[0]
    a = next(a for a in w.screen.areas if a.type == 'VIEW_3D')
    r = next(r for r in a.regions if r.type == 'WINDOW')
    with bpy.context.temp_override(window=w, area=a, region=r):
        bpy.ops.brush.asset_activate(asset_library_type='ESSENTIALS',
            relative_asset_identifier='brushes/essentials_brushes-mesh_sculpt.blend/Brush/' + brush)
        sc = bpy.context.scene.tool_settings.sculpt
        for q in (sc.unified_paint_settings, sc.brush):
            q.use_locked_size = 'SCENE'; q.unprojected_size = radius * 2; q.strength = strength
        px = [location_3d_to_region_2d(r, a.spaces[0].region_3d, ob.matrix_world @ p) for p in points]
        bpy.ops.sculpt.brush_stroke(override_location=False, stroke=[     # True: ignore location, use the mouse
            dict(name='', location=p, mouse=m, mouse_event=m, pressure=1.0,   # the first pixel must be over the mesh
                 size=50, x_tilt=0, y_tilt=0, time=.02 * i, is_start=i == 0) for i, (p, m) in enumerate(zip(points, px))])
    bpy.ops.object.mode_set(mode='OBJECT')
#@ multires
def multires_from(base, sculpt_fn, levels=4):
    """Subdivide base, let sculpt_fn(co, no) move the dense vertices, store the result as multires."""
    only(base); m = base.modifiers.new('mr', 'MULTIRES')
    for _ in range(levels): bpy.ops.object.multires_subdivide(modifier='mr', mode='CATMULL_CLARK')
    m.levels = m.sculpt_levels = m.render_levels = levels
    me = bpy.data.meshes.new_from_object(evaluated(base)); n = len(me.vertices)
    co = np.empty(n * 3, np.float32); no = np.empty(n * 3, np.float32)
    me.vertices.foreach_get('co', co); me.vertex_normals.foreach_get('vector', no)
    me.vertices.foreach_set('co', np.asarray(sculpt_fn(co.reshape(-1, 3), no.reshape(-1, 3)), np.float32).ravel()); me.update()
    hi = bpy.data.objects.new(base.name + '_dense', me); bpy.context.collection.objects.link(hi)
    only(base, hi); bpy.ops.object.multires_reshape(modifier='mr')     # active = multires, selected = source
    return m, hi

def bake_multires(ob, image, kind='NORMALS', margin=16):
    """kind: NORMALS, DISPLACEMENT, VECTOR_DISPLACEMENT. The low side is the viewport level."""
    m = ob.modifiers['mr']; m.levels = 0; m.render_levels = m.total_levels
    b = bpy.context.scene.render.bake; b.use_multires = True; b.type = kind; b.margin = margin
    target(ob, image); only(ob); bpy.ops.object.bake_image(); b.use_multires = False
#@ retopo
def retopo(hi, faces, voxel, name='low', project=.05):
    """Even quads that hug the high mesh. For props, animals under fur, cloth; not for faces or hands."""
    lo = hi.copy(); lo.data = hi.data.copy(); lo.name = name; bpy.context.collection.objects.link(lo); only(lo)
    lo.data.remesh_voxel_size = voxel; lo.data.remesh_voxel_adaptivity = 0
    bpy.ops.object.voxel_remesh()                    # watertight, one winding: what QuadriFlow needs
    r = bpy.ops.object.quadriflow_remesh(mode='FACES', target_faces=faces, smooth_normals=True, seed=0)
    if r != {'FINISHED'}: raise RuntimeError('QuadriFlow refused the mesh')   # it cancels without raising
    apply(lo, 'SHRINKWRAP', target=hi, wrap_method='PROJECT', use_negative_direction=True,
          use_positive_direction=True, project_limit=project)
    lo.data.materials.clear()                        # or it would bake onto the high mesh's material
    only(lo); bpy.ops.object.shade_smooth(); return lo

def unwrap(ob, margin=.008, hard_angle=None, pack='AABB'):
    """hard_angle (degrees): props. Those edges become sharp AND UV borders."""
    only(ob)
    if hard_angle: bpy.ops.object.shade_smooth_by_angle(angle=math.radians(hard_angle))
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(hard_angle or 66), island_margin=margin, area_weight=.2)
    bpy.ops.uv.seams_from_islands()
    bpy.ops.uv.unwrap(method='MINIMUM_STRETCH', margin=margin)
    bpy.ops.uv.average_islands_scale()
    bpy.ops.uv.pack_islands(rotate=True, margin_method='FRACTION', margin=margin, shape_method=pack)      # CONCAVE can take 30 s
    bpy.ops.object.mode_set(mode='OBJECT')
#@ bake
def target(ob, image):
    """Make image the active image node of ob's material: that is where a bake lands."""
    if not ob.data.materials: ob.data.materials.append(bpy.data.materials.new(ob.name))
    nt = ob.data.materials[0].node_tree
    n = nt.nodes.get('BakeTarget') or nt.nodes.new('ShaderNodeTexImage'); n.name = 'BakeTarget'
    n.image = image; n.select = True; nt.nodes.active = n   # must be active AND selected

def new_image(name, size=2048, data=True, deep=False):
    return bpy.data.images.new(name, size, size, alpha=True, float_buffer=deep, is_data=data)

def bake(lo, hi, image, kind='NORMAL', cage=.03, samples=1, margin=16, cage_object=None):
    s = bpy.context.scene; s.cycles.samples = samples; target(lo, image); only(lo, *([hi] if hi else []))
    bpy.ops.object.bake(type=kind, normal_space='TANGENT', normal_r='POS_X', normal_g='POS_Y', normal_b='POS_Z',
        use_selected_to_active=bool(hi), use_cage=bool(hi), cage_extrusion=cage, max_ray_distance=0,
        cage_object=cage_object.name if cage_object else '', margin=margin, margin_type='EXTEND', use_clear=True)

def save_png(image, path):
    image.file_format = 'PNG'; image.filepath_raw = path; image.save()   # never save_render: it applies AgX

def pixels(image):
    a = np.empty(len(image.pixels), np.float32); image.pixels.foreach_get(a); return a.reshape(-1, 4)

def bake_channel(lo, hi, image, socket, **k):
    """Bake one Principled input of hi (e.g. 'Base Color', 'Roughness', 'Metallic') through emission."""
    undo = []
    for mat in filter(None, hi.data.materials):
        nt = mat.node_tree; bs = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
        out = nt.get_output_node('CYCLES'); em = nt.nodes.new('ShaderNodeEmission'); src = bs.inputs[socket]
        if src.is_linked: nt.links.new(src.links[0].from_socket, em.inputs['Color'])
        else:
            v = src.default_value; em.inputs['Color'].default_value = tuple(v) if hasattr(v, '__len__') else (v, v, v, 1)
        nt.links.new(em.outputs[0], out.inputs['Surface']); undo.append((nt, em, bs, out))
    bake(lo, hi, image, kind='EMIT', **k)
    for nt, em, bs, out in undo: nt.nodes.remove(em); nt.links.new(bs.outputs[0], out.inputs['Surface'])

def pack_mask(name, metallic, ao, roughness, size):
    """One map for URP Lit: R metallic, G occlusion, A smoothness."""
    im = new_image(name, size); im.alpha_mode = 'CHANNEL_PACKED'
    p = np.zeros((size * size, 4), np.float32)
    p[:, 0] = pixels(metallic)[:, 0]; p[:, 1] = pixels(ao)[:, 0]; p[:, 3] = 1 - pixels(roughness)[:, 0]
    im.pixels.foreach_set(p.ravel()); im.update(); return im
#@ hair
def grow_hair(skin, length, density, points=8, clump=.6, frizz=.2, radius=.004, seed=0):
    """Hair curves on skin, whose UV map must have no overlaps."""
    only(skin); bpy.ops.object.curves_empty_hair_add(); h = bpy.context.object
    h.modifiers.clear()                              # 5.2 adds a Hair Dynamics simulation by itself
    f = 'procedural_hair_node_assets.blend'
    gn(h, essentials(f, 'Generate Hair Curves'), {'Surface': skin, 'Hair Length': length, 'Control Points': points, 'Density': density, 'Seed': seed})
    gn(h, essentials(f, 'Clump Hair Curves'), {'Factor': clump, 'Guide Distance': length * .4})
    gn(h, essentials(f, 'Frizz Hair Curves'), {'Factor': frizz, 'Distance': length * .03})
    gn(h, essentials(f, 'Set Hair Curve Profile'), {'Radius': radius})
    return h

def hair_cards(hair, width, segments=5, name='cards'):
    """Each curve becomes a UV-mapped strip (U across, V root to tip)."""
    d = hair.copy(); d.data = hair.data.copy(); d.name = name; bpy.context.collection.objects.link(d)
    t, i, o = new_tree('cards'); N = t.nodes.new; L = t.links.new
    rs = N('GeometryNodeResampleCurve'); rs.inputs['Count'].default_value = segments + 1
    line = N('GeometryNodeCurvePrimitiveLine'); line.inputs['Start'].default_value = (-.5, 0, 0); line.inputs['End'].default_value = (.5, 0, 0)
    uv = N('ShaderNodeCombineXYZ'); c2m = N('GeometryNodeCurveToMesh'); c2m.inputs['Scale'].default_value = width
    for geo, dst, ax in ((rs, 'Curve', 1), (line, 'Profile Curve', 0)):
        sp = N('GeometryNodeSplineParameter'); cap = N('GeometryNodeCaptureAttribute'); cap.capture_items.new('FLOAT', 'f')
        L(geo.outputs[0], cap.inputs[0]); L(sp.outputs['Factor'], cap.inputs[1]); L(cap.outputs[0], c2m.inputs[dst]); L(cap.outputs[1], uv.inputs[ax])
    st = N('GeometryNodeStoreNamedAttribute'); st.data_type = 'FLOAT2'; st.domain = 'CORNER'; st.inputs['Name'].default_value = 'UVMap'
    # lay each strip flat on the skin: curve normal = tangent x stored surface normal
    nrm = N('GeometryNodeInputNamedAttribute'); nrm.data_type = 'FLOAT_VECTOR'; nrm.inputs['Name'].default_value = 'surface_normal'
    tan = N('GeometryNodeInputTangent'); cr = N('ShaderNodeVectorMath'); cr.operation = 'CROSS_PRODUCT'
    scn = N('GeometryNodeSetCurveNormal'); scn.inputs['Mode'].default_value = 'Free'
    L(i.outputs[0], scn.inputs['Curve']); L(tan.outputs[0], cr.inputs[0]); L(nrm.outputs[0], cr.inputs[1]); L(cr.outputs[0], scn.inputs['Normal'])
    L(scn.outputs[0], rs.inputs[0]); L(c2m.outputs[0], st.inputs[0]); L(uv.outputs[0], next(s for s in st.inputs if s.name == 'Value' and s.enabled)); L(st.outputs[0], o.inputs[0])
    gn(d, t, {}); only(d); bpy.ops.object.convert(target='MESH'); return bpy.context.object
#@ cloth
def drape(cloth, body, frames=60):
    """Settle cloth on body with the 5.2 XPBD asset, then freeze it."""
    s = bpy.context.scene; f = 'geometry_nodes_dynamics_assets.blend'
    col = bpy.data.collections.new('Effectors'); s.collection.children.link(col); col.objects.link(body)
    c = gn(body, essentials(f, 'Collider'), {})
    gn(cloth, essentials(f, 'Cloth Dynamics (Experimental)'), {'Effectors Collection': col})
    s.frame_start, s.frame_end = 1, frames
    for fr in range(1, frames + 1): s.frame_set(fr)  # simulation needs every frame, in order
    me = bpy.data.meshes.new_from_object(evaluated(cloth)); cloth.modifiers.clear(); cloth.data = me
    body.modifiers.remove(c); s.frame_set(1)
#@ rig
def copy_weights(src, dst, rig, influences=4):
    for g in src.vertex_groups:
        if g.name not in dst.vertex_groups: dst.vertex_groups.new(name=g.name)      # must exist first
    apply(dst, 'DATA_TRANSFER', object=src, use_vert_data=True, data_types_verts={'VGROUP_WEIGHTS'},
          vert_mapping='POLYINTERP_NEAREST', layers_vgroup_select_src='ALL', layers_vgroup_select_dst='NAME')
    only(dst)
    bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=influences)
    bpy.ops.object.vertex_group_clean(group_select_mode='ALL', limit=.01)
    bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL', lock_active=False)
    dst.parent = rig; dst.modifiers.new('Armature', 'ARMATURE').object = rig
    bad = [v.index for v in dst.data.vertices if abs(sum(g.weight for g in v.groups) - 1) > .01]
    assert not bad, f'{len(bad)} vertices without full weight'

def new_action(ob, name):
    """Slotted action (4.4+; action.fcurves is gone since 5.0). Returns its channelbag."""
    from bpy_extras import anim_utils
    act = bpy.data.actions.new(name); slot = act.slots.new(id_type='OBJECT', name=ob.name)
    ob.animation_data_create(); ob.animation_data.action = act; ob.animation_data.action_slot = slot
    return anim_utils.action_ensure_channelbag_for_slot(act, slot)

def lod(ob, ratio, suffix):
    d = ob.copy(); d.data = ob.data.copy(); d.name = ob.name.replace('_LOD0', '') + suffix; bpy.context.collection.objects.link(d)
    m = d.modifiers.new('d', 'DECIMATE'); m.ratio = ratio; m.use_collapse_triangulate = True
    only(d); bpy.ops.object.modifier_move_to_index(modifier='d', index=0); bpy.ops.object.modifier_apply(modifier='d'); return d
#@ fbx
def export_fbx(path, obs, skinned):
    """Model facing -Y, Z up, metres, transforms applied. Triangulate before the bake, not here."""
    only(*obs)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'ARMATURE', 'MESH', 'EMPTY'},
        axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_UNITS',      # default leaves scale 100
        bake_space_transform=not skinned,                                             # static: rotation 0
        mesh_smooth_type='OFF', use_tspace=False, use_triangles=False, use_mesh_modifiers=True,
        add_leaf_bones=False, use_armature_deform_only=True,
        bake_anim=skinned, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=0, path_mode='STRIP')
#@ end
