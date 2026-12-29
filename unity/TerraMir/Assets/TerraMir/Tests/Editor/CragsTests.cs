using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1114: the turf between the slabs of the crags
    public class CragsTests
    {
        static LandShape Land() { var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.Turf = new Turf(land).Green; return land; }
        static List<Lawn.Sprig> All(LandShape land, bool alps) { var s = new Strewn(land, land.Green, c => false) { Alps = alps ? new Turf(land) : null }; var all = new List<Lawn.Sprig>(); for (int c = 0; c < land.N; c++) s.Fill(c, c, all); return all; }
        static double Share(double rock) { int turf = 0, n = 0; for (double x = 40; x < 60; x += .37) for (double z = 45; z < 65; z += .41) { n++; if (Crags.Turf(x, z, rock) > 0) turf++; } return (double)turf / n; }

        [Test]
        public void TheHigherTheMoreStones()
        {
            Assert.Greater(Share(.08), .99, "a meadow"); double foot = Share(.45), top = Share(1); Assert.Greater(foot, top); Assert.That(top, Is.InRange(.35, .75), "turf and stone share the crags");
            Assert.AreEqual(Crags.Turf(50.3, 55.1, 1), Crags.Turf(50.3, 55.1, 1)); Assert.IsFalse(double.IsNaN(Crags.Turf(-3.2, 0, 1)));
        }

        // grass and small flowers come on the crags alone, in their turf and above the beaches; what lay there before still lies there
        [Test]
        public void GrassGrowsBetweenTheSlabs()
        {
            var land = Land(); var before = All(land, false); var now = All(land, true); var grown = now.Where(s => s.Crag).ToList(); Assert.IsFalse(before.Any(s => s.Crag)); CollectionAssert.AreEqual(before, now.Where(s => !s.Crag).ToList());
            Assert.Greater(grown.Count, 1000); var weights = new double[4]; var kinds = new HashSet<int>(); foreach (var s in grown)
            {
                int c = s.Cell, i = c % land.W, j = c / land.W; LandSurface.BayWeights(i + .5, j + .5, weights, land.ArtRevision); Assert.Greater(weights[2], .5); Assert.LessOrEqual(weights[3], .5); Assert.IsFalse(land.Green(c)); Assert.AreEqual(0, land.Bld[c]); Assert.AreEqual(0, land.Path[c]);
                Assert.Greater(Crags.Turf(s.X, s.Z, weights[2]), 0, "on a stone"); Assert.Greater(s.Y, land.Heights[c] == 2 ? 1.1 : Turf.BEACH); Assert.That(s.Size, Is.InRange(.5, 1.05)); kinds.Add(s.Kind);
            }
            CollectionAssert.IsSubsetOf(kinds, new[] { Lawn.GRASS, Lawn.BELL, Lawn.BUTTERCUP }); Assert.AreEqual(3, kinds.Count); int grass = grown.Count(s => s.Kind == Lawn.GRASS); Assert.Greater(grass, 4 * (grown.Count - grass), "mostly grass"); Assert.LessOrEqual(grown.GroupBy(s => s.Cell).Max(g => g.Count()), 15);
        }
    }
}
