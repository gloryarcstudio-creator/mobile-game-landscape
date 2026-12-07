using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public sealed class InlandVillages449Tests
    {
        [Test]
        public void NeighboursAppearOnDiscoveryWithoutOwningAPier()
        {
            var data = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u449").text);
            var land = LandShape.FromWorld(data);
            var lands = Lands.FromWorld(data,land);
            var kinds = data.neighbourSites.Select(h => h.mesh).Distinct().ToArray();
            Assert.AreEqual(9,kinds.Length);
            Assert.IsFalse(HeadlandPlanting.Sample(land,lands).Any(x => kinds.Contains(x.Kind)));
            lands.Open[4] = true;
            var northern = HeadlandPlanting.Sample(land,lands);
            Assert.AreEqual(6,northern.Count(x => x.Kind.StartsWith("pass_")));
            Assert.AreEqual(5,northern.Count(x => x.Kind.StartsWith("snow_")));
            Assert.AreEqual(0,northern.Count(x => x.Kind.StartsWith("palm_")));
            lands.Open[5] = true;
            Assert.AreEqual(6,HeadlandPlanting.Sample(land,lands).Count(x => x.Kind.StartsWith("palm_")));
            foreach (var site in land.Neighbours)
            {
                for (int j=site.j; j<site.j+2; j++)
                    for (int i=site.i; i<site.i+2; i++)
                    {
                        int c=land.Idx(i,j);
                        Assert.IsTrue(land.NeighbourAt(c));
                        Assert.IsFalse(PathStroke.CanLay(land,lands,c));
                        Assert.GreaterOrEqual(land.Heights[c],2);
                    }
                Assert.That(land.SampleY(site.i+1,site.j+1),
                    Is.EqualTo(land.Heights[land.Idx(site.i,site.j)]*LandShape.STEP).Within(.17));
            }
        }
    }
}
