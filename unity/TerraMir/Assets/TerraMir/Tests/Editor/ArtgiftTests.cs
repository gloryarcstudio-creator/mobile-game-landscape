using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1284: a picture of the player's on the wall of a neighbour's house (Core/Artgift)
    public class ArtgiftTests
    {
        static readonly string[] MODELS = { "bld_house_v0", "bld_house_v1", "bld_house_v2", "bld_house_v3", "bld_house_v4", "bld_house_v5", "bld_house_forest_v0", "bld_house_forest_v1", "bld_house_snow_v0", "bld_house_snow_v1" };
        static IEnumerable<Rooms.Plan> Homes() => MODELS.Select(Rooms.Sample).Where(p => p.Lived && !p.Small);

        [Test]
        public void ItHangsBesideWindowsAndOtherThings()
        {
            int n = 0, hangs = 0; foreach (var bare in Homes()) for (int cloth = 0; cloth < 3; cloth += 2)
            {
                var p = bare.With(2, cloth); n++; var at = Rooms.Picplace(p); if (at == null) continue; hangs++; Assert.AreEqual(p.X > 0 ? 0 : 1, at.Side, "over the chest"); Assert.LessOrEqual(Math.Abs(at.S) + at.Half, p.B - .02, "on the wall"); Assert.Less(at.Y + at.High + .02, Rooms.TALL - .055, "below the painted band"); Assert.Greater(at.Y - at.High, Rooms.PICFOOT + .15, "over the jug on the chest");
                foreach (var h in p.Holes[at.Side]) Assert.IsTrue(at.S + at.Half < h[0] - .04 || at.S - at.Half > h[1] + .04, "beside the window"); if (cloth == 2 && Herds.Hungspot(p) is (int side, double s) && side == at.Side) Assert.Greater(Math.Abs(s - at.S), at.Half + Herds.HUNGWIDE); Assert.AreEqual(Sketch.WIDE / (double)Sketch.HIGH, at.Wide1 / at.High1, 1e-6, "nothing of it is pressed together");
                var low = Rooms.Picspot(p, at, 0); var up = Rooms.Picspot(p, at, 1); Assert.AreEqual(Rooms.PICFOOT + at.High, low[1], 1e-9); Assert.AreEqual(at.Y, up[1], 1e-9); Assert.Less(Math.Abs(up[0]), p.A); Assert.Greater(Math.Abs(up[0]), p.A - .03);
            }
            Assert.Greater(n, 7); Assert.Greater(hangs, n * 2 / 3, "most houses have a place for it");
        }

        static Rooms.Plan Home() => Homes().First(p => Rooms.Picplace(p) != null);

        [Test]
        public void SomebodyHangsItUp()
        {
            var rig = new SceneRig(); var home = new HouseLife(Home(), 7); int places = home.Spots.Count; home.Admire(true); Assert.IsNotNull(home.Art); Assert.AreEqual(0, home.ArtUp); for (int k = 0; k < 3; k++) home.Enter(rig.folk.People[k], null, k, true); double was = 0; string does = ""; for (int n = 0; n < 200; n++) { home.Update(.05, who => true); Assert.GreaterOrEqual(home.ArtUp, was); was = home.ArtUp; if (was > .3 && was < .6) does = string.Join("|", home.List.Select(o => o.Does)); Assert.Less(Math.Abs(home.ArtSways), .13); }
            Assert.AreEqual(1, home.ArtUp); StringAssert.Contains("вешает вашу картину", does); Assert.AreEqual(3, home.List.Count(o => o.Place == HouseLife.GAZES), "all of them stand before it"); Assert.AreEqual(3, home.List.Select(o => Math.Round(o.W, 2)).Distinct().Count());
            foreach (var o in home.List) { double to = home.Art.Side == 0 ? 1 : -1; Assert.Greater(Math.Sin(o.Rot) * to, .7, "they look at it"); } for (int n = 0; n < 900; n++) home.Update(.05, who => true); Assert.IsFalse(home.ArtNew); Assert.AreEqual(places + 1, home.Spots.Count, "one place is left for whoever likes to look"); Assert.AreEqual(0, home.ArtSways);
        }

        [Test]
        public void ItHangsWithoutAnybodyToo()
        {
            var home = new HouseLife(Home(), 7); home.Admire(true); for (int n = 0; n < 260; n++) home.Update(.05, who => true); Assert.AreEqual(1, home.ArtUp, "nobody was at home"); var old = new HouseLife(Home(), 7); old.Admire(false); Assert.AreEqual(1, old.ArtUp); Assert.AreEqual(0, old.ArtSways); Assert.IsFalse(old.ArtNew);
            var hut = new HouseLife(Rooms.Sample("bld_palm_small"), 7); hut.Admire(true); Assert.IsNull(hut.Art, "a round hut has no such wall"); hut.Update(.05, who => true);
        }

        [Test]
        public void ItIsKeptWithTheHouse()
        {
            var b = Artbook.Read(""); var p = b.Finish(1, "abcd", 2558); p.Cell = Artbook.GIVEN; Assert.AreEqual(1, b.Given); var c = Artbook.Read(b.Saved); Assert.AreEqual(Artbook.GIVEN, c.All[0].Cell); Assert.IsFalse(c.Sorted(cell => false, id => id == p.Id)); Assert.IsTrue(c.Sorted(cell => false, id => false)); Assert.AreEqual(-1, c.All[0].Cell, "the house is gone: it comes back");
            for (int k = 0; k < Artbook.MOST; k++) Assert.IsNotNull(b.Finish(2, "q", 1), "what is given away takes no room"); Assert.IsTrue(b.Full); Assert.AreEqual(Artbook.MOST + 1, Artbook.Read(b.Saved).All.Count); for (int k = 0; k < 9; k++) Assert.That(Artbook.Thanks(k * 7 - 20).Length, Is.InRange(18, 48));
            var rig = new SceneRig(); rig.sites.SuggestSpot("house", out int i, out int j); var house = rig.sites.Place(i, j, "house"); house.Prog = 1; rig.sites.Finish(house); house.Pic = 7; Assert.AreEqual(7, SaveGame.Capture(rig.land, rig.lands, new Earthworks(rig.land, rig.lands, new LandSurface(rig.land)), rig.sites, rig.folk).b.First(o => o.i == house.I && o.j == house.J).pic); StringAssert.Contains("картина", BuildingCard.Adorned(house));
        }

        [Test]
        public void TheFrame()
        {
            for (int k = 0; k < 3; k++) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Shape("own_pf_" + k, pos, nor, col, tri); Assert.That(tri.Count / 3, Is.InRange(100, 2500)); double High(int a) => Enumerable.Range(0, pos.Count / 3).Max(q => pos[q * 3 + a]); double Low(int a) => Enumerable.Range(0, pos.Count / 3).Min(q => pos[q * 3 + a]); Assert.AreEqual(High(0), -Low(0), .004); Assert.GreaterOrEqual(Low(2), -.001, "not in the wall"); Assert.Less(High(2), .016); }
        }
    }
}
