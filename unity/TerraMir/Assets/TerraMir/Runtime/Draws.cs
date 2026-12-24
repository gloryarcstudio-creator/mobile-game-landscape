// What the views draw goes through here (step U642), so that the notebook of sightings can see it: on the frames it looks
// (Watching), the places of the meshes it wants are handed to Core/Notebook. On all others this is Graphics alone.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using TerraMir.Core;

namespace TerraMir
{
    public static class Draws
    {
        public static Notebook Book { get; private set; }
        public static bool Watching;
        public static SightTouch Touch;                        // step U721: looks for what is under the finger, or goes with it; null on all other frames
        public static FlameView Flames;                       // step U724: draws the flames in place of their meshes, or null
        public static SmokeView Puffs;                       // step U725: the same for smoke, steam, dust, ink and spray (Core/Hazes.cs)
        public static DropletView Drops;                     // step U729: the same for drops of water and glints (Core/Droplets.cs)
        public static RippleView Ripples;                     // step U742: the same for the rings on the water (Core/WaterRings.cs)
        public static Material Rock;                           // step U755: the hewn rocks of the scenes (Core/Outcrops) are of the same stone as the boulders, or null
        static readonly Dictionary<Mesh, bool> hewn = new Dictionary<Mesh, bool>();
        static Material Of(Mesh mesh, Material mat)
        {
            if (Rock == null || mesh == null) return mat; if (!hewn.TryGetValue(mesh, out bool one)) { string n = mesh.name; hewn[mesh] = one = n.StartsWith(FROM[0], System.StringComparison.Ordinal) && Outcrops.Hewn(n.Substring(FROM[0].Length)); } return one ? Rock : mat;
        }
        static readonly string[] FROM = { "Building ", "Site " };   // what BuildingView.ToMesh and SiteView.Flat put before a mesh's name
        static readonly Dictionary<Mesh, List<int>> wanted = new Dictionary<Mesh, List<int>>();

        public static void Tell(Notebook book) { Book = book; Watching = false; Touch = null; wanted.Clear(); hewn.Clear(); }

        // the entries the mesh is drawn for that are not noted yet, or null
        static List<int> Wanted(Mesh mesh)
        {
            var l = Entries(mesh);
            return l != null && Book.Wanted(l) ? l : null;
        }

        static List<int> Entries(Mesh mesh)
        {
            if (Book == null || mesh == null) return null;
            if (!wanted.TryGetValue(mesh, out var l))
            {
                string n = mesh.name;
                foreach (var f in FROM) if (n.StartsWith(f, System.StringComparison.Ordinal)) { l = Book.Of(n.Substring(f.Length)); break; }
                wanted[mesh] = l;
            }
            return l;
        }

        static void Ask(List<int> l, Mesh mesh, in Matrix4x4 m)
        {
            float size2 = m.m00 * m.m00 + m.m10 * m.m10 + m.m20 * m.m20; if (size2 < 1e-4f) return;
            var b = mesh.bounds; double size = b.size.magnitude * Mathf.Sqrt(size2); if (size > Album.HUGE) { Touch.Thing(l, m.m03, m.m13, -m.m23, 0); return; }
            var c = m.MultiplyPoint3x4(b.center); Touch.Thing(l, c.x, c.y, -c.z, size);
        }

        static bool Look(List<int> l, Mesh mesh, in Matrix4x4 m)
        {
            float size2 = m.m00 * m.m00 + m.m10 * m.m10 + m.m20 * m.m20;
            if (Book.Bare != null) { var b = mesh.bounds; var c = m.MultiplyPoint3x4(b.center); Book.Middle(c.x, c.y, -c.z, b.size.magnitude * Mathf.Sqrt(size2)); }   // step U715: where to point the album's camera
            return Book.Look(l, m.m03, m.m13, -m.m23, size2);
        }

        static void Note(Mesh mesh, Matrix4x4[] at, int n)
        {
            var l = Wanted(mesh);
            if (l == null) return;
            for (int k = 0; k < n && k < Notebook.LOOK; k++) if (Look(l, mesh, at[k])) return;
        }

