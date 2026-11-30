// The residents (step U9): a port of the prototype's spawnFolk, hallSpot, canStep, wander, go, arrive, rescue
// and the walking part of updateFolk. A new game has five residents without work; they stroll around the
// hall one cell at a time, as in the prototype. Jobs (building, gathering, chopping), carrying, resting and
// the many pastimes come in later steps.
using System;
using System.Collections.Generic;
using static TerraMir.Core.TerraMath;

namespace TerraMir.Core
{
    public sealed class Folk
    {
        public static readonly int[] Cols = { 0xd9694f, 0x4f86c6, 0xe0b24a, 0x7a5ea8, 0x4fa58c, 0xd98fb3, 0x6c8f3f, 0xc7773a };   // FOLK_COLS
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };                                                     // DIRS

        public sealed class Person
        {
            public double X, Z;          // position in cells
            public double OX, OZ;        // own small offset inside a cell, so people do not stand on one spot
            public double Rot;           // facing: atan2(dx, dz), three.js rotation.y
            public double Wait, Ph;
            public double Y;             // ground height + hop, set by Update
            public string State = "idle";
            public List<int> Path;
            public int Pi, Stuck;
            public bool SegOK;
            public int Col;              // body colour, 0xRRGGBB
        }

        public readonly List<Person> People = new List<Person>();
        readonly LandShape land;
        readonly Lands lands;
        readonly Random rnd;
        public int HallI, HallJ;         // buildings[0], the hall

        public Folk(LandShape land, Lands lands, int hallI, int hallJ, int seed)
        {
            this.land = land; this.lands = lands; HallI = hallI; HallJ = hallJ; rnd = new Random(seed);
        }

        double R() => rnd.NextDouble();

        public bool Walkable(int c) => land.Heights[c] >= 2;   // walkable(c,realH); bridges come later
        public bool CanStep(int a, int b) => Walkable(b) && land.Bld[b] == 0 && !lands.Hidden(b) && Math.Abs(land.Heights[b] - land.Heights[a]) <= 1.01;
        public int CellOf(Person f) => land.Idx(Math.Min(Math.Max((int)Math.Floor(f.X), 0), land.W - 1), Math.Min(Math.Max((int)Math.Floor(f.Z), 0), land.H - 1));

        // hallSpot(k): the k-th free land cell in the ring around the hall
        public void HallSpot(int k, out double x, out double z)
        {
            var spots = new List<int>();
            for (int j = HallJ - 1; j <= HallJ + 2; j++)
                for (int i = HallI - 1; i <= HallI + 2; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    if (i >= HallI && i <= HallI + 1 && j >= HallJ && j <= HallJ + 1) continue;
                    int c = land.Idx(i, j);
                    if (Walkable(c) && land.Bld[c] == 0) spots.Add(c);
                }
            if (spots.Count == 0) { x = HallI + 1; z = HallJ + 2.6; return; }
            int s = spots[k % spots.Count];
            x = s % land.W + .5; z = s / land.W + .5;
        }

        public void Spawn(int n)
        {
            People.Clear();
            for (int k = 0; k < n; k++) { HallSpot(k * 3 + 5, out double x, out double z); Add(x, z); }
        }

        Person Add(double x, double z)
        {
            var f = new Person { X = x, Z = z, OX = (R() - .5) * .36, OZ = (R() - .5) * .36, Wait = R() * 1.5, Ph = R() * 6, Col = Cols[People.Count % Cols.Length] };
            People.Add(f);
            return f;
        }

        void Go(Person f, List<int> path) { f.Path = path; f.Pi = 0; f.SegOK = false; f.State = "walk"; if (path.Count == 0) Arrive(f); }
        void Arrive(Person f) { f.State = "idle"; }
        void Abort(Person f) { f.Path = null; f.State = "idle"; f.Wait = .4; }

        public void Rescue(Person f)
        {
            Abort(f);
            HallSpot((int)Math.Floor(R() * 12), out f.X, out f.Z);
            f.Stuck = 0;
        }

        // wander(f): one step to a random neighbouring cell that can be walked to, then a pause
        public void Wander(Person f)
        {
            int c = CellOf(f), i = c % land.W, j = c / land.W;
            var opts = new List<int>(4);
            for (int d = 0; d < 4; d++)
            {
                int ni = i + DX[d], nj = j + DZ[d];
                if (land.Inb(ni, nj) && CanStep(c, land.Idx(ni, nj))) opts.Add(land.Idx(ni, nj));
            }
            if (opts.Count == 0) { if (++f.Stuck > 3) Rescue(f); f.Wait = 1; return; }
            f.Stuck = 0; f.Wait = .5 + R() * 2.6;
            Go(f, new List<int> { opts[(int)Math.Floor(R() * opts.Count)] });
        }

        // updateFolk(dt,t), the parts a new game uses
        public void Update(double dt, double t)
        {
            foreach (var f in People)
            {
                int c = CellOf(f);
                if (!Walkable(c) && land.Bld[c] == 0) { Rescue(f); c = CellOf(f); }
                if (f.State == "idle") { if ((f.Wait -= dt) <= 0) Wander(f); }
                else if (f.State == "walk")
                {
                    int tc = f.Path[f.Pi];
                    if (c != tc && !f.SegOK) { if (!CanStep(c, tc)) { Abort(f); continue; } f.SegOK = true; }
                    double tx = tc % land.W + .5 + f.OX, tz = tc / land.W + .5 + f.OZ, dx = tx - f.X, dz = tz - f.Z, d = Math.Sqrt(dx * dx + dz * dz);
                    double sp = 2.6 * (land.Path[c] != 0 ? 1.5 : 1) * dt;
                    if (d <= sp) { f.X = tx; f.Z = tz; f.SegOK = false; if (++f.Pi >= f.Path.Count) Arrive(f); }
                    else { f.X += dx / d * sp; f.Z += dz / d * sp; f.Rot = Math.Atan2(dx, dz); }
                }
                double hop = f.State == "walk" ? Math.Abs(Math.Sin(t * 11 + f.Ph)) * .035 : 0;
                f.Y = land.StandY(f.X, f.Z) + hop;
            }
        }

        // where the figure stands on the drawn ground (the ground mesh is warped like this)
        public static void Drawn(Person f, out double x, out double y, out double z)
        {
            x = f.X + Wdx(f.X, f.Z); y = f.Y; z = f.Z + Wdz(f.X, f.Z);
        }
    }
}
