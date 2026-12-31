// Step U1061: the settlers' houses. Their models (village455.bytes) are boxes under a picture of boards and a plain roof with seams; the shapes, places and colours stay, the parts are built as they would be:
// tiles laid one by one on the same slopes with round ones along ridge and hips, a brick chimney, clapboards, shutters with slats, a turned post, a railing with turned bars, a deck of single boards, a box
// with flowers. The bodies of walls and roofs stay under them, so that Core/Paintwork finds their colours: what is laid on them is a shade of the same colour as painted. The house is turned back to the
// axes for the work (Flues.Turn) and turned again at the end; the parts are known by their measures, whatever the variant.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Cottages
    {
        public static bool Is(string key) => key != null && key.StartsWith("bld_house", StringComparison.Ordinal) || Workplaces.Kind(key) != null || Hamlets.Of(key) != null;

        // a slope of a roof: its foot from A to B, its top from C to D (the same place where it ends in a point), the way up out of it
        public sealed class Slope { public double[] A, B, C, D, Up; public int Rgb; public bool Cloth; public double Wide => Far(A, B); public double Over => Far(C, D); public double Long { get { var m = Middle(A, B); return Far(m, Middle(C, D)); } } }
        internal static double Far(double[] a, double[] b) { var d = Sculpt.Less(b, a); return Math.Sqrt(Rounding.Dot(d, d)); }
        static double[] Middle(double[] a, double[] b) => new[] { (a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2 };
        public static int Rgb(double r, double g, double b) { int One(double c) => Math.Max(0, Math.Min(255, (int)Math.Round(Evening.ToSrgb(c) * 255))); return One(r) << 16 | One(g) << 8 | One(b); }

        // the slopes among the faces of a part: those that lie in one plane, neither level nor upright
        public static List<Slope> Slopes(IReadOnlyList<float> p, IReadOnlyList<float> c, Sculpt.Part q)
        {
            var planes = new List<(double[] N, double At, List<double[]> P, HashSet<int> Rgb)>(); for (int t = 0; t + 2 < q.At.Count; t += 3)
            {
                double[] V(int k) => new double[] { p[q.At[t + k] * 3], p[q.At[t + k] * 3 + 1], p[q.At[t + k] * 3 + 2] }; double[] a = V(0), b = V(1), d = V(2), n = Rounding.Cross(Sculpt.Less(b, a), Sculpt.Less(d, a)); double l = Math.Sqrt(Rounding.Dot(n, n)); if (l < 1e-5) continue; for (int i = 0; i < 3; i++) n[i] /= n[1] < 0 ? -l : l; if (n[1] < .3 || n[1] > .975) continue;
                double at = Rounding.Dot(n, a); int k0 = q.At[t]; int rgb = Rgb(c[k0 * 3], c[k0 * 3 + 1], c[k0 * 3 + 2]); var own = planes.Find(z => Rounding.Dot(z.N, n) > .9995 && Math.Abs(z.At - at) < .006); if (own.P == null) { own = (n, at, new List<double[]>(), new HashSet<int>()); planes.Add(own); } own.P.Add(a); own.P.Add(b); own.P.Add(d); own.Rgb.Add(rgb);
            }
            var made = new List<Slope>(); foreach (var z in planes)
            {
                double lo = 1e9, hi = -1e9; foreach (var v in z.P) { lo = Math.Min(lo, v[1]); hi = Math.Max(hi, v[1]); } var along = Sculpt.Unit(new[] { z.N[2], 0, -z.N[0] }); var s = new Slope { Up = z.N, Cloth = z.Rgb.Count > 1 }; foreach (int r in z.Rgb) s.Rgb = r;
                foreach (var v in z.P) { double u = Rounding.Dot(v, along); if (v[1] < lo + .008) { if (s.A == null || u < Rounding.Dot(s.A, along)) s.A = v; if (s.B == null || u > Rounding.Dot(s.B, along)) s.B = v; } if (v[1] > hi - .008) { if (s.C == null || u < Rounding.Dot(s.C, along)) s.C = v; if (s.D == null || u > Rounding.Dot(s.D, along)) s.D = v; } } if (s.Wide > .05 && s.Long > .05) made.Add(s);
            }
            return made;
        }

        public static void Make(string key, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            string kind = Workplaces.Kind(key), kin = Hamlets.Of(key); List<int> first = null; if (HutWindows.Is(key)) Fittings.Windowed(p, pos, nor, col, tri); else if (kind != null && Workplaces.Dressed(kind)) { first = new List<int>(); if (Fittings.Strip(key, p, c, first, pos, nor, col, tri)) { first.Sort(); var p1 = new float[first.Count * 3]; var c1 = new float[p1.Length]; for (int k = 0; k < p1.Length; k++) { p1[k] = p[first[k / 3] * 3 + k % 3]; c1[k] = c[first[k / 3] * 3 + k % 3]; } p = p1; c = c1; } else first = null; }
            double turn = kind != null ? Workplaces.Turn(kind) : Flues.Turn(key), cos = Math.Cos(turn), sin = Math.Sin(turn); var own = new float[p.Count]; for (int k = 0; k + 2 < p.Count; k += 3) { own[k] = (float)(p[k] * cos - p[k + 2] * sin); own[k + 1] = p[k + 1]; own[k + 2] = (float)(p[k] * sin + p[k + 2] * cos); }
            var flue = Flues.Top(key); if (flue != null) flue = new[] { flue[0] * cos - flue[2] * sin, flue[1], flue[0] * sin + flue[2] * cos }; int from = pos.Count; var parts = Sculpt.Split(own, c); var stay = new List<int>(); var m = new Sculpt(pos, nor, col, tri); Planks.White(() => Herds.Cottage(m, own, c, parts, flue, stay, kind, kin, Hamlets.Hall(key))); foreach (int k in stay) rest.Add(first == null ? k : first[k]);
            for (int k = from; k + 2 < pos.Count; k += 3) foreach (var v in new[] { pos, nor }) { double x = v[k], z = v[k + 2]; v[k] = x * cos + z * sin; v[k + 2] = z * cos - x * sin; }
        }
    }

    public static partial class Herds
    {
        static readonly double[] PORCHWOOD = { .560, .300, .125 }, DOORWOOD = { .330, .150, .068 }, DUSKGLASS = { .030, .110, .160 }, PETALROSE = { .900, .180, .300 }, PETALSUN = { .930, .620, .070 }, PETALMILK = { .920, .880, .780 }, FUCHSIA = { .800, .110, .420 }, BOXLEAF = { .130, .340, .070 }, TERRACE = { .640, .390, .230 }, POTEARTH = { .085, .045, .022 };

        // tiles on a slope, row by row, however its sides lean in; each reaches a quarter of a row under the next, or the slope would show between their round ends
        static void Shingled(Sculpt m, Cottages.Slope s, double tall, double tile, Laid kind, int seed)
        {
            int rows = Math.Max(2, (int)Math.Round(s.Long / tall)); double[] On(double u, double t, double h) { var a = Plus(s.A, Sculpt.Less(s.C, s.A), t); var b = Plus(s.B, Sculpt.Less(s.D, s.B), t); return Plus(Plus(a, Sculpt.Less(b, a), u), s.Up, h + .0015); }
            for (int r = 0; r < rows; r++) { double wide = s.Wide + (s.Over - s.Wide) * (r + .4) / rows; if (wide < tile * .5) continue; int n = Math.Max(1, (int)Math.Round(wide / tile)), row = r; if (n % 2 != r % 2) n++; Tiles(m, (u, t, h) => On(u / wide + .5, Math.Min(1, (row + (t > 0 ? t * 1.25 : t)) / rows), h), -wide / 2, wide / 2, 1, n, s.Rgb, kind, seed + r * 17); }
        }
        // step U1098: a mat plaited of rushes before a door, o: the middle of its foot. The strands go over and under one another, a coloured one runs near each end, and there it has a fringe
        static readonly double[][] MATDYES = { new[] { .520, .085, .050 }, new[] { .040, .190, .260 }, new[] { .150, .270, .060 } };
        static void Doormat(Sculpt m, double[] o, double hx, double hz, int seed)
        {
            const double UP = .0085; int nx = 2 * (int)Math.Round(hx / .0150) + 1, nz = 7; var dye = MATDYES[(int)(Sculpt.Dice(seed, 31) * MATDYES.Length) % MATDYES.Length]; double X(int i) => o[0] - hx + 2 * hx * i / nx; double Z(int j) => o[2] - hz + 2 * hz * j / nz;
            for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++)
                {
                    bool over = (i + j) % 2 == 0, dyed = i == 1 || i == nx - 2; var c = dyed ? dye : STRAWGOLD; double light = (over ? 1.04 : .74) * (.93 + .14 * Sculpt.Dice(seed + i, j)); double[] n(double a, double b) => Sculpt.Unit(C(over ? .5 * a : 0, 1, over ? 0 : .5 * b));
                    int k = m.Corner(C(X(i), o[1] + UP, Z(j)), n(-1, -1), c, light); m.Corner(C(X(i + 1), o[1] + UP, Z(j)), n(1, -1), c, light); m.Corner(C(X(i + 1), o[1] + UP, Z(j + 1)), n(1, 1), c, light); m.Corner(C(X(i), o[1] + UP, Z(j + 1)), n(-1, 1), c, light); m.Face(k, k + 1, k + 2); m.Face(k, k + 2, k + 3);
                }
            foreach (int s in new[] { -1, 1 })
            {
                foreach (bool side in new[] { false, true })
                {
                    var g = side ? C(s, .2, 0) : C(0, .2, s); double[] At(int e, double y) => side ? C(o[0] + s * hx, o[1] + y, o[2] + e * hz) : C(o[0] + e * hx, o[1] + y, o[2] + s * hz); int k = m.Corner(At(-1, UP), g, STRAWGOLD, .80); m.Corner(At(1, UP), g, STRAWGOLD, .80); m.Corner(At(1, 0), g, STRAWGOLD, .45); m.Corner(At(-1, 0), g, STRAWGOLD, .45); m.Face(k, k + 1, k + 2); m.Face(k, k + 2, k + 3);
                }
                for (int j = 0; j < nz; j++) { double z = (Z(j) + Z(j + 1)) / 2, x = o[0] + s * hx, tip = .0130 + .0060 * Sculpt.Dice(seed + j, s + 5); int k = m.Corner(C(x, o[1] + UP * .8, z - .0048), C(0, 1, 0), STRAWGOLD, .95); m.Corner(C(x, o[1] + UP * .8, z + .0048), C(0, 1, 0), STRAWGOLD, .95); m.Corner(C(x + s * tip, o[1] + .0015, z + .004 * (Sculpt.Dice(j, seed) - .5)), C(0, 1, 0), STRAWGOLD, 1.12); m.Face(k, k + 1, k + 2); }
            }
        }
        // round tiles along a ridge or a hip, each over the end of the next
        static void Ridgetiles(Sculpt m, double[] a, double[] b, int rgb, double r, int seed)
        {
            if (a[1] > b[1]) (a, b) = (b, a); var d = Sculpt.Less(b, a); int n = Math.Max(2, (int)Math.Round(Cottages.Far(a, b) / .110)); for (int k = 0; k < n; k++) { double t0 = (double)k / n, t1 = Math.Min(1.0, (k + 1.12) / n); m.Stick(new[] { Plus(Plus(a, d, t0), C(0, 1, 0), .0060), Plus(Plus(a, d, t1), C(0, 1, 0), .0025) }, new[] { r * 1.14, r * .92 }, Workshops.Tint(rgb, .80 + .20 * Sculpt.Dice(k, seed)), t => 1, 7); }
        }
        // boards one over the other on an upright wall, from a to b at its foot and from y0 to y1; edge: how far they are cut in at a height, on each side
        static void Clapboards(Sculpt m, double[] a, double[] b, double[] g, double y0, double y1, int rgb, int seed, Func<double, double> cut0 = null, Func<double, double> cut1 = null)
        {
            var d = Sculpt.Unit(Sculpt.Less(b, a)); double l = Cottages.Far(a, b); int n = Math.Max(2, (int)Math.Round((y1 - y0) / .062)); double high = (y1 - y0) / n; for (int k = 0; k < n; k++)
            {
                double low = y0 + high * k, top = low + high * 1.02, own = .93 + .11 * Sculpt.Dice(k, seed); double[] P(double u, double y, double o) { var q = Plus(Plus(a, d, u), g, o); return C(q[0], y, q[2]); } double u0 = cut0 == null ? 0 : cut0(low), u1 = l - (cut1 == null ? 0 : cut1(low)), v0 = cut0 == null ? 0 : cut0(top), v1 = l - (cut1 == null ? 0 : cut1(top)); if (u1 - u0 < .02) continue; if (v1 < v0) v0 = v1 = (v0 + v1) / 2;
                var up = Sculpt.Unit(Plus(g, C(0, 1, 0), .10)); int f = m.Corner(P(u0, low, .0110), up, Workshops.Tint(rgb, own * 1.03), 1); m.Corner(P(u1, low, .0110), up, Workshops.Tint(rgb, own * 1.03), 1); m.Corner(P(v1, top, .0040), up, Workshops.Tint(rgb, own * .93), 1); m.Corner(P(v0, top, .0040), up, Workshops.Tint(rgb, own * .93), 1); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); Planks.Board(m, f, d, C(0, 1, 0), P(l * .5, (low + top) / 2, 0), k * 2.3 + seed, true);
                var dark = Workshops.Tint(rgb, .58); f = m.Corner(P(u0, low, 0), C(0, -1, 0), dark, 1); m.Corner(P(u1, low, 0), C(0, -1, 0), dark, 1); m.Corner(P(u1, low, .0110), C(0, -1, 0), dark, 1); m.Corner(P(u0, low, .0110), C(0, -1, 0), dark, 1); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
            }
        }
        // a shutter: a frame with slats that lie aslant; o: its middle, g: the way out of the wall
        static void Louvred(Sculpt m, double[] o, double[] g, double wide, double high, int rgb, int seed) => Posed(m, o, C(0, 1, 0), g, q =>
        {
            double[] T(double k) => Workshops.Tint(rgb, k); double rim = Math.Min(.0065, wide * .3); foreach (int s in new[] { -1, 1 }) Tooth(q, C(s * (wide - rim), 0, 0), rim, high, .0085, T(1.04)); foreach (double y in high > .08 ? new[] { -high + .009, 0, high - .009 } : new[] { -high + .007, high - .007 }) Tooth(q, C(0, y, 0), wide - rim * 2, .0085, .0078, T(.98));
            int n = Math.Max(3, (int)Math.Round(2 * high / .024)); double w = wide - rim * 1.8; for (int k = 0; k < n; k++) { double y = -high + .010 + (2 * high - .020) * (k + .5) / n, h = (high - .010) / n; int f = m.Count; q.Corner(C(-w, y - h * .8, .0056), C(0, .45, .89), T(1.02), 1); q.Corner(C(w, y - h * .8, .0056), C(0, .45, .89), T(1.02), 1); q.Corner(C(w, y + h * 1.1, -.0020), C(0, .45, .89), T(.62), 1); q.Corner(C(-w, y + h * 1.1, -.0020), C(0, .45, .89), T(.62), 1); f = q.Count - 4; q.Face(f, f + 1, f + 2); q.Face(f, f + 2, f + 3); }
        });
        // round points cut in a board that hangs under an edge from a to b
        static void Scallops(Sculpt m, double[] a, double[] b, double[] g, int n, double high, double[] c)
        {
            var d = Sculpt.Less(b, a); foreach (int s in new[] { 1, -1 }) for (int k = 0; k < n; k++) { double[] P(double u, double y) { var q = Plus(Plus(a, d, (k + u) / n), g, s * .0035); return C(q[0], q[1] - y, q[2]); } var w = C(g[0] * s, g[1] * s, g[2] * s); double light = s > 0 ? 1.02 : .72; int f = m.Corner(P(0, 0), w, c, light * .86); m.Corner(P(1, 0), w, c, light * .86); m.Corner(P(1, high * .45), w, c, light); m.Corner(P(.80, high * .86), w, c, light); m.Corner(P(.5, high), w, c, light); m.Corner(P(.20, high * .86), w, c, light); m.Corner(P(0, high * .45), w, c, light); for (int i = 1; i < 6; i++) m.Face(f, f + i, f + i + 1); if (Planks.Painted(c)) Planks.Board(m, f, C(0, 1, 0), Sculpt.Unit(d), P(.5, high / 2), k * 1.7 + n, true); }
        }
        // a small roof over a window or a door, on the wall at o
        static void Hooded(Sculpt m, double[] o, double[] g, double wide, double[] c, int seed) => Posed(m, o, C(0, 1, 0), g, q => { Beam(q, C(0, 0, .014), C(wide, .0090, .0230), c, seed, 1, .3); Tooth(q, C(0, -.0140, .008), wide - .014, .0055, .0130, Lit(c, .86)); });
        static void Spindle(Sculpt m, double x, double z, double y0, double y1, double r, double[] c) { double h = y1 - y0; Ornaments.Put(m, q => Turn(q, new[,] { { r * 1.1, 0 }, { r * 1.1, h * .14 }, { r * .55, h * .22 }, { r * 1.20, h * .50 }, { r * .55, h * .78 }, { r * 1.1, h * .86 }, { r * 1.1, h } }, 7, (k, w) => Lit(c, k == 2 || k == 4 ? .84 : 1)), C(x, y0, z), 1); }
        // the curved piece in the corner between a post and the beam it carries; way: along the beam
        static void Knee(Sculpt m, double[] corner, double[] way, double size, double[] c)
        {
            var at = new double[6][]; for (int k = 0; k < 6; k++) { double w = Math.PI / 2 * k / 5; at[k] = Plus(Plus(corner, way, size * (1 - Math.Cos(w))), C(0, 1, 0), -size + size * Math.Sin(w)); } m.Stick(at, Even(6, .0068), c, t => .98, 5); Orb(m, Plus(Plus(corner, way, size * .20), C(0, 1, 0), -size * .20), .0120, .0120, .0100, y => c, 7, 5);
        }
        static void Bloombox(Sculpt m, double x, double y, double z, double wide, double high, double deep, int seed, int away = 1)      // away: -1 where the wall is on the side of the larger z
        {
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(x, y, z + s * (deep - .005)), C(wide, high, .0055), Lit(HONEYWOOD, s * away > 0 ? 1 : .8), seed + s, 1, .3); Beam(m, C(x + s * (wide - .006), y, z), C(.0060, high * .96, deep - .010), Lit(HONEYWOOD, .9), seed + 3 + s, 2, .3); Slat(m, C(x + s * wide * .62, y - high * .9, z + away * deep * .8), C(x + s * wide * .62, y - high - .045, z - away * deep * .7), C(0, .4, away), .0055, .0055, HONEYWOOD, seed + 6 + s); }
            int f = m.Corner(C(x - wide + .010, y + high - .007, z - deep + .008), C(0, 1, 0), POTEARTH, 1); m.Corner(C(x + wide - .010, y + high - .007, z - deep + .008), C(0, 1, 0), POTEARTH, 1); m.Corner(C(x + wide - .010, y + high - .007, z + deep - .008), C(0, 1, 0), POTEARTH, 1); m.Corner(C(x - wide + .010, y + high - .007, z + deep - .008), C(0, 1, 0), POTEARTH, 1); m.Face(f, f + 2, f + 1); m.Face(f, f + 3, f + 2);
            for (int k = 0; k < 26; k++) { double u = -wide * .92 + wide * 1.84 * (k + .5) / 26, w = 6.28 * Sculpt.Dice(k, seed), over = k % 4 == 0 ? -.55 : .5 + .6 * Sculpt.Dice(k, seed + 1); var way = Sculpt.Unit(C(.7 * Math.Cos(w), over, away * (over < 0 ? 1.0 : .3 + .7 * Math.Sin(w)))); Crowns.Blade(m, C(x + u, y + high - .006, z + away * deep * (over < 0 ? .75 : .5 * Math.Sin(w))), way, Sculpt.Unit(C(0, over < 0 ? .5 : 1, away)), .040 + .018 * Sculpt.Dice(k, seed + 2), BOXLEAF, .80 + .45 * Sculpt.Dice(k, seed + 3)); }
            for (int k = 0; k < 9; k++) { double u = -wide * .86 + wide * 1.72 * k / 8, lift = .030 + .022 * Sculpt.Dice(k, seed + 5); Shrubs.Bloom(m, C(x + u, y + high + lift, z + away * deep * (k % 2 == 0 ? .55 : -.05)), Sculpt.Unit(C(.35 * (Sculpt.Dice(k, seed + 6) - .5), .75, .75 * away)), .0290 + .006 * Sculpt.Dice(k, seed + 7), 5, k % 3 == 0 ? PETALROSE : k % 3 == 1 ? PETALSUN : PETALMILK, k % 3 == 1 ? C(.62, .25, .03) : C(.94, .70, .14), .35, k); }
        }
        // a door of boards with two ledges, a little window and a brass knob; o: its middle, looking to the front
        static void Housedoor(Sculpt m, double[] o, double wide, double high, int seed)
        {
            const int N = 5; double w = wide / N; for (int k = 0; k < N; k++) Tooth(m, C(o[0] - wide + w * (2 * k + 1), o[1], o[2]), w - .0012, high, .0120, Lit(DOORWOOD, .88 + .26 * Sculpt.Dice(k, seed))); foreach (double y in new[] { -.72, -.06 }) Beam(m, C(o[0], o[1] + high * y, o[2] + .0140), C(wide * .96, .0130, .0050), Lit(DOORWOOD, 1.15), seed + 7 + (int)(y * 20), 1, .3);
            double top = o[1] + high * .50; Tooth(m, C(o[0], top, o[2] + .0125), wide * .56, high * .28, .0040, Workshops.Tint(0xFFF2CF, 1)); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Tooth(m, C(o[0] + a * wide * .25, top + b * high * .125, o[2] + .0150), wide * .21, high * .105, .0025, DUSKGLASS);
            foreach (double y in new[] { -.72, .84 }) m.Stick(new[] { C(o[0] - wide * .98, o[1] + high * y, o[2] + .0205), C(o[0] - wide * .20, o[1] + high * y, o[2] + .0205) }, new[] { .0055, .0030 }, WROUGHT, t => 1.3, 5); Posed(m, C(o[0] + wide * .74, o[1] - high * .16, o[2] + .0120), C(0, 0, 1), null, q => Turn(q, new[,] { { .0135, 0 }, { .0130, .0040 }, { .0050, .0055 }, { .0048, .0120 }, { .0110, .0170 }, { .0110, .0230 }, { 0, .0280 } }, 10, (k, v) => BRASS));
        }
        // a lantern on the wall that is lit in the evening
        static void Porchlamp(Sculpt m, double[] o)
        {
            m.Stick(new[] { C(o[0], o[1] + .030, o[2]), C(o[0], o[1] + .044, o[2] + .020), C(o[0], o[1] + .036, o[2] + .040) }, Even(3, .0032), WROUGHT, t => 1.2, 5); Tooth(m, C(o[0], o[1], o[2] + .040), .0110, .0170, .0110, Festivities.PAPER); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Tooth(m, C(o[0] + a * .0115, o[1], o[2] + .040 + b * .0115), .0016, .0180, .0016, WROUGHT); foreach (int s in new[] { -1, 1 }) Tooth(m, C(o[0], o[1] + s * .0190, o[2] + .040), .0150, .0024, .0150, WROUGHT); Ornaments.Put(m, q => Turn(q, new[,] { { .0190, 0 }, { .0120, .0100 }, { .0040, .0150 }, { 0, .0170 } }, 4, (k, w) => WROUGHT), C(o[0], o[1] + .0210, o[2] + .040), 1, Math.PI / 4);
        }

        static int Shaded(int rgb, double k) => (int)Math.Round((rgb >> 16 & 255) * k) << 16 | (int)Math.Round((rgb >> 8 & 255) * k) << 8 | (int)Math.Round((rgb & 255) * k);
        // a settler's house: p, c: its corners, turned to the axes; parts: its loose parts; what stays as it was goes into rest
        internal static void Cottage(Sculpt m, IReadOnlyList<float> p, IReadOnlyList<float> c, List<Sculpt.Part> parts, double[] flue, List<int> rest, string trade = null, string kin = null, bool hall = false)
        {
            var trim = Workshops.Tint(0xFFF2CF, 1); var walls = parts.FindAll(q => q.Faces == 12 && q.Half(0) > .15 && q.Half(2) > .15 && q.Half(1) > .10); double deck = .085; foreach (var q in parts) if (q.Faces == 12 && q.Half(0) > .6 && q.Half(2) > .6 && q.Half(1) > .03 && q.Hi[1] < .3) deck = q.Hi[1];
            if (trade != null) { parts = new List<Sculpt.Part>(parts); Workplace(m, trade, parts, rest, deck, trim); } if (kin != null) { parts = new List<Sculpt.Part>(parts); if (kin == "palm") Strawhut(m, hall, parts, rest, deck); else Hillhouse(m, kin, hall, parts, rest, deck, trim); }
            int Paint(Sculpt.Part q) => Cottages.Rgb(q.Col[0], q.Col[1], q.Col[2]); bool Is(double v, double like, double e = .0045) => Math.Abs(v - like) < e;
            // the way out of the wall that a flat part hangs on
            double[] Out(Sculpt.Part q) { double x = q.Mid(0), z = q.Mid(2), best = 1e9; double[] way = C(0, 0, 1); foreach (var w in walls) { if (q.Mid(1) < w.Lo[1] - .02 || q.Mid(1) > w.Hi[1] + .02) continue; bool alongX = x > w.Lo[0] - .02 && x < w.Hi[0] + .02, alongZ = z > w.Lo[2] - .02 && z < w.Hi[2] + .02; void Try(bool on, double off, double[] n) { off = Math.Abs(off); if (on && off < best) { best = off; way = n; } } Try(alongX, z - w.Hi[2], C(0, 0, 1)); Try(alongX, z - w.Lo[2], C(0, 0, -1)); Try(alongZ, x - w.Hi[0], C(1, 0, 0)); Try(alongZ, x - w.Lo[0], C(-1, 0, 0)); } return way; }
            var posts = new List<Sculpt.Part>(); var beams = new List<Sculpt.Part>(); var columns = new List<Sculpt.Part>(); bool chimney = false; int seed = 9900; int shutter = 0x167888; foreach (var q in parts) if (q.Faces == 12 && q.Col[2] > q.Col[0] * 2.2 && Is(q.Half(1), .132)) { shutter = Paint(q); break; } Sculpt.Part head = null; foreach (var q in parts) if (q.Faces == 12 && q.Half(0) > .5 && Is(q.Half(1), .023) && q.Half(2) < .025) head = q;
            foreach (var q in parts)
            {
                seed += 7; double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2), hx = q.Half(0), hy = q.Half(1), hz = q.Half(2), low = q.Lo[1], top = q.Hi[1]; int rgb = Paint(q); bool teal = q.Col[2] > q.Col[0] * 2.2 && !Evening.Glass((rgb >> 16 & 255) / 255.0, (rgb >> 8 & 255) / 255.0, (rgb & 255) / 255.0), cream = q.Col[0] > .85 && q.Col[1] > .7 && q.Col[2] > .4; int sx = Math.Sign(x), sz = Math.Sign(z);
                if (flue != null && low > .6 && q.Faces < 12 && Math.Abs(x - flue[0]) < .02 && Math.Abs(z - flue[2]) < .02 && hx < .12) { if (!chimney) { chimney = true; double foot = 9; foreach (var w in parts) if (w.Faces < 12 && Math.Abs(w.Mid(0) - flue[0]) < .02 && Math.Abs(w.Mid(2) - flue[2]) < .02) foot = Math.Min(foot, w.Lo[1]); Chimney(m, flue[0], flue[2], .0640, foot, flue[1] - .100, 9801); } continue; }
                // roofs: the seams go, the slopes get their tiles, two-coloured ones are cloth
                if ((q.Faces == 24 || q.Faces == 30) && Math.Min(hx, hz) < .20 && !cream && hy > .05) continue;
                if (q.Faces == 18 && hy < .02 && Math.Max(hx, hz) > .15 && low > .5) continue;
                if (q.Faces == 104 || q.Faces == 10 && hy > .05 || q.Faces == 14)
                {
                    rest.AddRange(q.At); var slopes = Cottages.Slopes(p, c, q); bool small = Math.Max(hx, hz) < .30; var kind = q.Faces != 10 ? Laid.Beaver : small || hz < .25 || kin == "pass" ? Laid.Point : Laid.Shake; if (kin == "snow") foreach (var s in slopes) s.Rgb = Shaded(s.Rgb, .66); foreach (var s in slopes) { if (s.Cloth) { Scallops(m, C(s.A[0], s.A[1] + .002, s.A[2] + .004), C(s.B[0], s.B[1] + .002, s.B[2] + .004), C(0, 0, 1), 14, .034, trim); continue; } Shingled(m, s, small ? .066 : .088, small ? .068 : .096, kind, seed + slopes.IndexOf(s) * 101); }
                    for (int a = 0; a < slopes.Count; a++) for (int b = a + 1; b < slopes.Count; b++)
                        {
                            var one = slopes[a]; var two = slopes[b]; if (one.Cloth) continue; double[] e = null, f = null; foreach (var v in new[] { one.A, one.B, one.C, one.D }) foreach (var w in new[] { two.A, two.B, two.C, two.D }) if (Cottages.Far(v, w) < .012) { if (e == null) e = v; else if (Cottages.Far(e, v) > .05) f = v; } if (f == null) continue; Ridgetiles(m, e, f, one.Rgb, small ? .0150 : .0205, seed + a * 5 + b);
                            if (Math.Abs(e[1] - f[1]) < .01) foreach (var v in new[] { e, f }) { double r = small ? .7 : 1; m.Stick(new[] { C(v[0], v[1] - .01, v[2]), C(v[0], v[1] + .046 * r, v[2]), C(v[0], v[1] + .092 * r, v[2]) }, new[] { .0105 * r, .0085 * r, .0020 }, trim, t => 1, 7); Orb(m, C(v[0], v[1] + .048 * r, v[2]), .0170 * r, .0155 * r, .0170 * r, h => trim, 9, 6); }
                        }
                    if (q.Faces == 10) Gabled(m, p, c, q, trim, seed); continue;
                }
                if (q.Faces == 49) { if (!Sailcloth(m, p, c, q, seed)) rest.AddRange(q.At); continue; }      // step U1065
                if (q.Faces == 59) { Ornaments.Put(m, v => TerraMir.Core.Stilts.Pot(v.Pos, v.Nor, v.Col, v.Tri, 0, 0, 0, seed / 7), C(x, low, z), 1.30); continue; }
                if (q.Faces == 27) continue;
                if (q.Faces == 21) { double up = Math.Min(top, deck - .030); if (hy > .15) m.Stick(new[] { C(x, low + .036, z), C(x, (low + up) / 2, z), C(x, up, z) }, new[] { .0460, .0420, .0400 }, OAKEN, t => .95, 10); else Beam(m, C(x, (low + up) / 2, z), C(.0560, (up - low) / 2, .0540), Lit(FIELDSTONE, .95), seed, 1, .30); continue; }
                if ((q.Faces == 15 || q.Faces == 18) && hx < .04 && hy < .04) continue;      // the leaves and blossoms of the flower box
                if (q.Faces != 12) { rest.AddRange(q.At); continue; }

                if (hx > .6 && hz > .6 && top < .3)
                {
                    if (hy < .03) continue; int n = (int)Math.Round(hx * 2 / .118); double w = hx / n; for (int k = 0; k < n; k++) Beam(m, C(x - hx + w * (2 * k + 1), top - .0115, z), C(w - .0016, .0115, hz + .006 * Sculpt.Dice(k, 9)), Lit(PORCHWOOD, .84 + .30 * Sculpt.Dice(k, 11)), seed + k, 2, .25);
                    foreach (int s in new[] { -1, 1 }) { Beam(m, C(x, low + .020, z + s * (hz - .012)), C(hx - .004, .036, .0120), Lit(PORCHWOOD, .62), seed + 40 + s, 1, .3); Beam(m, C(x + s * (hx - .012), low + .020, z), C(.0120, .036, hz - .024), Lit(PORCHWOOD, .62), seed + 43 + s, 2, .3); } continue;
                }
                if (Is(hy, .032, .003) && hx > .12 && hx < .25 && z > .6 && top < .35)      // the steps up to the porch
                {
                    Beam(m, C(x, top - .011, z + .004), C(hx + .010, .0110, hz + .002), Lit(PORCHWOOD, 1.02), seed, 1, .3); Beam(m, C(x, y - .012, z - hz * .55), C(hx - .006, hy - .010, .0080), Lit(PORCHWOOD, .70), seed + 1, 1, .2); if (top > deck - .03) foreach (int s in new[] { -1, 1 }) Slat(m, C(x + s * hx, top - .040, z - hz + .01), C(x + s * hx, top - .040 - .140, z - hz + .01 + .160), C(s, 0, 0), .0300, .0090, Lit(PORCHWOOD, .80), seed + 3 + s); continue;
                }
                if (walls.Contains(q)) { rest.AddRange(q.At); foreach (int s in new[] { -1, 1 }) { double z0 = s > 0 ? q.Hi[2] : q.Lo[2], x0 = s > 0 ? q.Hi[0] : q.Lo[0]; Clapboards(m, C(q.Lo[0], 0, z0), C(q.Hi[0], 0, z0), C(0, 0, s), low + .035, top - .002, rgb, seed); Clapboards(m, C(x0, 0, q.Lo[2]), C(x0, 0, q.Hi[2]), C(s, 0, 0), low + .035, top - .002, rgb, seed); } continue; }
                if (cream && Is(hx, hz, .002) && hx > .0190 && hx < .0260 && hy > .15 && low < deck + .08) { columns.Add(q); Turned(m, x, z, low, top, .0235, trim, 9); if (head != null) { Knee(m, C(x - sx * .018, head.Lo[1], z), C(-sx, 0, 0), .085, trim); } continue; }
                if (q == head) { rest.AddRange(q.At); var a = C(q.Lo[0] + .04, low + .002, z + .006); var b = C(q.Hi[0] - .04, low + .002, z + .006); Scallops(m, a, b, C(0, 0, 1), 18, .026, trim); continue; }
                if (teal && hx < .15 && hz < .15) { bool thin = hy < .01; if (thin) continue; if (Is(hx, hz, .002)) { posts.Add(q); Beam(m, C(x, y, z), C(hx * .86, hy, hz * .86), Workshops.Tint(rgb, 1), seed, 1, .25); continue; } var g = Out(q); Louvred(m, C(x, y, z), g, Math.Abs(g[0]) > .5 ? hz : hx, hy, rgb, seed); continue; }
                if (teal && hy < .02 && low > deck && hx > .15 && hz < .03) { Beam(m, C(x, y, z), C(hx, .0110, .0125), Workshops.Tint(rgb, 1), seed, 1, .35); continue; }
                if (cream && hy > .2 && hx < .02 && hz < .02) { Beam(m, C(x, y, z), C(hx, hy, hz), trim, seed, 1, .28); continue; }      // step U1141: the boards at the corners
                if (cream && Is(hy, .015, .002) && hx > .15 && z > .5) { Beam(m, C(x, y, z), C(hx + .006, .0125, .0200), trim, seed, 1, .40); continue; }
                if (cream && hx < .012 && Is(hy, .083, .003)) { Spindle(m, x, z, low, top, .0095, trim); continue; }
                if (Is(hy, .140, .0055) && Math.Min(hx, hz) < .0185 && Math.Max(hx, hz) > .09 && Math.Max(hx, hz) < .16 && q.Col[0] > .8) { rest.AddRange(q.At); var g = Out(q); double wide = Math.Max(hx, hz); Hooded(m, C(x + g[0] * -.004, top + .010, z + g[2] * -.004), g, wide + .016, trim, seed); if (z < .1 || Math.Abs(g[2]) < .5) Beam(m, C(x + g[0] * .012, low - .006, z + g[2] * .012), Math.Abs(g[0]) > .5 ? C(.0260, .0085, wide + .012) : C(wide + .012, .0085, .0260), trim, seed + 1, 1, .3); continue; }
                if (cream && Is(hy, .060, .003) && Is(hx, .060, .004) && hz < .014) { rest.AddRange(q.At); Louvred(m, C(x, y, z + hz + .004), C(0, 0, 1), hx * .80, hy * .80, shutter, seed); Hooded(m, C(x, top + .008, z - .004), C(0, 0, 1), hx + .010, trim, seed + 2); continue; }      // the hatch in the gable
                if ((Is(hy, .245, .006) || rgb == 0xF1D8AC && hy > .15) && hx > .09 && hx < .13) { rest.AddRange(q.At); Hooded(m, C(x, top + .009, z - .004), C(0, 0, 1), hx + .018, trim, seed); Porchlamp(m, C(x + hx + .050, top - .045, z - .004)); continue; }
                if ((Is(hy, .239, .006) || rgb == 0x9A6948 && hy > .15) && hx > .075 && hx < .11) { Housedoor(m, C(x, y, z), hx, hy, seed); Doormat(m, C(x, deck, z + .090), hx * .98, .0480, seed); continue; }
                if (hx < .02 && hy < .02 && hz < .02 && q.Col[0] > .6 && q.Col[2] < .15) continue;      // the old knob
                if (Is(hy, .025, .002) && hx > .14 && hx < .18 && hz < .05) { Bloombox(m, x, y, z, hx, hy, hz, seed, Out(q)[2] < 0 ? -1 : 1); continue; }
                // a flat roof: its parapet, its floor, the bower on it
                if (cream && Is(hy, .037, .002) && Math.Min(hx, hz) < .02) { bool alongX = hx > hz; Beam(m, C(x, y - .004, z), C(hx, hy - .004, hz), trim, seed, 1, .10); Beam(m, C(x, top + .002, z), C(hx + (alongX ? .020 : .010), .0080, hz + (alongX ? .010 : -.002)), Lit(trim, 1.03), seed + 1, 1, .40); continue; }
                if (Is(hy, .010, .002) && hx > .15 && hz > .15) { rest.AddRange(q.At); int nx = (int)Math.Round(hx * 2 / .094), nz = (int)Math.Round(hz * 2 / .094); for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { double a = q.Lo[0] + hx * 2 * i / nx + .0025, b = q.Lo[0] + hx * 2 * (i + 1) / nx - .0025, d = q.Lo[2] + hz * 2 * j / nz + .0025, e = q.Lo[2] + hz * 2 * (j + 1) / nz - .0025, h = top + .0030; var own = Lit(TERRACE, .84 + .32 * Sculpt.Dice(i, j + 9)); int f = m.Corner(C(a, h, d), C(0, 1, 0), own, 1); m.Corner(C(b, h, d), C(0, 1, 0), own, 1); m.Corner(C(b, h, e), C(0, 1, 0), own, 1); m.Corner(C(a, h, e), C(0, 1, 0), own, 1); m.Face(f, f + 2, f + 1); m.Face(f, f + 3, f + 2); } continue; }
                if (hz > .25 && hx < .04 && Is(hy, .019, .002) && low > .8) { beams.Add(q); Beam(m, C(x, y, z), C(.0170, .0190, hz), PORCHWOOD, seed, 2, .35); continue; }
                rest.AddRange(q.At);
            }
            if (posts.Count == 4 && beams.Count > 2) Bower(m, posts, beams);
        }
        // the upright faces of a gable: boards, and points cut in a board under the edges
        static void Gabled(Sculpt m, IReadOnlyList<float> p, IReadOnlyList<float> c, Sculpt.Part q, double[] trim, int seed)
        {
            for (int t = 0; t + 2 < q.At.Count; t += 3)
            {
                double[] V(int k) => C(p[q.At[t + k] * 3], p[q.At[t + k] * 3 + 1], p[q.At[t + k] * 3 + 2]); var v = new[] { V(0), V(1), V(2) }; var n = Rounding.Cross(Sculpt.Less(v[1], v[0]), Sculpt.Less(v[2], v[0])); double l = Math.Sqrt(Rounding.Dot(n, n)); if (l < .03 || Math.Abs(n[1]) > .05 * l) continue; Array.Sort(v, (a, b) => a[1].CompareTo(b[1])); if (v[1][1] - v[0][1] > .01) continue;      // foot, foot, peak
                double[] a0 = v[0], b0 = v[1], peak = v[2]; var g = Sculpt.Unit(n); g[1] = 0; var middle = C(q.Mid(0) - a0[0], 0, q.Mid(2) - a0[2]); if (Rounding.Dot(g, middle) > 0) g = C(-g[0], 0, -g[2]); int k0 = q.At[t]; int rgb = Cottages.Rgb(c[k0 * 3], c[k0 * 3 + 1], c[k0 * 3 + 2]); var d = Sculpt.Unit(Sculpt.Less(b0, a0)); double wide = Cottages.Far(a0, b0), at = Rounding.Dot(Sculpt.Less(peak, a0), d), high = peak[1] - a0[1];
                Clapboards(m, a0, b0, g, a0[1] + .012, peak[1] - .020, rgb, seed + 3, y => at * Math.Max(0, y - a0[1]) / high, y => (wide - at) * Math.Max(0, y - a0[1]) / high);
                foreach (var foot in new[] { a0, b0 }) { var hang = C(0, -.004, 0); double slope = Cottages.Far(foot, peak); Scallops(m, Plus(Plus(foot, g, .0200), hang, 1), Plus(Plus(peak, g, .0200), hang, 1), g, Math.Max(3, (int)Math.Round(slope / .062)), slope > .4 ? .044 : .026, trim); }
            }
        }
        // the bower on a flat roof: two beams on its posts under the laths, a vine up one post and over them
        static void Bower(Sculpt m, List<Sculpt.Part> posts, List<Sculpt.Part> beams)
        {
            double x0 = 9, x1 = -9, z0 = 9, z1 = -9, top = -9, low = 9; foreach (var q in posts) { x0 = Math.Min(x0, q.Mid(0)); x1 = Math.Max(x1, q.Mid(0)); z0 = Math.Min(z0, q.Mid(2)); z1 = Math.Max(z1, q.Mid(2)); top = Math.Max(top, q.Hi[1]); low = Math.Min(low, q.Lo[1]); } var c = Workshops.Tint(Cottages.Rgb(posts[0].Col[0], posts[0].Col[1], posts[0].Col[2]), 1);
            foreach (double z in new[] { z0, z1 }) { Beam(m, C((x0 + x1) / 2, top - .010, z), C((x1 - x0) / 2 + .075, .0150, .0130), c, 9851, 1, .30); foreach (int s in new[] { -1, 1 }) Knee(m, C(s < 0 ? x0 + .016 : x1 - .016, top - .022, z), C(-s, 0, 0), .070, c); } double over = beams[0].Hi[1] + .004;
            var way = new[] { C(x0 - .022, low, z1 + .022), C(x0 - .026, (low + top) / 2, z1 + .020), C(x0 - .010, over + .010, z1 + .010), C(x0 + (x1 - x0) * .40, over + .016, z1 - .120), C(x1 - .020, over + .010, z0 + (z1 - z0) * .42) }; m.Stick(way, new[] { .0085, .0075, .0065, .0050, .0030 }, OAKEN, t => .9, 6);
            Monuments.Ivy(m, way[0], way[2], Sculpt.Unit(C(-.6, .2, .8)), .070, 14, 9861); Monuments.Ivy(m, way[2], way[3], C(0, 1, 0), .150, 26, 9862); Monuments.Ivy(m, way[3], way[4], C(0, 1, 0), .150, 26, 9863); for (int k = 0; k < 14; k++) { double t = Sculpt.Dice(k, 9864) * 1.98; var a = way[2 + (int)t]; var b = way[3 + (int)t]; var at = Plus(a, Sculpt.Less(b, a), t - (int)t); Shrubs.Bloom(m, C(at[0] + .16 * (Sculpt.Dice(k, 9865) - .5), over + .026, at[2] + .16 * (Sculpt.Dice(k, 9866) - .5)), Sculpt.Unit(C(.4 * (Sculpt.Dice(k, 9867) - .5), 1, .4 * (Sculpt.Dice(k, 9868) - .5))), .0300, 5, FUCHSIA, PETALMILK, .4, k); }
        }
    }
}
