// Step U1213: everybody on the island has a birthday, a day of the real calendar (Core/BirthdayFeast keeps it with them). Nobody was asked for theirs before, so the days are given out when somebody is
// seen for the first time: one after another, a day to three apart, in no order of their names. In a town that is there already the first of them is today, in a new game tomorrow; once given a day is
// kept in the save. A player who looks in a day or two late still finds the party, later than that it was held without them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // as it stands in the save: the day (month * 100 + day, 0: none yet) of the k-th resident and child; the last day given out, the last one that was kept (year * 10000 + month * 100 + day)
    [Serializable] public sealed class Calendar { public int[] who, kid; public int last, kept; }

    public sealed class Birthdays
    {
        public const int LATE = 2, GAP = 3;                                                     // days a party may be late; the longest from one to the next when they are given out
        public Func<DateTime> Clock = () => DateTime.Now;
        readonly Dictionary<int, int> day = new Dictionary<int, int>(); readonly HashSet<int> taken = new HashSet<int>(); int last, kept;
        static int Key(int k, bool kid) => k * 2 + (kid ? 1 : 0);
        static int Whole(DateTime d) => d.Year * 10000 + d.Month * 100 + d.Day;
        static DateTime Of(int whole) => new DateTime(whole / 10000, whole / 100 % 100, whole % 100);
        DateTime Today => Clock().Date;

        // whoever is there and has no day yet; novice: a new game has just begun
        public void Give(IEnumerable<(int k, bool kid)> there, bool novice)
        {
            List<(double by, int key)> fresh = null; foreach (var (k, kid) in there) if (!day.ContainsKey(Key(k, kid))) (fresh ??= new List<(double, int)>()).Add((TerraMath.Hash(k + (kid ? 700 : 0), 12.13), Key(k, kid))); if (fresh == null) return;
            fresh.Sort(); var at = Today; bool first = last == 0; if (first) kept = Whole(at.AddDays(-1)); else if (Of(last) > at) at = Of(last);
            foreach (var (by, key) in fresh)
            {
                at = at.AddDays(first ? novice ? 1 : 0 : 1 + (int)(by * 9973) % GAP); first = false; while (at.Month == 2 && at.Day == 29 || taken.Contains(at.Month * 100 + at.Day) && taken.Count < 365) at = at.AddDays(1);
                int d = at.Month * 100 + at.Day; day[key] = d; taken.Add(d); last = Whole(at);
            }
        }

        // step U1214: whose is in so many days, and it has not been held yet
        public bool In(int days, out int k, out bool kid)
        {
            var at = Today.AddDays(days); if (Whole(at) > kept) foreach (var e in day) if (e.Value == at.Month * 100 + at.Day) { k = e.Key / 2; kid = e.Key % 2 == 1; return true; } k = -1; kid = false; return false;
        }

        // month * 100 + day; 0: none yet
        public int Of(int k, bool kid) => day.TryGetValue(Key(k, kid), out int d) ? d : 0;
        // whose party is still to be held: today's, or one of the last days', the oldest first
        public bool Due(out int k, out bool kid)
        {
            for (int back = LATE; back >= 0; back--) { var at = Today.AddDays(-back); if (Whole(at) <= kept) continue; foreach (var e in day) if (e.Value == at.Month * 100 + at.Day) { k = e.Key / 2; kid = e.Key % 2 == 1; return true; } }
            k = -1; kid = false; return false;
        }
        // it was held
        public void Keep(int k, bool kid) { int d = Of(k, kid); for (int back = 0; back <= LATE; back++) { var at = Today.AddDays(-back); if (at.Month * 100 + at.Day == d) { kept = Math.Max(kept, Whole(at)); return; } } }
        // how many days until it comes, 0: it is today
        public int Until(int k, bool kid) { int d = Of(k, kid); if (d == 0) return -1; var now = Today; var at = new DateTime(now.Year, d / 100, d % 100); return (int)((at < now ? at.AddYears(1) : at) - now).TotalDays; }

        static readonly string[] MONTHS = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        // «14 мая», «14 мая, сегодня!»; empty: none yet
        public string Line(int k, bool kid) { int d = Of(k, kid), n = Until(k, kid); return d == 0 ? "" : d % 100 + " " + MONTHS[d / 100 - 1] + (n == 0 ? ", сегодня!" : n == 1 ? ", завтра" : ""); }
        // step U1215, for the list: «Сегодня, 14 мая», «Через 3 дня, 17 мая», farther than a month only the day
        public string Soon(int k, bool kid)
        {
            int d = Of(k, kid), n = Until(k, kid), t = n % 100, o = n % 10; if (d == 0) return ""; string on = d % 100 + " " + MONTHS[d / 100 - 1];
            return n == 0 ? "Сегодня, " + on : n == 1 ? "Завтра, " + on : n > 31 ? on : "Через " + n + (t >= 11 && t <= 14 ? " дней, " : o == 1 ? " день, " : o >= 2 && o <= 4 ? " дня, " : " дней, ") + on;
        }

        public Calendar Save()
        {
            if (last == 0) return null; int n = 0, m = 0; foreach (var e in day) if (e.Key % 2 == 0) n = Math.Max(n, e.Key / 2 + 1); else m = Math.Max(m, e.Key / 2 + 1); var o = new Calendar { who = new int[n], kid = new int[m], last = last, kept = kept }; foreach (var e in day) (e.Key % 2 == 0 ? o.who : o.kid)[e.Key / 2] = e.Value; return o;
        }
        public void Load(Calendar from)
        {
            day.Clear(); taken.Clear(); last = kept = 0; if (from == null || !Real(from.last) || !Real(from.kept)) return; last = from.last; kept = from.kept;
            foreach (bool kid in new[] { false, true }) { var a = kid ? from.kid : from.who; for (int k = 0; a != null && k < a.Length; k++) if (Real(20230000 + a[k])) { day[Key(k, kid)] = a[k]; taken.Add(a[k]); } }
        }
        static bool Real(int whole) { int y = whole / 10000, m = whole / 100 % 100, d = whole % 100; return y > 0 && y < 9999 && m >= 1 && m <= 12 && d >= 1 && d <= DateTime.DaysInMonth(y, m); }
    }
}
