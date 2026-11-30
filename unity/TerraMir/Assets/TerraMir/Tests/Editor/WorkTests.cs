// Checks workplaces (step U12) by the prototype's rules: a finished woodcutters' lodge or gatherers' hut takes a
// free resident as its worker, woodcutters fell grown trees nearby and bring wood, gatherers pick bushes and bring
// food, felled trees come back as saplings and grow, picked bushes fill again, and a full store stops the work.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WorkTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; List<string> said;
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
            said = new List<string>(); sites.Toast += (m, bad) => said.Add(m); folk.Toast += (m, bad) => said.Add(m);
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building BuildAt(string kind)
        {
            Assert.IsTrue(sites.SuggestSpot(kind, out int i, out int j));
            var b = sites.Place(i, j, kind);
            Assert.IsNotNull(b);
            Assert.IsTrue(Run(() => b.Done, 60), kind + " built");
            return b;
        }

        [Test]
        public void AFinishedLodgeTakesAWorker()
        {
            var b = BuildAt("lumber");
            Assert.AreEqual("Готово: Дом лесорубов. Работников: 1", said.Last());
            Assert.AreEqual(1, folk.WorkersOf(b));
            Assert.AreEqual(4, folk.FreeFolk());
            Assert.AreEqual("Работники 1 из 2 · свободны 4. Улучшение, +1 работник: Дерево 7", sites.Info(b));
        }

        [Test]
        public void WoodcuttersFellTreesAndReplant()
        {
            var b = BuildAt("lumber");
            var cutter = folk.People.First(f => f.Role == b);
            int wood = works.Stock.Wood;
            Assert.IsTrue(Run(() => cutter.JobKind == "chop" && cutter.State == "work", 20), "a woodcutter goes to a tree");
            int tree = cutter.JobC;
            Assert.AreEqual(Flora.T_TREE, land.Obj[tree]);
            Assert.LessOrEqual(System.Math.Max(System.Math.Abs(tree % land.W - b.I), System.Math.Abs(tree / land.W - b.J)), 10, "within 10 cells");
            Assert.IsTrue(Run(() => land.Obj[tree] == 0, 18), "felled in 17 s");
            Assert.That(folk.RegrowT[tree], Is.InRange(25f, 40f), "replanted: 26..40 s");
            Assert.AreEqual("wood", cutter.CarryR);
            Assert.IsTrue(Run(() => works.Stock.Wood == wood + 2, 60), "wood +2 in the store");
            Assert.IsTrue(Run(() => land.Obj[tree] == Flora.T_TREE, 45), "a sapling comes back");
            Assert.That(folk.GrowS[tree], Is.InRange(.12f, .2f));
            Assert.IsTrue(Run(() => folk.GrowS[tree] >= 1, 20), "grown in 18 s");
        }

        [Test]
        public void GatherersPickBushesThatFillAgain()
        {
            var b = BuildAt("gather");
            var picker = folk.People.First(f => f.Role == b);
            int food = works.Stock.Food;
            Assert.IsTrue(Run(() => picker.JobKind == "pick" && picker.State == "work", 20), "a gatherer goes to a bush");
            int bush = picker.JobC;
            Assert.IsTrue(Run(() => land.Obj[bush] == Flora.T_BUSH_EMPTY, 6), "picked in 5 s");
            Assert.That(folk.BushT[bush], Is.InRange(25f, 34f));
            Assert.IsTrue(Run(() => works.Stock.Food == food + 2, 60), "food +2");
            Assert.IsTrue(Run(() => land.Obj[bush] == Flora.T_BUSH, 40), "berries again");
        }

        [Test]
        public void WorkersComeAndGo()
        {
            var b = BuildAt("gather");
            Assert.IsTrue(folk.AddWorker(b, Construction.MaxW(b)));
            Assert.AreEqual(2, folk.WorkersOf(b));
            Assert.IsFalse(folk.AddWorker(b, Construction.MaxW(b)), "two at most");
            Assert.AreEqual(3, folk.FreeFolk());
            Assert.IsTrue(folk.RemoveWorker(b));
            Assert.AreEqual(1, folk.WorkersOf(b));
            Assert.AreEqual(4, folk.FreeFolk());
        }

        [Test]
        public void AFullStoreStopsTheWork()
        {
            Assert.IsTrue(sites.SuggestSpot("lumber", out int i, out int j));
            var b = sites.Place(i, j, "lumber");
            works.Stock.Wood = Folk.STORE_BASE;   // full before the lodge opens
            Assert.IsTrue(Run(() => b.Done, 60));
            Assert.IsTrue(folk.FullOf("lumber"));
            Assert.AreEqual("Работники 1 из 2 · свободны 4 · склад полон. Улучшение, +1 работник: Дерево 7", sites.Info(b));
            var cutter = folk.People.First(f => f.Role == b);
            Run(() => false, 10);
            Assert.AreNotEqual("chop", cutter.JobKind, "nobody fells trees into a full store");
        }

        [Test]
        public void PanelLinesAreThePrototypes()
        {
            Assert.AreEqual("Руины. Восстановление: Доски 10 · Камень 6", sites.Info(sites.List.First(x => x.T == "mill")));
            Assert.AreEqual("Руины. Восстановление: Дерево 6 · Доски 10", sites.Info(sites.List.First(x => x.T == "oldq")));
            var h = sites.Place(15, 13, "house");
            Assert.AreEqual("Строится: 0%", sites.Info(h));
            Assert.IsTrue(Run(() => h.Done, 60));
            Assert.AreEqual("Свободные места для новосёлов · 2 места · Улучшить: Дерево 6", sites.Info(h));
        }

        [Test]
        public void SaplingsAreDrawnSmall()
        {
            int c = Enumerable.Range(0, land.N).First(x => land.Obj[x] == Flora.T_TREE && land.Region[x] == 0);
            folk.GrowS[c] = .12f;
            var all = Flora.Build(land, lands, null, folk.GrowS);
            var p = all.Values.SelectMany(v => v).First(x => x.Cell == c);
            var full = Flora.Place(land, c, 1);
            Assert.AreEqual(full.Scale * .12, p.Scale, 1e-6);
        }
    }
}
