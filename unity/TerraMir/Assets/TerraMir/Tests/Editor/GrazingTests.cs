// Step U978: a farm's animals have room (Core/Grazing).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class GrazingTests
    {
        static LandShape Valley() => LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text));
        static readonly Building Farm = new Building { T = "farm", I = 15, J = 8, Done = true, Prog = 1, Lvl = 1 };
        static Func<double> Rand(int seed) { var r = new System.Random(seed); return r.NextDouble; }

        [Test]
        public void ATightYardGrows()
        {
            var land = Valley(); int only = land.Idx(17, 10); var open = new HashSet<int> { only }; for (int i = 12; i <= 19; i++) open.Add(land.Idx(i, 12)); Func<int, Building, bool> good = (c, b) => open.Contains(c) && !land.Planted(c);
            var yard = Grazing.Of(land, 1, 5, good); var cells = yard.Cells(Farm); Assert.GreaterOrEqual(cells.Count, 5, "enough cells"); CollectionAssert.AllItemsAreUnique(cells); CollectionAssert.IsSubsetOf(cells, open);
            for (int j = 6; j <= 11; j++) for (int i = 13; i <= 18; i++) open.Add(land.Idx(i, j)); foreach (int c in yard.Cells(Farm)) { Assert.That(c % land.W, Is.InRange(14, 17), "a yard with room stays as the page has it"); Assert.That(c / land.W, Is.InRange(7, 10)); }
            open.Clear(); Assert.IsFalse(yard.Spot(Farm, Rand(1), .15, out _, out _), "no free cell, no place");
        }

        [Test]
        public void OnlyWhereTheWholeWayIsFree()
        {
            // two free cells with a house between them, and one beside the first
            var land = Valley(); var open = new HashSet<int> { land.Idx(14, 10), land.Idx(16, 10), land.Idx(14, 9) }; var yard = Grazing.Of(land, 1, 3, (c, b) => open.Contains(c)); var rand = Rand(2); int went = 0;
            for (int k = 0; k < 200; k++)
            {
                if (!yard.Next(Farm, rand, .15, 14.5, 10.5, 3, out double x, out double z)) continue; went++; Assert.Less(x, 15, "not through the house"); Assert.IsTrue(yard.Open(Farm, 14.5, 10.5, x, z));
            }
            Assert.Greater(went, 100); Assert.IsFalse(yard.Open(Farm, 14.5, 10.5, 16.5, 10.5));
        }

        [Test]
        public void WhereThereIsRoom()
        {
            // a hen stands in the middle of one of two cells: nearly everybody goes to the other
            var land = Valley(); int a = land.Idx(14, 10), o = land.Idx(16, 10); var yard = Grazing.Of(land, 1, 2, (c, b) => c == a || c == o); double x = 14.5, z = 10.5; land.Around.Tell(this, x + TerraMath.Wdx(x, z), land.StandY(x, z), z + TerraMath.Wdz(x, z), 0, 1, .06, .17); land.Around.Next();
            var rand = Rand(3); int other = 0; for (int k = 0; k < 100; k++) { Assert.IsTrue(yard.Spot(Farm, rand, .15, out double px, out _)); if (px > 15) other++; } Assert.Greater(other, 85);
        }

        [Test]
        public void BesideTheFlowersNotInThem()
        {
            // every cell of the yard has its bed: they stand in the lanes between the beds, and go along them where they can
            var land = Valley(); land.Kerbs = new Kerbs(land); var open = new HashSet<int>(); for (int j = 10; j <= 11; j++) for (int i = 13; i <= 17; i++) { open.Add(land.Idx(i, j)); land.Obj[land.Idx(i, j)] = Kerbs.BED; }
            var yard = Grazing.Of(land, 1, 5, (c, b) => open.Contains(c)); var rand = Rand(4); double x = 0, z = 0; int over = 0, went = 0; Assert.IsTrue(yard.Spot(Farm, rand, .15, out x, out z));
            for (int k = 0; k < 200; k++)
            {
                double off = Math.Max(Math.Abs(x - Math.Floor(x) - .5), Math.Abs(z - Math.Floor(z) - .5)); Assert.Greater(off, Kerbs.HALF + .1, "not in the flowers"); if (!yard.Next(Farm, rand, .15, x, z, 3, out double nx, out double nz)) continue; went++; bool up = false;
                for (int q = 1; q < 12; q++) up |= land.Kerbs.Up(x + (nx - x) * q / 12, z + (nz - z) * q / 12) > Kerbs.HIGH * .7; if (up) over++; x = nx; z = nz;
            }
            Assert.Greater(went, 150); Assert.Less(over, went / 2, "ways over a bed");
        }

        [Test]
        public void ALargeOneKeepsItsHindLegsOutOfTheFlowers()
        {
            // step U1133: a row of cells without beds between two rows with them
            var land = Valley(); land.Kerbs = new Kerbs(land); var open = new HashSet<int>(); for (int i = 13; i <= 17; i++) { open.Add(land.Idx(i, 11)); land.Obj[land.Idx(i, 11)] = 0; land.Obj[land.Idx(i, 10)] = land.Obj[land.Idx(i, 12)] = Kerbs.BED; }
            var yard = Grazing.Of(land, 1, 5, (c, b) => open.Contains(c)); double Near(double body) { var rand = Rand(6); double sum = 0; for (int k = 0; k < 200; k++) { Assert.IsTrue(yard.Spot(Farm, rand, .15, out double x, out double z, body)); sum += Math.Max(0, body + Kerbs.HALF - (1 - Math.Abs(z - 11.5))); } return sum / 200; }
            Assert.Less(Near(.45), .02, "in the middle of the lane"); Assert.IsTrue(yard.Next(Farm, Rand(7), .15, 14.5, 11.5, 3, out double nx, out _, .3)); Assert.That(nx, Is.InRange(13, 18));
        }

        [Test]
        public void ThePageHasNone() { var land = new SceneRig().land; Assert.Less(land.ArtRevision, 455); Assert.IsNull(Grazing.Of(land, 1, 5, (c, b) => true)); }
    }
}
