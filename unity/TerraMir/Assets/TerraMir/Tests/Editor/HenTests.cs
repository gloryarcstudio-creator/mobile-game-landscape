// Checks the hens by the farm (step U45) against the running prototype: henLand around a farm at 15,13 (the farm's own
// cells are not, a flower bed is, a bench is not, a cell being dug is not), three hens a finished farm in the buildings'
// order (two farms: hens 0-2 and 3-5, as updateHens assigns them), at most four farms, none for an unfinished one, and
// that they stand and aim at hen land, walking no faster than .55 a second (one that cuts a corner of the farm starts
// again elsewhere), pecking and hopping no higher than the prototype.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class HenTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Hens hens;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            hens = new Hens(land, lands, sites);
        }

        Building Farm(int i, int j, bool done = true)
        {
            var b = new Building { T = "farm", I = i, J = j, Done = done, Prog = done ? 1 : 0 };
            sites.List.Add(b); sites.IndexBuildings();
            return b;
        }

        [Test]
        public void HenLand()
        {
            Assert.AreEqual(14, sites.List.Count, "the hall and thirteen ruins, as in the prototype");
            var b = Farm(15, 13);
            Assert.AreEqual(14, sites.List.IndexOf(b));
            string[] want = { "1111", "1001", "1001", "1111" };   // rows j 12..15, cells i 14..17
            for (int j = 12; j < 16; j++)
            {
                string row = "";
                for (int i = 14; i < 18; i++) row += hens.Land(land.Idx(i, j), b) ? "1" : "0";
                Assert.AreEqual(want[j - 12], row, "row " + j);
            }
            land.Obj[land.Idx(14, 12)] = 10; land.Obj[land.Idx(17, 15)] = 12;
            Assert.IsTrue(hens.Land(land.Idx(14, 12), b), "a flower bed");
            Assert.IsFalse(hens.Land(land.Idx(17, 15), b), "a bench");
            hens.Busy = c => c == land.Idx(14, 13);
            Assert.IsFalse(hens.Land(land.Idx(14, 13), b), "being dug");
            Assert.IsFalse(hens.Land(land.Idx(22, 11), b), "water");
        }

        [Test]
        public void ThreeHensAFarm()
        {
            hens.Update(.05, 0);
            Assert.IsTrue(hens.List.All(h => h.B == null), "no farm, no hens");
            Farm(20, 12, false);
            hens.Update(2.1, 1);
            Assert.IsTrue(hens.List.All(h => h.B == null), "an unfinished farm keeps none");
            var a = Farm(15, 13); var b = Farm(8, 20);
            hens.Update(2.1, 2);
            var got = hens.List.Select(h => h.B == null ? -1 : sites.List.IndexOf(h.B)).ToArray();
            CollectionAssert.AreEqual(new[] { 15, 15, 15, 16, 16, 16, -1, -1, -1, -1, -1, -1 }, got);
            Assert.IsTrue(hens.List.Take(6).All(h => h.Ok));
            Farm(4, 24); Farm(12, 24); Farm(9, 28);
            hens.Update(2.1, 3);
            Assert.AreEqual(4, hens.Farms().Count, "at most four farms keep hens");
            Assert.IsTrue(hens.List.All(h => h.B != null));
            sites.List.Remove(a); sites.IndexBuildings();
            hens.Update(2.1, 4);
            Assert.IsFalse(hens.List.Any(h => h.B == a), "a farm taken down lets its hens go");
        }

        [Test]
        public void SpotsAroundTheFarm()
        {
            var b = Farm(15, 13);
            for (int n = 0; n < 300; n++)
            {
                Assert.IsTrue(hens.Spot(b, out double x, out double z));
                int i = (int)System.Math.Floor(x), j = (int)System.Math.Floor(z);
                Assert.IsTrue(i >= 14 && i <= 17 && j >= 12 && j <= 15, "within b.i-1..b.i+2, b.j-1..b.j+2");
                Assert.IsTrue(x - i >= .15 - 1e-12 && x - i <= .85 + 1e-12 && z - j >= .15 - 1e-12 && z - j <= .85 + 1e-12, "away from the cell's edge");
                Assert.IsTrue(hens.Land(land.Idx(i, j), b));
            }
        }

        [Test]
        public void TheyWalkPeckAndHop()
        {
            Farm(15, 13);
            double t = 0, dt = .05;
            hens.Update(dt, t);
            var last = hens.List.Take(3).Select(h => new[] { h.X, h.Z }).ToArray();
            bool walked = false, pecked = false;
            for (int s = 0; s < 1200; s++)
            {
                t += dt; hens.Update(dt, t);
                for (int k = 0; k < 3; k++)
                {
                    var h = hens.List[k];
                    Assert.IsTrue(h.Ok);
                    // where it stops is hen land; on the way it may cut a corner of the farm for a frame, and the next
                    // update starts it again elsewhere, as in the prototype
                    double toGo = System.Math.Sqrt((h.Tx - h.X) * (h.Tx - h.X) + (h.Tz - h.Z) * (h.Tz - h.Z));
                    if (toGo < Hens.NEAR) Assert.IsTrue(hens.Land(hens.CellAt(h.X, h.Z), h.B), "standing on hen land");
                    Assert.IsTrue(hens.Land(hens.CellAt(h.Tx, h.Tz), h.B), "going to hen land");
                    double step = System.Math.Sqrt((h.X - last[k][0]) * (h.X - last[k][0]) + (h.Z - last[k][1]) * (h.Z - last[k][1]));
                    // a hen whose path cut a corner it may not stand on starts again elsewhere, as in the prototype
                    bool again = h.X == h.Tx && h.Z == h.Tz && step > Hens.WALK * dt + 1e-9;
                    if (!again) Assert.LessOrEqual(step, Hens.WALK * dt + 1e-9, "at most .55 a second");
                    if (step > 0) walked = true;
                    if (h.Peck > 0) pecked = true;
                    Assert.IsTrue(h.Peck >= 0 && h.Peck <= 1);
                    Assert.IsTrue(h.Hop >= 0 && h.Hop <= .02);
                    hens.Pose(h, out double x, out double y, out double z);
                    Assert.AreEqual(land.StandY(h.X, h.Z) + h.Hop, y, 1e-12);
                    Assert.AreEqual(h.X + TerraMath.Wdx(h.X, h.Z), x, 1e-12);
                    last[k][0] = h.X; last[k][1] = h.Z;
                }
            }
            Assert.IsTrue(walked && pecked, "in a minute they both walk and peck");
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes);
            Assert.AreEqual("hen", list[0].Type);
            Assert.AreEqual(660, list[0].N, "henMesh: two icosahedrons and five boxes");
        }
    }
}
