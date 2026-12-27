// Step U780: the heads of the meadow's flowers (Core/Lawn says where they stand, Runtime/LawnView draws them). They were flat stars and six-sided discs; now a daisy has nine petals round a yellow heart,
// a buttercup is a cup of five, clover a ball of small florets over its three leaves, and a bellflower bends under three bells. A head is about one unit wide to each side, its stalk ends at 0, 0, 0; y is up.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Wildflowers
    {
        static double[] C(params double[] c) => c;
        static readonly double[] GREEN = { .10, .34, .06 };
        static readonly Sculpt[] heads = new Sculpt[Lawn.CORNFLOWER + 1]; static Sculpt trefoil;

        // the head of a kind of flower (null for grass), made once
        public static Sculpt Head(int kind)
        {
            if (kind <= Lawn.GRASS || kind > Lawn.CORNFLOWER) return null; if (heads[kind] != null) return heads[kind]; var m = New();
            switch (kind) { case Lawn.DAISY: Daisy(m); break; case Lawn.BUTTERCUP: Buttercup(m); break; case Lawn.CLOVER: Clover(m); break; case Lawn.POPPY: Poppy(m); break; case Lawn.CORNFLOWER: Cornflower(m); break; default: Bells(m); break; }
            return heads[kind] = m;
        }
        // three round leaves that lie round the foot of the clover, one unit wide
        public static Sculpt Trefoil
        {
            get
            {
                if (trefoil != null) return trefoil; var m = New();
                for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3; Petal(m, w, new[] { (.06, 0.0, .0), (.62, .40, .10), (.98, .26, .06) }, GREEN, C(.17, .44, .09), .9); }
                return trefoil = m;
            }
        }
        static Sculpt New() => new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());

        // a petal along the way w: its root, then pairs of corners so far out, so wide to each side, so high
        static void Petal(Sculpt m, double w, (double r, double wide, double y)[] at, double[] low, double[] high, double tip = 0)
        {
            double co = Math.Cos(w), si = Math.Sin(w); int from = m.Count, first = m.Tri.Count, n = at.Length; for (int k = 0; k < n; k++)
            {
                double t = k / (n - 1.0); var c = C(low[0] + (high[0] - low[0]) * t, low[1] + (high[1] - low[1]) * t, low[2] + (high[2] - low[2]) * t); var (r, wide, y) = at[k];
                if (k == 0) m.Corner(C(co * r, y, si * r), C(0, 1, 0), c); else foreach (int s in new[] { -1, 1 }) m.Corner(C(co * r - si * s * wide, y, si * r + co * s * wide), C(0, 1, 0), c, s < 0 ? .95 : 1.03);
            }
            for (int k = 1; k < n; k++) { int b = from + k * 2 - 1; if (k == 1) m.Face(from, b, b + 1); else { m.Face(b - 2, b - 1, b); m.Face(b - 1, b + 1, b); } }
            if (tip > 0) { var e = at[n - 1]; int b = from + n * 2 - 3, q = m.Corner(C(co * (e.r + (1 - tip)), e.y, si * (e.r + (1 - tip))), C(0, 1, 0), high); m.Face(b, b + 1, q); }
            Up(m, from, first);
        }
        // the light of what lies between: half from its own faces, half from above, so that a flower is never dark on one side
        static void Up(Sculpt m, int from, int first) { m.Light(from, first); for (int k = from; k < m.Count; k++) { double x = m.Nor[k * 3], y = m.Nor[k * 3 + 1] + 1, z = m.Nor[k * 3 + 2], l = Math.Sqrt(x * x + y * y + z * z); if (l < 1e-6) { x = z = 0; y = l = 1; } m.Nor[k * 3] = x / l; m.Nor[k * 3 + 1] = y / l; m.Nor[k * 3 + 2] = z / l; } }

        static void Dome(Sculpt m, double r, double y, double high, double[] top, double[] rim, int sides = 6)
        {
            int from = m.Count, first = m.Tri.Count; m.Corner(C(0, y + high, 0), C(0, 1, 0), top); for (int k = 0; k < sides; k++) { double w = 2 * Math.PI * k / sides; m.Corner(C(Math.Cos(w) * r, y, Math.Sin(w) * r), C(0, 1, 0), rim); } for (int k = 0; k < sides; k++) m.Face(from, from + 1 + k, from + 1 + (k + 1) % sides); Up(m, from, first);
        }

        static void Daisy(Sculpt m)
        {
            for (int k = 0; k < 9; k++) { double w = 2 * Math.PI * (k + .25 * (Sculpt.Dice(k, 3) - .5)) / 9, far = .95 + .12 * Sculpt.Dice(k, 8); Petal(m, w, new[] { (.14, 0.0, .02), (.66 * far, .185, .10), (far, .095, .03) }, C(.86, .86, .74), C(1, .985, .95)); } Dome(m, .27, .07, .14, C(1, .72, .10), C(.90, .46, .03));
        }

        static void Buttercup(Sculpt m)
        {
            for (int k = 0; k < 5; k++) Petal(m, 2 * Math.PI * k / 5, new[] { (.05, 0.0, .0), (.50, .37, .20), (.86, .30, .40) }, C(.86, .46, .02), C(1, .70, .05), .84); Dome(m, .22, .10, .10, C(.80, .62, .05), C(.62, .40, .02), 5);
        }

        // step U983: four broad petals in two pairs round a dark heart
        static void Poppy(Sculpt m)
        {
            for (int k = 0; k < 4; k++) { double up = k % 2 * .07; Petal(m, Math.PI * k / 2 + .12 * (Sculpt.Dice(k, 5) - .5), new[] { (.04, 0.0, up), (.48, .50, .22 + up), (.92, .46, .40 + up) }, C(.16, .01, .02), C(.90, .075, .03), .90); }
            Dome(m, .20, .10, .16, C(.10, .13, .05), C(.03, .02, .04), 6);
        }

        // eight florets that widen into a fringe, violet in the middle
        static void Cornflower(Sculpt m)
        {
            for (int k = 0; k < 8; k++) Petal(m, 2 * Math.PI * (k + .3 * (Sculpt.Dice(k, 6) - .5)) / 8, new[] { (.10, 0.0, .04), (.48, .10, .24), (.86, .27, .30) }, C(.13, .06, .46), C(.13, .24, .86), .72); Dome(m, .24, .12, .20, C(.34, .07, .46), C(.15, .05, .36), 6);
        }

        static void Clover(Sculpt m)
        {
            // four rings of florets, each row set between those of the row below; darker pink toward the top
            const int S = 7; double[] r = { .44, .72, .62, .30 }, y = { .00, .28, .66, .94 }; double[][] tone = { C(.93, .80, .84), C(.90, .52, .68), C(.80, .28, .52), C(.70, .17, .42) }; int from = m.Count, first = m.Tri.Count;
            for (int u = 0; u < 4; u++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * (k + .5 * (u & 1)) / S, far = r[u] * (.86 + .28 * Sculpt.Dice(k, u + 2)); m.Corner(C(Math.Cos(w) * far, y[u], Math.Sin(w) * far), C(Math.Cos(w), .4, Math.Sin(w)), tone[u], .88 + .24 * Sculpt.Dice(k + 3, u)); }
            for (int u = 0; u < 3; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S, c = a + S, d = b + S; if ((u & 1) == 0) { m.Face(a, b, c); m.Face(b, d, c); } else { m.Face(a, b, d); m.Face(a, d, c); } }
            int top = m.Corner(C(0, 1.04, 0), C(0, 1, 0), tone[3]); for (int k = 0; k < S; k++) m.Face(top, from + 3 * S + k, from + 3 * S + (k + 1) % S); Up(m, from, first);
        }

        static void Bells(Sculpt m)
        {
            // the stalk goes on in a bow, the bells hang from it one after another
            double[] deep = { .19, .16, .62 }, pale = { .46, .44, .95 }; double[][] way = { C(0, 0, 0), C(.30, .52, .04), C(.86, .70, 0), C(1.36, .46, -.04) }; m.Stick(way, new[] { .055, .05, .04, .03 }, GREEN, t => 1.1, 3);
            void Bell(double[] at, double size, double lean)
            {
                const int S = 5; int from = m.Count, first = m.Tri.Count; double[] r = { .14, .34, .52 }, d = { .04, .42, .78 }; double tilt = Math.Sin(lean), down = Math.Cos(lean);
                for (int u = 0; u < 3; u++) for (int k = 0; k < S * (u == 2 ? 2 : 1); k++) { int n = u == 2 ? S * 2 : S; double w = 2 * Math.PI * k / n, q = u == 2 ? (k % 2 == 0 ? r[u] * 1.12 : r[u] * .82) : r[u], h = d[u] + (u == 2 && k % 2 == 0 ? .10 : 0); m.Corner(C(at[0] + (Math.Cos(w) * q + tilt * h) * size, at[1] - down * h * size, at[2] + Math.Sin(w) * q * size), C(Math.Cos(w), .5, Math.Sin(w)), u == 0 ? deep : u == 1 ? C(.32, .30, .82) : pale); }
                int cap = m.Corner(C(at[0], at[1], at[2]), C(0, 1, 0), GREEN); for (int k = 0; k < S; k++) m.Face(cap, from + k, from + (k + 1) % S); for (int k = 0; k < S; k++) { int a = from + k, b = from + (k + 1) % S, c = a + S, e = b + S, f = from + S * 2 + k * 2, g = f + 1, h = from + S * 2 + (k * 2 + 2) % (S * 2); m.Face(a, b, c); m.Face(b, e, c); m.Face(c, g, f); m.Face(c, e, g); m.Face(e, h, g); } Up(m, from, first);
            }
            Bell(C(.40, .56, .16), .78, -.15); Bell(C(.90, .68, -.14), .74, .10); Bell(C(1.38, .45, -.03), .62, .35);
        }
    }
}
