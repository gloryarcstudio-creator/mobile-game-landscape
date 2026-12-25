// Step U839: the buildings that have just become possible (unlockedSet, nw69 of the page). The build menu leaves out what is still closed, so without a word nobody
// knows that there is something to look for: a message names the new ones, and until they have been seen in the menu they bear a mark there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Openings
    {
        const int NAMED = 3;                                   // so many names in one message
        public const double DELAY = 2.6, SHOWN = 5.5;          // seconds: after what opened them has been told; how long it stays

        readonly Construction sites; readonly HashSet<string> open = new HashSet<string>(); double second; bool begun;
        public readonly HashSet<string> New = new HashSet<string>();   // not seen in the menu yet
        public readonly List<string> Told = new List<string>();        // what the last message tells of
        public string Message { get; private set; } = "";
        public Action<string> Say;

        public Openings(Construction sites) { this.sites = sites; }

        // what is possible when the game starts is known already; later the new ones are told once a second
        public void Update(double dt)
        {
            if (begun && (second += dt) < 1) return; second = 0; List<string> now = null;
            foreach (string kind in Construction.Menu)
            {
                if (open.Contains(kind)) continue; bool stands = Construction.Kinds[kind].One && sites.List.Exists(b => b.T == kind);
                if (!stands && sites.LockReason(kind).Length > 0) continue; open.Add(kind); if (begun && !stands) (now ??= new List<string>()).Add(kind);
            }
            begun = true; if (now == null) return; foreach (string kind in now) New.Add(kind);
            now.RemoveAll(kind => IslandCampaign.Venue(kind) != null); if (now.Count == 0) return;   // the sheet of the new stage lists the places of leisure
            Told.Clear(); Told.AddRange(now); Say?.Invoke(Message = Words(now));
        }

        public static string Words(List<string> kinds)
        {
            var names = new List<string>(); foreach (string kind in kinds) if (names.Count < NAMED) names.Add(Construction.Kinds[kind].Name);
            return (kinds.Count > 1 ? "Можно строить новые здания: " : "Можно строить новое здание: ") + string.Join(", ", names) + (kinds.Count > NAMED ? " и ещё " + (kinds.Count - NAMED) : "");
        }
    }
}
