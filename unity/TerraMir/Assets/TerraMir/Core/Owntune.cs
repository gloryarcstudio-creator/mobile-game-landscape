// Step U1245 «Ваша мелодия»: what the player plays without a tune (Core/Guslitune, FREE) can be kept. The neighbours play it back on the lawn (Gusliplay.Told), with a guitar and a bass under it, and the traveller at the inn has it among
// his tunes (Core/Homely). Only what was touched and when is kept; its name comes from a list and can be changed. At most MOST of them.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TerraMir.Core
{
    public sealed class Owntune
    {
        public struct Note { public int String; public double At; }                        // At: seconds from its beginning
        public const int LEAST = 6, NOTES = 160; public const double LONGEST = 45, TICK = .02, REST = 4;      // fewer notes are no tune; the longest pause is made so short
        public static readonly string[] NAMES = { "У ручья", "Ветер с моря", "Первая звезда", "Тёплый вечер", "Солнечный зайчик", "Зелёный луг", "Дорога домой", "Лёгкий шаг", "Облака", "Ракушка", "Для соседей", "Доброе утро" };
        public readonly List<Note> Notes = new List<Note>(); public int Named;
        public string Name => NAMES[Named]; public double Long => Notes.Count == 0 ? 0 : Notes[Notes.Count - 1].At;
        public bool Full => Notes.Count >= NOTES || Long >= LONGEST; public bool Worth => Notes.Count >= LEAST;

        // a string is touched, so long after the one before; false: there is no more room
        public bool Add(int s, double since)
        {
            if (Full || s < 0 || s >= Gusliplay.FREE.Length) return false; Notes.Add(new Note { String = s, At = Notes.Count == 0 ? 0 : Long + Math.Round(Math.Max(0, Math.Min(REST, since)) / TICK) * TICK }); return true;
        }

        // the pace its dancers keep: seconds a beat, from how far its notes are apart (rather of the long ones than of the short)
        public double Pace
        {
            get
            {
                var gaps = new List<double>(); for (int k = 1; k < Notes.Count; k++) { double d = Notes[k].At - Notes[k - 1].At; if (d > .14 && d < 1.6) gaps.Add(d); } if (gaps.Count == 0) return .55; gaps.Sort(); double b = gaps[gaps.Count * 3 / 5]; while (b < .36) b *= 2; while (b > .95) b /= 2; return b;
            }
        }

        // the chord that goes with so many of these notes: of the four of G major that have no fourth and no seventh against the five tones; root, and its tones from there
        public static readonly int[][] CHORDS = { new[] { 7, 0, 4, 7 }, new[] { 4, 0, 3, 7 }, new[] { 0, 0, 4, 7 }, new[] { 2, 0, 5, 7 } };
        public int ChordAt(double from, double to, int was)
        {
            int best = 0; double good = -1e9; for (int c = 0; c < CHORDS.Length; c++)
            {
                double g = c == 0 ? .3 : 0; if (c == was) g -= .9; foreach (var n in Notes) { if (n.At < from - 1e-9 || n.At >= to) continue; int tone = ((Gusliplay.FREE[n.String] - CHORDS[c][0]) % 12 + 12) % 12; double w = n.At - from < .05 ? 2 : 1; g += Array.IndexOf(CHORDS[c], tone, 1) > 0 ? w : -w * .8; } if (g > good) { good = g; best = c; }
            }
            return best;
        }

        // "name:" and for each note its string and the pause before it
        const string SIGNS = "0123456789abcdefghijklmnopqrstuvwxyz";
        public string Saved { get { var b = new StringBuilder(); b.Append(Named.ToString(CultureInfo.InvariantCulture)).Append(':'); double was = 0; foreach (var n in Notes) { int t = (int)Math.Round((n.At - was) / TICK); was = n.At; b.Append(SIGNS[n.String]).Append(SIGNS[t / 36]).Append(SIGNS[t % 36]); } return b.ToString(); } }
        public static Owntune Read(string s)
        {
            int at = s?.IndexOf(':') ?? -1; if (at < 1 || (s.Length - at - 1) % 3 != 0 || !int.TryParse(s.Substring(0, at), NumberStyles.None, CultureInfo.InvariantCulture, out int name) || name >= NAMES.Length) return null;
            var t = new Owntune { Named = name }; for (int k = at + 1; k < s.Length; k += 3) { int n = SIGNS.IndexOf(s[k]), a = SIGNS.IndexOf(s[k + 1]), b = SIGNS.IndexOf(s[k + 2]); if (n < 0 || a < 0 || b < 0 || !t.Add(n, (a * 36 + b) * TICK)) return null; } return t.Worth ? t : null;
        }
    }

    // those that are kept, the oldest first
    public sealed class Ownbook
    {
        public const int MOST = 4; public readonly List<Owntune> All = new List<Owntune>(); public bool Full => All.Count >= MOST;
        // false: there is no room, or it is too short. It gets a name nobody has yet
        public bool Keep(Owntune t) { if (Full || t == null || !t.Worth || All.Contains(t)) return false; t.Named = Unused(t.Notes.Count % Owntune.NAMES.Length, 0); All.Add(t); return true; }
        int Unused(int from, int step) { for (int k = 0; k < Owntune.NAMES.Length; k++) { int n = (from + step + k) % Owntune.NAMES.Length; if (!All.Exists(t => t.Named == n)) return n; } return from; }
        public void Rename(Owntune t) { if (All.Contains(t)) t.Named = Unused(t.Named, 1); }
        public void Drop(Owntune t) => All.Remove(t);
        public string Saved => string.Join(";", All.ConvertAll(t => t.Saved));
        public static Ownbook Read(string s) { var b = new Ownbook(); foreach (string q in (s ?? "").Split(';')) if (!b.Full && Owntune.Read(q) is Owntune t && !b.All.Exists(o => o.Named == t.Named)) b.All.Add(t); return b; }
    }
}
