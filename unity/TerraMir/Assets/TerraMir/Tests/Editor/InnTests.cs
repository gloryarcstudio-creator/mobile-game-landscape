// Checks the inn of step U92 against the prototype's B.inn, lockReason, placeCheck, gate70, gateLast70, finishBuilding,
// popCap and info70: a pier, a market and 18 residents first; every 4×4 place in the start world where the prototype
// allows it (golden), with a gate in front of its door the travellers can reach; the gate's trees cleared with the
// place; a festival, a toast and three more places for residents when it opens; its last open gate kept free of
// decorations, earthworks, stairs and buildings (golden messages); and its panel line.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class InnTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor;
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
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites);
            works.Stock.Wood = 60; works.Stock.Planks = 60; works.Stock.Stone = 60;
            toasts.Clear();
            sites.Toast += (m, bad) => toasts.Add(m);
        }

        // placeCheck(i, j, 'inn') === '' in the prototype's start world
        const string PLACES = "3,2 4,2 5,2 6,2 2,3 3,3 4,3 5,3 6,3 2,4 3,4 4,4 5,4 2,5 3,5 4,5 2,6 3,6 16,10 17,10 18,10 19,10 16,11 17,11 18,11 19,11 15,12 16,12 17,12 18,12 15,13 16,13 17,13 18,13 15,14 9,15 2,16 9,16 10,16 11,16 2,17 9,17 10,17 2,18 3,18 8,18 2,19 3,19 4,19 5,19 6,19 7,19 8,19 2,20 3,20 4,20 5,20 6,20 7,20 8,20 2,21 3,21 4,21 5,21 6,21 7,21 8,21 2,22 3,22 4,22 5,22 6,22 7,22 8,22 2,23 3,23 4,23 5,23 6,23 7,23 8,23 2,24 3,24 4,24 5,24 6,24 7,24 8,24 9,24 10,24 11,24 12,24 13,24 14,24 15,24 3,25 4,25 5,25 6,25 7,25 8,25 9,25 10,25 11,25 12,25 13,25 14,25 15,25";
        const string GATE = "Перед постоялым двором нужна свободная ровная земля у входа, куда могут дойти путники";
        const string AT = "Здесь вход на постоялый двор: оставьте его свободным";
        const string NONE = ". Путников пока нет: они приходят с торговым кораблём";

        string Cells(IEnumerable<int> cs) => string.Join(" ", cs.Select(c => c % land.W + "," + c / land.W));

        void Unlock()
        {
            folk.Spawn(18);
            sites.List.Add(new Building { T = "pier", I = 30, J = 30, Done = true, Prog = 1 });     // out of the way under the clouds
            sites.List.Add(new Building { T = "market", I = 34, J = 30, Done = true, Prog = 1 });
        }

        [Test]
        public void TheLock()
        {
            var d = Construction.Kinds["inn"];
            Assert.AreEqual("Постоялый двор", d.Name); Assert.AreEqual(18, d.Wood); Assert.AreEqual(20, d.Planks); Assert.AreEqual(10, d.Stone); Assert.AreEqual(12, d.Time);
            Assert.IsTrue(d.One); Assert.IsTrue(Construction.Big("inn")); Assert.AreEqual(0, d.Max);
            Assert.AreEqual(System.Array.IndexOf(Construction.Menu, "windmill") + 1, System.Array.IndexOf(Construction.Menu, "inn"), "PLACE's order");
            const string LOCK = "Нужны причал, рынок и 18 жителей";
            Assert.AreEqual(LOCK, sites.LockReason("inn"));
            folk.Spawn(18);
            Assert.AreEqual(LOCK, sites.LockReason("inn"), "no pier, no market");
            sites.List.Add(new Building { T = "pier", I = 30, J = 30, Done = true, Prog = 1 });
            Assert.AreEqual(LOCK, sites.LockReason("inn"), "no market");
            var m = new Building { T = "market", I = 34, J = 30 };
            sites.List.Add(m);
            Assert.AreEqual(LOCK, sites.LockReason("inn"), "the market still being built");
            m.Done = true; m.Prog = 1;
            Assert.AreEqual("", sites.LockReason("inn"));
            folk.People.RemoveAt(0);
            Assert.AreEqual(LOCK, sites.LockReason("inn"), "17 residents");
        }

        [Test]
        public void ThePlacesAreThePrototypes()
        {
            Assert.AreEqual("16,13 17,13", Cells(sites.Gate(16, 10, "inn")), "gate70: the two cells in front of its door");
            Assert.AreEqual("17,13 18,13", Cells(sites.Gate(16, 10, "stable")));
            var want = new HashSet<int>(PLACES.Split(' ').Select(p => { var v = p.Split(','); return land.Idx(int.Parse(v[0]), int.Parse(v[1])); }));
            var r = sites.Reach();
            int n = 0; string first = "";
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "inn", r);
                    bool ok = why.Length == 0, should = want.Contains(land.Idx(i, j));
                    if (ok) n++;
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(108, n);
            Assert.AreEqual(GATE, sites.PlaceCheck(16, 14, "inn", r), "the prototype's first place without a gate");
            Assert.AreEqual("Здание перекроет проход", sites.PlaceCheck(15, 26, "inn", r));
        }

        [Test]
        public void ItsGateIsClearedToo()
        {
            Unlock();
            var trees = sites.Gate(2, 5, "inn").Where(c => land.Obj[c] == Flora.T_TREE).ToList();
            Assert.AreEqual(1, trees.Count, "a tree in front of 2,5");
            Assert.IsFalse(sites.Cells("inn", 2, 5).Any(c => Construction.NatObj(land.Obj[c])), "none on the place itself");
            int wood = works.Stock.Wood;
            var b = sites.Place(2, 5, "inn");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            foreach (int c in trees) Assert.AreEqual(0, land.Obj[c]);
            Assert.AreEqual(wood - 18 + Folk.GAIN_TREE, works.Stock.Wood);
            Assert.AreEqual("Такое здание уже есть", sites.PlaceCheck(16, 10, "inn"));
        }

        [Test]
        public void OpeningAndThreeMorePlaces()
        {
            Unlock();
            Assert.AreEqual(5, sites.PopCap());
            var b = sites.Place(16, 10, "inn");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            Assert.AreEqual(5, sites.PopCap(), "not while it is being built");
            toasts.Clear();
            b.Prog = 1; sites.Finish(b);
            Assert.IsTrue(sites.WorksAs("inn"));
            CollectionAssert.Contains(toasts, Construction.INN_OPEN);
            Assert.AreEqual(12, folk.FestT, 1e-9, "startFest(12)");
            Assert.AreEqual(8, sites.PopCap(), "popCap: + 3 with the inn");
            Assert.AreEqual(Construction.Kinds["inn"].Ok + NONE, sites.Info(b));
            sites.InnGuests = () => 2;
            Assert.AreEqual(Construction.Kinds["inn"].Ok + ". Сейчас здесь путников: 2", sites.Info(b));
            Assert.AreEqual("Уже построено", sites.LockReason("inn"));
        }

        [Test]
        public void TheLastGateStaysFree()
        {
            var b = new Building { T = "inn", I = 16, J = 10, Done = true, Prog = 1 };
            sites.List.Add(b); sites.IndexBuildings();
            int g1 = land.Idx(16, 13), g2 = land.Idx(17, 13), side = land.Idx(18, 13);
            Assert.IsTrue(sites.GateOpen(b));
            // with both gates open either may be taken
            Assert.AreEqual("", decor.Spot(g1, 10));
            Assert.AreEqual("", works.EarthReason(g1, land.Heights[g1] + 1));
            Assert.AreEqual("", sites.GateLast(new List<int> { g1 }));
            Assert.AreEqual(AT, sites.GateLast(new List<int> { g1, g2 }), "both at once");
            land.Obj[g1] = 10;   // a flower bed on the first
            Assert.AreEqual(AT, decor.Spot(g2, 10));
            Assert.AreEqual("", decor.Spot(g2, 10, g2), "the cell it is moved from");
            Assert.AreEqual(AT, works.EarthReason(g2, land.Heights[g2] + 1));
            // a house on it: of all the house places only 17,13 (golden)
            var r = sites.Reach(); var at = new List<string>();
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "house", r);
                    if (why.Contains("постоял") || why.Contains("путник")) at.Add(i + "," + j + " " + why);
                }
            Assert.AreEqual("17,13 " + AT, string.Join(" | ", at));
            // a staircase from it
            var stairs = new Stairs(land, lands, works.Stock) { GateLast = cs => sites.GateLast(cs) };
            int h0 = land.Heights[side];
            land.Heights[side] = land.Heights[g2] + 2;
            Assert.AreEqual(AT, stairs.Check(17, 13, 18, 13).Why);
            land.Heights[side] = h0;
            Assert.AreEqual(Construction.Kinds["inn"].Ok + NONE, sites.Info(b));
            // both taken: nothing more to keep free, and the panel says the way in is shut
            land.Obj[g2] = 10;
            Assert.IsFalse(sites.GateOpen(b));
            Assert.AreEqual("", decor.Spot(side, 10));
            Assert.AreEqual(Construction.Kinds["inn"].Ok + NONE + ". Вход перед постоялым двором занят: путники с корабля не дойдут", sites.Info(b));
            // a ruin keeps nothing free
            land.Obj[g2] = 0; b.Ruin = true;
            Assert.AreEqual("", sites.GateLast(new List<int> { g2 }));
        }
    }
}
