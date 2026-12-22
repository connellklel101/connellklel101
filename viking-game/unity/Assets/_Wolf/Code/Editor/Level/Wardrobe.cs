using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using F=Wolf.EditorTools.PlaceholderFigures;

namespace Wolf.EditorTools
{
    internal static partial class Wardrobe
    {
        public static bool Armoured(Transform root,Material dye,float scale)
        {
            string role=root.name=="Visual"?root.parent.name:root.name;
            if(role=="Eydis")
            {
                CastModels.AddEydis(root,scale);
                return true;
            }
            bool ranks=role=="Fyrd" || role=="Dane" || role=="Ulfr";
            bool helm=ranks || role is "Waldric" or "Vigil guard" or "Cynewald’s knife" || role.StartsWith("Raider_") || role.StartsWith("Watchman") ||
                role=="Bjarki" || role=="Grim" || role=="Beornoth" || role=="Saxon guard" || role=="Fyrdman" || role=="FyrdmanSpear" || role=="Warrior" || role=="Witness";
            bool grey=role=="Asgeir" || role=="Sigtrygg" || role=="GreyJarl";
            if(!helm && !grey && role!="Hrolf" && role!="Father" && role!="Eadwulf" && role!="Oarsman" && role!="Slinger") return false;
            SandboxKit.AddUlfr(root);
            var pose=root.GetComponentInChildren<Wolf.Player.UlfrPose>();
            pose.Companion=true;
            pose.InRanks=ranks;
            int style=Mathf.Abs(Mathf.RoundToInt(root.position.x*7+root.position.z*3)+role.Length)%4;
            pose.transform.localScale=Vector3.Scale(pose.transform.localScale,new V(.955f+.035f*style,1,.97f+.025f*style))*scale;
            var body=pose.GetComponentInChildren<SkinnedMeshRenderer>();
            string path=Surfaces.Dir+"/Wool"+style+".mat";
            var wool=UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!wool)
            {
                wool=new Material(body.sharedMaterial);
                UnityEditor.AssetDatabase.CreateAsset(wool,path);
            }
            wool.SetFloat("_Smoothness",.44f);
            wool.SetColor("_BaseColor",style switch
            {
                0=>new Color(.6f,.72f,.87f),1=>new Color(.87f,.73f,.56f),
                2=>new Color(.64f,.72f,.61f),_=>Color.white
            });
            UnityEditor.EditorUtility.SetDirty(wool);
            body.sharedMaterial=wool;
            if(role is "Sigtrygg" or "GreyJarl" or "Bjarki" or "Asgeir" or "Hrolf" or "Grim" or "Beornoth" or "Eadwulf" or "Father")
                CastModels.Fit(pose,role);
            else if(role!="Ulfr") CastModels.Rank(pose,role,root.GetSiblingIndex());
            if(!helm && !grey && role!="Hrolf") return true;
            bool noble=grey || role=="Waldric" || role=="Bjarki" || role=="Beornoth";
            var armor=new Carving();
            var iron=FieldArt.Surface("shield_iron",new Color(.76f,.81f,.86f),.45f,false,false);
            iron.SetTextureScale("_BaseMap",V.one*3);
            iron.SetFloat("_Metallic",.61f);
            var bronze=FieldArt.Surface("shield_iron",new Color(.99f,.70f,.36f),.41f,false,false);
            bronze.SetFloat("_Metallic",.69f);
            var band=noble?bronze:iron;
            var chin=FieldArt.Surface("brown_leather",new Color(.56f,.42f,.33f),.27f);
            // The imported head is just under 19 cm across. Clear the hair knot at the crown.
            V Rim(float a,float t)
            {
                float r=Cos(t*PI*.5f);
                return new V(.111f*r*Sin(a),1.716f+.152f*Sin(t*PI*.5f),.012f+.022f*t+.145f*r*Cos(a));
            }
            armor.Surface(iron,48,15,(a,t)=>Rim(PI*.5f-a,t));
            var brow=V.up*1.712f+V.forward*.012f;
            armor.Tube(band,brow,brow+V.up*.024f,.115f,.114f,48,1.31f);
            for(int i=0;i<6;i++)
            {
                float a=i*PI/3;
                for(int k=0;k<14;k++)
                    armor.Beam(band,Rim(a,k/14f),Rim(a,(k+1)/14f),.009f);
            }
            for(int i=0;i<24;i++)
            {
                float a=i*PI/12;
                armor.Oval(noble?iron:bronze,brow+new V(.115f*Sin(a),.012f,.151f*Cos(a)),.0046f,.0046f,.0046f,8);
            }
            armor.Oval(band,Rim(0,1),.021f,.009f,.023f);
            if(!grey)
                armor.Beam(iron,new V(0,1.723f,.162f),new V(0,1.645f,.171f),.017f,.007f);
            for(int s=-1;s<=1;s+=2)
            {
                var cheek=new V(.103f*s,1.705f,.058f);
                var lower=new V(.076f*s,1.603f,.087f);
                armor.Beam(chin,cheek,lower,.012f,.036f);
                armor.Oval(band,cheek,.011f,.012f,.012f);
                armor.Oval(bronze,lower,.009f,.013f,.013f);
            }
            string id="Helm_"+(grey?"silver":noble?"bronze":"iron");
            armor.Save(id,root);
            pose.Headgear=root.Find(id);
            pose.Headgear.localPosition=V.up*.012f*scale;
            pose.Headgear.localScale=Vector3.Scale(new V(.955f+.035f*style,1,.97f+.025f*style),V.one*scale);
            return true;
        }

