using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1139: the sea and the waters it does not reach
    public class BrineTests
    {
        static LandShape Land() => LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text));

        [Test]
        public void APondIsNoSeaUntilADitchLeadsThere()
        {
            var land = Land(); int dug = 0; var brine = new Brine(land, () => dug); int wet = 0, sea = 0; for (int c = 0; c < land.N; c++) { if (land.Heights[c] <= 1) wet++; if (!brine.Sea(c)) continue; sea++; Assert.LessOrEqual(land.Heights[c], 1); }
            Assert.IsTrue(brine.Sea(0)); Assert.Less(sea, wet, "the island has ponds"); Assert.Greater(sea, wet * .9);
            int pond = Enumerable.Range(0, land.N).First(c => land.Heights[c] <= 1 && !brine.Sea(c)), row = pond / land.W; for (int c = row * land.W; c <= pond; c++) land.Heights[c] = 0;
            Assert.IsFalse(brine.Sea(pond), "nobody has told of the ditch yet"); dug++; Assert.IsTrue(brine.Sea(pond));
        }

        // with the sea known they settle nowhere else; without it, as on the page, they take the nearest shallows
        [Test]
        public void StarfishAndTheOctopusLiveInTheSea()
        {
            var land = Land(); var lands = new Lands(land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; var sites = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))); var brine = new Brine(land, () => 0); int inPonds = 0, atSea = 0;
            foreach (int c in Enumerable.Range(0, land.N).Where(c => land.Heights[c] <= 1 && !brine.Sea(c))) foreach (bool salt in new[] { false, true })
            {
                double x = c % land.W + .5, z = c / land.W + .5; var stars = new Starfish(land, lands, sites, 5 + c) { CamX = () => x, CamZ = () => z, CamDist = () => 9 }; var octopus = new Octopus(land, lands, sites, stars, 7 + c) { CamX = () => x, CamZ = () => z, CamDist = () => 9 };
                if (salt) { stars.Salt = brine.Sea; octopus.Salt = brine.Sea; }
                foreach (var (found, px, pz) in new[] { (stars.Site(), stars.Px, stars.Pz), (octopus.Site(), octopus.Px, octopus.Pz) }) { if (!found) continue; bool sea = brine.Sea(land.Idx((int)px, (int)pz)); if (salt) { Assert.IsTrue(sea, px + ", " + pz); atSea++; } else if (!sea) inPonds++; }
            }
            Assert.Greater(inPonds, 0, "the page's settle in ponds"); Assert.Greater(atSea, 0);
        }
    }
}
