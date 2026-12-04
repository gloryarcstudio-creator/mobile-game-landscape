// Spiny lobsters marching in a queue across the atoll's lagoon floor (step U405), the prototype's updateLng529 (LNG, lngFar,
// lngRest, lngSite, lngOk, lngPts, lngGo): each time the reef looks at the lagoon again or the parrotfish's coral list changes (and
// the lobsters are unset, or with new reef cells their first coral is out of the lagoon, or one of their corals is gone) two of the
// parrotfish's corals are looked for: the floor .3–1.2 deep under both, in the lagoon, 1.5–3.4 apart, a straight way of water between
// them (the parrotfish's), sand free of corals within .12 every .25 from .35 to .35 short of the far one (the jellyfish's), the
// corals .5 and the way every .25 .3 from the centres of the lagoon floor's other scenes (the boxfish too; failing that .3 and .2,
// then .25 and .12), the length nearest 2.2 and both depths nearest .7 first, and room for five lobsters round each coral (.21, .25
// or .18 out, .18 deep, .13 apart, facing out towards the other coral or turned from it by .4–1.45). Five lobsters rest heads out on
// the near side of one coral; every 16–24 s of rest (the first time after 8–12 s, or on Go()) they walk .12 a second in a queue .26
// apart to the other coral (each from its rest spot to the start of the way, along it and on to its rest spot there, timed to join
// the way one gap apart) and settle there; the next march goes back. Shown with the reef; it fades in and out. The chronicle and a
// message on the first march seen near, with three in line. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SpinyLobsters
    {
        public const string CHRON = "lng529";       // «По дну лагуны атолла цепочкой прошли лангусты — каждый держался усиками за хвост идущего впереди»
        public const string SEEN_T = "Лангусты идут цепочкой!";
        public const double SIZE = 2.4;             // LNG_S
        public const int N = 5;                     // LNG_N
        public const double V = .12, G = .26;       // LNG_V, LNG_G
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.lngHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Phase { Rest, March }
        public enum Doing { Rest, Wait, Join, Line, Out, In }
        // a lobster: its number, its place in the queue, x, y, z, heading, pitch, how far along its way, its way's length, when it
        // starts, the antennae's wave, the legs' phase, its way to the start of the queue's way (d0) and the queue's way (lc)
        public sealed class Lobster { public int I, Q; public double X, Y, Z, H, Pitch, S, Len, St0, Wv, Leg, D0, Lc; public Doing St; public double[][] Pts; }

        // LNG
        public double K, T = 10, U, MinGap = 9, MaxGap, MinWet = 9, MaxUp, MinUp = 9, Tt;
        public int Sites, Side, Marches, Arr;
        public bool Init, Said;
        public Phase St = Phase.Rest;
        public readonly Parrotfish.Coral[] C = new Parrotfish.Coral[2];
        public readonly List<double[]>[] R = { new List<double[]>(), new List<double[]>() };
        public readonly double[][] A = { new double[] { 0, 0 }, new double[] { 0, 0 } };
        public List<Lobster> L = new List<Lobster>();
        public int[] Why;                           // LNG.why: corals, deep enough, pairs, with a way, far, with room (null until searched)
        // drawn while Shown: the bodies at BodyM and two antennae each at AntM (the three.js matrices, 16 numbers column by column)
        public bool Shown;
        public int NBody, NAnt;
        public readonly double[][] BodyM = new double[N][], AntM = new double[N * 2][];
        readonly double[] m = new double[16], x4 = new double[16], body = new double[16];
        object seen, cref;                          // LNG.ref (the reef's cells), LNG.cref (the parrotfish's corals)
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Parrotfish prf; readonly Cassiopea csp;
        readonly GardenEels gel; readonly GobyShrimp gby; readonly Lionfish lnf; readonly MorayEel mrn; readonly ClownFish amf; readonly MantisShrimp rkb;
        readonly Triggerfish spn; readonly CleanerStation chs; readonly Seahorses kon; readonly GiantClam trd; readonly CoralSpawning knr; readonly Dugong dgn;
        readonly Boxfish kzv;

        public SpinyLobsters(LandShape land, CoralReef reef, ReefShark shark, Parrotfish prf, Cassiopea csp, GardenEels gel, GobyShrimp gby, Lionfish lnf, MorayEel mrn,
            ClownFish amf, MantisShrimp rkb, Triggerfish spn, CleanerStation chs, Seahorses kon, GiantClam trd, CoralSpawning knr, Dugong dgn, Boxfish kzv, int seed = 529)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.prf = prf; this.csp = csp; this.gel = gel; this.gby = gby; this.lnf = lnf; this.mrn = mrn;
            this.amf = amf; this.rkb = rkb; this.spn = spn; this.chs = chs; this.kon = kon; this.trd = trd; this.knr = knr; this.dgn = dgn; this.kzv = kzv;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyM[k] = new double[16];
            for (int k = 0; k < N * 2; k++) AntM[k] = new double[16];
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

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        List<Parrotfish.Coral> Corals() => prf != null ? prf.C : new List<Parrotfish.Coral>();

        // lngFar(x, z, r): r from the centres of the lagoon floor's other scenes
        public bool Far(double x, double z, double r)
        {
            var Q = new List<double[]>();
            if (gel != null && gel.Init) Q.Add(new[] { gel.Cx, gel.Cz });
            if (gby != null && gby.Init) Q.Add(new[] { gby.X, gby.Z });
            if (lnf != null && lnf.Init) Q.Add(new[] { lnf.Cx, lnf.Cz });
            if (mrn != null && mrn.Init) Q.Add(new[] { mrn.Rx, mrn.Rz });
            if (amf != null && amf.Init) Q.Add(new[] { amf.X, amf.Z });
            if (rkb != null && rkb.Init) Q.Add(new[] { rkb.X, rkb.Z });
            if (spn != null && spn.Init) Q.Add(new[] { spn.X, spn.Z });
            if (chs != null && chs.Init) Q.Add(new[] { chs.X, chs.Z });
            if (kon != null && kon.Init) Q.Add(new[] { kon.X, kon.Z });
            if (trd != null && trd.Init) Q.Add(new[] { trd.X, trd.Z });
            if (knr != null && knr.Init) Q.Add(new[] { knr.X, knr.Z });
            if (csp != null && csp.Init) Q.Add(new[] { csp.X, csp.Z });
            if (kzv != null && kzv.Init) Q.Add(new[] { kzv.X, kzv.Z });
            if (dgn != null && dgn.Init) Q.Add(new[] { dgn.Cx, dgn.Cz });
            foreach (var p in Q) if (TerraMath.JsHypot(x - p[0], z - p[1]) < r) return false;
            return true;
        }

        static readonly double[] OFFS = { 0, -.75, .75, -1.45, 1.45, -1.1, 1.1, -.4, .4 }, RS = { .21, .25, .18 };

        // lngRest(C, ux, uz): five rest spots round the coral, or null
        List<double[]> Rest(Parrotfish.Coral c, double ux, double uz)
        {
            var res = new List<double[]>();
            foreach (var o in OFFS)
            {
                if (res.Count >= N) break;
                double a = Math.Atan2(uz, ux) + o;
                foreach (var rr in RS)
                {
                    double x = c.X + Math.Cos(a) * rr, z = c.Z + Math.Sin(a) * rr;
                    if (!shark.In(x, z) || LandShape.WATER - land.SampleY(x, z) < .18) continue;
                    bool close = false;
                    foreach (var p in res) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < .13) { close = true; break; }
                    if (close) continue;
                    res.Add(new[] { x, z, a });
                    break;
                }
            }
            return res.Count >= N ? res : null;
        }

        static readonly double[][] PASSES = { new[] { .5, .3 }, new[] { .3, .2 }, new[] { .25, .12 } };

        // lngSite(): false with no place («Нет места для лангустов»)
        public bool Site()
        {
            Sites++;
            Why = new int[6];
            var cs = new List<Parrotfish.Coral>();
            foreach (var c in Corals())
            {
                Why[0]++;
                double dp = LandShape.WATER - c.Y;
                if (dp >= .3 && dp <= 1.2 && shark.In(c.X, c.Z)) cs.Add(c);
            }
            Why[1] = cs.Count;
            Parrotfish.Coral ba = null, bb = null; double bux = 0, buz = 0; List<double[]> b0 = null, b1 = null;
            foreach (var pass in PASSES)
            {
                double fe = pass[0], fp = pass[1], bs = 1e9;
                for (int i = 0; i < cs.Count; i++)
                    for (int j = i + 1; j < cs.Count; j++)
                    {
                        var a = cs[i]; var b = cs[j];
                        double D = TerraMath.JsHypot(b.X - a.X, b.Z - a.Z);
                        if (D < 1.5 || D > 3.4) continue;
                        Why[2]++;
                        if (!prf.Path(a.X, a.Z, b.X, b.Z)) continue;
                        double ux = (b.X - a.X) / D, uz = (b.Z - a.Z) / D;
                        bool ok = true;
                        for (double q = .35; q <= D - .35 && ok; q += .25) { double x = a.X + ux * q, z = a.Z + uz * q; if (!csp.Free(x, z, .12)) ok = false; }
                        if (!ok) continue;
                        Why[3]++;
                        if (!Far(a.X, a.Z, fe) || !Far(b.X, b.Z, fe)) continue;
                        for (double q = .3; q <= D - .3 && ok; q += .25) { if (!Far(a.X + ux * q, a.Z + uz * q, fp)) ok = false; }
                        if (!ok) continue;
                        Why[4]++;
                        double sc = Math.Abs(D - 2.2) + Math.Abs(LandShape.WATER - a.Y - .7) + Math.Abs(LandShape.WATER - b.Y - .7) + .01 * TerraMath.Hash(a.X * 1.7, b.Z * 2.9);
                        if (sc >= bs) continue;
                        var r0 = Rest(a, ux, uz); var r1 = r0 != null ? Rest(b, -ux, -uz) : null;
                        if (r1 == null) continue;
                        Why[5]++;
                        bs = sc; ba = a; bb = b; bux = ux; buz = uz; b0 = r0; b1 = r1;
                    }
                if (ba != null) break;
            }
            if (ba == null) { Init = false; L = new List<Lobster>(); return false; }
            C[0] = ba; C[1] = bb; R[0] = b0; R[1] = b1;
            A[0] = new[] { ba.X + bux * .42, ba.Z + buz * .42 }; A[1] = new[] { bb.X - bux * .42, bb.Z - buz * .42 };
            Side = 0; St = Phase.Rest; T = 8 + Rand() * 4;
            L = new List<Lobster>();
            for (int i = 0; i < b0.Count; i++)
            {
                var p = b0[i];
                L.Add(new Lobster { I = i, X = p[0], Y = land.SampleY(p[0], p[1]), Z = p[1], H = p[2], Pitch = 0, S = 0, St = Doing.Rest, Pts = null, Len = 0, St0 = 0, Q = i, Wv = i * 1.3, Leg = 0 });
            }
            Init = true;
            return true;
        }

        public bool Ok() => Init && reef.Ok();   // lngOk

        // lngPts(L, f): its rest spot, the way's two ends, its rest spot at the other coral
        double[][] Pts(Lobster o, int f)
        {
            int t = 1 - f;
            return new[] { new[] { R[f][o.I][0], R[f][o.I][1] }, A[f], A[t], new[] { R[t][o.I][0], R[t][o.I][1] } };
        }

        // lngGo() (G.lngGo): false with no lobsters («Нет лангустов») or when they are on their way («Лангусты уже идут»)
        public bool Go()
        {
            if (!Init) return false;
            if (St != Phase.Rest) return false;
            int f = Side;
            var d = new double[L.Count];
            for (int i = 0; i < L.Count; i++) d[i] = TerraMath.JsHypot(R[f][L[i].I][0] - A[f][0], R[f][L[i].I][1] - A[f][1]);
            // sort((p, q) => d[p] - d[q]): a stable binary insertion sort, as the browser's for a short list
            var ord = new List<int>();
            for (int i = 0; i < L.Count; i++)
            {
                int lo = 0, hi = ord.Count;
                while (lo < hi) { int mid = lo + ((hi - lo) >> 1); if (d[i] - d[ord[mid]] < 0) hi = mid; else lo = mid + 1; }
                ord.Insert(lo, i);
            }
            double T0 = 0;
            for (int k = 0; k < ord.Count; k++) T0 = Math.Max(T0, (d[ord[k]] - k * G) / V);
            for (int k = 0; k < ord.Count; k++)
            {
                int i = ord[k]; var o = L[i];
                o.Q = k; o.Pts = Pts(o, f); o.Len = 0;
                for (int p = 1; p < 4; p++) o.Len += TerraMath.JsHypot(o.Pts[p][0] - o.Pts[p - 1][0], o.Pts[p][1] - o.Pts[p - 1][1]);
                o.D0 = d[i]; o.Lc = TerraMath.JsHypot(A[1][0] - A[0][0], A[1][1] - A[0][1]); o.St0 = T0 + k * G / V - d[i] / V; o.S = 0; o.St = Doing.Wait;
            }
            St = Phase.March; U = 0; Marches++;
            return true;
        }

        bool OnCorals()
        {
            foreach (var c in C)
            {
                bool there = false;
                foreach (var p in Corals()) if (Math.Abs(p.X - c.X) < 1e-6 && Math.Abs(p.Z - c.Z) < 1e-6) { there = true; break; }
                if (!there) return false;
            }
            return true;
        }

        void Hide() { Shown = false; NBody = NAnt = 0; }

        static void TurnTo(Lobster o, double h, double k, double d)
        {
            double dh = h - o.H;
            dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            o.H += dh * Math.Min(1, d * k);
        }

        // updateLng529(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            var pc = prf != null ? prf.C : null;
            if (!ReferenceEquals(reef.Cells, seen) || !ReferenceEquals(pc, cref))
            {
                bool moved = !ReferenceEquals(reef.Cells, seen); seen = reef.Cells; cref = pc;
                if (reef.Cells.Count == 0) { Init = false; L = new List<Lobster>(); }
                else if (!Init || moved && !shark.In(C[0].X, C[0].Z) || !OnCorals()) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K, mx = (C[0].X + C[1].X) / 2, mz = (C[0].Z + C[1].Z) / 2;
            bool near = CamDist() < 24 && TerraMath.JsHypot(mx - CamX(), mz - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Phase.Rest)
                {
                    if ((T -= d) <= 0) Go();
                    int f = Side;
                    foreach (var o in L)
                    {
                        var rp = R[f][o.I];
                        o.X += (rp[0] - o.X) * Math.Min(1, d * 2); o.Z += (rp[1] - o.Z) * Math.Min(1, d * 2);
                        TurnTo(o, rp[2] + .25 * Math.Sin(Tt * .3 + o.I * 1.7), 1.5, d);
                        o.St = Doing.Rest;
                    }
                }
                else
                {
                    U += d; int done = 0;
                    foreach (var o in L)
                    {
                        double sp = Math.Max(0, Math.Min(o.Len, V * (U - o.St0)));
                        bool mv = sp > o.S + 1e-6;
                        o.S = sp;
                        double rem = o.S, x = o.Pts[0][0], z = o.Pts[0][1], h = 0; bool hasH = false;
                        for (int p = 1; p < 4; p++)
                        {
                            double ax = o.Pts[p - 1][0], az = o.Pts[p - 1][1], bx = o.Pts[p][0], bz = o.Pts[p][1], sl = TerraMath.JsHypot(bx - ax, bz - az);
                            if (sl < 1e-6) continue;
                            h = Math.Atan2(bz - az, bx - ax); hasH = true;
                            if (rem <= sl || p == 3) { double fr = Math.Min(1, rem / sl); x = ax + (bx - ax) * fr; z = az + (bz - az) * fr; break; }
                            rem -= sl;
                        }
                        o.X = x; o.Z = z;
                        if (mv && hasH) { TurnTo(o, h, 5, d); o.Leg += d * 14; }
                        o.St = o.S <= 0 ? Doing.Wait : o.S >= o.Len ? Doing.In : o.S < o.D0 ? Doing.Join : o.S <= o.D0 + o.Lc ? Doing.Line : Doing.Out;
                        if (o.S >= o.Len) done++;
                    }
                    var Q = new Lobster[L.Count];
                    foreach (var o in L) Q[o.Q] = o;   // sort((p, q) => p.q - q.q): the places are 0 … 4
                    int inLine = 0;
                    for (int k = 0; k < Q.Length; k++) if (Q[k].St == Doing.Line) inLine++;
                    for (int k = 1; k < Q.Length; k++)
                        if (Q[k].St == Doing.Line && Q[k - 1].St == Doing.Line)
                        {
                            double g = TerraMath.JsHypot(Q[k].X - Q[k - 1].X, Q[k].Z - Q[k - 1].Z);
                            MinGap = Math.Min(MinGap, g); MaxGap = Math.Max(MaxGap, g);
                        }
                    if (!Said && near && inLine >= 3)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                    if (done == L.Count) { St = Phase.Rest; Side = 1 - Side; T = 16 + Rand() * 8; Arr++; }
                }
                foreach (var o in L)
                {
                    double g = land.SampleY(o.X, o.Z), ux = Math.Cos(o.H), uz = Math.Sin(o.H);
                    o.Y = g + .016 * SIZE + (o.St == Doing.Line || o.St == Doing.Join || o.St == Doing.Out ? .0015 * SIZE * Math.Abs(Math.Sin(o.Leg)) : 0);
                    o.Pitch += (Math.Atan2(land.SampleY(o.X + ux * .1, o.Z + uz * .1) - land.SampleY(o.X - ux * .1, o.Z - uz * .1), .2) - o.Pitch) * Math.Min(1, d * 4);
                    double up = o.Y - g;
                    MaxUp = Math.Max(MaxUp, up); MinUp = Math.Min(MinUp, up); MinWet = Math.Min(MinWet, LandShape.WATER - o.Y);
                }
            }
            int n = 0, na = 0;
            foreach (var o in L)
            {
                Compose(o.X, o.Y, o.Z, 0, -o.H, o.Pitch, S); Array.Copy(m, body, 16); Array.Copy(m, BodyM[n++], 16);
                double w = St == Phase.March && o.St != Doing.Wait && o.St != Doing.In ? .06 : .16;
                for (int sd = 1; sd >= -1; sd -= 2)
                {
                    Array.Copy(body, m, 16);
                    Move(.03, .004, .006 * sd); TurnY(-sd * (.32 + w * Math.Sin(Tt * 1.6 + o.Wv + sd))); TurnZ(.2 + .05 * Math.Sin(Tt * 1.1 + o.Wv));
                    Array.Copy(m, AntM[na++], 16);
                }
            }
            NBody = n; NAnt = na; Shown = true;
        }
    }
}