        public static void Dress(Transform root, Material coat, float scale)
        {
            var c=new Carving();
            var name=root.name=="Visual" ? root.parent.name:root.name;
            bool monk=name.StartsWith("Brother");
            bool braids=name=="Eydis" || name=="Gytha" || name=="Leofrun";
            bool grey=name=="Asgeir" || name=="Sigtrygg" || name=="GreyJarl" || name=="Cenwulf" || name.Contains("Bishop") || name=="Thorvald";
            bool helm=name.StartsWith("Raider") || name=="Fyrd" || name=="Dane" || name=="Bjarki" || name=="Saxon guard";
            bool beard=!braids && scale>.91f && name!="Ulfr" && name!="Saxon boy";
            var hair=grey ? SandboxKit.Mat("M_PewterHair",new Color(.38f,.37f,.35f),.21f):
                name=="Eydis" ? SandboxKit.Mat("M_AuburnHair",new Color(.43f,.206f,.098f),.24f):
                name=="Leofrun" || name=="Godric_Scop" ? SandboxKit.Mat("M_FlaxHair",new Color(.59f,.408f,.224f),.23f):
                monk || name=="Osric" ? SandboxKit.Mat("M_UmberHair",new Color(.122f,.078f,.053f),.21f):
                SandboxKit.Mat("M_HazelHair",new Color(.248f,.13f,.074f),.22f);
            var leather=FieldArt.Surface("brown_leather",new Color(.55f,.4f,.34f),.32f);
            var gold=F.Gold;
            var iron=PropModels.Iron;
            var trim=FieldArt.Surface("poly_wool_herringbone",monk?new Color(.34f,.26f,.206f):
                coat==F.Watch || coat==F.Raider ? new Color(.44f,.16f,.13f):new Color(.16f,.23f,.28f),.19f);
            var skin=FieldArt.Surface("complexion",grey?new Color(.86f,.84f,.81f):new Color(.91f,.9f,.89f),.25f,false,false);
            skin.SetTextureScale("_BaseMap",Vector2.one*2.5f);
            skin.SetFloat("_BumpScale",.48f);
            var fabric=FieldArt.Surface("poly_wool_herringbone",Color.Lerp(coat.GetColor("_BaseColor"),Color.white,.12f),.21f);
            Portrait(c,skin,hair,braids,beard,monk,grey);
            var trousers=F.Raider;
            void Ring(Material m,float y,float h,float a,float b,float depth=.72f) =>
                c.Tube(m,new V(0,y,0),new V(0,y+h,0),a,b,36,depth);
            c.Surface(fabric,64,24,(a,t)=>{
                float waist=Abs(t-.42f);
                float width=.207f+.215f*waist-.105f*Pow(t,12);
                float fold=(.008f+.009f*waist)*Sin(11*a+t*.89f)+.004f*Cos(17*a+3*t);
                return new V((width+fold)*Cos(a),.652f+t*.792f+.007f*Sin(5*a)*(1-t),
                    (.144f+waist*.111f+fold-.088f*Pow(t,12))*Sin(a));
            });
            Ring(trim,.647f,.044f,.316f,.306f);
            Ring(gold,.691f,.008f,.308f,.305f);
            Ring(fabric,1.37f,.075f,.293f,.117f);
            Ring(skin,1.438f,.15f,.082f,.067f,1);
            Ring(leather,.94f,.09f,.243f,.24f);
            c.Box(gold,new V(0,.985f,.183f),.112f,.078f,.022f);
            c.Box(leather,new V(0,.985f,.197f),.077f,.047f,.011f);
            if(!monk)
            {
                // A soft, gathered purse suspended from the belt.
                var purse=new V(-.219f,.878f,.135f);
                c.Surface(leather,32,16,(a,t)=>{
                    float r=Sqrt(Max(0,Sin(t*PI)))*(1-.35f*t+.07f*t*Sin(9*a));
                    return purse+new V(.098f*r*Cos(a),.18f*t-.086f,.074f*r*Sin(a));
                });
                c.Tube(leather,purse+V.up*.062f,purse+V.up*.136f,.04f,.026f,14,.54f);
                c.Oval(PropModels.Rawhide,purse+new V(0,.046f,.041f),.073f,.049f,.023f);
                c.Oval(gold,purse+new V(0,.024f,.062f),.009f,.009f,.005f);
            }
            c.Beam(leather,new V(.15f,1.351f,.209f),new V(-.17f,1.01f,.143f),.047f,.019f);
            if(!monk)
            {
                var clasp=new V(.151f,1.352f,.285f);
                c.Tube(gold,clasp-V.forward*.04f,clasp,.043f,.04f,24);
                c.Tube(iron,clasp,clasp+V.forward*.004f,.032f,.032f,20);
                c.Oval(gold,clasp+V.forward*.007f,.014f,.014f,.006f);
                for(int j=0;j<12;j++)
                    c.Oval(gold,clasp+new V(.025f*Cos(PI*j/6),.025f*Sin(PI*j/6),.006f),.003f,.003f,.003f,8);
            }
            if(!monk) c.Surface(trim,56,14,(a,t)=>{
                float r=.394f-.282f*t*t+.006f*Sin(a*13+t);
                return new V(r*Cos(a),1.338f+t*.146f+.008f*Cos(3*a),r*.78f*Sin(a));
            });
            Ring(trim,1.468f,.02f,.17f,.117f);
            Ring(gold,1.487f,.004f,.118f,.117f);
            // A folded back panel broadens below the belt and turns under at the hem.
            V Mantle(float a,float t)
            {
                float x=Cos(a);
                float wave=Cos(21*x+1.4f*t)+.48f*Sin(33*x-2*t);
                return new V(x*(.329f-.067f*t+.042f*Pow(t,6)),
                    .512f+.891f*t+(.038f*x*x+.006f*wave)*(1-t),
                    -.282f+.083f*Sin(PI*t)+.099f*x*x+.015f*Sin(a)+(.017f-.007f*t)*wave);
            }
            c.Surface(trim,96,24,Mantle);
            c.Surface(fabric,96,3,(a,t)=>Mantle(a,.019f+.029f*t)+V.forward*(.002f*Sin(a)));
            for(int j=0;j<9;j++)
                c.Tube(gold,new V(-.04f+j*.012f,.983f,.197f),new V(-.04f+j*.012f,.983f,.205f),.004f,.004f,6);
            for(int s=-1;s<=1;s+=2)
            {
                float x=.124f*s,z=.066f*s;
                var foot=new V(x,.08f,z);
                c.Tube(trousers,foot,new V(x,.82f,0),.085f,.116f);
                c.Tube(leather,foot,new V(x,.383f,z*.5f),.086f,.112f);
                c.Oval(leather,foot+V.forward*.055f,.087f,.077f,.15f,20);
                c.Tube(PropModels.Seam,foot+new V(0,-.08f,.053f),foot+new V(0,-.051f,.053f),.086f,.092f,20,1.7f);
                for(int j=0;j<3;j++)
                {
                    float t=.31f+.217f*j;
                    var band=V.Lerp(foot,new V(x,.383f,z*.5f),t);
                    float r=.089f+.026f*t;
                    c.Tube(PropModels.Rawhide,band,band+new V(0,.019f,-z*.031f),r,r+.002f,20);
                    c.Oval(iron,band+new V(s*r*.71f,.009f,r*.71f),.01f,.011f,.01f);
                }
                var shoulder=new V(s*.257f,1.355f,0);
                var elbow=new V(s*.362f,1.092f,.022f);
                var hand=new V(s*.382f,.92f,.116f);
                c.Tube(fabric,elbow,shoulder,.086f,.113f,18);
                c.Oval(fabric,shoulder,.112f,.084f,.112f,18);
                c.Tube(fabric,hand,elbow,.065f,.09f,18);
                c.Tube(leather,hand,V.Lerp(hand,elbow,.61f),.069f,.083f);
                c.Tube(gold,hand,V.Lerp(hand,elbow,.1f),.071f,.076f);
                c.Oval(skin,hand-V.up*.035f,.041f,.06f,.054f);
                for(int j=0;j<4;j++)
                {
                    var knuckle=hand+new V(.014f*s,-.068f,.037f-.024f*j);
                    var joint=knuckle+new V(-s*.013f,-.043f+.006f*Abs(1-j),.004f);
                    c.Tube(skin,knuckle,joint,.014f,.0115f);
                    c.Tube(skin,joint,joint+new V(-s*.028f,-.016f,0),.0115f,.009f);
                }
                c.Tube(skin,hand+V.forward*.041f,hand+new V(-s*.028f,-.06f,.059f),.022f,.013f);
            }
            if(monk)
            {
                var habit=FieldArt.Surface("poly_wool_herringbone",new Color(.49f,.425f,.34f),.17f);
                var cord=PropModels.Rawhide;
                c.Tube(habit,V.up*.134f,V.up*.73f,.317f,.308f,24,.82f);
                c.Tube(habit,V.up*.73f,V.up*.988f,.308f,.248f,24,.82f);
                for(int j=0;j<15;j++)
                {
                    float t=j*2*Mathf.PI/15;
                    V drape=new V(Mathf.Cos(t),0,.82f*Mathf.Sin(t));
                    c.Tube(habit,V.up*(.139f+.018f*Mathf.Sin(3*t))+drape*.307f,V.up*.938f+drape*.236f,.034f,.012f,8);
                }
                c.Tube(habit,V.up*1.222f,V.up*1.47f,.37f,.177f,32,.8f);
                c.Tube(habit,V.up*1.461f,V.up*1.507f,.183f,.168f,20,1.04f);

                for(int j=0;j<3;j++) c.Tube(cord,V.up*(.946f+.014f*j),V.up*(.96f+.014f*j),.277f,.277f,20,.85f);
                c.Beam(cord,new V(-.147f,.971f,.207f),new V(-.126f,.45f,.276f),.018f);
                foreach(int side in new[]{-1,1})
                    c.Beam(cord,new V(.091f*side,1.482f,.174f),new V(0,1.214f,.314f),.012f);
                c.Box(leather,new V(0,1.144f,.317f),.032f,.168f,.027f);
                c.Box(leather,new V(0,1.179f,.319f),.113f,.029f,.028f);
            }
            string id="Attire_"+(monk?"Habit_":"")+coat.name+"_"+hair.name+(helm?"_helm":"")+(braids?"_braids":"")+(beard?"_beard":"");
            c.Save(id,root);
            root.Find(id).localScale=V.one*scale;
        }
    }
}
