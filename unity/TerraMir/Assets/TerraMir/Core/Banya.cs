// The bath house (step U66), the prototype's banSteam and updateBanya without the winter: up to two residents go in to
// steam (13..20 s) with a puff of steam at the door, and while anyone is inside the chimney smokes every .55 s. Running
// out to roll in the snow comes with the seasons. The places are in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Banya
    {
        public readonly Dictionary<int, double> BanT = new Dictionary<int, double>();   // banT: till the chimney's next puff
        public Smoke Smoke;
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Random rnd;

        public Banya(Folk folk, LandShape land, Lands lands, int seed = 47)
        {
            this.folk = folk; this.land = land; this.lands = lands; rnd = new Random(seed);
            folk.BanSteam = Steam;
        }

        double R() => rnd.NextDouble();

        // banSteam(c, n): n puffs of steam at the door, one over the other
        public void Steam(int c, int n)
        {
            folk.BanLocal(c, .13, .33, out double x, out double z);
            for (int q = 0; q < n; q++)
                Smoke?.At(x + TerraMath.Wdx(x, z) + (R() - .5) * .1, land.CurY[c] + .3 + q * .08, z + TerraMath.Wdz(x, z), 1.4 + R() * .6);
        }

        // how many are steaming in the bath house on cell c
        public int Inside(int c) => folk.People.FindAll(f => f.Rest && f.Ban && f.RestC == c).Count;

        // updateBanya: the chimney smokes while anyone is inside
        public void Update(double dt)
        {
            foreach (int c in folk.CellsOf(Folk.T_BANYA))
            {
                if (lands.Hidden(c) || Inside(c) == 0) continue;
                double q = (BanT.TryGetValue(c, out double q0) ? q0 : 0) - dt;
                if (q <= 0)
                {
                    q = .55; folk.BanLocal(c, -.19, -.1, out double x, out double z);
                    Smoke?.At(x + TerraMath.Wdx(x, z), land.CurY[c] + .8, z + TerraMath.Wdz(x, z), 2.4);
                }
                BanT[c] = q;
            }
        }
    }
}
