// A way that leads through a cell with a tree or a bush goes past the trunk and the leaves, and whoever has stopped among them steps out of them once and stands still (step U1185).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class PastPlantsTests
    {
        const double DT = 1 / 30.0, WALK = 2.2;
        static LandShape Valley(int revision = 455) { var land = new SceneRig().land; land.ArtRevision = revision; return land; }
        // a level meadow eight cells long and five wide with nothing on it: a place near its western end
        static (double x, double z) Meadow(LandShape land)
        {
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 2 || j < 3 || i > land.W - 9 || j > land.H - 4 || land.Heights[c] < 3) continue;
                for (int dj = -2; dj <= 2; dj++) for (int di = -1; di <= 6; di++) { int q = land.Idx(i + di, j + dj); land.Heights[q] = 3; land.CurY[q] = land.TgtY[q] = (float)LandShape.LevelY(3); land.Obj[q] = 0; land.Bld[q] = 0; } return (i + .5, j + .5);
            }
            Assert.Fail("no meadow"); return (0, 0);
        }
        static Folk.Person At(LandShape land, double x, double z, string state) => new Folk.Person { X = x, Z = z, Y = land.StandY(x, z), State = state };
        // how far outside the plant of the cell c they are drawn, below 0: within it
        static double Out(LandShape land, Folk.Person f, int c, bool bush) { var at = Flora.Place(land, c, 1); Folk.Drawn(f, out double x, out _, out double z); return TerraMath.JsHypot(x - at.X, z - at.Z) - (bush ? Elbows.BUSH : Elbows.TRUNK) * at.Scale; }

        // five cells along the meadow, a plant on the third: how near they come to it, how far they step aside and to which side
        static double Pass(LandShape land, double x, double z, int kind, out double most, out double side, out double end)
        {
            int c = land.Idx((int)(x + 2), (int)z); land.Obj[c] = (byte)kind; var f = At(land, x, z, "walk"); var L = new List<Folk.Person> { f }; var e = new Elbows(land); double near = 9, step = 0; most = side = 0;
            for (int k = 0; k < 4.4 / WALK / DT; k++)
            {
                double ox = f.DX, oz = f.DZ; f.X += WALK * DT; land.Around.Next(); e.Update(DT, L, q => false); near = Math.Min(near, Out(land, f, c, kind == Flora.T_BUSH)); double d = TerraMath.JsHypot(f.DX, f.DZ); if (d > most) { most = d; side = f.DZ; } step = Math.Max(step, TerraMath.JsHypot(f.DX - ox, f.DZ - oz));
            }
            Assert.LessOrEqual(step, Elbows.QUICK * DT + 1e-9, "without a jerk"); for (int k = 0; k < 240; k++) { land.Around.Next(); e.Update(DT, L, q => false); } end = TerraMath.JsHypot(f.DX, f.DZ); return near;
        }

        [Test]
        public void TheWayLeadsPastATreeAndABush([Values(Flora.T_TREE, Flora.T_BUSH)] int kind)
        {
            var land = Valley(); var (x, z) = Meadow(land); Assert.Greater(Pass(land, x, z, kind, out double most, out _, out double end), -.02, "past it"); Assert.LessOrEqual(most, Elbows.ROUNDABOUT + 1e-9); Assert.Less(end, .06, "and back behind it");
            land = Valley(0); (x, z) = Meadow(land); Assert.Less(Pass(land, x, z, kind, out most, out _, out _), -.1, "on the page through it"); Assert.AreEqual(0, most);
        }

        [Test]
        public void AHouseOnOneSideSendsThemToTheOther([Values(-1, 1)] int house)
        {
            var land = Valley(); var (x, z) = Meadow(land); for (int k = 1; k <= 3; k++) land.Bld[land.Idx((int)x + k, (int)z + house)] = 1; double near = Pass(land, x, z, Flora.T_BUSH, out _, out double side, out _); if (near > -.02) Assert.Greater(-house * side, .1, "away from the house"); Assert.Greater(near, -.25);
        }

        // on every kind of slope: a bush under a resident who stands about
        [Test]
        public void WhoStopsInABushStepsOutAndStandsStill()
        {
            var land = Valley(); int tried = 0, trembling = 0, within = 0;
            for (int c = 0; c < land.N && tried < 160; c += 3)
            {
                int i = c % land.W, j = c / land.W; if (i < 2 || j < 2 || i > land.W - 3 || j > land.H - 3 || land.Heights[c] < 3 || land.Bld[c] != 0) continue; bool slope = false; for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) slope |= land.Heights[land.Idx(i + di, j + dj)] != land.Heights[c]; if (!slope) continue;
                int was = land.Obj[c]; land.Obj[c] = Flora.T_BUSH; tried++; var f = At(land, i + .5 + (tried % 3 - 1) * .1, j + .5 + (tried % 5 - 2) * .05, "idle"); var L = new List<Folk.Person> { f }; var e = new Elbows(land); double way = 0;
                for (int k = 0; k < 120; k++) { double ox = f.DX, oz = f.DZ; land.Around.Next(); e.Update(DT, L, q => false); if (k > 80) way += TerraMath.JsHypot(f.DX - ox, f.DZ - oz); } if (way > .05) trembling++; if (Out(land, f, c, true) < -.06) within++; land.Obj[c] = (byte)was;
            }
            Assert.Greater(tried, 60); Assert.LessOrEqual(trembling, tried / 50, "they stand still"); Assert.Less(within, tried / 4, "and outside of it, if the ground lets them");
        }
    }
}
