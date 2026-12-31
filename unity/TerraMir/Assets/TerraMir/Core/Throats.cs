// The voices of the animals (step U928). The page's cow was a saw that slides from one tone to another, and so were the dog and the rooster. A voice is a
// throat and a mouth: the throat buzzes, whistles or only breathes, no two swings of it quite alike, and the mouth, which opens and shuts, lets through
// what suits its shape. Each call is a few moments with the height of the voice, its strength and the shape of the mouth, and between them all of it
// slides. Say may be called from the game at any time, Render is called by the audio thread and makes no garbage.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Throats
    {
        const int VOICES = 10, WAITING = 32, STEP = 32, F = 7;

        static readonly string[] KINDS = { "saw", "pulse", "tone", "breath" };
        // name, how the throat sounds (saw, pulse, tone, breath), how rough it is, how fast and how much it trembles (height, strength), its loudness, the third shape of the mouth;
        // then its moments: seconds, hertz, strength, first and second shape of the mouth (hertz), breath
        static readonly string[] CALLS =
        {
            "Moo saw .12 0 0 0 1.03 2300 : 0 98 0 260 700 .02, .12 128 .6 270 720 .02, .5 168 1 430 920 .03, 1.05 160 .95 540 1000 .04, 1.6 104 0 330 780 .03",
            "Baa saw .22 10.5 .03 .8 1.76 2700 : 0 250 0 300 1200 .05, .07 285 .6 420 1400 .08, .2 300 1 780 1550 .12, .65 285 .8 740 1500 .12, .95 255 0 600 1350 .1",
            "Bark saw .55 0 0 0 1.40 2700 : 0 360 0 450 1200 .5, .018 540 1 620 1350 .4, .07 430 .75 880 1550 .35, .15 230 0 600 1200 .3, .25 350 0 450 1200 .5, .268 510 .9 620 1350 .4, .32 410 .7 860 1500 .35, .41 220 0 600 1200 .3",
            "Howl tone .02 5.2 .012 .1 0.78 0 : 0 300 0 0 0 .02, .3 390 .6 0 0 .02, .6 530 1 0 0 .03, 1.5 545 .95 0 0 .03, 2.1 430 .6 0 0 .03, 2.6 330 0 0 0 .02",
            "Meow saw .05 0 0 0 0.48 3100 : 0 470 0 380 2000 .03, .08 610 .55 420 2150 .03, .24 770 1 900 1700 .05, .46 660 .85 780 1250 .05, .72 430 0 420 850 .03",
            "Roar saw .9 0 0 0 1.60 1500 : 0 62 0 300 700 .4, .15 88 .7 380 800 .5, .5 104 1 560 1050 .6, 1 84 .8 500 950 .55, 1.6 52 0 320 700 .4",
            "Neigh saw .25 9.5 .11 .45 0.71 3200 : 0 700 0 800 1800 .1, .1 1250 .9 950 2000 .12, .35 1150 1 1000 2100 .12, .8 720 .8 850 1700 .15, 1.25 420 0 600 1300 .2",
            "Grunt saw .85 0 0 0 2.54 2100 : 0 80 0 300 850 .3, .03 112 1 380 980 .4, .14 84 .6 340 900 .4, .19 70 0 300 850 .3, .27 80 0 300 850 .3, .3 106 .9 400 1000 .4, .42 78 .5 340 900 .4, .47 70 0 300 850 .3",
            "Trumpet saw .3 0 0 0 0.84 2900 : 0 300 0 600 1300 .1, .07 420 .8 700 1500 .1, .22 600 1 850 1700 .12, .65 640 .9 900 1800 .12, .95 430 0 650 1400 .15",
            "Snort breath 0 27 0 .7 2.75 3400 : 0 100 0 600 1700 1, .04 100 1 750 1900 1, .2 100 .6 650 1600 1, .42 100 0 550 1400 1",
            "Honk saw .3 0 0 0 1.08 2800 : 0 330 0 700 1400 .1, .02 430 1 950 1600 .12, .13 405 .8 900 1500 .12, .19 340 0 700 1300 .1, .26 330 0 700 1400 .1, .28 450 .95 980 1650 .12, .42 390 .7 880 1500 .12, .5 320 0 700 1300 .1",
            "Quack saw .45 0 0 0 2.24 2900 : 0 280 0 800 1700 .1, .012 330 1 1050 1950 .12, .1 270 .6 950 1800 .12, .13 240 0 800 1600 .1, .17 280 0 800 1700 .1, .182 315 .85 1050 1950 .12, .27 255 .5 950 1800 .12, .3 230 0 800 1600 .1, .34 270 0 800 1700 .1, .352 300 .7 1020 1900 .12, .43 240 .4 930 1750 .12, .46 220 0 800 1600 .1",
            "Caw saw .75 0 0 0 1.03 3300 : 0 430 0 900 1500 .35, .03 560 1 1150 1750 .4, .2 520 .85 1200 1800 .4, .31 400 0 900 1500 .35",
            "Gull saw .15 0 0 0 0.81 4000 : 0 850 0 1300 2400 .05, .05 1280 1 1650 2900 .05, .2 980 .8 1500 2600 .05, .3 760 0 1200 2300 .05, .37 850 0 1300 2400 .05, .42 1240 .95 1650 2900 .05, .58 950 .75 1500 2600 .05, .68 740 0 1200 2300 .05, .75 850 0 1300 2400 .05, .8 1180 .8 1600 2800 .05, .95 900 .6 1450 2500 .05, 1.05 700 0 1200 2300 .05",
            "Crow saw .22 0 0 0 0.43 3300 : 0 500 0 700 1500 .08, .02 540 .8 850 1700 .08, .1 580 .7 850 1700 .08, .14 560 0 700 1500 .08, .19 600 0 800 1600 .08, .21 640 .85 900 1800 .08, .3 680 .75 900 1800 .08, .34 660 0 800 1600 .08, .4 700 0 850 1700 .08, .43 760 1 950 1900 .08, .58 800 .8 950 1900 .08, .62 780 .3 850 1700 .08, .7 860 1 1000 2000 .08, .95 900 1 1000 2000 .08, 1.2 760 .8 900 1700 .08, 1.42 520 0 700 1400 .08",
            "Cluck saw .5 0 0 0 1.43 3100 : 0 380 0 700 1500 .2, .01 520 .8 850 1700 .2, .05 400 0 700 1500 .2, .14 380 0 700 1500 .2, .15 510 .7 850 1700 .2, .19 400 0 700 1500 .2, .27 380 0 700 1500 .2, .28 530 .8 850 1700 .2, .32 410 0 700 1500 .2, .42 420 0 750 1500 .2, .45 640 1 1000 1900 .2, .56 760 1 1100 2100 .2, .72 520 0 800 1600 .2",
            "Scream saw .2 0 0 0 0.37 5200 : 0 1900 0 2300 3600 .1, .05 2750 1 2800 4200 .12, .3 2500 .8 2600 3900 .12, .7 1750 0 2100 3300 .1",
            "Croak pulse .12 0 0 0 0.94 2300 : 0 38 0 380 1050 .02, .05 44 .8 420 1150 .02, .2 58 1 520 1400 .02, .32 62 0 560 1500 .02, .42 38 0 380 1050 .02, .47 44 .8 420 1150 .02, .62 58 1 520 1400 .02, .74 62 0 560 1500 .02",
            "Coo tone .03 0 0 0 1.06 0 : 0 440 0 0 0 .04, .06 455 .5 0 0 .04, .22 470 .5 0 0 .04, .28 465 0 0 0 .04, .33 520 0 0 0 .04, .42 535 1 0 0 .05, .75 500 .8 0 0 .05, .88 480 0 0 0 .04, .95 460 0 0 0 .04, 1.03 470 .6 0 0 .04, 1.2 455 .4 0 0 .04, 1.32 440 0 0 0 .04",
            "Hoot tone .02 6 .008 .12 1.12 0 : 0 340 0 0 0 .05, .06 362 .8 0 0 .06, .26 355 .8 0 0 .06, .34 340 0 0 0 .05, .7 345 0 0 0 .05, .74 360 .6 0 0 .06, .82 350 0 0 0 .05, .95 345 0 0 0 .05, 1.02 366 1 0 0 .07, 1.5 352 .8 0 0 .07, 1.75 330 0 0 0 .05",
            "Cuckoo tone .01 0 0 0 1.00 0 : 0 640 0 0 0 .03, .03 662 1 0 0 .03, .16 655 .8 0 0 .03, .22 640 0 0 0 .03, .32 515 0 0 0 .03, .36 526 1 0 0 .03, .58 520 .8 0 0 .03, .7 510 0 0 0 .03",
            "Squeak tone .03 0 0 0 1.40 0 : 0 2000 0 0 0 .02, .015 2300 1 0 0 .02, .05 2800 0 0 0 .02, .1 2100 0 0 0 .02, .115 2450 1 0 0 .02, .15 2950 0 0 0 .02, .2 2200 0 0 0 .02, .215 2600 1 0 0 .02, .26 3100 0 0 0 .02",
            "Chitter saw .35 0 0 0 1.41 4200 : 0 900 0 1500 2800 .1, .01 1150 1 1800 3200 .1, .045 1300 0 1600 3000 .1, .075 1000 0 1500 2800 .1, .085 1300 1 1800 3200 .1, .12 1500 0 1600 3000 .1, .15 900 0 1500 2800 .1, .16 1150 1 1800 3200 .1, .195 1300 0 1600 3000 .1, .225 1000 0 1500 2800 .1, .235 1300 1 1800 3200 .1, .27 1500 0 1600 3000 .1, .3 900 0 1500 2800 .1, .31 1150 .8 1800 3200 .1, .345 1300 0 1600 3000 .1",
            "Chirp tone .02 0 0 0 1.11 0 : 0 2400 0 0 0 .02, .02 2700 1 0 0 .02, .08 3400 0 0 0 .02, .12 3200 0 0 0 .02, .14 3050 .9 0 0 .02, .19 2450 0 0 0 .02, .23 2600 0 0 0 .02, .26 2900 1 0 0 .02, .35 3700 0 0 0 .02",
            "Whistle tone .01 0 0 0 0.64 0 : 0 1800 0 0 0 .03, .04 2100 .9 0 0 .03, .2 3500 1 0 0 .03, .32 2900 .8 0 0 .03, .44 1900 0 0 0 .03",
            // step U933: the residents say no words; a hum, an «ого», a «хей», an «ага», which in the game is a greeting
            "Mhm saw .03 0 0 0 0.77 2200 : 0 158 0 250 950 .02, .05 166 .75 250 980 .02, .16 170 .6 250 950 .02, .21 176 0 250 950 .02, .27 196 0 250 980 .02, .32 208 1 255 1000 .02, .5 226 .8 255 1020 .02, .64 214 0 250 980 .02",
            "Oho saw .04 0 0 0 1.24 2500 : 0 160 0 420 760 .03, .05 172 .8 460 820 .03, .15 176 .55 450 800 .03, .2 184 0 450 800 .1, .26 210 0 460 820 .3, .3 224 1 480 860 .05, .46 214 .75 460 820 .03, .64 182 0 420 760 .03",
            "Hey saw .04 0 0 0 1.19 2700 : 0 196 0 480 1650 .5, .05 214 .9 520 1720 .08, .16 232 1 490 1820 .03, .32 222 .6 380 2050 .03, .46 196 0 330 2150 .03",
            "Aha saw .04 0 0 0 1.66 2600 : 0 164 0 620 1080 .03, .05 176 .75 700 1160 .03, .13 180 .5 690 1140 .03, .18 188 0 680 1140 .1, .24 220 0 690 1160 .35, .28 238 1 730 1200 .05, .44 228 .75 700 1160 .03, .62 194 0 620 1080 .03",
            // step U936: the syllables of their talk (Core/SmallTalk)
            "La saw .04 0 0 0 1.5 2500 : 0 160 0 380 1200 .03, .03 164 .9 620 1250 .03, .08 166 1 690 1220 .03, .14 160 .5 620 1200 .03, .19 154 0 420 1150 .03",
            "Mo saw .04 0 0 0 1.5 2400 : 0 160 0 250 900 .02, .035 162 .45 260 900 .02, .07 165 1 470 850 .03, .13 161 .6 450 820 .03, .19 155 0 400 800 .03",
            "De saw .04 0 0 0 1.5 2600 : 0 160 0 300 1800 .12, .02 163 .9 430 1800 .05, .07 166 1 480 1750 .03, .13 160 .5 440 1700 .03, .18 155 0 380 1600 .03",
            "Nu saw .04 0 0 0 1.5 2300 : 0 160 0 250 1200 .02, .035 162 .45 260 1150 .02, .07 164 1 340 780 .03, .14 160 .6 330 750 .03, .20 154 0 300 750 .03",
            "Ri saw .05 0 0 0 1.5 2900 : 0 160 0 300 1500 .05, .03 163 .75 310 2000 .04, .08 166 1 300 2150 .03, .13 161 .5 300 2100 .03, .18 156 0 300 1900 .03",
            "Squeal saw .5 0 0 0 0.50 3900 : 0 700 0 1100 2300 .15, .04 1050 .8 1400 2600 .2, .16 1450 1 1700 3000 .25, .3 1250 .8 1600 2800 .25, .42 800 0 1100 2300 .2",
            "Bray saw .45 0 0 0 1.01 2500 : 0 480 0 700 1700 .5, .06 640 .6 850 1900 .6, .28 700 .7 900 2000 .6, .34 520 0 700 1700 .5, .37 300 0 600 1100 .3, .43 330 1 750 1250 .3, .72 280 .9 720 1200 .35, .8 240 0 600 1100 .4, .88 480 0 700 1700 .5, .94 620 .55 850 1900 .6, 1.14 680 .6 900 2000 .6, 1.2 520 0 700 1700 .5, 1.23 290 0 600 1100 .3, 1.3 315 .95 740 1250 .3, 1.68 240 .7 680 1150 .4, 1.85 200 0 600 1050 .4",
            "Gobble saw .35 13 .16 .85 0.93 2700 : 0 520 0 600 1300 .1, .05 640 .9 800 1600 .1, .3 600 1 850 1700 .1, .6 480 .8 750 1500 .1, .75 380 0 600 1200 .1",
            "Purr breath 0 25 0 .95 3.05 1500 : 0 100 0 250 700 1, .2 100 1 300 800 1, .9 100 .8 260 750 1, 1.1 100 0 240 700 1",
            "Polly saw .42 0 0 0 1 3500 : 0 560 0 360 1300 .4, .03 660 .8 340 2300 .2, .12 640 .9 330 2500 .15, .17 560 .12 350 1300 .25, .22 800 1 520 2200 .2, .36 690 .8 660 1900 .2, .42 500 0 420 2400 .7, .47 480 .02 420 2600 1, .52 500 0 420 2400 .5",
            "Kee saw .12 0 0 0 0.61 5000 : 0 2000 0 2200 3500 .05, .02 2350 1 2500 3800 .05, .07 2150 0 2200 3500 .05, .12 2050 0 2200 3500 .05, .14 2400 1 2500 3800 .05, .19 2200 0 2200 3500 .05, .24 2080 0 2200 3500 .05, .26 2430 1 2550 3900 .05, .31 2200 0 2200 3500 .05, .36 2080 0 2200 3500 .05, .38 2430 .9 2550 3900 .05, .43 2200 0 2200 3500 .05, .48 2050 0 2200 3500 .05, .5 2350 .7 2500 3800 .05, .56 2050 0 2200 3500 .05",
            "Song tone .02 4 .01 .1 0.82 0 : 0 150 0 0 0 .02, .25 180 .8 0 0 .02, .75 340 1 0 0 .02, 1.2 300 .9 0 0 .02, 1.9 200 .6 0 0 .02, 2.4 170 0 0 0 .02",
        };

        sealed class Call { public int Kind; public double Rough, Rate, High, Strong, Loud, Third; public double[] M; public int N; }      // M: F numbers for each moment
        static readonly Dictionary<string, Call> calls = Read();
        static Dictionary<string, Call> Read()
        {
            var all = new Dictionary<string, Call>(); foreach (string line in CALLS)
            {
                int cut = line.IndexOf(" : "); var h = line.Substring(0, cut).Split(' '); double D(string s) => double.Parse(s, CultureInfo.InvariantCulture); var c = new Call { Kind = Array.IndexOf(KINDS, h[1]), Rough = D(h[2]), Rate = D(h[3]), High = D(h[4]), Strong = D(h[5]), Loud = D(h[6]), Third = D(h[7]) };
                var rows = line.Substring(cut + 3).Split(','); c.N = rows.Length; c.M = new double[F * c.N]; for (int k = 0; k < c.N; k++) { var w = rows[k].Trim().Split(' '); if (w.Length != 6) throw new ArgumentException(line); for (int q = 0; q < 6; q++) c.M[k * F + q] = D(w[q]); }
                all.Add(h[0], c);
            }
            return all;
        }
        // how this resident or child greets: always in the same way and with the same voice; women and girls as in Core/Figure
        public static string Greeting(int who, bool child, out double high)
        {
            uint h = (uint)(who * 2654435761 + (child ? 77 : 0)); h ^= h >> 13; bool her = who % 2 == (child ? 1 : 0); high = (child ? her ? 1.85 : 1.65 : her ? 1.28 : .74) * (1 + ((int)((h >> 3) % 9) - 4) * .025); return HELLOS[(h >> 7) % (uint)HELLOS.Length];
        }
        static readonly string[] HELLOS = { "Mhm", "Oho", "Hey", "Aha" };
        public static bool Has(string name) => calls.ContainsKey(name); public static IEnumerable<string> Names => calls.Keys;
        public static double Lasts(string name) { var c = calls[name]; return c.M[(c.N - 1) * F]; }

        struct Said { public Call Of; public double High, After; public float Loud, Side; }
        struct Mouth { public double Low, Band, F, Q; public double Run(double x) { Low += F * Band; double high = x - Low - Q * Band; Band += F * high; return Band * Q; } public void Set(double f, double q, double rate) { F = 2 * Math.Sin(Math.PI * Math.Min(f, rate * .22) / rate); Q = 1 / q; } }
        sealed class Voice { public bool On; public Call Of; public double High, Size, T, Phase, Jit = 1, Shake = 1, Dull, Out, Dc; public int At; public float L, R; public Mouth A, B, C; }

        public readonly double Rate; readonly Voice[] voices = new Voice[VOICES]; readonly Said[] waiting = new Said[WAITING]; int nWaiting; readonly object gate = new object(); float level = 1; public volatile float Level = 1; readonly Ensemble.Hall air; ulong seed; double still = 9;
        readonly float[] outL = new float[STEP], outR = new float[STEP], roomL = new float[STEP], roomR = new float[STEP];
        public Throats(double rate, int seed = 928) { Rate = rate; this.seed = (ulong)seed * 2654435761UL + 88172645463325252UL; air = new Ensemble.Hall(rate, .9); for (int k = 0; k < VOICES; k++) voices[k] = new Voice(); }
        double White() { seed ^= seed << 13; seed ^= seed >> 7; seed ^= seed << 17; return (seed >> 11) * (2.0 / (1UL << 53)) - 1; }

        // high: 1 is the grown animal of the table, 1.5 its young one, whose mouth is smaller too
        public bool Say(string name, double high = 1, double loud = 1, double side = 0, double after = 0)
        {
            if (!calls.TryGetValue(name, out var c)) return false; lock (gate) if (nWaiting < WAITING) waiting[nWaiting++] = new Said { Of = c, High = high, Loud = (float)Math.Max(0, Math.Min(1.5, loud)), Side = (float)Math.Max(-1, Math.Min(1, side)), After = Math.Max(0, after) }; return true;
        }

        void Take()
        {
            lock (gate)
            {
                for (int k = 0; k < nWaiting; k++)
                {
                    var v = voices[0]; foreach (var q in voices) if (!q.On) { v = q; break; } else if (q.T > v.T) v = q; var s = waiting[k]; double g = .30 * s.Of.Loud * s.Loud;
                    v.On = true; v.Of = s.Of; v.High = s.High * (1 + .03 * White()); v.Size = Math.Pow(s.High, .45); v.T = -s.After; v.At = 0; v.Phase = v.Dull = v.Out = v.Dc = 0; v.Jit = v.Shake = 1; v.A = v.B = v.C = default; v.L = (float)(g * Math.Sqrt(.5 - .45 * s.Side)); v.R = (float)(g * Math.Sqrt(.5 + .45 * s.Side));
                }
                nWaiting = 0;
            }
        }

        static double Edge(double p, double d) { if (p < d) { p /= d; return p + p - p * p - 1; } if (p > 1 - d) { p = (p - 1) / d; return p * p + p + p + 1; } return 0; }

        void Speak(Voice v, int n)
        {
            var c = v.Of; var m = c.M; double end = m[(c.N - 1) * F]; if (v.T < 0) { v.T += n / Rate; return; } if (v.T >= end) { v.On = false; return; }
            while (v.At < c.N - 2 && v.T >= m[(v.At + 1) * F]) v.At++; int a = v.At * F, b = a + F; double k = Math.Min(1, (v.T - m[a]) / (m[b] - m[a])), k2 = Math.Min(1, (v.T + n / Rate - m[a]) / (m[b] - m[a])), s = k * k * (3 - 2 * k), sway = c.Rate > 0 ? Math.Sin(2 * Math.PI * c.Rate * v.T) : 0;
            double f = (m[a + 1] + (m[b + 1] - m[a + 1]) * s) * v.High * (1 + c.High * sway), tremble = 1 - c.Strong * (.5 - .5 * sway), loud = (m[a + 2] + (m[b + 2] - m[a + 2]) * k) * tremble, loud2 = (m[a + 2] + (m[b + 2] - m[a + 2]) * k2) * tremble, breath = m[a + 5] + (m[b + 5] - m[a + 5]) * k; bool tone = c.Kind == 2;
            if (!tone) { v.A.Set((m[a + 3] + (m[b + 3] - m[a + 3]) * s) * v.Size, 5, Rate); v.B.Set((m[a + 4] + (m[b + 4] - m[a + 4]) * s) * v.Size, 7, Rate); v.C.Set(c.Third * v.Size, 7, Rate); }
            double dull = 1 - Math.Exp(-2 * Math.PI * Math.Min(Rate * .4, Math.Max(900, f * 4)) / Rate);
            for (int i = 0; i < n; i++)
            {
                double d = f * v.Jit / Rate, x; v.Phase += d; if (v.Phase >= 1) { v.Phase -= 1; v.Jit = 1 + .07 * c.Rough * White(); v.Shake = 1 - .55 * c.Rough * (.5 + .5 * White()); }
                double hiss = White(), g = loud + (loud2 - loud) * i / n;
                if (tone) x = (Math.Sin(2 * Math.PI * v.Phase) + .16 * Math.Sin(4 * Math.PI * v.Phase) + .05 * Math.Sin(6 * Math.PI * v.Phase) + hiss * breath) * .55;
                else
                {
                    double src = c.Kind == 3 ? 0 : c.Kind == 1 ? (v.Phase < .06 ? Math.Sin(Math.PI * v.Phase / .06) * 5 : 0) : (2 * v.Phase - 1 - Edge(v.Phase, d)) * 1.2; v.Dull += dull * (src * v.Shake - v.Dull); double y = v.Dull + hiss * breath;
                    x = v.A.Run(y) * 1.5 + v.B.Run(y) * 1.35 + v.C.Run(y) * .9 + y * .07;
                }
                v.Dc += .002 * (x - v.Dc); float o = (float)((x - v.Dc) * g), l = o * v.L, r = o * v.R; outL[i] += l; outR[i] += r; roomL[i] += l * .3f; roomR[i] += r * .3f;
            }
            v.T += n / Rate;
        }

        // adds to data
        public void Render(float[] data, int channels)
        {
            channels = Math.Max(1, channels); int all = data.Length / channels; Take();
            for (int at = 0; at < all; at += STEP)
            {
                int n = Math.Min(STEP, all - at); bool some = false; foreach (var v in voices) some |= v.On; if (some) still = 0; else if ((still += n / Rate) > 3) { level = Level; return; }
                Array.Clear(outL, 0, n); Array.Clear(outR, 0, n); Array.Clear(roomL, 0, n); Array.Clear(roomR, 0, n); foreach (var v in voices) if (v.On) Speak(v, n); air.Run(roomL, roomR, outL, outR, n);
                for (int i = 0; i < n; i++) { level += (Level - level) * .002f; outL[i] *= level; outR[i] *= level; int o = (at + i) * channels; if (channels == 1) data[o] = Clip(data[o] + (outL[i] + outR[i]) * .7f); else { data[o] = Clip(data[o] + outL[i]); data[o + 1] = Clip(data[o + 1] + outR[i]); } }
            }
        }
        static float Clip(float x) => x > 1 ? 1 : x < -1 ? -1 : x;
    }
}
