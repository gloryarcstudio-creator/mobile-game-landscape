using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1033: the chopping block, the grindstone, the telescope and the archery target (Core/Toolyard)
    public class ToolyardTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max();
            public IEnumerable<int> In(double x0, double x1, double y0, double y1, double z0, double z1) => Enumerable.Range(0, P.Count / 3).Where(k => P[k * 3] >= x0 && P[k * 3] <= x1 && P[k * 3 + 1] >= y0 && P[k * 3 + 1] <= y1 && P[k * 3 + 2] >= z0 && P[k * 3 + 2] <= z1);
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_54", 6500)] [TestCase("bare_54", 6000)] [TestCase("dec_67", 6500)] [TestCase("bare_67", 4500)] [TestCase("dec_80", 7500)] [TestCase("bare_80", 6500)] [TestCase("dec_91", 11000)] [TestCase("bare_91", 8500)]
        [TestCase("chopaxe", 700)] [TestCase("choplog", 320)] [TestCase("chophalf", 220)] [TestCase("grindwheel", 2600)] [TestCase("grindtreadle", 700)] [TestCase("grindrod", 250)] [TestCase("spyglass", 2200)] [TestCase("scopeyoke", 500)] [TestCase("yewbow", 520)] [TestCase("fletched", 260)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); Assert.AreEqual(0, s.Rest.Count, "nothing of the page's is left"); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.LessOrEqual(s.T.Count / 3, most, type);
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02, type);
            if (type[3] != '_' && type[4] != '_') return; Assert.That(s.Low(1), Is.InRange(-.05, .01), "on the ground"); Assert.Less(Math.Max(s.High(0), -s.Low(0)), .46); Assert.Less(Math.Max(s.High(2), -s.Low(2)), .53);
        }

        [Test]
        public void TheAxeSplitsTheBillet()
        {
            Assert.AreEqual(0, Toolyard.Billet(0), 1e-9); Assert.AreEqual(1, Toolyard.Billet(.3), 1e-9); Assert.AreEqual(1, Toolyard.Billet(Toolyard.HIT - .001), 1e-9); Assert.AreEqual(0, Toolyard.Billet(Toolyard.HIT), 1e-9);
            foreach (int s in new[] { -1, 1 })
            {
                Toolyard.Half(Toolyard.HIT, s, out double x, out double y, out double turn, out double size); Assert.AreEqual(0, x, .006, "where the billet stood"); Assert.AreEqual(Toolyard.BLOCK + Toolyard.LOG_HIGH / 2, y, 1e-9); Assert.AreEqual(0, turn, 1e-9); Assert.AreEqual(1, size, 1e-9);
                Toolyard.Half(.06, s, out x, out y, out turn, out size); Assert.Greater(x * s, .19, "on its own side, beyond the block"); Assert.AreEqual(Toolyard.LOG_R / 2, y, .006, "on the ground"); Assert.AreEqual(-s * Math.PI / 2, turn, 1e-9, "lying on its bark"); Assert.AreEqual(1, size, 1e-9);
                Toolyard.Half(Toolyard.HIT - .001, s, out _, out _, out _, out size); Assert.AreEqual(0, size, 1e-9, "taken away before the next stroke");
            }
            // the axe comes down on it: whoever chops stands .31 behind the middle of the block
            var f = new Folk.Person { Rest = true, RestC = 0, Chop = true, Ct = 0 }; double t = .66 / .72, z; var edge = Handwork.Axe(f, t).Of(0, .044, .3); z = edge.Z - .31; Assert.AreEqual(Toolyard.LOG_Z, z, .03); Assert.AreEqual(Toolyard.BLOCK, edge.Y, .015); Assert.AreEqual(0, edge.X, .01);
            var axe = Of("chopaxe"); Assert.AreEqual(.044, axe.High(1), .006, "its edge up, as the hands turn it"); Assert.AreEqual(.33, axe.High(2), .02);
        }

        [Test]
        public void TheTreadleFollowsTheCrank()
        {
            double low = 9, high = -9; for (double a = 0; a < 6.3; a += .1)
            {
                Toolyard.Treadle(a, out double tilt, out double fy, out double fz, out double py, out double pz); double rod = Math.Sqrt((py - fy) * (py - fy) + (pz - fz) * (pz - fz)); Assert.AreEqual(Toolyard.ROD, rod, Toolyard.ROD * .025, "the rod keeps its length"); Assert.AreEqual(Toolyard.CRANK, Math.Sqrt((py - .33) * (py - .33) + (pz - .08) * (pz - .08)), 1e-9);
                Assert.AreEqual(Toolyard.ARM, Math.Sqrt((fy - Toolyard.PIVOT_Y) * (fy - Toolyard.PIVOT_Y) + (fz - Toolyard.PIVOT_Z) * (fz - Toolyard.PIVOT_Z)), 1e-9, "on the treadle"); Assert.Greater(fy, .006, "over the ground"); low = Math.Min(low, tilt); high = Math.Max(high, tilt);
            }
            Assert.That(high - low, Is.InRange(.2, .4)); var stand = Of("bare_91"); double r = Toolyard.STONE + .004;
            for (int k = 0; k < stand.P.Count; k += 3) { double dy = stand.P[k + 1] - Toolyard.HUB_Y, dz = stand.P[k + 2] - Toolyard.HUB_Z; if (Math.Abs(stand.P[k]) < .034) Assert.IsTrue(Math.Sqrt(dy * dy + dz * dz) > r || Math.Abs(stand.P[k + 1] - Toolyard.WATER) < .004, "nothing but the water touches the stone"); }
        }

        [Test]
        public void TheBladeLiesOnTheStone()
        {
            var f = new Folk.Person { Rest = true, RestC = 0, Grind = true, GrOn = true, Ph = 1 }; var q = Handwork.Blade(f); const double LEAN = .16, SEAT = .17;      // Smithy.GrindFolk, Folk
            (double y, double z) At(Grips.At p) => (SEAT + p.Y * Math.Cos(LEAN) - p.Z * Math.Sin(LEAN), Toolyard.SEAT_Z + p.Y * Math.Sin(LEAN) + p.Z * Math.Cos(LEAN)); var edge = q.Of(0, .044, .3); var (y, z) = At(edge); Assert.Less(Math.Abs(edge.X), .02, "in the middle of the stone");
            Assert.AreEqual(Toolyard.STONE, Math.Sqrt((y - .33) * (y - .33) + (z - .08) * (z - .08)), .008, "on its rim"); Assert.AreEqual(Toolyard.TouchY, y, .02); Assert.AreEqual(Toolyard.TouchZ, z, .02, "where the sparks fly");
            foreach (double s in new[] { .02, .1, .2, .3 }) { (y, z) = At(q.Of(0, 0, s)); Assert.Greater(Math.Sqrt((y - .33) * (y - .33) + (z - .08) * (z - .08)), Toolyard.STONE + .0075, "the handle beside it"); }
        }

        [Test]
        public void TheTubeTurnsFreely()
        {
            var legs = Of("bare_67"); Assert.AreEqual(0, legs.In(-.06, .06, .3420, .60, -.20, .32).Count(), "only the fork is higher"); var tube = Of("spyglass"); Assert.That(tube.High(2), Is.InRange(.27, .31)); Assert.That(tube.Low(2), Is.InRange(-.19, -.16)); Assert.IsFalse(tube.In(.034, .1, -.05, .05, -.04, -.012).Concat(tube.In(.034, .1, -.05, .05, .012, .04)).Any(), "only its pins reach the arms of the fork"); Assert.Less(tube.High(0), .066); var fork = Of("scopeyoke"); Assert.That(fork.Low(1) + Toolyard.HINGE, Is.InRange(.29, .345), "on the head of the stand");
            // the hands lie on it, however it stands (Handwork.Find)
            foreach (double z in new[] { -.070, -.020 }) { double r = tube.In(-.05, .05, -.05, .04, z - .02, z + .02).Select(k => Math.Sqrt(tube.P[k * 3] * tube.P[k * 3] + tube.P[k * 3 + 1] * tube.P[k * 3 + 1])).DefaultIfEmpty(.024).Max(); Assert.That(r, Is.InRange(.020, .056)); }
            var lamp = legs.In(Toolyard.LAMP_X - .03, Toolyard.LAMP_X + .03, Toolyard.LAMP_Y - .02, Toolyard.LAMP_Y + .02, Toolyard.LAMP_Z - .03, Toolyard.LAMP_Z + .03).ToList(); var glow = Evening.Lin(Herds.GLOWS); Assert.IsTrue(lamp.Any(k => Math.Abs(legs.C[k * 3] - glow[0]) < 1e-6 && Math.Abs(legs.C[k * 3 + 2] - glow[2]) < 1e-6), "the glass is where the light is");
        }

        [Test]
        public void TheLanternBesideTheTelescopeShines()
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; var land = rig.land; int c = Enumerable.Range(0, land.Obj.Length).First(k => land.Obj[k] == 0 && land.Bld[k] == 0 && !rig.lands.Hidden(k) && k % land.W > 10 && k / land.W > 10); land.Obj[c] = Folk.T_TELESCOPE; land.ObjVersion++;
            var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, rig.lands, rig.sites) { Unseat = rig.folk.Unseat }; var at = new List<double[]>(); Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, .2, at); Assert.AreEqual(0, at.Count, "by day it does not");
            Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 1, at); Assert.AreEqual(1, at.Count); decor.Local(c, Toolyard.LAMP_X, Toolyard.LAMP_Y, Toolyard.LAMP_Z, out double x, out double y, out double z); Assert.AreEqual(x, at[0][0], 1e-9); Assert.AreEqual(y, at[0][1], 1e-9); Assert.AreEqual(z, at[0][2], 1e-9); Assert.Less(at[0][3], 1, "a small one");
        }

        [Test]
        public void TheRingsOfTheTarget()
        {
            Assert.AreEqual(.045, Toolyard.RINGS[3], 1e-9, "Archery's bull's eye"); var s = Of("bare_80"); var face = s.In(-.2, .2, .2, .64, Toolyard.FACE_Z - .003, Toolyard.FACE_Z + .003).ToList(); double Red(double r0, double r1) => face.Where(k => { double r = Math.Sqrt(s.P[k * 3] * s.P[k * 3] + (s.P[k * 3 + 1] - .42) * (s.P[k * 3 + 1] - .42)); return r > r0 && r < r1; }).Average(k => s.C[k * 3]);
            Assert.Greater(Red(.14, .17), .75, "cream outside"); Assert.Less(Red(.10, .125), .15, "then teal"); Assert.Greater(Red(0, .04), .75, "gold in the middle"); Assert.IsFalse(s.In(-.24, .24, .02, .9, -.26, .30).Any(), "nothing where the arrows fly");
            Assert.Greater(Dooryard.Sway("bare_80", .1300, .85, -.425), .4, "the pennant waves"); Assert.AreEqual(0, Dooryard.Sway("bare_80", .0030, .85, -.425)); Assert.AreEqual(0, Dooryard.Sway("bare_80", .10, .55, -.29)); Assert.AreEqual(0, Dooryard.Sway("dec_71", .1300, .85, -.425));
            var bow = Of("yewbow"); Assert.IsTrue(bow.In(-.01, .01, .1240, .1340, .0480, .0600).Any(), "tied where the string ends"); Assert.AreEqual(.150, bow.High(2), .006); var shaft = Of("fletched"); Assert.AreEqual(.157, shaft.High(2), .003); Assert.AreEqual(-.133, shaft.Low(2), .004); Assert.Less(shaft.High(1), .016);
        }
    }
}
