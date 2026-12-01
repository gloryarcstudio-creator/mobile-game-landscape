// Checks the festival by the hall (step U28) by the prototype's startFest, wander/seekFest, arrive('fest') and
// updateFest: free residents walk to the two rows in front of the hall and cheer while the festival lasts, workers
// keep working; petals rise from the hall's roof, 16 a second and at most 80, and are gone 7 s later at the latest;
// the restored lighthouse, pavilion, watchtower, observatory and the forgotten places, the island found and a deed
// done start one (12, 12 and 14 s), the mill, the old quarry and the garden house do not.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FestivalTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; double t;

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
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Restored(string kind)
        {
            var b = sites.List.Find(x => x.T == kind);
            b.Ruin = false; b.Done = false; b.Prog = 1;
            sites.Finish(b);
            return b;
        }

        [Test]
        public void TheFreeResidentsCheerInFrontOfTheHall()
        {
            Assert.IsTrue(sites.SuggestSpot("lumber", out int li, out int lj));
            var l = sites.Place(li, lj, "lumber"); l.Prog = 1; sites.Finish(l);
            var worker = folk.People.First(f => f.Role == l);
            Run(() => false, 3);
            folk.StartFest(12);
            Assert.AreEqual(12, folk.FestT, 1e-9);
            folk.StartFest(5);
            Assert.AreEqual(12, folk.FestT, 1e-9, "a shorter one does not cut it");
            Assert.IsTrue(Run(() => folk.People.Count(f => f.Cheer) >= 3, 9), "the free ones come and cheer");
            Assert.IsFalse(worker.Cheer, "the woodcutter keeps working");
            var hall = sites.Hall;
            foreach (var f in folk.People.Where(x => x.Cheer))
            {
                int c = folk.CellOf(f);
                Assert.IsTrue(Folk.FestNear(land, hall, c, true) || Folk.FestNear(land, hall, c, false), "by the hall: " + c);
                Assert.That(f.Wait, Is.LessThanOrEqualTo(3.0));
            }
            bool hopped = false;
            Run(() => (hopped |= folk.People.Any(f => f.Cheer && f.Y > land.StandY(f.X, f.Z) + .05)), 2);
            Assert.IsTrue(hopped, "they jump for joy");
            Run(() => false, 12);
            Assert.That(folk.FestT, Is.LessThanOrEqualTo(0));
            Run(() => folk.People.All(f => !f.Cheer), 4);
            Assert.IsTrue(folk.People.All(f => !f.Cheer), "after the festival they go about again");
        }

        [Test]
        public void PetalsRiseFromTheHall()
        {
            var p = new Petals();
            var hall = sites.Hall;
            double hy = LandShape.LevelY(land.Heights[land.Idx(hall.I, hall.J)]) + 1.9;
            p.Update(.05, 0, 12, hall, land);
            Assert.AreEqual(0, p.List.Count, "less than one petal yet");
            double tt = .05;
            for (int k = 0; k < 19; k++) p.Update(.05, tt += .05, 12, hall, land);
            Assert.AreEqual(16, p.List.Count, 1, "16 a second");
            Assert.IsTrue(p.List.All(q => q.Y > hy - 1 && System.Math.Abs(q.X - hall.I - 1) < 3 && System.Math.Abs(q.Z - hall.J - 1) < 3));
            for (int k = 0; k < 140; k++) { p.Update(.05, tt += .05, 12, hall, land); Assert.That(p.List.Count, Is.LessThanOrEqualTo(Petals.CAP)); }
            Assert.That(p.List.Count, Is.GreaterThan(40));
            p.Update(.05, tt += .05, 1.9, hall, land);
            int n = p.List.Count;
            p.Update(.05, tt += .05, 1.9, hall, land);
            Assert.That(p.List.Count, Is.LessThanOrEqualTo(n), "none after the last 2 s");
            for (int k = 0; k < 141; k++) p.Update(.05, tt += .05, 0, hall, land);
            Assert.AreEqual(0, p.List.Count, "all gone within 7 s");
            Assert.AreEqual(0, Petals.Scale(new Petals.Petal { Life = 0 }), 1e-9);
            Assert.AreEqual(1, Petals.Scale(new Petals.Petal { Life = 3 }), 1e-9);
            Assert.AreEqual(.5, Petals.Scale(new Petals.Petal { Life = 6.75 }), 1e-9);
        }

        [Test]
        public void WhatStartsAFestival()
        {
            Restored("mill"); Restored("oldq"); Restored("garden");
            Assert.AreEqual(0, folk.FestT, "the mill, the old quarry and the garden house: no festival");
            Restored("light");
            Assert.AreEqual(12, folk.FestT, 1e-9, "the lighthouse");
            folk.FestT = 0; Restored("manor");
            Assert.AreEqual(12, folk.FestT, 1e-9, "a forgotten place");

            folk.FestT = 0;
            var found = new Discovery(land, lands, sites, works.Stock);
            foreach (int c in new[] { 443, 444, 445 }) land.Heights[c] = 2;   // the island's corridor (DiscoveryTests)
            found.AfterChange();
            Assert.IsTrue(lands.Found);
            Assert.AreEqual(12, folk.FestT, 1e-9, "the island found");

            var jr = new Journal(land, lands, works, sites, folk);
            jr.Check();   // what is done already gives nothing (unlockReady is false)
            folk.FestT = 0;
            jr.Ready = true;
            folk.Spawn(12);
            jr.CheckDeeds();
            Assert.IsTrue(jr.DDone[0]);
            Assert.AreEqual(14, folk.FestT, 1e-9, "a deed done");
        }
    }
}
