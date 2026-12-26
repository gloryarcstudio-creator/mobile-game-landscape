// Checks the campaign's music (step U925): the instruments are in tune, die away, stay below full loudness and give the same whatever the size of the
// block; the songs are whole (their bars are checked when Songbook is read) and in key; the minstrel hands over every note in time, waits for a game that
// has stood still, and goes over to the song of the hour.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class MusicTests
    {
        const int RATE = 48000;

        static float[] Run(Ensemble e, double seconds, int block = 512)
        {
            var all = new float[(int)(RATE * seconds) * 2]; int at = 0;
            while (at < all.Length) { int n = Math.Min(block * 2, all.Length - at); var part = new float[n]; e.Render(part, 2); Array.Copy(part, 0, all, at, n); at += n; }
            return all;
        }
        static double Loud(float[] a, double from, double to) { double q = 0; int n = 0; for (int i = (int)(from * RATE) * 2; i < (int)(to * RATE) * 2 && i < a.Length; i++, n++) q += a[i] * a[i]; return Math.Sqrt(q / n); }
        static Played Note(Instrument by, double midi, double at = .05, double lasts = .8) => new Played { By = by, F = Songbook.Hertz(midi), At = at, Long = lasts, Loud = .8f };

        // how much of the sound swings with f hertz
        static double Part(float[] a, double f, double from, double to)
        {
            double re = 0, im = 0; int i0 = (int)(from * RATE), i1 = (int)(to * RATE); for (int i = i0; i < i1; i++) { double w = .5 - .5 * Math.Cos(2 * Math.PI * (i - i0) / (i1 - i0)), x = (a[2 * i] + a[2 * i + 1]) * w, p = 2 * Math.PI * f * i / RATE; re += x * Math.Cos(p); im += x * Math.Sin(p); }
            return Math.Sqrt(re * re + im * im);
        }

        [TestCase(Instrument.Guitar, 45)] [TestCase(Instrument.Guitar, 64)] [TestCase(Instrument.Bass, 38)] [TestCase(Instrument.Kalimba, 72)] [TestCase(Instrument.Marimba, 67)] [TestCase(Instrument.Celesta, 84)]
        [TestCase(Instrument.Flute, 76)] [TestCase(Instrument.Reed, 69)] [TestCase(Instrument.Strings, 60)]
        public void InTuneAndDiesAway(Instrument by, int midi)
        {
            var e = new Ensemble(RATE); e.Send(Note(by, midi, .05, 1)); var a = Run(e, 8); double f = Songbook.Hertz(midi), best = 0, most = 0;
            for (double c = -60; c <= 60; c += 3) { double p = Part(a, f * Math.Pow(2, c / 1200), .2, 1); if (p > most) { most = p; best = c; } }
            Assert.AreEqual(0, best, by == Instrument.Reed || by == Instrument.Strings ? 15 : 7, "hundredths of a semitone"); Assert.Less(Loud(a, 0, .049), 1e-9); Assert.Greater(Loud(a, .1, .5), .002); Assert.Less(Loud(a, 7, 8), Loud(a, .1, .6) * .01, "it is quiet again"); Assert.AreEqual(0, e.Ringing);
        }

        [Test]
        public void TheBlockDoesNotMatter()
        {
            float[] Of(int block) { var e = new Ensemble(RATE, 5); foreach (Instrument by in Enum.GetValues(typeof(Instrument))) if (by < Instrument.Flute) e.Send(Note(by, 60 + (int)by, .1 + .01 * (int)by)); return Run(e, 1, block); }
            var a = Of(256); var b = Of(1024); double far = 0; for (int i = 0; i < a.Length; i++) far = Math.Max(far, Math.Abs(a[i] - b[i])); Assert.Less(far, 1e-6);
        }

        [Test]
        public void EverySongIsWhole()
        {
            int k = 0; foreach (var s in Songbook.ALL) for (int seed = 0; seed < 4; seed++, k++)
            {
                var score = Minstrel.Arrange(s, new Random(seed)); Assert.AreEqual(s.Form.Length + 2, score.Starts.Count, s.Name); Assert.IsTrue(score.Starts.SequenceEqual(score.Starts.OrderBy(q => q)));
                Assert.That(score.Ends, Is.InRange(50, 150), s.Name); for (int n = 1; n < score.Notes.Count; n++) Assert.GreaterOrEqual(score.Notes[n].At, score.Notes[n - 1].At - .06, s.Name); foreach (var p in score.Notes) { Assert.That(p.F, Is.InRange(50, 2700), s.Name + " " + p.By); Assert.That(p.Loud, Is.InRange(.04f, 1.5f)); Assert.GreaterOrEqual(p.At, 0); }
            }
            foreach (SongFor f in Enum.GetValues(typeof(SongFor))) Assert.IsTrue(Songbook.ALL.Any(s => s.For == f), f + "");
        }

        // the notes that carry the tune belong to their chord, or lie a whole tone from it
        [Test]
        public void TheTuneAgreesWithTheGuitar()
        {
            foreach (var s in Songbook.ALL) { int all = 0, own = 0; foreach (var p in s.Parts.Values) foreach (var n in p.Tune) { if (n.At % 1 != 0 || n.At % s.Beats % 2 != 0 && n.Long < 1) continue; var c = p.Chords.Last(q => q.At <= n.At); all++; if (c.Has(n.Midi)) own++; else Assert.IsFalse(c.Has(n.Midi - 1) && n.Long >= 1, s.Name + ": a rub at beat " + n.At); } Assert.Greater(own, all * .75, s.Name); }
        }

        [Test]
        public void NeitherTooLoudNorTooSoft()
        {
            foreach (var s in new[] { Songbook.ALL[2], Songbook.ALL[6] })
            {
                var e = new Ensemble(RATE); var score = Minstrel.Arrange(s, new Random(3)); foreach (var p in score.Notes) if (p.At > 20 && p.At < 26) { var q = p; q.At -= 20; e.Send(q); }
                var a = Run(e, 6); double top = a.Max(x => Math.Abs(x)); Assert.That(top, Is.InRange(.12, .7), s.Name); Assert.That(Loud(a, 1, 6), Is.InRange(.02, .12), s.Name);
            }
        }

        [Test]
        public void EveryNoteComesInTimeAndTheHourChangesTheSong()
        {
            double now = 0; var when = SongFor.Day; var L = new List<Played>(); var m = new Minstrel(7) { Now = () => now, For = () => when, Send = L.Add }; var told = new List<Song>();
            for (; now < 1500; now += .05) { int n = L.Count; m.Update(true); for (; n < L.Count; n++) Assert.Greater(L[n].At, now, "not too late"); if (m.Song != null && (told.Count == 0 || told[told.Count - 1] != m.Song)) told.Add(m.Song); }
            Assert.GreaterOrEqual(told.Count, 9); foreach (var s in told) Assert.AreEqual(SongFor.Day, s.For); for (int k = 1; k < told.Count; k++) Assert.AreNotSame(told[k - 1], told[k]);
            while (m.Song == null) { now += .05; m.Update(true); }
            when = SongFor.Feast; double from = now; while (m.Song == null || m.Song.For != SongFor.Feast) { now += .05; m.Update(true); } Assert.Less(now - from, 85, "at the end of a part, and a rest");
        }

        [Test]
        public void TheSongWaitsForAGameThatStoodStill()
        {
            double now = 0; var L = new List<Played>(); bool hushed = false; var m = new Minstrel(3) { Now = () => now, Send = L.Add, Hush = () => hushed = true }; for (; now < 20; now += .05) m.Update(true);
            double gap = L[L.Count - 1].At; now += 6; int n = L.Count; m.Update(true); Assert.Greater(L[n].At, now); Assert.Less(L[n].At, now + .1); Assert.Less(L.Count - n, 40, "no heap of notes at once");
            m.Update(false); Assert.IsTrue(hushed); Assert.IsNull(m.Song); n = L.Count; for (int k = 0; k < 100; k++, now += .05) m.Update(false); Assert.AreEqual(n, L.Count);
        }

        // step U927: what the game says to the finger is played on the same instruments, in the key of the song
        [Test]
        public void TheSignsAreInTheKeyOfTheSong()
        {
            var rig = new SceneRig(); double now = 0; var got = new List<Played>(); int five = 0; var keys = new HashSet<int>();
            for (int seed = 0; seed < 12; seed++)
            {
                var m = new Minstrel(seed) { Now = () => now, For = () => (SongFor)(seed % 4) }; for (now = 0; m.Song == null; now += .1) m.Update(true); var s = new Sound(rig.land, rig.lands, seed) { Songs = m, Ring = got.Add, Now = () => now, Tone = (f, d, v, t, to, w) => Assert.Fail("a sign of the page") };
                var whole = Minstrel.Arrange(m.Song, new Random(seed)); int low = Class(whole.Notes.Last(p => p.By == Instrument.Bass)); Assert.IsTrue(low == whole.Tonic || (low + 3) % 12 == whole.Tonic, m.Song.Name); keys.Add(m.Tonic);
                foreach (var sign in new Action[] { s.Tap, s.Pop, s.Cell, s.Ok, s.Bad, s.Coin, s.Done, s.Hello, s.Found, s.Fanfare, s.Wish }) { got.Clear(); now += 1; sign(); Assert.Greater(got.Count, 0); foreach (var p in got) { Assert.That(p.Loud, Is.InRange(.1f, 1.1f)); Assert.That(p.At, Is.InRange(0, 1.3)); if (p.By == Instrument.Drum) continue; int q = (Class(p) - m.Tonic + 12) % 12; Assert.Contains(q, new[] { 0, 2, 4, 7, 9 }); five++; } }
            }
            Assert.Greater(five, 200); Assert.Greater(keys.Count, 4);
            int Class(Played p) => ((int)Math.Round(69 + 12 * Math.Log(p.F / 440, 2)) + 120) % 12;
        }

        [Test]
        public void TheWholeIsLouderButNeverRough()
        {
            double Top(float gain, double vol) { var s = new Synth(RATE) { Gain = gain }; s.Tone(500, .3, vol, "sine", 0, 0); var a = new float[RATE / 2]; s.Render(a, 1); return a.Max(x => Math.Abs(x)); }
            Assert.AreEqual(2.4 * Top(1, .05), Top(2.4f, .05), .01); Assert.Less(Top(2.4f, 1), .85);
        }
    }
}
