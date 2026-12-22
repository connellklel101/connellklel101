using UnityEngine;
using Wolf.Core;
using Wolf.Player;
using V=UnityEngine.Vector3;

namespace Wolf.World
{
    public sealed partial class Cyneburh
    {
        public Transform Siege,RoofFire,Hrolf,Vessel;
        public Transform[] Stormers,Brothers,Blockades,Actions;
        BeatObjective rescue;
        int[] steps;
        int reached,route;
        string prompt,finish;
        public static int RescueX(string id)=>id.Contains("_k_")?370:id.Contains("_l_")?400:430;

        void SetTwelfth()
        {
            bool night=scene.StartsWith("dlg_ch10_");
            bool bank=scene is "dlg_ch10_bank" or "dlg_ch10_wounded" or "dlg_ch10_roll";
            bool dawn=bank||scene=="dlg_ch10_dawn";
            bool escape=night && (scene.EndsWith("_run")||scene.EndsWith("_cross")||scene.EndsWith("_end"));
            bool breach=scene is "dlg_ch10_gate" or "dlg_ch10_hold" or "dlg_ch10_fires";
            if(night)
            {
                Vessel.gameObject.SetActive(true);
                Osric.gameObject.SetActive(true);Leofrun.gameObject.SetActive(true);
            }
            Siege.gameObject.SetActive(escape||dawn||scene=="dlg_ch10_fires");
            RoofFire.gameObject.SetActive(breach && scene!="dlg_ch10_gate");
            Hrolf.gameObject.SetActive(scene=="dlg_ch10_fires");
            foreach(var t in Stormers)t.gameObject.SetActive(scene=="dlg_ch10_gate");
            if(!night)return;
            void Put(Transform actor,float x,float z,float yaw=180,float h=.03f)=>
                actor.SetPositionAndRotation(new V(x,h,z),Quaternion.Euler(0,yaw,0));
            Household.gameObject.SetActive(true);
            Hound.gameObject.SetActive(false);Cup.gameObject.SetActive(false);Jug.gameObject.SetActive(false);
            Bassa.gameObject.SetActive(false);Signet.gameObject.SetActive(false);
            Waldric.gameObject.SetActive(Has("a2_waldric_spared"));
            Put(King,0,25);Put(Monk,3,18,220);Put(Prince,-3,21,135);Put(Leofrun,2,21,212);
            Put(Osric,-2,23,138);Put(Captain,-3,16,141);Put(Waldric,-4,16,138);
            foreach(var actor in new[]{Osric,King,Leofrun})actor.GetComponentInChildren<UlfrPose>().LockArms(V.zero,V.zero);
            if(scene=="dlg_ch10_letter")
            {
                WarpWest(0,5,180);Put(Monk,-17,-9);Put(Leofrun,-21,-22);
                return;
            }
            Dusk();
            Sun.color=new Color(.61f,.57f,.67f);
            Sun.transform.rotation=Quaternion.Euler(22,-47,0);
            if(scene=="dlg_ch10_feast"||breach)
            {
                WarpWest(0,scene=="dlg_ch10_fires"?10:18,scene=="dlg_ch10_fires"?180:0);
                Winter.gameObject.SetActive(true);
                WatchFire.gameObject.SetActive(scene=="dlg_ch10_feast");
                for(int j=0;j<2;j++)
                {
                    Watchmen[j].gameObject.SetActive(true);
                    Put(Watchmen[j],-3+j*2,23);
                }
                for(int j=0;j<Stormers.Length;j++)Put(Stormers[j],j%3-1,-153-j/3*2,0);
                Put(Hrolf,0,-145,0);
                if(scene!="dlg_ch10_fires")return;
            }
            int x=RescueX(scene);
            route=(x-370)/30;
            bool crossing=scene.EndsWith("_cross");
            for(int j=0;j<3;j++)Blockades[j].gameObject.SetActive(!dawn && !scene.EndsWith("_end"));
            foreach(var t in Actions)t.gameObject.SetActive(false);
            Vessel.position=new V(400,.49f,119);
            for(int i=0;i<Brothers.Length;i++)Put(Brothers[i],426+i*1.8f,109);
            if(dawn)
            {
                Sun.color=new Color(1,.68f,.46f);
                Sun.transform.rotation=Quaternion.Euler(13,-64,0);
                RenderSettings.fogColor=new Color(.59f,.47f,.44f);
                if(!bank||first||m.Player.position.x<350)WarpWest(400,103);
                Put(King,396,107,128);Put(Monk,403,106,233);Put(Captain,396,103,88);
                Put(Waldric,394,105,93);Put(Cast[6],405,104,250);
                Cast[6].gameObject.SetActive(Has("cenwulf_freed")||Has("cenwulf_bought")||Has("ch4_cenwulf_tells_wessex"));
                if(Has("a2_saved_leofrun"))Put(Leofrun,401,105,210);
                if(bank)
                {
                    Put(Cast[3],399,113);
                    Vessel.gameObject.SetActive(false);Osric.gameObject.SetActive(false);
                    Leofrun.gameObject.SetActive(Has("a2_saved_leofrun"));
                }
                else MoveBoat(392);
                return;
            }
            Put(King,370,109,180,.6f);Put(Monk,430,109);Put(Leofrun,400,111);
            Put(Osric,402,119,180,.54f);
            if(!escape)return;
            float start=crossing?37:scene.EndsWith("_end")?89:3;
            WarpWest(x,start);
            Put(Captain,x-5,start+1,102);Put(Waldric,x+5,start+1,260);
            Put(Cast[3],x-6,start+4,110);
            if(Has("a2_eydis_captured")&&!Has("a2_eydis_escaped"))
            {
                West.gameObject.SetActive(true);
                Sister.gameObject.SetActive(true);
                Put(Sister,x-5,17,135);
            }
            if(scene.EndsWith("_run")&&(Has("sq_hostages_protected")||Has("sq_hostages_ignored")))
            {
                Cast[7].gameObject.SetActive(true);Cast[8].gameObject.SetActive(true);
                Put(Cast[7],x+5,8,215);Put(Cast[8],x+6,8,215);
            }
        }

