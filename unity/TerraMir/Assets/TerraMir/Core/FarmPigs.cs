// The sow with piglets (step U522), the prototype's updatePigs211 in summer: by day (the evening short of .7, the camera closer
// than 40), every 30 s (20 s when there is no place) the nearest finished farm within 14 of the view and on screen gets a sow and
// five piglets on its pasture (sheep land within 3 of the farm, three cells or more) with a mud puddle on the best free cell
// (near the farm's middle, not by the shore, seen from the camera, with land round it, on the pasture, away from other
// buildings, residents and hens). The sow roots (head down, specks of earth), walks to spots near the puddle, wallows in it
// (lies down, rolls in the mud with splashes, gets up and shakes) and lies on her side for the piglets to nurse (belly to the
// camera); the piglets follow in a loose line, dash off now and then with a squeal, splash at the puddle's edge while she
// wallows and nurse while she lies. Mud coats them and dries in 90 s. They go (shrinking .8 s) when the hour is wrong, the farm
// is gone or 25 from the view. The first time near, the chronicle notes it, with a message. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FarmPig
    {
        public double X, Z, Rot, U, Dur, Tx, Tz, Mud, Roll, Pitch, Lift, Grow, Ph, Side = 1, Sc, Sp, Sn, Dx, Dz;      // Dx, Dz (step U889): how far beside its place it is drawn
        public string St;
        public int K = -1;                       // the piglet's place in the line (-1: the sow)
        public bool Said;
    }

    public sealed class MudDrop
    {
        public double A = 9, L = 1, X, Y, Z, Vx, Vy, Vz, G, S = 1;
    }

    public sealed class FarmPigs : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const int N = 5, DROPS = 40;     // PGF_N piglets; pgfP
        public const double SOW = 1.15, PIGLET = .45;
        public const string CHRON = "pig1";      // «У фермы появилась свинья с поросятами»
        public const string SAY = "У фермы гуляет свинья с поросятами";
        public const int MUD = 0x5c4028, PUDDLE = 0x4e3826;
        public static readonly double[] MUD_TINT = { .5, .36, .25 };   // pgfMC: the body's colour lerps to it by .85 × mud
        public Func<double> Rand;                // Math.random
        public Func<double> Eve;                 // eve
        public Func<double> CamX, CamZ, CamDist; // cam.tx, cam.tz, cam.dist
        public Func<double> CamPX, CamPZ;        // camera.position x and z (prototype z)
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<double> Clock;               // time (the message's 300 s)
        public Func<int, bool> Busy;             // op.cells of an earth stroke
        public Func<double, double, int> FolkNear;   // residents within 1.2 of a point
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // PGF
        public bool On, Said;
        public string Why = "";
        public Building B;
        public double Cool = 15, Out, Px, Pz, Pud, Wc, Nc = 20, Gt = 2, ToastT;
        public int Pc = -1, Launches, Wallows, Nurses, Grunts, Squeals, Specks, DropAt;
        public readonly HashSet<int> Cs = new HashSet<int>();
        public readonly List<int> Ca = new List<int>();
        public readonly List<FarmPig> List = new List<FarmPig>();   // pgfL: the sow first
        public readonly MudDrop[] Drops = new MudDrop[DROPS];
        public bool Drawn, PuddleShown;          // this frame: the pigs drawn (not on the frame they come), the puddle
        public double PuddleRy;                  // the puddle's turn (hash of its cell)

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk; readonly Hens hens;
        static readonly int[] DI = { 1, -1, 0, 0 }, DJ = { 0, 0, 1, -1 };

        public FarmPigs(LandShape land, Lands lands, Construction sites, Folk folk, Hens hens, int seed = 211)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk; this.hens = hens;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < DROPS; k++) Drops[k] = new MudDrop();
        }

        // pgfWant(), summer
        public bool Want() => (Eve != null ? Eve() : 0) < .7 && (CamDist != null ? CamDist() : 99) < 40;

        // sheepLand(c, b) (the seasonal piece by the hall, decC, is not ported)
        public bool SheepLand(int c, Building b)
        {
            int k = land.Obj[c];
            return land.Heights[c] >= 2 && land.Heights[c] == land.Heights[land.Idx(b.I, b.J)] && land.Bld[c] == 0 && !lands.Hidden(c) && land.BridgeAt[c] == 0
                   && land.StairCell[c] == 0 && (k == 0 || k == 10) && !(Busy != null && Busy(c));
        }

        // pgfLand(x, z)
        public bool PigLand(double x, double z)
        {
            int c = Guide.CellAt(land, x, z);
            return c == Pc || Cs.Contains(c) && B != null && SheepLand(c, B);
        }

        bool Near(FarmPig h) => TerraMath.JsHypot(h.X - CamX(), h.Z - CamZ()) < 14 && CamDist() < 40;   // pgfNear

        // pgfGrunt(h): the sounds draw their pitch close by
        void Grunt(FarmPig h)
        {
            Grunts++;
            if (!Near(h)) return;
            double p = .9 + Rand() * .25; this.Beep(92 * p, .12, .013, "sawtooth", 78 * p); this.Beep(104 * p, .11, .011, "sawtooth", 82 * p, .17);
            if (Rand() < .5) this.Beep(98 * p, .09, .009, "sawtooth", 80 * p, .33);
        }

        void Squeal(FarmPig h)
        {
            Squeals++;
            if (!Near(h)) return;
            double p = .9 + Rand() * .3; this.Beep(1150 * p, .16, .005, "sawtooth", 1500 * p); this.Beep(1400 * p, .12, .004, "triangle", 1000 * p, .13);
        }

        // pgfSplash(x, z, n, up): mud drops thrown out and up
        void Splash(double x, double z, int n, double up)
        {
            if (ReducedMotion) n = Math.Min(n, 1);
            for (int q = 0; q < n; q++)
            {
                DropAt = (DropAt + 1) % DROPS; var p = Drops[DropAt];
                double a = Rand() * 6.283, sp = .12 + Rand() * .3; p.A = 0; p.L = .9 + Rand() * .5;
                p.X = x + Math.Sin(a) * .05; p.Z = z + Math.Cos(a) * .05; p.G = land.StandY(x, z) + .012; p.Y = p.G + .04; p.Vx = Math.Sin(a) * sp; p.Vz = Math.Cos(a) * sp;
                p.Vy = up * (.7 + Rand() * .6); p.S = .6 + Rand() * .7;
            }
        }

        // pgfSpot(): forty tries at a point of the pasture .45 to 1.6 from the puddle (.35 to 3 after 24)
        public bool Spot(out double x, out double z)
        {
            x = z = 0;
            if (Ca.Count == 0) return false;
            for (int n = 0; n < 40; n++)
            {
                int c = Ca[(int)Math.Floor(Rand() * Ca.Count)], i = c % land.W, j = c / land.W;
                double px = i + .2 + Rand() * .6, pz = j + .2 + Rand() * .6, d = TerraMath.JsHypot(px - Px, pz - Pz);
                if (c != Pc && SheepLand(c, B) && d > (n < 24 ? .45 : .35) && d < (n < 24 ? 1.6 : 3)) { x = px; z = pz; return true; }
            }
            return false;
        }

        // vkSeen(c, ux, uz)
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5)
            {
                int q = Guide.CellAt(land, i + .5 + ux * st, j + .5 + uz * st);
                if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE) return false;
            }
            return true;
        }

        int HensNear(Building b, double x, double z)
        {
            int n = 0;
            if (hens != null) foreach (var h in hens.List) if (h.B == b && TerraMath.JsHypot(h.X - x, h.Z - z) < 1) n++;
            return n;
        }

        bool InOtherRing(int c, Building b)
        {
            foreach (var o in sites.List) if (o != b && o.T != "farm" && o.T != "weaver" && sites.InRing(c, o)) return true;
            return false;
        }

        // pgfStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            if (!any && !Want()) { Why = "notok"; return false; }
            double cx = CamX(), cz = CamZ(), vx = (CamPX != null ? CamPX() : cx) - cx, vz = (CamPZ != null ? CamPZ() : cz + 1) - cz, vl = TerraMath.JsHypot(vx, vz);
            if (vl == 0) vl = 1;
            vx /= vl; vz /= vl;
            var F = new List<Building>(); var Fd = new List<double>();
            foreach (var b in sites.List)
            {
                if (b.T != "farm" || !b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J))) continue;
                double d = TerraMath.JsHypot(b.I + 1 - cx, b.J + 1 - cz);
                if (d >= 14) continue;
                int at = F.Count; while (at > 0 && Fd[at - 1] > d) at--;   // a stable sort by distance
                F.Insert(at, b); Fd.Insert(at, d);
            }
            if (F.Count == 0) { Why = "nofarm"; return false; }
            foreach (var b in F)
            {
                if (!any && Project != null)
                {
                    double mx = b.I + 1, mz = b.J + 1;
                    var v = Project(mx + TerraMath.Wdx(mx, mz), land.StandY(mx, mz), mz + TerraMath.Wdz(mx, mz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .85 || Math.Abs(v[1]) > .85) continue;
                }
                var ca = new List<int>();
                for (int j = b.J - 3; j <= b.J + 4; j++)
                    for (int i = b.I - 3; i <= b.I + 4; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j);
                        if (SheepLand(c, b)) ca.Add(c);
                    }
                if (ca.Count < 3) continue;
                var cs = new HashSet<int>(ca); int best = -1; double bd = 1e9;
                foreach (int c in ca)
                {
                    int i = c % land.W, j = c / land.W;
                    if (land.Obj[c] != 0) continue;
                    int nl = 0;
                    for (int q = 0; q < 4; q++) if (land.Inb(i + DI[q], j + DJ[q]) && cs.Contains(land.Idx(i + DI[q], j + DJ[q]))) nl++;
                    if (nl < 1) continue;
                    bool shore = folk != null && folk.IsShore(c);
                    double d = TerraMath.JsHypot(i + .5 - b.I - 1, j + .5 - b.J - 1) + (shore ? 2 : 0) + (Seen(c, vx, vz) ? 0 : 4) + (4 - nl)
                               + (Math.Abs(i + .5 - b.I - 1) > 2.6 || Math.Abs(j + .5 - b.J - 1) > 2.6 ? 3 : 0) + (InOtherRing(c, b) ? 3 : 0)
                               + (FolkNear != null ? FolkNear(i + .5, j + .5) : 0) * 1.5 + HensNear(b, i + .5, j + .5);
                    if (d < bd) { bd = d; best = c; }
                }
                if (best < 0) continue;
                On = true; B = b; Pc = best; Cs.Clear(); foreach (int c in cs) Cs.Add(c); Ca.Clear(); Ca.AddRange(ca);
                Px = best % land.W + .5; Pz = best / land.W + .5; Said = false; Out = 0; Pud = 0; Gt = 2; Wc = 8; Nc = 25; Launches++; List.Clear();
                double sx = Px, sz = Pz;
                if (Spot(out double ox, out double oz)) { sx = ox; sz = oz; }
                var S = new FarmPig { X = sx, Z = sz, St = "root", U = 0, Dur = 3, Sc = SOW, K = -1 };
                S.Rot = Rand() * 6.283; S.Ph = Rand() * 6;
                List.Add(S);
                for (int k = 0; k < N; k++)
                {
                    double a = S.Rot + Math.PI + (k - 2) * .45, r = .28 + .06 * (k % 2), x = S.X + Math.Sin(a) * r, z = S.Z + Math.Cos(a) * r;
                    if (!PigLand(x, z)) { x = S.X; z = S.Z; }
                    var h = new FarmPig { X = x, Z = z, Rot = S.Rot, St = "follow", U = 0, Tx = x, Tz = z, Sc = PIGLET, K = k };
                    h.Dur = 1 + Rand() * 2; h.Ph = Rand() * 6.283;
                    List.Add(h);
                }
                return true;
            }
            Why = "nosite"; return false;
        }

        // nbU(): from the view's centre toward the camera
        void ViewDir(out double ux, out double uz)
        {
            double cx = CamX(), cz = CamZ(), dx = (CamPX != null ? CamPX() : cx) - cx, dz = (CamPZ != null ? CamPZ() : cz + 1) - cz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            ux = dx / l; uz = dz / l;
        }

        // pgfSide(S): nursing, the belly faces the camera
        int SideOf(FarmPig S)
        {
            ViewDir(out double ux, out double uz);
            return Math.Cos(S.Rot) * ux - Math.Sin(S.Rot) * uz >= 0 ? 1 : -1;
        }

        // pgfNext(S)
        void Next(FarmPig S)
        {
            double r = Rand(); S.U = 0;
            if (r < .3 && S.Mud < .4 && Wc <= 0) { S.St = "toPud"; S.Tx = Px; S.Tz = Pz; return; }
            if (r < .5 && Nc <= 0) { S.St = "nurse"; S.Dur = 9; S.Side = SideOf(S); Nc = 50; Nurses++; return; }
            if (S.St != "walk" && r < .85 && Spot(out double x, out double z)) { S.St = "walk"; S.Tx = x; S.Tz = z; return; }
            S.St = "root"; S.Dur = 3 + Rand() * 3;
        }

        // turnTo(h, dx, dz, k)
        static void TurnTo(FarmPig h, double dx, double dz, double k)
        {
            double da = Math.Atan2(dx, dz) - h.Rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            h.Rot += da * Math.Min(1, k);
        }

        void Hide() { List.Clear(); Drawn = PuddleShown = false; }

        Berths room;
        // updatePigs211(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Drawn = PuddleShown = false;   // the drops wait (not drawn) while the pigs are away, as in the prototype
                if (!Want() || (Cool -= dt) > 0) return;
                Cool = Start(false) ? 30 : 20;
                return;
            }
            var b = B;
            bool alive = b != null && sites.List.Contains(b) && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)) && !lands.Hidden(Pc) && TerraMath.JsHypot(b.I + 1 - CamX(), b.J + 1 - CamZ()) < 25;
            if (Out == 0 && (!Want() || !alive)) { Out = .8; Why = !alive ? "home" : "want"; }
            if (Out != 0)
            {
                Out -= dt;
                if (Out <= 0) { On = false; Out = 0; Hide(); Cool = 25; return; }
            }
            double m = ReducedMotion ? 0 : 1; var S = List[0]; Wc -= dt; Nc -= dt; Pud = Out != 0 ? Math.Max(0, Out / .8) : Math.Min(1, Pud + dt * .5);
            // the sow
            S.U += dt; double lift = 0, pitch = 0, roll = 0, k = 0;
            if (S.St == "walk" || S.St == "toPud")
            {
                double dx = S.Tx - S.X, dz = S.Tz - S.Z, d = TerraMath.JsHypot(dx, dz);
                if (d < .04)
                {
                    if (S.St == "toPud") { S.St = "wallow"; S.U = 0; S.Side = Rand() < .5 ? -1 : 1; Wallows++; Wc = 70; Grunt(S); }
                    else Next(S);
                }
                else
                {
                    double sp = Math.Min(d, .22 * dt), nx = S.X + dx / d * sp, nz = S.Z + dz / d * sp;
                    if (PigLand(nx, nz)) { S.X = nx; S.Z = nz; TurnTo(S, dx, dz, dt * 2.5); lift = Math.Abs(Math.Sin(t * 7 + S.Ph)) * .008 * m; }
                    else Next(S);
                }
            }
            else if (S.St == "root")
            {
                pitch = .2 + .07 * Math.Sin(t * 5.5 + S.Ph) * m;
                if ((S.Sp -= dt) <= 0) { S.Sp = .6 + Rand() * .8; Splash(S.X + Math.Sin(S.Rot) * .31, S.Z + Math.Cos(S.Rot) * .31, 2, .45); Specks++; }
                if (S.U >= S.Dur) Next(S);
            }
            else if (S.St == "wallow")
            {
                double u = S.U;
                k = u < 1.2 ? TerraMath.SStep(0, 1, u / 1.2) : u < 6.7 ? 1 : u < 8 ? 1 - TerraMath.SStep(0, 1, (u - 6.7) / 1.3) : 0;
                roll = S.Side * (1.35 * k + (u > 1.2 && u < 6.7 ? .28 * Math.Sin((u - 1.2) * 2.4) * m : 0)); lift = .075 * k;
                if (u > 1 && u < 6.9)
                {
                    S.Mud = Math.Min(1, S.Mud + dt * .25);
                    if ((S.Sp -= dt) <= 0) { S.Sp = .18; Splash(S.X - Math.Cos(S.Rot) * .12 * S.Side, S.Z + Math.Sin(S.Rot) * .12 * S.Side, 3, .8); }
                    if ((S.Sn -= dt) <= 0) { S.Sn = .5 + Rand() * .4; if (Near(S)) this.Beep(190 + Rand() * 60, .12, .01, "triangle", 100); }
                }
                if (u >= 8 && u < 9)
                {
                    roll = .22 * Math.Sin(u * 38) * (9 - u) * m;
                    if ((S.Sp -= dt) <= 0) { S.Sp = .05; Splash(S.X, S.Z, 2, 1.1); }
                }
                if (u >= 9) { S.St = "root"; S.U = 0; S.Dur = 2 + Rand() * 2; Grunt(S); }
            }
            else if (S.St == "nurse")
            {
                double u = S.U;
                k = u < 1.2 ? TerraMath.SStep(0, 1, u / 1.2) : u > S.Dur - 1.3 ? 1 - TerraMath.SStep(0, 1, (u - S.Dur + 1.3) / 1.3) : 1;
                roll = S.Side * 1.35 * k; lift = .075 * k + (k >= 1 ? .003 * Math.Sin(t * 2.2) * m : 0);
                if (u >= S.Dur) { S.St = "root"; S.U = 0; S.Dur = 2; Grunt(S); }
            }
            if (S.St != "wallow") S.Mud = Math.Max(0, S.Mud - dt / 90);
            S.Lift = lift; S.Pitch = pitch; S.Roll = roll;
            if ((Gt -= dt) <= 0) { Gt = 3 + Rand() * 4; if (S.St != "nurse") Grunt(S); }
            // the piglets
            bool lying = S.St == "nurse" && S.U > 1 && S.U < S.Dur - 1.3, wal = S.St == "wallow" && S.U < 6.7;
            double fx = Math.Sin(S.Rot), fz = Math.Cos(S.Rot), rx = Math.Cos(S.Rot), rz = -Math.Sin(S.Rot);
            for (int q = 1; q < List.Count; q++)
            {
                var h = List[q]; h.U += dt; double gx = h.X, gz = h.Z, gsp = .5; string mode = "follow";
                if (lying) { mode = "nurse"; double zl = (h.K - 2) * .065 * S.Sc, xl = .054 * S.Side; gx = S.X + rx * xl + fx * zl; gz = S.Z + rz * xl + fz * zl; }
                else if (wal) { mode = "mud"; double a = h.K * 1.2566 + Launches; gx = Px + Math.Sin(a) * .27; gz = Pz + Math.Cos(a) * .2; gsp = .55; }
                else
                {
                    if (h.St == "nurse" || h.St == "mud") { h.St = "follow"; h.U = 0; h.Dur = 1 + Rand() * 2; }
                    if (h.St == "dash")
                    {
                        mode = "dash"; gx = h.Tx; gz = h.Tz; gsp = .95;
                        if (TerraMath.JsHypot(gx - h.X, gz - h.Z) < .04 || h.U > 3) { h.St = "follow"; h.U = 0; h.Dur = 1 + Rand() * 2; }
                    }
                    else
                    {
                        double a = S.Rot + Math.PI + (h.K - 2) * .38, r = .3 + .06 * h.K; gx = S.X + Math.Sin(a) * r; gz = S.Z + Math.Cos(a) * r;
                        if (TerraMath.JsHypot(gx - h.X, gz - h.Z) < .12)
                        {
                            gx = h.X; gz = h.Z; mode = "idle";
                            if (h.U > h.Dur)
                            {
                                if (Rand() < .35)
                                {
                                    double b2 = Rand() * 6.283, r2 = .3 + Rand() * .4, x = S.X + Math.Sin(b2) * r2, z = S.Z + Math.Cos(b2) * r2;
                                    if (PigLand(x, z)) { h.St = "dash"; h.Tx = x; h.Tz = z; if (Rand() < .5) Squeal(h); }
                                }
                                h.U = 0; h.Dur = 1 + Rand() * 2.5;
                            }
                        }
                    }
                }
                if (mode == "nurse" || mode == "mud") { if (h.St != mode) { h.St = mode; h.Said = false; } }
                double ddx = gx - h.X, ddz = gz - h.Z, dd = TerraMath.JsHypot(ddx, ddz), hl = 0, hp = 0, hr = 0;
                if (dd > .02)
                {
                    double st = Math.Min(dd, gsp * dt), nx = h.X + ddx / dd * st, nz = h.Z + ddz / dd * st;
                    if (mode == "nurse" || PigLand(nx, nz)) { h.X = nx; h.Z = nz; }
                    else if (h.St == "dash") { h.St = "follow"; h.U = 0; }
                    TurnTo(h, ddx, ddz, dt * 8); hl = Math.Abs(Math.Sin(t * 16 + h.Ph)) * .014 * m;
                }
                else if (mode == "nurse")
                {
                    TurnTo(h, -rx * S.Side, -rz * S.Side, dt * 6); hp = .12 + .06 * Math.Sin(t * 17 + h.Ph) * m; hr = .05 * Math.Sin(t * 11 + h.Ph) * m;
                    if (Rand() < dt * .12) Squeal(h);
                }
                else if (mode == "mud")
                {
                    TurnTo(h, Px - h.X, Pz - h.Z, dt * 6); hl = .035 * Math.Abs(Math.Sin(t * 8 + h.Ph)) * m; h.Mud = Math.Min(.8, h.Mud + dt * .2);
                    if ((h.Sp -= dt) <= 0) { h.Sp = .4 + Rand() * .3; Splash(h.X + Math.Sin(h.Rot) * .08, h.Z + Math.Cos(h.Rot) * .08, 1, .6); }
                    if (!h.Said) { h.Said = true; if (Rand() < .6) Squeal(h); }
                }
                else if (mode == "idle") hp = .25 * (Math.Sin(t * 3 + h.Ph) > .2 ? 1 : 0) * (m != 0 ? m : .6);
                if (mode != "mud") h.Mud = Math.Max(0, h.Mud - dt / 90);
                h.Lift = hl; h.Pitch = hp; h.Roll = hr;
            }
            if (!Said && S.Grow > .9 && NearCam(Guide.CellAt(land, S.X, S.Z)))
            {
                Said = true; double now = Clock != null ? Clock() : 0;
                bool first = ChronOnce != null && ChronOnce(CHRON);
                if (first || ToastT == 0 || now - ToastT > 300) { ToastT = now; Toast?.Invoke(SAY, 3.2f); }
            }
            room ??= new Berths(land, N + 1, .21, .085);
            foreach (var h in List) { double gx = h.X, gz = h.Z; bool calm = h.K >= 0 ? h.St != "nurse" : S.St != "nurse" && S.St != "wallow"; room.At(h.K + 1, ref gx, ref gz, h.Rot, calm, h.K >= 0, h.Sc / PIGLET); h.Dx = gx - h.X; h.Dz = gz - h.Z; }
            room.Part(dt);
            foreach (var h in List) h.Grow = Out != 0 ? Math.Max(0, Out / .8) : Math.Min(1, h.Grow + dt * 1.2);
            Drawn = true; PuddleShown = Pud > 0; PuddleRy = TerraMath.Hash(Pc % land.W, Pc / land.W) * 6.283;
            UpdateDrops(dt);
        }

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // the mud drops fly and fall to the ground, then shrink away
        void UpdateDrops(double dt)
        {
            foreach (var p in Drops)
            {
                if (p.A >= p.L) continue;
                p.A += dt;
                if (p.Y > p.G) { p.Vy -= 4.5 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y = Math.Max(p.G, p.Y + p.Vy * dt); }
            }
        }

        // a drop's size now
        public static double DropScale(MudDrop p) => Math.Max(.01, p.S * Math.Min(1, (p.L - p.A) * 4));

        // a pig's colour: white lerped toward the mud's tint by .85 × its mud
        public static void Tint(FarmPig h, out double r, out double g, out double bl)
        {
            double k = Math.Min(1, h.Mud) * .85;
            r = 1 + (MUD_TINT[0] - 1) * k; g = 1 + (MUD_TINT[1] - 1) * k; bl = 1 + (MUD_TINT[2] - 1) * k;
        }
    }
}
