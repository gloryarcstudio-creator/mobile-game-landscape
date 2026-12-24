// A baboon troop at a boulder on the warm land's meadow (step U324), the prototype's updateBbn447 (BBN, bbnFar, bbnSite, bbnOk,
// bbnYawn, bbnJFly, bbnPose): every 8 s while the youngster sits the place is checked: the open flat cell of the warm land (as the
// meerkats' srkGood) with the most such points in its 5×5 (7 or more) whose ring of 12 points .5 out is all open, 3 from the
// zebras', elephants', giraffes', meerkats', rhino's, warthogs', dung pat's, lioness's, weavers', impalas', hornbill's, secretary
// bird's and bee-eaters' spots, 2.5 from the warm spring, 6 from the smoking hill and 5 from the lake. A boulder (.75 size, top
// .225); six baboons: 0 the male sits on the rock, looks round and every 12–20 s (or Yawn()) yawns showing his fangs; 1 and 2 sit by
// the rock, one grooming the other, swapping every 20 s; 3 the mother walks an arc of the .5 ring at .1 a second, turning 2 s at
// each end, with 5 her baby on her back; 4 the youngster runs to points .6–1 out at .5 a second, climbs onto the rock, sits, jumps
// down. Shown while land 7 is open, the view under 30 and the rock within 14 of it; it fades in and out. The chronicle and a
// message on the first yawn seen near. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class Baboons
    {
        public const string CHRON = "bbn447";       // «На Тёплой земле у валуна живёт стая павианов: вожак зевает, показывая клыки»
        public const string SEEN_T = "Павиан зевнул";
        public const double SIZE = 1, TOP = .225;   // BBN_S, BBN.top
        public const int N = 6, PH3 = 100;          // baboons; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.bbnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Sit, Run, Jump }
        // BBN.J: the youngster
        public sealed class Young { public double X, Z, Y, H, T = 2, U, Dur = 1, Ph; public double[] F, To; public int Climbs, Runs; public Doing St, Next; }

        // BBN
        public double K, Chk, X, Z, Y, Ry, Tt, Yawning, Yt = 8, Ma, Md = 1, Mw, Mh, Mt = 2, Gt = 20;
        public int Sites, Yawns, Groom, Swaps, Laps;
        public bool Init, Said;
        public readonly Young J = new Young();
        // drawn while Shown: the boulder at RockAt [x, y, z, turn about y, size]; each baboon q at At[q] [x, y, z, turn about y, size],
        // its body moved (-.1, .16, 0), turned Pitch[q] about z and moved back (.1, -.16, 0); its head moved (.13, .26, 0) on from the
        // body, turned HeadY[q] about y then HeadZ[q] about z; its tail moved (-.13, .22, 0) on from the body and turned TailZ[q] about
        // z; four limbs (front right, front left, hind right, hind left) turned LimbZ[q][l] about z: sitting, the front ones moved
        // (.1, .2, ±.05) on from the body and the hind ones (-.06, .14, ±.06) on from the baboon; walking, all moved (±.1, .2, ±.055) on
        // from the body. While MouthShown the male's open mouth on his head
        public bool Shown, MouthShown;
        public readonly bool[] Sitting = new bool[N];
        public readonly double[] RockAt = new double[5], Pitch = new double[N], HeadY = new double[N], HeadZ = new double[N], TailZ = new double[N];
        public readonly double[][] At = new double[N][], LimbZ = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Meerkats srk; readonly BeeEaters shk;

        public Baboons(LandShape land, Lands lands, Meerkats srk, BeeEaters shk, int seed = 447)
        {
            this.land = land; this.lands = lands; this.srk = srk; this.shk = shk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < N; q++) { At[q] = new double[5]; LimbZ[q] = new double[4]; }
        }

        // bbnFar(x, z): the bee-eaters' shkFar and 3 from their tree
        public bool Far(double x, double z) => shk.Far(x, z) && !(shk.Init && TerraMath.JsHypot(x - shk.X, z - shk.Z) < 3);

        // impOpen(x, z): open points in the 5×5 round it
        int Open(double x, double z)
        {
            int n = 0;
            for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++) if (srk.Good(x + a, z + b)) n++;
            return n;
        }

        // bbnSite()
        public bool Site()
        {
            Sites++;
            double[] best = null; double bs = 0;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z) || !Far(x, z)) continue;
                    bool ok = true;
                    for (int q = 0; q < 12 && ok; q++) { double a = q * .5236; if (!srk.Good(x + Math.Cos(a) * .5, z + Math.Sin(a) * .5)) ok = false; }
                    if (!ok) continue;
                    double n = Open(x, z) + .01 * TerraMath.Hash(i * 1.3, j * 3.1);
                    if (n >= 7 && n > bs) { bs = n; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return false; }
            X = best[0]; Z = best[1]; Y = land.Underfoot(best[0], best[1]); Ry = TerraMath.Hash(best[0], best[1]) * 6.283; Ma = 0; Md = 1; Mw = 0;
            J.St = Doing.Sit; J.T = 2; J.X = X + .5; J.Z = Z; J.Y = 0; Init = true;
            return true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // bbnOk

        // bbnYawn(): the male yawns; false when there are no baboons or he is yawning already
        public bool Yawn()
        {
            if (!Init || Yawning > 0) return false;
            Yawning = 1.4; Yawns++;
            if (!Said && K > .5 && CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            return true;
        }

        // bbnJFly(J, to, st)
        void Jump(double[] to, Doing st)
        {
            J.F = new[] { J.X, J.Y, J.Z }; J.To = to; J.U = 0; J.Dur = Math.Max(.35, TerraMath.JsHypot(to[0] - J.X, to[2] - J.Z) / 1.2); J.St = Doing.Jump; J.Next = st;
        }

        // bbnPose(q, x, y, z, h, sc, pose, ph, hy, hp, arm, K)
        void Pose(int q, double x, double y, double z, double h, double sc, bool sit, double ph, double hy, double hp, double arm, double kk)
        {
            double S = sc * kk, pit = sit ? 1.0 : 0;
            var o = At[q]; o[0] = x; o[1] = y - (sit ? .12 * S : 0); o[2] = z; o[3] = -h; o[4] = S;
            Sitting[q] = sit; Pitch[q] = pit; HeadY[q] = hy; HeadZ[q] = -pit + hp; TailZ[q] = sit ? -1.1 : 0;
            double sw = sit ? 0 : Math.Sin(ph) * .45;
            for (int l = 0; l < 4; l++)
            {
                bool front = l < 2; int sg = l % 2 == 1 ? -1 : 1;
                LimbZ[q][l] = sit ? (front ? -pit - .15 + (arm != 0 && sg > 0 ? arm : 0) : 1.35) : (front ? 1 : -1) * sg * sw;
            }
        }

        void Blank() { Shown = MouthShown = false; }

        // updateBbn447(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || (J.St == Doing.Sit && !srk.Good(X, Z))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double kk = K, cx = X, cz = Z, gy = Y, top = gy + TOP;
            if (!Hold)
            {
                double dd = d; Tt += dd; Yawning = Math.Max(0, Yawning - dd);
                if ((Yt -= dd) <= 0) { Yt = 12 + Rand() * 8; Yawn(); }
                if ((Mt -= dd) <= 0) { Mt = 1.5 + Rand() * 2.5; Mh = (Rand() - .5) * 2; }
                if ((Gt -= dd) <= 0) { Gt = 20; Groom = 1 - Groom; Swaps++; }
                if (Mw > 0) Mw = Math.Max(0, Mw - dd);
                else
                {
                    Ma += Md * dd * .1 / .5; double A = 6.283 - 2.2;
                    if (Ma >= A || Ma <= 0) { Ma = Math.Max(0, Math.Min(A, Ma)); Md = -Md; Mw = 2; Laps++; }
                }
                J.Ph += dd * 10;
                if (J.St == Doing.Sit)
                {
                    if ((J.T -= dd) <= 0)
                    {
                        if (J.Y > .1) { double a = Rand() * 6.283; Jump(new[] { cx + Math.Cos(a) * .42, 0, cz + Math.Sin(a) * .42 }, Doing.Sit); J.T = 2; }
                        else if (Rand() < .5) { double a = Rand() * 6.283; Jump(new[] { cx + Math.Cos(a) * .2, TOP - .04, cz + Math.Sin(a) * .2 }, Doing.Sit); J.Climbs++; J.T = 3; }
                        else
                        {
                            for (int n = 0; n < 10; n++)
                            {
                                double a = Rand() * 6.283, r = .6 + Rand() * .4, x = cx + Math.Cos(a) * r, z = cz + Math.Sin(a) * r;
                                if (srk.Good(x, z)) { J.To = new[] { x, 0, z }; J.St = Doing.Run; J.Runs++; break; }
                            }
                            if (J.St != Doing.Run) J.T = 1;
                        }
                    }
                }
                else if (J.St == Doing.Run)
                {
                    double dx = J.To[0] - J.X, dz = J.To[2] - J.Z, L = TerraMath.JsHypot(dx, dz);
                    if (L < .04) { J.St = Doing.Sit; J.T = 1.5 + Rand() * 2; }
                    else { double v = Math.Min(L, .5 * dd); J.X += dx / L * v; J.Z += dz / L * v; J.H = Math.Atan2(dz, dx); }
                }
                else if (J.St == Doing.Jump)
                {
                    J.U = Math.Min(1, J.U + dd / J.Dur); double u = J.U; var f = J.F; var to = J.To;
                    J.X = f[0] + (to[0] - f[0]) * u; J.Z = f[2] + (to[2] - f[2]) * u; J.Y = f[1] + (to[1] - f[1]) * u + Math.Sin(Math.PI * u) * .18;
                    if (TerraMath.JsHypot(to[0] - f[0], to[2] - f[2]) > .01) J.H = Math.Atan2(to[2] - f[2], to[0] - f[0]);
                    if (u >= 1) { J.St = J.Next; J.Y = to[1]; }
                }
            }
            Shown = true;
            RockAt[0] = cx; RockAt[1] = gy; RockAt[2] = cz; RockAt[3] = Ry; RockAt[4] = kk * .75;
            // 0 the male on top of the rock
            double yw = Yawning > 0 ? Math.Sin(Math.PI * Math.Min(1, (1.4 - Yawning) / 1.4)) : 0;
            Pose(0, cx, top, cz, Ry + 1.2, 1.15, true, 0, Mh, .7 * yw, 0, kk);
            // 1 and 2: the grooming pair by the rock, the groomer sits behind the other and picks at its fur
            double ga = Ry + 2.6, gx = cx + Math.Cos(ga) * .5, gz = cz + Math.Sin(ga) * .5, faceA = ga + Math.PI / 2;
            int sitter = Groom != 0 ? 2 : 1, groomer = Groom != 0 ? 1 : 2;
            Pose(sitter, gx, land.Underfoot(gx, gz), gz, faceA, .95, true, 0, .3 * Math.Sin(Tt * .4), -.1, 0, kk);
            double bx = gx - Math.Cos(faceA) * .17, bz = gz - Math.Sin(faceA) * .17;
            Pose(groomer, bx, land.Underfoot(bx, bz), bz, faceA, .95, true, 0, 0, -.35, 1.3 + .35 * Math.Sin(Tt * 5), kk);
            // 3 the mother walking the ring, 5 the baby riding on her back
            double man = ga + 1.1 + Ma, mx = cx + Math.Cos(man) * .5, mz = cz + Math.Sin(man) * .5, mh = man + Md * Math.PI / 2 - (Mw > 0 ? Md * Math.PI * Mw / 2 : 0), my = land.Underfoot(mx, mz);
            Pose(3, mx, my, mz, mh, .95, false, Tt * 4.5, 0, 0, 0, kk);
            double S3 = .95 * kk;
            Pose(5, mx + Math.Cos(mh) * -.03 * S3, my + .27 * S3, mz + Math.Sin(mh) * -.03 * S3, mh, .42, true, 0, .4 * Math.Sin(Tt), 0, 0, kk);
            // 4 the youngster
            bool moving = J.St == Doing.Run || J.St == Doing.Jump;
            Pose(4, J.X, (J.St == Doing.Jump ? gy : land.Underfoot(J.X, J.Z)) + J.Y, J.Z, J.H, .7, !moving, J.St == Doing.Run ? J.Ph : J.St == Doing.Jump ? 1.2 : 0, 0, 0, 0, kk);
            MouthShown = Yawning > 0;
        }
    }
}
