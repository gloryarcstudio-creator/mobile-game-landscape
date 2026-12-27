// The swallows over the summer meadows near the camera (step U151), the prototype's updateSwallows: by day in summer, not in
// rain over .3, six swallows fade in (over a few seconds) and swoop in figures of eight 1.3..2.5 wide round a centre .4 or so
// above the ground or water, now gliding, now beating their wings. Every 18 s the centre picks a new meadow spot (hareOk)
// within 4 × 3 of where the camera looks and drifts there. Once they are all in, the chronicle notes them. Looks only.
// Step U923: in a village four of the six flew inside the houses. With Over they look a second ahead along their way and are over a roof or a crown when they come to it, then down to the grass again.
using System;

namespace TerraMir.Core
{
    public sealed class Swallows
    {
        public const int N = 6;               // SW_N
        public const string CHRON = "swal1";  // «Летом над лугами закружили ласточки»
        public Func<double> Rand;             // Math.random
        public Func<double> Eve;              // eve
        public Func<double> RainK;            // weather.k while it rains, else 0
        public Func<double> CamX, CamZ;       // cam.tx, cam.tz
        public Func<int, bool> Ok;            // hareOk: a meadow spot
        public Func<string, bool> ChronOnce;
        public double K, T, CX, CZ, TX, TZ;   // swK, swT, swCX, swCZ, swTX, swTZ
        public int Shown;                     // swMesh.count
        // SW_P: each swallow's phase, reach, speed and second phase
        public readonly double[] Ph = new double[N], R = new double[N], W = new double[N], Ph2 = new double[N];
        // this frame's swallows: where (x, y, z), the turn about y, the bank about z, the wings' width (scale x), the size
        public readonly double[][] At = new double[N][];
        public Func<double, double, double, double> Over;   // how high what stands within a distance of a point as drawn reaches (LandView.Over); null: they do not look, the page's way
        public readonly double[] Climb = new double[N];     // how steeply each goes up, in radians
        const double EACH = .2, ROOM = .3, ABOVE = .2, FAST = 3.2; const int AHEAD = 7; readonly double[,] tops = new double[N, AHEAD + 1]; readonly double[] high = new double[N]; long told = -1; bool aloft;
        readonly LandShape land;

        public Swallows(LandShape land, int seed = 151)
        {
            this.land = land;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++)
            {
                Ph[k] = k * 1.07; R[k] = 1.3 + TerraMath.Hash(k, 9) * 1.2; W[k] = 1.05 + TerraMath.Hash(k, 4) * .5; Ph2[k] = TerraMath.Hash(k, 7) * 6;
                At[k] = new double[6];
            }
        }

