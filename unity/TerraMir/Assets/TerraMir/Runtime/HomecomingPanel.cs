// Step U1261: a look at the ship that has come back to its yard (Core/Homecoming): from over the water, with the village behind it, or at its deck with what it brings; those aboard tell where they have been, one tale after another, and with
// «В добрый путь!» it sets sail again and the camera goes with it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Homeview : Yardview
    {
        public const int DECK = 0; public readonly Homecoming Life; readonly LandView view; readonly double side;
        public Homeview(LandView view)
        {
            this.view = view; Life = view.Homecoming; At = Life.Yard1; Times = "TerraMir.Shipback"; Hint = "Послушайте, где побывала команда"; Names = new[] { "Палуба" }; Goes = new[] { "На палубу" }; All = "Весь корабль"; Life.Here(out double x, out double z);
            // from the sea, so that the shore is behind it; rather from where nothing stands in between, nor beside the camera
            double to = System.Math.Atan2(x - At.I - 1, z - At.J - 1), far = Company.Far(1.6f) - .9, best = 1e9; side = to; double Free(double s, double more = 1) => System.Math.Min(1, view.Open(x + .9 * System.Math.Sin(s), LandShape.WATER + .7, z + .9 * System.Math.Cos(s), System.Math.Sin(s) * .97, .24, System.Math.Cos(s) * .97, (float)(far * more)) / far / more);
            for (int k = -12; k <= 12; k++) { double a = .2 * k, s = to + a, cost = .30 * System.Math.Abs(a) + 6 * (1 - Free(s)) + 1.2 * (4 - Free(s - .22, 1.2) - Free(s + .22, 1.2) - Free(s - .42, 1.2) - Free(s + .42, 1.2)); if (cost < best - 1e-9) { best = cost; side = s; } } if (System.Math.Abs(side) < 1e-3) side = 1e-3;
            Sides = new[] { side, side - .18 }; Tilts = new[] { .20, .34 };
        }
        public override double Front(int k) => side;
        public override bool Stays(int k) => true;
        public override double Nearest => .8;
        public override double[] Opens(int k) { var o = Evening.Origin(view.Land, At.I, At.J); Life.Here(out double x, out double z); return new[] { x - o[0] - 1.4, 2.9, z - o[2] - 1.4, x - o[0] + 1.4, z - o[2] + 1.4 }; }
        public override double[] Seen(int k) { var o = Evening.Origin(view.Land, At.I, At.J); var p = k == DECK ? Life.Of(0, .66, .52) : Life.Of(0, .78, .70); return new[] { p[0] - o[0], p[1] - o[1] - (k == DECK ? .10 : .16), p[2] - o[2] }; }
        public override float Wide(int k, bool upright) => (k == DECK ? .62f : 1.62f) * (upright ? 1.2f : 1);
        public override string Says(int k) => Life.St == "goes" ? "Уходит в море. До новой встречи!" : Life.St == "come" ? "Подходит к берегу" : Life.Says;
        public override string Name(int k) => "Корабль " + Life.Ship.Called;
        public override IEnumerable<Folk.Person> People(int k) { yield break; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        void PlayShipback()
        {
            var h = View.Homecoming; if (h == null || !h.Here(out _, out _) || h.Yard1 == null) { Toast("Корабль уже ушёл в море", false, 3); return; } SoundView.Now?.Sounds.Tap(); ClosePlace(); selB = null; View.Picked = null; View.PickedKid = null; Sit(new Homeview(View));
        }
        // a touch on the ship, as it comes or lies at anchor
        bool TouchShipback(Vector2 screen)
        {
            var h = View.Homecoming; if (h == null || !h.Here(out double x, out double z) || Hidden1(x, z)) return false; float best = 30 * U * 30 * U; for (int k = 0; k < 5; k++) { var p = k == 0 ? h.Of(0, .6, .7) : k == 1 ? h.Of(0, .7, 1.3) : k == 2 ? h.Of(0, .7, .1) : k == 3 ? h.Of(0, 1.1, .65) : h.Of(0, 1.6, .65); if (Offscreen(screen, p[0], p[1], p[2]) < best) { PlayShipback(); return true; } } return false;
        }
        bool Hidden1(double x, double z) { int i = (int)System.Math.Floor(x), j = (int)System.Math.Floor(z); return View.Land.Inb(i, j) && View.Lands.Hidden(View.Land.Idx(i, j)); }

        // the keys: the next tale, a good journey. True: something was pressed, or it has gone
        bool DrawShipback(float u, float right, float bottom, float w, float s)
        {
            var h = ((Homeview)yard).Life; if (!h.On) { if (Event.current.type == EventType.Layout) EndYard(); return true; } if (h.St != "lies") return false; var key = new Rect(right - w, bottom - 2 * s - 8 * u, w, s); if (!h.Bidden) { if (Key(key, "boat", "В добрый путь!")) { if (h.Bids()) { if (yard.Sight >= 0) YardStep(-1); Toast("Команда машет на прощание", false, 3); } return true; } key.y -= s + 8 * u; }
            if (Key(key, "news", "Что ещё видели?", true)) { h.Next1(); yardNext = 0; return true; } return false;
        }
    }
}
