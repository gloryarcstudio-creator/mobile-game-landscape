// Step U1125: where two paints meet. The paint of a model lies on its corners, and between a corner of white and one of blue the triangle runs through every shade there is: the band on a stool, the hem of a
// curtain or the point of a ski had no edge, but faded away like a cloud. Here an edge between two paints that are far from one another is cut in its middle, each half keeps its own paint, and the line
// between them is as sharp as a painter's. Shades of one colour stay as soft as they were: only what differs by APART and more is cut. Glass that is lit in the evening is known by its paint and stays itself.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Crisp
    {
        public const double APART = .26, SHORT = .0004;                   // how far two paints are from one another, as the eye sees them (0 to 1.73); an edge so short is no more than a dot
        // things of the scenes, and animals whose patches have an edge; the coats of all others stay soft
        static readonly HashSet<string> THINGS = new HashSet<string>
        {
            "gmk_cloth", "wsh_front", "wsh_rear", "own_buoy_green", "own_buoy_red", "rs_fks_table", "shp_goods", "rs_pn_basket", "rs_pn_plate", "rs_pn_jug", "own_acc_bel", "own_smb_rim", "or_tel", "own_ld_sheet", "own_ld_towel", "own_ld_shirt", "own_ld_dress",
            "rs_mlk_saucer", "rs_vz_stool", "rs_ku_bowl", "rs_fks_hat", "rs_bee_frame", "rs_pm_pram", "bk_frame", "bl_balloon", "own_crt_wheel", "own_crt_body", "rs_ski_blue", "rs_ski_red", "own_cml_rug", "own_cml_packs", "own_cml_jars", "lgk_duck", "lv_can", "shp_helm",
            "rs_ri_rider", "own_cml_man", "shp_merchant", "plt_man", "own_dsg_man", "own_clm_lead", "own_clm_mate", "zbr_body", "zbr_head", "zbr_leg", "cow", "clf_body", "umb0", "umb1", "umb2", "umb3", "umb4", "umb5", "umb6",
        };
        public static bool Is(string type) => THINGS.Contains(type);
        public static IEnumerable<string> Things => THINGS;

        static double Far(List<double> srgb, int a, int b) { double x = srgb[a * 3] - srgb[b * 3], y = srgb[a * 3 + 1] - srgb[b * 3 + 1], z = srgb[a * 3 + 2] - srgb[b * 3 + 2]; return Math.Sqrt(x * x + y * y + z * z); }

        // besides: corners that wear a picture (bark, planks, leaves), whose triangles stay whole. Whether anything was cut
        public static bool Cut(List<double> pos, List<double> nor, List<double> col, List<int> tri, params Barks.Coat[] besides)
        {
            int n = pos.Count / 3, whole = tri.Count; var srgb = new List<double>(col.Count); foreach (double c in col) srgb.Add(Evening.ToSrgb(c)); HashSet<int> worn = null; foreach (var coat in besides) if (coat != null) { worn ??= new HashSet<int>(); foreach (int k in coat.At) worn.Add(k); }
            bool Apart(int a, int b)
            {
                if (Far(srgb, a, b) < APART) return false; double x = pos[a * 3] - pos[b * 3], y = pos[a * 3 + 1] - pos[b * 3 + 1], z = pos[a * 3 + 2] - pos[b * 3 + 2]; return x * x + y * y + z * z > SHORT * SHORT;
            }
            var made = new Dictionary<(int, int), int>();
            // the corner in the middle between a and b that has the paint of a
            int Half(int a, int b)
            {
                if (made.TryGetValue((a, b), out int at)) return at; at = pos.Count / 3; double l = 0; var g = new double[3]; for (int i = 0; i < 3; i++) { g[i] = nor[a * 3 + i] + nor[b * 3 + i]; l += g[i] * g[i]; } l = Math.Sqrt(l);
                for (int i = 0; i < 3; i++) { pos.Add((pos[a * 3 + i] + pos[b * 3 + i]) / 2); nor.Add(l > 1e-9 ? g[i] / l : nor[a * 3 + i]); } for (int i = 0; i < 3; i++) col.Add(col[a * 3 + i]); made[(a, b)] = at; return at;
            }
            void Put(int a, int b, int c) { tri.Add(a); tri.Add(b); tri.Add(c); }
            var old = tri.ToArray(); tri.Clear();
            for (int t = 0; t + 2 < whole; t += 3)
            {
                int a = old[t], b = old[t + 1], c = old[t + 2]; if (worn != null && (worn.Contains(a) || worn.Contains(b) || worn.Contains(c))) { Put(a, b, c); continue; }
                bool ab = Apart(a, b), bc = Apart(b, c), ca = Apart(c, a); int cuts = (ab ? 1 : 0) + (bc ? 1 : 0) + (ca ? 1 : 0); if (cuts == 0) { Put(a, b, c); continue; }
                if (cuts == 3)      // three paints: they meet in the middle
                {
                    var g = new double[3]; double l = 0; for (int i = 0; i < 3; i++) { g[i] = nor[a * 3 + i] + nor[b * 3 + i] + nor[c * 3 + i]; l += g[i] * g[i]; } l = Math.Sqrt(l); int Heart(int one) { for (int i = 0; i < 3; i++) { pos.Add((pos[a * 3 + i] + pos[b * 3 + i] + pos[c * 3 + i]) / 3); nor.Add(l > 1e-9 ? g[i] / l : nor[one * 3 + i]); } for (int i = 0; i < 3; i++) col.Add(col[one * 3 + i]); return pos.Count / 3 - 1; }
                    foreach (var (o, p, q) in new[] { (a, b, c), (b, c, a), (c, a, b) }) { int h = Heart(o); Put(o, Half(o, p), h); Put(o, h, Half(o, q)); } continue;
                }
                if (cuts == 1) { var (o, p, q) = ab ? (a, b, c) : bc ? (b, c, a) : (c, a, b); Put(o, Half(o, p), q); Put(Half(p, o), p, q); continue; }
                var (one, two, three) = !bc ? (a, b, c) : !ca ? (b, c, a) : (c, a, b); int near = Half(two, one), far = Half(three, one);      // one paint in this corner, the other in both others
                Put(one, Half(one, two), Half(one, three)); Put(near, two, three); Put(near, three, far);
            }
            return tri.Count > whole;
        }
    }
}
