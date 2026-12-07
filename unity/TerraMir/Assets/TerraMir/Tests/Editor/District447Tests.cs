using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public sealed class District447Tests
    {
        Construction Create()
        {
            var data = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u447").text);
            var land = LandShape.FromWorld(data);
            var lands = Lands.FromWorld(data, land);
            var sites = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land)));
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            return sites;
        }

        [Test] public void AllTwentyTwoHomesFitBeforeSculptingOrOpeningNewLand()
        {
            var sites = Create();
            sites.Stock.Wood = 88;
            Assert.AreEqual("house", Guide.Phase(sites.Works, sites)[3]);
            for (int k = 0; k < Construction.StarterLots.GetLength(0); k++)
            {
                Assert.IsTrue(sites.SuggestSpot("house", out int x, out int z));
                Assert.AreEqual(Construction.StarterLots[k, 0], x);
                Assert.AreEqual(Construction.StarterLots[k, 1], z);
                var b = sites.Place(x, z, "house");
                Assert.IsNotNull(b);
                sites.Finish(b);
            }
            Assert.AreEqual(22, sites.HouseN());
            Assert.AreEqual(0, sites.Stock.Wood);
            Assert.AreEqual(49, sites.PopCap());
            Assert.IsFalse(sites.Works.DidEarth);
        }

        [Test] public void CollectingAndSpendingDoNotRepeat()
        {
            var sites = Create();
            DistrictPreview.Populate(sites);
            long now = sites.BankSince + 2 * Construction.SealInterval;
            sites.NowSeconds = () => now;
            Assert.AreEqual(2, sites.CollectSeals());
            Assert.AreEqual(0, sites.CollectSeals());
            var tea = sites.List.Single(b => b.T == "teahouse");
            Assert.IsTrue(sites.OpenTeaTerrace(tea));
            Assert.IsFalse(sites.OpenTeaTerrace(tea));
            Assert.AreEqual(1, sites.Stock.Seals);
            now += Construction.SealInterval;
            Assert.AreEqual(1, sites.CollectSeals());
        }
    }
}
