// Step U892 (Core/LandSurface.Rise, CutAcross): the edge of a terrace runs evenly, also where it goes from corner to corner of the net.
using System;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SlopeEdgesTests
    {
        static LandShape Land() => LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text));

        // the profile of a terrace as the land shader works it out: how steep the ground is where it has this height in levels and climbs so many of them over a cell
        static double Steep(double level, double climb)
        {
            double t = TerraMath.Clamp((climb * 1.2 - 1) / 2, 0, 1), half = .21 + .10 * t * t * (3 - 2 * t), across = TerraMath.Clamp((level - Math.Floor(level) - .5 + half) / (2 * half), 0, 1);
            return climb * LandShape.STEP * (.06 + .94 * 3 * across * (1 - across) / half);
        }

        [Test]
        public void TheShaderKnowsTheSlopeOfTheGround()
        {
            var land = Land(); var s = new LandSurface(land, false); s.RebuildAll(); int seen = 0, steep = 0; double off = 0;
            for (int b = 3; b < s.NZ - 3; b += 5) for (int a = 3; a < s.NX - 3; a += 3)
            {
                int v = b * s.NX + a; if (s.Hgt[v] < 1.1) continue; double x = (double)a / LandSurface.S, z = (double)b / LandSurface.S; const double E = .004;
                double lx = (land.SampleY(x + E, z) - land.SampleY(x - E, z)) / (2 * E), lz = (land.SampleY(x, z + E) - land.SampleY(x, z - E)) / (2 * E), real = Math.Sqrt(lx * lx + lz * lz), told = Steep(s.Layer[v], s.Rise[v]);
                seen++; if (real > 1) steep++; off += Math.Abs(1 / Math.Sqrt(1 + real * real) - 1 / Math.Sqrt(1 + told * told));
            }
            Assert.Greater(seen, 3000); Assert.Greater(steep, 300); Assert.Less(off / seen, .03, "how upright the ground is, on the whole");
        }

        [Test]
        public void ASquareIsCutAlongTheSlope()
        {
            var s = new LandSurface(Land(), false); s.RebuildAll(); int with = 0, against = 0;
            for (int b = 0; b < s.NZ - 1; b++) for (int a = 0; a < s.NX - 1; a++)
            {
                int v = b * s.NX + a; double one = Math.Abs(s.Layer[v] - s.Layer[v + s.NX + 1]), other = Math.Abs(s.Layer[v + 1] - s.Layer[v + s.NX]); if (Math.Abs(one - other) < .05) continue;
                if (one < other) { with++; Assert.IsTrue(s.CutAcross(v)); } else { against++; Assert.IsFalse(s.CutAcross(v)); }
            }
            Assert.Greater(with, 1000); Assert.Greater(against, 1000);
        }

        [Test]
        public void WhatIsDugIsWorkedOutAgain()
        {
            var land = Land(); var s = new LandSurface(land, false); s.RebuildAll(); int i = 12, j = 14, c = land.Idx(i, j); land.SetLevel(c, land.Heights[c] + 2); land.CurY[c] = land.TgtY[c]; s.Rebuild(i, i, j, j);
            var fresh = new LandSurface(land, false); fresh.RebuildAll(); for (int v = 0; v < s.NV; v++) if (Math.Abs(s.Rise[v] - fresh.Rise[v]) > 1e-5) Assert.Fail("corner " + v);
        }

        [Test]
        public void TheOldPageIsCutOneWay()
        {
            var s = new LandSurface(LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)), false); s.RebuildAll();
            for (int v = 0; v < s.NV - s.NX - 1; v++) if (s.CutAcross(v)) Assert.Fail("corner " + v);
        }
    }
}
