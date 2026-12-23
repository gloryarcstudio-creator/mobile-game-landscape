// The frogs on the water lilies (step U157), the prototype's updateFrogs: while there are lilies (step U156), one frog for every
// three of them (six at most) takes a free lily of its own and sits on it, growing in. Now and then (every 3..17 s) it jumps
// to a free lily within 2.5, or (three times in ten, or with none free) dives in where it sits, splashing, and comes up on a
// lily a few seconds later. In the evening, every 6..16 s, one of the sitting frogs croaks, its throat puffing out (its sound
// the prototype's, which the port has not); the first croak goes into the chronicle. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Frog
    {
        public int K = -1, Nk = -1;              // its lily, the lily it jumps to
        public string St = "sit";                // sit, jump, dive, under
        public double T, X, Z, Fx, Fz, U, Rot, G = 1, Cr;
    }

    public sealed class Frogs : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const int N = 6;                  // FROG_N
        public const string CHRON = "frog1";     // «Летним вечером на прудах заквакали лягушки»
        public readonly List<Frog> List = new List<Frog>();
        public Func<double> Rand;                // Math.random
        public Func<double> Eve;                 // eve
        public Action<int> Splash;               // spawnClods(c)
        public Func<string, bool> ChronOnce;
        public double CroakT = 10;               // croakT
        public int Croaks;                       // croaks
        public int Shown;                        // frogMesh.count
        // this frame's frogs in draw order: where (x, y, z), the turn about y, the scale (x, y, z: the throat puffs it)
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly Lilies lilies;

        public Frogs(LandShape land, Lilies lilies, int seed = 157)
        {
            this.land = land; this.lilies = lilies;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { List.Add(new Frog { T = 3 + Rand() * 8, Rot = k * 1.3 }); At[k] = new double[7]; }
        }

        bool Taken(Frog f, int z) => List.Exists(o => o != f && (o.K == z || o.Nk == z));

        // updateFrogs(dt, t) with the water at height wy (water.position.y); spring and summer here, so the lilies decide
        public void Update(double dt, double t, double wy)
        {
            var L = lilies.List; int nl = L.Count;
            int max = nl > 0 ? Math.Min(N, (int)Math.Ceiling(nl / 3.0)) : 0, n = 0;
            for (int q = 0; q < N; q++)
            {
                var f = List[q];
                if (q >= max) { f.K = -1; continue; }
                if (f.K < 0 || f.K >= nl)
                {
                    f.K = -1;
                    for (int z = (q * 5 + 2) % nl, m = 0; m < nl; m++, z = (z + 1) % nl)
                        if (!Taken(f, z)) { f.K = z; break; }
                    if (f.K < 0) continue;
                    f.St = "sit"; f.G = 0; f.T = 3 + Rand() * 8;
                }
                var lp = L[f.K]; double y = wy + .025;
                if (f.St == "sit")
                {
                    f.X = lp.X; f.Z = lp.Z; f.G = Math.Min(1, f.G + dt * 2);
                    if ((f.T -= dt) <= 0)
                    {
                        f.Fx = f.X; f.Fz = f.Z; f.U = 0;
                        var cand = new List<int>();
                        for (int z = 0; z < nl; z++)
                        {
                            var o = L[z]; double dx = o.X - lp.X, dz = o.Z - lp.Z, d = Math.Sqrt(dx * dx + dz * dz);
                            if (z != f.K && d < 2.5 && d > .3 && !Taken(f, z)) cand.Add(z);
                        }
                        if (cand.Count > 0 && Rand() < .7)
                        {
                            f.Nk = cand[(int)Math.Floor(Rand() * cand.Count)]; f.St = "jump";
                            f.Rot = Math.Atan2(L[f.Nk].X - f.X, L[f.Nk].Z - f.Z);
                        }
                        else { f.St = "dive"; f.Rot += (Rand() - .5) * 2; }
                    }
                }
                if (f.St == "jump")
                {
                    if (f.Nk < 0 || f.Nk >= nl) { f.St = "sit"; f.Nk = -1; continue; }
                    var to = L[f.Nk];
                    f.U += dt / .55;
                    double u = Math.Min(1, f.U);
                    f.X = f.Fx + (to.X - f.Fx) * u; f.Z = f.Fz + (to.Z - f.Fz) * u; y += Math.Sin(Math.PI * u) * .35;
                    if (u >= 1) { f.K = f.Nk; f.Nk = -1; f.St = "sit"; f.T = 5 + Rand() * 12; }
                }
                else if (f.St == "dive")
                {
                    f.U += dt / .45;
                    double u = Math.Min(1, f.U);
                    f.X = f.Fx + Math.Sin(f.Rot) * .45 * u; f.Z = f.Fz + Math.Cos(f.Rot) * .45 * u; y += Math.Sin(Math.PI * u) * .22 - u * .05;
                    if (u >= 1) { Splash?.Invoke(Guide.CellAt(land, f.X, f.Z)); f.St = "under"; f.T = 3 + Rand() * 4; continue; }
                }
                else if (f.St == "under")
                {
                    if ((f.T -= dt) <= 0) { f.St = "sit"; f.G = 0; f.T = 4 + Rand() * 10; }
                    continue;
                }
                if (f.Cr > 0) f.Cr -= dt;
                double bulge = f.Cr > 0 ? Math.Abs(Math.Sin(f.Cr * 16)) * .3 : 0, g = Math.Max(.01, f.G);
                var A = At[n++];
                A[0] = f.X + TerraMath.Wdx(f.X, f.Z); A[1] = y; A[2] = f.Z + TerraMath.Wdz(f.X, f.Z); A[3] = f.Rot;
                A[4] = g * (1 + bulge * .3); A[5] = g * (1 + bulge); A[6] = g;
            }
            Shown = n;
            if (n > 0 && (Eve != null ? Eve() : 0) > .45 && (CroakT -= dt) <= 0)
            {
                CroakT = 6 + Rand() * 10;
                var c = List.Find(o => o.K >= 0 && o.St == "sit" && o.G > .9);
                if (c != null) { c.Cr = .55; Croaks++; this.Beep(150, .07, .018, "square", 110); this.Beep(130, .09, .018, "square", 95, .11); ChronOnce?.Invoke(CHRON); }
            }
        }
    }
}
