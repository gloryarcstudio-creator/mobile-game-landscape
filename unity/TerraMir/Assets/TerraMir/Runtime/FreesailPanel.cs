// Step U1258: «Под своим парусом» by the keys of «Ваша лодка», on the page «Занятия» and in «Пока ждёте» (Core/Freesail). One looks over the stern of the own boat; it sails to where the finger lies on the water. While it lies still the finger
// turns the view. Above is the key of the sea chart (Core/Seachart): a sheet on which everything that has been seen from the boat is drawn; a touch on it chooses a place, and the boat sails there by itself. Nothing is paid for it.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Freeview : Yardview
    {
        public int Met = -1;      // an entry of the notebook that is met on the way, −1: nobody
        readonly LandView view; public Freeview(LandView view, Building at) { this.view = view; At = at; Times = "TerraMir.Undersail"; Hint = "Держите палец на воде там, куда плыть"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .3 }; }
        public override double[] Seen(int k) => new double[] { 0, .5, 0 };
        public override float Wide(int k, bool upright) => 1.7f;
        public override string Name(int k) { var c = view.Freesail; if (c.Angled1) return view.Boatcast.Headline(); if (c.Ashores) return c.Ph is "figure" or "show" or "fly" ? "«" + c.Hoard.Name + "»" : c.Ph is "rise" or "lid" or "open" ? "Сундук!" : "Клад на берегу"; return c.Now != null ? c.Now.Name : Met >= 0 ? view.Notebook.List[Met].n : "Лодка " + c.Me.Craft.Called; }
        public override string Says(int k)
        {
            var c = view.Freesail; if (c.Angled1) return view.Boatcast.Tells(); if (c.Ashores) return c.Ph switch { "moor" => "Лодка подходит к берегу", "out" => "Соседи сходят на берег с лопатой", "dig" => "Касайтесь песка, и работа пойдёт быстрее", "rise" => "Лопата стукнула о крышку", "lid" => "Коснитесь сундука, чтобы открыть", "open" => "Что же там внутри?", "figure" or "show" or "fly" => "Резная фигура для носа лодки. Найдено " + c.Hoards.Found + " из " + Figureheads.Count, _ => "Все возвращаются в лодку" };
            if (c.Now != null) return c.Now.Says; if (Met >= 0) return SightTouch.Brief(view.Notebook.List[Met].h); if (c.Halts) return "Проведите пальцем, чтобы осмотреться"; if (c.Way != null) return "Лодка идёт по карте. Коснитесь воды, чтобы свернуть"; if (c.Bites != null && c.Guests.Count > 0) return "Вода так и кипит! Здесь можно порыбачить"; if (c.Beach != null) return c.Guests.Count == 0 ? "Крестик рядом, но копать сейчас некому" : "Крестик совсем рядом. Можно высадиться и копать"; if (!c.Steered) return Hint; if (c.Sailed % 30 > 22) return "Всё, что видно с лодки, появляется на вашей карте";
            var all = new List<string>(); foreach (var f in c.Guests) all.Add(Folk.Name(view.Folk.People.IndexOf(f))); return all.Count == 0 ? "Лодочник держит парус, а вы ведёте" : all.Count == 1 ? "С вами плывёт " + all[0] : "С вами плывут " + string.Join(", ", all.GetRange(0, all.Count - 1)) + " и " + all[all.Count - 1];
        }
        public override IEnumerable<Folk.Person> People(int k) { var c = view.Freesail; if (c.Angled1) yield return view.Boatcast.Angler; else if (c.Teller != null) yield return c.Teller; else foreach (var f in c.Guests) yield return f; }
        public override void Watched(bool on) { if (on) return; view.Freesail.End(); view.Touch?.Close(); NotebookView.Afar = false; }
    }

    public sealed partial class EarthTool
    {
        public const string CHART = "TerraMir.Chart", HOARDS = "TerraMir.Hoards"; Hoards.Hoard seaHoard; float beachNext; bool beached; readonly float[] freeGlass = new float[8]; float freeFrom, freeAbout, freeNews, freeSaved, freeAsks, freeMeets; string freeTells; GUIStyle freeCall; float freeCallU; bool freeTurns; Vector2 freeAt; readonly HashSet<int> freeHad = new HashSet<int>();

        void PlayFreesail()
        {
            var c = View.Freesail; var b = View.Boatberth; if (!CanRace) { Toast("Лодке пока негде встать на якорь", false, 3); return; } if (View.Cruise != null && View.Cruise.On || View.Landfall != null && View.Landfall.Boat != "") { Toast("Лодка в пути. Подождите, пока она вернётся", false, 3); return; }
            var quay = b.Quay; ClosePlace(); HushStroll(); selB = null; View.Picked = null; View.PickedKid = null; if (!c.Begin(quay, b.Px, b.Pz, View.Ownboat)) { Toast("Здесь мало открытой воды", false, 3); return; }
            if (View.Homecoming != null && View.Homecoming.St == "come") View.Homecoming.Vanish(); SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Freesail); walker = null; walkerKid = null; beast = null; Draws.Mate = null; yard = new Freeview(View, quay); yardNext = 0; campLand = 0; freeFrom = Time.unscaledTime; freeAbout = 0; freeTells = null; freeTurns = raceHeld = false; freeAsks = 6; freeHad.Clear(); seaOpen = false; freeSaved = Time.unscaledTime; BeginAngling(View.Boatcast); View.Lantern?.With(null, null, null); c.Heard = Sailed;
            yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(FreeAlong, View.Open, yardSeat); Rig.Scope = _ => { }; Rig.Sudden(); InkChart();
        }
        void LeaveFreesail() { if (!(yard is Freeview)) return; View.Freesail.Heard = null; KeepChart(); View.Freesail.End(); Rig.Glass = null; Rig.Lensing = 0; Rig.Scope = null; raceHeld = freeTurns = seaOpen = false; }
        void KeepChart() { freeSaved = Time.unscaledTime; PlayerPrefs.SetString(CHART, View.Freesail.Chart.Saved); PlayerPrefs.SetString(HOARDS, View.Freesail.Hoards.Saved); PlayerPrefs.Save(); }
        void Sailed(string what)
        {
            var s = SoundView.Now; var c = View.Freesail; yardNext = 0; void Tells(string t) { freeTells = t; freeNews = Time.unscaledTime; } switch (what)
            {
                case "cross": s?.Sounds.Found(); Tells("На карте появился крестик!"); KeepChart(); break; case "land": s?.Sounds.Ok(); freeTells = null; freeAbout = 0; seaOpen = false; break; case "open": s?.Sounds.Pop(); break; case "stroke": break;
                case "figure": s?.Sounds.Fanfare(); Tells("Клад найден!"); KeepChart(); break; case "bow": s?.Sounds.Set(); KeepBoat(); Tells("Фигура на носу лодки"); break; case "kept": s?.Sounds.Tap(); Tells("Поставить можно в «Ваша лодка»"); break;
                case "ground": s?.Sounds.Found(); Tells("Рыбное место!"); KeepChart(); break; case "place": s?.Sounds.Found(); Tells("Новое место на карте"); KeepChart(); break; case "sight": s?.Sounds.Tap(); break; case "there": s?.Sounds.Ok(); Tells("Приплыли"); freeAbout = 0; break; case "full": s?.Sounds.Fanfare(); Tells("Морская карта готова!"); KeepChart(); break;
            }
        }
        void FreeAlong(double[] at)
        {
            var c = View.Freesail; if (c == null || !c.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); if (!c.Halts) freeAbout *= Mathf.Exp(-3 * dt); c.Eye(dt, freeGlass, freeAbout); Rig.Lensing = .8f; Rods(View.Boatcast, dt, freeGlass); Rig.Glass = freeGlass; yardSeat.Set(c.Me.Bx, LandShape.WATER + .4, c.Me.Bz, .4, LandShape.WATER - 1, c.Me.Helm.Yaw, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0; NotebookView.Afar = true;
            if (c.Ashores) { raceHeld = false; yardSeat.Least = .3; } else if (raceHeld && !seaOpen) { var p = Onwater(raceAt); c.Steer(p.x, p.y); } else c.Steer(null, null); if (!seaOpen) Encounters(dt); if (Time.unscaledTime - freeSaved > 20) KeepChart();
        }
        // dolphins, pelicans, a raft: whoever is in the picture near the boat while nobody tells of a place; each of them once on a trip
        void Encounters(float dt)
        {
            var c = View.Freesail; var t = View.Touch; if (t == null || !(yard is Freeview y)) return; if (y.Met >= 0) { if (t.K == y.Met && !t.Lost && (freeMeets -= dt) > 0 && c.Now == null && TerraMath.JsHypot(t.X - c.Me.Bx, t.Z - c.Me.Bz) < 12) return; y.Met = -1; yardNext = 0; if (t.K >= 0) t.Close(); freeAsks = 5; return; }
            if (c.Idle && (freeAsks -= dt) <= 0) { freeAsks = 1.6f; t.Answer = Encountered; t.Another(k => !freeHad.Contains(k) && Cruise.LIFE.Contains(View.Notebook.List[k].k)); }
        }
        void Encountered(bool found)
        {
            var c = View.Freesail; var t = View.Touch; if (!found || t == null || !(yard is Freeview y)) return; if (!c.Idle || TerraMath.JsHypot(t.X - c.Me.Bx, t.Z - c.Me.Bz) > 9) { t.Close(); return; } y.Met = t.K; freeHad.Add(t.K); freeMeets = 6; yardNext = 0; bool fresh = View.Notebook.When[t.K] < 0; View.Notebook.Mark(t.K, false); if (fresh) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Tap();
        }

        void DrawFreesail(float u, float left, float right, float top, float bottom)
        {
            var c = View.Freesail; bool lays = Event.current.type == EventType.Layout, paints = Event.current.type == EventType.Repaint; if (c == null || !c.On) { if (lays) EndYard(); return; } ChartWorks(); if (seaOpen) { DrawSeachart(c, u, left, right, top, bottom); return; } float now = Time.unscaledTime - freeFrom; if (now < UNVEILS && paints) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "К берегу")) { EndYard(); return; } if (c.Ashores) { DrawAshore(c, u, left, right, top, bottom, lays, paints); return; } if (c.Angled1) { DrawRod(c, u, left, right, top, bottom, lays); return; } float told = Time.unscaledTime - freeNews; string chart = "Карта " + Percent(c.Share) + " · мест " + c.Charted + " из " + c.Count; if (Key(new Rect(left + 136 * u, top, SideW(chart) + 4 * u, 38 * u), "chart", chart, freeTells != null && told < 2.5f)) { OpenSeachart(); return; }
            float s = 44 * u, w = 178 * u; if (Key(new Rect(right - w, bottom - s, w, s), c.Halts ? "next" : "pause", c.Halts ? "Плыть дальше" : "Остановиться")) { c.Halts = !c.Halts; freeAbout = 0; yardNext = 0; SoundView.Now?.Sounds.Tap(); } if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            if (Time.unscaledTime > beachNext) { beachNext = Time.unscaledTime + .3f; bool near = c.Beach != null && c.Guests.Count > 0; if (near != beached) { beached = near; yardNext = 0; } } if (beached && Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "spade", "Высадиться", true)) { beached = false; if (!c.Lands(c.Beach)) Toast("Отсюда к берегу не подойти", false, 3); return; }
            if (RodKeys(c, u, left, right, bottom, w, s)) return;
            Callout(u, left, right, top); if (creelOpen) DrawCreel(View.Boatcast.Log, u, left, right - w - 24 * u - s, bottom); else YardWords(u, left, right - w - 24 * u - s, bottom, lays, yard.Name(0), 0); if (c.Halts) Abouts(u); else { freeTurns = false; Racing(); }
        }
        // on the shore: a touch makes them dig faster and opens the chest; then one chooses where the figure goes
        void DrawAshore(Freesail c, float u, float left, float right, float top, float bottom, bool lays, bool paints)
        {
            float s = 44 * u, w = 208 * u; raceHeld = freeTurns = false; if (c.Ph == "show") { if (Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "swan", "Поставить на нос", true)) { c.Choose(true); yardNext = 0; return; } if (Key(new Rect(right - w, bottom - s, w, s), "next", "Поставить потом")) { c.Choose(false); yardNext = 0; return; } }
            if (Key(new Rect(c.Ph == "show" ? right - w - 8 * u - s : right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } ShownStyles(u); Callout(u, left, right, top); if (freeStage != c.Ph) { freeStage = c.Ph; yardNext = 0; } YardWords(u, left, right - w - 24 * u - s, bottom, lays, yard.Name(0), 0);
            var e = Event.current; if (e.type != EventType.MouseDown) return; foreach (var q in drawn) if (q.Contains(e.mousePosition)) return; c.Touch(); e.Use();
        }
        string freeStage = "";
        void Callout(float u, float left, float right, float top)
        {
            bool paints = Event.current.type == EventType.Repaint; float told = Time.unscaledTime - freeNews; ShownStyles(u); if (paints && freeTells != null && told < 2.6f) { var was = GUI.color; if (freeCall == null || freeCallU != u) { freeCallU = u; freeCall = new GUIStyle(landTitle) { fontSize = Mathf.RoundToInt(25 * u) }; } Written(new Rect(left, top + 50 * u - told * 3 * u, right - left, 36 * u), freeTells, freeCall, Mathf.Clamp01(told * 5) * Mathf.Clamp01((2.6f - told) * 2), 1.7f * u); GUI.color = was; }
        }
        static string Percent(double k) => (k >= 1 ? 100 : Mathf.Min(99, Mathf.RoundToInt((float)k * 100))) + " %";
        // while the boat lies still the finger turns the view
        void Abouts(float u)
        {
            raceHeld = false; var e = Event.current; if (e.type == EventType.MouseDown && !freeTurns) { foreach (var q in drawn) if (q.Contains(e.mousePosition)) return; freeTurns = true; freeAt = e.mousePosition; e.Use(); return; } if (!freeTurns) return; if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { freeTurns = false; return; } if (e.type == EventType.MouseDrag) { freeAbout = (float)Stroll.Wrap(freeAbout + (e.mousePosition.x - freeAt.x) / Screen.width * 2.4f); freeAt = e.mousePosition; e.Use(); }
        }

        // ---- the sea chart
        bool seaOpen, seaHalts; float seaFrom; Texture2D seaSheet; Task<byte[]> seaWork; ChartArt seaArt, seaDone; string seaHas = "", seaComes = ""; double[] seaAim; string seaName; GUIStyle seaText, seaLand, seaHead, seaNorth; float seaU;
        // drawn beside the game, when one sets sail and again when the sheet is unrolled: until it is done the last one lies there
        void InkChart()
        {
            var c = View.Freesail; string key = c.Chart.Cells + "," + View.Lands.VisibilityMask() + "," + View.Sites.Version; if (seaWork != null || seaHas == key && seaSheet != null) return; seaComes = key; seaArt = new ChartArt().Take(View.Land, View.Lands); var has = c.Chart.Seen(); var art = seaArt; if (Distant.Beside) seaWork = Task.Run(() => art.Inked(has)); else { seaWork = Task.FromResult(art.Inked(has)); ChartWorks(); }
        }
        void ChartWorks()
        {
            if (seaWork == null || !seaWork.IsCompleted) return; var img = seaWork.IsFaulted ? null : seaWork.Result; if (seaWork.IsFaulted) Debug.LogError(seaWork.Exception); seaWork = null; seaHas = seaComes; if (img == null) return; seaDone = seaArt; seaArt = null; if (seaSheet == null) seaSheet = new Texture2D(seaDone.Across, seaDone.Tall, TextureFormat.RGBA32, false) { name = "Sea chart", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; seaSheet.LoadRawTextureData(img); seaSheet.Apply(false);
        }
        void OpenSeachart() { SoundView.Now?.Sounds.Tap(); SoundView.Now?.Hiss(900, 420, .5f, .035f, .6f); seaOpen = true; raceHeld = freeTurns = false; View.Freesail.Steer(null, null); seaHalts = View.Freesail.Halts; View.Freesail.Halts = true; seaFrom = Time.unscaledTime; seaAim = null; seaHoard = null; seaFish = null; seaName = ""; InkChart(); }
        void ShutSeachart(bool sails) { seaOpen = false; View.Freesail.Halts = seaHalts && !sails; freeAbout = 0; yardNext = 0; SoundView.Now?.Sounds.Tap(); if (!sails) return; if (!(seaHoard != null ? View.Freesail.Seeks(seaHoard) : View.Freesail.Sails(seaAim[0], seaAim[1]))) Toast("Туда по воде не пройти", false, 3); }

        void DrawSeachart(Freesail c, float u, float left, float right, float top, float bottom)
        {
            var e = Event.current; bool paints = e.type == EventType.Repaint; var land = View.Land; if (seaText == null || seaU != u) { seaU = u; seaText = new GUIStyle(label) { font = titleStyle.font, fontSize = Mathf.RoundToInt(11.8f * u), fontStyle = titleStyle.fontStyle, alignment = TextAnchor.MiddleLeft, wordWrap = false, padding = new RectOffset(0, 0, 0, 0) }; seaText.normal.textColor = new Color(.28f, .19f, .11f); seaLand = new GUIStyle(seaText) { fontSize = Mathf.RoundToInt(15 * u), alignment = TextAnchor.MiddleCenter }; seaLand.normal.textColor = new Color(.62f, .26f, .13f); seaNorth = new GUIStyle(seaText) { fontSize = Mathf.RoundToInt(17 * u), alignment = TextAnchor.MiddleCenter }; seaHead = new GUIStyle(seaNorth); seaHead.normal.textColor = Color.white; }
            var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all); float comes = Mathf.Clamp01((Time.unscaledTime - seaFrom) / .25f); var was = GUI.color; if (paints) { GUI.color = new Color(.10f, .16f, .17f, .72f * comes); GUI.DrawTexture(all, Texture2D.whiteTexture); GUI.color = was; }
            float row = 44 * u, gap = 8 * u, across = land.H * ArchipelagoMap.S + 2 * ChartArt.RIM, tall = land.W * ArchipelagoMap.S + 2 * ChartArt.RIM, wide = right - left, high = wide * tall / across; if (high > bottom - top - row - gap) { high = bottom - top - row - gap; wide = high * across / tall; } var sheet = new Rect((left + right - wide) * .5f, top + row + gap + (bottom - top - row - gap - high) * .5f, wide, high);
            if (Key(new Rect(left, top, 158 * u, 38 * u), "prev", "Закрыть карту")) { ShutSeachart(false); return; } string go = "Плыть сюда"; float gw = SideW(go) + 10 * u; if (Key(new Rect(right - gw, top, gw, 38 * u), "boat", go, seaAim != null, seaAim != null)) { ShutSeachart(true); return; }
            string head = seaAim != null ? seaName : Percent(c.Share) == "100 %" && c.Charted == c.Count ? "Морская карта готова" + Hoarded(c) : "Нанесено " + Percent(c.Share) + ", мест " + c.Charted + " из " + c.Count + Hoarded(c); ShownStyles(u); if (paints) Written(new Rect(left + 166 * u, top, right - left - 174 * u - gw, 38 * u), head, seaHead, comes, 1.4f * u);
            Vector2 On(double x, double z) { ChartArt.On(land.W, land.H, x, z, out float a, out float b); return new Vector2(sheet.x + a * sheet.width, sheet.y + b * sheet.height); }
            if (paints && seaSheet != null)
            {
                GUI.color = new Color(1, 1, 1, comes); GUI.DrawTexture(sheet, seaSheet); float dot = 2.6f * u; for (int k = 0; k < c.Track.Count; k++) { if (k % 2 != 0) continue; var p = On(c.Track[k][0], c.Track[k][1]); GUI.color = new Color(.70f, .22f, .12f, .85f * comes); GUI.DrawTexture(new Rect(p.x - dot * .5f, p.y - dot * .5f, dot, dot), Racedot); } GUI.color = was; Chartnames(c, u, sheet, comes, On); foreach (var h in c.Hoards.List) if (h.Crossed || h.Found) { if (!h.Lies) continue; var p = On(h.X, h.Z); float cs = (h == seaHoard ? 25 + 2 * Mathf.Sin(Time.unscaledTime * 5) : 20) * u; GUI.color = new Color(1, 1, 1, comes); Glyph(new Rect(p.x - cs * .5f, p.y - cs * .5f, cs, cs), h.Found ? "chest" : "cross"); GUI.color = was; } Fishsigns(c, u, sheet, comes);
                var me = On(c.Me.Helm.X, c.Me.Helm.Z); float s = 30 * u; if (seaAim != null && seaHoard == null) { var to = On(seaAim[0], seaAim[1]); float ps = 30 * u; Glyph(new Rect(to.x - ps * .5f, to.y - ps * .92f, ps, ps), "pin"); } float beat = 1 + .10f * Mathf.Sin(Time.unscaledTime * 4); GUI.color = new Color(.98f, .96f, .88f, .9f * comes); GUI.DrawTexture(new Rect(me.x - s * .62f * beat, me.y - s * .62f * beat, s * 1.24f * beat, s * 1.24f * beat), Racedot); GUI.color = was; Glyph(new Rect(me.x - s * .5f, me.y - s * .5f, s, s), "boat", false, comes);
            }
            if (e.type == EventType.MouseUp && sheet.Contains(e.mousePosition)) { ChartArt.Cell(land.W, land.H, (e.mousePosition.x - sheet.x) / sheet.width, (e.mousePosition.y - sheet.y) / sheet.height, out double x, out double z); Aims(c, x, z, 20 * u / sheet.height * land.W); e.Use(); } else if (e.type == EventType.MouseDown || e.type == EventType.MouseDrag) e.Use();
        }
        static string Hoarded(Freesail c) => c.Hoards.List.Exists(h => h.Crossed || h.Found) ? ", кладов " + c.Hoards.Found + " из " + Figureheads.Count : "";
        // the place under the finger, or that water
        void Aims(Freesail c, double x, double z, float within)
        {
            if (x < 0 || z < 0 || x >= View.Land.W || z >= View.Land.H) return; double x0 = x, z0 = z; Cruise.Sight best = null; double least = within; foreach (var p in c.Spots) if (Freesail.Charts(p) && c.Chart.Knows(p.Key)) { double d = TerraMath.JsHypot(p.X - x, p.Z - z); if (d < least) { least = d; best = p; } } if (best != null) { x = best.X; z = best.Z; } seaHoard = null; foreach (var h in c.Hoards.List) if (h.Lies && (h.Crossed || h.Found)) { double d = TerraMath.JsHypot(h.X - x0, h.Z - z0); if (d < least + .01) { least = d; seaHoard = h; } } if (seaHoard != null) { x = seaHoard.X; z = seaHoard.Z; best = null; } seaFish = null; foreach (var q in c.Grounds) if (c.Charts(q)) { double d = TerraMath.JsHypot(q.X - x0, q.Z - z0); if (d < least + .01) { least = d; seaFish = q; } } if (seaFish != null) { x = seaFish.X; z = seaFish.Z; best = null; seaHoard = null; } seaAim = new[] { x, z }; seaName = seaFish != null ? Fishname(seaFish) : seaHoard != null ? seaHoard.Found ? "Здесь лежала фигура «" + seaHoard.Name + "»" : "Здесь что-то закопано" : best != null ? best.Name : c.Chart.Has(View.Land.Idx((int)x, (int)z)) ? "К этому берегу" : "В неизвестные воды"; SoundView.Now?.Sounds.Tap();
        }
        readonly List<Rect> seaTaken = new List<Rect>(); static readonly Vector2[] BESIDES = { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, -1), new Vector2(0, 1), new Vector2(.6f, -1), new Vector2(.6f, 1), new Vector2(-.6f, -1), new Vector2(-.6f, 1), new Vector2(1, -.7f), new Vector2(1, .7f), new Vector2(-1, -.7f), new Vector2(-1, .7f), new Vector2(.5f, -1.8f), new Vector2(.5f, 1.8f), new Vector2(-.5f, -1.8f), new Vector2(-.5f, 1.8f) };      // where a name may stand: to the right of its dot, to the left, above, below …
        // the names of the places, each beside its dot where no other one stands; of the lands in the middle of each
        void Chartnames(Freesail c, float u, Rect sheet, float shown, System.Func<double, double, Vector2> on)
        {
            seaTaken.Clear(); var was = GUI.color; void Inked(Rect r, string t, GUIStyle g) { var ink = g.normal.textColor; g.normal.textColor = new Color(.97f, .92f, .79f, .8f * shown); float o = 1.1f * u; for (int k = 0; k < 8; k++) GUI.Label(new Rect(r.x + o * Mathf.Cos(k * .785f), r.y + o * Mathf.Sin(k * .785f), r.width, r.height), t, g); g.normal.textColor = new Color(ink.r, ink.g, ink.b, shown); GUI.Label(r, t, g); g.normal.textColor = ink; }
            var me = on(c.Me.Helm.X, c.Me.Helm.Z); seaTaken.Add(new Rect(me.x - 17 * u, me.y - 17 * u, 34 * u, 34 * u)); foreach (var h in c.Hoards.List) if (h.Lies && (h.Crossed || h.Found)) { var at = on(h.X, h.Z); seaTaken.Add(new Rect(at.x - 10 * u, at.y - 10 * u, 20 * u, 20 * u)); } foreach (var q in c.Grounds) if (c.Charts(q)) { var at = on(q.X, q.Z); seaTaken.Add(new Rect(at.x - 11 * u, at.y - 9 * u, 22 * u, 18 * u)); }
            foreach (var p in c.Spots) { if (!Freesail.Charts(p) || p.Key.StartsWith("land") || !c.Chart.Knows(p.Key)) continue; var at = on(p.X, p.Z); float d = 6 * u; GUI.color = new Color(.97f, .92f, .79f, shown); GUI.DrawTexture(new Rect(at.x - d * .8f, at.y - d * .8f, d * 1.6f, d * 1.6f), Racedot); GUI.color = new Color(.70f, .22f, .12f, shown); GUI.DrawTexture(new Rect(at.x - d * .5f, at.y - d * .5f, d, d), Racedot); GUI.color = was; seaTaken.Add(new Rect(at.x - d, at.y - d, 2 * d, 2 * d)); }
            foreach (var p in c.Spots)
            {
                if (!p.Key.StartsWith("land") || !c.Chart.Knows(p.Key)) continue; int k = p.Key[4] - '0'; var at = on(ArchipelagoMap.X(k), ArchipelagoMap.Z(k)); var size = seaLand.CalcSize(new GUIContent(p.Name)); var best = new Rect(); float least = 1e9f; for (int q = 0; q < 15; q++) { var r = new Rect(Mathf.Clamp(at.x + (q % 3 == 0 ? 0 : q % 3 == 1 ? .45f : -.45f) * size.x - size.x * .5f, sheet.x + 24 * u, sheet.xMax - size.x - 24 * u), Mathf.Clamp(at.y + ((q / 3 & 1) == 1 ? 1 : -1) * ((q / 3 + 1) / 2) * size.y * .75f - size.y * .5f, sheet.y + 18 * u, sheet.yMax - size.y - 18 * u), size.x, size.y); float cost = Vector2.Distance(r.center, at) / size.y; foreach (var o in seaTaken) if (o.Overlaps(r)) cost += 6; if (cost < least) { least = cost; best = r; } } seaTaken.Add(best); Inked(best, p.Name, seaLand);
            }
            foreach (var p in c.Spots)
            {
                if (!Freesail.Charts(p) || p.Key.StartsWith("land") || !c.Chart.Knows(p.Key)) continue; var at = on(p.X, p.Z); var size = seaText.CalcSize(new GUIContent(p.Name)); float d = 7 * u; for (int k = 0; k < BESIDES.Length; k++) { float ax = BESIDES[k].x, ay = BESIDES[k].y, x = at.x + (ax > .9f ? d : ax < -.9f ? -d - size.x : (ax - 1) * .5f * size.x), y = at.y - size.y * .5f + ay * (size.y * .5f + d * .45f); var r = new Rect(x, y, size.x, size.y); if (r.x < sheet.x + 16 * u || r.xMax > sheet.xMax - 16 * u || r.y < sheet.y + 14 * u || r.yMax > sheet.yMax - 14 * u) continue; bool clear = true; foreach (var q in seaTaken) if (q.Overlaps(r)) { clear = false; break; } if (!clear) continue; seaTaken.Add(r); Inked(r, p.Name, seaText); break; }
            }
            if (seaDone != null) { var rose = new Vector2(sheet.x + seaDone.RoseX / seaDone.Across * sheet.width, sheet.y + seaDone.RoseY / seaDone.Tall * sheet.height); float off = (seaDone.RoseR + 7) / seaDone.Across * sheet.width, n = 20 * u; Inked(new Rect(rose.x - off - n * .5f, rose.y - n * .5f, n, n), "С", seaNorth); } GUI.color = was;
        }
    }
}
