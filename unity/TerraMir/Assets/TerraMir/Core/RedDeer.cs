// Red deer on the Far land (step U419), the prototype's updateDeer347 (DER, der, derScare): while land 5 is open, by day and
// evening (eve under .85), with the camera within 50 and the view near the land (within 1.4 of its oval), the herd fades in (and
// out) at half a second; it is placed near the view (the best wild ground spot of 30 tries within 5) when first shown and cleared
// when the scene is off or the stag stands off the wild ground. A stag (1.12 times, with antlers), two hinds and a fawn (.62)
// following the first hind. Each walks .2 a second (the fawn .3) to its target, grazes (head down), listens (head up) or picks a
// new spot within 1.8 every 3 to 9 s; the hinds keep within 2.8 of the stag and the fawn within .9 of its mother, and the stag
// waits for the hinds. The view coming within 2.2 of the stag (closer than 15, at most every 20 s) or a fright every 70 to 140 s
// sends the herd running 1.35 a second, 3.6 to 5.4 away (a bark when near), for up to 7 s; then each listens 2 to 5 s. The
// chronicle notes the herd. Looks and sound only: nothing is saved. Drinking at the brook (v356, step U424) comes through
// CanDrink and LeadToDrink (DeerDrink sets them); without them that turn never comes, as in the page with DRK.cool far off. The
// fawn's play (v366, step U433) comes through Fawn (FawnPlay); without it that turn never comes, as in the page with FWN.cool far
// off.
// Drawn: the bodies and heads as three.js matrices, the antlers on the stag's head.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class RedDeer
    {
        public const string CHRON = "deer347";      // «На лугах Дальней земли пасутся олени»
        public const int N = 4;                     // DER_N
        const int LAND = 5;
        const double CX = 28, CZ = 87.6, RX = 25, RZ = 8;   // LANDS[5]: the Far land's oval
        static readonly double[] OFFS = { 0, .45, -.45, .9, -.9, 1.4, -1.4, 2, -2, 2.6, -2.6 };
        // the deer's tints (DER_COL, linear): the stag, the hinds, the fawn
        public static readonly double[][] COL = { new[] { .92, .86, .82 }, new[] { 1.0, 1, 1 }, new[] { .95, .95, .93 }, new[] { 1.15, 1.1, 1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)
        // step U424: DRK.cool <= 0 and the brook shown; derDrink(), the number of deer sent to drink (0: none)
        public Func<bool> CanDrink;
        public Func<int> LeadToDrink;
        // step U433: the fawn's play (FWN), or null: its clock runs and its try comes only when it is set
        public FawnPlay Fawn;

        // br: 0 walking or standing, 2 grazing, 3 listening, 4 drinking (v356); Drink: the brook point it goes to drink at (m.drink)
        // Play: the fawn's game round its mother (m.play, step U433), or null
        public sealed class Animal { public double X, Z, A, Tx, Tz, Hd = .3, T, Ph, Sc, Hop, Pitch; public int Br; public bool Run; public DrinkAt Drink; public FawnPlay.Game Play; }
        // m.drink: the point on the brook (grid coordinates) and its sample
        public sealed class DrinkAt { public double X, Z; public int Q; }

        // DER
        public double K, Sc = 90, Cool, RunT;
        public int Startles, Barks, CamScares;
        public readonly List<Animal> D = new List<Animal>();
        // drawn while Shown: NB deer at BodyM (put68: Euler (pitch, a, 0, 'YXZ'), size 1.25 · sc · K), each head at HeadM (body ·
        // turned hd about x, moved to (0, .4, .2)) and, with the stag, the antlers at AntM (the stag's head)
        public bool Shown;
        public int NB;
        public readonly double[][] BodyM = new double[N][], HeadM = new double[N][];
        public readonly double[] AntM = new double[16];
        readonly double[] w4 = new double[16];
        readonly LandShape land; readonly Lands lands;

        public RedDeer(LandShape land, Lands lands, int seed = 347)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; HeadM[k] = new double[16]; }
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // lifeGround68(c, 5, tr)
        public bool Life(int c, bool tr)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == LAND && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || (tr && o == Flora.T_TREE)) && !lands.Hidden(c) && !land.Drowned(c);
        }

        // walk68(5, x0, z0, x1, z1, true)
        public bool Walk(double x0, double z0, double x1, double z1)
        {
            double d = TerraMath.JsHypot(x1 - x0, z1 - z0); int n = (int)Math.Ceiling(d * 2), pc = CellAt(x0, z0);
            if (!land.Inb((int)Math.Floor(x1), (int)Math.Floor(z1))) return false;
            for (int q = 1; q <= n; q++)
            {
                int c = CellAt(x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n);
                if (!Life(c, true) || Math.Abs(land.Heights[c] - land.Heights[pc]) > 1) return false;
                pc = c;
            }
            return land.Obj[CellAt(x1, z1)] != Flora.T_TREE && land.DryWay(x0, z0, x1, z1);      // step U1165: the coast of Glory's island is smooth, corners of its cells lie in the sea
        }

        // spot68(5, cx, cz, r): of 30 random cells within r, the wild ground one with the most such ground round it, near the middle
        int Spot(double cx, double cz, double r)
        {
            int best = -1; double bs = -1e9;
            for (int n = 0; n < 30; n++)
            {
                int i = (int)Math.Floor(cx + (Rand() - .5) * 2 * r), j = (int)Math.Floor(cz + (Rand() - .5) * 2 * r);
                if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j);
                if (!Life(c, false)) continue;
                int o = 0;
                for (int y = j - 2; y <= j + 2; y++)
                    for (int x = i - 2; x <= i + 2; x++)
                        if (land.Inb(x, y) && Life(land.Idx(x, y), false)) o++;
                double sc = o - TerraMath.JsHypot(i + .5 - cx, j + .5 - cz) * .6;
                if (sc > bs) { bs = sc; best = c; }
            }
            return best;
        }

        bool NearLand(double f) => TerraMath.JsHypot((CamX() - CX) / RX, (CamZ() - CZ) / RZ) < f;   // nearLand68(5, f)
        bool NearBy(double x, double z, double r) => TerraMath.JsHypot(x - CamX(), z - CamZ()) < r && CamDist() < 45;   // nearBy58

        static double Wrap(double da)
        {
            while (da > Math.PI) da -= 6.283;
            while (da < -Math.PI) da += 6.283;
            return da;
        }

        // derScare(x, z): the stag picks a way 3.6–5.4 away from (x, z), the others keep their places round him
        public bool Scare(double x, double z)
        {
            if (D.Count < N || RunT > 0) return false;
            if (D[3].Play != null) { D[3].Play = null; D[3].T = 1; if (D[1].T > 50) D[1].T = 1; }
            var s = D[0]; double ux = s.X - x, uz = s.Z - z, L = TerraMath.JsHypot(ux, uz);
            if (L < .05) { double a = Rand() * 6.283; ux = Math.Sin(a); uz = Math.Cos(a); L = 1; }
            ux /= L; uz /= L;
            double sx = 0, sz = 0; bool ok0 = false; double dd = 3.6 + Rand() * 1.8;
            foreach (var off in OFFS)
            {
                double a = Math.Atan2(ux, uz) + off + (Rand() - .5) * .3; sx = s.X + Math.Sin(a) * dd; sz = s.Z + Math.Cos(a) * dd;
                if (Walk(s.X, s.Z, sx, sz)) { ok0 = true; break; }
            }
            if (!ok0) return false;
            foreach (var m in D) m.Drink = null;
            s.Tx = sx; s.Tz = sz; s.Run = true; s.Br = 0;
            for (int k = 1; k < D.Count; k++)
            {
                var m = D[k]; bool ok = false;
                for (int q = 0; q < 10 && !ok; q++)
                {
                    double f = q < 4 ? .6 : .3, r = q < 4 ? 0 : .4 + Rand() * .6, a = Rand() * 6.283, tx = sx + (m.X - s.X) * f + Math.Sin(a) * r, tz = sz + (m.Z - s.Z) * f + Math.Cos(a) * r;
                    if (Walk(m.X, m.Z, tx, tz)) { m.Tx = tx; m.Tz = tz; ok = true; }
                }
                m.Run = ok; m.Br = 0;
            }
            RunT = 7; Startles++;
            if (NearBy(s.X, s.Z, 16))
            {
                Barks++;
                Tone?.Invoke(300, .14, .012, "sawtooth", 190, 0); Tone?.Invoke(280, .12, .01, "sawtooth", 180, .38);
            }
            return true;
        }

        void Hide() { Shown = false; NB = 0; }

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

        // kid68(mesh, n, base, pv, rx): m = base · (turned rx about x, moved to pv)
        void Kid(double[] m, double[] bs, double px, double py, double pz, double rx)
        {
            double a = Math.Cos(rx), b = Math.Sin(rx);
            Set(w4, 1, 0, 0, 0, a, b, 0, -b, a, px, py, pz);
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    m[j * 4 + r] = bs[r] * w4[j * 4] + bs[4 + r] * w4[j * 4 + 1] + bs[8 + r] * w4[j * 4 + 2] + bs[12 + r] * w4[j * 4 + 3];
        }

        // updateDeer347(dt, t)
        public void Update(double dt, double t)
        {
            bool on = lands.LandOpen(LAND) && Eve() < .85 && CamDist() < 50 && NearLand(1.4);
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .5);
            if (K < .02) { Hide(); if (!on) D.Clear(); return; }
            if (D.Count > 0 && !Life(CellAt(D[0].X, D[0].Z), true)) D.Clear();
            if (D.Count == 0)
            {
                int c0 = Spot(TerraMath.Clamp(CamX(), CX - RX + 3, CX + RX - 3), TerraMath.Clamp(CamZ(), CZ - RZ + 2, CZ + RZ - 2), 5);
                if (c0 < 0) { Hide(); return; }
                double x0 = c0 % land.W + .5, z0 = c0 / land.W + .5;
                for (int k = 0; k < N; k++)
                {
                    double x = x0, z = z0;
                    for (int q = 0; q < 14; q++)
                    {
                        double a = Rand() * 6.283, r = (k == 0 ? 1.3 : .5) + Rand() * .8, xx = x0 + Math.Cos(a) * r, zz = z0 + Math.Sin(a) * r;
                        if (Walk(x0, z0, xx, zz)) { x = xx; z = zz; break; }
                    }
                    var m = new Animal { X = x, Z = z };
                    m.A = Rand() * 6.283; m.Tx = x; m.Tz = z; m.T = 1 + Rand() * 4; m.Ph = Rand() * 6.283; m.Sc = k == 3 ? .62 : k == 0 ? 1.12 : 1;
                    D.Add(m);
                }
                RunT = 0;
            }
            if (RunT > 0)
            {
                RunT -= dt;
                if (RunT <= 0 || D.TrueForAll(m => !m.Run))
                {
                    RunT = 0;
                    foreach (var m in D)
                    {
                        if (m.Run) { m.Tx = m.X; m.Tz = m.Z; m.Run = false; }
                        m.Br = 3; m.T = 2 + Rand() * 3;
                    }
                }
            }
            else
            {
                Cool -= dt; var s = D[0];
                if (Cool <= 0 && CamDist() < 15 && TerraMath.JsHypot(CamX() - s.X, CamZ() - s.Z) < 2.2) { Cool = 20; if (Scare(CamX(), CamZ())) CamScares++; }
                else if ((Sc -= dt) <= 0) { Sc = 70 + Rand() * 70; double a = Rand() * 6.283; Scare(s.X + Math.Sin(a) * 2, s.Z + Math.Cos(a) * 2); }
            }
            if (D.Count == N && Fawn != null) { Fawn.Cool -= dt; if (D[3].Play != null) Fawn.Tick(D[3], D[1], dt); }   // step U433
            int n = 0;
            for (int k = 0; k < D.Count; k++)
            {
                var m = D[k]; double dx = m.Tx - m.X, dz = m.Tz - m.Z, d = TerraMath.JsHypot(dx, dz);
                if (d > .03)
                {
                    double sp = m.Run ? 1.35 * (k == 3 ? 1.1 : 1) : (k == 3 ? .3 : .2), st = Math.Min(d, sp * dt), nx = m.X + dx / d * st, nz = m.Z + dz / d * st;
                    int c = CellAt(nx, nz), cc = CellAt(m.X, m.Z);
                    if ((c == cc || Life(c, true)) && Math.Abs(land.Heights[c] - land.Heights[cc]) <= 1) { m.X = nx; m.Z = nz; } else { m.Tx = m.X; m.Tz = m.Z; }
                    m.A += Wrap(Math.Atan2(dx, dz) - m.A) * Math.Min(1, dt * (m.Run ? 5 : 1.8));
                    if (!m.Run) m.Br = 0;
                    m.Hop += st * (m.Run ? 7.5 : 9);
                }
                else
                {
                    if (m.Run) { m.Run = false; m.Br = 3; m.T = 2 + Rand() * 3; }
                    if (m.Drink != null && m.Br != 4)
                    {
                        if (TerraMath.JsHypot(m.Drink.X - m.X, m.Drink.Z - m.Z) > .6) { m.Drink = null; m.Br = 2; m.T = 3; }
                        else
                        {
                            double rem = 0;
                            foreach (var o in D) if (o != m && o.Drink != null && o.Br != 4) rem = Math.Max(rem, TerraMath.JsHypot(o.Tx - o.X, o.Tz - o.Z));
                            m.Br = 4; m.T = 7 + Rand() * 4 + Math.Min(12, rem / .2);
                        }
                    }
                    if (m.Br == 4 && m.Drink != null)
                    {
                        m.A += Wrap(Math.Atan2(m.Drink.X - m.X, m.Drink.Z - m.Z) - m.A) * Math.Min(1, dt * 2.2);
                        if (m.T - dt <= 0) { m.Drink = null; m.Br = 3; }
                    }
                    if ((m.T -= dt) <= 0)
                    {
                        m.T = 3 + Rand() * 6; var mom = D[1];
                        if (k == 3 && m.Play != null) { m.T = 99; }
                        else if (k == 3 && TerraMath.JsHypot(mom.X - m.X, mom.Z - m.Z) > .9)
                        {
                            double x = mom.X - Math.Sin(mom.A) * .45, z = mom.Z - Math.Cos(mom.A) * .45;
                            if (Walk(m.X, m.Z, x, z)) { m.Tx = x; m.Tz = z; }
                            m.T = 1;
                        }
                        else if ((k == 1 || k == 2) && TerraMath.JsHypot(D[0].X - m.X, D[0].Z - m.Z) > 2.8)
                        {
                            var s0 = D[0];
                            for (int q = 0; q < 10; q++)
                            {
                                double a = Rand() * 6.283, r = .8 + Rand() * .6, x = s0.X + Math.Sin(a) * r, z = s0.Z + Math.Cos(a) * r;
                                if (Walk(m.X, m.Z, x, z)) { m.Tx = x; m.Tz = z; m.Br = 0; break; }
                            }
                            m.T = 1;
                        }
                        else if (k == 0 && (TerraMath.JsHypot(D[1].X - m.X, D[1].Z - m.Z) > 2.8 || TerraMath.JsHypot(D[2].X - m.X, D[2].Z - m.Z) > 2.8)) { m.Br = 2; m.T = 2; }
                        else if (k == 0 && CanDrink != null && CanDrink() && Rand() < .5 && LeadToDrink() != 0) { }
                        else if (k == 3 && Fawn != null && Fawn.Cool <= 0 && Rand() < .4 && Fawn.Try(m, mom)) { }   // step U433
                        else if (Rand() < .5) { m.Br = 2; m.T = 4 + Rand() * 7; }
                        else if (Rand() < .35) m.Br = 3;
                        else
                            for (int q = 0; q < 8; q++)
                            {
                                double a = m.A + (Rand() - .5) * 2.6, r = .5 + Rand() * 1.3, x = m.X + Math.Sin(a) * r, z = m.Z + Math.Cos(a) * r;
                                if (k == 3 && TerraMath.JsHypot(x - mom.X, z - mom.Z) > 1.2) continue;
                                if (k != 0 && TerraMath.JsHypot(x - D[0].X, z - D[0].Z) > 3.5) continue;
                                if (Walk(m.X, m.Z, x, z)) { m.Tx = x; m.Tz = z; m.Br = 0; break; }
                            }
                    }
                }
                bool walking = d > .03, run = m.Run && walking;
                double hdT = run ? -.1 : m.Br == 4 ? 2.45 + Math.Sin(t * 6 + m.Ph) * .05 : m.Br == 2 ? 2.25 + Math.Sin(t * 2.6 + m.Ph) * .06 : m.Br == 3 ? -.18 : walking ? .45 : .25;
                m.Hd += (hdT - m.Hd) * Math.Min(1, dt * (run ? 4 : 1.8));
                double pT = run ? .2 * Math.Sin(m.Hop) : m.Br == 2 ? .1 : m.Br == 4 ? .16 : 0;
                m.Pitch += (pT - m.Pitch) * Math.Min(1, dt * (run ? 12 : 2));
                double sc = 1.25 * m.Sc * K, y = land.StandY(m.X, m.Z) + (run ? Math.Abs(Math.Sin(m.Hop)) * .16 * m.Sc : walking ? Math.Abs(Math.Sin(m.Hop)) * .008 : 0);
                Put(BodyM[n], m.X + TerraMath.Wdx(m.X, m.Z), y, m.Z + TerraMath.Wdz(m.X, m.Z), m.A, m.Pitch, 0, sc);
                Kid(HeadM[n], BodyM[n], 0, .4, .2, m.Hd);
                if (k == 0) Array.Copy(HeadM[n], AntM, 16);
                n++;
            }
            NB = n; Shown = n > 0;
            if (n > 0 && K > .7) ChronOnce?.Invoke(CHRON);
        }
    }
}
