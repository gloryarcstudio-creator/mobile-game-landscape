// Fishing at night with a torch and a spear (step U565), the prototype's updateFkl286 (FKL, fklStart, fklPose): in the summer at night
// (eve over .74), not in rain or a storm over .2, the camera within 44. The site: a low bank within 10 of the view (12 when forced) and on
// screen, no path or rock, nothing tall toward the camera from the cell or from the place at the water's edge, not within 2.5 of another
// scene of the bank; two cells of water straight out (q), level land 1.4 back, room for the basket behind and to one side. A free resident
// stands at the edge facing the water, the torch in the right hand, the spear in the left. SEQ: set 1.4 s (steps to the edge, the torch
// catches) → watch 3 s → strike .5 s (a splash as the point goes under) → lift 1.2 s (a fish on the spear) → stow 1.4 s (into the basket) →
// watch → strike → miss 1.3 s (nothing; shakes the head) → watch → strike → lift → stow → douse 1.4 s (the torch into the water, smoke; all
// shrinks) → off. A glow on the flame and one on the water toward the camera. The first fish near the view goes in the chronicle, with a
// message. The sounds are not ported, their random is kept. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class NightFishing : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "watch", "strike", "lift", "miss", "stow", "douse" };
        static readonly string[] SEQ = { "set", "watch", "strike", "lift", "stow", "watch", "strike", "miss", "watch", "strike", "lift", "stow", "douse" };
        static readonly double[] DURS = { 1.4, 3, .5, 1.2, 1.4, 2.5, .5, 1.3, 2, .5, 1.2, 1.4, 1.4 };
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        protected override string Hook => "fkl286";
        public Action<double, double> Ripple;          // a ring on the water
        public Func<double, double, bool> BankTaken;   // the otter, the raccoon or the swimming dog near a point (null: none)
        public int I = -1, Qx, Qz = 1, Catch;          // the step of SEQ, the way out over the water, the fish in the basket
        public double Bx, Bz, Cr, Fire;                // the basket, the crackle's clock, how bright the torch is
        public bool Spl, Hs;                           // this strike has splashed, the torch has hissed
        public readonly Part Torch, Flame, Core, Spear, Fish, Basket, Drop, Smoke;
        public readonly Light Glow, Pool;
        sealed class Bit { public double X, Y, Z, Vx, Vy, Vz, T; }
        readonly List<Bit> drops = new List<Bit>(), smoke = new List<Bit>();
        public int Drops => drops.Count;
        public int Puffs => smoke.Count;

        public NightFishing(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 286) : base(land, lands, sites, folk, seed)
        {
            Cool = 200;
            Torch = NewPart("rs_fkl_torch", 1, false); Flame = NewPart("rs_fkl_flame", 2, false, 0xff8a2a, .92); Core = NewPart("rs_fkl_core", 2, false, 0xffe27a); Spear = NewPart("rs_fkl_spear", 1, false);
            Fish = NewPart("rs_fkl_fish", 3, false); Basket = NewPart("rs_fkl_basket", 1, false); Drop = NewPart("rs_fkl_drop", 24, false, 0xf2fbff); Smoke = NewPart("rs_fkl_smoke", 10, false, 0xd8dadc, .45);
            Glow = NewLight(0xffa040, false); Pool = NewLight(0xff9a40, true);
        }

        public bool Ok() => EveNow > .74 && !(Wet > .2) && CamDist() < 44;   // fklOk

        // wsBank: free land by the water, less than .5 above it
        bool Bank(int c, double wl) => land.Obj[c] == 0 && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c) && !Held(c) && folk.IsShore(c)
            && !(land.StandY(c % land.W + .5, c / land.W + .5) - wl >= .5);
        // bkSeen: nothing tall between the cell and the camera
        bool Unhidden(int c, double ux, double uz)
        {
            for (double st = .7; st <= 3.2; st += .5) { int q = CellAt(c % land.W + .5 + ux * st, c / land.W + .5 + uz * st); if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE || land.Rock[q] != 0) return false; }
            return true;
        }
        // gagSeen: nor within 5 of a point
        bool InSight(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 5.01; st += .5) { int q = CellAt(x + ux * st, z + uz * st); if (q < 0) continue; int o = land.Obj[q]; if (land.Bld[q] != 0 || o == Flora.T_TREE || Array.IndexOf(TALL, o) >= 0) return false; }
            return true;
        }
        // entLand: free dry land within .35 of y0
        bool Dry(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.Obj[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                && Math.Abs(land.StandY(x, z) - y0) < .35;
        }
        bool Water(int i, int j) => land.Inb(i, j) && sites.WaterAt(land.Idx(i, j));

        sealed class Site { public int C, Q0, Q1, Bs; public double Es, K; }

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double px = CamX() + u[0] * 2, pz = CamZ() + u[1] * 2, wl = WaterY(); var L = new List<Site>(); int R = any ? 12 : 10;
            for (int j = (int)Math.Floor(pz) - R; j <= (int)Math.Floor(pz) + R; j++)
                for (int i = (int)Math.Floor(px) - R; i <= (int)Math.Floor(px) + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double cx = i + .5, cz = j + .5, y0 = land.StandY(cx, cz);
                    if (!Bank(c, wl) || land.Rock[c] != 0 || land.Path[c] != 0 || !Unhidden(c, u[0], u[1])) continue;
                    if (SceneNear != null && SceneNear(cx, cz, 2.5) || BankTaken != null && BankTaken(cx, cz)) continue;
                    foreach (var q in DIRS)
                    {
                        int q0 = q[0], q1 = q[1]; if (!Water(i + q0, j + q1) || !Water(i + 2 * q0, j + 2 * q1)) continue;
                        bool ok = true; for (double s = .6; s <= 1.41 && ok; s += .4) if (!Dry(cx - q0 * s, cz - q1 * s, y0)) ok = false;
                        if (!ok) continue;
                        double es = .2; for (double s = .25; s <= .451; s += .05) { if (land.StandY(cx + q0 * s, cz + q1 * s) < wl + .06) break; es = s; }
                        double ex = cx + q0 * es, ez = cz + q1 * es; int bs = 0;
                        for (int sd = 1; sd >= -1; sd -= 2) if (Dry(ex - q0 * .25 + q1 * sd * .22, ez - q1 * .25 - q0 * sd * .22, y0)) { bs = sd; break; }
                        if (bs == 0 || !InSight(ex, ez, u[0], u[1])) continue;
                        bool rock = false; for (double s = .3; s <= 2.31; s += .4) if (land.Rock[CellAt(ex + u[0] * s, ez + u[1] * s)] != 0) rock = true;
                        if (rock || !any && !OnView(ex, y0, ez, .75, .7)) continue;
                        L.Add(new Site { C = c, Q0 = q0, Q1 = q1, Es = es, Bs = bs, K = Hyp(cx - px, cz - pz) + TerraMath.Hash(i + 7, j + 43) * 1.5 + Math.Max(0, land.StandY(ex, ez) - wl - .15) * 3 });
                    }
                }
            Sort(L, (a, b) => a.K - b.K);
            for (int n = 0; n < Math.Min(5, L.Count); n++)
            {
                var S = L[n]; double cx = S.C % land.W + .5, cz = S.C / land.W + .5;
                var f = Nearest(cx, cz); if (f == null) return false;
                var way = WayTo(f, S.C); if (way == null) continue;
                I = -1; Qx = S.Q0; Qz = S.Q1; X = cx + Qx * S.Es; Z = cz + Qz * S.Es; Bx = X - Qx * .25 + Qz * S.Bs * .22; Bz = Z - Qz * .25 - Qx * S.Bs * .22; Gy = land.StandY(X, Z);
                Catch = 0; Spl = false; Hs = false; Fire = 0; Cr = 0; drops.Clear(); smoke.Clear();
                Call(f, way, S.C); return true;
            }
            return false;
        }

        // fklHide: the drops and the smoke go on by themselves
        void Away() { Torch.N = Flame.N = Core.N = Spear.N = Fish.N = Basket.N = 0; Glow.On = Pool.On = false; }
        void End() { Free(.4, .5); F = null; St = "off"; I = -1; Cool = 420 + Rand() * 240; Away(); }
        void Step() { if (++I >= SEQ.Length) { End(); return; } Next(SEQ[I], DURS[I]); Spl = false; Hs = false; }

        // fklPose: the way the resident faces and leans, the spear's grip (in its own frame) and pitch, the torch's pitch, a fish on the
        // spear, one falling (0..1), the fire and the size of all
        double face, tilt, sp, tp, fall, fire, sc; double[] grip; bool fish;
        static double L1(double a, double b, double k) => a + (b - a) * k;
        static readonly double[] REST = { .12, .15, .05 }, DOWN = { .12, .07, .14 }, UP = { .12, .24, .06 }, OVER = { .12, .18, .1 };
        void Pose(string st, double e, double t)
        {
            double qy = Math.Atan2(Qx, Qz), by = Math.Atan2(Bx - X, Bz - Z); bool m = !Reduced;
            face = qy; tilt = .1; grip = REST; sp = .55; tp = .45; fish = false; fall = -1; fire = 1; sc = 1;
            if (st == "set") { fire = SStep(.5, 1, e); sp = L1(-.4, .55, SStep(.4, 1, e)); tp = L1(.05, .45, SStep(.4, 1, e)); tilt = 0; sc = SStep(0, .35, e); }
            else if (st == "watch") { tilt = .12 + (m ? .03 * Math.Sin(t * 1.3) : 0); face = qy + (m ? .12 * Math.Sin(t * .8) : 0); sp = .55 + (m ? .04 * Math.Sin(t * 1.1) : 0); }
            else if (st == "strike") { double k = SStep(0, .45, e); tilt = .12 + .25 * k; grip = Lerp(REST, DOWN, k); sp = L1(.55, 1.05, k); }
            else if (st == "lift" || st == "miss")
            {
                double k = SStep(0, .35, e); tilt = .37 - .37 * k; grip = Lerp(DOWN, UP, k); sp = L1(1.05, -.8, k); fish = st == "lift";
                if (st == "miss" && e > .45) face = qy + (m ? .3 * Math.Sin((e - .45) / .55 * Math.PI * 4) * (1 - e) : 0);
            }
            else if (st == "stow")
            {
                double k = SStep(0, .35, e) * (1 - SStep(.7, 1, e)), b = SStep(.7, 1, e); face = qy + Wrap(by - qy) * k; tilt = .25 * k;
                grip = e < .7 ? Lerp(UP, OVER, SStep(0, .35, e)) : Lerp(OVER, REST, b); sp = e < .7 ? L1(-.8, .3, SStep(0, .35, e)) : L1(.3, .55, b); fish = e < .5; fall = e >= .5 && e < .7 ? (e - .5) / .2 : -1;
            }
            else { double k = SStep(0, .4, e); tilt = .12 + .2 * k; tp = L1(.45, 1.9, k); fire = 1 - SStep(.35, .6, e); sc = 1 - SStep(.75, 1, e); }
        }

        public override void Update(double dt, double t)
        {
            double wl = WaterY(), fx = 0, fy = 0, fz = 0; Drop.N = Smoke.N = 0; if (F != null) Folk.Drawn(F, out fx, out fy, out fz);   // what is in the hands follows the resident as it was last drawn
            for (int q = drops.Count - 1; q >= 0; q--) { var p = drops[q]; p.T += dt; p.Vy -= 3 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt; if (p.T > .6 || p.Y < wl - .01) drops.RemoveAt(q); }
            foreach (var p in drops) Drop.Add(M4.Xyz(p.X, p.Y, p.Z, 0, 0, 0, 1 - p.T / .7));
            for (int q = smoke.Count - 1; q >= 0; q--) { var p = smoke[q]; p.T += dt; p.Y += dt * .2; p.X += p.Vx * dt; p.Z += p.Vz * dt; if (p.T > 1.8) smoke.RemoveAt(q); }
            foreach (var p in smoke) Smoke.Add(M4.Xyz(p.X, p.Y, p.Z, 0, 0, 0, (.7 + p.T) * (1 - p.T / 2)));
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; } return; }

            var f = F; bool near = NearCam(C) && CamDist() < 38 && !Reduced;
            if (St == "go") { if (Lost(dt)) { End(); return; } if (!Arr) return; Sx = f.X; Sz = f.Z; Step(); }
            else if (Gone || f.State != "idle" || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0 || EveNow < .6) { End(); return; }
            f.Wait = 99; U += dt;
            if (U >= Dur) { if (St == "stow") Catch++; Step(); if (St == "off") return; }
            string st = St; double e = Math.Min(1, U / Dur); Pose(st, e, t);
            if (st == "set") { double k = SStep(0, .5, e); f.X = Sx + (X - Sx) * k; f.Z = Sz + (Z - Sz) * k; } else { f.X = X; f.Z = Z; }
            f.Rot += Wrap(face - f.Rot) * Math.Min(1, dt * 8); f.SitY = 0; f.RotX += (tilt - f.RotX) * Math.Min(1, dt * 10); Fire = fire;
            Away(); var body = M4.Yxz(fx, fy, fz, f.RotX, f.Rot, f.RotZ); double small = Math.Max(.001, sc);

            // the torch in the right hand; its flames stand upright, the glow on them and on the water toward the camera
            var A = M4.Mul(body, M4.T(-.13, .15, .06), M4.RX(tp)); if (sc < 1) A = M4.Mul(A, M4.S(small, small, small));
            Torch.Add(A); var H = At(A, 0, .385, 0); double fi = fire * (st == "set" || sc > .5 ? 1 : sc * 2);
            if (fi > .02)
            {
                for (int k = 0; k < 2; k++)
                {
                    double z = fi * (Reduced ? .9 : .75 + .25 * Math.Sin(t * (13 + k * 4) + k * 2) + .1 * Math.Sin(t * 31 + k));
                    var M = M4.Mul(M4.T(H[0] + (k != 0 ? .012 : -.008), H[1] - .01, H[2] + (k != 0 ? -.006 : .008)), M4.RX(Reduced ? 0 : .12 * Math.Sin(t * 7 + k)), M4.RY(t * .4 * k), M4.S(z * (k != 0 ? .8 : 1.15), z * (k != 0 ? .85 : 1.25), z * (k != 0 ? .8 : 1.15)));
                    Flame.Add(M); Core.Add(M);
                }
                Glow.On = true; Glow.X = H[0]; Glow.Y = H[1] + .05; Glow.Z = H[2]; Glow.Size = 1.5 * fi * (Reduced ? 1 : .92 + .08 * Math.Sin(t * 17)); Glow.Alpha = .85;
                var u = ToCam(); double h = Math.Max(.05, H[1] - wl), rx = H[0] + u[0] * h * .5, rz = H[2] + u[1] * h * .5; int rc = CellAt(rx, rz);
                if (rc >= 0 && sites.WaterAt(rc))
                {
                    Pool.On = true; Pool.X = rx; Pool.Y = wl + .012; Pool.Z = rz; Pool.Ry = Math.Atan2(u[0], u[1]); Pool.Wide = .55 * fi; Pool.Long = 1.2 * fi; Pool.Alpha = .55 * (Reduced ? 1 : .88 + .12 * Math.Sin(t * 11));
                }
                if (near && (Cr -= dt) <= 0) { Cr = .2 + Rand() * .5; Rand(); }   // the crackle's pitch
            }
            if (st == "douse")
            {
                if (e > .3 && e < .7 && !Reduced && Rand() < dt * 14 && smoke.Count < 10)
                {
                    var p = new Bit { Y = Math.Max(wl + .02, H[1]) }; p.X = H[0] + (Rand() - .5) * .05; p.Z = H[2] + (Rand() - .5) * .05; p.Vx = (Rand() - .5) * .08; p.Vz = (Rand() - .5) * .08; smoke.Add(p);
                }
                if (e > .35 && !Hs) { Hs = true; Ripple?.Invoke(H[0], H[2]); }
            }

            // the spear in the left hand, a fish on it, one falling into the basket and those in it
            A = M4.Mul(body, M4.T(grip[0], grip[1], grip[2]), M4.RX(sp)); if (sc < 1) A = M4.Mul(A, M4.S(small, small, small));
            Spear.Add(A); var W0 = At(A, 0, 0, .43);
            if (st == "strike" && !Spl && W0[1] < wl + .01)
            {
                Spl = true; Ripple?.Invoke(W0[0], W0[2]);
                if (!Reduced) for (int q = 0; q < 9 && drops.Count < 24; q++) { double a = Rand() * 6.283, r = .15 + Rand() * .3; drops.Add(new Bit { X = W0[0], Y = wl + .02, Z = W0[2], Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = .5 + Rand() * .5 }); }
            }
            if (fish)
            {
                Fish.Add(M4.Mul(A, M4.T(0, 0, .405), M4.RY(Math.PI / 2 + (Reduced ? 0 : .35 * Math.Sin(t * 16))), M4.RZ(Reduced ? 0 : .3 * Math.Sin(t * 11)), M4.S(1.6, 1.6, 1.6)));
                if (st == "lift" && !Said && e > .3 && NearCam(C)) { Said = true; Tell("fkl1", "Житель ловит рыбу острогой при свете факела"); }   // «Житель впервые бил рыбу острогой при свете факела»
            }
            double by = land.StandY(Bx, Bz), bs = 1.3 * (st == "set" ? SStep(.2, .8, e) : sc); var bw = Wl(Bx, Bz);
            if (fall >= 0) Fish.Add(M4.Xyz(W0[0] + (bw[0] - W0[0]) * fall, W0[1] + (by + .1 - W0[1]) * fall + Math.Sin(Math.PI * fall) * .06, W0[2] + (bw[1] - W0[2]) * fall, fall * 4, f.Rot, 0, 1.5));
            for (int k = 0; k < Math.Min(2, Catch) && Fish.N < 3; k++) Fish.Add(M4.Xyz(bw[0] + (k != 0 ? .02 : -.015), by + .095 * bs / 1.3, bw[1] + (k != 0 ? -.01 : .012), 0, k * 1.3 + .4, Math.PI / 2, 1.4 * bs / 1.3));
            Basket.Add(M4.Xyz(bw[0], by, bw[1], 0, 0, 0, Math.Max(.001, bs)));
        }
    }
}
