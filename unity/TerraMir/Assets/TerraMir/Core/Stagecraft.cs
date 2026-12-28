// The village stage and the giant strides (step U1038), in place of the page's boxes: a deck of planks with a painted front, turned posts with a scalloped valance over the curtain (its cloth,
// rings and sun are in Core/Showplace), a stool with a cushion, a dance floor with a rose of many woods and two tubs of flowers; and a striped pole on a cairn with a turning cap from which
// four ropes with handles hang (Core/Strides moves them).
using System;

namespace TerraMir.Core
{
    public static class Stagecraft
    {
        public const double DECK = .1100, SEAT = .2600, SEAT_Z = -.2700;                 // the boards the player and the shells stand on; the stool
        public const double POLE = 1.4800, HOOK = .0900, HOOK_Y = -.0200, GRASP = .0360;       // where the cap turns; where the ropes are tied to it; how far from the middle of the handle a child has its hands
        // a child on the giant strides holds the handle of its rope before it, with both hands (in the resident's space, like Core/Stiltwalk)
        public static bool On(Kids.Kid h) => h.St == "play" && h.Pk == Strides.T_GIANT;
        public static Grips.At Handle => new Grips.At(.0100, .3150, .1150);
        public static Grips.At Hand(int k) => new Grips.At(Handle.X + (k == 1 ? -GRASP : GRASP), Handle.Y, Handle.Z);
    }

    static partial class Herds
    {
        internal static readonly double[] CURTAINTEAL = { .0140, .2560, .2700 };
        static readonly double[] BLOSSOMPINK = { .860, .360, .420 };

