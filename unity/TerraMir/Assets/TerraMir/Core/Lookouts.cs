// Step U1043: the watchtower on braced legs under a roof of shingles, with a spyglass on its rail, a bell and a hoist; and what belongs to a mill and a lighthouse at work: millstone, sacks, hatches,
// a hoist, a life ring, an anchor, portholes. The page's walls, doors and round roofs stay. In the model's own space (y up, the door looks to +z).
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        const int SEASHINGLE = 0x5E958C; static readonly double[] SAILWHITE = { .80, .74, .62 }, RINGRED = { .66, .085, .050 };

        // a roof of four slopes that meet in one point: half = from the middle to the eaves, bend = how much it flares there
        static void Hipped(Sculpt m, double[] mid, double half, double y0, double y1, double bend, int rows, double tile, int rgb, double[] trim, int seed)
        {
            double Way(double t) => y0 + (y1 - y0) * ((1 - bend) * t + bend * t * t); double[] Out(int s) => C(Math.Round(Math.Sin(s * Math.PI / 2)), 0, Math.Round(Math.Cos(s * Math.PI / 2)));
            double[] On(int s, double u, double t, double h) { var o = Out(s); double k = Math.Max(0, Math.Min(1, t)), dy = (y1 - y0) * (1 - bend + 2 * bend * k), l = Math.Sqrt(dy * dy + half * half), d = half * (1 - t) + dy / l * h; return C(mid[0] + o[0] * d + o[2] * u, Way(t) + half / l * h, mid[2] + o[2] * d - o[0] * u); }
            for (int s = 0; s < 4; s++)
            {
                const int CUT = 6; for (int k = 0; k < CUT; k++) { double a = (double)k / CUT, b = (k + 1.0) / CUT; var n = Sculpt.Less(On(s, 0, a, 1), On(s, 0, a, 0)); foreach (int side in new[] { 1, -1 }) { var g = C(n[0] * side, n[1] * side, n[2] * side); double h = side > 0 ? 0 : -.0140; var c = side > 0 ? Workshops.Tint(rgb, .46) : PINEWOOD; int f = m.Corner(On(s, -half * (1 - a), a, h), g, c, side > 0 ? 1 : .8); m.Corner(On(s, half * (1 - a), a, h), g, c, side > 0 ? 1 : .8); m.Corner(On(s, -half * (1 - b), b, h), g, c, side > 0 ? 1 : .8); m.Corner(On(s, half * (1 - b), b, h), g, c, side > 0 ? 1 : .8); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); } }
                for (int r = 0; r < rows; r++) { double w = half * (1 - (r + .4) / rows); int n = Math.Max(1, (int)Math.Round(2 * w / tile)); if (n % 2 != r % 2) n++; int row = r, side = s; Tiles(m, (u, t, h) => On(side, u / w * half * (1 - Math.Min(1, (row + t) / rows)), (row + t) / rows, h), -w, w, 1, n, rgb, Laid.Shake, seed + r * 17 + s * 211); }
                Slat(m, On(s, -half, .012, -.010), On(s, half, .012, -.010), Out(s), .0150, .0110, trim, seed + 900 + s); var hip = new double[7][]; for (int k = 0; k <= 6; k++) { double t = k / 6.0; hip[k] = On(s, half * (1 - t), t, .0100); } m.Stick(hip, new[] { .0200, .0195, .0190, .0185, .0180, .0175, .0170 }, Workshops.Tint(rgb, .80), t => .95, 6);
            }
        }

        // the watchtower but for its footing of stone, the ladder and the flag
        internal static bool Watchtower(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12 || q.Lo[1] < .45) return false; if (q.Half(0) < .6 || q.Lo[1] < 2) return true; double[] Side(int s, double a, double y, double d) { double ox = Math.Round(Math.Sin(s * Math.PI / 2)), oz = Math.Round(Math.Cos(s * Math.PI / 2)); return C(ox * d + oz * a, y, oz * d - ox * a); } double[] Face(int s) => Side(s, 0, 0, 1);
            // four legs that stand a little apart, on stones, braced crosswise
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { Slat(m, C(a * .428, .500, b * .428), C(a * .392, 1.600, b * .392), C(0, 0, b), .0420, .0420, OAKEN, 5601 + a + b * 3); Beam(m, C(a * .428, .516, b * .428), C(.0720, .0200, .0720), FIELDSTONE, 5611 + a + b * 3, 1, .4); }
            for (int s = 0; s < 4; s++) { Slat(m, Side(s, -.415, .590, .455), Side(s, .385, 1.500, .424), Face(s), .0210, .0130, PINEWOOD, 5620 + s); Slat(m, Side(s, .415, .590, .478), Side(s, -.385, 1.500, .447), Face(s), .0210, .0130, PINEWOOD, 5630 + s); }
            // the platform: two sleepers, joists across them, a floor of boards
            foreach (int a in new[] { -1, 1 }) Beam(m, C(0, 1.5500, a * .392), C(.5650, .0290, .0330), OAKEN, 5640 + a, 2, .3); for (int k = 0; k < 6; k++) Beam(m, C(-.500 + .200 * k, 1.6040, 0), C(.0230, .0260, .5850), Lit(OAKEN, .95 + .12 * Sculpt.Dice(k, 5645)), 5645 + k, 2, .3); for (int k = 0; k < 10; k++) Beam(m, C(0, 1.6440, -.5220 + .1160 * k), C(.5850 + .012 * Sculpt.Dice(k, 5651), .0160, .0555), Lit(PINEWOOD, .86 + .26 * Sculpt.Dice(k, 5652)), 5652 + k, 2, .4);
            // the posts of the roof, the rail between them, open where the ladder comes up
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Beam(m, C(a * .520, 1.9550, b * .520), C(.0290, .3050, .0290), OAKEN, 5670 + a + b * 3, 1, .3);
            for (int s = 0; s < 4; s++)
            {
                var bays = s == 0 ? new[] { C(-.500, -.180, 0), C(-.180, .140, 0) } : new[] { C(-.500, 0, 0), C(0, .500, 0) };
                foreach (var e in bays)
                {
                    int id = 5700 + s * 20 + (int)(e[0] * 10); Slat(m, Side(s, e[0], 1.9200, .5250), Side(s, e[1], 1.9200, .5250), Face(s), .0200, .0240, OAKEN, id); Slat(m, Side(s, e[0], 1.7050, .5250), Side(s, e[1], 1.7050, .5250), Face(s), .0130, .0130, OAKEN, id + 1); Slat(m, Side(s, e[1], 1.6600, .5250), Side(s, e[1], 1.9200, .5250), Face(s), .0190, .0180, OAKEN, id + 2);
                    Slat(m, Side(s, e[0] + .012, 1.7120, .5330), Side(s, e[1] - .012, 1.9080, .5330), Face(s), .0110, .0060, PINEWOOD, id + 3); Slat(m, Side(s, e[1] - .012, 1.7120, .5190), Side(s, e[0] + .012, 1.9080, .5190), Face(s), .0110, .0060, PINEWOOD, id + 4);
                }
                if (s == 0) Slat(m, C(.462, 1.6600, .5250), C(.462, 1.9200, .5250), C(0, 0, 1), .0190, .0180, OAKEN, 5698);
                // the beams under the roof with their braces
                Slat(m, Side(s, -.585, 2.2360, .5200), Side(s, .585, 2.2360, .5200), Face(s), .0260, .0240, OAKEN, 5780 + s); foreach (int a in new[] { -1, 1 }) Slat(m, Side(s, a * .505, 2.0700, .5200), Side(s, a * .330, 2.2200, .5200), Face(s), .0130, .0120, OAKEN, 5790 + s * 2 + a);
            }
            for (int k = 0; k < 8; k++) Beam(m, C(0, 2.2650, -.4550 + .1300 * k), C(.5150, .0050, .0630), Lit(PINEWOOD, .80 + .2 * Sculpt.Dice(k, 5799)), 5800 + k, 2, .4); Beam(m, C(0, 2.2480, .3000), C(.5200, .0150, .0180), OAKEN, 5809, 2, .3);
            Hipped(m, C(0, 0, 0), .705, 2.245, 2.760, .20, 8, .105, SEASHINGLE, OAKEN, 5820); Turn(m, new[,] { { .0560, 2.7200 }, { .0580, 2.7350 }, { .0300, 2.7600 }, { .0220, 2.7750 }, { .0330, 2.7950 }, { .0330, 2.8100 }, { .0150, 2.8300 }, { .0130, 2.8400 } }, 12, (k, w) => OAKEN); m.Stick(new[] { C(0, 2.820, 0), C(0, 3.200, 0) }, new[] { .0125, .0100 }, SAILWHITE, t => 1, 7); Orb(m, C(0, 3.210, 0), .0210, .0210, .0210, y => LEAFGOLD, 10, 7);
            // a spyglass on the rail that looks far out, a bell under the eaves
            { double[] a = C(-.215, 2.010, .415), b = C(-.295, 2.060, .715), d = Sculpt.Less(b, a); double[] L(double t) => Plus(a, d, t); m.Stick(new[] { C(-.255, 1.935, .525), C(-.250, 2.020, .545) }, new[] { .0140, .0090 }, WROUGHT, t => 1.2, 7); Orb(m, C(-.250, 2.022, .545), .0200, .0200, .0200, y => LEAFGOLD, 9, 6); m.Stick(new[] { L(0), L(.04), L(.045), L(.36), L(.365), L(.40), L(.405), L(.70), L(.705), L(.74), L(.745), L(.96), L(.965), L(1.03) }, new[] { .0240, .0240, .0170, .0170, .0250, .0250, .0215, .0215, .0300, .0300, .0265, .0265, .0350, .0350 }, LEAFGOLD, t => t > .40 && t < .70 ? .62 : 1.05, 12); }
            Ornaments.Put(m, e => { Turn(e, new[,] { { .0480, .0040 }, { .0620, 0 }, { .0600, .0140 }, { .0450, .0380 }, { .0380, .0760 }, { .0230, .0960 }, { 0, .1000 } }, 16, (k, w) => Lit(LEAFGOLD, k == 3 ? .9 : 1.05)); Orb(e, C(0, -.0020, 0), .0140, .0140, .0140, y => WROUGHT, 8, 5); e.Stick(new[] { C(0, .095, 0), C(0, .125, 0) }, new[] { .0080, .0080 }, WROUGHT, t => 1.2, 6); e.Stick(new[] { C(0, 0, 0), C(-.010, -.080, .004), C(.004, -.170, 0) }, new[] { .0036, .0036, .0060 }, HEMPEN, t => 1, 5); }, C(.5200, 2.0900, 0), 1.05);
            // the hoist: a beam that stands out, a wheel, a rope with a basket of bread for the watch
            Slat(m, C(-.440, 2.190, .180), C(-.880, 2.190, .180), C(0, 1, 0), .0170, .0190, OAKEN, 5840); Slat(m, C(-.545, 2.030, .180), C(-.730, 2.180, .180), C(0, 0, 1), .0110, .0120, OAKEN, 5841); Posed(m, C(-.8300, 2.1350, .1800), C(0, 0, 1), C(0, 1, 0), e => Turn(e, new[,] { { 0, -.0110 }, { .0350, -.0110 }, { .0350, -.0060 }, { .0270, 0 }, { .0350, .0060 }, { .0350, .0110 }, { 0, .0110 } }, 16, (k, w) => PINEWOOD));
            m.Stick(new[] { C(-.8600, 2.1350, .1800), C(-.8600, 1.250, .1800) }, new[] { .0045, .0045 }, HEMPEN, t => 1, 5); m.Stick(new[] { C(-.8000, 2.1350, .1800), C(-.560, 1.940, .1800) }, new[] { .0040, .0040 }, HEMPEN, t => .95, 5);
            Ornaments.Put(m, e => { Turn(e, new[,] { { 0, 0 }, { .0600, 0 }, { .0740, .0300 }, { .0820, .0750 }, { .0880, .0800 }, { .0880, .0920 }, { .0780, .0920 }, { .0740, .0700 }, { 0, .0640 } }, 20, (k, w) => Lit(STRAWGOLD, (k + (int)Math.Round(w * 20 / 6.2832)) % 2 == 0 ? .78 : .60)); var hoop = new double[9][]; for (int k = 0; k <= 8; k++) { double w = Math.PI * k / 8; hoop[k] = C(Math.Cos(w) * .080, .086 + Math.Sin(w) * .095, 0); } e.Stick(hoop, Even(9, .0060), STRAWGOLD, t => .7, 5); Orb(e, C(-.022, .086, .010), .040, .028, .030, y => BAKED, 10, 7); Orb(e, C(.030, .088, -.012), .034, .027, .030, y => Lit(BAKED, 1.15), 10, 7); }, C(-.8600, 1.0700, .1800), 1);
            // the foot: steps to the door, ivy at a corner, a barrel
            Beam(m, C(0, .000, .610), C(.150, .0420, .0800), Lit(FIELDSTONE, 1.1), 5850, 1, .4); Monuments.Ivy(m, C(-.508, .040, .330), C(-.508, .460, .250), C(-1, 0, 0), .240, 30, 5851); Monuments.Ivy(m, C(-.420, .040, .548), C(-.400, .330, .508), C(0, 0, 1), .150, 18, 5852); Ornaments.Put(m, e => RainBarrel(e), C(.690, 0, .250), 1.1); return true;
        }

        // a hatch with two boards' width of door in a wall; at: its middle on the wall, n: outwards, w and h: half of it
        static void Hatchway(Sculpt m, double[] at, double[] n, double w, double h, int seed) => Posed(m, at, n, C(0, 1, 0), q =>
        {
            foreach (int s in new[] { -1, 1 }) { Beam(q, C(s * (w + .010), .0080, 0), C(.0160, .0200, h + .024), OAKEN, seed + s, 2, .3); Beam(q, C(0, .0100, s * (h + .012)), C(w + .034, .0240, .0160), OAKEN, seed + 3 + s, 2, .3); } for (int k = 0; k < 3; k++) Beam(q, C((k - 1) * w * .667, .0080, 0), C(w * .327, .0090, h), Lit(PINEWOOD, .88 + .24 * Sculpt.Dice(k, seed)), seed + 6 + k, 2, .3);
            foreach (int s in new[] { -1, 1 }) Beam(q, C(-w * .22, .0190, s * h * .55), C(w * .72, .0030, .0080), WROUGHT, seed + 10 + s, 1, .3); q.Stick(Circle(C(w * .62, .0220, 0), .0130, 8), Even(9, .0030), WROUGHT, t => 1.4, 4);
        });

        // what a mill needs: stands round the page's tower, under its roof
        internal static void Millstead(Sculpt m)
        {
            double Wall(double y) => .951 * (.62 - .16 * y / 1.25); double[] Way(double deg) => C(Math.Sin(deg * Math.PI / 180), 0, Math.Cos(deg * Math.PI / 180)); double[] At(double deg, double y, double r) { var n = Way(deg); return C(n[0] * r, y, n[2] * r); } double[] Lean(double deg) { var n = Way(deg); return Sculpt.Unit(C(n[0], .128, n[2])); }
            for (int k = 0; k < 20; k++) { double w = 9 + 18 * k; Slat(m, At(w, 1.2180, .4300), At(w, 1.2260, .5800), C(0, 1, 0), .0160, .0150, OAKEN, 5900 + k); } var hoop = Circle(C(0, 1.1950, 0), Wall(1.195) + .010, 40); m.Stick(hoop, Even(41, .0170), OAKEN, t => 1, 6);
            Hatchway(m, At(90, .690, Wall(.69)), Lean(90), .062, .085, 5930); Hatchway(m, At(-90, .860, Wall(.86)), Lean(-90), .052, .066, 5950); Hatchway(m, At(180, .640, Wall(.64)), Lean(180), .062, .085, 5970);
            // the hoist over the right hatch lifts a sack
            Slat(m, At(90, 1.1450, .380), At(90, 1.1450, .840), C(0, 1, 0), .0190, .0200, OAKEN, 5990); Slat(m, At(90, 1.0000, .455), At(90, 1.1300, .640), C(0, 0, 1), .0120, .0130, OAKEN, 5991); Posed(m, C(.7900, 1.0960, 0), C(0, 0, 1), C(0, 1, 0), e => Turn(e, new[,] { { 0, -.0110 }, { .0330, -.0110 }, { .0330, -.0060 }, { .0250, 0 }, { .0330, .0060 }, { .0330, .0110 }, { 0, .0110 } }, 16, (k, w) => PINEWOOD)); m.Stick(new[] { C(.8180, 1.0960, 0), C(.8180, .800, 0) }, new[] { .0048, .0048 }, HEMPEN, t => 1, 5); m.Stick(new[] { C(.7620, 1.0960, 0), C(.560, .800, .020) }, new[] { .0042, .0042 }, HEMPEN, t => .95, 5); Sack(m, C(.8180, .5600, 0), .0850, .2500, .4, LINEN);
            Sack(m, At(56, 0, .770), .0950, .2300, 1.7, LINEN); Sack(m, At(74, 0, .800), .0900, .2200, 4.4, Lit(LINEN, .92)); Sack(m, At(39, 0, .760), .0830, .1950, 2.9, Lit(LINEN, 1.05));
            // a worn millstone leans at the wall
            { var n = Way(-47); var up = Sculpt.Unit(C(n[0], .30, n[2])); Posed(m, At(-47, .158, .690), up, C(0, 1, 0), e => { Turn(e, new[,] { { 0, -.0240 }, { .1560, -.0240 }, { .1640, -.0150 }, { .1640, .0150 }, { .1560, .0240 }, { .0380, .0240 }, { .0360, .0040 }, { 0, .0040 } }, 26, (k, w) => k > 5 ? Lit(MILLSTONE, .45) : Lit(MILLSTONE, 1.05)); for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * (k + .3) / 8; e.Stick(new[] { C(Math.Cos(w) * .046, .0235, Math.Sin(w) * .046), C(Math.Cos(w + .30) * .100, .0240, Math.Sin(w + .30) * .100), C(Math.Cos(w + .42) * .150, .0235, Math.Sin(w + .42) * .150) }, new[] { .0036, .0046, .0036 }, MILLSTONE, t => .55, 4); } }); }
            foreach (double s in new[] { -140.0, -118.0 }) { double[] G(double y, double w) => At(s + w, y, Wall(Math.Max(.16, y)) + (y < .16 ? .045 : .008)); var stem = new[] { G(.06, 0), G(.24, 5), G(.46, -3), G(.70, 4), G(s < -130 ? 1.02 : .86, -2) }; m.Stick(stem, new[] { .0125, .0110, .0090, .0065, .0030 }, OAKEN, t => .9, 5); for (int k = 0; k + 1 < stem.Length; k++) Monuments.Ivy(m, stem[k], stem[k + 1], Way(s), .230 - .030 * k, 18 - 2 * k, (int)(6010 + s + k)); }
        }

        // what belongs to a lighthouse: steps up to its door, consoles under the gallery, portholes, a life ring, an anchor, a coil of rope
        internal static void Beaconry(Sculpt m)
        {
            double Wall(double y) => .951 * (.44 - .14 * (y - .2) / 1.5); double[] Way(double deg) => C(Math.Sin(deg * Math.PI / 180), 0, Math.Cos(deg * Math.PI / 180)); double[] At(double deg, double y, double r) { var n = Way(deg); return C(n[0] * r, y, n[2] * r); } double[] Lean(double deg) { var n = Way(deg); return Sculpt.Unit(C(n[0], .090, n[2])); }
            Beam(m, C(0, .0800, .570), C(.1350, .1100, .0800), Lit(FIELDSTONE, 1.35), 6101, 1, .35); Beam(m, C(0, .0300, .700), C(.1600, .0650, .0650), Lit(FIELDSTONE, 1.28), 6102, 1, .35);
            for (int k = 0; k < 14; k++) { double w = 360.0 / 14 * (k + .5); Slat(m, At(w, 1.5700, Wall(1.57) - .004), At(w, 1.6880, .4000), Sculpt.Unit(C(Way(w)[0], -.9, Way(w)[2])), .0130, .0110, SAILWHITE, 6110 + k); Slat(m, At(w, 1.6880, .270), At(w, 1.6880, .418), C(0, 1, 0), .0130, .0110, SAILWHITE, 6130 + k); }
            foreach (double y in new[] { .700, 1.000 }) m.Stick(Circle(C(0, y, 0), .951 * (y < .8 ? .405 : .375) + .003, 40), Even(41, .0110), SAILWHITE, t => 1.05, 6);
            foreach (var e in new[] { C(115, 1.300, .058), C(-115, .850, .064), C(180, 1.120, .058), C(-60, 1.440, .050), C(88, .480, .058) }) Posed(m, At(e[0], e[1], Wall(e[1]) + (e[1] > .7 && e[1] < 1 ? .012 : 0)), Lean(e[0]), C(0, 1, 0), q => { double r = e[2]; Turn(q, new[,] { { r * 1.20, -.0200 }, { r * 1.20, .0120 }, { r * 1.08, .0200 }, { r * .86, .0190 }, { r * .80, .0060 }, { 0, .0100 } }, 22, (k, w) => k < 5 ? LEAFGOLD : C(.060, .185, .260)); for (int k = 0; k < 6; k++) { double w = Math.PI * k / 3; Orb(q, C(Math.Cos(w) * r * 1.02, .0200, Math.Sin(w) * r * 1.02), .0055, .0040, .0055, y => Lit(LEAFGOLD, .8), 6, 4); } });
            // the life ring on its peg beside the door
            Posed(m, At(36, .560, Wall(.56) + .020), Lean(36), C(0, 1, 0), q => { for (int k = 0; k < 8; k++) { var arc = new double[5][]; for (int i = 0; i < 5; i++) { double w = 2 * Math.PI * (k + i / 4.0 + .25) / 8; arc[i] = C(Math.Cos(w) * .0780, 0, Math.Sin(w) * .0780); } q.Stick(arc, Even(5, k % 2 == 0 ? .0235 : .0245), k % 2 == 0 ? SAILWHITE : RINGRED, t => 1.05, 9); } q.Stick(new[] { C(0, -.020, .108), C(0, .018, .112) }, new[] { .0080, .0095 }, OAKEN, t => 1, 6); });
            // an anchor from an old ship leans there, rope lies beside it
            { var n = Way(-44); double[] G(double x, double h, double o) { double r = .640 + o - h * .52; return C(n[0] * r + n[2] * x, h, n[2] * r - n[0] * x); } var iron = Lit(WROUGHT, 1.35); m.Stick(new[] { G(0, .050, .06), G(0, .480, .06) }, new[] { .0210, .0160 }, iron, t => 1, 8); m.Stick(new[] { G(-.120, .420, .062), G(.120, .420, .062) }, new[] { .0140, .0140 }, OAKEN, t => 1, 7); var arm = new double[9][]; for (int k = 0; k <= 8; k++) { double w = Math.PI * (k / 8.0 - .5); arm[k] = G(Math.Sin(w) * .165, .200 - Math.Cos(w) * .150, .06); } m.Stick(arm, new[] { .0060, .0130, .0165, .0195, .0210, .0195, .0165, .0130, .0060 }, iron, t => 1, 7);
              foreach (int s in new[] { -1, 1 }) m.Stick(new[] { G(s * .120, .150, .06), G(s * .172, .222, .06) }, new[] { .0320, .0040 }, iron, t => 1.1, 4); var eye = new double[11][]; for (int k = 0; k <= 10; k++) { double w = 2 * Math.PI * k / 10; eye[k] = G(Math.Cos(w) * .034, .512 + Math.Sin(w) * .034, .06); } m.Stick(eye, Even(11, .0070), iron, t => 1.1, 5); }
            { var o = At(-24, 0, .800); var coil = new double[73][]; for (int k = 0; k <= 72; k++) { double w = 2 * Math.PI * k / 24; coil[k] = C(o[0] + Math.Cos(w) * (.082 - .003 * (k / 24)), .012 + .021 * k / 24, o[2] + Math.Sin(w) * (.082 - .003 * (k / 24))); } Rope(m, coil, .0125, HEMPEN, 40); }
        }
    }
}
