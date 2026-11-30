// Checks the stairs (step U33) against the running prototype: stairCheck's answers on the cliffs of a new game, the
// neighbour the finger points to, the cost of 2 wood a level and confirmOp's toasts, the residents' step up and down
// (canStep with stairSet), the cells that cannot be dug or built on, the save's st entries, and stairGeo's mesh.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StairTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Stairs stairs; string said; bool saidBad;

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
            stairs = new Stairs(land, lands, works.Stock);
            stairs.Toast += (m, bad) => { said = m; saidBad = bad; };
        }

        static void Same(StairCheck r, bool ok, string why, int lo, int hi, int cost, string what)
        {
            Assert.AreEqual(ok, r.Ok, what);
            Assert.AreEqual(why, r.Why, what);
            CollectionAssert.AreEqual(new[] { lo, hi, cost }, new[] { r.Lo, r.Hi, r.Cost }, what);
        }

        [Test]
        public void TheCheckOnTheCliffs()
        {
            Same(stairs.Check(11, 3, 11, 4), true, "", 221, 291, 4, "two levels up");
            Same(stairs.Check(12, 11, 12, 10), true, "", 782, 712, 6, "three levels, from the lower cell either way");
            Same(stairs.Check(8, 5, 9, 5), true, "", 358, 359, 4, "along x");
            Same(stairs.Check(20, 11, 21, 11), false, "Здесь и так можно пройти", 790, 791, 0, "flat");
            Same(stairs.Check(21, 11, 22, 11), false, "Лестницу ставят на суше", 792, 791, 2, "water");
            Same(stairs.Check(10, 10, 10, 11), false, "Слишком высоко для лестницы", 780, 710, 8, "four levels");
            Same(stairs.Check(12, 8, 13, 8), false, "Здесь стоит постройка", 573, 572, 4, "a building");
            Same(stairs.Check(8, 5, 8, 6), false, "Сначала уберите то, что мешает", 358, 428, 4, "a tree");
            Same(stairs.Check(24, 12, 25, 12), false, "Эта земля ещё скрыта облаками", 864, 865, 2, "the island");
            var edge = stairs.Check(0, 5, -1, 5);
            Assert.IsFalse(edge.Ok); Assert.IsFalse(edge.HasCells); Assert.AreEqual("Здесь край карты", edge.Why);

            Assert.IsNull(stairs.Toward(11, 3, 11, 3), "the finger is still on the start");
            Same(stairs.Toward(11, 3, 12, 9), true, "", 221, 291, 4, "down the longer way: the cell below");
            var across = stairs.Toward(11, 3, 14, 4);
            CollectionAssert.AreEquivalent(new[] { 221, land.Idx(12, 3) }, new[] { across.Lo, across.Hi }, "across: the cell to the right");
            Assert.AreEqual("Жители смогут подняться", Stairs.Note(stairs.Check(11, 3, 11, 4)));
            Assert.AreEqual("Дерево 4", Stairs.CostText(stairs.Check(11, 3, 11, 4)));
            Assert.AreEqual("Ведите от нижней клетки к соседней верхней. Лестница поднимает на уступ в 2 или 3 уровня, каждый уровень стоит 2 доски.", Stairs.Hint);
        }

        [Test]
        public void ItCostsTwoWoodALevelAndTheResidentsClimbIt()
        {
            int lo = land.Idx(11, 3), hi = land.Idx(11, 4);
            Assert.IsFalse(folk.CanStep(lo, hi)); Assert.IsFalse(folk.CanStep(hi, lo));
            var op = stairs.Check(11, 3, 11, 4);
            works.Stock.Wood = 3;
            Assert.IsTrue(stairs.Short(op));
            Assert.IsFalse(stairs.Build(op));
            Assert.AreEqual("Не хватает дерева: нужно 4, есть 3", said); Assert.IsTrue(saidBad);
            Assert.IsFalse(stairs.Build(stairs.Check(20, 11, 21, 11)));
            Assert.AreEqual("Здесь и так можно пройти", said);

            works.Stock.Wood = 10;
            int ver = land.StairVersion;
            Assert.IsTrue(stairs.Build(op));
            Assert.AreEqual("Лестница построена", said); Assert.IsFalse(saidBad);
            Assert.AreEqual(6, works.Stock.Wood);
            Assert.AreEqual(1, land.Stairs.Count);
            Assert.Greater(land.StairVersion, ver);
            Assert.AreEqual(1, land.StairCell[lo]); Assert.AreEqual(1, land.StairCell[hi]);
            Assert.AreEqual(2, land.StairCell.Count(x => x != 0));
            Assert.IsTrue(land.StairJoins(hi, lo));
            Assert.IsTrue(folk.CanStep(lo, hi), "up");
            Assert.IsTrue(folk.CanStep(hi, lo), "and down");
            Assert.IsFalse(folk.CanStep(land.Idx(12, 5), land.Idx(12, 6)), "only where a stair stands");
            Assert.AreEqual("Лестница здесь уже есть", stairs.Check(11, 4, 11, 3).Why);
        }

        [Test]
        public void TheReachGoesUpAStair()
        {
            // a cell four levels up beside the hall's land, its other sides cut off: only a stair reaches it
            int lo = land.Idx(20, 11), top = land.Idx(20, 10);
            foreach (int c in new[] { land.Idx(19, 10), land.Idx(21, 10), land.Idx(20, 9) }) land.Heights[c] = 7;
            land.Heights[top] = 4; land.Obj[top] = 0; land.Obj[lo] = 0;
            Assert.AreEqual(2, land.Heights[lo]);
            Assert.AreNotEqual(0, sites.Reach()[lo]);
            Assert.AreEqual(0, sites.Reach()[top], "two levels up: no way");
            works.Stock.Wood = 10;
            Assert.IsTrue(stairs.Build(stairs.Check(20, 11, 20, 10)));
            Assert.AreNotEqual(0, sites.Reach()[top], "the stair leads up");
        }

        [Test]
        public void ItsCellsCannotBeDugOrBuiltOn()
        {
            works.Stock.Wood = 10;
            Assert.IsTrue(stairs.Build(stairs.Check(11, 3, 11, 4)));
            Assert.AreEqual("Здесь стоит лестница", works.EarthReason(land.Idx(11, 3), 3));
            Assert.AreEqual("Здесь стоит лестница", works.EarthReason(land.Idx(11, 4), 3));
            foreach (var c in new[] { land.Idx(10, 2), land.Idx(11, 2), land.Idx(10, 3), land.Idx(11, 3) }) { land.Obj[c] = 0; Assert.AreEqual(2, land.Heights[c]); }
            Assert.AreEqual("Здесь стоит лестница", sites.PlaceCheck(10, 2, "house", null));
        }

        [Test]
        public void StairsAreSaved()
        {
            works.Stock.Wood = 20;
            Assert.IsTrue(stairs.Build(stairs.Check(11, 3, 11, 4)));
            Assert.IsTrue(stairs.Build(stairs.Check(12, 11, 12, 10)));
            var s = SaveGame.Capture(land, lands, works, sites, folk);
            string json = JsonUtility.ToJson(s);
            StringAssert.Contains("\"st\":[{\"a\":221,\"b\":291},{\"a\":782,\"b\":712}]", json);
            land.Stairs.Clear(); land.IndexStairs();
            Assert.IsFalse(land.StairJoins(221, 291));
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land, lands, works, sites, folk));
            Assert.AreEqual(2, land.Stairs.Count);
            Assert.IsTrue(land.StairJoins(712, 782));
            Assert.AreEqual(1, land.StairCell[291]);

            s.st = new[] { new SavedStair { a = -1, b = 5 }, new SavedStair { a = 221, b = 291 } };
            Assert.IsTrue(SaveGame.Apply(s, land, lands, works, sites, folk));
            Assert.AreEqual(1, land.Stairs.Count, "a stair off the map is dropped");
            Assert.IsFalse(land.StairJoins(712, 782));
        }

        // stairGeo(a, b) as the prototype merges it: 36 vertices a step, one colour a step (linear)
        static void Geo(StairMesh m, int n, double[] sum, double[] min, double[] max, double colours)
        {
            Assert.AreEqual(n, m.Pos.Count);
            Assert.AreEqual(n / 3, m.Tris);
            double[] s = new double[3], lo = { 1e9, 1e9, 1e9 }, hi = { -1e9, -1e9, -1e9 };
            foreach (var p in m.Pos)
            {
                double[] v = { p.X, p.Y, p.Z };
                for (int q = 0; q < 3; q++) { s[q] += v[q]; lo[q] = System.Math.Min(lo[q], v[q]); hi[q] = System.Math.Max(hi[q], v[q]); }
            }
            for (int q = 0; q < 3; q++)
            {
                Assert.AreEqual(sum[q], s[q], .01, "sum " + q);
                Assert.AreEqual(min[q], lo[q], 1e-4, "min " + q);
                Assert.AreEqual(max[q], hi[q], 1e-4, "max " + q);
            }
            double cs = 0;
            foreach (int c in m.Col) cs += 3 * Evening.Lin(c).Sum();
            Assert.AreEqual(colours, cs, 1e-3, "colours");
        }

        [Test]
        public void TheMeshIsStairGeo()
        {
            var a = new StairMesh(); a.Add(land, 221, 291);
            Geo(a, 288, new[] { 3303.623010635376, 399.59999656677246, 1160.9179201126099 },
                new[] { 11.15265941619873, 0.8999999761581421, 3.66048526763916 },
                new[] { 11.79848861694336, 2.4000000953674316, 4.39987325668335 }, 407.10437750816345);
            var b = new StairMesh(); b.Add(land, 782, 712);
            Geo(b, 432, new[] { 5433.934947967529, 664.1999963521957, 4828.622943878174 },
                new[] { 12.260442733764648, 0.8999999761581421, 10.794569969177246 },
                new[] { 12.883652687072754, 3, 11.557500839233398 }, 610.6565662622452);
            var c = new StairMesh(); c.Add(land, 358, 359);
            Geo(c, 288, new[] { 2563.2124557495117, 399.59999656677246, 1601.8964023590088 },
                new[] { 8.473944664001465, 0.8999999761581421, 5.232105731964111 },
                new[] { 9.327764511108398, 2.4000000953674316, 5.884132385253906 }, 407.10437750816345);
            land.Stairs.Add(new Stair { A = 221, B = 291 }); land.Stairs.Add(new Stair { A = 358, B = 359 });
            Assert.AreEqual(576, StairMesh.Build(land, land.Stairs).Pos.Count, "all the stairs in one mesh");
        }
    }
}
