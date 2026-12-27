// The sheep by the weaver's and the farms (step U147), the prototype's updateSheep: ten sheep, three at the weaver's and two
// at each farm (homeOut every 2 s over the finished buildings, the weaver's first: a sheep keeps its home while it stands, the
// others take one with room). A sheep comes out on free level ground in the 6 × 6 cells round its home, grazes (its head down
// while the slow wave is up) and now and then ambles (.32 a second) to a spot within 2.2. Shearing is
// Core/SheepShearing (step U655). Mood only: not saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sheep
    {
        public Building B;
        public double X, Z, Tx, Tz, Wait, Rot, Ph, Grow, Tl;   // tl: the head's tilt (rotation.x)
        public bool Ok;
        public double Y;                      // this frame's bob
        public double Shorn;                  // h.shorn: shorn just now 1, 0 when its wool has grown back (step U655, Core/SheepShearing)
    }

    public sealed class Flock
    {
        public const int N = 10;              // SHEEP_N
        public readonly List<Sheep> List = new List<Sheep>();
        public Func<int, bool> Busy;          // op.cells of an earth stroke (the cells being dug)
        public Func<double> Rand;             // Math.random
        public int Shown;                     // sheepMesh.count
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        public double SheepT;                 // sheepT: seconds to the next look for homes

        public Flock(LandShape land, Lands lands, Construction sites, int seed = 147)
        {
            this.land = land; this.lands = lands; this.sites = sites; Meadow = Grazing.Of(land, 2, 7, Land);
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) List.Add(new Sheep { Rot = k * 1.9, Ph = k * 1.7 });
        }

        // sheepLand(c, b): free level ground (flowers allowed) on the home's level (the seasonal piece by the hall, decC, is not ported)
        public bool Land(int c, Building b)
        {
            int k = land.Obj[c];
            return land.Heights[c] >= 2 && land.Heights[c] == land.Heights[land.Idx(b.I, b.J)] && land.Bld[c] == 0 && !lands.Hidden(c) && land.BridgeAt[c] == 0
                   && land.StairCell[c] == 0 && (k == 0 || k == 10) && !(Busy != null && Busy(c));
        }

        public readonly Grazing Meadow;      // step U978: a meadow that is too small grows; null in the world of the page's tests
        // sheepSpot(b): twelve tries in the 6 × 6 cells round the home
        public bool Spot(Building b, out double px, out double pz)
        {
            if (Meadow != null) return Meadow.Spot(b, Rand, .2, out px, out pz); int tries = land.Tries(12); for (int n = 0; n < tries; n++)
            {
                double x = b.I - 2 + Rand() * 6, z = b.J - 2 + Rand() * 6;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j) || !Land(land.Idx(i, j), b)) continue; if (n < tries - Kerbs.LAST && land.Planted(land.Idx(i, j))) continue;
                px = TerraMath.Clamp(x, i + .2, i + .8); pz = TerraMath.Clamp(z, j + .2, j + .8);
                return true;
            }
            px = pz = 0;
            return false;
        }

        static int Cap(Building b) => b.T == "weaver" ? 3 : 2;

        // homeOut(list, cap, sheep)
        void HomeOut(List<Building> list)
        {
            var n = new Dictionary<Building, int>();
            foreach (var h in List)
            {
                if (h.B == null) continue;
                n.TryGetValue(h.B, out int m);
                if (list.Contains(h.B) && m < Cap(h.B)) n[h.B] = m + 1;
                else { h.B = null; h.Ok = false; }
            }
            foreach (var h in List)
            {
                if (h.B != null) continue;
                var b = list.Find(x => (n.TryGetValue(x, out int m) ? m : 0) < Cap(x));
                if (b != null) { h.B = b; h.Ok = false; n[b] = (n.TryGetValue(b, out int m2) ? m2 : 0) + 1; }
            }
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        static void TurnTo(Sheep h, double dx, double dz, double k)
        {
            double da = Math.Atan2(dx, dz) - h.Rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            h.Rot += da * Math.Min(1, k);
        }

        // updateSheep(dt, t)
        public void Update(double dt, double t)
        {
            if ((SheepT -= dt) <= 0)
            {
                SheepT = 2;
                bool Home(Building b) => b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J));
                // the weaver's first, the rest in their order (a stable sort)
                var homes = sites.List.FindAll(b => b.T == "weaver" && Home(b));
                homes.AddRange(sites.List.FindAll(b => b.T == "farm" && Home(b)));
                HomeOut(homes);
            }
            int shown = 0;
            foreach (var h in List)
            {
                if (h.B == null) continue;
                if (!h.Ok || !Land(CellAt(h.X, h.Z), h.B))
                {
                    if (!Spot(h.B, out double px, out double pz)) { h.Ok = false; continue; }
                    h.X = h.Tx = px; h.Z = h.Tz = pz; h.Ok = true; h.Grow = 0; h.Wait = Rand() * 4;
                }
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz), graze = 0, bob = 0;
                if (d < .03)
                {
                    if ((h.Wait -= dt) <= 0)
                    {
                        double qx, qz; if (Meadow != null ? Meadow.Next(h.B, Rand, .2, h.X, h.Z, 2.2, out qx, out qz) : Spot(h.B, out qx, out qz) && Math.Sqrt((qx - h.X) * (qx - h.X) + (qz - h.Z) * (qz - h.Z)) < 2.2
                            && Land(CellAt((h.X + qx) / 2, (h.Z + qz) / 2), h.B)) { h.Tx = qx; h.Tz = qz; }
                        h.Wait = 3 + Rand() * 6;
                    }
                    else graze = Math.Sin(t * .6 + h.Ph) > -.2 ? 1 : 0;
                }
                else
                {
                    double sp = Math.Min(d, .32 * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp; TurnTo(h, dx, dz, dt * 3);
                    bob = Math.Abs(Math.Sin(t * 8 + h.Ph)) * .012;
                }
                h.Tl += (graze * .18 - h.Tl) * Math.Min(1, dt * 3); h.Grow = Math.Min(1, h.Grow + dt * 1.5);
                h.Y = bob; shown++;
            }
            Shown = shown;
        }

        // where the prototype places a sheep: on the ground (wobbled like the rest) plus this frame's bob
        public void Pose(Sheep h, out double x, out double y, out double z)
        {
            x = h.X + TerraMath.Wdx(h.X, h.Z); y = land.StandY(h.X, h.Z) + h.Y; z = h.Z + TerraMath.Wdz(h.X, h.Z);
        }

        public static double Size(Sheep h) => Math.Max(.01, h.Grow);
    }
}
