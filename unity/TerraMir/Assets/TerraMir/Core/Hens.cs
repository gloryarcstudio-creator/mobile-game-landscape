// The hens by the farm (step U45), the prototype's updateHens without the hawk's alarm (that comes with the hawk): every
// 2 s the first four finished farms not under the clouds take three hens each. A hen stands on a cell around its farm
// (b.i-1..b.i+2, b.j-1..b.j+2) that is land on the farm's level, free of buildings, with nothing on it but a flower bed
// and not being dug (henLand), at least .15 from the cell's edge (henSpot). It waits 0..3 s pecking, then walks at .55 a
// second, hopping, to another spot whose midway cell is hen land too, and waits 1.5..5.5 s there. Mood only: hens are
// not saved and change nothing.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hen
    {
        public Building B;                    // h.b: its farm, null while it has none
        public double X, Z, Tx, Tz, Wait, Rot, Ph;
        public bool Ok;                       // h.ok: it stands somewhere around its farm
        public double Peck, Hop;              // this frame's peck (0..1, rotation.x = .7 peck) and hop height
    }

    public sealed class Hens
    {
        public const int N = 12, PER_FARM = 3;   // HEN_N, three a farm
        public const double WALK = .55, NEAR = .03;
        public readonly List<Hen> List = new List<Hen>();
        public Func<int, bool> Busy;          // op.cells of an earth stroke (the cells being dug)
        public Func<double> Rand;             // Math.random
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        double henT;

        public Hens(LandShape land, Lands lands, Construction sites, int seed = 45)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) List.Add(new Hen { Rot = k * 1.3, Ph = k * 2.1 });
        }

        // henLand(c, b)
        public bool Land(int c, Building b)
        {
            int k = land.Obj[c];
            return land.Heights[c] >= 2 && land.Heights[c] == land.Heights[land.Idx(b.I, b.J)] && land.Bld[c] == 0 && !lands.Hidden(c)
                   && (k == 0 || k == 10) && !(Busy != null && Busy(c));
        }

        // henSpot(b): ten tries at a random point of the 4 × 4 cells around the farm's corner
        public bool Spot(Building b, out double x, out double z)
        {
            for (int n = 0; n < 10; n++)
            {
                double px = b.I - 1 + Rand() * 4, pz = b.J - 1 + Rand() * 4;
                int i = (int)Math.Floor(px), j = (int)Math.Floor(pz);
                if (!land.Inb(i, j) || !Land(land.Idx(i, j), b)) continue;
                x = TerraMath.Clamp(px, i + .15, i + .85); z = TerraMath.Clamp(pz, j + .15, j + .85);
                return true;
            }
            x = z = 0;
            return false;
        }

        // cellAt(x, z)
        public int CellAt(double x, double z) =>
            land.Idx((int)TerraMath.Clamp(Math.Floor(x), 0, land.W - 1), (int)TerraMath.Clamp(Math.Floor(z), 0, land.H - 1));

        // the farms that keep hens: finished, not under the clouds, the first four in the buildings' order
        public List<Building> Farms()
        {
            var r = new List<Building>();
            foreach (var b in sites.List)
                if (b.T == "farm" && b.Done && !lands.Hidden(land.Idx(b.I, b.J)) && r.Count < N / PER_FARM) r.Add(b);
            return r;
        }

        public void Update(double dt, double t)
        {
            if ((henT -= dt) <= 0)
            {
                henT = 2;
                var farms = Farms();
                for (int k = 0; k < N; k++)
                {
                    var fb = k / PER_FARM < farms.Count ? farms[k / PER_FARM] : null;
                    if (List[k].B != fb) { List[k].B = fb; List[k].Ok = false; }
                }
            }
            foreach (var h in List)
            {
                h.Peck = h.Hop = 0;
                if (h.B == null) continue;
                if (!h.Ok || !Land(CellAt(h.X, h.Z), h.B))
                {
                    if (!Spot(h.B, out double ax, out double az)) { h.Ok = false; continue; }
                    h.X = h.Tx = ax; h.Z = h.Tz = az; h.Ok = true; h.Wait = Rand() * 3;
                }
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz);
                if (d < NEAR)
                {
                    if ((h.Wait -= dt) <= 0)
                    {
                        if (Spot(h.B, out double nx, out double nz) && Land(CellAt((h.X + nx) / 2, (h.Z + nz) / 2), h.B)) { h.Tx = nx; h.Tz = nz; }
                        h.Wait = 1.5 + Rand() * 4;
                    }
                    else h.Peck = Math.Max(0, Math.Sin(t * 5 + h.Ph)) * Math.Max(0, Math.Sin(t * .9 + h.Ph));
                }
                else
                {
                    double sp = Math.Min(d, WALK * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp;
                    double da = Math.Atan2(dx, dz) - h.Rot;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    h.Rot += da * Math.Min(1, dt * 6);
                    h.Hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .02;
                }
            }
        }

        // where the hen stands: x and z wobbled like the ground, y on the ground (standY) plus the hop
        public void Pose(Hen h, out double x, out double y, out double z) => PoseAt(h.X, h.Z, h.Hop, out x, out y, out z);

        public void PoseAt(double hx, double hz, double hop, out double x, out double y, out double z)
        {
            x = hx + TerraMath.Wdx(hx, hz); y = land.StandY(hx, hz) + hop; z = hz + TerraMath.Wdz(hx, hz);
        }
    }
}
