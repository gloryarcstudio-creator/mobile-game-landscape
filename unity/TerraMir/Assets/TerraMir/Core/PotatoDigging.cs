// Digging potatoes by a house (step U661), the prototype's updateHarvest173 (KP, kpOk, kpStart, kpDraw, kpFinish): late in the summer (seasonPos() over
// .6) by day (eve under .5), not in rain or a storm over .3, the camera within 44, on a level cell by a house (HomePatch). Six hills, two rows of three,
// each with withered tops and three or four potatoes. For each the resident steps up to it (.5 s), digs it with a fork (1.5 s: the tops go, earth flies,
// the potatoes lie on the dug soil) and picks them, bending, one every .3 s: each flies into the wicker basket in .35 s, which fills. Then the resident
// takes the basket up (.5 s) and carries it to another cell of the house's ring, puts it down (.6 s, it shrinks away) and is free; the dug patch stays
// 150 s. Called away earlier, it leaves the patch as it is. The first time goes in the chronicle, with a message near the view. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PotatoDigging : HomePatch
    {
        public static readonly string[] STATES = { "off", "go", "step", "dig", "pick", "lift", "home", "put", "left" };
        const int HILLS = 6; const double STAYS = 150;
        static readonly double[][] HILL = { new[] { -.2, -.1 }, new[] { 0, -.1 }, new[] { .2, -.1 }, new[] { -.2, .12 }, new[] { 0, .12 }, new[] { .2, .12 } };   // KP_H
        protected override string Hook => St == "home" ? "harv173b" : "harv173";
        public sealed class Tuber { public int Hill, St; public double Lx, Lz, T, Ry; }   // St: 0 in the ground, 1 on it, 2 flying, 3 in the basket
        public readonly List<Tuber> Tubers = new List<Tuber>();
        public int Hill, Dug, Picked;                  // KP.k, KP.dug, KP.picked
        public double Age;                             // KP.bt
        double due, px, py, pz; double[] basket = new double[3];   // to the next potato; where the basket is put down; where it stands
        public readonly Part Tops, Soil, Potato, Fork, Basket, Fill;

        public PotatoDigging(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 173) : base(land, lands, sites, folk, seed)
        {
            Cool = 60; Tops = NewPart("rs_kp_top", HILLS, true); Soil = NewPart("rs_kp_soil", HILLS, false); Potato = NewPart("rs_kp_tuber", 4 * HILLS, true);
            Fork = NewPart("rs_kp_fork", 1, true); Basket = NewPart("rs_kp_basket", 1, true); Fill = NewPart("rs_kp_fill", 1, false);
        }

        public override bool Ok() => Summer > .6 && EveNow < .5 && !(Wet > .3) && CamDist() < 44;   // kpOk
        protected override double Patience => 70;
        protected override void Taken(double[] u)
        {
            Ry = Aside(); Hill = Dug = Picked = 0; Age = 0; Tubers.Clear();
            for (int k = 0; k < HILLS; k++)
                for (int e = 0, n = Rand() < .5 ? 4 : 3; e < n; e++)
                {
                    double a = Rand() * 6.28, r = .04 + Rand() * .05; Tubers.Add(new Tuber { Hill = k, Lx = HILL[k][0] + Math.Cos(a) * r, Lz = HILL[k][1] + Math.Sin(a) * r, Ry = Rand() * 6.28 });
                }
        }
        double Full => Picked / (double)Math.Max(1, Tubers.Count);   // KP.fill

        void Release() { Free(.6, 1); F = null; }
        void Leave() { Release(); St = "left"; Age = 0; foreach (var o in Tubers) if (o.St == 2) o.St = 3; }

        public override void Update(double dt, double t)
        {
            Hide(); if (St == "off") { if ((Cool -= dt) <= 0) Cool = Start(false) ? 160 + Rand() * 100 : 20; return; }
            bool gone = land.Bld[C] != 0 || land.Obj[C] != 0 || lands.Hidden(C), walks = St == "go" || St == "home";
            if (St == "left") { Age += dt; if (Age > STAYS || gone) St = "off"; }
            else if (gone || (walks ? Lost(dt) : Gone || F.State != "idle")) { if (Dug > 0 && !gone) Leave(); else { Release(); St = "off"; } }
            else
            {
                basket = Ground(Pt(-.36, -.16));
                if (St == "home") Carry(F); else if (St == "go" && !Arr) Stands(); else { if (St == "go") { Next("step", .5); Sx = F.X; Sz = F.Z; } Work(F, dt); }
            }
            if (St != "off") Draw();
        }

        void Set(double x, double y, double z, double r, double s)   // kpBasketDraw
        {
            Basket.Add(M4.Yxz(x, y, z, 0, r, 0, Math.Max(.01, s))); if (Full > .01) Fill.Add(M4.Yxz(x, y + (.015 + .07 * Full) * s, z, 0, r, 0, s));
        }
        void Stands() => Set(basket[0], basket[1], basket[2], Ry, 1);

        void Carry(Folk.Person f)                      // at the side of the one who walks
        {
            Folk.Drawn(f, out double x, out double y, out double z); x += Math.Cos(f.Rot) * .13; z -= Math.Sin(f.Rot) * .13; Set(x, y + .06, z, f.Rot, 1);
            if (Arr) { Next("put", .6); px = x; py = y; pz = z; }
        }

        void Work(Folk.Person f, double dt)
        {
            Folk.Drawn(f, out double fx, out double fy, out double fz); U += dt; double tip = .06, tilt = -.27, lean = 0, ahead = 0; bool fork = St != "lift", near = NearCam(C);
            if (St == "step") { var p = Pt(HILL[Hill][0], HILL[Hill][1] - .24); double k = Math.Min(1, U / .5); f.X = Sx + (p[0] - Sx) * k; f.Z = Sz + (p[1] - Sz) * k; if (U >= .5) Next("dig", 1.5); }
            else if (St == "dig")
            {
                double u = Math.Min(1, U / 1.5);
                if (u < .35) { double k = u / .35; tip = .06 - .1 * k; lean = .06 + .08 * k; }
                else if (u < .65) { double k = (u - .35) / .3; tip = -.04 + .16 * k; tilt = -.27 - .4 * k; lean = .14 + .06 * k; }
                else if (u < .85) { double k = (u - .65) / .2; tip = .12 - .06 * k; tilt = -.67 + .35 * k; ahead = .04 * k; lean = .2 - .08 * k; }
                else { double k = (u - .85) / .15; tilt = -.32 + .05 * k; ahead = .04 * (1 - k); lean = .12 * (1 - k); }
                if (u >= .7 && Dug <= Hill)
                {
                    Dug = Hill + 1; foreach (var o in Tubers) if (o.Hill == Hill) o.St = 1;
                    var p = Pt(HILL[Hill][0], HILL[Hill][1]); Puff(p[0] + TerraMath.Wdx(p[0], p[1]), Gy + .05, p[1] + TerraMath.Wdz(p[0], p[1])); if (near) Beep(150, .12, .012, "triangle", 90);
                }
                if (U >= 1.5) { Next("pick", 1); due = 0; }
            }
            else if (St == "pick")
            {
                lean = .3 * Math.Min(1, U / .3); tip = 0; tilt = -.05; ahead = -.05;
                if ((due -= dt) <= 0) { var o = Tubers.Find(q => q.Hill == Hill && q.St == 1); if (o != null) { o.St = 2; o.T = 0; due = .3; } }
                foreach (var o in Tubers) if (o.St == 2 && (o.T += dt) >= .35) { o.St = 3; Picked++; if (near) Beep(300, .05, .006, "triangle", 220); }
                if (U > .5 && !Tubers.Exists(o => o.Hill == Hill && o.St < 3))
                {
                    if (!Said && near) { Said = true; Tell("harvest1", "Житель копает картошку и собирает её в корзину"); }   // «В конце лета житель впервые выкопал у дома молодую картошку»
                    Hill++; if (Hill >= HILLS) Next("lift", .5); else { Next("step", .5); Sx = f.X; Sz = f.Z; }
                }
            }
            else if (St == "lift")
            {
                double k = Math.Min(1, U / .5), x = fx + Math.Cos(Ry) * .13, z = fz - Math.Sin(Ry) * .13; lean = .3 * (1 - k);
                Set(basket[0] + (x - basket[0]) * k, basket[1] + (fy + .06 - basket[1]) * k, basket[2] + (z - basket[2]) * k, Ry, 1);
                if (U >= .5)
                {
                    var way = sites.List.Contains(Home) ? folk.BfsPath(folk.CellOf(f), c => c != C && land.Obj[c] == 0 && land.Heights[c] >= 2 && sites.InRing(c, Home)) : null;
                    if (way != null && way.Count > 0 && way.Count <= 40) { Next("home", 1); Arr = false; W = 0; f.RotX = 0; folk.Send(f, way, Hook); return; }
                    Next("put", .6); px = basket[0]; py = basket[1]; pz = basket[2];
                }
            }
            else                                       // put
            {
                f.RotX = 0; if (U >= .6) { Leave(); Cool = 160 + Rand() * 100; return; }
                Set(px, py, pz, Ry, Math.Max(0, 1 - Math.Max(0, U - .3) / .3)); return;
            }
            f.Rot = Ry; f.RotX = Reduced ? 0 : lean; if (!fork) return;
            Fork.Add(Tool(f, ahead, tip, tilt, 0)); Stands();
        }

        void Draw()                                    // kpDraw
        {
            for (int k = 0; k < HILLS; k++)
            {
                var w = Ground(Pt(HILL[k][0], HILL[k][1]));
                if (k < Dug) Soil.Add(M4.Mul(M4.T(w[0], w[1] + .002, w[2]), M4.RY(Ry + k * .7))); else Tops.Add(M4.Yxz(w[0], w[1], w[2], 0, Ry + k * 1.3, 0));
            }
            foreach (var o in Tubers)
            {
                if (o.St == 0 || o.St == 3) continue;
                var w = Ground(Pt(o.Lx, o.Lz)); double x = w[0], y = w[1] + .02, z = w[2]; if (o.St == 1) { Potato.Add(M4.Yxz(x, y, z, 0, o.Ry, 0)); continue; }
                double e = Math.Min(1, o.T / .35); Potato.Add(M4.Xyz(x + (basket[0] - x) * e, y + (basket[1] + .09 - y) * e + Math.Sin(Math.PI * e) * .18, z + (basket[2] - z) * e, e * 5, o.Ry, 0, 1));
            }
        }
    }
}
