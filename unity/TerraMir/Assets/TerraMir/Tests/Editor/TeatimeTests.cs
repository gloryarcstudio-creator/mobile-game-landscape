using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1036: the ice cream cart, the tea table, the bell and the pinwheel (Core/Teatime), the cup of whoever drinks (Core/Handwork.Cup)
    public class TeatimeTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max();
            public IEnumerable<int> In(double x0, double x1, double y0, double y1, double z0, double z1) => Enumerable.Range(0, P.Count / 3).Where(k => P[k * 3] >= x0 && P[k * 3] <= x1 && P[k * 3 + 1] >= y0 && P[k * 3 + 1] <= y1 && P[k * 3 + 2] >= z0 && P[k * 3 + 2] <= z1);
            public double Top(double x0, double x1, double z0, double z1, double under = 9) => In(x0, x1, -9, under, z0, z1).Max(k => P[k * 3 + 1]);
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_75", 12500)] [TestCase("bare_75", 10500)] [TestCase("dec_72", 10500)] [TestCase("bare_72", 10000)] [TestCase("dec_70", 9500)] [TestCase("bare_70", 7500)] [TestCase("dec_46", 4000)]
        [TestCase("creamtop", 2200)] [TestCase("creamcone", 300)] [TestCase("creamscoop0", 400)] [TestCase("creamscoop1", 400)] [TestCase("creamscoop2", 400)] [TestCase("teacup", 420)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); Assert.AreEqual(0, s.Rest.Count, "nothing of the page's is left"); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(1, most));
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            if (type[3] != '_' && type[4] != '_') return; Assert.That(s.Low(1), Is.InRange(-.05, .01), "on the ground"); Assert.Less(Math.Max(s.High(0), -s.Low(0)), .55); Assert.Less(Math.Max(s.High(2), -s.Low(2)), .55);
        }

        // what is turned looks outwards: a row of the wrong order would show its inside
        [TestCase("rs_wnd_bell", -.20, -.05)] [TestCase("creamcone", -.02, .018)] [TestCase("creamscoop1", .03, .05)] [TestCase("teacup", .006, .024)]
        public void TurnedThingsLookOutwards(string type, double y0, double y1)
        {
            // a look from outside at the thing's axis, all round and at several heights: the first triangle it meets has its front there
            var s = Of(type); int seen = 0; for (int a = 0; a < 16; a++) for (int h = 0; h < 6; h++)
                {
                    double w = a * Math.PI / 8 + .11, y = y0 + (y1 - y0) * (h + .4) / 6, far = -9, front = 0; double[] u = { Math.Cos(w), 0, Math.Sin(w) }, side = { -u[2], 0, u[0] };
                    for (int t = 0; t < s.T.Count; t += 3)
                    {
                        double[] A = new double[3], B = new double[3], R = new double[3]; for (int e = 0; e < 3; e++) { int k = s.T[t + e] * 3; A[e] = s.P[k] * side[0] + s.P[k + 2] * side[2]; B[e] = s.P[k + 1] - y; R[e] = s.P[k] * u[0] + s.P[k + 2] * u[2]; }
                        double d = (B[1] - B[2]) * (A[0] - A[2]) + (A[2] - A[1]) * (B[0] - B[2]); if (Math.Abs(d) < 1e-12) continue; double f = ((B[1] - B[2]) * -A[2] + (A[2] - A[1]) * -B[2]) / d, g = ((B[2] - B[0]) * -A[2] + (A[0] - A[2]) * -B[2]) / d; if (f < 0 || g < 0 || f + g > 1) continue;
                        double r = f * R[0] + g * R[1] + (1 - f - g) * R[2]; if (r <= far) continue; far = r; front = 0; for (int e = 0; e < 3; e++) { int k = s.T[t + e] * 3; front += s.N[k] * u[0] + s.N[k + 2] * u[2]; }
                    }
                    if (far < 0) continue; seen++; Assert.Greater(front, 0, type + " at " + y);
                }
            Assert.Greater(seen, 80, "its outer skin");
        }

        [Test]
        public void TheCartUnderItsUmbrella()
        {
            var top = Of("creamtop"); Assert.That(Math.Max(top.High(0), top.High(2)), Is.InRange(.40, .44), "as wide as the page's"); Assert.That(top.Low(1), Is.InRange(-.23, Teatime.UMB_LOW)); Assert.Less(top.High(1), .05);
            var cart = Of("bare_75"); Assert.AreEqual(Teatime.UMB_Y, cart.High(1), .02, "the pole ends under the tip"); foreach (int k in cart.In(-1, 1, 1.0, 2, -1, 1)) Assert.Less(Math.Abs(cart.P[k * 3] - Teatime.UMB_X), .02);
            foreach (double x in Teatime.TUBS) { Assert.That(cart.Top(x - .02, x + .02, .02, .06, .60), Is.InRange(.515, .530), "ice cream in the tub"); Assert.Greater(Math.Abs(x - Teatime.UMB_X), .075, "beside the pole"); }
            var wheel = cart.In(-.07, .23, -.01, .29, .16, .20).ToList(); Assert.AreEqual(0, wheel.Min(k => cart.P[k * 3 + 1]), .001, "it stands on its wheels"); Assert.AreEqual(.28, wheel.Max(k => cart.P[k * 3 + 1]), .001); Assert.Less(cart.High(2), .22, "whoever buys stands at .44"); Assert.Greater(cart.Low(2), -.22, "whoever sells at -.36");
            // the flavours are those of the scoops in the hands
            double[] Mean(Shape s, IEnumerable<int> at) { var l = at.ToList(); return new[] { 0, 1, 2 }.Select(i => l.Average(k => s.C[k * 3 + i])).ToArray(); } for (int f = 0; f < 3; f++) { var a = Mean(cart, cart.In(Teatime.TUBS[f] - .03, Teatime.TUBS[f] + .03, .505, .54, .01, .07)); var ball = Of("creamscoop" + f); var b = Mean(ball, ball.In(-1, 1, .022, .045, -1, 1)); for (int i = 0; i < 3; i++) Assert.AreEqual(a[i], b[i], .08); }
        }

        [Test]
        public void WhatStandsOnTheTeaTable()
        {
            var table = Of("bare_72"); Assert.AreEqual(Teatime.CLOTH, Enumerable.Range(0, table.T.Count / 3).Max(t => Over(table, t, -.165, .010)), .001, "the cloth"); foreach (int s in new[] { -1, 1 })
            {
                double x = s * Teatime.CUP_X; Assert.That(table.Top(x - .02, x + .02, Teatime.CUP_Z - .02, Teatime.CUP_Z + .02) - Teatime.CLOTH, Is.InRange(.002, .0045), "a saucer and no cup: TableView draws it"); Assert.AreEqual(.165, table.Top(s * .32 - .03, s * .32 + .03, -.03, .03), .002, "a stool");
                // the hanging cloth leaves room for the legs of whoever sits there
                Assert.Greater(table.In(s > 0 ? .19 : -.25, s > 0 ? .25 : -.19, .05, .2745, -.16, .16).Min(k => table.P[k * 3 + 1]), .19);
            }
            Assert.That(table.High(1), Is.InRange(.52, .57), "the steam of Tables.UpdateTea comes out of the pot"); var whole = Of("dec_72"); Assert.Greater(whole.P.Count, table.P.Count); Assert.That(whole.Top(Teatime.CUP_X - .01, Teatime.CUP_X + .01, Teatime.CUP_Z - .01, Teatime.CUP_Z + .01) - Teatime.CLOTH, Is.InRange(.02, .035), "the catalogue shows the cups");
            // no gap under the pot: the crown of the samovar ends where its foot begins
            double neck = Teatime.CLOTH + .0016 + .2050; Assert.Greater(table.In(-.03, .03, neck - .001, neck + .002, -.08, -.02).Count(), 20);
        }

        [Test]
        public void TheCupGoesToTheMouthAndBack()
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; int c = Enumerable.Range(0, rig.land.N).First(q => rig.land.Heights[q] >= 2 && rig.land.Obj[q] == 0 && rig.land.Bld[q] == 0 && !rig.lands.Hidden(q)); rig.land.Obj[c] = Folk.T_SAMOVAR; rig.land.ObjVersion++;
            var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), rig.land, rig.lands, rig.sites) { Unseat = rig.folk.Unseat }; var hands = new Handwork(rig.land, decor); var two = new[] { rig.folk.People[0], rig.folk.People[1] };
            foreach (var f in two) { f.RestC = c; rig.folk.Sit(f); f.Y = rig.land.StandY(f.X, f.Z) + f.SitY; } Assert.AreEqual(1, two[0].Teas + two[1].Teas);
            foreach (var f in two)
            {
                bool own = f.Teas == 0; double s = own ? -1 : 1, last = -1; int up = 0, down = 0, sips = 0; Grips.At? before = null; for (double t = 0; t < 12.5; t += .02)
                {
                    double e = Handwork.Sip(t, f.Ph); f.RotX = Handwork.Leaning(t, f.Ph); Assert.That(e, Is.InRange(0.0, 1.0)); Assert.That(f.RotX, Is.InRange(-.1301, .0401)); if (last >= 0) Assert.Less(Math.Abs(e - last), .08, "no jump"); if (e > last && last == 0) sips++; last = e;
                    var q = Handwork.Cup(decor, f, t); Assert.IsTrue(hands.Find(f, t, out var right, out var left)); var hand = (own ? right : left).Value; var ear = q.Of(.034, .017, 0); Assert.AreEqual(ear.X, hand.X, .002, "the hand holds it by the ear"); Assert.AreEqual(ear.Y, hand.Y, .002); Assert.AreEqual(ear.Z, hand.Z, .002);
                    if (before is Grips.At b) Assert.Less(Math.Sqrt(Math.Pow(hand.X - b.X, 2) + Math.Pow(hand.Y - b.Y, 2) + Math.Pow(hand.Z - b.Z, 2)), .03, "the hand does not jump"); before = hand;
                    if (e == 1) { up++; var rim = q.Of(0, .029, 0); Assert.Less(Math.Abs(rim.X), .02, "before the mouth"); Assert.That(rim.Y, Is.InRange(.29, .33)); Assert.That(rim.Z, Is.InRange(.08, .12)); Assert.Less(rim.Z, q.Of(0, 0, 0).Z, "tipped to whoever drinks"); }
                    if (e == 0) { down++; Folk.Drawn(f, out double gx, out double gy, out double gz); decor.Local(c, s * Teatime.CUP_X, Teatime.CLOTH + .0032, Teatime.CUP_Z, out double x, out double y, out double z); var foot = q.Of(0, 0, 0); double k = Math.Cos(f.RotX), j = Math.Sin(f.RotX); Assert.AreEqual(y - gy, foot.Y * k - foot.Z * j, 1e-6, "on its saucer"); Assert.AreEqual(1, (q.Of(0, 1, 0).Y - foot.Y) * k - (q.Of(0, 1, 0).Z - foot.Z) * j, 1e-9, "upright"); }
                }
                Assert.Greater(up, 20); Assert.Greater(down, 300); Assert.AreEqual(2, sips, "once in 6.25 s");
            }
        }

        [Test]
        public void TheOldPagesDrinkersLeanAsTheyDid()
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 0; int c = Enumerable.Range(0, rig.land.N).First(q => rig.land.Heights[q] >= 2 && rig.land.Obj[q] == 0 && rig.land.Bld[q] == 0 && !rig.lands.Hidden(q)); rig.land.Obj[c] = Folk.T_SAMOVAR; rig.land.ObjVersion++; var f = rig.folk.People[0]; f.RestC = c; rig.folk.Sit(f); Assert.IsTrue(f.Tea);
            f.Wait = 9; rig.folk.Update(.01, 1.132); Assert.AreEqual(Tables.TeaLean(1.132, f.Ph), f.RotX, 1e-12); rig.land.ArtRevision = 455; f.Wait = 9; rig.folk.Update(.01, 3.3); Assert.AreEqual(Handwork.Leaning(3.3, f.Ph), f.RotX, 1e-12);
        }

        [Test]
        public void TheBellHangsClearUnderItsRoof()
        {
            var frame = Of("bare_70"); var bell = Of("rs_wnd_bell"); Assert.That(bell.High(0), Is.InRange(.105, .125)); Assert.Less(bell.High(0) + .05, .2400 - .0230, "between the posts"); double lip = WindDecor.BELL_UP + bell.In(-.12, .12, -.25, -.19, -.12, .12).Min(k => bell.P[k * 3 + 1]); Assert.Greater(lip, .45, "over the heads of children");
            Assert.That(WindDecor.BELL_UP + bell.Low(1), Is.InRange(.22, .30), "the end of its rope, within a hand's reach"); foreach (int k in bell.In(-1, 1, -.4, -.06, .15, .3)) Assert.AreEqual(.18, bell.P[k * 3 + 2], .02, "the rope before the roof's edge");
            // the eave is behind the rope, and the roof closes at the ridge
            Assert.Less(frame.In(-.2, .2, .70, .78, 0, 1).Max(k => frame.P[k * 3 + 2]), .18 - .004); Assert.AreEqual(.8650, frame.High(1), .012); foreach (double x in new[] { -.3, 0, .3 }) Assert.Greater(frame.Top(x - .03, x + .03, -.02, .02), .85);
            // the shingles lie over each other: a drop at any place of the slope meets one
            for (int k = 0; k < 40; k++) { double x = -.31 + .62 * k / 39, z = .02 + .13 * ((k * 7) % 10) / 9; Assert.IsTrue(Enumerable.Range(0, frame.T.Count / 3).Any(t => Over(frame, t, x, z) > .74), "a hole at " + x + ", " + z); }
        }
        // how high a triangle is over the place; -1: it is not over it
        static double Over(Shape s, int t, double x, double z)
        {
            double X(int e) => s.P[s.T[t * 3 + e] * 3]; double Y(int e) => s.P[s.T[t * 3 + e] * 3 + 1]; double Z(int e) => s.P[s.T[t * 3 + e] * 3 + 2]; double d = (Z(1) - Z(2)) * (X(0) - X(2)) + (X(2) - X(1)) * (Z(0) - Z(2)); if (Math.Abs(d) < 1e-9) return -1;
            double a = ((Z(1) - Z(2)) * (x - X(2)) + (X(2) - X(1)) * (z - Z(2))) / d, b = ((Z(2) - Z(0)) * (x - X(2)) + (X(0) - X(2)) * (z - Z(2))) / d; return a < 0 || b < 0 || a + b > 1 ? -1 : a * Y(0) + b * Y(1) + (1 - a - b) * Y(2);
        }

        [Test]
        public void ThePinwheelTurnsClearOfItsPole()
        {
            var p = new List<double>(); var old = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(b => b.Type == "rs_wnd_pin"); Assert.IsTrue(Trinkets.Strip("rs_wnd_pin", old.Pos, old.Col, new List<int>(), p, new List<double>(), new List<double>(), new List<int>())); var pole = Of("dec_46"); double thick = pole.In(-1, 1, .46, .63, -1, 1).Max(k => Math.Sqrt(Math.Pow(pole.P[k * 3], 2) + Math.Pow(pole.P[k * 3 + 2], 2)));
            var turned = new bool[24]; for (int k = 0; k < p.Count; k += 3)
            {
                double r = Math.Sqrt(p[k] * p[k] + p[k + 1] * p[k + 1]); Assert.Less(r, .20); if (r < .03) continue; Assert.Greater(p[k + 2] + .03, thick + .003, "before the pole"); if (r > .12) turned[(int)((Math.Atan2(p[k + 1], p[k]) + Math.PI) / (2 * Math.PI) * 23.99)] = true;
            }
            Assert.IsTrue(turned.All(x => x), "sheets all round"); Assert.Greater(pole.High(1), .67); Assert.Less(pole.High(1), .72);
        }

        [Test]
        public void TheSteamIsSoft() { Assert.That(Hazes.Of("Building puff"), Is.InRange(.4, .8)); Assert.AreEqual(0, Hazes.Of("Building piece_w")); }
    }
}
