// A lioness and her two cubs under a shade tree on the warm land (step U314), the prototype's updateLns437 (LNS, lnsFar, lnsRing,
// lnsSite, lnsNapAt, lnsTip, lnsCub, lnsPlay, lnsOk, lnsWalk): every 6 s while they nap the place is checked: a tree of the warm land
// with an open flat neighbour (as the meerkats' srkGood) that has 14 or more such points in its 5×5, and a play place 1.15 further
// out on the meadow with a ring of radius .6 all open; 3 from the zebras', elephants', giraffes', meerkats', rhino's, warthogs', dung
// pat's and weavers' spots, 2.5 from the warm spring, 6 from the smoking hill and 5 from the lake. She lies (1.3 times) by the tree,
// side-on to it, looks about, yawns every 15–25 s and licks a napping cub; her tail flicks along the ground. The cubs play in turns
// (Play or every 6–15 s): chase round the play place, wrestle face to face, pounce (one creeps up, crouches, leaps on her tail tip and
// tumbles) and nap by her belly. Shown while land 7 is open, the view under 28 and she within 12 of it; they fade in and out. The
// chronicle and a message on the first pounce seen near. Looks and sound only.
using System;

namespace TerraMir.Core
{
    public sealed class Lioness
    {
        public const string CHRON = "lns437";       // «Под деревом на Тёплой земле отдыхает львица, а львята играют и ловят её хвост»
        public const string SEEN_T = "Львёнок поймал мамин хвост!";
        public const double SIZE = 1.3;             // LNS_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public const int PH3 = 100;                 // the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.lnsHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Phase { Chase, Wrestle, Pounce, Nap }
        public enum Doing { Nap, Run, Go, Wr, Sit, Stalk, Crouch, Leap, Tumble, ToNap }
        public sealed class Cub { public double X, Z, Y, H, Pitch, Roll, Lie = 1, Wph, Cr, U; public Doing St; public double[] F; }

        // LNS
        public double K, Chk, X, Z, H, Rr = .9, T = 4, Tt, Hy, Yaw, Jaw, Yt = 12, Lick, Jerk, A;
        public int Sites, Yawns, Licks, Pounces, Chases, Wrestles, Naps, Who;
        public bool Init, Said;
        public Phase Ph = Phase.Nap;
        public double[] Tree = { 0, 0 }, C = { 0, 0 };   // the tree, the play place
        public double[] Lk;                         // LNS.lk: where the hyenas are while they come near (step U390), or null
        public readonly Cub[] Cubs = { new Cub(), new Cub() };
        // drawn while Shown: the lioness at BodyAt [x, y, z, turn about y, 0, 0, size] (Euler YXZ); her head moved (.36, .26, 0), turned
        // HeadY about y and HeadZ about z; the jaw on it moved (.12, -.03, 0) and turned JawZ about z; the tail moved (-.38, .06, 0),
        // turned TailY about y and TailZ about z. The cubs at CubAt [x, y, z, turn about y, roll about x, pitch about z, size] (Euler
        // YXZ) then turned CubWob about y; their legs (four each, in the order of LEGS) moved (lx, .2, lz) and turned LegZ about z
        public bool Shown;
        public double HeadY, HeadZ, JawZ, TailY, TailZ;
        public readonly double[] BodyAt = new double[7], CubWob = new double[2], LegZ = new double[8];
        public readonly double[][] CubAt = { new double[7], new double[7] };
        public static readonly double[][] LEGS = { new[] { .15, .07, 1 }, new[] { .15, -.07, -1 }, new[] { -.15, .07, -1 }, new[] { -.15, -.07, 1 } };
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk; readonly Rhino rhn; readonly Warthogs wtg; readonly Weavers wvr; readonly Scarab scb; readonly WarmSpring spring;

