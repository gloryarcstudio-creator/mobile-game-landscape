// A giant anteater and termite mounds on a meadow of the Far land (step U274), the prototype's updateAtr395 (ATR, atrSite, atrStand,
// atrClear, atrFree, atrGo, atrNext, atrHip): while the Far land is open, before night (eve < .95), without rain over .3 and the
// camera under 34, the place within 14 of the view (and still a meadow); it fades in and out. The place (looked for every 3 s when
// there is none, or the view is 14 away, and it has faded): a meadow cell within 12 of the view with 16 or more of the 5 × 5 round
// it meadow at its height, 4.5 or more from the bustards', the rheas' and the armadillos' places, on screen preferred; three clay
// mounds within .8–2.6 of it, 1.7 apart, each with a clear stand point 1.35 from it. The anteater (1.3 times its size) ambles (.3 a
// second) to the stand point of the next mound (never the last one, in a coin-sorted order), its path clear of the others, tears it
// with a front claw (a scar on the mound that heals over 30 s), flicks its long tongue for 6–9 s while termites run about the mound,
// and after every second meal lies down 8–10 s under its tail. The chronicle and a message on the first meal near the view. Looks
// and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Anteaters
    {
        public const string CHRON = "atr395";       // «На Дальней земле муравьед разрыл термитник»
        public const string SEEN_T = "Муравьед добрался до термитника";
        public const double SZ = 1.3;               // its size (S)
        public double Grown = SZ;                  // step U1119 (Core/Stature): how large it is drawn
        public const int BUGS = 20;
        public static readonly string[] STATES = { "idle", "walk", "feed", "rest" };
        static readonly double[] TURNS = { 0, .5, -.5, 1, -1, 1.6, -1.6, 2.3, -2.3, 3.1 };
        static readonly double[][] HIPS = { new[] { -.09, .24 }, new[] { .09, .24 }, new[] { -.08, -.22 }, new[] { .08, -.22 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Mound { public double X, Z, Ry, Sc, Scar, Sa; }
        public sealed class Beast { public string St = "idle"; public int Tg = -1, Last = -1, Meals, Hit; public double X, Z, Ry, T, Dur = 1, Fx, Fz, Tx, Tz, Ph, Tng; }
        public sealed class Bug { public double A, Y, V, W, T; public int N; }

        // ATR
        public double K, Chk;
        public bool Has; public double Cx, Cz; public int Ch;   // ATR.C: the place's middle and height
        public int Sites, Feeds, Rests, Strikes, Bad, Cross;
        public string Why = "";
        public bool Said;
        public List<Mound> M = new List<Mound>();
        public Beast A;
        public readonly List<Bug> Bugs = new List<Bug>();
        // drawn while Shown (YXZ, each [x, y, z, turn about y, then about x, ...]): the body at BodyAt [.., pitch, size]; the legs with
        // LegOn at LegAt [.., swing, size] (0, 1 the front pair, 2, 3 the hind); the tail at TailAt [.., about x, then about z, size];
        // the tongue with TongueOn at TongueAt [.., about x, size, length scale]; the mounds at MoundAt [.., size]; the scars with ScarOn
        // at ScarAt [.., about x, size]; NBug termites at BugAt [.., about x, size]
        public bool Shown, TongueOn;
        public int NBug;
        public readonly double[] BodyAt = new double[6], TailAt = new double[7], TongueAt = new double[7];
        public readonly bool[] LegOn = new bool[4], ScarOn = new bool[3];
        public readonly double[][] LegAt = new double[4][], MoundAt = new double[3][], ScarAt = new double[3][], BugAt = new double[BUGS][];
        readonly LandShape land; readonly Lands lands; readonly Bustards drf; readonly Rheas rha; readonly Armadillos arm;

        public Anteaters(LandShape land, Lands lands, Bustards drf, Rheas rha, Armadillos arm, int seed = 395)
        {
            this.land = land; this.lands = lands; this.drf = drf; this.rha = rha; this.arm = arm;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 4; k++) LegAt[k] = new double[6];
            for (int k = 0; k < 3; k++) { MoundAt[k] = new double[5]; ScarAt[k] = new double[6]; }
            for (int k = 0; k < BUGS; k++) BugAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .95 && !(WetK() > .3) && CamDist() < 34;   // atrOk

        bool Cell(double x, double z, int h) => drf.Cell((int)Math.Floor(x), (int)Math.Floor(z), h);

        // atrClear(x0, z0, x1, z1, skip): the segment keeps .5 from every mound but skip
        bool Clear(double x0, double z0, double x1, double z1, int skip)
        {
            for (int n = 0; n < M.Count; n++)
            {
                if (n == skip) continue;
                var o = M[n]; double dx = x1 - x0, dz = z1 - z0, l2 = dx * dx + dz * dz;
                if (l2 == 0) l2 = 1e-9;
                double u = Math.Max(0, Math.Min(1, ((o.X - x0) * dx + (o.Z - z0) * dz) / l2));
                if (TerraMath.JsHypot(x0 + dx * u - o.X, z0 + dz * u - o.Z) < .5) return false;
            }
            return true;
        }

        // atrFree(x, z, r): no object or rock cell with its middle within r
        bool Free(double x, double z, double r)
        {
            for (int j = (int)Math.Floor(z - 1.5); j <= (int)Math.Floor(z + 1.5); j++)
                for (int i = (int)Math.Floor(x - 1.5); i <= (int)Math.Floor(x + 1.5); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if ((land.Obj[c] != 0 || land.Rock[c] != 0) && TerraMath.JsHypot(i + .5 - x, j + .5 - z) < r) return false;
                }
            return true;
        }

        // atrStand(n, x0, z0): a stand point 1.35 from mound n, facing it, reachable from (x0, z0)
        bool Stand(int n, double x0, double z0, out double sx, out double sz)
        {
            var o = M[n]; int h = Ch; double b = Math.Atan2(x0 - o.X, z0 - o.Z);
            for (int pass = 1; pass >= 0; pass--)
                foreach (double da in TURNS)
                {
                    double a = b + da, x = o.X + Math.Sin(a) * 1.35, z = o.Z + Math.Cos(a) * 1.35;
                    if (pass != 0 && TerraMath.JsHypot(x - x0, z - z0) < 1) continue;
                    if (TerraMath.JsHypot(x - Cx, z - Cz) <= 4.1 && Cell(x, z, h) && Free(x, z, .9) && Free(x - Math.Sin(a) * .55, z - Math.Cos(a) * .55, .8)
                        && Free(x + Math.Sin(a) * .6, z + Math.Cos(a) * .6, .8) && Clear(x, z, x, z, -1) && drf.Line(x0, z0, x, z, h) && Clear(x0, z0, x, z, n))
                    { sx = x; sz = z; return true; }
                }
            sx = sz = 0; return false;
        }

        // atrSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            bool found = false; double bs = -1e9, bx = 0, bz = 0, cx = CamX(), cz = CamZ(); int bh = 0;
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 12; j <= cj + 12; j++)
                for (int i = ci - 12; i <= ci + 12; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!drf.Meadow(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 12) continue;
                    if (drf.Has && TerraMath.JsHypot(i + .5 - drf.Cx, j + .5 - drf.Cz) < 4.5) continue;
                    if (rha != null && rha.Has && TerraMath.JsHypot(i + .5 - rha.Cx, j + .5 - rha.Cz) < 4.5) continue;
                    if (arm != null && arm.Has && TerraMath.JsHypot(i + .5 - arm.Cx, j + .5 - arm.Cz) < 4.5) continue;
                    int o = 0;
                    for (int b = j - 2; b <= j + 2; b++)
                        for (int a = i - 2; a <= i + 2; a++)
                            if (drf.Cell(a, b, land.Heights[c])) o++;
                    if (o < 16) continue;
                    bool onScr = false;
                    if (Project != null)
                    {
                        var v = Project(i + .5, land.SampleY(i + .5, j + .5), j + .5);
                        onScr = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                    }
                    double sc = -d + (onScr ? 8 : 0) + o * .3 + TerraMath.Hash(i + 395, j) * .3;
                    if (sc > bs) { bs = sc; found = true; bx = i + .5; bz = j + .5; bh = land.Heights[c]; }
                }
            if (!found) { Why = "nomeadow"; return false; }
            if (Has && TerraMath.JsHypot(bx - Cx, bz - Cz) <= .01) return true;
            bool kh = Has; double kx = Cx, kz = Cz; int kc = Ch; var km = M;
            Has = true; Cx = bx; Cz = bz; Ch = bh; M = new List<Mound>();
            for (int k = 0; k < 60 && M.Count < 3; k++)
            {
                double a = Rand() * 6.283, r = .8 + Rand() * 1.8, x = bx + Math.Sin(a) * r, z = bz + Math.Cos(a) * r;
                if (!Cell(x, z, bh) || !Free(x, z, .85) || M.Exists(o => TerraMath.JsHypot(o.X - x, o.Z - z) < 1.7)) continue;
                var nm = new Mound { X = x, Z = z };
                nm.Ry = Rand() * 6.283; nm.Sc = .72 + Rand() * .2;
                M.Add(nm);
                if (!Stand(M.Count - 1, bx, bz, out _, out _)) M.RemoveAt(M.Count - 1);
            }
            if (M.Count < 3) { Has = kh; Cx = kx; Cz = kz; Ch = kc; M = km; Why = "nomounds"; return false; }
            K = 0; Sites++; Bugs.Clear();
            A = new Beast { X = bx, Z = bz };
            A.Ry = Rand() * 6.283; A.Ph = Rand() * 6.283;
            return true;
        }

        // atrGo(q, p, v)
        static void Go(Beast q, double px, double pz, double v)
        {
            q.Fx = q.X; q.Fz = q.Z; q.Tx = px; q.Tz = pz; q.T = 0;
            q.Dur = Math.Max(.5, TerraMath.JsHypot(px - q.X, pz - q.Z) / v); q.Ry = Math.Atan2(px - q.X, pz - q.Z);
        }

        // atrNext(q)
        void Next(Beast q)
        {
            if (q.St == "walk")
            {
                var o = M[q.Tg]; q.Ry = Math.Atan2(o.X - q.X, o.Z - q.Z);
                q.St = "feed"; q.T = 0; q.Dur = 6 + Rand() * 3; q.Hit = 0;
                return;
            }
            if (q.St == "feed")
            {
                q.Meals++; Feeds++; q.Last = q.Tg;
                if (q.Meals % 2 == 0) { q.St = "rest"; q.T = 0; q.Dur = 8 + Rand() * 2; Rests++; return; }
            }
            var order = new List<int>();
            for (int n = 0; n < 3; n++) if (n != q.Last) order.Add(n);
            TerraMath.CoinSort(order, Rand);
            foreach (int n in order)
                if (Stand(n, q.X, q.Z, out double px, out double pz)) { q.Tg = n; q.St = "walk"; Go(q, px, pz, .3); return; }
            q.St = "idle"; q.T = 0; q.Dur = 1.5; q.Last = -1;
        }

        // atrHip(q, lx, lz, S): a point given on the body (x across, z along) on the ground
        static void Hip(Beast q, double lx, double lz, double s, out double x, out double z)
        {
            double c = Math.Cos(q.Ry), sn = Math.Sin(q.Ry);
            x = q.X + (lx * c + lz * sn) * s; z = q.Z + (-lx * sn + lz * c) * s;
        }

        // updateAtr395(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = !Has || TerraMath.JsHypot(CamX() - Cx, CamZ() - Cz) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && Has && A != null && TerraMath.JsHypot(CamX() - Cx, CamZ() - Cz) < 14 && Cell(Cx, Cz, Ch);
            K = !Has ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0) || A == null) { Shown = false; NBug = 0; return; }
            double m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - Cx, CamZ() - Cz) < 12;
            int h = Ch; var q = A; double kk = K;
            q.T += d;
            double pitch = 0, bob = 0, sw = 0, strike = 0, lie = 0;
            if (q.St == "walk")
            {
                double k = Math.Min(1, q.T / q.Dur);
                q.X = q.Fx + (q.Tx - q.Fx) * k; q.Z = q.Fz + (q.Tz - q.Fz) * k;
                q.Ph += d * 5.2; sw = Math.Sin(q.Ph) * .42 * m; bob = Math.Abs(Math.Cos(q.Ph)) * .012 * Grown * m; pitch = .04;
            }
            else if (q.St == "feed")
            {
                var o = M[q.Tg]; pitch = .14;
                if (q.T < 1.8)
                {
                    strike = Math.Max(0, Math.Sin(q.T * 7)) * m;
                    if (q.T * 7 / 6.283 > q.Hit + .25)
                    {
                        q.Hit++; Strikes++; o.Scar = Math.Min(1, o.Scar + .4); o.Sa = Math.Atan2(q.X - o.X, q.Z - o.Z);
                        if (near) Tone?.Invoke(105, .07, .012, "triangle", 70, 0);
                    }
                    q.Tng = 0;
                }
                else
                {
                    q.Tng = m != 0 ? Math.Max(0, Math.Sin((q.T - 1.8) * 7.5)) : .6; pitch = .18 + .03 * Math.Sin(t * 7.5) * m;
                    if (Bugs.Count < BUGS && Rand() < d * 12)
                    {
                        var g = new Bug { A = o.Sa + (Rand() - .5) * 1.2 };
                        g.Y = .05 + Rand() * .35; g.V = (Rand() - .5) * .6; g.W = (Rand() - .5) * .2; g.N = q.Tg;
                        Bugs.Add(g);
                    }
                    if (!Said && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                }
            }
            else if (q.St == "rest") lie = Math.Min(Math.Min(1, q.T / .8), Math.Max(0, (q.Dur - q.T) / .8));
            else if (q.St == "idle") pitch = .08 + .06 * Math.Sin(t * 2 + q.Ph) * m;
            if (q.St != "feed") q.Tng = 0;
            if (q.T >= q.Dur) Next(q);
            if (!Cell(q.X, q.Z, h)) Bad++;
            foreach (var o in M) if (TerraMath.JsHypot(q.X - o.X, q.Z - o.Z) < .45) Cross++;
            double wdx = TerraMath.Wdx(q.X, q.Z), wdz = TerraMath.Wdz(q.X, q.Z), bx = q.X + wdx, bz = q.Z + wdz, gy = land.StandY(q.X, q.Z), sk = Grown * kk, yb = gy + bob - .15 * Grown * lie * kk;
            BodyAt[0] = bx; BodyAt[1] = yb; BodyAt[2] = bz; BodyAt[3] = q.Ry; BodyAt[4] = pitch * (1 - lie); BodyAt[5] = sk;
            for (int n = 0; n < 4; n++)
            {
                LegOn[n] = !(lie > .5);
                if (!LegOn[n]) continue;
                Hip(q, HIPS[n][0], HIPS[n][1], Grown, out double px, out double pz);
                double swing = (n == 0 || n == 3 ? sw : -sw) - (n == 1 ? strike * 1.1 : 0);
                var u = LegAt[n]; u[0] = px + wdx; u[1] = yb + .26 * sk; u[2] = pz + wdz; u[3] = q.Ry; u[4] = swing; u[5] = sk * (1 - lie * .5);
            }
            Hip(q, 0, -.3, Grown, out double tx, out double tz);
            double tw = .25 * Math.Sin(t * 1.3 + q.Ph) * m * (1 - lie);
            TailAt[0] = tx + wdx; TailAt[1] = yb + .34 * sk; TailAt[2] = tz + wdz; TailAt[3] = q.Ry + tw; TailAt[4] = -.1 + lie * 3.05; TailAt[5] = lie * 1.57; TailAt[6] = sk;
            TongueOn = q.Tng > 0;
            if (TongueOn)
            {
                double cp = Math.Cos(pitch), sp = Math.Sin(pitch), ly = .29 * cp - .86 * sp, lz = .29 * sp + .86 * cp;
                TongueAt[0] = bx + Math.Sin(q.Ry) * lz * sk; TongueAt[1] = yb + ly * sk; TongueAt[2] = bz + Math.Cos(q.Ry) * lz * sk;
                TongueAt[3] = q.Ry; TongueAt[4] = pitch + .25; TongueAt[5] = sk; TongueAt[6] = .38 * sk * q.Tng;
            }
            for (int n = 0; n < 3; n++)
            {
                var o = M[n]; double oy = land.StandY(o.X, o.Z), ox = TerraMath.Wdx(o.X, o.Z), oz = TerraMath.Wdz(o.X, o.Z);
                var u = MoundAt[n]; u[0] = o.X + ox; u[1] = oy; u[2] = o.Z + oz; u[3] = o.Ry; u[4] = o.Sc * kk;
                if (o.Scar > 0 && q.Tg != n) o.Scar = Math.Max(0, o.Scar - d / 30);
                ScarOn[n] = o.Scar > 0;
                if (ScarOn[n])
                {
                    double r = .27 * o.Sc * .95;
                    var w = ScarAt[n]; w[0] = o.X + Math.Sin(o.Sa) * r + ox; w[1] = oy + .25 * o.Sc; w[2] = o.Z + Math.Cos(o.Sa) * r + oz; w[3] = o.Sa; w[4] = -.2; w[5] = o.Sc * kk * Math.Min(1, o.Scar * 1.5);
                }
            }
            double life = q.St == "feed" ? 4 : 2;
            Bugs.RemoveAll(g => (g.T += d) >= life);
            int nb = 0;
            foreach (var g in Bugs)
            {
                var o = M[g.N];
                g.A += g.W * d * m; g.Y = Math.Max(.02, Math.Min(.6, g.Y + g.V * d * m));
                if (Rand() < d * 2) g.V = -g.V;
                double r = (.32 - .2 * g.Y / .9) * o.Sc + .012;
                var u = BugAt[nb++]; u[0] = o.X + Math.Sin(g.A) * r + TerraMath.Wdx(o.X, o.Z); u[1] = land.StandY(o.X, o.Z) + g.Y * o.Sc; u[2] = o.Z + Math.Cos(g.A) * r + TerraMath.Wdz(o.X, o.Z);
                u[3] = g.A + g.V * 3; u[4] = -1.2; u[5] = kk;
            }
            NBug = nb;
            Shown = true;
        }
    }
}
