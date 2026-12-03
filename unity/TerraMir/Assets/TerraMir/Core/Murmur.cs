// The starlings' murmuration (step U172), the prototype's updateMurmur in late summer: on evenings late in summer (the summer
// phase over .6, the evening between .4 and .8, no rain over .3) a flock of 180 starlings swirls in the sky ahead of the camera
// for 32 to 48 s, then is gone for 50 to 110 s (it looks again every 6 s while the evening is not right); it folds and
// stretches, turning slowly, and fades in and out. The flock's shape is kept here in the camera's own axes (right, up, ahead);
// the view puts it ahead of the camera at a screen point drifting left and right. The first time the chronicle notes it.
// Autumn's evenings are autumn's. Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Murmur
    {
        public const int N = 180;                // MUR_N
        public const string CHRON = "mur1";      // «Вечером в конце лета над долиной закружила огромная стая скворцов»
        public Func<double> Rand;                // Math.random
        public Func<double> Phase;               // seasonPos() % 1 in summer: summerPhase325
        public Func<double> Eve;                 // eve
        public Func<double> RainK;               // weather.k while it rains, else 0
        public Func<double> CamDist;             // cam.dist
        public Func<string, bool> ChronOnce;
        public bool ReducedMotion;               // reducedMotion: the flock holds still
        public double K, T = 20;                 // murK, murT
        public bool On, Shown;                   // murOn, murPts.visible
        public double D, U;                      // how far ahead of the camera, the flock's clock (t; 0 with reduced motion)
        public readonly double[][] P = new double[N][];      // murP: each bird's place in the unit ball and its phase
        public readonly double[][] Local = new double[N][];  // this frame's birds in the camera's axes: right, up, ahead

        public Murmur(int seed = 172)
        {
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++)
            {
                double x, y, z;
                do { x = Rand() * 2 - 1; y = Rand() * 2 - 1; z = Rand() * 2 - 1; } while (x * x + y * y + z * z > 1);
                P[k] = new[] { x, y, z, Rand() * 6.28 };
                Local[k] = new double[3];
            }
        }

        // murV's screen point (normalised device coordinates, x and y) the flock sits at
        public double ScreenX => Math.Sin(U * .05) * .3;
        public const double SCREEN_Y = .42;

        // updateMurmur(dt, t), summer
        public void Update(double dt, double t)
        {
            double eve = Eve != null ? Eve() : 0;
            bool ok = (Phase != null ? Phase() : 0) > .6 && eve > .4 && eve < .8 && !((RainK != null ? RainK() : 0) > .3);
            if ((T -= dt) <= 0)
            {
                if (On) { On = false; T = 50 + Rand() * 60; }
                else if (ok) { On = true; T = 32 + Rand() * 16; }
                else T = 6;
            }
            K += ((On && ok ? 1 : 0) - K) * Math.Min(1, dt * .35);
            if (K < .01) { Shown = false; return; }
            U = ReducedMotion ? 0 : t; D = (CamDist != null ? CamDist() : 40) * .55 + 2;
            double u = U, S = .055 * D * (.4 + .6 * K), ax = 2.2 + .9 * Math.Sin(u * .31), az = 1.2 + .5 * Math.Cos(u * .27), th = u * .12, ct = Math.Cos(th), st = Math.Sin(th);
            for (int k = 0; k < N; k++)
            {
                var p = P[k];
                double x = p[0] * ax, z = p[2] * az, y = p[1] * (.55 + .35 * Math.Sin(u * .43 + p[0] * 1.5)) + .35 * Math.Sin(u * .9 + p[0] * 2.2) + .03 * Math.Sin(u * 3 + p[3]);
                var L = Local[k];
                L[0] = (x * ct - z * st) * S; L[1] = y * S; L[2] = (x * st + z * ct) * S * .6;
            }
            Shown = true;
            if (K > .8) ChronOnce?.Invoke(CHRON);
        }
    }
}
