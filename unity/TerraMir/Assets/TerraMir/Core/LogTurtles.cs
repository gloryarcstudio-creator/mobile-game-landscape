// Turtles on a log (step U217), the prototype's updateCrp329, in summer, by day (eve under .6), not in heavy rain or a storm,
// the wind under .9, with the camera within 44: 150 s in (each try 40 to 70 s apart; 420 to 720 s after a visit) two hundred
// random points 1 to 8 from the view are tried: on open water (no bridge, nothing on it, not hidden), nothing tall within 4 on
// the camera's side, on the screen, land within 3.5 (sixteen rays); of eight headings, those whose box (1.3 along, 1.6 across)
// is all water with its corners on the screen; the heading most across the view, near the view and near the bank wins. A log
// rises into view (1.5 s); four pond turtles (sizes 1, .86, .78, .55) swim up from both sides one after another and climb on,
// the three big ones bask in a row along the log, the smallest climbs onto the back of the biggest. At 31.5 s the little one
// teeters, at 33.6 it slides off and the others plop in after it (rings, drops); they surface further off (41 to 47 s), look
// about, swim back and climb on again, then bask until the view leaves (from 62 s) or 240 s pass, and sink away in 2 s. The
// first climb near the view gives a message (once), the first plop near the view goes to the chronicle, with a message. Looks
// only: the plop's sound is not ported (it still draws its chance close by), nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class LogTurtles : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "crp1";         // «Черепахи на бревне впервые попрыгали в воду одна за другой»
        public const string BASK_T = "Черепахи выбираются погреться на бревно у берега";
        public const string PLOP_T = "Малышка свалилась с бревна, и все черепахи бултыхнулись за ней";
        public const double S = 1.8, TOP = .09;     // CRP_S, CRP_TOP
        public static readonly double[] SZ = { 1, .86, .78, .55 }, U0 = { -.55, .05, .6, -.55 }, SD = { 1, -1, 1, -1 }, S0 = { 1.5, 4, 6.5, 11.5 },
            D = { 34.5, 35, 35.4, 33.6 }, DS = { 1, -1, 1, -1 }, R = { 43, 41, 45, 47 };
        public static readonly double[][] PU = { new[] { -1.1, 1.2 }, new[] { .7, -1.15 }, new[] { 1.15, 1.05 }, new[] { -.35, -1.3 } };
        public static readonly double[][] HIP = { new[] { .065, .016, .07, -.5 }, new[] { -.065, .016, .07, Math.PI + .5 }, new[] { .06, .016, -.07, .6 }, new[] { -.06, .016, -.07, Math.PI - .6 } };
        public static readonly string[] PH = { "off", "bask", "swim", "climb", "turn", "teeter", "plop", "under", "peek" };
        public const int BASK = 0, SWIM = 1, CLIMB = 2, TUCK = 3;   // the legs
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WindS = () => .5;       // wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a turtle's pose: along the log, across it, over the water, heading (0 along +u), pitch, roll, legs, neck pitch and reach,
        // head turn, phase
        public sealed class Pose { public double U, W, Y, H, Rx, Rz, Np, Ne, Hy; public int Leg; public string Ph; }

        // CRP
        public string St = "off";
        public double Cool = 150, T, Te, Px, Pz, A, Dx, Dz = 1, Sh;
        public bool Said, Said2;
        public int Visits;
        public readonly string[] Ph = { "off", "off", "off", "off" };
        public readonly double[][] Q = { new double[3], new double[3], new double[3], new double[3] };   // x, y (-99 when not shown), z
        readonly List<double[]> sp = new List<double[]>();                 // the drops: x, z, born, angle, reach, lift
        // drawn: the log while LogShown at LogAt [x, y, z (warped), turn]; the first Shown of Body [x, y, z (warped), pitch, turn, roll,
        // size, neck reach, head turn, neck pitch, the four legs' turns, the legs' squash]; the drops [x, y, z, size]
        public bool LogShown;
        public readonly double[] LogAt = new double[4];
        public int Shown;
        public readonly double[][] Body = { new double[15], new double[15], new double[15], new double[15] };
        public readonly List<double[]> DropAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public LogTurtles(LandShape land, Lands lands, Construction sites, int seed = 217)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public int Drops => sp.Count;

        // crpOk() (summer: no ice, no snow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .2) && WindS() < .9 && CamDist() < 44;

        // crpWet(x, z): open water with nothing on it, not hidden, no bridge
        bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return sites.WaterAt(c) && !lands.Hidden(c) && land.BridgeAt[c] == 0 && land.Obj[c] == 0;
        }

        // crpClear(x, z): nothing tall within 4 of the spot on the camera's side
        bool Clear(double x, double z)
        {
            double vx = Math.Sin(CamYaw()), vz = Math.Cos(CamYaw());
            int i0 = (int)Math.Floor(x), j0 = (int)Math.Floor(z);
            for (int dj = -4; dj <= 4; dj++)
                for (int di = -4; di <= 4; di++)
                {
                    int i = i0 + di, j = j0 + dj;
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), o = land.Obj[c];
                    if (land.Bld[c] == 0 && o != Flora.T_TREE && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && o != Flora.T_BOULDER) continue;
                    double ex = i + .5 - x, ez = j + .5 - z, d = TerraMath.JsHypot(ex, ez);
                    if (d > 4.2 || d < .01) continue;
                    if ((ex * vx + ez * vz) / d > .35) return false;
                }
            return true;
        }

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // crpStart(false)
        bool Start()
        {
            double px = CamPX(), pz = CamPZ(), vx = CamX() - px, vz = CamZ() - pz, vl = TerraMath.JsHypot(vx, vz);
            if (vl == 0) vl = 1;
            bool found = false; double bk = 0, bx = 0, bz = 0, ba = 0, bsh = 0;
            for (int tr = 0; tr < 200; tr++)
            {
                double a0 = Rand() * 6.283, r0 = 1 + Rand() * 7, x = CamX() + Math.Sin(a0) * r0, z = CamZ() + Math.Cos(a0) * r0;
                if (!Wet(x, z) || !Clear(x, z)) continue;
                var v = Screen(x, LandShape.WATER, z);
                if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                double sh = 9;
                for (int q = 0; q < 16; q++)
                {
                    double b = q * .3927, sx = Math.Sin(b), sz = Math.Cos(b), d = .5;
                    while (d <= 3.5 && Wet(x + sx * d, z + sz * d)) d += .25;
                    if (d <= 3.5) sh = Math.Min(sh, d);
                }
                if (sh > 3.5) continue;
                for (int hh = 0; hh < 8; hh++)
                {
                    double a = hh * .3927, dx = Math.Sin(a), dz = Math.Cos(a);
                    bool ok = true;
                    for (double u = -1.3; u <= 1.31 && ok; u += .325)
                        for (double w = -1.6; w <= 1.61; w += .4)
                            if (!Wet(x + dx * u - dz * w, z + dz * u + dx * w)) { ok = false; break; }
                    if (!ok) continue;
                    bool vis = true;
                    foreach (var cw in new[] { new[] { -1.3, -1.3 }, new[] { 1.3, -1.3 }, new[] { -1.3, 1.3 }, new[] { 1.3, 1.3 } })
                    {
                        var e = Screen(x + dx * cw[0] - dz * cw[1], LandShape.WATER, z + dz * cw[0] + dx * cw[1]);
                        if (e[2] >= 1 || Math.Abs(e[0]) > .85 || Math.Abs(e[1]) > .8) vis = false;
                    }
                    if (!vis) continue;
                    double k = Math.Abs((dx * vx + dz * vz) / vl) * 3 + TerraMath.JsHypot(x - CamX(), z - CamZ()) * .4 + sh * .3;
                    if (!found || k < bk) { found = true; bk = k; bx = x; bz = z; ba = a; bsh = sh; }
                }
            }
            if (!found) return false;
            St = "on"; T = 0; Te = 0; Px = bx; Pz = bz; A = ba; Dx = Math.Sin(ba); Dz = Math.Cos(ba); Sh = bsh; Said2 = false; sp.Clear();
            for (int k = 0; k < 4; k++) Ph[k] = "off";
            Visits++;
            return true;
        }

        static bool Cross(double t0, double t1, double te) => t0 < te && t1 >= te;   // crpX
        static double Head0(double du, double dw) => Math.Atan2(-dw, du);           // crpH0

        // the pose's climb(t0, sd2, pu, pw): swim from (pu, pw) to the log, climb on, turn along it; false once settled
        static bool Climb(Pose p, double t, double t0, double sd2, double pu, double pw, double uk, double top, double yw)
        {
            if (t < t0 + 4)
            {
                double q = TerraMath.SStep(t0, t0 + 4, t), tu = uk, tw = sd2 * .2;
                p.U = pu + (tu - pu) * q; p.W = pw + (tw - pw) * q; p.Y = yw - .08 * (1 - TerraMath.SStep(t0, t0 + .6, t));
                double hv = Head0(tu - pu, tw - pw);
                p.H = hv + ((sd2 * Math.PI / 2 - hv + Math.PI * 3) % (Math.PI * 2) - Math.PI) * TerraMath.SStep(t0 + 3, t0 + 4, t);
                p.Leg = SWIM; p.Np = -.35; p.Ne = .6; p.Hy = 0; p.Ph = "swim";
                return true;
            }
            if (t < t0 + 5.8)
            {
                double q = (t - t0 - 4) / 1.8;
                p.W = sd2 * .2 * (1 - TerraMath.SStep(0, 1, q)); p.Y = yw + (top - yw) * TerraMath.SStep(.1, .85, q); p.Rx = -.6 * Math.Sin(Math.PI * Math.Min(1, q * 1.15));
                p.H = sd2 * Math.PI / 2; p.Leg = CLIMB; p.Np = -.2; p.Ne = .7; p.Hy = 0; p.Ph = "climb";
                return true;
            }
            if (t < t0 + 7.3)
            {
                p.H = sd2 * Math.PI / 2 * (1 - TerraMath.SStep(t0 + 5.8, t0 + 7.3, t)); p.Leg = CLIMB; p.Ne = .7 + .3 * TerraMath.SStep(t0 + 5.8, t0 + 7.3, t); p.Hy = 0; p.Ph = "turn";
                return true;
            }
            p.Ne = 1;
            return false;
        }

        // crpPose(k, t): null before the turtle comes
        public Pose PoseAt(int k, double t)
        {
            double sz = SZ[k], yw = -.05 * S * sz, top = k == 3 ? TOP + .078 * S : TOP, uk = U0[k], sd = SD[k], s = S0[k], m = ReducedMotion ? .3 : 1;
            var p = new Pose { U = uk, W = 0, Y = top, H = 0, Rx = 0, Rz = 0, Leg = BASK, Np = 0, Ne = 1, Hy = .35 * Math.Sin(t * .4 + k * 1.9) * m, Ph = "bask" };
            if (t < s) return null;
            if (t < D[k])
            {
                Climb(p, t, s, sd, uk + ((k & 1) != 0 ? -.3 : .3), sd * 1.5, uk, top, yw);
                if (k == 3 && t > 31.5 && t < D[k]) { p.Rz = .3 * TerraMath.SStep(31.5, 33.6, t) * Math.Sin((t - 31.5) * 10) * m; p.Ph = "teeter"; }
            }
            else if (t < D[k] + .4)
            {
                double q = (t - D[k]) / .4, ds = DS[k];
                p.W = ds * .45 * q; p.Y = top - (top - (yw - .12)) * q * q; p.Rz = ds * (k == 3 ? 1.3 : 1.1) * q; p.Rx = .3 * q; p.Leg = TUCK; p.Ne = .3; p.Ph = "plop";
            }
            else if (t < R[k]) return new Pose { U = uk, W = DS[k] * .45, Y = -1, H = 0, Rx = 0, Rz = 0, Leg = TUCK, Np = 0, Ne = 0, Hy = 0, Ph = "under" };
            else
            {
                double pu = PU[k][0], pw = PU[k][1], rk = R[k];
                if (t < rk + 3)
                {
                    p.U = pu; p.W = pw; p.Y = -.072 * S * sz - .1 * (1 - TerraMath.SStep(rk, rk + .5, t)); p.Rx = -.25; p.Np = -.9; p.Ne = 1; p.Hy = .7 * Math.Sin((t - rk) * 1.6) * m;
                    p.Leg = TUCK; p.H = Head0(uk - pu, -pw); p.Ph = "peek";
                }
                else Climb(p, t, rk + 3, Math.Sign(pw), pu, pw, uk, top, yw);
            }
            if (p.Ph == "bask" && k == 3) p.Hy *= .6;
            return p;
        }

        void Hide() { LogShown = false; Shown = 0; DropAt.Clear(); }

        // updateCrp329(dt, time)
        public void Update(double dt, double time)
        {
            if (St == "off")
            {
                if (dt > 0 && (Cool -= dt) <= 0) { Cool = 40 + Rand() * 30; if (Ok() && Start()) Cool = 420 + Rand() * 300; }
                Hide();
                return;
            }
            double t0 = T, t = T += dt, WL = LandShape.WATER, dx = Dx, dz = Dz;
            if (Te == 0 && t > 62)
            {
                var v = Screen(Px, WL, Pz);
                if (t > 240 || !Ok() || v[2] >= 1 || Math.Abs(v[0]) > 1.1 || Math.Abs(v[1]) > 1.1 || CamDist() > 44) Te = t;
            }
            if (Te != 0 && t > Te + 2) { St = "off"; for (int k = 0; k < 4; k++) Ph[k] = "off"; sp.Clear(); Hide(); return; }
            double gl = TerraMath.SStep(0, 1.5, t) * (Te != 0 ? 1 - TerraMath.SStep(Te, Te + 2, t) : 1), fy = -.12 * (1 - gl);
            LogAt[0] = Px + TerraMath.Wdx(Px, Pz); LogAt[1] = WL + .005 + fy; LogAt[2] = Pz + TerraMath.Wdz(Px, Pz); LogAt[3] = A; LogShown = true;
            int nb = 0;
            for (int k = 0; k < 4; k++)
            {
                var p = PoseAt(k, t);
                if (p == null || p.Y <= -1) { Ph[k] = p != null ? p.Ph : "off"; Q[k][1] = -99; continue; }
                Ph[k] = p.Ph;
                double x = Px + dx * p.U - dz * p.W, z = Pz + dz * p.U + dx * p.W, sc = S * SZ[k];
                Q[k][0] = x; Q[k][2] = z; Q[k][1] = WL + p.Y + fy;
                var b = Body[nb++];
                b[0] = x + TerraMath.Wdx(x, z); b[1] = WL + p.Y + fy * 1.5; b[2] = z + TerraMath.Wdz(x, z); b[3] = p.Rx; b[4] = A + p.H; b[5] = p.Rz; b[6] = sc; b[7] = p.Ne; b[8] = p.Hy; b[9] = p.Np;
                b[14] = 1;
                for (int l = 0; l < 4; l++)
                {
                    double an = HIP[l][3];
                    if (p.Leg == SWIM || p.Leg == CLIMB)
                    {
                        double f = p.Leg == SWIM ? 5 : 8, amp = p.Leg == SWIM ? .5 : .6;
                        an += amp * Math.Sin(t * f + ((l == 0 || l == 3) ? 0 : Math.PI) + k) * (ReducedMotion ? .4 : 1);
                    }
                    else if (p.Leg == BASK) { if (l == 2) an = 1.35; else if (l == 3) an = Math.PI - 1.35; }
                    else b[14] = .45;
                    b[10 + l] = an;
                }
            }
            Shown = nb;
            if (dt > 0)
                for (int k = 0; k < 4; k++)
                {
                    double ds = DS[k], e = D[k] + .4;
                    if (Cross(t0, t, e))
                    {
                        double u = U0[k], w = ds * .45, x = Px + dx * u - dz * w, z = Pz + dz * u + dx * w;
                        Ripple?.Invoke(x, z);
                        if (NearCam != null && NearCam(Guide.CellAt(land, Px, Pz))) { this.Beep(300 + Rand() * 60, .12, .035, "sine", 140); this.Hiss(1800, 500, .2, .035, .7); }
                        for (int q = 0; q < 6; q++) sp.Add(new[] { x, z, t, Rand() * 6.283, .08 + Rand() * .2, .6 + Rand() * .5 });
                    }
                    if (Cross(t0, t, e + .35))
                    {
                        double u = U0[k], w = ds * .5;
                        Ripple?.Invoke(Px + dx * u - dz * w, Pz + dz * u + dx * w);
                    }
                    if (Cross(t0, t, R[k] + .1))
                    {
                        double u = PU[k][0], w = PU[k][1];
                        Ripple?.Invoke(Px + dx * u - dz * w, Pz + dz * u + dx * w);
                    }
                }
            DropAt.Clear();
            int n = 0;
            for (int q = sp.Count - 1; q >= 0; q--)
            {
                var d = sp[q];
                double tau = t - d[2];
                if (tau > .45) { sp.RemoveAt(q); continue; }
                if (tau < 0 || n >= 24) continue;
                double r = d[4] * tau / .45, xx = d[0] + Math.Sin(d[3]) * r, zz = d[1] + Math.Cos(d[3]) * r, yy = WL + d[5] * tau - 3.6 * tau * tau;
                if (yy < WL - .01) continue;
                DropAt.Add(new[] { xx + TerraMath.Wdx(xx, zz), yy, zz + TerraMath.Wdz(xx, zz), 1 - tau / .6 });
                n++;
            }
            bool near = NearCam != null && NearCam(Guide.CellAt(land, Px, Pz)) && CamDist() < 40;
            if (!Said && Cross(t0, t, 6.5) && near) { Said = true; Toast?.Invoke(BASK_T, 3.2f); }
            if (!Said2 && Cross(t0, t, 34.6) && near)
            {
                Said2 = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(PLOP_T, 3.4f);
            }
        }
    }
}
