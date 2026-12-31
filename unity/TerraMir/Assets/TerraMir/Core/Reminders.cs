// Step U720: what the phone tells of while the game is closed. The campaign's expeditions and larger buildings take from half an hour to eight hours (Pace),
// so when they are ready the player would like to know. Only what ends in ten minutes or later is told of, what ends within a quarter of an hour of each
// other is one message, there are at most three, and at night none: they come at nine in the morning.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Reminder { public long At; public string Text; }   // At: unix seconds

    public static class Reminders
    {
        public const int SOON = 600, NEAR = 900, MOST = 3, MORNING = 9, NIGHT = 22, WORTH = 1500;   // WORTH: seconds of waiting from which on it is worth asking whether to tell

        // birthday: whose is in so many days, null: nobody's (step U1214): the next one within a week is told of, at ten in the morning
        public const int TEN = 10, AHEAD = 7;
        // land: the shore being explored and due: when it is, 0: none; offset: the seconds that the phone's clock is ahead of UTC
        public static List<Reminder> Of(Construction town, int land, long due, long now, long offset, Func<int, string> birthday = null)
        {
            var ends = new List<(long at, string land, Building b, string place, string boat)>(); var told = new List<Reminder>(); if (!town.Campaign.Active) return told;
            if (land > 0 && due > now) ends.Add((due, Voyage.LANDS[land].Name, null, null, null));
            foreach (var b in town.List) if (!b.Done && !b.Ruin && b.BuildSince > 0) ends.Add((now + town.LeftSeconds(b), null, b, null, null));
            var old = town.Campaign.Places; for (int k = 0; old != null && k < Mysteries.LIST.Length; k++) if (old.Stage[k] == Mysteries.WORK) ends.Add((now + old.Left(k), null, null, Mysteries.LIST[k].Name, null));      // step U841
            var mail = town.Campaign.Letters; for (int k = 0; mail != null && mail.Open && k < Neighbours.LIST.Length; k++) if (mail.State[k] == Neighbours.AWAY) ends.Add((now + mail.Left(k), null, null, null, Neighbours.LIST[k].From));      // step U896
            ends.RemoveAll(e => e.at < now + SOON); for (int k = 0; k < ends.Count; k++) ends[k] = (Day(ends[k].at, offset), ends[k].land, ends[k].b, ends[k].place, ends[k].boat);
            ends.Sort((p, q) => p.at != q.at ? p.at.CompareTo(q.at) : (q.land != null).CompareTo(p.land != null));
            for (int k = 0; k < ends.Count && told.Count < MOST;)
            {
                int n = k; string shore = null, place = null, boat = null; var built = new List<Building>(); while (n < ends.Count && ends[n].at - ends[k].at < NEAR) { if (ends[n].land != null) shore = ends[n].land; else if (ends[n].place != null) place = ends[n].place; else if (ends[n].boat != null) boat = ends[n].boat; else built.Add(ends[n].b); n++; }
                told.Add(new Reminder { At = ends[n - 1].at, Text = Say(shore, place, boat, built) }); k = n;
            }
            for (int d = 0; birthday != null && d < AHEAD; d++)
            {
                long at = ((now + offset) / 86400 + d) * 86400 + TEN * 3600 - offset; if (at < now + SOON || !(birthday(d) is string who)) continue; if (told.Count == MOST) told.RemoveAt(MOST - 1); told.Add(new Reminder { At = at, Text = "Сегодня день рождения: " + who + ". Друзья готовят торт и ждут вас." }); told.Sort((p, q) => p.At.CompareTo(q.At)); break;
            }
            return told;
        }

        // at night the message waits until nine in the morning
        static long Day(long at, long offset)
        {
            long day = 86400, sec = ((at + offset) % day + day) % day, from = NIGHT * 3600, to = MORNING * 3600;
            return sec >= from ? at + day - sec + to : sec < to ? at + to - sec : at;
        }

        static string Say(string land, string place, string boat, List<Building> built)
        {
            string s = land != null ? "Экспедиция завершена: " + land + ". Можно осмотреть новый берег." : ""; if (place != null) s += (s != "" ? " " : "") + "Восстановлено: " + place + ". Там ждёт подарок."; if (boat != null) s += (s != "" ? " " : "") + "Лодка вернулась из " + boat + " с ответом."; if (built.Count == 0) return s; if (s != "") s += " ";
            if (built.Count > 2) return s + "Закончено строек: " + built.Count + ". Жители ждут вас.";
            var names = built.ConvertAll(b => Low(Construction.DisplayName(b))); bool better = built.TrueForAll(b => b.Lvl >= 2);
            return s + (better ? "Улучшено: " : "Достроено: ") + string.Join(" и ", names) + ".";
        }
        static string Low(string t) => t.Length > 1 && char.IsLower(t[1]) ? char.ToLowerInvariant(t[0]) + t.Substring(1) : t;

        // is anything being waited for that is worth a message
        public static bool Worth(Construction town, int land, long due, long now)
        {
            if (!town.Campaign.Active) return false; if (land > 0 && due - now >= WORTH) return true;
            foreach (var b in town.List) if (!b.Done && !b.Ruin && b.BuildSince > 0 && town.LeftSeconds(b) >= WORTH) return true;
            var old = town.Campaign.Places; for (int k = 0; old != null && k < Mysteries.LIST.Length; k++) if (old.Left(k) >= WORTH) return true;
            var mail = town.Campaign.Letters; for (int k = 0; mail != null && mail.Open && k < Neighbours.LIST.Length; k++) if (mail.State[k] == Neighbours.AWAY && mail.Left(k) >= WORTH) return true; return false;
        }
    }
}
