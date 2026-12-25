// Step U706: what the stage of the campaign asks for, one aim after another, with how much of it is there: the «Поселение» tab draws them as rows with a
// picture, a bar and a tick. The numbers are IslandCampaign.Advance's and CanCelebrate's own (a test holds them together): all aims done means that the
// next stage begins, or that the feast can be held.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CampaignAim
    {
        public string Name, Note = "";      // «Жилые дома»; what goes on: «строится, осталось 4 мин»
        public string Kind = "";            // the building it asks for ("venue": any place of leisure), or lands, wonders, time, food, seals
        public int Have, Need; public double Part;   // Part: 0..1 with the buildings that are still being built
        public Building Site;               // the one being built for it
        public bool Done => Have >= Need;
        // enough is being built already: there is nothing to place, only to wait
        public bool Underway; public string Count => Kind == "time" ? Math.Min(Have, Need) + " из " + Need + " мин" : Need == 1 ? "" : Math.Min(Have, Need) + " из " + Need;
    }

    public static class CampaignAims
    {
        public static List<CampaignAim> Of(Construction town)
        {
            var L = new List<CampaignAim>(); var c = town.Campaign; int stage = c.Stage; if (!c.Active || c.FestivalHeld) return L;
            if (stage < 4)
            {
                L.Add(Built(town, "house", stage == 0 ? "Первый жилой дом" : "Жилые дома", stage == 0 ? 1 : stage == 1 ? 3 : stage == 2 ? 5 : 7));
                if (stage == 1) { L.Add(Built(town, "lumber", "Дом лесорубов", 1)); L.Add(Built(town, "gather", "Хижина собирателя", 1)); }
                if (stage == 2) L.Add(Built(town, "pier", "Причал", 1));
                if (stage >= 2) L.Add(Built(town, "venue", "Места досуга", stage - 1));
                if (stage == 3) L.Add(Plain("lands", "Новая земля", Lands(town), 1));
                if (stage >= 1) { double s = town.Folk?.Journal?.PlayT ?? 0; int need = stage == 1 ? 5 : stage == 2 ? 15 : 30; var t = Plain("time", "Время в поселении", (int)(s / 60), need); t.Part = Math.Min(1, s / (60 * need)); L.Add(t); }
                return L;
            }
            L.Add(Plain("lands", "Открытые земли", Lands(town), town.Lands.Open.Length - 1)); L.Add(Plain("wonders", "Памятники изучены", c.KnownCount, IslandCampaign.Wonders.Length)); L.Add(Built(town, "venue", "Места досуга", 4));
            L.Add(Plain("food", "Еда для праздника", town.Stock.Food, 12)); L.Add(Plain("seals", "Портовые марки", town.Stock.Seals, 2)); return L;
        }

        // step U853: after the feast: what is still to be done in the archipelago, up to the finale and beyond
        public static List<CampaignAim> After(Construction town, Journal journal, Notebook book)
        {
            var L = new List<CampaignAim>(); if (!Onward.Over(town) || journal == null) return L; var p = town.Campaign.Places; L.Add(Plain("goals", "Цели поселения", journal.GoalsDone(), journal.Goals.Length)); if (p != null && p.Count > 0) L.Add(Plain("places", "Тайны архипелага", p.Restored, p.Count));
            L.Add(Plain("deeds", "Дела поселения", journal.DeedsDone(), journal.Deeds.Length)); L.Add(Plain("finds", "Находки", journal.FindsN(), 20)); if (book != null) L.Add(Plain("book", "Блокнот наблюдений", book.Count, book.List.Length)); return L;
        }

        static int Lands(Construction town) { int n = 0; for (int k = 1; k < town.Lands.Open.Length; k++) if (town.Lands.Open[k]) n++; return n; }

        static CampaignAim Plain(string kind, string name, int have, int need) => new CampaignAim { Kind = kind, Name = name, Have = have, Need = need, Part = Math.Min(1, have / (double)need) };

        static CampaignAim Built(Construction town, string kind, string name, int need)
        {
            var a = new CampaignAim { Kind = kind, Name = name, Need = need }; double sum = 0; int sites = 0;
            foreach (var b in town.List)
            {
                if (b.Ruin || (kind == "venue" ? IslandCampaign.Venue(b.T) == null : b.T != kind)) continue;
                if (b.Done) { a.Have++; sum++; continue; }
                sites++; sum += Math.Max(0, Math.Min(1, b.Prog)); if (a.Site == null || b.Prog > a.Site.Prog) a.Site = b;
            }
            a.Part = Math.Min(1, sum / need); if (a.Done) { a.Site = null; return a; }
            a.Underway = a.Have + sites >= need;
            if (a.Site != null) a.Note = a.Site.BuildSince > 0 ? "строится, осталось " + Construction.LeftText(town.LeftSeconds(a.Site)) : "ждёт строителей";
            else { string lack = kind == "venue" ? "" : town.ShortText(kind); if (lack != "") a.Note = "нужно " + lack; }
            return a;
        }
    }
}
