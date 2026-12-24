// Tapirs bathing on the Far land sea shore (step U278), the prototype's updateTpr399 (TPR, tprFlat, tprY, tprSite, tprGo, tprCome,
// tprSplash): while the Far land is open, before late evening (eve < .9), without rain over .3 and the camera under 34, the shore
// point within 14 of the view (its bathing spot on water); they fade in and out. The shore (looked for every 3 s while they are
// away, when there is none or the view is 14 away, and it has faded): sea edges within 10 of the view (not the capybaras' lake)
// whose land cell is the Far land's free meadow, with water .3, .7 and 1.2 out: the shore spot .25 onto land, the bathing spot .7
// into the water, a start 3.2 (or 2.4) inland with a clear, level walk to the shore, room for the calf .6 to each side, 4 or more
// from the ibises' patch and 2 from the capuchins' anvil. They stay away 25–45 s (2–4 s at first), then come: they appear at the
// start (.6 s), the mother walks .35 a second to the shore, then .25 into the water, bathes 12–16 s (ducking every 3–4 s: ripples,
// a splash and a snort) while the striped calf trots .7 a second along the waterline, splashing; then they walk back and fade. The
// mother 1.1 times her size, the calf .62. The chronicle and a message on the first bath near the view. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Tapirs
    {
        public const string CHRON = "tpr399";       // «На берег Дальней земли вышла купаться самка тапира с полосатым детёнышем»
        public const string SEEN_T = "Тапиры пришли искупаться";
        public const int DROPS = 18;
        public const double MOTHER_S = 1.1, CALF_S = .62;
        public static readonly string[] STATES = { "away", "in", "wade", "bathe", "out" };
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[][] HIPS = { new[] { -.1, .25 }, new[] { .1, .25 }, new[] { -.1, -.25 }, new[] { .1, -.25 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double[]> IbisPatchAt = () => null;   // IBS.patch [x, z] while the ibises are placed, or null
        public Func<double[]> AnvilAt = () => null;  // KPC.anv, the capuchins' anvil [x, z], or null
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Mother { public double X, Z, Y, Ry, Ph, Fx, Fz, Tx, Tz, T, Dur = 1, Dip, Dt; }
        public sealed class Calf { public double X, Z, Y, Ry, Ph = 1.3, Side = 1, Rip; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }

        // TPR
        public double K, Chk, T, Dur = 3, Vis, MaxDepth;
        public double[] E, F, D, W;                 // the shore point, the start inland, the shore spot, the bathing spot [x, z], or null
        public int[] Nv;                            // n: the way out to sea
        public int Sites, Baths, Dunks, Splashes, Bad;
        public string Why = "", St = "away";
        public bool Said;
        public readonly Mother M = new Mother();
        public readonly Calf C = new Calf();
        public readonly List<Drop> Sp = new List<Drop>();
        // drawn while Shown (YXZ, each [x, y, z, turn about y, then about x, size]): the mother at BodyAt[0], the calf at BodyAt[1],
        // their legs at LegAt[0..3] and LegAt[4..7] [.., swing]; NDrop splash drops at DropAt [x, y, z, turn, tumble about x, size]
        public bool Shown; public int NDrop;
        public readonly double[][] BodyAt = { new double[6], new double[6] }, LegAt = new double[8][], DropAt = new double[DROPS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Bustards drf; readonly Capybaras cpb;

        public Tapirs(LandShape land, Lands lands, Construction sites, Bustards drf, Capybaras cpb, int seed = 399)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.drf = drf; this.cpb = cpb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 8; k++) LegAt[k] = new double[6];
            for (int k = 0; k < DROPS; k++) DropAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // tprOk

        // ibsWet(x, z)
        public bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && sites.WaterAt(land.Idx(i, j));
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // kpcLine(x0, z0, x1, z1, -1): a clear walk over the meadow
        bool Line(double x0, double z0, double x1, double z1)
        {
            int n = (int)Math.Ceiling(TerraMath.JsHypot(x1 - x0, z1 - z0) / .2);
            for (int k = 1; k <= n; k++)
            {
                double x = x0 + (x1 - x0) * k / n, z = z0 + (z1 - z0) * k / n;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) return false;
                if (!drf.Meadow(land.Idx(i, j))) return false;
            }
            return true;
        }

        // tprFlat(x0, z0, x1, z1, tx, tz, h0): the walk and .45 to each side on one level
        bool Flat(double x0, double z0, double x1, double z1, double tx, double tz, int h0)
        {
            double L = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(L / .25); double y0 = land.Underfoot(x0, z0);
            for (int k = 0; k <= n; k++)
            {
                double f = (double)k / n;
                foreach (double o in new[] { 0, -.45, .45 })
                {
                    double x = x0 + (x1 - x0) * f + tx * o, z = z0 + (z1 - z0) * f + tz * o;
                    if (land.Heights[CellAt(x, z)] != h0 || f < .85 && Math.Abs(land.Underfoot(x, z) - y0) > .1) return false;
                }
            }
            return true;
        }

        // tprY(x, z, deep)
        double Ground(double x, double z, double deep) => Math.Max(land.Underfoot(x, z), WaterY() - deep);

        // tprSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            var lake = cpb != null ? cpb.FindLake() : null;
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double bs = -1e9; double[] bE = null, bD = null, bW = null, bF = null; int[] bN = null;
            Func<double, double, bool> wet = (x, z) => Wet(x, z) && !(lake != null && lake.Set.Contains(CellAt(x, z)));
            Func<double, double, bool> dry = (x, z) => { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) && drf.Meadow(land.Idx(i, j)); };
            var ip = IbisPatchAt != null ? IbisPatchAt() : null; var av = AnvilAt != null ? AnvilAt() : null;
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!dry(i + .5, j + .5)) continue;
                    int h0 = land.Heights[land.Idx(i, j)];
                    foreach (var dv in DIRS)
                    {
                        double ex = i + .5 + dv[0] * .5, ez = j + .5 + dv[1] * .5;
                        if (!wet(ex + dv[0] * .3, ez + dv[1] * .3) || !wet(ex + dv[0] * .7, ez + dv[1] * .7) || !wet(ex + dv[0] * 1.2, ez + dv[1] * 1.2)) continue;
                        double[] dp = { ex - dv[0] * .25, ez - dv[1] * .25 }; int tx = -dv[1], tz = dv[0];
                        bool ok = true;
                        for (int sd = -1; sd <= 1; sd += 2)
                        {
                            double x = ex + tx * .6 * sd + dv[0] * .12, z = ez + tz * .6 * sd + dv[1] * .12;
                            if (!(dry(x, z) && land.Heights[CellAt(x, z)] == h0 || wet(x, z))) ok = false;
                        }
                        if (!ok) continue;
                        double[] fp = null;
                        foreach (double back in new[] { 3.2, 2.4 })
                        {
                            double fx = ex - dv[0] * back, fz = ez - dv[1] * back;
                            if (dry(fx, fz) && Line(fx, fz, dp[0], dp[1]) && Flat(fx, fz, dp[0], dp[1], tx, tz, h0)) { fp = new[] { fx, fz }; break; }
                        }
                        if (fp == null) continue;
                        if (ip != null && TerraMath.JsHypot(ex - ip[0], ez - ip[1]) < 4) continue;
                        if (av != null && TerraMath.JsHypot(ex - av[0], ez - av[1]) < 2) continue;
                        bool on = false;
                        if (Project != null) { var v = Project(ex, WaterY(), ez); on = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75; }
                        double sc = -TerraMath.JsHypot(ex - CamX(), ez - CamZ()) * .4 + (on ? 4 : 0) + Rand() * .3;
                        if (sc > bs) { bs = sc; bE = new[] { ex, ez }; bD = dp; bW = new[] { ex + dv[0] * .7, ez + dv[1] * .7 }; bF = fp; bN = new[] { dv[0], dv[1] }; }
                    }
                }
            if (bE == null) { Why = "noshore"; return false; }
            E = bE; D = bD; W = bW; F = bF; Nv = bN; K = 0; Sites++; St = "away"; T = 0; Dur = 2 + Rand() * 2; Vis = 0; Sp.Clear();
            return true;
        }

        // tprGo(M, p, v)
        void Go(double[] p, double v)
        {
            M.Fx = M.X; M.Fz = M.Z; M.Tx = p[0]; M.Tz = p[1]; M.T = 0; M.Dur = Math.Max(.4, TerraMath.JsHypot(p[0] - M.X, p[1] - M.Z) / v); M.Ry = Math.Atan2(p[0] - M.X, p[1] - M.Z);
        }

        // tprCome(): they come down to the water
        public bool Come()
        {
            if (E == null || St != "away") return false;
            St = "in"; T = 0; M.X = F[0]; M.Z = F[1]; Go(D, .35);
            C.X = M.X - Nv[0] * .5 + Nv[1] * .3; C.Z = M.Z - Nv[1] * .5 - Nv[0] * .3; C.Ry = M.Ry;
            return true;
        }

        // tprSplash(x, y, z, n)
        void Splash(double x, double y, double z, int n)
        {
            for (int k = 0; k < n; k++)
            {
                double a = Rand() * 6.283, v = .3 + Rand() * .5;
                Sp.Add(new Drop { X = x, Y = y, Z = z, Vx = Math.Sin(a) * v, Vy = 1 + Rand() * .8, Vz = Math.Cos(a) * v });
            }
            if (Sp.Count > DROPS) Sp.RemoveRange(0, Sp.Count - DROPS);
            Splashes++;
        }

        // updateTpr399(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok() && St == "away")
                {
                    bool far = E == null || TerraMath.JsHypot(CamX() - E[0], CamZ() - E[1]) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && E != null && TerraMath.JsHypot(CamX() - E[0], CamZ() - E[1]) < 14 && Wet(W[0], W[1]);
            K = E == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NDrop = 0; return; }
            double m = ReducedMotion ? 0 : 1, wl = WaterY(), tx = -Nv[1], tz = Nv[0];
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - E[0], CamZ() - E[1]) < 12;
            T += d; M.T += d;
            bool mWalk = false, cWalk = false; double dip = 0;
            if (St == "away") { Vis = Math.Max(0, Vis - d / .6); if (T >= Dur) Come(); }
            else if (St == "in" || St == "wade" || St == "out")
            {
                Vis = St == "out" && M.T >= M.Dur ? Math.Max(0, Vis - d / .6) : Math.Min(1, Vis + d / .6);
                double k = Math.Min(1, M.T / M.Dur);
                M.X = M.Fx + (M.Tx - M.Fx) * k; M.Z = M.Fz + (M.Tz - M.Fz) * k; mWalk = k < 1;
                if (k >= 1)
                {
                    if (St == "in") { St = "wade"; Go(W, .25); }
                    else if (St == "wade")
                    {
                        St = "bathe"; T = 0; Dur = 12 + Rand() * 4; M.Dip = 1.5; M.Dt = 9; M.Ry = Math.Atan2(Nv[0], Nv[1]) + (Rand() - .5) * .8; Baths++;
                        if (near)
                        {
                            Ripple?.Invoke(M.X, M.Z);
                            if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    else if (Vis <= 0) { St = "away"; T = 0; Dur = 25 + Rand() * 20; }
                }
            }
            else if (St == "bathe")
            {
                if ((M.Dip -= d) <= 0) { M.Dip = 3 + Rand(); M.Dt = 0; Dunks++; }
                M.Dt += d;
                if (M.Dt < 1.1)
                {
                    dip = Math.Sin(Math.PI * M.Dt / 1.1);
                    if (M.Dt >= .55 && M.Dt - d < .55)
                    {
                        Ripple?.Invoke(M.X, M.Z); Splash(M.X + Math.Sin(M.Ry) * .5, wl + .05, M.Z + Math.Cos(M.Ry) * .5, 6);
                        if (near) Tone?.Invoke(130, .25, .01, "sawtooth", 85, 0);
                    }
                }
                M.Ry += Math.Sin(t * .4) * .05 * d * m;
                if (T >= Dur) { St = "out"; Go(F, .35); M.T = 0; }
            }
            // the calf
            if (St == "bathe")
            {
                double gx = E[0] + tx * .6 * C.Side + Nv[0] * .12, gz = E[1] + tz * .6 * C.Side + Nv[1] * .12, dx = gx - C.X, dz = gz - C.Z, dl = TerraMath.JsHypot(dx, dz);
                if (dl < .05) C.Side = -C.Side;
                else { double v = Math.Min(dl, .7 * d); C.X += dx / dl * v; C.Z += dz / dl * v; C.Ry = Math.Atan2(dx, dz); cWalk = true; }
                if ((C.Rip -= d) <= 0) { C.Rip = .6; if (Wet(C.X, C.Z)) { Ripple?.Invoke(C.X, C.Z); Splash(C.X, wl + .03, C.Z, 2); } }
            }
            else if (St != "away")
            {
                double fwx = Math.Sin(M.Ry), fwz = Math.Cos(M.Ry), gx = M.X - fwx * .62 + fwz * .32, gz = M.Z - fwz * .62 - fwx * .32, dx = gx - C.X, dz = gz - C.Z, dl = TerraMath.JsHypot(dx, dz);
                if (dl > .02) { double v = Math.Min(dl, (dl > .4 ? .6 : .38) * d); C.X += dx / dl * v; C.Z += dz / dl * v; C.Ry = Math.Atan2(dx, dz); cWalk = true; }
            }
            M.Y = Ground(M.X, M.Z, .46) - dip * .22; C.Y = Ground(C.X, C.Z, .06);
            if (St != "away")
            {
                if (!(Wet(M.X, M.Z) || drf.Meadow(CellAt(M.X, M.Z)))) Bad++;
                if (!(Wet(C.X, C.Z) || drf.Meadow(CellAt(C.X, C.Z)))) Bad++;
                MaxDepth = Math.Max(MaxDepth, wl - M.Y);
            }
            double kk = K * Vis;
            if (mWalk) M.Ph += d * 5.5;
            if (cWalk) C.Ph += d * 8;
            Pose(0, M.X, M.Y, M.Z, M.Ry, M.Ph, MOTHER_S, mWalk, dip * .35, kk, m);
            Pose(1, C.X, C.Y, C.Z, C.Ry, C.Ph, CALF_S, cWalk, 0, kk, m);
            Sp.RemoveAll(o => (o.T += d) >= .6);
            int n2 = 0;
            foreach (var o in Sp)
            {
                o.X += o.Vx * d; o.Z += o.Vz * d; o.Vy -= 5 * d; o.Y += o.Vy * d;
                var r = DropAt[n2++]; r[0] = o.X; r[1] = Math.Max(o.Y, wl); r[2] = o.Z; r[3] = o.T * 5; r[4] = o.T * 4; r[5] = K * (1 - o.T / .6);
            }
            NDrop = n2; Shown = true;
        }

        // the body (slot 0 the mother, 1 the calf) and its four legs
        void Pose(int b, double x, double y, double z, double ry, double ph, double s, bool w, double pitch, double kk, double m)
        {
            double sk = s * kk, cr = Math.Cos(ry), sr = Math.Sin(ry), bob = w ? Math.Abs(Math.Cos(ph)) * .02 * s * m : 0, sw = w ? Math.Sin(ph) * .4 * m : 0;
            var o = BodyAt[b]; o[0] = x; o[1] = y + bob; o[2] = z; o[3] = ry; o[4] = pitch; o[5] = sk;
            for (int k = 0; k < 4; k++)
            {
                var h = HIPS[k]; var g = LegAt[b * 4 + k];
                g[0] = x + (h[0] * cr + h[1] * sr) * sk; g[1] = y + bob + .3 * sk; g[2] = z + (-h[0] * sr + h[1] * cr) * sk; g[3] = ry; g[4] = k == 0 || k == 3 ? sw : -sw; g[5] = sk;
            }
        }
    }
}
