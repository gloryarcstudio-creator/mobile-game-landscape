// Washing a window (step U650), the prototype's updateWindow190 (WN, wnStart): by day (eve under .35), not in rain over .2, the camera within 40, at
// the front window of a house (FrontScene) left of its door. On the page it is a spring cleaning; the summer lasts all the year here, so it comes in
// the summer. The resident brings a bucket and stands .2 to the side of the glass → step 1 s → dip 1.2 s (the rag into the bucket) → climb .5 s (the
// hand goes up) → soap 3.2 s (nine spots of foam where the rag scrubs) → wipe 3 s (three strokes from the top, each clears its strip of dust and foam
// behind the rag) → shine 1.8 s (a flash, two glints) → back .9 s; the window twinkles for 25 s more. The stool and the crouch are for windows the
// Terra Mir houses do not have. Fog is not looked at. The first time goes in the chronicle; the message again after four minutes. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WindowWasher : FrontScene
    {
        public static readonly string[] STATES = { "off", "go", "step", "dip", "climb", "soap", "wipe", "shine", "back" };
        const int SPOTS = 9; const double HW = .085, HH = .085, STANDS = .17;
        protected override string Hook => "window190";
        protected override double Reach => 10;
        protected override double Off => STANDS;
        protected override bool Wary => true;

        public readonly Part Bucket, Rag, Foam, Dirt, Flash, Glint, Sleeve;
        public double E, After, Nt, Tw = 9, Twx, Twy, Sq, Gx, Gz, Fx, Fz; double gyw, bx, bz, sx, sz, told = double.NaN; int side = -1; double[] sleeve = { 1, 1, 1 };
        sealed class Spot { public double U, V, S; public int R; }
        readonly List<Spot> foam = new List<Spot>();

        public WindowWasher(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 190) : base(land, lands, sites, folk, seed)
        {
            Cool = 60; Bucket = NewPart("rs_wn_bkt", 1, true); Rag = NewPart("rs_wn_rag", 1, false); Foam = NewPart("rs_wn_foam", SPOTS, false, 0xffffff, .93); Dirt = NewPart("rs_wn_pane", 3, false, 0x8e8670, .58);
            Flash = NewPart("rs_wn_pane", 1, false, 0xffffff, .6); Glint = NewPart("rs_wn_glint", 2, false, 0xfff4c8, .95); Sleeve = NewTinted("rs_hf_arm", 1, false);
        }

        protected override double[] Aim(Dim d) => new[] { -d.W * .29, d.Y + .48, d.Z + .045 };   // WN_W
        protected override double Under(Dim d) => -d.W * .29 + Side() * .2;
        int Side() => ToCam()[0] >= 0 ? -1 : 1;        // away from the camera, so that the body does not hide the glass
        public bool Ok() => EveNow < .35 && !(Wet > .2) && CamDist() < 40;

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            foreach (var H in Fronts())
            {
                var a = Aim(H.D); double x = H.M[0] + a[0], z = H.M[2] + a[2]; int sd = Side(); var s = Solve(x + sd * .2, z + STANDS); var near = Near(s[0], s[1], H.Fc); if (near.Count == 0) return false;
                foreach (var f in near)
                {
                    var way = WayTo(f, H.Fc); if (way == null || way.Count == 0) continue;
                    B = H.B; M = H.M; Fc = H.Fc; side = sd; Gx = x; gyw = H.M[1] + a[1]; Gz = z; sx = s[0]; sz = s[1]; bx = sx + sd * .18; bz = sz + .03; E = 0; After = 0; Tw = 9; foam.Clear();
                    for (int k = 0; k < SPOTS; k++) { int r = k / 3, c = k % 3; var q = new Spot { R = r }; q.U = ((c - 1) * .62 + (Rand() - .5) * .25) * HW; q.V = ((1 - r) * .62 + (Rand() - .5) * .2) * HH; q.S = .75 + Rand() * .5; foam.Add(q); }
                    sleeve = Evening.Lin(f.Col); X = Fc % land.W + .5; Z = Fc / land.W + .5; Call(f, way, Fc); return true;
                }
            }
            return false;
        }

        // wnAt: a flat thing on the glass
        double[] Pane(double x, double y, double z, double w, double h, double r) => M4.Mul(M4.T(x, y, z), M4.RZ(r), M4.S(w, h, 1));
        double[] Stood(double x, double z) { var g = Ground(new[] { x, z }); return M4.Mul(M4.T(g[0], g[1], g[2]), M4.RY(Math.PI)); }
        void Glints(params double[][] L)
        {
            Glint.N = 0;
            foreach (var q in L) { if (q[2] <= 0 || q[2] >= 1) continue; double k = .25 + Math.Sin(Math.PI * q[2]) * .95; Glint.Add(Pane(Gx + q[0], gyw + q[1], Gz + .022, k, k, q[2] * 1.6)); }
        }

        public override void Update(double dt, double t)
        {
            if (St == "off")
            {
                Hide();
                if (After > 0 && Fc >= 0)
                {
                    After -= dt; if ((Nt -= dt) <= 0) { Nt = 2.4 + Rand() * 3; Tw = 0; Twx = (Rand() - .5) * 1.2 * HW; Twy = (Rand() - .5) * 1.2 * HH; if (NearCam(Fc)) Beep(3300 + Rand() * 500, .18, .004, "sine", 3900); }
                    if (Tw < 1) { Tw += dt / .7; Glints(new[] { Twx, Twy, Tw }); }
                }
                if ((Cool -= dt) <= 0) Cool = Start(false) ? 160 + Rand() * 100 : 20;
                return;
            }
            if (Gone || NoHouse || St == "go" && ((W += dt) > Patience || !Arr && F.Next != Hook) || St != "go" && F.State != "idle") { Finish(); Cool = 40; return; }
            Begin(); var f = F; bool near = NearCam(Fc);
            void Carry() { Bucket.N = 0; Bucket.Add(Held(.12, .02, .03)); }
            void Place() { Bucket.N = 0; Bucket.Add(Stood(bx, bz)); }
            if (St == "go") { if (!Arr) { Carry(); return; } St = "step"; E = 0; Fx = f.X; Fz = f.Z; }
            double e = E += dt; double[] rag = null; f.Wait = 99;
            if (St == "step")
            {
                double u = Math.Min(1, e / 1), k = Ease(u); f.X = Fx + (sx - Fx) * k; f.Z = Fz + (sz - Fz) * k; f.Rot = u < .7 ? Math.Atan2(sx - Fx, sz - Fz) : Math.PI; f.RotX = 0; Carry(); if (u >= 1) { St = "dip"; E = 0; }
            }
            else if (St == "dip")
            {
                f.Rot = Math.PI; f.RotX = Reduced ? .2 : .32 * Math.Sin(Math.PI * Math.Min(1, e / 1.2)); Place(); var g = Ground(new[] { bx, bz }); rag = new[] { g[0], g[1] + .075 + .03 * Math.Cos(Math.PI * Math.Min(1, e / 1.2) * 2), g[2] };
                if (near && e >= .5 && e - dt < .5) { Beep(640, .14, .008, "triangle", 260); Beep(900, .08, .004, "sine", 500, .06); }
                if (e >= 1.2) { St = "climb"; E = 0; }
            }
            else if (St == "climb")
            {
                double u = Math.Min(1, e / .5); f.Rot = Math.PI; f.RotX = 0; Place(); rag = new[] { Gx, gyw - HH * .6 * (1 - u), Gz + .018 }; if (u >= 1) { St = "soap"; E = 0; Sq = 0; }
            }
            else if (St == "soap")
            {
                const double T = 3.2; int k = Math.Min(SPOTS - 1, (int)Math.Floor(e / T * SPOTS)); Spot q = foam[k], next = foam[Math.Min(SPOTS - 1, k + 1)]; double ph = e / T * SPOTS - k, mv = ph > .75 ? (ph - .75) / .25 : 0, a = e * 13;
                f.Rot = Math.PI; f.RotX = Reduced ? 0 : .04 * Math.Sin(e * 9); Place(); rag = new[] { Gx + (q.U + (next.U - q.U) * mv) + Math.Cos(a) * .028, gyw + (q.V + (next.V - q.V) * mv) + Math.Sin(a) * .022, Gz + .018 };
                if (near && (Sq -= dt) <= 0) { Sq = .38; Beep(330 + Rand() * 60, .07, .005, "triangle", 230); }
                Foam.N = 0; for (int j = 0; j < SPOTS; j++) { double on = e / T * SPOTS - j; if (on <= 0) continue; double s = foam[j].S * Math.Min(1, on / .35); Foam.Add(Pane(Gx + foam[j].U, gyw + foam[j].V, Gz + .01, s, s * .85, j)); }
                if (e >= T) { St = "wipe"; E = 0; Sq = 0; }
            }
            else if (St == "wipe")
            {
                int r = Math.Min(2, (int)Math.Floor(e)); bool right = r % 2 == 0; double x = Stroke(e, r, right); f.Rot = Math.PI; f.RotX = 0; Place(); rag = new[] { Gx + x, gyw + HH * (2 / 3.0 - r * 2 / 3.0), Gz + .018 };
                if (near && (Sq -= dt) <= 0) { Sq = .5; Beep(2300 + Rand() * 300, .07, .004, "sine", 2900); }
                Foam.N = 0; for (int j = 0; j < SPOTS; j++) { var p = foam[j]; if (p.R > r || p.R == r && (right ? p.U > x : p.U < x)) Foam.Add(Pane(Gx + p.U, gyw + p.V, Gz + .01, p.S, p.S * .85, j)); }
                if (e >= 3)
                {
                    St = "shine"; E = 0; Foam.N = 0;
                    if (near && !Said) { Said = true; if (ChronOnce == null || ChronOnce("window1") || double.IsNaN(told) || t - told > 240) { told = t; Say("Житель вымыл окно до блеска"); } }   // «Житель впервые вымыл окно»
                }
            }
            else if (St == "shine")
            {
                f.Rot = Math.PI; f.RotX = 0; Place(); Rag.N = 0; Rag.Add(Held(.07, .16, .12)); Flash.Alpha = Math.Max(0, .6 * (1 - e / .6)); Flash.N = 0; if (Flash.Alpha > 0) Flash.Add(Pane(Gx, gyw, Gz + .008, 2 * HW, 2 * HH, 0));
                Glints(new[] { -HW * .55, HH * .5, (e - .25) / .8 }, new[] { HW * .5, -HH * .45, (e - .85) / .8 });
                if (near && (e >= .3 && e - dt < .3 || e >= .9 && e - dt < .9)) { Beep(2600, .25, .009, "sine", 3300); Beep(3500, .3, .006, "sine", 4100, .1); }
                if (e >= 1.8) { St = "back"; E = 0; Fx = f.X; Fz = f.Z; Glint.N = 0; }
            }
            else if (St == "back")
            {
                double u = Math.Min(1, e / .9), k = Ease(u), tx = Fc % land.W + .5, tz = Fc / land.W + .5; f.RotX = 0; f.X = Fx + (tx - Fx) * k; f.Z = Fz + (tz - Fz) * k; f.Rot = u < .15 ? Math.PI : Math.Atan2(tx - Fx, tz - Fz); Carry(); Rag.N = 0; Rag.Add(Held(.07, .16, .12));
                if (u >= 1) { Finish(); After = 25; Nt = 1.5; Tw = 9; Cool = 160 + Rand() * 100; return; }
            }

            Dirt.N = 0; bool work = St != "shine" && St != "back";
            if (work)
            {
                Flash.N = 0;
                if (St != "step" || E > .4)   // the dust still on the glass, by thirds
                {
                    int r = St == "wipe" ? Math.Min(2, (int)Math.Floor(E)) : -1; bool right = r % 2 == 0;
                    for (int row = Math.Max(0, r); row < 3; row++)
                    {
                        double a = -HW, b = HW; if (row == r) { double x = Stroke(E, r, right); if (right) a = x; else b = x; }
                        if (b - a >= .004) Dirt.Add(Pane(Gx + (a + b) / 2, gyw + HH * (2 / 3.0 - row * 2 / 3.0), Gz + .006, b - a, 2 * HH / 3 + .002, 0));
                    }
                }
            }
            if (rag != null) { Rag.N = 0; Rag.Add(Pane(rag[0], rag[1], rag[2], 1, 1, St == "soap" ? Math.Sin(e * 13) * .4 : 0)); } else if (work) Rag.N = 0;
            Sleeve.N = 0; if (rag != null) Sleeve.Add(Arm(rag[0], rag[1], rag[2]), sleeve);
        }
        // how far across the glass the rag is in its third
        static double Stroke(double e, int r, bool right) { double u = Math.Min(1, e - r); return right ? -HW + 2 * HW * u : HW - 2 * HW * u; }
        void Finish() { Free(.6, 1); F = null; St = "off"; Hide(); }
    }
}
