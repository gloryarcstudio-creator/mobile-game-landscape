// Checks the festivals at the people's hall of step U97 against the prototype's version 72 (festHall72, seekFest,
// kidFest72, updateFest): the hall or the people's hall, whichever is nearer; residents walk to the nearer one first and
// face it as they cheer; children gather in the two rows before either; and half again as many petals, half of them
// from the people's hall's roof, up to 120 in the air (goldens from the prototype with the South land open and the
// people's hall at 24,37).
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class NHallFestTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Building nb;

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
            lands.Open[1] = true;   // foundX |= 2
            nb = new Building { T = "nhall", I = 24, J = 37, Done = true, Prog = 1 };
            sites.List.Add(nb);
            sites.IndexBuildings();
        }

        [Test]
        public void TheNearerHall()
        {
            Assert.AreEqual(12, sites.Hall.I); Assert.AreEqual(13, sites.Hall.J);
            const string FH = "10,10:hall 24,40:nhall 20,30:nhall 15,25:hall 16,27:hall 18,29:nhall";
            foreach (var e in FH.Split(' '))
            {
                var v = e.Split(':', ','); double x = int.Parse(v[0]), z = int.Parse(v[1]);
                Assert.AreEqual(v[2], sites.FestHall(x, z).T, "festHall72(" + x + ", " + z + ")");
            }
            Assert.AreSame(nb, sites.Of70("nhall"));
            nb.Done = false;
            Assert.IsNull(sites.Of70("nhall"), "not while it is being built");
            Assert.AreSame(sites.Hall, sites.FestHall(24, 40));
            nb.Done = true; lands.Open[1] = false;
            Assert.IsNull(sites.Of70("nhall"), "not under the clouds");
            Assert.AreSame(sites.Hall, sites.FestHall(24, 40));
        }

        [Test]
        public void ChildrenGatherBeforeEither()
        {
            var kids = new Kids(folk, land, lands, sites);
            var fest = kids.Fest();
            var got = Enumerable.Range(0, land.N).Where(x => fest(x) && x / land.W > 30).Select(x => (x % land.W) + "," + (x / land.W));
            Assert.AreEqual("22,40 23,40 24,40 25,40 26,40 27,40 22,41 23,41", string.Join(" ", got), "kidFest72 before the people's hall");
            var h = sites.Hall;
            Assert.IsTrue(Enumerable.Range(0, land.N).Any(x => fest(x) && x / land.W == h.J + 2), "and before the hall");
            sites.List.Remove(nb);
            fest = kids.Fest();
            Assert.IsFalse(Enumerable.Range(0, land.N).Any(x => fest(x) && x / land.W > 30), "no people's hall, no gathering there");
        }

        [Test]
        public void ResidentsGoToTheNearerHallAndFaceIt()
        {
            folk.Spawn(1);
            var f = folk.People[0];
            // seekFest from these cells: the people's hall (nb) or the hall, the cell where the walk ends, and its length
            const string SEEK = "20,40:nb@22,40#2 18,33:nb@22,40#21 12,16:hall@12,16#0";
            foreach (var e in SEEK.Split(' '))
            {
                var v = e.Split(':', '@', '#', ',');
                int i = int.Parse(v[0]), j = int.Parse(v[1]);
                f.X = i + .5; f.Z = j + .5; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Cheer = false; f.FN = false;
                Assert.IsTrue(folk.SeekFest(f), e);
                Assert.AreEqual(v[2] == "nb", f.FN, e);
                int n = int.Parse(v[5]), end = n > 0 ? f.Path[f.Path.Count - 1] : land.Idx(i, j);
                if (n > 0) Assert.AreEqual(n, f.Path.Count, e);
                Assert.AreEqual(v[3] + "," + v[4], (end % land.W) + "," + (end / land.W), e);
            }
            // at the hall it cheers at once, facing the hall
            var hl = sites.Hall;
            Assert.IsTrue(f.Cheer);
            Assert.That(Math.Abs(f.Rot - Math.Atan2(hl.I + 1 - f.X, hl.J + 1 - f.Z)), Is.LessThanOrEqualTo(.4 + 1e-9));
            // from 20,40 it walks two cells and cheers facing the people's hall
            f.X = 20.5; f.Z = 40.5; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Cheer = false;
            Assert.IsTrue(folk.SeekFest(f));
            double t = 0;
            for (int s = 0; s < 200 && !f.Cheer; s++) folk.Update(.05, t += .05);
            Assert.IsTrue(f.Cheer, "it got there");
            Assert.That(Math.Abs(f.Rot - Math.Atan2(nb.I + 1 - f.X, nb.J + 1 - f.Z)), Is.LessThanOrEqualTo(.4 + 1e-9), "facing the people's hall");
        }

        [Test]
        public void PetalsFromBothRoofs()
        {
            var p = new Petals();
            var hall = sites.Hall;
            double hy = LandShape.LevelY(land.Heights[land.Idx(hall.I, hall.J)]) + 1.9, ny = LandShape.LevelY(land.Heights[land.Idx(nb.I, nb.J)]) + 2.5;
            double tt = 0;
            for (int k = 0; k < 20; k++) p.Update(.05, tt += .05, 12, hall, land, nb);
            Assert.AreEqual(24, p.List.Count, 1, "24 a second with the people's hall");
            int atNb = p.List.Count(q => Math.Abs(q.X - nb.I - 1) < 2 && Math.Abs(q.Z - nb.J - 1) < 2 && q.Y > ny - 1);
            int atHall = p.List.Count(q => Math.Abs(q.X - hall.I - 1) < 2 && Math.Abs(q.Z - hall.J - 1) < 2 && q.Y > hy - 1);
            Assert.AreEqual(p.List.Count, atNb + atHall, "each from one of the two roofs");
            Assert.That(atNb, Is.GreaterThan(4)); Assert.That(atHall, Is.GreaterThan(4));
            int most = 0;
            for (int k = 0; k < 200; k++) { p.Update(.05, tt += .05, 12, hall, land, nb); most = Math.Max(most, p.List.Count); }
            Assert.That(most, Is.LessThanOrEqualTo(Petals.MAX));
            Assert.That(most, Is.GreaterThan(Petals.CAP), "more than the hall alone may have");
            var p2 = new Petals();
            for (int k = 0; k < 20; k++) p2.Update(.05, k * .05, 12, hall, land);
            Assert.AreEqual(16, p2.List.Count, 1, "16 a second without it");
        }
    }
}
