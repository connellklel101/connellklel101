# Making high-quality game models with headless Blender 5.2

Researched and tested on 22 December 2026 with Blender 5.2.3 LTS, an RTX 5080 and a Ryzen 9900X. This note covers the tools and the pipeline. The sibling notes cover the look of characters, animals and props.

**How to read the claims**

- **[ran]**: I ran it in `blender --background` on this PC and checked the result with numbers or a picture.
- **[read]**: I only read it. The number is the source, listed at the end.
- **[extract]**: I saw it only in search results. The blender.org release notes, manual and API pages refused automated reading (403).
- **[unconfirmed]**: general knowledge, or an open question.
- **Nothing was tested in Unity.** Import one prop and one rigged model and look at them before making a batch.

## The findings that matter most

1. **Call `bpy.ops.ed.undo_push(message='init')` before any sculpt operator.** Without it, `sculpt.mesh_filter`, face sets, masks and `sculpt.symmetrize` crash Blender 5.2.3 in background mode, because there is no undo stack. With it they all work. [ran]
2. **Real sculpt brushes work headless**, with a radius in metres. Pass `override_location=False`: `True` means "ignore my 3D points and use the mouse". [ran]
3. **A cage and a fixed triangulation decide normal-map quality.** Average error against the true high mesh: [ran]

   | Setup (1.1 M faces baked to 5,000 triangles, 1024 px) | Mean error | Worst 1% |
   |---|---|---|
   | Cage, triangulated **before** the bake, 8-bit | **0.25°** | 1.35° |
   | The same with a float image | 0.10° | 1.33° |
   | Baked on quads, then split along other diagonals | 1.40° | 8.16° |
   | No cage, ray distance only | 2.34° | 20.15° |
   | No normal map at all | 10.57° | 33.63° |

4. **Never set `image.colorspace_settings.name` after a bake.** It wipes the baked pixels to black, even when the value is the same. Create the image with `is_data=True`, or pack it first. [ran]
5. **Geometry Nodes inputs moved in 5.2.** `modifier["Socket_2"] = x` now raises TypeError. Use `modifier.properties.inputs.<identifier>.value`. [ran] [read 26]
6. **Static props need `bake_space_transform=True` and `FBX_SCALE_UNITS`** to leave the FBX with rotation 0 and scale 1. The defaults leave rotation -90 and scale 100. [ran]
7. **The SDF grid nodes are the best new tool for organic bases.** They join overlapping parts into one watertight skin with soft joins, in under a second. [ran]

## Features: what each is for, and whether it works headless

### Building the shape

| Feature | Good for | Headless | How I know |
|---|---|---|---|
| SDF grids (5.0): Mesh to SDF Grid, Offset, Fillet, Mean, Boolean, Grid to Mesh | Merging limbs, muscles and horns into one skin; carving | **Yes** | [ran] 4 spheres became 1 island with 0 non-manifold edges in 0.28 s. Boolean not run |
| Grid Dilate and Erode, Grid Clip (5.1) | Cleaning and trimming volumes | Not run; the nodes are there | [read 13] |
| Mesh Bevel node (5.2) | Bevels in a node tree | **Yes** | [ran] |
| Voxel remesh, `object.voxel_remesh` | Watertight even quads as a sculpt base or QuadriFlow input | **Yes** | [ran] 34,000 quads in 0.1 s |
| `multires_reshape` | Writing any scripted sculpt (numpy) into multires | **Yes** | [ran] matches to 0.0000001 |
| `sculpt.mesh_filter` | Whole-mesh smooth, inflate, sharpen, relax, enhance details | **Yes, after `undo_push`** | [ran] 8 types |
| Sculpt masks, face sets, `mask_from_cavity` | Limiting a filter to creases or regions | **Yes, after `undo_push`** | [ran] |
| `sculpt.brush_stroke` with bundled brushes | Wrinkles, scars, seams, folds along a path | **Yes**, with a 3D View override | [ran]; Blender's own tests do it too [read 33] |
| `sculpt.cloth_filter` | Cloth-like sculpting | **No**: it refuses to run | [ran] |
| `sculpt.detail_flood_fill` | Even dynamic-topology detail | **No** in my setup; use voxel remesh | [ran] |
| Scatter on Surface, Curve to Tube | Studs, scales, rope, straps with UVs | **Yes** | [ran] |
| Array, Instance on Elements, Randomize Transforms | Chain, stitches, variation | Bundled, not run | [ran] listing only |
| Loop Tools built in (5.2): To Circle, Flatten, Space | Clean loops round eyes, cuffs and holes | Not run | [read 2] [extract] |

