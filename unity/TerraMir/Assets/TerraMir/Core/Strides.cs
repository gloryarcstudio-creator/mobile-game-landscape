// Giant strides and stilts (step U77), as the prototype's updateGiantSteps, updateStilts and kidPose have them. On the
// giant strides the cap on the pole turns faster with one child holding a rope (1.1) and faster still with two (1.5),
// slowing to a stop when they let go; each child runs round the pole on its rope (.52 out) and flies up with every
// stride, higher as the cap speeds up; each turn with children counts (gsLaps), two flying fast go into the chronicle
// (gs1). Each rope hangs from the cap to its child's hands, or to the pole when no one holds it. On stilts a child strides
// round the stand (.62 out), .2 up, swaying, the two stilts swinging forward and back under it; the first time near the
// camera goes into the chronicle (stl1). The whoosh and the laughter come with the sounds.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Strides : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const int T_GIANT = 87, T_STILTS = 90;

        public sealed class Giant { public double Ang, W; public int N; }   // gsS: the cap's turn and speed, the children on it

        public readonly Dictionary<int, Giant> Giants = new Dictionary<int, Giant>();
        public int Laps; public double Max, Steps;                         // gsLaps, gsMax, stlSteps
        public Func<int, bool> NearCam;
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Random rnd;

        public Strides(Folk folk, LandShape land, Lands lands, int seed = 83)
        {
            this.folk = folk; this.land = land; this.lands = lands; rnd = new Random(seed);
        }

        public Giant GiantAt(int c) { if (!Giants.TryGetValue(c, out var s)) Giants[c] = s = new Giant { Ang = rnd.NextDouble() * 6 }; return s; }   // gsGet

        // gsLift(S, slot): how high a child flies on its stride
        public static double Lift(Giant s, int slot) => Math.Pow(Math.Max(0, Math.Sin(s.Ang * 2.2 + slot * 1.7)), 1.5) * .26 * Math.Min(1, s.W / 1.5);

        public void Update(double dt, Kids kids)
        {
            foreach (int c in folk.CellsOf(T_GIANT))
            {
                if (lands.Hidden(c)) continue;
                var s = GiantAt(c); int n = 0;
                foreach (var h in kids.List) if (h.St == "play" && h.Pk == T_GIANT && h.Play == c) n++;
                s.N = n;
                double want = n >= 2 ? 1.5 : n > 0 ? 1.1 : 0, pa = s.Ang;
                s.W += (want - s.W) * Math.Min(1, dt * .8); s.Ang += s.W * dt;
                if (n > 0 && Math.Floor(pa / 6.283) != Math.Floor(s.Ang / 6.283))
                {
                    Laps++;
                    if (NearCam != null && NearCam(c)) { this.Beep(230, .25, .004, "sine", 170); if (Voice.Luck() < .5) this.Beep(880, .1, .004, "sine", 1250, .1); }
                }
                foreach (var h in kids.List) if (h.St == "play" && h.Pk == T_GIANT && h.Play == c) Max = Math.Max(Max, Lift(s, h.Slot));
                if (n >= 2 && s.W > 1) folk.ChronOnce("gs1");
            }
            bool any = false, seen = false;
            foreach (var h in kids.List)
            {
                if (h.St != "play" || h.Pk != T_STILTS) continue;
                any = true; Steps += dt;
                if (NearCam != null && NearCam(h.Play)) seen = true;
            }
            if (any && seen) folk.ChronOnce("stl1");
        }

        // where the cap is (on the pole, 1.48 up) in the prototype's coordinates
        public void Cap(int c, out double x, out double y, out double z)
        {
            double cx = c % land.W + .5, cz = c / land.W + .5;
            x = cx + TerraMath.Wdx(cx, cz); y = land.CurY[c] + 1.48; z = cz + TerraMath.Wdz(cx, cz);
        }

        // rope q: from the cap's rim to its child's hands (h, null when no one holds it), or down to the pole
        public void Rope(int c, int q, Kids.Kid h, out double x0, out double y0, out double z0, out double x1, out double y1, out double z1)
        {
            double cx = c % land.W + .5, cz = c / land.W + .5, wx = TerraMath.Wdx(cx, cz), wz = TerraMath.Wdz(cx, cz), top = land.CurY[c] + 1.48;
            double a = GiantAt(c).Ang + q * Math.PI / 2;
            x0 = cx + wx + Math.Sin(a) * .09; y0 = top - .02; z0 = cz + wz + Math.Cos(a) * .09;
            if (h != null) { x1 = h.X + wx - Math.Sin(a) * .05; y1 = h.Y + .2; z1 = h.Z + wz - Math.Cos(a) * .05; }
            else { x1 = cx + wx + Math.Sin(a) * .16; y1 = land.CurY[c] + .32; z1 = cz + wz + Math.Cos(a) * .16; }
        }

        // stilt k (0 the left, 1 the right) under a child on stilts: from the ground to its feet, swinging with its stride
        public void Stilt(Kids.Kid h, int k, out double x0, out double y0, out double z0, out double x1, out double y1, out double z1)
        {
            int c = h.Play, i = c % land.W, j = c / land.W;
            double wx = TerraMath.Wdx(i + .5, j + .5), wz = TerraMath.Wdz(i + .5, j + .5), fx = Math.Sin(h.Rot), fz = Math.Cos(h.Rot);
            double sd = k == 1 ? .035 : -.035, fw = Math.Sin(h.StlPh + k * Math.PI) * .05, x = h.X + fz * sd + fx * fw, z = h.Z - fx * sd + fz * fw, gy = land.StandY(x, z);
            x0 = x + wx; y0 = gy - .01; z0 = z + wz;
            x1 = x + wx + fx * .01; y1 = (h.Y != 0 ? h.Y : gy) + .2; z1 = z + wz + fz * .01;
        }
    }
}
