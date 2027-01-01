// Step U899: what lies spread on the ground: a picnic cloth, ploughed strips, the earth before a burrow, a puddle. Blades of grass came up through all of it. Runtime/Draws tells of each where it is
// drawn, Runtime/LawnView hands the nearest to Shaders/Lawn, and no blade stands inside: the grass lies down when a thing is laid on it and rises again when it is taken away.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Spreads
    {
        public const int MOST = 12;                                 // as many the shader looks at
        public const double DOWN = .35, UP = 1.6;                   // seconds: until the grass has lain down, until it stands again
        public const double INNER = .92, OUTER = 1.12;              // of its size: no grass within the first, whole grass from the second on
        const double SAME = .3;                                     // moved by no more than this since the last frame it is the same thing

        // Long, Wide: half its sides along (Cos, Sin) and across; Part: how far the grass has lain down, 0 to 1
        public struct Place { public double X, Y, Z, Cos, Sin, Long, Wide, Part; public bool Round, Here; }
        readonly List<Place> all = new List<Place>();
        public int Count => all.Count;
        public Place this[int k] => all[k];

        // the models that lie flat on a meadow, and whether they are round
        static readonly Dictionary<string, bool> KINDS = new Dictionary<string, bool>
        {
            ["rs_pn_blanket"] = false, ["rs_thr_canvas"] = false, ["rs_pg_strip"] = false, ["gmk_cloth"] = false, ["sparrow_patch"] = true, ["skr_patch"] = true, ["trt_patch"] = true, ["arm_hole"] = true, ["kb_pit"] = true, ["pgf_puddle"] = true,
            ["rs_kra_puddle"] = true, ["rs_lu_puddle"] = true, ["rhn_pool"] = true, ["tkl_pool"] = true, ["gey_rim"] = true, ["hpy_nest"] = true, ["wtg_burrow"] = true, ["dkb_burrow"] = true, ["ory_burrow"] = true, ["syc_mound"] = true, ["srk_mound"] = true, ["xrs_mound"] = true,
        };
        // step U1174: poppies stood in the fire by the hall. A hearth is no flat thing, it stands on its stones, but nothing grows in it either, nor so near that it leans over it: PAST times as wide as the model
        static readonly HashSet<string> HEARTHS = new HashSet<string> { "rs_dec_fire", "rs_uha_stones", "rs_smb_fire" }; public const double PAST = 1.35;
        public static bool Hearth(string model) => HEARTHS.Contains(model);
        public static bool Is(string model, out bool round) { if (model == "own_hd_pit") { round = true; return true; } return KINDS.TryGetValue(model, out round); }      // step U1259: the hole for a chest, which is no model of the page
        public static IEnumerable<string> Names => KINDS.Keys;
        public static bool Lies(string model) => KINDS.ContainsKey(model) && model != "rs_thr_canvas" && model != "tkl_pool";      // step U1101: it follows the ground (Carpet); the canvas of the threshers stays flat, for the sheaves and the grain lie on it as on a table, and so does the bowl of the warm spring (Core/Hotspring)

        // it lies here in this frame
        public void Tell(double x, double y, double z, double cos, double sin, double half, double wide, bool round)
        {
            if (half < .02 || wide < .02) return; int at = -1; double best = SAME * SAME;
            for (int k = 0; k < all.Count; k++) { var q = all[k]; if (q.Here || q.Round != round) continue; double d = (q.X - x) * (q.X - x) + (q.Z - z) * (q.Z - z); if (d < best) { best = d; at = k; } }
            var p = new Place { X = x, Y = y, Z = z, Cos = cos, Sin = sin, Long = half, Wide = wide, Round = round, Here = true, Part = at >= 0 ? all[at].Part : 0 }; if (at >= 0) all[at] = p; else all.Add(p);
        }

        // once a frame, before what lies in it is told of again
        public void Step(double dt)
        {
            for (int k = all.Count - 1; k >= 0; k--)
            {
                var p = all[k]; p.Part = p.Here ? Math.Min(1, p.Part + dt / DOWN) : p.Part - dt / UP; p.Here = false; if (p.Part <= 0) { all[k] = all[all.Count - 1]; all.RemoveAt(all.Count - 1); } else all[k] = p;
            }
        }

        // how much of its height a blade at x, z keeps, as the shader works it out
        public double Tall(double x, double z)
        {
            double tall = 1; foreach (var p in all)
            {
                double ux = x - p.X, uz = z - p.Z, a = Math.Abs(ux * p.Cos + uz * p.Sin) / p.Long, b = Math.Abs(uz * p.Cos - ux * p.Sin) / p.Wide, far = p.Round ? Math.Sqrt(a * a + b * b) : Math.Max(a, b); tall *= 1 - p.Part * (1 - TerraMath.SStep(INNER, OUTER, far));
            }
            return tall;
        }

        // the nearest ones to a place, at most MOST of them, for the shader: at = its middle and direction, by = its half sides, whether it is round, its Part. Returns how many
        readonly List<(double d, int k)> order = new List<(double, int)>();
        public int Nearest(double x, double z, double far, Action<int, Place> give)
        {
            order.Clear(); for (int k = 0; k < all.Count; k++) { double d = (all[k].X - x) * (all[k].X - x) + (all[k].Z - z) * (all[k].Z - z); if (d < far * far) order.Add((d, k)); }
            if (order.Count > MOST) order.Sort((a, b) => a.d.CompareTo(b.d)); int n = Math.Min(MOST, order.Count); for (int k = 0; k < n; k++) give(k, all[order[k].k]); return n;
        }
    }
}
