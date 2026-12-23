// The morning dew (step U247), the prototype's updateDew232, looks only: in summer with the weather on (not the snow, sand or jungle
// look), no rain or storm over .15. The day's phase p = (t mod 300) / 300, as the evening's: the dew builds over p .85 to .97 and
// dries over p .1 to .28; its strength follows at .6 a second and shows only as the evening fades (1 - eve / .3). While it shows
// (over .03) and the camera is within 40, the grass cells within 6 of the view (rings outward: land, no building, bridge, stairs,
// rock or path, not hidden, no water or shore, the hash under .85) get 5 to 10 hashed beads each, up to 400 (scanned again when the
// view moves 1.5; dropped once the dew is gone). Each bead is a tiny light-blue sphere sized .55 to 1 with the dew; every second one
// glints, a four-point star facing the camera that flashes (sin to the 14th of its own phase, 1.3 to 3 s periods). The chronicle
// and a message on the first dewy morning (over .6) near the view. Nothing is drawn at random; nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Dew
    {
        public const string CHRON = "dew1";         // «Утром на траве впервые заблестела роса»
        public const string DEW_T = "На траве блестит утренняя роса";
        public const int N = 400;                   // RSA_N
        public Func<bool> Season = () => true;      // summer, the weather on, not the snow, sand or jungle look
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Spot { public int C; public double X, Z, Y, Ph, W; }

        // RSA
        public double K, Want, Force = -1, Cx = -99, Cz = -99;
        public bool Said, Was;
        public int Mornings;
        public readonly List<Spot> List = new List<Spot>();
        // drawn: NBead beads at BeadAt [x, y, z (warped), size]; NGlint glints at GlintAt [x, y, z, spin about the view axis, size],
        // each facing the camera
        public int NBead, NGlint;
        public readonly double[][] BeadAt = new double[N][], GlintAt = new double[N / 2][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Dew(LandShape land, Lands lands, Folk folk, Construction sites)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            for (int k = 0; k < N; k++) BeadAt[k] = new double[4];
            for (int k = 0; k < N / 2; k++) GlintAt[k] = new double[5];
        }

        // rsaFree(c)
        public bool Free(int c) => land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c) && land.Path[c] == 0 && land.Green(c);

        // rsaScan(): ring by ring out to 6 from the view's cell
        void Scan()
        {
            List.Clear();
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            for (int r = 0; r <= 6 && List.Count < N; r++)
                for (int j = cj - r; j <= cj + r; j++)
                    for (int i = ci - r; i <= ci + r; i++)
                    {
                        if (Math.Max(Math.Abs(i - ci), Math.Abs(j - cj)) != r || !land.Inb(i, j) || List.Count >= N) continue;
                        int c = land.Idx(i, j);
                        if (TerraMath.Hash(i * 2.3 + 17, j * 4.1 + 5) > .85 || !Free(c) || sites.WaterAt(c) || folk.IsShore(c)) continue;
                        int n = 5 + (int)Math.Floor(TerraMath.Hash(i + 3.3, j + 8.1) * 6);
                        for (int q = 0; q < n && List.Count < N; q++)
                        {
                            double x = i + .1 + TerraMath.Hash(i * 1.7 + q * 5, j * 2.3 + 11) * .8, z = j + .1 + TerraMath.Hash(i * 2.9 + 7, j * 1.3 + q * 3) * .8;
                            List.Add(new Spot { C = c, X = x, Z = z, Y = land.StandY(x, z) + .012 + TerraMath.Hash(i + q, j + 5) * .02, Ph = TerraMath.Hash(i * 5 + q, j * 7) * 6.283, W = 2.1 + TerraMath.Hash(i + q * 2, j * 3) * 2.7 });
                        }
                    }
        }

        // updateDew232(dt, t)
        public void Update(double dt, double t)
        {
            double p = (t % Evening.DAY_LEN) / Evening.DAY_LEN, want = 0, eve = Eve != null ? Eve() : 0;
            if (Season() && !((WetK != null ? WetK() : 0) > .15)) want = p > .8 ? TerraMath.SStep(.85, .97, p) : 1 - TerraMath.SStep(.1, .28, p);
            if (Force >= 0) want = Force;
            Want = want; K += (want - K) * Math.Min(1, dt * .6);
            double sun = Math.Max(0, 1 - eve / .3), vis = K * sun;
            if (vis < .03 || CamDist() > 40)
            {
                NBead = NGlint = 0;
                if (K < .01) { List.Clear(); Cx = -99; }
                Was = false;
                return;
            }
            if (Math.Abs(CamX() - Cx) > 1.5 || Math.Abs(CamZ() - Cz) > 1.5) { Scan(); Cx = CamX(); Cz = CamZ(); }
            bool morning = vis > .6;
            if (morning && !Was)
            {
                Mornings++;
                if (!Said && CamDist() < 38)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(DEW_T, 3.2f);
                }
            }
            Was = morning;
            int a = 0, b = 0;
            bool m = !ReducedMotion;
            for (int q = 0; q < List.Count; q++)
            {
                var d = List[q];
                if (!Free(d.C)) continue;
                double wx = d.X + TerraMath.Wdx(d.X, d.Z), wz = d.Z + TerraMath.Wdz(d.X, d.Z);
                var o = BeadAt[a++]; o[0] = wx; o[1] = d.Y; o[2] = wz; o[3] = .55 + .45 * vis;
                if (q % 2 == 0 && m)
                {
                    double f = Math.Pow(Math.Max(0, Math.Sin(t * d.W + d.Ph)), 14) * vis;
                    if (f > .05) { var g = GlintAt[b++]; g[0] = wx; g[1] = d.Y + .004; g[2] = wz; g[3] = t * .8 + d.Ph; g[4] = f * 1.6; }
                }
            }
            NBead = a; NGlint = b;
        }
    }
}
