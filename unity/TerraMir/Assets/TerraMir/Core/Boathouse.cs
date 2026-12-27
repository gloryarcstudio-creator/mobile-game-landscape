// Step U992: what lies about the boat station (Core/Fittings), of which the page has only hints: its deck of five very wide boards, a black hole for the door of the boathouse, two slats with a board
// on top for the oars, a faceted lump for the boat on the trestles, a drum for the paint pot, three slabs for the kiosk's awning, a flat ring for the rope on the jetty.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // the deck: from the paving to the beam at the water's edge; the height of the page's boards
        public const double DECK_FROM = .030, DECK_TO = .964, DECK_TOP = .080;
        static readonly double[] BOARD = { .470, .285, .130 }, BARN = { .400, .075, .042 }, SHED = { .87, .81, .69 };

        internal static bool Station(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double a, double b, double c, double e = .03) => Math.Abs(x - a) < e && Math.Abs(y - b) < e && Math.Abs(z - c) < e;
            if (q.Faces == 12 && q.Half(0) > 1.9 && q.Half(1) < .004) { if (z < .3) Deck(m); return true; }                       // the dark lines between its boards
            if (q.Faces == 12 && At(-1.05, .38, -.44)) { Doors(m, q); return false; }
            if (q.Faces == 12 && q.Half(0) < .05 && x > -.52 && x < -.34 && z > -.45 && z < -.33) { if (q.Half(1) > .4 && x < -.43) LeaningOars(m); return true; }
            if (q.Faces == 32 && At(.2, .395, -1.18)) { Posed(m, C(.200, .5020, -1.1800), C(0, -1, 0), C(0, 0, 1), Skiffs.Upturned); return true; }
            if (q.Faces == 32 && Math.Abs(x - .2) < .02 && Math.Abs(z + 1.18) < .02 || q.Faces == 12 && y > .28 && y < .298 && x > .04 && x < .36 && z < -.95 && z > -1.45) return true;      // its rail, its floor, its benches
            if (q.Faces == 32 && Math.Abs(x - .55) < .02 && Math.Abs(z + .62) < .02) { if (q.Half(1) > .02) PaintPot(m, C(x, .0700, z)); return true; }
            if (q.Faces == 36 && At(1.32, .66, -.82)) { Awning(m, q.Lo[0], q.Hi[0]); return true; }
            if (q.Faces == 64 && At(.6, .07, 1.7)) { Skiffs.Coil(m, C(.600, .0600, 1.7000), .0720, .0105, C(.72, .56, .32)); return true; }
            return false;
        }

        // step U993: the shipyard. The page's ship is a box with three hoops before it; in its place one that is being built, with an adze and shavings beside it; casks, a rope, a lantern in its frame
        internal static bool Slipway(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double a, double b, double c, double e = .03) => Math.Abs(x - a) < e && Math.Abs(y - b) < e && Math.Abs(z - c) < e;
            if (q.Faces == 80 && Math.Abs(x) < .01 && q.Half(2) < .05) { if (z < 1.2) { Skiffs.OnTheSlip(m); Shavings(m, C(.660, .0600, .900)); } return true; }
            if (q.Faces == 12 && (At(0, .44, .48) || At(0, .63, .48) || At(0, .47, -.12) || At(0, .60, .52) || At(0, .66, 1.3) || At(-.32, .20, .30))) return true;
            if (q.Faces == 32 && y < .2 && z > 1.6) { Garrison.Cask(m, x, .060, z, q.Half(0), q.Half(1) * 2 + .02, x * 7); return true; }
            // step U998: the three logs in their bark, none quite as long as the next, with the stubs of branches and two chocks that hold them
            if (q.Faces == 28 && x < -1.3 && q.Half(2) > .5)
            {
                int k = y > .25 ? 2 : x < -1.5 ? 0 : 1; y += .024; double r = q.Half(1), a = z - q.Half(2) - .020 * k, b = z + q.Half(2) - .035 * ((k + 1) % 3); Timber(m, C(x - .006, y, a), C(x + .006, y - .002, b), r, r * .90, 10341 + k, null, .05, 15); for (int i = 0; i < 2; i++) { double w = k == 2 ? .5 + 1.7 * i : k == 0 ? 2.4 + .5 * i : .3 + .4 * i, at = z - .28 + .47 * i + .06 * k; var o = C(x + Math.Cos(w) * r * .80, y + Math.Sin(w) * r * .80, at); var e = C(x + Math.Cos(w) * r * 1.32, y + Math.Sin(w) * r * 1.32, at + .020); m.Stick(new[] { o, e }, new[] { .0200, .0170 }, C(.150, .085, .042), t => 1, 7); m.Stick(new[] { Plus(o, Sculpt.Less(e, o), .96), Plus(o, Sculpt.Less(e, o), 1.03) }, new[] { .0140, .0140 }, C(.62, .43, .24), t => 1, 7); }
                if (k < 2) foreach (double at in new[] { z - .34, z + .36 }) Beam(m, C(x + (k == 0 ? -.115 : .115), .0720, at), C(.0230, .0220, .0400), WOODY, 10361 + k, 1); return true;
            }
            if (q.Faces == 100 && At(-1, .06, -.05)) { Skiffs.Coil(m, C(-1.000, .0600, -.0500), .1500, .0190, C(.72, .56, .32)); return true; }
            if (q.Faces == 12 && At(-1, .47, .42)) { foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Beam(m, C(x + a * .0700, y, z + b * .0700), C(.0090, .0760, .0090), WOODY, 10311, 1); Beam(m, C(x, y - .0760, z), C(.0860, .0090, .0860), WOODY, 10313, 1); Turn4(m, C(x, y + .0720, z)); return false; }
            return false;
        }
        // the lantern's little roof
        static void Turn4(Sculpt m, double[] o) => Posed(m, o, C(0, 1, 0), C(1, 0, 1), e => { Turn(e, new[,] { { .1250, 0 }, { .1250, 0 }, { .1250, .0120 }, { .1250, .0120 }, { .0240, .0700 }, { .0240, .0700 }, { .0160, .0860 }, { 0, .0880 } }, 4, (k, w) => Lit(C(.090, .100, .110), k < 4 ? .9 : 1.4)); });
        // curls of wood round a block, an adze struck into it
        static void Shavings(Sculpt m, double[] o)
        {
            Turn5(o); for (int k = 0; k < 16; k++) { double a = k * 2.4, r = .110 + .110 * Sculpt.Dice(k, 10321), turn = 6.283 * Sculpt.Dice(k, 10323), size = .010 + .007 * Sculpt.Dice(k, 10325); var curl = new List<double[]>(); for (int i = 0; i <= 8; i++) { double w = i * .95; curl.Add(C(o[0] + Math.Cos(a) * r + Math.Cos(turn) * Math.Cos(w) * size + Math.Sin(turn) * i * .0030, o[1] + size + .003 + Math.Sin(w) * size, o[2] + Math.Sin(a) * r + Math.Sin(turn) * Math.Cos(w) * size - Math.Cos(turn) * i * .0030)); } m.Stick(curl, Even(9, .0042), C(.86, .62, .33), t => .9 + .25 * t, 3); }
            void Turn5(double[] at) => Posed(m, at, C(0, 1, 0), C(0, 0, 1), e => { Turn(e, new[,] { { .0720, 0 }, { .0660, .0500 }, { .0660, .1050 }, { .0660, .1050 }, { .0600, .1090 }, { .0360, .1090 }, { 0, .1090 } }, 14, (k, w) => k < 3 ? Lit(C(.24, .125, .055), .85 + .3 * Sculpt.Dice((int)Math.Round(w * 2.2), 10327)) : k == 4 ? C(.70, .47, .22) : k == 5 ? C(.52, .32, .14) : C(.68, .45, .21)); e.Stick(new[] { C(-.0100, .1180, 0), C(-.0700, .1720, .0200), C(-.1350, .2050, .0420) }, new[] { .0075, .0065, .0080 }, C(.58, .36, .16), t => 1, 6); Beam(e, C(.0060, .1240, 0), C(.0200, .0260, .0190), C(.42, .45, .48), 10329, 1); });
        }

        // boards laid across, from the paving to the water, no two of one shade, a nail at both ends of each
        static void Deck(Sculpt m)
        {
            const int N = 33; double wide = 3.90 / N, mid = (DECK_FROM + DECK_TO) / 2, half = (DECK_TO - DECK_FROM) / 2; for (int k = 0; k < N; k++)
            {
                double x = -1.95 + wide * (k + .5), d = Sculpt.Dice(k, 10101), e = Sculpt.Dice(k, 10103); Beam(m, C(x, DECK_TOP - .0070 + .0020 * d, mid + .006 * (e - .5)), C(wide * .5 - .0035, .0070, half), Lit(Mix(BOARD, C(.54, .37, .20), e * .8), .86 + .24 * d), 10105 + k, 3, .35);
                foreach (double z in new[] { DECK_FROM + .040, DECK_TO - .040 }) foreach (int s in new[] { -1, 1 }) Orb(m, C(x + s * wide * .24, DECK_TOP + .0006 + .0020 * d, z), .0050, .0022, .0050, h => C(.050, .042, .040), 5, 3);
            }
        }

        // two leaves of upright planks, each with a pale frame and a brace, on strap hinges
        static void Doors(Sculpt m, Sculpt.Part q)
        {
            double y0 = q.Lo[1] + .006, y1 = q.Hi[1] - .006, face = q.Hi[2], mid = q.Mid(0); foreach (int s in new[] { -1, 1 })
            {
                double x0 = s < 0 ? q.Lo[0] + .004 : mid + .005, x1 = s < 0 ? mid - .005 : q.Hi[0] - .004, w = (x1 - x0) / 5, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2, high = y1 - y0; for (int k = 0; k < 5; k++) Beam(m, C(x0 + w * (k + .5), cy, face + .0050), C(w / 2 - .0022, high / 2, .0060), Lit(BARN, .86 + .28 * Sculpt.Dice(k, 10201 + s)), 10203 + k, 2, .4);
                void Trim(double x, double y, double hx, double hy) => Beam(m, C(x, y, face + .0145), C(hx, hy, .0042), SHED, 10211, 1, .3); double edge = .020; Trim(cx, y0 + edge, (x1 - x0) / 2, edge); Trim(cx, y1 - edge, (x1 - x0) / 2, edge); Trim(cx, cy, (x1 - x0) / 2, edge * .9); Trim(x0 + edge, cy, edge, high / 2); Trim(x1 - edge, cy, edge, high / 2);
                foreach (int up in new[] { -1, 1 }) { double dx = (x1 - x0) / 2 - edge * 2, dy = high / 4 - edge * 1.4; Posed(m, C(cx, cy + up * high / 4, face + .0135), C(dx * s * up, dy, 0), C(0, 0, 1), e => Beam(e, C(0, 0, 0), C(edge * .8, Math.Sqrt(dx * dx + dy * dy), .0036), SHED, 10213, 1, .3)); }
                double at = s < 0 ? x1 - .052 : x0 + .052; m.Stick(new[] { C(at, cy + .012, face + .018), C(at, cy + .016, face + .036), C(at, cy + .068, face + .036), C(at, cy + .072, face + .018) }, Even(4, .0055), TIN, t => .8, 6); foreach (int up in new[] { -1, 1 }) { double hinge = s < 0 ? x0 : x1; m.Stick(new[] { C(hinge, cy + up * high * .36, face + .0200), C(hinge - s * .120, cy + up * high * .36, face + .0200) }, new[] { .0085, .0045 }, C(.05, .05, .055), t => 1.2, 5); }
            }
        }

        // three oars that lean on the wall, two of a pair and an odd one
        static void LeaningOars(Sculpt m)
        {
            foreach (var (foot, top, z, paint) in new[] { (-.505, -.490, -.300, C(.10, .34, .15)), (-.425, -.418, -.312, C(.10, .34, .15)), (-.330, -.352, -.292, C(.62, .070, .045)) })
            {
                double[] d = Sculpt.Unit(C(top - foot, .900, -.4335 - z)), side = Sculpt.Unit(Rounding.Cross(d, C(0, 0, 1))), up = Rounding.Cross(side, d); Posed(m, C(foot, .0820, z), up, side, e => Skiffs.Oar(e, 0, .795, .545, .0135, .0430, C(.60, .385, .175), paint));
            }
        }

        // a pot of green paint with its bail, a brush across it
        static void PaintPot(Sculpt m, double[] o)
        {
            double[] tin = C(.52, .55, .58), green = C(.060, .260, .110); Turn2(C(o[0], o[1], o[2]), new[,] { { 0, 0 }, { .0460, 0 }, { .0480, .0030 }, { .0480, .0220 }, { .0480, .0220 }, { .0480, .0620 }, { .0480, .0620 }, { .0480, .0860 }, { .0510, .0880 }, { .0500, .0910 }, { .0440, .0900 }, { .0430, .0800 }, { 0, .0800 } }, (k, w) => k > 10 ? green : k == 4 || k == 5 ? C(.86, .80, .62) : k == 7 && Sculpt.Dice((int)Math.Round(w * 2.5), 10301) > .6 ? green : tin);
            void Turn2(double[] at, double[,] rows, Func<int, double, double[]> paint) => Posed(m, at, C(0, 1, 0), C(0, 0, 1), e => { Turn(e, rows, 16, paint); var bail = new List<double[]>(); for (int k = 0; k <= 10; k++) { double a = Math.PI * k / 10; bail.Add(C(Math.Cos(a) * .0490, .0820 - Math.Sin(a) * .0300, .0060 + Math.Sin(a) * .0560)); } e.Stick(bail, Even(11, .0020), C(.30, .31, .33), t => 1.2, 4); });
            m.Stick(new[] { C(o[0] - .0850, o[1] + .0990, o[2] - .0200), C(o[0] - .0200, o[1] + .0960, o[2] - .0060), C(o[0] + .0180, o[1] + .0945, o[2] + .0020) }, new[] { .0050, .0066, .0085 }, C(.62, .38, .16), t => 1.05, 7); Beam(m, C(o[0] + .0270, o[1] + .0945, o[2] + .0040), C(.0100, .0045, .0135), tin, 10303, 1); Beam(m, C(o[0] + .0480, o[1] + .0945, o[2] + .0040), C(.0120, .0040, .0130), green, 10305, 3);
        }

        // the kiosk's awning: striped canvas on two iron stays, its edge hangs in scallops
        static void Awning(Sculpt m, double x0, double x1)
        {
            const int N = 8; const double TOP = .7420, LOW = .5950, BACK = -.9600, FRONT = -.6620; for (int k = 0; k < N; k++)
            {
                int stripe = k; var c = k % 2 == 0 ? C(.720, .075, .050) : C(.930, .880, .760); double w = (x1 - x0) / N;
                Plate(m, 4, 8, (s, t) =>
                {
                    double x = x0 + w * (stripe + s), all = (x - x0) / (x1 - x0), sag = .0100 * Math.Sin(Math.PI * all); if (t <= .72) { double u = t / .72; return C(x, TOP + (LOW - TOP) * u - .0140 * Math.Sin(Math.PI * u) - sag * u, BACK + (FRONT - BACK) * u); }
                    double v = (t - .72) / .28, r = s * 2 - 1; return C(x, LOW - sag - v * (.0300 + .0300 * Math.Sqrt(Math.Max(0, 1 - r * r * .96))), FRONT + .0060 * Math.Sin(Math.PI * v) + .002);
                }, (s, t) => .0018, (s, t, up) => Lit(c, up < 0 ? .62 : .94 + .10 * Math.Cos((s - .5) * 2.4)));
            }
            Ornaments.Bar(m, C(x0 - .012, TOP + .002, BACK + .004), C(x1 + .012, TOP + .002, BACK + .004), .0085, WOODY, 7); foreach (double x in new[] { x0 + .010, x1 - .010 }) m.Stick(new[] { C(x, .5450, BACK + .010), C(x, LOW - .006, FRONT - .008) }, Even(2, .0050), C(.10, .10, .11), t => 1.2, 5);
        }
        static readonly double[] WOODY = { .20, .10, .045 };
    }
}
