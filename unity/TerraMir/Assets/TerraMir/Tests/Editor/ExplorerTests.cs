// Checks the house of explorers (step U31) by the prototype's B.explorer, lockReason, the explorers' job (edgeOfC,
// WORK_T.explore 12 s), discoverC and the panel's text: it needs the island found and 12 residents; its two
// explorers walk to a land cell next to the east land and, 12 s later, the clouds there part, the settlement gets 12
// stone and 4 planks and the explorers are free; without a way there they wait by their house.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ExplorerTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; double t; string said;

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
            folk.Toast += (m, bad) => said = m;
            works.Stock.Wood = 40; works.Stock.Planks = 20; works.Stock.Food = 0;
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Explorer()
        {
            lands.Found = true;
            folk.Spawn(12);
            Assert.AreEqual("", sites.LockReason("explorer"));
            Assert.IsTrue(sites.SuggestSpot("explorer", out int i, out int j));
            var b = sites.Place(i, j, "explorer");
            Assert.IsNotNull(b);
            b.Prog = 1; sites.Finish(b);
            return b;
        }

        [Test]
        public void ItNeedsTheIslandAndTwelveResidents()
        {
            var d = Construction.Kinds["explorer"];
            Assert.AreEqual("Дом исследователей", d.Name);
            Assert.AreEqual(new[] { 6, 12, 0, 2 }, new[] { d.Wood, d.Planks, d.Stone, d.Max });
            Assert.IsTrue(d.One);
            CollectionAssert.Contains(Construction.Menu, "explorer");
            Assert.AreEqual("Нужны открытый остров и 12 жителей", sites.LockReason("explorer"));
            lands.Found = true;
            Assert.AreEqual("Нужны открытый остров и 12 жителей", sites.LockReason("explorer"), "5 residents");
            folk.Spawn(12);
            Assert.AreEqual("", sites.LockReason("explorer"));
            lands.Found = false;
            Assert.AreEqual("Нужны открытый остров и 12 жителей", sites.LockReason("explorer"), "the island first");
        }

        [Test]
        public void TheEdgeOfTheEast()
        {
            // the prototype's edgeOfC in a new game: 196 cells, all but two of them under the clouds
            int n = 0;
            for (int c = 0; c < land.N; c++) if (folk.EdgeOfC(c)) n++;
            Assert.AreEqual(196, n);
            var open = Enumerable.Range(0, land.N).Where(c => folk.EdgeOfC(c) && lands.RegionC[c] == 0 && !lands.Hidden(c)).ToArray();
            CollectionAssert.AreEqual(new[] { 184, 185 }, open, "the two shallow cells at (44, 2) and (45, 2)");
            Assert.IsFalse(folk.EdgeOfC(land.Idx(sites.Hall.I, sites.Hall.J)));
        }

        [Test]
        public void TheExplorersOpenTheEast()
        {
            var b = Explorer();
            Assert.AreEqual(1, folk.WorkersOf(b), "finishBuilding staffs one");
            Assert.IsTrue(folk.AddWorker(b, Construction.MaxW(b)));
            Assert.AreEqual(2, folk.WorkersOf(b));
            Assert.AreEqual("Исследователи 2 из 2. Им нужен путь к земле на востоке: мост через пролив", sites.Info(b));
            Run(() => false, 3);
            Assert.IsFalse(lands.FoundC, "no way to the east yet: they wait");
            Assert.IsTrue(folk.People.Where(f => f.Role == b).All(f => f.JobKind != "explore"));

            // a filled cell at the clouds' edge, and one explorer standing on it
            int e = land.Idx(44, 2);
            land.Heights[e] = 2;
            var ex = folk.People.First(f => f.Role == b);
            ex.JobKind = null; ex.JobC = -1; ex.Path = null; ex.State = "idle"; ex.Wait = 0;
            ex.X = 44.5; ex.Z = 2.5;
            int stone = works.Stock.Stone, planks = works.Stock.Planks;
            Assert.IsTrue(Run(() => ex.JobKind == "explore", 2), "it starts exploring");
            Assert.AreEqual("work", ex.State);
            Assert.IsFalse(Run(() => lands.FoundC, 11.5), "12 s of work");
            Assert.IsTrue(Run(() => lands.FoundC, 1));
            Assert.AreEqual(Folk.FoundCText, said);
            Assert.AreEqual("Исследователи нашли дорогу: облака расходятся над скалистым нагорьем. Награда: 12 камня и 4 доски", said);
            Assert.AreEqual(stone + 12, works.Stock.Stone);
            Assert.AreEqual(planks + 4, works.Stock.Planks);
            Assert.AreEqual(0, folk.WorkersOf(b), "the explorers are free again");
            Assert.AreEqual("Все земли вокруг открыты", sites.Info(b));
            Assert.IsFalse(lands.Hidden(land.Idx(44, 3)), "the east is open");
            Run(() => false, 2);
            Assert.AreEqual(stone + 12, works.Stock.Stone, "once");
        }

        [Test]
        public void TheGoalOfTheJournal()
        {
            var jr = new Journal(land, lands, works, sites, folk);
            int g = System.Array.FindIndex(jr.Goals, x => x.T.StartsWith("Постройте дом исследователей"));
            Assert.That(g, Is.GreaterThan(0));
            Assert.IsFalse(jr.Goals[g].D());
            Explorer();
            Assert.IsTrue(jr.Goals[g].D(), "the house of explorers stands");
            Assert.IsFalse(jr.Goals[g + 1].D(), "the way to the east is the next goal");
            lands.FoundC = true;
            Assert.IsTrue(jr.Goals[g + 1].D());
        }
    }
}
