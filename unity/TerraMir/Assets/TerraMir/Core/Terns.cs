// The terns (step U198), the prototype's updateTern277 in summer: by day, not in rain or a storm, with the camera within 44,
// three terns come (70 s in, then 6 to 9 minutes after each visit; every 30 s while there is no place) to open water within 10
// of the view: a disc of radius 1.6 all water, nothing tall toward the camera, away from the swans. They fly in from 8 behind
// (2.5 s), fish for 22 s and fly off (2.5 s). While fishing every pose is a function of the clock: each bird circles its own
// point near the centre and runs a 6.5 s cycle (cruise, hover with fluttering wings and the head down, plunge, a moment under
// the water with a splash and a ring, a climb with a fish in the bill two times in three, the drops shaken off, a cruise; it
// swallows the fish). They leave early when the conditions end after 15 s, or after 45 s, or when the water goes. The first
// catch near the view goes into the chronicle, with a message. Looks only: the calls are not ported, nothing is saved.
// Positions are on the grid; the drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Terns : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "tern1";        // «Над водой впервые ныряли за рыбой крачки»
        public const string CATCH_T = "Крачка нырнула и взлетела с рыбкой";
        public const int COUNT = 3;                 // TRN_N
        public const double TP = 6.5, SCALE = 1.4;  // TRN_TP; drawn 1.4×
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, bool> SwanNear;   // a swan within 3 of (x, z) (the grebes, goldeneyes and pelicans are not ported)
        public Action<double, double> Ripple;       // ripple(x, z): a ring on the water
        public bool ReducedMotion;                  // reducedMotion: no bobbing, set wings, no drops
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a drop shaken off or splashed up
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }

        // TRN
        public string St = "off";                   // off, in, fish, out
        public double Cool = 70, U, Dur = 1, Cx, Cz, Ux, Uz = 1, Tx = 1, Tz, Life, Kir;
        public int N;
        public bool Said;
        public readonly int[] Last = { -1, -1, -1 };   // the cycle each bird last splashed in
        public readonly List<Drop> Sp = new List<Drop>();
        // drawn: each shown bird (x, y, z at the warped place, yaw, pitch: Ry·Rx, 1.4); its two wings at (±.02, .012, .01), turned
        // (π for the left one) + folded back, flapped about z, narrowed when folded; the fish at (0, .004, .125) turned π/2 about y
        public readonly List<double[]> BirdAt = new List<double[]>();   // x, y, z, yaw, pitch, flap, fold, fish
        public readonly List<double[]> DropAt = new List<double[]>();   // x, y, z, scale
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Terns(LandShape land, Lands lands, Construction sites, int seed = 198)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // trnOk(): by day, not in rain or a storm, the camera within 44 (summer, not the snow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .75 && !((WetK != null ? WetK() : 0) > .2) && CamDist() < 44;

        // gagWet(x, z): open water (duckWater) on a shown land
        bool Wet(double x, double z)
        {
            int c = Guide.CellAt(land, x, z);
            return sites.Navigable(c) && !lands.Hidden(c);
        }

        // gagSeen(x, z, ux, uz): nothing tall within 5 toward the camera
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 5.01; st += .5)
            {
                int q = Guide.CellAt(land, x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        // trnSite(): the open water within 10, nearest (a little at random by the cell)
        double[] Site()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, bk = 1e9;
            double[] best = null;
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j) || !sites.Navigable(land.Idx(i, j))) continue;
                    double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - CamX(), z - CamZ());
                    if (d > 10) continue;
                    bool ok = Wet(x, z);
                    foreach (double r in new[] { .7, 1.6 })
                        for (int a = 0; a < 10 && ok; a++)
                            if (!Wet(x + Math.Cos(a * .628) * r, z + Math.Sin(a * .628) * r)) ok = false;
                    if (!ok || !Seen(x, z, u0, u1)) continue;
                    if (SwanNear != null && SwanNear(x, z)) continue;
                    double k = d + TerraMath.Hash(i + 7, j + 53) * 1.5;
                    if (k < bk) { bk = k; best = new[] { x, z, u0, u1 }; }
                }
            return best;
        }

        void Set(string st, double dur) { St = st; U = 0; Dur = dur; }

        // trnStart()
        bool Start()
        {
            var p = Site();
            if (p == null) return false;
            Cx = p[0]; Cz = p[1]; Ux = p[2]; Uz = p[3]; Tx = Uz; Tz = -Ux; N++; Life = 0; Said = false; Sp.Clear();
            Last[0] = Last[1] = Last[2] = -1; Kir = 0;
            Set("in", 2.5);
            return true;
        }

        // trnEnd()
        void End() { St = "off"; Cool = 360 + Rand() * 180; BirdAt.Clear(); }

        // trnCirc(b, th): the bird's place on its circle and its way round
        double[] Circ(int b, double th)
        {
            double a = b * 2.09 + N, ox = Cx + Math.Cos(a) * .5, oz = Cz + Math.Sin(a) * .5, d = b % 2 != 0 ? 1 : -1;
            return new[] { ox + Math.Cos(th * d) * .8, 1.05 + .12 * b, oz + Math.Sin(th * d) * .8, d };
        }

        // trnPose(b, U, t): x, y, z, yaw, pitch, flap, fold, fish, hidden, cycle, phase
        public double[] Pose(int b, double fu, double t, double wl)
        {
            double V = fu + b * 2.2;
            int n = (int)Math.Floor(V / TP);
            double tau = V - n * TP, w = .9, cr = Math.Min(tau, 3.2) + Math.Max(0, tau - 5.4), th = w * (n * 4.3 + cr) + b * 1.7;
            var C = Circ(b, th);
            bool m = !ReducedMotion, has = (n + b) % 3 != 0;
            double yawC = Math.Atan2(-Math.Sin(th * C[3]) * C[3], Math.Cos(th * C[3]) * C[3]);
            if (tau < 3.2 || tau >= 5.4)
                return new[] { C[0], wl + C[1] + (m ? Math.Sin(fu * 1.3 + b) * .04 : 0), C[2], yawC, 0, m ? Math.Sin(t * 8 + b * 2) : .3, 0, tau >= 5.4 && tau < 6.3 && has ? 1 : 0, 0, n, tau };
            if (tau < 4)
            {
                double k = TerraMath.SStep(3.2, 3.45, tau);
                return new[] { C[0], wl + C[1] + (m ? Math.Sin(tau * 9) * .015 : 0), C[2], yawC, .55 * k, m ? Math.Sin(t * 26 + b) : .3, 0, 0, 0, n, tau };
            }
            if (tau < 4.35)
            {
                double q = (tau - 4) / .35;
                return new[] { C[0], wl + C[1] * (1 - q * q) - .04 * q, C[2], yawC, .55 + 1.0 * TerraMath.SStep(0, .4, q), .6, 1, 0, 0, n, tau };
            }
            if (tau < 4.55) return new[] { C[0], wl - .1, C[2], yawC, 1.5, 0, 1, 0, 1, n, tau };
            double q2 = (tau - 4.55) / .85;
            return new[] { C[0], wl + C[1] * TerraMath.SStep(0, 1, q2), C[2], yawC, -.6 * (1 - q2), m ? Math.Sin(t * 16 + b) : .3, 0, has ? 1 : 0, 0, n, tau };
        }

        // updateTern277(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            for (int q = Sp.Count - 1; q >= 0; q--)
            {
                var p = Sp[q];
                p.T += dt; p.Vy -= 3.2 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt;
                if (p.T > .7 || p.Y < wy - .01) Sp.RemoveAt(q);
            }
            DropAt.Clear();
            foreach (var p in Sp) DropAt.Add(new[] { p.X, p.Y, p.Z, 1 - p.T / .8 });
            if (St == "off")
            {
                BirdAt.Clear();
                if ((Cool -= dt) <= 0) { Cool = 30; if (Ok() && Start()) Cool = 360; }
                return;
            }
            Life += dt;
            if (!Wet(Cx, Cz) || Life > 45) { End(); return; }
            if (St == "fish" && !Ok() && Life > 15) Set("out", 2.5);
            U += dt;
            double e = Math.Min(1, U / Dur), fu = St == "in" ? 0 : St == "fish" ? U : 22;
            string st = St;
            bool near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 12 && CamDist() < 40, m = !ReducedMotion;
            if (near && (Kir -= dt) <= 0) { Kir = 2 + Rand() * 3; double f = 2300 + Rand() * 300; this.Beep(f, .09, .012, "sawtooth", f * 1.25); this.Beep(f * 1.2, .12, .01, "sawtooth", f * .9, .1); }   // trnKirr()
            if (st == "in" && e >= 1) Set("fish", 22);
            else if (st == "fish" && e >= 1) Set("out", 2.5);
            else if (st == "out" && e >= 1) { End(); return; }
            BirdAt.Clear();
            for (int b = 0; b < COUNT; b++)
            {
                var p = Pose(b, fu, t, wy);
                if (st == "in" || st == "out")
                {
                    double q = st == "in" ? TerraMath.SStep(b * .08, b * .08 + .8, e) : TerraMath.SStep(b * .06, b * .06 + .85, e), sd = b % 2 != 0 ? 1 : -1;
                    double[] F = { Cx - Ux * 8 + Tx * (b - 1) * 2, wy + 2.4, Cz - Uz * 8 + Tz * (b - 1) * 2 }, O = { Cx + Tx * 9 * sd - Ux * 4, wy + 2.6, Cz + Tz * 9 * sd - Uz * 4 };
                    double[] A = st == "in" ? F : p, B2 = st == "in" ? p : O;
                    if (st == "in" ? q < 1 : q > 0)
                        p = new[] { A[0] + (B2[0] - A[0]) * q, A[1] + (B2[1] - A[1]) * q, A[2] + (B2[2] - A[2]) * q, Math.Atan2(B2[0] - A[0], B2[2] - A[2]), 0,
                                    m ? Math.Sin(t * 8 + b * 2) : .3, 0, st == "out" ? p[7] : 0, 0, p[9], p[10] };
                }
                if (st == "fish")
                {
                    double tau = p[10];
                    if (tau >= 4.35 && Last[b] != (int)p[9])
                    {
                        Last[b] = (int)p[9];
                        Ripple?.Invoke(p[0], p[2]);
                        if (m)
                            for (int q = 0; q < 6 && Sp.Count < 24; q++)
                            {
                                double a = Rand() * 6.283, r = .15 + Rand() * .3, vy = .6 + Rand() * .5;
                                Sp.Add(new Drop { X = p[0] + TerraMath.Wdx(p[0], p[2]), Y = wy + .02, Z = p[2] + TerraMath.Wdz(p[0], p[2]), Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = vy });
                            }
                        if (near) this.Beep(380, .08, .02, "sine", 160);
                        if (!Said && near && ((int)p[9] + b) % 3 != 0)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(CATCH_T, 3.2f);
                        }
                    }
                    if (m && tau > 4.75 && tau < 4.95 && Rand() < dt * 14 && Sp.Count < 24)
                    {
                        double vx = (Rand() - .5) * .5, vz = (Rand() - .5) * .5;
                        Sp.Add(new Drop { X = p[0] + TerraMath.Wdx(p[0], p[2]), Y = p[1], Z = p[2] + TerraMath.Wdz(p[0], p[2]), Vx = vx, Vz = vz, Vy = .2 });
                    }
                }
                if (p[8] != 0) continue;
                BirdAt.Add(new[] { p[0] + TerraMath.Wdx(p[0], p[2]), p[1], p[2] + TerraMath.Wdz(p[0], p[2]), p[3], p[4], p[5], p[6], p[7] });
            }
        }
    }
}
