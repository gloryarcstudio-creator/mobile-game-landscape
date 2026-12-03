// Vultures on the warm land's crowns (step U354), the prototype's updateGyp477 (GYP, gypTreeOk, gypSite, gypSpot, gypOk, gypSoar):
// every 8 s, until found or when one of its trees went, two grown warm-land trees are looked for (as the colobus', not the colobus'
// own) whose crown tops are 1.2–2.4 apart, their middle away from the other scenes (as the turacos') and 3.5 from the turacos and
// the colobus; a gap nearest 1.8 first. Three vultures (dark brown, a pale ruff, a bare pink head, a hooked bill; broad wings with
// dark fingers) perch on the crown tops (two on the first, one on the second), hunched, turning now and then; each spreads its
// wings in the sun for 3–5 s every 8–14 s; every 7–11 s (or on Soar()) a perched one lifts off (1.2 s), soars in wide circles (1.6–2.2
// out) 3.2–4 over the crowns for 12–18 s and glides back down to its perch (1.8 s). Shown while land 7 is open, the view under 30
// and within 14 of their middle; they fade in and out. The chronicle and a message on the first soar seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Vultures
    {
        public const string CHRON = "gyp477";       // «Над лесом тёплой земли грифы поднимались с верхушек деревьев и широкими кругами парили высоко в небе»
        public const string SEEN_T = "Грифы парят над лесом";
        public const double SIZE = 2.6;             // GYP_S
        public const int N = 3, PH3 = 100;          // vultures; the warm lands' first row
        static readonly double[][] SLOTS = { new[] { 0, 0, .16 }, new[] { 0, 3.14, .16 }, new[] { 1, 1.6, 0 } };   // tree, angle, out
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.gypHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)

        public enum Doing { Perch, Sun, Up, Soar, Down }
        public sealed class Vulture
        {
            public int I, Ti; public Doing St;
            public double Sa, Sr, H, Th, X, Y, Z, P = .45, Rl, Sw = 1.35, Fl = -.25, Ws = .5, T, Tt, U, A, R = 1.8, Hg = 3.5, Fh, Sd = 4;
            public double[] Fr;
        }

        // GYP
        public double K, Chk, Mx, Mz, Top, St = 7, MinUp = 9, MaxOff, MaxUp, Tt;
        public int Sites, Soars, Lands, Suns;
        public bool Init, Said;
        public int[] Trees = new int[0];            // GYP.T
        public List<Vulture> V = new List<Vulture>();
        public readonly int[] Why = new int[4];     // GYP.why: trees, good, pairs, far
        // drawn while Shown: NBody vultures at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); their wings at WingAt
        // [about x, about y, length] on the body, moved (-.005, .11, 0) (Euler XYZ), right then left for each
        public bool Shown;
        public int NBody, NWing;
        public readonly double[][] BodyAt = new double[N][], WingAt = new double[N * 2][];
        readonly LandShape land; readonly Lands lands; readonly FishEagle orl; readonly Turacos trk; readonly Colobus klb;

        public Vultures(LandShape land, Lands lands, FishEagle orl, Turacos trk, Colobus klb, int seed = 477)
        {
            this.land = land; this.lands = lands; this.orl = orl; this.trk = trk; this.klb = klb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[7];
            for (int k = 0; k < N * 2; k++) WingAt[k] = new double[3];
        }

        // gypTreeOk(c)
        public bool TreeOk(int c) => klb.TreeOk(c) && !(klb.Init && klb.Trees.Contains(c));

        // gypSite()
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
            foreach (int a in L)
            {
                var pa = tp[a];
                foreach (int b in L)
                {
                    if (b == a) continue;
                    var pb = tp[b]; double dd = TerraMath.JsHypot(pa[0] - pb[0], pa[2] - pb[2]);
                    if (dd < 1.2 || dd > 2.4) continue;
                    Why[2]++;
                    double mx = (pa[0] + pb[0]) / 2, mz = (pa[2] + pb[2]) / 2;
                    if (!trk.Far(mx, mz) || trk.Init && TerraMath.JsHypot(mx - trk.Cx, mz - trk.Cz) < 3.5 || klb.Init && TerraMath.JsHypot(mx - klb.Cx, mz - klb.Cz) < 3.5) continue;
                    Why[3]++;
                    double sc = Math.Abs(dd - 1.8) + .01 * TerraMath.Hash(mx * 1.7, mz * 2.9) + (orl.TrunkAt(a)[2] < orl.TrunkAt(b)[2] ? .005 : 0);
                    if (sc < bs) { bs = sc; best = new[] { a, b }; bx = mx; bz = mz; }
                }
            }
            if (best == null) { Init = false; return; }   // «Нет деревьев для грифов»
            Trees = best; Mx = bx; Mz = bz; Top = Math.Max(orl.TreeTop(Trees[0])[1], orl.TreeTop(Trees[1])[1]);
            V = new List<Vulture>();
            for (int i = 0; i < N; i++)
            {
                var sl = SLOTS[i];
                var v = new Vulture { I = i, Ti = (int)sl[0], Sa = sl[1], Sr = sl[2], St = Doing.Perch, H = TerraMath.Hash(i * 2.3, Mx) * 6.283 };
                v.T = 8 + i * 3 + Rand() * 4; v.Tt = 2 + Rand() * 2;
                V.Add(v);
            }
            foreach (var v in V) { v.Th = v.H; var sp = Spot(v); v.X = sp[0]; v.Y = sp[1]; v.Z = sp[2]; }
            Init = true;
        }

        double[] Spot(Vulture v) => trk.Spot(Trees[v.Ti], v.Sa, v.Sr);   // gypSpot

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(Mx - CamX(), Mz - CamZ()) < 14;   // gypOk

        // gypSoar() (G.gypSoar): false when there are no vultures or none is perched
        public bool Soar()
        {
            if (!Init) return false;                // «Нет грифов»
            var C = V.Where(o => o.St == Doing.Perch).ToList();
            if (C.Count == 0) return false;         // «Грифы заняты»
            var v = C[(int)Math.Floor(Rand() * C.Count)];
            v.St = Doing.Up; v.U = 0; v.Fr = new[] { v.X, v.Y, v.Z }; v.A = Math.Atan2(v.Z - Mz, v.X - Mx) + .6;
            v.R = 1.6 + Rand() * .6; v.Hg = 3.2 + Rand() * .8; v.T = 12 + Rand() * 6; Soars++;
            return true;
        }

        double[] Circle(Vulture v, double tt) => new[] { Mx + Math.Cos(v.A) * v.R, Top + v.Hg + .15 * Math.Sin(tt * .5 + v.I), Mz + Math.Sin(v.A) * v.R };   // cp(v)

        void Hide() { Shown = false; NBody = NWing = 0; }

        // updateGyp477(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || Trees.Any(c => land.Obj[c] != Flora.T_TREE)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(Mx - CamX(), Mz - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; double tt = Tt;
                if ((St -= d) <= 0) { St = 7 + Rand() * 4; if (V.Count(o => o.St == Doing.Perch) >= 2) Soar(); }
                foreach (var v in V)
                {
                    if (v.St == Doing.Perch || v.St == Doing.Sun)
                    {
                        var sp = Spot(v); v.X = sp[0]; v.Y = sp[1]; v.Z = sp[2]; MinUp = Math.Min(MinUp, v.Y - orl.TreeTop(Trees[v.Ti])[1]); v.Rl = 0;
                        if ((v.Tt -= d) <= 0) { v.Tt = 2 + Rand() * 2.5; v.Th = v.H + (Rand() - .5) * 1.6; }
                        double dh = v.Th - v.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); v.H += dh * Math.Min(1, d * 2);
                        if (v.St == Doing.Perch)
                        {
                            v.P = .45; v.Sw = 1.35; v.Fl = -.25; v.Ws = .5;
                            if ((v.T -= d) <= 0) { v.St = Doing.Sun; v.T = v.Sd = 3 + Rand() * 2; Suns++; }
                        }
                        else
                        {
                            double e = Math.Min(1, Math.Min((v.Sd - v.T) * 3, v.T * 3));
                            v.P = .45 - .25 * Math.Max(0, e); v.Sw = 1.35 - 1.5 * Math.Max(0, e); v.Fl = -.25 + .65 * Math.Max(0, e); v.Ws = .5 + .5 * Math.Max(0, e);
                            if ((v.T -= d) <= 0) { v.St = Doing.Perch; v.T = 8 + Rand() * 6; }
                        }
                    }
                    else if (v.St == Doing.Up)
                    {
                        v.U = Math.Min(1, v.U + d / 1.2); v.A += .32 * d;
                        double g = v.U * v.U * (3 - 2 * v.U); var B = Circle(v, tt); var A = v.Fr; double nx = A[0] + (B[0] - A[0]) * g, nz = A[2] + (B[2] - A[2]) * g;
                        if (TerraMath.JsHypot(nx - v.X, nz - v.Z) > 1e-4) v.H = Math.Atan2(nz - v.Z, nx - v.X);
                        v.X = nx; v.Z = nz; v.Y = A[1] + (B[1] - A[1]) * g; v.P = .25 * (1 - v.U); v.Rl = .25 * v.U; v.Sw = 1.35 * Math.Max(0, 1 - v.U * 3); v.Ws = .5 + .5 * Math.Min(1, v.U * 3);
                        v.Fl = Math.Sin(tt * 7 + v.I) * .6 * (1 - v.U) + .12 * v.U;
                        if (v.U >= 1) v.St = Doing.Soar;
                    }
                    else if (v.St == Doing.Soar)
                    {
                        v.A += .32 * d; var B = Circle(v, tt); v.X = B[0]; v.Y = B[1]; v.Z = B[2]; v.H = v.A + 1.571; v.P = 0; v.Rl = .3; v.Sw = 0; v.Ws = 1;
                        v.Fl = .12 + (((tt + v.I * 2) % 6) < .6 ? Math.Sin(tt * 6) * .35 : 0); MaxUp = Math.Max(MaxUp, v.Y - Top);
                        if ((v.T -= d) <= 0) { v.St = Doing.Down; v.U = 0; v.Fr = new[] { v.X, v.Y, v.Z }; v.Fh = v.H; }
                    }
                    else
                    {
                        v.U = Math.Min(1, v.U + d / 1.8);
                        double g = v.U * v.U * (3 - 2 * v.U); var B = Spot(v); var A = v.Fr; double nx = A[0] + (B[0] - A[0]) * g, nz = A[2] + (B[2] - A[2]) * g;
                        if (v.U < .85 && TerraMath.JsHypot(nx - v.X, nz - v.Z) > 1e-4) v.H = Math.Atan2(nz - v.Z, nx - v.X);
                        v.X = nx; v.Z = nz; v.Y = A[1] + (B[1] - A[1]) * Math.Pow(g, .8); v.Rl = .3 * (1 - v.U); v.P = v.U > .75 ? .5 * (v.U - .75) * 4 : 0;
                        v.Sw = v.U > .8 ? 1.35 * (v.U - .8) * 5 : 0; v.Ws = 1 - .5 * Math.Max(0, (v.U - .8) * 5);
                        v.Fl = v.U > .6 && v.U < .9 ? Math.Sin(tt * 9 + v.I) * .7 : .12;
                        if (v.U >= 1) { v.St = Doing.Perch; v.T = 6 + Rand() * 6; v.Th = v.H; Lands++; if (near) Tone?.Invoke(180, .06, .01, "sine", -40, 0); }
                    }
                    if (v.St == Doing.Soar && !Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(v.X - Mx, v.Z - Mz));
                }
            }
            Shown = true;
            int n = 0, nw = 0;
            foreach (var v in V)
            {
                var o = BodyAt[n++];
                o[0] = v.X; o[1] = v.Y; o[2] = v.Z; o[3] = -v.H; o[4] = v.P; o[5] = v.Rl; o[6] = S;
                for (int sd = 0; sd < 2; sd++)
                {
                    var w = WingAt[nw++];
                    w[0] = sd == 0 ? -v.Fl : Math.PI + v.Fl; w[1] = -v.Sw; w[2] = v.Ws;
                }
            }
            NBody = n; NWing = nw;
        }
    }
}