### Retopology, UVs and bakes

| Feature | Good for | Headless | How I know |
|---|---|---|---|
| QuadriFlow, `object.quadriflow_remesh` | Even quads for props and simple bodies | **Yes**, 1 to 2 s for 3,000 faces | [ran] |
| Decimate (collapse) | LODs that keep UVs and weights | **Yes** | [ran] |
| Smart Project, Minimum Stretch unwrap, pack islands | UV layouts | **Yes** | [ran] `CONCAVE` packing took 20 to 28 s on a bevelled cube and filled no more than `AABB` |
| Selected to active bake with a cage | The main high-to-low step | **Yes**, 0.8 s at 1024 px on OptiX | [ran] |
| Multires bake: normals, displacement, vector displacement (5.0) | A base that already has multires | **Yes**, about 0.5 s | [ran] |
| AO, emission and pointiness bakes | Dirt, colour and curvature masks | **Yes** | [ran] |
| Material displacement on the high mesh | Pores or bark from a shader, with no real geometry | **Yes**; `BUMP`, `DISPLACEMENT` and `BOTH` baked the same | [ran] |
| Bevel shader node baked to itself | Rounded edges on hard props with no high mesh | **Yes**: 97 s the first time, 0.7 s the next | [ran] probably a one-time OptiX compile |
| Raycast shader node (5.1) | Decal projection, then bake | Not run | [read 13, 16] |

### Hair, cloth and rendering

| Feature | Good for | Headless | How I know |
|---|---|---|---|
| Hair curves and the bundled hair groups | Fur, beards, manes, braids | **Yes** | [ran] Generate, Clump, Frizz, Profile, Displace |
| Hair curves to tubes or UV-mapped cards | Getting hair into Unity | **Yes**, `object.convert(target='MESH')` | [ran] |
| Cloth modifier | Draping | **Yes**, 27.7 s for 6,561 vertices and 60 frames with self-collision | [ran] |
| XPBD Cloth Dynamics asset (5.2, experimental) | Draping | **Yes**, 1.7 s for the same drape. I saw no self-collision setting | [ran] |
| Geometry Nodes bake, `object.geometry_node_bake_single` | Freezing slow steps | **Yes**; save the .blend first | [ran] |
| Cycles on OptiX, EEVEE, compositor | Previews and contact sheets | **Yes** | [ran] |
| Light linking | Lighting one part of a preview | The settings take; result not judged | [ran] |
| Texture cache, Principled Thin Wall (5.2) | Big offline scenes, leaf previews | Not run; no use for game export | [read 1] |

## What changed in the Python API

The "Now" column is checked on 5.2.3. [ran]

| Old | Now |
|---|---|
| `mod["Socket_2"] = v` | `mod.properties.inputs.Socket_2.value = v`; for an attribute, `.type = 'ATTRIBUTE'` and `.attribute_name = 'UVMap'` |
| `action.fcurves` | Gone. `anim_utils.action_ensure_channelbag_for_slot(action, slot).fcurves` |
| `scene.node_tree` and the Composite node | Gone. `scene.compositing_node_group = tree`, ending in a Group Output |
| `BLENDER_EEVEE_NEXT` | `BLENDER_EEVEE` |
| Multires bake settings on `scene.render` | `scene.render.bake.type`, `.use_multires`, `.displacement_space`, run by `object.bake_image()` |
| Bakes land on every active image | Only on an image node that is active **and** selected; otherwise CANCELLED |
| `material.use_nodes = True` | Not needed: a new material already has a node tree |
| `tool_settings.unified_paint_settings` | `tool_settings.sculpt.unified_paint_settings` |
| Stroke entries with `pen_flip` | Leave it out of the entries |
| `curves_empty_hair_add` gives a bare object | It also adds a **Hair Dynamics** simulation: clear it when grooming |

