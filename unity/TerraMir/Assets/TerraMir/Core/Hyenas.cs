// Two spotted hyenas near the lioness and her cubs on the warm land (step U390), the prototype's updateHyn513 (HYN, hynInit,
// hynOk, hynCome, hynWalk): when her place changes a lurk spot L is chosen 4 (3.6, 4.4) out from her in one of 16 directions, on the
// meerkats' good ground with good side spots .3 either way, a stop point 1.6 from her (good, with good side spots .22 either way),
// the line between all good (11 samples on each side), 2 from the zebra, giraffe, meerkat, rhino, warthog, dung-pat and weaver
// spots, the line 1.8 from the elephants' home-shore path (2.4 from home) and 5 from the lake; best at r 4 on her play-centre side.
// They lie at L 25–35 s (then 30–45 s); then (or on Come()) they get up and slink .3/s, heads low, toward the stop points, giggling;
// within 2.6 of her (or 1.1 of a cub, or one at its stop point) she turns her head to them (Lioness.Lk) and snarls (her yawn jaw),
// the cubs run to nap by her (Lioness.Play(Nap, 14)); the hyenas stop 1.4 s, run back .75/s, look back .8 s and lie down. Shown with
// her within 28 and 12 of L; fades. The chronicle and a message on the first snarl seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hyenas
    {
        public const string CHRON = "hyn513";       // «Возле львицы с львятами на лугу Тёплой земли крутились две пятнистые гиены…»
        public const string SEEN_T = "Гиены подкрадываются к львятам!";
        public const double SIZE = 1.4;             // HYN_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public const int N = 2;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        // step U831: how far from the lioness a place is looked for, and how long after a search in vain the next one comes, s (0: the next frame, as on the page)
        public double[] Radii = { 4, 3.6, 4.4 }; public double Again; double rest; public Func<double[]> Others;      // step U1164: whose place they keep away from too (the baboons' rock)
        public bool Hold;                           // frozen (G.hynHold holds the lioness too)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Phase { Rest, Come, Face, Back }
        public enum Doing { Lie, Up, Walk, Wait, Stop, Flee, Look, Down }
        public sealed class Hyena
        {
            public int Q; public Doing St;
            public double X, Z, H, T, U, Wph, Hd, Drop, Fold, Lx, Lz, Tx, Tz;
        }

        // HYN
        public double K, T = 20, Tt, MinLion = 9, MinCub = 9, MaxGap;
        public int Comes, Snarls, Hides, Backs, Off;
        public bool Init, Said, Snarled;
        public Phase St = Phase.Rest;
        public double[] L = { 0, 0 }, Tp = { 0, 0 }, Nv = { 1, 0 };   // HYN.L (the lurk spot), HYN.T (the stop point), HYN.n (across)
        public bool HasKey;                         // HYN.key: the lioness's place they were put by
        public double KeyX, KeyZ;
        public List<Hyena> A = new List<Hyena>();
        // drawn while Shown: for each of the NHyena hyenas the three.js matrices (16 numbers, column by column) of its body B[q],
        // head Hm[q] and four legs Lm[q * 4 + k]
        public bool Shown;
        public int NHyena;
        public readonly double[][] B = new double[N][], Hm = new double[N][], Lm = new double[N * 4][];
        const double DEEPER = 1.07;      // at rest their bellies touch the ground, and so do the paws (before they lay a little above it)
        static readonly double[][] LEGS = { new[] { .17, .36, .07, .36, 0 }, new[] { .17, .36, -.07, .36, Math.PI }, new[] { -.18, .29, .07, .29, Math.PI }, new[] { -.18, .29, -.07, .29, 0 } };
        readonly double[] w = new double[16], m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Lioness lns; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk;
        readonly Rhino rhn; readonly Warthogs wtg; readonly Weavers wvr; readonly Scarab scb;

        public Hyenas(LandShape land, Lands lands, Lioness lns, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, Rhino rhn, Warthogs wtg, Weavers wvr, Scarab scb,
            int seed = 513)
        {
            this.land = land; this.lands = lands; this.lns = lns; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.rhn = rhn; this.wtg = wtg;
            this.wvr = wvr; this.scb = scb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { B[k] = new double[16]; Hm[k] = new double[16]; }
            for (int k = 0; k < Lm.Length; k++) Lm[k] = new double[16];
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        static void Mul(double[] a, double[] b)
        {
            var c = (double[])a.Clone();
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        void Move(double x, double y, double z) { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z); Mul(m, x4); }
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }
        void Scale(double x, double y, double z) { Set(x4, x, 0, 0, 0, y, 0, 0, 0, z, 0, 0, 0); Mul(m, x4); }

        static double Wrap(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        // hynInit's segD: (px, pz) to the segment a–b
        static double SegD(double px, double pz, double[] a, double[] b)
        {
            double vx = b[0] - a[0], vz = b[1] - a[1], L2 = vx * vx + vz * vz; if (L2 == 0) L2 = 1;
            double u = Math.Max(0, Math.Min(1, ((px - a[0]) * vx + (pz - a[1]) * vz) / L2));
            return TerraMath.JsHypot(px - a[0] - vx * u, pz - a[1] - vz * u);
        }

        // hynInit's eleNear
        bool EleNear(double x, double z) =>
            ele.Init && (SegD(x, z, ele.Hp, ele.Sp) < 1.8 || TerraMath.JsHypot(x - ele.Hp[0], z - ele.Hp[1]) < 2.4) || TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) < 5;

        // hynInit(): false when there is no place («Нет места для гиен»)
        public bool Start()
        {
            HasKey = true; KeyX = lns.X; KeyZ = lns.Z; Init = false; A = new List<Hyena>(); land.Under?.Spare(lns.X, lns.Z, 5.5);      // step U956: they slink up to the lioness from afar
            double bs = 1e9; double[] bL = null, bT = null, bn = null;
            double ca = Math.Atan2(lns.C[1] - lns.Z, lns.C[0] - lns.X);
            var Zs = new List<double[]>();
            if (zbr.Init) { Zs.Add(zbr.A); Zs.Add(zbr.B); }
            if (grf.Init) Zs.AddRange(grf.S);
            if (srk.Init) Zs.AddRange(srk.M);
            if (rhn.Init) { Zs.Add(rhn.Hm); Zs.Add(rhn.P); }
            if (wtg.Init) Zs.Add(wtg.N);
            if (scb.Init) Zs.Add(scb.C);
            if (wvr.Init) Zs.Add(new[] { wvr.Tx, wvr.Tz }); if (Others?.Invoke() is double[] other) Zs.Add(other);
            foreach (double r in Radii)
                for (int q = 0; q < 16; q++)
                {
                    double a = q * .3927, ux = Math.Cos(a), uz = Math.Sin(a);
                    double[] Lp = { lns.X + ux * r, lns.Z + uz * r }, Tq = { lns.X + ux * 1.6, lns.Z + uz * 1.6 }, n = { -uz, ux };
                    if (!srk.Good(Lp[0], Lp[1]) || !srk.Good(Tq[0], Tq[1]) || !srk.Good(Lp[0] + n[0] * .3, Lp[1] + n[1] * .3) || !srk.Good(Lp[0] - n[0] * .3, Lp[1] - n[1] * .3)) continue;
                    if (!srk.Good(Tq[0] + n[0] * .22, Tq[1] + n[1] * .22) || !srk.Good(Tq[0] - n[0] * .22, Tq[1] - n[1] * .22)) continue;
                    bool ok = true;
                    for (int k = 1; k < 12 && ok; k++)
                    {
                        double f = k / 12.0;
                        foreach (double sd in new[] { -.22, .22 })
                        {
                            double x = Lp[0] + (Tq[0] - Lp[0]) * f + n[0] * sd, z = Lp[1] + (Tq[1] - Lp[1]) * f + n[1] * sd;
                            if (!srk.Good(x, z)) { ok = false; break; }
                        }
                    }
                    if (!ok) continue;
                    bool near = false;
                    foreach (var p in Zs) if (TerraMath.JsHypot(p[0] - Lp[0], p[1] - Lp[1]) < 2) { near = true; break; }
                    if (near) continue;
                    bool el = false;
                    for (int k = 0; k <= 6 && !el; k++) { double f = k / 6.0; if (EleNear(Lp[0] + (Tq[0] - Lp[0]) * f, Lp[1] + (Tq[1] - Lp[1]) * f)) el = true; }
                    if (el) continue;
                    double da = Math.Abs(Wrap(a - ca));
                    double sc = Math.Abs(r - 4) + .5 * da / Math.PI + .01 * TerraMath.Hash(Lp[0], Lp[1]);
                    if (sc < bs) { bs = sc; bL = Lp; bT = Tq; bn = n; }
                }
            if (bL == null) return false;
            L = bL; Tp = bT; Nv = bn; St = Phase.Rest; T = 25 + Rand() * 10;
            for (int q = 0; q < N; q++)
            {
                double sd = q == 1 ? -.3 : .3, x = L[0] + Nv[0] * sd, z = L[1] + Nv[1] * sd;
                A.Add(new Hyena { Q = q, X = x, Z = z, H = Math.Atan2(lns.Z - z, lns.X - x) + (q == 1 ? .4 : -.4), St = Doing.Lie, T = 0, U = 0, Wph = q * 1.3, Hd = 0,
                                  Drop = -.19, Fold = 1, Lx = x, Lz = z });
            }
            Init = true;
            return true;
        }

        // hynOk()
        public bool Ok() => Init && lns.Init && lands.LandOpen(7) && CamDist() < 28 && TerraMath.JsHypot(L[0] - CamX(), L[1] - CamZ()) < 12;

        // hynCome() (G.hynCome): false when there are no hyenas («Нет гиен») or they are already coming («Гиены уже идут»)
        public bool Come()
        {
            if (!Init || St != Phase.Rest) return false;
            St = Phase.Come; Comes++; Snarled = false;
            foreach (var o in A) { o.St = Doing.Up; o.U = 0; double sd = o.Q == 1 ? -.22 : .22; o.Tx = Tp[0] + Nv[0] * sd; o.Tz = Tp[1] + Nv[1] * sd; }
            return true;
        }

        // hynWalk(A, tx, tz, sp, d): true when there
        static bool Walk(Hyena o, double tx, double tz, double sp, double d)
        {
            double dx = tx - o.X, dz = tz - o.Z, Ln = TerraMath.JsHypot(dx, dz);
            if (Ln < .04) return true;
            double dh = Wrap(Math.Atan2(dz, dx) - o.H);
            o.H += dh * Math.Min(1, d * 6);
            if (Math.Abs(dh) < .9) { double v = Math.Min(Ln, sp * d); o.X += dx / Ln * v; o.Z += dz / Ln * v; o.Wph += v * (sp > .5 ? 20 : 28); }
            return false;
        }

        bool Close(Hyena o)
        {
            if (TerraMath.JsHypot(o.X - lns.X, o.Z - lns.Z) < 2.6) return true;
            foreach (var c in lns.Cubs) if (TerraMath.JsHypot(o.X - c.X, o.Z - c.Z) < 1.1) return true;
            return false;
        }

        void TurnTo(Hyena o, double a, double d) { double dh = Wrap(a - o.H); o.H += dh * Math.Min(1, d * 3); }

        void Hide() { Shown = false; NHyena = 0; }

        // updateHyn513(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !lns.Init) { if (Init) { Init = false; K = 0; HasKey = false; lns.Lk = null; } Hide(); return; }
            if (!Init || (St == Phase.Rest && !(HasKey && KeyX == lns.X && KeyZ == lns.Z))) { if ((rest -= d) > 0) { Hide(); return; } if (!Start()) { rest = Again; Hide(); return; } }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Hide(); return; }
            double kk = K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(lns.X - CamX(), lns.Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                bool meet = false;
                if (St == Phase.Come) foreach (var o in A) if (o.St == Doing.Walk && Close(o) || o.St == Doing.Wait) { meet = true; break; }
                if (St == Phase.Rest) { if ((T -= d) <= 0) Come(); }
                else if (St == Phase.Come && meet)
                {
                    St = Phase.Face; T = 1.4;
                    double cx = (A[0].X + A[1].X) / 2, cz = (A[0].Z + A[1].Z) / 2; lns.Lk = new[] { cx, cz };
                    if (lns.Ph != Lioness.Phase.Nap) { lns.Play(Lioness.Phase.Nap, 14); Hides++; }
                    if (lns.Yaw <= 0) lns.Yaw = 1.8;
                    Snarls++;
                    if (near) Tone?.Invoke(58, .9, .05, "sawtooth", -12, 0);
                    if (!Said && near && kk > .5)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                    foreach (var o in A) { o.St = Doing.Stop; o.U = 0; }
                }
                else if (St == Phase.Face) { if ((T -= d) <= 0) { St = Phase.Back; foreach (var o in A) o.St = Doing.Flee; } }
                else if (St == Phase.Back && A.TrueForAll(o => o.St == Doing.Lie)) { St = Phase.Rest; T = 30 + Rand() * 15; Backs++; lns.Lk = null; }
                foreach (var o in A)
                {
                    double hd = 0, drop = 0, fold = 0;
                    if (o.St == Doing.Lie) { hd = .1 * Math.Sin(Tt * .5 + o.Q * 2); drop = -.19; fold = 1; }
                    else if (o.St == Doing.Up)
                    {
                        o.U += d; double e = Math.Min(1, o.U / .6); drop = -.19 * (1 - e); fold = 1 - e;
                        if (o.U >= .6) { o.St = Doing.Walk; if (near) for (int i = 0; i < 4; i++) Tone?.Invoke(600 + i * 45 + o.Q * 30, .07, .018, "triangle", 160, i * .13); }
                    }
                    else if (o.St == Doing.Walk) { hd = -.4; drop = -.03; if (Walk(o, o.Tx, o.Tz, .3, d)) o.St = Doing.Wait; }
                    else if (o.St == Doing.Wait) { hd = -.2; TurnTo(o, Math.Atan2(lns.Z - o.Z, lns.X - o.X), d); }
                    else if (o.St == Doing.Stop) { o.U += d; hd = .15; drop = -.05; TurnTo(o, Math.Atan2(lns.Z - o.Z, lns.X - o.X), d); }
                    else if (o.St == Doing.Flee) { hd = -.1; if (Walk(o, o.Lx, o.Lz, .75, d)) { o.St = Doing.Look; o.U = 0; } }
                    else if (o.St == Doing.Look)
                    {
                        o.U += d; hd = .1; TurnTo(o, Math.Atan2(lns.Z - o.Z, lns.X - o.X) + (o.Q == 1 ? .4 : -.4), d);
                        if (o.U >= .8) { o.St = Doing.Down; o.U = 0; }
                    }
                    else if (o.St == Doing.Down) { o.U += d; double e = Math.Min(1, o.U / .6); drop = -.19 * e; fold = e; if (o.U >= .6) o.St = Doing.Lie; }
                    if (o.St != Doing.Up && o.St != Doing.Down) { o.Drop += (drop - o.Drop) * Math.Min(1, d * 4); o.Fold += (fold - o.Fold) * Math.Min(1, d * 4); }
                    else { o.Drop = drop; o.Fold = fold; }
                    o.Hd += (hd - o.Hd) * Math.Min(1, d * 4);
                    MinLion = Math.Min(MinLion, TerraMath.JsHypot(o.X - lns.X, o.Z - lns.Z));
                    foreach (var c in lns.Cubs) MinCub = Math.Min(MinCub, TerraMath.JsHypot(o.X - c.X, o.Z - c.Z));
                    if (!srk.Good(o.X, o.Z)) Off++;
                }
            }
            Shown = true;
            int n = 0, nl = 0; double s = Grown * kk;
            bool low = Handwork.On(land); foreach (var o in A)
            {
                bool mv = o.St == Doing.Walk || o.St == Doing.Flee;
                double sw = mv ? (o.St == Doing.Flee ? .6 : .4) * Math.Sin(o.Wph) : 0;
                double gy = land.Underfoot(o.X, o.Z) + (o.St == Doing.Flee ? .02 * Math.Abs(Math.Sin(o.Wph)) : 0);
                // compose(position, the quaternion about y by -h, (s, s, s))
                double yy = Math.Sin(-o.H / 2), wq = Math.Cos(-o.H / 2), y2 = yy + yy, yy2 = yy * y2, wy = wq * y2;
                Set(w, (1 - yy2) * s, 0, -wy * s, 0, s, 0, wy * s, 0, (1 - yy2) * s, o.X, gy, o.Z);
                double drop = o.Drop * (low ? DEEPER : 1); Array.Copy(w, m, 16); Move(0, drop, 0); Array.Copy(m, B[n], 16);
                Move(.3, .45, 0); TurnZ(o.Hd); Array.Copy(m, Hm[n], 16);
                foreach (var g in LEGS)
                {
                    Array.Copy(w, m, 16); Move(g[0], g[1] + drop, g[2]); double lie = low ? Math.Acos((g[1] - .19 * DEEPER - .016) / g[3]) : 1.45;
                    TurnZ(o.Fold > 0 ? lie * o.Fold + sw * (1 - o.Fold) * Math.Sin(g[4] + 1.57) : sw * Math.Cos(g[4]));
                    Scale(1, g[3], 1); Array.Copy(m, Lm[nl++], 16);
                }
                n++;
            }
            NHyena = n;
        }
    }
}