        void MoveBoat(float x)
        {
            Vessel.position=new V(x,.49f,119);
            Osric.position=Vessel.position+new V(2,.08f,0);
            Osric.GetComponentInChildren<UlfrPose>().Carry();
            if(Has("a2_saved_leofrun"))return;
            Leofrun.position=Vessel.position+new V(-1,.08f,0);
            Leofrun.GetComponentInChildren<UlfrPose>().Carry();
        }

        void BeginRescue(BeatObjective o)
        {
            rescue=o;reached=0;
            (steps,prompt,finish)=o.BeatId switch
            {
                "ch10_casks"=>(new[]{0,1,2,4},"Move the barrel","Release the ale tun"),
                "ch10_rope"=>(new[]{5,4},"Fetch the rope","Pull the beam clear"),
                "ch10_lift"=>(new[]{4},"","Lift with Beornoth"),
                "ch10_sluice"=>(new[]{3,3},"Break the ice","Turn the sluice wheel"),
                "ch10_hide"=>(new[]{0,2,4},"Cut the lashings","Drop the hide frame"),
                "ch10_bellrope"=>(new[]{1,3,4},"Take the rope","Lower the rope into the choir"),
                "ch10_drain"=>(new[]{5,0,4},"Free the drain stone","Open the drain"),
                "ch10_signal"=>(new[]{6,6,6},"Sound the vestry bell","Ring the last stroke"),
                _=>throw new System.ArgumentException(o.BeatId)
            };
            foreach(int step in steps)Actions[route*8+step].gameObject.SetActive(true);
            rescue.Hint="{Interact} at the marker";
            MarkRescue();
        }

        void MarkRescue()
        {
            rescue.Marker=Actions[route*8+steps[reached]];
            rescue.Objective=$"{(reached==steps.Length-1?finish:prompt)}   {reached+1}/{steps.Length}";
            rescue.Progress=(float)reached/steps.Length;
        }

        void RescueTick()
        {
            if(!travel.Input.Live||!travel.Input.InteractPressed)return;
            var target=rescue.Marker;
            if(V.Distance(m.Player.position,target.position)>2.7f)return;
            if(++reached==steps.Length)
            {
                Blockades[route].gameObject.SetActive(false);
                Services.Events.Raise(new ObjectiveNote("The way is open"));
                m.FinishObjective(this);
                return;
            }
            if(steps[reached]!=steps[reached-1])target.gameObject.SetActive(false);
            else target.Rotate(0,18,0);
            MarkRescue();
        }

