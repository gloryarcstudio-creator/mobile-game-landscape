// The boat that is tarred on the bank (step U1095, Core/Upturned) and how the scene lays it out (Core/BoatTarring); the conjuror's scarf of Core/Oddments, which is a sheet.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class UpturnedTests
    {
        static (List<double> p, List<double> n, List<double> c, List<int> t) Shape(string name)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Shape(name, p, n, c, t), name); foreach (double v in p.Concat(n)) Assert.IsFalse(double.IsNaN(v), name);
            for (int k = 0; k < n.Count; k += 3) Assert.AreEqual(1, n[k] * n[k] + n[k + 1] * n[k + 1] + n[k + 2] * n[k + 2], .01, name); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1, name); return (p, n, c, t);
        }
        static double Low(List<double> p, int axis) => Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + axis]);
        static double High(List<double> p, int axis) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + axis]);

        [Test]
        public void ItsFivePartsJoinIntoOneHull()
        {
            double end = -Skiffs.HULLEND; for (int k = 0; k < Skiffs.HULLPARTS; k++)
            {
                var (p, n, c, t) = Shape("own_smb_hull" + k); Assert.Less(t.Count / 3, 900); Assert.AreEqual(end, Low(p, 0), .022, "from where the one before ends"); end = High(p, 0); Assert.Less(High(p, 1), .235); Assert.Greater(Low(p, 1), .06, "over the ground"); Assert.AreEqual(-Low(p, 2), High(p, 2), .004, "the same on both sides");
                for (int v = 0; v < c.Count; v += 3) Assert.IsTrue(c[v] == c[v + 1] && c[v] == c[v + 2], "the scene colours it"); int up = Enumerable.Range(0, n.Count / 3).Count(v => n[v * 3 + 1] > 0); Assert.Greater(up, n.Count / 3 * .7, "its bottom looks up");
            }
            Assert.AreEqual(Skiffs.HULLEND, end, .022); var rim = Shape("own_smb_rim"); Assert.Less(rim.t.Count / 3, 2600); Assert.Less(High(rim.p, 1), .206, "under the planks"); Assert.Greater(High(rim.p, 2), .115, "wider than the part that is tarred");
        }

        [Test]
        public void ItLiesOnItsTrestlesAndTheBrushTouchesIt()
        {
            var rim = Shape("own_smb_rim").p; double low = Enumerable.Range(0, rim.Count / 3).Where(k => Math.Abs(Math.Abs(rim[k * 3]) - .2) < .02).Min(k => rim[k * 3 + 1]); Assert.AreEqual(Skiffs.TRESTLE, low, .012, "on the trestles, not over them and not in them");
            for (int part = 0; part < Skiffs.HULLPARTS; part++) { double x = (part - 2) * Skiffs.HULLSTEP, last = 9; for (double z = 0; z < .06; z += .01) { double y = Skiffs.Belly(x, z); Assert.Less(y, last, "it falls to the side"); Assert.AreEqual(y, Skiffs.Belly(x, -z), 1e-12); Assert.Greater(y, Skiffs.TRESTLE); last = y; } }
        }

        [Test]
        public void EachPartDarkensAsItIsTarred()
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; var s = new BoatTarring(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 212); s.WaterY = () => .93; s.WindA = () => .7; double wood = 0; int seen = 0;
            for (int n = 0; n < 900 && s.St != "left"; n++)
            {
                rig.Frame(s, 20 + n * .05); Assert.AreEqual(0, s.Hull.N, "none of the boxes"); if (s.St == "off") continue; Assert.AreEqual(1, s.Rim.N); if (s.St == "heat") wood = s.Bottom[0].Tint[0].Sum(); if (s.St != "paint" && s.St != "done") continue; seen++;
                for (int k = 0; k < Skiffs.HULLPARTS; k++) { Assert.AreEqual(1, s.Bottom[k].N); double now = s.Bottom[k].Tint[0].Sum(); if (s.Tarred[k] >= 1) Assert.Less(now, wood * .3, "tarred"); else if (s.Tarred[k] <= 0) Assert.AreEqual(wood, now, 1e-9, "still bare"); }
            }
            Assert.Greater(seen, 200); Assert.AreEqual(5, s.Done); Assert.IsNull(new BoatTarring(new SceneRig().land, rig.lands, rig.sites, rig.folk).Bottom, "the page's scene is as it was");
        }

        [Test]
        public void TheRibbonIsTiedRoundTheRope()
        {
            var rope = Shape("rs_kn_rope").p; var band = Shape("rs_kn_ribbon").p; double thick = High(rope, 1); Assert.Greater(High(band, 1) - .012, thick); Assert.Less(High(band, 1) - .012, thick + .008); Assert.Greater(High(band, 2), thick); Assert.Less(Low(band, 2), -thick); Assert.AreEqual(-.07, Low(band, 1), .006, "its ends hang as far as the page's");
        }

        [Test]
        public void TheScarfIsOneSheetOnItsCorner()
        {
            var (p, n, c, t) = Shape("rs_fks_scarf"); Assert.AreEqual(200, t.Count / 3); for (int a = 0; a < 2; a++) { Assert.AreEqual(-.071, Low(p, a), .003); Assert.AreEqual(.071, High(p, a), .003); } Assert.Greater(High(p, 2) - Low(p, 2), .010, "in folds"); Assert.Less(High(p, 2), .012);
        }
    }
}
