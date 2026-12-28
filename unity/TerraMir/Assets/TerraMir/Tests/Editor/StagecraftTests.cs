using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1038: the village stage and the giant strides (Core/Stagecraft), the rowan and the apple tree (Core/Fruitwood)
    public class StagecraftTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max();
            public IEnumerable<int> In(double x0, double x1, double y0, double y1, double z0, double z1) => Enumerable.Range(0, P.Count / 3).Where(k => P[k * 3] >= x0 && P[k * 3] <= x1 && P[k * 3 + 1] >= y0 && P[k * 3 + 1] <= y1 && P[k * 3 + 2] >= z0 && P[k * 3 + 2] <= z1);
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_52", 8000)] [TestCase("dec_56", 6500)] [TestCase("dec_85", 16200)] [TestCase("bare_85", 16200)] [TestCase("dec_87", 9000)] [TestCase("bare_87", 7000)] [TestCase("stridecap", 1800)] [TestCase("striderope", 700)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(1, most));
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        // what Core/Boughs needs of the page's trees stays, and only that: the trunk and the balls of leaves
        [TestCase("dec_52", 5, true)] [TestCase("dec_56", 6, false)]
        public void TheCrownStandsOnItsTrunk(string type, int balls, bool rowan)
        {
            var b = ALL.First(q => q.Type == type); var s = Of(type); var stay = new HashSet<int>(s.Rest); var parts = Sculpt.Split(b.Pos, b.Col); var kept = parts.Where(q => q.At.All(stay.Contains)).ToList(); Assert.AreEqual(balls + 1, kept.Count); Assert.AreEqual(s.Rest.Count, kept.Sum(q => q.At.Count)); Assert.IsTrue(kept[0].Lo[1] < .02 && Boughs.Stem(kept[0], kept[1]), "the trunk");
            var own = Fruitwood.Crown(rowan); var trees = Boughs.Of(kept.Skip(1).ToList()); Assert.AreEqual(own.Count, trees.Count); for (int k = 0; k < own.Count; k++) for (int i = 0; i < 3; i++) { Assert.AreEqual(trees[k].Mid(i), own[k].Mid(i), .003, "ball " + k); Assert.AreEqual(trees[k].Half(i), own[k].Half(i), .016, "ball " + k); }
            if (!rowan) Assert.AreEqual(Fruitwood.STILL, parts.Take(5 + balls).Sum(q => q.At.Count), "the apples come after the crown"); if (!rowan) Assert.IsTrue(parts.Take(5 + balls).SelectMany(q => q.At).All(k => k < Fruitwood.STILL));
        }

        [Test]
        public void TheFruitHangsWhereTheLeavesEnd()
        {
            foreach (bool rowan in new[] { true, false })
            {
                var crown = Fruitwood.Crown(rowan); int n = rowan ? Fruitwood.BUNCHES : 2 * Fruitwood.APPLES; var at = Enumerable.Range(0, n).Select(k => rowan ? Fruitwood.Bunch(k) : Fruitwood.Apple(k % 2, k / 2)).ToList();
                foreach (var p in at) { double r = Math.Sqrt(p[0] * p[0] + p[2] * p[2]); Assert.That(r, Is.InRange(.12, rowan ? .42 : .47), "at the edge"); Assert.That(p[1], Is.InRange(.68, 1.12)); }
                for (int a = 0; a < n; a++) for (int b = 0; b < a; b++) Assert.Greater(Math.Sqrt(Enumerable.Range(0, 3).Sum(i => Math.Pow(at[a][i] - at[b][i], 2))), .05, "apart");
                for (int q = 0; q < 4; q++) Assert.Greater(at.Count(p => Math.Cos(q * Math.PI / 2) * p[0] + Math.Sin(q * Math.PI / 2) * p[2] > .05), 1, "on every side");
                Assert.Greater(Boughs.Rim(crown, new[] { 0, .85, 0 }, new double[] { 1, 0, 0 }), .2); Assert.AreEqual(0, Boughs.Rim(crown, new[] { 0, 3.0, 0 }, new double[] { 1, 0, 0 }), "over the tree there is nothing");
            }
        }

        [Test]
        public void TheAppleTreeWearsItsOwnCrownOnlyOnThePage()
        {
            foreach (int art in new[] { 0, 455 })
            {
                var rig = new SceneRig(); var land = rig.land; land.ArtRevision = art; int c = Enumerable.Range(0, land.N).First(k => land.Heights[k] >= 2 && land.Obj[k] == 0 && !rig.lands.Hidden(k)); land.Obj[c] = AppleTrees.T_APPLE; land.ObjVersion++; var apples = new AppleTrees(land, rig.lands, rig.sites, rig.folk); apples.Update(.3, 1);
                Assert.AreEqual(art == 0 ? 1 : 0, apples.Crown.N); Assert.AreEqual(1, apples.First.N); Assert.AreEqual(1, apples.Rest.N); var at = apples.First.M; Assert.AreEqual(art == 0 ? .8 : 1, Math.Sqrt(Math.Pow(at[0][0], 2) + Math.Pow(at[0][1], 2) + Math.Pow(at[0][2], 2)), 1e-9, "as large as they are made");
            }
        }

        [Test]
        public void TheStageIsWhereThePlayerSitsAndTheCandlesStand()
        {
            var s = Of("bare_85"); double Top(double x0, double x1, double z0, double z1, double under) => s.In(x0, x1, 0, under, z0, z1).Max(k => s.P[k * 3 + 1]);
            Assert.AreEqual(Stagecraft.DECK, Top(-.42, .42, -.47, -.45, .1105), .0015, "the boards"); Assert.AreEqual(Stagecraft.SEAT, Top(-.07, .07, Stagecraft.SEAT_Z - .07, Stagecraft.SEAT_Z + .07, .40), .002, "the stool"); Assert.AreEqual(.0126, Top(-.10, .10, .20, .34, .20), .002, "the dance floor");
            // between the player and those who watch nothing stands, only the shells with their candles
            Assert.AreEqual(0, s.In(-.30, .30, .16, .74, -.18, .60).Count()); Assert.AreEqual(0, s.In(-.40, .40, .02, .90, .12, .60).Count(), "nor on the dance floor"); Assert.Greater(s.In(-.43, .43, .70, .86, -.43, -.40).Count(), 100, "the valance");
        }

        [Test]
        public void TheRopesHangFromTheHooks()
        {
            var cap = Of("stridecap"); for (int k = 0; k < 4; k++) { double x = Stagecraft.HOOK * Math.Sin(k * Math.PI / 2), z = Stagecraft.HOOK * Math.Cos(k * Math.PI / 2); Assert.Greater(cap.In(x - .013, x + .013, Stagecraft.HOOK_Y - .013, Stagecraft.HOOK_Y + .013, z - .013, z + .013).Count(), 20, "a hook where Core/Strides ties a rope"); }
            var rope = Of("striderope"); Assert.AreEqual(0, rope.Low(1), .005); Assert.That(rope.High(1), Is.InRange(1, 1.03)); Assert.That(rope.High(0), Is.InRange(Stagecraft.GRASP * Stiltwalk.SIZE + .008, Stagecraft.GRASP * Stiltwalk.SIZE + .020), "the handle is a little longer than the hands need"); Assert.AreEqual(Stagecraft.POLE - .024, Of("bare_87").High(1), .01, "the cap covers the end of the pole");
            var pole = Of("bare_87"); foreach (int k in Enumerable.Range(0, pole.P.Count / 3)) if (pole.P[k * 3 + 1] > .1) Assert.Less(Math.Sqrt(Math.Pow(pole.P[k * 3], 2) + Math.Pow(pole.P[k * 3 + 2], 2)), .058, "thin, for the ropes hang .16 from it");
        }

        [Test]
        public void TheChildrenHoldTheHandle()
        {
            var h = new Kids.Kid { St = "play", Pk = Strides.T_GIANT }; Assert.IsTrue(Stagecraft.On(h)); h.St = "walk"; Assert.IsFalse(Stagecraft.On(h)); h.St = "play"; h.Pk = Strides.T_STILTS; Assert.IsFalse(Stagecraft.On(h));
            for (int k = 0; k < 2; k++) { var at = Stagecraft.Hand(k); double sx = k == 1 ? -Grips.ARM_X : Grips.ARM_X; Assert.Less(Math.Sqrt(Math.Pow(at.X - sx, 2) + Math.Pow(at.Y - Grips.ARM_Y, 2) + at.Z * at.Z), Grips.REACH, "within reach"); Assert.Greater(at.Z, .08, "before the face"); }
            Assert.Less(Stagecraft.Hand(1).X, Stagecraft.Hand(0).X, "the right hand is at -x"); Assert.AreEqual(2 * Stagecraft.GRASP, Stagecraft.Hand(0).X - Stagecraft.Hand(1).X, 1e-9);
        }
    }
}
