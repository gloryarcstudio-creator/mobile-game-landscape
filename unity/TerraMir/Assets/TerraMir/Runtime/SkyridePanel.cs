// Step U1240: the flight in the balloon (Core/Skyride), begun with «Полететь на шаре» on the card of the explorers' camp. One looks at it from outside or stands in the basket and looks over the rail; a finger turns the view, and
// when it has rested for a while the view goes to what is told of. Fire lifts the balloon, the vent lets it sink, it can hang still, and its cloth can be painted. The picture opens and closes under a veil.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Skyview : Yardview
    {
        public int Met = -1;      // an entry of the notebook that is seen from above, −1: nobody
        readonly LandView view; public Skyview(LandView view, Building b) { this.view = view; At = b; Times = "TerraMir.Flown"; Hint = "«Выше» даёт огонь, «Ниже» выпускает тёплый воздух"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .3 }; }
        public override double[] Seen(int k) => new double[] { 0, 1, 0 };
        public override float Wide(int k, bool upright) => 2;
        public override string Says(int k)
        {
            var s = view.Skyride; if (s.Now != null) return s.Now.Says; if (Met >= 0) return SightTouch.Brief(view.Notebook.List[Met].h); if (s.Over) return "Мягкая посадка! Шар снова на лужайке"; if (s.Descends) return "Снижаемся к лужайке у лагеря"; if (s.Rises) return s.Guests.Count == 0 ? "Шар отрывается от земли" : "С вами " + (s.Guests.Count == 1 ? "летит " : "летят ") + Listed(); if (s.Halts) return "Шар висит на месте. Слышно только ветер";
            int seen = s.Log.Count; return seen >= Skylog.LANDS ? "Все девять земель вы уже видели с высоты" : seen == 0 ? "Посмотрите вниз: земля уже далеко" : "С высоты вы видели " + seen + " из " + Skylog.LANDS + " земель";
        }
        string Listed() { var all = new List<string>(); foreach (var f in view.Skyride.Guests) all.Add(Folk.Name(view.Folk.People.IndexOf(f))); return string.Join(" и ", all); }
        public override string Name(int k) { var s = view.Skyride; return s.Now != null ? s.Now.Name : Met >= 0 ? view.Notebook.List[Met].n : "Высота " + Mathf.RoundToInt((float)s.Metres) + " м"; }
        public override IEnumerable<Folk.Person> People(int k) { var s = view.Skyride; if (s.Teller != null) yield return s.Teller; else foreach (var f in s.Guests) yield return f; }
        public override void Watched(bool on) { if (on) return; view.Skyride.Found = null; view.Skyride.End(); view.Touch?.Close(); NotebookView.Afar = false; }
    }

    public sealed partial class EarthTool
    {
        public const string SKYLOG = "TerraMir.Skylog"; readonly float[] skyGlass = new float[8]; readonly double[] skyGoal = new double[8]; float skyFrom, skyLooks, skyNext, skyAsks, skyMeets; bool skyWithin, skyPaint; double skyYaw, skyTilt; readonly HashSet<int> skyHad = new HashSet<int>(); readonly Dictionary<int, Texture2D> skySmall = new Dictionary<int, Texture2D>();

        bool CanFly(Building b) => b != null && b.T == Skyride.KIND && View.Skyride != null && View.Skyride.Can(b);
        void Ascend(Building b)
        {
            var s = View.Skyride; HushStroll(); if (s == null) return; if (!KiteDry) { Toast("В дождь шар не поднимается. Дождитесь ясного неба", false, 3); return; } if (!s.Begin(b)) { Toast("Рядом с лагерем нет открытой лужайки для шара", false, 3); return; }
            Played(Amusements.Do.Fly); walker = null; walkerKid = null; beast = null; Draws.Mate = null; View.Picked = null; View.PickedKid = null; var y = new Skyview(View, b); yard = y; yardNext = 0; campLand = 0; skyWithin = skyPaint = false; skyNext = 0; skyAsks = 6; skyHad.Clear(); s.Found = Overflown; View.Lantern?.With(null, null, null);
            skyYaw = Stroll.Wrap(s.Yaw - .5); skyTilt = .12; skyLooks = 0; yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(SkyAlong, View.Open, yardSeat); Rig.Scope = Skyturn; Skylook(); int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 2) { PlayerPrefs.SetInt(y.Times, n + 1); Toast(y.Hint, false, 5); }
        }
        void Skylook() { skyFrom = Time.unscaledTime; Rig.Sudden(); }
        // from outside the finger turns the balloon, in the basket it draws the picture along
        void Skyturn(Vector2 d) { float per = 1f / Mathf.Max(1, Screen.height); skyLooks = 5; if (skyWithin) { skyYaw += d.x * per * 1.15f; skyTilt += d.y * per * 1.05f; } else { skyYaw -= d.x * per * 1.9f; skyTilt -= d.y * per * 1.3f; } skyYaw = Stroll.Wrap(skyYaw); skyTilt = System.Math.Max(skyWithin ? -1.35 : -.02, System.Math.Min(1.2, skyTilt)); }
        void Overflown(int land) { PlayerPrefs.SetString(SKYLOG, View.Skyride.Log.Saved); PlayerPrefs.Save(); SoundView.Now?.Sounds.Found(); Toast("С высоты: " + Skyride.Called(land) + ", " + View.Skyride.Log.Count + " из " + Skylog.LANDS, false, 3); }
        void SkyAlong(double[] at)
        {
            var s = View.Skyride; if (s == null || !s.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); NotebookView.Afar = true; if (Rig.Pressed) skyLooks = 5; else skyLooks -= dt; var met = Overlooks(dt); bool to = s.Now != null || met != null; if (skyLooks <= 0)
            {
                double yaw, tilt, most = skyWithin ? 1.0 : .75; if (to)
                {
                    double x = s.Now != null ? s.Now.X + TerraMath.Wdx(s.Now.X, s.Now.Z) : met.X, y = s.Now != null ? s.Now.Y : met.Y, z = s.Now != null ? s.Now.Z + TerraMath.Wdz(s.Now.X, s.Now.Z) : met.Z, far = TerraMath.JsHypot(x - s.Bx, z - s.Bz), way = System.Math.Atan2(x - s.Bx, z - s.Bz); if (far < 1.2) way = s.Course();
                    yaw = skyWithin ? way : way + (Stroll.Wrap(way - skyYaw) > 0 ? -.27 : .27); tilt = skyWithin ? System.Math.Max(-.4, System.Math.Min(1.05, System.Math.Atan2(s.Deck + Skyride.EYE - y, System.Math.Max(.8, far)) - .09)) : System.Math.Max(.12, System.Math.Min(.68, System.Math.Atan2(s.By + 1.25 - y, far + Skyride.BACK * .5) * .85));
                }
                else { yaw = skyWithin ? s.Course() : s.Course() - .42; tilt = skyWithin ? .26 : s.Rises || s.Descends ? .16 : .36; } double turn = Stroll.Wrap(yaw - skyYaw), k = 1 - System.Math.Exp(-1.1 * dt); skyYaw = Stroll.Wrap(skyYaw + System.Math.Max(-most * dt, System.Math.Min(most * dt, turn * k))); skyTilt += (tilt - skyTilt) * k;
            }
            s.Eye(skyWithin, skyYaw, skyTilt, skyGoal); for (int q = 0; q < 8; q++) skyGlass[q] = (float)skyGoal[q]; Rig.Glass = skyGlass; Rig.Lensing = skyWithin ? .14f : 1.3f; yardSeat.Set(s.Bx, s.By + .5, s.Bz, 1, s.By - .5, s.Yaw, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0;
        }
        // herds, flocks, a ship: whoever is below or beside while nobody tells of a place; each of them once on a flight
        SightTouch Overlooks(float dt)
        {
            var s = View.Skyride; var t = View.Touch; if (t == null || !(yard is Skyview y)) return null;
            if (y.Met >= 0) { if (t.K == y.Met && !t.Lost && (skyMeets -= dt) > 0 && s.Now == null && TerraMath.JsHypot(t.X - s.Bx, t.Z - s.Bz) < 18) return t; y.Met = -1; yardNext = 0; if (t.K >= 0) t.Close(); skyAsks = 5; return null; }
            if (s.Idle && (skyAsks -= dt) <= 0) { skyAsks = 1.6f; t.Answer = SkyMet; t.Another(k => !skyHad.Contains(k) && Skyride.AIRLIFE.Contains(View.Notebook.List[k].k)); } return null;
        }
        void SkyMet(bool found)
        {
            var s = View.Skyride; var t = View.Touch; if (!found || t == null || !(yard is Skyview y)) return; if (!s.Idle || TerraMath.JsHypot(t.X - s.Bx, t.Z - s.Bz) > 14) { t.Close(); return; } y.Met = t.K; skyHad.Add(t.K); skyMeets = 6; yardNext = 0;
            bool fresh = View.Notebook.When[t.K] < 0; View.Notebook.Mark(t.K, false); if (fresh) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Tap();
        }
        void LeaveSky() { if (!(yard is Skyview)) return; Rig.Glass = null; Rig.Lensing = 0; Rig.Scope = null; skyPaint = false; PlayerPrefs.SetString(SKYLOG, View.Skyride.Log.Saved); PlayerPrefs.Save(); foreach (var t in skySmall.Values) Destroy(t); skySmall.Clear(); }

        void DrawSky(float u, float left, float right, float top, float bottom)
        {
            var k = View.Skyride; bool lays = Event.current.type == EventType.Layout; if (k == null || !k.On) { if (lays) EndYard(); return; } if (!KiteDry) { if (lays) { EndYard(); Toast("Пошёл дождь: шар вернулся в лагерь", false, 4); } return; }
            float now = Time.unscaledTime - skyFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; } if (k.Over) { if (skyNext == 0) skyNext = Time.unscaledTime + 4; else if (lays && Time.unscaledTime > skyNext) { EndYard(); return; } } if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; }
            float s = 44 * u, w = 192 * u, gap = 8 * u, half = (w - gap) / 2, x = right - w, y = bottom - s; bool flies = !k.Rises && !k.Ends; if (Key(new Rect(x, y, w, s), skyWithin ? "balloon" : "eye", skyWithin ? "Вид со стороны" : "Вид из корзины")) { skyWithin = !skyWithin; skyTilt = skyWithin ? .26 : .36; skyYaw = k.Now != null ? k.Bearing(k.Now) : k.Course() - (skyWithin ? 0 : .42); skyLooks = 0; Skylook(); SoundView.Now?.Sounds.Tap(); return; } y -= s + gap;
            if (Key(new Rect(x, y, half, s), "flame", "Выше", k.Burn > 0 && flies, flies && k.Goal < Skyride.HIGH - .01)) { k.Lift(1); return; } if (Key(new Rect(x + half + gap, y, half, s), "sink", "Ниже", k.Blows > 0, flies && k.Goal > Skyride.LOW + .01)) { k.Lift(-1); return; }
            if (Key(new Rect(x, y - s - gap, w, s), k.Halts ? "next" : "pause", k.Halts ? "Лететь дальше" : "Остановиться", false, flies)) { k.Halts = !k.Halts; yardNext = 0; SoundView.Now?.Sounds.Tap(); return; } if (Key(new Rect(x - gap - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (Key(new Rect(x - gap - s, y, s, s), "brush", "", skyPaint, true, false, "Раскрасить шар")) { skyPaint = !skyPaint; if (skyPaint && skyWithin) { skyWithin = false; skyTilt = .3; Skylook(); } SoundView.Now?.Sounds.Tap(); return; }
            float most = x - 2 * gap - s; YardWords(u, left, most, bottom, lays, yard.Name(0), 0); if (skyPaint) DrawSkyPaint(k, u, left, most, bottom - 66 * u);
        }
        // the colours, and the four cuts in them
        void DrawSkyPaint(Skyride k, float u, float left, float right, float bottom)
        {
            int n = Aircloth.DESIGNS.Length; float pad = 8 * u, gap = 5 * u, row = 40 * u, wide = Mathf.Min(372 * u, right - left), cell = (wide - 2 * pad - (n - 1) * gap) / n, high = 92 * u, bh = 2 * pad + row + gap + high; var bar = new Rect(left, bottom - bh, wide, bh); drawn.Add(bar); IslandUI.Lay(bar, box); kiteDyes ??= System.Array.ConvertAll(Kitecraft.DYES, d => d.A);
            int hit = Swatches(new Rect(bar.x + pad, bar.y + pad, wide - 2 * pad, row), kiteDyes, kiteDyes[k.Log.Cloth.Hue], u); if (hit >= 0) { k.Log.Cloth.Hue = System.Array.IndexOf(kiteDyes, hit); SoundView.Now?.Sounds.Tap(); }
            for (int m = 0; m < n; m++) { var at = new Rect(bar.x + pad + m * (cell + gap), bar.y + pad + row + gap, cell, high); if (GUI.Button(at, new GUIContent("", Aircloth.DESIGNS[m]), m == k.Log.Cloth.Design ? btnOn : btn)) { k.Log.Cloth.Design = m; SoundView.Now?.Sounds.Tap(); } GUI.DrawTexture(new Rect(at.x + 4 * u, at.y + 5 * u, cell - 8 * u, high - 10 * u), Skypicture(k.Log.Cloth.Hue, m), ScaleMode.ScaleToFit, true); }
        }
        Texture Skypicture(int hue, int design)
        {
            int key = hue * 10 + design; if (skySmall.TryGetValue(key, out var t)) return t; const int W = 72, H = 112; var from = Aircloth.Picture(hue, design, W, H); var px = new Color32[W * H]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]);
            t = new Texture2D(W, H, TextureFormat.RGBA32, false) { name = "Balloon " + key, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(px); t.Apply(false, true); skySmall[key] = t; return t;
        }
    }
}
