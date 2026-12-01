// Jumping fish and splash rings (step U69), the prototype's fishJump, ripple and updateFishJumps without the ice: every
// 2.5..6.5 s a fish leaps out of open water near the camera's spot and falls back in .4..7 of a cell away, in an arc of
// .75 s, with a splash ring where it leaves the water and one where it comes back; six at most in the air. A ring
// spreads and fades over 1.1 s, eight at most. The water wheel's paddles and the fishers' catch (which flies to the
// fisher and leaves no second ring) make them too.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FishJumps
    {
        public const int FJ_N = 6, RIP_N = 8;
        public const double RING_T = 1.1;
        // a fish in the air: from x0, z0 at y0 to x1, z1 at y1 in dur seconds, h high; caught by a fisher (c)
        public sealed class Leap { public double X0, Z0, X1, Z1, Y0, Y1, Dur, H, T; public bool C; }
        // a splash ring: where it is (warped) and its age; done at RING_T
        public sealed class Ring { public double X, Y, Z, T = 9; }

        public readonly List<Leap> FishJ = new List<Leap>();
        public readonly Ring[] Ripples = new Ring[RIP_N];
        public double FishNext = 3;                      // fishNext: till the next fish leaps
        public int Jumps, Rings;
        public Func<double> CamX = () => 0, CamZ = () => 0;   // cam.tx, cam.tz
        public Func<bool> Ice;                           // iceMesh.visible (comes with the seasons): no fish through the ice
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Random rnd;
        double now;

        public FishJumps(LandShape land, Lands lands, Construction sites, int seed = 59)
        {
            this.land = land; this.lands = lands; this.sites = sites; rnd = new Random(seed);
            for (int q = 0; q < RIP_N; q++) Ripples[q] = new Ring();
        }

        double R() => rnd.NextDouble();

        // ripple(x, z): the first ring that is done (or the first) starts again here, on the water as it bobs now
        public void Ripple(double x, double z)
        {
            Ring r = Ripples[0];
            foreach (var q in Ripples) if (q.T >= RING_T) { r = q; break; }
            r.T = 0; r.X = x + TerraMath.Wdx(x, z); r.Y = Waterwheel.WaterY(now) + .015; r.Z = z + TerraMath.Wdz(x, z); Rings++;
        }

        // fishJump(x0, z0, x1, z1, y0, y1, dur, h, catchIt)
        public void Jump(double x0, double z0, double x1, double z1, double y0, double y1, double dur, double h, bool c)
        {
            if (FishJ.Count >= FJ_N) FishJ.RemoveAt(0);
            FishJ.Add(new Leap { X0 = x0, Z0 = z0, X1 = x1, Z1 = z1, Y0 = y0, Y1 = y1, Dur = dur, H = h, C = c });
            Jumps++; Ripple(x0, z0);
        }

        bool Open(int c) => sites.WaterAt(c) && !lands.Hidden(c);

        // updateFishJumps(dt, t): a new fish now and then near the camera, the fish in the air, the rings
        public void Update(double dt, double t)
        {
            now = t;
            if ((FishNext -= dt) <= 0)
            {
                FishNext = 2.5 + R() * 4;
                for (int n = 0; n < 20; n++)
                {
                    double x = CamX() + (R() - .5) * 18, z = CamZ() + (R() - .5) * 12; int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                    if (!land.Inb(i, j)) continue;
                    if (!Open(land.Idx(i, j)) || Ice != null && Ice()) continue;
                    double a = R() * 6.28, L = .4 + R() * .3, x1 = x + Math.Sin(a) * L, z1 = z + Math.Cos(a) * L;
                    if (!Open(Guide.CellAt(land, x1, z1))) continue;
                    double wy = Waterwheel.WaterY(t);
                    Jump(x, z, x1, z1, wy, wy, .75, .28 + R() * .18, false);
                    break;
                }
            }
            for (int k = FishJ.Count - 1; k >= 0; k--)
            {
                var q = FishJ[k]; q.T += dt;
                if (q.T >= q.Dur) { if (!q.C) Ripple(q.X1, q.Z1); FishJ.RemoveAt(k); }
            }
            foreach (var r in Ripples) if (r.T < RING_T) r.T += dt;
        }

        // where a fish is (before the warp), which way it heads and how it tips along its arc
        public static void Pose(Leap q, out double x, out double y, out double z, out double yaw, out double pitch)
        {
            double u = q.T / q.Dur;
            x = q.X0 + (q.X1 - q.X0) * u; z = q.Z0 + (q.Z1 - q.Z0) * u;
            y = q.Y0 + (q.Y1 - q.Y0) * u + 4 * q.H * u * (1 - u);
            double vy = (q.Y1 - q.Y0) + 4 * q.H * (1 - 2 * u), ds = Math.Sqrt((q.X1 - q.X0) * (q.X1 - q.X0) + (q.Z1 - q.Z0) * (q.Z1 - q.Z0));
            if (ds == 0) ds = .01;
            yaw = Math.Atan2(q.X1 - q.X0, q.Z1 - q.Z0); pitch = -Math.Atan2(vy, ds);
        }

        // a ring's size and opacity
        public static double RingScale(Ring r) => 1 + r.T * 3.2;
        public static double RingAlpha(Ring r) => .55 * (1 - r.T / RING_T);
    }
}
