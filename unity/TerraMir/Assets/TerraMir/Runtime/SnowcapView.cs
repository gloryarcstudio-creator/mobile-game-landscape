// Step U961 (Core/Snowcaps): a building in the snowy lands is drawn with a copy of its model, painted or not, whose roofs know where the snow lies.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        readonly Dictionary<Mesh, Mesh> snowed = new Dictionary<Mesh, Mesh>(); readonly Dictionary<int, bool> snowy = new Dictionary<int, bool>();
        sealed class Whitening { public Hands.Job Job; public Sheet White; } readonly Dictionary<Mesh, Whitening> whitening = new Dictionary<Mesh, Whitening>();

        Mesh Snowed(Building b, Mesh mesh) => mesh != null && SnowOn(b) is Snow on ? Capped(mesh, on.Below, on.House, on.Fire) : mesh;
        static readonly Snow ROOF = new Snow { House = true }, FORT = new Snow { House = true, Fire = LandView.ToWorld(Garrison.FIRE[0], Garrison.FIRE[1], Garrison.FIRE[2]) };
        Snow SnowOn(Building b)
        {
            if (!clads) return null; int c = View.Land.Idx(b.I, b.J); if (!snowy.TryGetValue(c, out bool lies)) snowy[c] = lies = Snowcaps.Lies(View.Land, b.I, b.J); return !lies ? null : b.T == "fort" ? FORT : ROOF;
        }
        // the neighbours' houses are drawn with the garden (HeadlandGarden), decorations by DecorView
        internal Mesh Capped(Mesh mesh, double below = Snowcaps.BELOW, bool house = false, Vector3? fire = null)
        {
            if (!clads || mesh == null || Raw.Contains(mesh)) return mesh; if (snowed.TryGetValue(mesh, out var made)) return made; if (!mesh.isReadable) return snowed[mesh] = mesh;
            // step U1082: the snow is laid beside the game, and the model stands bare for the few frames that takes
            if (!whitening.TryGetValue(mesh, out var w)) { var of = Sheet.Of(mesh); if (Draws.Green(mesh) is Mesh twigs) of.Green = Sheet.Of(twigs); if (Draws.Lawn(mesh) is Mesh lawn) of.Lawn = Sheet.Of(lawn); var it = w = new Whitening(); it.Job = Hands.Begin(mesh.name, () => it.White = Whitened(of, below, house, fire)); whitening[mesh] = w; }
            if (Forge.Beside && !Forge.Lens && !w.Job.Done) return mesh; whitening.Remove(mesh); Hands.Need(w.Job); return snowed[mesh] = w.White == null ? mesh : w.White.Build();
        }
        // the same model with snow on it; null: nothing of it keeps snow. ground: how high it stands, in a model that is not drawn round its own foot
        internal static Sheet Whitened(Sheet mesh, double below, bool house, Vector3? fire = null, float ground = 0)
        {
            var uv = mesh.uv; if (uv.Length != mesh.vertexCount) return null;
            var v = mesh.vertices; var d = mesh.normals; var pos = new float[v.Length * 3]; var nor = new float[v.Length * 3]; for (int k = 0; k < v.Length; k++) { pos[k * 3] = v[k].x; pos[k * 3 + 1] = v[k].y - ground; pos[k * 3 + 2] = v[k].z; nor[k * 3] = d[k].x; nor[k * 3 + 1] = d[k].y; nor[k * 3 + 2] = d[k].z; }
            var col = mesh.colors; var way = new List<Vector4>(); mesh.GetOn(way); bool[] leaf = null; if (way.Count == v.Length && col.Length == v.Length) { leaf = new bool[v.Length]; for (int k = 0; k < v.Length; k++) leaf[k] = way[k].w >= 1 && (!house || way[k].z != Cladding.NONE) && col[k].g > 1.3f * col[k].r && col[k].g > 1.6f * col[k].b; }      // step U965: Leaf has marked them; step U1050: a green tile is none, the leaves of a house wear the picture of one (Core/Leafage)
            var on = Snowcaps.Lie(pos, nor, mesh.triangles, below, leaf); if (on == null) return null; if (fire != null) Snowcaps.Melt(pos, on, new double[] { fire.Value.x, fire.Value.y, fire.Value.z }, .21); var to = new List<Vector4>(v.Length); for (int k = 0; k < v.Length; k++) to.Add(new Vector4(uv[k].x, uv[k].y, on[k], 0));
            var n = new Vector3[d.Length]; for (int k = 0; k < n.Length; k++) n[k] = new Vector3(nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2]); var made = new Sheet { name = mesh.name, vertices = v, normals = n, colors = col, triangles = mesh.triangles }; if (way.Count == v.Length) made.SetOn(way); made.SetSnow(to); made.Green = mesh.Green?.Frosted(); made.Lawn = mesh.Lawn; return made;
        }
        internal void Cap(Mesh of, Sheet white) { Thaw(of); snowed[of] = white == null ? of : white.Build(); }      // step U1082: made beside the game
        // the painted model it was made of goes
        internal void Thaw(Mesh of) { whitening.Remove(of); if (!snowed.TryGetValue(of, out var made)) return; snowed.Remove(of); if (made != null && made != of) { Distant.Forget(made); Destroy(made); } }
    }
}
