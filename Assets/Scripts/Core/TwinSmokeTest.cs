#if UNITY_STANDALONE_WIN
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Opt-in player regression check. Run with -twinCheck and an explicit log file.
public class TwinSmokeTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if(!Application.isEditor && Environment.GetCommandLineArgs().Contains("-twinCheck"))
            new GameObject("Smoke test").AddComponent<TwinSmokeTest>();
    }

    float deadline;
    bool failed;
    string feed;
    void OnEnable()
    {
        deadline=Time.realtimeSinceStartup+90;
        Application.runInBackground=true;
        Application.logMessageReceived+=CheckLog;
        FactoryTwin.ON_CameraFeed_CLICK+=Receive;
    }
    void OnDisable()
    {
        Application.logMessageReceived-=CheckLog;
        FactoryTwin.ON_CameraFeed_CLICK-=Receive;
    }
    void Receive(string id) => feed=id;
    void CheckLog(string message,string stack,LogType kind)
    {
        if(kind==LogType.Exception || kind==LogType.Error || kind==LogType.Assert) failed=true;
    }
    void Update()
    {
        if(Time.realtimeSinceStartup>deadline || failed) Application.Quit(1);
    }
    void Require(bool ok,string check)
    {
        if(!ok) Debug.LogError("CHECK FAILED: "+check);
    }
    IEnumerator Shot(string name)
    {
        yield return new WaitForSecondsRealtime(1.7f);
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
        {
            // A hidden player window has no readable back buffer on some GPUs.
            var canvas=GameObject.Find("MainCanvas").GetComponent<Canvas>();
            var camera=Camera.main;
            var rt=RenderTexture.GetTemporary(Screen.width,Screen.height,24);
            var before=RenderTexture.active;
            camera.targetTexture=rt;
            canvas.worldCamera=camera;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.planeDistance=1;
            Canvas.ForceUpdateCanvases();
            camera.Render();
            RenderTexture.active=rt;
            var pixels=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            pixels.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
            System.IO.File.WriteAllBytes(Application.persistentDataPath+"/Twin-"+name+".png",pixels.EncodeToPNG());
            Destroy(pixels);
            RenderTexture.active=before;
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            camera.targetTexture=null;
            RenderTexture.ReleaseTemporary(rt);
        }
        Debug.Log("Checked "+name+" in "+Application.persistentDataPath);
        yield return new WaitForSecondsRealtime(.3f);
    }
    IEnumerator Start()
    {
        yield return null;
        var twin=FindAnyObjectByType<FactoryTwin>();
        var roof=FindAnyObjectByType<RoofAnimationController>();
        var lights=GameObject.Find("LightingManager").GetComponent<LightSwitch>();
        var surfaces=GameObject.Find("Roof_Control").GetComponentsInChildren<Renderer>();
        Require(lights && surfaces.Length>0 && !GameObject.Find("InteriorLights"),"initial state");
        yield return Shot("Home");
        void Press(string name) => GameObject.Find("View selector/"+name).GetComponent<Button>().onClick.Invoke();
        Press("Interior");
        yield return new WaitForSeconds(.45f);
        Press("Home");
        yield return new WaitForSeconds(.7f);
        Require(!roof.IsOpen && !GameObject.Find("InteriorLights"),"reverse");
        Press("Interior");
        yield return new WaitForSeconds(2.1f);
        Require(roof.IsOpen && GameObject.Find("InteriorLights") && surfaces.All(r=>!r.enabled),"interior");
        yield return Shot("Interior");
        Press("Zones");
        yield return Shot("Zone");
        Press("CCTV");
        yield return Shot("Camera");
        var settings=Resources.Load<TwinSettings>("FactorySettings");
        for(int i=1;i<settings.stations.Length;i++)
        {
            twin.Go(FactoryTwin.View.Zones,i);
            yield return null;
            twin.Go(FactoryTwin.View.CCTV,i);
            Require(feed==$"CAM_{i+1:00}","camera event");
            yield return Shot("Camera"+(i+1));
        }
        Press("Home");
        yield return new WaitForSeconds(2.2f);
        Require(surfaces.All(r=>r.enabled) && !GameObject.Find("InteriorLights"),"restore home");
        Debug.Log("Weather: "+FindAnyObjectByType<SiteWeather>().Summary);
        if(!failed) Debug.Log("TWIN CHECK PASSED");
        Application.Quit(failed?1:0);
    }
}
#endif
