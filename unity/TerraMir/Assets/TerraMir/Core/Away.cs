// Step U710: what went on while the game was closed. The campaign's timers run for hours, so coming back is a part of the game: this list is made before
// the first frame settles the clocks (Construction.TickClocks, Voyage), and the sheet «С возвращением» shows it.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Away
    {
        public const int LEAST = 600;           // seconds: after less than that nobody has been away
        public long Gone;                       // seconds
        public readonly List<Building> Built = new List<Building>();   // finished meanwhile: new ones and those made better
        public readonly List<Building> Going = new List<Building>();   // still being built, the soonest first
        public readonly List<int> Places = new List<int>();             // the old places restored meanwhile, whose presents wait (step U841)
        public readonly List<int> Boats = new List<int>();              // the neighbours whose answer came meanwhile (step U896)
        public int Land;                        // the shore explored meanwhile, 0: none

        // land: the shore whose time is up; null when it was too short or there is nothing to tell
        public static Away Of(Construction town, int land, long gone)
        {
            if (!town.Campaign.Active || gone < LEAST) return null; var a = new Away { Gone = gone, Land = land };
            foreach (var b in town.List) if (!b.Done && !b.Ruin && b.BuildSince > 0) (town.LeftSeconds(b) <= 0 ? a.Built : a.Going).Add(b);
            a.Going.Sort((p, q) => town.LeftSeconds(p) - town.LeftSeconds(q)); long now = town.NowSeconds();
            var old = town.Campaign.Places; for (int k = 0; old != null && k < Mysteries.LIST.Length; k++) if (old.Stage[k] == Mysteries.WORK && old.Left(k) <= 0) a.Places.Add(k);
            var mail = town.Campaign.Letters; for (int k = 0; mail != null && mail.Open && k < Neighbours.LIST.Length; k++) if (mail.State[k] == Neighbours.AWAY && mail.Left(k) <= 0) a.Boats.Add(k);
            return a.Built.Count > 0 || a.Places.Count > 0 || a.Boats.Count > 0 || land > 0 || town.Campaign.Waiting(now) > 0 || town.ReadySeals(now) > 0 ? a : null;
        }

        // «Прошло 3 ч 45 мин», «Прошло 2 дня»
        public static string Text(long gone)
        {
            if (gone < 86400) return "Прошло " + Construction.LeftText((int)gone); long d = gone / 86400, t = d % 100, o = d % 10;
            return "Прошло " + d + (t >= 11 && t <= 14 ? " дней" : o == 1 ? " день" : o >= 2 && o <= 4 ? " дня" : " дней");
        }
    }
}
