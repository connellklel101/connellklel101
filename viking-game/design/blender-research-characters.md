# Blender research: characters

Written 22 Dec 2026 for whoever remodels the cast next, with Blender 5.2 run headless (`blender -b -P script.py`) and Unity 7 URP as the target.

**How to read the tags**

- **[S1]** and so on: from a page that was read; the list is at the end.
- **[Q]**: seen only in a search engine's extract of a page, not on the page itself. Good enough to try, not to argue from.
- **[L]**: checked in the files of the Blender 5.2 installed on this PC (its bundled Python scripts and asset `.blend`s), without running Blender.
- **[P]**: seen in this project's own files or stills.
- **[J]**: my own judgement. Every number tagged [J] is a starting value to test, not a fact.

None of the code here has been run. Test each snippet on one character first.

---

## 1. What is wrong now [P]

Looked at: `Ulfr-Portrait92.png`, `Cast92.jpg`, `Cast92/remodel.py`, `Ulfr.mat`, the RP assets and `Resources/Strands`.

| Seen | Why it reads as flat or generic |
|---|---|
| Every face is the same mesh (62,065 triangles for the whole body), pushed 1 to 5 mm by a few soft bells, nearly all of it forwards and back | One standard deviation of real men's face width is 6.9 mm and of face length 7.0 mm [S1]. The cast varies by less than ordinary people do |
| `remodel.py` gives every named face `Ulfr_normal.png` | All 29 share one set of pores and creases, so the lighting on them matches too |
| One 2048 map covers the body and the head | The head gets a small part of it, so skin is soft at 1.5 m |
| The skin is on URP Lit, with no scattering | The shadow edge goes straight from skin to grey, which reads as clay |
| Many dialogue stills are nearly black on the face side, with no light in the eyes | No model survives this. It would hide any improvement |
| Mail is a warped cell pattern, not rings | The most obvious fault on Ulfr's portrait |
| The fur mantle is a lumpy solid with fur painted on, and a hard outline | It reads as foam |
| `Hair.png` is 256 x 256. Every beard is about 3,150 faces. Fringes end in an even row of points | Beards look alike, and fringes look cut with pinking shears |
| MSAA is 1 (off) in both RP assets | Thin strands and cut-out edges shimmer, and alpha-to-coverage can't work [S2] |

**What a pixel can show.** At 1.5 m a 1080p screen shows about 0.9 mm a pixel with a 35 degree vertical field of view, and about 1.6 mm with 60 degrees (plain geometry). So single pores (0.1 to 0.3 mm [J]) can't be seen. What can be seen is form from about 2 to 20 mm, the break-up of shine, colour zones, eyes and hair outline. **Spend the effort there first.** Pores matter for how they roughen the shine, and for closer cutscene shots.

---

## 2. Ranked techniques, biggest visible change first

The order is [J]. It is based on the stills above and on what the sources stress.

1. **Light the face, then judge it.** Give dialogue a key, a fill, a rim and a catchlight in the eyes. Without it nothing below shows. Section 11.
2. **Eyes built in parts.** Sclera with its iris, a bulging cornea, a wet line, an occlusion strip, lids with real thickness and lashes. Artists name the eyes as what makes a face alive or dead [Q]. Section 6.
3. **Bigger, different head shapes.** Move width, height and depth by one to two standard deviations a character, and add the missing planes: brow, socket, cheekbone, nose wings, lip edges, jaw corner. Section 3.
4. **A head material of its own**: a 2K head map set, painted colour zones, varied roughness and a tiling pore normal. Section 5.
5. **Cheap skin scattering in URP.** Red light is softened more than green and blue at the shadow edge. Section 5.4.
6. **Hair and beards in layers**: a dense base, a middle layer, then breakup and strays, with dark roots, normals bent to the head's shape and two highlights. A different beard for each man. Section 7.
7. **Secondary forms by code, baked from a dense copy**: folds, bags, creases and asymmetry between 2 and 15 mm. Section 4.
8. **Real mail**: a tile of linked 8 mm rings, laid the right way at the right scale. Section 8.2.
9. **Fur with an outline**: clump cards on the edge over a smooth base, and shells if the budget allows. Section 8.4.
10. **Cloth folds from a simulation**, baked to the normal map, with thickness at the hems. Section 8.1.
11. **Wear that follows the form**: curvature and occlusion drive edge wear, grime and roughness. Section 8.3.

Steps 1, 2, 4 and 5 don't change the body mesh, so weights, blink keys and beards still fit. Do them first [J].

---

## 3. Head anatomy with numbers

### 3.1 Measurements for men (mm)

From the NIOSH survey of 2,543 male US workers [S1]. SD is the spread to vary the cast by. The PDF's text has shifted columns, so I matched each SD to its measure by the minimum and maximum beside it. Both copies of the table in the paper agree.

| Measure | Mean | SD |
|---|---|---|
| Head breadth | 153.0 | 6.0 |
| Head length (front to back) | 197.3 | 7.4 |
| Face width, cheekbone to cheekbone | 143.5 | 6.9 |
| Jaw width at the corners | 120.4 | 10.4 |
| Bridge of the nose to the chin | 122.7 | 7.0 |
| Bridge to the base of the nose | 52.0 | 4.1 |
| Between the pupils | 64.5 | 3.6 |
| Nose width | 36.6 | 4.1 |
| Nose projection | 21.1 | 2.7 |
| Mouth width | 51.1 | 4.2 |
| Neck circumference | 406.7 | 32.6 |

North American comparison column in a second study [S3] (a secondary citation, units taken as mm):

| Measure | Mean |
|---|---|
| Between the inner eye corners | 32.9 |
| Between the outer eye corners | 89.4 |
| Nose width | 34.7 |
| Mouth width | 53.3 |
| Base of nose to the line of the mouth | 21.8 |
| Upper lip, red part | 8.9 |
| Lower lip, red part | 10.4 |
| Base of nose to chin | 71.9 |
| Angle between nose base and upper lip | 98.9 degrees |

### 3.2 Eyes and lids (mm)

| Part | Value | Source |
|---|---|---|
| Eye opening, men, across | 32.8 ± 2.0 | [S4] |
| Eye opening, men, high | 10.6 ± 1.2 | [S4] |
| Middle of the pupil to the upper lid's edge | 4.1 ± 0.5 | [S4] |
| Lid edge to the upper crease | 8.2 ± 2.5 | [S4] |
| Brow height | 13.1 ± 2.4 | [S4] |
| Upper lid covers the top of the iris by | 1 to 2 | [Q] |
| Cornea across | 11.8 (normal 10.8 to 12.8) | [S5] |
| Eyeball length, cornea radius | about 24, about 8 | [Q] |
| Lid thickness at the edge | about 2, as a flat shelf with a crisp outer rim and a soft inner one | [J] |
| Lower lid | touches the bottom of the iris, or leaves under 0.5 | [J] |

The mean gap between the inner corners is almost the same as one eye's width (32.9 and 32.8), so the old "one eye between the eyes" rule holds.

### 3.3 Placement rules [J] (standard drawing practice)

- The eye line is halfway down the whole head, crown to chin, without the hair.
- The ear sits behind the middle of the head in side view. Its top is level with the brow and its lobe with the base of the nose. It is about 63 x 35 mm, leans back 15 to 20 degrees and stands about 20 mm off the skull.
- The corners of the mouth fall under the inner edge of the irises. The nose wings fall under the inner eye corners, or a little wider.
- In side view the front of the cornea is well behind the brow, and 15 to 18 mm ahead of the outer eye corner. The face curves back round the skull: it is not a flat mask.

