// Reef squid off the atoll (step U343), the prototype's updateSqd466 (SQD, sqdSite, sqdHome, sqdOk, sqdCharge): each time the
// lagoon's cells change (and while there is none yet), the place is looked for: sea points on a .5 grid within 9 of the lagoon's
// middle that are open sea (as the tropicbirds'), .6 deep or more, 1–3 from the nearest atoll ground over the water (as the
// barracudas'), 2.5 from the barracudas, 2 from the seahorses, the clam and the tropicbirds' dive point, 2.5 from the sea krait's
// rocks, with 8 points .8 out .45 deep or more; the jack's ways in are the directions (of 12) with open sea 1.2–3.4 out (two at
// least). Nearest to 1.8 from the ground first. Five squid (light, tinted each: pink-brown pulses, white when they flash) hover in a
// row facing the open sea. Every 16–22 s (or on Charge()) a jack swims in along a way (1/s); within .75 of a squid they all flash,
// puff ink (dark see-through balls that swell and fade in 3.5 s) and jet sideways off its way (1.6/s, slowing, stopped by shallow
// water). The jack bites into the ink, turns and swims back out. After 3 s the squid drift back (.15/s). Shown with the reef, the
// view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first ink seen near. Looks
// and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Squid
    {
        public const string CHRON = "sqd466";       // «У атолла стайка кальмаров вспыхнула белым и выпустила чернила, когда к ней кинулся каранкс»
        public const string SEEN_T = "Кальмары скрылись в облаке чернил";
        public const double SIZE = 1.5;             // SQD_S
        public const int N = 5, NI = 12;            // squid, ink puffs
        public const int PULSE0 = 0xb85a30, PULSE1 = 0x6a2414, FLASH = 0xfaf6f0, INK = 0x1c1624;   // sqdC1, sqdC2, sqdC3, the ink's colour (at .72)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.sqdHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Hover, Jet, Drift, Back }
        public enum Jacking { None, In, Bite, Turn, Out }
        public sealed class One { public int Q; public double Ox, Ob, Oy, X, Y, Z, H, P, Ph, Fl, Jv, Jb; }
        public sealed class Jack { public bool On; public double X, Y, Z, H, U, A, T; public Jacking St; }
        public sealed class Ink { public double X, Y, Z, U; }

        // SQD
        public double K, X, Z, Dep, Ml, H0, T, Ct = 16, MaxR, MinDep = 9, MinFloor = 9, Tt;
        public int Sites, Charges, Flashes, Inks, Jets, Regroups;
        public bool Init, Said;
        public Doing St;
        public List<double> La = new List<double>();    // the jack's ways in
        public List<One> S = new List<One>();
        public readonly Jack J = new Jack();
        public List<Ink> I = new List<Ink>();
        public readonly int[] Why = new int[7];     // SQD.why: points, sea, deep, by the ground, off the other scenes, ring, ways in
        // drawn while Shown: the squid at SqAt [x, y, z, turn about y, about z, size x, y, z] (Euler XYZ), tinted SqCol (linear); while
        // JackShown the jack at JackAt [x, y, z, turn about y, size]; NInk ink puffs at InkAt [x, y, z, turn about y, size x, y, z]
        public bool Shown, JackShown;
        public int NSq, NInk;
        public readonly double[][] SqAt = new double[N][], SqCol = new double[N][], InkAt = new double[NI][];
        public readonly double[] JackAt = new double[5];
        List<int> seen;                             // SQD.ref
        readonly LandShape land; readonly CoralReef krl; readonly Tropicbirds ftn; readonly Barracudas brc; readonly Seahorses kon; readonly GiantClam trd; readonly SeaKrait plh;

        public Squid(LandShape land, CoralReef krl, Tropicbirds ftn, Barracudas brc, Seahorses kon, GiantClam trd, SeaKrait plh, int seed = 466)
        {
            this.land = land; this.krl = krl; this.ftn = ftn; this.brc = brc; this.kon = kon; this.trd = trd; this.plh = plh;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { SqAt[k] = new double[8]; SqCol[k] = new double[3]; }
            for (int k = 0; k < NI; k++) InkAt[k] = new double[7];
        }

        double Depth(double x, double z) => LandShape.WATER - land.SampleY(x, z);

        // sqdSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null; List<double> bestLa = null;
            Array.Clear(Why, 0, Why.Length);
            var c0 = krl.Lc; var LD = brc.LandPts();
            var P = new List<double[]>();
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 2.5 });
            if (kon.Init) P.Add(new[] { kon.X, kon.Z, 2 });
            if (trd.Init) P.Add(new[] { trd.X, trd.Z, 2 });
            if (ftn.Init) P.Add(new[] { ftn.Sx, ftn.Sz, 2 });
            if (plh.Init) P.Add(new[] { plh.X, plh.Z, 2.5 });
            for (int b = -18; b <= 18; b++)
                for (int a = -18; a <= 18; a++)
                {
                    double x = c0[0] + a * .5, z = c0[1] + b * .5;
                    Why[0]++;
                    if (!ftn.Sea(x, z)) continue;
                    Why[1]++;
                    double dp = Depth(x, z);
                    if (dp < .6) continue;
                    Why[2]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < 1 || ml > 3) continue;
                    Why[3]++;
                    bool crowd = false; foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) { crowd = true; break; }
                    if (crowd) continue;
                    Why[4]++;
                    bool ok = true;
                    for (int q = 0; q < 8 && ok; q++)
                    {
                        double t = q * .785, px = x + Math.Cos(t) * .8, pz = z + Math.Sin(t) * .8;
                        if (!ftn.Sea(px, pz) || Depth(px, pz) < .45) ok = false;
                    }
                    if (!ok) continue;
                    Why[5]++;
                    var la = new List<double>();
                    for (int q = 0; q < 12; q++)
                    {
                        double t = q * .5236; bool g = true;
                        foreach (double r in new[] { 1.2, 2, 2.8, 3.4 }) if (!ftn.Sea(x + Math.Cos(t) * r, z + Math.Sin(t) * r)) g = false;
                        if (g) la.Add(t);
                    }
                    if (la.Count < 2) continue;
                    Why[6]++;
                    double sc = Math.Abs(ml - 1.8) - .02 * la.Count + .01 * TerraMath.Hash(x * 1.7, z * 1.1);
                    if (sc < bs) { bs = sc; best = new[] { x, z, dp, ml }; bestLa = la; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для кальмаров»
            X = best[0]; Z = best[1]; Dep = best[2]; Ml = best[3]; La = bestLa;
            double cx = 0, cz = 0; foreach (double t in La) { cx += Math.Cos(t); cz += Math.Sin(t); }
            H0 = Math.Atan2(cz, cx);
            S = new List<One>();
            for (int q = 0; q < N; q++)
                S.Add(new One { Q = q, Ox = (q - (N - 1) / 2.0) * .2, Ob = (TerraMath.Hash(q * 3.1, 7.7) - .5) * .08, Oy = (TerraMath.Hash(q * 1.3, 2.9) - .5) * .05, H = H0, Ph = q * 1.37 });
            foreach (var f in S) { var h = Home(f); f.X = h[0]; f.Y = h[1]; f.Z = h[2]; }
            St = Doing.Hover; T = 0; Ct = 16; J.On = false; I = new List<Ink>(); Init = true;
        }

        // sqdHome(f): its place in the row now [x, y, z, heading]
        public double[] Home(One f)
        {
            double h = H0 + .25 * Math.Sin(Tt * .08), c = Math.Cos(h), s = Math.Sin(h), px = -s, pz = c;
            return new[] { X + px * f.Ox + c * f.Ob, LandShape.WATER - .12 + f.Oy + .012 * Math.Sin(Tt * 1.1 + f.Ph), Z + pz * f.Ox + s * f.Ob, h };
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // sqdOk

        // sqdCharge() (G.sqdCharge): false when there are no squid or the jack is already here
        public bool Charge()
        {
            if (!Init) return false;                // «Нет кальмаров»
            if (J.On || St != Doing.Hover) return false;   // «Каранкс уже здесь»
            double a = La[(int)Math.Floor(Rand() * La.Count)];
            J.On = true; J.A = a; J.X = X + Math.Cos(a) * 3.4; J.Z = Z + Math.Sin(a) * 3.4; J.Y = LandShape.WATER - .2; J.H = a + Math.PI; J.St = Jacking.In; J.U = 0; J.T = 0;
            Charges++;
            return true;
        }

        static void Turn(One f, double h, double r, double d)
        {
            double dh = h - f.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); f.H += dh * Math.Min(1, d * r);
        }

        // updateSqd466(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(krl.Cells, seen))
            {
                seen = krl.Cells;
                if (krl.Cells.Count == 0) Init = false; else if (!Init) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = JackShown = false; NSq = NInk = 0; return; }
            double Sz = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Hover)
                {
                    foreach (var f in S)
                    {
                        var h = Home(f); double m = Math.Min(1, d * 2);
                        f.X += (h[0] - f.X) * m; f.Y += (h[1] - f.Y) * m; f.Z += (h[2] - f.Z) * m; Turn(f, h[3], 3, d); f.P = .05 * Math.Sin(Tt * .9 + f.Ph);
                    }
                    if (!J.On && (Ct -= d) <= 0) { Ct = 16 + Rand() * 6; Charge(); }
                }
                else if (St == Doing.Jet)
                {
                    bool all = true;
                    foreach (var f in S)
                        if (f.Jv > .06)
                        {
                            all = false; double v = f.Jv * d, nx = f.X + Math.Cos(f.Jb) * v, nz = f.Z + Math.Sin(f.Jb) * v;
                            if (ftn.Sea(nx, nz) && Depth(nx, nz) >= .3) { f.X = nx; f.Z = nz; } else f.Jv = 0;
                            f.Jv *= Math.Exp(-2.2 * d);
                        }
                    T += d;
                    if (all && T > 1) { St = Doing.Drift; T = 3; }
                }
                else if (St == Doing.Drift)
                {
                    T -= d;
                    foreach (var f in S) f.Y += .004 * Math.Sin(Tt * 1.3 + f.Ph) * d;
                    if (T <= 0) St = Doing.Back;
                }
                else
                {
                    bool all = true;
                    foreach (var f in S)
                    {
                        var h = Home(f); double dx = h[0] - f.X, dy = h[1] - f.Y, dz = h[2] - f.Z, L = TerraMath.JsHypot(dx, dy, dz);
                        if (L > .04) { all = false; double v = Math.Min(L, .15 * d); f.X += dx / L * v; f.Y += dy / L * v; f.Z += dz / L * v; Turn(f, Math.Atan2(dz, dx), 2, d); }
                        else Turn(f, h[3], 3, d);
                    }
                    if (all) { St = Doing.Hover; Regroups++; }
                }
                if (J.On)
                {
                    J.U += d;
                    if (J.St == Jacking.In)
                    {
                        double dx = X - J.X, dz = Z - J.Z, L = TerraMath.JsHypot(dx, dz), v = Math.Min(L, 1 * d);
                        J.X += dx / L * v; J.Z += dz / L * v; J.H = Math.Atan2(dz, dx);
                        bool hit = false; foreach (var f in S) if (TerraMath.JsHypot(f.X - J.X, f.Z - J.Z) < .75) hit = true;
                        if (hit && St == Doing.Hover)
                        {
                            St = Doing.Jet; T = 0; Flashes++; double ca = Math.Cos(J.A), sa = Math.Sin(J.A);
                            foreach (var f in S)
                            {
                                f.Fl = 1; int side = ((f.X - X) * -sa + (f.Z - Z) * ca) >= 0 ? 1 : -1; double b = J.A + side * (1.571 - .35 * Rand());
                                f.Jb = b; f.Jv = 1.6; f.H = b + Math.PI; Jets++;
                                if (I.Count < NI) I.Add(new Ink { X = f.X, Y = f.Y, Z = f.Z, U = 0 });
                                Inks++;
                            }
                            if (near) Tone?.Invoke(220, .12, .02, "sine", -120, 0);
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                        if (L < .15 || hit && St != Doing.Hover) { J.St = Jacking.Bite; J.T = .6; }
                    }
                    else if (J.St == Jacking.Bite)
                    {
                        J.T -= d; J.X += Math.Cos(J.H) * .5 * d; J.Z += Math.Sin(J.H) * .5 * d;
                        if (J.T <= 0) { J.St = Jacking.Turn; J.T = 1; }
                    }
                    else if (J.St == Jacking.Turn)
                    {
                        J.T -= d; double dh = J.A - J.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); J.H += dh * Math.Min(1, d * 4);
                        if (J.T <= 0) J.St = Jacking.Out;
                    }
                    else if (J.St == Jacking.Out)
                    {
                        J.H = J.A;
                        double tx = X + Math.Cos(J.A) * 3.6, tz = Z + Math.Sin(J.A) * 3.6, dx = tx - J.X, dz = tz - J.Z, L = TerraMath.JsHypot(dx, dz);
                        if (L < .05) J.On = false;
                        else { double v = Math.Min(L, .8 * d); J.X += dx / L * v; J.Z += dz / L * v; }
                    }
                }
                foreach (var p in I) { p.U += d / 3.5; p.Y += .02 * d; }
                I.RemoveAll(p => !(p.U < 1));
                foreach (var f in S)
                {
                    f.Fl = Math.Max(0, f.Fl - d / 1.2);
                    MaxR = Math.Max(MaxR, TerraMath.JsHypot(f.X - X, f.Z - Z)); MinDep = Math.Min(MinDep, LandShape.WATER - f.Y); MinFloor = Math.Min(MinFloor, f.Y - land.SampleY(f.X, f.Z));
                }
            }
            Shown = true;
            var c0 = Evening.Lin(PULSE0); var c1 = Evening.Lin(PULSE1); var c2 = Evening.Lin(FLASH);
            int n = 0;
            foreach (var f in S)
            {
                if (n >= N) break;
                double jv = Math.Min(1, f.Jv); var o = SqAt[n]; var col = SqCol[n]; n++;
                o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = -f.H; o[4] = f.P; o[5] = Sz * (1 - .12 * jv); o[6] = Sz; o[7] = Sz * (1 + .1 * jv);
                double w = .5 + .5 * Math.Sin(Tt * 1.3 + f.Ph * 2);
                for (int k = 0; k < 3; k++) { double a = c0[k] + (c1[k] - c0[k]) * (w * .7); col[k] = a + (c2[k] - a) * f.Fl; }
            }
            NSq = n;
            JackShown = J.On;
            if (J.On)
            {
                double fd = Math.Min(1, J.U / .6), jd = TerraMath.JsHypot(J.X - X, J.Z - Z), o = J.St == Jacking.Out ? Math.Min(1, jd > 3.2 ? (3.6 - jd) / .4 : 1) : 1, js = Sz * fd * Math.Max(0, o);
                JackAt[0] = J.X; JackAt[1] = J.Y + .01 * Math.Sin(Tt * 6); JackAt[2] = J.Z; JackAt[3] = -J.H; JackAt[4] = js;
            }
            n = 0;
            foreach (var p in I)
            {
                if (n >= NI) break;
                double r = K * (.03 + .11 * Math.Min(1, p.U * 4)) * Math.Sqrt(Math.Max(0, 1 - p.U)), hq = TerraMath.Hash(p.X * 7.1, p.Z * 3.3); var o = InkAt[n++];
                o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = hq * 6.283; o[4] = r * (1 + .5 * hq); o[5] = r * .7; o[6] = r * (1.2 - .4 * hq);
            }
            NInk = n;
        }
    }
}
