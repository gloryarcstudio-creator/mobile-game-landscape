// Step U1111: the leaves of the trees and bushes that belong to a building or a decoration grow on twigs, as those of the woods do (Core/Sprigs). Until now each was a leaf of its own cut out of the model
// (Core/Leafage), six triangles for every one of them, and a festival ground with its two small trees had more of them than ten birches. A twig is one card with nine leaves painted on it, in the place of
// three; it is cut out of its picture by the shader of the trees (Foliage), so the twigs are a model of their own that is drawn along with the building (Runtime/Draws).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Greenery
    {
        public readonly List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public readonly List<int> Tri = new List<int>();
        public readonly Barks.Coat Card = new Barks.Coat();            // where in the picture each corner lies
        public bool Any => Tri.Count > 0;
        // every so many leaves of a crown make a twig; so many times as long as a leaf it is; how wide to each side, of its length; how far it stands out
        internal const int EVERY = 3; const double LONG = 2.35, WIDE = .46, OUT = .42, FLAT = .08, SHORT = .86, LIES = .09, CLEAR = .034;
        Sculpt m; Sculpt Mine => m ??= new Sculpt(Pos, Nor, Col, Tri);

        // instead of the leaf from foot to tip whose upper side looks along n; c: its colour at its foot, there it is dimmed (Crowns.Blade); flat: it lies close to the crown and is shorter, under a blossom
        internal void Twig(double[] foot, double[] tip, double[] n, double[] c, bool flat)
        {
            var o = Sculpt.Less(tip, foot); double size = Math.Sqrt(Rounding.Dot(o, o)) / 1.15 * LONG * (flat ? SHORT : 1); n = Sculpt.Unit(n); double up = Rounding.Dot(o, n); if (flat) for (int i = 0; i < 3; i++) o[i] -= n[i] * up; o = Sculpt.Unit(o); for (int i = 0; i < 3; i++) o[i] += n[i] * (flat ? FLAT : OUT); o = Sculpt.Unit(o); var at = new double[3]; for (int i = 0; i < 3; i++) at[i] = foot[i] - o[i] * size * (flat ? .42 : .20) + (flat ? n[i] * size * LIES : 0);
            int no = Tri.Count / 6; double k = (.78 + .40 * Sculpt.Dice(no, 1114)) / .8; Sprigs.Sprig(Mine, Card, at, o, n, size, size * WIDE, new[] { c[0] * .52, c[1] * .55, c[2] * .60 }, new[] { c[0] * k, c[1] * k, c[2] * k * .9 }, 1, .14, 1);
        }

        // what a twig must not cover: the blossoms and the fruit on the crown, all that is not green among these corners. By cells
        internal sealed class Bare
        {
            const double CELL = .06; readonly Dictionary<(int, int, int), List<int>> at = new Dictionary<(int, int, int), List<int>>(); readonly List<double> pos; static int Of(double x) => (int)Math.Floor(x / CELL);
            public Bare(List<double> pos, List<double> col, Func<int, bool> green) { this.pos = pos; for (int k = 0; k < pos.Count / 3; k++) if (!green(k) && col[k * 3] > .30) { var key = (Of(pos[k * 3]), Of(pos[k * 3 + 1]), Of(pos[k * 3 + 2])); if (!at.TryGetValue(key, out var l)) at[key] = l = new List<int>(); l.Add(k); } }
            // whether something lies there, right under a twig from foot to tip or before it
            public bool Under(double[] foot, double[] tip, double[] n)
            {
                var o = Sculpt.Less(tip, foot); double size = Math.Sqrt(Rounding.Dot(o, o)) * LONG / 1.15; o = Sculpt.Unit(o); var mid = new double[3]; for (int i = 0; i < 3; i++) mid[i] = foot[i] + o[i] * size * .42; int r = (int)Math.Ceiling((size * .42 + CLEAR) / CELL);
                for (int a = -r; a <= r; a++) for (int b = -r; b <= r; b++) for (int c = -r; c <= r; c++) if (at.TryGetValue((Of(mid[0]) + a, Of(mid[1]) + b, Of(mid[2]) + c), out var l)) foreach (int k in l)
                {
                    var d = new[] { pos[k * 3] - foot[0], pos[k * 3 + 1] - foot[1], pos[k * 3 + 2] - foot[2] }; double along = Rounding.Dot(d, o); if (along < -.1 * size || along > size) continue; double high = Rounding.Dot(d, n); double side2 = Rounding.Dot(d, d) - along * along - high * high; if (Math.Abs(high) < size * .6 && side2 < size * WIDE * size * WIDE) return true;
                }
                return false;
            }
        }

        // all of it so much higher (Festivities.Rise)
        public void Lift(double by) { for (int k = 1; k < Pos.Count; k += 3) Pos[k] += by; }
    }
}
