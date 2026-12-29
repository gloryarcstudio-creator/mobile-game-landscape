using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // Step U1088: a building is finished. It only gave a little jump and the message named it; now the dust of the last work rolls out from under its walls all round, and a handful of
    // golden stars leaps up from the roof and falls down beside it. All of it is worked out from the time since then, nothing is remembered.
    public static class Ovation
    {
        public const double LASTS = 2.4, ROLLS = 1.5; public const int DUST = 22, STARS = 18;
        public static readonly int[] COLS = { 0xf6c445, 0xfff1c4, 0xf08a4b, 0x3fb3a6 };      // gold most of all, cream, coral, teal

        // the k-th cloud of dust, from the middle of the building; hx, hz: half of its width and depth; part: how much of its life is behind it
        public static bool Dust(int k, double t, double hx, double hz, out double x, out double y, out double z, out double r, out double part)
        {
            part = (t - .10 * Sculpt.Dice(k, 71)) / (ROLLS * (.7 + .3 * Sculpt.Dice(k, 72))); double a = 2 * Math.PI * (k + .7 * Sculpt.Dice(k, 73)) / DUST, c = Math.Cos(a), s = Math.Sin(a);
            // from the wall itself, whether the building is long or square
            double wall = 1 / Math.Max(Math.Abs(c) / Math.Max(.1, hx), Math.Abs(s) / Math.Max(.1, hz)), out_ = 1 - Math.Exp(-3.2 * Math.Max(0, Math.Min(1, part))); double far = wall * .92 + (.45 + .35 * Sculpt.Dice(k, 74)) * out_;
            x = c * far; z = s * far; y = .10 + .20 * out_; r = .20 + .30 * out_; return part >= 0 && part < 1;
        }

        // the k-th star: up from the roof (high) and down to the ground (0) in a bow, turning; size 1 on its way, small as it begins and as it goes
        public static bool Star(int k, double t, double hx, double hz, double high, out double x, out double y, out double z, out double size, out double turn)
        {
            double at = t - .05 - .16 * Sculpt.Dice(k, 81), life = 1.35 + .65 * Sculpt.Dice(k, 82), a = 2 * Math.PI * (k * .618 + .1 * Sculpt.Dice(k, 83)), speed = .55 + .75 * Sculpt.Dice(k, 84), up = 2.0 + 1.1 * Sculpt.Dice(k, 85);
            x = y = z = size = turn = 0; if (at < 0 || at >= life) return false;
            x = Math.Cos(a) * (hx * .45 + speed * at); z = Math.Sin(a) * (hz * .45 + speed * at); y = Math.Max(.12, high * .85 + up * at - 2.5 * at * at); turn = at * (2.6 + 3 * Sculpt.Dice(k, 86)) + k;
            size = Math.Min(1, at / .14) * Math.Min(1, (life - at) / .35); return true;
        }
        public static int Colour(int k) => k % 2 == 0 ? COLS[0] : COLS[1 + k / 2 % 3];

        // a plump star with five rays, as wide as 2, its flat sides to ±z; shades of white, the colour goes over it
        public static void Shape(List<double> pos, List<double> nor, List<double> col, List<int> tri) => Herds.Plumpstar(new Sculpt(pos, nor, col, tri));
    }

    public static partial class Herds
    {
        internal static void Plumpstar(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                int from = m.Count, first = m.Tri.Count; double[] white = { 1, 1, 1 }, out_ = { 0, 0, s }; m.Corner(C(0, 0, s * .36), out_, white, 1);
                for (int k = 0; k < 10; k++) { double a = Math.PI * k / 5 + Math.PI / 2, r = k % 2 == 0 ? 1 : .50; m.Corner(C(Math.Cos(a) * r, Math.Sin(a) * r, 0), out_, white, k % 2 == 0 ? .92 : .84); }
                for (int k = 0; k < 10; k++) m.Face(from, from + 1 + k, from + 1 + (k + 1) % 10); m.Light(from, first);
            }
        }
    }
}
