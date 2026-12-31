using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1207: the lanterns and the lit windows of the two ships (Core/ShipLamps), and their planks (Core/Vessels)
    public class ShipLampsTests
    {
        static (List<double> p, List<double> n, List<double> c, List<int> t, Barks.Coat coat) Ship(string type)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Planks.Listen(); Vessels.Shape(type, p, n, c, t); return (p, n, c, t, Planks.Grain(p, 1));
        }

        [Test]
        public void ThePanesSitInTheirFramesAndTheLanternOnItsPost()
        {
            foreach (string type in new[] { "ship", "trade" })
            {
                var (p, _, c, _, _) = Ship(type); var panes = Vessels.Panes(type).ToList(); Assert.AreEqual(6, panes.Count);
                foreach (var q in panes)
                {
                    // the glass of the ship lies right behind the lit one, never before it
                    double before = -9; int glass = 0; for (int k = 0; k < p.Count; k += 3) { if (Math.Abs(p[k + 1] - q[1]) > q[6] + 1e-6 || Math.Abs((p[k] - q[0]) * q[4] - (p[k + 2] - q[2]) * q[3]) > q[5] + 1e-6 || TerraMath.JsHypot(p[k] - q[0], p[k + 2] - q[2]) > .2) continue; if (c[k] != .15) continue; glass++; before = Math.Max(before, (p[k] - q[0]) * q[3] + (p[k + 2] - q[2]) * q[4]); }
                    Assert.GreaterOrEqual(glass, 8, type); Assert.That(before, Is.InRange(-.001, .0003), type);
                }
                var at = Vessels.Stern(type); double top = -9; for (int k = 0; k < p.Count; k += 3) if (TerraMath.JsHypot(p[k] - at[0], p[k + 2] - at[2]) < .012) top = Math.Max(top, p[k + 1]); Assert.That(top - at[1], Is.InRange(0, .010), type);
            }
        }

        [Test]
        public void TheShipsAreOfPlanks()
        {
            foreach (string type in new[] { "ship", "trade" }) { var (p, _, _, t, coat) = Ship(type); Assert.IsNotNull(coat); Assert.Greater(coat.At.Count, p.Count / 3 * .3, type); Assert.AreEqual(coat.At.Count, coat.At.Distinct().Count()); var has = new bool[p.Count / 3]; foreach (int k in coat.At) has[k] = true; for (int k = 0; k < t.Count; k += 3) Assert.IsTrue(has[t[k]] == has[t[k + 1]] && has[t[k]] == has[t[k + 2]], type + ": half a triangle of wood"); }
        }

        [Test]
        public void TheyAreLitWhenItGrowsDarkAndGoAlongWithTheShip()
        {
            var g = new SceneRig(); var trade = new TradeShip(g.land, g.lands, g.sites, null, null, g.folk) { St = "in", X = 14.5, Z = 13.5, Rot = Math.PI / 2 }; var voyage = new Voyage(g.land, g.lands, g.sites, null, g.folk); double eve = .1; double[] stage = null;
            var s = new ShipLamps(g.land, g.lands, g.sites, g.folk) { Trades = () => trade, Voyages = () => voyage, Stage = () => stage, Eve = () => eve }; s.Update(.02, 1); Assert.IsFalse(s.OfTrade.Lit); Assert.IsFalse(s.OfVoyage.Lit);
            eve = .9; s.Update(.02, 1); Assert.IsTrue(s.OfTrade.Lit); Assert.IsFalse(s.OfVoyage.Lit, "it lies at home"); Assert.IsTrue(s.OfTrade.Lamp.Walks); double x = 14.5 + TerraMath.Wdx(14.5, 13.5), z = 13.5 + TerraMath.Wdz(14.5, 13.5);
            // it sails to +x, so its stern is behind it at less x
            Assert.That(s.OfTrade.Lamp.X, Is.InRange(x - .85, x - .70)); Assert.AreEqual(z, s.OfTrade.Lamp.Z, .06); Assert.Greater(s.OfTrade.Lamp.Y, LandShape.WATER + .4); Assert.AreEqual(1, TerraMath.JsHypot(s.OfTrade.Left.Nx, s.OfTrade.Left.Nz), 1e-9);
            foreach (var l in new[] { s.OfTrade.Left, s.OfTrade.Right }) { Assert.Greater((l.Z - z) * l.Nz, .2, "a window looks away from the ship"); Assert.AreEqual(0, l.Far); }
            trade.St = "dock"; s.Update(.02, 1); double y0 = s.OfTrade.Lamp.Y; Assert.IsFalse(s.OfTrade.Lamp.Walks); s.Update(.02, 2.3); Assert.AreEqual(y0, s.OfTrade.Lamp.Y, "at the pier the light of the village is not drawn anew with every wave");
            stage = new double[] { 40, 0, 50 }; s.Update(.02, 1); Assert.IsTrue(s.OfVoyage.Lit); Assert.That(s.OfVoyage.Lamp.Z, Is.InRange(48.7, 49.2)); stage = null; eve = .2; s.Update(.02, 3); Assert.IsFalse(s.OfVoyage.Lit || s.OfTrade.Lit);
        }
    }
}
