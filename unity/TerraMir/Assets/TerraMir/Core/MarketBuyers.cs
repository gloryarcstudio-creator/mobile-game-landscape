// The buyers on a market day (step U611), the prototype's seekBzr and its place at the stall: while the stalls of the market day (step U548) stand, from
// the second to the 92nd second, not in the late evening (eve over .6), an idle resident who would wander goes, three times in ten, to a free cell next
// to a stall within 24 steps, six at a time at most, turns to the goods and looks at them for 6..12 s. Looks only: nothing is bought or saved.
using System;

namespace TerraMir.Core
{
    public sealed class MarketBuyers : OutingScene
    {
        public const int MANY = 6;
        protected override string Hook => "bzr327";
        readonly MarketDay day;

        public MarketBuyers(LandShape land, Lands lands, Construction sites, Folk folk, MarketDay day, int seed = 3270) : base(land, lands, sites, folk, seed) { this.day = day; day.Buying = () => Goers.Exists(g => g.There); }

        int Stall(int c)   // bzrRing: the stall's cell next to c, -1: none
        {
            if (c < 0 || !day.On) return -1; int i = c % land.W, j = c / land.W;
            foreach (int q in day.C) if (q >= 0 && q != c && Math.Abs(q % land.W - i) + Math.Abs(q / land.W - j) == 1) return q;
            return -1;
        }
        public int StallOf(Folk.Person f) { var g = Of(f); return g == null || !g.There ? -1 : Array.IndexOf(day.C, Stall(g.C)); }   // step U645
        bool Place(int c) => Stall(c) >= 0 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.Heights[c] >= 2 && Empty(c) && Array.IndexOf(day.C, c) < 0;

        public override bool Wander(Folk.Person f)   // seekBzr
        {
            if (!day.On || day.T < 2 || day.T > MarketDay.LEN - 8 || EveNow > .6 || Rand() >= .3 || Goers.FindAll(g => Stall(g.C) >= 0).Count >= MANY) return false;
            var way = folk.BfsPath(folk.CellOf(f), Place, folk.Steps(24)); if (way == null || way.Count > 24) return false;
            SetOut(new Goer(), f, way); return true;
        }

        protected override bool Settle(Goer g)
        {
            int q = Stall(g.C); if (q < 0 || land.Obj[g.C] != 0) return false; var f = g.F;
            f.X = g.C % land.W + .5 + (Rand() - .5) * .24; f.Z = g.C / land.W + .5 + (Rand() - .5) * .24; f.Rot = Math.Atan2(q % land.W + .5 - f.X, q / land.W + .5 - f.Z); f.SitY = 0; g.Stay = 6 + Rand() * 6; return true;
        }

        public override void Update(double dt, double t) { Keep(dt, true); St = Goers.Count > 0 ? "on" : "off"; }
    }
}
