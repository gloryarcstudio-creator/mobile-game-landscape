// The market's trades (step U38): TRADES, the three more of TRADES2 once a market is upgraded, and openTrade's buttons:
// a trade is offered while the stock has what it gives, and swaps one resource for another (addR both ways, no cap).
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Trade
    {
        public string Text, Give, Get;
        public int GiveN, GetN;
    }

    public static class Market
    {
        static Trade T(string text, string give, int giveN, string get, int getN) => new Trade { Text = text, Give = give, GiveN = giveN, Get = get, GetN = getN };

        public static readonly Trade[] TRADES =
        {
            T("6 дерева → 3 камня", "wood", 6, "stone", 3),
            T("6 камня → 3 дерева", "stone", 6, "wood", 3),
            T("6 еды → 2 доски", "food", 6, "planks", 2),
            T("3 доски → 5 еды", "planks", 3, "food", 5),
        };
        public static readonly Trade[] TRADES2 =
        {
            T("4 доски → 7 камня", "planks", 4, "stone", 7),
            T("8 еды → 5 дерева", "food", 8, "wood", 5),
            T("8 камня → 3 доски", "stone", 8, "planks", 3),
        };

        public const string Title = "Рынок: обмен с торговцем";
        public const string Expand = "Расширить рынок";
        public const string ExpandDesc = "У торговца появятся три новых обмена.";

        // big: a finished market of level 2 anywhere in the settlement
        public static List<Trade> Offers(List<Building> list)
        {
            bool big = list.Exists(b => b.T == "market" && b.Done && b.Lvl >= 2);
            var r = new List<Trade>(TRADES);
            if (big) r.AddRange(TRADES2);
            return r;
        }

        public static bool CanDo(Stock s, Trade t) => s.Get(t.Give) >= t.GiveN;

        public static bool Do(Stock s, Trade t)
        {
            if (!CanDo(s, t)) return false;
            s.Add(t.Give, -t.GiveN);
            s.Add(t.Get, t.GetN);
            return true;
        }
    }
}
