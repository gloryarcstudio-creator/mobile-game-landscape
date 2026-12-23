// Step U713: what a new stage of the campaign brings, piece by piece, for the sheet that opens when it is reached (Runtime/StagePanel): the new places of
// leisure, the deeper layers of the ground, the expeditions, and after the feast what the settlement has come to. The words of IslandCampaign.Unlocks in rows.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Milestone
    {
        public enum Go { None, Build, Leisure, Map, Ground, Aims, Notebook }
        public string Picture, Name, Note; public Go To; public string Kind = "";   // Kind: the building to place
    }

    public static class Milestones
    {
        public const int FEAST = 5;      // the stage after the last: the feast of the archipelago has been held

        public static string Title(int stage) => stage >= FEAST ? "Праздник архипелага состоялся" : "Новый этап: " + IslandCampaign.Chapters[stage];

        public static List<Milestone> Of(Construction town, int stage)
        {
            var L = new List<Milestone>(); void Add(string pic, string name, string note, Milestone.Go to = Milestone.Go.None, string kind = "") => L.Add(new Milestone { Picture = pic, Name = name, Note = note, To = to, Kind = kind });
            if (stage >= FEAST)
            {
                int lands = 0, wonders = town.Campaign.KnownCount; for (int k = 1; k < town.Lands.Open.Length; k++) if (town.Lands.Open[k]) lands++; double s = town.Folk?.Journal?.PlayT ?? 0;
                Add("boat", "Открыто земель", lands + " из " + (town.Lands.Open.Length - 1)); Add("statue", "Изучено памятников", wonders + " из " + IslandCampaign.Wonders.Length); Add("hall", "Жителей", town.Folk != null ? town.Folk.People.Count + ", домов: " + town.HouseN() : "домов: " + town.HouseN());
                if (s >= 60) Add("sundial", "В поселении", IslandCampaign.PlayTime(s)); Add("telescope", "Острова живут дальше", "блокнот наблюдений ждёт", Milestone.Go.Notebook); return L;
            }
            foreach (var v in IslandCampaign.Venues) if (v.Stage == stage) Add(v.Key, v.Name, v.Offer, Milestone.Go.Build, v.Key);
            if (stage >= 2) Add("songcourt", "Места досуга", "можно построить " + 2 * stage, stage == 4 ? Milestone.Go.Leisure : Milestone.Go.None);
            if (stage <= 3) Add("barrow", stage == 1 ? "Низкие террасы" : stage == 2 ? "Средние террасы" : "Все слои земли", stage == 1 ? "землю можно поднимать и опускать" : stage == 2 ? "и дно до трёх клеток от берега" : "и дно до пяти клеток от берега", Milestone.Go.Ground);
            if (stage == 2) { Add("boat", "Экспедиции", "с причала к новым землям", Milestone.Go.Map); Add("telescope", "Блокнот наблюдений", "и просьбы жителей", Milestone.Go.Notebook); }
            Add("bunting", stage == 4 ? "Праздник архипелага" : "Следующий этап", stage == 4 ? "нужны все земли и памятники" : "«" + IslandCampaign.Chapters[stage + 1] + "»", Milestone.Go.Aims);
            return L;
        }
    }
}
