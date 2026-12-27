// The red deer rut (step U536), the prototype's updateRut202 (GON, gonOk, gonStart): in autumn (no seasons in the game: any time),
// before late evening (eve under .85), in the meadow or rock look, not in rain or a storm over .3, the camera within 44, two stags
// meet on a forest edge near the view (up to four bear spots, brSpot: a region cell within 3 with two trees or more within 2; the
// arena centre .9 toward the camera with twelve ring points at 1 on free land at one height, nothing tall toward the camera from it
// and from both fighting places, on screen; the nearest to the view; no bear, boar or badger near, not by the fox cubs' den, no
// resident within 4). They come out of the forest fading in, bellow in turn, walk side by side three legs, face each other, lunge
// (antlers clack) and push, part, bellow again, two or three bouts; then the loser trots off into the forest and the winner bellows
// and walks after it, both fading. A walking resident within 3 (any within 2), the bear within 3.5 or a boar within 2.2 make them
// flee; after 60 s or once the weather turns they go. 20 s after the start, then 160 to 260 s after each rut; 20 s when there is no
// place. The first clash near the view goes into the chronicle, with a message. Looks only: the bellows and clacks are not ported
// (their random draws are), nothing is saved. The stags reuse the deer and antler meshes, given as three.js matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class RutStag
    {
        public int K, Sg;
        public double X, Z, Ry, Vis, Lift, Tp, Tr, Pitch, Rear, Roll, Troll, Hp, Ph, Bt, Sx, Sz, Ex, Ez;
        public bool Mv, Bt0;
    }

    public sealed class DeerRut : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "rut1";          // «Осенью на лесной опушке впервые бились олени»
        public const string SAY = "На опушке сошлись в схватке два оленя";
        public Func<double> Rand;                    // Math.random
        public Func<double> Eve, WetK;               // eve; weather.k in rain or a storm, else 0
        public Func<bool> Season;                    // autumn sp .05–.75, winter under .3, the meadow or rock look (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamPX = () => 0, CamPZ = () => 0;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<double, double, double, bool> FolkNear;      // a resident within r
        public Func<double, double, bool> Scare;     // a walking resident within 3 or any within 2
        public Func<double, double, double, bool> BearAt, BoarAt, HorseAt, BadgerAt;   // out and within r
        public Func<double, double, bool> FoxDen;    // the fox cubs' den within 6
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // GON
        public string St = "off", Why = "";
        public double Cool = 50, Cx, Cz, Ax = 1, Az, Ux, Uz = 1, U, Dur = 1, Life, Chk, Ct;
        public int C = -1, N, Clashes, Bells, Round, Goal = 2, Win = -1, Leg, Bk;
        public bool Said;
        public RutStag[] S = new RutStag[0];
        public int Count;                            // gonBody.count: stags drawn (M)
        public readonly double[][] M = { new double[16], new double[16] };
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Bear bear;

        public DeerRut(LandShape land, Lands lands, Construction sites, Bear bear, int seed = 202)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.bear = bear;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        bool NearCam(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // gonOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .85 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 44;

        // woodsN(c): trees within 2
        int WoodsN(int c)
        {
            int i = c % land.W, j = c / land.W, n = 0;
            for (int y = j - 2; y <= j + 2; y++)
                for (int x = i - 2; x <= i + 2; x++)
                    if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) n++;
            return n;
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

        // gonPt(d, o)
        void Pt(double d, double o, out double x, out double z) { x = Cx + Ax * d + Ux * o; z = Cz + Az * d + Uz * o; }

        // gonStart()
        public bool Start()
        {
            Why = "";
            if (!Ok()) { Why = "notok"; return false; }
            bool found = false; int bc = 0; double bx = 0, bz = 0, bux = 0, buz = 0, bsc = 0;
            for (int k = 0; k < 4 && !found; k++)
            {
                int c0 = bear.Spot(Rand, out List<int> region);
                if (c0 < 0) { Why = "spot"; return false; }
                int i0 = c0 % land.W, j0 = c0 / land.W;
                foreach (int c in region)
                {
                    int i = c % land.W, j = c / land.W;
                    if (Hyp(i - i0, j - j0) > 3 || WoodsN(c) < 2) continue;
                    int h = land.Heights[c];
                    double vx = CamPX() - i - .5, vz = CamPZ() - j - .5, vl = Hyp(vx, vz);
                    if (vl == 0) vl = 1;
                    double ux = vx / vl, uz = vz / vl, cx = i + .5 + ux * .9, cz = j + .5 + uz * .9;
                    bool ok = Cell(CellAt(cx, cz), h);
                    for (int q = 0; q < 12 && ok; q++) { double b = q / 12.0 * 6.283; if (!Cell(CellAt(cx + Math.Sin(b), cz + Math.Cos(b)), h)) ok = false; }
                    if (!ok) continue;
                    if (!Seen(cx, cz, ux, uz) || !Seen(cx + uz * .75, cz - ux * .75, ux, uz) || !Seen(cx - uz * .75, cz + ux * .75, ux, uz)) continue;
                    if (Project != null)
                    {
                        var v = Project(cx, LandShape.LevelY(h) + .4, cz);
                        if (v[2] >= 1 || Math.Abs(v[0]) > .8 || Math.Abs(v[1]) > .8) continue;
                    }
                    double sc = Hyp(cx - CamX(), cz - CamZ());
                    if (!found || sc < bsc) { found = true; bc = c; bx = cx; bz = cz; bux = ux; buz = uz; bsc = sc; }
                }
            }
            if (!found) { Why = "site"; return false; }
            string bw = Beast(bx, bz, 7, 6, 5, 3);
            if (bw != "") { Why = bw; return false; }
            if (FoxDen != null && FoxDen(bx, bz)) { Why = "fox"; return false; }
            if (FolkNear != null && FolkNear(bx, bz, 4)) { Why = "folk"; return false; }
            St = "in"; C = bc; Cx = bx; Cz = bz; Ux = bux; Uz = buz; Ax = buz; Az = -bux; U = 0; Dur = 20; Life = 0; Said = false; Clashes = 0; Bells = 0; Round = 0;
            Goal = 2 + (Rand() < .4 ? 1 : 0); Chk = .4; Ct = 0; Win = -1; Leg = 0; Bk = 0;
            S = new RutStag[2];
            for (int k = 0; k < 2; k++)
            {
                int sg = k == 1 ? 1 : -1; Pt(sg * 1.3, -2.2, out double px, out double pz);
                S[k] = new RutStag { K = k, Sg = sg, X = px, Z = pz, Ph = Rand() * 6 };
            }
            N++; return true;
        }

        // gonMove(s, dt, tx, tz, sp, face): true when there
        bool Move(RutStag s, double dt, double tx, double tz, double sp, bool face = true)
        {
            double dx = tx - s.X, dz = tz - s.Z, d = Hyp(dx, dz);
            if (d < .02) return true;
            double st = Math.Min(d, sp * dt); s.X += dx / d * st; s.Z += dz / d * st; s.Mv = true;
            if (face) { double da = Math.Atan2(dx, dz) - s.Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); s.Ry += da * Math.Min(1, dt * 5); }
            return d - st < .02;
        }

        // gonFace(s, dt, a)
        static void Face(RutStag s, double dt, double a) { double da = a - s.Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); s.Ry += da * Math.Min(1, dt * 5); }

        // gonBell(s, near)
        void Bell(RutStag s) { s.Bt = 1.2; Bells++; if (NearCam(C) && CamDist() < 40) { this.Beep(150, .95, .03, "sawtooth", 92); this.Beep(300, .75, .012, "sawtooth", 170, .05); } }

        // gonClack(near): the antlers
        void Clack(bool near) { if (near) { this.Beep(1450, .035, .018, "square", 900); this.Beep(980, .05, .014, "square", 620, .05); } }

        // gonEnd(flee)
        void End(bool flee)
        {
            St = flee ? "flee" : "end"; U = 0; Win = Rand() < .5 ? 0 : 1;
            foreach (var s in S) { Pt(s.Sg * .9, -2.8, out double ex, out double ez); s.Ex = ex; s.Ez = ez; s.Bt = 0; }
        }

        void FaceOther(RutStag s, double dt) { var o = S[1 - s.K]; Face(s, dt, Math.Atan2(o.X - s.X, o.Z - s.Z)); }

        // updateRut202(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Count = 0;
                if ((Cool -= dt) > 0) return;
                Cool = 20;
                if (!Start()) return;
            }
            bool near = NearCam(C) && CamDist() < 40;
            U += dt; Life += dt;
            double e = Math.Min(1, U / Dur), k = e * e * (3 - 2 * e);
            foreach (var s in S) { s.Mv = false; s.Tp = 0; s.Tr = 0; s.Troll = 0; if (s.Bt > 0) { s.Bt -= dt; s.Tr = .2; s.Tp = -.12; } }
            bool fighting = St != "end" && St != "flee";
            if (fighting && (Chk -= dt) <= 0)
            {
                Chk = .4; string bw;
                if (Scare != null && Scare(Cx, Cz)) { Why = "folk"; End(true); }
                else if ((bw = Beast(Cx, Cz, 3.5, 2.2, 1.3, 0)) != "") { Why = bw; End(true); }
                else if (!Ok() || Life > 60) { Why = Life > 60 ? "time" : "notok"; End(false); }
            }
            if (St == "in")
            {
                bool all = true;
                foreach (var s in S) { s.Vis = Math.Min(1, s.Vis + dt * .7); Pt(s.Sg * .75, 0, out double px, out double pz); if (!Move(s, dt, px, pz, .55)) all = false; }
                if (all) { St = "bell"; U = 0; Dur = 3.4; }
            }
            else if (St == "bell" || St == "bell1")
            {
                foreach (var s in S) FaceOther(s, dt * .6);
                if (St == "bell") { if (Bk == 0 && U > .2) { Bk = 1; Bell(S[0]); } if (Bk == 1 && U > 1.8) { Bk = 2; Bell(S[1]); } }
                else if (Bk == 0 && U > .1) { Bk = 1; Bell(S[Rand() < .5 ? 0 : 1]); }
                if (e >= 1) { Bk = 0; if (St == "bell") { St = "par"; Leg = 0; U = 0; Dur = 30; } else { St = "face"; U = 0; Dur = 1.1; } }
            }
            else if (St == "par")
            {
                double L = Leg == 0 ? -.6 : Leg == 1 ? .6 : -.1; bool all = true;
                foreach (var s in S) { Pt(L, s.Sg * .26, out double px, out double pz); if (!Move(s, dt, px, pz, .42)) all = false; }
                if (all) { Leg++; if (Leg >= 3) { St = "face"; U = 0; Dur = 1.2; } }
            }
            else if (St == "face")
            {
                foreach (var s in S) { Pt(s.Sg * .48, 0, out double px, out double pz); Move(s, dt, px, pz, .5, false); Face(s, dt * 1.6, Math.Atan2(-Ax * s.Sg, -Az * s.Sg)); s.Tp = .25 * k; }
                if (e >= 1) { St = "lunge"; U = 0; Dur = .35; foreach (var s in S) { s.Sx = s.X; s.Sz = s.Z; } }
            }
            else if (St == "lunge")
            {
                foreach (var s in S) { Pt(s.Sg * .24, 0, out double px, out double pz); s.X = s.Sx + (px - s.Sx) * k; s.Z = s.Sz + (pz - s.Sz) * k; s.Tp = .45; s.Ry = Math.Atan2(-Ax * s.Sg, -Az * s.Sg); }
                if (e >= 1) { Clack(near); Clashes++; St = "push"; U = 0; Dur = 3 + Rand() * 1.5; Ct = .5; }
            }
            else if (St == "push")
            {
                double mm = Math.Sin(U * 1.7) * .14;
                foreach (var s in S)
                {
                    Pt(mm + s.Sg * .24, 0, out double px, out double pz);
                    s.X += (px - s.X) * Math.Min(1, dt * 10); s.Z += (pz - s.Z) * Math.Min(1, dt * 10);
                    s.Tp = .45 + .06 * Math.Sin(U * 7 + s.K * 2); s.Troll = s.Sg * Math.Sin(U * 5) * .12; s.Mv = true;
                }
                if ((Ct -= dt) <= 0) { Ct = .5 + Rand() * .4; Clack(near); }
                if (e >= 1) { St = "part"; U = 0; Dur = .9; foreach (var s in S) { s.Sx = s.X; s.Sz = s.Z; } }
            }
            else if (St == "part")
            {
                foreach (var s in S) { Pt(s.Sg * .62, 0, out double px, out double pz); s.X = s.Sx + (px - s.Sx) * k; s.Z = s.Sz + (pz - s.Sz) * k; s.Tp = .45 * (1 - k); }
                if (e >= 1) { Round++; if (Round >= Goal) { Why = "done"; End(false); } else { St = "bell1"; U = 0; Dur = 1.8; Bk = 0; } }
            }
            else
            {
                bool flee = St == "flee"; double vis = 0;
                foreach (var s in S)
                {
                    bool lose = flee || s.K != Win; double sp = lose ? 1.3 : .45, wait = flee ? 0 : lose ? .3 : 1.6;
                    if (!lose && U < 1.5 && !s.Bt0) { s.Bt0 = true; Bell(s); }
                    if (U > wait)
                    {
                        Move(s, dt, s.Ex, s.Ez, sp);
                        if (lose && s.Mv) { s.Hp += dt * 3.2; s.Lift = Math.Abs(Math.Sin(s.Hp * Math.PI)) * .12; }
                        if (U > wait + (lose ? .7 : 1.8)) s.Vis = Math.Max(0, s.Vis - dt * .9);
                    }
                    vis += s.Vis;
                }
                if (vis <= 0) { St = "off"; Cool = 160 + Rand() * 100; Count = 0; foreach (var s in S) s.Bt0 = false; return; }
            }
            if (!Said && near && Clashes > 0)
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
            int n = 0;
            foreach (var s in S)
            {
                if (!s.Mv || St != "end" && St != "flee") s.Lift *= Math.Max(0, 1 - dt * 8);
                s.Pitch += (s.Tp - s.Pitch) * Math.Min(1, dt * 8); s.Rear += (s.Tr - s.Rear) * Math.Min(1, dt * 6); s.Roll += (s.Troll - s.Roll) * Math.Min(1, dt * 8);
                if (s.Vis <= .01) continue;
                double bob = s.Mv && St != "push" ? Math.Abs(Math.Sin(t * 7 + s.Ph)) * .01 : 0, sc = .85 * Math.Max(.01, s.Vis);
                double c = Math.Cos(s.Ry), d = Math.Sin(s.Ry);
                var m = new[] { c * sc, 0, -d * sc, 0, 0, sc, 0, 0, d * sc, 0, c * sc, 0, s.X, land.Underfoot(s.X, s.Z) + s.Lift + bob, s.Z, 1 };
                if (s.Rear > .001) m = Mul(Mul(Mul(m, Tr(0, 0, -.12)), Rx(-s.Rear)), Tr(0, 0, .12));
                if (Math.Abs(s.Pitch) > .001) m = Mul(Mul(Mul(m, Tr(0, .34, -.05)), Rx(s.Pitch)), Tr(0, -.34, .05));
                if (Math.Abs(s.Roll) > .001) m = Mul(m, Rz(s.Roll));
                Array.Copy(m, M[n], 16); n++;
            }
            Count = n;
        }

        // three.js matrices, column by column
        static double[] Mul(double[] a, double[] b)
        {
            var r = new double[16];
            for (int j = 0; j < 4; j++)
                for (int i = 0; i < 4; i++)
                {
                    double v = 0;
                    for (int q = 0; q < 4; q++) v += a[q * 4 + i] * b[j * 4 + q];
                    r[j * 4 + i] = v;
                }
            return r;
        }
        static double[] Tr(double x, double y, double z) => new double[] { 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, x, y, z, 1 };
        static double[] Rx(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { 1, 0, 0, 0, 0, c, s, 0, 0, -s, c, 0, 0, 0, 0, 1 }; }
        static double[] Rz(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { c, s, 0, 0, -s, c, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1 }; }
    }
}
