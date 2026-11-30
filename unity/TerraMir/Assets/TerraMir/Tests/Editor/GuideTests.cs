// Checks the «Синий пролив» guide (step U15) against the prototype's new game: the chapters follow each other
// as the shore is changed and the first buildings are finished (phaseInfo), the card shows a site's progress
// (waiting122, syncBayUI), and the first press drags the shore out at the place earthDemo() picks
// (a = 12.5, 19.5, b = 12.5, 21.5: only cell 1482 becomes land, for free, and can be undone).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class GuideTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk;
        double t;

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
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        string Line() { Guide.Card(works, sites, out string l, out string s); return l + " | " + s; }

        [Test]
        public void ANewGameBeginsWithTheShore()
        {
            CollectionAssert.AreEqual(new[] { "Родная бухта", "Зажмите край берега и проведите к воде. Земля вытянется на той же высоте. Первый участок до четырёх клеток мелководья бесплатный.", "Изменить берег", "earth" }, Guide.Phase(works, sites));
            Assert.AreEqual("СЛЕДУЮЩИЙ ШАГ | Расширить берег", Line());
        }

        [Test]
        public void TheShoreDemoIsThePrototypes()
        {
            Assert.IsTrue(Guide.EarthDemo(land, lands, works, out double ax, out double az, out double bx, out double bz));
            Assert.AreEqual(new[] { 12.5, 19.5, 12.5, 21.5 }, new[] { ax, az, bx, bz });
            int c = Guide.CellAt(land, bx, bz);
            Assert.AreEqual(1482, c);
            works.Brush = 3; works.Mode = EarthMode.Raise;
            works.Demo(c);
            Assert.AreEqual(EarthMode.Extend, works.Mode); Assert.AreEqual(1, works.Brush);
            Assert.IsNotNull(works.Op);
            CollectionAssert.AreEqual(new Dictionary<int, int> { { 1482, 2 } }, works.Op.Cells);
            Assert.AreEqual(0, works.Op.Stone, "the first shallow cells are free");
            Assert.AreEqual(1, works.UndoCount, "«↶ Назад» takes it back");
            Assert.IsFalse(works.DidEarth, "nothing is real before «Готово»");
            Assert.IsTrue(works.Undo());
            Assert.IsNull(works.Op);
            Assert.IsTrue(works.Confirm() == false);
        }

        [Test]
        public void TheChaptersFollowTheBuildings()
        {
            works.Stock.Wood = 30;
            works.DidEarth = true;
            Assert.AreEqual("house", Guide.Phase(works, sites)[3]);
            Assert.AreEqual("СЛЕДУЮЩИЙ ШАГ | Построить первый дом", Line());
            Assert.IsNull(Guide.Waiting(sites, "house"));

            var h = sites.Place(15, 13, "house");
            Assert.AreSame(h, Guide.Waiting(sites, "house"));
            Assert.AreEqual("ИДЁТ СТРОЙКА | Дом с крыльцом · 0%", Line());
            Assert.IsTrue(Run(() => h.Prog >= .5, 60));
            StringAssert.StartsWith("ИДЁТ СТРОЙКА | Дом с крыльцом · ", Line());
            Assert.IsTrue(Run(() => h.Done, 60));

            Assert.AreEqual(new[] { "Лес у берега", "Поставьте дом лесорубов возле деревьев. Первый работник начнёт приносить брёвна на склад.", "Выбрать место · 3 бревна", "lumber" }, Guide.Phase(works, sites));
            Assert.AreEqual("СЛЕДУЮЩИЙ ШАГ | Поставить дом лесорубов", Line());
            Assert.IsTrue(sites.SuggestSpot("lumber", out int i, out int j));
            var l = sites.Place(i, j, "lumber");
            Assert.AreEqual("ИДЁТ СТРОЙКА | Дом лесорубов · 0%", Line());
            Assert.IsTrue(Run(() => l.Done, 60));

            Assert.AreEqual("gather", Guide.Phase(works, sites)[3]);
            Assert.AreEqual("СЛЕДУЮЩИЙ ШАГ | Поставить хижину собирателя", Line());
            Assert.IsTrue(sites.SuggestSpot("gather", out i, out j));
            var g = sites.Place(i, j, "gather");
            Assert.AreEqual("ИДЁТ СТРОЙКА | Хижина собирателя · 0%", Line());
            Assert.IsTrue(Run(() => g.Done, 60));

            Assert.AreEqual("Гавань в проливе", Guide.Phase(works, sites)[0]);
            Assert.AreEqual("СЛЕДУЮЩИЙ ШАГ | Построить причал", Line());
        }

        [Test]
        public void TheFirstHouseCountsOnlyWhenFinished()
        {
            works.DidEarth = true;
            sites.Place(15, 13, "house");
            Assert.AreEqual("house", Guide.Phase(works, sites)[3], "a site is not a house yet");
            Assert.IsNull(Guide.Waiting(sites, "earth"));
        }
    }
}
