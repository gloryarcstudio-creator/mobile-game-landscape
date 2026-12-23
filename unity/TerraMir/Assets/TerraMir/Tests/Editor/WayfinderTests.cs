// How the residents go (step U686): straight over open ground, round what stands in the way, along the roads; and as on the page without Strides.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class WayfinderTests
    {
        // a level meadow of 16 by 12 cells round cell 0,0 = (i0, j0), made in the rig's land
        const int W = 16, H = 12;
        static LandShape land; static Lands lands; static Folk folk; static int i0, j0;
        static int C(int i, int j) => land.Idx(i0 + i, j0 + j);
        static double X(int c) => c % land.W + .5; static double Z(int c) => c / land.W + .5;

        [SetUp]
        public void Meadow()
        {
            var rig = new SceneRig(); land = rig.land; lands = rig.lands; folk = rig.folk; i0 = j0 = -1; for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; lands.Found = lands.FoundC = lands.FoundD = true;
            for (int j = 1; j < land.H - H - 1 && i0 < 0; j++) for (int i = 1; i < land.W - W - 1 && i0 < 0; i++)
            {
                bool ok = true;
                for (int b = -1; b <= H && ok; b++) for (int a = -1; a <= W && ok; a++) { int c = land.Idx(i + a, j + b); ok = land.Bld[c] == 0 && !lands.Hidden(c) && !land.NeighbourAt(c) && land.BridgeAt[c] == 0 && land.BridgeEnd[c] == 0 && land.StairCell[c] == 0; }
                if (ok) { i0 = i; j0 = j; }
            }
            Assert.Greater(i0, 0, "no place for the meadow");
            for (int b = -1; b <= H; b++) for (int a = -1; a <= W; a++) { int c = C(a, b); land.Heights[c] = a < 0 || b < 0 || a == W || b == H ? 9 : 4; land.Obj[c] = 0; land.Path[c] = 0; }
        }

        List<int> Way(int s, int goal) => folk.BfsPath(s, x => x == goal);

        [Test]
        public void StraightOverTheMeadow()
        {
            var st = new Wayfinder(land, lands); int s = C(1, 1), g = C(12, 8); var p = Way(s, g); Assert.AreEqual(18, p.Count);
            CollectionAssert.AreEqual(new[] { C(2, 1) }, st.Pull(X(s), Z(s), s, Way(s, C(2, 1)))); Assert.IsEmpty(st.Pull(X(s), Z(s), s, Way(s, s)));
            var way = st.Pull(X(s), Z(s), s, p); Assert.AreEqual(g, way.Last()); Assert.LessOrEqual(way.Count, 2, "at most fourteen cells in one stride");
            double l = 0, x = X(s), z = Z(s); foreach (int c in way) { l += TerraMath.JsHypot(X(c) - x, Z(c) - z); x = X(c); z = Z(c); } Assert.Less(l, 15.6);
        }

        [Test]
        public void RoundWhatStandsThere([Values(true, false)] bool planted)
        {
            int s = C(2, 5), g = C(10, 5), tree = C(6, 5); var st = new Wayfinder(land, lands); if (planted) st.Solid[tree] = true; else land.Obj[tree] = Flora.T_TREE;
            CollectionAssert.Contains(Way(s, g), tree, "as on the page: through it");
            folk.Ways = st; var p = Way(s, g); CollectionAssert.DoesNotContain(p, tree); Assert.AreEqual(10, p.Count);
            var way = st.Pull(X(s), Z(s), s, p); Assert.AreEqual(g, way.Last()); Assert.Less(way.Count, 6);
            double x = X(s), z = Z(s), near = 9; foreach (int c in way) { for (double t = 0; t <= 1; t += .02) near = Math.Min(near, TerraMath.JsHypot(x + (X(c) - x) * t - X(tree), z + (Z(c) - z) * t - Z(tree))); x = X(c); z = Z(c); }
            Assert.Greater(near, .75);
            CollectionAssert.AreEqual(new[] { C(3, 5), C(4, 5), C(5, 5), tree }, Way(s, tree), "to the tree itself");
            Assert.AreEqual(1, st.Pull(X(s), Z(s), s, Way(s, tree)).Count);
            for (int b = 0; b < H; b++) land.Obj[C(6, b)] = Flora.T_TREE;                       // a hedge: through it after all
            Assert.AreEqual(8, Way(s, g).Count); Assert.IsFalse(st.Clear(X(s), Z(s), s, X(g), Z(g), g));
        }

        [Test]
        public void AlongTheRoad()
        {
            for (int a = 3; a <= 9; a++) land.Path[C(a, 3)] = 1; for (int b = 3; b <= 8; b++) land.Path[C(9, b)] = 1;
            var st = new Wayfinder(land, lands); folk.Ways = st; int s = C(1, 1), g = C(9, 10); var p = Way(s, g); int on = p.Count(c => land.Path[c] != 0); Assert.Greater(on, 8);
            var way = st.Pull(X(s), Z(s), s, p); Assert.AreEqual(on, way.Count(c => land.Path[c] != 0), "every cell of the road"); Assert.Less(way.Count, p.Count);
            Assert.IsFalse(st.Clear(X(C(6, 1)), Z(C(6, 1)), C(6, 1), X(C(6, 6)), Z(C(6, 6)), C(6, 6)), "not across a road");
        }

        [Test]
        public void LedgesHousesAndTheEdge()
        {
            var st = new Wayfinder(land, lands); int s = C(2, 2), g = C(8, 2); bool Clear() => st.Clear(X(s), Z(s), s, X(g), Z(g), g);
            Assert.IsTrue(Clear()); int m = C(5, 2);
            land.Heights[m] = 6; Assert.IsFalse(Clear()); land.Heights[m] = 5; Assert.IsTrue(Clear(), "over a low step"); land.Heights[m] = 4; land.Bld[m] = 1; Assert.IsFalse(Clear()); land.Bld[m] = 0; land.StairCell[m] = 1; Assert.IsFalse(Clear()); land.StairCell[m] = 0;
            land.Heights[C(5, 1)] = 2; Assert.IsTrue(Clear(), "beside a ledge"); Assert.IsFalse(st.Clear(X(s), Z(s) - .3, s, X(g), Z(g) - .3, g), "too near to it");
            land.Heights[g] = 6; Assert.IsFalse(Clear()); land.Heights[g] = 1; Assert.IsFalse(Clear());
        }

        // where the garden plants nothing: the only way through
        [Test]
        public void NarrowPlaces()
        {
            int c = C(6, 5); bool Narrow() => HeadlandPlanting.Narrow(land, lands, c);
            Assert.IsFalse(Narrow(), "the open meadow");
            land.Bld[C(6, 4)] = 1; Assert.IsFalse(Narrow(), "along one wall"); land.Bld[C(6, 6)] = 1; Assert.IsTrue(Narrow(), "between two houses");
            land.Bld[C(6, 6)] = 0; land.Heights[C(6, 6)] = 7; Assert.IsTrue(Narrow(), "between a house and a ledge"); land.Heights[C(6, 6)] = 4;
            land.Bld[C(7, 5)] = 1; Assert.IsFalse(Narrow(), "in a corner"); land.Bld[C(5, 6)] = 1; Assert.IsTrue(Narrow(), "a bend with a house in it");
            land.Bld[C(5, 5)] = 1; Assert.IsFalse(Narrow(), "a dead end");
        }

        // straight down a slope of low steps, and up again (step U699: they gave the way up at once and stood there for ever)
        [Test]
        public void DownTheSlope()
        {
            for (int b = 0; b < H; b++) for (int a = 0; a < W; a++) land.Heights[C(a, b)] = a <= 3 ? 7 : a == 4 ? 6 : a == 5 ? 5 : 4;
            folk.Ways = new Wayfinder(land, lands); var f = folk.People[0]; f.OX = f.OZ = 0; int s = C(2, 4), g = C(10, 6); f.X = X(s); f.Z = Z(s);
            foreach (int to in new[] { g, s })
            {
                folk.Send(f, Way(folk.CellOf(f), to), "idle"); Assert.Less(f.Path.Count, 5, "a straight stretch over the steps"); f.Wait = 99;
                for (int k = 0; k < 60 && f.State == "walk"; k++) folk.Update(.1, k * .1);
                Assert.AreEqual(to, folk.CellOf(f)); Assert.AreNotEqual("walk", f.State);
            }
        }

        // one sets out over the meadow and a house is built in the way
        [Test]
        public void StopsAtWhatIsBuilt()
        {
            folk.Ways = new Wayfinder(land, lands); var f = folk.People[0]; int s = C(1, 4), g = C(12, 4); f.X = X(s); f.Z = Z(s); f.OX = f.OZ = 0; folk.Send(f, Way(s, g), "idle"); Assert.AreEqual(1, f.Path.Count);
            for (int k = 0; k < 10; k++) folk.Update(.1, k * .1); Assert.AreEqual("walk", f.State); Assert.Greater(f.X, X(s) + 2);
            for (int b = 0; b < H; b++) land.Bld[C(8, b)] = 1; double most = 0; for (int k = 10; k < 60; k++) { folk.Update(.1, k * .1); most = Math.Max(most, f.X); }
            Assert.Less(most, X(C(8, 0)) - .2);
        }
    }
}
