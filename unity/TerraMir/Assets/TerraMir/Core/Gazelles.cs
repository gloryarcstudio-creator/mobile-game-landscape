// Thomson's gazelles on the Smoky Hill (step U364), the prototype's updateGzl487 (GZL, gzlSite, gzlOk, gzlPick, gzlBounce,
// gzlStot): every 8 s until found, the place is looked for: warm-land cell middles on good ground (as the agamas') 3.5–10 from the
// crater, away from the other warm-land scenes (as the hyraxes'), 3 from the hyraxes and the klipspringers and 4 from the cheetahs;
// the patch is the .15 grid within .9 on good ground within .6 in height (at least 80 points); more points first, then nearest 6.5
// from the crater. Five gazelles (sandy back, white belly and rump, a black side stripe, thin legs, short horns; the buck with long
// horns) walk .14 a second between patch points and graze with their heads down 2.5–5.5 s. Every 14–20 s (or on Stot()) they lift
// their heads and turn away (.8 s), then each stots 3–5 times (.42 s bounces, .24 high, stiff legs) to patch points about .24
// along, stands 1.2–2.2 s and goes back to grazing. Shown while land 7 is open, the view under 30 and the place within 14 of it;
// it fades in and out. The chronicle and a message on the first bounce seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Gazelles
    {
        public const string CHRON = "gzl487";       // «На склоне Дымной горы газели Томсона щипали траву, а потом вдруг запрыгали на прямых ногах, высоко подскакивая, будто на пружинках»
        public const string SEEN_T = "Газели прыгают на прямых ногах";
        public const double SIZE = 1.25;            // GZL_S
        public const int N = 5, PH3 = 100;          // GZL_N; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.gzlHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)

        public enum Doing { Graze, Alert }
        public enum GDoing { Graze, Walk, Alert, Stot, Stand }
        public sealed class Gazelle { public int Q, Nb; public GDoing St; public double X, Y, Z, Tx, Tz, H, Nd = 1, T, U; public double[] Fr, To; }

        // GZL
        public double K, Chk, X, Z, Dc, T = 12, U, A, MaxUp, MaxOff, MaxGap, Tt;
        public int Sites, Stots, Bounces, Walks;
        public bool Init, Said;
        public Doing St;
        public List<double[]> P = new List<double[]>();
        public List<Gazelle> G = new List<Gazelle>();
        public readonly int[] Why = new int[5];     // GZL.why: warm land, good, 3.5–10 from the crater, far, patch
        // drawn while Shown: NBody gazelles at BodyAt [x, y, z, turn about y, about z, size, the neck's turn about z] (Euler YZX), the
        // neck and head on the body moved (.07, .19, 0) and turned about z; the buck's horns (gazelle 0, NHorn of them) on its neck
        public bool Shown;
        public int NBody, NHorn;
        public readonly double[][] BodyAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Hyraxes dmn; readonly Klipspringers klp; readonly Cheetahs cht;

        public Gazelles(LandShape land, Lands lands, Agamas agm, Hyraxes dmn, Klipspringers klp, Cheetahs cht, int seed = 487)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.dmn = dmn; this.klp = klp; this.cht = cht;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[7];
        }

        // gzlSite()
        public bool Site()
        {
            Sites++;
            double bs = 1e9, bx = 0, bz = 0, bdc = 0; List<double[]> bp = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!agm.Good(x, z)) continue;
                    Why[1]++;
                    double dc = TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z);
                    if (dc < 3.5 || dc > 10) continue;
                    Why[2]++;
                    if (!dmn.Far(x, z) || dmn.Init && TerraMath.JsHypot(x - dmn.X, z - dmn.Z) < 3 || klp.Init && TerraMath.JsHypot(x - klp.X, z - klp.Z) < 3
                        || cht.Init && TerraMath.JsHypot(x - cht.X, z - cht.Z) < 4) continue;
                    Why[3]++;
                    double yc = land.Underfoot(x, z); var pts = new List<double[]>();
                    for (int b = -6; b <= 6; b++)
                        for (int a = -6; a <= 6; a++)
                        {
                            if (TerraMath.JsHypot(a, b) * .15 > .9) continue;
                            double px = x + a * .15, pz = z + b * .15;
                            if (agm.Good(px, pz) && Math.Abs(land.Underfoot(px, pz) - yc) < .6) pts.Add(new[] { px, pz });
                        }
                    if (pts.Count < 80) continue;
                    Why[4]++;
                    double sc = -pts.Count * .02 + Math.Abs(dc - 6.5) * .3 + .01 * TerraMath.Hash(i * 1.9, j * 2.7);
                    if (sc < bs) { bs = sc; bx = x; bz = z; bdc = dc; bp = pts; }
                }
            if (bp == null) { Init = false; return false; }   // «Нет места для газелей»
            X = bx; Z = bz; Dc = bdc; P = bp; G = new List<Gazelle>();
            for (int q = 0; q < 80 && G.Count < N; q++)
            {
                var p = P[(int)Math.Floor(TerraMath.Hash(q * 2.3, X) * P.Count) % P.Count];
                if (TerraMath.JsHypot(p[0] - X, p[1] - Z) > .7 || G.Any(g => TerraMath.JsHypot(g.X - p[0], g.Z - p[1]) < .22)) continue;
                G.Add(new Gazelle { Q = G.Count, X = p[0], Z = p[1], Y = land.Underfoot(p[0], p[1]), Tx = p[0], Tz = p[1], H = TerraMath.Hash(q, 3.1) * 6.283, Nd = 1, St = GDoing.Graze, T = 1 + TerraMath.Hash(q, 5.7) * 4 });
            }
            if (G.Count < N) { Init = false; return false; }   // «Мало места для газелей»
            St = Doing.Graze; T = 12; Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // gzlOk

        // gzlPick(A, x, z, r0, r1): a random patch point r0–r1 from (x, z) that no other gazelle is heading for (within .2), or null
        double[] Pick(Gazelle A, double x, double z, double r0, double r1)
        {
            var C = P.Where(p =>
            {
                double dd = TerraMath.JsHypot(p[0] - x, p[1] - z);
                return dd >= r0 && dd <= r1 && !G.Any(B => B != A && TerraMath.JsHypot(B.Tx - p[0], B.Tz - p[1]) < .2);
            }).ToList();
            return C.Count > 0 ? C[(int)Math.Floor(Rand() * C.Count)] : null;
        }

        // gzlBounce(A): the next bounce, to the free patch point .12–.36 away nearest .24 along the school's way (fanned by its place)
        void Bounce(Gazelle A)
        {
            double a = this.A + (A.Q - 2) * .15, ix = A.X + Math.Cos(a) * .24, iz = A.Z + Math.Sin(a) * .24; double[] p = null; double pd = 1e9;
            foreach (var c in P)
            {
                double d0 = TerraMath.JsHypot(c[0] - A.X, c[1] - A.Z);
                if (d0 < .12 || d0 > .36 || G.Any(B => B != A && TerraMath.JsHypot(B.Tx - c[0], B.Tz - c[1]) < .15)) continue;
                double dd = TerraMath.JsHypot(c[0] - ix, c[1] - iz);
                if (dd < pd) { pd = dd; p = c; }
            }
            if (p == null) p = new[] { A.X, A.Z };
            A.Fr = new[] { A.X, A.Y, A.Z }; A.To = new[] { p[0], land.Underfoot(p[0], p[1]), p[1] }; A.Tx = p[0]; A.Tz = p[1]; A.U = 0;
            if (p[0] != A.X || p[1] != A.Z) A.H = Math.Atan2(p[1] - A.Z, p[0] - A.X);
        }

        // gzlStot() (G.gzlStot): false with no gazelles («Нет газелей») or with them already alert («Газели уже настороже»)
        public bool Stot()
        {
            if (!Init || St != Doing.Graze) return false;
            St = Doing.Alert; U = 0; A = Rand() * 6.283; Stots++;
            foreach (var g in G) { g.St = GDoing.Alert; g.T = .8 + g.Q * .12; g.Tx = g.X; g.Tz = g.Z; }
            return true;
        }

        void Hide() { Shown = false; NBody = NHorn = 0; }

        // updateGzl487(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Graze) { if ((T -= d) <= 0) Stot(); }
                else if (G.All(g => g.St == GDoing.Graze || g.St == GDoing.Walk)) { St = Doing.Graze; T = 14 + Rand() * 6; }
                foreach (var g in G)
                {
                    if (g.St == GDoing.Graze)
                    {
                        g.Nd = Math.Min(1, g.Nd + d * 1.5);
                        if ((g.T -= d) <= 0) { var p = Pick(g, g.X, g.Z, .25, .6); if (p != null) { g.Tx = p[0]; g.Tz = p[1]; g.St = GDoing.Walk; Walks++; } else g.T = 1; }
                    }
                    else if (g.St == GDoing.Walk)
                    {
                        g.Nd = Math.Max(.25, g.Nd - d * 1.5);
                        double dx = g.Tx - g.X, dz = g.Tz - g.Z, L = TerraMath.JsHypot(dx, dz), v = .14 * d;
                        double dh = Math.Atan2(dz, dx) - g.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); g.H += dh * Math.Min(1, d * 4);
                        if (L <= v) { g.X = g.Tx; g.Z = g.Tz; g.St = GDoing.Graze; g.T = 2.5 + Rand() * 3; } else { g.X += dx / L * v; g.Z += dz / L * v; }
                    }
                    else if (g.St == GDoing.Alert)
                    {
                        g.Nd = Math.Max(0, g.Nd - d * 4);
                        double dh = A - g.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); g.H += dh * Math.Min(1, d * 3);
                        if ((g.T -= d) <= 0) { g.St = GDoing.Stot; g.Nb = 3 + (int)Math.Floor(Rand() * 3); Bounce(g); }
                    }
                    else if (g.St == GDoing.Stot)
                    {
                        g.Nd = 0; g.U = Math.Min(1, g.U + d / .42); double gg = g.U; var F = g.Fr; var To = g.To;
                        g.X = F[0] + (To[0] - F[0]) * gg; g.Z = F[2] + (To[2] - F[2]) * gg; double gy = F[1] + (To[1] - F[1]) * gg; g.Y = gy + .24 * 4 * gg * (1 - gg); MaxUp = Math.Max(MaxUp, g.Y - gy);
                        if (gg >= 1)
                        {
                            g.Y = To[1]; Bounces++;
                            if (near && g.Q == 0) Tone?.Invoke(300, .04, .006, "sine", -40, 0);
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                            if (--g.Nb > 0) Bounce(g); else { g.St = GDoing.Stand; g.T = 1.2 + Rand(); }
                        }
                    }
                    else if (g.St == GDoing.Stand)
                    {
                        g.Nd = Math.Max(0, g.Nd - d * 3);
                        if ((g.T -= d) <= 0) { g.St = GDoing.Graze; g.T = 1 + Rand() * 2; }
                    }
                    if (g.St != GDoing.Stot) g.Y = land.Underfoot(g.X, g.Z);
                    else if (g.U >= 1) MaxGap = Math.Max(MaxGap, Math.Abs(g.Y - land.Underfoot(g.X, g.Z)));
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(g.X - X, g.Z - Z));
                }
            }
            Shown = true;
            int n = 0, nh = 0;
            foreach (var g in G)
            {
                var o = BodyAt[n++];
                o[0] = g.X; o[1] = g.Y; o[2] = g.Z; o[3] = -g.H; o[4] = g.St == GDoing.Graze ? -.08 * g.Nd : 0; o[5] = S; o[6] = -1.45 * g.Nd + (g.St == GDoing.Stot ? .12 : 0);
                if (g.Q == 0) nh++;
            }
            NBody = n; NHorn = nh;
        }
    }
}
