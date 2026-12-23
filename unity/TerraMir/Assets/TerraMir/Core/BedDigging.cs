// Digging a vegetable bed by a house (step U660), the prototype's updateDig154 (VK, vkOk, vkStart, vkDraw): early in the summer (seasonPos() under .5; on the
// page in spring, which this game does not have) by day (eve under .5), not in rain or a storm over .3, the camera within 44, on a level cell by a house
// (HomePatch; +8 a building and +3 a tree within 3 of the way to the camera). Nine squares, three by three, .2 apart: for each the resident steps up to it
// (.5 s) and digs for 1.5 s: the spade goes in, lifts a clod, turns it over, and the square is dug, earth flying; then a rest of 1.8 s on the spade, and
// the resident is free. The bed stays 260 s (it is left as it is when the resident is called away), and from 70 s sprouts grow on it, three on each
// square, for 40 s. The first bed goes in the chronicle, with a message if it is near the view. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class BedDigging : HomePatch
    {
        public static readonly string[] STATES = { "off", "go", "step", "dig", "rest", "left" };
        const int N = 9; const double STAYS = 260;
        protected override string Hook => "dig154";
        public int Square, Dug;                        // VK.k, VK.dug
        public double Age;                             // VK.bt
        public readonly double[] Skew = new double[N]; // how each square lies
        public readonly Part Soil, Sprout, Spade, Lump;

        public BedDigging(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 154) : base(land, lands, sites, folk, seed)
        {
            Cool = 50; Soil = NewPart("rs_vk_soil", N, false); Sprout = NewPart("rs_vk_sprout", 3 * N, false); Spade = NewPart("rs_vk_spade", 1, true); Lump = NewPart("rs_vk_clod", 1, false);
            for (int k = 0; k < N; k++) Skew[k] = Rand() * .3 - .15;
        }

        public override bool Ok() => Summer < .5 && EveNow < .5 && !(Wet > .3) && CamDist() < 44;   // vkOk
        protected override double Patience => 70;
        protected override double Beyond(int i, int j, double[] u)
        {
            double dx = CamPX() - i - .5, dz = CamPZ() - j - .5, l = Hyp(dx, dz); if (l == 0) l = 1;
            return Behind(i, j, dx / l, dz / l);
        }
        protected override void Taken(double[] u) { Ry = Aside(); Square = Dug = 0; Age = 0; }
        double[] At(int k, double back = 0) => Pt((k % 3 - 1) * .2, (k / 3 - 1) * .2 - back);

        void Release() { Free(.6, 1); F = null; }
        void Leave() { Release(); St = "left"; Age = 0; }

        public override void Update(double dt, double t)
        {
            Hide(); if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 150 + Rand() * 100 : 15; return; }
            bool gone = land.Bld[C] != 0 || land.Obj[C] != 0 || lands.Hidden(C);
            if (St == "left") { Age += dt; if (Age > STAYS || gone) St = "off"; }
            else if (gone || (St == "go" ? Lost(dt) : Gone || F.State != "idle")) { if (Dug > 0 && !gone) Leave(); else { Release(); St = "off"; } }
            else
            {
                if (St == "go") { if (!Arr) return; Next("step", 1); Sx = F.X; Sz = F.Z; }
                Work(F, dt);
            }
            if (St != "off") Draw();
        }

        void Work(Folk.Person f, double dt)
        {
            U += dt; double tip = .06, tilt = -.27, roll = 0, lean = 0, ahead = 0; bool lump = false, near = NearCam(C);
            if (St == "step") { var p = At(Square, .24); double k = Math.Min(1, U / .5); f.X = Sx + (p[0] - Sx) * k; f.Z = Sz + (p[1] - Sz) * k; if (U >= .5) Next("dig", 1.5); }
            else if (St == "dig")
            {
                double u = Math.Min(1, U / 1.5);
                if (u < .35) { double k = u / .35; tip = .06 - .1 * k; lean = .06 + .08 * k; }
                else if (u < .65) { double k = (u - .35) / .3; tip = -.04 + .14 * k; tilt = -.27 - .35 * k; lean = .14 + .06 * k; lump = true; }
                else if (u < .85) { double k = (u - .65) / .2; tip = .1 - .04 * k; tilt = -.62 + .3 * k; roll = 1.6 * k; ahead = .05 * k; lean = .2 - .08 * k; lump = k < .5; }
                else { double k = (u - .85) / .15; tilt = -.32 + .05 * k; roll = 1.6 * (1 - k); ahead = .05 * (1 - k); lean = .12 * (1 - k); }
                if (u >= .75 && Dug <= Square)
                {
                    Dug = Square + 1; var p = At(Square); Puff(p[0] + TerraMath.Wdx(p[0], p[1]), Gy + .04, p[1] + TerraMath.Wdz(p[0], p[1])); if (near) Beep(150, .12, .012, "triangle", 90);
                }
                if (U >= 1.5) { Square++; if (Square >= N) Next("rest", 1.8); else { Next("step", .5); Sx = f.X; Sz = f.Z; } }
            }
            else
            {
                tip = 0; tilt = -.1; lean = -.06;
                if (U >= 1.8) { if ((ChronOnce == null || ChronOnce("dig1")) && near) Say("Житель вскопал у дома грядку"); Leave(); return; }   // «Житель впервые вскопал у дома грядку»
            }
            f.Rot = Ry; f.RotX = Reduced ? 0 : lean;
            var m = Tool(f, ahead, tip, tilt, roll); Spade.Add(m); if (lump) Lump.Add(M4.Mul(m, M4.T(0, .04, .03)));
        }

        void Draw()                                    // vkDraw
        {
            double grow = St == "left" ? Math.Max(0, Math.Min(1, (Age - 70) / 40)) : 0;
            for (int k = 0; k < Dug; k++)
            {
                var p = At(k); var w = Ground(p); Soil.Add(M4.Mul(M4.T(w[0], w[1] + .002, w[2]), M4.RY(Ry + Skew[k]))); if (grow <= 0) continue;
                for (int e = 0; e < 3; e++) { w = Ground(Pt((k % 3 - 1) * .2 + (e - 1) * .06, (k / 3 - 1) * .2)); Sprout.Add(M4.Yxz(w[0], w[1] + .022, w[2], 0, Ry + e * 1.1 + k, 0, grow)); }
            }
        }
    }
}
