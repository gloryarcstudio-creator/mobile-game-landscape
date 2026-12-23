// Folk.Search and the bound of Folk.Steps (step U687): they answer as the whole search of the page does.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SearchTests
    {
        static SceneRig Town()
        {
            var rig = new SceneRig(new[] { 9, 14 }, new[] { 18, 16 }); for (int k = 0; k < 3; k++) rig.lands.Open[k] = true; rig.lands.Found = true; return rig;
        }

        [Test]
        public void TheSameWay([Values(false, true)] bool zones, [Values(false, true)] bool ways)
        {
            var rig = Town(); var land = rig.land; var folk = rig.folk; folk.Zones = zones; if (ways) folk.Ways = new Wayfinder(land, rig.lands);
            var r = new Random(5); int found = 0, none = 0;
            for (int n = 0; n < 160; n++)
            {
                int s = land.Idx(4 + r.Next(24), 4 + r.Next(22)), at = land.Idx(4 + r.Next(24), 4 + r.Next(40)), box = r.Next(1, 9), kind = r.Next(4), w = land.W;
                bool In(int c) => Math.Abs(c % w - at % w) <= box && Math.Abs(c / w - at / w) <= box;
                Func<int, bool> goal = c => In(c) && (kind == 0 ? land.Obj[c] == Flora.T_TREE : kind == 1 ? land.Obj[c] == Flora.T_BOULDER : kind == 2 ? c == at : (c * 7 + 3) % 11 == 0);
                var p = folk.BfsPath(s, goal); CollectionAssert.AreEqual(p, folk.Search(s, goal, at, box), $"{s} to {at} within {box}, {kind}"); CollectionAssert.AreEqual(p, folk.Search(s, goal, -1, 0));
                if (p == null) { none++; continue; }
                found++; CollectionAssert.AreEqual(p, folk.BfsPath(s, goal, folk.Steps(p.Count)), "a search bound to the steps it takes");
            }
            Assert.Greater(found, 25); Assert.Greater(none, 25);
        }

        // nothing marked: nobody walks over the land for it
        [Test]
        public void NothingToDo()
        {
            var rig = Town(); int asked = 0; Assert.IsNull(rig.folk.Search(rig.land.Idx(14, 14), c => { asked++; return false; }, rig.land.Idx(14, 14), 3)); Assert.AreEqual(49, asked);
            asked = 0; Assert.IsNull(rig.folk.Search(0, c => { asked++; return false; }, 0, 3)); Assert.AreEqual(16, asked, "at the corner of the map");
        }
    }
}
