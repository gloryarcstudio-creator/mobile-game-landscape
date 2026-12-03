// Will-o'-the-wisps (step U224), the prototype's updateBog315: in late summer or autumn, at night (eve over .6), with no rain or
// storm over .3, the camera within 40: every 2 to 5 s, while fewer than 3 burn (5 in fog), a wisp lights over a random point of
// shore water (water next to land, not frozen) within 8 of the view, .14 to .34 above the water. It fades in (1.5 s), drifts
// .05 to .1 a second with a slow wander, bobs and flickers, stays over the water (turning back at the shore) and fades out (2 s)
// after 7 to 14 s, beyond 14 of the view or when the night ends. Each wisp: a bright core, a coloured halo facing the camera, an
// added glow round the core and a dim added pool lying on the water under it. Two burning near the view the first time: the
// chronicle and a message (once). Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Wisps
    {
        public const string CHRON = "bog1";         // «Ночью над водой впервые замерцали болотные огоньки»
        public const string WISPS_T = "Над водой мерцают болотные огоньки";
        public const int MAX = 6;                   // BOG_N
        public static readonly int[] COL = { 0x3fe6c4, 0x86ee6a, 0x63a8ff };   // BOG_COL
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late summer or autumn, not the snow look, not the fast graphics
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<bool> Fog = () => false;        // fog over .3
        public Func<bool> Iced = () => false;       // the ice shown and over .3
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<int, bool> NearCam;             // nearCam(c)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Wisp { public double X, Z, Y, Vx, Vz, T, Life, Ph, G; public int Col; }
        // BOG
        public readonly List<Wisp> L = new List<Wisp>();
        public double Tm = 3, Force;
        public int N;
        public bool Said;
        // drawn: NDrawn wisps at At [x, y, z (warped), halo size, core size, glow size, pool y] with their linear colours HaloC,
        // CoreC, GlowC (added) and PoolC (added, the pool flat on the water, .45 across)
        public int NDrawn;
        public readonly double[][] At = new double[MAX * 2][], HaloC = new double[MAX * 2][], CoreC = new double[MAX * 2][], GlowC = new double[MAX * 2][], PoolC = new double[MAX * 2][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Wisps(LandShape land, Lands lands, Construction sites, int seed = 224)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < At.Length; k++) { At[k] = new double[7]; HaloC[k] = new double[3]; CoreC[k] = new double[3]; GlowC[k] = new double[3]; PoolC[k] = new double[3]; }
        }

        // three.js setHex: sRGB to linear
        public static double[] Linear(int h)
        {
            double F(int v) { double c = v / 255.0; return c < .04045 ? c * .0773993808 : Math.Pow(c * .9478672986 + .0521327014, 2.4); }
            return new[] { F((h >> 16) & 255), F((h >> 8) & 255), F(h & 255) };
        }
        static readonly double[][] LIN = { Linear(COL[0]), Linear(COL[1]), Linear(COL[2]) };

        // bogOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) > .6 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 40;

        // bogWet(x, z)
        bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int q = land.Idx(i, j);
            return sites.WaterAt(q) && !lands.Hidden(q) && !Iced();
        }

        // bogSpawn()
        bool Spawn()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var L0 = new List<int[]>();
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j) || !Wet(i + .5, j + .5)) continue;
                    foreach (var d in DIRS)
                        if (land.Inb(i + d[0], j + d[1]) && land.Heights[land.Idx(i + d[0], j + d[1])] >= 2) { L0.Add(new[] { i, j }); break; }
                }
            if (L0.Count == 0) return false;
            var c = L0[(int)Math.Floor(Rand() * L0.Count)];
            double x = c[0] + .2 + Rand() * .6, z = c[1] + .2 + Rand() * .6, a = Rand() * 6.28, v = .05 + Rand() * .05;
            var p = new Wisp { X = x, Z = z };
            p.Y = .14 + Rand() * .2; p.Vx = Math.Sin(a) * v; p.Vz = Math.Cos(a) * v; p.Life = 7 + Rand() * 7; p.Ph = Rand() * 6.28; p.Col = (int)Math.Floor(Rand() * COL.Length);
            L.Add(p); N++;
            return true;
        }

        static double[] Lerp(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };
        static readonly double[] WHITE = { 1, 1, 1 };

        // updateBog315(dt, t)
        public void Update(double dt, double t)
        {
            bool on = Ok() || Force > 0;
            if (Force > 0) Force -= dt;
            double m = ReducedMotion ? .4 : 1;
            int cap = on ? (Fog() || Force > 0 ? 5 : 3) : 0;
            if (on && (Tm -= dt) <= 0) { Tm = 2 + Rand() * 3; if (L.Count < cap) Spawn(); }
            int near = 0;
            for (int k = L.Count - 1; k >= 0; k--)
            {
                var p = L[k];
                p.T += dt;
                double w = Math.Sin(t * .4 + p.Ph) * .5;
                double nx = p.X + (p.Vx * Math.Cos(w) - p.Vz * Math.Sin(w)) * dt * m, nz = p.Z + (p.Vx * Math.Sin(w) + p.Vz * Math.Cos(w)) * dt * m;
                if (Wet(nx, nz)) { p.X = nx; p.Z = nz; } else { p.Vx = -p.Vx; p.Vz = -p.Vz; }
                bool @out = p.T > p.Life || !on || TerraMath.JsHypot(p.X - CamX(), p.Z - CamZ()) > 14 || !Wet(p.X, p.Z);
                p.G = @out ? p.G - dt / 2 : Math.Min(1, p.G + dt / 1.5);
                if (p.G <= 0 && p.T > .5) { L.RemoveAt(k); continue; }
                if (p.G > .5 && NearCam != null && NearCam(Guide.CellAt(land, p.X, p.Z))) near++;
            }
            if (near >= 2 && CamDist() < 38 && !Said)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(WISPS_T, 3.2f);
            }
            double wy = WaterY();
            int n = 0;
            foreach (var p in L)
            {
                double fl = ReducedMotion ? .85 : .62 + .38 * Math.Abs(Math.Sin(t * 5.3 + p.Ph) * Math.Sin(t * 2.1 + p.Ph * 1.7)), k = Math.Max(0, p.G) * fl,
                       y = wy + p.Y + Math.Sin(t * 1.3 + p.Ph) * .03 * m;
                var c = LIN[p.Col];
                var a = At[n];
                a[0] = p.X + TerraMath.Wdx(p.X, p.Z); a[1] = y; a[2] = p.Z + TerraMath.Wdz(p.X, p.Z);
                a[3] = Math.Max(.001, .42 * k + .04 * Math.Sin(t * 3 + p.Ph) * m); a[4] = Math.Max(.001, k); a[5] = .2; a[6] = wy + .004;
                var h = Lerp(c, WHITE, .1); Array.Copy(h, HaloC[n], 3);
                var co = Lerp(WHITE, c, .35); Array.Copy(co, CoreC[n], 3);
                var g = Lerp(WHITE, c, .3); for (int j = 0; j < 3; j++) GlowC[n][j] = g[j] * k;
                double pk = .45 * k * Math.Max(0, 1 - (p.Y - .14) * 2); for (int j = 0; j < 3; j++) PoolC[n][j] = c[j] * pk;
                n++;
            }
            NDrawn = n;
        }
    }
}