        public Lioness(LandShape land, Lands lands, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, Rhino rhn, Warthogs wtg, Weavers wvr, Scarab scb, WarmSpring spring, int seed = 437)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.rhn = rhn; this.wtg = wtg; this.wvr = wvr; this.scb = scb; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // lnsFar(x, z)
        public bool Far(double x, double z)
        {
            var P = new System.Collections.Generic.List<double[]>();
            if (zbr.Init) { P.Add(zbr.A); P.Add(zbr.B); }
            if (ele.Init) { P.Add(ele.Hp); P.Add(ele.Sp); }
            if (grf.Init) P.AddRange(grf.S);
            if (srk.Init) P.AddRange(srk.M);
            if (rhn.Init) { P.Add(rhn.Hm); P.Add(rhn.P); }
            if (wtg.Init) P.Add(wtg.N);
            if (scb.Init) P.Add(scb.C);
            if (wvr.Init) P.Add(new[] { wvr.Tx, wvr.Tz });
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // lnsRing(C, r): sixteen points round C all open
        public bool Ring(double[] c, double r)
        {
            for (int q = 0; q < 16; q++) { double a = q * .3927; if (!srk.Good(c[0] + Math.Cos(a) * r, c[1] + Math.Sin(a) * r)) return false; }
            return true;
        }

        // lnsSite()
        public bool Site()
        {
            Sites++;
            double bs = 0; double[] bTree = null, bC = null; double bx = 0, bz = 0, bh = 0;
            int[][] dirs = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Obj[c] != Flora.T_TREE || lands.Hidden(c)) continue;
                    foreach (var ab in dirs)
                    {
                        int a = ab[0], b = ab[1];
                        double nx = i + a + .5, nz = j + b + .5;
                        if (!srk.Good(nx, nz) || !Far(nx, nz)) continue;
                        var cc = new[] { nx + a * 1.15, nz + b * 1.15 };
                        if (!srk.Good(cc[0], cc[1])) continue;
                        double n = .01 * TerraMath.Hash(nx * 1.3, nz * .7);
                        for (int y = -2; y <= 2; y++) for (int x = -2; x <= 2; x++) if (srk.Good(nx + x, nz + y) || land.Thorny(land.Inb(i + a + x, j + b + y) ? land.Idx(i + a + x, j + b + y) : c)) n++;      // a cactus does not make a place worse (step U956)
                        if (n < 14 || n <= bs) continue;
                        if (!Ring(cc, .6)) continue;
                        bs = n; bTree = new[] { i + .5, j + .5 }; bx = nx - a * .15; bz = nz - b * .15; bh = Math.Atan2(b, a) + Math.PI / 2; bC = cc;
                    }
                }
            if (bTree == null) { Init = false; return false; }
            Tree = bTree; X = bx; Z = bz; H = bh; C = bC;
            Rr = Ring(C, .8) ? .8 : Ring(C, .7) ? .7 : .6; Ph = Phase.Nap; T = 4;
            for (int q = 0; q < 2; q++)
            {
                var c = Cubs[q]; SetCub(q, Doing.Nap); var p = NapAt(q);
                c.X = p[0]; c.Z = p[1]; c.H = H + (q == 1 ? 2.6 : -2.6); c.Lie = 1;
            }
            Init = true;
            return true;
        }

        // lnsNapAt(q): where cub q naps, by her belly
        public double[] NapAt(int q)
        {
            double c = Math.Cos(H), s = Math.Sin(H), ox = q == 1 ? .05 : -.2, oz = -.32 * Grown;
            double v = Math.Cos(H) * (C[1] - Z) - Math.Sin(H) * (C[0] - X), sx = v > 0 ? 1 : v < 0 ? -1 : 1;
            return new[] { X + (c * ox - s * oz * -sx) * Grown, Z + (s * ox + c * oz * -sx) * Grown };
        }

        // lnsTip(out): her tail's tip
        public double[] Tip()
        {
            double a = H + Math.PI + .25 * Math.Sin(Tt * .7) + Jerk * .5, bx = X - Math.Cos(H) * .38 * Grown, bz = Z - Math.Sin(H) * .38 * Grown;
            return new[] { bx + Math.Cos(a) * .52 * Grown, bz + Math.Sin(a) * .52 * Grown };
        }

        // lnsCub(q, st)
        void SetCub(int q, Doing st) { var c = Cubs[q]; c.St = st; c.U = 0; c.F = null; c.Cr = 0; c.Pitch = 0; c.Roll = 0; }

        // lnsPlay(kind, dur): the cubs start a game (any of the four when kind is null); false when there is no lioness
        public bool Play(Phase? kind = null, double dur = 0)
        {
            if (!Init) return false;
            var k = kind ?? (Phase)(int)Math.Floor(Rand() * 4);
            if (k == Phase.Chase && !Ring(C, Rr)) k = Phase.Wrestle;
            Ph = k; T = k == Phase.Chase ? 10 : k == Phase.Wrestle ? 7 : k == Phase.Pounce ? 6 : 12; Who = Rand() < .5 ? 0 : 1;
            if (k == Phase.Chase) { Chases++; A = Math.Atan2(Cubs[0].Z - C[1], Cubs[0].X - C[0]); SetCub(0, Doing.Run); SetCub(1, Doing.Run); }
            else if (k == Phase.Wrestle) { Wrestles++; SetCub(0, Doing.Go); SetCub(1, Doing.Go); }
            else if (k == Phase.Pounce) { SetCub(Who, Doing.Stalk); SetCub(1 - Who, Doing.Go); }
            else { Naps++; SetCub(0, Doing.ToNap); SetCub(1, Doing.ToNap); }
            if (dur != 0) T = dur;
            return true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 28 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12;   // lnsOk

        // lnsWalk(c, tx, tz, sp, d): true when there
        static bool Walk(Cub c, double tx, double tz, double sp, double d)
        {
            double dx = tx - c.X, dz = tz - c.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .04) return true;
            double dh = Math.Atan2(dz, dx) - c.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            c.H += dh * Math.Min(1, d * 6);
            if (Math.Abs(dh) < .9) { double v = Math.Min(L, sp * d); c.X += dx / L * v; c.Z += dz / L * v; c.Wph += v * 30; }
            return false;
        }

