// Checks the bridges (step U32) against the running prototype: bridgeCheck's answers from a shore over the strait,
// the cost of 2 wood a water cell and confirmOp's toasts, the deck's level (bridgeLvl, standY), the residents' way over
// it (reach, canStep) and the island it opens (afterChange), the clouds kept away from a bridge, the land at its ends
// that cannot be dug or built on, boats that cannot pass under, the save's br entries, and bridgeGeo's mesh (vertex
// count, sums, bounds and linear colours of the prototype's merged geometry).
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BridgeTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Bridges bridges; string said; bool saidBad;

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
            bridges = new Bridges(land, lands, works.Stock);
            bridges.Toast += (m, bad) => { said = m; saidBad = bad; };
        }

        static void Same(int[] want, Bridge b, string what) =>
            CollectionAssert.AreEqual(want, new[] { b.Ai, b.Aj, b.Di, b.Dj, b.N, b.Ha, b.Hb }, what);

        int C(int i, int j) => land.Idx(i, j);

        [Test]
        public void TheCheckFromShoreToShore()
        {
            var a = bridges.Check(21, 12, 25, 12);
            Assert.IsTrue(a.Ok, a.Why);
            Same(new[] { 21, 12, 1, 0, 3, 2, 2 }, a.Br, "over the strait to the island");
            var b = bridges.Check(16, 3, 16, 5);
            Assert.IsTrue(b.Ok, b.Why);
            Same(new[] { 16, 3, 0, 1, 1, 2, 3 }, b.Br, "one cell, up a level");
            var far = bridges.Check(21, 12, 35, 12);
            Assert.IsTrue(far.Ok, "a finger past the shore: the bridge stops at the first land");
            Same(new[] { 21, 12, 1, 0, 3, 2, 2 }, far.Br, "the same bridge");

            Assert.AreEqual("Ведите мост через воду до другого берега", bridges.Check(21, 12, 22, 12).Why);
            Assert.IsNotNull(bridges.Check(21, 12, 22, 12).Br, "one cell: shown red");
            Assert.AreEqual("Ведите мост через воду до другого берега", bridges.Check(21, 12, 21, 13).Why);
            Assert.AreEqual("Начните мост на суше", bridges.Check(22, 12, 25, 12).Why);
            Assert.IsNull(bridges.Check(22, 12, 25, 12).Br);
            Assert.AreEqual("Доведите мост до другого берега", bridges.Check(21, 12, 24, 12).Why);
            Assert.IsNull(bridges.Check(21, 12, 21, 12).Br, "no stroke yet: nothing shown");
            Assert.AreEqual("Мост соединит берега", Bridges.Note(a));
            Assert.AreEqual("Ведите от берега через воду до другого берега. Клетка моста стоит 2 дерева.", Bridges.Hint);
        }

        [Test]
        public void ItCostsTwoWoodAWaterCell()
        {
            var a = bridges.Check(21, 12, 25, 12);
            Assert.AreEqual(6, Bridges.Cost(a.Br));
            Assert.AreEqual("Дерево 6", bridges.CostText(a));
            works.Stock.Wood = 5;
            Assert.IsTrue(bridges.Short(a));
            Assert.IsFalse(bridges.Build(a));
            Assert.AreEqual("Не хватает дерева: нужно 6, есть 5", said); Assert.IsTrue(saidBad);
            Assert.AreEqual(0, land.Bridges.Count);
            Assert.IsFalse(bridges.Build(bridges.Check(21, 12, 24, 12)));
            Assert.AreEqual("Доведите мост до другого берега", said);

            works.Stock.Wood = 10;
            Assert.IsFalse(bridges.Short(a));
            int ver = land.BridgeVersion;
            Assert.IsTrue(bridges.Build(a));
            Assert.AreEqual("Мост построен", said); Assert.IsFalse(saidBad);
            Assert.AreEqual(4, works.Stock.Wood);
            Assert.AreEqual(1, land.Bridges.Count);
            Assert.Greater(land.BridgeVersion, ver, "the view builds the bridges again");
            Assert.AreEqual("Здесь уже есть мост", bridges.Check(21, 12, 25, 12).Why);
            Assert.AreEqual("Здесь уже есть мост", bridges.Check(25, 12, 21, 12).Why, "from the other shore");
            Assert.AreEqual("Доведите мост до другого берега", bridges.Check(21, 13, 25, 13).Why);
        }

        [Test]
        public void TheDeckAndTheWayOver()
        {
            Assert.IsFalse(folk.CanStep(C(21, 12), C(22, 12)), "water before");
            Assert.AreEqual(0, sites.Reach()[C(25, 12)]);
            Assert.IsTrue(sites.WaterAt(C(22, 12)));
            works.Stock.Wood = 20;
            Assert.IsTrue(bridges.Build(bridges.Check(21, 12, 25, 12)));
            CollectionAssert.AreEqual(new[] { C(22, 12), C(23, 12), C(24, 12) }, Enumerable.Range(0, land.N).Where(c => land.BridgeAt[c] != 0).ToArray());
            Assert.AreEqual(1, land.BridgeEnd[C(21, 12)]); Assert.AreEqual(1, land.BridgeEnd[C(25, 12)]);
            Assert.AreEqual(2, land.Lvl(C(22, 12)), 1e-12);
            Assert.AreEqual(1, land.Heights[C(22, 12)], "the water stays under it");
            Assert.AreEqual(0.6019738218658727, land.SampleY(22.5, 12.5), 1e-4);
            Assert.AreEqual(1.29, land.StandY(22.5, 12.5), 1e-6, "the deck: 2 levels and .09");
            Assert.IsTrue(folk.CanStep(C(21, 12), C(22, 12)));
            Assert.IsFalse(folk.CanStep(C(24, 12), C(25, 12)), "the island is still under the clouds");
            Assert.AreNotEqual(0, sites.Reach()[C(25, 12)], "the residents reach the island");
            Assert.IsFalse(sites.WaterAt(C(22, 12)));
            Assert.IsFalse(sites.Navigable(C(22, 12)), "boats do not pass under");

            Assert.IsFalse(lands.Found);
            int wood = works.Stock.Wood, stone = works.Stock.Stone; string found = null;
            var disc = new Discovery(land, lands, sites, works.Stock);
            disc.Toast += m => found = m;
            disc.AfterChange();
            Assert.IsTrue(lands.Found, "the clouds over the island part");
            Assert.AreEqual(Discovery.FoundText, found);
            Assert.AreEqual(wood + 10, works.Stock.Wood); Assert.AreEqual(stone + 10, works.Stock.Stone);
            Assert.IsTrue(folk.CanStep(C(24, 12), C(25, 12)), "and the residents step onto it");

            // a bridge one level up: the deck halfway
            Assert.IsTrue(bridges.Build(bridges.Check(16, 3, 16, 5)));
            Assert.AreEqual(2.5, land.Lvl(C(16, 4)), 1e-12);
            Assert.AreEqual(1.59, land.StandY(16.5, 4.5), 1e-6);
        }

        [Test]
        public void ItsEndsCannotBeDugOrBuiltOn()
        {
            works.Stock.Wood = 20;
            Assert.IsTrue(bridges.Build(bridges.Check(21, 12, 25, 12)));
            Assert.AreEqual("Здесь стоит мост", works.EarthReason(C(22, 12), 0));
            Assert.AreEqual("Здесь стоит мост", works.EarthReason(C(21, 12), 3), "its end");
            // the flat land 2×2 at (20, 11) holds the bridge's west end at (21, 12)
            foreach (var c in new[] { C(20, 11), C(21, 11), C(20, 12), C(21, 12) }) { land.Obj[c] = 0; Assert.AreEqual(2, land.Heights[c]); }
            Assert.AreEqual("Здесь выход с моста", sites.PlaceCheck(20, 11, "house", null));
        }

        [Test]
        public void TheCloudsStayAwayFromABridge()
        {
            int c = C(39, 1), d = C(25, 19);
            Assert.AreEqual(1, lands.RegionC[c]); Assert.AreEqual(1, lands.RegionD[d]);
            Assert.IsTrue(lands.Hidden(c)); Assert.IsTrue(lands.Hidden(d));
            land.Bridges.Add(new Bridge { Ai = 38, Aj = 1, Di = 1, Dj = 0, N = 1, Ha = 2, Hb = 2 });
            land.Bridges.Add(new Bridge { Ai = 25, Aj = 18, Di = 0, Dj = 1, N = 1, Ha = 2, Hb = 2 });
            land.IndexBridges();
            Assert.IsFalse(lands.Hidden(c), "the east land's clouds keep off the bridge");
            Assert.IsFalse(lands.Hidden(d), "and the observatory islet's");
        }

        [Test]
        public void BridgesAreSavedAndCounted()
        {
            var jr = new Journal(land, lands, works, sites, folk);
            int k = System.Array.FindIndex(jr.Deeds, x => x.T == "Постройте три моста");
            Assert.That(k, Is.GreaterThanOrEqualTo(0));
            Assert.AreEqual(0, jr.Deeds[k].V());
            works.Stock.Wood = 20;
            Assert.IsTrue(bridges.Build(bridges.Check(21, 12, 25, 12)));
            Assert.IsTrue(bridges.Build(bridges.Check(16, 3, 16, 5)));
            Assert.AreEqual(2, jr.Deeds[k].V());

            var s = SaveGame.Capture(land, lands, works, sites, folk);
            Assert.AreEqual(2, s.br.Length);
            string json = JsonUtility.ToJson(s);
            StringAssert.Contains("\"br\":[{\"ai\":21,\"aj\":12,\"di\":1,\"dj\":0,\"n\":3,\"ha\":2,\"hb\":2},{\"ai\":16,\"aj\":3,\"di\":0,\"dj\":1,\"n\":1,\"ha\":2,\"hb\":3}]", json);

            land.Bridges.Clear(); land.IndexBridges();
            Assert.AreEqual(0, land.BridgeAt[C(22, 12)]);
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land, lands, works, sites, folk));
            Assert.AreEqual(2, land.Bridges.Count);
            Same(new[] { 16, 3, 0, 1, 1, 2, 3 }, land.Bridges[1], "loaded");
            Assert.AreEqual(1, land.BridgeAt[C(22, 12)]);
            Assert.AreEqual(2.5, land.Lvl(C(16, 4)), 1e-12);

            // a save without bridges, or with one that would leave the map
            s.br = new[] { new SavedBridge { ai = 68, aj = 5, di = 1, dj = 0, n = 3, ha = 2, hb = 2 } };
            Assert.IsTrue(SaveGame.Apply(s, land, lands, works, sites, folk));
            Assert.AreEqual(0, land.Bridges.Count);
            Assert.AreEqual(0, land.BridgeAt[C(22, 12)]);
        }

        // bridgeGeo(b) as the prototype merges it: 36 vertices a box, one colour a box (linear)
        static void Geo(Bridge b, int n, double[] sum, double[] min, double[] max, double colours)
        {
            var m = BridgeMesh.Build(new[] { b });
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
                Assert.AreEqual(sum[q], s[q], .02, "sum " + q);
                Assert.AreEqual(min[q], lo[q], 1e-4, "min " + q);
                Assert.AreEqual(max[q], hi[q], 1e-4, "max " + q);
            }
            double cs = 0;
            foreach (int c in m.Col) cs += 3 * Evening.Lin(c).Sum();
            Assert.AreEqual(colours, cs, 1e-4, "colours");
        }

        [Test]
        public void TheMeshIsBridgeGeo()
        {
            Geo(new Bridge { Ai = 21, Aj = 12, Di = 1, Dj = 0, N = 3, Ha = 2, Hb = 2 }, 1620,
                new[] { 38148.21942901611, 1392.2639751434326, 20327.658697128296 },
                new[] { 21.886438369750977, -3.8652000427246094, 11.927143096923828 },
                new[] { 25.245492935180664, 1.5850000381469727, 13.056048393249512 }, 862.7573575079441);
            Geo(new Bridge { Ai = 16, Aj = 3, Di = 0, Dj = 1, N = 1, Ha = 2, Hb = 3 }, 1188,
                new[] { 19589.263679504395, 1517.9183824062347, 5480.008432865143 },
                new[] { 16.030702590942383, -3.8652000427246094, 3.823324680328369 },
                new[] { 16.93566131591797, 2.1938748359680176, 5.3930864334106445 }, 598.5959992110729);
            Assert.AreEqual(-3.8652, LandShape.ShoreLevel119(LandShape.DEEP_Y), 1e-6, "the posts go down to the deep floor");
        }
    }
}
