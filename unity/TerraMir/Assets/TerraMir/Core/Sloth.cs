// A sloth in a Far land tree (step U286), the prototype's updateSlv407 (SLV, slvCam, slvBlock, slvTrunk, slvKind, slvSite, slvDown,
// slvPose): while the Far land is open, the camera under 30 and no storm over .3, the tree within 14 of the view and still standing;
// it fades in and out. The tree (looked for every 3 s when there is none, or the view is 14 away or the tree is gone, and it has
// faded, hanging or the tree gone): a big broadleaf Far land tree (jungle or meadow, not birch or fir) within 9 of the view, free
// (not the toucans', capuchins' or howlers', not a blooming ipe), 3 from the toucans', capuchins' and howlers' middles; scored by
// the trees in the 2.9 toward the camera and nearness. Its own branch leaves the trunk at .32 of the tree's size, .9 rad to one side
// of the camera line, rising .1. The sloth (.7) hangs under it, drifting .42–.52 out, swaying, the head turning toward the view.
// The first trip down after 75 s, then every 150–240 s: in along the branch (8 s), turns head-up onto the trunk (2 s), climbs down
// tail first (8 s), sits at the foot 6 s, climbs up (8 s), turns (2 s) and goes out again (8 s). The chronicle and a message when
// it reaches the ground near. The toucans and capuchins keep off its tree. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sloth
    {
        public const string CHRON = "slv407";       // «На Дальней земле ленивец медленно-медленно спустился с дерева на землю, посидел у ствола и так же медленно полез обратно»
        public const string SEEN_T = "Ленивец спустился на землю";
        public static readonly string[] STATES = { "hang", "in", "turn", "down", "base", "up", "turn2", "out" };
        static readonly double[] BLOCK = { .8, 1.5, 2.2, 2.9 };
        public Func<double> Rand;                   // Math.random
        public Func<double> StormK = () => 0;       // weather.k in a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0, CamPitch = () => .7;   // cam.tx, .tz, .dist, .yaw, .pitch
        public bool ReducedMotion, Hold;            // Hold: frozen (G.slvHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // SLV
        public int Tree = -1;                       // its tree's cell, or -1
        public double K, X, Z, Gy, HB, Sc = 1, Ry, T, S = .3, S0 = .3, Next = 75, Chk, Blocked, Look, Lt, La, MinY = 9;
        public double[] U = { 0, 1 };               // the branch's way out [x, z]
        public string St = "hang", Why = "";
        public int Sites, Descents, Bases, Share;
        public bool Said;
        // drawn while Shown (YXZ): the body at BodyAt [x, y, z, turn about y, then about x, then about z, size], the head at HeadAt and
        // the branch at BranchAt [x, y, z, turn about y, then about x, size]
        public bool Shown;
        public readonly double[] BodyAt = new double[7], HeadAt = new double[6], BranchAt = new double[6];
        readonly LandShape land; readonly Lands lands; readonly Toucans tcn; readonly Capuchins kpc; readonly GoldenTrees ipe; readonly Howlers hwl;

        public Sloth(LandShape land, Lands lands, Toucans tcn, Capuchins kpc, GoldenTrees ipe, Howlers hwl, int seed = 407)
        {
            this.land = land; this.lands = lands; this.tcn = tcn; this.kpc = kpc; this.ipe = ipe; this.hwl = hwl;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public bool Ok() => lands.LandOpen(5) && CamDist() < 30 && !(StormK() > .3);   // slvOk

        public bool Holds(int c) => Tree >= 0 && c == Tree;   // c === SLV.c

        bool Standing(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c);

        // slvCam(): where the camera is, on the ground
        double[] Cam() => new[] { CamX() + Math.Sin(CamYaw()) * CamDist() * Math.Cos(CamPitch()), CamZ() + Math.Cos(CamYaw()) * CamDist() * Math.Cos(CamPitch()) };

        // trunkAt(c): the trunk's x, z and the tree's size
        double[] TrunkAt(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            return new[] { land.StandX(i, j, r1), land.StandZ(i, j, r2), (.85 + r3 * .4) * tcn.Grown(c) };
        }

        // slvBlock(x, z, ux, uz): the trees in the way
        int Block(double x, double z, double ux, double uz)
        {
            int b = 0;
            foreach (double t in BLOCK) { int c = Guide.CellAt(land, x + ux * t, z + uz * t); if (Standing(c)) b += t < 2 ? 2 : 1; }
            return b;
        }

        // slvTrunk(h): the trunk's middle at height h over the ground (it leans as the jungle trunk does) and its radius
        public double[] Trunk(double h)
        {
            int c = Tree, i = c % land.W, j = (c - i) / land.W; if (land.Boles != null && land.Boles.Middle(c, Sc, h, out double mx, out double mz)) return new[] { X + mx, Z + mz, land.Boles.Bark(c, Sc, h, U[0], U[1]) };      // step U1009
            double th = TerraMath.Hash(i + 13, j + 29) * 6.28, f = Math.Max(0, Math.Min(1, (h / (.8 * Sc) + .075) / .645)), lx = (-.03 + .065 * f) * .8 * Sc, lz = (-.045 * f) * .8 * Sc;
            return new[] { X + lx * Math.Cos(th) + lz * Math.Sin(th), Z - lx * Math.Sin(th) + lz * Math.Cos(th), (.09 - .025 * f) * .8 * Sc };
        }

        static bool Near(double[] p, int c, int w) => p != null && TerraMath.JsHypot(c % w + .5 - p[0], (c - c % w) / w + .5 - p[1]) < 3;

        // slvSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            Tree = -1;
            var cm = Cam(); int w = land.W;
            var L = tcn.Trees(CamX(), CamZ(), 9).FindAll(c =>
            {
                if (!tcn.Free(c)) return false;
                string kd = Flora.TreeZone(c, w, land.ArtRevision);
                return (kd == "jungle" || kd == "meadow") && !ipe.Group.Exists(g => g.C == c) && !hwl.T.Contains(c) && !Near(tcn.C, c, w) && !Near(kpc.C, c, w) && !Near(hwl.C, c, w);
            });
            int bc = -1; double ba = 0, bb = 0, bs = -1e9;
            foreach (int c in L)
            {
                var p = TrunkAt(c);
                double dx = cm[0] - p[0], dz = cm[1] - p[1], dl = TerraMath.JsHypot(dx, dz);
                if (dl == 0) dl = 1;
                double ux = dx / dl, uz = dz / dl; int bl = Block(p[0], p[1], ux, uz);
                for (int sg = -1; sg <= 1; sg += 2)
                {
                    double a = Math.Atan2(ux, uz) + sg * .9, b2 = Block(p[0], p[1], Math.Sin(a), Math.Cos(a)) * .5;
                    double sc = -bl * 3 - b2 - TerraMath.JsHypot(p[0] - CamX(), p[1] - CamZ()) * .3 + TerraMath.Hash(c % w + 407, (c - c % w) / w + sg) * .3;
                    if (sc > bs) { bs = sc; bc = c; ba = a; bb = bl; }
                }
            }
            if (bc < 0) { Why = "notrees"; return false; }
            var q = TrunkAt(bc);
            Tree = bc; X = q[0]; Z = q[1]; Sc = q[2]; Ry = ba; U = new[] { Math.Sin(ba), Math.Cos(ba) }; Blocked = bb; Gy = land.SampleY(q[0], q[1]); HB = Gy + .32 * q[2];
            St = "hang"; T = 0; S = .47; K = 0; Sites++;
            return true;
        }

        // slvDown(): a trip down to the ground
        public bool Down()
        {
            if (Tree < 0 || St != "hang") return false;
            St = "in"; T = 0; S0 = S; Descents++;
            return true;
        }

        static double Sm(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }

        double[] OnB(double s) => new[] { X + U[0] * s * Sc, HB + s * .1 * Sc, Z + U[1] * s * Sc };

        double[] OnT(double y) { var k = Trunk(y - Gy); return new[] { k[0] + U[0] * (k[2] + .01), y, k[1] + U[1] * (k[2] + .01) }; }

        // slvPose(t): the sloth's place [x, y, z], pitch and roll
        double[] Pose(double t)
        {
            double yTop = HB - .05 * Sc, yBot = Gy + .1;
            double[] p; double rx = -Math.PI / 2, rz = 0;
            if (St == "hang") { p = OnB(S); rx = 0; rz = Math.Sin(t * .5) * .06; }
            else if (St == "in" || St == "out")
            {
                double f = Sm(T / 8), s = St == "in" ? S0 + (.1 - S0) * f : .1 + (.47 - .1) * f;
                S = s; p = OnB(s); rx = 0; rz = Math.Sin(t * .8) * .04;
            }
            else if (St == "turn" || St == "turn2")
            {
                double f = Sm(T / 2), g = St == "turn" ? f : 1 - f;
                var a = OnB(.1); var b = OnT(yTop);
                p = new[] { a[0] + (b[0] - a[0]) * g, a[1] + (b[1] - a[1]) * g, a[2] + (b[2] - a[2]) * g }; rx = -Math.PI / 2 * g;
            }
            else if (St == "down" || St == "up")
            {
                double f = Sm(T / 8), y = St == "down" ? yTop + (yBot - yTop) * f : yBot + (yTop - yBot) * f;
                p = OnT(y); rz = Math.Sin(t * 1.6) * .05;
            }
            else p = OnT(yBot);
            return new[] { p[0], p[1], p[2], rx, rz };
        }

        static string NextOf(string st, out double dur)
        {
            switch (st)
            {
                case "in": dur = 8; return "turn";
                case "turn": dur = 2; return "down";
                case "down": dur = 8; return "base";
                case "base": dur = 6; return "up";
                case "up": dur = 8; return "turn2";
                case "turn2": dur = 2; return "out";
                case "out": dur = 8; return "hang";
            }
            dur = 0; return null;
        }

        // updateSlv407(dt, t)
        public void Update(double dt, double t)
        {
            double d = Hold ? 0 : Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = Tree < 0 || TerraMath.JsHypot(CamX() - X, CamZ() - Z) > 14, gone = Tree >= 0 && !Standing(Tree);
                    if ((far || gone) && K < .01 && (St == "hang" || gone)) Site();
                }
            }
            bool ok = Tree >= 0 && Standing(Tree), show = Ok() && ok && TerraMath.JsHypot(CamX() - X, CamZ() - Z) < 14;
            K = Tree < 0 ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; return; }
            if (Tree >= 0 && (tcn.Holds(Tree) || kpc.Holds(Tree))) Share++;
            T += d;
            string st = St, nx = NextOf(st, out double dur);
            if (st == "hang")
            {
                if ((Next -= d) <= 0 && K > .5) { Down(); Next = 150 + Rand() * 90; }
                else S = .47 + .05 * Math.Sin(t * .1);
            }
            else if (nx != null && T >= dur)
            {
                St = nx; T = 0;
                if (nx == "base")
                {
                    Bases++;
                    if (CamDist() < 26 && TerraMath.JsHypot(CamX() - X, CamZ() - Z) < 12 && !Said)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
            }
            double m = ReducedMotion ? 0 : 1, kk = K, sz = .7 * kk;
            var P = Pose(t * m);
            double wx = TerraMath.Wdx(P[0], P[2]), wz = TerraMath.Wdz(P[0], P[2]);
            double bx = P[0] + wx, by = P[1], bz = P[2] + wz, rx = P[3], rz = P[4] * m;
            BodyAt[0] = bx; BodyAt[1] = by; BodyAt[2] = bz; BodyAt[3] = Ry; BodyAt[4] = rx; BodyAt[5] = rz; BodyAt[6] = sz;
            // slvW: (0, -.07, .15) on the body (turned about z, then x, then y, as three.js's YXZ)
            double vx = 0, vy = -.07 * sz, vz = .15 * sz;
            double x1 = vx * Math.Cos(rz) - vy * Math.Sin(rz), y1 = vx * Math.Sin(rz) + vy * Math.Cos(rz), z1 = vz;
            double y2 = y1 * Math.Cos(rx) - z1 * Math.Sin(rx), z2 = y1 * Math.Sin(rx) + z1 * Math.Cos(rx);
            double hx = bx + x1 * Math.Cos(Ry) + z2 * Math.Sin(Ry), hy = by + y2, hz = bz - x1 * Math.Sin(Ry) + z2 * Math.Cos(Ry);
            MinY = Math.Min(MinY, P[1] - Gy);
            if ((Look -= d) <= 0) { Look = 3 + Rand() * 4; Lt = (Rand() - .5) * 1.6; }
            La += (Lt - La) * Math.Min(1, d * .6);
            var cm = Cam();
            double toC = Math.Atan2(cm[0] - P[0], cm[1] - P[2]), dy = toC - Ry;
            dy = Math.Atan2(Math.Sin(dy), Math.Cos(dy));
            HeadAt[0] = hx; HeadAt[1] = hy; HeadAt[2] = hz; HeadAt[3] = Ry + dy * .6 + La * .5; HeadAt[4] = .15; HeadAt[5] = sz;
            var tb = Trunk(HB - Gy);
            BranchAt[0] = tb[0] + TerraMath.Wdx(tb[0], tb[1]); BranchAt[1] = HB; BranchAt[2] = tb[1] + TerraMath.Wdz(tb[0], tb[1]); BranchAt[3] = Ry; BranchAt[4] = Math.PI / 2 - .1; BranchAt[5] = Sc * kk;
            Shown = true;
        }
    }
}
