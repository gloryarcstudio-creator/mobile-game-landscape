// Checks resting (step U48) against the prototype's seekRest, sit, endRest and unseat: the places on a bench (by the
// resident's phase), at a well and a fountain (the second one on the other side) and on a swing as the prototype's
// sit(f) puts them (cells around the hall at 12,13); room for one on a bench or a swing and two at a well or a fountain;
// only within 10 cells each way; the walk there, the sitting height and getting up; unseat when a decoration is
// moved or removed, and one gone before the resident comes; workers do not rest. Step U49: the hammock (lying across it,
// not in the evening) and the rocking chair (one at a time; its tilt and the resident's place step by step as the
// prototype's updateRockers and rockFolk give them, a chair at 15,15 from t = 0 in steps of .05 s, and settling empty).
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

        [Test]
        public void TheRockingChair()
        {
            var f = folk.People[0];
            int c = Put(15, 15, Folk.T_ROCKER);
            Assert.AreEqual(1, folk.RestN());
            CollectionAssert.AreEqual(new[] { c }, folk.RockCells());
            folk.Resting[c] = 1; f.RestC = c;
            folk.Sit(f);
            Assert.IsTrue(f.Rest && f.Rock);
            Assert.AreEqual(15.5, f.X, 1e-12); Assert.AreEqual(15.5, f.Z, 1e-12);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.AreEqual(.23, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(12.0, 24.0));
            Assert.IsTrue(folk.ChronKeys.Contains("rock1"));
            // step, the chair's tilt (= rotation.x), x, z and sitY from the prototype's updateRockers and rockFolk
            double[][] want = {
                new[] { 0, -0.022236976461136232, 15.464448630973315, 15.5, 0.23008653098060938 },
                new[] { 8, -0.011277504167776998, 15.467182591431321, 15.5, 0.2300222566316559 },
                new[] { 16, 0.06734669843751397, 15.486891958110533, 15.5, 0.23079342615813378 },
                new[] { 24, 0.1196229406515111, 15.500048851636082, 15.5, 0.23250120364059318 },
                new[] { 32, 0.11889256920562903, 15.499864948811826, 15.5, 0.23247078999302895 },
                new[] { 39, 0.07424712567244893, 15.488627383617342, 15.5, 0.23096426814865212 } };
            double tt = 0; int got = 0;
            for (int k = 0; k < 40; k++)
            {
                tt += .05; folk.UpdateRockers(.05, tt); folk.RockFolk(f);
                var row = want.FirstOrDefault(r => (int)r[0] == k);
                if (row == null) continue;
                string at = " at step " + k;
                Assert.AreEqual(row[1], folk.RockA[c], 1e-9, "tilt" + at);
                Assert.AreEqual(row[1], f.RotX, 1e-9, "leaning" + at);
                Assert.AreEqual(row[2], f.X, 1e-9, "x" + at);
                Assert.AreEqual(row[3], f.Z, 1e-9, "z" + at);
                Assert.AreEqual(row[4], f.SitY, 1e-9, "height" + at);
                got++;
            }
            Assert.AreEqual(6, got);
            folk.EndRest(f);
            Assert.IsFalse(f.Rock); Assert.AreEqual(0.0, f.RotX, 1e-12);
            for (int k = 0; k < 20; k++) { tt += .05; folk.UpdateRockers(.05, tt); }
            Assert.AreEqual(0.015614004502437984, folk.RockA[c], 1e-9, "an empty one settles");

            var g = folk.People[1];
            f.Rest = true; f.RestC = c; folk.Resting[c] = 2; g.RestC = c;
            folk.Sit(g);
            Assert.IsFalse(g.Rest, "one at a time");
            Assert.AreEqual(-1, g.RestC);
            Assert.AreEqual(.3, g.Wait, 1e-12);
            Assert.AreEqual(1, folk.Resting[c]);
        }

        [Test]
        public void TheHammock()
        {
            double eve = 0;
            folk.Eve = () => eve;
            var e = folk.People[2];
            int h = Put(14, 16, Folk.T_HAMMOCK);
            folk.Resting[h] = 1; e.RestC = h;
            folk.Sit(e);
            Assert.IsTrue(e.Rest && e.Ham);
            Assert.AreEqual(14.5, e.X, 1e-9); Assert.AreEqual(16.3, e.Z, 1e-9);
            Assert.AreEqual(System.Math.PI, e.Rot, 1e-9);
            Assert.AreEqual(-1.4507963267948965, e.RotX, 1e-12);
            Assert.AreEqual(.36, e.SitY, 1e-12);
            Assert.That(e.Wait, Is.InRange(14.0, 26.0));
            Assert.IsTrue(folk.ChronKeys.Contains("ham1"));
            folk.Update(.05, t += .05);
            Assert.AreEqual(land.StandY(e.X, e.Z) + .36, e.Y, 1e-9, "lying up in the hammock");
            folk.EndRest(e);
            Assert.IsFalse(e.Ham); Assert.AreEqual(0.0, e.RotX, 1e-12);

            eve = .8;
            var f = At(0, 12.5, 16.5);
            Assert.IsFalse(folk.SeekRest(f), "the hammock is not for the evening");
            folk.Resting[h] = 1; f.RestC = h;
            folk.Sit(f);
            Assert.IsFalse(f.Rest, "the evening came on the way");
            Assert.AreEqual(.3, f.Wait, 1e-12);
            Assert.IsFalse(folk.Resting.ContainsKey(h));
            eve = .7;
            Assert.IsTrue(folk.SeekRest(f));
            Assert.AreEqual(h, f.RestC);
            Assert.IsFalse(folk.SeekRest(At(1, 12.5, 16.5)), "one in a hammock");
        }
    }
}
