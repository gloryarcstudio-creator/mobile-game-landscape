// Step U936: what residents who stand together say to each other. No words: a few soft syllables in the speaker's own voice (Core/Throats, the same height as the greeting), which rise at the end when it is a question; the other one
// sometimes hums to it. Only the talk nearest to the middle is heard, on a walk or from close by, and it is quieter than anything the game itself has to tell.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SmallTalk
    {
        public const double REACH = 6, FROM = 14, LOUD = .34;      // so far from the middle; the view so near; a syllable right there

        public Action<string, double, double, double> Say;         // the voice, how high, how loud, in how many seconds
        public Func<int, bool> Speaks = k => false; public Func<int, int> With = k => 0;      // Core/Manners
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public int Said;                                           // phrases
        readonly Func<List<Folk.Person>> folk; int last = -1;
        public SmallTalk(Func<List<Folk.Person>> folk) { this.folk = folk; }

        public void Update(double t)
        {
            int turn = (int)Math.Floor(t / Manners.TURN); if (Say == null || turn == last) return; double zoom = Math.Min(1, (FROM - CamDist()) / 5); if (zoom <= 0) return; if (t / Manners.TURN - turn > .35) { last = turn; return; }      // too late for this turn
            var all = folk(); int best = -1; double near = REACH; for (int k = 0; k < all.Count; k++) if (Speaks(k)) { double d = TerraMath.JsHypot(all[k].X + all[k].DX - CamX(), all[k].Z + all[k].DZ - CamZ()); if (d < near) { near = d; best = k; } }
            if (best < 0) return; last = turn; Said++; double part = 1 - near / REACH, loud = LOUD * zoom * part * (.4 + .6 * part); Throats.Greeting(best, false, out double own); var phrase = Babble.Phrase(best, turn, out bool asks, out double lasts); foreach (var (sound, at, high) in phrase) Say(sound, own * high, loud, at);
            if (Babble.Chance(best, turn, 9) > (asks ? .75 : .30)) return; int other = -1; double beside = Manners.NEAR * 1.2; for (int k = 0; k < all.Count; k++) if (k != best && With(k) > 0) { double d = TerraMath.JsHypot(all[k].X + all[k].DX - all[best].X - all[best].DX, all[k].Z + all[k].DZ - all[best].Z - all[best].DZ); if (d < beside) { beside = d; other = k; } }
            if (other >= 0) { Throats.Greeting(other, false, out double theirs); Say(asks || Babble.Chance(other, turn, 10) < .3 ? "Aha" : "Mhm", theirs, loud * .8, lasts + .05); }      // the other one answers
        }
    }
}
