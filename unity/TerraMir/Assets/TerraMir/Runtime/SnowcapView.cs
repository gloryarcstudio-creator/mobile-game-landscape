// Step U961 (Core/Snowcaps): a building in the snowy lands is drawn with a copy of its model, painted or not, whose roofs know where the snow lies.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        readonly Dictionary<Mesh, Mesh> snowed = new Dictionary<Mesh, Mesh>(); readonly Dictionary<int, bool> snowy = new Dictionary<int, bool>();

        Mesh Snowed(Building b, Mesh mesh)
        {
            if (mesh == null) return mesh; int c = View.Land.Idx(b.I, b.J); if (!snowy.TryGetValue(c, out bool lies)) snowy[c] = lies = Snowcaps.Lies(View.Land, b.I, b.J); return lies ? Capped(mesh, house: true, fire: b.T == "fort" ? LandView.ToWorld(Garrison.FIRE[0], Garrison.FIRE[1], Garrison.FIRE[2]) : (Vector3?)null) : mesh;
        }
        // the neighbours' houses are drawn with the garden (HeadlandGarden), decorations by DecorView
        internal Mesh Capped(Mesh mesh, double below = Snowcaps.BELOW, bool house = false, Vector3? fire = null)
        {
            if (!clads) return mesh; if (snowed.TryGetValue(mesh, out var made)) return made; return snowed[mesh] = Whitened(mesh, below, house, fire);
        }
        // the copy itself, or the mesh where nothing of it keeps snow; ground: how high it stands, in a mesh that is not drawn round its own foot
        internal static Mesh Whitened(Mesh mesh, double below, bool house, Vector3? fire = null, float ground = 0)
        {
            var uv = mesh.uv; if (!mesh.isReadable || uv.Length != mesh.vertexCount) return mesh;
            var v = mesh.vertices; var d = mesh.normals; var pos = new float[v.Length * 3]; var nor = new float[v.Length * 3]; for (int k = 0; k < v.Length; k++) { pos[k * 3] = v[k].x; pos[k * 3 + 1] = v[k].y - ground; pos[k * 3 + 2] = v[k].z; nor[k * 3] = d[k].x; nor[k * 3 + 1] = d[k].y; nor[k * 3 + 2] = d[k].z; }
            var col = mesh.colors; var way = new List<Vector4>(); mesh.GetUVs(1, way); bool[] leaf = null; if (way.Count == v.Length && col.Length == v.Length) { leaf = new bool[v.Length]; for (int k = 0; k < v.Length; k++) leaf[k] = way[k].w >= 1 && (!house || way[k].z != Cladding.NONE) && col[k].g > 1.3f * col[k].r && col[k].g > 1.6f * col[k].b; }      // step U965: Leaf has marked them; step U1050: a green tile is none, the leaves of a house wear the picture of one (Core/Leafage)
            var on = Snowcaps.Lie(pos, nor, mesh.triangles, below, leaf); if (on == null) return mesh; if (fire != null) Snowcaps.Melt(pos, on, new double[] { fire.Value.x, fire.Value.y, fire.Value.z }, .21); var to = new List<Vector4>(v.Length); for (int k = 0; k < v.Length; k++) to.Add(new Vector4(uv[k].x, uv[k].y, on[k], 0));
            var made = Copy(mesh, mesh.colors); made.SetUVs(0, to); for (int k = 0; k < d.Length; k++) d[k] = new Vector3(nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2]); made.normals = d; return made;
        }
        // the painted model it was made of goes
        internal void Thaw(Mesh of) { if (!snowed.TryGetValue(of, out var made)) return; snowed.Remove(of); if (made != null && made != of) { Distant.Forget(made); Destroy(made); } }
    }
}
