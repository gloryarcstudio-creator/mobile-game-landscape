// «Снимок долины» (step U842): what of the screen comes on it, and the postcard
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PostcardTests
    {
        static Caption Letters() => new Caption(Resources.Load<TextAsset>("TerraMir/caption").bytes);
        static byte[] Plain(int w, int h, byte r, byte g, byte b) { var o = new byte[w * h * 4]; for (int k = 0; k < o.Length; k += 4) { o[k] = r; o[k + 1] = g; o[k + 2] = b; o[k + 3] = 255; } return o; }

        [Test]
        public void ThePictureShowsWhatTheWindowShows([Values(2340, 1920, 1600, 2048)] int w, [Values(1080, 1536)] int h)
        {
            foreach (var k in Postcard.ALL)
            {
                var (pw, ph) = Postcard.Size(k, w, h); var q = Postcard.Window(k, w, h, 16); Assert.AreEqual((double)pw / ph, q.W / q.H, .004, k + ": nothing is drawn out"); Assert.IsTrue(q.X >= 0 && q.Y >= 0 && q.X + q.W <= w + .01 && q.Y + q.H <= h + .01, k.ToString()); Assert.AreEqual(w, 2 * q.X + q.W, .01); Assert.AreEqual(h, 2 * q.Y + q.H, .01);
                Assert.LessOrEqual(Math.Max(pw, ph), Postcard.LONG); Assert.AreEqual(0, (pw | ph) & 1); if (k == Postcard.Of.Card) { double s = q.W / Postcard.SEEN; Assert.LessOrEqual(q.Y + (Postcard.HIGH - Postcard.TOP) * s, h - 15, "the paper below it is on the screen too"); }
            }
            Assert.AreEqual(4, Postcard.ALL.Select(Postcard.Name).Distinct().Count()); foreach (var k in Postcard.ALL) CollectionAssert.Contains(Glyphs.Names, Postcard.Sign(k));
            Assert.AreEqual(32, Postcard.Angle(32, 1080, 1080), 1e-9); Assert.AreEqual(Math.Tan(Postcard.Angle(32, 540, 1080) * Math.PI / 360) * 2, Math.Tan(32 * Math.PI / 360), 1e-9);
        }

        // step U922: with the buttons at both sides the frame is as much smaller as they need, and on a wide phone not at all
        [Test]
        public void TheFrameLeavesRoomForTheButtons([Values(1600, 1920, 2340)] int w)
        {
            int h = w == 1600 ? 1200 : 1080; double side = 300; foreach (var k in Postcard.ALL)
            {
                var a = Postcard.Window(k, w, h, 18); var b = Postcard.Window(k, w, h, 18, side); if (k == Postcard.Of.Screen) { Assert.AreEqual(a, b); continue; } double paper = k == Postcard.Of.Card ? Postcard.LEFT * b.W / Postcard.SEEN : 0;
                Assert.GreaterOrEqual(b.X - paper, side - 1, k + " at the left"); Assert.LessOrEqual(b.X + b.W + paper, w - side + 1, k + " at the right"); Assert.AreEqual(a.W / a.H, b.W / b.H, 1e-9); Assert.AreEqual(h / 2.0, b.Y + b.H / 2, 1e-6); if (w == 2340) Assert.AreEqual(a.W, b.W, 1e-9, k + ": as large as before");
            }
        }

        [Test]
        public void TheWordsBelow()
        {
            var day = new DateTime(2026, 12, 5, 9, 7, 3); Assert.AreEqual("Синий пролив", Postcard.Title(" ")); Assert.AreEqual("36 жителей · 5 декабря 2026", Postcard.Line("", 36, day)); Assert.AreEqual("Синий пролив · 1 житель · 5 декабря 2026", Postcard.Line("Тихая гавань", 1, day)); Assert.AreEqual("terramir-20261205-090703.jpg", Postcard.File(day));
            Assert.AreEqual("11 жителей", Postcard.Residents(11)); Assert.AreEqual("23 жителя", Postcard.Residents(23)); Assert.AreEqual("112 жителей", Postcard.Residents(112)); Assert.AreEqual("121 житель", Postcard.Residents(121));
        }

        [Test]
        public void TheLetters()
        {
            var l = Letters(); foreach (char c in "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюяІіЇїЄєҐґABCxyz0123456789 .,:;!?«»·–—'\"()-№") Assert.IsTrue(l.Has(c), c.ToString());
            Assert.AreEqual(l.Width("Гавань", 72) / 2, l.Width("Гавань", 36), 1e-9); Assert.Greater(l.Width("Гавань", 72), 180); Assert.AreEqual(l.Width("ab", 40), l.Width("a\u4e00b", 40)); Assert.AreEqual(74, l.Fit("Гавань", 74, 1000)); Assert.AreEqual(100, l.Width("Тихая гавань", l.Fit("Тихая гавань", 74, 100)), .01);
            int Dark(double size) { var img = Plain(200, 120, 255, 255, 255); l.Write(img, 200, 120, "Ж", 20, 100, size, 0); int n = 0; for (int k = 0; k < img.Length; k += 4) n += 255 - img[k]; return n / 255; }
            int big = Dark(72), small = Dark(36); Assert.Greater(big, 700); Assert.AreEqual(big / 4.0, small, big * .02, "the same letter, a quarter of the ink"); var edge = Plain(20, 20, 9, 9, 9); Assert.DoesNotThrow(() => l.Write(edge, 20, 20, "Жук", -30, 50, 72, 0xffffff));
            var one = Plain(200, 120, 255, 255, 255); l.Write(one, 200, 120, "Г", 20, 100, 72, 0); int Row(int j) => Enumerable.Range(0, 200).Count(i => one[((119 - j) * 200 + i) * 4] < 128); Assert.Greater(Row(54), Row(80) + 10, "it stands upright: its bar is above");
        }

        [Test]
        public void ThePostcard()
        {
            var o = Postcard.Make(Plain(Postcard.SEEN, Postcard.TALL, 40, 160, 90), Letters(), "Тихая гавань", "Синий пролив · 36 жителей · 5 декабря 2026", "5.12.26"); Assert.AreEqual(Postcard.WIDE * Postcard.HIGH * 4, o.Length); (int, int, int) At(int x, int y) { int k = ((Postcard.HIGH - 1 - y) * Postcard.WIDE + x) * 4; Assert.AreEqual(255, o[k + 3]); return (o[k], o[k + 1], o[k + 2]); }
            Assert.AreEqual((40, 160, 90), At(900, 500)); Assert.AreEqual((40, 160, 90), At(80, 900)); foreach (var (x, y) in new[] { (20, 600), (900, 20), (1780, 300), (1000, 1190) }) { var (r, g, b) = At(x, y); Assert.IsTrue(r > 225 && g > 215 && b > 185, x + "," + y); }
            int dark = 0; for (int y = 1040; y < 1140; y++) for (int x = 54; x < 700; x++) if (At(x, y).Item1 < 110) dark++; Assert.Greater(dark, 4000, "the name"); int teal = 0; for (int y = 1000; y < 1160; y++) for (int x = 1560; x < 1740; x++) { var (r, g, b) = At(x, y); if (r < 90 && g > 90 && b > 90) teal++; } Assert.Greater(teal, 3000, "the stamp");
            var frame = Postcard.Make(null, Letters(), "Тихая гавань", "", "5.12.26"); int seen = 0; for (int k = 3; k < frame.Length; k += 4) if (frame[k] == 0) seen++; Assert.Greater(seen, Postcard.SEEN * Postcard.TALL * .94, "one looks through the frame"); Assert.Less(seen, Postcard.SEEN * Postcard.TALL); int stamp = ((Postcard.HIGH - 1 - 1000) * Postcard.WIDE + 1640) * 4; Assert.AreEqual(255, frame[stamp + 3], "the stamp lies on the glass"); Assert.AreEqual(o[stamp], frame[stamp], 2);
            var holes = Plain(4, 4, 1, 2, 3); holes[7] = 0; Assert.IsTrue(Postcard.Whole(holes).Where((v, k) => k % 4 == 3).All(v => v == 255)); Assert.IsTrue(Postcard.Flat(Plain(200, 200, 9, 9, 9))); Assert.IsFalse(Postcard.Flat(o));
            Assert.Throws<ArgumentException>(() => Postcard.Make(new byte[16], Letters(), "", "", ""));
            string to = Environment.GetEnvironmentVariable("TERRAMIR_POSTCARD"); if (!string.IsNullOrEmpty(to)) System.IO.File.WriteAllBytes(to, Postcard.Make(System.IO.File.Exists(to + ".in") ? System.IO.File.ReadAllBytes(to + ".in") : Plain(Postcard.SEEN, Postcard.TALL, 40, 160, 90), Letters(), "Тихая гавань", "Синий пролив · 36 жителей · 25 декабря 2026", "25.12.26"));
        }
    }
}