        // updateSwallows(dt, t): seasonNow is summer here
        public void Update(double dt, double t)
        {
            bool on = (Eve != null ? Eve() : 0) < .5 && !((RainK != null ? RainK() : 0) > .3);
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .4);
            if (K < .02) { Shown = 0; aloft = false; return; }
            if ((T -= dt) <= 0)
            {
                T = 18;
                bool got = false; double bx = 0, bz = 0;
                double cx = CamX != null ? CamX() : 0, cz = CamZ != null ? CamZ() : 0;
                for (int k = 0; k < 20; k++)
                {
                    int i = (int)Math.Floor(cx + (Rand() - .5) * 8), j = (int)Math.Floor(cz + (Rand() - .5) * 6);
                    if (land.Inb(i, j) && Ok != null && Ok(land.Idx(i, j))) { got = true; bx = i + .5; bz = j + .5; break; }
                }
                if (got)
                {
                    if (CX == 0 && CZ == 0) { CX = bx; CZ = bz; }
                    TX = bx; TZ = bz;
                }
            }
            if (TX != 0 || TZ != 0) { CX += (TX - CX) * Math.Min(1, dt * .15); CZ += (TZ - CZ) * Math.Min(1, dt * .15); }
            if (Over != null) { Look(t); Part(t); }
            for (int k = 0; k < N; k++)
            {
                double u = t * W[k] + Ph[k], x = CX + Math.Sin(u) * R[k], z = CZ + Math.Sin(2 * u + Ph2[k]) * R[k] * .6;
                double dx = Math.Cos(u) * R[k], dz = 2 * Math.Cos(2 * u + Ph2[k]) * R[k] * .6;
                double gy = land.SampleY(TerraMath.Clamp(x, 0, land.W - .01), TerraMath.Clamp(z, 0, land.H - .01));
                bool glide = Math.Sin(t * 1.3 + Ph[k] * 3) > .4;
                double fl = glide ? 1 : .55 + .45 * Math.Abs(Math.Sin(t * 20 + Ph[k]));
                var A = At[k];
                A[0] = x + TerraMath.Wdx(x, z); A[1] = Math.Max(gy, LandShape.WATER) + .4 + Math.Sin(u * 1.7) * .22; A[2] = z + TerraMath.Wdz(x, z);
                if (Over != null)
                {
                    double most = 0; for (int q = 0; q <= AHEAD; q++) most = Math.Max(most, tops[k, q]); double to = Math.Max(A[1], most + ABOVE + Math.Sin(u * 1.7) * .1); to += Lift(k, A[0], to, A[2]); double was = aloft ? high[k] : to; high[k] = was + Math.Max(-FAST * dt, Math.Min(FAST * dt, (to - was) * (1 - Math.Exp(-(to > was ? 6 : 2.2) * dt)))); A[1] = high[k];
                    double way = TerraMath.JsHypot(dx, dz) * W[k] * dt, up = aloft && way > 1e-6 ? Math.Atan2(high[k] - was, way) : 0; Climb[k] += (Math.Max(-.8, Math.Min(.8, up)) - Climb[k]) * (1 - Math.Exp(-7 * dt));
                }
                A[3] = Math.Atan2(dx, dz); A[4] = -Math.Sin(u) * .5; A[5] = fl;
            }
            Shown = N; aloft = true;
            if (K > .9) ChronOnce?.Invoke(CHRON);
        }

        // step U981: two whose ways cross came through each other. Whoever would come near one before it in the row flies over it: `near` says how near the two are now or a little later, 0 to 1
        const double WIDE = .62, OVER = .27, SOON = .15; const int LATER = 6; readonly double[,] near = new double[N, N];
        void Part(double t)
        {
            for (int k = 1; k < N; k++) for (int o = 0; o < k; o++)
            {
                double least = 9; for (int q = 0; q <= LATER; q++)
                {
                    double s = t + q * SOON, u = s * W[k] + Ph[k], v = s * W[o] + Ph[o], dx = Math.Sin(u) * R[k] - Math.Sin(v) * R[o], dz = (Math.Sin(2 * u + Ph2[k]) * R[k] - Math.Sin(2 * v + Ph2[o]) * R[o]) * .6; least = Math.Min(least, dx * dx + dz * dz);
                }
                double d = Math.Max(0, Math.Min(1, 1.6 * (1 - Math.Sqrt(least) / WIDE))); near[k, o] = d * d * (3 - 2 * d);
            }
        }
        double Lift(int k, double x, double y, double z) { double up = 0; for (int o = 0; o < k; o++) if (near[k, o] > 0) up = Math.Max(up, near[k, o] * (At[o][1] + OVER - y)); return up; }

        // what is under the way of each from now to a little over a second from now, one place more every EACH; the ground itself does not count, they follow it anyway
        void Look(double t)
        {
            long now = (long)Math.Floor(t / EACH); if (told < now - 1 || told > now + AHEAD) told = now - 1;
            for (; told < now + AHEAD;)
            {
                told++; double s = told * EACH, on = 1 - Math.Exp(-.15 * Math.Max(0, s - t)), cx = TX != 0 || TZ != 0 ? CX + (TX - CX) * on : CX, cz = TX != 0 || TZ != 0 ? CZ + (TZ - CZ) * on : CZ;
                for (int k = 0; k < N; k++)
                {
                    double u = s * W[k] + Ph[k], x = cx + Math.Sin(u) * R[k], z = cz + Math.Sin(2 * u + Ph2[k]) * R[k] * .6, gx = TerraMath.Clamp(x, 0, land.W - .01), gz = TerraMath.Clamp(z, 0, land.H - .01);
                    double top = Over(x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), ROOM), ground = Math.Max(LandShape.WATER, land.SampleY(gx, gz)); tops[k, (int)(told % (AHEAD + 1))] = top > ground + .25 ? top : 0;
                }
            }
        }

        // swD's scale: (swK × 1.3 × wings, swK × 1.3, swK × 1.3)
        public double Size => K * 1.3;
    }
}
