// Potatoes baked in a fire (step U652), the prototype's game 'potato' (KB, bakeOk, kidBake, kbPose, updateBake138): in the evenings of the late
// summer (eve .3 to .7), not in rain over .2 nor in a strong wind, up to three children sit round one fire on a lawn cell, .3 from its middle. The
// fire is lit when the first sits down: a ring of stones, crossed logs, a flame, embers, smoke. Five seconds later each begins its round of 8 s,
// one after another: pokes the fire with a stick, rakes its potato out of the ash, tosses it from hand to hand while it steams, eats it in four
// bites; a new one lies in the ash. When no child is left the flame dies down in 3 s, the ash glows and smokes, the pit is gone after 9 s and the
// next fire waits 40–80 s. The second potato eaten goes in the chronicle, with a message. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PotatoFire : ResidentScene
    {
        const int PUFFS = 12;
        protected override string Hook => "bake138";
        public double T0 = -1, End = -1, Base, Rest;   // KB.t0, KB.end, KB.base, KB.cool: when it was lit and left, how it is turned, the wait for the next
        public int Eaten;                              // kbN
        public Action<double, double, double, double> Smoke;     // smokeAt
        public readonly Part Pit, FlameA, FlameB, FlameC, Ember, Potato, Stick, Steam; public readonly Light Warmth;      // Warmth (step U792): seen only on what it lights
        sealed class Cloud { public double A = 9, L = 1, X, Y, Z; }
        readonly Cloud[] puffs = new Cloud[PUFFS]; int at;
        readonly Kids kids;

        public PotatoFire(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int seed = 138) : base(land, lands, sites, folk, seed)
        {
            this.kids = kids; for (int k = 0; k < PUFFS; k++) puffs[k] = new Cloud(); X = Z = -1e3;
            Pit = NewPart("kb_pit", 1, false); FlameA = NewPart("kb_flame_a", 1, false, 0xffa23a); FlameB = NewPart("kb_flame_b", 1, false, 0xffd25a); FlameC = NewPart("kb_flame_c", 1, false, 0xff7a2a);
            Ember = NewPart("kb_ember", 1, false, 0xff5a1e, .75); Potato = NewPart("kb_potato", 3, false); Stick = NewPart("kb_stick", 3, false); Steam = NewPart("kb_steam", PUFFS, false, 0xf4f8fc, .55); Warmth = NewLight(0xffa23a, false); Warmth.Far = 2.4; Warmth.Power = 1;
        }

        static bool Here(Kids.Kid h, int c) => h.Pk == Kids.PK_POTATO && h.Play == c && (h.St == "play" || h.St == "walk" && h.Next == "play");
        public bool Ok() => Summer > .6 && EveNow > .3 && EveNow < .7 && !(Wet > .2) && Wind < .85;   // bakeOk
        public bool Room => Ok() && End < 0;
        public override bool Takes(int c) => C >= 0 && c == C;
        // a child has chosen the cell of a new fire
        public void Choose(int c) { C = c; T0 = End = -1; Base = TerraMath.Hash(c % land.W + 7, c / land.W + 3) * 6.283; X = c % land.W + .5; Z = c / land.W + .5; St = "fire"; }
        public bool Stays(Kids.Kid h) => Ok() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && h.Play == C;

        // kbPose: on the ground, its legs to the fire
        public void Pose(Kids.Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            double a = Base + h.Slot % 3 * 2.094; h.X = cx + Math.Sin(a) * .3; h.Z = cz + Math.Cos(a) * .3; h.Rot = a + Math.PI; if (C == c && T0 < 0) T0 = t;
            double v = Round(t, h.Slot % 3), m = Reduced ? .4 : 1; h.Tilt = v < 3.8 ? .2 : v < 6.3 ? .04 : .1; lift = land.StandY(h.X, h.Z) - .045; hop = v >= 3.8 && v < 6.3 ? Math.Abs(Math.Sin(t * 8 + h.Ph)) * .018 * m : 0;
        }
        double Round(double t, int k) { double w = t - T0 - 5; return w < 0 ? -1 : (w + k * 2.7) % 8; }

        void Puff(double x, double y, double z) { var p = puffs[at = (at + 1) % PUFFS]; p.A = 0; p.L = .9 + Rand() * .4; p.X = x; p.Y = y; p.Z = z; }

        void Over() { C = -1; St = "off"; X = Z = -1e3; }

        public override void Update(double dt, double t)
        {
            Hide(); double m = Reduced ? .4 : 1, wx = Math.Sin(WindA()) * Wind * .1, wz = Math.Cos(WindA()) * Wind * .1; bool live = false;
            foreach (var p in puffs) live |= p.A < p.L;
            for (int k = 0; live && k < PUFFS; k++)   // step U832: nothing is worked out while no puff is in the air
            {
                var p = puffs[k]; double sc = 0; if (p.A < p.L) { p.A += dt; double u = p.A / p.L; p.X += dt * wx; p.Z += dt * wz; p.Y += dt * .13; sc = .55 * (.45 + 1.3 * u) * Math.Min(1, Math.Min((1 - u) * 2.2, p.A * 12)); }
                Steam.Add(M4.Mul(M4.T(p.X, p.Y, p.Z), Sc(Math.Max(sc, .0001))));
            }
            int c = C;
            if (c >= 0 && !kids.List.Exists(h => Here(h, c))) { if (T0 < 0) Over(); else if (End < 0) End = t; }
            Warmth.On = false; if (C < 0 || T0 < 0) { if (C < 0) Rest = Math.Max(0, Rest - dt); return; }
            int i = c % land.W, j = c / land.W; double bx = TerraMath.Wdx(i + .5, j + .5), bz = TerraMath.Wdz(i + .5, j + .5), fx = i + .5 + bx, fz = j + .5 + bz, gy = land.StandY(i + .5, j + .5), e = t - T0, de = End >= 0 ? t - End : 0; bool near = NearCam(c);
            if (de > 9) { Over(); T0 = End = -1; Rest = 40 + Rand() * 40; return; }
            double ps = de > 6 ? Math.Max(.01, 1 - (de - 6) / 3) : 1, fl = Math.Min(1, e / 2) * (End < 0 ? 1 : Math.Max(0, 1 - de / 3));
            Pit.Add(M4.Mul(M4.T(fx, gy, fz), M4.RY(Base), Sc(ps)));
            Warmth.X = fx; Warmth.Y = gy + .3; Warmth.Z = fz; Warmth.On = fl > .3;
            if (fl > 0)
            {
                double fk = Reduced ? 1 : 1 + Math.Sin(t * 23) * .12 + Math.Sin(t * 37) * .08; var f = M4.Mul(M4.T(fx, gy + .02, fz), M4.RY(t * .7), M4.S(fl * 1.15, fl * fk * 1.25, fl * 1.15)); FlameA.Add(f); FlameB.Add(f); FlameC.Add(f);
                if (near && fl > .5 && Rand() < dt * 4) Beep(1300 + Rand() * 900, .02, .003, "square", 800);
            }
            double gl = End < 0 ? 1 : Math.Max(0, 1 - de / 7); if (gl > .05) Ember.Add(M4.Mul(M4.T(fx, gy + .014, fz), M4.S(ps * (.8 + .2 * gl), 1, ps * (.8 + .2 * gl))));
            double each = fl > 0 ? .3 : .8; if (de < 7 && Math.Floor((e - dt) / each) != Math.Floor(e / each)) { double sx = fx + (Rand() - .5) * .06, sz = fz + (Rand() - .5) * .06, l = fl > 0 ? 2.2 + Rand() : 1.6; Smoke?.Invoke(sx, gy + .16, sz, l); }
            for (int k = 0; k < 3; k++)
            {
                double a = Base + k * 2.094, ux = Math.Sin(a), uz = Math.Cos(a), ax = fx + Math.Sin(a + .35) * .065, az = fz + Math.Cos(a + .35) * .065;
                var h = kids.List.Find(o => o.Pk == Kids.PK_POTATO && o.St == "play" && o.Play == c && o.Grow > .3 && o.Slot % 3 == k);
                if (h == null) { if (End < 0) Potato.Add(M4.Mul(M4.T(ax, gy + .02, az), M4.RY(a))); continue; }
                double g = h.Grow, v = Round(t, k), kx = h.X + bx, kz = h.Z + bz, ky = h.Y, gk = land.StandY(h.X, h.Z), ox = uz, oz = -ux;   // toward the fire −u, aside o
                if (!double.IsNaN(h.Baked) && h.Baked < 7.6 && v >= 7.6) { Eaten++; if (Eaten >= 2 && ChronOnce != null && ChronOnce("potato1")) Toasted(); }
                h.Baked = v;
                double px = ax, py = gy + .02, pz = az, sc = 1; double[] tip = null;
                if (v < 3) { double r = .06 + .03 * Math.Sin(t * 5 + k * 2) * m; tip = new[] { fx + ux * r, gy + .02, fz + uz * r }; }
                else if (v < 3.8) { double q = (v - 3) / .8, r = .065 + (.17 - .065) * q; px = fx + ux * r; pz = fz + uz * r; py = gy + .018; tip = new[] { px - ux * .028, gy + .015, pz - uz * .028 }; }
                else if (v < 6.3)
                {
                    double q = (v - 3.8) / .45, f = q % 1, side = (Math.Floor(q) % 2 != 0 ? 1 : -1) * .045, lat = side + (-side - side) * f; px = kx - ux * .085 + ox * lat; pz = kz - uz * .085 + oz * lat; py = ky + (.1 + .06 * Math.Sin(f * Math.PI) * m) * g;
                    if (near && Rand() < dt * 3.5) Puff(px, py + .02, pz);
                }
                else if (v < 7.6) { px = kx - ux * .06; pz = kz - uz * .06; py = ky + .15 * g; sc = 1 - Math.Floor((v - 6.3) / .33) * .22; if (near && Rand() < dt * 1.5) Puff(px, py + .02, pz); }
                Potato.Add(M4.Mul(M4.T(px, py, pz), M4.RY(a + (v >= 3.8 && v < 6.3 ? t * 6 : 0)), Sc(Math.Max(.05, sc) * (v >= 3.8 ? g : 1))));
                if (tip != null)
                {
                    double hx = kx - ux * .07, hy = ky + .075 * g, hz = kz - uz * .07, dx = tip[0] - hx, dy = tip[1] - hy, dz = tip[2] - hz, l = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (l == 0) l = 1; dx /= l; dy /= l; dz /= l;
                    Stick.Add(M4.Yxz(tip[0] - dx * .24, tip[1] - dy * .24, tip[2] - dz * .24, Math.Asin(-dy), Math.Atan2(dx, dz), 0, g));
                }
                else Stick.Add(M4.Yxz(kx + ox * .09 + ux * .05, gk + .008, kz + oz * .09 + uz * .05, 0, a + Math.PI + .5, 0, g));
            }
        }
        void Toasted() => Say("Дети пекут картошку в костре");
        static double[] Sc(double s) => M4.S(s, s, s);
    }
}
