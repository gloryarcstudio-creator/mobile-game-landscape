using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1283: «Картина своей рукой»: the drawings, the paint on them and the folder (Core/Sketches, Core/Watercolour, Core/Artbook)
    public class WatercolourTests
    {
        const int WIDE = 200;

        [Test]
        public void EveryPartOfADrawingCanBePainted()
        {
            Assert.AreEqual(Sketches.N, Sketches.NAMES.Distinct().Count()); Assert.AreEqual(Sketches.N, Artbook.ABOUT.Length); for (int k = 0; k < Sketches.N; k++)
            {
                var w = new Watercolour(k, 320); Assert.AreEqual(263, w.H); if (k == Sketches.EMPTY) { Assert.AreEqual(1, w.Regions); continue; } Assert.That(w.Regions, Is.InRange(20, 64), Sketches.NAMES[k]); double all = 0; for (int r = 0; r < w.Regions; r++)
                {
                    Assert.Greater(w.Share(r) * w.W * w.H, 15, Sketches.NAMES[k] + ": part " + r + " is hidden"); all += w.Share(r); var (x, y) = w.Middle(r); Assert.AreEqual(r, w.RegionAt(x, y)); Assert.That(w.Sheet.Pan[r], Is.InRange(0, Watercolour.WATER - 1)); Assert.That(w.Sheet.Water[r], Is.InRange(0, 2));
                }
                Assert.AreEqual(1, all, 1e-9, "nothing of the sheet belongs to nobody"); Assert.Less(w.Covered, 1e-9, "it is bare");
            }
            Assert.AreEqual(-1, new Watercolour(0, WIDE).RegionAt(-3, 10)); Assert.AreEqual(-1, new Watercolour(0, WIDE).RegionAt(10, Sketch.HIGH + 2));
        }

        [Test]
        public void AWashStaysWithinTheLines()
        {
            var w = new Watercolour(1, WIDE); var bare = (byte[])w.Px.Clone(); double x = 60, y = 60; int sky = w.RegionAt(x, y); Assert.IsTrue(w.Wash(x, y, Sketches.AZURE, 1)); Assert.IsTrue(w.Runs); int before = -1; for (int n = 0; n < 200 && w.Runs; n++)
            {
                w.Step(1 / 30.0); int now = 0; for (int q = 0; q < w.W * w.H; q++) if (w.Px[q * 4] != bare[q * 4] || w.Px[q * 4 + 2] != bare[q * 4 + 2]) now++; Assert.GreaterOrEqual(now + 40, before, "it only grows"); before = now;
            }
            Assert.IsFalse(w.Runs); for (int q = 0; q < w.W * w.H; q++) { double u = (q % w.W + .5) * Sketch.WIDE / w.W, v = (w.H - 1 - q / w.W + .5) * Sketch.WIDE / w.W; if (w.RegionAt(u, v) != sky) Assert.AreEqual(bare[q * 4], w.Px[q * 4], "over the line"); }
            Assert.AreEqual(w.Share(sky), w.Covered, .02); Assert.IsFalse(w.Wash(-5, 10, 2, 1)); Assert.AreEqual(1, w.Deeds.Count); Assert.AreEqual(Sketches.AZURE, w.Most()[0]);
        }

        // what was painted on the large sheet is the same part on every small one, however narrow it is there
        [Test]
        public void APartStaysItselfOnASmallSheet()
        {
            for (int k = 0; k < Sketches.EMPTY; k++)
            {
                var large = new Watercolour(k, 768); var small = new Watercolour(k, 96); for (int r = 0; r < large.Regions; r++)
                {
                    var (x, y) = large.Middle(r); x = Math.Round(x * 3) / 3; y = Math.Round(y * 3) / 3; Assert.AreEqual(r, large.RegionAt(x, y), Sketches.NAMES[k]); Assert.AreEqual(r, small.RegionAt(x, y), Sketches.NAMES[k] + ", part " + r); var bare = (byte[])small.Px.Clone(); Assert.IsTrue(small.Wash(x, y, Sketches.SCARLET, 2)); small.End(); int dyed = 0; for (int q = 0; q < bare.Length; q += 4) if (Math.Abs(bare[q + 2] - small.Px[q + 2]) > 4) dyed++; Assert.LessOrEqual(dyed, small.Share(r) * small.W * small.H + .5, Sketches.NAMES[k] + ", part " + r + " ran over"); small.Clear();
                }
            }
        }

        // the same picture comes whatever the frames were, and again from what was written down
        [Test]
        public void TheSamePictureComesAgain()
        {
            Watercolour Painted(double dt) { var w = new Watercolour(0, WIDE) { Steps = true }; foreach (var (x, y, p) in new[] { (60.0, 300.0, 1), (480.0, 600.0, 2), (480.0, 350.0, 12), (60.0, 900.0, 8) }) { w.Wash(x, y, p, 1); while (w.Runs) w.Step(dt); } return w; }
            var a = Painted(1 / 60.0); var b = Painted(.9); CollectionAssert.AreEqual(a.Px, b.Px); CollectionAssert.AreEqual(a.Px, Watercolour.Of(0, WIDE, a.Saved).Px); Assert.AreEqual(4 * 7, a.Saved.Length);
            a.Begin(40, 880, Sketches.MARINE, 2, 2); for (int k = 1; k < 30; k++) a.Go(40 + k * 30, 880 + 40 * Math.Sin(k * .5)); a.Lift(); var c = Watercolour.Of(0, WIDE, a.Saved); int off = 0; for (int q = 0; q < a.Px.Length; q++) if (Math.Abs(a.Px[q] - c.Px[q]) > 24) off++; Assert.Less(off / (double)a.Px.Length, .01, "a stroke is kept with fewer points"); Assert.AreEqual(5, c.Deeds.Count); Assert.IsTrue(c.Deeds[4].Stroke); Assert.AreEqual(2, c.Deeds[4].Brush); Assert.Less(c.Deeds[4].P.Length, 50);
        }

        [Test]
        public void StepsAreTakenBack()
        {
            var w = new Watercolour(3, WIDE) { Steps = true }; var states = new List<byte[]> { (byte[])w.Px.Clone() }; for (int k = 0; k < 42; k++) { if (k % 3 == 2) { w.Begin(50 + k * 20, 850, k % 14, k % 3, k % 3); w.Go(90 + k * 20, 870); w.Go(150 + k * 20, 840); w.Lift(); } else { var (x, y) = w.Middle(k % w.Regions); Assert.IsTrue(w.Wash(x, y, (k * 5) % 15, k % 3)); w.End(); } states.Add((byte[])w.Px.Clone()); }
            for (int k = 41; k >= 0; k--) { w.Undo(); Assert.AreEqual(k, w.Deeds.Count); int off = 0; for (int q = 0; q < w.Px.Length; q++) if (Math.Abs(w.Px[q] - states[k][q]) > 24) off++; Assert.Less(off / (double)w.Px.Length, .012, "step " + k); } CollectionAssert.AreEqual(states[0], w.Px); w.Undo(); Assert.AreEqual("", w.Saved);
        }

        // paints mix as on paper: blue over yellow is green; water takes the paint away
        [Test]
        public void PaintsMix()
        {
            var w = new Watercolour(Sketches.EMPTY, WIDE); int At(double x, double y) => (w.H - 1 - (int)(y * w.H / Sketch.HIGH)) * w.W + (int)(x * w.W / Sketch.WIDE); w.Wash(600, 500, Sketches.LEMON, 1); w.End(); w.Begin(200, 500, Sketches.AZURE, 1, 2); w.Go(1000, 500); w.Lift(); int q = At(600, 500) * 4, r = At(600, 100) * 4; Assert.Greater(w.Px[q + 1], w.Px[q] + 20, "green"); Assert.Greater(w.Px[q + 1], w.Px[q + 2] + 10, "green"); Assert.Greater(w.Px[r], w.Px[r + 2] + 60, "still yellow there");
            int Dark(int at) => w.Px[at] + w.Px[at + 1] + w.Px[at + 2]; int was = Dark(q); w.Begin(200, 500, Watercolour.WATER, 1, 2); w.Go(1000, 500); w.Lift(); Assert.Greater(Dark(q), was + 60); w.Wash(600, 500, Watercolour.WATER, 1); w.End(); Assert.Greater(w.Px[r + 2], 200, "nearly white again");
            w.Clear(); Assert.AreEqual(0, w.Deeds.Count); Assert.Less(w.Covered, 1e-9); double light = 0; for (int k = 0; k < 3; k++) { w.Wash(600, 500, Sketches.MARINE, k); w.End(); if (k > 0) Assert.Less(Dark(r), light - 60, "thicker paint is darker"); light = Dark(r); w.Undo(); }
        }

        [Test]
        public void AFingerFindsSmallThings()
        {
            var w = new Watercolour(0, 400); int tiny = -1; for (int r = 0; r < w.Regions; r++) if (w.Share(r) < Watercolour.TINY && (tiny < 0 || w.Share(r) < w.Share(tiny))) tiny = r; Assert.GreaterOrEqual(tiny, 0); var (x, y) = w.Middle(tiny); double edge = x; while (w.RegionAt(edge, y) == tiny) edge += .5; var (mx, my) = w.Meant(edge + 5, y, 12); Assert.AreEqual(tiny, w.RegionAt(mx, my)); var (fx, fy) = w.Meant(60, 300, 12); Assert.AreEqual(60, fx); Assert.AreEqual(300, fy);
        }

        [Test]
        public void TheFolder()
        {
            var b = Artbook.Read(""); Assert.IsNull(b.Finish(0, "", 5)); b.Keep(3, "abc"); b.Keep(5, "d-_"); var p = b.Finish(3, "abcd", 2558); Assert.AreEqual(1, b.Drafts.Count, "what is finished is off the table"); var q = b.Finish(0, "xyz", 2559); b.Stand(p, 77); b.Stand(q, 77); Assert.AreEqual(-1, p.Cell, "one on each easel"); Assert.AreSame(q, b.At(77));
            var c = Artbook.Read(b.Saved); Assert.AreEqual(b.Saved, c.Saved); Assert.IsFalse(b.Saved.Contains("|")); Assert.AreEqual(2, c.All.Count); Assert.AreEqual(77, c.Of(q.Id).Cell); Assert.AreEqual("d-_", c.Drafts[5]); Assert.AreEqual(2, c.Painted); Assert.IsTrue(c.Done(3) && c.Done(0) && !c.Done(1)); Assert.AreEqual(2, c.Kinds); Assert.AreEqual(2559, c.Last(0).Day);
            Assert.IsTrue(c.Sorted(cell => false)); Assert.AreEqual(-1, c.Of(q.Id).Cell); Assert.IsFalse(c.Sorted(cell => false)); c.Away(c.Of(p.Id)); Assert.IsTrue(c.Done(3), "what was painted once stays so"); while (!c.Full) c.Finish(1, "q", 1); Assert.AreEqual(Artbook.MOST, c.All.Count); Assert.IsNull(c.Finish(1, "q", 1)); Assert.AreEqual(c.All.Count, c.All.Select(o => o.Id).Distinct().Count());
            foreach (string bad in new[] { "x", "1~~~~", "1~2~3~4~99.abc,~1.2", "1~5~1~1~~1.44.3.2.abc~a.b.c.d.e" }) Assert.AreEqual(0, Artbook.Read(bad).All.Count); Assert.AreEqual(0, Watercolour.Read("!!!").Count); Assert.AreEqual(0, Watercolour.Read("HBB").Count);
        }

        [Test]
        public void WhatIsSaid()
        {
            for (int sheet = 0; sheet < Sketches.N; sheet++) for (int seed = 0; seed < 9; seed++) { foreach (var most in new[] { new List<int>(), new List<int> { 1, 2 }, Enumerable.Range(0, 11).ToList() }) Assert.That(Artbook.Says(most, sheet, seed).Length, Is.InRange(18, 62)); for (int k = 0; k < Watercolour.WATER; k++) Assert.That(Artbook.Says(new List<int> { k, 0, 5, 7 }, sheet, seed).Length, Is.InRange(18, 62)); }
            foreach (string s in Artbook.ABOUT) Assert.That(s.Length, Is.InRange(18, 74), s); Assert.AreEqual(Watercolour.WATER, Watercolour.PAINTS.Length); Assert.AreEqual(Watercolour.WATER, Watercolour.HEX.Length);
        }

        [Test]
        public void ThingsOnTheTable()
        {
            void Good(byte[] px, int w, int h, int alpha) { Assert.AreEqual(w * h * 4, px.Length); int clear = 0, full = 0; for (int q = 3; q < px.Length; q += 4) { if (px[q] < 8) clear++; if (px[q] > 200) full++; } Assert.GreaterOrEqual(full, w * h / 30); if (alpha > 0) Assert.Greater(clear, w * h / alpha); }
            for (int k = 0; k < Watercolour.WATER; k++) { var p = Artware.Pan(k); Good(p, Artware.PAN, Artware.PAN, 60); int mid = (Artware.PAN / 2 * Artware.PAN + Artware.PAN / 2) * 4, hex = Watercolour.HEX[k]; for (int c = 0; c < 3; c++) Assert.AreEqual(hex >> (16 - 8 * c) & 255, p[mid + c], 46, Watercolour.PAINTS[k]); } for (int k = 0; k < 3; k++) { Good(Artware.Blot(k), Artware.BLOT, Artware.BLOT, 8); Good(Artware.Brush(k, false), Artware.BRUSHW, Artware.BRUSHH, 4); Good(Artware.Held(k, false), Artware.HELD, Artware.HELD, 3); Good(Artware.Frame(k), Artware.FRAMEW, Artware.FRAMEH, 0); } Good(Artware.Jar(), Artware.JARW, Artware.JARH, 8); Good(Artware.Table(), Artware.TABLEW, Artware.TABLEH, 0); Good(Artware.Tin(120, 300), 120, 300, 200);
            var w = Watercolour.Sample(2, WIDE); Assert.Greater(w.Covered, .97); Good(Artware.Hung(1, w.Px, w.W, w.H, 96), 96, 96, 12); Assert.AreEqual(WIDE * w.H * 4, Watercolour.Pale(2, WIDE).Length); var c1 = Artware.Canvas(w.Px); Assert.AreEqual(w.Px.Length, c1.Length); Assert.AreEqual(0, c1[3]);
        }

        // whoever comes to an easel where a picture of the player's stands begins no other
        [Test]
        public void NobodyPaintsOverIt()
        {
            var r = new SceneRig(); var e = new Easel(r.folk); int own = 500; e.Own = c => c == own; e.PaintS[own] = new Easel.Painting { P = 1, K = 2 }; var was = e.PaintS[own]; e.PaintStart(own); Assert.AreSame(was, e.PaintS[own]); e.PaintS[501] = new Easel.Painting { P = 1, K = 2 }; var other = e.PaintS[501]; e.PaintStart(501); Assert.AreNotSame(other, e.PaintS[501]);
        }
    }
}
