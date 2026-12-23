// Draws the decorations (step U42) as refreshObjects places them: each one's whole look from decormesh.bytes (exported from
// the prototype's DECOR_MESH; the parts that move there stand still here for now) on its cell at the ground's height,
// turned by decRot; a fence is a post with a rail to each neighbouring fence. Flat shaded like matFlat, GPU instanced.
// The kinds whose moving parts their own views draw (steps U51-U59) stand without those parts, as refreshObjects places
// them (bare_<t>, step U60); the one being moved floats whole.
// While one is being moved (step U43) it leaves its cell and floats over the cell under the finger (ghostDecor) above a
// green or red ring (ghostTile). A rocking chair (step U49) is drawn every frame, rocking as updateRockers turns it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class DecorView : MonoBehaviour
    {
        public LandView View;

        sealed class Kind { public Mesh Mesh, Whole; public readonly List<Matrix4x4> Mats = new List<Matrix4x4>(); }   // placed (bare where there is one), whole
        readonly Dictionary<int, Kind> kinds = new Dictionary<int, Kind>();   // by obj type, and -1 for the fence's rail
        readonly Matrix4x4[] batch = new Matrix4x4[1023];
        Material mat, ringMat;
        const int SLIDE = 28;                         // its red slope is no roof
        const double FINE = .5;                       // how much smaller their boards and stones are than a building's
        Mesh ring;
        int objSeen = -1, groundSeen = -1;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            var bytes = Resources.Load<TextAsset>("TerraMir/decormesh");
            if (shader == null || bytes == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth or Resources/TerraMir/decormesh.bytes is missing"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true };
            var blob = Shader.Find("TerraMir/Blob");
            if (blob != null) { ringMat = new Material(blob); ring = Ring(.3f, .47f, 24); }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            var bare = new Dictionary<int, Mesh>();
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type.StartsWith("bare_")) { if (int.TryParse(b.Type.Substring(5), out int u)) bare[u] = BuildingView.ToMesh(b, gamma); continue; }
                int t = b.Type == "dec_rail" ? -1 : int.TryParse(b.Type.Substring(4), out int v) ? v : 0;
                if (t != 0) { var m = BuildingView.ToMesh(b, gamma); kinds[t] = new Kind { Mesh = m, Whole = m }; }
            }
            foreach (var kv in bare) if (kinds.TryGetValue(kv.Key, out var k)) k.Mesh = kv.Value;
            var art = View.GetComponent<HeadlandArt>(); var clad = View.Land.ArtRevision >= 455 && art != null && art.Surface != null ? Shader.Find("TerraMir/Cladding") : null;   // step U695: boards, thatch and stone on them too
            if (clad == null) return;
            mat = new Material(clad) { mainTexture = art.Surface.mainTexture, enableInstancing = true };
            foreach (var kv in kinds) { var k = kv.Value; bool roof = kv.Key != SLIDE; SiteView.Clad(k.Mesh, gamma, FINE, roof); if (k.Whole != k.Mesh) SiteView.Clad(k.Whole, gamma, FINE, roof); }
        }

        static Matrix4x4 At(double x, double y, double z, double rot, Vector3 scale) =>
            Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.Euler(0, -(float)(rot * Mathf.Rad2Deg), 0), scale);

        void Place()
        {
            foreach (var k in kinds.Values) k.Mats.Clear();
            var land = View.Land; var decor = View.Decor;
            kinds.TryGetValue(-1, out var rail);
            for (int c = 0; c < land.N; c++)
            {
                int t = land.Obj[c];
                if (t < 10 || t == Folk.T_ROCKER || c == decor.Lifted || !kinds.TryGetValue(t, out var k)) continue;
                decor.Pose(c, out double x, out double y, out double z, out double rot);
                if (t == 14)
                {
                    k.Mats.Add(At(x, y, z, 0, Vector3.one));
                    if (rail != null) foreach (var r in decor.Rails(c)) rail.Mats.Add(At(x, y, z, r[0], new Vector3((float)r[1], 1, 1)));
                }
                else k.Mats.Add(At(x, y, z, rot, Vector3.one));
            }
        }

        void LateUpdate()
        {
            if (View.Land.ObjVersion != objSeen || View.GroundVersion != groundSeen)
            { objSeen = View.Land.ObjVersion; groundSeen = View.GroundVersion; Place(); }
            foreach (var k in kinds.Values)
                for (int a = 0; a < k.Mats.Count; a += batch.Length)
                {
                    int m = Mathf.Min(batch.Length, k.Mats.Count - a);
                    k.Mats.CopyTo(a, batch, 0, m);
                    Draws.Instanced(k.Mesh, 0, mat, batch, m, null, ShadowCastingMode.On, true);
                }
            Rockers();
            Ghost();
        }

        // updateRockers' matrices: on its cell, raised .6 (1 - cos a) and tipped by a about its own x (rotation order YXZ)
        void Rockers()
        {
            if (!kinds.TryGetValue(Folk.T_ROCKER, out var k)) return;
            var folk = View.Folk; int m = 0;
            foreach (int c in folk.RockCells())
            {
                if (m >= batch.Length) break;
                View.Decor.Pose(c, out double x, out double y, out double z, out double rot);
                double a = folk.RockA.TryGetValue(c, out double v) ? v : 0;
                var q = Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);
                batch[m++] = Matrix4x4.TRS(LandView.ToWorld(x, y + .6 * (1 - System.Math.Cos(a)), z), q, Vector3.one);
            }
            if (m > 0) Draws.Instanced(k.Mesh, 0, mat, batch, m, null, ShadowCastingMode.On, true);
        }

        // dragShow: the decoration over the cell under the finger, .32 above the ground (or the water), and the ring
        void Ghost()
        {
            var decor = View.Decor; var land = View.Land;
            int c = decor.Over;
            if (decor.Lifted < 0 || c < 0 || !kinds.TryGetValue(decor.LiftedT, out var k)) return;
            decor.Pose(c, out double x, out _, out double z, out _);
            double y = System.Math.Max(land.CurY[c], LandShape.WATER);
            Draws.One(k.Whole, At(x, y + .32, z, decor.HoverRot(c), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (ring == null) return;
            var col = Lin(decor.OverWhy.Length > 0 ? 0xff7d63 : 0x8be28a); col.a = .9f;
            ringMat.SetVector(ColorId, col);
            Draws.One(ring, At(x, y + .06, z, 0, Vector3.one), ringMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // THREE.RingGeometry(inner, outer, segments).rotateX(-PI/2): a flat ring facing up
        internal static Mesh Ring(float a, float b, int n)
        {
            var v = new Vector3[2 * (n + 1)]; var t = new int[6 * n];
            for (int q = 0; q <= n; q++)
            {
                float ang = q * 2 * Mathf.PI / n, cs = Mathf.Cos(ang), sn = Mathf.Sin(ang);
                v[2 * q] = new Vector3(a * cs, 0, a * sn); v[2 * q + 1] = new Vector3(b * cs, 0, b * sn);
            }
            for (int q = 0; q < n; q++)
            {
                int o = 2 * q;
                t[6 * q] = o; t[6 * q + 1] = o + 2; t[6 * q + 2] = o + 1;
                t[6 * q + 3] = o + 1; t[6 * q + 4] = o + 2; t[6 * q + 5] = o + 3;
            }
            var m = new Mesh { vertices = v, triangles = t };
            m.RecalculateBounds();
            return m;
        }

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;
    }
}
