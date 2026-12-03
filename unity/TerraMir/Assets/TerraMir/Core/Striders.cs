// The water striders (step U197), the prototype's updateStrider230 in summer: by day, not in rain or a storm, the wind under
// .75 and the camera within 38, five to seven striders come (20 s in, then 50 to 90 s after each visit; 15 s when there is no
// place) to quiet water by a bank within 8 of the view that shows on the screen: a water cell (no bridge) with land beside it
// and at least five water cells round it, the place .25 from its centre toward the bank. Each rests on its long legs (a tiny
// bob), then skates .15 to .45 in a jerk (.32 s, easing out, the middle legs sweeping back) to a point of open water within
// 1.15 of the place, and 40% of the pushes near the view start a ring on the water. After 60 to 90 s, when the conditions end
// or the view moves 14 away, they shrink away (.6 s). The first time near the view the chronicle notes it, with a message.
// Looks only, nothing is saved. Positions are on the grid; the drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Striders
    {
        public const string CHRON = "strider1";     // «На тихой воде впервые заскользили водомерки»
        public const string SKATE_T = "Водомерки скользят по воде";
        public const double SCALE = 2;              // VDM_SC
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Wind Wind;                           // wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;       // ripple(x, z): a ring on the water
        public bool ReducedMotion;                  // reducedMotion: a smaller bob and sweep
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Strider
        {
            public string St = "rest";              // rest, glide
            public double U, Dur = 1, X, Z, Ry, Sx, Sz, Tx, Tz, Ph;
            // drawn: vdmD (the turn Ry) at the warped place, Bob above the water, 2 × g wide and high, 2 × g × (1 - .12 × Sweep) long
            public double Sweep, Bob;
        }

        // VDM
        public bool On, Said, Leaving;              // Leaving: VDM.out
        public int C = -1, N, Glides;
        public double Cool = 20, Ax, Az, Life, Max = 70, G;
        public List<Strider> List = new List<Strider>();
        public bool Shown;                          // vdmM.count: the list while on
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        static readonly double[][] CROSS = { new[] { 0.0, 0 }, new[] { .13, 0 }, new[] { -.13, 0 }, new[] { 0, .13 }, new[] { 0, -.13 } };

        public Striders(LandShape land, Lands lands, Construction sites, int seed = 197)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // vdmOk(): by day, not in rain or a storm, the wind under .75, the camera within 38 (summer: no ice, not the snow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .75 && !((WetK != null ? WetK() : 0) > .1) && (Wind != null ? Wind.S : .5) < .75 && CamDist() < 38;

        // nearCam(c)
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // vdmWet(x, z): the point and four points .13 round it on open water
        bool Wet(double x, double z)
        {
            foreach (var d in CROSS)
            {
                int c = Guide.CellAt(land, x + d[0], z + d[1]);
                if (!sites.WaterAt(c) || land.BridgeAt[c] != 0) return false;
            }
            return true;
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // vdmStart(): water cells by a bank within 8, nearest first (a little at random), the first of six that has room
        bool Start(double wy)
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var L = new List<double[]>();   // cell, x, z, score
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!sites.WaterAt(c) || land.BridgeAt[c] != 0 || lands.Hidden(c)) continue;
                    bool bank = false; int bi = 0, bj = 0, wet = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                        {
                            if (!land.Inb(i + di, j + dj)) continue;
                            int q = land.Idx(i + di, j + dj);
                            if (sites.WaterAt(q)) wet++;
                            else if (!bank && (di == 0 || dj == 0) && (di != 0 || dj != 0) && land.Heights[q] >= 2) { bank = true; bi = di; bj = dj; }
                        }
                    if (!bank || wet < 5) continue;
                    double ax = i + .5 + bi * .25, az = j + .5 + bj * .25;
                    var v = Screen(ax + TerraMath.Wdx(ax, az), wy, az + TerraMath.Wdz(ax, az));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .72 || Math.Abs(v[1]) > .7) continue;
                    L.Add(new double[] { c, ax, az, TerraMath.JsHypot(ax - CamX(), az - CamZ()) + Rand() * 2 });
                }
            if (L.Count == 0) return false;
            foreach (var S in L.OrderBy(w => w[3]).Take(6).ToList())
            {
                var list = new List<Strider>();
                int n = 5 + (int)Math.Floor(Rand() * 3);
                for (int q = 0; q < 60 && list.Count < n; q++)
                {
                    double a = Rand() * 6.283, r = .15 + Rand() * .95, x = S[1] + Math.Sin(a) * r, z = S[2] + Math.Cos(a) * r;
                    if (!Wet(x, z) || list.Exists(o => TerraMath.JsHypot(o.X - x, o.Z - z) < .22)) continue;
                    double ry = Rand() * 6.283, dur = .4 + Rand() * 2.2, ph = Rand() * 6.283;
                    list.Add(new Strider { X = x, Z = z, Ry = ry, St = "rest", U = 0, Dur = dur, Sx = x, Sz = z, Tx = x, Tz = z, Ph = ph });
                }
                if (list.Count < 4) continue;
                On = true; List = list; Ax = S[1]; Az = S[2]; C = (int)S[0]; Life = 0; Max = 60 + Rand() * 30; G = 0; Leaving = false;
                N++;
                return true;
            }
            return false;
        }

        // updateStrider230(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            if (!On)
            {
                Shown = false;
                if ((Cool -= dt) > 0 || !Ok()) return;
                Cool = Start(wy) ? 999 : 15;
                return;
            }
            Life += dt;
            if (!Leaving && (Life > Max || !Ok() || TerraMath.JsHypot(Ax - CamX(), Az - CamZ()) > 14)) Leaving = true;
            G = Leaving ? G - dt / .6 : Math.Min(1, G + dt / .6);
            if (G <= 0 && Leaving) { On = false; Cool = 50 + Rand() * 40; Shown = false; return; }
            if (!Said && G >= 1 && NearCam(C) && CamDist() < 36)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SKATE_T, 3f);
            }
            bool near = NearCam(C) && CamDist() < 36;
            double m = ReducedMotion ? .4 : 1;
            foreach (var s in List)
            {
                s.U += dt;
                double e = Math.Min(1, s.U / s.Dur), sweep = 0;
                if (s.St == "rest")
                {
                    if (e >= 1)
                    {
                        for (int q = 0; q < 8; q++)
                        {
                            double a = s.Ry + (Rand() - .5) * (q < 4 ? 2.2 : 6.283), d = .15 + Rand() * .3, x = s.X + Math.Sin(a) * d, z = s.Z + Math.Cos(a) * d;
                            if (TerraMath.JsHypot(x - Ax, z - Az) > 1.15 || !Wet(x, z) || List.Exists(o => o != s && TerraMath.JsHypot(o.Tx - x, o.Tz - z) < .18)) continue;
                            s.St = "glide"; s.U = 0; s.Dur = .32; s.Sx = s.X; s.Sz = s.Z; s.Tx = x; s.Tz = z; s.Ry = a;
                            Glides++;
                            if (near && Rand() < .4) Ripple?.Invoke(s.X, s.Z);
                            break;
                        }
                        if (s.St == "rest") { s.U = 0; s.Dur = .4 + Rand() * 1.2; }
                    }
                }
                else
                {
                    double k = 1 - (1 - e) * (1 - e);
                    s.X = s.Sx + (s.Tx - s.Sx) * k; s.Z = s.Sz + (s.Tz - s.Sz) * k;
                    sweep = Math.Sin(Math.PI * Math.Min(1, e * 2.5)) * m;
                    if (e >= 1) { s.St = "rest"; s.U = 0; s.Dur = .4 + Rand() * 2.2; }
                }
                s.Sweep = sweep;
                s.Bob = s.St == "rest" ? Math.Sin(t * 3 + s.Ph) * .002 * m : 0;
            }
            Shown = true;
        }
    }
}
