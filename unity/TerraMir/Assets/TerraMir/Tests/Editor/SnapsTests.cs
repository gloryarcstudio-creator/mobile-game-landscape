// The player's own photographs (step U1219): their names tell the day and the shape, the newest stands first, what is not one of them is left out, and a smaller picture is the same picture.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SnapsTests
    {
        [Test]
        public void ANameTellsTheDayAndTheShape()
        {
            var t = new DateTime(2026, 12, 31, 9, 5, 7); foreach (var kind in Postcard.ALL) { string name = Snaps.Name(t, kind); Assert.IsTrue(Snaps.Read(name, out var taken, out var shape), name); Assert.AreEqual(t, taken); Assert.AreEqual(kind, shape); Assert.AreEqual(-1, name.IndexOfAny(new[] { ':', '/', '\\', ' ', '.' }), "a name for every disk"); }
            foreach (var other in new[] { null, "", "s-", "t-c-0~2", "s-20261331-090507-1", "s-20261231-090507-7", "s-20261231-090507-", "s-20261231-090507-1.small", "r-20261231-090507-1" }) Assert.IsFalse(Snaps.Read(other, out _, out _), other);
        }

        [Test]
        public void TheNewestStandsFirst()
        {
            var t = new DateTime(2026, 2, 27, 23, 59, 50); var names = new List<string>(); for (int k = 0; k < 9; k++) names.Add(Snaps.Name(t.AddSeconds(k * 40000), (Postcard.Of)(k * 3 % 4))); var sorted = names.AsEnumerable().Reverse().ToList(); var mixed = new[] { 4, 0, 8, 2, 6, 1, 7, 3, 5 }.Select(k => names[k]).ToList(); mixed.Insert(3, "desktop"); Snaps.Order(mixed); CollectionAssert.AreEqual(sorted, mixed);
        }

        [Test]
        public void TheDayIsToldAsPeopleSayIt()
        {
            var now = new DateTime(2027, 1, 1, 0, 30, 0); Assert.AreEqual("Сегодня, 0:05", Snaps.When(new DateTime(2027, 1, 1, 0, 5, 0), now)); Assert.AreEqual("Вчера, 23:59", Snaps.When(new DateTime(2026, 12, 31, 23, 59, 0), now)); Assert.AreEqual("30 декабря 2026, 7:00", Snaps.When(new DateTime(2026, 12, 30, 7, 0, 0), now)); Assert.AreEqual("3 мая, 12:40", Snaps.When(new DateTime(2027, 5, 3, 12, 40, 0), new DateTime(2027, 6, 1)));
            Assert.AreEqual("Пока ни одного", Snaps.Count(0)); Assert.AreEqual("1 снимок", Snaps.Count(1)); Assert.AreEqual("23 снимка", Snaps.Count(23)); Assert.AreEqual("12 снимков", Snaps.Count(12)); Assert.That(Snaps.Count(Snaps.MOST), Does.StartWith("60 снимков, "));
        }

        [Test]
        public void ASmallerPictureIsTheSamePicture()
        {
            foreach (var kind in Postcard.ALL) { var (w, h) = kind == Postcard.Of.Card ? (Postcard.WIDE, Postcard.HIGH) : Postcard.Size(kind, 2340, 1080); foreach (int most in new[] { Snaps.LARGE, Snaps.SMALL }) { var (a, b) = Snaps.Fit(w, h, most); Assert.AreEqual(most, Math.Max(a, b)); Assert.AreEqual(w / (double)h, a / (double)b, .01 * w / h); } } Assert.AreEqual((40, 30), Snaps.Fit(40, 30, 100), "never larger");
            const int W = 90, H = 60; var px = new byte[W * H * 4]; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int k = (y * W + x) * 4; px[k] = (byte)(x * 2); px[k + 1] = (byte)(y * 4); px[k + 2] = 77; px[k + 3] = 9; }
            foreach (var (w, h) in new[] { (30, 20), (41, 27), (90, 60), (7, 5) }) { var o = Snaps.Smaller(px, W, H, w, h); Assert.AreEqual(w * h * 4, o.Length); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int k = (y * w + x) * 4; Assert.AreEqual((x + .5) * W / w * 2 - 1, o[k], W / (double)w + 3); Assert.AreEqual((y + .5) * H / h * 4 - 2, o[k + 1], 2 * H / (double)h + 5); Assert.AreEqual(77, o[k + 2]); if (w != W) Assert.AreEqual(255, o[k + 3]); } }
            Assert.Throws<ArgumentException>(() => Snaps.Smaller(px, W, H + 1, 3, 3));
        }
    }
}
