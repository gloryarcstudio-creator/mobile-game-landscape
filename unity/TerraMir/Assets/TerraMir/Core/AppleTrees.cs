// The apple trees (step U654), the prototype's updateApples, appFolk and updateAppleWork: a tree of the decorations wears its crown and ten pairs of
// apples, green at first and red from the middle of the summer (seasonPos() .48 to .64 of it). Late in the summer (from .6) a resident with nothing to do
// (Core/Folk, one at a time, 12..18 s) climbs a ladder and picks them into a basket at its side, which fills in 12 s; a tree loses the first half of its
// apples after 12 s of picking, the rest after 24, and is left alone then. They grow again when the next summer begins (under .5). The first picking goes
// in the chronicle, with a message. On the page residents look for a ripe tree only in autumn, though they may pick late in the summer: the game has no
// autumn, so here they look for it late in the summer. Its blossom and the windfall are of the other seasons.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class AppleTrees : ResidentScene
    {
        public const int T_APPLE = 56, MANY = 256, PICKERS = 12;
        const double MID = .86, LADEN = .8;            // the middle of the crown; how large the apples are in the summer
        static readonly double[] GREEN = Evening.Lin(0x9cc94a), RED = Evening.Lin(0xd23a2a);
        protected override string Hook => "apple56";
        public readonly Dictionary<int, double> Picked = new Dictionary<int, double>();   // appPick: how much of each tree has been picked, 0..1
        public double Till;                            // appT
        public int Baskets;                            // appleN
        public readonly Part Crown, First, Rest, Ladder, Basket, Apples;
        int seen = -1;

        public AppleTrees(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 56) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; folk.AppleFolk = Pick; folk.AppleRipe = c => Late && Of(c) < 1;
            Crown = NewPart("rs_app_crown", MANY, true); First = NewTinted("rs_app_fruit_a", MANY, true); Rest = NewTinted("rs_app_fruit_b", MANY, true);
            Ladder = NewPart("rs_app_ladder", PICKERS, true); Basket = NewPart("rs_app_basket", PICKERS, true); Apples = NewPart("rs_app_apples", PICKERS, true);
        }

        public bool Late => Summer > .6;               // lateSummer341
        double Of(int c) => Picked.TryGetValue(c, out double v) ? v : 0;

        // the apples' colour
        public double[] Ripe()
        {
            double k = Math.Max(0, Math.Min(1, (Summer - .48) / .16)); var a = new double[3];
            for (int i = 0; i < 3; i++) a[i] = GREEN[i] + (RED[i] - GREEN[i]) * k;
            return a;
        }

        public void Pick(Folk.Person f, double dt, double t)   // appFolk
        {
            int c = f.RestC; if (!Late && f.Wait > .6) f.Wait = .6;
            f.Pk = Math.Min(1, f.Pk + dt / 12); double v = Math.Min(1, Of(c) + dt / 24); Picked[c] = v;
            f.RotX = Reduced ? 0 : -.08 + Math.Sin(t * 2.2 + f.Ph) * .08;
            if (v >= 1 && f.Wait > 1.5) f.Wait = 1.5;
            if (f.Wait < 1.2 && !f.AppDone) { f.AppDone = true; Baskets++; Tell("apple1", "Жители собирают яблоки с лестницы"); }
        }

        double[] Stand(int c)   // decW55: a decoration's place and turn
        {
            double x = c % land.W + .5, z = c / land.W + .5; return M4.Mul(M4.T(x + TerraMath.Wdx(x, z), land.CurY[c], z + TerraMath.Wdz(x, z)), M4.RY(folk.DecRot(c)));
        }

        public override void Update(double dt, double t)
        {
            if ((Till -= dt) <= 0 || seen != land.ObjVersion)   // four times a second, and at once when a tree has come or gone
            {
                Till = .25; seen = land.ObjVersion; if (Summer < .5 && Picked.Count > 0) Picked.Clear();
                Crown.N = First.N = Rest.N = 0; double[] red = Ripe(), large = M4.Mul(M4.T(0, MID * (1 - LADEN), 0), M4.S(LADEN, LADEN, LADEN));
                foreach (int c in folk.CellsOf(T_APPLE))
                {
                    if (lands.Hidden(c)) continue; double[] at = Stand(c), fruit = land.ArtRevision >= 455 ? at : M4.Mul(at, large); double v = Of(c);
                    if (land.ArtRevision < 455) Crown.Add(at); if (v < .5) First.Add(fruit, red); if (v < 1) Rest.Add(fruit, red);
                }
            }
            Ladder.N = Basket.N = Apples.N = 0;
            foreach (var f in folk.People)
            {
                if (!f.Rest || !f.App || f.RestC < 0) continue;
                var side = M4.Mul(Body(f, false), M4.T(.15, .2, .02)); double q = Math.Max(.001, f.Pk);
                Ladder.Add(Stand(f.RestC)); Basket.Add(side); Apples.Put(side, M4.S(q, q, q));
            }
        }
    }
}
