// The rings that spread on the water (step U742). The page draws each as a flat white hoop or a thin tube that grows and then is gone at once. From ArtRevision 455 the places of these
// meshes are handed over (Runtime/RippleView) and small waves run there instead. A scene only says where its rings are in this frame, so Pond follows each from frame to frame: a ring
// that the scene no longer has runs on at its own speed and dies away. A new mesh of this kind goes in the list.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class WaterRings
    {
        public const double LAST = 1.1, RISE = .1;             // how long a left ring still runs, and how long a new one takes to be seen (s)
        public const int MOST = 128;
        static readonly HashSet<string> MESHES = new HashSet<string> { "ring", "tch_ring", "vsm_ring", "bittern_ring", "rs_dk_ring", "cpl_ripple", "vrt_ring", "mol_ring", "tun_ring", "brv_ring", "slf_ring", "fzl_ring", "hmr_ring", "rfh_ring", "pgz_ring", "grn_ring", "srg_ring", "drk_ring", "olp_ring" };
        public static IEnumerable<string> Named => MESHES;

        public static bool Is(string mesh) => mesh != null && MESHES.Contains(mesh.Substring(mesh.LastIndexOf(' ') + 1));

        public sealed class Ring
        {
            public int Kind; public double X, Y, Z, R, Speed, Age, Gone, Opacity, Red, Green, Blue; internal double Was; internal bool Told;
            public bool Left => Gone > 0;
            public double Alpha => Opacity * Math.Min(1, Age / RISE) * Math.Pow(1 - Math.Min(1, Gone / LAST), 1.6);
        }

        public sealed class Pond
        {
            public readonly List<Ring> Rings = new List<Ring>();

            // a ring that a scene has in this frame: its middle, the radius of its crest, its opacity and its linear colour
            public void Tell(int kind, double x, double y, double z, double r, double opacity, double red, double green, double blue)
            {
                if (r < .004 || opacity <= .01) return; Ring best = null; double least = 1e9;
                foreach (var o in Rings)
                {
                    if (o.Told || o.Left || o.Kind != kind || r < o.R * .75 - .01 || r > o.R * 1.5 + .12) continue; double far = Math.Sqrt((o.X - x) * (o.X - x) + (o.Z - z) * (o.Z - z)); if (far > .08 + o.R * .5) continue;
                    double cost = far + Math.Abs(r - o.R); if (cost < least) { least = cost; best = o; }
                }
                if (best == null) { if (Rings.Count >= MOST) return; Rings.Add(best = new Ring { Kind = kind, Was = r }); }
                best.Told = true; best.X = x; best.Y = y; best.Z = z; best.R = r; best.Opacity = opacity; best.Red = red; best.Green = green; best.Blue = blue;
            }

            // after all scenes have told theirs
            public void Step(double dt)
            {
                for (int k = Rings.Count - 1; k >= 0; k--)
                {
                    var o = Rings[k]; o.Age += dt;
                    if (o.Told) { if (dt > 1e-5) { double v = Math.Max(0, Math.Min(2, (o.R - o.Was) / dt)); o.Speed = o.Age <= dt * 2 ? v : o.Speed + (v - o.Speed) * .3; } o.Was = o.R; o.Told = false; continue; }
                    o.Gone += dt; if (o.Gone >= LAST) { Rings.RemoveAt(k); continue; } o.R += o.Speed * dt * (1 - .5 * o.Gone / LAST);
                }
            }
        }
    }
}
