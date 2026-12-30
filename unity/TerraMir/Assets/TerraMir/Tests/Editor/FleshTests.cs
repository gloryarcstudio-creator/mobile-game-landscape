using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1152: a horse is one skin from its back to its knees, without a hole, and stands on four hooves
    public class FleshTests
    {
        sealed class Body
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public int Count => P.Count / 3;
            public Body(string type) { Assert.IsTrue(Herds.Shape(type, P, N, C, T), type); }
            // the pieces it is made of: for every corner the number of its piece
            public int[] Pieces()
            {
                var of = Enumerable.Range(0, Count).ToArray(); int Root(int k) { while (of[k] != k) k = of[k] = of[of[k]]; return k; } for (int t = 0; t < T.Count; t += 3) { of[Root(T[t])] = Root(T[t + 1]); of[Root(T[t + 1])] = Root(T[t + 2]); } return Enumerable.Range(0, Count).Select(Root).ToArray();
            }
            // the edges with a triangle on one side only
            public List<int> Open(int[] of, int piece)
            {
                var all = new HashSet<(int, int)>(); for (int t = 0; t < T.Count; t += 3) if (of[T[t]] == piece) for (int k = 0; k < 3; k++) all.Add((T[t + k], T[t + (k + 1) % 3])); return all.Where(e => !all.Contains((e.Item2, e.Item1))).Select(e => e.Item1).ToList();
            }
        }

        [TestCase("rs_hrs_body")] [TestCase("own_stb_body")]
        public void TheLegsGrowOutOfTheBody(string type)
        {
            var b = new Body(type); var of = b.Pieces(); int back = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 2] > -.05 && b.P[k * 3 + 2] < .05).OrderByDescending(k => b.P[k * 3 + 1]).First(); var skin = Enumerable.Range(0, b.Count).Where(k => of[k] == of[back]).ToList();
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Assert.IsTrue(skin.Any(k => b.P[k * 3 + 1] < .215 && b.P[k * 3] * x > .03 && b.P[k * 3 + 2] * z > .10), type + ": the leg at " + x + " " + z + " is a part of its own");
            foreach (int k in b.Open(of, of[back])) Assert.Less(b.P[k * 3 + 1], .215, type + ": a hole in the hide");      // it is open where the finer skin of the shanks goes on
            foreach (int k in skin) Assert.IsTrue(skin.Count > 900 && Math.Abs(b.P[k * 3]) < .105, type);
        }

        [TestCase("rs_hrs_body")] [TestCase("own_stb_body")] [TestCase("own_crt_horse")]
        public void ItStandsOnFourHooves(string type)
        {
            var b = new Body(type); Assert.AreEqual(0, Enumerable.Range(0, b.Count).Min(k => b.P[k * 3 + 1]), 1e-6); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 })
            {
                var sole = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 1] < 1e-6 && b.P[k * 3] * x > 0 && b.P[k * 3 + 2] * z > 0).ToList(); Assert.Greater(sole.Count, 8, type); Assert.AreEqual(Herds.FEET_X, Math.Abs(sole.Average(k => b.P[k * 3])), .004, type); Assert.AreEqual(Herds.FEET_Z, Math.Abs(sole.Average(k => b.P[k * 3 + 2])), .018, type);
            }
        }

        // Step U1153: cattle and deer. low: where the finer skin of the shanks goes on; x, z: the middle of a foot
        [TestCase("cow", .166, .0700, .1370, .1230)] [TestCase("clf_body", .144, .0500, .0955, .0855)] [TestCase("deer", .226, .0500, .1255, .1145)] [TestCase("der_body", .240, .0450, .1655, .1545)] [TestCase("rs_elk_body", .272, .0580, .1660, .1540)]
        public void CattleAndDeerAreOneSkinOnClovenHooves(string type, double low, double x, double before, double behind)
        {
            var b = new Body(type); var of = b.Pieces(); int back = Enumerable.Range(0, b.Count).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().Key; var skin = Enumerable.Range(0, b.Count).Where(k => of[k] == of[back]).ToList(); Assert.Greater(skin.Count, 700, type);
            foreach (int k in b.Open(of, of[back])) Assert.IsTrue(b.P[k * 3 + 1] < low || b.P[k * 3 + 2] > .09 && b.P[k * 3 + 1] > .15, type + ": a hole in the hide at " + b.P[k * 3] + " " + b.P[k * 3 + 1] + " " + b.P[k * 3 + 2]);      // or where the finer skin of the head begins
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 })
            {
                double z = e > 0 ? before : -behind; Assert.IsTrue(skin.Any(k => b.P[k * 3 + 1] < low && Math.Abs(b.P[k * 3] - x * s) < .03 && b.P[k * 3 + 2] * e > .06), type + ": a leg of its own"); var sole = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 1] < 1e-6 && b.P[k * 3] * s > 0 && b.P[k * 3 + 2] * e > 0).ToList(); Assert.AreEqual(4, sole.Select(k => of[k]).Distinct().Count(), type + ": two claws, each with its wall and its sole");
                Assert.AreEqual(x, Math.Abs(sole.Average(k => b.P[k * 3])), .003, type); Assert.AreEqual(z, sole.Average(k => b.P[k * 3 + 2]), .008, type); foreach (int k in sole) Assert.Less(Math.Abs(b.P[k * 3 + 2] - z), .045, type);
            }
        }

        [TestCase("rs_hrs_head", .075, -9)] [TestCase("own_stb_head", .075, -9)] [TestCase("der_head", .185, -9)] [TestCase("rs_elk_head", -9, .080)]
        public void TheHeadIsOneSkinAndTheSameOnBothSides(string type, double neck, double nape)
        {
            var b = new Body(type); var of = b.Pieces(); var skin = Enumerable.Range(0, b.Count).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().ToList(); foreach (int k in b.Open(of, of[skin[0]])) Assert.IsTrue(b.P[k * 3 + 1] < neck || b.P[k * 3 + 2] < nape, type + ": a hole in the face");
            double left = skin.Where(k => b.P[k * 3 + 1] > .08).Min(k => b.P[k * 3]), right = skin.Where(k => b.P[k * 3 + 1] > .08).Max(k => b.P[k * 3]); Assert.AreEqual(-left, right, .003, type); Assert.That(right, Is.InRange(.030, .055), type);
        }
    }
}
