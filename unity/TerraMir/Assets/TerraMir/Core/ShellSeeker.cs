// Gathering shells on the shore (step U570), the prototype's updateShell274 (SHL, shlStart, shlPt): in the summer by day (eve under .7), not
// in rain or a storm over .2, the camera within 44. The site: a low bank within 12 of the view and on screen with open water beside it (w);
// the resident walks along the shore a from t −.85 to .85, a tenth of a cell toward the water, past three shells at (T + .08, .28), all on
// open land within .06 of one height. Scored by distance, for a walk across the screen, water behind, a clear view and few people. States:
// go → (walk .34 a second → bend 1.6 s) three times → listen 3.4 s (the big shell at the ear, a nod) → store .8 s → walk on → home (free;
// the basket goes along for up to 12 s, then shrinks) → off. The first listening near the view goes in the chronicle, with a message. The
// sounds are not ported. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ShellSeeker : ResidentScene
    {
        public Action Sea;   // shlSea: the sea heard in the shell (step U635)
        public static readonly string[] STATES = { "off", "go", "walk", "bend", "listen", "store", "home" };
        static readonly double[] T3 = { -.5, .05, .6 }, LIFT = { .008, .012, .026 };
        static readonly double[][] SLOT = { new[] { -.02, 0, -.012 }, new[] { .019, .002, .011 }, new[] { 0, .012, 0 } };   // where each lies in the basket
        const double ROW = .1, SHELL = .28;
        protected override string Hook => "shell274";
        public double Ax = 1, Az, Wx, Wz = 1, Tx, Tz, Ph, Age, G = 1, Bg;   // along the shore, toward the water, where it walks to, the step, the basket's age and size
        public int Bs = 1, Stop, Got;
        public bool Told;
        public readonly Part Scallop, Cowrie, Spiral, Basket; readonly Part[] shells;

        public ShellSeeker(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 274) : base(land, lands, sites, folk, seed)
        {
            Cool = 150; Scallop = NewPart("rs_shl_scallop", 1, true); Cowrie = NewPart("rs_shl_cowrie", 1, true); Spiral = NewPart("rs_shl_spiral", 1, true); Basket = NewPart("rs_shl_basket", 1, true);
            shells = new[] { Scallop, Cowrie, Spiral };
        }

        public bool Ok() => EveNow < .7 && !(Wet > .2) && CamDist() < 44;   // shlOk
        double[] On(double t, double s) => new[] { X + Ax * t + Wx * s, Z + Az * t + Wz * s };   // shlPt

        sealed class Site { public int C; public double K, Wx, Wz, Ax, Az; }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(); var L = new List<Site>(); int R = any ? 20 : 12;
            for (int j = (int)Math.Floor(tz) - R; j <= tz + R; j++)
                for (int i = (int)Math.Floor(tx) - R; i <= tx + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double cx = i + .5, cz = j + .5; if (!PlCell(c) || !Bank(c) || Hyp(cx - tx, cz - tz) > R || BankTaken != null && BankTaken(cx, cz)) continue;
                    double y0 = land.StandY(cx, cz); if (!any && !OnView(cx, y0, cz, .8, .8)) continue;
                    foreach (var d in DIRS)
                    {
                        if (!land.Inb(i + d[0], j + d[1])) continue;
                        int n = land.Idx(i + d[0], j + d[1]); if (!sites.WaterAt(n) || lands.Hidden(n)) continue;
                        double wx = d[0], wz = d[1], ax = -wz, az = wx; bool good = true; bool Fits(double t, double s) => Level(cx + ax * t + wx * s, cz + az * t + wz * s, y0, .06);
                        for (double t = -.85; t <= .86 && good; t += .17) if (!Fits(t, ROW)) good = false;
                        foreach (double T in T3) if (good && !Fits(T + .08, SHELL)) good = false;
                        if (!good) continue;
                        double da = ax * u[0] + az * u[1], dw = wx * u[0] + wz * u[1], k = Hyp(cx - tx, cz - tz) * .6 + Hyp(cx - px, cz - pz) * .3 + Math.Abs(da) * 5 + (dw > .3 ? 2 : dw < -.3 ? -1.5 : 0) + (Seen(c, u[0], u[1]) ? 0 : 6) + Crowd(cx, cz, 1.6) * 2.5;
                        if (!Before(cx, cz, u, ref k)) continue;
                        L.Add(new Site { C = c, K = k, Wx = wx, Wz = wz, Ax = ax, Az = az });
                    }
                }
            Sort(L, (a, b) => a.K - b.K); SeenFirst(L, 5, s => s.C);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; double cx = S.C % land.W + .5, cz = S.C / land.W + .5; var f = Nearest(cx, cz); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, CellAt(cx - S.Ax * .85 + S.Wx * ROW, cz - S.Az * .85 + S.Wz * ROW)); if (way == null) continue;
                X = cx; Z = cz; Gy = land.StandY(cx, cz); Ax = S.Ax; Az = S.Az; Wx = S.Wx; Wz = S.Wz; Bs = S.Az * u[0] - S.Ax * u[1] < 0 ? -1 : 1; Stop = 0; Got = 0; Ph = 0; Age = 0; G = 1; Bg = 0; Told = false;
                Call(f, way, S.C); return true;
            }
            return false;
        }

        void End() { if (St != "home") Free(.4, .5); F = null; St = "off"; Cool = 320 + Rand() * 120; Hide(); }
        void Walk(int k) { var p = On(k < 3 ? T3[k] - .08 : .85, ROW); Tx = p[0]; Tz = p[1]; Stop = k; Next("walk", 1); }

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; } return; }
            var f = F; double m = Reduced ? .4 : 1;
            if (St == "home")
            {
                Age += dt; if (Gone || f.Rest || f.JobKind != null || f.CarryR != null || f.Load || f.State == "work" || Age > 12) G -= dt * 2;
                if (G <= 0) { End(); return; }
            }
            else if (St == "go") { if (Lost(dt)) { End(); return; } if (Arr) { W = 0; Walk(0); } }
            else if (Gone || f.State != "idle" || lands.Hidden(C) || !Bank(C)) { End(); return; }
            else f.Wait = 99;
            U += dt; double e = Math.Min(1, U / Dur), tilt = 0, roll = 0; double? face = null; if (St != "go" && St != "home") Bg = Math.Min(1, Bg + dt * 3);
            if (St == "walk")
            {
                double dx = Tx - f.X, dz = Tz - f.Z, d = Hyp(dx, dz), sp = .34 * dt;
                if (d <= sp) { f.X = Tx; f.Z = Tz; f.SitY = 0; if (Stop < 3) Next("bend", 1.6); else { Free(.4, .5); St = "home"; Age = 0; G = 1; } }
                else { f.X += dx / d * sp; f.Z += dz / d * sp; face = Math.Atan2(dx, dz); Ph += sp * 24; f.SitY = Math.Abs(Math.Sin(Ph)) * .022 * m; }
            }
            else if (St == "bend")
            {
                int k = Stop; var g = On(T3[k] + .08, SHELL); face = Math.Atan2(g[0] - f.X, g[1] - f.Z); tilt = .6 * SStep(0, .3, e) * (1 - SStep(.6, .88, e)) * (Reduced ? .6 : 1);
                if (e >= .95 && k < 2 && Got < k + 1) { Got = k + 1; if (NearCam(C) && CamDist() < 38) Beep(1480, .045, .02, "triangle", 1150); }
                if (e >= 1) { if (k < 2) Walk(k + 1); else Next("listen", 3.4); }
            }
            else if (St == "listen")
            {
                var u = ToCam(); face = Math.Atan2(u[0] + .5 * Ax, u[1] + .5 * Az); roll = Bs * .13 * SStep(.08, .3, e) * (1 - SStep(.78, .94, e)) * m; tilt = e > .6 && e < .86 ? Math.Max(0, Math.Sin((e - .6) / .26 * Math.PI * 4)) * .14 * m : 0;
                if (!Said && e > .2) { Said = true; if (NearCam(C) && CamDist() < 38) Sea?.Invoke(); }
                if (!Told && e > .5 && NearCam(C)) { Told = true; Tell("shell1", "Житель приложил к уху большую ракушку и слушает море"); }   // «Житель впервые собирал ракушки на берегу»
                if (e >= 1) Next("store", .8);
            }
            else if (St == "store" && e >= 1) { Got = 3; Walk(3); if (NearCam(C) && CamDist() < 38) Beep(1320, .05, .02, "triangle", 1000); }
            if (f != null && St != "go" && St != "home")
            {
                if (face != null) f.Rot += Wrap(face.Value - f.Rot) * Math.Min(1, dt * 8);
                f.RotX += (tilt - f.RotX) * Math.Min(1, dt * 10); f.RotZ += (roll - f.RotZ) * Math.Min(1, dt * 10);
            }

            // the basket on the camera's side, the shells on the sand, in the hand, at the ear or in the basket
            Hide(); if (f == null) return;
            var B = Body(f, St == "home"); double size = St == "home" ? Math.Max(0, G) : 1;
            double[] Hand() => At(B, -Bs * .05, .2, .1); double[] In(int k) => At(B, Bs * .13 + SLOT[k][0] * 1.3, .135 + SLOT[k][1], .02 + SLOT[k][2] * 1.3); double[] Lay(double[] p, double ry, double rz, double sc) => M4.Yxz(p[0], p[1], p[2], 0, ry, rz, Math.Max(.001, sc));
            if (Bg > .01) Basket.Add(Lay(At(B, Bs * .13, .05, .02), f.Rot, 0, 1.3 * SStep(0, 1, Bg) * size));
            for (int k = 0; k < 3; k++)
            {
                var p = Ground(On(T3[k] + .08, SHELL)); p[1] += LIFT[k]; double ry = K * 1.3 + k * 2.2, rz = 0;
                if (St == "bend" && Stop == k) { if (e >= .42) p = e < .56 ? Lerp(p, Hand(), SStep(.42, .56, e)) : k < 2 && e >= .78 ? Lerp(Hand(), In(k), SStep(.78, .95, e)) : Hand(); }
                else if (k == 2 && St == "listen") { double q = SStep(0, .22, e) * (1 - SStep(.82, 1, e)); p = Lerp(Hand(), At(B, -Bs * .088, .375, 0), q); ry += (f.Rot + Math.PI / 2 - ry) * q; rz = 1.1 * q; }
                else if (k == 2 && St == "store") p = Lerp(Hand(), In(2), SStep(0, .85, e));
                else if (St == "home" || (St == "walk" || St == "bend") && Stop > k || k < 2 && (St == "listen" || St == "store")) p = In(k);
                shells[k].Add(Lay(p, ry, rz, (k < 2 ? 1.6 : 1.35) * size));
            }
        }
    }
}
