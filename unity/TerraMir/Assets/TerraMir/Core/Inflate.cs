// Step U876: takes apart what a deflate has packed (RFC 1951), without the engine's or the phone's own library: the models of the animals are read with it, by several threads at once.
using System;
using System.IO;

namespace TerraMir.Core
{
    public sealed class Inflate
    {
        const int DEEP = 15;      // the longest code
        static readonly int[] LENGTH = { 3, 4, 5, 6, 7, 8, 9, 10, 11, 13, 15, 17, 19, 23, 27, 31, 35, 43, 51, 59, 67, 83, 99, 115, 131, 163, 195, 227, 258 }, MORE = { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5, 0 };
        static readonly int[] BACK = { 1, 2, 3, 4, 5, 7, 9, 13, 17, 25, 33, 49, 65, 97, 129, 193, 257, 385, 513, 769, 1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577 }, FURTHER = { 0, 0, 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9, 10, 10, 11, 11, 12, 12, 13, 13 };
        static readonly int[] ORDER = { 16, 17, 18, 0, 8, 7, 9, 6, 10, 5, 11, 4, 12, 3, 13, 2, 14, 1, 15 };

        readonly ushort[] words = new ushort[1 << DEEP], ways = new ushort[1 << DEEP]; readonly byte[] size = new byte[320]; readonly int[] next = new int[DEEP + 1], count = new int[DEEP + 1];      // what the next 15 bits begin with: the sign · 16 + how long its code is
        byte[] from; int at, end; ulong hold; int held;

        // the bytes of from, from at on, so many: exactly as many as to holds
        public void Into(byte[] source, int start, int length, byte[] to)
        {
            from = source; at = start; end = start + length; hold = 0; held = 0; int n = 0;
            for (bool last = false; !last;)
            {
                last = Bits(1) == 1; int kind = Bits(2);
                if (kind == 0)
                {
                    Bits(held & 7); int many = Bits(16); if ((many ^ Bits(16)) != 0xffff) throw Bad(); while (many > 0 && held >= 8) { Put(to, ref n, (byte)Bits(8)); many--; } if (at + many > end || n + many > to.Length) throw Bad();
                    Buffer.BlockCopy(from, at, to, n, many); at += many; n += many; continue;
                }
                if (kind == 3) throw Bad(); int near = 288, far = 30;
                if (kind == 1) { for (int k = 0; k < 288; k++) size[k] = (byte)(k < 144 ? 8 : k < 256 ? 9 : k < 280 ? 7 : 8); for (int k = 0; k < 30; k++) size[288 + k] = 5; }
                else
                {
                    near = Bits(5) + 257; far = Bits(5) + 1; int own = Bits(4) + 4; if (near > 286 || far > 30) throw Bad(); Array.Clear(size, 0, 19); for (int k = 0; k < own; k++) size[ORDER[k]] = (byte)Bits(3); Plant(0, 19, words);
                    for (int k = 0; k < near + far;)
                    {
                        int s = Sign(words); if (s < 16) { size[k++] = (byte)s; continue; } int again = s == 16 ? 3 + Bits(2) : s == 17 ? 3 + Bits(3) : 11 + Bits(7); byte what = 0; if (s == 16) { if (k == 0) throw Bad(); what = size[k - 1]; } if (k + again > near + far) throw Bad(); while (again-- > 0) size[k++] = what;
                    }
                }
                Plant(near, far, ways); Plant(0, near, words);
                while (true)
                {
                    int s = Sign(words); if (s < 256) { Put(to, ref n, (byte)s); continue; } if (s == 256) break; if (s > 285) throw Bad();
                    int many = LENGTH[s - 257] + Bits(MORE[s - 257]), way = Sign(ways); if (way > 29) throw Bad(); way = BACK[way] + Bits(FURTHER[way]); if (way > n || n + many > to.Length) throw Bad(); for (int k = 0; k < many; k++, n++) to[n] = to[n - way];
                }
            }
            if (n != to.Length) throw Bad(); from = null;
        }

        static InvalidDataException Bad() => new InvalidDataException("deflate: the data are damaged");
        static void Put(byte[] to, ref int n, byte b) { if (n >= to.Length) throw Bad(); to[n++] = b; }
        void Fill() { while (held <= 48 && at < end) { hold |= (ulong)from[at++] << held; held += 8; } }
        int Bits(int n) { if (n == 0) return 0; if (held < n) { Fill(); if (held < n) throw Bad(); } int x = (int)(hold & ((1UL << n) - 1)); hold >>= n; held -= n; return x; }
        int Sign(ushort[] tree) { if (held < DEEP) Fill(); int e = tree[(int)hold & (1 << DEEP) - 1], n = e & 15; if (n == 0 || n > held) throw Bad(); hold >>= n; held -= n; return e >> 4; }

        // the codes of the signs whose lengths stand in size from first on
        void Plant(int first, int many, ushort[] tree)
        {
            Array.Clear(tree, 0, tree.Length); Array.Clear(count, 0, count.Length); for (int k = 0; k < many; k++) count[size[first + k]]++; count[0] = 0; for (int n = 1, code = 0; n <= DEEP; n++) next[n] = code = code + count[n - 1] << 1;
            for (int k = 0; k < many; k++)
            {
                int n = size[first + k]; if (n == 0) continue; int code = next[n]++, turned = 0; if (code >= 1 << n) throw Bad(); for (int b = 0; b < n; b++) turned |= (code >> b & 1) << n - 1 - b;      // a code comes with its first bit first
                for (int k2 = turned; k2 < 1 << DEEP; k2 += 1 << n) tree[k2] = (ushort)(k << 4 | n);
            }
        }
    }
}
