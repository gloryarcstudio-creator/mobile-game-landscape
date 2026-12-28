// Step U1062: what the town hall, the store, the bank at the port and the houses of the lumberjacks, gatherers and fishers have besides a settler's house (Core/Cottages lays their tiles and boards):
// a clock on three sides of the hall's tower, a bell in its belfry and a gilded cock; a pile of split logs, baskets of fruit, a net hung out to dry, crates, casks, a crane, and a painted sign for each trade.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Workplaces
    {
        // how each model is turned from the axes
        static readonly Dictionary<string, double> TURNS = new Dictionary<string, double> { ["hall"] = -.1000, ["lumber"] = -.2793, ["gather"] = .3665, ["fisher"] = .0800, ["store"] = -.1300, ["portbank"] = .1500 };
        // the kind of a model of village455.bytes (bld_lumber2: lumber), or null
        public static string Kind(string key) { if (key == null || !key.StartsWith("bld_", StringComparison.Ordinal)) return null; string k = key.Substring(4); if (k.EndsWith("2")) k = k.Substring(0, k.Length - 1); return TURNS.ContainsKey(k) ? k : null; }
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
        static void Tradesign(Sculpt m, double[] wall, string kind) => Hanging(m, wall, C(1, 0, 0), .175, .062, kind == "fisher" || kind == "portbank" ? LAGOON : SIGNCREAM, OAKEN, (b, y) =>
        {
            y += .0012; switch (kind)
            {
                case "lumber": Emblem(b, y, OAKEN, -.007, -.044, .007, -.044, .007, -.024, -.007, -.024); for (int k = 0; k < 3; k++) Emblem(b, y + .0005 * (k + 1), Lit(LEAFGREEN, .8 + .25 * k), -.036 + .008 * k, -.028 + .021 * k, .036 - .008 * k, -.028 + .021 * k, 0, .008 + .020 * k); break;
                case "gather": Emblem(b, y, C(.760, .080, .050), Rounded(-.006, -.010, .029, .027)); Emblem(b, y + .0005, C(.930, .420, .300), Rounded(-.016, .000, .007, .009, 7)); Emblem(b, y + .0006, OAKEN, -.008, .012, -.003, .012, .003, .032, -.002, .032); Emblem(b, y + .0008, LEAFGREEN, .001, .022, .014, .016, .034, .026, .018, .036); break;
                case "fisher": Emblem(b, y, SIGNCREAM, Rounded(.006, 0, .032, .017)); Emblem(b, y + .0005, SIGNCREAM, -.020, 0, -.046, .018, -.040, 0, -.046, -.018); Emblem(b, y + .0008, WROUGHT, Rounded(.024, .004, .004, .004, 7)); break;
                case "store": Emblem(b, y, HONEYWOOD, -.034, -.030, .034, -.030, .034, .028, -.034, .028); foreach (double z in new[] { -.024, -.001, .022 }) Emblem(b, y + .0005, OAKEN, -.034, z - .003, .034, z - .003, .034, z + .003, -.034, z + .003); foreach (int s in new[] { -1, 1 }) Emblem(b, y + .0008, DARKWOOD, s * .030 - .004, -.030, s * .030 + .004, -.030, s * .030 + .004, .028, s * .030 - .004, .028); break;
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

        // draws what only this trade has, and takes those parts out of the list; the rest is a house like the others
        static void Workplace(Sculpt m, string kind, List<Sculpt.Part> parts, List<int> rest, double deck, double[] trim)
        {
            int Rgb(Sculpt.Part q) => Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]); bool Is(double v, double like, double e = .004) => Math.Abs(v - like) < e; int seed = 9700; void Each(Predicate<Sculpt.Part> which, Action<Sculpt.Part> draw) { foreach (var q in parts.FindAll(which)) { seed += 11; draw(q); parts.Remove(q); } } void Stay(Sculpt.Part q) => rest.AddRange(q.At);
            // under every floor: braces from the posts to the boards
            Each(q => q.Faces == 18 && q.Hi[1] < deck && q.Half(0) > .10, q => { int s = q.Mid(0) > 0 ? 1 : -1; Slat(m, C(q.Mid(0) + s * q.Half(0) * .90, q.Lo[1] - .010, q.Mid(2)), C(q.Mid(0) - s * q.Half(0) * .90, q.Hi[1] - .030, q.Mid(2)), C(0, 0, 1), .0150, .0170, OAKEN, seed); });
            // posts with a rope about them; an awning stays, it has points at its edge; the pole of a pennant
            Each(q => q.Faces == 24 && q.Half(0) < .040 && Is(q.Half(1), .021, .002), q => { }); Each(q => q.Faces == 49, Stay);
            Each(q => q.Faces == 21 && q.Lo[1] > .9 && q.Half(0) < .03, q => { m.Stick(new[] { C(q.Mid(0), q.Lo[1], q.Mid(2)), C(q.Mid(0), q.Hi[1], q.Mid(2)) }, new[] { .0120, .0090 }, trim, t => 1, 7); Orb(m, C(q.Mid(0), q.Hi[1] + .010, q.Mid(2)), .0190, .0190, .0190, y => LEAFGOLD, 9, 6); });
            // corner posts that were left in rough wood
            Each(q => q.Faces == 12 && Rgb(q) == 0xE9C995 && q.Half(1) > .20 && q.Half(0) < .035 && q.Half(2) < .035, q => Beam(m, C(q.Mid(0), q.Mid(1), q.Mid(2)), C(.0215, q.Half(1), .0215), trim, seed, 1, .30));
            Each(q => q.Faces == 24 && Is(q.Half(0), q.Half(2), .002) && q.Half(0) < .055 && q.Half(1) > .25, q => Ropedpost(m, q.Mid(0), q.Mid(2), deck, q.Hi[1], q.Half(0) * .96, kind == "fisher" ? q.Hi[1] - .050 : Math.Min(q.Hi[1] - .16, deck + .36)));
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
                    foreach (var q in parts.FindAll(w => w.Faces == 12 && Is(w.Half(1), .015, .002) && w.Half(0) > .10 && w.Half(0) < .13 && w.Mid(1) > .4 && w.Mid(1) < .6)) Bloombox(m, q.Mid(0), q.Mid(1) - .036, q.Mid(2) + .030, .118, .0230, .0360, seed + 20); break;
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
            var at = kind == "lumber" || kind == "gather" ? parts.Find(q => q.Faces == 12 && q.Half(1) > .15 && Is(q.Half(0), .0235, .002) && q.Mid(0) > .2 && q.Mid(2) > .4) : null; if (at != null) Tradesign(m, C(at.Hi[0], at.Hi[1] - .075, at.Mid(2)), kind); if (kind == "store") { var near = parts.Find(q => q.Faces == 49); Tradesign(m, C(.420, .600, .575), kind); }
        }
    }
}
