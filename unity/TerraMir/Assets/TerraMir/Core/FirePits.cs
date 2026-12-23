// The fire pits in the evening (step U50), the prototype's updateFirePits without its sound (that comes later): a fire
// pit not under the clouds lights up slowly once the evening has come (eve > .22; not in the rain, k > .45, step U79;
// autumn's early fires come with the seasons) and goes out slowly. Where two or more sit round a fire that burns well (k > .6),
// the one in the lowest place plays the accordion (at most 12 players) and the others sway (Folk.FireFolk). The first
// time it is told once a game (chronOnce fire1). The flames turn and flicker by the pit's own hash.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FirePits : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public const string FIRE_TOAST = "У кострища собрались соседи, кто-то играет на гармошке";
        public const int MAX_PLAYERS = 12;
        public readonly Dictionary<int, double> K = new Dictionary<int, double>();   // fpK: how far each is lit, 0..1
        public readonly List<Folk.Person> Players = new List<Folk.Person>();          // mus: the accordion players
        public event Action<string> Toast;
        public Func<double, bool> Rain;   // weather.cur === 'rain' && weather.k > over: the rain puts them out (step U79)
        static readonly int[] ACC_TUNE = { 392, 440, 494, 523, 494, 440, 392, 330, 392, 440, 392, 330, 294, 330, 392, 0 };
        int note; double noteT;                                                       // accNote, accNT: the accordion's tune
        readonly Folk folk; readonly LandShape land; readonly Lands lands;

        public FirePits(Folk folk, LandShape land, Lands lands) { this.folk = folk; this.land = land; this.lands = lands; }

        // fpLit(c)
        public static bool Lit(double eve) => eve > .22;

        public void Update(double dt, double eve)
        {
            Players.Clear();
            foreach (int c in folk.FireCells())
            {
                if (lands.Hidden(c)) continue;
                double k = K.TryGetValue(c, out double v) ? v : 0;
                k += ((Lit(eve) && !(Rain != null && Rain(.45)) ? 1 : 0) - k) * Math.Min(1, dt * .8);
                K[c] = k;
                if (k <= .6) continue;   // the flames show from .02 (FireView); the music needs a good fire
                Folk.Person low = null; int n = 0;
                foreach (var f in folk.People)
                {
                    if (!(f.Rest && f.Fpit && f.RestC == c)) continue;
                    n++;
                    if (low == null || f.Seat < low.Seat) low = f;   // reduce((a,b)=>a.seat<=b.seat?a:b): the first of the lowest
                }
                if (n >= 2) Players.Add(low);
            }
            foreach (var f in folk.People) f.Acc = false;
            int m = 0;
            foreach (var p in Players) { if (m >= MAX_PLAYERS) break; p.Acc = true; m++; }
            if (Players.Count > MAX_PLAYERS) Players.RemoveRange(MAX_PLAYERS, Players.Count - MAX_PLAYERS);
            if (m > 0 && folk.ChronOnce("fire1")) Toast?.Invoke(FIRE_TOAST);
            if (m == 0 || (noteT -= dt) > 0) return;
            noteT = .3; int fq = ACC_TUNE[note++ % ACC_TUNE.Length];
            if (fq == 0 || !Players.Exists(p => this.By(p.X, p.Z, 7, 32))) return;
            this.Beep(fq, .26, .014, "triangle"); if (note % 4 == 1) this.Beep(fq / 2.0, .5, .008);
        }

        // the flames' matrix parts: turned by t and the pit's hash, scaled by how far it is lit and flickering
        public static void Flame(int i, int j, double k, double t, out double rot, out double sx, out double sy, out double sz)
        {
            double hs = TerraMath.Hash(i + 13, j + 5);
            rot = t * 1.4 + hs * 6;
            sx = k * (.95 + .08 * Math.Sin(t * 7 + hs));
            sy = k * (.9 + .22 * Math.Abs(Math.Sin(t * 9.3 + hs * 3)) + .08 * Math.Sin(t * 15 + hs));
            sz = k * (.95 + .08 * Math.Cos(t * 6 + hs));
        }

        // the glow over it (fpGlow, .3 above the pit): its brightness
        public static double Glow(int i, int j, double k, double t) => k * (.55 + .12 * Math.Sin(t * 11 + TerraMath.Hash(i + 13, j + 5) * 5));

        // the four sparks rising from it (fpSpark): x, y, z offsets from the pit and the brightness of spark q
        public static void Spark(int i, int j, int q, double k, double t, out double dx, out double dy, out double dz, out double e)
        {
            double hs = TerraMath.Hash(i + 13, j + 5), w = t * .55 + q * .25 + hs, p = w - Math.Floor(w), a = hs * 9 + q * 1.7 + Math.Floor(w) * 2.3;
            e = k * (1 - p) * (1 - p);
            dx = Math.Sin(a) * .09 * p + Math.Sin(t * 3 + q) * .03; dy = .22 + p * 1.1; dz = Math.Cos(a) * .09 * p;
        }

        // the accordion's squeeze (scale x) in the player's hands
        public static double Squeeze(double t, double ph) => 1 + .2 * Math.Sin(t * 3.4 + ph);
    }
}
