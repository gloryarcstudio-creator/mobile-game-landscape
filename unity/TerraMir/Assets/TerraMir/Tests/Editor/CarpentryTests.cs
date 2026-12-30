using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1146: the scenes' things of wood know where their fibres run (Core/Carpentry)
    public class CarpentryTests
    {
        static (List<double> pos, List<double> col, List<int> tri, Barks.Coat coat) Made(string type)
        {
            var pos = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Planks.Listen(); Assert.IsTrue(Herds.Shape(type, pos, new List<double>(), col, tri), type); return (pos, col, tri, Planks.Grain(pos, 1));
        }

        [Test]
        public void EveryThingOnTheListIsOfWood()
        {
            Assert.Greater(Carpentry.Things.Count(), 45); foreach (string type in Carpentry.Things)
            {
                Assert.IsTrue(Herds.Is(type), type); Assert.IsTrue(Carpentry.Is(type)); var (pos, col, tri, coat) = Made(type); int n = pos.Count / 3; if (coat != null) { Assert.AreEqual(coat.At.Count, coat.At.Distinct().Count(), type + ": one grain a corner"); Assert.IsTrue(coat.At.All(k => k >= 0 && k < n), type); Assert.IsFalse(coat.U.Concat(coat.V).Any(double.IsNaN), type); }
                if (!Carpentry.Turned(type)) { Assert.IsNotNull(coat, type); Assert.Greater(coat.At.Count, 20, type); continue; }
                int brown = Enumerable.Range(0, n).Count(k => Planks.Wood(new[] { col[k * 3], col[k * 3 + 1], col[k * 3 + 2] }, .40)); Assert.Greater(brown, n / 6, type);
            }
        }

        // a face that has a grain has it at all its corners: half of one would be smeared
        [Test]
        public void NoFaceHasHalfAGrain()
        {
            foreach (string type in Carpentry.Things.Where(t => !Carpentry.Turned(t))) { var (pos, _, tri, coat) = Made(type); var has = new bool[pos.Count / 3]; foreach (int k in coat.At) has[k] = true; for (int t = 0; t < tri.Count; t += 3) Assert.IsTrue(has[tri[t]] == has[tri[t + 1]] && has[tri[t]] == has[tri[t + 2]], type); }
        }

        [TestCase("rs_pht_churn", 1)]
        [TestCase("rs_vdr_barrel", 1)]
        [TestCase("rs_bnd_lid", 2)]
        [TestCase("rs_pht_lid", 2)]
        [TestCase("rs_ws_paddle", 2)]
        [TestCase("rs_uha_seat", 0)]
        public void TheFibresRunAlongIt(string type, int way) => Assert.AreEqual(way, Carpentry.Way(Made(type).pos));

        [Test]
        public void AnimalsHaveNone() { foreach (string type in new[] { "deer", "bear", "capybara", "own_crt_horse", "lns_body", "rs_by_basket" }) Assert.IsFalse(Carpentry.Is(type), type); }
    }
}
