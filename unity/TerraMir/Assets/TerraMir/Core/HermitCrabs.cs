// Hermit crabs on the atoll's shore (step U292), the prototype's updateOts415 (OTS, otsGood, otsBeach, otsPick, otsSite, otsOk,
// otsSwap): looked for every 3 s when there are none, or the place is over 14 from the view and faded, or its cell went bad: of
// the good cells (land 8's free ground above the sea, on the place's terrace level) within 10 of the view that have water next to
// them (the beach), the one closest to the view with at least five good cells within 1.6. Four crabs (shells .72, .82, .92, 1.02,
// each its colour) and an empty shell 1.12 at good spots within 1.4. The crabs walk .1–.14 a second to good spots within 1.5 of the
// middle, rest 1–4 s, patter (a bob) and turn the way they go. Every 22–40 s the crab with the largest shell smaller than the empty
// one walks to it, crawls out (1.3 s, its bare pink tail between the two shells) and moves in; its old shell stays as the empty
// one. When no crab fits, a new big shell (1.12) washes up at another good spot. Drawn 1.35 times their true size. Shown while land
// 8 is open, the camera under 26 and the place within 12 of the view; they fade in and out. The chronicle and a message on the
// first move near. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HermitCrabs
    {
        public const string CHRON = "ots415";       // «На Коралловом атолле рак-отшельник переселился в раковину побольше»
        public const string SEEN_T = "Рак-отшельник вылез из тесной раковины и забрался в новую, побольше";
        public const int PH3 = 100;                 // the warm lands' first row
        public const double SIZE = 1.35;            // OTS_S
        public static readonly int[] COL = { 0xf0e2c4, 0xe9b7a4, 0xc8966a, 0xd9cbb0, 0xb88a5c, 0xf2d2a0 };   // OTS_C
        // what otsSwap did
        public const int NONE = 0, MOVED = 1, BUSY = 2, WASHED = 3;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.otsHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Stop, Walk, Go, Out }
        public sealed class Crab { public double X, Z, Tx, Tz, H, S, W, T, Ph, Sx, Sz; public int C; public Doing St; }
        public sealed class Shell { public double X, Z, S, H; public int C; }

        // OTS
        public double K, Chk, St = 28;
        public double[] C;                          // the place's middle or null
        public int Lvl = -1, Swaps, Wash, Sites, Bad;   // Lvl: the place's terrace level (OTS.h)
        public bool Said;
        public readonly List<Crab> Cr = new List<Crab>();
        public Shell E;                             // the empty shell or null
        // drawn: NShell shells at ShellAt [x, y, z, turn about y, about x, about z, size] in ShellCol; NBody bodies at BodyAt and
        // NTail bare tails at TailAt [x, y, z, turn, 0, size]
        public int NShell, NBody, NTail;
        public readonly double[][] ShellAt = new double[5][], BodyAt = new double[4][], TailAt = new double[4][];
        public readonly int[] ShellCol = new int[5];
        readonly LandShape land; readonly Lands lands;

        public HermitCrabs(LandShape land, Lands lands, int seed = 415)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 5; k++) ShellAt[k] = new double[7];
            for (int k = 0; k < 4; k++) { BodyAt[k] = new double[6]; TailAt[k] = new double[6]; }
        }

        // otsGood(x, z, h = OTS.h): lifeGround68(c, 8) with no object, on level h (any when h < 0), above the sea
        public bool Good(double x, double z) => Good(x, z, Lvl);
        public bool Good(double x, double z, int h)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return !land.Thorny(c) && land.Region[c] == 8 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
                && land.Path[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c) && (h < 0 || land.Heights[c] == h) && land.StandY(x, z) > LandShape.WATER + .06;
        }

        // otsBeach(i, j): water next to the cell
        public bool Beach(int i, int j)
        {
            int[] di = { 1, -1, 0, 0 }, dj = { 0, 0, 1, -1 };
            for (int k = 0; k < 4; k++) if (land.Inb(i + di[k], j + dj[k]) && land.Heights[land.Idx(i + di[k], j + dj[k])] < 2) return true;
            return false;
        }

        // otsPick(cx, cz, r): a good spot within r, or null
        double[] Pick(double cx, double cz, double r)
        {
            for (int n = 0; n < 40; n++)
            {
                double a = Rand() * 6.283, rr = Math.Sqrt(Rand()) * r, x = cx + Math.Cos(a) * rr, z = cz + Math.Sin(a) * rr;
                if (Good(x, z)) return new[] { x, z };
            }
            return null;
        }

        // otsSite(): true when a place was found
        public bool Site()
        {
            double[] best = null; double bd = 1e9; double cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = Math.Max(PH3, cj - 10); j <= Math.Min(land.H - 2, cj + 10); j++)
                for (int i = Math.Max(1, ci - 10); i <= Math.Min(land.W - 2, ci + 10); i++)
                {
                    double x = i + .5, z = j + .5, dd = TerraMath.JsHypot(x - cx, z - cz);
                    int hc = land.Heights[land.Idx(i, j)];
                    if (dd > 10 || dd >= bd || !Good(x, z, hc) || !Beach(i, j)) continue;
                    int g = 0;
                    for (int b = -2; b <= 2; b++)
                        for (int a = -2; a <= 2; a++) if (TerraMath.JsHypot(a, b) <= 1.6 && Good(x + a, z + b, hc)) g++;
                    if (g < 5) continue;
                    bd = dd; best = new[] { x, z };
                }
            Sites++; C = best; Lvl = best != null ? land.Heights[land.Idx((int)Math.Floor(best[0]), (int)Math.Floor(best[1]))] : -1; Cr.Clear(); E = null;
            if (best == null) return false;
            for (int q = 0; q < 4; q++)
            {
                var p = Pick(best[0], best[1], 1.4) ?? (double[])best.Clone();
                var cr = new Crab { X = p[0], Z = p[1], Tx = p[0], Tz = p[1] };
                cr.H = Rand() * 6.28; cr.S = .72 + .1 * q; cr.C = COL[q]; cr.W = 1 + Rand() * 3; cr.St = Doing.Stop; cr.T = 0; cr.Ph = Rand() * 6.28;
                Cr.Add(cr);
            }
            var e = Pick(best[0], best[1], 1.4) ?? (double[])best.Clone();
            E = new Shell { X = e[0], Z = e[1], S = 1.12, C = COL[4] }; E.H = Rand() * 6.28;
            St = 12 + Rand() * 10;
            return true;
        }

        public bool Ok() => lands.LandOpen(8) && C != null && CamDist() < 26 && TerraMath.JsHypot(C[0] - CamX(), C[1] - CamZ()) < 12;   // otsOk

        // otsSwap(): the crab with the largest shell smaller than the empty one sets off to it, or a new shell washes up
        public int Swap()
        {
            if (E == null || Cr.Count == 0) return NONE;
            foreach (var c in Cr) if (c.St == Doing.Go || c.St == Doing.Out) return BUSY;
            Crab f = null;
            foreach (var c in Cr) if (c.S < E.S && (f == null || c.S > f.S)) f = c;
            if (f == null)
            {
                var p = Pick(C[0], C[1], 1.5);
                if (p != null) { E = new Shell { X = p[0], Z = p[1], S = 1.12, C = COL[(Wash + 5) % COL.Length] }; E.H = Rand() * 6.28; Wash++; }
                return WASHED;
            }
            double a = Math.Atan2(f.X - E.X, f.Z - E.Z);
            f.Tx = E.X + Math.Sin(a) * .16; f.Tz = E.Z + Math.Cos(a) * .16; f.St = Doing.Go; St = 22 + Rand() * 18;
            return MOVED;
        }

        // updateOts415(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8))
            {
                if (C != null) { C = null; Lvl = -1; Cr.Clear(); E = null; K = 0; NShell = NBody = NTail = 0; }
                return;
            }
            if ((Chk -= d) <= 0)
            {
                Chk = 3; var c0 = C;
                if (c0 == null || (K == 0 && TerraMath.JsHypot(c0[0] - CamX(), c0[1] - CamZ()) > 14) || !Good(c0[0], c0[1]))
                    if (lands.LandOpen(8) && CamDist() < 26) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || C == null) { NShell = NBody = NTail = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1; var em = E;   // the empty shell as it was when the frame began
            if (!Hold)
            {
                if ((St -= d) <= 0) { if (Swap() != MOVED) St = 8 + Rand() * 6; }
                foreach (var c in Cr)
                {
                    if (c.St == Doing.Stop)
                    {
                        if ((c.W -= d) <= 0)
                        {
                            var p = Pick(C[0], C[1], 1.5);
                            if (p != null) { c.Tx = p[0]; c.Tz = p[1]; c.St = Doing.Walk; } else c.W = 2;
                        }
                    }
                    else if (c.St == Doing.Walk || c.St == Doing.Go)
                    {
                        double dx = c.Tx - c.X, dz = c.Tz - c.Z, L = TerraMath.JsHypot(dx, dz);
                        if (L < .03)
                        {
                            if (c.St == Doing.Go && em != null) { c.St = Doing.Out; c.T = 0; c.Sx = c.X; c.Sz = c.Z; }
                            else { c.St = Doing.Stop; c.W = 1 + Rand() * 3; }
                        }
                        else
                        {
                            double sp = (c.St == Doing.Go ? .16 : .1 + .04 * Math.Sin(c.Ph)) * m * d, v = Math.Min(L, sp), nx = c.X + dx / L * v, nz = c.Z + dz / L * v;
                            if (Good(nx, nz) || c.St == Doing.Go) { c.X = nx; c.Z = nz; }
                            else { c.St = Doing.Stop; c.W = 1; Bad++; }
                            double dh = Math.Atan2(dx, dz) - c.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); c.H += dh * Math.Min(1, d * 5);
                        }
                    }
                    else if (c.St == Doing.Out && em != null)
                    {
                        c.T += d;
                        if (c.T >= 1.3)
                        {
                            double os = c.S; int oc = c.C;
                            c.S = em.S; c.C = em.C; c.X = em.X; c.Z = em.Z; c.H = em.H;
                            em.X = c.Sx; em.Z = c.Sz; em.S = os; em.C = oc; em.H = c.H + 2.2;
                            c.St = Doing.Stop; c.W = 2 + Rand() * 2; Swaps++;
                            if (CamDist() < 20 && TerraMath.JsHypot(C[0] - CamX(), C[1] - CamZ()) < 8 && !Said)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
                            }
                        }
                    }
                }
            }
            int n = 0, nb = 0, na = 0;
            foreach (var c in Cr)
            {
                double bob = c.St == Doing.Walk || c.St == Doing.Go ? Math.Abs(Math.Sin(t * 14 + c.Ph)) * .008 * m : 0;
                if (c.St == Doing.Out && em != null)
                {
                    double u = Math.Min(1, c.T / 1.3), x = c.Sx + (em.X - c.Sx) * u, z = c.Sz + (em.Z - c.Sz) * u, y = land.StandY(x, z) + .035 * Math.Sin(Math.PI * u) * m,
                           ry = Math.Atan2(em.X - c.Sx, em.Z - c.Sz);
                    Put7(ShellAt[n], c.Sx + TerraMath.Wdx(c.Sx, c.Sz), land.StandY(c.Sx, c.Sz), c.Sz + TerraMath.Wdz(c.Sx, c.Sz), c.H, 0, c.S * kk * SIZE); ShellCol[n++] = c.C;
                    Put6(BodyAt[nb++], x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z), ry, .85 * kk * SIZE);
                    Put6(TailAt[na++], x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z), ry, .85 * kk * SIZE);
                    continue;
                }
                double cy = land.StandY(c.X, c.Z) + bob, px = c.X + TerraMath.Wdx(c.X, c.Z), pz = c.Z + TerraMath.Wdz(c.X, c.Z);
                Put7(ShellAt[n], px, cy, pz, c.H, 0, c.S * kk * SIZE); ShellCol[n++] = c.C;
                Put6(BodyAt[nb++], px, cy, pz, c.H, c.S * kk * SIZE);
            }
            if (em != null) { Put7(ShellAt[n], em.X + TerraMath.Wdx(em.X, em.Z), land.StandY(em.X, em.Z), em.Z + TerraMath.Wdz(em.X, em.Z), em.H, .5, em.S * kk * SIZE); ShellCol[n++] = em.C; }
            NShell = n; NBody = nb; NTail = na;
        }

        static void Put7(double[] o, double x, double y, double z, double ry, double rz, double s) { o[0] = x; o[1] = y; o[2] = z; o[3] = ry; o[4] = 0; o[5] = rz; o[6] = s; }
        static void Put6(double[] o, double x, double y, double z, double ry, double s) { o[0] = x; o[1] = y; o[2] = z; o[3] = ry; o[4] = 0; o[5] = s; }
    }
}
