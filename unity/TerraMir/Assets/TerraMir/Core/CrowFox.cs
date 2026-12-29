// The crow and the fox (step U526), the prototype's updateKry300, the fable: by day in the warm half of the year, not in rain or a
// storm, with the camera within 44, a crow with a piece of cheese lands on a boulder within 9 of the view (320 s in, then 12 to 17
// minutes after each visit; every 40 s while there is no place). The site: a boulder cell on the screen, not hidden or in water, with
// nobody within 3, the bear further than 7 and the other ground scenes further than 4, nothing tall on a strip toward the camera, a
// top at least .15 over the ground (found by casting a ray down on the boulder's mesh, Rock), and on one side across the view a free
// level lane 2.8 long for the fox. One clock runs over ten states: land (1.8 s, the crow flies in), perch (2.2), come (3.5, the fox
// trots up), sit (1), praise (3.5, the fox nods, the crow puffs up and flaps), caw (.8), drop (.6, the cheese falls in an arc into
// the fox's mouth), run (2.5, the fox runs back the way it came, the crow flaps), after (1.5) and away (2.2, the crow flies off).
// It ends if the rock is cleared, or the bear comes within 3.5 before the fox has the cheese. The first time near the view goes
// into the chronicle, with a message. Looks only: the murmurs and caws are not ported (their pitches still draw from the
// generator), nothing is saved. Everything is given as three.js matrices (16 numbers, column by column, prototype coordinates).
using System;