A critique thread names the same faults: sockets too shallow, brow and cheekbone needing to project further than the eyeball, ears too far forward, jaw corner too far forward, neck too thin and too far back [S6]. A viking breakdown adds the area between the eye and the bridge of the nose, which the artist had often left out or crowded [S7].

**Check on our mesh [P].** `build_portraits.py` puts the mouth line at y = 1626 and the eyes near 1702, so 76 mm apart. From the table, bridge to mouth line is about 52.0 + 21.8 = 74 mm, and the bridge is a few millimetres above the pupils, so about 69 mm is average. The mouth may sit some 5 to 7 mm low on everyone. Measure it before moving it; mouth and lid keys are registered there.

### 3.4 Asymmetry

- Average distance off the middle line in men: nose tip 0.8 mm, chin 0.9 mm, mouth 0.8 mm, eyes 0.7 mm [S8].
- More than half of young adults have areas over 2 mm different from the mirrored side [Q].
- So [J]: give everyone 0.7 to 1.0 mm at the landmarks and up to 2 mm in the soft areas. Give fighters one clear thing: a nose bent 3 to 4 mm, one brow 2 mm lower, a notched ear, a scar.
- Do it with large, smooth shapes. Noise on the points looks like damage.
- Also break up the maps: a colour patch, a mole or a crease on one side only.

### 3.5 Making each man himself

Set the shape by structure, not by adding bumps. Suggested vector for each character, in standard deviations [J]:

`face width, jaw width, face length, nose length, nose width, nose projection, mouth width, eye spacing, brow depth, cheek hollow, neck girth, age`

- Use between -2 and +2, with at least three of the twelve past ±1.2.
- Keep any two named men at least 3 apart (straight-line distance over the first eleven).
- Tie it to the part. Hrolf: wide jaw, thick neck, short broken nose. Sigtrygg: long face, deep sockets, hollow cheeks, high thin nose, age 0.9.
- **Blind test:** render the bald, beardless clay heads at 200 px. If you can't name them, they are still one head.

### 3.6 Planes that must exist [J]

Each should show as a change of tone in the clay render:

- forehead: front plane, two side planes at the temples;
- brow: a shelf that steps back 8 to 12 mm to the socket, with the outer end dropping down;
- upper lid: a cylinder that wraps the ball, then the lid edge as a separate thin plane;
- nose: bridge, two sides, ball, two wings with a crease behind each 1.5 to 2.5 mm deep, and nostrils cut in at least 8 mm;
- cheek: a front plane turning at the cheekbone to a side plane;
- mouth: it sits on a barrel, not a flat. Centre groove with two ridges about 10 mm apart. The upper lip faces down (darker), the lower lip faces up (lighter), and a shadow lies under it. Corners tuck in 3 to 5 mm;
- chin: a separate pad, and a jaw line that shades away underneath.

---

## 4. Sculpting by code

### 4.1 Two routes

- **Route A, keep the mesh (do this first) [J].** Move the existing points for the large shapes, and bake the rest from a dense copy. The point order stays, so weights, blink and lip keys, and hair fitting all keep working. Rebuild the eye and lip keys on the new rest shape.
- **Route B, a new head.** Shrink-wrap a clean quad head to the shapes, for proper lid and lip loops. Blender's own Human Base Meshes have realistic male heads with multires levels, face sets and UVs [S9], under CC0 [Q]. It is a download, so ask the owner first. (Blender Studio's Project Heist head is CC-BY instead [Q].) Every key, weight and groom must be made again.

The present mesh is triangles. Catmull-Clark subdivision of triangles gives lumpy skin, so on Route A subdivide with **simple** subdivision, then smooth, then displace [J].

### 4.2 The brush set in numpy

`bpy.ops.sculpt.brush_stroke` needs a 3D view, so don't rely on it headless [J]. These do the same work on arrays:

| Brush | In code |
|---|---|
| Draw, Clay Strips | `p += n * h * w` along a stroke; for clay, limit the result to a plane |
| Dam Standard, Crease | a narrow negative stroke plus a wider, low positive one each side |
| Inflate | `p += n * h * w` with the smoothed normal |
| Grab, Elastic | `p += v * w` with a wide falloff |
| Pinch | `p += (nearest point on the stroke - p) * k * w` |
| Flatten, Trim | project onto the fitted plane, times `w` |
| Smooth | Laplacian, a few passes, times a mask |
| Scene Project (new in 5.2 [Q]) | the Shrinkwrap modifier, `wrap_method='PROJECT'` |

```python
import bpy, numpy as np

def get(me):
    p = np.empty(len(me.vertices)*3); me.vertices.foreach_get("co", p)
    n = np.empty_like(p);             me.vertices.foreach_get("normal", n)
    e = np.empty(len(me.edges)*2, int); me.edges.foreach_get("vertices", e)
    return p.reshape(-1,3), n.reshape(-1,3), e.reshape(-1,2)

def put(me, p):
    me.vertices.foreach_set("co", p.ravel()); me.update()

def stroke(p, path):
    """Distance to a polyline, its nearest point, and 0..1 along it."""
    best = np.full(len(p), 1e9); near = np.zeros_like(p); along = np.zeros(len(p))
    m = len(path)-1
    for i in range(m):
        a, b = path[i], path[i+1]; ab = b-a
        t = np.clip(((p-a)@ab)/(ab@ab), 0, 1); q = a+t[:,None]*ab
        d = np.linalg.norm(p-q, axis=1); k = d < best
        best[k], near[k], along[k] = d[k], q[k], (i+t[k])/m
    return best, near, along

def bump(d, r):                     # smooth, and exactly 0 at the rim
    x = np.clip(d/r, 0, 1); return (1-x*x)**2

def crease(p, n, path, depth, width, lip=.35, pinch=.25):
    d, near, t = stroke(p, path)
    fade = np.sin(np.pi*np.clip(t, .02, .98))**.6           # taper both ends
    h = -depth*bump(d, width) + depth*lip*bump(np.abs(d-width*1.3), width)
    p = p + n*(h*fade)[:,None]
    return p + (near-p)*(pinch*bump(d, width)*fade)[:,None]

def smooth(p, e, mask, times=4, k=.5):
    deg = np.bincount(e.ravel(), minlength=len(p))[:,None].clip(1)
    for _ in range(times):
        s = np.zeros_like(p)
        np.add.at(s, e[:,0], p[e[:,1]]); np.add.at(s, e[:,1], p[e[:,0]])
        p = p + (s/deg-p)*(k*mask)[:,None]
    return p
```

- Distances here are straight lines, so a stroke on the upper lip also catches the lower one. **Always multiply by a region mask** (upper or lower lip, upper or lower lid, front of the head) [J].
- Write strokes as landmark names with offsets (`nose_wing_L` to `mouth_corner_L`), projected with `BVHTree.find_nearest`. Then one crease list fits every head.
- Order: large shapes, then planes, then folds, then creases, then pores. The cited artists all build big before small, and one stresses making asymmetry with the big and middle shapes first [S10].

### 4.3 Sizes for the middle forms (mm) [J]

