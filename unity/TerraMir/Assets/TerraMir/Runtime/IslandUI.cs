using UnityEngine;
namespace TerraMir
{
    // Shared nine-slice surfaces; created once, rather than allocating textures in OnGUI.
    public static class IslandUI
    {
        static Texture2D paper, teal, hover, brick, sheet;
        public static readonly Color Ink = new Color(.13f,.25f,.26f);
        static Texture2D Surface(Color fill)
        {
            const int n = 32; var t = new Texture2D(n,n,TextureFormat.RGBA32,false);
            t.name = "Island UI surface"; t.hideFlags = HideFlags.HideAndDontSave;
            t.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color[n*n];
            for(int y=0;y<n;y++) for(int x=0;x<n;x++)
            {
                float dx=Mathf.Max(9-x,x-22), dy=Mathf.Max(9-y,y-22);
                float edge=Mathf.Sqrt(Mathf.Max(0,dx)*Mathf.Max(0,dx)+Mathf.Max(0,dy)*Mathf.Max(0,dy));
                float shade = Mathf.Lerp(.96f,1.03f,y/(float)(n-1));
                Color c=new Color(fill.r*shade,fill.g*shade,fill.b*shade,fill.a);
                if(edge>7.5f && edge<8.7f) c=Color.Lerp(c,new Color(.72f,.68f,.53f,c.a),.24f);
                c.a*=Mathf.Clamp01(9.5f-edge); pixels[y*n+x]=c;
            }
            t.SetPixels(pixels); t.Apply(false,true); return t;
        }
        // step U671: a message about something that did not work
        public static void Alarm(GUIStyle s)
        {
            if(brick==null) brick=Surface(new Color(.66f,.24f,.17f,1));
            s.normal.background=s.hover.background=s.active.background=s.focused.background=brick;
        }
        // step U671: a sheet is a shade darker than the buttons that lie on it
        public static void Sheet(GUIStyle s)
        {
            Style(s);
            if(sheet==null) sheet=Surface(new Color(.957f,.925f,.85f,.985f));
            s.normal.background=s.hover.background=s.active.background=s.focused.background=sheet;
        }
        public static void Style(GUIStyle s, bool active=false)
        {
            if(paper==null) paper=Surface(new Color(1f,.985f,.95f,.98f));
            if(teal==null) teal=Surface(new Color(.12f,.40f,.43f,1));
            if(hover==null) hover=Surface(new Color(.87f,.93f,.86f,1));
            s.border=new RectOffset(10,10,10,10);
            s.normal.background=active?teal:paper; s.hover.background=active?teal:hover;
            s.active.background=teal; s.focused.background=s.normal.background;
            s.normal.textColor=s.hover.textColor=s.focused.textColor=active?Color.white:Ink;
            s.active.textColor=Color.white;
        }
    }
}
