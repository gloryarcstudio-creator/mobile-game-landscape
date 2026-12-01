// Checks resting (step U48) against the prototype's seekRest, sit, endRest and unseat: the places on a bench (by the
// resident's phase), at a well and a fountain (the second one on the other side) and on a swing as the prototype's
// sit(f) puts them (cells around the hall at 12,13); room for one on a bench or a swing and two at a well or a fountain;
// only within 10 cells each way; the walk there, the sitting height and getting up; unseat when a decoration is
// moved or removed, and one gone before the resident comes; workers do not rest.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RestTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; double t;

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
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            works.Stock.Wood = 40; works.Stock.Food = 0;
            t = 0;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Folk.Person At(int k, double x, double z) { var f = folk.People[k]; f.X = x; f.Z = z; f.State = "idle"; f.Wait = 99; return f; }

        [Test]
        public void TheSeatsAsThePrototype()
        {
            Assert.AreEqual(12, sites.Hall.I); Assert.AreEqual(13, sites.Hall.J);
            var f = folk.People[0];
            // i, j, kind, phase, residents there; then x, z, rotation.y and sitY after the prototype's sit(f)
            double[][] want = {
                new[] { 14, 16, 12, 4, 1, 14.53, 16.37, 1.5707963267948966, .1 },
                new[] { 14, 16, 12, 1, 1, 14.53, 16.63, 1.5707963267948966, .1 },
                new[] { 15, 15, 12, 1, 1, 15.53, 15.63, 1.5707963267948966, .1 },
                new[] { 10, 15, 13, 1, 1, 10.9, 15.62, -1.8622531212727618, 0 },
                new[] { 10, 15, 13, 1, 2, 10.1, 15.38, 1.2793395323170316, 0 },
                new[] { 17, 12, 15, 1, 2, 17.1, 12.38, 1.2793395323170302, 0 },
                new[] { 15, 11, 22, 1, 1, 15.5, 11.5, 6.283185307179586, .12 } };
            foreach (var w in want)
            {
                int c = Put((int)w[0], (int)w[1], (int)w[2]);
                folk.Resting[c] = (int)w[4]; f.RestC = c; f.Ph = w[3];
                folk.Sit(f);
                string at = " for " + w[2] + " at " + w[0] + "," + w[1] + ", " + w[4] + " there";
                Assert.IsTrue(f.Rest, "sits" + at);
                Assert.AreEqual(w[5], f.X, 1e-9, "x" + at);
                Assert.AreEqual(w[6], f.Z, 1e-9, "z" + at);
                Assert.AreEqual(w[7], f.Rot, 1e-9, "rotation" + at);
                Assert.AreEqual(w[8], f.SitY, 1e-12, "height" + at);
                double lo = w[2] == 12 ? 8 : w[2] == 22 ? 6 : 5;
                Assert.That(f.Wait, Is.InRange(lo, lo + (w[2] == 12 ? 9 : w[2] == 22 ? 8 : 6)), "wait" + at);
                folk.EndRest(f);
                Assert.AreEqual((int)w[4] - 1, folk.Resting.TryGetValue(c, out int n) ? n : 0, "endRest frees one place" + at);
                Assert.IsFalse(f.Rest); Assert.AreEqual(-1, f.RestC); Assert.AreEqual(0, f.SitY);
                folk.Resting.Clear(); Put((int)w[0], (int)w[1], 0);
            }
            int g = Put(15, 12, 0);
            folk.Resting[g] = 1; f.RestC = g;
            folk.Sit(f);
            Assert.IsFalse(f.Rest, "the decoration has gone");
            Assert.AreEqual(-1, f.RestC);
            Assert.AreEqual(.3, f.Wait, 1e-12);
            Assert.IsFalse(folk.Resting.ContainsKey(g));
        }

        [Test]
        public void RoomForOneOrTwo()
        {
            var a = At(0, 20.5, 13.5); var b = At(1, 20.5, 13.5); var c = At(2, 20.5, 13.5); var d = At(3, 20.5, 13.5);
            Assert.AreEqual(0, folk.RestN());
            int well = Put(10, 15, Folk.T_WELL);
            Assert.AreEqual(1, folk.RestN());
            Assert.IsTrue(folk.SeekRest(a)); Assert.IsTrue(folk.SeekRest(b));
            Assert.IsFalse(folk.SeekRest(c), "two at a well");
            Assert.AreEqual(2, folk.Resting[well]);
            Assert.AreEqual(well, a.RestC); Assert.AreEqual("rest", a.Next); Assert.AreEqual("walk", a.State);
            int bench = Put(10, 13, Folk.T_BENCH);
            Assert.IsTrue(folk.SeekRest(c)); Assert.AreEqual(bench, c.RestC);
            Assert.IsFalse(folk.SeekRest(d), "one on a bench");
            Assert.AreEqual(2, folk.RestN());
            folk.Lifted = () => bench; land.ObjVersion++;
            Assert.AreEqual(1, folk.RestN(), "the one being moved is not counted");
        }

        [Test]
        public void OnlyWithinTenCells()
        {
            var f = At(0, 20.5, 13.5);
            Put(9, 14, Folk.T_BENCH);
            Assert.IsFalse(folk.SeekRest(f), "11 cells away");
            int near = Put(10, 15, Folk.T_SWING);
            Assert.IsTrue(folk.SeekRest(f));
            Assert.AreEqual(near, f.RestC);
        }

        [Test]
        public void TheyComeSitAndGetUp()
        {
            var f = At(0, 20.5, 13.5);
            int c = Put(14, 16, Folk.T_BENCH);
            Assert.IsTrue(folk.SeekRest(f));
            Assert.IsTrue(Run(() => f.Rest, 10), "it walks there and sits down");
            Assert.AreEqual(14.53, f.X, 1e-9);
            Assert.AreEqual(f.Ph > 3 ? 16.37 : 16.63, f.Z, 1e-9);
            folk.Update(.05, t += .05);
            Assert.AreEqual(land.StandY(f.X, f.Z) + .1, f.Y, 1e-9, "a little above the ground");
            Assert.AreEqual(1, folk.Resting[c]);
            folk.Lifted = () => c; land.ObjVersion++;   // no new rest when it gets up
            Assert.That(f.Wait, Is.InRange(7.8, 17.0));
            Assert.IsTrue(Run(() => !f.Rest, 17.5), "it gets up after 8..17 s");
            Assert.AreEqual(-1, f.RestC);
            Assert.AreEqual(0, f.SitY);
            Assert.IsFalse(folk.Resting.ContainsKey(c));
            folk.Update(.05, t += .05);
            Assert.AreEqual(land.StandY(f.X, f.Z), f.Y, .04, "back on the ground");
        }

        [Test]
        public void UnseatWhenMovedOrRemoved()
        {
            var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            var f = At(0, 14.5, 16.5);
            int c = Put(14, 16, Folk.T_BENCH);
            Assert.IsTrue(folk.SeekRest(f));
            Assert.IsTrue(f.Rest, "already there: it sits down at once");
            Assert.IsTrue(decor.Lift(c));
            Assert.AreEqual(0.0, f.Wait, 1e-12, "moving it makes the resident get up");
            decor.Drop(false);
            f.Wait = 5;
            Assert.IsTrue(decor.Remove(c));
            Assert.AreEqual(0.0, f.Wait, 1e-12, "so does removing it");
            folk.Update(.05, t += .05);
            Assert.IsFalse(f.Rest); Assert.AreEqual(-1, f.RestC);
            Assert.AreEqual(0, folk.Resting.Count);

            var g = At(1, 20.5, 13.5);
            int s = Put(15, 15, Folk.T_SWING);
            Assert.IsTrue(folk.SeekRest(g));
            Put(15, 15, 0);
            Assert.IsTrue(Run(() => g.State == "idle", 10));
            Assert.IsFalse(g.Rest, "the swing has gone before it came");
            Assert.AreEqual(-1, g.RestC);
            Assert.IsFalse(folk.Resting.ContainsKey(s));
        }

        [Test]
        public void WorkersAndCarriersDoNotRest()
        {
            Put(14, 16, Folk.T_BENCH); Put(10, 15, Folk.T_WELL);
            var f = At(0, 12.5, 16.5);
            f.Role = new Building { T = "lumber", I = 20, J = 13, Done = true, Prog = 1 };
            for (int k = 0; k < 60; k++) { folk.Wander(f); f.State = "idle"; }
            Assert.AreEqual(-1, f.RestC, "a worker keeps to its work");
            f.Role = null; f.CarryR = "wood";
            for (int k = 0; k < 60; k++) { folk.Wander(f); f.State = "idle"; }
            Assert.AreEqual(-1, f.RestC, "nor while carrying");
            f.CarryR = null;
            for (int k = 0; k < 60 && f.RestC < 0; k++) { folk.Wander(f); if (f.RestC < 0) f.State = "idle"; }
            Assert.That(f.RestC, Is.GreaterThanOrEqualTo(0), "a free one goes to rest now and then");
        }
    }
}
