// A look into a house (step U1187): the room is measured on the model, furnished, and whoever is at home moves about in it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RoomsTests
    {
        static readonly string[] MODELS = { "bld_house_v0", "bld_house_v1", "bld_house_forest_v0", "bld_house_snow_small_v0", "bld_snow_small", "bld_house_stone1_v2" };
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        // a wall as two triangles from corner to corner of a level line
        static void Wall(List<float> into, double x0, double z0, double x1, double z1, double high) { foreach (var (x, y, z) in new[] { (x0, 0d, z0), (x1, 0d, z1), (x1, high, z1), (x0, 0d, z0), (x1, high, z1), (x0, high, z0) }) { into.Add((float)x); into.Add((float)y); into.Add((float)z); } }
        static void Box(List<float> into, double u0, double u1, double w0, double w1, double high) { Wall(into, u0, w1, u1, w1, high); Wall(into, u1, w1, u1, w0, high); Wall(into, u1, w0, u0, w0, high); Wall(into, u0, w0, u0, w1, high); }

        [Test]
        public void TheWallsAreFoundBehindThePosts()
        {
            var w = new List<float>(); Box(w, -.60, .56, -.57, .37, 1.1); foreach (double u in new[] { -.5, .45 }) Box(w, u - .03, u + .03, .70, .76, 1); var p = Rooms.Measure(new OwnHouse("bld_none", w.ToArray(), null), "bld_none");
            Assert.AreEqual(-.60, p.U0, .003); Assert.AreEqual(.56, p.U1, .003); Assert.AreEqual(-.57, p.W0, .003); Assert.AreEqual(.37, p.W1, .003); Assert.AreEqual(-.02, p.Cu, .003); Assert.IsFalse(double.IsNaN(p.Door), "there is a door");
        }

        [Test]
        public void EveryRoomKeepsWithinItsWalls()
        {
            foreach (string model in MODELS)
            {
                var p = Rooms.Sample(model); Assert.Greater(p.A, .3, model); Assert.Greater(p.B, .3, model); double wide = p.A + Rooms.THICK, deep = p.B + Rooms.THICK; int all = 0;
                for (int k = 0; k < 4; k++) { Assert.GreaterOrEqual(p.Low(k), .07, model); Assert.LessOrEqual(p.Low(k), .135, model); } for (int k = 0; k < 4; k++) foreach (var h in p.Holes[k]) { Assert.Less(p.Low(k), h[2], model); double half = k < 2 ? p.B : p.A; Assert.Greater(h[0], -half, model); Assert.Less(h[1], half, model); Assert.Greater(h[2], .1, model); Assert.Less(h[3], Rooms.TALL, model); }
                foreach (var (name, make, most) in new (string, Action<Sculpt>, double)[] { ("floor", m => Herds.Roomfloor(m, p), .02), ("things", m => Herds.Roomthings(m, p), Rooms.TALL + .01), ("right", m => Herds.Roomwall(m, p, 0), Rooms.TALL + .01), ("left", m => Herds.Roomwall(m, p, 1), Rooms.TALL + .01), ("front", m => Herds.Roomwall(m, p, 2), Rooms.TALL + .01), ("back", m => Herds.Roomwall(m, p, 3), Rooms.TALL + .01) })
                {
                    make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, model + " " + name); all += tri.Count / 3; Assert.IsTrue(nor.TrueForAll(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), model + " " + name);
                    for (int k = 0; k < pos.Count; k += 3) { Assert.LessOrEqual(Math.Abs(pos[k]), wide + .015, $"{model} {name} to the side"); Assert.LessOrEqual(Math.Abs(pos[k + 2]), deep + .015, $"{model} {name} to the front"); Assert.GreaterOrEqual(pos[k + 1], -.03, $"{model} {name} below"); Assert.LessOrEqual(pos[k + 1], most, $"{model} {name} above"); }
                }
                Assert.Less(all, 50000, model);
            }
        }

        [Test]
        public void ThePostsOfThePorchGoAndTheBenchStays()
        {
            var p = Rooms.Sample("bld_house_v0"); var w = new List<float>(); Box(w, p.U0, p.U1, p.W0, p.W1, 1.1); int house = w.Count / 9; Box(w, .3, .36, p.W1 + .3, p.W1 + .36, 1); int post = w.Count / 9; Box(w, -.4, -.1, p.W1 + .2, p.W1 + .3, .25);
            var xyz = w.ToArray(); double c = Math.Cos(p.Turn), s = Math.Sin(p.Turn); for (int k = 0; k < xyz.Length; k += 3) { double u = xyz[k], v = xyz[k + 2]; xyz[k] = (float)(u * c + v * s); xyz[k + 2] = (float)(v * c - u * s); }      // in the model's own space it is turned
            var gone = Rooms.Posts(xyz, Enumerable.Range(0, xyz.Length / 3).ToArray(), p, .29); for (int t = 0; t < gone.Length; t++) Assert.AreEqual(t >= house && t < post, gone[t], "triangle " + t);
        }

        static HouseLife Home(string model, int grown, int kids, out List<object> here)
        {
            var life = new HouseLife(Rooms.Sample(model)); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < kids; k++) { var h = new Kids.Kid { K = k }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void NobodyWalksThroughTheTableOrTakesATakenPlace()
        {
            foreach (string model in MODELS)
            {
                var life = Home(model, 4, 2, out var here); var p = life.P; double t = (life.Spots[0].U + life.Spots[1].U) / 2, tw = life.Spots[0].W; var did = new HashSet<string>(); double step = 0;
                Assert.IsTrue(life.List.TrueForAll(o => o.Settled), "they are at home already");
                for (int n = 0; n < 30 * 420; n++)
                {
                    var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(6, life.List.Count);
                    foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w)); foreach (var o in life.List)
                    {
                        did.Add(o.Does); Assert.LessOrEqual(Math.Abs(o.U), p.A, model); Assert.LessOrEqual(Math.Abs(o.W), p.B, model); Assert.IsFalse(Math.Abs(o.U - t) < .17 && Math.Abs(o.W - tw) < .09, $"{model}: {o.Does} on the table at {o.U:0.00},{o.W:0.00}");
                        foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .05, model + ": " + o.Does + " and " + q.Does);
                    }
                }
                Assert.Less(step, .06, model + ": nobody leaps"); foreach (string s in new[] { "пьёт чай", "беседует за чаем", "готовит у печи", "смотрит в окно", "отдыхает на кровати", life.Cat != null && life.Cat.Rug ? "гладит кошку" : "играет на коврике" }) Assert.Contains(s, did.ToList(), model);
            }
        }

        [Test]
        public void WhoeverIsCalledAwayLeavesByTheDoor()
        {
            var life = Home("bld_house_v0", 3, 0, out var here); var f = here[1]; for (int n = 0; n < 60; n++) life.Update(1 / 30.0, here.Contains); here.Remove(f); double u = 0, w = 0; int took = 0;
            while (life.Of(f) is HouseLife.One o && took++ < 900) { u = o.U; w = o.W; life.Update(1 / 30.0, here.Contains); } Assert.Less(took, 30 * 9, "within a few seconds"); Assert.AreEqual(life.P.Door, u, .05); Assert.Greater(w, life.P.B - .15); Assert.AreEqual(2, life.List.Count);
            life.Enter((Folk.Person)f, null, 1, false); here.Add(f); Assert.AreEqual(life.P.Door, life.Of(f).U, 1e-9, "and comes in by it"); for (int n = 0; n < 300; n++) life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.Of(f).Settled); StringAssert.Contains(Folk.Name(1), life.Words());
        }

        // step U1188
        [Test]
        public void InTheEveningTheChildrenGoToSleepAndInTheMorningTheyGetUp()
        {
            for (int seed = 1; seed <= 12; seed++) foreach (string model in new[] { "bld_house_v0", "bld_house_forest_v0", "bld_house_snow_small_v0" })
            {
                var life = new HouseLife(Rooms.Sample(model), seed); var here = new List<object>(); for (int k = 0; k < 2; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } var kid = new Kids.Kid(); here.Add(kid); life.Enter(null, kid, 3, true); string at = model + " " + seed; var o = life.Of(kid);
                life.Night = true; for (int n = 0; n < 30 * 60; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(Figure.Stance.Lie, o.Stance, at); Assert.IsTrue(o.Settled, at); Assert.AreEqual("спит в кровати", o.Does, at); Assert.AreEqual(1, o.Tilt, 1e-9, at); Assert.AreEqual(1, life.Under("bed"), 1e-9); Assert.AreEqual(0, life.Under("stove"), 1e-9);
                double u = o.U, w = o.W; for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsTrue(o.Settled && o.U == u && o.W == w, at + ": it sleeps on"); foreach (var f in life.List) Assert.AreNotEqual("отдыхает на кровати", f.Does, at + ": nobody sits down on it"); } Assert.LessOrEqual(Math.Abs(u), life.P.A); Assert.LessOrEqual(Math.Abs(w), life.P.B);
                life.Night = false; for (int n = 0; n < 60; n++) life.Update(1 / 30.0, here.Contains); Assert.AreNotEqual(Figure.Stance.Lie, o.Stance, at + ": it is up"); Assert.AreEqual(0, o.Tilt, 1e-9); Assert.AreEqual(0, life.Under("bed"), 1e-9);
            }
        }

        [Test]
        public void MostHousesHaveACatThatWakesWhenItIsStroked()
        {
            int cats = 0, rugs = 0; var names = new HashSet<string>(); var p = Rooms.Sample("bld_house_v0"); for (int seed = 0; seed < 300; seed++)
            {
                var life = new HouseLife(p, 1187 + seed * 31); var c = life.Cat; if (c == null) continue; cats++; if (c.Rug) rugs++; names.Add(c.Name); double r = .105 * HouseLife.CATSIZE; Assert.LessOrEqual(Math.Abs(c.U) + (c.Rug ? 0 : r), p.A + .005); Assert.LessOrEqual(Math.Abs(c.W) + r, p.B); Assert.That(c.Coat, Is.InRange(0, Cats.N - 1));
                Assert.AreEqual(c.Rug, life.Spots.Exists(s => s.Place == "stove"), "where the cat lies nobody else does"); Assert.IsTrue(life.Spots.Exists(s => s.Place == "rug"));
            }
            Assert.That(cats, Is.InRange(220, 280)); Assert.That(rugs, Is.InRange(60, 140)); Assert.Greater(names.Count, 5);
            var home = new HouseLife(p, 1187 + 31); for (int s = 1; home.Cat == null; s++) home = new HouseLife(p, s); var cat = home.Cat; for (int n = 0; n < 60; n++) home.Update(1 / 30.0, q => true); Assert.Less(cat.Awake, .05); StringAssert.Contains("спит", home.Words()); home.Stroke();
            for (int n = 0; n < 60; n++) home.Update(1 / 30.0, q => true); Assert.Greater(cat.Awake, .9); Assert.AreEqual("мурлычет", cat.Does); for (int n = 0; n < 30 * 6; n++) home.Update(1 / 30.0, q => true); Assert.Less(cat.Awake, .1, "and falls asleep again");
        }

        [Test]
        public void TheHouseIsHeard()
        {
            var life = Home("bld_house_v0", 3, 0, out var here); int tones = 0, rustles = 0, cries = 0; double loud = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { tones++; loud = Math.Max(loud, v); }, Rustle = (f, to, d, v, q) => { rustles++; loud = Math.Max(loud, v); }, Say = (v, high, l) => { Assert.IsTrue(Throats.Has(v)); cries++; } };
            h.Update(.1, null); Assert.AreEqual(0, tones + rustles); for (int n = 0; n < 30 * 90; n++) { if (n % 900 == 0) life.Stroke(); life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } Assert.That(h.Crackles, Is.InRange(120, 500)); Assert.Greater(h.Spoons, 3); Assert.Greater(tones, 5); Assert.Less(loud, .03); Assert.AreEqual(life.Cat != null, cries > 5);
        }

        [Test]
        public void TheBlanketLiesOverTheChildAndOnItsBed()
        {
            foreach (string model in MODELS) foreach (bool bed in new[] { true, false })
            {
                var p = Rooms.Sample(model); if (p.Small && !bed) continue; Herds.Roomcover(Fresh(out var pos, out var nor, out var col, out var tri), p, bed); Assert.Less(tri.Count / 3, 2500); double top = -1; for (int k = 0; k < pos.Count; k += 3) { top = Math.Max(top, pos[k + 1]); Assert.LessOrEqual(Math.Abs(pos[k]), p.A, model); Assert.LessOrEqual(Math.Abs(pos[k + 2]), p.B + .002, model); }
                Assert.That(top, Is.InRange(.10, .16), model);
            }
        }

        [Test]
        public void WhoIsAtHomeDoesNotWanderOff()
        {
            var rig = new SceneRig(); var f = rig.folk.People[0]; f.State = "idle"; f.Path = null; rig.folk.Indoors = q => q == f; rig.folk.Wander(f); Assert.AreEqual("idle", f.State); Assert.AreEqual(1, f.Wait, 1e-9); var g = rig.folk.People[1]; g.State = "idle"; g.Path = null; for (int n = 0; n < 20 && g.State == "idle"; n++) rig.folk.Wander(g); Assert.AreEqual("walk", g.State);
        }

        [Test]
        public void ARoomIsLookedIntoFromAbove()
        {
            var at = new Company { Room = 2.4, Size = 1, Turn = .3 }; Assert.AreEqual(2.4, at.Dist, 1e-9); Assert.Greater(at.Pitch, .6); Assert.Greater(at.Lowest, .3); Assert.AreEqual(0, at.Low, 1e-9); Assert.AreEqual(.75, Math.Abs(Stroll.Wrap(at.From(0) - .3)), 1e-9);
        }
    }
}
