// Step U1107: the corner of a cell of land that is drawn under the sea is no place to stand: residents go ashore, children play at the water's edge.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DryFeetTests
    {
        static LandShape Island() => LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text));
        static IEnumerable<int> Wet(LandShape land) => Enumerable.Range(0, land.N).Where(c => land.Heights[c] >= 2 && land.BridgeAt[c] == 0 && land.Bld[c] == 0 && !land.NeighbourAt(c) && land.Drowned(c));

        [Test]
        public void WhoStopsInTheSeaGoesAshore()
        {
            var land = Island(); var elbows = new Elbows(land); int out_ = 0, all = 0;
            foreach (int c in Wet(land))
            {
                double x = c % land.W + .5, z = c / land.W + .5; all++; if (!elbows.Ashore(x, z, 0, 0, out double nx, out double nz)) continue; out_++;
                Assert.IsFalse(land.Drowned(x + nx, z + nz), $"{x}, {z}"); Assert.LessOrEqual(Math.Sqrt(nx * nx + nz * nz), Elbows.OUT);
                Assert.IsTrue(elbows.Ashore(x, z, nx, nz, out double mx, out double mz)); Assert.AreEqual(0, mx); Assert.AreEqual(0, mz, "there they stay");
            }
            Assert.Greater(all, 30); Assert.Greater(out_, all * .8, $"{out_} of {all}");
        }

        [Test]
        public void TheStepIsTakenByWhoIsIdle()
        {
            var land = Island(); var elbows = new Elbows(land); int c = Wet(land).First(q => elbows.Ashore(q % land.W + .5, q / land.W + .5, 0, 0, out _, out _));
            var f = new Folk.Person { X = c % land.W + .5, Z = c / land.W + .5, State = "idle" }; f.Y = land.StandY(f.X, f.Z); var L = new List<Folk.Person> { f };
            for (int k = 0; k < 60; k++) elbows.Update(.05, L, _ => false); Assert.IsFalse(land.Drowned(f.X + f.DX, f.Z + f.DZ)); double x = f.DX, z = f.DZ;
            for (int k = 0; k < 200; k++) elbows.Update(.05, L, _ => false); Assert.AreEqual(x, f.DX, .02); Assert.AreEqual(z, f.DZ, .02); Assert.Greater(f.Y + f.DY, LandShape.WATER - LandShape.WADE - .02);
        }

        [Test]
        public void TheBrinkIsAsFarAsTheGroundIsDry()
        {
            var land = Island(); int short_ = 0;
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (land.Heights[c] != 2 || land.BridgeAt[c] != 0 || land.Bld[c] != 0 || land.Drowned(c) || i + 1 >= land.W || land.Heights[c + 1] > 1) continue;
                double e = land.Brink(i + .5, j + .5, Math.PI / 2, .3); Assert.LessOrEqual(e, .3); Assert.GreaterOrEqual(e, -.04, "the middle of the cell is dry"); Assert.IsFalse(land.Drowned(i + .5 + e, j + .5)); if (e < .29) short_++;
            }
            Assert.Greater(short_, 5); land.ArtRevision = 0; Assert.AreEqual(.3, land.Brink(28.5, 1.5, 0, .3), "as in the page"); Assert.IsFalse(land.Drowned(28.5, 1.5));
        }
    }
}
