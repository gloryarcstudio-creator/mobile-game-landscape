// What lies on the grass (step U899): it is found again from frame to frame, the grass goes down and rises again, and the shader's copy of the sizes is the same.
using System.IO;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SpreadsTests
    {
        static void Frames(Spreads s, int n, System.Action lay) { for (int k = 0; k < n; k++) { lay?.Invoke(); s.Step(.05); } }

        [Test]
        public void NothingGrowsThroughAClothAndAllOfItReturns()
        {
            var s = new Spreads(); double c = System.Math.Cos(.6), d = System.Math.Sin(.6); System.Action lay = () => s.Tell(10, 1, 20, c, d, .9, .5, false); Assert.AreEqual(1, s.Tall(10, 20));
            Frames(s, 3, lay); Assert.AreEqual(1, s.Count); Assert.That(s.Tall(10, 20), Is.InRange(.2, .8), "it is lying down"); Frames(s, 20, lay); Assert.AreEqual(1, s.Count); Assert.AreEqual(0, s.Tall(10, 20), 1e-9);
            foreach (double a in new[] { -.8, 0, .8 }) foreach (double b in new[] { -.45, 0, .45 }) Assert.AreEqual(0, s.Tall(10 + a * c - b * d, 20 + a * d + b * c), 1e-9, a + "," + b); Assert.AreEqual(1, s.Tall(10 + 1.05 * c, 20 + 1.05 * d), 1e-9); Assert.AreEqual(1, s.Tall(10 - .6 * d, 20 + .6 * c), 1e-9);
            Frames(s, 10, null); Assert.That(s.Tall(10, 20), Is.InRange(.1, .9), "it rises"); Frames(s, 40, null); Assert.AreEqual(0, s.Count); Assert.AreEqual(1, s.Tall(10, 20));
        }

        [Test]
        public void AStripThatIsPloughedLongerIsOneStrip()
        {
            var s = new Spreads(); for (int k = 1; k <= 100; k++) { for (int row = 0; row < 5; row++) s.Tell(5 + k * .02, 1, 5 + row * .4, 1, 0, k * .02, .19, false); s.Step(.05); Assert.AreEqual(5, s.Count); } Assert.AreEqual(0, s.Tall(6, 5.8), 1e-9); Assert.AreEqual(1, s.Tall(6, 7.5), 1e-9);
        }

        [Test]
        public void TheNearestGoToTheShader()
        {
            var s = new Spreads(); for (int k = 0; k < 40; k++) s.Tell(k, 1, 0, 1, 0, .4, .4, true); s.Step(.1); var got = new System.Collections.Generic.List<double>(); Assert.AreEqual(Spreads.MOST, s.Nearest(39, 0, 100, (k, p) => { Assert.AreEqual(got.Count, k); got.Add(p.X); }));
            CollectionAssert.AreEquivalent(Enumerable.Range(28, 12).Select(k => (double)k), got); Assert.AreEqual(3, s.Nearest(0, 0, 2.5, (k, p) => { }));
        }

        [Test]
        public void EveryKindIsAModelThatLiesFlat()
        {
            var heads = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes); foreach (string n in Spreads.Names) { var b = heads.FirstOrDefault(q => q.Type == n); Assert.IsNotNull(b, n); double lo = 1e9, hi = -1e9; for (int k = 0; k < b.N; k++) { b.World(k, out _, out double y, out _); lo = System.Math.Min(lo, y); hi = System.Math.Max(hi, y); } Assert.Less(hi - lo, .16, n); }
        }

        // step U1174: nothing grows in a fire, but its stones stand on the ground and are no cloth
        [Test]
        public void AHearthIsNoCloth()
        {
            var heads = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes); foreach (string n in new[] { "rs_dec_fire", "rs_uha_stones", "rs_smb_fire" }) { Assert.IsTrue(heads.Any(q => q.Type == n), n); Assert.IsTrue(Spreads.Hearth(n), n); Assert.IsFalse(Spreads.Is(n, out _), n); Assert.IsFalse(Spreads.Lies(n), n); }
            Assert.IsFalse(Spreads.Hearth("kb_pit")); Assert.That(Spreads.PAST, Is.InRange(1.1, 1.6));
        }

        [Test]
        public void TheShaderUsesTheSameNumbers()
        {
            string s = File.ReadAllText(Path.Combine(Application.dataPath, "TerraMir/Resources/TerraMir/Shaders/Lawn.cginc")); StringAssert.Contains("_SpreadAt[" + Spreads.MOST + "], _SpreadBy[" + Spreads.MOST + "]", s); StringAssert.Contains("k < " + Spreads.MOST, s); StringAssert.Contains("smoothstep(.92, 1.12", s); Assert.AreEqual((.92, 1.12), (Spreads.INNER, Spreads.OUTER));
        }
    }
}
