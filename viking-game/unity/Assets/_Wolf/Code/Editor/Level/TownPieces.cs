using System.Collections.Generic;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>The separate pieces (a box, a beam, a cask) of a mesh that was merged from many.</summary>
    static class TownPieces
    {
        public struct Piece { public int Sub, Tris; public Bounds Box; }

        /// <summary>Which piece each triangle belongs to, submesh by submesh in the mesh's own order.</summary>
        public static List<Piece> Of(Mesh mesh, out int[][] owner)
        {
            var at = mesh.vertices;
            var pieces = new List<Piece>();
            owner = new int[mesh.subMeshCount][];
            var root = new int[at.Length];
            int Root(int i)
            {
                while (root[i] != i) i = root[i] = root[root[i]];
                return i;
            }
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                var tri = mesh.GetTriangles(s);
                for (int i = 0; i < root.Length; i++) root[i] = i;
                var first = new Dictionary<Vector3, int>();
                for (int i = 0; i < tri.Length; i++)
                {
                    int v = tri[i], r = Root(v);
                    if (first.TryGetValue(at[v], out int w)) root[r] = Root(w); else first[at[v]] = v;
                    if (i % 3 > 0) root[Root(v)] = Root(tri[i - 1]);
                }
                var ids = new Dictionary<int, int>();
                owner[s] = new int[tri.Length / 3];
                for (int i = 0; i < tri.Length; i += 3)
                {
                    int r = Root(tri[i]);
                    if (!ids.TryGetValue(r, out int id))
                    {
                        ids[r] = id = pieces.Count;
                        pieces.Add(new Piece { Sub = s, Box = new Bounds(at[tri[i]], Vector3.zero) });
                    }
                    var p = pieces[id];
                    p.Tris++;
                    for (int k = 0; k < 3; k++) p.Box.Encapsulate(at[tri[i + k]]);
                    pieces[id] = p;
                    owner[s][i / 3] = id;
                }
            }
            return pieces;
        }
    }
}
