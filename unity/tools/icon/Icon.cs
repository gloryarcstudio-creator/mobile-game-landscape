// Draws the game's icon (step U735): a house on a small island with a tree on a terrace. Everything is made of formulas (distance fields), nothing is taken from anywhere.
// dotnet run -c Release -- DIR [w=512] [h=512] [spp=36] [zoom=1] [down=0] [title=1] [mask=.5]   writes DIR/full.png (island on the water), back.png (the water alone), fore.png (the island alone, see-through
// around it). down: how far the island is moved down, in parts of half the picture's height; title: the game's name over it, for the picture at the start; mask: the corners of full.png are
// round, by this part of its width (.5: a circle). dotnet … -- DIR sign=96 writes sign.png, the white sign of the phone's messages. All of the game's pictures: make.sh
using System;
using System.IO;
using System.IO.Compression;
using System.Numerics;
using System.Threading.Tasks;
using static System.MathF;

static class Icon
{
    enum M { None, Water, Sand, Grass, Lip, Rock, Wall, Beam, Roof, Verge, Brick, Cap, Door, Knob, Glow, Glass, Frame, Shutter, Wood, Trunk, Leaf, Bush, Stone, Red, White, Yellow }

    // --- small helps
    static float Clamp(float x, float a = 0, float b = 1) => x < a ? a : x > b ? b : x;
    static float Mix(float a, float b, float t) => a + (b - a) * t;
    static Vector3 Mix(Vector3 a, Vector3 b, float t) => a + (b - a) * t;
    static float Step(float a, float b, float x) { float t = Clamp((x - a) / (b - a)); return t * t * (3 - 2 * t); }
    static float Fract(float x) => x - Floor(x);
    static float Hash(float x, float y) => Fract(Sin(x * 127.1f + y * 311.7f) * 43758.547f);
    static float Noise(float x, float y) { float i = Floor(x), j = Floor(y), u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); return Mix(Mix(Hash(i, j), Hash(i + 1, j), u), Mix(Hash(i, j + 1), Hash(i + 1, j + 1), u), v); }
    static float Noise(Vector3 p) { float k = Floor(p.Z), w = p.Z - k; w = w * w * (3 - 2 * w); return Mix(Noise(p.X + k * 37.3f, p.Y + k * 17.1f), Noise(p.X + (k + 1) * 37.3f, p.Y + (k + 1) * 17.1f), w); }
    static Vector3 Hex(int c) { float F(int s) => Pow(((c >> s) & 255) / 255f, 2.2f); return new Vector3(F(16), F(8), F(0)); }
    static float Smooth(float a, float b, float k) { float h = Max(k - Abs(a - b), 0) / k; return Min(a, b) - h * h * k * .25f; }
    static float Box(Vector3 p, Vector3 h, float r) { var q = Vector3.Abs(p) - h + new Vector3(r); return Vector3.Max(q, Vector3.Zero).Length() + Min(Max(q.X, Max(q.Y, q.Z)), 0) - r; }
    static float Ball(Vector3 p, Vector3 r) { float a = (p / r).Length(), b = (p / (r * r)).Length(); return b < 1e-6f ? -Min(r.X, Min(r.Y, r.Z)) : a * (a - 1) / b; }
    static float Drum(Vector3 p, float r, float h, float round) { float a = Sqrt(p.X * p.X + p.Z * p.Z) - r + round, b = Abs(p.Y) - h + round; return Min(Max(a, b), 0) + Sqrt(Max(a, 0) * Max(a, 0) + Max(b, 0) * Max(b, 0)) - round; }
    static Vector3 Turn(Vector3 p, float a) { float c = Cos(a), s = Sin(a); return new Vector3(c * p.X - s * p.Z, p.Y, s * p.X + c * p.Z); }

    // --- the island
    static readonly Vector3 HOUSE = new Vector3(.17f, .20f, .06f), TREE = new Vector3(-.55f, .47f, -.24f); const float FACE = .34f, GREAT = 1.24f;                   // how far the house is turned, how large it is
    static float Shore(Vector3 p) { float a = Atan2(p.Z, p.X), r = 1 + .045f * Sin(3 * a + .8f) + .03f * Sin(5 * a + 2); return Ball(new Vector3(p.X / r, p.Y + .10f, p.Z / r), new Vector3(1.10f, .27f, 1.00f)); }
    static void Near(ref float d, ref M m, float e, M n) { if (e < d) { d = e; m = n; } }

    static float Map(Vector3 p, out M m)
    {
        float d = 1e9f; m = M.None;
        Near(ref d, ref m, Shore(p) + .004f * Noise(p.X * 9, p.Z * 9), M.Sand);
        float ang = Atan2(p.Z, p.X), edge = 1 + .05f * Sin(4 * ang + 1) + .025f * Sin(9 * ang);
        Near(ref d, ref m, Ball(new Vector3(p.X / edge, p.Y - .02f, p.Z / edge), new Vector3(.90f, .20f, .80f)) + .008f * Noise(p.X * 14, p.Z * 14), M.Grass);
        // the terrace: rock with a cap of grass that hangs over
        var t = p - new Vector3(-.42f, .26f, -.26f); float ta = Atan2(t.Z, t.X), tr = 1 + .06f * Sin(3 * ta + 2) + .03f * Sin(7 * ta); var tq = new Vector3(t.X / tr, t.Y, t.Z / tr);
        if (t.Length() < 1.2f) { Near(ref d, ref m, Drum(tq, .42f - .05f * t.Y, .17f, .05f) + .035f * Noise(ta * 3.4f, t.Y * 2) + .012f * Noise(ta * 9, t.Y * 14), M.Rock); Near(ref d, ref m, Drum(tq - new Vector3(0, .185f, 0), .44f + .018f * Sin(ta * 11), .042f, .04f), M.Lip); }
        else Near(ref d, ref m, t.Length() - .7f, M.Rock);

        var c = p - TREE - new Vector3(0, .42f, 0); if (c.Length() < .75f)
        {
            Near(ref d, ref m, Drum(p - TREE - new Vector3(.01f * Sin(p.Y * 9), .06f, 0), .06f - .05f * (p.Y - TREE.Y - .06f), .2f, .02f), M.Trunk);
            float leaf = Ball(c - new Vector3(0, .02f, 0), new Vector3(.33f, .30f, .33f)); leaf = Smooth(leaf, (c - new Vector3(.20f, -.08f, .12f)).Length() - .20f, .06f); leaf = Smooth(leaf, (c - new Vector3(-.21f, -.09f, .10f)).Length() - .20f, .06f); leaf = Smooth(leaf, (c - new Vector3(.02f, .22f, -.01f)).Length() - .19f, .06f); leaf = Smooth(leaf, (c - new Vector3(0, -.10f, .24f)).Length() - .18f, .06f);
            leaf -= .022f * (Noise(p * 13) - .5f) + .012f * (Noise(p * 29) - .5f); Near(ref d, ref m, leaf * .85f, M.Leaf);
        }
        else Near(ref d, ref m, c.Length() - .6f, M.Leaf);

        var h = Turn(p - HOUSE, FACE) / GREAT; if ((h - new Vector3(0, .45f, 0)).Length() < 1f) { float near = d / GREAT; House(h, ref near, ref m); d = Min(d, near * GREAT); } else Near(ref d, ref m, ((h - new Vector3(0, .45f, 0)).Length() - .85f) * GREAT, M.Wall);

        static void Bush(Vector3 p, ref float d, ref M m, float x, float y, float z, float r) { var b = p - new Vector3(x, y, z); float e = b.Length() - r; if (e < .2f) { e = Smooth(e, (b - new Vector3(r * .8f, -r * .25f, r * .2f)).Length() - r * .7f, .04f); e = Smooth(e, (b - new Vector3(-r * .75f, -r * .3f, r * .25f)).Length() - r * .68f, .04f); e -= .014f * (Noise(p * 17) - .5f); } Near(ref d, ref m, e * .85f, M.Bush); }
        Bush(p, ref d, ref m, -.12f, .24f, .42f, .10f); Bush(p, ref d, ref m, .74f, .18f, .02f, .11f);
        static void Rock(Vector3 p, ref float d, ref M m, float x, float y, float z, float r, float s) { var b = p - new Vector3(x, y, z); float e = Ball(Turn(b, s), new Vector3(r, r * .72f, r * .85f)); if (e < .2f) e += .03f * (Noise(p * 7 + new Vector3(s)) - .5f); Near(ref d, ref m, e * .8f, M.Stone); }
        Rock(p, ref d, ref m, -.80f, .07f, .42f, .13f, .5f); Rock(p, ref d, ref m, -.66f, .06f, .58f, .075f, 2); Rock(p, ref d, ref m, .92f, .05f, .30f, .09f, 1);
        for (int i = 0; i < 7; i++) { float a = 1.05f + i * .19f + .1f * Sin(i * 5), r = .66f + .07f * Sin(i * 3.1f); var b = p - new Vector3(Cos(a) * r * 1.05f, .175f, Sin(a) * r * .93f); if (a > 1.25f && a < 1.62f) continue; Near(ref d, ref m, b.Length() - .024f, i % 3 == 0 ? M.Red : i % 3 == 1 ? M.White : M.Yellow); }
        return d;
    }

    const float WX = .29f, WZ = .33f, TALL = .37f, RISE = .36f;                      // half the width and the depth of the house, how high its walls and its gable are
    static void House(Vector3 h, ref float d, ref M m)
    {
        // walls with the gable
        float slope = RISE / WX, len = Sqrt(1 + slope * slope), top = (h.Y - TALL - RISE + Abs(h.X) * slope) / len, wall = Max(Box(h - new Vector3(0, .36f, 0), new Vector3(WX, .40f, WZ), .02f), top); Near(ref d, ref m, wall, M.Wall);
        // the roof: two slopes of rows of tiles
        float over = .10f, run = Sqrt((WX + over) * (WX + over) + (WX + over) * slope * (WX + over) * slope); float nx = slope / len, ny = 1 / len; float s = (Abs(h.X) * ny - (h.Y - TALL - RISE - .045f) * nx), n = Abs(h.X) * nx + (h.Y - TALL - RISE - .045f) * ny;     // s: down the slope from the ridge, n: out of it
        float row = s / (run / 6), at = Fract(row), shift = Floor(row) % 2 * .5f, tile = h.Z / .105f + shift, bump = .5f + .5f * Cos((Fract(tile) - .5f) * 2 * PI); var q = new Vector3(s - run / 2, n - .012f * at - .013f * bump * Step(0, .3f, at), h.Z);
        Near(ref d, ref m, Box(q, new Vector3(run / 2, .032f, WZ + .085f), .02f) * .8f, M.Roof);
        float zv = Abs(h.Z) - WZ - .085f; Near(ref d, ref m, Box(new Vector3(s - run / 2, n - .004f, zv), new Vector3(run / 2 + .02f, .048f, .026f), .015f), M.Verge);
        Near(ref d, ref m, Box(new Vector3(h.X, h.Y - TALL - RISE - .075f, h.Z), new Vector3(.045f, .04f, WZ + .10f), .03f), M.Verge);
        // the chimney
        var c = h - new Vector3(.17f, TALL + RISE * .80f, -.16f); Near(ref d, ref m, Box(c, new Vector3(.065f, .20f, .065f), .012f), M.Brick); Near(ref d, ref m, Box(c - new Vector3(0, .20f, 0), new Vector3(.085f, .028f, .085f), .014f), M.Cap);
        // beams at the corners and under the gable
        float ax = Abs(h.X), az = Abs(h.Z); Near(ref d, ref m, Box(new Vector3(ax - WX, h.Y - TALL / 2, az - WZ), new Vector3(.034f, TALL / 2 + .03f, .034f), .01f), M.Beam); Near(ref d, ref m, Box(new Vector3(h.X, h.Y - TALL - .005f, az - WZ), new Vector3(WX + .02f, .028f, .026f), .01f), M.Beam);
        // the door, on a step, under a round arch
        var o = h - new Vector3(0, .13f, WZ); float arch = Max(Max(Abs(o.X) - .085f, -(o.Y + .13f)), o.Y > .07f ? Sqrt(o.X * o.X + (o.Y - .07f) * (o.Y - .07f)) - .085f : -1); Near(ref d, ref m, Max(arch - .028f, Abs(o.Z) - .022f) * .9f, M.Frame); Near(ref d, ref m, Max(arch, Abs(o.Z) - .034f) * .9f, M.Door); Near(ref d, ref m, (o - new Vector3(.052f, 0, .04f)).Length() - .013f, M.Knob);
        Near(ref d, ref m, Box(h - new Vector3(0, -.005f, WZ + .10f), new Vector3(.17f, .028f, .10f), .012f), M.Wood);
        // the round window in the gable and the window with shutters at the side
        var w = h - new Vector3(0, TALL + .125f, WZ); float disc = Sqrt(w.X * w.X + w.Y * w.Y); Near(ref d, ref m, Max(Abs(disc - .086f) - .016f, Abs(w.Z) - .03f), M.Frame); Near(ref d, ref m, Max(disc - .084f, Abs(w.Z) - .012f), M.Glow); if (disc < .09f) Near(ref d, ref m, Max(Min(Abs(w.X), Abs(w.Y)) - .007f, Abs(w.Z) - .024f), M.Frame);
        var v = h - new Vector3(WX, .20f, -.02f); Near(ref d, ref m, Box(v, new Vector3(.012f, .085f, .085f), .003f), M.Glow); float fy = Abs(v.Y), fz = Abs(v.Z); Near(ref d, ref m, Min(Box(new Vector3(v.X, fy - .092f, v.Z), new Vector3(.026f, .014f, .106f), .005f), Box(new Vector3(v.X, v.Y, fz - .092f), new Vector3(.026f, .10f, .014f), .005f)), M.Frame); Near(ref d, ref m, Min(Box(v, new Vector3(.022f, .09f, .008f), .003f), Box(v, new Vector3(.022f, .008f, .09f), .003f)), M.Frame);
        Near(ref d, ref m, Box(new Vector3(v.X, v.Y, fz - .155f), new Vector3(.018f, .10f, .045f), .008f), M.Shutter);
    }

    static Vector3 Normal(Vector3 p) { const float e = .0015f; float F(float x, float y, float z) => Map(p + new Vector3(x, y, z), out _); return Vector3.Normalize(new Vector3(F(e, 0, 0) - F(-e, 0, 0), F(0, e, 0) - F(0, -e, 0), F(0, 0, e) - F(0, 0, -e))); }

    // --- the colours, in linear light
    static Vector3 Paint(M m, Vector3 p, ref Vector3 n)
    {
        switch (m)
        {
            case M.Sand: return Mix(Hex(0xF6D592), Hex(0xE2B468), Step(.02f, -.03f, p.Y)) * (.95f + .1f * Noise(p.X * 40, p.Z * 40));
            case M.Grass: case M.Lip: return Mix(Hex(0x6CC42E), Hex(0x9ADB3C), Clamp(Noise(p.X * 5, p.Z * 5) * .8f + .2f * Noise(p.X * 30, p.Z * 30)));
            case M.Rock: { float layer = Fract(p.Y * 11 + .5f * Noise(p.X * 4, p.Z * 4)); return Mix(Hex(0xB9753F), Hex(0xD9995A), Step(.2f, .8f, layer)); }
            case M.Wall: return Hex(0xFFE9B8) * (.97f + .05f * Noise(p * 25));
            case M.Beam: return Hex(0x8A4B24);
            case M.Roof: { var h = Turn(p - HOUSE, FACE) / GREAT; float slope = RISE / WX, len = Sqrt(1 + slope * slope), run = Sqrt((WX + .10f) * (WX + .10f) * (1 + slope * slope)), s = Abs(h.X) / len - (h.Y - TALL - RISE - .045f) * slope / len, row = Floor(s / (run / 6)), tile = Floor(h.Z / .105f + (row % 2 + 2) % 2 * .5f), v = Hash(row + (h.X > 0 ? 31 : 0), tile); return Mix(Hex(0xF03A12), Hex(0xFF7A26), v); }
            case M.Verge: return Hex(0xFFF3D6);
            case M.Brick: { float y = p.Y / .045f, x = (p.X + p.Z) / .07f + Floor(y) % 2 * .5f; bool line = Fract(y) < .16f || Fract(x) < .10f; return line ? Hex(0xE8C9A8) : Mix(Hex(0xB9502F), Hex(0xD06A40), Hash(Floor(x), Floor(y))); }
            case M.Cap: return Hex(0x7D6A5C);
            case M.Door: { var h = Turn(p - HOUSE, FACE) / GREAT; return Hex(0x1F8FA6) * (Fract(h.X / .043f + .5f) < .12f ? .6f : 1); }
            case M.Knob: return Hex(0xFFD24A);
            case M.Frame: return Hex(0xFFF8E6);
            case M.Shutter: return Hex(0x1F9DB0);
            case M.Wood: return Hex(0xB87840);
            case M.Trunk: return Hex(0x7A4A28);
            case M.Leaf: return Mix(Hex(0x2F9A34), Hex(0x86D13C), Clamp((p.Y - TREE.Y - .15f) / .55f * .8f + .35f * Noise(p * 12)));
            case M.Bush: return Mix(Hex(0x3FA534), Hex(0x8ED63F), Noise(p * 14));
            case M.Stone: return Mix(Hex(0xA9A096), Hex(0xCFC6BA), Noise(p * 9));
            case M.Red: return Hex(0xFF5470); case M.White: return Hex(0xFFFFFF); case M.Yellow: return Hex(0xFFD83A);
        }
        return Vector3.One;
    }

    static readonly Vector3 SUN = Vector3.Normalize(new Vector3(-.42f, .80f, .62f)), WARM = new Vector3(1.0f, .93f, .78f) * 1.42f, SKY = new Vector3(.52f, .74f, 1.0f) * .50f, EARTH = new Vector3(.62f, .60f, .36f) * .34f;

    static float Shadow(Vector3 p, Vector3 to) { float t = .012f; for (int i = 0; i < 70 && t < 3.2f; i++) { float d = Map(p + to * t, out _); if (d < .0008f) return 0; t += Max(d * .9f, .004f); } return 1; }
    static float Hollow(Vector3 p, Vector3 n) { float a = 0, w = 1; for (int i = 1; i <= 5; i++) { float r = .035f * i * (.6f + .25f * i); a += w * Max(0, r - Map(p + n * r, out _)); w *= .62f; } return Clamp(1 - 2.1f * a); }

    static Vector3 Light(Vector3 p, Vector3 n, Vector3 eye, M m, Vector3 sun)
    {
        var c = Paint(m, p, ref n); if (m == M.Glow) return Mix(new Vector3(1.0f, .56f, .08f), new Vector3(1.0f, .72f, .20f), Clamp(.5f + n.Y)) * 1.1f;
        float lit = Vector3.Dot(n, sun), soft = m == M.Leaf || m == M.Bush || m == M.Grass || m == M.Lip ? .25f : .06f, day = Clamp((lit + soft) / (1 + soft)); if (day > 0) day *= Shadow(p + n * .004f, sun); float hol = Hollow(p, n), up = .5f + .5f * n.Y;
        var amb = Mix(EARTH, SKY, up) * hol; var l = c * (WARM * day + amb); float rim = Pow(1 - Clamp(-Vector3.Dot(n, eye)), 3) * .16f * hol; var half = Vector3.Normalize(sun - eye); float shine = m == M.Roof || m == M.Door || m == M.Shutter ? .22f : m == M.Leaf ? .06f : .03f; l += new Vector3(1, .97f, .9f) * (shine * Pow(Max(0, Vector3.Dot(n, half)), 28) * day * 3) + SKY * rim; return l;
    }

    static Vector3 Sea(Vector3 p, Vector3 eye, Vector3 sun)
    {
        float d = Shore(new Vector3(p.X, .0f, p.Z)), far = Clamp((d - .05f) / 1.5f), wave = Noise(p.X * 3.1f + 5, p.Z * 6.3f) * .6f + Noise(p.X * 7 + 2, p.Z * 13) * .4f; var c = Mix(Hex(0x6FEBDD), Hex(0x22B8D8), Pow(far, .55f)); c = Mix(c, Hex(0x0F86C4), Step(.35f, 1.35f, far + .10f * wave)); c *= .93f + .14f * wave;
        float wob = .018f * Sin(Atan2(p.Z, p.X) * 9) + .02f * Noise(p.X * 9, p.Z * 9); float foam = Max(Step(.045f, .02f, Abs(d - .035f + wob)), .55f * Step(.022f, .006f, Abs(d - .17f + 1.5f * wob))) ; foam = Max(foam, .35f * Step(.86f, .92f, Noise(p.X * 2.6f + 9, p.Z * 11)) * Step(.3f, .6f, d));
        float day = Shadow(new Vector3(p.X, .004f, p.Z), sun); var l = c * (new Vector3(.50f, .50f, .48f) * day + new Vector3(.22f, .26f, .32f)); return Mix(l, new Vector3(1, 1, 1) * (.42f + .5f * day), foam);
    }

    static Vector3 Film(Vector3 c) { Vector3 F(Vector3 x) => x * (x * .30f + new Vector3(1)) / (x * (x * .28f + new Vector3(.55f)) + new Vector3(.52f)); c = F(c); float g = .3f * c.X + .59f * c.Y + .11f * c.Z; c = new Vector3(g) + (c - new Vector3(g)) * 1.12f; return new Vector3(Pow(Clamp(c.X), 1 / 2.2f), Pow(Clamp(c.Y), 1 / 2.2f), Pow(Clamp(c.Z), 1 / 2.2f)); }

    // --- the name of the game: letters of thick round strokes, cream on a red ground
    static readonly (char c, float w, float[] s)[] LETTERS =
    {
        ('Т', .66f, new[] { 0, 1, .66f, 1, .33f, 1, .33f, 0 }), ('Е', .48f, new[] { 0, 0, 0, 1, 0, 1, .48f, 1, 0, .5f, .40f, .5f, 0, 0, .48f, 0 }), ('Р', .53f, new[] { 0, 0, 0, 1, 0, 1, .27f, 1, 0, .48f, .27f, .48f }),
        ('А', .70f, new[] { 0, 0, .35f, 1, .35f, 1, .70f, 0, .15f, .30f, .55f, .30f }), ('М', .76f, new[] { 0, 0, 0, 1, 0, 1, .38f, .42f, .38f, .42f, .76f, 1, .76f, 1, .76f, 0 }), ('И', .56f, new[] { 0, 1, 0, 0, 0, 0, .56f, 1, .56f, 1, .56f, 0 })
    };
    const string NAME = "ТЕРРА МИР"; const float GAP = .37f, SPACE = .30f, STROKE = .115f, GROUND = .075f;
    static float Long() { float x = -GAP; foreach (char c in NAME) x += c == ' ' ? SPACE : Array.Find(LETTERS, l => l.c == c).w + GAP; return x; }
    static float Name(float x, float y)                                         // how far a point is from the middle line of the nearest letter
    {
        float d = 9, at = -Long() / 2; int k = 0; foreach (char c in NAME)
        {
            if (c == ' ') { at += SPACE; continue; } var l = Array.Find(LETTERS, q => q.c == c); float lean = (k % 2 == 0 ? 1 : -1) * .045f, u = x - at - l.w / 2, v = y - .5f + (k % 3 - 1) * .035f; k++; float a = u * Cos(lean) - v * Sin(lean) + l.w / 2, b = u * Sin(lean) + v * Cos(lean) + .5f; at += l.w + GAP; if (a < -.6f || a > l.w + .6f) continue;
            for (int i = 0; i < l.s.Length; i += 4) { float px = a - l.s[i], py = b - l.s[i + 1], bx = l.s[i + 2] - l.s[i], by = l.s[i + 3] - l.s[i + 1], h = Clamp((px * bx + py * by) / (bx * bx + by * by)); d = Min(d, Sqrt((px - bx * h) * (px - bx * h) + (py - by * h) * (py - by * h))); }
            if (c == 'Р') { float px = a - .27f, py = b - .74f; if (px > 0) d = Min(d, Abs(Sqrt(px * px + py * py) - .26f)); }
        }
        return d;
    }
    // the letters over a picture's point, seen straight from the front; alpha: how much of the point they cover
    static Vector3 Letters(float x, float y, out float alpha)
    {
        const float soft = .008f; float d = Name(x, y), below = Name(x - .02f, y + .10f), g = STROKE + GROUND; alpha = 0; var c = Vector3.Zero;
        float shade = .35f * Step(g + .16f, g - .02f, below); alpha = shade; c = Hex(0x06506E);
        float side = Step(g + soft, g - soft, Min(d, Name(x, y + .055f))); c = Mix(c, Hex(0x9C2A10), side); alpha = Max(alpha, side); float ground = Step(g + soft, g - soft, d); c = Mix(c, Hex(0xE4471B), ground); alpha = Max(alpha, ground);
        float face = Step(STROKE + soft, STROKE - soft, d); if (face > 0)
        {
            const float e = .012f; float r = Clamp(d / STROKE), dx = (Name(x + e, y) - Name(x - e, y)) / (2 * e), dy = (Name(x, y + e) - Name(x, y - e)) / (2 * e), bend = Step(.35f, 1, r); var n = Vector3.Normalize(new Vector3(dx * bend, dy * bend, 1.1f)); float lit = Clamp(Vector3.Dot(n, Vector3.Normalize(new Vector3(-.35f, .75f, .75f))));
            c = Mix(c, Mix(Hex(0xFFC44A), Hex(0xFFF6DC), Clamp(y * .9f + .15f)) * (.55f + .62f * lit), face);
        }
        return new Vector3(Pow(Clamp(c.X), 1 / 2.2f), Pow(Clamp(c.Y), 1 / 2.2f), Pow(Clamp(c.Z), 1 / 2.2f));
    }

    static void Main(string[] a)
    {
        float Of(string key, float d) { foreach (var s in a) if (s.StartsWith(key + "=")) return float.Parse(s[(key.Length + 1)..], System.Globalization.CultureInfo.InvariantCulture); return d; }
        if (Of("sign", 0) > 0) { Sign(a[0], (int)Of("sign", 96)); return; }
        float mask = Of("mask", 0); int W = (int)Of("w", 512), H = (int)Of("h", 512), side = (int)Round(Sqrt(Of("spp", 36))), spp = side * side; float zoom = Of("zoom", 1), down = Of("down", 0); bool title = Of("title", 0) > 0;
        Directory.CreateDirectory(a[0]); var full = new byte[W * H * 4]; var back = new byte[W * H * 4]; var fore = new byte[W * H * 4];
        float az = .52f, high = .50f, tall = 1.78f / 9 / zoom, wide = tall * W / H; var look = new Vector3(-.02f, .43f, .0f); var dir = new Vector3(Sin(az) * Cos(high), Sin(high), Cos(az) * Cos(high)); var from = look + dir * 9; var right = Vector3.Normalize(Vector3.Cross(new Vector3(0, 1, 0), dir)); var up = Vector3.Cross(dir, right);
        Parallel.For(0, H, y =>
        {
            var rnd = new Random(y * 7919 + 1); for (int x = 0; x < W; x++)
            {
                Vector3 land = default, sea = default, name = default; float hits = 0, cover = 0; for (int k = 0; k < spp; k++)
                {
                    float sx = (x + (k % side + .5f) / side) / W * 2 - 1, sy = 1 - (y + (k / side + .5f) / side) / H * 2, u = sx * wide, v = (sy + down) * tall; var ray = Vector3.Normalize(-dir + right * u + up * v); float j1 = (float)rnd.NextDouble(), j2 = (float)rnd.NextDouble(); var sun = Vector3.Normalize(SUN + new Vector3(j1 - .5f, (float)rnd.NextDouble() - .5f, j2 - .5f) * .11f);
                    if (title) { float unit = Long() / (.60f * 2 * W / H), ly = (sy - .37f) * unit; if (ly > -.5f && ly < 1.5f) { var c = Letters(sx * W / H * unit, ly, out float al); name += c * al; cover += al; } }
                    float water = ray.Y < -.02f ? from.Y / -ray.Y : 400, t = 6.6f; M m = M.None; bool hit = false; if (Vector3.Cross(ray, from - new Vector3(0, .5f, 0)).Length() < 1.7f) for (int i = 0; i < 160 && t < water && t < 12; i++) { float d = Map(from + ray * t, out m); if (d < .0006f) { hit = true; break; } t += d * .85f; }
                    if (hit && t < water) { var p = from + ray * t; land += Film(Light(p, Normal(p), ray, m, sun)); hits++; }
                    sea += Film(Sea(from + ray * water, ray, sun));
                }
                sea /= spp; float part = hits / spp, over = cover / spp; if (hits > 0) land /= hits; Put(back, sea, 1); Put(fore, land, part); Put(full, (sea * (1 - part) + land * part) * (1 - over) + name / spp, mask > 0 ? Clamp(.5f - Corner(x + .5f - W / 2f, y + .5f - H / 2f, W / 2f - 1, H / 2f - 1, mask * W)) : 1);
                void Put(byte[] to, Vector3 c, float al) { int o = (y * W + x) * 4; to[o] = (byte)(Clamp(c.X) * 255 + .5f); to[o + 1] = (byte)(Clamp(c.Y) * 255 + .5f); to[o + 2] = (byte)(Clamp(c.Z) * 255 + .5f); to[o + 3] = (byte)(al * 255 + .5f); }
            }
        });
        Png(Path.Combine(a[0], "full.png"), full, W, H); Png(Path.Combine(a[0], "back.png"), back, W, H); Png(Path.Combine(a[0], "fore.png"), fore, W, H);
    }

    static float Corner(float x, float y, float w, float h, float r) { float a = Max(Abs(x) - w + r, 0), b = Max(Abs(y) - h + r, 0); return Sqrt(a * a + b * b) + Min(Max(Abs(x) - w + r, Abs(y) - h + r), 0) - r; }

    // a house on a wave, white; the phone gives it its own colour
    static void Sign(string dir, int size)
    {
        Directory.CreateDirectory(dir); var to = new byte[size * size * 4]; for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            int n = 0; for (int k = 0; k < 64; k++)
            {
                float u = (x + (k % 8 + .5f) / 8) / size * 24 - 12, v = 12 - (y + (k / 8 + .5f) / 8) / size * 24, roof = Max((Abs(u) * .74f + (v - 9.2f) * .67f), 2.0f - v), under = (Abs(u) * .74f + (v - 6.4f) * .67f), body = Max(Max(Abs(u) - 5.4f, -5.2f - v), under), door = Max(Abs(u) - 1.6f, Max(-6 - v, v < -.6f ? -1 : Sqrt(u * u + (v + .6f) * (v + .6f)) - 1.6f)), chimney = Max(Abs(u - 4.6f) - 1.1f, Max(v - 8.4f, 3 - v)), wave = Abs(v + 8.6f - .9f * Sin(u * .85f)) - .95f;
                bool on = roof < 0 && under > 1.0f && v > .8f || body < 0 && door > 0 || chimney < 0 && under > 1.0f || wave < 0 && Abs(u) < 10; if (on) n++;
            }
            int o = (y * size + x) * 4; to[o] = to[o + 1] = to[o + 2] = 255; to[o + 3] = (byte)(n * 255 / 64);
        }
        Png(Path.Combine(dir, "sign.png"), to, size, size);
    }

    static void Png(string path, byte[] rgba, int W, int H)
    {
        using var f = File.Create(path); f.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }); var raw = new MemoryStream(); using (var z = new ZLibStream(raw, CompressionLevel.Optimal, true)) for (int y = 0; y < H; y++) { z.WriteByte(0); z.Write(rgba, y * W * 4, W * 4); }
        byte[] Be(uint v) => new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v }; void Chunk(string t, byte[] d) { var b = new byte[4 + d.Length]; for (int i = 0; i < 4; i++) b[i] = (byte)t[i]; d.CopyTo(b, 4); uint c = 0xFFFFFFFF; foreach (byte q in b) { c ^= q; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? c >> 1 ^ 0xEDB88320 : c >> 1; } f.Write(Be((uint)d.Length)); f.Write(b); f.Write(Be(~c)); }
        var h = new MemoryStream(); h.Write(Be((uint)W)); h.Write(Be((uint)H)); h.Write(new byte[] { 8, 6, 0, 0, 0 }); Chunk("IHDR", h.ToArray()); Chunk("IDAT", raw.ToArray()); Chunk("IEND", Array.Empty<byte>());
    }
}
