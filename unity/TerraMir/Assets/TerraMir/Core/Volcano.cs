// Step U972: the smoking hill of the Warm land as a volcano. On the page, and here until now, it is a cone of the same yellow sand as the beach round it, with an empty hollow that smokes. Now its walls are dark
// basalt and its ledges ash (Shaders/Cinder.cginc, for the ground and the stones), a lake of lava lies in the crater (LavaBed.Pool, Shaders/Lava), sparks go up with the smoke, now and then the lake throws up a few
// glowing drops, and with every deep breath of the hill (Core/SmokingHill) a whole sheaf of them. In the evening the crater and the fiery brook light the slopes. It harms nobody: nothing flies further than the rim.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Volcano : ResidentScene
    {
        public const double X0 = 44.5, Z0 = 115.5;             // the middle of the crater, on the map
        public const double FOOT = 7.7, BARE = .62;            // so far from it the ash lies; all is ash as far as this part of it
        public const double LAKE = 1.95, DEEP = .74;           // the lake's disc, wider than the lake: the walls of the crater cut its shore; how high it stands over the crater's floor
        public const double BLEAK = 4.7;                       // so near to the middle nothing grows
        public const int DROPS = 34, EMBERS = 26;
        const double FALL = 3.4;

        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, Age, Size; }
        public sealed class Ember { public double X, Y, Z, Age, Life, Rise, Ph, Size; }
        public readonly List<Drop> Drops = new List<Drop>(); public readonly List<Ember> Embers = new List<Ember>();
        public Func<bool> Breathes = () => false;              // the hill draws a deep breath now
        public Func<IReadOnlyList<double[]>> Brook = () => null;      // the way of the fiery brook
        public double Fade, Heat, Top = double.NaN; public int Sheaves, Spurts;  // Heat: how high the lake burns, 1 usually and more while it throws; Top: where the lake stands, not a number when there is none
        public readonly Part Globs; readonly Points fire, sparks; readonly Light crater; readonly Light[] along = new Light[4]; double next = 3, ember, sheaf, look;

        public Volcano(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 972) : base(land, lands, sites, folk, seed)
        {
            Globs = NewPart(MADE[0], DROPS, false, 0xffb23c); fire = NewPoints(DROPS, 1); sparks = NewPoints(EMBERS, 1); crater = NewLight(0xff6a22, false); for (int k = 0; k < along.Length; k++) along[k] = NewLight(0xff6a22, false);
        }
        protected override string Hook => "";

        // is there such a hill: not in the world of the page's tests, whose map has it elsewhere
        public static bool On(LandShape land) => land.Climate != null && land.Inb((int)X0, (int)Z0) && land.Region[land.Idx((int)X0, (int)Z0)] == 7;
        // how much of the ash lies at a place of the map, 0..1, without the ragged edge the shader gives it
        public static double Ash(LandShape land, double x, double z) => !On(land) ? 0 : 1 - SStep(FOOT * BARE, FOOT, Hyp(x - X0, z - Z0));
        // the height of the lake; the land can be raised and lowered, and the lake goes with it. It never stands higher than the lowest place round it; not a number when nothing would hold it
        public static double Level(LandShape land)
        {
            double floor = land.SampleY(X0, Z0), rim = double.MaxValue; for (int k = 0; k < 16; k++) { double a = k * Math.PI / 8; rim = Math.Min(rim, land.SampleY(X0 + Math.Cos(a) * LAKE, Z0 + Math.Sin(a) * LAKE)); }
            double y = Math.Min(floor + DEEP, rim - .06); return y > floor + .12 && land.Bld[land.Idx((int)X0, (int)Z0)] == 0 ? y : double.NaN;
        }
        // where the lava lies: the lake and the brook's way with a little room beside it
        public static BrookBed.Wets Lies(LandShape land, IReadOnlyList<double[]> way)
        {
            var rows = new List<BrookBed.Row>(); if (!double.IsNaN(Level(land))) rows.Add(new BrookBed.Row { X = X0, Z = Z0, Half = 1.6 }); foreach (var q in way) rows.Add(new BrookBed.Row { X = q[0], Z = q[1], Half = .46 }); return new BrookBed.Wets(land, rows);
        }

        public static readonly string[] MADE = { "own_vlk_drop" };
        // a glowing glob: a ball of a few faces, one across
        internal static void Glob(Sculpt m)
        {
            const int SIDES = 8, ROWS = 5; int from = m.Count; for (int r = 0; r <= ROWS; r++) for (int s = 0; s < SIDES; s++) { double u = Math.PI * r / ROWS, w = 2 * Math.PI * s / SIDES; double[] n = { Math.Sin(u) * Math.Cos(w), Math.Cos(u), Math.Sin(u) * Math.Sin(w) }; m.Corner(new[] { n[0] * .5, n[1] * .5, n[2] * .5 }, n, new[] { 1.0, 1, 1 }); }
            for (int r = 0; r < ROWS; r++) for (int s = 0; s < SIDES; s++) { int a = from + r * SIDES + s, b = from + r * SIDES + (s + 1) % SIDES; if (r > 0) m.Face(a, b, a + SIDES); if (r < ROWS - 1) m.Face(b, b + SIDES, a + SIDES); }
        }

        double Px => X0 + TerraMath.Wdx(X0, Z0); double Pz => Z0 + TerraMath.Wdz(X0, Z0);
        void Throw(double up, double wide, double size)
        {
            if (Drops.Count >= DROPS) return; double a = Rand() * 2 * Math.PI, r = Math.Sqrt(Rand()) * .5, v = wide * (.35 + .65 * Rand());
            Drops.Add(new Drop { X = Math.Sin(a) * r, Z = Math.Cos(a) * r, Y = Top, Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v, Vy = up * (.72 + .28 * Rand()), Size = size * (.7 + .6 * Rand()) });
        }

        public override void Update(double dt, double t)
        {
            bool on = On(land) && lands.LandOpen(7) && CamDist() < 80 && Hyp(X0 - CamX(), Z0 - CamZ()) < 45; Fade = Math.Max(0, Math.Min(1, Fade + (on ? dt : -dt) * .6));
            Hide(); fire.N = sparks.N = 0; crater.On = false; foreach (var l in along) l.On = false; if ((look -= dt) <= 0) { look = .5; Top = On(land) ? Level(land) : double.NaN; } if (Fade <= 0 || double.IsNaN(Top)) { Drops.Clear(); Embers.Clear(); return; }
            double y = Top, dusk = SStep(.15, .6, EveNow), m = Reduced ? 0 : 1; bool breath = Breathes(); double heat = 1;
            if (!Reduced)
            {
                if (breath) { if (sheaf <= 0) { Sheaves++; Hiss(320, 90, 1.5, near ? .02 : 0, 1.2); } if ((sheaf -= dt) <= 0) { sheaf = .07; Throw(3.1, .62, 1.15); Throw(2.4, .75, .9); } next = Math.Max(next, 5); heat = 1.5; }
                else { sheaf = 0; if ((next -= dt) <= 0) { next = 5 + 7 * Rand(); Spurts++; int n = 3 + (int)(4 * Rand()); for (int k = 0; k < n; k++) Throw(2.1, .5, .85); } }
                if ((ember -= dt) <= 0 && Embers.Count < EMBERS) { ember = .10 + .14 * Rand(); double a = Rand() * 2 * Math.PI, r = Math.Sqrt(Rand()) * .8; Embers.Add(new Ember { X = Math.Sin(a) * r, Z = Math.Cos(a) * r, Y = y + .05, Life = 1.8 + 1.8 * Rand(), Rise = .5 + .5 * Rand(), Ph = Rand() * 6.28, Size = .7 + .6 * Rand() }); }
            }
            Heat += (heat - Heat) * Math.Min(1, dt * 2.5); double bright = Fade * (.62 + .38 * dusk);
            U = 0; for (int k = Drops.Count - 1; k >= 0; k--)      // U: how high the highest of them is
            {
                var d = Drops[k]; d.Age += dt; d.Vy -= FALL * dt; d.X += d.Vx * dt; d.Y += d.Vy * dt; d.Z += d.Vz * dt; double ground = Math.Max(y, land.SampleY(X0 + d.X, Z0 + d.Z)); if (d.Y < ground && d.Vy < 0) { Drops.RemoveAt(k); continue; }
                U = Math.Max(U, d.Y - y); double c = Math.Min(1, d.Age / 1.6), b = bright * 1.1, w = .105 * d.Size * Fade, v = Math.Sqrt(d.Vx * d.Vx + d.Vy * d.Vy + d.Vz * d.Vz), far = 1 + .28 * Math.Min(2.5, v); Globs.Put(M4.T(Px + d.X, d.Y, Pz + d.Z), M4.S(w / Math.Sqrt(far), w * far, w / Math.Sqrt(far)));
                fire.Add(Px + d.X, d.Y, Pz + d.Z, b, b * (.42 - .26 * c), b * (.10 - .08 * c), 1.5 * d.Size);
            }
            double wx = Math.Cos(WindA()) * (.10 + .25 * Wind) * m, wz = Math.Sin(WindA()) * (.10 + .25 * Wind) * m;
            for (int k = Embers.Count - 1; k >= 0; k--)
            {
                var e = Embers[k]; e.Age += dt; double f = e.Age / e.Life; if (f >= 1) { Embers.RemoveAt(k); continue; } double slow = SStep(0, .6, f); e.Y += e.Rise * (1 - .35 * f) * dt; e.X += (wx * slow + .22 * Math.Sin(e.Ph + e.Age * 3.1)) * dt; e.Z += (wz * slow + .22 * Math.Cos(e.Ph * 1.7 + e.Age * 2.6)) * dt;
                double b = Fade * (.35 + .75 * dusk) * SStep(0, .1, f) * (1 - SStep(.55, 1, f)) * (.75 + .25 * Math.Sin(e.Ph + e.Age * 11)); sparks.Add(Px + e.X, e.Y, Pz + e.Z, b, b * (.52 - .30 * f), b * (.13 - .10 * f), .30 * e.Size);
            }
            if (dusk <= .01) return; double beat = 1 + (.06 * Math.Sin(t * 2.3) + .04 * Math.Sin(t * 5.1)) * m;
            crater.On = true; crater.X = Px; crater.Y = y + .55; crater.Z = Pz; crater.Size = 15; crater.Alpha = .34 * dusk * Fade * beat * Heat; crater.Far = 4.6; crater.Power = 1.5 * dusk * Fade;
            var way = Brook(); if (way == null || way.Count < 8) return;
            for (int k = 0; k < along.Length; k++)
            {
                var q = way[(int)((k + .5) / along.Length * (way.Count - 1))]; var l = along[k]; l.On = true; l.X = q[0] + TerraMath.Wdx(q[0], q[1]); l.Z = q[1] + TerraMath.Wdz(q[0], q[1]); l.Y = land.SampleY(q[0], q[1]) + .35; l.Size = 5; l.Alpha = .16 * dusk * Fade * beat; l.Far = 1.9; l.Power = .75 * dusk * Fade;
            }
        }
        bool near => CamDist() < 40 && Hyp(X0 - CamX(), Z0 - CamZ()) < 20;
    }
}
