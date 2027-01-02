// Step U712: what the panel of a touched building says in the campaign. The page has one line for it, where the state, the reason, the price of the next
// level and its use follow each other between dots. Here each has its place: a line for the state, a smaller one for the reason or for what comes next, a bar,
// the workers, and a button for everything that can be done, with its price or with what is lacking on it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BuildingCard
    {
        public enum Do { Collect, Seals, Terrace, Restore, Finish, Hurry, Improve, Upgrade, Trade, Finds, Voyage, Fishers, Ship, Leisure, Aims, Move, Cancel, Paint, Bridge, Buy, Way, Peek, Aboard, Fly, Boat, Help, Berries, Jam, Mow, Stones, Skyfire, Beacon }
        public struct Act { public Do What; public string Text; public bool Can, First; public string Word; public List<Sum> Price; }   // First: the one in the strong colour; Word and Price (step U732): the same said with pictures, null where there is no price
        public struct Sum { public string Glyph, Text; public bool Lack; }

        public string Name, Line = "", Note = "";
        public double Part = -1;                       // how far or how full, 0..1; below 0 there is no bar
        public int Workers, Places, Free;              // Places 0: nobody works here
        public readonly List<Act> Acts = new List<Act>();
        public readonly List<int> Who = new List<int>();                    // step U845: the residents who live or work here, by their place among all of them; the panel shows their faces
        public readonly List<Kids.Kid> Children = new List<Kids.Kid>();
        public int[] Cost;      // of what the card's «Докупить» buys the missing part (step U859): wood, planks, stone

        // other words on a button: a question before what cannot be taken back (step U850)
        public void Reword(Do what, string text) { for (int k = 0; k < Acts.Count; k++) if (Acts[k].What == what) { var a = Acts[k]; a.Text = a.Word = text; a.First = true; Acts[k] = a; } }

        // sail: this shipyard can send a ship; bay: the phase of the fishermen's bay; ship: the merchant lies at the pier
        public static BuildingCard Of(Building b, Construction town, bool sail = false, string bay = "", bool ship = false, IList<Kids.Kid> kids = null, bool look = false, bool away = false, bool fly = false, bool boat = false, bool help = false, bool berries = false, bool jam = false, bool mow = false, bool stones = false, bool salute = false, bool beacon = false)      // kids: all the children of the valley; look: the house can be looked into (step U1187); away: the expedition's ship set out from here (step U1237); fly: the balloon can rise by this camp (step U1240)
        {
            var c = new BuildingCard { Name = Construction.DisplayName(b) }; if (!Construction.Kinds.TryGetValue(b.T, out var d)) return c; long now = town.NowSeconds(); var st = town.Stock;
            // step U858: a place no builder can walk to says so, and its first button takes up the bridge
            if (b.Ruin)
            {
                c.Line = "Руины"; if (d.Restore == null) return c; bool far = town.Land.ArtRevision >= 455 && !town.Reached(b, town.Reach()); if (far) { c.Line = "Руины · строителям сюда не дойти"; if (!c.Lead(b, town)) c.Add(Do.Bridge, "Проложить мост", true, true); }
                c.Note = Construction.Promise(b.T); c.Pay(Do.Restore, "Восстановить", d.Restore, st); if (far) { int last = c.Acts.Count - 1; var a = c.Acts[last]; a.Can = false; c.Acts[last] = a; } else c.Offer(town, d.Restore); return c;
            }
            if (!b.Done)
            {
                c.Part = Math.Max(0, Math.Min(1, b.Prog)); c.Line = b.BuildSince > 0 ? "Строится, осталось " + Construction.LeftText(Math.Max(1, town.LeftSeconds(b))) : b.Nb > 0 ? "Строители за работой" : "Стройка ждёт"; if (b.BuildSince <= 0) { string why = town.SiteWhy(b); c.Note = Upper(why); if (why == Construction.WHY_NOWAY && town.Land.ArtRevision >= 455 && !c.Lead(b, town)) c.Add(Do.Bridge, "Проложить мост", true, true); }
                int cost = town.SkipCost(b); c.Add(Do.Finish, "Готово сейчас · " + cost + " " + IslandCampaign.CoinWord(cost) + town.Campaign.CoinsShort(cost), town.CanSkip(b), town.CanSkip(b)); c.Said("Готово сейчас", "coin", cost.ToString(), cost > st.Coins);
                c.Add(Do.Hurry, "−30 мин за рекламу · " + town.AdsLeft + " из " + Construction.AdsPerDay, town.CanAdBoost(b)); if (help) c.Add(Do.Help, "Помочь", true); /* step U1263 */ if (Construction.MoveRefusal(b) == "") c.Add(Do.Move, "Перенести", true); if (Construction.CanCancel(b)) c.Add(Do.Cancel, "Отменить", true); return c;      // step U850
            }
            // step U887: a building nobody can walk to says that before anything else
            bool cut = town.Access != null && town.Access.Cut(b); if (cut && !c.Lead(b, town)) c.Add(Do.Bridge, "Проложить мост", true, true);
            BuildingCard Told() { if (cut) c.Note = "Жителям сюда не дойти: " + (c.Acts[0].What == Do.Way ? town.Access.To(b).Wet ? "вода отрезала берег" : "вокруг крутой уступ" : "нужен мост"); return c; }
            var venue = IslandCampaign.Venue(b.T);
            if (venue != null)
            {
                int n = town.Campaign.Batches(b, now), coins = n * venue.Coins * b.Lvl; c.Line = venue.Offer + (b.Lvl == 2 ? " · доход двойной" : ""); c.Part = town.Campaign.Filled(b, now) / 3;
                int next = town.Campaign.NextIn(b, now); c.Note = n >= 3 ? "Касса полна, доход стоит" : "В кассе праздников: " + n + " из 3" + (next > 0 ? ", следующий через " + next + " мин" : "");
                if (coins > 0) { c.Add(Do.Collect, "Забрать +" + coins, true, true); c.Said("Забрать", "coin", "+" + coins, false); }
                if (look) c.Add(Do.Peek, b.T == Ringyard.KIND ? "Сыграть" : b.T == Grovetable.KIND ? "Угощать" : b.T == Vatyard.KIND ? "Покрасить" : "Послушать", true, coins == 0);      // step U1249: a fable is told there; step U1250: rings are thrown; step U1251: guests are served; step U1252: scarves are dyed
                if (b.Lvl == 1) { c.Add(Do.Improve, "Двойной доход · " + IslandCampaign.FestivalUpgrade + " монет" + town.Campaign.CoinsShort(IslandCampaign.FestivalUpgrade), st.Coins >= IslandCampaign.FestivalUpgrade); c.Said("Двойной доход", "coin", IslandCampaign.FestivalUpgrade.ToString(), st.Coins < IslandCampaign.FestivalUpgrade); }
                c.Add(Do.Leisure, "Весь досуг", true); if (Construction.MoveRefusal(b) == "") c.Add(Do.Move, "Перенести", true); return Told();
            }
            string info = town.Info(b); int dot = info.IndexOf(". ", StringComparison.Ordinal); c.Line = dot > 0 ? info.Substring(0, dot) : info; c.Note = dot > 0 ? info.Substring(dot + 2) : "";
            var up = b.T == "market" ? null : Construction.UpCost(b);
            if (b.T == "house")
            {
                town.Settle(); c.Who.AddRange(town.HomeFolk(b)); if (kids != null) foreach (var h in kids) if (h.B == b && h.Ok) c.Children.Add(h); int all = 2 * b.Lvl, left = Math.Max(0, all - c.Who.Count);
                c.Line = c.Who.Count == 0 ? "Пока никто не живёт" : left == 0 ? "Все места заняты: " + all : "Занято мест: " + c.Who.Count + " из " + all;
                c.Note = left == 0 ? Adorned(b) : "Новосёл стоит " + town.FolkPrice() + " еды"; if (look) c.Add(Do.Peek, "Заглянуть", true);
            }
            else if (b.T == "hall")
            {
                int folk = town.Folk != null ? town.Folk.People.Count : 0; c.Line = "Этап «" + IslandCampaign.Chapters[Math.Min(4, town.Campaign.Stage)] + "», " + town.Campaign.Stage + " из 4";
                c.Note = "Жителей " + folk + " из " + town.PopCap() + ", " + Cosiness.Count(town.Comfort(), town.ComfortNeed()).ToLowerInvariant() + ". Новосёл стоит " + town.FolkPrice() + " еды"; c.Add(Do.Aims, "Цели этапа", true, true);
            }
            else if (b.T == "store") { c.Line = "Вместимость " + town.StoreCap() + " каждого ресурса"; int most = Math.Max(Math.Max(st.Wood, st.Stone), Math.Max(st.Food, st.Planks)); c.Part = Math.Min(1, most / (double)Math.Max(1, town.StoreCap())); c.Note = Full(town); }
            else if (b.T == "portbank")
            {
                int ready = town.ReadySeals(now); double run = ready >= 2 || town.BankSince <= 0 ? ready : Math.Max(0, (now - town.BankSince) / (double)Construction.SealInterval); c.Part = Math.Min(1, run / 2); c.Line = "Марка каждые " + Construction.SealInterval / 60 + " мин, в запасах " + st.Seals;
                c.Note = ready >= 2 ? "Касса полна, банк ждёт" : "В кассе " + ready + " из 2, следующая через " + Construction.LeftText((int)Math.Max(1, Construction.SealInterval - Math.Max(0, now - town.BankSince) % Construction.SealInterval)); if (ready > 0) { c.Add(Do.Seals, "Забрать " + ready + (ready == 1 ? " марку" : " марки"), true, true); c.Said("Забрать", "seal", "+" + ready, false); }
            }
            else if (b.T == "teahouse") { c.Line = b.Lvl >= 2 ? "Летняя терраса открыта, уют +5" : "Уют +2"; c.Note = b.Lvl >= 2 ? "" : "Летняя терраса даст ещё 3 уюта. Марки дают портовый банк и памятники"; if (b.Lvl == 1) { c.Add(Do.Terrace, st.Seals > 0 ? "Открыть террасу · 1 марка" : "Терраса · нет марок", st.Seals > 0, st.Seals > 0); c.Said("Открыть террасу", "seal", "1", st.Seals < 1); } }
            else if (d.Max > 0 && !(b.T == "explorer" && town.Lands.FoundC)) Workplace(c, b, town);
            if (look && b.T != "house") c.Add(Do.Peek, b.T == Cruise.KIND ? "Прокатиться" : b.T == Shorecast.KIND ? "Порыбачить" : b.T == Marketstall.KIND ? "За прилавок" : b.T == Shipwrights.KIND ? "На стапель" : "Заглянуть", true);      // step U1192: the school, the cabinet of finds and the inn: until now one came there only from another house
            if (berries) c.Add(Do.Berries, "Собрать ягоды", true); /* step U1264 */ if (jam) c.Add(Do.Jam, "Сварить варенье", true); if (mow) c.Add(Do.Mow, "Накосить сена", true); if (stones) c.Add(Do.Stones, "Расколоть камень", true); if (salute) c.Add(Do.Skyfire, "Салют над заливом", true); if (beacon) c.Add(Do.Beacon, "На вахту", true); if (boat) c.Add(Do.Boat, "Ваша лодка", true); if (fly) c.Add(Do.Fly, "Полететь на шаре", true); if (b.T == "museum") c.Add(Do.Finds, "Коллекции", true, true); if (b.T == "market") c.Add(Do.Trade, "Торговать", true, true); if (sail) c.Add(Do.Voyage, "Снарядить плавание", true, true); if (away) c.Add(Do.Aboard, "На борт корабля", true, true);
            if (b.T == "pier")
            {
                if (ship) c.Add(Do.Ship, "Торговый корабль", true, true); if (bay == "home") c.Add(Do.Fishers, "Плыть к рыбакам", true, !ship); else if (bay == "visit") c.Add(Do.Fishers, "Починить настил", true, !ship);
            }
            if (up != null) c.Pay(Do.Upgrade, "Улучшить: " + (Construction.UpTxt.TryGetValue(b.T, out string gain) ? gain : "+1 работник"), up, st); if (up != null) c.Offer(town, up); if (Construction.MoveRefusal(b) == "") c.Add(Do.Move, "Перенести", true); if (Paintwork.Can(b)) c.Add(Do.Paint, "Покрасить", true); if (c.Line == "") c.Line = d.Desc; return Told();      // steps U847, U856
        }

        // step U1236: what makes this house a little different from the next one: a pot of the player's (step U1235), what the smith has put up (step U1227)
        static readonly string[] IRONS = { "подкова на счастье", "флюгер", "фонарь" };
        public static string Adorned(Building b)
        {
            if (Treatloaf.Read(b.Loaf) is Treatloaf t && t.Gone(Construction.Clock()) is int gone && gone < Treatloaf.PIECES) return (t.Golden ? "На столе пряники с вашим мёдом" : t.Sweet ? "На столе оладьи с вашим вареньем" : "На столе ваш " + t.Which) + (gone == 0 ? "" : !t.Sweet && !t.Golden ? ", осталось " + t.Bits(Treatloaf.PIECES - gone) : gone == Treatloaf.PIECES - 1 ? t.Golden ? ", остался один" : ", осталась одна" : ", осталось " + (Treatloaf.PIECES - gone)); if (b.Pic > 0) return "На стене картина, которую вы нарисовали"; if (Claypot.Read(b.Pot) is Claypot pot) return "В доме ваш подарок: " + char.ToLowerInvariant(pot.Name[0]) + pot.Name.Substring(1) + (Ownbed.Read(b.Posy) != null ? " с вашим букетом" : ""); if (Ownbed.Read(b.Posy) != null) return "В доме букет из вашего цветника"; var L = new List<string>(); for (int k = 0; k < IRONS.Length; k++) if ((b.Iron >> k & 1) != 0) L.Add(IRONS[k]); return L.Count == 0 ? "" : "От кузнеца: " + string.Join(", ", L);
        }
        // a number with its picture on a button that has no price: how many kinds of fish were caught
        public void Tally(Do what, string glyph, string text) { int k = Acts.FindIndex(a => a.What == what); if (k < 0) return; var it = Acts[k]; it.Word = it.Text; it.Price = new List<Sum> { new Sum { Glyph = glyph, Text = text } }; Acts[k] = it; }

        static void Workplace(BuildingCard c, Building b, Construction town)
        {
            c.Places = Construction.MaxW(b); c.Workers = town.Folk != null ? town.Folk.WorkersOf(b) : 0; if (town.Folk != null) for (int k = 0; k < town.Folk.People.Count; k++) if (town.Folk.People[k].Role == b) c.Who.Add(k); c.Free = town.Folk != null ? town.Folk.FreeFolk() : 0; string res = Supplies.From(b.T); if (res == "") return;
            bool goods = res == "furn" || res == "cloth"; int have = town.Stock.Get(res), cap = goods ? town.GoodsCap() : town.StoreCap(); bool full = have >= cap, seeks = town.Folk != null && town.Folk.Seeks(b.T), rest = res == "planks" && have >= Supplies.PLANKS_REST;      // seeks: step U884
            c.Line = Supplies.NameOf(res) + ": " + have + (have > cap ? ", места на " : " из ") + cap + (town.OutputBoosted && Array.IndexOf(Construction.BoostedWork, b.T) >= 0 ? " · добыча двойная" : ""); c.Part = Math.Min(1, have / (double)Math.Max(1, cap));
            c.Note = cap <= 0 ? "Нужен хотя бы один готовый дом" : full && seeks && c.Workers > 0 ? "Запас полон, работники ищут " + Doings.Sought(b.T) : full && !seeks ? "Запас полон, работники отдыхают" : rest ? "Досок достаточно, работники отдыхают" : c.Workers == 0 ? c.Free > 0 ? "Никто не работает: нажмите «+»" : "Никто не работает: нет свободных жителей, нужен ещё дом"
                : b.T == "sawmill" && town.Stock.Wood < 12 ? "Ждёт 12 дерева, сейчас " + town.Stock.Wood : c.Workers < c.Places && c.Free > 0 ? "Свободных жителей: " + c.Free : c.Workers < c.Places ? "Свободных жителей нет" : "Все места заняты";
        }

        static string Full(Construction town)
        {
            var L = new List<string>(); int cap = town.StoreCap(); foreach (var (res, name) in new[] { ("wood", "дерево"), ("stone", "камень"), ("food", "еда"), ("planks", "доски") }) if (town.Stock.Get(res) >= cap) L.Add(name); return L.Count == 0 ? "Места хватает" : "Полны: " + string.Join(", ", L);
        }

        // step U887: the button that has a way up to it made; false when there is none on dry land
        bool Lead(Building b, Construction town)
        {
            var p = town.Access?.To(b); if (p == null) return false; var cost = Approach.Cost(p);
            if (p.Wood + p.Stone == 0) Add(Do.Way, "Проложить подход", true, true); else { Pay(Do.Way, "Проложить подход", cost, town.Stock); Offer(town, cost); } return true;
        }

        void Add(Do what, string text, bool can, bool first = false) => Acts.Add(new Act { What = what, Text = text, Can = can, First = first });
        void Pay(Do what, string text, int[] cost, Stock st)
        {
            string lack = Short(cost, st); Add(what, text + " · " + (lack == "" ? Construction.CostText(cost[0], cost[1], cost[2]) : lack), lack == "", lack == "" && Acts.Count == 0);
            Said(text, cost[0] > 0 ? "wood" : "", cost[0].ToString(), cost[0] > st.Wood); if (cost[1] > 0) Also("planks", cost[1].ToString(), cost[1] > st.Planks); if (cost[2] > 0) Also("stone", cost[2].ToString(), cost[2] > st.Stone);
        }
        // step U859: what is missing can be bought at once (Core/Purchase)
        void Offer(Construction town, int[] cost)
        {
            int coins = Purchase.Missing(town, cost[0], cost[1], cost[2]); if (coins <= 0 || Acts.Exists(a => a.What == Do.Buy)) return; Cost = cost; bool can = town.Stock.Coins >= coins; Add(Do.Buy, "Докупить · " + coins + " " + IslandCampaign.CoinWord(coins) + town.Campaign.CoinsShort(coins), can, can); Said("Докупить", "coin", coins.ToString(), !can);
        }
        // the last button said with pictures: the words, then a picture with a number, red (lack) where there is not enough
        void Said(string word, string glyph, string text, bool lack) { var a = Acts[Acts.Count - 1]; a.Word = word; a.Price = new List<Sum>(); Acts[Acts.Count - 1] = a; if (glyph != "") Also(glyph, text, lack); }
        void Also(string glyph, string text, bool lack) => Acts[Acts.Count - 1].Price.Add(new Sum { Glyph = glyph, Text = text, Lack = lack });
        // «нужно ещё 3 камня, 2 доски»
        static string Short(int[] cost, Stock st)
        {
            var L = new List<string>(); if (cost[0] > st.Wood) L.Add("дерево " + (cost[0] - st.Wood)); if (cost[1] > st.Planks) L.Add("доски " + (cost[1] - st.Planks)); if (cost[2] > st.Stone) L.Add("камень " + (cost[2] - st.Stone)); return L.Count == 0 ? "" : "нужно ещё: " + string.Join(", ", L);
        }
        static string Upper(string s) { s = s.TrimStart(' ', '·'); return s == "" ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1); }
    }
}
