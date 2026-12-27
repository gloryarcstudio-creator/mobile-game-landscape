// The fox cubs (step U525), the prototype's updateFoxCubs200 in early summer: by day (the evening short of .7), not in rain or a
// storm, with the camera closer than 44, a den at a forest edge near the view (the bear's brSpot region; a cell within 3 with a
// tree next to it, nothing in the way toward the camera, a play ring round the mouth on free ground; no bear within 7, boar
// within 7, horse within 6, badger within 4, resident within 3), its mouth to the camera. The vixen comes out, looks round and
// sits to watch; three or four cubs come out one by one and play: trot about, chase each other round the ring, pounce (crouch,
// wiggle, leap), wrestle up on their hind legs (one tumbles onto its side), spin, sit. After 14-20 s the vixen goes off through
// the region, listens, pounces, digs and brings back a mouse; the cubs rush for it, one runs round with it and eats it. Home
// after 55-70 s, when the hour is wrong, or at once (the vixen barks) when a resident, a child or a beast comes near. The first
// time near, the chronicle notes it, with a message. Looks only: the squeaks are not ported (their random pitches are still
// drawn), nothing is saved; the earth the vixen digs up goes to the boars' clods (Throw).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FoxAnim
    {
        public bool Cub;
        public int K;
        public string St = "hide";
        public double T, U, Dur = 1, X, Z, Ry, Sx, Sz, Tx, Tz, Pitch, Rear, Roll, Lift, Vis, Ph, Ang, Rad = .5, W = 1.7, Sq, Tp, Tr, Tl;
        public bool Mv;
        public FoxAnim Mate;
        public List<int> Path;
    }

    public sealed class FoxMouse
    {
        public string St = "none";               // none, mouth, ground, cub, fade
        public double X, Z, Ry, K;
        public int Ci = -1;
    }

    public sealed class FoxCubs : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "foxcub1";   // «У норы на лесной опушке впервые видели лисят»
        public const string SAY = "У норы на опушке играют лисята";
        public const double VIXEN = 1.35, CUB = .78;
        public Func<double> Rand;                // Math.random
        public Func<double> Eve, WetK;           // eve; weather.k in rain or a storm, else 0
        public Func<bool> Season;                // the meadow or rock look, late spring or early summer (null: yes)
        public Func<double> CamX, CamZ, CamDist; // cam.tx, cam.tz, cam.dist
        public Func<double> CamPX, CamPZ;        // camera.position x and z (prototype z)
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<double, double, double, bool> FolkNear;      // a resident within r
        public Func<double, double, bool> Scare; // a walking resident within 2.6, any within 1.5, a child within 2
        public Func<double, double, double, bool> BearAt, BoarAt, HorseAt, BadgerAt;   // out and within r
        public Action<double, double, double, double, double, double> Throw;   // a clod of earth: x, y, z, vx, vy, vz
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // LSY
        public string St = "off", Why = "";
        public double Cool = 45, Sx, Sz, Sry, Dx, Dz = 1, Px, Pz, Mx, Mz, Hx, Hz, Sv, Life, Hunt, Chk, Gt;
        public int C = -1, N, Scared, Says, Throws;
        public bool Said, Fast;
        public HashSet<int> Set; public List<int> SetList;
        public FoxAnim V;
        public readonly List<FoxAnim> Cubs = new List<FoxAnim>();
        public FoxMouse Mo = new FoxMouse();
        public int Chases, Pounces, Wrestles, Spins, Mice, Tumbles;
        // this frame: what is drawn
        public bool DenShown, VixenShown, MouseShown;

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Bear bear;

        public FoxCubs(LandShape land, Lands lands, Construction sites, Bear bear, int seed = 200)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.bear = bear;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        double Cx() => CamX != null ? CamX() : 0;
        double Cz() => CamZ != null ? CamZ() : 0;
        double Cd() => CamDist != null ? CamDist() : 99;
        double Cpx() => CamPX != null ? CamPX() : Cx();
        double Cpz() => CamPZ != null ? CamPZ() : Cz() + 1;
        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        static double Sm(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        bool NearCam(int c) => Hyp(c % land.W + .5 - Cx(), c / land.W + .5 - Cz()) < 12 && Cd() < 40;

        // lsyOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .7 && !((WetK != null ? WetK() : 0) > .3) && Cd() < 44;

        // lsyIn(x, z): in the play set and free
        public bool In(double x, double z)
        {
            if (Set == null) return false;
            int c = CellAt(x, z);
            return Set.Contains(c) && land.Obj[c] == 0 && land.Bld[c] == 0;
        }

        // lsyCell(q, h)
        bool Cell(int q, int h) => land.Obj[q] == 0 && !land.Thorny(q) && land.Bld[q] == 0 && land.Path[q] == 0 && land.StairCell[q] == 0 && land.BridgeAt[q] == 0 && !lands.Hidden(q) && !sites.WaterAt(q) && land.Heights[q] == h;

        // lsyBeast(x, z, rb, rp, rh, rd)
        string Beast(double x, double z, double rb, double rp, double rh, double rd)
        {
            if (BearAt != null && BearAt(x, z, rb)) return "bear";
            if (BoarAt != null && BoarAt(x, z, rp)) return "boar";
            if (HorseAt != null && HorseAt(x, z, rh)) return "horse";
            if (rd > 0 && BadgerAt != null && BadgerAt(x, z, rd)) return "badger";
            return "";
        }

        // lsySeen(x, z, ux, uz)
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 2.51; st += .5)
            {
                int q = CellAt(x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_BOULDER || o == Flora.T_ARCH || st <= 1.5 && (o == Flora.T_TREE || o == Flora.T_ORCHARD || o == Flora.T_FRUIT)) return false;
            }
            return true;
        }

        sealed class Den { public int C; public double Sx, Sz, Dx, Dz, Px, Pz, A; }

        // lsyDen(c0, set)
        Den FindDen(int c0, List<int> set)
        {
            int W = land.W, i0 = c0 % W, j0 = c0 / W; Den best = null; double bs = 1e9;
            foreach (int c in set)
            {
                int i = c % W, j = c / W; double d = Hyp(i - i0, j - j0);
                if (d > 3) continue;
                int n = bear.TreeN(c);
                if (n < 1) continue;
                double ax = Cpx() - i - .5, az = Cpz() - j - .5, al = Hyp(ax, az);
                if (al == 0) al = 1;
                double a = Math.Atan2(ax, az) + (TerraMath.Hash(i + 11, j + 4) - .5) * .6, dx = Math.Sin(a), dz = Math.Cos(a);
                double sx = i + .5 - dx * .15, sz = j + .5 - dz * .15, px = sx + dx * .6, pz = sz + dz * .6;
                bool ok = true;
                for (int k = 0; k < 12 && ok; k++) { double b = k / 12.0 * 6.283; if (!Cell(CellAt(px + Math.Sin(b) * .75, pz + Math.Cos(b) * .75), land.Heights[c])) ok = false; }
                if (!ok || !Cell(CellAt(px, pz), land.Heights[c])) continue;
                if (Project != null)
                {
                    var v = Project(px, LandShape.LevelY(land.Heights[c]) + .2, pz);
                    if (v[2] >= 1 || Math.Abs(v[0]) > .8 || Math.Abs(v[1]) > .8) continue;
                }
                double cx = Cpx() - px, cz = Cpz() - pz, cl = Hyp(cx, cz);
                if (cl == 0) cl = 1;
                if (!Seen(px, pz, cx / cl, cz / cl) || !Seen(sx, sz, cx / cl, cz / cl)) continue;
                int blk = 0;
                for (int q = 1; q <= 2; q++)
                {
                    int x = (int)Math.Floor(px + ax / al * q), y = (int)Math.Floor(pz + az / al * q);
                    if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) blk += q == 1 ? 4 : 2;
                }
                double sc = n * 1.2 + blk + d * .3;
                if (sc < bs) { bs = sc; best = new Den { C = c, Sx = sx, Sz = sz, Dx = dx, Dz = dz, Px = px, Pz = pz, A = a }; }
            }
            return best;
        }

        FoxAnim Anim(bool cub, int k) => new FoxAnim { Cub = cub, K = k, St = "hide", T = cub ? 2.2 + k * .9 : .3, U = 0, Dur = 1, X = Hx, Z = Hz, Ry = Sry, Ph = Rand() * 6.283, Ang = 0, Rad = .5, W = 1.7 };

        // lsyStart()
        public bool Start()
        {
            Why = "";
            if (!Ok()) { Why = "notok"; return false; }
            List<int> region = null; Den d = null;
            for (int k = 0; k < 4 && d == null; k++)
            {
                int c = bear.Spot(Rand, out region);
                if (c < 0) { Why = "spot"; return false; }
                d = FindDen(c, region);
            }
            if (d == null) { Why = "den"; return false; }
            string bw = Beast(d.Px, d.Pz, 7, 7, 6, 4);
            if (bw != "") { Why = bw; return false; }
            if (FolkNear != null && FolkNear(d.Px, d.Pz, 3)) { Why = "folk"; return false; }
            var list = new List<int>(region); var set = new HashSet<int>(region); int h = land.Heights[d.C];
            for (int j = (int)Math.Floor(d.Pz - 3); j <= d.Pz + 3; j++)
                for (int i = (int)Math.Floor(d.Px - 3); i <= d.Px + 3; i++)
                {
                    if (!land.Inb(i, j) || Hyp(i + .5 - d.Px, j + .5 - d.Pz) > 2.6) continue;
                    int q = land.Idx(i, j);
                    if (Cell(q, h) && set.Add(q)) list.Add(q);
                }
            St = "on"; C = d.C; Set = set; SetList = list; Sx = d.Sx; Sz = d.Sz; Sry = d.A; Dx = d.Dx; Dz = d.Dz; Px = d.Px; Pz = d.Pz;
            Mx = d.Sx + d.Dx * .42; Mz = d.Sz + d.Dz * .42; Hx = d.Sx + d.Dx * .17; Hz = d.Sz + d.Dz * .17; Sv = 0;
            Life = 55 + Rand() * 15; Hunt = 14 + Rand() * 6; Said = false; Chk = .4; Fast = false; Gt = 0;
            V = Anim(false, 0); Cubs.Clear();
            int nc = 3 + (Rand() < .5 ? 1 : 0);
            for (int k = 0; k < nc; k++) Cubs.Add(Anim(true, k));
            Mo = new FoxMouse(); N++;
            return true;
        }

        // lsyStep(a, dt, sp, tx, tz, free): true when there (or blocked)
        bool Step(FoxAnim a, double dt, double sp, double tx, double tz, bool free)
        {
            double dx = tx - a.X, dz = tz - a.Z, d = Hyp(dx, dz);
            if (d < .02) return true;
            double st = Math.Min(d, sp * dt), nx = a.X + dx / d * st, nz = a.Z + dz / d * st;
            if (!free && !In(nx, nz)) return true;
            a.X = nx; a.Z = nz; a.Mv = true;
            double da = Math.Atan2(dx, dz) - a.Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da));
            a.Ry += da * Math.Min(1, dt * 9);
            return d - st < .02;
        }

        static void Face(FoxAnim a, double dt, double tx, double tz)
        {
            double da = Math.Atan2(tx - a.X, tz - a.Z) - a.Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da));
            a.Ry += da * Math.Min(1, dt * 5);
        }

        // lsySq(near): a squeak's pitch
        void Squeak(bool near) { if (near) this.Beep(1200 + Rand() * 350, .06, .01, "triangle", 880 + Rand() * 120); }

        static void Go(FoxAnim a, string st, double dur) { a.St = st; a.U = 0; a.Dur = dur; }

        void Ring(double r, out double rx, out double rz)
        {
            for (int k = 0; k < 8; k++)
            {
                double b = Rand() * 6.283, rr = Math.Sqrt(Rand()) * r, x = Px + Math.Sin(b) * rr, z = Pz + Math.Cos(b) * rr;
                if (In(x, z)) { rx = x; rz = z; return; }
            }
            rx = Px; rz = Pz;
        }

        static bool Free(FoxAnim b) => b != null && (b.St == "idle" || b.St == "trot" || b.St == "sit");

        void Wrestle(FoxAnim a, FoxAnim b, bool near)
        {
            double mx = (a.X + b.X) / 2, mz = (a.Z + b.Z) / 2, ang = Math.Atan2(b.X - a.X, b.Z - a.Z);
            foreach (var o in new[] { a, b })
            {
                int s = o == a ? -1 : 1;
                o.Mate = s < 0 ? b : a; Go(o, "wrestle", 2.2 + Rand() * .6);
                o.Tx = mx + Math.Sin(ang) * .075 * s; o.Tz = mz + Math.Cos(ang) * .075 * s; o.Sx = o.X; o.Sz = o.Z;
            }
            b.Dur = a.Dur; a.Ry = ang; b.Ry = ang + Math.PI; b.Ph = a.Ph + Math.PI; Wrestles++; Squeak(near);
        }

        // lsyHome(fast, why)
        void Home(bool fast, string why)
        {
            if (St != "on") return;
            St = "home"; Fast = fast; if (!string.IsNullOrEmpty(why)) Why = why;
            var all = new List<FoxAnim>(Cubs) { V };
            foreach (var a in all)
            {
                if (a.St == "hide") { a.St = "in"; a.Vis = 0; }
                else if (a.St == "emerge") { a.St = "enter"; a.U = a.Dur * (1 - a.Vis); a.Dur = 1; }
                else if (a.St != "in" && a.St != "enter") { a.St = "home"; a.Mate = null; a.Path = null; }
            }
            if (Mo.St == "ground") Mo.St = "fade";
        }

        void PathTo(FoxAnim a, int c)
        {
            int from = CellAt(a.X, a.Z);
            a.Path = Set.Contains(from) ? bear.Way(from, c, Set) ?? new List<int>() : new List<int>();
        }

        bool Follow(FoxAnim a, double dt, double sp, double fx, double fz)
        {
            if (a.Path != null && a.Path.Count > 0)
            {
                int c = a.Path[0], i = c % land.W, j = c / land.W;
                if (Step(a, dt, sp, i + .5, j + .5, true)) a.Path.RemoveAt(0);
                return false;
            }
            return Step(a, dt, sp, fx, fz, true);
        }

        // lsyCub(a, dt, t, near)
        void CubStep(FoxAnim a, double dt, double t, bool near)
        {
            bool m = !ReducedMotion; a.U += dt;
            double e = a.Dur > 0 ? Math.Min(1, a.U / a.Dur) : 1, lift = 0;
            a.Tp = 0; a.Tr = 0; a.Tl = 0; a.Mv = false;
            if (a.St == "hide") { a.Vis = 0; if ((a.T -= dt) <= 0) { Go(a, "emerge", 1.1); a.X = Hx; a.Z = Hz; a.Ry = Sry; } return; }
            if (a.St == "in") { a.Vis = 0; return; }
            if (a.St == "emerge")
            {
                double k = Sm(e); a.Vis = e; a.X = Hx + (Mx - Hx) * k; a.Z = Hz + (Mz - Hz) * k; a.Ry = Sry;
                if (e >= 1) { a.St = "idle"; a.T = .3 + Rand() * .6; if (near && a.K == 0) Squeak(near); }
                return;
            }
            if (a.St == "enter")
            {
                double k = Sm(e); a.Vis = 1 - e; a.X = Mx + (Hx - Mx) * k; a.Z = Mz + (Hz - Mz) * k; a.Ry = Sry + Math.PI;
                if (e >= 1) { a.St = "in"; a.Vis = 0; }
                return;
            }
            a.Vis = 1;
            if (a.St == "home") { if (Step(a, dt, Fast ? 1.2 : .55, Mx, Mz, true)) Go(a, "enter", .9); }
            else if (a.St == "idle")
            {
                if ((a.T -= dt) <= 0)
                {
                    double r = Rand();
                    var mates = Cubs.FindAll(o => o != a && Free(o));
                    if (r < .26) { Ring(1, out a.Tx, out a.Tz); Go(a, "trot", 6); }
                    else if (r < .5 && mates.Count > 0)
                    {
                        var b = mates[(int)Math.Floor(Rand() * mates.Count)];
                        Go(a, "chase", 3 + Rand() * 1.5); Go(b, "flee", a.Dur); a.Mate = b; b.Mate = a;
                        b.Ang = Math.Atan2(b.X - Px, b.Z - Pz); b.Rad = Math.Max(.35, Math.Min(.62, Hyp(b.X - Px, b.Z - Pz))); b.W = (Rand() < .5 ? -1 : 1) * 1.8;
                        Chases++; Squeak(near);
                    }
                    else if (r < .68)
                    {
                        var b = mates.Find(o => Hyp(o.X - a.X, o.Z - a.Z) < 1.1 && Hyp(o.X - a.X, o.Z - a.Z) > .2);
                        a.Mate = b;
                        if (b != null) { b.St = "sit"; b.T = 2.2; b.U = 0; b.Dur = 2.2; a.Tx = b.X; a.Tz = b.Z; }
                        else Ring(1, out a.Tx, out a.Tz);
                        Go(a, "crouch", .9); Pounces++;
                    }
                    else if (r < .84) { Go(a, "spin", 1.4 + Rand()); a.W = (Rand() < .5 ? -1 : 1) * 7; Spins++; }
                    else Go(a, "sit", 1.2 + Rand());
                }
            }
            else if (a.St == "trot") { if (Step(a, dt, .45, a.Tx, a.Tz, false) || e >= 1) { a.St = "idle"; a.T = .3 + Rand() * .7; } }
            else if (a.St == "chase")
            {
                var b = a.Mate;
                if (b == null || b.St != "flee" && b.St != "carry") { a.St = "idle"; a.T = .4; a.Mate = null; }
                else
                {
                    double so = (a.K - 1.5) * .08;
                    Step(a, dt, .98, b.X - Math.Sin(b.Ry) * .13 + Math.Cos(b.Ry) * so, b.Z - Math.Cos(b.Ry) * .13 - Math.Sin(b.Ry) * so, false);
                    if ((a.Sq -= dt) <= 0) { a.Sq = .5 + Rand() * .5; Squeak(near && Rand() < .5); }
                    if (e >= 1 && b.St == "flee")
                    {
                        if (Hyp(a.X - b.X, a.Z - b.Z) < .3) Wrestle(a, b, near);
                        else { a.St = b.St = "idle"; a.T = .4; b.T = .6; a.Mate = b.Mate = null; }
                    }
                    else if (e >= 1) { a.St = "idle"; a.T = .5; a.Mate = null; }
                }
            }
            else if (a.St == "flee" || a.St == "carry")
            {
                a.Ang += a.W / Math.Max(.3, a.Rad) * .55 * dt;
                Step(a, dt, 1.25, Px + Math.Sin(a.Ang) * a.Rad, Pz + Math.Cos(a.Ang) * a.Rad, false);
                if (e >= 1)
                {
                    if (a.St == "carry")
                    {
                        Go(a, "eat", 2.2);
                        foreach (var b in Cubs) if (b.Mate == a && b.St == "chase") { b.St = "sit"; b.U = 0; b.Dur = 1.5 + Rand(); b.Mate = null; }
                    }
                    else if (a.Mate != null && a.Mate.St == "chase") { }
                    else { a.St = "idle"; a.T = .4; a.Mate = null; }
                }
            }
            else if (a.St == "crouch")
            {
                a.Tp = .28; a.Tl = -.015; a.Roll = m ? Math.Sin(t * 24 + a.Ph) * .12 * (e > .3 ? 1 : 0) : 0;
                if (a.Mate != null) Face(a, dt, a.Mate.X, a.Mate.Z); else Face(a, dt, a.Tx, a.Tz);
                if (e >= 1)
                {
                    var b = a.Mate; double tx = a.Tx, tz = a.Tz;
                    if (b != null) { double bd = Hyp(b.X - a.X, b.Z - a.Z); if (bd == 0) bd = 1; tx = b.X - (b.X - a.X) / bd * .12; tz = b.Z - (b.Z - a.Z) / bd * .12; }
                    double d = Hyp(tx - a.X, tz - a.Z);
                    if (d > .5) { tx = a.X + (tx - a.X) / d * .5; tz = a.Z + (tz - a.Z) / d * .5; }
                    if (!In(tx, tz)) { tx = a.X; tz = a.Z; }
                    a.Sx = a.X; a.Sz = a.Z; a.Tx = tx; a.Tz = tz; Go(a, "leap", .45); a.Roll = 0;
                }
            }
            else if (a.St == "leap")
            {
                double k = Sm(e); a.X = a.Sx + (a.Tx - a.Sx) * k; a.Z = a.Sz + (a.Tz - a.Sz) * k; lift = Math.Sin(Math.PI * e) * .13; a.Pitch = -.5 + 1 * e; a.Tp = a.Pitch;
                if (e >= 1)
                {
                    var b = a.Mate;
                    if (b != null && b.St == "sit" && Hyp(b.X - a.X, b.Z - a.Z) < .3) Wrestle(a, b, near);
                    else { a.St = "idle"; a.T = .5 + Rand() * .5; a.Mate = null; Squeak(near && Rand() < .4); }
                }
            }
            else if (a.St == "wrestle")
            {
                a.X += (a.Tx - a.X) * Math.Min(1, dt * 8); a.Z += (a.Tz - a.Z) * Math.Min(1, dt * 8);
                var b = a.Mate;
                if (b != null) Face(a, dt * 3, b.X, b.Z);
                a.Tr = .85 + (m ? .22 * Math.Sin(a.U * 9 + a.Ph) : 0); a.Roll = m ? Math.Sin(a.U * 6 + a.Ph) * .16 : 0;
                if ((a.Sq -= dt) <= 0) { a.Sq = .4 + Rand() * .3; Squeak(near && a.K < (b != null ? b.K : 9)); }
                if (e >= 1 && b != null && b.St == "wrestle" && a.K < b.K)
                {
                    var lo = Rand() < .5 ? a : b; var hi = lo == a ? b : a;
                    Go(lo, "tumble", 1.4); lo.Mate = hi.Mate = null; Go(hi, "sit", 1.2); hi.Rear = Math.Min(hi.Rear, .5); Tumbles++;
                }
                else if (e >= 1.4 || b == null || b.St != "wrestle" && b.St != "tumble" && b.St != "sit")
                {
                    if (e >= 1 && (b == null || b.St != "wrestle")) { a.St = "idle"; a.T = .4; a.Mate = null; a.Roll = 0; }
                }
            }
            else if (a.St == "tumble")
            {
                a.Roll = (e < .25 ? Sm(e / .25) : e < .7 ? 1 : 1 - Sm((e - .7) / .3)) * 1.35; a.Tl = 0;
                if (e >= 1) { a.Roll = 0; a.St = "idle"; a.T = .5; }
            }
            else if (a.St == "spin")
            {
                a.Ry += a.W * dt * (m ? 1 : .3); lift = m ? Math.Abs(Math.Sin(t * 14 + a.Ph)) * .018 : 0; a.Tp = .12;
                if (e >= 1) { a.St = "idle"; a.T = .4 + Rand() * .6; }
            }
            else if (a.St == "sit") { a.Tr = .45; Face(a, dt, V.X, V.Z); if (e >= 1) { a.St = "idle"; a.T = .2 + Rand() * .4; } }
            else if (a.St == "rush")
            {
                var mo = Mo;
                if (mo.St != "ground")
                {
                    if (mo.St == "cub" && Cubs[mo.Ci] != a && Cubs[mo.Ci].St == "carry") { var c = Cubs[mo.Ci]; a.Mate = c; a.St = "chase"; a.U = 0; a.Dur = c.Dur - c.U; }
                    else { a.St = "idle"; a.T = .5; }
                }
                else if (Step(a, dt, .95, mo.X + (a.K - 1.5) * .03, mo.Z, false) || Hyp(a.X - mo.X, a.Z - mo.Z) < .1)
                {
                    mo.St = "cub"; mo.Ci = a.K; Go(a, "carry", 3.6);
                    a.Ang = Math.Atan2(a.X - Px, a.Z - Pz); a.Rad = .55; a.W = (Rand() < .5 ? -1 : 1) * 1.8; Mice++; Squeak(near);
                    foreach (var b in Cubs) if (b != a && b.St == "rush") { b.Mate = a; b.St = "chase"; b.U = 0; b.Dur = 3.6; }
                }
            }
            else if (a.St == "eat")
            {
                a.Tp = .45 + (m ? Math.Sin(t * 9) * .06 : 0);
                if (e > .5) Mo.K = Math.Max(0, 1 - (e - .5) / .45);
                if (e >= 1) { Mo.St = "none"; Mo.K = 0; a.St = "idle"; a.T = .5; }
            }
            if (a.St != "tumble" && a.St != "crouch" && a.St != "wrestle") a.Roll *= Math.Max(0, 1 - dt * 10);
            if (a.St != "leap") a.Pitch += (a.Tp - a.Pitch) * Math.Min(1, dt * 10);
            a.Rear += (a.Tr - a.Rear) * Math.Min(1, dt * (a.St == "wrestle" ? 14 : 8));
            a.Lift = lift + (a.Mv && m ? Math.Abs(Math.Sin(t * 16 + a.Ph)) * .012 : 0) + a.Tl;
        }

        // lsyVixen(a, dt, t, near)
        void VixenStep(FoxAnim a, double dt, double t, bool near)
        {
            bool m = !ReducedMotion; a.U += dt;
            double e = a.Dur > 0 ? Math.Min(1, a.U / a.Dur) : 1, lift = 0, roll = 0;
            a.Tp = 0; a.Tr = 0; a.Mv = false;
            double sd = TerraMath.Hash(C, 7) < .5 ? 1 : -1;
            if (a.St == "hide") { a.Vis = 0; if ((a.T -= dt) <= 0) { Go(a, "emerge", 1.4); a.X = Hx; a.Z = Hz; a.Ry = Sry; } }
            else if (a.St == "in") a.Vis = 0;
            else if (a.St == "emerge")
            {
                double k = Sm(e); a.Vis = e; a.X = Hx + (Mx - Hx) * k; a.Z = Hz + (Mz - Hz) * k; a.Ry = Sry;
                if (e >= 1) Go(a, "look", 1.8);
            }
            else if (a.St == "enter")
            {
                double k = Sm(e); a.Vis = 1 - e; a.X = Mx + (Hx - Mx) * k; a.Z = Mz + (Hz - Mz) * k; a.Ry = Sry + Math.PI;
                if (e >= 1) { a.St = "in"; a.Vis = 0; }
            }
            else
            {
                a.Vis = 1;
                if (a.St == "look")
                {
                    a.Tp = -.12; roll = m ? Math.Sin(t * 2.6) * .2 : 0;
                    if (e >= 1)
                    {
                        double sx = -Dz, sz = Dx;
                        a.Tx = Mx + sx * .45 * sd + Dx * .12; a.Tz = Mz + sz * .45 * sd + Dz * .12;
                        if (!In(a.Tx, a.Tz)) { a.Tx = Mx - sx * .45 * sd; a.Tz = Mz - sz * .45 * sd; }
                        Go(a, "tosit", 4);
                    }
                }
                else if (a.St == "tosit") { if (Step(a, dt, .4, a.Tx, a.Tz, true) || e >= 1) Go(a, "sit", 99); }
                else if (a.St == "sit")
                {
                    a.Tr = .42; Face(a, dt, Px, Pz);
                    if (St == "on" && Mo.St == "none" && Life > 18 && Cubs.TrueForAll(c => c.St != "hide" && c.St != "emerge") && (Hunt -= dt) <= 0)
                    {
                        int ci = CellAt(Sx, Sz), i0 = ci % land.W, j0 = ci / land.W;
                        var L = SetList.FindAll(c => { double dd = Hyp(c % land.W - i0, c / land.W - j0); return dd >= 1.8 && dd <= 3.2; });
                        if (L.Count > 0) { Gt = L[(int)Math.Floor(Rand() * L.Count)]; PathTo(a, (int)Gt); Go(a, "go", 12); }
                        else Hunt = 99;
                    }
                }
                else if (a.St == "go")
                {
                    int g = (int)Gt, i = g % land.W, j = g / land.W;
                    if (Follow(a, dt, .6, i + .5, j + .5) || e >= 1) Go(a, "listen", 1.2);
                }
                else if (a.St == "listen")
                {
                    a.Tp = .15; roll = m ? Math.Sin(t * 3) * .25 : 0;
                    if (e >= 1)
                    {
                        a.Sx = a.X; a.Sz = a.Z;
                        double tx = a.X + Math.Sin(a.Ry) * .5, tz = a.Z + Math.Cos(a.Ry) * .5;
                        if (In(tx, tz)) { a.Tx = tx; a.Tz = tz; } else { a.Tx = a.X; a.Tz = a.Z; }
                        Go(a, "pounce", .7);
                    }
                }
                else if (a.St == "pounce")
                {
                    double k = Sm(e); a.X = a.Sx + (a.Tx - a.Sx) * k; a.Z = a.Sz + (a.Tz - a.Sz) * k; lift = Math.Sin(Math.PI * e) * .3; a.Pitch = -.6 + 1.5 * e;
                    if (e >= 1) Go(a, "dig", 1);
                }
                else if (a.St == "dig")
                {
                    a.Tp = .85; lift = -.02;
                    if ((a.Sq -= dt) <= 0)
                    {
                        a.Sq = .25;
                        double sx = a.X + Math.Sin(a.Ry) * .3, sz = a.Z + Math.Cos(a.Ry) * .3, b = a.Ry + Math.PI + (Rand() - .5) * 1.6, v = .25 + Rand() * .3, vy = .6 + Rand() * .4;
                        Throws++; Throw?.Invoke(sx, land.Underfoot(sx, sz) + .03, sz, Math.Sin(b) * v, vy, Math.Cos(b) * v);
                    }
                    if (e >= 1) { Mo = new FoxMouse { St = "mouth", X = a.X, Z = a.Z, Ry = 0, K = 1, Ci = -1 }; PathTo(a, CellAt(Px, Pz)); Go(a, "back", 14); if (near) this.Beep(700, .05, .012, "sawtooth", 520); }
                }
                else if (a.St == "back")
                {
                    double sx = -Dz, sz = Dx;
                    if (Follow(a, dt, .6, Px + sx * .25 + Dx * .2, Pz + sz * .25 + Dz * .2) || e >= 1) Go(a, "drop", .7);
                }
                else if (a.St == "drop")
                {
                    a.Tp = .6 * Math.Sin(Math.PI * e);
                    if (e >= .5 && Mo.St == "mouth")
                    {
                        double x = a.X + Math.Sin(a.Ry) * .3, z = a.Z + Math.Cos(a.Ry) * .3; bool inn = In(x, z);
                        Mo = new FoxMouse { St = "ground", X = inn ? x : a.X, Z = inn ? z : a.Z, Ry = Rand() * 6.283, K = 1, Ci = -1 };
                        foreach (var c in Cubs)
                            if (c.St != "hide" && c.St != "emerge" && c.St != "in" && c.St != "enter" && c.St != "home")
                            {
                                if (c.Mate != null && c.Mate.Mate == c) c.Mate.Mate = null;
                                c.Mate = null; c.Roll = 0; Go(c, "rush", 8);
                            }
                    }
                    if (e >= 1)
                    {
                        Hunt = 99; Go(a, "tosit", 4);
                        a.Tx = Mx + (-Dz) * .45 * sd + Dx * .12; a.Tz = Mz + Dx * .45 * sd + Dz * .12;
                        if (!In(a.Tx, a.Tz)) { a.Tx = Mx; a.Tz = Mz; }
                    }
                }
                else if (a.St == "bark")
                {
                    a.Tp = -.18;
                    if ((a.Sq -= dt) <= 0 && e < .8) { a.Sq = .32; if (near) this.Beep(640, .08, .03, "sawtooth", 430); }
                    if (e >= 1) { a.St = "home"; a.Path = null; }
                }
                else if (a.St == "home")
                {
                    bool all = Cubs.TrueForAll(c => c.St == "in");
                    double fx = all ? Mx : Mx - Dz * .42 * sd, fz = all ? Mz : Mz + Dx * .42 * sd;
                    if (!all && !In(fx, fz)) { fx = Mx + Dz * .42 * sd; fz = Mz - Dx * .42 * sd; }
                    if (a.Path == null) { if (Hyp(a.X - Mx, a.Z - Mz) > 1.3) PathTo(a, C); else a.Path = new List<int>(); }
                    if (Follow(a, dt, Fast ? 1.2 : .55, fx, fz)) { if (all) Go(a, "enter", 1); else Face(a, dt, Cpx(), Cpz()); }
                }
            }
            if (a.St != "pounce") a.Pitch += (a.Tp - a.Pitch) * Math.Min(1, dt * 8);
            a.Rear += (a.Tr - a.Rear) * Math.Min(1, dt * 6); a.Roll = roll;
            a.Lift = lift + (a.Mv && m ? Math.Abs(Math.Sin(t * 11)) * .015 : 0);
        }

        // updateFoxCubs200(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                DenShown = VixenShown = MouseShown = false;
                if ((Cool -= dt) > 0) return;
                Cool = 15;
                if (!Start()) return;
            }
            bool near = NearCam(C) && Cd() < 38; Life -= dt;
            if (St != "gone") Sv = Math.Min(1, Sv + dt * 1.5);
            if (St == "on")
            {
                if (!Ok()) Home(false, "notok");
                else if (Life <= 0) Home(false, "time");
                else if ((Chk -= dt) <= 0)
                {
                    Chk = .4;
                    bool f = Scare != null && Scare(Px, Pz); string b = f ? "" : Beast(Px, Pz, 3.5, 2.2, 1.3, 0);
                    if (f || b != "")
                    {
                        Scared++; Home(true, f ? "folk" : b);
                        var v = V;
                        if (v.St != "in" && v.St != "enter" && v.St != "hide") { v.St = "bark"; v.U = 0; v.Dur = .9; v.Sq = 0; }
                    }
                }
            }
            if (St != "gone")
            {
                VixenStep(V, dt, t, near);
                foreach (var c in Cubs) CubStep(c, dt, t, near);
                if (St == "home" && V.St == "in" && Cubs.TrueForAll(c => c.St == "in")) { St = "gone"; Gt = 0; Mo.St = "none"; }
            }
            else
            {
                Gt += dt; Sv = Math.Max(0, 1 - Gt / 4);
                if (Gt >= 4) { St = "off"; Cool = 140 + Rand() * 100; DenShown = VixenShown = MouseShown = false; return; }
            }
            if (!Said && near && Cubs.Exists(c => c.Vis > .9))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) { Says++; Toast?.Invoke(SAY, 3.2f); }
            }
            DenShown = Sv > .01;
            VixenShown = V != null && V.Vis > .01 && St != "gone";
            var mo = Mo;
            if (mo.St == "mouth" && V.Vis > .01) MouseShown = VixenShown;
            else if (mo.St == "cub" && mo.Ci >= 0 && mo.Ci < Cubs.Count && Cubs[mo.Ci].Vis > .01 && mo.K > .02) MouseShown = St != "gone";
            else if (mo.St == "ground" || mo.St == "fade")
            {
                if (mo.St == "fade") { mo.K -= dt; if (mo.K <= 0) mo.St = "none"; }
                MouseShown = mo.St != "none";
            }
            else MouseShown = false;
        }

        public bool CubShown(FoxAnim c) => St != "gone" && St != "off" && c.Vis > .01;
    }
}
