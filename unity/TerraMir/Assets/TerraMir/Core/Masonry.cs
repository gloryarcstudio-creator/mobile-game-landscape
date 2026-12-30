// Step U786: the walls of the round towers (lighthouse, mill, observatory, the fort's four, the pavilion's floor) are round. The page turned them of ten or twelve sides, and every side was faced with
// stone for itself, so that the courses broke off at each edge. Here each side is cut into narrow strips that stand on the circle, and the stone runs round the wall in one piece. The new circle touches
// the middles of the old sides, for doors and windows stand there. Roofs that come to a point and everything with corners stay. Done before the cladding, triangle by triangle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Masonry
    {
        public static readonly string[] TYPES = { "light", "mill", "obs", "fort", "pavil", "terem", "birdst", "bld_nhall", "bld_shipyard", "bld_school", "bld_inn", "bld_sawmill2", "bld_quarry2" };
        public static bool Is(string type) => Array.IndexOf(TYPES, type) >= 0;
        const double LEAST = .25, SAME = .004; const int AROUND = 36;       // rings narrower than that stay; so many strips at least

        public readonly List<double> Pos = new List<double>(), Nor = new List<double>(), Uv = new List<double>();      // corners, three to a triangle: place, light, place on the tile
        public readonly List<int> From = new List<int>(), What = new List<int>();                                      // for each triangle the one of the model it was cut from, and what it is faced with
        public readonly HashSet<int> Gone = new HashSet<int>();                                                        // the triangles of the model that are not drawn any more

        sealed class Ring { public double Y, R; public readonly List<double> At = new List<double>(); public bool Tip; public bool Fits; public double Round; }

        // p: the corners of the model, three to a triangle; paint: their colours as painted (sRGB); null: there is no such wall
        public static Masonry Of(string type, float[] p, float[] paint)
        {
            if (!Is(type)) return null; var r = new Masonry(); foreach (var q in Sculpt.Split(p, paint)) if (Courtyard.Paved(type)) { var plan = Courtyard.Of(type); if (plan.Slab(q)) r.Yard(paint, q, plan); } else { if (q.Faces >= 30) r.Roof(p, paint, q); if (q.Faces >= 32) r.Part(p, paint, q); } return r.Gone.Count > 0 ? r : null;
        }

        void Part(float[] p, float[] paint, Sculpt.Part q)
        {
            double cx = q.Mid(0), cz = q.Mid(2); var rings = new List<Ring>(); var ring = new Dictionary<int, Ring>(); var turn = new Dictionary<int, double>();
            foreach (int k in q.At)
            {
                double x = p[k * 3] - cx, y = p[k * 3 + 1], z = p[k * 3 + 2] - cz, d = Math.Sqrt(x * x + z * z), w = Math.Atan2(z, x); var on = rings.Find(e => Math.Abs(e.Y - y) < SAME && Math.Abs(e.R - d) < SAME); if (on == null) rings.Add(on = new Ring { Y = y, R = d }); ring[k] = on; turn[k] = w;
                if (d > .02 && !on.At.Exists(a => Math.Abs(Apart(a, w)) < .02)) on.At.Add(w);
            }
            foreach (var e in rings)
            {
                int n = e.At.Count; if (e.R < LEAST || n < 8 || n > 16) continue; double step = 2 * Math.PI / n; e.Fits = e.At.TrueForAll(a => { double o = Apart(a, e.At[0]) / step; return Math.Abs(o - Math.Round(o)) < .06; }); e.Round = e.R * Math.Cos(step / 2);
            }
            // a ring at the foot of a cone stays as it is, with what lies between its corners
            for (int t = 0; t + 2 < q.At.Count; t += 3) for (int k = 0; k < 3; k++) if (ring[q.At[t + k]].R < .02) for (int o = 1; o < 3; o++) { var e = ring[q.At[t + (k + o) % 3]]; if (Math.Abs(e.Y - ring[q.At[t + k]].Y) > .02) e.Tip = true; }
            var uv = new double[6]; var c = new double[9];
            for (int t = 0; t + 2 < q.At.Count; t += 3)
            {
                int a = q.At[t], b = q.At[t + 1], d = q.At[t + 2]; Ring ra = ring[a], rb = ring[b], rd = ring[d]; bool Good(Ring e) => e.Fits && !e.Tip;
                for (int k = 0; k < 3; k++) for (int i = 0; i < 3; i++) c[k * 3 + i] = p[q.At[t + k] * 3 + i]; int what = Cladding.Face(c, paint[a * 3], paint[a * 3 + 1], paint[a * 3 + 2], uv); if (what == Cladding.TILES) continue;
                int mid = ra.R < .02 ? 0 : rb.R < .02 ? 1 : rd.R < .02 ? 2 : -1;
                if (mid >= 0)
                {
                    int e0 = q.At[t + (mid + 1) % 3], e1 = q.At[t + (mid + 2) % 3]; var e = ring[e0]; if (!Good(e) || ring[e1] != e) continue; double up = Up(c); Gone.Add(a / 3); int n = Cuts(e); double w0 = turn[e0], w1 = w0 + Apart(turn[e1], w0);
                    for (int k = 0; k < n; k++) { double u = w0 + (w1 - w0) * k / n, v = w0 + (w1 - w0) * (k + 1) / n; Flat(a / 3, what, up, cx, cz, e.Y, 0, 0, e.Round, u, e.Round, v, paint, a); } continue;
                }
                // two corners on one ring, the third on the other
                int one = ra == rb ? 2 : rb == rd ? 0 : ra == rd ? 1 : -1; if (one < 0) continue; int tip = q.At[t + one], p0 = q.At[t + (one + 1) % 3], p1 = q.At[t + (one + 2) % 3]; Ring far = ring[tip], near = ring[p0]; if (far == near || !Good(far) || !Good(near) || far.At.Count != near.At.Count) continue;
                double s0 = turn[p0], s1 = s0 + Apart(turn[p1], s0), st = s0 + Apart(turn[tip], s0); bool low = Math.Abs(st - s0) < .02; if (!low && Math.Abs(st - s1) > .02) continue; if (!low) { double o = s0; s0 = s1; s1 = o; }      // the third corner stands over s0
                Gone.Add(a / 3); int cut = Cuts(near); bool level = Math.Abs(far.Y - near.Y) < .02; double facing = level ? Up(c) : Out(c, cx, cz);
                for (int k = 0; k < cut; k++)
                {
                    double t0 = (double)k / cut, t1 = (k + 1.0) / cut, w0 = s0 + (s1 - s0) * t0, w1 = s0 + (s1 - s0) * t1; double[] A = On(near, near, 0, w0), B = On(near, near, 0, w1), C = On(far, near, t0, w0), D = On(far, near, t1, w1);
                    if (level) { Flat(a / 3, what, facing, cx, cz, near.Y, A[0], w0, B[0], w1, C[0], w0, paint, a); if (k + 1 < cut) Flat(a / 3, what, facing, cx, cz, near.Y, B[0], w1, D[0], w1, C[0], w0, paint, a); }
                    else { Wall(a / 3, what, facing, cx, cz, near, far, A, B, C); if (k + 1 < cut) Wall(a / 3, what, facing, cx, cz, near, far, B, D, C); }
                }
            }
        }
        // step U787 (Core/Courtyard): a paved yard with round corners on a wall that goes down into the slope
        void Yard(float[] paint, Sculpt.Part q, Courtyard.Plan plan)
        {
            int k0 = q.At[0], n = Courtyard.AROUND, turns = 0; for (int t = 0; t + 2 < q.At.Count; t += 3) Gone.Add(q.At[t] / 3); var from = new List<int>(Gone); var side = new Ring { Y = plan.Top }; double way = 0, size = Cladding.STUFF[Cladding.STONE].Size;
            void Add(int what, params double[][] c) { foreach (var p in c) { Pos.Add(p[0]); Pos.Add(p[1]); Pos.Add(p[2]); Uv.Add(p[3]); Uv.Add(p[4]); Nor.Add(p[5]); Nor.Add(p[6]); Nor.Add(p[7]); } From.Add(from[turns++ % from.Count]); What.Add(what); }
            double flags = Cladding.STUFF[Cladding.FLAGS].Size; double[] Top(double x, double z) => new[] { x, side.Y, z, 8 + x / flags, 8 - z / flags, 0, 1, 0 };
            for (int k = 0; k < n; k++)
            {
                double[] a = Courtyard.Edge(k, plan), b = Courtyard.Edge(k + 1, plan); double dx = b[0] - a[0], dz = b[1] - a[1], l = Math.Sqrt(dx * dx + dz * dz); Add(Cladding.FLAGS, Top(plan.X, plan.Z), Top(b[0], b[1]), Top(a[0], a[1]));
                double[] Low(double[] p, double y, double u) => new[] { p[0] + p[2] * (y < 0 ? .05 : 0), y, p[1] + p[3] * (y < 0 ? .05 : 0), 8 + u / size, 8 + y / size, p[2], 0, p[3] }; double y1 = side.Y, y0 = -Courtyard.DEEP; Add(Cladding.STONE, Low(a, y0, way), Low(a, y1, way), Low(b, y1, way + l)); Add(Cladding.STONE, Low(a, y0, way), Low(b, y1, way + l), Low(b, y0, way + l)); way += l;
            }
        }
        // step U794: a round roof that comes to a point. It had ten flat sides, on each of which the rows of tiles began anew; now the rows run round it, and it curves a little outward at the eaves.
        static readonly double[] ROWS = { .090, .222, .367, .506, .637, .789, .952 };      // where on the picture of the tiles a row begins, from below
        const double SAG = .055, EAVE = .034;
        void Roof(float[] p, float[] paint, Sculpt.Part q)
        {
            double cx = q.Mid(0), cz = q.Mid(2), top = q.Hi[1]; double Far(int k) { double x = p[k * 3] - cx, z = p[k * 3 + 2] - cz; return Math.Sqrt(x * x + z * z); } bool Tip(int k) => Far(k) < .02 && top - p[k * 3 + 1] < .01;
            double foot = 0, wide = 0; int sides = 0, first = -1; var c = new double[9]; var uv = new double[6];
            for (int t = 0; t + 2 < q.At.Count; t += 3)
            {
                int o = Tip(q.At[t]) ? 0 : Tip(q.At[t + 1]) ? 1 : Tip(q.At[t + 2]) ? 2 : -1; if (o < 0) continue; int a = q.At[t + (o + 1) % 3], b = q.At[t + (o + 2) % 3]; double r = Far(a), y = p[a * 3 + 1]; if (r < LEAST || Math.Abs(r - Far(b)) > SAME || Math.Abs(y - p[b * 3 + 1]) > SAME || top - y < .1) continue;
                for (int k = 0; k < 3; k++) for (int i = 0; i < 3; i++) c[k * 3 + i] = p[q.At[t + k] * 3 + i]; int f = q.At[t]; if (Cladding.Face(c, paint[f * 3], paint[f * 3 + 1], paint[f * 3 + 2], uv) != Cladding.TILES) continue; if (sides++ == 0) { foot = y; wide = r; first = f / 3; } else if (Math.Abs(r - wide) > SAME || Math.Abs(y - foot) > SAME) return;
            }
            if (sides < 8 || sides > 16 || sides < 10 && wide > .5) return;      // the pavilion has eight corners on purpose: a post stands under each
            // its flat sides and its floor go
            bool Its(int k) { double r = Far(k), y = p[k * 3 + 1]; return Tip(k) || Math.Abs(y - foot) < SAME && (r < .02 || Math.Abs(r - wide) < SAME); }
            var gone = new List<int>(); for (int t = 0; t + 2 < q.At.Count; t += 3) if (Its(q.At[t]) && Its(q.At[t + 1]) && Its(q.At[t + 2])) { gone.Add(q.At[t] / 3); Gone.Add(q.At[t] / 3); } int turns = 0;
            void Add(int what, params double[][] at)      // place (how far out, how high, which way), place on the picture, light (outward, up)
            {
                var g = Normal(new[] { at[0][0] * Math.Cos(at[0][2]), at[0][1], at[0][0] * Math.Sin(at[0][2]), at[1][0] * Math.Cos(at[1][2]), at[1][1], at[1][0] * Math.Sin(at[1][2]), at[2][0] * Math.Cos(at[2][2]), at[2][1], at[2][0] * Math.Sin(at[2][2]) }); double seen = 0; foreach (var e in at) seen += g[0] * e[5] * Math.Cos(e[2]) + g[1] * e[6] + g[2] * e[5] * Math.Sin(e[2]); if (seen < 0) (at[1], at[2]) = (at[2], at[1]);
                foreach (var e in at) { Pos.Add(cx + e[0] * Math.Cos(e[2])); Pos.Add(e[1]); Pos.Add(cz + e[0] * Math.Sin(e[2])); Uv.Add(e[3]); Uv.Add(e[4]); Nor.Add(e[5] * Math.Cos(e[2])); Nor.Add(e[6]); Nor.Add(e[5] * Math.Sin(e[2])); } From.Add(gone[turns++ % gone.Count]); What.Add(what);
            }
            double high = top - foot, size = Cladding.STUFF[Cladding.TILES].Size, slope = Math.Sqrt(high * high + wide * wide); double Rim(double t) => wide * (1 - t - SAG * 4 * t * (1 - t)); double Lean(double t) => -wide * (1 + SAG * 4 * (1 - 2 * t));
            double[] Side(double t, double w, double u, double v) { double d = Lean(t), l = Math.Sqrt(d * d + high * high); return new[] { t >= 1 ? 0 : Rim(t), foot + high * t, w, u, v, high / l, -d / l }; }
            int rows = Math.Max(3, (int)Math.Round(slope / size * ROWS.Length)); double Row(int k) => k / ROWS.Length + ROWS[k % ROWS.Length]; double all = Row(rows) - Row(0);
            for (int k = 0; k < rows; k++)
            {
                double t0 = (Row(k) - Row(0)) / all, t1 = k + 1 == rows ? 1 : (Row(k + 1) - Row(0)) / all, v0 = 8 + k + Row(k), v1 = 8 + k + Row(k + 1), times = Math.Max(1, Math.Round(2 * Math.PI * Rim((t0 + t1) / 2) / size)), own = k * .37;
                for (int s = 0; s < AROUND; s++)
                {
                    double w0 = 2 * Math.PI * s / AROUND, w1 = 2 * Math.PI * (s + 1) / AROUND, u0 = 8 + own - times * s / AROUND, u1 = 8 + own - times * (s + 1) / AROUND; Add(Cladding.TILES, Side(t0, w0, u0, v0), Side(t0, w1, u1, v0), Side(t1, w0, u0, v1)); if (t1 < 1) Add(Cladding.TILES, Side(t0, w1, u1, v0), Side(t1, w1, u1, v1), Side(t1, w0, u0, v1));
                }
            }
            for (int s = 0; s < AROUND; s++)      // the eaves and the ceiling
            {
                double w0 = 2 * Math.PI * s / AROUND, w1 = 2 * Math.PI * (s + 1) / AROUND, inner = wide - .012; double[] E(double r, double y, double w, double o, double up) => new[] { r, y, w, 0, 0, o, up }; double l = Math.Sqrt(EAVE * EAVE + .012 * .012), a = EAVE / l, b = -.012 / l;
                Add(Cladding.NONE, E(wide, foot, w0, a, b), E(wide, foot, w1, a, b), E(inner, foot - EAVE, w0, a, b)); Add(Cladding.NONE, E(wide, foot, w1, a, b), E(inner, foot - EAVE, w1, a, b), E(inner, foot - EAVE, w0, a, b)); Add(Cladding.NONE, E(0, foot - EAVE, w0, 0, -1), E(inner, foot - EAVE, w0, 0, -1), E(inner, foot - EAVE, w1, 0, -1));
            }
        }
        static int Cuts(Ring e) => (AROUND + e.At.Count - 1) / e.At.Count;
        static double Apart(double a, double b) { double d = a - b; while (d > Math.PI) d -= 2 * Math.PI; while (d < -Math.PI) d += 2 * Math.PI; return d; }
        static double[] On(Ring a, Ring b, double t, double w) => new[] { a.Round + (b.Round - a.Round) * t, a.Y + (b.Y - a.Y) * t, w };       // how far out, how high, which way
        static double[] Normal(double[] c) => Rounding.Cross(new[] { c[3] - c[0], c[4] - c[1], c[5] - c[2] }, new[] { c[6] - c[0], c[7] - c[1], c[8] - c[2] });
        static double Up(double[] c) => Math.Sign(Normal(c)[1]);
        static double Out(double[] c, double cx, double cz) { var g = Normal(c); return Math.Sign(g[0] * ((c[0] + c[3] + c[6]) / 3 - cx) + g[2] * ((c[2] + c[5] + c[8]) / 3 - cz)); }

        void Flat(int from, int what, double up, double cx, double cz, double y, double r0, double w0, double r1, double w1, double r2, double w2, float[] paint, int k)
        {
            var c = new[] { cx + r0 * Math.Cos(w0), y, cz + r0 * Math.Sin(w0), cx + r1 * Math.Cos(w1), y, cz + r1 * Math.Sin(w1), cx + r2 * Math.Cos(w2), y, cz + r2 * Math.Sin(w2) }; if (Up(c) != up) for (int i = 0; i < 3; i++) { double o = c[3 + i]; c[3 + i] = c[6 + i]; c[6 + i] = o; }
            var uv = new double[6]; Cladding.Face(c, paint[k * 3], paint[k * 3 + 1], paint[k * 3 + 2], uv, 1, what); Pos.AddRange(c); Uv.AddRange(uv); for (int i = 0; i < 3; i++) { Nor.Add(0); Nor.Add(up); Nor.Add(0); } From.Add(from); What.Add(what);
        }

        // the picture goes round the wall a whole number of times, by the wall's middle
        void Wall(int from, int what, double facing, double cx, double cz, Ring near, Ring far, params double[][] at)
        {
            double size = Cladding.STUFF[what].Size, dr = far.Round - near.Round, dy = far.Y - near.Y, l = Math.Sqrt(dr * dr + dy * dy), times = Math.Max(1, Math.Round(Math.PI * (near.Round + far.Round) / size)), lean = l / Math.Abs(dy);
            var c = new double[9]; var g = new double[9]; var uv = new double[6]; for (int k = 0; k < 3; k++) { double co = Math.Cos(at[k][2]), si = Math.Sin(at[k][2]); c[k * 3] = cx + at[k][0] * co; c[k * 3 + 1] = at[k][1]; c[k * 3 + 2] = cz + at[k][0] * si; double o = facing * Math.Abs(dy) / l; g[k * 3] = co * o; g[k * 3 + 1] = -facing * dr / l * Math.Sign(dy); g[k * 3 + 2] = si * o; uv[k * 2] = 8 - at[k][2] / (2 * Math.PI) * times; uv[k * 2 + 1] = 8 + at[k][1] * lean / size; }
            // no strip runs over the place where the turn begins anew: its corners were counted on from one another
            if (Out(c, cx, cz) != facing) for (int i = 0; i < 3; i++) { double o = c[3 + i]; c[3 + i] = c[6 + i]; c[6 + i] = o; o = g[3 + i]; g[3 + i] = g[6 + i]; g[6 + i] = o; if (i < 2) { o = uv[2 + i]; uv[2 + i] = uv[4 + i]; uv[4 + i] = o; } }
            Pos.AddRange(c); Nor.AddRange(g); Uv.AddRange(uv); From.Add(from); What.Add(what);
        }
    }
}
