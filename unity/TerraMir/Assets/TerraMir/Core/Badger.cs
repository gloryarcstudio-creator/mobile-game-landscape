// The badger (step U244), the prototype's updateBadger140, looks and sound only: at dusk (eve over .25), no rain over .4. When its
// wait runs out (8 s at first, 12 s on when there is nowhere to go, 60 to 120 s after a visit) it takes a forest-edge spot near
// the view as the bear does (brSpot), not within 8 of the bear or 6 of the boars, and its region. The sett (an earth mound with a
// dark hole, facing a random way) is the region cell within 3 of the spot with the fewest trees round it and none just on the
// camera's side. It slides out of the hole (1.5 s), sniffs (head up and down, snuffling), walks to region cells within 2 of it and
// 3 of the sett (.3 a second) and digs (head down; the clods fly with the boars' clods), and after 40 to 55 s, or when the dusk
// ends or its cell is built on, walks home and slides into the hole (1.2 s); the sett fades in 4 s. A walking resident within 2
// makes it hurry home (.7 a second). The chronicle and a message the first time it is seen near the view.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Badger : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "badger1";      // «У лесной опушки впервые видели барсука»
        public const string SEEN_T = "В сумерках из норы вышел барсук";
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // the meadow or rock look, winter under .3, not winter
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // BDG: St off, out, sniff, walk, dig, home, in, gone
        public string St = "off";
        public double T = 8, X, Z, Ry, Vis, Life, Pitch, Sry, Sx, Sz, Sv, Chk, Dt, Sn;
        public int C = -1, Cur = -1, Digs, Scared, N, Tones;
        public bool Said, Fast;
        public List<int> SetList; public HashSet<int> Set;   // the region, and its cells in the order they were found
        public List<int> Path;
        // drawn: the sett while SettOn at SettAt [x, y, z, turn, size]; the badger while Shown at BodyAt [x, y, z, turn, size, the
        // head's pitch about (0, .06, .1)]
        public bool SettOn, Shown;
        public readonly double[] SettAt = new double[5], BodyAt = new double[6];
        readonly LandShape land; readonly Folk folk; readonly Bear bear; readonly Boar boar;

        public Badger(LandShape land, Folk folk, Bear bear, Boar boar, int seed = 140)
        {
            this.land = land; this.folk = folk; this.bear = bear; this.boar = boar;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // bdgOk()
        bool Ok()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve > .25 && !((RainK != null ? RainK() : 0) > .4);
        }

        // nearCam(c)
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // bdgSett(c0, set): the region cell within 3 with the fewest trees round it (one at least) and none toward the camera
        int Sett(int c0, List<int> set)
        {
            int i0 = c0 % land.W, j0 = c0 / land.W, best = c0;
            double bs = 1e9, px = CamPX(), pz = CamPZ();
            foreach (int c in set)
            {
                int i = c % land.W, j = c / land.W;
                double d = TerraMath.JsHypot(i - i0, j - j0);
                if (d > 3) continue;
                int n = bear.TreeN(c);
                if (n < 1) continue;
                double ax = px - i - .5, az = pz - j - .5, al = TerraMath.JsHypot(ax, az);
                if (al == 0) al = 1;
                int blk = 0;
                for (int q = 1; q <= 2; q++)
                {
                    int x = i + (int)Math.Floor(ax / al * q + .5), y = j + (int)Math.Floor(az / al * q + .5);   // Math.round
                    if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) blk += q == 1 ? 4 : 2;
                }
                double sc = n * 1.5 + blk + d * .3;
                if (sc < bs) { bs = sc; best = c; }
            }
            return best;
        }

        // bdgGo(c)
        void Go(int c) { Path = bear.Way(Cur, c, Set) ?? new List<int>(); }

        // bdgWander(): to a region cell within 2.2 of it and 3 of the sett (any region cell if none)
        void Wander()
        {
            int ci = Cur % land.W, cj = Cur / land.W, si = C % land.W, sj = C / land.W;
            var a = SetList.Where(c => c != Cur && TerraMath.JsHypot(c % land.W - ci, c / land.W - cj) <= 2.2 && TerraMath.JsHypot(c % land.W - si, c / land.W - sj) <= 3).ToList();
            var from = a.Count > 0 ? a : SetList;
            Go(from[(int)Math.Floor(Rand() * from.Count)]);
        }

        // bdgStep(dt, sp[, tx, tz]): on along the way to a spot of its own in each cell, or straight to (tx, tz); true when there
        bool Step(double dt, double sp, bool to = false, double tx = 0, double tz = 0)
        {
            if (!to)
            {
                if (Path == null || Path.Count == 0) return true;
                int c = Path[0], i = c % land.W, j = c / land.W;
                tx = i + .5 + (TerraMath.Hash(i + 3, j + 9) - .5) * .4; tz = j + .5 + (TerraMath.Hash(j + 1, i + 6) - .5) * .4;
            }
            double dx = tx - X, dz = tz - Z, d = TerraMath.JsHypot(dx, dz);
            if (d < .04)
            {
                if (Path != null && Path.Count > 0 && !to) { Cur = Path[0]; Path.RemoveAt(0); return Path.Count == 0; }
                return true;
            }
            double st = Math.Min(d, sp * dt);
            X += dx / d * st; Z += dz / d * st;
            double da = Math.Atan2(dx, dz) - Ry;
            da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Ry += da * Math.Min(1, dt * 6);
            return false;
        }

        // bdgHome(fast)
        void Home(bool fast) { St = "home"; Fast = fast; Go(C); }

        // updateBadger140(dt, t)
        public void Update(double dt, double t)
        {
            bool rm = !ReducedMotion;
            if (St == "off")
            {
                Vis = Sv = 0; SettOn = Shown = false;
                if (!Ok() || (T -= dt) > 0) return;
                int p = bear.Spot(Rand, out var region);
                if (p < 0 || bear.St != "off" && TerraMath.JsHypot(bear.X - (p % land.W + .5), bear.Z - (p / land.W + .5)) < 8
                    || boar.St != "off" && TerraMath.JsHypot(boar.X - (p % land.W + .5), boar.Z - (p / land.W + .5)) < 6) { T = 12; return; }
                int c = Sett(p, region), i = c % land.W, j = c / land.W;
                St = "out"; C = c; SetList = region; Set = new HashSet<int>(region); Cur = c; Path = null; Sry = Rand() * 6.283;
                Sx = i + .5 + (TerraMath.Hash(i + 5, j + 2) - .5) * .3; Sz = j + .5 + (TerraMath.Hash(j + 8, i + 1) - .5) * .3;
                T = 0; Life = 40 + Rand() * 15; Said = false; Chk = 1; Pitch = 0; Fast = false;
                Ry = Sry; X = Sx + Math.Sin(Sry) * .17; Z = Sz + Math.Cos(Sry) * .17; N++;
            }
            bool near = NearCam(C);
            Life -= dt;
            if (St != "gone" && St != "in") Sv = Math.Min(1, Sv + dt * 1.5);
            if (St != "home" && St != "in" && St != "gone" && St != "out")
            {
                if (!Ok() || Life <= 0 || land.Obj[Cur] != 0 || land.Bld[Cur] != 0) Home(false);
                else if ((Chk -= dt) <= 0)
                {
                    Chk = .4;
                    var f = folk.People.Find(o => o.State == "walk" && TerraMath.JsHypot(o.X - X, o.Z - Z) < 2);
                    if (f != null) { Home(true); Scared++; if (near) { Tones++; this.Beep(520, .1, .02, "square", 380); } }
                }
            }
            if (St == "out")
            {
                T += dt;
                double k = Math.Min(1, T / 1.5);
                Vis = k; X = Sx + Math.Sin(Sry) * (.17 + .2 * k); Z = Sz + Math.Cos(Sry) * (.17 + .2 * k); Ry = Sry;
                if (k >= 1) { St = "sniff"; T = 2.5 + Rand() * 1.5; Sn = .3; }
            }
            else if (St == "sniff")
            {
                Vis = 1; T -= dt;
                if ((Sn -= dt) <= 0) { Sn = 1 + Rand(); if (near && CamDist() < 34) { Tones++; this.Beep(190, .08, .02, "triangle", 150); } }   // a snuffle
                if (T <= 0)
                {
                    if (Digs == 0 && Rand() < .5) { St = "dig"; T = 2.5 + Rand() * 2; Dt = 0; Digs++; }
                    else { St = "walk"; Wander(); }
                }
            }
            else if (St == "walk")
            {
                if (Step(dt, .3))
                {
                    if (Rand() < .7) { St = "dig"; T = 2.5 + Rand() * 2; Dt = 0; Digs++; }
                    else { St = "sniff"; T = 1.5 + Rand() * 1.5; }
                }
            }
            else if (St == "dig")
            {
                T -= dt;
                if ((Dt -= dt) <= 0)
                {
                    Dt = .28;
                    double sx = X + Math.Sin(Ry) * .26, sz = Z + Math.Cos(Ry) * .26;
                    if (boar.Dirt.Count >= Boar.DIRT) boar.Dirt.RemoveAt(0);
                    double a = Ry + Math.PI + (Rand() - .5) * 1.6, v = .3 + Rand() * .35;
                    boar.Dirt.Add(new Clod { X = sx, Z = sz, Y = land.Underfoot(sx, sz) + .03, Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v, Vy = .7 + Rand() * .5, T = 1.1 });
                }
                if (T <= 0) { St = "walk"; Wander(); }
            }
            else if (St == "home")
            {
                double hx = Sx + Math.Sin(Sry) * .37, hz = Sz + Math.Cos(Sry) * .37, sp = Fast ? .7 : .3;
                if (Path != null && Path.Count > 0) Step(dt, sp);
                else if (Step(dt, sp, true, hx, hz)) { St = "in"; T = 0; Ry = Sry + Math.PI; }
            }
            else if (St == "in")
            {
                T += dt;
                double da = Sry + Math.PI - Ry;
                da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Ry += da * Math.Min(1, dt * 8);
                double k = Math.Min(1, T / 1.2);
                Vis = 1 - k; X = Sx + Math.Sin(Sry) * (.37 - .22 * k); Z = Sz + Math.Cos(Sry) * (.37 - .22 * k);
                if (k >= 1) { St = "gone"; T = 0; }
            }
            else if (St == "gone")
            {
                Vis = 0; T += dt; Sv = Math.Max(0, 1 - T / 4);
                if (T >= 4) { St = "off"; T = 60 + Rand() * 60; SettOn = Shown = false; return; }
            }
            if (!Said && Vis > .9 && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            SettAt[0] = Sx; SettAt[1] = land.Underfoot(Sx, Sz) - .02; SettAt[2] = Sz; SettAt[3] = Sry; SettAt[4] = Sv; SettOn = Sv > .01;
            if (Vis <= .01) { Shown = false; return; }
            bool moving = St == "walk" || St == "home" || St == "out" || St == "in";
            double pT = St == "dig" ? .35 + (rm ? Math.Sin(t * 10) * .08 : 0) : St == "sniff" ? (rm ? Math.Sin(t * 3.1) * .12 - .04 : 0) : 0;
            Pitch += (pT - Pitch) * Math.Min(1, dt * 6);
            double sk = St == "out" || St == "in" ? .75 + .25 * Vis : 1;
            BodyAt[0] = X; BodyAt[1] = land.Underfoot(X, Z) + (moving && rm ? Math.Abs(Math.Sin(t * (Fast ? 15 : 10))) * .01 : 0) - (1 - sk) * .1; BodyAt[2] = Z;
            BodyAt[3] = Ry; BodyAt[4] = 1.1 * sk; BodyAt[5] = Pitch; Shown = true;
        }
    }
}
