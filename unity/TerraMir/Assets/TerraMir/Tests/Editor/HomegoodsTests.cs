// Step U1200 (Core/Homegoods): the joiner's chairs and the weaver's cloth in the houses.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HomegoodsTests
    {
        static readonly string[] MODELS = { "bld_house_v0", "bld_house_v1", "bld_house_forest_v0", "bld_house_snow_small_v0", "bld_snow_small", "bld_house_stone1_v2" };

        static int Drawn(Action<Sculpt> draw, Rooms.Plan p, string what)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); draw(new Sculpt(pos, nor, col, tri)); Assert.IsTrue(nor.TrueForAll(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), what);
            for (int k = 0; k < pos.Count; k += 3) { Assert.LessOrEqual(Math.Abs(pos[k]), p.A + Rooms.THICK + .015, what); Assert.LessOrEqual(Math.Abs(pos[k + 2]), p.B + Rooms.THICK + .015, what); Assert.LessOrEqual(pos[k + 1], Rooms.TALL + .01, what); Assert.GreaterOrEqual(pos[k + 1], -.03, what); } return tri.Count / 3;
        }

        [Test]
        public void EachHouseHasItsFirstBeforeAnyHasASecond([Values(1, 3, 21)] int houses)
        {
            for (int made = 0; made < 3 * houses; made++)
            {
                var own = Enumerable.Range(0, houses).Select(k => Rooms.Share(made, houses, k)).ToArray(); Assert.AreEqual(Math.Min(made, 2 * houses), own.Sum(), made + " made"); Assert.LessOrEqual(own.Max() - own.Min(), 1); Assert.LessOrEqual(own.Max(), 2); for (int k = 1; k < houses; k++) Assert.LessOrEqual(own[k], own[k - 1]);
            }
            Assert.AreEqual(0, Rooms.Share(5, 0, 0)); Assert.AreEqual(0, Rooms.Share(5, 3, -1)); Assert.AreEqual(0, Rooms.Share(5, 3, 3));
        }

        [Test]
        public void TheyFitIntoEveryRoom()
        {
            int hung = 0; foreach (string model in MODELS.Append("blind"))
            {
                var bare = Rooms.Sample(model == "blind" ? MODELS[0] : model); if (model == "blind") bare.Holes[3].Clear(); int before = Drawn(m => Herds.Roomthings(m, bare), bare, model), walls = 0; for (int k = 0; k < 4; k++) { int side = k; walls += Drawn(m => Herds.Roomwall(m, bare, side), bare, model); }
                foreach (int n in new[] { 1, 2 })
                {
                    var p = bare.With(n, n); Assert.AreEqual(0, bare.Furn + bare.Cloth, "another plan"); int now = Drawn(m => Herds.Roomthings(m, p), p, model + " " + n); Assert.Greater(now, before, model); before = now; int sides = 0; for (int k = 0; k < 4; k++) { int side = k; sides += Drawn(m => Herds.Roomwall(m, p, side), p, model + " wall " + side); }
                    if (n == 1) { Assert.AreEqual(walls, sides, "nothing hangs there yet"); continue; } if (sides > walls) hung++; Assert.Less(now + sides, 60000, model);
                }
                if (Herds.Hungspot(bare) is (int, double) at) { double half = at.Item1 < 2 ? bare.B : bare.A; Assert.Less(Math.Abs(at.Item2) + Herds.HUNGWIDE, half, model); foreach (var h in bare.Holes[at.Item1]) Assert.IsTrue(at.Item2 + Herds.HUNGWIDE < h[0] || at.Item2 - Herds.HUNGWIDE > h[1], model + ": not over a window"); }
            }
            Assert.Greater(hung, 0, "a wall has room for the hanging");
        }

        [Test]
        public void ThePresentsOfTheHousewarmingStayThere()
        {
            foreach (string model in MODELS)
            {
                var bare = Rooms.Sample(model); Assert.AreEqual("", Rooms.Presents(bare)); int before = Drawn(m => Herds.Roomthings(m, bare), bare, model); var p = bare.With(0, 0, 15); Assert.AreEqual(0, bare.Gifts); int now = Drawn(m => Herds.Roomthings(m, p), p, model); Assert.Less(now, 40000, model); if (!p.Small) Assert.Greater(now, before, model + ": a loaf on the table");
                Assert.AreEqual(p.Small ? "Соседи подарили на новоселье котёнка и лоскутное одеяло" : "Соседи подарили на новоселье хлеб-соль, цветы, котёнка и лоскутное одеяло", Rooms.Presents(p)); if (!p.Small) Assert.AreEqual("Соседи подарили на новоселье цветы", Rooms.Presents(bare.With(1, 1, 2)));
                for (int seed = 0; seed < 12; seed++) foreach (bool dusk in new[] { false, true })
                {
                    var cat = new HouseLife(p, seed, dusk).Cat; StringAssert.StartsWith("котёнок ", cat.Name); Assert.AreEqual(0, cat.Coat); Assert.Less(cat.Size, HouseLife.CATSIZE); Assert.AreEqual(dusk && !p.Small, cat.Rug, "in the evening it plays with the yarn"); Assert.Less(Math.Abs(cat.U), p.A); Assert.Less(Math.Abs(cat.W), p.B); if (!cat.Rug) Assert.AreEqual(Rooms.BED, cat.Lift, .04);
                    var usual = new HouseLife(bare, seed, dusk).Cat; if (usual != null) { StringAssert.DoesNotStartWith("котёнок", usual.Name); Assert.AreEqual(HouseLife.CATSIZE, usual.Size); }
                }
            }
        }

        [Test]
        public void TheChairsAreAsHighAsTheStools() => Assert.AreEqual(.165, (Rooms.SEATY + Rooms.SEATHICK) * Herds.TEACHAIR, .003);

        [Test]
        public void ItIsToldWhenceTheyAre()
        {
            var p = Rooms.Sample("bld_house_v0"); Assert.AreEqual("", Rooms.Whence(p)); Assert.AreEqual("Крашеные стулья сделали в столярной", Rooms.Whence(p.With(1, 0))); Assert.AreEqual("Половик соткали в ткацкой", Rooms.Whence(p.With(0, 1))); for (int f = 0; f < 3; f++) for (int c = 0; c < 3; c++) Assert.LessOrEqual(Rooms.Whence(p.With(f, c)).Length, 92);
        }
    }
}
