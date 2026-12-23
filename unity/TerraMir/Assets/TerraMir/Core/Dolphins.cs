// The dolphins (step U173), the prototype's updateDolph77 in summer: by day (the evening short of .5, no rain over .3, the
// camera closer than 46) a pod of three comes now and then (the first after 40 s, then every 70 to 140 s; 15 s on when no
// place is found): somewhere in open water within 16 of the camera's target and on screen, along a straight run of 9 or more
// through water (no land within a cell either side). They swim it at 1.3 a second in a loose line, rising in and sinking out
// at the ends, and leap now and then (.95 s each) with a splash of ripples and drops as they go in and come out. The first
// time the chronicle notes it, with a message. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Dolphin
    {
        public double Lat, Lag, Jt, U = -1, Ph;   // to the side of the run, behind the first, until the next leap, how far through a leap (-1: none), bob phase
    }

    public sealed class DolphinPod
    {
        public double X0, Z0, Dx, Dz, S, L;        // where the run starts, its way, how far along, its length
        public bool Said;
    }

    public sealed class Dolphins : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const int N = 3;                    // DLP_N
        public const double SCALE = 1.35, SPEED = 1.3;
        public const string CHRON = "dlp1";        // «В море у долины впервые играли дельфины»
        public const string PLAY = "В море играют дельфины";
        public Func<double> Rand;                  // Math.random
        public Func<double> Eve;                   // eve
        public Func<double> RainK;                 // weather.k while it rains, else 0
        public Func<double> CamX, CamZ, CamDist;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;      // ripple(x, z)
        public Drops Drops;                        // rbDrop
        public bool ReducedMotion;                 // reducedMotion: low leaps, no bob, no drops
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public DolphinPod Pod;                     // dlpPod
        public double T = 40;                      // dlpT
        public int Launches, Jumps;                // dlpN, dlpJumps
        public readonly List<Dolphin> List = new List<Dolphin>();   // dlps
        public int Shown;                          // dlpM.count
        public double AtX, AtY, AtZ;               // dlpAt: the pod's middle
        public readonly double[][] At = new double[N][];           // this frame's dolphins: where (x, y, z), the pitch, the turn
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Dolphins(LandShape land, Lands lands, Construction sites, int seed = 173)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[5];
        }

        // dlpOk(), summer in the green valley
        public bool Ok() => (Eve != null ? Eve() : 0) < .5 && !((RainK != null ? RainK() : 0) > .3) && (CamDist != null ? CamDist() : 99) < 46;

        // dlpWet(x, z): the cell and the eight round it are water out of the fog, away from the map's edge
        public bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (i < 1 || j < 1 || i > land.W - 2 || j > land.H - 2) return false;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                {
                    int c = land.Idx(i + a, j + b);
                    if (!sites.WaterAt(c) || lands.Hidden(c)) return false;
                }
            return true;
        }

        // dlpSpot(): forty tries at a wet point within 16 of the camera's target, on screen and in open water, with the longest
        // run (9 or more) of eight ways through it
        public DolphinPod Spot(double wl)
        {
            for (int q = 0; q < 40; q++)
            {
                double a = Rand() * 6.283, d = Rand() * 16, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!Wet(x, z)) continue;
                var v = Project != null ? Project(x, wl, z) : new double[3];
                if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .6) continue;
                if (!sites.OpenWater(land.Idx((int)Math.Floor(x), (int)Math.Floor(z)))) continue;
                DolphinPod best = null; double h0 = Rand() * 6.283;
                for (int r = 0; r < 8; r++)
                {
                    double h = h0 + r * .785, dx = Math.Sin(h), dz = Math.Cos(h), f = 0, bk = 0;
                    while (f < 7 && Wet(x + dx * (f + .5), z + dz * (f + .5))) f += .5;
                    while (bk < 7 && Wet(x - dx * (bk + .5), z - dz * (bk + .5))) bk += .5;
                    if (f + bk >= 9 && (best == null || f + bk > best.L)) best = new DolphinPod { X0 = x - dx * bk, Z0 = z - dz * bk, Dx = dx, Dz = dz, S = 0, L = f + bk };
                }
                if (best != null) return best;
            }
            return null;
        }

        // dlpLaunch()
        public bool Launch(double wl)
        {
            var P = Spot(wl);
            if (P == null) return false;
            Pod = P; List.Clear();
            for (int k = 0; k < N; k++) List.Add(new Dolphin { Lat = (k - 1) * .38 + (Rand() - .5) * .1, Lag = k * .55 + Rand() * .2, Jt = .4 + k * .5 + Rand() * .5, U = -1, Ph = Rand() * 6 });
            Launches++;
            return true;
        }

        // nearCam(cellAt(x, z))
        bool Close(double x, double z) => CamX != null && TerraMath.JsHypot(Math.Floor(x) + .5 - CamX(), Math.Floor(z) + .5 - CamZ()) < 12 && (CamDist == null || CamDist() < 40);

        // dlpSplash(x, z): two ripples and eight drops thrown up and out
        public void Splash(double x, double z, double wl)
        {
            Ripple?.Invoke(x, z); Ripple?.Invoke(x + .1, z - .07);
            if (ReducedMotion) return;
            for (int k = 0; k < 8; k++)
            {
                double a = Rand() * 6.283, sp = .15 + Rand() * .35;
                double vy = 0;
                if (Drops != null) Drops.Add(x + Math.Sin(a) * .05, wl + .03, z + Math.Cos(a) * .05, Math.Sin(a) * sp, Math.Cos(a) * sp, wl);
                vy = .8 + Rand() * .9;
                if (Drops != null) Drops.List[Drops.List.Count - 1].Vy = vy;
            }
        }

        // updateDolph77(dt, t) with the water's level now (water.position.y)
        public void Update(double dt, double t, double wl)
        {
            bool ok = Ok();
            if (Pod == null)
            {
                Shown = 0;
                if (ok && (T -= dt) <= 0 && !Launch(wl)) T = 15;
                return;
            }
            var P = Pod; double ry = Math.Atan2(P.Dx, P.Dz), ax = 0, az = 0; P.S += dt * SPEED; int n = 0;
            foreach (var q in List)
            {
                double s = P.S - q.Lag;
                if (s < 0 || s > P.L) { q.U = -1; continue; }
                double x = P.X0 + P.Dx * s + P.Dz * q.Lat, z = P.Z0 + P.Dz * s - P.Dx * q.Lat;
                if (!sites.WaterAt(Guide.CellAt(land, x, z))) { q.U = -1; continue; }
                double e = Math.Min(1, Math.Min(s / 1.2, (P.L - s) / 1.2)), y = wl - .06 - (1 - e) * .3 + (ReducedMotion ? 0 : Math.Sin(t * 2.2 + q.Ph) * .012), pitch = 0;
                if (q.U < 0 && ok && s > 1.2 && s < P.L - 1.6 && (q.Jt -= dt) <= 0)
                {
                    q.U = 0; Splash(x, z, wl); Jumps++;
                    if (Close(x, z)) { this.Beep(1900, .09, .005, "sine", 2700); this.Beep(320, .2, .008, "sine", 130); }
                    if (!P.Said) { P.Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(PLAY, 3.2f); }
                }
                if (q.U >= 0)
                {
                    q.U += dt / .95;
                    if (q.U >= 1) { q.U = -1; q.Jt = 1 + Rand() * 1.2; Splash(x, z, wl); }
                    else
                    {
                        double H = (ReducedMotion ? .22 : .46) + .1;
                        y = wl - .1 + Math.Sin(Math.PI * q.U) * H; pitch = -Math.Atan2(H * Math.PI * Math.Cos(Math.PI * q.U) / .95, SPEED);
                    }
                }
                var A = At[n++];
                A[0] = x + TerraMath.Wdx(x, z); A[1] = y; A[2] = z + TerraMath.Wdz(x, z); A[3] = pitch; A[4] = ry;
                ax += x; az += z;
            }
            Shown = n;
            if (n > 0) { AtX = ax / n; AtY = wl; AtZ = az / n; }
            if (P.S > P.L + 1.6) { Pod = null; T = 70 + Rand() * 70; }
        }
    }
}
