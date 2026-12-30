// Step U1040: the workshops of the page (weaver, bakery, joinery) as houses that somebody built. On the page each of them was a plain box under a tent of four flat sides. Their walls stay (Core/Joinery
// finds its doors and windows on them, the brush of Core/Paintwork its colour), and get what holds such a house up: a course of stones at the foot, posts, rails and braces, boards in the gables;
// and over them a steep roof that flares at the eaves, laid tile by tile, with a ridge, barge boards and finials. The roof is as high and reaches as far as the page's, so that whoever sits, climbs or
// flies there finds it where it was. Its tiles have the page's colour in many shades, by which Core/Paintwork knows them. In the model's own space (y up, the door looks to +z).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Workshops
    {
        // the colours of the roofs laid anew: those of the page (sRGB)
        static readonly Dictionary<string, int> ROOFS = new Dictionary<string, int> { { "weaver", 0x7D6AA8 }, { "bakery", 0xA8553A }, { "carpenter", 0x7F5A3C }, { "sawmill", 0x7A5137 }, { "tools", 0x5F6F76 }, { "museum", 0x5F7F8F }, { "nhall", Herds.HALLTILE }, { "stable", Herds.STABLETILE }, { "inn", Herds.INNTILE }, { "windmill", Herds.MILLTILE }, { "school", Herds.SCHOOLTILE }, { "shipyard", Herds.SHIPTILE } };      // steps U1040, U1041, U1042 (Core/Landmarks)
        // mesh: the name of the model, with or without what stands before it; −1: its roof is the page's
        public static int Roof(string mesh) { string s = mesh.Substring(mesh.LastIndexOf(' ') + 1); return s.StartsWith("bld_", StringComparison.Ordinal) && ROOFS.TryGetValue(s.Substring(4).TrimEnd('2'), out int c) ? c : -1; }
        // a colour in a shade, linear; the shade is that of the colour as painted, so that a brush finds the colour under it again
        internal static double[] Tint(int rgb, double shade) { double One(int c) => Evening.ToLinear(Math.Min(1, c * shade / 255)); return new[] { One(rgb >> 16 & 255), One(rgb >> 8 & 255), One(rgb & 255) }; }
    }

    public static partial class Herds
    {
        // a roof of two slopes: its ridge runs along u, v is the way across it. Wide: half the house; Over, End: how far it reaches over the walls and over the gables
        sealed class Roofing
        {
            public bool AlongX; public double U0, U1, Mid, Wide, Over, End, Eave, Top, Far, Low, Bend = .38; public int Rgb; public bool Inner;      // Bend: how much it flares at the eaves; Far, Low: the slope on the +v side, where it is longer than the other: how far it reaches, how low; Inner: its first end is hidden in another roof
            public double Reach(int side) => side > 0 && Far > 0 ? Far : Wide + Over; double Foot(int side) => side > 0 && Far > 0 ? Low : Eave; double Rise(int side, double t) => (Top - Foot(side)) / Reach(side) * (1 - Bend + 2 * Bend * t); public double From => U0 - End; public double To => U1 + End;
            public double[] P(double u, double y, double v) => AlongX ? C(u, y, Mid + v) : C(Mid + v, y, u);
            public double[] Way(double u, double y, double v) => AlongX ? C(u, y, v) : C(v, y, u);
            public double Y(double v) { int s = v > 0 ? 1 : -1; double t = 1 - Math.Min(1, Math.Abs(v) / Reach(s)); return Foot(s) + (Top - Foot(s)) * ((1 - Bend) * t + Bend * t * t); }
            // on the slope of one side (−1, 1): t from the eave to the ridge, h over it
            public double[] On(int side, double u, double t, double h) { double k = Rise(side, t), l = Math.Sqrt(1 + k * k), v = Reach(side) * (1 - t); return P(u, Y(side * v) + h / l, side * (v + h * k / l)); }
            public double[] Up(int side, double t) { double k = Rise(side, t); return Sculpt.Unit(Way(0, 1, side * k)); }
        }
        enum Laid { Shake, Beaver, Point }

        static void Roofed(Sculpt m, Roofing r, Laid kind, int rows, double wide, double[] trim, int seed)
        {
            // the boards under the tiles, seen in the gaps from above and at the eaves from below
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 7; k++)
                {
                    double t0 = k / 7.0, t1 = (k + 1) / 7.0; foreach (bool over in new[] { true, false })
                    {
                        double h = over ? 0 : -.0140; int f = m.Count; foreach (double t in new[] { t0, t1 }) foreach (double u in new[] { r.From + .004, r.To - .004 }) { var n = r.Up(s, t); if (!over) n = C(-n[0], -n[1], -n[2]); m.Corner(r.On(s, u, t, h), n, over ? Workshops.Tint(r.Rgb, .50) : Lit(trim, .62)); }
                        m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2);
                    }
                }
            int across = Math.Max(4, (int)Math.Round((r.To - r.From) / wide)); foreach (int s in new[] { -1, 1 }) Tiles(m, (u, t, h) => r.On(s, u, t, h), r.From, r.To, s > 0 && r.Far > 0 ? (int)Math.Round(rows * r.Reach(1) / r.Reach(-1)) : rows, across, r.Rgb, kind, seed + s);
            // the ridge: round tiles, each over the end of the next
            int caps = Math.Max(5, (int)Math.Round((r.To - r.From) / .105)); Planks.Deaf(kind != Laid.Shake, () => { for (int k = 0; k < caps; k++) { double a = r.From + (r.To - r.From) * k / caps, b = r.From + (r.To - r.From) * (k + 1) / caps + (k == caps - 1 ? 0 : .010); m.Stick(new[] { r.P(a, r.Top + .0020, 0), r.P(b, r.Top + .0020, 0) }, new[] { .0225, .0275 }, Workshops.Tint(r.Rgb, .84 + .20 * Sculpt.Dice(k, seed + 7)), t => 1, 8); } });
            // the boards along the gables and under the eaves, a finial at each end of the ridge
            foreach (double end in r.Inner ? new[] { r.To } : new[] { r.From, r.To })
            {
                double way = end == r.From ? -1 : 1; foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) Slat(m, r.On(s, end, k / 4.0 - (k == 0 ? .012 : .010), -.0110), r.On(s, end, (k + 1) / 4.0, -.0110), r.Way(way, 0, 0), .0270, .0105, trim, seed + 20 + k);
                var top = r.P(end + way * .002, 0, 0); m.Stick(new[] { C(top[0], r.Top - .075, top[2]), C(top[0], r.Top + .040, top[2]), C(top[0], r.Top + .078, top[2]), C(top[0], r.Top + .104, top[2]) }, new[] { .0135, .0120, .0080, .0025 }, trim, t => 1.05, 7); Orb(m, C(top[0], r.Top + .046, top[2]), .0190, .0170, .0190, y => Lit(trim, 1.15), 9, 6);
            }
            foreach (int s in new[] { -1, 1 }) { var a = r.On(s, r.From, 0, -.0120); var b = r.On(s, r.To, 0, -.0120); Slat(m, a, b, r.Way(0, 0, s), .0150, .0070, trim, seed + 31 + s); }
        }

        // rows of tiles from the eave up, each row half a tile aside and over the one below it. Every shade is a shade of rgb as painted (Workshops.Tint)
        static void Tiles(Sculpt m, Func<double, double, double, double[]> on, double u0, double u1, int rows, int n, int rgb, Laid kind, int seed)
        {
            int from = m.Count; double[] V(double u, double t) => new[] { u, t }; double step = (u1 - u0) / n; for (int r = 0; r < rows; r++) for (int k = 0; k < n + r % 2; k++)
                {
                    double a = Math.Max(u0, u0 + step * (k - .5 * (r % 2)) + .0012), b = Math.Min(u1, u0 + step * (k + 1 - .5 * (r % 2)) - .0012), w = b - a; if (w < .012) continue; bool half = w < step * .8; double jag = kind == Laid.Shake ? .030 * Sculpt.Dice(k, r + seed) : .006 * Sculpt.Dice(k, r + seed);
                    double t0 = (r - .22) / rows - jag / rows * 6, t1 = Math.Min(.995, (r + 1.10) / rows), long0 = t1 - t0, own = .86 + .19 * Sculpt.Dice(r * 5 + seed, k); double Up(double t) => .0016 + .0105 * (t1 - t) / long0;
                    double[][] at; double q = kind == Laid.Shake ? .10 : .42; if (half && kind != Laid.Shake) at = new[] { V(a, t1), V(a, t0 + long0 * .10), V(b, t0 + long0 * .10), V(b, t1) };
                    else if (kind == Laid.Beaver) at = new[] { V(a, t1), V(a, t0 + long0 * q), V(a + w * .16, t0 + long0 * .13), V(a + w * .5, t0), V(b - w * .16, t0 + long0 * .13), V(b, t0 + long0 * q), V(b, t1) };
                    else if (kind == Laid.Point) at = new[] { V(a, t1), V(a, t0 + long0 * q), V(a + w * .5, t0), V(b, t0 + long0 * q), V(b, t1) };
                    else at = new[] { V(a, t1), V(a, t0 + long0 * q), V(a + w * .12, t0), V(b - w * .12, t0 + long0 * .02), V(b, t0 + long0 * q), V(b, t1) };
                    int e = at.Length; var rim = new double[e][]; for (int i = 0; i < e; i++) rim[i] = on(at[i][0], at[i][1], Up(at[i][1])); var up = Sculpt.Unit(Rounding.Cross(Sculpt.Less(rim[e - 1], rim[1]), Sculpt.Less(rim[0], rim[1]))); if (up[1] < 0) up = C(-up[0], -up[1], -up[2]);
                    int f = m.Count; for (int i = 0; i < e; i++) m.Corner(rim[i], up, Workshops.Tint(rgb, Math.Min(1.11, own * (i == 0 || i == e - 1 ? .70 : at[i][1] < t0 + long0 * .3 ? 1.07 : .98)))); for (int i = 1; i + 1 < e; i++) m.Face(f, f + i, f + i + 1);
                    var mid = C((rim[0][0] + rim[e / 2][0]) / 2, (rim[0][1] + rim[e / 2][1]) / 2, (rim[0][2] + rim[e / 2][2]) / 2); var side = Workshops.Tint(rgb, own * .66);
                    for (int i = 1; i + 2 < e; i++) { double[] p = rim[i], z = rim[i + 1], g = Rounding.Cross(Sculpt.Less(z, p), up); if (Rounding.Dot(g, Sculpt.Less(mid, p)) > 0) g = C(-g[0], -g[1], -g[2]); int o = m.Count; m.Corner(p, g, side); m.Corner(z, g, side); m.Corner(Plus(z, up, -.0100), g, side); m.Corner(Plus(p, up, -.0100), g, side); m.Face(o, o + 1, o + 2); m.Face(o, o + 2, o + 3); }
                    if (kind == Laid.Shake) Planks.Board(m, f, Sculpt.Unit(Sculpt.Less(rim[0], rim[1])), Sculpt.Unit(Sculpt.Less(rim[e - 1], rim[0])), mid, r * 7 + k * 3 + seed, !Planks.Wood(Workshops.Tint(rgb, 1)));      // step U1142: split boards show their fibres
                }
            if (kind != Laid.Shake) Planks.Clay(m, from);
        }

        // a timber lying on a wall from a to b; face: the way out of the wall; wide: half its breadth, deep: how far it stands out
        static void Slat(Sculpt m, double[] a, double[] b, double[] face, double wide, double deep, double[] c, int seed)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); Posed(m, C((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2), d, face, q => Beam(q, C(0, 0, 0), C(wide, l / 2, deep), c, seed, 2, .35));
        }

        // the upright boards of a gable from the wall's top to the roof, with the timbers before them
        static void Gablewall(Sculpt m, Roofing r, int end, double foot, double[] boards, double[] trim, int seed)
        {
            double u = end < 0 ? r.U0 : r.U1, half = r.Wide + .004; var n = r.Way(end, 0, 0); int f = m.Count; const int CUT = 8; for (int k = 0; k <= CUT; k++) { double v = -half + 2 * half * k / CUT; m.Corner(r.P(u, foot, v), n, boards, .45); m.Corner(r.P(u, Math.Max(foot, r.Y(v) - .006), v), n, boards, .38); }
            for (int k = 0; k < CUT; k++) { int o = f + k * 2; m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); }
            int count = (int)Math.Round(2 * half / .062); for (int k = 0; k < count; k++)
            {
                double v0 = -half + 2 * half * k / count + .0022, v1 = -half + 2 * half * (k + 1) / count - .0022, outer = .0055 + .0030 * Sculpt.Dice(k, seed), light = .86 + .26 * Sculpt.Dice(k, seed + 3), y0 = r.Y(v0) - .008, y1 = r.Y(v1) - .008; if (Math.Min(y0, y1) < foot + .004) continue; int o = m.Count; var p = new[] { r.P(u + end * outer, foot, v0), r.P(u + end * outer, y0, v0), r.P(u + end * outer, y1, v1), r.P(u + end * outer, foot, v1) };
                m.Corner(p[0], n, boards, light * .92); m.Corner(p[1], n, boards, light * .80); m.Corner(p[2], n, boards, light * .80); m.Corner(p[3], n, boards, light * .92); m.Face(o, o + 1, o + 2); m.Face(o, o + 2, o + 3); var mid = r.P(u, (foot + r.Top) / 2, (v0 + v1) / 2); Planks.Board(m, o, C(0, 1, 0), r.Way(0, 0, 1), mid, k * 3.7 + seed);
            }
            double At(double v) => r.Y(v) - .020; double[] W(double y, double v) => r.P(u + end * .0150, y, v); Slat(m, W(foot + .008, -half), W(foot + .008, half), n, .0210, .0120, trim, seed + 5); Slat(m, W(foot, 0), W(At(0), 0), n, .0170, .0095, trim, seed + 6);
            foreach (int s in new[] { -1, 1 }) Slat(m, W(foot + .020, s * half * .16), W(At(s * half * .56) - .004, s * half * .56), n, .0150, .0080, trim, seed + 7 + s);
        }

        // posts at the corners of a house, a sill and a plate all round; the braces are the house's own
        static void Framed(Sculpt m, double x0, double x1, double z0, double z1, double y0, double y1, double wide, double[] c, int seed)
        {
            const double OUT = .0060, DEEP = .0135; foreach (double x in new[] { x0, x1 }) foreach (double z in new[] { z0, z1 }) Beam(m, C(x - Math.Sign(x - (x0 + x1) / 2) * (wide - .0150), (y0 + y1) / 2, z - Math.Sign(z - (z0 + z1) / 2) * (wide - .0150)), C(wide, (y1 - y0) / 2, wide), c, seed + (int)(x * 40 + z * 90), 2, .22);
            foreach (double y in new[] { y0 + wide * .62, y1 - wide * .72 })
            {
                foreach (double z in new[] { z0 - OUT, z1 + OUT }) { bool foot = y < (y0 + y1) / 2; if (foot && z > z1) continue; Slat(m, C(x0 + wide, y, z), C(x1 - wide, y, z), C(0, 0, z - (z0 + z1) / 2), wide * .72, DEEP, c, seed + 3); }
                foreach (double x in new[] { x0 - OUT, x1 + OUT }) Slat(m, C(x, y, z0 + wide), C(x, y, z1 - wide), C(x - (x0 + x1) / 2, 0, 0), wide * .72, DEEP, c, seed + 4);
            }
        }
        // timbers on one wall: pairs of ends along it and up. x: the wall looks along x and stands at `at`
        static void Struts(Sculpt m, bool x, double at, int way, double wide, double[] c, int seed, params double[][] ends) { foreach (var e in ends) { double o = at + way * .0050; double[] a = x ? C(o, e[1], e[0]) : C(e[0], e[1], o), b = x ? C(o, e[3], e[2]) : C(e[2], e[3], o); Slat(m, a, b, x ? C(way, 0, 0) : C(0, 0, way), wide, .0105, c, seed++); } }

        // a wall of round logs from a to b, whose colour is a shade of the wall's own (Workshops.Tint), so that the brush of Core/Paintwork finds it; the ends show their rings
        static void Loglaid(Sculpt m, double[] a, double[] b, double r, int rgb, int seed)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)), own = .88 + .16 * Sculpt.Dice(seed, 7); Posed(m, a, d, C(0, 1, 0), q => { int from = q.Count; Turn(q, new[,] { { 0, 0 }, { r * .92, 0 }, { r * .92, 0 }, { r, .0045 }, { r, l - .0045 }, { r * .92, l }, { r * .92, l }, { 0, l } }, r > .03 ? 14 : 10 /* step U1140: on a walk one stands under the ends of the logs, and they had ten corners */, (k, w) => { int e = Math.Min(k, 7 - k); return e == 0 ? HEARTWOOD : e == 1 ? SAPWOOD : Workshops.Tint(rgb, own * (.80 + .26 * Sculpt.Dice(Math.Round(w * 1.5915), seed))); }); Planks.Log(q, from, seed); });
        }
        // four walls of them round a house, notched into one another at the corners; holes: which wall (0 front, 1 back, 2 left, 3 right), from where to where along it and up
        static void Loghouse(Sculpt m, double x0, double x1, double z0, double z1, double y0, double y1, double r, int rgb, int seed, params double[][] holes)
        {
            double step = r * 1.98, past = .058; for (int wall = 0; wall < 4; wall++)
            {
                bool x = wall < 2; double at = wall == 0 ? z1 : wall == 1 ? z0 : wall == 2 ? x0 : x1, from = (x ? x0 : z0) - past, to = (x ? x1 : z1) + past; int n = 0; for (double y = y0 + r + (x ? 0 : step / 2); y < y1 + r * .4; y += step, n++)
                {
                    var cut = new List<double[]>(); foreach (var h in holes) if ((int)h[0] == wall && y + r * .7 > h[3] && y - r * .7 < h[4]) cut.Add(h); cut.Sort((p, q) => p[1].CompareTo(q[1])); double begin = from; void Lay(double a, double b) { if (b - a > .03) Loglaid(m, x ? C(a, y, at) : C(at, y, a), x ? C(b, y, at) : C(at, y, b), r * (.96 + .06 * Sculpt.Dice(n, seed + wall)), rgb, seed + wall * 40 + n * 3 + (int)(a * 7)); }
                    foreach (var h in cut)
                    {
                        Lay(begin, h[1]); begin = h[2]; bool under = y < h[3]; double free = under ? h[3] - (y - r) : y > h[4] ? y + r - h[4] : 0; if (free < r * .6) continue;      // step U1099: over a window and under its sill the bare wall was seen: a thinner log fills what is left of the row
                        double at0 = under ? y - r + free / 2 : y + r - free / 2; Loglaid(m, x ? C(h[1] - .006, at0, at) : C(at, at0, h[1] - .006), x ? C(h[2] + .006, at0, at) : C(at, at0, h[2] + .006), free * .49, rgb, seed + wall * 40 + n * 3 + 1);
                    }
                    Lay(begin, to);
                }
            }
        }

        static readonly double[] TARRED = { .165, .078, .032 }, CLAYWASH = { .70, .47, .27 }, BAKED = { .78, .37, .085 };

        // the board that hangs before a workshop: an arm from the wall, two hooks, a round board with a rim; draw: what is on it, in a circle of 1
        static void Hanging(Sculpt m, double[] wall, double[] face, double reach, double r, double[] board, double[] rim, Action<Sculpt, double> draw)
        {
            var end = Plus(wall, face, reach); m.Stick(new[] { Plus(wall, face, -.01), Plus(wall, face, reach * .5), end }, new[] { .0085, .0080, .0070 }, WROUGHT, t => 1.2, 6); m.Stick(new[] { C(wall[0], wall[1] - .070, wall[2]), C(wall[0] + face[0] * reach * .28, wall[1] - .046, wall[2] + face[2] * reach * .28), Plus(wall, face, reach * .52) }, new[] { .0050, .0050, .0045 }, WROUGHT, t => 1.15, 5); Orb(m, end, .0115, .0115, .0115, y => Lit(WROUGHT, 1.3), 7, 5);
            var mid = Plus(wall, face, reach - r * .95); mid[1] -= r + .026; foreach (int s in new[] { -1, 1 }) { var p = Plus(mid, face, s * r * .55); m.Stick(new[] { C(p[0], wall[1], p[2]), C(p[0], mid[1] + r * .80, p[2]) }, new[] { .0024, .0024 }, WROUGHT, t => 1.2, 4); }
            var side = Sculpt.Unit(Rounding.Cross(C(0, 1, 0), face)); foreach (int s in new[] { -1, 1 }) Posed(m, mid, C(side[0] * s, 0, side[2] * s), C(0, 1, 0), q => { if (s > 0) Turn(q, new[,] { { 0, -.0085 }, { r, -.0085 }, { r * 1.05, -.0040 }, { r * 1.05, .0060 }, { r, .0105 }, { r * .90, .0105 }, { r * .88, .0080 }, { 0, .0080 } }, 22, (k, w) => k < 6 ? rim : board); draw(q, s > 0 ? .0085 : .0090); });
        }

        // ---- the weaver's: a plastered cottage in timber under pointed tiles
        internal static bool WeaverHouse(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12) return false; if (q.Hi[1] > 1.0)
            {
                var r = new Roofing { AlongX = true, U0 = -.80, U1 = .30, Mid = -.20, Wide = .425, Over = .125, End = .110, Eave = .598, Top = 1.180, Rgb = 0x7D6AA8 }; Roofed(m, r, Laid.Point, 10, .078, OAKEN, 4001); foreach (int e in new[] { -1, 1 }) Gablewall(m, r, e, .600, PINEWOOD, OAKEN, 4040 + e);
                Framed(m, -.80, .30, -.625, .225, .100, .620, .0300, OAKEN, 4060); Struts(m, false, .225, 1, .0170, OAKEN, 4070, C4(-.590, .112, -.590, .580), C4(-.215, .112, -.215, .580), C4(.185, .112, .185, .580), C4(-.766, .130, -.612, .370), C4(-.196, .130, .165, .130));
                Struts(m, false, -.625, -1, .0170, OAKEN, 4080, C4(-.430, .112, -.430, .580), C4(-.070, .112, -.070, .580), C4(-.766, .130, -.450, .560), C4(.266, .130, -.050, .560), C4(-.410, .350, -.090, .350)); foreach (int s in new[] { -1, 1 }) Struts(m, true, s < 0 ? -.80 : .30, s, .0170, OAKEN, 4090, C4(-.400, .112, -.400, .580), C4(0, .112, 0, .580), C4(-.596, .130, -.418, .420), C4(.196, .130, .018, .420));
                Hanging(m, C(-.665, .545, .235), C(0, 0, 1), .200, .066, LAGOON, HONEYWOOD, (b, y) => { Orb(b, C(0, y, 0), .0340, .0120, .0340, h => Lit(CORALINK, 1.05), 14, 6); foreach (int s in new[] { -1, 1 }) b.Stick(new[] { C(s * .046, y + .004, -.042), C(-s * .046, y + .013, .042) }, new[] { .0034, .0026 }, STRAWGOLD, t => 1.1, 5); }); return true;
            }
            // the frames of the washing line and of the loom
            if (q.Half(1) > .2 && q.Half(0) < .03 && q.Half(2) < .03) { bool loom = q.Mid(2) < 0; double x = q.Mid(0), z = q.Mid(2), way = Math.Sign(x - (loom ? .675 : .550)); Beam(m, C(x, q.Hi[1] / 2 - .010, z), C(.0210, q.Hi[1] / 2 + .010, .0210), OAKEN, 4120 + (int)(x * 40)); foreach (int s in new[] { -1, 1 }) Slat(m, C(x, .006, z + s * .085), C(x, .100, z + s * .012), C(way, 0, 0), .0110, .0110, OAKEN, 4130 + s); Beam(m, C(x, .010, z), C(.0190, .0130, .1050), OAKEN, 4133); return true; }
            if (q.Half(0) > .19 && q.Half(1) < .03 && q.Lo[1] > .4) { Beam(m, C(q.Mid(0), q.Mid(1), q.Mid(2)), C(q.Half(0) + .035, .0190, .0190), OAKEN, 4140, 2, .35); return true; }
            if (q.Lo[1] < .01 && q.Hi[1] < .11 && q.Half(0) > .5) { Walled(m, C(-.838, -.030, -.660), C(.338, .100, .260), 1, .1450, FIELDSTONES, 4110, .0090); Beam(m, C(-.400, .024, .325), C(.150, .026, .062), Lit(FIELDSTONE, 1.1), 4111, 1, .30); return true; }
            return false;
        }

        // ---- the bakery: its gable looks to the street, an oven of clay at its side
        internal static bool Bakehouse(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 12 && q.Hi[1] > 1.2)
            {
                var r = new Roofing { AlongX = false, U0 = -.575, U1 = .375, Mid = -.20, Wide = .600, Over = .105, End = .125, Eave = .690, Top = 1.300, Rgb = 0xA8553A }; Roofed(m, r, Laid.Beaver, 11, .080, TARRED, 4201); foreach (int e in new[] { -1, 1 }) Gablewall(m, r, e, .700, HONEYWOOD, TARRED, 4240 + e);
                Framed(m, -.80, .40, -.575, .375, .100, .720, .0320, TARRED, 4260); Struts(m, false, .375, 1, .0180, TARRED, 4270, C4(-.560, .112, -.560, .680), C4(-.145, .112, -.145, .680), C4(.245, .112, .245, .680), C4(-.764, .130, -.584, .420), C4(.364, .130, .264, .420), C4(-.125, .220, .225, .220));
                Struts(m, false, -.575, -1, .0180, TARRED, 4280, C4(-.400, .112, -.400, .680), C4(0, .112, 0, .680), C4(-.764, .130, -.422, .640), C4(.364, .130, .022, .640), C4(-.380, .400, -.020, .400)); foreach (int s in new[] { -1, 1 }) Struts(m, true, s < 0 ? -.80 : .40, s, .0180, TARRED, 4290, C4(-.265, .112, -.265, .680), C4(.055, .112, .055, .680), C4(-.542, .130, -.285, .640), C4(.342, .130, .075, .640));
                // a striped awning over the window, and the golden pretzel in the gable
                Stripes(m, C(-.105, .665, .392), C(.205, .665, .392), C(0, -.070, .115), 6, CORALINK, WASHED); Pretzel(m, C(-.20, .955, .420), .098); return true;
            }
            if (q.Faces == 12 && q.Lo[1] < .01 && q.Hi[1] < .11 && q.Half(0) > .5) { Walled(m, C(-.838, -.030, -.612), C(.438, .100, .412), 1, .1500, FIELDSTONES, 4310, .0090); Beam(m, C(-.350, .028, .480), C(.150, .028, .064), Lit(FIELDSTONE, 1.1), 4311, 1, .30); return true; }
            if (q.Faces == 80) { Clayoven(m, .680, .360); return true; }
            if (q.Faces == 12 && q.Half(0) < .09 && q.Half(1) > .3) { Walled(m, C(.597, .430, .137), C(.763, .872, .303), 7, .0830, BRICKWORK, 4330, .0040); return true; }      // the flue; its cap is Fittings.Cap
            if (q.Faces == 12 && q.Half(0) > .19 && q.Half(0) < .21) { Beam(m, C(-.550, .3000, .560), C(.205, .0140, .0560), PINEWOOD, 4340, 2, .3); Beam(m, C(-.550, .3000, .677), C(.205, .0140, .0560), Lit(PINEWOOD, 1.08), 4341, 2, .3); Beam(m, C(-.550, .2700, .620), C(.180, .0160, .0120), OAKEN, 4342); return true; }
            if (q.Faces == 12 && q.Half(0) < .03 && q.Mid(2) > .55) { double x = q.Mid(0); Beam(m, C(x, .143, .620), C(.0210, .1430, .0210), OAKEN, 4350 + (int)(x * 50)); Beam(m, C(x, .278, .620), C(.0160, .0120, .1000), OAKEN, 4352 + (int)(x * 50)); Beam(m, C(x, .014, .620), C(.0240, .0140, .0900), OAKEN, 4354 + (int)(x * 50)); return true; }
            return false;
        }

        // an awning in stripes from a line on the wall, out and down by this much, with a cut edge
        static void Stripes(Sculpt m, double[] a, double[] b, double[] drop, int n, double[] one, double[] other)
        {
            var along = Sculpt.Less(b, a); var up = Sculpt.Unit(Rounding.Cross(along, drop)); if (up[1] < 0) up = C(-up[0], -up[1], -up[2]); const int BOW = 4; double[] At(double s, double t, double h) { var p = Plus(Plus(a, along, s), drop, t); p[1] += .010 * Math.Sin(Math.PI * t) * .8; return Plus(p, up, h); }
            for (int k = 0; k < n; k++) foreach (int side in new[] { 1, -1 }) { int f = m.Count; for (int i = 0; i <= BOW; i++) foreach (double s in new[] { k, k + 1.0 }) m.Corner(At(s / n, (double)i / BOW, side * .0018), C(up[0] * side, up[1] * side, up[2] * side), k % 2 == 0 ? one : other, side > 0 ? 1.06 - .10 * i / BOW : .62); for (int i = 0; i < BOW; i++) { int o = f + i * 2; m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); } }
            Valance(m, At(0, 1, 0), At(1, 1, 0), n * 2, .030, one, other); foreach (double s in new[] { .02, .98 }) m.Stick(new[] { At(s, .98, -.004), C(At(s, 0, 0)[0], a[1] - .120, a[2]) }, new[] { .0040, .0040 }, WROUGHT, t => 1.1, 5);
        }

        // the sign of the bakers: one rope of dough, crossed twice, baked and strewn with salt; on a round board
        static void Pretzel(Sculpt m, double[] o, double r)
        {
            Posed(m, C(o[0], o[1], o[2] - .010), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0060 }, { r * 1.22, -.0060 }, { r * 1.27, 0 }, { r * 1.27, .0060 }, { r * 1.20, .0120 }, { r * 1.12, .0120 }, { r * 1.09, .0085 }, { 0, .0085 } }, 26, (k, w) => k < 6 ? HONEYWOOD : LAGOON));
            var line = new List<double[]>();
            // the baker's curve: a wide bow above, two eyes, the ends crossed below and laid over the bow
            double[] L(double w) { double t = w * 8 - 4, a = Math.Abs(t); return C((3.3 - .4 * t * t) * Math.Sin(t) / 2.62, ((2.5 - .3 * t * t) * Math.Cos(t) - .95) / 1.62, a < 2.4 ? 0 : (t > 0 ? .20 : .11) + (a > 3.6 ? .06 : 0)); }
            const int N = 44; for (int k = 0; k <= N; k++) { var p = L((double)k / N); line.Add(C(o[0] + p[0] * r * .92, o[1] + p[1] * r * .84, o[2] + .010 + p[2] * r)); } var wide = new double[N + 1]; for (int k = 0; k <= N; k++) wide[k] = r * (.085 + .075 * Math.Sin(Math.PI * k / N)); m.Stick(line, wide, BAKED, t => 1.05, 8);
            for (int k = 0; k < 14; k++) { var p = line[4 + (int)(Sculpt.Dice(k, 4401) * (N - 8))]; double w = Sculpt.Dice(k, 4402) * 2.4 - 1.2, d = r * .150; Beam(m, C(p[0] + Math.Sin(w) * d * .6, p[1] + (Sculpt.Dice(k, 4403) - .5) * d, p[2] + d * .92), C(.0036, .0036, .0030), WASHED, 4404 + k, 1, .3); }
        }

        // the oven: a dome of clay on a round of stones, darkened over its mouth
        static void Clayoven(Sculpt m, double x, double z)
        {
            Ornaments.Put(m, b => Turn(b, new[,] { { .330, 0 }, { .334, .080 }, { .326, .160 }, { .300, .250 }, { .250, .335 }, { .186, .402 }, { .116, .436 }, { .052, .450 }, { 0, .453 } }, 26, (k, w) => { double soot = k > 0 && k < 5 ? Math.Max(0, Math.Cos(w) - .86) * 5 : 0; return Mix(Lit(CLAYWASH, .92 + .16 * Sculpt.Dice(k * 3 + (int)(w * 4), 4501)), C(.20, .13, .09), Math.Min(.55, soot)); }), C(x, .060, z), 1);
            for (int k = 0; k < 15; k++) { double w = 2 * Math.PI * (k + .5) / 15; if (Math.Cos(w) > .90) continue; Posed(m, C(x + Math.Sin(w) * .322, .046, z + Math.Cos(w) * .322), C(0, 1, 0), C(Math.Sin(w), 0, Math.Cos(w)), q => Beam(q, C(0, 0, 0), C(.0660, .0480 + .0060 * Sculpt.Dice(k, 4502), .0400), Lit(FIELDSTONES[(k * 3 + k / 5) % 4], .95 + .25 * Sculpt.Dice(k, 4503)), 4504 + k, 1, .7)); }
        }

        // its mouth: the dark behind the arch of bricks, warm at the bottom, and the sill before it
        internal static bool Ovenmouth(Sculpt m)
        {
            const double X = .680, Y = .100, Z = .7060, R = .1140; int f = m.Corner(C(X, .050, Z), C(0, 0, 1), C(.62, .17, .035)); const int N = 14; m.Corner(C(X + R, .030, Z), C(0, 0, 1), C(.085, .035, .020)); for (int k = 0; k <= N; k++) { double w = Math.PI * k / N; m.Corner(C(X + Math.Cos(w) * R, Y + Math.Sin(w) * R, Z), C(0, 0, 1), C(.045, .024, .018)); } m.Corner(C(X - R, .030, Z), C(0, 0, 1), C(.085, .035, .020)); for (int k = 1; k < N + 3; k++) m.Face(f, f + k, f + k + 1);
            Beam(m, C(X, .018, .7250), C(.1720, .0180, .0560), Lit(FIELDSTONE, 1.1), 4520, 1, .4); return true;
        }

        // ---- the joinery: upright boards and battens under split shakes, a saw over the door
        internal static bool JoinersShop(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12) return false; if (q.Hi[1] > 1.0)
            {
                var r = new Roofing { AlongX = true, U0 = -.80, U1 = .40, Mid = -.30, Wide = .400, Over = .130, End = .110, Eave = .582, Top = 1.100, Rgb = 0x7F5A3C }; Roofed(m, r, Laid.Shake, 8, .088, DARKWOOD, 4601); foreach (int e in new[] { -1, 1 }) Gablewall(m, r, e, .585, HONEYWOOD, DARKWOOD, 4640 + e);
                Framed(m, -.80, .40, -.70, .10, .060, .600, .0300, DARKWOOD, 4660); Walled(m, C(-.836, -.030, -.736), C(.436, .062, .136), 1, .1500, FIELDSTONES, 4670, .0090); Beam(m, C(-.450, .018, .190), C(.150, .026, .060), Lit(FIELDSTONE, 1.1), 4671, 1, .30);
                // battens over the joints of the boards, not where a door or a window is
                for (int k = 1; k < 13; k++) { double x = -.80 + 1.20 * k / 13; Batten(m, C(x, .085, -.703), C(x, .570, -.703), .0090, .0075, OAKEN, 4680 + k); if (x > -.60 && x < -.30 || x > -.125 && x < .185) continue; Batten(m, C(x, .085, .103), C(x, .570, .103), .0090, .0075, OAKEN, 4700 + k); }
                for (int k = 1; k < 9; k++) { double z = -.70 + .80 * k / 9; if (z > -.47 && z < -.13) continue; foreach (int s in new[] { -1, 1 }) Struts(m, true, s < 0 ? -.80 : .40, s, .0090, OAKEN, 4720 + k, C4(z, .085, z, .570)); }
                Hanging(m, C(-.665, .535, .112), C(0, 0, 1), .200, .068, BUTTERCUP, DARKWOOD, (b, y) => { int f = b.Corner(C(0, y + .002, 0), C(0, 1, 0), TINNED, 1.1); const int T = 14; for (int k = 0; k < T * 2; k++) { double w = Math.PI * k / T, d = k % 2 == 0 ? .050 : .040; b.Corner(C(Math.Sin(w) * d, y + .002, Math.Cos(w) * d), C(0, 1, 0), TINNED, .95); } for (int k = 0; k < T * 2; k++) b.Face(f, f + 1 + k, f + 1 + (k + 1) % (T * 2)); Orb(b, C(0, y + .002, 0), .0110, .0060, .0110, h => WROUGHT, 8, 4); }); return true;
            }
            // the bench: a thick top on splayed legs, a vice; the stool that is being made; the boards beside the wall
            bool top = q.Half(1) < .035; if (top && q.Mid(1) > .33 && q.Half(0) > .3) { for (int k = 0; k < 3; k++) Beam(m, C(.350, .3400, .387 + .113 * k), C(.350, .0300, .0550), Lit(HONEYWOOD, 1 + .08 * k), 4740 + k, 2, .25); Beam(m, C(.350, .2900, .500), C(.290, .0200, .1300), OAKEN, 4745, 1); Beam(m, C(.130, .3180, .690), C(.060, .0400, .0180), OAKEN, 4746); m.Stick(new[] { C(.130, .3160, .700), C(.130, .3160, .748) }, new[] { .0100, .0100 }, WROUGHT, t => 1.2, 7); m.Stick(new[] { C(.092, .3160, .742), C(.168, .3160, .742) }, new[] { .0055, .0055 }, HONEYWOOD, t => 1.1, 6); return true; }
            if (q.Half(0) < .03 && q.Half(2) < .03 && q.Mid(0) > 0 && q.Hi[1] > .3) { double sx = Math.Sign(q.Mid(0) - .35), sz = Math.Sign(q.Mid(2) - .5); m.Stick(new[] { C(q.Mid(0) + sx * .020, 0, q.Mid(2) + sz * .020), C(q.Mid(0), .300, q.Mid(2)) }, new[] { .0230, .0270 }, OAKEN, t => 1, 8); if (sz > 0) Slat(m, C(q.Mid(0) + sx * .013, .100, .395), C(q.Mid(0) + sx * .013, .100, .620), C(sx, 0, 0), .0150, .0110, OAKEN, 4750 + (int)sx); return true; }
            if (q.Mid(0) < 0 && q.Mid(2) > .3)
            {
                double x = q.Mid(0), z = q.Mid(2); if (top && q.Half(0) > .1) { for (int k = 0; k < 3; k++) Beam(m, C(-.550, .2400, .513 + .087 * k), C(.135, .0170, .0410), Lit(PINEWOOD, .98 + .07 * k), 4760 + k, 2, .3); return true; }
                if (q.Half(0) < .03 && q.Hi[1] < .3) { bool back = z > .6; m.Stick(new[] { C(x * 1.02 + .011, 0, z), C(x, .235, z), C(x, back ? .560 : .240, back ? z + .020 : z) }, new[] { .0170, .0190, .0150 }, PINEWOOD, t => 1, 8); return true; }
                if (q.Hi[1] > .5) { foreach (double y in new[] { .360, .450, .535 }) Slat(m, C(-.655, y, .712 + (y - .24) * .06), C(-.445, y, .712 + (y - .24) * .06), C(0, 0, -1), y > .5 ? .0260 : .0170, .0085, PINEWOOD, 4770 + (int)(y * 100)); return true; }
            }
            if (q.Mid(0) > .5 && q.Half(2) > .3) { for (int k = 0; k < 3; k++) Beam(m, C(q.Mid(0) - q.Half(0) * .667 + q.Half(0) * .667 * k, q.Mid(1), q.Mid(2) + .02 * (Sculpt.Dice(k, 4781) - .5)), C(q.Half(0) * .32, .0290, q.Half(2)), Lit(k % 2 == 0 ? PINEWOOD : HONEYWOOD, .95 + .15 * Sculpt.Dice(k, 4782 + (int)(q.Mid(1) * 100))), 4783 + k + (int)(q.Mid(1) * 100), 2, .2); return true; }
            return false;
        }

        // ---- step U1041: the sawmill, a house of logs with the saw before its wall and a log on the sled before the saw
        internal static bool Sawhouse(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12) return false; if (q.Hi[1] > 1.0 && q.Half(0) > .5)
            {
                var r = new Roofing { AlongX = true, U0 = -.75, U1 = .75, Mid = -.20, Wide = .445, Over = .135, End = .125, Eave = .590, Top = 1.100, Rgb = 0x7A5137 }; Roofed(m, r, Laid.Shake, 8, .096, DARKWOOD, 4801); foreach (int e in new[] { -1, 1 }) Gablewall(m, r, e, .600, PINEWOOD, DARKWOOD, 4840 + e);
                Walled(m, C(-.800, -.030, -.675), C(.800, .034, .275), 1, .1600, FIELDSTONES, 4850, .0090); Loghouse(m, -.745, .745, -.620, .220, .034, .590, .0400, 0xA07A55, 4860, C5(0, .250, .576, .205, .455), C5(2, -.362, -.038, .205, .455), C5(3, -.350, -.050, 0, .468));
                // the log on its sled, the wedges that hold it, and what the saw leaves
                foreach (double x in new[] { -.640, -.160 }) { Beam(m, C(x, .024, .400), C(.0240, .0240, .1150), OAKEN, 4900 + (int)(x * 50)); foreach (int s in new[] { -1, 1 }) Beam(m, C(x, .062, .400 + s * .078), C(.0180, .0170, .0160), PINEWOOD, 4903 + s); }
                Timber(m, C(-.770, .108, .400), C(-.030, .108, .400), .0640, .0580, 4910); Ornaments.Put(m, b => Turn(b, new[,] { { .125, 0 }, { .094, .020 }, { .046, .040 }, { 0, .046 } }, 13, (k, w) => Lit(C(.84, .62, .30), .90 + .20 * Sculpt.Dice(k * 3, w * 5)), (k, w) => .82 + .30 * Sculpt.Dice(Math.Round(w * 2.07), 4911), .55), C(-.400, 0, .318), 1); return true;
            }
            if (q.Half(1) < .035 && q.Half(0) > .29 && q.Half(0) < .31 && q.Mid(2) > .4) { int own = (int)Math.Round(q.Mid(1) * 100 + q.Mid(2) * 10); for (int k = 0; k < 2; k++) Beam(m, C(q.Mid(0) + .024 * (Sculpt.Dice(k, own) - .5), q.Mid(1), q.Mid(2) + (k - .5) * q.Half(2)), C(q.Half(0), .0290, q.Half(2) * .48), Lit(k == own % 2 ? PINEWOOD : HONEYWOOD, .94 + .16 * Sculpt.Dice(k, own + 1)), 4920 + own + k, 2, .2); return true; }
            return false;
        }
        static double[] C5(double a, double b, double c, double d, double e) => new[] { a, b, c, d, e };

        // ---- the toolmaker's: a boarded shop whose slate roof comes down over the forge, the anvil and the grindstone before it
        internal static bool Toolshop(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 12 && q.Half(0) > .7 && q.Hi[1] > .9)
            {
                var r = new Roofing { AlongX = true, U0 = -.75, U1 = .55, Mid = -.35, Wide = .350, Over = .105, End = .115, Eave = .566, Top = .945, Far = .735, Low = .598, Rgb = 0x5F6F76 }; Roofed(m, r, Laid.Beaver, 6, .086, OAKEN, 5001); foreach (int e in new[] { -1, 1 }) Gablewall(m, r, e, .600, PINEWOOD, OAKEN, 5040 + e);
                for (int k = 0; k < 3; k++) Beam(m, C(-.100, .624 + .045 * k, .006), C(.650, .0220, .0080), Lit(PINEWOOD, .92 + .10 * Sculpt.Dice(k, 5050)), 5051 + k); Framed(m, -.75, .55, -.70, 0, .036, .600, .0300, OAKEN, 5060); Walled(m, C(-.786, -.030, -.736), C(.586, .038, .036), 1, .1500, FIELDSTONES, 5070, .0090);
                for (int k = 1; k < 8; k++) { double z = -.70 + .70 * k / 8; if (z > -.50 && z < -.20) continue; foreach (int s in new[] { -1, 1 }) Struts(m, true, s < 0 ? -.75 : .55, s, .0090, OAKEN, 5080 + k, C4(z, .070, z, .570)); } for (int k = 1; k < 9; k++) Batten(m, C(-.75 + 1.30 * k / 9, .070, -.703), C(-.75 + 1.30 * k / 9, .570, -.703), .0090, .0075, OAKEN, 5090 + k);
                // the beam under the front of the roof with its two posts, each on a stone, and a sign at the end
                Beam(m, C(-.100, .592, .300), C(.735, .0220, .0220), OAKEN, 5100); foreach (double x in new[] { -.750, .550 }) { Beam(m, C(x, .022, .280), C(.0520, .0260, .0520), Lit(FIELDSTONE, 1.1), 5101, 1, .5); Beam(m, C(x, .310, .290), C(.0270, .2700, .0270), OAKEN, 5102 + (int)(x * 9), 2, .4); double way = x < 0 ? 1 : -1; Slat(m, C(x + way * .010, .440, .290), C(x + way * .150, .580, .290), C(0, 0, 1), .0160, .0130, OAKEN, 5105); }
                Hanging(m, C(.580, .520, .290), C(1, 0, 0), .195, .062, BUTTERCUP, OAKEN, (b, y) => Ornaments.Put(b, u => Horseshoe(u, C(.16, .17, .19)), C(0, y, 0), 1.05));
                // the forge: a hearth of bricks with its coals, a copper hood, the chimney through the roof
                Walled(m, C(-.650, 0, .030), C(-.350, .190, .240), 3, .0850, BRICKWORK, 5120, .0040); Beam(m, C(-.500, .200, .135), C(.1640, .0130, .1180), Lit(FIELDSTONE, 1.1), 5121, 1, .5); for (int k = 0; k < 11; k++) { double w = 2.4 * k, d = .030 + .0075 * k; Orb(m, C(-.500 + Math.Cos(w) * d * .9, .222, .135 + Math.Sin(w) * d * .62), .0230, .0160, .0210, y => k % 3 == 0 ? C(.95, .34, .06) : k % 3 == 1 ? C(.62, .13, .03) : C(.055, .045, .045), 6, 4); }
                m.Stick(new[] { C(-.500, .395, .110), C(-.500, .410, .110), C(-.500, .500, .098), C(-.500, .690, .094) }, new[] { .1420, .1380, .0900, .0660 }, COPPER, t => 1.05 - .25 * t, 10); Walled(m, C(-.565, .640, .030), C(-.435, 1.010, .160), 5, .0800, BRICKWORK, 5140, .0040); foreach (double y in new[] { 1.018, 1.046 }) Beam(m, C(-.500, y, .095), C(y < 1.03 ? .0800 : .0900, .0140, y < 1.03 ? .0800 : .0900), Lit(BRICKWORK[0], 1.05), 5141, 1, .5); Beam(m, C(-.500, 1.061, .095), C(.0460, .0020, .0460), C(.030, .022, .020), 5142, 1); return true;
            }
            if (q.Faces == 12 && q.Half(0) < .04 && q.Mid(2) > .24 && q.Mid(2) < .32 && q.Hi[1] > .6) return true;      // the page's posts
            if (q.Faces == 32) { Timber(m, C(.350, -.010, .600), C(.350, .262, .600), .1380, .1240, 5150); m.Stick(Circle(C(.350, .205, .600), .1300, 18), Even(19, .0060), WROUGHT, t => 1.2, 5); return true; }
            if (q.Faces == 48)
            {
                const double X = -.450, Y = .300, Z = .620; Posed(m, C(X, Y, Z), C(0, 0, 1), C(0, 1, 0), b => Turn(b, new[,] { { 0, -.0360 }, { .060, -.0360 }, { .185, -.0350 }, { .196, -.0280 }, { .199, 0 }, { .196, .0280 }, { .185, .0350 }, { .060, .0360 }, { 0, .0360 } }, 22, (k, w) => Lit(MILLSTONE, .90 + .20 * Sculpt.Dice(k * 5, Math.Round(w * 4)))));
                m.Stick(new[] { C(X, Y, Z - .128), C(X, Y, Z + .150) }, new[] { .0130, .0130 }, WROUGHT, t => 1.2, 8); m.Stick(new[] { C(X, Y, Z + .146), C(X + .060, Y - .048, Z + .146) }, new[] { .0090, .0090 }, WROUGHT, t => 1.2, 6); m.Stick(new[] { C(X + .060, Y - .048, Z + .140), C(X + .060, Y - .048, Z + .192) }, new[] { .0110, .0120 }, HONEYWOOD, t => 1.1, 7);
                foreach (int s in new[] { -1, 1 }) { double z = Z + s * .088; foreach (int e in new[] { -1, 1 }) Slat(m, C(X + e * .150, 0, z), C(X, Y + .022, z), C(0, 0, s), .0180, .0140, OAKEN, 5160 + s + e * 3); Beam(m, C(X, .090, z), C(.1300, .0150, .0110), OAKEN, 5165 + s); }
                Beam(m, C(X, .064, Z), C(.1500, .0500, .0600), PINEWOOD, 5170, 2, .3); Inlay(m, X, .1150, Z, .1360, .0480, RAINWATER); return true;
            }
            if (q.Faces == 12 && q.Half(0) < .03 && q.Mid(2) > .45 && q.Mid(0) < -.4) return true;                        // the posts of its stone
            if (q.Faces == 12 && q.Mid(2) < .06 && q.Mid(2) > 0 && q.Half(2) < .025)
            {
                double x = q.Mid(0); if (q.Half(0) > .3) { Beam(m, C(-.180, .500, .022), C(.180, .0170, .0110), OAKEN, 5180); return true; } if (q.Hi[1] < .36) return true;
                if (x < -.3) { x = -.300; m.Stick(new[] { C(x, .505, .042), C(x, .440, .040) }, new[] { .0130, .0110 }, HONEYWOOD, t => 1.05, 7); Beam(m, C(x, .345, .040), C(.0150, .0950, .0040), BURNISH, 5181, 1, .5); return true; }                                                    // a file
                if (x < 0) { m.Stick(new[] { C(-.190, .510, .042), C(-.190, .290, .042) }, new[] { .0110, .0120 }, HONEYWOOD, t => 1.05, 7); Beam(m, C(-.190, .285, .044), C(.0560, .0230, .0220), WROUGHT, 5182, 1, .4); return true; }                                                          // a hammer
                Posed(m, C(-.070, .455, .034), C(0, 0, 1), C(-1, 0, 0), b => Ornaments.Put(b, u => Horseshoe(u, C(.30, .24, .19)), C(0, 0, 0), 1.15)); return true;
            }
            if (q.Faces == 12 && q.Mid(0) > .7 && q.Hi[1] < .25) { Crate(m, C(.790, 0, .100), .1150, .0850, .1000, .22, 5190, true); for (int k = 0; k < 12; k++) Orb(m, C(.790 + (k % 4 - 1.5) * .046, .140 + .018 * Sculpt.Dice(k, 5191), .100 + (k / 4 - 1) * .052), .0290, .0240, .0270, y => Lit(C(.075, .070, .075), .8 + .6 * Sculpt.Dice(k, 5192)), 6, 4); return true; }
            return false;
        }
        // a ring of points round an upright axis, closed
        static double[][] Circle(double[] o, double r, int n) { var p = new double[n + 1][]; for (int k = 0; k <= n; k++) p[k] = C(o[0] + Math.Cos(2 * Math.PI * k / n) * r, o[1], o[2] + Math.Sin(2 * Math.PI * k / n) * r); return p; }
    }
}
