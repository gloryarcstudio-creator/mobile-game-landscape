// A hippo in the warm land's lake (step U299), the prototype's updateBgm422 (BGM, bgmScan, bgmIn, bgmTarget, bgmOk, bgmYawn, bgmSink,
// bgmDrop): every 4 s the lake's cells are looked at again (the warm land's water cells, no bridge, within 4.5 of the lake's middle
// (24.5, 113.2)); it heads for the deep ones. It drifts .08 a second between them, turning at most .4 rad a second (and not into
// what Block says is in the way). Floating, only its back, the top of its head, eyes, ears and nostrils are out, and every 7–14 s
// it snorts a spray of 7 drops; every 25–40 s it sinks (down .42 in 1 s, 4–7 s under with bubbles rising, up again in 1 s); every
// 20–35 s it yawns for 2.6 s (rising .08, the upper head tipping up .75 rad and the jaw dropping .4, both hinged at the back of the
// head; a low «hooo» when near). Drawn 1.3 times true size. Shown while land 7 is open, the view under 30 and the lake within 14
// of it; it fades in and out. The chronicle and a message on the first yawn near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hippo
    {
        public const string CHRON = "bgm422";       // «Бегемот в озере Тёплой земли широко зевнул»
        public const string SEEN_T = "Бегемот в озере широко зевнул";
        public const double SIZE = 1.3, LX = 24.5, LZ = 113.2;   // BGM_S; the lake's middle
        public const int ND = 24;                   // bgmD's count
        public static readonly int DROP = 0xf2fbff; // bgmD's colour
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double, bool> Block = (x0, z0, x1, z1) => false;   // jcnBlock: the jacanas or the egret in the way
        public bool ReducedMotion, Hold;            // Hold: frozen (G.bgmHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Float, Sink, Yawn }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, Age; public bool Bub; }

        // BGM
        public double K, Chk, X, Z, H, Tx, Tz, T, Yn = 24, Sn = 32, Snort = 9, Tt, Y, A, B, Sd;
        public Doing St;
        public int Yawns, Sinks, Snorts;
        public bool Init, Said;
        public List<int> Cells = new List<int>(), Deep = new List<int>();
        public readonly List<Drop> Dr = new List<Drop>();
        HashSet<int> set;                           // BGM.set
        // drawn while Shown: the body at BodyAt [x, y, z, turn, 0, size], the upper head and the jaw on it (moved .24, .02 along
        // it, turned A up and B down about its z); NDrop drops and bubbles at DropAt [x, y, z, size]
        public bool Shown;
        public int NDrop;
        public readonly double[] BodyAt = new double[6];
        public readonly double[][] DropAt = new double[ND][];
        readonly LandShape land; readonly Lands lands;

        public Hippo(LandShape land, Lands lands, int seed = 422)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
        }

        // bgmScan()
        public void Scan()
        {
            var a = new List<int>(); var dp = new List<int>();
            for (int j = (int)Math.Floor(LZ - 4.5); j <= (int)Math.Ceiling(LZ + 4.5); j++)
                for (int i = (int)Math.Floor(LX - 4.5); i <= (int)Math.Ceiling(LX + 4.5); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Region[c] == 7 && land.Heights[c] < 2 && land.BridgeAt[c] == 0 && TerraMath.JsHypot(i + .5 - LX, j + .5 - LZ) < 4.5)
                    {
                        a.Add(c); if (land.Heights[c] == 0) dp.Add(c);
                    }
                }
            Cells = a; Deep = dp.Count >= 3 ? dp : a; set = new HashSet<int>(a);
        }

        // bgmIn(x, z)
        public bool In(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return set != null && land.Inb(i, j) && set.Contains(land.Idx(i, j));
        }

        // bgmTarget()
        void Target()
        {
            var L = Deep; if (L.Count == 0) return;
            int c = L[(int)Math.Floor(Rand() * L.Count)], w = land.W;
            Tx = c % w + .3 + .4 * Rand(); Tz = Math.Floor((double)c / w) + .3 + .4 * Rand();
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(LX - CamX(), LZ - CamZ()) < 14;   // bgmOk

        // bgmYawn()
        public bool Yawn()
        {
            if (!Init || St != Doing.Float) return false;
            St = Doing.Yawn; T = 2.6; Yn = 20 + Rand() * 15; Yawns++;
            if (CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
            {
                Tone?.Invoke(95, 1.1, .03, "sine", -30, .2); Tone?.Invoke(70, 1, .02, "triangle", -20, .3);
                if (!Said)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                }
            }
            return true;
        }

        // bgmSink()
        public bool Sink()
        {
            if (!Init || St != Doing.Float) return false;
            St = Doing.Sink; T = 6 + Rand() * 3; Sn = 25 + Rand() * 15; Sinks++;
            return true;
        }

        // bgmDrop(x, y, z, vx, vy, vz, bub)
        void Add(double x, double y, double z, double vx, double vy, double vz, bool bub)
        {
            if (Dr.Count >= ND) Dr.RemoveAt(0);
            Dr.Add(new Drop { X = x, Y = y, Z = z, Vx = vx, Vy = vy, Vz = vz, Bub = bub, Age = 0 });
        }

        // updateBgm422(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt); int w = land.W;
            if (!lands.LandOpen(7))
            {
                if (Init) { Init = false; K = 0; Dr.Clear(); Shown = false; NDrop = 0; }
                return;
            }
            if ((Chk -= d) <= 0)
            {
                Chk = 4; Scan();
                if (Cells.Count == 0) Init = false;
                else if (!Init || !In(X, Z))
                {
                    int c = Deep[(int)Math.Floor(Rand() * Deep.Count)]; X = c % w + .5; Z = Math.Floor((double)c / w) + .5; H = Rand() * 6.28; Target(); Init = true;
                }
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NDrop = 0; return; }
            double kk = K, m = ReducedMotion ? 0 : 1;
            if (!Hold)
            {
                Tt += d * m;
                if (St == Doing.Float)
                {
                    double dx = Tx - X, dz = Tz - Z, L = TerraMath.JsHypot(dx, dz);
                    if (L < .1) Target();
                    else
                    {
                        double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += Math.Max(-.4 * d, Math.Min(.4 * d, dh));
                        double v = .08 * d * m * Math.Max(0, Math.Cos(dh)), nx = X + Math.Cos(H) * v, nz = Z + Math.Sin(H) * v;
                        if (In(nx, nz) && !Block(X, Z, nx, nz)) { X = nx; Z = nz; } else Target();
                    }
                    if ((Yn -= d) <= 0) Yawn(); else if ((Sn -= d) <= 0) Sink();
                    if ((Snort -= d) <= 0)
                    {
                        Snort = 7 + Rand() * 7; Snorts++;
                        double cx = Math.Cos(H), cz = Math.Sin(H);
                        for (int q = 0; q < 7; q++)
                            Add(X + cx * .27 * SIZE, LandShape.WATER + .06, Z + cz * .27 * SIZE, cx * .15 + (Rand() - .5) * .3, .7 + Rand() * .4, cz * .15 + (Rand() - .5) * .3, false);
                        if (CamDist() < 20 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 8) Tone?.Invoke(240, .18, .012, "sawtooth", -160, 0);
                    }
                }
                else
                {
                    T -= d;
                    if (St == Doing.Sink && T > 1 && Rand() < d * 4) Add(X + (Rand() - .5) * .2, Y + .1, Z + (Rand() - .5) * .2, 0, .25, 0, true);
                    if (T <= 0) St = Doing.Float;
                }
                for (int q = Dr.Count - 1; q >= 0; q--)
                {
                    var p = Dr[q]; p.Age += d;
                    if (p.Bub) { p.Y += p.Vy * d; if (p.Y >= LandShape.WATER) { Dr.RemoveAt(q); continue; } }
                    else { p.Vy -= 2.4 * d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; if (p.Y < LandShape.WATER) { Dr.RemoveAt(q); continue; } }
                    if (p.Age > 3) Dr.RemoveAt(q);
                }
            }
            // the pose
            double dive = 0, rise = 0, a = 0, b = 0;
            if (St == Doing.Sink) { double T0 = T; Sd = Math.Min(1, Sd + d); dive = Math.Min(TerraMath.SStep(0, 1, Sd), T0 < 1 ? TerraMath.SStep(0, 1, T0) : 1); } else Sd = 0;
            if (St == Doing.Yawn) { double T0 = T, u = T0 > 2.1 ? (2.6 - T0) / .5 : T0 < .6 ? T0 / .6 : 1, e = TerraMath.SStep(0, 1, u); rise = .08 * e; a = .75 * e; b = .4 * e; }
            A = a; B = b;
            double y = LandShape.WATER - .07 * SIZE - .42 * dive + rise + .012 * Math.Sin(Tt * 1.1) * m; Y = y;
            BodyAt[0] = X + TerraMath.Wdx(X, Z); BodyAt[1] = y; BodyAt[2] = Z + TerraMath.Wdz(X, Z); BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = kk * SIZE;
            Shown = true;
            int n = 0;
            foreach (var p in Dr)
            {
                double sc = kk * (p.Bub ? .8 + .4 * Math.Sin(p.Age * 9) : 1 - p.Age / 1.2);
                if (sc < .05) continue;
                var o = DropAt[n++]; o[0] = p.X + TerraMath.Wdx(p.X, p.Z); o[1] = p.Y; o[2] = p.Z + TerraMath.Wdz(p.X, p.Z); o[3] = sc;
            }
            NDrop = n;
        }
    }
}
