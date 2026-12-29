// Cape ground squirrels on the warm land (step U406), the prototype's updateXrs530 (XRS, xrsSite, xrsOk, xrsShade): every 8 s while
// they are unset or their centre stopped being open ground, a warm-land cell centre on open flat ground (the meerkats') away from the
// other warm-land scenes (the agamas'; dropped in a second pass), keeping the pangolin's distances, 2.5 from the mongoose mound, the
// aardvark burrow, the monitor, the cheetahs' rock, the gazelles, the guineafowl, the shrike, the baobab, the roller, the lioness, the
// hyenas' lurk spot and the caracal's hide and 2 from the mousebirds' bushes, with at least 24 forage points on a .25 grid within
// 1.5 (open flat ground, within .2 of the centre's height); the most points (less a hash) win. Two burrows (the centre and a point
// .7–1 out). Four squirrels walk .3 a second between points and nibble; now and then one sits up with its bushy tail arched over
// its head as a sunshade (5–8 s; Shade() asks for one), digs sand at a burrow (sand puffs fly) or pops down a burrow for 3–5 s.
// Shown when the view is within 30 and 14 of the centre; fades. The chronicle and a message on the first sunshade seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GroundSquirrels
    {
        public const string CHRON = "xrs530";       // «На Тёплой земле земляная белка села столбиком и раскрыла над головой пушистый хвост, будто зонтик от солнца»
        public const string SEEN_T = "Белка под хвостом-зонтиком!";
        public const double SIZE = 2.4;             // XRS_S
        public const int NS = 14;                   // sand puffs at most
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.xrsHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Walk, Nibble, Shade, Dig, In }
        public enum Next { None, Dig, In }
        // a squirrel: its number, x, z, y, heading, pitch, what it does, its clock, where it walks to and what it does there, how far
        // it sits up, how far its tail is raised, how far it is down the burrow, the legs' phase, the bob, its burrow
        public sealed class Squirrel { public int Q, Hole; public double X, Z, Y, H, Pitch, T, Tx, Tz, Sit, Tk, Dn, Leg, Hb; public Doing St; public Next Nx; }
        public sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, L; }

        // XRS
        public double K, Chk, X, Z, Y, MaxR, MinUp = 9, MaxUp, MaxTk, Tt;
        public int Sites, Shades, Digs, Ins, Walks;
        public bool Init, Said;
        public List<double[]> P = new List<double[]>(), H = new List<double[]>();
        public List<Squirrel> A = new List<Squirrel>();
        public List<Puff> D = new List<Puff>();
        public int[] Why;                           // XRS.why: warm-land cells, open ground, far, with points (null until searched)
        // drawn while Shown: the squirrels not down a burrow at BodyM, TailM and Tail2M, the burrows' mounds and holes at MoundM and
        // HoleM, the sand puffs at SandM (the three.js matrices, 16 numbers column by column)
        public bool Shown;
        public int NBody, NHole, NSand;
        public readonly double[][] BodyM = new double[4][], TailM = new double[4][], Tail2M = new double[4][], MoundM = new double[2][], HoleM = new double[2][], SandM = new double[NS][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Meerkats srk; readonly Agamas agm; readonly Pangolin pgl; readonly Mongooses mng; readonly Aardvark ory;
        readonly NileMonitor vrn; readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly FiscalShrike srp; readonly Baobab bao; readonly Roller rks;
        readonly Lioness lns; readonly Hyenas hyn; readonly Caracal krk; readonly Mousebirds msb;

        public GroundSquirrels(LandShape land, Lands lands, Meerkats srk, Agamas agm, Pangolin pgl, Mongooses mng, Aardvark ory, NileMonitor vrn, Cheetahs cht, Gazelles gzl,
            Guineafowl csr, FiscalShrike srp, Baobab bao, Roller rks, Lioness lns, Hyenas hyn, Caracal krk, Mousebirds msb, int seed = 530)
        {
            this.land = land; this.lands = lands; this.srk = srk; this.agm = agm; this.pgl = pgl; this.mng = mng; this.ory = ory; this.vrn = vrn; this.cht = cht; this.gzl = gzl;
            this.csr = csr; this.srp = srp; this.bao = bao; this.rks = rks; this.lns = lns; this.hyn = hyn; this.krk = krk; this.msb = msb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 4; k++) { BodyM[k] = new double[16]; TailM[k] = new double[16]; Tail2M[k] = new double[16]; }
            for (int k = 0; k < 2; k++) { MoundM[k] = new double[16]; HoleM[k] = new double[16]; }
            for (int k = 0; k < NS; k++) SandM[k] = new double[16];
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

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        static readonly bool[] PASSES = { true, false };
        const int ROUND = 113;              // so many points lie within 1.5

        // xrsSite(): false with no place («Нет места для земляных белок»)
        public bool Site()
        {
            Sites++;
            Why = new int[4];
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
            if (lns.Init) F.Add(new[] { lns.X, lns.Z, 2.5 });
            if (hyn.Init) F.Add(new[] { hyn.L[0], hyn.L[1], 2.5 });
            if (krk.Init) F.Add(new[] { krk.Hx, krk.Hz, 2.5 });
            if (msb.Init) foreach (var b in msb.B) F.Add(new[] { b.X, b.Z, 2 });
            bool found = false, page = !Handwork.On(land); double bx = 0, bz = 0; List<double[]> bp = null;
            foreach (var strict in PASSES)
            {
                double bs = 1e9;
                for (int c = 0; c < land.N; c++)
                {
                    if (land.Region[c] != 7) continue;
                    Why[0]++;
                    int i = c % land.W, j = (c - i) / land.W; double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z)) continue;
                    Why[1]++;
                    if (strict && agm.Far(x, z) != 0 || !pgl.Far(x, z)) continue;
                    bool close = false;
                    foreach (var p in F) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < p[2]) { close = true; break; }
                    if (close) continue;
                    Why[2]++;
                    double luck = TerraMath.Hash(i * .71, j * .37) * 6; if (!page && luck - ROUND >= bs) continue;      // step U1083: could not be the best if all its points were good; the page counts them all (Why)
                    double y0 = land.Underfoot(x, z); var pts = new List<double[]>();
                    for (double a = -1.5; a <= 1.51; a += .25)
                        for (double b = -1.5; b <= 1.51; b += .25)
                        {
                            double px = x + a, pz = z + b;
                            if (TerraMath.JsHypot(a, b) > 1.5 || !srk.Good(px, pz, y0, .2)) continue;
                            pts.Add(new[] { px, pz });
                        }
                    if (pts.Count < 24) continue;
                    Why[3]++;
                    double sc = -pts.Count + luck;
                    if (sc < bs) { bs = sc; found = true; bx = x; bz = z; bp = pts; }
                }
                if (found) break;
            }
            if (!found) { Init = false; A = new List<Squirrel>(); return false; }
            X = bx; Z = bz; Y = land.Underfoot(bx, bz); P = bp;
            // the second burrow: of the points .7–1.01 out, the first with the least hash (a stable sort's first), else the first point
            double[] h2 = null; double hk = 0;
            foreach (var p in bp)
            {
                double r = TerraMath.JsHypot(p[0] - bx, p[1] - bz);
                if (r < .7 || r > 1.01) continue;
                double k = TerraMath.Hash(p[0] * 3.1, p[1] * 1.3);
                if (h2 == null || k - hk < 0) { h2 = p; hk = k; }
            }
            if (h2 == null) h2 = bp[0];
            H = new List<double[]> { new[] { bx, bz }, h2 };
            D = new List<Puff>();
            var st = new List<double[]>();
            for (int q = 0; q < bp.Count && st.Count < 4; q++)
            {
                var p = bp[(int)Math.Floor(TerraMath.Hash(q * 7.1 + bx, bz * .3 + q) * bp.Count)];
                bool close = false;
                foreach (var o in st) if (TerraMath.JsHypot(o[0] - p[0], o[1] - p[1]) < .3) { close = true; break; }
                if (!close) st.Add(p);
            }
            while (st.Count < 4) st.Add(bp[st.Count]);
            A = new List<Squirrel>();
            for (int q = 0; q < 4; q++)
            {
                var p = st[q];
                A.Add(new Squirrel { Q = q, X = p[0], Z = p[1], Y = land.Underfoot(p[0], p[1]), H = q * 1.6, Pitch = 0, St = Doing.Nibble, T = 1 + q * .8, Tx = p[0], Tz = p[1], Nx = Next.None });
            }
            Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // xrsOk

        // xrsShade() (G.xrsShade): false with no squirrels («Нет земляных белок»), when all are busy («Белки заняты») or one is already
        // under its tail («Белка уже под зонтиком»)
        public bool Shade()
        {
            if (!Init) return false;
            var o = A.Find(s => s.St == Doing.Nibble || s.St == Doing.Walk && s.Nx == Next.None);
            if (o == null) return false;
            if (A.Exists(s => s.St == Doing.Shade)) return false;
            o.St = Doing.Shade; o.T = 5 + Rand() * 3; Shades++;
            return true;
        }

        void Hide() { Shown = false; NBody = NHole = NSand = 0; }

        void TurnTo(Squirrel o, double h, double k, double d)
        {
            double dh = h - o.H;
            dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            o.H += dh * Math.Min(1, d * k);
        }

        void GoTo(Squirrel o, double[] p, Next nx) { o.St = Doing.Walk; o.Tx = p[0]; o.Tz = p[1]; o.Nx = nx; Walks++; }

        void Kick(double x, double z, double h)
        {
            for (int q = 0; q < 4; q++)
            {
                if (D.Count >= NS) D.RemoveAt(0);
                double a = h + Math.PI + (Rand() - .5) * 1.2, v = .12 + Rand() * .12;
                var p = new Puff { X = x, Y = land.Underfoot(x, z) + .02, Z = z, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v };
                p.Vy = .25 + Rand() * .15; p.L = .9;
                D.Add(p);
            }
        }

        Berths room;                                // step U981: they nibble beside each other

        // updateXrs530(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !srk.Good(X, Z)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                foreach (var o in A)
                {
                    if (o.St == Doing.Walk)
                    {
                        double dx = o.Tx - o.X, dz = o.Tz - o.Z, len = TerraMath.JsHypot(dx, dz);
                        if (len < .02)
                        {
                            if (o.Nx == Next.Dig) { o.St = Doing.Dig; o.T = 2.5; Digs++; }
                            else if (o.Nx == Next.In) { o.St = Doing.In; o.T = 3 + Rand() * 2; Ins++; }
                            else { o.St = Doing.Nibble; o.T = 1.5 + Rand() * 1.5; }
                            o.Nx = Next.None;
                        }
                        else
                        {
                            double v = Math.Min(len, .3 * d);
                            o.X += dx / len * v; o.Z += dz / len * v; TurnTo(o, Math.Atan2(dz, dx), 6, d); o.Leg += d * 16;
                        }
                    }
                    else if (o.St == Doing.Nibble)
                    {
                        if ((o.T -= d) <= 0)
                        {
                            double r = Rand(); var hp = H[o.Q % 2];
                            if (r < .55)
                            {
                                var c = P.FindAll(p => TerraMath.JsHypot(p[0] - o.X, p[1] - o.Z) < 1.1 && TerraMath.JsHypot(p[0] - o.X, p[1] - o.Z) > .25
                                    && !A.Exists(b => b != o && TerraMath.JsHypot(b.Tx - p[0], b.Tz - p[1]) < .2));
                                GoTo(o, c.Count > 0 ? c[(int)Math.Floor(Rand() * c.Count)] : P[(int)Math.Floor(Rand() * P.Count)], Next.None);
                            }
                            else if (r < .75 && !A.Exists(b => b.St == Doing.Shade)) { o.St = Doing.Shade; o.T = 5 + Rand() * 3; Shades++; }
                            else if (r < .88) { o.Hole = o.Q % 2; GoTo(o, new[] { hp[0] + Math.Cos(o.Q * 2.1) * .16, hp[1] + Math.Sin(o.Q * 2.1) * .16 }, Next.Dig); }
                            else if (!A.Exists(b => b != o && (b.St == Doing.In || b.Nx == Next.In) && b.Hole == o.Q % 2)) { o.Hole = o.Q % 2; GoTo(o, hp, Next.In); }
                            else o.T = 1 + Rand();
                        }
                    }
                    else if (o.St == Doing.Shade)
                    {
                        o.Sit = Math.Min(1, o.Sit + d * 1.8);
                        if (o.Sit > .5) o.Tk = Math.Min(1, o.Tk + d * 1.4);
                        if (o.Tk >= .95 && !Said && near)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                        if ((o.T -= d) <= 0) { o.St = Doing.Nibble; o.T = 1 + Rand(); }
                    }
                    else if (o.St == Doing.Dig)
                    {
                        var hp = H[o.Hole];
                        TurnTo(o, Math.Atan2(hp[1] - o.Z, hp[0] - o.X), 5, d); o.Leg += d * 22;
                        if (Math.Floor((o.T - d) / .3) != Math.Floor(o.T / .3)) Kick(o.X, o.Z, o.H);
                        if ((o.T -= d) <= 0) { o.St = Doing.Nibble; o.T = 1 + Rand(); }
                    }
                    else
                    {
                        o.T -= d;
                        o.Dn = o.T > .6 ? Math.Min(1, o.Dn + d * 2.5) : Math.Max(0, o.Dn - d * 2.5);
                        if (o.T <= 0 && o.Dn <= 0) { o.St = Doing.Nibble; o.T = 1 + Rand() * 1.5; o.Dn = 0; }
                    }
                    if (o.St != Doing.Shade) { o.Tk = Math.Max(0, o.Tk - d * 2); if (o.Tk < .5) o.Sit = Math.Max(0, o.Sit - d * 2); }
                    double g = land.Underfoot(o.X, o.Z), ux = Math.Cos(o.H), uz = Math.Sin(o.H);
                    double sl = Math.Atan2(land.Underfoot(o.X + ux * .08, o.Z + uz * .08) - land.Underfoot(o.X - ux * .08, o.Z - uz * .08), .16);
                    o.Pitch = o.Sit * 1.0 + (1 - o.Sit) * (sl + (o.St == Doing.Nibble ? -.12 : 0)); o.Hb = o.St == Doing.Walk ? .004 * Math.Abs(Math.Sin(o.Leg)) : 0;
                    o.Y = g + (.028 + .02 * o.Sit + o.Hb - .07 * o.Dn) * SIZE;
                    double up = o.Y - g;
                    if (o.Dn < .01) { MinUp = Math.Min(MinUp, up); MaxUp = Math.Max(MaxUp, up); }
                    MaxR = Math.Max(MaxR, TerraMath.JsHypot(o.X - X, o.Z - Z)); MaxTk = Math.Max(MaxTk, o.Tk);
                }
                foreach (var p in D)
                {
                    p.L -= d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y += p.Vy * d; p.Vy -= d * 1.2;
                    double g = land.Underfoot(p.X, p.Z) + .01;
                    if (p.Y < g) { p.Y = g; p.Vy = 0; p.Vx *= .5; p.Vz *= .5; }
                }
                D.RemoveAll(p => !(p.L > 0));
            }
            int n = 0; room ??= new Berths(land, A.Count, .27, .09) { Seen = true };
            foreach (var o in A)
            {
                if (o.Dn >= .98) continue; double gx = o.X, gz = o.Z, up = room.At(o.Q, ref gx, ref gz, Math.PI / 2 - o.H, o.St != Doing.In && o.Nx != Next.In, o.St == Doing.Walk);
                Compose(gx, o.Y + up, gz, 0, -o.H, o.Pitch, S); Array.Copy(m, BodyM[n], 16);
                double tk = o.Tk, t1 = -.45 + (-2.79 + .45) * tk + .06 * Math.Sin(Tt * 2 + o.Q), t2 = .35 + (-.7 - .35) * tk;
                Move(-.034, .004, 0); TurnZ(t1); Array.Copy(m, TailM[n], 16);
                Move(-.064, 0, 0); TurnZ(t2); Array.Copy(m, Tail2M[n], 16);
                n++;
            }
            NBody = n; n = 0; room.Part(d);
            foreach (var h in H)
            {
                double y = land.Underfoot(h[0], h[1]);
                Set(MoundM[n], K, 0, 0, 0, K, 0, 0, 0, K, h[0], y + .004, h[1]);
                Set(HoleM[n], K, 0, 0, 0, K, 0, 0, 0, K, h[0], y + .022 * K, h[1]);
                n++;
            }
            NHole = n; n = 0;
            foreach (var p in D)
            {
                double f = K * Math.Min(1, p.L / .4);
                Set(SandM[n++], f, 0, 0, 0, f, 0, 0, 0, f, p.X, p.Y, p.Z);
            }
            NSand = n; Shown = true;
        }
    }
}
