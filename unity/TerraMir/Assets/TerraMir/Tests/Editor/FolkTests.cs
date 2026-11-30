// Checks the residents (step U9): they start where the prototype puts them (hallSpot), stroll only over land
// they may walk on, and are brought back to the hall when the ground under them turns to water.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FolkTests
    {
        LandShape land; Lands lands; Folk folk;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            folk = new Folk(land, lands, 12, 13, 7);
        }

        [Test]
        public void HallSpotsMatchPrototype()
        {
            // hallSpot(0..15) in the prototype's new game
            double[] want = { 11.5, 12.5, 12.5, 12.5, 13.5, 12.5, 14.5, 12.5, 11.5, 13.5, 14.5, 13.5, 11.5, 14.5, 14.5, 14.5, 11.5, 15.5, 12.5, 15.5, 13.5, 15.5, 14.5, 15.5 };
            for (int k = 0; k < 16; k++)
            {
                folk.HallSpot(k, out double x, out double z);
                int q = k % 12;
                Assert.AreEqual(want[q * 2], x, 1e-9, "hallSpot(" + k + ") x");
                Assert.AreEqual(want[q * 2 + 1], z, 1e-9, "hallSpot(" + k + ") z");
            }
        }

        [Test]
        public void FiveResidentsStartAroundTheHall()
        {
            folk.Spawn(5);
            Assert.AreEqual(5, folk.People.Count);
            double[] want = { 14.5, 13.5, 11.5, 15.5, 14.5, 15.5, 13.5, 12.5, 14.5, 13.5 };   // spawnFolk(5) in the prototype
            for (int k = 0; k < 5; k++)
            {
                Assert.AreEqual(want[k * 2], folk.People[k].X, 1e-9);
                Assert.AreEqual(want[k * 2 + 1], folk.People[k].Z, 1e-9);
                Assert.AreEqual(Folk.Cols[k], folk.People[k].Col);
                Assert.AreEqual("idle", folk.People[k].State);
            }
        }

        [Test]
        public void ResidentsStrollOnlyWhereTheyMay()
        {
            folk.Spawn(5);
            double t = 0; bool moved = false;
            for (int s = 0; s < 1200; s++)   // one minute
            {
                folk.Update(.05, t += .05);
                foreach (var f in folk.People)
                {
                    int c = folk.CellOf(f);
                    Assert.IsTrue(folk.Walkable(c), "on land");
                    Assert.AreEqual(0, land.Bld[c], "not inside a building");
                    Assert.IsFalse(lands.Hidden(c), "not under the clouds");
                    if (f.State == "walk") moved = true;
                }
            }
            Assert.IsTrue(moved, "someone went for a walk");
        }

        [Test]
        public void WaterUnderFootSendsThemBackToTheHall()
        {
            folk.Spawn(5);
            var f = folk.People[0];
            f.X = 18.5; f.Z = 13.5; f.State = "idle"; f.Wait = 5;
            int c = folk.CellOf(f);
            land.Heights[c] = 1;   // the ground under them was lowered into the sea
            folk.Update(.05, 0);
            int now = folk.CellOf(f);
            Assert.AreNotEqual(c, now);
            Assert.IsTrue(folk.Walkable(now));
            Assert.That(f.X, Is.InRange(11.0, 15.0)); Assert.That(f.Z, Is.InRange(12.0, 16.0));
        }
    }
}