| Form | Width | Height or depth |
|---|---|---|
| Fold from nose wing to mouth corner | 5 to 8 | 0.8 at 25 years, 2.5 at 60 |
| Bag under the eye | 8 to 10 | 1.0 to 2.5, with a 0.6 crease under it |
| Upper lid crease | 1.5 | 1.0 to 1.5 |
| Crow's feet, 3 to 5 lines | 1.0 | 0.3 to 0.6 |
| Forehead lines, 3 to 4, broken and not parallel | 2.0 | 0.4 to 0.9 |
| Frown lines, 1 or 2, uneven | 2.0 | 0.5 to 1.2 |
| Lip lines, upright | 0.6 | 0.15 to 0.3 |
| Lip edge, a raised rim | 1.5 | 0.4 |
| Neck cords and Adam's apple | 12 to 18 | 3 to 6 |
| Old scar | 2 to 3 | 0.6 sunk, 0.3 raised rim |

Wrinkles run across the pull of the muscle beneath. On the forehead they go across, at the eye they fan out, and at the mouth corner they curve round.

### 4.4 Volume grids for joining solid parts

For horns, brooches, a nose cartilage block-in, or joining lumps without seams, Blender 5.2 has these nodes [L]:

`GeometryNodeMeshToSDFGrid`, `GeometryNodeSDFGridBoolean`, `GeometryNodeSDFGridFillet`, `GeometryNodeSDFGridMean`, `GeometryNodeSDFGridMedian`, `GeometryNodeSDFGridOffset`, `GeometryNodeSDFGridLaplacian`, `GeometryNodeSDFGridMeanCurvature`, `GeometryNodeGridToMesh`, `GeometryNodePointsToSDFGrid`, `GeometryNodeFieldToGrid`.

- Union, difference and intersect are the Boolean node's modes. Voxel size is in object units, and the band width is counted in voxels [Q].
- For a head use 0.8 mm voxels for forms, never for pores [J].
- Fillet then Mean gives a clay-like join. Then remesh, shrink-wrap the game mesh on, and bake.
- Read the socket names from the node (`[s.name for s in node.inputs]`) rather than trusting any list.
- Older tools still exist: `bpy.ops.object.voxel_remesh()` and `bpy.ops.object.quadriflow_remesh()` [L]. QuadriFlow is fine for a bake source and wrong for a face that must move [J].

### 4.5 What changed for scripts

- Geometry Nodes inputs on a modifier are now `mod.properties.inputs.<identifier>.value`. The old `mod["Socket_2"]` raises an error [L][S11].
  ```python
  ident = group.interface.items_tree["Seed"].identifier
  getattr(mod.properties.inputs, ident).value = 7
  ```
- Hair and cloth physics made of nodes (the `XPBD Solver` and `Hair Dynamics` groups) are in 5.2 but experimental [S12][L]. Use the Cloth modifier for anything that ships [J].
- `GeometryNodeMeshBevel` is new and useful for hard parts [S12][L].
- Multires bakes are set in `scene.render.bake` (`use_multires`, `type`, `use_lores_mesh`, `displacement_space`) and run by `bpy.ops.object.bake_image()` [L].

---

## 5. Skin

### 5.1 Maps

- **Give the head its own material and UV square.** A head opened out is about 600 x 300 mm, so a 2048 map gives about 0.3 mm a texel, three times finer than a 1080p dialogue pixel [J].
- NVIDIA's film-grade demo used about 4 texels a millimetre [S13]. We don't need that.
- Textures: base colour, normal, one mask map (occlusion, thickness, curvature, roughness), and one shared tiling pore normal.

### 5.2 Colour zones

What the sources agree on:

- **Red** in the middle of the face, where blood flows: nose, cheeks, ears [S14][S15].
- **Yellow** on the upper face and wherever bone is close: forehead, around the eyes, bridge of the nose, chin, part of the jaw [S14][S15].
- **Blue** over a man's whole lower jaw, and under the eyes of both sexes [S15].
- **Purple**, very light, at the middle of the lips and under the eyes [S15]. Dark red round the eyes and at the nose corners [S14].
- Break every zone mask with a spotty noise [S14], so none is a clean gradient.
- Build in depth order: colours below the skin first, then thin skin over them so they still show through [S15].

By script [J]: make each zone from soft landmark masks, multiply by two noises (15 mm and 3 mm), then mix. Starting sRGB values for pale, weathered northern skin:

| Zone | sRGB | Strength |
|---|---|---|
| Base | 206, 160, 138 | 1.0 |
| Forehead yellow | 214, 176, 140 | .25 |
| Cheeks, nose, ears, knuckles red | 196, 116, 98 | .35 (Hrolf .5) |
| Jaw blue-grey (shaved or under a beard) | 150, 136, 134 | .30 |
| Under the eyes | 158, 118, 126 | .25 |
| Lips | 172, 104, 96 | .6, broken by lines |
| Capillaries on nose and cheeks | 176, 70, 66 | .15, thin worms |
| Freckles and sun spots | 150, 98, 70 | .2 to .4, clustered, never even |

- Wind and salt: redder nose, cheekbones and ears, with paler creases at the eyes.
- Under a beard, darken and cool the skin, and dot it with hair roots. The beard then seems to grow out of the face.
- **Don't paint light.** One deck on a shipped game says plainly not to bake too much occlusion into the colour, and blames flat pictures on too much black in the textures [S16]. Put occlusion in the occlusion slot. In colour, darken creases by 10% at most, towards red-brown and never grey [J].

### 5.3 Roughness and pores

- Start skin at roughness 0.4 (Unity smoothness 0.6) and vary it from there. Epic's guide also suggests specular 0.35 in Unreal's units [S17].
- One workflow uses 1.0 and 0.4 layers, mixed by curvature so pores are rougher, with less rough skin by the eyes, mouth and nose tip [S14].
- Pore shine is subtle in one renderer's setup, with an oily coat stronger on the forehead and nose [S18].
- Skin is usually made too smooth, says one portrait artist [S19].

Starting zones [J], as roughness: forehead and nose 0.33, upper cheeks 0.42, lower cheeks and neck 0.50, lips 0.28, lids 0.35, ears 0.45. Add ±0.06 noise at 4 mm and +0.10 inside pores. Sweat or rain takes 0.12 off.

**Pores as a tiling normal** give better results than pores in the main map; keep wrinkles in the main one [S17].

- URP Lit has the slots: detail normal map, its strength and tiling, and a mask read from the mask texture's **alpha** [S20]. Our shared material already uses the detail slots [P], which is one more reason for a head material.
- Make the tile in Blender [J]: 1024 px over 40 mm. Scatter Voronoi pits 0.15 to 0.25 mm across and 0.05 to 0.1 mm deep, joined by fine lines in two crossing directions. Stretch the pits down the cheek and make them round on the nose.
- Strength by area: nose and inner cheek 1.0, forehead 0.7, outer cheek 0.5, lids 0.2, lips 0.
- Fade pores at glancing angles [S17] and with distance. As they fade, add their average to the roughness (0.03 to 0.05 [J]), so faraway skin doesn't turn to plastic. Epic and RenderMan both do a version of this [S17][S18].

### 5.4 Scattering that works in URP

URP has no skin model of its own [J], so write one small shader. From cheapest to best:

