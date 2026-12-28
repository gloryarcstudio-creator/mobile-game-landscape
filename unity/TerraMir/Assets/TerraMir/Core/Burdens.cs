// Step U1025: what the residents carry. On the page everyone who brings something to the store has the same box on the back, brown for wood, red for food. Now it is seen what it is: logs roped to
// a frame, a basket of stones, berries, fruit, vegetables, loaves or fish with their tails up, a sack of flour, a chair, boards on the shoulder, rolls of cloth in the arms. From ArtRevision 455 only;
// Runtime/FolkView draws them where the page's box is (Folk.PackCol), and the hands go where they are held. The shapes stand on the ground with the resident, y up, the face toward +z.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Burdens
    {
        public const string LOGS = "haul_logs", STONES = "haul_stones", BERRIES = "haul_berries", FRUIT = "haul_fruit", GREENS = "haul_greens", FISH = "haul_fish", LOAVES = "haul_loaves", FLOUR = "haul_flour", BOARDS = "haul_boards", CHAIR = "haul_chair", CLOTH = "haul_cloth";
        public static readonly string[] ALL = { LOGS, STONES, BERRIES, FRUIT, GREENS, FISH, LOAVES, FLOUR, BOARDS, CHAIR, CLOTH };

        // what f carries; null: nothing. Food is what their work gives; a fruit tree of the old garden gives three (Folk.FinishGather), a bush never more than two
        public static string Of(Folk.Person f)
        {
            if (f.CarryR == null) return f.Load && f.Role != null && Folk.PROC.TryGetValue(f.Role.T, out var pr) ? pr.In == "food" ? FLOUR : Plain(pr.In) : null; if (f.CarryR != "food") return Plain(f.CarryR);
            string at = f.Role?.T; return f.BayParcel || at == "fisher" ? FISH : at == "farm" ? GREENS : at == "bakery" ? LOAVES : f.CarryN > Folk.GAIN_BUSH ? FRUIT : BERRIES;
        }
        static string Plain(string r) => r == "wood" ? LOGS : r == "stone" ? STONES : r == "planks" ? BOARDS : r == "furn" ? CHAIR : r == "cloth" ? CLOTH : BERRIES;

        // where the hands are on it: at the straps before the chest, under the boards, under the rolls
        public static void Hold(string load, out Grips.At? right, out Grips.At? left)
        {
            if (load == BOARDS) { right = new Grips.At(-.1240, .2700, .0800); left = null; return; }
            double x = load == CLOTH ? .0850 : .0540, y = load == CLOTH ? .2360 : .2300, z = load == CLOTH ? .1200 : .0880; right = new Grips.At(-x, y, z); left = new Grips.At(x, y, z);
        }

        // what the resident's card says of it (Core/Doings); null: as on the page
        static readonly Dictionary<string, string> WORDS = new Dictionary<string, string> { { BERRIES, "ягоды" }, { FRUIT, "фрукты" }, { GREENS, "овощи" }, { FISH, "рыбу" }, { LOAVES, "хлеб" } };
        public static string Words(Folk.Person f)
        {
            string load = Of(f); if (load == null) return null; if (f.CarryR != null) return WORDS.TryGetValue(load, out string w) ? "несёт " + w + " на склад" : null;
            return f.Role.T == "sawmill" ? "несёт брёвна на лесопилку" : f.Role.T == "bakery" ? "несёт муку в пекарню" : f.Role.T == "carpenter" ? "несёт доски в столярную" : null;
        }

        internal static bool Shape(string load, Sculpt m)
        {
            switch (load)
            {
                case LOGS: Herds.LogHaul(m); return true;
                case STONES: Herds.StoneHaul(m); return true;
                case BERRIES: Herds.BerryHaul(m); return true;
                case FRUIT: Herds.FruitHaul(m); return true;
                case GREENS: Herds.GreenHaul(m); return true;
                case FISH: Herds.FishHaul(m); return true;
                case LOAVES: Herds.BreadHaul(m); return true;
                case FLOUR: Herds.FlourHaul(m); return true;
                case BOARDS: Herds.BoardHaul(m); return true;
                case CHAIR: Herds.ChairHaul(m); return true;
                case CLOTH: Herds.ClothHaul(m); return true;
            }
            return false;
        }
    }

    public static partial class Herds
    {
        static readonly double[] TANNED = { .300, .150, .060 }, FIELDSTONE = { .400, .385, .350 }, BLUEBERRY = { .080, .100, .340 }, RASPBERRY = { .560, .040, .160 }, SUNAPPLE = { .860, .560, .110 }, ROSYCHEEK = { .840, .260, .150 }, OXHEART = { .900, .300, .025 };
        const double AT_BACK = -.1470;                                       // the middle of a basket on the back

        // two leather straps: from the load over the shoulders, down before the chest and under the arms back to it. Each is a flat band that lies on them: where its middle runs and which way is outward there
        static void Straps(Sculpt m, double low = .1550)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double[][] way = { C(s * .0470, .2660, -.0960), C(s * .0490, .2880, -.0640), C(s * .0500, .2985, -.0180), C(s * .0510, .2930, .0270), C(s * .0520, .2690, .0605), C(s * .0530, .2350, .0750), C(s * .0550, .1980, .0765), C(s * .0660, .1720, .0610), C(s * .0820, .1600, .0280), C(s * .0870, low, -.0160), C(s * .0760, low - .0050, -.0640), C(s * .0600, low - .0080, -.0980) };
                double[][] face = { C(0, 1, .4), C(0, 1, -.3), C(s * .2, 1, 0), C(s * .2, 1, .6), C(s * .2, .5, 1), C(s * .3, .1, 1), C(s * .5, 0, 1), C(s * .8, 0, .7), C(s, 0, .3), C(s, 0, -.1), C(s, 0, -.4), C(s, .2, -.2) }; const int N = 22, LAST = 11;
                double[] At(double[][] of, double t) { double q = Math.Min(LAST - 1e-9, t * LAST); int k = (int)q; q -= k; double[] a = of[Math.Max(0, k - 1)], b = of[k], c = of[k + 1], d = of[Math.Min(LAST, k + 2)]; double F(int i) => b[i] + .5 * q * (c[i] - a[i] + q * (2 * a[i] - 5 * b[i] + 4 * c[i] - d[i] + q * (3 * (b[i] - c[i]) + d[i] - a[i]))); return C(F(0), F(1), F(2)); }
                Plate(m, 2, N, (u, t) => { double[] p = At(way, t), g = Sculpt.Unit(At(face, t)), along = Sculpt.Unit(Sculpt.Less(At(way, Math.Min(1, t + .02)), At(way, Math.Max(0, t - .02)))), side = Sculpt.Unit(Rounding.Cross(along, g)); return Plus(p, side, (s > 0 ? u - .5 : .5 - u) * .0140); }, (u, t) => .0016, (u, t, up) => Lit(TANNED, (Math.Abs(u - .5) > .3 ? .80 : 1.12) + .10 * Math.Sin(t * 9)));
                Posed(m, C(s * .0540, .2080, .0790), C(0, 1, 0), C(s * .2, 0, 1), q => { foreach (double x in new[] { -.0085, .0085 }) Beam(q, C(x, 0, 0), C(.0014, .0070, .0018), GILDING, 3, 1); foreach (double y in new[] { -.0062, .0062 }) Beam(q, C(0, y, 0), C(.0098, .0014, .0018), GILDING, 5, 1); });      // a buckle
            }
        }
        // a basket with a flat back, plaited of withies, and what lies in it: drawn from the middle of its foot; it is .15 high, .156 wide and .104 deep at the top
        const double BRIM = .1500;
        static void BackBasket(Sculpt m, int seed, Action<Sculpt> goods, double[] a = null, double[] b = null)
        {
            Posed(m, C(0, .1350, AT_BACK), C(0, 1, 0), C(0, 0, 1), q => { Basket(q, Squared(.0780, .0520, 0, BRIM, .18), 7, 15, a ?? WITHY, b ?? WITHYDARK, .0058, 0, 0, 0, seed); goods(q); }); Straps(m);
        }
        // so many places in a heap over the brim, from the middle outward
        static IEnumerable<double[]> Heaped(int many, double wide, double deep, double high) { for (int k = 0; k < many; k++) { double r = Math.Sqrt((k + .4) / many), w = k * 2.39996; yield return C(wide * r * Math.Cos(w), BRIM - .0080 + high * (1 - r * r), deep * r * Math.Sin(w)); } }

        // logs across a frame of poles, roped round
        static readonly double[][] STACKED = { new[] { .1640, -.1290, .0240 }, new[] { .1620, -.1740, .0225 }, new[] { .2080, -.1270, .0210 }, new[] { .2060, -.1690, .0215 }, new[] { .2490, -.1280, .0215 }, new[] { .2450, -.1670, .0185 }, new[] { .2860, -.1400, .0180 } };
        internal static void LogHaul(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(s * .0580, .1180, -.0960), C(s * .0540, .2300, -.0960), C(s * .0480, .3380, -.0990) }, new[] { .0072, .0070, .0062 }, HONEYWOOD, t => .92 + .1 * t, 7);
                m.Stick(new[] { C(s * .0580, .1330, -.0940), C(s * .0580, .1340, -.1500), C(s * .0580, .1440, -.2020) }, new[] { .0070, .0066, .0056 }, HONEYWOOD, t => .9, 7);
            }
            foreach (double y in new[] { .1400, .3220 }) m.Stick(new[] { C(-.0640, y, -.0960), C(.0640, y, -.0960) }, Even(2, .0056), Lit(HONEYWOOD, .9), t => 1, 6);
            for (int k = 0; k < STACKED.Length; k++) { var q = STACKED[k]; double half = .1360 - .0060 * (k / 2) + .0100 * Sculpt.Dice(k, 5), aside = .0200 * (Sculpt.Dice(k, 9) - .5); bool birch = k == 3 || k == 6; double[] bark = birch ? C(.700, .660, .580) : null; Timber(m, C(aside - half, q[0], q[1]), C(aside + half, q[0] + .003 * (k % 3 - 1), q[1]), q[2], q[2] * .94, 40 + k, birch ? (t, w) => Sculpt.Dice(Math.Round(t * 4), Math.Round(w * 2)) < .22 ? C(.120, .100, .090) : bark : (Func<double, double, double[]>)null, .05, 9); }
            // the rope lies as a rope does: round the outermost of them
            foreach (double x in new[] { -.0800, .0800 })
            {
                var way = new List<double[]>(); const int N = 26; for (int k = 0; k <= N; k++) { double w = 2 * Math.PI * (k % N) / N, dy = Math.Cos(w), dz = Math.Sin(w), far = -9; double[] at = null; foreach (var q in STACKED) { double d = q[0] * dy + q[1] * dz + q[2]; if (d > far) { far = d; at = C(x, q[0] + dy * (q[2] + .0040), q[1] + dz * (q[2] + .0040)); } } way.Add(at); }
                Rope(m, way, .0044, HEMPEN, 24);
            }
            Straps(m);
        }
        internal static void StoneHaul(Sculpt m) => BackBasket(m, 3301, q =>
        {
            int k = 0; foreach (var p in Heaped(9, .0540, .0290, .0300)) { double big = .0250 + .0060 * Sculpt.Dice(k, 11); Cobble(q, C(p[0], p[1] + .0040, p[2]), big, big * .80, big * .86, Mix(FIELDSTONE, k % 3 == 1 ? C(.46, .36, .26) : C(.30, .33, .36), .55 * Sculpt.Dice(k, 13)), 61 + k); k++; }
        }, C(.40, .235, .085), C(.24, .125, .042));
        internal static void BerryHaul(Sculpt m) => BackBasket(m, 3303, q =>
        {
            Turn(q, new[,] { { .0740, BRIM - .0220 }, { .0600, BRIM - .0020 }, { .0320, BRIM + .0120 }, { 0, BRIM + .0160 } }, 14, (k, w) => Lit(BLUEBERRY, .6 + .2 * Math.Sin(w * 3 + k)), null, .66);
            int n = 0; foreach (var p in Heaped(34, .0640, .0400, .0220)) { bool pink = Math.Sin(p[0] * 40 + p[2] * 25 + 1) > .1; double r = .0112 + .0024 * Sculpt.Dice(n, 17); var c = Lit(pink ? RASPBERRY : BLUEBERRY, .85 + .4 * Sculpt.Dice(n, 19)); Orb(q, C(p[0], p[1] + .0040, p[2]), r, r, r, y => Mix(Lit(c, .80 + .30 * y), C(.80, .72, .80), y > .6 ? .16 : 0), 7, 5); n++; }
            for (int k = 0; k < 5; k++) { double w = k * 1.257 + .5; Crowns.Blade(q, C(.0560 * Math.Cos(w), BRIM - .0020, .0340 * Math.Sin(w)), Sculpt.Unit(C(Math.Cos(w), .45, Math.Sin(w))), Sculpt.Unit(C(-.3 * Math.Cos(w), 1, -.3 * Math.Sin(w))), .0460, C(.160, .340, .070), .95 + .2 * Sculpt.Dice(k, 23)); }
        });
        internal static void FruitHaul(Sculpt m) => BackBasket(m, 3305, q => { int k = 0; foreach (var p in Heaped(11, .0560, .0310, .0260)) { bool pear = k % 4 == 2; Apple(q, C(p[0], p[1] + .0060, p[2]), .0215 + .0025 * Sculpt.Dice(k, 29), pear ? C(.62, .60, .130) : SUNAPPLE, pear ? SUNAPPLE : ROSYCHEEK, 71 + k); k++; } });
        internal static void GreenHaul(Sculpt m) => BackBasket(m, 3307, q =>
        {
            Fittings.Cabbage(q, .0300, BRIM - .0220, -.0060, .4, .92); Fittings.Gourd(q, C(-.0380, BRIM - .0140, -.0100), .0290, .8);
            for (int k = 0; k < 6; k++)      // carrots stand in it with their tops out
            {
                double x = -.0600 + .0230 * k + .006 * Sculpt.Dice(k, 31), z = k % 2 == 0 ? .0300 : .0220, lean = (x / .06) * .32; var up = Sculpt.Unit(C(lean, 1, .10 + .2 * Sculpt.Dice(k, 33))); var c = k == 2 || k == 5 ? C(.42, .060, .160) : OXHEART;
                Posed(q, C(x, BRIM - .0400, z), up, null, s => { Turn(s, new[,] { { 0, 0 }, { .0060, .0060 }, { .0105, .0360 }, { .0120, .0480 }, { .0085, .0550 }, { 0, .0560 } }, 8, (i, w) => Lit(c, i % 2 == 0 ? .86 : 1.06)); for (int i = 0; i < 4; i++) { double w = i * 1.57 + k; Crowns.Blade(s, C(0, .0540, 0), Sculpt.Unit(C(.42 * Math.Cos(w), 1, .42 * Math.Sin(w))), Sculpt.Unit(C(Math.Cos(w), -.3, Math.Sin(w))), .0500 + .0120 * Sculpt.Dice(i, k), C(.150, .360, .065), .95 + .2 * Sculpt.Dice(k, i)); } });
            }
        });
        internal static void FishHaul(Sculpt m) => BackBasket(m, 3309, q =>
        {
            for (int k = 0; k < 5; k++)      // heads down, their tails fanned out over the brim
            {
                double x = -.0480 + .0240 * k, z = k % 2 == 0 ? .0160 : -.0170, lean = x / .05 * .34; bool perch = k % 3 == 1; Posed(q, C(x, BRIM - .0100, z), C(k % 2 == 0 ? .35 : -.35, .1, 1), C(-lean, -1, z * 7), s => Fry(s, .0560, .0170, .0230, perch ? C(.20, .24, .070) : C(.10, .200, .270), perch ? C(.55, .52, .220) : C(.46, .60, .68), C(.88, .89, .86), perch ? C(.72, .26, .070) : C(.18, .28, .36), .0400, perch ? C(.14, .17, .050) : null));
            }
        }, C(.36, .215, .080), C(.21, .115, .038));
        internal static void BreadHaul(Sculpt m) => BackBasket(m, 3311, q =>
        {
            Rumple(q, C(0, BRIM - .0100, 0), .0760, .0170, .0500, CREAM, 81); double[] crust = C(.52, .245, .070), dark = C(.36, .160, .050);
            Loaf(q, C(-.0200, BRIM + .0040, .0230), .0420, .0230, .0240, crust, 3); Loaf(q, C(.0320, BRIM + .0020, -.0180), .0360, .0250, .0280, dark, 2); Loaf(q, C(-.0360, BRIM + .0020, -.0220), .0310, .0230, .0230, crust, 2);
            for (int k = 0; k < 2; k++) Posed(q, C(.0420 - .0260 * k, BRIM - .0300, .0140 - .0060 * k), C(.26 - .20 * k, 1, .10), null, s => Posed(s, C(0, .0640, 0), C(1, 0, 0), C(0, 0, 1), t => Loaf(t, C(0, 0, 0), .0760, .0150, .0150, C(.60, .310, .090), 4)));
        });
        // a full sack with an ear of wheat painted on it
        internal static void FlourHaul(Sculpt m)
        {
            Sack(m, C(0, .1240, -.1540), .0580, .2200, Math.PI, Mix(BURLAP, CREAM, .55)); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) Posed(m, C(s * .0095, .1840 + .0150 * k, -.2235), C(s * .55, 1, 0), C(0, 0, -1), q => Orb(q, C(0, 0, 0), .0052, .0105, .0030, y => SAFFRON, 7, 4)); Orb(m, C(0, .2500, -.2210), .0052, .0110, .0030, y => SAFFRON, 7, 4);
            m.Stick(new[] { C(0, .1600, -.2170), C(0, .2000, -.2240), C(0, .2440, -.2215) }, Even(3, .0022), SAFFRON, t => .9, 5); Rope(m, Shifted(Ring(.0175, .0175, 0, 14), C(0, .3050, -.1690)), .0036, HEMPEN, 9); Straps(m, .1650);
        }
        static List<double[]> Shifted(List<double[]> at, double[] by) { var all = new List<double[]>(); foreach (var p in at) all.Add(C(p[0] + by[0], p[1] + by[1], p[2] + by[2])); return all; }

        // four boards on the right shoulder, their fore end a little up, tied at two places
        internal static void BoardHaul(Sculpt m) => Posed(m, C(-.1260, .2860, -.0060), C(0, 1, -.075), C(0, .075, 1), q =>
        {
            const double H = .0048; for (int k = 0; k < 4; k++) Beam(q, C(.0030 * (Sculpt.Dice(k, 41) - .5) * 2, H + k * (2 * H + .0006), .0240 * (Sculpt.Dice(k, 43) - .5) * 2), C(.0265 - .0010 * (k % 2), H, .2760 - .0080 * k), Lit(k % 2 == 0 ? C(.62, .385, .165) : HONEYWOOD, .95 + .22 * Sculpt.Dice(k, 45)), 91 + k, 3, .35);
            double top = 4 * (2 * H + .0006), x = .0305, e = .0030; foreach (double z in new[] { -.1500, .1500 }) { var way = new List<double[]>(); foreach (var p in new[] { C(-x, -e, 0), C(0, -e, 0), C(x, -e, 0), C(x, top * .5, 0), C(x, top + e, 0), C(0, top + e, 0), C(-x, top + e, 0), C(-x, top * .5, 0), C(-x, -e, 0) }) way.Add(C(p[0], p[1], z)); Rope(q, way, .0040, HEMPEN, 12); Orb(q, C(.0100, top + e + .0020, z), .0075, .0050, .0065, y => Lit(HEMPEN, .9), 8, 5); }
        });
        // a chair with its back against theirs, a cushion on its seat
        internal static void ChairHaul(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(s * .0560, .0980, -.1040), C(s * .0560, .2000, -.1010), C(s * .0550, .3440, -.1080) }, new[] { .0068, .0076, .0064 }, HONEYWOOD, t => .94, 8); m.Stick(new[] { C(s * .0580, .0980, -.2010), C(s * .0560, .1960, -.1960) }, new[] { .0062, .0074 }, HONEYWOOD, t => .94, 8); Orb(m, C(s * .0550, .3490, -.1082), .0085, .0085, .0085, y => GILDING, 9, 6); m.Stick(new[] { C(s * .0570, .1420, -.1020), C(s * .0570, .1420, -.1985) }, Even(2, .0046), HONEYWOOD, t => .85, 6); }
            Beam(m, C(0, .2020, -.1490), C(.0650, .0062, .0560), HONEYWOOD, 101, 3, .4); m.Stick(new[] { C(-.0570, .1500, -.1985), C(.0570, .1500, -.1985) }, Even(2, .0046), HONEYWOOD, t => .85, 6);
            foreach (double y in new[] { .2520, .3080 }) Beam(m, C(0, y, -.1050), C(.0520, .0150, .0038), LAGOON, 105, 2, .5); Turn(m, new[,] { { 0, .2080 }, { .0480, .2080 }, { .0530, .2140 }, { .0500, .2220 }, { .0300, .2255 }, { 0, .2240 } }, 20, (k, w) => (int)Math.Round(w / (2 * Math.PI) * 20) % 4 < 2 ? CREAM : ROSYCHEEK); for (int k = m.Count - 120; k < m.Count; k++) m.Pos[k * 3 + 2] = -.1520 + m.Pos[k * 3 + 2] * .86;
            Straps(m, .1650);
        }
        // a roll of cloth from a to b: the turns of it at both ends, a stripe near each and three thin ones in the middle, all with clean edges
        static void ClothRoll(Sculpt m, double[] a, double[] b, double r, double[] c, double[] stripe)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); var row = new List<(double R, double Y, double[] C)>(); void Band(double r0, double y0, double r1, double y1, double[] paint) { row.Add((r0, y0, paint)); row.Add((r1, y1, paint)); }
            double[] at = { 0, .25, .42, .60, .76, 1 }, cut = { 0, .10, .17, .44, .46, .49, .51, .54, .56, .83, .90, 1 }; for (int k = 0; k < 5; k++) Band(r * at[k], 0, r * at[k + 1], 0, k % 2 == 0 ? Lit(c, .86) : Lit(stripe, .8)); for (int k = 0; k < 11; k++) Band(r, l * cut[k], r, l * cut[k + 1], k % 2 == 0 ? c : stripe); for (int k = 4; k >= 0; k--) Band(r * at[k + 1], l, r * at[k], l, k % 2 == 0 ? Lit(c, .86) : Lit(stripe, .8));
            var rows = new double[row.Count, 2]; for (int k = 0; k < row.Count; k++) { rows[k, 0] = row[k].R; rows[k, 1] = row[k].Y; } Posed(m, a, d, null, q => Turn(q, rows, 14, (k, w) => row[k].C));
        }
        // three of them across the arms
        internal static void ClothHaul(Sculpt m)
        {
            double[] rose = C(.720, .300, .300); ClothRoll(m, C(-.1220, .2680, .1210), C(.1160, .2680, .1210), .0225, rose, CREAM); ClothRoll(m, C(-.1140, .2680, .1680), C(.1240, .2680, .1680), .0225, C(.050, .340, .350), CREAM); ClothRoll(m, C(-.1100, .3080, .1450), C(.1120, .3080, .1450), .0215, CREAM, SAFFRON);
        }
    }
}
