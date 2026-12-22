using UnityEngine;
using V = UnityEngine.Vector3;

namespace Wolf.World
{
    internal static class HallCraft
    {
        internal static Transform Wood(Transform parent,Material mat,string name,V at,V size,bool solid=false)
        {
            var part=GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name=name;
            part.transform.SetParent(parent,false);
            part.transform.localPosition=at;
            part.transform.localScale=size;
            part.GetComponent<MeshRenderer>().sharedMaterial=mat;
            part.GetComponent<BoxCollider>().enabled=solid;
            return part.transform;
        }

        internal static Transform Chamber(Transform site,Material oak,Material dark,string name,V at,float yaw,float depth,float door=0)
        {
            var room=new GameObject(name).transform;
            room.SetParent(site,false);
            room.SetPositionAndRotation(at,Quaternion.Euler(0,yaw,0));
            float z=depth*.5f;
            Wood(room,oak,"Plank floor",new V(0,-.032f,0),new V(5.64f,.1f,depth),true);
            Wood(room,dark,"Back",new V(0,1.56f,z),new V(5.8f,3.12f,.18f),true);
            Wood(room,dark,"Ceiling",new V(0,3.16f,0),new V(6.02f,.17f,depth+.28f),true);
            Wood(room,oak,"Lintel",new V(0,2.68f,-z),new V(5.8f,.91f,.23f),true);
            foreach(int side in new[]{-1,1})
            {
                Wood(room,dark,"Side",new V(side*2.83f,1.56f,0),new V(.17f,3.12f,depth),true);
                Wood(room,oak,"Front",new V(side*1.93f+door*.5f,1.12f,-z),new V(1.94f-side*door,2.24f,.18f),true);
                Wood(room,dark,"Jamb",new V(side*.97f+door,1.14f,-z),new V(.18f,2.28f,.29f),true);
                for(float d=-z;d<=z;d+=1.45f)
                    Wood(room,oak,"Rib",new V(side*2.71f,1.55f,d),new V(.19f,3.1f,.19f));
                for(int k=0;k<4;k++)
                    Wood(room,oak,"Shelf",new V(side*2.49f,.45f+k*.42f,.3f),new V(.52f,.08f,depth*.58f),true);
                Wood(room,oak,"Gable",new V(side*1.46f,3.68f,0),new V(3.29f,.18f,depth+.64f)).localRotation=Quaternion.Euler(0,0,-side*19);
            }
            var lamp=new GameObject("Lamplight").AddComponent<Light>();
            lamp.transform.SetParent(room,false);
            lamp.transform.localPosition=new V(-1,2.27f,.35f);
            lamp.color=new Color(1,.63f,.31f);
            lamp.intensity=8;
            lamp.range=5;
            return room;
        }
    }
}
