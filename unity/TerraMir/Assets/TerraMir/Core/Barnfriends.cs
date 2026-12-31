// Step U1221 (Core/Horsebarn, Core/Grooms): the horses of the stable get to know the player. An apple out of the player's own hand, three a day for each of them; a few apples more and the horse is a heart friendlier, for good.
// From the third heart on it wears a bow in its mane, from the fifth a wreath of flowers. And the foal has the name that the player gave it.
using System;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Barnfriends
    {
        public const int HEARTS = 5, ADAY = 3, BOW = 3, WREATH = 5; public static readonly int[] STEPS = { 1, 3, 6, 10, 15 };      // so many apples for each heart
        public static readonly string[] FOALS = { "Мотылёк", "Орешек", "Ветерок", "Лучик", "Пряник", "Уголёк", "Огонёк", "Кузнечик", "Листик", "Сахарок", "Гвоздик", "Карасик" };
        readonly int[] apples = new int[3], today = new int[3]; public int Day { get; private set; } public int Foal { get; private set; }
        public int Fresh = -1; public int Shown(int k) => Hearts(k) - (Fresh == k ? 1 : 0);      // Fresh: who has a new heart that is not shown yet; it is not saved
        public string Foalname => FOALS[Foal];

        // saved: apples of each; the day of the last one and how many each had on it; the foal's name
        public Barnfriends(string saved = "")
        {
            var parts = (saved ?? "").Split(';'); int Whole(string s, int least, int most) => int.TryParse(s, out int n) ? Math.Max(least, Math.Min(most, n)) : least; void Row(int at, int[] to, int most) { if (parts.Length <= at) return; var q = parts[at].Split(','); for (int k = 0; k < to.Length && k < q.Length; k++) to[k] = Whole(q[k], 0, most); }
            Row(0, apples, 9999); if (parts.Length > 1) Day = Whole(parts[1], 0, int.MaxValue); Row(2, today, ADAY); if (parts.Length > 3) Foal = Whole(parts[3], 0, FOALS.Length - 1);
        }
        public string Saved => string.Join(",", apples) + ";" + Day + ";" + string.Join(",", today) + ";" + Foal;

        public int Apples(int k) => apples[k];
        public int Hearts(int k) => STEPS.Count(n => apples[k] >= n);
        // how many apples it takes to the next heart; 0: it has them all
        public int Next(int k) { int h = Hearts(k); return h == HEARTS ? 0 : STEPS[h] - apples[k]; }
        public int Left(int k, int day) => day == Day ? ADAY - today[k] : ADAY;
        // somebody who is not quite a friend yet waits for an apple today
        public bool Waits(int day) { for (int k = 0; k < apples.Length; k++) if (Hearts(k) < HEARTS && Left(k, day) > 0) return true; return false; }
        // grew: one heart more; false: it has had enough for today
        public bool Give(int k, int day, out bool grew)
        {
            grew = false; if (k < 0 || k >= apples.Length || Left(k, day) <= 0) return false; if (day != Day) { Day = day; Array.Clear(today, 0, today.Length); } int was = Hearts(k); today[k]++; if (apples[k] < 9999) apples[k]++; grew = Hearts(k) > was; return true;
        }
        public void Call(int name) { if (name >= 0 && name < FOALS.Length) Foal = name; }
    }
}
