using UnityEngine;
namespace TerraMir
{
    // Shared nine-slice surfaces; created once for a screen, rather than allocating textures in OnGUI.
    public static class IslandUI
    {
        static Texture2D coin;
        public static readonly Color Ink = new Color(.13f,.25f,.26f);
        // step U828: the plates of Core/Plates, drawn once for the size of this screen
        static readonly System.Collections.Generic.Dictionary<TerraMir.Core.Plates.Look, (Texture2D Face, TerraMir.Core.Plates.Picture Of)> plates = new System.Collections.Generic.Dictionary<TerraMir.Core.Plates.Look, (Texture2D, TerraMir.Core.Plates.Picture)>(); static float unit;
        // before the styles are made: points of the screen to a point of the interface
        public static void Unit(float u) { if (paper == null) paper = Made("Island UI paper", PAPER, TerraMir.Core.Flourish.Paper(PAPER), TextureWrapMode.Repeat); if (unit == u) return; unit = u; foreach (var p in plates.Values) if (p.Face != null) Object.Destroy(p.Face); plates.Clear(); for (int k = 0; k < 2; k++) { if (twigs[k] != null) Object.Destroy(twigs[k]); twigs[k] = null; } }
        static Texture2D Plate(TerraMir.Core.Plates.Look look, GUIStyle s)
        {
            if (!plates.TryGetValue(look, out var p) || p.Face == null)
            {
                var o = TerraMir.Core.Plates.Draw(look, unit > 0 ? unit : 1); var t = new Texture2D(o.W, o.H, TextureFormat.RGBA32, false) { name = "Island UI plate", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp }; t.LoadRawTextureData(o.Px); t.Apply(false, true); o.Px = null; plates[look] = p = (t, o);
            }
            s.border = new RectOffset(p.Of.Side, p.Of.Side, p.Of.Up, p.Of.Low); s.overflow = new RectOffset(p.Of.OutSide, p.Of.OutSide, p.Of.OutUp, p.Of.OutLow); return p.Face;
        }
        // step U966 (Core/Flourish): a sheet with the threads of its paper; a large one has a twig round two corners of its frame
        static readonly Texture2D[] twigs = new Texture2D[2]; static Texture2D paper; const int PAPER = 512; const float WIDE = 300, TALL = 150;
        static Texture2D Made(string name, int n, byte[] px, TextureWrapMode wrap) { var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = name, hideFlags = HideFlags.HideAndDontSave, wrapMode = wrap }; t.LoadRawTextureData(px); t.Apply(false, true); return t; }
        public static void Lay(Rect r, GUIStyle sheet)
        {
            GUI.Box(r, GUIContent.none, sheet); if (Event.current.type != EventType.Repaint) return; if (paper == null) return;
            float u = unit > 0 ? unit : 1, rim = Mathf.Round(2 * u); var inner = new Rect(r.x + rim, r.y + rim, r.width - 2 * rim, r.height - 2 * rim); GUI.BeginGroup(inner); for (float y = 0; y < inner.height; y += PAPER) for (float x = 0; x < inner.width; x += PAPER) GUI.DrawTexture(new Rect(x, y, PAPER, PAPER), paper); GUI.EndGroup();
            if (r.width < WIDE * u || r.height < TALL * u) return; for (int k = 0; k < 2; k++)
            {
                if (twigs[k] == null) { var px = TerraMir.Core.Flourish.Twig(u, k == 1, k == 1, out int n); twigs[k] = Made("Island UI twig", n, px, TextureWrapMode.Clamp); }
                float side = twigs[k].width, off = TerraMir.Core.Flourish.OUT * u; GUI.DrawTexture(k == 0 ? new Rect(Mathf.Round(r.x - off), Mathf.Round(r.y - off), side, side) : new Rect(Mathf.Round(r.xMax + off - side), Mathf.Round(r.yMax + off - side), side, side), twigs[k]);
            }
        }
        // step U967 (Core/Vista): the strait painted at the head of a sheet that greets the player
        static Texture2D head;
        public static void Head(Rect r)
        {
            if (Event.current.type != EventType.Repaint) return; float u = unit > 0 ? unit : 1, rim = Mathf.Round(1.5f * u); int w = Mathf.RoundToInt(r.width - 2 * rim), h = Mathf.RoundToInt(r.height - rim); if (w < 8 || h < 8) return;
            if (head == null || head.width != w || head.height != h) { if (head != null) Object.Destroy(head); head = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "Island UI head", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp }; head.LoadRawTextureData(TerraMir.Core.Vista.Draw(w, h, 6 * u)); head.Apply(false, true); }
            GUI.DrawTexture(new Rect(Mathf.Round(r.x) + rim, Mathf.Round(r.y) + rim, w, h), head);
        }
        static void All(GUIStyle s, TerraMir.Core.Plates.Look look, Color ink) { var t = Plate(look, s); s.normal.background = s.hover.background = s.active.background = s.focused.background = t; s.normal.textColor = s.hover.textColor = s.active.textColor = s.focused.textColor = ink; }
        // the trough of a bar, what is filled of it, a wooden frame round a picture
        public static void Bar(GUIStyle s, int what) => All(s, what == 0 ? TerraMir.Core.Plates.Groove : what == 1 ? TerraMir.Core.Plates.Fill : TerraMir.Core.Plates.Full, Ink);
        public static void Rim(GUIStyle s) => All(s, TerraMir.Core.Plates.Rim, Ink);
        public static void Halo(GUIStyle s) => All(s, TerraMir.Core.Plates.Halo, Ink);
        // the bars beside the lists and the line where a name is written: Unity's own are dark and thin
        public static void Rails(float u)
        {
            var skin = GUI.skin; int wide = Mathf.RoundToInt(8 * u), least = Mathf.RoundToInt(10 * u);
            All(skin.verticalScrollbar, TerraMir.Core.Plates.Groove, Ink); skin.verticalScrollbar.fixedWidth = wide; skin.verticalScrollbar.margin = new RectOffset(Mathf.RoundToInt(4 * u), 0, 0, 0); skin.verticalScrollbar.padding = new RectOffset(0, 0, 0, 0);
            All(skin.verticalScrollbarThumb, TerraMir.Core.Plates.Thumb, Ink); skin.verticalScrollbarThumb.fixedWidth = wide; skin.verticalScrollbarThumb.padding = new RectOffset(0, 0, least, least);
            Card(skin.textField); skin.textField.padding = new RectOffset(least, least, Mathf.RoundToInt(6 * u), Mathf.RoundToInt(6 * u)); skin.settings.cursorColor = Ink; skin.settings.selectionColor = new Color(.55f, .78f, .78f);
        }
        // step U671: a message about something that did not work
        public static void Alarm(GUIStyle s) => All(s, TerraMir.Core.Plates.Brick, Color.white);
        // a message
        public static void Note(GUIStyle s) => All(s, TerraMir.Core.Plates.Note, Color.white);
        // what lies on a sheet and is not pressed
        public static void Card(GUIStyle s) => All(s, TerraMir.Core.Plates.Card, Ink);
        // step U711: what is there to be taken, in the colour of coins
        public static void Gold(GUIStyle s) { Style(s); s.normal.background = s.hover.background = s.focused.background = Plate(TerraMir.Core.Plates.Gold, s); }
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
        public static void Sheet(GUIStyle s) => All(s, TerraMir.Core.Plates.Sheet, Ink);
        public static void Style(GUIStyle s, bool active=false)
        {
            Texture2D face = Plate(active ? TerraMir.Core.Plates.Teal : TerraMir.Core.Plates.Paper, s), hover = active ? face : Plate(TerraMir.Core.Plates.Green, s);
            s.normal.background=face; s.hover.background=hover; s.active.background=Plate(TerraMir.Core.Plates.Pressed, s); s.focused.background=face;
            s.normal.textColor=s.hover.textColor=s.focused.textColor=active?Color.white:Ink;
            s.active.textColor=Color.white;
        }
    }
}
