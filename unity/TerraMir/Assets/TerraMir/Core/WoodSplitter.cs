// Splitting wood by a house (step U656), the prototype's updateSplit215 (KD, kdStart, kdWork, kdDraw): by day (eve under .5), not in rain or a storm over
// .2, the camera within 44 (on the page in autumn and winter, which this game does not have), on a cell round a house (HouseScene). The frame: the block
// at 0, the resident at x −.34 facing it, seen from the side, four logs piled behind. go → set 1 s (the block, the logs and the axe appear) → for each
// log: fetch 1.3 s (turns to the pile, bends, puts the log on the block) → raise .6 s (the axe over the head) → strike .16 s (a thunk, chips, the halves
// fly to both sides) → rest .7 s (the axe back against the block) → … → stack 3.5 s (the halves tossed onto a stack one by one) → done 1.2 s → left: the
// resident is free, the stack stays 200 s or until the view is over 25 away, then shrinks in .8 s → off. The first split near the view goes in the
// chronicle, with a message. On the page the place may be before the house's door, here not. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class WoodSplitter : HouseScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "fetch", "raise", "strike", "rest", "stack", "done", "left" };
        static readonly double[][] PILE = { new[] { -.315, .123, .27 }, new[] { -.18, .045, .29 }, new[] { -.27, .045, .27 }, new[] { -.36, .045, .27 } };   // KD_PILE
        static readonly double[] STUCK = { -.16, .3, -.09 }, AHEAD = { -.27, .24, 0 }, OVER = { -.29, .33, 0 };   // the hands: the axe against the block, on the log, over the head
        const double ON = .1275; const int CHIP = 0xd9b98a;   // a log's middle on the block
        protected override string Hook => "split215";
        public sealed class Half { public string St = "none"; public double T, Dur = 1, Fx, Fy, Fz, Ft, Ex, Ey, Ez, Et, Yaw; }   // from, to; t: how it is tilted
        public readonly Half[] Halves = new Half[8];
        public int Log, Splits, Stacked;               // KD.k: the log it is at
        public double Ap, Face = Math.PI / 2;          // KD.ap: the props' size while they appear; KD.fa: where the resident looks
        public Action<double, double, double, double, double, double, double, double, int> Chip;   // a bit of wood: x, y, z, its speed, life, size and colour (Core/Clods)
        public readonly Part Block, Logs, Split, Axe;

        public WoodSplitter(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 215) : base(land, lands, sites, folk, seed)
        {
            Cool = 60; for (int k = 0; k < 8; k++) Halves[k] = new Half();
            Block = NewPart("rs_kd_block", 1, true); Logs = NewPart("rs_kd_log", 4, true); Split = NewPart("rs_kd_half", 8, true); Axe = NewPart("rs_kd_axe", 1, true);
        }

        public override bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 44;   // kdOk
        static readonly double[][] PROPS = { new[] { -.38, 0 }, new[] { .4, 0 }, new[] { 0, .3 }, new[] { 0, -.3 }, new[] { -.3, .27 }, new[] { .35, .15 } };
        protected override double[][] Props => PROPS;
        protected override double Pause => 200;
        protected override void Taken(Site s) { Log = Splits = Stacked = 0; Ap = 0; Face = Math.PI / 2; foreach (var h in Halves) h.St = "none"; }

        protected override void End()                  // kdFinish: what has been split stays
        {
            Release(); Cool = Pause + Rand() * 120; Age = 0; G = 1;
            if (Splits > 0) Next("left", 1); else St = "off";
        }

        public override void Update(double dt, double t)
        {
            if (St == "left")
            {
                Age += dt; if (Age > 200 || lands.Hidden(C) || land.Obj[C] != 0 || land.Bld[C] != 0 || Hyp(X - CamX(), Z - CamZ()) > 25) G -= dt / .8;
                if (G <= 0) { G = 0; St = "off"; }
            }
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start(false)) Cool = 200; } }
            else if (St == "go") { if (Lost(dt)) End(); else if (Arr) { Next("set", 1); Sx = F.X; Sz = F.Z; } }
            else if (St != "left") { if (Gone || F.State != "idle" || land.Obj[C] != 0 || land.Bld[C] != 0) End(); else Work(F, dt); }
            Draw(dt);
        }

        bool Near => NearCam(C) && CamDist() < 38;

        void Cleave()                                  // kdSplit
        {
            int k = Log; Splits++; Log++;
            for (int s = 0; s < 2; s++)
            {
                var h = Halves[2 * k + s]; int sg = s == 1 ? -1 : 1; h.St = "fly"; h.T = 0; h.Dur = .4; h.Fx = 0; h.Fy = ON; h.Fz = 0; h.Ft = 0;
                h.Ex = -.12 + .1 * k; h.Ey = .045; h.Ez = sg * (.16 + .02 * (k % 2)); h.Et = sg * Math.PI / 2; h.Yaw = -sg * Math.PI / 2;
            }
            bool near = Near; if (near) { Beep(130 + Rand() * 25, .07, .02, "square", 80); Beep(720 + Rand() * 80, .04, .007, "triangle", 340); }
            if (!Reduced)
            {
                double x = X + TerraMath.Wdx(X, Z), z = Z + TerraMath.Wdz(X, Z);
                for (int q = 0; q < 4; q++)
                {
                    double a = Rand() * 6.28, sp = .12 + Rand() * .18, up = .25 + Rand() * .3, life = .5 + Rand() * .3, size = .08 + Rand() * .06;
                    Chip?.Invoke(x, Gy + .16, z, Math.Cos(a) * sp, up, Math.Sin(a) * sp, life, size, CHIP);
                }
            }
            if (!Said && near) { Said = true; Tell("split1", "Житель колет дрова колуном"); }   // «Житель впервые колол дрова у дома»
        }

        void Toss(int s)                               // kdToss: onto the stack
        {
            var h = Halves[s]; if (h.St == "none") return;
            h.St = "toss"; h.T = 0; h.Dur = .38; h.Fx = h.Ex; h.Fy = h.Ey; h.Fz = h.Ez; h.Ft = h.Et; h.Ex = .3 + s % 2 * .095; h.Ey = .045 + s / 2 * .045; h.Ez = 0;
        }

        void Work(Folk.Person f, double dt)            // kdWork
        {
            f.Wait = 99; U += dt; double e = Math.Min(1, U / Dur), look = Math.PI / 2, bend = 0; var at = Pt(-.34, 0);
            if (St == "set") { double k = e * e * (3 - 2 * e); f.X = Sx + (at[0] - Sx) * k; f.Z = Sz + (at[1] - Sz) * k; Ap = k; bend = .2 * Math.Sin(e * Math.PI); if (e >= 1) Next("fetch", 1.3); }
            else
            {
                f.X += (at[0] - f.X) * Math.Min(1, dt * 8); f.Z += (at[1] - f.Z) * Math.Min(1, dt * 8);
                if (St == "fetch")
                {
                    var S = PILE[Log]; double pile = Math.Atan2(S[0] + .34, S[2]);
                    if (e < .25) { double q = SStep(0, .25, e); look = Math.PI / 2 + (pile - Math.PI / 2) * q; bend = .35 * q; }
                    else if (e < .5) { look = pile; bend = .35 - .2 * SStep(.25, .5, e); }
                    else if (e < .85) { look = pile + (Math.PI / 2 - pile) * SStep(.5, .85, e); bend = .15; }
                    else bend = .15 + .1 * SStep(.85, 1, e);
                    if (e >= 1) Next("raise", .6);
                }
                else if (St == "raise") { bend = .25 - .37 * SStep(.2, 1, e); if (e >= 1) Next("strike", .16); }
                else if (St == "strike") { bend = -.12 + .36 * e * e; if (e >= 1) { Cleave(); Next("rest", .7); } }
                else if (St == "rest") { bend = .24 - .14 * SStep(.2, .7, e); if (e >= 1) { if (Log < 4) Next("fetch", 1.3); else Next("stack", 3.5); } }
                else if (St == "stack") { double q = U / .4; bend = .3 * Math.Abs(Math.Sin(q * Math.PI)); while (Stacked < Math.Min(8, (int)Math.Floor(q) + 1)) Toss(Stacked++); if (e >= 1) Next("done", 1.2); }
                else if (St == "done") { var r = Pt(-.46, -.1); f.X += (r[0] - f.X) * Math.Min(1, dt * 3); f.Z += (r[1] - f.Z) * Math.Min(1, dt * 3); if (e >= 1) { End(); return; } }
            }
            Face = look; f.Rot = Ry + look; f.RotX += ((Reduced ? bend * .5 : bend) - f.RotX) * Math.Min(1, dt * 10);
        }

        // a prop at a point of the frame, laid over and turned (kdMat)
        double[] Lay(double lx, double ly, double lz, double tilt, double yaw, double g)
        {
            var w = Pt(lx, lz); return M4.Mul(M4.T(w[0] + TerraMath.Wdx(w[0], w[1]), Gy + ly * g, w[1] + TerraMath.Wdz(w[0], w[1])), M4.RY(Ry), M4.RX(tilt), M4.RY(yaw), M4.S(g, g, g));
        }

        void Draw(double dt)                           // kdDraw
        {
            Hide(); if (St == "off" || St == "go") return;
            double g = Math.Max(.01, St == "left" ? G : St == "set" ? Ap : 1), e = Math.Min(1, U / Dur); Block.Add(Lay(0, 0, 0, 0, 0, g));
            for (int j = Log; j < 4; j++)
            {
                double x = PILE[j][0], y = PILE[j][1], z = PILE[j][2], tilt = Math.PI / 2; bool now = j == Log;
                if (now && St == "fetch")
                {
                    double hx = -.34 + Math.Sin(Face) * .12, hz = Math.Cos(Face) * .12;   // the hands
                    if (e >= .25 && e < .5) { double q = SStep(.25, .5, e); x += (hx - x) * q; y += (.19 - y) * q + .06 * Math.Sin(Math.PI * q); z += (hz - z) * q; tilt *= 1 - q; }
                    else if (e >= .5 && e < .85) { x = hx; y = .19; z = hz; tilt = 0; }
                    else if (e >= .85) { double q = SStep(.85, 1, e); x = -.22 + .22 * q; y = .19 + (ON - .19) * q + .05 * Math.Sin(Math.PI * q); z = 0; tilt = 0; }
                }
                else if (now && (St == "raise" || St == "strike")) { x = 0; y = ON; z = 0; tilt = 0; }
                Logs.Add(Lay(x, y, z, tilt, 0, g));
            }
            foreach (var h in Halves)
            {
                if (h.St == "none") continue; double x = h.Ex, y = h.Ey, z = h.Ez, tilt = h.Et;
                if (h.St == "fly" || h.St == "toss")
                {
                    h.T += dt; double q = Math.Min(1, h.T / h.Dur); x = h.Fx + (h.Ex - h.Fx) * q; z = h.Fz + (h.Ez - h.Fz) * q;
                    y = h.Fy + (h.Ey - h.Fy) * q + (h.St == "fly" ? .07 : .12) * Math.Sin(Math.PI * q); tilt = h.Ft + (h.Et - h.Ft) * Math.Min(1, q * 1.4);
                    if (q >= 1) { if (h.St == "toss" && Near) Beep(470 + Rand() * 90, .035, .008, "square", 360); h.St = h.St == "fly" ? "ground" : "stack"; }
                }
                Split.Add(Lay(x, y, z, tilt, h.Yaw, g));
            }
            var H = STUCK; double phi = 2.79;          // the axe: where the hands are, its angle from the vertical
            if (St == "raise") { if (e < .33) { double q = SStep(0, .33, e); H = Lerp(STUCK, AHEAD, q); phi = 2.79 + (1.72 - 2.79) * q; } else { double q = SStep(.33, 1, e); H = Lerp(AHEAD, OVER, q); phi = 1.72 + (.45 - 1.72) * q; } }
            else if (St == "strike") { double q = e * e; H = Lerp(OVER, AHEAD, q); phi = .45 + (1.72 - .45) * q; }
            else if (St == "rest") { if (e < .5) { H = AHEAD; phi = 1.72 + .26 * SStep(0, .12, e); } else { double q = SStep(.5, 1, e); H = Lerp(AHEAD, STUCK, q); phi = 1.98 + (2.79 - 1.98) * q; } }
            var w = Pt(H[0], H[2]); Axe.Add(M4.Yxz(w[0] + TerraMath.Wdx(w[0], w[1]), Gy + H[1] * g, w[1] + TerraMath.Wdz(w[0], w[1]), phi - Math.PI / 2, Ry + Math.PI / 2, 0, g));
        }
    }
}