        void TwelfthShot(string id,int i,float t)
        {
            if(id=="cs_ch10_verdict")
            {
                if(i==0)Frame(new V(0,3.5f,15+t*2),new V(0,1.44f,23));
                else if(i==4)
                {
                    WatchFire.gameObject.SetActive(t<.53f);
                    Frame(new V(0,10,-159-4*t),WatchFire.position+V.up*6);
                }
                else Portrait(i==2?Osric:i==5?Monk:King,2.22f-.57f*t);
            }
            else if(id=="cs_ch10_gates")
            {
                for(int j=0;j<2;j++)Gates[j].localRotation=Quaternion.Euler(0,(j==0?-1:1)*(i==0?Mathf.SmoothStep(0,93,t):93),0);
                RoofFire.gameObject.SetActive(i>=2);
                if(i==0)Frame(new V(.3f,4.6f,-141-t*2),new V(0,2,-149));
                else if(i==1)
                {
                    for(int j=0;j<Stormers.Length;j++)Stormers[j].position=new V((j%3-1)*1.5f,.03f,-153-j/3*2+13*t);
                    Frame(new V(3,3.2f,-138+3*t),new V(0,1,-147+4*t));
                }
                else if(i==2)Frame(new V(-5+t,6,4),new V(0,5.75f,13));
                else if(i==3)
                {
                    // To their knees, then over on their faces, one a moment after the other.
                    for(int j=0;j<Watchmen.Length;j++)
                    {
                        float over=Mathf.Clamp01(t*3.4f-.9f-.35f*j);over*=over;
                        Watchmen[j].rotation=Quaternion.Euler(84*over,j==0?168:128,0);   // clear of the hearth
                        Watchmen[j].GetComponentInChildren<UlfrPose>().FallForward(Mathf.Clamp01(t*3.4f-.25f*j),over);
                    }
                    Portrait(Osric,2.36f);
                }
                else if(i==4)
                {
                    Osric.position=new V(.97f+2*t,.03f,21);
                    Leofrun.position=Osric.position+V.right*1.02f;
                    Osric.GetComponentInChildren<UlfrPose>().CatchWrist(Osric.position+new V(.55f,1,.12f));
                    Frame(Osric.position+new V(.51f,1.93f,-2.7f),Osric.position+new V(.5f,1.25f,0));
                }
                else Portrait(i==5?King:Captain,2.13f-t*.44f);
            }
            else if(id=="cs_ch10_three_fires")
            {
                if(i==0)Frame(new V(-2,2.4f,6+t),m.Player.position+V.up*1.38f);
                else if(i==1)Frame(new V(373,3,99+t),new V(370,2.5f,109));
                else if(i==2)Frame(new V(395,4,106+t),Vessel.position+V.up);
                else if(i==3)Frame(new V(427,4,99+t),new V(430,4,110));
                else Portrait(Hrolf,2.69f-.64f*t);
            }
            else if(id=="cs_ch10_rescue_king")
            {
                if(i==0&&V.Distance(m.Player.position,new V(370,0,104))>.26f)WarpWest(370,104);
                if(i==0)Frame(new V(366,2.4f,102+t),new V(370,1,108));
                else if(i==1)Frame(new V(371.35f,1.84f,104+2*t),King.position+V.up*1.23f);
                else if(i==4)
                {
                    if(V.Distance(m.Player.position,new V(373,0,103))>.26f)WarpWest(373,103);
                    King.position=new V(370,.6f*(1-t),107-5*t);
                    Captain.position=King.position+V.left*1.06f;
                    Captain.rotation=Quaternion.Euler(0,180,0);
                    Frame(King.position+new V(-2,2.15f,-4),King.position+V.up*1.2f);
                }
                else Portrait(King,i==2?2.47f:1.8f-.3f*t);
            }
            else if(id=="cs_ch10_rescue_leofrun")
            {
                if(i==0&&V.Distance(m.Player.position,new V(400,0,112))>.26f)WarpWest(400,112);
                if(i<3)MoveBoat(401);
                if(i==0)Frame(new V(396,2.7f,108+t),new V(400,1,114));
                else if(i==1)Frame(new V(397,3.43f,112+t),Vessel.position+V.up);
                else if(i==3)
                {
                    Leofrun.position=new V(400,.57f+.84f*Mathf.Sin(t*Mathf.PI)-.25f*t,119-5.5f*t);
                    if(t>.78f)body.CatchWrist(Leofrun.position+V.up);
                    Leofrun.GetComponentInChildren<UlfrPose>().CatchWrist(Leofrun.position+new V(-.18f,1.24f,-.52f));
                    Frame(new V(396,2.56f,115.5f),Leofrun.position+V.up);
                }
                else
                {
                    if(i>=4)
                    {
                        Vessel.position=new V(401+14*(i==4?t:1),.49f,119);
                        Osric.position=Vessel.position+new V(2,.08f,0);
                        Osric.GetComponentInChildren<UlfrPose>().Carry();
                        Leofrun.position=new V(400,.32f,113.5f);
                    }
                    if(i==5)Frame(new V(401.56f,1.93f,112.38f),Leofrun.position+V.up*1.51f);
                    else Portrait(i==4?Osric:Leofrun,2.1f-.41f*t);
                }
            }
            else if(id=="cs_ch10_rescue_wynstan")
            {
                if(i==0&&V.Distance(m.Player.position,new V(430,0,104))>.26f)WarpWest(430,104);
                for(int n=0;n<Brothers.Length;n++)
                    Brothers[n].position=new V(426+n*1.84f,.03f,109-7*(i==0?t:1));
                if(i==0)Frame(new V(425,4.4f,99),new V(428,1.4f,108-5*t));
                else if(i==3)Frame(new V(432,2.13f,101),new V(430,5,111));
                else if(i==4){MoveBoat(397+12*t);Frame(new V(408,4,115.8f),Vessel.position+V.up);}
                else Portrait(Monk,i==2?1.6f:2.25f-t*.33f);
            }
            else
            {
                MoveBoat(392+20*(i<4?0:i==4?t:1));
                if(i==0)Frame(new V(400,5.7f,97+t),new V(400,1,111));
                else if(i==4)Frame(Vessel.position+new V(3.1f,2.35f,7+t*2),Vessel.position+V.up);
                else if(i==5)Frame(new V(400,7+t*2,102),new V(404,1.6f,119));
                else Portrait(i==1?Captain:i==2&&Has("a2_saved_leofrun")?Leofrun:i==2&&Has("a2_saved_wynstan")?Monk:King,2.25f-.5f*t);
            }
        }
    }
}
