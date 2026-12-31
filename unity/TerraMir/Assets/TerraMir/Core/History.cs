// Step U719: in the campaign the chronicle is the settlement's history. Besides the page's steps it tells of the stages, the places of leisure, the other
// new buildings, the monuments and the feast; and what the settlement did itself (Own) is kept apart from what was seen or done for the first time, which
// the notebook of sightings has with its photographs.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Chronicle
    {
        public const string EARLIER = "раньше", LANDING = "в день высадки";
        static readonly string[] OWN = { "hw1", "bd1", "kid1", "kid8", "wed1", "inn70", "school69", "dog1", "obs10", "obsAll" };

        public bool History => sites.Campaign.Active;

        // the texts of the campaign's own events: c:s stages, c:w monuments, c:f the feast, b: buildings the page does not have
        void Campaign()
        {
            for (int k = 1; k < IslandCampaign.Chapters.Length; k++) text["c:s" + k] = "Начался этап «" + IslandCampaign.Chapters[k] + "»";
            for (int k = 0; k < IslandCampaign.Wonders.Length; k++) text["c:w" + k] = "Изучен памятник «" + IslandCampaign.Wonders[k].Name + "»";
            for (int k = 0; k < Mysteries.LIST.Length; k++) text["c:m" + k] = "Восстановлено древнее место «" + Mysteries.LIST[k].Name + "»";
            for (int k = 1; k < Voyage.LANDS.Length; k++) text["land" + k] = "Экспедиция открыла новую землю: " + Voyage.LANDS[k].Name;   // it sails from the pier, not from the shipyard
            text[Townalbum.LANDING] = FIRST; text["bd1"] = "Соседи собрались на первый день рождения";
            text["c:f"] = "Жители всех островов собрались на Праздник архипелага";
            foreach (var d in Construction.Kinds) if (d.Key != "hall" && !text.ContainsKey("b:" + d.Key)) text["b:" + d.Key] = IslandCampaign.Venue(d.Key) != null ? "Открыто место досуга «" + d.Value.Name + "»" : "Построено здание «" + d.Value.Name + "»";
        }
        void CampaignSteps(Action<string, bool, string> ok)
        {
            var c = sites.Campaign; for (int k = 1; k <= c.Stage; k++) ok("c:s" + k, true, text["c:s" + k]);
            for (int k = 0; k < IslandCampaign.Wonders.Length; k++) ok("c:w" + k, c.Known(k), text["c:w" + k]); ok("c:f", c.FestivalHeld, text["c:f"]);
            for (int k = 0; c.Places != null && k < Mysteries.LIST.Length; k++) ok("c:m" + k, c.Places.Stage[k] == Mysteries.DONE, text["c:m" + k]);
        }

        // a game that went on before the chronicle told of these: they stand at its beginning, without a time
        void Late()
        {
            if (sites.Campaign.Stage == 0 || folk.ChronKeys.Contains("c:s1")) return; int at = 0;
            foreach (var s in Steps()) if (folk.ChronKeys.Add(s.Key)) List.Insert(at++, new Entry { T = BEFORE, Text = s.Value, Key = text.ContainsKey(s.Key) ? s.Key : null });
            Version++;
        }

        // what the settlement itself did, not the first sight of something
        public static bool Own(Entry e) => e.Key == null || e.Key.StartsWith("b:", StringComparison.Ordinal) || e.Key.StartsWith("c:", StringComparison.Ordinal) || Land(e) > 0 || e.Key.StartsWith("bay-", StringComparison.Ordinal) || Array.IndexOf(OWN, e.Key) >= 0;
        static int Land(Entry e) => e.Key != null && e.Key.Length == 5 && e.Key.StartsWith("land", StringComparison.Ordinal) && e.Key[4] >= '1' && e.Key[4] <= '8' ? e.Key[4] - '0' : 0;

        public static string When(Entry e) => e.T < 0 ? EARLIER : e.T < 60 ? LANDING : Notebook.Stamp(e.T).Replace(" ч 0 мин", " ч") + " от высадки";

        // the picture beside an event: a building, a decoration, or after «@» a sign of Core/Glyphs (step U838: a land's own banner, the people)
        public static string Picture(Entry e)
        {
            string k = e.Key ?? ""; if (k.StartsWith("b:", StringComparison.Ordinal)) return k.Substring(2);
            if (k == Townalbum.LANDING) return "hall"; if (k.StartsWith("c:w", StringComparison.Ordinal)) return "statue"; if (k.StartsWith("c:m", StringComparison.Ordinal)) return "&" + k.Substring(3); if (k.StartsWith("c:", StringComparison.Ordinal)) return "bunting"; if (Land(e) > 0) return "@land" + Land(e); if (k.StartsWith("bay-", StringComparison.Ordinal)) return "boat";
            switch (k) { case "inn70": return "inn"; case "school69": return "school"; case "wed1": case "bd1": return "bunting"; case "obs10": case "obsAll": return "telescope"; case "kid1": return "swing"; case "kid8": return "carousel"; }
            foreach (var (word, pic) in WORDS) if (e.Text.Contains(word)) return pic; return k == "" ? "hall" : "house";
        }
        static readonly (string, string)[] WORDS = { ("имя", "mailbox"), ("просьб", "mailbox"), ("улучшен до", "bayAttic"), ("жилой дом", "house"), ("поселении уже", "@people"), ("диковин", "statue"), ("Исследователи", "explorer"), ("С башни", "tower"), ("с садом", "garden"), ("проведено", "sundial"), ("дела посел", "sundial"), ("жителей", "@people"), ("мост", "jetty"), ("пруд", "shadoof"), ("корабл", "boat"), ("коллекци", "museum"), ("площадк", "swing"), ("карусель", "carousel"), ("улей", "beehive"), ("целей", "fountain"), ("остров", "boat"), ("земл", "boat") };

        // where it can be looked at: the building, the land, the monument; false when there is no such place now
        public bool Place(Entry e, out Building b, out double x, out double z)
        {
            b = null; x = z = 0; string k = e.Key ?? "";
            if (k.StartsWith("b:", StringComparison.Ordinal)) { string t = k.Substring(2); b = sites.List.Find(q => q.T == t && q.Done && !q.Ruin); if (b == null) return false; x = b.I + 1; z = b.J + 1; return true; }
            if (k == Townalbum.LANDING) { b = sites.Hall; if (b == null) return false; x = b.I + 1; z = b.J + 1; return true; }
            if (Land(e) > 0) { var l = Voyage.LANDS[Land(e)]; x = l.Cx; z = l.Cz; return lands.LandOpen(Land(e)); }
            if (k.StartsWith("c:w", StringComparison.Ordinal)) { var w = IslandCampaign.Wonders[k[3] - '0']; x = w.X + .5; z = w.Z + .5; return true; }
            if (k.StartsWith("c:m", StringComparison.Ordinal)) { int p = k[3] - '0', at = sites.Campaign.Places != null ? sites.Campaign.Places.Cell[p] : -1; if (at < 0) return false; x = at % land.W + .5; z = at / land.W + .5; return true; }
            return false;
        }

        // the entries of one half, the newest first
        public void Half(bool own, List<Entry> to) { to.Clear(); for (int k = List.Count - 1; k >= 0; k--) if (Own(List[k]) == own) to.Add(List[k]); }
    }
}
