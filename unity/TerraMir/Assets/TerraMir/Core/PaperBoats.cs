// Paper boats (step U118), the prototype's launchPaper and updatePapers: a child on the low shore (kidPaper in Core/Kids)
// sets a boat on the water every 14 s. It goes off the way it was pushed, slowing over 10 s, and drifts with the wind,
// stopping short (and slowing) at the shore, turning slowly to where it goes and rocking; it grows in .4 s and fades over
// its last 2 s (18-26 s in all). Six at most, the oldest giving way; the second goes into the chronicle (paper1).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PaperBoats
    {
        public const int MAX = 6;
        public const string CHRON = "paper1";   // «Дети впервые пустили по пруду бумажные кораблики»

        // papers[]: where it is, the way it was pushed (A) and the way it heads (H), its speed, age and life, its rocking's
        // phase; and where paperM draws it this frame: at (Dx, Dy, Dz), turned YXZ by (Rx, Ry, Rz), scaled S
        public sealed class Boat
        {
            public double X, Z, A, H, Vx, Vz, T, L, Ph;
            public double Dx, Dy, Dz, Rx, Ry, Rz, S;
        }

        public readonly List<Boat> List = new List<Boat>();
        public int N;                                    // paperN: boats launched
        public Func<double> Rnd;                         // Math.random
        public Func<string, bool> ChronOnce;
        public Action<double, double> Ripple;            // ripple(x, z) (Core/FishJumps)
        readonly LandShape land; readonly Construction sites; readonly Wind wind; readonly Random rnd;

        public PaperBoats(LandShape land, Construction sites, Wind wind, int seed = 118)
        {
            this.land = land; this.sites = sites; this.wind = wind; rnd = new Random(seed); Rnd = rnd.NextDouble;
        }

        // launchPaper(x, z, a): only on water
        public void Launch(double x, double z, double a)
        {
            if (!sites.WaterAt(Guide.CellAt(land, x, z))) return;
            if (List.Count >= MAX) List.RemoveAt(0);
            var b = new Boat { X = x, Z = z, A = a, H = a, Vx = Math.Sin(a) * .1, Vz = Math.Cos(a) * .1 };
            b.L = 18 + Rnd() * 8; b.Ph = Rnd() * 6;
            List.Add(b); N++;
            Ripple?.Invoke(x, z);
            if (N >= 2) ChronOnce?.Invoke(CHRON);
        }

        // updatePapers(dt, t): after the children (who launch them) are posed
        public void Update(double dt, double t)
        {
            double wa = wind != null ? wind.A : 0, ws = wind != null ? wind.S : 0;
            for (int q = List.Count - 1; q >= 0; q--)
            {
                var b = List[q]; b.T += dt;
                if (b.T >= b.L) { List.RemoveAt(q); continue; }
                double f = Math.Max(0, 1 - b.T / 10), e = Math.Min(1, dt * .6);
                double tx = Math.Sin(b.A) * .09 * f + Math.Sin(wa) * ws * .06, tz = Math.Cos(b.A) * .09 * f + Math.Cos(wa) * ws * .06;
                b.Vx += (tx - b.Vx) * e; b.Vz += (tz - b.Vz) * e;
                double nx = b.X + b.Vx * dt, nz = b.Z + b.Vz * dt;
                if (sites.WaterAt(Guide.CellAt(land, nx, nz))) { b.X = nx; b.Z = nz; } else { b.Vx *= .5; b.Vz *= .5; }
                if (Math.Sqrt(b.Vx * b.Vx + b.Vz * b.Vz) > .01)
                {
                    double d = ((Math.Atan2(b.Vx, b.Vz) - b.H) % (Math.PI * 2) + Math.PI * 3) % (Math.PI * 2) - Math.PI;
                    b.H += d * Math.Min(1, dt * .8);
                }
                b.S = Math.Max(.001, Math.Min(1, Math.Min(b.T / .4, (b.L - b.T) / 2)));
                b.Dx = b.X + TerraMath.Wdx(b.X, b.Z); b.Dy = LandShape.WATER + .004 + Math.Sin(t * 2.3 + b.Ph) * .004; b.Dz = b.Z + TerraMath.Wdz(b.X, b.Z);
                b.Rx = Math.Sin(t * 1.9 + b.Ph) * .08; b.Ry = b.H - Math.PI / 2; b.Rz = Math.Sin(t * 1.4 + b.Ph) * .05;
            }
        }
    }
}
