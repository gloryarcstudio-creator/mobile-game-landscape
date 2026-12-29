// Step U1106: those who live in the sea and by it and were still put together from balls, sticks and boards: the small anemones, the garden eels, the man-o'-war, the sea krait, the goby's sand, snails and shells, the
// ray's nest in the sand, the water strider, the osprey's feet, termites. In the measures of the page; what the scene colours is white here.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] ONX = { 1, 0, 0 }, UPY = { 0, 1, 0 };

        // a stalk with a waist and three rings of arms that bend outwards; white, with a darker foot and pale tips
        static void Smallanemone(Sculpt m)
        {
            Turn(m, new[,] { { .0225, 0 }, { .0205, .0030 }, { .0165, .0140 }, { .0160, .0250 }, { .0185, .0350 }, { .0200, .0385 }, { .0180, .0402 }, { .0080, .0380 }, { 0, .0372 } }, 20, (k, w) => Lit(C(.74, .68, .64), k > 6 ? .72 : .80 + .22 * Math.Max(0, Math.Cos(w * 10))), (k, w) => 1 + (k < 5 ? .035 * Math.Cos(w * 10) : 0));
            for (int k = 0; k < 27; k++)
            {
                int ring = k % 3; double a = k * 2.39996, r = ring == 0 ? .0070 : ring == 1 ? .0125 : .0168, lean = .15 + .42 * ring + .15 * Sculpt.Dice(k, 7301), l = .0400 - .0045 * ring + .006 * Sculpt.Dice(k, 7303), cx = Math.Cos(a), cz = Math.Sin(a); int first = m.Tri.Count;
                double[] p0 = C(r * cx, .0370, r * cz), p1 = C((r + l * .42 * Math.Sin(lean * .6)) * cx, .0370 + l * .45, (r + l * .42 * Math.Sin(lean * .6)) * cz), p2 = C(Math.Min(.0275, r + l * .95 * Math.Sin(lean)) * cx, .0370 + l * (.45 + .50 * Math.Cos(lean)), Math.Min(.0275, r + l * .95 * Math.Sin(lean)) * cz);
                Coralbranch(m, p0, p1, .0030, .0025, C(.60, .56, .56), C(.88, .86, .86), 5, false); Coralbranch(m, p1, p2, .0025, .0019, C(.88, .86, .86), C(1, 1, 1), 5, true); m.Settle(first);
            }
        }

        // ---- the garden eel: links of a slender body with a low fin along the back, speckled; the head looks along x
        static void Eellink(Sculpt m)
        {
            const int A = 12, R = 6; int from = m.Count, first = m.Tri.Count; for (int j = 0; j <= R; j++) for (int s = 0; s < A; s++) { double w = 2 * Math.PI * s / A, back = Math.Max(0, -Math.Cos(w)); m.Corner(C(.0104 * Math.Cos(w) * (1 + .30 * Math.Pow(back, 14)), -.0015 + .0530 * j / R, .0112 * Math.Sin(w)), C(Math.Cos(w), 0, Math.Sin(w)), Lit(C(1, 1, 1), back > .95 ? .70 : Sculpt.Dice(s * 7 + j, 7311) > .80 ? .52 : .90 + .10 * Math.Cos(w))); }
            for (int j = 0; j < R; j++) for (int s = 0; s < A; s++) { int a = from + j * A + s, b = from + j * A + (s + 1) % A; m.Lay(a, b, a + A); m.Lay(b, b + A, a + A); } m.Settle(first);
        }
        static void Eelhead(Sculpt m)
        {
            Posed(m, C(0, 0, 0), UPY, ONX, q =>
            {
                new Hide(new[,] { { -.0090, .0110, .0060, .0075, .0110 }, { -.0045, .0118, .0104, .0108, .0125 }, { .0030, .0128, .0112, .0112, .0118 }, { .0110, .0124, .0098, .0098, .0092 }, { .0180, .0106, .0068, .0062, .0052 }, { .0212, .0098, .0026, .0026, .0022 } }).Draw(q, 16, 3, (u, w) => Lit(C(1, 1, 1), Math.Sin(w) < -.55 ? 1 : Sculpt.Dice(Math.Round(u * 3), Math.Round(w * 3) + 7313) > .82 ? .55 : .92));
                foreach (int s in new[] { -1, 1 }) { Ball(q, .0092 * s, .0168, .0092, .0040, .0046, .0046, C(.92, .84, .52)); Ball(q, .0112 * s, .0170, .0098, .0026, .0033, .0033, C(.010, .010, .012)); Ball(q, .0132 * s, .0186, .0112, .0009, .0009, .0009, C(1, 1, 1)); q.Stick(new[] { C(.0072 * s, .0082, .0130), C(.0056 * s, .0078, .0176), C(.0006 * s, .0084, .0214) }, new[] { .0006, .0009, .0006 }, C(.16, .10, .08), t => 1, 5); }
            });
        }

        // ---- the man-o'-war: a bladder drawn out to one side, a pleated sail on it, and under it curls and long threads with beads
        static void Warfloat(Sculpt m)
        {
            double[] blue = C(.10, .17, .82), sky = C(.42, .58, 1), rose = C(.86, .46, .92); Posed(m, C(0, 0, 0), UPY, ONX, q => new Hide(new[,] { { -.0800, .0060, .0040, .0040, .0050 }, { -.0660, .0020, .0150, .0130, .0180 }, { -.0380, -.0010, .0300, .0260, .0320 }, { .0000, -.0020, .0375, .0335, .0350 }, { .0380, -.0010, .0335, .0300, .0320 }, { .0680, .0040, .0180, .0170, .0190 }, { .0800, .0080, .0050, .0050, .0060 } }).Draw(q, 22, 3, (u, w) => Mix(Mix(sky, blue, Ease(.1, -.8, Math.Sin(w))), rose, .75 * Ease(.35, .95, Math.Sin(w)) + .35 * Ease(4.6, 6, u))));
            for (int k = 0; k < 16; k++) { double x = -.046 + .0062 * k, z = .021 * Math.Sin(k * 2.4), l = .014 + .012 * Sculpt.Dice(k, 7321); m.Stick(new[] { C(x, -.0280, z), C(x + .004 * Math.Sin(k * 1.7), -.0290 - l * .5, z * 1.15), C(x - .003 * Math.Sin(k), -.0290 - l, z * 1.05) }, new[] { .0052, .0044, .0022 }, k % 3 == 0 ? C(.30, .10, .62) : blue, t => .9 + .3 * t, 6); }
        }
        static void Warsail(Sculpt m)
        {
            double[] pink = C(.98, .42, .80), pale = C(.72, .58, .98); double Top(double s) => .0300 + .0580 * Math.Pow(Math.Sin(Math.PI * Math.Pow(s, 1.35)), .62) * (1 - .10 * Math.Pow(Math.Sin(s * 27), 2));
            Plate(m, 26, 5, (s, t) => C(-.0600 + .1200 * s, .0225 + (Top(s) - .0225) * t, .0040 * Math.Sin(s * 27) * (.25 + .75 * t)), (s, t) => .0011 * (1 - .5 * t), (s, t, up) => Mix(Lit(pale, .86 + .20 * Math.Sin(s * 27)), pink, Ease(.45, .95, t)));
        }
        static void Warthreads(Sculpt m)
        {
            for (int k = 0; k < 7; k++)
            {
                double a = k * 2.39996, r = .010 + .0045 * k, x = r * Math.Cos(a) * 1.25 + .004, z = r * Math.Sin(a) * .72, l = .30 + .19 * Sculpt.Dice(k, 7331); if (k == 0) l = .49; int seed = k; m.Stick(Strung(13, t => C(x + .011 * Math.Sin(t * 8 + seed) * Math.Min(1, t * 4), -.0400 - l * t, z + .008 * Math.Cos(t * 7 + seed * 2) * Math.Min(1, t * 4))), Swelling(14, t => .0020 - .0010 * t + .0013 * Math.Pow(Math.Max(0, Math.Sin(t * 41 + seed)), 6)), k % 2 == 0 ? C(.045, .075, .52) : C(.16, .055, .50), t => 1 + .5 * t, 5);
            }
        }

        // ---- the sea krait: links that lie close on each other, scaled, flat under; the head black with a yellow lip and nose
        static void Kraitlink(Sculpt m)
        {
            Posed(m, C(0, 0, 0), UPY, ONX, q => new Hide(new[,] { { -.0265, 0, .0128, .0112, .0100 }, { -.0180, 0, .0148, .0128, .0112 }, { 0, 0, .0152, .0132, .0114 }, { .0180, 0, .0148, .0128, .0112 }, { .0265, 0, .0128, .0112, .0100 } }).Draw(q, 14, 2, (u, w) => Lit(C(1, 1, 1), Math.Sin(w) < -.6 ? 1.0 : (Math.Round(u * 2) + Math.Round(w * 14 / 6.2832)) % 2 == 0 ? .92 : .76)));
        }
        static void Kraithead(Sculpt m)
        {
            double[] ink = C(.016, .017, .024), lip = C(.80, .74, .36); Posed(m, C(0, 0, 0), UPY, ONX, q =>
            {
                new Hide(new[,] { { -.0250, 0, .0120, .0105, .0098 }, { -.0140, .0004, .0158, .0126, .0112 }, { .0020, .0006, .0168, .0130, .0112 }, { .0160, -.0006, .0140, .0104, .0098 }, { .0270, -.0024, .0092, .0066, .0070 }, { .0310, -.0034, .0036, .0030, .0032 } }).Draw(q, 18, 3, (u, w) => { double s = Math.Sin(w); return u > 2.3 && (s < .12 && s > -.75 || u > 4.1) ? lip : s < -.7 ? Lit(lip, .85) : Lit(ink, Sculpt.Dice(Math.Round(u * 4), Math.Round(w * 4)) > .6 ? 2.0 : 1); });
                foreach (int s in new[] { -1, 1 }) { Ball(q, .0128 * s, .0066, .0125, .0030, .0036, .0036, C(.62, .52, .20)); Ball(q, .0146 * s, .0070, .0130, .0019, .0023, .0023, C(.008, .008, .010)); Ball(q, .0158 * s, .0082, .0140, .0007, .0007, .0007, C(1, 1, 1)); q.Stick(new[] { C(.0150 * s, -.0040, .0060), C(.0112 * s, -.0052, .0200), C(.0036 * s, -.0052, .0298) }, new[] { .0005, .0008, .0005 }, C(.10, .06, .04), t => 1, 5); }
            });
        }

        // ---- sand: the goby's ball and heap, the worm's cast, the turtles' nest
        static void Sandlump(Sculpt m, double[] at, double rx, double ry, double rz, int seed) { double[] sand = C(.80, .66, .40), dark = C(.56, .43, .24), white = C(.92, .87, .74); int from = m.Count; Cobble(m, at, rx, ry, rz, C(1, 1, 1), seed); for (int k = from; k < m.Count; k++) { double d = Sculpt.Dice(k, seed), old = m.Col[k * 3]; var c = d > .86 ? white : d < .16 ? dark : Lit(sand, .9 + .2 * d); for (int i = 0; i < 3; i++) m.Col[k * 3 + i] = Math.Min(1, c[i] * old); } }
        static void Sandball(Sculpt m) => Sandlump(m, C(0, 0, 0), .0153, .0150, .0153, 11);
        // a mound: a skin over a round place, high(f, w) at f of the way out; crumbs lie on it
        static void Sandmound(Sculpt m, double rx, double rz, double low, Func<double, double, double> high, int seed, int crumbs, double crumb)
        {
            const int A = 28, R = 9; double Reach(double w) => 1 + .06 * Math.Sin(3 * w + seed) + .04 * Math.Sin(5 * w + seed * 2) - .06; double[] sand = C(.82, .69, .43), dark = C(.60, .47, .27); int from = m.Count, first = m.Tri.Count; double Y(double f, double w) => f >= 1 ? low : high(f, w);
            for (int j = 0; j <= R; j++) for (int s = 0; s < A; s++) { double w = 2 * Math.PI * s / A, f = (double)j / R, r = Reach(w) * f, e = .04, slope = (Y(Math.Min(.99, f + e), w) - Y(Math.Max(0, f - e), w)) / (2 * e * (rx + rz) / 2); m.Corner(C(rx * r * Math.Cos(w), j == R ? low : Y(f, w), rz * r * Math.Sin(w)), C(-slope * Math.Cos(w), 1, -slope * Math.Sin(w)), Lit(Mix(sand, dark, Ease(.2, 1.2, Math.Abs(slope)) * .6), .88 + .22 * Sculpt.Dice(j * 31 + s, seed))); }
            for (int j = 0; j < R; j++) for (int s = 0; s < A; s++) { int a = from + j * A + s, b = from + j * A + (s + 1) % A; if (j > 0) m.Lay(a, b, a + A); m.Lay(b, b + A, a + A); } m.Settle(first);
            for (int k = 0; k < crumbs; k++) { double w = k * 2.39996, f = .35 + .60 * Sculpt.Dice(k, seed + 1), r = Reach(w) * f, c = crumb * (.6 + .7 * Sculpt.Dice(k, seed + 2)); Sandlump(m, C(rx * r * Math.Cos(w), Y(f, w) + c * .3, rz * r * Math.Sin(w)), c, c * .8, c, seed + k); }
        }
        static void Gobysand(Sculpt m) => Sandmound(m, .080, .072, -.0240, (f, w) => -.0240 + .0480 * Math.Pow(1 - f * f, .8) * (1 + .10 * Math.Sin(w * 4 + f * 9)), 21, 9, .0095);
        static void Turtlesand(Sculpt m) => Sandmound(m, .168, .150, -.0300, (f, w) => -.0300 + (f < .42 ? .020 + .046 * Ease(.02, .42, f) : .066 * Math.Pow(1 - Math.Pow((f - .42) / .58, 1.6), .9)) * (1 + .09 * Math.Sin(w * 5 + f * 6)), 31, 14, .0105);
        static void Lugcast(Sculpt m) { int first = m.Count; m.Stick(Strung(40, t => { double a = t * 6.2832 * 2.6, r = .0112 * (1 - .72 * t); return C(r * Math.Cos(a) + .0010 * Math.Sin(t * 31), -.0030 + .0110 * t, r * Math.Sin(a)); }), Swelling(41, t => .0034 - .0012 * t + .0004 * Math.Sin(t * 60)), C(.80, .69, .45), t => .84 + .30 * Sculpt.Dice(Math.Round(t * 40), 7341), 6); }

        // ---- shells
        static void Bowlshell(Sculpt m, double rx, double high, double rz, int ribs, double[] pale, double[] dark, double[] within, double[] meat, double meatR)
        {
            foreach (int up in new[] { 1, -1 })
            {
                const int R = 6; int A = ribs * 3, from = m.Count, first = m.Tri.Count; for (int j = 0; j <= R; j++) for (int s = 0; s < A; s++) { double w = 2 * Math.PI * s / A, f = (double)j / R, rib = Math.Cos(w * ribs), r = f * (1 + .035 * rib * f), y = high * f * f - (up > 0 ? 0 : .10 * high); m.Corner(C(rx * r * Math.Cos(w), y, rz * r * Math.Sin(w)), C(-up * f * Math.Cos(w) * .8, up, -up * f * Math.Sin(w) * .8), up > 0 ? Mix(within, pale, Ease(.6, 1, f)) : Mix(pale, dark, (j % 2 == 1 ? .55 : .1) + .2 * rib)); }
                for (int j = 0; j < R; j++) for (int s = 0; s < A; s++) { int a = from + j * A + s, b = from + j * A + (s + 1) % A; if (j > 0) m.Lay(a, b, a + A); m.Lay(b, b + A, a + A); } m.Settle(first);
            }
            if (meat != null) Orb(m, C(0, high * .62, 0), meatR, high * .45, meatR * 1.05, y => Lit(meat, .85 + .25 * y), 14, 8);
        }
        static void Clamhalf(Sculpt m) => Bowlshell(m, .0195, .0120, .0245, 11, C(.88, .72, .60), C(.46, .27, .20), C(.94, .86, .82), C(.78, .36, .25), .0082);
        static void Nuthalf(Sculpt m) { Ornaments.Put(m, q => Bowlshell(q, .0122, .0110, .0100, 5, C(.20, .095, .035), C(.075, .035, .014), C(.46, .29, .14), null, 0), C(0, -.0055, 0), 1); }
        static void Reefsnail(Sculpt m)
        {
            double[] brown = C(.34, .130, .050), cream = C(.86, .72, .50), skin = C(.42, .36, .31); Posed(m, C(0, 0, 0), UPY, ONX, q => new Hide(new[,] { { -.0130, .0022, .0030, .0014, .0022 }, { -.0040, .0030, .0076, .0026, .0030 }, { .0100, .0034, .0082, .0030, .0034 }, { .0220, .0036, .0060, .0030, .0036 }, { .0285, .0034, .0020, .0016, .0024 } }).Draw(q, 14, 3, (u, w) => Lit(skin, Sculpt.Dice(Math.Round(u * 6), Math.Round(w * 5)) > .6 ? .75 : 1.05)));
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0235, .0055, .0028 * s), C(.0275, .0105, .0046 * s) }, new[] { .0010, .0006 }, skin, t => 1 - .5 * t, 5);
            Coil(m, 54, 12, t => new[] { t * 6.2832 * 3.1, .0098 * Math.Pow(t, 1.15), .0014 + .0088 * Math.Pow(t, 1.15), .0230 * (1 - t) }, (a, far, along) => C(-.0080 - along * 1.05 + .0040, .0155 + far * Math.Sin(a), far * Math.Cos(a)), 1.12, (t, w) => { double s = Math.Sin(w * 2 + t * 40); return Lit(s > .25 ? brown : cream, .82 + .22 * Math.Pow(Math.Abs(Math.Sin(t * 50)), .5)); });
        }

        // ---- the water strider: it stands on the skin of the water with four long legs, each in its dimple
        static void Waterstrider(Sculpt m)
        {
            double[] back = C(.050, .040, .030), side = C(.30, .26, .20), ring = C(.72, .88, .96); new Hide(new[,] { { -.0420, .0120, .0014, .0014, .0014 }, { -.0300, .0130, .0050, .0032, .0032 }, { -.0050, .0136, .0066, .0040, .0040 }, { .0180, .0136, .0060, .0040, .0038 }, { .0290, .0130, .0046, .0034, .0032 }, { .0360, .0126, .0040, .0032, .0030 }, { .0410, .0118, .0012, .0012, .0012 } }).Draw(m, 12, 3, (u, w) => Math.Sin(w) < -.2 ? side : Lit(back, Math.Abs(Math.Cos(w)) < .2 ? 2.2 : 1));
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0036 * s, .0142, .0345, .0014, .0015, .0016, C(.24, .035, .020)); m.Stick(new[] { C(.0020 * s, .0125, .0395), C(.0060 * s, .0135, .0470), C(.0085 * s, .0110, .0530) }, new[] { .0006, .0005, .0003 }, back, t => 1, 4);
                foreach (var (from, knee, foot) in new[] { (C(.0050 * s, .0125, .0120), C(.0420 * s, .0215, .0360), C(.0790 * s, .0020, .0580)), (C(.0050 * s, .0125, -.0040), C(.0400 * s, .0220, -.0420), C(.0770 * s, .0020, -.0850)), (C(.0040 * s, .0120, .0270), C(.0125 * s, .0165, .0400), C(.0165 * s, .0025, .0535)) })
                {
                    m.Stick(new[] { from, Mix(from, knee, .6), knee, Mix(knee, foot, .45), foot }, new[] { .0013, .0011, .0009, .0007, .0005 }, back, t => 1 + .4 * t, 5); double r = Math.Abs(foot[0]) > .05 ? .0085 : .0050; m.Stick(Strung(12, t => C(foot[0] + r * Math.Cos(t * 6.2832), .0012, foot[2] + r * Math.Sin(t * 6.2832))), Even(13, .0009), ring, t => 1, 4);
                }
            }
        }

        // ---- feet with claws: the osprey's, held out for the catch
        static void Ospreyfeet(Sculpt m)
        {
            double[] skin = C(.55, .60, .60), claw = C(.020, .020, .022); foreach (int s in new[] { -1, 1 })
            {
                double x = .0225 * s; m.Stick(new[] { C(x, .0010, 0), C(x, -.0180, .0010), C(x, -.0400, .0020) }, new[] { .0066, .0046, .0050 }, skin, t => .86 + .2 * Math.Abs(Math.Sin(t * 20)), 9); foreach (var (dx, dz) in new[] { (-.0115, .0115), (0.0, .0165), (.0115, .0115), (0.0, -.0100) })
                { var knee = C(x + dx * .55, -.0410, .0020 + dz * .6); var end = C(x + dx, -.0478, .0020 + dz * 1.05); m.Stick(new[] { C(x, -.0400, .0020), knee, end }, new[] { .0040, .0034, .0026 }, skin, t => .9 + .2 * Math.Abs(Math.Sin(t * 14)), 7); m.Stick(new[] { end, C(end[0] + dx * .18, -.0505, end[2] + dz * .20), C(end[0] + dx * .20, -.0545, end[2] + dz * .18) }, new[] { .0022, .0014, .0003 }, claw, t => 1 + t, 6); }
            }
        }
        static void Pangolinstermite(Sculpt m) => Ornaments.Put(m, q => Antlet(q, -.0052, .0130, C(.72, .58, .36), C(.90, .82, .62), C(.50, .27, .095), 1.25), C(0, 0, 0), .55);
        // a small silver fish that lies along x, the tail to -x
        static void Otterfish(Sculpt m) => Posed(m, C(0, 0, 0), UPY, ONX, q =>
        {
            double[] back = C(.14, .24, .28), flank = C(.70, .76, .78), belly = C(.90, .91, .88); new Hide(new[,] { { -.0420, 0, .0016, .0030, .0030 }, { -.0240, 0, .0052, .0068, .0070 }, { .0040, 0, .0080, .0112, .0118 }, { .0240, 0, .0074, .0098, .0098 }, { .0360, -.0006, .0044, .0054, .0052 }, { .0400, -.0010, .0014, .0018, .0018 } }).Draw(q, 16, 3, (u, w) => { double s = Math.Sin(w); return Lit(s > .45 ? back : s < -.5 ? belly : flank, Sculpt.Dice(Math.Round(u * 5), Math.Round(w * 5)) > .65 ? .80 : 1.05); });
            foreach (int s in new[] { -1, 1 }) { Ball(q, .0056 * s, .0022, .0300, .0014, .0022, .0022, C(.90, .82, .40)); Ball(q, .0067 * s, .0022, .0302, .0008, .0013, .0013, C(.01, .01, .01)); Fin(q, new[] { C(0, .0012 * s, -.0400), C(0, .0004 * s, -.0400) }, new[] { C(0, .0112 * s, -.0580), C(0, .0040 * s, -.0520) }, .0006, (a, b) => Lit(back, 1.4), 3); }
            Fin(q, new[] { C(0, .0100, .0120), C(0, .0085, -.0120) }, new[] { C(0, .0175, .0020), C(0, .0120, -.0170) }, .0006, (a, b) => Lit(back, 1.3), 4);
        });
    }
}
