// The workbench (step U56), the prototype's wbGet, wbShave, wbFolk and updateBenches without their sound. A resident
// (one at a time, 13..19 s, not late in the evening; the rain comes with the weather) pushes the plane along the board
// over .75 s, leaning into it and stepping along with it, and draws it back over .5 s, lifting it a little; at the end
// of each push two curly shavings fly off sideways, fall and lie under the bench (16 at most there, for 4 minutes; 200
// in all; the snow comes with the seasons). The second stroke in the game is told once (chronOnce wb1), and now and then
// near the camera. A plane no one holds slides back to its rest. The place is in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Workbench : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string WB_TOAST = "Житель строгает доску на верстаке, и летит стружка";
        public const int MAX_SHAV = 200;

        public sealed class Plane { public double Px = .16, Py; public bool On; }   // wbS: the plane along the board, its lift, held this frame
        public sealed class Shaving { public double X, Y, Z, Vx, Vy, Vz, Ry, Rx, Age, Gy; public bool Land; public int C; }

        public readonly Dictionary<int, Plane> S = new Dictionary<int, Plane>();
        public readonly List<Shaving> Shav = new List<Shaving>();
        public int WbN;                                  // strokes in all
        public Func<int, bool> NearCam;                  // nearCam(c)
        public event Action<string, float> Toast;
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Decor decor; readonly Random rnd;

        public Workbench(Folk folk, LandShape land, Lands lands, Decor decor, int seed = 19)
        {
            this.folk = folk; this.land = land; this.lands = lands; this.decor = decor; rnd = new Random(seed);
            folk.WbFolk = WbFolk;
        }

        double R() => rnd.NextDouble();

        // wbGet(c)
        public Plane Get(int c)
        {
            if (!S.TryGetValue(c, out var P)) { P = new Plane(); S[c] = P; }
            return P;
        }

        // wbShave(c, px): two shavings off the end of the plane, thrown sideways from the bench
        void Shave(int c, double px)
        {
            double gy = land.CurY[c];
            decor.Pose(c, out _, out _, out _, out double r);
            for (int k = 0; k < 2; k++)
            {
                decor.Local(c, px + .07, Handwork.On(land) ? Handwork.BENCH + .0275 : .52, .02, out double x, out double y, out double z);
                double a = r + Math.PI / 2 + (R() - .5) * 1.6, sp = .35 + R() * .4;
                if (Shav.Count >= MAX_SHAV) Shav.RemoveAt(0);
                Shav.Add(new Shaving { X = x, Y = y, Z = z, Vx = Math.Sin(a) * sp, Vz = Math.Cos(a) * sp, Vy = .5 + R() * .6, Ry = R() * 6, Rx = R() * 6, C = c, Gy = gy });
            }
            WbN++; if (NearCam != null && NearCam(c)) this.Beep(190, .3, .012, "sawtooth", 140);
            if (WbN == 2 && folk.ChronOnce("wb1") || NearCam != null && NearCam(c) && R() < .04) Toast?.Invoke(WB_TOAST, 3.2f);
        }

        // wbFolk(f): a stroke each 1.25 s; in the last second the plane is put back and the resident straightens up
        public void WbFolk(Folk.Person f, double dt)
        {
            int c = f.RestC; var P = Get(c); P.On = true; f.WbT += dt;
            if (f.Wait < 1) { P.Px += (.16 - P.Px) * Math.Min(1, dt * 4); P.Py = 0; f.RotX = 0; return; }
            double v = (f.WbT % 1.25) / 1.25, px;
            if (v < .6) { double e = v / .6; px = -.2 + .38 * e; P.Py = 0; f.RotX = .12 + .18 * e; f.WbS = true; }
            else
            {
                double e = (v - .6) / .4; px = .18 - .38 * e; P.Py = .025 * Math.Sin(Math.PI * e); f.RotX = .3 - .18 * e;
                if (f.WbS) { f.WbS = false; Shave(c, .18); }
            }
            P.Px = px;
            folk.BanLocal(c, px * .55, Handwork.On(land) ? -.22 : -.34, out f.X, out f.Z);      // step U1027: nearer to a lower bench
        }

        // updateBenches: a plane no one held this frame slides back (3 a second); the shavings fly (falling 3.2, turning)
        // until they land, then lie
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_BENCHWORK))
            {
                if (lands.Hidden(c)) continue;
                var P = Get(c);
                if (!P.On) { P.Px += (.16 - P.Px) * Math.Min(1, dt * 3); P.Py = 0; }
                P.On = false;
            }
            for (int q = Shav.Count - 1; q >= 0; q--)
            {
                if (q >= Shav.Count) continue;   // two were taken out at once
                var p = Shav[q]; p.Age += dt;
                if (p.Land ? p.Age > 240 || land.Obj[p.C] != Folk.T_BENCHWORK : p.Age > 6) { Shav.RemoveAt(q); continue; }
                if (p.Land) continue;
                p.Vy -= 3.2 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt; p.Ry += dt * 7; p.Rx += dt * 5;
                double g = Math.Max(p.Gy, land.StandY(p.X, p.Z)) + .006;
                if (p.Y <= g && p.Vy < 0)
                {
                    p.Y = g; p.Land = true; p.Age = 0; p.Rx = Math.PI / 2;
                    int m = 0;
                    foreach (var o in Shav) if (o.Land && o.C == p.C) m++;
                    if (m > 16) { int old = Shav.FindIndex(o => o.Land && o.C == p.C); if (old >= 0) Shav.RemoveAt(old); }
                }
            }
        }
    }
}
