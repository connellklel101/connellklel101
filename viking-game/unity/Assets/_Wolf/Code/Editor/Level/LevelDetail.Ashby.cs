using UnityEngine;
using Wolf.Combat;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace Wolf.EditorTools
{
    internal sealed partial class LevelDetail
    {
        internal static void AshbyFire(ParticleSystem fire)
        {
            FireMotion(fire);
            if(fire.transform.position.y<3)return;
            var main=fire.main;
            main.startSizeX=new ParticleSystem.MinMaxCurve(.48f,.89f);
            main.startSizeY=new ParticleSystem.MinMaxCurve(.93f,1.63f);
            main.startSpeed=new ParticleSystem.MinMaxCurve(.84f,1.74f);
            main.startLifetime=new ParticleSystem.MinMaxCurve(.72f,1.52f);
        }

        void AshbyRidge()
        {
            Hills(new V(0,0,-32),76,97,false,.62f);
            var thatch=FieldArt.Surface("thatch_roof_angled",new Color(.56f,.46f,.36f),.18f);
            var charred=FieldArt.Surface("medieval_wood",new Color(.21f,.18f,.16f),.17f);
            var gravel=FieldArt.Surface("brown_mud_rocks_01",new Color(.54f,.53f,.47f),.63f);
            foreach(int s in Sides)
            {
                for(int i=0;i<155;i++)
                {
                    Tree(new V(s*R(18,46),0,R(-114,42)),R(4,13));
                    float x=R(-47,47);
                    if(i%3==0) Tree(new V(x,0,R(31,46)),R(6,12));
                    var p=new V(x,0,s*R(6.2f,7.48f));
                    if(Abs(x)>5)
                    {
                        Rock(p,R(.19f,.81f));
                        Tufts(p+V.up*.07f,11,.76f,.83f,true);
                    }
                    Tufts(new V(s*R(3.7f,16),0,R(-103,-9)),7,.66f,.27f);
                }
                V Bank(float x,float offset)=>new V(x,.009f,s*(6.71f+offset*(1.1f+.52f*Sin(x*.72f)+.31f*Cos(x*1.5f))));
                for(int x=-58;x<58;x++)
                {
                    if(s>0) land.Patch(gravel,Bank(x,0),Bank(x,1),Bank(x+1,1),Bank(x+1,0));
                    else land.Patch(gravel,Bank(x+1,0),Bank(x+1,1),Bank(x,1),Bank(x,0));
                    if(Abs(x)>8 && random.Next(3)==0) Rock(new V(x,.02f,R(-5,5)),R(.26f,.74f));
                }
                for(int i=0;i<6;i++)
                {
                    var p=new V(s*(5.5f+i*2.6f),0,12+R(-1,2));
                    Standard(p,red);
                    for(int k=0;k<6;k++)
                    {
                        var b=p+new V(R(-1,1),0,R(1,4));
                        c.Beam(bark,b,b+new V(.15f,2.76f,.24f),.053f);
                        c.Tube(iron,b+new V(.15f,2.76f,.24f),b+new V(.17f,3.1f,.27f),.076f,.002f,5);
                    }
                }
                for(int i=0;i<4;i++)
                {
                    var p=new V(s*14,0,-15-i*6.9f);
                    Cask(p-V.right*s*2.97f,.92f);
                }
            }
            for(int i=0;i<4;i++)
            {
                if(i==2)continue; // The damaged byre includes its own gables and rafters.
                var p=new V(i%2==0?-13:12,0,-77+i*5);
                Gable(p+V.up*2.9f,7,2.42f,6);
                foreach(int s in Sides)
                {
                    c.Box(thatch,p+new V(s*1.75f,4.16f,0),new V(4.81f,.27f,6.74f),Quaternion.Euler(0,0,-s*35));
                    c.Box(bark,p+new V(3.53f*s,1.45f,0),.12f,2.9f,1.27f);
                    for(int j=-3;j<=3;j++) c.Box(timber,p+new V(j,1.47f,s*3.04f),.11f,2.94f,.12f);
                }
            }
            Logs(new V(-7,0,-28));
            Standard(new V(-10,0,-29),blue);
            Standard(new V(6,0,-45),red);
            foreach(var p in new[]{new V(-11,4.05f,-67),new V(-6,0,-21),new V(-7,0,-32),new V(7,0,-23),new V(-5,0,14)})
            {
                if(p.y==0)
                {
                    for(int i=0;i<15;i++) Rock(p+new V(.77f*Cos(.419f*i),0,.77f*Sin(.419f*i)),.22f);
                    for(int k=0;k<5;k++) c.Box(charred,p+V.up*(.1f+.068f*k),new V(1,.14f,.18f),Quaternion.Euler(0,67*k,0));
                }
                AshbyFire(Flame(p+V.up*.28f,1.18f,.75f,p.y>0?2.64f:.93f));
                Drift("Smoke",p+V.up*.94f,new V(.82f,.55f,.63f),new Color(.29f,.28f,.26f,.29f),new Color(.53f,.51f,.51f,0),7,6,.57f,3.4f,1.14f,.51f);
                HaldwickBuilder.Fire("Firelight",plants,p+V.up*.78f,8,7);
            }
            Drift("River haze",new V(0,.34f,3),new V(55,3,1),new Color(.71f,.78f,.79f,.092f),new Color(.76f,.78f,.82f,0),6,8,1.24f,3,.054f,.48f);
            HouseFinish.FieldCamp(GameObject.Find("Ashby Ridge").transform,Object.FindAnyObjectByType<Wolf.Combat.AshbyRidge>());
        }
    }
}
