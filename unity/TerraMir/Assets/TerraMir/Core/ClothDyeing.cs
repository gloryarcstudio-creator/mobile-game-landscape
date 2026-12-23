// Dyeing cloth in the yard (step U562), the prototype's updateKra335 (KRA, kraStart): when the rug beating may be, and not with it, on a
// yard (YardScene: x −.6…+.6, z −.4…+.32; a place with something tall toward the camera counts 6 worse). Three tubs at x .36, 0, −.36,
// z −.24 (blue, red, yellow), a drying rack behind them (z .3, the bar at .56), a board with three folded cloths at (−.52, −.22). States:
// go → set 1.2 s → work 27 s (three cloths, 9 s each) → admire 3 s → dry 40 s (the resident is free) → pack 1.2 s → off. A cloth is picked
// off the board with the pole (.6–1.3), carried to its tub (–2), dipped (–2.7), stirred (–4.6, it darkens), lifted (–5.5), left to drip
// (–6.3), carried to the rack (–7.3) and hung at 7.6. The hung cloths sway with the wind, drip more and more slowly, grow a puddle under
// them and lighten over 30 s. The first lift near the view goes in the chronicle, with a message. No sounds. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ClothDyeing : YardScene
    {
        const double VZ = -.24, FZ = .3, BAR = .56, T = 9, SX = -.52, SZ = -.22, LQ = .122;   // KRA_…: the tubs, the rack, a cloth's time, the board, the dye
        static readonly double[] VX = { .36, 0, -.36 };
        static readonly double[][] WET = { Evening.Lin(0x2f4f9e), Evening.Lin(0xb3383a), Evening.Lin(0xd9a823) }, DRY = { Evening.Lin(0x7593d0), Evening.Lin(0xe07a6a), Evening.Lin(0xf4d872) };
        static readonly double[] LINEN = Evening.Lin(0xeee4cc);
        public static readonly string[] STATES = { "off", "go", "set", "work", "admire", "dry", "pack" };
        protected override string Hook => "kra335";
        public readonly double[] Puddle = new double[3], Hung = { -1, -1, -1 }, Next1 = new double[3];   // the puddles; since each cloth was hung (−1: not yet), to its next drop
        public double Dp, G = 1;                       // to the next drop from the cloth on the pole; the size of the props
        public readonly Part Frame, Dye, Cloth, Hump, Stack, Pole, Drops, Puddles;
        sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, Fl; public int Pd; public double[] C; }
        readonly List<Drop> drops = new List<Drop>();
        public int Falling => drops.Count;

        public ClothDyeing(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 335) : base(land, lands, sites, folk, seed)
        {
            Cool = 150; Frame = NewPart("rs_kra_frame", 1, true); Dye = NewTinted("rs_kra_dye", 3, false); Cloth = NewTinted("rs_kra_cloth", 4, true); Hump = NewTinted("rs_kra_hump", 1, false);
            Stack = NewPart("rs_kra_stack", 3, false); Pole = NewPart("rs_kra_pole", 1, false); Drops = NewTinted("rs_kra_drop", 48, false); Puddles = NewTinted("rs_kra_puddle", 3, false, .6);
        }

        static readonly double[] LX = { -.6, -.3, 0, .3, .6 }, LZ = { -.4, -.05, .32 };
        protected override double Worse(double cx, double cz) => Clear(cx, cz) ? 0 : 6;
        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Seek(any, LX, LZ, SX + .03, SZ + .17)) return false;
            Dp = 0; G = 1; drops.Clear(); for (int q = 0; q < 3; q++) { Puddle[q] = 0; Hung[q] = -1; Next1[q] = 0; }
            return true;
        }
        protected override void End() { base.End(); drops.Clear(); }

        // a point of the frame in the world, y over the ground; a prop there, tilted a about x
        double[] L(double lx, double y, double lz) { var p = KnW(lx, lz, X + TerraMath.Wdx(X, Z), Z + TerraMath.Wdz(X, Z), Ry); return new[] { p[0], Gy + y, p[1] }; }
        double[] At3(double lx, double y, double lz, double a, double sx, double sy, double sz)
        {
            var p = L(lx * G, y * G, lz * G); return M4.Mul(M4.T(p[0], p[1], p[2]), M4.RY(Ry), M4.RX(a), M4.S(sx, Math.Max(.001, sy), sz));
        }
        void Drip(double lx, double y, double lz, double[] c, double fl, int pd, double vy, double sp)
        {
            if (drops.Count >= 48) drops.RemoveAt(0);
            double a = Rand() * 6.283, v = sp != 0 ? sp * (.5 + Rand() * .5) : 0; drops.Add(new Drop { X = lx, Y = y, Z = lz, Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v, Vy = vy, C = c, Fl = fl, Pd = pd });
        }
        static double Mix(double a, double b, double k) => a + (b - a) * k;

        public override void Update(double dt, double t)
        {
            bool who = St == "set" || St == "work" || St == "admire"; double[] hf = F != null ? Body(F, true) : null;   // the hand follows the resident as it was last drawn
            if (Walking(dt, "set", 1.2)) return;
            var f = F; if (who && (Gone || f.State != "idle")) { End(); return; }
            if (who) f.Wait = 99;
            double u0 = U, m = Reduced ? .4 : 1; U += dt; string st = St; double u = U, e = Math.Min(1, u / Dur);
            bool Past(double at) => st == "work" && u0 < at && u >= at;
            int k = st == "work" ? Math.Min(2, (int)Math.Floor(u / T)) : -1; double v = k >= 0 ? u - k * T : 0, vx = k >= 0 ? VX[k] : 0;
            double Ss(double a, double b) => SStep(a, b, v);

            // where the resident stands and what it faces (x, z of the frame), the pole's tip, the cloth on it (its length, 0: none), the lean, the heap in the dye
            double rx = SX + .03, rz = SZ + .17, fx = SX, fz = SZ, len = 0, lean = 0, hx = 0, hz = 0, hk = -1; double[] tip = null; bool dyed = false;
            const double PX = SX + .03, PZ = SZ + .17, AX = -.62, AZ = .02;
            if (st == "admire" || st == "dry" || st == "pack")
            {
                double q = st == "admire" ? SStep(0, 1.2, u) : 1; rx = Mix(VX[2] - .17, AX, q); rz = Mix(FZ - .17, AZ, q); fx = 0; fz = FZ;
            }
            else if (st == "work")
            {
                double bx = vx - .05, bz = VZ + .17, gx = vx - .17, gz = FZ - .17;   // behind the tub, at the rack
                if (v < 1.3)
                {
                    double q = Ss(0, .6); rx = Mix(k == 0 ? PX : VX[k - 1] - .17, PX, q); rz = Mix(k == 0 ? PZ : FZ - .17, PZ, q);
                    if (v > .45) { double y = v < .9 ? Mix(.4, .075, Ss(.5, .9)) : Mix(.075, .5, Ss(.9, 1.3)); tip = new[] { SX, y, SZ }; if (v >= .9) len = Math.Min(.36, y - .06); }
                }
                else if (v < 2) { double q = Ss(1.3, 2); rx = Mix(PX, bx, q); rz = Mix(PZ, bz, q); fx = vx; fz = VZ; tip = new[] { Mix(SX, vx, q), .5 + .02 * q, Mix(SZ, VZ, q) }; len = .36; }
                else if (v < 6.3)
                {
                    rx = bx; rz = bz; fx = vx; fz = VZ; lean = .12;
                    if (v < 2.7) { double y = Mix(.52, .1, Ss(2, 2.7)); tip = new[] { vx, y, VZ }; len = Math.Min(.36, y - LQ); }
                    else if (v < 4.6) { double a = (v - 2.7) * 5.5; tip = new[] { vx + .03 * Math.Cos(a), .1, VZ + .03 * Math.Sin(a) }; hx = vx - .028 * Math.Cos(a); hz = VZ - .028 * Math.Sin(a); hk = Ss(2.7, 4.4); lean = .12 + .04 * Math.Sin(a); }
                    else { double y = Mix(.1, .52, Ss(4.6, 5.5)), sh = v > 5.5 ? .012 * Math.Sin(v * 24) * (1 - Ss(5.5, 6.3)) * m : 0; tip = new[] { vx + sh, y, VZ }; len = Math.Min(.36, Math.Max(0, y - LQ)); dyed = true; }
                }
                else if (v < 7.7)
                {
                    double q = Ss(6.3, 7.3); rx = Mix(bx, gx, q); rz = Mix(bz, gz, q); fx = vx; fz = FZ; tip = new[] { Mix(vx, vx, q), Mix(.52, BAR, q) + .08 * Math.Sin(Math.PI * q), Mix(VZ, FZ, q) };
                    if (v < 7.6) { len = .36; dyed = true; }
                }
                else { rx = gx; rz = gz; if (v < 8.4) { fx = vx; fz = FZ; } else if (k == 2) { fx = 0; fz = FZ; } }
            }
            if (Past(k * T + .9)) Dp = 0;
            if (Past(k * T + 7.6)) { Hung[k] = 0; Next1[k] = 0; }
            for (int q = 0; q < 3; q++)
                if (Past(q * T + 2.35) && NearCam(C) && CamDist() < 38) Hiss(2400, 900, .28, .035, .6);
            for (int q = 0; q < 3; q++)
                if (Past(q * T + 2.35))
                    for (int j = 0; j < 6; j++) { double lx = VX[q] + (Rand() - .5) * .06, lz = VZ + (Rand() - .5) * .06, up = .7 + Rand() * .5; Drip(lx, LQ + .01, lz, WET[q], LQ, -1, up, .25); }
            if (who)
            {
                var p = In(rx, rz); if (st == "set") { double q = SStep(0, .6, e); f.X = Sx + (p[0] - Sx) * q; f.Z = Sz + (p[1] - Sz) * q; } else { f.X = p[0]; f.Z = p[1]; }
                var w = KnW(fx - rx, fz - rz, 0, 0, Ry); f.Rot += Wrap(Math.Atan2(w[0], w[1]) - f.Rot) * Math.Min(1, dt * 8); f.RotX += (lean - f.RotX) * Math.Min(1, dt * 8); f.SitY = 0;
            }
            if (st == "set" && e >= 1) { Next("work", 3 * T); Dp = 0; }
            else if (st == "work" && e >= 1) Next("admire", 3);
            else if (st == "admire" && e >= 1) { Free(.5, .8); F = null; Arr = false; Next("dry", 40); }
            else if (st == "dry" && e >= 1) Next("pack", 1.2);
            else if (st == "pack" && e >= 1) { End(); return; }

            G = Math.Max(.001, st == "set" ? SStep(.2, 1, e) : st == "pack" ? 1 - SStep(0, 1, e) : 1); Hide();
            Frame.Add(At3(0, 0, 0, 0, G, G, G)); for (int q = 0; q < 3; q++) Dye.Add(At3(VX[q], LQ, VZ, 0, G, 1, G), WET[q]);
            int left = st == "set" ? 3 : st == "work" ? 3 - k - (v >= .9 ? 1 : 0) : 0; for (int q = 0; q < left; q++) Stack.Add(At3(SX, .032 + .025 * q, SZ, 0, G, G, G));
            // the cloth on the pole: white until dipped, dark and wet after
            if (tip != null && len > .004)
            {
                Cloth.Add(At3(tip[0], tip[1], tip[2], 0, 1, len, 1), dyed ? WET[k] : LINEN);
                if (dyed && (Dp -= dt) <= 0) { Dp = .06 + Rand() * .05; Drip(tip[0] + (Rand() - .5) * .16, tip[1] - len, tip[2], WET[k], v < 6.3 ? LQ : .005, -1, 0, 0); }
            }
            for (int q = 0; q < 3; q++)
            {
                if (Hung[q] < 0) continue;
                double a = Hung[q] += dt, tilt = (.05 + .16 * Wind) * Math.Sin(t * 1.7 + q * 1.9) * m + .05 * Wind; Cloth.Add(At3(VX[q], BAR, FZ, tilt, G, .36 * G, G), Lerp(WET[q], DRY[q], SStep(0, 30, a)));
                if (a < 26 && (Next1[q] -= dt) <= 0) { Next1[q] = .16 + a * .045 + Rand() * .1; Drip(VX[q] + (Rand() - .5) * .16, BAR - .36 * Math.Cos(tilt), FZ + .36 * Math.Sin(tilt), WET[q], .005, q, 0, 0); }
            }
            if (hk >= 0) { var p = L(hx, LQ + .004, hz); Hump.Add(M4.Mul(M4.T(p[0], p[1], p[2]), M4.RY(Ry + v * 2), M4.S(.05, .018, .04)), Lerp(LINEN, WET[k], hk)); }
            // the pole from the right hand to the tip, or held upright
            if (who) { var h = At(hf, -.06, .25, .1); Pole.Add(M4.Stick(h, tip != null ? L(tip[0], tip[1], tip[2]) : new[] { h[0], h[1] + .3, h[2] }, .06)); }
            for (int q = drops.Count - 1; q >= 0; q--)
            {
                var p = drops[q]; p.Vy -= 6 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt;
                if (p.Y <= p.Fl && p.Vy < 0) { if (p.Pd >= 0) Puddle[p.Pd] = Math.Min(1, Puddle[p.Pd] + .035); drops.RemoveAt(q); }
            }
            foreach (var p in drops) Drops.Add(At3(p.X, p.Y, p.Z, 0, G, G, G), p.C);
            for (int q = 0; q < 3; q++) if (Puddle[q] > 0) { double r = (.035 + .085 * Puddle[q]) * G; Puddles.Add(At3(VX[q], .004, FZ + .02, 0, r, 1, r * .8), WET[q]); }
            if (Past(4.9) && !Said && NearCam(C) && CamDist() < 38) { Said = true; Tell("kra1", "Во дворе красят холсты: синий, красный, жёлтый"); }   // «Во дворе впервые красили холсты в синий, красный и жёлтый»
        }
    }
}
