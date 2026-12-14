using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class TwinUi
{
    public const string Ink="192430", Card="263542", Muted="ADBFCE", Cyan="56BDFF", Green="5FE18C";
    static Sprite rounded;
    public static Color Tint(string hex)
    {
        ColorUtility.TryParseHtmlString("#"+hex, out var c);
        return c;
    }

    // A white nine-slice mask keeps the same corner radius at different sizes.
    public static Sprite Rounded
    {
        get
        {
            if (rounded) return rounded;
            var t = new Texture2D(32,32,TextureFormat.RGBA32,false);
            t.wrapMode = TextureWrapMode.Clamp;
            for(int y=0;y<32;y++)
            for(int x=0;x<32;x++)
            {
                float dx = Mathf.Max(0,Mathf.Abs(x-15.5f)-5.5f);
                float dy = Mathf.Max(0,Mathf.Abs(y-15.5f)-5.5f);
                t.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(10.5f-Mathf.Sqrt(dx*dx+dy*dy))));
            }
            t.Apply(false,true);
            rounded = Sprite.Create(t,new Rect(0,0,32,32),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,Vector4.one*12);
            return rounded;
        }
    }

    // Coordinates are in reference pixels from the parent's upper left.
    public static RectTransform RectAt(Transform parent,string name,float x,float y,float w,float h)
    {
        var r = (RectTransform)new GameObject(name,typeof(RectTransform)).transform;
        r.SetParent(parent,false);
        r.gameObject.layer = parent.gameObject.layer;
        r.anchorMin = r.anchorMax = r.pivot = Vector2.up;
        r.sizeDelta = new Vector2(w,h);
        r.anchoredPosition = new Vector2(x,-y);
        return r;
    }

    public static Image Box(Transform p,string name,float x,float y,float w,float h,string color,bool round=true)
    {
        var i=RectAt(p,name,x,y,w,h).gameObject.AddComponent<Image>();
        i.color=Tint(color);
        i.raycastTarget=false;
        if(round) { i.sprite=Rounded; i.type=Image.Type.Sliced; }
        return i;
    }

    public static TextMeshProUGUI Text(Transform p,string value,float x,float y,float w,float h,float size,
        string color="FFFFFF",bool bold=false,TextAlignmentOptions align=TextAlignmentOptions.MidlineLeft)
    {
        var t=RectAt(p,"Text",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
        t.fontSize=size;
        t.fontStyle=bold ? FontStyles.Bold : FontStyles.Normal;
        t.color=Tint(color);
        t.alignment=align;
        t.textWrappingMode=TextWrappingModes.NoWrap;
        t.enableAutoSizing=true;
        t.fontSizeMax=size;
        t.fontSizeMin=size*.72f;
        t.raycastTarget=false;
        t.text=value;
        return t;
    }

    public static Button Click(Image i,Action action)
    {
        i.raycastTarget=true;
        var b=i.gameObject.AddComponent<Button>();
        b.targetGraphic=i;
        b.navigation=new Navigation { mode=Navigation.Mode.None };
        var colors=b.colors;
        colors.highlightedColor=Tint("CDEAFF");
        colors.pressedColor=Tint("84BFEA");
        b.colors=colors;
        b.onClick.AddListener(()=>action());
        return b;
    }
}
