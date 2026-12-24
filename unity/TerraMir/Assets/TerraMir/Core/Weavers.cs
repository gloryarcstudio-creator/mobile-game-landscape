// Weaver birds on a tree of the warm land (step U310), the prototype's updateWvr433 (WVR, wvrFar, wvrSite, wvrTree, wvrSpot, wvrOk,
// wvrFly, wvrNext, wvrDone): every 6 s the tree is checked: a tree cell of the warm land with 4 or more open neighbours (the meerkats'
// srkGood), 2.5 from the zebras', elephants', giraffes', meerkats', rhino's and warthogs' spots, 2.5 from the warm spring, 5 from the
// smoking hill and 4 from the lake; the fewest tree neighbours first (each costs 3). Seven hanging spots on the crown's open side,
// .4 apart; at first four finished nests, one begun and two free. The builder male flies to an open spot by the tree, pecks up a
// grass strip, flies back and weaves 2.5 s at the nest (+.15); when it is done he hangs upside down under it 6 s, flapping and
// chirping; the dull female leaves her nest, flies in, looks 2 s at the entrance and moves in; then he begins the next free spot, or
// tears down the oldest empty nest (its fibres fall) and builds on it again. Two idle males hop between finished nests. Shown while
// land 7 is open, the view under 30 and the tree within 14 of it; they fade in and out. The chronicle and a message on the first
// display seen near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Weavers
    {
        public const string CHRON = "wvr433";       // «На дереве Тёплой земли ткачик сплёл гнездо и зазывает подругу, повиснув вниз головой»
        public const string SEEN_T = "Ткачик зазывает подругу!";
        public const double SIZE = 1.4, NEST = 1.1; // WVR_S, WVR_NS
        public const int NN = 7, NF = 16, PH3 = 100; // the nest spots, wvrF's count; the warm lands' first row
        public static readonly double[] FEMALE = { .62, .56, .4 }, FEMALE_WING = { .8, .72, .6 }, WHITE = { 1, 1, 1 };   // her dull tints; the males' none
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.wvrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Work { Fetch, Display, Tear }
        public enum Doing { Perch, In, Fly, Peck, Weave, Display, Out, Inspect, None }
        // a bird: its place, heading, what it does, its time, the nest it sits at, the flight (from, to, how far, how long) and what
        // comes after it, the wings' phase, how far it hangs upside down, and whether it carries a grass strip
        public sealed class Bird { public double X, Y, Z, H, T, U, Dur = 1, Flap, Up; public int At; public double[] F, To; public Doing St, Next = Doing.None; public bool Carry; }
        public sealed class Nest { public double P; public bool Occ; }
        public sealed class Fibre { public double X, Y, Z, R, Age; }

        // WVR
        public double K, Chk, Sc = 1, Oa, Tx, Tz, Top, T, Tt;
        public int Sites, C = -1, B = 4, Occ = 2, Trips, Accepted, Tears;
        public bool Init, Said;
        public Work St;
        public List<double[]> G = new List<double[]>();
        public Nest[] N = new Nest[0];
        public readonly Bird[] A = new Bird[4];
        public readonly List<Fibre> Fb = new List<Fibre>();
        // drawn while Shown: NNest nests at NestAt [x, y, z, turn about y, about x, about z, width, height, depth] (Euler YXZ); NBird
        // birds (not the female in her nest) at BirdAt [x, y, z, turn about y, about x, about z, size] (Euler YXZ), BirdOf the bird
        // drawn (3 is the dull female); on each two wings moved (0, .02, ±.02), turned WingA about x (and the left one half round
        // about y); on the bird GrassOf (-1 when none) the grass strip moved (.08, .014, 0) and turned GrassA about y; NFibre fibres at
        // FibreAt [x, y, z, r] turned (r, .7r, .3r) about x, y and z in the order YXZ (the prototype's Euler keeps its last order), sized FibreS
        public bool Shown;
        public int NNest, NBird, GrassOf = -1, NFibre;
        public double GrassA, FibreS;
        public readonly double[][] NestAt = new double[NN][], BirdAt = new double[4][], FibreAt = new double[NF][];
        public readonly int[] BirdOf = new int[4];
        public readonly double[] WingA = new double[8];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk; readonly Rhino rhn; readonly Warthogs wtg; readonly WarmSpring spring;

        public Weavers(LandShape land, Lands lands, Folk folk, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, Rhino rhn, Warthogs wtg, WarmSpring spring, int seed = 433)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.rhn = rhn; this.wtg = wtg; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < 4; q++) { A[q] = new Bird { St = q == 3 ? Doing.In : Doing.Perch, T = 2 + q, At = q }; BirdAt[q] = new double[7]; }
            for (int q = 0; q < NN; q++) NestAt[q] = new double[9];
            for (int q = 0; q < NF; q++) FibreAt[q] = new double[4];
        }

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // wvrFar(x, z)
        public bool Far(double x, double z)
        {
            var P = new List<double[]>();
            if (zbr.Init) { P.Add(zbr.A); P.Add(zbr.B); }
            if (ele.Init) { P.Add(ele.Hp); P.Add(ele.Sp); }
            if (grf.Init) P.AddRange(grf.S);
            if (srk.Init) P.AddRange(srk.M);
            if (rhn.Init) { P.Add(rhn.Hm); P.Add(rhn.P); }
            if (wtg.Init) P.Add(wtg.N);
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 2.5) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 5 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 4;
        }

        // wvrSite()
        public bool Site()
        {
            Sites++;
            int best = -1; double bs = -1e9; List<double[]> bG = null;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Obj[c] != Flora.T_TREE || lands.Hidden(c)) continue;
                    double x = i + .5, z = j + .5;
                    if (!Far(x, z)) continue;
                    var L = new List<double[]>(); int tr = 0;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++)
                        {
                            if (a == 0 && b == 0) continue;
                            if (srk.Good(x + a, z + b)) L.Add(new[] { x + a + (TerraMath.Hash(i + a, j + b) - .5) * .4, z + b + (TerraMath.Hash(j + b, i + a) - .5) * .4 });
                            else if (land.Inb(i + a, j + b) && land.Obj[land.Idx(i + a, j + b)] == Flora.T_TREE) tr++;
                        }
                    if (L.Count < 4) continue;
                    double sc = L.Count - tr * 3 + .01 * TerraMath.Hash(i * 1.9, j * .8);
                    if (sc > bs) { bs = sc; best = c; bG = L; }
                }
            if (best < 0) { Init = false; return false; }
            C = best; G = bG;
            double gx = 0, gz = 0;
            foreach (var g in bG) gz += g[1];
            foreach (var g in bG) gx += g[0];
            Oa = Math.Atan2(gz / bG.Count - (best / land.W + .5), gx / bG.Count - (best % land.W + .5));
            if (land.Canopy != null) { double off = Math.IEEERemainder(Oa - Math.PI / 2, 2 * Math.PI); Oa = Math.PI / 2 + Math.Max(-.8, Math.Min(.8, off)); }       // step U770: on the side that the camera looks at first
            var P0 = new[] { 1, 1, .3, 1, 0, 1, 0 };
            N = new Nest[NN];
            for (int q = 0; q < NN; q++) N[q] = new Nest { P = P0[q] };
            B = 2; Occ = 3; N[3].Occ = true; St = Work.Fetch; T = 1;
            Tree();
            var AT = new[] { 0, 3, 5, 3 };
            for (int q = 0; q < 4; q++)
            {
                var w = A[q]; w.At = AT[q]; w.St = q == 3 ? Doing.In : Doing.Perch; w.T = 2 + q; w.F = null; w.To = null; w.Carry = false;
                var p = Spot(w.At); w.X = p[0]; w.Y = p[1] + .01; w.Z = p[2];
            }
            Init = true;
            return true;
        }

        // wvrTree(): the tree's size and the top of its crown
        void Tree()
        {
            int i = C % land.W, j = C / land.W;
            Sc = (.85 + TerraMath.Hash(i + 13, j + 29) * .4) * Grown(C);
            // treeTop(c)
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x = i + .5 + (r1 - .5) * .36, z = j + .5 + (r2 - .5) * .36, s = (.85 + r3 * .4) * Grown(C);
            Tx = x + TerraMath.Wdx(x, z); Top = land.Treetop(C, s); Tz = z + TerraMath.Wdz(x, z);
        }

        // wvrSpot(q): the hanging spot q
        public double[] Spot(int q)
        {
            if (land.Canopy != null && land.Canopy.Rim(C, Sc, Oa + (q - 3) * .4, .84 + .12 * ((q * 37) % 7) / 7) is double[] rim) return new[] { rim[0], rim[1] + .04 * Sc, rim[2] };     // step U770
            double a = Oa + (q - 3) * .4, r = .6 * Sc * (.92 + .16 * ((q * 37) % 7) / 7), y = Top - .6 * Sc - .06 * ((q * 3) % 4) / 3.0;
            return new[] { Tx + Math.Cos(a) * r, y, Tz + Math.Sin(a) * r };
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(Tx - CamX(), Tz - CamZ()) < 14;   // wvrOk

        // wvrFly(B, to, st)
        static void Fly(Bird w, double[] to, Doing st)
        {
            w.F = new[] { w.X, w.Y, w.Z }; w.To = to; w.U = 0;
            w.Dur = Math.Max(.4, TerraMath.JsHypot(to[0] - w.X, to[1] - w.Y, to[2] - w.Z) / 1.3); w.St = Doing.Fly; w.Next = st;
        }

        // wvrNext(): the next free spot, or the oldest empty nest to tear down
        void Next()
        {
            for (int q = 0; q < NN; q++) if (N[q].P == 0) { B = q; N[q].P = .2; St = Work.Fetch; return; }
            int o = -1;
            for (int k = 1; k <= 7; k++) { int n = (B + k) % 7; if (!N[n].Occ && N[n].P >= 1) { o = n; break; } }
            if (o < 0) { St = Work.Fetch; return; }
            B = o; St = Work.Tear; T = 4; Tears++;
        }

        // wvrDone(): the nest being built nearly done (G.wvrDone), while fetching
        public bool Done()
        {
            if (!Init || St != Work.Fetch) return false;
            N[B].P = Math.Max(N[B].P, .9);
            return true;
        }

        void Hide() { Shown = false; NNest = NBird = NFibre = 0; GrassOf = -1; }

        // updateWvr433(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; Fb.Clear(); } Hide(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || land.Obj[C] != Flora.T_TREE || lands.Hidden(C)) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk;
            Tree();
            bool near = CamDist() < 24 && TerraMath.JsHypot(Tx - CamX(), Tz - CamZ()) < 10;
            if (!Hold)
            {
                double dd = d * m; Tt += dd;
                Bird M = A[0], F = A[3];
                // the builder
                if (M.St == Doing.Fly)
                {
                    M.U = Math.Min(1, M.U + dd / M.Dur);
                    if (M.U >= 1) { M.St = M.Next; M.T = M.St == Doing.Peck ? 1.2 : M.St == Doing.Weave ? 2.5 : M.St == Doing.Display ? 6 : 2; }
                }
                else if (M.St == Doing.Perch || M.St == Doing.Weave || M.St == Doing.Display || M.St == Doing.Peck) M.T -= d;
                if (M.St != Doing.Fly)
                {
                    var sp = Spot(B);
                    if (St == Work.Fetch)
                    {
                        if (M.St == Doing.Perch && M.T <= 0) { var g = G[(int)Math.Floor(Rand() * G.Count)]; Fly(M, new[] { g[0], land.StandY(g[0], g[1]) + .045, g[1] }, Doing.Peck); }
                        else if (M.St == Doing.Peck && M.T <= 0) { M.Carry = true; Fly(M, new[] { sp[0], sp[1] - .12 * SIZE * NEST, sp[2] }, Doing.Weave); }
                        else if (M.St == Doing.Weave && M.T <= 0)
                        {
                            M.Carry = false; Trips++; var n = N[B]; n.P = Math.Min(1, n.P + .15);
                            if (n.P >= 1) { St = Work.Display; M.St = Doing.Display; M.T = 6; } else { M.St = Doing.Perch; M.T = .3; }
                        }
                    }
                    else if (St == Work.Display)
                    {
                        if (M.St != Doing.Display) { M.St = Doing.Display; M.T = 6; }
                        M.X = sp[0]; M.Y = sp[1] - .3 * SIZE * NEST; M.Z = sp[2];
                        if (near && Rand() < dd * 6) { double f = 2600 + Rand() * 900; Tone?.Invoke(f, .05, .012, "sine", 500, 0); }
                        if (!Said && near)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                        if (F.St == Doing.In) F.St = Doing.Out;
                        if (M.T <= 0 && F.St == Doing.Inspect && F.T <= 0)
                        {
                            N[Occ].Occ = false; N[B].Occ = true; Occ = B; Accepted++; F.St = Doing.In; F.At = B; M.St = Doing.Perch; M.T = 1; Next();
                        }
                    }
                    else if (St == Work.Tear)
                    {
                        if (M.St != Doing.Weave) Fly(M, new[] { sp[0], sp[1] - .12 * SIZE * NEST, sp[2] }, Doing.Weave);
                        else
                        {
                            M.X = sp[0] + .04 * Math.Sin(Tt * 9); M.Y = sp[1] - .12 * SIZE * NEST; M.Z = sp[2];
                            var n = N[B]; n.P = Math.Max(.2, n.P - dd * .2); T -= d;
                            if (Rand() < dd * 5 && Fb.Count < 16)
                            {
                                var f = new Fibre { X = sp[0] + (Rand() - .5) * .1, Y = sp[1] - .12 };
                                f.Z = sp[2] + (Rand() - .5) * .1; f.R = Rand() * 3; Fb.Add(f);
                            }
                            if (T <= 0 && n.P <= .21) { St = Work.Fetch; M.St = Doing.Perch; M.T = .5; }
                        }
                    }
                }
                if (M.St == Doing.Weave && St != Work.Tear) { var sp = Spot(B); M.X = sp[0] + .05 * Math.Sin(Tt * 7); M.Y = sp[1] - .12 * SIZE * NEST; M.Z = sp[2]; }
                // the female: leaves her nest during the display, flies to the new one, looks it over and moves in
                if (F.St == Doing.Out)
                {
                    var o = Spot(Occ); F.X = o[0]; F.Y = o[1] - .28 * SIZE * NEST; F.Z = o[2];
                    var sp = Spot(B); Fly(F, new[] { sp[0] + .12, sp[1] - .18 * SIZE * NEST, sp[2] }, Doing.Inspect);
                }
                else if (F.St == Doing.Fly) { F.U = Math.Min(1, F.U + dd / F.Dur); if (F.U >= 1) { F.St = F.Next; F.T = 2; } }
                else if (F.St == Doing.Inspect) F.T -= d;
                // the idle males hop between nests
                for (int q = 1; q < 3; q++)
                {
                    var w = A[q];
                    if (w.St == Doing.Fly) { w.U = Math.Min(1, w.U + dd / w.Dur); if (w.U >= 1) { w.St = Doing.Perch; w.T = 4 + Rand() * 4; } }
                    else if ((w.T -= d) <= 0)
                    {
                        int a = (int)Math.Floor(Rand() * 7);
                        for (int k = 0; k < 7 && (N[a].P < 1 || a == A[3 - q].At || a == B); k++) a = (a + 1) % 7;
                        w.At = a; var p = Spot(a); Fly(w, new[] { p[0], p[1] + .01, p[2] }, Doing.Perch);
                    }
                }
                foreach (var w in A)
                {
                    if (w.St == Doing.Fly)
                    {
                        double e = w.U; var f = w.F; var to = w.To;
                        w.X = f[0] + (to[0] - f[0]) * e; w.Z = f[2] + (to[2] - f[2]) * e; w.Y = f[1] + (to[1] - f[1]) * e + Math.Sin(Math.PI * e) * .25;
                        if (TerraMath.JsHypot(to[0] - f[0], to[2] - f[2]) > .02) w.H = Math.Atan2(to[2] - f[2], to[0] - f[0]);
                    }
                    else if (w.St == Doing.Perch && w != M) { var p = Spot(w.At); w.X = p[0]; w.Y = p[1] + .01; w.Z = p[2]; }
                    else if (w.St == Doing.Perch && w == M && St == Work.Fetch) { var p = Spot(B); w.X = p[0]; w.Y = p[1] + .01; w.Z = p[2]; }
                    else if (w.St == Doing.Inspect) { var sp = Spot(B); w.X = sp[0] + .1; w.Y = sp[1] - .27 * SIZE * NEST; w.Z = sp[2]; w.H = Math.PI; }
                    bool fl = w.St == Doing.Fly || w.St == Doing.Display || (w.St == Doing.Weave && Math.Sin(Tt * 3 + w.At) > .6);
                    w.Flap += fl ? dd * (w.St == Doing.Display ? 40 : 28) : 0;
                    w.Up = w.St == Doing.Display ? 1 : w.St == Doing.Weave ? .5 : 0;
                }
                foreach (var p in Fb) { p.Age += dd; p.Y -= .35 * dd; p.R += dd * 3; }
                Fb.RemoveAll(p => !(p.Age < 2.5 && p.Y > land.StandY(p.X, p.Z)));
            }
            Shown = true;
            // the nests
            int nn = 0;
            for (int q = 0; q < NN; q++)
            {
                var o = N[q]; if (o.P <= 0) continue;
                var sp = Spot(q);
                double sw = .08 * Math.Sin(Tt * 1.3 + q * 1.7) + (A[0].St == Doing.Weave ? (q == B ? .05 * Math.Sin(Tt * 9) : 0) : 0), g = S * NEST * (.35 + .65 * o.P);
                var u = NestAt[nn++]; u[0] = sp[0]; u[1] = sp[1]; u[2] = sp[2]; u[3] = q * .9; u[4] = sw; u[5] = .06 * Math.Cos(Tt * 1.1 + q); u[6] = g; u[7] = S * NEST; u[8] = g;
            }
            NNest = nn;
            // the birds, their wings and the grass strip
            int nb = 0; GrassOf = -1;
            for (int q = 0; q < 4; q++)
            {
                var w = A[q]; if (w.St == Doing.In) continue;
                double up = w.Up, pitch = up > .9 ? Math.PI * .5 : up > .4 ? -.6 : 0;
                var u = BirdAt[nb]; u[0] = w.X; u[1] = w.Y; u[2] = w.Z; u[3] = -w.H; u[4] = up > .9 ? Math.PI : 0; u[5] = pitch; u[6] = S;
                BirdOf[nb] = q;
                double fa = (w.St == Doing.Fly || w.St == Doing.Display || w.St == Doing.Weave) ? .9 * Math.Sin(w.Flap) : .15;
                double fold = w.St == Doing.Perch || w.St == Doing.Inspect || w.St == Doing.Peck ? -.9 : 0;
                WingA[2 * nb] = fa + fold; WingA[2 * nb + 1] = -(fa + fold);
                if (w.Carry && GrassOf < 0) { GrassOf = nb; GrassA = .6 + .2 * Math.Sin(Tt * 6); }
                nb++;
            }
            NBird = nb;
            int nf = 0;
            foreach (var p in Fb) { var u = FibreAt[nf++]; u[0] = p.X; u[1] = p.Y; u[2] = p.Z; u[3] = p.R; }
            NFibre = nf; FibreS = kk;
        }
    }
}
