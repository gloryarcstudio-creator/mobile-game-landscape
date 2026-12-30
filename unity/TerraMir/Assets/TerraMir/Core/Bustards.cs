// Great bustards on a meadow of the Far land (step U258), the prototype's updateDrf378, looks only: while the Far land is open,
// before the evening (eve under .75), no rain or storm over .3, the camera within 38 and the place within 14 of the view; they grow
// in and fade (k, a second each way), and are gone while there is no place. The place (sought every 3 s while there is none, or the
// view is 14 away and they have faded): a meadow cell of the Far land within 12 of the view with 12 or more of the 5 × 5 round it
// meadow at the same height with no object (trees would hide the birds), on the screen if it can. A male (1.25 times) and 3 females,
// drawn 1.8 times their size, walk (.2 and .25 a second) to points within 1.6 of it, on such cells along a straight line, and peck
// 1 to 3 s. Every 8 to 14 s the male stops and displays for 4 to 6 s: a white feather ball swells round his back in .6 s while he
// turns slowly on the spot, then folds back. The chronicle and a message on the first display near the view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Bustards
    {
        public const string CHRON = "drf378";       // «На лугу Дальней земли самец дрофы распушился белым шаром»
        public const string SEEN_T = "Самец дрофы вывернул перья и стал похож на белый шар";
        public const int N = 4;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Bird { public int N, St; public double X, Z, Ry, Ry0, T, Dur, Fx, Fz, Tx, Tz, Ph, Dk, Next; }   // St: PECK, WALK, DISP
        public const int PECK = 0, WALK = 1, DISP = 2;

        // DRF
        public double K, Chk;
        public bool Has; public double Cx, Cz; public int Ch;   // DRF.C: the place's middle and height
        public int Disp, Sites;
        public bool Said;
        public string Why = "";
        public readonly List<Bird> B = new List<Bird>();
        // drawn while Shown: bird n at At[n] [x, y, z (warped), turn about y, pitch about x (YXZ), size]; while PuffShown the male's
        // feather ball at PuffAt, the same
        public bool Shown, PuffShown;
        public readonly double[][] At = new double[N][];
        public readonly double[] PuffAt = new double[6];
        readonly LandShape land; readonly Lands lands;

        public Bustards(LandShape land, Lands lands, int seed = 378)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[6];
        }

        // lifeGround68(c, 5) with no object
        public bool Meadow(int c) => land.Region[c] == 5 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
            && land.Path[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c) && !land.Drowned(c);

        // drfCell(i, j, h)
        public bool Cell(int i, int j, int h) { if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return Meadow(c) && land.Heights[c] == h; }

        // drfLine(x0, z0, x1, z1, h): every cell on the straight line is such a cell
        public bool Line(double x0, double z0, double x1, double z1, int h)
        {
            int i = (int)Math.Floor(x0), j = (int)Math.Floor(z0), i1 = (int)Math.Floor(x1), j1 = (int)Math.Floor(z1);
            double dx = x1 - x0, dz = z1 - z0;
            int si = Math.Sign(dx), sj = Math.Sign(dz);
            double tdx = si != 0 ? Math.Abs(1 / dx) : 1e9, tdz = sj != 0 ? Math.Abs(1 / dz) : 1e9;
            double tx = si != 0 ? (si > 0 ? i + 1 - x0 : x0 - i) * tdx : 1e9, tz = sj != 0 ? (sj > 0 ? j + 1 - z0 : z0 - j) * tdz : 1e9;
            for (int n = 0; n < 24; n++)
            {
                if (!Cell(i, j, h)) return false;
                if (i == i1 && j == j1) return land.DryWay(x0, z0, x1, z1);      // step U1165
                if (tx < tz) { tx += tdx; i += si; } else { tz += tdz; j += sj; }
            }
            return false;
        }

        // drfOk()
        bool Ok() => lands.LandOpen(5) && (Eve != null ? Eve() : 0) < .75 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 38;

        // a meadow place within 12 of the view (cx, cz) (drfSite's and rhaSite's search): the best by distance, on the screen, the meadow round
        // and a fixed hash; none nearer than away to (ax, az) when given; at least need of the 5 × 5 round it at its height
        public bool Search(double cx, double cz, Func<double, double, double, double[]> project, int need, int salt, bool avoid, double ax, double az, out double bx, out double bz, out int bh)
        {
            bx = bz = 0; bh = 0;
            bool found = false; double bs = -1e9;
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 12; j <= cj + 12; j++)
                for (int i = ci - 12; i <= ci + 12; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Meadow(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 12) continue;
                    if (avoid && TerraMath.JsHypot(i + .5 - ax, j + .5 - az) < 3.5) continue;
                    int o = 0;
                    for (int b = j - 2; b <= j + 2; b++)
                        for (int a = i - 2; a <= i + 2; a++)
                            if (Cell(a, b, land.Heights[c])) o++;
                    if (o < need || land.ArtRevision >= 455 && !land.Around.Free(i + .5 + TerraMath.Wdx(i + .5, j + .5), j + .5 + TerraMath.Wdz(i + .5, j + .5), 1.8)) continue;      // step U1179: nor where others graze: the bustards stood in the midst of the mouflons
                    bool onScr = false;
                    if (project != null)
                    {
                        var v = project(i + .5, land.SampleY(i + .5, j + .5), j + .5);
                        onScr = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                    }
                    double sc = -d + (onScr ? 8 : 0) + o * .3 + TerraMath.Hash(i + salt, j) * .3;
                    if (sc > bs) { bs = sc; found = true; bx = i + .5; bz = j + .5; bh = land.Heights[c]; }
                }
            return found;
        }

        // drfSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            if (!Search(CamX(), CamZ(), Project, 12, 378, false, 0, 0, out double bx, out double bz, out int bh)) { Why = "nomeadow"; return false; }
            if (!Has || TerraMath.JsHypot(bx - Cx, bz - Cz) > .01)
            {
                Has = true; Cx = bx; Cz = bz; Ch = bh; K = 0; Sites++;
                B.Clear();
                for (int n = 0; n < N; n++)
                {
                    double a = n * 1.57 + Rand(), r = .4 + Rand() * .7;
                    var q = new Bird { N = n, X = bx + Math.Sin(a) * r, Z = bz + Math.Cos(a) * r, St = PECK };
                    q.Ry = Rand() * 6.283; q.Dur = 1 + Rand() * 2; q.Ph = Rand() * 6; q.Next = n != 0 ? 0 : 6 + Rand() * 6;
                    if (!Cell((int)Math.Floor(q.X), (int)Math.Floor(q.Z), bh)) { q.X = bx + (n - 1.5) * .25; q.Z = bz; }
                    B.Add(q);
                }
            }
            return true;
        }

        // drfPick(q)
        bool Pick(Bird q, out double px, out double pz)
        {
            for (int k = 0; k < 12; k++)
            {
                double a = Rand() * 6.283, r = Rand() * 1.6, x = Cx + Math.Sin(a) * r, z = Cz + Math.Cos(a) * r;
                if (!Cell((int)Math.Floor(x), (int)Math.Floor(z), Ch)) continue;
                if (Line(q.X, q.Z, x, z, Ch)) { px = x; pz = z; return true; }
            }
            px = pz = 0; return false;
        }

        // drfNext(q)
        void Next(Bird q)
        {
            if (q.St == WALK || q.St == DISP) { q.St = PECK; q.T = 0; q.Dur = 1 + Rand() * 2; return; }
            if (!Pick(q, out double px, out double pz)) { q.St = PECK; q.T = 0; q.Dur = 1; return; }
            q.St = WALK; q.T = 0; q.Fx = q.X; q.Fz = q.Z; q.Tx = px; q.Tz = pz; q.Dur = Math.Max(.5, TerraMath.JsHypot(px - q.X, pz - q.Z) / (q.N != 0 ? .25 : .2)); q.Ry = Math.Atan2(px - q.X, pz - q.Z);
        }

        // drfShow(): the male displays now
        public void Show() { if (B.Count > 0 && B[0].St != DISP) B[0].Next = 0; }

        // updateDrf378(dt, t)
        Berths room;
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), cx = CamX(), cz = CamZ();
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = !Has || TerraMath.JsHypot(cx - Cx, cz - Cz) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && Has && TerraMath.JsHypot(cx - Cx, cz - Cz) < 14 && Cell((int)Math.Floor(Cx), (int)Math.Floor(Cz), Ch);
            K = !Has ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = PuffShown = false; return; }
            double m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 30 && TerraMath.JsHypot(cx - Cx, cz - Cz) < 12;
            room ??= new Berths(land, B.Count, .46, .22);
            foreach (var q in B)
            {
                q.T += d;
                double pitch = 0, bob = 0;
                if (q.N == 0 && q.St != DISP && (q.Next -= d) <= 0)
                {
                    q.St = DISP; q.T = 0; q.Dur = 4 + Rand() * 2; q.Next = 8 + Rand() * 6; q.Ry0 = q.Ry; Disp++;
                    if (near && !Said)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
                    }
                }
                if (q.St == WALK)
                {
                    double k = Math.Min(1, q.T / q.Dur);
                    q.X = q.Fx + (q.Tx - q.Fx) * k; q.Z = q.Fz + (q.Tz - q.Fz) * k;
                    bob = Math.Abs(Math.Sin(q.T * 7 + q.Ph)) * .012 * m; pitch = .05 * Math.Sin(q.T * 7 + q.Ph) * m;
                }
                else if (q.St == PECK) pitch = .15 + .25 * Math.Max(0, Math.Sin(q.T * 3 + q.Ph)) * m;
                else { q.Ry = q.Ry0 + Math.Sin(q.T * .7) * 1.2 * m; pitch = -.15; }
                double tk = q.St == DISP ? Math.Min(Math.Min(1, q.T / .6), Math.Max(0, (q.Dur - q.T) / .6)) : 0;
                q.Dk = tk;
                if (q.T >= q.Dur) Next(q);
                double gx = q.X, gz = q.Z; room.At(q.N, ref gx, ref gz, q.Ry, true, q.St == WALK, q.N != 0 ? 1 : 1.25);   // step U889
                double s = 1.8 * (q.N != 0 ? 1 : 1.25) * K, x = gx + TerraMath.Wdx(gx, gz), z = gz + TerraMath.Wdz(gx, gz), y = land.StandY(gx, gz) + bob;
                var o = At[q.N];
                o[0] = x; o[1] = y; o[2] = z; o[3] = q.Ry; o[4] = pitch; o[5] = s;
                if (q.N == 0)
                {
                    PuffShown = tk > 0;
                    if (PuffShown) { PuffAt[0] = x; PuffAt[1] = y; PuffAt[2] = z; PuffAt[3] = q.Ry; PuffAt[4] = pitch; PuffAt[5] = s * (.2 + .8 * tk); }
                }
            }
            room.Part(d); Shown = true;
        }
    }
}
