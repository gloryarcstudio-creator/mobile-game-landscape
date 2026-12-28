using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1027: the residents at their crafts hold what they work with (Core/Handwork)
    public class HandworkTests
    {
        // file null: one of the models made in Core (step U1033)
        static BuildingMesh Part(string file, string type) => file == null ? Made(type) : BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + file).bytes).First(q => q.Type == type);
        static BuildingMesh Made(string type)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Ornaments.Strip(type, new float[0], new float[0], new List<int>(), p, n, c, t)); float[] All(List<double> from) => t.SelectMany(k => new[] { (float)from[k * 3], (float)from[k * 3 + 1], (float)from[k * 3 + 2] }).ToArray(); return new BuildingMesh { Type = type, Pos = All(p), Col = All(c) };
        }
        static double Reach(Grips.At p, bool right) { double x = p.X - (right ? -Grips.ARM_X : Grips.ARM_X), y = p.Y - Grips.ARM_Y; return Math.Sqrt(x * x + y * y + p.Z * p.Z); }
        // a point of the resident's space in the tool's
        static double[] In(Handwork.Held q, Grips.At p)
        {
            var o = q.Of(0, 0, 0); var r = new double[3]; for (int i = 0; i < 3; i++) { var e = q.Of(i == 0 ? 1 : 0, i == 1 ? 1 : 0, i == 2 ? 1 : 0); r[i] = ((e.X - o.X) * (p.X - o.X) + (e.Y - o.Y) * (p.Y - o.Y) + (e.Z - o.Z) * (p.Z - o.Z)) / (q.K * q.K); } return r;
        }
        // how far the point is from the nearest part of the tool, by the parts' boxes
        static double Off(BuildingMesh tool, double[] p) => Sculpt.Split(tool.Pos, tool.Col).Min(s => { double d = 0; for (int i = 0; i < 3; i++) { double o = Math.Max(0, Math.Max(s.Lo[i] - p[i], p[i] - s.Hi[i])); d += o * o; } return Math.Sqrt(d); });

        static Folk.Person Someone(Action<Folk.Person> what) { var f = new Folk.Person { Rest = true, RestC = 0, Ph = 1.3, Ct = .2 }; what(f); return f; }

        static IEnumerable<TestCaseData> Tools()
        {
            TestCaseData One(string name, string file, string type, int hands, Action<Folk.Person> what, Func<Folk.Person, double, Handwork.Held> at) => new TestCaseData(file, type, hands, what, at).SetName("In the hands: " + name);
            yield return One("hammer", "smithmesh", "hammer", 1, f => f.Smith = true, Handwork.Hammer);
            yield return One("blade on the stone", null, "chopaxe", 2, f => f.Grind = f.GrOn = true, (f, t) => Handwork.Blade(f));
            yield return One("blade looked at", null, "chopaxe", 2, f => f.Grind = true, (f, t) => Handwork.Blade(f));
            yield return One("axe", "pastimemesh", "axe", 2, f => f.Chop = true, Handwork.Axe);
            yield return One("the new axe", null, "chopaxe", 2, f => f.Chop = true, Handwork.Axe);
            yield return One("brush", "studiomesh", "brush", 1, f => f.Paint = true, Handwork.Brush);
            yield return One("can", "studiomesh", "can", 1, f => f.Gh = true, Handwork.Can);
            yield return One("watering can", "barrelmesh", "wcan", 1, f => f.Water = true, (f, t) => Handwork.WateringCan(f));
            yield return One("pouring", "barrelmesh", "wcan", 1, f => f.Water = f.Pour = true, (f, t) => Handwork.WateringCan(f));
            yield return One("peel", "ovenmesh", "peel", 2, f => f.Oven = true, Handwork.Peel);
            yield return One("cone", "creammesh", "cone", 1, f => f.Cone = true, Handwork.Cone);
            yield return One("rod", "fishmesh", "rod", 2, f => f.Fishing = true, (f, t) => Handwork.Rod);
            yield return One("balalaika", "stagemesh", "bal", 2, f => f.Bal = true, (f, t) => Handwork.Balalaika(t));
            yield return One("book", "storymesh", "book", 2, f => f.Story = true, (f, t) => Handwork.Book);
            yield return One("accordion", "firemesh", "accordion", 2, f => f.Acc = true, Handwork.Accordion);
        }

        [TestCaseSource(nameof(Tools))]
        public void TheHandsAreOnTheTool(string file, string type, int hands, Action<Folk.Person> what, Func<Folk.Person, double, Handwork.Held> at)
        {
            var tool = Part(file, type); var f = Someone(what); var work = new Handwork(null, null);
            for (double t = 0; t < 14; t += .11)
            {
                Assert.IsTrue(work.Find(f, t, out var right, out var left)); Assert.IsTrue(right.HasValue, "the right hand"); if (hands == 2) Assert.IsTrue(left.HasValue, "the left hand"); var q = at(f, t);
                foreach (var (p, r) in new[] { (right, true), (left, false) })
                {
                    if (!p.HasValue || !r && hands == 1) continue; Assert.LessOrEqual(Reach(p.Value, r), Handwork.FAR + 1e-9, "as far as an arm goes"); Assert.LessOrEqual(Off(tool, In(q, p.Value)), .026, (r ? "right" : "left") + " at " + t);
                    Assert.Greater(Math.Sqrt(p.Value.X * p.Value.X + p.Value.Z * p.Value.Z), .055, "not in the body"); if (hands == 1) Assert.Less(p.Value.X, 0, "on the right side");
                }
            }
        }

        [Test]
        public void TheOtherHandAndTheBow()
        {
            var work = new Handwork(null, null); var smith = Someone(f => f.Smith = true); work.Find(smith, 1, out _, out var tongs); Assert.Greater(tongs.Value.X, .03, "the tongs in the left hand"); var jaws = Handwork.Tongs.Of(0, 0, .2);
            Assert.Less(Math.Abs(jaws.X), .02); Assert.AreEqual(.3, jaws.Z, .02, "at the horseshoe"); Assert.That(jaws.Y, Is.InRange(.300, .335));
            var painter = Someone(f => f.Paint = true); work.Find(painter, 1, out _, out var palette); Assert.LessOrEqual(Off(Part("studiomesh", "palette"), In(Handwork.Palette, palette.Value)), .02);
            var bow = Part("archerymesh", "bow"); var archer = Someone(f => { f.Arch = true; f.Aw = f.AN = true; }); for (double d = 0; d <= .1201; d += .02)
            {
                archer.Ad = d; work.Find(archer, 0, out var right, out var left); Assert.LessOrEqual(Off(bow, In(Handwork.Bow(archer), left.Value)), .02, "the bow in the left hand"); var s = In(Handwork.Bow(archer), right.Value); Assert.AreEqual(.0536 - d, s[2], 1e-9, "the string in the right one"); Assert.Less(Reach(right.Value, true), .2);
            }
            archer.Aw = archer.AN = false; work.Find(archer, 0, out var free, out var low); Assert.IsFalse(free.HasValue); Assert.Less(low.Value.Y, .2, "lowered"); Assert.LessOrEqual(Off(bow, In(Handwork.Bow(archer), low.Value)), .02);
            for (double g = 0; g <= 1; g += .1) { var hand = Handwork.Bat(g).Of(.120, 0, 0); Assert.Less(Reach(hand, true), .16); Assert.AreEqual(-.110 - .040 * g, hand.X, 1e-9); } Assert.Greater(Handwork.Bat(0).Of(-.135, 0, 0).Z, .2, "before them"); Assert.Greater(Handwork.Bat(1).Of(-.135, 0, 0).Y, .45, "over the shoulder");
        }

        [Test]
        public void TheBlowsLandWhereTheyShould()
        {
            var smith = Someone(f => f.Smith = true); double low = 9, high = 0; for (double t = 0; t < 4; t += .01) { var h = Handwork.Hammer(smith, t).Of(0, 0, .2); if (h.Y < low) { low = h.Y; Assert.That(h.Z, Is.InRange(.2, .33)); Assert.Less(Math.Abs(h.X), .06); } high = Math.Max(high, h.Y); }
            Assert.That(low, Is.InRange(.318, .350), "on the horseshoe"); Assert.Greater(high, .48);
            var chop = Someone(f => f.Chop = true); low = 9; high = 0; for (double t = 0; t < 4; t += .01)
            {
                var q = Handwork.Axe(chop, t); var edge = q.Of(0, .058, .3); if (edge.Y < low) { low = edge.Y; Assert.That(edge.Z, Is.InRange(.2, .44), "on the block"); } high = Math.Max(high, edge.Y);
                for (double z = 0; z <= .33; z += .03) { var p = q.Of(0, 0, z); Assert.Greater(Math.Sqrt(p.X * p.X + (p.Y - .42) * (p.Y - .42) + p.Z * p.Z), .068, "not through the head"); }
            }
            Assert.That(low, Is.InRange(.14, .175), "in the wood: the block is .166 high"); Assert.Greater(high, .55);
        }

        static List<double[]> Fitted(string type) { var b = Part("decormesh", type); var o = new List<double[]>(); for (int k = 0; k < b.Pos.Length; k += 3) { double x = b.Pos[k], y = b.Pos[k + 1], z = b.Pos[k + 2]; Handwork.Fit(type, ref x, ref y, ref z); o.Add(new[] { x, y, z }); } return o; }

        [Test]
        public void WhatTheyWorkAtIsWithinReach()
        {
            foreach (var type in new[] { "bare_74", "dec_74" })
            {
                var bench = Fitted(type); Assert.GreaterOrEqual(bench.Min(p => p[1]), -.036); var board = bench.Where(p => Math.Abs(p[0] + .270) < .001 && p[1] > .2).ToList(); Assert.IsNotEmpty(board); Assert.AreEqual(Handwork.BENCH, board.Max(p => p[1]), .0006, "the plane runs on the board"); Assert.AreEqual(Handwork.PLANE_Z, (board.Min(p => p[2]) + board.Max(p => p[2])) / 2, .002);
                Assert.Less(bench.Where(p => Math.Abs(p[0]) < .24 && p[1] > .021 && p[1] < .16).Max(p => p[1]), .169, "what lies on the shelf is under the top");
            }
            Assert.AreEqual(-.245, Fitted("bare_59").Where(p => Math.Abs(p[0]) < .08 && p[2] < -.08).Min(p => p[2]), .002, "the potter's stool"); Assert.AreEqual(.32, Fitted("bare_79").Where(p => Math.Abs(p[0]) < .21 && p[2] > .15).Max(p => p[2]), .002, "the weaver's stool");
            Assert.IsFalse(Handwork.Fits("dec_12")); Assert.IsFalse(Handwork.Fits("house")); Assert.IsTrue(Handwork.Fits("bare_84"));
        }

        [Test]
        public void TheTableUnderTheBasketAndTheTongs()
        {
            foreach (var type in new[] { "bare_84", "dec_84" })
            {
                var b = Part("decormesh", type); var rest = new List<int>(); List<double> p = new List<double>(), n = new List<double>(), c = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Ornaments.Strip(type, b.Pos, b.Col, rest, p, n, c, tri)); Assert.AreEqual(b.Pos.Length / 3 - 36, rest.Count, "only the board goes");
                double top = -9, far = 0; for (int k = 0; k < p.Count; k += 3) { top = Math.Max(top, p[k + 1]); far = Math.Max(far, Math.Sqrt(p[k] * p[k] + p[k + 2] * p[k + 2])); } Assert.AreEqual(Handwork.STAND + .02, top, .001); Assert.That(far, Is.InRange(.11, .135)); Assert.Less(tri.Count / 3, 500);
            }
            var pos = new List<double>(); var tr = new List<int>(); Assert.IsTrue(Ornaments.Strip("tongs", new float[0], new float[0], new List<int>(), pos, new List<double>(), new List<double>(), tr)); double z0 = 9, z1 = -9; for (int k = 2; k < pos.Count; k += 3) { z0 = Math.Min(z0, pos[k]); z1 = Math.Max(z1, pos[k]); } Assert.That(z0, Is.InRange(-.035, -.015)); Assert.That(z1, Is.InRange(.2, .22));
        }

        // at the things that stand there: they sit down, and the hands come to what is worked at
        [TestCase(Folk.T_BENCHWORK, 2)] [TestCase(Folk.T_POTTER, 2)] [TestCase(Folk.T_SPIN, 2)] [TestCase(Folk.T_LOOM, 2)] [TestCase(Folk.T_BASKET, 2)] [TestCase(Folk.T_SWEEP, 2)] [TestCase(Folk.T_TELESCOPE, 2)] [TestCase(Folk.T_SAMOVAR, 2)] [TestCase(Folk.T_CHECKERS, 2)]
        public void TheHandsReachTheWork(int kind, int hands)
        {
            var rig = new SceneRig(); var land = rig.land; land.ArtRevision = 455; var folk = rig.folk; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, rig.lands, rig.sites) { Unseat = folk.Unseat };
            var bench = new Workbench(folk, land, rig.lands, decor); var weave = new Weaving(folk, rig.lands); var crafts = new Crafts(folk, rig.lands); var well = new Sweep(folk, land, rig.lands, decor); var times = new Pastimes(folk, rig.lands);
            var work = new Handwork(land, decor) { Bench = bench, Weaving = weave, Crafts = crafts, Well = well, Pastimes = times }; int c = land.Idx(14, 16); land.Obj[c] = (byte)kind; land.ObjVersion++; folk.Eve = () => kind == Folk.T_TELESCOPE ? .8 : .1;
            var f = folk.People[0]; folk.Resting[c] = 1; f.RestC = c; folk.Sit(f); Assert.IsTrue(f.Rest, "sits down"); double longest = 0; f.Wait = 60;
            for (int k = 0; k < 160; k++)
            {
                if (f.Wb) bench.WbFolk(f, .05); if (f.Loom) weave.LoomFolk(f, .05); if (f.Bask) weave.BaskFolk(f, .05); if (f.Shd) well.ShdFolk(f, .05); if (f.Tele) f.RotX = .3; f.Y = land.StandY(f.X, f.Z) + f.SitY;
                Assert.IsTrue(work.Find(f, k * .05, out var right, out var left)); Assert.IsTrue(right.HasValue && left.HasValue); double a = Reach(right.Value, true), b = Reach(left.Value, false); longest = Math.Max(longest, Math.Max(a, b)); Assert.Greater(right.Value.Z, .02, "before them"); Assert.Greater(left.Value.Z, .02);
            }
            Assert.LessOrEqual(longest, Handwork.FAR + 1e-9); if (kind != Folk.T_LOOM && kind != Folk.T_BASKET && kind != Folk.T_SWEEP) Assert.Less(longest, .275, "without stretching");
        }

        [Test]
        public void BeforeTheNewArtNothingChanges()
        {
            var rig = new SceneRig(); var land = rig.land; var folk = rig.folk; Assert.IsFalse(Handwork.On(land)); int c = land.Idx(14, 16); land.Obj[c] = (byte)Folk.T_BENCHWORK; land.ObjVersion++; var f = folk.People[0]; folk.Resting[c] = 1; f.RestC = c; folk.Sit(f); double x = f.X, z = f.Z; double was = Math.Sqrt((x - 14.5) * (x - 14.5) + (z - 16.5) * (z - 16.5));
            Assert.AreEqual(.34, was, 1e-9); folk.EndRest(f); land.ArtRevision = 455; Assert.IsTrue(Handwork.On(land)); folk.Resting[c] = 1; f.RestC = c; folk.Sit(f); Assert.AreEqual(.22, Math.Sqrt((f.X - 14.5) * (f.X - 14.5) + (f.Z - 16.5) * (f.Z - 16.5)), 1e-9, "nearer to the bench");
        }
    }
}