namespace TerraMir.Core
{
    public sealed class CrowFox : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "kry1";         // «Лиса впервые выманила у вороны сыр»
        public const string SAY = "Лиса выманила у вороны сыр";
        public const double CS = 1.6, FS = 1.15;    // KRY_CS, KRY_FS
        static readonly string[] SEQ = { "land", "perch", "come", "sit", "praise", "caw", "drop", "run", "after", "away" };
        static readonly double[] DUR = { 1.8, 2.2, 3.5, 1, 3.5, .8, .6, 2.5, 1.5, 2.2 };
        static readonly double[] T0 = new double[SEQ.Length];   // KRY_T
        static readonly double[] LANE = { -.7, 0, .7 }, NUDGE = { 0, -.06, .06 }, BACK = { 0, .15, .3 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<bool> Season;                   // the warm half of the year, no snow (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, double, bool> FolkNear;      // a resident within r of (x, z)
        public Func<double, double, double, bool> BearWithin;    // the bear is out and within r of (x, z)
        public Func<double, double, bool> Busy;     // another ground scene within 4 of (x, z) (wild horses and the capercaillie are not ported)
        public Func<int, bool> Taken;               // another boulder scene is on this cell (the goat kids, from step U527)
        public float[] Rock;                        // the boulder's mesh: every three vertices (x, y, z each) one triangle, three.js winding
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        static CrowFox() { double T = 0; for (int k = 0; k < SEQ.Length; k++) { T0[k] = T; T += DUR[k]; } }

        // KRY
        public string St = "off", Why = "";
        public int I = -1, C = -1, N, Snd;
        public double Cool = 320, U, Dur = 1, Ha, Ua, S = 1, Th, Gy, Df = .7, Ch, Cw;
        public bool Said;
        public double[] R = new double[2], W = new double[2], P = new double[3], F = new double[2], C0 = new double[2], L0 = new double[3], A1 = new double[3], B = new double[3], Mo = new double[3];
        // drawn: the crow (CrowM) when CrowShown, its wings (WingM, the second mirrored) when WingsShown, the cheese (CheeseM) when
        // CheeseShown, the fox (FoxM, the fox mesh) when FoxShown
        public bool CrowShown, WingsShown, CheeseShown, FoxShown;
        public readonly double[] CrowM = new double[16], CheeseM = new double[16], FoxM = new double[16];
        public readonly double[][] WingM = { new double[16], new double[16] };
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        double rx, rz, rs = 1, rth, rgy, ra, rb;            // the raycast rock (kryRM's matrix)

        public CrowFox(LandShape land, Lands lands, Construction sites, int seed = 300)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // kryOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        static bool Blocks(int o) => o == Flora.T_TREE || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_BOULDER || o == Flora.T_ARCH;

        // kryClear(x, z, u, c)
        bool Clear(double x, double z, double ux, double uz, int c)
        {
            for (double st = 1; st <= 4.6; st += .6)
                foreach (double l in LANE)
                {
                    int q = Guide.CellAt(land, x + ux * st + uz * l, z + uz * st - ux * l);
                    if (q == c) continue;
                    if (land.Bld[q] != 0 || Blocks(land.Obj[q])) return false;
                }
            return true;
        }

        // kdrLand(x, z, y0)
        bool Free(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // kryRock(i, j): the rock in cell (i, j) as placeInst draws it (x, z unwarped); sets the raycast rock
        void PlaceRock(int i, int j, out double x, out double z, out double s, out double th, out double wx, out double wz, out double gy)
        {
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            x = land.StandX(i, j, r1); z = land.StandZ(i, j, r2); s = .85 + r3 * .4; th = r3 * 6.28;
            wx = TerraMath.Wdx(x, z); wz = TerraMath.Wdz(x, z); gy = land.SampleY(x, z) - .012; ra = rb = 0; if (land.Scree != null) { var at = Flora.Place(land, land.Idx(i, j), 1); th = at.Rot; gy = at.Y; ra = at.A; rb = at.B; TerraMath.Unwarp(at.X, at.Z, out x, out z); wx = at.X - x; wz = at.Z - z; }      // step U1108
            rx = x + wx; rz = z + wz; rs = s; rth = th; rgy = gy;
        }

        // kryTop(x, z, gy): the first hit of a ray down from gy + 4 (to 8 below) on the rock's front faces, or -99
        public double Top(double x, double z, double gy)
        {
            if (Rock == null) return -99;
            double cs = Math.Cos(rth), sn = Math.Sin(rth);
            // the ray in the rock's own space: undo the move, the turn about y and the size
            double wx = x - rx, wy = gy + 4 - rgy, wz = z - rz;
            double ox = (cs * wx - sn * wz) / rs, oy = wy / rs, oz = (sn * wx + cs * wz) / rs;
            double best = double.MaxValue, by = -99;
            var t = Rock;
            for (int k = 0; k + 8 < t.Length; k += 9)
            {
                double ax = t[k], ay = t[k + 1], az = t[k + 2];
                double e1x = t[k + 3] - ax, e1y = t[k + 4] - ay, e1z = t[k + 5] - az, e2x = t[k + 6] - ax, e2y = t[k + 7] - ay, e2z = t[k + 8] - az;
                // Ray.intersectTriangle with the direction (0, -1, 0) and back faces culled
                double nx = e1y * e2z - e1z * e2y, ny = e1z * e2x - e1x * e2z, nz = e1x * e2y - e1y * e2x;
                double ddn = -ny;
                if (ddn > 0) continue;
                if (ddn == 0) continue;
                ddn = -ddn;
                double dx = ox - ax, dy = oy - ay, dz = oz - az;
                // sign = -1: dir · (diff × edge2) and dir · (edge1 × diff), dir = (0, -1, 0)
                double qe2 = (dz * e2x - dx * e2z), e1q = (e1z * dx - e1x * dz);
                if (qe2 < 0 || e1q < 0 || qe2 + e1q > ddn) continue;
                double qdn = dx * nx + dy * ny + dz * nz;
                if (qdn < 0) continue;
                double tt = qdn / ddn, py = oy - tt;
                double hx = ox, hz = oz;
                // back to the world
                double Wx = rx + rs * (cs * hx + sn * hz), Wz = rz + rs * (-sn * hx + cs * hz), Wy = rgy + rs * py + ra * (Wx - rx) + rb * (Wz - rz);
                double dist = TerraMath.JsHypot(Wx - x, Wy - (gy + 4), Wz - z);
                if (dist > 8) continue;
                if (dist < best) { best = dist; by = Wy; }
            }
            return by;
        }

        // kryStart(false)
        bool Start()
        {
            Why = "";
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double ux = dx / l, uz = dz / l, ua = Math.Atan2(ux, uz);
            const int RR = 9;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), bc = -1;
            double bk = 1e9, bSide = 0, bDf = 0; double[] bP = null;
            for (int j = cj - RR; j <= cj + RR; j++)
                for (int i = ci - RR; i <= ci + RR; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Obj[c] != Flora.T_BOULDER || lands.Hidden(c) || sites.WaterAt(c) || Taken != null && Taken(c)) continue;
                    double cx = i + .5, cz = j + .5;
                    if (TerraMath.JsHypot(cx - tx, cz - tz) > RR) continue;
                    if (FolkNear != null && FolkNear(cx, cz, 3) || BearWithin != null && BearWithin(cx, cz, 7) || Busy != null && Busy(cx, cz)) continue;
                    if (Project != null)
                    {
                        var v = Project(cx, land.CurY[c], cz);
                        if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    }
                    if (!Clear(cx, cz, ux, uz, c)) continue;
                    PlaceRock(i, j, out double ox, out double oz, out double os, out double oth, out double owx, out double owz, out double ogy);
                    double y0 = land.StandY(ox, oz), offx = -.1 * os * Math.Cos(oth), offz = .1 * os * Math.Sin(oth);
                    double[] Pp = null;
                    foreach (double ddx in NUDGE)
                        foreach (double ddz in NUDGE)
                        {
                            double x = ox + offx + ddx, z = oz + offz + ddz, y = Top(x + owx, z + owz, ogy);
                            if (y > -50 && (Pp == null || y > Pp[2] + .005)) Pp = new[] { x, z, y };
                        }
                    if (Pp == null || Pp[2] - ogy < .15) continue;
                    double side = double.NaN, sdf = -1;
                    foreach (double a in new[] { ua + 1.57, ua - 1.57, ua + 1.2, ua - 1.2 })
                    {
                        double sx = Math.Sin(a), sz = Math.Cos(a), df = -1;
                        for (int t = 0; t < 4; t++)
                        {
                            double d = .5 * os + .2 + t * .1; bool all = true;
                            foreach (double b in BACK)
                            {
                                double x = Pp[0] + sx * (d - b), z = Pp[1] + sz * (d - b);
                                if (!(Top(x + owx, z + owz, ogy) < land.StandY(x, z) + .04)) { all = false; break; }
                            }
                            if (all) { df = d; break; }
                        }
                        if (df < 0) continue;
                        double Fx = Pp[0] + sx * df, Fz = Pp[1] + sz * df;
                        if (Math.Abs(land.StandY(Fx, Fz) - y0) > .2 || !Clear(Fx, Fz, ux, uz, c)) continue;
                        bool ok = true;
                        for (double r = df; r <= df + 2.81; r += .45)
                        {
                            double x = Pp[0] + sx * r, z = Pp[1] + sz * r; int q = Guide.CellAt(land, x, z);
                            if (!(q == c ? Math.Abs(land.StandY(x, z) - y0) < .35 : Free(x, z, y0))) { ok = false; break; }
                        }
                        if (!ok || Math.Abs(land.StandY(Pp[0] + sx * (df + 2.8), Pp[1] + sz * (df + 2.8)) - y0) > .3) continue;
                        side = a; sdf = df; break;
                    }
                    if (double.IsNaN(side)) continue;
                    double k = TerraMath.JsHypot(cx - tx, cz - tz) + TerraMath.Hash(i + 71, j + 37) * 2;
                    if (k < bk) { bk = k; bc = c; bP = Pp; bSide = side; bDf = sdf; }
                }
            if (bc < 0) { Why = "nosite"; return false; }
            {
                int i = bc % land.W, j = bc / land.W;
                PlaceRock(i, j, out double ox, out double oz, out double os, out double oth, out double owx, out double owz, out double ogy);
                double a = bSide, df = bDf, sx = Math.Sin(a), sz = Math.Cos(a), pwx = bP[0] + owx, pwy = bP[2], pwz = bP[1] + owz, aA = Lerp(a, ua + Math.PI, .35);
                C = bc; R = new[] { ox, oz }; W = new[] { owx, owz }; S = os; Th = oth; Gy = ogy; P = bP; Ha = a; Ua = ua; Df = df;
                F = new[] { bP[0] + sx * df, bP[1] + sz * df }; C0 = new[] { bP[0] + sx * (df + 2.8), bP[1] + sz * (df + 2.8) };
                L0 = new[] { pwx - sx * 2.6, pwy + 1.3, pwz - sz * 2.6 }; A1 = new[] { pwx + Math.Sin(aA) * 3.5, pwy + 2, pwz + Math.Cos(aA) * 3.5 };
                Said = false; Snd = 0; Ch = .3; Cw = .2; I = -1;
                var m = new double[16];
                CrowMat(CrowPose("caw", .8, .8, 0), m); B = Apply(m, 0, .052, .11);
                FoxMat(FoxPose("drop", .42, .6, 0), m); Mo = Apply(m, 0, .14, .245);
            }
            N++;
            Next();
            return true;
        }

        // kryNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // kryEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; CrowShown = WingsShown = CheeseShown = FoxShown = false; }

        // kryClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        static double Lerp(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL
        static double SS(double a, double b, double x) => TerraMath.SStep(a, b, x);

        // kryCrowAt(st, u, dur, t): x, y, z (world), yaw, pitch, wing angle (NaN: folded), size, puff
        public double[] CrowPose(string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur), yF = Ha, X = P[0] + W[0], Y = P[2], Z = P[1] + W[1];
            bool m = !ReducedMotion;
            double fl = m ? .9 * Math.Sin(t * 30) : .5, no = double.NaN;
            if (st == "land")
            {
                double k = SS(0, 1, Math.Min(1, e / .85));
                return new[] { L0[0] + (X - L0[0]) * k, L0[1] + (Y - L0[1]) * k + Math.Sin(Math.PI * k) * .25, L0[2] + (Z - L0[2]) * k, yF, -.15 - .1 * SS(.7, 1, e), e < .93 ? fl : no, SS(0, .15, e), 0 };
            }
            if (st == "perch") return new[] { X, Y, Z, yF + (m ? .45 * Math.Sin(u * 1.6) : 0) * (1 - SS(.7, 1, e)), -.25, no, 1, 0 };
            if (st == "come") return new[] { X, Y, Z, yF + (m ? .12 * Math.Sin(u * 2) : 0) * (1 - SS(.8, 1, e)), -.25 + .15 * SS(.5, 1, e), no, 1, 0 };
            if (st == "sit") return new[] { X, Y, Z, yF, -.1, no, 1, 0 };
            if (st == "praise")
            {
                double k = SS(0, .3, e), w = e > .55 && e < .8 ? 1.45 - .6 * Math.Sin(Math.PI * (e - .55) / .25) : no;
                return new[] { X, Y, Z, yF + (m ? .3 * Math.Sin(u * 1.8) : 0) * SS(0, .2, e) * (1 - SS(.85, 1, e)), -.1 - .35 * k, w, 1, k };
            }
            if (st == "caw") return new[] { X, Y, Z, yF, -.45 - .4 * SS(0, .35, e), no, 1, 1 };
            if (st == "drop") return new[] { X, Y, Z, yF, -.85 + 1.05 * SS(0, .6, e), no, 1, 1 - SS(0, .6, e) };
            if (st == "run")
            {
                bool fa = e < .7;
                return new[] { X, Y + (m && fa ? .04 * Math.Abs(Math.Sin(u * 9)) : 0), Z, Lerp(yF, Ua, .45 * SS(0, .15, e)) + .15 * Math.Sin(u * 2.5) * (1 - SS(.6, 1, e)),
                               .2 + (m && fa ? .1 * Math.Sin(t * 9) : 0), fa ? .25 + .35 * (m ? Math.Sin(t * 22) : .5) : no, 1, 0 };
            }
            if (st == "after") return new[] { X, Y, Z, Lerp(yF, Ua, .45 * (1 - SS(0, .5, e))), .2 - .1 * SS(.6, 1, e), no, 1, 0 };
            if (st == "away")
            {
                double k = SS(0, 1, e), aY = Math.Atan2(A1[0] - X, A1[2] - Z);
                return new[] { X + (A1[0] - X) * k, Y + (A1[1] - Y) * k * k, Z + (A1[2] - Z) * k, Lerp(yF, aY, SS(0, .2, e)), -.2, fl, 1 - SS(.7, 1, e), 0 };
            }
            return new[] { X, Y, Z, 0, 0, no, 0, 0 };
        }

        // kryFoxAt(st, u, dur, t): x, z (unwarped), yaw, y offset, pitch, size
        public double[] FoxPose(string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur), yR = Ha + Math.PI, sx = Math.Sin(Ha), sz = Math.Cos(Ha);
            bool m = !ReducedMotion;
            if (st == "come")
            {
                double k = 1 - (1 - e) * (1 - e), tr = m ? Math.Abs(Math.Sin(t * 13)) * .014 : 0;
                return new[] { C0[0] + (F[0] - C0[0]) * k, C0[1] + (F[1] - C0[1]) * k, yR, tr * (1 - SS(.85, 1, e)), m ? .05 * Math.Sin(t * 13) * (1 - e) : 0, SS(0, .12, e) };
            }
            if (st == "sit") { double p = -.35 * SS(0, 1, e); return new[] { F[0], F[1], yR, Lift(p), p, 1 }; }
            if (st == "praise")
            {
                double b = 1 - SS(.85, 1, e), p = -.35 - (m ? .1 * Math.Max(0, Math.Sin(u * 4.2)) : 0) * b;
                return new[] { F[0], F[1], yR + (m ? .12 * Math.Sin(u * 1.7) : 0) * b, Lift(p), p, 1 };
            }
            if (st == "caw") { double p = -.35 - .1 * SS(.5, 1, e); return new[] { F[0], F[1], yR, Lift(p), p, 1 }; }
            if (st == "drop")
            {
                double j = Math.Sin(Math.PI * e), p = -.45 - .3 * j, fw = .12 * j;
                return new[] { F[0] - sx * fw, F[1] - sz * fw, yR, Lift(p) + .13 * j, p, 1 };
            }
            if (st == "run")
            {
                double tr = SS(0, .2, e), k = Math.Pow(Math.Max(0, (e - .15) / .85), 1.2), g = m && k > 0 ? Math.Abs(Math.Sin(t * 16)) * .025 : 0, p = -.45 * (1 - tr) + (m && k > 0 ? .08 * Math.Sin(t * 16) : 0);
                return new[] { F[0] + (C0[0] - F[0]) * k, F[1] + (C0[1] - F[1]) * k, Lerp(yR, Ha, tr), Lift(Math.Min(0, p)) + g, p, 1 - SS(.85, 1, e) };
            }
            return new[] { C0[0], C0[1], yR, 0, 0, 0 };
        }

        static double Lift(double p) => -.075 * Math.Sin(-p) * FS;

        // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ
        static void Compose(double[] m, double x, double y, double z, double yaw, double pitch, double sx, double sy, double sz)
        {
            double a = Math.Cos(pitch), b = Math.Sin(pitch), c = Math.Cos(yaw), d = Math.Sin(yaw);
            m[0] = c * sx; m[1] = 0; m[2] = -d * sx; m[3] = 0;
            m[4] = d * b * sy; m[5] = a * sy; m[6] = c * b * sy; m[7] = 0;
            m[8] = a * d * sz; m[9] = -b * sz; m[10] = a * c * sz; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        // kryCrowM(g)
        static void CrowMat(double[] g, double[] m)
        {
            double s = CS * g[6];
            Compose(m, g[0], g[1], g[2], g[3], g[4], s * (1 + .15 * g[7]), s * (1 + .12 * g[7]), s * (1 + .05 * g[7]));
        }

        // kryFoxM(g)
        void FoxMat(double[] g, double[] m)
        {
            double x = g[0], z = g[1];
            Compose(m, x + TerraMath.Wdx(x, z), land.StandY(x, z) + g[3], z + TerraMath.Wdz(x, z), g[2], g[4], FS * g[5], FS * g[5], FS * g[5]);
        }

        static double[] Apply(double[] m, double x, double y, double z) =>
            new[] { m[0] * x + m[4] * y + m[8] * z + m[12], m[1] * x + m[5] * y + m[9] * z + m[13], m[2] * x + m[6] * y + m[10] * z + m[14] };

        // m · (a translation, then a size, then a turn about z), as three.js's multiply would give
        static void Then(double[] m, double[] o, double tx, double ty, double tz, double sx, double rz)
        {
            double c = Math.Cos(rz), s = Math.Sin(rz);
            // the local matrix L = T · S(sx, 1, 1) · Rz
            double l0 = sx * c, l1 = s, l4 = -sx * s, l5 = c;
            var r = new double[16];
            for (int row = 0; row < 4; row++)
            {
                double a0 = m[row], a1 = m[4 + row], a2 = m[8 + row], a3 = m[12 + row];
                r[row] = a0 * l0 + a1 * l1;
                r[4 + row] = a0 * l4 + a1 * l5;
                r[8 + row] = a2;
                r[12 + row] = a0 * tx + a1 * ty + a2 * tz + a3;
            }
            Array.Copy(r, o, 16);
        }

        static void Scaled(double[] m, double q)
        {
            for (int k = 0; k < 12; k++) m[k] *= q;
        }

        // updateKry300(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                CrowShown = WingsShown = CheeseShown = FoxShown = false;
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (land.Obj[C] != Flora.T_BOULDER || BearWithin != null && BearWithin(R[0], R[1], 3.5) && I < 7) { Why = land.Obj[C] != Flora.T_BOULDER ? "rock" : "bear"; End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U, dur = Dur;
            var g = CrowPose(st, u, dur, t); var f = FoxPose(st, u, dur, t);
            CrowShown = WingsShown = CheeseShown = FoxShown = false;
            if (g[6] > .01)
            {
                CrowMat(g, CrowM); CrowShown = true;
                if (!double.IsNaN(g[5])) { Then(CrowM, WingM[0], 0, .05, 0, 1, g[5]); Then(CrowM, WingM[1], 0, .05, 0, -1, g[5]); WingsShown = true; }
                if (I <= 5) { Then(CrowM, CheeseM, 0, .052, .11, 1, 0); CheeseShown = true; }
            }
            if (st == "drop" && u < .7 * dur)
            {
                double k = u / (.7 * dur);
                Compose(CheeseM, B[0] + (Mo[0] - B[0]) * k, B[1] + (Mo[1] - B[1]) * k + .1 * Math.Sin(Math.PI * k), B[2] + (Mo[2] - B[2]) * k, k * 4, k * 2.5, CS, CS, CS);
                CheeseShown = true;
            }
            if (f[5] > .01)
            {
                FoxMat(f, FoxM); FoxShown = true;
                if (st == "run" || st == "drop" && u >= .7 * dur) { Then(FoxM, CheeseM, 0, .14, .245, 1, 0); Scaled(CheeseM, CS / FS); CheeseShown = true; }
            }
            bool near = NearCam(C) && CamDist() < 36;
            if (near)
            {
                if (st == "land" && u > 1.4 && Snd < 1) { Snd = 1; this.Hiss(1100, 500, .3, .02, .8); }
                if (st == "praise" && (Ch -= dt) <= 0) { Ch = .7 + Rand() * .6; this.Beep(620 + Rand() * 180, .14, .005, "triangle", 820); }   // a murmur
                if (st == "caw" && u > .3 && Snd < 2) { Snd = 2; this.Hiss(950, 470, .4, .026, 2.2); }
                if (st == "run" && u < 1.6 && (Cw -= dt) <= 0) { Cw = .45 + Rand() * .4; this.Hiss(1000 + Rand() * 250, 520, .2, .018, 2.2); }   // an angry caw
                if (st == "away" && Snd < 3) { Snd = 3; this.Hiss(1100, 500, .3, .02, .8); }
            }
            if (!Said && st == "run" && u > .3 && NearCam(C))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
        }
    }
}
