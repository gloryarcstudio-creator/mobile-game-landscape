// The wood spreads from its edges, but not onto paths, monuments and old places (step U867).
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ForestEdgeTests
    {
        LandShape land; Lands lands; Construction town; Folk folk;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; lands.Found = lands.FoundC = lands.FoundD = true;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town };
        }
        void Spread(int times) { var m = typeof(Folk).GetMethod("Spread", BindingFlags.Instance | BindingFlags.NonPublic); for (int k = 0; k < times; k++) m.Invoke(folk, new object[] { 13.0 }); }

        // one tree alone in the world, beside a cell on which a tree may come up
        int Alone(System.Func<int, bool> beside)
        {
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_TREE) land.Obj[c] = 0;
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (land.Obj[c] != 0 || land.Bld[c] != 0 || !land.Inb(i + 1, j) || !beside(c + 1) || land.Obj[c + 1] != 0 || land.Bld[c + 1] != 0 || land.Rock[c + 1] != 0 || land.NeighbourAt(c + 1) || land.Heights[c + 1] < 2 || lands.Hidden(c + 1) || lands.Hidden(c)) continue;
                if (town.List.Any(b => System.Math.Max(System.Math.Abs(i + 1 - b.I - .5), System.Math.Abs(j - b.J - .5)) < 3.6)) continue; land.Obj[c] = Flora.T_TREE; folk.GrowS[c] = 1; return c;
            }
            Assert.Fail("no such place"); return -1;
        }

        [Test]
        public void ItGrowsOntoAFreeCellButNotOntoAPath()
        {
            int c = Alone(q => true); land.Path[c + 1] = 1; Assert.IsTrue(folk.Kept(c + 1)); Spread(60); Assert.AreEqual(0, land.Obj[c + 1], "the path stays free"); for (int q = 0; q < land.N; q++) if (q != c && land.Obj[q] == Flora.T_TREE) land.Obj[q] = 0; land.Path[c + 1] = 0; Assert.IsFalse(folk.Kept(c + 1)); Spread(60); Assert.AreEqual(Flora.T_TREE, land.Obj[c + 1], "free again, it is grown over");
        }

        [Test]
        public void AMonumentStaysFree()
        {
            Assert.AreEqual(0, folk.ClearMonuments(), "a new world has no trees there"); var on = new List<int>(); foreach (var w in IslandCampaign.Wonders) for (int j = w.Z - 1; j <= w.Z + 1; j++) for (int i = w.X - 1; i <= w.X + 1; i++) { on.Add(land.Idx(i, j)); Assert.IsTrue(folk.Kept(land.Idx(i, j))); }
            int c = on.First(q => land.Obj[q] == 0); land.Obj[c] = Flora.T_TREE; int v = land.ObjVersion; Assert.AreEqual(1, folk.ClearMonuments()); Assert.AreEqual(0, land.Obj[c]); Assert.Greater(land.ObjVersion, v);
        }
    }
}
