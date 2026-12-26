// No trees in the sea (step U901, Core/WetFeet): those of the campaign's valley whose foot lies under the water go, the others stay; a tree whose shore is dug away goes too, and none comes up there.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WetFeetTests
    {
        static (LandShape land, LandSurface surface, Folk folk) World(string name, bool campaign)
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/" + name).text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var s = new LandSurface(land); s.RebuildAll();
            return (land, s, new Folk(land, lands, 24, 14, 7, new Stock()) { Climbs = campaign });
        }

        static int[] Trees(LandShape land) => Enumerable.Range(0, land.N).Where(c => land.Obj[c] == Flora.T_TREE).ToArray();

        [Test]
        public void TheTreesInTheSeaGoAndTheOthersStay()
        {
            var (land, _, folk) = World("world-u455", true); var had = Trees(land); int n = folk.Drown(true); var left = Trees(land); Assert.Greater(n, 0); Assert.Less(n, 12); Assert.AreEqual(had.Length - n, left.Length);
            foreach (int c in left) Assert.GreaterOrEqual(Flora.Place(land, c, 1).Y, LandShape.WATER); foreach (int c in had.Except(left)) Assert.Less(Flora.Place(land, c, 1).Y, LandShape.WATER + .02);
            Assert.AreEqual(0, folk.Drown(true)); Assert.IsEmpty(folk.DyingList);
        }

        [Test]
        public void ATreeWhoseShoreIsDugAwayGoes()
        {
            var (land, s, folk) = World("world-u455", true); folk.Drown(true); int at = Trees(land).First(c => { int i = c % land.W, j = c / land.W; if (i < 4 || j < 4 || i > land.W - 5 || j > land.H - 5 || land.Heights[c] != 2) return false; for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) if (land.Heights[c + v * land.W + u] < 2) return false; return true; });
            folk.Mark[at] = 1; for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) if (u != 0 || v != 0) { int c = at + v * land.W + u; land.Obj[c] = 0; land.Heights[c] = 0; land.SetLevel(c, 0); land.CurY[c] = land.TgtY[c]; }
            s.RebuildAll(); int was = Trees(land).Length; Assert.IsTrue(folk.Soaked(at)); int n = folk.Drown(false); Assert.GreaterOrEqual(n, 1); Assert.AreEqual(was - n, Trees(land).Length); Assert.AreEqual(0, land.Obj[at]); Assert.AreEqual(0, folk.Mark[at]); Assert.IsTrue(folk.DyingList.Any(d => d.C == at));
        }

        [Test]
        public void ThePagesWorldsKeepThem()
        {
            foreach (string name in new[] { "world", "world-u455" }) { var (land, _, folk) = World(name, false); int was = Trees(land).Length; Assert.AreEqual(0, folk.Drown(true)); Assert.AreEqual(was, Trees(land).Length); Assert.IsFalse(Enumerable.Range(0, land.N).Any(folk.Soaked)); }
        }
    }
}
