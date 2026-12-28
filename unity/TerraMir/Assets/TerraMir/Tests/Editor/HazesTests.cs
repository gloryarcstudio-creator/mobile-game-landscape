// Smoke, steam, dust, ink and spray as soft puffs (step U725): each mesh of the list is one of the game's.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class HazesTests
    {
        [Test]
        public void EveryHazeIsAMeshOfTheGame()
        {
            var known = new HashSet<string>(BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).Select(b => b.Type).Concat(BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/tablemesh").bytes).Select(b => b.Type)));      // the samovar's steam (step U1036)
            Assert.AreEqual("", string.Join(" ", Hazes.THICK.Keys.Where(k => !known.Contains(k))));
            foreach (var t in Hazes.THICK.Values) Assert.That(t, Is.InRange(.3, 1.0));
        }

        [Test]
        public void AMeshIsKnownByTheEndOfItsName()
        {
            Assert.AreEqual(.75, Hazes.Of("Building zbr_dust")); Assert.AreEqual(.75, Hazes.Of("zbr_dust"));
            Assert.AreEqual(.75, Hazes.Of("Building sparrow_puff"), "the dust of the sparrows' bath (step U757)"); Assert.AreEqual(0, Hazes.Of("Building bustard_puff"), "a bustard that has puffed itself up"); Assert.AreEqual(0, Hazes.Of("Building rs_bee_smoker"), "the thing, not its smoke"); Assert.AreEqual(0, Hazes.Of(null));
        }

        [Test]
        public void ACloudIsAHeapOfPuffsWithAFlatFoot()
        {
            foreach (var c in Hazes.CLOUDS)
            {
                Assert.Greater(Hazes.Of(c.Key), 0, c.Key); var l = Hazes.Billows(c.Value); Assert.AreEqual(c.Value, l.Length);
                foreach (var b in l) { double far = System.Math.Sqrt(b.X * b.X + b.Y * b.Y + b.Z * b.Z); Assert.Less(far + b.R, 1.4); Assert.Greater(far + b.R, .6); Assert.That(b.Tone, Is.InRange(.7, 1.2)); }
                Assert.Greater(l.Max(b => b.Y), -l.Min(b => b.Y), "the foot is flatter than the top"); Assert.Greater(l[0].Tone, l[l.Length - 1].Tone, "light above, dark below");
            }
        }
    }
}
