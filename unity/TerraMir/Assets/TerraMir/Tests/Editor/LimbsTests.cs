using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U738: the legs of animals are round, their hooves too, and reach into the body
    public class LimbsTests
    {
        static List<double[][]> Boxes(string type, out List<float> rest, out double low)
        {
            var m = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).FirstOrDefault(b => b.Type == type);
            Assert.IsNotNull(m, type); var all = new List<double[][]>(); rest = new List<float>(); low = double.MaxValue; for (int k = 0; k < m.N; k++) low = Math.Min(low, m.Pos[k * 3 + 1]);
            for (int k = 0; k < m.N;) { var q = new[] { new double[3], new double[3], new double[3], new double[3] }; if (Rounding.Box(m.Pos, k, q[0], q[1], q[2], q[3])) { all.Add(q); k += Rounding.CORNERS; } else { for (int i = k * 3; i < k * 3 + 9; i += 3) { rest.Add(m.Pos[i]); rest.Add(m.Pos[i + 1]); rest.Add(m.Pos[i + 2]); rest.Add(m.Pos[i]); rest.Add(m.Pos[i + 1] - .3f); rest.Add(m.Pos[i + 2]); } k += 3; } }
            return all;
        }
        static int[] Find(string type) { var all = Boxes(type, out _, out double low); return Limbs.Find(all, Rounding.Stand(all, Rounding.LIVING), low); }

        [Test]
        public void EveryAnimalHasItsLegs()
        {
            foreach (var type in new[] { "cow", "dog", "bear", "rs_bis_body", "rs_hrs_body", "rs_sh_sheep", "rs_elk_body", "boar_sow", "badger" }) { var of = Find(type); Assert.AreEqual(4, of.Where((k, i) => k == i).Count(), type); }
            Assert.AreEqual(4, Find("cow").Where((k, i) => k >= 0 && k != i).Count(), "its hooves");
        }

        [Test]
        public void AStripedLegHasItsRings()
        {
            var of = Find("zbr_leg"); Assert.AreEqual(1, of.Where((k, i) => k == i).Count()); Assert.AreEqual(3, of.Where((k, i) => k >= 0 && k != i).Count(), "two stripes and a hoof"); Assert.IsTrue(Find("dkd_leg").All(k => k < 0), "as thin as a stick");
        }

        [Test]
        public void ALegIsARoundOne()
        {
            var leg = new[] { new[] { 1, .5, 2 }, new[] { .05, 0, 0 }, new[] { 0, -.5, 0 }, new[] { 0, 0, .05 } }; var pos = new List<float>(); var nor = new List<float>(); var tri = new List<int>(); Limbs.Leg(leg, pos, nor, tri);
            for (int k = 0; k < pos.Count; k += 3) { double x = pos[k] - 1, z = pos[k + 2] - 2, l = nor[k] * nor[k] + nor[k + 1] * nor[k + 1] + nor[k + 2] * nor[k + 2]; Assert.AreEqual(1, l, 1e-4); Assert.LessOrEqual(Math.Sqrt(x * x + z * z), .05 * 1.28); Assert.IsTrue(pos[k + 1] > -1e-6 && pos[k + 1] < 1.000001); Assert.Greater(x * nor[k] + z * nor[k + 2], 0, "the light comes from outside"); }
            // it is closed: every edge belongs to two triangles, and every triangle looks away from its axis
            var edges = new Dictionary<(string, string), int>(); string At(int i) => $"{pos[i * 3]:F4} {pos[i * 3 + 1]:F4} {pos[i * 3 + 2]:F4}"; for (int t = 0; t < tri.Count; t += 3) for (int i = 0; i < 3; i++) { var a = At(tri[t + i]); var b = At(tri[t + (i + 1) % 3]); edges.TryGetValue((a, b), out int n); edges[(a, b)] = n + 1; }
            foreach (var e in edges) { Assert.AreEqual(1, e.Value); Assert.IsTrue(edges.ContainsKey((e.Key.Item2, e.Key.Item1))); }
        }

        [Test]
        public void TheLegsOfTheSheepReachItsWool()
        {
            var all = Boxes("rs_sh_sheep", out var rest, out double low); var of = Limbs.Find(all, Rounding.Stand(all, Rounding.LIVING), low); int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                if (of[i] != i) continue; double top = all[i][0][1] + Rounding.Up(all[i]), foot = all[i][0][1] - Rounding.Up(all[i]); var was = all[i][0][0]; Limbs.Reach(all[i], rest, 6); if (all[i][0][1] + Rounding.Up(all[i]) > top + .001) n++; Assert.AreEqual(foot, all[i][0][1] - Rounding.Up(all[i]), 1e-6, "it stands where it stood"); Assert.AreEqual(was, all[i][0][0], .05);
            }
            Assert.AreEqual(4, n);
        }
    }
}