        static double Wrap(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        // updateLns437(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Shown = false; return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (Ph == Phase.Nap && (!srk.Good(C[0], C[1]) || land.Obj[Guide.CellAt(land, Tree[0], Tree[1])] != Flora.T_TREE))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = Grown * kk;
            bool near = CamDist() < 20 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 8;
            var tip = Tip();
            if (!Hold)
            {
                double dd = d * m; Tt += dd; Jerk = Math.Max(0, Jerk - dd * .8);
                if ((Yt -= d) <= 0 && Yaw <= 0) { Yaw = 1.8; Yt = 15 + Rand() * 10; Yawns++; if (near) Tone?.Invoke(75, .6, .035, "sawtooth", -20, 0); }
                if (Yaw > 0) { Yaw -= dd; Jaw = Math.Sin(Math.Min(1, (1.8 - Yaw) / 1.8) * Math.PI); } else Jaw = 0;
                if ((T -= d) <= 0)
                {
                    if (Ph == Phase.Nap) Play((Phase)(int)Math.Floor(Rand() * 3));
                    else Play(Rand() < .35 ? Phase.Nap : (Phase?)null);
                }
                if (Ph == Phase.Chase)
                {
                    A += dd * .9 / Rr * .9;
                    if (Math.Floor(T / 3.4) != Math.Floor((T + d) / 3.4)) Who = 1 - Who;
                    for (int q = 0; q < 2; q++)
                    {
                        var c = Cubs[q]; double a = A - (q == Who ? 0 : .4), tx = C[0] + Math.Cos(a) * Rr, tz = C[1] + Math.Sin(a) * Rr;
                        if (c.St == Doing.Run) { c.Lie = Math.Max(0, c.Lie - dd * 3); Walk(c, tx, tz, 1.2, dd); }
                    }
                }
                else if (Ph == Phase.Wrestle)
                {
                    double a = Math.Atan2(C[1] - Z, C[0] - X) + .6, wx = C[0] + Math.Cos(a) * .15, wz = C[1] + Math.Sin(a) * .15;
                    for (int q = 0; q < 2; q++)
                    {
                        var c = Cubs[q]; c.Lie = Math.Max(0, c.Lie - dd * 3);
                        double sg = q == 1 ? 1 : -1, tx = wx + Math.Cos(a + 1.57) * .1 * sg, tz = wz + Math.Sin(a + 1.57) * .1 * sg;
                        if (c.St == Doing.Go) { if (Walk(c, tx, tz, .5, dd)) c.St = Doing.Wr; }
                        else
                        {
                            var o = Cubs[1 - q]; double dh = Wrap(Math.Atan2(o.Z - c.Z, o.X - c.X) - c.H); c.H += dh * Math.Min(1, dd * 5);
                            double ph = Tt * 3 + q * Math.PI; c.Pitch = Math.Max(0, Math.Sin(ph)) * .7; c.Roll = T < 2 && q == Who ? Math.Min(1.4, (2 - T) * 1.8) : 0;
                        }
                    }
                }
                else if (Ph == Phase.Pounce)
                {
                    var c = Cubs[Who]; var o = Cubs[1 - Who]; o.Lie = Math.Max(0, o.Lie - dd * 3);
                    if (o.St == Doing.Go) { if (Walk(o, C[0], C[1], .4, dd)) o.St = Doing.Sit; }
                    else { double dh = Wrap(Math.Atan2(c.Z - o.Z, c.X - o.X) - o.H); o.H += dh * Math.Min(1, dd * 3); }
                    c.Lie = Math.Max(0, c.Lie - dd * 3);
                    double ta = Math.Atan2(tip[1] - Z, tip[0] - X), sx = tip[0] + Math.Cos(ta) * .35, sz = tip[1] + Math.Sin(ta) * .35;
                    if (c.St == Doing.Stalk)
                    {
                        if (Walk(c, srk.Good(sx, sz) ? sx : tip[0] + Math.Cos(H - 1.57) * .35, srk.Good(sx, sz) ? sz : tip[1] + Math.Sin(H - 1.57) * .35, .35, dd)) { c.St = Doing.Crouch; c.U = 1.5; }
                    }
                    else if (c.St == Doing.Crouch)
                    {
                        double dh = Wrap(Math.Atan2(tip[1] - c.Z, tip[0] - c.X) - c.H); c.H += dh * Math.Min(1, dd * 6); c.Cr = Math.Min(1, c.Cr + dd * 3);
                        if ((c.U -= dd) <= 0) { c.St = Doing.Leap; c.U = 0; c.F = new[] { c.X, c.Z, tip[0], tip[1] }; }
                    }
                    else if (c.St == Doing.Leap)
                    {
                        c.U = Math.Min(1, c.U + dd * 2); c.Cr = 0; var f = c.F;
                        c.X = f[0] + (f[2] - f[0]) * c.U; c.Z = f[1] + (f[3] - f[1]) * c.U; c.Y = Math.Sin(Math.PI * c.U) * .22 * kk; c.Pitch = .5 - c.U * .8;
                        if (c.U >= 1)
                        {
                            c.St = Doing.Tumble; c.U = 1.2; c.Y = 0; Jerk = 1; Pounces++;
                            if (near) Tone?.Invoke(950, .08, .015, "triangle", 250, 0);
                            if (!Said && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    else if (c.St == Doing.Tumble)
                    {
                        c.Pitch = 0; c.Roll = Math.Sin((1.2 - c.U) / 1.2 * Math.PI) * 1.5;
                        if ((c.U -= dd) <= 0) { c.Roll = 0; c.St = Doing.Sit; }
                    }
                }
                else
                {
                    for (int q = 0; q < 2; q++)
                    {
                        var c = Cubs[q]; var p = NapAt(q);
                        if (c.St == Doing.ToNap) { c.Pitch = c.Roll = 0; if (Walk(c, p[0], p[1], .4, dd)) c.St = Doing.Nap; }
                        else { c.Lie = Math.Min(1, c.Lie + dd * 1.5); double dh = Wrap(H + (q == 1 ? 2.6 : -2.6) - c.H); c.H += dh * Math.Min(1, dd * 2); }
                    }
                    if (Lick <= 0 && Cubs[0].St == Doing.Nap && Cubs[1].St == Doing.Nap && Rand() < dd * .15) { Lick = 2.5; Licks++; }
                }
                Lick = Math.Max(0, Lick - dd);
                foreach (var c in Cubs) if (c.St != Doing.Leap) c.Y = Math.Max(0, c.Y - dd);
            }
            // the head looks at the hyenas while they come near (Lk, step U390), else at the cub that plays, or the one she licks
            var tg = Lick > 0 ? Cubs[0] : Cubs[Who];
            double tgx = Lk != null ? Lk[0] : tg.X, tgz = Lk != null ? Lk[1] : tg.Z;
            double hy = Wrap(Math.Atan2(tgz - Z, tgx - X) - H); hy = Math.Max(-1.1, Math.Min(1.1, hy)); Hy += (hy - Hy) * Math.Min(1, d * 2);
            Shown = true;
            BodyAt[0] = X; BodyAt[1] = land.Underfoot(X, Z); BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = 0; BodyAt[6] = S;
            HeadY = -Hy; HeadZ = Lick > 0 ? -.45 : .05 + .25 * Jaw;
            JawZ = -.7 * Jaw - (Lick > 0 ? .15 * Math.Abs(Math.Sin(Tt * 8)) : 0);
            TailY = -(.25 * Math.Sin(Tt * .7) + Jerk * .5); TailZ = -.12 + .15 * Math.Max(0, Math.Sin(Tt * 5)) * (1 - Jerk);
            double CS = S * .42; int nl = 0;
            for (int q = 0; q < 2; q++)
            {
                var c = Cubs[q]; bool run = c.St == Doing.Run || c.St == Doing.Go || c.St == Doing.Stalk || c.St == Doing.ToNap;
                var u = CubAt[q];
                u[0] = c.X; u[1] = land.Underfoot(c.X, c.Z) + c.Y - c.Lie * .12 * CS - c.Cr * .05 * CS; u[2] = c.Z; u[3] = -c.H; u[4] = c.Roll; u[5] = c.Pitch + 0 + c.Cr * -.15; u[6] = CS;
                CubWob[q] = c.Cr != 0 ? .12 * Math.Sin(Tt * 16) * c.Cr : 0;
                double sw = run ? Math.Sin(c.Wph) * .6 : 0;
                foreach (var L in LEGS) LegZ[nl++] = L[2] * sw + (L[0] > 0 ? -1 : 1) * 1.3 * c.Lie + (L[0] < 0 ? -.5 * c.Pitch : 0);
            }
        }
    }
}
