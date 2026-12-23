// Ground squirrels (step U203), the prototype's updateSus298 in summer: by day, not in rain or a storm, in the meadow look, with
// the camera within 44, four ground squirrels appear (260 s in, then 12 to 17 minutes after each visit; every 40 s while there is
// no place) on open land within 9 of the view: a free level cell with nobody within 3 and the bear further than 7, on the
// screen, nothing tall toward the camera, no water, tree, bush, orchard or boulder round it nor a crown on a strip toward the
// camera, and four burrows on a line across the view (at -.75, -.25, .25, .75, a little off the line in turn), each on such
// land. One clock runs over ten states: they peek out (2 s), come out (2 s) and run to their spots, graze (4 s; the first one,
// the sentinel, sits up), all stand up in a post (2.5 s), the sentinel whistles at a kite gliding across the view (1.2 s), they
// dive home (1 s), hide (3 s), peek again (2 s), come half out (2.5 s) and go home (2 s). The mounds grow in the first .5 s and
// shrink at the end. A bear within 3.5 ends the scene, unless they are hiding or going home. The first post near the view goes
// into the chronicle, with a message. Looks only: the whistles are not ported, nothing is saved. Positions are on the grid; the
// burrows and the animals are drawn with the ground's warp, the kite without.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Sousliks : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "sus1";         // «На лугу впервые видели сусликов»
        public const string POST_T = "Суслики встали столбиком";
        public const int COUNT = 4;                 // SUS_N
        public const double SCALE = 1.6, KITE_S = .75;
        const double DN = -.26, PK = -.13;          // below the ground when hidden, peeking
        static readonly string[] SEQ = { "peek", "out", "graze", "post", "whistle", "dive", "hide", "peek2", "out2", "home" };
        static readonly double[] DUR = { 2, 2, 4, 2.5, 1.2, 1, 3, 2, 2.5, 2 };
        static readonly double[] T0 = new double[SEQ.Length];   // SUS_T: when each state starts on the clock
        static readonly double[] SIDE = { -.95, -.75, -.25, .25, .75, .95 };
        static readonly double[] LANE = { -.7, 0, .7 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, double, bool> BearWithin;     // the bear is out and within r of (x, z) (wild horses, the hedgehog and the capercaillie are not ported)
        public bool ReducedMotion;                  // reducedMotion: still heads, no hops
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        static Sousliks() { double T = 0; for (int k = 0; k < SEQ.Length; k++) { T0[k] = T; T += DUR[k]; } }

        // SUS
        public string St = "off";                   // off, peek, out, graze, post, whistle, dive, hide, peek2, out2, home
        public int I = -1, C = -1, N;
        public double Cool = 260, U, Dur = 1, Mx, Mz, Ha, Ua;
        public bool Said, W1, W2;
        public readonly double[][] H = new double[COUNT][], W = new double[COUNT][];   // the burrows and the grazing spots
        // drawn: the mounds at HoleAt (x, y, z, turn, size) when HolesShown; each shown animal (BodyAt: x, y, z, turn, pitch, size;
        // rotations YXZ); the kite at KiteAt (x, y, z, yaw, size, wing angle) when KiteShown, its wings as the mob's kite's
        public bool HolesShown, KiteShown;
        public readonly double[][] HoleAt = new double[COUNT][];
        public readonly List<double[]> BodyAt = new List<double[]>();
        public double[] KiteAt = new double[6];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Sousliks(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 203)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < COUNT; k++) { H[k] = new double[2]; W[k] = new double[2]; HoleAt[k] = new double[5]; }
        }

        // susOk(): by day, not in rain or a storm (k over .1), the camera within 44 (summer, the meadow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .55 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        static bool Tall(int o) => o == Flora.T_TREE || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_ORCHARD || o == Flora.T_FRUIT;

        // kdrLand(x, z, y0): free dry land (level 2 or more, no tree, boulder, orchard, fruit tree or arch) within .35 of y0
        bool Land(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        // glhOpen(x, z, y0, u): no water, tree, bush, orchard, fruit tree or boulder in the 3x3 round it, no crown on a strip 1 to 4.6
        // toward the camera (±.7 wide), and level within .15 of y0
        bool Open(double x, double z, double y0, double ux, double uz)
        {
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int i = (int)Math.Floor(x) + di, j = (int)Math.Floor(z) + dj;
                    if (!land.Inb(i, j)) return false;
                    int c = land.Idx(i, j), o = land.Obj[c];
                    if (sites.WaterAt(c) || Tall(o) || o == Flora.T_BOULDER) return false;
                }
            for (double st = 1; st <= 4.6; st += .6)
                foreach (double l in LANE)
                {
                    int i = (int)Math.Floor(x + ux * st + uz * l), j = (int)Math.Floor(z + uz * st - ux * l);
                    if (land.Inb(i, j) && Tall(land.Obj[land.Idx(i, j)])) return false;
                }
            return Math.Abs(land.StandY(x, z) - y0) < .15;
        }

        // gagSeen(x, z, ux, uz)
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 5.01; st += .5)
            {
                int q = Guide.CellAt(land, x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        bool BearNear(double x, double z, double r) => BearWithin != null && BearWithin(x, z, r);

        // the burrows' line: every point at SIDE along a is free level land
        bool Line(double mx, double mz, double y0, double a, double ux, double uz)
        {
            foreach (double r in SIDE)
            {
                double x = mx + Math.Sin(a) * r, z = mz + Math.Cos(a) * r;
                if (!(Land(x, z, y0) && Math.Abs(land.StandY(x, z) - y0) < .25 && (Math.Abs(r) > .8 || Open(x, z, y0, ux, uz)))) return false;
            }
            return true;
        }

        // susStart(any)
        bool Start()
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double ux = dx / l, uz = dz / l, ua = Math.Atan2(ux, uz);
            const int R = 9;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), bc = -1;
            double bk = 1e9, bx = 0, bz = 0, bha = 0;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    double mx = i + .5, mz = j + .5;
                    if (TerraMath.JsHypot(mx - tx, mz - tz) > R) continue;
                    double y0 = land.StandY(mx, mz);
                    if (!Land(mx, mz, y0)) continue;
                    if (folk.People.Exists(f => TerraMath.JsHypot(f.X - mx, f.Z - mz) < 3) || BearNear(mx, mz, 7)) continue;
                    var v = Screen(mx, y0, mz);
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    if (!Seen(mx, mz, ux, uz) || !Open(mx, mz, y0, ux, uz)) continue;
                    double ha = double.NaN;
                    foreach (double a in new[] { ua + 1.57, ua - 1.57, ua + 1.3, ua - 1.3 })
                        if (Line(mx, mz, y0, a, ux, uz)) { ha = a; break; }
                    if (double.IsNaN(ha)) continue;
                    double k = TerraMath.JsHypot(mx - tx, mz - tz) + TerraMath.Hash(i + 23, j + 61) * 2;
                    if (k < bk) { bk = k; bc = c; bx = mx; bz = mz; bha = ha; }
                }
            if (bc < 0) return false;
            for (int k = 0; k < COUNT; k++)
            {
                double r = -.75 + k * .5, dp = k % 2 != 0 ? .12 : -.1;
                double x = bx + Math.Sin(bha) * r + Math.Sin(bha + 1.57) * dp, z = bz + Math.Cos(bha) * r + Math.Cos(bha + 1.57) * dp, wa = Rand() * 6.283;
                H[k][0] = x; H[k][1] = z; W[k][0] = x + Math.Sin(wa) * .22; W[k][1] = z + Math.Cos(wa) * .22;
            }
            C = bc; Mx = bx; Mz = bz; Ha = bha; Ua = ua; Said = false; W1 = false; W2 = false; I = -1;
            N++;
            Next();
            return true;
        }

        // susNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // susEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; Hide(); }

        void Hide() { HolesShown = false; KiteShown = false; BodyAt.Clear(); }

        // susClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        static double Lerp(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL

        double[] Run(double[] A, double[] B, double k2, double y, double hop) =>
            new[] { A[0] + (B[0] - A[0]) * k2, A[1] + (B[1] - A[1]) * k2, Math.Atan2(B[0] - A[0], B[1] - A[1]), y + (k2 > 0 && k2 < 1 ? hop : 0), 1.35, 0, 1 };

        // susPose(k, st, u, dur, t): x, z, yaw, y offset, pitch, head yaw, size
        public double[] Pose(int k, string st, double u, double t)
        {
            bool m = !ReducedMotion;
            double[] h = H[k], w = W[k];
            double q = k / (double)(COUNT - 1), yF = Ua + (k % 2 != 0 ? .5 : -.5), look = m ? .6 * Math.Sin(t * 1.3 + k * 1.7) : 0, hop = m ? Math.Abs(Math.Sin(t * 16 + k)) * .012 : 0;
            if (st == "peek" || st == "peek2")
            {
                double p = TerraMath.SStep(q * .9, q * .9 + .6, u);
                return new[] { h[0], h[1], yF, DN + (PK - DN) * p, 0, p > .5 ? look : 0, 1 };
            }
            if (st == "out")
            {
                double p = TerraMath.SStep(q * .4, q * .4 + .4, u), k2 = TerraMath.SStep(q * .4 + .4, q * .4 + 1.3, u);
                if (k2 <= 0) return new[] { h[0], h[1], yF, PK * (1 - p), p * 1.35 * TerraMath.SStep(.6, 1, p), 0, 1 };
                return Run(h, w, k2, 0, hop);
            }
            double yH = Math.Atan2(w[0] - h[0], w[1] - h[1]);
            if (st == "graze")
            {
                if (k == 0 && u > 1.2)
                {
                    double p = TerraMath.SStep(1.2, 1.6, u);
                    return new[] { w[0], w[1], Lerp(yH, Ua, p), 0, 1.35 * (1 - p), p * look, 1 };
                }
                return new[] { w[0], w[1], yH + (m ? .3 * Math.Sin(t * .7 + k * 2) : 0), 0, 1.35 + (m ? .12 * Math.Max(0, Math.Sin(t * 5 + k * 1.3)) : 0), 0, 1 };
            }
            double yW = k == 0 ? Ua : yH;
            if (st == "post")
            {
                double p = k == 0 ? 1 : TerraMath.SStep(q * .8, q * .8 + .6, u);
                return new[] { w[0], w[1], Lerp(yW, Ua, p), 0, 1.35 * (1 - p), p * look, 1 };
            }
            if (st == "whistle")
            {
                double b = k == 0 && m ? .012 * Math.Abs(Math.Sin(u * Math.PI * 2 / .6)) : 0;
                return new[] { w[0], w[1], Ua, b, 0, k == 0 ? 0 : .8 * Math.Sin(Ha - Ua), 1 };
            }
            if (st == "dive")
            {
                double k2 = TerraMath.SStep(q * .25, q * .25 + .45, u), d = TerraMath.SStep(q * .25 + .4, q * .25 + .6, u);
                var p = Run(w, h, k2, 0, hop);
                p[3] = DN * d;
                return p;
            }
            if (st == "hide") return new[] { h[0], h[1], yF, DN, 0, 0, 1 };
            if (st == "out2")
            {
                double p = TerraMath.SStep(q * .5, q * .5 + .6, u);
                return new[] { h[0], h[1], yF, PK + (0 - PK) * p, 0, look, 1 };
            }
            if (st == "home")
            {
                double d = TerraMath.SStep(.2 + q * .6, .2 + q * .6 + .4, u);
                return new[] { h[0], h[1], yF, DN * d, 0, look * (1 - d), 1 };
            }
            return new[] { h[0], h[1], yF, DN, 0, 0, 0 };
        }

        // susHawkAt(T, t): the kite across the burrows, x, y, z, yaw, size, wing angle (null outside its time)
        public double[] Hawk(double T, double t)
        {
            double a = T0[3] + 1.5, b = T0[7] - .3;
            if (T < a || T > b) return null;
            double k = (T - a) / (b - a), dx = Math.Sin(Ha), dz = Math.Cos(Ha), y0 = land.StandY(Mx, Mz) + 2.6, ox = Math.Sin(Ua + Math.PI) * .8, oz = Math.Cos(Ua + Math.PI) * .8;
            double x = Mx + ox + dx * (7 - 14 * k), z = Mz + oz + dz * (7 - 14 * k);
            return new[] { x, y0 + (ReducedMotion ? 0 : .25 * Math.Sin(k * 9)), z, Ha + Math.PI, TerraMath.SStep(0, .08, k) * (1 - TerraMath.SStep(.92, 1, k)), ReducedMotion ? .12 : .1 + .08 * Math.Sin(t * 1.3) };
        }

        // updateSus298(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Hide();
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (BearNear(Mx, Mz, 3.5) && St != "hide" && St != "home") { End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U, T = Clock(), hs = TerraMath.SStep(0, .5, T) * (1 - TerraMath.SStep(T0[9] + 1.5, T0[9] + 2, T));
            BodyAt.Clear();
            for (int k = 0; k < COUNT; k++)
            {
                double[] h = H[k];
                var o = HoleAt[k];
                o[0] = h[0] + TerraMath.Wdx(h[0], h[1]); o[1] = land.StandY(h[0], h[1]) - .004; o[2] = h[1] + TerraMath.Wdz(h[0], h[1]); o[3] = k * .9; o[4] = Math.Max(.001, hs);
                var P = Pose(k, st, u, t);
                if (P[6] < .01 || P[3] < -.25) continue;
                BodyAt.Add(new[] { P[0] + TerraMath.Wdx(P[0], P[1]), land.StandY(P[0], P[1]) + P[3] + .045 * Math.Min(1, P[4] / 1.35), P[1] + TerraMath.Wdz(P[0], P[1]), P[2] + P[5] * .4, P[4], SCALE * P[6] });
            }
            HolesShown = hs > .01;
            var K = Hawk(T, t);
            KiteShown = K != null && K[4] > .01;
            if (KiteShown) KiteAt = K;
            bool near = NearCam(C) && CamDist() < 38 && !ReducedMotion;
            if (near && st == "whistle")
            {
                if (!W1) { W1 = true; this.Beep(2900, .12, .03, "sine", 2500); }
                if (u > .5 && !W2) { W2 = true; this.Beep(2950, .14, .03, "sine", 2450); }
            }
            if (!Said && st == "post" && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(POST_T, 3.2f);
            }
        }
    }
}
