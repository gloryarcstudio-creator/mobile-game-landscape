// Checks the housewarming (step U17) by the prototype's hwStart / hwArrive / updateHouse89: when a new house is
// finished, up to four free idle residents within 22 cells, the nearest first, walk to the cells in front of it;
// the first to come starts the party (14 s, confetti, a toast only the first time ever); fewer than two guests
// means no party, and an attic added to a house has none.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PartyTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; List<string> said; int bursts;
        double t;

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
            said = new List<string>(); folk.Toast += (m, bad) => said.Add(m);
            bursts = 0; folk.PartyBegan += b => bursts++;
            works.Stock.Wood = 30; works.Stock.Food = 0;
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        // a house that has just been finished, with every resident standing idle
        Building NewHouse(int i, int j)
        {
            var h = sites.Place(i, j, "house");
            Assert.IsNotNull(h);
            foreach (var f in folk.People) { f.State = "idle"; f.Next = "idle"; f.Path = null; f.Wait = 5; f.JobKind = null; f.JobC = -1; f.JobB = null; f.Hw = false; }
            h.Prog = 1;
            sites.Finish(h);
            return h;
        }

        int Guests() => folk.People.Count(f => f.Hw || (f.Next == "hw" && f.State == "walk"));

        [Test]
        public void TheFrontOfAHouse()
        {
            var h = new Building { T = "house", I = 15, J = 13 };
            var front = Enumerable.Range(0, land.N).Where(c => land.Bld[c] == 0 && Folk.FestNear(land, h, c, true)).Select(c => (c % land.W, c / land.W)).ToList();
            CollectionAssert.AreEquivalent(new[] { (14, 15), (15, 15), (16, 15), (17, 15), (14, 16), (15, 16), (16, 16), (17, 16) }.Where(p => land.Bld[land.Idx(p.Item1, p.Item2)] == 0), front);
            Assert.IsFalse(Folk.FestNear(land, h, land.Idx(18, 15), true), "dx 2 is not in front");
            Assert.IsTrue(Folk.FestNear(land, h, land.Idx(18, 15), false), "but near");
            Assert.IsFalse(Folk.FestNear(land, h, land.Idx(19, 15), false), "dx 3 is too far");
        }

        [Test]
        public void FourNeighboursComeToTheParty()
        {
            var h = NewHouse(15, 13);
            Assert.AreSame(h, folk.HwB);
            Assert.AreEqual(4, folk.HwN, "up to four guests");
            Assert.AreEqual(4, Guests());
            var far = folk.People.OrderBy(f => System.Math.Sqrt((f.X - 16) * (f.X - 16) + (f.Z - 14) * (f.Z - 14))).Last();
            Assert.IsFalse(far.Hw || far.Next == "hw", "the farthest one stays");

            Assert.IsTrue(Run(() => folk.HwArr, 20), "the first guest comes");
            Assert.AreEqual(1, bursts, "confetti");
            Assert.AreEqual("Новоселье: соседи пришли поздравить хозяев нового дома", said.Last());
            Assert.That(folk.HwT, Is.InRange(13.0, 14.0));
            Assert.IsTrue(Run(() => folk.People.Count(f => f.Hw) == 4, 20), "all four are there");
            foreach (var f in folk.People.Where(f => f.Hw)) Assert.IsTrue(Folk.FestNear(land, h, folk.CellOf(f), false), "by the house");
            Assert.IsTrue(Run(() => folk.HwB == null, 15), "the party lasts 14 s");
            Assert.IsTrue(Run(() => folk.People.All(f => !f.Hw), 15), "and the guests go back to their day");
        }

        [Test]
        public void OnlyTheFirstPartyIsTold()
        {
            NewHouse(15, 13);
            Assert.IsTrue(Run(() => folk.HwArr, 20));
            Assert.IsTrue(Run(() => folk.HwB == null && folk.People.All(f => !f.Hw), 40));
            Assert.IsTrue(sites.SuggestSpot("house", out int i, out int j));
            var h2 = NewHouse(i, j);
            Assert.AreSame(h2, folk.HwB);
            Assert.IsTrue(Run(() => folk.HwArr, 20));
            Assert.AreEqual(2, bursts);
            Assert.AreEqual(1, said.Count(m => m.StartsWith("Новоселье")), "chronOnce('hw1')");
            Assert.AreEqual(2, folk.HwCount);
        }

        [Test]
        public void NoPartyWithFewerThanTwoGuests()
        {
            var h = sites.Place(15, 13, "house");
            foreach (var f in folk.People) { f.State = "idle"; f.Wait = 5; }
            foreach (var f in folk.People.Skip(1)) f.CarryR = "wood";   // busy carrying
            h.Prog = 1;
            sites.Finish(h);
            Assert.IsNull(folk.HwB);
            Assert.IsTrue(folk.People.All(f => !(f.Next == "hw" && f.State == "walk")), "the one invited does not go");
        }

        [Test]
        public void AnAtticHasNoParty()
        {
            var h = NewHouse(15, 13);
            Assert.IsTrue(Run(() => folk.HwB == null && folk.People.All(f => !f.Hw), 60));
            Assert.IsTrue(sites.Upgrade(h));
            foreach (var f in folk.People) { f.State = "idle"; f.Wait = 5; f.JobKind = null; f.JobB = null; f.Path = null; }
            h.Prog = 1;
            sites.Finish(h);
            Assert.IsNull(folk.HwB, "hwStart only for a house that is not upgraded");
        }

        [Test]
        public void TheFirstPartyIsRemembered()
        {
            NewHouse(15, 13);
            Assert.IsTrue(Run(() => folk.HwArr, 20));
            var s = SaveGame.Capture(land, lands, works, sites, folk);
            CollectionAssert.Contains(s.lk, "hw1");
            var json = JsonUtility.ToJson(s);
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            var land2 = LandShape.FromWorld(w); var lands2 = Lands.FromWorld(w, land2);
            var works2 = new Earthworks(land2, lands2, new LandSurface(land2)); var sites2 = new Construction(land2, lands2, works2);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites2.AddStart(b.Type, b.I, b.J, b.Ruin);
            var folk2 = new Folk(land2, lands2, 12, 13, 7, works2.Stock) { Sites = sites2 }; sites2.Folk = folk2;
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land2, lands2, works2, sites2, folk2));
            Assert.IsFalse(folk2.ChronOnce("hw1"), "no second first-party toast after loading");
        }
    }
}
