using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static TwinUi;

public partial class FactoryTwin
{
    const TextAlignmentOptions Right=TextAlignmentOptions.MidlineRight;
    const TextAlignmentOptions Middle=TextAlignmentOptions.Midline;
    readonly string[] stateColors={Green,"FFBE38","FF605C","91A3B2"};

    Image Icon(Transform parent,string key,float x,float y,float size,string color)
    {
        var i=Box(parent,key,x,y,size,size,color,false);
        i.sprite=sprites[key+"Icon"];
        i.preserveAspect=true;
        return i;
    }

    Image Control(Transform p,string label,string icon,float x,float y,float w,float h,Action action,string color=Card)
    {
        var bg=Box(p,label,x,y,w,h,color);
        Click(bg,action);
        if(icon!=null) Icon(bg.transform,icon,14,h/2-12,24,"FFFFFF");
        float left=icon==null?4:44;
        Text(bg.transform,label,left,0,w-left-6,h,19,"FFFFFF",true,Middle);
        return bg;
    }

    RectTransform Tile(Transform parent,string label,int y,int height)
    {
        var border=Box(parent,label,12,y,456,height,"405363");
        var r=Box(border.transform,"Surface",1,1,454,height-2,Card).rectTransform;
        Text(r,label,16,9,320,29,20,"FFFFFF",true);
        return r;
    }

    void BuildHome()
    {
        homePanel=(RectTransform)root.Find("HomeView/FactoryOverviewPanel");
        panels.Add(homePanel);
        var header=homePanel.Find("Header");
        header.Find("CloseButton").GetComponent<Button>().onClick.AddListener(()=>TogglePanel(true));
        foreach(var i in homePanel.GetComponentsInChildren<Image>())
        {
            if(i.sprite) {i.preserveAspect=true;continue;}
            if(i.name=="HeaderDivider") continue;
            i.sprite=Rounded;
            i.type=Image.Type.Sliced;
        }

        var p=Tile(homePanel,"Production progress",208,82);
        progressText=Text(p,"",224,10,211,28,17,Muted,false,Right);
        Box(p,"Track",17,48,420,16,"101B24");
        fill=Box(p,"Progress",17,48,420,16,Green);

        var machine=Tile(homePanel,"Machine status",302,188);
        var ring=RectAt(machine,"Machine distribution",34,43,132,132).gameObject.AddComponent<TwinChart>();
        ring.raycastTarget=false;
        ring.donut=true;
        ring.values=new[]{16,2,2,2};
        ring.palette=stateColors.Select(Tint).ToArray();
        Text(ring.transform,"22",0,37,132,36,32,"FFFFFF",true,Middle);
        Text(ring.transform,"Machines",0,72,132,22,15,Muted,false,Middle);
        string[] names={"Running","Idle","Fault","Offline"};
        for(int k=0;k<4;k++)
        {
            Icon(machine,"Status",222,53+30*k,15,stateColors[k]);
            Text(machine,names[k],249,45+30*k,116,30,18);
            Text(machine,ring.values[k].ToString(),365,45+30*k,60,30,19,"FFFFFF",true,Right);
        }

        var output=Tile(homePanel,"Zone output",502,225);
        Text(output,"pcs / hr",315,10,118,28,17,Muted,false,Right);
        int[] rates={900,640,500,360};
        string[] areas={"Assembly","Machining","Packing","Dispatch"};
        for(int k=0;k<4;k++)
        {
            int x=16+106*k, h=rates[k]/8;
            Box(output,"Output",x+22,179-h,62,h,"409FEE",false);
            Text(output,rates[k].ToString(),x,152-h,106,25,17,"FFFFFF",true,Middle);
            Text(output,areas[k],x,182,106,30,16,Muted,false,Middle);
        }
        Box(output,"Baseline",16,179,422,1,"7A94AB",false);
        Text(homePanel,"Sample production and sensor data",14,733,452,36,16,Muted,false,Middle);
    }

    RectTransform NewPanel(string parent,string name)
    {
        var group=root.Find(parent);
        group.gameObject.SetActive(true);
        var bg=Box(group,name,0,0,480,780,"182431FA");
        bg.raycastTarget=true;
        var r=bg.rectTransform;
        r.anchorMin=r.anchorMax=r.pivot=new Vector2(1,.5f);
        panels.Add(r);
        Text(r,name,20,10,380,50,26,"FFFFFF",true);
        var x=Box(r,"Close",421,13,41,41,Card);
        Icon(x.transform,"Close",9,9,23,Muted);
        Click(x,()=>TogglePanel(true));
        Box(r,"Rule",16,64,448,1,"506778",false);
        return r;
    }

