// A big settlement (step U861): nobody stands in a crowd on one cell or among the flowers, neither after a start of the game nor after a while.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ElbowRoomTests
    {
        [TearDown] public void Back() { Folk.Many = false; }

        // so many residents on the cell of the first
        static SceneRig Crowd(int n, out HomeWalks walks)
        {
            Folk.Many = true; var rig = new SceneRig(new[] { 9, 9 }); rig.folk.Zones = true; var L = rig.folk.People; double x = L[0].X, z = L[0].Z; L.Clear(); for (int k = 0; k < n; k++) L.Add(new Folk.Person { X = x, Z = z, Wait = .5 + k % 7 * .3 });
            foreach (var f in L) f.Y = rig.land.StandY(f.X, f.Z); walks = new HomeWalks(rig.land, rig.lands, rig.sites, rig.folk); return rig;
        }

        [Test]
        public void EachGetsACellOfTheirOwn()
        {
            var rig = Crowd(60, out var walks); int hall = rig.folk.CellOf(rig.folk.People[0]); rig.land.Obj[hall] = 10; Assert.AreEqual(60, walks.Spread()); var cells = rig.folk.People.Select(rig.folk.CellOf).ToList(); Assert.AreEqual(60, cells.Distinct().Count());
            foreach (int c in cells) { Assert.AreEqual(0, rig.land.Obj[c]); Assert.AreEqual(0, rig.land.Bld[c]); Assert.GreaterOrEqual(rig.land.Heights[c], 2); Assert.IsTrue(rig.folk.Reaches(hall, c)); Assert.Less(TerraMath.JsHypot(c % rig.land.W - hall % rig.land.W, c / rig.land.W - hall / rig.land.W), 14); }
            Assert.AreEqual(0, walks.Spread(), "all of them stand well"); foreach (var f in rig.folk.People) f.State = "work"; rig.folk.People[0].X = rig.folk.People[1].X; Assert.AreEqual(0, walks.Spread(), "whoever works stays");
        }

        // step by step they go where there is room; on the page any cell beside will do
        [Test]
        public void TheyStepApart()
        {
            var rig = Crowd(12, out _); var folk = rig.folk; for (double t = 0; t < 30; t += .05) folk.Update(.05, t); var together = folk.People.GroupBy(folk.CellOf).Max(g => g.Count()); Assert.LessOrEqual(together, 4);
            var f = folk.People[0]; folk.People.RemoveRange(1, 11); f.State = "idle"; f.Path = null; f.X = 14.5; f.Z = 13.5; int c = folk.CellOf(f), W = rig.land.W; var beside = new[] { c + 1, c - 1, c + W, c - W }.Where(q => folk.CanStep(c, q)).ToList(); Assert.Greater(beside.Count, 1);
            foreach (int q in beside) rig.land.Obj[q] = 10; int free = beside[1]; rig.land.Obj[free] = 0; for (int n = 0; n < 20; n++) { f.State = "idle"; f.Path = null; f.X = 14.5; f.Z = 13.5; folk.Wander(f); Assert.AreEqual(free, f.Path.Last(), "not into the flowers"); }
            Folk.Many = false; var seen = new HashSet<int>(); for (int n = 0; n < 60; n++) { f.State = "idle"; f.Path = null; f.X = 14.5; f.Z = 13.5; folk.Wander(f); seen.Add(f.Path.Last()); } Assert.AreEqual(beside.Count, seen.Count, "the page's rule");
        }

        [Test]
        public void ThoseOnTheWayCountToo()
        {
            var rig = Crowd(4, out _); var folk = rig.folk; var L = folk.People; int c = folk.CellOf(L[0]); Assert.AreEqual(4, folk.Standing(c)); L[1].Path = new List<int> { c, c + 1 }; Assert.AreEqual(3, folk.Standing(c)); Assert.AreEqual(1, folk.Standing(c + 1));
            // three stand together already: a fourth looks for somebody else
            L[1].Path = null; var m = new Meetings(folk); L[3].X += 3; m.Come(L[3]); m.Update(21); Assert.IsFalse(m.Come(L[3])); L[2].X -= 2; m.Update(11); Assert.IsTrue(m.Come(L[3]));
        }
    }
}
