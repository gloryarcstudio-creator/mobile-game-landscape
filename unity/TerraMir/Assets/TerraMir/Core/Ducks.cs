// The ducks by the shore (step U148), the prototype's updateDucks: four ducks on open water (navigable: low, no bridge,
// building or fog) within three cells of land. The first comes out within 9 cells of the hall and every 3..10 s paddles
// (.4 a second) to a spot within 3.5 when the way there is all water; the others come out round her and keep following her
// goal, a new spot within 1.8 every 1..4 s, never on another duck's spot. A duck off the water goes and comes back 1.5 s
// later. They bob and rock on the water. A duck taken by the up-ending scene (DuckDabble) is skipped. Mood only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Duck
    {
        public double X, Z, Tx, Tz, Wait, Rot, Ph, Retry;
        public bool Ok;
        public double Dx, Dz;                // step U889: how far beside its place it is drawn
    }

    public sealed class Ducks
    {
        public const int N = 4;               // DUCK_N
        public readonly List<Duck> List = new List<Duck>();
        public Func<int, bool> Busy;          // op.cells of an earth stroke (the cells being dug)
        public Func<int, bool> Skip;          // the duck the up-ending scene has taken (DTP, step U212)
        public Func<double> Rand;             // Math.random
        readonly LandShape land; readonly Lands lands; readonly int hallI, hallJ;

        public Ducks(LandShape land, Lands lands, int hallI, int hallJ, int seed = 148)
        {
            this.land = land; this.lands = lands; this.hallI = hallI; this.hallJ = hallJ;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) List.Add(new Duck { Rot = k * 1.6, Ph = k * 1.7 });
        }

        // duckWater(c), navigableCell119: low water with no bridge or building, out of the fog
        public bool Water(int c) => land.Heights[c] <= 1 && land.BridgeAt[c] == 0 && land.Bld[c] == 0 && !lands.Hidden(c) && !(Busy != null && Busy(c));

        // duckSpot(nx, nz, rad): sixteen tries at a water cell within rad with land (out of the fog) within three cells
        public bool Spot(double nx, double nz, double rad, out double px, out double pz)
        {
            for (int n = 0; n < 16; n++)
            {
                int i = Math.Max(1, Math.Min(land.W - 2, (int)Math.Floor(nx + (Rand() * 2 - 1) * rad)));
                int j = Math.Max(1, Math.Min(land.H - 2, (int)Math.Floor(nz + (Rand() * 2 - 1) * rad)));
                if (!Water(land.Idx(i, j))) continue;
                bool shore = false;
                for (int y = j - 3; y <= j + 3 && !shore; y++)
                    for (int x = i - 3; x <= i + 3; x++)
                    {
                        if (!land.Inb(x, y)) continue;
                        int c = land.Idx(x, y);
                        if (land.Heights[c] >= 2 && !lands.Hidden(c)) { shore = true; break; }
                    }
                if (shore) { px = i + .5; pz = j + .5; return true; }
            }
            px = pz = 0;
            return false;
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // duckClear(x0, z0, x1, z1): water all the way, nine looks
        public bool Clear(double x0, double z0, double x1, double z1)
        {
            for (int q = 0; q <= 8; q++)
                if (!Water(CellAt(x0 + (x1 - x0) * q / 8, z0 + (z1 - z0) * q / 8))) return false;
            return true;
        }

        // updateDucks(dt, t): t only rocks them (Pose)
        public void Update(double dt)
        {
            for (int k = 0; k < N; k++)
            {
                var d = List[k];
                if (Skip != null && Skip(k)) continue;
                if (!d.Ok || !Water(CellAt(d.X, d.Z)))
                {
                    d.Ok = false;
                    if ((d.Retry -= dt) <= 0)
                    {
                        d.Retry = 1.5;
                        var L = List[0];
                        double px, pz;
                        bool got = k != 0 && L.Ok ? Spot(L.X, L.Z, 2.2, out px, out pz) : Spot(hallI + 1, hallJ + 1, 9, out px, out pz);
                        if (got) { d.X = d.Tx = px; d.Z = d.Tz = pz; d.Ok = true; d.Wait = 1 + Rand() * 4; }
                    }
                }
                if (!d.Ok) continue;
                double dx = d.Tx - d.X, dz = d.Tz - d.Z, dist = Math.Sqrt(dx * dx + dz * dz);
                if (dist < .04)
                {
                    if ((d.Wait -= dt) <= 0)
                    {
                        var L = List[0];
                        double qx, qz;
                        bool got = k != 0 && L.Ok ? Spot(L.Tx, L.Tz, 1.8, out qx, out qz) : Spot(d.X, d.Z, 3.5, out qx, out qz);
                        if (got && Clear(d.X, d.Z, qx, qz) && !List.Exists(o => o != d && o.Ok && o.Tx == qx && o.Tz == qz)) { d.Tx = qx; d.Tz = qz; }
                        d.Wait = k != 0 ? 1 + Rand() * 3 : 3 + Rand() * 7;
                    }
                }
                else
                {
                    double sp = Math.Min(dist, .4 * dt);
                    d.X += dx / dist * sp; d.Z += dz / dist * sp;
                    double da = Math.Atan2(dx, dz) - d.Rot;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    d.Rot += da * Math.Min(1, dt * 3.5);
                }
            }
            Room(dt);
        }

        Berths room;
        void Room(double dt)
        {
            room ??= new Berths(land, N, .38, .20, true); if (!room.On) return;
            for (int k = 0; k < N; k++) { var d = List[k]; if (!d.Ok || Skip != null && Skip(k)) { d.Dx = d.Dz = 0; continue; } double x = d.X, z = d.Z; room.At(k, ref x, ref z, d.Rot, true, Math.Abs(d.Tx - d.X) + Math.Abs(d.Tz - d.Z) > .06); d.Dx = x - d.X; d.Dz = z - d.Z; }
            room.Part(dt);
        }

        // where the prototype places a duck: on the water, bobbing, rocking (rotation.x) as it turns
        public static void Pose(Duck d, double t, out double x, out double y, out double z, out double rock)
        {
            x = d.X + d.Dx + TerraMath.Wdx(d.X, d.Z); y = LandShape.WATER + .01 + Math.Sin(t * 2.3 + d.Ph) * .012; z = d.Z + d.Dz + TerraMath.Wdz(d.X, d.Z);
            rock = Math.Sin(t * 1.7 + d.Ph) * .05;
        }
    }
}
