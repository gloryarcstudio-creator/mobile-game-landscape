// Checks upgrades (step U16) against the running prototype: «Улучшить» on a woodcutters' lodge costs 7 wood, lets
// its worker go while it is rebuilt and takes them back with room for one more («Улучшено: …»); a house gets an
// attic for 6 wood («Дом с мансардой», 4 places); the house panel names the newcomers who live there
// (settlePeople, homePeople), and the homes are kept when another house gets room and through a save.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class UpgradeTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; List<string> said;
        double t;

        [SetUp]
        public void SetUp() { (land, lands, works, sites, folk) = NewGame(); said = new List<string>(); sites.Toast += (m, bad) => said.Add(m); t = 0; works.Stock.Wood = 30; }

        static (LandShape, Lands, Earthworks, Construction, Folk) NewGame()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            var land = LandShape.FromWorld(w);
            var lands = Lands.FromWorld(w, land);
            var works = new Earthworks(land, lands, new LandSurface(land));
            var sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            var folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            return (land, lands, works, sites, folk);
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Build(string kind, int i = -1, int j = -1)
        {
            if (i < 0) Assert.IsTrue(sites.SuggestSpot(kind, out i, out j));
            var b = sites.Place(i, j, kind);
            Assert.IsNotNull(b, kind);
            Assert.IsTrue(Run(() => b.Done, 60), kind + " built");
            return b;
        }

        [Test]
        public void TheLodgeTakesOneWorkerMore()
        {
            var b = Build("lumber");
            CollectionAssert.AreEqual(new[] { 7, 0, 0 }, Construction.UpCost(b));
            int wood = works.Stock.Wood;
            Assert.IsTrue(sites.Upgrade(b));
            Assert.AreEqual(wood - 7, works.Stock.Wood);
            Assert.AreEqual("Перестройка начата", said.Last());
            Assert.AreEqual(2, b.Lvl); Assert.IsFalse(b.Done); Assert.AreEqual(0, b.Prog);
            Assert.AreEqual(1, b.KeepW, "keepW: its worker comes back");
            Assert.AreEqual(0, folk.WorkersOf(b));
            Assert.AreEqual("Строится: 0%", sites.Info(b));
            Assert.IsNull(Construction.UpCost(b), "nothing to upgrade while it is rebuilt");
            Assert.AreEqual("bld_lumber2", Construction.MeshName(b.T, b.I, b.J, b.Lvl));

            Assert.IsTrue(Run(() => b.Done, 60), "rebuilt");
            Assert.AreEqual("Улучшено: Дом лесорубов. Работников: 1", said.Last());
            Assert.AreEqual(3, Construction.MaxW(b));
            Assert.AreEqual(1, folk.WorkersOf(b));
            Assert.AreEqual("Работники 1 из 3 · свободны 4", sites.Info(b), "no second upgrade");
            Assert.IsTrue(folk.AddWorker(b, Construction.MaxW(b)));
            Assert.IsTrue(folk.AddWorker(b, Construction.MaxW(b)));
            Assert.IsFalse(folk.AddWorker(b, Construction.MaxW(b)), "three at most");
        }

        [Test]
        public void TheGatherersHutCostsSix()
        {
            var b = Build("gather");
            Assert.AreEqual("Работники 1 из 2 · свободны 4. Улучшение, +1 работник: Дерево 6", sites.Info(b));
            works.Stock.Wood = 2;
            Assert.IsFalse(sites.Upgrade(b));
            Assert.AreEqual("Не хватает дерева: нужно 6, есть 2", said.Last());
            Assert.AreEqual(1, b.Lvl); Assert.IsTrue(b.Done);
            Assert.AreEqual(1, folk.WorkersOf(b), "the worker stays");
        }

        [Test]
        public void AHouseGetsAnAttic()
        {
            works.Stock.Food = 0;   // no newcomers in this one
            var h = Build("house", 15, 13);
            Assert.AreEqual("Дом с крыльцом", Construction.DisplayName(h));
            Assert.AreEqual("Свободные места для новосёлов · 2 места · Улучшить: Дерево 6", sites.Info(h));
            Assert.AreEqual(7, sites.PopCap());
            Assert.IsTrue(sites.Upgrade(h));
            Assert.AreEqual("Дом с крыльцом", Construction.DisplayName(h), "B.house.name while it is rebuilt");
            Assert.AreEqual(7, sites.PopCap(), "2 × (lvl − 1) while it is rebuilt");
            StringAssert.StartsWith("bld_house2_v", Construction.MeshName(h.T, h.I, h.J, h.Lvl));
            Assert.IsTrue(Run(() => h.Done, 60));
            Assert.AreEqual("Дом с мансардой", Construction.DisplayName(h));
            Assert.AreEqual("Свободные места для новосёлов · 4 места", sites.Info(h));
            Assert.AreEqual(9, sites.PopCap());
            Assert.IsNull(Construction.UpCost(h));
        }

        [Test]
        public void NewcomersLiveInTheFirstHouseWithRoom()
        {
            works.Stock.Food = 20;
            var a = Build("house", 15, 13);
            Assert.IsTrue(sites.SuggestSpot("house", out int i, out int j));
            var b = Build("house", i, j);
            Assert.IsTrue(Run(() => folk.People.Count == 9, 80), "four newcomers");
            Assert.AreEqual("Живут: Матвей, Вера · 2 места · Улучшить: Дерево 6", sites.Info(a));
            Assert.AreEqual("Живут: Яков, Нина · 2 места · Улучшить: Дерево 6", sites.Info(b));

            // the first house gets room for more: nobody moves
            Assert.IsTrue(sites.Upgrade(a));
            Assert.IsTrue(Run(() => a.Done, 60));
            Assert.AreEqual("Живут: Яков, Нина · 2 места · Улучшить: Дерево 6", sites.Info(b));
            Assert.AreEqual("Живут: Матвей, Вера · 4 места", sites.Info(a));

            // and the homes come back from a save
            string json = JsonUtility.ToJson(SaveGame.Capture(land, lands, works, sites, folk));
            var (land2, lands2, works2, sites2, folk2) = NewGame();
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land2, lands2, works2, sites2, folk2));
            var a2 = sites2.List[sites.List.IndexOf(a)]; var b2 = sites2.List[sites.List.IndexOf(b)];
            Assert.AreEqual(2, a2.Lvl);
            Assert.AreEqual("Дом с мансардой", Construction.DisplayName(a2));
            Assert.AreEqual("Живут: Матвей, Вера · 4 места", sites2.Info(a2));
            Assert.AreEqual("Живут: Яков, Нина · 2 места · Улучшить: Дерево 6", sites2.Info(b2));
        }

        [Test]
        public void NamesAreThePrototypes()
        {
            Assert.AreEqual("Мила", Folk.Name(0));
            Assert.AreEqual("Матвей", Folk.Name(5));
            Assert.AreEqual("Игнат", Folk.Name(27));
            Assert.AreEqual("Мила 2", Folk.Name(28));
            Assert.AreEqual("Тихон 3", Folk.Name(57));
        }
    }
}
