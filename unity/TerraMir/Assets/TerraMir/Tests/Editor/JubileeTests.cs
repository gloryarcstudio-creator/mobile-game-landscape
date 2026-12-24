using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U791: the banners of the eight lands before the hall, once the feast of the islands was held
    public class JubileeTests
    {
        sealed class Made { public List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public List<int> Tri = new List<int>(); public int Count => Pos.Count / 3; }
        static Made Cloths() { var m = new Made(); Jubilee.Banners(m.Pos, m.Nor, m.Col, m.Tri); return m; }
        static Made Solid() { var m = new Made(); Jubilee.Masts(m.Pos, m.Nor, m.Col, m.Tri); return m; }

        [Test]
        public void EveryPartIsWholeAndStaysBeforeTheHall()
        {
            foreach (var (m, most) in new[] { (Cloths(), 4500), (Solid(), 6500) })
            {
                Assert.Less(m.Tri.Count / 3, most); Assert.Greater(m.Tri.Count / 3, 1000); Assert.AreEqual(m.Pos.Count, m.Nor.Count); Assert.AreEqual(m.Pos.Count, m.Col.Count);
                Assert.IsTrue(m.Pos.Concat(m.Nor).All(v => !double.IsNaN(v) && !double.IsInfinity(v)) && m.Col.All(v => v >= 0 && v <= 1) && m.Tri.All(k => k >= 0 && k < m.Count));
                for (int k = 0; k < m.Pos.Count; k += 3) Assert.IsTrue(Math.Abs(m.Pos[k]) < 1.50 && Math.Abs(m.Pos[k + 2]) < .52 && m.Pos[k + 1] < 1.75 && m.Pos[k + 1] > -.40, m.Pos[k] + " " + m.Pos[k + 1] + " " + m.Pos[k + 2]);
            }
        }

        // people walk under the banners, and what hangs between the masts hangs on the rope: every banner has a corner at it
        [Test]
        public void TheBannersHangOnTheRopeAboveTheHeads()
        {
            var m = Cloths(); var top = new double[8]; for (int k = 0; k < 8; k++) top[k] = -9; double low = 9;
            for (int k = 0; k < m.Count; k++) { double x = m.Pos[k * 3], y = m.Pos[k * 3 + 1]; if (Math.Abs(x) > .92) continue; low = Math.Min(low, y); int b = (int)Math.Round((x + .80) / 1.60 * 7); top[b] = Math.Max(top[b], y); }
            Assert.Greater(low, .90); for (int k = 0; k < 8; k++) { double x = -.80 + 1.60 * k / 7, rope = Jubilee.TOP - .055 - .27 * (1 - x * x / (Jubilee.MAST * Jubilee.MAST)); Assert.AreEqual(rope, top[k], .06, "banner " + k); }
        }

        [Test]
        public void OnlyTheLowerEndsGiveWayToTheWind()
        {
            var m = Cloths(); double most = 0, least = 9; for (int k = 0; k < m.Count; k++) { double s = Jubilee.Sway(m.Pos[k * 3], m.Pos[k * 3 + 1], m.Pos[k * 3 + 2]); Assert.IsTrue(s >= 0 && s < .75, "sway " + s); most = Math.Max(most, s); least = Math.Min(least, s); }
            Assert.Greater(most, .4); Assert.AreEqual(0, least); foreach (double x in new[] { -.8, -.3, .0, .3, .8 }) Assert.AreEqual(0, Jubilee.Sway(x, Jubilee.TOP - .055 - .27 * (1 - x * x / (Jubilee.MAST * Jubilee.MAST)), 0), 1e-9);
        }

        // a sign on both faces of every banner: whatever is not the cloth's colour or its golden edge is on one side as often as on the other
        [Test]
        public void EveryLandHasItsSignOnBothSides()
        {
            var m = Cloths(); for (int b = 0; b < 8; b++)
            {
                int front = 0, back = 0; for (int k = 0; k < m.Count; k++) { double x = m.Pos[k * 3]; if (Math.Abs(x - (-.80 + 1.60 * b / 7)) > .095) continue; double r = m.Col[k * 3], g = m.Col[k * 3 + 1], l = m.Col[k * 3 + 2]; if (r > .80 && g > .70 && l > .50 || b == 3 && r > .85 && g > .55 && l < .2) { if (m.Nor[k * 3 + 2] > 0) front++; else back++; } }
                Assert.Greater(front, 3, "land " + (b + 1)); Assert.AreEqual(front, back, 24, "land " + (b + 1));
            }
        }

        [Test]
        public void TheLanternsAreLitInTheEveningAndTheClothsAreNot()
        {
            int Lit(Made m) => Enumerable.Range(0, m.Count).Count(k => Festivities.Lit(m.Col[k * 3], m.Col[k * 3 + 1], m.Col[k * 3 + 2])); Assert.Greater(Lit(Solid()), 7 * 20); Assert.AreEqual(0, Lit(Cloths()));
        }
    }
}
