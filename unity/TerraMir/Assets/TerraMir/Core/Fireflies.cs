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
        bool soft; public bool Soft { get => soft; set { soft = value; if (value && Beetles == null) { Glow.Close = true; Beetles = NewPart("own_ffl_beetle", MANY, false); Wings = NewPart("own_ffl_wing", MANY * 2, false); } } }      // step U689: a glow round each, the body itself much smaller
        // step U969: on a walk they fly right before the lens, and there each was a yellow plate. The light and the glow round it take no more than so much of the picture, and near by the beetle that carries the light is seen
        public const double RADIUS = .08, LAMP = .0032, HALO = .20, NEAR = 5;      // of the page's ball; the light to its distance; the glow to its distance; so near there is a beetle
        public Part Beetles { get; private set; } public Part Wings { get; private set; }      // null for the page's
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
                double wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z);
                if (Soft)
                {
                    double ex = CamPX() - wx, ey = CamPY() - y, ez = CamPZ() - wz, far = Math.Sqrt(ex * ex + ey * ey + ez * ez); Glow.Add(wx, y, wz, LIGHT[0] * s * s, LIGHT[1] * s * s, LIGHT[2] * s * s, Math.Min(1, far * HALO));
                    if (far < NEAR)      // it flies upright, its head to where it goes, the light under its tail
                    {
                        double way = Math.Atan2(Math.Cos(t * pace[k] + ph), -.8 * Math.Sin(t * pace[k] * .8 + ph * 1.3)), beat = .35 + .75 * Math.Sin(t * 71 + k * 1.7); Beetles.Put(M4.T(wx, y, wz), M4.RY(way), M4.RX(-.6));
                        for (int side = -1; side <= 1; side += 2) Wings.Put(M4.T(wx, y, wz), M4.RY(way), M4.RX(-.6), M4.T(.004 * side, .010, .026), M4.RZ(side * beat), M4.S(side, 1, 1));
                    }
                    s = Math.Min(s * .38, LAMP * far / RADIUS);
                }
                Sparks.Put(M4.T(wx, y, wz), M4.S(s, s, s));
            }
            Sparks.Alpha = Math.Min(1, (eve - .25) * 2.5); Glow.Alpha = Sparks.Alpha * .8;
        }
    }

    // step U969: the beetle; its light is at 0, 0, 0
    public static partial class Herds
    {
        static readonly double[] FFLDARK = C(.030, .022, .018), FFLSHELL = C(.070, .046, .030), FFLNECK = C(.34, .10, .045);
        static void FireflyBeetle(Sculpt m)
        {
            Ball(m, 0, .0045, .0110, .0052, .0044, .0150, FFLDARK); Ball(m, 0, .0060, .0290, .0058, .0044, .0062, FFLNECK); Ball(m, 0, .0050, .0360, .0034, .0032, .0034, FFLDARK);
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0030 * s, .0060, .0375, .0016, .0017, .0016, C(.010, .009, .010)); m.Stick(new[] { C(.0014 * s, .0070, .0390), C(.0060 * s, .0110, .0470), C(.0110 * s, .0100, .0540) }, new[] { .0007, .0006, .0004 }, FFLDARK, t => 1, 4);
                // a wing case, held up and out of the way
                m.Stick(new[] { C(.0030 * s, .0090, .0260), C(.0110 * s, .0170, .0200), C(.0180 * s, .0210, .0100), C(.0210 * s, .0215, .0010) }, new[] { .0022, .0042, .0040, .0014 }, FFLSHELL, t => .85 + .5 * t, 6);
                for (int k = 0; k < 3; k++) m.Stick(new[] { C(.0030 * s, .0020, .0270 - .008 * k), C(.0090 * s, -.0040, .0290 - .011 * k), C(.0100 * s, -.0120, .0260 - .014 * k) }, new[] { .0008, .0007, .0004 }, FFLDARK, t => 1, 4);
            }
        }
        // the right hind wing, seen from above and below
        static void FireflyWing(Sculpt m)
        {
            double[][] rim = { C(0, 0, .002), C(.018, 0, .006), C(.036, 0, .003), C(.040, 0, -.004), C(.030, 0, -.012), C(.012, 0, -.011), C(0, 0, -.004) };
            foreach (int side in new[] { 1, -1 }) { int from = m.Count; foreach (var p in rim) m.Corner(C(p[0], .0003 * side, p[2]), C(0, side, 0), C(.30, .27, .22), 1 - 6 * Math.Abs(p[2])); for (int k = 1; k + 1 < rim.Length; k++) m.Face(from, from + k, from + k + 1); }
        }
    }
}
