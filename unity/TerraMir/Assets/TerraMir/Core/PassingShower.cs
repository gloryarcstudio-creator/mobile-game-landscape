// A passing shower (step U221), the prototype's updateTch332: on a clear summer day a small dark cloud (8 lit puffs, a flat grey
// belly) drifts along the wind (or a random heading when calm) on a straight path from -9 to +9 whose closest point is 2.2 to 4
// from the view centre, preferring the far side; it forms in 4 s, rains from 4-7 s to the last 4.5-7 s, melts in the last 4 s (a
// pass lasts 18/.28 s). Its height is the ground under the view plus 3.4, fixed for the pass. The rain: 220 streaks in a disc of
// 1.2 falling at 6.5 a second to the ground or the water (the ground looked up again when a streak wraps), two open veils, and
// rings (a pool of 28, growing and gone in .7 s) where a streak meets the water, one in three or so. 300 s in, then every 9 to 14
// minutes (each try 40 to 70 s apart); clear weather, eve under .7, no ice, the camera within 44. The first shower near the view
// goes to the chronicle, with a message (once). Looks only: the hiss is not ported (its timer is kept), nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class PassingShower : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "tch1";         // «Мимо долины впервые проплыла тучка с дождиком»
        public const string SHOWER_T = "Мимо проплывает тучка и поливает дождиком";
        public const int N = 220, RN = 28;          // TCH_N, TCH_RN
        public const double RAD = 1.2, FALL = 6.5;  // TCH_R, TCH_V
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring, summer or early autumn, no winter, not the snow look
        public Func<double> Eve;                    // eve
        public Func<bool> Clear = () => true;       // weather.cur is 'clear'
        public Func<bool> Iced = () => false;       // the ice shown and over .3
        public Func<double> WindS = () => 0, WindA = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public double? Above;                       // step U1136: how high over the highest ground below it the cloud floats, up and down with the land; null: always 3.4 over the place where the view was, as on the page

        // TCH
        public string St = "off";
        public double Cool = 300, T, Te = 64, X0, Z0, Dx = 1, Dz, Y0 = 3, Hiss, Cx, Cz;
        public int Ring, Visits;
        public bool Said;
        public sealed class Streak { public double R, A, F, Gy; public bool Ok; }   // tchP
        public sealed class Splash { public double X, Z, Y, T = 9; }               // tchRg
        public readonly Streak[] P = new Streak[N];
        public readonly Splash[] Rg = new Splash[RN];
        // drawn: the cloud while CloudShown at CloudAt [x, y, z (warped), turn, size]; NVeil veils at VeilAt [x, y, z, radius, height];
        // NStreaks streaks at StreakAt [x, y, z]; NRings rings at RingAt [x, y, z, size across]
        public bool CloudShown;
        public int NVeil, NStreaks, NRings;
        public readonly double[] CloudAt = new double[5];
        public readonly double[][] VeilAt = { new double[5], new double[5] }, StreakAt = new double[N][], RingAt = new double[RN][];
        readonly LandShape land; readonly Construction sites;

        public PassingShower(LandShape land, Construction sites, int seed = 221)
        {
            this.land = land; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < N; q++) { P[q] = new Streak(); StreakAt[q] = new double[3]; }
            for (int q = 0; q < RN; q++) { Rg[q] = new Splash(); RingAt[q] = new double[4]; }
            Scatter();
        }

        // the streaks' places in the disc and their first fall (drawn once as the page loads)
        public void Scatter()
        {
            foreach (var p in P) { p.R = RAD * Math.Sqrt(Rand()); p.A = Rand() * 6.283; p.F = Rand(); p.Gy = 0; p.Ok = false; }
        }

        // tchOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .7 && Clear() && !Iced() && CamDist() < 44;

        void Hide() { CloudShown = false; NVeil = NStreaks = NRings = 0; }

        // tchGround(x, z): the water's level over water, else the ground's
        double Ground(double x, double z, out bool wet)
        {
            int c = Guide.CellAt(land, x, z);
            wet = sites.WaterAt(c);
            return wet ? LandShape.WATER : land.StandY(x, z);
        }

        // tchStart(false)
        bool Start()
        {
            double px = CamPX(), pz = CamPZ(), fx = CamX() - px, fz = CamZ() - pz, fl = TerraMath.JsHypot(fx, fz), y0 = Math.Max(LandShape.WATER, land.StandY(CamX(), CamZ())) + 3.4;
            if (fl == 0) fl = 1;
            double[] best = null;
            for (int tr = 0; tr < 40; tr++)
            {
                double a = WindS() > .25 && tr < 20 ? WindA() + (Rand() - .5) * .5 : Rand() * 6.283, dx = Math.Sin(a), dz = Math.Cos(a), nx = -dz, nz = dx;
                double off = 2.2 + Rand() * 1.8; off *= Rand() < .5 ? 1 : -1;
                double mx = CamX() + nx * off, mz = CamZ() + nz * off, far = ((mx - CamX()) * fx + (mz - CamZ()) * fz) / fl;
                bool vis = true;
                foreach (double yy in new[] { y0, y0 - 3 })
                {
                    var v = Project(mx, yy, mz);
                    if (v[2] >= 1 || Math.Abs(v[0]) > .8 || Math.Abs(v[1]) > .82) vis = false;
                }
                if (!vis) continue;
                double k = -far + Math.Abs(Math.Abs(off) - 3);
                if (best == null || k < best[0]) best = new[] { k, mx - dx * 9, mz - dz * 9, dx, dz };
            }
            if (best == null) return false;
            St = "on"; T = 0; Te = 18 / .28; X0 = best[1]; Z0 = best[2]; Dx = best[3]; Dz = best[4]; Y0 = y0; Ring = 0; Hiss = 0;
            foreach (var p in P) p.Ok = false;
            foreach (var r in Rg) r.T = 9;
            Visits++;
            return true;
        }

        // updateTch332(dt, t)
        public void Update(double dt, double time)
        {
            if (St == "off")
            {
                if (dt > 0 && (Cool -= dt) <= 0) { Cool = 40 + Rand() * 30; if (Ok() && Start()) Cool = 540 + Rand() * 300; }
                Hide();
                return;
            }
            double t = T += dt, te = Te;
            if (t >= te) { St = "off"; Hide(); return; }
            double g = TerraMath.SStep(0, 4, t) * (1 - TerraMath.SStep(te - 4, te, t)), rk = TerraMath.SStep(4, 7, t) * (1 - TerraMath.SStep(te - 7, te - 4.5, t)),
                   cx = X0 + Dx * .28 * t, cz = Z0 + Dz * .28 * t, y0 = Y0;
            Cx = cx; Cz = cz;
            if (Above is double above)
            {
                double top = LandShape.WATER; for (int k = 0; k < 9; k++) top = Math.Max(top, Ground(cx + (k == 0 ? 0 : Math.Sin(k * .785) * RAD), cz + (k == 0 ? 0 : Math.Cos(k * .785) * RAD), out _));
                y0 = Y0 = t - dt <= 0 ? top + above : Y0 + (top + above - Y0) * Math.Min(1, dt * .7);
            }
            // the cloud
            CloudAt[0] = cx + TerraMath.Wdx(cx, cz); CloudAt[1] = y0; CloudAt[2] = cz + TerraMath.Wdz(cx, cz);
            CloudAt[3] = Math.Atan2(Dx, Dz) + .15 * Math.Sin(t * .13); CloudAt[4] = .4 + .6 * g;
            CloudShown = g > .01;
            // the veil and the streaks
            double gy0 = Ground(cx, cz, out _), hh = Math.Max(.5, y0 - gy0);
            int nv = 0;
            if (rk > .02)
                foreach (double r in new[] { 1, .72 })
                {
                    var v = VeilAt[nv++];
                    v[0] = cx + TerraMath.Wdx(cx, cz); v[1] = gy0 + hh / 2; v[2] = cz + TerraMath.Wdz(cx, cz); v[3] = r * RAD * rk; v[4] = hh;
                }
            NVeil = nv;
            int n = 0, nOn = (int)Math.Floor(N * rk);
            for (int q = 0; q < nOn; q++)
            {
                var p = P[q];
                double x = cx + Math.Sin(p.A) * p.R, z = cz + Math.Cos(p.A) * p.R;
                if (!p.Ok) { p.Gy = Ground(x, z, out _); p.Ok = true; }
                double H = Math.Max(.5, y0 - p.Gy);
                p.F += dt * FALL / H;
                if (p.F >= 1)
                {
                    p.F -= 1;
                    p.Gy = Ground(x, z, out bool wet);
                    if (wet && Rand() < .35) { var R = Rg[Ring++ % RN]; R.X = x; R.Z = z; R.Y = LandShape.WATER + .012; R.T = 0; }
                }
                double y = y0 - .05 - (y0 - .05 - p.Gy) * p.F;
                var s = StreakAt[n++];
                s[0] = x + TerraMath.Wdx(x, z); s[1] = y + .15; s[2] = z + TerraMath.Wdz(x, z);
            }
            NStreaks = n;
            int nr = 0;
            foreach (var R in Rg)
            {
                if (R.T >= .7) continue;
                R.T += dt;
                double k = R.T / .7, sc = .03 + .11 * k * (1 - .3 * k);
                var o = RingAt[nr++];
                o[0] = R.X + TerraMath.Wdx(R.X, R.Z); o[1] = R.Y; o[2] = R.Z + TerraMath.Wdz(R.X, R.Z); o[3] = sc;
            }
            NRings = nr;
            // the hiss's timer and the note
            double dv = TerraMath.JsHypot(cx - CamX(), cz - CamZ());
            if (dt > 0 && rk > .3 && dv < 6 && CamDist() < 38 && (Hiss -= dt) <= 0) { Hiss = 1.1; Voice.Hiss(this, 5200, 3600, 1.3, .022 * (1 - dv / 6) * rk, .3); }
            if (!Said && rk > .5 && dv < 7 && CamDist() < 40)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SHOWER_T, 3.2f);
            }
        }
    }
}
