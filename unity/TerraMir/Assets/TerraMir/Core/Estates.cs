// Step U1047: the old manor as it is restored. The page had plain cylinders under a white block, roofs of four flat sides and two red boxes for chimneys. Its walls, windows, steps, trees and flower bed stay;
// here it gets fluted columns under a pediment with a sun, roofs laid tile by tile, corner stones, teeth under the cornice, chimneys of bricks, a fan of glass over the door, an urn in the bed, balustrades
// beside the gate and a lantern in the portico that burns in the evening. In the model's own space (y up, the door looks to +z).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int MANORTILE = 0x5D8C6C; const int MANORWALL = 0xF0DCA8;

        // a plain block with twelve triangles, for what stands in long rows
        static void Tooth(Sculpt m, double[] o, double hx, double hy, double hz, double[] c)
        {
            int from = m.Count; for (int a = 0; a < 3; a++) for (int s = -1; s <= 1; s += 2) { var h = C(hx, hy, hz); int u = (a + 1) % 3, v = (a + 2) % 3, f = m.Count; var n = new double[3]; n[a] = s; for (int k = 0; k < 4; k++) { var p = new[] { o[0], o[1], o[2] }; p[a] += s * h[a]; p[u] += (k == 1 || k == 2 ? 1 : -1) * h[u]; p[v] += (k > 1 ? 1 : -1) * h[v]; m.Corner(p, n, c, a == 1 ? s > 0 ? 1.06 : .66 : .96); } m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
            Planks.Box(m, from, o, C(hx, hy, hz), c);      // step U1141
        }
        // a gable of plaster between the wall's top and the roof, with a round window in it (r: how large; 0: none)
        static void Plastered(Sculpt m, Roofing r, int end, double foot, int rgb, double window, int seed)
        {
            double u = end < 0 ? r.U0 : r.U1, half = r.Wide; var n = r.Way(end, 0, 0); int f = m.Count; const int CUT = 12; for (int k = 0; k <= CUT; k++) { double v = -half + 2 * half * k / CUT; m.Corner(r.P(u, foot, v), n, Workshops.Tint(rgb, .98)); m.Corner(r.P(u, Math.Max(foot, r.Y(v) - .006), v), n, Workshops.Tint(rgb, .86)); } for (int k = 0; k < CUT; k++) { int o = f + k * 2; m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); }
            if (window <= 0) return; double y = foot + (r.Top - foot) * .40; var at = r.P(u, y, 0); Posed(m, at, n, C(0, 1, 0), q => { Turn(q, new[,] { { window * 1.34, -.010 }, { window * 1.34, .009 }, { window * 1.20, .016 }, { window, .012 }, { window * .96, .003 } }, 18, (k, w) => MARBLE); foreach (bool up in new[] { true, false }) Beam(q, C(0, .0060, 0), up ? C(.0045, .0035, window) : C(window, .0035, .0045), MARBLE, seed, 1, .3); }); var side = r.Way(0, 0, 1); var disc = new double[16][]; for (int k = 0; k < 16; k++) { double w = 2 * Math.PI * k / 16; disc[k] = C(at[0] + n[0] * .0025 + side[0] * Math.Cos(w) * window, y + Math.Sin(w) * window, at[2] + n[2] * .0025 + side[2] * Math.Cos(w) * window); } Inlay(m, n, C(.10, .27, .36), 1, disc);
        }
        // a chimney of bricks with a head of stone and a pot
        static void Chimney(Sculpt m, double x, double z, double half, double low, double top, int seed) { Walled(m, C(x - half, low, z - half), C(x + half, top, z + half), (int)Math.Round((top - low) / .060), .1000, BRICKWORK, seed, .0040); Beam(m, C(x, top + .012, z), C(half * 1.24, .0130, half * 1.24), Lit(MARBLE, .92), seed + 1, 1, .3); Ornaments.Put(m, q => Turn(q, new[,] { { half * .62, .024 }, { half * .56, .034 }, { half * .46, .088 }, { half * .60, .096 }, { half * .60, .106 }, { half * .40, .106 }, { half * .36, .060 }, { 0, .050 } }, 12, (k, w) => k > 5 ? CHARRED : Lit(BAKED, k > 2 ? 1.1 : .95)), C(x, top, z), 1); }

        internal static bool Manorhouse(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), y = q.Mid(1); int side = Math.Sign(x); bool At(double ax, double ay, double az, double e = .03) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            // the great roof, and what is on the walls under it: teeth below the cornice, stones at the corners
            if (q.Faces == 12 && At(0, 1.365, -.85))
            {
                var r = new Roofing { AlongX = true, U0 = -1.300, U1 = 1.300, Mid = -.850, Wide = .630, Over = .072, End = .078, Eave = 1.106, Top = 1.616, Rgb = MANORTILE, Bend = .14 }; Roofed(m, r, Laid.Beaver, 7, .136, MARBLE, 7401); foreach (int s in new[] { -1, 1 }) Plastered(m, r, s, 1.098, MANORWALL, .064, 7410 + s);
                for (int k = 0; k < 25; k++) foreach (int s in new[] { -1, 1 }) if (s < 0 || Math.Abs(k - 12) > 5) Tooth(m, C((k - 12) * .1055, 1.018, -.850 + s * .648), .0170, .0200, .0200, MARBLE); for (int k = 0; k < 12; k++) foreach (int s in new[] { -1, 1 }) Tooth(m, C(s * 1.318, 1.018, -.850 + (k - 5.5) * .1055), .0200, .0200, .0170, MARBLE);
                foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 7; k++) { bool wide = k % 2 == 0; double hx = wide ? .0620 : .0400, hz = wide ? .0400 : .0620; Tooth(m, C(s * (1.311 - hx), .2380 + .1160 * k, -.850 + e * (.641 - hz)), hx, .0545, hz, HEWNSTONES[(k + s + 1) % 4]); }
                Ornaments.Put(m, WatchLamp, C(0, 1.0340, .0500), 1.55, .4); return true;
            }
            if (q.Faces == 12 && At(0, 1.785, -.60)) { var r = new Roofing { AlongX = true, U0 = -.430, U1 = .430, Mid = -.600, Wide = .300, Over = .058, End = .058, Eave = 1.650, Top = 1.916, Rgb = MANORTILE, Bend = .14 }; Roofed(m, r, Laid.Beaver, 4, .122, MARBLE, 7441); foreach (int s in new[] { -1, 1 }) Plastered(m, r, s, 1.642, MANORWALL, 0, 7445); return true; }
            if (q.Faces == 12 && At(side * 1.5, .775, .78)) { var r = new Roofing { AlongX = false, U0 = .350, U1 = 1.210, Mid = side * 1.500, Wide = .360, Over = .070, End = .044, Eave = .612, Top = .936, Rgb = MANORTILE, Bend = .14 }; Roofed(m, r, Laid.Beaver, 5, .118, MARBLE, 7451 + side); foreach (int s in new[] { -1, 1 }) Plastered(m, r, s, .604, MANORWALL, s > 0 ? .046 : 0, 7455 + side); Tooth(m, C(side * 1.5, .0360, .780), .3720, .0560, .4420, HEWNSTONES[1]); return true; }
            if (q.Faces == 12 && q.Half(0) < .08 && At(side * .88, 1.5, -1.0)) { Chimney(m, x, z, .0660, 1.360, 1.650, 7461 + side); return true; }

            // the portico: beams, a roof with a pediment, a sun between two branches, the columns
            if (q.Faces == 12 && At(0, 1.09, .03)) { Beam(m, C(0, 1.068, .030), C(.6420, .0290, .2560), MARBLE, 7471, 1, .15); Beam(m, C(0, 1.120, .030), C(.6560, .0230, .2680), Lit(MARBLE, 1.05), 7472, 1, .2); for (int k = 0; k < 15; k++) Tooth(m, C((k - 7) * .0880, 1.106, .3040), .0170, .0110, .0090, MARBLE); return true; }
            if (q.Faces == 12 && At(0, 1.29, .03))
            {
                var r = new Roofing { AlongX = false, U0 = -.262, U1 = .284, Mid = 0, Wide = .640, Over = .050, End = .040, Eave = 1.146, Top = 1.446, Rgb = MANORTILE, Bend = .06 }; Roofed(m, r, Laid.Beaver, 7, .122, MARBLE, 7481); foreach (int s in new[] { -1, 1 }) Plastered(m, r, s, 1.140, 0xF6EFDC, 0, 7485); foreach (int e in new[] { -1, 1 }) Slat(m, C(e * .640, 1.166, .294), C(0, 1.412, .294), C(0, 0, 1), .0120, .0110, MARBLE, 7486 + e); Slat(m, C(-.640, 1.152, .294), C(.640, 1.152, .294), C(0, 0, 1), .0120, .0110, MARBLE, 7488);
                Posed(m, C(0, 1.258, .2850), C(0, 0, 1), C(0, 1, 0), b => { Turn(b, new[,] { { .0540, 0 }, { .0540, .0100 }, { .0470, .0160 }, { .0250, .0210 }, { 0, .0225 } }, 20, (k, w) => Lit(LEAFGOLD, k == 1 ? .85 : 1.08)); });
                for (int k = 0; k < 16; k++) { double w = 2 * Math.PI * k / 16, l = k % 2 == 0 ? .0980 : .0800; var d = C(Math.Sin(w), Math.Cos(w), 0); m.Stick(new[] { C(d[0] * .0560, 1.258 + d[1] * .0560, .2900), C(d[0] * l, 1.258 + d[1] * l, .2880) }, new[] { .0085, .0014 }, LEAFGOLD, t => 1, 5); } foreach (int s in new[] { -1, 1 }) Fernleaf(m, C(s * .150, 1.196, .2880), s, .400, LEAFGOLD); return true;
            }
            if (q.Faces == 32 && q.Half(1) > .4) { Fluted(m, x, z, .180, 1.040, .0520, MARBLE, 7490 + (int)(x * 20), 16); return true; }
            // the door's fan of glass; the door itself is of Core/Joinery
            if (q.Faces == 12 && At(0, .43, -.205))
            {
                const double Y = .7300, Z = -.2140, R = .1350; var pane = new double[13][]; for (int k = 0; k <= 12; k++) pane[k] = C(-R * Math.Cos(Math.PI * k / 12), Y + R * Math.Sin(Math.PI * k / 12), Z); Inlay(m, C(0, 0, 1), C(.10, .27, .36), 1, pane); var arch = new double[15][]; arch[0] = C(-R - .008, Y - .020, Z + .004); arch[14] = C(R + .008, Y - .020, Z + .004); for (int k = 0; k <= 12; k++) arch[k + 1] = C(-(R + .008) * Math.Cos(Math.PI * k / 12), Y + (R + .008) * Math.Sin(Math.PI * k / 12), Z + .004); m.Stick(arch, Even(15, .0140), MARBLE, t => 1, 6);
                for (int k = 1; k < 6; k++) { double w = Math.PI * k / 6; m.Stick(new[] { C(-.030 * Math.Cos(w), Y + .030 * Math.Sin(w), Z + .002), C(-R * Math.Cos(w), Y + R * Math.Sin(w), Z + .002) }, Even(2, .0042), MARBLE, t => 1, 4); } Beam(m, C(0, Y + R + .012, Z + .006), C(.0220, .0300, .0190), Lit(MARBLE, 1.05), 7495, 1, .3); return false;
            }

            // an urn in the middle of the flower bed
            if (q.Faces == 32 && At(0, .18, 1.12))
            {
                Beam(m, C(0, .1050, 1.120), C(.0740, .0550, .0740), MARBLE, 7501, 1, .2); Ornaments.Put(m, b => Turn(b, new[,] { { .0560, .158 }, { .0560, .170 }, { .0300, .182 }, { .0220, .206 }, { .0320, .222 }, { .0700, .262 }, { .0880, .310 }, { .0900, .328 }, { .1040, .336 }, { .1040, .346 }, { .0900, .350 }, { .0740, .336 }, { 0, .334 } }, 22, (k, w) => k > 10 ? C(.10, .055, .028) : Lit(MARBLE, k > 3 && k < 7 ? .90 + .16 * Math.Abs(Math.Cos(w * 5.5)) : 1.03)), C(0, 0, 1.12), 1);
                foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * .0560, .250, 1.12), C(s * .1040, .262, 1.12), C(s * .1160, .300, 1.12), C(s * .0940, .324, 1.12) }, new[] { .0070, .0066, .0066, .0070 }, MARBLE, t => 1, 6); Crowns.Clump(m, C(0, .372, 1.12), C(.0980, .0560, .0980), IVYGREEN, 7502); for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * k / 8, d = k % 2 == 0 ? .076 : .040; Shrubs.Bloom(m, C(Math.Sin(w) * d, .404 + (k % 2 == 0 ? 0 : .026), 1.12 + Math.Cos(w) * d), Sculpt.Unit(C(Math.Sin(w) * .7, .8, Math.Cos(w) * .7)), .0360, 5, k % 3 == 0 ? CORALINK : k % 3 == 1 ? ROSECREAM : ROSEPINK, LEAFGOLD, .5, w); }
                return true;
            }
            if (q.Faces == 80 && At(0, .34, 1.12)) return true;
            // the gate: posts with a head, balustrades beside them
            if (q.Faces == 12 && At(side * .55, .23, 1.85)) { Beam(m, C(x, .0350, z), C(.0880, .0450, .0880), HEWNSTONES[1], 7511, 1, .10); Beam(m, C(x, .2500, z), C(.0660, .1800, .0660), HEWNSTONES[2], 7512, 1, .06); Beam(m, C(x, .4420, z), C(.0860, .0160, .0860), MARBLE, 7513, 1, .3); return true; }
            if (q.Faces == 12 && At(side * .98, .11, 1.86))
            {
                Beam(m, C(x, .0280, z), C(.3400, .0360, .0330), HEWNSTONES[1], 7521, 1, .10); Beam(m, C(x, .2160, z), C(.3400, .0150, .0300), MARBLE, 7522, 1, .3); for (int k = 0; k < 8; k++) { double at = x + (k - 3.5) * .0800; Ornaments.Put(m, b => Turn(b, new[,] { { .0190, .064 }, { .0110, .082 }, { .0215, .112 }, { .0100, .160 }, { .0190, .202 } }, 7, (i, w) => Lit(MARBLE, .98)), C(at, 0, z), 1); } return true;
            }
            return false;
        }
    }
}
