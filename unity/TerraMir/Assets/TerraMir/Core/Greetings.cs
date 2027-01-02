// Step U1293: what a neighbour says to the one who comes back (Runtime/WelcomePanel): words for the hour, for a long time away and for what has been built meanwhile. Nothing in them tells whether he or she speaks or is spoken to.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Greetings
    {
        static readonly string[] ANY = { "Мы как раз о вас говорили.", "Без вас и чайник поёт не так.", "Ваша скамейка вас дождалась.", "У нас всё хорошо, только вас не хватало.", "Дети спрашивали, когда вы придёте.", "Вот теперь все в сборе." };
        static readonly string[][] HOURS =
        {
            new[] { "Роса ещё не высохла, а мы уже за работой.", "Петух сегодня проспал, зато вы вовремя.", "Садитесь завтракать, место есть.", "С утра и море тихое, и дела спорятся." },
            new[] { "Самое время пройтись по посёлку.", "Солнце высоко, работа идёт, заходите.", "Ветер сегодня добрый, паруса так и просятся в море.", "Обед на столе, присаживайтесь." },
            new[] { "Как раз к закату. Посидим у воды?", "Фонари уже зажигаем, идите на огонёк.", "День был хороший, есть что рассказать.", "Чай заварен, скамейка свободна." },
            new[] { "Тише, дети уже спят.", "Звёзды сегодня яркие, посидим?", "Маяк не спит, и мы ещё не ложились.", "Светлячки вышли вас встречать." }
        };
        static readonly string[] LONG = { "Мы уже хотели послать за вами лодку.", "Долго вас не было, а мы всё сберегли.", "Наконец-то! Столько всего надо показать.", "Каждый вечер оставляли для вас свет в окне." };
        static readonly string[] BUILT = { "Смотрите, сколько всего мы успели!", "Топоры ещё тёплые, идите смотреть.", "Строители ждут, что вы скажете." };

        // gone: seconds away; built: how many buildings were finished meanwhile; seed: the same gives the same words
        public static string Words(int hour, long gone, int built, int seed)
        {
            var all = new List<string>(HOURS[hour < 0 || hour >= HOURS.Length ? Vista.DAY : hour]); if (gone >= 2 * 86400) all.AddRange(LONG); else all.AddRange(ANY); if (built > 0) { all.AddRange(BUILT); all.AddRange(BUILT); } return all[(int)(Sculpt.Dice(seed, 17) * all.Count) % all.Count];
        }
        public static IEnumerable<string> All() { foreach (var s in ANY) yield return s; foreach (var l in HOURS) foreach (var s in l) yield return s; foreach (var s in LONG) yield return s; foreach (var s in BUILT) yield return s; }
    }
}
