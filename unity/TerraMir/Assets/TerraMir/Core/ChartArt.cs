// Step U827: the archipelago's map drawn as an illustration, eight points to a cell instead of three: coasts without corners, terraces that throw a shadow, a sandy rim, surf, groves of single
// trees, roofs with two slopes, and clouds in heaps over what nobody has seen. Take() copies what is needed, Paint() then runs beside the game and touches nothing of it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class ChartArt
    {
        const int S = ArchipelagoMap.S; const float COAST = .42f;   // of the spread mask: a lone cell of land still stands out of the sea
        static readonly int[] SEA = { 0x2a6db1, 0x327bbb, 0x3f8ec6, 0x55a9d1, 0x74c5d6, 0x9adfd8 };       // −4 … 1
        static readonly int[][] LAND =
        {
            new[] { 0xecd59d, 0xa4db69, 0x8bcf57, 0x74bf4a, 0x62ad42, 0x539b3b },                         // meadow: the beach, then up the terraces
            new[] { 0xefdaa6, 0xeacb8f, 0xe3bc7b, 0xdaac6a, 0xce9d5d, 0xc08d51 },                         // sand
            new[] { 0xecd59d, 0x79cd5f, 0x60ba51, 0x4ca746, 0x3e933e, 0x327e36 },                         // jungle
            new[] { 0xe3cda0, 0xbdb584, 0xb1a881, 0xa3987a, 0x948974, 0x847b6c },                         // rock
            new[] { 0xe9e6da, 0xf6fafb, 0xebf2f7, 0xdfe9f1, 0xd2e0ea, 0xc5d5e3 },                         // snow
        };
        static readonly int[] INLAND = { 0xb6e37c, 0xefdaa6, 0x90d96f, 0xcbc293, 0xf6fafb };      // step U982: the lowest terrace beyond the beach
        static readonly int[] ASH = { 0xa08e80, 0x8b7a70, 0x7a6a63, 0x6b5c57, 0x5e504d, 0x514543 }; const int LAVA = 0xf0641e, HOT = 0xffc247;      // step U972: the volcano
        static readonly int[] TREE = { 0x3f9440, 0x6a9c3c, 0x2b7f3c, 0x4d8248, 0x5b9184 }, ROOF = { 0xd65a3c, 0x2b8a8f, 0xd98d3a }, THATCH = { 0xe0b04a, 0x4f8a92, 0xeef3f7 };      // the neighbours': of straw, of painted boards, under snow
        const int RED = 0xe2452f, BLUE = 0x4a66d8, GOLD = 0xc98a2e, PINK = 0xf07aa4; byte[] field;      // step U983: the poppies and the cornflowers; step U985: the golden grass
        readonly Dictionary<int, int> theirs = new Dictionary<int, int>();
        const int PATH = 0xdcc593, DECK = 0xb07a45, STONE = 0xa39b90, BUSH = 0x58a544, FOAM = 0xffffff, SHADE = 0x16324a, WHITE = 0xffffff, DUSK = 0xb4c6d8;

        // step U1193: the plain colour of a cell, for the model in the hall
        public static int Plain(LandShape land, int c) 
        {
            int y = land.Heights[c], i = c % land.W, j = c / land.W; if (y < 2) return SEA[Math.Max(0, Math.Min(5, y + 4))]; bool beach = false; if (y == 2) for (int q = -1; q <= 1; q++) for (int t = -1; t <= 1; t++) beach |= land.Inb(i + t, j + q) && land.Heights[land.Idx(i + t, j + q)] < 2;
            int b = ArchipelagoMap.Biome(i, j, land.ArtRevision); return beach ? LAND[b][0] : y == 2 ? INLAND[b] : LAND[b][Math.Min(5, y - 2)];
        }

        int W, H, w, h; float[] high, deep, mask, way, veil, lush; float[][] kind; byte[] what, bld, biome; bool[] deck; byte[] img; LandShape cone; BrookBed.Wets fire;

        // what the picture is made of, cell by cell; quick
        public ChartArt Take(LandShape land, Lands lands)
        {
            cone = Volcano.On(land) ? land : null; fire = land.Lava; W = land.W; H = land.H; w = W * S; h = H * S; int n = land.N; high = new float[n]; deep = new float[n]; mask = new float[n]; way = new float[n]; veil = new float[n]; lush = new float[n]; field = new byte[n]; kind = new float[5][]; for (int b = 0; b < 5; b++) kind[b] = new float[n]; biome = new byte[n]; deck = new bool[n];
            what = (byte[])land.Obj.Clone(); bld = (byte[])land.Bld.Clone(); theirs.Clear(); foreach (var q in land.Neighbours) { int c = land.Idx(q.i, q.j); if (land.NeighbourAt(c)) theirs[c] = THATCH[Math.Min(land.Protected[c] - 2, 2)]; }
            for (int c = 0; c < n; c++)
            {
                int y = land.Heights[c]; bool dry = y >= 2; if (dry && land.Dry != null) { lush[c] = (float)land.Dry(c); if (Glades.Rich(land, c, out int flowers) > .3) field[c] = (byte)flowers; else if (Glades.Golden(land, c) > .3) field[c] = Undergrowth.OATS; else if (Glades.Torches(land, c) > .3) field[c] = Undergrowth.TORCH; } mask[c] = dry ? 1 : 0; deep[c] = Math.Min(y, 1); high[c] = y; deck[c] = land.BridgeAt[c] != 0; way[c] = dry && (land.Path[c] != 0 || land.StairCell[c] != 0) && !deck[c] ? 1 : 0;
                if (dry) kind[biome[c] = (byte)ArchipelagoMap.Biome(c % W, c / W, land.ArtRevision)][c] = 1; else what[c] = 0;
                if (dry && lands.Hidden(c))   // over the unseen lands and two cells of the sea round them
                    for (int q = -2; q <= 2; q++) for (int t = -2; t <= 2; t++) { int i = c % W + t, j = c / W + q; if (Math.Abs(q * t) < 4 && land.Inb(i, j)) veil[land.Idx(i, j)] = 1; }
            }
            // the sea beside a land is as high as that land, or every coast would sink under its own slope
            for (int c = 0; c < n; c++) if (mask[c] == 0) { float s = 0, m = 0; for (int q = -1; q <= 1; q++) for (int t = -1; t <= 1; t++) { int i = c % W + t, j = c / W + q; if (land.Inb(i, j) && land.Heights[land.Idx(i, j)] >= 2) { s += land.Heights[land.Idx(i, j)]; m++; } } high[c] = m > 0 ? s / m : 2; }
            var soft = new float[n]; for (int c = 0; c < n; c++) { float s = 0, m = 0; for (int q = -1; q <= 1; q++) for (int t = -1; t <= 1; t++) { int i = c % W + t, j = c / W + q; if (land.Inb(i, j)) { s += deep[land.Idx(i, j)]; m++; } } soft[c] = s / m; } deep = soft;     // the floor goes down in steps; the colour does not
            return this;
        }

        // the picture, W·S wide and H·S high, four bytes a pixel, the southern row first, as textures lie
        public byte[] Paint() { img = new byte[w * h * 4]; Ground(); Waves(); Things(); Clouds(); return img; }

        // a field of cells spread over the pixels of a row of cells: a quadratic spline, smooth and without overshooting. The other way is done row by row in Row()
        float[] Wide(float[] cell) { var o = new float[w * H]; for (int px = 0; px < w; px++) { Weights(px, W, out int a, out int b, out int c, out float p, out float q, out float r); for (int j = 0; j < H; j++) o[j * w + px] = cell[j * W + a] * p + cell[j * W + b] * q + cell[j * W + c] * r; } return o; }
        static void Weights(int at, int n, out int a, out int b, out int c, out float p, out float q, out float r) { b = at / S; float t = (at % S + .5f) / S; a = Math.Max(0, b - 1); c = Math.Min(n - 1, b + 1); p = .5f * (1 - t) * (1 - t); r = .5f * t * t; q = 1 - p - r; }
        void Row(float[] wide, int py, float[] o) { Weights(Math.Max(0, Math.Min(h - 1, py)), H, out int a, out int b, out int c, out float p, out float q, out float r); a *= w; b *= w; c *= w; for (int x = 0; x < w; x++) o[x] = wide[a + x] * p + wide[b + x] * q + wide[c + x] * r; }

        void Ground()
        {
            float[] Y = Wide(high), D = Wide(deep), M = Wide(mask), P = Wide(way), L = Wide(lush), l = new float[w], y = new float[w], north = new float[w], south = new float[w], d = new float[w], m = new float[w], p = new float[w]; var rough = new Noise(w, h, .11f); var grain = new Noise(w, h, .35f); var K = new float[5][]; var k = new float[5][]; for (int b = 0; b < 5; b++) { K[b] = Wide(kind[b]); k[b] = new float[w]; }
            for (int py = 0; py < h; py++)
            {
                Row(Y, py, y); Row(Y, py - 3, north); Row(Y, py + 1, south); Row(D, py, d); Row(M, py, m); Row(P, py, p); Row(L, py, l); for (int b = 0; b < 5; b++) Row(K[b], py, k[b]);
                for (int px = 0; px < w; px++)
                {
                    float r, g, bl, dry = Step(COAST - .03f, COAST + .03f, m[px]);
                    float q = Math.Max(0, Math.Min(4.999f, d[px] + 4)); Mix(SEA[(int)q], SEA[(int)q + 1], q - (int)q, out r, out g, out bl);
                    if (dry < 1)
                    {
                        float ragged = .5f + .5f * rough.Of(px, py), surf = Step(.27f, .36f, m[px]) * .85f + Step(.10f, .14f, m[px]) * (1 - Step(.17f, .21f, m[px])) * .5f * Step(.35f, .6f, ragged); Over(FOAM, Math.Min(.9f, surf), ref r, ref g, ref bl);
                    }
                    if (dry > 0)
                    {
                        // which terrace, softened by a pixel at its edge; in the shade of the higher one to the north-west, lit along the edge to the south-east
                        float s = y[px] + .5f; int level = (int)s; float edge = Math.Abs((px + 1 < w ? y[px + 1] : y[px]) - y[px]) + Math.Abs(south[px] - y[px]) + 1e-4f, full = Math.Min(1, (s - level) / edge);
                        float far = Step(.34f, .52f, l[px]); Colour(px, k, level, far, out float lr, out float lg, out float lb); if (full < 1) { Colour(px, k, level - 1, far, out float r2, out float g2, out float b2); lr = r2 + (lr - r2) * full; lg = g2 + (lg - g2) * full; lb = b2 + (lb - b2) * full; }
                        if (cone != null) Burnt((px + .5) / S, (py + .5) / S, level, ref lr, ref lg, ref lb);
                        float above = north[Math.Max(0, px - 3)] + .5f, over = Math.Min(1, Math.Max(0, above - (level + 1)) * 6), light = 1 - .26f * over + .10f * Math.Max(0, 1 - (s - level) * 5) * (level > 2 ? 1 : 0) + .02f * grain.Of(px, py); lr *= light; lg *= light; lb *= light;
                        if (p[px] > .5f) Over(PATH, Step(.5f, .58f, p[px]) * .95f, ref lr, ref lg, ref lb);
                        float wet = 1 - Step(COAST + .02f, COAST + .12f, m[px]); lr *= 1 - .10f * wet; lg *= 1 - .10f * wet; lb *= 1 - .08f * wet;
                        r += (lr - r) * dry; g += (lg - g) * dry; bl += (lb - bl) * dry;
                    }
                    Put(px, py, r, g, bl);
                }
            }
        }
        // step U972: ash and lava on the volcano
        void Burnt(double x, double z, int level, ref float r, ref float g, ref float b)
        {
            double dx = x - Volcano.X0, dz = z - Volcano.Z0; if (dx * dx + dz * dz > Volcano.FOOT * Volcano.FOOT) return; Over(ASH[Math.Max(0, Math.Min(5, level - 3))], (float)Volcano.Ash(cone, x, z), ref r, ref g, ref b);
            double lava = fire != null ? fire.Deep(x, z) : 0; if (lava <= .3) return; Over(LAVA, Step(.3f, .55f, (float)lava), ref r, ref g, ref b); Over(HOT, Step(.6f, 1, (float)lava), ref r, ref g, ref b);
        }
        void Colour(int px, float[][] k, int level, float far, out float r, out float g, out float b)
        {
            int up = Math.Max(0, Math.Min(5, level - 2)); float all = 0; r = g = b = 0; for (int q = 0; q < 5; q++) { float s = k[q][px]; if (s <= 0) continue; s *= s; int c = LAND[q][up]; float cr = c >> 16 & 255, cg = c >> 8 & 255, cb = c & 255; if (up == 0 && far > 0) { int t = INLAND[q]; cr += ((t >> 16 & 255) - cr) * far; cg += ((t >> 8 & 255) - cg) * far; cb += ((t & 255) - cb) * far; } r += cr * s; g += cg * s; b += cb * s; all += s; } if (all <= 0) { Rgb(LAND[0][up], out r, out g, out b); return; } r /= all; g /= all; b /= all;
        }

        // little waves drawn on the open sea, as on old maps
        void Waves()
        {
            for (int j = 2; j < H - 2; j += 5) for (int i = 2; i < W - 3; i += 6)
            {
                int c = Math.Min(H - 2, j + (int)(Hash(i, j) * 4)) * W + Math.Min(W - 3, i + (int)(Hash(j, i + 7) * 5)); bool open = true; for (int q = -1; q <= 1; q++) for (int t = -1; t <= 2; t++) if (deep[c + q * W + t] > -2 || veil[c + q * W + t] > 0) open = false; if (!open) continue;
                float x0 = (c % W) * S, y0 = (c / W + .5f) * S; for (int px = 0; px < 18; px++) { float t = px % 9 / 8f, y = y0 - 2.6f * (float)Math.Sin(t * Math.PI); for (int q = -1; q <= 1; q++) { int py = (int)Math.Floor(y) + q; float on = Math.Max(0, 1 - Math.Abs(py + .5f - y - .5f)); Dab((int)x0 + px, py, WHITE, .34f * on); } }
            }
        }

        // bridges, bushes, stones, trees and roofs, the northern ones first
        void Things()
        {
            for (int c = 0; c < W * H; c++) if (deck[c]) { int x0 = c % W * S, y0 = c / W * S; for (int q = 0; q < S; q++) for (int t = 0; t < S; t++) { float board = (q + t) % 4 == 0 ? .82f : 1; Put(x0 + t, y0 + q, (DECK >> 16 & 255) * board, (DECK >> 8 & 255) * board, (DECK & 255) * board); } }
            var seen = new bool[256];
            for (int c = 0; c < W * H; c++)
            {
                if (bld[c] == LandShape.THEIRS) { if (theirs.TryGetValue(c, out int thatch)) Roof(c % W, c % W + 1, c / W, c / W + 1, thatch); continue; }      // step U980: the houses of the neighbours, two cells wide each
                if (bld[c] != 0) { if (!seen[bld[c]]) { seen[bld[c]] = true; Roof(c); } continue; }
                if (field[c] != 0 && what[c] == 0 && way[c] == 0) for (int q = 0; q < 5; q++) { int fx = (int)((c % W + Hash(c, q + 21)) * S), fy = (int)((c / W + Hash(c, q + 41)) * S); int hue = field[c] == Lawn.POPPY ? RED : field[c] == Lawn.CORNFLOWER ? BLUE : field[c] == Undergrowth.TORCH ? PINK : GOLD; Dab(fx, fy, hue, .9f); Dab(fx + 1, fy, hue, .55f); Dab(fx, fy + 1, hue, .55f); }
                int o = what[c]; if (o == 0) continue; float x = (c % W + .5f + .36f * (Hash(c, 3) - .5f)) * S, y = (c / W + .5f + .36f * (Hash(c, 5) - .5f)) * S, size = .85f + .3f * Hash(c, 9);
                if (o == Flora.T_TREE || o == Flora.T_ORCHARD || o == Flora.T_FRUIT) Ball(x, y, S * .50f * size, TREE[biome[c]], .30f); else if (o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) Ball(x, y, S * .30f * size, BUSH, .22f); else if (o == Flora.T_BOULDER) Ball(x, y, S * .34f * size, STONE, .30f);
            }
        }
        // a crown or a stone from above: its shadow to the south-east, its light from the north-west
        void Ball(float x, float y, float r, int colour, float depth)
        {
            int R = (int)r + 4; for (int q = -R; q <= R; q++) for (int t = -R; t <= R; t++) { float dx = (int)x + t + .5f - x - r * .45f, dy = (int)y + q + .5f - y - r * .45f; Dab((int)x + t, (int)y + q, SHADE, depth * Math.Max(0, Math.Min(1, r - (float)Math.Sqrt(dx * dx + dy * dy) + .5f))); }
            Rgb(colour, out float cr, out float cg, out float cb);
            for (int q = -R; q <= R; q++) for (int t = -R; t <= R; t++)
            {
                float dx = (int)x + t + .5f - x, dy = (int)y + q + .5f - y, on = Math.Max(0, Math.Min(1, r - (float)Math.Sqrt(dx * dx + dy * dy) + .5f)); if (on <= 0) continue; float light = 1 - .30f * (dx + dy) / (r * 1.4f); Dab((int)x + t, (int)y + q, cr * light, cg * light, cb * light, on);
            }
        }
        void Roof(int first)
        {
            int id = bld[first], i0 = first % W, i1 = i0, j0 = first / W, j1 = j0; for (int j = j0; j < Math.Min(H, j0 + 8); j++) for (int i = Math.Max(0, i0 - 7); i < Math.Min(W, first % W + 8); i++) if (bld[j * W + i] == id) { i0 = Math.Min(i0, i); i1 = Math.Max(i1, i); j1 = Math.Max(j1, j); }
            Roof(i0, i1, j0, j1, ROOF[id % 3 == 1 ? 1 : id % 7 == 2 ? 2 : 0]);
        }
        void Roof(int i0, int i1, int j0, int j1, int colour)
        {
            float x0 = (i0 + .12f) * S, x1 = (i1 + .88f) * S, y0 = (j0 + .12f) * S, y1 = (j1 + .88f) * S; bool lies = x1 - x0 >= y1 - y0; Rgb(colour, out float r, out float g, out float b);
            for (int py = (int)y0; py <= (int)y1 + 3; py++) for (int px = (int)x0; px <= (int)x1 + 3; px++) Dab(px, py, SHADE, .34f * In(px - 2.4f, py - 2.4f, x0, y0, x1, y1));
            for (int py = (int)y0; py <= (int)y1; py++) for (int px = (int)x0; px <= (int)x1; px++)
            {
                float on = In(px, py, x0, y0, x1, y1), across = lies ? (py + .5f - y0) / (y1 - y0) : (px + .5f - x0) / (x1 - x0), rim = Math.Min(Math.Min(px + .5f - x0, x1 - px - .5f), Math.Min(py + .5f - y0, y1 - py - .5f)), light = (across < .5f ? 1.13f : .84f) * (Math.Abs(across - .5f) < .07f ? 1.12f : 1) * (rim < 1 ? .72f : 1); Dab(px, py, r * light, g * light, b * light, on);
            }
        }
        static float In(float px, float py, float x0, float y0, float x1, float y1) => Math.Max(0, Math.Min(1, Math.Min(px + 1, x1) - Math.Max(px, x0))) * Math.Max(0, Math.Min(1, Math.Min(py + 1, y1) - Math.Max(py, y0)));

        // heaps of cloud with their shadow on the sea; what lies beneath is only guessed at
        void Clouds()
        {
            const int KEEP = 16, FALL = 5; float[] V = Wide(veil), v = new float[w]; var large = new Heaps(W, H, 4.6f, 0); var small = new Heaps(W, H, 1.9f, 50); var ring = new float[KEEP][]; for (int q = 0; q < KEEP; q++) ring[q] = new float[w]; int made = 0;
            void Make(int py)
            {
                Row(V, py, v); var o = ring[py % KEEP]; for (int px = 0; px < w; px++)
                {
                    if (v[px] <= .02f) { o[px] = -1; continue; } float x = px * (1f / S), z = py * (1f / S); o[px] = v[px] * 1.5f - .95f + .64f * large.At(x, z) + .22f * small.At(x, z);
                }
            }
            for (int py = 0; py < h; py++)
            {
                while (made < h && made <= py + 2) Make(made++); float[] at = ring[py % KEEP], up = ring[Math.Max(0, py - 2) % KEEP], low = ring[Math.Min(h - 1, py + 2) % KEEP], far = ring[Math.Max(0, py - FALL) % KEEP];
                for (int px = 0; px < w; px++)
                {
                    float fall = Step(0, .16f, far[Math.Max(0, px - FALL + 1)]), on = Step(0, .16f, at[px]); if (fall <= 0 && on <= 0) continue; int o = Index(px, py); float r = img[o], g = img[o + 1], b = img[o + 2];
                    if (on < 1) Over(SHADE, .26f * fall * (1 - on), ref r, ref g, ref b);
                    if (on > 0) { float slope = low[Math.Min(w - 1, px + 2)] - up[Math.Max(0, px - 2)], lit = Math.Max(0, Math.Min(1, .74f + slope * 1.9f + at[px] * .12f)); Mix(DUSK, WHITE, lit, out float cr, out float cg, out float cb); on *= .94f; r += (cr - r) * on; g += (cg - g) * on; b += (cb - b) * on; }
                    Put(px, py, r, g, b);
                }
            }
        }

        // round heaps thrown about on a grid `size` cells wide, each a flat dome that hides the lower ones: 0 … 1
        // Step U838: the heaps are laid out once, not for every point again
        sealed class Heaps
        {
            readonly float size; readonly int wide; readonly float[] cx, cz, rr, tall;
            public Heaps(int W, int H, float size, int seed)
            {
                this.size = size; wide = (int)(W / size) + 4; int high = (int)(H / size) + 4; cx = new float[wide * high]; cz = new float[wide * high]; rr = new float[wide * high]; tall = new float[wide * high];
                for (int q = 0; q < high; q++) for (int t = 0; t < wide; t++) { int i = t - 1, j = q - 1, k = q * wide + t; cx[k] = i + .15f + .7f * Hash(i + seed, j); cz[k] = j + .15f + .7f * Hash(j + seed, i + 31); float r = .72f + .34f * Hash(i, j + seed + 7); rr[k] = r * r; tall[k] = .75f + .25f * Hash(i + 11, j + seed); }
            }
            public float At(float x, float z)
            {
                x /= size; z /= size; int k = (int)z * wide + (int)x; float best = 0;
                for (int q = 0; q < 3; q++, k += wide) for (int o = k; o < k + 3; o++) { float dx = x - cx[o], dz = z - cz[o], d = (1 - (dx * dx + dz * dz) / rr[o]) * tall[o]; if (d > best) best = d; }
                return best;
            }
        }

        // smooth noise, −1 … 1
        static float Hash(int x, int y) { unchecked { uint k = (uint)x * 374761393u + (uint)y * 668265263u; k = (k ^ k >> 13) * 1274126177u; return ((k ^ k >> 16) & 0xffff) / 65535f; } }
        // over a grid whose cells are 1 / step points wide
        sealed class Noise
        {
            readonly float step; readonly int wide; readonly float[] at;
            public Noise(int w, int h, float step) { this.step = step; wide = (int)(w * step) + 2; int high = (int)(h * step) + 2; at = new float[wide * high]; for (int j = 0; j < high; j++) for (int i = 0; i < wide; i++) at[j * wide + i] = Hash(i, j); }
            public float Of(int px, int py)
            {
                float x = px * step, y = py * step; int i = (int)x, j = (int)y, k = j * wide + i; float s = x - i, t = y - j; s = s * s * (3 - 2 * s); t = t * t * (3 - 2 * t); float a = at[k], c = at[k + wide]; a += (at[k + 1] - a) * s; c += (at[k + wide + 1] - c) * s; return (a + (c - a) * t) * 2 - 1;
            }
        }

        int Index(int px, int py) => ((h - 1 - py) * w + px) * 4;
        void Put(int px, int py, float r, float g, float b) { int o = Index(px, py); img[o] = Byte(r); img[o + 1] = Byte(g); img[o + 2] = Byte(b); img[o + 3] = 255; }
        void Dab(int px, int py, int colour, float on) { Rgb(colour, out float r, out float g, out float b); Dab(px, py, r, g, b, on); }
        void Dab(int px, int py, float r, float g, float b, float on) { if (on <= 0 || px < 0 || py < 0 || px >= w || py >= h) return; int o = Index(px, py); img[o] = Byte(img[o] + (r - img[o]) * on); img[o + 1] = Byte(img[o + 1] + (g - img[o + 1]) * on); img[o + 2] = Byte(img[o + 2] + (b - img[o + 2]) * on); }
        static byte Byte(float v) => (byte)Math.Max(0, Math.Min(255, v + .5f));
        static float Step(float a, float b, float x) { x = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return x * x * (3 - 2 * x); }
        static void Rgb(int c, out float r, out float g, out float b) { r = c >> 16 & 255; g = c >> 8 & 255; b = c & 255; }
        static void Mix(int a, int c, float t, out float r, out float g, out float b) { Rgb(a, out r, out g, out b); Over(c, t, ref r, ref g, ref b); }
        static void Over(int c, float t, ref float r, ref float g, ref float b) { Rgb(c, out float r2, out float g2, out float b2); r += (r2 - r) * t; g += (g2 - g) * t; b += (b2 - b) * t; }
    }
}
