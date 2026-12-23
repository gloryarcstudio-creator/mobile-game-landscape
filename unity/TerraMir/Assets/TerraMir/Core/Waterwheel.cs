// The water wheel (step U68), the prototype's wwGet and updateWaterWheels without their sound: each wheel on
// the low shore picks up speed toward 1.1 a second (it would stand still under the ice, which comes with the seasons),
// and near the camera water drips from the paddles above the water while it turns; the first one turning near the
// camera goes into the chronicle (chronOnce ww1), and there a splash ring spreads under the paddles every .9 s (step
// U69). A resident comes now and then to watch it (one at a time, 8..14 s, swaying a little); the place is in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Waterwheel : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const double HUB_Y = .08, HUB_Z = .62;
        public sealed class Wheel { public double Ang, W; }   // wwS: the wheel's turn and speed

        public readonly Dictionary<int, Wheel> WwS = new Dictionary<int, Wheel>();
        public int Turns;                                // wwTurns: half turns made
        public Func<int, bool> NearCam;                  // nearCam(c)
        public Func<bool> Ice;                           // iceReady() (comes with the seasons)
        public Action<double, double> Ripple;            // ripple(x, z) (Core/FishJumps, step U69)
        public Decor Decor;                              // decW58 for the ring under the paddles
        double wwRip;                                    // wwRip: till the next ring
        readonly Folk folk; readonly Lands lands; readonly Random rnd;

        public Waterwheel(Folk folk, Lands lands, int seed = 53)
        {
            this.folk = folk; this.lands = lands; rnd = new Random(seed);
        }

        // wwGet(c)
        public Wheel Get(int c)
        {
            if (!WwS.TryGetValue(c, out var S)) { S = new Wheel { Ang = rnd.NextDouble() * 6 }; WwS[c] = S; }
            return S;
        }

        // updateWaterWheels: the wheels turn
        public void Update(double dt)
        {
            bool ice = Ice != null && Ice();
            if ((wwRip -= dt) <= 0) wwRip = .9;
            foreach (int c in folk.CellsOf(Folk.T_WATERWHEEL))
            {
                if (lands.Hidden(c)) continue;
                var S = Get(c); double want = ice ? 0 : 1.1;
                S.W += (want - S.W) * Math.Min(1, dt * .5);
                double pa = S.Ang; S.Ang += S.W * dt;
                bool near = NearCam != null && NearCam(c);
                if (Math.Floor(pa / Math.PI) != Math.Floor(S.Ang / Math.PI)) { Turns++; if (near) { this.Beep(120, .2, .006, "triangle", 100); this.Beep(520, .12, .004, "sine", 260, .05); } }
                if (near && S.W > .3 && !ice && wwRip >= .9 - dt && Ripple != null && Decor != null)
                {
                    Decor.Local(c, .18, 0, HUB_Z, out double x, out _, out double z);
                    Ripple(x - TerraMath.Wdx(x, z), z - TerraMath.Wdz(x, z));
                }
                if (S.W > .3 && near) folk.ChronOnce("ww1");
            }
        }

        // whether the drops fall from the wheel on cell c: near the camera, while it turns, not under the ice
        public bool Drips(int c) => !(Ice != null && Ice()) && NearCam != null && NearCam(c) && Get(c).W > .3;

        // the drop k of 8 at time t, on the wheel's decoration (wl: the water's height over the cell): from a paddle on
        // the down-going side to the water, stretching and thinning as it falls; false when that paddle is under water
        public static bool Drop(int k, double t, double wl, out double x, out double y, out double z, out double p)
        {
            p = (t * 1.3 + k * .125) % 1;
            double th = -1 + (k % 4) * .24, y0 = HUB_Y + Math.Sin(th) * .42;
            x = Math.Cos(th) * .42 + .03 * p; y = y0 + (wl - y0) * p * p; z = HUB_Z + (k % 2 == 1 ? .05 : -.05);
            return y0 > wl;
        }

        // the water's height as the prototype bobs it
        public static double WaterY(double t) => LandShape.WATER + Math.Sin(t * .8) * .012;
    }
}
