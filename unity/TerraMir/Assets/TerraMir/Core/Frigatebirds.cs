// Frigatebirds on the Bird Island (step U270), the prototype's updateFrg391 (FRG, frgSite, frgShow, frgLand, frgWings): while the Bird
// Island is open, before evening (eve < .75), without rain over .3 and the camera under 36. The place (looked for every 3 s when there
// is none or the view is 12 away and they have faded): a cell of the island within 10 of the view with 7+ of its 3 × 3 the iguanas'
// land, 3 or more from the iguanas and the penguins, on screen preferred. Three males stand within 1.1 of it (.5 apart) with red
// throat pouches that swell and shrink slowly; every 5–9 s one displays for 3–4.5 s: leans back, raises and spreads its wings, the
// pouch swells big and shivers, drumming notes near the view. Three females (white chests) soar in circles 1.4–2.4 round it, 2.6 above
// (1.2 above the ground at least), banking; every 12–20 s (the first after 8) one glides down in 3 s beside a male (.42 from him),
// stays 6–10 s facing him (he starts displaying .75 into her glide) and flies up again in 2.5 s. The wings are posed by fold (swept
// back about y, shortened when folded) and lift (about z). The chronicle and a message on the first display near the view. Looks and
// sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Frigatebirds
    {
        public const string CHRON = "frg391";       // «На Птичьем острове фрегаты раздули красные мешки»
        public const string SEEN_T = "Самцы фрегатов раздувают алые горловые мешки";
        public const int N = 3;
        public static readonly string[] STATES = { "fly", "down", "perch", "up" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Male { public int N; public double X, Z, Ry, Ph, Inf = .8, Disp, Next, Dk; }
        public sealed class Female { public int N, Mate = -1; public string St = "fly"; public double Th, R, W, Ph, X, Y, Z, Ry, T, Sx, Sy, Sz, Tx, Tz, Dur; public bool Cued; }

        // FRG
        public double K, Chk, LandT = 8, Low = 9;
        public double[] C;                          // the place [x, z], or null
        public int Sites, Disp, Landings;
        public string Why = "";
        public bool Said;
        public readonly List<Male> M = new List<Male>();
        public readonly List<Female> F = new List<Female>();
        // drawn while Shown: the males at MaleAt [x, y, z (warped), turn about y, pitch about x, size, pouch, fold, lift] and the females
        // at FemaleAt [x, y, z, turn about y, pitch about x, bank about z, size, fold, lift] (YXZ). On each body the pouch (males) at
        // (0, .15, .16) scaled .14, .13, .13 times the pouch; the right wing at (.06, .19, .02) turned fold about y, then lift about z,
        // its length times 1 - .6 clamp((fold - .3) / 1.15); the left wing at (-.06, .19, .02) turned -fold and -lift.
        public bool Shown;
        public readonly double[][] MaleAt = new double[N][], FemaleAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Iguanas igu; readonly Penguins png;

        public Frigatebirds(LandShape land, Lands lands, Iguanas igu, Penguins png, int seed = 391)
        {
            this.land = land; this.lands = lands; this.igu = igu; this.png = png;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { MaleAt[k] = new double[9]; FemaleAt[k] = new double[9]; }
        }

        public bool Ok() => lands.LandOpen(6) && Eve() < .75 && !(WetK() > .3) && CamDist() < 36;   // frgOk

        // frgSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(6)) { Why = "closed"; return false; }
            bool found = false; double bs = -1e9, bx = 0, bz = 0, cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!igu.Land(i + .5, j + .5)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 10) continue;
                    if (igu.S != null && TerraMath.JsHypot(i + .5 - igu.S[0], j + .5 - igu.S[1]) < 3) continue;
                    if (png != null && png.S != null && TerraMath.JsHypot(i + .5 - png.S[0], j + .5 - png.S[1]) < 3) continue;
                    int o = 0;
                    for (int b = j - 1; b <= j + 1; b++)
                        for (int a = i - 1; a <= i + 1; a++)
                            if (igu.Land(a + .5, b + .5)) o++;
                    if (o < 7) continue;
                    bool onScr = false;
                    if (Project != null)
                    {
                        var v = Project(i + .5, land.SampleY(i + .5, j + .5), j + .5);
                        onScr = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                    }
                    double sc = -d + (onScr ? 8 : 0) + o * .3 + TerraMath.Hash(i + 391, j) * .3 - 1.1 * Uneven(i, j);
                    if (sc > bs) { bs = sc; found = true; bx = i + .5; bz = j + .5; }
                }
            if (!found) { Why = "noground"; return false; }
            if (C == null || TerraMath.JsHypot(bx - C[0], bz - C[1]) > .01)
            {
                C = new[] { bx, bz }; K = 0; Sites++; LandT = 8; M.Clear(); F.Clear();
                for (int n = 0; n < N; n++)
                {
                    bool got = false; double px = 0, pz = 0;
                    for (int k = 0; k < (land.ArtRevision < 455 ? 30 : 160) && !got; k++)
                    {
                        double a = Rand() * 6.283, r = .3 + Rand() * (land.ArtRevision < 455 ? .8 : 1.3), x = bx + Math.Sin(a) * r, z = bz + Math.Cos(a) * r;
                        if (igu.Land(x, z) && M.TrueForAll(q => TerraMath.JsHypot(q.X - x, q.Z - z) >= (land.ArtRevision < 455 ? .5 : APART)) && Level(x, z, .30)) { got = true; px = x; pz = z; }
                    }
                    if (!got && land.ArtRevision >= 455 && M.Count > 0) continue; if (!got) { px = bx + (n - 1) * .3; pz = bz; }      // (where there is room for two there are two: step U997)
                    var o = new Male { N = n, X = px, Z = pz, Ry = Rand() * 6.283 };
                    o.Ph = Rand() * 6.283; o.Inf = .8; o.Next = n == 0 ? 3 : 5 + Rand() * 4;
                    M.Add(o);
                }
                for (int n = 0; n < N; n++)
                {
                    double w = (n % 2 == 1 ? -1 : 1) * (.25 + Rand() * .15);
                    var f = new Female { N = n, St = "fly", Th = Rand() * 6.283 };
                    f.R = 1.4 + Rand(); f.W = w; f.Ph = Rand() * 6.283;
                    F.Add(f);
                }
            }
            return true;
        }

        // frgShow(k): male k displays
        public bool Show(int k)
        {
            if (k < 0 || k >= M.Count) return false;
            M[k].Disp = 3 + Rand() * 1.5; Disp++;
            return true;
        }

        // frgLand(): a soaring female glides down beside a male
        public bool Land()
        {
            var f = F.Find(g => g.St == "fly");
            if (f == null || C == null) return false;
            int mi = (int)Math.Floor(Rand() * M.Count); var q = M[mi];
            for (int k = 0; k < 12; k++)
            {
                double a = Rand() * 6.283, x = q.X + Math.Sin(a) * .42, z = q.Z + Math.Cos(a) * .42;
                if (igu.Land(x, z) && M.TrueForAll(o => o == q || TerraMath.JsHypot(o.X - x, o.Z - z) > .38) && Level(x, z, .04))
                {
                    f.St = "down"; f.T = 0; f.Sx = f.X; f.Sy = f.Y; f.Sz = f.Z; f.Tx = x; f.Tz = z; f.Mate = mi; f.Cued = false; Landings++;
                    return true;
                }
            }
            return false;
        }

        static void Pose(double[] o, double fold, double lift) { o[7] = fold; o[8] = lift; }

        // updateFrg391(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 12;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && C != null && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12 && igu.Land(C[0], C[1]);
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; return; }
            double m = ReducedMotion ? 0 : 1, sz = K, gC = land.SampleY(C[0], C[1]);
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12;
            // the males
            for (int n = 0; n < M.Count; n++)
            {
                var q = M[n];
                if (q.Disp <= 0 && (q.Next -= d) <= 0) { q.Next = 5 + Rand() * 4; Show(n); }
                if (q.Disp > 0)
                {
                    q.Disp -= d; q.Dk = Math.Min(1, q.Dk + d * 3);
                    if (near && Rand() < d * 2.5) Tone?.Invoke(170 + Rand() * 30, .1, .007, "square", 130, 0);
                    if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f); }
                }
                else q.Dk = Math.Max(0, q.Dk - d * 2);
                double e = q.Dk, pitch = -.3 - .2 * e, fold = 1.45 - 1.1 * e, lift = .03 + (.6 + .06 * Math.Sin(t * 14 + q.Ph) * m) * e;
                q.Ry += .15 * Math.Sin(t * .4 + q.Ph) * d * m;
                q.Inf = (.72 + .18 * Math.Sin(t * .8 + q.Ph) * m) * (1 - e) + (1.25 + .07 * Math.Sin(t * 12 + q.Ph) * m) * e;
                var o = MaleAt[n];
                o[0] = q.X + TerraMath.Wdx(q.X, q.Z); o[1] = land.StandY(q.X, q.Z); o[2] = q.Z + TerraMath.Wdz(q.X, q.Z); o[3] = q.Ry; o[4] = pitch; o[5] = sz; o[6] = q.Inf;
                Pose(o, fold, lift);
            }
            // the females
            LandT -= d;
            if (LandT <= 0) { LandT = 12 + Rand() * 8; Land(); }
            for (int n = 0; n < F.Count; n++)
            {
                var f = F[n];
                double fold = .22, lift = .1 + .04 * Math.Sin(t * 1.3 + f.Ph) * m, rz = 0, pitch = 0;
                if (f.St == "fly")
                {
                    f.Th += f.W * d; FlyPos(f, gC, out f.X, out f.Y, out f.Z);
                    double sg = Math.Sign(f.W); f.Ry = Math.Atan2(Math.Cos(f.Th) * sg, -Math.Sin(f.Th) * sg); rz = -sg * .32;
                }
                else if (f.St == "down")
                {
                    double k = Math.Min(1, (f.T += d) / 3), e = TerraMath.SStep(0, 1, k), gy = land.StandY(f.Tx, f.Tz);
                    f.X = f.Sx + (f.Tx - f.Sx) * e; f.Z = f.Sz + (f.Tz - f.Sz) * e; f.Y = f.Sy + (gy - f.Sy) * e;
                    if (k < .95) f.Ry = Math.Atan2(f.Tx - f.Sx, f.Tz - f.Sz);
                    lift = .15 + .45 * k + (k > .7 ? .25 * Math.Sin(t * 11) * m : 0); pitch = -.3 * k; Low = Math.Min(Low, f.Y - land.SampleY(f.X, f.Z));
                    if (k > .75 && !f.Cued)
                    {
                        f.Cued = true;
                        if (f.Mate >= 0 && f.Mate < M.Count) { var q2 = M[f.Mate]; q2.Disp = Math.Max(q2.Disp, 4.8); Disp++; }
                    }
                    if (k >= 1) { f.St = "perch"; f.T = 0; f.Dur = 6 + Rand() * 4; }
                }
                else if (f.St == "perch")
                {
                    f.T += d;
                    if (f.Mate >= 0 && f.Mate < M.Count) { var q2 = M[f.Mate]; f.Ry = Math.Atan2(q2.X - f.X, q2.Z - f.Z); }
                    fold = 1.45; lift = .03; pitch = -.3; f.Y = land.StandY(f.X, f.Z);
                    if (f.T >= f.Dur) { f.St = "up"; f.T = 0; f.Sx = f.X; f.Sy = f.Y; f.Sz = f.Z; }
                }
                else if (f.St == "up")
                {
                    double k = Math.Min(1, (f.T += d) / 2.5), e = TerraMath.SStep(0, 1, k);
                    f.Th += f.W * d; FlyPos(f, gC, out double p0, out double p1, out double p2);
                    f.X = f.Sx + (p0 - f.Sx) * e; f.Z = f.Sz + (p2 - f.Sz) * e; f.Y = f.Sy + (p1 - f.Sy) * Math.Sqrt(e);
                    if (k < .9) f.Ry = Math.Atan2(p0 - f.Sx, p2 - f.Sz);
                    lift = .3 + .45 * Math.Sin(t * 9) * m * (1 - k); pitch = -.25 * (1 - k);
                    if (k >= 1) f.St = "fly";
                }
                var o = FemaleAt[n];
                o[0] = f.X + TerraMath.Wdx(f.X, f.Z); o[1] = f.Y; o[2] = f.Z + TerraMath.Wdz(f.X, f.Z); o[3] = f.Ry; o[4] = pitch; o[5] = rz; o[6] = sz;
                Pose(o, fold, lift);
            }
            Shown = true;
        }

        // flyPos(): the point on her circle, 2.6 over the place (1.2 over the ground at least)
        void FlyPos(Female f, double gC, out double x, out double y, out double z)
        {
            x = C[0] + Math.Sin(f.Th) * f.R; z = C[1] + Math.Cos(f.Th) * f.R;
            y = Math.Max(gC + 2.6 + .3 * Math.Sin(f.Th * 2 + f.Ph), land.SampleY(x, z) + 1.2);
        }

        // the wings' length: 1 - .6 clamp((fold - .3) / 1.15)
        public static double WingLen(double fold) => 1 - .6 * Math.Max(0, Math.Min(1, (fold - .3) / 1.15));
    }
}
