using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.World;

namespace Wolf.UI
{
    public sealed partial class PauseMenu
    {
        Camera _photo;
        Vector3 _centre;
        float _yaw,_pitch,_distance;
        int _cleanUntil;
        readonly List<(VisualElement root,StyleEnum<DisplayStyle> before)> hidden=new();
        void StartPhoto()
        {
            var source=Camera.main;
            if(!source || _photo)return;
            if(_reading)BackToPause();
            var m=FindAnyObjectByType<MissionDirector>();
            _centre=m && m.Player ? m.Player.position+Vector3.up*1.25f : source.transform.position+source.transform.forward*4;
            var ray=_centre-source.transform.position;
            var angles=Quaternion.LookRotation(ray.sqrMagnitude<.01f?source.transform.forward:ray).eulerAngles;
            _yaw=angles.y;_pitch=Mathf.DeltaAngle(0,angles.x);_distance=Mathf.Clamp(ray.magnitude,1,10);
            _photo=new GameObject("Photo view").AddComponent<Camera>();
            _photo.CopyFrom(source);
            _photo.depth=source.depth+10;
            _photo.targetTexture=null;
            foreach(var doc in FindObjectsByType<UIDocument>())
            {
                var root=doc.rootVisualElement;
                if(root==null)continue;
                hidden.Add((root,root.style.display));root.style.display=DisplayStyle.None;
            }
            _cleanUntil=0;
            OrbitPhoto();
        }
        void OrbitPhoto()
        {
            var rotation=Quaternion.Euler(_pitch,_yaw,0);
            Vector3 back=rotation*Vector3.back;
            float arm=_distance;
            if(Physics.SphereCast(_centre,.12f,back,out var hit,arm,~0,QueryTriggerInteraction.Ignore))
                arm=Mathf.Max(.1f,hit.distance-.08f);
            _photo.transform.SetPositionAndRotation(_centre+back*arm,rotation);
        }
        void PhotoInput()
        {
            if(_cancel.WasPressedThisFrame() || _menuPause.WasPressedThisFrame()){StopPhoto();return;}
            Vector2 look=Controls.FindAction("Menu/Navigate").ReadValue<Vector2>();
            float dt=Time.unscaledDeltaTime;
            _yaw+=look.x*85*dt;_pitch=Mathf.Clamp(_pitch-look.y*65*dt,-65,75);
            float zoom=Controls.FindAction("Menu/TabNext").ReadValue<float>()-Controls.FindAction("Menu/TabPrev").ReadValue<float>();
            _distance=Mathf.Clamp(_distance+zoom*5*dt,.9f,12);
            OrbitPhoto();
            if(Controls.FindAction("Menu/Submit").WasPressedThisFrame() && Time.frameCount>_cleanUntil)
            {
                _cleanUntil=Time.frameCount+3;
                var folder=Path.Combine(Services.Get<SaveService>().Folder,"..","Photos");
                try
                {
                    Directory.CreateDirectory(folder);
                    ScreenCapture.CaptureScreenshot(Path.Combine(folder,DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".png"));
                    _note.text="Photo requested • "+Path.GetFullPath(folder);
                }
                catch(Exception e) when(e is IOException || e is UnauthorizedAccessException){_note.text="Photo folder unavailable.";}
            }
        }
        void OnGUI()
        {
            if(!_photo || Time.frameCount<=_cleanUntil)return;
            GUI.Box(new Rect(Screen.width*.15f,Screen.height-52,Screen.width*.7f,35),
                "Navigate   Orbit        Previous / Next tab   Zoom        Submit   Save photo        Cancel   Back");
        }
        void StopPhoto()
        {
            if(_photo){_photo.enabled=false;Destroy(_photo.gameObject);_photo=null;}
            foreach(var entry in hidden)entry.root.style.display=entry.before;
            if(hidden.Count>0)MenuKit.FocusSoon(_resume);
            hidden.Clear();
        }
    }
}
