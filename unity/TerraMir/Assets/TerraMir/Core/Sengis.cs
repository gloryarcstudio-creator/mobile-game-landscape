// Elephant shrews (sengis) on the warm land (step U410), the prototype's updateSng534 (SNG, sngSite, sngSweep): every 8 s while they
// are unset or a cover went, and both hide, a home cover (a warm-land bush the shrike would use, or a warm-land boulder) away from the
// other warm-land scenes (the agamas'; dropped in a second pass), keeping the pangolin's distances, 2.5 from the mongoose mound, the
// aardvark, the monitor, the cheetahs' rock, the gazelles, the guineafowl, the shrike, the baobab, the roller, the ground squirrels,
// the lioness, the hyenas' lurk spot, the caracal's hide and the hamerkop's tree and 2 from the mousebirds' bushes (a last pass takes
// .8 of those and one trail); 2–3 other covers 1–3.2 away joined by straight trails (points every .1 open, out of tree crowns, dry and
// free outside the two cover cells, steps under .12; no two trails within .6 rad); the most trails, bushes first, less a hash, win.
// The trails are bare strips (.2 chunks). Two sengis hide by a cover 3–6 s, then dash 1.1 a second along a trail to the next cover
// (30 % freeze half-way .8 s, snout down); leaves fall on the trails every 4–7 s (8 at most) and a dashing sengi meeting one within
// .12 stops and sweeps it aside with its feet (1 s). Sweep() drops a leaf on a trail and sends a hiding sengi along it. Shown when the
// view is within 30 and 14 of the home cover; fades. The chronicle and a message on the first sweep near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sengis
    {
        public const string CHRON = "sng534";       // «На Тёплой земле слоновый прыгунчик расчистил лапками свою тропинку от листьев и умчался по ней к кусту»
        public const string SEEN_T = "Прыгунчик подметает тропинку!";
        public const double SIZE = 2.2;             // SNG_S
        public const int NR = 60, NL = 10;          // trail strips and leaves drawn at most
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.sngHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Hide, Dash, Freeze, Sweep }
        public enum LeafSt { Lie, Fly, Gone }
        public sealed class Cover { public int C; public double X, Z; }                              // SNG.B
        public sealed class Trail { public int A, B; public double[] P0, P1; public double H, Len; }  // SNG.T
        // a leaf: its trail and place on it, where it is, its turn, lying or flying, its flight
        public sealed class Leaf { public Trail T; public double F, X, Z, Y, H, Vy; public LeafSt St; public readonly double[] V = new double[2]; }
        // a sengi: its number, the cover it is at, where it is, its heading and pitch, what it does, its clock, its trail and way along
        // it (1 out, -1 back), how far along, the legs' and snout's phases, where it will freeze (-1 none), the freeze/sweep clock, the
        // leaf it sweeps
        public sealed class Sengi { public int Q, At, Dir = 1; public double X, Z, Y, H, Pitch, T, S, Leg, Sn, Fz = -1, Fu; public Doing St; public Trail Tr; public Leaf Lf; }

        // SNG
        public double K, Chk, Lt = 5, MaxOff, MinUp = 9, MaxSp, Tt;
        public int Sites, Dashes, Sweeps, Freezes, Fallen;
        public bool Init, Said;
        public List<Cover> B = new List<Cover>();
        public List<Trail> T = new List<Trail>();
        public List<double[]> R = new List<double[]>();   // the strips: x, y, z, heading, length factor
        public List<Leaf> L = new List<Leaf>();
        public List<Sengi> A = new List<Sengi>();
        public int[] Why;                           // SNG.why: covers, far, pairs, trails laid, homes with trails (null until searched)
        // drawn while Shown: the sengis at BodyM and SnoutM, the strips at StripM, the leaves at LeafM (the three.js matrices, 16 numbers
        // column by column)
        public bool Shown;
        public int NBody, NStrip, NLeaf;
        public readonly double[][] BodyM = new double[2][], SnoutM = new double[2][], StripM = new double[NR][], LeafM = new double[NL][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Pangolin pgl; readonly PiedKingfisher pgz; readonly FiscalShrike srp; readonly FishEagle orl;
        readonly Mongooses mng; readonly Aardvark ory; readonly NileMonitor vrn; readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly Baobab bao;
        readonly Roller rks; readonly GroundSquirrels xrs; readonly Lioness lns; readonly Hyenas hyn; readonly Caracal krk; readonly Mousebirds msb; readonly Hamerkop hmk;

        public Sengis(LandShape land, Lands lands, Agamas agm, Pangolin pgl, PiedKingfisher pgz, FiscalShrike srp, FishEagle orl, Mongooses mng, Aardvark ory, NileMonitor vrn,
            Cheetahs cht, Gazelles gzl, Guineafowl csr, Baobab bao, Roller rks, GroundSquirrels xrs, Lioness lns, Hyenas hyn, Caracal krk, Mousebirds msb, Hamerkop hmk, int seed = 534)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.pgl = pgl; this.pgz = pgz; this.srp = srp; this.orl = orl; this.mng = mng; this.ory = ory; this.vrn = vrn;
            this.cht = cht; this.gzl = gzl; this.csr = csr; this.bao = bao; this.rks = rks; this.xrs = xrs; this.lns = lns; this.hyn = hyn; this.krk = krk; this.msb = msb; this.hmk = hmk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) { BodyM[k] = new double[16]; SnoutM[k] = new double[16]; }
            for (int k = 0; k < NR; k++) StripM[k] = new double[16];
            for (int k = 0; k < NL; k++) LeafM[k] = new double[16];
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
        void TurnY(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); Mul(m, x4); }
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (sx, sy, sz)) into e
        static void Compose(double[] e, double px, double py, double pz, double ex, double ey, double ez, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, px, py, pz);
        }

        // sngCover(c): a bush the shrike would use, or a warm-land boulder
        public bool IsCover(int c) => srp.BushOk(c) || c >= 0 && c < land.N && land.Obj[c] == Flora.T_BOULDER && land.Region[c] == 7 && !lands.Hidden(c);

        // sngPos(c): a boulder's cell centre, a bush's top (with the wind's sway) [x, z]
        public double[] Pos(int c)
        {
            if (land.Obj[c] == Flora.T_BOULDER) return new[] { c % land.W + .5, Math.Floor((double)c / land.W) + .5 };
            var t = srp.BushTop(c); return new[] { t[0], t[2] };
        }

        // sngOpen(x, z): out of every tree crown in the 3x3 cells round (.75 of the trunk's size from the trunk)
        public bool Open(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                {
                    if (!land.Inb(i + a, j + b)) continue;
                    int e = land.Idx(i + a, j + b);
                    if (land.Obj[e] == Flora.T_TREE) { var t = orl.TrunkAt(e); if (TerraMath.JsHypot(t[0] - x, t[1] - z) < .75 * t[2]) return false; }
                }
            return true;
        }

        // sngSeg(a, b, c0, c1): a trail from a to b, every .1 open, dry and free outside the two cover cells, steps under .12
        bool Seg(double[] a, double[] b, int c0, int c1)
        {
            double L = TerraMath.JsHypot(b[0] - a[0], b[1] - a[1]), py = 0; bool has = false;
            for (double q = 0; q <= L + 1e-6; q += .1)
            {
                double x = a[0] + (b[0] - a[0]) * q / L, z = a[1] + (b[1] - a[1]) * q / L;
                int cc = (int)Math.Floor(z) * land.W + (int)Math.Floor(x);
                if (!Open(x, z)) return false;
                if (cc == c0 || cc == c1) continue;
                if (!pgz.Dry(x, z)) return false;
                double y = land.Underfoot(x, z);
                if (has && Math.Abs(y - py) > .12) return false;
                py = y; has = true;
            }
            return true;
        }

        sealed class Way { public int E; public double[] U, P0, P1; public double H; public bool Bush; }
        static readonly bool[] STRICT = { true, false, false };
        static readonly double[] FM = { 1, 1, .8 };
        static readonly int[] NEED = { 2, 2, 1 };

        // sngSite(): false with no place («Нет кустов для прыгунчиков»)
        public bool Site()
        {
            Sites++;
            var Y = Why = new int[5];
            var F = new List<double[]>();
            if (mng.Init) F.Add(new[] { mng.X, mng.Z, 2.5 });
            if (ory.Init) F.Add(new[] { ory.X, ory.Z, 2.5 });
            if (vrn.Init) F.Add(new[] { vrn.X, vrn.Z, 2.5 });
            if (cht.Init) F.Add(new[] { cht.X, cht.Z, 2.5 });
            if (gzl.Init) F.Add(new[] { gzl.X, gzl.Z, 2.5 });
            if (csr.Init) F.Add(new[] { csr.X, csr.Z, 2.5 });
            if (srp.Init) F.Add(new[] { srp.X, srp.Z, 2.5 });
            if (bao.Init) F.Add(new[] { bao.X, bao.Z, 2.5 });
            if (rks.Init) F.Add(new[] { rks.X, rks.Z, 2.5 });
            if (xrs.Init) F.Add(new[] { xrs.X, xrs.Z, 2.5 });
            if (lns.Init) F.Add(new[] { lns.X, lns.Z, 2.5 });
            if (hyn.Init) F.Add(new[] { hyn.L[0], hyn.L[1], 2.5 });
            if (krk.Init) F.Add(new[] { krk.Hx, krk.Hz, 2.5 });
            if (msb.Init) foreach (var b in msb.B) F.Add(new[] { b.X, b.Z, 2 });
            if (hmk.Init) F.Add(new[] { hmk.Tx, hmk.Tz, 2.5 });
            bool found = false; int bc = 0; double bx = 0, bz = 0; List<Way> bo = null;
            for (int pass = 0; pass < 3; pass++)
            {
                bool strict = STRICT[pass]; double fm = FM[pass]; int need = NEED[pass];
                double bs = 1e9;
                for (int c = 0; c < land.N; c++)
                {
                    if (!IsCover(c)) continue;
                    Y[0]++;
                    var hp = Pos(c); double x = hp[0], z = hp[1];
                    if (strict && agm.Far(x, z) != 0 || !pgl.Far(x, z)) continue;
                    bool close = false;
                    foreach (var p in F) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < p[2] * fm) { close = true; break; }
                    if (close) continue;
                    Y[1]++;
                    int i = c % land.W, j = (c - i) / land.W; var O = new List<Way>();
                    for (int bb = -3; bb <= 3; bb++)
                        for (int aa = -3; aa <= 3; aa++)
                        {
                            if (aa == 0 && bb == 0 || !land.Inb(i + aa, j + bb)) continue;
                            int e = land.Idx(i + aa, j + bb);
                            if (!IsCover(e)) continue;
                            var u = Pos(e); double D = TerraMath.JsHypot(u[0] - x, u[1] - z);
                            if (D < 1 || D > 3.2) continue;
                            Y[2]++;
                            double dx = (u[0] - x) / D, dz = (u[1] - z) / D, hh = Math.Atan2(dz, dx);
                            double[] p0 = { x + dx * .2, z + dz * .2 }, p1 = { u[0] - dx * .2, u[1] - dz * .2 };
                            bool turned = false;
                            foreach (var o in O) if (Math.Abs(Math.Atan2(Math.Sin(o.H - hh), Math.Cos(o.H - hh))) < .6) { turned = true; break; }
                            if (turned) continue;
                            if (Seg(p0, p1, c, e)) { Y[3]++; O.Add(new Way { E = e, U = new[] { u[0], 0, u[1] }, P0 = p0, P1 = p1, H = hh, Bush = srp.BushOk(e) }); }
                        }
                    if (O.Count < need) continue;
                    Y[4]++;
                    // a stable sort with the bushes first, then the first three
                    var O3 = new List<Way>();
                    foreach (var o in O) if (o.Bush) O3.Add(o);
                    foreach (var o in O) if (!o.Bush) O3.Add(o);
                    if (O3.Count > 3) O3.RemoveRange(3, O3.Count - 3);
                    int nb = 0; foreach (var o in O3) if (o.Bush) nb++;
                    double sc = -Math.Min(3, O3.Count) - .4 * nb - (srp.BushOk(c) ? .4 : 0) + TerraMath.Hash(i * .83, j * .29) * 1.2;
                    if (sc < bs) { bs = sc; found = true; bc = c; bx = x; bz = z; bo = O3; }
                }
                if (found) break;
            }
            if (!found) { Init = false; A = new List<Sengi>(); return false; }
            B = new List<Cover> { new Cover { C = bc, X = bx, Z = bz } };
            foreach (var o in bo) B.Add(new Cover { C = o.E, X = o.U[0], Z = o.U[2] });
            T = new List<Trail>();
            for (int k = 0; k < bo.Count; k++)
            {
                var o = bo[k];
                T.Add(new Trail { A = 0, B = k + 1, P0 = o.P0, P1 = o.P1, H = o.H, Len = TerraMath.JsHypot(o.P1[0] - o.P0[0], o.P1[1] - o.P0[1]) });
            }
            R = new List<double[]>();
            foreach (var tr in T)
            {
                int n = Math.Max(1, (int)Math.Floor(tr.Len / .2 + .5));
                for (int q = 0; q < n; q++)
                {
                    double f = (q + .5) / n, x = tr.P0[0] + (tr.P1[0] - tr.P0[0]) * f, z = tr.P0[1] + (tr.P1[1] - tr.P0[1]) * f;
                    R.Add(new[] { x, land.Underfoot(x, z) + .004, z, tr.H, tr.Len / n / .2 });
                }
            }
            L = new List<Leaf>(); Lt = 3;
            A = new List<Sengi>();
            for (int q = 0; q < 2; q++)
            {
                var tr = T[q % T.Count]; int at = q != 0 ? tr.B : 0; var p = q != 0 ? tr.P1 : tr.P0;
                A.Add(new Sengi { Q = q, At = at, X = p[0], Z = p[1], Y = land.Underfoot(p[0], p[1]), H = q != 0 ? tr.H + Math.PI : tr.H, Pitch = 0, St = Doing.Hide, T = 2 + q * 2.5,
                    Tr = null, Dir = 1, S = 0, Leg = 0, Sn = 0, Fz = -1, Fu = 0, Lf = null });
            }
            Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(B[0].X - CamX(), B[0].Z - CamZ()) < 14;   // sngOk

        // sngGo(A, T): off along a trail, now and then to freeze on the way
        void Go(Sengi a, Trail tr)
        {
            a.Tr = tr; a.Dir = tr.A == a.At ? 1 : -1; a.S = 0; a.St = Doing.Dash;
            a.Fz = Rand() < .3 ? .3 + Rand() * .4 : -1;
            Dashes++;
        }

        static double[] Pt(Trail tr, double f) => new[] { tr.P0[0] + (tr.P1[0] - tr.P0[0]) * f, tr.P0[1] + (tr.P1[1] - tr.P0[1]) * f };   // sngPt

        // sngSweep() (G.sngSweep): false with no sengis («Нет прыгунчиков») or when both run («Прыгунчики бегут»)
        public bool Sweep()
        {
            if (!Init) return false;
            var a = A.Find(s => s.St == Doing.Hide);
            if (a == null) return false;
            var opts = T.FindAll(tr => tr.A == a.At || tr.B == a.At);
            var t = opts[(int)Math.Floor(Rand() * opts.Count)];
            double f = .5; var p = Pt(t, f);
            if (L.Count >= 8) L.RemoveAt(0);
            L.Add(new Leaf { T = t, F = f, X = p[0], Z = p[1], H = Rand() * 3, St = LeafSt.Lie, Vy = 0, Y = land.Underfoot(p[0], p[1]) + .006 });
            Fallen++;
            Go(a, t); a.Fz = -1;
            return true;
        }

        void Hide() { Shown = false; NBody = NStrip = NLeaf = 0; }

        // updateSng534(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 8;
                if (!Init || !B.TrueForAll(b => IsCover(b.C)))
                    if (!A.Exists(s => s.St != Doing.Hide)) Site();
            }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(B[0].X - CamX(), B[0].Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if ((Lt -= d) <= 0)
                {
                    Lt = 4 + Rand() * 3;
                    int lie = 0; foreach (var l in L) if (l.St == LeafSt.Lie) lie++;
                    if (lie < 8)
                    {
                        var tr = T[(int)Math.Floor(Rand() * T.Count)]; double f = .15 + Rand() * .7; var p = Pt(tr, f);
                        L.Add(new Leaf { T = tr, F = f, X = p[0], Z = p[1], H = Rand() * 3, St = LeafSt.Lie, Vy = 0, Y = land.Underfoot(p[0], p[1]) + .006 });
                        Fallen++;
                    }
                }
                foreach (var a in A)
                {
                    a.Sn += d * (a.St == Doing.Hide ? 9 : 4);
                    if (a.St == Doing.Hide)
                    {
                        var b = B[a.At]; Turn(a, Math.Atan2(a.Z - b.Z, a.X - b.X), 3, d);
                        if ((a.T -= d) <= 0)
                        {
                            var opts = T.FindAll(tr => (tr.A == a.At || tr.B == a.At) && !A.Exists(o => o != a && o.Tr == tr && o.St != Doing.Hide));
                            if (opts.Count > 0) Go(a, opts[(int)Math.Floor(Rand() * opts.Count)]); else a.T = 1;
                        }
                    }
                    else
                    {
                        var tr = a.Tr; double f0 = a.Dir > 0 ? a.S / tr.Len : 1 - a.S / tr.Len;
                        if (a.St == Doing.Dash)
                        {
                            var lf = L.Find(l =>
                            {
                                if (l.St != LeafSt.Lie || l.T != tr) return false;
                                double ahead = (a.Dir > 0 ? l.F - f0 : f0 - l.F) * tr.Len;
                                return ahead > 0 && ahead < .12;
                            });
                            if (lf != null) { a.St = Doing.Sweep; a.Fu = 1; a.Lf = lf; }
                            else if (a.Fz > 0 && a.S / tr.Len >= a.Fz) { a.St = Doing.Freeze; a.Fu = .8; a.Fz = -1; Freezes++; }
                            else
                            {
                                double v = Math.Min(tr.Len - a.S, 1.1 * d); a.S += v; a.Leg += d * 30; MaxSp = Math.Max(MaxSp, v / Math.Max(d, 1e-6));
                                if (a.S >= tr.Len - 1e-6) { a.At = a.Dir > 0 ? tr.B : tr.A; a.St = Doing.Hide; a.T = 3 + Rand() * 3; a.Tr = null; }
                            }
                        }
                        else if (a.St == Doing.Freeze) { if ((a.Fu -= d) <= 0) a.St = Doing.Dash; }
                        else
                        {
                            a.Fu -= d; a.Leg += d * 24; var l = a.Lf;
                            if (a.Fu < .6 && l.St == LeafSt.Lie)
                            {
                                l.St = LeafSt.Fly; double sd = Rand() < .5 ? 1 : -1, ang = tr.H + (a.Dir > 0 ? 0 : Math.PI) + sd * 1.57;
                                l.V[0] = Math.Cos(ang) * .5; l.V[1] = Math.Sin(ang) * .5; l.Vy = .35; Sweeps++;
                                if (!Said && near)
                                {
                                    Said = true;
                                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                                }
                            }
                            if (a.Fu <= 0) { a.St = Doing.Dash; a.Lf = null; }
                        }
                        if (a.Tr != null)
                        {
                            double f = a.Dir > 0 ? a.S / tr.Len : 1 - a.S / tr.Len; var p = Pt(tr, f); a.X = p[0]; a.Z = p[1];
                            Turn(a, tr.H + (a.Dir > 0 ? 0 : Math.PI), 12, d);
                            double ex = tr.P1[0] - tr.P0[0], ez = tr.P1[1] - tr.P0[1];
                            MaxOff = Math.Max(MaxOff, Math.Abs((a.X - tr.P0[0]) * ez - (a.Z - tr.P0[1]) * ex) / tr.Len);
                        }
                    }
                    double g = land.Underfoot(a.X, a.Z);
                    a.Pitch += ((a.St == Doing.Freeze ? -.25 : a.St == Doing.Sweep ? -.1 : 0) - a.Pitch) * Math.Min(1, d * 8);
                    a.Y = g + (a.St == Doing.Dash ? .012 * SIZE * Math.Abs(Math.Sin(a.Leg)) : 0); MinUp = Math.Min(MinUp, a.Y - g);
                }
                foreach (var l in L)
                {
                    if (l.St != LeafSt.Fly) continue;
                    l.X += l.V[0] * d; l.Z += l.V[1] * d; l.Y += l.Vy * d; l.Vy -= d * 1.4; l.H += d * 6;
                    double g = land.Underfoot(l.X, l.Z) + .006;
                    if (l.Y < g) { l.Y = g; l.St = LeafSt.Gone; }
                }
                L.RemoveAll(l => l.St == LeafSt.Gone);
            }
            int n = 0;
            foreach (var a in A)
            {
                double sk = a.St == Doing.Sweep ? 1 + .1 * Math.Sin(a.Leg) : 1;
                Compose(m, a.X, a.Y, a.Z, 0, -a.H, a.Pitch, S * sk, S, S); Array.Copy(m, BodyM[n], 16);
                Move(.042, .029, 0); TurnY(.25 * Math.Sin(a.Sn * 1.7)); TurnZ(-.15 + .12 * Math.Sin(a.Sn)); Array.Copy(m, SnoutM[n], 16);
                n++;
            }
            NBody = n; n = 0;
            foreach (var r in R) { if (n >= NR) break; Compose(StripM[n++], r[0], r[1], r[2], 0, -r[3], 0, r[4] * K, K, K); }
            NStrip = n; n = 0;
            foreach (var l in L) { if (n >= NL) break; Compose(LeafM[n++], l.X, l.Y, l.Z, l.St == LeafSt.Fly ? l.H : 0, l.H, 0, K, K, K); }
            NLeaf = n;
            Shown = true;
        }

        static void Turn(Sengi a, double h, double k, double d)
        {
            double dh = h - a.H;
            dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            a.H += dh * Math.Min(1, d * k);
        }
    }
}
