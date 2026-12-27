// Mouflons on the Far land (step U436), the prototype's updateMfl370 (MFL, mfl, mflSpot, mflSpawn, mflLevel, mflDuel, mflTurn),
// built like the red deer of step U419 (lifeGround68 and walk68 on land 5 without trees, put68 and kid68 with the head pivot
// MFL_PV): two rams with curled horns, two ewes and a lamb that follows the first ewe. Shown while the Far land is open, eve
// under .85, the camera under 50 and near the land (nearLand68(5, 1.4)) with the band within 18 of the view (fading); once faded
// the band is cleared and comes again near the view (tried every 2 s), preferring high ground (of 50 cells within 10, those with
// at least 7 of the 25 round them wild ground of the same level, scored by height). Idle: graze (head down), look up, or walk .4
// to 1.1; one 2.2 from the first ram walks back to it. Every 50 to 90 s (the first after 25; after a failed try 15) the rams duel
// on a level line through their middle (stations .95 out each side): they take their stations, face each other, rear (.55 s),
// lunge (.42 s) to .34 from the middle and clash (crack, dust), recoil, shake their heads, back off and go again: 2 or 3 clashes.
// The others stop and watch. The chronicle on the first clash near the view. Looks and sound only: nothing is saved. Drawn: the
// bodies, heads and the rams' horns, and the dust, as three.js matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Mouflons
    {
        public const string CHRON = "mfl370";       // «На склонах Дальней земли бодались муфлоны»
        public const string SEEN_T = "Два барана-муфлона сшиблись рогами, стук слышен на всю долину";
        public const int N = 5, DUST = 8;           // MFL_N, mflD
        public const double ST = .95, HIT = .34;    // MFL_ST, MFL_HIT
        public static readonly double[] PV = { 0, .3, .14 };   // MFL_PV: the head's pivot
        const int LAND = 5;
        const double CX = 28, CZ = 87.6, RX = 25, RZ = 8;   // LANDS[5]: the Far land's oval
        public const int DUST_COL = 0xd9cbab;       // mflD (MeshBasicMaterial, .55, no depth writes)

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)
        public bool ReducedMotion;

        // one of the band (mfl): its number, where it is and where it goes, its heading, head pitch, what it does (0 walk, 2 graze,
        // 3 look up), its clock, phase, size, body pitch, step and head roll
        public sealed class Animal { public int K; public double X, Z, A, Tx, Tz, Hd = .5, T, Ph, Sc, Pitch, Hop, Rz; public int Br; }
        // the duel: the middle, the line's direction, the phase, its clock, clashes done and to do
        public sealed class Fight { public double Mx, Mz, Dx, Dz, T; public string Ph = "go"; public int R, Rounds; }
        public sealed class Puff { public double X, Y, Z, Vx, Vz, Vy, T; }

        // MFL
        public double K, Chk, Cool = 25, Gap;
        public Fight Duel;
        public int Duels, Clashes, Spawns;
        public bool Said;
        public string Why = "";                     // why the last duel did not start (noband, busy, ground) or ended (late)
        public readonly List<Animal> M = new List<Animal>();
        public readonly List<Puff> Dust = new List<Puff>();
        // drawn: NB bodies and heads (the first two with horns at their heads) and ND dust puffs
        public int NB, ND;
        public readonly double[][] BodyM = new double[N][], HeadM = new double[N][], DustM = new double[DUST][];
        readonly double[] w4 = new double[16];
        readonly LandShape land; readonly Lands lands;

        public Mouflons(LandShape land, Lands lands, int seed = 370)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; HeadM[k] = new double[16]; }
            for (int k = 0; k < DUST; k++) DustM[k] = new double[16];
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        static double Clamp(double v, double a, double b) => v < a ? a : (v > b ? b : v);

        // lifeGround68(c, 5): wild ground of the Far land, no trees
        public bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == LAND && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        // walk68(5, x0, z0, x1, z1, false)
        public bool Walk(double x0, double z0, double x1, double z1)
        {
            double d = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(d * 2), pc = CellAt(x0, z0);
            if (!land.Inb((int)Math.Floor(x1), (int)Math.Floor(z1))) return false;
            for (int q = 1; q <= n; q++)
            {
                int c = CellAt(x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n);
                if (!Life(c) || Math.Abs(land.Heights[c] - land.Heights[pc]) > 1) return false;
                pc = c;
            }
            return true;
        }

        bool NearLand(double f) => TerraMath.JsHypot((CamX() - CX) / RX, (CamZ() - CZ) / RZ) < f;   // nearLand68(5, f)

        // mflSpot(): of 50 cells within 10 of the view (kept inside the land), high ground with level ground round it, near the view
        public int Spot()
        {
            double camX = CamX(), camZ = CamZ(), cx = Clamp(camX, CX - RX + 3, CX + RX - 3), cz = Clamp(camZ, CZ - RZ + 2, CZ + RZ - 2), bs = -1e9;
            int best = -1;
            for (int n = 0; n < 50; n++)
            {
                int i = (int)Math.Floor(cx + (Rand() - .5) * 20), j = (int)Math.Floor(cz + (Rand() - .5) * 20);
                if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j);
                if (!Life(c)) continue;
                int o = 0;
                for (int y = j - 2; y <= j + 2; y++)
                    for (int x = i - 2; x <= i + 2; x++)
                        if (land.Inb(x, y) && Life(land.Idx(x, y)) && land.Heights[land.Idx(x, y)] == land.Heights[c]) o++;
                if (o < 7) continue;
                double sc = land.Heights[c] * 1.5 + o * .25 - TerraMath.JsHypot(i + .5 - camX, j + .5 - camZ) * .35;
                if (sc > bs) { bs = sc; best = c; }
            }
            return best;
        }

        // mflSpawn()
        public bool Spawn()
        {
            int c0 = Spot();
            if (c0 < 0) return false;
            double x0 = c0 % land.W + .5, z0 = c0 / land.W + .5;
            M.Clear();
            for (int k = 0; k < N; k++)
            {
                double x = x0, z = z0;
                for (int q = 0; q < 14; q++)
                {
                    double a = Rand() * 6.283, r = .4 + Rand() * .8, xx = x0 + Math.Cos(a) * r, zz = z0 + Math.Sin(a) * r;
                    if (Walk(x0, z0, xx, zz)) { x = xx; z = zz; break; }
                }
                var m = new Animal { K = k, X = x, Z = z, Tx = x, Tz = z, Sc = k == 4 ? .6 : k < 2 ? 1 : .9 };
                m.A = Rand() * 6.283; m.T = 1 + Rand() * 4; m.Ph = Rand() * 6.283;
                M.Add(m);
            }
            Duel = null; Spawns++;
            return true;
        }

        // mflLevel(ax, az, bx, bz, h): nine points along the line on wild ground at level h
        public bool Level(double ax, double az, double bx, double bz, int h)
        {
            for (int q = 0; q <= 8; q++)
            {
                int c = CellAt(ax + (bx - ax) * q / 8, az + (bz - az) * q / 8);
                if (!Life(c) || land.Heights[c] != h) return false;
            }
            return true;
        }

        // mflDuel(): of 24 lines through the rams' middle (moved up to .8, then 1.6), the first level one both rams can walk to
        public bool StartDuel()
        {
            Why = "";
            if (M.Count < N) { Why = "noband"; return false; }
            if (Duel != null) { Why = "busy"; return false; }
            var r0 = M[0]; var r1 = M[1];
            for (int q = 0; q < 24; q++)
            {
                double a = Rand() * 6.283, o = q < 6 ? 0 : q < 14 ? .8 : 1.6, Mx = (r0.X + r1.X) / 2 + (Rand() - .5) * 2 * o, Mz = (r0.Z + r1.Z) / 2 + (Rand() - .5) * 2 * o;
                double dx = Math.Sin(a), dz = Math.Cos(a);
                double Ax = Mx - dx * ST, Az = Mz - dz * ST, Bx = Mx + dx * ST, Bz = Mz + dz * ST; int cM = CellAt(Mx, Mz);
                if (!land.Inb((int)Math.Floor(Mx), (int)Math.Floor(Mz)) || !Life(cM)) continue;
                if (!Level(Ax, Az, Bx, Bz, land.Heights[cM]) || !Walk(r0.X, r0.Z, Ax, Az) || !Walk(r1.X, r1.Z, Bx, Bz)) continue;
                Duel = new Fight { Mx = Mx, Mz = Mz, Dx = dx, Dz = dz, Ph = "go", T = 0, R = 0, Rounds = 2 + (Rand() < .5 ? 1 : 0) };
                r0.Tx = Ax; r0.Tz = Az; r1.Tx = Bx; r1.Tz = Bz; r0.Br = r1.Br = 0; Duels++;
                return true;
            }
            Why = "ground";
            return false;
        }

        // mflTurn(a, b, k)
        static double Turn(double a, double b, double k)
        {
            double d = b - a;
            while (d > Math.PI) d -= 6.283;
            while (d < -Math.PI) d += 6.283;
            return a + d * k;
        }

        void Hide() { NB = ND = 0; }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // put68: compose((x, y, z), the quaternion of Euler (rx, ry, rz, 'YXZ'), (sc, sc, sc))
        static void Put(double[] e, double x, double y, double z, double ry, double rx, double rz, double sc)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(rz / 2), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(rz / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 + s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sc, (xy + wz) * sc, (xz - wy) * sc, (xy - wz) * sc, (1 - (xx + zz)) * sc, (yz + wx) * sc, (xz + wy) * sc, (yz - wx) * sc, (1 - (xx + yy)) * sc, x, y, z);
        }

        // kid68(mesh, n, base, pv, rx, rz): m = base · (makeRotationFromEuler(rx, 0, rz) in the 'YXZ' order put68 left it in, moved to pv)
        void Kid(double[] m, double[] bs, double rx, double rz)
        {
            double a = Math.Cos(rx), b = Math.Sin(rx), e = Math.Cos(rz), f = Math.Sin(rz);
            Set(w4, e, a * f, f * b, -f, a * e, e * b, 0, -b, a, PV[0], PV[1], PV[2]);
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    m[j * 4 + r] = bs[r] * w4[j * 4] + bs[4 + r] * w4[j * 4 + 1] + bs[8 + r] * w4[j * 4 + 2] + bs[12 + r] * w4[j * 4 + 3];
        }

        double[] At(int k, double dd) { double sg = k == 0 ? -1 : 1; return new[] { Duel0.Mx + Duel0.Dx * sg * dd, Duel0.Mz + Duel0.Dz * sg * dd }; }
        Fight Duel0;   // the duel being stepped (D), kept while MFL.duel may already be null

        // put(k, dd, p, hd, rz) in the duel: the ram at its place on the line, turning to face the other
        void PutRam(int k, double dd, double p, double hd, double rz, double h)
        {
            var q = M[k]; var P = At(k, dd); double sg = k == 0 ? -1 : 1;
            q.X = P[0]; q.Z = P[1]; q.Tx = q.X; q.Tz = q.Z;
            q.A = Turn(q.A, Math.Atan2(-Duel0.Dx * sg, -Duel0.Dz * sg), Math.Min(1, h * 8)); q.Pitch = p; q.Hd = hd; q.Rz = rz;
        }

        // updateMfl370(dt, t)
        Berths room;
        public void Update(double dt, double t)
        {
            bool bas = lands.LandOpen(LAND) && Eve() < .85 && CamDist() < 50 && NearLand(1.4);
            if (M.Count == 0)
            {
                K = 0; Duel = null; Dust.Clear();
                if (NB > 0) Hide();
                if (bas && (Chk -= dt) <= 0) { Chk = 2; Spawn(); }
                return;
            }
            bool on = bas && TerraMath.JsHypot(M[0].X - CamX(), M[0].Z - CamZ()) < 18;
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .5);
            if (!on && K < .02) { Hide(); M.Clear(); Duel = null; Dust.Clear(); Chk = 0; return; }
            double h = dt, mo = ReducedMotion ? 0 : 1; var D = Duel; var m0 = M[0];
            bool hear = TerraMath.JsHypot(m0.X - CamX(), m0.Z - CamZ()) < 14 && CamDist() < 34;
            if (D == null && K > .5 && (Cool -= h) <= 0) Cool = StartDuel() ? 50 + Rand() * 40 : 15;
            if (D != null)
            {
                Duel0 = D; D.T += h;
                if (D.Ph == "go")
                {
                    bool ok = true;
                    for (int k = 0; k < 2; k++) { var P = At(k, ST); if (!(TerraMath.JsHypot(M[k].X - P[0], M[k].Z - P[1]) < .06)) { ok = false; break; } }
                    if (ok) { D.Ph = "face"; D.T = 0; }
                    else if (D.T > 15) { Duel = null; Why = "late"; }
                }
                else if (D.Ph == "face")
                {
                    for (int k = 0; k < 2; k++) PutRam(k, ST, 0, -.15, 0, h);
                    if (D.T >= .7) { D.Ph = "rear"; D.T = 0; }
                }
                else if (D.Ph == "rear")
                {
                    double e = TerraMath.SStep(0, 1, D.T / .55);
                    for (int k = 0; k < 2; k++) PutRam(k, ST, -.6 * e, -.15 - .1 * e, 0, h);
                    if (D.T >= .55) { D.Ph = "lunge"; D.T = 0; }
                }
                else if (D.Ph == "lunge")
                {
                    double e = Math.Min(1, D.T / .42), dd = ST - (ST - HIT) * e * e;
                    for (int k = 0; k < 2; k++) PutRam(k, dd, -.6 + .75 * TerraMath.SStep(0, 1, e), -.25 + .95 * e, 0, h);
                    if (D.T >= .42)
                    {
                        D.Ph = "recoil"; D.T = 0; Clashes++;
                        double y = land.StandY(D.Mx, D.Mz) + .32;
                        for (int q = 0; q < 8; q++)
                        {
                            double a = Rand() * 6.283;
                            var p = new Puff { X = D.Mx + TerraMath.Wdx(D.Mx, D.Mz), Y = y, Z = D.Mz + TerraMath.Wdz(D.Mx, D.Mz), Vx = Math.Sin(a) * .25, Vz = Math.Cos(a) * .25 };
                            p.Vy = .1 + Rand() * .15; Dust.Add(p);
                        }
                        if (Dust.Count > 8) Dust.RemoveRange(0, Dust.Count - 8);
                        if (hear)
                        {
                            Tone?.Invoke(1150, .05, .035, "square", 720, 0); Tone?.Invoke(560, .09, .025, "square", 300, .02);
                            if (!Said)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
                            }
                        }
                    }
                }
                else if (D.Ph == "recoil")
                {
                    double e = Math.Min(1, D.T / .3);
                    for (int k = 0; k < 2; k++) PutRam(k, HIT + .11 * e, .15 * (1 - e), .7 - .2 * e, 0, h);
                    if (D.T >= .3) { D.Ph = "daze"; D.T = 0; }
                }
                else if (D.Ph == "daze")
                {
                    for (int k = 0; k < 2; k++) PutRam(k, HIT + .11, 0, .5, .22 * Math.Sin(D.T * 16 + k) * Math.Max(0, 1 - D.T / 1.1) * mo, h);
                    if (D.T >= 1.1) { D.R++; D.T = 0; D.Ph = D.R < D.Rounds ? "back" : "end"; }
                }
                else if (D.Ph == "back")
                {
                    double e = TerraMath.SStep(0, 1, Math.Min(1, D.T / 1.2));
                    for (int k = 0; k < 2; k++) PutRam(k, HIT + .11 + (ST - HIT - .11) * e, 0, .3, 0, h);
                    if (D.T >= 1.2) { D.Ph = "rear"; D.T = 0; }
                }
                if (D.Ph == "end")
                {
                    for (int k = 0; k < 2; k++) { var q = M[k]; q.Br = 2; q.T = 3 + Rand() * 3; q.Pitch = 0; q.Rz = 0; }
                    Duel = null;
                }
                Gap = TerraMath.JsHypot(M[0].X - M[1].X, M[0].Z - M[1].Z);
            }
            var Dn = Duel; int n = 0;
            room ??= new Berths(land, M.Count, .40, .13);
            for (int k = 0; k < M.Count; k++)
            {
                var m = M[k]; bool fix = Dn != null && k < 2 && Dn.Ph != "go";
                double dx = m.Tx - m.X, dz = m.Tz - m.Z, d = TerraMath.JsHypot(dx, dz);
                if (!fix)
                {
                    if (d > .03)
                    {
                        double sp = k == 4 ? .28 : .22, st = Math.Min(d, sp * h), nx = m.X + dx / d * st, nz = m.Z + dz / d * st;
                        int c = CellAt(nx, nz), cc = CellAt(m.X, m.Z);
                        if ((c == cc || Life(c)) && Math.Abs(land.Heights[c] - land.Heights[cc]) <= 1) { m.X = nx; m.Z = nz; } else { m.Tx = m.X; m.Tz = m.Z; }
                        m.A = Turn(m.A, Math.Atan2(dx, dz), Math.Min(1, h * 1.8)); m.Br = 0; m.Hop += st * 9;
                    }
                    else if (Dn != null && k >= 2) { m.Br = 3; m.T = Math.Max(m.T, 1); m.A = Turn(m.A, Math.Atan2(Dn.Mx - m.X, Dn.Mz - m.Z), Math.Min(1, h * 1.5)); }
                    else if (!(Dn != null && k < 2) && (m.T -= h) <= 0)
                    {
                        m.T = 3 + Rand() * 6; var ewe = M[2];
                        if (k == 4 && TerraMath.JsHypot(ewe.X - m.X, ewe.Z - m.Z) > .7)
                        {
                            double x = ewe.X - Math.Sin(ewe.A) * .35, z = ewe.Z - Math.Cos(ewe.A) * .35;
                            if (Walk(m.X, m.Z, x, z)) { m.Tx = x; m.Tz = z; }
                            m.T = 1;
                        }
                        else if (k > 0 && k < 4 && TerraMath.JsHypot(m0.X - m.X, m0.Z - m.Z) > 2.2)
                        {
                            for (int q = 0; q < 10; q++)
                            {
                                double a = Rand() * 6.283, rr = .6 + Rand() * .6, x = m0.X + Math.Sin(a) * rr, z = m0.Z + Math.Cos(a) * rr;
                                if (Walk(m.X, m.Z, x, z)) { m.Tx = x; m.Tz = z; break; }
                            }
                            m.T = 1;
                        }
                        else if (Rand() < .5) { m.Br = 2; m.T = 4 + Rand() * 6; }
                        else if (Rand() < .35) m.Br = 3;
                        else
                            for (int q = 0; q < 8; q++)
                            {
                                double a = m.A + (Rand() - .5) * 2.6, rr = .4 + Rand() * .7, x = m.X + Math.Sin(a) * rr, z = m.Z + Math.Cos(a) * rr;
                                if (k == 4 && TerraMath.JsHypot(x - ewe.X, z - ewe.Z) > 1) continue;
                                if (k > 0 && TerraMath.JsHypot(x - m0.X, z - m0.Z) > 2) continue;
                                if (Walk(m.X, m.Z, x, z)) { m.Tx = x; m.Tz = z; m.Br = 0; break; }
                            }
                    }
                    bool walk = d > .03;
                    double hdT = m.Br == 2 ? 1.85 + Math.Sin(t * 2.4 + m.Ph) * .06 * mo : m.Br == 3 ? .15 : walk ? .55 : .5;
                    m.Hd += (hdT - m.Hd) * Math.Min(1, h * 1.8);
                    double pT = m.Br == 2 ? .08 : 0;
                    m.Pitch += (pT - m.Pitch) * Math.Min(1, h * 2); m.Rz = 0;
                }
                double sc = 1.25 * m.Sc * K; bool walking = !fix && d > .03;
                double gx = m.X, gz = m.Z; room.At(k, ref gx, ref gz, m.A, !fix, walking, m.Sc);   // step U889
                double yy = land.StandY(gx, gz) + (walking ? Math.Abs(Math.Sin(m.Hop)) * .008 : 0) + .11 * sc * Math.Sin(Math.Max(0, -m.Pitch));
                Put(BodyM[n], gx + TerraMath.Wdx(gx, gz), yy, gz + TerraMath.Wdz(gx, gz), m.A, m.Pitch, 0, sc);
                Kid(HeadM[n], BodyM[n], m.Hd, m.Rz);
                n++;
            }
            NB = n; room.Part(h);
            for (int q = Dust.Count - 1; q >= 0; q--)
            {
                var p = Dust[q]; p.T += h; p.X += p.Vx * h; p.Z += p.Vz * h; p.Y += p.Vy * h;
                if (p.T > .9) Dust.RemoveAt(q);
            }
            int nd = 0;
            foreach (var p in Dust) { double r = .03 + .1 * p.T; Set(DustM[nd++], r, 0, 0, 0, r, 0, 0, 0, r, p.X, p.Y, p.Z); }
            ND = nd;
        }
    }
}