1. **Two-normal blend.** Work out diffuse light twice: with the smooth mesh normal and with the full normal map. Take more red from the smooth one and more green and blue from the detailed one. This is Uncharted 2's cheap version. A fully separate normal per channel gave them blue spots [S16].
2. **Lookup by curvature.** Penner's table holds the skin's blurred falloff by `N.L` and curvature. For small bumps, sample the same normal map twice, once held to a blurred mip, and blend by channel [S21].
3. **Light through ears and nostrils**, from the baked thickness map.

```hlsl
// Fragment, per light. Nmesh: interpolated normal. Nmap: full normal map.
// Nsoft: same map sampled at mip bias +3. curv: 1/radius in 1/mm, baked, 0..0.15.
float3 ndl = float3(dot(normalize(lerp(Nmesh, Nsoft, .3)), L),   // red, softest
                    dot(normalize(lerp(Nmesh, Nmap, .7)),  L),   // green
                    dot(normalize(lerp(Nmesh, Nmap, .85)), L));  // blue
float  row = saturate(curv / .15);
float3 dif = float3(SAMPLE_TEXTURE2D(_SkinLut, s, float2(ndl.r*.5+.5, row)).r,
                    SAMPLE_TEXTURE2D(_SkinLut, s, float2(ndl.g*.5+.5, row)).g,
                    SAMPLE_TEXTURE2D(_SkinLut, s, float2(ndl.b*.5+.5, row)).b);
float  back  = pow(saturate(dot(V, -normalize(L + Nmesh*.3))), 4) * (1-thickness);
float3 light = lightColor * (dif*shadow + back*float3(.9,.25,.12)*.6);
// Specular uses Nmap only, never the soft normal.
```

- The blend weights and colours are [J]. Note that the red channel **must** be softest.
- Tint the soft part of the shadow edge a little red too: use `pow(shadow, float3(.6,.95,1))` in place of `shadow` [J].
- NVIDIA's chapter says to keep the true normals for both terms and not blur them [S13]. That is because it really diffuses the light afterwards. We don't, so the soft normal stands in for that step.
- What makes skin look right, in Hable's words, is "how light bleeds around the normals" [S16]. Detailed maps softened by the lighting beat soft maps.
- Work in linear space and a filmic tone map. The same deck ranks linear lighting above everything else in it [S16]; Penner asks for both [S21].

Making the table with numpy (write as a 128 x 64 EXR or 16-bit PNG, not sRGB). The weights are the well-known skin profile from GPU Gems 3. They are **from memory**: on the page the table is a picture, so compare them before use.

```python
V = np.array([.0064,.0484,.187,.567,1.99,7.41])                     # mm^2
W = np.array([[.233,.455,.649],[.100,.336,.344],[.118,.198,0],
              [.113,.007,.007],[.358,.004,0],[.078,0,0]])
R = lambda d: (np.exp(-d[:,None]**2/(2*V))/np.sqrt(2*np.pi*V)) @ W   # sqrt: a ring is 1D
x = np.linspace(-np.pi, np.pi, 2001)                                # the whole ring
lut = np.zeros((64,128,3))
for j in range(64):
    r = 1/max(.15*(j+.5)/64, 1e-3)                                  # radius, mm
    w = R(np.abs(2*r*np.sin(x/2)))
    for i in range(128):
        th = np.arccos(np.clip(2*(i+.5)/128-1, -1, 1))
        lut[j,i] = (np.clip(np.cos(th+x),0,None)[:,None]*w).sum(0)/w.sum(0)
```

Integrate from -π to π; the often-copied ±π/2 is an error in the original sample [Q]. For big radii the profile is narrow, so use at least 2,000 steps [J]. **Check the result** (worked out in plain Python): at `N.L = 0` and a 10 mm radius, red, green and blue should be about 0.036, 0.008 and 0.005. If red is near 0.010, the square root is missing and the scattering is far too weak.

**Curvature** must be real, in 1/mm. Compute it on the mesh by script. Baked curvature from texture tools is not a true 1/radius [S22], and screen-space curvature shows triangle edges [S21].

### 5.5 Skin in Blender's own renders

Principled BSDF with `subsurface_method = 'RANDOM_WALK_SKIN'`. The radius is relative and Scale carries the real size, in metres [Q]. Start with Weight 1.0, Radius (1.0, 0.45, 0.25), Scale 0.002 to 0.003, Roughness from the map, IOR 1.4 [J; IOR from S13]. A film setup scatters red about 2.4 times as far as blue on the face base, and more in the ears and nostril wings [S18].

---

## 6. Eyes

A CryENGINE guide uses five meshes: ball, wet strip, tear duct, occlusion strip and lashes. The strip and the wet line should have the same number of points as the lid edge, so they move with it [S23]. Reallusion's characters do the same, with an occlusion layer and a tear line under it [S24].

| Part | Build (mm) [J unless tagged] | Material |
|---|---|---|
| Ball | sphere, radius 12. Pupil spacing from 3.1 | sclera and iris painted, roughness .35 |
| Cornea | cap of radius 7.8, 11.8 across [S5]. By geometry it stands **1.15 mm** proud of the ball; blend the rim over 1 mm | clear, smoothness .97, transparent, reflections only |
| Iris | flat or slightly dished disc 2.7 behind the cornea's tip; pupil 3 to 4 | detailed normal, matt |
| Limbal ring | a soft dark band 1.0 to 1.5 wide | in the texture: 45% darker, blurred on both sides |
| Occlusion strip | follows both lid edges, 0.3 off the ball, reaching 3 down from the upper lid and 1.5 up from the lower | multiply, dark red-brown, alpha .55 to 0 |
| Wet line | a bead 0.6 to 0.8 wide where the lower lid meets the ball, thicker at the inner corner | clear, smoothness .95 |
| Pink corner | a bump 4 x 3 at the inner corner, with a fold beside it | wet, pink (205, 130, 122) |
| Lashes | upper 40 to 60 cards 8 to 10 long, curling up; lower 25 to 35 cards 5 to 6 long | cut-out, dark brown, not black |

- **The sclera is not white.** Too light is a common mistake [S19]. Use about sRGB (190, 178, 170), redder at the corners, with faint veins. Darken it to 60% under the upper lid [J].
- **The edge of the iris** is usually made too sharp; smooth edges close up look like a cartoon from further off [S25]. Blend it over 1 to 1.5 mm [J].
- **Measure the iris against the opening** in photos [S25]. From the table it is 11.8 / 32.8 = 36% of the eye's width. A bigger iris reads as a doll.
- Without a refraction shader, a real gap between cornea and iris still gives parallax [J].
- **Catchlight:** each eye needs one clear highlight, high on the light's side. If no light or probe gives one, add a faint light for dialogue only [J].
- The eyes must follow the target together, and converge: at 1.5 m each eye turns in by about 1.2 degrees (from 64.5 mm spacing).
- Lids must follow the ball. Closed lids slide on a sphere of 12.6 mm radius and never cut through the cornea [J].

---

## 7. Hair, beards and braids

### 7.1 Budget

- Epic's sample asks for 2,000 triangles of coverage, 7,500 for the middle layer, 25,000 on top, and 10,000 each for flyaways and short hairs [S26].
- One guide suggests 5,000 to 20,000 for normal hair and 20,000 to 40,000 for a lead [S27]. A finished asset in another article is about 40,000, which its artist calls heavy [S28]. A game-ready fan character used about 9,000 [S29].
- For us [J]: named men, hair 15,000 to 25,000 and beard 8,000 to 15,000 at LOD0, only within about 4 m. Drop the strays at LOD1, as the 40,000-triangle article does [S28], and halve the cards [S27].

