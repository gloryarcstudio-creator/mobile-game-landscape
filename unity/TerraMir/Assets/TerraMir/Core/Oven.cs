// The outdoor oven (step U65), the prototype's ovenFolk and updateOvens without their sound. A baker (one at a time,
// 12..18 s; the rain comes with the weather) leans to the oven, sliding bread in and out with the peel; the oven heats
// up while he works (4 s to full) and cools slowly after (30 s). Near the end of the work a loaf comes out and cools on
// the table (three at most; every 60..90 s one is eaten). The first bread goes into the chronicle and is told, later
// ones near the camera now and then. A hot oven's mouth glows (more in the evening) and it puffs smoke. The place is
// in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Oven
    {
        public const string TOAST = "Из печи достали горячий каравай";
        public static readonly double[][] LOAF_SLOT = { new[] { .29, .315, .13 }, new[] { .39, .315, .15 }, new[] { .33, .315, .22 } };

        public readonly Dictionary<int, double> OvenH = new Dictionary<int, double>(), OvenST = new Dictionary<int, double>();   // ovenH: heat; ovenST: till the next puff
        public readonly Dictionary<int, int> OvenL = new Dictionary<int, int>();   // ovenL: loaves on the table
        public int BreadN;
        public double LoafT = 70;                        // loafT: till a loaf is eaten
        public Func<int, bool> NearCam;                  // nearCam(c)
        public Smoke Smoke;
        public event Action<string, float> Toast;
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Random rnd;

        public Oven(Folk folk, LandShape land, Lands lands, int seed = 43)
        {
            this.folk = folk; this.land = land; this.lands = lands; rnd = new Random(seed);
            folk.OvenFolk = OvenFolk;
        }

        double R() => rnd.NextDouble();
        public double Heat(int c) => OvenH.TryGetValue(c, out double h) ? h : 0;
        public int Loaves(int c) => OvenL.TryGetValue(c, out int n) ? n : 0;

        // ovenFolk(f, dt, t)
        public void OvenFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC;
            OvenH[c] = Math.Min(1, Heat(c) + dt / 4); f.RotX = .08 + Math.Max(0, Math.Sin(t * 1.2 + f.Ph)) * .12;
            if (f.Wait < 1.2 && !f.Baked)
            {
                f.Baked = true; OvenL[c] = Math.Min(3, Loaves(c) + 1); BreadN++;
                if (folk.ChronOnce("bread1") || NearCam != null && NearCam(c) && R() < .4) Toast?.Invoke(TOAST, 3.2f);
            }
        }

        // updateOvens: a loaf eaten now and then, a cold oven cooling, smoke from a hot one
        public void Update(double dt)
        {
            if ((LoafT -= dt) <= 0)
            {
                LoafT = 60 + R() * 30;
                foreach (int c in new List<int>(OvenL.Keys)) if (OvenL[c] > 0) OvenL[c]--;
            }
            foreach (int c in folk.CellsOf(Folk.T_OVEN))
            {
                if (lands.Hidden(c)) continue;
                double h = Heat(c);
                bool busy = folk.People.Exists(f => f.Rest && f.Oven && f.RestC == c);
                if (!busy && h > 0) { h = Math.Max(0, h - dt / 30); OvenH[c] = h; }
                if (h <= .02) continue;
                double st = (OvenST.TryGetValue(c, out double s0) ? s0 : 0) - dt;
                if (st <= 0 && h > .3)
                {
                    st = .6; folk.BanLocal(c, -.08, -.1, out double qx, out double qz);
                    Smoke?.At(qx + TerraMath.Wdx(qx, qz), land.CurY[c] + .5, qz + TerraMath.Wdz(qx, qz), 2.2);
                }
                OvenST[c] = st;
            }
        }

        // the glow in the oven's mouth (linear), flickering, brighter in the evening
        public static void Glow(double h, double eve, double t, int c, out double r, out double g, out double b)
        {
            double k = h * (.55 + .45 * eve) * (.85 + .15 * Math.Sin(t * 9 + c)); r = k; g = k * .45; b = k * .12;
        }

        // how far the peel in the baker's hands is pushed in
        public static double PeelIn(double t, double ph) => Math.Max(0, Math.Sin(t * 1.2 + ph)) * .1;
    }
}
