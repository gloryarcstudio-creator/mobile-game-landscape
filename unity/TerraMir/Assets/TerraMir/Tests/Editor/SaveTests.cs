// Checks saving and loading (step U14) by the prototype's save() and load(): a played game written to JSON and
// read into a fresh world comes back the same (land, objects, marks, buildings and sites, store, residents and
// workers), the load rules (marks only on something, bushes and felled trees come back, pop 5..60), the format's
// keys, and that a save of another world is refused with nothing changed.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SaveTests
    {
        sealed class Game
        {
            public LandShape Land; public Lands Lands; public Earthworks Works; public Construction Sites; public Folk Folk;
            public double T;

            public Game(int seed)
            {
                var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
                Land = LandShape.FromWorld(w);
                Lands = Lands.FromWorld(w, Land);
                Works = new Earthworks(Land, Lands, new LandSurface(Land));
                Sites = new Construction(Land, Lands, Works);
                foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                    if (b.I >= 0) Sites.AddStart(b.Type, b.I, b.J, b.Ruin);
                Folk = new Folk(Land, Lands, Sites.Hall.I, Sites.Hall.J, seed, Works.Stock) { Sites = Sites };
                Sites.Folk = Folk;
            }

            public bool Run(System.Func<bool> done, double limit)
            {
                double end = T + limit;
                while (T < end && !done()) Folk.Update(.05, T += .05);
                return done();
            }

            public string Save() => JsonUtility.ToJson(SaveGame.Capture(Land, Lands, Works, Sites, Folk));
            public bool Load(string json) => SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), Land, Lands, Works, Sites, Folk);
        }

        [Test]
        public void TheStartBuildingsIndexAsInTheWorld()
        {
            var g = new Game(7);
            var before = (byte[])g.Land.Bld.Clone();
            g.Sites.IndexBuildings();
            CollectionAssert.AreEqual(before, g.Land.Bld, "indexBuildings() gives the bld of the exported world");
        }

        [Test]
        public void TheFormatIsThePrototypes()
        {
            var g = new Game(7); g.Folk.Spawn(5);
            string json = g.Save();
            StringAssert.StartsWith("{\"v\":2,\"h\":[", json);
            foreach (var key in new[] { "\"r\":[", "\"o\":[", "\"mk\":[", "\"pa\":[", "\"sec\":[", "\"b\":[{\"t\":\"hall\",\"i\":12,\"j\":13,", "\"wood\":10", "\"stone\":0", "\"food\":6", "\"planks\":0", "\"found\":", "\"fx\":", "\"rg\":[", "\"didEarth\":false", "\"pop\":5" })
                StringAssert.Contains(key, json);
        }

        [Test]
        public void APlayedGameComesBack()
        {
            var a = new Game(7); a.Folk.Spawn(5);
            Assert.IsTrue(a.Sites.SuggestSpot("lumber", out int li, out int lj));
            var lodge = a.Sites.Place(li, lj, "lumber");
            Assert.IsTrue(a.Run(() => lodge.Done, 60), "the lodge is built");
            var house = a.Sites.Place(15, 13, "house");
            Assert.IsNotNull(house);
            Assert.IsTrue(a.Run(() => house.Prog > .2, 30), "the house is begun");
            Assert.IsFalse(house.Done);
            // the land raised by hand, a tree marked, a felled tree waiting, a picked bush
            int raised = Enumerable.Range(0, a.Land.N).First(c => a.Land.Heights[c] == 2 && a.Land.Obj[c] == 0 && a.Land.Bld[c] == 0 && a.Land.Rock[c] == 0 && !a.Lands.Hidden(c));
            a.Land.SetLevel(raised, 3); a.Works.DidEarth = true;
            int marked = Enumerable.Range(0, a.Land.N).First(c => a.Land.Obj[c] == Flora.T_BOULDER && !a.Lands.Hidden(c));
            a.Folk.Mark[marked] = 1;
            int felled = Enumerable.Range(0, a.Land.N).Last(c => a.Land.Obj[c] == Flora.T_TREE && !a.Lands.Hidden(c));
            a.Land.Obj[felled] = 0; a.Folk.RegrowT[felled] = 30;
            int picked = Enumerable.Range(0, a.Land.N).Last(c => a.Land.Obj[c] == Flora.T_BUSH && !a.Lands.Hidden(c));
            a.Land.Obj[picked] = Flora.T_BUSH_EMPTY;
            a.Works.Stock.Wood = 17; a.Works.Stock.Stone = 4; a.Works.Stock.Food = 9;

            string json = a.Save();
            var b = new Game(11);
            Assert.IsTrue(b.Load(json));

            CollectionAssert.AreEqual(a.Land.Heights, b.Land.Heights);
            Assert.AreEqual((float)LandShape.LevelY(3), b.Land.CurY[raised]);
            Assert.AreEqual((float)LandShape.LevelY(3), b.Land.TgtY[raised]);
            CollectionAssert.AreEqual(a.Land.Obj, b.Land.Obj);
            CollectionAssert.AreEqual(a.Land.Bld, b.Land.Bld);
            CollectionAssert.AreEqual(a.Land.Rock, b.Land.Rock);
            Assert.AreEqual(1, b.Folk.Mark[marked]);
            Assert.AreEqual(a.Folk.MarkCount(), b.Folk.MarkCount());
            Assert.IsTrue(b.Works.DidEarth);
            Assert.AreEqual(17, b.Works.Stock.Wood); Assert.AreEqual(4, b.Works.Stock.Stone); Assert.AreEqual(9, b.Works.Stock.Food);

            Assert.AreEqual(a.Sites.List.Count, b.Sites.List.Count);
            for (int k = 0; k < a.Sites.List.Count; k++)
            {
                var x = a.Sites.List[k]; var y = b.Sites.List[k];
                Assert.AreEqual(x.T, y.T); Assert.AreEqual(x.I, y.I); Assert.AreEqual(x.J, y.J); Assert.AreEqual(x.Style, y.Style);
                Assert.AreEqual(x.Done, y.Done); Assert.AreEqual(x.Ruin, y.Ruin); Assert.AreEqual(x.Prog, y.Prog, 1e-9); Assert.AreEqual(x.Lvl, y.Lvl);
                Assert.AreEqual(0, y.Nb);
            }
            Assert.AreEqual(a.Folk.People.Count, b.Folk.People.Count);
            var lodgeB = b.Sites.List[a.Sites.List.IndexOf(lodge)];
            Assert.AreEqual(1, b.Folk.WorkersOf(lodgeB), "the woodcutter is back at work");
            Assert.That(b.Folk.RegrowT[felled], Is.InRange(12f, 32f), "the felled tree comes back in 12..32 s");
            Assert.That(b.Folk.BushT[picked], Is.InRange(10f, 30f), "the picked bush fills again in 10..30 s");
            Assert.IsTrue(b.Folk.GrowS.All(x => x == 1), "growS.fill(1)");

            // the loaded game goes on: the half-built house is finished
            var houseB = b.Sites.List[a.Sites.List.IndexOf(house)];
            Assert.IsTrue(b.Run(() => houseB.Done, 60), "the residents finish the house");
            Assert.AreEqual(7, b.Sites.PopCap());
        }

        [Test]
        public void MarksStayOnlyOnSomething()
        {
            var a = new Game(7); a.Folk.Spawn(5);
            int empty = Enumerable.Range(0, a.Land.N).First(c => a.Land.Obj[c] == 0 && a.Land.Heights[c] >= 2);
            var s = SaveGame.Capture(a.Land, a.Lands, a.Works, a.Sites, a.Folk);
            s.mk = new[] { empty };
            var b = new Game(7);
            Assert.IsTrue(SaveGame.Apply(s, b.Land, b.Lands, b.Works, b.Sites, b.Folk));
            Assert.AreEqual(0, b.Folk.Mark[empty]);
        }

        [Test]
        public void PopIsKeptBetweenFiveAndSixty()
        {
            var a = new Game(7); a.Folk.Spawn(5);
            var s = SaveGame.Capture(a.Land, a.Lands, a.Works, a.Sites, a.Folk);
            s.pop = 0;
            var b = new Game(7);
            Assert.IsTrue(SaveGame.Apply(s, b.Land, b.Lands, b.Works, b.Sites, b.Folk));
            Assert.AreEqual(Folk.START_FOLK, b.Folk.People.Count);
            s.pop = 500;
            Assert.IsTrue(SaveGame.Apply(s, b.Land, b.Lands, b.Works, b.Sites, b.Folk));
            Assert.AreEqual(SaveGame.MaxPop, b.Folk.People.Count);
        }

        [Test]
        public void TheOpenLandsComeBack()
        {
            var a = new Game(7); a.Folk.Spawn(5);
            a.Lands.Open[3] = true; a.Lands.Found = true; a.Lands.FoundD = true;
            var b = new Game(7);
            Assert.IsTrue(b.Load(a.Save()));
            Assert.IsTrue(b.Lands.Open[0]); Assert.IsTrue(b.Lands.Open[3]); Assert.IsTrue(b.Lands.Found); Assert.IsTrue(b.Lands.FoundD);
            for (int k = 1; k < 9; k++) Assert.AreEqual(a.Lands.Open[k], b.Lands.Open[k], "land " + k);
            Assert.AreEqual(a.Lands.FoundC, b.Lands.FoundC);
        }

        [Test]
        public void AnotherWorldIsRefused()
        {
            var a = new Game(7); a.Folk.Spawn(5);
            var good = SaveGame.Capture(a.Land, a.Lands, a.Works, a.Sites, a.Folk);
            var b = new Game(7); b.Folk.Spawn(5);
            var heights = (int[])b.Land.Heights.Clone();

            var s = SaveGame.Capture(a.Land, a.Lands, a.Works, a.Sites, a.Folk); s.v = 1;
            Assert.IsFalse(SaveGame.Apply(s, b.Land, b.Lands, b.Works, b.Sites, b.Folk), "version 1");
            s = SaveGame.Capture(a.Land, a.Lands, a.Works, a.Sites, a.Folk); s.h = new int[10];
            Assert.IsFalse(SaveGame.Apply(s, b.Land, b.Lands, b.Works, b.Sites, b.Folk), "another map size");
            s = SaveGame.Capture(a.Land, a.Lands, a.Works, a.Sites, a.Folk); s.b[0].i = 30;
            Assert.IsFalse(SaveGame.Apply(s, b.Land, b.Lands, b.Works, b.Sites, b.Folk), "the hall elsewhere");
            s = SaveGame.Capture(a.Land, a.Lands, a.Works, a.Sites, a.Folk); s.b = s.b.Take(3).ToArray();
            Assert.IsFalse(SaveGame.Apply(s, b.Land, b.Lands, b.Works, b.Sites, b.Folk), "ruins missing");
            Assert.IsFalse(SaveGame.Apply(null, b.Land, b.Lands, b.Works, b.Sites, b.Folk));
            Assert.IsFalse(SaveGame.Apply(JsonUtility.FromJson<SaveData>("{}"), b.Land, b.Lands, b.Works, b.Sites, b.Folk), "an empty file");

            CollectionAssert.AreEqual(heights, b.Land.Heights, "nothing changed");
            Assert.AreEqual(14, b.Sites.List.Count);
            Assert.AreEqual(5, b.Folk.People.Count);
            Assert.IsTrue(SaveGame.Apply(good, b.Land, b.Lands, b.Works, b.Sites, b.Folk), "a save of this world loads");
        }
    }
}
