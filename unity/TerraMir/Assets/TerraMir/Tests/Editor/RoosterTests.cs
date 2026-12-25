// Checks the rooster (step U46) against the running prototype: one a farm for the hens' farms, the crow's pose step by
// step as updateRooster102 draws it (head pitch from rotation.x / .6, the wing's rotation.z, the hop; a farm at 15,13,
// roCrowStart(0), then 60 steps of .05 s: the crow ends after the step at 2.75 s), the first crow's toast once, the dawn
// queue when the evening ends (the nearest first, after .4 s), the day's cool-down (40 s, then 60..120 s, or 10 s when
// the view is far), and its slower walk.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RoosterTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Hens hens; Roosters roos; List<string> said;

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
            var keys = new HashSet<string>();
            roos = new Roosters(hens) { ChronOnce = keys.Add };
            said = new List<string>();
            roos.Toast += m => said.Add(m);
        }

        Building Farm(int i, int j)
        {
            var b = new Building { T = "farm", I = i, J = j, Done = true, Prog = 1 };
            sites.List.Add(b); sites.IndexBuildings();
            return b;
        }

        [Test]
        public void OneAFarm()
        {
            Assert.AreEqual(4, Roosters.N);
            roos.Update(2.1, 0, 0, 0, 0, 30);
            Assert.IsTrue(roos.List.All(h => h.B == null));
            var a = Farm(15, 13); var b = Farm(8, 20);
            roos.Update(2.1, 1, 0, 0, 0, 30);
            Assert.AreEqual(a, roos.List[0].B); Assert.AreEqual(b, roos.List[1].B);
            Assert.IsNull(roos.List[2].B);
            Assert.IsTrue(roos.List[0].Ok && roos.List[1].Ok);
        }

        [Test]
        public void TheCrowStepByStep()
        {
            Farm(15, 13);
            roos.Update(2.1, 0, 0, 15, 20, 30);
            Assert.IsTrue(roos.CrowStart(0, 15, 20));
            Assert.IsFalse(roos.CrowStart(0, 15, 20), "one crow at a time");
            // the prototype's roMesh and roWingM matrices after steps 0, 6, ... 48 and 53: e, pitch, wing, hop
            double[][] want = {
                new[] { .05, -0.07142857296249398, .06, 0 },
                new[] { .35, -0.5127639300752713, 1.1386674492999664, 0.026852011680603027 },
                new[] { .65, -0.4628350490087648, 0.43512311623883065, 0.03368210792541504 },
                new[] { .95, -0.48322556780500886, 0.9814434236027515, 0.011138558387756348 },
                new[] { 1.25, -0.5353547938969401, .06, 0 },
                new[] { 1.55, -0.5205895968622853, .06, 0 },
                new[] { 1.85, -0.466867041012424, .06, 0 },
                new[] { 2.15, -0.47583498940325136, .06, 0 },
                new[] { 2.45, -0.2500000039079239, .06, 0 },
                new[] { 2.7, 0, .06, 0 } };
            int[] at = { 0, 6, 12, 18, 24, 30, 36, 42, 48, 53 };
            double t = 0; int got = 0, ended = -1;
            var h = roos.List[0];
            for (int k = 0; k < 60; k++)
            {
                t += .05; roos.Update(.05, t, 0, 15, 20, 30);
                if (roos.Crow != 0) { ended = k; break; }
                int q = System.Array.IndexOf(at, k);
                if (q < 0) continue;
                Assert.AreEqual(want[q][0], roos.CrowE, 1e-4, "e at step " + k);
                Assert.AreEqual(want[q][1], h.Pitch, 1e-5, "pitch at step " + k);
                Assert.AreEqual(want[q][2], h.Wing, 1e-5, "wing at step " + k);
                Assert.AreEqual(want[q][3], h.Hop, 1e-5, "hop at step " + k);
                got++;
            }
            Assert.AreEqual(10, got);
            Assert.AreEqual(54, ended, "the crow ends after the step at 2.75 s");
            CollectionAssert.AreEqual(new[] { Roosters.CROW_TOAST }, said, "said once, at .35 s");
            roos.CrowStart(0, 15, 20);
            for (int k = 0; k < 60; k++) { t += .05; roos.Update(.05, t, 0, 15, 20, 30); }
            Assert.AreEqual(1, said.Count, "only the first crow of a game is told");
            Assert.AreEqual(2, roos.CrowN);
        }

        [Test]
        public void AtDawnTheNearestCrowsFirst()
        {
            Farm(15, 13); Farm(8, 20);
            roos.Update(2.1, 0, .6, 8, 21, 30);
            Assert.AreEqual(0, roos.Queue.Count);
            roos.Update(.05, .05, .4, 8, 21, 30);
            Assert.AreEqual(0, roos.Queue.Count, "still evening");
            roos.Update(.05, .1, .34, 8, 21, 30);
            Assert.AreEqual(2, roos.Queue.Count, "the evening has ended: both roosters will crow");
            Assert.AreEqual(1, (int)roos.Queue[0][0], "the one at 8,20 is nearer the view");
            Assert.AreEqual(.4 - .05, roos.Queue[0][1], 1e-12);
            Assert.That(roos.Queue[1][1], Is.InRange(.4 + 1.7 - .05, .4 + 2.5 - .05));
            double t = .1;
            while (roos.Crow < 0 && t < 1) { t += .05; roos.Update(.05, t, .3, 8, 21, 30); }
            Assert.AreEqual(1, roos.Crow);
            Assert.AreEqual(.4, t - .05, .06, "about .4 s after the evening ended");
            Assert.AreEqual(1, roos.Queue.Count);
        }

        [Test]
        public void ByDayNowAndThen()
        {
            Farm(15, 13);
            double t = 0;
            roos.Update(2.1, t, 0, 15.5, 13.5, 30);
            Assert.AreEqual(40 - 2.1, roos.Cool, 1e-9);
            while (roos.Crow < 0 && t < 60) { t += .05; roos.Update(.05, t, 0, 15.5, 13.5, 30); }
            Assert.AreEqual(0, roos.Crow);
            Assert.AreEqual(40, t + 2.1, .06, "after 40 s");
            Assert.That(roos.Cool, Is.InRange(60.0, 120.0));
            var far = new Roosters(hens);
            far.Update(2.1, 0, 0, 15.5, 13.5, 60);
            for (int k = 0; k < 800; k++) far.Update(.05, k * .05, 0, 15.5, 13.5, 60);
            Assert.AreEqual(-1, far.Crow, "the camera is too far");
            Assert.That(far.Cool, Is.InRange(0.0, 10.0), "it tries again every 10 s");
            Assert.AreEqual(-1, far.Near(false, 15.5, 13.5, 60));
            Assert.AreEqual(0, far.Near(true, 15.5, 13.5, 60));
        }

        [Test]
        public void ItWalksSlowerThanTheHens()
        {
            Farm(15, 13);
            double t = 0, dt = .05;
            roos.Update(dt, t, 0, 0, 0, 60);
            var h = roos.List[0];
            double lx = h.X, lz = h.Z;
            bool walked = false;
            for (int s = 0; s < 1200; s++)
            {
                t += dt; roos.Update(dt, t, 0, 0, 0, 60);
                double step = System.Math.Sqrt((h.X - lx) * (h.X - lx) + (h.Z - lz) * (h.Z - lz));
                bool again = h.X == h.Tx && h.Z == h.Tz && step > Roosters.WALK * dt + 1e-9;
                if (!again) Assert.LessOrEqual(step, Roosters.WALK * dt + 1e-9);
                if (step > 0) walked = true;
                Assert.IsTrue(h.Hop >= 0 && h.Hop <= .018 + 1e-12);
                Assert.IsTrue(h.Pitch >= 0 && h.Pitch <= .5);
                lx = h.X; lz = h.Z;
            }
            Assert.IsTrue(walked);
            Assert.AreEqual(-1, roos.Crow, "with the view far away it does not crow");
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes);
            CollectionAssert.AreEqual(new[] { "hen", "rooster", "rooster_wing" }, list.Take(3).Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 660, 1008, 36 }, list.Take(3).Select(m => m.N).ToArray());
        }
    }
}
