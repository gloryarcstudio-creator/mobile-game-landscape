// Who plays the tunes of Core/Songbook (step U925). A song is arranged anew each time: another key and another instrument for the tune, the guitar's own way
// of going with it, and with every return of the first part more of the others join in: a bass, a second voice under the long notes, strings, a shaker and
// a drum. Between the songs the valley is heard alone for a while. By day, in the evening, in the rain and at a festival other songs are sung; when that
// changes in the middle of one, it is led to its close at the end of the part.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Minstrel
    {
        const double AHEAD = 1.3, LATE = .05;          // seconds: the notes are handed over so long before they sound
        static readonly double[,] REST = { { 14, 34 }, { 16, 38 }, { 10, 24 }, { 3, 7 } };      // how long it is quiet after a song

        public Func<double> Now = () => 0; public Func<SongFor> For = () => SongFor.Day; public Action<Played> Send; public Action Hush;
        public Song Song { get; private set; }         // what is being played, or null
        public double Next { get; private set; } = 2;  // when the next song begins
        public int Tonic { get; private set; }         // the key of the song that is played or was the last one: 0 is C, 2 is D …, always a major one
        readonly Random dice; Score score; int at; double from; Song last;

        public Minstrel(int seed = 925) { dice = new Random(seed); }

        // once a frame
        public void Update(bool on)
        {
            double now = Now(); if (Held && Song != null && !asked) { Song = null; Hush?.Invoke(); } if (Held && Song == null) Next = Math.Max(Next, now + 4); if (!on) { if (Song != null) { Song = null; Hush?.Invoke(); } Next = now + 1.5; return; }
            if (Song == null) { if (now < Next) return; Begin(Choose(For()), now + .3); }
            while (at < score.Notes.Count)
            {
                var p = score.Notes[at]; if (from + p.At < now - LATE) from = now + LATE - p.At;      // the game has stood still: the song waits for it
                int k = score.Starts.IndexOf(at); if (!asked && k > 1 && k < score.Starts.Count - 1 && For() != Song.For) { at = score.Starts[score.Starts.Count - 1]; from += p.At - score.Notes[at].At; continue; }
                if (from + p.At > now + AHEAD) return; p.At += from; Send?.Invoke(p); at++;
            }
            if (now < from + score.Ends) return; int w = (int)Song.For; Song = null; Next = now + REST[w, 0] + dice.NextDouble() * (REST[w, 1] - REST[w, 0]);
        }

        // step U1194: while one looks into the people's hall only its own songs are heard, each when its number begins
        public bool Held { get => held; set { if (held == value) return; held = value; if (!held && Song != null && asked) { Song = null; Hush?.Invoke(); } } } bool held, asked;
        public void Perform(Song s) { Hush?.Invoke(); Begin(s, Now() + .15); asked = true; }
        // from the first note of it to the end of its last chord but for the ringing
        public static double Lasts(Song s) => Arrange(s, new Random(1194)).Close + 3.2;

        Song Choose(SongFor what) { var L = new List<Song>(); foreach (var s in Songbook.ALL) if (s.For == what && s != last) L.Add(s); return L.Count > 0 ? L[dice.Next(L.Count)] : last; }
        void Begin(Song s, double when) { asked = false; Song = last = s; score = Arrange(s, dice); Tonic = score.Tonic; at = 0; from = when; }

        // the notes of a song in the order they are played, where each part begins, and when the last one has died away
        public sealed class Score { public readonly List<Played> Notes = new List<Played>(); public readonly List<int> Starts = new List<int>(); public double Ends, Close; public int Tonic; }

        public static Score Arrange(Song s, Random dice)
        {
            var o = new Score(); int shift = dice.Next(5) - 2, turn = s.Joined; double t = 0; int[] was = null; Instrument lead = s.Leads[dice.Next(2)], other = s.Leads[2] != lead ? s.Leads[2] : s.Leads[1];
            string way = s.Ways[dice.Next(s.Ways.Length)], second = s.Ways[dice.Next(s.Ways.Length)]; var first = s.Parts[s.Form[0]]; var bar = new List<Played>();
            double Gauss() => dice.NextDouble() + dice.NextDouble() + dice.NextDouble() - 1.5;
            double beat = 60 / s.Tempo;
            // at: beats from the bar's beginning; the hand is never quite even
            void Play(Instrument by, double midi, double beats, double lasts, double loud, double side, double slow = 1) => bar.Add(new Played { By = by, F = Songbook.Hertz(midi + (by >= Instrument.Shaker ? 0 : shift)), At = t + beats * beat * slow + (Gauss() + 1.5) * .006, Long = lasts * beat * slow, Loud = (float)Math.Max(.05, loud * (1 + .16 * Gauss())), Side = (float)side });
            void Close() { bar.Sort((a, b) => a.At.CompareTo(b.At)); o.Notes.AddRange(bar); bar.Clear(); }

            // one bar of the guitar: b the bass, f its fifth, 1–4 the strings of the chord, * all of them
            void Guitar(Song.Part p, int k, string how, double loud, double slow)
            {
                double step = s.Beats / (double)how.Length;
                for (int n = 0; n < how.Length; n++)
                {
                    if (how[n] == '.') continue; double b = k * s.Beats + n * step; var c = Sounding(p, b); var v = Voicing(c, was); was = v; bool on = Math.Abs(b % 1) < 1e-9; double l = loud * (n == 0 ? 1 : on ? .82 : .7), ring = Math.Min(s.Beats - n * step + .3, 2.5);
                    if (how[n] == 'b') Play(Instrument.Guitar, Low(c.Bass, 40), n * step, s.Beats * .95, l, -.28, slow); else if (how[n] == 'f') Play(Instrument.Guitar, Low((c.Root + c.Of[c.Of.Length > 2 ? 2 : 1]) % 12, 40), n * step, 1.5, l * .9, -.28, slow);
                    else if (how[n] == '*') for (int q = 0; q < 4; q++) Play(Instrument.Guitar, v[q], n * step + q * .018 / beat, s.For == SongFor.Feast ? .32 : .8, l * .62, -.34 + .05 * q, slow);
                    else Play(Instrument.Guitar, v[how[n] - '1'], n * step, ring, l * .85, -.34 + .05 * (how[n] - '1'), slow);
                }
            }

            o.Starts.Add(0); int intro = s.Beats == 3 ? 4 : s.For == SongFor.Feast ? 4 : 2; for (int k = 0; k < intro; k++) { Guitar(first, k, way, .62 + .08 * k, 1); if (s.Beat && k >= intro - 2) Time(s, Play, .5); Close(); t += s.Beats * beat; }
            foreach (char key in s.Form)
            {
                var p = s.Parts[key]; o.Starts.Add(o.Notes.Count); bool bridge = key == 'B', full = turn >= 2 || turn == 1 && s.Beats == 3; int note = 0; var by = bridge ? other : lead; bool held = by == Instrument.Flute || by == Instrument.Reed;
                for (int k = 0; k < p.Bars; k++)
                {
                    double slow = k == p.Bars - 1 ? 1.05 : 1, from = k * s.Beats, to = from + s.Beats, arch = .84 + .16 * Math.Sin(Math.PI * (k + .5) / p.Bars); Guitar(p, k, bridge ? second : way, .72, slow);
                    if (turn >= 1) { foreach (var c in p.Chords) if (c.At >= from - 1e-9 && c.At < to - 1e-9) { Play(Instrument.Bass, Low(c.Bass, 33), c.At - from, Math.Min(c.Long, 2) * .92, .85, 0, slow); if (s.Beats == 4 && c.Long > 3) Play(Instrument.Bass, Low((c.Root + 7) % 12, 33), 2, 1.6, .62, 0, slow); } }
                    if (bridge || turn >= 2 && !s.Beat || s.For == SongFor.Rain) foreach (var c in p.Chords) if (c.At >= from - 1e-9 && c.At < to - 1e-9) { var v = Voicing(c, was); for (int q = 0; q < 3; q++) Play(Instrument.Strings, v[q] + (q == 0 ? 12 : 0), c.At - from, c.Long * .97, .7, -.5 + .5 * q, slow); }
                    if (s.Beat && turn >= 1) Time(s, (a, b, c, d, e, f, g) => Play(a, b, c, d, e, f, slow), full ? 1 : .75);
                    for (; note < p.Tune.Count && p.Tune[note].At < to - 1e-9; note++)
                    {
                        var m = p.Tune[note]; double b = m.At - from, loud = arch * (Math.Abs(b % 1) > 1e-9 ? .74 : b == 0 ? 1 : .88) * (m.Long >= 1.5 ? 1.05 : 1); var c = Sounding(p, m.At);
                        Play(by, m.Midi, b, m.Long * (held ? .96 : 1), loud, .22, slow);
                        if (full && m.Long >= 1 && Under(c, m.Midi) is int u && u > 0) Play(s.Second, u, b, m.Long * .95, loud * (s.Second == Instrument.Flute || s.Second == Instrument.Reed ? .42 : .5), .45, slow);
                        if (turn - s.Joined == s.Form.Length - 1 && m.Long >= 1.5 && s.For != SongFor.Feast) Play(Instrument.Celesta, m.Midi + 12, b + 1, .5, loud * .4, -.45, slow);      // a sparkle after the long notes of the last time
                    }
                    Close(); t += s.Beats * beat * slow;
                }
                turn++;
            }
            // the close: the first chord once more, broken from below, each time slower
            o.Starts.Add(o.Notes.Count); o.Close = t; var last = s.Parts[s.Form[s.Form.Length - 1]]; var home = last.Chords[last.Chords.Count - 1]; var end = Voicing(home, was); o.Tonic = (home.Root + (home.Has(home.Root + 3) ? 3 : 0) + shift + 12) % 12; Play(Instrument.Bass, Low(home.Root, 33), 0, 4, .8, 0);
            Play(Instrument.Guitar, Low(home.Root, 40), 0, 5, .72, -.28); for (int q = 0; q < 4; q++) Play(Instrument.Guitar, end[q], .5 + q * .55, 5, .6 - .05 * q, -.34 + .05 * q); Play(Instrument.Guitar, end[1] + 12, 2.9, 5, .5, -.2);
            for (int q = 0; q < 3; q++) Play(lead == Instrument.Flute || lead == Instrument.Reed ? Instrument.Celesta : lead, end[q] + 12, 3 + q * .03, 3, .5, .2); if (!s.Beat || s.Beats == 3) for (int q = 0; q < 3; q++) Play(Instrument.Strings, end[q], 0, 4, .7, -.5 + .5 * q);
            Close(); o.Ends = t + 6 * beat + 2; return o;
        }

        // shaker, drum and tambourine for one bar
        static void Time(Song s, Action<Instrument, double, double, double, double, double, double> play, double loud)
        {
            bool feast = s.For == SongFor.Feast; for (int n = 0; n < s.Beats * 2; n++) { bool on = n % 2 == 0; int b = n / 2; double l = s.Beats == 3 ? on ? b == 0 ? .5 : .8 : .3 : on ? b % 2 == 1 ? 1 : .55 : .38; play(Instrument.Shaker, 60, n * .5, .2, l * loud * .8, .5, 1); }
            play(Instrument.Drum, 43, 0, .4, .75 * loud, .08, 1); if (s.Beats == 4) { play(Instrument.Drum, 50, 2.5, .3, .42 * loud, .08, 1); if (feast) { play(Instrument.Drum, 43, 2, .4, .7 * loud, .08, 1); play(Instrument.Tambourine, 60, 1, .2, .9 * loud, .6, 1); play(Instrument.Tambourine, 60, 3, .2, loud, .6, 1); } }
        }

        static Song.Chord Sounding(Song.Part p, double b) { var c = p.Chords[0]; foreach (var q in p.Chords) if (q.At <= b + 1e-9) c = q; return c; }
        public static int Low(int pitch, int from) => from + ((pitch - from) % 12 + 12) % 12;      // the lowest one from there on

        // four strings of the chord round the middle, as near to the last hold as can be
        public static int[] Voicing(Song.Chord c, int[] was)
        {
            int[] best = null; double least = 1e9; for (int from = 50; from <= 57; from++)
            {
                if (!c.Has(from)) continue; var v = new int[4]; v[0] = from; for (int q = 1; q < 4; q++) { int m = v[q - 1] + (q == 1 ? 3 : 2); while (!c.Has(m)) m++; v[q] = m; }
                double far = Math.Abs(v[3] - 66) * .5; if (was != null) for (int q = 0; q < 4; q++) far += Math.Abs(v[q] - was[q]); if (far < least) { least = far; best = v; }
            }
            return best;
        }
        // the note of the chord a third to a sixth under the tune
        public static int Under(Song.Chord c, int midi) { for (int m = midi - 3; m >= midi - 9; m--) if (c.Has(m)) return m; return 0; }
    }
}