From extracts only: 5.0.0's selected-to-active cage bake was broken and fixed in 5.0.1. Blender 5.1 moved to Python 3.13 and stopped loading user site-packages.

## Recommended pipeline

1. **Base shape.** Build in metres, Z up, **facing -Y**. In the exported file -Y becomes +Z [ran], which should be Unity's forward [unconfirmed].
   - Organic: overlapping parts, then `sdf_skin`.
   - Props: ordinary geometry with real bevels.
   - Faces, hands and hard-bending joints: keep or build proper edge loops. Remeshers lay an even grid that ignores joints [read 8].
2. **High detail**, biggest first: silhouette, then folds and muscle, then pores and weave. Mix `mesh_filter`, brush `stroke`s, numpy displacement and scattered instances. Put the finest pattern in a material and let the bake pick it up.
3. **Low mesh.** Best is an existing well-looped base with multires on it. Otherwise use `retopo`.
4. **Edges and UVs.** On props every hard edge must also be a UV border [read 15]. Keep organic models smooth.
5. **Triangulate now**, before the bake, and never again.
6. **Bake** with a cage: normal (1 sample), AO (64), then colour, roughness and metallic through emission. Join the high parts into one object first, since each source costs memory [read 19].
7. **Pack** metallic R, occlusion G, smoothness A for URP Lit, and turn sRGB off for that texture in Unity [extract].
8. **Rig.** Copy weights from a good source, limit to 4, clean, normalise, check. Then bend the joints in Blender and look.
9. **LODs** from the finished low mesh. The baked maps still fit, because the UVs survive.
10. **Export** one file and check it in Unity.
11. **Look at it.** Render high and low side by side from one camera. The twisted hair cards and dented stroke below showed up only that way.

## The code

This is one module, in order. A test script used it from start to finish in about 13 s: a 300,000-face body from parts, a brush stroke, retopo, 5 bakes, a packed mask, multires, a rig, 3 LODs, hair cards, a cloth drape and 2 FBX files. [ran] Not used in that test: `cage_object`, and a bake on objects with several materials.

Run scripts like this, so that a Python error gives a failing exit code:

```
blender.exe --background --factory-startup --python-exit-code 1 --python my_script.py
```

**Start, selection and modifiers**

```python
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
```

**Bundled assets and Geometry Nodes**

The files are `procedural_hair_node_assets.blend`, `geometry_nodes_essentials.blend` and `geometry_nodes_dynamics_assets.blend`.

```python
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
```

**One skin from many parts**

```python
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
```

**Sculpting**

The brush reached as far as `radius` and no further at the three sizes I measured. Space the points closely, about a tenth of the radius [unconfirmed]: at 0.4 of the radius the groove came out as a row of dents [ran]. Don't call `region_3d.update()`, which crashes in background mode [ran].

```python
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
```

```python
# points on the surface, found by ray casting
from mathutils.bvhtree import BVHTree
bv = BVHTree.FromObject(hi, bpy.context.evaluated_depsgraph_get())
path = [bv.ray_cast(Vector((x, -3, 1.1)), Vector((0, 1, 0)))[0] for x in np.linspace(-.25, .25, 100)]
stroke(hi, 'Crease Sharp', path, radius=.05, strength=1)
```

**Multires from a scripted sculpt**

```python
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
```

**Retopo and UVs**

```python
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
```

**Baking**

