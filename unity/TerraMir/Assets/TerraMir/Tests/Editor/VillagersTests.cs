using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // step U988: the people of the neighbouring villages
    public class VillagersTests
    {
        LandShape land; Lands lands; Villagers v; double eve, wet; readonly double[] cam = { 18, 58, 18, 66, 14 };

        [SetUp] public void Up()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true;
            var town = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))); var folk = new Folk(land, lands, 12, 13, 1, new Stock()) { Sites = town }; folk.Ways = new Wayfinder(land, lands); land.Garden = HeadlandPlanting.Cells(land, lands); eve = wet = 0;
            v = new Villagers(land, lands, town, folk) { Eve = () => eve, WetK = () => wet, CamX = () => cam[0], CamZ = () => cam[1], CamPX = () => cam[2], CamPZ = () => cam[3], CamDist = () => cam[4] }; Look(18, 58);
        }
        void Look(double x, double z, double far = 14) { cam[0] = cam[2] = x; cam[1] = z; cam[3] = z + 8; cam[4] = far; }
        static readonly double[][] MIDDLE = { new[] { 15.5, 86 }, new[] { 41.7, 58 }, new[] { 19, 56.0 } };

        [Test] public void EveryVillageHasThreeWhoAreBusy()
        {
            for (int h = 0; h < 3; h++)
            {
                Look(MIDDLE[h][0], MIDDLE[h][1]); var deeds = new HashSet<string>(); double t = 0; int walked = 0, busy = 0;
                for (int k = 0; k < 9000; k++)
                {
                    t += .1; v.Update(.1, t);
                    foreach (var m in v.People)
                    {
                        if (m.Home != h) continue; Assert.IsTrue(m.Here, m.Name); var f = m.F; int c = land.Idx((int)Math.Floor(f.X), (int)Math.Floor(f.Z)); if (m.Walks) walked++; else { busy++; deeds.Add(m.At.T + " " + m.At.Deed); }
                        Assert.IsTrue(land.Bld[c] == 0 && land.Obj[c] == 0 && land.Heights[c] >= 2, m.Name + " at " + f.X + " " + f.Z);
                        foreach (var o in v.People) Assert.IsFalse(o != m && o.Here && o.At == m.At && m.At != null, m.Name + " and " + o.Name);
                    }
                }
                Assert.GreaterOrEqual(deeds.Count, 5, Villagers.HOMES[h] + ": " + string.Join(", ", deeds)); Assert.Greater(walked, busy / 60); Assert.Greater(busy, walked);
            }
        }

        [Test] public void InTheEveningTheySitByTheFire()
        {
            eve = .8; double t = 0; int by = 0; for (int k = 0; k < 3000; k++) { t += .1; v.Update(.1, t); foreach (var m in v.People) if (m.Home == 2 && !m.Walks && m.At.T == Folk.T_FIREPIT) by++; }
            Assert.Greater(by, 3000); Assert.IsTrue(v.Fires.Exists(o => o.K > .9)); Assert.IsTrue(v.Lights.Exists(l => l.On && l.Power > 1));
        }

        [Test] public void InTheRainTheyOpenTheirUmbrellas()
        {
            for (int k = 0; k < 50; k++) v.Update(.1, k * .1); Assert.IsTrue(v.People.TrueForAll(m => m.F.Umb == 0)); wet = .8; for (int k = 50; k < 650; k++) v.Update(.1, k * .1);
            Assert.IsTrue(v.People.Exists(m => m.Here)); foreach (var m in v.People) if (m.Here) { Assert.AreEqual(1, m.F.Umb, 1e-9, m.Name); Assert.IsTrue(m.Right == null, m.Name); }
        }

        [Test] public void ATouchMakesThemWave()
        {
            v.Update(.1, .1); int k = v.People.FindIndex(m => m.Here); Assert.GreaterOrEqual(k, 0); Assert.IsTrue(v.Hail(k)); Assert.IsFalse(v.Hail(k)); v.Update(.1, .2);
            Assert.AreEqual(Figure.Hands.Wave, v.People[k].Hands); for (int q = 0; q < v.People.Count; q++) { StringAssert.Contains(v.People[q].Name, v.Words(q)); Assert.Less(v.Words(q).Length, 60); } Assert.IsFalse(v.Hail(v.People.FindIndex(m => !m.Here))); for (int q = 0; q < 40; q++) v.Update(.1, .3 + q * .1); Assert.IsTrue(v.Hail(k));
        }

        [Test] public void NobodyIsThereWhenNobodyLooks()
        {
            Look(5, 160); v.Update(.1, .1); Assert.IsFalse(v.People.Exists(m => m.Here)); Look(18, 58, 90); v.Update(.1, .2); Assert.IsFalse(v.People.Exists(m => m.Here)); Look(18, 58); land.ArtRevision = 454; v.Update(.1, .3); Assert.IsFalse(v.People.Exists(m => m.Here));
        }

        [Test] public void AClosedLandHasNobody()
        {
            v.Update(.1, .1); Assert.IsTrue(v.People.Exists(m => m.Here)); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = false; land.Yards = new bool[land.N]; v.Update(.1, .2); foreach (var p in v.Places) Assert.IsFalse(lands.Hidden(p.C));
        }

        [Test] public void TheirNamesAreTheirOwn()
        {
            var mine = Enumerable.Range(0, 80).Select(k => Folk.Name(k)).ToList(); foreach (var m in v.People) Assert.IsFalse(mine.Contains(m.Name), m.Name); Assert.AreEqual(v.People.Count, v.People.Select(m => m.Name).Distinct().Count()); Assert.AreEqual(Villagers.HOMES.Length * Villagers.EACH, v.People.Count);
        }
    }
}
