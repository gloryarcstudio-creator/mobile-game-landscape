// Crows mob a kite (step U202), the prototype's updateVrk294 in summer: by day, not in rain or a storm, with the camera within
// 44, a kite comes (320 s in, then 12 to 18 minutes after each visit; every 45 s while it cannot) and circles at radius 1.6,
// 2.8 above the ground or the water, round a point up to 2.5 from the view. One clock runs over four states: glide (4 s), mob
// (6.5 s: it circles faster with jinks, rolling away from each dive), flee (4 s: at 10.5 s it leaves along its tangent, rising,
// and fades) and back (3 s). Five crows fly in from 6 away (each arriving 4 to 6 s in), ride round the kite (radius .45 to .75,
// both ways round, .1 to .45 above it, diving when their sine turns down), follow it with a lag when it flees and peel off down
// toward the ground, fading. Every pose is a function of the clock. The first mob near the view goes into the chronicle, with a
// message. Looks only: the caws are not ported (their pitches still draw from the generator), nothing is saved. Positions are
// on the grid, not warped.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Mobbing : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "vrk1";         // «Вороны впервые прогнали коршуна»
        public const string MOB_T = "Вороны гонят коршуна";
        public const int COUNT = 5;                 // VRK_N
        public const double KITE_S = .75, CROW_S = .72;
        static readonly string[] SEQ = { "glide", "mob", "flee", "back" };
        static readonly double[] DUR = { 4, 6.5, 4, 3 };
        static readonly double[] T0 = { 0, 4, 10.5, 14.5 };   // VRK_T: when each state starts on the clock
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion;                  // reducedMotion: steady flight, set wings
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a crow (VRK.cr): where it comes from, when it arrives, its phase, its turning speed (signed), radius and height round the
        // kite, its lag behind the fleeing kite, where it peels off to and its wingbeat
        public sealed class Crow { public double Sx, Sz, Ta, Ph, W, R, H, Lag, Ex, Ez, Fq; }

        // VRK
        public string St = "off";                   // off, glide, mob, flee, back
        public int I = -1, Dir = 1, N;
        public double Cool = 320, U, Dur = 1, Cx, Cz, Gy, A0, Caw;
        public bool Said;
        public readonly List<Crow> Cr = new List<Crow>();
        // drawn (rotations YXZ): the kite at KiteAt (x, y, z, yaw, roll, size, wing angle): Ry·Rz, .75 × size; its wings on it
        // turned the wing angle about z, the left one mirrored in x; each shown crow (CrowAt: x, y, z, yaw, pitch, size, wing):
        // Ry·Rx, .72 × size, its wings the same way
        public bool KiteShown;
        public double[] KiteAt = new double[7];
        public readonly List<double[]> CrowAt = new List<double[]>();
        readonly LandShape land;

        public Mobbing(LandShape land, int seed = 202)
        {
            this.land = land;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // vrkOk(): by day, not in rain or a storm (k over .1), the camera within 44 (summer, no snow)
        bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        // vrkStart(any)
        bool Start(double wy)
        {
            double a = Rand() * 6.283, r = Rand() * 2.5, cx = CamX() + Math.Sin(a) * r, cz = CamZ() + Math.Cos(a) * r;
            if (!land.Inb((int)Math.Floor(cx), (int)Math.Floor(cz))) return false;
            double gy = -9;
            for (int k = 0; k < 8; k++)
            {
                double b = k * Math.PI / 4, x = cx + Math.Sin(b) * 1.6, z = cz + Math.Cos(b) * 1.6;
                gy = Math.Max(gy, Math.Max(land.Underfoot(x, z), wy));
            }
            Cr.Clear();
            for (int k = 0; k < COUNT; k++)
            {
                double b = Rand() * 6.283;
                var c = new Crow { Sx = cx + Math.Sin(b) * 6, Sz = cz + Math.Cos(b) * 6 };
                c.Ta = 4 + k * .45 + Rand() * .6; c.Ph = Rand() * 6.283; c.W = (k % 2 != 0 ? 1 : -1) * (1.6 + Rand() * .9); c.R = .45 + Rand() * .3; c.H = .1 + Rand() * .35;
                c.Lag = .15 + k * .12; c.Ex = cx + Math.Sin(b + 2) * 3.5; c.Ez = cz + Math.Cos(b + 2) * 3.5; c.Fq = 17 + Rand() * 6;
                Cr.Add(c);
            }
            Cx = cx; Cz = cz; Gy = gy; A0 = Rand() * 6.283; Dir = Rand() < .5 ? 1 : -1; Said = false; Caw = 0; I = -1;
            N++;
            Next();
            return true;
        }

        // vrkNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // vrkEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 400; KiteShown = false; CrowAt.Clear(); }

        // vrkClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        double Ang(double t0)
        {
            bool m = !ReducedMotion;
            double tm = Math.Min(t0, 10.5);
            return A0 + Dir * (.45 * Math.Min(t0, 4) + (t0 > 4 ? .75 * (tm - 4) + (m ? .25 * Math.Sin((tm - 4) * 2.3) : 0) : 0));
        }

        double Jit(double t0) => t0 > 4 && t0 < 10.5 && !ReducedMotion ? .18 * Math.Sin((t0 - 4) * 3.1) : 0;

        // the kite's path at clock t0
        double[] At(double t0)
        {
            bool m = !ReducedMotion;
            double a = Ang(t0), rr = 1.6 + Jit(t0), y0 = Gy + 2.8;
            return new[] { Cx + Math.Sin(a) * rr, y0 + (m ? .12 * Math.Sin(t0 * .9) : 0) - (t0 > 4 && t0 < 10.5 && m ? .15 * Math.Max(0, Math.Sin((t0 - 4) * 2.6)) : 0), Cz + Math.Cos(a) * rr };
        }

        // vrkKiteAt(T, t): x, y, z, yaw, roll, size, wing angle
        public double[] Kite(double T, double t)
        {
            bool m = !ReducedMotion;
            if (T <= 10.5)
            {
                var p = At(T); var p2 = At(T + .05);
                double yaw = Math.Atan2(p2[0] - p[0], p2[2] - p[2]), roll = -Dir * .35 + (T > 4 && m ? .45 * Math.Sin((T - 4) * 2.6) : 0);
                return new[] { p[0], p[1], p[2], yaw, roll, 1, T > 4 && T < 10.5 ? (m ? .15 + .35 * Math.Sin(t * 6) : .2) : (m ? .1 + .08 * Math.Sin(t * 1.3) : .12) };
            }
            var q = At(10.5); var q2 = At(10.55);
            double yw = Math.Atan2(q2[0] - q[0], q2[2] - q[2]), s = T - 10.5;
            return new[] { q[0] + Math.Sin(yw) * 2.3 * s, q[1] + .35 * s, q[2] + Math.Cos(yw) * 2.3 * s, yw, 0, 1 - TerraMath.SStep(2.5, 4, s), m ? .2 + .55 * Math.Sin(t * 8) : .3 };
        }

        // crow k's offset round the kite at clock t0
        double[] Off(Crow c, int k, double t0)
        {
            bool m = !ReducedMotion;
            double a = c.Ph + c.W * t0, r = c.R + (m ? .15 * Math.Sin(t0 * 2.2 + k) : 0), h = c.H + (m ? .32 * Math.Sin(t0 * 1.9 + c.Ph) : 0);
            return new[] { Math.Sin(a) * r, h, Math.Cos(a) * r };
        }

        // vrkCrowAt(k, T, t, K): x, y, z, yaw, pitch, size, wing
        public double[] CrowPose(int k, double T, double t, double[] K)
        {
            var c = Cr[k];
            bool m = !ReducedMotion;
            double wing = m ? .75 * Math.Sin(t * c.Fq + c.Ph) : .4;
            if (T < c.Ta - 1.8) return new[] { c.Sx, Gy + .4, c.Sz, 0, 0, 0, wing };
            if (T < c.Ta)
            {
                double e = TerraMath.SStep(c.Ta - 1.8, c.Ta, T);
                var o = Off(c, k, T);
                double x = c.Sx + (K[0] + o[0] - c.Sx) * e, z = c.Sz + (K[2] + o[2] - c.Sz) * e, y = Gy + .4 + (K[1] + o[1] - Gy - .4) * e;
                return new[] { x, y, z, Math.Atan2(K[0] - c.Sx, K[2] - c.Sz), -.3 * (1 - e), TerraMath.SStep(c.Ta - 1.8, c.Ta - 1.2, T), wing };
            }
            if (T < 10.5)
            {
                var o = Off(c, k, T); var o2 = Off(c, k, T + .04);
                double dy = o2[1] - o[1];
                return new[] { K[0] + o[0], K[1] + o[1], K[2] + o[2], Math.Atan2(o2[0] - o[0], o2[2] - o[2]), m ? Math.Max(-.6, Math.Min(.6, dy * 12)) : 0, 1, wing };
            }
            var kl = Kite(Math.Max(10.5, T - c.Lag), t); var ow = Off(c, k, T);
            double fx = kl[0] + ow[0] * .8, fy = kl[1] + ow[1] * .8, fz = kl[2] + ow[2] * .8;
            if (T < 12.2 + k * .25) return new[] { fx, fy, fz, kl[3], 0, 1, wing };
            double ep = TerraMath.SStep(12.2 + k * .25, 17.5, T);
            var fs = Kite(12.2 + k * .25 - c.Lag, t);
            double px = fs[0] + (c.Ex - fs[0]) * ep, pz = fs[2] + (c.Ez - fs[2]) * ep, py = fs[1] + (Gy + .3 - fs[1]) * ep;
            return new[] { px, py, pz, Math.Atan2(c.Ex - fs[0], c.Ez - fs[2]), .25, 1 - TerraMath.SStep(.65, 1, ep), wing };
        }

        // updateVrk294(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            if (St == "off")
            {
                KiteShown = false; CrowAt.Clear();
                if ((Cool -= dt) <= 0) { Cool = 45; if (Ok() && Start(wy)) Cool = 700; }
                return;
            }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            double T = Clock();
            var K = Kite(T, t);
            double away = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ());
            bool near = away < 14 && CamDist() < 40 && !ReducedMotion;
            KiteAt = K; KiteShown = K[5] > .01;
            CrowAt.Clear();
            for (int k = 0; k < COUNT; k++)
            {
                var c = CrowPose(k, T, t, K);
                if (c[5] < .01) continue;
                CrowAt.Add(c);
            }
            if (near && (St == "mob" || St == "flee" && U < 1.5) && (Caw -= dt) <= 0)
            {
                Caw = .35 + Rand() * .6;
                this.Hiss(900 + Rand() * 250, 520, .18, .016, 2.2);   // a caw
            }
            if (!Said && St == "mob" && U > 1.5 && away < 14 && CamDist() < 40)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(MOB_T, 3.2f);
            }
        }
    }
}
