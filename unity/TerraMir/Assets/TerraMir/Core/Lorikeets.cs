// Rainbow lorikeets in an atoll tree (step U391), the prototype's updateLrk514 (LRK, lrkSite, lrkOk, lrkFree, lrkFly): every 8 s
// while unset or the tree went, a grown tree of the atoll 2.5 from the white terns' tree and 2 from the coconut crab's palm and
// crevice, the tropicbirds' nest, the ghost crabs, the hatchlings, the mudskippers and the turnstones; on the flight ring (r 1.1 round
// the trunk) at least 12 of 16 points with no other tree within .9; picked by hash. Five lorikeets (blue head, red-orange breast,
// yellow collar, green back, wings and long tail, red bill) perch on 12 crown spots; each sits 1.5–4 s (turning its head), may hang
// upside down 2–4 s, or hops .3 s to a free spot near; little chatter. Every 16–24 s (or on Fly()) the flock bursts out (.5 s),
// whirls twice round the tree (r 1.1, the crown top +.35) and lands back on free spots (.6 s), 5.6 s in all. Shown when the view is
// within 30 and 14 of the tree; fades. The chronicle and a message on the first whirl seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Lorikeets
    {
        public const string CHRON = "lrk514";       // «На дереве у берега атолла поселилась стайка радужных лорикетов…»
        public const string SEEN_T = "Радужные лорикеты кружат над деревом!";
        public const double SIZE = 2.2;             // LRK_S
        public const int N = 5, NS = 12;            // LRK_N birds, LRK_NS crown spots
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.lrkHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Sit, Hang, Hop, Fly }
        public sealed class Bird
        {
            public int Q, Si; public Doing St;
            public double X, Y, Z, H, T, U, Hang, Hd, Wph, Ph; public double[] Fr;
        }

        // LRK
        public double K, Chk, X, Z, T = 18, U, MinFly = 9, MaxR, Tt;
        public int Sites, C = -1, Flights, Landings, Hops, Hangs;
        public bool Init, Said, Flying;             // Flying: LRK.st is 'fly' (else 'perch')
        public double[] Top = { 0, 0, 0 };
        public List<double[]> S = new List<double[]>();   // the crown spots [x, y, z, a]
        public List<Bird> B = new List<Bird>();
        public readonly int[] Why = new int[3];     // LRK.why: trees, far from the others, with a free ring
        // drawn while Shown: the three.js matrices (16 numbers, column by column) of the NBird bodies and the NWing wings
        public bool Shown;
        public int NBird, NWing;
        public readonly double[][] BodyM = new double[N][], WingM = new double[N * 2][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly WhiteTerns wtn; readonly CoconutCrab kkr; readonly Tropicbirds ftn; readonly GhostCrabs ghc;
        readonly Hatchlings htc; readonly Mudskippers mdk; readonly Turnstones kms;

        public Lorikeets(LandShape land, Lands lands, WhiteTerns wtn, CoconutCrab kkr, Tropicbirds ftn, GhostCrabs ghc, Hatchlings htc, Mudskippers mdk, Turnstones kms,
            int seed = 514)
        {
            this.land = land; this.lands = lands; this.wtn = wtn; this.kkr = kkr; this.ftn = ftn; this.ghc = ghc; this.htc = htc; this.mdk = mdk; this.kms = kms;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < BodyM.Length; k++) BodyM[k] = new double[16];
            for (int k = 0; k < WingM.Length; k++) WingM[k] = new double[16];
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
        void TurnX(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        static double Smooth(double e) => e * e * (3 - 2 * e);

        // lrkSite(): false with no tree («Нет дерева для лорикетов»)
        public bool Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var F = new List<double[]>();
            if (wtn.Init) F.Add(new[] { wtn.X, wtn.Z, 2.5 });
            if (kkr.Init) { F.Add(new[] { kkr.P[0], kkr.P[1], 2 }); F.Add(new[] { kkr.B[0], kkr.B[1], 2 }); }
            if (ftn.Init) F.Add(new[] { ftn.X, ftn.Z, 2 });
            if (ghc.Init) F.Add(new[] { ghc.X, ghc.Z, 2 });
            if (htc.Init) F.Add(new[] { htc.X, htc.Z, 2 });
            if (mdk.Init) F.Add(new[] { mdk.X, mdk.Z, 2 });
            if (kms.Init) F.Add(new[] { kms.X, kms.Z, 2 });
            int best = -1; double bs = 1e9, bx = 0, bz = 0;
            for (int c = 0; c < land.N; c++)
            {
                if (!wtn.TreeOk(c)) continue;
                Why[0]++;
                var tr = wtn.TrunkAt(c);
                bool near = false;
                foreach (var p in F) if (TerraMath.JsHypot(p[0] - tr[0], p[1] - tr[1]) < p[2]) { near = true; break; }
                if (near) continue;
                Why[1]++;
                int free = 0;
                for (int q = 0; q < 16; q++)
                {
                    double a = q * .3927, x = tr[0] + Math.Cos(a) * 1.1, z = tr[1] + Math.Sin(a) * 1.1;
                    bool hit = false;
                    for (int b = -1; b <= 1 && !hit; b++)
                        for (int e = -1; e <= 1 && !hit; e++)
                        {
                            int i = (int)Math.Floor(x + e * .5), j = (int)Math.Floor(z + b * .5);
                            if (land.Inb(i, j)) { int cc = land.Idx(i, j); if (cc != c && land.Obj[cc] == Flora.T_TREE && TerraMath.JsHypot(i + .5 - x, j + .5 - z) < .9) hit = true; }
                        }
                    if (!hit) free++;
                }
                if (free < 12) continue;
                Why[2]++;
                double sc = TerraMath.Hash(c * .53, c * .19);
                if (sc < bs) { bs = sc; best = c; bx = tr[0]; bz = tr[1]; }
            }
            if (best < 0) { Init = false; return false; }
            C = best; X = bx; Z = bz; Top = wtn.TreeTop(C);
            S = new List<double[]>();
            for (int q = 0; q < NS; q++)
            {
                double a = q * .5236 + .2 * TerraMath.Hash(q, C), r = .12 + .18 * TerraMath.Hash(q * 1.3, C * .7);
                var p = wtn.Spot(C, a, r); S.Add(new[] { p[0], p[1], p[2], a });
            }
            B = new List<Bird>();
            for (int q = 0; q < N; q++)
            {
                var p = S[q * 2];
                B.Add(new Bird { Q = q, Si = q * 2, X = p[0], Y = p[1], Z = p[2], H = p[3] + Math.PI / 2, St = Doing.Sit, T = 1 + TerraMath.Hash(q, 8.8) * 2, U = 0, Hang = 0, Hd = 0,
                                 Fr = null, Wph = q, Ph = q * 1.26 });
            }
            Flying = false; T = 14 + Rand() * 6; Init = true;
            return true;
        }

        // lrkOk()
        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;

        // lrkFree(B): the spots no other bird has
        List<int> Free(Bird o)
        {
            var L = new List<int>();
            for (int i = 0; i < S.Count; i++)
            {
                bool taken = false;
                foreach (var g in B) if (g != o && g.Si == i) { taken = true; break; }
                if (!taken) L.Add(i);
            }
            return L;
        }

        // lrkFly() (G.lrkFly): false with no lorikeets («Нет лорикетов») or already flying («Лорикеты уже летают»)
        public bool Fly()
        {
            if (!Init || Flying) return false;
            Flying = true; U = 0; Flights++;
            foreach (var o in B) { o.Fr = new[] { o.X, o.Y, o.Z }; o.St = Doing.Fly; o.Hang = 0; }
            var used = new List<int>();
            foreach (var o in B)
            {
                var L = new List<int>();
                for (int i = 0; i < S.Count; i++) if (!used.Contains(i)) L.Add(i);
                o.Si = L[(int)Math.Floor(Rand() * L.Count)]; used.Add(o.Si);
            }
            if (CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
                for (int i = 0; i < 6; i++) { double f = 1500 + Rand() * 700; Tone?.Invoke(f, .05, .016, "square", 300, i * .09); }   // the pitch is drawn even unheard
            return true;
        }

        void Hide() { Shown = false; NBird = NWing = 0; }

        // updateLrk514(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !wtn.TreeOk(C)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, cy = Top[1] + .35;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (!Flying) { if ((T -= d) <= 0) Fly(); }
                else
                {
                    U += d;
                    if (U >= 5.6)
                    {
                        Flying = false; T = 16 + Rand() * 8; Landings++;
                        foreach (var o in B) { var p = S[o.Si]; o.X = p[0]; o.Y = p[1]; o.Z = p[2]; o.St = Doing.Sit; o.T = .5 + Rand() * 1.5; }
                    }
                }
                foreach (var o in B)
                {
                    if (o.St == Doing.Fly)
                    {
                        double u = U, A = Smooth(Math.Min(1, u / .5)), Bq = Smooth(Math.Max(0, Math.Min(1, (u - 5) / .6))), th = o.Ph + 2.8 * u, r = 1.1 + .08 * Math.Sin(u * 2 + o.Q);
                        var p = S[o.Si];
                        double ox = X + Math.Cos(th) * r, oz = Z + Math.Sin(th) * r, oy = cy + .08 * Math.Sin(u * 3 + o.Q);
                        double x1 = o.Fr[0] + (ox - o.Fr[0]) * A, y1 = o.Fr[1] + (oy - o.Fr[1]) * A, z1 = o.Fr[2] + (oz - o.Fr[2]) * A, px = o.X, pz = o.Z;
                        o.X = x1 + (p[0] - x1) * Bq; o.Y = y1 + (p[1] - y1) * Bq; o.Z = z1 + (p[2] - z1) * Bq;
                        if (TerraMath.JsHypot(o.X - px, o.Z - pz) > 1e-4) o.H = Math.Atan2(o.Z - pz, o.X - px);
                        o.Wph += d * 30;
                        if (u > .6 && u < 5) { MinFly = Math.Min(MinFly, o.Y - Top[1]); MaxR = Math.Max(MaxR, TerraMath.JsHypot(o.X - X, o.Z - Z)); }
                        if (u > 2 && !Said && near && kk > .5)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                    else if (o.St == Doing.Sit)
                    {
                        o.Hang = Math.Max(0, o.Hang - d * 4); o.Hd = .5 * Math.Sin(Tt * 1.7 + o.Q * 2);
                        if ((o.T -= d) <= 0)
                        {
                            double r = Rand();
                            if (r < .35) { o.St = Doing.Hang; o.T = 2 + Rand() * 2; Hangs++; }
                            else if (r < .75)
                            {
                                var L = Free(o);
                                if (L.Count > 0)
                                {
                                    int ni = L[(int)Math.Floor(Rand() * L.Count)]; var p = S[ni];
                                    if (TerraMath.JsHypot(p[0] - o.X, p[2] - o.Z) < .45)
                                    {
                                        o.St = Doing.Hop; o.U = 0; o.Fr = new[] { o.X, o.Y, o.Z }; o.Si = ni; o.H = Math.Atan2(p[2] - o.Z, p[0] - o.X); Hops++;
                                    }
                                    else o.T = .8;
                                }
                                else o.T = .8;
                            }
                            else
                            {
                                o.T = 1.5 + Rand() * 2.5;
                                if (near && Rand() < .5) { double f = 1800 + Rand() * 500; Tone?.Invoke(f, .04, .012, "square", 200, 0); }   // drawn even unheard
                            }
                        }
                    }
                    else if (o.St == Doing.Hang)
                    {
                        o.Hang = Math.Min(1, o.Hang + d * 4); o.Hd = .3 * Math.Sin(Tt * 2.3 + o.Q);
                        if ((o.T -= d) <= 0) { o.St = Doing.Sit; o.T = 1 + Rand() * 2; }
                    }
                    else if (o.St == Doing.Hop)
                    {
                        o.U = Math.Min(1, o.U + d / .3); var p = S[o.Si];
                        o.X = o.Fr[0] + (p[0] - o.Fr[0]) * o.U; o.Z = o.Fr[2] + (p[2] - o.Fr[2]) * o.U; o.Y = o.Fr[1] + (p[1] - o.Fr[1]) * o.U + .05 * Math.Sin(Math.PI * o.U);
                        if (o.U >= 1) { o.St = Doing.Sit; o.T = 1.5 + Rand() * 2.5; }
                    }
                }
            }
            Shown = true;
            int n = 0, nw = 0; double sz = SIZE * kk;
            foreach (var o in B)
            {
                bool fl = o.St == Doing.Fly;
                double roll = Math.PI * o.Hang * o.Hang * (3 - 2 * o.Hang);   // in the prototype's order, ((π h) h)(3 - 2h)
                Compose(o.X, o.Y, o.Z, roll, -o.H, fl ? .12 : (o.St == Doing.Hop ? .3 : 0), sz);
                var body = BodyM[n++]; Array.Copy(m, body, 16);
                if (fl || o.St == Doing.Hop)
                {
                    double ph = fl ? .25 + .8 * Math.Sin(o.Wph) : .6;
                    Move(.005, .05, .016); TurnX(-ph); Array.Copy(m, WingM[nw++], 16);
                    Array.Copy(body, m, 16); Move(.005, .05, -.016); TurnX(Math.PI + ph); Array.Copy(m, WingM[nw++], 16);
                }
            }
            NBird = n; NWing = nw;
        }
    }
}
