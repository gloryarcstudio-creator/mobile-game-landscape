// Step U796: the ground (Core/LandSurface) is a net of little squares, seven to a cell: over a million triangles for the whole map. Seen from far away most of them are smaller than they need to be.
// Where the ground is flat enough, two by two squares are drawn as one, and ten by ten where it is flatter still (the bottom of the deep sea); edges of terraces, banks and shores keep all of theirs.
// A large square has corners wherever a finer neighbour has them, so no gap opens between the two.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GroundNet
    {
        public const int SMALL = 2, BIG = 10;                                       // so many squares go into one
        public const double SQUARE = 7;                                             // in the picture the squares nearest to the camera are smaller than this many points: far away
        public static bool Far(double points, bool was) => points < SQUARE * (was ? 1.08 : 1);
        const double PLACE = .035, LIGHT = .25, PAINT = .25;                        // what may differ from the large square: height and place, normal, layer and paving
        const double WET = -.35, SEEN = .15, DEEP = -1.6, DARK = .6;                // under the water it may be more: so deep, so much

        readonly LandSurface s; readonly int W, H, WB, HB; readonly bool[] small, big;
        public GroundNet(LandSurface surface)
        {
            s = surface; W = (s.NX - 1) / SMALL; H = (s.NZ - 1) / SMALL; WB = (s.NX - 1) / BIG; HB = (s.NZ - 1) / BIG; small = new bool[W * H]; big = new bool[WB * HB];
        }

        // looks at the ground again between these corners of the net (inclusive)
        public void Look(int a0, int a1, int b0, int b1)
        {
            Each(a0, a1, b0, b1, SMALL, W, H, small); Each(a0, a1, b0, b1, BIG, WB, HB, big);
        }
        void Each(int a0, int a1, int b0, int b1, int size, int w, int h, bool[] into)
        {
            for (int j = Math.Max(0, (b0 - 1) / size); j < h && j * size <= b1; j++) for (int i = Math.Max(0, (a0 - 1) / size); i < w && i * size <= a1; i++) into[j * w + i] = Flat(i * size, j * size, size);
        }

        // the two triangles of a large square are as good as what lies in it
        bool Flat(int a, int b, int size)
        {
            int p = b * s.NX + a, q = p + size, r = p + size * s.NX, t = r + size; double top = Math.Max(Math.Max(s.Hgt[p], s.Hgt[q]), Math.Max(s.Hgt[r], s.Hgt[t])), place = top < DEEP ? DARK : top < WET ? SEEN : PLACE; bool wet = top < WET;
            for (int j = 0; j <= size; j++) for (int i = 0; i <= size; i++)
            {
                if ((i == 0 || i == size) && (j == 0 || j == size)) continue; int v = p + j * s.NX + i; double x = i / (double)size, z = j / (double)size; bool near = x + z <= 1; int c = near ? p : t; double u = near ? x : 1 - x, w = near ? z : 1 - z; int e = near ? q : r, f = near ? r : q;
                bool Off(float[] l, int n, int k, double most) { double at = l[c * n + k]; return Math.Abs(at + (l[e * n + k] - at) * u + (l[f * n + k] - at) * w - l[v * n + k]) > most; }
                if (Off(s.Hgt, 1, 0, place) || Off(s.PosX, 1, 0, place) || Off(s.PosZ, 1, 0, place)) return false;
                if (!wet && (Off(s.Nor, 3, 0, LIGHT) || Off(s.Nor, 3, 1, LIGHT) || Off(s.Nor, 3, 2, LIGHT) || Off(s.Layer, 1, 0, PAINT) || Off(s.Paving, 1, 0, PAINT))) return false;
                if (Off(s.Mark, 3, 0, .1) || Off(s.Mark, 3, 1, .1) || Off(s.Mark, 3, 2, .1)) return false;      // the brush shows what it will do
            }
            return true;
        }

        bool Big(int a, int b) { int i = a / BIG, j = b / BIG; return a >= 0 && b >= 0 && i < WB && j < HB && big[j * WB + i]; }
        bool Small(int a, int b) { int i = a / SMALL, j = b / SMALL; return a >= 0 && b >= 0 && i < W && j < H && small[j * W + i]; }
        // are all the net's corners needed beside this place: there the squares are single ones
        bool Fine(int a, int b) => a >= 0 && b >= 0 && a < s.NX - 1 && b < s.NZ - 1 && !Big(a, b) && !Small(a, b);

        readonly List<int> tri = new List<int>(), ring = new List<int>();
        // the triangles of the piece of the net from the corner a0, b0 with na by nb corners, by the numbers of the piece's own corners. The way round is LandView's: z is mirrored
        public int[] Piece(int a0, int b0, int na, int nb)
        {
            tri.Clear(); int a1 = a0 + na - 1, b1 = b0 + nb - 1; int At(int a, int b) => (b - b0) * na + a - a0;
            for (int b = b0; b < b1; b += SMALL) for (int a = a0; a < a1; a += SMALL)
            {
                if (Big(a, b) && a / BIG * BIG >= a0 && b / BIG * BIG >= b0 && a / BIG * BIG + BIG <= a1 && b / BIG * BIG + BIG <= b1) { if (a % BIG == 0 && b % BIG == 0) Around(a, b, BIG, At); continue; }
                if (a + SMALL <= a1 && b + SMALL <= b1 && Small(a, b)) { Around(a, b, SMALL, At); continue; }
                for (int j = b; j < Math.Min(b1, b + SMALL); j++) for (int i = a; i < Math.Min(a1, a + SMALL); i++) Two(tri, At(i, j), na, s.CutAcross(j * s.NX + i));
            }
            return tri.ToArray();
        }
        // one square of the net: its first corner, the length of a row
        public static void Two(List<int> tri, int v, int na, bool across)
        {
            if (across) { tri.Add(v); tri.Add(v + 1); tri.Add(v + na + 1); tri.Add(v); tri.Add(v + na + 1); tri.Add(v + na); }
            else { tri.Add(v); tri.Add(v + 1); tri.Add(v + na); tri.Add(v + 1); tri.Add(v + na + 1); tri.Add(v + na); }
        }
        void Around(int a, int b, int size, Func<int, int, int> at)
        {
            ring.Clear(); Side(a, b, 1, 0, 0, -1, size, at); Side(a + size, b, 0, 1, 0, 0, size, at); Side(a + size, b + size, -1, 0, -1, 0, size, at); Side(a, b + size, 0, -1, -1, -1, size, at);
            if (ring.Count == 4) { tri.Add(ring[0]); tri.Add(ring[1]); tri.Add(ring[3]); tri.Add(ring[1]); tri.Add(ring[2]); tri.Add(ring[3]); return; }
            int mid = at(a + size / 2, b + size / 2); for (int k = 0; k < ring.Count; k++) { tri.Add(mid); tri.Add(ring[k]); tri.Add(ring[(k + 1) % ring.Count]); }
        }
        // the corners along one side, the last one left to the next side: those of the neighbours that lie at (ox, oz) from the first square of each step
        void Side(int a, int b, int da, int db, int ox, int oz, int size, Func<int, int, int> at)
        {
            ring.Add(at(a, b)); if (size == BIG && Big(a + ox, b + oz)) return;
            for (int k = 0; k < size; k += SMALL) { int i = a + da * k, j = b + db * k; if (k > 0 && Inside(i + ox, j + oz)) ring.Add(at(i, j)); if (Fine(i + ox, j + oz)) ring.Add(at(i + da, j + db)); }
        }
        bool Inside(int a, int b) => a >= 0 && b >= 0 && a < s.NX - 1 && b < s.NZ - 1;
    }
}