### 7.2 Layers

1. **Base:** almost opaque, wide cards hugging the skull. No skin shows between. A painted cap underneath hides the rest.
2. **Middle:** clumps of 3 to 5 cards, one opaque and the others thinner, set like a small tent so they have volume from every side [S30].
3. **Breakup:** thinner cards over the gaps and over the hard edges of the layer below [S31].
4. **Strays and hairline:** single hairs. The hairline and parting are built separately, since they decide how real it looks [S31].

Placement works inside to outside, which is also the draw order for blended hair [S32]. Avoid crossing cards [S33].

### 7.3 Keep our strands, or use cards?

- Strands as thin geometry are the look that Codex built, and they do well in stills. They shimmer in motion with MSAA off [J].
- **Mix them [J]:** cards for base and middle, and the existing strand generator for breakup, moustache, brows and edges only. Make strands at least 0.35 mm wide at dialogue range, and wider with distance.
- Alpha-to-coverage gives soft cut-out edges but needs MSAA [S2]. With MSAA at 1 it has undefined results. Either turn on 4x MSAA for close shots, or use alpha clip with a temporal filter and dithered alpha.
- Prefer clip to blend, threshold about .5, and keep each hair a few pixels wide in the texture [S27].

### 7.4 Making the card texture in Blender

1. Lay out 8 to 12 strips on one 2048 atlas, dense on one side to single hairs on the other [S33]. Make two of each density, and leave space for lashes and brows [S30].
2. On each strip grow 20 to 200 curves. Clump in two or three passes, large to small [S30].
3. Turn curves into tubes and bake to the plane: alpha, normal, occlusion, a random grey for each hair, and root to tip.
4. Give the alpha fully opaque areas [S32].

Blender's hair groups are in `datafiles/assets/nodes/procedural_hair_node_assets.blend` [L]: `Generate Hair Curves`, `Interpolate Hair Curves`, `Clump Hair Curves`, `Frizz Hair Curves`, `Hair Curves Noise`, `Curl Hair Curves`, `Braid Hair Curves`, `Set Hair Curve Profile`, `Trim Hair Curves`, `Shrinkwrap Hair Curves`, `Attach Hair Curves to Surface` and more. Load and set them as Blender's own operator does (`scripts/startup/bl_operators/object_quick_effects.py`):

```python
lib = os.path.join(bpy.utils.system_resource('DATAFILES'), "assets", "nodes",
                   "procedural_hair_node_assets.blend")
with bpy.data.libraries.load(lib, link=True, pack=True, set_fake=False) as (src, dst):
    dst.node_groups = ["Clump Hair Curves", "Frizz Hair Curves", "Set Hair Curve Profile"]
mod = curves.modifiers.new("Clump", 'NODES'); mod.node_group = dst.node_groups[0]
for s in mod.node_group.interface.items_tree:
    if s.item_type == 'SOCKET' and s.in_out == 'INPUT': print(s.identifier, s.name)
```

A free node setup also bends given cards along curves and twists them to the surface [S34]. It is a download: ask first. The same is simple to write with `GeometryNodeCurveToMesh` or in numpy, as `build_strands.py` already does.

### 7.5 Normals, colour and shine

- **Normals:** flat card normals give stripes. Blend them towards the shape of the head [S27]. By script [J]: use an ellipsoid for the skull and another for the beard, then
  `n = normalize(lerp(card_n, from_ellipsoid, .7))`, and `mesh.normals_split_custom_set_from_vertices(n)`. Check that the FBX or `.obj` export keeps them and Unity imports them.
- **Occlusion:** bake it into vertex colour, layer by layer [S35]. Inner layers then go dark and the hair gains depth.
- **Roots:** the root map goes black at the root to white a short way down [S30]. Use it to darken the colour to 45 to 60% over the first 15 to 20% of the length, and lighten the tips by 10 to 15% [J].
- **Variety:** ±8% brightness for each card and ±3 degrees of hue, from the random grey. Grey beards mix white and dark hairs rather than using one grey [J]. Beards are often redder than the head's hair, which suits this cast [J].
- **Shine:** two highlights along the hair [S32]. The first is pale and shifted towards the tip. The second takes the hair's colour, sits towards the root, and is broken by noise. Diffuse is softened: `lerp(.25, 1, N.L)`.

```hlsl
float3 Shift(float3 T, float3 N, float s) { return normalize(T + s*N); }
float Strand(float3 T, float3 H, float e) {
    float th = dot(T,H); return smoothstep(-1,0,th) * pow(sqrt(1-th*th), e); }
// T points root to tip: positive shift moves the highlight to the root.
float j = shiftTex - .5;
spec = pale*Strand(Shift(T,N,-.08+j*.2), H, 120)
     + tint*noise*Strand(Shift(T,N, .12+j*.2), H, 30);
```
  The form is from the slides [S32]. They give no numbers, so shifts and exponents are [J]. Multiply by occlusion.
- Unity must get tangents along the hair: lay every card's V root to tip and calculate tangents from UVs.

### 7.6 Beards [J]

- Growth: cheeks run down and back, the chin straight down, the moustache out from the centre groove and down over the lip's edge. Under the jaw it sweeps forwards.
- **Fade the edge.** From full density to nothing over 10 to 15 mm at the cheek line, with shorter, thinner hairs. A clean edge looks glued on.
- Hide the upper lip's red part by a third to a half with the moustache.
- A beard is clumps, not a curtain: 12 to 25 main locks of different lengths (±25%), each ending in a point of its own, with gaps you can see into.
- Carry it on jaw and lip weights, and test an open mouth.
- Give each man a different outline: Hrolf wide and forked, Sigtrygg long and thin with braids, Ulfr trimmed close.
- **Fringes:** vary length by ±20% and group hairs into 6 to 10 uneven locks. That removes the saw-tooth.

### 7.7 Braids

Three strands of radius `r`, for k = 0, 1, 2 with `u = t + 2πk/3` [J]:

`side = 1.7 r sin(u)`, `depth = 0.8 r sin(2u)`, `along = 1.3 r t`

- Sweep a flattened tube (1.0 x 0.75) with a hair normal map running along it. Taper to 60%, then put a tuft of 8 to 12 cards after the ring.
- Add 10 to 20 stray hairs a braid, and let the roots spread out over 20 mm into the beard.
- `Braid Hair Curves` does this on curves [L].

---

## 8. Cloth, mail, leather, fur

### 8.1 Cloth folds by simulation

Folds hang from fixed points and form where cloth is squeezed: armpit, elbow, belt, and behind the knee. Thick wool makes few, broad folds [J]. Viking artists start in cloth software and then sharpen some folds and soften others by hand [S7]; the headless version is below. Property names are from Blender's own panels [L], values are [J].

