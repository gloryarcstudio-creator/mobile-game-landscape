// Step U142: «Воздушный змей» (kiteOk, kiteCell, kidKite, the kite pose, updateKites): in spring and summer, by day, in a wind
// of more than .35 and not in the rain, three children at most go to an open meadow cell (on the house's level, three cells
// or more from the house, no trees, orchards or buildings in the 3×3 round it) and fly a kite in its colour. The kite climbs
// over 3.3 s downwind, as far as the wind is strong, swaying and bobbing, its face to the child; a tail of five bows below it
// (every other one in the kite's colour) and a sagging string to the child's hand. The first kite all the way up goes into
// the chronicle. The child runs a little into the wind while it climbs, then stands and now and then hops.
using System;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const int PK_KITE = 1040;                 // h.pk 'kite': «Воздушный змей» (step U142)
        public const string KITE_CHRON = "kite1";        // «Дети впервые запустили воздушного змея»
        public const int KITE_N = 10, KITE_TAIL = 5, KITE_SEGS = 8;
        public static readonly int[] KITE_COL = { 0xd9453c, 0xffd166, 0x4f86c6, 0x8cc65a, 0xf28ab0, 0xb58be0, 0xf08a3c, 0x5fc7b5 };

        // this frame's kites: where (x, y, z), then the three.js matrix's columns (elements 0-2, 4-6, 8-10, the size in them) and
        // the colour (h.k % 8); the tails' bows: where, the turn about y, the roll, the size, in the kite's colour (1) or white (0);
        // the strings: each piece's two ends
        public readonly double[][] KiteAt = NewRows(KITE_N, 13), KiteTailAt = NewRows(KITE_N * KITE_TAIL, 7), KiteLine = NewRows(KITE_N * KITE_SEGS, 6);
        public int KiteNk, KiteNt, KiteNl;
        public bool PlayKite;                            // «Воздушный змей» is on (the view's children)

        // kiteOk(min): the seasons are always summer here
        public bool KiteOk(double min = .35) => EveNow() < .5 && !(Rain != null && Rain(.2)) && Wind != null && Wind.S > min;

        // kiteCell(x, h): no fair is ported, so no fair cell to keep off
        bool KiteCell(int x, Kid h)
        {
            if (!Land(x, h.B) || land.Drowned(x) || land.Obj[x] != 0 || land.Path[x] != 0 || List.Exists(o => o != h && o.Pk == PK_KITE && o.Play == x && (o.St == "play" || o.St == "walk" && o.Next == "play"))) return false;
            int i = x % land.W, j = x / land.W;
            if (Math.Abs(i - h.B.I - .5) + Math.Abs(j - h.B.J - .5) < 3) return false;
            for (int b = j - 1; b <= j + 1; b++)
                for (int a = i - 1; a <= i + 1; a++)
                {
                    if (!land.Inb(a, b)) return false;
                    int q = land.Idx(a, b);
                    if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE || land.Obj[q] == Flora.T_ORCHARD || land.Obj[q] == Flora.T_FRUIT) return false;
                }
            return true;
        }

        public int KiteCap = 3;                          // KID_CAP.kite; ten at the kite festival (step U610)
        // kidKite(h)
        public bool Kite(Kid h)
        {
            if (!KiteOk() || Playing(h, PK_KITE) >= KiteCap) return false;
            if (!Go(h, x => KiteCell(x, h), "play", 14)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_KITE; h.KiteE = -1;
            return true;
        }

        // the kite pose: a few steps into the wind while it climbs, facing downwind
        void KitePose(Kid h, double t, double cx, double cz, out double lift, out double hop)
        {
            double a = Wind != null ? Wind.A : 0, e = h.KiteE >= 0 ? Math.Min(1, h.KiteE) : 0, o = .15 - .4 * e;
            h.X = cx + Math.Sin(a) * o; h.Z = cz + Math.Cos(a) * o; h.Rot = a; if (land.Drowned(h.X, h.Z)) { h.X = cx; h.Z = cz; }      // step U1176
            lift = double.NaN;
            hop = e < 1 ? Math.Abs(Math.Sin(t * 12 + h.Ph)) * .05 : Math.Sin(t * .8 + h.Ph) > .6 ? Math.Abs(Math.Sin(t * 7 + h.Ph)) * .06 : 0;
        }

        // updateKites(dt, t): after the children (it reads h.y)
        public void UpdateKites(double dt, double t)
        {
            int n = 0, nb = 0, nl = 0;
            double a = Wind != null ? Wind.A : 0, ws = Wind != null ? Wind.S : .5, dx = Math.Sin(a), dz = Math.Cos(a), px = Math.Cos(a), pz = -Math.Sin(a), L = 2.3 + ws * 1.4;
            foreach (var h in List)
            {
                if (!(h.B != null && h.Ok && h.St == "play" && h.Pk == PK_KITE)) { h.KiteE = -1; continue; }
                if (n >= KITE_N || h.Grow < .5) continue;
                if (h.KiteE < 0) h.KiteE = 0;
                h.KiteE = Math.Min(1.2, h.KiteE + dt * .3);
                double e = Math.Min(1, h.KiteE), q3 = e * e * (3 - 2 * e);
                double ax = h.X + TerraMath.Wdx(h.X, h.Z) + dx * .08, ay = h.Y + .3, az = h.Z + TerraMath.Wdz(h.X, h.Z) + dz * .08;
                double sw = Math.Sin(t * .9 + h.Ph) * .4, up = Math.Sin(t * 1.3 + h.Ph * 1.7) * .15;
                double kx = ax + (dx * L * .72 + px * sw) * q3, ky = ay + (.25 + L * .8 + up) * q3, kz = az + (dz * L * .72 + pz * sw) * q3;
                var K = KiteAt[n];
                K[0] = kx; K[1] = ky; K[2] = kz;
                KiteBasis(K, kx, ky, kz, ax, ay, az, Math.Sin(t * 1.9 + h.Ph) * .25, .3 + .7 * Math.Min(1, e * 3));
                K[12] = h.K % 8;
                for (int q = 1; q <= KITE_TAIL; q++)
                {
                    double w = Math.Sin(t * 3.2 - q * .8 + h.Ph) * .05 * q;
                    var B = KiteTailAt[nb++];
                    B[0] = kx + dx * q * .1 + px * w; B[1] = ky - .22 - q * .11 * q3; B[2] = kz + dz * q * .1 + pz * w;
                    B[3] = a + Math.PI / 2; B[4] = Math.Sin(t * 4 + q) * .4; B[5] = Math.Max(.01, q3); B[6] = q % 2;
                }
                double lx = ax, ly = ay, lz = az;
                for (int q = 1; q <= KITE_SEGS; q++)
                {
                    double u = q / 8.0, sag = Math.Sin(Math.PI * u) * .35 * (1.2 - ws) * q3, x = ax + (kx - ax) * u, y = ay + (ky - ay) * u - sag, z = az + (kz - az) * u;
                    var S = KiteLine[nl++];
                    S[0] = lx; S[1] = ly; S[2] = lz; S[3] = x; S[4] = y; S[5] = z;
                    lx = x; ly = y; lz = z;
                }
                if (e >= 1) folk.ChronOnce(KITE_CHRON);
                n++;
            }
            KiteNk = n; KiteNt = nb; KiteNl = nl;
        }

        // kiteD.lookAt(ax, ay, az) (Matrix4.lookAt with the hand as the eye: its z toward the child, up y), rotateZ(roll), the size:
        // the matrix's three columns into K[3..11]
        static void KiteBasis(double[] K, double kx, double ky, double kz, double ax, double ay, double az, double roll, double size)
        {
            double zx = ax - kx, zy = ay - ky, zz = az - kz;
            if (zx * zx + zy * zy + zz * zz == 0) zz = 1;
            Unit(ref zx, ref zy, ref zz);
            double xx = zz, xy = 0, xz = -zx;   // up × z
            if (xx * xx + xz * xz == 0) { zz += .0001; Unit(ref zx, ref zy, ref zz); xx = zz; xz = -zx; }
            Unit(ref xx, ref xy, ref xz);
            double yx = zy * xz - zz * xy, yy = zz * xx - zx * xz, yz = zx * xy - zy * xx;
            double c = Math.Cos(roll), s = Math.Sin(roll);
            K[3] = (xx * c + yx * s) * size; K[4] = (xy * c + yy * s) * size; K[5] = (xz * c + yz * s) * size;
            K[6] = (yx * c - xx * s) * size; K[7] = (yy * c - xy * s) * size; K[8] = (yz * c - xz * s) * size;
            K[9] = zx * size; K[10] = zy * size; K[11] = zz * size;
        }

        static void Unit(ref double x, ref double y, ref double z)
        {
            double l = Math.Sqrt(x * x + y * y + z * z), k = 1 / (l != 0 ? l : 1);
            x *= k; y *= k; z *= k;
        }
    }
}
