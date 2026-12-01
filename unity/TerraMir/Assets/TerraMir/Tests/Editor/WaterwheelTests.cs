// Checks the water wheel of step U68 against the running prototype: the wheel at 2,1 on the low shore facing the water;
// the watcher's place beside it (one at a time); the wheel picking up speed toward 1.1, counting half turns, slowing
// under the ice; the first turning near the camera in the chronicle; the drops from the paddles above the water; the
// hub where decW58 puts it; the bare wheel house, the wheel and the drop.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WaterwheelTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Waterwheel ww;
        bool near, ice;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            works.Stock.Wood = 40; works.Stock.Food = 0;
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            folk.ShoreRot = decor.WaterRot; folk.LowShore = decor.LowShore;
            near = false; ice = false;
            ww = new Waterwheel(folk, lands) { NearCam = _ => near, Ice = () => ice };
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheWatcher()
        {
            int c = Put(2, 1, Folk.T_WATERWHEEL);
            Assert.IsTrue(Folk.RestKind(Folk.T_WATERWHEEL));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_WATERWHEEL));
            Assert.IsTrue(decor.LowShore(c));
            Assert.AreEqual(System.Math.PI, folk.DecRot(c), 1e-12, "facing the water");
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.WwW);
            // banLocal(c, .38, .3) in the prototype, looking at the wheel
            Assert.AreEqual(2.12, f.X, 1e-9); Assert.AreEqual(1.2, f.Z, 1e-9);
            Assert.AreEqual(2.27068919651414, f.Rot, 1e-12); Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(8.0, 14.0));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");
            folk.EndRest(f);
            Assert.IsFalse(f.WwW);

            // decW58 at 2,1 in the prototype: the wheel's hub
            decor.Local(c, 0, Waterwheel.HUB_Y, Waterwheel.HUB_Z, out double x, out double y, out double z);
            Assert.AreEqual(2.5998997564232598, x, 1e-6); Assert.AreEqual(1.280000047683716, y, 1e-6); Assert.AreEqual(0.6224248050544433, z, 1e-6);
        }

        [Test]
        public void TheWheel()
        {
            int c = Put(2, 1, Folk.T_WATERWHEEL);
            ww.Update(.1);
            var S = ww.WwS[c];
            Assert.AreEqual(1.1 * .05, S.W, 1e-12, "picking up speed");
            Assert.That(S.Ang, Is.InRange(0.0, 6.1));
            for (int k = 0; k < 9; k++) ww.Update(.1);
            Assert.AreEqual(1.1 * (1 - System.Math.Pow(.95, 10)), S.W, 1e-12);
            Assert.IsFalse(folk.ChronKeys.Contains("ww1"), "far from the camera");
            Assert.IsFalse(ww.Drips(c));
            // half turns
            S.Ang = System.Math.PI - .01; S.W = 1; int n0 = ww.Turns;
            ww.Update(.02);
            Assert.AreEqual(1.001, S.W, 1e-12); Assert.AreEqual(System.Math.PI - .01 + .02002, S.Ang, 1e-12);
            Assert.AreEqual(n0 + 1, ww.Turns);
            // near the camera: in the chronicle, dripping
            near = true;
            ww.Update(.02);
            Assert.IsTrue(folk.ChronKeys.Contains("ww1")); Assert.IsTrue(ww.Drips(c));
            // under the ice it slows down and stops dripping
            ice = true;
            Assert.IsFalse(ww.Drips(c));
            double w0 = S.W;
            ww.Update(.1);
            Assert.AreEqual(w0 * .95, S.W, 1e-12);
            ice = false; S.W = .3;
            Assert.IsFalse(ww.Drips(c), "too slow");

            // the drops: from a paddle on the down-going side to the water, stretching as they fall
            Assert.IsTrue(Waterwheel.Drop(1, 0, -.27, out double x, out double y, out double z, out double p));
            Assert.AreEqual(0.3081811245111801, x, 1e-12); Assert.AreEqual(-0.21029470996289357, y, 1e-12); Assert.AreEqual(.67, z, 1e-12); Assert.AreEqual(.125, p, 1e-12);
            Assert.IsTrue(Waterwheel.Drop(6, .5, -.27, out x, out y, out z, out p));
            Assert.AreEqual(0.37648405546461294, x, 1e-12); Assert.AreEqual(-0.1512993126312703, y, 1e-12); Assert.AreEqual(.57, z, 1e-12); Assert.AreEqual(.4, p, 1e-12);
            Assert.IsFalse(Waterwheel.Drop(4, 0, -.27, out x, out y, out z, out p), "that paddle is under water");
            Assert.AreEqual(.93, Waterwheel.WaterY(0), 1e-12); Assert.AreEqual(.93 + System.Math.Sin(.8) * .012, Waterwheel.WaterY(1), 1e-12);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/wheelmesh").bytes);
            CollectionAssert.AreEqual(new[] { "wheel", "drop" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 2064, 90 }, list.Select(m => m.N).ToArray());
        }
    }
}
