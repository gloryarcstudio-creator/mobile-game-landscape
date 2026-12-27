// The chipmunk (step U232), the prototype's updateChip253, looks only: in late summer (the summer phase .5 on), by day (eve under
// .6), no storm, no rain over .3, not the jungle, sand or snow look, the camera within 32: 25 s in (counted only while it may; 70
// to 130 s after a visit, 12 after a failed try) a free cell within 7 of the view (open level ground, no path, water or shore,
// nobody within 2.5), on the screen, next to a tree of the same height (the far side scores best); houses, trees, objects and horses
// toward the camera score badly. The stump stands .2 toward the tree, the burrow .62 to one side across the screen, both and the run
// between level within .03. The props grow .8 s, then up to 3 trips: out of the hole (looks round), run to the stump, jump up, sit
// up (two chips; the chronicle and a message the first time near the view), stuff 3 or 4 of the 8 seeds into its cheeks (lean, a
// seed flies to the mouth, the cheeks puff a share each), look, jump down, run home, dive in, 2.5 to 4 s under. A resident within
// 1.3 of it or 1.1 of the stump, leaving the mood or 90 s: three alarm chips and it dashes home; no seeds left or 3 trips: the props
// shrink, done. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Chipmunk : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "chip1";        // «У опушки впервые показался бурундук»
        public const string CHIP_T = "Бурундук на пне: набивает щёки семечками";
        public const double SC = 1.8;               // BRD_SC
        public static readonly double[][] SL = { new[] { .045, 0 }, new[] { .062, .026 }, new[] { .062, -.024 }, new[] { .08, .004 }, new[] { .036, .032 }, new[] { .034, -.03 }, new[] { .086, -.022 }, new[] { .082, .03 } };   // BRD_SL
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late summer or autumn, no snow cover, not the jungle, sand or snow look
        public Func<double> Eve;                    // eve
        public Func<bool> Storm = () => false;      // weather.cur 'storm'
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<List<double[]>> Horses;         // the horses' x, z (hrs)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // BRD
        public bool On, Said;
        public string St = "off";
        public double Cool = 25, U, Dur = 1, X, Y, Z, Sx, Sy, Sz, Tx, Ty, Tz, Arc, Rot, R0, Ck, Ck0, Cx, Cy, Cz, Hx, Hy, Hz, Bx, Bz, Fx, Fz = 1, Ry, G, Life;
        public int N, Trips, Eaten, Got, Per = 3, Left, Slot = -1, Flee;
        public readonly bool[] Seeds = new bool[8];
        // drawn: the stump and the burrow while PropsOn at StumpAt and HoleAt [x, y, z (warped), turn, size]; NSeeds seeds at SeedAt
        // [x, y, z, turn, size]; the chipmunk while Shown at BodyAt [x, y, z (warped, with the hop), pitch, turn (YXZ)], size SC, its
        // head turned HeadE [x, y] (XYZ) at (0, .045, .064) on it, the cheeks puffed CheekS, the tail at TailAt [x, y, z, pitch, turn
        // (YXZ)], size SC
        public bool PropsOn, Shown;
        public int NSeeds;
        public double CheekS;
        public readonly double[] StumpAt = new double[5], HoleAt = new double[5], BodyAt = new double[5], HeadE = new double[2], TailAt = new double[5];
        public readonly double[][] SeedAt = new double[9][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Chipmunk(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 253)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 9; k++) SeedAt[k] = new double[5];
        }

        // brdOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .6 && !Storm() && !((RainK != null ? RainK() : 0) > .3) && CamDist() < 32;

        // brdCell(c): freeGround58, no path, water or shore
        bool Cell(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
                            && !lands.Hidden(c) && land.Path[c] == 0 && !sites.WaterAt(c) && !folk.IsShore(c);

        // brdLevel(x, z, y, r): six points round x, z within .03 of y
        bool Level(double x, double z, double y, double r)
        {
            for (double a = 0; a < 6.28; a += 1.05) if (Math.Abs(land.StandY(x + Math.Sin(a) * r, z + Math.Cos(a) * r) - y) > .03) return false;
            return true;
        }

        // brdAng(a, b, k): from a toward b the short way round, k of it
        static double Ang(double a, double b, double k) { double d = ((b - a + Math.PI) % (2 * Math.PI) + 2 * Math.PI) % (2 * Math.PI) - Math.PI; return a + d * k; }

        // brdStart(false)
        bool Start()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, p0 = -u1, p1 = u0, bs = 0, bsx = 0, bsz = 0, bsy = 0, bside = 0;
            bool found = false;
            var hrs = Horses != null ? Horses() : null;
            for (int j = cj - 7; j <= cj + 7; j++)
                for (int i = ci - 7; i <= ci + 7; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Cell(c) || folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2.5)) continue;
                    double cx = i + .5, cz = j + .5;
                    var v = Project(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                    bool has = false; double bk = 0; int bdi = 0, bdj = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                        {
                            if (di == 0 && dj == 0 || !land.Inb(i + di, j + dj)) continue;
                            int t = land.Idx(i + di, j + dj);
                            if (land.Obj[t] != Flora.T_TREE || land.Heights[t] != land.Heights[c] || lands.Hidden(t)) continue;
                            double k = (di * u0 + dj * u1) / TerraMath.JsHypot(di, dj);
                            if (!has || k < bk) { has = true; bk = k; bdi = di; bdj = dj; }
                        }
                    if (!has) continue;
                    double bl = TerraMath.JsHypot(bdi, bdj), sx = cx + bdi / bl * .2, sz = cz + bdj / bl * .2, sy = land.StandY(sx, sz);
                    if (Guide.CellAt(land, sx, sz) != c || !Level(sx, sz, sy, .15)) continue;
                    double side = 0;
                    foreach (double sd in Rand() < .5 ? new double[] { 1, -1 } : new double[] { -1, 1 })
                    {
                        double hx = sx + p0 * .62 * sd + u0 * .12, hz = sz + p1 * .62 * sd + u1 * .12; int hc = Guide.CellAt(land, hx, hz);
                        if (!Cell(hc) || land.Heights[hc] != land.Heights[c] || Math.Abs(land.StandY(hx, hz) - sy) > .03 || !Level(hx, hz, sy, .1)) continue;
                        bool ok = true;
                        for (int q = 1; q < 5; q++)
                        {
                            double x = sx + (hx - sx) * q / 5, z = sz + (hz - sz) * q / 5; int qc = Guide.CellAt(land, x, z);
                            if (Math.Abs(land.StandY(x, z) - sy) > .03 || !Cell(qc)) { ok = false; break; }
                        }
                        if (ok) { side = sd; break; }
                    }
                    if (side == 0) continue;
                    double sc = bk * 2 + TerraMath.JsHypot(cx - CamX(), cz - CamZ()) * .3 + Rand() * 1.5;
                    for (double st = .6; st <= 2.6; st += .5)
                    {
                        int q = Guide.CellAt(land, sx + u0 * st, sz + u1 * st);
                        if (land.Bld[q] != 0) sc += 6; else if (land.Obj[q] == Flora.T_TREE) sc += 2.5; else if (land.Obj[q] != 0) sc += 1.5;
                    }
                    if (hrs != null)
                        foreach (var h in hrs)
                            for (double st = 0; st <= 2.6; st += .45)
                                if (TerraMath.JsHypot(h[0] - sx - u0 * st, h[1] - sz - u1 * st) < .8) { sc += 8; break; }
                    if (!found || sc < bs) { found = true; bs = sc; bsx = sx; bsz = sz; bsy = sy; bside = side; }
                }
            if (!found) return false;
            double ohx = bsx + p0 * .62 * bside + u0 * .12, ohz = bsz + p1 * .62 * bside + u1 * .12;
            double fx = -p0 * bside * .8 + u0 * .6, fz = -p1 * bside * .8 + u1 * .6, fl = TerraMath.JsHypot(fx, fz); fx /= fl; fz /= fl;
            double bd = TerraMath.JsHypot(bsx - ohx, bsz - ohz), ohy = land.StandY(ohx, ohz);
            On = true; St = "grow"; U = 0; Dur = .8; Cx = bsx; Cy = bsy; Cz = bsz; Hx = ohx; Hy = ohy; Hz = ohz;
            Bx = bsx + (ohx - bsx) / bd * .19; Bz = bsz + (ohz - bsz) / bd * .19; Fx = fx; Fz = fz; Ry = Rand() * 6.283;
            G = 0; Trips = Eaten = Got = 0; Left = 8; for (int q = 0; q < 8; q++) Seeds[q] = true; Ck = Ck0 = 0; Slot = -1; Life = 0; Said = false; Flee = 0;
            X = ohx; Y = ohy - .2; Z = ohz; Rot = Math.Atan2(bsx - ohx, bsz - ohz);
            N++;
            return true;
        }

        // brdSt(st, dur)
        void SetSt(string st, double dur) { St = st; U = 0; Dur = dur; }

        // brdSeg(st, dur, tx, ty, tz, arc)
        void Seg(string st, double dur, double tx, double ty, double tz, double arc = 0) { St = st; U = 0; Dur = dur; Sx = X; Sy = Y; Sz = Z; Tx = tx; Ty = ty; Tz = tz; Arc = arc; R0 = Rot; }

        // brdNext()
        void Next()
        {
            if (Got < Per && Left > 0)
            {
                int b = -1;
                for (int q = 0; q < 8; q++) if (Seeds[q] && (b < 0 || Rand() < .35)) b = q;
                Slot = b; SetSt("stuff", 1);
            }
            else SetSt("look", .9);
        }

        // brdChip(near, n, d0): «чип-чип»
        void Chip(bool near, int n, double d0) { if (near) for (int q = 0; q < n; q++) this.Beep(2950 - q * 60, .045, .011, "sine", 2550, d0 + q * .16); }

        // brdFlee(near)
        void DoFlee(bool near)
        {
            if (Flee != 0) return;
            Flee = 1; Chip(near, 3, 0);
            if (St == "sit" || St == "stuff" || St == "look" || St == "jump") Seg("down", .28, Bx, land.StandY(Bx, Bz), Bz, .05);
            else if (St == "out" || St == "run") Seg("home", TerraMath.JsHypot(Hx - X, Hz - Z) / 1.6 + .05, Hx, Hy, Hz);
        }

        void Hide() { PropsOn = Shown = false; NSeeds = 0; }

        // updateChip253(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if (PropsOn) Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 70 + Rand() * 60 : 12;
                return;
            }
            bool near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 10 && CamDist() < 30;
            double m = ReducedMotion ? 0 : 1;
            Life += dt;
            bool vis = St != "grow" && St != "under" && St != "gone";
            if (vis && St != "in" && St != "home" && Flee == 0 && (!Ok() || Life > 90 || folk.People.Exists(f => Math.Abs(f.X - X) + Math.Abs(f.Z - Z) < 1.3 || Math.Abs(f.X - Cx) + Math.Abs(f.Z - Cz) < 1.1))) DoFlee(near);
            U += dt;
            double e = Math.Min(1, U / Dur), top = Cy + .1535, pitch = 0, hop = 0, hp = 0, hyw = 0, tail = -.3;
            if (St == "grow") { G = e; if (e >= 1) SetSt("under", .8 + Rand()); }
            else if (St == "under")
            {
                if (e >= 1)
                {
                    if (Flee != 0 || Left <= 0 || Trips >= 3 || !Ok()) SetSt("gone", 1);
                    else { Ck = Ck0 = 0; X = Hx; Z = Hz; Y = Hy - .09; Rot = Math.Atan2(Bx - Hx, Bz - Hz); SetSt("out", 1.4); }
                }
            }
            else if (St == "out")
            {
                X = Hx; Z = Hz; Y = Hy - .09 * (1 - TerraMath.SStep(0, .35, e)); pitch = -1.1 * (1 - TerraMath.SStep(.75, 1, e)); tail = -.2;
                hyw = e > .35 && e < .8 ? Math.Sin((e - .35) / .45 * Math.PI * 2) * .6 * m : 0;
                if (e >= 1) Seg("run", TerraMath.JsHypot(Bx - Hx, Bz - Hz) / .95, Bx, land.StandY(Bx, Bz), Bz);
            }
            else if (St == "run" || St == "home")
            {
                Move(e); Y = land.StandY(X, Z);
                if (TerraMath.JsHypot(Tx - Sx, Tz - Sz) > .01) Rot = Math.Atan2(Tx - Sx, Tz - Sz);
                hop = Math.Abs(Math.Sin(U * Math.PI * 7)) * .012 * (m != 0 ? m : .3); pitch = .12 * Math.Sin(U * Math.PI * 14) * m; tail = -.15 + .1 * Math.Sin(U * 20) * m;
                if (e >= 1) { if (St == "run") Seg("jump", .34, Cx - Fx * .035, top, Cz - Fz * .035, .07); else SetSt("in", .5); }
            }
            else if (St == "jump" || St == "down")
            {
                Move(e); double a = Math.Atan2(Tx - Sx, Tz - Sz);
                if (St == "jump") { Rot = Ang(a, Math.Atan2(Fx, Fz), TerraMath.SStep(.3, 1, e)); pitch = -.5 * Math.Sin(Math.PI * e); }
                else { Rot = Ang(R0, a, TerraMath.SStep(0, .3, e)); pitch = .4 * Math.Sin(Math.PI * e); }
                tail = -.6;
                if (e >= 1)
                {
                    if (St == "jump")
                    {
                        Rot = Math.Atan2(Fx, Fz); Trips++; Got = 0; Per = 3 + (Rand() < .5 ? 1 : 0); SetSt("sit", 1.3); Chip(near, 2, .1);
                        if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(CHIP_T, 3.2f); }
                    }
                    else Seg("home", TerraMath.JsHypot(Hx - X, Hz - Z) / (Flee != 0 ? 1.6 : .85) + .05, Hx, Hy, Hz);
                }
            }
            else if (St == "sit")
            {
                Y = top; pitch = -1.2 * TerraMath.SStep(0, .25, e); hyw = Math.Sin(e * Math.PI * 2) * .55 * m; hp = -.1; tail = -1.2 + .12 * Math.Sin(U * 6) * m;
                if (e >= 1) Next();
            }
            else if (St == "stuff")
            {
                Y = top; double lean = TerraMath.SStep(0, .3, e) * (1 - TerraMath.SStep(.3, .55, e));
                pitch = -1.2 + .65 * lean; hp = .75 * lean - .1; tail = -1.2 + .1 * Math.Sin(U * 6) * m;
                if (e >= .3 && Slot >= 0 && Seeds[Slot]) { Seeds[Slot] = false; Left--; if (near) this.Beep(1900, .015, .004, "square", 1500); }
                if (e > .6 && e < .85) hyw = Math.Sin(U * 40) * .12 * m;
                Ck = Math.Min(1, Ck0 + TerraMath.SStep(.6, .9, e) / Per);
                if (e >= 1) { Ck0 = Ck; Eaten++; Got++; Next(); }
            }
            else if (St == "look")
            {
                Y = top; pitch = -1.2; hyw = Math.Sin(e * Math.PI * 2 + 1) * .5 * m; tail = -1.2 + .12 * Math.Sin(U * 6) * m;
                if (e >= 1) Seg("down", .3, Bx, land.StandY(Bx, Bz), Bz, .05);
            }
            else if (St == "in")
            {
                X = Hx; Z = Hz; Y = Hy - .11 * TerraMath.SStep(.2, 1, e); pitch = .7 * TerraMath.SStep(0, .4, e); tail = -.2 - .8 * e;
                if (e >= 1) SetSt("under", Flee != 0 ? 1.5 : 2.5 + Rand() * 1.5);
            }
            else if (St == "gone") { G = 1 - e; if (e >= 1) { On = false; St = "off"; Hide(); return; } }
            // draw: the stump, the burrow, the seeds, the chipmunk (body, head, cheeks, tail)
            double gs = TerraMath.SStep(0, 1, G);
            PropsOn = gs > .01;
            if (PropsOn)
            {
                StumpAt[0] = Cx + TerraMath.Wdx(Cx, Cz); StumpAt[1] = Cy; StumpAt[2] = Cz + TerraMath.Wdz(Cx, Cz); StumpAt[3] = Ry; StumpAt[4] = gs;
                HoleAt[0] = Hx + TerraMath.Wdx(Hx, Hz); HoleAt[1] = Hy; HoleAt[2] = Hz + TerraMath.Wdz(Hx, Hz); HoleAt[3] = Ry; HoleAt[4] = gs;
            }
            int n = 0;
            if (PropsOn)
                for (int q = 0; q < 8; q++)
                {
                    if (!Seeds[q]) continue;
                    var sl = SL[q]; double x = Cx + Fx * sl[0] - Fz * sl[1], z = Cz + Fz * sl[0] + Fx * sl[1];
                    var o = SeedAt[n++]; o[0] = x + TerraMath.Wdx(x, z); o[1] = Cy + .1535 * gs; o[2] = z + TerraMath.Wdz(x, z); o[3] = q * 1.9; o[4] = gs;
                }
            Shown = vis;   // as the state was when the frame began
            if (Shown)
            {
                double bx = X + TerraMath.Wdx(X, Z), by = Y + hop, bz = Z + TerraMath.Wdz(X, Z);
                BodyAt[0] = bx; BodyAt[1] = by; BodyAt[2] = bz; BodyAt[3] = pitch; BodyAt[4] = Rot;
                HeadE[0] = -pitch * .8 + hp; HeadE[1] = hyw;
                CheekS = .55 + 1.05 * Ck;
                // the body's turn (three.js YXZ: Rot about y, then pitch about x, no roll)
                double ca = Math.Cos(pitch), sa = Math.Sin(pitch), cc = Math.Cos(Rot), sd = Math.Sin(Rot);
                double m0 = cc, m4 = sd * sa, m8 = ca * sd, m1 = 0, m5 = ca, m9 = -sa, m2 = -sd, m6 = cc * sa, m10 = ca * cc;
                // the tail's root: (0, .022, -.004) on the body
                double ly = .022 * SC, lz = -.004 * SC;
                TailAt[0] = m4 * ly + m8 * lz + bx; TailAt[1] = m5 * ly + m9 * lz + by; TailAt[2] = m6 * ly + m10 * lz + bz; TailAt[3] = tail; TailAt[4] = Rot;
                if (St == "stuff" && e >= .3 && e < .75 && Slot >= 0)
                {
                    // the seed's way from the pile to the mouth (0, -.004, .046) on the head: the head turned XYZ (x, then y) at (0, .045, .064)
                    double hx = HeadE[0], hy = HeadE[1], cxh = Math.Cos(hx), sxh = Math.Sin(hx), cyh = Math.Cos(hy), syh = Math.Sin(hy);
                    double vx = 0, vy = -.004, vz = .046;
                    // Ry first: (vx cy + vz sy, vy, -vx sy + vz cy), then Rx
                    double ax = vx * cyh + vz * syh, ay = vy, az = -vx * syh + vz * cyh;
                    double hxl = ax, hyl = ay * cxh - az * sxh + .045, hzl = ay * sxh + az * cxh + .064;
                    hxl *= SC; hyl *= SC; hzl *= SC;
                    double Vx = m0 * hxl + m4 * hyl + m8 * hzl + bx, Vy = m1 * hxl + m5 * hyl + m9 * hzl + by, Vz = m2 * hxl + m6 * hyl + m10 * hzl + bz;
                    var sl = SL[Slot]; double k = TerraMath.SStep(.3, .6, e), sx = Cx + Fx * sl[0] - Fz * sl[1], sz = Cz + Fz * sl[0] + Fx * sl[1];
                    double px = sx + TerraMath.Wdx(sx, sz), py = top, pz = sz + TerraMath.Wdz(sx, sz);
                    var o = SeedAt[n++]; o[0] = px + (Vx - px) * k; o[1] = py + (Vy - py) * k; o[2] = pz + (Vz - pz) * k; o[3] = Rot + 1.2; o[4] = 1 - TerraMath.SStep(.6, .75, e);
                }
            }
            NSeeds = n;
        }

        // the straight move of brdSeg with its arc
        void Move(double e) { X = Sx + (Tx - Sx) * e; Z = Sz + (Tz - Sz) * e; Y = Sy + (Ty - Sy) * e + Math.Sin(Math.PI * e) * Arc; }
    }
}
