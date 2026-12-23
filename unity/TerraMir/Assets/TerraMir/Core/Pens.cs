// The animals of two decorations (step U75), as the prototype's updateRabbits and updateGoats have them. Three rabbits
// in each rabbit hutch's pen, each in its own colour, hop (.42 a second) to a spot in the pen now and then (round the
// hutch's corner by its door), nibble while they sit, and go into the hutch and vanish in the evening, coming out again
// in the morning. The tethered goat walks round its peg on a rope (.38), now turning a little way and on, now grazing
// with its head down as it slowly goes, now looking about with it up; it bleats every 9..23 s near the camera, looking
// up, and lies down in the evening. The rain also keeps them in (k > .5, step U79); the winter comes with the seasons.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Pens : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const int T_HUTCH = 65, T_GOAT = 66;
        public static readonly int[] RAB_COL = { 0xf4f2ec, 0x9a948c, 0x8a6a4a, 0xd8c8b0 };

        public sealed class Rabbit
        {
            public double X, Z, Tx, Tz, W, R, Hp, Vis = 1;
            public double[] Via;                      // b.via: the corner it goes round on its way into or out of the hutch
            public int Col;
        }

        public sealed class Goat
        {
            public double A, Ta, Dir = 1, R = .38, W = 2, Hd = .8, Lie, Bl, X, Z;
            public int St;                            // 1 turning, 0 grazing, 2 looking about
        }

        public readonly Dictionary<int, Rabbit[]> Rabbits = new Dictionary<int, Rabbit[]>();   // rabS
        public readonly Dictionary<int, Goat> Goats = new Dictionary<int, Goat>();             // goatS
        public int Bleats;                                                                     // goatBleats
        public Func<int, bool> NearCam;
        public Func<double, bool> Rain;   // weather.cur === 'rain' && weather.k > over (Core/Weather, step U79)
        public event Action<int> Bleat;                                                        // the bleat's sound comes later
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Random rnd;

        public Pens(Folk folk, LandShape land, Lands lands, int seed = 73)
        {
            this.folk = folk; this.land = land; this.lands = lands; rnd = new Random(seed);
        }

        double R() => rnd.NextDouble();

        // rabSpot(): somewhere in the pen, not in the hutch's corner
        double[] RabSpot()
        {
            for (int q = 0; q < 12; q++)
            {
                double x = (R() - .5) * .68, z = (R() - .5) * .68;
                if (!(x < -.02 && z < -.04)) return new[] { x, z };
            }
            return new[] { .2, .2 };
        }

        public static bool Inside(double eve) => eve > .7;   // or the rain (k > .5); seasonK.winter > .6 comes with the seasons
        public static bool Rest(double eve) => eve > .65;    // the goat's rest, or the rain (k > .5)
        bool Wet() => Rain != null && Rain(.5);

        public void Update(double dt, double t, double eve)
        {
            bool inside = Inside(eve) || Wet();
            foreach (int c in folk.CellsOf(T_HUTCH))
            {
                if (lands.Hidden(c)) continue;
                if (!Rabbits.TryGetValue(c, out var rb))
                {
                    rb = new Rabbit[3];
                    for (int k = 0; k < 3; k++)
                    {
                        var p = RabSpot();
                        rb[k] = new Rabbit { X = p[0], Z = p[1], Tx = p[0], Tz = p[1], W = R() * 2, R = R() * 6, Col = (int)Math.Floor(TerraMath.Hash(c % land.W + k * 5, c / land.W + k * 3) * 4) % 4 };
                    }
                    Rabbits[c] = rb;
                }
                foreach (var b in rb)
                {
                    if (inside && (b.Tx != -.2 || b.Tz != -.02)) { b.Tx = -.2; b.Tz = -.02; b.Via = b.Z < -.04 && b.X > -.02 ? new[] { .05, .05 } : null; }
                    double gx = b.Via != null ? b.Via[0] : b.Tx, gz = b.Via != null ? b.Via[1] : b.Tz, dx = gx - b.X, dz = gz - b.Z, d = Math.Sqrt(dx * dx + dz * dz);
                    if (d > .01) { b.Hp += dt * 3.2; double sp = Math.Min(d, dt * .42); b.X += dx / d * sp; b.Z += dz / d * sp; b.R = Math.Atan2(dx, dz); }
                    else if (b.Via != null) b.Via = null;
                    else
                    {
                        b.Hp = 0;
                        if (inside) b.Vis = Math.Max(0, b.Vis - dt * 2);
                        else if ((b.W -= dt) <= 0)
                        {
                            b.W = 1 + R() * 3; var p = RabSpot(); b.Tx = p[0]; b.Tz = p[1];
                            b.Via = (b.X < -.02 && p[1] < -.04) || (b.Z < -.04 && p[0] < -.02) ? new[] { .05, .05 } : null;
                        }
                    }
                    if (!inside) b.Vis = Math.Min(1, b.Vis + dt * 2);
                }
            }

            bool rest = Rest(eve) || Wet();
            foreach (int c in folk.CellsOf(T_GOAT))
            {
                if (lands.Hidden(c)) continue;
                if (!Goats.TryGetValue(c, out var g)) { g = new Goat { A = TerraMath.Hash(c % land.W, 7) * 6.28, Bl = 6 + R() * 10 }; g.Ta = g.A; Goats[c] = g; }
                g.Lie += ((rest ? 1 : 0) - g.Lie) * Math.Min(1, dt * .8);
                if (!rest)
                {
                    if ((g.W -= dt) <= 0)
                    {
                        if (g.St == 1) { g.St = R() < .6 ? 0 : 2; g.W = 3 + R() * 5; }
                        else { g.St = 1; g.Ta = g.A + (R() - .5) * 2.4; g.W = 5; }
                    }
                    if (g.St == 1)
                    {
                        double d = g.Ta - g.A;
                        if (Math.Abs(d) < .02) g.W = 0;
                        else { g.Dir = Math.Sign(d); g.A += g.Dir * Math.Min(Math.Abs(d), dt * .35); }
                    }
                    else if (g.St == 0) g.A += g.Dir * dt * .025;
                }
                if ((g.Bl -= dt) <= 0)
                {
                    g.Bl = 9 + R() * 14;
                    if (!rest && NearCam != null && NearCam(c)) { Bleats++; g.St = 2; g.W = 1.6; Bleat?.Invoke(c); this.Beep(430, .34, .02, "sawtooth", 360); this.Beep(415, .3, .01, "sawtooth", 350, .06); }
                }
                double hdT = g.Lie > .5 ? -.1 : g.St == 0 ? .95 : g.St == 2 ? -.3 : .15;
                g.Hd += (hdT - g.Hd) * Math.Min(1, dt * 3);
                g.X = Math.Sin(g.A) * g.R; g.Z = Math.Cos(g.A) * g.R;
            }
        }

        // how a rabbit is drawn on the decoration: hopping while it goes, nibbling while it sits
        public static double Hop(Rabbit b) => b.Hp > 0 ? Math.Abs(Math.Sin(b.Hp * Math.PI)) * .05 : 0;
        public static double Nib(Rabbit b, double t, int c) => b.Hp == 0 ? Math.Max(0, Math.Sin(t * 3 + b.Col * 2 + c)) * .08 : 0;
        // the goat: facing along its way round the peg, lower as it lies, its head's nod while it grazes
        public static double Face(Goat g) => g.A + g.Dir * Math.PI / 2;
        public static double LieY(Goat g) => -.105 * g.Lie;
        public static double Nod(Goat g, double t, int c) => g.Hd + (g.St == 0 ? Math.Sin(t * 4 + c) * .08 : 0);
    }
}
