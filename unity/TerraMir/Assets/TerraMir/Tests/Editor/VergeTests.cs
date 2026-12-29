// Step U1128 (Core/Verge): grass and flowers on the turf of the slope to the beach as well, none on the sand.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class VergeTests
    {
        static LandShape Land(out Turf turf) { var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); turf = new Turf(land); land.Turf = turf.Green; land.Dry = turf.Dry; return land; }
        static Lawn Of(LandShape land, Turf turf, bool rim) => new Lawn(land, land.Green, c => false) { Bare = new Strewn(land, land.Green, c => false), Rim = rim ? new Verge(land, turf) : null };
        static List<Lawn.Sprig> All(Lawn lawn) { var all = new List<Lawn.Sprig>(); var one = new List<Lawn.Sprig>(); for (int k = 0; k < lawn.Wide * lawn.Deep; k++) { lawn.Fill(k, one); all.AddRange(one); } return all; }

        [Test]
        public void TheLawnReachesTheBeach()
        {
            var land = Land(out var turf); var was = All(Of(land, turf, false)); var now = All(Of(land, turf, true)); int Slope(List<Lawn.Sprig> all) => all.Count(s => s.Kind < Strewn.MARRAM && !s.Crag && s.Y < Turf.BEACH + .04 && land.Heights[(int)s.Z * land.W + (int)s.X] == 3);
            int before = Slope(was), after = Slope(now); Assert.Less(before, 40, "only what lies over the edge of its cell"); Assert.Greater(after, 1500, "before: " + before); Assert.Less(now.Count, was.Count * 1.25, "not many more in all"); Assert.Greater(now.Count, was.Count * .95);
        }

        [Test]
        public void NoBladeStandsOnSand()
        {
            var land = Land(out var turf); var rim = new Verge(land, turf); int blades = 0;
            foreach (var s in All(Of(land, turf, true)))
            {
                int i = (int)System.Math.Floor(s.X), j = (int)System.Math.Floor(s.Z), c = land.Inb(i, j) ? land.Idx(i, j) : -1; if (c < 0 || land.Heights[c] > 3 || s.Crag || s.Y > 2) continue; rim.Look(c); double sand = rim.Sand(s.X, s.Z, s.Y); Assert.IsTrue(sand >= 0 && sand <= 1);
                if (s.Kind < Strewn.MARRAM) { blades++; Assert.Less(sand, .55, "a blade on the sand at " + s.X + ", " + s.Z); }
            }
            Assert.Greater(blades, 1000);
        }

        [Test]
        public void ThePatchIsMadeAnewWhenTheSeaComesNearer()
        {
            var land = Land(out var turf); var lawn = Of(land, turf, true); var state = new int[Lawn.SIDE * Lawn.SIDE]; int cell = -1; for (int c = 0; c < land.N && cell < 0; c++) if (land.Heights[c] == 2 && turf.Dry(c) > .9 && land.Bld[c] == 0) cell = c;
            int patch = cell / land.W / Lawn.SIDE * lawn.Wide + cell % land.W / Lawn.SIDE; lawn.State(patch, state); Assert.IsFalse(lawn.State(patch, state)); land.Heights[cell + 1] = 0; Assert.IsTrue(lawn.State(patch, state));
        }
    }
}
