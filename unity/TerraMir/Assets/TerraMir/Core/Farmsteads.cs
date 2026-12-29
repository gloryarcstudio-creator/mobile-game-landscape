// Step U1055: the bed of the farm's field and the yard before the people's stable. The page had a box of planks under the crops with four square posts, two rectangles of paint for the yard and the paddock,
// three boxes for the bales of straw and bars for the fence. Now the bed is framed with boards round real soil, the yard is trodden earth with hoof prints whose rim is lost in the grass, the bales are bound
// with twine, the rails are poles on posts with cut tops, the horse drinks from a trough of planks and pulls its hay out of a rack. The crops themselves: Core/Crops.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] TILLED = { .155, .074, .033 }, TWINE = { .42, .22, .080 }, BALEGOLD = { .820, .590, .215 };

        // a post with a cut top, a little askew
        static void Fencepost(Sculpt m, double x, double z, double low, double top, double thick, double[] c, int seed)
        {
            double lean = .010 * (Sculpt.Dice(seed, 3) - .5); m.Stick(new[] { C(x, low, z), C(x + lean, low + (top - low) * .55, z - lean), C(x, top - .0100, z), C(x, top, z) }, new[] { thick, thick * .94, thick * .88, thick * .70 }, c, t => .86 + .16 * t, 8); Ornaments.Put(m, e => Turn(e, new[,] { { thick * .70, 0 }, { 0, .0030 } }, 8, (k, w) => SAPWOOD), C(x, top + thick * .10, z), 1);
        }

        // ---- the bed of the field: boards along its four sides, soil within; the page's scarecrow, its shed and its stack are not here (Core/Fittings)
        internal static bool Fieldbed(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); if (q.Faces != 12 && q.Faces != 24 && q.Faces != 56) return false;
            if (q.Half(0) > .8 && q.Half(2) > .8 && q.Hi[1] < .1)
            {
                foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) { double h = .0230 + .0450 * k, out0 = .8600 - .0060 * k; Beam(m, C(.012 * (Sculpt.Dice(k, 9001 + s) - .5), h, s * out0), C(.8850, .0210, .0230), Lit(k == 0 ? OAKEN : HONEYWOOD, .95 + .15 * Sculpt.Dice(k, 9003 + s)), 9005 + k * 2 + s, 2, .3); Beam(m, C(s * out0, h, .012 * (Sculpt.Dice(k, 9011 + s) - .5)), C(.0230, .0210, .8380), Lit(k == 0 ? OAKEN : HONEYWOOD, .92 + .18 * Sculpt.Dice(k, 9013 + s)), 9015 + k * 2 + s, 2, .3); }
                // the soil, in clods, higher in the middle than at the boards
                const int N = 18; const double HALF = .8450; int from = m.Count, first = m.Tri.Count; for (int i = 0; i <= N; i++) for (int j = 0; j <= N; j++) { double a = (i * 2.0 / N - 1) * HALF, b = (j * 2.0 / N - 1) * HALF; bool rim = i == 0 || j == 0 || i == N || j == N; double own = Sculpt.Dice(i * 7 + 1, j * 5 + 2); m.Corner(C(a + (rim ? 0 : .030 * (Sculpt.Dice(i, j + 60) - .5)), rim ? .0660 : .0700 + .0150 * own, b + (rim ? 0 : .030 * (Sculpt.Dice(j, i + 90) - .5))), C(0, 1, 0), TILLED, .74 + .52 * own); }
                for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { int k = from + i * (N + 1) + j; m.Face(k, k + 1, k + N + 1); m.Face(k + 1, k + N + 2, k + N + 1); } m.Light(from, first);
                for (int k = 0; k < 14; k++) { double a = (Sculpt.Dice(k, 9021) * 2 - 1) * .80, b = (Math.Round(Sculpt.Dice(k, 9022) * 5) - 2.5) * .330; if (Math.Abs(b) > .83) continue; Fittings.Pebble(m, C(a, .0760, b + .02 * (Sculpt.Dice(k, 9023) - .5)), .0110 + .0090 * Sculpt.Dice(k, 9024), C(.40, .36, .30), 9025 + k); } return true;
            }
            if (Math.Abs(Math.Abs(x) - .86) < .01 && Math.Abs(Math.Abs(z) - .86) < .01 && q.Half(0) < .04 && q.Half(1) < .2) { Fencepost(m, x, z, 0, .3350, .0360, OAKEN, 9031 + (int)(x * 9 + z * 5)); return true; }
            // the bigger farm: a pole with a pennant, a shed for the tools, a stack of hay
            if (Math.Abs(x + .86) < .01 && Math.Abs(z + .86) < .01) { m.Stick(new[] { C(x, .3000, z), C(x + .004, .80, z), C(x, 1.2700, z) }, new[] { .0230, .0200, .0165 }, HONEYWOOD, t => .9 + .15 * t, 9); Orb(m, C(x, 1.2850, z), .0270, .0270, .0270, t => LEAFGOLD, 10, 7); return true; }
            if (Math.Abs(z + .86) < .01 && y > 1) { Fieldpennant(m, C(x - q.Half(0) + .0060, y, z), q.Half(0) * 2, q.Half(1)); return true; }
            if (Math.Abs(x + .55) < .02 && Math.Abs(z + .60) < .02)
            {
                if (y > .5) return true;
                const double L = -.7700, R = -.3300, B = -.7900, F = -.4100, LOW = .0850, TOP = .5150; foreach (double a in new[] { L, R }) foreach (double b in new[] { B, F }) Beam(m, C(a, (TOP + LOW) / 2, b), C(.0200, (TOP - LOW) / 2, .0200), OAKEN, 9101 + (int)(a * 9 + b * 30), 1, .3);
                foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 6; k++) { double c = B + .0350 + (F - B - .0700) * (k + .5) / 6, low = LOW + .010 * Sculpt.Dice(k, 9103 + s); Slat(m, C(s < 0 ? L : R, low, c), C(s < 0 ? L : R, TOP, c), C(s, 0, 0), .0280, .0100, Lit(BARN, .90 + .22 * Sculpt.Dice(k, 9105 + s)), 9107 + k + s); }
                for (int k = 0; k < 7; k++) { double c = L + .0350 + (R - L - .0700) * (k + .5) / 7; Slat(m, C(c, LOW, B), C(c, TOP, B), C(0, 0, -1), .0280, .0100, Lit(BARN, .90 + .22 * Sculpt.Dice(k, 9115)), 9117 + k); bool door = k > 1 && k < 6; Slat(m, C(c, LOW + (door ? .012 : 0), F + (door ? .0060 : 0)), C(c, door ? TOP - .050 : TOP, F + (door ? .0060 : 0)), C(0, 0, 1), door ? .0240 : .0280, .0100, door ? Lit(HONEYWOOD, .92 + .2 * Sculpt.Dice(k, 9119)) : Lit(BARN, 1), 9121 + k); }
                foreach (double h in new[] { .1700, .3950 }) { Beam(m, C(-.5250, h, F + .0220), C(.1080, .0140, .0070), OAKEN, 9131, 2, .3); m.Stick(new[] { C(-.6480, h, F + .0270), C(-.5200, h, F + .0310) }, new[] { .0085, .0050 }, WROUGHT, t => 1, 5); } Orb(m, C(-.4550, .2850, F + .0260), .0120, .0120, .0120, t => TIN, 8, 5); Beam(m, C((L + R) / 2, TOP - .0180, F + .0120), C((R - L) / 2, .0170, .0140), OAKEN, 9133, 2, .3);
                var r = new Roofing { AlongX = true, U0 = L, U1 = R, Mid = -.6000, Wide = .1900, Over = .0700, End = .0620, Eave = .5000, Top = .7650, Rgb = 0x7A5137, Bend = .10 }; Roofed(m, r, Laid.Shake, 5, .078, OAKEN, 9141); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, TOP - .010, BARN, OAKEN, 9143 + s);
                // a rake and a hoe lean at its side
                foreach (var (a, b, rake) in new[] { (-.2800, -.5000, true), (-.2850, -.6300, false) }) { double[] foot = C(a + .075, .0850, b), top = C(a, .5600, b + (rake ? .020 : -.030)); m.Stick(new[] { foot, top }, Even(2, .0075), SAPWOOD, t => .95, 6); if (rake) { Beam(m, top, C(.0080, .0080, .0620), PINEWOOD, 9151, 1, .3); for (int k = 0; k < 6; k++) m.Stick(new[] { Plus(top, C(0, 0, 1), -.052 + .0208 * k), Plus(Plus(top, C(0, 0, 1), -.052 + .0208 * k), C(1, -.2, 0), .036) }, new[] { .0040, .0022 }, PINEWOOD, t => 1, 4); } else Beam(m, Plus(top, C(1, -.35, 0), .024), C(.0300, .0040, .0290), TIN, 9153, 0, .2); } return true;
            }
            if (Math.Abs(x - .2) < .02 && Math.Abs(z + .62) < .02 && y > .2) { Ornaments.Put(m, Trinkets.Haystack, C(x, .0760, z), .74, .7); return true; }
            return false;
        }
        // a pennant with two tails, gold with a cream edge; the wind has it (Fittings.Sway)
        static void Fieldpennant(Sculpt m, double[] at, double wide, double high)
        {
            const int N = 12; double[] rows = { -1, -.60, -.60, 0, .60, .60, 1 }; int H = rows.Length; foreach (int side in new[] { 1, -1 }) { int f = m.Count; for (int i = 0; i <= N; i++) for (int k = 0; k < H; k++) { double t = (double)i / N, v = rows[k], cut = 1 - .30 * (1 - Math.Abs(v)) * t, tall = high * (1 - .30 * t); m.Corner(C(at[0] + wide * t * cut, at[1] + v * tall - .020 * t * t, at[2] + .010 * Math.Sin(t * 7) * t), C(-.25 * Math.Cos(t * 7) * side, 0, side), k < 2 || k > H - 3 ? C(.92, .84, .66) : C(1, .60, .09), side > 0 ? 1 : .86); } for (int i = 0; i < N; i++) for (int k = 0; k + 1 < H; k++) { if (rows[k + 1] - rows[k] < .01) continue; int a = f + i * H + k; if (side > 0) { m.Face(a, a + H, a + 1); m.Face(a + 1, a + H, a + H + 1); } else { m.Face(a, a + 1, a + H); m.Face(a + 1, a + H + 1, a + H); } } }
        }

        // ---- a bale of straw; at: its middle, half: its half measures, the straw runs along x before it is turned
        static void Strawbale(Sculpt m, double[] at, double[] half, double turn, int seed) => Posed(m, at, C(0, 1, 0), C(Math.Sin(turn), 0, Math.Cos(turn)), q =>
        {
            // round it: a square whose sides are each divided alike, so that every side is streaked with straws
            const int A = 40, L = 8; double[] P(int k, double u, double grow) { double w = k % A * 4.0 / A, v = (w - Math.Floor(w)) * 2 - 1, c = 1, s = v; for (int t = 0; t < (int)w; t++) (c, s) = (-s, c); double round = (1 - .115 * Math.Pow(Math.Abs(c * s), 5)) * (1 - .07 * Math.Pow(Math.Abs(u), 8)), lump = 1 + .050 * (Sculpt.Dice(k % A, seed + 3) - .5) + .022 * (Sculpt.Dice(k % A, seed + (int)(u * 9)) - .5), pinch = 1 - .045 * Math.Exp(-Math.Pow((Math.Abs(u) - .5) / .09, 2)); return C(u * half[0], s * half[1] * round * lump * pinch * grow, c * half[2] * round * lump * pinch * grow); }
            int from = q.Count, first = q.Tri.Count; double[] st = { -1, -.84, -.5, -.18, .18, .5, .84, 1 }; for (int i = 0; i < L; i++) for (int k = 0; k <= A; k++) q.Corner(P(k, st[i], 1), C(0, 1, 0), BALEGOLD, .66 + .50 * Sculpt.Dice(k % A, seed + 1) + .14 * (Sculpt.Dice(k % A, seed + 2 + i) - .5));
            for (int i = 0; i + 1 < L; i++) for (int k = 0; k < A; k++) { int a = from + i * (A + 1) + k, b = a + 1, c = a + A + 1, d = c + 1; q.Tri.AddRange(new[] { a, b, c, b, d, c }); } q.Light(from, first); double[] mid = q.Pos.GetRange(from * 3 + (3 * (A + 1) + A * 3 / 8) * 3, 3).ToArray(), nor = q.Nor.GetRange(from * 3 + (3 * (A + 1) + A * 3 / 8) * 3, 3).ToArray(); if (nor[1] < 0) { for (int k = from * 3; k < q.Count * 3; k++) q.Nor[k] = -q.Nor[k]; for (int t = first; t < q.Tri.Count; t += 3) { int a = q.Tri[t + 1]; q.Tri[t + 1] = q.Tri[t + 2]; q.Tri[t + 2] = a; } }
            // the cut ends: rings of straws seen from their tips
            foreach (int s in new[] { -1, 1 }) { var n = C(s, 0, 0); int o = q.Corner(C(s * half[0] * 1.015, 0, 0), n, BALEGOLD, .90); double[] ring = { .34, .67, 1 }; for (int i = 0; i < 3; i++) for (int k = 0; k <= A; k++) q.Corner(Plus(P(k, s, ring[i]), n, i == 2 ? 0 : .010 * Sculpt.Dice(k % A, seed + 21 + i)), n, BALEGOLD, .55 + .62 * Sculpt.Dice(k % A, seed + 25 + i * 3 + s)); for (int k = 0; k < A; k++) q.Face(o, o + 1 + k, o + 2 + k); for (int i = 0; i < 2; i++) for (int k = 0; k < A; k++) { int a = o + 1 + i * (A + 1) + k; q.Face(a, a + 1, a + A + 1); q.Face(a + 1, a + A + 2, a + A + 1); } }
            foreach (double u in new[] { -.5, .5 }) { var loop = new double[A + 1][]; for (int k = 0; k <= A; k++) loop[k] = P(k, u, 1.012); q.Stick(loop, Even(A + 1, .0044), TWINE, t => .8, 4); }
            for (int k = 0; k < 54; k++) { double w = 2 * Math.PI * Sculpt.Dice(k, seed + 31), u = Sculpt.Dice(k, seed + 32) * 1.9 - .95; var p = P((int)(w / 6.2832 * A), u, 1.008); if (p[1] < -half[1] * .6) continue; double way = Sculpt.Dice(k, seed + 33) > .5 ? 1 : -1; var g = Sculpt.Unit(C(0, p[1] / half[1], p[2] / half[2])); Lock(q, p, Sculpt.Unit(C(way, g[1] * .35 + .25 * (Sculpt.Dice(k, seed + 34) - .5), g[2] * .35 + .5 * (Sculpt.Dice(k, seed + 35) - .5))), g, .050 + .045 * Sculpt.Dice(k, seed + 36), .0052, BALEGOLD, .80 + .45 * Sculpt.Dice(k, seed + 37), .25, true); }
        });

        // ---- trodden ground: rounded, its rim lost in the grass; at: its middle, half: its half measures, high: how far above the ground
        static void Wornground(Sculpt m, double x, double z, double hx, double hz, double high, double[] c, double[] grass, int seed, Func<double, double, bool> bare)
        {
            const int AROUND = 72, RINGS = 7; double Edge(double w) => .955 + .030 * Math.Sin(w * 5 + seed) + .022 * Math.Sin(w * 11 + seed * 2) + .020 * Sculpt.Dice(Math.Round(w * 11.459), seed); double[] On(double w, double r) { double a = Math.Cos(w), b = Math.Sin(w), e = .30 + .70 * (1 - r) * (1 - r); return C(x + Math.Sign(a) * Math.Pow(Math.Abs(a), e) * hx * r * Edge(w), 0, z + Math.Sign(b) * Math.Pow(Math.Abs(b), e) * hz * r * Edge(w)); }
            int from = m.Corner(C(x, high, z), C(0, 1, 0), c, 1); for (int i = 1; i <= RINGS; i++) for (int k = 0; k < AROUND; k++) { double r = i / (double)RINGS, w = 2 * Math.PI * k / AROUND; var p = On(w, r); p[1] = i == RINGS ? -.0060 : high - (i == RINGS - 1 ? .0015 : 0); double patch = .055 * Math.Sin(p[0] * 5.3 + seed) * Math.Sin(p[2] * 4.1 + 1.3) + .040 * Math.Sin(p[0] * 11 - p[2] * 9) + .07 * (Sculpt.Dice(k, i + seed) - .5); m.Corner(p, C(0, 1, 0), i >= RINGS - 1 ? Mix(c, grass, i == RINGS ? .75 : .30) : c, 1 + patch); }
            for (int k = 0; k < AROUND; k++) m.Face(from, from + 1 + (k + 1) % AROUND, from + 1 + k); for (int i = 0; i + 1 < RINGS; i++) for (int k = 0; k < AROUND; k++) { int a = from + 1 + i * AROUND + k, b = from + 1 + i * AROUND + (k + 1) % AROUND; m.Face(a, b, a + AROUND); m.Face(b, b + AROUND, a + AROUND); }
            for (int k = 0; k < 64; k++) { double w = 2 * Math.PI * (k + .8 * Sculpt.Dice(k, seed + 5)) / 64; var p = On(w, .925 + .05 * Sculpt.Dice(k, seed + 6)); if (bare(p[0], p[2])) continue; Courtyard.Tuft(m, p[0], -.0050, p[2], .050 + .040 * Sculpt.Dice(k, seed + 7), 4, grass, seed + k); }
        }
        // the print of a hoof, pressed into the ground
        static void Hoofprint(Sculpt m, double x, double y, double z, double turn, double[] c)
        {
            double cos = Math.Cos(turn), sin = Math.Sin(turn); int o = m.Count; const int N = 8; for (int k = 0; k <= N; k++) { double w = Math.PI * (-.22 + 1.44 * k / N); foreach (double r in new[] { .0300, .0190 }) { double u = Math.Cos(w) * r * .88, v = Math.Sin(w) * r; m.Corner(C(x + u * cos - v * sin, y, z + u * sin + v * cos), C(0, 1, 0), c, .70); } } for (int k = 0; k < N; k++) { int a = o + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
        }

        // a trough of planks on two feet, with water; at: the middle of its foot, long: half its length along z
        static void Plaintrough(Sculpt m, double x, double z, double wide, double tall, double along)
        {
            foreach (int s in new[] { -1, 1 }) { Slat(m, C(x + s * wide * .90, tall * .64, z - along), C(x + s * wide * .90, tall * .64, z + along), Sculpt.Unit(C(s, -.22, 0)), tall * .40, .0090, HONEYWOOD, 9041 + s); Beam(m, C(x, tall * .60, z + s * (along - .0140)), C(wide * .86, tall * .36, .0110), OAKEN, 9043 + s, 2, .3); Beam(m, C(x, tall * .11, z + s * along * .62), C(wide * 1.04, tall * .11, .0200), OAKEN, 9045 + s, 2, .3); }
            Beam(m, C(x, tall * .30, z), C(wide * .82, .0090, along * .97), OAKEN, 9047, 3, .2); var up = C(0, 1, 0); double h = tall * .84, a = wide * .84, b = along - .0260; Inlay(m, up, C(.075, .250, .360), 1, C(x - a, h, z - b), C(x - a, h, z + b), C(x + a, h, z + b), C(x + a, h, z - b)); var ring = new double[12][]; for (int k = 0; k < 12; k++) { double w = 2 * Math.PI * k / 12; ring[k] = C(x - a * .15 + Math.Cos(w) * a * .50, h + .0008, z + b * .30 + Math.Sin(w) * b * .24); } Inlay(m, up, C(.180, .430, .540), 1, ring);
        }

        // ---- what comes in the place of this part of the stable's yard; false: it stays (the house: Core/Townhalls)
        internal static bool Paddock(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12) return false; double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); double[] turf = C(.105, .300, .048);
            if (q.Hi[1] < .025 && q.Half(0) > .9 && q.Half(2) > 1)
            {
                double[] sand = C(.520, .350, .170); Wornground(m, x, z, q.Half(0) + .020, q.Half(2) + .008, .0190, sand, turf, 9051, (a, b) => b < -.40 && a < 1.7);
                for (int k = 0; k < 13; k++) { double t = k / 12.0, side = k % 2 == 0 ? .055 : -.055; Hoofprint(m, .62 + .30 * Math.Sin(t * 2.4) + side, .0204, -.25 + 1.75 * t, .25 * Math.Cos(t * 2.4), sand); } for (int k = 0; k < 9; k++) Fittings.Pebble(m, C(x + (Sculpt.Dice(k, 9053) * 2 - 1) * .85, .0190, z + (Sculpt.Dice(k, 9054) * 2 - 1) * 1.02), .0120 + .0120 * Sculpt.Dice(k, 9055), C(.46, .42, .35), 9056 + k); return true;
            }
            if (q.Hi[1] < .025 && q.Half(0) > .7 && q.Half(2) > 1)
            {
                // step U1114: a pale mat lay over the whole paddock; the meadow itself is there now, trodden bare at the trough and under the rack
                double[] bare = C(.400, .285, .140); foreach (var (a, b, wide, deep, seed) in new[] { (-1.36, 1.40, .30, .36, 9061), (-1.30, -.02, .38, .24, 9062) }) Wornground(m, a, b, wide, deep, .0125, bare, turf, seed, (u, v) => false); for (int k = 0; k < 5; k++) { double t = k / 4.0; Hoofprint(m, -1.46 + .24 * t + (k % 2 == 0 ? .05 : -.05), .0140, 1.20 + .36 * t, -.55, bare); }
                for (int k = 0; k < 26; k++) { double a = x + (Sculpt.Dice(k, 9063) * 2 - 1) * q.Half(0) * .88, b = z + (Sculpt.Dice(k, 9064) * 2 - 1) * q.Half(2) * .90; Courtyard.Tuft(m, a, .0080, b, .030 + .026 * Sculpt.Dice(k, 9065), 3, k % 3 == 0 ? C(.42, .44, .12) : turf, 9066 + k); } return true;
            }
            // the fence
            if (y > .15 && y < .40 && q.Half(1) < .02 && (q.Half(2) > 1 || q.Half(0) > .8 && z > 1.8)) { bool along = q.Half(2) > 1; int id = (int)(x * 11 + y * 50); double[] at(double t) { double u = t * 2 - 1, w = .008 * Math.Sin(t * 9 + id); return along ? C(x + w * .5, y + w, z + u * (q.Half(2) + .020)) : C(x + u * (q.Half(0) + .020), y + w, z + w * .5); } m.Stick(new[] { at(0), at(.25), at(.5), at(.75), at(1) }, new[] { .0190, .0180, .0170, .0165, .0155 }, HONEYWOOD, t => .92 + .16 * Sculpt.Dice(id, 5), 7); return true; }
            if (Math.Abs(y - .21) < .005 && Math.Abs(q.Half(0) - .025) < .003 && Math.Abs(q.Half(2) - .025) < .003) { Fencepost(m, x, z, 0, .4350, .0290, OAKEN, 9071 + (int)(x * 9 + z * 20)); return true; }
            // the trough and the rack for the hay
            if (Math.Abs(x + 1.62) < .01 && Math.Abs(z - 1.45) < .01) { if (y < .08) Plaintrough(m, x, z, .0850, .1250, .2350); return true; }
            if (Math.Abs(z + .35) < .01 && x < -1.2 && y < .45)
            {
                if (q.Half(0) < .1) { Slat(m, C(x + Math.Sign(x + 1.4) * .0250, 0, z - .0050), C(x, .4100, z), C(0, 0, 1), .0170, .0170, OAKEN, 9081); return true; }
                foreach (int s in new[] { -1, 1 }) { Beam(m, C(x, .4480, z + s * .0820), C(.2200, .0110, .0110), HONEYWOOD, 9083 + s, 2, .3); for (int k = 0; k < 7; k++) { double u = x - .1800 + .0600 * k; m.Stick(new[] { C(u, .3750, z + s * .0140), C(u, .4460, z + s * .0820) }, Even(2, .0065), PINEWOOD, t => 1, 5); } } Beam(m, C(x, .3720, z), C(.2100, .0140, .0240), OAKEN, 9087, 2, .3); return true;
            }
            // three bales, the upper one turned a little
            if (Math.Abs(x - 1.62) < .01 && z < .3) { if (q.Half(1) > .05) { bool upper = y > .2; Strawbale(m, C(x, upper ? .2720 : .0930, z), C(.1520, .0900, .1120), upper ? .16 : .04 * Math.Sign(z), 9091 + (int)(z * 40)); } return true; }
            return false;
        }
    }
}
