// Beating a rug in the yard (step U561), the prototype's updatePol333 (POL, polStart, polSwing): in the summer before dusk (eve under .7),
// not in rain or a storm over .15, the camera within 44, on a yard (YardScene: x −.55…+.55, z −.5…+.15). A striped rug hangs on a rack
// (the bar at .5) facing the camera; the resident stands aside at (−.44, −.2) and faces the point (−.12, 0). States: go → set 1.2 s (the
// props grow) → beat 18.6 s → pack 1.2 s → off. Three bouts of seven blows .62 s apart begin at .6, 6.8 and 13; the beater winds up from
// .4 to −.3 and strikes to 1.75, the rug sways after each blow and 6, 4 or 2 puffs of dust (by the bout) drift off with the wind for
// 1.4 s. The first blows near the view go in the chronicle, with a message. The sounds are not ported. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class RugBeating : YardScene
    {
        const double BEAT = 18.6, BX = -.44, BZ = -.2, GAP = .62;   // POL_SH, POL_X, POL_Z
        public static readonly string[] STATES = { "off", "go", "set", "beat", "pack" };
        protected override string Hook => "pol333";
        public readonly Part Rack, Rug, Beater, Dust;
        sealed class Puff { public double X, Y, Z, T, Vx, Vy, Vz, S; }
        readonly List<Puff> puffs = new List<Puff>();
        public int Puffs => puffs.Count;

        public RugBeating(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 333) : base(land, lands, sites, folk, seed)
        {
            Cool = 200; Rack = NewPart("rs_pol_rack", 1, true); Rug = NewPart("rs_pol_rug", 1, true); Beater = NewPart("rs_pol_beater", 1, false); Dust = NewPart("rs_pol_puff", 40, false, 0xd9ccb2, .42);
        }

        static readonly double[] LX = { -.55, -.25, 0, .25, .55 }, LZ = { -.5, -.2, .15 };
        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Seek(any, LX, LZ, BX, BZ)) return false;
            puffs.Clear(); return true;
        }
        protected override void End() { base.End(); puffs.Clear(); }

        static double Hit(int q) => .6 + q / 7 * 6.2 + q % 7 * GAP;   // POL_HITS
        // the beater's angle s into the beating: at rest .4, wound up −.3, 1.75 at each hit
        public static double Swing(double s)
        {
            for (int k = 0; k < 3; k++)
            {
                double st = .6 + k * 6.2; if (s < st - GAP || s >= st + 6 * GAP + .4) continue;
                double q = (s - (st - GAP)) / GAP, n = Math.Floor(q), fr = q - n, a = n == 0 ? .4 : 1.75;
                if (n >= 7) return 1.75 + (.4 - 1.75) * SStep(0, .4, s - (st + 6 * GAP));
                if (fr < .55) return a + (-.3 - a) * SStep(0, .55, fr);
                double e = (fr - .55) / .45; return -.3 + 2.05 * e * e;
            }
            return .4;
        }

        public override void Update(double dt, double t)
        {
            var hf = F != null ? Body(F, true) : null;   // the hand follows the resident as it was last drawn
            if (Walking(dt, "set", 1.2)) return;
            var f = F; if (Gone || f.State != "idle") { End(); return; }
            f.Wait = 99; double u0 = U, m = Reduced ? .4 : 1; U += dt; string st = St; double u = U, e = Math.Min(1, u / Dur), s = st == "beat" ? u : -1;
            bool Past(double at) => st == "beat" && u0 < at && u >= at;
            double sw = s >= 0 ? Swing(s) : .4, blow = Math.Max(0, (sw - .4) / 1.35);
            if (st == "set") { var p = In(BX, BZ); double k = SStep(0, .6, e); f.X = Sx + (p[0] - Sx) * k; f.Z = Sz + (p[1] - Sz) * k; }
            var w = KnW(-.12 - BX, 0 - BZ, 0, 0, Ry); f.Rot += Wrap(Math.Atan2(w[0], w[1]) - f.Rot) * Math.Min(1, dt * 8);
            f.RotX += ((s >= 0 ? .04 + .1 * blow - .04 * Math.Max(0, -sw) : 0) - f.RotX) * Math.Min(1, dt * 10); f.SitY = 0;
            if (st == "set" && e >= 1) Next("beat", BEAT); else if (st == "beat" && e >= 1) Next("pack", 1.2); else if (st == "pack" && e >= 1) { End(); return; }
            double g = Math.Max(.001, st == "set" ? SStep(.2, 1, e) : st == "pack" ? 1 - SStep(0, 1, e) : 1), wx = TerraMath.Wdx(X, Z), wz = TerraMath.Wdz(X, Z), last = -9;
            Hide(); Rack.Add(M4.Yxz(X + wx, Gy, Z + wz, 0, Ry, 0, g));
            if (s >= 0) for (int q = 0; q < 21; q++) if (Hit(q) <= s) last = Hit(q);
            double ts = s - last, sway = last > -9 ? .16 * Math.Exp(-4 * ts) * Math.Sin(ts * 11) * m : 0;
            Rug.Add(M4.Mul(M4.T(X + wx, Gy + .5 * g, Z + wz), M4.RY(Ry), M4.RX(-sway), M4.S(g, g * (st == "set" ? SStep(.4, 1, e) : 1) + .001, g)));
            if (!(st == "set" && e < .5)) Beater.Add(M4.Mul(hf, M4.T(-.09, .25, .1), M4.RX(sw), M4.S(g, g, g)));
            for (int q = 0; q < 21; q++)
            {
                if (!Past(Hit(q))) continue;
                if (NearCam(C) && CamDist() < 38) { Hiss(900, 300, .12, .05, .8); Beep(140, .08, .03, "triangle", 90); }
                for (int k = 0; k < (q < 7 ? 6 : q < 14 ? 4 : 2); k++)
                {
                    if (puffs.Count >= 40) puffs.RemoveAt(0);
                    double lx = -.28 + Rand() * .32, ly = .22 + Rand() * .2; double[] p = In(lx, -.05), o = KnW(0, -1, 0, 0, Ry); var d = new Puff { X = p[0] + wx, Y = Gy + ly, Z = p[1] + wz, T = -k * .03 };
                    d.Vx = o[0] * (.12 + Rand() * .12) + (Rand() - .5) * .1 + Math.Sin(WindA()) * Wind * .12; d.Vy = .05 + Rand() * .08;
                    d.Vz = o[1] * (.12 + Rand() * .12) + (Rand() - .5) * .1 + Math.Cos(WindA()) * Wind * .12; d.S = .035 + Rand() * .025; puffs.Add(d);
                }
            }
            for (int k = puffs.Count - 1; k >= 0; k--)
            {
                var p = puffs[k]; p.T += dt; if (p.T > 1.4) { puffs.RemoveAt(k); continue; }
                if (p.T > 0) { p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Z += p.Vz * dt; p.Vx *= 1 - dt * .8; p.Vz *= 1 - dt * .8; }
            }
            foreach (var p in puffs) { if (p.T < 0) continue; double k = p.T / 1.4; Dust.Add(M4.Xyz(p.X, p.Y, p.Z, 0, 0, 0, Math.Max(.001, p.S * (1 + 2.2 * k) * (1 - SStep(.65, 1, k))))); }
            if (Past(1.3) && !Said && NearCam(C) && CamDist() < 38) { Said = true; Tell("pol1", "Во дворе выбивают половик: пыль летит облачками"); }   // «Во дворе впервые выбивали полосатый половик»
        }
    }
}
