// Warthogs on the warm land's meadow (step U309), the prototype's updateWtg432 (WTG, wtgFar, wtgSite, wtgPick, wtgHome, wtgStep,
// wtgOk, wtgScare): every 6 s while they graze the burrow is checked: the open flat cell of the warm land (as the meerkats'
// srkGood) with the most such cells in its 5×5 (16 or more), kept 3 from the zebras', elephants', giraffes', meerkats' and rhino's
// spots, 2.5 from the warm spring, 6 from the smoking hill and 5 from the lake. A sow and three piglets (.55 of her): the sow kneels
// on her front knees 5–9 s, then walks .2 a second to a spot .5–1.4 from the burrow with clear walks; the piglets keep their places
// beside and behind her and kneel when there. Every 40–60 s (or Scare()) they run, tails up: the piglets .8 a second straight into
// the burrow head first, the sow .7 a second to a point .45 out, turns round and backs in .3 a second. They hide 6 s, the sow peeps
// out 2.5 s, then she and the piglets one by one come out .35 a second to spots .5–.8 away and graze again. Shown while land 7 is
// open, the view under 30 and the burrow within 14 of it; they fade in and out. The chronicle and a message on the first run seen
// near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Warthogs
    {
        public const string CHRON = "wtg432";       // «На лугу Тёплой земли бородавочники бегут к норе, задрав хвосты»
        public const string SEEN_T = "Бородавочники удирают в нору!";
        public const double SIZE = 1;               // WTG_S
        public const int ND = 24, PH3 = 100;        // wtgD's count; the warm lands' first row
        // WTG_OF: the piglets' places beside and behind the sow
        public static readonly double[][] OF = { new[] { 0.0, 0 }, new[] { -.32, .3 }, new[] { -.36, -.28 }, new[] { -.62, .02 } };
        // the legs' places on the body [x, z] and which way each swings
        public static readonly double[][] LEGS = { new[] { .15, .065, 1 }, new[] { .15, -.065, -1 }, new[] { -.15, .065, -1 }, new[] { -.15, -.065, 1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.wtgHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Herd { Graze, Run, Hide, Peep, Out }
        public enum Doing { Kneel, Walk, Go, In, Turn, Back, Wait, Come }
        // a warthog: its size, place, heading, target, how far in the burrow, kneeling, the tail up, the walk's phase, the head's
        // tilt, what it does and its time, and how fast it moves
        public sealed class Hog { public double S, X, Z, H, Tx, Tz, In, Kn, Tail, Wph, Hd, T = 3, Mv; public Doing St; }
        public sealed class Dust { public double X, Y, Z, Age; }
        static readonly double[][] NEAR4 = { new[] { .3, 0 }, new[] { -.3, 0 }, new[] { 0, .3 }, new[] { 0, -.3 } };

        // WTG
        public double K, Chk, T = 45, T2, Tt, Em;
        public int Sites, NOpen, Runs;              // NOpen: WTG.n, the open cells round the burrow
        public bool Init, Said;
        public Herd St;
        public double[] N = { 0, 0 }, U = { 1, 0 };   // the burrow, and the way out of it
        public readonly Hog[] A = { new Hog { S = 1 }, new Hog { S = .55 }, new Hog { S = .55 }, new Hog { S = .55 } };
        public readonly List<Dust> D = new List<Dust>();
        // drawn while Shown: the burrow at NestAt [x, y, z, turn, 0, size]; NHog warthogs (not those deep in the burrow) at HogAt [x,
        // y, z, turn about y, 0, tilt about z, size]; on each the head moved (.18, .22, 0) and turned HeadA about z, the tail moved
        // (-.19, .25, 0) and turned TailA about z, each leg moved (LEGS x, .16, z), turned LegA about z and (the front legs while
        // kneeling) squashed to LegSy high; NDust dust puffs at DustAt [x, y, z, size] (flattened to .7 high)
        public bool Shown;
        public int NHog, NDust;
        public readonly double[] NestAt = new double[6], HeadA = new double[4], TailA = new double[4], LegSy = new double[4];
        public readonly double[][] HogAt = new double[4][], LegA = new double[4][], DustAt = new double[ND][];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk; readonly Rhino rhn; readonly WarmSpring spring;

        Berths room;                                // step U1007: they stand beside each other, and make way for the caravan

        public Warthogs(LandShape land, Lands lands, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, Rhino rhn, WarmSpring spring, int seed = 432)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.rhn = rhn; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 4; k++) { HogAt[k] = new double[7]; LegA[k] = new double[4]; }
            for (int k = 0; k < ND; k++) DustAt[k] = new double[4];
        }

        // lifeGround68(c, 7)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        // srkGood(x, z): open ground, flat within .06
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!Life(c) || land.Obj[c] != 0) return false;
            double y = land.Underfoot(x, z);
            foreach (var o in NEAR4) if (Math.Abs(land.Underfoot(x + o[0], z + o[1]) - y) > .06) return false;
            return true;
        }

        // wtgFar(x, z)
        public bool Far(double x, double z)
        {
            var L = new List<double[]>();
            if (zbr.Init) { L.Add(zbr.A); L.Add(zbr.B); }
            if (ele.Init) { L.Add(ele.Hp); L.Add(ele.Sp); }
            if (grf.Init) L.AddRange(grf.S);
            if (srk.Init) L.AddRange(srk.M);
            if (rhn.Init) { L.Add(rhn.Hm); L.Add(rhn.P); }
            foreach (var p in L) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // grfPath(x0, z0, x1, z1): a clear walk in steps of .12
        bool Path(double x0, double z0, double x1, double z1)
        {
            double d = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(d / .12), pc = Guide.CellAt(land, x0, z0);
            for (int q = 1; q <= n; q++)
            {
                int c = Guide.CellAt(land, x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n);
                if (!Life(c) || Math.Abs(land.Heights[c] - land.Heights[pc]) > 1) return false;
                pc = c;
            }
            return true;
        }

        // wtgSite()
        public bool Site()
        {
            Sites++;
            double[] best = null; double bn = 0;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!Good(x, z) || !Far(x, z)) continue;
                    double n = .01 * TerraMath.Hash(i * 1.3, j * 2.9);
                    for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++) if (Good(x + a, z + b)) n++;
                    if (n > bn) { bn = n; best = new[] { x, z }; }
                }
            if (best == null || bn < 16) { Init = false; return false; }
            N = best; NOpen = (int)Math.Floor(bn); St = Herd.Graze; T = 40 + Rand() * 20;
            var M = A[0]; M.X = best[0]; M.Z = best[1]; M.In = 0; Pick(M); M.X = M.Tx; M.Z = M.Tz; M.H = TerraMath.Hash(best[0], best[1]) * 6.283; M.St = Doing.Kneel; M.T = 5;
            for (int q = 1; q < 4; q++) { var h = A[q]; h.X = M.X; h.Z = M.Z; Home(q); h.X = h.Tx; h.Z = h.Tz; h.H = M.H; h.In = 0; h.St = Doing.Kneel; }
            Init = true;
            return true;
        }

        // wtgPick(a): a grazing spot .5–1.4 from the burrow
        bool Pick(Hog a)
        {
            for (int q = 0; q < 12; q++)
            {
                double g = Rand() * 6.283, r = .5 + Rand() * .9, x = N[0] + Math.Cos(g) * r, z = N[1] + Math.Sin(g) * r;
                if (Good(x, z) && Path(N[0], N[1], x, z) && Path(a.X, a.Z, x, z)) { a.Tx = x; a.Tz = z; return true; }
            }
            a.Tx = a.X; a.Tz = a.Z;
            return false;
        }

        // wtgHome(q): piglet q's place by the sow
        void Home(int q)
        {
            var M = A[0]; var a = A[q]; var o = OF[q];
            double c = Math.Cos(M.H), s = Math.Sin(M.H), x = M.X + (c * o[0] - s * o[1]) * SIZE, z = M.Z + (s * o[0] + c * o[1]) * SIZE;
            if (Good(x, z)) { a.Tx = x; a.Tz = z; }
            else if (TerraMath.JsHypot(a.X - M.X, a.Z - M.Z) > .8) { a.Tx = M.X; a.Tz = M.Z; }
            else { a.Tx = a.X; a.Tz = a.Z; }
        }

        // wtgStep(a, tx, tz, sp, d, back, tr): turn (backwards when back) and walk once facing; true when there
        static bool Step(Hog a, double tx, double tz, double sp, double d, bool back, double tr = 5)
        {
            double dx = tx - a.X, dz = tz - a.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .04) { a.Mv = 0; return true; }
            double dh = Math.Atan2(dz, dx) + (back ? Math.PI : 0) - a.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); a.H += dh * Math.Min(1, d * tr);
            if (Math.Abs(dh) < .7) { double v = Math.Min(L, sp * d); a.X += dx / L * v; a.Z += dz / L * v; a.Wph += v * (back ? -20 : 20) / a.S; a.Mv = sp; }
            else a.Mv = 0;
            return false;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(N[0] - CamX(), N[1] - CamZ()) < 14;   // wtgOk

        // wtgScare(): all run for the burrow, while grazing
        public bool Scare()
        {
            if (!Init || St != Herd.Graze) return false;
            var M = A[0]; double L = TerraMath.JsHypot(M.X - N[0], M.Z - N[1]);
            U = L > .1 ? new[] { (M.X - N[0]) / L, (M.Z - N[1]) / L } : new[] { Math.Cos(M.H), Math.Sin(M.H) };
            St = Herd.Run; Runs++; T2 = 0;
            foreach (var a in A) a.St = Doing.Go;
            if (K > .5 && CamDist() < 24 && TerraMath.JsHypot(N[0] - CamX(), N[1] - CamZ()) < 10)
            {
                Tone?.Invoke(150, .12, .03, "square", -40, 0); Tone?.Invoke(240, .08, .02, "square", -60, .12);
                if (!Said)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
            }
            return true;
        }

        void Hide() { Shown = false; NHog = NDust = 0; }

        // updateWtg432(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; D.Clear(); } Hide(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (St == Herd.Graze && !Good(N[0], N[1]))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, m = ReducedMotion ? 0 : 1; var M = A[0];
            if (!Hold)
            {
                double dd = d * m; Tt += dd;
                if (St == Herd.Graze)
                {
                    if ((T -= d) <= 0) Scare();
                    else
                    {
                        if (M.St == Doing.Kneel) { M.Mv = 0; if ((M.T -= d) <= 0) { M.St = Doing.Walk; Pick(M); } }
                        else if (Step(M, M.Tx, M.Tz, .2, dd, false, 2)) { M.St = Doing.Kneel; M.T = 5 + Rand() * 4; }
                        for (int q = 1; q < 4; q++)
                        {
                            var a = A[q]; Home(q); double L = TerraMath.JsHypot(a.Tx - a.X, a.Tz - a.Z);
                            if (a.St == Doing.Kneel && L > .25) a.St = Doing.Walk;
                            if (a.St == Doing.Walk) { if (Step(a, a.Tx, a.Tz, .3, dd, false, 3) || L < .08) a.St = Doing.Kneel; }
                            else { a.Mv = 0; double dh = M.H - a.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); a.H += dh * Math.Min(1, dd * .5); }
                        }
                    }
                }
                else if (St == Herd.Run)
                {
                    bool all = true;
                    for (int q = 1; q < 4; q++) { var a = A[q]; if (a.St == Doing.Go && Step(a, N[0], N[1], .8, dd, false)) a.St = Doing.In; if (a.St != Doing.In) all = false; }
                    double qx = N[0] + U[0] * .45 * SIZE, qz = N[1] + U[1] * .45 * SIZE;
                    if (M.St == Doing.Go && Step(M, qx, qz, .7, dd, false)) { M.St = Doing.Turn; M.T = 1.5; }
                    else if (M.St == Doing.Turn)
                    {
                        M.Mv = 0; double dh = Math.Atan2(U[1], U[0]) - M.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); M.H += dh * Math.Min(1, dd * 4); M.T -= d;
                        if (Math.Abs(dh) < .1 && (all || M.T <= 0)) M.St = Doing.Back;
                    }
                    else if (M.St == Doing.Back && Step(M, N[0], N[1], .3, dd, true)) M.St = Doing.In;
                    if (M.St == Doing.In && all) { St = Herd.Hide; T = 6; }
                }
                else if (St == Herd.Hide) { if ((T -= d) <= 0) { St = Herd.Peep; T = 2.5; } }
                else if (St == Herd.Peep)
                {
                    if ((T -= d) <= 0)
                    {
                        St = Herd.Out; T2 = 0;
                        for (int q = 0; q < 4; q++)
                        {
                            var a = A[q]; a.X = N[0]; a.Z = N[1]; bool ok = false;
                            for (int n = 0; n < 10 && !ok; n++)
                            {
                                double g = Math.Atan2(U[1], U[0]); g += q != 0 ? (Rand() - .5) * 2.4 : 0; g += n != 0 ? (Rand() - .5) * n : 0;
                                double r = .5 + .3 * Rand(), x = N[0] + Math.Cos(g) * r, z = N[1] + Math.Sin(g) * r;
                                if (Good(x, z) && Path(N[0], N[1], x, z)) { a.Tx = x; a.Tz = z; ok = true; }
                            }
                            if (!ok) { a.Tx = N[0] + U[0] * .5; a.Tz = N[1] + U[1] * .5; }
                            a.H = Math.Atan2(a.Tz - N[1], a.Tx - N[0]); a.St = Doing.Wait;
                        }
                    }
                }
                else
                {
                    T2 += dd; bool all = true;
                    for (int q = 0; q < 4; q++)
                    {
                        var a = A[q];
                        if (a.St == Doing.Wait && T2 >= q * .8) a.St = Doing.Come;
                        if (a.St == Doing.Come && Step(a, a.Tx, a.Tz, .35, dd, false)) { a.St = Doing.Kneel; a.T = 3 + Rand() * 3; }
                        if (a.St != Doing.Kneel) all = false;
                    }
                    if (all) { St = Herd.Graze; T = 40 + Rand() * 20; }
                }
                foreach (var a in A)
                {
                    double near = TerraMath.JsHypot(a.X - N[0], a.Z - N[1]), r = .3 * a.S * SIZE;
                    if (St == Herd.Peep && ReferenceEquals(a, M)) a.In += (.55 - a.In) * Math.Min(1, dd * 3);
                    else if (St == Herd.Hide || a.St == Doing.In || a.St == Doing.Wait) a.In = 1;
                    else if (a.St == Doing.Go || a.St == Doing.Back || a.St == Doing.Come) a.In = Math.Max(0, Math.Min(1, 1 - near / r));
                    else a.In = Math.Max(0, a.In - dd * 2);
                    double kn = a.St == Doing.Kneel && St == Herd.Graze ? 1 : 0; a.Kn += (kn - a.Kn) * Math.Min(1, dd * 3);
                    double up = St == Herd.Run || St == Herd.Out ? 1 : 0; a.Tail += (up - a.Tail) * Math.Min(1, dd * 5);
                    double hd = a.Kn > .5 ? -.75 + .12 * Math.Sin(Tt * 3 + a.S * 7) : (St == Herd.Peep ? .15 : a.Mv > .5 ? .05 : -.2); a.Hd += (hd - a.Hd) * Math.Min(1, dd * 4);
                    if (a.Mv >= .6 && a.In < .2)
                    {
                        Em += dd * a.Mv * 6;
                        if (Em >= 1) { Em--; D.Add(new Dust { X = a.X - Math.Cos(a.H) * .15 * a.S, Y = land.Underfoot(a.X, a.Z) + .03, Z = a.Z - Math.Sin(a.H) * .15 * a.S, Age = 0 }); }
                    }
                }
                while (D.Count > ND) D.RemoveAt(0);
                foreach (var p in D) { p.Age += dd; p.Y += .12 * dd; }
                D.RemoveAll(p => !(p.Age < 1.2));
            }
            NestAt[0] = N[0]; NestAt[1] = land.Underfoot(N[0], N[1]) + .005; NestAt[2] = N[1]; NestAt[3] = -Math.Atan2(U[1], U[0]); NestAt[4] = 0; NestAt[5] = kk;
            int nh = 0; room ??= new Berths(land, 4, .48, .20) { Seen = true };
            for (int q = 0; q < 4; q++)
            {
                var a = A[q]; if (a.In > .97) continue;
                double S = a.S * SIZE * kk, pin = a.St == Doing.Go && !ReferenceEquals(a, M) ? -.5 * a.In : .4 * a.In;
                double gx = a.X, gz = a.Z; if (a.In < .1) room.At(q, ref gx, ref gz, Math.PI / 2 - a.H, true, a.Mv > 0, a.S);
                double y = land.Underfoot(gx, gz) - a.In * .35 * S - .03 * a.Kn * S + (a.Mv > 0 ? .012 * S * Math.Abs(Math.Sin(a.Wph)) : 0);
                var o = HogAt[nh]; o[0] = gx; o[1] = y; o[2] = gz; o[3] = -a.H; o[4] = 0; o[5] = -.22 * a.Kn + pin; o[6] = S;
                HeadA[nh] = a.Hd;
                TailA[nh] = -.35 - (Math.PI - .5) * a.Tail + .08 * Math.Sin(Tt * 9 + a.S * 5) * a.Tail;
                double sw = a.Mv > 0 ? Math.Sin(a.Wph) * .45 : 0;
                for (int l = 0; l < 4; l++) LegA[nh][l] = LEGS[l][2] * sw + (LEGS[l][0] > 0 ? -1.1 * a.Kn : 0);
                LegSy[nh] = a.Kn > 0 ? 1 - .4 * a.Kn : 1;
                nh++;
            }
            room.Part(d); NHog = nh;
            int nd = 0;
            foreach (var p in D)
            {
                double f = p.Age / 1.2, sc = kk * (.7 + 1.8 * f) * (1 - .6 * f);
                var o = DustAt[nd++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sc;
            }
            NDust = nd;
            Shown = true;
        }
    }
}
