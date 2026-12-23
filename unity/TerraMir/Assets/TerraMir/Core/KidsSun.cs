// Step U132: «Солнечный зайчик» (zayOk, zayFree, zayRoom, kidZay, zayPick, zayPose, updateZay242; the prototype's v242): in
// the day without rain or fog, on a lawn cell with level free ground round a point .12 toward the camera, the first child
// (the lowest slot) stands .38 behind the cell's middle facing the camera and catches the sun in a pocket mirror; the spot
// wanders round that point (within .4, only on free level ground), trembles with the hand, and every 1.6-3 s, or when a
// chaser comes within .2, darts (3 a second) to the far side. Up to two more children chase it (.85 a second) and stamp
// (.35 s) when within .1; a stamp on the spot counts as a catch, and it slips away at once. The first stamp seen near the
// camera goes into the chronicle (zay1) and is told. Kept per frame of dt, as the prototype does; ZayView draws the spot
// (a soft warm glow on the grass) and the mirror in the holder's hand.
// Step U133: «Вышибалы» (vybOk, vybRoom, vybAxis, kidVyb, vybCalc, vybPose, updateDodge239; the prototype's v239): up to two
// games of one to three children on lawn cells with room along an axis (of four, free level land -1.1..1.1 along it and
// .32 across near the middle; the one most side-on to the camera with the fewest houses and trees toward it). One child
// bounces the ball facing the camera (.7 s); two throw it between the ends (1.6 s a throw); three play 10 s rounds: the
// dodger in the middle, the throwers at the ends; four throws 2 s apart, the first three dodged (a step aside, a jump or a
// duck, by a hash of the throw), the fourth hits him and the ball rolls away; then they change places for the next round.
// No draws. NetView draws the ball (red with a white band, at the children's size).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_ZAY = 1030;                  // h.pk 'zay': «Солнечный зайчик» (step U132)
        public const string ZAY_CHRON = "zay1";          // «Дети впервые ловили солнечного зайчика»
        public const string ZAY_TOAST = "Дети ловят солнечного зайчика";

        public Func<double, bool> Murk;                  // (weather.cur rain, storm or fog) && weather.k > over

        // ZAY: the sunbeam on its cell: the way to the camera when it began, the point it wanders round (Ox, Oz), where it is
        // and where it goes (X, Z, Tx, Tz), how fast (Sp), the time to the next dart (Dt), held (On), darts, stamps, catches,
        // told; and as updateZay242 last placed them (Drawn): the spot (Jx, Jy, Jz; turned Ry, its flicker Fl) and the mirror
        // (Mx, My, Mz; turned Mrx, Mry, Mrz as YXZ; its size Ms), all without the cell's warp
        public sealed class ZayGame
        {
            public double Ux, Uz, Ox, Oz, X, Z, Tx, Tz, Sp = .5, Dt = 2;
            public bool On, Said, Drawn;
            public int Darts, Stomps, Catches;
            public double Jx, Jy, Jz, Ry, Fl, Mx, My, Mz, Mrx, Mry, Mrz, Ms;
        }

        public readonly Dictionary<int, ZayGame> ZAY = new Dictionary<int, ZayGame>();
        public int ZayN;                                 // zayN: darts all told
        public bool PlayZay;                             // «Солнечный зайчик» is on (the view's children)

        // zayOk(): play weather, daytime, no rain, storm or fog
        public bool ZayOk() => HoopOk() && EveNow() < .45 && !(Murk != null && Murk(.1));

        // zayFree(c, x, z): the point is on the cell itself, or on level free ground beside it (the prototype's seasonal piece
        // by the hall, decC, is not in the port)
        public bool ZayFree(int c, double x, double z)
        {
            int q = CellAt(x, z);
            if (q < 0) return false;
            if (q == c) return true;
            return Hgt(q) == Hgt(c) && land.Obj[q] == 0 && land.Bld[q] == 0 && land.Rock[q] == 0 && !sites.WaterAt(q) && land.StairCell[q] == 0
                && land.BridgeAt[q] == 0 && !lands.Hidden(q) && !folk.IsShore(q);
        }

        // zayRoom(c): free ground all round the point the spot wanders round, and where the holder stands
        public bool ZayRoom(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W; double ox = i + .5 + ux * .12, oz = j + .5 + uz * .12;
            for (double a = 0; a < 6.28; a += .785) if (!ZayFree(c, ox + Math.Cos(a) * .45, oz + Math.Sin(a) * .45)) return false;
            return ZayFree(c, i + .5 - ux * .45, j + .5 - uz * .45);
        }

        // kidZay(h): join the sunbeam with one or two on it, else start the one on a lawn cell with room
        public bool Zay(Kid h)
        {
            if (!ZayOk()) return false;
            bool Join(int x)
            {
                if (!ZAY.ContainsKey(x)) return false;
                int n = At(x, h);
                return n >= 1 && n <= 2 && List.Exists(o => o != h && o.Pk == PK_ZAY && o.Play == x);
            }
            NbU(out double ux, out double uz);
            if (!Go(h, Join, "play", 16) && (ZAY.Count >= 1 || !Go(h, x => !ZAY.ContainsKey(x) && HpCell(x, h) && ZayRoom(x, ux, uz), "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_ZAY; h.Zh = -9;
            if (!ZAY.ContainsKey(c))
            {
                int i = c % land.W, j = c / land.W; double ox = i + .5 + ux * .12, oz = j + .5 + uz * .12;
                ZAY[c] = new ZayGame { Ux = ux, Uz = uz, Ox = ox, Oz = oz, X = ox, Z = oz, Tx = ox, Tz = oz };
            }
            return true;
        }

        // zayPick(c, S, far): a new place for the spot round its point (on the far side from a chaser when far is given), on
        // free ground, else the point itself
        void ZayPick(int c, ZayGame S, double? far)
        {
            for (int k = 0; k < 12; k++)
            {
                double a = Mr() * 6.283, r = .12 + Mr() * .28;
                if (far != null) { a = far.Value + (Mr() - .5) * 1.4; r = .3 + Mr() * .12; }
                double x = S.Ox + Math.Cos(a) * r, z = S.Oz + Math.Sin(a) * r;
                if (ZayFree(c, x, z)) { S.Tx = x; S.Tz = z; return; }
            }
            S.Tx = S.Ox; S.Tz = S.Oz;
        }

        // the holder: the first child (by the lowest slot) at play there with a home
        Kid ZayHold(int c)
        {
            Kid hold = null;
            foreach (var o in List)
                if (o.Pk == PK_ZAY && o.St == "play" && o.Play == c && o.B != null && o.Ok && (hold == null || o.Slot < hold.Slot)) hold = o;
            return hold;
        }

        // zayPose: the holder stands behind the cell facing the camera, turned a little toward the spot; the others run at the
        // spot (not into the holder, only on free ground) and stamp on it
        void ZayPose(Kid h, double t, double dt, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            if (!ZAY.TryGetValue(c, out var S)) { h.X = cx; h.Z = cz; return; }
            var hold = ZayHold(c);
            if (h == hold)
            {
                h.X = cx - S.Ux * .38; h.Z = cz - S.Uz * .38; h.Rot = Math.Atan2(S.X - h.X, S.Z - h.Z) * .4 + Math.Atan2(S.Ux, S.Uz) * .6; h.Tilt = .06; S.On = true;
                return;
            }
            if (double.IsNaN(h.Zx) || h.Zc != c) { h.Zx = h.X; h.Zz = h.Z; h.Zc = c; }
            double dx = S.X - h.Zx, dz = S.Z - h.Zz, d = Math.Sqrt(dx * dx + dz * dz); if (d == 0) d = 1;
            double sp = Math.Min(d, (d > .1 ? .85 : .2) * dt), nx = h.Zx + dx / d * sp, nz = h.Zz + dz / d * sp;
            if (hold != null && Math.Sqrt((nx - hold.X) * (nx - hold.X) + (nz - hold.Z) * (nz - hold.Z)) < .16) { nx = h.Zx; nz = h.Zz; }
            if (ZayFree(c, nx, nz)) { h.Zx = nx; h.Zz = nz; }
            h.X = h.Zx; h.Z = h.Zz; h.Rot = Math.Atan2(dx, dz);
            double u = t - (h.Zh != 0 ? h.Zh : -9);
            if (S.On && d < .1 && u > .6)
            {
                h.Zh = t; S.Stomps++;
                bool hit = Math.Sqrt((S.X - h.X) * (S.X - h.X) + (S.Z - h.Z) * (S.Z - h.Z)) < .06;
                if (hit) S.Catches++;
                ZayPick(c, S, Math.Atan2(S.Z - h.Z, S.X - h.X)); S.Sp = 3; S.Dt = 1.6 + Mr() * 1.4; S.Darts++;
                bool near = NearCam != null && NearCam(c);
                if (near && CamDist() < 38) this.Beep(hit ? 1500 : 1150 + Mr() * 250, .09, .004, "sine", hit ? 2100 : 1500, .04);   // a stamp
                if (!S.Said && near) { S.Said = true; if (folk.ChronOnce(ZAY_CHRON)) Toast?.Invoke(ZAY_TOAST, 3.2f); }
            }
            double v = t - (h.Zh != 0 ? h.Zh : -9);
            hop = v < .35 ? 4 * (v / .35) * (1 - v / .35) * .1 : d > .1 ? Math.Abs(Math.Sin(t * 12 + h.Ph)) * .035 : 0;
            h.Tilt = v < .35 ? -.12 : d > .1 ? .12 : 0;
        }

        // updateZay242(dt, t): a sunbeam no one plays or goes to is dropped; with no holder it rests; else it darts when its
        // time is up or (now and then) when a chaser is close, and moves toward where it goes, then wanders on; the spot and
        // the mirror placed for ZayView
        public void UpdateZay(double dt, double t)
        {
            List<int> gone = null;
            foreach (var kv in ZAY)
            {
                int c = kv.Key; var S = kv.Value; S.Drawn = false;
                if (!List.Exists(o => o.Pk == PK_ZAY && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play"))) { (gone ??= new List<int>()).Add(c); continue; }
                var hold = ZayHold(c);
                if (hold == null) { S.On = false; continue; }
                S.On = true; S.Dt -= dt;
                Kid near = null; double nd = 9;
                foreach (var o in List)
                {
                    if (o == hold || o.Pk != PK_ZAY || o.Play != c || o.St != "play" || double.IsNaN(o.Zx)) continue;
                    double d = Math.Sqrt((o.Zx - S.X) * (o.Zx - S.X) + (o.Zz - S.Z) * (o.Zz - S.Z));
                    if (d < nd) { nd = d; near = o; }
                }
                if (S.Dt <= 0 || near != null && nd < .2 && S.Sp < 1 && Mr() < dt * 3)
                {
                    ZayPick(c, S, near != null ? Math.Atan2(S.Z - near.Zz, S.X - near.Zx) : (double?)null);
                    S.Sp = near != null ? 3 : 1.6; S.Dt = 1.6 + Mr() * 1.4; S.Darts++; ZayN++;
                }
                double dx = S.Tx - S.X, dz = S.Tz - S.Z, dd = Math.Sqrt(dx * dx + dz * dz);
                if (dd < .03) { if (S.Sp > 1) S.Sp = .5; else if (Mr() < dt * 1.5) ZayPick(c, S, null); }
                else { double st = Math.Min(dd, S.Sp * dt); S.X += dx / dd * st; S.Z += dz / dd * st; }
                S.Jx = S.X + .012 * Math.Sin(t * 7.3 + c); S.Jz = S.Z + .012 * Math.Sin(t * 6.1 + c * .7); S.Jy = land.StandY(S.Jx, S.Jz) + .012;
                S.Ry = Math.Atan2(S.X - hold.X, S.Z - hold.Z); S.Fl = .9 + .1 * Math.Sin(t * 23 + c);
                double g = hold.Grow, rx = Math.Cos(hold.Rot), rz = -Math.Sin(hold.Rot), fx = Math.Sin(hold.Rot), fz = Math.Cos(hold.Rot);
                S.Mx = hold.X + rx * .05 * g + fx * .05 * g; S.Mz = hold.Z + rz * .05 * g + fz * .05 * g; S.My = land.StandY(hold.X, hold.Z) + .15 * g;
                S.Mrx = -.7 + .15 * Math.Sin(t * 3.1 + c); S.Mry = hold.Rot; S.Mrz = .2 * Math.Sin(t * 2.3); S.Ms = Math.Max(.6, g); S.Drawn = true;
            }
            if (gone != null) foreach (var c in gone) ZAY.Remove(c);
        }

        public const int PK_VYB = 1031;                  // h.pk 'vyb': «Вышибалы» (step U133)
        public const string VYB_CHRON = "dodge1";        // «Дети впервые играли в вышибалы»
        public const string VYB_TOAST = "Дети играют в вышибалы";
        public const int VYB_N = 2;                      // games at most

        public Func<double> CamPX = () => 0, CamPZ = () => 0;   // camera.position.x, .z: a lone child bounces the ball facing it

        // VYB: the game on its cell: its axis (A), when the present line-up began (T0) and how many play (M, up to three), the
        // last throw, catch and hit counted (Ek, Ck, Hk); worked out once a frame (Ct): each child's place (K), the ball (x, y
        // above the ground, z; null none) and the smallest child's size (Gr) the ball is drawn at
        public sealed class VybGame
        {
            public double A, T0, Ct = -1, Gr = 1;
            public int M;
            public long Ek = -1, Ck = -1, Hk = -1;
            public double[] Ball;
            public readonly Dictionary<Kid, BallPose> K = new Dictionary<Kid, BallPose>();
        }

        public readonly Dictionary<int, VybGame> VYB = new Dictionary<int, VybGame>();
        public int VybN, VybHits;                        // vybN: throws; vybHits: hits
        public int VybJL = 10;                           // vybJL: how far a child goes to join
        public bool PlayVyb;                             // «Вышибалы» is on (the view's children)

        public bool VybOk() => HoopOk();

        // vybRoom(c, a): free level land along the axis a and a little across it near the middle
        public bool VybRoom(int c, double a)
        {
            int i = c % land.W, j = c / land.W; double cx = i + .5, cz = j + .5, sa = Math.Sin(a), ca = Math.Cos(a); int hc = Hgt(c);
            bool Bad(int q) => q < 0 || Hgt(q) != hc || land.Obj[q] != 0 || land.Bld[q] != 0 || sites.WaterAt(q) || land.Rock[q] != 0 || land.StairCell[q] != 0
                || land.BridgeAt[q] != 0 || lands.Hidden(q) || folk.IsShore(q);
            for (double s = -1.1; s <= 1.11; s += .15)
            {
                if (Bad(CellAt(cx + sa * s, cz + ca * s))) return false;
                if (Math.Abs(s) < .46) foreach (var o in new[] { -.32, .32 }) if (Bad(CellAt(cx + sa * s + ca * o, cz + ca * s - sa * o))) return false;
            }
            return true;
        }

        // vybAxis(c): of four axes with room, the most side-on to the camera, +1 for each house and +.4 for each tree toward it
        public double? VybAxis(int c)
        {
            NbU(out double ux, out double uz);
            int i = c % land.W, j = c / land.W; double? best = null; double bk = 99;
            for (int k = 0; k < 4; k++)
            {
                double a = k * Math.PI / 4, sa = Math.Sin(a), ca = Math.Cos(a), sc = Math.Abs(sa * ux + ca * uz);
                for (double s = -1; s <= 1.01; s += .5)
                    for (double st = .6; st <= 3.2; st += .65)
                    {
                        int q = CellAt(i + .5 + sa * s + ux * st, j + .5 + ca * s + uz * st);
                        if (q >= 0 && land.Bld[q] != 0) sc += 1; else if (q >= 0 && land.Obj[q] == Flora.T_TREE) sc += .4;
                    }
                if (sc < bk - .01 && VybRoom(c, a)) { best = a; bk = sc; }
            }
            return best;
        }

        // kidVyb(h): six children at the games at most; join a game with one or two on it, else start one (two at most)
        public bool Vyb(Kid h)
        {
            if (!VybOk()) return false;
            if (List.Count(o => o != h && o.Pk == PK_VYB && (o.St == "play" || o.St == "walk" && o.Next == "play")) >= VYB_N * 3) return false;
            bool Join(int x)
            {
                if (!VYB.ContainsKey(x)) return false;
                int n = At(x, h);
                return n >= 1 && n <= 2 && List.Exists(o => o != h && o.Pk == PK_VYB && o.Play == x);
            }
            if (!Go(h, Join, "play", VybJL) && (VYB.Count >= VYB_N || !Go(h, x => !VYB.ContainsKey(x) && HpCell(x, h) && VybAxis(x) != null, "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_VYB;
            if (!VYB.ContainsKey(c)) VYB[c] = new VybGame { A = VybAxis(c) ?? 0, T0 = Now };
            return true;
        }

        // vybCalc(c, t): the game worked out once a frame
        public VybGame VybCalc(int c, double t)
        {
            if (!VYB.TryGetValue(c, out var S)) return null;
            if (S.Ct == t) return S;
            int i = c % land.W, j = c / land.W; double cx = i + .5, cz = j + .5;
            S.K.Clear(); S.Ball = null;
            var P = List.Where(o => o.Pk == PK_VYB && o.St == "play" && o.Play == c).OrderBy(o => o.Slot).ToList();
            int m = Math.Min(3, P.Count); double sa = Math.Sin(S.A), ca = Math.Cos(S.A);
            double[] Pt(double s, double o) => new[] { cx + sa * s + ca * o, cz + ca * s - sa * o };
            double[] E0 = Pt(-.9, 0), E1 = Pt(.9, 0), M = Pt(0, 0); double fwd = S.A, back = S.A + Math.PI;
            double[] Hand(double[] p, double r) => new[] { p[0] + Math.Cos(r) * .045, .1, p[1] - Math.Sin(r) * .045 };   // x, y, z
            double[] Lp(double[] p, double[] q, double k) => new[] { p[0] + (q[0] - p[0]) * k, p[1] + (q[1] - p[1]) * k };
            double Dir(double[] p, double[] q) => Math.Atan2(q[0] - p[0], q[1] - p[1]);
            double[] Arc(double[] p, double[] q, double k, double h0, double h1, double ap) => new[] { p[0] + (q[0] - p[0]) * k, h0 + (h1 - h0) * k + 4 * k * (1 - k) * ap, p[2] + (q[2] - p[2]) * k };
            double[] Up(double[] hd) => new[] { hd[0], hd[1] + .02, hd[2] };
            BallPose B(double[] p, double rot, double tilt, double hop) => new BallPose { X = p[0], Z = p[1], Rot = rot, Tilt = tilt, Hop = hop };
            if (m != S.M) { S.M = m; S.T0 = t; S.Ek = S.Ck = S.Hk = -1; }
            double u = t - S.T0;
            if (m == 1)
            {
                var h = P[0]; double cr = Math.Atan2(CamPX() - M[0], CamPZ() - M[1]), q = u % .7; var hd = Hand(M, cr); double fx = Math.Sin(cr) * .07, fz = Math.Cos(cr) * .07;
                S.K[h] = B(M, cr, .25, 0); S.Ball = new[] { hd[0] + fx, .04 + .08 * Math.Abs(Math.Cos(Math.PI * q / .7)), hd[2] + fz };
                long n = (long)Math.Floor(u / .7); if (n != S.Ek) { S.Ek = n; if (Loud(c)) this.Beep(240, .03, .003, "triangle", 180); }   // a bounce
            }
            else if (m == 2)
            {
                double T = 1.6; long n = (long)Math.Floor(u / T); double q = u - n * T; var A = P[0]; var Bk = P[1];
                bool odd = n % 2 != 0; var fr0 = odd ? E1 : E0; var to = odd ? E0 : E1; var th = odd ? Bk : A;
                S.K[A] = B(E0, fwd, th == A && q < .3 ? -.15 * TerraMath.SStep(0, .3, q) : 0, 0); S.K[Bk] = B(E1, back, th == Bk && q < .3 ? -.15 * TerraMath.SStep(0, .3, q) : 0, 0);
                var hf = Hand(fr0, Dir(fr0, to)); var ht = Hand(to, Dir(to, fr0));
                S.Ball = q < .3 ? Up(hf) : q < 1.2 ? Arc(hf, ht, (q - .3) / .9, hf[1] + .02, ht[1] + .02, .18) : Up(ht);
                if (q >= .3 && n != S.Ek) { S.Ek = n; VybN++; if (Loud(c)) this.Beep(500, .04, .003, "triangle", 700); }
                if (q >= 1.2 && n != S.Ck) { S.Ck = n; if (Loud(c)) this.Beep(300, .04, .004, "triangle", 220); }
            }
            else if (m == 3)
            {
                double T = 10; long n = (long)Math.Floor(u / T); double q = u - n * T; var D = P[(int)(n % 3)]; var A = P[(int)((n + 1) % 3)]; var Bk = P[(int)((n + 2) % 3)];
                double Hs(double a, double b) => TerraMath.Hash(i * 3 + n * 7 + a, j * 5 + n * 3 + b);
                var rest = Pt(.08 + (Hs(1, 2) - .5) * .2, (Hs(3, 4) < .5 ? 1 : -1) * .25); long kq = (long)Math.Floor(q / 2); double qq = q - kq * 2;
                var ds = new BallPose { X = M[0], Z = M[1], Rot = Dir(M, E0), Tilt = 0, Hop = 0 };
                if (q < 8)
                {
                    bool odd = kq % 2 != 0; var th = odd ? Bk : A; var fr0 = odd ? E1 : E0; var to = odd ? E0 : E1; var hf = Hand(fr0, Dir(fr0, to)); var ht = Hand(to, Dir(to, fr0)); bool hit = kq == 3;
                    S.K[A] = B(E0, fwd, th == A && qq < .4 ? -.2 * TerraMath.SStep(0, .4, qq) : th == A && qq < .6 ? .15 : 0, 0);
                    S.K[Bk] = B(E1, back, th == Bk && qq < .4 ? -.2 * TerraMath.SStep(0, .4, qq) : th == Bk && qq < .6 ? .15 : 0, 0);
                    ds.Rot = Dir(M, fr0); int ty = (int)Math.Floor(Hs(5 + kq, 6) * 3);
                    if (!hit)
                    {
                        if (qq >= .5 && qq < 1.15)
                        {
                            double k = Math.Sin(Math.PI * (qq - .5) / .65);
                            if (ty == 0) { double side = Hs(7 + kq, 8) < .5 ? 1 : -1; var p = Pt(0, side * .28 * k); ds.X = p[0]; ds.Z = p[1]; ds.Hop = k * .05; }
                            else if (ty == 1) ds.Hop = k * .12; else ds.Tilt = .55 * k;
                        }
                        S.Ball = qq < .4 ? Up(hf) : qq < 1.2 ? Arc(hf, ht, (qq - .4) / .8, hf[1] + .02, ht[1] + .02, ty == 1 ? .02 : ty == 2 ? -.02 : .06) : Up(ht);
                    }
                    else
                    {
                        var hm = new[] { M[0], .13, M[1] };
                        if (qq < .4) S.Ball = Up(hf);
                        else if (qq < .8) S.Ball = Arc(hf, hm, (qq - .4) / .4 * .98, hf[1] + .02, .13, .03);
                        else if (qq < 1.1) { double k = (qq - .8) / .3; S.Ball = new[] { M[0] + (rest[0] - M[0]) * k * .4, .13 * (1 - k) + .04 * k + .06 * Math.Sin(Math.PI * k), M[1] + (rest[1] - M[1]) * k * .4 }; }
                        else { double k = TerraMath.SStep(1.1, 1.7, qq); var p = Lp(Lp(M, rest, .4), rest, k); S.Ball = new[] { p[0], .04, p[1] }; }
                        if (qq >= .8 && qq < 1.4) { double k = Math.Sin(Math.PI * (qq - .8) / .6); ds.Tilt = -.3 * k; ds.Rot += .5 * k; ds.Hop = k * .03; }
                        if (qq >= .8 && n != S.Hk) { S.Hk = n; VybHits++; if (Loud(c)) { this.Beep(180, .06, .008, "triangle", 120); this.Beep(1300, .12, .004, "sine", 1700, .06); } }
                    }
                    if (qq >= .4 && n * 4 + kq != S.Ek)
                    {
                        S.Ek = n * 4 + kq; VybN++; if (Loud(c)) this.Beep(520, .04, .003, "triangle", 760);
                        if (VybN >= 2 && NearCam != null && NearCam(c) && folk.ChronOnce(VYB_CHRON)) Toast?.Invoke(VYB_TOAST, 3f);
                    }
                    S.K[D] = ds;
                }
                else
                {
                    double k = TerraMath.SStep(8, 10, q), w = q - 8; var NM = Pt(0, 0); double bob = Math.Abs(Math.Sin(w * Math.PI * 3)) * .03 * (k < .95 ? 1 : 0);
                    S.K[A] = B(Lp(E0, NM, k), k < .9 ? Dir(E0, NM) : Dir(NM, E0), 0, bob);
                    S.K[D] = B(Lp(M, E1, k), k < .9 ? Dir(M, E1) : back, 0, bob);
                    double[] pb; double rb, tb = 0;
                    if (w < .9) { pb = Lp(E1, rest, TerraMath.SStep(0, .9, w)); rb = Dir(E1, rest); S.Ball = new[] { rest[0], .04, rest[1] }; }
                    else if (w < 1.15) { pb = rest; rb = Dir(rest, E0); tb = .5 * Math.Sin(Math.PI * (w - .9) / .25); S.Ball = new[] { rest[0], .04 + .06 * TerraMath.SStep(.9, 1.15, w), rest[1] }; }
                    else { pb = Lp(rest, E0, TerraMath.SStep(1.15, 2, w)); rb = w < 1.9 ? Dir(rest, E0) : fwd; S.Ball = Up(Hand(pb, rb)); }
                    S.K[Bk] = B(pb, rb, tb, 0);
                }
            }
            foreach (var h in P) if (!S.K.ContainsKey(h)) S.K[h] = new BallPose { X = cx + (h.Slot % 2 != 0 ? .3 : -.3), Z = cz + .35, Rot = 0, Tilt = 0, Hop = Math.Abs(Math.Sin(t * 6 + h.Ph)) * .03 };
            S.Gr = 1; if (P.Count > 0) { S.Gr = P[0].Grow; foreach (var h in P) S.Gr = Math.Min(S.Gr, h.Grow); }
            S.Ct = t;
            return S;
        }

        // vybPose: where the game puts the child; one it leaves out stands in the middle
        void VybPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN; hop = 0;
            var S = VybCalc(c, t);
            if (S == null || !S.K.TryGetValue(h, out var q)) { h.X = cx; h.Z = cz; return; }
            h.X = q.X; h.Z = q.Z; h.Rot = q.Rot; h.Tilt = q.Tilt; hop = q.Hop;
        }

        // updateDodge239's first half: a game no one plays or goes to is dropped (NetView draws the balls of the first two)
        public void DropVyb()
        {
            List<int> gone = null;
            foreach (var c in VYB.Keys)
                if (!List.Exists(o => o.Pk == PK_VYB && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play"))) (gone ??= new List<int>()).Add(c);
            if (gone != null) foreach (var c in gone) VYB.Remove(c);
        }
    }
}
