// Fireflies in the evening (step U625), the prototype's updateFireflies: thirty lights circle over the trees, bushes and flower beds of the view, each
// round its own cell, swelling and fading; they come out as it grows dark and stay in while it rains. Those the view has left behind move to a new cell
// every 2.5 s. No random is drawn: the cells are chosen by the hash.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Fireflies : ResidentScene
    {
        public const int MANY = 30, COLOUR = 0xfdffb8;   // FIRE_N, fireMat
        protected override string Hook => "fireflies";
        public readonly int[] Over = new int[MANY];      // flies: the cell each one circles over, −1: none
        readonly double[] pace = new double[MANY];
        double next;                                     // fireT
        public readonly Part Sparks;
        public bool Soft;                                // step U689: a glow round each, the body itself much smaller
        public readonly Points Glow; static readonly double[] LIGHT = Evening.Lin(0xf4ff7a);

        public Fireflies(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 39) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; Sparks = NewPart("rs_ffl_spark", MANY, false, COLOUR, .9); Glow = NewPoints(MANY, 1.2);
            for (int k = 0; k < MANY; k++) { Over[k] = -1; pace[k] = .35 + TerraMath.Hash(k, 3) * .4; }
        }

        static bool Leafy(int o) => o == Flora.T_TREE || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_ORCHARD || o == 10 || o == 16;   // or a flower bed, or a tree in blossom

        void Choose()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), W = land.W; var list = new List<int>();
            int rx = (int)Math.Floor(Math.Max(4, Math.Min(11, CamDist() * .45)) + .5), rz = (int)Math.Floor(Math.Max(3, Math.Min(9, CamDist() * .36)) + .5);
            for (int j = cj - rz; j <= cj + rz; j++)
                for (int i = ci - rx; i <= ci + rx; i++) if (land.Inb(i, j)) { int c = land.Idx(i, j); if (Leafy(land.Obj[c]) && !land.Cold(c) && !lands.Hidden(c)) list.Add(c); }
            for (int k = 0; k < MANY; k++)
            {
                int c = Over[k]; if (c >= 0 && land.Obj[c] != 0 && Math.Abs(c % W - ci) <= rx + 1 && Math.Abs(c / W - cj) <= rz + 1) continue;
                Over[k] = list.Count > 0 ? list[(int)Math.Floor(TerraMath.Hash(k * 3.7 + ci, cj + k) * list.Count) % list.Count] : -1;
            }
        }

        public override void Update(double dt, double t)
        {
            Hide(); Glow.N = 0; double eve = EveNow; if (!(eve > .25) || Wet > .3) { next = 0; return; }
            if ((next -= dt) <= 0) { next = 2.5; Choose(); }
            for (int k = 0; k < MANY; k++)
            {
                int c = Over[k]; if (c < 0) continue;
                double ph = k * 2.4, x = c % land.W + .5 + Math.Sin(t * pace[k] + ph) * 1.05, z = c / land.W + .5 + Math.Cos(t * pace[k] * .8 + ph * 1.3) * 1.05, b = Math.Sin(t * 1.9 + ph * 2), s = .3 + .7 * b * b;
                double y = Math.Max(land.CurY[c], land.SampleY(Math.Max(0, Math.Min(land.W - .01, x)), Math.Max(0, Math.Min(land.H - .01, z)))) + .5 + Math.Sin(t * .7 + ph) * .25;
                if (Soft) { Glow.Add(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z), LIGHT[0] * s * s, LIGHT[1] * s * s, LIGHT[2] * s * s); s *= .38; }
                Sparks.Put(M4.T(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z)), M4.S(s, s, s));
            }
            Sparks.Alpha = Math.Min(1, (eve - .25) * 2.5); Glow.Alpha = Sparks.Alpha * .8;
        }
    }
}
