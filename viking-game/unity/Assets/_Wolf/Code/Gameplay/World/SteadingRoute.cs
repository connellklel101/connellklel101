using System.Collections.Generic;
using UnityEngine;

namespace Wolf.World
{
    // Fixed walls from YuleBuilder. Only the player and the destination move,
    // so compute the shortest distances between visible corners once per season.
    internal sealed class SteadingRoute
    {
        readonly List<Rect> walls=new();
        readonly List<Vector2> corners=new();
        readonly float[,] distance;

        public SteadingRoute(bool spring)
        {
            void Wall(float x,float z,float w,float d)=>walls.Add(new Rect(x,z,w,d));
            void Corner(float x,float z)=>corners.Add(new Vector2(x,z));
            Wall(-22.45f,6.55f,2.9f,2.9f); // forge
            foreach(int side in new[]{-1,1})
            {
                Corner(-21+side*1.8f,6.2f);
                Corner(-21+side*1.8f,9.8f);
            }
            Wall(-6.6f,44.4f,13.2f,1.2f);
            Wall(-1.15f,13.6f,2.3f,20.8f); // long hearth
            Wall(-3.46f,39,6.92f,2);
            Wall(-4.24f,16.46f,2.74f,1.08f); // knife target
            Corner(-1.31f,16);
            Corner(-1.31f,18);
            foreach(int side in new[]{-1,1})
            {
                Wall(side*6-.6f,0,1.2f,45);
                Wall(side*4.25f-2.35f,-.6f,4.7f,1.2f);
                Wall(side*16-12.7f,-14.7f,25.4f,1.4f);
                Corner(side*7.1f,46);
                Corner(side*7.1f,-1.4f);
                Corner(side*1.5f,-1.4f);
                Corner(side*1.5f,1.4f);
                Corner(side*1.36f,13);
                Corner(side*1.36f,35);
                for(int z=14;z<=35;z+=7)
                {
                    Wall(side*4.55f-.8f,z-2.4f,1.6f,4.8f);
                    Corner(side*3.58f,z-2.65f);
                    Corner(side*3.58f,z+2.65f);
                }
                Corner(side*3.83f,38.4f);
                Corner(side*3.83f,41.6f);
                foreach(float z in new[]{-15.5f,-12.5f})
                {
                    Corner(side*2.5f,z);
                    Corner(side*29.5f,z);
                }
            }
            if(spring)
            {
                // The holding pen opens to the south after the rescue.
                Wall(24.45f,-18.55f,11.1f,1.1f);
                foreach(int side in new[]{-1,1})
                {
                    Wall(30+side*5-.55f,-26.55f,1.1f,9.1f);
                    Wall(30+side*3-2.55f,-26.55f,5.1f,1.1f);
                    Corner(30+side*6.25f,-16.6f);
                    Corner(30+side*6.25f,-27.4f);
                }
                Corner(30,-27.4f);
                Corner(30,-24.5f);
            }
            int n=corners.Count;
            distance=new float[n,n];
            for(int i=0;i<n;i++)
                for(int j=0;j<i;j++)
                    distance[i,j]=distance[j,i]=Leg(corners[i],corners[j]);
            for(int k=0;k<n;k++)
                for(int i=0;i<n;i++)
                    for(int j=0;j<n;j++)
                        distance[i,j]=Mathf.Min(distance[i,j],distance[i,k]+distance[k,j]);
        }

        float Leg(Vector2 a,Vector2 b)
        {
            var mid=(a+b)*.5f;
            var half=(b-a)*.5f;
            float x=Mathf.Abs(half.x),z=Mathf.Abs(half.y);
            // Separating axes for a line segment and an axis-aligned rectangle.
            foreach(var wall in walls)
            {
                var delta=mid-wall.center;
                var r=wall.size*.5f;
                if(Mathf.Abs(delta.x)>x+r.x || Mathf.Abs(delta.y)>z+r.y) continue;
                if(Mathf.Abs(delta.x*half.y-delta.y*half.x)<=r.x*z+r.y*x)return float.PositiveInfinity;
            }
            return Vector2.Distance(a,b);
        }

        public Vector3 Clear(Vector3 point)
        {
            var p=new Vector2(point.x,point.z);
            foreach(var wall in walls)
            {
                if(!wall.Contains(p))continue;
                var offset=p-wall.center;
                var r=wall.size*.5f;
                if(r.x-Mathf.Abs(offset.x)<r.y-Mathf.Abs(offset.y))
                    p.x=wall.center.x+Mathf.Sign(offset.x)*(r.x+.1f);
                else p.y=wall.center.y+Mathf.Sign(offset.y)*(r.y+.1f);
            }
            // Two clearances can overlap at the ends of a wall. A nearest
            // approach corner keeps the pin out of that narrow pocket.
            if(float.IsInfinity(Leg(p,p)))
            {
                float nearest=float.PositiveInfinity;
                var origin=p;
                foreach(var c in corners)
                {
                    float d=(c-origin).sqrMagnitude;
                    if(d>=nearest)continue;
                    nearest=d;
                    p=c;
                }
            }
            return new Vector3(p.x,0,p.y);
        }

        public Vector3 Next(Vector3 player,Vector3 goal,out float metres)
        {
            var from=Clear(player);
            var to=Clear(goal);
            var a=new Vector2(from.x,from.z);
            var b=new Vector2(to.x,to.z);
            metres=Vector2.Distance(a,b);
            if(!float.IsInfinity(Leg(a,b)))return goal;
            int n=corners.Count;
            System.Span<float> last=stackalloc float[n];
            for(int j=0;j<n;j++)last[j]=Leg(corners[j],b);
            float best=float.PositiveInfinity;
            var next=goal;
            for(int i=0;i<n;i++)
            {
                var c=corners[i];
                float first=Leg(a,c);
                if(first<.001f || first>=best) continue;
                for(int j=0;j<n;j++)
                {
                    float length=first+distance[i,j]+last[j];
                    if(length>=best)continue;
                    best=length;
                    next=new Vector3(c.x,0,c.y);
                }
            }
            if(!float.IsInfinity(best))metres=best;
            return next;
        }
    }
}
