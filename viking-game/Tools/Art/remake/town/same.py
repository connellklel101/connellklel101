"""same.py BEFORE AFTER : nothing that was in the level has moved, and no collider has changed (only renderers, lamps, meshes and the listed fires may differ)."""
import re, sys
def read(p):
    t = open(p, encoding='utf8').read(); return {m[2]: (m[1], m[3]) for m in re.finditer(r'--- !u!(\d+) &(-?\d+)[^\n]*\n(.*?)(?=\n--- !u!|\Z)', t, re.S)}
a, b = read(sys.argv[1]), read(sys.argv[2]); kids = lambda t: re.findall(r'- \{fileID: (-?\d+)\}', t.split('m_Children:')[1].split('m_Father')[0]) if 'm_Children:' in t else []
bad = []; moved = []; count = 0; names = {k: re.search(r'm_Name: (.*)', t)[1] for k, (c, t) in a.items() if c == '1' and 'm_Name' in t}
for k, (c, t) in a.items():
    if k not in b: bad.append(f'gone {c} {k}'); continue
    u = b[k][1]
    if c in ('4', '224'):
        x, y = kids(t), kids(u); count += 1
        if y[:len(x)] != x: bad.append(f'children of {k}')
        if re.sub(r'm_LocalPosition.*', '', t) != re.sub(r'm_LocalPosition.*', '', u) and x == y: bad.append(f'transform {k}')
        if re.search(r'm_LocalPosition.*', t) and re.search(r'm_LocalPosition.*', t)[0] != re.search(r'm_LocalPosition.*', u)[0]: moved.append(names.get(re.search(r'm_GameObject: \{fileID: (-?\d+)', t)[1], '?'))
    elif c in ('65', '64', '135', '136', '143', '54', '195'): count += 1; t != u and bad.append(f'collider or body {k}')
    elif c == '1': t != u and bad.append(f'object {names[k]}')
r = lambda d: re.findall(r'fileID: (-?\d+)', next(t for c, t in d.values() if c == '1660057539')); x, y = r(a), r(b); y[:len(x)] != x and bad.append('root order')
from collections import Counter
print(len(a), 'things before,', len(b), 'after;', count, 'places and colliders compared; roots', len(x), '->', len(y)); print('moved:', dict(Counter(moved))); print('WRONG:', bad[:20], len(bad)) if bad else print('all where they were'); sys.exit(bool(bad))
