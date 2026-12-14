using UnityEngine;
using UnityEngine.UI;
using System.Linq;

// One mesh per chart; no textures or materials allocated per data point.
public class TwinChart : MaskableGraphic
{
    public int[] values;
    public Color[] palette;
    public bool donut;
    public float reveal = 1;
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (values == null || values.Length == 0) return;
        var rect = rectTransform.rect;
        void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color tint)
        {
            int n = vh.currentVertCount;
            foreach (Vector2 v in new[]{a,b,c,d}) vh.AddVert(v,tint,Vector2.zero);
            vh.AddTriangle(n,n+1,n+2);
            vh.AddTriangle(n,n+2,n+3);
        }
        if(donut)
        {
            float total=Mathf.Max(1,values.Sum()), angle=0;
            Vector2 Point(float degrees,float radius) => rect.center +
                new Vector2(Mathf.Sin(degrees*Mathf.Deg2Rad),Mathf.Cos(degrees*Mathf.Deg2Rad))*radius;
            for(int i=0;i<values.Length;i++)
            {
                float stop=angle+360*values[i]/total;
                for(float a=angle;a<stop-2;a+=3)
                {
                    float b=Mathf.Min(stop-2,a+3);
                    Quad(Point(a,48),Point(b,48),Point(b,65),Point(a,65),palette[i]);
                }
                angle=stop;
            }
            return;
        }
        float step=rect.width/values.Length, max=Mathf.Max(1,values.Max());
        for(int i=0;i<values.Length;i++)
        {
            float x=rect.xMin+step*(i+.18f), w=step*.64f, y=rect.yMin;
            float h=rect.height*values[i]*reveal/max;
            Quad(new Vector2(x,y),new Vector2(x,y+h),new Vector2(x+w,y+h),new Vector2(x+w,y),
                values[i]==max ? TwinUi.Tint("76E6BF") : color);
        }
    }
}
