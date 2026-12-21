// The glowing sea (step U540), the prototype's updateGlowSea236: on some summer nights (the hash of the day number under .5;
// not in rain or a storm over .2, not in the snow look) the sea at the shore glows. The glow eases in at .5 a second and
// shows as the evening passes .6. Sea cells within 7 of the camera's target that touch land (heights 2 or more) and open
// to the sea get ten points each along that shore; every 3 to 4 s a wave runs in from .45 out to the edge, lighting the
// points it passes, flaring at the edge as it arrives, with twinkles between. Each lit point is a blue speck stretched
// along the shore with an added halo. The first glowing night the chronicle notes it, with a message. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GlowPoint
    {
        public double X, Z, Off, Ph, W;
    }

    public sealed class GlowEdge
    {
        public double Per, Ph, Ry, X, Z;
        public readonly List<GlowPoint> P = new List<GlowPoint>();
    }

    public sealed class GlowSea
    {
        public const int N = 600;                     // GLS_N
        public const string CHRON = "glowsea1";       // «Ночью у берега впервые засветилось море»
        public const string SAY = "Море у берега светится голубыми искрами";
        public const int SPECK = 0x30d4ff, HALO = 0x1a8cff;
        public const double HALO_OPACITY = .28;
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        public Func<bool> Season;                     // a summer night of the year (null: yes)
        public Func<bool> SnowLook;                   // biome === 'snow' (null: no)
        public Func<double> Eve, WetK;                // eve; weather.k in rain or a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                          // reducedMotion

        public double K, Cx = -99, Cz = -99;
        public int Want, Force = -1, Nights;
        public bool Said, Was;
        public readonly List<GlowEdge> Edges = new List<GlowEdge>();
        public int Shown;                             // glsM.count
        public readonly double[][] M = new double[N][], H = new double[N][];   // three.js matrices: the specks and their halos

        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public GlowSea(LandShape land, Lands lands, Construction sites)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            for (int k = 0; k < N; k++) { M[k] = new double[16]; H[k] = new double[16]; }
        }

        // glsScan
        public void Scan()
        {
            Edges.Clear();
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), pts = 0;
            for (int j = cj - 7; j <= cj + 7 && pts < N; j++)
                for (int i = ci - 7; i <= ci + 7 && pts < N; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!sites.WaterAt(c) || lands.Hidden(c) || land.BridgeAt[c] != 0) continue;
                    int[] side = null;
                    foreach (var d in DIRS)
                    {
                        int a = i + d[0], b = j + d[1];
                        if (!land.Inb(a, b)) continue;
                        int e = land.Idx(a, b);
                        if (!sites.WaterAt(e) && land.Heights[e] >= 2) { side = d; break; }
                    }
                    if (side == null || !sites.OpenWater(c)) continue;
                    var E = new GlowEdge
                    {
                        Per = 3 + TerraMath.Hash(i * 1.1, j * 4.3), Ph = TerraMath.Hash(i * 5.3, j * 1.7) * 4,
                        Ry = Math.Atan2(side[0], side[1]), X = i + .5, Z = j + .5
                    };
                    for (int q = 0; q < 10 && pts < N; q++, pts++)
                    {
                        double al = -.45 + q * .1 + (TerraMath.Hash(i * 3 + q, j * 5) - .5) * .06, off = .03 + TerraMath.Hash(i * 7 + q, j * 2 + 3) * .42;
                        E.P.Add(new GlowPoint
                        {
                            X = i + .5 + side[0] * (.5 - off) + side[1] * al, Z = j + .5 + side[1] * (.5 - off) - side[0] * al, Off = off,
                            Ph = TerraMath.Hash(i + q * 1.3, j * 9) * 6.283, W = 1.5 + TerraMath.Hash(i * 2 + q, j + 1) * 2
                        });
                    }
                    Edges.Add(E);
                }
        }

        static void Put(double[] m, double x, double y, double z, double ry, double sx, double sy, double sz)
        {
            double c = Math.Cos(ry), d = Math.Sin(ry);
            m[0] = c * sx; m[1] = 0; m[2] = -d * sx; m[3] = 0;
            m[4] = 0; m[5] = sy; m[6] = 0; m[7] = 0;
            m[8] = d * sz; m[9] = 0; m[10] = c * sz; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        public void Update(double dt, double t)
        {
            int day = (int)Math.Floor(t / Evening.DAY_LEN);
            bool season = (Season == null || Season()) && !(SnowLook != null && SnowLook());
            int want = season && !((WetK != null ? WetK() : 0) > .2) && TerraMath.Hash(day * 3.1 + .7, 7.7) < .5 ? 1 : 0;
            if (Force >= 0) want = Force;
            Want = want;
            K += (want - K) * Math.Min(1, dt * .5);
            double vis = K * TerraMath.Clamp(((Eve != null ? Eve() : 0) - .6) * 4, 0, 1);
            if (vis < .03 || CamDist() > 42)
            {
                Shown = 0;
                if (K < .01) { Edges.Clear(); Cx = -99; }
                Was = false; return;
            }
            if (Math.Abs(CamX() - Cx) > 1.5 || Math.Abs(CamZ() - Cz) > 1.5) { Scan(); Cx = CamX(); Cz = CamZ(); }
            bool night = vis > .6 && Edges.Count > 3;
            if (night && !Was)
            {
                Nights++;
                if (!Said && CamDist() < 38) { Said = true; if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f); }
            }
            Was = night;
            double m = Reduced ? 0 : 1, y = LandShape.WATER + .02; int n = 0;
            foreach (var E in Edges)
            {
                double u = m != 0 ? ((t + E.Ph) % E.Per) / E.Per : .25, fe = .45 * (1 - u / .5), arrive = u > .42 && u < .65 ? Math.Sin((u - .42) / .23 * Math.PI) : 0;
                foreach (var p in E.P)
                {
                    double b = u < .5 ? Math.Exp(-Math.Pow((p.Off - fe) / .07, 2)) : 0;
                    if (p.Off < .1) b = Math.Max(b, arrive * (1 - p.Off / .1));
                    b = Math.Max(b, Math.Pow(Math.Max(0, Math.Sin(t * p.W + p.Ph)), 12) * .5 * m);
                    b *= vis;
                    if (b < .06 || n >= N) continue;
                    double sc = .4 + 1.2 * b, px = p.X + TerraMath.Wdx(p.X, p.Z), pz = p.Z + TerraMath.Wdz(p.X, p.Z);
                    Put(M[n], px, y, pz, E.Ry, sc * 1.8, sc * .5, sc);
                    Put(H[n], px, y, pz, E.Ry, sc * 1.3, sc * .3, sc);
                    n++;
                }
            }
            Shown = n;
        }
    }
}
