// Step U912: what the settlement's comfort is good for, in words. Construction keeps two marks: with ComfortNeed a newcomer asks for less food, with twice as much every house has room for one more. The
// catalogue of decorations told of the first mark only, so a cosy settlement read «Уют 259 из 42» and never learned of the second.
using System;

namespace TerraMir.Core
{
    public static class Cosiness
    {
        // the mark that comes next; 0 when both are passed
        public static int Next(int has, int need) => has < need ? need : has < 2 * need ? 2 * need : 0;

        public static string Count(int has, int need) { int next = Next(has, need); return next == 0 ? "Уют " + has : "Уют " + has + " из " + next; }

        public static float Part(int has, int need) { int next = Next(has, need); return next == 0 ? 1 : Math.Max(0, has) / (float)Math.Max(1, next); }

        public static string Words(int has, int need) => has < need ? "Украшения у домов добавляют уют: новосёлу нужно меньше еды."
            : has < 2 * need ? "Новосёлу уже нужно меньше еды. Дальше: место в каждом доме." : "Очень уютно: в каждом доме помещается на жителя больше.";
    }
}
