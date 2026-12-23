// Jacanas on lily pads at the warm land's lake (step U328), the prototype's updateJcn451 (JCN, jcnSite, jcnBlock, jcnOk, jcnHide,
// jcnStep, jcnPadNear, jcnBird): every 8 s until found the place is looked for: lake points (the hippo's lake cells, 4×4 points
// each) .08–.5 deep, 1.6 from every deep cell's middle, 2 from the elephants' shore spot and 1.6 from the hippo; the point with
// the most such points within .65 (10 or more) is the middle, and 14 pads (sized .075–.11) lie on those points .17 apart, with 3
// lily flowers. The father (chestnut, black neck and head, white throat, blue shield, long toes; drawn 1.6 times true size)
// walks .12 a second pad to pad (within .4) and pecks; two buff chicks wander the pads within .45 of him. Every 25–35 s, when the
// fish eagle dives within 3, or on Hide(): the chicks run to him, he lowers his wings into a tent and they are lifted against his
// belly (shrunk inside) so only their legs dangle, 5 s, then out. The eagle does not fish within 1 of the pads and the hippo may
// not swim into them (Block). Shown while land 7 is open, the view under 30 and the pads within 14 of it; they fade in and out.
// The chronicle and a message on the first hide seen near. Looks and sound only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Jacanas
    {
        public const string CHRON = "jcn451";       // «Самец яканы спрятал птенцов под крыльями: торчат только длинные ноги»
        public const string SEEN_T = "Якана прячет птенцов под крыльями";
        public const double SIZE = 1.6;             // JCN_S
        public const int NP = 14, NF = 3;           // jcnP's and jcnF's counts
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.jcnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Mood { Calm, Gather, Hide }
        public enum Doing { Peck, Walk, Wait, Run }
        public sealed class Pad { public double X, Z, R, A, Dip; }
        public sealed class Bird { public double X, Z, H, T, Ph, Tent, Tuck; public int To = -1, Pad; public Doing St; }

        // JCN
        public double K, Chk, X, Z, HT = 30, Ht, Tt, DeepD = 9;
        public int Sites, Hides, Walks, Pecks;
        public bool Init, Said;
        public Mood St;
        public List<Pad> P = new List<Pad>();
        public List<double[]> Fl = new List<double[]>();   // the flowers [x, z]
        public readonly Bird A = new Bird { T = 2 };       // the father
        public List<Bird> C = new List<Bird>();            // the chicks
        // drawn while Shown: NPad pads at PadAt [x, y, z, turn about y, size across, size up]; NFlower flowers at FlowerAt [x, y, z,
        // size]; the father at BirdAt[0] and NChick chicks at BirdAt[1…] [x, y, z, turn about y, size, lift, peck, leg swing, shrink]:
        // two legs on each moved (0, .13 + lift, ±.02), swung ±swing about z and stretched (1, (.13 + lift) / .13, 1); the body moved
        // (0, lift, 0), turned peck about z and shrunk; while WingsShown the father's two wings moved (-.01, .19, ±.034) on his body,
        // turned ±WingX about x
        public bool Shown, WingsShown;
        public int NPad, NFlower, NChick;
        public double WingX;
        public readonly double[][] PadAt = new double[NP][], FlowerAt = new double[NF][], BirdAt = new double[3][];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Hippo bgm; readonly FishEagle orl;

        public Jacanas(LandShape land, Lands lands, Elephants ele, Hippo bgm, FishEagle orl, int seed = 451)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.bgm = bgm; this.orl = orl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NP; q++) PadAt[q] = new double[6];
            for (int q = 0; q < NF; q++) FlowerAt[q] = new double[4];
            for (int q = 0; q < 3; q++) BirdAt[q] = new double[9];
        }

        public Func<LandShape, List<int>> Shallows;   // step U673: other shallows than the elephants' lake (IslandWaters)

        // jcnSite()
        public bool Site()
        {
            Sites++;
            double LX = Elephants.LX, LZ = Elephants.LZ;
            var deep = new List<double[]>(); var L = new List<int[]>();
            if (Shallows != null)
                foreach (int c in Shallows(land))
                {
                    if (land.Heights[c] < 0) deep.Add(new[] { c % land.W + .5, c / land.W + .5 });
                    L.Add(new[] { c % land.W, c / land.W });
                }
            else for (int j = (int)Math.Floor(LZ - 5); j <= (int)Math.Ceiling(LZ + 5); j++)
                for (int i = (int)Math.Floor(LX - 5); i <= (int)Math.Ceiling(LX + 5); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Heights[c] >= 2 || land.BridgeAt[c] != 0 || TerraMath.JsHypot(i + .5 - LX, j + .5 - LZ) >= 4.6) continue;
                    if (land.Heights[c] == 0) deep.Add(new[] { i + .5, j + .5 });
                    L.Add(new[] { i, j });
                }
            var G = new List<double[]>();
            foreach (var ij in L)
                for (int b = 0; b < 4; b++)
                    for (int a = 0; a < 4; a++)
                    {
                        double x = ij[0] + .125 + a * .25, z = ij[1] + .125 + b * .25, dp = LandShape.WATER - land.SampleY(x, z);
                        if (dp < .08 || dp > .5) continue;
                        if (ele.Init && TerraMath.JsHypot(x - ele.Sp[0], z - ele.Sp[1]) < 2) continue;
                        double dd = 9;
                        foreach (var q in deep) dd = Math.Min(dd, TerraMath.JsHypot(x - q[0], z - q[1]));
                        if (dd < 1.6) continue;
                        if (bgm.Init && TerraMath.JsHypot(x - bgm.X, z - bgm.Z) < 1.6) continue;
                        G.Add(new[] { x, z, dd });
                    }
            double[] best = null; double bs = 0;
            foreach (var p in G)
            {
                double n = G.Count(q => TerraMath.JsHypot(q[0] - p[0], q[1] - p[1]) <= .65) + .01 * TerraMath.Hash(p[0] * 3, p[1] * 7);
                if (n >= 10 && n > bs) { bs = n; best = p; }
            }
            if (best == null) { Init = false; return false; }   // «Нет мелководья для якан»
            X = best[0]; Z = best[1]; DeepD = best[2];
            var near = G.FindAll(q => TerraMath.JsHypot(q[0] - best[0], q[1] - best[1]) <= .65);
            var pads = new List<Pad>();
            for (int n = 0; n < 200 && pads.Count < NP; n++)
            {
                var q = near[(int)Math.Floor(TerraMath.Hash(n * 1.7 + best[0], n * 2.3 + best[1]) * near.Count)];
                double x = q[0] + (TerraMath.Hash(n, 3.1) - .5) * .2, z = q[1] + (TerraMath.Hash(4.7, n) - .5) * .2, dp = LandShape.WATER - land.SampleY(x, z);
                if (dp < .06 || TerraMath.JsHypot(x - best[0], z - best[1]) > .7) continue;
                if (pads.All(p => TerraMath.JsHypot(p.X - x, p.Z - z) >= .17))
                    pads.Add(new Pad { X = x, Z = z, R = .075 + .035 * TerraMath.Hash(x * 9, z * 5), A = TerraMath.Hash(z * 3, x * 11) * 6.283, Dip = 0 });
            }
            if (pads.Count < 8) { Init = false; return false; }   // «Мало места для кувшинок»
            P = pads;
            Fl = new[] { 1, 4, 7 }.Where(q => q < pads.Count).Select(q => { var p = pads[q]; return new[] { p.X + Math.Cos(p.A + 2) * p.R * .45, p.Z + Math.Sin(p.A + 2) * p.R * .45 }; }).ToList();
            A.Pad = 0; A.X = pads[0].X; A.Z = pads[0].Z; A.St = Doing.Peck; A.T = 2; A.Tent = 0;
            C = new[] { 1, 2 }.Select(q => { int k = Math.Min(q * 3, pads.Count - 1); return new Bird { Pad = k, X = pads[k].X, Z = pads[k].Z, H = 0, St = Doing.Peck, T = 1 + q, To = -1, Ph = q, Tuck = 0 }; }).ToList();
            St = Mood.Calm; HT = 30; Init = true;
            return true;
        }

        // jcnBlock(x0, z0, x1, z1): the hippo may not swim into the lily pads (a step ending within 1.25 and closer is refused)
        public bool Block(double x0, double z0, double x1, double z1)
        {
            if (!Init) return false;
            double d1 = TerraMath.JsHypot(x1 - X, z1 - Z);
            return d1 < 1.25 && d1 < TerraMath.JsHypot(x0 - X, z0 - Z);
        }

        // JCN.init and within r of the pads' middle (the eagle does not fish within 1)
        public bool Near(double x, double z, double r) => Init && TerraMath.JsHypot(x - X, z - Z) < r;

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // jcnOk

        // jcnHide() (G.jcnHide): false when there are no jacanas or they are already hiding
        public bool Hide()
        {
            if (!Init) return false;                // «Нет якан»
            if (St != Mood.Calm) return false;      // «Уже прячутся»
            St = Mood.Gather; Ht = 0; Hides++; HT = 25 + Rand() * 10;
            foreach (var c in C) c.St = Doing.Run;
            A.St = Doing.Wait;
            return true;
        }

        // jcnStep(o, tx, tz, sp, d): true when there
        static bool Step(Bird o, double tx, double tz, double sp, double d)
        {
            double dx = tx - o.X, dz = tz - o.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .01) return true;
            double v = Math.Min(L, sp * d); o.X += dx / L * v; o.Z += dz / L * v;
            double dh = Math.Atan2(dz, dx) - o.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            o.H += dh * Math.Min(1, d * 6); o.Ph += d * 14;
            return false;
        }

        // jcnPadNear(x, z, r, not): a random pad within r, not that one; -1 when none
        int PadNear(double x, double z, double r, int not)
        {
            var c = new List<int>();
            for (int i = 0; i < P.Count; i++) if (i != not && TerraMath.JsHypot(P[i].X - x, P[i].Z - z) <= r) c.Add(i);
            return c.Count > 0 ? c[(int)Math.Floor(Rand() * c.Count)] : -1;
        }

        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                foreach (var p in P) p.Dip = Math.Max(0, p.Dip - d * .05);
                if (St == Mood.Calm && ((HT -= d) <= 0 || (orl.Init && orl.St == FishEagle.Doing.Dive && TerraMath.JsHypot(orl.X - X, orl.Z - Z) < 3))) Hide();
                if (St == Mood.Calm)
                {
                    if (A.St == Doing.Walk)
                    {
                        if (Step(A, P[A.To].X, P[A.To].Z, .12, d)) { A.Pad = A.To; A.St = Doing.Peck; A.T = 1 + Rand() * 2; P[A.Pad].Dip = .008; }
                    }
                    else if (A.St == Doing.Peck || A.St == Doing.Wait)
                    {
                        A.St = Doing.Peck;
                        if ((A.T -= d) <= 0)
                        {
                            int n = PadNear(P[A.Pad].X, P[A.Pad].Z, .4, A.Pad);
                            if (n >= 0) { A.To = n; A.St = Doing.Walk; Walks++; } else A.T = 1;
                        }
                        else if (Rand() < d * .8) Pecks++;
                    }
                    foreach (var c in C)
                    {
                        c.Tuck = Math.Max(0, c.Tuck - d * 2);
                        if (c.St == Doing.Walk)
                        {
                            if (Step(c, P[c.To].X, P[c.To].Z, .1, d)) { c.Pad = c.To; c.St = Doing.Peck; c.T = 1 + Rand() * 2.5; }
                        }
                        else
                        {
                            c.St = Doing.Peck;
                            if ((c.T -= d) <= 0)
                            {
                                int n = PadNear(A.X, A.Z, .45, c.Pad);
                                if (n >= 0) { c.To = n; c.St = Doing.Walk; } else c.T = 1;
                            }
                        }
                    }
                }
                else if (St == Mood.Gather)
                {
                    A.Tent = Math.Min(1, A.Tent + d * 2);
                    bool all = true;
                    for (int i = 0; i < C.Count; i++)
                    {
                        var c = C[i]; int sd = i != 0 ? -1 : 1;
                        double bx = A.X - Math.Cos(A.H) * .02 - Math.Sin(A.H) * .035 * sd, bz = A.Z - Math.Sin(A.H) * .02 + Math.Cos(A.H) * .035 * sd;
                        if (!Step(c, bx, bz, .3, d)) all = false;
                        else { c.Tuck = Math.Min(1, c.Tuck + d * 3); c.H = A.H; }
                        if (c.Tuck < 1) all = false;
                    }
                    if (all)
                    {
                        St = Mood.Hide; Ht = 5;
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        if (near) Tone?.Invoke(1900, .06, .015, "triangle", -300, 0);
                    }
                }
                else if ((Ht -= d) <= 0)
                {
                    St = Mood.Calm; A.St = Doing.Peck; A.T = 1.5;
                    foreach (var c in C) { c.St = Doing.Walk; c.To = PadNear(A.X, A.Z, .45, A.Pad); if (c.To < 0) c.To = A.Pad; }
                }
                if (St == Mood.Calm) A.Tent = Math.Max(0, A.Tent - d * 1.5);
            }
            Shown = true;
            int np = 0;
            foreach (var p in P)
            {
                var o = PadAt[np++]; o[0] = p.X; o[1] = LandShape.WATER + .004 - p.Dip; o[2] = p.Z; o[3] = p.A; o[4] = p.R * K; o[5] = K;
                if (np >= NP) break;
            }
            NPad = np;
            NFlower = Math.Min(Fl.Count, NF);
            for (int i = 0; i < NFlower; i++) { var f = FlowerAt[i]; f[0] = Fl[i][0]; f[1] = LandShape.WATER + .008; f[2] = Fl[i][1]; f[3] = K * 1.3; }
            double tall = .02 * A.Tent, pk = A.St == Doing.Peck && St == Mood.Calm ? -.35 * Math.Max(0, Math.Sin(Tt * 5)) : 0;
            Pose(BirdAt[0], A, 1, tall, pk, 0, 1);
            WingsShown = A.Tent > .05; WingX = -.15 - .75 * A.Tent;
            NChick = Math.Min(C.Count, 2);
            for (int i = 0; i < NChick; i++)
            {
                var c = C[i];
                Pose(BirdAt[1 + i], c, .6, 0, c.St == Doing.Peck ? -.3 * Math.Max(0, Math.Sin(Tt * 4 + i * 2)) : 0, c.Tuck * .085 * SIZE * K, 1 - .7 * c.Tuck);
            }
        }

        // jcnBird's pose: [x, y, z, turn about y, size, lift, peck, leg swing, shrink]
        void Pose(double[] o, Bird b, double sc, double tall, double peck, double lift, double ts)
        {
            o[0] = b.X; o[1] = LandShape.WATER + .006 + lift; o[2] = b.Z; o[3] = -b.H; o[4] = SIZE * K * sc; o[5] = tall; o[6] = peck;
            o[7] = b.St == Doing.Walk || b.St == Doing.Run ? Math.Sin(b.Ph) * .4 : 0; o[8] = ts;
        }

        void Blank() { Shown = WingsShown = false; NPad = NFlower = NChick = 0; }
    }
}
