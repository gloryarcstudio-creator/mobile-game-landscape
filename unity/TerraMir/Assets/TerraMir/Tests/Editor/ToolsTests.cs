// Checks the tools workshop (step U40) by the prototype's B.tools: it opens with a sawmill and a quarry, stands once,
// says «Мастерская готова» when finished and «Работает: …» in its panel, and while it works every job's time
// (WORK_T in arrive 'work') is a quarter shorter: the stonecutter's 8 s become 6.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ToolsTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; double t; List<string> said;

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
            works.Stock.Wood = 30; works.Stock.Stone = 0;
            said = new List<string>();
            sites.Toast += (m, bad) => said.Add(m);
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        [Test]
        public void ItNeedsASawmillAndAQuarry()
        {
            var d = Construction.Kinds["tools"];
            Assert.AreEqual("Мастерская инструментов", d.Name);
            CollectionAssert.AreEqual(new[] { 0, 4, 4, 0 }, new[] { d.Wood, d.Planks, d.Stone, d.Max });
            Assert.AreEqual(6, d.Time);
            Assert.IsTrue(d.One);
            Assert.AreEqual("С хорошими инструментами любая работа идёт на четверть быстрее.", d.Desc);
            Assert.AreEqual("Доски 4 · Камень 4", Construction.CostText("tools"));
            CollectionAssert.Contains(Construction.Menu, "tools");
            Assert.IsTrue(sites.SuggestSpot("tools", out int i, out int j));
            Assert.AreEqual(new[] { 15, 13 }, new[] { i, j }, "suggestSpot('tools') in a new game");
            Assert.AreEqual("Нужны лесопилка и каменоломня", sites.LockReason("tools"));
            sites.List.Add(new Building { T = "sawmill", I = 8, J = 20, Done = true, Prog = 1 });
            Assert.AreEqual("Нужны лесопилка и каменоломня", sites.LockReason("tools"));
            sites.List.Add(new Building { T = "quarry", I = 10, J = 20, Done = true, Prog = 1 });
            Assert.AreEqual("", sites.LockReason("tools"));

            var b = new Building { T = "tools", I = 15, J = 13 };
            sites.List.Add(b); sites.IndexBuildings();
            Assert.AreEqual("Уже построено", sites.LockReason("tools"));
            Assert.IsFalse(sites.WorksAs("tools"), "not while it is being built");
            sites.Finish(b);
            Assert.AreEqual("Мастерская готова: любая работа теперь идёт быстрее", said.Last());
            Assert.IsTrue(sites.WorksAs("tools"));
            Assert.AreEqual("Работает: любая работа идёт на четверть быстрее", sites.Info(b));
            Assert.IsNull(Construction.UpCost(b), "no upgrade");
            Assert.AreEqual("bld_tools", Construction.MeshName("tools", 15, 13, 1));
            var set = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text);
            Assert.AreEqual(744, set.meshes.First(m => m.name == "bld_tools").n);
        }

        [Test]
        public void EveryJobIsAQuarterShorter()
        {
            sites.List.Add(new Building { T = "tools", I = 8, J = 20, Done = true, Prog = 1 });
            var q = new Building { T = "quarry", I = 15, J = 12 };
            sites.List.Add(q); sites.IndexBuildings();
            sites.Finish(q);
            var f = folk.People.First(p => p.Role == q);
            Assert.IsTrue(Run(() => f.JobKind == "mine" && f.State == "work", 40), "to the rock");
            Assert.IsFalse(Run(() => f.CarryR == "stone", 5.8), "6 s of work instead of 8");
            Assert.IsTrue(Run(() => f.CarryR == "stone", .5));
            Assert.AreEqual(2, f.CarryN);
        }
    }
}
