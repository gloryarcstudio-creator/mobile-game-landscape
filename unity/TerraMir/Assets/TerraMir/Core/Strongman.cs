// A strongman in the yard (step U563), the prototype's updateSlc342 (SLC, slcStart, slcPose): when the rug beating may be, and with no
// other yard scene, on a yard (YardScene: x −.45…+.45, z −.3…+.3; a place with something tall toward the camera counts 6 worse). The
// resident stands at (0, .05) facing the camera; the props are placed in the resident's own frame (x across, y over the ground, z
// ahead): two kettlebells by the feet at x ∓.21, the barbell at z .19. States: go → set 1.2 s → show 16 s → pack 1.2 s → off. The show:
// flexes (to 1.4), takes the right kettlebell (2.4), presses it three times (5.4), tosses it with a turn and catches it (5.6–6.44), puts
// it down (7.6), squats to the barbell (8.6), cleans it to the chest (9.4), stands (10.2), jerks it up (10.8), holds it wobbling (13.2),
// drops it (.33 s, a small bounce, dust) and flexes again (14–16). Two sleeves run from the shoulders to the hands. The jerk near the
// view goes in the chronicle, with a message. The sounds are not ported. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Strongman : YardScene
    {
        const double SHOW = 16, SZ = .05, KX = -.21, KY = .05, KZ = .05, BY = .075, BZ = .19;   // SLC_SH, SLC_Z, SLC_KB, SLC_BAR
        public static readonly string[] STATES = { "off", "go", "set", "show", "pack" };
        protected override string Hook => "slc342";
        public int Lifts;
        public readonly Part Bar, Bells, Arms, Dust;
        sealed class Puff { public double X, Y, Z, T, Vx, Vy, Vz, S; }
        readonly List<Puff> puffs = new List<Puff>();
        public int Puffs => puffs.Count;

        public Strongman(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 342) : base(land, lands, sites, folk, seed)
        {
            Cool = 240; Bar = NewPart("rs_slc_bar", 1, true); Bells = NewPart("rs_slc_bell", 2, true); Arms = NewTinted("rs_slc_arm", 2, false); Dust = NewPart("rs_slc_puff", 24, false, 0xcfc2a4, .45);
        }

        static readonly double[] LX = { -.45, -.2, 0, .2, .45 }, LZ = { -.3, 0, .3 };
        protected override double Worse(double cx, double cz) => Clear(cx, cz) ? 0 : 6;
        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Seek(any, LX, LZ, 0, SZ)) return false;
            puffs.Clear(); return true;
        }
        protected override void End() { base.End(); puffs.Clear(); }

        // slcPose at s into the show: how low, the lean, the turn, the hop, the hands (right, left), the right kettlebell (Bell: in the air, null: on the grass, unless Held) and its spin, the barbell and its roll
        public sealed class Pose { public double Sit, Lean, Yaw, Hop, Spin, Roll; public double[] R, L, Bell, Bar = { 0, BY, BZ }; public bool Held; }
        static double[] V(double x, double y, double z) => new[] { x, y, z };
        public static Pose At(double s, double m)
        {
            double[] RR = V(-.1, .15, .04), RL = V(.1, .15, .04), KB = V(KX, KY + .065, KZ), RK = V(-.11, .3, .07); var p = new Pose { R = RR, L = RL };
            void Flex(double a, double b)
            {
                double k = SStep(a, a + .3, s) * (1 - SStep(b - .3, b, s)); p.R = Lerp(RR, V(-.18, .36, 0), k); p.L = Lerp(RL, V(.18, .36, 0), k);
                p.Lean = -.05 * k; p.Hop = k * Math.Abs(Math.Sin(s * 6)) * .02 * m; p.Yaw = k * Math.Sin(s * 1.7) * .35 * m;
            }
            if (s < 1.4) Flex(0, 1.4);
            else if (s < 2.4)
            {
                double k1 = SStep(1.4, 1.8, s), k2 = SStep(2, 2.4, s); p.Lean = .3 * k1 * (1 - k2); p.Sit = -.05 * k1 * (1 - k2);
                p.R = s < 2 ? Lerp(RR, KB, k1) : Lerp(KB, RK, k2); p.Held = s >= 1.8;
            }
            else if (s < 5.4) { double q = (s - 2.4) % 1, k = SStep(0, .4, q) * (1 - SStep(.55, .95, q)); p.R = Lerp(RK, V(-.08, .58, .02), k); p.Lean = -.04 * k; p.Held = true; }
            else if (s < 7.6)
            {
                p.Held = true;
                if (s < 5.6) { double k = SStep(5.4, 5.6, s); p.Sit = -.04 * k; p.R = Lerp(RK, V(-.1, .26, .07), k); }
                else if (s < 5.8) { double k = SStep(5.6, 5.8, s); p.Sit = -.04 * (1 - k); p.R = Lerp(V(-.1, .26, .07), V(-.1, .5, .05), k); }
                else if (s < 6.44) { double q = s - 5.8; p.R = V(-.1, .48, .05); p.Held = false; p.Bell = V(-.1, .5 + 3.13 * q - 4.9 * q * q, .05); p.Spin = Math.PI * 2 * SStep(0, .64, q); }
                else if (s < 6.7) { double k = SStep(6.44, 6.7, s); p.R = Lerp(V(-.1, .48, .05), V(-.1, .36, .06), k); p.Sit = -.03 * Math.Sin(Math.PI * k); }
                else if (s < 7.2) { double k = SStep(6.7, 7.2, s); p.R = Lerp(V(-.1, .36, .06), KB, k); p.Lean = .3 * k; p.Sit = -.05 * k; }
                else { double k = SStep(7.2, 7.6, s); p.Held = false; p.R = Lerp(KB, RR, k); p.Lean = .3 * (1 - k); p.Sit = -.05 * (1 - k); }
            }
            else if (s < 8.6) { double k = SStep(7.6, 8.4, s); p.Sit = -.085 * k; p.Lean = .3 * k; p.R = Lerp(RR, V(-.12, BY, BZ), k); p.L = Lerp(RL, V(.12, BY, BZ), k); }
            else if (s < 13.2)
            {
                double sit = 0, lean = 0; double[] bar;
                if (s < 9.4) { double k = SStep(8.6, 9.3, s); sit = -.085 + .025 * k; lean = .3 - .25 * k; bar = Lerp(V(0, BY, BZ), V(0, .33 + sit, .11), k); }
                else if (s < 10.2) { double k = SStep(9.4, 10.1, s); sit = -.06 * (1 - k); lean = .05 * (1 - k); bar = V(0, .33 + sit, .11); }
                else if (s < 10.45) { double k = Math.Sin(Math.PI * SStep(10.2, 10.45, s) * .5); sit = -.035 * k; bar = V(0, .33 + sit, .11); }
                else if (s < 10.8) { double k = SStep(10.45, 10.8, s); sit = -.035 * (1 - k); bar = Lerp(V(0, .295, .11), V(0, .62, .03), k); }
                else { bar = V(0, .62 + .008 * Math.Sin(s * 9) * m, .03); p.Roll = .07 * Math.Sin((s - 10.8) * 2.3) * m; lean = -.03; p.Hop = Math.Abs(Math.Sin(s * 13)) * .004 * m; }
                p.Sit = sit; p.Lean = lean; p.Bar = bar; p.R = V(bar[0] - .12, bar[1], bar[2]); p.L = V(bar[0] + .12, bar[1], bar[2]);
            }
            else if (s < 14)
            {
                double q = s - 13.2, k = SStep(13.2, 13.6, s); p.R = Lerp(V(-.12, .62, .03), V(-.16, .42, .07), k); p.L = Lerp(V(.12, .62, .03), V(.16, .42, .07), k);
                double y = q < .333 ? .62 - 4.9 * q * q : BY + Math.Max(0, .04 * Math.Sin(Math.PI * (q - .333) / .18) * (q < .513 ? 1 : 0));
                p.Bar = V(0, Math.Max(BY, y), .03 + (BZ - .03) * Math.Min(1, q / .333)); p.Roll = .07 * Math.Sin(2.4 * 2.3) * Math.Max(0, 1 - q / .333) * m;
            }
            else Flex(14, 16);
            return p;
        }

        public override void Update(double dt, double t)
        {
            double gx = 0, gy = 0, gz = 0; if (F != null) Folk.Drawn(F, out gx, out gy, out gz);   // where the resident was last drawn: the shoulders hang there
            if (Walking(dt, "set", 1.2)) return;
            var f = F; if (Gone || f.State != "idle") { End(); return; }
            f.Wait = 99; double u0 = U, m = Reduced ? .4 : 1; U += dt; string st = St; double u = U, e = Math.Min(1, u / Dur), s = st == "show" ? u : -1;
            bool Past(double at) => st == "show" && u0 < at && u >= at;
            var P = At(s, m); var spot = In(0, SZ);
            if (st == "set") { double k = SStep(0, .6, e); f.X = Sx + (spot[0] - Sx) * k; f.Z = Sz + (spot[1] - Sz) * k; } else { f.X = spot[0]; f.Z = spot[1]; }
            var w = KnW(0, -1, 0, 0, Ry); f.Rot += Wrap(Math.Atan2(w[0], w[1]) + P.Yaw - f.Rot) * Math.Min(1, dt * 8); f.RotX += (P.Lean - f.RotX) * Math.Min(1, dt * 10); f.SitY = P.Sit + P.Hop;
            if (st == "set" && e >= 1) Next("show", SHOW); else if (st == "show" && e >= 1) Next("pack", 1.2); else if (st == "pack" && e >= 1) { End(); return; }
            double g = Math.Max(.001, st == "set" ? SStep(.2, 1, e) : st == "pack" ? 1 - SStep(0, 1, e) : 1), ox = TerraMath.Wdx(f.X, f.Z), oz = TerraMath.Wdz(f.X, f.Z), y0 = land.StandY(f.X, f.Z), ry = f.Rot, cr = Math.Cos(ry), sr = Math.Sin(ry);
            double[] Wp(double[] q) => V(f.X + q[0] * cr + q[2] * sr + ox, y0 + q[1], f.Z - q[0] * sr + q[2] * cr + oz);
            double[] Prop(double[] q, double a, double b, double c) { var p = Wp(q); return M4.Yxz(p[0], p[1], p[2], a, b, c, g); }
            Hide(); Bar.Add(Prop(P.Bar, 0, ry, P.Roll));
            double up = SStep(.2, .32, P.R[1]);
            Bells.Add(Prop(P.Held ? V(P.R[0], P.R[1] - .065 + .085 * up, P.R[2] - .035 * up) : P.Bell ?? V(KX, KY, KZ), P.Spin, ry, 0)); Bells.Add(Prop(V(-KX, KY, KZ), 0, ry + .6, 0));
            if (st == "show" || st == "set" && e > .5 || st == "pack" && e < .6)
            {
                var body = M4.Yxz(gx, gy, gz, f.RotX, ry, 0); var col = Evening.Lin(f.Col);
                Arms.Add(M4.Stick(At(body, -.075, .27, .02), Wp(P.R)), col); Arms.Add(M4.Stick(At(body, .075, .27, .02), Wp(P.L)), col);
            }
            bool near = NearCam(C) && CamDist() < 38; if (near && Past(6.44)) Beep(430, .06, .02, "square", 260); if (near && Past(7.2)) Beep(150, .08, .025, "triangle", 95);
            if (Past(13.2 + .333))
            {
                Lifts++; if (near) { Hiss(520, 180, .22, .07, .8); Beep(82, .2, .055, "triangle", 48); }
                for (int k = 0; k < 12; k++)
                {
                    if (puffs.Count >= 24) puffs.RemoveAt(0);
                    int sd = k % 2 != 0 ? 1 : -1; var b = Wp(V(sd * .27, .03, BZ)); var d = new Puff { X = b[0], Y = b[1], Z = b[2], T = -k * .012 };
                    d.Vx = cr * sd * (.15 + Rand() * .2) + (Rand() - .5) * .2 + Math.Sin(WindA()) * Wind * .1; d.Vy = .06 + Rand() * .1;
                    d.Vz = -sr * sd * (.15 + Rand() * .2) + (Rand() - .5) * .2 + Math.Cos(WindA()) * Wind * .1; d.S = .03 + Rand() * .025; puffs.Add(d);
                }
            }
            for (int k = puffs.Count - 1; k >= 0; k--)
            {
                var p = puffs[k]; p.T += dt; if (p.T > 1.3) { puffs.RemoveAt(k); continue; }
                if (p.T > 0) { p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Z += p.Vz * dt; p.Vx *= 1 - dt * 1.2; p.Vz *= 1 - dt * 1.2; p.Vy *= 1 - dt * 1.5; }
            }
            foreach (var p in puffs) { if (p.T < 0) continue; double k = p.T / 1.3; Dust.Add(M4.Xyz(p.X, p.Y, p.Z, 0, 0, 0, Math.Max(.001, p.S * (1 + 2 * k) * (1 - SStep(.6, 1, k))))); }
            if (Past(11.2) && !Said && NearCam(C) && CamDist() < 38) { Said = true; Tell("slc1", "Силач поднял штангу над головой"); }   // «Во дворе впервые выступал силач: жал гирю и поднимал штангу»
        }
    }
}
