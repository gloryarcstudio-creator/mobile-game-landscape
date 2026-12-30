// The hens by the farm (step U45), the prototype's updateHens (the hawk's alarm since step U521): every
// 2 s the first four finished farms not under the clouds take three hens each. A hen stands on a cell around its farm
// (b.i-1..b.i+2, b.j-1..b.j+2) that is land on the farm's level, free of buildings, with nothing on it but a flower bed
// and not being dug (henLand), at least .15 from the cell's edge (henSpot). It waits 0..3 s pecking, then walks at .55 a
// second, hopping, to another spot whose midway cell is hen land too, and waits 1.5..5.5 s there. When the hawk over their
// farm raises the alarm (Core/Hawk) they run at 1.5 to the end of a furrow, along it to a spot and crouch there shivering;
// when it is calm again they walk out along the furrow at .8 and back to a spot. Mood only: hens are not saved and change
// nothing.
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
        // the hawk's alarm (step U521): the hiding spot and the furrow's end, there yet (hs), the alarm it hides from (hid), its
        // turn there (hr), walking out (out: 2 to the furrow's end, 1 on to a spot), hiding now (hk)
        public double Hx, Hz, Ex, Ez, Hr;
        public int Hs, Hid, Out;
        public bool Hk;
        public double Lift;                   // this frame: lifted over the crop rows (hkLift)
        public bool Crouch;                   // this frame: crouched and shivering
    }

    public sealed class Hens
    {
        public const int N = 12, PER_FARM = 3;   // HEN_N, three a farm
        public const double WALK = .55, NEAR = .03;
        public readonly List<Hen> List = new List<Hen>();
        public Func<int, bool> Busy;          // op.cells of an earth stroke (the cells being dug)
        public Func<double> Rand;             // Math.random
        public Func<Hen, bool> Hiding;        // HK.alarm at its farm for this hen (the hawk, step U521)
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Grazing yard;
        double henT;

        public Hens(LandShape land, Lands lands, Construction sites, int seed = 45)
        {
            this.land = land; this.lands = lands; this.sites = sites; yard = Grazing.Of(land, 1, 5, Land);      // step U978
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
        public bool Spot(Building b, out double x, out double z) => Spot(b, Rand, out x, out z);
        public bool Spot(Building b, Func<double> rand, out double x, out double z, double body = 0)   // the farm's geese draw their own (step U613)
        {
            if (yard != null) return yard.Spot(b, rand, .15, out x, out z, body); int tries = land.Tries(10); for (int n = 0; n < tries; n++)
            {
                double px = b.I - 1 + rand() * 4, pz = b.J - 1 + rand() * 4;
                int i = (int)Math.Floor(px), j = (int)Math.Floor(pz);
                if (!land.Inb(i, j) || !Land(land.Idx(i, j), b)) continue; if (n < tries - Kerbs.LAST && land.Planted(land.Idx(i, j))) continue;
                x = TerraMath.Clamp(px, i + .15, i + .85); z = TerraMath.Clamp(pz, j + .15, j + .85);
                return true;
            }
            x = z = 0;
            return false;
        }

        // where one of the yard that stands at x, z goes next (hens, cocks, turkeys and geese); on the page: such a spot whose midway cell is hen land too
        public bool Next(Building b, Func<double> rand, double x, double z, out double tx, out double tz, double body = 0) => yard != null ? yard.Next(b, rand, .15, x, z, 3, out tx, out tz, body) : Spot(b, rand, out tx, out tz) && Land(CellAt((x + tx) / 2, (z + tz) / 2), b);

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
                h.Peck = h.Hop = 0; h.Lift = 0; h.Crouch = false;
                if (h.B == null) continue;
                bool hk = Hiding != null && Hiding(h);
                if (!hk && h.Hk) { h.Hk = false; if (h.Ok) { h.Tx = h.Ex; h.Tz = h.Ez; h.Out = 2; } }
                if (hk) { h.Hk = true; h.Tx = h.Hs != 0 ? h.Hx : h.Ex; h.Tz = h.Hs != 0 ? h.Hz : h.Ez; }
                if (!h.Ok || !hk && h.Out == 0 && !Land(CellAt(h.X, h.Z), h.B))
                {
                    if (!Spot(h.B, out double ax, out double az)) { h.Ok = false; continue; }
                    h.X = h.Tx = ax; h.Z = h.Tz = az; h.Ok = true; h.Out = 0; h.Hk = false; h.Wait = Rand() * 3;
                }
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz);
                if (d < NEAR && hk)
                {
                    if (h.Hs == 0) h.Hs = 1;
                    else
                    {
                        double ha = h.Hr - h.Rot;
                        while (ha > Math.PI) ha -= 2 * Math.PI;
                        while (ha < -Math.PI) ha += 2 * Math.PI;
                        h.Rot += ha * Math.Min(1, dt * 4);
                    }
                }
                else if (d < NEAR && h.Out == 2)
                {
                    if (Spot(h.B, out double ox, out double oz)) { h.Tx = ox; h.Tz = oz; h.Out = 1; } else h.Out = 0;
                }
                else if (d < NEAR)
                {
                    h.Out = 0;
                    if ((h.Wait -= dt) <= 0)
                    {
                        if (Next(h.B, Rand, h.X, h.Z, out double nx, out double nz)) { h.Tx = nx; h.Tz = nz; }
                        h.Wait = 1.5 + Rand() * 4;
                    }
                    else h.Peck = Math.Max(0, Math.Sin(t * 5 + h.Ph)) * Math.Max(0, Math.Sin(t * .9 + h.Ph));
                }
                else
                {
                    double sp = Math.Min(d, (hk ? 1.5 : h.Out != 0 ? .8 : WALK) * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp;
                    double da = Math.Atan2(dx, dz) - h.Rot;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    h.Rot += da * Math.Min(1, dt * 6);
                    h.Hop = Math.Abs(Math.Sin(t * (hk ? 19 : 12) + h.Ph)) * (hk ? .035 : .02);
                }
                h.Lift = hk || h.Out != 0 ? LiftOf(h) : 0; h.Crouch = hk && h.Hs != 0 && d < NEAR;
            }
        }

        // hkLift(h): over the crop rows (within .9 of the farm's middle) a hiding or returning hen stands .08 higher
        public static double LiftOf(Hen h)
        {
            var b = h.B; if (b == null) return 0;
            double m = Math.Max(Math.Abs(h.X - b.I - 1), Math.Abs(h.Z - b.J - 1));
            return .08 * TerraMath.Clamp((.9 - m) / .08, 0, 1);
        }

        // where the hen stands: x and z wobbled like the ground, y on the ground (standY) plus the hop, the lift over the rows,
        // and .01 lower crouching
        public void Pose(Hen h, out double x, out double y, out double z)
        {
            PoseAt(h.X, h.Z, h.Hop, out x, out y, out z);
            y += h.Lift - (h.Crouch ? .01 : 0);
        }

        public void PoseAt(double hx, double hz, double hop, out double x, out double y, out double z)
        {
            x = hx + TerraMath.Wdx(hx, hz); y = land.StandY(hx, hz) + hop; z = hz + TerraMath.Wdz(hx, hz);
        }
    }
}
