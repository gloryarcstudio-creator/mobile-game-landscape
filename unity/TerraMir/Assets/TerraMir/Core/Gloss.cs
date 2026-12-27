// Step U999: the gloss on black feathers. A rook, a drongo or a toucan painted nearly black was a hole in the picture: neither its back nor its wings could be told apart. In the light from above black
// feathers shine blue, violet or green, each kind in its own way; here that shine is laid over the dark feathers of a model that look up, what is pale on it stays as it is. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Gloss
    {
        const double DARK = .085;                               // paler feathers have no gloss
        static readonly double[] VIOLET = { .044, .047, .086 }, SLATE = { .052, .060, .078 }, TEAL = { .016, .066, .078 }, GREEN = { .030, .062, .050 }, SOOT = { .050, .045, .042 }, BLUE = { .026, .046, .088 };
        static readonly Dictionary<string, double[]> OF = new Dictionary<string, double[]>
        {
            ["gr"] = VIOLET, ["crow"] = VIOLET, ["kry"] = VIOLET, ["mob_crow"] = VIOLET, ["vrk"] = VIOLET, ["pg_rook"] = VIOLET, ["sky_rook"] = VIOLET, ["gal"] = SLATE, ["coot"] = SLATE, ["frb"] = SLATE, ["blackbird"] = SOOT, ["dr"] = SOOT, ["dmn"] = SOOT,
            ["drg"] = TEAL, ["magpie"] = TEAL, ["mgd"] = TEAL, ["loon"] = GREEN, ["cormorant"] = GREEN, ["frg"] = GREEN, ["klo"] = GREEN, ["tcn"] = BLUE, ["oriole"] = BLUE, ["pfn"] = BLUE, ["png"] = BLUE, ["krn"] = BLUE, ["pgz"] = BLUE, ["cpl"] = SLATE, ["sf"] = SLATE
        };
        // by the name of the model: its bird's name before the last part of it; null: no gloss
        public static double[] Of(string type)
        {
            foreach (string own in new[] { "own_", "rs_" }) if (type.StartsWith(own, StringComparison.Ordinal)) type = type.Substring(own.Length); type = type.TrimEnd('^', '.');
            while (true) { if (OF.TryGetValue(type, out var g)) return g; int end = type.LastIndexOf('_'); if (end <= 0) return null; type = type.Substring(0, end); }
        }
        // how much of the gloss a feather of this colour has that looks so far up (1: straight up)
        public static double Share(double r, double g, double b, double up)
        {
            double most = Math.Max(r, Math.Max(g, b)); if (most >= DARK || up <= -.4) return 0; double pale = most / DARK, look = Math.Min(1, (up + .4) / 1.4); return (1 - pale * pale) * look * Math.Sqrt(look);
        }
    }
}
