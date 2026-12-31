using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U882: the merchant, the helmsmen and the goods on the ships (Core/ShipCompany), and where they stand
    public class ShipCompanyTests
    {
        static (List<double> pos, List<double> nor, List<double> col, List<int> tri) Of(string type) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Is(type)); Assert.IsTrue(Herds.Shape(type, p, n, c, t)); return (p, n, c, t); }
        static (double lo, double hi) Along(List<double> p, int axis) { double lo = 9, hi = -9; for (int k = axis; k < p.Count; k += 3) { lo = Math.Min(lo, p[k]); hi = Math.Max(hi, p[k]); } return (lo, hi); }

        [TestCase("shp_merchant", 9500)] [TestCase("shp_wave", 700)] [TestCase("shp_helm", 11000)] [TestCase("shp_helm2", 11000)] [TestCase("shp_lookout", 9500)] [TestCase("shp_mate", 9500)] [TestCase("shp_goods", 9500)]
        public void EachIsWhole(string type, int most)
        {
            var (p, n, c, t) = Of(type); int all = p.Count / 3; Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count / 3, most, type); foreach (double v in p) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1, type); foreach (int k in t) Assert.IsTrue(k >= 0 && k < all);
            int astray = 0; for (int k = 0; k < t.Count; k += 3)
            {
                int a = t[k] * 3, d = t[k + 1] * 3, e = t[k + 2] * 3; double ux = p[d] - p[a], uy = p[d + 1] - p[a + 1], uz = p[d + 2] - p[a + 2], vx = p[e] - p[a], vy = p[e + 1] - p[a + 1], vz = p[e + 2] - p[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                if (x * (n[a] + n[d] + n[e]) + y * (n[a + 1] + n[d + 1] + n[e + 1]) + z * (n[a + 2] + n[d + 2] + n[e + 2]) < -1e-12) astray++;
            }
            Assert.LessOrEqual(astray, t.Count / 3 / 200, type);
        }

        [Test]
        public void NobodyAndNothingHangsOverTheSide()
        {
            // the hull, how wide it is at the height of the deck
            var p = new List<double>(); var t = new List<int>(); Vessels.Shape("trade", p, new List<double>(), new List<double>(), t); double deck = Vessels.Deck("trade");
            double Wide(double z) { double w = 0; for (int k = 0; k < p.Count; k += 3) if (Math.Abs(p[k + 2] - z) < .07 && p[k + 1] > deck - .02 && p[k + 1] < deck + .12) w = Math.Max(w, Math.Abs(p[k])); return w; }
            var goods = Of("shp_goods").pos; Assert.AreEqual(0, Along(goods, 1).lo, .012); Assert.Greater(Along(goods, 2).lo, .15, "clear of the mast"); Assert.Less(Along(goods, 1).hi, .19, "below the sail before the mast");
            for (int k = 0; k < goods.Count; k += 3) Assert.LessOrEqual(Math.Abs(goods[k]), Wide(goods[k + 2]), "goods at " + goods[k + 2]);
            double size = 1 / TradeShip.SCALE; var man = Of("shp_merchant").pos; double far = 0; for (int k = 0; k < man.Count; k += 3) if (man[k + 1] < .25) far = Math.Max(far, Math.Sqrt(man[k] * man[k] + man[k + 2] * man[k + 2])); Assert.LessOrEqual(Math.Abs(TradeShip.STANDS[0]) + far * size, Wide(TradeShip.STANDS[1]) + .01);
            Assert.LessOrEqual(Math.Abs(TradeShip.SHOWS[0]) + TradeShip.BROAD / 2, Wide(TradeShip.SHOWS[1])); Assert.Less(TradeShip.SHOWS[1] + TradeShip.BROAD / 2, .12, "behind the mast");
        }

        [Test]
        public void AResidentAboardIsAsLargeAsAshore()
        {
            double man = Along(Of("shp_merchant").pos, 1).hi, rower = .46; Assert.AreEqual(rower, man, .07); Assert.AreEqual(0, Along(Of("shp_merchant").pos, 1).lo, .012);
            // whoever steers: over the rail of the roof, and as high as the merchant there
            foreach (var (type, ship, scale) in new[] { ("shp_helm", "trade", TradeShip.SCALE), ("shp_helm2", "ship", Voyage.SCALE) }) { var p = Of(type).pos; Assert.AreEqual(.48, Along(p, 1).hi * scale, .05, type); Assert.AreEqual(0, Along(p, 1).lo, .012, type); var roof = Vessels.Roof(ship); Assert.Greater(roof[1], Vessels.Deck(ship) + .15); Assert.Less(roof[2], -.4); }
        }

        [Test]
        public void HeGreetsNowAndThen()
        {
            double up = 0, was = 0; int times = 0; for (double t = 0; t < 90; t += .05) { double h = TradeShip.Hail(t); Assert.IsTrue(h >= 0 && h <= 1); if (h > 0 && was == 0) times++; if (h >= 1) up += .05; was = h; } Assert.AreEqual(10, times); Assert.AreEqual(18, up, 1.5);
        }
    }
}
