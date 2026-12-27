// The deer at the edge of the woods (step U145), the prototype's updateDeer: every 4 s, while fewer than two are out (three
// once the evening has come past .3), the first deer not out tries 50 random tree cells in thick woods (five trees or more
// in the 5 × 5 round it) with no building within three cells and no resident within 6, and comes out there, growing in. It
// stands and grazes (its head down while the slow wave is up), now and then walking (.5 a second) to a spot .6..2.1 away out
// of the trees but near them; after a while, likelier near houses, it goes back to a tree and from there fades away. A
// resident within 2.6 sends it bounding off (2.8 a second) 2.6..4.4 away, and half the time it leaves after that. The first
// deer carries antlers. Mood only: not saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Deer
    {
        public double X, Z, Tx, Tz, Wait, Rot, Ph, Hp, Flee, Grow, Tl;   // tl: the head's tilt (rotation.x)
        public bool Ok, Out, Leave, Fast, Home;   // out: fading away; leave: going back to the trees after a fright; home: on its way there
        public double Y;                          // this frame's bob or bound
    }

    public sealed class DeerHerd
    {
        public const int N = 3;               // DEER_N
        public const double SCALE = .85;
        public readonly List<Deer> List = new List<Deer>();
        public Func<int, bool> Busy;          // op.cells of an earth stroke (the cells being dug)
        public Func<double> Rand;             // Math.random
        public Func<double> Eve;              // eve
        public int Shown;                     // deerMesh.count
        public bool Antlers;                  // antlerMesh.count: the first deer is out and drawn
        readonly LandShape land; readonly Lands lands; readonly Folk folk;
        public double DeerT;                  // deerT: seconds to the next look for room

        public DeerHerd(LandShape land, Lands lands, Folk folk, int seed = 145)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) List.Add(new Deer { Ph = k * 2.9 });
        }

        // deerOk(c): land with nothing on it but trees, bushes or flowers, off the stairs
        public bool Ok(int c)
        {
            int k = land.Obj[c];
            return !land.Hot(c) && land.Heights[c] >= 2 && land.Rock[c] == 0 && land.Bld[c] == 0 && !lands.Hidden(c) && land.Path[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                   && (k == 0 || k == Flora.T_TREE || k == Flora.T_BUSH || k == Flora.T_BUSH_EMPTY || k == 10) && !(Busy != null && Busy(c));
        }

        // woodsN(c): the trees in the 5 × 5 cells round it
        public int Woods(int c)
        {
            int i = c % land.W, j = c / land.W, n = 0;
            for (int y = j - 2; y <= j + 2; y++)
                for (int x = i - 2; x <= i + 2; x++)
                    if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) n++;
            return n;
        }

        // deerFar(c): no building in the 7 × 7 cells round it
        public bool Far(int c)
        {
            int i = c % land.W, j = c / land.W;
            for (int y = j - 3; y <= j + 3; y++)
                for (int x = i - 3; x <= i + 3; x++)
                    if (land.Inb(x, y) && land.Bld[land.Idx(x, y)] != 0) return false;
            return true;
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // deerGoal(h, fx, fz, tree): sixteen tries at a spot, away from fx, fz when given; to a tree when tree, otherwise
        // (when not running) out of the trees with two or more round it
        public bool Goal(Deer h, bool away = false, double fx = 0, double fz = 0, bool tree = false)
        {
            int h0 = land.Heights[CellAt(h.X, h.Z)];
            for (int n = 0; n < 16; n++)
            {
                double a = away ? Math.Atan2(h.X - fx, h.Z - fz) + (Rand() - .5) * 1.4 : Rand() * Math.PI * 2, r = away ? 2.6 + Rand() * 1.8 : .6 + Rand() * 1.5;
                double x = h.X + Math.Sin(a) * r, z = h.Z + Math.Cos(a) * r;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j), m = CellAt((h.X + x) / 2, (h.Z + z) / 2);
                if (!Ok(c) || !Ok(m) || Math.Abs(land.Heights[c] - h0) > 1 || Math.Abs(land.Heights[m] - h0) > 1) continue;
                if (tree ? land.Obj[c] != Flora.T_TREE : !away && (land.Obj[c] == Flora.T_TREE || Woods(c) < 2)) continue;
                h.Tx = TerraMath.Clamp(x, i + .2, i + .8); h.Tz = TerraMath.Clamp(z, j + .2, j + .8);
                return true;
            }
            return false;
        }

        // turnTo(h, dx, dz, k)
        static void TurnTo(Deer h, double dx, double dz, double k)
        {
            double da = Math.Atan2(dx, dz) - h.Rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            h.Rot += da * Math.Min(1, k);
        }

        // updateDeer(dt, t)
        public void Update(double dt, double t)
        {
            if ((DeerT -= dt) <= 0)
            {
                DeerT = 4;
                int want = (Eve != null ? Eve() : 0) > .3 ? 3 : 2;
                if (List.FindAll(o => o.Ok).Count < want)
                {
                    var h = List.Find(o => !o.Ok);
                    if (h != null)
                        for (int n = 0; n < 50; n++)
                        {
                            int c = (int)Math.Floor(Rand() * land.N);
                            if (land.Obj[c] != Flora.T_TREE || !Ok(c) || Woods(c) < 5 || !Far(c)) continue;
                            double x = c % land.W + .5, z = c / land.W + .5;
                            if (folk.People.Exists(f => Math.Abs(f.X - x) + Math.Abs(f.Z - z) < 6)) continue;
                            h.X = h.Tx = x; h.Z = h.Tz = z; h.Ok = true; h.Out = h.Leave = h.Fast = false; h.Grow = 0; h.Tl = 0;
                            h.Wait = 1 + Rand() * 3; h.Rot = Rand() * 6.283;
                            break;
                        }
                }
            }
            int shown = 0; bool ant = false;
            for (int k = 0; k < N; k++)
            {
                var h = List[k];
                if (!h.Ok) continue;
                int c = CellAt(h.X, h.Z);
                if (!Ok(c)) { h.Ok = false; continue; }
                if (!h.Out && (h.Flee -= dt) <= 0)
                    foreach (var f in folk.People)
                        if (Math.Abs(f.X - h.X) + Math.Abs(f.Z - h.Z) < 2.6) { if (Goal(h, true, f.X, f.Z)) { h.Fast = true; h.Flee = 1.5; h.Leave = Rand() < .5; } break; }
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz), y = 0, graze = 0;
                if (d < .03)
                {
                    h.Fast = false; h.Hp = 0;
                    if (h.Leave) { h.Leave = false; if (!Goal(h, tree: true)) h.Out = true; else h.Home = true; }
                    else if (h.Home) { h.Home = false; h.Out = true; }
                    else if ((h.Wait -= dt) <= 0)
                    {
                        if (Rand() < (Far(c) ? .15 : .6)) { if (!Goal(h, tree: true)) h.Out = true; else h.Home = true; }
                        else Goal(h);
                        h.Wait = 3 + Rand() * 7;
                    }
                    else graze = Math.Sin(t * .5 + h.Ph) > 0 ? 1 : 0;
                }
                else
                {
                    double sp = Math.Min(d, (h.Fast ? 2.8 : .5) * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp; TurnTo(h, dx, dz, dt * (h.Fast ? 10 : 4));
                    if (h.Fast) { h.Hp += dt * 3.4; y = Math.Abs(Math.Sin(h.Hp * Math.PI)) * .2; }
                    else y = Math.Abs(Math.Sin(t * 7 + h.Ph)) * .01;
                }
                h.Tl += (graze * .2 - (h.Fast && y > .05 ? .12 : 0) - h.Tl) * Math.Min(1, dt * 3);
                if (h.Out) { h.Grow -= dt * 1.2; if (h.Grow <= 0) { h.Ok = false; continue; } }
                else h.Grow = Math.Min(1, h.Grow + dt * 1.2);
                h.Y = y; shown++;
                if (k == 0) ant = true;
            }
            Shown = shown; Antlers = ant;
        }

        // where the prototype places a deer: on the ground (wobbled like the rest) plus this frame's bob
        public void Pose(Deer h, out double x, out double y, out double z)
        {
            x = h.X + TerraMath.Wdx(h.X, h.Z); y = land.StandY(h.X, h.Z) + h.Y; z = h.Z + TerraMath.Wdz(h.X, h.Z);
        }

        public static double Size(Deer h) => Math.Max(.01, h.Grow) * SCALE;
    }
}
