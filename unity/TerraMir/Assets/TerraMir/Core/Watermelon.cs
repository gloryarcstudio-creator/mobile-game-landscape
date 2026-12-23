// Eating a watermelon on the grass (step U559), the prototype's updateArb308 (ARB, arbStart, arbOk): from the second half of the summer,
// before dusk (eve under .7), not in rain or a storm over .2, the camera within 44, a free resident carries a striped watermelon to an
// open cell within 12 of the view and on screen. The frame faces F, the way to the camera turned a radian either way, local x R =
// (Fz, −Fx); points x −.3…+.3, z −.25…+.55 must be open level grass. Scored like the scythe; no other scene within 2. States: go (the
// melon in the arms) → set 1 s (put down at z .24) → knock 1.5 s (two knocks) → cut 1.4 s (lengthwise) → open .6 s (the halves roll open)
// → slice 1.2 s (a slice off one half) → lift .8 s → eat 3.6 s (three bites, two seeds spat after each) → drop .8 s (the rind by the
// halves) → home (the resident is free; the pieces lie 9 s, then shrink). A half rolls about x by its own radius, so it stays on the
// ground. The first bite near the view goes in the chronicle, with a message. The sounds are not ported. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Watermelon : LawnScene
    {
        const double A = .062, B = .048, SL = .018, XC = .55 * .062, ZA = .048 * Math.PI / 2, RB = B * .88;   // ARB_A, ARB_B, ARB_SL, ARB_XC, ARB_ZA
        const int NS = 16;                             // arbSeed
        public static readonly string[] STATES = { "off", "go", "set", "knock", "cut", "open", "slice", "lift", "eat", "drop", "home" };
        protected override string Hook => "arb308";
        public int Kn, Bt = -1;                        // the sounds made so far; the bites and spits
        public readonly Part Halves, Slice, Knife, Seeds;
        sealed class Seed { public double X, Y, Z, Gy, Vx, Vy, Vz, T, R; }
        readonly List<Seed> seeds = new List<Seed>();
        public int Spat => seeds.Count;

        public Watermelon(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 308) : base(land, lands, sites, folk, seed)
        {
            Cool = 220;
            Halves = NewPart("rs_arb_half", 2, true); Slice = NewPart("rs_arb_slice", 1, true); Knife = NewPart("rs_arb_knife", 1, true); Seeds = NewPart("rs_arb_seed", NS, false);
        }

        public bool Ok() => Summer > .4 && EveNow < .7 && !(Wet > .2) && CamDist() < 44;   // arbOk

        static readonly double[] LX = { -.3, 0, .3 }, LZ = { -.25, 0, .2, .4, .55 };
        protected override bool Fits(Func<double, double, bool> ok) => Grid(LX, LZ, ok);
        protected override bool Skip(double cx, double cz) => SceneNear != null && SceneNear(cx, cz, 2);
        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Seek(any)) return false;
            Kn = 0; Bt = -1; seeds.Clear(); return true;
        }

        void Clear() { Halves.N = Slice.N = Knife.N = 0; }
        void End() { if (St != "home") Free(.4, .5); F = null; St = "off"; Cool = 360 + Rand() * 140; Clear(); }

        // arbSpit: two seeds fly out in front of the mouth
        void Spit(Folk.Person f)
        {
            if (Reduced || f == null) return;
            double ry = f.Rot, bx = f.X + Math.Sin(ry) * .1, bz = f.Z + Math.Cos(ry) * .1, gy = land.StandY(f.X, f.Z);
            for (int q = 0; q < 2 && seeds.Count < NS; q++)
            {
                double a = ry + (Rand() - .5) * .7, v = .45 + Rand() * .3; var p = new Seed { X = bx + TerraMath.Wdx(bx, bz), Y = gy + .32, Z = bz + TerraMath.Wdz(bx, bz), Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v, Gy = gy + .003 };
                p.Vy = .3 + Rand() * .25; p.R = Rand() * 6; seeds.Add(p);
            }
        }

        // arbPose: at p, turned yaw, rolled about its own z, its height scaled by sy
        static double[] Pose(double[] p, double yaw, double roll, double sy, double g) => M4.Mul(M4.T(p[0], p[1], p[2]), M4.RY(yaw), M4.RZ(roll), M4.S(g, g * sy, g));
        static double Peak(double e, double at, double w) => Math.Max(0, 1 - Math.Abs(e - at) / w);
        static readonly double[] BITES = { .15, .45, .75 };

        public override void Update(double dt, double t)
        {
            for (int q = seeds.Count - 1; q >= 0; q--)
            {
                var p = seeds[q]; p.T += dt;
                if (p.Y > p.Gy) { p.Vy += -3.2 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt; if (p.Y < p.Gy) p.Y = p.Gy; }
                if (p.T > 3.5) seeds.RemoveAt(q);
            }
            Seeds.N = 0; foreach (var p in seeds) Seeds.Add(M4.Xyz(p.X, p.Y, p.Z, 0, p.R, 0));
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; } return; }
            var f = F; double m = Reduced ? .4 : 1; bool near = NearCam(C) && CamDist() < 38;
            if (St == "home") { Age += dt; if (Age > 9 || land.Bld[C] != 0 || land.Obj[C] != 0 || lands.Hidden(C)) G -= dt * .9; if (G <= 0) { End(); return; } }
            else if (St == "go") { if (Lost(dt)) { End(); return; } if (Arr) { W = 0; Sx = f.X; Sz = f.Z; Next("set", 1); } }
            else if (Gone || f.State != "idle" || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0) { End(); return; }
            else f.Wait = 99;
            U += dt;
            double e = Math.Min(1, U / Dur), face = Math.Atan2(Fx, Fz), tilt = 0, op = 0, sh = 1, slk = 0, sy = 1, hk = 0, jig = 0, bump = 0, ky = 0, kz = 0; string st = St;
            int mel = 2, sl = 0, kn = -1;              // the melon: 0 in the arms, 1 on the way down, 2 on the ground; the slice; the knife: 0 lengthwise, 1 across a half
            if (st == "go") mel = 0;
            else if (st == "set")
            {
                double k = SStep(0, .45, e); f.X = Sx + (X - Sx) * k; f.Z = Sz + (Z - Sz) * k; tilt = .42 * SStep(.35, .8, e); mel = 1; hk = SStep(.4, .95, e);
                if (e >= 1) Next("knock", 1.5);
            }
            else if (st == "knock")
            {
                f.X = X; f.Z = Z; jig = Peak(e, .3, .07) + Peak(e, .6, .07); tilt = .42 + .05 * jig;
                if (Kn < 1 && e >= .3) { Kn = 1; if (near) Beep(150, .1, .06, "sine", 100); } if (Kn < 2 && e >= .6) { Kn = 2; if (near) Beep(150, .1, .06, "sine", 100); }
                if (e >= 1) Next("cut", 1.4);
            }
            else if (st == "cut")
            {
                tilt = .45; kn = 0; ky = .125 - .105 * SStep(.15, .85, e); kz = .014 * Math.Sin(e * Math.PI * 6) * (e > .15 && e < .85 ? 1 : 0); if (Kn < 3 && e > .2) { Kn = 3; if (near) Hiss(900, 420, .7, .035, 1.4); }
                if (e >= 1) Next("open", .6);
            }
            else if (st == "open")
            {
                tilt = .45 - .08 * e; op = SStep(0, 1, e); if (e < .35) { kn = 0; ky = .02 + .3 * e; } if (Kn < 4) { Kn = 4; if (near) Beep(240, .08, .025, "triangle", 150); }
                if (e >= 1) Next("slice", 1.2);
            }
            else if (st == "slice")
            {
                tilt = .42; op = 1; if (e < .85) { kn = 1; ky = B + .03 - (B + .018) * SStep(.1, .7, e); kz = .01 * Math.Sin(e * Math.PI * 5) * (e > .1 && e < .7 ? 1 : 0); }
                sl = 1; slk = SStep(.7, 1, e); sh = 1 - .3 * SStep(.7, 1, e); if (Kn < 5 && e > .15) { Kn = 5; if (near) Hiss(1100, 600, .45, .03, 1.6); }
                if (e >= 1) Next("lift", .8);
            }
            else if (st == "lift") { tilt = .42 * (1 - SStep(.3, 1, e)); op = 1; sh = .7; sl = 2; slk = 1; hk = SStep(.1, .8, e); if (e >= 1) { Next("eat", 3.6); Bt = -1; } }
            else if (st == "eat")
            {
                op = 1; sh = .7; sl = 3;
                foreach (double b in BITES) { sy -= .18 * SStep(b - .01, b + .04, e); bump = Math.Max(bump, Peak(e, b, .06)); }
                tilt = .08 * bump;
                for (int q = 0; q < 3; q++) { if (Bt < q * 2 && e >= BITES[q]) { Bt = q * 2; if (near) Hiss(2400, 1500, .2, .035, 2.2); } if (Bt < q * 2 + 1 && e >= BITES[q] + .13) { Bt = q * 2 + 1; Spit(f); if (near) Beep(700, .05, .012, "sine", 1300); } }
                if (!Said && e > .2 && NearCam(C)) { Said = true; Tell("arb1", "Житель постучал по арбузу, разрезал его и ест ломоть: спелый!"); }   // «Житель впервые разрезал арбуз и ел его на лужайке»
                if (e >= 1) Next("drop", .8);
            }
            else if (st == "drop") { op = 1; sh = .7; sl = 4; sy = .46; tilt = .42 * SStep(0, .45, e) * (1 - SStep(.7, 1, e)); hk = SStep(.15, .65, e); }
            if (st == "home") { op = 1; sh = .7; sl = 5; sy = .46; }
            if (f != null && st != "go" && st != "home") Lean(f, face, tilt * m, dt);
            if (st == "drop" && e >= 1) { Free(.4, .5); F = null; St = "home"; Age = 0; G = 1; }
            Clear(); if (st == "go" && f == null) return;

            // the melon's frame on the ground, the resident's frame
            double g = Math.Max(.001, st == "home" ? G : 1), ry = face; double[] o = Ground(Spot(0, .24)), hf = null, fr = M4.Yxz(o[0], o[1], o[2], 0, face, 0, g);
            if (f != null && st != "home") { ry = f.Rot; hf = Body(f, st == "go"); }
            if (op <= 0)
            {
                double[] M;
                if (mel == 2) M = M4.Mul(fr, M4.T(0, B, 0), M4.S(1 + .03 * jig, 1 - .03 * jig, 1 + .03 * jig));
                else
                {
                    var p = At(hf, 0, .19, .12);
                    if (mel == 1) { p = Lerp(p, At(fr, 0, B, 0), hk); p[1] += .04 * Math.Sin(Math.PI * hk); M = Pose(p, Turn(ry, face, hk), 0, 1, 1); } else M = Pose(p, ry, 0, 1, 1);
                }
                Halves.Add(M); Halves.Add(M4.Mul(M, M4.RX(Math.PI)));
            }
            else
            {
                double z = op * ZA;
                Halves.Add(M4.Mul(fr, M4.T(0, B, z), M4.RX(op * Math.PI / 2), M4.T(-A * (1 - sh), 0, 0), M4.S(sh, 1, 1))); Halves.Add(M4.Mul(fr, M4.T(0, B, -z), M4.RX(Math.PI - op * Math.PI / 2)));
            }
            if (kn == 0) Knife.Add(M4.Mul(fr, M4.T(-.04 + kz, ky, 0), M4.RY(Math.PI / 2))); else if (kn == 1) Knife.Add(M4.Mul(fr, M4.T(XC - SL * .5 - .004, ky, ZA - .035 + kz)));
            // the slice: on the half and sliding off it, lifted to the mouth, eaten, put down as a rind
            if (sl == 0) return;
            double side = ry + Math.PI / 2; double[] cut = At(fr, XC + .03 * slk, B - .006 * slk, ZA), rind = At(fr, -.17, RB * .46 + .002, .01), mouth = hf != null ? At(hf, 0, .31, .1 - .025 * bump) : rind;
            if (sl == 1) Slice.Add(Pose(cut, face, -.25 * slk, 1, g));
            else if (sl == 2) { var p = Lerp(cut, mouth, hk); p[1] += .05 * Math.Sin(Math.PI * hk); Slice.Add(Pose(p, Turn(face, side, hk), -.25 * (1 - hk), 1, g)); }
            else if (sl == 3) Slice.Add(Pose(mouth, side, 0, sy, g));
            else if (sl == 4) { var p = Lerp(mouth, rind, hk); p[1] += .04 * Math.Sin(Math.PI * hk); Slice.Add(Pose(p, Turn(side, face, hk), 0, sy, g)); }
            else Slice.Add(Pose(rind, face, 0, sy, g));
        }
    }
}
