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
    }
}
