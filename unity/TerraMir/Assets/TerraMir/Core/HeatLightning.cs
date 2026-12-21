// Heat lightning (step U541), the prototype's updateHeat60: on warm summer evenings (the evening past .45, no rain over .2)
// distant clouds flicker without thunder. It eases in at .5 a second; once past .3, every 3 to 9 s a flash comes 34 to 44
// beyond the camera's target (straight on from the camera, give or take .6 rad), 5 to 9 up, a soft cloud 26 to 38 wide and
// 11 to 15 high, with one to three flickers .09 to .21 s apart (each .55 to 1 bright). The glow falls at 4 a second; while it
// shows, the sky and fog turn toward a pale pink (by .32 of it) and the sky light grows by as much. The second flash goes in
// the chronicle. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HeatFlicker
    {
        public double T, K;
    }

    public sealed class HeatLightning
    {
        public const string CHRON = "heat1";          // «Тёплым летним вечером вдали полыхнули зарницы»
        public const int COL = 0xffdcc4, SKY = 0xf6e6ee;
        public const double OPACITY = .85, SKY_K = .32;

        public Func<double> Rand;                     // Math.random
        public Func<bool> Season;                     // a summer evening of the year (null: yes)
        public Func<double> Eve, RainK;               // eve; weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamPX = () => 0, CamPZ = () => 30;   // cam.tx, cam.tz; the camera's x, z
        public Func<string, bool> ChronOnce;
        public bool Reduced;                          // reducedMotion

        public double K, Fk, T = 3;                   // heatK, heatFk, heatT
        public int N;                                 // heatN
        public readonly List<HeatFlicker> Queue = new List<HeatFlicker>();   // heatQ
        public double X, Y, Z, Sx = 1, Sy = 1;        // heatSpr: where and how big
        public bool Visible;                          // heatSpr.visible
        public double Opacity;                        // heatSpr.material.opacity
        public double Glow;                           // k: how far the sky turns, the sky light grows

        public HeatLightning(int seed = 60)
        {
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // heatFlash
        public void Flash()
        {
            double dx = CamX() - CamPX(), dz = CamZ() - CamPZ(), a = Math.Atan2(dx, dz) + (Rand() - .5) * 1.2, d = 34 + Rand() * 10;
            X = CamX() + Math.Sin(a) * d; Y = 5 + Rand() * 4; Z = CamZ() + Math.Cos(a) * d;
            Sx = 26 + Rand() * 12; Sy = 11 + Rand() * 4;
            int fl = 1 + (int)Math.Floor(Rand() * 3);
            for (int q = 0; q < fl; q++) { var e = new HeatFlicker(); e.T = q * (.09 + Rand() * .12); e.K = .55 + Rand() * .45; Queue.Add(e); }
            N++;
            if (N >= 2) ChronOnce?.Invoke(CHRON);
        }

        public void Update(double dt, double t)
        {
            bool on = (Season == null || Season()) && (Eve != null ? Eve() : 0) > .45 && !((RainK != null ? RainK() : 0) > .2);
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .5);
            if (K > .3 && (T -= dt) <= 0) { T = 3 + Rand() * 6; Flash(); }
            for (int q = Queue.Count - 1; q >= 0; q--)
            {
                var e = Queue[q];
                if ((e.T -= dt) <= 0) { Fk = Math.Max(Fk, e.K); Queue.RemoveAt(q); }
            }
            Fk = Math.Max(0, Fk - dt * (Reduced ? 2 : 4));
            double k = Fk * K * (Reduced ? .5 : 1);
            Visible = k > .01; Opacity = k * OPACITY;
            Glow = Visible ? k : 0;
        }

        // skyNow.lerp(HEAT_SKY, k * .32) on a linear colour
        public static double[] Tint(double[] sky, double glow)
        {
            if (glow <= .01) return sky;
            var h = Evening.Lin(SKY); double f = glow * SKY_K;
            return new[] { sky[0] + (h[0] - sky[0]) * f, sky[1] + (h[1] - sky[1]) * f, sky[2] + (h[2] - sky[2]) * f };
        }

        // the sprite's picture (heatTex, 128 × 64): five soft white blobs drawn over each other; its alpha at (x, y) in pixels
        public static double TexAlpha(double x, double y)
        {
            double a = 0;
            foreach (var b in BLOBS)
            {
                double r = Math.Sqrt((x - b[0]) * (x - b[0]) + (y - b[1]) * (y - b[1])), ab = r >= b[2] ? 0 : .75 * (1 - r / b[2]);
                a = ab + a * (1 - ab);
            }
            return a;
        }
        static readonly double[][] BLOBS = { new double[] { 64, 38, 40 }, new double[] { 34, 42, 26 }, new double[] { 94, 40, 30 }, new double[] { 52, 26, 22 }, new double[] { 78, 28, 20 } };
    }
}
