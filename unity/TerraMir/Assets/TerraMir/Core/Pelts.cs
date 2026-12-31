// Step U996: seen from near, the larger animals were as smooth as if they were made of clay. Each kind of coat gets its grain: short hair, long hair in strands, bare skin in folds, the fine fur of small
// animals. The grain is one small picture for all of them (`Grain`), laid over a model from its sides, its top and its front by Shaders/Pelt.cginc and running from the front down to the back; which of the
// coats a model wears goes with its corners' colours, in the fourth number of the colour, for the shader of the animals has no other use for it (`Alpha`, 1: none).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Pelts
    {
        public const int NONE = 0, SHORT = 1, SHAGGY = 2, SKIN = 3, FINE = 4, SIDE = 128;

        // the models by the beginning of their names; "|": what comes after it looks along x, not along z (Core/Savanna, `Turned`)
        static readonly (int kind, string names)[] WHO =
        {
            (SHORT, "rs_hrs_ rs_elk_ swim_moose cow clf_ deer der_body der_head roe_ goat boar_ jgr_ hwl_ tpr_ mfl_ rs_osl_ own_rdr_ own_cml_ own_ibx_ own_stb_ own_brn_ own_crt_horse own_crt_head rs_bh_horse rs_bh_leg rs_pg_horse lynx pgf_body dog swim_dog stick_dog rs_sbk_ own_dsg_ capybara"
                  + " | zbr_ imp_ gzl_ grf_ wtg_ lns_ lnc_ kdu_ okp_ leo_ hyn_ lcn_ srv_ dkd_ cht_ klp_ ory_"),
            (SHAGGY, "bear rs_bis_ slv_ atr_ wf_ | bbn_ klb_"),
            (SKIN, " | ele_ rhn_ bgm_"),
            (FINE, "fox lsy_ hare rabbit squirrel badger raccoon otter beaver cat souslik brd_body brd_head brd_tail ltg_ pka_body nsh_ kpc_ kln_ own_mrm_ own_jrb_ rs_ml_mole | mng_ dmn_body srk_ xrs_ sng_ otc_ fbt_body dkb_jackal pgl_badger"),
        };
        // what is no hide on such a model
        static readonly string[] BARE = { "horn", "horns", "antlers", "tusk", "tongue", "hole", "stone", "rug", "packs", "jars", "man", "shoe", "print", "sled", "line", "apple", "anvil", "bird", "branch", "tree", "grass", "lodge", "carrot" };

        static readonly Dictionary<string, int> known = new Dictionary<string, int>();
        // the coat of a model, and whether it looks along x
        public static int Of(string type, out bool along)
        {
            int v; lock (known) if (!known.TryGetValue(type, out v)) known[type] = v = Find(type); along = v >= 10; return v % 10;
        }
        static int Find(string type)
        {
            foreach (string b in BARE) if (type.EndsWith(b)) return NONE; int best = 0, most = 0;
            foreach (var (kind, names) in WHO)
            {
                bool x = false; foreach (string n in names.Split(' ')) { if (n == "|") x = true; if (n.Length < 3 || n.Length <= most || !type.StartsWith(n)) continue; if (type.Length > n.Length && !n.EndsWith("_") && type[n.Length] != '_' && !char.IsDigit(type[n.Length]) && !type.EndsWith("head") && !type.EndsWith("body")) continue; most = n.Length; best = kind + (x ? 10 : 0); }
            }
            return best;
        }
        // the fourth number of the colours: a tenth under 1 for each coat and way
        public static double Alpha(string type) { int k = Of(type, out bool x); return k == NONE ? 1 : 1 - .1 * (2 * k - (x ? 0 : 1)); }

        // the picture: red short hair, green long hair, blue folds of skin; its middle light is one half, it closes on itself; hair runs along x
        public static byte[] Grain()
        {
            var px = new byte[SIDE * SIDE * 4]; for (int ch = 0; ch < 3; ch++)
            {
                var v = ch == 2 ? Folds() : Hairs(ch == 0 ? 1500 : 620, ch == 0 ? 15 : 34, ch == 0 ? 1.25 : 2.9, ch == 0 ? 1.2 : 4.5, 40 + ch); double sum = 0, dev = 0; foreach (double x in v) sum += x; sum /= v.Length; foreach (double x in v) dev += (x - sum) * (x - sum); dev = Math.Sqrt(dev / v.Length);
                for (int k = 0; k < v.Length; k++) px[k * 4 + ch] = (byte)Math.Max(0, Math.Min(255, Math.Round(127.5 + (v[k] - sum) / dev * 46)));
            }
            for (int k = 3; k < px.Length; k += 4) px[k] = 255; return px;
        }
        static int Round(int k) => (k % SIDE + SIDE) % SIDE;
        static double[] Hairs(int many, double length, double half, double bend, int seed)
        {
            var v = new double[SIDE * SIDE]; Array.Fill(v, .35); int wide = (int)Math.Ceiling(half) + 1; for (int h = 0; h < many; h++)
            {
                double x0 = Sculpt.Dice(h, seed) * SIDE, y0 = Sculpt.Dice(h, seed + 1) * SIDE, l = length * (.7 + .6 * Sculpt.Dice(h, seed + 2)), own = Sculpt.Dice(h, seed + 3), b = bend * (Sculpt.Dice(h, seed + 4) - .5) * 2;
                for (int i = 0; i <= l; i++)
                {
                    double t = i / l, y = y0 + b * Math.Sin(t * 2.6), r = half * Math.Sqrt(Math.Max(0, 1 - Math.Pow(2 * t - 1, 4))) * (1 - .5 * t); int cy = (int)Math.Round(y); for (int q = cy - wide; q <= cy + wide; q++)
                    {
                        double d = Math.Abs(q - y); if (d > r + .5) continue; double on = Math.Min(1, r + .5 - d), light = (.35 + .65 * own) * (.55 + .45 * t) * (1 - .45 * Math.Min(1, d / Math.Max(.5, r))); int at = Round(q) * SIDE + Round((int)x0 + i); v[at] += (light - v[at]) * on;
                    }
                }
            }
            return v;
        }
        // skin: small plates, the folds between them deeper in one place than in another, and a few long wrinkles across
        static double[] Folds()
        {
            const int N = 15, M = 24; double Wave(double x, double y, int p, int q, double o) => Math.Sin(2 * Math.PI * (p * x + q * y) + o); var v = new double[SIDE * SIDE]; for (int y = 0; y < SIDE; y++) for (int x = 0; x < SIDE; x++)
            {
                double fx = (double)x / SIDE, fy = (double)y / SIDE, u = (fx + .012 * Wave(fx, fy, 2, 3, 0) + .008 * Wave(fx, fy, 5, 4, 2)) * N, w = (fy + .012 * Wave(fx, fy, 3, -2, 1) + .006 * Wave(fx, fy, 6, 5, 4)) * M, a = 9, b = 9, own = 0; int iu = (int)Math.Floor(u), iw = (int)Math.Floor(w); for (int i = iu - 1; i <= iu + 1; i++) for (int j = iw - 1; j <= iw + 1; j++)
                {
                    int ci = (i % N + N) % N, cj = (j % M + M) % M; double du = i + .1 + .8 * Sculpt.Dice(ci * 31 + cj, 51) - u, dw = j + .1 + .8 * Sculpt.Dice(ci * 31 + cj, 52) - w, d = Math.Sqrt(du * du + dw * dw); if (d < a) { b = a; a = d; own = Sculpt.Dice(ci * 31 + cj, 53); } else if (d < b) b = d;
                }
                double gap = Math.Min(1, (b - a) / .34), deep = .5 + .5 * Wave(fx, fy, 2, -1, .7) * Wave(fx, fy, 1, 3, 2.1), fold = Math.Pow(Math.Max(0, Wave(fx, fy, 1, 9, 1.3 * Wave(fx, fy, 1, 1, .4))), 9); v[y * SIDE + x] = 1 - (1 - gap * gap * (3 - 2 * gap)) * (.35 + .65 * deep) + .22 * own - .55 * fold;
            }
            return v;
        }
    }
}
