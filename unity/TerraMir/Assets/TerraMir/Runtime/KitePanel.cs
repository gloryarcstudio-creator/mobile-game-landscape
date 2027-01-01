// Step U1239: «Запустить змея» on the card of a child (Core/Kiteflight). One stands behind the child; the kite goes where the finger is in the sky. «Вид со змея» looks over the kite down on the village. The string gets longer and
// shorter, the kite can be painted, and what it has done is told below. Nothing is paid for it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Kiteview : Yardview
    {
        readonly LandView view; public readonly Kids.Kid H;
        public Kiteview(LandView view, Kids.Kid h) { this.view = view; H = h; Times = "TerraMir.Kites"; Hint = "Ведите змея пальцем по небу"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .1 }; }
        public override double[] Seen(int k) => new double[] { 0, .3, 0 };
        public override float Wide(int k, bool upright) => 1;
        public override string Says(int k)
        {
            var f = view.Kite; if (!f.Up) return "Ветер подхватывает змея"; if (f.TrickT < 2.6 && f.Trick >= 0) return Kitebook.TRICKS[f.Trick].Done; int next = f.Book.Next(); if (f.U < Kiteflight.RISES + 5) return "Ведите его пальцем по небу"; if (next == Kitebook.EVENING && !f.Lit) return f.Book.Count == Kitebook.TRICKS.Length - 1 ? "Осталась одна фигура: она ждёт вечера" : Tip(f.Book, next); return next < 0 ? "Все фигуры получились. Летайте сколько захочется" : Tip(f.Book, next);
        }
        static string Tip(Kitebook book, int k) { var t = Kitebook.TRICKS[k]; return "«" + t.Name + "»: " + t.How; }
        public override string Name(int k) { var f = view.Kite; return "Высота " + Mathf.RoundToInt((float)f.Metres) + " м · фигур " + f.Book.Count + " из " + Kitebook.TRICKS.Length; }
        public override IEnumerable<Folk.Person> People(int k) { yield break; }
        public override void Watched(bool on) { }
    }

    public sealed partial class EarthTool
    {
        public const string KITE = "TerraMir.Kite", KITEBOOK = "TerraMir.Kitebook"; readonly float[] kiteGlass = new float[8]; readonly double[] kiteGoal = new double[8]; float kiteFrom; bool kiteAbove, kiteHeld, kitePaint, kiteFresh; Vector2 kiteAt; internal static Kitepaper Sailpaper;

        public bool KiteDry => !(View.Weather.IsRain && View.Weather.K > .3);
        void FlyKite(Kids.Kid h)
        {
            var k = View.Kite; if (k == null) return; HushStroll(); if (!KiteDry) { Toast("В дождь змея не запустить. Дождитесь ясного неба", false, 3); return; } h ??= k.Whom(); if (h == null) { Toast("Запускать змея пока некому: детей в посёлке нет", false, 3); return; } if (!k.Begin(h)) { Toast("Рядом нет открытой лужайки для змея", false, 3); return; }
            Played(Amusements.Do.Kite); walker = null; walkerKid = null; beast = null; Draws.Mate = null; View.Picked = null; View.PickedKid = null; var y = new Kiteview(View, h); yard = y; yardNext = 0; campLand = 0; kiteAbove = kiteHeld = kitePaint = false; View.Lantern?.With(null, null, null); k.Did = Tricked;
            yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(KiteAlong, View.Open, yardSeat); Rig.Scope = _ => { }; KiteLook(); int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 2) { PlayerPrefs.SetInt(y.Times, n + 1); Toast(y.Hint, false, 5); }
        }
        // another place to look from: the picture does not fly there, it comes out of the mist
        void KiteLook() { kiteFrom = Time.unscaledTime; kiteFresh = true; Rig.Sudden(); }
        void Tricked(int k, bool first) { yardNext = 0; if (!first) { SoundView.Now?.Sounds.Ok(); return; } SoundView.Now?.Sounds.Found(); PlayerPrefs.SetString(KITEBOOK, View.Kite.Book.Saved); PlayerPrefs.Save(); Toast("Новая фигура: «" + Kitebook.TRICKS[k].Name + "»", false, 3); }
        void KiteAlong(double[] at)
        {
            var k = View.Kite; if (k == null || !k.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); var eye = cam.transform.position; k.Lens = new double[] { eye.x, eye.y, -eye.z }; k.Eye(kiteAbove, kiteGoal); double by = kiteFresh ? 1 : 1 - System.Math.Exp(-(kiteAbove ? 6.5 : 4.0) * dt); kiteFresh = false;
            for (int q = 0; q < 8; q++) kiteGlass[q] += (float)((q == 5 ? Stroll.Wrap(kiteGoal[q] - kiteGlass[q]) : kiteGoal[q] - kiteGlass[q]) * by); Rig.Glass = kiteGlass; Rig.Lensing = kiteAbove ? .35f : 1.1f; yardSeat.Set(k.Hand[0], k.Hand[1], k.Hand[2], .4, k.Gy - .5, k.Face, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0; if (kiteHeld) KiteTo(kiteAt);
        }
        // the kite goes where the finger is
        void KiteTo(Vector2 at) { var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); View.Kite.Steer(View.Kite.Meets(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z)); }
        void LeaveKite() { if (!(yard is Kiteview)) return; var k = View.Kite; k.Did = null; k.End(); k.Lens = null; Rig.Glass = null; Rig.Lensing = 0; Rig.Scope = null; kiteHeld = kitePaint = false; PlayerPrefs.SetString(KITEBOOK, k.Book.Saved); PlayerPrefs.SetString(KITE, k.Craft.Saved); PlayerPrefs.Save(); Sailpaper?.Forget(); }

        void DrawKite(float u, float left, float right, float top, float bottom)
        {
            var k = View.Kite; bool lays = Event.current.type == EventType.Layout; if (k == null || !k.On) { if (lays) EndYard(); return; } if (!KiteDry) { if (lays) { EndYard(); Toast("Пошёл дождь: змея смотали до ясного неба", false, 4); } return; }
            float now = Time.unscaledTime - kiteFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; } if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; }
            float s = 44 * u, w = 192 * u, gap = 8 * u, half = (w - gap) / 2, x = right - w, y = bottom - s; if (Key(new Rect(x, y, w, s), kiteAbove ? "people" : "kite", kiteAbove ? "Вид с лужайки" : "Вид со змея")) { kiteAbove = !kiteAbove; kiteHeld = false; k.Steer(null); KiteLook(); SoundView.Now?.Sounds.Tap(); return; } y -= s + gap;
            if (Key(new Rect(x, y, half, s), "rise", "Выше", false, k.Goal < Kiteflight.LONG - .01)) { k.Longer(1); SoundView.Now?.Hiss(1500, 2300, .35f, .03f, .8f); return; } if (Key(new Rect(x + half + gap, y, half, s), "sink", "Ниже", false, k.Goal > Kiteflight.SHORT + .01)) { k.Longer(-1); SoundView.Now?.Hiss(2300, 1500, .35f, .03f, .8f); return; }
            if (Key(new Rect(x - gap - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (Key(new Rect(x - gap - s, y, s, s), "brush", "", kitePaint, true, false, "Раскрасить")) { kitePaint = !kitePaint; SoundView.Now?.Sounds.Tap(); return; }
            float most = x - 2 * gap - s; YardWords(u, left, most, bottom, lays, yard.Name(0), 0); if (kitePaint) DrawKitePaint(k, u, left, most, bottom - 62 * u); Kiting();
        }
        // the colours, and the six pictures in them
        void DrawKitePaint(Kiteflight k, float u, float left, float right, float bottom)
        {
            float pad = 8 * u, gap = 5 * u, row = 40 * u, cell = Mathf.Min(58 * u, (right - left - 2 * pad - 5 * gap) / 6), high = cell * 1.16f, bw = 2 * pad + 6 * cell + 5 * gap, bh = 2 * pad + row + gap + high; var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); Sailpaper ??= new Kitepaper();
            kiteDyes ??= System.Array.ConvertAll(Kitecraft.DYES, d => d.A); int hit = Swatches(new Rect(bar.x + pad, bar.y + pad, bw - 2 * pad, row), kiteDyes, kiteDyes[k.Craft.Hue], u); if (hit >= 0) { k.Craft.Hue = System.Array.IndexOf(kiteDyes, hit); SoundView.Now?.Sounds.Tap(); }
            for (int m = 0; m < Kitecraft.MOTIFS.Length; m++) { var at = new Rect(bar.x + pad + m * (cell + gap), bar.y + pad + row + gap, cell, high); if (GUI.Button(at, new GUIContent("", Kitecraft.MOTIFS[m]), m == k.Craft.Motif ? btnOn : btn)) { k.Craft.Motif = m; SoundView.Now?.Sounds.Tap(); } GUI.DrawTexture(new Rect(at.x + 4 * u, at.y + 4 * u, cell - 8 * u, high - 8 * u), Sailpaper.Small(k.Craft.Hue, m), ScaleMode.ScaleToFit, true); }
        }
        int[] kiteDyes;
        void Kiting()
        {
            var e = Event.current; if (e.type == EventType.MouseDown && !kiteHeld) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; kiteHeld = true; kiteAt = e.mousePosition; e.Use(); return; } if (!kiteHeld) return; if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { kiteHeld = false; View.Kite.Steer(null); return; } if (e.type == EventType.MouseDrag) { kiteAt = e.mousePosition; e.Use(); }
        }
    }
}
