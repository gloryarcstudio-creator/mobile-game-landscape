// Checks the lanterns' evening glow (step U44) against the running prototype: placeGlow's glow ball and pool for each
// lantern refreshObjects places (cell order, up to 240, not the one being moved), glowMat's colour and opacity, and
// the first evening's toast (lanternMesh.count ? lit : ask for lanterns).
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class LampTests
    {
        LandShape land;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
        }

        [Test]
        public void EachLanternGlows()
        {
            Assert.AreEqual(0, Evening.Lamps(land, -1).Count, "a new game has no lanterns");
            Assert.AreEqual(Evening.EVE_DARK, Evening.EveText(land, -1));
            int a = land.Idx(15, 13), b = land.Idx(9, 7);
            land.Obj[a] = 11; land.Obj[b] = 11;
            var l = Evening.Lamps(land, -1);
            Assert.AreEqual(2, l.Count);
            // glowMesh's and poolMesh's instance matrices in the prototype, in cell order: 9,7 comes first
            double[][] want = { new[] { 9.672823905944824, 4.480000019073486, 7.462521076202393, 3.68999981880188 },
                                new[] { 15.441990852355957, 2.080000162124634, 13.491262435913086, 1.290000081062317 } };
            for (int k = 0; k < 2; k++)
                for (int q = 0; q < 4; q++) Assert.AreEqual(want[k][q], l[k][q], 1e-5, "lamp " + k + " [" + q + "]");
            Assert.AreEqual(Evening.EVE_LIT, Evening.EveText(land, -1));
            Assert.AreEqual(1, Evening.Lamps(land, b).Count, "the one being moved does not glow");
            land.Obj[a] = 0;
            Assert.AreEqual(Evening.EVE_DARK, Evening.EveText(land, b), "the only lantern is being carried");
        }

        [Test]
        public void AtMost240()
        {
            int n = 0;
            for (int c = 0; c < land.N && n < 250; c++) if (land.Heights[c] >= 2 && land.Obj[c] == 0) { land.Obj[c] = 11; n++; }
            Assert.AreEqual(250, n);
            Assert.AreEqual(240, Evening.Lamps(land, -1).Count);
        }

        [Test]
        public void TheGlowsColour()
        {
            var c = Evening.Lin(Evening.LAMP);
            Assert.AreEqual(1, c[0], 1e-9); Assert.AreEqual(0.76052450467022, c[1], 1e-6); Assert.AreEqual(0.3515325994898463, c[2], 1e-6);
            Assert.AreEqual(.6 * .9, Evening.LampOpacity(1, 0), 1e-12, "eve .6, flicker .9 at t 0");
            Assert.AreEqual(.3 * Evening.Flicker(2.5), Evening.LampOpacity(.5, 2.5), 1e-12);
            Assert.IsFalse(Evening.EveSay(.3)); Assert.IsTrue(Evening.EveSay(.31));
        }
    }
}
