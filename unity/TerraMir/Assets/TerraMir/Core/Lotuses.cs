// Lotuses on the Far land lake (step U256), the prototype's updateLts388, looks only: while the Far land is open. Every 10 s the
// lake is flooded from the water cell nearest (23.5, 88.8) (within 4; cells within 7) and its margin cells kept (a dry or outside
// cell among the 8 round); up to 16 of them, by a fixed hash of the cell, get 1 or 2 leaves (a third raised on a stalk as a shallow
// cup, the rest floating) and, on 3 of 4, a flower head on a stalk .36 to .58 high (up to 15; 3 of 4 of those open, the rest stay
// buds). A head is 12 petals (5 inner, 7 outer) round a seed pod. Openness follows the time of day (fully open at eve under .42,
// closed over .72, changing .25 a second); heads sway with the wind. With the view over 30 away from the lake the heads keep their
// last pose. With the camera under 30 every 6 to 12 s a water drop rolls onto a leaf, wobbles in its middle, rolls off the far edge
// and falls in (a ripple, a tiny note with the camera under 24). The chronicle and a message once open and seen close (the camera
// under 26, the view within 16). Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Lotuses : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "lts388";       // «На озере Дальней земли цветут розовые лотосы»
        public const string SEEN_T = "У берега озера раскрылись розовые лотосы";
        public const int C = 16, H = 15, PET = 12;  // LTS_C, LTS_H, LTS_PET
        public const double LX = 23.5, LZ = 88.8;   // the lake's middle
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WindS = () => .5;       // wind.s
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Pad { public int C; public double X, Z, R, Ry, H, Tilt; }
        public sealed class Head { public int C; public double X, Z, H, S, Max, Ph, Ry, O, Hx, Hy, Hz; }
        public sealed class Drop { public Pad P; public double A, T; }

        // LTS
        public double Chk, O = 1, Ot = 1, DropT = 4;
        public readonly List<int> Cells = new List<int>();
        public List<Pad> Pads = new List<Pad>();
        public readonly List<Head> Heads = new List<Head>();
        public int NCupSite, Drops, Sites, Tones;   // LTS.nCup
        public Drop Dr;
        public bool Said;
        // drawn: NPad floating leaves at PadAt [x, y, z, turn about y, size]; NCup raised leaves at CupAt [x, y, z, turn about y, tilt
        // about x (YXZ), size]; NStk stalks at StkAt [x, y, z (the foot), turn about x, then about z (XYZ), length]: a unit box stood
        // on its foot, stretched along y; NPet petals at PetAt [x, y, z, turn about y, tilt about x (YXZ), size]; NRec seed pods at
        // RecAt [x, y, z, turn about y, size]; the drop at DropAt [x, y, z] while DropShown
        public int NPad, NCup, NStk, NPet, NRec;
        public readonly double[][] PadAt = new double[C * 2][], CupAt = new double[C * 2][], StkAt = new double[C * 2 + H][], PetAt = new double[H * PET][], RecAt = new double[H][];
        public bool DropShown;
        public readonly double[] DropAt = new double[3];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Lotuses(LandShape land, Lands lands, Construction sites, int seed = 388)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < C * 2; k++) { PadAt[k] = new double[5]; CupAt[k] = new double[6]; }
            for (int k = 0; k < C * 2 + H; k++) StkAt[k] = new double[6];
            for (int k = 0; k < H * PET; k++) PetAt[k] = new double[6];
            for (int k = 0; k < H; k++) RecAt[k] = new double[5];
        }

        // ltsR(c, k): a fixed hash of the cell
        public static double R(int c, int k) { double v = Math.Sin(c * 12.9898 + k * 78.233) * 43758.5453; return v - Math.Floor(v); }

        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        // ltsCells(): the lake's margin cells
        List<int> LakeCells()
        {
            var o = new List<int>();
            int start = -1; double bd = 99;
            for (int j = 82; j <= 95; j++)
                for (int i = 16; i <= 31; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!sites.WaterAt(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - LX, j + .5 - LZ);
                    if (d < bd) { bd = d; start = c; }
                }
            if (start < 0 || bd > 4) return o;
            var seen = new HashSet<int> { start };
            var q = new List<int> { start };
            int w = land.W;
            for (int h = 0; h < q.Count; h++)
            {
                int c = q[h], i = c % w, j = (c - i) / w;
                foreach (var dd in DIRS)
                {
                    int ni = i + dd[0], nj = j + dd[1];
                    if (!land.Inb(ni, nj)) continue;
                    int nc = land.Idx(ni, nj);
                    if (seen.Contains(nc) || !sites.WaterAt(nc) || TerraMath.JsHypot(ni + .5 - LX, nj + .5 - LZ) > 7) continue;
                    seen.Add(nc); q.Add(nc);
                }
            }
            foreach (int c in q)
            {
                int i = c % w, j = (c - i) / w;
                bool edge = false;
                for (int b = -1; b <= 1 && !edge; b++)
                    for (int a = -1; a <= 1; a++)
                        if (!land.Inb(i + a, j + b) || !sites.WaterAt(land.Idx(i + a, j + b))) { edge = true; break; }
                if (edge) o.Add(c);
            }
            return o;
        }

        // ltsStalk(n, X, Z, h, sx, sz)
        void Stalk(int n, double x, double z, double h, double sx, double sz)
        {
            var s = StkAt[n];
            s[0] = x; s[1] = WaterY() - .05; s[2] = z; s[3] = sx; s[4] = sz; s[5] = h + .05;
        }

        // ltsSite()
        public void Site()
        {
            var cells = LakeCells();
            double wl = WaterY();
            Sites++;
            Cells.Clear(); Cells.AddRange(cells);
            Pads = new List<Pad>(); Heads.Clear();
            int taken = 0;
            foreach (int c in cells)
            {
                if (!(R(c, 1) < .8)) continue;
                if (taken++ >= C) break;
                int w = land.W, i = c % w, j = (c - i) / w, n = 1 + (R(c, 2) < .6 ? 1 : 0);
                for (int k = 0; k < n; k++)
                {
                    bool up = R(c, 3 + k) < .35;
                    Pads.Add(new Pad { C = c, X = i + .2 + .6 * R(c, 5 + k), Z = j + .2 + .6 * R(c, 7 + k), R = .2 + .1 * R(c, 9 + k), Ry = R(c, 11 + k) * 6.283, H = up ? .28 + .2 * R(c, 13 + k) : 0, Tilt = (R(c, 15 + k) - .5) * .3 });
                }
                double f = R(c, 17);
                if (f < .75 && Heads.Count < H)
                    Heads.Add(new Head { C = c, X = i + .25 + .5 * R(c, 19), Z = j + .25 + .5 * R(c, 21), H = .36 + .22 * R(c, 23), S = .15 + .05 * R(c, 25), Max = f < .56 ? 1 : .12, Ph = R(c, 27) * 6.283, Ry = R(c, 29) * 6.283, O = this.O });
            }
            int np = 0, nc = 0;
            foreach (var p in Pads)
            {
                double x = p.X + TerraMath.Wdx(p.X, p.Z), z = p.Z + TerraMath.Wdz(p.X, p.Z);
                if (p.H != 0)
                {
                    var u = CupAt[nc]; u[0] = x; u[1] = wl + p.H; u[2] = z; u[3] = p.Ry; u[4] = p.Tilt; u[5] = p.R;
                    Stalk(nc, x, z, p.H, p.Tilt * .5, 0); nc++;
                }
                else { var u = PadAt[np++]; u[0] = x; u[1] = wl + .012; u[2] = z; u[3] = p.Ry; u[4] = p.R; }
            }
            NCupSite = nc; NPad = np; NCup = nc;
        }

        // ltsHide()
        void Hide() { NPad = NCup = NStk = NPet = NRec = 0; DropShown = false; Dr = null; }

        // ltsTop(p)
        double Top(Pad p) => WaterY() + (p.H != 0 ? p.H + .222 * p.R : .012 + .022 * p.R);

        // updateLts388(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(5)) { if (NPet != 0 || NPad != 0) Hide(); Chk = 0; return; }
            if ((Chk -= d) <= 0) { Chk = 10; Site(); }
            bool near = TerraMath.JsHypot(CamX() - LX, CamZ() - LZ) < 30;
            double m = ReducedMotion ? 0 : 1, wl = WaterY();
            Ot = TerraMath.Clamp((.72 - (Eve != null ? Eve() : 0)) / .3, 0, 1); O += TerraMath.Clamp(Ot - O, -d * .25, d * .25);
            if (!near && NPet != 0) return;
            int n = 0, nh = 0;
            double sw = .035 * (.4 + WindS()) * m;
            foreach (var h in Heads)
            {
                double x = h.X + TerraMath.Wdx(h.X, h.Z), z = h.Z + TerraMath.Wdz(h.X, h.Z), sx = sw * Math.Sin(t * 1.3 + h.Ph), sz = sw * Math.Sin(t * 1.1 + h.Ph * 1.7);
                Stalk(NCupSite + nh, x, z, h.H, sx, sz);
                double l = h.H + .05, hx = x - l * Math.Sin(sz), hy = wl - .05 + l * Math.Cos(sz) * Math.Cos(sx), hz = z + l * Math.Cos(sz) * Math.Sin(sx);
                h.Hx = hx; h.Hy = hy; h.Hz = hz;
                double o = h.O = Math.Min(h.Max, O);
                for (int k = 0; k < PET; k++)
                {
                    bool inner = k < 5;
                    double a = inner ? k * 1.2566 : (k - 5) * .8976 + .45, ang = inner ? .12 + .55 * o : .2 + 1.05 * o;
                    var u = PetAt[n++]; u[0] = hx; u[1] = hy + (inner ? .012 : 0); u[2] = hz; u[3] = h.Ry + a; u[4] = -(1.5708 - ang); u[5] = h.S * (inner ? .9 : 1);
                }
                var e = RecAt[nh++]; e[0] = hx; e[1] = hy - .01; e[2] = hz; e[3] = h.Ry; e[4] = h.S * .42 * (.35 + .65 * o);
            }
            NPet = n; NRec = nh; NStk = NCupSite + nh;
            if (Dr == null && CamDist() < 30 && Pads.Count > 0 && (DropT -= d) <= 0)
            {
                DropT = 6 + Rand() * 6;
                var p0 = Pads[(int)Math.Floor(Rand() * Pads.Count)];
                Dr = new Drop { P = p0, A = Rand() * 6.283, T = 0 };
            }
            if (Dr != null)
            {
                var p = Dr.P;
                double T = Dr.T += d, r = p.R * .85, u, y = Top(p) + .028;
                if (T < 1.2) u = 1 - TerraMath.SStep(0, 1, T / 1.2);
                else if (T < 2.8) u = .09 * Math.Sin((T - 1.2) * 9) * (2.8 - T) / 1.6 * m;
                else if (T < 3.6) u = -TerraMath.SStep(0, 1, (T - 2.8) / .8);
                else { double k = Math.Min(1, (T - 3.6) / .35); u = -1 - .35 * k; y = y + (wl + .01 - y) * k * k; }
                double x = p.X + Math.Sin(Dr.A) * r * u, z = p.Z + Math.Cos(Dr.A) * r * u;
                DropAt[0] = x + TerraMath.Wdx(x, z); DropAt[1] = y; DropAt[2] = z + TerraMath.Wdz(x, z); DropShown = true;
                if (T >= 3.95)
                {
                    Ripple?.Invoke(x, z); Drops++;
                    if (CamDist() < 24) { Tones++; this.Beep(2300, .09, .006, "sine", 1500); }
                    Dr = null; DropShown = false;
                }
            }
            if (!Said && O > .8 && Heads.Count > 0 && CamDist() < 26 && TerraMath.JsHypot(CamX() - LX, CamZ() - LZ) < 16)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
