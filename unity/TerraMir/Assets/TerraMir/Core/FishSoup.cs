// Fish soup on a campfire (step U557), the prototype's updateUha279 (UHA, uhaStart, uhaOk): in the summer at dusk (eve .35–.85), not in
// rain or a storm over .2, the camera within 44, a free resident comes to a shore cell within 12 of the view and on screen. The frame:
// local z toward the camera, x across; the fire at (0, −.16), the resident at (.28 bs, −.32), the log to sit on at (.39 bs, −.385), all on
// level open land. Scored like the scythe, without the children. States: go → set 1.2 s (stones, logs, tripod and pot appear, the fire
// catches) → stir 3.5 s → fish 1.8 s (two fish fly into the pot) → stir2 2.5 s → taste 1.8 s (the ladle to the mouth, a nod) → sit 5 s (on
// the log) → left (the resident is free; the fire burns down over 25 s or until the view is over 25 away, then all shrinks). Steam rises
// while the fire is up. The first tasting near the view goes in the chronicle, with a message. The sounds are not ported, their random
// is kept. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FishSoup : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "stir", "fish", "stir2", "taste", "sit", "left" };
        protected override string Hook => "uha279";
        public double Age, G = 1, Fire, Cr;
        public int Bs = 1;
        public readonly Part Stones, Logs, Tripod, Pot, Flame, Core, Steam, Ladle, Fish, Seat;
        sealed class Puff { public double X, Y, Z, T, Vx, Vz; }
        readonly List<Puff> puffs = new List<Puff>();
        public int Puffs => puffs.Count;

        public FishSoup(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 279) : base(land, lands, sites, folk, seed)
        {
            Cool = 150;
            Stones = NewPart("rs_uha_stones", 1, true); Logs = NewPart("rs_uha_logs", 1, true); Tripod = NewPart("rs_uha_tripod", 1, true); Pot = NewPart("rs_uha_pot", 1, true);
            Flame = NewPart("rs_uha_flame", 3, false, 0xff8a2a, .9); Core = NewPart("rs_uha_core", 3, false, 0xffe27a); Steam = NewPart("rs_uha_steam", 12, false, 0xf4f6f8, .42);
            Ladle = NewPart("rs_uha_ladle", 1, false); Fish = NewPart("rs_uha_fish", 2, false); Seat = NewPart("rs_uha_seat", 1, true);
        }

        public bool Ok() => EveNow > .35 && EveNow < .85 && !(Wet > .2) && CamDist() < 44;   // uhaOk

        static readonly double[][] FIRE = { new[] { 0, -.16 }, new[] { .16, -.16 }, new[] { -.16, -.16 }, new[] { 0, -.32 }, new[] { 0, 0.0 } };
        static readonly double[][] SIDE = { new[] { .28, -.32 }, new[] { .39, -.385 }, new[] { .4, -.25 } };
        sealed class Site { public int C, Bs; public double K; }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(), ry0 = Math.Atan2(u[0], u[1]), s0 = Math.Sin(ry0), c0 = Math.Cos(ry0); int R = any ? 18 : 12; var L = new List<Site>();
            for (int j = (int)Math.Floor(tz) - R; j <= tz + R; j++)
                for (int i = (int)Math.Floor(tx) - R; i <= tx + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (!PlCell(c) || !folk.IsShore(c)) continue;
                    double cx = i + .5, cz = j + .5, d = Hyp(cx - tx, cz - tz); if (d > R) continue;
                    double y0 = land.StandY(cx, cz); if (!any && !OnView(cx, y0, cz, .8, .8)) continue;
                    bool Fit(double[][] pts, int side) { foreach (var p in pts) { double lx = p[0] * side, lz = p[1]; if (!Level(cx + lx * c0 + lz * s0, cz - lx * s0 + lz * c0, y0)) return false; } return true; }
                    if (!Fit(FIRE, 1)) continue;
                    for (int bs = 1; bs >= -1; bs -= 2)
                    {
                        if (!Fit(SIDE, bs)) continue;
                        double k = d * .6 + Hyp(cx - px, cz - pz) * .3 + (Seen(c, u[0], u[1]) ? 0 : 6) + Crowd(cx, cz, 1.6) * 2.5;
                        if (!Before(cx, cz, u, ref k)) continue;
                        L.Add(new Site { C = c, K = k, Bs = bs }); break;
                    }
                }
            Sort(L, (a, b) => a.K - b.K); SeenFirst(L, 5, s => s.C);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; double cx = S.C % land.W + .5, cz = S.C / land.W + .5;
                var f = Nearest(cx, cz); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, S.C); if (way == null) continue;
                X = cx; Z = cz; Gy = land.StandY(cx, cz); Ry = ry0; Bs = S.Bs; Age = 0; G = 1; Fire = 0; Cr = 0; puffs.Clear();
                Call(f, way, S.C); return true;
            }
            return false;
        }

        void Release() { Free(.4, .5); F = null; }
        void End() { Release(); St = "off"; Cool = 380 + Rand() * 160; Hide(); puffs.Clear(); }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; } return; }
            var f = F; double m = Reduced ? .4 : 1; bool near = NearCam(C) && CamDist() < 38 && !Reduced;
            if (St == "left")
            {
                Age += dt; Fire = Math.Max(0, 1 - Age / 25);
                if (Age > 25 || Hyp(CamX() - X, CamZ() - Z) > 25 || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0) G -= dt * 1.25;
                if (G <= 0) { End(); return; }
            }
            else if (St == "go") { if (Lost(dt)) { End(); return; } if (Arr) { W = 0; Sx = f.X; Sz = f.Z; Next("set", 1.2); } }
            else if (Gone || f.State != "idle" || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0) { End(); return; }
            else f.Wait = 99;
            U += dt;
            double e = Math.Min(1, U / Dur), tilt = 0, sit = 0, grow = 1; string st = St;
            double[] R = Pt(.28 * Bs, -.32), seat = Pt(.39 * Bs, -.385), fire = Pt(0, -.16); double fh = Math.Atan2(fire[0] - R[0], fire[1] - R[1]);
            bool stir = false; double lx = 0, lz = 0, up = 0; double[] fish = { -1, -1 };
            if (st == "set")
            {
                double k = SStep(0, .4, e); f.X = Sx + (R[0] - Sx) * k; f.Z = Sz + (R[1] - Sz) * k; tilt = .22 * Math.Sin(Math.PI * e) * m; grow = e; Fire = SStep(.6, 1, e);
                if (e >= 1) Next("stir", 3.5);
            }
            else if (st == "stir" || st == "stir2")
            {
                f.X = R[0]; f.Z = R[1]; tilt = .12 * m; double a = U * 4.2; stir = true; lx = Math.Cos(a) * .03; lz = Math.Sin(a) * .03;
                if (e >= 1) Next(st == "stir" ? "fish" : "taste", 1.8);
            }
            else if (st == "fish") { f.X = R[0]; f.Z = R[1]; tilt = .1 * m; fish[0] = SStep(.1, .45, e); fish[1] = SStep(.5, .85, e); if (near && Due(.45 * Dur, dt)) Beep(240, .07, .02, "sine", 140); if (near && Due(.85 * Dur, dt)) Beep(220, .07, .02, "sine", 130); if (e >= 1) Next("stir2", 2.5); }
            else if (st == "taste")
            {
                f.X = R[0]; f.Z = R[1]; double k = SStep(.1, .35, e) * (1 - SStep(.78, .95, e)); tilt = (.12 * (1 - k) - .08 * k + (e > .5 && e < .78 ? Math.Max(0, Math.Sin((e - .5) / .28 * Math.PI * 2)) * .12 : 0)) * m;
                if (k > .02) up = k; else stir = true;
                if (!Said && e > .55 && NearCam(C)) { Said = true; if (near) { Beep(659, .12, .008, "triangle"); Beep(880, .18, .008, "triangle", 0, .12); } Tell("uha1", "Житель варит на берегу уху"); }   // «Житель впервые варил уху на костре у воды»
                if (e >= 1) Next("sit", 5);
            }
            else if (st == "sit")
            {
                double k = SStep(0, .15, e); f.X = R[0] + (seat[0] - R[0]) * k; f.Z = R[1] + (seat[1] - R[1]) * k; sit = -.07 * k; tilt = -.04 * k;
                if (e >= 1) { Release(); Next("left", 1); Age = 0; G = 1; }
            }
            if (f != null && st != "go" && st != "left") { f.Rot += Wrap(fh - f.Rot) * Math.Min(1, dt * 8); f.SitY = sit; f.RotX += (tilt - f.RotX) * Math.Min(1, dt * 10); }
            Hide(); if (st == "go") return;
            double g = st == "left" ? Math.Max(0, G) : 1, fi = Fire * g;
            double Gs(double k) => st == "set" ? SStep(k, k + .35, grow) : g;
            Stones.Add(Put(0, 0, -.16, 0, Gs(0))); Logs.Add(Put(0, 0, -.16, 0, Gs(.15))); Tripod.Add(Put(0, 0, -.16, 0, Gs(.35))); Pot.Add(Put(0, 0, -.16, 0, Gs(.45)));
            Seat.Add(Put(.39 * Bs, 0, -.385, Math.Atan2(-.28 * Bs, .16), Gs(.25)));
            if (fi > .02)
                for (int i = 0; i < 3; i++)
                {
                    double fl = m > .5 ? .75 + .25 * Math.Sin(t * (13 + i * 3) + i * 2) + .12 * Math.Sin(t * 29 + i) : .9, a = i * 2.1, ox = Math.Cos(a) * .03, oz = -.16 + Math.Sin(a) * .03;
                    Flame.Add(Put(ox, .03, oz, t * .3, fi * fl * (i != 0 ? 1.1 : 1.4))); Core.Add(Put(ox, .03, oz, 0, fi * fl * (i != 0 ? 1.05 : 1.3)));
                }
            var pc = Wl(fire[0], fire[1]);
            if ((stir || up > 0) && f != null)
            {
                double sr = Math.Sin(f.Rot), cr = Math.Cos(f.Rot), wx = f.X + TerraMath.Wdx(f.X, f.Z), wz = f.Z + TerraMath.Wdz(f.X, f.Z); double[] p, h;
                if (stir) { p = new[] { pc[0] + lx, Gy + .215, pc[1] + lz }; h = new[] { wx + sr * .1, Gy + .3, wz + cr * .1 }; }
                else
                {
                    double hx = wx + sr * .075, hz = wz + cr * .075; p = new[] { pc[0] + (hx - pc[0]) * up, Gy + .215 + (.37 - .215) * up, pc[1] + (hz - pc[1]) * up };
                    h = new[] { p[0] + sr * .12 - cr * .05 * Bs, p[1] - .1, p[2] + cr * .12 + sr * .05 * Bs };
                }
                var M = new double[16]; MushroomString.Seg(M, p, h, 1, 1); Ladle.Add(M);
            }
            if (f != null)
                for (int i = 0; i < 2; i++)
                {
                    double k = fish[i]; if (k < 0 || k >= 1) continue;
                    double ax = f.X + Math.Sin(f.Rot) * .1, az = f.Z + Math.Cos(f.Rot) * .1; var q = Wl(ax + (fire[0] - ax) * k, az + (fire[1] - az) * k);
                    Fish.Set(i, M4.Xyz(q[0], Gy + .22 + Math.Sin(Math.PI * k) * .1, q[1], -1 + 2 * k, f.Rot + Math.PI / 2, 0, 1.7));
                }
            if (fi > .3 && !Reduced && Rand() < dt * 3.2 * fi && puffs.Count < 12)
            {
                var p = new Puff { Y = Gy + .24 }; p.X = pc[0] + (Rand() - .5) * .06; p.Z = pc[1] + (Rand() - .5) * .06; p.Vx = (Rand() - .5) * .06; p.Vz = (Rand() - .5) * .06; puffs.Add(p);
            }
            if (near && fi > .3 && (Cr -= dt) <= 0) { Cr = .15 + Rand() * .5; Hiss(3000 + Rand() * 2000, 1800, .05, .02 * fi, 2); }
            for (int q = puffs.Count - 1; q >= 0; q--) { var p = puffs[q]; p.T += dt; p.Y += dt * .16; p.X += p.Vx * dt; p.Z += p.Vz * dt; if (p.T > 2.2) puffs.RemoveAt(q); }
            foreach (var p in puffs) { double s = (.6 + p.T * .9) * (1 - p.T / 2.4) * g; Steam.Add(M4.Xyz(p.X, p.Y, p.Z, 0, 0, 0, s)); }
        }
    }
}