        internal static void StageTrim(Sculpt m)
        {
            const double X = .4200, Z0 = -.4600, Z1 = -.0200, ZM = -.2400, D = Stagecraft.DECK; Beam(m, C(0, .0480, ZM), C(X - .0140, .0480, .2060), DARKWOOD, 2101, 1, .05);
            for (int k = 0; k < 12; k++) { double w = 2 * X / 12; Beam(m, C(-X + w * (k + .5), D - .0060, ZM), C(w / 2 - .0012, .0060, .2220), Lit(HONEYWOOD, .92 + .26 * Sculpt.Dice(k, 2102)), 2103 + k, 4, .3); }
            // the front: painted boards with cream diamonds between two rails, its corners
            Beam(m, C(0, .0480, Z1 - .0030), C(X - .0060, .0400, .0050), Lit(CURTAINTEAL, 1.25), 2116, 1, .1); foreach (double y in new[] { .0080, .0900 }) Beam(m, C(0, y, Z1 + .0030), C(X, .0070, .0065), Lit(HONEYWOOD, y > .05 ? 1.2 : .8), 2117, 5);
            for (int k = 0; k < 9; k++) { double x = -.3600 + .0900 * k; if (Math.Abs(x) < .14) continue; Inlay(m, C(0, 0, 1), CHINA, 1, C(x - .0260, .0490, Z1 + .0028), C(x, .0230, Z1 + .0028), C(x + .0260, .0490, Z1 + .0028), C(x, .0750, Z1 + .0028)); Inlay(m, C(0, 0, 1), BRAID, 1.1, C(x - .0110, .0490, Z1 + .0036), C(x, .0380, Z1 + .0036), C(x + .0110, .0490, Z1 + .0036), C(x, .0600, Z1 + .0036)); }
            foreach (int s in new[] { -1, 1 }) { for (int k = 0; k < 3; k++) Beam(m, C(s * (X - .0050), .0170 + .0320 * k, ZM), C(.0050, .0150, .2150), Lit(HONEYWOOD, .80 + .24 * Sculpt.Dice(k, 2120 + s)), 2121 + k + 5 * s, 3, .2); Beam(m, C(s * (X + .0020), .0500, Z1 + .0010), C(.0120, .0500, .0120), OAKEN, 2130 + s, 2); }
            for (int k = 0; k < 3; k++) Beam(m, C(0, .0170 + .0320 * k, Z0 + .0050), C(X - .0050, .0150, .0050), Lit(HONEYWOOD, .80 + .24 * Sculpt.Dice(k, 2133)), 2134 + k, 5, .2);
            // the step
            Beam(m, C(0, .0460, .0190), C(.1500, .0060, .0420), Lit(HONEYWOOD, 1.2), 2140, 4, .4); Beam(m, C(0, .0200, .0500), C(.1420, .0200, .0060), OAKEN, 2141, 3, .1); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .1390, .0200, .0180), C(.0060, .0200, .0360), OAKEN, 2142 + s, 2);
            // two turned posts, the beam between them, a valance that hangs from it
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * .4080, z = -.4400; Beam(m, C(x, .1400, z), C(.0210, .0320, .0190), OAKEN, 2145 + s, 2); Turn(m, new[,] { { .0190, .1700 }, { .0215, .1740 }, { .0190, .1800 }, { .0130, .1880 }, { .0165, .2600 }, { .0175, .3600 }, { .0150, .4700 }, { .0195, .4800 }, { .0195, .4900 }, { .0140, .5000 }, { .0140, .7600 }, { .0185, .7700 }, { .0185, .7800 }, { .0150, .7900 }, { .0150, .8450 } }, 10, (k, w) => Lit(k is 7 or 8 or 11 or 12 ? BRAID : HONEYWOOD, .95 + .12 * Sculpt.Dice(Math.Round(w * 2), k)), C(x, 0, z));
                Turn(m, new[,] { { .0110, .8800 }, { .0150, .8860 }, { .0100, .8920 }, { .0190, .9080 }, { .0200, .9170 }, { .0150, .9290 }, { .0050, .9370 }, { 0, .9460 } }, 14, (k, w) => GILDING, C(x, 0, z));
            }
            Beam(m, C(0, .8620, -.4400), C(.4360, .0180, .0180), OAKEN, 2150, 6); Beam(m, C(0, .8790, -.4380), C(.4420, .0050, .0240), Lit(HONEYWOOD, 1.2), 2151, 6); Valance(m, C(-.4240, .8500, -.4170), C(.4240, .8500, -.4170), 13, .0820, CHINA, Lit(CURTAINTEAL, 1.35)); for (int k = 0; k < 13; k++) Orb(m, C(-.4240 + .8480 * (k + .5) / 13, .7640, -.4170), .0062, .0085, .0062, y => BRAID, 6, 4);
            // the stool of whoever plays
            Ornaments.Put(m, q => Threelegged(q, Stagecraft.SEAT - D, CORALINK), C(0, D, Stagecraft.SEAT_Z), 1);
            // the dance floor: planks in a frame, a rose of light and dark woods in the middle
            const double FX = .4000, F0 = .0700, F1 = .4700, FM = .2700, UP = .0120; for (int k = 0; k < 11; k++) { double w = 2 * (FX - .0140) / 11; Beam(m, C(-FX + .0140 + w * (k + .5), .0040, FM), C(w / 2 - .0010, .0070, .1860), Lit(HONEYWOOD, .98 + .28 * Sculpt.Dice(k, 2160)), 2161 + k, 3, .15); }
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * (FX - .0070), .0045, FM), C(.0070, .0080, .2000), OAKEN, 2175 + s, 3); Beam(m, C(0, .0045, s > 0 ? F1 - .0070 : F0 + .0070), C(FX, .0080, .0070), OAKEN, 2178 + s, 5); }
            Halo(m, 0, UP + .0004, FM, .1180, .1300, OAKEN, 32); Halo(m, 0, UP + .0004, FM, .1400, .1450, OAKEN, 32); for (int k = 0; k < 8; k++) foreach (int s in new[] { -1, 1 }) { double w = k * Math.PI / 4, e = w + s * Math.PI / 8; Inlay(m, C(0, 1, 0), s > 0 ? DARKWOOD : SAPWOOD, s > 0 ? 1.6 : 1.05, C(0, UP + .0006, FM), C(.0520 * Math.Cos(e), UP + .0006, FM + .0520 * Math.Sin(e)), C(.1140 * Math.Cos(w), UP + .0006, FM + .1140 * Math.Sin(w))); }
            // flowers beside the step
            foreach (int s in new[] { -1, 1 })
            {
                var at = C(s * .3300, 0, .0260); Staved(m, at, .0290, .0360, .0560, HONEYWOOD, 2181 + s); Crowns.Clump(m, C(at[0], .0760, at[2]), C(.0440, .0300, .0440), C(.100, .330, .060), 2184 + s);
                for (int k = 0; k < 5; k++) { double w = k * 2.39996 + s, r = .0400 * Math.Sqrt((k + .5) / 5); var up = Sculpt.Unit(C(r * Math.Cos(w) * 16, 1, r * Math.Sin(w) * 16 + .25)); Posy(m, C(at[0] + r * Math.Cos(w) * 1.05, .1080 - r * r * 13, at[2] + r * Math.Sin(w) * 1.05), up, .0170, k % 3 == 0 ? CHINA : k % 3 == 1 ? BLOSSOMPINK : BUTTERCUP, k % 3 == 2 ? CORALINK : BRAID); }
            }
        }

        // ---- the round of stones the merry-go-round turns on (step U1039): its floor begins at .044
        internal static void StoneRound(Sculpt m)
        {
            const int N = 20; for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, r = .4400, s = Math.Sin(w), c = Math.Cos(w); Posed(m, C(s * r, .0150, c * r), C(0, 1, 0), C(s, 0, c), q => Beam(q, C(0, 0, 0), C(.0660, .0250 + .0030 * Sculpt.Dice(k, 2231), .0400), Lit(FIELDSTONES[(k * 3 + k / 4) % 4], .95 + .25 * Sculpt.Dice(k, 2232)), 2233 + k, 1, .8)); }
            Turn(m, new[,] { { 0, .0300 }, { .4100, .0300 } }, 24, (k, w) => Lit(FIELDSTONE, .5));
        }

        // ---- the giant strides
        internal static void StridePole(Sculpt m)
        {
            Timber(m, C(0, -.0300, 0), C(0, .2200, 0), .0480, .0440, 2191, null, .05, 14); Turn(m, new[,] { { .0440, .2150 }, { .0520, .2200 }, { .0540, .2270 }, { .0520, .2340 }, { .0420, .2400 } }, 18, (k, w) => BRAID);
            // cream and teal wind round the pole
            const int ROUND = 16, UP = 26; const double LO = .2380, HI = .8600; int from = m.Count; double R(double t) => .0420 - .0060 * t; for (int u = 0; u <= UP; u++) for (int k = 0; k <= ROUND; k++) { double t = (double)u / UP, w = 2 * Math.PI * (k + u * ROUND * 2.6 / UP) / ROUND; int band = k * 4 / ROUND % 2; m.Corner(C(R(t) * Math.Cos(w), LO + (HI - LO) * t, R(t) * Math.Sin(w)), C(Math.Cos(w), 0, Math.Sin(w)), band == 0 ? CHINA : Lit(CURTAINTEAL, 1.4)); }
            for (int u = 0; u < UP; u++) for (int k = 0; k < ROUND; k++)
                {
                    // each stripe has corners of its own colour: the last corner of a stripe is drawn once more
                    int a = from + u * (ROUND + 1) + k, b = a + 1, c = a + ROUND + 1, d = c + 1; if (k % 4 == 3) { int o = m.Count; foreach (int e in new[] { b, d }) m.Corner(C(m.Pos[e * 3], m.Pos[e * 3 + 1], m.Pos[e * 3 + 2]), C(m.Nor[e * 3], m.Nor[e * 3 + 1], m.Nor[e * 3 + 2]), k * 4 / ROUND % 2 == 0 ? CHINA : Lit(CURTAINTEAL, 1.4)); b = o; d = o + 1; }
                    m.Face(a, c, b); m.Face(b, c, d);
                }
            Turn(m, new[,] { { .0350, .8550 }, { .0450, .8600 }, { .0470, .8670 }, { .0450, .8740 }, { .0350, .8800 } }, 18, (k, w) => BRAID); Timber(m, C(0, .8700, 0), C(0, 1.4560, 0), .0350, .0300, 2192, null, .04, 12); Turn(m, new[,] { { .0300, 1.4050 }, { .0350, 1.4070 }, { .0350, 1.4300 }, { .0300, 1.4320 } }, 16, (k, w) => Lit(WROUGHT, 1.5));
            // a cairn holds it
            for (int k = 0; k < 9; k++) { double w = k * .698 + .2, r = .0820 + .0100 * Sculpt.Dice(k, 2193); Cobble(m, C(r * Math.Cos(w), .0140, r * Math.Sin(w)), .0340 + .0060 * Sculpt.Dice(k, 2194), .0260, .0280, Lit(FIELDSTONES[k % 4], 1.1), 2195 + k); } for (int k = 0; k < 6; k++) { double w = k * 1.047 + .5; Cobble(m, C(.0600 * Math.Cos(w), .0430, .0600 * Math.Sin(w)), .0270, .0190, .0220, Lit(FIELDSTONES[(k + 1) % 4], 1.2), 2210 + k); }
        }
        // the cap: its middle turns at Stagecraft.POLE; four arms with hooks, a painted roof, a gilded ball
        internal static void StrideCap(Sculpt m)
        {
            Turn(m, new[,] { { 0, -.0300 }, { .0420, -.0300 }, { .0460, -.0260 }, { .0460, .0060 }, { .0420, .0100 } }, 18, (k, w) => Lit(OAKEN, 1.1)); for (int k = 0; k < 4; k++)
            {
                double w = k * Math.PI / 2, s = Math.Sin(w), c = Math.Cos(w); Posed(m, C(.0640 * s, -.0060, .0640 * c), C(0, 1, 0), C(s, 0, c), q => Beam(q, C(0, 0, 0), C(.0110, .0085, .0420), Lit(HONEYWOOD, 1.1), 2221 + k, 2)); Posed(m, C(Stagecraft.HOOK * s, Stagecraft.HOOK_Y, Stagecraft.HOOK * c), C(s, 0, c), C(0, 1, 0), q => q.Stick(Lashing(C(0, 0, 0), .0095), Even(9, .0026), WROUGHT, t => 1.7, 5));
            }
            Turn(m, new[,] { { 0, .0080 }, { .1020, .0080 }, { .1060, .0100 }, { .1040, .0170 }, { .0700, .0440 }, { .0400, .0740 }, { .0150, .1060 }, { .0110, .1120 } }, 32, (k, w) => k < 2 ? HONEYWOOD : k == 2 ? BRAID : (int)Math.Floor((w / (2 * Math.PI) + 1) * 8 + 1e-6) % 2 == 0 ? CHINA : Lit(CURTAINTEAL, 1.4)); Turn(m, new[,] { { .0100, .1060 }, { .0160, .1120 }, { .0100, .1180 }, { .0210, .1300 }, { .0240, .1410 }, { .0190, .1540 }, { .0060, .1620 }, { 0, .1740 } }, 16, (k, w) => GILDING);
        }
        // a rope one long, from the cap down to the hands: two strands, a handle through its lower end
        internal static void StrideRope(Sculpt m)
        {
            for (int s = 0; s < 2; s++) { var way = new double[29][]; for (int k = 0; k <= 28; k++) { double t = k / 28.0, w = t * 40 + s * Math.PI; way[k] = C(.0034 * Math.Cos(w), t, .0034 * Math.Sin(w)); } m.Stick(way, Even(29, .0040), HEMPEN, t => .95 + .15 * s, 4); }
            Orb(m, C(0, 1.0100, 0), .0085, .0085, .0085, y => Lit(HEMPEN, .8), 8, 6); m.Stick(new[] { C(-.0360, 1, 0), C(-.0340, 1, 0), C(.0340, 1, 0), C(.0360, 1, 0) }, new[] { .0036, .0062, .0062, .0036 }, HONEYWOOD, t => 1.1, 8);
        }
    }
}
