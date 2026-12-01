// Checks the children of step U72 against the prototype's rules: none for a first-level house, one for a second-level
// house and two for a third (eight at most), the first told and in the chronicle; a child appears on free land by its
// house and runs about there; in the evening the children walk to the door and shrink away inside, in the morning they
// come out again; at a festival they run before the hall and cheer facing it; a child whose house is no longer upgraded
// loses its home.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class KidTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids;
        double eve; int toasts;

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
            eve = 0; toasts = 0;
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve };
            kids.Toast += (msg, secs) => toasts++;
        }

        double t;
        void Run(double secs) { for (double s = 0; s < secs; s += .05) { t += .05; kids.Update(.05, t); } }

        bool NearHouse(Kids.Kid h, Building b) => h.X > b.I - 2 && h.X < b.I + 4 && h.Z > b.J - 2 && h.Z < b.J + 4;

        [Test]
        public void ChildrenOfUpgradedHouses()
        {
            var h = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 1, Style = "cottage" };
            sites.List.Add(h); sites.IndexBuildings();
            Assert.AreEqual(Kids.KID_N, kids.List.Count);
            Run(3);
            Assert.AreEqual(0, kids.WithHome(), "a first-level house has none");
            Assert.AreEqual(0, toasts);

            h.Lvl = 2;
            Run(3);
            Assert.AreEqual(1, kids.WithHome());
            var k0 = kids.List.First(q => q.B != null);
            Assert.AreSame(h, k0.B); Assert.IsTrue(k0.Ok);
            Assert.AreEqual(1, toasts); Assert.IsTrue(folk.ChronKeys.Contains("kid1"));
            Assert.IsTrue(k0.Shown); Assert.That(k0.Grow, Is.GreaterThan(.01));
            Assert.IsTrue(NearHouse(k0, h), "by its house");
            Assert.IsTrue(kids.Land(land.Idx((int)System.Math.Floor(k0.X), (int)System.Math.Floor(k0.Z)), h), "on free land");
            Assert.AreEqual(Kids.KID_COL[k0.K], k0.Col);

            // runs about by the house for a while
            for (int k = 0; k < 20; k++)
            {
                Run(1);
                Assert.IsTrue(k0.St == "home" || k0.St == "walk"); Assert.IsTrue(NearHouse(k0, h));
                Assert.AreEqual(land.StandY(k0.X, k0.Z), k0.Gy, 1e-12); Assert.That(k0.Y - k0.Gy, Is.InRange(0.0, .07 + 1e-9));
            }
            Assert.AreEqual(1, toasts, "told once");

            // a third level: two
            h.Lvl = 3;
            Run(3);
            Assert.AreEqual(2, kids.WithHome());
            Assert.IsFalse(folk.ChronKeys.Contains("kid8"));

            // the evening: in at the door, shrinking away
            eve = .8;
            Run(25);
            foreach (var q in kids.List.Where(q => q.B != null))
            {
                Assert.AreEqual("in", q.St); Assert.IsFalse(q.Shown); Assert.AreEqual(0.0, q.Grow, 1e-12);
                Assert.AreEqual(h.I + 1, q.X, .6); Assert.AreEqual(h.J + 2.02, q.Z, .6);
            }
            // the morning: out again
            eve = 0;
            Run(25);
            foreach (var q in kids.List.Where(q => q.B != null)) { Assert.AreNotEqual("in", q.St); Assert.IsTrue(q.Shown); }

            // a festival: before the hall, cheering facing it
            folk.FestT = 60;
            Run(25);
            var hall = sites.Hall;
            foreach (var q in kids.List.Where(q => q.B != null))
            {
                Assert.AreEqual("fest", q.St);
                int c = Guide.CellAt(land, q.X, q.Z), i = c % land.W, j = c / land.W;
                Assert.That(j, Is.InRange(hall.J + 2, hall.J + 3)); Assert.That(i, Is.InRange(hall.I - 1, hall.I + 2));
                Assert.AreEqual(System.Math.Atan2(hall.I + 1 - q.X, hall.J + 1 - q.Z), q.Rot, 1e-9);
            }
            folk.FestT = 0;
            Run(10);
            foreach (var q in kids.List.Where(q => q.B != null)) Assert.AreNotEqual("fest", q.St);

            // back to the first level: no home
            h.Lvl = 1;
            Run(3);
            Assert.AreEqual(0, kids.WithHome());
            Assert.IsTrue(kids.List.All(q => !q.Shown));
        }
    }
}