1. Copy the tunic, simple-subdivide to 6 to 8 mm edges, and let it out by 6 to 12% (more length than width).
2. Body gets a Collision modifier, `thickness_outer = .003`.
3. Cloth modifier: `quality = 12`, `mass = .4`, `tension_stiffness = compression_stiffness = 25`, `shear_stiffness = 10`, `bending_model = 'ANGULAR'`, `bending_stiffness = 4` for wool (0.5 for linen), `air_damping = 2`, `shrink_min = -.04` to add cloth. `collision_settings`: `collision_quality = 5`, `use_self_collision = True`, `self_distance_min = .003`.
4. Pin the collar and belt line with `vertex_group_mass`. Straps and belts are colliders that tighten over 20 frames.
5. Step every frame (`for f in range(1, 90): scene.frame_set(f)`). Skipping gives wrong results.
6. Take the shape with `obj.evaluated_get(depsgraph)` and `bpy.data.meshes.new_from_object(...)`.
7. Smooth lightly, then bake to the game mesh. Move the game mesh itself for anything deeper than 8 mm.

- Folds baked for one pose can be wrong in another [Q]. Bake a relaxed A-pose, and keep elbow and hip folds soft.
- **Thickness:** every hem, cuff and neck turns under by 8 to 12 mm, 3 to 4 mm thick, with a stitch line 5 mm in. Paper-thin edges are the most common cheap look on clothes [J].
- **Weave:** real threads are finer than a dialogue pixel. Make the tile slightly coarse (1.0 to 1.4 mm for wool twill) and fade it with distance. For wool, high roughness (.85) and a pale rim at glancing angles sell it [J]. A lighter, looser weave masked by curvature shows wear [S7].

### 8.2 Mail

Facts:

- Gjermundbu: riveted rings about 7.5 to 8.7 mm across outside, of round wire 1.0 to 1.4 mm. Solid rings are 7.5 to 8.4 mm outside, 4.8 to 5.2 mm inside, of square section 1.3 to 1.8 mm [S36].
- Always four-in-one, usually rows of riveted and solid rings by turns. Thigh length or shorter, with sleeves from half to three-quarters [S37].
- At 1.5 m an 8 mm ring is about 5 to 9 pixels wide. **Players can see that they are rings.**

Tile recipe [J, checked by arithmetic only]:

- Pitch 8.0 mm across, 3.5 mm down, each row moved half a pitch. Then linked rings' centres are 5.3 mm apart, inside the 5.6 mm hole of an 8 mm ring in 1.2 mm wire.
- Lean each row about 35 degrees, alternately up and down. Give each ring ±3 degrees and ±0.15 mm of its own, repeating at the tile's edge.
- 14 rings by 32 rows is exactly 112 x 112 mm. Bake it to 1024 px (9 px a mm).
- Rivet: a 1.0 mm dome on a flattened lap 4 mm long, on every other row.
- Bake normal, occlusion, height and coverage from the rings to a plane 2 mm behind. Holes are dark padding, not metal.
- Material: metallic 1, base (135, 132, 128), roughness .38, with .25 on the outer faces (rubbed) and .6 in the holes, and brown rust at the overlaps only.
- UVs in real units: one repeat is 112 mm. Rows go round the body, and rings hang so rows run level.
- For the hem and sleeve ends use one real row of ring geometry, or a cut-out strip. A mail edge that is a straight line gives it away.
- Mail is heavy: smooth over the shoulders, bunched above the belt, with no small folds.

### 8.3 Leather

- Leave the grain to the texture and model only wrinkles, stitching and strain [S38].
- Grain scale differs by piece: small on fine leather, larger on straps, largest on boots [S7].
- Layer different kinds of detail and vary colour and roughness; one artist spent the most tries there [S29].
- By script [J]: `edge = clip(convex_curvature)`, `dirt = 1-ao`. Edges: lighter by 25%, roughness -.15. Creases: darker, +.15. Add long scratches, stretched holes at buckles, and a 2.5 to 4 mm cut edge of paler, fuzzy hide.
- Straps press into what is below: sink the cloth 3 to 5 mm and raise a 2 mm bulge on each side.

### 8.4 Fur

- The usual real-time choices are shells, fins and fur polygons; an MIT-licensed URP project shows all three [S39]. Shells are copies of the mesh drawn slightly larger each time [Q].
- For our mantles [J]:
  1. Make the base a **smooth** rolled pelt with a few big folds. The present lumps are what read as foam.
  2. Underlayer: dense short cards or 12 to 16 shells, 15 to 20 mm, coloured darker.
  3. Guard hairs: 1,200 to 2,000 clump cards of 35 to 60 mm, all combed down and out, tips lighter, thickest at the edges.
  4. The outline: at least 300 cards must cross the silhouette from any angle. That one step does most of the work.
  5. A visible hide edge 3 mm thick where the pelt is cut or pinned.
- Keep fur coarser, thicker and more matted than hair, as one female-viking artist did [S40].

---

## 9. Topology and budgets

- Loops round the eyes and mouth must follow the anatomy [S14]. Place them at: the lid's outer rim and inner rim, the upper crease, both lip edges, the nostril crease, the ridge beside the centre groove, the nose-to-mouth fold, and the upper and lower edges of the brow ridge [S41].
- Keep points evenly spread at the mouth corners so they don't stick out [S41]. Lips shouldn't turn far inside the mouth.
- A Blender Studio talk is said to suggest three loops plus two holding loops for eyes, brows and mouth [Q].
- Put five-edge points where the skin moves least: the cheekbone, beside the nostril, the chin's side [J].

| Reference | Triangles |
|---|---|
| Hunt: Showdown main character, LOD0 | 35,000 to 70,000 [Q] |
| Games like The Witcher 3 or Odyssey, in total, by a forum poster | 70,000 to 120,000 [S42] |
| Bloodborne fan character, game-ready | 57,000 + 9,000 hair [S29] |
| Tattooed viking, for stills | 285,000 [S43] |
| Aloy's hair | 100,000 [Q] |

For our named men at LOD0 [J]: head 12,000 to 18,000, eyes and strips 2,500, hair and beard 25,000 to 40,000, clothes 40,000 to 60,000. LOD1 half, LOD2 a quarter. Background men get about a third of all this.

Where to spend: lids (24 or more points round each eye), lips, nostrils, ears, fingers, hems. Save on: under clothes, soles, the back of the head beneath hair.

---

## 10. Baking high to low

### 10.1 Set-up

Property names are [L], values [J].

```python
sc = bpy.context.scene; sc.render.engine = 'CYCLES'
pr = bpy.context.preferences.addons['cycles'].preferences
pr.compute_device_type = 'OPTIX'; pr.refresh_devices()
for d in pr.devices: d.use = (d.type == 'OPTIX')
sc.cycles.device = 'GPU'; sc.cycles.samples = 16          # 16 normal, 256 AO

b = sc.render.bake
b.use_selected_to_active = True
b.cage_extrusion = .004; b.max_ray_distance = .010        # metres: head 4 mm, coat 15 mm
b.normal_space = 'TANGENT'; b.normal_g = 'POS_Y'          # Unity wants +Y
b.margin = 16; b.use_clear = True

img = bpy.data.images.new("Head_N", 2048, 2048, float_buffer=True)
img.colorspace_settings.name = 'Non-Color'
for m in low.data.materials:                              # each needs an active image node
    n = m.node_tree.nodes.new('ShaderNodeTexImage'); n.image = img
    m.node_tree.nodes.active = n
bpy.ops.object.select_all(action='DESELECT')
high.select_set(True); low.select_set(True)
bpy.context.view_layer.objects.active = low
bpy.ops.object.bake(type='NORMAL')
```

### 10.2 Rules

