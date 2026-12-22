using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Wolf.EditorTools
{
    /// <summary>The trees carry every detail level in one mesh, numbered in uv2.x (ArtSource/trees.py): sorted here into mesh
    /// LODs, which placed trees use without a change to any scene.</summary>
    class TreeImport : AssetPostprocessor
    {
        public override uint GetVersion() => 3;

        void OnPostprocessModel(GameObject model)
        {
            if (!assetPath.StartsWith(FieldArt.Folder)) return;
            foreach (var filter in model.GetComponentsInChildren<MeshFilter>())
            {
                var mesh = filter.sharedMesh;
                var kinds = mesh.uv2;
                if (kinds.Length == 0 || mesh.colors32.Length == 0 || kinds.Max(k => k.x) < 1) continue;
                int levels = Mathf.RoundToInt(kinds.Max(k => k.x)) + 1;
                var ranges = new List<MeshLodRange>[mesh.subMeshCount];
                var sorted = new int[mesh.subMeshCount][];
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var parts = Enumerable.Range(0, levels).Select(_ => new List<int>()).ToArray();
                    var old = mesh.GetTriangles(s);
                    for (int i = 0; i < old.Length; i += 3)
                        for (int k = 0; k < 3; k++) parts[Mathf.RoundToInt(kinds[old[i]].x)].Add(old[i + k]);
                    ranges[s] = new();
                    uint at = 0;
                    foreach (var part in parts) { ranges[s].Add(new MeshLodRange(at, (uint)part.Count)); at += (uint)part.Count; }
                    sorted[s] = parts.SelectMany(p => p).ToArray();
                }
                for (int s = 0; s < sorted.Length; s++) mesh.SetTriangles(sorted[s], s, false);
                mesh.lodCount = levels;
                for (int s = 0; s < sorted.Length; s++) mesh.SetLods(ranges[s], s);
                // The next level when the tree fills .37 of the view's height, then .11, then .033.
                mesh.lodSelectionCurve = new Mesh.LodSelectionCurve(.57f, .18f);
            }
        }
    }
}
