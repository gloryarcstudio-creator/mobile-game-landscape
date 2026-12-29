// Step U1016: the leaves of what grows low in the jungle (Core/Undergrowth). A fern was a comb with six teeth, a monstera a fan of boards. Now their leaves are cards with a picture on them, made by code: the frond of a
// fern with its many leaflets, the monstera's leaf with slits and holes, the caladium's heart, whose coloured middle runs out along the veins into a green rim, and the long leaf of the heliconia, torn here and there.
// Step U1120: and the bract of the torch ginger, waxy, with a pale hem. Red is how light a place is, green how much it is a pale rib (of a bract: its hem), blue how much the green rim, alpha what there is. The colour comes from the plant. Shaders/LawnLeaves reads it.
using System;

namespace TerraMir.Core
{
    public static class Fronds
    {
        public const int FERN = 0, MONSTERA = 1, HEART = 2, LONG = 3, BRACT = 4, KINDS = 5, WIDE = 128, HIGH = 256; public const float CARD = 1;      // five pictures side by side; the third number beside the place in the picture
        const double INSET = .016;      // so far from its edge a card ends
        // where a place of a leaf lies in the picture: across from -1 to 1, along from its foot 0 to its tip 1
        public static void At(int kind, double s, double t, out double u, out double v) { u = (kind + .5 + s * (.5 - INSET)) / KINDS; v = INSET / 2 + t * (1 - INSET); }
        public const double STALK = .30;       // of a heart: so far along it the stalk holds it
        public const double LOBES = .13;       // of a monstera: so long are the two lobes behind the stalk