```python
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
```

**Hair and fur**

The orientation step matters. Without it the strips' width leaned off the skin by 0.41 on average, against 0.02 with it (0 is flat, 1 is edge-on). [ran] To comb, add `Displace Hair Curves` with a `Displace Vector` before making the cards.

```python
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
```

**Cloth**

```python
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
```

**Weights, actions and LODs**

```python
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
```

**FBX**

```python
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
```

**Compositor in 5.x** [ran]

```python
t = bpy.data.node_groups.new('Comp', 'CompositorNodeTree'); scene.compositing_node_group = t
t.interface.new_socket('Image', in_out='OUTPUT', socket_type='NodeSocketColor')
r = t.nodes.new('CompositorNodeRLayers'); o = t.nodes.new('NodeGroupOutput')
t.links.new(r.outputs['Image'], o.inputs[0])
```

**Freeze a Geometry Nodes step to disk** [ran]

```python
# the Bake node starts with no sockets: node.bake_items.new('GEOMETRY', 'Geometry') first
b = mod.bakes[0]; b.bake_mode = 'STILL'; b.bake_target = 'DISK'; b.use_custom_path = True; b.directory = '//bake'
bpy.ops.object.geometry_node_bake_single(session_uid=ob.session_uid, modifier_name=mod.name, bake_id=b.bake_id)
```

## FBX to Unity: axes, smoothing and tangents

What each export setting leaves in the file: [ran]

| Settings | Object rotation | Object scale | Vertices |
|---|---|---|---|
| Defaults (`-Z`, `Y`, `FBX_SCALE_NONE`) | -90, 0, 0 | 100 | Z up |
| `FBX_SCALE_UNITS` | -90, 0, 0 | 1 | Z up |
| **`FBX_SCALE_UNITS` + `bake_space_transform`** | **0** | **1** | **Y up** |
| Rigged, with or without `bake_space_transform` | Armature stays -90 | 1 | - |

- **Props:** use the third row and leave Unity's Bake Axis Conversion off.
- **Rigged models:** leave `bake_space_transform` off, since Blender warns it can break armatures and animation [read 12]. Bake Axis Conversion is Unity's own fix for the leftover -90 [read 7], but people report mixed results on bones [read 6]. Which is better here is **unconfirmed**: test one rig, then keep one setting for the whole project.
- **Normals:** in Unity set Normals to **Import**. Blender always writes them [read 10], so `mesh_smooth_type='OFF'` ("Normals Only") is enough. Unity wants smoothing groups if you import blend shape normals [read 7]; Blender writes shape key normals since 5.1 [read 13].
- **Tangents:** set Tangents to **Calculate Mikktspace** and leave `use_tspace` off. If you do export tangents, one face with more than 4 corners makes Blender skip them for the whole mesh with only a warning. [ran]
- **Green channel:** Unity wants Y+ (OpenGL) [read 32], which `POS_X, POS_Y, POS_Z` should give. Don't flip it. One article says Unity uses the DirectX form [read 28]; Unity's manual says otherwise.
- **Actions:** each becomes a take named `Rig|Walk`. [ran]
- **LODs:** Unity should group `_LOD0`, `_LOD1` and `_LOD2` by name [unconfirmed].
- **Hair cards:** averaged mipmaps make thin strands vanish with distance [read 35]. Unity's Mip Maps Preserve Coverage setting is the simple cure [extract].

## Pitfalls

**Crashes and silent failures**

- Python prints are lost when Blender crashes, unless stdout is line-buffered. `start()` does that. [ran]
- `%TEMP%\blender.crash.txt` names the function that crashed. [ran]
- QuadriFlow returns `{'CANCELLED'}` with only a warning on flipped or non-manifold meshes. It **doesn't raise**. [ran]
- QuadriFlow gave 3,790, 3,966, 4,088 and 4,164 triangles from the same input with `seed=0`. Save the result: baked maps won't fit a regenerated mesh. [ran]
- QuadriFlow is reported to fail or crash on very dense input [extract]. Feed it a voxel remesh, not the full sculpt.
- A mesh made by Geometry Nodes can carry one **empty** material slot, and a low mesh copied from the high one keeps its material. Clear both. [ran]

