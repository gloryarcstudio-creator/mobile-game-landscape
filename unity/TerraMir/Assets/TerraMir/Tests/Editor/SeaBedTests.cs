// The bottom of the sea without steps (step U897, LandShape.Sound): the shore stays where it was, the walls under the water are gone, and a dug or filled cell is followed.
using System;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SeaBedTests
    {
        static LandShape Land(string world = "world-u455") => LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/" + world).text));

        [Test]
        public void TheLandAndTheShoreStayWhereTheyWere()
        {
            var steps = Land(); var soft = Land(); new LandSurface(soft).RebuildAll(); int land = 0, under = 0; var L = steps;
            for (double z = .5; z < L.H; z += .37) for (double x = .5; x < L.W; x += .41)
                {
                    double a = steps.SampleY(x, z), b = soft.SampleY(x, z); if (a >= LandShape.WATER) { land++; Assert.AreEqual(a, b, 1e-9, x + "," + z); } else { Assert.Less(b, LandShape.WATER, x + "," + z); if (Math.Abs(a - b) > .1) under++; }
                }
            Assert.Greater(land, 15000); Assert.Greater(under, 3000);
        }

        [Test]
        public void NoWallsUnderTheWater()
        {
            double Steep(LandShape land, out int walls)
            {
                double most = 0; walls = 0; for (int j = 1; j < land.H - 1; j++) for (int i = 1; i < land.W - 1; i++)
                    {
                        bool deep = true; for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) deep &= land.Heights[land.Idx(i + u, j + v)] <= 0; if (!deep) continue;
                        double x = i + .5, z = j + .5, dx = land.SampleY(x + .2, z) - land.SampleY(x - .2, z), dz = land.SampleY(x, z + .2) - land.SampleY(x, z - .2), climb = Math.Sqrt(dx * dx + dz * dz) / .4; most = Math.Max(most, climb); if (climb > 1) walls++;
                    }
                return most;
            }
            var steps = Land(); var soft = Land(); new LandSurface(soft).RebuildAll(); double before = Steep(steps, out int had), after = Steep(soft, out int left); Assert.Greater(before, 2); Assert.Greater(had, 100); Assert.Less(left, had * .6, "fewer steep places"); Assert.Less(after, before * .8);
        }

        [Test]
        public void ItFollowsTheSpade()
        {
            var land = Land(); var s = new LandSurface(land); s.RebuildAll(); int c = -1; for (int j = 8; j < land.H - 8 && c < 0; j++) for (int i = 8; i < land.W - 8 && c < 0; i++) { bool shallow = true; for (int v = -2; v <= 2; v++) for (int u = -2; u <= 2; u++) shallow &= land.Heights[land.Idx(i + u, j + v)] <= -1; if (shallow) c = land.Idx(i, j); }
            Assert.Greater(c, 0); int ci = c % land.W, cj = c / land.W; double was = land.SampleY(ci + 2.5, cj + .5); land.SetLevel(c, 2); land.CurY[c] = land.TgtY[c]; s.Rebuild(ci, ci, cj, cj); Assert.Greater(land.SampleY(ci + .5, cj + .5), was + .3); Assert.Greater(land.SampleY(ci + 2.5, cj + .5), was + .01, "the bottom around it rises with it");
            var whole = Land(); whole.SetLevel(c, 2); whole.CurY[c] = whole.TgtY[c]; var t = new LandSurface(whole); t.RebuildAll(); double worst = 0; for (int v = 0; v < s.Hgt.Length; v++) worst = Math.Max(worst, Math.Abs(s.Hgt[v] - t.Hgt[v])); Assert.Less(worst, 1e-3, "as if it had been so from the start");
            Assert.IsFalse(land.Sound(0, land.W - 1, 0, land.H - 1), "nothing changes any more");
        }

        [Test]
        public void ThePagesWorldsKeepTheirSteps()
        {
            var old = Land("world"); Assert.Less(old.ArtRevision, 455); Assert.IsFalse(old.Sound(0, old.W - 1, 0, old.H - 1)); var plain = Land("world"); new LandSurface(old).RebuildAll(); for (double z = .5; z < old.H; z += 1.7) for (double x = .5; x < old.W; x += 1.3) Assert.AreEqual(plain.SampleY(x, z), old.SampleY(x, z), 1e-12);
        }
    }
}