- **Triangulate the low mesh first**, and export that same mesh. Otherwise the baker and the engine can split quads differently and leave crosses [S44].
- Split UVs along every hard edge [S44]. For faces: no hard edges at all.
- Use the MikkTSpace tangents Blender bakes with. In Unity set Normals to Import and Tangents to Calculate Mikktspace [J].
- The low mesh needn't enclose the high one; that is the cage's job [S44]. For a head, use a cage only at ears, nostrils and lips [J].
- **Bake lips and lids slightly open**, or their rays hit the other side [J].
- 8-bit normals can band on smooth skin. Bake at 16-bit or float, then dither down [S44].
- Hide eyes, hair and brows while baking the head normal. **Show** the hair as a shadow caster for a second, separate occlusion bake: it grounds the hairline and beard [J].

### 10.3 The other maps

| Map | How |
|---|---|
| Occlusion | `bake(type='AO')`, 256 samples. World AO distance 60 mm for the head, so the jaw shades the neck and not the whole chest |
| Curvature for wear | Emission bake of the Geometry node's Pointiness, on the dense mesh |
| Curvature for the skin table | mean curvature in numpy on a smoothed copy, stored in vertex colour. Limits: nose tip about 0.1, forehead about 0.012 (1/mm) |
| Thickness | Emission bake of the Ambient Occlusion node with `inside = True`, distance 15 mm. Ears and nostrils must come out thin |
| Multires instead | Viewport level 0, render level at the top [Q], `b.use_multires = True`, then `bpy.ops.object.bake_image()` [L] |

Check each bake on the low mesh, not in the image. Look at nostrils, lip corners, behind the ears and along UV seams.

---

## 11. A fair before and after

**Only the character may change.** Save one studio `.blend` or script and use it for both.

- **Lens:** 85 mm at 1.5 m on a 36 mm sensor. That frames about 420 mm of height in a landscape picture: head and collar. One artist suggests 75 to 85 mm [S10]. Add a second set at the game's own dialogue camera, since that is what players see.
- **Views:** front, three-quarter, side, eyes close up, full figure. Same pose, eyes to the lens, neutral face.
- **Lights [J]:** key area light 1.0 m wide, 45 degrees to the side and 30 up. Fill a quarter of the key (two stops [Q]). Rim behind, about the same as the key. Fill sits 60 to 90 degrees from the key [S45]. Too many extra lights take attention off the face [S46].
- **A second light set:** one large soft light and the bundled `studio.exr` or `forest.exr` (`datafiles/studiolights/world` [L]). A model that only works under one key isn't finished.
- **Exposure:** the same for both, set on a grey card. `view_settings.view_transform = 'Khronos PBR Neutral'` for true colours, or `'AgX'` for mood [L]. Never change it between the two.
- **Cycles:** same seed, 256 samples, same denoiser, no depth of field, 2x size.
- **Three passes for each view:** clay (`view_layer.material_override`, grey .5, roughness .6), full, and normals only. Clay proves the shape changed and not only the paint.
- **In Unity:** the same scene, time, camera and quality for both. Show the worst light too, such as the night yard.
- Label nothing as better. Put them side by side at the same size.

**In the game itself [J].** Give dialogue its own light rig: a soft key that follows the listener's side at 45 degrees, fill at 20 to 30% of it, a cool rim outdoors or a warm one by a fire, all limited to the speaker by rendering layers. No speaking face should average below about 18% screen brightness on its lit side.

---

## 12. Order of work for one character [J]

1. Ulfr first, end to end. Take the "before" set now.
2. Dialogue light rig and MSAA or the temporal filter. New stills.
3. Eyes: cornea, wet line, occlusion strip, lashes. New stills.
4. Head material: UVs, 2K maps, zones, roughness, pore tile, skin shader.
5. Head shape from his vector, planes, folds, asymmetry. Rebuild blink and lip keys. Bake.
6. Beard and hair layers. Brows and lashes.
7. Mail tile, mantle, hems, leather wear.
8. "After" set, and the blind test beside Hrolf and Sigtrygg.
9. Only then run it over the other 26, as data and not as copies of the script.

**Done means:** you can name each man bald in clay at 200 px, every eye has a catchlight, the shadow edge is warm, mail reads as rings, no outline is a hard curve where hair or fur should be, and the frame time on the busiest dialogue is no worse than before.

---

## 13. Mistakes that look amateur

**Face**
- [ ] One head with bumps on it: same width, length and eye spacing on everyone
- [ ] Shallow sockets, eyes flush with the cheeks [S6]
- [ ] Ears or jaw corner too far forward; thin neck set too far back [S6]
- [ ] Perfect symmetry, in shape or paint
- [ ] Lids with no thickness, or a gap between lid and ball
- [ ] Lips as a painted patch, with no rim, no roll and no tucked corners
- [ ] Pores and wrinkles added before the planes are right
- [ ] Wrinkles that are parallel, evenly spaced or equally deep
- [ ] A blank face like a shop dummy: give a slight expression [S46]

**Skin**
- [ ] One flat colour, or zones as smooth gradients
- [ ] One roughness everywhere; too smooth [S19]
- [ ] Shadows painted into the colour [S16]
- [ ] Orange glow everywhere in the name of scattering; Uncharted 2 took its own out [S16]
- [ ] Pores so strong they show at 1.5 m, which reads as orange peel

**Eyes**
- [ ] White sclera [S19], sharp iris edge or wrong iris size [S25]
- [ ] No catchlight, no lid shadow, no wet line
- [ ] Both eyes looking dead ahead in parallel

**Hair**
- [ ] A clean hairline or beard edge, with no fading or strays
- [ ] Even length: saw-tooth fringes, beards cut like a brush
- [ ] Skin visible through the crown
- [ ] Same brightness from root to tip
- [ ] Card stripes from flat normals
- [ ] Alpha-to-coverage switched on with no MSAA [S2]

**Clothes**
- [ ] Mail that is noise or cells, at the wrong size, or stretched by the UVs
- [ ] Paper-thin hems and straps that float above the cloth
- [ ] Folds with no cause, everywhere the same size
- [ ] Wear spread evenly in place of on edges, elbows, hems and buckles
- [ ] Fur with a hard outline
- [ ] Texture sharpness that changes from piece to piece

**Baking and showing**
- [ ] Quads exported after a triangulated bake, or the other way round [S44]
- [ ] Green channel flipped: lit from below, creases look raised
- [ ] Normal maps imported as sRGB colour
- [ ] A new light, lens or exposure in the "after" picture
- [ ] Judged only in Blender: look in the game early and often [S7]

---

## 14. What I couldn't confirm

- **Blender's own sites refused automated reading** (manual, API, release notes, Blender Studio, blender.org). What is said about 5.2 comes from the installed files [L], one news article [S12], a forum thread [S11] and search extracts [Q]. The 5.0 and 5.1 release notes weren't read.
- The Polycount wiki pages opened, but hold only galleries and general advice. Polycount's forum refused.
- No source read gives ear sizes, lid thickness, pore depth or hair exponents. Those here are [J].
- The skin profile numbers in 5.4 are from memory.
- No source read shows mail or mantle fur made for a game in detail, so 8.2 and 8.4 are facts about real mail plus my own recipe.
- Costs in frame time weren't measured.

---

## 15. Sources

**Read (page or PDF text)**

