// Step U841: the mysteries of the archipelago (the page's PLACES469 and its «Открытия архипелага»): seven old places, one on every land that has no monument of the voyages and one at home. The
// player looks at such a place and learns its story, gives materials, the residents restore it by the clock, and a present waits there. The page gives its own currency for them; here they give what
// cannot be bought at the store: a rare decoration of the trade ship, the design of a bigger house. A place keeps the cell it was given, on level ground near its own spot, and nothing is built there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Mystery
    {
        public string Key, Name, Lead, Story, Act, After;      // Act: what the residents do; After: what the place is once it stands again
        public int X, Z, Land, Wood, Planks, Stone;             // its own spot (the middle cell), the land, what the work takes
        public int GiftWood, GiftPlanks, GiftStone, GiftFood; public string Rare = "", Plan = "", House = "";      // Rare: a decoration of TradeShip.RARE; Plan: the style of a house, House: its design in the build menu
    }

    public sealed class Mysteries
    {
        public const int UNSEEN = 0, KNOWN = 1, WORK = 2, READY = 3, DONE = 4;
        const int FAR = 12, KNOWNPLAN = 10;                     // how far from its spot a place may stand; the planks given for a design that is known already

        public static readonly Mystery[] LIST =
        {
            new Mystery { Key = "circle", Name = "Круг первых поселенцев", X = 29, Z = 4, Land = 0, Wood = 8, GiftFood = 10, Rare = "statue",
                Lead = "Камни стоят полукругом вокруг старой чаши. Кто оставил здесь знак?", Story = "На камнях сохранился рисунок лодки. Первые жители отмечали здесь возвращение рыбаков.",
                Act = "Поднять камни", After = "В чаше снова горит огонь, и жители встречают здесь лодки." },
            new Mystery { Key = "frost", Name = "Врата инея", X = 13, Z = 64, Land = 4, Wood = 6, Stone = 12, GiftPlanks = 10, Rare = "vase",
                Lead = "Между снежными уступами видна древняя арка с голубым камнем.", Story = "Это не вход в крепость: арка указывала безопасный перевал. Под снегом нашлась расписная ваза с картой южных земель.",
                Act = "Укрепить арку", After = "Голубой камень снова светится, и перевал виден издалека." },
            new Mystery { Key = "cedar", Name = "Кедровое святилище", X = 55, Z = 16, Land = 2, Wood = 14, Planks = 6, GiftFood = 16, Rare = "birdhouse",
                Lead = "Среди снега сохранилась крыша небольшого горного святилища.", Story = "Путники оставляли здесь припасы для тех, кто придёт следом. В тайнике лежал скворечник тонкой работы.",
                Act = "Починить приют", After = "В приюте снова лежат припасы. Путник берёт нужное и оставляет своё." },
            new Mystery { Key = "tower", Name = "Заросшая башня", X = 38, Z = 85, Land = 5, Wood = 12, Stone = 10, GiftWood = 16, Plan = "forest", House = "bayForest2",
                Lead = "Из зелени поднимается круглая башня. Плющ скрыл и окна, и ступени.", Story = "Здесь жили лесные мастера: на стенах вырезаны листья всех деревьев. Сохранился чертёж большого лесного дома.",
                Act = "Расчистить башню", After = "С площадки видно весь лес. Мастера снова поднимаются сюда по утрам." },
            new Mystery { Key = "beacon", Name = "Береговой огонь", X = 57, Z = 97, Land = 6, Wood = 8, Stone = 14, GiftFood = 14, Rare = "vane",
                Lead = "На мысу лежит железная корзина, почерневшая от огня. Чайки свили в ней гнездо.", Story = "Здесь разводили огонь в туман, чтобы лодки не сели на мель. Рядом нашёлся старый флюгер.",
                Act = "Сложить башню огня", After = "Огонь горит и днём, и ночью, и рыбаки находят дорогу домой." },
            new Mystery { Key = "sun", Name = "Солнечные террасы", X = 17, Z = 117, Land = 7, Stone = 18, GiftPlanks = 14, Rare = "sundial", Plan = "stone", House = "bayStone2",
                Lead = "Белые ступени ведут к большому диску, размеченному по краю.", Story = "Диск был солнечными часами. Мастера оставили здесь приёмы каменной кладки и план прочного дома.",
                Act = "Собрать солнечные часы", After = "Тень идёт по кругу, и весь берег знает, который час." },
            new Mystery { Key = "ship", Name = "Остов «Ласточки»", X = 52, Z = 126, Land = 8, Wood = 10, Planks = 16, GiftStone = 16, Plan = "stilt", House = "bayStilt2",
                Lead = "На светлом берегу лежит старое судно. Нос всё ещё смотрит в открытое море.", Story = "Судно перевозило мастеров. В уцелевшем ларце лежат чертежи большого дома на сваях.",
                Act = "Сохранить остов", After = "«Ласточка» больше не разрушается. Дети играют здесь в дальние плавания." },
        };

        public readonly int[] Stage = new int[LIST.Length], Cell = new int[LIST.Length]; public readonly long[] Ends = new long[LIST.Length];      // Cell: its middle, −1: there was no room for it
        public Decor Decor; public Action<int> Finished;        // Finished: the clock has run out, the present waits
        readonly Construction town; readonly LandShape land; readonly Lands lands; readonly HashSet<int> mine = new HashSet<int>();
        public Mysteries(Construction town) { this.town = town; land = town.Land; lands = town.Lands; for (int k = 0; k < Cell.Length; k++) Cell[k] = -1; }

        // ---- where they stand
        public bool Placed(int k) => Cell[k] >= 0;
        public bool Open(int k) => Placed(k) && !lands.Hidden(Cell[k]);                                                 // it can be seen
        public int At(int c) { if (!mine.Contains(c)) return -1; int x = c % land.W, z = c / land.W; for (int k = 0; k < Cell.Length; k++) if (Placed(k) && Math.Abs(Cell[k] % land.W - x) <= 1 && Math.Abs(Cell[k] / land.W - z) <= 1) return k; return -1; }
        public int On(int land) => Array.FindIndex(LIST, p => p.Land == land);                                          // the place of a land, −1: none
        public int Count { get { int n = 0; for (int k = 0; k < Cell.Length; k++) if (Placed(k)) n++; return n; } }
        // step U853: the one to go to next: a present that waits, one not looked at, one that can be paid for, any other that is not done; −1: none
        public int Next() { int best = -1, rank = 9; for (int k = 0; k < Cell.Length; k++) { if (!Open(k) || Stage[k] == DONE) continue; int r = Stage[k] == READY ? 0 : Stage[k] == UNSEEN ? 1 : CanWork(k) ? 2 : 3; if (r < rank) { rank = r; best = k; } } return best; }
        public int Restored { get { int n = 0; for (int k = 0; k < Cell.Length; k++) if (Placed(k) && Stage[k] == DONE) n++; return n; } }

        // level ground of three cells by three with nothing on it but berries (wild: trees and boulders too, they are cleared; where nothing is free near the spot, anywhere on the land); its own cells of the last game count as free
        bool Room(int x, int z, int home, bool own, bool wild = false)
        {
            if (x < 1 || z < 1 || x >= land.W - 1 || z >= land.H - 1) return false; int h = land.Heights[land.Idx(x, z)]; if (h < 2 || land.Region[land.Idx(x, z)] != home) return false;
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
            {
                int a = land.Idx(x + i, z + j), o = land.Obj[a]; if (land.Heights[a] != h || land.Bld[a] != 0 || land.Path[a] != 0 || land.Rock[a] != 0 || land.Secret[a] != 0 || land.BridgeAt[a] != 0 || land.BridgeEnd[a] != 0 || land.StairCell[a] != 0 || land.Protected[a] != 0) return false;
                if (o != 0 && o != Flora.T_BUSH && o != Flora.T_BUSH_EMPTY && !(own && o == Flora.T_ARCH) && !(wild && (o == Flora.T_TREE || o == Flora.T_BOULDER)) || IslandCampaign.WonderAt(x + i, z + j) >= 0 || town.Works.VillageCell(a)) return false;
            }
            return true;
        }

        // once the land, its buildings and the saved cells are there: every place takes its cells, and nothing else will
        public void Settle()
        {
            if (land.ArtRevision < 455) return; int[] had = (int[])Cell.Clone(); foreach (int a in mine) land.Protected[a] = 0; mine.Clear(); land.Small.Clear();
            for (int k = 0; k < LIST.Length; k++)
            {
                var p = LIST[k]; int at = had[k] >= 0 && Room(had[k] % land.W, had[k] / land.W, p.Land, true) ? had[k] : -1, best = int.MaxValue;
                if (at < 0 && had[k] >= 0) for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int x = had[k] % land.W + i, z = had[k] / land.W + j; if (land.Inb(x, z) && land.Protected[land.Idx(x, z)] == 0 && land.Obj[land.Idx(x, z)] == Flora.T_ARCH) land.Obj[land.Idx(x, z)] = 0; }      // it has to move
                for (int wild = 0; wild < 3 && at < 0; wild++) for (int far = wild == 2 ? land.H : FAR, z = p.Z - far; z <= p.Z + far; z++) for (int x = p.X - far; x <= p.X + far; x++) { int d = (x - p.X) * (x - p.X) + (z - p.Z) * (z - p.Z); if (d < best && Room(x, z, p.Land, false, wild > 0)) { best = d; at = land.Idx(x, z); } }
                Cell[k] = at; if (at < 0) continue;
                for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int a = at + j * land.W + i; mine.Add(a); land.Protected[a] = 1; land.Obj[a] = Flora.T_ARCH; if (town.Folk != null) { town.Folk.Mark[a] = 0; town.Folk.RegrowT[a] = 0; } }
                for (int j = -1; j <= 4; j++) for (int i = -2; i <= 2; i++) if (land.Inb(at % land.W + i, at / land.W + j)) land.Small.Add(at + j * land.W + i);      // the trees before it are young ones, as before a monument
            }
            land.ObjVersion++; town.Version++;
        }

        // ---- what is done there
        public int Seconds(int k) => k < Pace.Mystery.Length ? Pace.Mystery[k] : 0;
        public int Left(int k) => Stage[k] == WORK ? (int)Math.Max(0, Ends[k] - town.NowSeconds()) : 0;
        public double Part(int k) => Stage[k] < WORK ? 0 : Stage[k] > WORK ? 1 : Math.Max(0, Math.Min(1, 1 - Left(k) / (double)Math.Max(1, Seconds(k))));
        public bool Study(int k) { if (!Open(k) || Stage[k] != UNSEEN) return false; Stage[k] = KNOWN; town.Version++; return true; }
        public string Lack(int k) => town.Lack(LIST[k].Wood, LIST[k].Planks, LIST[k].Stone);
        public bool CanWork(int k) => Open(k) && Stage[k] == KNOWN && Lack(k) == "";
        public bool Work(int k)
        {
            if (!CanWork(k)) return false; var p = LIST[k]; town.Stock.Wood -= p.Wood; town.Stock.Planks -= p.Planks; town.Stock.Stone -= p.Stone; Ends[k] = town.NowSeconds() + Seconds(k); Stage[k] = WORK; town.Version++; return true;
        }
        public int SkipCost(int k) => Pace.Coins(Left(k), Pace.SiteCoin);      // as at a building site
        public bool CanSkip(int k) => Stage[k] == WORK && town.Stock.Coins >= SkipCost(k);
        public bool Skip(int k) { if (!CanSkip(k)) return false; town.Stock.Coins -= SkipCost(k); Ends[k] = town.NowSeconds(); Update(); return true; }
        public bool AdBoost(int k) { if (Stage[k] != WORK || !town.SpendAd()) return false; Ends[k] -= Construction.AdSkipSeconds; Update(); return true; }
        public void Update() { long now = town.NowSeconds(); for (int k = 0; k < Stage.Length; k++) if (Stage[k] == WORK && now >= Ends[k]) { Stage[k] = READY; town.Version++; Finished?.Invoke(k); } }

        bool Knows(string plan) => town.Folk?.Bay != null && town.Folk.Bay.Licensed.Contains(plan);
        public string GiftText(int k)
        {
            var p = LIST[k]; var a = new List<string>(); string goods = Voyage.GiftText(Goods(k)); if (goods != "") a.Add(goods); if (p.Rare != "") a.Add("редкое украшение «" + RareName(p.Rare) + "»"); if (p.Plan != "" && !Knows(p.Plan)) a.Add("чертёж «" + Construction.Kinds[p.House].Name + "»"); return string.Join(", ", a);
        }
        string RareName(string k) => Decor != null && Decor.Kinds.TryGetValue(k, out var d) ? d.name : k;
        // wood, planks, stone, food; planks in place of a design that the settlement knows already
        public int[] Goods(int k) { var p = LIST[k]; return new[] { p.GiftWood, p.GiftPlanks + (p.Plan != "" && Stage[k] < DONE && Knows(p.Plan) ? KNOWNPLAN : 0), p.GiftStone, p.GiftFood }; }
        public bool Take(int k)
        {
            if (Stage[k] != READY) return false; var p = LIST[k]; var g = Goods(k); var s = town.Stock; s.Wood += g[0]; s.Planks += g[1]; s.Stone += g[2]; s.Food += g[3];
            if (p.Rare != "" && Decor != null) Decor.RareN[p.Rare] = Decor.Rare(p.Rare) + 1; if (p.Plan != "") town.Folk?.Bay?.Licensed.Add(p.Plan); Stage[k] = DONE; town.Version++; return true;
        }

        // ---- the saved game
        public void Save(SaveData s) { s.ms = (int[])Stage.Clone(); s.mc = (int[])Cell.Clone(); s.me = (long[])Ends.Clone(); }
        public void Load(SaveData s)
        {
            for (int k = 0; k < LIST.Length; k++)
            {
                Stage[k] = s.ms != null && k < s.ms.Length ? Math.Max(0, Math.Min(DONE, s.ms[k])) : 0; Cell[k] = s.mc != null && k < s.mc.Length && s.mc[k] >= 0 && s.mc[k] < land.N ? s.mc[k] : -1;
                Ends[k] = s.me != null && k < s.me.Length ? Math.Min(Math.Max(0, s.me[k]), town.NowSeconds() + Seconds(k)) : 0;      // the phone's clock was set back: not longer than the whole work
            }
        }
    }
}
