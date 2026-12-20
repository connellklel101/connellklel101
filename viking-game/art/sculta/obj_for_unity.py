"""Rewrite a Sculta OBJ for Unity: Unity's OBJ importer makes one mesh of all `o` objects, but a child per `g` group.
Each `o name` becomes `g name` + `usemtl name`, so every part is its own child, named for the part.
Usage: python -I obj_for_unity.py IN.obj OUT.obj"""
import sys

def convert(lines):
    out = []
    for line in lines:
        if line.startswith('o '):
            out += ['g ' + line[2:], 'usemtl ' + line[2:]]
        else:
            out.append(line)
    return out

if __name__ == '__main__':
    assert convert(['o a', 'v 0 0 0']) == ['g a', 'usemtl a', 'v 0 0 0']
    src, dst = sys.argv[1], sys.argv[2]
    with open(src, encoding='utf-8') as f:
        lines = f.read().splitlines()
    with open(dst, 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(convert(lines)) + '\n')
