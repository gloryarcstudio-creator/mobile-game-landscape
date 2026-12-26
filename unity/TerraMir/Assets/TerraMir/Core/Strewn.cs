// Step U783: what lies about where no meadow grows. The sands, the bare hills and the snow of the islands were smooth and empty from shore to shore; now marram grass stands in clumps on the sand,
// pebbles lie in small heaps, shells and driftwood along the water, and through the snow come dry stalks and stones that wear a cap of it. Core/Lawn asks here for the cells that are not green
// (Bare), Runtime/LawnView draws both in one mesh. As with the grass everything follows from the cell alone. A model is in the island's own units, stands at 0, 0, 0, y is up.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Strewn
    {
        public const int MARRAM = 5, PEBBLES = 6, SHELL = 7, WHELK = 8, DRIFT = 9, STALKS = 10, CAPPED = 11;      // go on from the kinds of Lawn
        public const int MODELS = 3;                   // of every kind
        const double LEVEL = .11, REACH = .14, DRY = LandShape.WATER + .17, SEA = 1.6, LOW = 1.5;       // as in Lawn; above the wash of the waves; so far from the water and so low lie its gifts

        readonly LandShape land; readonly Func<int, bool> green, hidden; readonly double[] weights = new double[4];
        public Strewn(LandShape land, Func<int, bool> green, Func<int, bool> hidden) { this.land = land; this.green = green; this.hidden = hidden; }

        static double Own(int c, int q) => Sculpt.Dice(c * .37 + 3.1, q * 1.7 + 9.3);

        public bool Lies(int c) => c >= 0 && c < land.N && !green(c) && LandShape.LevelY(land.Heights[c]) > LandShape.WATER && land.Bld[c] == 0 && land.Path[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Obj[c] != Flora.T_BOULDER && land.Obj[c] != Flora.T_ARCH && !hidden(c);

        // whether there is water within so many cells of the place
        bool Near(double x, double z, double far)
        {
            for (int k = 0; k < 8; k++) { double w = Math.PI * k / 4; if (land.SampleY(x + Math.Cos(w) * far, z + Math.Sin(w) * far) < LandShape.WATER) return true; } return false;
        }

        // what lies in this cell, added to the list
        public void Fill(int c, int inPatch, List<Lawn.Sprig> into)
        {
            if (!Lies(c)) return; int i = c % land.W, j = c / land.W; LandSurface.BayWeights(i + .5, j + .5, weights, land.ArtRevision); bool snow = weights[3] > .5, hill = !snow && weights[2] > .5;
            double clump = Lawn.Noise(i * .31 + 17, j * .31 + 41), heap = Lawn.Noise(i * .43 + 71, j * .43 + 9); bool shore = !snow && land.SampleY(i + .5, j + .5) < LOW && Near(i + .5, j + .5, SEA);
            if (clump > (snow ? .62 : hill ? .60 : .52) && !shore) Some(snow ? STALKS : MARRAM, 1 + (int)(Own(c, 1) * 2.8), 20); else if (Own(c, 2) < .06) Some(snow ? STALKS : MARRAM, 1, 20);
            if (snow) { if (heap > .62 || Own(c, 3) < .07) Some(CAPPED, 1, 60); }
            else if (heap > (hill ? .54 : .66) || Own(c, 3) < .05) Some(PEBBLES, 1 + (int)(Own(c, 4) * 1.5), 60);
            if (shore) { if (Own(c, 5) < .42) Some(Own(c, 6) < .62 ? SHELL : WHELK, 1 + (int)(Own(c, 7) * 1.6), 100); if (Own(c, 8) < .10) Some(DRIFT, 1, 140); }
            void Some(int kind, int n, int seed)
            {
                for (int q = 0; q < n; q++)
                {
                    int s = seed + q * 5; double x = i + .08 + .84 * Own(c, s), z = j + .08 + .84 * Own(c, s + 1); if (land.Obj[c] != 0 && Math.Abs(x - i - .5) + Math.Abs(z - j - .5) < .5) continue; if (land.Stream != null && land.Stream.Wet(x, z)) continue; double y = land.SampleY(x, z); if (y < DRY || y < DRY + .06 && kind == MARRAM) continue;
                    if (Math.Abs(land.SampleY(x + REACH, z) - y) > LEVEL || Math.Abs(land.SampleY(x - REACH, z) - y) > LEVEL || Math.Abs(land.SampleY(x, z + REACH) - y) > LEVEL || Math.Abs(land.SampleY(x, z - REACH) - y) > LEVEL) continue;
                    into.Add(new Lawn.Sprig { X = x + TerraMath.Wdx(x, z), Y = y, Z = z + TerraMath.Wdz(x, z), Size = .75 + .5 * Own(c, s + 2), Turn = Math.PI * 2 * Own(c, s + 3), Wood = 0, Kind = kind, Cell = inPatch });
                }
            }
        }

        static readonly Sculpt[] models = new Sculpt[(CAPPED - MARRAM + 1) * MODELS];
        // one of the models of a kind (null for what grows on the lawn), made once
        public static Sculpt Model(int kind, int which)
        {
            if (kind < MARRAM || kind > CAPPED) return null; which = ((which % MODELS) + MODELS) % MODELS; int at = (kind - MARRAM) * MODELS + which; if (models[at] != null) return models[at]; var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());
            switch (kind)
            {
                case MARRAM: Clump(m, which, 15, .30, .020, C(.19, .27, .08), C(.56, .58, .20), 2); break;
                case STALKS: Clump(m, which, 7, .21, .013, C(.30, .20, .09), C(.72, .50, .20), 3); break;
                case PEBBLES: for (int k = 0; k < 3 + which % 2; k++) { double w = 2.4 * k + which, r = k == 0 ? 0 : .085 + .03 * Sculpt.Dice(k, which); Stone(m, C(Math.Cos(w) * r, 0, Math.Sin(w) * r), (k == 0 ? .068 : .030 + .024 * Sculpt.Dice(which, k)), which * 7 + k, STONES[(which + k) % STONES.Length]); } break;
                case CAPPED: Capped(m, C(0, 0, 0), .16, which + 31, C(.33, .345, .37), 10, true); if (which != 1) Capped(m, C(.21, 0, .10 - .11 * which), .080, which + 47, C(.38, .39, .41), 7, false); else Stone(m, C(-.10, -.01, .20), .05, which + 59, C(.30, .32, .36)); break;
                case SHELL: Scallop(m, which); break;
                case WHELK: Whelk(m, which); break;
                default: Drift(m, which); break;
            }
            return models[at] = m;
        }
        // how far a corner of a model so high gives way to the wind: what lies does not
        public static double Sway(int kind, double y) => kind == MARRAM ? Math.Max(0, Math.Min(1, y / .32)) : kind == STALKS ? Math.Max(0, Math.Min(.6, y / .4)) : 0;

        static double[] C(params double[] c) => c;
        static readonly double[] SNOW = { .74, .82, .90 };
        static readonly double[][] STONES = { C(.42, .38, .34), C(.62, .55, .45), C(.30, .31, .34), C(.50, .33, .22), C(.72, .67, .58) };
        static double[] Mix(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);

        // blades that rise together and bend apart, the outer ones lower, with a few stalks that carry an ear
        static void Clump(Sculpt m, int which, int blades, double high, double wide, double[] foot, double[] tip, int ears)
        {
            for (int k = 0; k < blades; k++)
            {
                double w = 2.4 * k + which * 1.3, own = Sculpt.Dice(k, which + 5), outer = (double)k / blades, h = high * (1.08 - .45 * outer + .18 * (own - .5)), lean = high * (.10 + .62 * outer), r = .012 + .045 * outer, co = Math.Cos(w), si = Math.Sin(w), light = .86 + .28 * own;
                double[] at(double up, double t, double s) => C(co * (r + lean * t) - si * s, up, si * (r + lean * t) + co * s); double[] n(double t) => C(co * .5 * t, 1, si * .5 * t);
                int a = m.Corner(at(-.01, 0, -wide * .5), n(0), foot, light), b = m.Corner(at(-.01, 0, wide * .5), n(0), foot, light), p = m.Corner(at(h * .62, .34, -wide * .42), n(.5), Mix(foot, tip, .55), light), q = m.Corner(at(h * .62, .34, wide * .42), n(.5), Mix(foot, tip, .55), light * 1.05), e = m.Corner(at(h, 1, 0), n(1), tip, light * 1.08);
                m.Face(a, b, p); m.Face(b, q, p); m.Face(p, q, e);
            }
            for (int k = 0; k < ears; k++)
            {
                double w = 2.1 * k + which * 2.2, co = Math.Cos(w), si = Math.Sin(w), h = high * (1.05 + .16 * Sculpt.Dice(k, which)), lean = high * .22; var ear = Mix(tip, C(.62, .40, .15), .7); double[] top = C(co * lean, h, si * lean), mid = C(co * lean * .7, h * .72, si * lean * .7);
                int a = m.Corner(C(co * .01 - si * .004, 0, si * .01 + co * .004), C(0, 1, 0), foot), b = m.Corner(C(co * .01 + si * .004, 0, si * .01 - co * .004), C(0, 1, 0), foot), e = m.Corner(mid, C(0, 1, 0), tip); m.Face(a, b, e);
                m.Stick(new[] { mid, C((mid[0] + top[0]) / 2, (mid[1] + top[1]) / 2, (mid[2] + top[2]) / 2), top }, new[] { .004, .011, .003 }, ear, t => .85 + .3 * t, 4);
            }
        }

        // a stone worn round, lying a little in the ground
        static void Stone(Sculpt m, double[] at, double r, double seed, double[] col)
        {
            const int SIDES = 7; double turn = Sculpt.Dice(seed, 2) * 6.28, longer = 1.12 + .35 * Sculpt.Dice(seed, 3), h = r * (.72 + .25 * Sculpt.Dice(seed, 4)); int from = m.Count, first = m.Tri.Count;
            Ring(new[] { (1.0, -.25, .72), (.99, .32, .95), (.62, .84, 1.08) }, col); int top = m.Corner(At(0, 1.0, 0), C(0, 1, 0), col, 1.12); for (int s = 0; s < SIDES; s++) m.Face(from + 2 * SIDES + s, from + 2 * SIDES + (s + 1) % SIDES, top); m.Light(from, first);
            double[] At(double w, double y, double far) { double own = .88 + .24 * Sculpt.Dice(seed + Math.Round(w * 10), 7), x = Math.Cos(w) * far * r * own * longer, z = Math.Sin(w) * far * r * own; return C(at[0] + x * Math.Cos(turn) - z * Math.Sin(turn), at[1] + y * h, at[2] + x * Math.Sin(turn) + z * Math.Cos(turn)); }
            void Ring((double far, double y, double light)[] rows, double[] c)
            {
                int b0 = m.Count; for (int k = 0; k < rows.Length; k++) for (int s = 0; s < SIDES; s++) { double w = 2 * Math.PI * s / SIDES; m.Corner(At(w, rows[k].y, rows[k].far), C(Math.Cos(w + turn), k * .5, Math.Sin(w + turn)), c, rows[k].light); }
                for (int k = 1; k < rows.Length; k++) for (int s = 0; s < SIDES; s++) { int a = b0 + (k - 1) * SIDES + s, b = b0 + (k - 1) * SIDES + (s + 1) % SIDES; m.Face(a, b, a + SIDES); m.Face(b, b + SIDES, a + SIDES); }
            }
        }

        // steps U791 and U882: a boulder worn round, low and leaning to one side, half sunk in the snow: a pillow of it hangs a little over the brow, and in the lee the wind has left a drift. sides: how many
        static void Capped(Sculpt m, double[] at, double r, double seed, double[] col, int sides, bool drift)
        {
            double turn = Sculpt.Dice(seed, 2) * 6.28, longer = 1.18 + .34 * Sculpt.Dice(seed, 3), h = r * (.80 + .24 * Sculpt.Dice(seed, 4)), p = Sculpt.Dice(seed, 5) * 6.28, q = Sculpt.Dice(seed, 6) * 6.28, lean = .10 + .12 * Sculpt.Dice(seed, 7);
            Rows(new[] { (1.12, -.34, .52), (1.10, .24, .84), (.80, .78, 1.10) }, col, 0); Rows(new[] { (.80, .68, .80), (.70, .90, .95), (.36, 1.03, 1.0) }, SNOW, 1);
            if (drift) Rows(new[] { (1.80, -.16, .97), (1.02, .34, .95) }, SNOW, 2);
            // of: 0 the stone, 1 its cap, 2 the drift, which lies on one side only
            double[] At(double w, double y, double far, int of)
            {
                double own = 1 + .085 * Math.Sin(2 * w + p) + .055 * Math.Sin(3 * w + q), up = y + (of == 1 && y < .8 ? .13 * Math.Sin(2 * w + q) + .07 * Math.Sin(3 * w + p) : of == 0 && y > 0 ? .07 * (Sculpt.Dice(Math.Round(w * 10) + y * 7, seed) - .5) : 0);
                if (of == 2) { double lee = Math.Max(0, .5 + .5 * Math.Cos(w - q)); far = .86 + (far - .86) * lee; up = -.34 + (y + .34) * Math.Sqrt(lee); }
                double x = (Math.Cos(w) * far * own + lean * Math.Max(0, up)) * r * longer, z = Math.Sin(w) * far * r * own; return C(at[0] + x * Math.Cos(turn) - z * Math.Sin(turn), at[1] + up * h, at[2] + x * Math.Sin(turn) + z * Math.Cos(turn));
            }
            void Rows((double far, double y, double light)[] rows, double[] c, int of)
            {
                int from = m.Count, first = m.Tri.Count, last = from + (rows.Length - 1) * sides; foreach (var row in rows) for (int s = 0; s < sides; s++) { double w = 2 * Math.PI * s / sides; m.Corner(At(w, row.y, row.far, of), C(Math.Cos(w + turn), of == 0 ? .1 : .5, Math.Sin(w + turn)), c, row.light); }
                for (int k = 1; k < rows.Length; k++) for (int s = 0; s < sides; s++) { int a = from + (k - 1) * sides + s, b = from + (k - 1) * sides + (s + 1) % sides; m.Face(a, b, a + sides); m.Face(b, b + sides, a + sides); }
                if (of == 1) { int top = m.Corner(At(0, 1.07, 0, 1), C(0, 1, 0), c); for (int s = 0; s < sides; s++) m.Face(last + s, last + (s + 1) % sides, top); } m.Light(from, first);
            }
        }

        // a fan of ribs, light and dark by turns, that bulges from its hinge
        static void Scallop(Sculpt m, int which)
        {
            double[] pale = which == 0 ? C(.95, .80, .68) : which == 1 ? C(.96, .90, .80) : C(.90, .74, .74), deep = which == 0 ? C(.80, .36, .24) : which == 1 ? C(.78, .56, .34) : C(.62, .30, .38); const int RIBS = 10; const double R = .085; int from = m.Count, first = m.Tri.Count;
            int hinge = m.Corner(C(-R * .72, .012, 0), C(0, 1, 0), deep); for (int row = 0; row < 2; row++) for (int k = 0; k <= RIBS; k++) { double w = (k / (double)RIBS - .5) * 2.5, far = row == 0 ? R * .95 : R * 1.62 * (.90 + .10 * Math.Cos(w * 1.3)), up = k % 2 == 0 ? 0 : .006; m.Corner(C(-R * .72 + Math.Cos(w) * far, (row == 0 ? .040 * Math.Cos(w * .9) : .004) + up, Math.Sin(w) * far), C(0, 1, 0), k % 2 == 0 ? deep : pale, row == 0 ? .98 : 1.05); }
            for (int k = 0; k < RIBS; k++) { int a = from + 1 + k, b = a + RIBS + 1; m.Face(hinge, a, a + 1); m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); } m.Light(from, first);
            foreach (int s in new[] { -1, 1 }) { int f = m.Count, t = m.Tri.Count, a = m.Corner(C(-R * .78, .014, 0), C(0, 1, 0), pale), b = m.Corner(C(-R * .66, .004, s * R * .40), C(0, 1, 0), pale), e = m.Corner(C(-R * .34, .020, s * R * .20), C(0, 1, 0), pale); m.Face(a, b, e); m.Light(f, t); }
        }

        // a whelk on its side: whorls that get smaller toward the point, dark in their seams
        static void Whelk(Sculpt m, int which)
        {
            double[] col = which == 0 ? C(.90, .72, .52) : which == 1 ? C(.80, .56, .40) : C(.92, .84, .72), seam = Mix(col, C(.34, .18, .12), .6); const int SIDES = 8; int from = m.Count, first = m.Tri.Count; var rows = new List<(double x, double r, bool dark)>(); double x0 = -.075, r0 = .046;
            rows.Add((x0 - .030, .016, false)); for (int k = 0; k < 4; k++) { rows.Add((x0, r0, false)); x0 += r0 * .72; r0 *= .68; rows.Add((x0, r0 * 1.04, true)); }
            foreach (var (x, r, dark) in rows) for (int s = 0; s < SIDES; s++) { double w = 2 * Math.PI * s / SIDES; m.Corner(C(x + .010 * Math.Sin(w), .040 + Math.Sin(w) * r, Math.Cos(w) * r), C(0, Math.Sin(w), Math.Cos(w)), dark ? seam : col); }
            for (int k = 1; k < rows.Count; k++) for (int s = 0; s < SIDES; s++) { int a = from + (k - 1) * SIDES + s, b = from + (k - 1) * SIDES + (s + 1) % SIDES; m.Face(a, b, a + SIDES); m.Face(b, b + SIDES, a + SIDES); }
            int tip = m.Corner(C(x0 + r0 * .9, .040, 0), C(1, 0, 0), seam); for (int s = 0; s < SIDES; s++) m.Face(from + (rows.Count - 1) * SIDES + s, from + (rows.Count - 1) * SIDES + (s + 1) % SIDES, tip); m.Light(from, first);
        }

        // a branch that the sea has worn smooth and bleached
        static void Drift(Sculpt m, int which)
        {
            var wood = Mix(C(.46, .36, .26), C(.60, .52, .42), which * .4); double l = .30 + .05 * which, bow = .05 * (which - 1); m.Stick(new[] { C(-l, .020, bow), C(-l * .4, .034, -bow * .4), C(l * .3, .036, .02), C(l * .8, .050, bow + .03), C(l * 1.05, .075, bow + .07) }, new[] { .034, .038, .031, .020, .009 }, wood, t => .92 + .16 * Math.Sin(t * 9 + which), 7);
            m.Stick(new[] { C(l * .05, .040, .01), C(l * .30, .085, -.075), C(l * .48, .15, -.115) }, new[] { .019, .014, .006 }, wood, t => .95 + .15 * t, 6); if (which == 2) m.Stick(new[] { C(-l * .45, .030, .01), C(-l * .52, .05, .09), C(-l * .42, .055, .15) }, new[] { .016, .012, .005 }, wood, t => .95 + .1 * t, 6);
        }
    }
}
