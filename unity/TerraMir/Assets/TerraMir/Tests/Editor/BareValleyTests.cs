// Step U887: a valley without wood is no dead end: the trees that stand are felled at a touch, and the wood comes up again (Core/Regrowth, Core/Meanwhile).
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BareValleyTests
    {
        LandShape land; Construction town; Folk folk; Meanwhile m; double t;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); t = 0; folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town, Zones = true, Shifts = true, Climbs = true }; town.Folk = folk; folk.Spawn(3); town.Stock.Wood = town.Stock.Coins = 0; m = new Meanwhile(town);
        }
        void Run(double seconds) { for (double s = 0; s < seconds; s += .1) { t += .1; folk.Update(.1, t); } }
        int Trees() { var reach = town.Reach(); int n = 0; for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_TREE && reach[c] != 0) n++; return n; }
        void Cut(int left) { var reach = town.Reach(); for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_TREE && reach[c] != 0 && --left < 0) land.Obj[c] = 0; }

        [Test]
        public void WithoutALogTreesAreFelledAtATouch([Values(false, true)] bool allAtWork)
        {
            if (allAtWork) { var hut = new Building { T = "gather", I = 2, J = 5, Done = true, Lvl = 1 }; town.List.Add(hut); foreach (var f in folk.People) f.Role = hut; }
            m.Update(0, "house"); Assert.AreEqual(Meanwhile.What.Fell, m.Now, "though the card's own step does not wait"); Assert.AreEqual("НЕТ ДЕРЕВА", m.Label); Assert.IsTrue(m.Fell()); m.Update(1, "house"); Assert.AreEqual(Meanwhile.What.None, m.Now, "they are at it"); Assert.AreEqual("ПОКА ЖДЁТЕ", m.Label);
            town.Stock.Coins = 99; folk.Called.Clear(); foreach (int c in folk.Fellable(4)) folk.Mark[c] = 0; m.Update(1.5, "house"); Assert.AreEqual((Meanwhile.What.Build, "lumber"), (m.Now, m.Kind), "logs for a lodge can be bought"); town.Stock.Coins = 0; Assert.IsTrue(m.Fell());
            Run(150); Assert.GreaterOrEqual(town.Stock.Wood, Construction.Kinds["lumber"].Wood); m.Update(2, "house"); Assert.AreEqual(Meanwhile.What.None, m.Now);
        }

        [Test]
        public void ALodgeWithoutPeopleComesFirst()
        {
            Assert.IsTrue(town.SuggestSpot("lumber", out int i, out int j)); town.Stock.Wood = 3; var hut = town.Place(i, j, "lumber"); Assert.IsNotNull(hut); town.Stock.Wood = 0; m.Update(0, "house"); Assert.AreEqual(Meanwhile.What.None, m.Now, "it is being built");
            hut.Done = true; m.Update(1, "house"); Assert.AreEqual(Meanwhile.What.Staff, m.Now); Assert.AreSame(hut, m.At); Assert.IsTrue(folk.AddWorker(hut, 2)); m.Update(2, "house"); Assert.AreEqual(Meanwhile.What.None, m.Now);
        }

        [Test]
        public void AThinWoodComesUpAgain()
        {
            Cut(0); Assert.AreEqual(0, Trees()); folk.Climbs = false; Run(60); Assert.AreEqual(0, Trees(), "on the page it stays bare"); folk.Climbs = true; m.Update(0, "house"); Assert.AreEqual(Meanwhile.What.None, m.Now, "nothing to fell"); Run(420); int n = Trees(); Assert.GreaterOrEqual(n, 20);
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_TREE && town.Reach()[c] != 0) { Assert.IsFalse(folk.Kept(c)); Assert.AreEqual(0, land.Bld[c]); break; }
            m.Update(1, "house"); Assert.AreEqual(Meanwhile.What.Fell, m.Now);
        }
    }
}
