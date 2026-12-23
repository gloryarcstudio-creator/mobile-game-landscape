// The rocking horse and the swing boat (step U76), as the prototype's updateRockHorses and updateSwingBoats have them.
// The horse rolls on its rockers about a point half a unit up: with a child in the saddle it rocks higher (.2) and
// faster, empty it settles; each half rock with a rider counts (rhRocks), the first ride goes into the chronicle (rh1).
// The swing boat hangs from its bar .96 up and swings higher with one child in it (.28) and higher still with two (.5),
// settling when empty; two swinging high (over .3) go into the chronicle (swb1). Both keep the points where the riders
// stand (the saddle; the boat's two ends) for the children's poses. The creaks and the squeal come with the sounds.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Rides : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public const int T_HORSE = 82, T_SWINGBOAT = 83;

        public sealed class Horse { public double A, P, Ang, Sx, Sy, Sz; public bool Ok; }                // rhS: amplitude, phase, angle, saddle
        public sealed class Boat { public double A, P, Ang; public readonly double[][] Pts = { new double[3], new double[3] }; public bool Ok; }   // swbS

        public readonly Dictionary<int, Horse> Horses = new Dictionary<int, Horse>();
        public readonly Dictionary<int, Boat> Boats = new Dictionary<int, Boat>();
        public int Rocks, Swings;                                                                         // rhRocks, swbSwings
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Random rnd;

        public Rides(Folk folk, LandShape land, Lands lands, int seed = 79)
        {
            this.folk = folk; this.land = land; this.lands = lands; rnd = new Random(seed);
        }

        public Horse HorseAt(int c) { if (!Horses.TryGetValue(c, out var s)) Horses[c] = s = new Horse(); return s; }                          // rhGet
        public Boat BoatAt(int c) { if (!Boats.TryGetValue(c, out var s)) Boats[c] = s = new Boat { P = rnd.NextDouble() * 6 }; return s; }  // swbGet

        // decW58: the decoration's place (warped cell centre, its height) and turn
        void Base(int c, out double x, out double y, out double z, out double r)
        {
            double cx = c % land.W + .5, cz = c / land.W + .5;
            x = cx + TerraMath.Wdx(cx, cz); y = land.CurY[c]; z = cz + TerraMath.Wdz(cx, cz); r = folk.DecRot(c);
        }

        static int Riders(Kids kids, int kind, int c) { int n = 0; foreach (var h in kids.List) if (h.St == "play" && h.Pk == kind && h.Play == c) n++; return n; }

        public void Update(double dt, Kids kids)
        {
            foreach (int c in folk.CellsOf(T_HORSE))
            {
                if (lands.Hidden(c)) continue;
                var s = HorseAt(c); bool rid = Riders(kids, T_HORSE, c) > 0;
                s.A += ((rid ? .2 : 0) - s.A) * Math.Min(1, dt * (rid ? 1.5 : .8));
                double pp = s.P; s.P += dt * (rid ? 3.4 : 2.6); s.Ang = s.A * Math.Sin(s.P);
                if (rid && Math.Floor(pp / Math.PI) != Math.Floor(s.P / Math.PI)) { Rocks++; if (this.ByCell(land, c)) this.Beep(300 + Voice.Luck() * 60, .07, .004, "triangle", 250); }
                // the saddle (0, .44, -.02) on the horse rolled about (0, .5, 0) and shifted .5·a along: decW58 · T(0, .5, .5a) · Rx(a) · T(0, -.5, 0)
                Base(c, out double x0, out double y0, out double z0, out double r);
                double a = s.Ang, yy = .5 - .06 * Math.Cos(a) + .02 * Math.Sin(a), zz = .5 * a - .06 * Math.Sin(a) - .02 * Math.Cos(a);
                s.Sx = x0 + zz * Math.Sin(r); s.Sy = y0 + yy; s.Sz = z0 + zz * Math.Cos(r); s.Ok = true;
                if (rid) folk.ChronOnce("rh1");
            }
            foreach (int c in folk.CellsOf(T_SWINGBOAT))
            {
                if (lands.Hidden(c)) continue;
                var s = BoatAt(c); int nk = Riders(kids, T_SWINGBOAT, c);
                double want = nk >= 2 ? .5 : nk == 1 ? .28 : 0;
                s.A += (want - s.A) * Math.Min(1, dt * (want > s.A ? .6 : .45));
                double pp = s.P; s.P += dt * 2.6; s.Ang = s.A * Math.Sin(s.P);
                if (nk > 0 && Math.Floor(pp / Math.PI) != Math.Floor(s.P / Math.PI))
                {
                    Swings++;
                    if (this.ByCell(land, c)) { this.Beep(250 + Voice.Luck() * 40, .09, .005, "triangle", 210); if (nk >= 2 && s.A > .4 && Voice.Luck() < .15) this.Beep(900, .12, .004, "sine", 1300, .05); }
                }
                // the boat's ends (0, -.67, ±.16) under the bar: decW58 · T(0, .96, 0) · Rx(a)
                Base(c, out double x0, out double y0, out double z0, out double r);
                double a = s.Ang;
                for (int q = 0; q < 2; q++)
                {
                    double lz = q == 1 ? -.16 : .16, yy = -.67 * Math.Cos(a) - lz * Math.Sin(a), zz = -.67 * Math.Sin(a) + lz * Math.Cos(a);
                    s.Pts[q][0] = x0 + zz * Math.Sin(r); s.Pts[q][1] = y0 + .96 + yy; s.Pts[q][2] = z0 + zz * Math.Cos(r);
                }
                s.Ok = true;
                if (nk >= 2 && s.A > .3) folk.ChronOnce("swb1");
            }
        }
    }
}
