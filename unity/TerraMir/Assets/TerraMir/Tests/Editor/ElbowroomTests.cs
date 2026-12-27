using NUnit.Framework;
using System;
using System.Linq;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U970: trees, bushes and stones beside a building leave room for its walls
    public class ElbowroomTests
    {
        LandShape land; int i, j;

        // the middle of five by five cells of even, empty land
        [SetUp]
        public void SetUp()
        {
            land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); var ring = Enumerable.Range(0, 25).Select(k => (a: k % 5 - 2, b: k / 5 - 2)).ToArray();
            int c = Enumerable.Range(0, land.N).First(q => ring.All(r => land.Inb(q % land.W + r.a, q / land.W + r.b) && Free(q, land.Idx(q % land.W + r.a, q / land.W + r.b)))); i = c % land.W; j = c / land.W; land.Roomy = true;
        }
        bool Free(int q, int c) => land.Heights[c] >= 2 && Math.Abs(land.Lvl(c) - land.Lvl(q)) < .01 && land.Bld[c] == 0 && !land.NeighbourAt(c) && land.Path[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && land.BridgeEnd[c] == 0;
        void Build(int a, int b) { for (int k = 0; k < 4; k++) land.Bld[land.Idx(a + k % 2, b + k / 2)] = 1; }
        double X(double chance) => land.StandX(i, j, chance) - i - .5;
        double Z(double chance) => land.StandZ(i, j, chance) - j - .5;

        [Test]
        public void InTheOpenTheyStandWhereChanceHasPutThem([NUnit.Framework.Range(0, 4)] int n)
        {
            double chance = n / 4.0; Assert.AreEqual((chance - .5) * .36, X(chance), 1e-9); Assert.AreEqual((chance - .5) * .36, Z(chance), 1e-9);
            Build(i - 2, j); land.Roomy = false; Assert.AreEqual((chance - .5) * .36, X(chance), 1e-9, "the page's world asks for no room");
        }

        [Test]
        public void BesideAWallTheyStandOnTheFarSide()
        {
            Build(i - 2, j); foreach (double chance in new[] { 0, .5, 1 }) { Assert.GreaterOrEqual(X(chance), Elbowroom.FAR - 1e-9); Assert.LessOrEqual(Math.Abs(Z(chance)), .18 + 1e-9, "along the wall they stay near the middle"); }
            Array.Clear(land.Bld, 0, land.N); Build(i, j + 1); foreach (double chance in new[] { 0, .5, 1 }) Assert.LessOrEqual(Z(chance), -Elbowroom.FAR + 1e-9);
        }

        [Test]
        public void WhereTheNextCellIsAWayTheyKeepOffIt()
        {
            Build(i - 2, j); land.Path[land.Idx(i + 1, j)] = 1; Assert.AreEqual(Elbowroom.SOME, X(0), 1e-9); Assert.AreEqual(Elbowroom.SOME, X(1), 1e-9);
            land.Path[land.Idx(i + 1, j)] = 0; land.Bld[land.Idx(i + 1, j)] = 1; Assert.AreEqual(0, X(0), 1e-9, "between two walls: in the middle"); Assert.AreEqual(0, X(1), 1e-9);
        }

        [Test]
        public void TheCornerOfABuildingCountsToo()
        {
            Build(i + 1, j + 1); foreach (double chance in new[] { 0, .5, 1 }) { Assert.LessOrEqual(X(chance), -Elbowroom.LITTLE + 1e-9); Assert.LessOrEqual(Z(chance), -Elbowroom.LITTLE + 1e-9); }
            Build(i - 2, j - 2); foreach (double chance in new[] { 0, .5, 1 }) { Assert.LessOrEqual(Math.Abs(X(chance)), Elbowroom.LITTLE + 1e-9); Assert.LessOrEqual(Math.Abs(Z(chance)), Elbowroom.LITTLE + 1e-9); }
        }

        [Test]
        public void ATreeAndTheRingRoundItStandInTheSamePlace()
        {
            int c = land.Idx(i, j); land.ArtRevision = 455; land.Obj[c] = Flora.T_TREE; Build(i - 2, j); var tree = Flora.Place(land, c, 1); var (x, z) = Flora.Foot(land, c); Assert.AreEqual(tree.X, x, 1e-9); Assert.AreEqual(tree.Z, z, 1e-9);
            double px = land.StandX(i, j, TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5)), pz = land.StandZ(i, j, TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1)); Assert.AreEqual(px + TerraMath.Wdx(px, pz), tree.X, 1e-9); Assert.GreaterOrEqual(px, i + .5 + Elbowroom.FAR - 1e-9);
        }
    }
}
