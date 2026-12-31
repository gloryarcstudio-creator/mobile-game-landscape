// The tunes of the campaign (step U925), written for this game: three for the day, two for the evening, one for the rain and one for the festival. A part is a
// line of chords, a bar each (two chords share it), and a melody: a note is its name and octave and, after a colon, how many beats it lasts (one if it
// is not said), "-" is a rest, "|" ends a bar. A part named after another one ends differently: only its last bars are given. Core/Minstrel plays them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public enum SongFor { Day, Evening, Rain, Feast }

    public sealed class Song
    {
        public struct Tone { public int Midi; public double At, Long; }      // At: beats from the beginning of the part
        public sealed class Chord { public int Root, Bass; public int[] Of; public double At, Long; public bool Has(int midi) => Array.IndexOf(Of, (midi - Root + 120) % 12) >= 0; }
        public sealed class Part { public int Bars; public readonly List<Tone> Tune = new List<Tone>(); public readonly List<Chord> Chords = new List<Chord>(); }

        public string Name, Form; public SongFor For; public int Beats; public double Tempo; public Instrument[] Leads; public Instrument Second; public string[] Ways; public bool Beat; public int Joined;      // Ways: how the guitar goes with it, Beat: with shaker and drum, Joined: how many of the others play from the beginning
        public readonly Dictionary<char, Part> Parts = new Dictionary<char, Part>();
    }

    public static class Songbook
    {
        public static readonly Song[] ALL =
        {
            Of("Тихая бухта", SongFor.Day, 4, 92, "AaBa", new[] { Instrument.Kalimba, Instrument.Marimba, Instrument.Flute }, Instrument.Flute, true, new[] { "b2342432", "b1324231", "b.24.234" },
                ("A", "G|D/F#|Em7|C|G|D/F#|C|D", "B4:.5 D5:.5 G5:1.5 F#5:.5 E5|D5:1.5 E5:.5 D5 A4|B4:.5 D5:.5 E5:1.5 D5:.5 B4|C5 B4:.5 A4:.5 G4 -|B4:.5 D5:.5 G5:1.5 A5:.5 G5|F#5 E5:.5 D5:.5 A5:2|G5 E5:.5 C5:.5 E5 D5|A4 B4:.5 A4:.5 F#4 D5"),
                ("aA", "C|D7 G", "G5 E5:.5 C5:.5 E5 D5|A4 C5:.5 A4:.5 G4:2"),
                ("B", "Em|Bm|C|G/B|Am7|D|C|D", "G5 F#5:.5 E5:.5 B5:2|A5 F#5:.5 D5:.5 F#5:2|E5 F#5:.5 G5:.5 A5 G5|D5:3 -|C5 D5:.5 E5:.5 G5 E5|F#5 E5:.5 D5:.5 A4 D5|E5 D5:.5 C5:.5 B4 A4|A4 B4:.5 C5:.5 D5:2")),
            Of("Лодки у причала", SongFor.Day, 3, 122, "ABA", new[] { Instrument.Reed, Instrument.Marimba, Instrument.Flute }, Instrument.Kalimba, true, new[] { "b.3.4.", "b12432", "b.*.*." },
                ("A", "D|F#m|G|D|Em|Em|A7|A7|D|F#m|G|D|Em|A7|D|D", "F#5:2 E5|A5:2 F#5|B5 A5 G5|F#5:3|G5:2 F#5|E5 F#5 G5|E5:3|- C#5 E5|F#5:2 E5|A5:2 F#5|B5 D6 B5|A5:3|G5 F#5 E5|C#5:2 E5|D5:3|-:3"),
                ("B", "G|G|D|D|Em|A7|D|D7|G|G|F#m|Bm|Em|A7|D|D", "B5:2 A5|G5:2 B5|A5:2 F#5|D5:3|E5 F#5 G5|A5 G5 E5|F#5:3|- F#5 A5|B5:2 A5|B5 C#6 D6|C#6:2 A5|B5:3|G5 F#5 G5|E5:2 C#5|D5:3|-:3")),
            Of("Мастерская", SongFor.Day, 4, 102, "AaBa", new[] { Instrument.Marimba, Instrument.Kalimba, Instrument.Reed }, Instrument.Kalimba, true, new[] { "b.*2.*4.", "b.2*.24.", "b2.43.42" },
                ("A", "C|F|C|G|Am|F|C|G", "G5:.5 E5:.5 G5:.5 A5 G5:.5 E5|C5:.5 D5:.5 F5:.5 A5 F5:.5 D5|E5:.5 D5:.5 C5:.5 E5 G5:.5 E5|D5:1.5 B4:.5 D5:2|A5:.5 G5:.5 E5:.5 C5 E5:.5 A5|G5:.5 F5:.5 A5:.5 C6 A5:.5 F5|G5:.5 E5:.5 C5:.5 E5 G5:.5 E5|D5 E5:.5 D5:.5 G5:2"),
                ("aA", "G|C", "G5:.5 F5:.5 D5:.5 B4 D5:.5 F5|E5 D5:.5 C5:.5 C5:2"),
                ("B", "F|G|Em|Am|Dm|G|C|G", "C6:1.5 A5:.5 F5 A5|B5:1.5 G5:.5 D5 G5|G5 B5:.5 G5:.5 E5:2|A5 G5:.5 E5:.5 C5:2|D5:.5 F5:.5 A5 G5:.5 F5:.5 D5|B4:.5 D5:.5 G5 F5:.5 D5:.5 B4|C5:.5 E5:.5 G5 E5 C5|D5 E5:.5 F5:.5 G5:2")),
            Of("Окна светятся", SongFor.Evening, 4, 68, "AaBa", new[] { Instrument.Flute, Instrument.Kalimba, Instrument.Celesta }, Instrument.Reed, false, new[] { "b1234232", "b1243421", "b.12.432" },
                ("A", "Fmaj7|G6|Em7|Am7|Dm7|G7|Cmaj7|E7", "C5 E5 A5:1.5 G5:.5|G5 E5:.5 D5:.5 E5:2|D5 E5:.5 G5:.5 B4:2|C5:1.5 B4:.5 A4:2|A4:.5 C5:.5 F5:1.5 E5:.5 D5|D5:.5 E5:.5 F5 D5 B4|E5 D5:.5 C5:.5 G4:2|G#4 B4 E5:2"),
                ("aA", "Fmaj7|Am", "A4 C5 E5 D5:.5 C5:.5|A4:4"),
                ("B", "C|G/B|Am7|Em7|Fmaj7|C/E|Dm7|E7", "G5:1.5 E5:.5 G5:2|D5 G5:.5 A5:.5 B5:2|C6 B5:.5 A5:.5 E5:2|G5 E5 D5:2|A5 G5:.5 F5:.5 C5 E5|G5 E5 C5:2|D5:.5 E5:.5 F5 A5 F5|E5:2 G#5 B5")),
            Of("Звёзды над проливом", SongFor.Evening, 3, 78, "AA", new[] { Instrument.Celesta, Instrument.Flute, Instrument.Kalimba }, Instrument.Celesta, false, new[] { "b12432", "b.2.4.", "b13423" },
                ("A", "F|C/E|Dm|Bb|F/A|Gm7|C7|F|Bb|F/A|Gm7|C|Dm|Bb|C7|F", "A5:2 C6|G5:2 E5|F5 G5 A5|D5:3|C5 F5 A5|Bb5:2 A5|G5 A5 E5|F5:3|D6:2 C6|A5:2 F5|Bb5 A5 G5|E5:2 G5|F5 E5 D5|Bb4 D5 F5|E5 G5 E5|F5:3")),
            Of("Дождь по крыше", SongFor.Rain, 4, 64, "AaBa", new[] { Instrument.Kalimba, Instrument.Celesta, Instrument.Flute }, Instrument.Flute, false, new[] { "b..2.4.3", "b.2..4.3", "b...2.4." },
                ("A", "Cadd9|Em7|Fmaj7|G|Am7|Em7|Fmaj7|G", "E5:.5 G5:.5 - D5:.5 E5:.5 -|B4:.5 D5:.5 G5 -:2|A4:.5 C5:.5 E5 G5:.5 E5:.5 C5|D5:3 -|C5:.5 E5:.5 - G5:.5 A5:.5 -|G5 E5:.5 D5:.5 B4:2|C5:.5 A4:.5 C5 E5 D5|B4 D5 G4:2"),
                ("aA", "Fmaj7|G C", "C5:.5 A4:.5 C5 E5 D5|D5 B4 C5:2"),
                ("B", "Fmaj7|G|Em7|Am7|Dm7|G|C|C", "A5:1.5 G5:.5 E5:2|D5 E5:.5 G5:.5 -:2|B5 G5 E5:2|C5:.5 E5:.5 A5 -:2|F5 E5:.5 D5:.5 A4:2|B4 D5 F5 D5|E5:3 -|-:4")),
            Of("Праздник на площади", SongFor.Feast, 4, 126, "AaBa", new[] { Instrument.Reed, Instrument.Marimba, Instrument.Reed }, Instrument.Marimba, true, new[] { "b.*.f.*.", "b*.*f*.*", "b.**f.**" },
                ("A", "A|A|D|A|A|F#m|E|E", "E5:.5 A5:.5 A5:.5 B5:.5 C#6 A5|E5:.5 A5:.5 C#6:.5 B5:.5 A5 E5|F#5:.5 A5:.5 D6:.5 C#6:.5 B5 A5|C#6:.5 B5:.5 A5:.5 F#5:.5 E5:2|E5:.5 A5:.5 A5:.5 B5:.5 C#6 A5|A5:.5 B5:.5 C#6:.5 A5:.5 F#5 A5|G#5:.5 A5:.5 B5:.5 G#5:.5 E5 F#5:.5 G#5:.5|B5 G#5 E5:2"),
                ("aA", "D|E|A|A", "F#5:.5 A5:.5 D6:.5 A5:.5 F#5 A5|B5:.5 G#5:.5 E5:.5 G#5:.5 B5 D6|C#6:.5 B5:.5 A5:.5 G#5:.5 A5 E5|A5:2 -:2"),
                ("B", "D|A|E|A|D|A|Bm|E", "D6 A5:.5 B5:.5 D6 A5|C#6 A5:.5 B5:.5 C#6 A5|B5:.5 C#6:.5 B5:.5 G#5:.5 E5 G#5|A5 C#6 A5:2|D6:.5 C#6:.5 B5:.5 A5:.5 F#5 D6|C#6:.5 B5:.5 A5:.5 F#5:.5 E5 A5|B5 D6 C#6 B5|G#5:.5 A5:.5 B5:.5 G#5:.5 E5:2")),
        };

        // step U1194: what is sung in the people's hall: the moon, the dance, the sea; one part or two of a song, the accordion leads
        public static readonly Song[] CONCERT = { Brief(ALL[0], "a", Instrument.Flute), Brief(ALL[6], "Aa", Instrument.Marimba), Brief(ALL[1], "A", Instrument.Flute) };
        static Song Brief(Song s, string form, Instrument second) { var q = new Song { Name = s.Name, For = s.For, Beats = s.Beats, Tempo = s.Tempo, Form = form, Leads = new[] { Instrument.Reed, Instrument.Reed, Instrument.Flute }, Second = second, Beat = s.Beat, Ways = s.Ways, Joined = 1 }; foreach (var p in s.Parts) q.Parts[p.Key] = p.Value; return q; }

        static Song Of(string name, SongFor when, int beats, double tempo, string form, Instrument[] leads, Instrument second, bool beat, string[] ways, params (string key, string chords, string tune)[] parts)
        {
            var s = new Song { Name = name, For = when, Beats = beats, Tempo = tempo, Form = form, Leads = leads, Second = second, Beat = beat, Ways = ways };
            foreach (var (key, chords, tune) in parts)
            {
                string[] c = chords.Split('|'), t = tune.Split('|'); if (c.Length != t.Length) throw new ArgumentException(name + ", " + key + ": " + c.Length + " bars of chords, " + t.Length + " of the tune");
                var p = new Song.Part(); int first = 0; if (key.Length > 1) { var of = s.Parts[key[1]]; first = of.Bars - c.Length; foreach (var q in of.Tune) if (q.At < first * beats) p.Tune.Add(q); foreach (var q in of.Chords) if (q.At < first * beats) p.Chords.Add(q); }
                p.Bars = first + c.Length;
                for (int k = 0; k < c.Length; k++)
                {
                    double at = (first + k) * beats; var two = c[k].Split(' '); for (int n = 0; n < two.Length; n++) { var q = Read(two[n]); q.At = at + n * beats / (double)two.Length; q.Long = beats / (double)two.Length; p.Chords.Add(q); }
                    foreach (string word in t[k].Split(' ')) { int cut = word.IndexOf(':'); double lasts = cut < 0 ? 1 : double.Parse(word.Substring(cut + 1), System.Globalization.CultureInfo.InvariantCulture); string note = cut < 0 ? word : word.Substring(0, cut); if (note != "-") p.Tune.Add(new Song.Tone { Midi = Pitch(note), At = at, Long = lasts }); at += lasts; }
                    if (Math.Abs(at - (first + k + 1) * beats) > 1e-9) throw new ArgumentException(name + ", " + key + ": bar " + (k + 1) + " lasts " + (at - (first + k) * beats));
                }
                s.Parts[key[0]] = p;
            }
            return s;
        }

        const string NAMES = "C D EF G A B";
        static int Class(string s, ref int at) { int k = NAMES.IndexOf(s[at++]); if (k < 0) throw new ArgumentException(s); if (at < s.Length && s[at] == '#') { at++; k++; } else if (at < s.Length && s[at] == 'b') { at++; k--; } return (k + 12) % 12; }
        public static int Pitch(string s) { int at = 0, k = Class(s, ref at); return k + 12 * (s[at] - '0' + 1); }
        public static Song.Chord Read(string s)
        {
            int at = 0; var c = new Song.Chord { Root = Class(s, ref at) }; int slash = s.IndexOf('/'); string kind = slash < 0 ? s.Substring(at) : s.Substring(at, slash - at); c.Bass = c.Root; if (slash > 0) { int b = slash + 1; c.Bass = Class(s, ref b); }
            c.Of = kind switch { "" => new[] { 0, 4, 7 }, "m" => new[] { 0, 3, 7 }, "7" => new[] { 0, 4, 7, 10 }, "maj7" => new[] { 0, 4, 7, 11 }, "m7" => new[] { 0, 3, 7, 10 }, "6" => new[] { 0, 4, 7, 9 }, "add9" => new[] { 0, 2, 4, 7 }, _ => throw new ArgumentException(s) }; return c;
        }
        public static double Hertz(double midi) => 440 * Math.Pow(2, (midi - 69) / 12);
    }
}
