// The eagles of the Mountain island (step U641), the prototype's updateEagles68: while the island is open, by day (eve under .75), not in rain over .4, with the
// view within 30 of the island and the camera within 72, two eagles circle high over its peak, gliding on the wind and every 4 to 11 s beating their wings.
// Their cry is heard near by. The first sight of them is told. Looks and sound only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class PeakEagles : WildScene
    {
        const double PEAK_X = 61.3, PEAK_Z = 9.8;
        public sealed class Eagle { public double A, R, Ph, Flap, FlapIn; }
        public readonly Eagle[] Both = { new Eagle { R = 3.6, FlapIn = 3 }, new Eagle { A = 3.1, R = 2.5, Ph = 2.1, FlapIn = 7 } };   // egl
        public double Cry = 8;                         // eglCry
        public readonly Part Bodies, Lefts, Rights;

        public PeakEagles(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 70) : base(land, lands, sites, folk, seed, 2)
        {
            Bodies = NewPart("rs_egl_body", 2, true); Lefts = NewPart("rs_egl_wing_l", 2, true); Rights = NewPart("rs_egl_wing_r", 2, true);
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = lands.LandOpen(Isle) && EveNow < .75 && Wet <= .4 && CamDist() < 72 && Hyp(CamX() - Lx, CamZ() - Lz) < 30;
            Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .5); if (Fade < .02) return;
            double top = LandShape.LevelY(8) + 1.1;
            foreach (var e in Both)
            {
                e.A += (.22 + .05 * Math.Sin(t * .13 + e.Ph)) * (Reduced ? .6 : 1) * dt;
                double r = e.R + Math.Sin(t * .21 + e.Ph) * 1.1, x = PEAK_X + Math.Cos(e.A) * r, z = PEAK_Z + Math.Sin(e.A) * r, y = top + e.Ph * .25 + Math.Sin(t * .37 + e.Ph) * .5;
                if ((e.FlapIn -= dt) <= 0) { e.Flap = 1.1; e.FlapIn = 4 + Rand() * 7; }
                e.Flap = Math.Max(0, e.Flap - dt); double wing = e.Flap > 0 ? Math.Sin(e.Flap * 13) * .55 : .12 + Math.Sin(t * 1.3 + e.Ph) * .04;
                var body = M4.Yxz(x, y, z, -.05, Math.Atan2(-Math.Sin(e.A), Math.Cos(e.A)), -.32, 1.7 * Fade); Bodies.Add(body); Lefts.Add(Joint(body, -.035, .01, 0, 0, -wing)); Rights.Add(Joint(body, .035, .01, 0, 0, wing));
            }
            if (Fade <= .7) return;
            Tell("eagle68", "Над вершиной Горного острова кружат орлы");
            if ((Cry -= dt) > 0) return;
            Cry = 12 + Rand() * 16; if (Hyp(CamX() - PEAK_X, CamZ() - PEAK_Z) < 20 && CamDist() < 50) { Beep(1900, .18, .007, "triangle", 1500); Beep(1750, .42, .006, "triangle", 950, .2); }
        }
    }
}
