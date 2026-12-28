using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U960: the bush with berries
    public class BerryBushTests
    {
        static MeshData[] grove; static MeshData Of(string name) { grove ??= MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes; return grove.First(m => m.name == name); }
        static bool Red(MeshData m, int v) => m.twig[v * 3 + 2] > Sprigs.BERRY && m.col[v * 3] > m.col[v * 3 + 1] * 3;
        static IEnumerable<(MeshData bush, MeshData made, bool far, bool ripe)> All()
        {
            var ways = BerryBush.Ways(Of(BerryBush.FULL)); foreach (bool far in new[] { false, true }) foreach (bool ripe in new[] { false, true }) { var b = Of(BerryBush.FULL + (far ? "__lod" : "")); yield return (b, BerryBush.Make(b, ripe ? ways : null, far), far, ripe); }
        }

        [Test]
        public void EveryBushIsSoundAndKeepsItsSize()
        {
            foreach (var (bush, m, far, ripe) in All())
            {
                string what = bush.name + (ripe ? " ripe" : " picked"); Assert.AreEqual(m.n * 3, m.pos.Length); Assert.AreEqual(m.n * 3, m.nor.Length); Assert.AreEqual(m.n * 3, m.col.Length); Assert.AreEqual(m.n * 3, m.twig.Length); Assert.IsTrue(m.idx.All(k => k >= 0 && k < m.n), what); Assert.IsTrue(m.pos.Concat(m.nor).Concat(m.col).All(v => !float.IsNaN(v)), what); Assert.IsTrue(m.col.All(v => v >= 0 && v <= 1.1f), what);
                double High(MeshData d) => Enumerable.Range(0, d.n).Max(v => d.pos[v * 3 + 1]); double Wide(MeshData d) => Enumerable.Range(0, d.n).Max(v => TerraMath.JsHypot(d.pos[v * 3], d.pos[v * 3 + 2])); Assert.AreEqual(High(bush), High(m), .09, what); Assert.AreEqual(Wide(bush), Wide(m), .09, what); Assert.Less(m.idx.Length / 3, far ? 700 : 2400, what);
            }
        }

        [Test]
        public void OneSeesFromAfarWhichBushHasBerries()
        {
            foreach (var (bush, m, far, ripe) in All())
            {
                int red = Enumerable.Range(0, m.n).Count(v => Red(m, v)); if (!ripe) { Assert.AreEqual(0, red, bush.name); continue; } Assert.Greater(red, far ? 50 : 240, bush.name);
                var up = new List<(double x, double y, double z)>(); for (int v = 0; v < m.n; v++) if (Red(m, v)) up.Add((m.pos[v * 3], m.pos[v * 3 + 1], m.pos[v * 3 + 2])); for (int side = 0; side < 4; side++) { double a = side * Math.PI / 2; Assert.IsTrue(up.Exists(p => p.x * Math.Cos(a) + p.z * Math.Sin(a) > .15), bush.name + ": berries on every side"); }
            }
        }

        // step U1001: the bush of the first valley stands in the meadows only, picked or not
        [Test]
        public void ItStandsInTheMeadows()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); land.ArtRevision = 455; var lands = Lands.FromWorld(w, land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; string Kind(int c) => Flora.Build(land, lands).First(kv => kv.Value.Exists(o => o.Cell == c)).Key;
            foreach (string where in new[] { "meadow", "snow", "jungle" })
            {
                int c = Enumerable.Range(0, land.N).First(k => land.Obj[k] == Flora.T_BUSH && LandSurface.BayRegion(k % land.W, k / land.W, 455) == where && !lands.Hidden(k)); string ripe = where == "meadow" ? BerryBush.FULL : where == "snow" ? LandBushes.SNOW : LandBushes.JUNGLE, bare = where == "meadow" ? BerryBush.BARE : where == "snow" ? LandBushes.SNOW_BARE : LandBushes.JUNGLE_BARE;
                Assert.AreEqual(ripe, Kind(c)); land.Obj[c] = Flora.T_BUSH_EMPTY; Assert.AreEqual(bare, Kind(c)); Assert.AreEqual(bare, Flora.Falling(land, new Folk.Dying { C = c, Type = Flora.T_BUSH, T = .5 }, out _)); land.Obj[c] = Flora.T_BUSH;
            }
            land.ArtRevision = 0; Assert.IsFalse(Flora.Build(land, lands).ContainsKey(LandBushes.SNOW_BARE), "the page has one bare bush");
        }
    }
}
