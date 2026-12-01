// Checks the ring toss of step U78 against the prototype's updateRingToss and kidPose (golden values from the running
// prototype at 14,16): the two children at the line, the thrower swinging and the other cheering; turns of three rings,
// one ring in the air at a time, its colour and where it starts; a ring on a peg landing exactly on it and stacking, a
// miss beside it, on the board or off; the first ring on a peg told and in the chronicle; six rings out gathered up, the
// board cleared when no one plays; a ring's flight where the prototype draws it.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RingTossTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; RingToss rt;
        int toasts;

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
            rt = new RingToss(folk, lands);
            kids = new Kids(folk, land, lands, sites) { RingToss = rt };
            toasts = 0;
            rt.Toast += (msg, secs) => { toasts++; Assert.AreEqual(RingToss.HIT, msg); };
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void Play(Kids.Kid h, int c, int slot) { h.St = "play"; h.Play = c; h.Pk = RingToss.T_RINGTOSS; h.Slot = slot; h.Ph = 1.3; h.T0 = 10; }

        [Test]
        public void ThePlayers()
        {
            int c = Put(14, 16, RingToss.T_RINGTOSS);
            Assert.AreEqual(92, kids.PlayKind(c));
            var s = rt.BoardAt(c); s.Turn = 0; s.Ph = "throw"; s.T = .2; s.Cheer = 1;
            var a = kids.List[0]; var b = kids.List[1]; Play(a, c, 0); Play(b, c, 1);
            kids.Pose(a, 12.3, out double l, out double hp);
            Assert.AreEqual(14.08, a.X, 1e-9); Assert.AreEqual(16.62, a.Z, 1e-9); Assert.AreEqual(Math.PI / 2, a.Rot, 1e-9);
            Assert.AreEqual(.03, a.Tilt, 1e-12, "swinging to throw"); Assert.AreEqual(1.2000000476837158, l, 1e-9); Assert.AreEqual(0.0, hp, 1e-12);
            kids.Pose(b, 12.3, out l, out hp);
            Assert.AreEqual(14.08, b.X, 1e-9); Assert.AreEqual(16.38, b.Z, 1e-9); Assert.AreEqual(0.0, b.Tilt, 1e-12);
            Assert.AreEqual(0.06850433474351027, hp, 1e-9, "cheering");

            // the ring's flight on the board (decW58 at 14,16)
            var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            var r = new RingToss.Ring { Sx = -.12, Sz = -.34, Ex = .14, Ez = .2, U = .4, Hit = true, Peg = 2, H = .044, Rot = 1.1 };
            RingToss.Pose(r, out double x, out double y, out double z, out double pitch, out double yaw);
            decor.Pose(c, out double x0, out double y0, out double z0, out double rot);
            Assert.AreEqual(14.278911515872208, x0 + x * Math.Cos(rot) + z * Math.Sin(rot), 1e-6);
            Assert.AreEqual(1.641938132898165, y0 + y, 1e-6);
            Assert.AreEqual(16.475730736962245, z0 - x * Math.Sin(rot) + z * Math.Cos(rot), 1e-6);
            Assert.AreEqual(Math.Sin(.4 * 9 + 1.1) * .5, pitch, 1e-12); Assert.AreEqual(.4 * 12 + 1.1, yaw, 1e-12);
            r.U = 1; RingToss.Pose(r, out x, out y, out z, out pitch, out yaw);
            Assert.AreEqual(.14, x, 1e-12); Assert.AreEqual(.044, y, 1e-12); Assert.AreEqual(.2, z, 1e-12); Assert.AreEqual(0.0, pitch, 1e-12);
            r.Hit = false; RingToss.Pose(r, out x, out y, out z, out pitch, out yaw);
            Assert.AreEqual(.12, pitch, 1e-12, "a little tipped beside the peg");
        }

        [Test]
        public void TheGame()
        {
            int c = Put(14, 16, RingToss.T_RINGTOSS);
            var s = rt.BoardAt(c);
            Play(kids.List[1], c, 1);
            rt.Update(.05, kids);
            Assert.AreEqual(1, s.Turn, "the one there throws first");
            Play(kids.List[0], c, 0);
            s.Turn = 0; s.T = 0; s.Ph = "wait";

            int landed = 0, misses = 0, gathered = 0, firstHit = -1;
            for (int k = 0; k < 2400; k++)   // 120 s
            {
                int before = s.Rings.Count, turn = s.Turn, n = s.N;
                var flying = s.Rings.Where(q => q.U < 1).ToList();
                rt.Update(.05, kids);
                Assert.That(s.Rings.Count(q => q.U < 1), Is.LessThanOrEqualTo(1), "one ring in the air");
                Assert.That(s.Rings.Count, Is.LessThanOrEqualTo(6));
                if (s.Rings.Count == before + 1)
                {
                    var r = s.Rings[s.Rings.Count - 1];
                    Assert.AreEqual(turn == 1 ? .12 : -.12, r.Sx, 1e-12); Assert.AreEqual(-.34, r.Sz, 1e-12);
                    Assert.AreEqual((n + turn * 3) % 5, r.Col);
                    var peg = RingToss.RT_PEG[r.Peg];
                    if (r.Hit)
                    {
                        Assert.AreEqual(peg[0], r.Ex, 1e-12); Assert.AreEqual(peg[1], r.Ez, 1e-12);
                        Assert.AreEqual(.044 + .028 * s.Rings.Take(s.Rings.Count - 1).Count(q => q.Hit && q.Peg == r.Peg), r.H, 1e-12, "stacking on the peg");
                    }
                    else
                    {
                        Assert.That(Math.Abs(r.Ex - peg[0]), Is.LessThanOrEqualTo(.1)); Assert.AreEqual(.09, Math.Abs(r.Ez - peg[1]), 1e-12);
                        bool onB = Math.Abs(r.Ex) < .22 && r.Ez > .13 && r.Ez < .47;
                        Assert.AreEqual(onB ? .044 : .014, r.H, 1e-12);
                    }
                }
                foreach (var q in flying)
                    if (q.U >= 1)
                    {
                        landed++; if (!q.Hit) misses++;
                        if (q.Hit && firstHit < 0) { firstHit = landed; Assert.AreEqual(1.6, s.Cheer, 1e-12); Assert.IsTrue(folk.ChronKeys.Contains("ring1")); Assert.AreEqual(1, toasts); }
                        if (landed % 3 == 0) { Assert.AreEqual(1 - turn, s.Turn, "three each"); Assert.AreEqual(0, s.N); Assert.AreEqual("wait", s.Ph); }
                        if (landed % 6 == 0) { Assert.AreEqual(0, s.Rings.Count, "gathered up"); gathered++; }
                    }
            }
            Assert.That(landed, Is.GreaterThan(20)); Assert.AreEqual(landed, rt.Throws, 1.0);
            Assert.AreEqual(landed - misses, rt.Hits, 1.0);
            Assert.That(rt.Hits, Is.GreaterThan(0)); Assert.That(misses, Is.GreaterThan(0)); Assert.That(gathered, Is.GreaterThan(2));
            Assert.AreEqual(1, toasts, "told once (the rest only near the camera)");

            // no one at the line: the board is cleared
            kids.List[0].St = "home"; kids.List[1].St = "home";
            rt.Update(.05, kids);
            Assert.AreEqual(0, s.Rings.Count); Assert.AreEqual("wait", s.Ph); Assert.AreEqual(0, s.N); Assert.AreEqual(0.0, s.T, 1e-12);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/ringmesh").bytes);
            CollectionAssert.AreEqual(new[] { "ring0", "ring1", "ring2", "ring3", "ring4" }, list.Select(m => m.Type).ToArray());
            Assert.IsTrue(list.All(m => m.N == 420));
        }
    }
}
