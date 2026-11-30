// Checks restoring the ruins (step U26) by the prototype's restoreRuin, finishBuilding, worksAs, deposit, comfort,
// popCap and tickWorld: «Восстановить» pays B[t].restore and turns the ruin into a site the residents restore in
// time × BUILD_K s; a forgotten place on a new land needs a way there; the restored mill, old quarry, forest lodge
// and apiary give one more with each delivery; the garden house makes the orchards bear fruit; the watchtower and
// the manor make room, the pavilion, terem and bird station make the houses cozier; a restoration is saved.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RuinTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; double t; List<string> said;

        [SetUp]
        public void SetUp()
        {
            (land, lands, works, sites, folk) = NewGame();
            said = new List<string>();
            sites.Toast += (m, bad) => said.Add(m);
            t = 0;
        }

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
            works.Stock.Wood = 40; works.Stock.Stone = 0; works.Stock.Food = 0;
            return (land, lands, works, sites, folk);
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Ruin(string kind) => sites.List.Find(b => b.T == kind && b.Ruin);

        // a place restored at once (the residents' work left out)
        Building Restored(string kind)
        {
            var b = sites.List.Find(x => x.T == kind);
            b.Ruin = false; b.Done = false; b.Prog = 1;
            sites.Finish(b);
            return b;
        }

        Building Finished(string kind)
        {
            Assert.IsTrue(sites.SuggestSpot(kind, out int i, out int j), kind);
            var b = sites.Place(i, j, kind);
            Assert.IsNotNull(b, kind);
            b.Prog = 1; sites.Finish(b);
            return b;
        }

        [Test]
        public void TheMillIsRestoredByTheResidents()
        {
            var m = Ruin("mill");
            Assert.AreEqual(1, sites.List.IndexOf(m), "the first ruin of a new game");
            Assert.AreEqual("Руины. Восстановление: Доски 10 · Камень 6", sites.Info(m));
            works.Stock.Stone = 6;
            Assert.IsFalse(sites.Restore(m));
            Assert.AreEqual("Не хватает досок: нужно 10, есть 0", said.Last());
            Assert.IsTrue(m.Ruin);
            works.Stock.Planks = 12;
            Assert.IsTrue(sites.Restore(m));
            Assert.AreEqual(new[] { 40, 2, 0 }, new[] { works.Stock.Wood, works.Stock.Planks, works.Stock.Stone });
            Assert.IsFalse(m.Ruin); Assert.IsFalse(m.Done); Assert.AreEqual(0, m.Prog);
            Assert.AreEqual("Восстановление начато", said.Last());
            Assert.AreEqual("Строится: 0%", sites.Info(m));
            Assert.IsFalse(sites.Restore(m), "only a ruin");
            Assert.IsFalse(sites.WorksAs("mill"));
            Assert.IsTrue(Run(() => m.Done, 60), "the residents restore it in 8 × 1.5 s of work");
            Assert.That(t, Is.GreaterThan(6), "two builders at most");
            Assert.AreEqual("Мельница снова работает: каждая доставка еды даёт на 1 больше", said.Last());
            Assert.AreEqual("Работает: каждая доставка еды даёт на 1 больше", sites.Info(m));
            Assert.AreEqual("Старая мельница", Construction.DisplayName(m));
            Assert.IsTrue(sites.WorksAs("mill"));
            Assert.IsNull(Construction.UpCost(m));
        }

        [Test]
        public void AForgottenPlaceNeedsAWayThere()
        {
            works.Stock.Wood = 99; works.Stock.Planks = 99; works.Stock.Stone = 99;
            var fort = Ruin("fort");
            Assert.IsFalse(sites.Restore(fort), "the mountain fortress on land 2: no way there");
            Assert.AreEqual(Construction.NoWayText, said.Last());
            Assert.IsTrue(fort.Ruin);
            Assert.AreEqual(99, works.Stock.Planks);
            Assert.IsTrue(sites.Restore(Ruin("manor")), "the residents can walk to the manor (bReached in the prototype)");
            Assert.AreEqual(new[] { 75, 77, 85 }, new[] { works.Stock.Wood, works.Stock.Planks, works.Stock.Stone });
            Assert.IsTrue(sites.Restore(Ruin("garden")), "an old ruin does not ask");
        }

        [Test]
        public void RestoredPlacesGiveOneMore()
        {
            var got = new List<(string r, int n)>();
            folk.Gained += (f, r, n) => got.Add((r, n));
            Restored("mill");
            Finished("gather");
            Assert.IsTrue(Run(() => got.Any(x => x.r == "food"), 60));
            Assert.AreEqual(Folk.GAIN_BUSH + 1, got.First(x => x.r == "food").n, "the mill: +1 food");
            Assert.AreEqual(Folk.GAIN_BUSH + 1, works.Stock.Food);
            Restored("apiary");
            got.Clear();
            Assert.IsTrue(Run(() => got.Any(x => x.r == "food"), 60));
            Assert.AreEqual(Folk.GAIN_BUSH + 2, got.First(x => x.r == "food").n, "and the apiary: +1 for the gatherers");

            Restored("lodge");
            Finished("lumber");
            Assert.IsTrue(Run(() => got.Any(x => x.r == "wood"), 90));
            Assert.AreEqual(Folk.GAIN_TREE + 1, got.First(x => x.r == "wood").n, "the forest lodge: +1 wood");

            Restored("oldq");
            int rock = folk.BfsPath(land.Idx(11, 12), c => land.Obj[c] == Flora.T_BOULDER).Last();   // the nearest boulder (FolkTests)
            Assert.AreEqual(Flora.T_BOULDER, land.Obj[rock]);
            folk.ToggleMark(rock);
            Assert.IsTrue(Run(() => got.Any(x => x.r == "stone"), 60));
            Assert.AreEqual(Folk.GAIN_ROCK + 1, got.First(x => x.r == "stone").n, "the old quarry: +1 stone");
        }

        [Test]
        public void TheGardenHouseMakesTheOrchardsBearFruit()
        {
            var orchard = Enumerable.Range(0, land.N).Where(c => land.Obj[c] == Flora.T_ORCHARD).ToList();
            Assert.IsNotEmpty(orchard);
            Run(() => false, 12);
            Assert.IsTrue(orchard.All(c => land.Obj[c] == Flora.T_ORCHARD), "no fruit while the garden house is a ruin");
            Restored("garden");
            Assert.AreEqual("Сад ожил: постройте рядом хижину собирателя, чтобы собирать фрукты", said.Last());
            Assert.IsTrue(orchard.All(c => folk.BushT[c] >= 2 && folk.BushT[c] <= 10), "fruit in 2..10 s");
            Run(() => false, 11);
            Assert.IsTrue(orchard.All(c => land.Obj[c] == Flora.T_FRUIT));
            Assert.AreEqual("Сад плодоносит: фрукты собирают собиратели", sites.Info(sites.List.Find(b => b.T == "garden")));
        }

        [Test]
        public void RoomAndComfort()
        {
            int cap = sites.PopCap();
            Restored("tower");
            Assert.AreEqual("Смотровая башня стоит: в поселении есть место ещё для 2 жителей", said.Last());
            Assert.AreEqual(cap + 2, sites.PopCap());
            Restored("manor");
            Assert.AreEqual("Старая усадьба восстановлена. В усадьбе снова живут: в поселении есть место ещё для 4 жителей", said.Last());
            Assert.AreEqual(cap + 6, sites.PopCap());
            Restored("pavil");
            Assert.AreEqual(0, sites.Comfort(), "comfort needs a house");
            var h = sites.Place(15, 13, "house"); Assert.IsNotNull(h); h.Prog = 1; sites.Finish(h);
            Assert.AreEqual(2, sites.Comfort(), "the pavilion");
            Restored("terem");
            Assert.AreEqual("Старый терем восстановлен. В тереме снова собираются по вечерам: уют поселения +3", said.Last());
            Restored("birdst");
            Assert.AreEqual(7, sites.Comfort());
            Assert.IsTrue(sites.VeryCozy());
            Assert.AreEqual(cap + 6 + 2 + 1, sites.PopCap(), "the house, and one more in it when very cozy");
        }

        [Test]
        public void TheGoalAndTheDeedOfTheRuins()
        {
            var jr = new Journal(land, lands, works, sites, folk);
            works.Stock.Planks = 30; works.Stock.Stone = 20;
            Assert.IsFalse(jr.Goals[9].D());
            Assert.IsTrue(sites.Restore(Ruin("mill")));
            Assert.IsFalse(jr.Goals[9].D(), "the garden house is still a ruin");
            Assert.IsTrue(sites.Restore(Ruin("garden")));
            Assert.IsTrue(jr.Goals[9].D(), "«Восстановите руины»: both are being restored");
            Restored("light"); Restored("pavil");
            Assert.AreEqual("Восстановите три забытых места: маяк, беседку и смотровую башню", jr.Deeds[13].T);
            Assert.AreEqual(2, jr.Deeds[13].V());
            Restored("manor");
            Assert.AreEqual(1, jr.Deeds[22].V(), "«Восстановите забытые места новых земель»");
        }

        [Test]
        public void ARestorationIsSaved()
        {
            works.Stock.Planks = 10; works.Stock.Stone = 6;
            var m = Ruin("mill");
            Assert.IsTrue(sites.Restore(m));
            m.Prog = .4;
            Restored("pavil");
            var json = JsonUtility.ToJson(SaveGame.Capture(land, lands, works, sites, folk));
            var (land2, lands2, works2, sites2, folk2) = NewGame();
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land2, lands2, works2, sites2, folk2));
            var m2 = sites2.List[1];
            Assert.AreEqual("mill", m2.T);
            Assert.IsFalse(m2.Ruin); Assert.IsFalse(m2.Done); Assert.AreEqual(.4, m2.Prog, 1e-6);
            Assert.IsTrue(sites2.WorksAs("pavil"));
            Assert.IsTrue(sites2.List.Find(b => b.T == "garden").Ruin);
        }
    }
}
