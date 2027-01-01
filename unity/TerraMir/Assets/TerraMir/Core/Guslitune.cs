// Step U1244 «Сыграть на гуслях»: the player plays one of the game's own tunes (Core/Songbook) on a small table harp. The tune waits for the finger: the string that comes next shines, those after it hang over theirs as far off as they are
// in time. Every string that is touched sounds; the right one takes the tune a step further, and then the accompaniment goes along at the pace at which it is played: a guitar, a drum, later a flute. Without a tune one plays as one likes.
// What is danced to it, and where, is Core/Songlawn.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Guslitune
    {
        public struct Step { public int String, Midi; public double At, Long; }                // At: beats from the beginning
        public const int LEAST = 9;                                                             // so many strings at least
        public readonly Song Song; public readonly int[] Strings; public readonly Step[] Steps; public readonly List<Song.Chord> Chords = new List<Song.Chord>(); public readonly double Beats;
        public string Name => Song.Name;

        // the tune of a song: its first part twice, the second time with the other ending; of those in three the first part, which is long enough
        public static readonly Guslitune[] ALL = Array.ConvertAll(Songbook.ALL, s => new Guslitune(s, s.Parts.ContainsKey('a') ? "Aa" : "A"));
        // what it is like, for the line under its name
        static readonly string[] MOODS = { "Спокойная, для тихого дня", "Плавный вальс", "Бодрая, для работы", "Тихая, для вечера", "Медленный вальс", "Неторопливая, как дождь", "Весёлая плясовая" };
        public string Mood => MOODS[Array.IndexOf(ALL, this)];
        // three in a bar are danced in pairs, a slow one is a ring hand in hand, to a quick one everybody dances as they like
        public enum Kind { Waltz, Ring, Jig } public Kind Dance => Song.Beats == 3 ? Kind.Waltz : Song.Tempo < 95 ? Kind.Ring : Kind.Jig;

        public Guslitune(Song s, string form)
        {
            Song = s; var all = new List<Song.Tone>(); double at = 0; foreach (char key in form) { var p = s.Parts[key]; foreach (var n in p.Tune) all.Add(new Song.Tone { Midi = n.Midi, At = at + n.At, Long = n.Long }); foreach (var c in p.Chords) Chords.Add(new Song.Chord { Root = c.Root, Bass = c.Bass, Of = c.Of, At = at + c.At, Long = c.Long }); at += p.Bars * s.Beats; }
            Beats = at; int low = 999, high = 0; var used = new HashSet<int>(); foreach (var n in all) { low = Math.Min(low, n.Midi); high = Math.Max(high, n.Midi); used.Add(n.Midi % 12); }
            var strings = new List<int>(); for (int m = low; m <= high; m++) if (used.Contains(m % 12)) strings.Add(m); for (int e = 0; strings.Count < LEAST; e++) { int m = e % 2 == 0 ? strings[0] - 1 : strings[strings.Count - 1] + 1; while (!used.Contains(m % 12)) m += e % 2 == 0 ? -1 : 1; strings.Insert(e % 2 == 0 ? 0 : strings.Count, m); }
            Strings = strings.ToArray(); Steps = new Step[all.Count]; for (int k = 0; k < Steps.Length; k++) Steps[k] = new Step { String = strings.IndexOf(all[k].Midi), Midi = all[k].Midi, At = all[k].At, Long = all[k].Long };
        }
        public Song.Chord Sounding(double beat) { var c = Chords[0]; foreach (var q in Chords) if (q.At <= beat + 1e-9) c = q; return c; }
    }

    // what has been played so far: each tune, and whether without a wrong string
    public sealed class Tunebook
    {
        public int Played { get; private set; } public int Clean { get; private set; }
        static int Bits(int b) { int n = 0; for (; b != 0; b &= b - 1) n++; return n; }
        public int Count => Bits(Played); public int Stars => Bits(Clean); public bool Has(int k) => (Played >> k & 1) != 0; public bool Star(int k) => (Clean >> k & 1) != 0;
        // true: something is new
        public bool Note(int k, bool clean) { int p = Played, c = Clean; Played |= 1 << k; if (clean) Clean |= 1 << k; return p != Played || c != Clean; }
        // the one that is offered first: that was never played, then that had a slip
        public int Next(Func<int, bool> fits = null) { foreach (int want in new[] { 0, 1, 2 }) for (int k = 0; k < Guslitune.ALL.Length; k++) if ((want == 2 || (want == 0 ? !Has(k) : !Star(k))) && (want > 0 || fits == null || fits(k))) return k; return 0; }
        public string Saved => Played.ToString(CultureInfo.InvariantCulture) + "," + Clean.ToString(CultureInfo.InvariantCulture);
        public static Tunebook Read(string s) { var q = (s ?? "").Split(','); int all = (1 << Guslitune.ALL.Length) - 1; var b = new Tunebook(); if (q.Length == 2 && int.TryParse(q[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int p) && int.TryParse(q[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int c)) { b.Played = p & all; b.Clean = c & p & all; } return b; }
    }

    public sealed class Gusliplay
    {
        public static readonly int[] FREE = { 62, 64, 67, 69, 71, 74, 76, 79, 81, 83, 86 };      // without a tune: five tones of the octave, whatever is touched goes together
        public const double QUICK = .26, SLOW = 1.35, REST = 3.2, CHEER = 4.5, CLAPS = 9, EASY = 1.12;       // seconds a beat; so long nothing is touched before the dancers stop; how long they jump for joy at the end and how long they clap; at first a little slower than the song is played by the band
        public readonly Guslitune Tune; public readonly int[] Strings; public readonly double[] Rings;      // Rings: how much each string still trembles, 0…1
        public int At { get; private set; } public int Slips { get; private set; } public int Plucks { get; private set; } public double Pace { get; private set; } public double Mood { get; private set; } = .12; public double Beat { get; private set; } public double Since { get; private set; } = 99; public double Over { get; private set; } = -1;
        public int Wrong { get; private set; } = -1; public double WrongT { get; private set; } = 99;      // the string that was not the right one, and how long ago
        public Action<Played> Send = p => { };                                                   // At: seconds from now
        double upto, gap; int drum; int[] hold; readonly Random dice = new Random(1244);
        public Gusliplay(Guslitune tune) { Tune = tune; Strings = tune != null ? tune.Strings : FREE; Rings = new double[Strings.Length]; Pace = tune != null ? 60 / tune.Song.Tempo * EASY : .52; }
        // step U1245: a tune of the player's own, which the neighbours have by heart: it goes by itself, and one may play along
        public readonly Owntune Told; double told; int toldAt, chord = -1; double chordAt; public Gusliplay(Owntune own) : this((Guslitune)null) { Told = own; Pace = own.Pace; Mood = .45; }
        public Guslitune.Kind Dance => Tune != null ? Tune.Dance : Told != null && Pace > .62 ? Guslitune.Kind.Ring : Guslitune.Kind.Jig;
        public bool Free => Tune == null && Told == null; public bool Ended => Over >= 0; public int Next => Tune == null || Ended || At >= Tune.Steps.Length ? -1 : Tune.Steps[At].String;
        public double Part => Free ? 0 : Ended ? 1 : Told != null ? Math.Min(1, told / Math.Max(.1, Told.Long)) : At / (double)Tune.Steps.Length; public bool Clean => Slips == 0;
        // whether somebody dances to it just now
        public bool Goes => Ended ? Over < CHEER : Since < REST;

        // a string is touched; swept: the finger came over it from the next one. True: it was the one that was waited for
        public bool Pluck(int s, bool swept = false)
        {
            if (s < 0 || s >= Strings.Length) return false; Rings[s] = 1; Plucks++; bool right = s == Next; double f = Songbook.Hertz(Strings[s]), side = (s / (double)(Strings.Length - 1) - .5) * .7;
            Send(new Played { By = Instrument.Gusli, F = f, Long = 3.5, Loud = (float)((right ? .95 : swept ? .55 : .7) * (.94 + .12 * dice.NextDouble())), Side = (float)side });
            if (Told != null) return true; if (Free) { double d = Since; if (d > .12 && d < 1.3) { double b = d < .4 ? .5 : 1; Pace += (Math.Max(QUICK, Math.Min(.8, d / b)) - Pace) * .18; } Mood += (1 - Mood) * (swept ? .012 : .045); Since = 0; return true; }
            if (Ended) return false; if (!right) { if (!swept && Since > .09) { Slips++; Wrong = s; WrongT = 0; Mood = Math.Max(.05, Mood - .05); } return false; }
            var step = Tune.Steps[At]; if (At > 0) { var was = Tune.Steps[At - 1]; double beats = step.At - was.At, took = gap / beats; if (took < SLOW * 1.6) Pace += (Math.Max(QUICK, Math.Min(SLOW, took)) - Pace) * Math.Min(.6, .28 * beats + .12); }
            At++; gap = Since = 0; Mood += (1 - Mood) * .075; double end = At < Tune.Steps.Length ? Tune.Steps[At].At : Tune.Beats; Along(step.At, end); upto = end; if (At == Tune.Steps.Length) { Over = 0; Close(); } return true;
        }

        // the others go along from this beat to the next note: what the guitar has to play there, the drum, and from the middle on the flute under the tune
        void Along(double from, double to)
        {
            var s = Tune.Song; string way = s.Ways[0]; double slot = s.Beats / (double)way.Length, half = Tune.Beats / 2; bool full = from >= half - 1e-9;
            for (int n = (int)Math.Ceiling(from / slot - 1e-9); n * slot < to - 1e-9; n++)
            {
                double b = n * slot, late = (b - from) * Pace + .004; int q = n % way.Length; var c = Tune.Sounding(b); hold = Minstrel.Voicing(c, hold); char what = way[q]; double loud = q == 0 ? .58 : .42;
                if (what == 'b') Give(Instrument.Guitar, Minstrel.Low(c.Bass, 40), late, s.Beats * .95, loud, -.3); else if (what == 'f') Give(Instrument.Guitar, Minstrel.Low((c.Root + c.Of[c.Of.Length > 2 ? 2 : 1]) % 12, 40), late, 1.5, loud, -.3); else if (what == '*') for (int k = 0; k < 4; k++) Give(Instrument.Guitar, hold[k], late + k * .018, .7, loud * .6, -.34 + .05 * k); else if (what != '.') Give(Instrument.Guitar, hold[what - '1'], late, 2, loud * .85, -.3);
                if (q == 0 && full) Give(Instrument.Bass, Minstrel.Low(c.Bass, 33), late, s.Beats * .9, .62, 0);
                if (!s.Beat || Mood < .30) continue; bool on = Math.Abs(b % 1) < 1e-9; int beat = (int)Math.Floor(b % s.Beats + 1e-9); if (on && beat == 0) Give(Instrument.Drum, 43, late, .4, .50, .1); if (on && (s.Beats == 3 ? beat > 0 : beat % 2 == 1)) Give(Instrument.Tambourine, 60, late, .2, s.Beats == 3 ? .34 : .58, .5);
            }
            if (full && to - from >= 1 - 1e-9 && Minstrel.Under(Tune.Sounding(from), Tune.Steps[At - 1].Midi) is int u && u > 0) Give(s.Second == Instrument.Reed || s.Second == Instrument.Flute ? s.Second : Instrument.Flute, u, .01, (to - from) * .95, .30, .45);
        }
        // the next notes of a tune of one's own, a chord and a bass where two beats have gone by, a drum and a tambourine under them
        void Retold(double dt)
        {
            double was = Beat; told += dt; for (; toldAt < Told.Notes.Count && Told.Notes[toldAt].At <= told; toldAt++)
            {
                var n = Told.Notes[toldAt]; Rings[n.String] = 1; Since = 0; Mood += (1 - Mood) * .05; Send(new Played { By = Instrument.Gusli, F = Songbook.Hertz(FREE[n.String]), Long = 3.5, Loud = (float)(.86 + .12 * dice.NextDouble()), Side = (float)((n.String / (double)(FREE.Length - 1) - .5) * .7) });
                if (chord >= 0 && n.At - chordAt < Pace * 1.9) continue; chord = Told.ChordAt(n.At, n.At + Pace * 2, chord); chordAt = n.At; int root = Owntune.CHORDS[chord][0]; Give(Instrument.Bass, Minstrel.Low(root, 33), .004, 2, .55, 0); for (int k = 0; k < 4; k++) Give(Instrument.Guitar, Minstrel.Low((root + Owntune.CHORDS[chord][k % 3 + 1]) % 12, k < 3 ? 50 + k * 4 : 62), .006 + k * .022, 2, .34, -.3);
            }
            if (told > Told.Long + .9) { Over = 0; return; } Beat += dt / Pace; if (Since < 1.6 && Math.Floor(Beat) > Math.Floor(was)) { drum++; if (drum % 2 == 1) Give(Instrument.Drum, 43, 0, .4, .36, .1); else Give(Instrument.Tambourine, 60, 0, .2, .38, .5); }
        }
        void Close() { var c = Tune.Sounding(Tune.Beats - .01); var v = Minstrel.Voicing(c, hold); Give(Instrument.Bass, Minstrel.Low(c.Root, 33), .02, 4, .7, 0); Give(Instrument.Guitar, Minstrel.Low(c.Root, 40), .02, 5, .6, -.3); double late = Math.Min(1.1, Pace); for (int k = 0; k < 4; k++) Give(Instrument.Guitar, v[k] + 12, late + k * Pace * .25, 5, .45, -.3 + .1 * k); Give(Instrument.Celesta, v[3] + 12, late + Pace, 4, .5, .3); }
        void Give(Instrument by, double midi, double late, double beats, double loud, double side) => Send(new Played { By = by, F = Songbook.Hertz(midi), At = late + dice.NextDouble() * .005, Long = beats * Pace, Loud = (float)(loud * (.95 + .1 * dice.NextDouble())), Side = (float)side });

        public void Update(double dt)
        {
            Since += dt; gap += dt; WrongT += dt; for (int k = 0; k < Rings.Length; k++) Rings[k] = Rings[k] < .01 ? 0 : Rings[k] * Math.Exp(-dt / (.55 + .5 * (1 - k / (double)Rings.Length)));
            if (Ended) { Over += dt; Beat += dt / Pace; return; }
            if (Told != null) { Retold(dt); return; }
            if (Since > REST) Mood = Math.Max(.12, Mood - dt * .05);
            // the beat of the dancers: on at the pace of the one who plays, but not past the note that is waited for; behind it they hurry a little
            if (Free) { if (Since < 1.5) { double was = Beat; Beat += dt / Pace; if (Mood > .35 && Math.Floor(Beat) > Math.Floor(was)) { drum++; if (drum % 2 == 1) Give(Instrument.Drum, 43, 0, .4, .40, .1); else Give(Instrument.Tambourine, 60, 0, .2, .42, .5); } } return; }
            double left = upto - Beat; if (left > 0) Beat = Math.Min(upto, Beat + dt / Pace * (left > 1.5 ? 2 : left > .9 && At > 1 ? 1.25 : 1));
        }
    }
}
