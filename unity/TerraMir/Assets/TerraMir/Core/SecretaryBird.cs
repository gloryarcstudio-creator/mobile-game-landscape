// A secretary bird hunting grasshoppers on the warm land's meadow (step U320), the prototype's updateSkt443 (SKT, sktFar, sktSite,
// sktLine, sktPick, sktOk, sktPuff): every 8 s while it walks the place is checked: the open flat cell of the warm land (as the
// meerkats' srkGood) with the most such points in its 5×5 (10 or more), 3 from the zebras', elephants', giraffes', meerkats',
// rhino's, warthogs', dung pat's, lioness's, weavers', impalas' and hornbill's spots, 2.5 from the warm spring, 6 from the smoking
// hill and 5 from the lake. It strides .12 a second, head bobbing, to open points within 1.3 of the middle along lines that stay on
// open ground; then looks down 1–2 s; six times in ten a grasshopper jumps up in front of it and it stamps on it (four quick kicks
// of the right leg, dust), bends and swallows it; every fourth catch it spreads its wings for 1.4 s. Shown while land 7 is open, the
// view under 30 and the bird within 14 of it; it fades in and out. The chronicle and a message on the first stamp seen near. Looks
// and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SecretaryBird
    {
        public const string CHRON = "skt443";       // «На лугу Тёплой земли птица-секретарь топчет траву, охотясь на кузнечиков»
        public const string SEEN_T = "Птица-секретарь охотится";
        public const double SIZE = 1;               // SKT_S
        public const int ND = 24, PH3 = 100;        // sktD's count; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.sktHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Walk, Look, Stamp, Eat, Flap }
        public sealed class Hopper { public double X, Z, Y, Vy; public int Hop; }
        public sealed class Puff { public double X, Y, Z, Vx, Vz, Age; }

        // SKT
        public double K, Chk, X, Z, H, Tx, Tz, T = 1, Wph, Hd, Pt, Kick, MaxR, Tt;
        public int Sites, Kicks, Stamps, Catches, Flaps, Walks, Looks, LastK = -1;   // LastK: -1 for the prototype's unset
        public bool Init, Said;
        public Doing St;
        public double[] C = { 0, 0 };               // the middle of its ground
        public Hopper G;                            // the grasshopper (null when none)
        public readonly List<Puff> D = new List<Puff>();
        // drawn while Shown: the bird at At [x, y, z, turn about y, size]; its body moved (0, .46, 0), turned Pt about z and moved back
        // (0, -.46, 0); the head moved (.12, .55, 0) on from the body and turned Hd about z; two legs moved (.02, LegY[l], ±.04) and
        // turned LegZ[l] about z; while Wings two wings moved (.02, .54, ±.05) on from the body, turned ∓WingA about x (the left one
        // then half round about y); while HopperShown the grasshopper at HopperAt [x, y, z, turn about y] sized K; NPuff dust puffs at
        // PuffAt [x, y, z, size] (squashed to .7 high)
        public bool Shown, Wings, HopperShown;
        public int NPuff;
        public double WingA;
        public readonly double[] At = new double[5], LegY = new double[2], LegZ = new double[2], HopperAt = new double[4];
        public readonly double[][] PuffAt = new double[ND][];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk; readonly Rhino rhn;
        readonly Warthogs wtg; readonly Weavers wvr; readonly Scarab scb; readonly Lioness lns; readonly Impalas imp; readonly Hornbill klo; readonly WarmSpring spring;

        public SecretaryBird(LandShape land, Lands lands, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, Rhino rhn, Warthogs wtg, Weavers wvr, Scarab scb, Lioness lns, Impalas imp, Hornbill klo, WarmSpring spring, int seed = 443)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.rhn = rhn; this.wtg = wtg; this.wvr = wvr; this.scb = scb; this.lns = lns; this.imp = imp; this.klo = klo; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) PuffAt[k] = new double[4];
        }

        // sktFar(x, z)
        public bool Far(double x, double z)
        {
            foreach (var p in FarPts()) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // sktFar's list of the other warm-land scenes' spots (the agamas' agmFar adds to it)
        public List<double[]> FarPts()
        {
            var P = new List<double[]>();
            if (zbr.Init) { P.Add(zbr.A); P.Add(zbr.B); }
            if (ele.Init) { P.Add(ele.Hp); P.Add(ele.Sp); }
            if (grf.Init) P.AddRange(grf.S);
            if (srk.Init) P.AddRange(srk.M);
            if (rhn.Init) { P.Add(rhn.Hm); P.Add(rhn.P); }
            if (wtg.Init) P.Add(wtg.N);
            if (scb.Init) P.Add(scb.C);
            if (lns.Init) { P.Add(new[] { lns.X, lns.Z }); P.Add(lns.C); }
            if (wvr.Init) P.Add(new[] { wvr.Tx, wvr.Tz });
            if (imp.Init) P.AddRange(imp.G);
            if (klo.Init) { var t = klo.TrunkAt(klo.C); P.Add(new[] { t[0], t[1] }); }
            return P;
        }

        // impOpen(x, z): open points in the 5×5 round it
        int Open(double x, double z)
        {
            int n = 0;
            for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++) if (srk.Good(x + a, z + b)) n++;
            return n;
        }

        // sktSite()
        public bool Site()
        {
            Sites++;
            double[] best = null; double bs = 0;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z) || !Far(x, z)) continue;
                    double n = Open(x, z) + .01 * TerraMath.Hash(i * 1.9, j * .7);
                    if (n >= 10 && n > bs) { bs = n; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return false; }
            C = best; X = best[0]; Z = best[1]; Tx = X; Tz = Z; St = Doing.Walk; T = 1; G = null; Init = true;
            return true;
        }

        // sktLine(x0, z0, x1, z1): open ground every .12 along the way
        public bool Line(double x0, double z0, double x1, double z1)
        {
            double L = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(L / .12);
            for (int q = 1; q <= n; q++) { double u = (double)q / n; if (!srk.Good(x0 + (x1 - x0) * u, z0 + (z1 - z0) * u)) return false; }
            return true;
        }

        // sktPick(): an open point .3–1.3 from the middle, .35 from the bird, reached along open ground (twelve tries, else the middle)
        bool Pick()
        {
            for (int n = 0; n < 12; n++)
            {
                double a = Rand() * 6.283, r = .3 + Rand() * 1, x = C[0] + Math.Cos(a) * r, z = C[1] + Math.Sin(a) * r;
                if (TerraMath.JsHypot(x - X, z - Z) > .35 && srk.Good(x, z) && Line(X, Z, x, z)) { Tx = x; Tz = z; return true; }
            }
            Tx = C[0]; Tz = C[1];
            return Line(X, Z, Tx, Tz);
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // sktOk

        // sktPuff(x, z, n)
        void PuffAround(double x, double z, int n)
        {
            double y = land.Underfoot(x, z) + .02;
            for (int q = 0; q < n && D.Count < ND; q++) { double a = Rand() * 6.283, v = .08 + Rand() * .1; D.Add(new Puff { X = x, Y = y, Z = z, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v }); }
        }

        void Blank() { Shown = Wings = HopperShown = false; NPuff = 0; }

        // updateSkt443(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; D.Clear(); } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || (St == Doing.Walk && !srk.Good(C[0], C[1]))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double kk = K, S = SIZE * kk, hd = .05, pt = 0, kick = 0; bool wing = false;
            if (!Hold)
            {
                double dd = d; Tt += dd; T -= dd;
                if (St == Doing.Walk)
                {
                    double dx = Tx - X, dz = Tz - Z, L = TerraMath.JsHypot(dx, dz);
                    if (L < .04) { St = Doing.Look; T = 1 + Rand(); Looks++; }
                    else
                    {
                        double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, dd * 4);
                        if (Math.Abs(dh) < .7) { double v = Math.Min(L, .12 * dd); X += dx / L * v; Z += dz / L * v; Wph += v * 16; }
                    }
                    MaxR = Math.Max(MaxR, TerraMath.JsHypot(X - C[0], Z - C[1]));
                }
                else if (St == Doing.Look)
                {
                    if (T <= 0)
                    {
                        if (Rand() < .6)
                        {
                            St = Doing.Stamp; T = 1.4; Stamps++;
                            G = new Hopper { X = X + Math.Cos(H) * .16 * SIZE, Z = Z + Math.Sin(H) * .16 * SIZE, Y = 0, Vy = .9 };
                            if (!Said && kk > .5 && CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                            }
                        }
                        else { St = Doing.Walk; if (Pick()) Walks++; else { St = Doing.Look; T = 1; } }
                    }
                }
                else if (St == Doing.Stamp)
                {
                    double u = 1 - T / 1.4, ph = u * 4, fr = ph % 1; Kick = Math.Sin(Math.PI * fr); int k0 = (int)Math.Floor(ph);
                    if (fr > .85 && LastK != k0)
                    {
                        LastK = k0; Kicks++;
                        PuffAround(X + Math.Cos(H) * .16 * SIZE, Z + Math.Sin(H) * .16 * SIZE, 3);
                        if (kk > .5 && CamDist() < 20 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 8) Tone?.Invoke(90, .06, .03, "triangle", 0, 0);
                    }
                    if (G != null) { G.Vy -= 4 * dd; G.Y = Math.Max(0, G.Y + G.Vy * dd); if (G.Y == 0 && G.Hop < 1) { G.Hop++; G.Vy = .6; } }
                    if (T <= 0) { St = Doing.Eat; T = 1; Kick = 0; LastK = -1; }
                }
                else if (St == Doing.Eat)
                {
                    if (T < .5 && G != null) { G = null; Catches++; }
                    if (T <= 0) { if (Catches % 4 == 0) { St = Doing.Flap; T = 1.4; Flaps++; } else { St = Doing.Walk; Pick(); Walks++; } }
                }
                else if (St == Doing.Flap) { if (T <= 0) { St = Doing.Walk; Pick(); Walks++; } }
                foreach (var p in D) { p.Age += dd; p.X += p.Vx * dd; p.Z += p.Vz * dd; p.Y += .06 * dd; }
                D.RemoveAll(p => !(p.Age < 1));
            }
            if (St == Doing.Walk) hd = .05 + .1 * Math.Sin(Wph * 2);
            else if (St == Doing.Look) { hd = -.9; pt = -.15; }
            else if (St == Doing.Stamp) { hd = -.7; pt = .15; kick = Kick; }
            else if (St == Doing.Eat) { hd = -1.5; pt = -.5; }
            else if (St == Doing.Flap) { hd = .25; wing = true; }
            Hd += (hd - Hd) * Math.Min(1, d * 6); Pt += (pt - Pt) * Math.Min(1, d * 5);
            Shown = true;
            double bob = St == Doing.Walk ? .008 * Math.Abs(Math.Sin(Wph)) : 0;
            At[0] = X; At[1] = land.Underfoot(X, Z) + bob * S; At[2] = Z; At[3] = -H; At[4] = S;
            double sw = St == Doing.Walk ? Math.Sin(Wph) * .4 : 0;
            for (int l = 0; l < 2; l++) { int sg = l == 1 ? -1 : 1; LegZ[l] = sg * sw + (l == 0 ? kick * .9 : 0); LegY[l] = .46 + (l == 0 ? .04 * kick : 0); }
            Wings = wing; WingA = wing ? .35 + .3 * Math.Sin(Tt * 9) : 0;
            HopperShown = G != null;
            if (HopperShown) { HopperAt[0] = G.X; HopperAt[1] = land.Underfoot(G.X, G.Z) + .02 + G.Y; HopperAt[2] = G.Z; HopperAt[3] = -H + 1.2; }
            int n = 0;
            foreach (var p in D) { double f = p.Age, sc = kk * (.6 + 1.6 * f) * (1 - .6 * f); var o = PuffAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sc; }
            NPuff = n;
        }
    }
}
