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
        const int SPOTS = 9; const double STANDS = .17; double HW = .085, HH = .085;
        protected override string Hook => "window190";
        protected override double Reach => 10;
        protected override double Off => Own != null ? .21 : STANDS;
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
        int Side() => Aside(0, 1);                     // away from the camera, so that the body does not hide the glass
        int Aside(double nx, double nz) { var u = ToCam(); return u[0] * nz - u[1] * nx >= 0 ? -1 : 1; }

        // step U681: the windows of a house with a model of its own (OwnHouse.Panes); the glass is washed over its bars
        double ry, nx, nz = 1, face = Math.PI, floor;  // how the window is turned, the way out of it, how the resident is turned to it, the deck underfoot
        protected override IEnumerable<double[]> Places(OwnHouse h) => h.Panes;
        protected override double[] Before(double[] p) { double k = Aside(p[3], p[4]) * .2; return new[] { p[0] + p[3] * Off + p[4] * k, p[2] + p[4] * Off - p[3] * k }; }
        public bool Ok() => EveNow < .35 && !(Wet > .2) && CamDist() < 40;

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            foreach (var H in Fronts())
            {
                double[] a, s; int sd; double x, z;
                if (H.Own != null) { a = H.P; sd = Aside(a[3], a[4]); s = Before(a); s = Solve(H.M[0] + s[0], H.M[2] + s[1]); x = H.M[0] + a[0]; z = H.M[2] + a[2]; }
                else { a = Aim(H.D); x = H.M[0] + a[0]; z = H.M[2] + a[2]; sd = Side(); s = Solve(x + sd * .2, z + STANDS); }
                var near = Near(s[0], s[1], H.Fc); if (near.Count == 0) return false;
                foreach (var f in near)
                {
                    var way = WayTo(f, H.Fc); if (way == null || way.Count == 0) continue;
                    B = H.B; M = H.M; Fc = H.Fc; side = sd; Gx = x; gyw = H.M[1] + a[1]; Gz = z; sx = s[0]; sz = s[1]; bx = sx + sd * .18; bz = sz + .03; ry = nx = floor = 0; nz = 1; face = Math.PI;
                    if (H.Own != null)
                    {
                        nx = a[3]; nz = a[4]; ry = Math.Atan2(nx, nz); face = Math.Atan2(-nx, -nz); bx = sx + sd * .18 * nz + .03 * nx; bz = sz - sd * .18 * nx + .03 * nz; HW = a[5] - .02; HH = a[6] - .02;
                        double bar = SwallowNest.Ray(H.Own.Walls, a[0] + nx * .2, a[1], a[2] + nz * .2, -nx, 0, -nz, .2); if (bar >= 0) { Gx += nx * (.2 - bar); Gz += nz * (.2 - bar); }
                        var q = Before(a); floor = H.Own.Floor(q[0], q[1]);
                    }
                    E = 0; After = 0; Tw = 9; foam.Clear();
                    for (int k = 0; k < SPOTS; k++) { int r = k / 3, c = k % 3; var q = new Spot { R = r }; q.U = ((c - 1) * .62 + (Rand() - .5) * .25) * HW; q.V = ((1 - r) * .62 + (Rand() - .5) * .2) * HH; q.S = .75 + Rand() * .5; foam.Add(q); }
                    sleeve = Evening.Lin(f.Col); X = Fc % land.W + .5; Z = Fc / land.W + .5; Call(f, way, Fc); return true;
                }
            }
            return false;
        }

        // wnAt: a flat thing on the glass
        double[] Pane(double u, double v, double o, double w, double h, double r) { var p = On(u, v, o); return ry == 0 ? M4.Mul(M4.T(p[0], p[1], p[2]), M4.RZ(r), M4.S(w, h, 1)) : M4.Mul(M4.T(p[0], p[1], p[2]), M4.RY(ry), M4.RZ(r), M4.S(w, h, 1)); }
        // a point of the glass: across it, up, out of it
        double[] On(double u, double v, double o) => new[] { Gx + u * nz + o * nx, gyw + v, Gz + o * nz - u * nx };
        double[] Stood(double x, double z) { var g = Ground(new[] { x, z }); return M4.Mul(M4.T(g[0], g[1] + floor, g[2]), M4.RY(face)); }
        void Glints(params double[][] L)
        {
            Glint.N = 0;
            foreach (var q in L) { if (q[2] <= 0 || q[2] >= 1) continue; double k = .25 + Math.Sin(Math.PI * q[2]) * .95; Glint.Add(Pane(q[0], q[1], .022, k, k, q[2] * 1.6)); }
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
                double u = Math.Min(1, e / 1), k = Ease(u); f.X = Fx + (sx - Fx) * k; f.Z = Fz + (sz - Fz) * k; f.Rot = u < .7 ? Math.Atan2(sx - Fx, sz - Fz) : face; f.RotX = 0; f.SitY = floor * k; Carry(); if (u >= 1) { St = "dip"; E = 0; }
            }
            else if (St == "dip")
            {
                f.Rot = face; f.RotX = Reduced ? .2 : .32 * Math.Sin(Math.PI * Math.Min(1, e / 1.2)); Place(); var g = Ground(new[] { bx, bz }); rag = new[] { g[0], g[1] + floor + .075 + .03 * Math.Cos(Math.PI * Math.Min(1, e / 1.2) * 2), g[2] };
                if (near && e >= .5 && e - dt < .5) { Beep(640, .14, .008, "triangle", 260); Beep(900, .08, .004, "sine", 500, .06); }
                if (e >= 1.2) { St = "climb"; E = 0; }
            }
            else if (St == "climb")
            {
                double u = Math.Min(1, e / .5); f.Rot = face; f.RotX = 0; Place(); rag = On(0, -HH * .6 * (1 - u), .018); if (u >= 1) { St = "soap"; E = 0; Sq = 0; }
            }
            else if (St == "soap")
            {
                const double T = 3.2; int k = Math.Min(SPOTS - 1, (int)Math.Floor(e / T * SPOTS)); Spot q = foam[k], next = foam[Math.Min(SPOTS - 1, k + 1)]; double ph = e / T * SPOTS - k, mv = ph > .75 ? (ph - .75) / .25 : 0, a = e * 13;
                f.Rot = face; f.RotX = Reduced ? 0 : .04 * Math.Sin(e * 9); Place(); rag = On(q.U + (next.U - q.U) * mv + Math.Cos(a) * .028, q.V + (next.V - q.V) * mv + Math.Sin(a) * .022, .018);
                if (near && (Sq -= dt) <= 0) { Sq = .38; Beep(330 + Rand() * 60, .07, .005, "triangle", 230); }
                Foam.N = 0; for (int j = 0; j < SPOTS; j++) { double on = e / T * SPOTS - j; if (on <= 0) continue; double s = foam[j].S * Math.Min(1, on / .35); Foam.Add(Pane(foam[j].U, foam[j].V, .01, s, s * .85, j)); }
                if (e >= T) { St = "wipe"; E = 0; Sq = 0; }
            }
            else if (St == "wipe")
            {
                int r = Math.Min(2, (int)Math.Floor(e)); bool right = r % 2 == 0; double x = Stroke(e, r, right); f.Rot = face; f.RotX = 0; Place(); rag = On(x, HH * (2 / 3.0 - r * 2 / 3.0), .018);
                if (near && (Sq -= dt) <= 0) { Sq = .5; Beep(2300 + Rand() * 300, .07, .004, "sine", 2900); }
                Foam.N = 0; for (int j = 0; j < SPOTS; j++) { var p = foam[j]; if (p.R > r || p.R == r && (right ? p.U > x : p.U < x)) Foam.Add(Pane(p.U, p.V, .01, p.S, p.S * .85, j)); }
                if (e >= 3)
                {
                    St = "shine"; E = 0; Foam.N = 0;
                    if (near && !Said) { Said = true; if (ChronOnce == null || ChronOnce("window1") || double.IsNaN(told) || t - told > 240) { told = t; Say("Житель вымыл окно до блеска"); } }   // «Житель впервые вымыл окно»
                }
            }
            else if (St == "shine")
            {
                f.Rot = face; f.RotX = 0; Place(); Rag.N = 0; Rag.Add(Held(.07, .16, .12)); Flash.Alpha = Math.Max(0, .6 * (1 - e / .6)); Flash.N = 0; if (Flash.Alpha > 0) Flash.Add(Pane(0, 0, .008, 2 * HW, 2 * HH, 0));
                Glints(new[] { -HW * .55, HH * .5, (e - .25) / .8 }, new[] { HW * .5, -HH * .45, (e - .85) / .8 });
                if (near && (e >= .3 && e - dt < .3 || e >= .9 && e - dt < .9)) { Beep(2600, .25, .009, "sine", 3300); Beep(3500, .3, .006, "sine", 4100, .1); }
                if (e >= 1.8) { St = "back"; E = 0; Fx = f.X; Fz = f.Z; Glint.N = 0; }
            }
            else if (St == "back")
            {
                double u = Math.Min(1, e / .9), k = Ease(u), tx = Fc % land.W + .5, tz = Fc / land.W + .5; f.RotX = 0; f.X = Fx + (tx - Fx) * k; f.Z = Fz + (tz - Fz) * k; f.SitY = floor * (1 - k); f.Rot = u < .15 ? face : Math.Atan2(tx - Fx, tz - Fz); Carry(); Rag.N = 0; Rag.Add(Held(.07, .16, .12));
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
                        if (b - a >= .004) Dirt.Add(Pane((a + b) / 2, HH * (2 / 3.0 - row * 2 / 3.0), .006, b - a, 2 * HH / 3 + .002, 0));
                    }
                }
            }
            if (rag != null) { Rag.N = 0; { double tilt = St == "soap" ? Math.Sin(e * 13) * .4 : 0; var at = M4.T(rag[0], rag[1], rag[2]); Rag.Add(ry == 0 ? M4.Mul(at, M4.RZ(tilt)) : M4.Mul(at, M4.RY(ry), M4.RZ(tilt))); } } else if (work) Rag.N = 0;
            Sleeve.N = 0; if (rag != null) Sleeve.Add(Arm(rag[0], rag[1], rag[2]), sleeve);
        }
        // how far across the glass the rag is in its third
        double Stroke(double e, int r, bool right) { double u = Math.Min(1, e - r); return right ? -HW + 2 * HW * u : HW - 2 * HW * u; }
        void Finish() { Free(.6, 1); F = null; St = "off"; Hide(); }
    }
}
