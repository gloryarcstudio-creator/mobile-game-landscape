// Howler monkeys on the Far land (step U284), the prototype's updateHwl405 (HWL, hwlSite, hwlChorus): while the Far land is open,
// before late evening (eve < .9), without rain over .3 and the camera under 34, the pair of trees within 14 of the view and both
// still standing; they fade in and out. The pair (looked for every 3 s when there is none, the view is 14 away or a tree is gone,
// and it has faded): two free Far land trees within 9 of the view (not the toucans', the capuchins', the sloth's or the harpy's, 4
// from the toucans' and capuchins' groves, not the blooming ipe group), 1.2–2.6 apart, tops within .5 in height. Two monkeys on
// each crown top, .2 to each side, facing outward. A chorus every 25–40 s by day, 8–14 s at dusk (eve over .35): each starts .3 s
// after the one before and roars 3–4 s (head up, jaw open, throat out, the body leaning), three low tones when near. Between, they
// look about and sway their tails. The toucans and capuchins keep off their trees. The chronicle and a message on the first chorus
// near. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Howlers
    {
        public const string CHRON = "hwl405";       // «На Дальней земле хором заревели обезьяны-ревуны, слышно далеко-далеко»
        public const string SEEN_T = "Ревуны ревут хором";
        public const int N = 4;
        public const double SZ = .9;
        static readonly int[][] SEATS = { new[] { 0, -1 }, new[] { 0, 1 }, new[] { 1, -1 }, new[] { 1, 1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // a monkey: its tree (0 or 1), place off the top, turn, howl, howl time (-1 when not howling), delay and length, look
        // (time to the next, target, now), phase
        public sealed class Monkey { public int Ti; public double Ox, Oz, Ry, Howl, Ht = -1, Dl, Hd, Look, Lt, La, Ph; }

        // HWL
        public double K, Chk, Next = 4;
        public double[] C;                          // the pair's middle [x, z], kept when a tree is gone
        public readonly List<int> T = new List<int>();   // the two trees
        public int Sites, Choruses, Roars, Bad, Share;
        public string Why = "";
        public bool Said;
        public readonly List<Monkey> A = new List<Monkey>();
        // drawn (YXZ, each [x, y, z, turn about y, then about x, size]): NDrawn monkeys, each a body at BodyAt [.., lean], a head at
        // HeadAt [.., pitch], a jaw at JawAt [.., open] and a tail at TailAt [x, y, z, turn, then about x, then about z, size]. As in
        // the prototype the count is cleared on fading out only while they show
        public int NDrawn;
        public readonly double[][] BodyAt = new double[N][], HeadAt = new double[N][], JawAt = new double[N][], TailAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Toucans tcn; readonly Capuchins kpc; readonly GoldenTrees ipe;

        public Howlers(LandShape land, Lands lands, Toucans tcn, Capuchins kpc, GoldenTrees ipe, int seed = 405)
        {
            this.land = land; this.lands = lands; this.tcn = tcn; this.kpc = kpc; this.ipe = ipe;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[6]; HeadAt[k] = new double[6]; JawAt[k] = new double[6]; TailAt[k] = new double[7]; }
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // hwlOk

        public bool Holds(int c) => T.Contains(c);  // HWL.T.includes(c)

        bool Standing(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c);

        static bool Near(double[] p, int c, int w, double r) => p != null && TerraMath.JsHypot(c % w + .5 - p[0], c / w + .5 - p[1]) < r;

        // hwlSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            T.Clear();
            int w = land.W;
            var L = tcn.Trees(CamX(), CamZ(), 9).FindAll(c => tcn.Free(c) && !ipe.Group.Exists(g => g.C == c) && !Near(tcn.C, c, w, 4) && !Near(kpc.C, c, w, 4));
            int ba = -1, bb = -1; double bs = -1e9;
            foreach (int a in L)
                foreach (int b in L)
                {
                    if (b <= a) continue;
                    double[] pa = tcn.TopOf(a), pb = tcn.TopOf(b);
                    double dd = TerraMath.JsHypot(pa[0] - pb[0], pa[2] - pb[2]);
                    if (dd < 1.2 || dd > 2.6 || Math.Abs(pa[1] - pb[1]) > .5) continue;
                    double mx = (pa[0] + pb[0]) / 2, mz = (pa[2] + pb[2]) / 2;
                    bool onScr = false;
                    if (Project != null) { var v = Project(mx, (pa[1] + pb[1]) / 2, mz); onScr = v[2] < 1 && Math.Abs(v[0]) < .75 && Math.Abs(v[1]) < .7; }
                    double sc = -TerraMath.JsHypot(mx - CamX(), mz - CamZ()) * .4 + (onScr ? 4 : 0) + TerraMath.Hash(a % w + 405, b % w) * .3;
                    if (sc > bs) { bs = sc; ba = a; bb = b; }
                }
            if (ba < 0) { Why = "notrees"; return false; }
            T.Add(ba); T.Add(bb);
            double[] qa = tcn.TopOf(ba), qb = tcn.TopOf(bb);
            C = new[] { (qa[0] + qb[0]) / 2, (qa[2] + qb[2]) / 2 };
            double ux = qb[0] - qa[0], uz = qb[2] - qa[2], ul = TerraMath.JsHypot(ux, uz), px = -uz / ul, pz = ux / ul;
            A.Clear();
            foreach (var s in SEATS)
            {
                int ti = s[0], sd = s[1]; double ox = px * .2 * sd, oz = pz * .2 * sd;
                var q = new Monkey { Ti = ti, Ox = ox, Oz = oz };
                q.Ry = Math.Atan2(ox + (ti != 0 ? ux : -ux) * .3, oz + (ti != 0 ? uz : -uz) * .3) + (Rand() - .5) * .6;
                q.Ph = Rand() * 6;
                A.Add(q);
            }
            K = 0; Sites++; Next = 3 + Rand() * 2;
            return true;
        }

        // hwlChorus(): they all roar, one after another
        public bool Chorus()
        {
            if (T.Count == 0) return false;
            for (int i = 0; i < A.Count; i++) { var q = A[i]; q.Ht = 0; q.Dl = i * .3 + Rand() * .15; q.Hd = 3 + Rand(); }
            Choruses++; Next = Eve() > .35 ? 8 + Rand() * 6 : 25 + Rand() * 15;
            if (K > .3 && CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12)
            {
                Tone?.Invoke(95, 3.2, .012, "sawtooth", 140, 0); Tone?.Invoke(70, 3.6, .01, "sawtooth", 110, .4); Tone?.Invoke(125, 2.4, .007, "square", 160, .9);
                if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            }
            return true;
        }

        // updateHwl405(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 14, gone = T.Exists(c => !Standing(c));
                    if ((far || gone || T.Count == 0) && K < .01) Site();
                }
            }
            bool ok = T.Count > 0 && T.TrueForAll(Standing), show = Ok() && C != null && ok && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 14;
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { NDrawn = 0; return; }
            double m = ReducedMotion ? 0 : 1;
            if (Eve() > .35 && Next > 14) Next = 8 + Rand() * 6;
            if ((Next -= d) <= 0 && K > .5) Chorus();
            foreach (int c in T) if (tcn.Holds(c) || kpc.Holds(c)) Share++;
            var tops = T.Select(c => tcn.TopOf(c)).ToList();
            double kk = K; int n = 0;
            foreach (var q in A)
            {
                double h = 0;
                if (q.Ht >= 0)
                {
                    q.Ht += d; double tt = q.Ht - q.Dl;
                    if (tt > 0 && tt < q.Hd) { h = Math.Min(1, Math.Min(tt / .35, (q.Hd - tt) / .4)); if (tt - d <= 0) Roars++; }
                    else if (tt >= q.Hd) q.Ht = -1;
                }
                q.Howl = h;
                if ((q.Look -= d) <= 0) { q.Look = 1.5 + Rand() * 3; q.Lt = (Rand() - .5) * 1.4; }
                q.La = q.La + (q.Lt - q.La) * Math.Min(1, d * 2);
                var p = tops[q.Ti];
                double x = p[0] + q.Ox, z = p[2] + q.Oz, y = land.Perch(T[q.Ti], tcn.SizeOf(T[q.Ti]), x, z, .07, p[1] - .04), sk = SZ * kk, cr = Math.Cos(q.Ry), sr = Math.Sin(q.Ry), lean = -.15 - .2 * h;
                var bo = BodyAt[n]; bo[0] = x; bo[1] = y; bo[2] = z; bo[3] = q.Ry; bo[4] = lean; bo[5] = sk;
                double hy = y + .36 * sk, hx = x + sr * .03 * sk, hz = z + cr * .03 * sk, hr = q.Ry + q.La * (1 - h) + Math.Sin(t * 7 + q.Ph) * .05 * h * m, hp = -.9 * h + Math.Sin(t * 1.3 + q.Ph) * .05 * m;
                var he = HeadAt[n]; he[0] = hx; he[1] = hy; he[2] = hz; he[3] = hr; he[4] = hp; he[5] = sk * (1 + .12 * h);
                var ja = JawAt[n]; ja[0] = hx + Math.Sin(hr) * .06 * sk; ja[1] = hy - .08 * sk + .03 * h * sk; ja[2] = hz + Math.Cos(hr) * .06 * sk; ja[3] = hr; ja[4] = hp + .7 * h + Math.Sin(t * 20 + q.Ph) * .08 * h * m; ja[5] = sk;
                if (land.ArtRevision >= 455)      // step U1167: in the page the jaw hung in the air under the throat, and when the head went up it stayed below; here it turns in its hinge
                {
                    double hs = he[5], up = hs * (Herds.HINGEY * Math.Cos(hp) - Herds.HINGEZ * Math.Sin(hp)), on = hs * (Herds.HINGEY * Math.Sin(hp) + Herds.HINGEZ * Math.Cos(hp));
                    ja[0] = hx + Math.Sin(hr) * on; ja[1] = hy + up; ja[2] = hz + Math.Cos(hr) * on; ja[4] = hp - .05 + .55 * h + Math.Sin(t * 20 + q.Ph) * .06 * h * m; ja[5] = hs;
                }
                var ta = TailAt[n]; ta[0] = x - sr * .09 * sk; ta[1] = y + .06 * sk; ta[2] = z - cr * .09 * sk; ta[3] = q.Ry + Math.Sin(t * .9 + q.Ph) * .3 * m; ta[4] = land.Canopy == null ? .35 : land.Canopy.Laid(T[q.Ti], tcn.SizeOf(T[q.Ti]), ta[0], ta[1], ta[2], -sr, -cr, .46 * sk); ta[5] = Math.Sin(t * 1.1 + q.Ph) * .2 * m; ta[6] = sk;
                n++;
            }
            NDrawn = n;
        }
    }
}
