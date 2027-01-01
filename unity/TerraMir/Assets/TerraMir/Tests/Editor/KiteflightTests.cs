using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1239: the player's own kite (Core/Kitecraft, Core/Kiteflight)
    public class KiteflightTests
    {
        SceneRig rig; Kids kids; Kiteflight kite; Wind wind; double t, eve; List<(int k, bool first)> did;
        [SetUp]
        public void Settlement()
        {
            rig = new SceneRig(new[] { 16, 20 }, new[] { 12, 20 }); rig.folk.Sites = rig.sites; t = 0; eve = 0; wind = new Wind { A = 1 }; kids = new Kids(rig.folk, rig.land, rig.lands, rig.sites) { Eve = () => eve, RainNow = () => false, Rain = over => false, Wind = wind }; kite = new Kiteflight(rig.land, rig.lands, rig.sites, rig.folk, kids, wind); rig.Wire(kite, 7); kite.Eve = () => eve; did = new List<(int, bool)>(); kite.Did = (k, first) => did.Add((k, first));
        }
        void Frame(double dt = .033) { t += dt; rig.folk.Update(dt, t); kids.Update(dt, t); kite.Update(dt, t); }
        void Play(double seconds, Action<double> each = null) { for (double s = 0; s < seconds; s += .033) { each?.Invoke(s); Frame(); } }
        void To(double side, double steep) { double a = kite.Face + side; kite.Steer(new[] { Math.Sin(a) * Math.Cos(steep), Math.Sin(steep), Math.Cos(a) * Math.Cos(steep) }); }
        void Launch() { Play(20); Assert.NotNull(kite.Whom(), "a child"); Assert.IsTrue(kite.Begin(null)); Play(Kiteflight.RISES + 1); Assert.IsTrue(kite.Up); }

        [Test]
        public void TheSailIsPaintedAndKept()
        {
            Assert.AreEqual(8, Kitecraft.DYES.Length); foreach (string junk in new[] { null, "", "9,1", "1,6", "-1,0", "a,b", "1" }) Assert.AreEqual("1,2", Kitecraft.Read(junk).Saved); Assert.AreEqual("7,5", Kitecraft.Read("7,5").Saved); var all = new HashSet<string>(); const int W = 32, H = 40;
            for (int m = 0; m < Kitecraft.MOTIFS.Length; m++)
            {
                var p = Kitecraft.Picture(3, m, W, H, true); Assert.AreEqual(W * H * 4, p.Length); Assert.IsTrue(all.Add(Convert.ToBase64String(p))); Assert.AreEqual(0, p[3], "beside the sail there is nothing"); int mid = (26 * W + 16) * 4; Assert.AreEqual(255, p[mid + 3]); var q = Kitecraft.Picture(3, m, W, H, false); for (int k = 3; k < q.Length; k += 4) Assert.AreEqual(0, q[k]);
            }
            var pos = new List<double>(); var nor = new List<double>(); var uv = new List<double>(); var tri = new List<int>(); Kitecraft.Sail(pos, nor, uv, tri); Assert.AreEqual(pos.Count / 3, uv.Count / 2); foreach (double u in uv) Assert.That(u, Is.InRange(-1e-9, 1 + 1e-9)); int front = 0, back = 0;
            for (int k = 0; k < tri.Count; k += 3) { double[] P(int n) => new[] { pos[tri[k + n] * 3], pos[tri[k + n] * 3 + 1] }; double[] a = P(0), b = P(1), c = P(2); double s = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]); if (Math.Abs(s) < 1e-9) continue; if (s > 0) front++; else back++; Assert.AreEqual(s > 0, nor[tri[k] * 3 + 2] > 0, "each side looks to its own"); } Assert.AreEqual(front, back);
        }

        [Test]
        public void WhatItHasDoneIsKept()
        {
            var b = new Kitebook(); Assert.AreEqual(0, b.Next()); Assert.IsTrue(b.Note(0)); Assert.IsFalse(b.Note(0)); Assert.IsTrue(b.Note(Kitebook.EVENING)); b.Rose(21.34); b.Rose(5); var c = Kitebook.Read(b.Saved); Assert.AreEqual(b.Bits, c.Bits); Assert.AreEqual(2, c.Count); Assert.AreEqual(1, c.Next()); Assert.AreEqual(21.3, c.Best, 1e-9);
            foreach (string junk in new[] { null, "", "x", "1", "a,2", "3,-4" }) { var d = Kitebook.Read(junk); Assert.AreEqual(0, d.Bits); Assert.AreEqual(0, d.Best); } Assert.AreEqual(8, Kitebook.Read("65535,3").Count); Assert.AreEqual(-1, Kitebook.Read("255,3").Next()); foreach (var q in Kitebook.TRICKS) { Assert.Less(q.How.Length + q.Name.Length, 75); Assert.IsTrue(q.Done.EndsWith("!")); }
        }

        [Test]
        public void AChildGoesToAnOpenMeadow()
        {
            Assert.IsFalse(kite.On); Assert.AreEqual(0, kite.Metres); Launch(); var h = kite.Flier; var land = rig.land; Assert.AreEqual(Kids.GUEST, h.St); Assert.IsTrue(kite.Has(h)); Assert.AreEqual("запускает воздушного змея", kite.Says(h)); Assert.IsFalse(kite.Can(h), "it is busy"); Assert.AreEqual(wind.A, kite.Face, 1e-9); int c = kite.C; for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { int q = land.Idx(c % land.W + di, c / land.W + dj); Assert.AreEqual(0, land.Bld[q]); Assert.AreNotEqual(Flora.T_TREE, land.Obj[q]); }
            for (double d = 0; d < 3; d += .5) Assert.AreEqual(0, land.Bld[land.Idx((int)(kite.X - Math.Sin(kite.Face) * d), (int)(kite.Z - Math.Cos(kite.Face) * d))], "nothing stands before the eye"); foreach (var o in kite.Lookers) { Assert.AreNotSame(h, o); Assert.AreEqual("смотрит, как летает змей", kite.Says(o)); Assert.Less(TerraMath.JsHypot(o.X - h.X, o.Z - h.Z), .8); }
            // dusk does not call it home, the wind stays; then it goes by itself
            eve = .9; Play(6); Assert.AreEqual(Kids.GUEST, h.St); Assert.IsTrue(h.Shown); Assert.AreEqual(0, Math.Sin(wind.A - kite.Face), 1e-6); kite.End(); Assert.IsFalse(kite.On); Assert.IsNull(kite.Says(h)); Play(.3); Assert.AreNotEqual(Kids.GUEST, h.St); foreach (var p in kite.Parts) Assert.AreEqual(0, p.N);
        }

        [Test]
        public void ItFliesWhereTheFingerIs()
        {
            Launch(); Assert.Less(Math.Abs(kite.Azimuth), .35); Assert.That(kite.Steep, Is.InRange(.7, 1.1)); Assert.AreEqual(Kiteflight.FIRST, kite.L, .5); Play(2.5, s => To(.8, .6)); Assert.AreEqual(.8, kite.Azimuth, .1); Assert.AreEqual(.6, kite.Steep, .1); Play(2.5, s => To(-.7, 1.2)); Assert.AreEqual(-.7, kite.Azimuth, .15); Assert.AreEqual(1.2, kite.Steep, .1);
            Play(3, s => To(3, -.5)); Assert.AreEqual(Kiteflight.SIDE, kite.Azimuth, .15); Assert.Greater(kite.At[1], kite.Gy + .4); kite.Steer(null); Play(9); Assert.Less(Math.Abs(kite.Azimuth), .35);
            // on the way the nose is ahead, and it turns upright again
            double most = 0; Play(.7, s => { To(1.2, .8); most = Math.Max(most, Math.Abs(kite.Roll)); }); Assert.Greater(most, .8); kite.Steer(null); Play(8); Assert.Less(Math.Abs(kite.Roll), .3);
            while (kite.Longer(1)) { } Play(6); Assert.AreEqual(Kiteflight.LONG, kite.L, .1); while (kite.Longer(-1)) { } Play(6); Assert.AreEqual(Kiteflight.SHORT, kite.L, .1); Assert.IsFalse(kite.Longer(-1));
        }

        [Test]
        public void ItNeverTouchesTheGround()
        {
            Launch(); var dice = new Random(5); double side = 0, steep = 1; var land = rig.land; for (int n = 0; n < 45; n++)
            {
                side = dice.NextDouble() * 3 - 1.5; steep = dice.NextDouble() * 1.8 - .3; if (n % 6 == 0) kite.Longer(dice.Next(2) * 2 - 1); Play(.7, s =>
                {
                    To(side, steep); if (s == 0) return; double x = kite.At[0], z = kite.At[2]; Assert.Greater(kite.At[1], land.StandY(x, z) + .2, "over the ground"); Assert.AreEqual(1, Math.Sqrt(kite.P[0] * kite.P[0] + kite.P[1] * kite.P[1] + kite.P[2] * kite.P[2]), 1e-6); Assert.Less(kite.Speed, 9);
                    var m = kite.Sail; double Row(int a, int b) => m[a] * m[b] + m[a + 1] * m[b + 1] + m[a + 2] * m[b + 2]; for (int a = 0; a < 12; a += 4) for (int b = 0; b < 12; b += 4) Assert.AreEqual(a == b ? Kiteflight.SIZE * Kiteflight.SIZE : 0, Row(a, b), 1e-6); Assert.Less(m[8] * kite.P[0] + m[9] * kite.P[1] + m[10] * kite.P[2], -1.4, "it faces the hand"); double turn = m[0] * (m[5] * m[10] - m[6] * m[9]) - m[1] * (m[4] * m[10] - m[6] * m[8]) + m[2] * (m[4] * m[9] - m[5] * m[8]); Assert.Greater(turn, 0, "the picture is not mirrored");
                    foreach (var p in kite.Parts) for (int k = 0; k < p.N; k++) foreach (double v in p.M[k]) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v));
                });
            }
        }

        // a round of the finger: about that place, so wide, to the left (1) or the right, in so many seconds
        void Circle(double side, double steep, double wide, int way, double seconds) => Play(seconds, s => To(side + wide * Math.Sin(way * s / seconds * 2 * Math.PI) / Math.Cos(steep), steep - wide * Math.Cos(s / seconds * 2 * Math.PI)));
        [Test]
        public void TricksAreSeen()
        {
            Launch(); Play(1, s => To(0, .5)); Circle(0, .8, .32, 1, 1.9); Circle(0, .8, .32, 1, .5); Assert.IsTrue(kite.Book.Has(Kitebook.LOOP), "a loop"); Assert.AreEqual((Kitebook.LOOP, true), did[0]); Play(7, s => To(0, .9)); Assert.IsFalse(kite.Book.Has(Kitebook.EIGHT)); Assert.IsFalse(kite.Book.Has(Kitebook.THREE)); Assert.AreEqual(1, kite.Book.Count, "nothing by itself");
            for (int n = 0; n < 4; n++) Circle(0, .8, .32, -1, 1.9); Assert.IsTrue(kite.Book.Has(Kitebook.THREE), "three loops"); Play(7, s => To(0, .9)); Circle(-.4, .8, .30, 1, 1.9); Circle(-.4, .8, .30, 1, .4); Circle(.4, .8, .30, -1, 1.9); Circle(.4, .8, .30, -1, .6); Assert.IsTrue(kite.Book.Has(Kitebook.EIGHT), "an eight");
            Play(3, s => To(0, 1.1)); Assert.IsFalse(kite.Book.Has(Kitebook.DIVE)); Play(1.1, s => To(0, .15)); Play(1.6, s => To(0, 1.1)); Assert.IsTrue(kite.Book.Has(Kitebook.DIVE), "a dive"); Play(2, s => To(-1.15, .5)); Assert.IsFalse(kite.Book.Has(Kitebook.ARC)); Play(2.4, s => To(-1.15 + 2.3 * Math.Min(1, s / 1.9), .5 + .7 * Math.Sin(Math.PI * Math.Min(1, s / 1.9)))); Assert.IsTrue(kite.Book.Has(Kitebook.ARC), "a rainbow");
            Play(4.5, s => To(0, 1.45)); Assert.IsTrue(kite.Book.Has(Kitebook.CANDLE), "a candle"); Assert.IsFalse(kite.Book.Has(Kitebook.HIGHEST)); while (kite.Longer(1)) { } Play(6, s => To(0, 1.4)); Assert.IsTrue(kite.Book.Has(Kitebook.HIGHEST), "forty metres"); Assert.Greater(kite.Book.Best, Kitebook.CLOUDS); Assert.AreEqual(7, kite.Book.Count); Assert.AreEqual(Kitebook.EVENING, kite.Book.Next());
            Assert.AreEqual(7, did.Count(d => d.first)); kite.End(); eve = .9; Assert.IsTrue(kite.Begin(null)); Play(Kiteflight.RISES + 3); Assert.IsTrue(kite.Book.Has(Kitebook.EVENING)); Assert.IsTrue(kite.Lights.All(l => l.On)); Assert.AreEqual(-1, kite.Book.Next());
        }

        [Test]
        public void OneSeesTheKiteAndTheChild()
        {
            Launch(); var g = new double[8]; foreach (int longer in new[] { -1, 0, 1, 1 })
            {
                if (longer != 0) kite.Longer(longer); foreach (double side in new[] { -1.1, 0, 1.1 }) foreach (double steep in new[] { .3, .8, 1.35 })
                {
                    Play(3.2, s => To(side, steep)); foreach (bool above in new[] { false, true })
                    {
                        kite.Eye(above, g); double cp = Math.Cos(g[4]), sp = Math.Sin(g[4]), sy = Math.Sin(g[5]), cy = Math.Cos(g[5]); double[] f = { cp * sy, -sp, cp * cy }, eye = { g[0] - g[3] * f[0], g[1] - g[3] * f[1], g[2] - g[3] * f[2] }, right = { -cy, 0, sy }, up = { sp * sy, cp, sp * cy }; double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
                        double[] d = { kite.At[0] - eye[0], kite.At[1] - eye[1], kite.At[2] - eye[2] }; double deep = Dot(d, f), high = Math.Tan(g[6] * Math.PI / 360); Assert.Greater(deep, 1); Assert.Less(Math.Abs(Dot(d, up) / deep), high * .96, "up and down " + side + " " + steep + " " + above); Assert.Less(Math.Abs(Dot(d, right) / deep), high * 1.6, "from side to side " + side + " " + steep + " " + above); Assert.Greater(eye[1], rig.land.StandY(eye[0], eye[2]) + .3); Assert.That(g[6], Is.InRange(40, 70));
                        // a finger on the kite holds it where it is
                        var p = kite.Meets(eye[0], eye[1], eye[2], d[0], d[1], d[2]); double l = Math.Sqrt(Dot(p, p)); Assert.AreEqual(kite.L, l, 1e-6); Assert.Greater(Dot(p, kite.P) / l, .9999);
                    }
                }
            }
        }

        [Test]
        public void ItIsOffered()
        {
            var h = new Kids.Kid { B = rig.sites.List[0], K = 1, Ok = true }; Assert.IsFalse(ResidentCard.Of(h, "гуляет", false).Acts.Any(a => a.What == ResidentCard.Do.Kite)); Assert.AreEqual(1, ResidentCard.Of(h, "гуляет", false, true).Acts.Count(a => a.What == ResidentCard.Do.Kite && a.Text == "Запустить змея"));
            bool can = false; var plays = new Amusements(rig.sites) { Kites = () => can, Seen = k => false }; Assert.IsFalse(plays.Offers().Contains(Amusements.Do.Kite)); can = true; Assert.IsTrue(plays.Offers().Contains(Amusements.Do.Kite)); Assert.IsTrue(plays.Done(Amusements.Do.Kite)); Assert.IsFalse(plays.Offers().Contains(Amusements.Do.Kite), "once a day"); Assert.IsTrue(plays.Picture(Amusements.Do.Kite).StartsWith("@")); Assert.IsTrue(Glyphs.Names.Contains(plays.Picture(Amusements.Do.Kite).Substring(1)));
        }
    }
}
