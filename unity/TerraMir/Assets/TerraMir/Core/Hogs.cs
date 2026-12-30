// The hedgehogs by the bushes on summer evenings (step U161), the prototype's updateHogs in summer: while the evening is
// between .3 and .9 (and not in heavy rain), every 20..45 s, up to two at a time, a hedgehog comes out by a bush (or an orchard
// or fruit tree, then with an apple on its back) within 10 × 9 of where the camera looks. It sniffs about, its nose bobbing,
// then trundles to a spot within 2 on the same level (open ground, flowers or bushes, and the way there too), and sniffs again.
// When the evening ends, the rain comes or the camera looks more than 16 away, it fades. The first one fully out goes into the
// chronicle. Autumn's hedgehogs the port has not (it is always summer). Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hog
    {
        public int C0;                           // its bush
        public double X, Z, Tx, Tz, T, G, Rot;
        public string St;                        // sniff, walk
        public bool Apple, Out;
    }

    public sealed class Hogs
    {
        public const int N = 2;                  // HOG_N
        public const string CHRON = "hog1";      // «Осенью у кустов показался ёжик»
        public const double SCALE = 1.4;
        public readonly List<Hog> List = new List<Hog>();
        public Func<double> Rand;                // Math.random
        public Func<double> Eve;                 // eve
        public Func<double> RainK;               // weather.k while it rains, else 0
        public Func<double> CamX, CamZ;          // cam.tx, cam.tz
        public Func<string, bool> ChronOnce;
        public double HogT = 4;                  // hogT
        public int Shown;                        // hogMesh.count
        // this frame's hedgehogs: where (x, y, z), the nod about x, the turn about y, the size; and its apple's height
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly Lands lands;
        readonly List<int> L = new List<int>();

        public Hogs(LandShape land, Lands lands, int seed = 161)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[7];
        }

        // hogOk(c, h0): ground it may walk on at level h0
        public bool Ok(int c, int h0)
        {
            int k = land.Obj[c];
            return land.Heights[c] >= 2 && land.Heights[c] == h0 && land.Bld[c] == 0 && !lands.Hidden(c) && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                && (k == 0 || k == 10 || k == Flora.T_BUSH || k == Flora.T_BUSH_EMPTY);
        }

        // step U1165: on Glory's island the coast is smooth and lies under the sea in the corner of a cell of land: no hedgehog goes into the water there, nor down a bank. By a bush: the side of it where one comes out
        bool Firm(double x, double z, int c0) => land.ArtRevision < 455 || !land.Drowned(x, z) && Math.Abs(land.StandY(x, z) - land.StandY(c0 % land.W + .5, c0 / land.W + .5)) < .15;
        bool Way(double x, double z, double tx, double tz, int c0) { if (land.ArtRevision >= 455) for (int k = 1; k <= 8; k++) if (!Firm(x + (tx - x) * k / 8, z + (tz - z) * k / 8, c0)) return false; return true; }
        bool Door(int c, out double x, out double z) { for (int k = 0; k < 8; k++) { double a = Math.PI / 4 * (k % 2 == 0 ? k / 2 : -(k + 1) / 2); x = c % land.W + .5 + Math.Sin(a) * .35; z = c / land.W + .5 + Math.Cos(a) * .35; if (Firm(x, z, c)) return true; } x = z = 0; return false; }

        // hogHome(): a bush, orchard or fruit tree out of the fog round where the camera looks, not another's (-1 when none)
        public int Home(double cx, double cz)
        {
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            L.Clear();
            for (int j = cj - 9; j <= cj + 9; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), k = land.Obj[c];
                    if ((k == Flora.T_BUSH || k == Flora.T_BUSH_EMPTY || k == Flora.T_ORCHARD || k == Flora.T_FRUIT) && !lands.Hidden(c) && !List.Exists(q => q.C0 == c) && Door(c, out _, out _)) L.Add(c);
                }
            return L.Count > 0 ? L[(int)Math.Floor(Rand() * L.Count)] : -1;
        }

        // hogPick(q): a spot within 2 of its bush that it may walk to
        bool Pick(Hog q)
        {
            int i0 = q.C0 % land.W, j0 = q.C0 / land.W, h0 = land.Heights[q.C0];
            for (int n = 0; n < 10; n++)
            {
                double x = i0 + .5 + (Rand() - .5) * 4, z = j0 + .5 + (Rand() - .5) * 4;
                int c = Guide.CellAt(land, x, z);
                if (land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && Ok(c, h0) && Ok(Guide.CellAt(land, (q.X + x) / 2, (q.Z + z) / 2), h0) && Way(q.X, q.Z, x, z, q.C0)) { q.Tx = x; q.Tz = z; return true; }
            }
            return false;
        }

        // updateHogs(dt, t): seasonNow is summer here
        public void Update(double dt, double t)
        {
            double cx = CamX != null ? CamX() : 0, cz = CamZ != null ? CamZ() : 0, eve = Eve != null ? Eve() : 0;
            bool on = eve > .3 && eve < .9 && !((RainK != null ? RainK() : 0) > .5);
            if (on && List.Count < N && (HogT -= dt) <= 0)
            {
                HogT = 20 + Rand() * 25;
                int c0 = Home(cx, cz);
                if (c0 >= 0)
                {
                    int i = c0 % land.W, j = c0 / land.W, k = land.Obj[c0];
                    var h = new Hog { C0 = c0, X = i + .5, Z = j + .5, Tx = i + .5, Tz = j + .5, St = "sniff", T = 1, G = 0, Apple = k == Flora.T_ORCHARD || k == Flora.T_FRUIT };
                    h.Rot = Rand() * 6.28; if (Door(c0, out double ox, out double oz)) { h.X = ox; h.Z = oz; } else h.Z += .35;
                    List.Add(h);
                }
            }
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var q = List[k];
                double ox = q.X - cx, oz = q.Z - cz;
                if (!on || Math.Sqrt(ox * ox + oz * oz) > 16) q.Out = true;
                q.G += (q.Out ? -1 : 1) * dt * 1.5;
                if (q.G <= 0 && q.Out) { List.RemoveAt(k); continue; }
                q.G = Math.Min(1, q.G);
                if (q.St == "walk")
                {
                    double dx = q.Tx - q.X, dz = q.Tz - q.Z, d = Math.Sqrt(dx * dx + dz * dz), sp = .32 * dt;
                    if (d <= sp) { q.St = "sniff"; q.T = 1 + Rand() * 2.5; }
                    else { q.X += dx / d * sp; q.Z += dz / d * sp; q.Rot = Math.Atan2(dx, dz); }
                }
                else if ((q.T -= dt) <= 0) { if (Pick(q)) q.St = "walk"; else q.T = 1; }
            }
            int n = 0;
            foreach (var q in List)
            {
                bool walk = q.St == "walk";
                double b = walk ? Math.Abs(Math.Sin(t * 14 + q.Rot)) * .012 : Math.Max(0, Math.Sin(t * 7 + q.Rot)) * .01, g = Math.Max(.01, q.G);
                var A = At[n++];
                A[0] = q.X + TerraMath.Wdx(q.X, q.Z); A[1] = land.StandY(q.X, q.Z) + b; A[2] = q.Z + TerraMath.Wdz(q.X, q.Z);
                A[3] = walk ? 0 : Math.Sin(t * 3 + q.Rot) * .12; A[4] = q.Rot; A[5] = g * SCALE; A[6] = A[1] + .115 * g * SCALE;
            }
            Shown = n;
            if (n > 0 && List.Exists(q => q.G > .9)) ChronOnce?.Invoke(CHRON);
        }
    }
}
