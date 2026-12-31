// Checks the calm evening (step U30) against the running prototype: eveAt over the five-minute day, the sky, sun and
// sky-light colours at eve 1 and .5 (eveForce), the lit windows and door pools of a new game and after a cottage is
// built (refreshWindows' instance matrices), and the lighthouse's beam only once it is restored.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class EveningTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Evening eve;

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
            var set = JsonUtility.FromJson<EveningSet>(Resources.Load<TextAsset>("TerraMir/evening").text);
            eve = new Evening(set);
        }

        static void Near(double[] want, double[] got, double tol, string what)
        {
            Assert.AreEqual(want.Length, got.Length, what);
            for (int q = 0; q < want.Length; q++) Assert.AreEqual(want[q], got[q], tol, what + " [" + q + "]");
        }

        [Test]
        public void TheEveningComesEveryFiveMinutes()
        {
            Assert.AreEqual(0, Evening.At(0), 1e-12);
            Assert.AreEqual(0, Evening.At(180), 1e-12, "p .6");
            Assert.AreEqual(.5, Evening.At(195), 1e-9);
            Assert.AreEqual(1, Evening.At(240), 1e-12);
            Assert.AreEqual(.5, Evening.At(285), 1e-9);
            Assert.AreEqual(0, Evening.At(300), 1e-12, "the next day");
            Assert.AreEqual(.5, Evening.At(495), 1e-9);
            Assert.IsFalse(Evening.LightsOn(.02)); Assert.IsTrue(Evening.LightsOn(.021));
            Assert.IsFalse(Evening.BeamOn(.05)); Assert.IsTrue(Evening.BeamOn(.051));
        }

        [Test]
        public void TheLightTurnsWarm()
        {
            Assert.AreEqual(0xbfe7f8, Evening.Hex(Evening.Sky(0)));
            Assert.AreEqual(0xeecaac, Evening.Hex(Evening.Sky(1)), "scene.background at eveForce 1");
            Assert.AreEqual(0xd8d9d6, Evening.Hex(Evening.Sky(.5)), "and at .5");
            Assert.AreEqual(0xff9e58, Evening.Hex(Evening.Sun(1)));
            Assert.AreEqual(0xffe0c2, Evening.Hex(Evening.Hemi(1)));
            Near(new[] { 1, .6149187713887481, .3885649083797937 }, Evening.Sun(.5), 1e-9, "sun.color at .5 (linear)");
            Assert.AreEqual(1.816, Evening.SunK(1), 1e-9);
            Assert.AreEqual(1.467, Evening.HemiK(1), 1e-9);
            Assert.AreEqual(2.27, Evening.SunK(0), 1e-12);
            Assert.AreEqual(1, Evening.WinOpacity(.8), 1e-12);
            Assert.AreEqual(.7, Evening.WinOpacity(.5), 1e-12);
            Assert.AreEqual(.34 * .9, Evening.PoolOpacity(1, 0), 1e-12);
        }

        [Test]
        public void TheWindowsOfTheHallAndAHouse()
        {
            Assert.IsTrue(eve.HasWindows("hall") && eve.HasWindows("h_cottage3") && eve.HasWindows("light"));
            eve.Refresh(sites, land, lands);
            Assert.AreEqual(2, eve.Windows.Count, "only the hall: the ruins stay dark");
            Near(new[] { 12.2867, 1.78, 14.428 }, eve.Windows[0], 1e-4, "hall window 1");
            Near(new[] { 13.2467, 1.78, 14.428 }, eve.Windows[1], 1e-4, "hall window 2");
            Assert.AreEqual(1, eve.Doors.Count);
            Near(new[] { 12.5747, 1.27, 14.816 }, eve.Doors[0], 1e-4, "the hall's door: no DOORP, w[0][0] × .4 and 1.05");

            var h = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 1, Style = "cottage" };
            sites.List.Add(h); sites.IndexBuildings();
            Assert.AreEqual("h_cottage1", Evening.Key(h));
            Near(new[] { 16.0315, 1.2, 14.0881 }, Evening.Origin(land, 15, 13), 1e-4, "bldWorld");
            eve.Refresh(sites, land, lands);
            Assert.AreEqual(4, eve.Windows.Count);
            Near(new[] { 15.6545, 1.77, 14.7031 }, eve.Windows[2], 1e-4, "cottage window 1");
            Near(new[] { 16.4215, 1.77, 14.7031 }, eve.Windows[3], 1e-4, "cottage window 2");
            Near(new[] { 16.0315, 1.27, 15.1531 }, eve.Doors[1], 1e-4, "cottage door (DOORP)");

            h.Lvl = 3;
            Assert.AreEqual("h_cottage3", Evening.Key(h));
            eve.Refresh(sites, land, lands);
            Assert.AreEqual(2 + 5, eve.Windows.Count, "a third-level house has five");
            eve.Bared = b => b == h;
            eve.Refresh(sites, land, lands);
            Assert.AreEqual(2, eve.Windows.Count, "no light behind the panes of a house without its roof (step U1190)");
            eve.Bared = null;
            h.Done = false;
            eve.Refresh(sites, land, lands);
            Assert.AreEqual(2, eve.Windows.Count, "a site is dark");
        }

        // step U679: the island's own buildings light their panes themselves; the pool before the door stays
        [Test]
        public void NoWindowsAreLaidOverABuildingThatHasItsOwn()
        {
            var h = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 1, Style = "cottage" };
            sites.List.Add(h); sites.IndexBuildings();
            eve.Own = b => b == h; eve.Refresh(sites, land, lands);
            Assert.AreEqual(2, eve.Windows.Count, "only the hall's"); Assert.AreEqual(2, eve.Doors.Count, "both doors");
            eve.Own = b => true; eve.Refresh(sites, land, lands);
            Assert.AreEqual(0, eve.Windows.Count); Assert.AreEqual(2, eve.Doors.Count);
            Assert.IsTrue(Evening.Glass(33 / 255.0, 78 / 255.0, 104 / 255.0) && Evening.Glass(41 / 255.0, 103 / 255.0, 119 / 255.0) && Evening.Glass(23 / 255.0, 111 / 255.0, 135 / 255.0));
            Assert.IsFalse(Evening.Glass(20 / 255.0, 123 / 255.0, 142 / 255.0), "a shutter"); Assert.IsFalse(Evening.Glass(1, .95, .81), "a frame");
        }

        [Test]
        public void TheLighthouseBeamsOnceRestored()
        {
            Assert.IsNull(Evening.Beam(sites, land, 1), "a ruin");
            var l = sites.List.First(b => b.T == "light");
            Assert.AreEqual(14, l.I); Assert.AreEqual(17, l.J);
            Near(new[] { 14.80997342916935, 1.2, 17.979871783330896 }, Evening.Origin(land, 14, 17), 1e-9, "the lighthouse mesh's position");
            l.Ruin = false; l.Done = true;
            Assert.IsNull(Evening.Beam(sites, land, .05), "not yet");
            Near(new[] { 14.80997342916935, 3.12, 17.979871783330896 }, Evening.Beam(sites, land, .5), 1e-9, "1.92 up");
            eve.Refresh(sites, land, lands);
            Assert.AreEqual(2 + 2, eve.Windows.Count, "the lighthouse has two windows");
            Assert.AreEqual(.15, Evening.BeamOpacity(.5), 1e-12);
            Assert.AreEqual(7, Evening.BeamYaw(10), 1e-12);
        }

        [Test]
        public void TheObservatoryLensGlowsOnceRestored()   // step U668
        {
            var o = sites.List.First(b => b.T == "obs");
            Assert.IsNull(Evening.Lens(sites, land, 1), "a ruin"); o.Ruin = false; o.Done = true;
            Assert.IsNull(Evening.Lens(sites, land, .05), "not yet");
            var m = Evening.Origin(land, o.I, o.J); Near(new[] { m[0], m[1] + 1.84, m[2] + .6 }, Evening.Lens(sites, land, .5), 1e-9, "at the end of the telescope");
            Assert.AreEqual(.375, Evening.LensOpacity(.5, 0), 1e-12); Assert.AreEqual(.5, Evening.LensOpacity(.5, System.Math.PI / 2 / 1.7), 1e-12);
        }

        // step U920: the shipyard and the boat station look at the water, and so do their lit panes
        [Test]
        public void TheWindowsOfTheBoatStationTurnWithIt([Values("boats", "shipyard", "house")] string kind)
        {
            var b = new Building { T = kind, I = 15, J = 13, Done = true, Prog = 1, Rot = System.Math.PI / 2 }; sites.List.Clear(); sites.List.Add(b); sites.IndexBuildings(); eve.Own = null; eve.More = q => new System.Collections.Generic.List<double[]> { new[] { .9, .5, .2, 0, .3, .3 } }; eve.Refresh(sites, land, lands);
            var m = Evening.Origin(land, 15, 13); Assert.AreEqual(1, eve.Windows.Count); var w = eve.Windows[0]; bool turns = kind != "house"; Assert.AreEqual(m[0] + (turns ? .2 : .9), w[0], 1e-9); Assert.AreEqual(m[2] + (turns ? -.9 : .2), w[2], 1e-9); Assert.AreEqual(turns ? System.Math.PI / 2 : 0, eve.WinTurn[0], 1e-9);
        }
    }
}
