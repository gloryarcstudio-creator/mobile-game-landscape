// Step U914 (Core/Worksite): draws a building that is being built from ArtRevision 455: as much of its own model as is laid, in its own colours, and round it what the builders have put up. Both are
// made anew when the next course is laid, which in a house of half an hour is once in a minute.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        sealed class Under { public Mesh From; public Worksite Of; public int Key = -1; public Mesh Body, Gear, Bare; public int Ground, Stood; public bool Seen; }
        readonly Dictionary<Building, Under> under = new Dictionary<Building, Under>(); readonly Dictionary<Mesh, (Worksite Site, int[] Corner)> works = new Dictionary<Mesh, (Worksite, int[])>(); readonly List<Building> over = new List<Building>();

        (Worksite Site, int[] Corner) WorkOf(Mesh m, string type) { if (works.TryGetValue(m, out var w)) return w; if (!m.isReadable) return works[m] = (null, null); var soup = Soup(Sheet.Of(m), out _, out var corner); return works[m] = (new Worksite(soup, type), corner); }
        static bool Larger(Building b) => b.Lvl > 1 && !b.NewTier;

        // the plot trodden bare, on the ground as it is now
        Material earth; void Plot(Building b, Under u)
        {
            if (Larger(b) || Construction.Stilt(b)) return; if (u.Bare == null || u.Ground != View.GroundVersion)
            {
                if (earth == null) { var s = Shader.Find("TerraMir/Trodden"); if (s == null) return; earth = new Material(s); earth.SetTexture("_Seabed", Resources.Load<Texture2D>("TerraMir/Textures/LivingSand")); }
                u.Ground = View.GroundVersion; var land = View.Land; double x = b.I + 1, z = b.J + 1; int me = land.Bld[land.Idx(b.I, b.J)]; var pos = new List<double>(); var there = new List<double>(); var tri = new List<int>();
                Trodden.Plot(land, c => land.Bld[c] == me, x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), u.Of.X0 + .1, u.Of.X1 - .1, u.Of.Z0 + .1, u.Of.Z1 - .1, pos, there, tri); bool snow = Flora.TreeZone(land.Idx(b.I, b.J), land.W, land.ArtRevision) == "snow"; var v = new Vector3[there.Count]; var col = new Color[v.Length];
                for (int k = 0; k < v.Length; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); col[k] = new Color(snow ? 1 : 0, 0, 0, (float)there[k]); }
                if (u.Bare == null) u.Bare = new Mesh { name = "Trodden plot" }; u.Bare.Clear(); u.Bare.vertices = v; u.Bare.colors = col; u.Bare.triangles = tri.ToArray(); u.Bare.RecalculateNormals(); u.Bare.RecalculateBounds();
            }
            Draws.One(u.Bare, Matrix4x4.identity, earth, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // step U915: the same for those who build there (Core/Builders)
        public bool Plan(Building b, out Builders.Place p)
        {
            p = default; if (!clads || b.Done || b.Ruin || !(NameOf(b) is string called) || !Ready(called, out var mesh)) return false; var w = WorkOf(mesh, b.T).Site; if (w == null) return false; var at = Stand(b, out var way);
            var m = Matrix4x4.TRS(at, way * Quaternion.AngleAxis(-(float)w.Turned * Mathf.Rad2Deg, Vector3.up), Vector3.one); var x = m.MultiplyVector(Vector3.right); p = new Builders.Place { Of = w, Now = w.At(b.Prog, Larger(b)), X = at.x, Y = at.y, Z = -at.z, Cos = x.x, Sin = -x.z }; return true;
        }
        // where a building stands and how it is turned; a house on stilts stands on the water at least
        Vector3 Stand(Building b, out Quaternion way)
        {
            var land = View.Land; var at = Corner(b.I, b.J, land.Heights[land.Idx(b.I, b.J)]); bool stilts = Construction.Stilt(b); if (stilts) at.y = Mathf.Max(at.y, (float)LandShape.WATER); way = stilts ? Quaternion.Euler(0, -(float)((double.IsNaN(b.Rot) ? 0 : b.Rot) * Mathf.Rad2Deg), 0) : Turn(b.T, b.I, b.J, b.Rot); return at;
        }

        // false: it is drawn as on the page
        bool Raise(Building b, Mesh mesh, Matrix4x4 at)
        {
            if (!clads) return false; var w = WorkOf(mesh, b.T); if (w.Site == null) return false; var stage = w.Site.At(b.Prog, Larger(b));
            var look = mesh; if (stage.Old && !Model(MeshName(b.T, b.I, b.J, b.Lvl - 1, b.Style, b.Look), out look)) look = mesh; var coat = Coat(b, look); if (!under.TryGetValue(b, out var u)) under[b] = u = new Under(); u.Seen = true;
            if (u.Of != w.Site || u.From != coat || u.Key != stage.Key || stage.Decks > 0 && u.Stood != View.GroundVersion)
            {
                Clear(u); u.Of = w.Site; u.From = coat; u.Key = stage.Key; u.Stood = View.GroundVersion; var within = new List<V3>(); if (!stage.Old && !stage.Whole && stage.Course > 0) { var laid = new List<Worksite.Corner>(); w.Site.Laid(stage.Course, laid, within); if (laid.Count > 0) { u.Body = Part(coat, laid, w.Corner); if (Draws.Green(coat) is Mesh twigs) Draws.Wear(u.Body, Sheet.Of(twigs).Below((float)(stage.Course * Worksite.COURSE))); } }
                var gear = w.Site.Make(stage, (x, z) => { var p = at.MultiplyPoint3x4(LandView.ToWorld(x, 0, z)); return View.Land.Below(p.x, -p.z) - p.y; }); for (int k = 0; k < within.Count; k += 3) gear.Col.Add(Worksite.Inside); gear.Pos.AddRange(within); if (gear.Col.Count > 0) { u.Gear = TriMesh(gear.Pos, gear.Col, "Worksite gear", gamma); u.Gear.name = "Worksite gear"; }
            }
            var skin = painted.Contains(look) ? art.Surface : mat; if (stage.Old || stage.Whole) Draws.One(stage.Old ? Snowed(b, coat) : coat, at, skin, 0, null, 0, null, ShadowCastingMode.On, true); else if (u.Body != null) Draws.One(u.Body, at, skin, 0, null, 0, null, ShadowCastingMode.On, true);
            Plot(b, u); if (u.Gear != null) Draws.One(u.Gear, at, mat, 0, null, 0, null, ShadowCastingMode.On, true); return true;
        }

        // those that are finished or given up
        void Tidy()
        {
            if (under.Count == 0) { if (works.Count > 0) works.Clear(); return; } over.Clear(); foreach (var kv in under) if (kv.Value.Seen) kv.Value.Seen = false; else over.Add(kv.Key); foreach (var b in over) { var u = under[b]; Clear(u); if (u.Bare != null) Destroy(u.Bare); under.Remove(b); }
        }
        static void Clear(Under u) { foreach (var m in new[] { u.Body, u.Gear }) if (m != null) { Distant.Forget(m); Destroy(m); } u.Body = u.Gear = null; }

        // the laid part of a model with all that its corners carry; laid: three corners a triangle, turned as in the page's space
        static Mesh Part(Mesh m, List<Worksite.Corner> laid, int[] corner)
        {
            var v = m.vertices; var nr = m.normals; var c = m.colors; var uv = m.uv; var on = new List<Vector4>(); m.GetUVs(1, on); int n = laid.Count; bool has = on.Count == v.Length, tile = uv.Length == v.Length; var v2 = new Vector3[n]; var n2 = new Vector3[n]; var c2 = new Color[n]; var u2 = new Vector2[n]; var o2 = new List<Vector4>(n); var tri = new int[n];
            for (int k = 0; k < n; k++)
            {
                int a = corner[laid[k].A], b = corner[laid[k].B]; float t = laid[k].T; v2[k] = Vector3.Lerp(v[a], v[b], t); n2[k] = Vector3.Lerp(nr[a], nr[b], t).normalized; c2[k] = Color.Lerp(c[a], c[b], t); if (tile) u2[k] = Vector2.Lerp(uv[a], uv[b], t); if (has) o2.Add(Vector4.Lerp(on[a], on[b], t)); tri[k] = k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1;
            }
            var made = new Mesh { name = "Worksite" }; if (n > 65535) made.indexFormat = IndexFormat.UInt32; made.vertices = v2; made.normals = n2; made.colors = c2; if (tile) made.uv = u2; if (has) made.SetUVs(1, o2); made.triangles = tri; made.RecalculateBounds(); return made;
        }
    }
}
