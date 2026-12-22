# Blender research: animals, props, ships and buildings

Working notes for an AI agent that builds models with Blender 5.2's Python API, headless (no mouse sculpting; RTX 5080, OptiX), for a Viking action RPG in Unity 7 URP. Setting: 9th-century England. Camera: third person, with close-ups in cutscenes. Researched 22 December 2026.

## 0. How to read this

**Where each fact comes from**

| Tag | Meaning |
|---|---|
| [S12] | A page or file that was opened and read; see section 15 |
| [Q3] | Seen only as a search-result summary; the page itself was not read. Treat as a lead |
| [L] | Read in the local Blender 5.2 install, Blender's 5.2 source, or this project's installed URP package |
| **[J]** | Own judgement: no source confirmed it. Check it by eye |

**What has and hasn't been tested**

- Neither Blender nor Unity was run for these notes. **The bpy snippets have never been executed.** Operator, modifier and property names were checked against the sources tagged beside them where a tag is given; run each snippet once on a test cube before building on it.
- The four numpy helpers in 2.2 (`vnoise`, `fbm`, `convexity`, `wood`) *were* run in ordinary Python 3.12: noise is continuous and within -1 to 1, a folded sheet reads positive on the ridge and negative in the valley, flats read 0, and one million points of 5-octave noise take about 2.3 s.
- Numbers in centimetres and degrees are for Blender in metres, scale 1.0, applied transforms.

---

## 1. What makes the biggest visible difference, in order

The order is own judgement [J], from how often sources stressed a point and how visible it is at 2–6 m.

### 1. Get silhouette and proportions right before adding any detail
- **Why:** primary forms are the silhouette, secondary forms are the medium chunks, tertiary forms are the tiny details, and each level must stay below the one above it [S1][S2]. No texture rescues a wolf with a dog's stop or a hull with equal strakes.
- **By script:** build from a table of measured landmarks (sections 3, 5, 6, 7), render a flat black silhouette from the side, front and three-quarter views, and compare it with the numbers *before* the detail pass.
- **Looks amateur when:** cylinders for legs, straight backs, spheres for heads, everything mirrored perfectly.

### 2. Vary everything that a hand made
- **Why:** straight, equal, evenly spaced parts are the clearest sign of a script. Avoid exact halves and repeated equal spacing; use roughly 2:1 relationships [S1]. Artists build medieval planks from cubes with only a few cuts, bent out of true by hand [S3].
- **By script:** every plank, rivet, stitch, spoke and shingle draws its own width, length, thickness, twist, bow, offset, colour and grain origin from a seeded generator. Section 2.3 has ranges.
- **Looks amateur when:** variation is only in colour, or is the same small jitter on every axis.

### 3. Real edges: bevels of different widths, broken by wear
- **Why:** a perfectly sharp edge catches no light. A weapon breakdown lists one bevel width everywhere as a mistake: large parts get wide bevels, small parts narrow ones [S4]. High-poly edges should be slightly *softer* than reality, so that they bake and read at a distance [S5].
- **By script:** per-edge bevel weights × noise (2.4), then chips and dents on convex edges only (2.5).
- **Looks amateur when:** one Bevel modifier at 0.002 with no variation; or worn edges in the colour map with no change of shape under them.

### 4. Bake a dense model down; do not ship the bare low-poly shape
- **Why:** this is where "too clean, too smooth" gets fixed. Tool marks, dents, grain relief, stitch pull, muscle and fur flow live in a 1–10 million-triangle source, and the game mesh gets the normal, AO and curvature.
- **By script:** 2.2 to 2.8.
- **Looks amateur when:** the "high poly" is only the low poly with a subdivision modifier.

### 5. Materials follow how the thing was made
- Grain runs **along** each plank and shows rings on the end. Iron has hammer facets, scale and a polished edge. Hide is stretched over boards and puckers at stitches. A solid (3D) wood texture gives matching face and end grain for free (4.1).
- **Looks amateur when:** a tiling wood photo runs across the plank, or continues unbroken from one plank to the next.

### 6. Roughness contrast, in layers that follow the object's history
- Build wear in order: clean material, finish, scratches, dust or oil, handling, edge damage and heavy dirt [S4]. Give large areas somewhere to rest, and put the detail where hands, joints and blows are [S1][S4].
- **By script:** masks from convexity, AO, height above ground and hand position (2.7).
- **Looks amateur when:** equal noise everywhere, constant roughness, edge wear on every edge.

### 7. Fur has clumps, direction, varied length and a broken outline
- **Why:** shells alone fail at the silhouette [S6]; a real wolf's coat goes from very short on the legs to 110–130 mm at the shoulder [S7].
- **By script:** length, direction and density maps drive shells for the body and cards for ruff, tail, elbows and belly (3.5).
- **Looks amateur when:** one length all over, card roots in a straight row, or a painted fur texture on a smooth body.

### 8. Period-correct construction
- Lapped strakes with a rivet every 15–20 cm; shields of about seven thin planks that taper at the rim; bearded axes, not the broad Dane axe; earth-fast timber halls with steep, thick, **plain-ridged** thatch. Correct construction supplies the secondary forms at no artistic cost.
- **Looks amateur when:** horned helmets, iron-rimmed shields, sawn planks with machine-parallel sides, patterned thatch ridges.

---

## 2. The shared pipeline

```
measured table -> primary form -> parts with variation -> varied bevels
  -> dense mesh (subdivide or voxel remesh) -> displacement: tool marks, grain, dents, chips
  -> low poly + UVs + triangulate -> cage -> bake normal / AO / masks
  -> compose base colour, metallic, roughness, occlusion -> LODs -> FBX -> check renders
```

### 2.1 Blender 5.2 facts that break older scripts

| Change | Do this | Source |
|---|---|---|
| Geometry-nodes modifier inputs moved to RNA | `mod.properties.inputs.Socket_2.value = 5.0`; for an attribute `.type = 'ATTRIBUTE'` and `.attribute_name = 'mask'`. The old `mod["Socket_2"]` form no longer works | [S8] |
| EEVEE's id | `'BLENDER_EEVEE'` | [S9] |
| `material.use_nodes` | Deprecated; always on. Harmless in old scripts, unnecessary in new ones | [S9] |
| Legacy `action.fcurves` | Gone; use the slot's channelbag through `bpy_extras.anim_utils` | [S9] |
| GPU in background | `gpu.init()` starts it with `--background` | [S8] |
| Mesh Bevel **node** | `GeometryNodeMeshBevel`: per-edge offset *fields*, and outputs that select the new edge faces, so worn edges can be tagged as they are made | [S10][S11] |
| "Cloth Dynamics" and "Hair Dynamics" | New solver groups, marked experimental, may change next release, closed-mesh colliders. Use the classic Cloth modifier for shipped assets **[J]** | [S12] |
| OptiX | Driver 575 or newer | [S13] |

Bundled node groups worth appending rather than rebuilding [L], in `<Blender>/5.2/datafiles/assets/nodes/`:

- `procedural_hair_node_assets.blend`: Generate Hair Curves, Interpolate Hair Curves, Clump Hair Curves, Create Guide Index Map, Hair Curves Noise, Frizz, Curl, Braid, Trim, Smooth, Set Hair Curve Profile, Attach Hair Curves to Surface, and more.
- `geometry_nodes_essentials.blend`: Scatter on Surface, Array, Curve to Tube, Instance on Elements, Randomize Transforms, Displace Geometry, Smooth by Angle, Curve UV.

```python
import bpy, os
def node_group(blend, name):
    path = os.path.join(bpy.utils.system_resource('DATAFILES'), "assets", "nodes", blend)
    with bpy.data.libraries.load(path) as (src, dst):
        dst.node_groups = [name]
    return dst.node_groups[0]
# Print the real socket ids before setting any: they are not the labels.
def sockets(group):
    for s in group.interface.items_tree:
        if s.item_type == 'SOCKET': print(s.in_out, s.identifier, s.name, s.socket_type)
```

