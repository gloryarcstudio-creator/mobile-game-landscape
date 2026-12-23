// Step U677: the free residents walk home, to the neighbours and to the town's buildings (Core/HomeWalks).
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HomeWalksTests
    {
        // two houses; residents 5 and 6 live in the first and the second
        static HomeWalks Rig(out SceneRig rig)
        {
            rig = new SceneRig(new[] { 9, 9 }, new[] { 17, 16 }); var folk = rig.folk; folk.Zones = true;
            folk.People.Add(new Folk.Person { X = 14.5, Z = 13.5, Wait = 0 }); folk.People.Add(new Folk.Person { X = 14.5, Z = 13.5, Wait = 0 }); folk.Homes[5] = "9,9"; folk.Homes[6] = "17,16";
            var w = new HomeWalks(rig.land, rig.lands, rig.sites, folk); folk.Strolls = w.Stroll; return w;
        }
        static double Off(Folk.Person f, Building b) => TerraMath.JsHypot(b.I + 1 - f.X, b.J + 1 - f.Z);

        [Test]
        public void EachHasAHome()
        {
            var w = Rig(out var rig); var L = rig.folk.People;
            Assert.IsNull(w.Home(L[0])); Assert.AreEqual(9, w.Home(L[5]).I); Assert.AreEqual(17, w.Home(L[6]).I);
            rig.folk.Homes[5] = "1,1"; Assert.IsNull(w.Home(L[5])); rig.folk.Homes[5] = ""; Assert.IsNull(w.Home(L[5]));
        }

        [Test]
        public void HomeInTheRain()
        {
            var w = Rig(out var rig); var f = rig.folk.People[5]; w.Rain = () => true;
            Assert.IsFalse(w.Stroll(f)); Assert.AreEqual("idle", f.State);          // the first time only its hour is set
            w.Update(41); Assert.IsTrue(w.Stroll(f)); Assert.AreEqual("walk", f.State); Assert.AreEqual("идёт домой", f.Stroll); Assert.AreEqual(1, w.Walks);
            Assert.AreEqual("идёт домой", new Doings(rig.land, rig.sites, rig.folk, null).Now(f));
            for (int k = 0; k < 400 && f.State == "walk"; k++) rig.folk.Update(.05, k * .05);
            Assert.AreEqual("idle", f.State); Assert.AreEqual("idle", f.Next); Assert.Less(Off(f, w.Home(f)), 3); Assert.IsTrue(rig.folk.SceneFree(f));
            w.Update(200); Assert.IsFalse(w.Stroll(f));                              // at home, and it rains
        }

        [Test]
        public void NobodyGoesFarFromTheWork()
        {
            var w = Rig(out var rig); var f = rig.folk.People[5]; int longest = 0, longer = 0;
            foreach (bool work in new[] { true, false })
            {
                rig.sites.List[rig.sites.List.Count - 1].Done = !work;
                for (int n = 0; n < 300; n++)
                {
                    f.State = "idle"; f.Next = "idle"; f.X = 6.5 + n % 14; f.Z = 7.5 + n % 9; if (!rig.folk.CanStep(rig.folk.CellOf(f), rig.folk.CellOf(f))) continue;
                    w.Update(130); if (!w.Stroll(f)) continue; if (work) longest = System.Math.Max(longest, f.Path.Count); else longer = System.Math.Max(longer, f.Path.Count);
                }
            }
            Assert.LessOrEqual(longest, HomeWalks.NEAR); Assert.Greater(longest, 3); Assert.LessOrEqual(longer, HomeWalks.FAR); Assert.Greater(w.Walks, 100);
        }

        [Test]
        public void ALoadedTownIsAtHome()
        {
            var w = Rig(out var rig); var L = rig.folk.People; double x = L[0].X; Assert.AreEqual(2, w.AtHome());
            Assert.Less(Off(L[5], w.Home(L[5])), 3); Assert.Less(Off(L[6], w.Home(L[6])), 3); Assert.AreEqual(x, L[0].X);
            foreach (int k in new[] { 5, 6 }) Assert.IsTrue(rig.land.Bld[rig.folk.CellOf(L[k])] == 0 && rig.land.Heights[rig.folk.CellOf(L[k])] >= 2);
        }

        [Test]
        public void ANewcomerTakesARoom()
        {
            var w = Rig(out var rig); var f = new Folk.Person { X = 14.5, Z = 13.5, Wait = 0 }; for (int k = 0; k < 2; k++) rig.folk.People.Add(new Folk.Person { X = 14.5, Z = 13.5, Wait = 0 }); rig.folk.People.Add(f);
            rig.sites.Folk = rig.folk; Assert.IsNull(w.Home(f)); w.Stroll(f); w.Update(41); w.Stroll(f); Assert.IsNotNull(w.Home(f));   // level 2: four in each house
        }

        [Test]
        public void WhereTheyGo()
        {
            var w = Rig(out var rig); var f = rig.folk.People[6]; var said = new HashSet<string>();
            for (int n = 0; n < 300; n++) { f.State = "idle"; f.Next = "idle"; f.X = 14.5; f.Z = 13.5; w.Update(130); if (w.Stroll(f)) said.Add(f.Stroll); }
            Assert.IsTrue(said.Contains("идёт домой") || said.Contains("идёт в гости к соседям"), string.Join("; ", said)); foreach (string s in said) StringAssert.StartsWith("идёт ", s);
            var g = rig.folk.People[0]; g.X = 5.5; said.Clear(); w.Eve = () => 1; w.Update(200); w.Stroll(g); w.Update(200); if (w.Stroll(g)) Assert.AreEqual("идёт к ратуше", g.Stroll);
        }
    }
}
