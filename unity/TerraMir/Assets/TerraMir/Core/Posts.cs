// Step U1091: the posts of a building that one looks through: the striped poles at the corners of the festival grounds, the ones under an awning. They stand at the very edge of its cells, and the camera
// of a walk (ViewLine.Open), which only knew how high a cell is taken up, stopped a hand's breadth before one: a red and white bar from the top of the picture to the bottom. Here they are found in the model.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Posts
    {
        public const double THIN = .085, TALL = .62;                         // half as wide at most; so tall at least, all its rings and stripes together
        const double BESIDE = .045, GAP = .10;                               // parts whose middles are no farther apart stand over one another; so much may be left open between them
        static readonly Dictionary<string, List<double[]>> known = new Dictionary<string, List<double[]>>();
        public static List<double[]> Of(string type) { lock (known) return known.TryGetValue(type, out var l) ? l : null; }
        public static void Note(string type, IReadOnlyList<float> p, IReadOnlyList<float> c) { var all = Of(Sculpt.Split(p, c)); lock (known) if (!known.TryGetValue(type, out var had) || had.Count < all.Count) known[type] = all; }      // a building and its ruin have one name

        // each: x, z, how wide, from what height up to what height, in the model's own coordinates
        public static List<double[]> Of(List<Sculpt.Part> parts)
        {
            var thin = parts.FindAll(q => q.Half(0) <= THIN && q.Half(2) <= THIN && q.Half(1) > .008); thin.Sort((a, b) => a.Lo[1].CompareTo(b.Lo[1])); var all = new List<double[]>();
            foreach (var q in thin)
            {
                double r = Math.Max(q.Half(0), q.Half(2)); var on = all.Find(t => TerraMath.JsHypot(t[0] - q.Mid(0), t[1] - q.Mid(2)) < BESIDE && q.Lo[1] < t[4] + GAP);
                if (on == null) all.Add(new[] { q.Mid(0), q.Mid(2), r, q.Lo[1], q.Hi[1] }); else { on[2] = Math.Max(on[2], r); on[4] = Math.Max(on[4], q.Hi[1]); }
            }
            all.RemoveAll(t => t[4] - t[3] < TALL); return all;
        }
    }
}
