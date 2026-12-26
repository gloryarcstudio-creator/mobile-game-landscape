// Mist over the water in the evening (step U627), the prototype's updateMist: on a still evening without rain it gathers slowly over the ponds and the sea
// near the view, up to 44 soft clouds that drift with the wind, breathe a little, melt over land and come anew every four seconds. The first evening of
// it goes in the chronicle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PondMist : ResidentScene
    {
        public const int MANY = 44;                    // MIST_N
        protected override string Hook => "pondmist";
        public sealed class Cloud { public double X, Z, Ph, A; }
        public readonly List<Cloud> List = new List<Cloud>();   // mistP
        public double Thick, Till;                     // mistK, mistT
        public readonly Points Haze;
        public double Blows => Wind;                   // step U919: the sheet drifts with it (Runtime/MistView)

        public PondMist(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 628) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; Haze = NewPoints(MANY, 5.2); Haze.Alpha = .5;   // mistTex is half see-through in the middle
        }

        void Gather()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()); List.RemoveAll(p => Math.Abs(p.X - CamX()) > 13 || Math.Abs(p.Z - CamZ()) > 10);
            for (int q = 0; q < 70 && List.Count < MANY; q++)
            {
                int i = ci + (int)Math.Floor((Rand() - .5) * 24), j = cj + (int)Math.Floor((Rand() - .5) * 18); if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j); if (sites.WaterAt(c) && !lands.Hidden(c)) List.Add(new Cloud { X = i + Rand(), Z = j + Rand(), Ph = Rand() * 6.28 });
            }
        }

        public override void Update(double dt, double t)
        {
            Haze.N = 0; bool still = Wind < .45 && EveNow > .3 && Wet <= .4; Thick += ((still ? 1 : 0) - Thick) * Math.Min(1, dt * .25);
            if (Thick < .01) { List.Clear(); return; }
            if ((Till -= dt) <= 0) { Till = 4; Gather(); }
            double w = .05 + Wind * .1, vx = Math.Sin(WindA()) * w, vz = Math.Cos(WindA()) * w;
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var p = List[k]; p.X += vx * dt; p.Z += vz * dt; int c = CellAt(p.X, p.Z);
                if (c >= 0 && sites.WaterAt(c)) p.A = Math.Min(1, p.A + dt * .25); else if ((p.A -= dt * .4) <= 0) List.RemoveAt(k);
            }
            foreach (var p in List)
            {
                double b = .34 * p.A * Thick * (.75 + .25 * Math.Sin(t * .4 + p.Ph));
                Haze.Add(p.X + TerraMath.Wdx(p.X, p.Z), LandShape.WATER + .22 + Math.Sin(t * .3 + p.Ph) * .06, p.Z + TerraMath.Wdz(p.X, p.Z), b, b, b * 1.04);
            }
            if (Thick > .8 && Haze.N > 5) ChronOnce?.Invoke("mist1");
        }
    }
}
