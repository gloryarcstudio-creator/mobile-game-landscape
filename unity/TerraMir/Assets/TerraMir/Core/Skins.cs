// Step U747: animals of one skin. The page puts an animal together of balls and boxes, and where a neck meets a body or a hump a back one sees the seam: two shapes stuck into each other. Here the
// parts that touch flow together: near the seam the corners of both move out to one common surface (a smooth union of the two shapes), take its light, and their colours run into each other.
// What is small (eyes, noses, spots, ears) keeps its shape and moves along with the skin under it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Skins
    {
        const double NECK = .2;                        // a long box in the middle, neither left nor right (a neck), is one from this share on
        const double SMALL = .3;                       // a part whose least half is less than this share of the largest one's is no part of the skin
        const double SOFT = .95, FLAT = 1.5, HIP = 2.2, WIDEST = .55, FINE = .08, LEAST = .2, PATCH = .13;      // how wide a seam runs: of half a ball, of half a box, of half a leg; at most this share of the largest part's half; no wider than the smaller part stands out (a patch lies flat on the skin); the narrowest one worth it; the shortest edge that is halved; what stands out less is a patch
        const double PAINT = .55;                      // the colours run into each other over this share of it
        // how softly the parts of a model flow together; 0: they stay as they are
        static readonly HashSet<string> THINGS = new HashSet<string> { "cloud", "rock", "rocks", "nest", "burrow", "den", "hole", "pool", "palm", "branch", "stump", "rack", "wood", "stone", "wall", "flower", "seed", "petal", "cup", "pad", "lily", "fig", "shrub", "mound", "lodge", "sett", "pile", "canopy", "wave", "balloon",
            "hull", "sail", "boat", "oar", "pole", "raft", "man", "rower", "pies", "toys", "honey", "ball", "pat", "anvil", "frame", "cast", "fold", "spark", "glint", "nut", "half", "mark", "hollow", "eye", "eyes", "float", "bit", "egg", "log", "club", "bone", "mushroom", "agaric", "mush", "feather", "reed", "stalk", "pod", "twig" };
        public static bool Works = true;               // false: every model as it was put together (the stand's plain=1, for a picture before and after)
        public static double Of(string type) => !Works || Rounding.Share(type, true) < Rounding.LIVING && type != "boar_pig" || type.StartsWith("thistle", StringComparison.Ordinal) || THINGS.Contains(type.Substring(type.LastIndexOf('_') + 1)) ? 0 : type == "sheep" || type == "rs_sh_sheep" ? .4 : 1;
        const double DEEP = .8;                        // so far inside another part, of the seam's width, a corner stays where it is, and a triangle is seen by nobody
        const int CUTS = 2, STEPS = 4;

        // a part as a shape one can ask how far away it is
        sealed class Solid
        {
            public int Kind; public double[] O, M; public double[][] Ax; public double[] H; public double R, Size, Wide; public double[] Col = new double[3]; public readonly List<(Solid, double)> Next = new List<(Solid, double)>();
            public const int BALL = 0, BOX = 1, LEG = 2; public double Soft => Kind == BOX ? FLAT : SOFT;
            public double Deep(double x, double y, double z) { x -= O[0]; y -= O[1]; z -= O[2]; return M[0] * x * x + M[1] * y * y + M[2] * z * z + 2 * (M[3] * x * y + M[4] * x * z + M[5] * y * z); }
            // how far p is outside, g: the way out
            public double Far(double x, double y, double z, double[] g)
            {
                x -= O[0]; y -= O[1]; z -= O[2]; double l;
                if (Kind == BALL)
                {
                    double a = M[0] * x + M[3] * y + M[4] * z, b = M[3] * x + M[1] * y + M[5] * z, c = M[4] * x + M[5] * y + M[2] * z, q = Math.Sqrt(Math.Max(0, a * x + b * y + c * z)); l = Math.Sqrt(a * a + b * b + c * c); if (l < 1e-9) { g[0] = g[2] = 0; g[1] = 1; return -Size; }
                    g[0] = a / l; g[1] = b / l; g[2] = c / l; return q * (q - 1) / l;
                }
                double u = Ax[0][0] * x + Ax[0][1] * y + Ax[0][2] * z, v = Ax[1][0] * x + Ax[1][1] * y + Ax[1][2] * z, w = Ax[2][0] * x + Ax[2][1] * y + Ax[2][2] * z, d, gu = 0, gv = 0, gw = 0;
                if (Kind == BOX)
                {
                    double du = Math.Abs(u) - H[0] + R, dv = Math.Abs(v) - H[1] + R, dw = Math.Abs(w) - H[2] + R, pu = Math.Max(0, du), pv = Math.Max(0, dv), pw = Math.Max(0, dw), most = Math.Max(du, Math.Max(dv, dw)); l = Math.Sqrt(pu * pu + pv * pv + pw * pw);
                    if (l > 1e-9) { gu = pu / l * Math.Sign(u); gv = pv / l * Math.Sign(v); gw = pw / l * Math.Sign(w); } else if (most == du) gu = u < 0 ? -1 : 1; else if (most == dv) gv = v < 0 ? -1 : 1; else gw = w < 0 ? -1 : 1; d = l + Math.Min(0, most) - R;
                }
                else                                                            // a leg: u down, v and w across
                {
                    double q = Math.Sqrt(v * v / (H[1] * H[1]) + w * w / (H[2] * H[2])), wide = Limbs.Girth(.5 + u / (2 * H[0])), least = Math.Min(H[1], H[2]), side = (q - wide) * least, end = Math.Abs(u) - H[0]; if (side > end) { gv = v / (H[1] * H[1]); gw = w / (H[2] * H[2]); l = Math.Sqrt(gv * gv + gw * gw); if (l > 1e-9) { gv /= l; gw /= l; } else gv = 1; d = side; } else { gu = u < 0 ? -1 : 1; d = end; }
                }
                for (int i = 0; i < 3; i++) g[i] = Ax[0][i] * gu + Ax[1][i] * gv + Ax[2][i] * gw; return d;
            }

            // the common surface of this part and those that touch it; c: its colour there (null: not asked), own: the colour of this part here
            readonly double[] h = new double[3];
            public double Skin(double x, double y, double z, double[] g, double[] c, double[] own)
            {
                double f = Far(x, y, z, g); if (c != null) for (int i = 0; i < 3; i++) c[i] = own[i];
                foreach (var (q, k) in Next)
                {
                    double d = q.Far(x, y, z, h); if (c != null) { double t = Smooth((f - d) / (k * PAINT) * .5 + .5); for (int i = 0; i < 3; i++) c[i] += (q.Col[i] - c[i]) * t; }
                    double s = Math.Max(0, Math.Min(1, .5 + .5 * (f - d) / k)); if (s <= 0) continue; f += (d - f) * s - k * s * (1 - s); for (int i = 0; i < 3; i++) g[i] += (h[i] - g[i]) * s;
                }
                double l = Math.Sqrt(g[0] * g[0] + g[1] * g[1] + g[2] * g[2]); if (l > 1e-9) for (int i = 0; i < 3; i++) g[i] /= l; return f;
            }
        }
        // a flat box on the back of an animal is its hump or its mane
        public static bool Hump(List<double[][]> boxes, int k)
        {
            var q = boxes[k]; double h = Rounding.Up(q), w = Rounding.Wide(q, 0), d = Rounding.Wide(q, 2); if (h > .6 * Math.Min(w, d) || h < .008) return false;
            foreach (var b in boxes) { double H = Rounding.Up(b), W = Rounding.Wide(b, 0), D = Rounding.Wide(b, 2), over = q[0][1] + h - b[0][1] - H; if (b != q && H > 1.4 * h && W * H * D > 2 * w * h * d && over > .3 * h && over < 2.1 * h && Math.Abs(q[0][0] - b[0][0]) + .8 * w < W && Math.Abs(q[0][2] - b[0][2]) + .5 * d < D) return true; }
            return false;
        }
        // a ball in its place. c: the corner whose colour it has; into: corner after corner
        public static void Dome(double[][] q, List<float> c, int at, int s, List<float> into)
        {
            int t = 1; for (int i = 2; i < 4; i++) if (Math.Abs(q[i][1]) > Math.Abs(q[t][1])) t = i; var made = new List<(double[], double[])>(); var tri = new List<int>(); Features.Ball(q[0], q[t], q[t % 3 + 1], q[(t + 1) % 3 + 1], 1.2, 1.1, 1.1, (p, n) => { made.Add((p, n)); return made.Count - 1; }, tri, 14, 8);
            foreach (int k in tri) { for (int i = 0; i < 3; i++) into.Add((float)made[k].Item1[i]); for (int i = 0; i < 3; i++) into.Add((float)made[k].Item2[i]); for (int i = 6; i < s; i++) into.Add(c[at + i]); }
        }
        static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }

        // c, tri: the finished model (Core/Curves), s numbers a corner: where, light, colour; boxes: o, a, b, c each, first: the first corner of each and one more for the end; legs: Limbs.Find
        public static bool Join(List<float> c, List<int> tri, int s, List<double[][]> boxes, List<int> first, int[] legs, double share, double soft = 1)
        {
            int n = c.Count / s; var part = Parts(c, tri, s, n, boxes.Count > 0 ? first[boxes.Count] : 0, out int count); int known = 0; var solid = new List<Solid>(); var at = new List<int>[count]; for (int k = 0; k < n; k++) if (part[k] >= 0) (at[part[k]] ??= new List<int>()).Add(k);
            var of = new int[count]; for (int p = 0; p < count; p++) of[p] = -1; for (int k = 0; k < boxes.Count; k++) { int p = part[first[k]]; if (p >= 0) of[p] = of[p] == -1 && (legs == null || legs[k] < 0) ? k : -2; while (solid.Count < count) solid.Add(null); if (p >= 0 && solid[p] == null) solid[p] = Board(boxes[k], legs != null ? legs[k] == k ? 1 : legs[k] >= 0 ? -1 : 0 : 0, share); }
            while (solid.Count < count) solid.Add(null); double large = 0;
            for (int p = 0; p < count; p++) if (at[p] != null && solid[p] == null && (boxes.Count == 0 || at[p][0] >= first[boxes.Count])) solid[p] = Ball(c, s, at[p]);
            // a barrel's rings may lie on a ball too, its sides do not
            for (int t = 0; t + 2 < tri.Count; t += 3) if (part[tri[t]] is int p && p >= 0 && solid[p] is Solid q && q.Kind == Solid.BALL && q.Deep((c[tri[t] * s] + c[tri[t + 1] * s] + (double)c[tri[t + 2] * s]) / 3, (c[tri[t] * s + 1] + c[tri[t + 1] * s + 1] + (double)c[tri[t + 2] * s + 1]) / 3, (c[tri[t] * s + 2] + c[tri[t + 1] * s + 2] + (double)c[tri[t + 2] * s + 2]) / 3) < .6) solid[p] = null;
            for (int p = 0; p < count; p++) { if (at[p] == null) continue; if (solid[p] is Solid q) { known++; if (q.Kind != Solid.LEG) large = Math.Max(large, q.Size); foreach (int k in at[p]) for (int i = 0; i < 3; i++) q.Col[i] += c[k * s + 6 + i] / at[p].Count; } }
            // a goat's horns stand in the middle of its length and are no neck: there are two of them
            bool Twin(int p) { var a = solid[p]; for (int o = 0; o < count; o++) if (o != p && solid[o] is Solid b && b.Kind == Solid.BOX && Math.Abs(a.O[1] - b.O[1]) < .002 && Math.Abs(a.Size - b.Size) < .001 && (Math.Abs(a.O[0] + b.O[0]) < .002 && Math.Abs(a.O[0]) > .004 && Math.Abs(a.O[2] - b.O[2]) < .002 || Math.Abs(a.O[2] + b.O[2]) < .002 && Math.Abs(a.O[2]) > .004 && Math.Abs(a.O[0] - b.O[0]) < .002)) return true; return false; }
            var dot = new bool[count]; if (known < 2) return false; for (int p = 0; p < count; p++) if (solid[p] is Solid q && q.Kind != Solid.LEG && q.Size < SMALL * large && !(q.Kind == Solid.BOX && q.Size > NECK * large && Math.Max(q.H[0], Math.Max(q.H[1], q.H[2])) > .8 * large && (Math.Abs(q.O[0]) < .004 || Math.Abs(q.O[2]) < .004) && !Twin(p))) { dot[p] = q.Kind == Solid.BALL; solid[p] = null; }
            Freckles(solid, dot, large);
            // which of them touch
            var g = new double[3]; bool any = false; var patch = new bool[count]; double Out(int p, Solid q, ref bool inside) { double far = 0; if (q.Far(solid[p].O[0], solid[p].O[1], solid[p].O[2], g) < 0) inside = true; foreach (int k in at[p]) { double d = q.Far(c[k * s], c[k * s + 1], c[k * s + 2], g); if (d < 0) inside = true; far = Math.Max(far, d); } return far; }
            for (int p = 0; p < count; p++) for (int o = p + 1; o < count; o++)
            {
                var a = solid[p]; var b = solid[o]; if (a == null || b == null || a.Kind == Solid.LEG && b.Kind == Solid.LEG) continue; double ax = a.O[0] - b.O[0], ay = a.O[1] - b.O[1], az = a.O[2] - b.O[2]; if (ax * ax + ay * ay + az * az > (a.Wide + b.Wide) * (a.Wide + b.Wide)) continue; bool touch = false; double pa = Out(p, b, ref touch), pb = Out(o, a, ref touch), proud = Math.Min(pa, pb); if (!touch) continue; if (proud < PATCH * large && a.Kind != Solid.LEG && b.Kind != Solid.LEG) { patch[pa < pb ? p : o] = true; continue; }
                double k = Math.Min(proud, Math.Min(WIDEST * large, a.Kind == Solid.LEG ? HIP * a.Size : b.Kind == Solid.LEG ? HIP * b.Size : Math.Min(a.Size, b.Size) * (a.Size < b.Size ? a : b).Soft)) * soft; if (k < FINE * large) continue; a.Next.Add((b, k)); b.Next.Add((a, k)); any = true;
            }
            for (int p = 0; p < count; p++) if (patch[p] && solid[p] is Solid flat) { foreach (var (o, _) in flat.Next) o.Next.RemoveAll(e => e.Item1 == flat); solid[p] = null; }      // what lies flat on another part is a patch of colour
            var fur = Spots(c, tri, s, part, at, dot, solid, large); if (Small(c, tri, s, boxes, part, at, of, solid, large) || fur.Count > 0) any = true;
            if (!any) return false; Clear(c, tri, s, part, solid); for (int k = 0; k < CUTS; k++) Cut(c, tri, s, part, solid, LEAST * large);
            // the small parts first, by the shapes as they were
            var box = new double[count][]; for (int p = 0; p < count; p++) { if (solid[p] != null || at[p] == null) continue; var b = box[p] = new[] { 1e9, 1e9, 1e9, -1e9, -1e9, -1e9 }; foreach (int k in at[p]) for (int i = 0; i < 3; i++) { b[i] = Math.Min(b[i], c[k * s + i]); b[i + 3] = Math.Max(b[i + 3], c[k * s + i]); } }
            bool Alone(int p) { for (int o = 0; o < count; o++) if (o != p && box[o] != null && !(dot[o] && dot[p])) { bool off = false; for (int i = 0; i < 3; i++) if (box[o][i] > box[p][i + 3] + .002 || box[o][i + 3] < box[p][i] - .002) off = true; if (!off) return false; } return true; }
            for (int p = 0; p < count; p++)
            {
                if (box[p] == null || fur.Contains(p)) continue; var b = box[p]; double x = (b[0] + b[3]) / 2, y = (b[1] + b[4]) / 2, z = (b[2] + b[5]) / 2, half = Math.Min(b[3] - b[0], Math.Min(b[4] - b[1], b[5] - b[2])) / 2; Solid under = null; double best = double.MaxValue;
                foreach (var q in solid) if (q != null) { double d = q.Far(x, y, z, g); if (d < best) { best = d; under = q; } } if (under == null || best > .9 * large || best < -.5 * large) continue; double skin = under.Skin(x, y, z, g, null, null), more = best - skin;
                if (skin > .9 * half && Alone(p)) more = .2 * half - skin;      // a spot that hung in the air
                if (Math.Abs(more) < 1e-5) continue; foreach (int k in at[p]) for (int i = 0; i < 3; i++) c[k * s + i] += (float)(g[i] * more);
            }
            Clear(c, tri, s, part, solid);
            var own = new double[3]; var paint = new double[3];
            for (int k = 0; k < part.Count; k++)
            {
                var q = part[k] < 0 ? null : solid[part[k]]; if (q == null || q.Next.Count == 0) continue; double x = c[k * s], y = c[k * s + 1], z = c[k * s + 2], near = 2, deep = 1; foreach (var (o, w) in q.Next) { double d = o.Far(x, y, z, g) / w; near = Math.Min(near, d); deep = Math.Min(deep, Smooth((d + DEEP) / .5)); }
                if (near >= 1 || deep <= 0) continue; for (int i = 0; i < 3; i++) own[i] = c[k * s + 6 + i]; double X = x, Y = y, Z = z; for (int i = 0; i < STEPS; i++) { double f = q.Skin(X, Y, Z, g, null, null); X -= g[0] * f; Y -= g[1] * f; Z -= g[2] * f; }
                q.Skin(X, Y, Z, g, paint, own); c[k * s] = (float)(x + (X - x) * deep); c[k * s + 1] = (float)(y + (Y - y) * deep); c[k * s + 2] = (float)(z + (Z - z) * deep); for (int i = 0; i < 3; i++) { c[k * s + 3 + i] = (float)g[i]; c[k * s + 6 + i] = (float)paint[i]; }
            }
            Tidy(c, tri, s); return true;
        }

        // Step U758: the spots of a jaguar, a cheetah, a fawn, a grouper: small balls alike in size and colour, four at least, of another colour than what they stick in. They lie flat on the skin
        // there instead of standing out of it, and are round. Which parts they are
        static HashSet<int> Spots(List<float> c, List<int> tri, int s, List<int> part, List<int>[] at, bool[] dot, List<Solid> solid, double large)
        {
            var r = new HashSet<int>(); var lies = new List<(int, Solid)>(); int n = dot.Length; var mid = new double[n][]; var g = new double[3];
            for (int p = 0; p < n; p++)
            {
                if (!dot[p] || at[p] == null) continue; double[] lo = { 1e9, 1e9, 1e9 }, hi = { -1e9, -1e9, -1e9 }, tone = new double[3]; foreach (int k in at[p]) for (int i = 0; i < 3; i++) { lo[i] = Math.Min(lo[i], c[k * s + i]); hi[i] = Math.Max(hi[i], c[k * s + i]); tone[i] += c[k * s + 6 + i] / at[p].Count; }
                double h0 = (hi[0] - lo[0]) / 2, h1 = (hi[1] - lo[1]) / 2, h2 = (hi[2] - lo[2]) / 2, least = Math.Min(h0, Math.Min(h1, h2)), most = Math.Max(h0, Math.Max(h1, h2)); if (least < .3 * most) continue; mid[p] = new[] { (lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2, most, tone[0], tone[1], tone[2], least };
            }
            for (int p = 0; p < n; p++)
            {
                if (mid[p] == null) continue; var same = new List<int>(); for (int o = 0; o < n; o++) if (mid[o] != null && Math.Max(mid[o][3], mid[p][3]) < 1.7 * Math.Min(mid[o][3], mid[p][3]) && Math.Abs(mid[o][4] - mid[p][4]) + Math.Abs(mid[o][5] - mid[p][5]) + Math.Abs(mid[o][6] - mid[p][6]) < .06) same.Add(o); if (same.Count < 4) continue;
                int near = 0; foreach (int o in same) if (On(o, 1.5, true) != null) near++; if (near < 4 || On(p, 1.5, true) == null && near * 4 < same.Count * 3) continue;          // where most of them lie well, one that hangs in the air is brought down
                if (On(p, 4, false) is Solid under) { r.Add(p); lies.Add((p, under)); }
            }
            // what the ball p lies on: at most so many of its halves away, of another colour; flat: and the ball does not stand out like a fin
            Solid On(int p, double off, bool flat)
            {
                var m = mid[p]; Solid under = null; double best = 1e9; foreach (var q in solid) if (q != null) { double d = q.Far(m[0], m[1], m[2], g); if (d < best) { best = d; under = q; } } if (under == null || under.Size < .4 * large || Math.Abs(under.Skin(m[0], m[1], m[2], g, null, null)) > off * m[3] || Math.Abs(under.Col[0] - m[4]) + Math.Abs(under.Col[1] - m[5]) + Math.Abs(under.Col[2] - m[6]) < .2) return null;
                double lo = 0, hi = 0; foreach (int k in at[p]) { double d = (c[k * s] - m[0]) * g[0] + (c[k * s + 1] - m[1]) * g[1] + (c[k * s + 2] - m[2]) * g[2]; lo = Math.Min(lo, d); hi = Math.Max(hi, d); } return flat && m[7] < .6 * m[3] && (hi - lo) / 2 > .93 * m[3] ? null : under;
            }
            if (r.Count == 0) return r; int kept = 0; for (int t = 0; t + 2 < tri.Count; t += 3) if (!r.Contains(part[tri[t]])) { tri[kept] = tri[t]; tri[kept + 1] = tri[t + 1]; tri[kept + 2] = tri[t + 2]; kept += 3; }
            tri.RemoveRange(kept, tri.Count - kept); foreach (var (p, under) in lies) at[p] = Lay(c, tri, s, part, p, at[p], under, mid[p]); return r;
        }
        // spots that are large for the animal they are on (a gecko's): four balls alike on its upper side, of quite another colour than it is
        static void Freckles(List<Solid> solid, bool[] dot, double large)
        {
            Solid most = null; foreach (var q in solid) if (q != null && q.Kind == Solid.BALL && (most == null || q.Wide > most.Wide)) most = q; if (most == null) return; double Off(Solid a, Solid b) => Math.Abs(a.Col[0] - b.Col[0]) + Math.Abs(a.Col[1] - b.Col[1]) + Math.Abs(a.Col[2] - b.Col[2]);
            var found = new List<int>(); for (int p = 0; p < solid.Count; p++) { var q = solid[p]; if (q == null || q.Kind != Solid.BALL || q.Size > .8 * large || q.Wide > 1.3 * q.Size || q.O[1] < most.O[1] || Off(q, most) < .5) continue; int alike = 0; foreach (var o in solid) if (o != null && o.Kind == Solid.BALL && Math.Abs(o.Size - q.Size) < .1 * q.Size && o.O[1] >= most.O[1] && Off(o, q) < .06) alike++; if (alike >= 4) found.Add(p); }
            foreach (int p in found) { solid[p] = null; dot[p] = true; }
        }
        const int ROUND = 12; static readonly double[] RINGS = { .5, .9, 1 }, LIFT = { .15, .11, -.08 };          // a spot: its corners round about, how far out its rings are, how high over the skin, of its half
        static List<int> Lay(List<float> c, List<int> tri, int s, List<int> part, int p, List<int> own, Solid under, double[] mid)
        {
            var g = new double[3]; under.Skin(mid[0], mid[1], mid[2], g, null, null); double[] n = { g[0], g[1], g[2] }, a = Math.Abs(n[0]) < .8 ? new[] { 1 - n[0] * n[0], -n[0] * n[1], -n[0] * n[2] } : new[] { -n[2] * n[0], -n[2] * n[1], 1 - n[2] * n[2] }; double l = Long(a), wide = 0, high = 0; for (int i = 0; i < 3; i++) a[i] /= l; double[] b = { n[1] * a[2] - n[2] * a[1], n[2] * a[0] - n[0] * a[2], n[0] * a[1] - n[1] * a[0] };
            foreach (int k in own) { double x = c[k * s] - mid[0], y = c[k * s + 1] - mid[1], z = c[k * s + 2] - mid[2]; wide = Math.Max(wide, Math.Abs(x * a[0] + y * a[1] + z * a[2])); high = Math.Max(high, Math.Abs(x * b[0] + y * b[1] + z * b[2])); }
            var made = new List<int>(); int first = c.Count / s, like = own[0] * s;
            void Put(double u, double v, double up)
            {
                double x = mid[0] + a[0] * u + b[0] * v, y = mid[1] + a[1] * u + b[1] * v, z = mid[2] + a[2] * u + b[2] * v; for (int i = 0; i < STEPS; i++) { double f = under.Skin(x, y, z, g, null, null); x -= g[0] * f; y -= g[1] * f; z -= g[2] * f; }
                up *= mid[3]; c.Add((float)(x + g[0] * up)); c.Add((float)(y + g[1] * up)); c.Add((float)(z + g[2] * up)); for (int i = 0; i < 3; i++) c.Add((float)g[i]); for (int i = 6; i < s; i++) c.Add(c[like + i]); part.Add(p); made.Add(part.Count - 1);
            }
            Put(0, 0, LIFT[0] + .02); for (int r = 0; r < RINGS.Length; r++) for (int k = 0; k < ROUND; k++) { double w = 2 * Math.PI * k / ROUND; Put(Math.Cos(w) * wide * RINGS[r], Math.Sin(w) * high * RINGS[r], LIFT[r]); }
            for (int k = 0; k < ROUND; k++) { int o = (k + 1) % ROUND; tri.Add(first); tri.Add(first + 1 + k); tri.Add(first + 1 + o); for (int r = 0; r + 1 < RINGS.Length; r++) { int e = first + 1 + r * ROUND; tri.Add(e + k); tri.Add(e + ROUND + k); tri.Add(e + ROUND + o); tri.Add(e + k); tri.Add(e + ROUND + o); tri.Add(e + o); } }
            return made;
        }

        // what lies deep inside another part is not needed
        static void Clear(List<float> c, List<int> tri, int s, List<int> part, List<Solid> solid)
        {
            var g = new double[3]; int kept = 0; for (int t = 0; t + 2 < tri.Count; t += 3)
            {
                var q = part[tri[t]] < 0 ? null : solid[part[tri[t]]]; bool hidden = false; if (q != null) foreach (var (o, w) in q.Next) { bool all = true; for (int i = 0; i < 3 && all; i++) { int k = tri[t + i] * s; all = o.Far(c[k], c[k + 1], c[k + 2], g) < -DEEP * w; } if (all) { hidden = true; break; } }
                if (!hidden) { tri[kept] = tri[t]; tri[kept + 1] = tri[t + 1]; tri[kept + 2] = tri[t + 2]; kept += 3; }
            }
            tri.RemoveRange(kept, tri.Count - kept);
        }

        // the corners no triangle uses any more
        static void Tidy(List<float> c, List<int> tri, int s)
        {
            int n = c.Count / s, k = 0; var to = new int[n]; foreach (int t in tri) to[t] = 1; for (int i = 0; i < n; i++) { if (to[i] == 0) continue; if (k != i) for (int q = 0; q < s; q++) c[k * s + q] = c[i * s + q]; to[i] = k++; }
            c.RemoveRange(k * s, (n - k) * s); for (int t = 0; t < tri.Count; t++) tri[t] = to[tri[t]];
        }

        // Step U748: ears, horns, eyes and spots in the place of the small boxes (Core/Features). of: which box a part is
        static bool Small(List<float> c, List<int> tri, int s, List<double[][]> boxes, List<int> part, List<int>[] at, int[] of, List<Solid> solid, double large)
        {
            var g = new double[3]; var h = new double[3]; var made = new List<(int, Features.Kind, double[][], double[], double[])>();
            for (int p = 0; p < of.Length; p++)
            {
                if (of[p] < 0 || solid[p] != null || at[p] == null) continue; var b = (double[][])boxes[of[p]].Clone(); for (int i = 1; i < 3; i++) for (int j = 1; j < 3; j++) if (Long(b[j]) > Long(b[j + 1])) (b[j], b[j + 1]) = (b[j + 1], b[j]);
                Solid under = null; double best = double.MaxValue; foreach (var q in solid) if (q != null) { double f = q.Far(b[0][0], b[0][1], b[0][2], h); if (f < best) { best = f; under = q; } } if (under == null) continue; double d = under.Skin(b[0][0], b[0][1], b[0][2], g, null, null); var ends = new double[2]; var root = new double[3]; for (int e = 0; e < 2; e++) { double w = e == 0 ? -1 : 1, near = double.MaxValue; foreach (var q in solid) if (q != null) { double f = q.Far(b[0][0] + b[3][0] * w, b[0][1] + b[3][1] * w, b[0][2] + b[3][2] * w, h); if (f < near) { near = f; if (e == 0 || f < ends[0]) for (int i = 0; i < 3; i++) root[i] = h[i]; } } ends[e] = near; }
                bool pair = false; for (int o = 0; o < boxes.Count && !pair; o++) { if (o == of[p]) continue; var t = boxes[o]; double dx = Math.Abs(t[0][0] - b[0][0]), dy = Math.Abs(t[0][1] - b[0][1]), dz = Math.Abs(t[0][2] - b[0][2]); pair = dy < .004 && (dz < .004 && Math.Abs(t[0][0] + b[0][0]) < .004 && dx > .004 || dx < .004 && Math.Abs(t[0][2] + b[0][2]) < .004 && dz > .004) && Math.Abs(Rounding.Up(t) - Rounding.Up(b)) < .1 * Rounding.Up(b) && Math.Abs(Long(t[1]) + Long(t[2]) + Long(t[3]) - Long(b[1]) - Long(b[2]) - Long(b[3])) < .003; }
                int k = at[p][0] * s; var kind = Features.Of(b, d, g, ends, pair, large, c[k + 6] + c[k + 7] + c[k + 8] < .45, c[k + 6] > .3 && c[k + 7] + c[k + 8] < .5 * c[k + 6]); if (kind == Features.Kind.None) continue;
                double hangs = Math.Min(ends[0], ends[1]) - .4 * Long(b[2]); if (hangs > 0 && (kind == Features.Kind.Ear || kind == Features.Kind.Horn)) { b[0] = new[] { b[0][0] - root[0] * hangs, b[0][1] - root[1] * hangs, b[0][2] - root[2] * hangs }; ends[0] -= hangs; ends[1] -= hangs; }      // over the round head: down to it
                made.Add((p, kind, b, ends, (double[])g.Clone()));
            }
            if (made.Count == 0) return false; var gone = new HashSet<int>(); foreach (var (p, _, _, _, _) in made) gone.Add(p); int kept = 0; for (int t = 0; t + 2 < tri.Count; t += 3) if (!gone.Contains(part[tri[t]])) { tri[kept] = tri[t]; tri[kept + 1] = tri[t + 1]; tri[kept + 2] = tri[t + 2]; kept += 3; } tri.RemoveRange(kept, tri.Count - kept);
            foreach (var (p, kind, b, ends, way) in made)
            {
                int k = at[p][0] * s; at[p] = new List<int>(); bool light = false; int Put(double[] x, double[] n) { for (int i = 0; i < 3; i++) c.Add((float)x[i]); for (int i = 0; i < 3; i++) c.Add((float)n[i]); for (int i = 6; i < s; i++) c.Add(light && i < 9 ? .95f : c[k + i]); part.Add(p); at[p].Add(part.Count - 1); return part.Count - 1; }
                Features.Make(kind, b, ends, Put, tri); if (kind != Features.Kind.Eye) continue;
                double r = Long(b[1]); light = true; var spot = new double[3]; for (int i = 0; i < 3; i++) spot[i] = way[i] * .8 + (i == 1 ? .55 : 0); double l = Long(spot); for (int i = 0; i < 3; i++) spot[i] = b[0][i] + spot[i] / l * r * 1.02; Features.Ball(spot, new[] { r * .36, 0, 0 }, new[] { 0, r * .36, 0 }, new[] { 0, 0, r * .36 }, 1, 1, 1, Put, tri, 5, 3);
            }
            return true;
        }

        // the edges near a seam are halved, so that the skin can bend there
        static void Cut(List<float> c, List<int> tri, int s, List<int> part, List<Solid> solid, double least)
        {
            var mid = new Dictionary<long, int>(); var g = new double[3]; int n = tri.Count; var m = new int[3]; var made = new List<int>(n * 2);
            int Half(int a, int b)
            {
                if (a > b) (a, b) = (b, a); long key = TerraMath.Apart((long)a << 32 | (uint)b); if (mid.TryGetValue(key, out int o)) return o; o = -1; var q = solid[part[a]]; double x = ((double)c[a * s] + c[b * s]) * .5, y = ((double)c[a * s + 1] + c[b * s + 1]) * .5, z = ((double)c[a * s + 2] + c[b * s + 2]) * .5, dx = c[a * s] - c[b * s], dy = c[a * s + 1] - c[b * s + 1], dz = c[a * s + 2] - c[b * s + 2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz);
                foreach (var (w, k) in q.Next) if (l > k && l > least) { double d = w.Far(x, y, z, g); if (d < k && d > -.5 * k - .25 * l) { o = c.Count / s; break; } }
                if (o >= 0)
                {
                    for (int i = 0; i < s; i++) c.Add((c[a * s + i] + c[b * s + i]) * .5f); for (int i = 0; i < 2; i++) { double f = q.Far(x, y, z, g); x -= g[0] * f; y -= g[1] * f; z -= g[2] * f; } c[o * s] = (float)x; c[o * s + 1] = (float)y; c[o * s + 2] = (float)z; part.Add(part[a]);
                    double nx = c[o * s + 3], ny = c[o * s + 4], nz = c[o * s + 5]; l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l > 1e-6) { c[o * s + 3] = (float)(nx / l); c[o * s + 4] = (float)(ny / l); c[o * s + 5] = (float)(nz / l); }
                }
                mid[key] = o; return o;
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                int a = tri[t], b = tri[t + 1], d = tri[t + 2]; var q = part[a] < 0 ? null : solid[part[a]]; if (q == null || q.Next.Count == 0) { made.Add(a); made.Add(b); made.Add(d); continue; } m[0] = Half(a, b); m[1] = Half(b, d); m[2] = Half(d, a);
                int cuts = (m[0] >= 0 ? 1 : 0) + (m[1] >= 0 ? 1 : 0) + (m[2] >= 0 ? 1 : 0); if (cuts == 0) { made.Add(a); made.Add(b); made.Add(d); continue; } void Add(int i, int j, int k) { made.Add(i); made.Add(j); made.Add(k); }
                if (cuts == 3) { Add(a, m[0], m[2]); Add(m[0], b, m[1]); Add(m[1], d, m[2]); Add(m[0], m[1], m[2]); continue; }
                while (cuts == 1 ? m[0] < 0 : m[2] >= 0) { (a, b, d) = (b, d, a); (m[0], m[1], m[2]) = (m[1], m[2], m[0]); }     // the cut edge first, or the whole one last
                if (cuts == 1) { Add(a, m[0], d); Add(m[0], b, d); } else { Add(a, m[0], m[1]); Add(m[0], b, m[1]); Add(a, m[1], d); }
            }
            tri.Clear(); tri.AddRange(made);
        }

        // which part each corner belongs to: corners at the same place are one
        static List<int> Parts(List<float> c, List<int> tri, int s, int n, int boxed, out int count)
        {
            var up = new int[n]; for (int k = 0; k < n; k++) up[k] = k; int Top(int k) { while (up[k] != k) k = up[k] = up[up[k]]; return k; }
            var place = new Dictionary<(int, int, int, bool), int>(n); for (int k = 0; k < n; k++) { var at = ((int)Math.Round(c[k * s] * 8000.0), (int)Math.Round(c[k * s + 1] * 8000.0), (int)Math.Round(c[k * s + 2] * 8000.0), k < boxed); if (place.TryGetValue(at, out int o)) up[Top(k)] = Top(o); else place[at] = k; }
            for (int t = 0; t + 2 < tri.Count; t += 3) { up[Top(tri[t + 1])] = Top(tri[t]); up[Top(tri[t + 2])] = Top(tri[t]); }
            var name = new Dictionary<int, int>(); var part = new List<int>(n); for (int k = 0; k < n; k++) { int o = Top(k); if (!name.TryGetValue(o, out int p)) name[o] = p = name.Count; part.Add(p); } count = name.Count; return part;
        }

        static Solid Board(double[][] b, int leg, double share)
        {
            if (leg < 0) return null; double A = Long(b[1]), B = Long(b[2]), C = Long(b[3]); var q = new Solid { Kind = leg > 0 ? Solid.LEG : Solid.BOX, O = (double[])b[0].Clone(), H = new[] { A, B, C }, Size = Math.Min(A, Math.Min(B, C)), Wide = 1.3 * Math.Sqrt(A * A + B * B + C * C), R = Rounding.Bevel(b[1], b[2], b[3], share), Ax = new[] { Over(b[1], A), Over(b[2], B), Over(b[3], C) } };
            if (leg > 0) { int t = 0; for (int i = 1; i < 3; i++) if (Math.Abs(b[i + 1][1]) > Math.Abs(b[t + 1][1])) t = i; (q.Ax[0], q.Ax[t]) = (q.Ax[t], q.Ax[0]); (q.H[0], q.H[t]) = (q.H[t], q.H[0]); if (q.Ax[0][1] > 0) q.Ax[0] = new[] { -q.Ax[0][0], -q.Ax[0][1], -q.Ax[0][2] }; q.Size = Math.Min(q.H[1], q.H[2]); }
            return q;
        }
        static double Long(double[] v) => Math.Sqrt(Rounding.Dot(v, v)); static double[] Over(double[] v, double l) => new[] { v[0] / l, v[1] / l, v[2] / l };

        // a ball, drawn out or pressed flat and turned anyhow: all its corners lie on x*M*x = 1 about its middle. null: it is something else
        static Solid Ball(List<float> c, int s, List<int> at)
        {
            var seen = new HashSet<(int, int, int)>(); var p = new List<double>(); double ox = 0, oy = 0, oz = 0; foreach (int k in at) if (seen.Add(((int)Math.Round(c[k * s] * 8000.0), (int)Math.Round(c[k * s + 1] * 8000.0), (int)Math.Round(c[k * s + 2] * 8000.0)))) { p.Add(c[k * s]); p.Add(c[k * s + 1]); p.Add(c[k * s + 2]); }
            int n = p.Count / 3; if (n < 12) return null; for (int k = 0; k < n; k++) { ox += p[k * 3]; oy += p[k * 3 + 1]; oz += p[k * 3 + 2]; } ox /= n; oy /= n; oz /= n; var a = new double[6, 7]; var r = new double[6];
            double big = 0; for (int k = 0; k < n; k++) big = Math.Max(big, Math.Abs(p[k * 3] - ox) + Math.Abs(p[k * 3 + 1] - oy) + Math.Abs(p[k * 3 + 2] - oz)); if (big < 1e-5) return null;
            for (int k = 0; k < n; k++) { double x = (p[k * 3] - ox) / big, y = (p[k * 3 + 1] - oy) / big, z = (p[k * 3 + 2] - oz) / big; r[0] = x * x; r[1] = y * y; r[2] = z * z; r[3] = 2 * x * y; r[4] = 2 * x * z; r[5] = 2 * y * z; for (int i = 0; i < 6; i++) { for (int j = 0; j < 6; j++) a[i, j] += r[i] * r[j]; a[i, 6] += r[i]; } }
            for (int i = 0; i < 6; i++) { int t = i; for (int j = i + 1; j < 6; j++) if (Math.Abs(a[j, i]) > Math.Abs(a[t, i])) t = j; if (Math.Abs(a[t, i]) < 1e-9) return null; for (int j = 0; j < 7; j++) (a[i, j], a[t, j]) = (a[t, j], a[i, j]); for (int j = 0; j < 6; j++) { if (j == i) continue; double f = a[j, i] / a[i, i]; for (int l = i; l < 7; l++) a[j, l] -= f * a[i, l]; } }
            var m = new double[6]; for (int i = 0; i < 6; i++) m[i] = a[i, 6] / a[i, i] / (big * big);
            double least = double.MaxValue, most = 0; for (int k = 0; k < n; k++) { double x = p[k * 3] - ox, y = p[k * 3 + 1] - oy, z = p[k * 3 + 2] - oz, q = m[0] * x * x + m[1] * y * y + m[2] * z * z + 2 * (m[3] * x * y + m[4] * x * z + m[5] * y * z); if (q < .8 || q > 1.2) return null; double l = x * x + y * y + z * z; least = Math.Min(least, l); most = Math.Max(most, l); }
            return new Solid { Kind = Solid.BALL, O = new[] { ox, oy, oz }, M = m, Size = Math.Sqrt(least), Wide = Math.Sqrt(most) };
        }
    }
}
