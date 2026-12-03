// Hummingbirds at the flowers of the Far land (step U272), the prototype's updateHmb393 (HMB, hmbSite, hmbF, hmbPick, hmbDart,
// hmbChase): while the Far land is open, the view's cell on it, before evening (eve < .8), without rain over .2 and the camera under
// 30. The place (looked for every 2 s when there is none, or the view is 8 away, and they have faded): the flowers within 8 of the
// view, the berry bushes of the Far land (the flower on the bush's side, where the bush is drawn) and the open lotus heads; three are
// needed. Two birds (drawn 2.5 times their size) hover 1.5–3 s with the beak at a flower (from the camera's side ± .7), bobbing, then
// dart (.35 s or more, 3.5 a second, an arc .3 high) to another free flower about 2 away. Every 15–25 s, when both hover within 5
// of each other, they chase: 1.6 s round their middle (radius .35, 9 a second, rising .4) with chirps near the view, then each darts
// to a new flower. The chronicle and a message on the first sip near the view. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hummingbirds
    {
        public const string CHRON = "hmb393";       // «У цветов на Дальней земле зависла колибри»
        public const string SEEN_T = "Колибри зависла у цветка и пьёт нектар";
        public const double SZ = 2.5;               // HMB_S
        public static readonly string[] STATES = { "hover", "dart", "chase" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0, CamPitch = () => .7;   // cam.tx, .tz, .dist, .yaw, .pitch
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Target { public bool Lotus; public int C = -1, Busy = -1; public Lotuses.Head H; public double X, Y, Z, Sc; }
        // where a bird sips: the flower point and the bird's place and turn there
        public sealed class Sip { public double Fx, Fy, Fz, X, Y, Z, Ry; }
        public sealed class Bird { public int N, Tg = -1; public string St = "hover"; public double T, Dur = .1, X, Y, Z, Ry, Ph; public double[] P0, P1; public Sip F; }
        public sealed class ChaseRun { public double T, Mx, My, Mz; }

        // HMB
        public double K, Chk, ChaseT = 15;
        public double[] C;                          // the place [x, z], or null
        public int Sites, Darts, Chases, Visits;
        public string Why = "";
        public bool Said;
        public List<Target> Tg = new List<Target>();
        public readonly List<Bird> B = new List<Bird>();
        public ChaseRun Ch;
        // drawn while Shown: each bird at BodyAt [x, y, z, turn about y, pitch about x, size] (YXZ); on it two wing blurs (flat discs)
        // at (∓ .03, .014, .004) turned ∓ Flap about z, then -π/2 about x, scaled .05, .028, 1
        public bool Shown;
        public readonly double[][] BodyAt = { new double[6], new double[6] };
        public readonly double[] Flap = new double[2];
        readonly LandShape land; readonly Lands lands; readonly Lotuses lts;

        public Hummingbirds(LandShape land, Lands lands, Lotuses lts, int seed = 393)
        {
            this.land = land; this.lands = lands; this.lts = lts;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // hmbHere()
        public bool Here()
        {
            int i = (int)Math.Floor(CamX()), j = (int)Math.Floor(CamZ());
            return land.Inb(i, j) && land.Region[land.Idx(i, j)] == 5;
        }

        public bool Ok() => lands.LandOpen(5) && Here() && Eve() < .8 && !(WetK() > .2) && CamDist() < 30;   // hmbOk

        // hmbSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            var tg = new List<Target>(); double cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Obj[c] != Flora.T_BUSH || land.Region[c] != 5 || lands.Hidden(c)) continue;
                    if (TerraMath.JsHypot(i + .5 - cx, j + .5 - cz) > 8) continue;
                    double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
                    double x = i + .5 + (r1 - .5) * .36, z = j + .5 + (r2 - .5) * .36, sc = (.85 + r3 * .4) * 1.15;
                    tg.Add(new Target { C = c, X = x + TerraMath.Wdx(x, z), Y = land.SampleY(x, z) - .012, Z = z + TerraMath.Wdz(x, z), Sc = sc });
                }
            if (lts != null)
                foreach (var h in lts.Heads)
                    if (h.Max == 1 && h.Hx != 0 && TerraMath.JsHypot(h.X - cx, h.Z - cz) < 8)
                        tg.Add(new Target { Lotus = true, H = h, X = h.Hx, Y = h.Hy, Z = h.Hz, Sc = 1 });
            if (tg.Count < 3) { Why = "noflowers"; return false; }
            Tg = tg; C = new[] { cx, cz }; K = 0; Sites++; Ch = null; B.Clear();
            double gy = land.SampleY(cx, cz);
            for (int n = 0; n < 2; n++)
            {
                double a = Rand() * 6.283;
                var q = new Bird { N = n, X = cx + Math.Sin(a) * 5, Y = gy + 1.2, Z = cz + Math.Cos(a) * 5 };
                q.Ph = Rand() * 6.283;
                B.Add(q);
            }
            return true;
        }

        // hmbF(t): where to sip at a flower, from the camera's side
        Sip Flower(Target tg)
        {
            double cx = CamX() + Math.Sin(CamYaw()) * CamDist() * Math.Cos(CamPitch()), cz = CamZ() + Math.Cos(CamYaw()) * CamDist() * Math.Cos(CamPitch());
            double a = Math.Atan2(cx - tg.X, cz - tg.Z) + (Rand() - .5) * 1.4, ux = Math.Sin(a), uz = Math.Cos(a), fx, fy, fz;
            if (!tg.Lotus) { fx = tg.X + ux * .3 * tg.Sc; fz = tg.Z + uz * .3 * tg.Sc; fy = tg.Y + .2 * tg.Sc; }
            else { fx = tg.H.Hx; fy = tg.H.Hy + .04; fz = tg.H.Hz; tg.X = fx; tg.Y = fy; tg.Z = fz; }
            double o = .0817 * SZ + (tg.Lotus ? .03 : 0);
            return new Sip { Fx = fx, Fy = fy, Fz = fz, X = fx + ux * o, Y = fy - .0341 * SZ, Z = fz + uz * o, Ry = a + Math.PI };
        }

        // hmbPick(q): a free flower near the place, about 2 away (-1 when none)
        int Pick(Bird q)
        {
            int best = -1; double bs = -1e9;
            for (int i = 0; i < Tg.Count; i++)
            {
                var tg = Tg[i];
                if (i == q.Tg || tg.Busy >= 0 && tg.Busy != q.N) continue;
                double d = TerraMath.JsHypot(tg.X - q.X, tg.Z - q.Z);
                if (TerraMath.JsHypot(tg.X - C[0], tg.Z - C[1]) > 8) continue;
                double sc = -Math.Abs(d - 2) + Rand() * 2.5;
                if (sc > bs) { bs = sc; best = i; }
            }
            return best;
        }

        // hmbDart(q, i)
        void Dart(Bird q, int i)
        {
            if (q.Tg >= 0 && q.Tg < Tg.Count) Tg[q.Tg].Busy = -1;
            var tg = Tg[i]; tg.Busy = q.N; q.Tg = i;
            var f = Flower(tg);
            q.St = "dart"; q.T = 0; q.P0 = new[] { q.X, q.Y, q.Z }; q.P1 = new[] { f.X, f.Y, f.Z }; q.F = f;
            q.Dur = Math.Max(.35, TerraMath.JsHypot(f.X - q.X, f.Y - q.Y, f.Z - q.Z) / 3.5);
            Darts++;
        }

        // hmbChase()
        public bool StartChase()
        {
            if (B.Count < 2) return false;
            Bird a = B[0], b = B[1];
            Ch = new ChaseRun { T = 0, Mx = (a.X + b.X) / 2, My = Math.Max(a.Y, b.Y) + .1, Mz = (a.Z + b.Z) / 2 };
            foreach (var q in B)
            {
                q.St = "chase";
                if (q.Tg >= 0 && q.Tg < Tg.Count) Tg[q.Tg].Busy = -1;
                q.Tg = -1; q.P0 = new[] { q.X, q.Y, q.Z };
            }
            Chases++;
            return true;
        }

        // updateHmb393(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 2;
                if (Ok())
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 8;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && C != null && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12;
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; return; }
            double m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 22 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 10;
            if ((ChaseT -= d) <= 0 && Ch == null && B.TrueForAll(bd => bd.St == "hover") && B.Count >= 2 && TerraMath.JsHypot(B[0].X - B[1].X, B[0].Z - B[1].Z) < 5)
            {
                ChaseT = 15 + Rand() * 10; StartChase();
            }
            if (Ch != null)
            {
                Ch.T += d;
                if (near && Rand() < d * 5) { double f = 5200 + Rand() * 1200; Tone?.Invoke(f, .04, .004, "sine", 4200, 0); }
            }
            for (int i = 0; i < B.Count; i++)
            {
                var q = B[i]; q.T += d;
                double bob = 0;
                if (q.St == "hover")
                {
                    if (q.F != null) { q.X = q.F.X; q.Y = q.F.Y; q.Z = q.F.Z; q.Ry = q.F.Ry + .08 * Math.Sin(t * 3 + q.Ph) * m; bob = .012 * Math.Sin(t * 6 + q.Ph) * m; }
                    if (q.T >= q.Dur) { int pk = Pick(q); if (pk >= 0) Dart(q, pk); else { q.T = 0; q.Dur = 1; } }
                }
                else if (q.St == "dart")
                {
                    double k = Math.Min(1, q.T / q.Dur), e = TerraMath.SStep(0, 1, k);
                    q.X = q.P0[0] + (q.P1[0] - q.P0[0]) * e; q.Z = q.P0[2] + (q.P1[2] - q.P0[2]) * e;
                    q.Y = q.P0[1] + (q.P1[1] - q.P0[1]) * e + .3 * Math.Sin(Math.PI * k);
                    q.Ry = k < .85 ? Math.Atan2(q.P1[0] - q.P0[0], q.P1[2] - q.P0[2]) : q.F.Ry;
                    if (k >= 1)
                    {
                        q.St = "hover"; q.T = 0; q.Dur = 1.5 + Rand() * 1.5; Visits++;
                        if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (q.St == "chase")
                {
                    var ch = Ch;
                    double k = Math.Min(1, ch.T / 1.6), a = ch.T * 9 + i * Math.PI, tx = ch.Mx + Math.Sin(a) * .35, tz = ch.Mz + Math.Cos(a) * .35, ty = ch.My + .4 * k, e = Math.Min(1, ch.T / .3);
                    q.X = q.P0[0] + (tx - q.P0[0]) * e; q.Y = q.P0[1] + (ty - q.P0[1]) * e; q.Z = q.P0[2] + (tz - q.P0[2]) * e; q.Ry = a + Math.PI / 2;
                    if (ch.T >= 1.6) { int pk = Pick(q); if (pk >= 0) Dart(q, pk); else { q.St = "hover"; q.F = null; q.T = 0; q.Dur = 1; } }
                }
                var o = BodyAt[i]; o[0] = q.X; o[1] = q.Y + bob; o[2] = q.Z; o[3] = q.Ry; o[4] = q.St == "hover" ? -.35 : -.05; o[5] = SZ * K;
                Flap[i] = .35 + .15 * Math.Sin(t * 40 + q.Ph) * m;
            }
            if (Ch != null && B.TrueForAll(bd => bd.St != "chase")) Ch = null;
            Shown = B.Count > 0;
        }
    }
}
