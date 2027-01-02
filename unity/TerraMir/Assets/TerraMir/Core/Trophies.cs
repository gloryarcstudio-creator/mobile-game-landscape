// Step U1280: «Награды коллекций»: whoever has gathered half a shelf of the tab «Коллекции» (Core/Curios), or a week of postcards (Core/Daycard), is given one decoration that tells of it. There is one of each, like the statues
// (Core/Statues): it costs nothing, lies in the store until it is put down and goes back there when it is taken away. Nothing more is saved than that. The models are made in Core/Trophyware.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Trophy { public string Key, Of, Name, Says; public int At, T; }      // Of: the key of the shelf, "card": the postcards; At: so many things, 0: half the shelf

    public static class Trophies
    {
        public const string SHELF = "Награды коллекций", CARDS = "card"; public const int FIRST = Souvenirs.FIRST + 12;
        public static readonly Trophy[] LIST =
        {
            new Trophy { Key = "tr_post", Of = CARDS, At = 7, Name = "Почтовый столбик", Says = "Флажок поднят: значит, внутри письмо." },
            new Trophy { Key = "tr_geode", Of = "stone", Name = "Аметистовая друза", Says = "Снаружи просто камень. Внутри ночное небо." },
            new Trophy { Key = "tr_fount", Of = "fish", Name = "Фонтан с рыбкой", Says = "Исполняет желания, если попросить шёпотом." },
            new Trophy { Key = "tr_prow", Of = "figure", Name = "Хозяйка волн", Says = "Прошла все моря и попросилась на берег." },
            new Trophy { Key = "tr_basket", Of = "berry", Name = "Корзина-великан", Says = "Столько ягод сразу не съесть. Но все пробуют." },
            new Trophy { Key = "tr_sideboard", Of = "jam", Name = "Буфет с вареньем", Says = "Ключ потеряли. Ложки, к счастью, на месте." },
            new Trophy { Key = "tr_hare", Of = "meadow", Name = "Зелёный заяц", Says = "Подстрижен так ловко, что на него лают собаки." },
            new Trophy { Key = "tr_book", Of = "tale", Name = "Каменная книга", Says = "Открыта на самом интересном месте." },
            new Trophy { Key = "tr_spark", Of = "sky", Name = "Застывший салют", Says = "Вспыхнул над заливом и решил остаться." },
            new Trophy { Key = "tr_cask", Of = "honey", Name = "Медовая бочка", Says = "Пчёлы считают, что она всё ещё их." },
            new Trophy { Key = "tr_tower", Of = "cat", Name = "Кошкина башня", Says = "Построена для шести кошек. Влезает одна." },
            new Trophy { Key = "tr_hound", Of = "dog", Name = "Бронзовый пёс", Says = "Ждёт в любую погоду. Палочку не отдаёт." },
            new Trophy { Key = "tr_bell", Of = "beacon", Name = "Судовой колокол", Says = "Один удар: корабль дома. Два: пора ужинать." },
            new Trophy { Key = "tr_bush", Of = "seek", Name = "Куст с ногами", Says = "Дети уверяют, что это просто куст." },
            new Trophy { Key = "tr_palette", Of = "art", Name = "Палитра великана", Says = "Краски не сохнут: великан обещал вернуться." },
            new Trophy { Key = "tr_scallop", Of = "sand", Name = "Ракушка с жемчужиной", Says = "Море принесло её ночью и ничего не объяснило." },
            new Trophy { Key = "tr_garland", Of = "garland", Name = "Праздничный шест", Says = "Вокруг него водят хоровод. Иногда даже куры." },
            new Trophy { Key = "tr_cairn", Of = "skim", Name = "Башенка из камней", Says = "Держится на честном слове и на хорошем глазомере." },
        };
        static Trophies() { for (int k = 0; k < LIST.Length; k++) LIST[k].T = FIRST + k; }

        public static int Of(string key) { for (int k = 0; k < LIST.Length; k++) if (LIST[k].Key == key) return k; return -1; }
        public static int For(string shelf) { for (int k = 0; k < LIST.Length; k++) if (LIST[k].Of == shelf) return k; return -1; }
        public static bool Is(int t) => t >= FIRST && t < FIRST + LIST.Length;
        public static int Asks(int k, int all) => LIST[k].At > 0 ? LIST[k].At : (all + 1) / 2;
        public static void Join(Decor decor) { foreach (var s in LIST) { var d = new DecorKind { k = s.Key, name = s.Name, desc = s.Says, t = s.T, rare = true }; decor.Kinds[d.k] = d; decor.ByT[d.t] = d; } }

        // what the shelves have earned and is neither in the store nor in the valley; returns those that came
        public static List<int> Give(Decor decor, LandShape land, Curios shelves, int cards)
        {
            List<int> came = null; if (shelves == null || !decor.Kinds.ContainsKey(LIST[0].Key)) return came; bool[] stands = null; for (int k = 0; k < LIST.Length; k++)
            {
                if (!Earned(k, shelves, cards) || decor.Rare(LIST[k].Key) > 0) continue; if (stands == null) { stands = new bool[LIST.Length]; for (int c = 0; c < land.N; c++) if (Is(land.Obj[c])) stands[land.Obj[c] - FIRST] = true; }
                if (!stands[k]) { decor.RareN[LIST[k].Key] = 1; (came ??= new List<int>()).Add(k); }
            }
            return came;
        }
        public static bool Earned(int k, Curios shelves, int cards) { if (LIST[k].Of == CARDS) return cards >= LIST[k].At; var s = shelves.Shelves.Find(q => q.Key == LIST[k].Of); return s != null && s.List.Count > 0 && s.Found >= Asks(k, s.List.Count); }
        public static string Said(List<int> came) => came.Count == 1 ? "Награда за коллекцию: «" + LIST[came[0]].Name + "»" : "Награды за коллекции: " + came.Count;
        // what is still missing, for the shelf's head
        public static string Left(int k, int found, int all) { int n = Asks(k, all) - found; return n <= 0 ? "" : "ещё " + n + " до награды"; }
    }
}
