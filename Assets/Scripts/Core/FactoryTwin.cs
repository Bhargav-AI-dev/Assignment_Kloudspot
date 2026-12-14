using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using static TwinUi;

[DefaultExecutionOrder(100)]
public partial class FactoryTwin : MonoBehaviour
{
    public enum View { Home, Interior, Zones, CCTV }
    public View Current { get; private set; }
    public int Selected { get; private set; }
    public static event Action<string> ON_CameraFeed_CLICK;
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    static extern void SendTwinCamera(string id);
#endif
    TwinSettings config;
    RoofAnimationController roof;
    OrbitCameraController orbit;
    SiteWeather weather;
    Camera lens;
    Canvas canvas;
    RectTransform root, homePanel, dock, top, tooltip, sensors;
    readonly List<RectTransform> panels = new();
    readonly List<RectTransform> pins = new();
    readonly List<Image> tabs = new();
    readonly Dictionary<string,Sprite> sprites = new();
    Station[] Stations => config.stations;
    Station Active => Stations[Selected];
    bool hidden;
    View requested;
    float progress;
    Image fill, restore;
    TMP_Text progressText, outdoor, source, clock, title, feedText;
    long second;
    int lastWidth, lastHeight;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.name!="Factory") return;
        var ui=GameObject.Find("MainCanvas");
        if(ui && !ui.GetComponent<FactoryTwin>()) ui.AddComponent<FactoryTwin>();
    }

    void Start()
    {
        config=Resources.Load<TwinSettings>("FactorySettings");
        root=(RectTransform)transform;
        canvas=GetComponent<Canvas>();
        lens=Camera.main;
        orbit=lens.GetComponent<OrbitCameraController>();
        roof=FindAnyObjectByType<RoofAnimationController>();
        weather=gameObject.AddComponent<SiteWeather>();
        foreach(var icon in config.icons) sprites[icon.name]=icon;
        var meshes=GameObject.Find("factoryModel").GetComponentsInChildren<MeshRenderer>(true);
        foreach(var s in Stations)
        {
            var matches=meshes.Where(m=>m.name.StartsWith(s.meshPrefix,StringComparison.Ordinal)).ToArray();
            if(matches.Length==0) throw new InvalidOperationException("Missing station: "+s.meshPrefix);
            s.bounds=matches[0].bounds;
            foreach(var m in matches) s.bounds.Encapsulate(m.bounds);
            Debug.Log($"Station {s.title}: {matches.Length}, {s.bounds}");
        }
        BuildHome();
        BuildViews();
        BuildChrome();
        roof.ViewRequested+=OnRoof;
        weather.Changed+=ShowWeather;
        weather.Begin(config);
        Go(View.Home);
    }

    void OnDestroy()
    {
        if(roof) roof.ViewRequested-=OnRoof;
        if(weather) weather.Changed-=ShowWeather;
    }

    public void Go(View view,int index=0)
    {
        Selected=Mathf.Clamp(index,0,Stations.Length-1);
        requested=view;
        if(view==View.Home) roof.CloseRoof();
        else roof.OpenRoof();
    }

    void OnRoof(bool opening)
    {
        Current=opening ? (requested==View.Home ? View.Interior : requested) : View.Home;
        requested=View.Home;
        progress=0;
        title.text=Current switch {
            View.Home=>"Factory overview",View.Interior=>"Interior view",View.Zones=>Active.title+" zone",
            _=>"CCTV   /   "+Active.title
        };
        for(int i=0;i<tabs.Count;i++) tabs[i].color=Tint(i==(int)Current ? "116BB4" : Card);
        tooltip.gameObject.SetActive(Current==View.Home);
        sensors.gameObject.SetActive(Current==View.Home);
        if(Current==View.Home) orbit.ResetCamera();
        if(Current==View.Interior) orbit.Focus(new Vector3(0,1,0),58,24,106);
        if(Current==View.Zones)
        {
            DrawStation();
            orbit.Focus(Active.bounds.center,49,26,Mathf.Clamp(Active.bounds.size.magnitude*1.6f,24,60));
        }
        if(Current==View.CCTV)
        {
            UpdateFeeds();
            var pose=Active.camera;
            orbit.Focus(Active.bounds.center,pose.pitch,pose.yaw,pose.distance,true);
            string id=$"CAM_{Selected+1:00}";
            feedText.text=$"CAM {Selected+1:00}    /    {Active.title}    /    Virtual view";
            ON_CameraFeed_CLICK?.Invoke(id);
#if UNITY_WEBGL && !UNITY_EDITOR
            SendTwinCamera(id);
#endif
            Debug.Log("ON_CameraFeed_CLICK "+id);
        }
        feedText.transform.parent.gameObject.SetActive(Current==View.CCTV);
        TogglePanel(false);
    }

    void TogglePanel(bool hide)
    {
        hidden=hide;
        restore.gameObject.SetActive(hidden);
        for(int i=0;i<panels.Count;i++)
            panels[i].gameObject.SetActive(i==(int)Current && !hidden);
        Resize();
    }

    void Resize()
    {
        lastWidth=Screen.width;
        lastHeight=Screen.height;
        float w=root.rect.width,h=root.rect.height;
        float scale=Mathf.Min(1,(h-202)/780f,w/1200f);
        scale=Mathf.Max(.4f,scale);
        float right=hidden?0:514*scale;
        orbit.PanelFraction=(Current==View.CCTV ? 514*scale : right)/w;
        foreach(var panel in panels)
        {
            panel.localScale=Vector3.one*scale;
            panel.anchoredPosition=new Vector2(-24*scale,4);
        }
        dock.localScale=Vector3.one*scale;
        dock.anchoredPosition=new Vector2(-right/2,22);
        top.sizeDelta=new Vector2(w-48,64);
    }

    void Update()
    {
        if(lastWidth!=Screen.width || lastHeight!=Screen.height) Resize();
        var kb=Keyboard.current;
        if(kb!=null)
        {
            if(kb.zKey.wasPressedThisFrame) Go(View.Zones,Selected);
            if(kb.cKey.wasPressedThisFrame) Go(View.CCTV,Selected);
            if(kb.escapeKey.wasPressedThisFrame) Go(Current==View.Home?View.Home:View.Interior);
        }
        if(Current==View.Home && progress<1)
        {
            progress=Mathf.Min(1,progress+Time.deltaTime/1.5f);
            int n=Mathf.RoundToInt(12450*Mathf.SmoothStep(0,1,progress));
            fill.rectTransform.sizeDelta=new Vector2(420*n/13000f,16);
            fill.enabled=n>0;
            progressText.text=$"{n:N0} / 13,000   ({Mathf.RoundToInt(n/130f)}%)";
        }
        long now=DateTime.Now.Ticks/TimeSpan.TicksPerSecond;
        if(second!=now){second=now;clock.text=DateTime.Now.ToString("HH:mm:ss");}
    }

    void LateUpdate()
    {
        if(Current==View.Home)
            Place(tooltip,new Vector3(0,12,0),true);
        for(int i=0;i<pins.Count;i++)
            Place(pins[i],Stations[i].bounds.center + Vector3.up*2,Current==View.Interior && roof.IsOpen);
    }

    void Place(RectTransform pin,Vector3 world,bool show)
    {
        Vector3 v=lens.WorldToViewportPoint(world);
        float x=v.x*root.rect.width,y=v.y*root.rect.height;
        bool visible=show && v.z>0 && x>pin.rect.width/2 && x<root.rect.width*(1-orbit.PanelFraction)-pin.rect.width/2
            && y>108 && y<root.rect.height-120;
        pin.gameObject.SetActive(visible);
        if(visible) pin.anchoredPosition=new Vector2(x,y);
    }
}
