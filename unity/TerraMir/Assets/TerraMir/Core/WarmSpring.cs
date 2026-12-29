// A warm spring at the foot of the smoking hill (step U291), the prototype's updateTkl414 (TKL, tklFlat, tklGood, tklSite, tklOk,
// tklGurgle, tklPuff): of the warm land's free flat cells (no object, the ground within .06 over ±.42 and the diagonals) the one
// whose centre is closest to 7.5 from the crater and at least 5 from it; looked at again every 3 s and picked anew when its ground
// changes. The pool (a pale mineral rim, turquoise water with a lighter hot centre, nine stones) shows while land 7 is open and the
// spring within 60 of the view. Steam: a puff every .3 s rises .28–.36 a second from the water, grows from .07 to about .28 over
// 4–5.5 s, drifts with the wind and shrinks away in its last fifth; up to 28 puffs. Seven bubbles pop on the water in turn. Every
// 30–60 s a gurgle: 2.2 s of puffs every .09 s, bigger bubbles and soft bloops when near. The steam and bubbles show while the camera
// is under 40 and the spring within 18 of the view; they fade in and out. The chronicle and a message on the first gurgle near.
// Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WarmSpring
    {
        public const string CHRON = "tkl414";       // «У подножия дымной горы забулькал тёплый ключ и окутался паром»
        public const string SEEN_T = "У подножия дымной горы булькает тёплый ключ";
        public const int N = 28, PH3 = 100;         // TKL_N; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> WindA = () => 0, WindS = () => .5;   // wind.a, wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.tklHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // a puff: its offset from the pool, height, age, life, size from and to, speed up, phase
        public sealed class Puff { public double Dx, Dz, Y, Age, L, R0, R1, V, Ph; }

        // TKL
        public double K, Ry, Chk, Sp, Gt = 40, Gurgle, Tt, MaxH;
        public double[] C;                          // the spring's place (a cell's centre) or null
        public int Gurgles, Sites;
        public bool Said;
        public readonly List<Puff> P = new List<Puff>();
        // drawn: the pool while PoolShown at PoolAt [x, y, z, turn]; NPuff puffs at PuffAt and NBubble bubbles at BubbleAt
        // [x, y, z, width, height, depth]
        public bool PoolShown; double lift;      // step U1102: water stands level: where the ground beside the spring is higher than in its middle, the whole spring stands higher
        public int NPuff, NBubble;
        public readonly double[] PoolAt = new double[4];
        public readonly double[][] PuffAt = new double[N][], BubbleAt = new double[7][];
        public readonly double[] Part = new double[N], Whole = new double[N];   // as in SmokingHill (step U723)
        readonly LandShape land; readonly Lands lands;

        public WarmSpring(LandShape land, Lands lands, int seed = 414)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) PuffAt[k] = new double[6];
            for (int k = 0; k < 7; k++) BubbleAt[k] = new double[6];
        }

        static readonly double[][] AROUND = { new[] { .42, 0 }, new[] { -.42, 0 }, new[] { 0, .42 }, new[] { 0, -.42 }, new[] { .3, .3 }, new[] { -.3, .3 }, new[] { .3, -.3 }, new[] { -.3, -.3 } };

        // tklFlat(x, z)
        public bool Flat(double x, double z)
        {
            double y = land.StandY(x, z);
            foreach (var o in AROUND) if (Math.Abs(land.StandY(x + o[0], z + o[1]) - y) > .06) return false;
            return true;
        }

        // tklGood(x, z): lifeGround68(c, 7) with no object, and flat
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
                && land.Path[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c) && Flat(x, z);
        }

        // tklSite(): true when a place was found
        public bool Site()
        {
            double[] best = null; double bs = 1e9;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7) continue;
                    double x = i + .5, z = j + .5, dc = TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z);
                    if (dc < 5 || Math.Abs(dc - 7.5) >= bs) continue;
                    if (!Good(x, z)) continue;
                    bs = Math.Abs(dc - 7.5); best = new[] { x, z };
                }
            C = best; Sites++; P.Clear();
            if (best != null) { Ry = TerraMath.Hash(Math.Floor(best[0]), Math.Floor(best[1])) * 6.283; lift = Lift(best[0], best[1]); }
            return best != null;
        }

        public bool Ok() => lands.LandOpen(7) && C != null && CamDist() < 40 && TerraMath.JsHypot(C[0] - CamX(), C[1] - CamZ()) < 18;   // tklOk

        // tklGurgle()
        public bool Bubble() { Gurgle = 2.2; Gt = 30 + Rand() * 30; Gurgles++; return true; }

        double Lift(double x, double z)
        {
            if (land.ArtRevision < 455) return 0; double y = land.StandY(x, z), px = x + TerraMath.Wdx(x, z), pz = z + TerraMath.Wdz(x, z), most = 0; for (int k = 0; k < 16; k++) most = Math.Max(most, land.Below(px + .55 * Math.Cos(k * Math.PI / 8), pz + .55 * Math.Sin(k * Math.PI / 8)) - y); return Math.Max(0, Math.Min(.07, most - .008));
        }

        // tklPuff(big)
        void Blow(bool big)
        {
            if (P.Count >= N) P.RemoveAt(0);
            double a = Rand() * 6.283, rr = Rand() * .3;
            var p = new Puff { Dx = Math.Sin(a) * rr, Dz = Math.Cos(a) * rr, Y = 0, Age = 0, R0 = .07 };
            p.L = big ? 3.6 + Rand() : 4 + Rand() * 1.5;
            p.R1 = big ? .38 + Rand() * .08 : .24 + Rand() * .08;
            p.V = big ? .42 : .28 + Rand() * .08;
            p.Ph = Rand() * 6.28;
            P.Add(p);
        }

        // updateTkl414(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7))
            {
                if (C != null || PoolShown) { C = null; K = 0; P.Clear(); PoolShown = false; NPuff = NBubble = 0; }
                return;
            }
            if ((Chk -= d) <= 0) { Chk = 3; if (C == null || !Good(C[0], C[1])) Site(); }
            if (C == null) { PoolShown = false; NPuff = NBubble = 0; K = 0; return; }
            double x = C[0], z = C[1], y = land.StandY(x, z) + lift, px = x + TerraMath.Wdx(x, z), pz = z + TerraMath.Wdz(x, z);
            bool far = TerraMath.JsHypot(x - CamX(), z - CamZ()) > 60;
            PoolShown = !far;
            if (!far) { PoolAt[0] = px; PoolAt[1] = y + .005; PoolAt[2] = pz; PoolAt[3] = Ry; }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .8));
            if (!(K > 0)) { NPuff = NBubble = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 28 && TerraMath.JsHypot(x - CamX(), z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if ((Gt -= d) <= 0)
                {
                    Bubble();
                    if (near)
                    {
                        Tone?.Invoke(120, .14, .03, "sine", -55, 0); Tone?.Invoke(160, .1, .025, "sine", -70, .3); Tone?.Invoke(95, .16, .03, "sine", -40, .62);
                        if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                if (Gurgle > 0) { Gurgle -= d; if ((Sp -= d) <= 0) { Sp = .09; Blow(true); } }
                else if ((Sp -= d) <= 0) { Sp = .3; Blow(false); }
                double ws = (.15 + .25 * WindS()) * m, wx = Math.Cos(WindA()) * ws, wz = Math.Sin(WindA()) * ws;
                for (int q = P.Count - 1; q >= 0; q--)
                {
                    var p = P[q]; p.Age += d;
                    if (p.Age >= p.L) { P.RemoveAt(q); continue; }
                    double f = p.Age / p.L, dr = TerraMath.SStep(.05, .5, f);
                    p.Y += p.V * (1 - .5 * f) * d; p.Dx += wx * dr * d; p.Dz += wz * dr * d;
                }
            }
            int n = 0; double mh = 0;
            foreach (var p in P)
            {
                double f = p.Age / p.L, r = (p.R0 + (p.R1 - p.R0) * Math.Sqrt(f)) * (1 - TerraMath.SStep(.8, 1, f)) * kk;
                if (r < .01) continue;
                Part[n] = f; Whole[n] = p.R0 + (p.R1 - p.R0) * Math.Sqrt(f); var o = PuffAt[n++]; o[0] = px + p.Dx; o[1] = y + .06 + p.Y + .03 * Math.Sin(t * 1.3 + p.Ph) * m; o[2] = pz + p.Dz; o[3] = r; o[4] = r * .85; o[5] = r;
                mh = Math.Max(mh, p.Y);
            }
            NPuff = n; MaxH = Math.Max(MaxH, mh);
            double g = Gurgle > 0 ? 1.7 : 1;
            for (int q = 0; q < 7; q++)
            {
                double per = 1.1 + .13 * q, w = (Tt + q * .37) / per, u = w - Math.Floor(w), cy = Math.Floor(w), a = q * 2.4 + cy * 1.7,
                       rr = .06 + .3 * TerraMath.Hash(q * 3.7 + cy, cy * 1.3 + q), sc = Math.Max(.001, Math.Sin(Math.PI * u) * g * kk);
                var o = BubbleAt[q]; o[0] = px + Math.Cos(a) * rr; o[1] = y + .045; o[2] = pz + Math.Sin(a) * rr; o[3] = sc; o[4] = sc * .7; o[5] = sc;
            }
            NBubble = 7;
        }
    }
}