        // step U743: what is drawn in another way still stands at these places for the notebook and the finger
        public static void Seen(Mesh mesh, Matrix4x4[] at, int n)
        {
            if (Watching) Note(mesh, at, n);
            if (Touch != null) { var l = Entries(mesh); if (Touch.Cares(l)) for (int k = 0; k < n; k++) Ask(l, mesh, at[k]); }
        }

        public static void Instanced(Mesh mesh, int part, Material mat, Matrix4x4[] at, int n, MaterialPropertyBlock props, ShadowCastingMode cast, bool receive)
        {
            Seen(mesh, at, n);
            if (Flames != null && Flames.Takes(mesh)) { for (int k = 0; k < n; k++) Flames.Add(mesh, at[k]); return; }
            if (Puffs != null && props == null && Puffs.Takes(mesh, mat)) { for (int k = 0; k < n; k++) Puffs.Add(at[k]); return; }
            if (Drops != null && props == null && Drops.Takes(mesh, mat)) { for (int k = 0; k < n; k++) Drops.Add(at[k]); return; }
            if (Ripples != null && Ripples.Takes(mesh, mat, props)) { for (int k = 0; k < n; k++) Ripples.Add(at[k]); return; }
            Graphics.DrawMeshInstanced(mesh, part, Of(mesh, mat), at, n, props, cast, receive);
        }

        public static void Instanced(Mesh mesh, int part, Material mat, List<Matrix4x4> at, MaterialPropertyBlock props, ShadowCastingMode cast, bool receive)
        {
            var l = Watching ? Wanted(mesh) : null;
            if (l != null) for (int k = 0; k < at.Count && k < Notebook.LOOK; k++) if (Look(l, mesh, at[k])) break;
            if (Touch != null) { l = Entries(mesh); if (Touch.Cares(l)) for (int k = 0; k < at.Count; k++) Ask(l, mesh, at[k]); }
            if (Flames != null && Flames.Takes(mesh)) { for (int k = 0; k < at.Count; k++) Flames.Add(mesh, at[k]); return; }
            if (Puffs != null && props == null && Puffs.Takes(mesh, mat)) { for (int k = 0; k < at.Count; k++) Puffs.Add(at[k]); return; }
            if (Drops != null && props == null && Drops.Takes(mesh, mat)) { for (int k = 0; k < at.Count; k++) Drops.Add(at[k]); return; }
            if (Ripples != null && Ripples.Takes(mesh, mat, props)) { for (int k = 0; k < at.Count; k++) Ripples.Add(at[k]); return; }
            Graphics.DrawMeshInstanced(mesh, part, Of(mesh, mat), at, props, cast, receive);
        }

        public static void One(Mesh mesh, Matrix4x4 at, Material mat, int layer) => One(mesh, at, mat, layer, null, 0, null, ShadowCastingMode.On, true);
        public static void One(Mesh mesh, Matrix4x4 at, Material mat, int layer, Camera cam, int part, MaterialPropertyBlock props, bool cast, bool receive) =>
            One(mesh, at, mat, layer, cam, part, props, cast ? ShadowCastingMode.On : ShadowCastingMode.Off, receive);

        public static void One(Mesh mesh, Matrix4x4 at, Material mat, int layer, Camera cam, int part, MaterialPropertyBlock props, ShadowCastingMode cast, bool receive)
        {
            if (Watching) { var l = Wanted(mesh); if (l != null) Look(l, mesh, at); }
            if (Touch != null) { var l = Entries(mesh); if (Touch.Cares(l)) Ask(l, mesh, at); }
            if (Flames != null && Flames.Takes(mesh)) { Flames.Add(mesh, at); return; }
            if (Puffs != null && props == null && Puffs.Takes(mesh, mat)) { Puffs.Add(at); return; }
            if (Drops != null && props == null && Drops.Takes(mesh, mat)) { Drops.Add(at); return; }
            if (Ripples != null && Ripples.Takes(mesh, mat, props)) { Ripples.Add(at); return; }
            Graphics.DrawMesh(mesh, at, Of(mesh, mat), layer, cam, part, props, cast, receive);
        }
    }
}
