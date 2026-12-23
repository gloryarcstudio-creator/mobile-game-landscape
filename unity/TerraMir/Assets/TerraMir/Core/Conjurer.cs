// A conjurer in the yard (step U566), the prototype's updateFks322 (FKS, fksStart, fksDove): a yard scene for three or four residents on a
// patch 1.5 × .85. The conjurer (0, .26) faces the camera behind a table with a hat, the others look at the table. States: go → set 1.2 s
// (each to its spot, the table grows) → show 11.4 s → pack 1 s → off. The show by its clock S: the wand waves to 1.6 (sparks from its tip) →
// a chain of seven scarves out of the hat to 4.6, held to 5.2, gone in puffs → the wand again 5.4–6.8 → at 6.8 a dove bursts out of the
// hat, circles up round the table and flies away; the others hop to 9, the conjurer bows. The scarves, the sparks' two colours and the
// puffs face the camera or are round. From S 2 near the view it goes in the chronicle, with a message. No sounds. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Conjurer : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "show", "pack" };
        public static readonly double[] SX = { 0, -.62, .62, .42 }, SZ = { .26, -.04, -.04, -.44 };
        const double SHOW = 11.4;
        static readonly int[] SCARVES = { 0xe8333a, 0xf59a22, 0xf6d530, 0x3fb04a, 0x2f86e6, 0x8a4fd0, 0xec5aa8 };
        static readonly double[][] DYE = Array.ConvertAll(SCARVES, Evening.Lin); static readonly double[] GOLD = Evening.Lin(0xffd84a), PALE = Evening.Lin(0xfff6c8);
        protected override string Hook => "fks322";
        public readonly Part Table, Hat, Wand, Scarf, Dove, WingR, WingL, Spark, Glint, Puff;
        sealed class Bit { public double X, Y, Z, T, Ph, Dx, Dz; }
        readonly List<Bit> sparks = new List<Bit>(), puffs = new List<Bit>();
        public int Sparks => sparks.Count;
        public int Puffs => puffs.Count;
        public double SpT;                             // to the next spark

        public Conjurer(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 322) : base(land, lands, sites, folk, seed)
        {
            Cool = 200; Table = NewPart("rs_fks_table", 1, true); Hat = NewPart("rs_fks_hat", 1, true); Wand = NewPart("rs_fks_wand", 1, false); Scarf = NewSheet("rs_fks_scarf", 7);
            Dove = NewPart("rs_fks_dove", 1, true); WingR = NewPart("rs_fks_wingr", 1, true); WingL = NewPart("rs_fks_wingl", 1, true);
            Spark = NewSheet("rs_fks_spark", 16); Glint = NewSheet("rs_fks_core", 16); Puff = NewPart("rs_fks_puff", 9, false, 0xf4f2f6, .8);
        }

        protected override double LookY => .2;
        static readonly double[] LX = { -.75, -.4, 0, .4, .75 }, LZ = { -.5, -.2, .1, .35 };
        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Muster(any, LX, LZ, SX, SZ, 3, 9)) return false;
            sparks.Clear(); puffs.Clear(); return true;
        }
        protected override void End() { Dismiss(.5, .8); St = "off"; Cool = 360 + Rand() * 200; sparks.Clear(); puffs.Clear(); Hide(); }

        // fksDove: where the dove is tau after it comes out, and how big
        static readonly double[] CLAPS = { 7.05, 7.3, 7.55, 7.85, 8.15, 8.5 };
        double Fly(double tau, double[] o)
        {
            double hy = Gy + .265, a0 = Ry + .6, turn = Math.PI * 2 * 1.15;
            if (tau < .45) { double q = tau / .45; o[0] = X; o[1] = hy + .45 * (1 - (1 - q) * (1 - q)); o[2] = Z; return 1; }
            if (tau < 3.6) { double q = (tau - .45) / 3.15, b = a0 + q * Math.PI * 2 * 1.15, r = .62 * SStep(0, .22, q); o[0] = X + Math.Sin(b) * r; o[1] = hy + .45 + .85 * q; o[2] = Z + Math.Cos(b) * r; return 1; }
            double k = Math.Min(1, (tau - 3.6) / 1.6), a = a0 + turn, d = 1.9 * k;
            o[0] = X + Math.Sin(a) * .62 + Math.Cos(a) * d; o[1] = hy + 1.3 + .55 * k; o[2] = Z + Math.Cos(a) * .62 - Math.Sin(a) * d; return 1 - SStep(.55, 1, k);
        }

        public override void Update(double dt, double t)
        {
            if (Meeting(dt, "set", 1.2)) return;
            if (Broken) { End(); return; }
            foreach (var f in Band) f.Wait = 99;
            var hand = Body(Band[0], true); double m = Reduced ? .4 : 1, u0 = U; U += dt;   // the props follow the conjurer as it was last drawn
            string st = St; double u = U, e = Math.Min(1, u / Dur), s = st == "show" ? u : st == "pack" ? SHOW + u : -1; bool At0(double te) => st == "show" && u0 < te && u >= te;

            // the residents: to their spots; the conjurer faces the camera, the others the table; they lean in, hop at the dove, the conjurer bows
            double slide = st == "set" ? SStep(0, .6, e) : 0;
            for (int q = 0; q < Band.Count; q++)
            {
                var f = Band[q]; if (st == "set") { var p = In(SX[q], SZ[q]); f.X = Ax[q] + (p[0] - Ax[q]) * slide; f.Z = Az[q] + (p[1] - Az[q]) * slide; }
                var fw = q != 0 ? KnW(-SX[q], -SZ[q], 0, 0, Ry) : KnW(0, -1, 0, 0, Ry); f.Rot += Wrap(Math.Atan2(fw[0], fw[1]) - f.Rot) * Math.Min(1, dt * 8);
                double rx = 0, hop = 0;
                if (s >= 0 && s < SHOW)
                {
                    if (q == 0) rx = (s < 1.7 || s > 5.3 && s < 6.9 ? .12 : s < 5.2 ? -.1 * SStep(1.6, 2.4, s) : 0) * (1 - SStep(9.2, 9.4, s)) + .55 * Math.Sin(Math.PI * SStep(9.4, 11, s));
                    else { rx = .1; hop = s > 6.9 && s < 9 ? Math.Abs(Math.Sin((s - 6.9) * 8 + q * 1.1)) * .085 * (1 - SStep(8.5, 9, s)) : s > 2.3 && s < 2.9 ? Math.Sin((s - 2.3) / .6 * Math.PI) * .04 : 0; }
                }
                f.RotX += (rx - f.RotX) * Math.Min(1, dt * 8); f.SitY = hop * m;
            }
            if (st == "set" && e >= 1) Next("show", SHOW); else if (st == "show" && e >= 1) Next("pack", 1); else if (st == "pack" && e >= 1) { End(); return; }

            Hide(); double g = Math.Max(.001, st == "set" ? SStep(.2, 1, e) : st == "pack" ? 1 - SStep(0, 1, e) : 1); var c = Wl(X, Z); double gx = c[0], gz = c[1]; var cam = CamQ();
            // the table and the hat, which shakes before the dove
            Table.Add(M4.Xyz(gx, Gy, gz, 0, Ry, 0, g)); double jig = s > 6.6 && s < 7.1 ? Math.Sin((s - 6.6) * 40) * .012 * m : 0;
            Hat.Add(M4.Yxz(gx, Gy + .165 * g, gz, jig, Ry, jig * .7, g));
            // the wand in the left hand: up, forward over the hat and waving, a flourish as the dove comes out; sparks from its tip
            double w = s < 0 ? 0 : SStep(0, .25, s) * (1 - SStep(1.35, 1.6, s)) + SStep(5.4, 5.65, s) * (1 - SStep(6.55, 6.8, s)), fl = s > 6.8 && s < 7.6 ? Math.Sin((s - 6.8) / .8 * Math.PI) : 0;
            var wand = M4.Mul(hand, M4.T(-.09, .25, .1), M4.RX(.35 + .75 * w + .4 * Math.Sin(s * 10) * w * m - .3 * fl), M4.RZ(.25 * Math.Sin(s * 7) * w * m), M4.S(g, g, g)); if (!(st == "set" && e < .5)) Wand.Add(wand);
            if ((w > .5 || fl > .3) && (SpT -= dt) <= 0 && !Reduced)
            {
                var tip = At(wand, 0, .215, 0); SpT = .045; if (sparks.Count >= 16) sparks.RemoveAt(0);
                var p = new Bit { X = tip[0], Y = tip[1], Z = tip[2], Ph = Rand() * 6.28 }; p.Dx = (Rand() - .5) * .12; p.Dz = (Rand() - .5) * .12; sparks.Add(p);
            }
            // the scarves: a chain from the hat to the right hand, one more every 3/7 s
            if (s >= 1.6 && s < 5.35)
            {
                double p = SStep(1.6, 4.6, s), ne = 7 * p, gone = s > 5.2 ? 1 - (s - 5.2) / .15 : 1; double[] a = At(hand, .1, .25 + .26 * p, .1 + .04 * p), b = { gx, Gy + .265, gz };
                for (int k = 0; k < 7; k++)
                {
                    double vis = Math.Min(1, ne - k); if (vis <= 0) break;
                    double fr = Math.Min(1, (k + .5) / Math.Max(ne, 1)); var q = Lerp(a, b, fr); q[1] -= .05 * Math.Sin(Math.PI * fr);
                    Scarf.Add(M4.Bill(q[0], q[1], q[2], cam, .25 * Math.Sin(s * 3 + k) * m, Math.Max(.001, vis * gone)), DYE[k]);
                }
                if (At0(5.2)) for (int k = 0; k < Scarf.N; k++) { var q = Scarf.M[k]; puffs.Add(new Bit { X = (float)q[12], Y = (float)q[13], Z = (float)q[14], T = k * -.03 }); }   // the page reads them back as floats
            }
            // the dove
            double tau = s - 6.8;
            if (tau >= 0 && tau < 5.2)
            {
                double[] a = new double[3], b = new double[3]; double sc = Fly(tau, a); Fly(tau + .04, b);
                if (sc > 0)
                {
                    double vx = b[0] - a[0], vy = b[1] - a[1], vz = b[2] - a[2], th = (.15 + .75 * Math.Sin(tau * 24)) * (Reduced ? .5 : 1);
                    var M = M4.Yxz(a[0], a[1], a[2], -Math.Atan2(vy, Math.Max(Hyp(vx, vz), .001)) * .8, Math.Atan2(vx, vz), 0, Math.Max(.001, sc * 1.25));
                    Dove.Add(M); WingR.Add(M4.Mul(M, M4.T(.035, .02, 0), M4.RZ(th))); WingL.Add(M4.Mul(M, M4.T(-.035, .02, 0), M4.RZ(-th)));
                }
            }
            if (At0(6.8)) for (int k = 0; k < 5; k++) { var p = new Bit { X = gx + (Rand() - .5) * .08, Y = Gy + .28, T = -k * .04 }; p.Z = gz + (Rand() - .5) * .08; puffs.Add(p); }
            // the sparks and the puffs
            for (int k = sparks.Count - 1; k >= 0; k--) { var p = sparks[k]; p.T += dt; p.X += p.Dx * dt; p.Z += p.Dz * dt; p.Y -= .06 * dt; if (p.T > .7) sparks.RemoveAt(k); }
            foreach (var p in sparks)
            {
                var M = M4.Bill(p.X, p.Y, p.Z, cam, p.Ph + p.T * 3, Math.Max(.001, Math.Sin(Math.PI * p.T / .7) * (.8 + .35 * Math.Sin(p.T * 28 + p.Ph)))); Spark.Add(M, GOLD); Glint.Add(M, PALE);
            }
            for (int k = puffs.Count - 1; k >= 0; k--) { var p = puffs[k]; p.T += dt; if (p.T > .8 || puffs.Count > 9) puffs.RemoveAt(k); }
            foreach (var p in puffs) { if (p.T < 0) continue; double q = p.T / .8; Puff.Add(M4.Xyz(p.X, p.Y + .1 * q, p.Z, 0, 0, 0, Math.Max(.001, (.5 + 1.1 * q) * (1 - SStep(.6, 1, q))))); }
            if (NearCam(C) && CamDist() < 38)          // fksSnd
            {
                if (At0(.05) || At0(5.45)) { Beep(700, .55, .012, "sine", 1700); Beep(1050, .5, .007, "sine", 2300, .08); }
                for (int k = 0; k < 7; k++) if (At0(1.6 + 3 * (k + .5) / 7)) Beep(620 + 70 * k, .09, .009, "triangle");   // a scarf comes out
                if (At0(5.2)) Hiss(1300, 280, .35, .05, .6); if (At0(5.5)) Hiss(2900, 2300, 1.25, .018, .5);   // they are gone; the drum roll
                if (At0(6.8)) { Beep(523, .6, .02, "triangle"); Beep(659, .6, .017, "triangle", 0, .03); Beep(784, .8, .017, "triangle", 0, .06); Hiss(1500, 700, .6, .035, .9); }
                foreach (double at in CLAPS) if (At0(at)) Hiss(3200, 1700, .22, .03, .7);
            }
            if (At0(2) && !Said && NearCam(C) && CamDist() < 38) { Said = true; Tell("fks1", "Фокусник достаёт из шляпы платки и голубя"); }   // «Во дворе впервые выступал фокусник»
        }
    }
}
