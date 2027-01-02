// Step U722: what the card of a touched tree, boulder, bush or decoration says in the campaign, and what can be done with it at once: have it cleared by a resident, move
// it, put one more of it, take it away. The page has a mode and a tool for each of these, which have to be found first.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PlaceCard
    {
        public enum Do { Mark, Unmark, Move, More, Remove, Study, Work, Skip, Watch, Take, List, Buy, Turn, Dye, Make, Plant, Pick, Honey, Paint, Show }
        public struct Act { public Do What; public string Text; public bool First; }

        public string Name = "", Line = "", Note = "", Pic = "";   // Pic: the decoration's key, "" for what grows there; "&3" an old place of the archipelago
        public readonly List<Act> Acts = new List<Act>();

        // what is on the cell, or null: nothing
        public static PlaceCard Of(int c, LandShape land, Folk folk, Decor decor, Construction town, Ownbed beds = null, bool berries = false, bool shown = false)
        {
            int k = land.Obj[c]; if (k == 0) return null; var p = new PlaceCard();
            if (k >= 10)
            {
                if (decor == null || !decor.ByT.TryGetValue(k, out var d)) return null;
                p.Name = d.name; p.Line = d.desc; p.Pic = d.k; string back = d.rare ? "Если убрать, вернётся в запас." : "Если убрать, вернётся: " + Low(Decor.CostText(d)) + ".";
                p.Note = (Decor.ByHouse(c, land, town.List) ? "Уют +1: рядом стоит дом. " : "Уюта не добавляет: рядом нет дома. ") + back;
                if (k == Folk.T_POTTER && land.ArtRevision >= 455) p.Add(Do.Make, "Слепить горшок", true); if (k == Folk.T_EASEL && land.ArtRevision >= 455) { if (shown) { p.Line = "Здесь стоит ваша картина. Соседи заходят ею полюбоваться."; p.Add(Do.Show, "Позвать соседей", true); } p.Add(Do.Paint, shown ? "К картинам" : "Нарисовать картину", !shown); }      /* step U1287: shown: a picture of the player's stands there */ if (k == Bees.HIVE && land.ArtRevision >= 455) { int kind = Honeying.Blooms(land, c); p.Line = "Вокруг цветут " + Honeying.BLOOMS[kind] + ": здесь будет " + Low(Honeying.NAMES[kind]) + "."; p.Add(Do.Honey, "Собрать мёд", true); } if (Ownbed.Can(land, c)) { var mine = beds?.At(c); p.Add(Do.Plant, mine == null ? "Посадить свои цветы" : beds.Stage(mine) == Ownbed.BLOOM ? "Срезать букет" : beds.Thirsty(mine) ? "Полить" : "К цветам", true); if (mine != null) { p.Name = "Ваш цветник"; p.Line = beds.Stage(mine) == Ownbed.BLOOM ? "Цветы раскрылись." : beds.Tells(mine) + "."; } } p.Add(Do.Move, "Переставить", p.Acts.Count == 0); if (land.ArtRevision >= 455 && Decor.CanTurn(k)) p.Add(Do.Turn, "Повернуть"); if (land.ArtRevision >= 455 && Dyes.Can(k)) p.Add(Do.Dye, "Цвет"); if (decor.Lack(d.k) == "") p.Add(Do.More, "Поставить ещё"); p.Add(Do.Remove, "Убрать"); return p;
            }
            int place = town.Campaign.Places != null ? town.Campaign.Places.At(c) : -1; if (place >= 0) return Place(place, town.Campaign.Places, town);
            if (k == Flora.T_ORCHARD || k == Flora.T_FRUIT) { p.Name = "Старая яблоня"; p.Line = k == Flora.T_FRUIT ? "Яблоки созрели: собиратели придут за ними." : "Яблоки поспеют позже."; p.Note = "Старый сад не рубят."; return p; }
            if (k == Flora.T_ARCH) { p.Name = "Арка старого сада"; p.Line = "Осталась от прежних жителей."; p.Note = "Старый сад не трогают."; return p; }
            bool tree = k == Flora.T_TREE, rock = k == Flora.T_BOULDER, marked = folk.Mark[c] != 0; string res = tree ? "wood" : rock ? "stone" : "food"; int have = town.Stock.Get(res), cap = town.StoreCap();
            p.Name = tree ? TreeNames.Of(land, c) : rock ? "Валун" : (LandBushes.Name(land, c) is string own ? own + (k == Flora.T_BUSH ? "" : LandBushes.At(land, c, true) == LandBushes.JUNGLE ? " без плодов" : " без ягод") : k == Flora.T_BUSH ? "Ягодный куст" : "Куст без ягод");
            if (marked) p.Line = folk.Reserved.Contains(c) ? "Житель уже занялся этим местом." : folk.FreeFolk() == 0 ? "Отмечено, но свободных жителей нет: освободите кого-нибудь от работы." : "Отмечено: свободный житель скоро придёт.";
            else p.Line = tree ? "Житель срубит " + (TreeNames.She(p.Name) ? "её" : "его") + " и принесёт дерево: +" + Folk.GAIN_TREE + "." : rock ? "Житель расколет его и принесёт камень: +" + Folk.GAIN_ROCK + "." : k == Flora.T_BUSH ? "Собиратели берут здесь еду. Когда всё собрано, она поспевает снова." : "Плоды скоро поспеют снова.";
            p.Note = (have >= cap ? "Склад полон: " : "На складе: ") + (tree ? "дерево " : rock ? "камень " : "еда ") + have + " из " + cap + ". Место освободится для стройки.";
            if (berries && !marked && k == Flora.T_BUSH) p.Add(Do.Pick, "Собрать ягоды", true);      // step U1264
            if (marked) p.Add(Do.Unmark, "Снять отметку"); else p.Add(Do.Mark, tree ? "Срубить" : rock ? "Расколоть" : "Убрать куст", tree || rock); return p;
        }

        // step U841: an old place of the archipelago: its story, what the work takes and gives, how long it still goes on
        static PlaceCard Place(int k, Mysteries all, Construction town)
        {
            var q = Mysteries.LIST[k]; var p = new PlaceCard { Name = q.Name, Pic = "&" + k }; string gift = "Награда: " + all.GiftText(k) + ".";
            switch (all.Stage[k])
            {
                case Mysteries.UNSEEN: p.Line = q.Lead; p.Note = "Тайна архипелага. Осмотрите место, чтобы узнать его историю."; p.Add(Do.Study, "Осмотреть", true); break;
                case Mysteries.KNOWN: string lack = all.Lack(k); p.Line = q.Story; p.Note = lack == "" ? gift : lack + ". " + gift; p.Add(Do.Work, q.Act + ": " + Low(Construction.CostText(q.Wood, q.Planks, q.Stone)) + " · " + Construction.LeftText(all.Seconds(k)), lack == ""); int buy = Purchase.Missing(town, q.Wood, q.Planks, q.Stone); if (buy > 0 && town.Stock.Coins >= buy) p.Add(Do.Buy, "Докупить за " + Purchase.Coins(buy), true); break;      // Buy: step U860
                case Mysteries.WORK: int coins = all.SkipCost(k); p.Line = "Жители восстанавливают это место. Осталось " + Construction.LeftText(Math.Max(1, all.Left(k))) + "."; p.Note = gift; p.Add(Do.Skip, "Закончить сейчас: " + coins + " " + IslandCampaign.CoinWord(coins), all.CanSkip(k)); p.Add(Do.Watch, "Реклама: −30 мин · " + town.AdsLeft + " из " + Construction.AdsPerDay); break;
                case Mysteries.READY: p.Line = "Работа закончена. Жители нашли для вас подарок."; p.Note = gift; p.Add(Do.Take, "Забрать подарок", true); break;
                default: p.Line = q.After; p.Note = "Восстановлено тайн архипелага: " + all.Restored + " из " + all.Count + "."; p.Add(Do.List, "На карту"); break;
            }
            return p;
        }

        static string Low(string s) => s.ToLowerInvariant().Replace(" · ", ", ");
        void Add(Do what, string text, bool first = false) => Acts.Add(new Act { What = what, Text = text, First = first });

        // where the thing of a cell is touched: a tree by its crown
        public static double Up(int k) => k == Flora.T_TREE || k == Flora.T_ORCHARD || k == Flora.T_FRUIT ? .6 : k >= 10 ? .3 : .15;
    }
}
