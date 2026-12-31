// A look through the telescope (step U1218): the pictures of the sky are whole and end before their edges, the Moon is lit from the side where the Sun is and stands as she does in the calendar, the tube follows the finger, comes to rest and finds
// what stands in the middle, the light on the ring leads to all of it, and Jupiter's moons go round.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class EyepieceTests
    {
        [Test]
        public void ThePicturesEndBeforeTheirEdges()
        {
            foreach (var (name, wide, high, paint) in new (string, int, int, Func<byte[]>)[] { ("saturn", Skypaint.WIDE, Skypaint.RINGED, Skypaint.Saturn), ("jupiter", Skypaint.GIANT, Skypaint.GIANT, Skypaint.Jupiter), ("comet", Skypaint.WIDE, Skypaint.HIGH, Skypaint.Comet), ("nebula", Skypaint.CLOUD, Skypaint.CLOUD, Skypaint.Nebula), ("galaxy", Skypaint.WIDE, Skypaint.HIGH, Skypaint.Galaxy), ("pleiades", Skypaint.CLOUD, Skypaint.CLOUD, Skypaint.Pleiades), ("albireo", Skypaint.PAIR, Skypaint.PAIR, Skypaint.Albireo), ("spark", Skypaint.SPARK, Skypaint.SPARK, Skypaint.Spark) })
            {
                var px = paint(); Assert.AreEqual(wide * high * 4, px.Length, name); int most = 0, seen = 0; for (int k = 0; k < wide * high; k++) { int i = k % wide, j = k / wide, a = px[k * 4 + 3]; if (i == 0 || j == 0 || i == wide - 1 || j == high - 1) most = Math.Max(most, a); if (a > 128) seen++; } Assert.LessOrEqual(most, 24, name + " is cut off"); Assert.Greater(seen, wide * high / 1500, name + " cannot be seen");
            }
            var rim = Skypaint.Rim(); int n = Skypaint.RIM; Assert.Less(rim[(n / 2 * n + n / 2) * 4 + 3], 8, "one looks through the middle"); Assert.AreEqual(255, rim[(n / 2 * n + (int)(n * (.5 + .475))) * 4 + 3], "the ring"); Assert.AreEqual(0, rim[3], "the corner"); for (int k = 0; k < 360; k += 3) { int at = ((int)(n / 2 + n * .472 * Math.Sin(k * Math.PI / 180)) * n + (int)(n / 2 + n * .472 * Math.Cos(k * Math.PI / 180))) * 4; Assert.Greater(rim[at], 40, "brass all round, " + k); Assert.Greater(rim[at], rim[at + 2]); }
            var chart = Skypaint.Backdrop(); Assert.AreEqual(0, chart[(Skypaint.CHARTH / 2 * Skypaint.CHARTW + Skypaint.CHARTW / 2) * 4 + 3], "a hole in the middle"); Assert.AreEqual(255, chart[3]); Assert.AreEqual(Skypaint.FIELD * Skypaint.FIELD * 4, Skypaint.Field().Length); Assert.AreEqual(Skypaint.BANDW * Skypaint.BANDH * 4, Skypaint.Milky().Length);
        }

        [Test]
        public void TheMoonStandsAsInTheCalendar()
        {
            double Days(int y, int m, int d, int h, int min) => (new DateTime(y, m, d, h, min, 0) - new DateTime(1970, 1, 1)).TotalDays; double Off(double phase, double to) => Math.Abs(phase - to - Math.Round(phase - to));
            Assert.Less(Off(Skypaint.Phase(Days(2000, 1, 6, 18, 14)), 0), .002); Assert.Less(Off(Skypaint.Phase(Days(2026, 8, 12, 17, 37)), 0), .025, "an eclipse of the Sun: a new moon"); Assert.Less(Off(Skypaint.Phase(Days(2026, 12, 24, 1, 28)), .5), .025, "a full moon"); Assert.AreEqual(1, Skypaint.Share(.5), 1e-9); Assert.AreEqual(.5, Skypaint.Share(.25), 1e-9); Assert.AreEqual(0, Skypaint.Share(0), 1e-9);
            Assert.AreEqual("Полнолуние", Eyepiece.Light(.5)); Assert.AreEqual("Новолуние", Eyepiece.Light(.99)); Assert.AreEqual("Первая четверть", Eyepiece.Light(.25)); Assert.AreEqual("Луна убывает", Eyepiece.Light(.6));
        }

        [Test]
        public void TheMoonIsLitFromTheSideOfTheSun()
        {
            int n = Skypaint.MOON; double[] Halves(double phase) { var px = Skypaint.Moon(phase); double l = 0, r = 0; int all = 0; for (int j = n / 4; j < n * 3 / 4; j += 3) for (int i = n / 8; i < n / 2 - n / 16; i += 3) { l += px[(j * n + i) * 4]; r += px[(j * n + n - 1 - i) * 4]; all++; } Assert.AreEqual(0, px[3], "the sky round her"); Assert.AreEqual(255, px[(n / 2 * n + n / 2) * 4 + 3]); return new[] { l / all, r / all }; }
            var grows = Halves(.25); Assert.Greater(grows[1], 100); Assert.Less(grows[0], 50, "light of the Earth"); Assert.Greater(grows[0], 8); var wanes = Halves(.75); Assert.Greater(wanes[0], 100); Assert.Less(wanes[1], 50); var full = Halves(.5); Assert.Greater(full[0], 130); Assert.Greater(full[1], 130);
        }

        [Test]
        public void TheTubeFollowsTheFingerAndComesToRest()
        {
            var s = new Eyepiece { X = 3, Y = 2.2 }; for (int k = 0; k < 12; k++) { s.Drag(.05, -.02, 1 / 30.0); s.Update(1 / 30.0, true); } Assert.AreEqual(2.4, s.X, 1e-9, "the sky goes with the finger"); Assert.AreEqual(2.44, s.Y, 1e-9); for (int k = 0; k < 90; k++) s.Update(1 / 30.0, false); Assert.Less(s.X, 2.35, "it runs on a little"); Assert.Greater(s.X, 1.7); Assert.Less(TerraMath.JsHypot(s.VX, s.VY), .01);
            for (int k = 0; k < 200; k++) { s.Drag(.3, .3, 1 / 30.0); s.Update(1 / 30.0, true); } Assert.AreEqual(-Eyepiece.WIDE, s.X, 1e-9); Assert.AreEqual(-Eyepiece.HIGH, s.Y, 1e-9);
        }

        [Test]
        public void WhatStandsInTheMiddleIsFoundOnce()
        {
            var s = new Eyepiece { X = 2.45 - .3, Y = .95 + .2 }; Assert.IsFalse(s.Has(Eyepiece.SATURN)); int found = 0; double after = 0; for (int k = 0; k < 120; k++) { if (s.Update(1 / 30.0, false)) { found++; after = k / 30.0; Assert.AreEqual(Eyepiece.SATURN, s.Fresh); Assert.AreEqual(0, s.Since); } } Assert.AreEqual(1, found); Assert.That(after, Is.InRange(.3, .7)); Assert.AreEqual(1 << Eyepiece.SATURN, s.Found); Assert.AreEqual(Eyepiece.SATURN, s.Seen); Assert.Less(TerraMath.JsHypot(s.X - 2.45, s.Y - .95), .02, "it is brought to the middle");
            s.Turn(Eyepiece.GALAXY); Assert.AreEqual(-1, s.Goal, "nobody has found it yet"); s = new Eyepiece(1 << Eyepiece.GALAXY | 1 << Eyepiece.SATURN) { X = 2.45, Y = .95 }; s.Turn(Eyepiece.GALAXY); double way = 0, step = 0; for (; way < 9 && s.Goal >= 0; way += 1 / 30.0) { double x = s.X, y = s.Y; Assert.IsFalse(s.Update(1 / 30.0, false), "nothing is found on the way"); step = Math.Max(step, TerraMath.JsHypot(s.X - x, s.Y - y) * 30); } Assert.AreEqual(Eyepiece.SKY[Eyepiece.GALAXY][0], s.X, .01); Assert.Less(way, 6); Assert.Less(step, Eyepiece.FAST + .05); Assert.AreEqual(255, new Eyepiece(-1).Found);
        }

        [Test]
        public void TheLightOnTheRingLeadsToAllOfThem()
        {
            var s = new Eyepiece(); double t = 0; for (; t < 120 && s.Hint(out double way); t += 1 / 30.0) { bool near = s.Seen >= 0 && !s.Has(s.Seen); if (!near) s.Drag(-Math.Cos(way) * .03, -Math.Sin(way) * .03, 1 / 30.0); s.Update(1 / 30.0, !near); } Assert.AreEqual(Eyepiece.KINDS, s.Count, "found " + s.Found); Assert.Less(t, 60); Assert.IsFalse(s.Hint(out _));
            for (int a = 0; a < Eyepiece.KINDS; a++) { Assert.LessOrEqual(Math.Abs(Eyepiece.SKY[a][0]), Eyepiece.WIDE); Assert.LessOrEqual(Math.Abs(Eyepiece.SKY[a][1]), Eyepiece.HIGH); for (int b = 0; b < a; b++) Assert.Greater(TerraMath.JsHypot(Eyepiece.SKY[a][0] - Eyepiece.SKY[b][0], Eyepiece.SKY[a][1] - Eyepiece.SKY[b][1]), 1.4, a + " and " + b); }
        }

        [Test]
        public void EachTellsAboutItselfInAFewWords()
        {
            Assert.AreEqual(Eyepiece.KINDS, Eyepiece.NAMES.Distinct().Count()); var said = new HashSet<string>(); for (int k = 0; k < Eyepiece.KINDS; k++) foreach (double phase in new[] { 0, .1, .25, .4, .5, .6, .75, .9 }) { string s = Eyepiece.Tells(k, phase); Assert.That(s.Length, Is.InRange(40, 125), s); Assert.IsFalse(s.EndsWith("."), s); said.Add(s); } Assert.AreEqual(7 + 8, said.Count);
        }

        [Test]
        public void JupitersMoonsGoRound()
        {
            for (int k = 0; k < 4; k++) { double least = 9, most = -9; int hidden = 0; for (int n = 0; n < 2000; n++) { bool seen = Eyepiece.Satellite(k, 20000 + n * .01, out double x, out double y); least = Math.Min(least, x); most = Math.Max(most, x); if (!seen) { hidden++; Assert.Less(Math.Abs(x), .35, "only behind the disc"); } Assert.Less(Math.Abs(y), .07); } Assert.Greater(hidden, 10); Assert.That(most, Is.InRange(.5, 1.11)); Assert.That(least, Is.InRange(-1.11, -.5)); }
            Eyepiece.Satellite(0, 20000, out double a, out _); Eyepiece.Satellite(0, 20000 + 1.769138, out double b, out _); Assert.AreEqual(a, b, 1e-6); for (int k = 0; k < Eyepiece.STARS; k++) { Eyepiece.Star(k, out double x, out double y, out double big, out int tone, out _); Assert.LessOrEqual(Math.Abs(x), Eyepiece.WIDE + 1); Assert.LessOrEqual(Math.Abs(y), Eyepiece.HIGH + 1); Assert.That(big, Is.InRange(.05, .16)); Assert.That(tone, Is.InRange(0, 2)); }
        }
    }
}
