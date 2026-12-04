// A fiscal shrike on a warm-land bush (step U396), the prototype's updateSrp519 (SRP, srpBushOk, srpSite, srpGeom, srpOk, srpHunt,
// srpArc): every 8 s while it sits and is unset or its bush went, a bush of the warm land (open, step 2 or up) that keeps the
// pangolin's distances (pglFar; the prototype's agmFar test never fails there, as it returns true or a word) and 2.5 from the
// mongoose mound, the aardvark burrow, the lioness, the monitor, the cheetahs' rock, the gazelles, the guineafowl, the hyenas' lurk
// spot and the caracal's hide; hunting points on a .25 grid .5–1.6 from the bush (open flat ground, within .25 of the bush cell's
// height), at least 8; the most points wins (with a little hash). The shrike sits upright on the bush top, wags its tail and looks
// about. Every 6–10 s (or on Hunt()) it drops (.7 s glide) to a hunting point, pecks .5 s and with chance .7 comes up with a
// grasshopper; it flies (.8 s) to a free thorn (3 round the bush side), jabs twice (.8 s) and leaves the grasshopper impaled there,
// then hops back up. When all three thorns are full it eats one first (1 s). Shown when the view is within 30 and 14 of the bush;
// fades. The chronicle and a message on the first impaling seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FiscalShrike
    {
        public const string CHRON = "srp519";       // «На Тёплой земле на колючем кусте сидел сорокопут…»
        public const string SEEN_T = "Сорокопут наколол кузнечика на шип!";
        public const double SIZE = 1.6;             // SRP_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.srpHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Perch, Down, Peck, Up, EatGo, Hop, Stab, Eat }
        public sealed class Bird { public double X, Y, Z, H, Pitch = .6, Fl, Tail, Hd; }

        // SRP
        public double K, Chk, X, Z, T = 8, U, MinUp = 9, Tt;
        public int Sites, C = -1, Thorn = -1, Hunts, Catches, Misses, Stabs, Eats;
        public bool Init, Said, Prey;
        public Doing St = Doing.Perch;
        public double[] Top = { 0, 0, 0 }, Fr, To;
        public List<double[]> Th = new List<double[]>();   // SRP.T: the thorns [x, y, z, a]
        public List<double[]> P = new List<double[]>();    // the hunting points [x, z]
        public readonly int[] L = new int[3];               // a grasshopper on each thorn
        public readonly Bird B = new Bird();
        public readonly int[] Why = new int[3];             // SRP.why: bushes, far from the others, with points enough
        // drawn while Shown: the three.js matrices (16 numbers, column by column) of the body, the tail, the NWing wings, the three
        // thorns and the NPrey grasshoppers (those on the thorns, then the one in the bill)
        public bool Shown;
        public int NWing, NPrey;
        public readonly double[] BodyM = new double[16], TailM = new double[16];
        public readonly double[][] WingM = new double[2][], ThornM = new double[3][], PreyM = new double[4][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Pangolin pgl; readonly Meerkats srk; readonly Mongooses mng; readonly Aardvark ory;
        readonly Lioness lns; readonly NileMonitor vrn; readonly Cheetahs cht; readonly Gazelles gzl; readonly Guineafowl csr; readonly Hyenas hyn; readonly Caracal krk;

        public FiscalShrike(LandShape land, Lands lands, Pangolin pgl, Meerkats srk, Mongooses mng, Aardvark ory, Lioness lns, NileMonitor vrn, Cheetahs cht,
            Gazelles gzl, Guineafowl csr, Hyenas hyn, Caracal krk, int seed = 519)
        {
            this.land = land; this.lands = lands; this.pgl = pgl; this.srk = srk; this.mng = mng; this.ory = ory; this.lns = lns; this.vrn = vrn; this.cht = cht;
            this.gzl = gzl; this.csr = csr; this.hyn = hyn; this.krk = krk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) WingM[k] = new double[16];
            for (int k = 0; k < 3; k++) ThornM[k] = new double[16];
            for (int k = 0; k < 4; k++) PreyM[k] = new double[16];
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

        // srpBushOk(c)
        public bool BushOk(int c) => c >= 0 && c < land.N && (land.Obj[c] == Flora.T_BUSH || land.Obj[c] == Flora.T_BUSH_EMPTY) && !lands.Hidden(c) && land.Region[c] == 7
            && land.Heights[c] >= 2;

        // ngTop(c): the top of the bush in cell c (with the wind's sway)
        public double[] BushTop(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x = i + .5 + (r1 - .5) * .36, z = j + .5 + (r2 - .5) * .36;
            return new[] { x + TerraMath.Wdx(x, z), land.CurY[c] + .3 * (.85 + r3 * .4) * 1.15, z + TerraMath.Wdz(x, z) };
        }

        // srpSite(): false with no bush («Нет куста для сорокопута»)
        public bool Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var F = new List<double[]>();
            if (mng.Init) F.Add(new[] { mng.X, mng.Z });
            if (ory.Init) F.Add(new[] { ory.X, ory.Z });
            if (lns.Init) F.Add(new[] { lns.X, lns.Z });
            if (vrn.Init) F.Add(new[] { vrn.X, vrn.Z });
            if (cht.Init) F.Add(new[] { cht.X, cht.Z });
            if (gzl.Init) F.Add(new[] { gzl.X, gzl.Z });
            if (csr.Init) F.Add(new[] { csr.X, csr.Z });
            if (hyn.Init) F.Add(hyn.L);
            if (krk.Init) F.Add(new[] { krk.Hx, krk.Hz });
            int best = -1; double bs = 1e9, bx = 0, bz = 0; List<double[]> bP = null;
            for (int c = 0; c < land.N; c++)
            {
                if (land.Region[c] != 7 || !BushOk(c)) continue;
                Why[0]++;
                int i = c % land.W, j = c / land.W; double x = i + .5, z = j + .5;
                if (!pgl.Far(x, z)) continue;   // !agmFar(x, z) is never true: agmFar gives true or a word
                bool near = false;
                foreach (var p in F) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < 2.5) { near = true; break; }
                if (near) continue;
                Why[1]++;
                double y0 = land.CurY[c];
                var Pc = new List<double[]>();
                for (double a = -1.5; a <= 1.51; a += .25)
                    for (double b = -1.5; b <= 1.51; b += .25)
                    {
                        double px = x + a, pz = z + b, r = TerraMath.JsHypot(a, b);
                        if (r < .5 || r > 1.6 || !srk.Good(px, pz) || Math.Abs(land.StandY(px, pz) - y0) > .25) continue;
                        Pc.Add(new[] { px, pz });
                    }
                if (Pc.Count < 8) continue;
                Why[2]++;
                double sc = -Pc.Count + TerraMath.Hash(i * .71, j * .37) * 4;
                if (sc < bs) { bs = sc; best = c; bx = x; bz = z; bP = Pc; }
            }
            if (best < 0) { Init = false; return false; }
            C = best; X = bx; Z = bz; P = bP;
            Geom(); Array.Clear(L, 0, 3); St = Doing.Perch; T = 6 + Rand() * 4; Prey = false;
            B.X = Top[0]; B.Y = Top[1]; B.Z = Top[2]; B.H = TerraMath.Hash(X, Z) * 6.283; B.Pitch = .6; B.Fl = 0; B.Tail = 0; B.Hd = 0;
            Init = true;
            return true;
        }

        // srpGeom(): the perch on the bush top and the three thorns round its side
        void Geom()
        {
            var t = BushTop(C); double y0 = land.CurY[C], sb = (t[1] - y0) / .3;
            Top = new[] { t[0], t[1] + .02, t[2] };
            double a0 = TerraMath.Hash(Z, X) * 6.283;
            Th = new List<double[]>();
            for (int q = 0; q < 3; q++) { double a = a0 + q * 2.094; Th.Add(new[] { t[0] + Math.Cos(a) * .2 * sb, y0 + .2 * sb, t[2] + Math.Sin(a) * .2 * sb, a }); }
        }

        // srpOk()
        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;

        // srpHunt() (G.srpHunt): false with no shrike («Нет сорокопута») or busy («Сорокопут занят»)
        public bool Hunt()
        {
            if (!Init) return false;
            if (St != Doing.Perch) return false;
            var p = P[(int)Math.Floor(Rand() * P.Count)];
            St = Doing.Down; U = 0; Hunts++; Fr = new[] { B.X, B.Y, B.Z }; To = new[] { p[0], land.StandY(p[0], p[1]), p[1] };
            return true;
        }

        // srpArc(to, lift): along the smoothstep from Fr to To, lift in the middle; heading only when it moved
        void Arc(double lift)
        {
            double e = U * U * (3 - 2 * U), px = B.X, pz = B.Z;
            B.X = Fr[0] + (To[0] - Fr[0]) * e; B.Z = Fr[2] + (To[2] - Fr[2]) * e; B.Y = Fr[1] + (To[1] - Fr[1]) * e + lift * Math.Sin(Math.PI * U);
            if (TerraMath.JsHypot(B.X - px, B.Z - pz) > 1e-4) B.H = Math.Atan2(B.Z - pz, B.X - px);
        }

        double[] OffThorn(int k) { var T0 = Th[k]; return new[] { T0[0] + Math.Cos(T0[3]) * .07, T0[1], T0[2] + Math.Sin(T0[3]) * .07 }; }

        void Hide() { Shown = false; NWing = NPrey = 0; }

        // updateSrp519(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (St == Doing.Perch && (!Init || !BushOk(C))) Site(); else if (Init && St == Doing.Perch) Geom(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, S = SIZE * kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Perch)
                {
                    B.Pitch = .55; B.Fl = 0; B.Tail = .25 * Math.Max(0, Math.Sin(Tt * 3.2)) * (Math.Sin(Tt * .6) > .3 ? 1 : 0); B.H += Math.Sin(Tt * .8) * .5 * d; B.Hd = .2 * Math.Sin(Tt * 1.3);
                    if ((T -= d) <= 0)
                    {
                        T = 6 + Rand() * 4;
                        if (L[0] != 0 && L[1] != 0 && L[2] != 0)
                        {
                            St = Doing.EatGo; Thorn = Array.IndexOf(L, 1); U = 0; Fr = new[] { B.X, B.Y, B.Z }; To = OffThorn(Thorn);
                        }
                        else Hunt();
                    }
                }
                else if (St == Doing.Down)
                {
                    U = Math.Min(1, U + d / .7); B.Pitch = -.25; B.Fl += d * 8; Arc(.1);
                    if (U >= 1) { St = Doing.Peck; T = .5; }
                }
                else if (St == Doing.Peck)
                {
                    B.Pitch = 0; B.Hd = -.9 * Math.Max(0, Math.Sin((.5 - T) * Math.PI * 4));
                    if ((T -= d) <= 0)
                    {
                        Prey = Rand() < .7;
                        if (Prey) Catches++; else Misses++;
                        U = 0; Fr = new[] { B.X, B.Y, B.Z };
                        if (Prey) { Thorn = Array.IndexOf(L, 0); To = OffThorn(Thorn); }
                        else To = (double[])Top.Clone();
                        St = Doing.Up;
                    }
                }
                else if (St == Doing.Up || St == Doing.EatGo || St == Doing.Hop)
                {
                    double Tf = St == Doing.Hop ? .4 : .8;
                    U = Math.Min(1, U + d / Tf); B.Pitch = .2; B.Fl += d * 30; Arc(St == Doing.Hop ? .05 : .15);
                    if (U >= 1)
                    {
                        if (St == Doing.Hop || !Prey && St == Doing.Up) { St = Doing.Perch; B.X = Top[0]; B.Y = Top[1]; B.Z = Top[2]; }
                        else { St = St == Doing.Up ? Doing.Stab : Doing.Eat; T = St == Doing.Stab ? .8 : 1; B.H = Th[Thorn][3] + Math.PI; }
                    }
                }
                else if (St == Doing.Stab)
                {
                    B.Pitch = .1; B.Hd = -.7 * Math.Max(0, Math.Sin((.8 - T) * Math.PI * 2.5));
                    if ((T -= d) <= 0)
                    {
                        L[Thorn] = 1; Prey = false; Stabs++; St = Doing.Hop; U = 0; Fr = new[] { B.X, B.Y, B.Z }; To = (double[])Top.Clone();
                        if (!Said && near && kk > .5)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (St == Doing.Eat)
                {
                    B.Pitch = .1; B.Hd = -.5 * Math.Max(0, Math.Sin((1 - T) * Math.PI * 3));
                    if ((T -= d) <= 0) { L[Thorn] = 0; Eats++; St = Doing.Hop; U = 0; Fr = new[] { B.X, B.Y, B.Z }; To = (double[])Top.Clone(); }
                }
                if (St != Doing.Perch && St != Doing.Peck && St != Doing.Stab && St != Doing.Eat) MinUp = Math.Min(MinUp, B.Y - land.StandY(B.X, B.Z));
            }
            Shown = true;
            bool fly = St == Doing.Down || St == Doing.Up || St == Doing.EatGo || St == Doing.Hop;
            Compose(B.X, B.Y + .035 * S, B.Z, 0, -B.H, B.Pitch, S); Array.Copy(m, BodyM, 16);
            Move(-.06, 0, 0); TurnZ(fly ? .05 : -.9 - B.Tail); Array.Copy(m, TailM, 16);
            if (fly)
            {
                double ph = .8 * Math.Sin(B.Fl) * (St == Doing.Down ? .3 : 1);
                Array.Copy(BodyM, m, 16); Move(0, .02, .02); TurnX(-ph); Array.Copy(m, WingM[0], 16);
                Array.Copy(BodyM, m, 16); Move(0, .02, -.02); TurnX(Math.PI + ph); Array.Copy(m, WingM[1], 16);
                NWing = 2;
            }
            else NWing = 0;
            int ng = 0;
            for (int q = 0; q < 3; q++)
            {
                var T0 = Th[q];
                Compose(T0[0], T0[1], T0[2], 0, -T0[3], .35, kk); Array.Copy(m, ThornM[q], 16);
                if (L[q] != 0) { Move(.045, .004, 0); TurnZ(-.5); Array.Copy(m, PreyM[ng++], 16); }
            }
            if (Prey)   // the body's matrix composed again, then the grasshopper in the bill
            {
                Compose(B.X, B.Y + .035 * S, B.Z, 0, -B.H, B.Pitch, S); Move(.1, .012, 0); TurnY(1.3); Array.Copy(m, PreyM[ng++], 16);
            }
            NPrey = ng;
        }
    }
}
