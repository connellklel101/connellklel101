"""Checks the ship's exported meshes. blender -b -P ship_check.py : finite points, slots, stray pieces far off, pieces inside out."""
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ship_lib import *; import bmesh
from mathutils import Vector
WANT = {'Clinker': ['Oak', 'Pale', 'Amber', 'Dark', 'Iron', 'Stern'], 'HullDeck': ['Oak', 'Pale', 'Amber', 'Dark', 'Iron', 'Rope'], 'WolfStem': ['Oak', 'Tar', 'Brass', 'Carved'], 'Spar': ['Wood', 'Bark', 'Iron', 'Rope', 'Brass'], 'Passage': ['Russet', 'Cream', 'Hide', 'Twine'], 'Sweep': ['Ash', 'Hide', 'Iron'], 'SeaShield': ['Shield']}
tot = {}
for n, slots in WANT.items():
    clear(); bpy.ops.wm.obj_import(filepath=FINAL+n+'.obj', forward_axis='NEGATIVE_Z', up_axis='Y'); o = bpy.context.selected_objects[0]; o.data.transform(o.matrix_world); me = o.data; order = []
    for l in open(FINAL+n+'.obj'):
        if l.startswith('usemtl'): m = l.split()[1].strip(); order += [m] if m not in order else []
    co = np.array([v.co for v in me.vertices]); tot[n] = sum(len(p.vertices)-2 for p in me.polygons); bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    # each separate piece that is closed, or nearly, must hold a positive volume: a negative one is inside out
    out = {}; seen = set(); bm.faces.ensure_lookup_table()
    for f0 in bm.faces:
        if f0.index in seen: continue
        st = [f0]; seen.add(f0.index); fs = []
        while st:
            f = st.pop(); fs.append(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g.index not in seen: seen.add(g.index); st.append(g)
        ed = {e for f in fs for e in f.edges}; opened = sum(e.is_boundary for e in ed)/len(ed)
        c = sum((f.calc_center_median() for f in fs), Vector())/len(fs); vol = sum((f.calc_center_median()-c).dot(f.normal)*f.calc_area() for f in fs); k = me.materials[fs[0].material_index].name
        r = out.setdefault(k, [0, 0]); r[0] += 1; r[1] += vol < 0; 
        if vol < 0 and len(fs) > 6 and r[1] < 3: print('  INSIDE OUT?', n, k, len(fs), 'open', round(opened, 2), c.to_tuple(2))
    twist = sum(1 for e in bm.edges if len(e.link_faces) == 2 and not e.is_contiguous)
    print('CHECK', n, tot[n], 'slots', order == slots or order, 'box', co.min(0).round(2), co.max(0).round(2), 'degenerate', sum(p.area < 1e-9 for p in me.polygons), 'open edges', sum(e.is_boundary for e in bm.edges), 'pieces, inside out', out, 'twisted edges', twist); assert order == slots
print('CHECK hull+prow', tot['Clinker']+tot['WolfStem'], 'deck', tot['HullDeck'], 'all', sum(tot.values())); assert tot['Clinker']+tot['WolfStem'] <= 120000
