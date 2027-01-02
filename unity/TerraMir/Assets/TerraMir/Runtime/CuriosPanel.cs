// Step U1270: the tab «Коллекции» of the page «Занятия» (what stands there: Core/Curios, its bowls, jars and wood: Core/Curioware): shelves with all that was caught, found, cooked, met and heard. A touch on a thing tells about it, or where a missing one
// is to be looked for, and leads to the pastime that brings it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // the pictures of all the shelves, each shelf seen from its own side; what is missing as a dark shape
    public sealed class Curiopics
    {
        public const int SIDE = 192; static readonly int[] TINTS = { 0, 1, 2, 3, 4, 0, 1, 5, 3, 2 }; readonly Dictionary<string, Pictures> all = new Dictionary<string, Pictures>(); Material plain, dark; Mesh last;
        Firepics fires; public static System.Func<int, bool, Texture> Arts; public Texture Of(Curios.Shelf s, int k) { if (s.Key == "art") return Arts?.Invoke(k, s.List[k].Has); if (s.Key == "sky") return (fires ??= new Firepics()).Of(k, s.List[k].Has ? TINTS[k] : Firepics.UNLIT); if (!all.TryGetValue(s.Key, out var p)) all[s.Key] = p = new Pictures(Shaped, (float)s.Turn, (float)s.Down, SIDE, false) { Floor = s.Key != "fish" }; return p.Get((s.List[k].Has ? "+" : "-") + s.List[k].Model); }
        (Mesh, Material) Shaped(string key)
        {
            if (plain == null) plain = Pictures.Paint(null, false); if (dark == null && plain != null) { dark = new Material(plain); dark.SetFloat("_Shade", .42f); } if (last != null) Object.Destroy(last); string type = key.Substring(1); bool grey = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            last = type.StartsWith("cut:") ? HeadlandArt.Shape(type, grey, (p, n, c, t) => Herds.Cutface(int.Parse(type.Substring(4)), p, n, c, t)) : HeadlandArt.Shape(type, grey, (p, n, c, t) => Herds.Shape(type, p, n, c, t)); return (last, key[0] == '+' ? plain : dark);
        }
        // one shelf at a time, so that no frame has to shape many things
        public void Update() { foreach (var p in all.Values) if (p.Busy) { p.Update(); break; } if (last != null) { Object.Destroy(last); last = null; } }
        public void Destroy() { fires?.Destroy(); fires = null; foreach (var p in all.Values) p.Destroy(); all.Clear(); if (last != null) Object.Destroy(last); if (plain != null) Object.Destroy(plain); if (dark != null) Object.Destroy(dark); }
    }

    public sealed partial class EarthTool
    {
        public const string CURIOS = "TerraMir.Curios"; Curios curios; Curiopics curioPics; readonly HashSet<string> curioFresh = new HashSet<string>(); int curioShelf = -1, curioOne; bool curioLooks, curioNew; static Texture2D curioWood, curioFade; GUIStyle curioTag, curioName; float curioU;

        Curios ReadCurios() { string Kept(string key) => PlayerPrefs.GetString(key, ""); var hoards = Hoards.Read(Kept(HOARDS)); return Curios.Of(Geodebook.Read(Kept(STONES)), Catch.Read(Kept(CAUGHT)), k => hoards.Of(k) is Hoards.Hoard h && h.Found, Berrybook.Read(Kept(BERRIES)), Jambook.Read(Kept(JAMS)), Mowbook.Read(Kept(MOWN)), View.Heard ?? new Fables.Heard(), Skybook.Read(Kept(SKYFIRE)), Honeybook.Read(Kept(HONEY)), Catbook.Read(Kept(CATS)), Woofbook.Read(Kept(DOGS)), Beaconbook.Read(Kept(BEACON)), Seekbook.Read(Kept(SEEK)), View.Art, Sandbook.Read(Kept(SAND)), Garlandbook.Read(Kept(GARLANDS)), Skimbook.Read(Kept(SKIMS))); }
        // the tab is opened: what is new since the last time is marked as long as one looks
        void OpenCurios() { curioLooks = true; Curiopics.Arts = ArtHung; curioNew = false; curios = ReadCurios(); curioFresh.Clear(); foreach (string m in curios.Fresh(PlayerPrefs.GetString(CURIOS, ""))) curioFresh.Add(m); if (curioFresh.Count > 0) { PlayerPrefs.SetString(CURIOS, curios.Seen); PlayerPrefs.Save(); } curioShelf = -1; }

        static Texture2D Curioboards() { if (curioWood != null) return curioWood; const int N = 256; curioWood = new Texture2D(N, N, TextureFormat.RGBA32, false) { name = "Shelf wood", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat }; curioWood.LoadRawTextureData(Curiowood.Boards(N, 2)); curioWood.Apply(false, true); return curioWood; }
        static Texture2D Curiofade() { if (curioFade != null) return curioFade; const int N = 16; var px = new byte[N * N * 4]; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) px[(y * N + x) * 4 + 3] = (byte)(255 * Mathf.Pow(y / (N - 1f), 1.8f)); curioFade = new Texture2D(N, N, TextureFormat.RGBA32, false) { name = "Shelf shade", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp }; curioFade.LoadRawTextureData(px); curioFade.Apply(false, true); return curioFade; }

        // the cabinet of one shelf: its back, the planks, what stands on them; true: that one was touched
        int DrawShelf(Curios.Shelf s, int which, Rect at, int across, float back, float front, float u)
        {
            int rows = (s.List.Count + across - 1) / across, hit = -1; var e = Event.current; float post = 9 * u, cell = (at.width - 2 * post) / across; bool paints = e.type == EventType.Repaint; var was = GUI.color; var wood = Curioboards(); float tile = 190 * u;
            void Wood(Rect r, float lit, float shift) { float high = Mathf.Min(1, r.height / tile); GUI.color = new Color(lit, lit * .985f, lit * .96f, was.a); GUI.DrawTextureWithTexCoords(r, wood, new Rect(0, (shift - Mathf.Floor(shift)) * (1 - high), Mathf.Min(1, r.width / tile), high)); }      /* the grain may be drawn out along a plank, but never repeats */ void Dye(Rect r, float red, float green, float blue, float alpha) { GUI.color = new Color(red, green, blue, alpha * was.a); GUI.DrawTexture(r, Texture2D.whiteTexture); } void Fade(Rect r, float alpha) { GUI.color = new Color(1, 1, 1, alpha * was.a); GUI.DrawTexture(r, Curiofade()); }
            if (paints) { Dye(new Rect(at.x + 2 * u, at.y + 3 * u, at.width, at.height), .20f, .11f, .04f, .28f); }
            for (int row = 0; row < rows; row++)
            {
                float y = at.y + row * (back + front), floor = y + back; int from = row * across, n = Mathf.Min(across, s.List.Count - from); float x0 = at.x + post + (at.width - 2 * post - n * cell) * .5f;
                if (paints)
                {
                    Wood(new Rect(at.x, y, at.width, back), .50f, which * .31f + row * .57f); Fade(new Rect(at.x + post, y, at.width - 2 * post, 30 * u), .46f); Wood(new Rect(at.x, floor - 5 * u, at.width, 6 * u), 1, which * .17f + row * .29f); Dye(new Rect(at.x, floor - 5 * u, at.width, 1.2f * u), 1, .93f, .76f, .55f); Wood(new Rect(at.x, floor + 1 * u, at.width, front - 1 * u), .80f, which * .23f + row * .41f); Dye(new Rect(at.x, floor + 1 * u, at.width, 1.2f * u), 1, .90f, .68f, .34f); Dye(new Rect(at.x, floor + front - 1.6f * u, at.width, 1.6f * u), .16f, .08f, .03f, .5f);
                }
                for (int k = 0; k < n; k++)
                {
                    int of = from + k; var c = s.List[of]; float pic = Mathf.Min(cell - 6 * u, back - 6 * u), mid = x0 + (k + .5f) * cell; bool hangs = s.Key == "fish" || s.Key == "art", mine = curioShelf == which && curioOne == of; var place = new Rect(x0 + k * cell, y, cell, back + front); curioPics ??= new Curiopics(); var tex = curioPics.Of(s, of);
                    if (paints)
                    {
                        if (mine) for (int g = 0; g < 20; g++) { float wide = back * (1.36f - .06f * g); GUI.color = new Color(1, .84f, .46f, .034f * was.a); GUI.DrawTexture(new Rect(mid - wide * .5f, y + (back - wide) * .5f, wide, wide), Swatch()); }
                        if (!hangs) { GUI.color = new Color(.10f, .05f, .02f, .34f * was.a); GUI.DrawTexture(new Rect(mid - pic * .40f, floor - 6.5f * u, pic * .80f, 7 * u), Swatch()); } GUI.color = was; if (tex != null) GUI.DrawTexture(new Rect(mid - pic * .5f, hangs ? y + (back - pic) * .5f : floor - 2 * u - pic * .975f, pic, pic), tex, ScaleMode.ScaleToFit, true);
                        string word = c.Has ? c.Name : "?"; float most = cell - 6 * u; int size = Lettering.Fit(curioTag, word, most - 8 * u, .55f); float tw = c.Has ? Mathf.Min(most, curioTag.CalcSize(new GUIContent(word)).x + 12 * u) : 24 * u; var tag = new Rect(mid - tw * .5f, floor + (front - 17 * u) * .5f + .5f * u, tw, 17 * u); Dye(new Rect(tag.x + .8f * u, tag.y + 1.4f * u, tw, tag.height), .13f, .06f, .02f, .42f); if (c.Has) Dye(tag, mine ? 1 : .965f, mine ? .90f : .915f, mine ? .62f : .795f, 1); else Dye(tag, .80f, .70f, .54f, .85f); GUI.color = was; GUI.Label(tag, word, curioTag); curioTag.fontSize = size;
                        if (curioFresh.Contains(c.Model)) { foreach (var (wide, hex) in new[] { (13f, 0xa5742a), (10f, 0xf3b93f) }) { GUI.color = new Color((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f, was.a); GUI.DrawTexture(new Rect(mid + pic * .40f - wide * u / 2, y + 12 * u - wide * u / 2, wide * u, wide * u), Swatch()); } GUI.color = was; }
                    }
                    if (GUI.Button(place, GUIContent.none, GUIStyle.none)) hit = of;
                }
            }
            if (paints) { foreach (float x in new[] { at.x, at.xMax - post }) { Wood(new Rect(x, at.y, post, at.height), .66f, .13f + x * .001f); Dye(new Rect(x + post - 1.2f * u, at.y, 1.2f * u, at.height), .16f, .08f, .03f, .40f); Dye(new Rect(x, at.y, 1.2f * u, at.height), 1, .90f, .68f, .22f); } Wood(new Rect(at.x - 3 * u, at.y - 5 * u, at.width + 6 * u, 8 * u), .96f, .7f); Dye(new Rect(at.x - 3 * u, at.y - 5 * u, at.width + 6 * u, 1.2f * u), 1, .93f, .76f, .55f); Dye(new Rect(at.x - 3 * u, at.y + 1.8f * u, at.width + 6 * u, 1.2f * u), .16f, .08f, .03f, .45f); }
            GUI.color = was; return hit;
        }

        // the whole tab; a pastime to go to, or null
        Freetime.Row? DrawCurios(Rect view, float u)
        {
            if (!curioLooks) OpenCurios(); if (curioTag == null || curioU != u) { curioU = u; curioTag = new GUIStyle(rowSub) { alignment = TextAnchor.MiddleCenter, wordWrap = false, fontSize = Mathf.RoundToInt(11.5f * u), padding = new RectOffset(0, 0, 0, 0) }; curioTag.normal.textColor = new Color(.24f, .15f, .07f); curioName = new GUIStyle(titleBeside) { wordWrap = false, alignment = TextAnchor.MiddleLeft, fontSize = Mathf.RoundToInt(18 * u) }; }
            const float HEAD = 42, BACK = 96, FRONT = 25, GAP = 16; Freetime.Row? go = null; if (curioShelf >= 0) { float high = 104 * u; go = CurioCard(new Rect(view.x, view.yMax - high, view.width, high), u); view.height -= high + 8 * u; }
            float w = Inner(view, jHigh, u), y = 0; int most = Mathf.Clamp(Mathf.FloorToInt((w - 18 * u) / (88 * u)), 3, 9); Draw(view, ref jScroll, 0, jHigh); jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, w, jHigh));
            y = DayAlbum(w, 0, view, u); if (y > 0) y += GAP * u;      // step U1279
            for (int i = 0; i < curios.Shelves.Count; i++)
            {
                var s = curios.Shelves[i]; int across = Curios.Across(s.List.Count, most), rows = (s.List.Count + across - 1) / across; float high = rows * (BACK + FRONT) * u, all = HEAD * u + high; if (y + all >= jScroll.y && y <= jScroll.y + view.height)
                {
                    GUI.Label(new Rect(3 * u, y, w * .6f, (HEAD - 10) * u), s.Title, curioName); TrophyChip(w, y, s.Key, s.Found, s.List.Count, u); string count = s.Full ? "всё собрано" : s.Found + " из " + s.List.Count; float cw = 110 * u; GUI.Label(new Rect(w - cw - 3 * u, y + 7 * u, cw, 20 * u), count, freeCount); Bar(new Rect(w - cw - 132 * u, y + 14 * u, 120 * u, 7 * u), s.Found / (float)s.List.Count);
                    int hit = DrawShelf(s, i, new Rect(3 * u, y + HEAD * u, w - 6 * u, high), across, BACK * u, FRONT * u, u); if (hit >= 0) { SoundView.Now?.Sounds.Tap(); if (curioShelf == i && curioOne == hit) curioShelf = -1; else { curioShelf = i; curioOne = hit; float low = y + HEAD * u + (hit / across + 1) * (BACK + FRONT) * u, seen = view.height - (curioShelf >= 0 ? 112 * u : 0); if (low > jScroll.y + seen) jScroll.y = low - seen + 6 * u; } }
                }
                y += all + GAP * u;
            }
            jHigh = y - GAP * u + 4 * u; GUI.EndScrollView(); return go;
        }
        GUIStyle freeCount => curioCount ??= new GUIStyle(rowSub) { alignment = TextAnchor.MiddleRight, wordWrap = false }; GUIStyle curioCount;

        // about the one that was touched
        Freetime.Row? CurioCard(Rect at, float u)
        {
            var s = curios.Shelves[curioShelf]; var c = s.List[curioOne]; GUI.Box(at, GUIContent.none, hintStyle); float pic = at.height - 12 * u, x = at.x + pic + 20 * u, bw = 132 * u; var tex = curioPics?.Of(s, curioOne); if (tex != null) GUI.DrawTexture(new Rect(at.x + 9 * u, at.y + 6 * u, pic, pic), tex, ScaleMode.ScaleToFit, true); Freetime.Row? row = null; string act = ""; if (freeRows != null) foreach (var r in freeRows) if (r.What == s.Way && r.Way != Freetime.Way.Wait) { row = r; act = r.Way == Freetime.Way.Go ? Freetime.Act(s.Way) : r.Way == Freetime.Way.Show ? "Показать" : r.Way == Freetime.Way.Build ? "Построить" : "Выбрать"; }
            float cross = 30 * u, tw = at.xMax - x - 14 * u - (row != null ? bw + 12 * u : cross); string name = c.Has ? c.Name : "Ещё не найдено"; int size = Lettering.Fit(curioName, name, tw); GUI.Label(new Rect(x, at.y + 9 * u, tw, 26 * u), name, curioName); curioName.fontSize = size; GUI.Label(new Rect(x, at.y + 36 * u, tw, 40 * u), (c.Has ? c.Says : c.Hint) + ((c.Has ? c.Says : c.Hint).EndsWith(".") || (c.Has ? c.Says : c.Hint).EndsWith("!") || (c.Has ? c.Says : c.Hint).EndsWith("?") ? "" : "."), freeWords); if (c.Much != "") GUI.Label(new Rect(x, at.yMax - 26 * u, tw, 18 * u), c.Much, freeCaps);
            if (Button(new Rect(at.xMax - cross - 6 * u, at.y + 7 * u, cross, 28 * u), "×")) { curioShelf = -1; SoundView.Now?.Sounds.Tap(); return null; } return row is Freetime.Row g && Act(new Rect(at.xMax - 12 * u - bw, at.yMax - 46 * u, bw, 37 * u), act) ? g : (Freetime.Row?)null;
        }
    }
}
