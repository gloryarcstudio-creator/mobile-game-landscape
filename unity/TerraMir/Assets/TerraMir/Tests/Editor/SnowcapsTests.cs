using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U961: snow on the roofs in the snowy lands
    public class SnowcapsTests
    {
        // a thing put together from faces with four corners, each corner of its own
        sealed class Thing
        {
            public readonly List<float> Pos = new List<float>(), Nor = new List<float>(); public readonly List<int> Tri = new List<int>();
            public int Side(params double[] p)
            {
                int at = Pos.Count / 3; double ux = p[3] - p[0], uy = p[4] - p[1], uz = p[5] - p[2], wx = p[6] - p[0], wy = p[7] - p[1], wz = p[8] - p[2], x = uy * wz - uz * wy, y = uz * wx - ux * wz, z = ux * wy - uy * wx, l = Math.Sqrt(x * x + y * y + z * z);
                for (int k = 0; k < 4; k++) { for (int o = 0; o < 3; o++) Pos.Add((float)p[k * 3 + o]); Nor.Add((float)(x / l)); Nor.Add((float)(y / l)); Nor.Add((float)(z / l)); }
                Tri.AddRange(new[] { at, at + 1, at + 2, at, at + 2, at + 3 }); return at;
            }
            // two slopes with their ridge along z: corners 0, 1 of each lie on the eaves, 2, 3 on the ridge
            public int Gable(double x, double z, double eaves, double ridge, double half)
            {
                int at = Side(x + half, eaves, z + 1, x + half, eaves, z - 1, x, ridge, z - 1, x, ridge, z + 1); Side(x - half, eaves, z - 1, x - half, eaves, z + 1, x, ridge, z + 1, x, ridge, z - 1); return at;
            }
            public int Floor(double x, double z, double y, double half) => Side(x - half, y, z + half, x + half, y, z + half, x + half, y, z - half, x - half, y, z - half);
            public int Wall(double x, double z, double y, double half) => Side(x - half, 0, z, x + half, 0, z, x + half, y, z, x - half, y, z);
            public float[] Bent; public float[] Lie() => Snowcaps.Lie(Pos.ToArray(), Bent = Nor.ToArray(), Tri.ToArray());
        }
        const float L = Snowcaps.LEVEL;

        [Test]
        public void ItLiesOverTheUpperPartOfARoofAndTheEavesStayFree()
        {
            var t = new Thing(); int deck = t.Floor(0, 0, .1, 1.2), wall = t.Wall(0, 1, 1, .8), roof = t.Gable(0, 0, 1, 2, 1); var on = t.Lie();
            foreach (int free in new[] { deck, wall }) for (int k = 0; k < 4; k++) Assert.AreEqual(Snowcaps.NONE, on[free + k], "the deck and the wall");
            foreach (int slope in new[] { roof, roof + 4 }) { Assert.AreEqual(L - Snowcaps.FREE, on[slope], .001, "the eaves"); Assert.AreEqual(L + 1 - Snowcaps.FREE, on[slope + 2], .001, "the ridge"); }
        }

        [Test]
        public void EveryTowerHasAnEdgeOfItsOwn()
        {
            var t = new Thing(); int high = t.Gable(0, 0, 2, 3, 1), low = t.Gable(5, 0, 1.4, 1.8, 1); var on = t.Lie();
            Assert.AreEqual(L - .3, on[high], .001); Assert.AreEqual(L + .7, on[high + 2], .001); Assert.AreEqual(L - .12, on[low], .001); Assert.AreEqual(L + .28, on[low + 2], .001);
        }

        [Test]
        public void AFlatRoofIsCoveredWhole()
        {
            var t = new Thing(); t.Floor(0, 0, .1, 1.2); int roof = t.Floor(0, 0, 1.5, 1); var on = t.Lie(); for (int k = 0; k < 4; k++) Assert.Greater(on[roof + k], L + .04);
        }

        [Test]
        public void ASeamOfTheRoofLiesUnderItAndAChimneyDoesNot()
        {
            // a batten .03 high down one slope, and a wall that stands on the same slope
            var t = new Thing(); int roof = t.Gable(0, 0, 1, 2, 1), batten = t.Side(.9, 1.1, 0, .1, 1.9, 0, .1, 1.93, 0, .9, 1.13, 0), chimney = t.Side(.7, 1.3, .3, .5, 1.5, .3, .5, 2.2, .3, .7, 2.2, .3); var on = t.Lie();
            Assert.AreEqual(L + Snowcaps.BURIED - .2, on[batten], .001); Assert.AreEqual(L + Snowcaps.BURIED + .6, on[batten + 1], .001); for (int k = 0; k < 4; k++) Assert.AreEqual(Snowcaps.NONE, on[chimney + k]);
            for (int o = 0; o < 3; o++) { Assert.AreEqual(t.Nor[roof * 3 + o], t.Bent[batten * 3 + o], "it is lit like the roof"); Assert.AreEqual(t.Nor[chimney * 3 + o], t.Bent[chimney * 3 + o]); }
        }

        // the bird station: a house beside a tower twice as high; the tower's floor lies under a roof
        [Test]
        public void ALowHouseBesideATowerHasSnowAndTheFloorUnderARoofHasNone()
        {
            var t = new Thing(); int yard = t.Floor(2, 0, .1, 3), house = t.Gable(0, 0, .7, 1.2, 1), roof = t.Gable(3, 0, 2.6, 3, .6), floor = t.Floor(3, 0, 2, .5); var on = t.Lie();
            for (int k = 0; k < 4; k++) { Assert.AreEqual(Snowcaps.NONE, on[yard + k], "the yard"); Assert.AreEqual(Snowcaps.NONE, on[floor + k], "the floor of the tower"); } Assert.Greater(on[house + 2], L + .3); Assert.Greater(on[roof + 2], L + .2);
        }

        // an awning hangs about as low as a roof can be: all of it has snow or none
        [Test]
        public void AnAwningIsNotCutInTwo()
        {
            foreach (double at in new[] { .4, .5, .55, .6, .65, .7 }) { var t = new Thing(); t.Gable(0, 0, 1, 1.6, 1); int awning = t.Side(3, at - .1, 1, 3, at - .1, 0, 2, at + .1, 0, 2, at + .1, 1); var on = t.Lie(); Assert.AreEqual(at >= .6, on[awning] != Snowcaps.NONE, "at " + at); for (int k = 1; k < 4; k++) Assert.AreEqual(on[awning] == Snowcaps.NONE, on[awning + k] == Snowcaps.NONE, "at " + at); }
        }

        [Test]
        public void WhatHasNoRoofStaysAsItIs()
        {
            var t = new Thing(); t.Wall(0, 0, 1, 1); Assert.IsNull(t.Lie());
        }

        // every triangle by itself, with the normal of its own plane
        static float[] Flat(float[] pos)
        {
            int n = pos.Length / 3; var nor = new float[n * 3];
            for (int v = 0; v + 2 < n; v += 3)
            {
                double ux = pos[v * 3 + 3] - pos[v * 3], uy = pos[v * 3 + 4] - pos[v * 3 + 1], uz = pos[v * 3 + 5] - pos[v * 3 + 2], wx = pos[v * 3 + 6] - pos[v * 3], wy = pos[v * 3 + 7] - pos[v * 3 + 1], wz = pos[v * 3 + 8] - pos[v * 3 + 2], x = uy * wz - uz * wy, y = uz * wx - ux * wz, z = ux * wy - uy * wx, l = Math.Max(1e-9, Math.Sqrt(x * x + y * y + z * z));
                for (int k = 0; k < 3; k++) { nor[(v + k) * 3] = (float)(x / l); nor[(v + k) * 3 + 1] = (float)(y / l); nor[(v + k) * 3 + 2] = (float)(z / l); }
            }
            return nor;
        }

        [Test]
        public void EveryHouseGetsSnowAndKeepsItsEavesAndWalls()
        {
            int houses = 0;
            foreach (var m in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/housemesh").bytes))
            {
                if (!m.Type.StartsWith("bld_house")) continue; houses++; int n = m.Pos.Length / 3; var tri = Enumerable.Range(0, n).ToArray(); var nor = Flat(m.Pos);
                var on = Snowcaps.Lie(m.Pos.ToArray(), nor, tri); Assert.IsNotNull(on, m.Type); double top = Enumerable.Range(0, n).Max(v => m.Pos[v * 3 + 1]), under = 0, over = 0, free = 0;
                for (int v = 0; v < n; v++) { if (on[v] == Snowcaps.NONE) continue; double at = on[v] > L + 2 ? on[v] - Snowcaps.BURIED - L : on[v] - L; if (at > 0) over++; else free++; if (at > 0 && m.Pos[v * 3 + 1] < Math.Min(Snowcaps.HIGH, top * Snowcaps.BELOW) - .1) under++; }
                Assert.Greater(over, 20, m.Type); Assert.Greater(free, 6, m.Type + ": its eaves"); Assert.AreEqual(0, under, m.Type + ": snow on the floor");
            }
            Assert.GreaterOrEqual(houses, 12);
        }

        // step U962: it lies on what is built, not on what blooms, is hot or is used
        [Test]
        public void DecorationsCarryItWhereNobodySitsOrEats()
        {
            foreach (int t in new[] { 13, 14, -1, 19, 38, 41, 49, 81 }) Assert.IsTrue(Snowcaps.Carries(t), "" + t); foreach (int t in new[] { 10, 12, 15, 40, 45, 50, 51, 60, 72 }) Assert.IsFalse(Snowcaps.Carries(t), "" + t);
            int seen = 0; foreach (var m in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes))
            {
                if (m.Type.StartsWith("bare_")) continue; int t = m.Type == "dec_rail" ? -1 : int.TryParse(m.Type.Substring(4), out int v) ? v : 0; if (t == 0 || !Snowcaps.Carries(t)) continue; seen++; int n = m.Pos.Length / 3; double top = Enumerable.Range(0, n).Max(k => m.Pos[k * 3 + 1]);
                var on = Snowcaps.Lie(m.Pos.ToArray(), Flat(m.Pos), Enumerable.Range(0, n).ToArray(), Snowcaps.SMALL); if (on == null) { Assert.AreEqual(17, t, m.Type + " has no place for snow"); continue; }
                for (int k = 0; k < n; k++) if (on[k] != Snowcaps.NONE && on[k] < L + 2 && on[k] > L) Assert.Greater(m.Pos[k * 3 + 1], top * .25, m.Type + ": snow at its foot");
            }
            Assert.GreaterOrEqual(seen, 18);
        }

        [Test]
        public void OnlyTheSnowyLandsHaveIt()
        {
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455;
            Assert.IsTrue(Snowcaps.Lies(land, 9, 62)); Assert.IsFalse(Snowcaps.Lies(land, 12, 13), "the hall"); Assert.IsFalse(Snowcaps.Lies(land, 20, 90), "the jungle"); land.ArtRevision = 0; Assert.IsFalse(Snowcaps.Lies(land, 9, 62), "the frozen page");
        }
    }
}
