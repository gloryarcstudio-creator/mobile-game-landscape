// Checks the residents (step U9): they start where the prototype puts them (hallSpot), stroll only over land
// they may walk on, and are brought back to the hall when the ground under them turns to water.
// Step U10: routes match the prototype's bfsPath, and marked trees, boulders and bushes are cleared and their
// wood, stone and food brought to the store, with the prototype's messages.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FolkTests
    {
        LandShape land; Lands lands; Folk folk;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            folk = new Folk(land, lands, 12, 13, 7);
        }

        [Test]
        public void HallSpotsMatchPrototype()
        {
            // hallSpot(0..15) in the prototype's new game
            double[] want = { 11.5, 12.5, 12.5, 12.5, 13.5, 12.5, 14.5, 12.5, 11.5, 13.5, 14.5, 13.5, 11.5, 14.5, 14.5, 14.5, 11.5, 15.5, 12.5, 15.5, 13.5, 15.5, 14.5, 15.5 };
            for (int k = 0; k < 16; k++)
            {
                folk.HallSpot(k, out double x, out double z);
                int q = k % 12;
                Assert.AreEqual(want[q * 2], x, 1e-9, "hallSpot(" + k + ") x");
                Assert.AreEqual(want[q * 2 + 1], z, 1e-9, "hallSpot(" + k + ") z");
            }
        }

        [Test]
        public void FiveResidentsStartAroundTheHall()
        {
            folk.Spawn(5);
            Assert.AreEqual(5, folk.People.Count);
            double[] want = { 14.5, 13.5, 11.5, 15.5, 14.5, 15.5, 13.5, 12.5, 14.5, 13.5 };   // spawnFolk(5) in the prototype
            for (int k = 0; k < 5; k++)
            {
                Assert.AreEqual(want[k * 2], folk.People[k].X, 1e-9);
                Assert.AreEqual(want[k * 2 + 1], folk.People[k].Z, 1e-9);
                Assert.AreEqual(Folk.Cols[k], folk.People[k].Col);
                Assert.AreEqual("idle", folk.People[k].State);
            }
        }

        [Test]
        public void ResidentsStrollOnlyWhereTheyMay()
        {
            folk.Spawn(5);
            double t = 0; bool moved = false;
            for (int s = 0; s < 1200; s++)   // one minute
            {
                folk.Update(.05, t += .05);
                foreach (var f in folk.People)
                {
                    int c = folk.CellOf(f);
                    Assert.IsTrue(folk.Walkable(c), "on land");
                    Assert.AreEqual(0, land.Bld[c], "not inside a building");
                    Assert.IsFalse(lands.Hidden(c), "not under the clouds");
                    if (f.State == "walk") moved = true;
                }
            }
            Assert.IsTrue(moved, "someone went for a walk");
        }

        [Test]
        public void WaterUnderFootSendsThemBackToTheHall()
        {
            folk.Spawn(5);
            var f = folk.People[0];
            f.X = 18.5; f.Z = 13.5; f.State = "idle"; f.Wait = 5;
            int c = folk.CellOf(f);
            land.Heights[c] = 1;   // the ground under them was lowered into the sea
            folk.Update(.05, 0);
            int now = folk.CellOf(f);
            Assert.AreNotEqual(c, now);
            Assert.IsTrue(folk.Walkable(now));
            Assert.That(f.X, Is.InRange(11.0, 15.0)); Assert.That(f.Z, Is.InRange(12.0, 16.0));
        }

        [Test]
        public void RoutesAreThePrototypes()
        {
            // bfsPath(idx(11,12), goal) and bfsPath(idx(20,8), nearStorage) in the prototype's new game
            int s = land.Idx(11, 12);
            CollectionAssert.AreEqual(new[] { 850, 920, 990, 989, 988, 987, 986, 985, 984 }, folk.BfsPath(s, c => land.Obj[c] == Flora.T_TREE), "to the nearest tree");
            CollectionAssert.AreEqual(new[] { 852, 853, 854, 784, 714, 713, 712, 711, 710 }, folk.BfsPath(s, c => land.Obj[c] == Flora.T_BOULDER), "to the nearest boulder");
            CollectionAssert.AreEqual(new[] { 852, 853, 854, 784, 714, 713, 712, 711, 710, 709, 779, 778, 777 }, folk.BfsPath(s, c => land.Obj[c] == Flora.T_BUSH), "to the nearest bush");
            CollectionAssert.AreEqual(new[] { 579, 649, 719, 718, 717, 716, 786, 785, 855, 854 }, folk.BfsPath(land.Idx(20, 8), folk.NearStorage), "home to the hall");
            Assert.IsNull(folk.BfsPath(s, c => c == land.Idx(0, 0)), "no way over the sea");
        }

        [Test]
        public void NewGameStoreIsThePrototypes()
        {
            Assert.AreEqual(10, folk.Stock.Wood); Assert.AreEqual(0, folk.Stock.Stone);
            Assert.AreEqual(6, folk.Stock.Food); Assert.AreEqual(0, folk.Stock.Planks);
        }

        // runs the village until done() or the time is up; returns the seconds it took
        double RunUntil(System.Func<bool> done, double limit)
        {
            double t = 0;
            while (t < limit && !done()) folk.Update(.05, t += .05);
            return t;
        }

        [Test]
        public void ResidentsClearATreeAndBringTheWood()
        {
            folk.Spawn(5);
            var said = new List<string>(); folk.Toast += (m, bad) => said.Add(m);
            int tree = 984, v0 = land.ObjVersion;
            folk.ToggleMark(tree);
            Assert.AreEqual(1, folk.Mark[tree]);
            Assert.IsTrue(folk.People.All(f => f.Wait <= .15), "marking wakes everyone up (wakeFolk)");
            Assert.AreEqual(0, said.Count);
            double took = RunUntil(() => folk.Stock.Wood == 12, 60);
            Assert.AreEqual(12, folk.Stock.Wood, "wood +2 (GAIN_TREE)");
            Assert.Less(took, 30, "it takes a walk there, 2.2 s of work and a walk back");
            Assert.AreEqual(0, land.Obj[tree], "the tree is gone");
            Assert.AreEqual(0, folk.Mark[tree]);
            Assert.AreEqual(0, folk.Reserved.Count);
            Assert.IsTrue(folk.People.All(f => f.CarryR == null));
            Assert.Greater(land.ObjVersion, v0);
            RunUntil(() => folk.DyingList.Count == 0, 2);
            Assert.AreEqual(0, folk.DyingList.Count, "the tree has shrunk away");
        }

        [Test]
        public void BouldersGiveStoneAndBushesFood()
        {
            folk.Spawn(5);
            folk.ToggleMark(710); folk.ToggleMark(777);
            RunUntil(() => folk.Stock.Stone == 3 && folk.Stock.Food == 8, 90);
            Assert.AreEqual(3, folk.Stock.Stone, "stone +3 (GAIN_ROCK)");
            Assert.AreEqual(8, folk.Stock.Food, "food +2 (GAIN_BUSH)");
            Assert.AreEqual(0, land.Obj[710]); Assert.AreEqual(0, land.Obj[777]);
        }

        [Test]
        public void CarriersWalkSlowerAndShowWhatTheyCarry()
        {
            folk.Spawn(5);
            var gained = new List<string>(); folk.Gained += (f, r, n) => gained.Add(r + n);
            folk.ToggleMark(984);
            RunUntil(() => folk.People.Any(f => f.CarryR != null), 60);
            var who = folk.People.First(f => f.CarryR != null);
            Assert.AreEqual("wood", who.CarryR); Assert.AreEqual(2, who.CarryN);
            Assert.AreEqual(0xa9825a, Folk.PackCol[who.CarryR]);
            RunUntil(() => who.CarryR == null, 60);
            Assert.IsTrue(folk.NearStorage(folk.CellOf(who)), "they put it down by the hall");
            CollectionAssert.AreEqual(new[] { "wood2" }, gained);
        }

        [Test]
        public void MarksFollowThePrototypesRules()
        {
            folk.Spawn(5);
            var said = new List<string>(); folk.Toast += (m, bad) => said.Add(m);
            int orchard = Enumerable.Range(0, land.N).First(c => land.Obj[c] == Flora.T_ORCHARD);
            folk.ToggleMark(orchard);
            Assert.AreEqual("Старый сад лучше сохранить", said.Last()); Assert.AreEqual(0, folk.Mark[orchard]);
            int arch = Enumerable.Range(0, land.N).First(c => land.Obj[c] == Flora.T_ARCH);
            folk.ToggleMark(arch);
            Assert.AreEqual("Старый сад лучше сохранить", said.Last()); Assert.AreEqual(0, folk.Mark[arch]);
            folk.ToggleMark(984); folk.ToggleMark(984);
            Assert.AreEqual("Отметка снята", said.Last()); Assert.AreEqual(0, folk.Mark[984]);
            var trees = Enumerable.Range(0, land.N).Where(c => land.Obj[c] == Flora.T_TREE).Take(61).ToList();
            foreach (var c in trees.Take(60)) folk.ToggleMark(c);
            Assert.AreEqual(60, folk.MarkCount());
            folk.ToggleMark(trees[60]);
            Assert.AreEqual("Слишком много отметок: дайте жителям закончить", said.Last());
            Assert.AreEqual(60, folk.MarkCount());
        }

        [Test]
        public void TapsAimWhereThePrototypeAims()
        {
            var pts = new Dictionary<int, double[]>();
            Clearing.ObjectPoints(land, lands, (c, x, y, z) => pts[c] = new[] { x, y, z });
            int shown = Enumerable.Range(0, land.N).Count(c => land.Obj[c] != 0 && !lands.Hidden(c));
            Assert.AreEqual(shown, pts.Count, "every object outside the clouds");
            double ex = 984 % land.W + .5, ez = 984 / land.W + .5;
            Assert.AreEqual(ex + TerraMath.Wdx(ex, ez), pts[984][0], 1e-9);
            Assert.AreEqual(land.CurY[984] + .6, pts[984][1], 1e-6, "a tree is aimed at .6 above the ground");
            Assert.AreEqual(land.CurY[710] + .15, pts[710][1], 1e-6, "a boulder at .15");
            var hall = new BuildingMesh { Type = "hall", I = 12, J = 13 };
            var got = new List<double[]>();
            Clearing.BuildingPoints(land, lands, new[] { hall }, (q, x, y, z) => got.Add(new[] { x, y, z }));
            Assert.AreEqual(1, got.Count);
            Assert.AreEqual(1.7, got[0][1], 1e-9, "levelY(heights) + .5, as the prototype has it for the hall");
            Assert.AreEqual("Дом управления разобрать нельзя", Clearing.BuildingRefusal(hall));
            Assert.AreEqual("Старые места разбирать нельзя", Clearing.BuildingRefusal(new BuildingMesh { Type = "mill", I = 13, J = 8, Ruin = true }));
        }
    }
}