- S1. Head and face survey of US respirator users, NIOSH/CDC: https://stacks.cdc.gov/view/cdc/190020/cdc_190020_DS1.pdf
- S2. Alpha-to-coverage, Unity manual: https://docs.unity.com/en-us/engine/current/manual/materials-and-shaders/shaders/writing-custom/shader-writing/sl/writing-shader-render-state-commands/alpha-to-mask
- S3. Facial measurements, Mangalore and North American men: https://pmc.ncbi.nlm.nih.gov/articles/PMC3485457/
- S4. Eyelid measurements: https://pmc.ncbi.nlm.nih.gov/articles/PMC5586704
- S5. Corneal diameter: https://pmc.ncbi.nlm.nih.gov/articles/PMC4877715
- S6. Sculpt critique thread, Blender Artists: https://blenderartists.org/t/beginner-sculptor-looking-for-critique-and-advice/1653200
- S7. Creating a Viking: anatomy, clothes, leather, 80.lv: https://80.lv/articles/001agt-002mrs-007gai-creating-a-viking-anatomy-clothes-leather
- S8. Facial asymmetry by landmark: https://pmc.ncbi.nlm.nih.gov/articles/PMC3969526
- S9. Human Base Meshes, 80.lv: https://80.lv/articles/human-base-meshes-a-new-free-asset-pack-by-blender
- S10. Old medieval dwarf, 80.lv: https://80.lv/articles/mastering-wrinkly-skin-texture-by-making-an-old-medieval-dwarf-in-3d
- S11. Setting Geometry Nodes inputs by code: https://blenderartists.org/t/how-to-set-inputs-for-geometrynodes-modifiers-with-code-and-debug/1656979
- S12. Blender 5.2 LTS, Digital Production: https://digitalproduction.com/2026/07/21/blender-5-2-lts-lands-with-node-physics/
- S13. GPU Gems 3, chapter 14, skin: https://developer.nvidia.com/gpugems/GPUGems3/gpugems3_ch14.html
- S14. Skin texturing for real-time characters, 80.lv: https://80.lv/articles/001agt-tutorial-skin-texturing-for-real-time-characters
- S15. 3D Artist's Handbook, skin texturing: https://sidney-eliot.github.io/3d-artists-handbook/texturing/skin-texturing
- S16. Hable, Uncharted 2 character lighting, SIGGRAPH 2010 (speaker notes): https://www.advances.realtimerendering.com/s2010/Hable-Uncharted2(SIGGRAPH%202010%20Advanced%20RealTime%20Rendering%20Course).pdf
- S17. Creating human skin, Unreal Engine: https://dev.epicgames.com/documentation/en-us/unreal-engine/creating-human-skin-in-unreal-engine
- S18. The Making of a Samurai, RenderMan: https://renderman.pixar.com/the-making-of-a-samurai
- S19. Realism in 3D portraits, 80.lv: https://80.lv/articles/realism-in-3d-portraits-tips-tricks
- S20. URP Lit shader, Unity manual: https://docs.unity.com/en-us/engine/6000.0/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/lit-shader
- S21. Penner, Pre-Integrated Skin Shading, SIGGRAPH 2011: https://www.slideshare.net/slideshow/penner-preintegrated-skin-rendering-siggraph-2011-advances-in-realtime-rendering-course/13966747
- S22. Simon's Tech Blog, pre-integrated skin: https://simonstechblog.blogspot.com/2015/02/pre-integrated-skin-shading.html
- S23. Eye shader, CRYENGINE: https://www.cryengine.com/docs/static/engines/cryengine-3/categories/1114113/pages/15728675
- S24. Tear line shader, Reallusion: https://manual.reallusion.com/Character-Creator-5/Content/ENU/5.0/15_Digital_Human_Shader/Eyes/Digital-Human-Tearline-Shader.htm
- S25. Photorealistic 3D characters, 80.lv: https://80.lv/articles/004adk-tips-for-creating-photorealistic-3d-characters
- S26. Hair cards and LODs, Unreal Engine: https://dev.epicgames.com/documentation/unreal-engine/creating-hair-cards-and-lods-using-hair-card-generator
- S27. Real-time hair for AAA games, Yelzkizi (gives no sources for its numbers): https://yelzkizi.org/real-time-hair-for-aaa-games/
- S28. Techniques for game character hair, 80.lv: https://80.lv/articles/techniques-for-game-character-hair-creation
- S29. Bloodborne's Old Hunter, game-ready, 80.lv: https://80.lv/articles/breakdown-game-ready-bloodborne-s-old-hunter-fan-art
- S30. Voluminous hair, 80.lv: https://80.lv/articles/004adk-005cg-cgma-student-project-voluminous-hair
- S31. Real-time hair inspired by Marilyn Monroe, 80.lv: https://80.lv/articles/breakdown-how-to-create-a-real-time-hair-inspired-in-marilyn-monroe
- S32. Scheuermann, Hair Rendering and Shading, GDC 2004: https://web.engr.oregonstate.edu/~mjb/cs557/Projects/Papers/HairRendering.pdf
- S33. Realistic hairstyle, Games Artist: https://gamesartist.co.uk/realistic-hairstyle/
- S34. Free hair cards from curves for Blender, 80.lv: https://80.lv/articles/free-hair-cards-from-curves-setup-for-blender
- S35. Tips on hair for games, 80.lv: https://80.lv/articles/tips-tricks-on-hair-for-games/
- S36. The mail from Gjermundbu: https://sagy.vikingove.cz/en/the-mail-from-gjermundbu-norway/
- S37. Viking mail, Hurstwic (the page says it is out of date): https://hurstwic.com/history/articles/manufacturing/text/viking_mail.htm
- S38. Creating Vikings' Porunn, 80.lv: https://80.lv/articles/genc-buxheli-creating-vikings-porunn
- S39. UnityFurURP: https://github.com/hecomi/UnityFurURP
- S40. Female viking: clothes, skin and fur, 80.lv: https://80.lv/articles/female-viking-production-working-on-clothes-skin-fur/
- S41. Face topology guide, Reallusion: https://wiki.reallusion.com/Content_Dev:CC_Face_Topology_Guide
- S42. Third-person polygon counts, Unreal forum: https://forums.unrealengine.com/t/polygon-count-on-3rd-person-player-characters/125244
- S43. Tattooed viking, 80.lv: https://80.lv/articles/breakdown-fierce-tattooed-viking-created-in-3d
- S44. Baking, Marmoset: https://docs.marmoset.co/?p=1383
- S45. Key, fill and rim lighting, Creative Bloq: https://www.creativebloq.com/3d/how-to-use-key-fill-and-rim-lighting-in-3d-art
- S46. Secrets of digital portraits, 80.lv: https://80.lv/articles/secrets-of-digital-portraits

**Read, little of use here:** Polycount wiki FaceTopology and HairTechnique (http://wiki.polycount.com/wiki/FaceTopology, http://wiki.polycount.com/wiki/HairTechnique); Unity HDRP "Understand eyes"; 80.lv on the Mads Mikkelsen viking, the samurai, the Might & Magic dwarf, Ivailo Ivanov's portraits and eye rendering.

**Refused or empty:** docs.blender.org, developer.blender.org, www.blender.org, studio.blender.org, wiki.blender.org, polycount.com forums, ArtStation, Unreal 4.26 Digital Humans, Epic's MetaHuman eye page.
