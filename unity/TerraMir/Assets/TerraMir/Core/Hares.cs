// The hares in the meadows away from the houses (step U144), the prototype's updateHares: every 3 s each of the six hares
// not out yet tries 40 random cells for one of meadow, wood or bush land (hareOk) with no building within two cells
// (hareFar) and no resident within 4 (as the crow walks the grid), and sits up there, growing in over .7 s. It sits 1..5 s,
// then hops (1.2 a second) to a spot .7..2.7 away on its level or a step off, and sits 2..8 s; near a house it may slip
// away (.4). A resident within 1.4 sends it bounding off (2.6 a second, higher hops) 2.2..3.8 away from them. Sitting, it
// now and then sits up tall. Brown in summer (white in winter, which this port has not). Mood only: not saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hare
    {
        public double X, Z, Tx, Tz, Wait, Rot, Ph, Hp, Flee, Grow;
        public bool Ok, Fast;                 // h.ok: out in the meadow; h.fast: running from someone
        public double Y, Tilt;                // this frame's hop height and rotation.x
        public double White;                  // step U952: 1 in the white coat of the snow
    }

    public sealed class Hares
    {
        public const int N = 6;               // HARE_N
        public const int SUMMER = 0xa98563, WINTER = 0xe6e2da;   // HARE_SUMMER, HARE_WINTER
        public readonly List<Hare> List = new List<Hare>();
        public Func<int, bool> Busy;          // op.cells of an earth stroke (the cells being dug)
        public Func<double> Rand;             // Math.random
        public int Shown;                     // hareMesh.count: the hares drawn this frame, in List order among those Ok
        readonly LandShape land; readonly Lands lands; readonly Folk folk;
        public double HareT;                  // hareT: seconds to the next look for room

        public Hares(LandShape land, Lands lands, Folk folk, int seed = 144)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) List.Add(new Hare { Rot = k * 1.7, Ph = k * 2.3 });
        }

        // hareOk(c): land with nothing on it but trees, bushes or flowers
        public bool Ok(int c)
        {
            if (land.Thorny(c)) return false; int k = land.Obj[c];
            return land.Heights[c] >= 2 && land.Rock[c] == 0 && land.Bld[c] == 0 && !lands.Hidden(c) && land.Path[c] == 0 && land.BridgeAt[c] == 0
                   && (k == 0 || k == Flora.T_TREE || k == Flora.T_BUSH || k == Flora.T_BUSH_EMPTY || k == 10 || k == 16) && !(Busy != null && Busy(c));
        }

        // hareFar(c): no building in the 5 × 5 cells round it
        public bool Far(int c)
        {
            int i = c % land.W, j = c / land.W;
            for (int y = j - 2; y <= j + 2; y++)
                for (int x = i - 2; x <= i + 2; x++)
                    if (land.Inb(x, y) && land.Bld[land.Idx(x, y)] != 0) return false;
            return true;
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // where the prototype places a hare: on the ground (wobbled like the rest) plus this frame's hop
        public void Pose(Hare h, out double x, out double y, out double z)
        {
            x = h.X + TerraMath.Wdx(h.X, h.Z); y = land.StandY(h.X, h.Z) + h.Y; z = h.Z + TerraMath.Wdz(h.X, h.Z);
        }

        // hareGoal(h, fx, fz): twelve tries at a spot, away from fx, fz when given
        public bool Goal(Hare h, bool away = false, double fx = 0, double fz = 0)
        {
            int c0 = CellAt(h.X, h.Z), h0 = land.Heights[c0];
            for (int n = 0; n < 12; n++)
            {
                double a = away ? Math.Atan2(h.X - fx, h.Z - fz) + (Rand() - .5) * 1.6 : Rand() * Math.PI * 2, r = away ? 2.2 + Rand() * 1.6 : .7 + Rand() * 2;
                double x = h.X + Math.Sin(a) * r, z = h.Z + Math.Cos(a) * r;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j), m = CellAt((h.X + x) / 2, (h.Z + z) / 2);
                if (!Ok(c) || !Ok(m) || Math.Abs(land.Heights[c] - h0) > 1 || Math.Abs(land.Heights[m] - h0) > 1) continue;
                double tx = TerraMath.Clamp(x, i + .15, i + .85), tz = TerraMath.Clamp(z, j + .15, j + .85); if (!land.DryWay(h.X, h.Z, tx, tz)) continue; h.Tx = tx; h.Tz = tz;      // step U1165: hares ran through the sea
                return true;
            }
            return false;
        }

        // updateHares(dt, t)
        public void Update(double dt, double t)
        {
            if ((HareT -= dt) <= 0)
            {
                HareT = 3;
                foreach (var h in List)
                {
                    if (h.Ok) continue;
                    for (int n = 0; n < 40; n++)
                    {
                        int c = (int)Math.Floor(Rand() * land.N);
                        if (!Ok(c) || !Far(c) || land.Drowned(c)) continue;
                        double x = c % land.W + .5, z = c / land.W + .5;
                        if (folk.People.Exists(f => Math.Abs(f.X - x) + Math.Abs(f.Z - z) < 4)) continue;
                        h.X = h.Tx = x; h.Z = h.Tz = z; h.Ok = true; h.Wait = 1 + Rand() * 4; h.Grow = 0; h.Fast = false; h.White = land.Cold(c) ? 1 : 0;
                        break;
                    }
                }
            }
            int shown = 0;
            foreach (var h in List)
            {
                if (!h.Ok) continue;
                int c = CellAt(h.X, h.Z);
                if (!Ok(c)) { h.Ok = false; continue; }
                if ((h.Flee -= dt) <= 0)
                    foreach (var f in folk.People)
                        if (Math.Abs(f.X - h.X) + Math.Abs(f.Z - h.Z) < 1.4) { if (Goal(h, true, f.X, f.Z)) { h.Fast = true; h.Flee = 1.2; } break; }
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz), y = 0, tilt = 0;
                if (d < .03)
                {
                    h.Fast = false; h.Hp = 0;
                    if ((h.Wait -= dt) <= 0)
                    {
                        if (!Far(c) && Rand() < .4) { h.Ok = false; continue; }
                        Goal(h); h.Wait = 2 + Rand() * 6;
                    }
                    tilt = Math.Max(0, Math.Sin(t * .8 + h.Ph)) > .95 ? -.35 : Math.Sin(t * 1.3 + h.Ph) * .05;
                }
                else
                {
                    double sp = Math.Min(d, (h.Fast ? 2.6 : 1.2) * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp; h.Hp += dt * (h.Fast ? 5 : 3.4);
                    y = Math.Abs(Math.Sin(h.Hp * Math.PI)) * (h.Fast ? .13 : .08); tilt = .12;
                    double da = Math.Atan2(dx, dz) - h.Rot;
                    while (da > Math.PI) da -= 2 * Math.PI;
                    while (da < -Math.PI) da += 2 * Math.PI;
                    h.Rot += da * Math.Min(1, dt * 12);
                }
                h.Grow = Math.Min(1, h.Grow + dt * 1.5); h.White += Math.Max(-dt * .12, Math.Min(dt * .12, (land.Cold(c) ? 1 : 0) - h.White));
                h.Y = y; h.Tilt = tilt; shown++;
            }
            Shown = shown;
        }
    }
}
