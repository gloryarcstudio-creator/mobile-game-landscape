// Step U1257: «Регата» by the keys of «Ваша лодка», on the page «Занятия» and in «Пока ждёте» (Core/Regatta). One looks over the stern of the own boat; it sails to where the finger lies on the water. Above stands the place, the time and how
// far everybody is; when the boats are in, the places with the names of the boats. Nothing is paid for it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Regattaview : Yardview
    {
        public bool Fresh; readonly LandView view; public Regattaview(LandView view, Building at) { this.view = view; At = at; Times = "TerraMir.Regattas"; Hint = "Держите палец на воде там, куда плыть"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .3 }; }
        public override double[] Seen(int k) => new double[] { 0, .5, 0 };
        public override float Wide(int k, bool upright) => 1.7f;
        public override string Name(int k) { var r = view.Regatta; return r.Over ? PLACES[r.Place(r.Me) - 1] : r.Sailing ? "Ворота: " + r.Passed + " из " + r.Gates.Count : "Регата у берега"; }
        public static readonly string[] PLACES = { "Первое место!", "Второе место", "Третье место" };
        public override string Says(int k)
        {
            var r = view.Regatta; if (r.Over) return r.Record ? "Это ваше лучшее время" : r.Place(r.Me) == 1 ? "Соседи машут вам с лодок" : "Ещё немного, и вы были бы первыми"; if (!r.Sailing) return Fresh ? Hint : "С вами идут лодки " + r.All[1].Craft.Called + " и " + r.All[2].Craft.Called; if (r.Me.Helm.Boost > 0) return "Попутный ветер!"; return r.Clock < 9 ? "Держите палец на воде там, куда плыть" : r.Me.S > r.Long - 12 ? "Впереди финиш!" : r.Clock % 24 < 12 ? "За воротами дует попутный ветер" : "Белые завитки на воде: там ветер сильнее";
        }
        public override IEnumerable<Folk.Person> People(int k) { var r = view.Regatta; if (r.Me.F != null) yield return r.Me.F; }
        public override void Watched(bool on) { if (!on) view.Regatta.End(); }
    }

    public sealed partial class EarthTool
    {
        public const string REGATTA = "TerraMir.Regatta"; readonly float[] raceGlass = new float[8]; float raceFrom, raceOver, raceNews; string raceTells; bool raceHeld; Vector2 raceAt;

        public bool CanRace => View.Regatta != null && View.Boatberth != null && View.Boatberth.Quay != null;
        void PlayRegatta()
        {
            var r = View.Regatta; var b = View.Boatberth; if (!CanRace) { Toast("Лодке пока негде встать на якорь", false, 3); return; } if (View.Cruise != null && View.Cruise.On || View.Landfall != null && View.Landfall.Boat != "") { Toast("Лодка в пути. Подождите, пока она вернётся", false, 3); return; }
            var quay = b.Quay; ClosePlace(); HushStroll(); selB = null; View.Picked = null; View.PickedKid = null; if (!r.Begin(quay, b.Px, b.Pz, View.Ownboat)) { Toast("Здесь мало открытой воды для гонки", false, 3); return; }
            View.Homecoming?.Vanish(); SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Regatta); walker = null; walkerKid = null; beast = null; Draws.Mate = null; var y = new Regattaview(View, quay); yard = y; yardNext = 0; campLand = 0; raceFrom = Time.unscaledTime; raceOver = 0; raceTells = null; raceHeld = false; View.Lantern?.With(null, null, null); r.Heard = Raced;
            yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(RaceAlong, View.Open, yardSeat); Rig.Scope = _ => { }; Rig.Sudden(); int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 2) { PlayerPrefs.SetInt(y.Times, n + 1); y.Fresh = true; }
        }
        void LeaveRace() { if (!(yard is Regattaview)) return; View.Regatta.Heard = null; View.Regatta.End(); Rig.Glass = null; Rig.Lensing = 0; Rig.Scope = null; raceHeld = false; }
        // what happens in the race is heard, and a few things are said
        void Raced(string what)
        {
            var s = SoundView.Now; yardNext = 0; void Tells(string t) { raceTells = t; raceNews = Time.unscaledTime; } switch (what)
            {
                case "count": s?.Sounds.Tap(); break; case "start": s?.Sounds.Ok(); s?.Hiss(500, 1400, .9f, .05f, .7f); Tells("Вперёд!"); break; case "gate": s?.Sounds.Pop(); s?.Hiss(700, 1900, .6f, .05f, .8f); Tells("Ворота!"); break; case "breeze": s?.Hiss(600, 1700, .8f, .06f, .7f); Tells("Попутный ветер"); break;
                case "first": s?.Sounds.Fanfare(); break; case "best": s?.Sounds.Found(); break; case "over": s?.Sounds.Done(); break;
            }
            if (!View.Regatta.Over) return; raceOver = Time.unscaledTime; raceHeld = false; PlayerPrefs.SetString(REGATTA, View.Regatta.Book.Saved); PlayerPrefs.Save();
        }
        void RaceAlong(double[] at)
        {
            var r = View.Regatta; if (r == null || !r.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); r.Eye(dt, raceGlass); Rig.Glass = raceGlass; Rig.Lensing = .8f; yardSeat.Set(r.Me.Bx, LandShape.WATER + .4, r.Me.Bz, .4, LandShape.WATER - 1, r.Me.Helm.Yaw, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0; if (raceHeld) RaceTo(raceAt); else r.Steer(null, null);
        }
        // the boat sails to where the finger lies on the water; over the horizon: that way
        void RaceTo(Vector2 at) { var p = Onwater(at); View.Regatta.Steer(p.x, p.y); }
        Vector2 Onwater(Vector2 at)
        {
            var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); double dx = ray.direction.x, dy = ray.direction.y, dz = -ray.direction.z, x = ray.origin.x, z = -ray.origin.z, far = dy < -.03 ? System.Math.Min(40, (LandShape.WATER - ray.origin.y) / dy) : 40; return new Vector2((float)(x + dx * far), (float)(z + dz * far));
        }

        void DrawRace(float u, float left, float right, float top, float bottom)
        {
            var r = View.Regatta; bool lays = Event.current.type == EventType.Layout; if (r == null || !r.On) { if (lays) EndYard(); return; } float now = Time.unscaledTime - raceFrom; bool paints = Event.current.type == EventType.Repaint; if (now < UNVEILS && paints) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u; if (Key(new Rect(r.Over ? left : right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } ShownStyles(u);
            if (paints && !r.Over) { var was = GUI.color; double left0 = Regatta.READY - .4 - r.U; if (r.St == "ready" && left0 > 0 && left0 < 3) { float k = (float)(left0 - System.Math.Floor(left0)); Written(new Rect(left, top + (bottom - top) * .22f, right - left, 62 * u), ((int)System.Math.Ceiling(left0)).ToString(), landTitle, Mathf.Clamp01(k * 3), 2.2f * u); } float told = Time.unscaledTime - raceNews; if (raceTells != null && told < 1.3f) Written(new Rect(left, top + (bottom - top) * .22f - told * 10 * u, right - left, 62 * u), raceTells, landTitle, Mathf.Clamp01((1.3f - told) * 2.2f), 2.2f * u); GUI.color = was; }
            Raceboard(r, u, left + 136 * u, right, top); if (r.Over && Time.unscaledTime - raceOver > 1.2f) { if (Racelist(r, u, left, right, top, bottom)) return; } else YardWords(u, r.Over ? left + s + 8 * u : left, right - s - 16 * u, bottom, lays, yard.Name(0), 0); if (!r.Over) Racing();
        }
        // the place, the time, and a line with the gates on which every boat is where it is
        void Raceboard(Regatta r, float u, float left, float right, float top)
        {
            CardStyles(u); float w = Mathf.Min(372 * u, right - left), h = 46 * u, pad = 10 * u; var bar = new Rect(Mathf.Max(left, (Screen.width - w) * .5f), top, w, h); drawn.Add(bar); IslandUI.Lay(bar, box); labelBold.normal.textColor = IslandUI.Ink; string place = r.St == "ready" ? "Старт" : r.Place(r.Me) + "-е место", clock = Racebook.Clock(r.Clock); float ph = Lettering.High(titleStyle, 24 * u), pw = titleStyle.CalcSize(new GUIContent("3-е место")).x + 4 * u, cw = titleStyle.CalcSize(new GUIContent("0:00")).x + 4 * u;
            GUI.Label(new Rect(bar.x + pad, bar.y + (h - ph) * .5f, pw, ph), place, titleStyle); GUI.Label(new Rect(bar.xMax - pad - cw, bar.y + (h - ph) * .5f, cw, ph), clock, titleStyle); if (Event.current.type != EventType.Repaint) return; var was = GUI.color; float x0 = bar.x + pad + pw + 8 * u, x1 = bar.xMax - pad - cw - 12 * u, y = bar.y + h * .5f; void Dot(float x, float d, Color c) { GUI.color = c; GUI.DrawTexture(new Rect(x - d * .5f, y - d * .5f, d, d), Racedot, ScaleMode.StretchToFill, true); }
            GUI.color = new Color(.11f, .45f, .47f, .35f); GUI.DrawTexture(new Rect(x0, y - 1.5f * u, x1 - x0, 3 * u), Texture2D.whiteTexture); foreach (var g in r.Gates) Dot(Mathf.Lerp(x0, x1, (float)(g.S / r.Long)), 7 * u, g.Was ? g.Taken >= 0 ? new Color(.93f, .58f, .16f) : new Color(.55f, .60f, .58f) : new Color(.11f, .45f, .47f, .8f));
            for (int k = 2; k >= 0; k--) { float x = Mathf.Lerp(x0, x1, (float)System.Math.Min(1, r.All[k].S / (r.Long - 1.3))), d = (k == 0 ? 19 : 15) * u; Dot(x, d + 3.5f * u, k == 0 ? new Color(.98f, .97f, .92f) : new Color(1, 1, 1, .8f)); Dot(x, d, Sailtint(r.All[k].Craft)); } GUI.color = was;
        }
        static Color Sailtint(Ownboat c) { int q = Ownboat.CLOTHS[c.Hue].A; var t = new Color((q >> 16 & 255) / 255f, (q >> 8 & 255) / 255f, (q & 255) / 255f); return t.r + t.g + t.b > 2.4f ? new Color(t.r * .88f, t.g * .84f, t.b * .74f) : t; }
        static Texture2D racedot; static Texture2D Racedot { get { if (racedot != null) return racedot; const int N = 48; var px = new Color32[N * N]; for (int k = 0; k < px.Length; k++) { float x = k % N - N / 2f + .5f, y = k / N - N / 2f + .5f; px[k] = new Color(1, 1, 1, Mathf.Clamp01(N / 2f - .5f - Mathf.Sqrt(x * x + y * y))); } racedot = new Texture2D(N, N, TextureFormat.RGBA32, false) { name = "Race dot", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; racedot.SetPixels32(px); racedot.Apply(false, true); return racedot; } }
        // the places when the boats are in
        bool Racelist(Regatta r, float u, float left, float right, float top, float bottom)
        {
            CardStyles(u); float pad = 14 * u, row = 34 * u, kh = 42 * u, w = Mathf.Min(430 * u, right - left), h = 2 * pad + 30 * u + 3 * row + 26 * u + 10 * u + kh, y0 = Mathf.Min(bottom - h, top + (bottom - top) * .5f - h * .36f); var bar = new Rect(right - w, y0, w, h); drawn.Add(bar); IslandUI.Lay(bar, box); float x = bar.x + pad, y = bar.y + pad, wide = w - 2 * pad; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, wide, Lettering.High(titleStyle, 26 * u)), Regattaview.PLACES[r.Place(r.Me) - 1], titleStyle); y += 30 * u; var all = new List<Regatta.Racer>(r.All); all.Sort((a, b) => r.Place(a).CompareTo(r.Place(b)));
            for (int k = 0; k < 3; k++)
            {
                var q = all[k]; if (Event.current.type == EventType.Repaint) { var was = GUI.color; if (q.Mine) { GUI.color = new Color(.93f, .70f, .28f, .28f); GUI.DrawTexture(new Rect(x - 5 * u, y + 2 * u, wide + 10 * u, row - 4 * u), Texture2D.whiteTexture); } GUI.color = Sailtint(q.Craft); GUI.DrawTexture(new Rect(x + 24 * u, y + (row - 18 * u) * .5f, 18 * u, 18 * u), Racedot, ScaleMode.StretchToFill, true); GUI.color = was; }
                float lh = bcardLine.CalcHeight(new GUIContent("Ая"), wide); GUI.Label(new Rect(x, y + (row - lh) * .5f, 22 * u, lh), (k + 1).ToString(), bcardLine); string time = q.Fin >= 0 ? Racebook.Clock(q.Fin) : "в пути"; float tw = bcardLine.CalcSize(new GUIContent("в пути")).x + 4 * u; string who = r.Who(q); GUI.Label(new Rect(x + 50 * u, y + (row - lh) * .5f, wide - 54 * u - tw, lh), q.Craft.Called + ", " + who, bcardLine); GUI.Label(new Rect(x + wide - tw, y + (row - lh) * .5f, tw, lh), time, bcardLine); y += row;
            }
            GUI.Label(new Rect(x, y + 1 * u, wide, 24 * u), r.Record ? "Ваше новое лучшее время!" : "Лучшее время " + Racebook.Clock(r.Book.Best) + " · побед " + r.Book.Wins + " из " + r.Book.Races, bcardNote); y += 26 * u + 10 * u; float half = (wide - 8 * u) / 2; if (Key(new Rect(x, y, half, kh), "again", "Ещё раз")) { bool back = freeBack; PlayRegatta(); freeBack = back && yard is Regattaview; return true; } if (Key(new Rect(x + half + 8 * u, y, half, kh), "home", "К берегу")) { EndYard(); return true; } return false;
        }
        void Racing()
        {
            var e = Event.current; if (e.type == EventType.MouseDown && !raceHeld) { foreach (var q in drawn) if (q.Contains(e.mousePosition)) return; raceHeld = true; raceAt = e.mousePosition; e.Use(); return; } if (!raceHeld) return; if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { raceHeld = false; return; } if (e.type == EventType.MouseDrag) { raceAt = e.mousePosition; e.Use(); }
        }
    }
}
