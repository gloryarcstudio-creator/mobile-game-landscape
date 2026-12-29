// Step U1064: the neighbours' houses drawn anew like the settlers' own (Core/Cottages), each village in its way: log houses with a slate roof and firewood in the mountains, houses with skis by the door
// in the snow, and round huts of painted boards between bamboo poles under a roof of straw bundles in the Palm Glade. The settlers' own houses in those parts are the same models. The bodies of the walls
// and of the roofs stay under the new parts, so Core/Paintwork finds their colours; the bundles of straw wear the picture of the old roof (Laid).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Hamlets
    {
        static readonly string[] ALL = { "pass", "snow", "palm" };
        static string Bare(string key) => key != null && key.StartsWith("bld_", StringComparison.Ordinal) ? key.Substring(4) : key;
        // which village builds like this; null: none of the three
        public static string Of(string key) { key = Bare(key); return key == null ? null : Array.Find(ALL, k => key.StartsWith(k + "_", StringComparison.Ordinal)); }
        public static bool Hall(string key) => Of(key) != null && key.EndsWith("_hall", StringComparison.Ordinal);

        // the corners whose place in the picture of the surfaces is not its plain corner: noted while a model is made
        [ThreadStatic] static List<(List<double> Pos, int Corner, double U, double V)> laid;
        public static void Listen() => laid = new List<(List<double>, int, double, double)>();
        internal static void Lay(Sculpt m, int corner, double u, double v) => laid?.Add((m.Pos, corner, u, v));
        public static List<(int Corner, double U, double V)> Laid(List<double> pos) { var r = new List<(int, double, double)>(); if (laid != null) foreach (var q in laid) if (ReferenceEquals(q.Pos, pos)) r.Add((q.Corner, q.U, q.V)); laid = null; return r; }
    }

    public static partial class Herds
    {
        const int THATCHROOF = 0xF8DFAB; static readonly double[] CANEPOLE = { .640, .430, .170 }, CANEKNOT = { .400, .240, .090 }, SKIPAINT = { .620, .110, .060 };

        // ---- the houses of the mountains and of the snow: what they have besides Cottage; what is drawn here is taken out of parts
        static void Hillhouse(Sculpt m, string kin, bool hall, List<Sculpt.Part> parts, List<int> rest, double deck, double[] trim)
        {
            int Rgb(Sculpt.Part q) => Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]); var wall = parts.Find(q => q.Faces == 12 && q.Half(0) > .4 && q.Half(2) > .4 && q.Half(1) > .15); if (wall == null) return;
            // the firewood on the porch
            var wood = parts.FindAll(q => q.Faces == 21 && q.Half(1) < .05 && q.Half(2) > .09 && q.Mid(2) > .5); if (wood.Count > 0) { double x = 0; foreach (var q in wood) { x += q.Mid(0) / wood.Count; parts.Remove(q); } Logpile(m, x, deck, .535, .705, 5, kin == "pass" ? 3 : 2, .0300, 9931); foreach (int s in new[] { -1, 1 }) Beam(m, C(x + s * .163, deck + (kin == "pass" ? .090 : .062), .620), C(.0090, kin == "pass" ? .0900 : .0620, .0120), Lit(PORCHWOOD, .80), 9930 + s, 1, .3); }
            if (kin == "pass")
            {
                // logs instead of boards; their ends cross at the corners in the place of the posts
                rest.AddRange(wall.At); parts.Remove(wall); double y0 = wall.Lo[1] + .050, y1 = wall.Hi[1] - .002; int rows = (int)Math.Round((y1 - y0) / .062); double r = (y1 - y0) / rows / 2; int rgb = Rgb(wall);
                foreach (int s in new[] { -1, 1 }) { Halflogs(m, true, s > 0 ? wall.Hi[2] : wall.Lo[2], s, wall.Lo[0], wall.Hi[0], y0, y1, rows, rgb, 9940 + s); Halflogs(m, false, s > 0 ? wall.Hi[0] : wall.Lo[0], s, wall.Lo[2], wall.Hi[2], y0, y1, rows, rgb, 9944 + s); }
                parts.RemoveAll(q => q.Faces == 12 && q.Half(0) < .03 && q.Half(2) < .03 && Math.Abs(q.Half(1) - wall.Half(1)) < .01 && Math.Abs(Math.Abs(q.Mid(0) - wall.Mid(0)) - wall.Half(0)) < .02);
                foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) for (int k = 0; k < rows; k++)
                        {
                            double y = y0 + r * (2 * k + 1), l = .038 + .016 * Sculpt.Dice(k + 3 * a, 9950 + b), x = wall.Mid(0) + a * wall.Half(0), z = wall.Mid(2) + b * wall.Half(2); bool alongX = k % 2 == 0; Logend(m, alongX ? C(x, y, z - b * .010) : C(x - a * .010, y, z), alongX ? C(a, 0, 0) : C(0, 0, b), r * .98, l, Workshops.Tint(rgb, .74 + .22 * Sculpt.Dice(k, 9953 + a + 2 * b)), 9960 + k);
                        }
                // a row of field stones under the logs
                foreach (int s in new[] { -1, 1 }) for (int side = 0; side < 2; side++) { double half = side == 0 ? wall.Half(0) + .012 : wall.Half(2) + .012; int n = (int)Math.Round(half * 2 / .105); double w = half / n; for (int k = 0; k < n; k++) { double u = -half + w * (2 * k + 1), big = .020 + .007 * Sculpt.Dice(k + side * 9, 9970 + s); Beam(m, side == 0 ? C(wall.Mid(0) + u, deck + .024, wall.Mid(2) + s * (wall.Half(2) + .004)) : C(wall.Mid(0) + s * (wall.Half(0) + .004), deck + .024, wall.Mid(2) + u), side == 0 ? C(w - .003, .0245, big) : C(big, .0245, w - .003), Lit(FIELDSTONE, .82 + .34 * Sculpt.Dice(k + side * 13, 9974 + s)), 9980 + k, 1, .45); } }
                Garrison.Cask(m, .505, deck, .505, .062, .150, 9);
            }
            else
            {
                // two pairs of skis against the wall, the poles between them
                double z = wall.Hi[2] + .016; foreach (int k in new[] { 0, 1 }) { double x = .400 + .036 * k; var c = k == 0 ? SKIPAINT : Lit(SKIPAINT, .9); const double L = .400; m.Stick(new[] { C(x, deck, z + .050), C(x, deck + L * .85, z + .010), C(x, deck + L * .96, z + .012), C(x, deck + L, z + .030) }, new[] { .0125, .0125, .0095, .0035 }, c, t => .92 + .1 * t, 4); Tooth(m, C(x, deck + L * .42, z + .042), .0125, .0190, .0060, WROUGHT); }
                foreach (int k in new[] { 0, 1 }) { double x = .372 + .096 * k; m.Stick(new[] { C(x, deck, z + .056), C(x + .006, deck + .330, z + .014) }, new[] { .0042, .0050 }, CANEPOLE, t => 1, 5); Ornaments.Put(m, q => q.Stick(Ring(.0190, .0190, 0, 9), Even(10, .0026), WROUGHT, t => 1.2, 4), C(x + .001, deck + .034, z + .052), 1); Tooth(m, C(x + .006, deck + .322, z + .015), .0068, .0180, .0068, WROUGHT); }
            }
            // sills under the windows, in the mountains boxes with flowers under those of the front; posts at the corners
            foreach (var q in parts.FindAll(w => w.Faces == 12 && Rgb(w) == 0xCF9A64)) { parts.Remove(q); if (kin == "pass" && q.Mid(2) > .3 && q.Half(0) > .1) Bloombox(m, q.Mid(0), q.Mid(1) + .006, q.Mid(2) + .006, q.Half(0) - .004, .0250, .0400, 9985); else Beam(m, C(q.Mid(0), q.Mid(1), q.Mid(2)), C(q.Half(0), .0130, q.Half(2)), Lit(PORCHWOOD, .95), 9986, 1, .3); }
            foreach (var q in parts.FindAll(w => w.Faces == 12 && Rgb(w) == 0xE9C995 && w.Half(0) < .03 && w.Half(2) < .03 && w.Half(1) > .15)) { parts.Remove(q); Beam(m, C(q.Mid(0), q.Mid(1), q.Mid(2)), C(q.Half(0) - .002, q.Half(1), q.Half(2) - .002), trim, 9987, 1, .15); }
            // two carved boards that cross over the ridge at both ends of the great roof
            foreach (var roof in parts.FindAll(q => q.Faces == 10 && q.Half(0) > .5)) foreach (int s in new[] { -1, 1 })
                {
                    double top = roof.Hi[1], half = roof.Half(0), high = roof.Half(1) * 2 - .035, z = s > 0 ? roof.Hi[2] + .024 : roof.Lo[2] - .024, l = Math.Sqrt(half * half + high * high), dx = half / l, dy = high / l; foreach (int a in new[] { -1, 1 })
                    {
                        double[] At(double t, double off) => C(roof.Mid(0) + a * (-dx * t - dy * off), top + .006 + dy * t - dx * off + (off < 0 ? 0 : 0), z + s * a * .0055); double[][] line = { At(-.120, 0), At(.030, 0), At(.092, -.004), At(.128, -.020), At(.134, -.044) }; double[] wide = { .0170, .0185, .0165, .0120, .0060 };
                        Carvedboard(m, line, wide, C(0, 0, s), .0050, trim); Orb(m, Plus(At(.104, -.004), C(0, 0, s), .0060), .0045, .0045, .0030, y => WROUGHT, 6, 4);
                    }
                }
            if (!hall) return; var tower = parts.Find(q => q.Faces == 12 && q.Half(0) > .15 && q.Half(0) < .3 && q.Lo[1] > .7); var cap = parts.Find(q => q.Faces == 10 && q.Half(0) < .4); if (tower == null || cap == null) return;
            // the bell in the front of the tower, in an opening with a round top, and a vane on its ridge
            double tx = tower.Mid(0), tz = tower.Hi[2], ty = tower.Hi[1] - .100; Belldoor(m, C(tx, ty, tz), .0640, .0700, trim); if (kin == "pass") Ornaments.Put(m, Gildedcock, C(cap.Mid(0), cap.Hi[1] + .150, cap.Mid(2)), .78, Math.PI / 2 + .5); else Ornaments.Put(m, Starvane, C(cap.Mid(0), cap.Hi[1], cap.Mid(2)), 1, .5);
        }
        // the round end of a log that stands out of a corner
        static void Logend(Sculpt m, double[] o, double[] way, double r, double l, double[] c, int seed)
        {
            const int N = 7; var up = C(0, 1, 0); var side = Rounding.Cross(up, way); int f = m.Count; double[] G(int k) { double w = 2 * Math.PI * k / N; return C(side[0] * Math.Cos(w), Math.Sin(w), side[2] * Math.Cos(w)); } for (int k = 0; k < N; k++) for (int e = 0; e < 2; e++) m.Corner(Plus(Plus(o, G(k), r), way, e * l), G(k), c, .86 + .2 * G(k)[1]); for (int k = 0; k < N; k++) { int a = f + k * 2, b = f + (k + 1) % N * 2; m.Face(a, a + 1, b + 1); m.Face(a, b + 1, b); }
            int i = m.Corner(Plus(o, way, l), way, SAPWOOD, .80); for (int k = 0; k < N; k++) m.Corner(Plus(Plus(o, G(k), r * .60), way, l), way, SAPWOOD, 1.04); for (int k = 0; k < N; k++) m.Corner(Plus(Plus(o, G(k), r), way, l), way, SAPWOOD, .84); for (int k = 0; k < N; k++) { int n = (k + 1) % N; m.Face(i, i + 1 + k, i + 1 + n); m.Face(i + 1 + k, i + 1 + N + k, i + 1 + N + n); m.Face(i + 1 + k, i + 1 + N + n, i + 1 + n); }
        }
        // a flat board along a bent line, so wide and so deep; face: the way it looks
        static void Carvedboard(Sculpt m, double[][] line, double[] wide, double[] face, double deep, double[] c)
        {
            int n = line.Length; var edge = new double[n][]; for (int k = 0; k < n; k++) edge[k] = Sculpt.Unit(Rounding.Cross(face, Sculpt.Less(line[Math.Min(n - 1, k + 1)], line[Math.Max(0, k - 1)]))); foreach (int s in new[] { -1, 1 })
            {
                int f = m.Count; for (int k = 0; k < n; k++) foreach (int e in new[] { -1, 1 }) m.Corner(Plus(Plus(line[k], edge[k], wide[k] * e), face, deep * s), C(face[0] * s, face[1] * s, face[2] * s), c, s > 0 ? 1 : .8); for (int k = 0; k + 1 < n; k++) { int a = f + k * 2; m.Face(a, a + 1, a + 3); m.Face(a, a + 3, a + 2); }
                f = m.Count; for (int k = 0; k < n; k++) foreach (int e in new[] { -1, 1 }) m.Corner(Plus(Plus(line[k], edge[k], wide[k] * s), face, deep * e), C(edge[k][0] * s, edge[k][1] * s, edge[k][2] * s), c, .84); for (int k = 0; k + 1 < n; k++) { int a = f + k * 2; m.Face(a, a + 1, a + 3); m.Face(a, a + 3, a + 2); }
            }
        }
        // an opening with a round top in a wall that looks along z, dark inside, a bell in it; o: the middle of its foot's arch, half its width, how far down it goes
        static void Belldoor(Sculpt m, double[] o, double half, double low, double[] trim)
        {
            const int N = 8; var way = C(0, 0, 1); double z = o[2] + .0125; int f = m.Corner(C(o[0], o[1], z), way, C(.050, .034, .026)); void P(double x, double y) => m.Corner(C(o[0] + x, o[1] + y, z), way, C(.050, .034, .026), y < 0 ? 1.5 : .8); P(half, -low); for (int k = 0; k <= N; k++) P(half * Math.Cos(Math.PI * k / N), half * Math.Sin(Math.PI * k / N)); P(-half, -low); for (int k = 1; k <= N + 2; k++) m.Face(f, f + k, f + k + 1); m.Face(f, f + N + 3, f + 1);
            var arch = new double[N + 3][]; arch[0] = C(o[0] + half, o[1] - low, z); for (int k = 0; k <= N; k++) arch[k + 1] = C(o[0] + half * Math.Cos(Math.PI * k / N), o[1] + half * Math.Sin(Math.PI * k / N), z); arch[N + 2] = C(o[0] - half, o[1] - low, z); m.Stick(arch, Even(N + 3, .0125), trim, t => 1, 5); Beam(m, C(o[0], o[1] - low - .006, z + .008), C(half + .026, .0090, .0200), trim, 9991, 1, .3);
            Ornaments.Put(m, b => Turn(b, new[,] { { .0400, -.0790 }, { .0480, -.0820 }, { .0500, -.0760 }, { .0400, -.0600 }, { .0330, -.0380 }, { .0290, -.0200 }, { .0180, -.0080 }, { .0070, -.0040 }, { .0070, .0060 }, { 0, .0060 } }, 14, (k, w) => Lit(LEAFGOLD, k == 1 ? .70 : k == 4 ? .84 : 1)), C(o[0], o[1] + half * .55, z + .030), .92); Beam(m, C(o[0], o[1] + half * .55 + .010, z + .024), C(half * .86, .0075, .0095), OAKEN, 9992, 1, .3);
        }
        // a star of forged iron on a rod
        static void Starvane(Sculpt m)
        {
            m.Stick(new[] { C(0, -.040, 0), C(0, .150, 0) }, new[] { .0085, .0055 }, WROUGHT, t => 1.4, 6); Orb(m, C(0, .040, 0), .0170, .0170, .0170, y => LEAFGOLD, 9, 6); foreach (int s in new[] { -1, 1 }) { int f = m.Corner(C(0, .200, s * .0150), C(0, 0, s), LEAFGOLD); for (int k = 0; k < 16; k++) { double w = 2 * Math.PI * k / 16, r = k % 2 == 1 ? .030 : k % 4 == 0 ? .086 : .058; m.Corner(C(Math.Sin(w) * r, .200 + Math.Cos(w) * r, 0), C(Math.Sin(w) * (k % 2 == 1 ? -.5 : .5), Math.Cos(w) * .3, s), LEAFGOLD, k % 2 == 1 ? .78 : 1.05); } for (int k = 0; k < 16; k++) m.Face(f, f + 1 + k, f + 1 + (k + 1) % 16); }
        }

        // ---- the round huts of the Palm Glade
        static void Strawhut(Sculpt m, bool hall, List<Sculpt.Part> parts, List<int> rest, double deck)
        {
            const double Z = HutWindows.MIDDLE; int Rgb(Sculpt.Part q) => Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]); var body = parts.Find(q => q.Faces == 30); var roof = parts.Find(q => q.Faces == 72); if (body == null || roof == null) return; rest.AddRange(body.At); rest.AddRange(roof.At); parts.Remove(body); parts.Remove(roof);
            double foot = body.Lo[1], top = body.Hi[1], cos = Math.Cos(Math.PI / 10), up = roof.Hi[1] - 1.42; int rgb = Rgb(body); double R(double y) => .490 + .020 * (y - foot) / (top - foot);
            // painted boards on the ten walls, shorter ones round the windows; between the walls poles of bamboo, tied with rope
            double[] cut = { -.155, -.115, -.0735, -.025, .025, .0735, .115, .155 }; for (int k = 0; k < 10; k++)
            {
                double w = (18 + 36 * k) * Math.PI / 180, sx = Math.Sin(w), sz = Math.Cos(w); bool window = Array.Exists(HutWindows.WALLS, a => Math.Abs((a + 360) % 360 - (18 + 36 * k)) < 1); double[] P(double a, double y, double o) { double d = R(y) * cos + o, s = a * R(y) / .510; return C(sx * d + sz * s, y, Z + sz * d - sx * s); }
                void Board(double a0, double a1, double y0, double y1, double shade) { var c = Workshops.Tint(rgb, shade); var g = C(sx, 0, sz); int f = m.Count; const double O = .0100, E = .0050; m.Corner(P(a0 + E, y0, O), g, c); m.Corner(P(a1 - E, y0, O), g, c); m.Corner(P(a1 - E, y1, O), g, c); m.Corner(P(a0 + E, y1, O), g, c); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); foreach (int e in new[] { 0, 1 }) { double a = e == 0 ? a0 : a1, n = e == 0 ? -1 : 1, b = a - n * E; var h = Sculpt.Unit(C(sz * n + sx * .6, 0, -sx * n + sz * .6)); var dark = Workshops.Tint(rgb, shade * .74); f = m.Count; m.Corner(P(b, y0, O), h, dark); m.Corner(P(a, y0, 0), h, dark); m.Corner(P(a, y1, 0), h, dark); m.Corner(P(b, y1, O), h, dark); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } }
                for (int j = 0; j < 7; j++) { double shade = .84 + .22 * Sculpt.Dice(j + k * 7, 10010); if (window && j > 1 && j < 5) { Board(cut[j], cut[j + 1], foot, HutWindows.LEVEL - HutWindows.HIGH - .020, shade); Board(cut[j], cut[j + 1], HutWindows.LEVEL + HutWindows.HIGH + .012, top, shade); } else Board(cut[j], cut[j + 1], foot, top, shade); }
                double v = 36 * k * Math.PI / 180, vx = Math.Sin(v), vz = Math.Cos(v); double[] Q(double y, double o) => C(vx * (R(y) + o), y, Z + vz * (R(y) + o)); if (k == 0) continue; Bamboo(m, Q(deck, .006), Q(top + .010, .006), .0165, 10020 + k);
                foreach (double y in new[] { foot + .075, top - .085 }) for (int e = -1; e <= 1; e += 2) Ornaments.Put(m, q => q.Stick(Ring(.0185, .0185, 0, 8), Even(9, .0050), Lit(NETCORD, e > 0 ? 1.05 : .92), t => 1, 4), Q(y + e * .0055, .006), 1);
            }
            // the roof from below: straw in the shade, and the poles that carry it
            double eave = roof.Lo[1], wall = eave + .118; { int f = m.Count; const int N = 20; for (int k = 0; k <= N; k++) { double w = 2 * Math.PI * k / N; m.Corner(C(Math.Sin(w) * .775, eave - .002, Z + Math.Cos(w) * .775), C(-Math.Sin(w) * .3, -1, -Math.Cos(w) * .3), Workshops.Tint(THATCHROOF, .50)); m.Corner(C(Math.Sin(w) * .480, wall, Z + Math.Cos(w) * .480), C(-Math.Sin(w) * .3, -1, -Math.Cos(w) * .3), Workshops.Tint(THATCHROOF, .46)); } for (int k = 0; k < N; k++) { int a = f + k * 2; m.Face(a, a + 1, a + 3); m.Face(a, a + 3, a + 2); } }
            for (int k = 0; k < 20; k++) { double w = 2 * Math.PI * (k + .5) / 20, s = Math.Sin(w), c = Math.Cos(w); m.Stick(new[] { C(s * .470, wall - .012, Z + c * .470), C(s * .772, eave - .010, Z + c * .772) }, new[] { .0115, .0095 }, CANEPOLE, t => .84, 5); }
            m.Stick(Ringed(.700, eave + .018, Z, 24), Even(25, .0085), CANEPOLE, t => .86, 5);
            // bundles of straw in rows, each row over the next below it
            double[] pr = { .790, .550, .260, .034 }, py = { .790, .930, 1.230, 1.420 }; double L = 0; var far = new double[4]; for (int k = 1; k < 4; k++) far[k] = L += Math.Sqrt((pr[k] - pr[k - 1]) * (pr[k] - pr[k - 1]) + (py[k] - py[k - 1]) * (py[k] - py[k - 1]));
            (double r, double y, double nr, double ny) On(double t, double h) { t = Math.Min(L - .001, t); int k = t < far[1] ? 0 : t < far[2] ? 1 : 2; if (t < 0) k = 0; double f = (t - far[k]) / (far[k + 1] - far[k]), dr = pr[k + 1] - pr[k], dy = py[k + 1] - py[k], l = Math.Sqrt(dr * dr + dy * dy), nr = dy / l, ny = -dr / l; return (pr[k] + dr * f + nr * h, py[k] + up + dy * f + ny * h, nr, ny); }
            const int ROWS = 8; double tall = (L - .050) / ROWS; for (int row = 0; row < ROWS; row++)
            {
                double low = row * tall - (row == 0 ? .030 : .034), high = (row + 1) * tall + .012; int n = Math.Max(12, (int)Math.Round(2 * Math.PI * On(Math.Max(0, low), 0).r / .064)); for (int k = 0; k < n; k++)
                {
                    int id = k + row * 97; double mid = 2 * Math.PI * (k + .5 * (row % 2) + .30 * (Sculpt.Dice(id, 10031) - .5)) / n, half = Math.PI / n * 1.20, end = low + .026 * (Sculpt.Dice(id, 10032) - .5), lift = .024 + .012 * Sculpt.Dice(id, 10033), own = .80 + .26 * Sculpt.Dice(id, 10034), u0 = .2525 + .100 * Sculpt.Dice(id, 10035);
                    int Put(double t, double a, double h, double shade, double u, double v) { var (r, y, nr, ny) = On(t, h); double w = mid + a * half, s = Math.Sin(w), c = Math.Cos(w); int at = m.Corner(C(s * r, y, Z + c * r), C(s * nr + c * a * .35, ny, c * nr - s * a * .35), Workshops.Tint(THATCHROOF, Math.Min(1.10, own * shade))); Hamlets.Lay(m, at, u0 + .020 * u, .758 + .072 * v); return at; }
                    int a0 = Put(high, -.95, .006, .72, 0, 1), a1 = Put(high, .95, .006, .72, 1, 1), b0 = Put(end + tall * .52, -1, lift * .85, .94, 0, .55), b1 = Put(end + tall * .52, 1, lift * .85, .94, 1, .55), c0 = Put(end + .014, -.80, lift, 1.04, .1, .08), c1 = Put(end + .014, .80, lift, 1.04, .9, .08), tip = Put(end, .15, lift * 1.05, 1.06, .5, 0); m.Face(a0, a1, b1); m.Face(a0, b1, b0); m.Face(b0, b1, c1); m.Face(b0, c1, c0); m.Face(c0, c1, tip);
                    int d0 = Put(end + .014, -.80, lift, .58, .1, .08), d1 = Put(end + .014, .80, lift, .58, .9, .08), dt = Put(end, .15, lift * 1.05, .58, .5, 0), i0 = Put(end + .034, 0, .002, .56, .5, .2); foreach (int q in new[] { d0, d1, dt, i0 }) { var (_, _, nr, ny) = On(end, 0); m.Nor[q * 3] = -Math.Sin(mid) * ny + 0; m.Nor[q * 3 + 1] = -.8; m.Nor[q * 3 + 2] = -Math.Cos(mid) * ny; } m.Face(d0, dt, i0); m.Face(dt, d1, i0);
                }
            }
            // two rods hold the straw down, a zigzag of canes between them
            { double t0 = L * .715, t1 = L * .800; double[] Rod(double t, double w) { var (r, y, _, _) = On(t, .042); return C(Math.Sin(w) * r, y, Z + Math.Cos(w) * r); } foreach (double t in new[] { t0, t1 }) { var line = new double[25][]; for (int k = 0; k < 25; k++) line[k] = Rod(t, 2 * Math.PI * k / 24); m.Stick(line, Even(25, .0075), HAZELROD, q => 1.15, 5); } var zig = new double[29][]; for (int k = 0; k < 29; k++) zig[k] = Rod(k % 2 == 0 ? t0 : t1, 2 * Math.PI * k / 28); m.Stick(zig, Even(29, .0052), HAZELROD, q => .95, 4); }
            { var line = Ringed(.0440, roof.Hi[1] + .062, Z, 10); m.Stick(line, Even(11, .0100), NETCORD, t => 1, 5); }
            // the braces under the floor; the hall's flag
            foreach (var q in parts.FindAll(w => w.Faces == 18 && w.Half(1) > .06 && w.Half(0) > .1)) { parts.Remove(q); int s = Math.Sign(q.Mid(0)); m.Stick(new[] { C(q.Mid(0) + s * q.Half(0), q.Lo[1], q.Mid(2)), C(q.Mid(0) - s * q.Half(0), q.Hi[1], q.Mid(2)) }, new[] { .0190, .0190 }, OAKEN, t => .9, 7); }
            if (hall) { var pole = parts.Find(q => q.Faces == 21 && q.Lo[1] > 1.2); var flag = parts.Find(q => q.Faces == 2 && q.Lo[1] > 1.4); if (pole != null) { parts.Remove(pole); Bamboo(m, C(0, pole.Lo[1], Z), C(0, pole.Hi[1] + .030, Z), .0120, 10050); Orb(m, C(0, pole.Hi[1] + .046, Z), .0190, .0190, .0190, y => LEAFGOLD, 9, 6); } if (flag != null) { parts.Remove(flag); Pennant(m, C(.014, flag.Mid(1), Z), .270, .150); } }
        }
        static double[][] Ringed(double r, double y, double z, int n) { var line = new double[n + 1][]; for (int k = 0; k <= n; k++) { double w = 2 * Math.PI * k / n; line[k] = C(Math.Sin(w) * r, y, z + Math.Cos(w) * r); } return line; }
        // a pole of bamboo with its knots
        static void Bamboo(Sculpt m, double[] a, double[] b, double r, int seed)
        {
            m.Stick(new[] { a, b }, new[] { r, r * .92 }, CANEPOLE, t => .92 + .14 * Sculpt.Dice(seed, 3), 7); var way = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(way, way)); int n = Math.Max(2, (int)Math.Round(l / .150)); for (int k = 1; k < n; k++) { double t = (k + .3 * (Sculpt.Dice(k, seed) - .5)) / n; m.Stick(new[] { Plus(a, way, t - .0045 / l), Plus(a, way, t + .0045 / l) }, Even(2, r * 1.14), CANEKNOT, q => 1, 7); }
        }
    }
}
