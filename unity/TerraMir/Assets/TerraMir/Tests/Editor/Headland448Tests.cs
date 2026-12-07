using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public sealed class Headland448Tests
    {
        Construction Create()
        {
            var data=JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u448").text);
            Assert.AreEqual(101*117,data.headlandResidual.Length);
            var land=LandShape.FromWorld(data);
            var lands=Lands.FromWorld(data,land);
            var sites=new Construction(land,lands,new Earthworks(land,lands,new LandSurface(land)));
            foreach(var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes))
                if(b.I>=0) sites.AddStart(b.Type,b.I,b.J,b.Ruin);
            return sites;
        }

        [Test] public void TwentyEightLevelFoundationsShareTheStartingIsland()
        {
            var sites=Create();
            Assert.AreEqual(28,sites.HomeLots.GetLength(0));
            sites.Stock.Wood=4*28;
            for(int k=0;k<28;k++)
            {
                Assert.IsTrue(sites.SuggestSpot("house",out int x,out int z));
                Assert.AreEqual(sites.HomeLots[k,0],x);
                Assert.AreEqual(sites.HomeLots[k,1],z);
                double floor=sites.Land.Heights[sites.Land.Idx(x,z)]*LandShape.STEP;
                Assert.AreEqual(floor,sites.Land.SampleY(x+1,z+1),.12);
                var b=sites.Place(x,z,"house");
                Assert.IsNotNull(b);
                sites.Finish(b);
            }
            Assert.AreEqual(28,sites.HouseN());
            Assert.IsFalse(sites.Works.DidEarth);
        }

        [Test] public void TheDistrictUsesReachableHousingAndAWorkingBerth()
        {
            var sites=Create();
            DistrictPreview.Populate(sites);
            var pier=sites.List.Single(b=>b.T=="pier");
            Assert.GreaterOrEqual(sites.PierBerth(pier.I,pier.J,out _),0);
            Assert.IsTrue(sites.WorksAs("portbank") && sites.WorksAs("teahouse"));
            Assert.IsTrue(HeadlandPlanting.Sample(sites.Land,sites.Lands).Any(item=>item.Kind=="lavender"));
        }
    }
}
