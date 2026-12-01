// Checks the pastimes of step U51 against the running prototype: the picnic table's four places at 14,16 (sit, the fifth
// turned away, chronOnce pic1 with the second), the chopping block at 15,15 (the place, the axe's swing at points of the
// stroke as updateChops computes it, one stroke a turn, the stuck axe while no one chops), and the telescope at 17,12
// (the place behind it, looking up, sought only in the evening; its tube easing up and round step by step as
// updateTelescopes moves it in an evening of .6).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PastimeTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Pastimes pt; double eve;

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
            eve = 0;
            folk.Eve = () => eve;
            pt = new Pastimes(folk, lands);
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void ThePicnicTable()
        {
            int c = Put(14, 16, Folk.T_PICNIC);
            // seat, x, z, rotation.y from the prototype's sit(f)
            double[][] want = {
                new[] { 0, 14.84, 16.67, -1.5707963267948968 },
                new[] { 1, 14.84, 16.33, -1.5707963267948968 },
                new[] { 2, 14.16, 16.67, 1.5707963267948966 },
                new[] { 3, 14.16, 16.33, 1.5707963267948966 } };
            for (int q = 0; q < 4; q++)
            {
                var f = folk.People[q];
                SitAt(f, c);
                Assert.IsTrue(f.Rest, "sits " + q);
                Assert.AreEqual((int)want[q][0], f.Seat);
                Assert.AreEqual(want[q][1], f.X, 1e-9, "x " + q);
                Assert.AreEqual(want[q][2], f.Z, 1e-9, "z " + q);
                Assert.AreEqual(want[q][3], f.Rot, 1e-9, "rotation " + q);
                Assert.AreEqual(.13, f.SitY, 1e-12);
                Assert.That(f.Wait, Is.InRange(10.0, 19.0));
                Assert.AreEqual(q >= 1, folk.ChronKeys.Contains("pic1"), "tea together from the second on");
            }
            var e = folk.People[4];
            SitAt(e, c);
            Assert.IsFalse(e.Rest, "four places");
            Assert.AreEqual(.3, e.Wait, 1e-12);
            Assert.AreEqual(4, folk.Resting[c]);
            folk.EndRest(folk.People[0]);
            Assert.AreEqual(-1, folk.People[0].Seat);
            SitAt(e, c);
            Assert.AreEqual(0, e.Seat, "the place that came free");
        }

        [Test]
        public void TheChoppingBlock()
        {
            int c = Put(15, 15, Folk.T_CHOP);
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_CHOP));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Chop);
            Assert.AreEqual(15.19, f.X, 1e-9); Assert.AreEqual(15.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(10.0, 18.0));
            Assert.That(f.Ct, Is.InRange(0.0, 1.0));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // the prototype's swing at v = 0, .1, .3, .5, .549, .55, .6, .65, .66, .8, .99
            double[] v = { 0, .1, .3, .5, .549, .55, .6, .65, .66, .8, .99 };
            double[] sw = { 0.5, 0.31697971450037565, -0.6927873779113449, -1.5510894064613074, -1.5999791987978966, -1.6, -0.6454545454545468, 0.30909090909090864, 0.5, 0.5, 0.5 };
            for (int k = 0; k < v.Length; k++) Assert.AreEqual(sw[k], Pastimes.Swing(v[k]), 1e-12, "swing at " + v[k]);
            Assert.AreEqual(0.49187, Pastimes.Swing(Pastimes.ChopV(1.0, .3)), 1e-5, "the probe's axe at t 1, ct .3 (matrix element [5] .88145 = cos)");

            f.Ct = .3; f.Hit = 0;
            var hits = new List<int>();
            pt.Chopped += x => hits.Add(x);
            Assert.IsTrue(pt.Busy(c));
            for (int s = 0; s <= 1000; s++) pt.UpdateChops(s * .01);
            Assert.AreEqual(7, pt.ChopN, "w = .72 t + .3 passes k + .66 seven times by t 10");
            Assert.IsTrue(hits.All(x => x == c) && hits.Count == 7);
            Assert.IsTrue(folk.ChronKeys.Contains("chop1"));
            folk.EndRest(f);
            Assert.IsFalse(f.Chop);
            Assert.IsFalse(pt.Busy(c), "the axe is stuck in the block again");
            pt.UpdateChops(10.5);
            Assert.AreEqual(7, pt.ChopN);
        }

        [Test]
        public void TheTelescope()
        {
            int c = Put(17, 12, Folk.T_TELESCOPE);
            Assert.AreEqual(857, c);
            var f = folk.People[0]; f.X = 15.5; f.Z = 12.5; f.State = "idle";
            Assert.IsFalse(folk.SeekRest(f), "not by day");
            eve = .45;
            Assert.IsTrue(folk.SeekRest(f), "in the evening");
            Assert.AreEqual(c, f.RestC);
            folk.EndRest(f); f.State = "idle";

            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Tele);
            Assert.AreEqual(17.2, f.X, 1e-9); Assert.AreEqual(12.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12);
            Assert.That(f.Wait, Is.InRange(14.0, 22.0));
            folk.Update(.05, .05);
            Assert.AreEqual(.3, f.RotX, 1e-12, "looking up");
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            eve = .6;
            // step, tilt, turn from the prototype's updateTelescopes(.05, t) from t = 0
            double[][] want = {
                new[] { 0, -0.327, 0.012621717252562272 },
                new[] { 15, -0.5827915691246547, 0.11612891786863028 },
                new[] { 30, -0.6839038785915008, 0.12891309547791924 },
                new[] { 45, -0.7238727452773959, 0.10397101897112496 },
                new[] { 59, -0.7390128834936696, 0.06594164204401282 } };
            double t = 0; int got = 0;
            for (int k = 0; k < 60; k++)
            {
                t += .05; pt.UpdateTelescopes(.05, t, eve);
                var row = want.FirstOrDefault(r => (int)r[0] == k);
                if (row == null) continue;
                Assert.AreEqual(row[1], pt.TelA[c][0], 1e-9, "tilt at step " + k);
                Assert.AreEqual(row[2], pt.TelA[c][1], 1e-9, "turn at step " + k);
                got++;
            }
            Assert.AreEqual(5, got);
            Assert.IsTrue(folk.ChronKeys.Contains("tel1"));
            folk.EndRest(f);
            Assert.AreEqual(0.0, f.RotX, 1e-12);
            for (int k = 0; k < 200; k++) { t += .05; pt.UpdateTelescopes(.05, t, eve); }
            Assert.AreEqual(-.3, pt.TelA[c][0], 1e-4, "back down");
            Assert.AreEqual(0, pt.TelA[c][1], 1e-4);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/pastimemesh").bytes);
            CollectionAssert.AreEqual(new[] { "axe", "axe_stuck", "tube" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 72, 72, 432 }, list.Select(m => m.N).ToArray());
        }
    }
}
