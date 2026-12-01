// The gulls over the water near the shore (step U155), the prototype's updateGulls: by day, not in rain over .4, five gulls
// fade in (over a few seconds) and circle 1.4..3 round a spot over open water (three of the four cells two away are water too)
// within 20 × 14 of where the camera looks, each its own way round at its own height, banking, now gliding, now beating their
// wings. Every 15 s the spot moves halfway to a new one. Every 12..28 s one of them dives to the water (a ring spreads where
// it touches) and climbs back. Once they are all in, the chronicle notes them. Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Gulls
    {
        public const int N = 5;                 // GU_N
        public const string CHRON = "gull1";    // «Над берегом закружили чайки»
        public Func<double> Rand;               // Math.random
        public Func<double> Eve;                // eve
        public Func<double> RainK;              // weather.k while it rains, else 0
        public Func<double> CamX, CamZ;         // cam.tx, cam.tz
        public Func<int, bool> Water;           // waterAt(c)
        public Action<double, double> Ripple;   // ripple(x, z) (FishJumps.Ripple)
        public Func<string, bool> ChronOnce;
        public double K, X, Z, T, Dive = 10;    // guK, guX, guZ, guT, guDive
        public int Dives;                       // guDives
        public int Shown;                       // gullMesh.count
        // GU_P: each gull's phase, reach, speed (its sign the way round), height; how far into a dive (0 when not), whether it
        // has touched the water
        public readonly double[] Ph = new double[N], Rad = new double[N], Spd = new double[N], Ht = new double[N], DiveE = new double[N];
        public readonly bool[] Hit = new bool[N];
        // this frame's gulls: where (x, y, z), the rotation in YXZ order (pitch about x, turn about y, bank about z), the wings'
        // width (scale x)
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly Lands lands;
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS

        public Gulls(LandShape land, Lands lands, int seed = 155)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++)
            {
                Ph[k] = k * 1.3 + TerraMath.Hash(k, 3) * 2; Rad[k] = 1.4 + TerraMath.Hash(k, 5) * 1.6;
                Spd[k] = (.32 + TerraMath.Hash(k, 8) * .18) * (k % 2 == 1 ? 1 : -1); Ht[k] = 1.2 + TerraMath.Hash(k, 2) * .6;
                At[k] = new double[7];
            }
        }

        // gullSpot(): a water cell out of the fog with open water round it, round where the camera looks
        public bool Spot(double cx, double cz, out double x, out double z)
        {
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            x = z = 0;
            for (int q = 0; q < 50; q++)
            {
                int i = ci + (int)Math.Floor((Rand() - .5) * 20), j = cj + (int)Math.Floor((Rand() - .5) * 14);
                if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j);
                if (Water == null || !Water(c) || lands.Hidden(c)) continue;
                int w = 0;
                for (int k = 0; k < 4; k++)
                {
                    int a = i + DX[k] * 2, b = j + DZ[k] * 2;
                    if (land.Inb(a, b) && Water(land.Idx(a, b))) w++;
                }
                if (w >= 3) { x = i + .5; z = j + .5; return true; }
            }
            return false;
        }

        // updateGulls(dt, t): seasonNow is summer here
        public void Update(double dt, double t)
        {
            bool on = (Eve != null ? Eve() : 0) < .6 && !((RainK != null ? RainK() : 0) > .4);
            if ((T -= dt) <= 0)
            {
                T = 15;
                double px = 0, pz = 0;
                bool got = on && Spot(CamX != null ? CamX() : 0, CamZ != null ? CamZ() : 0, out px, out pz);
                if (got)
                {
                    if (K < .05) { X = px; Z = pz; }
                    X += (px - X) * .5; Z += (pz - Z) * .5;
                }
                else if (on && K < .05) T = 4;
            }
            K += ((on && (X != 0 || Z != 0) ? 1 : 0) - K) * Math.Min(1, dt * .3);
            if (K < .02) { Shown = 0; return; }
            if ((Dive -= dt) <= 0)
            {
                Dive = 12 + Rand() * 16;
                int g = (int)Math.Floor(Rand() * N);
                if (DiveE[g] == 0) DiveE[g] = .001;
            }
            for (int k = 0; k < N; k++)
            {
                double u = t * Spd[k] + Ph[k], x = X + Math.Sin(u) * Rad[k], z = Z + Math.Cos(u) * Rad[k];
                double y = LandShape.WATER + Ht[k] + Math.Sin(t * .5 + Ph[k]) * .15, pitch = 0;
                if (DiveE[k] != 0)
                {
                    DiveE[k] += dt / 2.4;
                    double e = Math.Min(1, DiveE[k]), s = Math.Sin(Math.PI * e);
                    y = LandShape.WATER + Ht[k] * (1 - s) + .06 * s; pitch = e < .5 ? .5 : -.4;
                    if (e > .48 && !Hit[k]) { Hit[k] = true; Ripple?.Invoke(x, z); Dives++; }
                    if (e >= 1) { DiveE[k] = 0; Hit[k] = false; }
                }
                bool flap = DiveE[k] != 0 || Math.Sin(t * .7 + Ph[k] * 2) > .55;
                double wx = TerraMath.Clamp(x, 0, land.W - .01), wz = TerraMath.Clamp(z, 0, land.H - .01);
                var A = At[k];
                A[0] = x + TerraMath.Wdx(wx, wz); A[1] = y; A[2] = z + TerraMath.Wdz(wx, wz);
                A[3] = pitch; A[4] = u + (Spd[k] > 0 ? Math.PI / 2 : -Math.PI / 2); A[5] = (Spd[k] > 0 ? -1 : 1) * .3;
                A[6] = flap ? .55 + .45 * Math.Abs(Math.Sin(t * 8 + Ph[k])) : 1;
            }
            Shown = N;
            if (K > .9) ChronOnce?.Invoke(CHRON);
        }

        // guD's scale: (guK × 1.15 × wings, guK × 1.15, guK × 1.15)
        public double Size => K * 1.15;
    }
}
