// Feather grass (ковыль) on a meadow of the Far land (step U263), the prototype's updateKvl381 (KVL, kvlSite, kvlGust): while the
// Far land is open, before late evening (eve < .85) and the camera under 40. The place (looked for every 3 s when there is none or
// the view is 14 away and it has faded): a meadow cell within 12 of the view with 14+ of its 5 × 5 at the same height, on screen
// preferred (the bustards' search); 140 plumes within 1.9 of it, each on such a cell. Every plume, a short stem with five silky awns,
// leans with the wind. Gusts every 3–6 s (1.5–3 s in a strong wind): a front crosses the patch along the wind at 2 a second, and where
// it passes the plumes bow deeper and turn bright silver. It grows from the ground as it fades in. The chronicle and a message after
// 3 gusts near the view. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FeatherGrass
    {
        public const string CHRON = "kvl381";       // «На лугу Дальней земли по ковылю прокатилась серебристая волна»
        public const string SEEN_T = "По ковылю бегут серебристые волны";
        public const int N = 140;                   // KVL_N
        public static readonly double[] A = Evening.Lin(0xb9bc9e), B = { 1, 1, 1 };   // KVL_A, KVL_B (linear)
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Wind Wind;                           // wind.a, wind.s
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Plume { public double X, Z, Y, S, Jy, Ph, G; }
        public sealed class Gust { public double F, V, A; }

        // KVL
        public double K, Chk, Next = 2, MaxG, Lean;
        public double[] C;                          // the place [x, z, height], or null
        public int Sites, Gusts, Near;
        public string Why = "";
        public bool Said;
        public Gust G;
        public readonly List<Plume> P = new List<Plume>();
        // drawn: NDrawn plumes at At [x, y, z, turn about y, then lean about x (YXZ), size] in Col (linear)
        public int NDrawn;
        public readonly double[][] At = new double[N][], Col = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Bustards drf;

        public FeatherGrass(LandShape land, Lands lands, Bustards drf, int seed = 381)
        {
            this.land = land; this.lands = lands; this.drf = drf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { At[k] = new double[6]; Col[k] = new double[3]; }
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .85 && CamDist() < 40;   // kvlOk

        // kvlSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            if (!drf.Search(CamX(), CamZ(), Project, 14, 381, false, 0, 0, out double bx, out double bz, out int bh)) { Why = "nomeadow"; return false; }
            if (C == null || TerraMath.JsHypot(bx - C[0], bz - C[1]) > .01)
            {
                C = new double[] { bx, bz, bh }; K = 0; Sites++; G = null; P.Clear();
                for (int q = 0; q < N * 4 && P.Count < N; q++)
                {
                    double a = Rand() * 6.283, r = Math.Sqrt(Rand()) * 1.9, x = bx + Math.Sin(a) * r, z = bz + Math.Cos(a) * r;
                    if (!drf.Cell((int)Math.Floor(x), (int)Math.Floor(z), bh) || land.Drowned(x, z)) continue;
                    var p = new Plume { X = x, Z = z, Y = land.SampleY(x, z) };
                    p.S = .9 + Rand() * .5; p.Jy = (Rand() - .5) * .7; p.Ph = Rand() * 6.283;
                    P.Add(p);
                }
            }
            return true;
        }

        // kvlGust()
        public bool StartGust()
        {
            if (C == null) return false;
            G = new Gust { F = -2.6, V = 2, A = Wind != null ? Wind.A : 0 };
            Gusts++;
            bool strong = Wind != null && Wind.S > .7;
            Next = (strong ? 1.5 : 3) + Rand() * (strong ? 1.5 : 3);
            return true;
        }

        // updateKvl381(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && C != null && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 14 && drf.Cell((int)Math.Floor(C[0]), (int)Math.Floor(C[1]), (int)C[2]);
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d * .7));
            if (!(K > 0)) { NDrawn = 0; return; }
            double m = ReducedMotion ? 0 : 1, k = K;
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12;
            if (G == null && k > .9 && (Next -= d) <= 0)
            {
                StartGust();
                if (near && ++Near >= 3 && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3f); }
            }
            var g0 = G;   // this frame's gust, even when it ends now
            if (g0 != null) { g0.F += g0.V * d; if (g0.F > 2.6) G = null; }
            double wa = Wind != null ? Wind.A : 0, ws = Wind != null ? Wind.S : .5, ga = g0 != null ? g0.A : wa, ux = Math.Sin(ga), uz = Math.Cos(ga), bse = .12 + .25 * Math.Min(1, ws);
            Lean = bse;
            int n = 0;
            double mg = 0;
            foreach (var p in P)
            {
                double g = 0;
                if (g0 != null && m != 0) { double u = (p.X - C[0]) * ux + (p.Z - C[1]) * uz, e = (u - g0.F) / .6; g = Math.Exp(-e * e); }
                p.G += (g - p.G) * Math.Min(1, d * 8);
                mg = Math.Max(mg, p.G); if (land.Stream != null && land.Stream.Wet(p.X, p.Z)) continue;   // step U891: none in the brook
                double rx = (bse + .9 * p.G + .05 * Math.Sin(t * 2.1 + p.Ph) * m) * m + (m != 0 ? 0 : .15), sc = p.S * k;
                var o = At[n]; o[0] = p.X + TerraMath.Wdx(p.X, p.Z); o[1] = p.Y; o[2] = p.Z + TerraMath.Wdz(p.X, p.Z); o[3] = wa + p.Jy; o[4] = rx; o[5] = sc;
                var c = Col[n]; for (int q = 0; q < 3; q++) c[q] = A[q] + (B[q] - A[q]) * p.G;
                n++;
            }
            MaxG = mg; NDrawn = n;
        }
    }
}
