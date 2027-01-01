// Watering a flower bed (step U554), the prototype's updateWater216 (LV, lvStart, lvOk): in the summer, by day (eve under .6), no rain
// or storm over .05, the camera within 44, a free resident (nearest within 25, a way of at most 40 steps) carries a can to a flower bed
// (object 10) within 9 of the view and on screen, with a free cell beside it on the same level. The resident waters from the side most
// across the view (d1), standing on the bed's own margin .45 from its centre, and arrives on the free side nearest to it (dn). The
// score: distance to the view, +6 when something tall stands before the bed, +8 a building, +4 an object on the line toward the camera,
// +1.5 a resident within 1.2; the best five are tried. States: go (walking, the can in the hands) → set .6 s → walk (an arc at .48
// round the corners to d1, .55 s a quarter) → pour 3.4 s (the can tilts to .55 and sways, drops fly from the spout onto the flowers) →
// move 1 s → pour 3 s → done .8 s → the resident is free. Seven glints twinkle on the flowers for 25 s after. The first watering near
// the view goes in the chronicle, with a message. The sound is not ported, its random is kept. Looks only, nothing is saved.
// The can, the drops and the glints are given as three.js matrices (16 numbers, column by column, prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BedWatering : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const int BED = 10, ND = 64, NG = 7;    // obj 10; lvP; LV_FL
        public const int DROP = 0xc4e8ff;              // at .85, unlit; the glints are white
        public const string NEXT = "water216";         // f.next while walking there
        public const string CHRON = "bed1";            // «Житель впервые полил клумбу из лейки»
        public const string SAY = "Житель поливает клумбу из лейки";
        public static readonly string[] STATES = { "off", "go", "set", "walk", "pour", "move", "done" };
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[][] FL = { new[] { -.16, -.14 }, new[] { .14, -.16 }, new[] { 0, .02 }, new[] { -.15, .16 }, new[] { .17, .14 }, new[] { .02, -.2 }, new[] { .2, -.02 } };
        sealed class Bit { public double A = 9, L = 1, X, Y, Z, Vx, Vy, Vz, Fl; }

        public Func<double> Rand;                      // Math.random
        public Func<bool> Season;                      // late spring to early autumn (null: yes; the game keeps the summer)
        public Func<double> Eve, WetK;                 // eve; weather.k in rain or a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35, CamPX = () => 0, CamPZ = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Action<int> Watered;                    // step U1238: a bed has had its water: the player's own ones drink too (Core/Ownbed)
        public Func<int, bool> Busy;                   // a cell another scene or the building being placed holds (null: none)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                           // reducedMotion

        // LV
        public string St = "off";
        public double Cool = 45, X, Z, Gy, U, Dur = 1, W, Ax, Az, Tau, Face, Emit, GlT;
        public int C = -1, K, Pours, GlC = -1;
        public bool Arr, Said;
        public int[] D1, Dn;
        public Folk.Person F;
        // drawn
        public bool CanOn;
        public int Drops, Glints;
        public readonly double[] Can = new double[16];
        public readonly double[][] DropM = new double[ND][], GlintM = new double[NG][];

        readonly List<Bit> bits = new List<Bit>();
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk;

        public BedWatering(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 216)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) { bits.Add(new Bit()); DropM[k] = new double[16]; }
            for (int k = 0; k < NG; k++) GlintM[k] = new double[16];
        }

        static double SStep(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        bool NearCam(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;
        int CellAt(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) ? land.Idx(i, j) : -1; }

        // lvOk
        public bool Ok() => (Season == null || Season()) && !((WetK != null ? WetK() : 0) > .05) && (Eve != null ? Eve() : 0) < .6 && CamDist() < 44;

        // lvFree
        bool FreeCell(int c, int h) => land.Heights[c] == h && land.Bld[c] == 0 && land.Obj[c] == 0 && !land.Thorny(c) && land.Rock[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c)
            && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && !(Busy != null && Busy(c));

        // vkSeen: nothing tall between the cell and the camera
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5) { int q = CellAt(i + .5 + ux * st, j + .5 + uz * st); if (q >= 0 && (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE)) return false; }
            return true;
        }

        // the folk's arrival (Folk.SceneArrive): true when it was ours
        public bool Arrive(Folk.Person f)
        {
            if (f.Next != NEXT) return false;
            f.State = "idle"; f.Next = "idle"; f.Wait = 99; if (f == F) Arr = true;
            return true;
        }

        static void Sort<T>(List<T> L, Func<T, T, double> cmp)   // stable, as JS sort
        {
            for (int a = 1; a < L.Count; a++) { var v = L[a]; int p = a - 1; while (p >= 0 && cmp(L[p], v) > 0) { L[p + 1] = L[p]; p--; } L[p + 1] = v; }
        }

        sealed class Site { public int C; public double K; public int[] S1, Dn; }

        // lvStart
        public bool Start(bool any)
        {
            if (St != "off") return false;
            if (!any && !Ok()) return false;
            double dx0 = CamPX() - CamX(), dz0 = CamPZ() - CamZ(), l0 = Hyp(dx0, dz0); if (l0 == 0) l0 = 1;
            double ux = dx0 / l0, uz = dz0 / l0; int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            var L = new List<Site>();
            for (int j = cj - 9; j <= cj + 9; j++)
                for (int i = ci - 9; i <= ci + 9; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (land.Obj[c] != BED || lands.Hidden(c)) continue;
                    double cx = i + .5, cz = j + .5; if (Hyp(cx - CamX(), cz - CamZ()) > 9) continue;
                    if (!any)
                    {
                        var v = Project != null ? Project(cx + TerraMath.Wdx(cx, cz), land.CurY[c] + .2, cz + TerraMath.Wdz(cx, cz)) : new double[] { 0, 0, 0 };
                        if (v[2] >= 1 || Math.Abs(v[0]) > .8 || Math.Abs(v[1]) > .8) continue;
                    }
                    var N = new List<int[]>();
                    foreach (var q in DIRS) if (land.Inb(i + q[0], j + q[1]) && FreeCell(land.Idx(i + q[0], j + q[1]), land.Heights[c])) N.Add(q);
                    if (N.Count == 0) continue;
                    double Dot(int[] q) => q[0] * ux + q[1] * uz;
                    var D = new List<int[]>(DIRS);
                    Sort(D, (a, b) => { double d = Math.Abs(Dot(a)) - Math.Abs(Dot(b)); return d != 0 ? d : Dot(b) - Dot(a); });
                    var s1 = D[0];
                    Sort(N, (a, b) => b[0] * s1[0] + b[1] * s1[1] - (a[0] * s1[0] + a[1] * s1[1]));
                    int crowd = 0; foreach (var f in folk.People) if (Hyp(f.X - cx, f.Z - cz) < 1.2) crowd++;
                    double k = Hyp(cx - CamX(), cz - CamZ()) + (Seen(c, ux, uz) ? 0 : 6) + crowd * 1.5;
                    for (double st = .7; st <= 3.2; st += .5)
                    {
                        int q = CellAt(cx + ux * st, cz + uz * st);
                        if (q >= 0 && land.Bld[q] != 0) k += 8; else if (q >= 0 && land.Obj[q] != 0 && land.Obj[q] != BED) k += 4;
                    }
                    L.Add(new Site { C = c, K = k, S1 = s1, Dn = N[0] });
                }
            if (L.Count == 0) return false;
            Sort(L, (a, b) => a.K - b.K);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; int c = S.C, i = c % land.W, j = c / land.W, n1 = land.Idx(i + S.Dn[0], j + S.Dn[1]); double cx = i + .5, cz = j + .5;
                Folk.Person w = null;   // the first of the nearest, as the stable sort gives
                foreach (var f in folk.People) if (Hyp(f.X - cx, f.Z - cz) < 25 && (w == null || Hyp(f.X - cx, f.Z - cz) - Hyp(w.X - cx, w.Z - cz) < 0) && !folk.CutOff(folk.CellOf(f), n1) && folk.SceneFree(f)) w = f;
                if (w == null) { if (folk.Zones) continue; return false; }
                var path = folk.PathTo(folk.CellOf(w), n1, 40);
                if (path == null || path.Count > 40) continue;
                St = "go"; F = w; Arr = false; C = c; X = cx; Z = cz; Gy = land.CurY[c]; D1 = S.S1; Dn = S.Dn; U = 0; Dur = 1; W = 0; Said = false; Pours = 0; Tau = 0; Emit = 0; K++;
                folk.Send(w, path, NEXT);
                return true;
            }
            return false;
        }

        // lvRelease, lvFinish
        void Finish()
        {
            var f = F;
            if (f != null && folk.People.Contains(f))
            {
                f.RotX = 0; f.Wait = Math.Min(f.Wait, .6 + Rand());
                if (f.Next == NEXT && f.State == "walk") f.Next = "idle";
            }
            F = null; St = "off"; Cool = 180 + Rand() * 120; Tau = 0; CanOn = false;
        }
        void Next(string st, double dur) { St = st; U = 0; Dur = dur; }

        // a spot by the bed: r out along d, o to its side
        double[] Spot(int[] d, double o, double r) => new[] { X + d[0] * r + d[1] * o, Z + d[1] * r - d[0] * o };
        double ToBed(double x, double z) => Math.Atan2(X - x, Z - z);

        // lvWork
        void Work(Folk.Person f, double dt)
        {
            U += dt;
            double e = Math.Min(1, U / Dur), sk = e * e * (3 - 2 * e), px = f.X, pz = f.Z, face = Face, lean = 0; bool m = !Reduced, snap = false;
            double a1 = Math.Atan2((double)Dn[0], Dn[1]), a2 = Math.Atan2((double)D1[0], D1[1]), da = Math.Atan2(Math.Sin(a2 - a1), Math.Cos(a2 - a1));
            if (St == "set")
            {
                var p = Spot(Dn, 0, .48); px = Ax + (p[0] - Ax) * sk; pz = Az + (p[1] - Az) * sk;
                face = Hyp(p[0] - Ax, p[1] - Az) > .05 ? Math.Atan2(p[0] - Ax, p[1] - Az) : ToBed(px, pz); snap = true; Tau = 0;
                if (e >= 1) { if (Math.Abs(da) < .1) Next("pour", 3.4); else Next("walk", .3 + .55 * Math.Abs(da) / (Math.PI / 2)); }
            }
            else if (St == "walk")
            {
                double a = a1 + da * sk; int sg = da > 0 ? 1 : -1;
                px = X + Math.Sin(a) * .48; pz = Z + Math.Cos(a) * .48; face = Math.Atan2(Math.Cos(a) * sg, -Math.Sin(a) * sg); snap = true; Tau = 0;
                if (e >= 1) Next("pour", 3.4);
            }
            else if (St == "pour")
            {
                var p = Spot(D1, Pours != 0 ? -.12 : .12, .45); px = p[0]; pz = p[1];
                double k = SStep(0, .12, e) * (1 - SStep(.85, 1, e)); Tau = .55 * k; face = ToBed(px, pz) + (m ? .22 * Math.Sin(e * Math.PI * 3) : 0) * k; lean = .12 * k;
                if (e >= 1) { Pours++; if (Pours == 2) Watered?.Invoke(C); Next(Pours == 1 ? "move" : "done", Pours == 1 ? 1 : .8); }
            }
            else if (St == "move")
            {
                var p = Spot(D1, .12 - .24 * sk, .45); px = p[0]; pz = p[1]; face = ToBed(px, pz) + (m ? .4 * Math.Sin(Math.PI * e) : 0); Tau = 0;
                if (e >= 1) Next("pour", 3);
            }
            else { Tau = 0; if (e >= 1) { Finish(); return; } }
            if (snap) { f.X = px; f.Z = pz; } else { f.X += (px - f.X) * Math.Min(1, dt * 8); f.Z += (pz - f.Z) * Math.Min(1, dt * 8); }
            Face = face; f.Rot = face; f.RotX += ((m ? lean : lean * .5) - f.RotX) * Math.Min(1, dt * 8);
            if (St == "pour" && Tau > .4)
            {
                if (!Said && NearCam(C)) { Said = true; if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f); }
                if (GlC != C || GlT < 20) { GlC = C; GlT = 25; }
                if (NearCam(C) && CamDist() < 36 && Rand() < dt * 7) this.Beep(2300 + Rand() * 1300, .03, .0018, "sine", 1800 + Rand() * 600);   // a drip
            }
        }

        // lvDraw; gx, gy, gz: where the figure stood when the frame began (f.g.position)
        void Draw(double dt, double t, double gx, double gy, double gz)
        {
            var f = F; CanOn = false;
            if (St != "off" && f != null && folk.People.Contains(f))
            {
                double tau = Tau, face = St == "go" ? f.Rot : Face, fx = Math.Sin(face), fz = Math.Cos(face), dx0 = CamPX() - CamX(), dz0 = CamPZ() - CamZ(), l0 = Hyp(dx0, dz0); if (l0 == 0) l0 = 1;
                int hs = fz * (dx0 / l0) - fx * (dz0 / l0) < 0 ? -1 : 1;
                double rx = fz * hs, rz = -fx * hs, hx = gx + fx * .1 + rx * .075, hz = gz + fz * .1 + rz * .075, hy = gy + (St == "go" ? .17 : .29), st = Math.Sin(tau), ct = Math.Cos(tau);
                var M = Can;   // rotation (tau, face, 0) in the order YXZ
                M[0] = fz; M[1] = 0; M[2] = -fx; M[3] = 0;
                M[4] = fx * st; M[5] = ct; M[6] = fz * st; M[7] = 0;
                M[8] = fx * ct; M[9] = -st; M[10] = fz * ct; M[11] = 0;
                M[12] = hx; M[13] = hy; M[14] = hz; M[15] = 1; CanOn = true;
                if (tau > .4 && !Reduced)
                {
                    double ty = .068 * ct - .146 * st, tz = .068 * st + .146 * ct, ang = .55 - tau;
                    Emit += dt * 55;
                    while (Emit >= 1)
                    {
                        Emit--; var p = bits.Find(q => q.A >= q.L); if (p == null) break;
                        double sp = .5 + Rand() * .08, sx = (Rand() - .5) * .09, sz = (Rand() - .5) * .06;
                        p.A = 0; p.L = .7; p.X = hx + fx * tz + fz * (Rand() - .5) * .012; p.Y = hy + ty; p.Z = hz + fz * tz - fx * (Rand() - .5) * .012;
                        p.Vx = fx * (Math.Cos(ang) * sp + sz) + fz * sx; p.Vz = fz * (Math.Cos(ang) * sp + sz) - fx * sx; p.Vy = Math.Sin(ang) * sp + (Rand() - .5) * .05; p.Fl = Gy + .15 + Rand() * .1;
                    }
                }
            }
            int n = 0;
            foreach (var p in bits)
            {
                if (p.A >= p.L) continue;
                p.A += dt; p.Vy -= 2.2 * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Z += p.Vz * dt;
                if (p.Y < p.Fl) { p.A = p.L; continue; }
                Upright(DropM[n++], p.X, p.Y, p.Z, 0, 1, 1 + Math.Min(1.5, Math.Abs(p.Vy) * 1.5));
            }
            Drops = n; Glints = 0;
            if (GlT > 0)
            {
                GlT -= dt; int c = GlC;
                if (c >= 0 && land.Obj[c] == BED && !lands.Hidden(c))
                {
                    double x0 = c % land.W + .5, z0 = c / land.W + .5, r = folk.DecRot(c), cr = Math.Cos(r), sr = Math.Sin(r), g = Math.Min(Math.Min(1, (25 - GlT) / 1.2), GlT / 5);
                    for (int k = 0; k < NG; k++)
                    {
                        double lx = FL[k][0] + .03, lz = FL[k][1] + .02, x = x0 + lx * cr + lz * sr, z = z0 - lx * sr + lz * cr, tw = Reduced ? .6 : Math.Pow(.5 + .5 * Math.Sin(t * 5.5 + k * 1.9), 3);
                        double s = Math.Max(.01, g * (.25 + .85 * tw));
                        Upright(GlintM[k], x + TerraMath.Wdx(x0, z0), land.CurY[c] + .262, z + TerraMath.Wdz(x0, z0), t * .8 + k, s, s);
                    }
                    Glints = NG;
                }
                else GlT = 0;
            }
        }

        // turned a about y, scaled (s, sy, s)
        static void Upright(double[] m, double x, double y, double z, double a, double s, double sy)
        {
            double c = Math.Cos(a), b = Math.Sin(a);
            m[0] = c * s; m[1] = 0; m[2] = -b * s; m[3] = 0;
            m[4] = 0; m[5] = sy; m[6] = 0; m[7] = 0;
            m[8] = b * s; m[9] = 0; m[10] = c * s; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        public void Update(double dt, double t)
        {
            double gx = 0, gy = 0, gz = 0; if (F != null) Folk.Drawn(F, out gx, out gy, out gz);
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start(false)) { Cool = 180; Folk.Drawn(F, out gx, out gy, out gz); } }
            }
            else
            {
                var f = F;
                if (f == null || !folk.People.Contains(f) || land.Obj[C] != BED || St == "go" && ((W += dt) > 60 || !Arr && f.Next != NEXT) || St != "go" && f.State != "idle") Finish();
                else if (St == "go") { if (Arr) { Next("set", .6); Ax = f.X; Az = f.Z; } }
                else Work(f, dt);
            }
            Draw(dt, t, gx, gy, gz);
        }
    }
}
