using UnityEngine;
namespace TerraMir
{
    // Shared nine-slice surfaces; created once, rather than allocating textures in OnGUI.
    public static class IslandUI
    {
        static Texture2D paper, teal, hover, brick, sheet, gold, coin;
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
        // step U711: what is there to be taken, in the colour of coins
        public static void Gold(GUIStyle s)
        {
            Style(s);
            if(gold==null) gold=Surface(new Color(1f,.84f,.42f,.98f));
            s.normal.background=s.hover.background=s.focused.background=gold;
        }
        public static Texture2D Coin()
        {
            if(coin!=null) return coin;
            const int n=48; coin=new Texture2D(n,n,TextureFormat.RGBA32,false); coin.name="Island UI coin"; coin.hideFlags=HideFlags.HideAndDontSave; coin.wrapMode=TextureWrapMode.Clamp;
            var px=new Color[n*n]; Color rim=new Color(.80f,.52f,.10f), face=new Color(1f,.80f,.25f), lit=new Color(1f,.93f,.58f);
            for(int y=0;y<n;y++) for(int x=0;x<n;x++)
            {
                float dx=x-23.5f, dy=y-23.5f, r=Mathf.Sqrt(dx*dx+dy*dy), up=Mathf.Clamp01(.5f+(dy-dx)/48f);
                Color c=Color.Lerp(face,lit,up*.7f); c=Color.Lerp(c,rim,Mathf.Clamp01(r-18.5f)); if(r>12.5f&&r<14.5f) c=Color.Lerp(c,rim,.45f);
                c.a=Mathf.Clamp01(23f-r); px[y*n+x]=c;
            }
            coin.SetPixels(px); coin.Apply(false,true); return coin;
        }
        // step U730: a picture of Core/Glyphs for a square of so many points; bright: on a pressed button
        static readonly System.Collections.Generic.Dictionary<(string, int, bool), Texture2D> glyphs = new System.Collections.Generic.Dictionary<(string, int, bool), Texture2D>();
        public static Texture2D Glyph(string name, int size, bool bright)
        {
            if (glyphs.TryGetValue((name, size, bright), out var t) && t != null) return t; if (glyphs.Count > 160) { foreach (var g in glyphs.Values) if (g != null) Object.Destroy(g); glyphs.Clear(); }
            var px = TerraMir.Core.Glyphs.Draw(name, size, bright ? TerraMir.Core.Glyphs.Bright : TerraMir.Core.Glyphs.Ink); if (px == null) return null;
            t = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Glyph " + name, hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp }; t.LoadRawTextureData(px); t.Apply(false, true); return glyphs[(name, size, bright)] = t;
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
