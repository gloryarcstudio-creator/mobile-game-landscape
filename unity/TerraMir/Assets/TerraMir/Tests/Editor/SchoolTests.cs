// Checks the school of step U90 against the prototype's B.school, lockReason, placeCheck (with schYard and schYardUse),
// the big place's clearing and finishBuilding: a house of the second level and 16 residents first; every 4×4 place
// in the start world where the prototype allows it, and the two where only the yard is missing (golden); its yard
// cleared of trees along with the place; a festival, a toast, 3 comfort and its panel line when it opens. Since step U648 the
// lessons run in this valley's endless summer too, so the texts no longer name the seasons (the lessons: LessonsTests).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SchoolTests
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
            works.Stock.Wood = 60; works.Stock.Planks = 60; works.Stock.Stone = 60;
            toasts.Clear();
            sites.Toast += (m, bad) => toasts.Add(m);
        }

        // placeCheck(i, j, 'school') === '' in the prototype's start world
        const string PLACES = "3,2 4,2 5,2 6,2 2,3 3,3 4,3 5,3 6,3 2,4 3,4 4,4 5,4 2,5 3,5 4,5 2,6 3,6 16,10 17,10 18,10 19,10 16,11 17,11 18,11 19,11 15,12 16,12 17,12 18,12 15,13 16,13 17,13 18,13 15,14 16,14 9,15 2,16 9,16 10,16 11,16 2,17 9,17 10,17 11,17 2,18 3,18 8,18 2,19 3,19 4,19 5,19 6,19 7,19 8,19 2,20 3,20 4,20 5,20 6,20 7,20 8,20 2,21 3,21 4,21 5,21 6,21 7,21 8,21 2,22 3,22 4,22 5,22 6,22 7,22 8,22 2,23 3,23 4,23 5,23 6,23 7,23 8,23 2,24 3,24 4,24 5,24 6,24 7,24 8,24 9,24 10,24 11,24 12,24 13,24 14,24 15,24 3,25 4,25 5,25 6,25 7,25 8,25 9,25 10,25 11,25 12,25 13,25 14,25 15,25 6,26 7,26 8,26 9,26 10,26 11,26 12,26 13,26 14,26";
        const string YARD = "Перед школой нужен двор: ровная свободная земля перед входом, куда могут дойти дети";

        void Unlock()
        {
            folk.Spawn(16);
            sites.List.Add(new Building { T = "house", I = 30, J = 30, Lvl = 2, Done = true, Prog = 1 });   // a house of the second level, out of the way under the clouds
        }

        [Test]
        public void TheLock()
        {
            var d = Construction.Kinds["school"];
            Assert.AreEqual("Школа", d.Name); Assert.AreEqual(16, d.Wood); Assert.AreEqual(22, d.Planks); Assert.AreEqual(8, d.Stone); Assert.AreEqual(12, d.Time);
            Assert.IsTrue(d.One); Assert.IsTrue(Construction.Big("school")); Assert.AreEqual(0, d.Max);
            Assert.AreEqual(System.Array.IndexOf(Construction.Menu, "shipyard") + 1, System.Array.IndexOf(Construction.Menu, "school"), "PLACE's order");
            const string LOCK = "Нужны дом второго уровня, где растут дети, и 16 жителей";
            Assert.AreEqual(LOCK, sites.LockReason("school"));
            folk.Spawn(16);
            var h = new Building { T = "house", I = 30, J = 30, Lvl = 1, Done = true, Prog = 1 };
            sites.List.Add(h);
            Assert.AreEqual(LOCK, sites.LockReason("school"), "a house of the first level");
            h.Lvl = 2; h.Done = false;
            Assert.AreEqual(LOCK, sites.LockReason("school"), "being built up");
            h.Done = true;
            Assert.AreEqual("", sites.LockReason("school"));
            folk.People.RemoveAt(0);
            Assert.AreEqual(LOCK, sites.LockReason("school"), "15 residents");
        }

        [Test]
        public void ThePlacesAreThePrototypes()
        {
            Assert.AreEqual("14,13 15,13 16,13 17,13 18,13 19,13 14,12 19,12", string.Join(" ", sites.SchYard(16, 10).Select(c => c % land.W + "," + c / land.W)));
            Assert.AreEqual(8, sites.SchYardUse(16, 10, c => true).Count);
            var want = new HashSet<int>(PLACES.Split(' ').Select(p => { var v = p.Split(','); return land.Idx(int.Parse(v[0]), int.Parse(v[1])); }));
            var r = sites.Reach();
            int n = 0; string first = ""; var yard = new List<string>();
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "school", r);
                    bool ok = why.Length == 0, should = want.Contains(land.Idx(i, j));
                    if (ok) n++;
                    if (why == YARD) yard.Add(i + "," + j);
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(119, n);
            Assert.AreEqual("17,14 5,26", string.Join(" ", yard), "only the yard is missing there");
        }

        [Test]
        public void ItsYardIsClearedToo()
        {
            Unlock();
            var trees = sites.SchYard(4, 5).Where(c => land.Obj[c] == Flora.T_TREE).ToList();
            Assert.AreEqual(4, trees.Count, "four trees in front of 4,5");
            Assert.IsFalse(sites.Cells("school", 4, 5).Any(c => Construction.NatObj(land.Obj[c])), "none on the place itself");
            int wood = works.Stock.Wood;
            var b = sites.Place(4, 5, "school");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            foreach (int c in trees) Assert.AreEqual(0, land.Obj[c]);
            Assert.AreEqual(wood - 16 + 4 * Folk.GAIN_TREE, works.Stock.Wood);
            CollectionAssert.Contains(toasts, "Площадку под стройку расчистили: дерево +" + 4 * Folk.GAIN_TREE);
            Assert.AreEqual("Такое здание уже есть", sites.PlaceCheck(16, 10, "school"));
        }

        [Test]
        public void OpeningAndComfort()
        {
            Unlock();
            var b = sites.Place(16, 10, "school");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            int before = sites.Comfort();
            toasts.Clear();
            b.Prog = 1; sites.Finish(b);
            Assert.IsTrue(sites.WorksAs("school"));
            CollectionAssert.Contains(toasts, Construction.SCHOOL_OPEN);
            Assert.AreEqual(12, folk.FestT, 1e-9, "startFest(12)");
            Assert.AreEqual(before + 3, sites.Comfort());
            Assert.AreEqual("Днём дети ходят сюда на уроки, а по звонку выбегают на перемену. Школа добавляет 3 уюта", sites.Info(b));
            Assert.AreEqual("Уже построено", sites.LockReason("school"));
        }
    }
}
