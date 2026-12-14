using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static TwinUi;

public partial class FactoryTwin
{
    void BuildChrome()
    {
        var nav=root.Find("NavigationBar");
        // Pins sit below all panels in the draw order.
        var layer=RectAt(root,"Facility markers",0,0,0,0);
        layer.anchorMin=Vector2.zero;
        layer.anchorMax=Vector2.one;
        layer.SetAsFirstSibling();
        for(int i=0;i<Stations.Length;i++)
        {
            int n=i;
            var pin=Control(layer,Stations[n].title,null,0,0,132,40,()=>Go(View.Zones,n),"115B9CEF").rectTransform;
            pin.anchorMin=pin.anchorMax=Vector2.zero;
            pin.pivot=new Vector2(.5f,0);
            Icon(pin,"Status",58,43,16,Cyan);
            pins.Add(pin);
        }
        var bubble=Box(layer,"Facility tooltip",0,0,290,76,"152333F0");
        tooltip=bubble.rectTransform;
        tooltip.anchorMin=tooltip.anchorMax=Vector2.zero;
        tooltip.pivot=new Vector2(.5f,0);
        Icon(tooltip,"Status",14,15,14,Green);
        Text(tooltip,"Factory   /   View interior",38,6,244,31,19,"FFFFFF",true);
        Text(tooltip,$"{Stations.Sum(s=>s.Visits):N0} visits   |   {Stations.Sum(s=>s.People)} people inside",14,37,262,29,17,Muted);
        Click(bubble,()=>Go(View.Interior));

        top=Box(nav,"Site header",24,16,root.rect.width-48,64,"14202DF7").rectTransform;
        Icon(top,"Factory",18,12,40,Cyan);
        Text(top,"KLOUDSPOT",72,4,205,33,23,"FFFFFF",true);
        title=Text(top,"",73,34,205,23,16,Muted);
        var info=Box(top,"Outdoor weather",0,0,484,54,Card);
        info.rectTransform.anchorMin=info.rectTransform.anchorMax=info.rectTransform.pivot=new Vector2(1,.5f);
        info.rectTransform.anchoredPosition=new Vector2(-10,0);
        weatherSymbol=RectAt(info.transform,"Condition",7,7,40,40);
        outdoor=Text(info.transform,"",50,2,418,28,19,"FFFFFF",true);
        source=Text(info.transform,"",51,29,421,21,15,Muted);
        Click(info,weather.Refresh);
        clock=Text(top,"",0,0,125,40,22,"FFFFFF",true,Middle);
        clock.rectTransform.anchorMin=clock.rectTransform.anchorMax=clock.rectTransform.pivot=new Vector2(1,.5f);
        clock.rectTransform.anchoredPosition=new Vector2(-507,0);

        var facility=Box(nav,"Facility summary",24,94,356,106,"162331ED");
        sensors=facility.rectTransform;
        facility.transform.SetParent(root.Find("HomeView"),false);
        Text(facility.transform,"INDOOR SENSORS    /    SAMPLE",15,9,330,24,15,Muted,true);
        Text(facility.transform,"24.2°C    46% RH    525 ppm CO2",15,34,330,30,19,"FFFFFF",true);
        Text(facility.transform,$"Occupancy   {Stations.Sum(s=>s.People)} / {Stations.Sum(s=>s.capacity)}      Footfall   {Stations.Sum(s=>s.Visits):N0}",15,66,332,28,17,Cyan);

        dock=Box(nav,"View selector",0,0,644,76,"13202DFB").rectTransform;
        dock.anchorMin=dock.anchorMax=dock.pivot=new Vector2(.5f,0);
        string[] labels={"Home","Interior","Zones","CCTV"};
        string[] icons={"Home","Interior","Occupancy","Camera"};
        for(int i=0;i<4;i++)
        {
            int n=i;
            tabs.Add(Control(dock,labels[i],icons[i],10+157*i,10,152,56,
                ()=>Go((View)n, n<2?0:Selected)));
        }
        restore=Control(nav,"Show panel","Interior",0,0,178,50,()=>TogglePanel(false),"126EB7");
        restore.rectTransform.anchorMin=restore.rectTransform.anchorMax=restore.rectTransform.pivot=Vector2.one;
        restore.rectTransform.anchoredPosition=new Vector2(-24,-98);
        var strip=Box(nav,"Camera readout",24,98,412,48,"13202DF5");
        Icon(strip.transform,"Status",16,17,14,"FF6868");
        feedText=Text(strip.transform,"",42,0,355,48,18,"FFFFFF",true);
    }

    RectTransform weatherSymbol;
    void ShowWeather()
    {
        outdoor.text=weather.Summary;
        source.text=config.site+"    /    "+(weather.Loading?"Updating...":weather.Source);
        foreach(Transform old in weatherSymbol) Destroy(old.gameObject);
        int c=weather.Code;
        if(c<0) { Icon(weatherSymbol,"Temperature",4,4,32,Cyan); return; }
        if(c<3)
        {
            Icon(weatherSymbol,"Status",3,3,28,weather.Daylight?"FFCF55":"D5E5FF");
            if(!weather.Daylight) Icon(weatherSymbol,"Status",10,0,24,Card);
        }
        if(c==0) return;
        Icon(weatherSymbol,"Status",14,7,21,"CCDEED");
        Box(weatherSymbol,"Cloud",5,16,33,13,"CCDEED");
        if(c>=95) Icon(weatherSymbol,"Power",13,23,18,"FFCF55");
        else if(c>=51)
            for(int i=0;i<3;i++) Icon(weatherSymbol,"Status",9+i*10,32,5,Cyan);
        else if(c>=45) Box(weatherSymbol,"Mist",6,33,30,3,Muted,false);
    }
}
