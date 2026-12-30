// Step U1152: bodies of one skin. A leg that was a tube of its own met the body in a hard seam. Here a body is a field: how far a point is from bones with flesh on them (rounded cones) and from a hide drawn along
// a spine (Hide), melted into one another. A net is laid over it: a point in every small cube that the skin goes through, drawn onto the skin, two triangles over every edge that it cuts. Its light is that of
// the field itself, so nobody sees the cubes.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // two bodies into one, soft where they meet over the length k
        internal static double Melted(double a, double b, double k) { double h = Math.Max(k - Math.Abs(a - b), 0) / k; return Math.Min(a, b) - h * h * k * .25; }

        // a bone with flesh on it: from a, r thick, to b, s thick
        internal sealed class Sinew
        {
            readonly double ax, ay, az, bx, by, bz, r, s, l2, rr, a2, il2;
            public Sinew(double x, double y, double z, double r, double u, double v, double w, double s) { ax = x; ay = y; az = z; bx = u - x; by = v - y; bz = w - z; this.r = r; this.s = s; l2 = bx * bx + by * by + bz * bz; rr = r - s; a2 = l2 - rr * rr; il2 = l2 > 1e-12 ? 1 / l2 : 0; }
            // how far back and how far forward it reaches below this height
            public void Reach(double top, ref double back, ref double front) { for (int e = 0; e < 2; e++) { double y = ay + by * e, z = az + bz * e, g = r + (s - r) * e; if (y - g > top) continue; back = Math.Min(back, z - g); front = Math.Max(front, z + g); } }
            public double Far(double x, double y, double z)
            {
                double px = x - ax, py = y - ay, pz = z - az; if (a2 <= 1e-12) return Math.Min(Math.Sqrt(px * px + py * py + pz * pz) - r, Math.Sqrt((px - bx) * (px - bx) + (py - by) * (py - by) + (pz - bz) * (pz - bz)) - s);
                double q = px * bx + py * by + pz * bz, o = q - l2, vx = px * l2 - bx * q, vy = py * l2 - by * q, vz = pz * l2 - bz * q, x2 = vx * vx + vy * vy + vz * vz, y2 = q * q * l2, z2 = o * o * l2, k = Math.Sign(rr) * rr * rr * x2;
                if (Math.Sign(o) * a2 * z2 > k) return Math.Sqrt(x2 + z2) * il2 - s; if (Math.Sign(q) * a2 * y2 < k) return Math.Sqrt(x2 + y2) * il2 - r; return (Math.Sqrt(x2 * a2 * il2) + q * rr) * il2 - r;
            }
        }
        // bones that follow one another: x, y, z and how thick, for each joint
        internal static Sinew[] Sinews(params double[][] joints) { var b = new Sinew[joints.Length - 1]; for (int k = 0; k < b.Length; k++) b[k] = new Sinew(joints[k][0], joints[k][1], joints[k][2], joints[k][3], joints[k + 1][0], joints[k + 1][1], joints[k + 1][2], joints[k + 1][3]); return b; }
        internal static double Far(Sinew[] bones, double x, double y, double z, double k) { double d = 9; foreach (var b in bones) d = Melted(d, b.Far(x, y, z), k); return d; }

        // a hide as a field: the nearest place of its spine, and how far out from there
        internal sealed class Backbone
        {
            const int COARSE = 40; readonly int fine, STEPS; readonly double[] z, y, wide, up, down;
            // fine: so many pieces for one, for a spine with a bend in it: on the outer side of a bend one sees the pieces (step U1183)
            public Backbone(Func<double, double[]> row, int n, int fine = 1) { this.fine = fine; STEPS = COARSE * fine; z = new double[STEPS + 1]; y = new double[STEPS + 1]; wide = new double[STEPS + 1]; up = new double[STEPS + 1]; down = new double[STEPS + 1]; for (int k = 0; k <= STEPS; k++) { var r = row((n - 1.0) * k / STEPS); z[k] = r[0]; y[k] = r[1]; wide[k] = r[2]; up[k] = r[3]; down[k] = r[4]; } }
            public double Far(double px, double py, double pz)
            {
                int near = 0; double least = 1e9; for (int k = 0; k <= STEPS; k += fine) { double a = pz - z[k], b = py - y[k], d = a * a + b * b; if (d < least) { least = d; near = k; } }
                if (fine > 1) for (int k = Math.Max(0, near - fine), till = Math.Min(STEPS, near + fine); k <= till; k++) { double a = pz - z[k], b = py - y[k], d = a * a + b * b; if (d < least) { least = d; near = k; } }
                double best = 1e9, closest = 1e9; for (int k = Math.Max(0, near - 1); k <= Math.Min(STEPS - 1, near); k++)
                {
                    double tz = z[k + 1] - z[k], ty = y[k + 1] - y[k], l2 = tz * tz + ty * ty; if (l2 < 1e-12) continue; double t = ((pz - z[k]) * tz + (py - y[k]) * ty) / l2, end = t < 0 && k == 0 ? -t : t > 1 && k == STEPS - 1 ? t - 1 : 0, l = Math.Sqrt(l2); t = Math.Max(0, Math.Min(1, t));
                    double oz = pz - z[k] - tz * t, oy = py - y[k] - ty * t, off = oz * oz + oy * oy; if (off >= closest) continue; closest = off;      // the nearer of the two pieces of the spine that meet here
                    double h = oy * tz - oz * ty > 0 ? Math.Sqrt(off) : -Math.Sqrt(off); if (end > 0) h = (oy * tz - oz * ty) / l; end *= l; double high = h > 0 ? up[k] + (up[k + 1] - up[k]) * t : down[k] + (down[k + 1] - down[k]) * t, side = wide[k] + (wide[k + 1] - wide[k]) * t, cap = Math.Min(side, high), e = Math.Sqrt(px * px / (side * side) + h * h / (high * high) + end * end / (cap * cap)), r = Math.Sqrt(px * px + h * h + end * end); best = e < 1e-6 ? -cap : r * (1 - 1 / e);      // it ends in a round cap
                }
                return best;
            }
        }

        // the skin of a field between two corners of a box, in cubes of this size. paint: the colour at a place of the skin, whose light looks to n; light: how light it is there
        internal static void Flesh(Sculpt m, Func<double, double, double, double> field, double[] lo, double[] hi, double cell, Func<double[], double[], double[]> paint, Func<double[], double[], double> light = null, Func<double[], double> border = null, int sharp = 0)
        {
            const int B = 4; int nx = Math.Max(1, (int)Math.Ceiling((hi[0] - lo[0]) / cell)), ny = Math.Max(1, (int)Math.Ceiling((hi[1] - lo[1]) / cell)), nz = Math.Max(1, (int)Math.Ceiling((hi[2] - lo[2]) / cell)), wx = nx + 1, wy = ny + 1;
            var f = new double[wx * wy * (nz + 1)]; var own = new int[f.Length]; int At(int i, int j, int k) => (k * wy + j) * wx + i; for (int k = 0; k < own.Length; k++) own[k] = -1; double wide = cell * B * .5 * 1.7321 * 1.35 + cell;
            // a block of cubes that is far from the skin is not looked at any closer
            for (int c = 0; c <= nz; c += B) for (int b = 0; b <= ny; b += B) for (int a = 0; a <= nx; a += B)
            {
                double mid = field(lo[0] + (a + (B - 1) * .5) * cell, lo[1] + (b + (B - 1) * .5) * cell, lo[2] + (c + (B - 1) * .5) * cell); bool far = Math.Abs(mid) > wide;
                for (int k = c; k < c + B && k <= nz; k++) for (int j = b; j < b + B && j <= ny; j++) for (int i = a; i < a + B && i <= nx; i++) f[At(i, j, k)] = far ? mid : field(lo[0] + i * cell, lo[1] + j * cell, lo[2] + k * cell);
            }
            int first = m.Tri.Count; double E = cell * .12; for (int k = 0; k < nz; k++) for (int j = 0; j < ny; j++) for (int i = 0; i < nx; i++)
            {
                double sx = 0, sy = 0, sz = 0; int n = 0; for (int a = 0; a < 8; a++) for (int axis = 0; axis < 3; axis++)
                {
                    int b = a | 1 << axis; if (b == a) continue; double p = f[At(i + (a & 1), j + (a >> 1 & 1), k + (a >> 2))], q = f[At(i + (b & 1), j + (b >> 1 & 1), k + (b >> 2))]; if (p < 0 == q < 0) continue;
                    double t = p / (p - q); n++; sx += (a & 1) + (axis == 0 ? t : 0); sy += (a >> 1 & 1) + (axis == 1 ? t : 0); sz += (a >> 2) + (axis == 2 ? t : 0);
                }
                if (n == 0) continue; var at = C(lo[0] + (i + sx / n) * cell, lo[1] + (j + sy / n) * cell, lo[2] + (k + sz / n) * cell); double[] g = null; for (int go = 0; go < 2; go++)
                {
                    // four looks, at the corners of a small tetrahedron, tell which way the field rises
                    double p0 = field(at[0] + E, at[1] - E, at[2] - E), p1 = field(at[0] - E, at[1] - E, at[2] + E), p2 = field(at[0] - E, at[1] + E, at[2] - E), p3 = field(at[0] + E, at[1] + E, at[2] + E); g = C(p0 - p1 - p2 + p3, p2 + p3 - p0 - p1, p1 + p3 - p0 - p2); double steep = Math.Sqrt(Rounding.Dot(g, g)) / (4 * E); if (steep < .2) break; g = Sculpt.Unit(g);
                    if (go == 1) break; double was = field(at[0], at[1], at[2]), off = Math.Max(-.35 * cell, Math.Min(.35 * cell, was / steep)); if (Math.Abs(field(at[0] - g[0] * off, at[1] - g[1] * off, at[2] - g[2] * off)) > .6 * Math.Abs(was)) break; for (int q = 0; q < 3; q++) at[q] -= g[q] * off;
                }
                own[At(i, j, k)] = m.Corner(at, g, paint(at, g), light == null ? 1 : light(at, g));
            }
            void Four(int a, int b, int c, int d, bool turned) { if (a < 0 || b < 0 || c < 0 || d < 0) return; if (turned) { m.Lay(a, c, b); m.Lay(a, d, c); } else { m.Lay(a, b, c); m.Lay(a, c, d); } }
            for (int k = 0; k < nz; k++) for (int j = 0; j < ny; j++) for (int i = 0; i < nx; i++)
            {
                bool inside = f[At(i, j, k)] < 0; if (j > 0 && k > 0 && inside != f[At(i + 1, j, k)] < 0) Four(own[At(i, j - 1, k - 1)], own[At(i, j, k - 1)], own[At(i, j, k)], own[At(i, j - 1, k)], !inside);
                if (i > 0 && k > 0 && inside != f[At(i, j + 1, k)] < 0) Four(own[At(i - 1, j, k - 1)], own[At(i - 1, j, k)], own[At(i, j, k)], own[At(i, j, k - 1)], !inside); if (i > 0 && j > 0 && inside != f[At(i, j, k + 1)] < 0) Four(own[At(i - 1, j - 1, k)], own[At(i, j - 1, k)], own[At(i, j, k)], own[At(i - 1, j, k)], !inside);
            }
            if (border != null) Divide(m, first, border); for (int k = 0; k < sharp && m.Tri.Count - first < 3 * FINEST; k++) Sharpen(m, first, field, paint, light); m.Settle(first);
        }
        // Step U1180: where the colour changes along the edge of a triangle (a stripe through the eye, the edge of a cap), there is one more corner in the middle of it, so that a small mark stays a mark and is no smudge; not where one colour passes evenly into the other
        const double CHANGE = .22; const int FINEST = 2200;
        static void Sharpen(Sculpt m, int first, Func<double, double, double, double> field, Func<double[], double[], double[]> paint, Func<double[], double[], double> light)
        {
            var was = new List<int>(m.Tri.GetRange(first, m.Tri.Count - first)); var mid = new Dictionary<(int, int), int>(); m.Tri.RemoveRange(first, m.Tri.Count - first);
            int Mid(int a, int b)
            {
                var key = a < b ? (a, b) : (b, a); if (mid.TryGetValue(key, out int k)) return k; double far = 0; for (int i = 0; i < 3; i++) far += Math.Abs(m.Col[a * 3 + i] - m.Col[b * 3 + i]); if (far < CHANGE) return mid[key] = -1;
                double[] p = new double[3], n = new double[3]; for (int i = 0; i < 3; i++) { p[i] = (m.Pos[a * 3 + i] + m.Pos[b * 3 + i]) / 2; n[i] = m.Nor[a * 3 + i] + m.Nor[b * 3 + i]; } n = Sculpt.Unit(n); double off = field(p[0], p[1], p[2]); for (int i = 0; i < 3; i++) p[i] -= n[i] * off; double bright = light == null ? 1 : light(p, n), odd = 0; var c = paint(p, n); for (int i = 0; i < 3; i++) odd += Math.Abs(c[i] * bright - (m.Col[a * 3 + i] + m.Col[b * 3 + i]) / 2); return mid[key] = odd < .25 * far ? -1 : m.Corner(p, n, c, bright);
            }
            for (int t = 0; t < was.Count; t += 3)
            {
                int a = was[t], b = was[t + 1], c = was[t + 2], x = Mid(a, b), y = Mid(b, c), z = Mid(c, a), n = (x >= 0 ? 1 : 0) + (y >= 0 ? 1 : 0) + (z >= 0 ? 1 : 0); if (n == 0) { m.Lay(a, b, c); continue; } if (n == 3) { m.Lay(a, x, z); m.Lay(x, b, y); m.Lay(z, y, c); m.Lay(x, y, z); continue; }
                // turned until the first edge has a corner more, and with two the last one has none
                while (n == 1 ? x < 0 : z >= 0) (a, b, c, x, y, z) = (b, c, a, y, z, x); if (n == 1) { m.Lay(a, x, c); m.Lay(x, b, c); } else { m.Lay(x, b, y); m.Lay(a, x, y); m.Lay(a, y, c); }
            }
        }
        // Step U1154: patches of a coat have a line for an edge: a triangle that the border goes through (border: above 0 on one side of it, below on the other) is cut along it, and each side keeps the colour of its own corners
        static void Divide(Sculpt m, int first, Func<double[], double> border)
        {
            var was = new List<int>(m.Tri.GetRange(first, m.Tri.Count - first)); var side = new Dictionary<int, double>(); var cut = new Dictionary<(int, int), int>(); m.Tri.RemoveRange(first, m.Tri.Count - first);
            double On(int k) { if (!side.TryGetValue(k, out double d)) side[k] = d = border(C(m.Pos[k * 3], m.Pos[k * 3 + 1], m.Pos[k * 3 + 2])); return d; }
            // the corner on the edge from a to b that belongs to a's side
            int Cut(int a, int b)
            {
                if (cut.TryGetValue((a, b), out int k)) return k; double t = Math.Max(.08, Math.Min(.92, On(a) / (On(a) - On(b)))); double[] p = new double[3], n = new double[3], c = new double[3]; for (int i = 0; i < 3; i++) { p[i] = m.Pos[a * 3 + i] + (m.Pos[b * 3 + i] - m.Pos[a * 3 + i]) * t; n[i] = m.Nor[a * 3 + i] + (m.Nor[b * 3 + i] - m.Nor[a * 3 + i]) * t; c[i] = m.Col[a * 3 + i]; } return cut[(a, b)] = m.Corner(p, Sculpt.Unit(n), c);
            }
            for (int t = 0; t < was.Count; t += 3)
            {
                int alone = -1; for (int k = 0; k < 3; k++) if (On(was[t + k]) > 0 != On(was[t + (k + 1) % 3]) > 0 && On(was[t + k]) > 0 != On(was[t + (k + 2) % 3]) > 0) alone = k; int a = was[t + Math.Max(0, alone)], b = was[t + (Math.Max(0, alone) + 1) % 3], c = was[t + (Math.Max(0, alone) + 2) % 3];
                if (alone < 0) m.Lay(a, b, c); else { m.Lay(a, Cut(a, b), Cut(a, c)); m.Lay(Cut(b, a), b, c); m.Lay(Cut(b, a), c, Cut(c, a)); }
            }
        }
        // where the skin is, from a place inside along d
        internal static double[] Skin(Func<double, double, double, double> field, double[] from, double[] d) { d = Sculpt.Unit(d); var p = C(from[0], from[1], from[2]); for (int k = 0; k < 24; k++) { double f = field(p[0], p[1], p[2]); if (Math.Abs(f) < 1e-5) break; for (int i = 0; i < 3; i++) p[i] -= d[i] * f * .9; } return p; }
    }
}
