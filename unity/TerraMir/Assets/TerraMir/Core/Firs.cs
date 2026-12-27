// Step U756: the conifers of the forest, of the hills and of the snow. As exported each was a smooth drop with a pattern on it. Here they have boughs in layers: every bough droops from the trunk, wider
// in its middle, with side twigs and a tip that turns up a little; light green at the tips, dark within; in the snow it carries snow along its back. As high and as wide as before, in the same colours (those in the snow until step U960).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Firs
    {
        public static bool Is(string kind) => kind == "fir" || kind == "rock" || kind == "snow";

        // far: the same boughs, but simpler ones, for a distance. Until step U871 it had fewer and larger ones, and on a phone the wood changed its shape as the camera came nearer
        public static void Make(string kind, bool far, List<double> pos, List<double> nor, List<double> col, List<int> tri, List<float> twig = null)
        {
            if (twig != null) { Needled(kind, far, pos, nor, col, tri, twig); return; }
            var m = new Sculpt(pos, nor, col, tri); bool snow = kind == "snow"; double top = kind == "fir" ? 2.03 : kind == "rock" ? 1.83 : 1.92, wide = kind == "fir" ? .63 : kind == "rock" ? .69 : .67; int seed = kind[0];
            double[] deep = kind == "fir" ? new[] { .020, .130, .085 } : kind == "rock" ? new[] { .040, .165, .080 } : new[] { .020, .100, .072 }, low = kind == "fir" ? new[] { .055, .265, .135 } : kind == "rock" ? new[] { .095, .30, .125 } : new[] { .030, .190, .105 },
                high = kind == "fir" ? new[] { .155, .43, .165 } : kind == "rock" ? new[] { .235, .49, .145 } : new[] { .060, .300, .150 }, white = { .87, .92, .97 }, bark = { .29, .155, .06 };
            m.Stick(new[] { new double[] { 0, -.05, 0 }, new double[] { 0, .45, 0 } }, new[] { .11, .075 }, bark, t => .9 - .35 * t, far ? 4 : 6);
            // what is seen between the boughs: a dark cone
            { int n = far ? 5 : 8, from = m.Count; double rise = snow ? .06 : .2; double[] y = { .30, .46, 1.1, top - .16 }, r = { .16, wide * .5, wide * .23, .012 }; for (int k = 0; k < 4; k++) for (int s = 0; s < n; s++) { double w = 2 * Math.PI * (s + k * .5) / n; m.Corner(new[] { Math.Cos(w) * r[k], y[k], Math.Sin(w) * r[k] }, new[] { Math.Cos(w), .3, Math.Sin(w) }, new[] { deep[0] + (low[0] - deep[0]) * k * rise, deep[1] + (low[1] - deep[1]) * k * rise, deep[2] + (low[2] - deep[2]) * k * rise }, .8); } for (int k = 0; k < 3; k++) for (int s = 0; s < n; s++) { int a = from + k * n + s, b = from + k * n + (s + 1) % n; m.Face(a, b, a + n); m.Face(b, b + n, a + n); } }
            int layers = 8; double turn = 0;
            for (int q = 0; q < layers; q++)
            {
                double t = (double)q / (layers - 1), root = .50 + (top - .20 - .50) * Math.Pow(t, .93), reach = wide * (1 - .80 * Math.Pow(t, 1.2)) * (q == 0 ? .93 : 1), fall = .27 * (1 - t) + .05, up = .55 + .45 * t; int n = q < 3 ? 11 : q < 5 ? 9 : q < 7 ? 7 : 5; turn += 2.4 + .3 * Sculpt.Dice(q, seed);
                for (int k = 0; k < n; k++)
                {
                    double w = turn + 2 * Math.PI * (k + .34 * (Sculpt.Dice(k + q * 17, seed) - .5)) / n, much = .88 + .2 * Sculpt.Dice(k + q * 13, seed + 3), light = (.86 + .26 * Sculpt.Dice(k + q * 11, seed + 7)) * (.80 + .26 * t); Bough(w, root + .05 * (Sculpt.Dice(k + q * 19, seed + 5) - .5), reach * much, fall * (.85 + .3 * Sculpt.Dice(k + q * 23, seed + 9)), 2 * Math.PI * reach / n * .66, light, t);
                }
            }
            // its leader
            { int a = m.Corner(new double[] { .012, top, .008 }, new double[] { 0, 1, 0 }, high, 1.05), from = m.Count, n = far ? 3 : 5; for (int s = 0; s < n; s++) { double w = 2 * Math.PI * s / n; m.Corner(new[] { Math.Cos(w) * .055, top - .24, Math.Sin(w) * .055 }, new[] { Math.Cos(w), .5, Math.Sin(w) }, high, .85); } for (int s = 0; s < n; s++) m.Face(a, from + s, from + (s + 1) % n); }
            // and its cap of snow with an edge of its own (step U962); white that ran down into the green was a pale spike
            if (snow) { int n = far ? 3 : 6, a = m.Corner(new double[] { .012, top + .012, .008 }, new double[] { 0, 1, 0 }, white), from = m.Count; for (int s = 0; s < n; s++) { double w = 2 * Math.PI * s / n + .3, down = far ? .15 : s % 2 == 0 ? .17 : .11, r = .055 * down / .24 + .012; m.Corner(new[] { Math.Cos(w) * r, top - down, Math.Sin(w) * r }, new[] { Math.Cos(w), .5, Math.Sin(w) }, white, .95); } for (int s = 0; s < n; s++) m.Face(a, from + (s + 1) % n, from + s); }

            void Bough(double w, double root, double reach, double fall, double half, double light, double t)
            {
                double c = Math.Cos(w), s = Math.Sin(w); double Drop(double f) => root - fall * (1.12 * f - .1 * f * f * f * f) - .06 * fall * Math.Sin(f * 3.1); var tone = new double[3];
                int At(double f, double side, double sink, double pale, double cover)
                {
                    double r = reach * f, x = c * r - s * side * half, z = s * r + c * side * half, y = Drop(f) - sink * half; for (int i = 0; i < 3; i++) { double g = deep[i] + (low[i] + (high[i] - low[i]) * t - deep[i]) * Math.Min(1, pale * 1.5); if (pale > .66) g += (high[i] - g) * (pale - .66) * 1.6; tone[i] = cover > 0 ? white[i] * cover : g; }
                    return m.Corner(new[] { x, y, z }, new[] { c * .55 - s * side * .5, .75, s * .55 + c * side * .5 }, tone, cover > 0 ? 1 : light);
                }
                int o = At(.06, 0, 0, .1, 0), tip = At(1, 0, 0, 1, 0), mid = At(.62, 0, -.1, .62, 0); if (snow) Snow();
                if (far) { bool small = t > .8; for (int k = -1; k < 2; k += 2) { int b = At(.60, k, .34, .7, 0); if (small) { m.Face(o, b, tip); continue; } m.Face(o, b, mid); m.Face(b, tip, mid); } return; }
                int near = At(.32, 0, -.06, .34, 0);
                for (int k = -1; k < 2; k += 2)
                {
                    double j = .9 + .2 * Sculpt.Dice(w * 7, k + seed); int a = At(.26, k * .42, .16, .25, 0), b = At(.60 * j, k * 1.0, .40, .8, 0), d = At(.66 * j, k * .46, .12, .55, 0), e = At(.88 * j, k * .52, .22, .95, 0), f = At(.88, k * .16, .04, .8, 0);
                    m.Face(o, a, near); m.Face(a, b, near); m.Face(near, b, mid); m.Face(b, d, mid); m.Face(d, e, mid); m.Face(e, f, mid); m.Face(f, tip, mid);
                }

                // step U960: what lies on it, with an edge of its own; white that ran out into the green made every tree mint
                void Snow()
                {
                    double own = .85 + .3 * Sculpt.Dice(w * 5, seed + 1), end = .84 + .10 * Sculpt.Dice(w * 3, seed + 2); int a = At(.08, 0, -.10, 0, .92), z = At(end, 0, -.10, 0, 1), rise = far ? -1 : At(.40, 0, -.30, 0, 1), top = far ? -1 : At(.68, 0, -.30, 0, 1);
                    for (int k = -1; k < 2; k += 2)
                    {
                        int e = At(.64, k * .50 * own, .06, 0, .93); if (far) { m.Face(a, e, z); continue; } int b = At(.36, k * .36 * own, -.02, 0, .93); m.Face(a, b, rise); m.Face(b, e, rise); m.Face(rise, e, top); m.Face(e, z, top);
                    }
                }
            }
        }

        // step U1000: the same tree with boughs of needles (Core/Needles). Each bough is a bent card; twig: three numbers a corner, the place in the picture and Needles.CARD, or zeros for bark and snow. What lies
        // within is dark, so that the layers stand out from one another, and there are more of them near the top, where a bare stick had shown
        static void Needled(string kind, bool far, List<double> pos, List<double> nor, List<double> col, List<int> tri, List<float> twig)
        {
            var m = new Sculpt(pos, nor, col, tri); bool snow = kind == "snow"; double top = kind == "fir" ? 2.03 : kind == "rock" ? 1.83 : 1.92, wide = kind == "fir" ? .66 : kind == "rock" ? .71 : .69; int seed = kind[0];
            double[] deep = kind == "fir" ? new[] { .012, .085, .060 } : kind == "rock" ? new[] { .026, .110, .056 } : new[] { .012, .070, .052 }, low = kind == "fir" ? new[] { .075, .330, .165 } : kind == "rock" ? new[] { .125, .375, .150 } : new[] { .045, .255, .140 },
                high = kind == "fir" ? new[] { .215, .56, .205 } : kind == "rock" ? new[] { .315, .62, .180 } : new[] { .095, .410, .200 }, white = { .87, .92, .97 }, bark = { .29, .155, .06 };
            // step U1009: its trunk wears bark and stands on roots (Core/Barks)
            var coat = new Barks.Coat(); double Thick(double t, double w) { double k = Math.Max(0, 1 - t / .30); return (.108 - .033 * t) * (1 + (far ? 0 : .04 * Math.Sin(w * 2 + t * 5 + seed) + .7 * k * k * Math.Pow(.5 + .5 * Math.Cos(w * 5 + seed + .5 * Math.Sin(w * 2)), 1.5)) + .16 * k * k); }
            Barks.Coated(m, coat, far ? 2 : 6, far ? 5 : 11, t => new[] { 0, -.05 + .50 * Math.Pow(t, 1.3), 0 }, (t, w) => Thick(Math.Pow(t, 1.3), w), bark, t => .98 - .36 * t, seed);
            while (twig.Count < m.Count * 3) twig.Add(0); for (int k = 0; k < coat.At.Count; k++) { int v = coat.At[k] * 3; twig[v] = (float)coat.U[k]; twig[v + 1] = (float)coat.V[k]; twig[v + 2] = Barks.CARD; }
            { int n = far ? 5 : 8, from = m.Count; double[] y = { .30, .44, 1.1, top - .14 }, r = { .14, wide * .40, wide * .17, .010 }; for (int k = 0; k < 4; k++) for (int s = 0; s < n; s++) { double w = 2 * Math.PI * (s + k * .5) / n; m.Corner(new[] { Math.Cos(w) * r[k], y[k], Math.Sin(w) * r[k] }, new[] { Math.Cos(w), .3, Math.Sin(w) }, deep, .8 + .12 * k); } for (int k = 0; k < 3; k++) for (int s = 0; s < n; s++) { int a = from + k * n + s, b = from + k * n + (s + 1) % n; m.Face(a, b, a + n); m.Face(b, b + n, a + n); } }
            const int LAYERS = 10; double turn = 0; for (int q = 0; q < LAYERS; q++)
            {
                double t = (double)q / (LAYERS - 1), root = .50 + (top - .12 - .50) * Math.Pow(t, .93), reach = wide * (1 - .84 * Math.Pow(t, 1.12)) * (q == 0 ? .93 : 1), fall = .29 * (1 - t) + .035; int n = q < 3 ? 11 : q < 5 ? 9 : q < 7 ? 8 : q < 9 ? 6 : 5; if (far) n = n * 3 / 4; turn += 2.4 + .3 * Sculpt.Dice(q, seed);
                for (int k = 0; k < n; k++)
                {
                    double w = turn + 2 * Math.PI * (k + .34 * (Sculpt.Dice(k + q * 17, seed) - .5)) / n, much = .88 + .2 * Sculpt.Dice(k + q * 13, seed + 3), light = (.76 + .42 * Sculpt.Dice(k + q * 11, seed + 7)) * (.84 + .22 * t); Spray(w, root + .05 * (Sculpt.Dice(k + q * 19, seed + 5) - .5), reach * much, fall * (.75 + .5 * Sculpt.Dice(k + q * 23, seed + 9)), 2 * Math.PI * reach / n * (far ? .88 : .78), light, t);
                }
            }
            // its leader: two upright cards, one across the other; as light as the boughs under it (step U1008), not a pale feather
            var crest = new double[3]; for (int i = 0; i < 3; i++) crest[i] = low[i] + (high[i] - low[i]) * .30;
            for (int s = 0; s < 2; s++) { double w = .4 + s * Math.PI / 2, x = Math.Cos(w) * .062, z = Math.Sin(w) * .062; int a = Card(new[] { -x, top - .27, -z }, new[] { -z * 9, .6, x * 9 }, crest, .66, 0, .30), b = Card(new[] { x, top - .27, z }, new[] { -z * 9, .6, x * 9 }, crest, .66, 1, .30), c = Card(new[] { x, top + .010, z }, new[] { -z * 9, .8, x * 9 }, crest, 1.02, 1, 1), d = Card(new[] { -x, top + .010, -z }, new[] { -z * 9, .8, x * 9 }, crest, 1.02, 0, 1); m.Face(a, b, c); m.Face(a, c, d); }
            if (snow) { int n = far ? 3 : 6, a = m.Corner(new double[] { .003, top + .012, .002 }, new double[] { 0, 1, 0 }, white), from = m.Count; for (int s = 0; s < n; s++) { double w = 2 * Math.PI * s / n + .3, down = far ? .13 : s % 2 == 0 ? .15 : .10, r = .050 * down / .24 + .006; m.Corner(new[] { Math.Cos(w) * r, top - down, Math.Sin(w) * r }, new[] { Math.Cos(w), .5, Math.Sin(w) }, white, .95); } for (int s = 0; s < n; s++) m.Face(a, from + (s + 1) % n, from + s); }
            while (twig.Count < m.Count * 3) twig.Add(0);

            int Card(double[] at, double[] up, double[] tone, double light, double u, double v) { int k = m.Corner(at, up, tone, light); while (twig.Count < k * 3) twig.Add(0); twig.Add((float)u); twig.Add((float)v); twig.Add((float)(snow ? Needles.COLD : Needles.CARD)); return k; }
            void Spray(double w, double root, double reach, double fall, double half, double light, double t)
            {
                double c = Math.Cos(w), s = Math.Sin(w); double Drop(double f) => root - fall * (1.12 * f - .1 * f * f * f * f) - .06 * fall * Math.Sin(f * 3.1); var tone = new double[3];
                double[] At(double f, double side, double sink) { double r = reach * f, h = half * side; return new[] { c * r - s * h, Drop(f) - sink * half, s * r + c * h }; }
                int Leaf(double f, double side) { double pale = Math.Min(1, .04 + 1.02 * f * f); for (int i = 0; i < 3; i++) { double tip = low[i] + (high[i] - low[i]) * (.35 + .65 * t); tone[i] = deep[i] + (tip - deep[i]) * pale * (side == 0 ? .92 : 1); } return Card(At(f, side, side == 0 ? 0 : .30), new[] { c * .55 - s * side * .5, .75, s * .55 + c * side * .5 }, tone, light, .5 + .5 * side, f / 1.06); }
                double[] rows = far ? new[] { .02, .55, 1.06 } : new[] { .02, .36, .70, 1.06 }; int from = m.Count; foreach (double f in rows) for (int k = -1; k < 2; k++) Leaf(f, k);
                for (int r = 0; r + 1 < rows.Length; r++) for (int k = 0; k < 2; k++) { int a = from + r * 3 + k; m.Face(a, a + 1, a + 4); m.Face(a, a + 4, a + 3); }
            }
        }
    }
}
