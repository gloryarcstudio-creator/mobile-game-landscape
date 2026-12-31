// Step U918: the ground under a decoration is as high as its cell, however near a bank it stands; without the scene it is the page's ground.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class PadsTests
    {
        const int I = 17, J = 13;
        // a bank beside the cell: the row before it one or two levels higher
        static LandShape Land(int higher, params (int i, int j)[] beds)
        {
            var land = new SceneRig().land; int level = land.Heights[land.Idx(I, J)]; for (int j = J - 3; j <= J + 3; j++) for (int i = I - 3; i <= I + 3; i++) { int c = land.Idx(i, j); land.Obj[c] = 0; land.Bld[c] = 0; land.Heights[c] = (byte)(level + (j < J ? higher : 0)); land.CurY[c] = land.TgtY[c] = (float)LandShape.LevelY(land.Heights[c]); }
            foreach (var (i, j) in beds) land.Obj[land.Idx(i, j)] = Kerbs.BED; land.Pads = new Pads(land); return land;
        }

        [Test]
        public void TheGroundUnderADecorationIsLevel([Values(1, 2)] int higher)
        {
            var land = Land(higher, (I, J)); double flat = land.CurY[land.Idx(I, J)], worst = 0; for (double a = -.36; a <= .36; a += .06) worst = Math.Max(worst, land.SampleY(I + .5 + a, J + .15) - flat); Assert.Greater(worst, .05 * higher, "the bank comes into the cell");
            Assert.IsTrue(land.Pads.Look()); Assert.AreEqual(1, land.Pads.Changed.Count); Assert.AreEqual(land.Idx(I, J), land.Pads.Changed[0]); Assert.IsFalse(land.Pads.Look(), "once");
            for (double b = -.36; b <= .361; b += .06) for (double a = -.36; a <= .361; a += .06) { double y = land.SampleY(I + .5 + a, J + .5 + b, out double layer); Assert.AreEqual(flat, y, 1e-5); Assert.AreEqual(flat / LandShape.STEP, layer, 1e-5); }
        }

        [Test]
        public void AtTheEdgeOfTheCellItIsTheOldGround()
        {
            var land = Land(1, (I, J)); double Was(double x, double z) { var pads = land.Pads; land.Pads = null; double y = land.SampleY(x, z); land.Pads = pads; return y; }
            land.Pads.Look(); foreach (double t in new[] { .0, .2, .5, .8, .9999 }) foreach (var (x, z) in new[] { (I + t, J + 1e-7), (I + t, J + 1 - 1e-7), (I + 1e-7, J + t), (I + 1 - 1e-7, J + t) }) Assert.AreEqual(Was(x, z), land.SampleY(x, z), 1e-4);
            Assert.AreEqual(Was(I + 1.3, J + .2), land.SampleY(I + 1.3, J + .2), "the cell beside it"); double last = land.SampleY(I + .5, J + 1e-7); for (double b = 0; b < 1; b += .01) { double y = land.SampleY(I + .5, J + b + 1e-7); Assert.Less(Math.Abs(y - last), .12, "a bank, not a wall"); last = y; }
        }

        [Test]
        public void NeighboursShareTheirGround()
        {
            var land = Land(1, (I, J), (I + 1, J)); land.Pads.Look(); Assert.AreEqual(2, land.Pads.Changed.Count); double flat = land.CurY[land.Idx(I, J)]; for (double x = I + .2; x < I + 1.8; x += .05) Assert.AreEqual(flat, land.SampleY(x, J + .16), 1e-5);
            // no jump anywhere on the line between three that meet at a corner
            land = Land(2, (I, J), (I + 1, J), (I, J + 1)); land.Pads.Look(); for (double t = .02; t < 1; t += .04) { Assert.AreEqual(land.SampleY(I + 1 - 1e-7, J + t), land.SampleY(I + 1 + 1e-7, J + t), 1e-4); Assert.AreEqual(land.SampleY(I + t, J + 1 - 1e-7), land.SampleY(I + t, J + 1 + 1e-7), 1e-4); }
        }

        // a gazebo is as wide as its cell
        [Test]
        public void UnderABroadOneItIsLevelToTheEdge([Values(1, 2)] int higher, [Values(81, 59, 72, 78)] int what)      // the last three: step U1147
        {
            var land = Land(higher, (I, J)); land.Obj[land.Idx(I, J)] = (byte)what; double flat = land.CurY[land.Idx(I, J)]; var was = new double[8]; for (int k = 0; k < 8; k++) was[k] = land.SampleY(I + .5, J - k / 14.0); land.Pads.Look();
            for (double t = 0; t < 1; t += .05) foreach (var (x, z) in new[] { (I + t, J + 1e-7), (I + t, J + 1 - 1e-7), (I + 1e-7, J + t), (I + 1 - 1e-7, J + t), (I + t, J - 1e-7), (I - 1e-7, J + t) }) Assert.AreEqual(flat, land.SampleY(x, z), 1e-4, x + ", " + z);
            for (int k = 3; k < 8; k++) Assert.AreEqual(was[k], land.SampleY(I + .5, J - k / 14.0), 1e-9, "the row behind keeps its ground"); Assert.Less(was[0], was[2]); Assert.Less(flat, was[0]);
            land.Bld[land.Idx(I, J - 1)] = 1; Assert.AreEqual(was[1], land.SampleY(I + .5, J - 1 / 14.0), 1e-9, "nothing is dug away under a house");
        }

        // step U954: the paving of the observatory (1.23 wide) stands on the hill all round, and the monuments of the beach leave the shore as it is
        [Test]
        public void TheHillReachesAsFarAsThePavingOfItsMonument()
        {
            var land = LandShape.FromWorld(UnityEngine.JsonUtility.FromJson<WorldData>(UnityEngine.Resources.Load<UnityEngine.TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455; var w = Array.Find(IslandCampaign.Wonders, x => x.X == 60 && x.Z == 9); Assert.IsNotNull(w); double flat = land.CurY[land.Idx(60, 9)]; double Off(double far, int k) => Math.Abs(land.SampleY(60.5 + Math.Cos(k * .2618) * far, 9.5 + Math.Sin(k * .2618) * far) - flat);
            double worst = 0; for (int k = 0; k < 24; k++) worst = Math.Max(worst, Off(1.23, k)); Assert.Greater(worst, .3, "it hung over the brow"); var was = new double[land.N]; for (int c = 0; c < land.N; c++) was[c] = land.SampleY(c % land.W + .1, c / land.W + .9);
            land.Pads = new Pads(land); Assert.IsTrue(land.Pads.Look()); for (int k = 0; k < 24; k++) for (double far = 0; far < 1.25; far += .1) Assert.Less(Off(far, k), 1e-4); Assert.IsFalse(land.Pads.Look());
            for (int c = 0; c < land.N; c++) if (Math.Abs(c % land.W - 60) > 2 || Math.Abs(c / land.W - 9) > 2) if (!land.Pads[c] && land.Obj[c] < 10) Assert.AreEqual(was[c], land.SampleY(c % land.W + .1, c / land.W + .9), .7, "far from the hill, cell " + c);
            for (int k = 0; k < 24; k++) { double last = Off(1.2, k); for (double far = 1.2; far < 2.4; far += .02) { double now = Off(far, k); Assert.Less(Math.Abs(now - last), .30, "a wall, but no cut in it"); last = now; } }
        }

        [Test]
        public void ItGoesWithTheDecoration()
        {
            var land = Land(1, (I, J)); double was = land.SampleY(I + .5, J + .15); land.Pads.Look(); Assert.Less(land.SampleY(I + .5, J + .15), was - .05); land.Obj[land.Idx(I, J)] = 0; land.ObjVersion++; Assert.IsTrue(land.Pads.Look()); Assert.AreEqual(was, land.SampleY(I + .5, J + .15));
            foreach (int by in new[] { 32, 33, Flora.T_TREE }) { land.Obj[land.Idx(I, J)] = (byte)by; land.ObjVersion++; Assert.IsFalse(land.Pads.Look(), "a jetty, a boat and a tree take the ground as it is"); }
        }

        // step U1197: where one looks into a room the bank does not come through its floor; afterwards all is as before
        [Test]
        public void TheBankIsDugAwayUnderARoomThatIsLookedInto()
        {
            var land = Land(2); double flat = land.CurY[land.Idx(I, J)]; var spots = new System.Collections.Generic.List<(double x, double z, double y)>(); for (double x = I - 2; x < I + 3; x += .07) for (double z = J - 2; z < J + 3; z += .07) spots.Add((x, z, land.SampleY(x, z)));
            foreach (double turn in new[] { 0, .6 })
            {
                var room = new Pads.Cellar { X = I + .5, Z = J + .4, Cos = Math.Cos(turn), Sin = Math.Sin(turn), A = .55, B = .42, Y = flat + .10 }; Assert.IsTrue(land.Pads.Dig(room)); CollectionAssert.Contains(land.Pads.Changed, land.Idx(I, J)); Assert.IsFalse(land.Pads.Dig(room), "once"); int within = 0, dug = 0;
                foreach (var (x, z, y) in spots) { double now = land.SampleY(x, z); if (room.Holds(x, z, 0)) { within++; if (now < y - 1e-6) dug++; Assert.LessOrEqual(now, room.Y - Pads.UNDER + 1e-9); } if (!room.Holds(x, z, Pads.WIDER + .01)) Assert.AreEqual(y, now, 1e-9, "only under the room"); Assert.LessOrEqual(now, y + 1e-9); }
                Assert.Greater(within, 100); Assert.Greater(dug, 10); Assert.IsTrue(land.Pads.Fill(room)); Assert.IsFalse(land.Pads.Fill(room)); foreach (var (x, z, y) in spots) Assert.AreEqual(y, land.SampleY(x, z), 1e-9);
                Assert.IsTrue(room.Keeps(room.X + .2, room.Y, room.Z)); Assert.IsFalse(room.Keeps(room.X + .2, room.Y + 3, room.Z), "a bird high over the house"); Assert.IsTrue(room.Keeps(room.X + .7, room.Y + 1.2, room.Z), "a gull before the room"); Assert.IsFalse(room.Keeps(room.X + .9, room.Y, room.Z));
            }
            Assert.IsFalse(land.Pads.Dig(new Pads.Cellar { X = I + .5, Z = J + 2.4, A = .5, B = .4, Y = flat + .10 }), "level ground stays as it is");
        }
    }
}
