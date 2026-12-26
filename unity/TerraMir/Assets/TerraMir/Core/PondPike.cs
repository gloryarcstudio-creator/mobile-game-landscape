// A pike in the pond (step U616), the prototype's updatePike285 (PIK, pikSite, pikPose, pikFryAt): in the warm months (eve under .8), not in a storm over
// .2, the camera within 44. In a pond (not the sea) within 10 of the view with open water 1.7 round and at least .1 deep, nothing tall toward the camera,
// sixteen fry circle in a school. The pike rises 1.1 from them across the view (1.5 s), lurks (3.5 s), creeps to .5 (2.5 s), dashes up (.45 s), comes out
// of the water with a fry crosswise in its jaws (.9 s), goes on and down (2 s); every other fry leaps away once and they gather again and fade (3 s). The
// first strike near the view goes in the chronicle, with a message. The sounds are not ported. Looks only.
// Step U901: no pond of Glory's island is 1.7 wide all round, so the pike never came and the notebook's entry could not be had. In a pond with .9 of open water round the middle the whole hunt is two thirds as large.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PondPike : ResidentScene
    {
        public const int FRY = 16, DROPS = 40;         // PIK_N
        public const double SCALE = 1.7, FRY_SCALE = 2.4;
        public static readonly string[] STATES = { "off", "in", "lurk", "stalk", "strike", "gulp", "sink", "calm" };
        static readonly double[] DURS = { 0, 1.5, 3.5, 2.5, .45, .9, 2, 3 };
        protected override string Hook => "pike285";
        public sealed class Fish { public double A0, R0, W, Ph, D, Hj, Tj, Del, Jit, X0, Z0, Dx, Dz; public bool Landed; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }
        sealed class Look { public double X, Y, Z, Yaw, Pitch, Tail, Size = 1; public bool Prey; }
        public readonly List<Fish> Fry = new List<Fish>();
        public readonly List<Drop> Sp = new List<Drop>();
        public double Ax = 1, Az, Dp = .11, Clk, Rip;  // the way it swims (as long as the hunt is large), how deep, the school's clock, till the next ring
        const double SMALL = .68; public double Large = 1;
        public Action<double, double> Ripple;          // ripple(x, z): a ring on the water
        public Func<int, bool> Pond = c => false;      // the ponds' cells (Lilies.Enclosed)
        public Func<double, double, bool> Crowded;     // the osprey, the loon or the terns within 3.5, a swan within 3 (null: none)
        bool whisk, splash;
        public readonly Part Trunk, Tail, School, Drops;

        public PondPike(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 285) : base(land, lands, sites, folk, seed)
        {
            Cool = 200; X = Z = -1e3; Trunk = NewPart("rs_pik_body", 1, false); Tail = NewPart("rs_pik_tail", 1, false); School = NewPart("rs_pik_fry", FRY, false); Drops = NewPart("rs_pik_drop", DROPS, false, 0xf2fbff);
        }

        public Func<double> StormK = () => 0;          // weather.k in a storm, else 0
        public bool Ok() => EveNow < .8 && !(StormK() > .2) && CamDist() < 44;   // pikOk

        bool Open(int c) => c >= 0 && sites.Navigable(c);   // duckWater
        bool Deep(double x, double z) { int c = CellAt(x, z); return Pond(c) && Open(c); }   // pikWet

        double[] Site(bool any) => Site(any, 1) ?? (land.ArtRevision >= 455 ? Site(any, SMALL) : null);
        double[] Site(bool any, double large)   // pikSite: the place, the way across the view, how deep, how large
        {
            var u = ToCam(); double[] best = null; double least = 1e9; int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j) || !Deep(i + .5, j + .5) || large < 1 && land.Region[land.Idx(i, j)] >= 7) continue;      // no pike among the hippos
                    double x = i + .5, z = j + .5, d = Hyp(x - CamX(), z - CamZ()); if (d > 10) continue;
                    bool wide = true; foreach (double r in large < 1 ? new[] { .5, .9 } : new[] { .6, 1.2, 1.7 }) for (int a = 0; a < 12 && wide; a++) wide = Deep(x + Math.Cos(a * .524) * r, z + Math.Sin(a * .524) * r);
                    if (!wide || !InSight(x, z, u[0], u[1]) || Crowded != null && Crowded(x, z) || !any && !OnView(x, WaterY(), z, .7, .65)) continue;
                    double side = TerraMath.Hash(i + 5, j + 77) < .5 ? 1 : -1, ax = u[1] * side * large, az = -u[0] * side * large, dp = 9; foreach (double k in new[] { -1.1, -.5, 0, .5, 1.05 }) dp = Math.Min(dp, WaterY() - land.SampleY(x + ax * k, z + az * k));
                    if (dp < .1) continue;
                    double cost = d + TerraMath.Hash(i + 13, j + 29) * 1.5 - Math.Min(dp, .3) * 3; if (cost < least) { least = cost; best = new[] { x, z, ax, az, dp, large }; }
                }
            return best;
        }

        public bool Start(bool any)   // pikStart
        {
            if (St != "off" || !any && !Ok()) return false;
            var s = Site(any); if (s == null) return false;
            X = s[0]; Z = s[1]; Ax = s[2]; Az = s[3]; Large = s[5]; Dp = Math.Min(.11, Math.Max(.05, s[4] - .05)); C = CellAt(X, Z); Clk = Rand() * 20; Said = whisk = splash = false; Rip = .5; K++; Fry.Clear();
            for (int k = 0; k < FRY; k++)
            {
                double r = Rand();
                Fry.Add(new Fish { A0 = Rand() * 6.283, R0 = (.08 + .24 * Math.Sqrt(r)) * Large, W = (.5 + .35 * Rand()) * (k % 2 != 0 ? 1 : -1) * (r < .5 ? 1 : .85), Ph = Rand() * 6.283,
                    D = (.25 + .35 * Rand()) * Large, Hj = .08 + .14 * Rand(), Tj = .35 + .25 * Rand(), Del = Rand() * .3, Jit = (Rand() - .5) * 1.2, X0 = X, Z0 = Z, Dz = 1 });
            }
            Next("in", DURS[1]); return true;
        }
        void End() { St = "off"; Cool = 480 + Rand() * 300; X = Z = -1e3; C = -1; }

        double[] Slot(Fish f)   // pikSlot: its place in the circling school, and its look
        {
            double a = Clk * f.W + f.A0, bx = X + Math.Cos(Clk * .4) * .1, bz = Z + Math.Sin(Clk * .4) * .1, s = f.W > 0 ? 1 : -1;
            return new[] { bx + Math.Cos(a) * f.R0, bz + Math.Sin(a) * f.R0 * .8, Math.Atan2(-Math.Sin(a) * s, Math.Cos(a) * .8 * s) };
        }
        static double Since(string st, double u) => st == "strike" ? u : st == "gulp" ? .45 + u : st == "sink" ? 1.35 + u : st == "calm" ? 3.35 + u : -1;   // pikStrikeT

        double[] FryAt(int k, string st, double u, double t)   // pikFryAt: x, y, z, yaw, pitch, scale
        {
            var f = Fry[k]; double wl = WaterY(), T = Since(st, u);
            if (T < 0) { var p = Slot(f); double g = st == "in" ? SStep(0, 1, u / 1.5) : 1; return new[] { p[0], wl - .012 - .1 * (1 - g) + (Reduced ? 0 : .004 * Math.Sin(t * 3 + f.Ph)), p[1], p[2], 0, g }; }
            if (k == 0) return new[] { f.X0, wl - .02, f.Z0, 0, 0, T < .4 ? 1.0 : 0 };
            double v = T - f.Del, lx = f.X0 + f.Dx * f.D, lz = f.Z0 + f.Dz * f.D, yaw = Math.Atan2(f.Dx, f.Dz);
            if (v < 0) return new[] { f.X0, wl - .012, f.Z0, yaw, 0, 1 };
            if (v < f.Tj) { double q = v / f.Tj; return new[] { f.X0 + f.Dx * f.D * q, wl - .012 + 4 * f.Hj * q * (1 - q), f.Z0 + f.Dz * f.D * q, yaw, -Math.Atan2(4 * f.Hj * (1 - 2 * q), f.D), 1 }; }
            if (T < 3.35) return new[] { lx, wl - .02 - .03 * Math.Min(1, (v - f.Tj) * 2), lz, yaw, 0, 1 };
            double w = T - 3.35, e = SStep(0, 1, w / 2.4), nx = X - Ax * .35 + Math.Cos(f.A0) * f.R0, nz = Z - Az * .35 + Math.Sin(f.A0) * f.R0 * .8;
            return new[] { lx + (nx - lx) * e, wl - .05 + .03 * e, lz + (nz - lz) * e, Math.Atan2(nx - lx, nz - lz), 0, 1 - SStep(2.3, 3, w) };
        }

        Look At(string st, double u, double t)   // pikPose
        {
            double wl = WaterY(), sx = X - Ax * 1.1, sz = Z - Az * 1.1, mx = X - Ax * .5, mz = Z - Az * .5; bool m = !Reduced;
            var o = new Look { X = sx, Z = sz, Y = wl - Dp, Yaw = Math.Atan2(Ax, Az), Tail = m ? .15 * Math.Sin(t * 2.2) : 0 };
            if (st == "in") { double k = SStep(0, 1, u / 1.5); o.Y = wl - Dp - .12 * (1 - k); o.Size = .3 + .7 * k; }
            else if (st == "lurk") { if (m) { o.X += Ax * .015 * Math.Sin(t * .7); o.Z += Az * .015 * Math.Sin(t * .7); } }
            else if (st == "stalk") { double k = SStep(0, 1, u / 2.5); o.X = sx + (mx - sx) * k; o.Z = sz + (mz - sz) * k; o.Tail = m ? .25 * Math.Sin(t * 6) : 0; }
            else if (st == "strike") { double e = Math.Pow(Math.Min(1, u / .45), 2); o.X = mx + (X - mx) * e; o.Z = mz + (Z - mz) * e; o.Y = wl - Dp + (Dp - .03) * e; o.Pitch = -.3 * e; o.Tail = m ? .6 * Math.Sin(t * 25) : 0; }
            else if (st == "gulp")
            {
                double k = Math.Min(1, u / .9), h = Math.Sin(Math.PI * Math.Min(1, k / .85)); o.X = X + Ax * .18 * k; o.Z = Z + Az * .18 * k; o.Y = wl - .03 + .05 * h; o.Pitch = -.3 - .4 * h; o.Tail = m ? .45 * Math.Sin(t * 14) : 0; o.Prey = k < .7;
            }
            else if (st == "sink")
            {
                double k = Math.Min(1, u / 2), e = SStep(0, 1, k); o.X = X + Ax * (.18 + .87 * e); o.Z = Z + Az * (.18 + .87 * e); o.Y = wl - .03 - (Math.Max(Dp, .08) + .04) * e; o.Pitch = .2 * Math.Sin(Math.PI * k);
                o.Tail = m ? .35 * Math.Sin(t * 6) : 0; o.Size = 1 - SStep(.55, 1, k);
            }
            else o.Size = 0;
            return o;
        }

        void Spray(double x, double z, int n, double v)   // pikDrops
        {
            if (Reduced) return;
            for (int q = 0; q < n && Sp.Count < DROPS; q++) { double a = Rand() * 6.283, r = v * (.3 + Rand() * .7); Sp.Add(new Drop { X = x, Y = WaterY() + .02, Z = z, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = .5 + Rand() * .5 }); }
        }
        void Scatter()   // the strike: each fry leaves away from it
        {
            foreach (var f in Fry)
            {
                var p = Slot(f); f.X0 = p[0]; f.Z0 = p[1]; double ux = p[0] - X + Ax * .15, uz = p[1] - Z + Az * .15, l = Hyp(ux, uz); if (l == 0) l = 1;
                ux /= l; uz /= l; double c = Math.Cos(f.Jit * .5), s = Math.Sin(f.Jit * .5); f.Dx = ux * c - uz * s; f.Dz = ux * s + uz * c; f.Landed = false;
            }
            Fry[0].X0 = X; Fry[0].Z0 = Z;
        }

        void Splashes(string st, double u, double t, Look p)
        {
            bool near = NearCam(C) && CamDist() < 38;
            if ((st == "lurk" || st == "stalk" || st == "calm" && u > 1.5) && (Rip -= Dt) <= 0) { Rip = .5 + Rand() * .6; var q = FryAt(1 + (int)Math.Floor(Rand() * (FRY - 1)), st, u, t); if (q[5] > .5) Ripple?.Invoke(q[0], q[2]); }
            if (st == "strike" && !whisk) { whisk = true; Spray(X - Ax * .2, Z - Az * .2, 6, .25); Ripple?.Invoke(X, Z); if (near) Hiss(1800, 700, .22, .02, 1.2); }
            if (st == "gulp" && !splash)
            {
                splash = true; Ripple?.Invoke(p.X, p.Z); Ripple?.Invoke(p.X + Ax * .15, p.Z + Az * .15); Spray(p.X, p.Z, 14, .45); if (near) { Hiss(1200, 300, .3, .035, .8); Beep(240, .12, .02, "sine", 110); }
                if (NearCam(C) && !Said) { Said = true; Tell("pik1", "Щука бросилась на мальков"); }   // «В пруду впервые охотилась щука»
            }
            double T = Since(st, u); if (T < 0) return;
            for (int k = 1; k < FRY; k++)
            {
                var f = Fry[k]; if (f.Landed || T - f.Del < f.Tj) continue;
                f.Landed = true; double x = f.X0 + f.Dx * f.D, z = f.Z0 + f.Dz * f.D; if (k % 3 == 0) Ripple?.Invoke(x, z); if (k % 2 == 0) Spray(x, z, 2, .12); if (near && k % 4 == 0) Beep(2400 + k * 40, .03, .004, "triangle", 2000);
            }
        }
        double Dt;                                     // this frame's

        public override void Update(double dt, double t)
        {
            Hide(); Dt = dt; double wl = WaterY();
            for (int q = Sp.Count - 1; q >= 0; q--) { var p = Sp[q]; p.T += dt; p.Vy -= 3.2 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt; if (p.T > .7 || p.Y < wl - .01) Sp.RemoveAt(q); }
            foreach (var p in Sp) { double s = 1 - p.T / .8; Drops.Add(M4.Mul(M4.T(p.X + TerraMath.Wdx(p.X, p.Z), p.Y, p.Z + TerraMath.Wdz(p.X, p.Z)), M4.S(s, s, s))); }
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 30; if (Ok() && Start(false)) Cool = 480; } return; }
            if (!Open(C)) { End(); return; }
            U += dt; Clk += dt;
            if (U >= Dur) { if (St == "calm") { End(); return; } if (St == "stalk") Scatter(); int n = Array.IndexOf(STATES, St) + 1; Next(STATES[n], DURS[n]); }
            string st = St; double u = U; var o = At(st, u, t); Splashes(st, u, t, o);
            double size = SCALE * o.Size * Large; double[] body = null;
            if (size >= .01)
            {
                body = M4.Mul(M4.T(o.X + TerraMath.Wdx(o.X, o.Z), o.Y, o.Z + TerraMath.Wdz(o.X, o.Z)), M4.RY(o.Yaw), M4.RX(o.Pitch), M4.S(size, size, size)); Trunk.Add(body);
                Tail.Add(M4.Mul(body, M4.T(0, 0, -.15), M4.RY(o.Tail)));
            }
            for (int k = 0; k < FRY; k++)
            {
                double f = FRY_SCALE / SCALE;
                if (k == 0 && o.Prey && body != null) { School.Add(M4.Mul(body, M4.T(0, -.004, .2), M4.RY(Math.PI / 2 + (Reduced ? 0 : .3 * Math.Sin(t * 20))), M4.S(f, f, f))); continue; }
                var q = FryAt(k, st, u, t); if (q[5] < .01) { School.Add(M4.S(0, 0, 0)); continue; }
                f = FRY_SCALE * q[5] * Math.Sqrt(Large); School.Add(M4.Mul(M4.T(q[0] + TerraMath.Wdx(q[0], q[2]), q[1], q[2] + TerraMath.Wdz(q[0], q[2])), M4.RY(q[3]), M4.RX(q[4]), M4.S(f, f, f)));
            }
        }
    }
}
