// Spinning tops (step U110), the prototype's updateTop165 (v165) without the sound: each child playing with a top (kidTop,
// tpPose in Core/Kids) winds it in the hand (1.2-1.8 s), throws it (.28 s), and it spins 5-8 s (32 down to 8 rad/s, its
// precession speeding up and its lean growing, drifting about but kept within .2 of the cell's middle; two tops that meet
// clack and bounce apart), falls on its side (.45 s), lies 1-1.6 s and is picked up again. The third throw goes into the
// chronicle (top1) and is told. Each frame's top keeps where tpM draws it: from its tip at (Dx, Dy, Dz), rotated YXZ by
// (Tilt, Pd) and then about its own axis by Sp, scaled S; lifted so the cap's rim stays above the ground when it lies.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Tops : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public const int TP_N = 2;
        public const string CHRON = "top1";   // «Дети впервые запускали юлу»
        public const string TOAST = "Дети запускают юлу";

        // h.tq: a child's top: wind, throw, spin, fall, lie, pick; Tt the spin's whole length (q.T)
        public sealed class Top
        {
            public string St = "wind";
            public double T, X, Z, Vx, Vz, W, Pr, Sp, Fd, X0, Z0, Y0, Tt;
            public bool Shown;                                   // drawn this frame
            public double Dx, Dy, Dz, Tilt, Pd, S;               // where tpM draws it
        }

        public int N;                            // tpN: tops thrown
        double humT;                             // tpHum: till the next hum of the spinning tops
        public double Clack;                     // tpClack: the clack's sound would wait this long
        public Func<double> Rnd;                 // Math.random
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        readonly LandShape land; readonly Random rnd;

        public Tops(LandShape land, int seed = 110) { this.land = land; rnd = new Random(seed); Rnd = rnd.NextDouble; }

        // updateTop165(dt): after the children have been posed this frame
        public void Update(double dt, List<Kids.Kid> kids)
        {
            var P = kids.FindAll(o => o.Pk == Kids.PK_TOP && o.St == "play" && o.B != null && o.Ok && o.Grow > .5);
            foreach (var o in kids) { if (o.Tq != null && !P.Contains(o)) o.Tq = null; if (o.Tq != null) o.Tq.Shown = false; }
            int n = 0, hum = 0; double hw = 0;
            foreach (var h in P)
            {
                if (n >= TP_N) break;
                int c = h.Play, ci = c % land.W, cj = c / land.W;
                double cx = ci + .5, cz = cj + .5, wx = TerraMath.Wdx(cx, cz), wz = TerraMath.Wdz(cx, cz), g = h.Grow, S = 1.3 * g, fx = Math.Sin(h.Rot), fz = Math.Cos(h.Rot);
                double hx = h.X + fx * .09 * g, hz = h.Z + fz * .09 * g, hy = (h.Y != 0 ? h.Y : land.StandY(h.X, h.Z)) + .1 * g;
                if (h.Tq == null) h.Tq = new Top { St = "wind", T = 1.2 + Rnd() * .6, X = hx, Z = hz };
                var q = h.Tq; q.T -= dt;
                double x = q.X, z = q.Z, y = double.NaN, tilt = .04, pr = q.Pr;
                if (q.St == "wind")
                {
                    x = hx; z = hz; y = hy; tilt = .5; pr = h.Rot + Math.PI;
                    if (q.T <= 0) { q.St = "throw"; q.T = .28; q.X0 = hx; q.Z0 = hz; q.Y0 = hy; q.X = h.X + fx * .17 * g; q.Z = h.Z + fz * .17 * g; }
                }
                if (q.St == "throw")
                {
                    double k = 1 - Math.Max(0, q.T) / .28;
                    x = q.X0 + (q.X - q.X0) * k; z = q.Z0 + (q.Z - q.Z0) * k; y = q.Y0 + (land.StandY(q.X, q.Z) - q.Y0) * k + Math.Sin(Math.PI * k) * .05;
                    tilt = .5 * (1 - k); pr = h.Rot + Math.PI; q.Sp += dt * 30;
                    if (q.T <= 0)
                    {
                        q.St = "spin"; q.T = 5 + Rnd() * 3; q.Tt = q.T; q.W = 32; q.Pr = pr;
                        double a = Rnd() * 6.28; q.Vx = fx * .06 + Math.Sin(a) * .03; q.Vz = fz * .06 + Math.Cos(a) * .03; N++;
                        if (this.ByCell(land, c)) this.Beep(1500, .03, .004, "square", 1100);
                        if (N >= 3 && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(TOAST, 3f);
                    }
                }
                else if (q.St == "spin")
                {
                    double k = 1 - Math.Max(0, q.T) / q.Tt;
                    q.W = 32 - 24 * k; q.Sp += q.W * dt; q.Pr += dt * (2 + 6 * k); tilt = .04 + .3 * k * k; pr = q.Pr;
                    q.Vx += (Rnd() - .5) * dt * .2; q.Vz += (Rnd() - .5) * dt * .2;
                    double dx = q.X - cx, dz = q.Z - cz, d = Math.Sqrt(dx * dx + dz * dz);
                    if (d > .2) { q.Vx -= dx / d * dt * .6; q.Vz -= dz / d * dt * .6; }
                    double sp = Math.Sqrt(q.Vx * q.Vx + q.Vz * q.Vz);
                    if (sp > .12) { q.Vx *= .12 / sp; q.Vz *= .12 / sp; }
                    foreach (var o in P)
                    {
                        var r = o.Tq;
                        if (o == h || r == null || r.St != "spin") continue;
                        double ex = q.X - r.X, ez = q.Z - r.Z, e = Math.Sqrt(ex * ex + ez * ez), m2 = .085 * S;
                        if (e >= m2 || e < 1e-4) continue;
                        double nx = ex / e, nz = ez / e, vr = (q.Vx - r.Vx) * nx + (q.Vz - r.Vz) * nz;
                        q.X = r.X + nx * m2; q.Z = r.Z + nz * m2;
                        if (vr < 0) { q.Vx -= vr * nx; q.Vz -= vr * nz; r.Vx += vr * nx; r.Vz += vr * nz; }
                        q.Vx += nx * .04; q.Vz += nz * .04; r.Vx -= nx * .04; r.Vz -= nz * .04;
                        if (Clack <= 0) { Clack = .35; if (this.ByCell(land, c)) this.Beep(2100, .03, .006, "square", 1500); }
                    }
                    q.X += q.Vx * dt; q.Z += q.Vz * dt; x = q.X; z = q.Z; y = land.StandY(x, z); if (this.ByCell(land, c)) { hum++; hw += q.W; }
                    if (q.T <= 0) { q.St = "fall"; q.T = .45; q.Fd = q.Pr; }
                }
                else if (q.St == "fall")
                {
                    double k = 1 - Math.Max(0, q.T) / .45;
                    tilt = .34 + .88 * k * k; pr = q.Fd; q.Sp += dt * 6 * (1 - k); q.X += Math.Sin(q.Fd) * .05 * dt; q.Z += Math.Cos(q.Fd) * .05 * dt;
                    x = q.X; z = q.Z; y = land.StandY(x, z);
                    if (q.T <= 0) { q.St = "lie"; q.T = 1 + Rnd() * .6; if (this.ByCell(land, c)) this.Beep(700, .04, .004, "triangle", 500); }
                }
                else if (q.St == "lie")
                {
                    tilt = 1.22; pr = q.Fd; y = land.StandY(x, z);
                    if (q.T <= 0) { q.St = "pick"; q.T = .35; q.X0 = q.X; q.Z0 = q.Z; }
                }
                else if (q.St == "pick")
                {
                    double k = 1 - Math.Max(0, q.T) / .35, gy = land.StandY(q.X0, q.Z0);
                    x = q.X0 + (hx - q.X0) * k; z = q.Z0 + (hz - q.Z0) * k; y = gy + (hy - gy) * k; tilt = 1.22 * (1 - k) + .5 * k; pr = q.Fd;
                    if (q.T <= 0) { q.St = "wind"; q.T = 1.2 + Rnd() * .6; }
                }
                if (double.IsNaN(y)) y = land.StandY(x, z);
                double lift = Math.Max(0, .036 * Math.Sin(tilt) - .052 * Math.Cos(tilt)) * S;
                q.Dx = x + wx; q.Dy = y + lift; q.Dz = z + wz; q.Tilt = tilt; q.Pd = pr; q.S = S; q.Shown = true;
                n++;
            }
            Clack -= dt;
            if (hum > 0 && Zoom() < 30 && (humT -= dt) <= 0) { humT = .42; double w = hw / hum; this.Beep(170 + w * 6, .45, .0018, "triangle", 160 + w * 6); }
        }
    }
}
