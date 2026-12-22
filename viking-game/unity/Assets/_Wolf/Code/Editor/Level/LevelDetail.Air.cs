using UnityEngine;
using UnityEditor;
using V=UnityEngine.Vector3;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        internal static ParticleSystem Drift(string name,V p,V size,Color a,Color b,float rate,float life,float radius,float scale,float speed,float wind,Transform parent=null)
        {
            string path=Surfaces.Dir+"/Drift.mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat)
            {
                mat=new Material(Shader.Find("Wolf/Drift"));
                AssetDatabase.CreateAsset(mat,path);
            }
            var t=SandboxKit.Group(name,parent);
            t.localPosition=p;
            t.localRotation=Quaternion.Euler(speed>0 ? -90:90,0,0);
            var ps=t.gameObject.AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;
            main.startLifetime=life;
            main.startSpeed=new ParticleSystem.MinMaxCurve(Mathf.Abs(speed)*.6f,Mathf.Abs(speed)*1.4f);
            main.startSize=new ParticleSystem.MinMaxCurve(.62f*radius,radius);
            main.maxParticles=Mathf.CeilToInt(rate*life)+20;
            main.prewarm=true;
            var shape=ps.shape;
            shape.shapeType=ParticleSystemShapeType.Box;
            shape.scale=size;
            var emission=ps.emission;
            emission.rateOverTime=rate;
            var movement=ps.velocityOverLifetime;
            movement.enabled=true;
            movement.space=ParticleSystemSimulationSpace.World;
            movement.x=wind;
            var color=ps.colorOverLifetime;
            color.enabled=true;
            var g=new Gradient();
            g.SetKeys(new[]{new GradientColorKey(a,0),new GradientColorKey(b,.84f)},
                new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(a.a,.12f),new GradientAlphaKey(b.a,.58f),new GradientAlphaKey(0,1)});
            color.color=g;
            var s=ps.sizeOverLifetime;
            s.enabled=true;
            s.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,scale));
            var renderer=t.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial=mat;
            if(name=="Flurries") renderer.maxParticleSize=.014f;
            return ps;
        }

        internal static void SmithGround()
        {
            var apron=new Carving();
            var dirt=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"brown_mud_rocks_01_8A8778_63.mat");
            var ash=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"mossy_rock_544F47_11.mat");
            var slab=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"mossy_rock_57544F_24.mat");
            var chips=AssetDatabase.LoadAssetAtPath<Material>(FieldArt.Folder+"medieval_wood_C79C75_24.mat");
            var random=new System.Random(429);
            float R(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
            var centre=new V(-21.15f,.009f,6.45f);
            V Edge(int i)
            {
                float a=i*Mathf.PI/48;
                float wear=1+.063f*Mathf.Cos(3*a)+.043f*Mathf.Sin(7*a)+R(-.024f,.024f);
                return centre+new V(3.4f*Mathf.Sin(a),0,3.68f*Mathf.Cos(a))*wear;
            }
            V first=Edge(0),last=first;
            for(int i=1;i<=96;i++)
            {
                var next=i==96?first:Edge(i);
                apron.Patch(dirt,centre,last,next);
                var edge=(last+next)*.5f;
                apron.Tube(dirt,edge-V.up*.011f,edge+V.up*R(.003f,.014f),R(.13f,.29f),.088f,7,.72f);
                last=next;
            }
            for(int row=0;row<5;row++)
                for(int col=0;col<4;col++)
                {
                    var foot=new V(-21.93f+col*.6f+R(-.055f,.055f),.002f,5.96f+row*.23f+R(-.016f,.016f));
                    apron.Tube(col%2==0?ash:slab,foot,foot+V.up*R(.024f,.047f),.322f,.285f,7,.41f);
                }
            for(int i=0;i<295;i++)
            {
                var p=V.Lerp(centre,Edge(i),R(.15f,1));
                float s=R(.009f,.06f);
                if(p.z<5.5f && p.x<-20.4f) apron.Beam(chips,p,p+new V(R(-.15f,.15f),.01f,R(-.086f,.086f)),s*.49f);
                else apron.Tube(ash,p,p+V.up*s*.65f,s,s*.59f,5,.73f);
            }
            apron.Save("SmithGround");
            Drift("Forge smoke",new V(-21,1.66f,8),new V(.48f,.49f,.12f),
                new Color(.18f,.16f,.15f,.14f),new Color(.34f,.31f,.29f,.061f),7,4.2f,.46f,2.12f,1.11f,.025f);
        }

        internal static void FireMotion(ParticleSystem fire)
        {
            const string path=Surfaces.Dir+"/Hearth.mat";
            var flame=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!flame)
            {
                flame=new Material(Shader.Find("Wolf/Hearth"));
                AssetDatabase.CreateAsset(flame,path);
            }
            var renderer=fire.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial=flame;
            var main=fire.main;
            main.startSize3D=true;
            main.startSizeX=new ParticleSystem.MinMaxCurve(.24f,.49f);
            main.startSizeY=new ParticleSystem.MinMaxCurve(.48f,.86f);
            main.startSpeed=new ParticleSystem.MinMaxCurve(.32f,.96f);
            main.startLifetime=new ParticleSystem.MinMaxCurve(.46f,.91f);
            var noise=fire.noise;
            noise.enabled=true;
            noise.strength=.195f;
            noise.frequency=1.8f;
            noise.scrollSpeed=.42f;
            noise.quality=ParticleSystemNoiseQuality.Medium;
        }

        internal static void HallHearth(ParticleSystem fire,bool longFire=false)
        {
            FireMotion(fire);
            if(longFire)
            {
                foreach(var log in GameObject.Find("Longhouse").GetComponentsInChildren<MeshRenderer>())
                    if(log.name=="Log") log.enabled=false;
            }
            else GameObject.Find("Embers").GetComponent<MeshRenderer>().enabled=false;
            int pieces=longFire?96:36;
            float centre=fire.transform.position.z;
            float lift=longFire?.04f:0;

            var charred=FieldArt.Surface("knotted_pine_bark",new Color(.24f,.17f,.13f),.13f);
            var ash=FieldArt.Surface("mossy_rock",new Color(.33f,.31f,.28f),.11f);
            var coal=AssetDatabase.LoadAssetAtPath<Material>(SandboxKit.MaterialDir+"/M_Coals.mat");
            var bed=new Carving();
            var random=new System.Random(867);
            float Pick(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
            for(int j=0;j<pieces;j++)
            {
                float z=centre+(j-(pieces-1)*.5f)*.2f;
                foreach(int side in Sides)
                {
                    var rim=new V(side*.585f,.19f+lift,z);
                    bed.Tube(ash,rim,rim+V.up*Pick(.15f,.24f),.137f,.102f,7,1.16f);
                }
                for(int k=0;k<9;k++)
                {
                    var p=new V(Pick(-.445f,.445f),.24f+lift,z+Pick(-.085f,.085f));
                    bed.Tube(k%3==0?coal:charred,p,p+V.up*Pick(.046f,.121f),.093f,.063f,6);
                }
                if(j%2!=0) continue;
                float lean=Pick(-.17f,.17f);
                var a=new V(-.45f,.341f+lift,z-lean);
                var b=new V(.46f,Pick(.356f,.45f)+lift,z+lean);
                bed.Tube(charred,a,b,.095f,.079f,10);
                bed.Tube(coal,a+new V(.09f,.071f,0),b+new V(-.23f,.07f,0),.022f,.011f,5);
            }
            foreach(int end in Sides)
                for(int i=-2;i<=2;i++)
                {
                    var p=new V(i*.22f,.19f+lift,centre+end*(pieces*.1f+.17f));
                    bed.Tube(ash,p,p+V.up*Pick(.16f,.22f),.15f,.115f,7);
                }
            bed.Save(longFire?"LongFire":"AshAndOak");
            Drift("Woodsmoke",new V(0,.86f,centre),new V(.33f,pieces*.2f-.4f,.14f),
                new Color(.28f,.24f,.21f,.077f),new Color(.35f,.31f,.28f,.033f),longFire?32:14,3,.54f,3.2f,.91f,.16f);
        }

        internal static void RoofSmoke(Transform parent,V point) =>
            Drift("Roof smoke",point,new V(1.92f,1.5f,.25f),new Color(.074f,.054f,.049f,.41f),
                new Color(.25f,.23f,.22f,.04f),9,5.4f,1.44f,3.3f,1.68f,.69f,parent);

        internal static ParticleSystem Flame(V p,float width,float length,float height,Transform parent=null)
        {
            V area=new V(width,length,.12f);
            float rate=Mathf.Max(18,width*length*59);
            var fire=Drift("Fire",p,area,new Color(1,.86f,.25f),new Color(1,.164f,.018f,.81f),rate,.76f,height*.57f,.14f,height*1.31f,.076f,parent);
            Drift("Cinders",p,area,new Color(1,.82f,.22f),new Color(1,.34f,.024f,.95f),rate*.088f,1.9f,.049f,.45f,1.65f,.28f,parent);
            return fire;
        }

        void Snowfall(V p,float width,float length)
        {
            Drift("Flurries",p,new V(width,length,1),new Color(.9f,.96f,1,.81f),new Color(.83f,.88f,1,.84f),
                width*length*.43f,9,.069f,.71f,-1.77f,.72f);
        }

        void LaneEdges(float center,float start,float end,float width,bool winter)
        {
            foreach(int side in Sides)
                for(float z=start;z<end;z+=.45f)
                {
                    float x=center+side*(width+.25f*Mathf.Sin(z*.62f)+R(-.18f,.13f));
                    V p=new V(x,.004f,z);
                    if(!winter && R(0,1)<.64f)
                        FieldArt.Place("Grass"+random.Next(3),plants,p,R(0,360),R(.75f,1.84f));
                    if(Mathf.Repeat(z,3)<.8f) Verge(p,2,.34f,.19f,winter);
                    for(int j=0;j<1;j++)
                    {
                        V q=p+new V(-side*R(.14f,1.33f),.014f,R(-.33f,.33f));
                        float radius=R(.019f,.051f);
                        if(!winter) land.Tube(granite,q,q+V.up*.026f,radius,.033f,6);
                    }
                }
        }

        void Gable(V p,float width,float height,float depth)
        {
            foreach(int side in Sides)
            {
                V apex=p+new V(0,height,side*depth*.5f);
                for(int i=0;i<17;i++)
                    c.Box(timber,apex-V.up*(height*(i+.5f)/17),width*(i+1)/17,height/16,.14f);
                foreach(int s in Sides)
                    c.Beam(bark,apex+V.forward*.088f*side,apex+new V(s*width*.52f,-height,side*.088f),.18f);
            }
        }
    }
}
