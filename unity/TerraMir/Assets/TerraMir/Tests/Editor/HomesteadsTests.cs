using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // step U987: the things in the yards of the neighbouring villages
    public class HomesteadsTests
    {
        static LandShape Map(out Lands lands)
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land);
            for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; return land;
        }
        static List<HeadlandPlanting.Detail> Things(LandShape land, Lands lands, bool[] yard = null) { var to = new List<HeadlandPlanting.Detail>(); Homesteads.Furnish(land, lands, to, yard); return to; }
        static int Cell(LandShape land, HeadlandPlanting.Detail d) { TerraMath.Unwarp(d.X, d.Z, out double x, out double z); return land.Idx((int)Math.Floor(x), (int)Math.Floor(z)); }

        [Test] public void EveryVillageHasItsThings()
        {
            var land = Map(out var lands); var yard = new bool[land.N]; var things = Things(land, lands, yard);
            int Near(string village) => things.Count(d => land.Neighbours.Any(h => Homesteads.Village(h.mesh) == village && TerraMath.JsHypot(h.i + 1 - d.X, h.j + 1 - d.Z) < 4.5));
            Assert.GreaterOrEqual(Near("palm"), 5); Assert.GreaterOrEqual(Near("pass"), 7); Assert.GreaterOrEqual(Near("snow"), 7);
            foreach (var d in things)
            {
                int c = Cell(land, d); Assert.IsTrue(yard[c]); Assert.IsTrue(Homesteads.Is(d.Kind, out int t) && t > 0, d.Kind);
                Assert.IsTrue(land.Heights[c] >= 2 && land.Obj[c] == 0 && land.Path[c] == 0 && !land.NeighbourAt(c), d.Kind + " " + d.X + " " + d.Z);
                foreach (var e in things) if (!e.Equals(d)) Assert.Greater(TerraMath.JsHypot(e.X - d.X, e.Z - d.Z), 1.05, d.Kind + " beside " + e.Kind);
                foreach (var h in land.Neighbours)      // nobody has to climb over a thing to get out of the door
                {
                    double a = h.angle * Math.PI / 180, x = h.i + 1 + TerraMath.Wdx(h.i + 1, h.j + 1) + Math.Sin(a) * 1.6, z = h.j + 1 + TerraMath.Wdz(h.i + 1, h.j + 1) + Math.Cos(a) * 1.6;
                    Assert.Greater(TerraMath.JsHypot(d.X - x, d.Z - z), .55, d.Kind + " before the door of " + h.mesh);
                }
            }
            Assert.GreaterOrEqual(yard.Count(o => o), things.Count); Assert.Less(yard.Count(o => o), things.Count * 2);
        }

        [Test] public void AThingGivesWayToABuilding()
        {
            var land = Map(out var lands); var d = Things(land, lands)[0]; int c = Cell(land, d); land.Bld[c] = 7;
            foreach (var e in Things(land, lands)) Assert.AreNotEqual(c, Cell(land, e), e.Kind);
        }

        [Test] public void NobodyWalksOrLiesInTheThings()
        {
            var land = Map(out var lands); var garden = HeadlandPlanting.Cells(land, lands); Assert.IsNotNull(land.Yards); int n = 0; land.Garden = garden;
            for (int c = 0; c < land.N; c++) if (land.Yard(c)) { n++; Assert.IsTrue(garden[c] && land.Thorny(c) && land.ByYard(c)); }
            Assert.Greater(n, 18);
            var stones = new Strewn(land, c => true, c => false); var into = new List<Lawn.Sprig>(); for (int c = 0; c < land.N; c++) if (land.ByYard(c)) stones.Fill(c, 0, into); Assert.AreEqual(0, into.Count);
        }

        [Test] public void TheOldLandHasNoYards()
        {
            var land = Map(out var lands); land.ArtRevision = 454; Assert.AreEqual(0, Things(land, lands).Count); HeadlandPlanting.Cells(land, lands); Assert.IsNull(land.Yards);
        }

        [Test] public void TheVillageOfAHouse()
        {
            Assert.AreEqual("snow", Homesteads.Village("snow_hall")); Assert.AreEqual("", Homesteads.Village("rockGroup")); Assert.AreEqual("", Homesteads.Village(null)); Assert.IsFalse(Homesteads.Is("snow_hall", out _)); Assert.IsTrue(Homesteads.Is("dec_25", out int t)); Assert.AreEqual(25, t);
        }
    }
}
