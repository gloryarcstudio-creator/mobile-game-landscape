// Turacos on the warm land's crowns (step U348), the prototype's updateTrk471 (TRK, trkTreeOk, trkFar, trkSpot, trkSite, trkOk,
// trkFly): every 8 s, until found or when one of its trees went, three grown warm-land trees are looked for (as the fish eagle's,
// not the fish eagle's, the hornbill's, the weavers', the galago's or the okapi's trees) whose crown tops are 1–2.4 apart each from
// each, their middle away from the other scenes (as the porcupine's) and 3 from the leopard, the galago's middle and the okapi;
// a spread nearest 1.7 first. Two turacos (violet-blue, a yellow face, a red crest) sit on the crown tops, hop to a new spot on the
// same crown every 1.5–3 s, call now and then (the crest up), and every 5–8 s (or on Fly()) one flies to another crown (.9 s, an
// arc .45 high) with its wings open, showing crimson. Shown while land 7 is open, the view under 30 and within 14 of their middle;
// they fade in and out. The chronicle and a message on the first flight seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Turacos
    {
        public const string CHRON = "trk471";       // «В лесу Тёплой земли по макушкам деревьев прыгали турако и, перелетая, вспыхивали алыми крыльями»
        public const string SEEN_T = "Турако перелетают по кронам";
        public const double SIZE = 2.1;             // TRK_S
        public const int PH3 = 100;                 // the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.trkHold)
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)
        public event Action<string, float> Toast;

        public enum Doing { Sit, Hop, Fly }
        public sealed class Bird { public int Q, Ti; public double A, R, X, Y, Z, H, T, U, Call, Wing, Ct; public double[] From, To; public Doing St; }

        // TRK
        public double K, Chk, Cx, Cz, Ft = 5, MinUp = 9, MaxOff, Tt;
        public int Sites, Flights, Hops, Calls;
        public bool Init, Said;
        public int[] Trees = new int[0];            // TRK.T
        public List<Bird> B = new List<Bird>();
        public readonly int[] Why = new int[4];     // TRK.why: trees, good, trios, far
        // drawn while Shown: the two turacos at BodyAt [x, y, z, turn about y, about z, size] (Euler YZX); NWing wings at WingAt [the
        // bird, turn about x, length]: on the bird moved (-.01, .07, 0), turned and stretched in z
        public bool Shown;
        public int NBody, NWing;
        public readonly double[][] BodyAt = new double[2][], WingAt = new double[4][];
        readonly LandShape land; readonly Lands lands; readonly FishEagle orl; readonly Hornbill klo; readonly Weavers wvr; readonly Galago glg; readonly Okapi okp;
        readonly Porcupine dkb; readonly Leopard leo;

        public Turacos(LandShape land, Lands lands, FishEagle orl, Hornbill klo, Weavers wvr, Galago glg, Okapi okp, Porcupine dkb, Leopard leo, int seed = 471)
        {
            this.land = land; this.lands = lands; this.orl = orl; this.klo = klo; this.wvr = wvr; this.glg = glg; this.okp = okp; this.dkb = dkb; this.leo = leo;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) BodyAt[k] = new double[6];
            for (int k = 0; k < 4; k++) WingAt[k] = new double[3];
        }

        // trkTreeOk(c)
        public bool TreeOk(int c)
        {
            if (!orl.TreeOk(c) || orl.Init && orl.C == c || klo.Init && (klo.C == c || klo.Fc == c) || wvr.Init && wvr.C == c || glg.Init && (glg.A == c || glg.B == c)
                || okp.Init && okp.C == c) return false;
            return true;
        }

        // trkFar(x, z)
        public bool Far(double x, double z)
        {
            if (!dkb.Far(x, z)) return false;
            if (leo.Init && TerraMath.JsHypot(x - leo.X, z - leo.Z) < 3) return false;
            if (glg.Init && TerraMath.JsHypot(x - glg.Mx, z - glg.Mz) < 3) return false;
            if (okp.Init && TerraMath.JsHypot(x - okp.B[0], z - okp.B[1]) < 3) return false;
            return true;
        }

        // trkSpot(c, a, r): a spot on tree c's crown, r out at a (lower further out)
        public double[] Spot(int c, double a, double r)
        {
            var t = orl.TreeTop(c); double sc = orl.TrunkAt(c)[2];
            double x = t[0] + Math.Cos(a) * r * sc, z = t[2] + Math.Sin(a) * r * sc; return new[] { x, land.Perch(c, sc, x, z, .01, t[1] + .02 - .1 * (r / .25) * (r / .25) * sc), z };
        }

        // trkSite()
        void Site()
        {
            Sites++;
            int[] best = null; double bs = 1e9, bx = 0, bz = 0;
            Array.Clear(Why, 0, Why.Length);
            var L = new List<int>();
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Obj[c] != Flora.T_TREE) continue;
                    Why[0]++;
                    if (!TreeOk(c)) continue;
                    Why[1]++;
                    L.Add(c);
                }
            var tp = new Dictionary<int, double[]>();
            foreach (int c in L) tp[c] = orl.TreeTop(c);
            Func<int, int, double> dd = (a, b) => { var p = tp[a]; var q = tp[b]; return TerraMath.JsHypot(p[0] - q[0], p[2] - q[2]); };
            foreach (int a in L)
            {
                var pa = tp[a];
                var N = L.Where(b => b != a && Math.Abs(tp[b][0] - pa[0]) < 2.5 && Math.Abs(tp[b][2] - pa[2]) < 2.5).ToList();
                for (int x = 0; x < N.Count; x++)
                    for (int y = x + 1; y < N.Count; y++)
                    {
                        int b = N[x], c = N[y];
                        if (!(a < b && b < c)) continue;
                        double d1 = dd(a, b), d2 = dd(b, c), d3 = dd(a, c);
                        if (Math.Min(d1, Math.Min(d2, d3)) < 1 || Math.Max(d1, Math.Max(d2, d3)) > 2.4) continue;
                        Why[2]++;
                        double cx = (pa[0] + tp[b][0] + tp[c][0]) / 3, cz = (pa[2] + tp[b][2] + tp[c][2]) / 3;
                        if (!Far(cx, cz)) continue;
                        Why[3]++;
                        double sc = Math.Abs((d1 + d2 + d3) / 3 - 1.7) + .01 * TerraMath.Hash(cx * 1.9, cz * 2.3);
                        if (sc < bs) { bs = sc; best = new[] { a, b, c }; bx = cx; bz = cz; }
                    }
            }
            if (best == null) { Init = false; return; }   // «Нет деревьев для турако»
            Trees = best; Cx = bx; Cz = bz;
            B = new List<Bird>();
            for (int q = 0; q < 2; q++)
            {
                double a = q * 2.4 + .6; var p = Spot(Trees[q], a, .18);
                B.Add(new Bird { Q = q, Ti = q, A = a, R = .18, X = p[0], Y = p[1], Z = p[2], H = a + Math.PI, St = Doing.Sit, T = 1 + q, U = 0, Call = 0, Wing = 0, Ct = 2 + q * 2.5 });
            }
            Ft = 5; Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 14;   // trkOk

        // trkFly() (G.trkFly): false when there are no turacos or both are already flying
        public bool Fly()
        {
            if (!Init) return false;                // «Нет турако»
            var b = B.FirstOrDefault(x => x.St == Doing.Sit);
            if (b == null) return false;            // «Турако уже летят»
            var o = B.FirstOrDefault(x => x != b);
            var opts = new[] { 0, 1, 2 }.Where(ti => ti != b.Ti && !(o != null && o.St != Doing.Fly && o.Ti == ti)).ToList();
            int t = opts.Count > 0 ? opts[(int)Math.Floor(Rand() * opts.Count)] : (b.Ti + 1) % 3;
            double a = Rand() * 6.283, r = .12 + Rand() * .12;
            b.From = new[] { b.X, b.Y, b.Z }; b.To = Spot(Trees[t], a, r); b.Ti = t; b.A = a; b.R = r; b.St = Doing.Fly; b.U = 0;
            b.H = Math.Atan2(b.To[2] - b.From[2], b.To[0] - b.From[0]);
            return true;
        }

        void Hide() { Shown = false; NBody = NWing = 0; }

        // updateTrk471(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || Trees.Any(c => land.Obj[c] != Flora.T_TREE || !orl.TreeOk(c))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                if ((Ft -= d) <= 0) { Ft = 5 + Rand() * 3; Fly(); }
                foreach (var b in B)
                {
                    b.Call = Math.Max(0, b.Call - d); b.Wing = Math.Max(0, b.Wing - d * 3);
                    if (b.St == Doing.Sit)
                    {
                        b.T -= d; b.Ct -= d;
                        var p = Spot(Trees[b.Ti], b.A, b.R); b.X = p[0]; b.Y = p[1]; b.Z = p[2];
                        if (b.Ct <= 0) { b.Ct = 4 + Rand() * 4; b.Call = 1; Calls++; if (near) Tone?.Invoke(520, .09, .012, "square", -160, 0); }
                        if (b.T <= 0)
                        {
                            b.T = 1.5 + Rand() * 1.5; b.From = new[] { b.X, b.Y, b.Z };
                            double a = b.A + (Rand() < .5 ? -1 : 1) * (.8 + Rand() * 1.2), r = .1 + Rand() * .14;
                            b.To = Spot(Trees[b.Ti], a, r); b.A = a; b.R = r; b.St = Doing.Hop; b.U = 0;
                            b.H = Math.Atan2(b.To[2] - b.From[2], b.To[0] - b.From[0]);
                        }
                    }
                    else if (b.St == Doing.Hop)
                    {
                        b.U = Math.Min(1, b.U + d / .3);
                        double f = b.U; var A = b.From; var Bt = b.To;
                        b.X = A[0] + (Bt[0] - A[0]) * f; b.Z = A[2] + (Bt[2] - A[2]) * f; b.Y = A[1] + (Bt[1] - A[1]) * f + .06 * 4 * f * (1 - f);
                        b.Wing = Math.Max(b.Wing, .4);
                        if (f >= 1) { b.St = Doing.Sit; Hops++; }
                    }
                    else
                    {
                        b.U = Math.Min(1, b.U + d / .9);
                        double f = b.U; var A = b.From; var Bt = b.To;
                        b.X = A[0] + (Bt[0] - A[0]) * f; b.Z = A[2] + (Bt[2] - A[2]) * f; b.Y = A[1] + (Bt[1] - A[1]) * f + .45 * 4 * f * (1 - f);
                        b.Wing = 1;
                        if (f >= 1)
                        {
                            b.St = Doing.Sit; b.T = 1.5 + Rand() * 1.5; Flights++;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    if (b.St == Doing.Sit) { double dh = b.A + Math.PI * .5 - b.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); b.H += dh * Math.Min(1, d * 2); }
                    var top = orl.TreeTop(Trees[b.Ti]);
                    if (b.St == Doing.Sit) MinUp = Math.Min(MinUp, top[1] + .05 - b.Y);
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(b.X - Cx, b.Z - Cz));
                }
            }
            Shown = true;
            int n = 0, nw = 0;
            foreach (var b in B)
            {
                double fl = b.St == Doing.Fly ? Math.Sin(Tt * 22 + b.Q) * .6 : 0;
                var o = BodyAt[n];
                o[0] = b.X; o[1] = b.Y; o[2] = b.Z; o[3] = -b.H; o[4] = b.Call > 0 ? .25 * Math.Sin(Math.PI * b.Call) : 0; o[5] = S;
                if (b.Wing > .05)
                    foreach (int sd in new[] { 1, -1 })
                    {
                        var w = WingAt[nw++];
                        w[0] = n; w[1] = sd > 0 ? -fl : Math.PI + fl; w[2] = b.Wing;
                    }
                n++;
            }
            NBody = n; NWing = nw;
        }
    }
}
