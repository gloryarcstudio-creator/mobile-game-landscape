// A tug of war in the yard (step U569), the prototype's updateTug170 (KN, knStart, knMat): by day (eve under .5), not in rain or a storm over
// .15, the camera within 44, on a level strip across the view (x ±1.35, z ±.18) within 7 of it. Three a side when six can come, else two,
// at x ±.42, ±.74, ±1.06. States: go → set 1 s (each to its spot, the rope grows) → pull (each side heaves in its own rhythm; the rope moves
// off by M with the difference in strength, more and more after 6 s) → win once M is over .42 or after 14 s (3.2 s: the losers stumble in,
// the winners fall on their backs, get up and hop) → roll .6 s → off. A chalk line at the middle, a red ribbon on the rope. The first pull
// near the view goes in the chronicle, with a message. The sounds are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class TugOfWar : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "pull", "win", "roll" };
        static readonly double[] PX = { .42, .74, 1.06 };
        protected override string Hook => "tug170";
        public double M, V, Sa = 1, Sb = 1, Pa, Pb, Beat;   // the rope's offset and speed, the sides' strengths and rhythms, the heave's clock
        public int Win;                                // the side that wins, −1 or 1
        public readonly Part Rope, Ribbon, Line;

        public TugOfWar(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 170) : base(land, lands, sites, folk, seed)
        {
            Cool = 90; Rope = NewPart("rs_kn_rope", 1, true); Ribbon = NewPart("rs_kn_ribbon", 1, false); Line = NewPart("rs_kn_line", 1, false);
        }

        public override bool Ok() => EveNow < .5 && base.Ok();
        protected override bool Choosy => false;
        protected override double Again => 25;
        protected override double Called() => 200 + Rand() * 120;
        static readonly double[] LX = Strip(), LZ = { -.18, .18 };
        static double[] Strip() { var L = new List<double>(); for (double lx = -1.35; lx <= 1.36; lx += .27) L.Add(lx); return L.ToArray(); }

        static int Side(int q) => q % 2 == 0 ? -1 : 1;   // the q-th resident: the sides by turns, from the middle outward
        static double Px(int q) => Side(q) * PX[q / 2];
        static double Pz(int q) => (q / 2 % 2 != 0 ? .07 : -.07) * Side(q);

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var L = Patches(any, LX, LZ, .3);
            for (int s = 0; s < Math.Min(4, L.Count); s++)
                for (int n = 6; n >= 4; n -= 2)
                {
                    double[] sx = new double[n], sz = new double[n]; for (int q = 0; q < n; q++) { sx[q] = Px(q); sz[q] = Pz(q); }
                    if (!Take(L[s], sx, sz, n, 10)) continue;
                    M = 0; V = 0; Sa = .8 + Rand() * .4; Sb = .8 + Rand() * .4; Pa = Rand() * 6; Pb = Rand() * 6; Win = 0; Beat = 0; return true;
                }
            return false;
        }
        protected override void End() { Dismiss(.6, 1); St = "off"; Hide(); }

        // knMat: a prop at a point of the frame, stretched along x
        double[] Lay(double lx, double ly, double sx = 1) { var w = Wl(X, Z); return M4.Mul(M4.T(w[0], Gy, w[1]), M4.RY(Ry), M4.T(lx, ly, 0), M4.S(sx, 1, 1)); }

        public override void Update(double dt, double t)
        {
            if (Meeting(dt, "set", 1)) return;
            if (Broken) { End(); return; }
            foreach (var f in Band) f.Wait = 99;
            U += dt; bool near = NearCam(C); double ha = Math.Pow(Math.Max(0, Math.Sin(t * 5.7 + Pa)), 2), hb = Math.Pow(Math.Max(0, Math.Sin(t * 5.7 + Pb)), 2), la = 0, lb = 0, rope = 1, high = .2, slide = .25;
            if (St == "set") { rope = Math.Min(1, U); la = lb = -.1 * rope; if (U >= 1) Next("pull", 14); }
            else if (St == "pull")
            {
                double d = Sa - Sb; if (U > 6) d += (d >= 0 ? 1 : -1) * .04 * (U - 6);
                double to = .25 * d + .09 * (hb - ha); V += (to - V) * Math.Min(1, dt * 3); M = Math.Max(-.6, Math.Min(.6, M + V * dt)); la = -.28 - .12 * ha; lb = -.28 - .12 * hb;
                if ((Beat -= dt) <= 0) { Beat = 1.1; if (near && CamDist() < 36) Beep(150 + Rand() * 20, .09, .008, "square", 110); }
                if (!Said && near && U > 1.5) { Said = true; Tell("tug1", "Жители перетягивают канат: кто перетянет через черту?"); }   // «Жители впервые перетягивали канат»
                if (Math.Abs(M) > .42 || U > 14) { Win = M >= 0 ? 1 : -1; Next("win", 3.2); if (near && CamDist() < 36) { Beep(520, .14, .012, "triangle", 700); Beep(660, .16, .012, "triangle", 880, .14); Beep(880, .22, .01, "triangle", 1050, .3); } }
            }
            else if (St == "win") { M += Win * Math.Max(0, .35 - U) * dt * 1.4; high = .2 - .18 * Math.Min(1, U / .5); slide = .35; if (U >= 3.2) Next("roll", .6); }
            else if (St == "roll") { rope = Math.Max(0, 1 - U / .6); high = .02; if (U >= .6) { End(); Cool = 200 + Rand() * 120; return; } }

            for (int q = 0; q < Band.Count; q++)
            {
                var f = Band[q]; int sd = Side(q); double lx = Px(q) + M, rx = sd < 0 ? la : lb, sy = 0;
                if (St == "win" && Win == sd)   // on their backs, up again and hopping
                {
                    rx = U < .3 ? -.3 - .85 * (U / .3) : U < 1.1 ? -1.15 : U < 1.6 ? -1.15 * (1 - (U - 1.1) / .5) : 0; if (U > 1.6 && !Reduced) sy = Math.Abs(Math.Sin((U - 1.6) * 7)) * .11;
                    lx += sd * Math.Min(.12, U * .4);
                }
                else if (St == "win") { rx = U < .6 ? .38 * Math.Sin(Math.PI * U / .6) : 0; lx -= sd * Math.Min(.3, U * .6); }
                else if (St == "roll") rx = 0;
                var p = In(lx, Pz(q)); f.X += (p[0] - f.X) * slide; f.Z += (p[1] - f.Z) * slide; var w = KnW(sd < 0 ? 2 : -2, 0, 0, 0, Ry); f.Rot = Math.Atan2(w[0], w[1]); f.RotX = Reduced ? rx * .5 : rx; f.SitY = sy;
            }
            Hide(); if (rope > .01) { Rope.Add(Lay(M, high, 2 * (PX[2] + .14) * rope)); Ribbon.Add(Lay(M, high - .012)); }
            Line.Add(Lay(0, 0));
        }
    }
}
