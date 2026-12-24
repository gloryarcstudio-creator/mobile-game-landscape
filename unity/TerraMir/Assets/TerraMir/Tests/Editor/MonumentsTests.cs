using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U790: the three monuments, before and after they are studied
    public class MonumentsTests
    {
        sealed class Made { public bool Any; public List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public List<int> Tri = new List<int>(); public double Top => Enumerable.Range(0, Pos.Count / 3).Max(k => Pos[k * 3 + 1]); public int Lit => Enumerable.Range(0, Col.Count / 3).Count(k => Festivities.Lit(Col[k * 3], Col[k * 3 + 1], Col[k * 3 + 2])); }
        static Made Make(string key, Monuments.Of part) { var m = new Made(); m.Any = Monuments.Make(key, part, m.Pos, m.Nor, m.Col, m.Tri); return m; }

        [Test]
        public void TheyAreThoseOfTheVoyages() { CollectionAssert.AreEqual(IslandCampaign.Wonders.Select(w => w.Key), Monuments.KEYS); Assert.IsFalse(Make("teahouse", Monuments.Of.Stone).Any); }

        [TestCase("solstice", 1.62, 1.25)]
        [TestCase("tide", 1.10, 1.40)]
        [TestCase("stars", 1.30, 1.50)]
        public void EveryPartIsWholeAndStaysOnItsPlace(string key, double far, double high)
        {
            int all = 0; foreach (Monuments.Of part in Enum.GetValues(typeof(Monuments.Of)))
            {
                var m = Make(key, part); Assert.IsTrue(m.Any, key + " " + part); all += m.Tri.Count / 3; Assert.AreEqual(m.Pos.Count, m.Nor.Count); Assert.AreEqual(m.Pos.Count, m.Col.Count);
                Assert.IsTrue(m.Pos.Concat(m.Nor).All(v => !double.IsNaN(v) && !double.IsInfinity(v)) && m.Col.All(v => v >= 0 && v <= 1) && m.Tri.All(k => k >= 0 && k < m.Pos.Count / 3), key + " " + part);
                for (int k = 0; k < m.Pos.Count; k += 3) Assert.IsTrue(Math.Abs(m.Pos[k]) < far && Math.Abs(m.Pos[k + 2]) < far && m.Pos[k + 1] < high && m.Pos[k + 1] > -1.75, key + " " + part + " " + m.Pos[k] + " " + m.Pos[k + 1] + " " + m.Pos[k + 2]);
                // its faces look where their light looks
                int wrong = 0; for (int t = 0; t < m.Tri.Count; t += 3) { double[] P(int k) => new[] { m.Pos[m.Tri[t + k] * 3], m.Pos[m.Tri[t + k] * 3 + 1], m.Pos[m.Tri[t + k] * 3 + 2] }; var a = P(0); var b = Sculpt.Less(P(1), a); var c = Sculpt.Less(P(2), a); double[] g = { b[1] * c[2] - b[2] * c[1], b[2] * c[0] - b[0] * c[2], b[0] * c[1] - b[1] * c[0] }; double dot = 0; for (int k = 0; k < 3; k++) for (int i = 0; i < 3; i++) dot += g[i] * m.Nor[m.Tri[t + k] * 3 + i]; if (dot < -1e-12) wrong++; }
                Assert.Less(wrong, m.Tri.Count / 3 * .01 + 1, key + " " + part);
            }
            Assert.Less(all, 34000, key);
        }

        // the study brings something back: stones higher than those that lay there, and light in the evening
        [TestCase("solstice")]
        [TestCase("tide")]
        [TestCase("stars")]
        public void TheStudyRaisesWhatHadFallen(string key)
        {
            Assert.Greater(Make(key, Monuments.Of.Raised).Top, Make(key, Monuments.Of.Fallen).Top + .05, key); foreach (var part in new[] { Monuments.Of.Stone, Monuments.Of.Fallen, Monuments.Of.Raised, Monuments.Of.Wild }) Assert.AreEqual(0, Make(key, part).Lit, key + " " + part); Assert.Greater(Make(key, Monuments.Of.Restored).Lit, 100, key);
        }

        // the trees between a monument and the camera are young ones; nowhere else, and not in the world of the page
        [Test]
        public void TheTreesBeforeThemAreYoung()
        {
            Assert.AreEqual(Monuments.SAPLING, Monuments.Young(21, 40)); Assert.AreEqual(Monuments.SAPLING, Monuments.Young(58, 33)); Assert.AreEqual(1, Monuments.Young(20, 33)); Assert.AreEqual(1, Monuments.Young(25, 38)); Assert.AreEqual(1, Monuments.Young(5, 5));
            int n = 0; for (int j = 0; j < 184; j++) for (int i = 0; i < 70; i++) if (Monuments.Young(i, j) < 1) n++; Assert.AreEqual(3 * 5 * 6, n);
        }
    }
}
