// Step U1257: what stands on the water for a regatta (Core/Regatta): the two small buoys of a gate with their flags, the poles and the garland of the start and the finish, the breeze on the water, the arrow over a boat that has lost its way.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static double[] Raceorange() => C(.800, .215, .045); static double[] Raceteal() => C(.030, .330, .345); static double[] Racecream() => C(.870, .800, .640); static double[] Racegold() => C(.890, .520, .070); static double[] Raceblue() => C(.060, .190, .480);
        // a flag on a staff: from the staff outwards and to a point
        static void Raceflag(Sculpt m, double x, double y, double z, double wide, double high, double[] c, double wave) => Trinkets.Sheet(m, 7, 2, (u, v) => C(x + wide * u, y - high * (.5 + (v - .5) * (1 - .92 * u)), z + wave * Math.Sin(u * 5.2) * u), (u, v) => c, .82, 2);
        static void Racebuoy(Sculpt m, double[] c)
        {
            double[] band = Racecream(), deep = Lit(c, .45); Turn(m, new[,] { { 0, -.090 }, { .090, -.080 }, { .135, -.030 }, { .146, .010 }, { .146, .010 }, { .144, .050 }, { .144, .050 }, { .132, .088 }, { .132, .088 }, { .100, .122 }, { .050, .142 }, { 0, .146 } }, 20, (k, w) => k < 3 ? deep : k < 5 ? c : k < 9 ? band : Lit(c, 1.06));
            m.Stick(new[] { C(0, .130, 0), C(0, .400, 0), C(0, .640, 0) }, new[] { .0125, .0110, .0095 }, HONEYWOOD, t => 1, 8); Orb(m, C(0, .650, 0), .019, .019, .019, v => Racegold(), 8, 6); Raceflag(m, .008, .625, 0, .235, .165, c, .022);
        }
        static void Racepole(Sculpt m)
        {
            double[] a = Raceorange(), b = Racecream(); Turn(m, new[,] { { 0, -.140 }, { .150, -.130 }, { .215, -.050 }, { .225, .020 }, { .225, .020 }, { .215, .080 }, { .170, .125 }, { .080, .145 }, { 0, .148 } }, 24, (k, w) => k < 2 ? Lit(Raceteal(), .5) : k < 5 ? Raceteal() : Lit(Raceteal(), 1.08));
            const int N = 9; for (int k = 0; k < N; k++) { double y0 = .135 + 2.05 * k / N, y1 = .135 + 2.05 * (k + 1) / N; m.Stick(new[] { C(0, y0, 0), C(0, y1, 0) }, new[] { .0335 - .0012 * k, .0335 - .0012 * (k + 1) }, k % 2 == 0 ? a : b, t => 1, 12); } Orb(m, C(0, 2.235, 0), .058, .058, .058, v => Racegold(), 14, 10); Raceflag(m, .030, 2.175, 0, .46, .26, Raceorange(), .040);
        }
        // between the tops of the poles, with its small flags
        static void Racegarland(Sculpt m)
        {
            double Rope(double x) => 2.120 - .145 * (1 - x * x / (Regatta.POLES * Regatta.POLES)); var at = new List<double[]>(); for (int k = 0; k <= 28; k++) { double x = Regatta.POLES * (k / 14.0 - 1); at.Add(C(x, Rope(x), 0)); } m.Stick(at.ToArray(), Even(at.Count, .0085), C(.56, .42, .22), t => .9 + .2 * (Math.Round(t * 56) % 2), 6);
            var dyes = new[] { Raceorange(), Racecream(), Raceteal(), Racegold(), Raceblue() }; const int N = 15; for (int k = 0; k < N; k++) { double x = Regatta.POLES * (2 * (k + .5) / N - 1) * .97, w = .082, y = Rope(x); var c = dyes[k % 5]; int seed = k; Trinkets.Sheet(m, 2, 4, (u, v) => C(x + w * (2 * u - 1) * (1 - .97 * v), Rope(x + w * (2 * u - 1)) * (1 - v) + (y - .185) * v, .020 * Math.Sin(v * 3 + seed) * v), (u, v) => c, .82, 2); }
        }
        // a breeze lies on the water: three curls that run on the way one sails
        static void Racebreeze(Sculpt m)
        {
            double[] c = C(.90, .97, .98); foreach (int s in new[] { -1, 0, 1 })
            {
                var at = new List<double[]>(); double x0 = s * .250, z0 = -.48 - .10 * Math.Abs(s), z1 = .34 - .16 * Math.Abs(s); for (int k = 0; k <= 12; k++) { double t = k / 12.0; at.Add(C(x0 + .035 * Math.Sin(t * 7 + s), .010 + .016 * Math.Sin(t * Math.PI), z0 + (z1 - z0) * t)); }
                double turn = s == 0 ? 1 : s, r = .085; for (int k = 1; k <= 12; k++) { double a = k / 12.0 * 4.6, q = r * (1 - .060 * k); at.Add(C(at[12][0] + turn * (r - q * Math.Cos(a)), .012 + .010 * k / 12, z1 + q * Math.Sin(a))); } var rad = new double[at.Count]; for (int k = 0; k < rad.Length; k++) { double t = k / (rad.Length - 1.0); rad[k] = .0170 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .04 + t * .94)), .5) + .0015; } m.Stick(at.ToArray(), rad, c, t => 1, 6);
            }
        }
        static void Racearrow(Sculpt m)
        {
            double[] c = Racegold(); var o = new[] { new[] { 0, .300 }, new[] { -.180, .050 }, new[] { -.072, .050 }, new[] { -.072, -.260 }, new[] { .072, -.260 }, new[] { .072, .050 }, new[] { .180, .050 } }; const double H = .030; void Face(double y, int s) { void T(int a, int b, int d) { int n = m.Count; foreach (int k in s > 0 ? new[] { a, b, d } : new[] { a, d, b }) m.Corner(C(o[k][0], y, o[k][1]), C(0, s, 0), s > 0 ? c : Lit(c, .7)); m.Face(n, n + 1, n + 2); } T(0, 6, 1); T(2, 5, 3); T(5, 4, 3); }
            Face(H, 1); Face(-H, -1); for (int k = 0; k < 7; k++) { var a = o[k]; var b = o[(k + 1) % 7]; double dx = b[0] - a[0], dz = b[1] - a[1], l = Math.Sqrt(dx * dx + dz * dz); var nor = C(-dz / l, 0, dx / l); int n = m.Count; m.Corner(C(a[0], -H, a[1]), nor, Lit(c, .85)); m.Corner(C(b[0], -H, b[1]), nor, Lit(c, .85)); m.Corner(C(b[0], H, b[1]), nor, Lit(c, .85)); m.Corner(C(a[0], H, a[1]), nor, Lit(c, .85)); m.Face(n, n + 1, n + 2); m.Face(n, n + 2, n + 3); }
        }
    }
}
