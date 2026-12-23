// Step U745: the wings of the butterflies and dragonflies. On the page a butterfly's wing is two orange boxes on black ones, or a triangle, a dragonfly's four flat boards. Here a butterfly has
// a forewing and a hindwing of their true outline, their colour lies between dark veins, with a dark edge and pale dots where the kind has them; a dragonfly's wings are long and round at the
// end. Runtime/BuildingView takes these shapes in place of the exported ones: as large, at the same place. The models look along +z.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Flutter
    {
        // a kind: the colour between the veins, the colour of veins and edge, how far out the colour goes, how wide the veins are, the pale dots in the edge
        sealed class Look { public double[] Field, Edge; public double Out = .84, Vein = .12; public bool Dots, Tip; }
        static readonly double[] BLACK = { .012, .010, .010 }, DOT = { .92, .87, .75 };
        // the outlines from the root on, the front first: x in the length of the wing, z in what lies before the root (above 0) and behind it (below)
        static readonly double[][] FORE = { P(.06, .20), P(.42, .70), P(.76, .97), P(.95, 1), P(1, .80), P(.94, .48), P(.86, .16), P(.80, -.08) }, HIND = { P(.70, -.04), P(.86, -.26), P(.88, -.52), P(.76, -.78), P(.56, -.96), P(.34, -1), P(.15, -.80), P(.06, -.40) };
        static double[] P(double x, double z) => new[] { x, z };

        public static bool Is(string type) => type.StartsWith("puddler_wing", StringComparison.Ordinal) || type == "monarch_wing_r" || type == "monarch_wing_l" || type == "cb_wr" || type == "cb_wl" || type == "rs_bfl_wings" || type == "dragonfly_wings";

        static Look Of(string type, double[] own)
        {
            double[] Dim(double k) => new[] { own[0] * k, own[1] * k, own[2] * k };
            if (type.StartsWith("monarch", StringComparison.Ordinal)) return new Look { Field = new[] { .90, .22, .008 }, Edge = BLACK, Out = .80, Vein = .11, Dots = true };
            if (type.StartsWith("cb_", StringComparison.Ordinal)) return new Look { Field = new[] { .88, .55, .06 }, Edge = new[] { .16, .06, .012 }, Out = .82, Vein = .10, Dots = true };
            if (type == "rs_bfl_wings") return new Look { Field = own, Edge = Dim(.30), Out = .84, Vein = .10 };
            if (own[2] > own[0] * 1.5) return new Look { Field = own, Edge = Dim(.16), Out = .88, Vein = .07 };       // the blues
            if (own[2] > .6) return new Look { Field = own, Edge = Dim(.80), Out = .93, Vein = .05, Tip = true };       // the whites: a dark tip
            return own[1] > own[0] * .6 ? new Look { Field = own, Edge = Dim(.68), Out = .93, Vein = .05 } : new Look { Field = own, Edge = BLACK, Out = .84, Vein = .10 };   // the brimstone, the coppers
        }

        // p, c: the exported corners (three numbers each) and their colours; pos, nor, col, tri: as in Plumage
        public static bool Shape(string type, IReadOnlyList<double> p, IReadOnlyList<double> c, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!Is(type) || p.Count < 9) return false; var lo = new[] { 1e9, 1e9, 1e9 }; var hi = new[] { -1e9, -1e9, -1e9 }; var own = new double[3]; for (int k = 0; k < p.Count; k++) { lo[k % 3] = Math.Min(lo[k % 3], p[k]); hi[k % 3] = Math.Max(hi[k % 3], p[k]); own[k % 3] += c[k] * 3 / p.Count; }
            var m = new Sheet { Pos = pos, Nor = nor, Col = col, Tri = tri, Y = (lo[1] + hi[1]) / 2 };
            if (type == "dragonfly_wings") { foreach (int s in new[] { 1, -1 }) { Long(m, s, .010, hi[0], .050, .014, .16); Long(m, s, .008, hi[0] * .92, .026, .017, -.12); } return true; }
            var look = Of(type, own); if (hi[0] > .01) Wing(m, look, 1, hi[0], hi[2], -lo[2]); if (lo[0] < -.01) Wing(m, look, -1, -lo[0], hi[2], -lo[2]); return true;
        }

        sealed class Sheet
        {
            public List<double> Pos, Nor, Col; public List<int> Tri; public double Y;
            int Corner(double x, double y, double z, double[] c, double light, int up) { Pos.Add(x); Pos.Add(Y + y * up); Pos.Add(z); Nor.Add(0); Nor.Add(up); Nor.Add(0); for (int q = 0; q < 3; q++) Col.Add(Math.Min(1, c[q] * light)); return Pos.Count / 3 - 1; }
            // a flat piece with these corners (x, z, light), seen from above and from below, so high over the middle
            public void Piece(double high, double[] c, params double[][] v)
            {
                foreach (int up in new[] { 1, -1 })
                {
                    int first = Pos.Count / 3; double turn = 0; for (int k = 0; k < v.Length; k++) { var a = v[k]; var b = v[(k + 1) % v.Length]; turn += a[0] * b[1] - b[0] * a[1]; Corner(a[0], high, a[1], c, a.Length > 2 ? a[2] : 1, up); }
                    bool over = (turn < 0) == (up > 0); for (int k = 1; k + 1 < v.Length; k++) { Tri.Add(first); Tri.Add(first + (over ? k : k + 1)); Tri.Add(first + (over ? k + 1 : k)); }
                }
            }
        }

        static void Wing(Sheet m, Look look, int s, double length, double before, double behind)
        {
            double lift = length * .012;
            for (int part = 0; part < 2; part++)
            {
                var o = part == 0 ? FORE : HIND; double rz = part == 0 ? .10 * before : -.06 * behind; double[] At(double[] q) => new[] { s * q[0] * length, q[1] * (q[1] > 0 ? before : behind) }; var root = new[] { 0, rz };
                var rim = new double[o.Length + 1][]; rim[0] = root; for (int k = 0; k < o.Length; k++) rim[k + 1] = At(o[k]); double low = part * lift * .5; m.Piece(low, look.Edge, rim);
                for (int k = 0; k + 1 < o.Length; k++)
                {
                    var a = At(o[k]); var b = At(o[k + 1]); double g = look.Vein, near = .16; double[] Spot(double side, double far, double light) => new[] { root[0] + (a[0] + (b[0] - a[0]) * side - root[0]) * far, root[1] + (a[1] + (b[1] - a[1]) * side - root[1]) * far, light };
                    bool tip = look.Tip && part == 0 && (k == 2 || k == 3); double far = tip ? .74 : look.Out;
                    m.Piece(low + lift, look.Field, Spot(g * 1.6, near, .72), Spot(g, far, 1), Spot(1 - g, far, 1), Spot(1 - g * 1.6, near, .72)); if (tip) m.Piece(low + lift, BLACK, Spot(.02, .76, 5), Spot(.02, .99, 4), Spot(.98, .99, 4), Spot(.98, .76, 5));
                    if (look.Dots) { double e = (look.Out + 1) / 2, h = .045; m.Piece(low + lift, DOT, Spot(.5, e - h, 1), Spot(.32, e, 1), Spot(.5, e + h, 1), Spot(.68, e, 1)); }
                }
            }
        }

        // one wing of a dragonfly: from its root out to the round end, drawn a little forward or back
        static void Long(Sheet m, int s, double from, double to, double z, double half, double slant)
        {
            const int N = 7; var v = new double[N * 2][]; double[] white = { 1, 1, 1 };
            for (int k = 0; k < N; k++) { double t = k / (N - 1.0), at = 1 - (1 - t) * (1 - t) * .35 - .65 * (1 - t), w = half * (k == N - 1 ? .35 : .34 + .66 * Math.Sin(Math.Min(1, t * 1.25) * Math.PI / 2)), x = from + (to - from) * at, mid = z + (x - from) * slant; v[k] = new[] { s * x, mid + w * .8 }; v[N * 2 - 1 - k] = new[] { s * x, mid - w * 1.2 }; }
            m.Piece(0, white, v);
        }
    }
}
