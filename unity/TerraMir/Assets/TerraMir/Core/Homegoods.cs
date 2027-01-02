// Step U1200: what the joiner (Core/Joiners) and the weaver (Core/Weavers) make is seen in the houses. A piece of furniture and a piece of cloth make the settlement cosier, up to two of each for a house
// (Construction.Comfort); now they stand there: the first furniture is a pair of painted chairs at the tea table, the second paints the chest; the first cloth is a runner along the room, the second a
// striped blanket over the foot of the bed, and a hanging where a wall has room for it.
using System;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        // how many of the things that were made came to a house, two at most: each house has its first before any has a second
        public static int Share(int made, int houses, int nth) => nth < 0 || nth >= houses ? 0 : Math.Max(0, Math.Min(2, (made - nth - 1 + houses) / houses));
        // the same room with what has come to it
        public static Plan Furnished(Plan p, Construction town, Building b)
        {
            if (p != null && p.Round) { var hut = p.With(p.Furn, p.Cloth, p.Gifts); hut.Taste = b.Taste; return hut; } if (p != null && p.Class) { var hall = p.With(0, 0); hall.Taste = b.Taste; return hall; } if (p == null || !p.Lived) return p; int n = 0, nth = -1; foreach (var o in town.List) if (o.T == "house" && o.Done) { if (o == b) nth = n; n++; } var q = p.With(Share((int)town.Stock.Furn, n, nth), Share((int)town.Stock.Cloth, n, nth), b.Gifts); q.Taste = b.Taste; q.Pot = Claypot.Read(b.Pot); q.Posy = Ownbed.Read(b.Posy); q.Pic = b.Pic > 0; q.Common = Orders.Fashion(town); return q;
        }
        // step U1210: what the neighbours gave at the housewarming and is seen in this room, in words; "": nothing
        static readonly string[] GIVEN = { "хлеб-соль", "цветы", "котёнка", "лоскутное одеяло" };
        public static string Presents(Plan p)
        {
            if (p == null || !p.Lived) return ""; var had = new System.Collections.Generic.List<string>(); for (int k = p.Small ? 2 : 0; k < GIVEN.Length; k++) if (p.Given(k)) had.Add(GIVEN[k]); int n = had.Count; return n == 0 ? "" : "Соседи подарили на новоселье " + (n == 1 ? had[0] : string.Join(", ", had.GetRange(0, n - 1)) + " и " + had[n - 1]);
        }
        // whence the new things are, told when somebody looks in
        public static string Whence(Plan p) { string wood = p.Small || p.Furn < 1 ? "" : p.Furn < 2 ? "Крашеные стулья" : "Крашеные стулья и сундук", cloth = p.Cloth < 1 ? "" : p.Cloth < 2 ? "половик" : "половик и плед"; return wood != "" && cloth != "" ? wood + " сделали в столярной, а " + cloth + " соткали в ткацкой" : wood != "" ? wood + " сделали в столярной" : cloth != "" ? char.ToUpper(cloth[0]) + cloth.Substring(1) + " соткали в ткацкой" : ""; }
        internal const double RUNNERWIDE = .034;
        internal static double RunnerW(Plan p) => p.Small ? -p.B + 2 * BEDWIDE + .155 : (p.B - .330 - p.B + 2 * BEDWIDE + .008) / 2 - .012;
    }

    public static partial class Herds
    {
        // the chairs at the table: the joiner's own, as big as the stools they take the place of
        public const double TEACHAIR = 1.25;
        static void Teachairs(Sculpt m, Rooms.Plan p)
        {
            double u = Rooms.TableU(p), w = Rooms.TableW(p); foreach (int s in new[] { -1, 1 }) { int liked = Homestyle.Of(p, Homestyle.Part.Chairs), stain = liked > 0 ? liked - 1 : (p.Seed + (s < 0 ? 0 : 1 + p.Seed / 4 % 3)) % STAINS.Length; Ornaments.Put(m, q => Paintedchair(q, stain), C(u + s * .3200, 0, w), TEACHAIR, -s * Math.PI / 2); }
        }

        // the chest painted anew: a wreath on its front, a border of dots, corners of another colour
        static void Paintedchest(Sculpt m, Rooms.Plan p)
        {
            double z = Rooms.ChestW(p), face = p.X * (p.A - .062 - .0552); var g = C(-p.X, 0, 0); double[] At(double y, double s) => C(face, y, z + s);
            foreach (int e in new[] { -1, 1 })
            {
                double c = e * .0420; for (int k = 0; k < 10; k++) { double a = 2 * Math.PI * k / 10; Dab(m, At(.074 + .026 * Math.Sin(a), c + .022 * Math.Cos(a)), g, .0056, Lit(LEAFGREEN, k % 2 == 0 ? 1.5 : 1.1)); }
                for (int k = 0; k < 5; k++) { double a = Math.PI * (.5 + .4 * k); Dab(m, Plus(At(.074 + .026 * Math.Sin(a), c + .022 * Math.Cos(a)), g, .0008), g, .0066, k % 2 == 0 ? BUTTERCUP : CHINA); Dab(m, Plus(At(.074 + .026 * Math.Sin(a), c + .022 * Math.Cos(a)), g, .0014), g, .0026, ROOMROSE); }
            }
            for (int k = 0; k < 15; k++) foreach (double y in new[] { .0260, .1200 }) Dab(m, At(y, -.0940 + .0134 * k), g, .0038, k % 2 == 0 ? BUTTERCUP : CHINA);
        }

        // the runner lies along the room from the wall to the stove's side
        static void Homerunner(Sculpt m, Rooms.Plan p) => Runner(m, p.Small ? 0 : -p.X * .070, Rooms.RunnerW(p), p.A - (p.Small ? .090 : .170), Rooms.RUNNERWIDE, Likedrug(p, 0));

        // a striped blanket over the foot of the bed: the colours of its stripes (Roomquilt lays it)
        static double[][] Plaid(Rooms.Plan p) { var d = RUGS[Likedrug(p, 2)]; double[] a = Evening.Lin(d[0]), pale = Evening.Lin(d[1]), c = Evening.Lin(d[2]); return new[] { a, a, pale, c, pale, a, a }; }

        // a free piece of wall, as near to `want` as there is one: not over a window, the stove, nor within `apart` of what hangs at `other`
        static double Wallfree(Rooms.Plan p, int side, double hs, double want, double other = double.NaN, double apart = 0)
        {
            double half = (side < 2 ? p.B : p.A) - hs - .02; for (double d = 0; d < 1; d += .02) foreach (int e in new[] { 1, -1 })
            {
                double s = want + d * e; if (Math.Abs(s) > half || p.Holes[side].Exists(h => s + hs > h[0] - .045 && s - hs < h[1] + .045) || side == 2 && Math.Abs(s - p.Door) < hs + .13 || side == 3 && Math.Sign(s) == p.X && Math.Abs(s) + hs > p.A - Rooms.STOVE * 2 - .02 || Math.Abs(s - other) < apart) continue; return s;
            }
            return double.NaN;
        }
        // where the woven hanging is: over the bed beside the shelf with the plates, or on the wall by the table beside the clock; null: nowhere
        public const double HUNGWIDE = .118, HUNGLOW = .246, HUNGTOP = .432;
        public static (int side, double s)? Hungspot(Rooms.Plan p)
        {
            double s = Wallfree(p, 3, HUNGWIDE, Rooms.BedU(p), Wallfree(p, 3, .10, 0), HUNGWIDE + .122); if (!double.IsNaN(s)) return (3, s); int far = p.X > 0 ? 1 : 0;
            s = Wallfree(p, far, HUNGWIDE, -p.B * .4, Wallfree(p, far, .055, p.B * .55), HUNGWIDE + .070); return double.IsNaN(s) ? null : (far, s);
        }
        // a rod with two knobs, the cloth with three diamonds between bands of stripes, a fringe
        static void Homehanging(Sculpt m, Rooms.Plan p, int side)
        {
            if (p.Cloth < 2 || !(Hungspot(p) is (int, double) at) || at.Item1 != side) return; double s0 = at.Item2, mid = (HUNGLOW + HUNGTOP) / 2, hy = (HUNGTOP - HUNGLOW) / 2; var dyes = RUGS[Likedrug(p, 1)]; double[] a = Evening.Lin(dyes[0]), pale = Evening.Lin(dyes[1]), c = Evening.Lin(dyes[2]);
            Wallpiece(m, p, side, s0 - HUNGWIDE, s0 + HUNGWIDE, HUNGLOW, HUNGTOP, .0060, (s, y) =>
            {
                double u = (s - s0) / HUNGWIDE, v = (y - mid) / hy, edge = Math.Max(Math.Abs(u), Math.Abs(v) * 1.0); if (edge > .90) return Lit(a, .85); if (Math.Abs(u) > .80) return c; if (Math.Abs(u) > .72) return pale;
                double d = Math.Abs(((u / .72 + 1) * 1.5 % 1 + 1) % 1 - .5) * 2 + Math.Abs(v) / .74; return d < .30 ? c : d < .56 ? a : d < .80 ? pale : d < 1.0 ? c : Lit(a, 1.05);
            }, .0040);
            m.Stick(new[] { Onwall(p, side, s0 - HUNGWIDE - .012, HUNGTOP + .004, .010), Onwall(p, side, s0 + HUNGWIDE + .012, HUNGTOP + .004, .010) }, Even(2, .0042), OAKEN, t => 1.4, 8); foreach (int e in new[] { -1, 1 }) Orb(m, Onwall(p, side, s0 + e * (HUNGWIDE + .013), HUNGTOP + .004, .010), .0070, .0070, .0070, t => GILDING, 9, 6);
            for (int k = 0; k < 21; k++) { double s = s0 - HUNGWIDE + .004 + (2 * HUNGWIDE - .008) * k / 20; m.Stick(new[] { Onwall(p, side, s, HUNGLOW + .002, .0062), Onwall(p, side, s + .0015 * Math.Sin(k * 2.3), HUNGLOW - .018, .0066) }, new[] { .0030, .0018 }, pale, t => 1, 4); }
        }
    }
}
