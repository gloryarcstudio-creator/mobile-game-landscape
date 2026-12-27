// Step U977: small things that a scene shows close by and that were still the page's plain balls: the coconut of the robber crab and the half it eats from, the fig the hornbill tosses up,
// the mole that looks out of its hill, the swallows' chicks, the hay the pika carries home, the gander that drives a resident off the farm (its body, neck and head: Core/Poultry has the goose), and the wolf
// that howls on a hill.
// As large as before and round the same middle, so that hands, claws and bills still hold them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // something round that stands upright: at(u, w): u 0 at its foot … 1 at its top, w round it; both ends come to a point
        static void Bead(Sculpt m, Func<double, double, double[]> at, Func<double, double, double[]> paint, int around, int up)
        {
            int from = m.Count, first = m.Tri.Count; double[] low = at(0, 0), high = at(1, 0), o = Mix(low, high, .5);
            for (int k = 0; k <= up; k++) for (int q = 0; q < around; q++) { double u = (double)k / up, w = 2 * Math.PI * (q + .5 * (k % 2)) / around; var p = at(u, w); m.Corner(p, Sculpt.Less(p, o), paint(u, w)); }
            for (int k = 1; k <= up; k++) for (int q = 0; q < around; q++) { int a = from + (k - 1) * around, b = a + around, n = (q + 1) % around; if (k % 2 == 1) { m.Face(a + q, a + n, b + q); m.Face(a + n, b + n, b + q); } else { m.Face(a + q, a + n, b + n); m.Face(a + q, b + n, b + q); } }
            m.Light(from, first); for (int e = 0; e < 2; e++) for (int q = 0; q < around; q++) { int k = (from + (e == 0 ? 0 : up * around) + q) * 3; m.Nor[k] = 0; m.Nor[k + 1] = e == 0 ? -1 : 1; m.Nor[k + 2] = 0; }
        }

        // ---- the coconut: three blunt edges, a skin of fibres, some of them loose, the dry leaves of the flower round its stalk
        static readonly double[] HUSK = { .250, .150, .062 }, HUSKDARK = { .125, .066, .026 }, HUSKPALE = { .42, .29, .145 };
        static double[] Nut(double u, double w) { double a = Math.PI * u, r = .0455 * Math.Pow(Math.Sin(a), .88) * (1 + .055 * Math.Cos(3 * w)) * (1.04 - .10 * u); return C(r * Math.Cos(w), -.052 * Math.Cos(a) * (1 - .05 * Math.Cos(a)), r * Math.Sin(w)); }
        static void Coconut(Sculpt m)
        {
            const int AROUND = 26; Bead(m, Nut, (u, w) => { double q = Math.Round(w / (2 * Math.PI) * 2 * AROUND); return Mix(Mix(HUSKDARK, HUSK, .25 + .75 * Sculpt.Dice(q, 9771)), HUSKPALE, .35 * Sculpt.Dice(q, 9772) * Math.Sin(Math.PI * u)); }, AROUND, 9);
            for (int k = 0; k < 44; k++)
            {
                double u = .10 + .78 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403 + .1) % 1); double[] p = Nut(u, w), q = Nut(u - .05, w), g = Sculpt.Unit(C(p[0], p[1] * .7, p[2])), d = Sculpt.Unit(Sculpt.Less(q, p)); d = Sculpt.Unit(C(d[0] + g[0] * .10, d[1] + g[1] * .10, d[2] + g[2] * .10));
                Lock(m, C(p[0] - g[0] * .0010, p[1] - g[1] * .0010, p[2] - g[2] * .0010), d, g, .020 + .012 * Sculpt.Dice(k, 9773), .0011, Mix(HUSK, HUSKPALE, Sculpt.Dice(k, 9774)), 1, .02);
            }
            for (int k = 0; k < 6; k++) { double w = k * Math.PI / 3 + .2, far = k % 2 == 0 ? .0165 : .0140; var d = Sculpt.Unit(C(Math.Cos(w), -.30, Math.Sin(w))); Tile(m, C(Math.Cos(w) * .002, .0505 + .0006 * (k % 2), Math.Sin(w) * .002), d, Sculpt.Unit(C(Math.Cos(w) * .30, 1, Math.Sin(w) * .30)), far, .0072, HUSKDARK, Mix(HUSK, HUSKPALE, .4), .02); }
            m.Stick(new[] { C(0, .0480, 0), C(.0006, .0545, .0004), C(.0016, .0590, .0008) }, new[] { .0042, .0032, .0036 }, C(.135, .082, .036), t => .85 + .3 * t, 7);
        }
        // the open half: fibres outside, the dark shell, thick white flesh with a hollow in it
        static void OpenCoconut(Sculpt m)
        {
            double[] shell = C(.070, .034, .014), flesh = C(.93, .90, .81), hollow = C(.66, .62, .52); double Edge(int k, double w) => k == 0 || k == 13 ? 1 : 1 + .022 * Math.Sin(3 * w + 1) + .016 * Math.Sin(7 * w);
            Turn(m, new[,] { { .0002, -.0450 }, { .0160, -.0425 }, { .0300, -.0335 }, { .0400, -.0200 }, { .0445, -.0060 }, { .0450, .0004 }, { .0450, .0004 }, { .0405, .0010 }, { .0405, .0010 }, { .0300, .0004 }, { .0285, -.0014 }, { .0245, -.0125 }, { .0150, -.0215 }, { .0002, -.0250 } }, 24,
                (k, w) => k < 6 ? Mix(HUSKDARK, k == 5 ? HUSKPALE : HUSK, .30 + .70 * Sculpt.Dice(Math.Round(w * 24 / (2 * Math.PI)), 9775)) : k < 8 ? shell : k < 11 ? flesh : Mix(flesh, hollow, (k - 10) / 3.0), Edge);
            for (int k = 0; k < 26; k++)
            {
                double w = 2 * Math.PI * (k + .6 * Sculpt.Dice(k, 9776)) / 26, a = -.10 - .9 * Sculpt.Dice(k, 9777), r = .0452; var g = C(Math.Cos(a) * Math.Cos(w), Math.Sin(a), Math.Cos(a) * Math.Sin(w)); var d = C(-Math.Sin(a) * Math.Cos(w), Math.Cos(a), -Math.Sin(a) * Math.Sin(w));
                Lock(m, C(g[0] * r * .985, g[1] * r * .985, g[2] * r * .985), Sculpt.Unit(C(d[0] + g[0] * .16, d[1] + g[1] * .16, d[2] + g[2] * .16)), g, a > -.45 ? .0095 + .0050 * Sculpt.Dice(k, 9778) : .017, .0011, Mix(HUSK, HUSKPALE, Sculpt.Dice(k, 9779)), 1, .02, a > -.45);
            }
        }

        // ---- the fig: like a drop, green at its stalk, ripe below, with pale specks
        static double[] Drop(double u, double w) { double f = u < .42 ? (.42 - u) / .42 : (u - .42) / .58, r = .0282 * Math.Pow(Math.Max(0, 1 - Math.Pow(f, u < .42 ? 2.2 : 1.75)), u < .42 ? .52 : .82) * (1 + .018 * Math.Cos(9 * w)); return C(r * Math.Cos(w), -.0280 + .0550 * u, r * Math.Sin(w)); }
        static void RipeFig(Sculpt m)
        {
            double[] ripe = C(.52, .030, .045), deep = C(.33, .014, .050), green = C(.36, .36, .080), pale = C(.80, .40, .30);
            Bead(m, Drop, (u, w) => Mix(Mix(deep, ripe, Ease(.02, .45, u)), green, .85 * Ease(.66, 1, u + .05 * Math.Cos(9 * w))), 18, 9);
            for (int k = 0; k < 22; k++) { double u = .14 + .60 * ((k * .7548777 + .2) % 1), w = 2 * Math.PI * ((k * .5698403 + .4) % 1); var p = Drop(u, w); var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(Drop(u + .02, w), Drop(u - .02, w)), Sculpt.Less(Drop(u, w + .05), Drop(u, w - .05)))); if (g[0] * p[0] + g[2] * p[2] < 0) g = C(-g[0], -g[1], -g[2]); Spot(m, p, g, .0009, 1, pale); }
            for (int k = 0; k < 3; k++) { double w = k * 2.094 + .4; Tile(m, C(0, .0262, 0), Sculpt.Unit(C(Math.Cos(w), -.75, Math.Sin(w))), Sculpt.Unit(C(Math.Cos(w), .9, Math.Sin(w))), .0090, .0036, C(.12, .20, .035), C(.24, .32, .070), .03); }
            m.Stick(new[] { C(0, .0245, 0), C(.0006, .0320, .0003), C(.0030, .0390, .0012) }, new[] { .0027, .0019, .0024 }, C(.15, .21, .050), t => .9 + .25 * t, 7);
        }

        // ---- the mole: velvet, a pink snout with whiskers, hands like spades
        static void MoleOut(Sculpt m)
        {
            double[] velvet = C(.036, .034, .040), sheen = C(.115, .108, .120), pink = C(.80, .33, .34), claw = C(.86, .76, .64);
            var h = new Hide(new[,] { { -.050, -.006, .013, .012, .014 }, { -.036, -.002, .032, .029, .029 }, { -.012, .000, .0445, .0400, .0390 }, { .010, .001, .0425, .0375, .0380 }, { .028, .000, .0320, .0265, .0290 }, { .040, -.003, .0200, .0160, .0175 }, { .050, -.0055, .0105, .0090, .0095 }, { .0560, -.0060, .0070, .0062, .0062 } });
            double[] In(double u, double w) => Mix(velvet, sheen, .55 * Ease(-.2, 1, Math.Sin(w))); h.Draw(m, 20, 2, (u, w) => u > 6.2 ? Mix(In(u, w), pink, Ease(6.2, 6.7, u)) : In(u, w));
            Orb(m, C(0, -.0060, .0565), .0076, .0066, .0048, y => pink, 12, 7); foreach (int s in new[] { -1, 1 })
            {
                Ball(m, s * .0030, -.0055, .0606, .0014, .0018, .0010, C(.22, .040, .045)); Ball(m, s * .0160, .0110, .0380, .0014, .0018, .0018, C(.010, .008, .008)); Ball(m, s * .0168, .0118, .0388, .0006, .0006, .0006, C(.85, .85, .82));
                for (int k = 0; k < 3; k++) m.Stick(new[] { C(s * .0085, -.0060 - .0020 * k, .0480), C(s * .0190, -.0040 - .0045 * k, .0540), C(s * .0280, -.0055 - .0075 * k, .0530) }, new[] { .00045, .00035, .0001 }, C(.55, .52, .50), t => 1, 3);
                // the hand: turned outward, five long claws
                Orb(m, C(s * .0345, -.0190, .0290), .0128, .0062, .0125, y => Mix(pink, C(.90, .52, .48), Ease(-.4, .8, y)), 12, 7); m.Stick(new[] { C(s * .0250, -.0110, .0180), C(s * .0310, -.0170, .0250) }, new[] { .0125, .0090 }, velvet, t => 1.3, 9);
                for (int k = 0; k < 5; k++) { double a = -.55 + .42 * k; var d = C(s * Math.Sin(a + .45), 0, Math.Cos(a + .45)); m.Stick(new[] { C(s * .0345 + d[0] * .0095, -.0185, .0290 + d[2] * .0095), C(s * .0345 + d[0] * .0160, -.0190, .0290 + d[2] * .0160), C(s * .0345 + d[0] * .0215, -.0225, .0290 + d[2] * .0215) }, new[] { .0027, .0021, .0004 }, claw, t => 1, 6); }
            }
        }

        // ---- a swallow's chick: a dark head with down on it, a red throat, a wide yellow bill half open
        static void SwallowChick(Sculpt m)
        {
            double[] ink = C(.034, .044, .080), sheen = C(.075, .105, .190), rust = C(.46, .135, .045), lip = C(.92, .66, .085), maw = C(.80, .15, .055), horn = C(.13, .115, .105);
            var h = new Hide(new[,] { { -.0215, -.002, .0080, .0080, .0090 }, { -.0150, .000, .0165, .0155, .0170 }, { -.0020, .001, .0212, .0205, .0215 }, { .0095, .000, .0185, .0175, .0190 }, { .0165, -.002, .0118, .0105, .0120 } });
            double[] In(double u, double w) => Mix(Mix(ink, sheen, .6 * Ease(.1, 1, Math.Sin(w))), rust, Ease(1.9, 2.7, u) * Ease(.05, .45, -Math.Sin(w))); h.Draw(m, 18, 2, In); Tiles(m, h, .5, 3.5, -.2, Math.PI + .2, 5, 7, In, (u, w) => Lit(In(u, w), 1.5), 1.8, .06, 9781);
            for (int k = 0; k < 9; k++) { double w = Math.PI * (.12 + .76 * ((k * .618 + .2) % 1)), u = 1.1 + 1.5 * ((k * .7548777) % 1); var p = h.At(u, w); var g = h.Out(u, w); Lock(m, p, Sculpt.Unit(C(g[0] + .3 * Math.Sin(k * 3.1), g[1] + .2, g[2] - .5)), C(g[2], .3, -g[0]), .0095 + .0030 * Sculpt.Dice(k, 9782), .0010, C(.60, .58, .55), 1, .25, true); }
            Jaw(m, .0008, .0010, .0052, 1, horn, lip, maw); Jaw(m, -.0022, -.0098, .0040, -1, lip, lip, maw); Gem(m, .0168, .0068, .0080, .0031, C(.17, .14, .13));
        }
        // half a bill that is wide at its root: y where it begins, tip: where its tip is, arch: how far it is vaulted; up: which way its outside looks
        static void Jaw(Sculpt m, double y, double tip, double arch, int up, double[] ridge, double[] rim, double[] inside)
        {
            const int L = 5, W = 8; double[] P(double t, double s, double inner) { double half = .0148 * Math.Pow(Math.Max(0, 1 - Math.Pow(t, 1.9)), .62) + .0005; return C(s * half, y + (tip - y) * t + up * (arch * (1 - .55 * t) * (1 - s * s) - inner), .0100 + .0205 * t); }
            for (int side = 0; side < 2; side++)
            {
                int from = m.Count, first = m.Tri.Count, look = side == 0 ? up : -up; for (int i = 0; i <= L; i++) for (int j = 0; j <= W; j++) { double t = (double)i / L, s = 2.0 * j / W - 1; m.Corner(P(t, s, side * .0009), C(0, look, .2), side == 0 ? Mix(ridge, rim, Ease(.45, .72, Math.Max(Math.Abs(s), t * .8))) : Mix(inside, rim, Ease(.70, .86, Math.Abs(s)))); }
                for (int i = 0; i < L; i++) for (int j = 0; j < W; j++) { int a = from + i * (W + 1) + j; m.Face(a, a + 1, a + W + 1); m.Face(a + 1, a + W + 2, a + W + 1); } m.Light(from, first);
            }
        }

        // ---- the pika's hay: stems and leaves laid over one another, with flowers dried among them
        static void PikaHay(Sculpt m)
        {
            double[][] hay = { C(.33, .32, .095), C(.44, .38, .130), C(.255, .315, .075), C(.50, .41, .165), C(.36, .30, .105) }; const double R = .098, HIGH = .118;
            double[] At(double u, double w) { double a = Math.PI / 2 * u; double r = R * Math.Pow(Math.Cos(a), .8) * (1 + .07 * Math.Sin(3 * w + 1) + .05 * Math.Sin(5 * w)); return C(r * Math.Cos(w), HIGH * Math.Sin(a), r * Math.Sin(w)); }
            Bead(m, At, (u, w) => Lit(hay[2], .40 + .30 * Sculpt.Dice(Math.Round(u * 7), Math.Round(w * 3))), 16, 6);
            for (int k = 0; k < 170; k++)
            {
                double u = .02 + .93 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403 + .7) % 1); var p = At(u, w); var g = Sculpt.Unit(C(p[0], p[1] * .9 + .012, p[2])); double turn = (Sculpt.Dice(k, 9783) - .5) * 2.6; var down = Sculpt.Unit(C(-Math.Cos(w) * g[1] * -1, -Math.Sqrt(Math.Max(0, 1 - g[1] * g[1])), Math.Sin(w) * g[1])); var side = Sculpt.Unit(Rounding.Cross(g, down));
                var d = Sculpt.Unit(C(down[0] * Math.Cos(turn) + side[0] * Math.Sin(turn) + g[0] * .16, down[1] * Math.Cos(turn) + side[1] * Math.Sin(turn) + g[1] * .16, down[2] * Math.Cos(turn) + side[2] * Math.Sin(turn) + g[2] * .16)); double l = .034 + .030 * Sculpt.Dice(k, 9784); var c = hay[k % hay.Length];
                p = C(p[0] - d[0] * l * .4, Math.Max(.002, p[1] - d[1] * l * .4), p[2] - d[2] * l * .4); Lock(m, p, d, g, l, k % 5 == 0 ? .0052 : .0022, c, .80 + .45 * Sculpt.Dice(k, 9785), .10, k % 4 == 0);
            }
            for (int k = 0; k < 9; k++) { double w = k * 2.39996, u = .22 + .07 * k; var p = At(Math.Min(.92, u), w); var g = Sculpt.Unit(C(p[0], p[1] + .02, p[2])); var end = C(p[0] + g[0] * .016, p[1] + g[1] * .016, p[2] + g[2] * .016); m.Stick(new[] { C(p[0] * .8, p[1] * .9, p[2] * .8), end }, new[] { .0013, .0009 }, hay[1], t => 1, 4); if (k % 3 == 2) continue; var c = k % 2 == 0 ? C(.44, .14, .30) : C(.72, .58, .20); Ball(m, end[0], end[1], end[2], .0062, .0056, .0062, c); }
        }

        // ---- the gander that drives people off: the goose of the farm in parts, since it stretches out its neck and beats its wings
        static void GanderNeck(Sculpt m)
        {
            double[] white = C(.88, .88, .84), light = C(.97, .97, .95); double[,] r = { { -.034, .0002 }, { -.020, .032 }, { .000, .0325 }, { .026, .0255 }, { .062, .0205 }, { .100, .0190 }, { .126, .0208 }, { .140, .0150 }, { .147, .0002 } };
            double Read(double u, int i) { double x = u * (r.GetLength(0) - 1); int k = Math.Min(r.GetLength(0) - 2, (int)x); double t = x - k; return r[k, i] + (r[k + 1, i] - r[k, i]) * t; }
            Bead(m, (u, w) => { double wide = Read(u, 1) * (1 + .035 * Math.Sin(9 * w + 5 * u)); return C(wide * Math.Cos(w), Read(u, 0), wide * Math.Sin(w)); }, (u, w) => Mix(white, light, .5 + .5 * Math.Sin(9 * w + 5 * u)), 18, 16);
        }
        static void GanderHead(Sculpt m) => Placed(m, GooseHead, 1, 0, -.282, -.091);

        // ---- the wolf on the hill: long legs, a grey saddle over pale flanks, a thick ruff, a brush that hangs down. Its head is a model of its own, it turns round the end of the neck
        static readonly double[] WOLFGREY = { .110, .106, .108 }, WOLFFLANK = { .300, .270, .230 }, WOLFPALE = { .66, .60, .51 };
        static double[] WolfCoat(double up) => up > .15 ? Mix(WOLFFLANK, WOLFGREY, Ease(.15, .75, up)) : Mix(WOLFPALE, WOLFFLANK, Ease(-.75, -.05, up));
        static double[,] Longer(double[,] row, double high, double wide) { var r = (double[,])row.Clone(); for (int k = 0; k < r.GetLength(0); k++) { r[k, 0] *= high; r[k, 2] *= wide; } return r; }
        static void WolfBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.160, .210, .015, .018, .020 }, { -.147, .209, .039, .040, .040 }, { -.100, .206, .0530, .0490, .0480 }, { -.030, .204, .0540, .0500, .0500 }, { .040, .205, .0580, .0560, .0660 }, { .095, .213, .0560, .0620, .0700 }, { .130, .223, .0440, .0500, .0540 }, { .148, .229, .0260, .0300, .0320 } });
            double[] In(double u, double w) => WolfCoat(Math.Sin(w) + .10 * Math.Sin(u * 5)); h.Draw(m, 18, 3, In); foreach (int s in new[] { -1, 1 }) { double W(double a) => s > 0 ? a : Math.PI - a; Fur(m, h, .4, 6.3, W(-1.2), W(1.45), 84, .030, .0078, In, 9790 + s, 1.3); }
            var neck = new Hide(new[,] { { .070, .224, .0520, .0520, .0640 }, { .108, .242, .0520, .0480, .0620 }, { .144, .257, .0460, .0410, .0500 }, { .172, .264, .0360, .0320, .0360 } }); double[] On(double u, double w) => WolfCoat(Math.Sin(w) + .15); neck.Draw(m, 16, 3, On); Orb(m, C(0, .260, .170), .0350, .0350, .0350, y => WolfCoat(y), 12, 8);
            for (int k = 0; k < 74; k++) { double u = .2 + 2.6 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403 + .7) % 1); double[] p = neck.At(u, w), g = neck.Out(u, w); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(g[0] * .45, g[1] * .3 - .75, -.70)), g, .034 + .014 * Sculpt.Dice(k, 9793), .0085, On(u, w), .82 + .36 * Sculpt.Dice(k, 9794), 0); }
            foreach (int s in new[] { -1, 1 }) { Leg(m, .0340 * s, .0880, Longer(HPAW, 1.46, 1.02), y => Mix(WOLFPALE, WOLFFLANK, Ease(.05, .17, y)), WOLFPALE); Leg(m, .0360 * s, -.1080, Longer(HHOCK, 1.44, 1.05), y => Mix(WOLFPALE, WOLFFLANK, Ease(.05, .17, y)), WOLFPALE); }
            var at = new[] { C(0, .216, -.146), C(0, .206, -.176), C(0, .170, -.204), C(0, .126, -.218), C(0, .086, -.220) }; m.Stick(at, new[] { .0150, .0180, .0205, .0190, .0070 }, WOLFFLANK, t => 1, 9);
            for (int k = 0; k < 84; k++)
            {
                double t = (k + .5) / 84 * 3.8; int i = Math.Min(3, (int)t); double e = t - i, w = k * 2.4; var p = Mix(at[i], at[i + 1], e); var d = Sculpt.Unit(Sculpt.Less(at[i + 1], at[i])); var g = Sculpt.Unit(C(Math.Cos(w), -Math.Sin(w) * d[2], Math.Sin(w) * d[1]));
                Lock(m, Plus(p, g, .012), Sculpt.Unit(C(g[0] * .35 + d[0], g[1] * .35 + d[1], g[2] * .35 + d[2])), g, .036 + .012 * Sculpt.Dice(k, 9795), .0085, t > 3.1 ? WOLFGREY : Mix(WOLFFLANK, WOLFGREY, g[2] < -.2 ? .7 : 0), .85 + .35 * Sculpt.Dice(k, 9796), 0, true);
            }
        }
        static void WolfHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.014, .010, .026, .024, .028 }, { .004, .017, .0460, .0380, .0420 }, { .034, .018, .0510, .0400, .0450 }, { .064, .010, .0400, .0310, .0370 }, { .088, .001, .0265, .0205, .0260 }, { .122, -.003, .0215, .0165, .0200 }, { .150, -.005, .0185, .0140, .0165 }, { .163, -.006, .0110, .0090, .0100 } });
            double[] In(double u, double w) { double s = Math.Sin(w); return Mix(WOLFPALE, Mix(WOLFFLANK, WOLFGREY, Ease(.45, .85, s) * Ease(5.6, 4.0, u)), Ease(-.05, .42, s + .16 * Math.Sin(u * 2.4))); }
            h.Draw(m, 20, 4, In); Ball(m, 0, .0055, .1610, .0112, .0088, .0082, NOSEY);
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0290 * s, .0268, .0690, .0050, .0060, .0068, C(.60, .34, .040)); Ball(m, .0312 * s, .0268, .0712, .0034, .0042, .0044, C(.012, .010, .010)); Ball(m, .0326 * s, .0290, .0732, .0015, .0015, .0015, C(.9, .9, .9)); m.Stick(new[] { C(.0130 * s, -.0130, .1540), C(.0195 * s, -.0125, .1200), C(.0290 * s, -.0080, .0880) }, new[] { .0014, .0020, .0008 }, NOSEY, t => 1, 4);
                for (int k = 0; k < 13; k++) { double u = .8 + 1.7 * k / 12, w = -.95 + 1.15 * ((k * .618) % 1); w = s > 0 ? w : Math.PI - w; double[] p = h.At(u, w), g = h.Out(u, w); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(g[0] * .55, -.55, -.75)), g, .028 + .008 * Sculpt.Dice(k, 9797), .0070, In(u, w), .85 + .3 * Sculpt.Dice(k, 9798), 0); }
            }
            Ears(m, C(.0285, .0480, .0200), C(.22, 1, -.04), C(.24, .05, 1), .0520, .0180, WOLFGREY, C(.42, .33, .27));
        }
    }
}
