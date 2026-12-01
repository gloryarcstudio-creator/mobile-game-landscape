// The rain barrel (step U81), the prototype's waterFolk and updateBarrels without their sound. Each barrel not under the
// clouds starts a third full (lv .3) and fills in the rain (k/55 a second while k > .1, to the brim); in heavier rain
// (k > .3) drops run from its spout every .12 s near the camera. A resident (one at a time, 11..15 s, only with water
// in it and not in the rain) bends to fill the watering can (2.2 s), then walks the can round, pouring (lv falls 1/42 a
// second) with drops running from the spout; when the visit is nearly over it is counted, the first time told once
// (chronOnce water1) and now and then near the camera. The can stands by the barrel or is in the resident's hand. The
// place is in Core/Folk; the ice in winter comes with the seasons.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class RainBarrel
    {
        public const int WATER = 0x4f86a8;   // RB_WATER
        public const string WATER_TOAST = "Житель поливает из лейки дождевой водой";

        public sealed class Barrel { public double Lv = .3; }   // rbS: how full it is, 0..1

        public readonly Dictionary<int, Barrel> S = new Dictionary<int, Barrel>();
        public int WaterN;                                      // waterN: the cans poured
        public Func<double> RainK;                              // weather.cur === 'rain' (not in winter) ? weather.k : 0
        public Func<double, double, double, bool> NearBy;       // nearBy58(x, z, r)
        public Func<int, bool> NearCam;                         // nearCam(c)
        public Drops Drops;                                     // rbDrop
        public event Action<string, float> Toast;
        double dropT;                                           // rbDT
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Decor decor; readonly Random rnd;

        public RainBarrel(Folk folk, LandShape land, Lands lands, Decor decor, int seed = 101)
        {
            this.folk = folk; this.land = land; this.lands = lands; this.decor = decor; rnd = new Random(seed);
            folk.WaterFolk = WaterFolk; folk.BarrelLv = Lv;
        }

        double R() => rnd.NextDouble();

        // how full the barrel on cell c is, or -1 before updateBarrels has seen it
        public double Lv(int c) => S.TryGetValue(c, out var B) ? B.Lv : -1;

        // the water's surface in the barrel, above the barrel's foot
        public static double SurfaceY(double lv) => .04 + lv * .27;

        // waterFolk(f, dt, t): fill the can, bent over the barrel, then walk it round pouring
        public void WaterFolk(Folk.Person f, double dt, double t)
        {
            int c = f.RestC;
            if (!S.TryGetValue(c, out var B)) { f.Wait = Math.Min(f.Wait, .2); return; }
            double e = f.WtE, r = folk.DecRot(c);
            f.WtE += dt;   // time - f.wt0 as the prototype's frames count it
            if (e < 2.2) { f.Rot = r + Math.PI; f.RotX = .32; f.Pour = false; return; }
            f.Rot = r + Math.Sin(t * .7 + f.Ph) * .5; f.RotX = .06; f.Pour = B.Lv > .02 && f.Wait > 1;
            if (f.Pour)
            {
                B.Lv = Math.Max(0, B.Lv - dt / 42);
                if (R() < dt * 14)
                {
                    double a = f.Rot, x = f.X + Math.Sin(a) * .27, z = f.Z + Math.Cos(a) * .27;
                    double dx = (R() - .5) * .03, dz = (R() - .5) * .03;
                    Drops?.Add(x + dx, land.StandY(f.X, f.Z) + .2, z + dz, Math.Sin(a) * .25, Math.Cos(a) * .25, land.StandY(x, z));
                }
            }
            if (f.Wait < 1.2 && !f.WDone)
            {
                f.WDone = true; WaterN++;
                if (folk.ChronOnce("water1") || NearCam != null && NearCam(c) && R() < .3) Toast?.Invoke(WATER_TOAST, 3.2f);
            }
        }

        // updateBarrels(dt): fill in the rain, drops from the spout
        public void Update(double dt)
        {
            double rain = RainK != null ? RainK() : 0;
            dropT -= dt;
            foreach (int c in folk.CellsOf(Folk.T_BARREL))
            {
                if (lands.Hidden(c)) continue;
                if (!S.TryGetValue(c, out var B)) { B = new Barrel(); S[c] = B; }
                if (rain > .1) B.Lv = Math.Min(1, B.Lv + dt * rain / 55);
                if (rain > .3 && dropT <= 0 && NearBy != null && NearBy(c % land.W + .5, c / land.W + .5, 16))
                {
                    decor.Local(c, -.03, .46, -.03, out double x, out double y, out double z);
                    Drops?.Add(x, y, z, 0, 0, land.CurY[c] + SurfaceY(B.Lv));
                }
            }
            if (dropT <= 0) dropT = .12;
        }
    }
}
