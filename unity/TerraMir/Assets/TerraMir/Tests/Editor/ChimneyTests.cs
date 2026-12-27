// Checks the chimney smoke of step U71 against the prototype: CHIMNEY after hkFill (evening.json); no smoke from the
// start's hall and ruins; a finished cottage at 15,13 smoking from its chimney top (bldWorld + CHIMNEY h_cottage1) every
// .3 s, 2.2..3.1 s a puff; the top following the house's level; a bakery's chimney; none from a site, a ruin or a
// stilt house; one chimney picked at random among several.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ChimneyTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Chimneys ch; Smoke sm;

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
            var set = JsonUtility.FromJson<EveningSet>(Resources.Load<TextAsset>("TerraMir/evening").text);
            sm = new Smoke { Wind = new Wind { A = 0, S = .5 } };
            ch = new Chimneys(set, sites, land, lands) { Smoke = sm };
        }

        static void Near(double[] want, double[] got, double tol, string what)
        {
            Assert.AreEqual(want.Length, got.Length, what);
            for (int q = 0; q < want.Length; q++) Assert.AreEqual(want[q], got[q], tol, what + " [" + q + "]");
        }

        int Started() => sm.List.Count(p => p.A == 0);

        [Test]
        public void TheCottageSmokes()
        {
            Assert.IsTrue(ch.Has("h_cottage1") && ch.Has("h_stone3") && ch.Has("bakery")); Assert.IsFalse(ch.Has("hall"));
            Assert.AreEqual(0, ch.Sources().Count, "the hall has no chimney, the ruins are cold");
            ch.Others = () => new System.Collections.Generic.List<double[]> { new[] { 1.0, 2, 3 } }; Assert.AreEqual(1, ch.Sources().Count, "the neighbours heat too"); ch.Others = null;      // step U987
            ch.Update(.31);
            Assert.AreEqual(0, ch.Puffs);

            var h = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 1, Style = "cottage" };
            sites.List.Add(h); sites.IndexBuildings();
            var src = ch.Sources();
            Assert.AreEqual(1, src.Count);
            // bldWorld (16.0315, 1.2, 14.0881) + CHIMNEY h_cottage1 (-.377, 1.54, -.2071)
            Near(new[] { 15.6545, 2.74, 13.881 }, src[0], 1e-4, "the cottage's chimney top");
            ch.Update(.31);
            Assert.AreEqual(1, ch.Puffs); Assert.AreEqual(1, Started());
            var p = sm.List[1];
            Near(src[0], new[] { p.X, p.Y, p.Z }, 1e-12, "the puff");
            Assert.That(p.L, Is.InRange(2.2, 3.1));
            // every .3 s
            ch.Update(.2);
            Assert.AreEqual(1, ch.Puffs);
            ch.Update(.15);
            Assert.AreEqual(2, ch.Puffs);
            // a second level: a taller house, a higher chimney
            h.Lvl = 2;
            Assert.AreEqual(1.2 + 1.93, ch.Sources()[0][1], 1e-4);

            // a bakery smokes too; the puff comes from one of the two
            var bk = new Building { T = "bakery", I = 18, J = 13, Done = true, Prog = 1 };
            sites.List.Add(bk); sites.IndexBuildings();
            src = ch.Sources();
            Assert.AreEqual(2, src.Count);
            var o = Evening.Origin(land, 18, 13);
            Near(new[] { o[0] + .68, o[1] + .97, o[2] + .22 }, src[1], 1e-9, "the bakery's chimney top");
            var tops = src.Select(s => s[0]).ToList();
            for (int k = 0; k < 20; k++) ch.Update(.3);
            Assert.IsTrue(sm.List.Where(q => q.A == 0).All(q => tops.Any(x => System.Math.Abs(x - q.X) < 1e-9)));

            // none from a site or a ruin; a stilt house smokes from its chimney turned with it (step U101)
            h.Done = false;
            Assert.AreEqual(1, ch.Sources().Count);
            h.Done = true; h.Ruin = true;
            Assert.AreEqual(1, ch.Sources().Count);
            h.Ruin = false; h.Style = "stilt"; h.Lvl = 1; h.Rot = System.Math.PI / 2;
            src = ch.Sources();
            Assert.AreEqual(2, src.Count);
            // CHIMNEY h_stilt1 (-.377, 1.88, -.2071) turned a quarter: x + z, z - x
            Near(new[] { 16.0315 - .2071, 1.2 + 1.88, 14.0881 + .377 }, src[0], 1e-4, "the stilt house's chimney top");
        }

        // step U723: the nearest chimneys smoke steadily, by turns
        [Test]
        public void TheNearestSmokeSteadily()
        {
            for (int k = 0; k < 9; k++) sites.List.Add(new Building { T = "house", I = 10 + k % 5 * 3, J = 10 + k / 5 * 3, Done = true, Prog = 1, Lvl = 1, Style = "cottage" }); sites.IndexBuildings();
            double eve = 1, cx = 13, cz = 12; ch.Steady = true; ch.CamX = () => cx; ch.CamZ = () => cz; ch.Eve = () => eve; var six = ch.Burning().Select(q => q[0] + "/" + q[2]).ToList();
            Assert.AreEqual(9, ch.Sources().Count); Assert.AreEqual(Chimneys.AT_ONCE, six.Count, "the nearest six in the evening"); Assert.Less(System.Math.Abs(ch.Burning()[0][0] - cx), 2.5);
            for (int k = 0; k < 1000; k++) ch.Update(.021); Assert.That(ch.Puffs, Is.InRange(280, 302), "each a puff every .42 s in 21 s");
            eve = 0; int some = 0, times = 0; for (int i = 0; i < 40; i++) for (double t = 0; t < 3000; t += 150) { times++; if (Chimneys.Burns(i, 7, t)) some++; } Assert.That(some / (double)times, Is.InRange(.45, .75), "by day a part of them");
            cx = 200; Assert.IsEmpty(ch.Burning(), "none near"); int was = ch.Puffs; for (int k = 0; k < 100; k++) ch.Update(.021); Assert.AreEqual(was, ch.Puffs);
        }

        [Test]
        public void SoftSmokeThins()
        {
            Assert.AreEqual(0, Smoke.Thin(0), 1e-12); Assert.AreEqual(0, Smoke.Thin(1), 1e-12); Assert.Greater(Smoke.Thin(.2), .75); Assert.Less(Smoke.Thin(.9), .2); Assert.Greater(Smoke.Wide(1), Smoke.Wide(0));
            var many = new Smoke(110); for (int k = 0; k < 110; k++) many.At(k, 0, 0, 3); Assert.AreEqual(110, many.List.Count(p => p.A < p.L));
        }
    }
}
