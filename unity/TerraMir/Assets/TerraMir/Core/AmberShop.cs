// Step U509: amber, the premium currency of the monetisation plan, and «Лавка купца», the shop that sells for it.
// Amber comes from the campaign (3 a stage, 2 a studied monument), from rewarded ads (stand-in, shared daily limit) and from
// packs that will be real purchases once a store is wired in; until then a pack is a free test purchase.
// Goods: coins, an instant finish of every running site, four hours of double gathering, a crate of materials, port seals.
// Campaign worlds only (Construction.Campaign.Active).
using System;

namespace TerraMir.Core
{
    public sealed class AmberGood
    {
        public string Key, Name, Desc;
        public int Price;   // 0 = worked out each time (the instant finish)
    }

    public static class AmberShop
    {
        public const int StartAmber = 5, StageAmber = 3, WonderAmber = 2, AdAmber = 2, TestPack = 50;
        public const int BoostHours = 4;

        public static readonly AmberGood[] Goods =
        {
            new AmberGood { Key = "coins",  Name = "Кошель монет",          Price = 5, Desc = "+25 монет" },
            new AmberGood { Key = "finish", Name = "Достроить всё",         Price = 0, Desc = "все идущие стройки готовы сразу; 1 янтарь за каждые начатые 30 минут" },
            new AmberGood { Key = "boost",  Name = "Двойная добыча на 4 ч", Price = 8, Desc = "дерево, камень, еда и доски вдвое" },
            new AmberGood { Key = "crate",  Name = "Ящик материалов",       Price = 6, Desc = "20 дерева, 10 досок, 10 камня" },
            new AmberGood { Key = "seals",  Name = "Портовые марки",        Price = 4, Desc = "+2 марки" },
        };

        public static string Word(int n) => n % 10 == 1 && n % 100 != 11 ? "янтарь" : "янтаря";   // step U671

        public static AmberGood Good(string key) => Array.Find(Goods, g => g.Key == key);

        // the seconds every running or waiting campaign site still needs
        public static int LeftOnSites(Construction town)
        {
            int sum = 0;
            foreach (var b in town.List) if (!b.Done && !b.Ruin) sum += town.LeftSeconds(b);
            return sum;
        }

        public static int Price(Construction town, AmberGood g) => g.Key == "finish" ? Math.Max(1, (LeftOnSites(town) + 1799) / 1800) : g.Price;

        // "" when it can be bought, else a short reason for the greyed button
        public static string Why(Construction town, AmberGood g)
        {
            if (!town.Campaign.Active) return "недоступно";
            if (g.Key == "finish" && !town.List.Exists(b => !b.Done && !b.Ruin)) return "нет строек";
            if (g.Key == "boost" && town.OutputBoostLeft > (BoostHours - 1) * 3600) return "уже идёт";
            int p = Price(town, g);
            if (town.Stock.Amber < p) return "не хватает " + (p - town.Stock.Amber);
            return "";
        }

        // spends the amber and hands the goods over; returns the toast, or null when it could not be bought
        public static string Buy(Construction town, string key)
        {
            var g = Good(key);
            if (g == null || Why(town, g) != "") return null;
            int p = Price(town, g);
            var st = town.Stock;
            st.Amber -= p;
            switch (key)
            {
                case "coins": st.Coins += 25; break;
                case "finish": foreach (var b in town.List.ToArray()) if (!b.Done && !b.Ruin) { b.Prog = 1; town.Finish(b); } break;
                case "boost": town.OutputBoostUntil = Math.Max(town.OutputBoostUntil, town.NowSeconds()) + BoostHours * 3600;
                              town.OutputBoostUntil = Math.Min(town.OutputBoostUntil, town.NowSeconds() + Construction.OutputBoostMax); break;
                case "crate": st.Wood += 20; st.Planks += 10; st.Stone += 10; break;
                case "seals": st.Seals += 2; break;
            }
            town.Version++;
            return g.Name + ": куплено за " + p + " " + Word(p);
        }

        // a rewarded ad (stand-in) gives amber; it counts against the day's ads
        public static bool AdAmberGift(Construction town)
        {
            if (!town.SpendAd()) return false;
            town.Stock.Amber += AdAmber; town.Version++; return true;
        }

        // the amber pack; a free test purchase until a store (Google Play / App Store) is wired in
        public static void TestPurchase(Construction town) { town.Stock.Amber += TestPack; town.Version++; }

        // step U512: the merchant's daily gift, one amber a day (unix days in Stock.GiftDay)
        public const int GiftAmber = 1;
        public static bool GiftReady(Construction town) => town.Campaign.Active && town.Stock.GiftDay != (int)(town.NowSeconds() / 86400);
        public static bool TakeGift(Construction town)
        {
            if (!GiftReady(town)) return false;
            town.Stock.GiftDay = (int)(town.NowSeconds() / 86400); town.Stock.Amber += GiftAmber; town.Version++; return true;
        }

        // step U510: the one-time starter pack «Набор новосёла» (a test purchase for now): 30 amber, 50 coins, a crate
        public const string StarterText = "30 янтаря, 50 монет и ящик материалов · один раз";
        public static bool BuyStarter(Construction town)
        {
            var st = town.Stock;
            if (!town.Campaign.Active || st.StarterBought) return false;
            st.StarterBought = true; st.Amber += 30; st.Coins += 50; st.Wood += 20; st.Planks += 10; st.Stone += 10;
            town.Version++; return true;
        }
    }
}
