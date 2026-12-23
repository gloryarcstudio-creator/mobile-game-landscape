// A stubborn donkey (step U564), the prototype's updateOsl317 (OSL, oslStart): in the summer by day (eve under .6), not in rain or a storm
// over .15, the camera within 44, on a yard (YardScene: a strip across the view, x −2.1…+1.5, z ±.2; +1.5 a resident within 1.5). All move
// along x: appear 1.2 s (the donkey grows .5 behind the resident at −1.3) → lead 3 s → balk 1 s (the donkey stops dead, the rope jerks
// the resident back) → pull 2.8 s (in tugs, the donkey leans back and shakes its head) → bray 1.8 s (the resident hops) → think 1.4 s →
// carrot 1.2 s (held out) → follow 3.6 s (the resident walks backwards, the donkey after the carrot) → eat 2.2 s (three bites) → leave
// 2 s (both go on, the donkey shrinks away) → off. The donkey's frame: front +z, the legs hang from y .2, the head from (0, .3, .11).
// The braying near the view goes in the chronicle, with a message. The sounds are not ported, the hooves' random is kept. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class StubbornDonkey : YardScene
    {
        public static readonly string[] STATES = { "off", "go", "appear", "lead", "balk", "pull", "bray", "think", "carrot", "follow", "eat", "leave" };
        static readonly double[] DURS = { 0, 0, 1.2, 3, 1, 2.8, 1.8, 1.4, 1.2, 3.6, 2.2, 2 };
        protected override string Hook => "osl317";
        public double Ph, Pdx, Amp;                    // the gait: its phase, where the donkey was, how much it walks
        public int Step;
        public readonly Part Trunk, Head, Legs, Tail, Rope, Carrot;

        public StubbornDonkey(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 317) : base(land, lands, sites, folk, seed)
        {
            Cool = 200; Trunk = NewPart("rs_osl_body", 1, true); Head = NewPart("rs_osl_head", 1, true); Legs = NewPart("rs_osl_leg", 4, true); Tail = NewPart("rs_osl_tail", 1, false);
            Rope = NewPart("rs_osl_rope", 2, false); Carrot = NewPart("rs_osl_carrot", 1, false);
        }

        public override bool Ok() => EveNow < .6 && !(Wet > .15) && CamDist() < 44;   // oslOk
        protected override double Patience => 60;
        protected override double Again => 25;
        protected override int Tries => 4;
        protected override double LookY => .2;
        protected override double Worse(double cx, double cz) => Crowd(cx, cz, 1.5) * 1.5;

        static readonly double[] LX = Strip(), LZ = { -.2, .2 };
        static double[] Strip() { var L = new System.Collections.Generic.List<double>(); for (double lx = -2.1; lx <= 1.51; lx += .3) L.Add(lx); return L.ToArray(); }
        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Seek(any, LX, LZ, -1.3, 0, .4)) return false;
            Ph = 0; Pdx = -1.8; Amp = 0; Step = 0; return true;
        }
        protected override void End() { Free(.4, .6); F = null; Arr = false; St = "off"; Cool = 360 + Rand() * 160; Hide(); }

        static readonly double[][] BRAY = { new[] { .06, 720, 560, .016, .3 }, new[] { .24, 300, 235, .018, .42 }, new[] { .5, 700, 540, .016, .3 }, new[] { .68, 290, 225, .018, .45 } };   // when, from, to, how loud, how long
        static readonly double[][] HIP = { new[] { -.04, .1 }, new[] { .04, .1 }, new[] { -.04, -.1 }, new[] { .04, -.1 } };

        public override void Update(double dt, double t)
        {
            var rf = F != null ? Body(F, true) : null;   // the hand follows the resident as it was last drawn
            if (Walking(dt, "appear", 1.2)) return;
            var f = F; if (Gone || f.State != "idle") { End(); return; }
            f.Wait = 99; U += dt; string st = St; double u = U, e = Math.Min(1, u / Dur), m = Reduced ? .4 : 1; bool near = NearCam(C) && CamDist() < 38;
            // along the strip: the resident, the donkey; fb: turned back to it; then the poses
            double rx = -1.3, ax = -1.8, fb = 0, lean = 0, tilt = 0, hop = 0, brace = 0, back = 0, nod = .1, shake = 0, grow = 1, carrot = 0, sag = .03, swish = 0, walk = 0;
            if (st == "appear") grow = SStep(0, .8, e);
            else if (st == "lead") { rx = -1.3 + 1.1 * e; ax = rx - .5; walk = 1; }
            else if (st == "balk")
            {
                ax = -.7; rx = -.2 + .12 * SStep(0, .3, e) - .08 * SStep(.3, .6, e); fb = SStep(.35, .8, e); brace = SStep(0, .25, e); nod = .1 + .35 * SStep(0, .4, e);
                sag = .03 * (1 - SStep(.2, .35, e)); walk = e < .3 ? 1 : 0; if (near && Due(.28 * Dur, dt)) Beep(240, .12, .012, "triangle", 170);
            }
            else if (st == "pull")
            {
                double p = Math.Pow(Math.Max(0, Math.Sin(u * 4.2)), 2); if (near && p > .9 && Math.Pow(Math.Max(0, Math.Sin((u - dt) * 4.2)), 2) <= .9) Beep(150, .18, .008, "sawtooth", 120);
                fb = 1; brace = 1; rx = -.16 + .025 * p; ax = -.7 + .015 * p; lean = -.2 - .14 * p; back = -.1 - .05 * p; nod = .35 + .06 * p;
                shake = e > .4 ? Math.Sin(u * 8) * .35 * m * SStep(.4, .5, e) : 0; sag = 0;
            }
            else if (st == "bray")
            {
                fb = 1; brace = 1 - SStep(.8, 1, e); ax = -.7; rx = -.16 + .06 * SStep(0, .2, e); hop = e < .22 ? Math.Sin(Math.PI * e / .22) * .06 : 0; lean = .1 * Math.Sin(Math.PI * Math.Min(1, e / .25));
                nod = .35 - 1.25 * SStep(0, .15, e) + 1.25 * SStep(.82, 1, e) - .1 * SStep(.82, 1, e); swish = 1; sag = .05;
                foreach (var b in BRAY) if (near && Due(b[0] * Dur, dt)) { Beep(b[1], b[4], b[3], "sawtooth", b[2]); Beep(b[1] * .5, b[4], b[3] * .45, "square", b[2] * .5); }
                if (!Said && near && e > .1) { Said = true; Tell("osl1", "Ослик упёрся: житель выманивает его морковкой"); }   // «Житель впервые уговаривал упрямого ослика»
            }
            else if (st == "think") { fb = 1; ax = -.7; rx = -.1; tilt = .2 * SStep(0, .25, e) * (1 - SStep(.8, 1, e)); nod = .3; sag = .05; }
            else if (st == "carrot") { fb = 1; ax = -.7; rx = -.1 - .11 * SStep(.2, 1, e); carrot = SStep(0, .4, e); nod = .3 - .35 * SStep(.3, 1, e); swish = SStep(.5, 1, e); sag = .06; }
            else if (st == "follow") { fb = 1; rx = -.21 + .9 * e; ax = rx - .49; carrot = 1; nod = -.05 + .04 * Math.Sin(u * 6) * m; swish = 1; sag = .06; walk = 1; }
            else if (st == "eat") { if (near && (Due(.28 * Dur, dt) || Due(.56 * Dur, dt) || Due(.84 * Dur, dt))) Hiss(2200, 1300, .13, .03, 1.4); fb = 1; rx = .69; ax = .2 + .06 * SStep(0, .3, e); carrot = 1 - Math.Min(3, Math.Floor(e / .28)) / 3; nod = .12 + .08 * Math.Sin(u * 9) * m * SStep(.3, .4, e); swish = 1; sag = .06; }
            else if (st == "leave") { fb = 1 - SStep(0, .25, e); rx = .69 + .55 * SStep(.15, 1, e); ax = Math.Max(.26, rx - .5); grow = 1 - SStep(.5, 1, e); sag = .04; walk = e > .15 ? 1 : 0; }

            var T = In(rx, 0); var w = KnW(1, 0, 0, 0, Ry); double y0 = Math.Atan2(w[0], w[1]), d = Wrap(y0 + Math.PI * fb - f.Rot);
            if (st == "appear") { double k = SStep(0, .5, e); f.X = Sx + (T[0] - Sx) * k; f.Z = Sz + (T[1] - Sz) * k; } else { f.X = T[0]; f.Z = T[1]; }
            f.Rot += st == "balk" || st == "leave" || st == "appear" ? d * Math.Min(1, dt * 10) : d; f.RotX += (lean * m - f.RotX) * Math.Min(1, dt * 12); f.RotZ += (tilt - f.RotZ) * Math.Min(1, dt * 10);
            f.SitY = hop + walk * Math.Abs(Math.Sin(u * 10 + f.Ph)) * .03 * m;
            if (st == "leave" && e >= 1) { End(); return; }

            // the donkey: the legs go by the distance moved and brace when it balks
            double moved = Math.Abs(ax - Pdx); Pdx = ax; Ph += moved / .045; Amp += ((moved > 1e-4 ? 1 : 0) - Amp) * Math.Min(1, dt * 6);
            int step = (int)Math.Floor(Ph / Math.PI); if (step != Step) { Step = step; if (near && Amp > .3) Beep(560 * (1 + Rand() * .1), .03, .004, "triangle", 400); }
            var D = Ground(In(ax, 0)); double dy = D[1] + (Amp > .1 ? Math.Abs(Math.Sin(Ph)) * .012 * Amp * m : 0) - .014 * brace; Hide();
            var body = M4.Yxz(D[0], dy, D[2], back * m, y0, 0, Math.Max(.001, grow)); Trunk.Add(body);
            for (int l = 0; l < 4; l++)
            {
                double swing = Math.Sin(Ph + (l == 0 || l == 3 ? 0 : Math.PI)) * .55 * Amp * m; Legs.Add(M4.Mul(body, M4.T(HIP[l][0], .2, HIP[l][1]), M4.RX(swing * (1 - brace) + (l < 2 ? -.45 : -.14) * brace)));
            }
            var head = M4.Mul(body, M4.T(0, .3, .11), M4.RY(shake), M4.RX(nod)); Head.Add(head);
            Tail.Add(M4.Mul(body, M4.T(0, .295, -.165), M4.RZ(swish * Math.Sin(t * 7) * .45 * m), M4.RX(.3 + (st == "bray" ? .5 * Math.Sin(Math.PI * e) : 0))));
            // the rope from the hand to the halter, sagging when slack
            if (grow > .05)
            {
                double[] a = At(rf, .07 * (1 - fb), .2 + .02 * fb, .12 * fb), b = At(head, 0, .11, .15), mid = Lerp(a, b, .5); double x = a[0] - b[0], y = a[1] - b[1], z = a[2] - b[2];
                mid[1] -= sag * Math.Min(1, Math.Sqrt(x * x + y * y + z * z) / .4); Rope.Add(M4.Rod(a, mid)); Rope.Add(M4.Rod(mid, b));
            }
            // the carrot in the hand; as it is eaten, at the donkey's mouth and shorter bite by bite
            if (carrot > .01) Carrot.Add(st == "eat" && carrot < .99 ? M4.Mul(head, M4.T(0, .075, .2), M4.RY(Math.PI / 2), M4.S(1, 1, carrot)) : M4.Mul(rf, M4.T(0, .23, .15 + .03 * carrot), M4.S(carrot, carrot, carrot)));
            if (e >= 1) { int q = Array.IndexOf(STATES, st) + 1; Next(STATES[q], DURS[q]); }
        }
    }
}
