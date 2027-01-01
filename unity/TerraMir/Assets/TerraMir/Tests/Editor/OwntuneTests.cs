using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1245: a tune of the player's own (Core/Owntune), played back by the neighbours (Core/Guslitune, Told) and at the inn (Core/Homely)
    public class OwntuneTests
    {
        static readonly int[] TUNE = { 2, 4, 5, 4, 7, 5, 4, 2, 3, 4, 5, 7, 8, 7, 5, 4 };
        static Owntune Of(int notes, double gap = .44) { var t = new Owntune(); for (int k = 0; k < notes; k++) Assert.IsTrue(t.Add(TUNE[k % TUNE.Length], k % 4 == 2 || k % 4 == 3 ? gap / 2 : gap)); return t; }

        [Test]
        public void WhatWasTouchedIsKept()
        {
            var t = Of(20); Assert.AreEqual(0, t.Notes[0].At); Assert.IsTrue(t.Worth); Assert.IsFalse(t.Full); Assert.IsFalse(t.Add(-1, 1)); Assert.IsFalse(t.Add(11, 1)); Assert.AreEqual(20, t.Notes.Count); Assert.IsFalse(Of(Owntune.LEAST - 1).Worth); t.Add(3, 60); Assert.AreEqual(Owntune.REST, t.Notes[20].At - t.Notes[19].At, 1e-9, "a long pause is made shorter");
            t.Named = 7; var b = Owntune.Read(t.Saved); Assert.AreEqual(7, b.Named); Assert.AreEqual(t.Saved, b.Saved); for (int k = 0; k < t.Notes.Count; k++) { Assert.AreEqual(t.Notes[k].String, b.Notes[k].String); Assert.AreEqual(t.Notes[k].At, b.Notes[k].At, 1e-6); } Assert.Less(t.Saved.Length, 80);
            foreach (string junk in new[] { null, "", "x", "3:", "3:00", "3:z00z00z00z00z00z00", "99:" + t.Saved.Split(':')[1], "-1:000", "3:00a00a" }) Assert.IsNull(Owntune.Read(junk), junk);
            // one that is full can be read again too
            var all = new Owntune(); int n = 0; while (all.Add(n % 11, n % 7 == 0 ? 3.3 : .31)) n++; Assert.IsTrue(all.Full); Assert.AreEqual(all.Saved, Owntune.Read(all.Saved).Saved); all = new Owntune(); while (all.Add(1, .1)) { } Assert.AreEqual(Owntune.NOTES, all.Notes.Count); Assert.AreEqual(all.Saved, Owntune.Read(all.Saved).Saved);
        }

        [Test]
        public void FourOfThemEachWithItsName()
        {
            Assert.AreEqual(Owntune.NAMES.Length, Owntune.NAMES.Distinct().Count()); var b = new Ownbook(); Assert.IsFalse(b.Keep(Of(3))); Assert.IsFalse(b.Keep(null)); for (int k = 0; k < Ownbook.MOST; k++) Assert.IsTrue(b.Keep(Of(20))); Assert.IsTrue(b.Full); Assert.IsFalse(b.Keep(Of(20))); Assert.AreEqual(Ownbook.MOST, b.All.Select(t => t.Name).Distinct().Count());
            var first = b.All[0]; string name = first.Name; for (int k = 0; k < 30; k++) { b.Rename(first); Assert.AreEqual(Ownbook.MOST, b.All.Select(t => t.Name).Distinct().Count()); if (k == 0) Assert.AreNotEqual(name, first.Name); } var c = Ownbook.Read(b.Saved); Assert.AreEqual(b.Saved, c.Saved); Assert.AreEqual(Ownbook.MOST, c.All.Count); b.Drop(first); Assert.AreEqual(Ownbook.MOST - 1, b.All.Count); Assert.IsTrue(b.Keep(Of(9)));
            foreach (string junk in new[] { null, "", ";;", "x;y" }) Assert.AreEqual(0, Ownbook.Read(junk).All.Count); Assert.AreEqual(1, Ownbook.Read(Of(8).Saved + ";junk;" + Of(8).Saved).All.Count, "no two of one name");
        }

        [Test]
        public void TheNeighboursPlayItBack()
        {
            var own = Of(24); Assert.AreEqual(.44, own.Pace, .05); Assert.AreEqual(.8, Of(24, .8).Pace, .05); var heard = new List<(double t, Played p)>(); double now = 0; var g = new Gusliplay(own) { Send = p => heard.Add((now, p)) }; Assert.IsFalse(g.Free); Assert.AreEqual(-1, g.Next); Assert.AreEqual(Guslitune.Kind.Jig, g.Dance); Assert.AreEqual(Guslitune.Kind.Ring, new Gusliplay(Of(24, .8)).Dance);
            double most = 0; for (; !g.Ended && now < 60; now += .02) { g.Update(.02); most = Math.Max(most, g.Rings.Max()); Assert.That(g.Part, Is.InRange(0, 1)); } Assert.AreEqual(own.Long + .9, now, .1); Assert.Greater(most, .8); Assert.Greater(g.Mood, .5); Assert.IsTrue(g.Goes);
            var mine = heard.Where(h => h.p.By == Instrument.Gusli).ToList(); Assert.AreEqual(24, mine.Count); for (int k = 0; k < 24; k++) { Assert.AreEqual(own.Notes[k].At, mine[k].t, .05); Assert.AreEqual(Songbook.Hertz(Gusliplay.FREE[own.Notes[k].String]), mine[k].p.F, 1e-3); }
            int chords = heard.Count(h => h.p.By == Instrument.Guitar) / 4; Assert.That(chords, Is.InRange(6, 16)); Assert.AreEqual(chords, heard.Count(h => h.p.By == Instrument.Bass)); Assert.IsTrue(heard.Any(h => h.p.By == Instrument.Tambourine)); Assert.IsTrue(heard.All(h => h.p.F > 30 && h.p.F < 2000 && h.p.Loud > 0));
            // one may play along, it is no slip
            g = new Gusliplay(own); g.Update(.1); Assert.IsTrue(g.Pluck(5)); Assert.AreEqual(0, g.Slips); Assert.AreEqual(1, g.Plucks);
        }

        [Test]
        public void TheChordHoldsWhatIsPlayed()
        {
            // D, G, B is the chord of G; E, G, B that of E; each chord holds only tones that go with the five
            Owntune Chord(params int[] s) { var t = new Owntune(); foreach (int k in s) t.Add(k, .2); return t; } Assert.AreEqual(0, Chord(0, 2, 4).ChordAt(0, 2, -1)); Assert.AreEqual(1, Chord(1, 4, 6).ChordAt(0, 2, -1)); Assert.AreEqual(3, Chord(3, 5, 3).ChordAt(0, 2, -1));
            foreach (var c in Owntune.CHORDS) for (int k = 1; k < c.Length; k++) { int tone = (c[0] + c[k]) % 12; Assert.IsTrue(Gusliplay.FREE.All(m => { int d = Math.Abs(m % 12 - tone); return d != 1 && d != 11 || tone == 0; }), "no half tone beside the five but the c"); }
        }

        [Test]
        public void TheTravellerHasItToo()
        {
            HouseLife Evening(out List<object> here) { var life = new HouseLife(Rooms.Sample(Rooms.HOSTEL), 1192) { Night = true }; here = new List<object>(); for (int k = 0; k < 4; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < 3; k++) { var g = new Inn.Guest { Col = k, St = "in" }; here.Add(g); life.Lodge(g, true); } return life; }
            int Evenings(Owntune own, out List<Played> heard, out int asked)
            {
                var life = Evening(out var here); var all = new List<Played>(); int a = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { }, Ring = p => all.Add(p) }; if (own != null) h.Own = () => { a++; return own; }; for (int n = 0; n < 30 * 60; n++) { life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); } heard = all; asked = a; return h.Tunes;
            }
            var mine = Of(12); int tunes = Evenings(mine, out var played, out int times); Assert.Greater(times, 1); Assert.Greater(tunes, times, "and his own between them"); Assert.Greater(played.Count, 12 * (times - 1)); Assert.IsTrue(played.All(p => p.By == Instrument.Strings && p.F > 100 && p.F < 900 && p.Loud > 0)); Assert.AreEqual(Songbook.Hertz(Gusliplay.FREE[2] - 12), played[0].F, 1e-3);
            Assert.Greater(Evenings(null, out played, out _), 4); Assert.AreEqual(0, played.Count);
        }
    }
}
