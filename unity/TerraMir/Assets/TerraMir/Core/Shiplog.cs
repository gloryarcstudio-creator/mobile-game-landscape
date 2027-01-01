// Step U1237: the log of the expedition's ship. A voyage takes hours (Core/Pace), and all that time the ship lies off the shore it is to find. Now its crew keeps a log: nine entries, the next one whenever a ninth of the
// time is over: how it set out, five from the open sea (others on every voyage), three before the land, which hint at who lives there. Runtime/AboardPanel shows it, and the line «Пока ждёте» says when there is something new in it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Shiplog
    {
        public struct Entry { public double At; public string Text; }      // At: how much of the voyage was over, 0…1
        public const int SEA = 5, SHORE = 3, ALL = 1 + SEA + SHORE;

        const string FIRST = "Подняли паруса. С причала нам машут платками";
        static readonly string[] OPEN =
        {
            "Ветер попутный. Кок испёк блины на всю команду", "За кормой увязались дельфины, прыгают наперегонки", "Юнга завязал морской узел. Развязываем втроём", "Чайки уселись на рею и катаются бесплатно",
            "Полный штиль. Поём песни, чтобы ветер проснулся", "Кок сварил уху. Добавки просили даже чайки", "Встретили кита. Он вежливо пропустил нас вперёд", "Штурман сверил карту по солнцу: идём верно",
            "Прошёл тёплый дождь, набрали полную бочку воды", "Выловили бутылку. В ней рецепт варенья", "Вымыли палубу до блеска, в неё смотрятся облака", "Летучие рыбки перемахнули через нос корабля",
            "Нашли в трюме кота. Назначили его боцманом", "Зажгли фонарь на корме, пьём чай с мёдом", "Капитан вспоминал, как однажды заблудился в тумане", "Залатали парус. Заплатка вышла в горошек",
        };
        static readonly string[][] NEAR =
        {
            null,
            new[] { "Впереди облака до самой воды. Пахнет тёплой травой", "Из-под облаков слышно ржание. Неужели лошади?", "Разглядели песчаный берег. Готовим шлюпку" },
            new[] { "Похолодало. Достали шапки и тёплые рукавицы", "Над облаками кружат орлы. Значит, там горы", "В просвете блеснул снег. Готовим шлюпку" },
            new[] { "Ветер принёс запах хвои и грибов", "Кто-то большой протрубил в лесу. Кажется, лось", "Из тумана показались верхушки елей. Готовим шлюпку" },
            new[] { "Берег тянется без конца. Это большая земля", "Слышен топот: идёт целое стадо", "Нашли тихую бухту с ровным дном. Готовим шлюпку" },
            new[] { "Жарко. Вся команда ходит в соломенных шляпах", "Из чащи кричит кто-то с очень большим клювом", "По воде плывут цветы. Готовим шлюпку" },
            new[] { "Птиц столько, что не слышно капитана", "На камне стоит кто-то во фраке. Гостей встречает?", "Насчитали сто гнёзд и сбились. Готовим шлюпку" },
            new[] { "Солнце печёт, палуба тёплая, как печка", "Над облаками показалась чья-то голова на длинной шее", "На песке следы размером с таз. Готовим шлюпку" },
            new[] { "Вода такая прозрачная, что видно дно", "Под килем проплыла черепаха, помахала ластой", "Вокруг лодки пёстрые рыбы. Готовим шлюпку" },
        };

        // which of them stands at place n (0…ALL − 1) of the voyage to this land
        public static string Text(int land, int n)
        {
            if (land < 1 || land >= NEAR.Length || n < 0 || n >= ALL) return ""; if (n == 0) return FIRST; if (n > SEA) return NEAR[land][n - 1 - SEA];
            // other ones on each voyage, none of them twice on one: steps of 3 through the sixteen
            return OPEN[(land * 5 + (n - 1) * 3) % OPEN.Length];
        }
        public static double When(int n) => n * .96 / ALL;

        // what has been written until now, the oldest first
        public static List<Entry> Written(int land, double over) { var L = new List<Entry>(); if (land < 1 || land >= NEAR.Length) return L; for (int n = 0; n < ALL && When(n) <= over + 1e-9; n++) L.Add(new Entry { At = When(n), Text = Text(land, n) }); return L; }
        public static int Count(int land, double over) { int n = 0; if (land > 0 && land < NEAR.Length) while (n < ALL && When(n) <= over + 1e-9) n++; return n; }

        // the time of an entry, as a clock shows it: «14:20», «вчера 21:05», «3 мая 9:40»
        static readonly string[] MONTHS = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        public static string Clock(DateTime at, DateTime now) { string t = at.Hour + ":" + at.Minute.ToString("00"); int days = (int)(now.Date - at.Date).TotalDays; return days == 0 ? t : days == 1 ? "вчера " + t : at.Day + " " + MONTHS[at.Month - 1] + " " + t; }

        // how many of the entries the player has read: «land:count»
        public static int Read(string saved, int land) { var q = (saved ?? "").Split(':'); return q.Length == 2 && int.TryParse(q[0], out int k) && k == land && int.TryParse(q[1], out int n) ? Math.Max(0, n) : 0; }
    }
}
