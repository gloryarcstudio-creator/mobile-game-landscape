// Checks the shipyard of step U85 against the prototype's B.shipyard, lockReason, placeCheck and yardRot: open land on the
// east and 14 residents first; a 4×4 place whose middle 2×2 is dry land on level 0 while the ring round it may stand in
// the water, right by open water; every place in the start world where the prototype allows it, with the side its
// slipway looks to (golden); placing it clears its trees, bushes and boulders (the trees' wood to the store), turns it
// to the water and lays it over its wet cells; only one; «Готово: Верфь» when it is finished.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ShipyardTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk;
        readonly List<string> toasts = new List<string>();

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
            toasts.Clear();
            sites.Toast += (m, bad) => toasts.Add(m);
        }

        // placeCheck(i, j, 'shipyard') === '' in the prototype's start world, with round(yardRot(i, j) / (π/2))
        const string PLACES = "2,1,-1 3,1,-1 4,1,-1 5,1,2 6,1,2 7,1,2 8,1,1 9,1,1 17,1,1 1,2,2 2,2,2 3,2,2 4,2,2 5,2,2 6,2,2 1,3,2 2,3,-1 3,3,2 1,4,2 2,4,-1 1,5,-1 2,5,-1 21,5,1 1,6,-1 2,6,-1 1,7,0 20,9,1 19,10,1 20,10,1 18,11,1 19,11,1 20,11,1 18,12,1 19,12,1 20,12,1 17,13,1 18,13,1 19,13,1 16,14,0 17,14,0 18,14,1 19,14,1 1,15,2 17,15,0 18,15,0 1,16,2 2,16,-1 11,16,0 17,16,0 1,17,-1 2,17,-1 9,17,0 10,17,0 11,17,0 1,18,-1 2,18,-1 8,18,1 9,18,1 10,18,0 11,18,0 1,19,-1 2,19,-1 8,19,1 9,19,1 1,20,-1 2,20,-1 8,20,1 9,20,1 1,21,-1 2,21,-1 8,21,1 9,21,1 1,22,-1 2,22,-1 8,22,1 9,22,1 1,23,0 2,23,-1 8,23,1 9,23,1 10,23,2 11,23,2 12,23,2 13,23,2 14,23,2 15,23,2 1,24,0 2,24,0 8,24,0 9,24,0 10,24,2 11,24,2 12,24,2 13,24,2 14,24,2 15,24,2";

        void Grow(int n) { folk.Spawn(n); }

        [Test]
        public void TheLock()
        {
            Assert.IsTrue(Construction.Big("shipyard")); Assert.IsTrue(Construction.Kinds["shipyard"].One);
            var d = Construction.Kinds["shipyard"];
            Assert.AreEqual("Верфь", d.Name); Assert.AreEqual(14, d.Wood); Assert.AreEqual(18, d.Planks); Assert.AreEqual(10, d.Stone); Assert.AreEqual(10, d.Time);
            CollectionAssert.Contains(Construction.Menu, "shipyard");
            const string LOCK = "Нужны открытая земля на востоке и 14 жителей";
            Grow(14);
            Assert.AreEqual(LOCK, sites.LockReason("shipyard"), "the east land still under the clouds");
            lands.FoundC = true; Grow(13);
            Assert.AreEqual(LOCK, sites.LockReason("shipyard"), "13 residents");
            Grow(14);
            Assert.AreEqual("", sites.LockReason("shipyard"));
        }

        [Test]
        public void ThePlacesAreThePrototypes()
        {
            var want = new Dictionary<int, int>();
            foreach (var p in PLACES.Split(' ')) { var v = p.Split(','); want[land.Idx(int.Parse(v[0]), int.Parse(v[1]))] = int.Parse(v[2]); }
            var r = sites.Reach();
            int n = 0; string first = "";
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "shipyard", r);
                    bool ok = why.Length == 0, should = want.ContainsKey(land.Idx(i, j));
                    if (ok) n++;
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(96, n);
            foreach (var kv in want)
                Assert.AreEqual(kv.Value * System.Math.PI / 2, sites.YardRot(kv.Key % land.W, kv.Key / land.W), 1e-12, "yardRot at " + kv.Key % land.W + "," + kv.Key / land.W);

            // some of the prototype's reasons
            Assert.AreEqual("Нужна ровная площадка 4×4: выровняйте землю", sites.PlaceCheck(10, 10, "shipyard", r));
            Assert.AreEqual("Место занято", sites.PlaceCheck(12, 14, "shipyard", r));
            Assert.AreEqual("Эта земля ещё скрыта облаками", sites.PlaceCheck(30, 30, "shipyard", r));
            // a decoration on the place is not cleared by itself (a tree is: 3,1 has one)
            int c = land.Idx(18, 14);
            land.Obj[c] = 12;
            Assert.AreEqual("Сначала расчистите место", sites.PlaceCheck(17, 14, "shipyard", r));
            land.Obj[c] = Flora.T_TREE;
            Assert.AreEqual("", sites.PlaceCheck(17, 14, "shipyard", r));
            Assert.AreEqual("Сначала расчистите место", sites.PlaceCheck(17, 14, "house", r), "a small building's place is not");
        }

        [Test]
        public void PlacingAndFinishing()
        {
            lands.FoundC = true; Grow(14);
            works.Stock.Wood = 30; works.Stock.Planks = 30; works.Stock.Stone = 30;
            var cells = sites.Cells("shipyard", 3, 1);
            Assert.AreEqual(16, cells.Count);
            int trees = cells.Count(x => land.Obj[x] == Flora.T_TREE), nat = cells.Count(x => Construction.NatObj(land.Obj[x]));
            int wet = cells.Count(x => land.Heights[x] <= 1);
            Assert.AreEqual(2, trees, "3,1 has two trees on it"); Assert.AreEqual(2, nat); Assert.AreEqual(4, wet, "and four wet cells");

            var b = sites.Place(3, 1, "shipyard");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            Assert.AreEqual(-System.Math.PI / 2, b.Rot, 1e-12, "the slipway looks to the water");
            Assert.AreEqual(30 - 14 + 2 * trees, works.Stock.Wood); Assert.AreEqual(12, works.Stock.Planks); Assert.AreEqual(20, works.Stock.Stone);
            foreach (int x in cells) { Assert.IsFalse(Construction.NatObj(land.Obj[x])); Assert.AreNotEqual(0, land.Bld[x], "laid over all its cells, the wet ones too"); }
            if (trees > 0) Assert.IsTrue(toasts.Contains("Площадку под стройку расчистили: дерево +" + 2 * trees));
            Assert.AreEqual("Такое здание уже есть", sites.PlaceCheck(17, 14, "shipyard"));
            Assert.AreEqual("Уже построено", sites.LockReason("shipyard"));

            toasts.Clear();
            sites.Finish(b);
            Assert.IsTrue(b.Done); Assert.IsTrue(sites.WorksAs("shipyard"));
            CollectionAssert.Contains(toasts, "Готово: Верфь");
            Assert.IsTrue(double.IsNaN(new Building().Rot));
        }
    }
}
