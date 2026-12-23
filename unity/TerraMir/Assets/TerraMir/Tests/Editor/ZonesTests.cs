// Step U676: with Folk.Zones on, a way to one cell is not searched for where there is none; the answers are the search's own.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ZonesTests
    {
        [Test]
        public void TheSameWays()
        {
            var rig = new SceneRig(); var land = rig.land; var folk = rig.folk; var r = new Random(676); folk.People.Clear(); int none = 0, some = 0, late = 0, told = 0, eye = 0; folk.Eye = () => eye;
            for (int k = 0; k < rig.lands.Open.Length; k++) rig.lands.Open[k] = true; rig.lands.Found = rig.lands.FoundC = rig.lands.FoundD = true;
            // level ground with walls nobody can climb, each with one gap, now at one end and now at the other: long ways round; and heaps here and there
            for (int round = 0; round < 3; round++)
            {
                for (int c = 0; c < land.N; c++)
                {
                    int i = c % land.W, j = c / land.W; bool wall = i % 9 == 4 && Math.Abs(j - (i % 2 == 0 ? 3 : 24)) > 1; if (land.Bld[c] != 0) continue;
                    land.Path[c] = (byte)(r.Next(4) == 0 ? 1 : 0); land.SetLevel(c, j > 28 || i > 50 ? 0 : wall ? 7 : r.Next(12) == 0 ? 2 + r.Next(5) : 2);
                }
                folk.Zones = false; folk.Update(6, 0);   // six seconds: the pieces are found again
                for (int n = 0; n < 400; n++)
                {
                    int Dry() { int c; do c = r.Next(land.N); while (land.Heights[c] < 2 && r.Next(8) > 0); return c; }
                    int a = Dry(), b = n % 2 == 0 ? Dry() : Math.Min(land.N - 1, Math.Max(0, a + r.Next(-3, 4) + land.W * r.Next(-3, 4)));
                    folk.Zones = false; var want = folk.PathTo(a, b); folk.Zones = true; var got = folk.PathTo(a, b);
                    if (want == null) { none++; Assert.IsNull(got, a + " " + b); Assert.IsFalse(folk.Reaches(a, b), a + " " + b); }
                    else
                    {
                        some++; CollectionAssert.AreEqual(want, got, a + " " + b); Assert.IsTrue(a == b || folk.Reaches(a, b)); if (n % 5 == 0) { eye = b; folk.Update(3, 0); }
                        if (want.Count <= 40) Assert.IsFalse(folk.CutOff(a, b), a + " " + b + " from " + eye); else { late++; if (folk.CutOff(a, b)) told++; }   // never of one who could come in time
                        var few = folk.PathTo(a, b, 12); if (want.Count <= 12) CollectionAssert.AreEqual(want, few); else Assert.IsTrue(few == null || few.Count > 12);
                    }
                }
            }
            string seen = "none " + none + ", some " + some + ", late " + late + ", told " + told; Assert.Greater(none, 200, seen); Assert.Greater(some, 200, seen); Assert.Greater(late, 50, seen); Assert.Greater(told, 10, seen);
        }

        [Test]
        public void ANewBuildingCountsAtOnce()
        {
            var rig = new SceneRig(); var land = rig.land; var folk = rig.folk; folk.Zones = true; int a = -1, b = -1;
            for (int c = 0; c < land.N && a < 0; c++) for (int q = 0; q < land.N; q += 7) if (c != q && folk.BfsPath(c, x => x == q) is var p && p != null && p.Count == 4) { a = c; b = q; break; }
            Assert.IsTrue(folk.Reaches(a, b)); land.Bld[b] = 1; Assert.IsTrue(folk.Reaches(a, b));   // not looked at again yet; the search itself finds out
            Assert.IsNull(folk.PathTo(a, b)); rig.sites.Version++; Assert.IsFalse(folk.Reaches(a, b)); Assert.IsFalse(folk.CutOff(a, b));   // nobody can get there: not the resident's fault
        }
    }
}
