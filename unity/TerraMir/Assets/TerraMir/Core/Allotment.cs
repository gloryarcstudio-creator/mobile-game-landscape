// Step U1067: six things of the catalogue that still were the page's boxes and balls: the cherry in blossom (four pink balls), the woodpile (six drums between square sticks), the pumpkin bed and the
// sunflowers' bed (a brown block each), the posts of the hammock and of the weathervane. What moves on them or grows in them comes from its own view, at the places it had.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] CHERRYBARK = { .165, .072, .050 }, BLOSSOM = { .900, .400, .520 }, PATCHLEAF = { .070, .260, .045 };

        // a frame of boards between turned posts, so far to both sides and so high; and the earth in it: base how high at the boards, heap how much more in the middle
        static void Boardframe(Sculpt m, double hx, double hz, double high, int seed)
        {
            double h = high / 4; foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++)
            {
                double y = h + 2 * h * k, light = k == 0 ? .96 : 1.14; Lightboard(m, C(0, y, s * (hz - .016)), C(hx - .024, h * .97, .0125), Lit(HONEYWOOD, light), seed + 3 * k + s); Lightboard(m, C(s * (hx - .016), y, 0), C(.0125, h * .97, hz - .024), Lit(HONEYWOOD, light * .94), seed + 9 + 3 * k + s);
            }
            double top = high + .010; foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Ornaments.Put(m, q => Turn(q, new[,] { { .0230, 0 }, { .0230, top }, { .0150, top + .0060 }, { .0215, top + .0200 }, { 0, top + .0360 } }, 7, (k, w) => Lit(PORCHWOOD, k < 2 ? .92 : 1.12)), C(a * (hx - .016), 0, b * (hz - .016)), 1);
        }
        static Func<double, double, double> Earthbed(Sculpt m, double hx, double hz, double low, double heap, int seed)
        {
            const int N = 7; int from = m.Count; double Heap(double x, double z) { double u = Math.Max(Math.Abs(x) / hx, Math.Abs(z) / hz); return low + heap * (1 - u * u); }
            for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++) { double x = hx * (2.0 * i / N - 1), z = hz * (2.0 * j / N - 1), d = Sculpt.Dice(i * 9 + j, seed); bool rim = i == 0 || j == 0 || i == N || j == N; m.Corner(C(x + (rim ? 0 : .02 * (d - .5)), Heap(x, z) + (rim ? 0 : .010 * (d - .5)), z), Sculpt.Unit(C(x * .5 + .5 * (d - .5), 1, z * .5 + .5 * (Sculpt.Dice(i * 9 + j, seed + 1) - .5))), POTEARTH, .9 + .7 * d); }
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int a = from + j * (N + 1) + i; m.Face(a, a + N + 1, a + 1); m.Face(a + 1, a + N + 1, a + N + 2); } return Heap;
        }

        // ---- the cherry (dec_16): a leaning trunk that forks, and blossoms on every side of its crown with a few young leaves between them
        static readonly double[][] CHERRY = { new[] { 0, .665, 0, .235, .205 }, new[] { .175, .575, .095, .178, .158 }, new[] { -.170, .590, -.075, .172, .155 }, new[] { .020, .850, -.030, .142, .128 }, new[] { -.075, .600, .165, .145, .130 }, new[] { .085, .640, -.170, .140, .130 } };
        internal static void Cherrytree(Sculpt m)
        {
            // its bark is dark and smooth, with pale lines across
            double[] Bark(double t, double w) => (int)Math.Floor(t * 23) % 4 == 1 ? Lit(CHERRYBARK, 2.1) : CHERRYBARK; double[] fork = C(.012, .330, .010); m.Stick(new[] { C(-.004, 0, 0), C(.010, .100, .004), C(-.006, .220, .012), fork }, new[] { .0600, .0430, .0380, .0390 }, CHERRYBARK, t => 1, 11);
            for (int k = 0; k < 5; k++) { double w = k * 1.2566 + .4; m.Stick(new[] { C(.018 * Math.Cos(w), .070, .018 * Math.Sin(w)), C(.052 * Math.Cos(w), .020, .052 * Math.Sin(w)), C(.096 * Math.Cos(w), -.004, .096 * Math.Sin(w)) }, new[] { .0230, .0200, .0080 }, CHERRYBARK, t => .95, 6); }
            for (int k = 0; k < 5; k++) { double y = .070 + .050 * k; Ornaments.Put(m, q => q.Stick(Ring(.0400 - .0006 * k, .0400 - .0006 * k, 0, 9), Even(10, .0022), Lit(CHERRYBARK, 2.4), t => t < .45 ? 1 : .55, 4), C(-.002 + .006 * Math.Sin(y * 20), y, .008), 1, k * 1.9); }
            for (int k = 0; k < CHERRY.Length; k++) { var b = CHERRY[k]; if (k == 0) continue; m.Stick(new[] { fork, C(fork[0] + (b[0] - fork[0]) * .55, .445 + .05 * (k % 2), fork[2] + (b[2] - fork[2]) * .55), C(b[0], b[1], b[2]) }, new[] { .0270, .0190, .0080 }, CHERRYBARK, t => 1, 6); }
            for (int c = 0; c < CHERRY.Length; c++)
            {
                var b = CHERRY[c]; int seed = 6901 + 20 * c; Orb(m, C(b[0], b[1], b[2]), b[3] * .90, b[4] * .90, b[3] * .90, y => Lit(BLOSSOM, .52 + .17 * (y + 1)), 11, 7); int n = (int)(3200 * b[3] * b[3]);
                for (int k = 0; k < n; k++)
                {
                    double y = 1 - 2 * (k + .5) / n, a = k * 2.39996 + c, r = Math.Sqrt(1 - y * y); var d = C(r * Math.Cos(a), y, r * Math.Sin(a)); double[] at = C(b[0] + d[0] * b[3], b[1] + d[1] * b[4], b[2] + d[2] * b[3]); bool inside = false;
                    for (int o = 0; o < CHERRY.Length && !inside; o++) if (o != c) { var q = CHERRY[o]; double ex = (at[0] - q[0]) / q[3], ey = (at[1] - q[1]) / q[4], ez = (at[2] - q[2]) / q[3]; inside = ex * ex + ey * ey + ez * ez < .80; } if (inside || y < -.80) continue;
                    var way = Sculpt.Unit(C(d[0] + .7 * (Sculpt.Dice(k, seed) - .5), d[1] + .25, d[2] + .7 * (Sculpt.Dice(k, seed + 1) - .5))); double light = (.74 + .20 * (y + 1)) * (.88 + .24 * Sculpt.Dice(k, seed + 2)); light = Math.Min(.97, light * 1.10);
                    if (k % 9 == 4) { Crowns.Blade(m, at, Sculpt.Unit(C(way[0], way[1] + .4, way[2])), Sculpt.Unit(C(-way[2], 1, way[0])), .046, C(.250, .420, .080), light); continue; }
                    Blossomed(m, at, way, .0335 + .0110 * Sculpt.Dice(k, seed + 3), Mix(BLOSSOM, C(1, .800, .850), Sculpt.Dice(k, seed + 4)), light, k * 1.7);
                }
            }
            // petals that have fallen
            for (int k = 0; k < 16; k++) { double a = k * 2.39996, r = .12 + .26 * Math.Sqrt((k + .5) / 16), w = k * 1.3; int f = m.Count; foreach (var (u, v) in new[] { (-1.0, 0.0), (0.0, .7), (1.0, 0.0), (0.0, -.7) }) m.Corner(C(r * Math.Cos(a) + .0100 * (u * Math.Cos(w) - v * Math.Sin(w)), .006 + .002 * u, r * Math.Sin(a) + .0100 * (u * Math.Sin(w) + v * Math.Cos(w))), C(0, 1, 0), C(.980, .720, .780), 1); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
        }
        // five petals with notches, in one fan of ten faces: enough for a flower among two hundred
        static void Blossomed(Sculpt m, double[] at, double[] d, double r, double[] c, double light, double turn)
        {
            var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .95 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(d, side); int o = m.Corner(at, d, Mix(c, C(.700, .080, .200), .55), light * .9);
            for (int k = 0; k < 10; k++) { double w = turn + Math.PI * k / 5, far = k % 2 == 0 ? r : r * .76, high = k % 2 == 0 ? r * .24 : r * .10; var g = C(side[0] * Math.Cos(w) + up[0] * Math.Sin(w), side[1] * Math.Cos(w) + up[1] * Math.Sin(w), side[2] * Math.Cos(w) + up[2] * Math.Sin(w)); m.Corner(C(at[0] + g[0] * far + d[0] * high, at[1] + g[1] * far + d[1] * high, at[2] + g[2] * far + d[2] * high), Sculpt.Unit(C(d[0] - g[0] * .25, d[1] - g[1] * .25, d[2] - g[2] * .25)), c, light * (k % 2 == 0 ? 1.08 : .84)); }
            for (int k = 0; k < 10; k++) m.Face(o, o + 1 + k, o + 1 + (k + 1) % 10);
        }

        // ---- the woodpile (dec_25): logs with their bark on two skids, held by stakes and a rope
        internal static void Woodstack(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) Timber(m, C(.165 * s, .0060, -.2250), C(.165 * s, .0060, .2250), .0130, .0120, 7001 + s, (t, w) => HAZELROD, .06, 7);
            double[,] at = { { .072, -.129 }, { .072, 0 }, { .072, .129 }, { .183, -.064 }, { .183, .066 }, { .293, .002 } };
            for (int k = 0; k < 6; k++) { double r = .0610, slip = .024 * (Sculpt.Dice(k, 7012) - .5); var bark = k % 3 == 0 ? C(.235, .125, .058) : k % 3 == 1 ? C(.300, .190, .105) : C(.190, .105, .055); Timber(m, C(-.262 + slip, at[k, 0], at[k, 1]), C(.262 + slip, at[k, 0], at[k, 1]), r, r * .96, 7021 + 7 * k, (t, w) => bark, .05, 10); }
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Timber(m, C(.165 * a, -.010, .2080 * b), C(.168 * a, .3350, .2280 * b), .0140, .0115, 7071 + a + 3 * b, (t, w) => Lit(HAZELROD, 1.1), .06, 7);
            foreach (int a in new[] { -1, 1 }) { double x = .167 * a; Rope(m, new List<double[]> { C(x, .3080, -.2400), C(x, .3230, -.1500), C(x, .3560, -.0500), C(x, .3580, .0500), C(x, .3230, .1500), C(x, .3080, .2400) }, .0050, NETCORD, 14); foreach (int b in new[] { -1, 1 }) for (int k = 0; k < 2; k++) Ornaments.Put(m, q => q.Stick(Ring(.0150, .0150, 0, 7), Even(8, .0050), NETCORD, t => 1, 4), C(.168 * a, .3010 + .0100 * k, .2262 * b), 1); }
            // bark that came off, on the ground
            for (int k = 0; k < 5; k++) Tooth(m, C(-.200 + .100 * k, .0040, .2500 + .020 * (Sculpt.Dice(k, 7091) - .5)), .0170 - .002 * k % 3, .0030, .0070, Lit(HAZELROD, 1.2 + .1 * k));
        }

        // ---- the pumpkin bed (dec_37); its pumpkins come with Core/PumpkinPatch
        static void Gourdleaf(Sculpt m, double[] at, double turn, double size, double light, double tilt)
        {
            double cs = Math.Cos(turn), sn = Math.Sin(turn); int o = m.Corner(at, C(0, 1, 0), Lit(PATCHLEAF, 1.7), light); const int RIM = 10;
            for (int k = 0; k <= RIM; k++) { double a = -2.5 + 5.0 * k / RIM, l = size * (k % 2 == 1 ? 1 : .68) * (1 - .10 * Math.Abs(k - 5) / 5.0), u = Math.Cos(a) * l, v = Math.Sin(a) * l; m.Corner(C(at[0] + cs * u - sn * v, at[1] + (k % 2 == 1 ? -.004 : .007) - tilt * u, at[2] + sn * u + cs * v), Sculpt.Unit(C(cs * (.35 + .4 * tilt), 1, sn * (.35 + .4 * tilt))), PATCHLEAF, light * (k % 2 == 1 ? 1.30 : .86)); }
            for (int k = 0; k < RIM; k++) m.Face(o, o + 1 + k, o + 2 + k);
        }
        internal static void Gourdbed(Sculpt m)
        {
            Boardframe(m, .360, .310, .080, 7101); var heap = Earthbed(m, .326, .276, .072, .022, 7111); var spots = PumpkinPatch.SPOTS;
            for (int s = 0; s < spots.Length; s++)
            {
                double x = spots[s][0], z = spots[s][1]; int next = (s + 2) % spots.Length; double nx = spots[next][0], nz = spots[next][1];
                // the vine goes on to the next pumpkin but one, a little in waves
                var way = new List<double[]>(); for (int k = 0; k <= 8; k++) { double t = k / 8.0, px = x + (nx - x) * t, pz = z + (nz - z) * t, side = .030 * Math.Sin(t * 9 + s); px += side * (nz - z) / .4; pz -= side * (nx - x) / .4; way.Add(C(px, heap(px, pz) + .006 + .010 * Math.Abs(Math.Sin(t * 7 + s)), pz)); }
                m.Stick(way, Even(9, .0050), C(.130, .340, .070), t => .9 + .2 * t, 4);
                for (int k = 0; k < 7; k++) { double w = k * .8976 + s * 1.3, d = .088 + .022 * Sculpt.Dice(k, 7120 + s), lx = x + Math.Cos(w) * d, lz = z + Math.Sin(w) * d; if (Math.Abs(lx) > .295 || Math.Abs(lz) > .245) continue; double y = heap(lx, lz) + .030 + .034 * Sculpt.Dice(k, 7130 + s); m.Stick(new[] { C(x + Math.Cos(w) * .05, heap(x, z) + .004, z + Math.Sin(w) * .05), C(lx, y, lz) }, new[] { .0036, .0028 }, C(.180, .420, .100), t => 1, 3); Gourdleaf(m, C(lx, y, lz), w + .5 * (Sculpt.Dice(k, 7140 + s) - .5), .046 + .014 * Sculpt.Dice(k, 7150 + s), .86 + .30 * Sculpt.Dice(k, 7160 + s), .25); }
                // a flower and a curl
                { double w = 2.1 + s * 2.2, fx = x + .062 * Math.Cos(w), fz = z + .062 * Math.Sin(w), y = heap(fx, fz) + .052; m.Stick(new[] { C(fx, y - .050, fz), C(fx, y, fz) }, new[] { .0036, .0040 }, C(.180, .420, .100), t => 1, 3); Shrubs.Bloom(m, C(fx, y, fz), Sculpt.Unit(C(.4 * Math.Cos(w), 1, .4 * Math.Sin(w))), .0330, 5, C(.980, .560, .030), C(.900, .360, .010), .70, w); }
                { var curl = new List<double[]>(); double w0 = s * 1.9 + .4; for (int k = 0; k <= 8; k++) { double t = k / 8.0, w = w0 + t * 11, r = .018 * (1 - .6 * t); curl.Add(C(x + .115 * Math.Cos(w0) + r * Math.Cos(w), heap(x, z) + .012 + .046 * t, z + .085 * Math.Sin(w0) + r * Math.Sin(w))); } m.Stick(curl, Even(9, .0020), C(.300, .560, .140), t => 1, 3); }
            }
        }

        // ---- the bed the sunflowers stand in (dec_40): marigolds and leaves at their feet
        internal static void Sunbed(Sculpt m)
        {
            Boardframe(m, .310, .260, .062, 7201); var heap = Earthbed(m, .276, .226, .050, .020, 7211);
            for (int k = 0; k < 70; k++) { double x = .258 * (2 * Sculpt.Dice(k, 7221) - 1), z = .208 * (2 * Sculpt.Dice(k, 7222) - 1), w = Math.Atan2(z, x) + 2.4 * (Sculpt.Dice(k, 7223) - .5), rise = .40 + .7 * Sculpt.Dice(k, 7224); Crowns.Blade(m, C(x, heap(x, z) + .002, z), Sculpt.Unit(C(Math.Cos(w), rise, Math.Sin(w))), Sculpt.Unit(C(-.3 * Math.Cos(w), 1, -.3 * Math.Sin(w))), .050 + .026 * Sculpt.Dice(k, 7225), Mix(BOXLEAF, C(.260, .520, .090), Sculpt.Dice(k, 7226)), .80 + .35 * Sculpt.Dice(k, 7227)); }
            for (int k = 0; k < 18; k++)
            {
                double w = k * 2 * Math.PI / 18, x = .226 * Math.Max(-1, Math.Min(1, 1.35 * Math.Cos(w))), z = .178 * Math.Max(-1, Math.Min(1, 1.35 * Math.Sin(w))), y = heap(x, z) + .034 + .014 * Sculpt.Dice(k, 7231); var g = Sculpt.Unit(C(.5 * Math.Cos(w), 1, .5 * Math.Sin(w))); var c = k % 3 == 0 ? C(.960, .300, .020) : k % 3 == 1 ? C(1, .620, .040) : C(1, .950, .840);
                m.Stick(new[] { C(x, y - .034, z), C(x, y, z) }, Even(2, .0030), C(.180, .400, .100), t => 1, 3); Shrubs.Bloom(m, C(x, y, z), g, .0250 + .005 * Sculpt.Dice(k, 7232), 7, c, C(.620, .230, .010), .22, k);
            }
        }

        // ---- a post of the hammock (dec_44) and the weathervane's (dec_20), whose cock and arrow turn on top of it
        internal static void Slingpost(Sculpt m, double x)
        {
            Timber(m, C(x, -.010, 0), C(x, .5700, 0), .0290, .0240, x > 0 ? 7301 : 7303, (t, w) => Lit(HONEYWOOD, .94 + .10 * t), .04, 8); foreach (double y in new[] { .0900, .5300 }) Ornaments.Put(m, q => Turn(q, new[,] { { .0240, 0 }, { .0315, .0010 }, { .0315, .0250 }, { .0240, .0260 } }, 10, (k, w) => Lit(LAGOON, 1.2)), C(x, y, 0), 1);
            Orb(m, C(x, .5940, 0), .0270, .0270, .0270, y => Lit(GILDING, .92 + .2 * y), 11, 7); for (int k = 0; k < 4; k++) { double w = k * 1.571 + .5; Cobble(m, C(x + .0420 * Math.Cos(w), .0070, .0420 * Math.Sin(w)), .0270, .0180, .0240, C(.40, .37, .32), k + (x > 0 ? 1 : 7)); }
            for (int k = 0; k < 3; k++) Ornaments.Put(m, q => q.Stick(Ring(.0268, .0268, 0, 9), Even(10, .0056), C(.70, .58, .36), t => 1, 4), C(x, .4900 + .0100 * k, 0), 1);
        }
        internal static void Vanepost(Sculpt m)
        {
            double[] iron = Lit(WROUGHT, 1.8); Turn(m, new[,] { { .0420, 0 }, { .0420, .0220 }, { .0260, .0340 }, { .0220, .2000 }, { .0290, .2120 }, { .0220, .2240 }, { .0180, .6200 }, { .0260, .6320 }, { .0180, .6440 }, { .0150, .9100 }, { .0110, .9300 }, { 0, .9320 } }, 10, (k, w) => Lit(iron, k == 4 || k == 7 ? 1.5 : .9 + .15 * Math.Cos(w)));
            for (int k = 0; k < 4; k++)
            {
                double w = k * Math.PI / 2, cs = Math.Cos(w), sn = Math.Sin(w); m.Stick(new[] { C(0, .7800, 0), C(cs * .1500, .7800, sn * .1500) }, new[] { .0085, .0070 }, iron, t => 1, 6); Orb(m, C(cs * .1580, .7800, sn * .1580), .0150, .0150, .0150, y => Lit(GILDING, .92 + .2 * y), 9, 6);
                var scroll = new List<double[]>(); for (int i = 0; i <= 10; i++) { double t = i / 10.0, a = -1.57 + t * 5.4, r = .034 * (1 - .62 * t), u = .052 + r * Math.Cos(a) + .010 * t, y = .7360 + r * Math.Sin(a); scroll.Add(C(cs * u, y, sn * u)); } scroll.Insert(0, C(cs * .016, .6900, sn * .016)); m.Stick(scroll, Even(scroll.Count, .0050), iron, t => 1.1, 4);
            }
            for (int k = 0; k < 6; k++) { double w = k * 1.0472 + .3; Cobble(m, C(.0620 * Math.Cos(w), .0080, .0620 * Math.Sin(w)), .0310, .0220, .0280, Lit(FIELDSTONE, .9 + .05 * k), 7401 + k); } Orb(m, C(0, .9300, 0), .0230, .0230, .0230, y => Lit(GILDING, .92 + .2 * y), 11, 7);
        }
    }
}
