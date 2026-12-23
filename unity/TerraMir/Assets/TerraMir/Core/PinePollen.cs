// Pine pollen (step U223), the prototype's updatePyl288: in late spring or early summer, by day (eve under .6), with no rain or
// storm over .1 and a wind over .3, the camera within 44: 240 s in (each try 40 s apart; 700 to 1100 s after a visit) the grown
// conifer (a fir, rock or snow tree, grown to .85 or more) within 10 of the view, on the screen, with the most other conifers
// within 2.6 (up to 3 more puff after it, .8 s apart) wins. Every puff and speck is a function of the scene clock T: 12 puffs per
// tree leave the crown (radius .1-.45, height .7-1.5 times the tree's size) at their time (the tree's delay and up to .5 s),
// drift downwind (the wind at the start, .35-.7 times max(.4, its speed)), rise a little, sink, grow to .13-.23 times the tree's
// size and shrink away over 6.5 s. Specks: up to 36 points .5-2.6 downwind of the trees (1 to either side) on water appear when
// the cloud gets there and fade at the end. States: gust 1 -> cloud 7 -> settle 6. The first puff near the view goes to the
// chronicle, with a message (once a visit). Looks only: the rustle is not ported, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class PinePollen : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "pyl1";         // «Ветер впервые поднял над хвойными деревьями облака пыльцы»
        public const string POLLEN_T = "Ветер сдувает с хвои жёлтую пыльцу";
        public static readonly string[] SEQ = { "gust", "cloud", "settle" };   // PYL_SEQ
        static readonly double[] DUR = { 1, 7, 6 };
        public const int P = 12, NT = 4;            // PYL_P, PYL_N
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring or early summer, no winter, not the snow look
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WindS = () => 0, WindA = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Tree { public int C; public double X, Z, Y, Sc, D; }
        public sealed class Puff { public double X0, Z0, Y0, Te, Vx, Vz, Ri, Sz; }
        public sealed class Speck { public double X, Z, Ta, R, S; }
        // PYL
        public string St = "off";
        public int I = -1, C = -1, Visits;
        public double Cool = 240, U, Dur = 1, Cx, Cz, Wx, Wz = 1;
        public readonly List<Tree> Tr = new List<Tree>();
        public readonly List<Puff> Pf = new List<Puff>();
        public readonly List<Speck> Sk = new List<Speck>();
        public bool Said;
        // drawn: NPuffs puffs at PuffAt [x, y, z (warped), tilt about x, then turn about y (XYZ), size]; NSpecks specks at SpeckAt
        // [x, y, z, turn, size]
        public int NPuffs, NSpecks;
        public readonly double[][] PuffAt = new double[P * NT][], SpeckAt = new double[36][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk; readonly Squirrels sq;

        public PinePollen(LandShape land, Lands lands, Construction sites, Folk folk, Squirrels sq, int seed = 223)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk; this.sq = sq;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < PuffAt.Length; k++) PuffAt[k] = new double[6];
            for (int k = 0; k < SpeckAt.Length; k++) SpeckAt[k] = new double[5];
        }

        // pylOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && WindS() > .3 && CamDist() < 44;

        // pylZone(c): a grown conifer
        bool Zone(int c)
        {
            if (land.Obj[c] != Flora.T_TREE || lands.Hidden(c)) return false;
            double g = folk.GrowS[c]; if (g == 0) g = 1;
            if (g < .85) return false;
            string z = Flora.TreeZone(c, land.W, land.ArtRevision);
            return z == "fir" || z == "rock" || z == "snow";
        }

        // pylSite(false): the conifer and up to three nearest others
        int[] Site()
        {
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), R = 10;
            int[] best = null; double bk = 1e9;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Zone(c)) continue;
                    double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - CamX(), z - CamZ());
                    if (d > R) continue;
                    var v = Project(x + TerraMath.Wdx(x, z), land.CurY[c] + 1.1, z + TerraMath.Wdz(x, z));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .7) continue;
                    var nb = new List<double[]>();
                    for (int jj = j - 3; jj <= j + 3; jj++)
                        for (int ii = i - 3; ii <= i + 3; ii++)
                        {
                            if (!land.Inb(ii, jj) || ii == i && jj == j) continue;
                            int q = land.Idx(ii, jj);
                            if (Zone(q) && TerraMath.JsHypot(ii - i, jj - j) <= 2.6) nb.Add(new double[] { TerraMath.JsHypot(ii - i, jj - j), q });
                        }
                    var sorted = nb.OrderBy(a => a[0]).ToList();   // stable, as Array.prototype.sort
                    double k = d * .4 - Math.Min(3, sorted.Count) * 1.5 + TerraMath.Hash(i + 31, j + 3);
                    if (k < bk)
                    {
                        bk = k;
                        best = new int[1 + Math.Min(NT - 1, sorted.Count)];
                        best[0] = c;
                        for (int n = 1; n < best.Length; n++) best[n] = (int)sorted[n - 1][1];
                    }
                }
            return best;
        }

        // pylStart(false)
        bool Start()
        {
            var S = Site();
            if (S == null) return false;
            double wa = WindA(), ws = Math.Max(.4, WindS()), wx = Math.Sin(wa), wz = Math.Cos(wa);
            Tr.Clear();
            for (int k = 0; k < S.Length; k++) { var p = sq.TrunkAt(S[k]); Tr.Add(new Tree { C = S[k], X = p[0], Z = p[1], Y = land.CurY[S[k]], Sc = p[2], D = k * .8 }); }
            Pf.Clear();
            foreach (var t in Tr)
                for (int j = 0; j < P; j++)
                {
                    double a = Rand() * 6.283, r = (.1 + .35 * Rand()) * t.Sc, sp = (.35 + .35 * Rand()) * ws, jit = (Rand() - .5) * .4;
                    var f = new Puff { X0 = t.X + Math.Cos(a) * r, Z0 = t.Z + Math.Sin(a) * r };
                    f.Y0 = t.Y + (.7 + .8 * Rand()) * t.Sc; f.Te = t.D + Rand() * .5; f.Vx = wx * sp - wz * jit * .15; f.Vz = wz * sp + wx * jit * .15; f.Ri = .12 + .25 * Rand(); f.Sz = (.13 + .1 * Rand()) * t.Sc;
                    Pf.Add(f);
                }
            double mx = 0, mz = 0;
            foreach (var t in Tr) mx += t.X;
            mx /= Tr.Count;
            foreach (var t in Tr) mz += t.Z;
            mz /= Tr.Count;
            Sk.Clear();
            for (int n = 0; n < 120 && Sk.Count < 36; n++)
            {
                double d = .5 + 2.1 * Rand(), l = (Rand() - .5) * 2, x = mx + wx * d - wz * l, z = mz + wz * d + wx * l;
                int c = Guide.CellAt(land, x, z);
                if (!sites.WaterAt(c) || lands.Hidden(c) || land.BridgeAt[c] != 0) continue;
                var s = new Speck { X = x, Z = z };
                s.Ta = Math.Min(9, .5 + d / (.5 * ws) + Rand() * .5); s.R = Rand() * 6.283; s.S = .7 + .6 * Rand();
                Sk.Add(s);
            }
            C = S[0]; Cx = mx; Cz = mz; Wx = wx; Wz = wz; Said = false; I = -1;
            Visits++;
            Next();
            return true;
        }

        // pylNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // pylEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 400; NPuffs = NSpecks = 0; }

        // pylClock()
        public double Clock() { double T = 0; for (int k = 0; k < I; k++) T += DUR[k]; return T + U; }

        // updatePyl288(dt, t)
        public void Update(double dt, double time)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            double T = Clock(), WL = WaterY();
            int n = 0, m = 0;
            foreach (var p in Pf)
            {
                double age = T - p.Te;
                if (age <= 0 || age > 6.5) continue;
                double g = TerraMath.SStep(0, 2.2, age) * (1 - TerraMath.SStep(4.2, 6.5, age));
                if (g < .01) continue;
                double x = p.X0 + p.Vx * age, z = p.Z0 + p.Vz * age, y = p.Y0 + p.Ri * (1 - Math.Exp(-age * .9)) - .035 * age * age * .3,
                       sz = p.Sz * (.35 + .65 * TerraMath.SStep(0, 2.5, age)) * Math.Sqrt(g);
                var o = PuffAt[n++];
                o[0] = x + TerraMath.Wdx(x, z); o[1] = y; o[2] = z + TerraMath.Wdz(x, z); o[3] = age * .3; o[4] = age * .2; o[5] = sz;
            }
            foreach (var q in Sk)
            {
                double g = TerraMath.SStep(q.Ta, q.Ta + .8, T) * (1 - TerraMath.SStep(12.5, 14, T));
                if (g < .02) continue;
                var o = SpeckAt[m++];
                o[0] = q.X + TerraMath.Wdx(q.X, q.Z); o[1] = WL + .006; o[2] = q.Z + TerraMath.Wdz(q.X, q.Z); o[3] = q.R; o[4] = g * q.S;
            }
            NPuffs = n; NSpecks = m;
            if (St == "gust" && U <= dt * 1.5 && NearCam != null && NearCam(C) && CamDist() < 40) this.Hiss(700, 260, 1.4, .035, .6);
            if (!Said && T > 2.2 && NearCam != null && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(POLLEN_T, 3.2f);
            }
        }
    }
}
