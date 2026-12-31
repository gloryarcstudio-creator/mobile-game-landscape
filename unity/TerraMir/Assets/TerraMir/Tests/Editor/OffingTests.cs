// Step U1205: a new land is shown from beside the ship that has found it. Checked here: where the ship is shown (in the sea, before the shore of that land, its bow to it), that it waits there while the
// player looks on and then sails home from there, that the message leaves out what the player has just read, and that both explorers stand on the deck between the masts, inside the rail.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class OffingTests
    {
        LandShape land; Lands lands; Construction sites; Voyage voy; readonly List<string> told = new List<string>();

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes)) if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            var folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites }; sites.Folk = folk; voy = new Voyage(land, lands, sites, works.Stock, folk); told.Clear(); voy.Toast += (m, bad, secs) => told.Add(m);
        }
        void Yard() { var b = new Building { T = "shipyard", I = 17, J = 14, Done = true, Prog = 1 }; sites.List.Add(b); sites.IndexBuildings(); }

        [Test]
        public void TheShipIsShownInTheSeaBeforeTheShore()
        {
            Assert.IsFalse(voy.Offing(1, out _, out _, out _), "without a yard there is no ship"); Yard(); Assert.IsFalse(voy.Offing(0, out _, out _, out _)); Assert.IsFalse(voy.Offing(9, out _, out _, out _)); int seen = 0;
            for (int k = 1; k < Voyage.LANDS.Length; k++)
            {
                if (!voy.Offing(k, out double x, out double z, out double rot)) continue; seen++; var L = Voyage.LANDS[k];
                double lx = x, lz = z; for (double s = 0; s <= Voyage.GLIDES; s += .1) { voy.Sails(Voyage.OFF + s, out double sx, out double sz, out _); Assert.Less(Math.Abs(sx - lx) + Math.Abs(sz - lz), .16); lx = sx; lz = sz; int i = (int)Math.Floor(sx), j = (int)Math.Floor(sz); Assert.IsTrue(i < 0 || j < 0 || i >= land.W || j >= land.H || land.Heights[land.Idx(i, j)] <= 1, L.Name + ": the ship is on land " + s + " before its place"); }
                double there = Math.Sqrt((L.Cx - x) * (L.Cx - x) + (L.Cz - z) * (L.Cz - z)), ahead = Math.Sqrt(Math.Pow(L.Cx - x - Math.Sin(rot), 2) + Math.Pow(L.Cz - z - Math.Cos(rot), 2)); Assert.Less(there, 45, L.Name); Assert.Less(ahead, there + .9, L.Name + ": it sails away from the land");
            }
            Assert.GreaterOrEqual(seen, 6);
        }

        [Test]
        public void ItWaitsWhileThePlayerLooksOnAndThenSailsHome()
        {
            Yard(); bool lies = false; double x = 0, z = 0, rot = 0; voy.Nears = k => { Assert.IsTrue(voy.Offing(k, out x, out z, out rot)); voy.Lies = lies = true; return true; }; Assert.AreEqual("ok", voy.Start(1, true));
            for (int n = 0; n < 4000 && !lies; n++) voy.Update(.05); Assert.IsTrue(lies); voy.Anchor(1, x, z, rot); for (int n = 0; n < 200; n++) voy.Update(.05); Assert.AreEqual("land", voy.St); Assert.AreEqual(x, voy.X, 1e-9); Assert.AreEqual(z, voy.Z, 1e-9);
            StringAssert.DoesNotContain("Корабль доплыл", told[0]); StringAssert.Contains("Корабль привёз", told[0]); Assert.IsTrue(char.IsUpper(told[0][0]));
            voy.Lies = false; while (voy.St == "land") voy.Update(.05); Assert.IsTrue(voy.Offing(1, out double x2, out double z2, out double r2)); Assert.AreEqual(x, x2, 1e-9, "under way home it is shown at the same place"); Assert.AreEqual(z, z2, 1e-9); Assert.AreEqual(rot, r2, 1e-9); double most = 0, px = voy.X, pz = voy.Z; for (int n = 0; n < 4000 && voy.St != "none"; n++) { voy.Update(.05); most = Math.Max(most, Math.Abs(voy.X - px) + Math.Abs(voy.Z - pz)); px = voy.X; pz = voy.Z; } Assert.AreEqual("none", voy.St); Assert.Less(most, .2, "it does not jump");
        }

        [Test]
        public void TheExplorersStandInsideTheRail()
        {
            foreach (string name in new[] { "shp_lookout", "shp_mate" }) { var p = new List<double>(); Assert.IsTrue(Herds.Shape(name, p, new List<double>(), new List<double>(), new List<int>())); double lo = 9, hi = -9, x0 = 9, x1 = -9, foot = 9; for (int k = 0; k < p.Count; k += 3) { x0 = Math.Min(x0, p[k]); x1 = Math.Max(x1, p[k]); foot = Math.Min(foot, p[k + 1]); if (p[k + 1] < .15) { lo = Math.Min(lo, p[k + 2]); hi = Math.Max(hi, p[k + 2]); } } Assert.AreEqual(0, foot, .012, name); Assert.Greater(lo, .10, name + " in the mast"); Assert.Less(hi, .52, name + " in the foremast"); Assert.Greater(x0, -.24, name); Assert.Less(x1, .24, name); }
        }
    }
}
