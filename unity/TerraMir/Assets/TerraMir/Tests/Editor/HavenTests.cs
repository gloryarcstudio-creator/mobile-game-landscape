using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U784: the pier in one piece (Core/Haven)
    public class HavenTests
    {
        LandShape land; Construction sites; List<(int i, int j)> spots;

        [OneTimeSetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); sites = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land)));
            spots = new List<(int, int)>(); for (int j = 0; j < 42; j++) for (int i = 0; i < 34; i++) { int c = land.Idx(i, j), h = land.Heights[c]; if (h < 2 || h > 4 || land.Heights[c + 1] != h || land.Heights[c + land.W] != h || land.Heights[c + land.W + 1] != h) continue; if (sites.PierBerth(i, j, out _) >= 0) spots.Add((i, j)); }
        }

        double Ground(DockMesh d, double x, double z) { double c = Math.Cos(d.Turn), s = Math.Sin(d.Turn); TerraMath.Unwarp(d.Stands.X + x * c + z * s, d.Stands.Z - x * s + z * c, out double a, out double b); return land.SampleY(a, b) - d.Stands.Y; }

        [Test]
        public void EveryPierIsSoundAndItsPostsReachTheGround()
        {
            Assert.Greater(spots.Count, 20); foreach (var (i, j) in spots)
            {
                var d = DockMesh.Haven(land, sites, i, j, false); string at = i + "," + j; Assert.IsNotNull(d, at); Assert.IsTrue(d.Tris > 900 && d.Tris < 6000, at + ": " + d.Tris); Assert.AreEqual(d.Tris * 3, d.Pos.Count);
                foreach (var p in d.Pos) Assert.IsTrue(Math.Abs(p.X) < 2 && p.Z > -1.2 && p.Z < 5.5 && p.Y < 1.7 && p.Y > -6, at + ": " + p.X + " " + p.Y + " " + p.Z);
                var deck = d.Pos.Where(p => Math.Abs(p.Y - DockMesh.DECK) < .001).ToList(); Assert.Greater(deck.Count, 13 * 6, at); double low = d.Pos.Min(p => p.Y); Assert.Less(low, -.05, at);
            }
        }

        // the bank does not come through the boards of the deck or of the gangway
        [Test]
        public void TheGangwayRunsOverTheBank()
        {
            int far = 0; foreach (var (i, j) in spots)
            {
                var d = DockMesh.Haven(land, sites, i, j, false); int through = 0, all = 0;
                for (int t = 0; t < d.Tris; t++)      // the boards: wide level triangles seen from above
                {
                    V3 a = d.Pos[3 * t], b = d.Pos[3 * t + 1], c = d.Pos[3 * t + 2], u = b - a, v = c - a; double ny = u.Z * v.X - u.X * v.Z, nx = u.Y * v.Z - u.Z * v.Y, nz = u.X * v.Y - u.Y * v.X, l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < .035 || ny / l < .7) continue;
                    double x = (a.X + b.X + c.X) / 3, y = (a.Y + b.Y + c.Y) / 3, z = (a.Z + b.Z + c.Z) / 3; if (z < .7) continue; all++; if (Ground(d, x, z) > y + .02) through++;
                }
                Assert.Greater(all, 10); if (through > all * .12) far++;
            }
            Assert.LessOrEqual(far, spots.Count / 12, far + " of " + spots.Count + " piers with the bank over their boards");
        }

        [Test]
        public void TheBerthStaysFree()
        {
            foreach (var (i, j) in spots)
            {
                var d = DockMesh.Haven(land, sites, i, j, false); int berth = sites.PierBerth(i, j, out _); double x = berth % land.W + .5, z = berth / land.W + .5, dx = x + TerraMath.Wdx(x, z) - d.Stands.X, dz = z + TerraMath.Wdz(x, z) - d.Stands.Z, len = Math.Sqrt(dx * dx + dz * dz), sea = LandShape.WATER - d.Stands.Y;
                foreach (var p in d.Pos) if (p.Z > Math.Max(.95, len - .5) && p.Y < sea + .45) Assert.Greater(p.X, .26, i + "," + j + ": something in the boat's place");
            }
        }

        [Test]
        public void TheOfficeGetsTheBackOfTheDeck()
        {
            var (i, j) = spots[0]; var plain = DockMesh.Haven(land, sites, i, j, false); var office = DockMesh.Haven(land, sites, i, j, true); Assert.Less(office.Tris, plain.Tris);
            Assert.IsFalse(office.Pos.Any(p => p.X > -1 && p.X < .2 && p.Z < .10 && p.Z > -.68 && p.Y > .25), "nothing stands where the office goes"); Assert.IsTrue(plain.Pos.Any(p => p.Y > 1.3), "the mast");
        }

        [Test]
        public void TheModelForTheMenusStandsOnItsOwn()
        {
            var m = DockMesh.HavenModel(); Assert.IsTrue(m.Tris > 900 && m.Tris < 5500, "" + m.Tris); Assert.IsTrue(m.Pos.Min(p => p.Y) > -1.1 && m.Pos.Max(p => p.Y) < 1.3); Assert.IsTrue(m.Pos.Max(p => p.Z) < 2.5); var pic = DockMesh.HavenPicture(); Assert.IsTrue(pic.Tris > m.Tris); Assert.Less(pic.Pos.Min(p => p.Z), -1.5, "the water is in front"); Assert.IsNull(DockMesh.Haven(land, sites, 14, 10, false), "no water beside it");
        }
    }
}
