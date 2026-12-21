// Boxing hares (step U530), the prototype's updateHareBox133: in spring (no seasons in the game: any time), by day, not in rain, with
// the camera within 40, two hares box on a meadow cell within 9 of the view (45 s in, then 90 to 150 s after each visit; 20 s while
// there is no place). The cell: hare ground (hareOk) away from the houses (hareFar), nothing on it, not on the shore, its four
// neighbours hare ground at the same height and dry, nobody within 2.5; one of the three nearest the view. The hares hop in from
// opposite sides (1.5 away), rear up face to face and punch with their front paws, chase round a circle of .42, box again (three
// rounds), then run off 2.4 and fade out. A resident within 1.4 sends them off at once. Running hares use the ordinary hare look,
// standing ones an upright one with two paws that stretch forward. The first bout near the view goes into the chronicle, with a
// message. Looks only: the thumps are not ported (their random draws are), nothing is saved. Everything is given as three.js
// matrices (16 numbers, column by column, prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BoxHare
    {
        public int K;
        public double X, Z, Tx, Tz, Rot, Hp, Y, G;
        public bool Up;
        public readonly double[] Pz = new double[2];
    }

    public sealed class HareBox
    {
        public const string CHRON = "hbox1";       // «Весной на лугу впервые боксировали зайцы»
        public const string SAY = "Зайцы боксируют на лугу";
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Season;                   // spring before .6, not the sand or jungle look (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, bool> FolkNear;   // a resident within r of (x, z)
        public Func<double, double, bool> Busy;     // another scene at (x, z) (the game only; the prototype has none)
        public Action<double> Tone;                 // the thump's pitch
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // HB
        public string St = "off", Why = "";
        public int C = -1, N, Rounds;
        public double Cool = 45, Cx, Cz, U, D = 1, A0;
        public bool Said;
        public readonly BoxHare[] H = { new BoxHare { K = 0 }, new BoxHare { K = 1 } };
        // drawn: NRun running hares (RunM, the hare look), NUp standing ones (UpM, hb_up) and NPaw paws (PawM, hb_paw)
        public int NRun, NUp, NPaw;
        public readonly double[][] RunM = { new double[16], new double[16] }, UpM = { new double[16], new double[16] },
                                   PawM = { new double[16], new double[16], new double[16], new double[16] };
        readonly LandShape land; readonly Construction sites; readonly Folk folk; readonly Hares hares;

        public HareBox(LandShape land, Construction sites, Folk folk, Hares hares, int seed = 133)
        {
            this.land = land; this.sites = sites; this.folk = folk; this.hares = hares;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // hbOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .6 && !((RainK != null ? RainK() : 0) > .3);

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // hbStart()
        bool Start()
        {
            const int R = 9;
            var L = new List<KeyValuePair<double, int>>();
            int ti = (int)Math.Floor(CamX()), tj = (int)Math.Floor(CamZ());
            for (int j = tj - R; j <= tj + R; j++)
                for (int i = ti - R; i <= ti + R; i++)
                {
                    if (i < 2 || j < 2 || !land.Inb(i + 2, j + 2)) continue;
                    int c = land.Idx(i, j), h = land.Heights[c];
                    if (!hares.Ok(c) || land.Obj[c] != 0 || folk.IsShore(c) || !hares.Far(c)) continue;
                    bool bad = false;
                    foreach (var d in DIRS)
                    {
                        int n = land.Idx(i + d[0], j + d[1]);
                        if (!hares.Ok(n) || land.Heights[n] != h || sites.WaterAt(n)) { bad = true; break; }
                    }
                    if (bad || FolkNear != null && FolkNear(i + .5, j + .5, 2.5) || Busy != null && Busy(i + .5, j + .5)) continue;
                    L.Add(new KeyValuePair<double, int>(TerraMath.JsHypot(i + .5 - CamX(), j + .5 - CamZ()), c));
                }
            if (L.Count == 0) { Why = "no meadow"; return false; }
            // a stable sort by distance, as the page's Array.sort
            var order = new int[L.Count];
            for (int k = 0; k < order.Length; k++) order[k] = k;
            Array.Sort(order, (p, q) => { int s = L[p].Key.CompareTo(L[q].Key); return s != 0 ? s : p.CompareTo(q); });
            int cc = L[order[(int)Math.Floor(Rand() * Math.Min(3, L.Count))]].Value, ci = cc % land.W, cj = cc / land.W;
            double a = Rand() * 6.283, cx = ci + .5, cz = cj + .5;
            St = "in"; C = cc; Cx = cx; Cz = cz; U = 0; D = 6; N = 0; A0 = a; Why = "ok";
            foreach (var o in H)
            {
                double s = o.K != 0 ? -1 : 1;
                o.X = cx + Math.Sin(a) * 1.5 * s; o.Z = cz + Math.Cos(a) * 1.5 * s; o.Tx = cx + Math.Sin(a) * .13 * s; o.Tz = cz + Math.Cos(a) * .13 * s;
                o.Rot = a + (o.K != 0 ? 0 : Math.PI); o.Up = false; o.Hp = o.K * .5; o.Y = 0; o.G = 0; o.Pz[0] = o.Pz[1] = 0;
            }
            return true;
        }

        // hbHop(o, dt, sp)
        static bool Hop(BoxHare o, double dt, double sp)
        {
            double dx = o.Tx - o.X, dz = o.Tz - o.Z, d = TerraMath.JsHypot(dx, dz);
            if (d < .01) { o.Y = 0; return true; }
            double st = Math.Min(d, sp * dt);
            o.X += dx / d * st; o.Z += dz / d * st; o.Rot = Math.Atan2(dx, dz); o.Hp += dt * (sp > 2 ? 5 : 3.6);
            o.Y = Math.Abs(Math.Sin(o.Hp * Math.PI)) * (sp > 2 ? .12 : .08);
            return false;
        }

        // hbBox()
        void Box()
        {
            BoxHare A = H[0], B = H[1];
            double mx = (A.X + B.X) / 2, mz = (A.Z + B.Z) / 2, dx = A.X - B.X, dz = A.Z - B.Z, d = TerraMath.JsHypot(dx, dz);
            if (d == 0) d = 1;
            A.X = mx + dx / d * .13; A.Z = mz + dz / d * .13; B.X = mx - dx / d * .13; B.Z = mz - dz / d * .13;
            A.Rot = Math.Atan2(-dx, -dz); B.Rot = Math.Atan2(dx, dz);
            St = "box"; U = 0; D = 2.2 + Rand() * .9;
            foreach (var o in H) { o.Up = true; o.Y = 0; }
        }

        // hbOff()
        public void Off()
        {
            if (St == "out" || St == "off") return;
            St = "out"; U = 0; D = 1.5;
            BoxHare A = H[0], B = H[1];
            double a = Math.Atan2(A.X - B.X, A.Z - B.Z) + (Rand() - .5) * .8;
            foreach (var o in H)
            {
                double s = o.K != 0 ? -1 : 1;
                o.Up = false; o.Tx = o.X + Math.Sin(a) * 2.4 * s; o.Tz = o.Z + Math.Cos(a) * 2.4 * s;
            }
        }

        // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ and the scale (sx, sy, sz)
        static void Compose(double[] m, double x, double y, double z, double yaw, double pitch, double sx, double sy, double sz)
        {
            double a = Math.Cos(pitch), b = Math.Sin(pitch), c = Math.Cos(yaw), d = Math.Sin(yaw);
            m[0] = c * sx; m[1] = 0; m[2] = -d * sx; m[3] = 0;
            m[4] = d * b * sy; m[5] = a * sy; m[6] = c * b * sy; m[7] = 0;
            m[8] = a * d * sz; m[9] = -b * sz; m[10] = a * c * sz; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        // updateHareBox133(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                NRun = NUp = NPaw = 0;
                if (!Ok() || CamDist() > 40 || (Cool -= dt) > 0) return;
                Cool = Start() ? 90 + Rand() * 60 : 20;
                return;
            }
            U += dt;
            if (St != "out" && (FolkNear != null && FolkNear(Cx, Cz, 1.4) || !Ok())) Off();
            BoxHare A = H[0], B = H[1];
            if (St == "in")
            {
                bool a = Hop(A, dt, 1.3), b = Hop(B, dt, 1.3);
                if (a && b || U > 6) Box();
            }
            else if (St == "box")
            {
                foreach (var o in H)
                {
                    o.Y = Math.Abs(Math.Sin(U * 5 + o.K * 1.3)) * .03;
                    for (int p = 0; p < 2; p++) o.Pz[p] = Math.Max(0, Math.Sin(U * 13 + o.K * 1.6 + p * Math.PI));
                }
                if (NearCam(C) && Math.Floor((U - dt) * 3.2) != Math.Floor(U * 3.2)) { double f = 150 + Rand() * 40; Tone?.Invoke(f); }
                if (U > D)
                {
                    N++; Rounds++;
                    if (N >= 3) Off();
                    else { St = "chase"; U = 0; D = 2.2 + Rand() * .8; A0 = Math.Atan2(A.X - Cx, A.Z - Cz); A.Up = B.Up = false; }
                }
            }
            else if (St == "chase")
            {
                const double w = 2.7, R = .42;
                foreach (var o in H)
                {
                    double a = A0 + U * w - (o.K != 0 ? 1 : 0), r = Math.Min(R, .13 + U * .6);
                    o.X = Cx + Math.Sin(a) * r; o.Z = Cz + Math.Cos(a) * r; o.Rot = a + Math.PI / 2; o.Hp += dt * 5; o.Y = Math.Abs(Math.Sin(o.Hp * Math.PI)) * .1;
                }
                if (U > D) Box();
            }
            else if (St == "out")
            {
                foreach (var o in H) Hop(o, dt, 2.2);
                if (U > D) { St = "off"; Cool = Math.Max(Cool, 90 + Rand() * 60); NRun = NUp = NPaw = 0; return; }
            }
            if (!Said && St == "box" && NearCam(C))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
            int nr = 0, nu = 0, np = 0;
            const double sc = 1.3;
            foreach (var o in H)
            {
                o.G = St == "out" ? Math.Max(0, Math.Min(1, (D - U) / .5)) : Math.Min(1, o.G + dt * 2);
                double g = o.G * sc, gx = o.X + TerraMath.Wdx(o.X, o.Z), gz = o.Z + TerraMath.Wdz(o.X, o.Z), gy = land.StandY(o.X, o.Z);
                if (o.Up)
                {
                    Compose(UpM[nu++], gx, gy + o.Y, gz, o.Rot, -.08, g, g, g);
                    for (int p = 0; p < 2; p++)
                    {
                        double s = p != 0 ? -1 : 1, fx = Math.Sin(o.Rot), fz = Math.Cos(o.Rot), rx = fz, rz = -fx;
                        Compose(PawM[np++], gx + rx * .032 * s * g + fx * .035 * g, gy + o.Y + (.17 + .03 * o.Pz[p]) * g, gz + rz * .032 * s * g + fz * .035 * g,
                                o.Rot, -.25 - .35 * o.Pz[p], g, g, g * (.7 + .8 * o.Pz[p]));
                    }
                }
                else Compose(RunM[nr++], gx, gy + o.Y, gz, o.Rot, .12, g, g, g);
            }
            NRun = nr; NUp = nu; NPaw = np;
        }
    }
}
