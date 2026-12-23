// The people's hall's flag and accordion player (step U96), the prototype's version 72: nhFP, nhDroop, acc72, accWant72,
// accSeen72 and updateLife72. Over the square a three-striped flag points downwind: it droops in calm air and ripples
// more in a strong wind. At dusk (eve > .3) an accordion player comes out to the bench by the porch and plays through the
// warm night, a tune every 10..15 s (told in the chronicle the first time it is heard up close); not in the rain (k >
// .35). v540 is always summer, so the prototype's «not in winter» never applies. Festivals at the hall are the next step.
using System;

namespace TerraMir.Core
{
    public sealed class NHall : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public static readonly double[] FLAG = { 1.5, 1.8, 1.4 };     // the flag's hoist, from the hall's origin
        public static readonly double[] PLAYER = { -1.2, .22, .28 };  // the accordion player on the bench by the porch
        public static readonly double[] BELLOWS = { 0, .25, .16 };    // the bellows on the player (accBel), the ends .06 a side out
        public const double FLAG_ROT = -Math.PI / 2;                   // the flag lies along its +x: rotation.y = wind.a − π/2

        public double Fp, Droop, Amp;                 // nhFP: the ripple's phase; nhDroop; the ripple's size
        public double K, T = 4;                       // acc72.k: the player fades in and out; acc72.t: till the next tune
        public bool On;                               // acc72.on: playing
        public int Tunes, Force = -1;                 // acc72.tunes; acc72.force (−1 by the evening, 0 never, 1 always)
        public bool Reduced;                          // reducedMotion
        public Wind Wind = new Wind();
        public Func<double> Rand, Eve;
        public Func<bool> Rain;                       // weather.cur === 'rain' && weather.k > .35
        public Func<double, double, double, bool> NearBy;
        public Func<string, bool> ChronOnce;
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly Random rnd = new Random(96);

        public NHall(LandShape land, Lands lands, Construction sites) { this.land = land; this.lands = lands; this.sites = sites; }

        double R() => Rand != null ? Rand() : rnd.NextDouble();

        // nhB72: the finished people's hall, not under the clouds
        public Building B()
        {
            var b = sites.List.Find(x => x.T == "nhall" && x.Done && !x.Ruin);
            return b != null && !lands.Hidden(land.Idx(b.I, b.J)) ? b : null;
        }

        // accWant72
        public bool Want() => Force >= 0 ? Force > 0 : (Eve != null ? Eve() : 0) > .3 && !(Rain != null && Rain());

        const int NONE = -99;   // a rest in the tune
        static readonly int[][] ACC72 =
        {
            new[] { 0, 4, 7, 4, 5, 4, 2, 0, 2, 4, 5, 2, 0, -1, 0, NONE }, new[] { 7, 9, 7, 5, 4, 5, 4, 2, 0, 2, 4, 5, 4, 2, 0, NONE },
            new[] { 4, 4, 5, 7, 7, 5, 4, 2, 0, 0, 2, 4, 4, 2, 2, NONE }
        };

        // the accordion's tune, a bass note every fourth
        void Squeeze(int[] tune)
        {
            for (int q = 0; q < tune.Length; q++)
            {
                if (tune[q] == NONE) continue;
                double f = 392 * Math.Pow(2, tune[q] / 12.0), d = q * .2;
                this.Beep(f, .19, .004, "square", 0, d); this.Beep(f * 1.006, .19, .003, "sawtooth", 0, d);
                if (q % 4 == 0) this.Beep(98 * Math.Pow(2, (q % 8 != 0 ? 7 : 0) / 12.0), .3, .007, "triangle", 0, d);
            }
        }

        // updateLife72 without the drawing: returns the hall when there is one
        public Building Update(double dt)
        {
            var s = B();
            if (s == null) { K = 0; On = false; return null; }
            double ws = Math.Max(0, Math.Min(1, Wind.S * 1.5)), w = 3 + 5 * ws;
            Amp = Reduced ? 0 : .012 + .05 * ws;
            Fp = (Fp + dt * w) % (Math.PI * 20);
            Droop = (1 - ws) * 1.05;
            bool want = Want();
            K = Math.Max(0, Math.Min(1, K + (want ? dt : -dt) * 1.2));
            On = want && K >= 1;
            if (!On) { T = Math.Min(T, 3); return s; }
            if ((T -= dt) <= 0)
            {
                T = 10 + R() * 5;
                if (NearBy != null && NearBy(s.I + 1, s.J + 1, 14)) { Tunes++; Squeeze(ACC72[Tunes % 3]); ChronOnce?.Invoke("acc72"); }   // «У Народного дома впервые заиграл гармонист»
            }
            return s;
        }

        // a point of the flag cloth (x along it from the hoist, y up) as it hangs and ripples now; the hoist stays on the pole
        public void Bend(double x, double y, out double bx, out double by, out double bz)
        {
            bx = x * Math.Cos(Droop); by = y - x * Math.Sin(Droop); bz = Math.Sin(Fp - x * 11) * Amp * x * 2;
        }

        // the bellows open and close while it plays: their width, and the player's sway
        public double Bellows(double t) => 1 + .35 * (On && !Reduced ? Math.Sin(t * 2.4) : 0);
        public double Sway(double t) => On && !Reduced ? Math.Sin(t * 1.2) * .06 : 0;

        // accSeen72: the player, to look at
        public bool Seen(double[] p, out double x, out double y, out double z)
        {
            x = p[0] + PLAYER[0]; y = p[1] + PLAYER[1] + .3; z = p[2] + PLAYER[2];
            return K > .9;
        }
    }
}
