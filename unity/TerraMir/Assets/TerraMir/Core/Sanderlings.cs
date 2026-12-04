// Sanderlings at the atoll's surf beside the turnstones (step U387), the prototype's updatePsk510 (PSK, pskCell, pskLine, pskSite,
// pskI, pskD0, pskEdge, pskW2, pskOk, pskWave): every 8 s while not found or when the turnstones move, the place is looked for:
// along the shore (the turnstones' water side turned) from their point 2, 1.6, 2.4 or 1.3 either way a middle; 15 lines .1 apart
// (-.7 to .7) down the water side: the waterline is the first point (.02 steps) under the water with .5 of dry free ground before
// it and .4 of water after it; the lip is where the bank reaches its top height (within .24 of the waterline) and .3 behind the
// lip must be flat free ground; the lines' waterlines and lips within .15 of their neighbours; the middle of the waterline 2 from
// the mudskippers, the ghost crabs, the hatchlings, the glowing surf, the fiddler crabs, the sea krait, the coconut crab's palm
// and crevice, the tropicbirds and the flying foxes' palm. Every 5.5–7.5 s (or on Wave()) a wave rolls in from .55 out with a
// foam line (1.6 s), runs up the bank .08–.14 (no higher than the lip) as a thin see-through sheet of water, slides back (1.9 s)
// and fades. Four sanderlings stand halfway down the bank and probe it; they dash back .16 ahead of a wave and run straight back
// to the edge after it (.06 behind it); every 2–5 s each shifts along the shore, keeping .15 from the others. Shown while land 8
// is open, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first chase
// seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Sanderlings
    {
        public const string CHRON = "psk510";       // «На кромке прибоя атолла бегали песочники — маленькие светлые кулички. Они отбегали от набегающей волны и тут же бросались обратно к краю за откатившейся водой, быстро-быстро тыкая клювом мокрый песок»
        public const string SEEN_T = "Песочники бегают за волной!";
        public const double SIZE = 2;               // PSK_S
        public const int N = 4, NL = 15, NF = 12;   // PSK_N, PSK_NL, PSK_NF
        public const int WATER_C = 0xc4ecee;        // the sheet of water (at .55, see-through, no depth writes)
        public const float WATER_A = .55f;
        static readonly double[] SV = { 2, -2, 1.6, -1.6, 2.4, -2.4, 1.3, -1.3 };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.pskHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Bird { public int Q, Run; public double A, D, Ta, Tt, H, Y, Pk, Pt, Wph; }

        // PSK
        public double K, Chk, Kx, Kz, X, Z, Ph, T = 6, A = .3, Sd, Sw, Fo = .35, MaxWet = -9, MinSep = 9, MinDry = 9, MaxOff, Tt;
        public int Sites, Dir, Waves, Chases, Flees, Pecks;
        public bool Init, Said, Cw, Fw;
        public double[] Tn = { 0, 1 }, Wd = { 1, 0 };   // PSK.t (along the shore) and PSK.wd (toward the water)
        public double[] L = new double[0], LP = new double[0];   // the waterline and the lip down each line
        public List<Bird> B = new List<Bird>();
        public readonly int[] Why = new int[4];     // PSK.why: tries, lines, smooth, far
        // drawn while Shown: NBird sanderlings at BirdAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); NFoam foam
        // boxes at FoamAt [x, y, z, turn about y, size x, y, z]; NWater pieces of the sheet of water at the three.js matrices
        // WaterM[k] (16 numbers, column by column)
        public bool Shown;
        public int NBird, NFoam, NWater;
        public readonly double[][] BirdAt = new double[N][], FoamAt = new double[NF][], WaterM = new double[2 * NF][];
        readonly LandShape land; readonly Lands lands; readonly Turnstones kms; readonly Mudskippers mdk; readonly GhostCrabs ghc; readonly Hatchlings htc;
        readonly GlowingSurf lum; readonly FiddlerCrabs skr; readonly SeaKrait plh; readonly CoconutCrab kkr; readonly Tropicbirds ftn; readonly FlyingFoxes fbt;

        public Sanderlings(LandShape land, Lands lands, Turnstones kms, Mudskippers mdk, GhostCrabs ghc, Hatchlings htc, GlowingSurf lum, FiddlerCrabs skr, SeaKrait plh,
            CoconutCrab kkr, Tropicbirds ftn, FlyingFoxes fbt, int seed = 510)
        {
            this.land = land; this.lands = lands; this.kms = kms; this.mdk = mdk; this.ghc = ghc; this.htc = htc; this.lum = lum; this.skr = skr; this.plh = plh;
            this.kkr = kkr; this.ftn = ftn; this.fbt = fbt;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BirdAt[k] = new double[7];
            for (int k = 0; k < NF; k++) FoamAt[k] = new double[7];
            for (int k = 0; k < 2 * NF; k++) WaterM[k] = new double[16];
        }

        // pskCell(x, z): a free atoll cell
        public bool Cell(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return !(land.Region[c] != 8 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || land.Rock[c] != 0 || land.Path[c] != 0 || land.Obj[c] != 0 || lands.Hidden(c));
        }

        // pskLine(cx, cz, t, wd, a): [the waterline, the lip] down the line a along the shore, or null
        double[] Line(double cx, double cz, double[] t, double[] wd, double a)
        {
            double W = LandShape.WATER, ox = cx + t[0] * a, oz = cz + t[1] * a;
            for (double d = -.6; d <= 1.1; d += .02)
            {
                double y = land.StandY(ox + wd[0] * d, oz + wd[1] * d);
                if (y >= W) continue;
                bool ok = true;
                for (double e = .02; e <= .5 && ok; e += .02) { double qx = ox + wd[0] * (d - e), qz = oz + wd[1] * (d - e); if (land.StandY(qx, qz) < W || !Cell(qx, qz)) ok = false; }
                for (double e = 0; e <= .4 && ok; e += .02) { double qx = ox + wd[0] * (d + e), qz = oz + wd[1] * (d + e); if (land.StandY(qx, qz) >= W) ok = false; }
                if (!ok) return null;
                double y0 = land.StandY(ox + wd[0] * (d - .02), oz + wd[1] * (d - .02)), d0 = d - .02 + .02 * (y0 - W) / Math.Max(1e-4, y0 - y),
                    top = land.StandY(ox + wd[0] * (d0 - .4), oz + wd[1] * (d0 - .4));
                double lip = 0; bool has = false;
                for (double u = .02; u <= .24; u += .02) { if (land.StandY(ox + wd[0] * (d0 - u), oz + wd[1] * (d0 - u)) >= top - .02) { lip = d0 - u; has = true; break; } }
                if (!has) return null;
                for (double u = 0; u <= .3; u += .03)
                {
                    double rx = ox + wd[0] * (lip - u), rz = oz + wd[1] * (lip - u), yr = land.StandY(rx, rz);
                    if (Math.Abs(yr - top) > .04 || !Cell(rx, rz)) return null;
                }
                return new[] { d0, lip };
            }
            return null;
        }

        // pskSite(): false when there is no surf («Нет прибоя для песочников»)
        public bool Site()
        {
            Sites++; Array.Clear(Why, 0, Why.Length); Kx = kms.X; Kz = kms.Z;
            var wd = kms.Wd; var t = new[] { -wd[1], wd[0] };
            var O = new List<double[]>();
            if (mdk.Init) O.Add(new[] { mdk.X, mdk.Z });
            if (ghc.Init) O.Add(new[] { ghc.X, ghc.Z });
            if (htc.Init) O.Add(new[] { htc.X, htc.Z });
            if (lum.Init) O.Add(new[] { lum.Ex, lum.Ez });
            if (skr.Init) O.Add(new[] { skr.X, skr.Z });
            if (plh.Init) O.Add(new[] { plh.X, plh.Z });
            if (kkr.Init) { O.Add(new[] { kkr.P[0], kkr.P[1] }); O.Add(new[] { kkr.B[0], kkr.B[1] }); }
            if (ftn.Init) O.Add(new[] { ftn.X, ftn.Z });
            if (fbt.Init) O.Add(new[] { fbt.C.X, fbt.C.Z });
            foreach (var sv in SV)
            {
                Why[0]++;
                double cx = kms.X + t[0] * sv, cz = kms.Z + t[1] * sv;
                var Ls = new double[NL]; var LPs = new double[NL]; bool ok = true;
                for (int k = 0; k < NL && ok; k++) { var r = Line(cx, cz, t, wd, -.7 + .1 * k); if (r == null) ok = false; else { Ls[k] = r[0]; LPs[k] = r[1]; } }
                if (!ok) continue;
                Why[1]++;
                bool rough = false;
                for (int k = 1; k < NL; k++) if (Math.Abs(Ls[k] - Ls[k - 1]) > .15 || Math.Abs(LPs[k] - LPs[k - 1]) > .15) { rough = true; break; }
                if (rough) continue;
                Why[2]++;
                double m = Ls[7], mx = cx + wd[0] * m, mz = cz + wd[1] * m;
                if (O.Any(o => TerraMath.JsHypot(o[0] - mx, o[1] - mz) < 2)) continue;
                Why[3]++;
                X = cx; Z = cz; Tn = t; Wd = new[] { wd[0], wd[1] }; L = Ls; LP = LPs; B = new List<Bird>();
                for (int q = 0; q < N; q++)
                {
                    double a = -.45 + .3 * q + .04 * (TerraMath.Hash(q, 7.7) - .5), d = I(LPs, a) + .45 * (I(Ls, a) - I(LPs, a));
                    B.Add(new Bird { Q = q, A = a, D = d, Ta = a, Tt = 1 + TerraMath.Hash(q, 3.3) * 3, H = Math.Atan2(-t[1], -t[0]), Y = 0, Run = 0, Pk = 0, Pt = .3 + TerraMath.Hash(q, 2.1) * .4, Wph = q });
                }
                Ph = T; Init = true;
                return true;
            }
            Init = false;
            return false;
        }

        // pskI(A, a): A between its lines
        static double I(double[] Ar, double a)
        {
            double f = Math.Max(0, Math.Min(NL - 1, (a + .7) / .1)); int k = Math.Min(NL - 2, (int)Math.Floor(f)); double u = f - k;
            return Ar[k] + (Ar[k + 1] - Ar[k]) * u;
        }
        public double D0(double a) => I(L, a);   // pskD0
        // pskEdge(a): where the water reaches now, never past the lip
        public double Edge(double a) { double d0 = D0(a); return d0 + Math.Max(Sw + .04 * Math.Sin(a * 5 + Sd), -Math.Min(A, d0 - I(LP, a))); }
        // pskW2(a, d): the point a along the shore and d toward the water
        double Wx(double a, double d) => X + Tn[0] * a + Wd[0] * d;
        double Wz(double a, double d) => Z + Tn[1] * a + Wd[1] * d;

        public bool Ok() => Init && kms.Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // pskOk

        // pskWave() (G.pskWave): false when there are no sanderlings («Нет песочников»)
        public bool Wave()
        {
            if (!Init) return false;
            Ph = T;
            return true;
        }

        // the sheet of water from (ax, ya, az) to (bx, yb, bz) into WaterM[NWater]: makeBasis(t, y, the way), scaled (.122 K, K, its
        // length), placed at the middle
        void Seg(double ax, double ya, double az, double bx, double yb, double bz, double Kk)
        {
            double vzx = bx - ax, vzy = yb - ya, vzz = bz - az, Ln = Math.Sqrt(vzx * vzx + vzy * vzy + vzz * vzz);
            if (Ln < .01) return;
            double s = 1 / Ln; vzx *= s; vzy *= s; vzz *= s;
            double vxx = Tn[0], vxy = 0, vxz = Tn[1];
            double vyx = vzy * vxz - vzz * vxy, vyy = vzz * vxx - vzx * vxz, vyz = vzx * vxy - vzy * vxx, vl = Math.Sqrt(vyx * vyx + vyy * vyy + vyz * vyz);
            double sy = 1 / (vl != 0 ? vl : 1); vyx *= sy; vyy *= sy; vyz *= sy;
            var e = WaterM[NWater++];
            double kx = .122 * Kk, ky = Kk, kz = Ln;
            e[0] = vxx * kx; e[1] = vxy * kx; e[2] = vxz * kx; e[3] = 0;
            e[4] = vyx * ky; e[5] = vyy * ky; e[6] = vyz * ky; e[7] = 0;
            e[8] = vzx * kz; e[9] = vzy * kz; e[10] = vzz * kz; e[11] = 0;
            e[12] = (ax + bx) / 2; e[13] = (ya + yb) / 2; e[14] = (az + bz) / 2; e[15] = 1;
        }

        // updatePsk510(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), W = LandShape.WATER;
            if (!lands.LandOpen(8) || !kms.Init) { if (Init) { Init = false; K = 0; } Shown = false; return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || TerraMath.JsHypot(Kx - kms.X, Kz - kms.Z) > .01) Site(); }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; return; }
            double Kk = K, S = SIZE * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; Ph += d;
                if (Ph >= T) { Ph = 0; T = 5.5 + Rand() * 2; A = .08 + Rand() * .06; Sd = Rand() * 6.283; Waves++; Cw = Fw = false; }
                double p = Ph / T;
                if (p < .3) { double q = p / .3; Sw = .55 - (.55 + A) * (1 - (1 - q) * (1 - q)); Dir = -1; Fo = Math.Min(1, q * 4); }
                else if (p < .62) { double q = (p - .3) / .32; Sw = -A + (A + .25) * q * q * (3 - 2 * q); Dir = 1; Fo = 1 - q; }
                else { Sw = .55; Dir = 0; Fo = 0; }
                foreach (var b in B)
                {
                    if (b.Pk > 0) b.Pk = Math.Max(0, b.Pk - d);
                    if ((b.Tt -= d) <= 0)
                    {
                        b.Tt = 2 + Rand() * 3;
                        for (int q = 0; q < 10; q++)
                        {
                            double ta = Math.Max(-.6, Math.Min(.6, b.A + (Rand() - .5) * .6));
                            if (!B.Any(g => g != b && Math.Abs(g.Ta - ta) < .15)) { b.Ta = ta; break; }
                        }
                    }
                    double gap = (Dir < 0 ? .16 : .06) + .008 * b.Q, e = Edge(b.A), lp = I(LP, b.A), dt0 = Math.Min(e - gap, lp + .45 * (D0(b.A) - lp)), dd = dt0 - b.D, da = Dir < 0 ? 0 : b.Ta - b.A;
                    double sd = Math.Max(-1.2 * d, Math.Min(1.2 * d, dd)), sa = Math.Max(-.35 * d, Math.Min(.35 * d, da));
                    b.Run = (Math.Abs(dd) > .015 || Math.Abs(da) > .01) ? 1 : 0;
                    if (b.Run != 0)
                    {
                        double x0 = Wx(b.A, b.D), z0 = Wz(b.A, b.D); b.D += sd; b.A += sa; double x1 = Wx(b.A, b.D), z1 = Wz(b.A, b.D);
                        if (TerraMath.JsHypot(x1 - x0, z1 - z0) > 1e-5) b.H = Math.Atan2(z1 - z0, x1 - x0);
                        b.Wph += d * 42;
                    }
                    if (Dir > 0 && b.Run != 0 && sd > .002 && !Cw)
                    {
                        Cw = true; Chases++;
                        if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                    if (Dir < 0 && b.Run != 0 && sd < -.002 && !Fw) { Fw = true; Flees++; }
                    if (b.Run == 0 || Dir > 0 && Math.Abs(dd) < .06) { if ((b.Pt -= d) <= 0 && b.Pk == 0) { b.Pk = .22; b.Pt = .25 + Rand() * .4; Pecks++; } }
                    b.Y = land.StandY(Wx(b.A, b.D), Wz(b.A, b.D)); MinDry = Math.Min(MinDry, b.Y - W);
                    if (Edge(b.A) < D0(b.A)) MaxWet = Math.Max(MaxWet, b.D - Edge(b.A));
                    MaxOff = Math.Max(MaxOff, Math.Abs(b.A));
                }
                for (int i = 0; i < B.Count; i++)
                    for (int j = i + 1; j < B.Count; j++)
                    {
                        Bird ba = B[i], bc = B[j];
                        double dist = TerraMath.JsHypot(Wx(ba.A, ba.D) - Wx(bc.A, bc.D), Wz(ba.A, ba.D) - Wz(bc.A, bc.D));
                        if (dist < .12)
                        {
                            double s0 = ba.A < bc.A ? -1 : 1, push = Math.Min(.02, (.12 - dist) * .5);
                            ba.A = Math.Max(-.68, Math.Min(.68, ba.A + s0 * push)); bc.A = Math.Max(-.68, Math.Min(.68, bc.A - s0 * push));
                        }
                        MinSep = Math.Min(MinSep, dist);
                    }
            }
            Shown = true; NBird = 0; NFoam = 0; NWater = 0;
            foreach (var b in B)
            {
                double wx = Wx(b.A, b.D), wz = Wz(b.A, b.D), pitch = b.Pk > 0 ? .6 * Math.Sin(Math.PI * (1 - b.Pk / .22)) : (b.Run != 0 ? .04 * Math.Sin(b.Wph) : 0),
                    hop = b.Run != 0 ? .005 * Math.Abs(Math.Sin(b.Wph)) : 0;
                var o = BirdAt[NBird++]; o[0] = wx; o[1] = land.StandY(wx, wz) + hop; o[2] = wz; o[3] = -b.H; o[4] = -pitch; o[5] = 0; o[6] = S;
            }
            for (int k = 0; k < NF && Fo > 0; k++)
            {
                double a = -.7 + 1.4 * (k + .5) / NF, e = Edge(a), d0 = D0(a), p1x = Wx(a, e), p1z = Wz(a, e), y1 = (e >= d0 ? W + .004 : land.StandY(p1x, p1z)) + .008,
                    ea = Edge(a - .06), eb = Edge(a + .06), tx = Tn[0] * .12 + Wd[0] * (eb - ea), tz = Tn[1] * .12 + Wd[1] * (eb - ea);
                var f = FoamAt[NFoam++]; f[0] = p1x; f[1] = y1; f[2] = p1z; f[3] = -Math.Atan2(tz, tx); f[4] = .14 * Kk; f[5] = Kk; f[6] = (.035 + .035 * Fo) * Kk;
                if (d0 - e > .01)
                {
                    const double lp = -9;   // the prototype's lp: the bend at the lip is never taken
                    double p2x = Wx(a, d0 + .05), p2z = Wz(a, d0 + .05), y2 = W + .006;
                    if (e < lp - .02)
                    {
                        double plx = Wx(a, lp), plz = Wz(a, lp), yl = land.StandY(plx, plz) + .008;
                        Seg(p1x, y1, p1z, plx, yl, plz, Kk); Seg(plx, yl, plz, p2x, y2, p2z, Kk);
                    }
                    else Seg(p1x, y1, p1z, p2x, y2, p2z, Kk);
                }
            }
        }
    }
}