    void BuildViews()
    {
        var inside=NewPanel("InteriorView","Interior overview");
        var summary=Tile(inside,"Facility occupancy",78,136);
        int people=Stations.Sum(s=>s.People), capacity=Stations.Sum(s=>s.capacity);
        Text(summary,$"{people} of {capacity} people",16,42,330,34,25,"FFFFFF",true);
        Text(summary,$"{(float)people/capacity:P0}",322,42,112,34,24,Green,true,Right);
        Meter(summary,people,capacity,89);
        Text(inside,"Select a zone",18,226,210,32,19,"FFFFFF",true);
        Text(inside,"People / capacity",255,226,202,32,16,Muted,false,Right);
        var zone=NewPanel("ZoneView","Zone inspection");
        var feeds=NewPanel("CCTVView","CCTV viewpoints");
        Text(feeds,"Select a virtual camera",20,82,420,34,20,Muted);
        for(int i=0;i<Stations.Length;i++)
        {
            int n=i;
            var s=Stations[n];
            var row=Box(inside,s.title,14,270+i*72,452,62,Card);
            Click(row,()=>Go(View.Zones,n));
            Text(row.transform,$"{n+1:00}",16,0,46,62,19,Cyan,true);
            Text(row.transform,s.title,66,0,220,62,21,"FFFFFF",true);
            Text(row.transform,$"{s.People} / {s.capacity}",290,0,136,62,19,Muted,false,Right);
            var camera=Control(feeds,$"CAM {n+1:00}     {s.title}","Camera",16,135+i*79,448,66,()=>Go(View.CCTV,n));
            feedsList.Add(camera);
        }
        var air=Tile(inside,"Environment",642,120);
        Text(air,"24.2°C       46% RH       525 ppm CO2",16,40,415,32,20);
        Text(air,"Sample readings   /   Interior lights on",16,78,425,25,16,Muted);
        var note=Tile(feeds,"Camera details",550,140);
        angleLabel=Text(note,"",16,46,425,33,19,Cyan);
        Text(note,"Virtual preview   /   No video stream linked",16,88,430,27,17,Muted);
        Control(feeds,"Inspect this zone","Interior",16,706,448,55,()=>Go(View.Zones,Selected),"106AB2");
        buildZone=RectAt(zone,"Station data",0,0,480,780);
    }

    RectTransform buildZone;
    readonly System.Collections.Generic.List<Image> feedsList=new();
    TMP_Text angleLabel;

    void UpdateFeeds()
    {
        for(int i=0;i<feedsList.Count;i++) feedsList[i].color=Tint(i==Selected?"126EB7":Card);
        angleLabel.text=$"Pitch {Active.camera.pitch:0}°     Yaw {Active.camera.yaw:0}°     Distance {Active.camera.distance:0.#} m";
    }

    void Meter(Transform p,int people,int capacity,int y)
    {
        var bg=Box(p,"Occupancy",16,y,420,14,"101B24");
        var slider=bg.gameObject.AddComponent<Slider>();
        slider.interactable=false;
        slider.navigation=new Navigation{mode=Navigation.Mode.None};
        var bar=Box(bg.transform,"Level",0,0,0,0,Green).rectTransform;
        bar.offsetMin=bar.offsetMax=Vector2.zero;
        slider.fillRect=bar;
        slider.maxValue=capacity;
        slider.value=people;
    }

    void DrawStation()
    {
        foreach(Transform child in buildZone) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
        var s=Active;
        int n=Selected;
        Control(buildZone,"<",null,16,80,54,49,()=>Go(View.Zones,(n+Stations.Length-1)%Stations.Length));
        Text(buildZone,s.title,75,80,330,49,26,Cyan,true,Middle);
        Control(buildZone,">",null,410,80,54,49,()=>Go(View.Zones,(n+1)%Stations.Length));
        var stats=Tile(buildZone,"Occupancy",143,141);
        Text(stats,$"{s.People} / {s.capacity} people",15,41,285,29,21);
        Text(stats,$"{(float)s.People/s.capacity:P0}",320,41,113,29,20,Green,true,Right);
        Meter(stats,s.People,s.capacity,79);
        Text(stats,$"Peak hour   {s.PeakHour:00}:00 - {s.PeakHour+1:00}:00",16,100,415,26,17,Muted);
        Chart("Footfall",s.entries,296,$"{s.Visits} visits");
        Chart("Occupancy",s.occupancy,488,"people");
        Control(buildZone,"Camera view","Camera",14,681,452,52,()=>Go(View.CCTV,n),"126EB7");
        Text(buildZone,"Sample hourly readings   /   Green marks the peak",10,738,460,33,16,Muted,false,Middle);
    }

    void Chart(string name,int[] values,int y,string unit)
    {
        var r=Tile(buildZone,name,y,180);
        Text(r,unit,300,8,137,29,16,Muted,false,Right);
        var chart=RectAt(r,"Hourly data",16,60,422,85).gameObject.AddComponent<TwinChart>();
        chart.raycastTarget=false;
        chart.values=values;
        chart.color=Tint(Cyan);
        float step=422f/values.Length;
        for(int i=0;i<values.Length;i++)
        {
            Text(r,$"{8+i:00}h",16+step*i,146,step,25,14,Muted,false,Middle);
            Text(r,values[i].ToString(),16+step*i,124-85f*values[i]/values.Max(),step,21,15,"FFFFFF",true,Middle);
        }
    }
}
