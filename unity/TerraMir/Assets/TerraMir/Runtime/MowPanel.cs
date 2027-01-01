// Step U1268: the player mows a meadow with a neighbour (Core/Mowlife): the finger on the grass leads the scythe, later the rake.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Mowview : Yardview
    {
        public readonly Mowlife Life; readonly double[] at; readonly double turn;
        public Mowview(LandView view)
        {
            Life = view.Mowlife; At = new Building { T = "", I = Life.CellI, J = Life.CellJ - 1, Done = true }; Hint = "Ведите пальцем по траве: коса пойдёт следом"; Times = "TerraMir.Mowtimes"; Names = Goes = new string[0]; All = ""; var o = Evening.Origin(view.Land, At.I, At.J); Life.Look(out double x, out double y, out double z, out double t); turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; at = new[] { x - o[0], y - o[1], z - o[2] };
            double far = Company.Far(Wide(-1, false)), best = -1, lean = 0; foreach (double a in new[] { 0, .2, -.2, .4, -.4 }) { double s = turn + a, open = view.Open(x, y + .05, z, System.Math.Sin(s) * System.Math.Cos(Mowlife.UP), System.Math.Sin(Mowlife.UP), System.Math.Cos(s) * System.Math.Cos(Mowlife.UP), far) - System.Math.Abs(a) * .5; if (open > best) { best = open; lean = a; } } Sides = new[] { turn + lean }; Tilts = new[] { Mowlife.UP };
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .74;
        public override double[] Seen(int k) => at; public override float Wide(int k, bool upright) => (Life.Deep > 1.5 ? .48f : .36f) * (upright ? 1.5f : 1);
        public override string Says(int k) => !Life.On ? "" : Life.Play.Tells(); public override string Name(int k) => Life.Title;
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string MOWN = "TerraMir.Mown", RICKS = "TerraMir.Ricks";      // RICKS: where the stacks stand
        bool mowHeld, mowAgain; float mowFrom; string mowShow = ""; readonly System.Random mowDice = new System.Random();

        void PlayMowing() => PlayMowing(double.NaN, 0);
        // by: near this place (the card of the stable), NaN: where one looks just now
        void PlayMowing(double byX, double byZ)
        {
            var life = View.Mowlife; if (life == null) return; var book = Mowbook.Read(PlayerPrefs.GetString(MOWN, "")); bool again = yard is Mowview && life.On, back = freeBack; double x = again ? life.X : double.IsNaN(byX) ? Rig.tx : byX, z = again ? life.Z : double.IsNaN(byX) ? Rig.tz : byZ;
            if (!life.Start(x, z, book.Next(mowDice.NextDouble)) && (again || !life.Start(View.Land.W / 2, 20, book.Next(mowDice.NextDouble)))) { Toast(again ? "Другой лужайки рядом нет" : life.Calls ? "Все жители сейчас заняты. Загляните чуть позже" : "Для сенокоса нужна ровная лужайка", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Mow); ClosePlace(); selB = null; mowHeld = false; mowShow = ""; mowFrom = Time.unscaledTime; life.Finished = Mowdone; life.Met = Mowmet; if (again) mowAgain = true; Sit(new Mowview(View)); mowAgain = false; if (again) freeBack = back; Rig.Sudden();
        }
        void LeaveMowing() { if (!(yard is Mowview y)) return; mowHeld = false; Rig.Scope = null; if (mowAgain) return; y.Life.Finished = null; y.Life.Met = null; y.Life.Stop(); }
        void Mowmet(int beast) { var book = Mowbook.Read(PlayerPrefs.GetString(MOWN, "")); bool first = book.Meet(beast); PlayerPrefs.SetString(MOWN, book.Saved); PlayerPrefs.Save(); yardNext = 0; if (first) Toast("Новый знакомый на лугу: " + Mowing.WHO[beast] + ". Уже " + book.Kinds + " из " + Mowing.BEASTS, false, 4); }
        void Mowdone(Mowing p) { var book = Mowbook.Read(PlayerPrefs.GetString(MOWN, "")); book.Stacks++; PlayerPrefs.SetString(MOWN, book.Saved); PlayerPrefs.Save(); SoundView.Now?.Sounds.Ok(); yardNext = 0; mowHeld = false; Toast(book.Stacks == 1 ? "Ваш первый стог сена! Он останется на лугу" : "Это уже ваш " + book.Stacks + "-й стог сена", false, 4); }
        bool Mowpoint(Mowlife life, Vector2 at, out double u, out double v) { var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); return life.Onground(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z, out u, out v); }

        void DrawMowing(float u, float left, float right, float top, float bottom)
        {
            var y = (Mowview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, room = right - 8 * u - s; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; } var p = life.Play;
            if (lays) { string now = p.Tells(); if (now != mowShow) { mowShow = now; yardNext = 0; } if (p.St != "done") Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; }
            if (p.St == "done") { float w = 148 * u; if (Key(new Rect(right - s - 8 * u - w, bottom - s, w, s), "again", "Другой луг")) { PlayMowing(); return; } room -= w + 8 * u; }
            if (p.St is "mow" or "rake" && e.type == EventType.Repaint) { float w = 190 * u, h = 12 * u; var at = new Rect(right - w - 8 * u, top + 8 * u, w, h); GUI.Box(new Rect(at.x - 8 * u, at.y - 8 * u, w + 16 * u, h + 16 * u), GUIContent.none, box); Bar(at, (float)(p.St == "mow" ? p.Mown : p.Heaped)); }
            float since = Time.unscaledTime - mowFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } YardWords(u, left, room, bottom, lays, y.Name(-1), -1);
            if (mowHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { mowHeld = false; p.Leave(); return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (p.St is "mow" or "rake" && Mowpoint(life, e.mousePosition, out double a, out double b) && System.Math.Abs(a) < 1.6 && b > .4 && b < 1.8 + p.Deep) { mowHeld = true; p.Lead(a, b); e.Use(); } } else if (mowHeld && e.type == EventType.MouseDrag) { if (Mowpoint(life, e.mousePosition, out double a, out double b)) p.Lead(a, b); e.Use(); }
        }
    }
}
