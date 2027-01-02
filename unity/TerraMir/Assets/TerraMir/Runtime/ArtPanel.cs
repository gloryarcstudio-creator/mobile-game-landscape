// Step U1283: «Картина своей рукой» (Core/Sketches, Core/Watercolour, Core/Artbook; its things: Core/Artware). On a table lie twelve sheets with pencil drawings. One of them is painted with the box of paints: a touch lets a
// wash run over a part of the drawing, a finger that is drawn along leaves a stroke. A finished picture is framed, a neighbour says something about it, and it goes onto the easel in the village or into the folder.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // everything that lies on the table, as textures, painted beside the game one after the other
    public sealed class Artprints
    {
        readonly Dictionary<string, Texture2D> has = new Dictionary<string, Texture2D>(); readonly List<(string Key, Artbook.Picture Of)> asked = new List<(string, Artbook.Picture)>(); Task<(byte[], int, int)> work; string comes;
        // key: what it is; of: the picture, where the key speaks of one
        public Texture Of(string key, Artbook.Picture of = null)
        {
            if (has.TryGetValue(key, out var t)) return t; if (key != comes && !asked.Exists(a => a.Key == key)) asked.Add((key, of == null ? null : new Artbook.Picture { Id = of.Id, Sheet = of.Sheet, Deeds = of.Deeds })); if (Distant.Beside) return null; Update(); return has.TryGetValue(key, out t) ? t : null;
        }
        public const int SMALL = 320, LARGE = 768, TILE = 192;
        static (byte[], int, int) Paint(string key, Artbook.Picture of)
        {
            int at = key.IndexOf(':'), k = 0; string what = at < 0 ? key : key.Substring(0, at); if (at > 0) int.TryParse(key.Substring(at + 1).Split(':')[0], out k); int High(int wide) => (int)System.Math.Round(wide * Sketch.HIGH / Sketch.WIDE);
            switch (what)
            {
                case "pale": return (Watercolour.Pale(k, SMALL), SMALL, High(SMALL));
                case "sample": return (Watercolour.Sample(k, SMALL).Px, SMALL, High(SMALL));
                case "small": return (Watercolour.Of(of.Sheet, SMALL, of.Deeds).Px, SMALL, High(SMALL));
                case "large": return (Watercolour.Of(of.Sheet, LARGE, of.Deeds).Px, LARGE, High(LARGE));
                case "shown": return (Artware.Hung(k % 3, Watercolour.Sample(k, SMALL).Px, SMALL, High(SMALL), TILE), TILE, TILE);
                case "hung": return (Artware.Hung(of.Sheet % 3, Watercolour.Of(of.Sheet, SMALL, of.Deeds).Px, SMALL, High(SMALL), TILE), TILE, TILE);
                case "bare": return (Artware.Hung(k % 3, new Watercolour(k, SMALL).Px, SMALL, High(SMALL), TILE), TILE, TILE);
                case "pan": return (Artware.Pan(k), Artware.PAN, Artware.PAN);
                case "blot": return (Artware.Blot(k), Artware.BLOT, Artware.BLOT);
                case "brush": return (Artware.Brush(k, false), Artware.BRUSHW, Artware.BRUSHH);
                case "hair": return (Artware.Brush(k, true), Artware.BRUSHW, Artware.BRUSHH);
                case "held": return (Artware.Held(k, false), Artware.HELD, Artware.HELD);
                case "tip": return (Artware.Held(k, true), Artware.HELD, Artware.HELD);
                case "frame": return (Artware.Frame(k), Artware.FRAMEW, Artware.FRAMEH);
                case "jar": return (Artware.Jar(), Artware.JARW, Artware.JARH);
                case "table": return (Artware.Table(), Artware.TABLEW, Artware.TABLEH);
                case "shade": return (Artware.Shade(), Artware.SHADE, Artware.SHADE);
                case "ring": return (Artware.Ring(), Artware.RING, Artware.RING);
                default: var size = key.Split(':'); int w = int.Parse(size[1]), h = int.Parse(size[2]); return (Artware.Tin(w, h), w, h);
            }
        }
        public void Update()
        {
            do
            {
                if (work != null)
                {
                    if (!work.IsCompleted) return; if (work.Status == TaskStatus.RanToCompletion) { var (px, w, h) = work.Result; var t = new Texture2D(w, h, TextureFormat.RGBA32, true) { name = comes, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; var all = new Color32[w * h]; for (int q = 0; q < all.Length; q++) all[q] = new Color32(px[q * 4], px[q * 4 + 1], px[q * 4 + 2], px[q * 4 + 3]); t.SetPixels32(all); t.Apply(true, true); has[comes] = t; }
                    else Debug.LogError("TerraMir: " + comes + " was not painted: " + work.Exception?.InnerException?.Message); work = null; comes = null;
                }
                if (asked.Count == 0) return; var (key, of) = asked[0]; asked.RemoveAt(0); comes = key; work = Distant.Beside ? Task.Run(() => Paint(key, of)) : Task.FromResult(Paint(key, of));
            } while (!Distant.Beside);
        }
        public void Forget(string key) { if (has.TryGetValue(key, out var t)) { Object.Destroy(t); has.Remove(key); } asked.RemoveAll(a => a.Key == key); }
        public void Destroy() { foreach (var t in has.Values) Object.Destroy(t); has.Clear(); asked.Clear(); work = null; comes = null; }
    }

    public sealed partial class EarthTool
    {
        public const string ART = "TerraMir.Art"; const int SHEETS = 0, PAINTS = 1, FRAMED = 2, FOLDER = 3; const float NEARER = 2.3f;
        bool artOn, artPress, artDrags, artTwo, artLooks, artBin, artKnows, artDirty; int artPage, artSheet, artPaint = Sketches.AZURE, artThick = 1, artBrush = 1, artCell = -1, artFace = -1; float artFrom, artZoom = 1, artSaved, artTook, artU, artScroll, artSounds; Vector2 artMid = new Vector2(.5f, .5f), artDown, artNow, artPinch;
        Watercolour artPaper; Task<Watercolour> artComes; Texture2D artTex; Artprints prints; Artbook.Picture artOf, artShown; List<Watercolour.Deed> artBefore; string artWords = ""; Rect artAt; GUIStyle artName, artNote, artSmall, artCaps;
        Artbook Book1 => View.Art;

        void ArtKeep() { PlayerPrefs.SetString(ART, Book1.Saved); PlayerPrefs.Save(); artDirty = false; artSaved = Time.unscaledTime; }
        List<int> Easels() => View.Easels();

        // cell: the easel whose card was touched, −1: whichever is free
        void PlayArt(int cell = -1)
        {
            if (Book1 == null) return; var all = Easels(); if (all.Count == 0) { ShelfOf(Folk.T_EASEL); return; }
            selB = null; ClosePlace(); artOn = true; artCell = cell; artFrom = Time.unscaledTime; artPage = SHEETS; artLooks = false; prints ??= new Artprints(); SoundView.Now?.Sounds.Tap(); ArtSorted(); Played(Amusements.Do.Paint);
        }
        // easels and houses that are no longer there have given their pictures back
        void ArtSorted() { if (Book1 == null) return; var at = Easels(); if (Book1.Sorted(c => at.Contains(c), id => View.Sites.List.Exists(b => b.Pic == id))) ArtKeep(); foreach (var b in View.Sites.List) if (b.Pic > 0 && (Book1.Of(b.Pic) == null || Book1.Of(b.Pic).Cell != Artbook.GIVEN)) b.Pic = 0; }
        // on the shelf «Ваши картины» of the collections: the latest of each drawing, or the bare sheet
        Texture ArtHung(int sheet, bool has) { prints ??= new Artprints(); var p = has ? Book1?.Last(sheet) : null; return p != null ? prints.Of("hung:" + p.Id, p) : prints.Of((has ? "shown:" : "bare:") + sheet); }
        void ArtTo(int page) { artPage = page; if (artGives != null) { artGives = null; giftOpen = false; giftTo = null; } artFrom = Time.unscaledTime; artBin = false; artLooks = false; artPress = artDrags = false; }
        // away from the table: what has been begun stays as it is
        void ArtClose() { ArtDraft(); ArtDrop(); artOn = false; artPress = artDrags = false; SoundView.Now?.Sounds.Tap(); }
        bool ArtBack() { if (artGives != null) { artGives = null; giftOpen = false; giftTo = null; SoundView.Now?.Sounds.Tap(); } else if (artPage == PAINTS) { ArtDraft(); ArtDrop(); artOf = null; ArtTo(SHEETS); SoundView.Now?.Sounds.Tap(); } else if (artPage == SHEETS) ArtClose(); else { ArtTo(artPage == FRAMED && artOf == null && Book1.All.Count > 0 ? FOLDER : SHEETS); SoundView.Now?.Sounds.Tap(); } return true; }
        void ArtDraft()
        {
            if (artPaper == null || artPage != PAINTS) return; artPaper.End(); string deeds = artPaper.Saved; if (artOf != null) { if (deeds != "" && deeds != artOf.Deeds) { artOf.Deeds = deeds; ArtFresh(artOf); } } else { Book1.Keep(artSheet, deeds); prints.Forget("small:" + (1000 + artSheet)); } ArtKeep();
        }
        void ArtDrop() { artPaper = null; artComes = null; artBefore = null; if (artTex != null) { Object.Destroy(artTex); artTex = null; } }
        void ArtFresh(Artbook.Picture p) { foreach (string what in new[] { "small:", "large:", "hung:" }) prints?.Forget(what + p.Id); View.ArtChanged(p); }

        // a sheet is laid on the table: as it was left, or bare; of: a picture from the folder goes on
        void ArtBegin(int sheet, Artbook.Picture of = null)
        {
            ArtDrop(); artSheet = sheet; artOf = of; artZoom = 1; artMid = new Vector2(.5f, .5f); string deeds = of != null ? of.Deeds : Book1.Drafts.TryGetValue(sheet, out string d) ? d : ""; Watercolour Make() { var w = new Watercolour(sheet, Artprints.LARGE) { Steps = true }; return deeds == "" ? w : w.Painted(Watercolour.Read(deeds)); }
            artComes = Distant.Beside ? Task.Run(Make) : Task.FromResult(Make()); ArtTo(PAINTS); SoundView.Now?.Hiss(2600, 1400, .28f, .020f, .8f); SoundView.Now?.Sounds.Set();
        }
        void ArtFinish()
        {
            if (artPaper == null) return; artPaper.End(); string deeds = artPaper.Saved; if (deeds == "") return; Artbook.Picture p; if (artOf != null) { p = artOf; p.Deeds = deeds; p.Day = Daynumber(); ArtFresh(p); } else { if (Book1.Full) { Toast("В папке уже " + Artbook.MOST + " картин. Уберите одну, и эта ляжет на её место", true, 4); ArtDraft(); ArtDrop(); ArtTo(FOLDER); return; } p = Book1.Finish(artSheet, deeds, Daynumber()); prints.Forget("small:" + (1000 + artSheet)); }
            var most = artPaper.Most(); int seed = p.Id * 7 + deeds.Length; artWords = Artbook.Says(most, p.Sheet, seed); artFace = View.Folk != null && View.Folk.People.Count > 0 ? (seed * 31 & 0x7fffffff) % View.Folk.People.Count : -1; ArtKeep(); ArtDrop(); artOf = null; artShown = p; ArtTo(FRAMED); SoundView.Now?.Sounds.Found();
        }
        // from the folder: the words of today's guest
        void ArtShow(Artbook.Picture p) { artShown = p; var sheet = new Watercolour(p.Sheet, 160).Painted(Watercolour.Read(p.Deeds)); int seed = p.Id * 7 + Daynumber(); artWords = Artbook.Says(sheet.Most(), p.Sheet, seed); artFace = View.Folk != null && View.Folk.People.Count > 0 ? (seed * 31 & 0x7fffffff) % View.Folk.People.Count : -1; artOf = null; ArtTo(FRAMED); SoundView.Now?.Sounds.Tap(); }
        // onto an easel: the one that was touched, else one without a picture of the player's, the nearest
        void ArtStand(Artbook.Picture p)
        {
            var all = Easels(); if (all.Count == 0) { ArtClose(); ShelfOf(Folk.T_EASEL); return; } int best = all.Contains(artCell) ? artCell : -1; if (best < 0) { float least = float.MaxValue; foreach (int c in all) { float far = Mathf.Abs(c % View.Land.W - Rig.tx) + Mathf.Abs(c / View.Land.W - Rig.tz) + (Book1.At(c) != null ? 1000 : 0); if (far < least) { least = far; best = c; } } }
            Book1.Stand(p, best); ArtKeep(); ArtDrop(); artOn = false; View.Decor.Pose(best, out double x, out _, out double z, out _); Rig.FlyTo((float)x, (float)z, 9); SoundView.Now?.Sounds.Done(); Toast("«" + Artbook.Name(p.Sheet) + "» стоит на мольберте. Коснитесь его, чтобы позвать соседей", false, 4);
        }

        // each frame: what was painted comes onto the table, the wash runs on
        void ArtTurn()
        {
            prints?.Update(); ArtRings(); if (!artOn) return; if (artComes != null && artComes.IsCompleted) { if (artComes.Status == TaskStatus.RanToCompletion) { artPaper = artComes.Result; artPaper.Changed = true; } else Debug.LogError("TerraMir: the sheet was not drawn: " + artComes.Exception?.InnerException?.Message); artComes = null; }
            if (artPaper == null) return; if (artPaper.Runs) artPaper.Step(Mathf.Min(.05f, Time.unscaledDeltaTime)); if (artTex == null) artTex = new Texture2D(artPaper.W, artPaper.H, TextureFormat.RGBA32, false) { name = "Watercolour", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; if (artPaper.Changed) { artPaper.Changed = false; artTex.LoadRawTextureData(artPaper.Px); artTex.Apply(false); }
            if (Input.touchCount >= 2) { Vector2 a = Input.GetTouch(0).position, b = Input.GetTouch(1).position, mid = (a + b) * .5f; mid.y = Screen.height - mid.y; var now = new Vector2((a - b).magnitude, 0); if (!artTwo) { artTwo = true; if (artDrags) artPaper.Lift(); artPress = artDrags = false; artPinch = now; artNow = mid; } else { ArtZoom(artZoom * now.x / Mathf.Max(1, artPinch.x), mid); artMid -= new Vector2((mid.x - artNow.x) / (artAt.width * artZoom), (mid.y - artNow.y) / (artAt.height * artZoom)); ArtHold(); artPinch = now; artNow = mid; } } else artTwo = false;
            if (artDirty && !artPress && Time.unscaledTime - artSaved > 8 && artPage == PAINTS && !artPaper.Runs) ArtDraft();
        }
        // nearer to the sheet, so that this point of the screen stays where it is
        void ArtZoom(float zoom, Vector2 about) { zoom = Mathf.Clamp(zoom, 1, 4); var in1 = new Vector2((about.x - artAt.x) / artAt.width - .5f, (about.y - artAt.y) / artAt.height - .5f); artMid += in1 * (1 / artZoom - 1 / zoom); artZoom = zoom; ArtHold(); }
        void ArtHold() { float h = .5f / artZoom; artMid = new Vector2(Mathf.Clamp(artMid.x, h, 1 - h), Mathf.Clamp(artMid.y, h, 1 - h)); }
        // a point of the screen on the sheet
        (double X, double Y) ArtPoint(Vector2 m) => ((artMid.x + ((m.x - artAt.x) / artAt.width - .5f) / artZoom) * Sketch.WIDE, (artMid.y + ((m.y - artAt.y) / artAt.height - .5f) / artZoom) * Sketch.HIGH);

        // ---- drawing
        void ArtStyles(float u)
        {
            DayStyles(u); CardStyles(u); ShownStyles(u); if (artName != null && artU == u) return; artU = u; artName = new GUIStyle(GUI.skin.label) { font = Lettering.Title, fontSize = Mathf.RoundToInt(15.5f * u), alignment = TextAnchor.MiddleCenter, wordWrap = false, padding = new RectOffset(0, 0, 0, 0) }; artName.normal.textColor = new Color(1, .965f, .87f);
            artCaps = new GUIStyle(rowSub) { fontSize = Mathf.RoundToInt(11.5f * u), fontStyle = FontStyle.Bold, wordWrap = false, padding = new RectOffset(0, 0, 0, 0) }; artNote = new GUIStyle(dayText) { alignment = TextAnchor.MiddleLeft, wordWrap = true, fontSize = Mathf.RoundToInt(15 * u) }; artSmall = new GUIStyle(dayText) { alignment = TextAnchor.MiddleCenter, wordWrap = false, fontSize = Mathf.RoundToInt(12.5f * u), padding = new RectOffset(0, 0, 0, 0) };
        }
        static Color Hex(int c, float a = 1) => new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f, a);
        void Laid1(Rect r, Texture tex, Color by) { if (tex == null || Event.current.type != EventType.Repaint) return; var was = GUI.color; GUI.color = new Color(by.r, by.g, by.b, by.a * was.a); GUI.DrawTexture(r, tex, ScaleMode.StretchToFill, true); GUI.color = was; }
        void Laid1(Rect r, Texture tex) => Laid1(r, tex, Color.white);
        // a sheet of paper on the table
        void Sheeted(Rect r, Texture tex, float u, float alpha = 1)
        {
            float s = Mathf.Min(r.width, r.height) * .05f + 5 * u; Laid1(new Rect(r.x - s * 1.15f + 1.5f * u, r.y - s * 1.0f + 4 * u, r.width + s * 2.3f, r.height + s * 2.1f), prints.Of("shade"), new Color(1, 1, 1, .62f * alpha)); Laid1(new Rect(r.x - 1 * u, r.y - 1 * u, r.width + 2 * u, r.height + 2 * u), Texture2D.whiteTexture, new Color(.90f, .86f, .76f, alpha)); if (tex != null) Laid1(r, tex, new Color(1, 1, 1, alpha)); else Laid1(r, Texture2D.whiteTexture, new Color(.985f, .965f, .91f, alpha));
        }
        // a picture in its frame: how high it all is
        static float FrameWide(float high) => high * Artware.FRAMEW / Artware.FRAMEH;
        void Frame1(Rect r, int wood, Texture tex, float u)
        {
            float s = r.height * .05f + 4 * u; Laid1(new Rect(r.x - s + 2 * u, r.y - s * .8f + 5 * u, r.width + s * 2, r.height + s * 1.9f), prints.Of("shade"), new Color(1, 1, 1, .8f)); Laid1(r, prints.Of("frame:" + wood)); var at = new Rect(r.x + r.width * (float)Artware.WINX, r.y + r.height * (float)Artware.WINY, r.width * (float)Artware.WINW, r.height * (float)Artware.WINH); if (tex != null) Laid1(at, tex); else Laid1(at, Texture2D.whiteTexture, new Color(.985f, .965f, .91f));
        }

        void DrawArt(float u, float left, float right, float top, float bottom)
        {
            ArtStyles(u); prints ??= new Artprints(); var was = GUI.color; Laid1(new Rect(0, 0, Screen.width, Screen.height), prints.Of("table") ?? Curioboards()); float come = Mathf.Clamp01((Time.unscaledTime - artFrom) / .28f); come = 1 - (1 - come) * (1 - come); GUI.color = new Color(1, 1, 1, .35f + .65f * come);
            switch (artPage) { case SHEETS: ArtSheets(u, left, right, top, bottom, come); break; case PAINTS: ArtPaints(u, left, right, top, bottom); break; case FRAMED: ArtFramed(u, left, right, top, bottom, come); break; default: ArtFolder(u, left, right, top, bottom, come); break; } GUI.color = was;
        }
        void ArtHead(string words, float u, float left, float right, float top) { int size = landTitle.fontSize; landTitle.fontSize = Mathf.RoundToInt(27 * u); Written(new Rect(left, top, right - left, 36 * u), words, landTitle, GUI.color.a, 1.5f * u); landTitle.fontSize = size; }
        // so many in rows that each is as large as can be; w: how wide for one that is high
        static (int Across, float High) ArtGrid(int n, float wide, float high, float ratio, float gapX, float gapY) { int best = 1; float most = 0; for (int a = 1; a <= n; a++) { int rows = (n + a - 1) / a; float h = Mathf.Min((high - gapY * rows) / rows, (wide - gapX * (a - 1)) / a / ratio); if (h > most + .5f) { most = h; best = a; } } return (best, most); }

        // the sheets to choose from
        void ArtSheets(float u, float left, float right, float top, float bottom, float come)
        {
            ArtHead("Картина своей рукой", u, left, right, top + 2 * u); float y0 = top + 50 * u, foot = 54 * u, gapX = 18 * u, gapY = 27 * u, ratio = (float)(Sketch.WIDE / Sketch.HIGH); var (across, high) = ArtGrid(Sketches.N, right - left - 24 * u, bottom - foot - y0, ratio, gapX, gapY); float w = high * ratio; int rows = (Sketches.N + across - 1) / across; float x0 = (left + right - across * w - (across - 1) * gapX) * .5f, y1 = y0 + (bottom - foot - y0 - rows * (high + gapY)) * .5f;
            for (int k = 0; k < Sketches.N; k++)
            {
                var r = new Rect(x0 + k % across * (w + gapX), y1 + k / across * (high + gapY) + (1 - come) * (10 + 5 * (k / across)) * u, w, high); bool begun = Book1.Drafts.TryGetValue(k, out string deeds); var last = begun ? null : Book1.Last(k); var tex = begun ? prints.Of("small:" + (1000 + k), new Artbook.Picture { Id = 1000 + k, Sheet = k, Deeds = deeds }) : last != null ? prints.Of("small:" + last.Id, last) : prints.Of("pale:" + k); Sheeted(r, tex ?? prints.Of("pale:" + k), u);
                string name = Sketches.NAMES[k]; int size = Lettering.Fit(artName, name, w); GUI.Label(new Rect(r.x - 6 * u, r.yMax + 3 * u, r.width + 12 * u, 21 * u), name, artName); artName.fontSize = size; if (begun) ArtTag(new Rect(r.xMax - 84 * u, r.y + 7 * u, 90 * u, 20 * u), "Продолжить", 0x1f8f8f, u); else if (Book1.Done(k)) ArtTag(new Rect(r.xMax - 64 * u, r.y + 7 * u, 70 * u, 20 * u), "Готово", 0xb0762c, u);
                if (GUI.Button(new Rect(r.x, r.y, r.width, r.height + 24 * u), GUIContent.none, GUIStyle.none) && come > .5f) { ArtBegin(k); return; }
            }
            float kh = 44 * u; if (Key(new Rect(left, bottom - kh, 132 * u, kh), "prev", "На карту")) { ArtClose(); return; } if (Book1.All.Count > 0 && Key(new Rect(right - 176 * u, bottom - kh, 176 * u, kh), "card", "Мои картины · " + Book1.All.Count)) { ArtTo(FOLDER); SoundView.Now?.Sounds.Tap(); }
        }
        void ArtTag(Rect r, string word, int hex, float u) { Laid1(new Rect(r.x + 1 * u, r.y + 2 * u, r.width, r.height), Texture2D.whiteTexture, new Color(.1f, .05f, .02f, .3f)); Laid1(r, Texture2D.whiteTexture, Hex(hex)); var c = artSmall.normal.textColor; artSmall.normal.textColor = Color.white; GUI.Label(r, word, artSmall); artSmall.normal.textColor = c; }

        // the sheet, the box, the brushes
        void ArtPaints(float u, float left, float right, float top, float bottom)
        {
            float room = bottom - top, side = 46 * u, gap = 12 * u, least = 286 * u, ratio = (float)(Sketch.WIDE / Sketch.HIGH), high = Mathf.Min(room, (right - left - side - 2 * gap - least) / ratio), w = high * ratio, spare = Mathf.Max(0, right - left - side - 2 * gap - w - 330 * u); artAt = new Rect(left + side + gap + spare * .35f, top + (room - high) * .5f, w, high); var e = Event.current;
            Sheeted(artAt, null, u); if (artTex != null && artPaper != null && e.type == EventType.Repaint) { float h = .5f / artZoom; GUI.DrawTextureWithTexCoords(artAt, artTex, new Rect(artMid.x - h, 1 - artMid.y - h, 2 * h, 2 * h)); } bool ready = artPaper != null;
            // the keys at the left
            float kx = left, ky = top, ks = side; bool Small(string glyph, string tip, bool on, bool can) { bool hit = Key(new Rect(kx, ky, ks, ks), glyph, "", on, can, tip: tip); ky += ks + 8 * u; return hit; }
            if (Small("prev", "К рисункам", false, true)) { ArtBack(); return; } ky += 6 * u; if (Small("undo", "Шаг назад", false, ready && (artPaper.Deeds.Count > 0 || artBefore != null))) { if (artPaper.Deeds.Count == 0 && artBefore != null) { artPaper.Painted(artBefore); artBefore = null; } else artPaper.Undo(); artDirty = true; SoundView.Now?.Hiss(1500, 2300, .16f, .014f, 1); }
            if (Small("look", "Ближе", artZoom > 1.01f, ready)) { if (artZoom > 1.01f) { artZoom = 1; artMid = new Vector2(.5f, .5f); } else ArtZoom(NEARER, artDown != default && artAt.Contains(artDown) ? artDown : artAt.center); } if (artSheet != Sketches.EMPTY && Small("card", "Образец", artLooks, true)) artLooks = !artLooks; if (Small("bin", "Начать заново", artBin, ready && artPaper.Deeds.Count > 0)) artBin = !artBin;
            if (artBin && ready) { float bw = 236 * u; var at = new Rect(left + ks + 8 * u, ky - ks - 8 * u - 22 * u, bw, 88 * u); GUI.Box(at, GUIContent.none, hintStyle); drawn.Add(at); GUI.Label(new Rect(at.x + 14 * u, at.y + 8 * u, bw - 28 * u, 26 * u), "Смыть всю краску?", artNote); if (Act(new Rect(at.x + 12 * u, at.y + 40 * u, 102 * u, 36 * u), "Смыть")) { artBefore = new List<Watercolour.Deed>(artPaper.Deeds); artPaper.Clear(); artBin = false; artDirty = true; SoundView.Now?.Hiss(700, 2100, .5f, .03f, .7f); return; } if (Button(new Rect(at.x + 122 * u, at.y + 40 * u, 102 * u, 36 * u), "Оставить")) { artBin = false; return; } }

            // the box of paints
            float bx = artAt.xMax + gap + spare * .15f, free = right - bx, pan = Mathf.Min(54 * u, (room - 30 * u) / 7.35f), step = pan * 1.05f, tw = step * 2 + 26 * u, th = step * 7 + 26 * u; var tin = new Rect(bx, top + (room - th) * .5f, tw, th); Laid1(tin, prints.Of("tin:" + Mathf.RoundToInt(tw / u * .9f) + ":" + Mathf.RoundToInt(th / u * .9f)));
            for (int k = 0; k < Watercolour.WATER; k++) { var r = new Rect(tin.x + 13 * u + k % 2 * step + (step - pan) * .5f, tin.y + 13 * u + k / 2 * step + (step - pan) * .5f, pan, pan); Laid1(r, prints.Of("pan:" + k)); if (artPaint == k) { float o = 2.5f * u; Laid1(new Rect(r.x - o, r.y - o, r.width + 2 * o, r.height + 2 * o), prints.Of("ring")); } if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { artPaint = k; artTook = Time.unscaledTime; SoundView.Now?.Sounds.Cell(); SoundView.Now?.Hiss(900, 1500, .12f, .012f, 1); } }
            // the jar, the brushes, how thick
            float cx = tin.xMax + 12 * u, cw = Mathf.Min(right - cx, 168 * u), y = tin.y + 2 * u, jh = Mathf.Min(92 * u, th * .24f), jw = jh * Artware.JARW / Artware.JARH; bool water = artPaint == Watercolour.WATER; var ink = water ? 0xbfe3ea : Watercolour.HEX[artPaint]; var jar = new Rect(cx + (cw - jw) * .5f, y, jw, jh); if (water) { float o = 7 * u; Laid1(new Rect(jar.x - o, jar.y - o * .6f, jar.width + 2 * o, jar.height + 1.4f * o), prints.Of("ring")); } Laid1(jar, prints.Of("jar")); if (GUI.Button(jar, GUIContent.none, GUIStyle.none)) { artPaint = Watercolour.WATER; artTook = Time.unscaledTime; SoundView.Now?.Hiss(500, 1700, .30f, .026f, .7f); SoundView.Now?.Sounds.Press(Sound.Feel.Cell); }
            y += jh + 4 * u; string told = water ? "Чистая вода" : Watercolour.PAINTS[artPaint]; int fs = Lettering.Fit(artName, told, cw); GUI.Label(new Rect(cx, y, cw, 22 * u), told, artName); artName.fontSize = fs; y += 27 * u; float bh = Mathf.Min(cw * Artware.BRUSHH / Artware.BRUSHW, (th * .36f) / 3);
            for (int k = 0; k < 3; k++) { var r = new Rect(cx, y, cw, bh); bool on = artBrush == k; if (on) Laid1(new Rect(r.x - 3 * u, r.y, r.width + 6 * u, r.height), Plated(), new Color(1, .96f, .84f, .34f)); float o = on ? -2 * u : 7 * u; var at = new Rect(r.x + o, r.y + 1 * u, bh * Artware.BRUSHW / Artware.BRUSHH * .98f, bh - 2 * u); at.width = Mathf.Min(at.width, cw - o); Laid1(at, prints.Of("brush:" + k), new Color(1, 1, 1, on ? 1 : .86f)); var hair = Color.Lerp(Hex(0xb58a58), Hex(ink), on ? 1 : 0); Laid1(at, prints.Of("hair:" + k), hair); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { artBrush = k; SoundView.Now?.Sounds.Tap(); } y += bh + 3 * u; }
            y += 5 * u; float d = Mathf.Min(46 * u, cw / 3.3f); for (int k = 0; k < 3; k++) { var c = new Vector2(cx + cw * (k + .5f) / 3, y + d * .5f); var r = new Rect(c.x - d / 2, c.y - d / 2, d, d); bool on = artThick == k; Laid1(new Rect(r.x - 2 * u, r.y - 2 * u, r.width + 4 * u, r.height + 4 * u), Swatch(), on ? new Color(.99f, .97f, .90f, 1) : new Color(.97f, .93f, .83f, .55f)); var own = Hex(ink); float l = k == 0 ? .58f : k == 1 ? .26f : 0; Laid1(new Rect(r.x + d * .14f, r.y + d * .14f, d * .72f, d * .72f), prints.Of("blot:" + k), Color.Lerp(own, new Color(1, .985f, .95f), l)); if (on) Laid1(new Rect(r.x - 4 * u, r.y - 4 * u, d + 8 * u, d + 8 * u), ArtRound(), Hex(0x1f8f8f)); if (!water && GUI.Button(r, GUIContent.none, GUIStyle.none)) { artThick = k; SoundView.Now?.Sounds.Tap(); } } y += d + 1 * u;
            GUI.Label(new Rect(cx, y, cw, 18 * u), water ? "Вода снимает краску" : artThick == 0 ? "Побольше воды" : artThick == 1 ? "В самый раз" : "Погуще", artSmallOn()); float fh = 46 * u, fw = Mathf.Min(cw, 150 * u); if (Key(new Rect(cx + (cw - fw) * .5f, tin.yMax - fh - 2 * u, fw, fh), "tick", "Готово", true, ready && artPaper.Deeds.Count > 0)) { ArtFinish(); return; }
            // the sample, the first words
            if (artLooks) { float sh = high * .36f; var r = new Rect(artAt.x + 12 * u, artAt.y + 12 * u, sh * ratio, sh); Sheeted(r, prints.Of("sample:" + artSheet), u); drawn.Add(r); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { artLooks = false; return; } }
            if (ready && artPaper.Deeds.Count == 0 && !artPress && !artLooks && artBefore == null) ArtSays(artSheet == Sketches.EMPTY ? "Ведите пальцем по листу: останется мазок. Касание зальёт весь лист" : "Коснитесь рисунка: краска разольётся до его линий. Ведите пальцем, и останется мазок", u); else if (ready && artPaper.Full) ArtSays("На листе уже столько мазков, что новым не лечь. Пора закончить картину", u);
            if (ready) ArtHand(u); if (artComes != null) ArtSays("Достаём лист…", u);
        }
        GUIStyle artSmallLight; GUIStyle artSmallOn() { artSmallLight ??= new GUIStyle(artSmall); artSmallLight.fontSize = artSmall.fontSize; artSmallLight.normal.textColor = new Color(1, .955f, .85f, .92f); return artSmallLight; }
        static Texture2D artPlate, artRing; static Texture2D Plated() { if (artPlate != null) return artPlate; const int N = 64; var px = new byte[N * N * 4]; for (int q = 0; q < N * N; q++) { float x = Mathf.Abs(q % N + .5f - N / 2f) / (N / 2f), y = Mathf.Abs(q / N + .5f - N / 2f) / (N / 2f), a = Mathf.Clamp01((1 - x) * 4) * Mathf.Clamp01((1 - y) * 2.4f); px[q * 4] = px[q * 4 + 1] = px[q * 4 + 2] = 255; px[q * 4 + 3] = (byte)(255 * a * a * (3 - 2 * a)); } return artPlate = Sprite(px, N, N, "Brush place"); }
        static Texture2D ArtRound() { if (artRing != null) return artRing; const int N = 128; var px = new byte[N * N * 4]; for (int q = 0; q < N * N; q++) { float x = q % N + .5f - N / 2f, y = q / N + .5f - N / 2f, far = Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 58) - 3.4f; px[q * 4] = px[q * 4 + 1] = px[q * 4 + 2] = 255; px[q * 4 + 3] = (byte)(255 * Mathf.Clamp01(.5f - far)); } return artRing = Sprite(px, N, N, "Ring"); }
        void ArtSays(string words, float u) { float w = Mathf.Min(artAt.width - 30 * u, 470 * u), h = 44 * u; var r = new Rect(artAt.center.x - w / 2, artAt.yMax - h - 12 * u, w, h); GUI.Box(r, GUIContent.none, hintStyle); var a = artNote.alignment; int size = artNote.fontSize; artNote.alignment = TextAnchor.MiddleCenter; artNote.fontSize = Mathf.RoundToInt(13.5f * u); GUI.Label(new Rect(r.x + 12 * u, r.y, r.width - 24 * u, r.height), words, artNote); artNote.alignment = a; artNote.fontSize = size; }

        // the finger on the sheet
        void ArtHand(float u)
        {
            var e = Event.current; if (artTwo) return; bool up = e.type == EventType.MouseUp || e.rawType == EventType.MouseUp;
            if (e.type == EventType.MouseDown && artAt.Contains(e.mousePosition)) { foreach (var q in drawn) if (q.Contains(e.mousePosition)) return; if (artPaper.Full) { SoundView.Now?.Sounds.Bad(); return; } artPress = true; artDrags = false; artDown = artNow = e.mousePosition; artBin = false; e.Use(); return; }
            if (artPress && e.type == EventType.MouseDrag)
            {
                artNow = e.mousePosition; if (!artDrags && (artNow - artDown).magnitude > 7 * u) { var (x, y) = ArtPoint(artDown); artDrags = artPaper.Begin(x, y, artPaint, artThick, artBrush); if (!artDrags) artPress = false; else { artBefore = null; SoundView.Now?.Sounds.Press(Sound.Feel.Tap); } }
                if (artDrags) { var (x, y) = ArtPoint(artNow); artPaper.Go(x, y); if (Time.unscaledTime > artSounds) { artSounds = Time.unscaledTime + .16f; SoundView.Now?.Hiss(1500 - artBrush * 380, 1200 - artBrush * 300, .20f, .007f + .003f * artBrush, .8f); } } e.Use();
            }
            else if (artPress && up)
            {
                artPress = false; if (artDrags) { artDrags = false; artPaper.Lift(); } else { var (x, y) = ArtPoint(artDown); (x, y) = artPaper.Meant(x, y, 7 * u / (artAt.width * artZoom) * Sketch.WIDE); if (artPaper.Wash(x, y, artPaint, artThick)) { artBefore = null; SoundView.Now?.Hiss(420, 1300, .55f, .022f, .6f); SoundView.Now?.Sounds.Press(Sound.Feel.Cell); } } artDirty = true; artNow = e.mousePosition; if (e.type != EventType.Used) e.Use();
            }
            if (artPress && e.type == EventType.Repaint) { float s = (artBrush == 2 ? 190 : 170) * u; var r = new Rect(artNow.x - s * (float)Artware.HELDX, artNow.y - s * (float)Artware.HELDY, s, s); Laid1(r, prints.Of("held:" + artBrush)); Laid1(r, prints.Of("tip:" + artBrush), Hex(artPaint == Watercolour.WATER ? 0xbfe3ea : Watercolour.HEX[artPaint])); } else if (e.type == EventType.Repaint) { prints.Of("held:" + artBrush); prints.Of("tip:" + artBrush); }
        }

        // in its frame, with what a neighbour says
        void ArtFramed(float u, float left, float right, float top, float bottom, float come)
        {
            var p = artShown; if (p == null) { ArtTo(SHEETS); return; } float room = bottom - top, high = Mathf.Min(room - 8 * u, (right - left - 330 * u) * Artware.FRAMEH / Artware.FRAMEW), w = FrameWide(high), side = Mathf.Min(360 * u, right - left - w - 30 * u), x0 = (left + right - w - 30 * u - side) * .5f; var r = new Rect(x0, top + (room - high) * .5f + (1 - come) * 26 * u, w, high); Frame1(r, p.Sheet % 3, prints.Of("large:" + p.Id, p) ?? prints.Of("small:" + p.Id, p), u);
            float x = r.xMax + 30 * u, y = top + Mathf.Max(8 * u, (room - 396 * u) * .42f); string name = "«" + Artbook.Name(p.Sheet) + "»"; landTitle.alignment = TextAnchor.MiddleLeft; int was = landTitle.fontSize; landTitle.fontSize = Mathf.RoundToInt(29 * u); Lettering.Fit(landTitle, name, side, .6f); Written(new Rect(x, y, side, 40 * u), name, landTitle, GUI.color.a, 1.5f * u); landTitle.fontSize = was; landTitle.alignment = TextAnchor.MiddleCenter; y += 41 * u; var light = artSmallOn(); light.alignment = TextAnchor.MiddleLeft; GUI.Label(new Rect(x + 2 * u, y, side, 20 * u), Daycard.Written(p.Day) + (p.Cell >= 0 ? " · стоит на мольберте" : p.Cell == Artbook.GIVEN ? " · висит у соседей" : ""), light); light.alignment = TextAnchor.MiddleCenter; y += 34 * u;
            if (artFace >= 0 && View.Folk != null && artFace < View.Folk.People.Count)
            {
                float d = 66 * u, bh = 92 * u; var bubble = new Rect(x + d * .5f, y, side - d * .5f, bh); GUI.Box(bubble, GUIContent.none, hintStyle); GUI.Label(new Rect(bubble.x + d * .5f + 14 * u, y + 9 * u, bubble.width - d * .5f - 26 * u, 18 * u), Folk.Name(artFace).ToUpper(), artCaps); GUI.Label(new Rect(bubble.x + d * .5f + 14 * u, y + 28 * u, bubble.width - d * .5f - 26 * u, bh - 36 * u), artWords, artNote);
                if (Event.current.type == EventType.Repaint) { var c = new Vector2(x + d * .5f, y + bh * .5f); foreach (var (wide, hex) in new[] { (d + 7 * u, 0xa5742a), (d + 4 * u, 0xfdf6e3), (d, 0xbfe0dc) }) Laid1(new Rect(c.x - wide / 2, c.y - wide / 2, wide, wide), Racedot, Hex(hex)); if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); Laid1(new Rect(c.x - d * .46f, c.y - d * .48f, d * .92f, d * .92f), folkView != null ? folkView.Face(artFace) : null); } y += bh + 20 * u;
            }
            float kh = 44 * u, kw = Mathf.Min(side, 244 * u); void Next() => y += kh + 8 * u; if (giftOpen && artGives == p) { DrawGift(null, u, left, right, bottom, art: p); if (!artOn || Key(new Rect(right - 132 * u, bottom - 44 * u, 132 * u, 44 * u), "prev", "Назад")) { giftOpen = false; giftTo = null; artGives = null; } return; } if (p.Cell == Artbook.GIVEN) { if (Key(new Rect(x, y, kw, kh), "eye", "Зайти посмотреть", true)) { ArtVisit(p); return; } Next(); if (Key(new Rect(x, y, kw, kh), "down", "Вернуть в папку")) ArtBackhome(p); } else if (p.Cell < 0) { if (Key(new Rect(x, y, kw, kh), "up", "На мольберт", true)) { ArtStand(p); return; } } else { if (View.Vernissage != null && Key(new Rect(x, y, kw, kh), "people", "Позвать соседей", true)) { int cell = p.Cell; ArtClose(); PlayShow(cell); return; } Next(); float half = (kw - 8 * u) * .5f; if (Key(new Rect(x, y, half, kh), "down", "Снять", tip: "Снять с мольберта")) { Book1.Down(p); ArtKeep(); SoundView.Now?.Sounds.Set(); return; } if (Key(new Rect(x + half + 8 * u, y, half, kh), "gift", "Подарить", tip: "Подарить соседям")) { ArtGive(p); return; } } Next(); if (p.Cell < 0 && p.Cell != Artbook.GIVEN) { if (Key(new Rect(x, y, kw, kh), "gift", "Подарить соседям")) { ArtGive(p); return; } Next(); }
            if (Key(new Rect(x, y, kw, kh), "brush", "Дорисовать")) { ArtBegin(p.Sheet, p); return; } Next(); float kh2 = (kw - 8 * u) * .5f; if (Key(new Rect(x, y, kh2, kh), "prev", "Рисунки", tip: "К рисункам")) { ArtTo(SHEETS); SoundView.Now?.Sounds.Tap(); return; } if (Key(new Rect(x + kh2 + 8 * u, y, kh2, kh), "card", "Папка", tip: "В папку")) { ArtTo(FOLDER); SoundView.Now?.Sounds.Tap(); return; }
        }

        // all that were painted
        void ArtFolder(float u, float left, float right, float top, float bottom, float come)
        {
            ArtHead("Мои картины", u, left, right, top + 2 * u); int n = Book1.All.Count; float y0 = top + 48 * u, foot = 54 * u, gapX = 22 * u, gapY = 28 * u, ratio = Artware.FRAMEW / (float)Artware.FRAMEH; if (n == 0) { ArtTo(SHEETS); return; } var (across, high) = ArtGrid(Mathf.Max(n, 6), right - left - 20 * u, bottom - foot - y0, ratio, gapX, gapY); high = Mathf.Min(high, 232 * u); float w = high * ratio; int rows = (n + across - 1) / across; float y1 = y0 + (bottom - foot - y0 - rows * (high + gapY)) * .5f;
            for (int k = 0; k < n; k++)
            {
                var p = Book1.All[k]; int row = k / across, many = Mathf.Min(across, n - row * across); float x0 = (left + right - many * w - (many - 1) * gapX) * .5f; var r = new Rect(x0 + k % across * (w + gapX), y1 + row * (high + gapY) + (1 - come) * 12 * u, w, high); Frame1(r, p.Sheet % 3, prints.Of("small:" + p.Id, p), u); string name = Artbook.Name(p.Sheet); int size = Lettering.Fit(artName, name, w); GUI.Label(new Rect(r.x - 8 * u, r.yMax + 3 * u, r.width + 16 * u, 21 * u), name, artName); artName.fontSize = size; if (p.Cell >= 0) ArtTag(new Rect(r.xMax - 100 * u, r.y + 8 * u, 104 * u, 20 * u), "На мольберте", 0x1f8f8f, u); else if (p.Cell == Artbook.GIVEN) ArtTag(new Rect(r.xMax - 84 * u, r.y + 8 * u, 88 * u, 20 * u), "У соседей", 0xb0622a, u);
                if (artBin) { var b = new Rect(r.center.x - 62 * u, r.center.y - 20 * u, 124 * u, 40 * u); if (Act(b, "Убрать")) { foreach (string what in new[] { "small:", "large:", "hung:" }) prints.Forget(what + p.Id); foreach (var at in View.Sites.List) if (at.Pic == p.Id) at.Pic = 0; Book1.Away(p); ArtKeep(); if (Book1.All.Count == 0) ArtTo(SHEETS); SoundView.Now?.Sounds.Set(); return; } } else if (GUI.Button(r, GUIContent.none, GUIStyle.none) && come > .5f) { ArtShow(p); return; }
            }
            float kh = 44 * u; if (Key(new Rect(left, bottom - kh, 148 * u, kh), "prev", "К рисункам")) { ArtTo(SHEETS); SoundView.Now?.Sounds.Tap(); return; } GUI.Label(new Rect(left, bottom - kh, right - left, kh), n - Book1.Given + " из " + Artbook.MOST + (Book1.Given > 0 ? ", ещё " + Book1.Given + " у соседей" : ""), artSmallOn()); if (Key(new Rect(right - 176 * u, bottom - kh, 176 * u, kh), "bin", artBin ? "Ничего не убирать" : "Убрать лишнее", artBin)) { artBin = !artBin; SoundView.Now?.Sounds.Tap(); }
        }
    }
}
