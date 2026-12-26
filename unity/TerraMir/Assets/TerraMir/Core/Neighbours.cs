// Step U896: letters from the neighbouring islands. Whoever keeps up with the campaign has done every goal and deed after some four days, and the full stores were good for nothing. Once «Союз островов»
// is open three settlements write by turns: they ask for goods, a boat takes them over by the clock, and the answer comes back with it. After the 1st, 3rd, 6th and 10th letter there is a present, an
// adornment that nobody else makes (Core/Souvenirs). No coins, seals or amber for it. ON = false takes the letters out of the game; presents that were given stay with the player.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Letter { public string Says; public string[] Goods; public int[] N; }
    public sealed class Neighbour { public string Name, From, Who, Pic; public Letter[] Letters; public string[] Thanks; }      // From: after «лодка из»; Who: who writes; Pic: the decoration that stands for them

    public sealed class Neighbours
    {
        public static bool ON = true;
        public const int QUIET = 0, ASKS = 1, AWAY = 2, BACK = 3, STAGE = 4;

        static Letter L(string says, string a, int n, string b = null, int m = 0) => new Letter { Says = says, Goods = b == null ? new[] { a } : new[] { a, b }, N = b == null ? new[] { n } : new[] { n, m } };
        public static readonly Neighbour[] LIST =
        {
            new Neighbour { Name = "Тихая Гавань", From = "Тихой Гавани", Who = "рыбачка Устинья", Pic = "ks_anchor", Letters = new[]
                {
                    L("Шторм унёс мостки у причала. Пришлите досок, починим всем посёлком.", "planks", 12, "wood", 8),
                    L("Рыба ушла на глубину, а ребятишки просят добавки. Выручите едой?", "food", 30),
                    L("Строим сарай для лодок. Брёвен на полстены не хватило.", "wood", 24, "stone", 8),
                    L("Шьём новые паруса, старые все в заплатах. Нужна ткань.", "cloth", 4, "food", 10),
                    L("Волнорез осел, и волна бьёт прямо в окна. Нужен камень.", "stone", 24),
                    L("У нас свадьба! Гостей много, а сидеть не на чем.", "furn", 4, "food", 16),
                }, Thanks = new[] { "Мостки стоят крепче прежнего. Ждём вас на уху!", "Дети передали вам рисунок: вы на нём с большой рыбой.", "Весь посёлок машет вам с причала платками." } },
            new Neighbour { Name = "Высокий Луг", From = "Высокого Луга", Who = "пастух Захар", Pic = "ks_cairn", Letters = new[]
                {
                    L("Ручей размыл тропу к пастбищу. Нужны доски на мостик.", "planks", 10, "wood", 6),
                    L("Овец прибавилось, а хлев прежний. Поможете с брёвнами?", "wood", 20, "stone", 10),
                    L("На перевале туман, обозы стоят. Пришлите припасов.", "food", 34),
                    L("Печь в приюте треснула, а путники мёрзнут.", "stone", 22),
                    L("В приюте для путников голые стены. Нужны лавки и одеяла.", "furn", 3, "cloth", 3),
                    L("Скоро праздник костров: огни зажигают на каждой горе.", "wood", 26, "food", 12),
                }, Thanks = new[] { "Захар играет в рог в вашу честь. Прислушайтесь к ветру!", "Овцы здоровы, сыр удался, и первый круг за вами.", "Теперь путники спрашивают дорогу к вашему острову." } },
            new Neighbour { Name = "Стеклянный Мыс", From = "Стеклянного Мыса", Who = "мастерица Аглая", Pic = "ks_globes", Letters = new[]
                {
                    L("Печь для стекла ест дрова день и ночь, и наши кончились.", "wood", 26),
                    L("Вазы готовы, а везти их не в чем. Нужны доски на ящики.", "planks", 14),
                    L("Приехали ученики, шумные и голодные. Поможете с едой?", "food", 32),
                    L("Песок просеяли, а новую печь сложить не из чего.", "stone", 26),
                    L("Заворачиваем вазы, чтобы не побились в дороге. Нужна ткань.", "cloth", 5),
                    L("Открываем мастерскую для гостей: нужны столы и полки.", "furn", 4, "planks", 8),
                }, Thanks = new[] { "Аглая выдула шар и увидела в нём ваш остров.", "Ученики сделали первую вазу. Кривая, зато от души.", "Вечером наш мыс светится, как шкатулка. Это и ваш свет." } },
        };

        // friendship is the letters answered
        public readonly int[] State = new int[LIST.Length], Which = new int[LIST.Length], Friendship = new int[LIST.Length]; public readonly long[] Until = new long[LIST.Length];
        public Decor Decor; public event Action<int> Came;      // a letter has come, or the boat is back
        readonly Construction town; public Neighbours(Construction town) { this.town = town; }

        public bool Open => ON && town.Land.ArtRevision >= 455 && town.Campaign.Active && town.Campaign.Stage >= STAGE;
        public int Waiting() { int n = 0; if (Open) for (int k = 0; k < LIST.Length; k++) if (State[k] == BACK || State[k] == ASKS && Lack(k) == "") n++; return n; }      // something can be done for so many
        public Letter Of(int k) => LIST[k].Letters[Which[k] % LIST[k].Letters.Length];

        // the better they know each other, the more they ask for: a tenth more with each letter, twice as much at most, and never more than the store holds
        public int Asks(int k, int good) { var l = Of(k); int cap = l.Goods[good] == "furn" || l.Goods[good] == "cloth" ? town.GoodsCap() : town.StoreCap(); return Math.Max(1, Math.Min(cap, l.N[good] * (10 + Math.Min(10, Friendship[k])) / 10)); }

        // whether somebody makes these goods here, or enough of them lie in the store
        bool Had(Letter l) { for (int g = 0; g < l.Goods.Length; g++) { string r = l.Goods[g]; if (town.Stock.Get(r) >= l.N[g]) continue; if (!town.List.Exists(b => b.Done && !b.Ruin && Supplies.From(b.T) == r)) return false; } return true; }

        public void Update()
        {
            if (!Open) return; long now = town.NowSeconds();
            for (int k = 0; k < LIST.Length; k++)
            {
                if (State[k] == QUIET && Until[k] == 0) Until[k] = now + Pace.LetterFirst[k];
                if (now < Until[k] || State[k] != QUIET && State[k] != AWAY) continue;
                if (State[k] == AWAY) State[k] = BACK;
                else { var l = LIST[k].Letters; int n = 0; while (n < l.Length && !Had(l[(Which[k] + n) % l.Length])) n++; if (n == l.Length) { Until[k] = now + 60; continue; } Which[k] = (Which[k] + n) % l.Length; State[k] = ASKS; }
                town.Version++; Came?.Invoke(k);
            }
        }

        static readonly string[] ACC = { "дерево", "камень", "еду", "доски", "мебель", "ткань" }, RES = { "wood", "stone", "food", "planks", "furn", "cloth" }; static string Acc(string r) => ACC[Array.IndexOf(RES, r)];
        // «доски 12 и дерево 8»
        public string Goods(int k) { var l = Of(k); string s = ""; for (int g = 0; g < l.Goods.Length; g++) s += (g > 0 ? " и " : "") + Supplies.NameOf(l.Goods[g]).ToLowerInvariant() + " " + Asks(k, g); return s; }
        public string Wants(int k) { var l = Of(k); return LIST[k].Name + " просит " + Acc(l.Goods[0]) + (l.Goods.Length > 1 ? " и " + Acc(l.Goods[1]) : ""); }
        // what is not there yet, "" when all of it is
        public string Lack(int k) { var l = Of(k); string s = ""; for (int g = 0; g < l.Goods.Length; g++) { int n = Asks(k, g) - town.Stock.Get(l.Goods[g]); if (n > 0) s += (s != "" ? ", " : "") + Supplies.NameOf(l.Goods[g]).ToLowerInvariant() + " " + n; } return s; }
        public int Left(int k) => (int)Math.Max(0, Until[k] - town.NowSeconds());

        public bool Send(int k)
        {
            if (!Open || State[k] != ASKS || Lack(k) != "") return false; var l = Of(k); for (int g = 0; g < l.Goods.Length; g++) town.Stock.Add(l.Goods[g], -Asks(k, g));
            State[k] = AWAY; Until[k] = town.NowSeconds() + Pace.LetterTrip[k]; town.Version++; return true;
        }

        // the answer is read: what they say, and the presents that came with it (places in Souvenirs.LIST, or null)
        public string Take(int k, out List<int> came)
        {
            came = null; if (!Open || State[k] != BACK) return null; string says = LIST[k].Thanks[Friendship[k] % LIST[k].Thanks.Length];
            Friendship[k]++; Which[k] = (Which[k] + 1) % LIST[k].Letters.Length; State[k] = QUIET; Until[k] = town.NowSeconds() + Pace.LetterRest; if (Decor != null) came = Souvenirs.Give(Decor, town.Land, Friendship); town.Version++; return says;
        }

        // the answer to the letter of now brings a present
        public bool Gift(int k) { int s = Souvenirs.Next(k, Friendship[k]); return s >= 0 && Souvenirs.LIST[s].At == Friendship[k] + 1; }
        // «до подарка ещё 2 письма», "" when they have given all they have
        public string Ahead(int k) { int s = Souvenirs.Next(k, Friendship[k]); if (s < 0) return ""; int n = Souvenirs.LIST[s].At - Friendship[k]; return Gift(k) ? "подарок придёт с ответом" : "до подарка " + n + " " + Outcome.Word(n, "письмо", "письма", "писем"); }
        // how far it is from the last present to the next one
        public double Part(int k) { int s = Souvenirs.Next(k, Friendship[k]); if (s < 0) return 1; int from = 0; foreach (int n in Souvenirs.STEPS) if (n <= Friendship[k]) from = n; return (Friendship[k] - from) / (double)(Souvenirs.LIST[s].At - from); }

        static long Longest(int k) => Math.Max(Pace.LetterRest, Math.Max(Pace.LetterFirst[k], Pace.LetterTrip[k]));
        public void Shift(Func<long, long, long> until) { for (int k = 0; k < Until.Length; k++) Until[k] = until(Until[k], Longest(k)); }      // the phone's clock was set back (Core/ClockBack)
        public void Save(SaveData s) { bool any = false; foreach (long t in Until) any |= t != 0; if (!any) return; s.nbS = (int[])State.Clone(); s.nbW = (int[])Which.Clone(); s.nbF = (int[])Friendship.Clone(); s.nbU = (long[])Until.Clone(); }
        public void Load(SaveData s)
        {
            int At(int[] a, int k, int most) => a != null && k < a.Length ? Math.Max(0, Math.Min(most, a[k])) : 0;
            for (int k = 0; k < LIST.Length; k++) { State[k] = At(s.nbS, k, BACK); Which[k] = At(s.nbW, k, LIST[k].Letters.Length - 1); Friendship[k] = At(s.nbF, k, 9999); Until[k] = s.nbU != null && k < s.nbU.Length ? Math.Min(Math.Max(0, s.nbU[k]), town.NowSeconds() + Longest(k)) : 0; }
        }
    }
}
