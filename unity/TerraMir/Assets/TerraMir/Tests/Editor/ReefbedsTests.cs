// The heads of the reef in the cove (step U1105, Core/Reefbeds): where they grow, and that the animals leave them their room.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ReefbedsTests
    {
        LandShape land; Lands lands; long seed;
        [SetUp] public void SetUp() { var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); lands.Open[8] = true; seed = 1105; }
        double Lehmer() { seed = seed * 16807 % 2147483647; return (seed - 1) / 2147483646.0; }
        CoralReef Reef(bool beds) { var kr = new CoralReef(land, lands) { Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true, Beds = beds }; kr.Bay = c => CoralReef.Cove(land, c); kr.Update(.05, 90); return kr; }

        [Test]
        public void HeadsStandApartUnderWater()
        {
            var kr = Reef(true); Assert.GreaterOrEqual(kr.Heads.Count, 8, "heads"); Assert.LessOrEqual(kr.Heads.Count, Reefbeds.MOST); Assert.AreEqual(Reefbeds.KINDS, kr.Heads.Select(h => h.Kind).Distinct().Count());
            foreach (var h in kr.Heads) { Assert.Less(h.Y + Reefbeds.HIGH * h.Size, LandShape.WATER - .1, "its top is under water"); Assert.AreEqual(1, kr.Heads.Count(o => TerraMath.JsHypot(o.X - h.X, o.Z - h.Z) < Reefbeds.APART)); Assert.IsFalse(kr.Cells.Contains(land.Idx((int)h.X, (int)h.Z)), "its cell is its own"); }
            Assert.AreEqual(Reef(false).Cells.Count, kr.Cells.Count + kr.Heads.Count); Assert.Greater(kr.Young.Count, 2 * kr.Heads.Count); Assert.LessOrEqual(kr.Young.Count, kr.NCoral.Sum()); foreach (var o in kr.Young) { Assert.Less(o[2], LandShape.WATER - .29); Assert.Greater(kr.Heads.Min(h => TerraMath.JsHypot(o[0] - h.X, o[1] - h.Z) - .9 * Reefbeds.WIDE * h.Size), 0); }
            // the same reef every time it is looked at
            var was = kr.Heads.ToArray(); var cells = kr.Cells; for (int k = 0; k < 90; k++) kr.Update(.05, 91 + k * .05); CollectionAssert.AreEqual(was, kr.Heads); CollectionAssert.AreEqual(cells, kr.Cells);
        }

        [Test]
        public void TheFishSwimOverTheHeads()
        {
            var kr = Reef(true); int over = 0; for (int k = 0; k < 4000; k++)
            {
                kr.Update(.05, 90 + k * .05); for (int n = 0; n < kr.NFish; n++) foreach (var h in kr.Heads) { var o = kr.FishAt[n]; double d = TerraMath.JsHypot(o[0] - h.X - TerraMath.Wdx(h.X, h.Z), o[2] - h.Z - TerraMath.Wdz(h.X, h.Z)); if (d > .30 * h.Size) continue; over++; Assert.Greater(o[1], h.Y + .38 * h.Size, "a fish within a head"); }
            }
            Assert.Greater(over, 20); Assert.AreEqual(0, Reefbeds.Over(kr.Heads, kr.Heads[0].X + 40, kr.Heads[0].Z));
        }

        [Test]
        public void TheAnimalsStillFindTheirPlaces()
        {
            var kr = Reef(true); T At<T>(T a) => a; double X() => 43; double Z() => 123; double D() => 13; bool C(string k) => true;
            var ak = At(new ReefShark(land, kr) { Rand = Lehmer, CamX = X, CamZ = Z, CamDist = D, ChronOnce = C }); var pf = At(new Parrotfish(land, kr, ak) { Rand = Lehmer, CamX = X, CamZ = Z, CamDist = D, ChronOnce = C }); var cp = At(new Cassiopea(land, kr, ak, pf, null, null, null, null, null, null, null, null, null, null, null, null) { Rand = Lehmer, CamX = X, CamZ = Z, CamDist = D, ChronOnce = C });
            var lg = At(new SpinyLobsters(land, kr, ak, pf, cp, null, null, null, null, null, null, null, null, null, null, null, null, null) { Rand = Lehmer, CamX = X, CamZ = Z, CamDist = D, ChronOnce = C }); var er = At(new EagleRay(land, kr, ak, pf, cp, lg) { Rand = Lehmer, CamX = X, CamZ = Z, CamDist = D, ChronOnce = C });
            for (int k = 0; k < 600; k++) { double t = 90 + k * .05; kr.Update(.05, t); ak.Update(.05, t); pf.Update(.05, t); cp.Update(.05, t); lg.Update(.05, t); er.Update(.05, t); } Assert.IsTrue(pf.Init, "parrotfish"); Assert.IsTrue(cp.Init, "jellyfish"); Assert.IsTrue(lg.Init, "lobsters " + string.Join(" ", lg.Why)); Assert.IsTrue(er.Init, "ray"); Assert.AreEqual(kr.Young.Count(o => o[2] <= LandShape.WATER - .22), pf.C.Count);
            foreach (var h in kr.Heads) Assert.Greater(TerraMath.JsHypot(h.X - cp.X, h.Z - cp.Z), .5);
        }

        [Test]
        public void TheMorayLooksPastTheHeads()
        {
            var kr = Reef(true); var h = kr.Heads[0]; double hx = h.X + .22 * h.Size * h.Nx, hz = h.Z + .22 * h.Size * h.Nz, way = Math.Atan2(hz - h.Z, hx - h.X - 1.05), free = Reefbeds.Clear(land, kr.Heads.GetRange(0, 1), h.X + 1.05, h.Z, 1.0, way);
            Assert.AreNotEqual(way, free); for (int s = 1; s <= 4; s++) Assert.Greater(TerraMath.JsHypot(h.X + 1.05 + Math.Cos(free) * s / 4 - hx, h.Z + Math.Sin(free) * s / 4 - hz), Reefbeds.WIDE * h.Size); Assert.AreEqual(2.0, Reefbeds.Clear(land, new List<Reefbeds.Head>(), 40.5, 124.5, 1.0, 2.0));
            // where somebody lives no young coral is drawn, and the animals know as many as before
            int drawn = kr.NCoral.Sum(), known = kr.Young.Count; var home = kr.Young[kr.Young.Count / 2]; kr.Lived = (x, z) => TerraMath.JsHypot(x - home[0], z - home[1]) < .3; kr.Scan(); Assert.Less(kr.NCoral.Sum(), drawn); Assert.AreEqual(known, kr.Young.Count);
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)]
        public void AHeadKeepsItsMeasures(int kind)
        {
            var pos = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape(Reefbeds.Name(kind), pos, new List<double>(), new List<double>(), tri)); double wide = 0, high = 0, low = 0; for (int k = 0; k < pos.Count; k += 3) { wide = Math.Max(wide, TerraMath.JsHypot(pos[k], pos[k + 2])); high = Math.Max(high, pos[k + 1]); low = Math.Min(low, pos[k + 1]); }
            string all = $"{kind}: {wide:0.000} wide, {high:0.000} high, {low:0.000} low, {tri.Count / 3} triangles"; Assert.Less(wide, Reefbeds.WIDE * 1.12, all); Assert.Less(high, Reefbeds.HIGH, all); Assert.Greater(high, .34, all); Assert.Greater(low, -.62, all); Assert.Less(tri.Count / 3, 9500, all);
        }
    }
}
