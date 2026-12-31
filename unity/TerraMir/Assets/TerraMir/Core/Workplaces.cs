// Step U1062: what the town hall, the store, the bank at the port and the houses of the lumberjacks, gatherers and fishers have besides a settler's house (Core/Cottages lays their tiles and boards):
// a clock on three sides of the hall's tower, a bell in its belfry and a gilded cock; a pile of split logs, baskets of fruit, a net hung out to dry, crates, casks, a crane, and a painted sign for each trade.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Workplaces
    {
        // how each model is turned from the axes
        static readonly Dictionary<string, double> TURNS = new Dictionary<string, double> { ["hall"] = -.1000, ["lumber"] = -.2793, ["gather"] = .3665, ["fisher"] = .0800, ["store"] = -.1300, ["portbank"] = .1500, ["market"] = -.0900, ["teahouse"] = -.0900 };
        // the kind of a model of village455.bytes (bld_lumber2: lumber), or null
        public static string Kind(string key) { if (key == null || !key.StartsWith("bld_", StringComparison.Ordinal)) return null; string k = key.Substring(4); if (k.EndsWith("2")) k = k.Substring(0, k.Length - 1); return TURNS.ContainsKey(k) ? k : null; }
        // the market's goods and the tables of the tea house were drawn before (Core/Fittings): those parts go first
        public static bool Dressed(string kind) => kind == "market" || kind == "teahouse";
        public static double Turn(string kind) => TURNS[kind];
        public static ICollection<string> Kinds => TURNS.Keys;
    }

    public static partial class Herds
    {
        static readonly double[] NETCORD = { .600, .500, .300 }, BUOYCORK = { .840, .240, .060 }, SIGNCREAM = { .900, .800, .560 };

        // a flat shape on a sign: its corners in order, seen from +y
        static void Emblem(Sculpt b, double y, double[] c, params double[] xz)
        {
            int n = xz.Length / 2, f = b.Count; double way = 0; for (int k = 0; k < n; k++) { int e = (k + 1) % n; way += xz[k * 2] * xz[e * 2 + 1] - xz[e * 2] * xz[k * 2 + 1]; } for (int k = 0; k < n; k++) b.Corner(C(xz[k * 2], y, xz[k * 2 + 1]), C(0, 1, 0), c, 1); for (int k = 1; k + 1 < n; k++) if (way > 0) b.Face(f, f + k + 1, f + k); else b.Face(f, f + k, f + k + 1);
        }
        static double[] Rounded(double x, double z, double rx, double rz, int n = 12) { var p = new double[n * 2]; for (int k = 0; k < n; k++) { double a = 2 * Math.PI * k / n; p[k * 2] = x + rx * Math.Cos(a); p[k * 2 + 1] = z + rz * Math.Sin(a); } return p; }
        // the sign of a trade, hung from wall toward +z
        static void Tradesign(Sculpt m, double[] wall, string kind) => Hanging(m, wall, C(1, 0, 0), .175, .062, kind == "fisher" || kind == "portbank" || kind == "teahouse" ? LAGOON : SIGNCREAM, OAKEN, (b, y) =>
        {
            y += .0012; switch (kind)
            {
                case "lumber": Emblem(b, y, OAKEN, -.007, -.044, .007, -.044, .007, -.024, -.007, -.024); for (int k = 0; k < 3; k++) Emblem(b, y + .0005 * (k + 1), Lit(LEAFGREEN, .8 + .25 * k), -.036 + .008 * k, -.028 + .021 * k, .036 - .008 * k, -.028 + .021 * k, 0, .008 + .020 * k); break;
                case "gather": Emblem(b, y, C(.760, .080, .050), Rounded(-.006, -.010, .029, .027)); Emblem(b, y + .0005, C(.930, .420, .300), Rounded(-.016, .000, .007, .009, 7)); Emblem(b, y + .0006, OAKEN, -.008, .012, -.003, .012, .003, .032, -.002, .032); Emblem(b, y + .0008, LEAFGREEN, .001, .022, .014, .016, .034, .026, .018, .036); break;
                case "fisher": Emblem(b, y, SIGNCREAM, Rounded(.006, 0, .032, .017)); Emblem(b, y + .0005, SIGNCREAM, -.020, 0, -.046, .018, -.040, 0, -.046, -.018); Emblem(b, y + .0008, WROUGHT, Rounded(.024, .004, .004, .004, 7)); break;
                case "store": Emblem(b, y, HONEYWOOD, -.034, -.030, .034, -.030, .034, .028, -.034, .028); foreach (double z in new[] { -.024, -.001, .022 }) Emblem(b, y + .0005, OAKEN, -.034, z - .003, .034, z - .003, .034, z + .003, -.034, z + .003); foreach (int s in new[] { -1, 1 }) Emblem(b, y + .0008, DARKWOOD, s * .030 - .004, -.030, s * .030 + .004, -.030, s * .030 + .004, .028, s * .030 - .004, .028); break;
                case "market": Emblem(b, y, C(.900, .330, .040), 0, -.044, .017, .012, .011, .022, -.011, .022, -.017, .012); foreach (double z in new[] { -.018, -.002 }) Emblem(b, y + .0005, C(.620, .180, .020), -.007, z, .004, z, .004, z + .003, -.007, z + .003); foreach (int s in new[] { -1, 0, 1 }) Emblem(b, y + .0006, LEAFGREEN, s * .004 - .004, .018, s * .004 + .004, .018, s * .019 + .004, .046, s * .019 - .004, .046); break;
                case "teahouse": Emblem(b, y, SIGNCREAM, -.030, .008, -.020, -.026, .014, -.026, .024, .008); Emblem(b, y + .0004, SIGNCREAM, .020, .002, .038, .002, .034, -.018, .015, -.018); Emblem(b, y + .0008, LAGOON, .021, -.003, .032, -.003, .029, -.013, .018, -.013); Emblem(b, y + .0008, C(.300, .110, .030), -.028, .006, -.026, .001, .020, .001, .022, .006); foreach (int s in new[] { -1, 1 }) Emblem(b, y + .0006, SIGNCREAM, s * .009 - .005, .015, s * .009 - .002, .015, s * .009 + .003, .027, s * .009 - .001, .040, s * .009 - .004, .040, s * .009, .027); break;
                default: Emblem(b, y, LEAFGOLD, Rounded(0, 0, .038, .038, 16)); Emblem(b, y + .0005, Lit(LEAFGOLD, .72), Rounded(0, 0, .029, .029, 16)); for (int k = 0; k < 5; k++) { double a = Math.PI / 2 + 2 * Math.PI * k / 5, e = .62; Emblem(b, y + .0010, SIGNCREAM, 0, 0, .010 * Math.Cos(a - e), .010 * Math.Sin(a - e), .024 * Math.Cos(a), .024 * Math.Sin(a), .010 * Math.Cos(a + e), .010 * Math.Sin(a + e)); } break;
            }
        });
        // the clock on a wall: a gilded rim, twelve strokes and two hands; g: the way out of the wall
        static void Towerclock(Sculpt m, double[] o, double[] g, double r) => Posed(m, o, g, C(0, 1, 0), q =>
        {
            Turn(q, new[,] { { r * 1.10, -.004 }, { r * 1.10, .0100 }, { r * 1.04, .0170 }, { r * .95, .0170 }, { r * .92, .0100 } }, 24, (k, w) => k < 2 ? OAKEN : LEAFGOLD); int f = q.Corner(C(0, .0090, 0), C(0, 1, 0), SIGNCREAM, 1.08); for (int k = 0; k < 24; k++) q.Corner(C(Math.Cos(2 * Math.PI * k / 24) * r * .94, .0090, Math.Sin(2 * Math.PI * k / 24) * r * .94), C(0, 1, 0), SIGNCREAM, .96); for (int k = 0; k < 24; k++) q.Face(f, f + 1 + (k + 1) % 24, f + 1 + k);
            void Stroke(double a, double from, double to, double wide, double y, double[] c) { double x = Math.Sin(a), z = Math.Cos(a); Emblem(q, y, c, x * from + z * wide, z * from - x * wide, x * to + z * wide * .6, z * to - x * wide * .6, x * to - z * wide * .6, z * to + x * wide * .6, x * from - z * wide, z * from + x * wide); }
            for (int k = 0; k < 12; k++) Stroke(Math.PI / 6 * k, r * (k % 3 == 0 ? .66 : .74), r * .86, k % 3 == 0 ? .0062 : .0036, .0096, k % 3 == 0 ? LAGOON : WROUGHT); Stroke(-Math.PI / 3 + .10, -r * .14, r * .48, .0062, .0104, WROUGHT); Stroke(Math.PI / 3, -r * .16, r * .74, .0046, .0110, WROUGHT); Orb(q, C(0, .0100, 0), .0100, .0060, .0100, y => LEAFGOLD, 8, 5);
        });
        // a round post with a rope wound about it
        static void Ropedpost(Sculpt m, double x, double z, double low, double top, double r, double rope)
        {
            m.Stick(new[] { C(x, low, z), C(x, low + (top - low) * .5, z), C(x, top, z) }, new[] { r * 1.06, r * .98, r * .90 }, PORCHWOOD, t => .80 + .12 * t, 9); Orb(m, C(x, top, z), r * 1.05, r * .55, r * 1.05, y => Lit(PORCHWOOD, 1.05), 9, 5); for (int k = -1; k <= 1; k++) Ornaments.Put(m, q => q.Stick(Ring(r * 1.02, r * 1.02, 0, 9), Even(10, .0078), Lit(NETCORD, k == 0 ? 1.05 : .92), t => 1, 5), C(x, rope + k * .0140, z), 1);
        }
        // a net between two posts, hung out to dry: meshes on a rope with corks
        static void Dryingnet(Sculpt m, double[] a, double[] b, double sag, double high, int cols, int rows)
        {
            double[] At(double u, double v) { double hang = sag * 4 * u * (1 - u); return C(a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u - hang - high * v * (.88 + .12 * Math.Cos(u * 9)), a[2] + (b[2] - a[2]) * u + .022 * Math.Sin(u * 11 + v * 2) * v); }
            void Cord(double u0, double v0, double u1, double v1) => m.Stick(new[] { At(u0, v0), At(u1, v1) }, new[] { .0034, .0034 }, NETCORD, t => 1, 3); for (int i = 0; i < cols; i++) for (int j = 0; j < rows; j++) { double u = (double)i / cols, w = (i + 1.0) / cols, v = (double)j / rows, z = (j + 1.0) / rows; if ((i + j) % 2 == 0) Cord(u, v, w, z); else Cord(w, v, u, z); }
            var line = new double[13][]; for (int k = 0; k < 13; k++) line[k] = At(k / 12.0, 0); m.Stick(line, Even(13, .0085), Lit(NETCORD, .82), t => 1, 6); for (int k = 0; k < 13; k++) line[k] = At(k / 12.0, 1); m.Stick(line, Even(13, .0055), Lit(NETCORD, .82), t => 1, 5);
            for (int k = 0; k < 6; k++) { var p = At((k + .5) / 6, 0); Orb(m, C(p[0], p[1] - .004, p[2]), .0270, .0190, .0190, y => k % 2 == 0 ? BUOYCORK : SIGNCREAM, 9, 6); }
        }
        // split logs in rows, their ends to the front
        static void Logpile(Sculpt m, double x, double y, double z0, double z1, int n, int rows, double r, int seed)
        {
            for (int j = 0; j < rows; j++) for (int k = 0; k < n - j; k++) { int id = j * 7 + k; double own = r * (.94 + .12 * Sculpt.Dice(id, seed)), at = x + (k + .5 * j - (n - 1) * .5) * r * 1.98, up = y + r * .92 + j * r * 1.72; Cordwood(m, C(at, up, z0 + .020 * Sculpt.Dice(id, seed + 1)), C(at, up, z1 + .020 * Sculpt.Dice(id, seed + 2)), own, seed + 3 + id); }
        }
        // a basket heaped with apples (0), berries (1) or cut flowers (2); the fine ones of the residents (Core/Larder) are too heavy for a house
        static void Fruitbasket(Sculpt m, double x, double y, double z, double size, int seed, int goods) => Ornaments.Put(m, q =>
        {
            Basket(q, Bowed(.0700, .0900, 0, .1600), 5, 10, WITHY, WITHYDARK, .0068, 0, 0, 0, seed); Turn(q, new[,] { { .0820, .1400 }, { .0560, .1560 }, { 0, .1620 } }, 10, (k, w) => goods == 0 ? C(.300, .060, .020) : goods == 1 ? C(.300, .012, .030) : BOXLEAF); int n = goods == 0 ? 10 : goods == 1 ? 24 : 9;
            for (int k = 0; k < n; k++)
            {
                double a = k * 2.39996 + seed, u = Math.Sqrt((k + .3) / n), r = (goods == 1 ? .072 : .060) * u, px = r * Math.Cos(a), pz = r * Math.Sin(a), up = .186 - .026 * u * u; if (goods == 2) { Shrubs.Bloom(q, C(px * 1.15, up + .016, pz * 1.15), Sculpt.Unit(C(Math.Cos(a) * u, 1, Math.Sin(a) * u)), .0340, 5, k % 3 == 0 ? PETALROSE : k % 3 == 1 ? PETALSUN : PETALMILK, k % 3 == 1 ? C(.62, .25, .03) : C(.94, .70, .14), .35, k); continue; }
                double size1 = goods == 0 ? .0265 : .0140; var c = goods == 0 ? k % 3 == 1 ? C(.840, .420, .060) : C(.720, .070, .035) : k % 4 == 0 ? C(.400, .020, .100) : C(.700, .030, .050); Orb(q, C(px, up - (goods == 1 ? .008 : 0), pz), size1, size1 * .92, size1, h => Lit(c, .88 + .22 * h), goods == 0 ? 8 : 6, goods == 0 ? 6 : 4); if (goods == 0 && u < .8) q.Stick(new[] { C(px, up + size1 * .7, pz), C(px + .004, up + size1 * 1.35, pz) }, new[] { .0022, .0016 }, OAKEN, t => 1, 4);
            }
        }, C(x, y, z), size, seed * .7);
        // the two leaves of a gate: boards, ledges, a brace, long hinges and a ring to pull; o: the middle, on the slab they hang before
        static void Storegate(Sculpt m, double[] o, double wide, double high, int seed)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double mid = o[0] + s * wide * .5, half = wide * .5 - .004; for (int k = 0; k < 4; k++) Tooth(m, C(mid - half + half * (2 * k + 1) / 4, o[1], o[2] + .0110), half / 4 - .0014, high, .0110, Lit(DOORWOOD, 1.02 + .34 * Sculpt.Dice(k + s * 5, seed))); foreach (double y in new[] { -.70, .70 }) Beam(m, C(mid, o[1] + high * y, o[2] + .0260), C(half * .97, .0170, .0060), Lit(DOORWOOD, 1.5), seed + s + (int)(y * 10), 1, .3);
                Slat(m, C(mid + s * half * .84, o[1] - high * .62, o[2] + .0250), C(mid - s * half * .84, o[1] + high * .62, o[2] + .0250), C(0, 0, 1), .0150, .0060, Lit(DOORWOOD, 1.4), seed + 9 + s); foreach (double y in new[] { -.70, .70 }) m.Stick(new[] { C(mid + s * half * .98, o[1] + high * y, o[2] + .0340), C(mid - s * half * .30, o[1] + high * y, o[2] + .0340) }, new[] { .0070, .0030 }, WROUGHT, t => 1.3, 5);
                Posed(m, C(o[0] + s * .0240, o[1] + .010, o[2] + .0270), C(0, 0, 1), C(0, 1, 0), q => q.Stick(Ring(.0150, .0150, 0, 9), Even(10, .0032), WROUGHT, t => 1.4, 4));
            }
        }
        // an oar that leans on a wall
        static void Leaningoar(Sculpt m, double[] foot, double[] top) { var d = Sculpt.Less(top, foot); m.Stick(new[] { foot, Plus(foot, d, .5), top }, new[] { .0105, .0095, .0085 }, HONEYWOOD, t => 1, 6); Posed(m, Plus(foot, d, .74), d, C(0, 0, 1), q => { Tooth(q, C(0, .080, 0), .0050, .0900, .0300, LAGOON); Tooth(q, C(0, .080, 0), .0056, .0120, .0306, SIGNCREAM); }); }

        // a board with sharp edges: a quarter of the triangles of a Beam, for wide floors
        static void Lightboard(Sculpt m, double[] o, double[] half, double[] c, int seed) { int from = m.Count; Tooth(m, o, half[0], half[1], half[2], c); Planks.Beam(m, from, o, half, c, seed + o[0] * 7 + o[2] * 29); }
        // boards across the floor of a festival ground
        internal static void Festivefloor(Sculpt m, Sculpt.Part q) { double hx = q.Half(0), top = q.Hi[1]; int n = (int)Math.Round(hx * 2 / .118); double w = hx / n; for (int k = 0; k < n; k++) Lightboard(m, C(q.Lo[0] + w * (2 * k + 1), top - .0115, q.Mid(2)), C(w - .0022, .0115, q.Half(2) + .010 * Sculpt.Dice(k, 9)), Lit(PORCHWOOD, .80 + .30 * Sculpt.Dice(k, 13)), 9790 + k); Inlay(m, q.Mid(0), top - .0200, q.Mid(2), hx - .004, q.Half(2) - .002, C(.120, .062, .028)); }
        // the stage, the benches and the counters of the festival grounds, put together out of boards
        internal static bool Festivewood(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12 || Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]) != 0xAE7954) return false; double x = q.Mid(0), z = q.Mid(2), hx = q.Half(0), hz = q.Half(2), low = q.Lo[1], top = q.Hi[1]; int seed = 9850 + (int)Math.Round(x * 40 + z * 90);
            if (hx > .5)
            {
                int n = (int)Math.Round(hx * 2 / .110); double w = hx / n; for (int k = 0; k < n; k++) Lightboard(m, C(q.Lo[0] + w * (2 * k + 1), top - .0110, z), C(w - .0026, .0110, hz), Lit(HONEYWOOD, .84 + .28 * Sculpt.Dice(k, 9851)), 9860 + k); double mid = (low + top - .022) / 2, tall = (top - .022 - low) / 2;
                int f = (int)Math.Round(hx * 2 / .080); double u = hx / f; foreach (int s in new[] { -1, 1 }) { for (int k = 0; k < f; k++) Tooth(m, C(q.Lo[0] + u * (2 * k + 1), mid, z + s * (hz - .018)), u - .0014, tall, .0080, Lit(PORCHWOOD, .78 + .22 * Sculpt.Dice(k, 9852 + s))); Beam(m, C(x + s * (hx - .018), mid, z), C(.0080, tall, hz - .012), Lit(PORCHWOOD, .86), 9890 + s, 2, .2); } Beam(m, C(x, top - .034, z + hz - .005), C(hx - .006, .0110, .0050), SIGNCREAM, 9895, 1, .3); return true;
            }
            if (hz < .07)
            {
                foreach (int s in new[] { -1, 1 }) { Beam(m, C(x, top - .0100, z + s * hz * .52), C(hx, .0100, hz * .46), Lit(HONEYWOOD, .90 + .18 * Sculpt.Dice(s + 2, seed)), seed + s, 1, .3); Beam(m, C(x + s * (hx - .050), (low + top - .020) / 2, z), C(.0130, (top - .020 - low) / 2, hz * .84), Lit(PORCHWOOD, .92), seed + 5 + s, 2, .3); } Beam(m, C(x, low + (top - low) * .42, z), C(hx - .052, .0130, .0090), Lit(PORCHWOOD, .84), seed + 9, 1, .3); return true;
            }
            if (hz > .25) { foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Beam(m, C(x + a * (hx - .030), (low + top) / 2 - .008, z + b * (hz - .030)), C(.0170, (top - low) / 2 - .008, .0170), Lit(PORCHWOOD, .94), seed + a + 3 * b, 1, .3); Beam(m, C(x, top - .0080, z), C(hx, .0080, hz), Lit(HONEYWOOD, 1), seed, 2, .3); return true; }
            Stallboards(m, q, 0xC98A52, SIGNCREAM, seed); Beam(m, C(x, top - .0060, z), C(hx, .0060, hz), Lit(HONEYWOOD, 1), seed + 9, 1, .3); return true;
        }
        // upright boards round a counter, cream posts at its corners, a board to kick against
        static void Stallboards(Sculpt m, Sculpt.Part q, int rgb, double[] trim, int seed)
        {
            foreach (int s in new[] { -1, 1 }) for (int side = 0; side < 2; side++) { double half = side == 0 ? q.Half(0) : q.Half(2), at = side == 0 ? q.Mid(2) + s * (q.Half(2) + .0050) : q.Mid(0) + s * (q.Half(0) + .0050); int n = (int)Math.Round(half * 2 / .070); double w = half / n; for (int k = 0; k < n; k++) { double u = (side == 0 ? q.Mid(0) : q.Mid(2)) - half + w * (2 * k + 1); Tooth(m, side == 0 ? C(u, q.Mid(1), at) : C(at, q.Mid(1), u), side == 0 ? w - .0016 : .0060, q.Half(1), side == 0 ? .0060 : w - .0016, Workshops.Tint(rgb, .88 + .20 * Sculpt.Dice(k + side * 9, seed + s))); } if (side == 0) Beam(m, C(q.Mid(0), q.Lo[1] + .020, at + s * .0080), C(half + .010, .0190, .0070), trim, seed + s, 1, .3); }
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Tooth(m, C(q.Mid(0) + a * (q.Half(0) + .002), q.Mid(1), q.Mid(2) + b * (q.Half(2) + .002)), .0150, q.Half(1), .0150, trim);
        }
        // the boards of a counter's top, along x
        static void Countertop(Sculpt m, Sculpt.Part q, int seed) { int n = Math.Max(2, (int)Math.Round(q.Half(2) * 2 / .090)); double w = q.Half(2) / n; for (int k = 0; k < n; k++) Beam(m, C(q.Mid(0) + .006 * (Sculpt.Dice(k, seed) - .5), q.Mid(1), q.Lo[2] + w * (2 * k + 1)), C(q.Half(0), q.Half(1), w - .0014), Lit(HONEYWOOD, .86 + .26 * Sculpt.Dice(k, seed + 1)), seed + k, 2, .3); }
        // a parasol of striped cloth with a scalloped edge; o: the middle of its edge
        static void Teaparasol(Sculpt m, double[] o, double r, double high, double[] cloth)
        {
            const int N = 12, R = 4; for (int g = 0; g < N; g++)
            {
                double a0 = 2 * Math.PI * g / N, a1 = 2 * Math.PI * (g + 1) / N; var c = g % 2 == 0 ? cloth : SIGNCREAM; double[] P(double t, double w) { double a = a0 + (a1 - a0) * w, k = t * r * (1 - .035 * 4 * w * (1 - w) * t); return C(o[0] + Math.Cos(a) * k, o[1] + high * (1 - Math.Pow(t, 1.35)), o[2] + Math.Sin(a) * k); }
                foreach (int side in new[] { 1, -1 })
                {
                    int f = m.Count; for (int i = 0; i <= R; i++) for (int j = 0; j <= 2; j++) { double t = (double)i / R, w = j / 2.0, a = a0 + (a1 - a0) * w; var up = Sculpt.Unit(C(Math.Cos(a) * high * (.35 + t), r, Math.Sin(a) * high * (.35 + t))); m.Corner(Plus(P(t, w), up, side * .0016), C(up[0] * side, up[1] * side, up[2] * side), c, (side > 0 ? 1.04 : .66) * (j == 1 ? 1 : .93)); }
                    for (int i = 0; i < R; i++) for (int j = 0; j < 2; j++) { int k = f + i * 3 + j; if (side > 0) { if (i > 0) m.Face(k, k + 1, k + 3); m.Face(k + 1, k + 4, k + 3); } else { if (i > 0) m.Face(k, k + 3, k + 1); m.Face(k + 1, k + 3, k + 4); } }
                    int e = m.Count; for (int j = 0; j <= 4; j++) { double w = j / 4.0, a = a0 + (a1 - a0) * w, drop = .018 + .026 * Math.Sin(Math.PI * w); var p = P(1, w); var n = C(Math.Cos(a) * side, 0, Math.Sin(a) * side); m.Corner(Plus(p, n, .0014), n, c, side > 0 ? .98 : .66); m.Corner(Plus(C(p[0], p[1] - drop, p[2]), n, .0014), n, c, side > 0 ? .86 : .60); } for (int j = 0; j < 4; j++) { int k = e + j * 2; if (side > 0) { m.Face(k, k + 2, k + 1); m.Face(k + 2, k + 3, k + 1); } else { m.Face(k, k + 1, k + 2); m.Face(k + 2, k + 1, k + 3); } }
                }
            }
            Orb(m, C(o[0], o[1] + high + .012, o[2]), .0150, .0190, .0150, y => LEAFGOLD, 8, 6);
        }
        // a slate on an easel, with chalk on it
        static void Pricelist(Sculpt m, double[] o, double turn, int seed) => Posed(m, o, C(0, 1, 0), C(Math.Sin(turn), 0, Math.Cos(turn)), q =>
        {
            foreach (int s in new[] { -1, 1 }) { Slat(q, C(s * .082, 0, .050), C(s * .062, .270, -.010), C(0, 0, 1), .0100, .0090, HONEYWOOD, seed + s); Slat(q, C(s * .074, 0, -.080), C(s * .060, .262, -.018), C(0, 0, 1), .0080, .0070, OAKEN, seed + 3 + s); } Posed(q, C(0, .160, .0220), C(0, .975, -.222), C(0, .222, .975), v =>
            {
                Tooth(v, C(0, 0, 0), .0700, .0880, .0060, HONEYWOOD); Tooth(v, C(0, 0, .0040), .0610, .0790, .0040, C(.050, .085, .070)); for (int k = 0; k < 4; k++) { double y = .050 - .032 * k, l = .026 + .014 * Sculpt.Dice(k, seed); Tooth(v, C(-.012 - (.040 - l), y, .0082), l, .0030, .0006, SIGNCREAM); Tooth(v, C(.040, y, .0082), .0090, .0030, .0006, k % 2 == 0 ? C(.900, .420, .080) : SIGNCREAM); }
            });
        });
        // an open crate heaped with round fruit
        static void Fruitcrate(Sculpt m, double[] o, double turn, int seed, double[] one, double[] two, double r)
        {
            Crate(m, o, .098, .042, .072, turn, seed, true); double co = Math.Cos(turn), si = Math.Sin(turn); int nx = (int)Math.Floor(.170 / (r * 1.95)), nz = (int)Math.Floor(.118 / (r * 1.95)); for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++) { double u = (i - (nx - 1) * .5) * r * 1.95, v = (k - (nz - 1) * .5) * r * 1.95, up = .080 + .010 * Sculpt.Dice(i + 5 * k, seed); var c = Sculpt.Dice(i * 3 + k, seed + 1) < .7 ? one : two; Orb(m, C(o[0] + co * u + si * v, o[1] + up, o[2] - si * u + co * v), r, r * .92, r, h => Lit(c, .86 + .24 * h), 8, 6); }
        }

        // draws what only this trade has, and takes those parts out of the list; the rest is a house like the others
        static void Workplace(Sculpt m, string kind, List<Sculpt.Part> parts, List<int> rest, double deck, double[] trim)
        {
            int Rgb(Sculpt.Part q) => Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]); bool Is(double v, double like, double e = .004) => Math.Abs(v - like) < e; int seed = 9700; void Each(Predicate<Sculpt.Part> which, Action<Sculpt.Part> draw) { foreach (var q in parts.FindAll(which)) { seed += 11; draw(q); parts.Remove(q); } } void Stay(Sculpt.Part q) => rest.AddRange(q.At);
            // under every floor: braces from the posts to the boards
            Each(q => q.Faces == 18 && q.Hi[1] < deck && q.Half(0) > .10, q => { int s = q.Mid(0) > 0 ? 1 : -1; Slat(m, C(q.Mid(0) + s * q.Half(0) * .90, q.Lo[1] - .010, q.Mid(2)), C(q.Mid(0) - s * q.Half(0) * .90, q.Hi[1] - .030, q.Mid(2)), C(0, 0, 1), .0150, .0170, OAKEN, seed); });
            // posts with a rope about them; the pole of a pennant
            Each(q => q.Faces == 24 && q.Half(0) < .040 && Is(q.Half(1), .021, .002), q => { });
            Each(q => q.Faces == 21 && q.Lo[1] > .9 && q.Half(0) < .03, q => { m.Stick(new[] { C(q.Mid(0), q.Lo[1], q.Mid(2)), C(q.Mid(0), q.Hi[1], q.Mid(2)) }, new[] { .0120, .0090 }, trim, t => 1, 7); Orb(m, C(q.Mid(0), q.Hi[1] + .010, q.Mid(2)), .0190, .0190, .0190, y => LEAFGOLD, 9, 6); });
            // corner posts that were left in rough wood
            Each(q => q.Faces == 12 && Rgb(q) == 0xE9C995 && q.Half(1) > .20 && q.Half(0) < .035 && q.Half(2) < .035, q => Beam(m, C(q.Mid(0), q.Mid(1), q.Mid(2)), C(.0215, q.Half(1), .0215), trim, seed, 1, .30));
            Each(q => q.Faces == 24 && Is(q.Half(0), q.Half(2), .002) && q.Half(0) > .020 && q.Half(0) < .055 && q.Half(1) > .24, q => Ropedpost(m, q.Mid(0), q.Mid(2), deck, q.Hi[1], q.Half(0) * .96, kind == "fisher" ? q.Hi[1] - .050 : Math.Min(q.Hi[1] - .16, deck + .36)));
            // casks: the hoops go, the staves are drawn anew
            Each(q => q.Faces == 30 && q.Half(1) < .012 && Is(q.Half(0), q.Half(2), .012), q => { }); Each(q => q.Faces == 60 && Is(q.Half(1), .097, .006), q => Garrison.Cask(m, q.Mid(0), deck, q.Mid(2), q.Half(0) * .98, .190, seed));
            switch (kind)
            {
                case "hall":
                    Each(q => q.Faces == 72 || q.Faces == 15, q => { }); var tower = parts.Find(q => q.Faces == 12 && Is(q.Half(0), .206) && q.Half(1) > .40); var posts = parts.FindAll(q => q.Faces == 12 && Is(q.Half(0), q.Half(2), .002) && Is(q.Half(1), .135) && q.Lo[1] > 1.2); if (tower == null || posts.Count != 4) break;
                    double x = tower.Mid(0), z = tower.Mid(2), hx = tower.Half(0), hz = tower.Half(2), up = tower.Hi[1], top = posts[0].Hi[1]; foreach (var g in new[] { C(0, 0, 1), C(1, 0, 0), C(0, 0, -1) }) Towerclock(m, C(x + g[0] * (hx + .012), 1.385, z + g[2] * (hz + .012)), g, .102);
                    double px = posts.ConvertAll(q => q.Mid(0)).FindLast(v => v > x) - x, pz = posts.ConvertAll(q => q.Mid(2)).FindLast(v => v > z) - z; foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Beam(m, C(x + a * px, (up + top) / 2, z + b * pz), C(.0190, (top - up) / 2, .0190), trim, seed + a + 3 * b, 1, .3); posts.ForEach(q => parts.Remove(q));
                    Beam(m, C(x, up + .0060, z), C(hx + .022, .0110, hz + .022), trim, seed + 9, 1, .35); foreach (int s in new[] { -1, 1 }) { Beam(m, C(x, up + .092, z + s * pz), C(px, .0090, .0100), trim, seed + 12 + s, 1, .3); Beam(m, C(x + s * px, up + .092, z), C(.0100, .0090, pz), trim, seed + 15 + s, 1, .3); for (int k = -1; k <= 1; k++) { Spindle(m, x + k * px * .50, z + s * pz, up + .016, up + .084, .0080, trim); Spindle(m, x + s * px, z + k * pz * .50, up + .016, up + .084, .0080, trim); } }
                    Belfrybell(m, C(x, top - .012, z)); Ornaments.Put(m, Gildedcock, C(x, 2.155, z), .92, Math.PI / 2 + .45);
                    foreach (var q in parts.FindAll(w => w.Faces == 12 && Is(w.Half(1), .015, .002) && w.Half(0) > .10 && w.Half(0) < .13 && w.Mid(1) > .4 && w.Mid(1) < .6)) { int way = q.Mid(2) < z ? -1 : 1; Bloombox(m, q.Mid(0), q.Mid(1) - .036, q.Mid(2) + way * .030, .118, .0230, .0360, seed + 20, way); } break;
                case "lumber":
                    Each(q => q.Faces == 24 && Is(q.Half(0), .051) && q.Half(2) > .10, q => { }); Logpile(m, -.395, deck, .315, .530, 4, 3, .0360, 9731); bool big = parts.Exists(q => q.Faces == 59);
                    if (!big) { Ornaments.Log(m, C(.590, deck - .010, .060), C(.590, deck + .125, .060), .0800, 9741); var d = Sculpt.Unit(C(-.42, -.55, -.72)); double size = .80; Ornaments.Put(m, w => Posed(w, C(-d[0] * .30, -d[1] * .30, -d[2] * .30), C(-.28, .83, -.47), d, SplittingAxe), C(.594, deck + .150, .064), size); for (int k = 0; k < 7; k++) { double a = k * 2.4, l = .10 + .06 * Sculpt.Dice(k, 9742); Tooth(m, C(.590 + Math.Cos(a) * l, deck + .004, .060 + Math.Sin(a) * l * 1.3), .0110, .0035, .0060, Lit(HONEYWOOD, .9 + .3 * Sculpt.Dice(k, 9743))); } }
                    break;
                case "gather":
                    Each(q => q.Faces == 59 && q.Half(0) < .09 || q.Faces == 27 && q.Half(0) > .10 || q.Faces == 27 && q.Mid(1) > .30, q => { }); bool wide = parts.Exists(q => q.Faces == 59); Fruitbasket(m, -.500, deck, .490, 1.04, 9751, 0); Fruitbasket(m, -.290, deck, .505, .96, 9752, 1); if (!wide) { Fruitbasket(m, .420, deck, .480, 1.04, 9753, 2); }
                    break;
                case "fisher":
                    Each(q => q.Faces == 15 && q.Mid(2) > .4 || q.Faces == 60 || q.Faces == 18 && q.Hi[1] > .8 && q.Half(0) < .04, q => { }); Dryingnet(m, C(-.570, .960, .451), C(.506, .960, .451), .085, .300, 16, 6); Ornaments.Put(m, Fishcrate, C(.440, deck, .170), 1, .25); Leaningoar(m, C(-.500, deck, .200), C(-.525, deck + .470, .112)); Leaningoar(m, C(-.420, deck, .205), C(-.385, deck + .460, .112)); break;
                case "store":
                    var slab = parts.Find(q => q.Faces == 12 && Rgb(q) == 0x214E68 && q.Half(1) > .2); if (slab != null) { Each(q => q.Faces == 12 && Is(q.Half(1), .240) && Rgb(q) == 0xB37A4E, q => { }); Storegate(m, C(slab.Mid(0), slab.Mid(1), slab.Hi[2]), slab.Half(0) * .96, slab.Half(1) * .96, 9761); foreach (int s in new[] { -1, 1 }) Beam(m, C(slab.Mid(0) + s * (slab.Half(0) + .008), slab.Mid(1), slab.Hi[2] + .010), C(.0190, slab.Half(1) + .006, .0180), trim, 9765 + s, 2, .3); Beam(m, C(slab.Mid(0), slab.Hi[1] + .014, slab.Hi[2] + .012), C(slab.Half(0) + .040, .0190, .0210), trim, 9768, 1, .3); }
                    goto case "crates";
                case "crates":
                    Each(q => q.Faces == 24 && Is(q.Half(1), .200) && q.Half(0) > .10 && q.Half(0) < .20, q => { Crate(m, C(q.Mid(0), q.Lo[1], q.Mid(2)), .128, .098, .114, 0, seed, false); Crate(m, C(q.Mid(0) + .006, q.Lo[1] + .205, q.Mid(2) + .004), .118, .092, .106, .22, seed + 5, false); });
                    Each(q => q.Faces == 12 && Is(q.Half(1), .100) && q.Half(0) > .07 && q.Half(0) < .17 && Rgb(q) == 0xF8DAA0, q => Crate(m, C(q.Mid(0), q.Lo[1], q.Mid(2)), q.Half(0) * .94, .096, q.Half(2) * .94, 0, seed, false)); Each(q => q.Faces == 12 && Is(q.Half(1), .105) && q.Half(0) < .04 && Rgb(q) == 0x167D82, q => { }); break;
                case "market":
                    foreach (var q in parts.FindAll(w => w.Faces == 12 && Is(w.Half(1), .155) && w.Half(0) > .20)) { parts.Remove(q); Stay(q); Stallboards(m, q, Rgb(q), trim, seed += 5); }
                    Each(q => q.Faces == 12 && Is(q.Half(1), .025, .002) && q.Half(0) > .25, q => Countertop(m, q, seed)); Fruitcrate(m, C(-.420, deck, .455), .10, 9811, C(.760, .090, .040), C(.880, .460, .070), .0245); Fruitcrate(m, C(.400, deck, .460), -.14, 9812, C(.880, .400, .040), C(.930, .620, .100), .0290); Pricelist(m, C(-.150, deck, .560), .20, 9813); break;
                case "teahouse":
                    Each(q => q.Faces == 12 && Is(q.Half(1), .074) && Is(q.Half(0), q.Half(2), .002) && q.Lo[1] > .7, q => Teaparasol(m, C(q.Mid(0), q.Lo[1] + .012, q.Mid(2)), q.Half(0) * 1.02, q.Half(1) * 1.9, Rgb(q) == 0x35B9B0 || q.Col[2] > q.Col[0] ? Lit(LAGOON, 1.1) : C(.850, .230, .120)));
                    var shelf = parts.Find(q => q.Faces == 12 && Is(q.Half(1), .023, .002) && q.Half(0) > .25 && q.Half(2) < .12); if (shelf != null) { parts.Remove(shelf); Countertop(m, shelf, 9821); Counterurn(m); Fairylights(m); for (int k = 0; k < 2; k++) { double jx = shelf.Mid(0) - .225 + .090 * k, r = .0230 + .0040 * Sculpt.Dice(k, 9822), h = .058 + .020 * Sculpt.Dice(k, 9823); var glaze = k % 3 == 0 ? LAGOON : k % 3 == 1 ? C(.800, .250, .080) : SIGNCREAM; Ornaments.Put(m, w => Turn(w, new[,] { { r * .80, 0 }, { r, h * .16 }, { r, h * .74 }, { r * .72, h * .88 }, { r * .72, h * .92 }, { r * .86, h * .93 }, { r * .84, h * 1.06 }, { r * .22, h * 1.10 }, { r * .24, h * 1.22 }, { 0, h * 1.26 } }, 8, (i, a) => i < 3 ? glaze : i < 5 ? Lit(glaze, .8) : HONEYWOOD), C(jx, shelf.Hi[1], shelf.Mid(2) - .010), 1); } }
                    break;
                case "portbank":
                    var vault = parts.Find(q => q.Faces == 12 && Rgb(q) == 0x427B86); var coin = parts.Find(q => q.Faces == 36);
                    if (vault != null && coin != null)
                    {
                        parts.Remove(vault); parts.Remove(coin); double vx = vault.Mid(0), vy = vault.Mid(1), vz = vault.Hi[2], w = .152, h = .284; vy += .012; foreach (int s in new[] { -1, 1 }) { Tooth(m, C(vx + s * w * .5, vy, vz), w * .5 - .003, h, .0130, Lit(LAGOON, s > 0 ? .95 : 1)); Beam(m, C(vx + s * (w + .018), vy, vz + .004), C(.0200, h + .010, .0200), trim, 9771 + s, 2, .3); }
                        Beam(m, C(vx, vy + h + .024, vz + .006), C(w + .046, .0200, .0240), trim, 9774, 1, .3); foreach (double y in new[] { -.72, 0, .72 }) { Beam(m, C(vx, vy + h * y, vz + .0160), C(w * .98, .0120, .0050), LEAFGOLD, 9775, 1, .3); for (int k = 0; k < 6; k++) Orb(m, C(vx + w * (-.85 + .34 * k), vy + h * y, vz + .0210), .0058, .0058, .0050, e => Lit(LEAFGOLD, 1.1), 6, 4); }
                        Posed(m, C(vx, vy + .010, vz + .0160), C(0, 0, 1), C(0, 1, 0), q => { Turn(q, new[,] { { .0640, 0 }, { .0640, .0140 }, { .0580, .0180 }, { .0520, .0180 }, { .0500, .0130 }, { 0, .0130 } }, 20, (k, v) => k == 4 || k == 5 ? Lit(LEAFGOLD, .80) : LEAFGOLD); for (int k = 0; k < 5; k++) { double a = Math.PI / 2 + 2 * Math.PI * k / 5, e = .62; Emblem(q, .0142, SIGNCREAM, 0, 0, .016 * Math.Cos(a - e), .016 * Math.Sin(a - e), .040 * Math.Cos(a), .040 * Math.Sin(a), .016 * Math.Cos(a + e), .016 * Math.Sin(a + e)); } });
                    }
                    // the crane: its arm and brace, the rope with a crate in a sling
                    Each(q => q.Faces == 24 && q.Half(0) > .10 && q.Lo[1] > 1 && q.Half(2) < .20, q => { Slat(m, C(.512, 1.2750, .3800), C(.232, 1.5450, .6720), C(0, 0, 1), .0230, .0230, Lit(PORCHWOOD, .90), 9781); Slat(m, C(.500, .9900, .3930), C(.318, 1.4350, .5810), C(0, 0, 1), .0150, .0150, Lit(PORCHWOOD, .78), 9782); Orb(m, C(.262, 1.4850, .6400), .0290, .0290, .0170, y => WROUGHT, 10, 7); }); Each(q => q.Faces == 21 && q.Lo[1] > .9, q => { });
                    Each(q => q.Faces == 18 && q.Half(1) > .30, q => m.Stick(new[] { C(q.Mid(0), .8300, q.Mid(2)), C(q.Mid(0), 1.4800, q.Mid(2)) }, new[] { .0070, .0070 }, NETCORD, t => 1, 6)); Each(q => q.Faces == 12 && Is(q.Half(1), .080) && Is(q.Half(0), .088) && q.Lo[1] > .4, q => { double cx = q.Mid(0), cz = q.Mid(2), up = q.Hi[1]; Crate(m, C(cx, q.Lo[1], cz), .086, .078, .082, .12, 9783, false); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(cx + a * .080, up + .004, cz + b * .076), C(cx, .8300, cz) }, new[] { .0048, .0048 }, NETCORD, t => .95, 4); m.Stick(new[] { C(cx, .8650, cz), C(cx + .012, .8350, cz), C(cx + .004, .8160, cz), C(cx - .010, .8260, cz) }, new[] { .0060, .0060, .0050, .0025 }, WROUGHT, t => 1.4, 5); }); Each(q => q.Faces == 12 && Is(q.Half(1), .082, .003) && q.Half(0) < .03 && q.Lo[1] > .4, q => { });
                    // the shutters of its window
                    Each(q => q.Faces == 12 && Rgb(q) == 0x97CFB4, q => { }); Each(q => q.Faces == 12 && Rgb(q) == 0xED7256 && Is(q.Half(1), .115), q => Louvred(m, C(q.Mid(0), q.Mid(1), q.Mid(2)), C(0, 0, 1), q.Half(0) * 1.05, q.Half(1), 0xED7256, seed)); goto case "crates";
            }
            var at = kind == "lumber" || kind == "gather" ? parts.Find(q => q.Faces == 12 && q.Half(1) > .15 && Is(q.Half(0), .0235, .002) && q.Mid(0) > .2 && q.Mid(2) > .4) : null; if (at != null) Tradesign(m, C(at.Hi[0], at.Hi[1] - .075, at.Mid(2)), kind); if (kind == "store") Tradesign(m, C(.420, .600, .575), kind); if (kind == "market") Tradesign(m, C(.704, .800, .484), kind); if (kind == "teahouse") Tradesign(m, C(.146, .545, .373), kind);
        }
    }
}