**Renderer set-up** (same calls as this project's `Tools/Art/relief.py`):

```python
import bpy
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.engine = 'CYCLES'; scene.cycles.device = 'GPU'
prefs = bpy.context.preferences.addons['cycles'].preferences
prefs.compute_device_type = 'OPTIX'; prefs.refresh_devices()
for d in prefs.devices: d.use = d.type == 'OPTIX'
assert any(d.use for d in prefs.devices), "no OptiX device: this would silently bake on the CPU"
```

### 2.2 Making a dense model without sculpting

Three routes; pick by the part.

| Route | Good for | Limits |
|---|---|---|
| **Subdivided grid per part** + numpy displacement | Planks, blades, shields, sails, hides, thatch. Keeps clean UVs, so grain follows the part | Cannot join parts |
| **Voxel remesh** of overlapping solids, then displacement | Animals, carved heads, axe heads, stone, anything that must fuse | Even topology, not for animation; needs thickness; poor base for multires [S14][S15] |
| **SDF grids in geometry nodes** (Mesh to SDF Grid, SDF Grid Boolean, SDF Grid Fillet, Grid to Mesh) [L] | Soft unions and rounded inner corners: muscle to bone, weld lines, worn stone | Check the inside/outside sign and threshold on a test cube; Grid to Mesh's default threshold is 0.1, not 0 [L] |

**Voxel sizes [J]:** axe head 0.4 mm; sword hilt 0.3 mm; shield boss 0.5 mm; wolf head 0.8 mm, body 2 mm; horse body 3 mm; carved prow 1 mm; roof beam 3 mm. As a rule, a voxel is no larger than one texel of the final map (section 10). Estimate first: vertices ≈ surface area ÷ voxel². An axe head at 0.4 mm is about 0.2 million; a 2.5 m² horse at 1 mm would be 2.5 million.

Both of Blender's remeshers ignore modifiers and shape keys and refuse a mesh with Multires [S15]: apply first.

```python
ob.data.remesh_voxel_size = 0.0004        # metres
ob.data.remesh_voxel_adaptivity = 0.0     # above 0 makes triangles and turns Fix Poles off
bpy.ops.object.voxel_remesh()             # active object, object mode
```

**Tested numpy helpers.** Vectorised, so a million vertices take seconds, not minutes:

```python
import numpy as np

def vnoise(p, seed=0):
    """Smooth value noise, about -1..1. p: (n,3) in cells."""
    i = np.floor(p).astype(np.int64); f = p - i; f = f*f*f*(f*(f*6-15)+10)
    def h(dx, dy, dz):
        n = ((i[:,0]+dx)*374761393 + (i[:,1]+dy)*668265263 + (i[:,2]+dz)*1440662683 + seed*974711) & 0xFFFFFFFF
        n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
        return ((n ^ (n >> 16)) & 0xFFFF) / 32767.5 - 1
    m = lambda a, b, t: a + (b-a)*t
    x, y, z = f.T
    return m(m(m(h(0,0,0),h(1,0,0),x), m(h(0,1,0),h(1,1,0),x), y),
             m(m(h(0,0,1),h(1,0,1),x), m(h(0,1,1),h(1,1,1),x), y), z)

def fbm(p, octaves=5, gain=.5, seed=0):
    return sum(vnoise(p*2.03**o + 17.3*o, seed+o)*gain**o for o in range(octaves)) / sum(gain**o for o in range(octaves))

def convexity(co, no, edges, blur=2):
    """>0 on worn edges, <0 in creases, 0 on flats."""
    a, b = edges.T; d = co[b]-co[a]; d /= np.maximum(np.linalg.norm(d, axis=1), 1e-9)[:,None]
    s = np.zeros_like(co); np.add.at(s, a, d); np.add.at(s, b, -d)
    n = np.maximum(np.bincount(edges.ravel(), minlength=len(co)), 1)
    c = -np.einsum('ij,ij->i', no, s/n[:,None])
    for _ in range(blur):
        t = np.zeros(len(co)); np.add.at(t, a, c[b]); np.add.at(t, b, c[a]); c = .5*c + .5*t/n
    return c

def wood(p, seed=0, pith=(.0,-.12,.03), ring=.0022):
    """Solid oak: p in metres, X along the grain. Returns 0..1 (dark latewood = 1)."""
    slow = np.column_stack([p[:,0]*1.2, p[:,1]*3, p[:,2]*3])
    y = p[:,1]-pith[1] + .012*vnoise(slow, seed); z = p[:,2]-pith[2] + .012*vnoise(slow+9, seed+1)
    r = np.hypot(y, z)/ring + .6*vnoise(np.column_stack([p[:,0]*6, p[:,1]*40, p[:,2]*40]), seed+2)
    s = r - np.floor(r)
    return np.where(s < .75, s/.75*.55, 1-(s-.75)/.25*.9)
```

`convexity` is the idea behind Blender's own Dirty Vertex Colors script (angle between a vertex normal and the average direction to its neighbours) [L], rewritten to need no operator or context. The shader equivalent is the Geometry node's Pointiness, which also needs a dense mesh [S16].

**Reading and writing vertices fast:**

```python
def get(me):
    n = len(me.vertices)
    co = np.empty(n*3, 'f'); me.vertices.foreach_get('co', co)
    no = np.empty(n*3, 'f'); me.vertices.foreach_get('normal', no)
    e = np.empty(len(me.edges)*2, 'i'); me.edges.foreach_get('vertices', e)
    return co.reshape(-1,3).astype('f8'), no.reshape(-1,3).astype('f8'), e.reshape(-1,2)
def put(me, co):
    me.vertices.foreach_set('co', co.astype('f').ravel()); me.update()
def store(me, name, v):                    # a mask that shaders and nodes can read
    a = me.attributes.get(name) or me.attributes.new(name, 'FLOAT', 'POINT')
    a.data.foreach_set('value', v.astype('f'))
```

**Layer displacement by scale.** Do the big, low-frequency layer first, recompute normals, then the next. Amplitudes [J]:

| Layer | Wavelength | Amplitude: iron head | Amplitude: plank | Amplitude: animal |
|---|---|---|---|---|
| Form (out of true) | 1/2 of the part | 0.5–1 mm | 3–10 mm | asymmetry 2–4 mm |
| Working marks | 8–40 mm | 0.15–0.4 mm | 0.5–1.5 mm | muscle, 2–8 mm |
| Damage | 2–15 mm, sparse | 0.3–1.5 mm | 1–6 mm | scars, folds |
| Surface | 0.3–2 mm | 0.03–0.08 mm | 0.1–0.4 mm | skin or fur clumps, 0.5–3 mm |

Sums of sine waves always look smooth and regular. Use gradient or cell noise, distort the coordinates with a second noise, and combine with `max`/threshold so that marks are *sparse and distinct*, not a rippling average [J].

**Mesh filters** exist as sculpt operators (Smooth, Surface Smooth, Sharpen, Enhance Details, Inflate, Relax) [S17]. They expect a sculpt-mode context; plain numpy smoothing is more dependable in background mode [J]. Enhance Details in numpy is `co += k*(co - smoothed)`, with k about 0.5–1.

### 2.3 Variation ranges for handmade parts [J]

| Property | Range (1 sigma, clamp at 2) |
|---|---|
| Plank width | ±12%, and it tapers 5–15% along its length |
| Plank thickness | ±15% |
| Bow along the length | 0.3–1% of the length |
| Twist | 0.5–2° |
| Gap between boards | 1–6 mm, never constant along one gap |
| End position | ±10–40 mm (buildings), ±2–5 mm (furniture) |
| Rivet or stitch spacing | ±8–12% |
| Rivet tilt / head size | ±6° / ±10% |
| Base colour value between planks | ±8–15%; hue ±2° |
| Roughness between planks | ±0.05–0.1 |
| Broken, replaced or odd part | 1 in 12–20 |

Seed from a stable hash such as `zlib.crc32(name.encode())`, never from `hash()`: Python randomises string hashes per process.

### 2.4 Bevels and weighted normals

**Rules**

- Two or three clearly different widths per object [S4]. Starting points [J]: axe or sword body edges 0.6–1.2 mm; the cutting edge 0.1–0.2 mm; plank arrises 2–5 mm; structural timber 8–20 mm; stone 10–40 mm.
- For the **game mesh** without a bake: bevel plus face-weighted normals keeps the large flats flat and puts the whole gradient in the bevel; avoid long thin triangles [S18].
- For the **bake source**: bevel wider than life [S5].

The Bevel modifier's Weight limit reads the edge attribute `bevel_weight_edge` and multiplies the width by it; Face Strength set there feeds the Weighted Normal modifier's Face Influence [S19][S20].

```python
import math
def varied_bevel(ob, width, angle=30, segments=2, seed=0, lo=.35):
    me = ob.data
    co, _, e = get(me)
    w = lo + (1-lo)*np.clip(.5 + .9*fbm(co[e].mean(1)*18, 3, seed=seed), 0, 1)
    # only edges sharper than `angle`
    import bmesh
    bm = bmesh.new(); bm.from_mesh(me)
    sharp = np.array([len(x.link_faces) == 2 and x.calc_face_angle(0) > math.radians(angle) for x in bm.edges])
    bm.free()
    a = me.attributes.get('bevel_weight_edge') or me.attributes.new('bevel_weight_edge', 'FLOAT', 'EDGE')
    a.data.foreach_set('value', np.where(sharp, w, 0).astype('f'))
    b = ob.modifiers.new('Bevel', 'BEVEL')
    b.limit_method = 'WEIGHT'; b.width = width; b.segments = segments
    b.use_clamp_overlap = True; b.face_strength_mode = 'FSTR_AFFECTED'
    n = ob.modifiers.new('Normals', 'WEIGHTED_NORMAL')
    n.mode = 'FACE_AREA_WITH_ANGLE'; n.weight = 50; n.keep_sharp = True; n.use_face_influence = True
```

- Long edges need cuts every 2–5 cm first, or the weight has nowhere to vary: the width can change only at vertices.
- The Mesh Bevel node does the same with separate start/end and left/right offset fields, and its Edge Face output is a ready "worn edge" selection [S10][S11].
- `bmesh.ops.bevel(bm, geom=..., offset=..., offset_type='OFFSET', segments=2, profile=.5, affect='EDGES', clamp_overlap=True)` for one-off parts [L].
- The **Bevel shader node** rounds edges only in the shading, only in Cycles, at about 20% extra cost, and its page recommends it for baking and stills [S21]. It gives a quick rounded-edge normal bake for tiny hardware without modelling a bevel. It does not work with OSL under OptiX [S21].

### 2.5 Dents, chips and splits

Work on the dense mesh, using `convexity` so damage lands where blows land.

```python
def wear(ob, chip=.0012, dent=.0004, scale=90, seed=0):
    me = ob.data; co, no, e = get(me)
    cv = np.clip(convexity(co, no, e, blur=3)/.12, 0, 1)          # exposed edges
    big = np.clip(fbm(co*scale, 3, seed=seed) - .12, 0, 1)*2.5     # where chips happen: sparse
    small = np.clip(fbm(co*scale*4, 2, seed=seed+7), 0, 1)
    depth = chip*cv*np.clip(big, 0, 1)*(.6+.4*small)
    for c in co[np.random.default_rng(seed).integers(0, len(co), 14)]:   # round knocks
        r = np.linalg.norm(co-c, axis=1); R = .004 + .006*np.random.default_rng(int(abs(c[0])*1e6)).random()
        depth += dent*np.clip(1-(r/R)**2, 0, 1)**2
    put(me, co - no*depth[:,None]); store(me, 'worn', np.clip(depth/chip, 0, 1))
```

- Tune the `.12` divisor to the mesh: convexity depends on vertex spacing. Print its 99th percentile and divide by that.
- **Big notches** (a sword edge that met another): subtract small displaced wedges with the Boolean modifier *before* remeshing. Put 3–7 in the middle third of the blade, 0.5–2 mm deep, and none elsewhere [J].
- **Wood splits:** long, narrow, and *along the grain*: 0.5–3 mm wide, 50–400 mm long, starting at an end or a nail. Never a round chip across the grain [J].
- **Chipped wood edges** tear along the grain: stretch the noise 6–10× along the plank [J].
- Store the damage mask as an attribute and reuse it for colour and roughness, so that shape and material agree.

### 2.6 Low poly and UVs

- Quad retopology by script: `bpy.ops.object.quadriflow_remesh(mode='FACES', target_faces=N, use_preserve_sharp=True)` [L]. Blender's manual says neither remesher suits final animation topology [S15]. For animals, build the low poly from rings along the skeleton (3.4) and shrinkwrap it to the dense mesh.
- Static props: the low poly is usually the *parametric part before* bevel and displacement. Decimate is right only for far LODs.
- **Split UVs at every hard edge** and keep one smoothing group per island, or the bake shows seams [S22].
- Rectangular maps suit long parts; a square texture for a long weapon is a listed mistake [S4]. One FPS weapon used 4096×2048 [S4].
- Overlap mirrored halves, but move the overlapped copy exactly one whole UV unit away during the bake [S22]. Do *not* mirror anything with text, runes, a unique scar or a visible centre line.
- Keep trim islands straight, and all islands within ±25% of the target density [S23].

### 2.7 High to low bake

**Checklist**

1. Transforms applied on both meshes [S22].
2. Low poly **triangulated before baking**, and exported with that same triangulation [S22].
3. Each material on the low poly has an Image Texture node, selected *and* active [S24].
4. A **cage**. Without one, rays follow the mesh normals and split at hard edges; with one they use smoothed directions. The cage must have the same faces in the same order [S24].
5. Parts exploded (moved apart by the same offset in both meshes), or baked part by part, so rays don't hit a neighbour [S22].
6. Bake at 2× and scale down, then renormalise [S22].
7. Edge padding: 2 px at 256, 4 at 512, 8 at 1024, 16 at 2048 [S25]; 32 at 4096 by the same doubling [J].
8. Straight cylinders showing waves need more sides on the low poly [S22].

```python
def make_cage(low, d):
    c = low.copy(); c.data = low.data.copy(); c.name = low.name + '_cage'
    bpy.context.collection.objects.link(c)
    me = c.data; co, no, _ = get(me)                       # vertex normals: smooth, not split
    put(me, co + no*d); c.hide_render = True
    return c

def bake(low, highs, kind, size, d, path, samples=16, colour=False):
    img = bpy.data.images.new(low.name + '_' + kind, size[0]*2, size[1]*2, float_buffer=(kind == 'NORMAL'))
    img.colorspace_settings.name = 'sRGB' if colour else 'Non-Color'
    for m in low.data.materials:
        nt = m.node_tree; n = nt.nodes.get('BAKE') or nt.nodes.new('ShaderNodeTexImage')
        n.name = 'BAKE'; n.image = img; nt.nodes.active = n
        for o in nt.nodes: o.select = o is n
    bpy.ops.object.select_all(action='DESELECT')
    for h in highs: h.select_set(True)
    low.select_set(True); bpy.context.view_layer.objects.active = low
    cage = make_cage(low, d)
    bpy.context.scene.cycles.samples = samples
    bpy.ops.object.bake(type=kind, use_selected_to_active=True, use_cage=True, cage_object=cage.name,
                        margin=max(size)*2//128, margin_type='EXTEND', normal_space='TANGENT', use_clear=True)
    img.scale(*size); img.filepath_raw = path; img.file_format = 'PNG'; img.save()
    bpy.data.objects.remove(cage)
```

- Set the extrusion `d` to slightly more than the largest distance between the two surfaces: 1–3 mm for weapons, 5–15 mm for animals and carving [J]. Too small leaves holes, too big catches neighbours.
- `cage_extrusion` can replace the cage object for simple parts; `max_ray_distance` applies only without a cage [S24].
- Join many high-poly parts into one object for the bake to avoid running out of memory [S24].
- Blender and Unity both use **+Y (OpenGL)** normals; Unreal and 3ds Max use −Y [S26]. No green flip.
- Scaling a normal map averages vectors: renormalise each pixel in numpy after the scale.
- Sample counts [J]: normal 4–16; AO 64–256; masks 16.

**Masks to bake alongside** (Emission bake of a small shader, or the `store` attributes above read by an Attribute node):

| Mask | How | Drives |
|---|---|---|
| Convexity | Pointiness [S16] or `convexity` | Bare metal, pale wood, worn paint, lower roughness |
| Cavity | Its negative, or AO | Dirt, tar, rust, old wax |
| Edge distance | Dot product of the Bevel node's normal with the true normal [J]. The AO node's *Inside* option also detects convex shapes [S27] | Paint loss |
| Part id | Geometry node's Random Per Island [S16] | Per-plank value, hue, roughness |
| Height above ground | Object-space Z | Splash, moss, mud, bleached tops |
| Handling | Distance to the grip points | Dark, polished wood; smooth leather |
| Damage | `worn` attribute | Fresh material inside chips |

The AO node is slow; its page suggests Pointiness or a baked AO map where speed matters [S27].

### 2.8 Composing the maps for URP

Confirmed in this project's installed URP package [L]: metallic is read from the metallic map's **R**, smoothness from its **A**, and occlusion from the occlusion map's **G**. So one RGBA texture can go in both slots:

- R = metallic (0 or 1; in between only on dirty transitions), G = AO, B = free (a mask), A = 1 − roughness. Import it as **linear** (sRGB off).
- The Lit shader also takes a tiling detail albedo and normal, limited by a mask's alpha [S28]. Use it for close-up grain and hide instead of a larger unique map.
- Alpha Clipping cuts hard at a threshold, 0.5 by default [S28]: fur cards need alpha that survives mip levels (3.5).

Roughness starting points [J]: polished edge 0.25–0.35; forged iron 0.5–0.65; rust 0.85–0.95; oiled haft 0.45–0.55; dry weathered oak 0.8–0.9; tarred plank 0.4–0.6; rawhide 0.55–0.7; wool 0.9–1.0; dog nose 0.2–0.3; wet eye 0.05.

Albedo starting points (sRGB) [J]: fresh oak 176,140,98; weathered oak 128,120,108; tarred oak 58,44,34; iron as metal 135,131,126; rust 104,58,34; undyed wool 190,176,150; thatch new 190,160,100; thatch old 112,100,82.

### 2.9 Export

```python
bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'MESH', 'ARMATURE'},
    use_mesh_modifiers=True, mesh_smooth_type='OFF',      # "Normals Only": Blender's advice when the importer reads custom normals
    use_triangles=False, use_tspace=False,                # already triangulated; Unity makes the tangents
    colors_type='LINEAR', add_leaf_bones=False,
    apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=False)
```

- Options checked in the 5.2 exporter; leaf bones default to **on** [L].
- In Unity: normals *Import*, tangents *Calculate Mikktspace*, which is the default [S29] and matches Blender's bake. The match holds only if UVs, normals and triangulation are unchanged.
- `colors_type='LINEAR'` for masks in vertex colours; sRGB would bend them [J].
- Test the axis on one asymmetric object before exporting a set.

---

## 3. Animals

### 3.1 Order of work

Canine and big-cat sculpting studies agree on the order: collect labelled references, skull first (it sets the measure for the rest), skeleton, muscles from the inside out as separate pieces, then skin over them; keep proportions adjustable until late [S30][S31][S32]. One artist's useful correction is that muscles act as "sheets of tension" rather than balloons [S30].

**Script version [J]:**

1. Skeleton as a dictionary of landmark points and radii, in centimetres.
2. Bones as tapered capsules; skull from 8–12 ellipsoids and boxes.
3. Muscles as *flattened* spindles between named origins and insertions, each a separate object with a width, a thickness and a bulge position.
4. Voxel remesh the union (or SDF union with a small fillet).
5. Smooth heavily where there is fat and fur, lightly where bone is close to the skin: elbow, wrist, hock, shin, brow, cheekbone, spine of the scapula, hip points.
6. Low poly from rings along the limbs, shrinkwrapped; bake.

Keep every muscle a separate object until step 4: merging early makes corrections hard [S31].

### 3.2 Wolf

Measured data:

| Measure | Value | Source |
|---|---|---|
| Head and body length | 105–160 cm | [S7] |
| Shoulder height | 80–85 cm (typical); 60–90 cm (range) | [S7][S33] |
| Tail | 29–50 cm [S7]; 35–52 cm [S33] | |
| Skull | 23–28 cm long, 13–15 cm wide | [S7] |
| Ear | 9–11 cm | [S7] |
| Hind foot (hock to toe) | 22–25 cm | [S7] |
| Front paw print | about 9.0 long × 6.7 cm wide; hind smaller | [Q1] |
| Canine teeth | about 4 cm apart | [S33] |
| Hair, mid-back | 60–70 mm | [S7] |
| Guard hair, shoulder | usually under 90 mm; up to 110–130 mm | [S7] |

Shape:

- Sloping back, low-hanging ribcage, heavily muscled neck, wide forehead, long blunt muzzle, small wide-set eyes, cheek tufts, a crest on the upper neck, short dense hair on the legs [S7].
- **Nearly flat profile** from forehead to nose; a dog has a clear dished stop and more forward-facing eyes [Q2].
- Narrow, keeled chest; front feet turned slightly out [Q1].
- Digitigrade; blunt nails that don't retract; dewclaw on the forepaw [S34].
- Eyes amber to yellow, never blue [S34].

**Build table for an 82 cm wolf** (derived from the ranges above; rows marked * are [J]):

| Landmark | Height or size |
|---|---|
| Withers | 82 cm |
| Croup* | 78 cm (the slope of the back) |
| Elbow | about 42–44 cm: withers–elbow ≈ elbow–ground [Q3], and wolves are leggy |
| Lowest chest* | 40–42 cm, level with the elbow or just above |
| Hock point | 22–24 cm (the hind-foot length stands nearly upright) |
| Wrist* | 13–15 cm |
| Head length | 26 cm bone, 28 cm with nose and skin* |
| Muzzle | about half the head length*; tutorials give 1/3 to 1/2 [Q3] |
| Muzzle height at mid length* | 8 cm; width 6.5 cm, tapering very little |
| Neck* | 24 cm long; carried 20–35° above horizontal when walking, not upright |
| Shoulder blade | about 35° from vertical measured (45° is the taught figure) [Q3] |
| Stifle–hock angle | 95–140° across breeds [Q3]; 130–135° standing* |
| Chest width* | 20 cm bare, 30 cm with winter coat |

**Winter coat hides anatomy.** The neck appears about 1.5× its bare width [J]. Model the bare animal, then let the length map add volume. Don't inflate the body *and* add fur.

**Movement:** a trotting canine converges its feet toward one line (single tracking), and about 60% of weight is on the front legs [S35].

### 3.3 Dog against wolf

| Feature | Wolf | Working dog of the period [J] |
|---|---|---|
| Stop | Almost flat [Q2] | Clear step, 20–40° |
| Eyes | Small, oblique, yellow | Rounder, brown [S34] |
| Muzzle | Long, blunt, deep | Shorter or slimmer |
| Chest and legs | Narrow, long legs, big feet | Wider, shorter legs, smaller feet |
| Tail | Hangs straight, bushy | Often curled or raised |
| Ears | Medium, thick, erect, well furred | Semi-erect, tipped or drop |
| Puppy | | Eyes below the head's midline [S34] |

### 3.4 Horse

**Size.** Use a small animal: about 13–14 hands (132–142 cm at the withers) for 9th-century England [J]. A modern 16-hand riding horse is an anachronism that also makes riders look small.

One head length (about 55 cm at 137 cm) is close to each of these: neck, elbow to fetlock, ground to hock, hock to stifle; the body is 2.5–3 heads long [S36]. Withers are about 2.5 heads high and the poll about 3 [Q4]; 137 ÷ 2.5 = 54.8 cm.

| Landmark | Rule | At 137 cm |
|---|---|---|
| Withers | 2.5 heads [Q4] | 137 cm |
| Croup | Level with the withers [S37] | 137 cm |
| Hock point | 1 head [S36] | 55 cm |
| Elbow to fetlock | 1 head [S36] | 55 cm |
| Body, chest to buttock | 2.5–3 heads [S36] | 137–165 cm |
| Girth depth | 1 head [S36], *or* equal to chest-to-ground [S37]. **The sources disagree** (55 against 68 cm); use 60–64 cm [J] | 62 cm |
| Shoulder slope | about 45° [S37] | |
| Pastern slope | about 45°, same line as the hoof wall [S37] | |
| Neck, top line to under line | 2:1 [S37] | |
| Throatlatch depth | half the head length [S37] | 27 cm |
| Eye | one third of the way from poll to nostril [S37] | |
| Hip length | about the back length [S37] | |
| Hind leg set | A vertical line touches buttock, back of hock and back of fetlock [S37] | |
| Hind hooves | Point slightly outward [S37] | |
| Hock angle, standing | 150–160° [J] | |

Weight is about 65% on the front legs [S37].

**What sells a horse [J]:** the bony head (cheekbone ridge, hollow above the eye, thin nostril rims); flat cannon bones with a separate tendon line behind; knees and hocks wider than the cannon; a mane that falls mostly to one side; a tail set below the croup with a bony dock at its root. Pony breeds: thick neck, heavy jaw, feathered fetlocks, double mane, rough winter coat.

**Low-poly rings [J]:** 12–16 sides at the body, 10 at the upper leg, 8 at the cannon; three loops at each joint (knee, hock, fetlock, elbow, stifle), four at the shoulder and hip; a full loop round each eye and the mouth.

### 3.5 Fur

#### Choose the method by distance and hair length

| Coat | Method |
|---|---|
| Horse body, dog face and legs, wolf muzzle and legs (under about 15 mm) | Normal map and anisotropic-looking roughness from baked strands. No shells |
| Wolf body, dog body (20–70 mm) | **Shells**, plus cards at the outline |
| Wolf ruff, cheeks, belly, elbows, tail; horse mane, tail, feathers | **Cards** |
| Cutscene close-up | More shells and a denser card set at LOD0 only |

#### Shells

- The original real-time paper used 16 layers for most models, 32 for a hard case, a 128×128 tiling shell texture, and separate "fin" cards on silhouette edges that fade in as an edge turns side-on. Hair can be leaned by shifting successive layers up to about 45°. Fewer layers serve as the LOD [S6].
- The standard shader: layer height `h = i/(n−1)`; move the vertex along the normal by `h × length`; discard a pixel when it is outside the strand's radius, which shrinks to zero at that strand's random height; multiply colour by `h` for cheap depth [S38].
- Its weak points are overdraw and visible gaps at grazing angles [S38][S6]. Hence 12–16 layers near, 8, 4, then none [J].
- An MIT-licensed URP example with shell, fin and fur-polygon variants exists [S39]. Its geometry-shader variants need checking on the target platforms.
- **Cost [J]:** triangles × layers. A 20,000-triangle body × 16 is 320,000. Give the shells their own mesh of 6,000–8,000 triangles, covering only the furry area, so that 16 layers stay near 110,000.

**Maps for the shells**, one RGBA at 1024: R = length ÷ maximum length; G = density; BA = comb direction in tangent space. Bake them from vertex attributes. Lengths for the wolf:

| Region | Length (mm) | R at 130 mm max |
|---|---|---|
| Nose, lips, eyelids, pads | 0 | 0 |
| Muzzle, face front | 5–10 [J] | 0.06 |
| Ear back | 10–15 [J] | 0.1 |
| Lower legs, paws | 12–20 (short and dense [S7]) | 0.12 |
| Forehead | 25 [J] | 0.19 |
| Flank | 45–55 [J] | 0.38 |
| Mid-back | 60–70 [S7] | 0.5 |
| Belly, back of thighs | 60–80 [J] | 0.55 |
| Cheek tufts | 70–90 [J] | 0.6 |
| Tail | 80–100 [J] | 0.7 |
| Neck ruff, shoulder crest | 90, up to 130 [S7] | 0.7–1.0 |

Blend regions over 4–8 cm, and vary each by ±15% with 2–4 cm noise so that clumps differ in height [J].

**Comb direction [J]:** muzzle back toward the forehead; down the neck; back along the spine; down and back on the flank; down the leg; whorls at the chest and the hip. Compute it as the surface-projected blend of guide vectors at 30–40 landmark points.

#### Clumping, by the bundled hair nodes

Groomers stack several layers: 3–4 of clumping and 2–3 of noise, with density, width and length maps, and separate descriptions for body, fill, whiskers, brows and lashes. Three hair kinds: thin, short and sparse; a medium kind that makes up most of the coat; thick and least common [S40][S41].

- Order of nodes [J]: Generate (guides) → Interpolate → Clump (large) → Clump (small) → Noise → Frizz → Trim by length map → Set Hair Curve Profile.
- Clump Hair Curves takes Factor, Shape, Tip Spread, Clump Offset, Distance Falloff and Threshold, Seed, Preserve Length, and a guide map; a greater Guide Distance makes fewer, larger clumps [S42]. Give each clump layer **a new guide map**, or both layers follow the same clumps [Q5].
- Sizes [J]: wolf large clump 25–40 mm, factor 0.5; small clump 6–10 mm, factor 0.7; tip spread 1–2 mm.

Input ids confirmed in the script that ships with Blender [L]:

```python
def groom(body, material, length, count, area):
    f = 'procedural_hair_node_assets.blend'; density = count/area
    with bpy.context.temp_override(active_object=body):
        bpy.ops.object.curves_empty_hair_add()
    hair = bpy.context.active_object; hair.data.materials.append(material)
    def add(name, **kw):
        m = hair.modifiers.new(name, 'NODES'); m.node_group = node_group(f, name)
        for k, v in kw.items(): getattr(m.properties.inputs, k).value = v
        return m
    add('Generate Hair Curves', Input_12=True, Input_20=length, Input_22=material, Input_15=density*.01)
    add('Interpolate Hair Curves', Input_12=True, Input_15=density, Input_17=1.0, Input_24=True)   # 17: viewport share
    add('Clump Hair Curves')                       # list its sockets first with sockets(group)
    add('Hair Curves Noise'); add('Set Hair Curve Profile', Input_3=.00004)
    return hair                                    # the body needs a UV map
```

The shipped script puts *Set Hair Curve Profile* second, before Interpolate. Either order should work, but follow it if the radius comes out wrong.

#### Cards

**Make the sheet.** Render strands grown on a plane, from the front, to colour, alpha and normal [S43]:

- Orthographic camera, transparent film, the *same* groom settings as the body.
- Four to six kinds, dense to sparse: dense, medium, thin, two that stray, and flyaways [S44].
- Strands wide enough to survive in pixels: at least 1.5–2 px at the intended mip [J]; avoid very dense cards [S43].
- Fill the background of the colour map with the average fur colour, not black or white, or mips give a dark or pale fringe [S43].
- Also pack root-to-tip gradient, a random id per strand and AO, as commercial horse assets do [Q6]. The gradient darkens roots; the id breaks up colour.

**Place the cards.**

- Four vertices per card is enough for short fur [S43]; 3–4 segments for ruff and tail [J].
- Roots slightly **below** the skin and never in a straight row; vary scale and rotation; use sparser cards at the borders [S43].
- An opaque base first (shells or a painted scalp), then 2–3 layers, each less opaque; 2–3 cards per clump; bake AO into the card vertices; build the volume slightly too large [S45].
- **Normals:** copy the body's normal to each card vertex (`mesh.normals_split_custom_set`), bent 10–20% toward the card. Otherwise each card lights separately and the fur looks like paper [J].
- Lift angle [J]: 10–15° on the back, 25–35° at the ruff and cheeks.
- Counts [J]: wolf 600–1,000 cards at LOD0; horse mane 150–250 and tail 80–120, each of 6–8 segments.

A comparison: a commercial wolf has LOD0 61,077 triangles (body 54,883, cards 6,194 in 54 strips), LOD1 33,251, LOD2 16,446 with 22 strips, LOD3 8,121 with no cards; 4096 textures and 204 deforming bones [S46].

**Alpha:** clip at 0.35–0.45, use alpha-to-coverage with MSAA where possible, and scale each mip's alpha so that its coverage stays constant (Unity: *Mip Maps Preserve Coverage*) [J].

**Horse:** treat mane, tail and body as separate grooms, and get direction, flow and volume right before detail [S47].

### 3.6 Eyes, nose, mouth, feet

All [J] unless tagged:

- **Eye:** a separate sphere with a bulging cornea; iris set 0.5–1 mm deep; eyelids of real thickness (1–2 mm); a wet strip along the lower lid. Wolf eyeball about 22–24 mm, horse 40–45 mm. Never two flat discs.
- Horse pupils are horizontal ovals; wolf and dog pupils are round.
- Dark skin rims round canine eyes, inside a paler fur "spectacle".
- **Nose:** slit nostrils that curl outward, 1–2 mm cell-noise pebbling, a centre groove, low roughness.
- **Mouth:** black lip line with a slight sag at the corner; upper canine behind the lower; pink-to-black mottled gums.
- **Paw:** two middle toes lead, two outer toes sit behind; toes arched, with fur between; separate pads. Wolf pads: a triangular main pad and four ovals.
- **Hoof:** a cone cut at about 45–50°, wider at the ground, with fine growth rings, a soft coronet and hair overlapping its top edge.

---

## 4. Materials of the period

### 4.1 Wood

**How it was made.** Planks were **split, not sawn**: logs were cleft along their rays into wedges, then shaped with an axe and smoothed with a broad axe; some axe marks and a few plane traces survive [S48]. Halves become quarters, then eighths; pith and sapwood are removed, and the grain follows the piece [S49].

**What that means for the look [J]:**

- Grain lines run the length of the plank, nearly parallel, and *bend round knots*. No saw marks.
- Radially split oak shows straight lines on its face, with pale ray flecks 5–30 mm long. Cathedral arches belong to flat-sawn boards; use them sparingly, for pine and later furniture.
- The section is slightly wedge-shaped.
- Oak rings are 1–3 mm apart, pine 2–5 mm.

**Recipe: one solid texture per plank.** Evaluate `wood()` at each vertex (or in a shader on object coordinates) in the plank's *own* space, X along the grain, with a random pith position per plank. End grain then shows arcs that agree with the face, automatically.

```python
def plank_detail(ob, seed, relief=.00025, weather=1.0):
    me = ob.data; co, no, e = get(me)            # ob: a grid at 1-2 mm, X along the plank, metres
    rng = np.random.default_rng(seed)
    off = np.array([rng.uniform(0, 50), 0, 0])
    pith = (0, rng.uniform(-.20, -.08), rng.uniform(-.05, .05))      # beyond the edge: radially split
    g = wood(co + off, seed, pith)
    fibre = vnoise((co+off)*[25, 900, 900], seed+3)
    split = np.clip(vnoise((co+off)*[3, 90, 20], seed+4) - .72, 0, 1)*6
    d = relief*weather*(1-g) + relief*.4*fibre*weather + .002*np.clip(split, 0, 1)*weather
    put(me, co - no*d[:,None]); store(me, 'grain', g); store(me, 'split', np.clip(split, 0, 1))
```

(Weathering erodes the soft pale earlywood, so the dark latewood stands *proud*; that is why depth follows `1-g`.)

**Tool marks** [J for sizes]:

| Tool | Mark |
|---|---|
| Broad axe on planks | Flat, broad, shallow facets [Q7]: 60–120 mm wide, 0.3–0.8 mm deep, overlapping, at 60–80° to the grain |
| Narrow axe on frames | Slightly concave scoops [Q7]: 30–50 mm |
| Adze | Shallow ripples across the grain every 25–50 mm |
| Drawknife or plane | Long flats with the grain, 20–40 mm wide |
| Auger | Clean round holes with a 25 mm treenail, end grain showing |

Facets by script: scatter centres with Poisson spacing, assign each vertex to its nearest centre (`mathutils.kdtree`), and set its depth from *that facet's own tilted plane*. This gives crisp ridges, which smooth noise cannot.

**Colour layers [J]:** base by plank id → darker latewood by `grain` → grey weathering on upward and outward faces → dark in splits and under laps → tar in hollows → pale fresh wood in chips → dark polish where hands go.

**Keep the sculpted wood calmer than instinct says.** An environment artist's point is that carved forms must stay readable once the grain texture is laid over them [Q8].

### 4.2 Iron and steel

**Structure first, colour second:** a rust study's main lesson was to understand height, breakup and roughness before the colour range, and to blend several greyscale noises, since flat orange looks false [S50].

**Forged surface [J for numbers]:**

- Hammer facets: Voronoi cells of 8–20 mm, each a slightly tilted, slightly domed plane, 0.1–0.3 mm deep, with rounded borders. A production breakdown also builds hammered metal from cell noise [S51].
- Fire scale: flat patches 0.05 mm high with ragged edges, roughness 0.6, darker.
- Pits: sparse, 0.3–1.5 mm wide, clustered near sockets and in hollows.
- A visible weld line where a steel bit was forged to an iron body, as on the Langeid axe [S52]: a wavering 0.2 mm step 15–30 mm behind the edge, with the bit slightly brighter.
- Ground bevel at the edge: fine scratches *across* the edge, roughness 0.3. Use two different metal finishes for edge and body [S5].

**Rust** belongs in hollows, at the socket, round rivets and under straps, with a brown-black core and orange only at its margins. Kept weapons are oiled: show dark iron with a bright edge, not orange all over [J].

```python
def hammer(ob, cell=.012, depth=.0002, seed=0):
    from mathutils import kdtree
    me = ob.data; co, no, _ = get(me); rng = np.random.default_rng(seed)
    area = sum(p.area for p in me.polygons)
    c = co[rng.choice(len(co), max(8, min(len(co), int(area/cell**2))), replace=False)]
    t = kdtree.KDTree(len(c))
    for i, p in enumerate(c): t.insert(p, i)
    t.balance()
    near = [t.find_n(p, 2) for p in co]                       # slow above ~1M vertices: do it on a coarser copy
    i = np.array([n[0][1] for n in near]); a = np.array([n[0][2] for n in near]); b = np.array([n[1][2] for n in near])
    tilt = rng.normal(0, .02, (len(c), 3)); lift = rng.uniform(-.5, .5, len(c))
    ridge = np.clip(1-(b-a)/(cell*.25), 0, 1)**2              # high between blows
    d = np.einsum('ij,ij->i', co-c[i], tilt[i]) + depth*(lift[i] + .8*ridge)
    put(me, co + no*np.clip(d, -2*depth, 2*depth)[:,None])
```

**Pattern-welded steel** [S53 for facts]:

- Rods of about seven layers, twisted in alternate directions and welded side by side, give a herringbone down the middle of the blade. The cutting edges are plain steel, so the pattern belongs **only in the core**, within the fuller.
- Its share falls in the 9th–10th centuries. Use it for heirloom and royal swords, not every blade.
- Subtle: base-colour contrast 5–8%, roughness ±0.05, relief under 0.03 mm [J].

```python
def pattern_weld(u, v, half=.011, rods=2, pitch=.010, layers=7, seed=0):
    """u along the blade, v across it, in metres. Returns 0..1, and a mask for the core."""
    x = (v/half*.5 + .5)*rods; k = np.floor(x); t = (x-k)*2-1               # which rod, -1..1 across it
    way = np.where(k.astype(int) % 2 == 0, 1, -1)                            # neighbours twist the other way
    p = np.column_stack([u*60, v*200, np.full_like(u, seed)])
    ph = u/pitch + way*np.arcsin(np.clip(t, -1, 1))/np.pi + .12*vnoise(p, seed)
    return .5 + .5*np.sin(ph*2*np.pi*layers/3.5), (np.abs(v) < half).astype(float)
```

This formula is own work [J]; compare it with a photograph before using it in a close-up.

### 4.3 Rope

- Period rope: lime (linden) bast for most rigging, horsehair for sheets and bolt ropes, walrus hide for some; no hemp has been found in Viking-Age ship finds [S54][S55]. A 30 m warship needed about 1,400 m of bast and 600 m of horsehair rope [S55].
- **No source gave diameters.** Use shrouds 24–30 mm, halyard 26–32, sheets 18–22, lashings 6–10, bolt rope 14–18 [J].

**Model:** three strands on a helix, 120° apart, each strand twisted the opposite way. Strand radius about 0.46 × rope radius, centred 0.54 × out; pitch about 7 × rope radius [J].

```python
def rope_strands(path, r, pitch=None, n_per_turn=12, strands=3):
    """path: (n,3) evenly spaced points. Returns one centre line per strand; sweep each with a circle of .46*r."""
    pitch = pitch or 7*r; seg = np.linalg.norm(np.diff(path, axis=0), axis=1); s = np.r_[0, np.cumsum(seg)]
    m = max(2, int(s[-1]/pitch*n_per_turn)); q = np.linspace(0, s[-1], m)
    p = np.column_stack([np.interp(q, s, path[:,k]) for k in range(3)])
    t = np.gradient(p, axis=0); t /= np.linalg.norm(t, axis=1)[:,None]
    a = np.empty_like(t); u = np.cross(t[0], [0, 0, 1.] if abs(t[0][2]) < .9 else [1., 0, 0]); u /= np.linalg.norm(u)
    for i in range(m):                                         # carry the frame along: no sudden twist
        u = u - t[i]*np.dot(u, t[i]); u /= np.linalg.norm(u); a[i] = u
    b = np.cross(t, a)
    return [p + .54*r*(np.cos(w)[:,None]*a + np.sin(w)[:,None]*b) for k in range(strands) for w in [2*np.pi*(q/pitch + k/strands)]]
```

- In game: real strands only for hero rope within 1–2 m. Elsewhere an 8-sided tube with a tiling normal map *baked from this model*, U along the rope, tile = one pitch.
- Ends are whipped or knotted, never cut flat. Loops sag as catenaries, never as straight lines. Bast is pale tan and slightly shiny; add 10–20 loose fibres per metre as thin cards.

### 4.4 Leather, hide and stitching [J except where tagged]

- Stitch pitch: 3–4 mm on scabbards, 5–8 mm on shoes and pouches, 10–20 mm for a shield's edge strip. Thread 0.8–1.5 mm.
- Each stitch is a small capsule sunk by 40% of its thickness, at 5–15° to the seam. **The dent sells it:** pull the hide down 0.3–0.6 mm in a 2–3 mm radius around both ends, with a pucker crossing the seam.
- Use geometry only in hero pieces: a stitch at 40 px/cm is 12–32 px long, which a normal map carries well.
- Leather edges: 2–4 mm thick, rounded, darker. A strap with no thickness is a common giveaway.
- Rawhide: cream to amber, slightly translucent, stiff, uneven, shrunk tight, with low ripples between fixings.
- Distribute stitches with a curve, *Resample Curve* by length and *Instance on Points*, aligned to the tangent; jitter as in 2.3.

---

## 5. Weapons and shields

### 5.1 Round shields

| Feature | Value | Source |
|---|---|---|
| Diameter | 80–95 cm | [S56] |
| Planks | Usually 6–8; seven at Trelleborg | [S56] |
| Thickness | Gokstad 8–9 mm at the centre, falling to 3–4 mm at the rim, mostly in the last 2–3 cm | [S56] |
| Woods | Pine, spruce, fir, poplar, alder, maple | [S56] |
| Hand hole | About 9 × 10.5 cm | [S56] |
| Iron boss | 13–16 cm across, 5.5–8 cm high, 4–8 rivets | [S56] |
| Grip | A rail 70–80 cm long, or a short 35–40 cm one | [S56] |
| Facing | Thin hide 1–1.5 mm on both faces; edge strip about 2 mm, stitched | [S56]; hide covering likely [S57] |
| Rim clamps | About 2–2.6 cm, two rivets each | [S56] |
| Colours | Red, white, black, yellow, dark blue, green. Gokstad's alternated yellow and black | [S56] |
| Weight | 2.4–4.5 kg | [S56] |

No example with a full metal rim is known [Q9]. An iron-banded rim is film design.

**Recipe [J]:**

1. Cut a disc into seven planks with varied widths (centre 14–16 cm, outer 9–12 cm) using `bmesh.ops.bisect_plane`; rotate each by 0–0.3°; leave 0–1 mm gaps.
2. Thickness = 8.5 mm to r = 0.93 R, then smoothstep to 3.5 mm.
3. Warp: 3–6 mm of dish or saddle across the whole shield; ±1 mm steps between planks.
4. Hide layer: a separate surface 1.2 mm above. Smooth it so that plank joints show as soft lines 0.2–0.4 mm deep. That telegraphing is the strongest cue of hide over boards.
5. Edge strip folded over the rim by 25–30 mm, with stitch holes every 15 mm and dents.
6. Boss: spun profile with flange 20–25 mm, wall, dome. Hammer facets; four to six unevenly spaced domed rivets, 10–14 mm.
7. Back: visible planks, tapered grip rail with clenched rivets, strap. The back is on screen most of the time in third person: give it equal texture density.
8. Damage: edge bites 10–40 mm deep that follow the grain; long cuts in the hide with pale wood showing; a few arrow holes; scraped paint near the boss and rim.
9. Paint is thin: it follows the hide, is worn off high points, and pools at the boss flange.

### 5.2 Axes

- The broad two-handed axe (type M) belongs to the **second half of the 10th century onward**: blade 2–5 mm thick, 13–24 cm long, 10–25 cm wide [S58]. The Langeid example is 25 cm at the edge, about 800 g, on a haft near 110 cm [S52]. **Too late for this setting.**
- Use small bearded and flared types (B–E). One British Museum type E is listed at 156 mm long, 108 mm wide and 45 mm deep, about 705 g [Q10].
- Hafts: 60–90 cm, mostly 70–80; two-handed 80–120. Eye 2–4.2 cm. Oak, ash or maple [S58].

**Section matters more than outline [J]:** 30–45 mm thick at the eye, sweeping quickly to 6–8 mm behind the edge, then 2–3 mm, then the ground bevel. A flat plate of constant thickness is the most common amateur axe.

**Recipe [J]:**

1. Side outline from about 24 points, as a function of distance along the head; thickness from the profile above; loft with `bmesh`, 24 × 12 quads each side.
2. Eye: a D- or shield-shaped hole with small lugs above and below it.
3. Bevels: body 0.8–1.2 mm, beard underside 1.5 mm, edge 0.15 mm.
4. Voxel remesh 0.4 mm → `hammer` (cells 10–15 mm, on the body only) → weld line → edge grind → `wear`.
5. Haft: oval section 24 × 34 mm, a gentle S-curve, a swelling at the grip end; knife facets 6–10 mm wide along its length; end grain at both ends; a wedge visible in the eye.
6. Fixing: haft stands 5–15 mm proud above the eye; dark grease line around it.

### 5.3 Swords, spears, seaxes

- Swords: blades mostly 75–81 cm long and 5–6 cm wide at the hilt, whole weight 0.9–1.5 kg [S59].
- [J]: thickness 5 mm at the guard to 2–2.5 mm near the point; fuller one third to two fifths of the width, ending 10–15 cm from the tip; a rounded, not needle, point; short guard 8–10 cm; lobed or triangular pommel; grip only 9–10 cm.
- Spear [J]: head 25–45 cm with a socket of 22–28 mm, a clear mid-rib, one or two rivets; ash shaft 2–2.5 m, 22–28 mm, tapering.
- Seax [J]: the everyday English knife. Broken-back profile, straight edge, thick spine (5–8 mm), 15–60 cm. It says "Anglo-Saxon" faster than any other prop.

### 5.4 Reference counts

A pair of game-ready flintlocks: 18,990 triangles, one 2048 set, symmetrical UVs overlapped, wear kept restrained [S60]. Axes seen in search results ranged from 2,566 to 18,322 triangles [Q11].

---

## 6. Ships, boats and carts

### 6.1 Which ship

**Gokstad (built about 890) is the right model**: 23.8 × 5.1 m, 16 strakes a side, 32 oars, sail about 110 m² [S61]. Oseberg (burial 834) is 21.58 × 5.10 m, 15 pairs of oars, sail about 90 m², mast 9–10 m [S62]. Skuldelev 2 (about 30 m, 60 oars [S63]) and Skuldelev 5 are 11th-century: borrow their *construction details*, not their shape.

A small boat: the Gokstad faering-type boat is 9.77 × 1.86 m with four strakes, frames from naturally crooked timber, and a 14 m² wool sail [S64].

### 6.2 Clinker construction in numbers

| Detail | Value | Source |
|---|---|---|
| Strake thickness | Gokstad: about 2.5 cm below water, 3–4 cm above | [S61] |
| | Skuldelev 5 oak: 2.0–2.5 cm mid-plank, 1.5–2.0 at the edges | [S65] |
| Strake width | 25–35 cm: 25–28 (1st–2nd), 35 (3rd), 30–32 (4th–6th), 27 (top) | [S65] |
| Overlap | About 3 cm (Gokstad) [S61]; 3–6 cm [S65] | |
| Rivets | About 6 mm shank, every 15–20 cm; 13–16 cm at the keel [S65]. Gokstad about 18 cm, 12.5 at the curves [S61] | |
| Scarf joints | 6–9 cm overlap, 2–4 rivets, often oblique | [S65] |
| Plank lengths | 1.2–14 m, so each strake is several planks | [S65] |
| Edge moulding | Two V-shaped cuts about 2.2 cm apart along the plank edge | [S65] |
| Frame spacing | About 78 cm (70–88) | [Q12] |
| Floor timbers | 5–7 cm high, 4–9 cm wide; treenails 2–2.5 cm | [S65] |
| Deck planks | About 3 cm | [S65] |
| Keel | 14–15 cm wide at the top amidships, 7–8 at the ends, 4–5 at the bottom | [S65] |
| Repairs | Patches; many worn planks | [S65] |

Outside: round rivet heads. Inside: small square or diamond roves. Upper strakes overlap the **outside** of the ones below. Caulk of tarred wool or hair in the laps [J].

### 6.3 Hull recipe [J]

1. **Curves first.** Define keel line, stem and stern curves and the sheer in side view; five to seven half-sections (station curves). Fit smooth curves through matching points along the length.
2. **Divide by strake.** At each station, split the section's length by the width table. Let widths narrow to 40–50% at the stems. The strake lines must sweep up and gather at the stems. Even parallel strips are the mistake that most spoils a model longship.
3. **Build each strake as a real plank:** 48–64 stations along; four points across the outside plus thickness; each strake starts one thickness out from the one below and overlaps it by 3–4 cm. Its lower edge casts the shadow line that makes a clinker hull.
4. **Fair the lines.** Check second differences along each strake; a lump there shows as a wobble in the highlight. Do this *before* noise.
5. **Variation:** ±2 mm thickness, ±3 mm low-frequency waviness, oblique scarfs staggered at least 1 m between neighbours, two or three patches with extra rivets.
6. **Rivets:** 24 m ÷ 0.18 = 133 per lap; × 15 laps × 2 sides = about 4,000. Never merge them as geometry on every LOD: use an 8–10-triangle dome, instanced within 8 m, and bake them into the strake trim beyond that.
7. **Interior:** frames of crooked timber on the 78 cm spacing, cross-beams, loose deck planks, keelson and mast block, oar holes with slots and lids, shield rail.
8. **Stem and stern:** planks land in a carved or rebated stem, not on a sharp edge.
9. **Life on board:** worn paint line, tar runs, rope wear at the rail, bailing scoop, sea chests, wet lower inside planks.

**Texturing:** one 2048 trim sheet with 4–5 strake strips (each with rivets, moulding and grain), frame strips, deck strips and end grain; long straight UVs along each strake, a random U offset per plank, and a tileable detail normal. At 2 m per 2048 px (10.24 px/cm), a 28 cm strake is 287 px, so use 256–288 px strips. Vertex colour carries tar, wetness and per-plank tone.

### 6.4 Rig

- Square sail in 2/1 wool twill; vertical panels sewn together; ropes stitched across the back and round the edge; horsehair bolt rope [S66][S67]. Loom lengths of about 5 m (Faroes) to 11 m (Iceland), so a panel need not be pieced [S67]. Diagonal bands were optional [S67].
- Panel width 60–90 cm [J]. The seam lines are the sail's secondary detail: raise each by 2–3 mm and vary each panel's tone by 3–6%.
- Check or stripe patterns are suggested by pictures and are partly theory [S67]. Restrained two-tone panels are defensible.

### 6.5 Carts

The Oseberg wagon: about 2 × 1 m body, beech wheel rims shrunk on dried oak spokes with no nails, the box resting loose on the chassis in cradles ending in carved heads, made before 800 [S68].

- Everyday carts [J]: two solid or spoked wheels 90–120 cm, ash and oak, wooden axle, wicker or plank sides, two shafts. No steel springs, no iron tyres shown as thick bright hoops, no turnbuckles.
- Wheel [J]: 10–14 spokes; rim from 5–7 segments with visible pegged joints; hub 20–25 cm, barrel-shaped, greasy black at the axle. Spokes taper and lean 2–4° (dish). Give the wheel a flat spot and 2–4 mm of wobble.
- Sag the bed 1–2 cm, and coat the wheels in mud by distance from the rim.

---

## 7. Halls, houses and thatch

### 7.1 Anglo-Saxon hall

- Earth-fast squared posts or paired planks in trenches, plank or wattle-and-daub panels, wall plates, low walls, few internal posts, no aisles; external raking timbers at about 80° in some; ridge posts at the gables [S69]. That study is of the 5th–7th centuries: use it as the tradition behind 9th-century halls.
- West Stow: halls 8–15 m long and about half as wide, door in the south long wall, hearth in the middle; sunken-floored huts about 4 × 3 m [S70].
- A reconstruction based on a building of about 950 stands at the Weald and Downland museum [S71].
- Roof: thatch at 50° or steeper [S72]. A 6 m wide hall at 52° has its ridge 3.84 m above the wall plate; with 2 m walls the total is about 5.8 m.
- Walls low, roof dominant: roof height about twice wall height [J]. Tall walls with a shallow roof read as a barn.

### 7.2 Danish hall

- The great hall at Lejre: 48.3 m long, about 500 m², curved ridge, gable ends probably open for smoke, shingled roof [S73].
- Three-aisled with two rows of posts; most halls no wider than about 7.5 m; oak shingles found at Trelleborg and Hviding; an outer row of raking posts [Q13].
- Use this for the great Danish seat only. Bowed long walls (the plan is a shallow lens) and a ridge that dips in the middle or rises at the ends give the silhouette [J].

### 7.3 Timber recipe [J]

- Posts 20–30 cm, hewn (facets, waney edge on one or two corners), set 40–60 cm into the ground with a splash zone, moss and rot at the base.
- Vertical wall planks 20–35 cm wide × 4–6 cm, tongue in groove, uneven tops hidden by the plate.
- Every joint visible: pegs 25 mm standing 3–10 mm proud, laps, tenons. A beam that simply stops against another is a giveaway.
- Sag the ridge by 0.5–1% of its length; lean posts by 0–1.5°; settle one corner 3–6 cm.
- Daub: 1–2 cm undulation, cracks at the posts, patches fallen to show wattle, straw flecks, a darker base.
- Interior: soot gradient upward from the hearth, polished bench edges, trodden floor lower along the walking line.

**Texturing from a published house:** a small set of *unique* planks baked once, then tiled by masks with a second UV set; detail stops at what can be seen from 1–2 m [S74]. Add leak decals and noise-driven colour and roughness changes [S3].

### 7.4 Thatch

| Fact | Value | Source |
|---|---|---|
| Pitch | 50° minimum | [S72] |
| Coat | 400 mm or more; 250–350 mm over old thatch | [S72] |
| Courses | About 400 mm | [S72] |
| Straw | 0.9–1.4 m stems, jumbled; hazel sways | [S72] |
| Look of long straw | Soft and rounded, with heads and butts mixed; eaves cut or rolled; hazel rods visible at eaves and verges | [S75] |
| Ridge | Historically **flush and plain**; raised, block-cut patterned ridges are post-war fashion | [S75] |
| Water reed | Crisper, no visible fixings, 250–300 mm | [S75] |

At West Stow, a ridge of timber or of turf-and-stuffed thatch is proposed [S70].

**Recipe [J]:**

1. **Volume:** a 35–45 cm thick shell, rounded at ridge, verges and eaves, with 3–8 cm of undulation at a 0.5–2 m wavelength. The thick, rounded *eave section* seen from below matters most.
2. **Courses:** soft steps of 1–2 cm every 40 cm, never straight, fading in and out.
3. **Dense surface for the bake:** scatter straw clumps with *Distribute Points on Faces* (Poisson; the output Rotation follows the normal, with an arbitrary spin [S76], so align the clump to the downhill direction yourself). 60–90 stems per clump, ±12° spread.
4. **Tile:** bake a 1.5 × 1.5 m thatch tile (2048) and an eave trim of cut stem ends.
5. **Cards** along eaves, verges, ridge and smoke hole: strips of 30–60 cm with ragged alpha, two layers, tilted 5–20°. The published house did the same, with grouped straight and corner strips over a modelled base [S74].
6. **Colour:** new gold only on repairs; old thatch is grey-brown, darker and mossier on the north side and near the eaves, soot-black round the smoke outlet.
7. **Add:** hazel rods and twisted spars, bird holes, a repaired patch, weights or ropes in windy places.

Flat planes with a straw texture are the clearest low-quality building sign.

---

## 8. Carving

**Style by date**

| Style | Date | Use here |
|---|---|---|
| Oseberg | about 800–875 | Older Danish heirlooms, ships, beds, wagon parts |
| Borre | about 850–975, reached Britain | Best match for a Danish army in England: ring chain, plaited double-contoured ribbon, gripping beast |
| Jelling, Mammen, Ringerike, Urnes | 10th–12th century | **Avoid** |

Dates: Oseberg [S77]; others [Q14]. Anglo-Saxon work is different (Trewhiddle style: small lively animals in panels, plant scrolls, interlace) [J].

**Oseberg features** [S77]: squat, equal-sized animals with round eyes and feet that grip the frame; limbs broken into ornament; **tight interlace with almost no background**; double contour lines; ribbons of one to three strands; mixed high and low relief; oval or diamond frames; an apparent symmetry whose details differ.

**Script [J]:**

1. Define centre lines on a grid as closed curves; compute crossings; alternate over and under by walking each curve.
2. Build a height map at 4096. For each pixel, take the distance to the nearest curve: ribbon profile = flat top with a 15–20% bevelled edge, plus a groove at 25% from each side (the double contour).
3. At an under-crossing, lower the ribbon by 40% over 1.5 ribbon widths.
4. Relief 5–15 mm on posts and prows; 2–4 mm on furniture; 1–1.5 mm on small wood and bone. *No source gave a depth.*
5. Background is 5–10% at most, 100% deep, rough with 2–3 mm gouge marks.
6. Displace a dense grid (0.5–1 mm), then round convex edges by smoothing, weighted by convexity; add knife facets.
7. Bake as a trim. Another production also drew ornament shapes to a height map, softened them, and drove oxidation from AO, using trims for the ornament [S51].
8. Darken the grooves, lighten touched high points. In 9th-century taste, paint in red, black and white is plausible [J].

For a prow close-up, keep the *silhouette* of the deepest cuts in the mesh; a normal map cannot change an outline.

---

## 9. Cloth: sails, cloaks, banners

**Classic Cloth modifier.** Shipped preset values [L]:

| Preset | Quality | Mass | Tension, compression, shear | Bending | Damping | Air |
|---|---|---|---|---|---|---|
| Cotton | 5 | 0.3 | 15 | 0.5 | 5 | 1 |
| Leather | 15 | 0.4 | 80 | 150 | 25 | 1 |

Starting points [J]: wool cloak mass 0.5, stiffness 25–40, bending 3–8, quality 10; wool sail mass 0.9–1.1, stiffness 60–100, bending 5–10; linen banner mass 0.25, stiffness 15, bending 0.3. Higher bending gives larger folds [S78].

**Workflow**

- Collision last in the collider's modifier stack; subdivision *after* Cloth; frames must run in order [S79].
- Edge length: 1.5–2 cm for a cloak, 8–12 cm for a sail [J].

```python
def simulate(ob, colliders=(), pin='pin', wind=None, frames=80):
    scene = bpy.context.scene
    m = ob.modifiers.new('Cloth', 'CLOTH'); s, c = m.settings, m.collision_settings
    s.quality = 10; s.mass = .5; s.bending_stiffness = 5
    s.tension_stiffness = s.compression_stiffness = s.shear_stiffness = 30
    s.vertex_group_mass = pin; c.use_self_collision = True; c.distance_min = c.self_distance_min = .004
    for o in colliders: o.modifiers.new('Collision', 'COLLISION')
    if wind:
        bpy.ops.object.effector_add(type='WIND', location=wind['at'], rotation=wind['rot'])
        f = bpy.context.object.field; f.strength = wind['strength']; f.noise = 1.5
    m.point_cache.frame_end = frames; scene.frame_end = frames
    for f in range(1, frames+1): scene.frame_set(f)          # never jump ahead
    dg = bpy.context.evaluated_depsgraph_get()
    return bpy.data.meshes.new_from_object(ob.evaluated_get(dg), depsgraph=dg)
```

- **Sail:** pin the yard edge and the two lower corners only. Wind until it bellies to 10–15% of its width. Keep the result as a shape key (slack, half, full) and blend in Unity; add ripple in the shader.
- **Cloak:** drape on the character's actual rest pose with an inflated collider (+4–6 mm). A semicircle or rectangle pinned at the shoulder brooch gives correct radiating folds. Take the settled drape as the *sculpt*, bake it onto a low mesh of 1,500–3,000 triangles, then use bones or runtime cloth.
- **Banner:** simulate 3–4 s; keep one good frame; animate in the vertex shader with the pole edge fixed.
- **After the simulation:** thickness 2–4 mm for wool, hems (a rolled 8–12 mm edge with stitches), weave from a tiling detail normal, wear and mud at the bottom edge.
- The new *Cloth Dynamics* group builds in only gravity and collisions; wind needs a custom effector [S12].

**Amateur signs [J]:** folds that ignore their support points, equal ripples, paper-thin edges, cloth hovering 2 cm above the shoulder.

---

## 10. Textures: trim sheet or unique bake; texel density

### 10.1 Choose

| Use | For |
|---|---|
| **Trim sheet** | Strakes, beams, planks, thatch eaves, carved borders, straps, rope. Anything long and repeated |
| **Unique bake** | Animals, axe heads, hilts, shields, prow heads, throne, story props |
| **Hybrid** | A trim sheet with a corner for unique pieces, such as rivets, end grain, hinges |
| **Tiling + mask** | Daub, ground, big stone, thatch field |

One published comparison: 12 assets with three unique maps each need 36 textures; the same set on one trim sheet needs three [S80]. Bake the high poly onto a flat plane, use strips in powers of two (512, 256, 128, 64, 32, 16 on a 1024 sheet), keep shells straight, and add loops where a strip bends [S80].

**Suggested sheets [J]:** `wood_oak_weathered`, `wood_tarred_ship`, `carved_borre`, `iron_fittings`, `leather_rope_cloth`, `thatch`. Six sheets at 2048 cover most of the world.

### 10.2 Density

- 2.56 px/cm = 256 px/m; 20.48 px/cm is ample for portfolio pieces; third-person games need less than first-person ones, with exceptions for things seen in cutscenes [S23]. 512 px/m is the usual third-person figure and 1,024 the first-person one [Q15]. A first-person hero weapon used 120–170 px/cm [S4].

| Asset | Target [J] | Works out as |
|---|---|---|
| Terrain, hall walls, roof | 5–10 px/cm | Tiling 2048 over 2–4 m |
| Ship hull | 10 px/cm + detail normal | 2048 trim over 2 m |
| Common prop | 10–12 px/cm | 1024 for a 60 cm chest |
| Shield | 10 px/cm common, 20 hero | 90 cm × 20 = 1,800 px a side: 4096 × 2048 for front and back |
| Axe head, hilt | 40 px/cm | 15.6 cm × 40 = 624 px |
| Haft, blade | 20–25 px/cm | 80 cm × 20 = 1,600 px: a 2048 × 1024 map |
| Wolf body | 14 px/cm | About 1.5 m² of skin fills 70% of a 2048 |
| Wolf head | 25–30 px/cm | Scale up its island, or give it its own 1024 |
| Horse body | 15 px/cm | About 5 m² fills 70% of a 4096 |
| Horse head | 20–25 px/cm | Own island scale |

Compute it rather than guess: `density = map_size × sqrt(uv_area × fill ÷ surface_area)`.

---

## 11. Triangle budgets and LODs

No studio's official figures were found. The first column uses assets on sale and articles as anchors; the numbers are [J] for a modern PC at 60 fps, in URP, in third person.

| Asset | LOD0 | LOD1 | LOD2 | LOD3 | Anchor |
|---|---|---|---|---|---|
| Wolf or dog, with cards | 35–60k | 18–25k | 8–12k | 3–4k, no cards | 61k / 33k / 16k / 8k [S46] |
| Horse with mane and tail | 40–60k | 20–28k | 10–12k | 4k | 51k [S81]; others 19–36k [Q6] |
| Hero sword, axe | 8–15k | 4k | 1.2k | 300 | 19k for two pistols [S60] |
| Common weapon | 2–4k | 1k | 300 | 100 | |
| Shield, hero / common | 8k / 2.5k | 3k / 1k | 800 / 300 | 150 | |
| Chest, barrel, stool | 1.5–4k | 700 | 200 | — | |
| Cart | 15–20k | 7k | 2k | 500 | |
| Longship, no rig | 90–150k | 40k | 12k | 3k | |
| Rowing boat | 15–25k | 7k | 2k | 500 | |
| Hall, outside | 40–80k | 18k | 5k | 800 | |
| Cloak | 2–3k | 1.2k | 500 | — | |

- Halve at each level, roughly 50%, 25%, 12.5% [Q16].
- Cutscene-only extras (more shells, eyelash cards) belong in a separate LOD0 or a cutscene prefab.
- **Spend triangles on outline and curvature** (paw, muzzle, axe beard, strake laps, thatch eave), not on flat faces.
- Pixel-size triangles are wasteful: change LOD when average triangle edges fall below about 4–6 px.
- LOD transitions (screen height) [J]: 0.5, 0.25, 0.1, cull at 0.02; use cross-fade for fur and thatch.
- Skinned instances multiply: a pack of eight wolves at LOD0 is 480k triangles before shells and shadow passes.

```python
def lods(ob, ratios=(.5, .25, .12)):
    out = []
    for i, r in enumerate(ratios, 1):
        c = ob.copy(); c.data = ob.data.copy(); c.name = f"{ob.name}_LOD{i}"
        bpy.context.collection.objects.link(c)
        m = c.modifiers.new('LOD', 'DECIMATE'); m.decimate_type = 'COLLAPSE'; m.ratio = r; m.use_collapse_triangulate = True
        out.append(c)
    return out
```

For animals, build LOD1–2 by removing rings, since collapse damages joints; use Decimate only for the farthest [J]. The Decimate modifier must sit *above* the Armature in the stack, or be applied with the armature off.

---

## 12. Scattering with geometry nodes

- *Distribute Points on Faces*: Random is fastest. Poisson Disk keeps a minimum distance, and its Density input multiplies Density Max. Points carry over the surface's attributes and get a stable id [S76]. Poisson is the right default for rivet dents, moss, straw, pebbles and hammer blows; Random clusters unnaturally.
- Multiply density by a **mask attribute** (cavity, height, wetness) so that things gather where they would: moss in shade, straw by the door, shavings by the bench.
- Pick instances with *Instance on Points* and Pick Instance; feed rotation about the normal 0–360°, tilt ±10–20°, scale 0.7–1.3 with a bias toward small (square the random value).
- Use a mix of sizes: about 1 large, 3 medium, 9 small.
- *Scatter on Surface* and *Randomize Transforms* ship as ready groups [L].
- For the game, export positions and use GPU instancing for loose things; realise (*Realize Instances*) only what gets baked.
- Dense scatter → bake to a tile. That is the best use of geometry nodes in this pipeline: a million straw stems become one 2048 map.

---

## 13. Mistakes checklist

Run through this before calling a model finished.

**Form**
- [ ] The black silhouette is recognisable at 128 px, from the side *and* three-quarter view.
- [ ] No part repeated with identical size, spacing or rotation.
- [ ] Nothing perfectly straight, flat, round or mirrored that a person would have made by hand.
- [ ] Big, medium and small shapes all present; quiet areas left quiet.
- [ ] Every part has thickness: hides, straps, sails, ears, thatch.
- [ ] Parts are joined by something visible: peg, rivet, lashing, weld, stitch.

**Edges and surface**
- [ ] At least two bevel widths; none perfectly sharp except cutting edges.
- [ ] Wear on exposed edges only; damage changes the shape *and* the colour *and* the roughness.
- [ ] Noise fades by 5 m and contrast still reads at 3 m [S4].
- [ ] Roughness varies more than colour does.
- [ ] Clean areas exist: not uniformly dirty.

**Wood, iron, cloth**
- [ ] Grain along the plank; rings on the end; a new grain origin on each plank.
- [ ] Splits follow the grain. No saw marks.
- [ ] Axe head thick at the eye and thin at the edge.
- [ ] Rust in hollows; edge bright; not orange all over.
- [ ] Folds start from support points.

**Animals**
- [ ] Wolf profile nearly flat; narrow chest; long legs; large feet; head carried low.
- [ ] Hock well above the ground (22–24 cm on a wolf, about 55 cm on a pony).
- [ ] Bone shows at elbow, wrist, hock, brow and cheek.
- [ ] Eyes have a cornea, lids with thickness, a wet line and dark rims.
- [ ] Fur length changes at least 10:1 from leg to ruff; clumps of two sizes; outline broken by cards.
- [ ] Card normals follow the body; card roots not in rows; no black fringe.

**Period**
- [ ] No horned helmets, iron-rimmed shields, Dane axes, patterned thatch ridges, stone castles, sawn boards, glass panes in ordinary houses.
- [ ] Strakes narrow and sweep up into the stems; laps throw a shadow.
- [ ] Horse 13–14 hands.
- [ ] Carving is Oseberg or Borre, with almost no empty background.

**Technical**
- [ ] Transforms applied; metres; no loose, zero-area or duplicate geometry; normals outward.
- [ ] UV split at each hard edge; padding right for the size; overlaps moved one unit for the bake.
- [ ] Triangulated before the bake; same triangulation exported.
- [ ] Baked with a cage; no holes, ray misses or neighbour ghosts (view the normal map alone).
- [ ] Data maps imported as linear; +Y normals; Mikktspace tangents.
- [ ] LODs checked at their own switching distance.

---

## 14. How the agent should check its own work

Rendering is the substitute for a sculptor's eye. Do all of this every time; at 960 px it is a matter of seconds per picture on OptiX [J].

1. **Silhouette sheet:** black on white; side, front, top, three-quarter. Compare measured landmarks with the table.
2. **Clay sheet:** one mid-grey material (0.5, roughness 0.6), one low raking light. Shows real form without texture's help. If it looks plain here, more texture will not save it.
3. **Normal-only and roughness-only** renders of the *game* mesh.
4. **Distance test:** final material at 1 m, 3 m, 5 m and 15 m with the game's field of view.
5. **Beside a reference scale:** a 1.75 m human block in every sheet.
6. **Lighting:** overcast, low sun, torch. Period interiors are torch-lit, which punishes flat normals.
7. **Before and after:** same camera, light and exposure for the old and new model, side by side.
8. **Numbers in the log:** triangles per LOD, bounds, texel density per island, percentage of UV used, count of non-manifold edges.
9. **In the engine:** the only final judge. Look at the shield's back, the horse from the saddle camera and the wolf's face at cutscene distance.

```python
def sheet(target, out, views=((1,0,.15), (0,-1,.15), (.8,-.8,.35)), size=960, clay=True):
    """Raking-light clay views. target: a mesh object."""
    from mathutils import Vector
    s = bpy.context.scene; s.render.resolution_x = s.render.resolution_y = size; s.cycles.samples = 48
    c = sum((target.matrix_world @ Vector(v) for v in target.bound_box), Vector())/8; r = max(target.dimensions)
    cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); s.collection.objects.link(cam); s.camera = cam
    cam.data.lens = 70; cam.data.clip_start = r*.01
    sun = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); s.collection.objects.link(sun)
    sun.data.energy = 3; sun.rotation_euler = (1.25, 0, .7)
    w = bpy.data.worlds.new('w'); s.world = w; w.node_tree.nodes['Background'].inputs[0].default_value = (.25, .27, .3, 1)
    if clay:
        m = bpy.data.materials.new('clay'); b = m.node_tree.nodes['Principled BSDF']
        b.inputs['Base Color'].default_value = (.4, .4, .4, 1); b.inputs['Roughness'].default_value = .6
        s.view_layers[0].material_override = m
    for i, d in enumerate(views):
        cam.location = c + Vector(d).normalized()*r*2.6
        cam.rotation_euler = (c - cam.location).to_track_quat('-Z', 'Y').to_euler()
        s.render.filepath = f"{out}_{i}.png"; bpy.ops.render.render(write_still=True)
```

**A sensible first job:** take *one* plain-looking prop (a bearded axe or the round shield), run the entire pipeline, and compare before and after in the engine. It exercises variation, bevels, wear, hammer, wood, bake and packing at a small size, and proves the snippets before the wolf or the ship depends on them.

---

## 15. Sources

### 15.1 Pages and files read

Some sites refuse automated readers (docs.blender.org, developer.blender.org, studio.blender.org, artstation.com, britishmuseum.org, smarthistory.org, historicengland.org.uk). For Blender, the same manual and release notes were read from Blender's own public repositories. Most pages were read through a tool that extracts and summarises them; the PDFs marked "text" were read as extracted text.

**Art practice**
- [S1] Warframe art guide: https://www.warframe.com/en/steamworkshop/basic-art-guide
- [S2] Leopard anatomy production guide (primary shapes stay dominant): https://80.lv/articles/animal-anatomy-production-guide
- [S3] Medieval building in Blender: https://80.lv/articles/working-on-a-medieval-building-with-blender-and-quixel-tools
- [S4] Realistic weapon breakdown: https://80.lv/articles/breakdown-how-to-make-a-weapon-look-realistic-and-eye-catching
- [S5] Tomahawk: https://gamesartist.co.uk/tomahawk
- [S6] Lengyel and others, "Real-Time Fur over Arbitrary Surfaces", 2001 (text): https://www.hhoppe.com/fur.pdf
- [S18] Face-weighted normals: http://wiki.polycount.com/wiki/Face_weighted_normals
- [S22] Texture baking: http://wiki.polycount.com/wiki/Texture_Baking
- [S23] Texel density: https://www.beyondextent.com/deep-dives/deepdive-texeldensity
- [S25] Edge padding: http://wiki.polycount.com/wiki/Edge_padding
- [S26] Normal map technical details: http://wiki.polycount.com/wiki/Normal_Map_Technical_Details
- [S30] Canine anatomy study: https://80.lv/articles/005cg-cgma-student-project-canine-anatomy-study
- [S31] Same leopard guide as S2, for the muscle workflow: https://80.lv/articles/animal-anatomy-production-guide
- [S32] Canine creature sculpt: https://cgmasteracademy.com/blog/how-to-sculpt-a-canine-creature-the-value-of-anatomical-accuracy.html
- [S38] Shell texturing: https://j-2k.github.io/shelltexture
- [S39] UnityFurURP (MIT): https://github.com/hecomi/UnityFurURP
- [S40] Cat fur in XGen: https://80.lv/articles/grooming-fur-for-a-realistic-cat-model-in-xgen
- [S41] Realistic cat groomed in XGen: https://80.lv/articles/realistic-3d-cat-model-groomed-in-xgen/
- [S43] Real-time fur cards: https://sketchfab.com/blogs/community/tutorial-real-time-fur-hair
- [S44] Hair for real-time characters: https://80.lv/articles/creating-hair-for-real-time-game-characters/
- [S45] Hair tips for games: https://80.lv/articles/tips-tricks-on-hair-for-games/
- [S46] Commercial wolf, LOD and card counts: https://www.fab.com/listings/583c97a4-d174-4632-b6de-a925e109f384
- [S47] Real-time horse groom: https://hs.thegnomonworkshop.com/blog/creating-a-real-time-horse-groom-for-games/
- [S50] Realistic rust: https://80.lv/articles/desirable-patina-how-to-make-realistic-rust-in-3d
- [S51] Veturheim ruins: https://80.lv/articles/veturheim-ruins-environment-production-pipeline
- [S60] Flintlock pistols: https://80.lv/articles/recreating-napoleon-s-flintlock-pistols-as-game-ready-3d-assets/
- [S74] Wooden house in Blender: https://80.lv/articles/how-to-make-cozy-wooden-3d-house-with-blender
- [S80] Trim sheets: https://www.beyondextent.com/deep-dives/trimsheets
- [S81] Commercial horse, about 51k triangles: https://www.fab.com/listings/5665864c-ce8b-4be3-977d-35359bc66e86
- Also read, used only as background: https://80.lv/articles/creating-buildings-materials-for-god-of-war-ragnar-k-s-asgard (sculpts to height maps to material graphs; modular kits), https://80.lv/articles/art-dump-a-closer-look-at-god-of-war-ragnar-k-s-materials, https://80.lv/articles/tutorial-medieval-house-with-substance-blender (an introduction to a video; no numbers), https://marketplace.unity.com/packages/3d/characters/animals/mammals/realistic-horse-herd-231231

**Blender 5.x and Unity**
- [S8] 5.2 Python API notes: https://projects.blender.org/blender/blender-developer-docs/raw/branch/main/docs/release_notes/5.2/python_api.md
- [S9] 5.0 Python API notes: https://projects.blender.org/blender/blender-developer-docs/raw/branch/main/docs/release_notes/5.0/python_api.md
- [S10] 5.2 geometry nodes notes: https://projects.blender.org/blender/blender-developer-docs/raw/branch/main/docs/release_notes/5.2/geometry_nodes.md
- [S11] Mesh Bevel node source: https://raw.githubusercontent.com/blender/blender/main/source/blender/nodes/geometry/nodes/node_geo_mesh_bevel.cc
- [S12] 5.2 physics notes: https://projects.blender.org/blender/blender-developer-docs/raw/branch/main/docs/release_notes/5.2/physics.md
- [S13] 5.2 Cycles notes: https://projects.blender.org/blender/blender-developer-docs/raw/branch/main/docs/release_notes/5.2/cycles.md
- [S14] Remesh modifier: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/modeling/modifiers/generate/remesh.rst
- [S15] Voxel and Quadriflow remeshing: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/modeling/meshes/retopology.rst
- [S16] Geometry shader node: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/render/shader_nodes/input/geometry.rst
- [S17] Mesh filter: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/sculpt_paint/sculpting/tools/mesh_filter.rst
- [S19] Bevel modifier: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/modeling/modifiers/generate/bevel.rst
- [S20] Weighted Normal modifier: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/modeling/modifiers/normals/weighted_normal.rst
- [S21] Bevel shader node: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/render/shader_nodes/input/bevel.rst
- [S24] Baking: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/render/cycles/baking.rst; operator properties: https://raw.githubusercontent.com/blender/blender/main/source/blender/editors/object/object_bake_api.cc
- [S27] Ambient Occlusion node: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/render/shader_nodes/input/ao.rst
- [S28] URP Lit shader: https://docs.unity.com/en-us/engine/6000.0/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/lit-shader
- [S29] Mikktspace tangents: https://docs.unity.com/en-us/engine/current/script-reference/unityeditor/modelimportertangents/calculatemikk
- [S42] Clump Hair Curves: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/modeling/geometry_nodes/hair/guides/clump_hair_curves.rst
- [S76] Distribute Points on Faces: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/modeling/geometry_nodes/point/distribute_points_on_faces.rst
- [S78] Cloth physical properties: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/physics/cloth/settings/physical_properties.rst
- [S79] Cloth introduction: https://projects.blender.org/blender/blender-manual/raw/branch/main/manual/physics/cloth/introduction.rst
- [L] Local files: Blender 5.2's `object_quick_effects.py`, `vertexpaint_dirt.py`, the FBX exporter, cloth presets and node-asset files; Blender 5.2 source for bmesh operators, modifiers and remeshing (https://github.com/blender/blender, tag `blender-v5.2-release`); this project's `LitInput.hlsl` and `OcclusionMap.hlsl` from the URP package.

**Animals**
- [S7] Wolf: https://en.wikipedia.org/wiki/Wolf
- [S33] Canis lupus, Animal Diversity Web: https://animaldiversity.org/site/accounts/information/Canis_lupus.html
- [S34] Drawing dogs and wolves: https://design.tutsplus.com/articles/how-to-draw-animals-dogs-and-wolves-and-their-anatomy--vector-18350
- [S35] Canine conformation, AKC: https://www.akc.org/expert-advice/sports/basics-canine-conformation-anatomy/
- [S36] Horse proportions: https://artnerds.substack.com/p/drawing-horses-general-proportions
- [S37] Evaluating horse conformation, University of Georgia: https://fieldreport.caes.uga.edu/publications/B1400/evaluating-horse-conformation/

**Museums, archaeology and craft**
- [S48] Planks, Viking Ship Museum: https://www.vikingeskibsmuseet.dk/en/professions/education/all-about-the-viking-ship/the-hull-of-the-ship/planks
- [S49] Riving timber, Hurstwic: https://hurstwic.org/history/articles/manufacturing/text/viking_woodworking_riving.htm
- [S52] Langeid broadaxe, Museum of Cultural History, Oslo: https://khm.uio.no/english/collections/objects/the-langeid-broadaxe.html
- [S53] Pattern welding, University of Kiel: https://www.tf.uni-kiel.de/matwis/amat/iss/kap_b/backbone/rb_3_3.html
- [S54] Ropes, Viking Ship Museum: https://www.vikingeskibsmuseet.dk/en/professions/boatyard/experimental-archaeological-research/maritime-crafts/maritime-technology/ropes
- [S55] Rope for the reconstructed ship: https://www.vikingeskibsmuseet.dk/en/visit-the-museum/exhibitions/previous-exhibitions/the-reconstructed-ship/exhibition-text/rope
- [S56] Viking shields: https://sagy.vikingove.cz/en/lesser-known-aspects-of-the-viking-shield/
- [S57] Shields, National Museum of Denmark: https://en.natmus.dk/historical-knowledge/denmark/prehistoric-period-until-1050-ad/the-viking-age/weapons/shields/
- [S58] Two-handed axes: https://sagy.vikingove.cz/two-handed-axes/
- [S59] Viking swords: https://www.pvv.ntnu.no/~halsteis/viksw.html
- [S61] Gokstad ship: https://en.wikipedia.org/wiki/Gokstad_ship
- [S62] Oseberg ship: https://en.wikipedia.org/wiki/Oseberg_Ship
- [S63] Skuldelev 2 reconstruction: https://www.vikingeskibsmuseet.dk/en/professions/boatyard/experimental-archaeological-research/ship-reconstruction/skuldelev-2
- [S64] The Gokstad boat: https://www.vikingeskibsmuseet.dk/en/professions/boatyard/building-projects/the-gokstad-boat
- [S65] Skuldelev 5 monograph (text): https://www.vikingeskibsmuseet.dk/frontend/Dokumenter/Skuldelev_5a.pdf
- [S66] Sail and rigging: https://vikingeskibsmuseet.dk/en/professions/boatyard/experimental-archaeological-research/maritime-crafts/maritime-technology/sail-and-rigging
- [S67] Wool sailcloth: https://www.vikingeskibsmuseet.dk/en/professions/boatyard/experimental-archaeological-research/maritime-crafts/maritime-technology/wool-sailcloth
- [S68] Oseberg wagon: https://sciencenorway.no/archaeology-history-technology/was-the-oseberg-wagon-drivable-new-methods-are-constantly-uncovering-new-details-about-norways-oldest-vehicle/2333383
- [S69] Early medieval walls and roofs, EXARC (text): https://exarc.net/sites/default/files/exarc-eurorea_5_2008-early_medieval_walls_and_roofs_a_case_study_in_interrogative_excavation.pdf
- [S70] West Stow (text): https://heritage.suffolk.gov.uk/media/pdfs/2015_west_stow_british_archaeology.pdf
- [S71] Anglo-Saxon hall house, Weald and Downland: https://www.wealddown.co.uk/buildings/anglo-saxon-hall-house/
- [S72] Long straw thatching guidance (text): https://www.eamta.co.uk/media/lx3ppkna/long-straw-guidance-copy.pdf
- [S73] Lejre hall: https://www.viking.ucla.edu/hrolf/hallout.html
- [S75] Thatching, New Forest National Park (text): https://www.newforestnpa.gov.uk/app/uploads/2018/03/HistoricBuildings_thatching_00145.pdf
- [S77] Oseberg style: https://gelmir.com/compendium_item/oseberg-style/
- Also read: a modern flax sail of about 10 m² in five panels: https://vikingeskibsmuseet.dk/en/professions/boatyard/building-projects/gislingeboat-2015/sail

### 15.2 Seen only as search summaries (pages not read)

- [Q1] Wolf paw, chest and feet, Iowa DNR: https://www.iowadnr.gov/Portals/idnr/uploads/education/visitors/gray_wolf_bio.pdf
- [Q2] Wolf and dog skull comparison: https://link.springer.com/content/pdf/10.1007/s00435-015-0294-3.pdf and https://pmc.ncbi.nlm.nih.gov/articles/pmid/25654325
- [Q3] Dog leg angles, muzzle share and withers–elbow rule: search summaries of breed-judging and drawing articles
- [Q4] Horse height in heads: a search summary of an 1843 text
- [Q5] A new guide map per clump layer: summary of https://studio.blender.org/blog/procedural-hair-nodes and related discussion
- [Q6] Triangle counts and hair maps of horses on sale: marketplace search summaries
- [Q7] Danish study of tool traces on ship timbers: search summary
- [Q8] Keeping wood sculpts calm (God of War environment artist): https://tyler_siemers.artstation.com/projects/3qRy22
- [Q9] No fully metal-rimmed shield known: search summary
- [Q10] Type E axe, British Museum: https://www.britishmuseum.org/collection/object/H_1891-1021-29
- [Q11] Axe triangle counts: marketplace and Polycount search summaries
- [Q12] Skuldelev 5 frame spacing: https://www.vikingeskibsmuseet.dk/frontend/Dokumenter/Skuldelev_5b.pdf
- [Q13] Danish hall construction (H. Schmidt): https://core.ac.uk/download/524163853.pdf
- [Q14] Viking art styles: https://www.worldhistory.org/Viking_Art/ and https://en.wikipedia.org/wiki/Viking_art
- [Q15] 512 and 1,024 px/m: https://www.strayspark.studio/blog/texture-resolution-guide-games-512-1k-2k-4k and forum threads
- [Q16] Halving LODs: https://www.tripo3d.ai/tutorials/polycount-guide

### 15.3 Gaps: not found in any source

Rope diameters; carving depth; hammer-facet and tool-mark sizes; the horse's standing hock angle; official studio triangle budgets; horse height for 9th-century England; sail panel width and cloth weight. Each is marked [J] where it is used. Two sources disagree on a horse's girth depth (3.4).
