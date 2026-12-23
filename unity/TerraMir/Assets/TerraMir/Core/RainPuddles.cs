// Puddles in the rain (step U615), the prototype's updatePuddles177 (LU, luMake, luSplash). While it rains harder than .35 a puddle comes every .6 s on a
// random flat cell within 9 of the view, a path three times as likely as grass, .9 from the others, up to 9 near the view and 14 in all. It fills in some
// 14 s of full rain and dries in 50 s. The drops draw rings on it; a resident or a child that walks through one splashes, at most every .45 s, and near the
// view the first time goes in the chronicle, with a message, then once in 200 s. They have the colour of the sky. The sound is not ported (its random is
// drawn). These are the small ones all over the place; those the children jump in are Core/Puddles. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class RainPuddles : ResidentScene
    {
        public const int MAX = 14, NEAR = 9, BITS = 40;   // LU_N; near the view; rings and drops at most
        public const int DEEP = 0x6a7e86, PALE = 0xeef6f8, DROP = 0xd8e8f0;
        protected override string Hook => "puddles177";
        public sealed class Puddle { public int C; public double X, Z, Wx, Wz, Y, R, S, Ry; }
        public sealed class Ring { public double X, Z, Y, T, M; }
        public sealed class Bit { public double X, Y, Z, Ground, Vx, Vy, Vz; }
        sealed class Walker { public double X, Z, T; }  // luX, luZ, luT
        public readonly List<Puddle> List = new List<Puddle>();
        public readonly List<Ring> Rings = new List<Ring>();
        public readonly List<Bit> Bits = new List<Bit>();
        public Func<double[]> Sky = () => new double[] { .5, .6, .7 };   // skyNow, linear
        public double[] Colour = new double[3];        // the water's colour now, linear
        public int Made, Splashes;
        double next, told; readonly Kids kids; readonly double[] deep = Evening.Lin(DEEP), pale = Evening.Lin(PALE);
        readonly Dictionary<object, Walker> walkers = new Dictionary<object, Walker>();
        public readonly Part Water, Circles, Drops;

        public RainPuddles(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int seed = 177) : base(land, lands, sites, folk, seed)
        {
            this.kids = kids; X = Z = -1e3; Water = NewSheet("rs_lu_puddle", MAX); Circles = NewSheet("rs_lu_ring", BITS); Drops = NewPart("rs_lu_drop", BITS, false, DROP);
        }
        public double Till => next;                     // LU.t: how long until the next one may come

        bool Flat(int c)   // luCellOk
        {
            if (land.Heights[c] < 2 || land.Bld[c] != 0 || land.Obj[c] != 0 || land.Rock[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || sites.WaterAt(c) || lands.Hidden(c) || Held(c) || folk.IsShore(c)) return false;
            foreach (var d in DIRS)
            {
                int i = c % land.W + d[0], j = c / land.W + d[1]; if (!land.Inb(i, j)) return false;
                int n = land.Idx(i, j); if (land.Heights[n] != land.Heights[c] || sites.WaterAt(n)) return false;
            }
            return true;
        }

        void Make()   // luMake
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), best = -1; double most = -1;
            for (int n = 0; n < 30; n++)
            {
                int i = ci + (int)Math.Floor((Rand() - .5) * 18), j = cj + (int)Math.Floor((Rand() - .5) * 18); if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j); if (Hyp(i + .5 - CamX(), j + .5 - CamZ()) > 9 || !Flat(c) || List.Exists(p => Hyp(p.X - i - .5, p.Z - j - .5) < .9)) continue;
                double k = (land.Path[c] != 0 ? 3 : 1) * Rand(); if (k > most) { most = k; best = c; }
            }
            if (best < 0) return;
            double x = best % land.W + .35 + Rand() * .3, z = best / land.W + .35 + Rand() * .3;
            List.Add(new Puddle { C = best, X = x, Z = z, Wx = x + TerraMath.Wdx(x, z), Wz = z + TerraMath.Wdz(x, z), Y = land.StandY(x, z) + .016, R = .15 + Rand() * .1, S = .05, Ry = Rand() * 6.28 }); Made++;
        }

        void Splash(double x, double y, double z, double t)   // luSplash
        {
            Splashes++;
            for (int e = 0; e < 5 && Bits.Count < BITS; e++) { double a = Rand() * 6.28, v = .2 + Rand() * .3; Bits.Add(new Bit { X = x, Y = y + .01, Z = z, Ground = y, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v, Vy = .55 + Rand() * .45 }); }
            if (Rings.Count < BITS) Rings.Add(new Ring { X = x, Z = z, Y = y + .002, M = .13 });
            if (Hyp(x - CamX(), z - CamZ()) >= 12 || CamDist() >= 32) return;
            Rand();   // the splash's pitch
            if ((ChronOnce == null || ChronOnce("puddle1")) || told == 0 || t - told > 200) { told = t; Say("Жители шлёпают по лужам"); }   // «После дождя жители впервые зашлёпали по лужам»
        }

        void Walks(object who, double x, double z, double dt, double t)
        {
            bool known = walkers.TryGetValue(who, out var w); if (!known) walkers[who] = w = new Walker();
            bool moved = known && Hyp(x - w.X, z - w.Z) > .004; w.X = x; w.Z = z; if (!moved || (w.T -= dt) > 0) return;
            foreach (var p in List) if (p.S > .3 && Hyp(x - p.X, z - p.Z) < p.R * p.S * .9) { w.T = .45; Splash(x + TerraMath.Wdx(x, z), p.Y, z + TerraMath.Wdz(x, z), t); return; }
        }

        public override void Update(double dt, double t)
        {
            double rain = Wet; Hide();
            if (rain > .35 && List.Count < MAX && (next -= dt) <= 0) { next = .6; if (List.FindAll(p => Hyp(p.X - CamX(), p.Z - CamZ()) < 9).Count < NEAR) Make(); }
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var p = List[k]; if (land.Bld[p.C] != 0 || land.Obj[p.C] != 0 || lands.Hidden(p.C) || sites.WaterAt(p.C)) { List.RemoveAt(k); continue; }
                if (rain > .2) p.S = Math.Min(1, p.S + dt * rain / 14); else if ((p.S -= dt * (1.0 / 50)) <= 0) List.RemoveAt(k);
            }
            if (rain > .2 && !Reduced)
                foreach (var p in List)
                    if (Rings.Count < BITS && Rand() < dt * 4 * rain * p.S) { double a = Rand() * 6.28, q = Math.Sqrt(Rand()) * p.R * p.S * .8; Rings.Add(new Ring { X = p.Wx + Math.Cos(a) * q, Z = p.Wz + Math.Sin(a) * q, Y = p.Y + .002, M = .06 }); }
            if (List.Count > 0)
            {
                foreach (var f in folk.People) Walks(f, f.X, f.Z, dt, t);
                if (kids != null) foreach (var h in kids.List) if (h.Ok && h.Grow > .5) Walks(h, h.X, h.Z, dt, t);
            }
            else if (walkers.Count > 0 && rain <= 0) walkers.Clear();
            var sky = Sky(); var c = new double[3]; for (int k = 0; k < 3; k++) { double v = sky[k] * .82; c[k] = v + (deep[k] - v) * .3; }
            Colour = c;
            foreach (var p in List) { double r = p.R * p.S; Water.Add(M4.Mul(M4.T(p.Wx, p.Y, p.Wz), M4.RY(p.Ry), M4.S(r, 1, r)), c); }
            for (int k = Rings.Count - 1; k >= 0; k--) if ((Rings[k].T += dt) > .7) Rings.RemoveAt(k);
            foreach (var r in Rings) { double k = r.T / .7, sc = .015 + k * r.M; Circles.Add(M4.Mul(M4.T(r.X, r.Y, r.Z), M4.S(sc, 1, sc)), Lerp(pale, c, k)); }
            for (int k = Bits.Count - 1; k >= 0; k--) { var d = Bits[k]; d.Vy -= 3.2 * dt; d.X += d.Vx * dt; d.Y += d.Vy * dt; d.Z += d.Vz * dt; if (d.Y < d.Ground) Bits.RemoveAt(k); }
            foreach (var d in Bits) Drops.Add(M4.T(d.X, d.Y, d.Z));
        }
    }
}
