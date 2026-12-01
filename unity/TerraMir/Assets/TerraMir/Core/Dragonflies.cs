// The dragonflies over the ponds near the camera (step U153), the prototype's updateDragonflies: by day in summer, not in rain
// over .3, every 2.5 s one more (up to four) comes out over a water cell by the shore within 18 × 12 of where the camera looks.
// Each hovers there, drifting a little, then darts off at 3.2 a second to a spot up to a cell from where it came out, and hovers
// again. After 40..65 s, when the camera looks away (16 across, 12 along) or the weather turns, it rises and fades. Each has its
// own colour; its see-through wings flicker. The first one fully in goes into the chronicle. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Dragonfly
    {
        public bool On, Out;
        public int K;                          // its colour (DF_COL)
        public double X, Z, Tx, Tz, Hx, Hz, T, G, Rot, Life, Ph;
        public string St;                      // hover, dart
    }

    public sealed class Dragonflies
    {
        public const int N = 4;                // DF_N
        public const string CHRON = "df1";     // «Летом над прудами закружили стрекозы»
        public static readonly int[] COL = { 0x3d8fd6, 0x2fb6a8, 0xd2503a, 0x5aa0e0 };   // DF_COL
        public readonly List<Dragonfly> List = new List<Dragonfly>();
        public Func<double> Rand;              // Math.random
        public Func<double> Eve;               // eve
        public Func<double> RainK;             // weather.k while it rains, else 0
        public Func<double> CamX, CamZ;        // cam.tx, cam.tz
        public Func<int, bool> Water;          // waterAt(c)
        public Func<string, bool> ChronOnce;
        public double DfT = 3;                 // dfT: seconds to the next look
        public int Shown;                      // dfMesh.count
        // this frame's dragonflies in draw order: where (x, y, z), the turn about y, the size, the wings' flicker (scale x);
        // and each one's colour
        public readonly double[][] At = new double[N][];
        public readonly int[] Col = new int[N];
        readonly LandShape land; readonly Lands lands;
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS

        public Dragonflies(LandShape land, Lands lands, int seed = 153)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { List.Add(new Dragonfly { K = k }); At[k] = new double[6]; }
        }

        // dfSpot(): a water cell out of the fog with land beside it, round where the camera looks
        public bool Spot(double cx, double cz, out double x, out double z)
        {
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            x = z = 0;
            for (int q = 0; q < 50; q++)
            {
                int i = ci + (int)Math.Floor((Rand() - .5) * 18), j = cj + (int)Math.Floor((Rand() - .5) * 12);
                if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j);
                if (Water == null || !Water(c) || lands.Hidden(c)) continue;
                for (int k = 0; k < 4; k++)
                {
                    int a = i + DX[k], b = j + DZ[k];
                    if (land.Inb(a, b) && !Water(land.Idx(a, b))) { x = i + .5; z = j + .5; return true; }
                }
            }
            return false;
        }

        // updateDragonflies(dt, t): seasonNow is summer here
        public void Update(double dt, double t)
        {
            double cx = CamX != null ? CamX() : 0, cz = CamZ != null ? CamZ() : 0;
            bool want = (Eve != null ? Eve() : 0) < .55 && !((RainK != null ? RainK() : 0) > .3);
            if ((DfT -= dt) <= 0)
            {
                DfT = 2.5;
                if (want && List.FindAll(o => o.On).Count < N)
                {
                    var d = List.Find(o => !o.On);
                    bool got = Spot(cx, cz, out double px, out double pz);
                    if (d != null && got)
                    {
                        d.On = true; d.Hx = px; d.Hz = pz; d.X = px; d.Z = pz; d.Tx = px; d.Tz = pz; d.St = "hover"; d.T = 1; d.G = 0;
                        d.Rot = Rand() * 6.28; d.Life = 40 + Rand() * 25; d.Out = false; d.Ph = Rand() * 6;
                    }
                }
            }
            int n = 0;
            foreach (var d in List)
            {
                if (!d.On) continue;
                d.Life -= dt;
                if (d.Life < 0 || !want || Math.Abs(d.X - cx) > 16 || Math.Abs(d.Z - cz) > 12) d.Out = true;
                d.G = d.Out ? d.G - dt * 1.2 : Math.Min(1, d.G + dt * 1.5);
                if (d.G <= 0 && d.Out) { d.On = false; continue; }
                if (d.St == "hover")
                {
                    d.X += Math.Sin(t * 3.1 + d.Ph) * .04 * dt; d.Z += Math.Cos(t * 2.7 + d.Ph) * .04 * dt;
                    if ((d.T -= dt) <= 0)
                    {
                        double a = Rand() * 6.283, r = .3 + Rand() * .7;
                        d.Tx = d.Hx + Math.Sin(a) * r; d.Tz = d.Hz + Math.Cos(a) * r; d.St = "dart";
                    }
                }
                else
                {
                    double dx = d.Tx - d.X, dz = d.Tz - d.Z, L = Math.Sqrt(dx * dx + dz * dz), sp = 3.2 * dt;
                    if (L <= sp) { d.X = d.Tx; d.Z = d.Tz; d.St = "hover"; d.T = .5 + Rand() * 1.8; }
                    else { d.X += dx / L * sp; d.Z += dz / L * sp; d.Rot = Math.Atan2(dx, dz); }
                }
                if (n >= N) continue;
                double gy = land.SampleY(TerraMath.Clamp(d.X, 0, land.W - .01), TerraMath.Clamp(d.Z, 0, land.H - .01));
                var A = At[n];
                A[0] = d.X + TerraMath.Wdx(d.X, d.Z);
                A[1] = Math.Max(LandShape.WATER, gy) + .3 + Math.Sin(t * 1.7 + d.Ph) * .05 + (d.Out ? (1 - d.G) * 1.5 : 0);
                A[2] = d.Z + TerraMath.Wdz(d.X, d.Z);
                A[3] = d.Rot; A[4] = Math.Max(.001, d.G) * 1.6; A[5] = .65 + .35 * Math.Abs(Math.Sin(t * 45 + d.Ph));
                Col[n++] = d.K;
                if (d.G > .9) ChronOnce?.Invoke(CHRON);
            }
            Shown = n;
        }
    }
}
