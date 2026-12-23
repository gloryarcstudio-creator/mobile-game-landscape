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
            var known = new HashSet<string>(BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes).Select(b => b.Type));
            Assert.AreEqual("", string.Join(" ", Hazes.THICK.Keys.Where(k => !known.Contains(k))));
            foreach (var t in Hazes.THICK.Values) Assert.That(t, Is.InRange(.3, 1.0));
        }

        [Test]
        public void AMeshIsKnownByTheEndOfItsName()
        {
            Assert.AreEqual(.75, Hazes.Of("Building zbr_dust")); Assert.AreEqual(.75, Hazes.Of("zbr_dust"));
            Assert.AreEqual(0, Hazes.Of("Building sparrow_puff"), "a sparrow that has puffed itself up"); Assert.AreEqual(0, Hazes.Of("Building rs_bee_smoker"), "the thing, not its smoke"); Assert.AreEqual(0, Hazes.Of(null));
        }
    }
}
