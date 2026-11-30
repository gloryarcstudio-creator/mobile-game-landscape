// Checks the finds and the buried caches (step U29) by the prototype's openCache, rollFind, gainFind, confirmOp
// ('earth' and 'place'), finishBuilding and finishGather: a cache gives 6 planks, 8 stone or 10 food by its cell
// (the golden answers are the prototype's); digging it up tells so and gives a coin for sure; `pity` tries in a row
// guarantee a piece, the restored observatory doubles the chance and halves the tries; a piece is told once, a full
// collection gives its gift and a festival; builders find caches under the foundation, a restored ruin always gives
// a shard, a cleared boulder may give a stone that is told when it reaches the store; the finds are saved.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FindsTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Journal jr; double t;
        List<(string m, double s, double d, bool q)> notes;

        [SetUp]
        public void SetUp()
        {
            (land, lands, works, sites, folk, jr) = NewGame();
            notes = new List<(string, double, double, bool)>();
            jr.Later += (m, s, d, q) => notes.Add((m, s, d, q));
            t = 0;
        }

        static (LandShape, Lands, Earthworks, Construction, Folk, Journal) NewGame()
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
            var jr = new Journal(land, lands, works, sites, folk);
            Assert.AreSame(jr, folk.Journal);
            works.Stock.Wood = 40; works.Stock.Food = 0;
            return (land, lands, works, sites, folk, jr);
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        static int Bits(int m) => (m & 1) + (m >> 1 & 1) + (m >> 2 & 1) + (m >> 3 & 1);

        void Tap(int c) { works.SaveCheckpoint(); works.BeginStroke(c); works.EndStroke(); }

        [Test]
        public void ACacheGivesByItsCell()
        {
            foreach (int c in new[] { 571, 648, 1183, 6195 }) Assert.AreNotEqual(0, land.Secret[c], "a cache at " + c);
            int food = works.Stock.Food, stone = works.Stock.Stone, planks = works.Stock.Planks;
            Assert.AreEqual("10 еды", works.OpenCache(648));
            Assert.AreEqual(0, land.Secret[648]);
            Assert.AreEqual("", works.OpenCache(648), "once");
            Assert.AreEqual("10 еды", works.OpenCache(571));
            Assert.AreEqual("8 камня", works.OpenCache(1183));
            Assert.AreEqual("6 досок", works.OpenCache(6195));
            Assert.AreEqual(food + 20, works.Stock.Food);
            Assert.AreEqual(stone + 8, works.Stock.Stone);
            Assert.AreEqual(planks + 6, works.Stock.Planks);
            int none = Enumerable.Range(0, land.N).First(c => land.Secret[c] == 0);
            Assert.AreEqual("", works.OpenCache(none), "no cache there");
        }

        [Test]
        public void DiggingUpACacheGivesACoin()
        {
            string said = null;
            works.Toast += (m, bad) => said = m;
            works.Stock.Stone = 50;
            int k = System.Array.FindIndex(jr.Deeds, d => d.T.StartsWith("Найдите три старых тайника"));
            jr.CheckDeeds();
            Assert.AreEqual(0, jr.DeedVals[k]);
            int food = works.Stock.Food;
            works.Mode = EarthMode.Lower; works.Brush = 1;
            Assert.AreEqual(2, land.Heights[648]);
            Tap(648);
            Assert.AreEqual(1, works.Op.Cells[648]);
            Assert.IsTrue(works.Confirm());
            Assert.AreEqual(1, land.Heights[648]);
            Assert.AreEqual(0, land.Secret[648]);
            Assert.AreEqual("Под землёй нашёлся старый тайник: 10 еды", said);
            Assert.AreEqual(food + 10, works.Stock.Food);
            Assert.AreEqual(1, Bits(jr.Finds[0]), "a coin for sure");
            Assert.AreEqual(1, notes.Count);
            int i = System.Array.FindIndex(Journal.FINDS[0].Items, x => notes[0].m.Contains(x));
            Assert.AreEqual(1 << i, jr.Finds[0]);
            Assert.AreEqual("В тайнике лежала: " + Journal.FINDS[0].Items[i] + ". Коллекция «Старые монеты»: 1 из 4. Все находки в журнале", notes[0].m);
            Assert.AreEqual(4.2, notes[0].s, 1e-9);
            Assert.AreEqual(2.4, notes[0].d, 1e-9);
            Assert.IsTrue(notes[0].q, "finds wait their turn");
            jr.CheckDeeds();
            Assert.AreEqual(1, jr.DeedVals[k], "one old cache found");
        }

        [Test]
        public void PityObservatoryAndMissingPieces()
        {
            jr.Rand = () => .99;
            for (int n = 0; n < 7; n++) Assert.AreEqual(-1, jr.RollFind(1, .18, 8));
            Assert.AreEqual(3, jr.RollFind(1, .18, 8), "the 8th try is sure: floor(.99 * 4)");
            Assert.AreEqual(0, jr.FindP[1]);
            jr.Rand = () => .1;
            Assert.AreEqual(0, jr.RollFind(1, .18, 8), ".1 < .18");

            jr.Finds[2] = 15;
            Assert.AreEqual(-1, jr.RollFind(2, 1, 1), "a full collection");
            jr.Finds[3] = 1 | 4;
            jr.Rand = () => .99;
            Assert.AreEqual(3, jr.RollFind(3, 1, 1), "only the missing pieces: 1 and 3");

            var obs = sites.List.First(b => b.T == "obs");
            obs.Ruin = false; obs.Done = true;
            jr.Rand = () => .3;
            Assert.AreEqual(1, jr.RollFind(4, .18, 8), "the observatory: .3 < .36");
            jr.Rand = () => .99;
            for (int n = 0; n < 3; n++) Assert.AreEqual(-1, jr.RollFind(4, .18, 8));
            Assert.AreEqual(3, jr.RollFind(4, .18, 8), "and 4 tries instead of 8");
        }

        [Test]
        public void APieceIsToldOnceAndAFullCollectionGivesItsGift()
        {
            var F = Journal.FINDS[2];
            jr.GainFind(2, 1, "Рыбаки нашли в сетях");
            Assert.AreEqual(1, notes.Count);
            Assert.AreEqual("Рыбаки нашли в сетях: витая ракушка. Коллекция «Ракушки»: 1 из 4. Все находки в журнале", notes[0].m);
            Assert.AreEqual(0, notes[0].d, 1e-9);
            jr.GainFind(2, 1, "Рыбаки нашли в сетях");
            Assert.AreEqual(1, notes.Count, "once");
            jr.GainFind(2, 0, "x"); jr.GainFind(2, 2, "x");
            Assert.AreEqual("x: морской гребешок. Коллекция «Ракушки»: 3 из 4. Все находки в журнале", notes.Last().m);
            int food = works.Stock.Food;
            folk.FestT = 0;
            jr.GainFind(2, 3, "x");
            Assert.AreEqual(15, jr.Finds[2]);
            Assert.AreEqual(food + 15, works.Stock.Food);
            Assert.AreEqual(10, folk.FestT, 1e-9, "a festival");
            Assert.AreEqual("Коллекция «Ракушки» собрана: ребристая ракушка, витая ракушка, морской гребешок, жемчужина. Жители празднуют и дарят: еда +15", notes.Last().m);
            Assert.AreEqual(5.6, notes.Last().s, 1e-9);
            Assert.AreEqual(1, jr.SetsDone());
            Assert.AreEqual(4, jr.FindsN());
        }

        [Test]
        public void BuildersFindCachesAndShards()
        {
            jr.Rand = () => .99;
            Assert.IsTrue(sites.SuggestSpot("house", out int i, out int j));
            int c = land.Idx(i, j);
            foreach (int x in sites.Cells("house", i, j)) land.Secret[x] = 0;   // only the one cache of this test
            land.Secret[c] = 1;
            string want = new[] { "6 досок", "8 камня", "10 еды" }[(int)System.Math.Floor(TerraMath.Hash(c, 7) * 3)];
            Assert.IsNotNull(sites.Place(i, j, "house"));
            Assert.AreEqual(0, land.Secret[c]);
            Assert.AreEqual(1, notes.Count);
            Assert.AreEqual("Строители нашли под фундаментом старый тайник: " + want, notes[0].m);
            Assert.AreEqual(4.4, notes[0].s, 1e-9);
            Assert.AreEqual(1.1, notes[0].d, 1e-9);
            Assert.IsFalse(notes[0].q);
            Assert.AreEqual(1, jr.FindP[1]);

            jr.Rand = () => .1;
            Assert.IsTrue(sites.SuggestSpot("house", out i, out j));
            foreach (int x in sites.Cells("house", i, j)) land.Secret[x] = 0;
            Assert.IsNotNull(sites.Place(i, j, "house"));
            Assert.AreEqual(2, notes.Count);
            Assert.AreEqual("Строители нашли в земле: осколок кувшина. Коллекция «Черепки»: 1 из 4. Все находки в журнале", notes[1].m);
            Assert.AreEqual(1.4, notes[1].d, 1e-9);

            var mill = sites.List.First(b => b.T == "mill");
            mill.Ruin = false; mill.Done = false; mill.Prog = 1;
            sites.Finish(mill);
            Assert.AreEqual(3, notes.Count);
            StringAssert.StartsWith("В руинах нашли: расписная плитка.", notes[2].m);
            Assert.AreEqual(5.2, notes[2].d, 1e-9);
            var tower = sites.List.First(b => b.T == "tower");
            tower.Ruin = false; tower.Done = false; tower.Prog = 1;
            Assert.IsFalse(lands.FoundD);
            sites.Finish(tower);
            Assert.AreEqual(12, notes.Last().d, 1e-9, "after the watchtower's news of the islet");
            Assert.AreEqual(3, Bits(jr.Finds[1]));
        }

        [Test]
        public void AStoneFromUnderABoulderIsToldAtTheStore()
        {
            jr.Rand = () => 0;
            int rock = folk.BfsPath(land.Idx(11, 12), c => land.Obj[c] == Flora.T_BOULDER).Last();   // the nearest boulder (FolkTests)
            folk.ToggleMark(rock);
            Assert.IsTrue(Run(() => folk.People.Any(f => f.FindS >= 0), 60), "found while clearing");
            Assert.AreEqual(0, notes.Count, "not told before it reaches the store");
            Assert.AreEqual(0, jr.Finds[4]);
            Assert.IsTrue(Run(() => notes.Count > 0, 60));
            Assert.AreEqual("Жители нашли под валуном: кварц. Коллекция «Камни»: 1 из 4. Все находки в журнале", notes[0].m);
            Assert.AreEqual(1, jr.Finds[4]);
            Assert.IsTrue(folk.People.All(f => f.FindS < 0));
        }

        [Test]
        public void TheFindsAreSaved()
        {
            var s0 = SaveGame.Capture(land, lands, works, sites, folk);
            Assert.IsTrue(s0.fd == null || s0.fd.Length == 0, "nothing found: no fd");
            jr.Finds[0] = 5; jr.Finds[3] = 15; jr.FindP[1] = 4;
            var s = SaveGame.Capture(land, lands, works, sites, folk);
            CollectionAssert.AreEqual(new[] { 5, 0, 0, 15, 0 }, s.fd);
            var json = JsonUtility.ToJson(s);
            var (land2, lands2, works2, sites2, folk2, jr2) = NewGame();
            jr2.FindP[1] = 3;
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land2, lands2, works2, sites2, folk2));
            CollectionAssert.AreEqual(new[] { 5, 0, 0, 15, 0 }, jr2.Finds);
            Assert.AreEqual(0, jr2.FindP[1], "the tries start again");
            Assert.AreEqual(1, jr2.SetsDone());
        }
    }
}