**Bakes**

- Save each baked PNG or `image.pack()` it before saving and reopening the .blend, or it comes back black. [ran]
- Use `image.save()`, not `save_render()`: on a colour image `save_render` applied the AgX view and turned 0.502 into 0.522. A float image saves as a 16-bit PNG. [ran]
- Diffuse baking turns metal black, so bake colour through emission [read 8]. `bake_channel` does.
- A cage 8 times too big did no harm on a simple head [ran], but expect fingers, armpits and layered clothes to catch their neighbours [unconfirmed]. Keep it just past the largest gap, or bake parts separately.
- Details thinner than a pixel vanish, so widen small bevels [read 15].

**Simulation and hair**

- Step every frame from 1, in order. The timings above all did.
- `Surface` appears twice on some hair groups, once as an object and once as geometry. `gn()` picks the one that takes your value. [ran]
- Round hair tubes are heavy: 732 hairs became 184,464 faces. As 5-segment cards they were 3,660. [ran]

## Open questions (unconfirmed)

- Everything on Unity's side: facing, the rig's -90, tangents, LOD grouping.
- How this holds up on a real character or animal. I used spheres, Suzanne, tubes and a simple body.
- Facial retopology: I found no bundled tool that makes animation-ready face loops.
- Loop Tools operators, the Raycast node, Hair Dynamics, Thin Wall, the texture cache and the 5.1 grid nodes were not run.

## Sources

I read these through a tool that answers questions about each page, so they are close readings, not word-for-word copies. The manual pages are Debian's copy of the **4.3** manual, so trust the [ran] results over them.

