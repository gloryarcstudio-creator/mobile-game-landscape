// Step U859: goods for coins. Only timber could be bought, five logs for five coins in the «Запасы» sheet; after the feast the tills filled and there was nothing to do with it, while boards
// and stone were always short. Now the four goods are sold there, and where a building, an upgrade or an old place lacks some, its button buys just what is missing. A good is sold once a
// workplace of the settlement brings it: the campaign's lessons (a quarry, a sawmill) stay. The prices follow the work in it: a log 1 coin, a stone 2, a board 3, two baskets of food 1.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Purchase
    {
        public static readonly (string res, int n)[] LOTS = { ("wood", 5), ("stone", 5), ("planks", 5), ("food", 10) };

        public static int Price(string res, int n) => n <= 0 ? 0 : res == "food" ? (n + 1) / 2 : n * (res == "planks" ? 3 : res == "stone" ? 2 : 1);

        public static bool Sold(Construction town, string res) => town.Campaign.Active && (res == "wood" || town.List.Exists(b => b.Done && !b.Ruin && Supplies.From(b.T) == res));

        // why the lot cannot be bought now, "" when it can
        public static string Why(Construction town, string res, int n) =>
            !Sold(town, res) ? (res == "stone" ? "Камень продают, когда есть каменоломня" : res == "planks" ? "Доски продают, когда есть лесопилка" : "Еду продают, когда её добывают в поселении") : town.Stock.Get(res) + n > town.StoreCap() ? "На складе нет места" : town.Stock.Coins < Price(res, n) ? "Не хватает монет" : "";

        public static bool Buy(Construction town, string res, int n) { if (n <= 0 || Why(town, res, n) != "") return false; town.Stock.Coins -= Price(res, n); town.Stock.Add(res, n); town.Version++; return true; }

        // the coins for all that is missing of such a cost; 0: nothing is, -1: some of it is not sold yet, or does not fit in the stores
        public static int Missing(Construction town, int wood, int planks, int stone)
        {
            int sum = 0; foreach (var (res, n) in Wanted(town, wood, planks, stone)) { if (!Sold(town, res) || town.Stock.Get(res) + n > town.StoreCap()) return -1; sum += Price(res, n); } return sum;
        }

        // buys it; the words for the message, "" when it could not be bought
        public static string BuyMissing(Construction town, int wood, int planks, int stone)
        {
            int sum = Missing(town, wood, planks, stone); if (sum <= 0 || sum > town.Stock.Coins) return ""; string said = "";
            foreach (var (res, n) in Wanted(town, wood, planks, stone)) { town.Stock.Add(res, n); said += (said == "" ? "" : ", ") + Supplies.NameOf(res).ToLowerInvariant() + " +" + n; } town.Stock.Coins -= sum; town.Version++; return "Куплено за " + Coins(sum) + ": " + said;
        }

        public static string Coins(int n) => n + " " + (n % 10 == 1 && n % 100 != 11 ? "монету" : IslandCampaign.CoinWord(n));      // «за 21 монету»

        static List<(string, int)> Wanted(Construction town, int wood, int planks, int stone)
        {
            var L = new List<(string, int)>(); var st = town.Stock; if (wood > st.Wood) L.Add(("wood", wood - st.Wood)); if (planks > st.Planks) L.Add(("planks", planks - st.Planks)); if (stone > st.Stone) L.Add(("stone", stone - st.Stone)); return L;
        }
    }
}
