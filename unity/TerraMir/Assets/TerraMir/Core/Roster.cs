// Step U855: the «Жители» tab: everybody who lives in the settlement, what they are doing and where they work. The one who asks for something comes first, then those who have been
// given a name or clothes, then the others as they came. Among those without work each row says where hands are wanted (ResidentCard.Wanted), so that a place is found for them from here.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Roster
    {
        public enum Who { All, Free, Children, Days }      // Days: everybody, by whose birthday comes first (step U1215)
        public sealed class Row { public int K; public Kids.Kid Kid; public string Name, Now; public Building Work; public bool Asks; public List<Building> Jobs; public int Until = -1; }      // K: which resident, −1: a child; Jobs: where they could work; Until: days to their birthday, −1: not asked

        // a child is in the settlement when it has a home
        static bool Here(Kids.Kid h) => h.B != null && h.Ok;
        public static int Count(Who who, Folk folk, Kids kids)
        {
            int n = 0; if (who == Who.Free) return folk.FreeFolk(); if (kids != null) foreach (var h in kids.List) if (Here(h)) n++; return who == Who.Children ? n : n + folk.People.Count;
        }

        // now, plays: Doings.Now and Doings.Kid
        public static List<Row> Of(Who who, Construction town, Kids kids, Func<Folk.Person, string> now, Func<Kids.Kid, string> plays, Wish wish = null, Birthdays days = null)
        {
            var o = new List<Row>(); var folk = town.Folk;
            if (who != Who.Children)
                for (int k = 0; k < folk.People.Count; k++)
                {
                    var f = folk.People[k]; if (who == Who.Free && f.Role != null) continue; string name = Folk.Name(k);
                    o.Add(new Row { K = k, Name = name, Now = ResidentCard.Upper(now(f)), Work = f.Role, Asks = wish != null && wish.who == name, Jobs = who == Who.Free ? ResidentCard.Wanted(town, f) : null });
                }
            if (who != Who.Free && kids != null) foreach (var h in kids.List) if (Here(h)) o.Add(new Row { K = -1, Kid = h, Name = Doings.NameOf(h), Now = ResidentCard.Inside(h) ? "Дома" : ResidentCard.Upper(plays(h)) });
            if (who == Who.Days && days != null)
            {
                foreach (var r in o) { int k = r.Kid != null ? r.Kid.K : r.K; r.Until = days.Until(k, r.Kid != null); r.Now = days.Soon(k, r.Kid != null); r.Work = null; r.Asks = false; }
                o.RemoveAll(r => r.Until < 0); o.Sort((a, b) => a.Until != b.Until ? a.Until.CompareTo(b.Until) : (a.Kid != null ? 5000 + a.Kid.K : a.K).CompareTo(b.Kid != null ? 5000 + b.Kid.K : b.K)); return o;
            }
            int Rank(Row r) => r.Asks ? 0 : Wardrobe.Given(r.Kid != null ? r.Kid.K : r.K, r.Kid != null) ? 1 : 2; int At(Row r) => Rank(r) * 10000 + (r.Kid != null ? 5000 + r.Kid.K : r.K);
            o.Sort((a, b) => At(a).CompareTo(At(b))); return o;
        }
    }
}