        static double Soft(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        static double Dice(double a, double b) => Sculpt.Dice(a, b);

        // rows from below, 4 bytes a point
        public static byte[] Picture()
        {
            var px = new byte[WIDE * KINDS * HIGH * 4]; const int FINE = 2;
            for (int j = 0; j < HIGH; j++) for (int i = 0; i < WIDE * KINDS; i++)
            {
                int kind = i / WIDE; double light = 0, rib = 0, rim = 0, there = 0; for (int q = 0; q < FINE * FINE; q++)
                {
                    double s = ((i % WIDE + (q % FINE + .5) / FINE) / WIDE * 2 - 1) / (1 - 2 * INSET), t = ((j + (q / FINE + .5) / FINE) / HIGH - INSET / 2) / (1 - INSET), l = 0, r = 0, g = 0; if (t < 0 || t > 1 || Math.Abs(s) > 1) continue;
                    if (!(kind == FERN ? Fern(s, t, ref l, ref r) : kind == MONSTERA ? Slit(s, t, ref l, ref r) : kind == HEART ? Heart(s, t, ref l, ref r, ref g) : kind == BRACT ? Bract(s, t, ref l, ref r) : Long(s, t, ref l, ref r))) continue; there++; light += l; rib += r; rim += g;
                }
                int o = (j * WIDE * KINDS + i) * 4; if (there > 0) { light /= there; rib /= there; rim /= there; } else light = .5; px[o] = Byte(light); px[o + 1] = Byte(rib); px[o + 2] = Byte(rim); px[o + 3] = Byte(there / (FINE * FINE));
            }
            return px;
        }
        static byte Byte(double v) => (byte)Math.Round(Math.Max(0, Math.Min(1, v)) * 255);

        // a frond: leaflets on both sides, the longest near its foot, each with its own rib and small lobes
        static bool Fern(double s, double t, ref double light, ref double rib)
        {
            const int PAIRS = 15; double side = Math.Abs(s), stem = .034 * (1.15 - t); bool on = side < stem && t < .985; if (on) { light = .62; rib = .55; }
            for (int k = 0; k < PAIRS; k++)
            {
                double root = .035 + .945 * Math.Pow((k + (s > 0 ? .5 : .15)) / PAIRS, 1.06), l = Math.Min(1, .46 + root * 3.6) * Math.Pow(Math.Max(0, 1.03 - root), .80) * (.93 + .10 * Dice(k, s > 0 ? 3 : 7)), r = side / Math.Max(.02, l); if (r > 1) continue;
                double mid = root + .105 * r * l + .020 * r * r * l, half = (.0335 - .008 * root) * Math.Pow(1 - Math.Pow(r, 2.4), .75) * (.84 + .16 * Math.Cos(side * 62)), off = t - mid; if (Math.Abs(off) > half) continue;
                double shine = .50 + .16 * off / Math.Max(.001, half) + .16 * r + .10 * t + .07 * Math.Cos(side * 62); if (Math.Abs(off) < .0042) shine += .10; if (side < stem + .05) shine -= .12 * (1 - (side - stem) / .05); if (!on || shine > light && side > stem) { light = shine; rib = 0; } on = true;
            }
            return on;
        }

        // a large heart, cut between its veins from the rim towards the rib, with small holes beside it
        static bool Slit(double s, double t, ref double light, ref double rib)
        {
            double side = Math.Abs(s), wide = .97 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Abs(t * 1.36 - .42), 2.3) / Math.Pow(.94, 2.3))) * (.62 + .38 * Math.Sqrt(Math.Min(1, t / .11))); if (side > wide) return false; if (t < LOBES && side < (LOBES - t) * 2.6 - .02 && side > 0) return false;      // the notch behind the stalk
            const double VEINS = 6.4; double r = side / Math.Max(.05, wide), run = (t - LOBES - .30 * r * (1 - .45 * t)) * VEINS / (1 - LOBES) + .02, part = run - Math.Floor(run); int k = (int)Math.Floor(run);
            double open = Soft(.40, 1.0, r) * .40; if (k >= -1 && k < 5 && r > .40 && Math.Abs(part - .52) < open * .5 + .015) return false;
            double hx = (r - .27) / .060, hy = (part - .52) / .13; if (k >= 0 && k < 5 && hx * hx + hy * hy < 1) return false;
            double vein = Math.Min(part, 1 - part), main = Soft(.022 + .034 * (1 - t), .014, side); if (t < LOBES * .8) main = 0; light = .50 + .20 * (1 - part) - .10 * Soft(.10, 0, vein) + .10 * r + .04 * (s > 0 ? 1 : -1); rib = Math.Max(main * .9, .55 * Soft(.055, .015, vein) * Soft(1, .5, r)); return true;
        }

        // the outline of a heart round the place where its stalk holds it: the point before, the notch behind
        static double Edge(double a) { double back = Math.Abs(a) / Math.PI; return back < .2 ? 1.50 - 3.6 * back + 1.3 * back * back : back < .72 ? .832 - .34 * (back - .2) + .42 * Math.Max(0, back - .45) : .775 - 1.75 * (back - .72); }
        static readonly double[] VEIN = { 0, .52, 1.05, 1.62, 2.35 };
        static bool Heart(double s, double t, ref double light, ref double rib, ref double rim)
        {
            double u = (t - STALK) / (1 - STALK) * 1.50, v = s * .80, a = Math.Atan2(v, u), d = Math.Sqrt(u * u + v * v), r = d / (Edge(a) * (1 + .018 * Math.Sin(a * 17))); if (r > 1) return false;
            double near = 1; int q = 0; for (int k = 0; k < VEIN.Length; k++) { double bend = VEIN[k] * (1 - .16 * r), off = Math.Abs(Math.Abs(a) - bend) * Math.Max(.05, d); if (off < near) { near = off; q = k; } }
            double line = Soft(.050 * (1.25 - .8 * r), .012, near); double reach = r + .16 * Soft(0, .20, near) - .10 * line + .05 * (Dice(Math.Floor(s * 15), Math.Floor(t * 28)) - .5); rim = Soft(.62, .80, reach); rib = .5 * line * rim * (1 - .5 * r); light = .52 + .16 * line * (1 - rim) + .16 * Math.Min(1, near / .16) * (Math.Abs(a) > VEIN[q] ? 1 : -.4) + .08 * (s > 0 ? 1 : -1) + .06 * r; return true;
        }

        // a bract of the torch ginger: narrow at its foot, broad and round above, with a small point; fine lines run along it, and its hem is pale, broadest at the tip
        static bool Bract(double s, double t, ref double light, ref double rib)
        {
            double side = Math.Abs(s), wide = t < .58 ? .40 + .57 * Soft(-.05, .58, t) : .97 * Math.Pow(Math.Max(0, 1 - Math.Pow((t - .58) / .42, 2.3)), .60); if (t > .93) wide = Math.Max(wide, .16 * Math.Pow(Math.Max(0, (1 - t) / .07), .7)); if (side > wide) return false;
            double r = side / Math.Max(.05, wide), line = .5 + .5 * Math.Cos((s / (.45 + .55 * Soft(0, .6, t))) * 2 * Math.PI * 4.5); light = .40 + .22 * Soft(0, .5, t) + .05 * line * Soft(1, .7, r) + .13 * (1 - r) * Soft(1, .3, t) - .10 * Soft(.10, 0, side) * Soft(.95, .4, t) + .03 * (s > 0 ? 1 : -1);
            rib = Math.Max(Soft(.80 - .10 * t, .97, r) * Soft(.25, .6, t), Soft(.80, .99, t + .05 * line)); return true;
        }

        // the leaf of a banana's kin: a strong pale rib, many fine veins that leave it almost straight, the rim torn along some of them
        static bool Long(double s, double t, ref double light, ref double rib)
        {
            double side = Math.Abs(s), wide = .97 * Math.Pow(Math.Max(0, Math.Sin(Math.PI * Math.Min(1, .035 + .965 * Math.Pow(t, .92)))), .58) * (1 + .012 * Math.Sin(t * 60 + s)); if (side > Math.Max(wide, t < .06 ? .05 : 0)) return false; double r = side / Math.Max(.05, wide), run = t - .085 * r * (1 + .4 * r);
            for (int k = 0; k < 5; k++) { double at = .20 + .15 * k + .05 * Dice(k, s > 0 ? 11 : 17), deep = .30 + .45 * Dice(k, s > 0 ? 13 : 19); if (r > deep && Math.Abs(run - at) < .014 * (r - deep) / (1 - deep) + .001) return false; }
            double main = Soft(.030 + .050 * (1 - t), .020, side), fine = .5 + .5 * Math.Cos(run * 2 * Math.PI * 30), broad = .5 + .5 * Math.Cos(run * 2 * Math.PI * 7.5); light = .48 + .10 * fine * Soft(0, .15, r) + .09 * broad + .07 * (s > 0 ? 1 : -1) + .10 * r - .10 * Soft(.10, .0, side - .05); rib = main * .95; return true;
        }
    }
}
