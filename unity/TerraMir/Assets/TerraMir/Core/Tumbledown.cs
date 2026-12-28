// Step U1057: the ruins a new settlement finds: the mill on the hill, the lighthouse, the house in the old garden and the observatory. They were rings of square blocks and walls of plain boxes.
// Each is now what is left of the building that will stand there again: rough stones in bond with a broken crown, moss and ivy, snapped beams, and one thing by which it is known, a torn sail and a
// millstone, a fallen lantern, a telescope in the grass. The page's bushes and the pavilion's floor stay (Core/Crowns makes them leafy). Looks only: where they stand and what they cost is reckoned elsewhere.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Tumbledown
    {
        public static readonly string[] TYPES = { "mill", "light", "garden", "obs", "tower", "pavil", "oldq", "fort", "manor", "lodge", "terem", "birdst", "apiary" };
        public static bool Has(BuildingMesh b) => b.Ruin && Array.IndexOf(TYPES, b.Type) >= 0;

        // what stays the page's: the bushes (not what the birds left on the island), the floors of the pavilion, the fort, the terem and the bird station, a sapling, the apiary's tree, the manor's path with its round bed and its two trees
        static bool Stays(string type, Sculpt.Part q) => q.Faces == 80 && (type != "birdst" && type != "apiary" || q.Half(1) > .040) || type == "birdst" && q.Faces == 12 && q.Half(0) > 1.9 || type == "terem" && (q.Faces == 20 || q.Faces == 12 && q.Half(0) > 1.9) || type == "apiary" && q.Faces == 28 || type == "pavil" && q.Faces == 32 || type == "fort" && q.Faces == 12 && q.Half(0) > 1.9 || type == "manor" && (q.Faces == 56 || q.Faces == 24 && Math.Abs(q.Mid(0)) > 1.5 || q.Faces == 12 && q.Half(2) > .9);
        // as Fishhouses.Strip: made in its own space and set down where the page's ruin stands
        public static bool Strip(BuildingMesh b, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!Has(b)) return false; var m = new Sculpt(pos, nor, col, tri); int from = m.Count; foreach (var q in Sculpt.Split(b.Pos, b.Col)) if (Stays(b.Type, q)) rest.AddRange(q.At);
            switch (b.Type)
            {
                case "mill": Herds.Fallenmill(m); break; case "light": Herds.Fallenlight(m); break; case "garden": Herds.Fallencottage(m); break; case "obs": Herds.Fallendome(m); break;
                case "tower": Herds.Fallentower(m); break; case "pavil": Herds.Fallenpavilion(m); break; case "oldq": Herds.Fallenquarry(m); break;
                case "fort": Herds.Fallenfort(m); break; case "manor": Herds.Fallenmanor(m); break; case "lodge": Herds.Fallenlodge(m); break;
                case "terem": Herds.Fallenterem(m); break; case "birdst": Herds.Fallenstation(m); break; case "apiary": Herds.Fallenapiary(m); break;
            }
            var t = b.Matrix; double size = Math.Sqrt(t[0] * t[0] + t[1] * t[1] + t[2] * t[2]); for (int k = from; k < m.Count; k++)
            {
                double x = pos[k * 3], y = pos[k * 3 + 1], z = pos[k * 3 + 2], u = nor[k * 3], v = nor[k * 3 + 1], w = nor[k * 3 + 2]; for (int i = 0; i < 3; i++) { pos[k * 3 + i] = t[i] * x + t[4 + i] * y + t[8 + i] * z + t[12 + i]; nor[k * 3 + i] = (t[i] * u + t[4 + i] * v + t[8 + i] * w) / size; }
            }
            return true;
        }
    }

    public static partial class Herds
    {
        static double[] Fieldgrey(double own) => Mix(FIELDSTONES[(int)(own * 3.99)], C(.30, .27, .21), .30);
        static double[] Oldstone(double own) => Mix(HEWNSTONES[(int)(own * 15) % 4], C(.27, .235, .175), .52);
        static readonly double[] WEATHERED = { .270, .200, .130 }, MEADOWGREEN = { .105, .300, .048 };

        // a wall of rough stones in bond, one by one, with rubble behind their joints. foot: where its outer face stands, way: which way it looks (both by how far along), taper: how much it leans in; broken: how high it still is;
        // hole: where there is a door or a window; ring: its two ends meet. Gives its topmost stones: how far along, half as long, how high, how deep
        static List<double[]> Ruinwall(Sculpt m, double length, Func<double, double[]> foot, Func<double, double[]> way, double taper, double thick, double high, double stone, Func<double, double> broken, Func<double, double, bool> hole, Func<double, double, double, double[]> paint, int seed, bool ring)
        {
            var all = new List<double[]>(); double low = 0; for (int c = 0; c < 40; c++)
            {
                double tall = high * (.86 + .28 * Sculpt.Dice(c, seed + 1)), y = low + tall / 2; int n = Math.Max(1, (int)Math.Round(length / stone)); var cuts = new List<double>(); double shift = ring ? .5 * (c % 2) + .2 * Sculpt.Dice(c, seed + 2) : c % 2 == 0 ? 0 : -.5;
                for (int k = 0; k <= n + (ring || c % 2 == 0 ? 0 : 1); k++) { double t = (k + shift + (ring && k == n ? 0 : .42 * (Sculpt.Dice(ring ? k % n : k, seed + 3 + c * 7) - .5))) / n; if (!ring) t = k == 0 ? 0 : k == n + (c % 2) ? 1 : Math.Max(.02, Math.Min(.98, t)); else if (k == n) t = cuts[0] / length + 1; cuts.Add(t * length); }
                int many = cuts.Count - 1; var there = new bool[many]; bool any = false; for (int k = 0; k < many; k++) { double s = (cuts[k] + cuts[k + 1]) / 2; if (cuts[k + 1] - cuts[k] < .03 || broken(s) + tall * .9 * (Sculpt.Dice(k + c * 57, seed) - .5) < y + tall * .1) continue; any = true; there[k] = true; }
                for (int k = 0; k < many; k++)
                {
                    if (!there[k]) continue; double from = cuts[k], to = cuts[k + 1]; if (hole != null) { double step = (to - from) / 24, best = 0, run = 0, at0 = from; for (int i = 0; i < 24; i++) { if (hole(cuts[k] + step * (i + .5), y)) { run = 0; continue; } run += step; if (run > best) { best = run; at0 = cuts[k] + step * (i + 1); } } if (best < .030) continue; from = at0 - best; to = at0; }
                    double s = (from + to) / 2, half = (to - from) / 2, own = Sculpt.Dice(k + c * 57, seed + 5); bool more = to > cuts[k + 1] - .001 && (ring ? there[(k + 1) % many] : k + 1 < many && there[k + 1]);
                    var o = foot(s); var g = way(s); double deep = thick / 2 * (.90 + .16 * Sculpt.Dice(k, seed + c)), back = taper * y + deep - .022 * Sculpt.Dice(k, seed + 7 + c); if (ring) half *= 1 - taper * y / (length / (2 * Math.PI)); var at = C(o[0] - g[0] * back, y, o[2] - g[2] * back); var up = Sculpt.Unit(C(g[0] * taper + .07 * (Sculpt.Dice(k, seed + 11 + c) - .5), 1, g[2] * taper + .07 * (Sculpt.Dice(k, seed + 13 + c) - .5)));
                    var tone = Lit(paint(s, y, own), .74 + .42 * Sculpt.Dice(k, seed + 17 + c)); all.Add(new[] { s, half, y + tall / 2, deep, c });
                    Posed(m, at, up, g, q => { Beam(q, C(0, 0, 0), C(half - .0020, tall / 2 - .0010, deep), tone, seed + k + c * 31, 1, .55); Tooth(q, C(more ? .0140 : 0, -.0060, 0), half - .0220 + (more ? .0230 : 0), tall * .50 - .0120, deep * .70, Lit(tone, .42)); });
                }
                low += tall; if (!any && y > .05) break;
            }
            var tops = new List<double[]>(); foreach (var t in all) { bool bare = true; foreach (var other in all) { double way0 = Math.Abs(other[0] - t[0]); if (ring) way0 = Math.Min(way0, length - way0); if (other[4] == t[4] + 1 && way0 < other[1] + t[1] * .3) { bare = false; break; } } if (bare) tops.Add(t); } return tops;
        }
        // moss on some of the topmost stones
        static void Cushions(Sculpt m, List<double[]> tops, Func<double, double[]> foot, Func<double, double[]> way, double taper, int each, int seed)
        {
            for (int k = 0; k < tops.Count; k++) { if ((k * 7 + seed) % each != 0) continue; var t = tops[k]; double s = t[0] + t[1] * .5 * (Sculpt.Dice(k, seed) - .5), r = Math.Min(t[1] * .8, .040 + .030 * Sculpt.Dice(k, seed + 1)); var o = foot(s); var g = way(s); double back = taper * t[2] + t[3] * (.6 + .5 * Sculpt.Dice(k, seed + 2)); Mosscushion(m, C(o[0] - g[0] * back, t[2] - .004, o[2] - g[2] * back), r, seed + k); }
        }
        // stones by the wall's foot and in its joints turn green
        static void Damp(Sculpt m, int from, double high, int seed) { for (int k = from; k < m.Count; k++) { double y = m.Pos[k * 3 + 1], x = m.Pos[k * 3], z = m.Pos[k * 3 + 2], much = Math.Max(0, 1 - y / high) * (.45 + .55 * Math.Sin(x * 7.1 + seed) * Math.Sin(z * 6.3 + seed * 1.3)); if (much <= 0) continue; var c = Mossgreen(.70); for (int i = 0; i < 3; i++) m.Col[k * 3 + i] += (c[i] - m.Col[k * 3 + i]) * much * .75; } }
        static void Mosscushion(Sculpt m, double[] at, double r, int seed) { Orb(m, at, r, r * .42, r * (.7 + .3 * Sculpt.Dice(seed, 3)), t => Mossgreen(.85 + .35 * t + .3 * Sculpt.Dice(seed, 5)), 9, 5); }

        // a squared timber from a to b that is broken off at b
        static void Snapped(Sculpt m, double[] a, double[] b, double half, double[] c, int seed)
        {
            var d = Sculpt.Unit(Sculpt.Less(b, a)); var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(side, d); Slat(m, a, b, up, half, half * .92, c, seed);
            for (int k = 0; k < 6; k++) { double u = (Sculpt.Dice(k, seed + 1) - .5) * 1.5 * half, v = (Sculpt.Dice(k, seed + 2) - .5) * 1.5 * half, l = half * (.9 + 2.2 * Sculpt.Dice(k, seed + 3)); double[] foot = Plus(Plus(Plus(b, d, -half * .3), side, u), up, v); m.Stick(new[] { foot, Plus(Plus(foot, d, l), side, .15 * u) }, new[] { half * .36, half * .05 }, Mix(c, PINEWOOD, .55), t => .85 + .35 * t, 4); }
        }
        static void Fallenstone(Sculpt m, double x, double z, double size, double[] c, int seed)
        {
            var up = Sculpt.Unit(C(.9 * (Sculpt.Dice(seed, 1) - .5), 1, .9 * (Sculpt.Dice(seed, 2) - .5))); double w = 6.283 * Sculpt.Dice(seed, 3); int from = m.Count; Posed(m, C(x, size * .30, z), up, C(Math.Cos(w), 0, Math.Sin(w)), q => Beam(q, C(0, 0, 0), C(size, size * .52, size * .74), Lit(Mix(c, C(.27, .235, .175), .45), .80 + .3 * Sculpt.Dice(seed, 4)), seed, 1, .6)); Damp(m, from, size * 1.1, seed); Mossy(m, from, -.2, size * 2.2, seed);
            for (int k = 0; k < 3; k++) { double a = w + k * 2.1; Courtyard.Tuft(m, x + Math.Cos(a) * size * .95, -.0100, z + Math.Sin(a) * size * .85, .070 + .045 * Sculpt.Dice(k, seed), 4, MEADOWGREEN, seed + k); }
        }
        static void Wildflower(Sculpt m, double x, double z, double high, double[] c, int seed) { var top = C(x + .03 * (Sculpt.Dice(seed, 1) - .5), high, z + .03 * (Sculpt.Dice(seed, 2) - .5)); m.Stick(new[] { C(x, -.01, z), C((x + top[0]) / 2 + .006, high * .55, z), top }, new[] { .0036, .0030, .0026 }, C(.13, .34, .06), t => .8 + .4 * t, 4); Shrubs.Bloom(m, top, Sculpt.Unit(C(.5 * (Sculpt.Dice(seed, 3) - .5), 1, .35)), .0270 + .0080 * Sculpt.Dice(seed, 4), 6, c, C(.95, .68, .10), .22, seed); }
        // a door of boards on its last hinge; o: the hinge's foot, d: along the door, up: where its hinge side points
        static void Boarddoor(Sculpt m, double[] o, double[] d, double[] up, double wide, double high, double[] c, int seed)
        {
            var g = Sculpt.Unit(Rounding.Cross(d, up)); for (int k = 0; k < 4; k++) { if (k == 2) continue; double u = wide * (k + .5) / 4, top = high * (k == 3 ? .74 : 1); double[] A = Plus(o, d, u); Slat(m, Plus(A, up, .010), Plus(A, up, top), g, wide / 8 * .90, .0095, Lit(c, .85 + .3 * Sculpt.Dice(k, seed)), seed + k); }
            foreach (double h in new[] { .22, .72 }) { double[] A = Plus(Plus(o, up, high * h), g, .0150); Slat(m, A, Plus(A, d, wide), g, .0190, .0080, Lit(c, .74), seed + 9); m.Stick(new[] { Plus(A, g, .0080), Plus(Plus(A, g, .0080), d, wide * .55) }, new[] { .0085, .0050 }, RUSTED, t => 1, 5); }
        }
        static readonly double[] RUSTED = { .260, .105, .040 };

        static double[] Around(double deg) => C(Math.Sin(deg * Math.PI / 180), 0, Math.Cos(deg * Math.PI / 180));
        static double Swing(double s, double length) { double d = s / length * 360; return d > 180 ? d - 360 : d; }      // how far along a round wall, as degrees from its door
        static void Creeper(Sculpt m, Func<double, double, double[]> at, double deg, double top, int seed)
        {
            int n = Math.Max(3, (int)(top / .20)); var stem = new double[n + 1][]; for (int k = 0; k <= n; k++) stem[k] = at(deg + 9 * (Sculpt.Dice(k, seed) - .5) * k, top * k / n); var wide = new double[n + 1]; for (int k = 0; k <= n; k++) wide[k] = .0130 * (1 - .75 * k / n); m.Stick(stem, wide, OAKEN, t => .85, 5); for (int k = 0; k < n; k++) Monuments.Ivy(m, stem[k], stem[k + 1], Around(deg), .30 - .16 * k / n, 13 - 5 * k / n, seed + k);
        }

        // ---- the mill on the hill
        internal static void Fallenmill(Sculpt m)
        {
            const double R = .610, TAPER = .110; double length = 2 * Math.PI * R; double[] Foot(double s) { var g = Around(Swing(s, length)); return C(g[0] * R, 0, g[2] * R); } double[] At(double deg, double y) { var g = Around(deg); double r = R - TAPER * y + .012; return C(g[0] * r, y, g[2] * r); }
            double Top(double deg) => .700 - .330 * Math.Cos((deg + 12) * Math.PI / 180) + .110 * Math.Sin(deg * .052 + 1) + .055 * Math.Sin(deg * .131); int from = m.Count;
            var tops = Ruinwall(m, length, Foot, s => Around(Swing(s, length)), TAPER, .130, .0860, .205, s => Math.Max(Top(Swing(s, length)), .17), (s, y) => { double d = Math.Abs(Swing(s, length)); return d < 13 && y < .60 || Math.Abs(d - 98) < 10 && y > .42 && y < .60; }, (s, y, own) => y < .20 ? Fieldgrey(own) : own > .66 ? C(.58, .53, .42) : Oldstone(own), 7001, true);
            Mossy(m, from, .10, 1.50, 5); Damp(m, from, .34, 3);
            // the door's frame and its door on one hinge; the frames of the little windows
            foreach (int s in new[] { -1, 1 }) Slat(m, C(s * .1360, .010, .5550), C(s * .1330, s < 0 ? .600 : .455, .5250), C(0, 0, 1), .0230, .0330, WEATHERED, 7101 + s); Snapped(m, C(-.1900, .6150, .5400), C(.0700, .5500, .5520), .0260, WEATHERED, 7103); Boarddoor(m, C(-.1150, .0150, .6000), Sculpt.Unit(C(.62, -.10, .78)), Sculpt.Unit(C(.10, 1, .02)), .2150, .4500, Lit(WEATHERED, 1.15), 7105);
            foreach (int s in new[] { -1, 1 }) { double[] g = Around(98 * s), o = At(98 * s, .510); Posed(m, C(o[0] - g[0] * .030, o[1], o[2] - g[2] * .030), C(0, 1, 0), g, q => { foreach (int e in new[] { -1, 1 }) { Beam(q, C(e * .0980, 0, 0), C(.0130, .0900, .0300), WEATHERED, 7111 + e, 1, .3); Beam(q, C(0, e * .0920, 0), C(.1150, .0130, .0340), WEATHERED, 7113 + e, 1, .3); } Beam(q, C(.0100, 0, -.004), C(.0070, .0820, .0080), WEATHERED, 7116, 1, .3); }); }
            // what is left of the roof: rafters that fell in, one still leans over the crown
            Snapped(m, C(-.2300, .0300, .1200), C(-.1300, 1.1600, -.4300), .0290, WEATHERED, 7121); Snapped(m, C(.3300, .0400, .1000), C(.1200, 1.0200, -.4400), .0260, Lit(WEATHERED, 1.2), 7122); Snapped(m, C(-.3500, .7600, -.2600), C(.3000, .6900, -.3300), .0270, Lit(WEATHERED, .9), 7123); Snapped(m, C(.0600, .0300, -.0800), C(-.0400, .6400, .3500), .0230, Lit(WEATHERED, 1.1), 7124);
            // a sail torn off leans at the wall
            Oldsail(m, C(.9000, .0200, .3400), C(.3300, .9900, .1300), Sculpt.Unit(C(.62, .36, .70)), .1500, 7131);
            // the millstone lies where it rolled to
            Posed(m, C(-.6900, .0450, .5450), Sculpt.Unit(C(-.22, 1, .30)), C(0, 0, 1), e => { Turn(e, new[,] { { 0, -.0420 }, { .1560, -.0420 }, { .1680, -.0300 }, { .1680, .0260 }, { .1570, .0400 }, { .0400, .0400 }, { .0380, -.0060 }, { 0, -.0060 } }, 24, (k, w) => Lit(MILLSTONE, k > 5 ? .45 : .92 + .20 * Sculpt.Dice(Math.Round(w * 8), 7133))); for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * (k + .3) / 8; Furrowed(e, w); } });
            foreach (var p in new[] { C(.78, -.28, .105), C(-.80, .06, .095), C(.33, .83, .110), C(.55, .72, .070), C(-.38, .86, .080), C(-.62, -.58, .100), C(.08, -.86, .085) }) Fallenstone(m, p[0], p[1], p[2] * .92, HEWNSTONES[(int)(p[2] * 1000) % 4], 7140 + (int)(p[0] * 100));
            Creeper(m, At, -52, .62, 7151); Creeper(m, At, 152, 1.02, 7153); Creeper(m, At, -128, .84, 7155); Cushions(m, tops, Foot, s => Around(Swing(s, length)), TAPER, 3, 7160);
            for (int k = 0; k < 34; k++) { double d = 360.0 * (k + .7 * Sculpt.Dice(k, 7171)) / 34; if (Math.Abs(d - 180) > 166) continue; var g = Around(d); double r = R + .030 + .05 * Sculpt.Dice(k, 7172); Courtyard.Tuft(m, g[0] * r, -.0100, g[2] * r, .090 + .070 * Sculpt.Dice(k, 7173), 5, MEADOWGREEN, 7174 + k); } for (int k = 0; k < 12; k++) { double w = 6.283 * Sculpt.Dice(k, 7181), r = .38 * Math.Sqrt(Sculpt.Dice(k, 7182)); Courtyard.Tuft(m, Math.Cos(w) * r, -.0100, Math.Sin(w) * r, .110 + .060 * Sculpt.Dice(k, 7183), 6, MEADOWGREEN, 7184 + k); }
            for (int k = 0; k < 9; k++) { double d = -80 + 27 * k + 9 * Sculpt.Dice(k, 7191); var g = Around(d); double r = R + .11 + .09 * Sculpt.Dice(k, 7192); if (Math.Abs(d) < 22) continue; Wildflower(m, g[0] * r, g[2] * r, .100 + .060 * Sculpt.Dice(k, 7193), k % 3 == 0 ? C(.93, .90, .80) : k % 3 == 1 ? C(.86, .20, .11) : C(.42, .40, .86), 7194 + k); }
        }
        static void Furrowed(Sculpt e, double w) => e.Stick(new[] { C(Math.Cos(w) * .052, .0410, Math.Sin(w) * .052), C(Math.Cos(w + .25) * .148, .0410, Math.Sin(w + .25) * .148) }, Even(2, .0045), MILLSTONE, t => .50, 4);

        // the lattice of a mill's sail with what is left of its cloth: a: its foot, b: its tip, g: the way it looks
        static void Oldsail(Sculpt m, double[] a, double[] b, double[] g, double wide, int seed)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); d = Sculpt.Unit(d); var side = Sculpt.Unit(Rounding.Cross(d, g)); g = Rounding.Cross(side, d); double[] P(double t, double u, double h) => Plus(Plus(Plus(a, d, t * l), side, u), g, h);
            Slat(m, P(0, 0, 0), P(1, 0, 0), g, .0210, .0190, WEATHERED, seed); foreach (int s in new[] { -1, 1 }) Slat(m, P(s > 0 ? .04 : .10, s * wide, .012), P(s > 0 ? .93 : .70, s * wide, .012), g, .0105, .0100, Lit(WEATHERED, 1.15), seed + 1 + s);
            for (int k = 0; k < 9; k++) { double t = .07 + .10 * k; if (k == 5) continue; double lo = k > 6 ? -.030 : -wide * 1.08, hi = k == 2 ? .055 : wide * 1.08; Slat(m, P(t, lo, .022), P(t + .012 * (Sculpt.Dice(k, seed) - .5), hi, .022), g, .0095, .0080, Lit(WEATHERED, 1 + .3 * Sculpt.Dice(k, seed + 4)), seed + 5 + k); }
            // the cloth: ragged below, it sags between the rungs
            foreach (int e in new[] { 1, -1 }) { const int N = 12, M = 6; int f = m.Count; for (int i = 0; i <= N; i++) for (int j = 0; j <= M; j++) { double v = (double)j / M, u = wide * .98 * i / N, end = .50 - .17 * Sculpt.Dice(i, seed + 21) * (1 - .4 * v) - .10 * Math.Sin(i * .9), t = .90 - v * end, h = .034 + .016 * Math.Sin(t * 31) * Math.Sin(3.14 * i / N); m.Corner(P(t, u, h + e * .0012), C(g[0] * e, g[1] * e, g[2] * e), C(.70, .64, .50), (e > 0 ? 1 : .6) * (.86 + .22 * Sculpt.Dice(i + j * 13, seed + 23))); } for (int i = 0; i < N; i++) for (int j = 0; j < M; j++) { if (i == 4 && j == 4 || i == 8 && j > 3) continue; int o = f + i * (M + 1) + j; m.Face(o, o + 1, o + M + 1); m.Face(o + 1, o + M + 2, o + M + 1); } }
        }

        // ---- the lighthouse: white plaster and the red band can still be made out
        internal static void Fallenlight(Sculpt m)
        {
            const double R = .450, TAPER = .090; double length = 2 * Math.PI * R; double[] Foot(double s) { var g = Around(Swing(s, length)); return C(g[0] * R, 0, g[2] * R); } double[] At(double deg, double y) { var g = Around(deg); double r = R - TAPER * y + .012; return C(g[0] * r, y, g[2] * r); }
            double Top(double deg) => .930 - .330 * Math.Cos((deg - 25) * Math.PI / 180) + .090 * Math.Sin(deg * .049 + 2) + .050 * Math.Sin(deg * .140); int from = m.Count;
            var tops = Ruinwall(m, length, Foot, s => Around(Swing(s, length)), TAPER, .110, .0860, .190, s => Top(Swing(s, length)), (s, y) => Math.Abs(Swing(s, length)) < 15 && y < .52, (s, y, own) => y < .17 ? Fieldgrey(own) : own < .34 ? Oldstone(own) : y > .60 && y < .86 ? Mix(C(.47, .080, .042), C(.52, .33, .25), own * .55) : Mix(C(.68, .64, .55), C(.55, .50, .40), own * .6), 7201, true);
            Mossy(m, from, .20, 1.80, 2); Damp(m, from, .30, 7);
            foreach (int s in new[] { -1, 1 }) Slat(m, C(s * .1180, .010, .4020), C(s * .1160, .515, .3650), C(0, 0, 1), .0190, .0300, WEATHERED, 7211 + s); Slat(m, C(-.1500, .5320, .3700), C(.1500, .5260, .3700), C(0, 0, 1), .0210, .0330, WEATHERED, 7213); Beam(m, C(0, .0300, .5300), C(.1550, .0420, .0700), Lit(FIELDSTONE, 1.15), 7214, 1, .5); Beam(m, C(.0300, .0060, .6500), C(.1700, .0300, .0600), FIELDSTONE, 7215, 1, .5);
            Boarddoor(m, C(-.5900, .0100, .5000), Sculpt.Unit(C(.94, 0, -.30)), Sculpt.Unit(C(-.06, .42, -.90)), .2050, .4200, C(.090, .235, .270), 7217);
            // steps that wound up inside, a beam across
            for (int k = 0; k < 9; k++) { double d = 95 + 24 * k, y = .10 + .095 * k; if (y > Top(d > 180 ? d - 360 : d) - .06) break; var g = Around(d); Posed(m, C(g[0] * .255, y, g[2] * .255), C(0, 1, 0), g, q => Beam(q, C(0, 0, 0), C(.0620, .0170, .0900), HEWNSTONES[k % 4], 7221 + k, 1, .4)); } Snapped(m, C(-.2800, .9200, -.1500), C(.1900, .9600, -.2100), .0260, WEATHERED, 7231); Snapped(m, C(.1500, .0300, .1800), C(-.1600, .7600, -.2300), .0240, Lit(WEATHERED, 1.15), 7232);
            // the lantern of the tower lies where it fell: a cage without most of its panes, still under its red hood
            Posed(m, C(.5900, .1500, .4600), Sculpt.Unit(C(.66, .26, .62)), C(0, 1, 0), q =>
            {
                Turn(q, new[,] { { 0, -.1500 }, { .1500, -.1500 }, { .1620, -.1420 }, { .1620, -.1200 }, { .1480, -.1130 }, { 0, -.1130 } }, 18, (k, w) => Lit(RUSTED, .75 + .5 * Sculpt.Dice(Math.Round(w * 5), k))); for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * (k + .5) / 8; if (k == 2) continue; double top = k == 5 ? -.020 : .1000; q.Stick(new[] { C(Math.Cos(w) * .1380, -.1200, Math.Sin(w) * .1380), C(Math.Cos(w) * .1380, top, Math.Sin(w) * .1380) }, Even(2, .0080), RUSTED, t => 1.1, 6); }
                q.Stick(Circle(C(0, -.0100, 0), .1380, 18), Even(19, .0060), RUSTED, t => 1.1, 6); Turn(q, new[,] { { .0420, -.1130 }, { .0500, -.0950 }, { .0300, -.0750 }, { .0340, -.0400 }, { .0560, -.0200 }, { .0560, .0200 }, { .0300, .0400 }, { 0, .0420 } }, 12, (k, w) => k > 3 ? C(.72, .62, .30) : LEAFGOLD);
                foreach (int k in new[] { 0, 3, 4, 6 }) { double w0 = 2 * Math.PI * (k + .5) / 8, w1 = 2 * Math.PI * (k + 1.5) / 8; var n = Sculpt.Unit(C(Math.Cos(w0) + Math.Cos(w1), 0, Math.Sin(w0) + Math.Sin(w1))); double[] G(double t, double h) => C((Math.Cos(w0) * (1 - t) + Math.Cos(w1) * t) * .134, h, (Math.Sin(w0) * (1 - t) + Math.Sin(w1) * t) * .134); foreach (int e in new[] { -1, 1 }) Inlay(q, C(n[0] * e, 0, n[2] * e), C(.36, .56, .58), 1, G(0, -.115), G(1, -.115), G(1, k % 2 == 0 ? -.020 : .095), G(.7, k == 4 ? -.065 : .040), G(.35, k == 0 ? -.030 : .085), G(0, k == 6 ? -.050 : .095)); }
                Turn(q, new[,] { { 0, .0900 }, { .1620, .0900 }, { .1860, .0880 }, { .1900, .1000 }, { .1350, .1560 }, { .0680, .2060 }, { .0230, .2320 }, { .0270, .2460 }, { .0330, .2620 }, { .0200, .2820 }, { 0, .2880 } }, 20, (k, w) => k < 3 ? Lit(RUSTED, .7) : k > 6 ? OLDBRASS : Mix(C(.50, .070, .036), RUSTED, .10 + .5 * Sculpt.Dice(Math.Round(w * 6), k)));
            });
            { var n = Around(-44); double[] G(double x, double h, double o) { double r = .640 + o - h * .52; return C(n[0] * r + n[2] * x, h, n[2] * r - n[0] * x); } Oldanchor(m, G); }
            foreach (var p in new[] { C(.36, .74, .100), C(.10, .84, .070), C(-.72, .10, .095), C(.70, -.34, .105), C(.28, -.70, .085), C(-.26, -.72, .075) }) Fallenstone(m, p[0], p[1], p[2] * .92, p[0] > .3 ? C(.80, .77, .69) : HEWNSTONES[(int)(p[2] * 1000) % 4], 7240 + (int)(p[0] * 100));
            Creeper(m, At, 128, .84, 7251); Creeper(m, At, -96, .80, 7253); Creeper(m, At, 62, .50, 7255); Cushions(m, tops, Foot, s => Around(Swing(s, length)), TAPER, 3, 7260);
            for (int k = 0; k < 28; k++) { double d = 360.0 * (k + .7 * Sculpt.Dice(k, 7271)) / 28; if (Math.Abs(d - 180) > 160) continue; var g = Around(d); double r = R + .030 + .05 * Sculpt.Dice(k, 7272); Courtyard.Tuft(m, g[0] * r, -.0100, g[2] * r, .085 + .065 * Sculpt.Dice(k, 7273), 5, MEADOWGREEN, 7274 + k); }
            for (int k = 0; k < 8; k++) { double d = 40 + 32 * k + 9 * Sculpt.Dice(k, 7291); var g = Around(d); double r = R + .13 + .09 * Sculpt.Dice(k, 7292); Wildflower(m, g[0] * r, g[2] * r, .100 + .050 * Sculpt.Dice(k, 7293), k % 2 == 0 ? C(.90, .42, .62) : C(.93, .90, .80), 7294 + k); }
        }

        // ---- the house in the old garden: two walls of its footing, a corner of the timber frame, a slope of the roof that slid down
        internal static void Fallencottage(Sculpt m)
        {
            const double L = -.6400, B = -.5000, W = 1.1400, D = .8800; int from = m.Count; double[] Stone(double s, double y, double own) => own > .60 && y > .16 ? C(.62, .56, .43) : Oldstone(own);
            var tops = Ruinwall(m, W, s => C(L + s, 0, B), s => C(0, 0, -1), 0, .110, .0860, .180, s => .700 - .56 * Ease(.30, 1.05, s) + .05 * Math.Sin(s * 23), (s, y) => s > .36 && s < .56 && y > .24 && y < .48, Stone, 7301, false);
            Cushions(m, tops, s => C(L + s, 0, B), s => C(0, 0, -1), 0, 3, 7302); tops = Ruinwall(m, D, s => C(L, 0, B + s), s => C(-1, 0, 0), 0, .110, .0860, .180, s => .660 - .54 * Ease(.20, .85, s) + .05 * Math.Sin(s * 19 + 1), null, Stone, 7303, false); Cushions(m, tops, s => C(L, 0, B + s), s => C(-1, 0, 0), 0, 3, 7304); Ruinwall(m, .62, s => C(L + W, 0, B + s), s => C(1, 0, 0), 0, .110, .0860, .180, s => .200 + .07 * Math.Sin(s * 11), null, Stone, 7305, false); Ruinwall(m, .36, s => C(L + s, 0, B + D), s => C(0, 0, 1), 0, .110, .0860, .170, s => .150, null, Stone, 7307, false);
            Mossy(m, from, .05, .95, 4); Damp(m, from, .30, 5);
            Beam(m, C(L + .46, .2280, B + .055), C(.1350, .0140, .0700), WEATHERED, 7311, 1, .3); Beam(m, C(L + .46, .4900, B + .055), C(.1350, .0150, .0640), WEATHERED, 7312, 1, .3); foreach (int s in new[] { -1, 1 }) Beam(m, C(L + .46 + s * .1080, .3600, B + .050), C(.0130, .1200, .0300), WEATHERED, 7313 + s, 1, .3); Slat(m, C(L + .40, .2550, B - .012), C(L + .53, .4700, B - .016), C(0, 0, -1), .0200, .0080, Lit(WEATHERED, 1.2), 7316);
            // posts and beams of its frame, the chimney
            Snapped(m, C(L + .055, .600, B + .055), C(L + .060, 1.0900, B + .050), .0330, WEATHERED, 7321); Snapped(m, C(L + .020, .9200, B + .055), C(L + .500, .8900, B + .060), .0280, WEATHERED, 7322); Slat(m, C(L + .300, .640, B + .055), C(L + .080, .8800, B + .055), C(0, 0, 1), .0200, .0200, Lit(WEATHERED, 1.1), 7323); Snapped(m, C(L + .055, .8800, B + .020), C(L + .060, .7600, B + .420), .0260, WEATHERED, 7324);
            { double x = L + .230, z = B + .240; int c0 = m.Count; Walled(m, C(x - .100, 0, z - .090), C(x + .100, .7800, z + .090), 13, .085, BRICKWORK, 7331); for (int k = 0; k < 9; k++) { double w = k * .7; if (k % 4 == 3) continue; Posed(m, C(x + .072 * Math.Cos(w), .8000 + .035 * (k % 3) * Sculpt.Dice(k, 7332), z + .062 * Math.Sin(w)), C(.12 * (Sculpt.Dice(k, 7333) - .5), 1, 0), C(Math.Cos(w), 0, Math.Sin(w)), q => Beam(q, C(0, 0, 0), C(.0360, .0220, .0230), BRICKWORK[k % BRICKWORK.Length], 7334 + k, 1, .3)); } Damp(m, c0, .30, 2); }
            // the slope that slid: laths, and tiles still hanging on them
            {
                double[] low = C(.6400, .0450, .5000), high = C(.5600, .4300, -.0600), along = Sculpt.Unit(C(-1, -.02, .14)); var way = Sculpt.Less(high, low); double l = Math.Sqrt(Rounding.Dot(way, way)); way = Sculpt.Unit(way); var up = Sculpt.Unit(Rounding.Cross(along, way)); if (up[1] < 0) up = C(-up[0], -up[1], -up[2]); double[] On(double u, double t, double h) => Plus(Plus(Plus(low, way, t * l), along, u), up, h);
                for (int k = 0; k < 4; k++) Snapped(m, On(.04 + .150 * k, -.03, -.020), On(.04 + .150 * k, k == 1 ? .80 : 1.04 - .07 * k, -.020), .0170, Lit(WEATHERED, .9 + .1 * k), 7341 + k); for (int k = 0; k < 6; k++) Slat(m, On(-.010, .06 + .16 * k, .002), On(k > 3 ? .34 : .52, .06 + .16 * k, .002), up, .0120, .0070, Lit(WEATHERED, 1.2), 7351 + k);
                Tiles(m, (u, t, h) => On(u, t * .80, h + .014), 0, .4900, 6, 7, MEADOWTILE, Laid.Shake, 7361); Mossy(m, m.Count - 1, 0, 1, 1); for (int k = 0; k < 7; k++) { double x = .30 + .55 * Sculpt.Dice(k, 7371), z = .42 + .40 * Sculpt.Dice(k, 7372), w = 6.283 * Sculpt.Dice(k, 7373); Posed(m, C(x, .012, z), Sculpt.Unit(C(.3 * (Sculpt.Dice(k, 7374) - .5), 1, .3 * (Sculpt.Dice(k, 7375) - .5))), C(Math.Cos(w), 0, Math.Sin(w)), q => Beam(q, C(0, 0, 0), C(.0330, .0060, .0460), Workshops.Tint(MEADOWTILE, .7 + .3 * Sculpt.Dice(k, 7376)), 7377 + k, 1, .3)); }
            }
            // a garden bench of the old owner, two pots, what has seeded itself since
            foreach (var (x, z, s, tilt) in new[] { (-.24, .52, .95, 0.0), (-.05, .62, .80, 1.25) }) Posed(m, C(x, tilt > 0 ? .058 : 0, z), tilt > 0 ? Sculpt.Unit(C(.95, .12, .25)) : C(0, 1, 0), C(0, 0, 1), q => Turn(q, new[,] { { 0, .0080 }, { .0520 * s, 0 }, { .0600 * s, .0100 }, { .0820 * s, .1080 }, { .0900 * s, .1100 }, { .0900 * s, .1300 }, { .0760 * s, .1300 }, { .0720 * s, .1120 }, { 0, .1080 } }, 16, (k, w) => k > 6 ? TILLED : Lit(C(.520, .185, .080), .85 + .2 * Sculpt.Dice(Math.Round(w * 4), k)))); for (int k = 0; k < 5; k++) Wildflower(m, -.24 + .05 * Math.Cos(k * 1.26), .52 + .05 * Math.Sin(k * 1.26), .210 + .050 * Sculpt.Dice(k, 7381), k % 2 == 0 ? C(.93, .56, .10) : C(.90, .42, .62), 7382 + k);
            foreach (var p in new[] { C(.72, -.62, .085), C(-.80, .56, .080), C(.30, .78, .070), C(-.44, .74, .060) }) Fallenstone(m, p[0], p[1], p[2], HEWNSTONES[(int)(p[2] * 1000) % 4], 7390 + (int)(p[0] * 100));
            foreach (var (x, z, h) in new[] { (L - .012, -.18, .54), (L - .012, .12, .32) }) { var a = C(x, 0, z); var b = C(x, h, z + .03); m.Stick(new[] { a, b }, new[] { .0120, .0040 }, OAKEN, t => .85, 5); for (int k = 0; k < 3; k++) Monuments.Ivy(m, Plus(a, C(0, 1, 0), h * k / 3), Plus(a, C(0, 1, 0), h * (k + 1) / 3), C(-1, 0, 0), .26, 12, 7401 + k); } { var a = C(L + .84, 0, B - .012); for (int k = 0; k < 2; k++) Monuments.Ivy(m, Plus(a, C(0, 1, 0), .14 * k), Plus(a, C(0, 1, 0), .14 * (k + 1)), C(0, 0, -1), .34, 12, 7407 + k); }
            for (int k = 0; k < 30; k++) { double u = Sculpt.Dice(k, 7411), x = k % 3 == 0 ? L - .040 : k % 3 == 1 ? L + W * u : L + W * u, z = k % 3 == 0 ? B + D * u : k % 3 == 1 ? B - .045 : B + .16 + .62 * Sculpt.Dice(k, 7412); Courtyard.Tuft(m, x, -.0100, z, .095 + .075 * Sculpt.Dice(k, 7413), 5, MEADOWGREEN, 7414 + k); } for (int k = 0; k < 9; k++) Wildflower(m, L + .20 + .85 * Sculpt.Dice(k, 7421), B + .26 + .45 * Sculpt.Dice(k, 7422), .120 + .060 * Sculpt.Dice(k, 7423), k % 3 == 0 ? C(.42, .40, .86) : k % 3 == 1 ? C(.93, .90, .80) : C(.86, .20, .11), 7424 + k);
        }

        // ---- the observatory: half a drum, ribs of its dome with a few plates of copper, the telescope in the sand
        internal static void Fallendome(Sculpt m)
        {
            const double R = .600; double length = 2 * Math.PI * R; double[] Foot(double s) { var g = Around(Swing(s, length)); return C(g[0] * R, 0, g[2] * R); } double[] At(double deg, double y) { var g = Around(deg); return C(g[0] * (R + .012), y, g[2] * (R + .012)); }
            double Top(double deg) => Math.Abs(deg) > 128 ? 1.075 : Math.Max(.20, 1.075 - (128 - Math.Abs(deg)) * .0098 + .06 * Math.Sin(deg * .13)); int from = m.Count;
            var tops = Ruinwall(m, length, Foot, s => Around(Swing(s, length)), 0, .110, .0895, .205, s => Top(Swing(s, length)), (s, y) => Math.Abs(Swing(s, length)) < 14, (s, y, own) => y < .18 ? Fieldgrey(own) : own < .45 ? Oldstone(own) : Mix(C(.60, .57, .49), C(.50, .47, .40), own), 7501, true);
            Mossy(m, from, .30, 2.20, 3); Damp(m, from, .30, 1);
            // the ring of the dome and its ribs; the plates that have not fallen
            { var arc = new double[13][]; for (int k = 0; k <= 12; k++) { var g = Around(128 + 104.0 * k / 12); arc[k] = C(g[0] * .5900, 1.0880, g[2] * .5900); } m.Stick(arc, Even(13, .0210), Lit(OLDBRASS, .9), t => .9 + .2 * t, 7); }
            for (int k = 0; k < 6; k++) { double w = (132 + 19.2 * k) * Math.PI / 180, end = k == 0 ? .55 : k == 1 ? 1.05 : k == 4 ? 1.12 : k == 5 ? .42 : 1.34; int n = 9; var rib = new double[n][]; for (int i = 0; i < n; i++) rib[i] = Vault(end * i / (n - 1), w, .5900); m.Stick(rib, Even(n, .0150), RUSTED, t => .95 + .2 * t, 6); }
            for (int g = 0; g < 5; g++) for (int r = 0; r < 4; r++)
                {
                    if (r > (g == 0 ? 0 : g == 1 ? 2 : g == 2 ? 3 : g == 3 ? 1 : 0) || g == 2 && r == 1) continue; double w0 = (132 + 19.2 * g) * Math.PI / 180, w1 = (132 + 19.2 * (g + 1)) * Math.PI / 180, d0 = .02 + .27 * r, d1 = d0 + .262; foreach (int e in new[] { 1, -1 }) { int f = m.Count; const int U = 4; for (int a = 0; a <= U; a++) for (int b = 0; b <= U; b++) { double w = w0 + (w1 - w0) * a / U, d = d0 + (d1 - d0) * b / U - (r == (g == 2 ? 3 : g == 1 ? 2 : g == 3 ? 1 : 0) && b == U ? .10 * Sculpt.Dice(a, g + 7511) : 0); var p = Vault(d, w, .6060 + e * .0025); var n = Sculpt.Less(p, C(0, DOME_Y, 0)); m.Corner(p, C(n[0] * e, n[1] * e, n[2] * e), Workshops.Tint(PATINATED, (e > 0 ? .92 : .50) + .16 * Sculpt.Dice(g, r + 7513) - .12 * Sculpt.Dice(a + b * 7, 7514))); } for (int a = 0; a < U; a++) for (int b = 0; b < U; b++) { int o = f + a * (U + 1) + b; m.Face(o, o + 1, o + U + 2); m.Face(o, o + U + 2, o + U + 1); } }
                }
            // two plates in the grass, a gilded star fell with them
            foreach (var (x, z, t, s) in new[] { (-.7600, .3600, .9, .130), (-.5000, .7600, 2.4, .110) }) Posed(m, C(x, .030, z), Sculpt.Unit(C(.25 * Math.Cos(t), 1, .30 * Math.Sin(t))), C(Math.Cos(t), 0, Math.Sin(t)), q => { foreach (int e in new[] { 1, -1 }) { int f = q.Count; const int U = 4; for (int a = 0; a <= U; a++) for (int b = 0; b <= U; b++) { double u = a * 2.0 / U - 1, v = b * 2.0 / U - 1; q.Corner(C(u * s * (1 - .25 * (v + 1) / 2), .030 - .030 * (u * u + v * v) / 2 + e * .002, v * s), C(u * .3 * e, e, v * .3 * e), Workshops.Tint(PATINATED, .72 + .22 * Sculpt.Dice(a * 5 + b, 7517))); } for (int a = 0; a < U; a++) for (int b = 0; b < U; b++) { int o = f + a * (U + 1) + b; q.Face(o, o + 1, o + U + 2); q.Face(o, o + U + 2, o + U + 1); } } });
            Starlet(m, C(-.2800, .0300, .8300), Sculpt.Unit(C(.2, 1, .45)), .0560, LEAFGOLD);
            // the telescope on what is left of its stand
            { double[] a = C(.2900, .0900, .8300), d = Sculpt.Unit(C(.62, .30, -.62)); Posed(m, a, d, C(0, 1, 0), Spyglasstube); Snapped(m, C(.6200, 0, .5600), C(.5450, .2550, .5900), .0230, WEATHERED, 7521); Snapped(m, C(.4000, .0220, .4700), C(.7200, .0240, .7600), .0210, Lit(WEATHERED, 1.1), 7522); Snapped(m, C(.8300, .0200, .1600), C(.6600, .0300, .4600), .0200, WEATHERED, 7523); }
            Beam(m, C(-.0600, .0250, -.0800), C(.1500, .0400, .1300), HEWNSTONES[2], 7531, 1, .4); Turned(m, -.0600, -.0800, .0650, .1700, .0620, HEWNSTONES[1]); foreach (int s in new[] { -1, 1 }) Slat(m, C(s * .1500, .010, .5700), C(s * .1480, s > 0 ? .300 : .470, .5500), C(0, 0, 1), .0220, .0330, WEATHERED, 7533 + s);
            foreach (var p in new[] { C(.78, -.30, .100), C(.14, .80, .075), C(-.80, -.10, .090), C(.30, -.80, .080) }) Fallenstone(m, p[0], p[1], p[2] * .92, p[0] < 0 ? C(.76, .74, .68) : HEWNSTONES[(int)(p[2] * 1000) % 4], 7540 + (int)(p[0] * 100));
            Creeper(m, At, 150, .98, 7551); Creeper(m, At, -118, .90, 7553); Creeper(m, At, 74, .46, 7555); Cushions(m, tops, Foot, s => Around(Swing(s, length)), 0, 4, 7560);
            for (int k = 0; k < 24; k++) { double d = 360.0 * (k + .7 * Sculpt.Dice(k, 7571)) / 24; if (Math.Abs(d - 180) > 162) continue; var g = Around(d); double r = R + .030 + .05 * Sculpt.Dice(k, 7572); Courtyard.Tuft(m, g[0] * r, -.0100, g[2] * r, .085 + .065 * Sculpt.Dice(k, 7573), 5, C(.250, .330, .085), 7574 + k); }
        }
        // a telescope's tube in worn paint between rings of brass, y: the way it looks
        static void Spyglasstube(Sculpt q)
        {
            var tube = C(.040, .185, .205); Turn(q, new[,] { { 0, -.0600 }, { .0400, -.0600 }, { .0440, -.0500 }, { .0300, -.0360 }, { .0300, -.0200 }, { .0520, -.0140 }, { .0560, .0020 }, { .0520, .0160 }, { .0520, .1900 }, { .0600, .1940 }, { .0640, .2060 }, { .0640, .2280 }, { .0700, .2340 }, { .0700, .4500 }, { .0820, .4560 }, { .0870, .4700 }, { .0870, .5300 }, { .0820, .5380 }, { .0740, .5380 }, { .0720, .5240 }, { 0, .5340 } }, 20,
                (k, w) => k == 8 || k == 7 || k == 12 || k == 13 ? Mix(tube, C(.22, .44, .38), .55 * Sculpt.Dice(Math.Round(w * 3), k)) : k > 18 ? Lit(LENSBLUE, k == 20 ? 1.3 : .8) : Lit(OLDBRASS, .80 + .45 * Sculpt.Dice(Math.Round(w * 5), k)));
        }
        static readonly double[] OLDBRASS = { .430, .330, .130 };
        static void Turned(Sculpt m, double x, double z, double low, double high, double r, double[] c) => Ornaments.Put(m, q => Turn(q, new[,] { { r * 1.3, 0 }, { r * 1.3, .0200 }, { r, .0320 }, { r * .92, high * .7 }, { r * .60, high * .9 }, { 0, high } }, 14, (k, w) => Lit(c, .85 + .25 * Sculpt.Dice(Math.Round(w * 4), k))), C(x, low, z), 1);
    }
}