1. Digital Production: Blender 5.2 LTS: https://digitalproduction.com/2026/07/21/blender-5-2-lts-lands-with-node-physics.md
2. GameFromScratch: Blender 5.2 LTS: https://gamefromscratch.com/blender-5-2-lts-released/
3. 80 Level: Blender 5.2 LTS: https://80.lv/articles/blender-5-2-lts-has-been-released
4. Blender to Unity FBX exporter, readme: https://github.com/EdyJ/blender-to-unity-fbx-exporter
5. The same exporter, source: https://raw.githubusercontent.com/EdyJ/blender-to-unity-fbx-exporter/master/blender-to-unity-fbx-exporter.py
6. Unity forum: Bake Axis Conversion: https://discussions.unity.com/t/bake-axis-conversion-import-setting/792937
7. Unity manual: Model import settings: https://docs.unity.com/en-us/engine/current/manual/assets-and-media/asset-types/models/importing/fbximporter-model
8. Headless retopology and PBR bake in Blender 5.1: https://blender-mcp.com/blog/blender-ai-glb-quad-retopology-bake-pbr.html
9. 80 Level: hair cards from curves: https://80.lv/articles/free-hair-cards-from-curves-setup-for-blender
10. Blender source: FBX exporter: https://raw.githubusercontent.com/blender/blender/main/scripts/addons_core/io_scene_fbx/export_fbx_bin.py
11. Blender source: anim_utils (slots, channelbags): https://raw.githubusercontent.com/blender/blender/main/scripts/modules/bpy_extras/anim_utils.py
12. Blender source: FBX operator options: https://raw.githubusercontent.com/blender/blender/main/scripts/addons_core/io_scene_fbx/__init__.py
13. Digital Production: Blender 5.1: https://digitalproduction.com/2026/03/19/blender-5-1-is-here.md
14. Digital Production: Blender 5.0: https://digitalproduction.com/2025/11/20/blender-5-0-its-here.md
15. Marmoset: baking guidance: https://docs.marmoset.co/?p=1383
16. 80 Level: Blender 5.1: https://80.lv/articles/blender-5-1-now-available
17. 80 Level: Blender 5.0: https://80.lv/articles/blender-5-0-has-arrived
18. Linux Journal: Blender 5.1: https://www.linuxjournal.com/content/blender-51-released-faster-workflows-smarter-tools-and-major-performance-gains
19. Blender manual: render baking: https://sources.debian.org/src/blender-doc/4.3-1/manual/render/cycles/baking.rst
20. Blender manual: FBX: https://sources.debian.org/src/blender-doc/4.3-1/manual/addons/import_export/scene_fbx.rst
21. Blender manual: Multiresolution: https://sources.debian.org/src/blender-doc/4.3-1/manual/modeling/modifiers/generate/multiresolution.rst
22. Blender manual: remeshing: https://sources.debian.org/src/blender-doc/4.3-1/manual/modeling/meshes/retopology.rst
23. Blender manual: Geometry Nodes baking: https://sources.debian.org/src/blender-doc/4.3-1/manual/modeling/geometry_nodes/baking.rst
24. Blender manual: GPU rendering: https://sources.debian.org/src/blender-doc/4.3-1/manual/render/cycles/gpu_rendering.rst
25. Blender manual: Data Transfer: https://sources.debian.org/src/blender-doc/4.3-1/manual/modeling/modifiers/modify/data_transfer.rst
26. Blender Artists: setting node inputs from code: https://blenderartists.org/t/how-to-set-inputs-for-geometrynodes-modifiers-with-code-and-debug/1656979
27. StraySpark: Blender 5 for game developers (its speed figures are unverified): https://www.strayspark.studio/blog/blender-5-new-features-game-developers-2026
28. Novedge: tangent-space normal map pipeline: https://novedge.com/blogs/design-news/zbrush-tip-zbrush-centered-tangent-space-normal-map-pipeline
29. Novedge: joint topology: https://novedge.com/blogs/design-news/zbrush-tip-deformation-ready-joint-topology-with-zremesher
30. Unity Learn: normal map practice: https://learn.unity.com/course/3d-art-optimization-for-mobile-gaming-5474/unit/textures-5559/tutorial/alpha-channels-and-normal-map-best-practices-8603?version=2019.4
31. Unity manual: normal map texture type: https://docs.unity3d.com/6/Documentation/Manual/texture-type-normal-map.html
32. Unity manual: normal maps use Y+: https://docs.unity.com/en-us/engine/current/manual/materials-and-shaders/built-in/shader-built-in-configure-properties/standard-shader-texture-maps/material-parameter-normal-map/map
33. Blender source: headless sculpt stroke test: https://raw.githubusercontent.com/blender/blender/main/tests/python/sculpt_paint/brush_strength_curves_test.py
34. Unity manual: URP Lit: https://docs.unity.com/en-us/engine/6000.0/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/lit-shader
35. Lisyarus: mipmapping alpha-tested textures: https://lisyarus.github.io/blog/posts/exploring-ways-to-mipmap-alpha-tested-textures.html

**Seen only as search extracts, not opened:**

- Blender release notes: https://developer.blender.org/docs/release_notes/5.0/python_api/, https://developer.blender.org/docs/release_notes/5.0/corrective_releases/, https://developer.blender.org/docs/release_notes/5.0/cycles/, https://developer.blender.org/docs/release_notes/5.1/, https://developer.blender.org/docs/release_notes/5.2/modeling/, https://developer.blender.org/docs/release_notes/5.2/python_api/
- Volume grids in Geometry Nodes: https://code.blender.org/?p=12924
- QuadriFlow density: https://projects.blender.org/blender/blender/issues/70358
- URP channel packing: https://docs.unity3d.com/Manual/urp/shaders-in-universalrp-channel-packed-texture.html
- Preserve Coverage and alpha to coverage: https://discussions.unity.com/t/anti-aliased-alpha-test-the-esoteric-alpha-to-coverage/674016
