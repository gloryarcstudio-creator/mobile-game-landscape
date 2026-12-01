// Checks the bath house of step U66 against the running prototype: the places at 14,16 (two at a time inside, the
// second a little to the side); three puffs of steam at the door as each goes in, where banSteam puts them; the chimney
// smoking every .55 s from where updateBanya puts it while anyone is inside, and not once all are out.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BanyaTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Banya ban; Smoke sm;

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
            sm = new Smoke { Wind = new Wind { A = 0, S = .5 } };
            ban = new Banya(folk, land, lands) { Smoke = sm };
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        int Started() => sm.List.Count(p => p.A == 0);

        [Test]
        public void TheBathHouse()
        {
            int c = Put(14, 16, Folk.T_BANYA);
            Assert.IsTrue(Folk.RestKind(Folk.T_BANYA));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_BANYA));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Ban);
            // the first a little left of the middle, facing as the house does
            Assert.AreEqual(14.4, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12); Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(13.0, 20.0));
            // three puffs of steam at the door (banLocal(c, .13, .33), warped), one over the other
            Assert.AreEqual(3, Started());
            for (int q = 0; q < 3; q++)
            {
                var p = sm.List[1 + q];
                Assert.AreEqual(14.717010677292144, p.X, .05 + 1e-6); Assert.AreEqual(16.35555705933304, p.Z, 1e-6);
                Assert.AreEqual(1.2000000476837158 + .3 + q * .08, p.Y, 1e-6);
                Assert.That(p.L, Is.InRange(1.4, 2.0));
            }
            // the second to the other side; a third is turned away
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsTrue(g.Rest && g.Ban);
            Assert.AreEqual(14.62, g.X, 1e-9); Assert.AreEqual(16.42, g.Z, 1e-9);
            Assert.AreEqual(6, Started());
            var h = folk.People[2];
            SitAt(h, c);
            Assert.IsFalse(h.Rest, "two at a time");
            Assert.AreEqual(2, ban.Inside(c));

            // the chimney (banLocal(c, -.19, -.1), warped, .8 over the ground) every .55 s while anyone is inside
            ban.Update(.1);
            Assert.AreEqual(7, Started());
            var s = sm.List[7];
            Assert.AreEqual(14.289725961845514, s.X, 1e-6); Assert.AreEqual(2.0000000476837158, s.Y, 1e-6); Assert.AreEqual(16.649945243138582, s.Z, 1e-6);
            Assert.AreEqual(2.4, s.L, 1e-12);
            ban.Update(.25); ban.Update(.25);
            Assert.AreEqual(7, Started());
            ban.Update(.1);
            Assert.AreEqual(8, Started());
            folk.EndRest(f);
            Assert.IsFalse(f.Ban);
            ban.Update(.6);
            Assert.AreEqual(9, Started(), "one is still inside");
            folk.EndRest(g);
            ban.Update(1);
            Assert.AreEqual(9, Started(), "no smoke from an empty bath house");
        }
    }
}
