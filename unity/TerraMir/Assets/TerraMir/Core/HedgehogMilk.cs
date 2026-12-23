// A saucer of milk for the hedgehog (step U560), the prototype's updateMlk309 (MLK, mlkStart, mlkOk): on a summer evening (eve .2–.72),
// not in rain or a storm over .2, the camera within 44, a free resident carries a saucer of milk to a patch of grass (LawnScene; also the
// hedgehog's way from (.25, 1.45) to the saucer at (0, .24) must be open), away from other scenes and the bear. States: go → set
// 1 s (put down) → back 1 s (steps back .3) → wait .8 s → come 2.6 s (the hedgehog trots in) → lap 4 s (the milk sinks to .15) → look
// 1.2 s (it lifts its head and sniffs toward the resident) → leave 2.6 s (turns, trots off, fades) → pick 1.1 s (the saucer is taken) →
// home (the resident is free and carries the saucer until there is work to do or 8 s pass). When the bear comes within 4 the hedgehog
// runs off, or the saucer is taken at once. The first lapping near the view goes in the chronicle, with a message. The hedgehog is the
// same as the evening one's. The sounds are not ported. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HedgehogMilk : LawnScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "back", "wait", "come", "lap", "look", "leave", "pick", "home" };
        protected override string Hook => "mlk309";
        public Func<double, double, double, bool> BearNear;      // the bear about and within a distance of a point (null: none)
        public double Lvl = 1, Px, Pz, Ox, Oz;         // the milk; where the hedgehog is, where it turned back
        public readonly Part Saucer, Milk, Hog;

        public HedgehogMilk(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 309) : base(land, lands, sites, folk, seed)
        {
            Cool = 240; Saucer = NewPart("rs_mlk_saucer", 1, true); Milk = NewPart("rs_mlk_milk", 1, false); Hog = NewPart("hedgehog", 1, true);
        }

        public bool Ok() => EveNow > .2 && EveNow < .72 && !(Wet > .2) && CamDist() < 44;   // mlkOk

        static readonly double[] LX = { -.3, 0, .3 }, LZ = { -.5, -.25, 0, .25, .5 };
        protected override bool Fits(Func<double, double, bool> ok)
        {
            if (!Grid(LX, LZ, ok)) return false;
            for (int q = 0; q <= 6; q++) { double k = q / 6.0; if (!ok(.25 * k, .24 + 1.21 * k) || !ok(.25 * k + .12, .24 + 1.21 * k) || !ok(.25 * k - .12, .24 + 1.21 * k)) return false; }
            return true;
        }
        protected override bool Skip(double cx, double cz) => SceneNear != null && SceneNear(cx, cz, 2.5) || BearNear != null && BearNear(cx, cz, 7);
        protected override double Worse(double cx, double cz) => (KidsNear != null ? KidsNear(cx, cz, 2.2) : 0) * 3 + (DogsNear != null ? DogsNear(cx, cz, 3) : 0) * 4;
        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Seek(any)) return false;
            Lvl = 1; return true;
        }

        void End() { if (St != "home") Free(.4, .5); F = null; St = "off"; Cool = 380 + Rand() * 140; Hide(); }
        void Leave() { Ox = Px; Oz = Pz; Next("leave", 2.6); }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; } return; }
            var f = F; double m = Reduced ? .4 : 1;
            if (St == "home")
            {
                Age += dt; if (Gone || f.Rest || f.JobKind != null || f.CarryR != null || f.Load || f.State == "work" || Age > 8) G -= dt * 2;
                if (G <= 0) { End(); return; }
            }
            else if (St == "go") { if (Lost(dt)) { End(); return; } if (Arr) { W = 0; Sx = f.X; Sz = f.Z; Next("set", 1); } }
            else if (Gone || f.State != "idle" || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0) { End(); return; }
            else f.Wait = 99;
            if (BearNear != null && BearNear(X, Z, 4)) { if (St == "come" || St == "lap" || St == "look") Leave(); else if (St == "back" || St == "wait") Next("pick", 1.1); }
            U += dt; bool near = NearCam(C) && CamDist() < 38;
            double e = Math.Min(1, U / Dur), face = Math.Atan2(Fx, Fz), tilt = 0, hk = 0, hx = 0, hz = 0, hyaw = 0, hp = 0, hb = 0, hg = 1; string st = St;
            double[] sp = Spot(0, .24), hs = Spot(.25, 1.45), b = Spot(0, -.3);
            int sau = 2; bool hog = false;             // the saucer: 0 in the hands, 1 put down, 2 on the ground, 3 taken
            double dx = sp[0] - hs[0], dz = sp[1] - hs[1], dl = Hyp(dx, dz); if (dl == 0) dl = 1;
            double tx = sp[0] - dx / dl * .19, tz = sp[1] - dz / dl * .19, yIn = Math.Atan2(dx, dz);
            if (st == "go") sau = 0;
            else if (st == "set")
            {
                double k = SStep(0, .45, e); f.X = Sx + (X - Sx) * k; f.Z = Sz + (Z - Sz) * k; tilt = .42 * SStep(.35, .8, e); sau = 1; hk = SStep(.4, .95, e); if (near && Due(.9 * Dur, dt)) Beep(1900, .06, .012, "triangle", 1650);
                if (e >= 1) Next("back", 1);
            }
            else if (st == "back") { double k = SStep(.15, 1, e); f.X = X + (b[0] - X) * k; f.Z = Z + (b[1] - Z) * k; if (e >= 1) Next("wait", .8); }
            else if (st == "wait") { if (e >= 1) Next("come", 2.6); }
            else if (st == "come")
            {
                hog = true; double k = SStep(0, 1, e); hx = hs[0] + (tx - hs[0]) * k; hz = hs[1] + (tz - hs[1]) * k; hyaw = yIn; hb = e < .95 ? Math.Abs(Math.Sin(t * 14)) * .012 : 0;
                hg = SStep(0, .15, e); hp = .08 * SStep(.85, 1, e); if (e >= 1) Next("lap", 4);
            }
            else if (st == "lap")
            {
                hog = true; hx = tx; hz = tz; hyaw = yIn; double v = U * 3.2, w = v - Math.Floor(v); hp = .08 + (.26 + .07 * Math.Sin(w * Math.PI * 2) * (1 - SStep(.9, 1, e))) * SStep(0, .1, e); Lvl = 1 - .85 * e; if (near && (U < dt + 1e-9 || Math.Floor(v) != Math.Floor((U - dt) * 3.2))) Beep(2600, .03, .007, "sine", 2100);
                if (!Said && e > .2 && NearCam(C)) { Said = true; Tell("mlk1", "Ёжик прибежал полакать молока из блюдца"); }   // «Житель впервые поставил ёжику блюдце с молоком»
                if (e >= 1) Next("look", 1.2);
            }
            else if (st == "look")
            {
                hog = true; Lvl = .15; hx = tx; hz = tz; hyaw = Turn(yIn, Math.Atan2(f.X - tx, f.Z - tz), .7 * SStep(0, .35, e) * (1 - SStep(.75, 1, e)));
                hp = .34 * (1 - SStep(0, .25, e)) - .12 * SStep(.25, .4, e) * (1 - SStep(.6, .8, e)); hb = e > .35 && e < .65 ? Math.Max(0, Math.Sin((e - .35) / .3 * Math.PI * 5)) * .006 : 0;
                if (near && Due(.4 * Dur, dt)) Hiss(3200, 2200, .16, .02);
                if (e >= 1) Leave();
            }
            else if (st == "leave")
            {
                hog = true; Lvl = .15; double k = SStep(.25, 1, e); hyaw = yIn + Math.PI * SStep(0, .3, e); hx = Ox + (hs[0] - Ox) * k; hz = Oz + (hs[1] - Oz) * k;
                hb = e > .25 && e < .98 ? Math.Abs(Math.Sin(t * 14)) * .012 : 0; hg = 1 - SStep(.75, 1, e); if (e >= 1) Next("pick", 1.1);
            }
            else if (st == "pick")
            {
                Lvl = .15; double k = SStep(0, .4, e); f.X = b[0] + (X - b[0]) * k; f.Z = b[1] + (Z - b[1]) * k;
                tilt = .42 * SStep(.35, .65, e) * (1 - SStep(.85, 1, e)); sau = 3; hk = SStep(.5, .85, e);
            }
            if (st == "home") sau = 0;
            if (f != null && st != "go" && st != "home") Lean(f, face, tilt * m, dt);
            if (st == "pick" && e >= 1) { Free(.4, .5); St = "home"; Age = 0; G = 1; }
            Hide(); if (f == null) return;

            double yaw = f.Rot; double[] p = At(Body(f, st == "go" || St == "home"), 0, .2, .13), o = Ground(sp);
            if (sau == 2) { p = o; yaw = face; }
            else if (sau != 0) { double k = sau == 1 ? hk : 1 - hk; p = Lerp(p, o, k); p[1] += .04 * Math.Sin(Math.PI * k); yaw = Turn(yaw, face, k); }
            var M = M4.Yxz(p[0], p[1], p[2], 0, yaw, 0, Math.Max(.001, St == "home" ? G : 1)); Saucer.Add(M);
            if (Lvl > .2) Milk.Add(M4.Mul(M, M4.T(0, .0075 + .0062 * Lvl, 0), M4.S(.7 + .3 * Lvl, 1, .7 + .3 * Lvl)));
            if (hog) { var q = Ground(new[] { hx, hz }); Hog.Add(M4.Yxz(q[0], q[1] + hb, q[2], hp, hyaw, 0, 1.4 * Math.Max(.01, hg))); Px = hx; Pz = hz; }
        }
    }
}
