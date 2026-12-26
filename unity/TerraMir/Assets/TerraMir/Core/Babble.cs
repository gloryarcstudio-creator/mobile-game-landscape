// Step U936: a phrase without words, the same for the same speaker and turn: three to eight soft syllables (Core/Throats), one of them stressed, which sink toward the end, or rise when it is a question.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Babble
    {
        public static readonly string[] SOUNDS = { "La", "Mo", "De", "Nu", "Ri" };
        public static double Chance(double k, double turn, double what) { double w = Math.Sin(turn * 12.9898 + k * 78.233 + what * 37.719) * 43758.5453; return w - Math.Floor(w); }

        // what the k-th says in this turn: each syllable, when it comes, how high over the speaker's own voice; how long all of it is
        public static List<(string sound, double at, double high)> Phrase(int k, int turn, out bool asks, out double lasts)
        {
            var r = new List<(string, double, double)>(); int n = 3 + (int)(Chance(k, turn, 1) * 6); asks = Chance(k, turn, 2) < .3; double at = .05 + .25 * Chance(k, turn, 3), pace = .15 + .05 * Chance(k, 0, 4); int stress = (int)(Chance(k, turn, 5) * (n - 1));
            for (int q = 0; q < n; q++)
            {
                double u = q / (double)(n - 1), high = asks ? .98 + .30 * u * u * u : 1.08 - .16 * u; high *= (q == stress ? 1.10 : 1) * (.97 + .06 * Chance(k + q, turn, 6)); r.Add((SOUNDS[(int)(Chance(k * 7 + q, turn, 7) * SOUNDS.Length)], at, high));
                at += pace * (q == stress ? 1.35 : .85 + .3 * Chance(k + q, turn, 8)) + (n > 5 && q == n / 2 ? .16 : 0);      // a breath in the middle of a long one
            }
            lasts = at + .1; return r;
        }
    }
}
