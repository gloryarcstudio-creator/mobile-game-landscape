// Step U1065: the striped awnings of the island's own models (market, tea house, store, fisher's yard, the festival grounds) sewn of cloth. What was a stiff sheet bent at three places hangs between its poles now,
// each stripe a little fuller in its middle, with a hem, round flaps along the edge with a ribbon sewn to them, rods that carry it, and the poles of the festival grounds peeled and tied with rope. Where the awning
// hangs, how it falls and which colour a stripe has is asked of the old part; the cloth wears its picture.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        const int AWNINGPOLE = 0xB67B50;
        // q: a part of 126 triangles (an awning on four poles) or 49 (one with a row of points at its front); false: it is something else and stays as it is
        public static bool Sailcloth(Sculpt m, IReadOnlyList<float> p, IReadOnlyList<float> c, Sculpt.Part q, int seed)
        {
            bool free = q.Faces == 126; if (!free && q.Faces != 49) return false; double[] V(int k) => C(p[k * 3], p[k * 3 + 1], p[k * 3 + 2]); int Tone(int k) => Cottages.Rgb(c[k * 3], c[k * 3 + 1], c[k * 3 + 2]);
            var cloth = new List<int>(); var wood = new List<int>(); foreach (int k in q.At) (Tone(k) == AWNINGPOLE ? wood : cloth).Add(k); double x0 = 9, x1 = -9; foreach (int k in cloth) { x0 = Math.Min(x0, p[k * 3]); x1 = Math.Max(x1, p[k * 3]); }
            // how it falls: the corners at its left end, from the back to the front
            var fall = new List<double[]>(); foreach (int k in cloth) if (p[k * 3] < x0 + .006 && !fall.Exists(o => Cottages.Far(o, V(k)) < .008)) fall.Add(V(k)); fall.Sort((a, b) => a[2].CompareTo(b[2])); if (fall.Count != 4 || fall[3][2] - fall[0][2] < .10) return false;
            const int STRIPES = 7, ALONG = 8; double wide = (x1 - x0) / STRIPES; var tone = new int[STRIPES]; for (int t = 0; t + 2 < cloth.Count; t += 3) { int k = (int)(((p[cloth[t] * 3] + p[cloth[t + 1] * 3] + p[cloth[t + 2] * 3]) / 3 - x0) / wide); if (k >= 0 && k < STRIPES) tone[k] = Tone(cloth[t]); }
            int gay = tone[0]; double drop = free ? .030 : .046; bool pale(int rgb) => (rgb >> 8 & 255) > 0xD0; double[] Tinted(int rgb, double k) => Workshops.Tint(rgb, k);
            double[] Fall(double v) { double s = v * 3; int k = Math.Min(2, (int)s); s -= k; double[] a = fall[Math.Max(0, k - 1)], b = fall[k], d = fall[k + 1], e = fall[Math.Min(3, k + 2)]; double One(int i) { double g = (d[i] - a[i]) * (k == 0 ? 1 : .5), h = (e[i] - b[i]) * (k == 2 ? 1 : .5); return (2 * s * s * s - 3 * s * s + 1) * b[i] + (s * s * s - 2 * s * s + s) * g + (3 * s * s - 2 * s * s * s) * d[i] + (s * s * s - s * s) * h; } return new[] { One(1), One(2) }; }
            double Sag(double x, double v) { double u = (x - x0) / (x1 - x0); return -(free ? .026 : .012) * Math.Sin(Math.PI * u) * (.55 + .45 * Math.Sin(Math.PI * v)); }
            double[] At(int k, double s, double v, double off) { double x = x0 + wide * (k + s); var f = Fall(v); return C(x, f[0] + Sag(x, v) + .0065 * Math.Sin(Math.PI * s) * Math.Min(1, 6 * Math.Min(v, 1 - v) + .3) + off, f[1]); }
            double[] Up(double v) { var a = Fall(Math.Max(0, v - .02)); var b = Fall(Math.Min(1, v + .02)); return Sculpt.Unit(C(0, b[1] - a[1], a[0] - b[0])); }

            for (int k = 0; k < STRIPES; k++)
            {
                double u0 = .630 + .070 * Sculpt.Dice(k, seed), own = .97 + .06 * Sculpt.Dice(k, seed + 1); foreach (int side in new[] { 1, -1 })
                {
                    int f = m.Count; for (int i = 0; i <= ALONG; i++) for (int j = 0; j <= 2; j++) { double v = (double)i / ALONG; var n = Up(v); double lean = (j - 1) * .16; int at = m.Corner(At(k, j / 2.0, v, side * .0018), C(side * lean, side * n[1], side * n[2]), Tinted(tone[k], own * (side > 0 ? j == 1 ? 1.03 : .93 : .66))); Hamlets.Lay(m, at, u0 + .020 * j, .985 - .225 * v); }
                    for (int i = 0; i < ALONG; i++) for (int j = 0; j < 2; j++) { int a = f + i * 3 + j; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); }
                }
                foreach (int end in free ? new[] { 1, 0 } : new[] { 1 }) Flap(k, end, u0);
            }
            // round flaps along the edge, a ribbon in the other colour at their foot
            void Flap(int k, int end, double u0)
            {
                const int N = 6; int way = end == 1 ? 1 : -1; double[] Edge(int i, double down, double off) { double s = (double)i / N; var a = At(k, s, end, 0); return C(a[0], a[1] - down, a[2] + way * (off + .10 * down)); } double Deep(int i) => drop * (.34 + .66 * Math.Pow(Math.Sin(Math.PI * i / N), .55)); var ribbon = pale(tone[k]) ? Tinted(gay, .92) : Tinted(0xFFF2CF, 1);
                foreach (int side in new[] { 1, -1 })
                {
                    int f = m.Count; for (int i = 0; i <= N; i++) for (int j = 0; j < 2; j++) { int at = m.Corner(Edge(i, j * Deep(i), side * .0014), C(0, .15 * side, side * way), Tinted(tone[k], side > 0 ? j == 0 ? 1.0 : .92 : .64)); Hamlets.Lay(m, at, u0 + .040 * i / N, .80 - .030 * j); } for (int i = 0; i < N; i++) { int a = f + i * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
                    f = m.Count; for (int i = 0; i <= N; i++) for (int j = 0; j < 2; j++) m.Corner(Edge(i, Deep(i) - .0085 * (1 - j) + .0012, side * .0026), C(0, 0, side * way), ribbon, side > 0 ? 1 : .7); for (int i = 0; i < N; i++) { int a = f + i * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
                }
            }
            // the hem at both ends, and the rods it hangs on
            foreach (int e in new[] { 0, 1 }) { var line = new double[ALONG + 1][]; for (int i = 0; i <= ALONG; i++) line[i] = At(e * (STRIPES - 1), e, (double)i / ALONG, 0); m.Stick(line, Even(ALONG + 1, .0042), Tinted(0xFFF2CF, .96), t => 1, 5); }
            foreach (int end in new[] { 0, 1 }) { if (!free && end == 0) continue; var rod = new double[5][]; double beyond = free ? .034 : .012; for (int i = 0; i < 5; i++) { double x = x0 - beyond + (x1 - x0 + 2 * beyond) * i / 4; var f = Fall(end); rod[i] = C(x, f[0] + Sag(Math.Max(x0, Math.Min(x1, x)), end) * .9 - .0105, f[1] - (end == 1 ? .004 : -.004)); } m.Stick(rod, Even(5, .0088), HONEYWOOD, t => 1.10, 6); foreach (int i in new[] { 0, 4 }) Orb(m, rod[i], .0125, .0125, .0125, y => LEAFGOLD, 6, 4); }

            // the four poles
            for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++)
                {
                    double sx = 0, sz = 0, low = 9, top = -9; int n = 0; foreach (int k in wood) if (p[k * 3] > (x0 + x1) / 2 == (a == 1) && p[k * 3 + 2] > (fall[0][2] + fall[3][2]) / 2 == (b == 1)) { sx += p[k * 3]; sz += p[k * 3 + 2]; low = Math.Min(low, p[k * 3 + 1]); top = Math.Max(top, p[k * 3 + 1]); n++; }
                    if (n == 0) continue; double x = sx / n, z = sz / n; m.Stick(new[] { C(x, low, z), C(x, top + .020, z) }, new[] { .0250, .0208 }, HONEYWOOD, t => .96 + .16 * t, 9); Turnedknob(m, x, top + .020, z); Ornaments.Put(m, w => Turn(w, new[,] { { .0215, -.0170 }, { .0282, -.0115 }, { .0240, -.0058 }, { .0290, 0 }, { .0240, .0058 }, { .0282, .0115 }, { .0205, .0170 } }, 9, (k, a) => Lit(NETCORD, k == 2 || k == 4 ? .62 : 1.02)), C(x, top - .036, z), 1);
                }
            return true;
        }
        // the round end of a pole
        static void Turnedknob(Sculpt m, double x, double y, double z) => Ornaments.Put(m, w => Turn(w, new[,] { { .0290, .0010 }, { .0290, .0090 }, { .0150, .0130 }, { .0240, .0270 }, { .0200, .0400 }, { 0, .0480 } }, 8, (k, a) => k < 2 ? Lit(HONEYWOOD, 1.2) : LEAFGOLD), C(x, y, z), 1);
    }
}
