// The cells on which a building would fit (step U847).
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class VacancyTests
    {
        Construction town; LandShape land;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => 1000000 }; town.Campaign.Stage = 2;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings();
        }

        static int Through(Vacancy v, string kind, Building gone, double x, double z) { int n = 0; do { v.Look(kind, gone, x, z); n++; } while (!v.Done && n < 5000); return n; }

        // the cells of every place that PlaceCheck allows within the circle; those of places outside it are not looked at
        HashSet<int> Asked(string kind, Building gone, double x, double z)
        {
            var all = new HashSet<int>(); int mi = (int)x - 1, mj = (int)z - 1, R = Vacancy.REACH;
            for (int j = -R; j <= R; j++) for (int i = -R; i <= R; i++) if (i * i + j * j <= R * R && land.Inb(mi + i, mj + j) && land.Inb(mi + i + 1, mj + j + 1) && (gone == null ? town.PlaceCheck(mi + i, mj + j, kind) : town.MoveCheck(gone, mi + i, mj + j)) == "") foreach (int c in town.Cells(kind, mi + i, mj + j)) all.Add(c);
            return all;
        }
        HashSet<int> Shown(Vacancy v) { var a = new HashSet<int>(); for (int c = 0; c < land.N; c++) if (v.Open(c)) a.Add(c); Assert.AreEqual(a.Count, v.Count); return a; }

        [Test]
        public void ExactlyThePlacesThatFit([Values("house", "bayStilt", "lumber", "quarry", "fisher", "pier", "school", "inn", "shipyard")] string kind)
        {
            var h = town.Hall; var v = new Vacancy(town); Assert.Greater(Through(v, kind, null, h.I + 3, h.J + 4), 1, "not all at once"); var want = Asked(kind, null, h.I + 3, h.J + 4); CollectionAssert.AreEquivalent(want, Shown(v)); if (kind == "house") Assert.Greater(v.Count, 60);
        }

        [Test]
        public void ItFollowsWhatIsBuiltAndWhereOneLooks()
        {
            var h = town.Hall; var v = new Vacancy(town); Through(v, "house", null, h.I + 1, h.J + 1); int marks = v.Marks, was = v.Count; v.Look("house", null, h.I + 1, h.J + 1); Assert.AreEqual(marks, v.Marks, "nothing new"); Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); Assert.IsTrue(v.Open(land.Idx(i, j)));
            var b = new Building { T = "house", I = i, J = j, Done = true, Prog = 1 }; town.List.Add(b); town.IndexBuildings(); v.Look("house", null, h.I + 1, h.J + 1); Assert.Greater(v.Count, was / 2, "what was known does not vanish while it is asked about again"); Through(v, "house", null, h.I + 1, h.J + 1); Assert.IsFalse(v.Open(land.Idx(i, j))); CollectionAssert.AreEquivalent(Asked("house", null, h.I + 1, h.J + 1), Shown(v));
            Through(v, "house", b, h.I + 1, h.J + 1); Assert.IsTrue(v.Open(land.Idx(i, j)), "its own place is free for the one that is moved"); CollectionAssert.AreEquivalent(Asked("house", b, h.I + 1, h.J + 1), Shown(v));
            v.Look(null, null, 0, 0); Assert.AreEqual(0, v.Count); Assert.AreEqual(0, Shown(v).Count);
        }

        [Test]
        public void ThePlaceSuggestedForAMoveFitsAndIsTheNearest()
        {
            Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); var b = new Building { T = "house", I = i, J = j, Done = true, Prog = 1 }; town.List.Add(b); town.IndexBuildings(); Assert.IsTrue(town.SuggestMove(b, out int si, out int sj)); Assert.AreEqual("", town.MoveCheck(b, si, sj));
            double D(int x, int y) => (x - i) * (x - i) + (y - j) * (y - j); for (int y = j - 8; y <= j + 8; y++) for (int x = i - 8; x <= i + 8; x++) if (land.Inb(x, y) && land.Inb(x + 1, y + 1) && System.Math.Max(System.Math.Abs(x - i), System.Math.Abs(y - j)) >= 2 && town.MoveCheck(b, x, y) == "") Assert.GreaterOrEqual(D(x, y), D(si, sj));
        }
    }
}
