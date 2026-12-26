// The weather (step U79), as the prototype's updateWeather and updateWind have them: it changes the mood only, never the
// rules. A clear spell (55..95 s at the start, later 70..130 s) gives way to rain (60 %) or fog for 32..50 s, then it
// clears again. The weather comes and goes at .25 a second (k, 0..1), and a new kind shows only once the old one has
// gone (k < .02). The sky takes the evening's colour and then goes toward 0xa9bcc4 in the rain (85 %) or 0xe3eeee in the
// fog (70 %), in linear light; the fog closes in (from max(55, 1.5 d)..max(130, 3 d) toward 1.3 d..3.4 d in the rain and
// .6 d..1.85 d in the fog, d the camera's distance); the sun goes toward 1.35 (rain) or 1.8 (fog) and the sky light
// toward 1.85 or 2.2, before the evening dims them. In the rain 420 streaks fall round the point the camera looks at
// (13 a second, 14 high, leaning a little; opacity .5 k). While it rains hard (k > .5) the children go in, the rabbits
// go into their hutch and the goat lies down; in the rain the fire pits go out (k > .45) and the fish on the racks stop
// drying (k ≥ .3). The wind takes a new direction (within ±.9) and strength (summer's .48 ± .3, more in the rain) every
// 25..60 s and turns toward them slowly. The snow in winter comes with the seasons; the umbrellas, the gazebo in the rain
// and the rain's sounds come later.
using System;

namespace TerraMir.Core
{
    public sealed class Weather
    {
        public const int SKY_RAIN = 0xa9bcc4, SKY_FOG = 0xe3eeee, RAIN = 0xeaf6fa, RAIN_N = 420;

        public string Kind = "clear", Cur = "clear";              // weather.kind: what is coming; weather.cur: what shows
        public double Left, K;                                     // weather.left: seconds to the next change; weather.k
        public bool On = true;                                     // weatherOn
        public readonly double[] Seed = new double[RAIN_N * 3];   // rainSeed: x −18..18, the height 0..14, z −18..18
        readonly Random rnd;

        public Weather(int seed = 97)
        {
            rnd = new Random(seed);
            Left = 55 + R() * 40;
            for (int k = 0; k < RAIN_N; k++) { Seed[k * 3] = R() * 36 - 18; Seed[k * 3 + 1] = R() * 14; Seed[k * 3 + 2] = R() * 36 - 18; }
        }

        double R() => rnd.NextDouble();

        public bool IsRain => Cur == "rain";
        // step U901: a clear sky. Cur keeps the name of the last rain or fog when it is long over, so whoever asked Cur for "clear" got it only before the first rain of a visit: no sun shower and no
        // small cloud ever came after that
        public bool Fine => Kind == "clear" && (Cur == "clear" || K < .02);
        public bool Rain(double over) => Cur == "rain" && K > over;   // weather.cur === 'rain' && weather.k > over
        public bool Murk(double over) => (Cur == "rain" || Cur == "storm" || Cur == "fog") && K > over;   // zayOk's weather (step U132)
        public bool RainNow() => Rain(.5);                            // rainNow(): seasonK.winter < .5 until the seasons come
        public bool RainShown => Rain(.02);                           // rain.visible (and not in winter)
        public double RainOpacity => K * .5;

        public void Update(double dt)
        {
            if (!On) Kind = "clear";
            else if ((Left -= dt) <= 0)
            {
                if (Kind == "clear") { Kind = R() < .6 ? "rain" : "fog"; Left = 32 + R() * 18; }
                else { Kind = "clear"; Left = 70 + R() * 60; }
            }
            if (Kind != "clear" && K < .02) Cur = Kind;
            double want = Kind == "clear" || Kind != Cur ? 0 : 1;
            K += TerraMath.Clamp(want - K, -dt * .25, dt * .25);
        }

        static double Lerp(double a, double b, double t) => a + (b - a) * t;

        // summerPhase325(): v540 keeps summer all year; seasonPos() is 1 + this, the summer's own part, going from 0 to .9 and back
        // over the year of the valley (SEASON_LEN * 4 = 1440 s of playT); 0 when the weather is off (step U138)
        public double SummerPhase(double playT) => On ? .9 * (1 - Math.Abs(2 * (Math.Max(0, playT) / 1440.0 % 1) - 1)) : 0;

        // skyNow: the evening's sky, then toward the rain's or the fog's (linear light); the fog takes the same colour
        public static double[] Sky(double eve, string cur, double k)
        {
            bool rain = cur == "rain";
            double[] s = Evening.Sky(eve), w = Evening.Lin(rain ? SKY_RAIN : SKY_FOG);
            double f = k * (rain ? .85 : .7);
            for (int q = 0; q < 3; q++) s[q] += (w[q] - s[q]) * f;
            return s;
        }

        public static double FogNear(double dist, string cur, double k) => Lerp(Math.Max(55, dist * 1.5), cur == "rain" ? dist * 1.3 : dist * .6, k);
        public static double FogFar(double dist, string cur, double k) => Lerp(Math.Max(130, dist * 3), cur == "rain" ? dist * 3.4 : dist * 1.85, k);
        // step U730: a mist that leaves what one looks at in its own colours and thickens behind it (ArtRevision 455 and later)
        public static double MistNear(double dist, string cur, double k) => cur == "fog" ? Lerp(FogNear(dist, cur, 0), dist * .78, k) : FogNear(dist, cur, k);
        public static double MistFar(double dist, string cur, double k) => cur == "fog" ? Lerp(FogFar(dist, cur, 0), dist * 2.5, k) : FogFar(dist, cur, k);
        public static double SunK(double eve, string cur, double k) => Lerp(Evening.SUN_K, cur == "rain" ? 1.35 : 1.8, k) * (1 - .2 * eve);
        public static double HemiK(double eve, string cur, double k) => Lerp(Evening.HEMI_K, cur == "rain" ? 1.85 : 2.2, k) * (1 - .1 * eve);

        // rain streak q at time t round the point the camera looks at (tx, tz): its lower end in the prototype's
        // coordinates; the streak goes up to (x + .045, y + .38, z)
        public void Drop(int q, double t, double tx, double tz, out double x, out double y, out double z)
        {
            double fall = (Seed[q * 3 + 1] - t * 13 - q * .37) % 14;   // C#'s % keeps the sign, as JavaScript's does
            y = fall < 0 ? fall + 14 : fall;
            x = tx + Seed[q * 3] + y * .12; z = tz + Seed[q * 3 + 2];
        }

        // updateWind(dt): every 25..60 s a new direction and strength, which the wind turns toward slowly
        public void UpdateWind(double dt, Wind w)
        {
            if ((w.T -= dt) <= 0)
            {
                w.T = 25 + R() * 35;
                w.Ta = w.A + (R() - .5) * 1.8;
                w.Ts = TerraMath.Clamp(.48 + (R() - .5) * .6 + (IsRain ? K * .2 : 0), .08, 1);   // [.62,.48,.66,.5][summer]
            }
            w.A += (w.Ta - w.A) * Math.Min(1, dt * .06);
            w.S += (w.Ts - w.S) * Math.Min(1, dt * .08);
        }
    }
}
