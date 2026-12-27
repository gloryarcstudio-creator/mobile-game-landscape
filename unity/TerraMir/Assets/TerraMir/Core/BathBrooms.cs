// Bath brooms (step U585), the prototype's updateBroom224 (VNK, vnkStart, vnkHand, vnkPole): in the summer by day (eve under .55), not in rain
// or a storm over .3, the camera within 44. A grown tree within 8 of the view that nobody else holds, on screen, no tree right before it; the
// resident stands .55 from the trunk, side-on; the rack goes up on a free open cell of the same height .8–2.4 away, within 8 steps. States: go
// → set .6 s → cut 7.2 s (six twigs come down from the crown into the bunch in the hand) → tie 1.6 s (two brooms) → carry (to the rack's
// cell) → rack 1.4 s (two stakes and a pole rise) → hang 2 s (the brooms move onto the pole) → left: the resident is free, the brooms dry
// 240 s and go. The first ones near the view go in the chronicle, with a message. The sounds are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BathBrooms : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "cut", "tie", "carry", "rack", "hang", "left" };
        protected override string Hook => "broom224";
        public Func<int, bool> TreeTaken;              // a bird or a squirrel has this tree (null: none)
        public int R = -1, Twigs;                      // the rack's cell; the twigs cut
        public double Tx, Tz, Ts = 1, Ty, Rx, Rz, G = 1, Age;   // the trunk, its size, its ground; the rack; the size and the time of what is left
        List<int> way2;                                // from the tree to the rack
        public readonly Part Broom, Rack, Twig;
        sealed class Stand { public int C, Q; public double X, Z, K; public double[] P; }
        sealed class Spot { public int C; public double K; }

        public BathBrooms(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 224) : base(land, lands, sites, folk, seed)
        {
            Cool = 70; Broom = NewPart("rs_vnk_broom", 6, true); Rack = NewPart("rs_vnk_rack", 1, true); Twig = NewPart("rs_vnk_twig", 1, false);
        }

        public bool Ok() => EveNow < .55 && !(Wet > .3) && CamDist() < 44;   // vnkOk
        public override bool Takes(int c) => c == C || c == R;

        // nbTree: a grown tree that nobody holds or means to fell; sncFree: free dry ground, a path too
        bool Tree(int c) => folk.GrowS[c] == 0 || folk.GrowS[c] > .9 ? folk.Mark[c] == 0 && !folk.Reserved.Contains(c) && !Held(c) && (TreeTaken == null || !TreeTaken(c)) : false;
        bool Bare(int c) => land.Heights[c] >= 2 && land.Bld[c] == 0 && land.Obj[c] == 0 && !land.Thorny(c) && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !Held(c);

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(); var L = new List<Stand>();
            foreach (int c in GrownTrees((int)Math.Floor(tx), (int)Math.Floor(tz), 8))
            {
                if (!Tree(c)) continue;
                var p = TrunkAt(c); double d = Hyp(px - p[0], pz - p[1]); if (d == 0) d = 1;
                if (land.Obj[CellAt(p[0] + (px - p[0]) / d * 1.1, p[1] + (pz - p[1]) / d * 1.1)] == Flora.T_TREE) continue;
                if (!any && !OnView(p[0], land.CurY[c] + .4 * p[2], p[1], .8, .75)) continue;
                for (int a = 0; a < 8; a++)
                {
                    double dx = Math.Sin(a * Math.PI / 4), dz = Math.Cos(a * Math.PI / 4), qx = p[0] + dx * .55, qz = p[1] + dz * .55; int q = CellAt(qx, qz);
                    if (q == c || !Bare(q) || Math.Abs(land.StandY(qx, qz) - land.CurY[c]) > .1) continue;
                    double k = Math.Abs(dx * u[0] + dz * u[1] - .3) * 3 + Hyp(p[0] - tx, p[1] - tz) * .4 + (Seen(c, u[0], u[1]) ? 0 : 4) + Crowd(qx, qz, 1.2);
                    for (double st = .7; st <= 3.2; st += .5) { int w = CellAt(qx + u[0] * st, qz + u[1] * st); if (land.Bld[w] != 0) k += 8; else if (land.Obj[w] != 0 && w != c) k += 4; }
                    L.Add(new Stand { C = c, Q = q, X = qx, Z = qz, K = k, P = p });
                }
            }
            Sort(L, (a, b) => a.K - b.K); SeenFirst(L, 5, s => s.Q);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; int si = S.Q % land.W, sj = S.Q / land.W; var racks = new List<Spot>();
                for (int j = sj - 2; j <= sj + 2; j++)
                    for (int i = si - 2; i <= si + 2; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j); if (c == S.Q || c == S.C || !PlCell(c) || land.Heights[c] != land.Heights[S.Q]) continue;
                        double cx = i + .5, cz = j + .5, d = Hyp(cx - S.X, cz - S.Z); if (d < .8 || d > 2.4) continue;
                        double k = Math.Abs(d - 1.4) + ((S.X - cx) * u[0] + (S.Z - cz) * u[1]) * .8 + (Seen(c, u[0], u[1]) ? 0 : 4) + Crowd(cx, cz, 1.2);
                        for (double st = .7; st <= 2.7; st += .5) { int q = CellAt(cx + u[0] * st, cz + u[1] * st); if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] != 0) k += 3; }
                        racks.Add(new Spot { C = c, K = k });
                    }
                Sort(racks, (a, b) => a.K - b.K); int rack = -1; List<int> on = null;
                for (int k = 0; k < Math.Min(4, racks.Count) && rack < 0; k++) { int goal = racks[k].C; on = folk.PathTo(S.Q, goal, 8); if (on != null && on.Count > 0 && on.Count <= 8) rack = goal; }
                if (rack < 0) continue;
                var f = Nearest(S.X, S.Z); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, S.Q); if (way == null) continue;
                X = S.X; Z = S.Z; Gy = land.StandY(X, Z); Tx = S.P[0]; Tz = S.P[1]; Ts = S.P[2]; Ty = land.CurY[S.C]; R = rack; Rx = rack % land.W + .5; Rz = rack / land.W + .5; Ry = Math.Atan2(u[0], u[1]);
                way2 = on; Twigs = 0; G = 1; Age = 0; Call(f, way, S.C); return true;
            }
            return false;
        }

        void Release() { Free(.6, 1); F = null; }
        void End() { Release(); St = "off"; Cool = 280 + Rand() * 120; Hide(); }

        double[] Hand(Folk.Person f) { double s = Math.Sin(f.Rot), c = Math.Cos(f.Rot); return new[] { f.X + s * .06 + c * .1, land.StandY(f.X, f.Z) + .22, f.Z + c * .06 - s * .1 }; }
        double[] Pole(int k) { double o = k != 0 ? .13 : -.11; return new[] { Rx + Math.Cos(Ry) * o, land.CurY[R] + .535, Rz - Math.Sin(Ry) * o }; }
        void Hold(double x, double y, double z, double yaw, double size, double roll) => Broom.Add(M4.Xyz(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z), 0, yaw, roll, size));
        bool Beat(double each, double dt) => Math.Floor(U / each) != Math.Floor((U - dt) / each);
        bool Close(int c) => NearCam(c) && CamDist() < 38 && !Reduced;

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 280; } return; }
            var f = F; double m = Reduced ? .4 : 1;
            if (St == "left") { Age += dt; if (Age > 240 || lands.Hidden(R) || land.Bld[R] != 0 || land.Obj[R] != 0) G -= dt * .5; if (G <= 0) { End(); return; } }
            else if (St == "go" || St == "carry") { if (Lost(dt)) { End(); return; } if (Arr) { W = 0; Sx = f.X; Sz = f.Z; if (St == "go") Next("set", .6); else Next("rack", 1.4); } }
            else if (Gone || f.State != "idle") { End(); return; }
            if ((St == "go" || St == "set" || St == "cut") && (land.Obj[C] != Flora.T_TREE || lands.Hidden(C))) { End(); return; }
            Hide(); U += dt; double e = Math.Min(1, U / Dur), fa = Math.Atan2(Tx - X, Tz - Z), tilt = 0, sit = 0, bx = Rx + Math.Cos(Ry) * .42, bz = Rz - Math.Sin(Ry) * .42, bf = Math.Atan2(-Math.Cos(Ry), Math.Sin(Ry)); double? face = null; double[] twig = null;
            if (St == "set") { double k = SStep(0, 1, e); f.X = Sx + (X - Sx) * k; f.Z = Sz + (Z - Sz) * k; face = fa; if (e >= 1) Next("cut", 7.2); }
            else if (St == "cut")
            {
                f.X = X; f.Z = Z; face = fa; double ph = U / 1.2, v = ph - Math.Floor(ph); int i = (int)Math.Floor(ph);
                tilt = v < .6 ? -.16 * SStep(0, .3, v) * m : -.16 * (1 - SStep(.6, 1, v)) * m; sit = v < .6 ? .03 * SStep(0, .3, v) : .03 * (1 - SStep(.6, 1, v));
                if (v >= .55 && Twigs < i + 1 && i < 6) { Twigs = i + 1; if (Close(C)) Beep(1900 + Rand() * 300, .03, .004, "triangle"); }
                if (v >= .55 && v < .95 && i < 6)
                {
                    double k = (v - .55) / .4, cx = f.X + Math.Sin(fa) * .1, cz = f.Z + Math.Cos(fa) * .1, cy = Ty + .55 * Ts; var H = Hand(f);
                    twig = new[] { cx + (H[0] - cx) * k, cy + (H[1] + .02 - cy) * k - Math.Sin(Math.PI * k) * .03, cz + (H[2] - cz) * k, k };
                }
                if (e >= 1) { Twigs = 6; Next("tie", 1.6); }
            }
            else if (St == "tie") { f.X = X; f.Z = Z; face = fa + .6; tilt = .12 * m; if (Beat(.4, dt) && Close(C)) Beep(700 + Rand() * 120, .03, .003, "triangle"); if (e >= 1) { Next("carry", 1); W = 0; Arr = false; folk.Send(f, way2, Hook); } }
            else if (St == "rack")
            {
                double k = SStep(0, .4, e); f.X = Sx + (bx - Sx) * k; f.Z = Sz + (bz - Sz) * k; face = bf; tilt = .25 * Math.Sin(Math.PI * SStep(.3, 1, e)) * m;
                if (Beat(.35, dt) && e > .3 && Close(R)) Beep(240 + Rand() * 40, .04, .006, "triangle"); if (e >= 1) Next("hang", 2);
            }
            else if (St == "hang")
            {
                f.X = bx; f.Z = bz; face = bf; tilt = -.08 * m;
                if (e >= 1) { Release(); Next("left", 1); Age = 0; if (!Said && NearCam(R)) { Said = true; Tell("broom1", "Житель повесил сушиться банные веники"); } }   // «Житель впервые навязал банных веников»
            }
            if (F != null && face != null && St != "carry") { f.Rot += Wrap(face.Value - f.Rot) * Math.Min(1, dt * 8); f.SitY = sit; f.RotX += (tilt - f.RotX) * Math.Min(1, dt * 8); }
            // the brooms in the hand (a loose bunch while it cuts, then two), the rack, the brooms on the pole
            double hung = St == "hang" ? e : St == "left" ? 1 : 0, left = St == "left" ? Math.Max(0, G) : 1;
            if (F != null && St != "go")
            {
                var H = Hand(f); double ry = f.Rot, sw = St == "carry" ? Math.Sin(t * 9) * .08 * m : 0;
                if (St == "set" || St == "cut") { if (Twigs > 0) Hold(H[0], H[1], H[2], ry, .45 + .75 * Twigs / 6, sw); }
                else for (int k = 0; k < 2; k++)
                {
                    double k0 = k * .45, kk = SStep(k0, k0 + .45, hung); if (kk >= 1) continue;
                    double o = k != 0 ? .025 : -.025, hx = H[0] + Math.Cos(ry) * o, hz = H[2] - Math.Sin(ry) * o; if (!(kk > 0)) { Hold(hx, H[1], hz, ry, 1.25, sw); continue; }
                    var P = Pole(k); Hold(hx + (P[0] - hx) * kk, H[1] + (P[1] - H[1]) * kk + Math.Sin(Math.PI * kk) * .05, hz + (P[2] - hz) * kk, ry + (Ry - ry) * kk, 1.25 + .35 * kk, sw);
                }
            }
            for (int k = 0; k < 2; k++) if (hung >= k * .45 + .45) { var P = Pole(k); Hold(P[0], P[1] - .01, P[2], Ry, 1.6 * left, Math.Sin(t * 1.3 + k * 2) * .05 * Wind * m); }
            double up = St == "rack" ? SStep(.15, .85, e) : St == "hang" ? 1 : St == "left" ? left : 0;
            if (up > .01) Rack.Put(M4.Xyz(Rx + TerraMath.Wdx(Rx, Rz), land.CurY[R], Rz + TerraMath.Wdz(Rx, Rz), 0, Ry, 0), M4.S(1, up, 1));
            if (twig != null) Twig.Add(M4.Xyz(twig[0] + TerraMath.Wdx(twig[0], twig[2]), twig[1], twig[2] + TerraMath.Wdz(twig[0], twig[2]), -1.2 * twig[3], f.Rot, 0, 1.3));
        }
    }
}
