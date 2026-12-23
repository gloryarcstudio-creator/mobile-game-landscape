// A waterspout (step U227), the prototype's updateVsm282, a looks-only effect: in summer, by day (eve under .65), with no storm
// over .2, not the snow look, the camera within 60: 240 s in (each try 40 s apart; 700 to 1100 s after a visit) a navigable water
// cell 3.5 to 11 from the view and beyond it (away from the camera), with a disc of radius 2.2 round it and 3 cells downwind all
// water, its foot and its top (4.2 up) on the screen; the one nearest 7 away (with a little of the cell's hash) wins. The foot
// drifts downwind at .1 a second; the axis bends (the top trails the wind, a slow sway) and the radius grows from .13 at the water
// to .73 under the cloud, functions of the scene clock T. States: form 4 (a dark cloud of 6 puffs gathers, the funnel comes down
// from it), spin 26 (a spray sheath and rings at the foot, 40 streaks spiral up), rope 5 (it thins and lifts), clear 3 (the cloud
// melts); it ropes out early when the water ahead ends. The first spin near the view goes to the chronicle, with a message (once
// a visit). The roar is not ported (its timer is kept); nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Waterspout : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "vsm1";         // «Над морем впервые прошёл водяной смерч»
        public const string SPOUT_T = "Над морем водяной смерч!";
        public const int NSEG = 16, NS = 40;        // VSM_N, VSM_S
        public const double HT = 4.2;               // VSM_H
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // summer or early autumn, no winter
        public Func<bool> SnowLook = () => false;   // biome 'snow'
        public Func<double> Eve;                    // eve
        public Func<double> StormK;                 // weather.k while it storms, else 0
        public Func<double> WindA = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Streak { public double H0, V, Th, W, A, O, Hh, S; }
        public readonly List<Streak> P = new List<Streak>();   // VSM_P, drawn at page load
        // VSM
        public string St = "off";
        public double Cool = 240, U, Dur = 1, X, Z, Wx, Wz = 1, Ph, T, Rum;
        public int Visits;
        public bool Said;
        // drawn: NSegs funnel pieces at SegAt [x, y, z, the turn as a quaternion x, y, z, w (three.js, setFromUnitVectors from up),
        // radius, height]; NStreaks streaks at StreakAt [x, y, z, turn, size]; NSpray drops at SprayAt [x, y, z, size]; NRings rings at
        // RingAt [x, y, z, size]; NClouds puffs at CloudAt [x, y, z, turn, size x, y, z]
        public int NSegs, NStreaks, NSpray, NRings, NClouds;
        public double Low, Thin = 1;                  // step U743: the funnel hangs down to this height (0 the water, 1 the cloud), so thin
        public readonly double[][] SegAt = new double[NSEG][], StreakAt = new double[NS][], SprayAt = new double[24][], RingAt = new double[3][], CloudAt = new double[6][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Waterspout(LandShape land, Lands lands, Construction sites, int seed = 227)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NSEG; k++) SegAt[k] = new double[9];
            for (int k = 0; k < NS; k++) StreakAt[k] = new double[5];
            for (int k = 0; k < 24; k++) SprayAt[k] = new double[4];
            for (int k = 0; k < 3; k++) RingAt[k] = new double[4];
            for (int k = 0; k < 6; k++) CloudAt[k] = new double[7];
            Scatter();
        }

        // the streaks' and the spray's draws, as the page makes VSM_P when it loads
        public void Scatter()
        {
            P.Clear();
            for (int q = 0; q < NS; q++)
            {
                var p = new Streak { H0 = Rand() };
                p.V = .12 + Rand() * .1; p.Th = Rand() * 6.283; p.W = 2 + Rand() * 1.5; p.A = Rand() * 6.283; p.O = Rand(); p.Hh = .25 + Rand() * .35; p.S = Rand() * .5;
                P.Add(p);
            }
        }

        // vsmOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .65 && !((StormK != null ? StormK() : 0) > .2) && !SnowLook() && CamDist() < 60;

        // gagWet(x, z)
        bool Wet(double x, double z) { int c = Guide.CellAt(land, x, z); return sites.Navigable(c) && !lands.Hidden(c); }

        // vsmAxis(h, T): the axis at height h (0 the water, 1 the cloud)
        public double[] Axis(double h, double T)
        {
            double p = Ph, b = h * h, h15 = Math.Pow(h, 1.5), wv = .24 * h * (1 - h);
            return new[] { X - Wx * .9 * b + Math.Sin(T * .31 + p) * .45 * h15 + Math.Sin(h * 5 + T * .8) * wv, Z - Wz * .9 * b + Math.Cos(T * .27 + p * 1.3) * .45 * h15 + Math.Cos(h * 5 + T * .7) * wv };
        }

        // vsmR(h, T)
        public static double Radius(double h, double T) => .13 + .035 * Math.Sin(h * 18 - T * 5) * (1 - h) + .6 * h * h * h;

        // vsmSite(false)
        double[] Site()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, wx = Math.Sin(WindA()), wz = Math.Cos(WindA()), wl = WaterY(), bk = 1e9;
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double[] best = null;
            for (int j = cj - 11; j <= cj + 11; j++)
                for (int i = ci - 11; i <= ci + 11; i++)
                {
                    if (!land.Inb(i, j) || !sites.Navigable(land.Idx(i, j))) continue;
                    double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - CamX(), z - CamZ());
                    if (d < 3.5 || d > 11) continue;
                    if ((x - CamX()) * -u0 + (z - CamZ()) * -u1 < 1) continue;
                    bool ok = Wet(x, z);
                    foreach (double r in new[] { 1.1, 2.2 }) for (int a = 0; a < 8 && ok; a++) if (!Wet(x + Math.Cos(a * .785) * r, z + Math.Sin(a * .785) * r)) ok = false;
                    for (int k = 1; k <= 3 && ok; k++) if (!Wet(x + wx * k, z + wz * k)) ok = false;
                    if (!ok) continue;
                    bool vis = true;
                    foreach (double y in new[] { wl, wl + HT })
                    {
                        var v = Project(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z));
                        if (v[2] >= 1 || Math.Abs(v[0]) > .8 || v[1] < -.85 || v[1] > .85) vis = false;
                    }
                    if (!vis) continue;
                    double kk = Math.Abs(d - 7) + TerraMath.Hash(i + 5, j + 17) * 1.5;
                    if (kk < bk) { bk = kk; best = new[] { x, z, wx, wz }; }
                }
            return best;
        }

        void Set(string st, double dur) { St = st; U = 0; Dur = dur; }

        // vsmStart(false)
        bool Start()
        {
            var p = Site();
            if (p == null) return false;
            X = p[0]; Z = p[1]; Wx = p[2]; Wz = p[3]; Ph = Rand() * 6.283; T = 0; Visits++; Said = false; Rum = 0; Set("form", 4);
            return true;
        }

        // vsmEnd()
        void End() { St = "off"; Cool = Math.Max(Cool, 600); NSegs = NStreaks = NSpray = NRings = NClouds = 0; }

        // updateVsm282(dt, t)
        public void Update(double dt, double time)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700 + Rand() * 400; }
                return;
            }
            U += dt;
            T += dt * (ReducedMotion ? .5 : 1);
            if (St == "spin" || St == "rope") { X += Wx * .1 * dt; Z += Wz * .1 * dt; }
            double e = Math.Min(1, U / Dur);
            if (St == "spin" && (!Wet(X + Wx * .6, Z + Wz * .6) || !Ok() && e > .3)) { Set("rope", 5); e = 0; }
            if (e >= 1)
            {
                if (St == "form") Set("spin", 26); else if (St == "spin") Set("rope", 5); else if (St == "rope") Set("clear", 3); else { End(); return; }
                e = 0;
            }
            string st = St; double TT = T, wl = WaterY();
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 18 && CamDist() < 60 && !ReducedMotion;
            double low = 1, thin = 1, cl = 1;
            if (st == "form") { cl = TerraMath.SStep(0, .4, e); low = 1 - TerraMath.SStep(.35, 1, e); }
            else if (st == "spin") low = 0;
            else if (st == "rope") { low = TerraMath.SStep(.25, 1, e); thin = 1 - .6 * TerraMath.SStep(0, .6, e); }
            else cl = 1 - e;
            Low = low; Thin = thin;
            double foot = 1 - TerraMath.SStep(0, .12, low);
            int n = 0;
            if (low < .999)
                for (int i = 0; i < NSEG; i++)
                {
                    double h1 = (i + 1) / (double)NSEG;
                    if (h1 <= low + 1e-4) continue;
                    double h0 = Math.Max(i / (double)NSEG, low);
                    var a0 = Axis(h0, TT); var a1 = Axis(h1, TT);
                    double ax = a0[0] + TerraMath.Wdx(a0[0], a0[1]), ay = wl + h0 * HT, az = a0[1] + TerraMath.Wdz(a0[0], a0[1]);
                    double bx = a1[0] + TerraMath.Wdx(a1[0], a1[1]) - ax, by = wl + h1 * HT - ay, bz = a1[1] + TerraMath.Wdz(a1[0], a1[1]) - az;
                    double L = Math.Sqrt(bx * bx + by * by + bz * bz), f = 1 / Math.Max(1e-4, L);
                    bx *= f; by *= f; bz *= f;
                    // Quaternion.setFromUnitVectors((0, 1, 0), b)
                    double qx, qy, qz, qw, rr = by + 1;
                    if (rr < 2.220446049250313e-16) { qx = 0; qy = 0; qz = 1; qw = 0; }
                    else { qx = bz; qy = 0 * bx - 0 * bz; qz = 0 * by - 1 * bx; qw = rr; }
                    double ql = Math.Sqrt(qx * qx + qy * qy + qz * qz + qw * qw);
                    if (ql == 0) { qx = qy = qz = 0; qw = 1; } else { ql = 1 / ql; qx *= ql; qy *= ql; qz *= ql; qw *= ql; }
                    double r = Radius((h0 + h1) / 2, TT) * thin;
                    var o = SegAt[n++];
                    o[0] = ax + bx * (L / 2); o[1] = ay + by * (L / 2); o[2] = az + bz * (L / 2); o[3] = qx; o[4] = qy; o[5] = qz; o[6] = qw; o[7] = r; o[8] = L * 1.1;
                }
            NSegs = n;
            int ns = 0;
            if (low < .999)
                foreach (var p in P)
                {
                    double h = (p.H0 + TT * p.V) % 1;
                    if (h < low) continue;
                    double th = p.Th + TT * p.W * (1.6 - h), r = Radius(h, TT) * thin * 1.08;
                    var A = Axis(h, TT); double qx = A[0] + Math.Cos(th) * r, qz = A[1] + Math.Sin(th) * r;
                    var o = StreakAt[ns++];
                    o[0] = qx + TerraMath.Wdx(qx, qz); o[1] = wl + h * HT; o[2] = qz + TerraMath.Wdz(qx, qz); o[3] = -th - Math.PI / 2; o[4] = 1 + h * 2.2;
                }
            NStreaks = ns;
            int np = 0, nr = 0;
            if (foot > .02)
            {
                for (int q = 0; q < 24; q++)
                {
                    var p = P[q]; double tau = (TT * (.5 + p.V * 2) + p.O) % 1, a = p.A + TT * 1.8, rad = .18 + .55 * tau, x = X + Math.Cos(a) * rad, z = Z + Math.Sin(a) * rad;
                    var o = SprayAt[np++];
                    o[0] = x + TerraMath.Wdx(x, z); o[1] = wl + .04 + p.Hh * Math.Sin(Math.PI * tau); o[2] = z + TerraMath.Wdz(x, z); o[3] = Math.Max(.001, (1.2 - tau) * foot * (.8 + p.S));
                }
                for (int j = 0; j < 3; j++)
                {
                    double tau = (TT * .45 + j / 3.0) % 1;
                    var o = RingAt[nr++];
                    o[0] = X + TerraMath.Wdx(X, Z); o[1] = wl + .012; o[2] = Z + TerraMath.Wdz(X, Z); o[3] = Math.Max(.001, (1 + tau * 2.5) * foot);
                }
            }
            NSpray = np; NRings = nr;
            int nc = 0;
            if (cl > .01)
            {
                var C = Axis(1, TT);
                for (int k = 0; k < 6; k++)
                {
                    double a = k * 1.26 + Ph + TT * .05, rr = k != 0 ? 1.15 : 0, x = C[0] + Math.Cos(a) * rr, z = C[1] + Math.Sin(a) * rr;
                    var o = CloudAt[nc++];
                    o[0] = x + TerraMath.Wdx(x, z); o[1] = wl + HT + .25 + (k != 0 ? -.05 : .1); o[2] = z + TerraMath.Wdz(x, z); o[3] = a;
                    o[4] = (k != 0 ? 1.15 : 1.7) * cl; o[5] = (k != 0 ? .45 : .55) * cl; o[6] = (k != 0 ? 1.05 : 1.5) * cl;
                }
            }
            NClouds = nc;
            if (near && low < .9 && (Rum -= dt) <= 0) { Rum = 1.1; this.Hiss(320, 190, 1.5, .02 * (1 - low), 1.1); }
            if (!Said && st == "spin" && e > .03 && NearCam != null && NearCam(Guide.CellAt(land, X, Z)))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SPOUT_T, 3.2f);
            }
        }
    }
}
