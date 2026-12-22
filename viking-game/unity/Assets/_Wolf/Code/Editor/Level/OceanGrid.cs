using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Wolf.Session;

namespace Wolf.EditorTools
{
    internal static class OceanGrid
    {
        // One normalized surface for all three coast scales. Leave the ford and trough meshes alone.
        internal static void Fit(MeshFilter filter)
        {
            var size=filter.transform.lossyScale;
            if(Mathf.Min(size.x,size.z)<100) return;
            const string path=Surfaces.Dir+"/OceanGrid.asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh)
            {
                const int n=240;
                var points=new Vector3[(n+1)*(n+1)];
                var indices=new int[6*n*n];
                int i=0;
                for(int row=0;row<=n;row++)
                for(int col=0;col<=n;col++)
                {
                    int a=row*(n+1)+col,b=a+n+1;
                    points[a]=new Vector3((float)col/n-.5f,.5f,(float)row/n-.5f);
                    if(row==n || col==n)continue;
                    indices[i++]=a;indices[i++]=b;indices[i++]=a+1;
                    indices[i++]=a+1;indices[i++]=b;indices[i++]=b+1;
                }
                mesh=new Mesh {name="OceanGrid",vertices=points,triangles=indices};
                mesh.bounds=new Bounds(Vector3.up*.5f,new Vector3(1,3.2f,1));
                AssetDatabase.CreateAsset(mesh,path);
            }
            filter.sharedMesh=mesh;
        }

        public static void BuildBatch()
        {
            foreach(string level in new[]{SessionFlow.FirstLevel,SessionFlow.MonasteryLevel,SessionFlow.ShipLevel})
            {
                var scene=EditorSceneManager.OpenScene("Assets/_Wolf/Scenes/Levels/act1/"+level+".unity");
                var filter=System.Array.Find(Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include),
                    f=>f.name==(level==SessionFlow.FirstLevel?"Sea":"River") && f.GetComponent<Renderer>().sharedMaterial.shader.name=="Wolf/Current");
                if(!filter)throw new System.Exception("Missing sea in "+level);
                Fit(filter);
                if(filter.sharedMesh.vertexCount<50000)throw new System.Exception("Missing waves in "+level);
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene))throw new System.Exception(level);
                Debug.Log("[Court] Ocean surface in "+level);
            }
            AssetDatabase.SaveAssets();
        }
    }
}
