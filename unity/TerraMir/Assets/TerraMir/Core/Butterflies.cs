// Butterflies by day (step U625), the prototype's updateButterflies: up to fourteen of five colours flutter over the flower beds, the bushes and the
// trees in blossom of the view, one for every two of those; one whose flowers are gone flies to others. None in the evening or in the rain.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Butterflies : ResidentScene
    {
        public const int MANY = 14, FAR = 12;          // BFLY_N; how far from the view they look for flowers
        public static readonly int[] COLOURS = { 0xfff3d0, 0xf5c842, 0xe98f35, 0x86bde8, 0xf09ab5 };
        protected override string Hook => "butterflies";
        public sealed class Fly { public int C; public double A, S, Ph, R; }
        public readonly List<Fly> List = new List<Fly>();   // bflies
        double next;                                   // bflyT
        readonly double[][] tint = new double[COLOURS.Length][];
        public readonly Part Wings;

        public Butterflies(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 38) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; Wings = NewSheet("rs_bfl_wings", MANY); for (int k = 0; k < tint.Length; k++) tint[k] = Evening.Lin(COLOURS[k]);
        }

        static bool Blooms(int o) => o == 10 || o == 16 || o == 21 || o == Flora.T_BUSH || o == Flora.T_ORCHARD;   // a flower bed, a tree in blossom, the painted vase

        bool Field(int c) => land.Obj[c] == 0 && land.Bld[c] == 0 && land.Path[c] == 0 && Glades.Rich(land, c, out _) > .4;      // step U984: the poppies and cornflowers

        void Look()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()); var list = new List<int>();
            for (int j = cj - FAR; j <= cj + FAR; j++)
                for (int i = ci - FAR; i <= ci + FAR; i++) if (land.Inb(i, j)) { int c = land.Idx(i, j); if (!land.Cold(c) && !lands.Hidden(c) && (Blooms(land.Obj[c]) || Field(c))) list.Add(c); }
            int want = Math.Min(MANY, (list.Count + 1) / 2); if (List.Count > want) List.RemoveRange(want, List.Count - want);
            while (List.Count < want) List.Add(new Fly { C = list[(int)(Rand() * list.Count)], A = Rand() * 6, S = .6 + Rand() * .6, Ph = Rand() * 6, R = .25 + Rand() * .35 });
            foreach (var b in List) if (land.Obj[b.C] == 0 && !Field(b.C) && list.Count > 0) b.C = list[(int)(Rand() * list.Count)];
        }

        public override void Update(double dt, double t)
        {
            Hide(); if (EveNow >= .3 || Wet > .3) { List.Clear(); next = 0; return; }
            if ((next -= dt) <= 0) { next = 3; Look(); }
            for (int k = 0; k < List.Count; k++)
            {
                var b = List[k]; double x = b.C % land.W + .5, z = b.C / land.W + .5; b.A += dt * b.S;
                Wings.In(tint[k % tint.Length]).Put(M4.T(x + TerraMath.Wdx(x, z) + Math.Cos(b.A) * b.R + Math.Sin(b.A * 2.3) * .12, land.CurY[b.C] + .42 + Math.Sin(t * 2.1 + b.Ph) * .12, z + TerraMath.Wdz(x, z) + Math.Sin(b.A * 1.3) * b.R),
                    M4.RY(-b.A + Math.PI / 2), M4.S(.25 + .75 * Math.Abs(Math.Sin(t * 14 + b.Ph)), 1, 1));
            }
        }
    }
}
