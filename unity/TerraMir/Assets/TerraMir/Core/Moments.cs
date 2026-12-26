// Step U911: when to look for what is not in the notebook yet. In this game the summer goes from its beginning to its end and back in 24 minutes, and an evening comes every five; the hints say «в конце лета» or «вечерами», but
// nothing told how late it is. Here is what each entry waits for, as its scene does (the parts of the summer are those the scenes ask for), how long that will take, and the words for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Moments
    {
        public readonly struct Span { public readonly double From, To; public readonly bool Dusk; public Span(double from, double to, bool dusk) { From = from; To = to; Dusk = dusk; } }     // of the summer, 0..1; Dusk: in the evening, else by day
        static Span Summer(double from, double to) => new Span(from, to, false);
        static Span Evening(double from = 0, double to = 1) => new Span(from, to, true);
        public const double MIDDLE = .3, END = .6, DUSK = .5, STEP = 5, FARTHEST = 5000;        // from there on it is the middle, the end of the summer; so dark an evening is; how the time ahead is looked through, s

        public static readonly Dictionary<string, Span> OF = new Dictionary<string, Span>
        {
            // by day
            ["duckling"] = Summer(0, .5), ["pyl288"] = Summer(0, .12), ["goldeneye264"] = Summer(.04, .35), ["tadp206"] = Summer(0, .25), ["grebe205"] = Summer(0, .35), ["lamb184"] = Summer(0, .4), ["plough159"] = Summer(0, .5), ["dig154"] = Summer(0, .5),
            ["shear100"] = Summer(0, .55), ["calf219"] = Summer(0, .35), ["brood153"] = Summer(0, .45), ["lapwing196"] = Summer(0, .3), ["lark113"] = Summer(0, .5), ["cuckoo110"] = Summer(0, .35), ["bgd307"] = Summer(0, .5), ["dandelion103"] = Summer(0, .34),
            ["fluff229"] = Summer(.35, .7), ["arb308"] = Summer(.4, 1), ["jelly234"] = Summer(.35, 1), ["chip253"] = Summer(.5, 1), ["gold247"] = Summer(.5, 1), ["sandpiper214"] = Summer(.5, 1), ["roe262"] = Summer(.55, 1), ["harvest173"] = Summer(.6, 1),
            ["mushstr258"] = Summer(.6, 1), ["ezh295"] = Summer(.6, 1), ["apple"] = Summer(.6, 1), ["thresh213"] = Summer(.65, 1), ["bsg290"] = Summer(.7, 1),
            // in the evening of one part of the summer
            ["chafer158"] = Evening(0, .15), ["woodcock162"] = Evening(0, .25), ["bittern176"] = Evening(0, .3), ["nightingale117"] = Evening(0, .3), ["owlet269"] = Evening(0, .7), ["bog315"] = Evening(.55), ["comet178"] = Evening(.6), ["bake138"] = Evening(.6), ["murmur"] = Evening(.6),
            // in any evening
            ["kupala"] = Evening(), ["trt521"] = Evening(), ["knr486"] = Evening(), ["lum482"] = Evening(), ["ory481"] = Evening(), ["htc470"] = Evening(), ["glg465"] = Evening(), ["glm420"] = Evening(), ["vlm419"] = Evening(), ["fil365"] = Evening(), ["krn363"] = Evening(),
            ["mlk309"] = Evening(), ["fkl286"] = Evening(), ["ent284"] = Evening(), ["uha279"] = Evening(), ["loon272"] = Evening(), ["nightjar257"] = Evening(), ["glowsea236"] = Evening(), ["glider222"] = Evening(), ["crayfish201"] = Evening(), ["swift189"] = Evening(),
            ["watch161"] = Evening(), ["lynx151"] = Evening(), ["badger140"] = Evening(), ["lamp93"] = Evening(), ["moon90"] = Evening(), ["wolf86"] = Evening(), ["heatflash"] = Evening(), ["bat"] = Evening(), ["ffly"] = Evening(), ["lantern"] = Evening(), ["hog"] = Evening(),
            ["mist"] = Evening(), ["moths"] = Evening(), ["bell"] = Evening(), ["stargazer"] = Evening(), ["owl"] = Evening(), ["star"] = Evening(), ["fire"] = Evening(), ["nhall"] = Evening(), ["tlk296"] = Evening(),
        };

        // phase(s), eve(s): how far the summer and the evening are s seconds from now
        public static bool Fits(Span q, double phase, double eve) => phase >= q.From && phase < q.To && q.Dusk == eve >= DUSK;
        // so many seconds till the entry can be met; 0: it can now; −1: it waits for no time (or for something else)
        public static double Wait(string key, Func<double, double> phase, Func<double, double> eve)
        {
            if (!OF.TryGetValue(key, out var q)) return -1;
            for (double s = 0; s <= FARTHEST; s += STEP) if (Fits(q, phase(s), eve(s))) return s;
            return -1;
        }
        public static string Chip(double wait) => wait < 0 ? "" : wait == 0 ? "Сейчас самое время" : "Придёт через " + Mins(wait);
        static string Mins(double s) => Math.Max(1, (int)Math.Ceiling(s / 60)) + " мин";

        // «Начало лета, вечер, идёт дождь»
        public static string Now(double phase, double eve, string sky) => Part(phase) + (eve >= DUSK ? ", вечер" : ", день") + (sky.Length > 0 ? ", " + sky : "");
        public static string Part(double phase) => phase < MIDDLE ? "Начало лета" : phase < END ? "Середина лета" : "Конец лета";
        // «Вечер через 3 мин, конец лета через 7 мин»: what comes next of each, the nearer first
        public static string Next(Func<double, double> phase, Func<double, double> eve)
        {
            bool dark = eve(0) >= DUSK; string part = Part(phase(0)), next = ""; bool day = false, summer = false;
            for (double s = STEP; s <= FARTHEST && !(day && summer); s += STEP)
            {
                if (!day && eve(s) >= DUSK != dark) { day = true; next = Add(next, dark ? "Утро" : "Вечер", s); }
                if (!summer && Part(phase(s)) != part) { summer = true; next = Add(next, Part(phase(s)), s); }
            }
            return next;
        }
        static string Add(string text, string what, double s) => (text == "" ? what : text + ", " + what.Substring(0, 1).ToLowerInvariant() + what.Substring(1)) + " через " + Mins(s);
    }
}
