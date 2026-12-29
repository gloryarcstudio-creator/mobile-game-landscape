// Step U1117: the page's own scenes cast no shadow, for the sake of its speed: an elephant, a pack of hyenas, a baobab stood on the grass like pieces of paper laid on a picture, while the cows and the houses next
// to them had their shadows. Here everything of them that is solid and large enough to be seen has one (Runtime/Shade).
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Shades
    {
        public const double LEAST = .055;         // half as large as the smallest thing that casts one, in metres
        public const double POINTS = 14;          // and so large it is in the picture, in points
        public const double UNDER = .10;          // what is deeper under the water than this has none

        // what lies on the ground or is a hole in it, is made of water, dust, smoke or light, or hangs in the water
        static readonly string[] ENDS = { "_hole", "_burrow", "_puddle", "_pool", "_ripple", "_sand", "_dust", "_puff", "_drop", "_dirt", "_track", "_trail", "_strip", "_steam", "_bubble", "_ink", "_speck", "_cloud", "_shine", "_glow", "_foam", "_tongue", "_crumb", "_flake", "_carpet", "_hollow", "_scar", "_eye", "_pupil", "_mouth", "_gape", "_throat" };
        static readonly HashSet<string> NONE = new HashSet<string> { "surf_foam", "disc", "string", "rope", "glass", "trt_patch", "skr_patch", "sparrow_patch", "boar_patch", "hl_stone", "lapline", "skline", "kkr_bit", "vx_bit", "nsh_bit", "rgt_stripe", "krt_stripe" };
        public static bool Casts(string type)
        {
            if (string.IsNullOrEmpty(type) || NONE.Contains(type) || Spreads.Lies(type)) return false; foreach (string e in ENDS) if (type.EndsWith(e, System.StringComparison.Ordinal)) return false; return true;
        }
    }
}
