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
        public readonly Barks.Coat Bark = new Barks.Coat();            // step U1118: the same for the corners of wood, on the picture of bark
        public readonly List<int> Hearts = new List<int>();            // step U1179: and the corners of the dark hearts under the leaves, which wear no picture
        public bool Any => Tri.Count > 0;
        // every so many leaves of a crown make a twig; so many times as long as a leaf it is; how wide to each side, of its length; how far it stands out
        internal const int EVERY = 3; const double LONG = 2.35, WIDE = .46, OUT = .42, FLAT = .08, SHORT = .86, LIES = .09, CLEAR = .034;
        Sculpt m; Sculpt Mine => m ??= new Sculpt(Pos, Nor, Col, Tri);

        // instead of the leaf from foot to tip whose upper side looks along n; c: its colour at its foot, there it is dimmed (Crowns.Blade); flat: it lies close to the crown and is shorter, under a blossom
        internal void Twig(double[] foot, double[] tip, double[] n, double[] c, bool flat, double part = 1)
        {
            var o = Sculpt.Less(tip, foot); double size = Math.Sqrt(Rounding.Dot(o, o)) / 1.15 * LONG * (flat ? SHORT : 1) * part; n = Sculpt.Unit(n); double up = Rounding.Dot(o, n); if (flat) for (int i = 0; i < 3; i++) o[i] -= n[i] * up; o = Sculpt.Unit(o); for (int i = 0; i < 3; i++) o[i] += n[i] * (flat ? FLAT : OUT); o = Sculpt.Unit(o); var at = new double[3]; for (int i = 0; i < 3; i++) at[i] = foot[i] - o[i] * size * (flat ? .42 : .20) + (flat ? n[i] * size * LIES : 0);
            int no = Tri.Count / 6; double k = (.78 + .40 * Sculpt.Dice(no, 1114)) / .8; Sprigs.Sprig(Mine, Card, at, o, n, size, size * WIDE, new[] { c[0] * .52, c[1] * .55, c[2] * .60 }, new[] { c[0] * k, c[1] * k, c[2] * k * .9 }, 1, .14, 1);
        }

        // step U1118: a trunk or a bough through these points, rounded between them, as thick as it is said there. swell: how much thicker it is so far along it (0 to 1) and round it; fine: how many times smaller its bark is than a wood's
        internal void Wood(double[][] at, double[] wide, double[] c, int sides, int seed, Func<double, double> light, Func<double, double, double> swell = null, double fine = 1)
        {
            int n = at.Length, from = Bark.At.Count; double Of(double t, out int k) { double u = Math.Min(n - 1 - 1e-9, Math.Max(0, t * (n - 1))); k = (int)u; return u - k; }
            double[] Line(double t) { double q = Of(t, out int k); double[] a = at[Math.Max(0, k - 1)], b = at[k], d = at[k + 1], e = at[Math.Min(n - 1, k + 2)]; var o = new double[3]; for (int i = 0; i < 3; i++) o[i] = .5 * (2 * b[i] + (d[i] - a[i]) * q + (2 * a[i] - 5 * b[i] + 4 * d[i] - e[i]) * q * q + (3 * b[i] - a[i] - 3 * d[i] + e[i]) * q * q * q); return o; }
            Barks.Coated(Mine, Bark, 3 * (n - 1), sides, Line, (t, w) => { double q = Of(t, out int k); return (wide[k] + (wide[k + 1] - wide[k]) * q) * (swell == null ? 1 + .05 * Math.Sin(w * 2 + t * 9 + seed) : swell(t, w)); }, c, light ?? (t => 1), seed); if (fine != 1) Bark.Finer(from, fine);
        }
        // a tuft of sprigs at the end of a bough, spread round the way d; the inner ones stand up, the outer ones hang over
        internal void Spray(double[] o, double[] d, int n, double size, int seed, double spread, double[] dark, double[] pale)
        {
            d = Sculpt.Unit(d); var a = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .8 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var b = Rounding.Cross(d, a);
            for (int k = 0; k < n; k++)
            {
                double w = k * 2.39996 + seed, q = spread * Math.Sqrt((k + .5) / n), long1 = size * (.80 + .40 * Sculpt.Dice(k, seed)) * (1.12 - .24 * k / n), tone = Sculpt.Dice(k, seed + 1); double[] e = new double[3], up = new double[3], at = new double[3], c = new double[3], root = new double[3];
                for (int i = 0; i < 3; i++) e[i] = d[i] + (a[i] * Math.Cos(w) + b[i] * Math.Sin(w)) * q; e = Sculpt.Unit(e); double flat = e[1]; up = Math.Abs(flat) > .93 ? new[] { Math.Cos(w), .3, Math.Sin(w) } : new[] { -e[0] * flat, 1 - e[1] * flat, -e[2] * flat };
                for (int i = 0; i < 3; i++) { at[i] = o[i] - e[i] * long1 * .06; c[i] = dark[i] + (pale[i] - dark[i]) * tone; root[i] = c[i] * .55; } Sprigs.Sprig(Mine, Card, at, e, Sculpt.Unit(up), long1, long1 * WIDE, root, c, 1, .22, 2);
            }
        }

        // the flat cushion of an acacia's crown: sprigs so long all over it, level ones, lighter above; none hang below it
        internal void Cushion(double[] mid, double[] half, double size, int seed, double[] dark, double[] pale)
        {
            int n = (int)(6.5 * half[0] * half[2] / (size * size * WIDE) + 9); for (int k = 0; k < n; k++)
            {
                double y = 1 - 1.42 * (k + .5) / n, r = Math.Sqrt(Math.Max(0, 1 - y * y)), w = k * 2.39996 + seed, own = Sculpt.Dice(k, seed), turn = w + 1.5 * (Sculpt.Dice(k, seed + 2) - .5), long1 = size * (.75 + .5 * own), tone = .30 + .55 * Math.Max(0, y) + .35 * (Sculpt.Dice(k, seed + 1) - .5);
                var at = new[] { mid[0] + half[0] * r * Math.Cos(w) * .80 - Math.Cos(turn) * long1 * .22, mid[1] + half[1] * y * .85, mid[2] + half[2] * r * Math.Sin(w) * .80 - Math.Sin(turn) * long1 * .22 }; double lift = .10 + .34 * own + .25 * Math.Max(0, y) - (y < 0 ? .25 : 0);
                var c = new double[3]; for (int i = 0; i < 3; i++) c[i] = dark[i] + (pale[i] - dark[i]) * tone; Sprigs.Sprig(Mine, Card, at, Sculpt.Unit(new[] { Math.Cos(turn), lift, Math.Sin(turn) }), new[] { Math.Cos(w) * r * .5, 1, Math.Sin(w) * r * .5 }, long1, long1 * WIDE, new[] { c[0] * .6, c[1] * .6, c[2] * .6 }, c, 1, .16, 1);
            }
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
