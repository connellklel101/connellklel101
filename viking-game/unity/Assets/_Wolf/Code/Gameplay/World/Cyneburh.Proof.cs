using UnityEngine;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed partial class Cyneburh
    {
        public Transform Winter,Chest,Tafl,WatchFire,BlackPiece,WhitePiece;
        public Transform[] Watchmen;
        Transform escortWitness;
        void SetProof()
        {
            bool council=scene=="dlg_ch09_witan",lists=scene=="dlg_ch09_lists",horns=scene=="dlg_ch09_horns";
            bool vigil=scene=="dlg_ch09_vigil";
            Winter.gameObject.SetActive(council||lists||horns);
            WatchFire.gameObject.SetActive(horns);
            Tafl.gameObject.SetActive(false);
            if(horns)
            {
                BlackPiece.localPosition=new V(.28f,.96f,-.28f);
                WhitePiece.localPosition=new V(.28f,.96f,.28f);
                WhitePiece.gameObject.SetActive(true);
            }
            Chest.gameObject.SetActive(vigil);
            foreach(var guard in Watchmen)guard.gameObject.SetActive(vigil||horns);
            if(!scene.StartsWith("dlg_ch09_"))return;
            Osric.GetComponentInChildren<UlfrPose>(true).LockArms(V.zero,V.zero);
            bool away=scene is "dlg_ch09_border" or "dlg_ch09_byre" or "dlg_ch09_mill";
            bool visiting=scene is "dlg_ch09_door" or "dlg_ch09_cell" or "dlg_ch09_witness" or "dlg_ch09_witan";
            West.gameObject.SetActive(away||visiting);
            Household.gameObject.SetActive(!away);
            void Put(Transform a,float x,float z,float yaw=180)=>a.SetPositionAndRotation(new V(x,.03f,z),Quaternion.Euler(0,yaw,0));
            Hound.gameObject.SetActive(false);Cup.gameObject.SetActive(false);Jug.gameObject.SetActive(false);
            Signet.gameObject.SetActive(false);
            Bassa.gameObject.SetActive(scene=="dlg_ch09_ring"&&!Has("a2_bassa_dead"));
            Waldric.gameObject.SetActive(council||lists);
            if(away)
            {
                Sister.gameObject.SetActive(false);Crow.gameObject.SetActive(false);Hild.gameObject.SetActive(false);
                foreach(var p in Prisoners)p.gameObject.SetActive(false);
                foreach(var ship in Fleet)ship.gameObject.SetActive(true);
                WarpWest(220,scene=="dlg_ch09_border"?304:scene=="dlg_ch09_byre"?999:1064);
                return;
            }
            Put(King,0,25);Put(Osric,1,20,205);Put(Monk,-17,-9);Put(Captain,-3,16,100);
            Put(Bishop,24,9);Put(Leofrun,-21,-22);Put(Bassa,-9,-43);
            if(visiting)
            {
                Sister.gameObject.SetActive(Has("a2_eydis_captured")||Has("a2_eydis_witness"));
                Put(Sister,-12,-28);Put(Priest,20,-38);
                Cast[6].gameObject.SetActive(Has("cenwulf_freed")||Has("cenwulf_bought")||Has("ch4_cenwulf_tells_wessex"));
                Put(Cast[6],-2,-46);
                if(Cast[6].gameObject.activeSelf)Cast[7].gameObject.SetActive(false);
            }
            if(scene=="dlg_ch09_prayer"){WarpWest(20,-6);Put(King,23,9,150);Put(Bishop,29,10);Sun.transform.rotation=Quaternion.Euler(12,-63,0);}
            if(scene=="dlg_ch09_feast"){WarpWest(0,18);Put(Osric,0,19.6f);}
            if(scene=="dlg_ch09_board"||first)WarpWest(0,6,180);
            if(vigil)
            {
                Dusk();
                WarpWest(-21,-67,180);
                Put(Chest,-18,-86,0);
                Put(Watchmen[0],-20,-75);Put(Watchmen[1],-20,-81);
            }
            if(scene=="dlg_ch09_door")
            {
                WarpWest(0,-80);
                Put(Captain,-2,10,155);
                Put(Monk,2,10,200);
                escortWitness=Wolf.Core.Services.Get<Wolf.Core.StoryService>().State.Flag("a2_witness").ToString() switch
                {
                    "cenwulf"=>Cast[6],"eydis"=>Sister,"ealhstan"=>Priest,_=>null
                };
                if(escortWitness)Put(escortWitness,1,-81,0);
            }
            else escortWitness=null;
            if(council)
            {
                WarpWest(0,18);Put(Osric,1.7f,20,225);Put(Monk,-1,18,28);
                Put(Waldric,0,13,0);Put(Bishop,2.5f,24,218);
                Put(Cast[10],-3,20,90);
                var witness=Wolf.Core.Services.Get<Wolf.Core.StoryService>().State.Flag("a2_witness").ToString();
                if(witness=="eydis")Put(Sister,-2,21,125);
                if(witness=="ealhstan")Put(Priest,-2,21,125);
                if(witness=="cenwulf")Put(Cast[6],-2,21,125);
            }
            if(lists||horns)
            {
                WarpWest(0,-3);Put(King,0,9);Put(Waldric,0,4);Put(Monk,-8.6f,-3,90);
                Put(Bishop,-9,2,90);Put(Leofrun,9,1,-90);Put(Captain,-9,5,90);
                Put(Cast[10],9,-3,-90);Put(Osric,9,5,-90);
                if(horns)
                {
                    Put(Watchmen[0],9,4,-90);Put(Watchmen[1],9,6,-90);
                    Put(Tafl,8,5,0);
                }
            }
        }

        void Dusk()
        {
            Sun.color=new Color(.4f,.48f,.74f);
            RenderSettings.fogColor=new Color(.082f,.105f,.19f);
        }

        void Vigil(V pos,float dt)
        {
            bool seen=false;
            for(int i=0;i<2;i++)
            {
                float phase=clock*(Has("sq_letters_agent")?.79f:1.05f)+i*2;
                var guard=Watchmen[i];
                guard.SetPositionAndRotation(new V(-20+Mathf.Sin(phase)*4,0,-75-i*6),Quaternion.Euler(0,Mathf.Cos(phase)>0?90:-90,0));
                var d=pos-guard.position;
                if(d.magnitude<1.45f||V.Dot(guard.forward,d.normalized)>.48f&&d.magnitude<(travel.Crouched?3:6))seen=true;
            }
            errand.Progress=Mathf.Clamp01(errand.Progress+dt*(seen?(Has("sq_letters_betrayed")?2:1.28f):-.62f));
            errand.Hint=seen?"They can see you • Break sight":controls[0]+"   Open the chest • Crouch to slip past the watch";
            if(errand.Progress>=1){WarpWest(-21,-67,180);errand.Progress=0;}
            else if(!seen&&V.Distance(pos,Chest.position)<2.6f&&travel.Input.InteractPressed)m.FinishObjective(this,"win");
        }

        void ProofShot(string id,int i,float t)
        {
            if(id=="cs_ch09_thorn")
            {
                if(i==0)Frame(new V(224,4,347+t),new V(217,1.7f,352));
                else
                {
                    if(i==3&&m.Player.position.z<340)WarpWest(220,350);
                    Portrait(i==1?West.Find("Ceolmund"):i==2?West.Find("Gunnar"):m.Player,2.1f-t*.33f);
                }
            }
            else if(id=="cs_ch09_prayer")
            {
                if(m.Player.position.z<6)WarpWest(24,8);
                if(i<2)King.GetComponentInChildren<UlfrPose>().Kneel(0,12,true);
                if(i==0)Frame(new V(22,2.6f,5+t),King.position+V.up*1.2f);
                else if(i==1)Frame(new V(22,1.54f,7+t*.29f),King.position+V.up*1.13f);
                else Portrait(m.Player,1.95f-t*.35f);
            }
            else if(id=="cs_ch09_witan_opens")
            {
                if(i==3)
                {
                    Osric.position=new V(1.7f,.03f,15.6f+4.4f*t);
                    Osric.rotation=Quaternion.Euler(0,Mathf.SmoothStep(0,-135,Mathf.InverseLerp(.7f,1,t)),0);
                }
                else if(i>3)Osric.SetPositionAndRotation(new V(1.7f,.03f,20),Quaternion.Euler(0,225,0));
                if(i==0)Frame(new V(-2,3,6+t*2),new V(0,1.7f,12));
                else if(i==1)Frame(new V(0,3.3f,16+t),new V(0,1.3f,23));
                else Portrait(i==2?King:i==3?Osric:i==4?Waldric:Monk,2.13f-.46f*t);
            }
            else if(id=="cs_ch09_judgment_of_god")
            {
                if(i==1)Frame(new V(5,4.2f,-6+t),new V(0,1,2));
                else Portrait(i==0?King:i==2?Waldric:i==3?(Has("a2_baptism_refused")?Monk:Bishop):i==4?Leofrun:Cast[10],2.25f-.38f*t);
            }
            else if(id=="cs_ch09_horns")
            {
                if(i==4)Osric.GetComponentInChildren<UlfrPose>().LockArms(new V(8.52f,1.03f,4.9f),new V(8.52f,1.03f,5.1f));
                if(i==2)Frame(new V(0,10,-159-t*4),WatchFire.position+V.up*6);
                else Portrait(i==1?Cast[10]:i==3?Captain:i==4?Osric:King,2.25f-t*.43f);
            }
            else
            {
                Dusk();
                Tafl.gameObject.SetActive(true);
                float slide=i<2?0:i>2?1:Mathf.SmoothStep(0,1,Mathf.InverseLerp(.21f,.73f,t));
                BlackPiece.localPosition=new V(.28f,.96f+.085f*Mathf.Sin(slide*Mathf.PI),-.28f+.56f*slide);
                WhitePiece.gameObject.SetActive(slide<.84f);
                var hand=Osric.GetComponentInChildren<UlfrPose>();
                if(i==2)hand.CatchWrist(BlackPiece.position+new V(.11f,.12f,0));
                else hand.LockArms(V.zero,V.zero);
                if(i==0)Frame(new V(4-t,2.2f,5),Osric.position+V.up*1.35f);
                else if(i==2)Frame(new V(7.4f,1.98f-t*.34f,4.62f),Tafl.position+V.up*.95f);
                else if(i==5)Frame(new V(0,9+t,-58),new V(0,2,-20));
                else Portrait(i==1?Osric:i==3?Leofrun:Cast[10],2.1f-.47f*t);
            }
        }
    }
}
