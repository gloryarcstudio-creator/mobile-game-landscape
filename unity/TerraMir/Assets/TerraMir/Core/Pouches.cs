// Step U997: the frigatebirds of the Bird Island (Core/Frigatebirds) at their display. On the page the red pouch is a ball before a bird whose head does not move, and the wings lie flat on the air,
// so that from in front one sees a red ball with two strings. Here the male throws back its head, its bill points to the sky, the pouch is a heart with a fold down its middle, and the wings stand
// open with their pale side to whoever looks. At rest its wings are folded on its sides and the pouch is small; a female in the air draws up her feet. Turning about the page's points.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Frigatebirds
    {
        public static readonly string[] MADE = { "own_frg_he", "own_frg_show", "own_frg_head", "own_frg_pouch", "own_frg_right", "own_frg_left", "own_frg_she", "own_frg_fly" };
        // where the head and the pouch sit on the male, and its wings (x to its right): of its own model, before it is turned
        public static readonly double[] NECK = { 0, .176, .112 }, THROAT = { 0, .172, .126 }, SHOULDER = { .050, .192, .036 };
        public const double AIRBORNE = .45, APART = .82;           // so high over the ground a female has drawn up her feet; so far apart the males stand, or one opens its wings into another

        // none stands on the slope of a terrace or among others: how much a cell has against it (cells about it that lie higher or lower, whoever is there already), and whether the ground under a bird is level
        // and free (on Glory's island; on the page they stand where it falls)
        double Uneven(int i, int j)
        {
            if (land.ArtRevision < 455) return 0; int n = 0, h = land.Heights[land.Idx(i, j)]; for (int b = j - 1; b <= j + 1; b++) for (int a = i - 1; a <= i + 1; a++) if (land.Heights[land.Idx(a, b)] != h) n++;
            int near = 0; for (int k = 0; k < land.Around.Count; k++) { ref readonly var o = ref land.Around[k]; if (Math.Abs(o.X - i - .5) < 1.3 && Math.Abs(o.Z - j - .5) < 1.3) near++; } return n + 1.5 * Math.Min(4, near);
        }
        bool Level(double x, double z, double room)
        {
            if (land.ArtRevision < 455) return true; double y = land.StandY(x, z); for (int k = 0; k < 8; k++) if (Math.Abs(land.StandY(x + .24 * Math.Cos(k * Math.PI / 4), z + .24 * Math.Sin(k * Math.PI / 4)) - y) > .07) return false;
            return land.Around.Free(x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), room);
        }

        // how a male holds itself (e: how far into its display, 0…1): its head up or down and to the side, how far its wings are open, how they tremble, how large its pouch is
        public static void Hold(double e, double inflated, double t, double ph, double[] o)
        {
            o[0] = .22 * (1 - e) - .88 * e + .05 * Math.Sin(t * 13 + ph) * e; o[1] = .34 * Math.Sin(t * .55 + ph) * (1 - e) + .10 * Math.Sin(t * 2.1 + ph) * e; o[2] = e; o[3] = (.10 + .05 * Math.Sin(t * 14 + ph)) * e; o[4] = .92 * Math.Pow(Math.Max(0, inflated), 1.6);
        }
    }

    public static partial class Herds
    {
        static readonly double[] FRGINK = { .013, .012, .015 }, FRGSHEEN = { .030, .070, .055 }, FRGVIOLET = { .060, .035, .095 }, FRGWHITE = { .87, .86, .81 };

        // how: 0 it stands with folded wings, 1 it stands and its wings are models of their own, 2 it flies, its feet drawn up
        static void FrigateBody(Sculpt m, bool he, int how)
        {
            double[] ink = FRGINK, wing = he ? C(.018, .018, .022) : C(.030, .024, .022), edge = he ? C(.040, .050, .055) : C(.105, .080, .062), horn = C(.40, .40, .42); bool air = how == 2; double y = air ? .172 : .148, hy = air ? .186 : .2200, hz = air ? .176 : .140;
            Songbird(m, new Bird
            {
                Folded = how == 0, Wing = wing, Edge = edge, Reach = 1.22, Y = y, W = .0590, H = air ? .0450 : .0500, Back = -.172, Front = .166, Rise = air ? .010 : .030, HeadY = hy, HeadZ = hz, HeadR = .0390, Headless = he, Neck = he ? 0 : .0280, Top = ink, Under = he ? ink : C(.030, .026, .027), Breast = he ? ink : FRGWHITE, Crown = ink, Cheek = ink, Throat = he ? ink : C(.52, .50, .48),
                Tail = ink, TailEnd = C(.040, .042, .055), Bill = horn, BillLong = .108, BillThick = .0092, BillDrop = .002, Ring = C(.62, .14, .24), TailLong = .200, TailWide = .0190, Fork = .50, TailSpread = .12, Mark = (u, w, c) => !he && u > 2.3 && Math.Sin(w) < .10 ? FRGWHITE : c
            });
            if (!he) m.Stick(new[] { C(0, hy - .005, hz + .136), C(0, hy - .008, hz + .148), C(0, hy - .024, hz + .149) }, new[] { .0044, .0052, .0010 }, Lit(horn, .7), t => 1, 7);
            Plumes(m, C(0, y + .048, .070), C(0, y + .042, -.070), .046, he ? 46 : 26, C(0, .02, -1), .070, .0062, FRGSHEEN, FRGVIOLET, 1381); double[] leg = he ? C(.050, .045, .045) : C(.52, .19, .22);
            if (!air) { Shank(m, .030, .018, .098, .0070, .040, leg, ink); return; }
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.018 * s, y - .036, -.040), C(.017 * s, y - .038, -.085), C(.016 * s, y - .032, -.112) }, new[] { .0130, .0100, .0050 }, ink, t => 1, 7); for (int k = -1; k <= 1; k++) m.Stick(new[] { C(.016 * s, y - .032, -.108), C((.016 + .007 * k) * s, y - .029, -.140) }, new[] { .0052, .0018 }, leg, t => 1, 4); }
        }

        // the male's head on its neck, looking ahead; it turns where the neck leaves the breast
        static void FrigateHead(Sculpt m)
        {
            double[] ink = FRGINK, horn = C(.24, .26, .29); var h = new Hide(new[,] { { -.034, -.030, .0400, .0360, .0400 }, { -.014, -.004, .0350, .0320, .0330 }, { .006, .022, .0290, .0270, .0270 }, { .022, .042, .0270, .0250, .0250 } }); h.Draw(m, 12, 3, (u, w) => ink); Tiles(m, h, .5, 2.9, 0, 2 * Math.PI, 5, 8, (u, w) => ink, (u, w) => FRGSHEEN, 1.8, .06, 1383);
            var b = new Bird { Bill = horn, BillEnd = Lit(horn, .8), BillLong = .108, BillThick = .0098, BillDrop = .002, Ring = C(.16, .075, .050) }; HeadOf(m, .0460, .0300, .0385, (u, w) => u > 3.4 && Math.Sin(w) < .3 ? C(.085, .030, .028) : ink, b);
            m.Stick(new[] { C(0, .0410, .1640), C(0, .0380, .1765), C(0, .0215, .1775) }, new[] { .0046, .0054, .0010 }, Lit(horn, .75), t => 1, 7); for (int k = 0; k < 9; k++) { double x = (k - 4) * .0062; Lock(m, C(x, .076 - .10 * Math.Abs(x), .012 - .004 * (k % 2)), Sculpt.Unit(C(x * 6, .42, -1)), C(x * 4, 1, .3), .030, .0052, k % 2 == 0 ? FRGSHEEN : FRGVIOLET, 1.1, .12, true); }
        }

        // its pouch full of air: two halves side by side with a fold between them, wide above and narrow below, the skin thin and bright where it is stretched. It hangs from the throat, its own middle of turning
        static void FrigatePouch(Sculpt m)
        {
            const int AROUND = 32, ROWS = 20; const double X = .070, Z = .064, HIGH = .140; double[] red = C(.78, .016, .011), bright = C(.95, .075, .035), deep = C(.36, .006, .010), vein = C(.56, .008, .012);
            double Fold(double x) => Math.Exp(-Math.Pow(x / (.20 * X), 2)); double Wide(double v) => Math.Pow(Math.Sin(Math.PI * Math.Pow(v, .74)), .62) * (1 - .30 * v * v);
            double[] At(double v, double a) { double p = Wide(v), x = X * p * Math.Sin(a), c = Math.Cos(a), f = Fold(x); double z = .040 + Z * p * (c > 0 ? c : .62 * c) * (c > 0 ? 1 - .20 * f : 1) - .020 * v * v; return C(x, .036 - HIGH * v + (.020 * Math.Pow(Math.Abs(x) / X, .8) - .012 * f) * (1 - v) * (1 - v), z); }
            int from = m.Count, first = m.Tri.Count; for (int r = 0; r <= ROWS; r++) for (int k = 0; k < AROUND; k++)
            {
                double v = .012 + .976 * r / ROWS, a = 2 * Math.PI * k / AROUND; double[] p = At(v, a), g = C(p[0], p[1] - .036 + HIGH * .45, p[2] - .040);
                double front = Math.Max(0, Math.Cos(a)), f = Fold(p[0]) * front; var c = Mix(red, bright, front * Math.Sin(Math.PI * Math.Min(1, v * 1.25)) * .75); if (Math.Sin(a * 8 + 2.4 * Math.Sin(v * 9 + a)) > .72) c = Mix(c, vein, .55); c = Mix(Mix(c, deep, .60 * f), deep, Math.Max(0, 1 - v / .16) * .8); m.Corner(p, g, c, .84 + .22 * (1 - v));
            }
            for (int r = 0; r < ROWS; r++) for (int k = 0; k < AROUND; k++) { int a = from + r * AROUND + k, b = from + r * AROUND + (k + 1) % AROUND; m.Face(a, b, a + AROUND); m.Face(b, b + AROUND, a + AROUND); }
            int top = m.Corner(At(.001, 0), C(0, 1, 0), deep), foot = m.Corner(At(.999, 0), C(0, -1, 0), vein); for (int k = 0; k < AROUND; k++) { m.Face(top, from + k, from + (k + 1) % AROUND); m.Face(foot, from + ROWS * AROUND + k, from + ROWS * AROUND + (k + 1) % AROUND); } m.Light(from, first);
        }

        // a wing of the male at its display, from the shoulder: held open and upright, its pale lower side to the front
        static void FrigateCape(Sculpt m, int s)
        {
            double[] ink = C(.020, .020, .025), under = C(.052, .050, .055), silver = C(.150, .145, .140), wrist = C(.200, .072, -.016); double[] Arm(double t) => C(.200 * t, .072 * Math.Sin(t * 1.75) / Math.Sin(1.75), -.016 * t);
            var arm = new List<double[]>(); for (int k = 0; k <= 5; k++) { var p = Arm(k / 5.0); arm.Add(C(p[0] * s, p[1], p[2])); } m.Stick(arm, new[] { .0190, .0170, .0150, .0130, .0115, .0095 }, ink, t => 1, 8);
            void Feather(double[] p, double a, double l, double wide, double bend, int k) { double c = Math.Cos(a), n = Math.Sin(a); var at = new List<double[]>(); for (int q = 0; q <= 4; q++) { double v = q / 4.0; at.Add(C(s * (p[0] + c * l * v), p[1] + n * l * v - .10 * l * v * v * Math.Max(0, c), p[2] - .0016 * (k % 2) - bend * v * v)); } Quill(m, at, C(-n * s, c, 0), wide, u => Lit(Mix(under, ink, Ease(.45, .95, u)), k % 2 == 0 ? 1 : .86), .65, 1.35); }
            for (int k = 0; k < 9; k++) { double t = k / 8.0; Feather(Plus(wrist, C(-.030, -.004, 0), t), .34 - 1.62 * Math.Pow(t, .85), .335 - .150 * t, .0155 + .0030 * t, .050 - .030 * t, k); }       // the long ones, fanned out from the wrist
            for (int k = 0; k < 9; k++) { double t = (k + .3) / 9; Feather(Arm(1 - .95 * t), -1.32 - .34 * t, .180 - .022 * t, .0165, .018, k); }                                                             // those along the arm hang down
            for (int side = 1; side >= -1; side -= 2) for (int row = 1; row >= 0; row--) for (int k = 0; k < 10; k++)
            {
                double t = (k + .5 * (row % 2) + .2) / 10; var p = t < .72 ? Arm(t / .72) : wrist; double a = t < .72 ? -1.55 + .20 * t : -1.40 + 1.65 * (t - .72) / .28; var d = C(s * Math.Cos(a), Math.Sin(a), -.05); double[] c = side > 0 ? Mix(silver, under, row * .6) : Mix(ink, FRGSHEEN, .5 * (1 - row));
                Tile(m, C(s * (p[0] + Math.Cos(a) * .040 * row), p[1] + .006 + Math.Sin(a) * .040 * row, p[2] + side * (.0125 - .003 * row)), Sculpt.Unit(d), C(0, 0, side), .072, .0150, c, Lit(c, 1.35), .04);
            }
        }
    }
}
