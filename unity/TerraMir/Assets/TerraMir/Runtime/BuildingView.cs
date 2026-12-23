// Draws the buildings of a new game (step U6): the hall and the old ruins, with the prototype's own meshes,
// and the harbour from Glory's Terra-Mir file (step U7: quays, fishing huts, boats where they rest at start).
// They are flat shaded like matFlat: every triangle gets its own face normal. A ruin on one of the lands 1..8
// stays hidden until that land opens, as in the prototype (the other ruins are simply under the clouds).
// The fishers' boat of the harbour (harbour7, with its fish crates harbour8) sails the strait (step U20): it is drawn
// from its own geometry and placed every frame where updateBayBoat() puts it, bobbing; the mended boardwalk
// (harbour6, fixBoards) and the crates show in the phases the prototype shows them. The two fishers (harbour4, 5)
// walk up and down the cape's boardwalk (step U21). A ruin that is being restored or stands restored (step U26) is
// no longer drawn here: SiteView draws the restored place where it stood.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class BuildingView : MonoBehaviour
    {
        public LandView View;
        readonly List<(BuildingMesh b, GameObject go, int site)> shown = new List<(BuildingMesh, GameObject, int)>();   // site: its number in Sites.List, -1 for the harbour
        public readonly List<BuildingMesh> Buildings = new List<BuildingMesh>();   // the hall and the ruins, without the harbour
        GameObject boat, crates, boards; float boatScale = 1;
        readonly GameObject[] fishers = new GameObject[2]; readonly float[] fisherScale = { 1, 1 };

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            if (shader == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth not found"); enabled = false; return; }
            var mat = new Material(shader);
            var art = View.GetComponent<HeadlandArt>();
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            var clad = View.Land.ArtRevision >= 455 && art != null && art.Surface != null ? Shader.Find("TerraMir/Cladding") : null;   // step U692
            if (clad != null) mat = new Material(clad) { mainTexture = art.Surface.mainTexture };
            var all = new List<BuildingMesh>();
            foreach (var file in new[] { "buildings448", "harbour" })
            {
                var bytes = Resources.Load<TextAsset>("TerraMir/" + file);
                if (bytes == null) { Debug.LogError("TerraMir: Resources/TerraMir/" + file + ".bytes is missing"); continue; }
                all.AddRange(BuildingMesh.Read(bytes.bytes));
            }
            foreach (var b in all) if (b.I >= 0) Buildings.Add(b);
            int site = 0;
            foreach (var b in all)
            {
                var go = new GameObject("Building " + b.Type);
                go.transform.SetParent(transform, false);
                // the export's names and sizes of the boat (neighborBoat), its crates and the mended boardwalk
                bool boatPart = (b.Type == "harbour7" && b.N == 972) || (b.Type == "harbour8" && b.N == 72);
                int fisher = b.N == 348 ? (b.Type == "harbour4" ? 0 : b.Type == "harbour5" ? 1 : -1) : -1;
                go.AddComponent<MeshFilter>().sharedMesh = boatPart || fisher >= 0 ? LocalMesh(b, gamma) : ToMesh(b, gamma, ROOF);
                if (clad != null) SiteView.Clad(go.GetComponent<MeshFilter>().sharedMesh, gamma);
                if (fisher >= 0) { fishers[fisher] = go; fisherScale[fisher] = Mathf.Sqrt(b.Matrix[0] * b.Matrix[0] + b.Matrix[1] * b.Matrix[1] + b.Matrix[2] * b.Matrix[2]); }
                if (boatPart && b.Type == "harbour7") { boat = go; boatScale = Mathf.Sqrt(b.Matrix[0] * b.Matrix[0] + b.Matrix[1] * b.Matrix[1] + b.Matrix[2] * b.Matrix[2]); }
                if (boatPart && b.Type == "harbour8") crates = go;
                if (b.Type == "harbour6" && b.N == 2124) boards = go;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true;
                string landmark = b.Type == "hall" ? "hall" :
                    b.Ruin && b.I==13 && b.J==8 && b.Type=="mill" ? "ruinMill" :
                    b.Ruin && b.I==14 && b.J==17 && b.Type=="light" ? "ruinLight" : null;
                if (landmark != null && art != null && art.Meshes.TryGetValue(landmark, out Mesh model))
                {
                    var filter = go.GetComponent<MeshFilter>();
                    Destroy(filter.sharedMesh);
                    filter.sharedMesh = model;
                    go.transform.position = LandView.ToWorld(b.Matrix[12], b.Matrix[13], b.Matrix[14]);
                    mr.sharedMaterial = art.Surface;
                }
                shown.Add((b, go, b.I >= 0 ? site++ : -1));
            }
            UpdateVisible();
        }

        // step U696: soft light on what is round (Core/Creases); LandView turns it on for the U455 island
        public static bool Soft;
        internal const double ROOF = .9;               // a longer face of a building is the slope of a roof or a wall: it keeps its own light
        internal static void Soften(Vector3[] v, Vector3[] nr, int n, double angle, double most = double.MaxValue)
        {
            var p = new float[n * 3]; var q = new float[n * 3];
            for (int k = 0; k < n; k++) { p[k * 3] = v[k].x; p[k * 3 + 1] = v[k].y; p[k * 3 + 2] = v[k].z; q[k * 3] = nr[k].x; q[k * 3 + 1] = nr[k].y; q[k * 3 + 2] = nr[k].z; }
            Creases.Soften(p, q, angle, most); for (int k = 0; k < n; k++) nr[k] = new Vector3(q[k * 3], q[k * 3 + 1], q[k * 3 + 2]);
        }

        // step U727: the boxes of a model get round edges (Core/Rounding), the rest its soft light as before; Living: the models read now are animals, whose edges are rounder
        internal static bool Living;
        static readonly List<float> boxP = new List<float>(), boxN = new List<float>(); static readonly List<int> boxT = new List<int>();
        static void RoundEdges(string type, ref Vector3[] v, ref Vector3[] nr, ref Color[] col, ref int[] tri, double angle)
        {
            int n = v.Length - v.Length % 3; var p = new float[n * 3]; for (int k = 0; k < n; k++) { p[k * 3] = v[k].x; p[k * 3 + 1] = v[k].y; p[k * 3 + 2] = v[k].z; }
            double share = !Living || type.StartsWith("rs_") || type.StartsWith("kb_") ? Rounding.MADE : type == "boar_pig" ? Rounding.STRIPED : Rounding.LIVING; double[] o = new double[3], a = new double[3], c = new double[3], d = new double[3];
            var rest = new List<int>(); var boxes = new List<Vector3>(); var light = new List<Vector3>(); var paint = new List<Color>(); var ends = new List<int>();
            for (int k = 0; k < n;)
            {
                if (!Rounding.Box(p, k, o, a, c, d) || Rounding.Least(a, c, d) < Rounding.LEAST) { rest.Add(k); rest.Add(k + 1); rest.Add(k + 2); k += 3; continue; }
                boxP.Clear(); boxN.Clear(); boxT.Clear(); Rounding.Make(o, a, c, d, share, false, boxP, boxN, boxT); int at = boxes.Count; foreach (int q in boxT) ends.Add(at + q);
                for (int q = 0; q < boxP.Count; q += 3) { boxes.Add(new Vector3(boxP[q], boxP[q + 1], boxP[q + 2])); light.Add(new Vector3(boxN[q], boxN[q + 1], boxN[q + 2])); paint.Add(col[k]); }
                k += Rounding.CORNERS;
            }
            if (boxes.Count == 0) { Soften(v, nr, n, angle); return; }
            int r = rest.Count; var V = new Vector3[r + boxes.Count]; var N = new Vector3[V.Length]; var C = new Color[V.Length]; var T = new int[r + ends.Count];
            for (int k = 0; k < r; k++) { V[k] = v[rest[k]]; N[k] = nr[rest[k]]; C[k] = col[rest[k]]; } for (int k = 0; k + 2 < r; k += 3) { T[k] = k; T[k + 1] = k + 2; T[k + 2] = k + 1; }
            if (r > 0) Soften(V, N, r, angle); boxes.CopyTo(V, r); light.CopyTo(N, r); paint.CopyTo(C, r); for (int k = 0; k < ends.Count; k++) T[r + k] = r + ends[k]; v = V; nr = N; col = C; tri = T;
        }

        // world positions baked in, z mirrored, triangle order turned round, one normal per triangle (soft over what is round where Soft is on)
        public static Mesh ToMesh(BuildingMesh b, bool gamma, double most = double.MaxValue)
        {
            int n = b.N;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tri = new int[n - n % 3];
            for (int k = 0; k < n; k++)
            {
                b.World(k, out double x, out double y, out double z);
                v[k] = LandView.ToWorld(x, y, z);
                var c = new Color(b.Col[k * 3], b.Col[k * 3 + 1], b.Col[k * 3 + 2], 1);
                col[k] = gamma ? c.gamma : c;
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                tri[t] = t; tri[t + 1] = t + 2; tri[t + 2] = t + 1;
                Vector3 f = Vector3.Cross(v[t + 2] - v[t], v[t + 1] - v[t]);
                f = f.sqrMagnitude > 0 ? f.normalized : Vector3.up;
                nr[t] = nr[t + 1] = nr[t + 2] = f;
            }
            if (Soft && most == double.MaxValue) RoundEdges(b.Type, ref v, ref nr, ref col, ref tri, b.Type.StartsWith("dec") || b.Type.StartsWith("bare_") ? Creases.ANGLE : Creases.LIVE);
            else if (Soft) Soften(v, nr, n - n % 3, b.Type.StartsWith("dec") || b.Type.StartsWith("bare_") ? Creases.ANGLE : Creases.LIVE, most);
            var m = new Mesh { name = "Building " + b.Type };
            if (v.Length > 65535) m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.normals = nr; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        // the geometry in its own coordinates (the boat moves, a restored place grows): z mirrored, as ToMesh does with world positions
        public static Mesh LocalMesh(BuildingMesh b, bool gamma)
        {
            int n = b.N;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tri = new int[n - n % 3];
            for (int k = 0; k < n; k++)
            {
                v[k] = new Vector3(b.Pos[k * 3], b.Pos[k * 3 + 1], -b.Pos[k * 3 + 2]);
                var c = new Color(b.Col[k * 3], b.Col[k * 3 + 1], b.Col[k * 3 + 2], 1);
                col[k] = gamma ? c.gamma : c;
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                tri[t] = t; tri[t + 1] = t + 2; tri[t + 2] = t + 1;
                Vector3 f = Vector3.Cross(v[t + 2] - v[t], v[t + 1] - v[t]);
                f = f.sqrMagnitude > 0 ? f.normalized : Vector3.up;
                nr[t] = nr[t + 1] = nr[t + 2] = f;
            }
            if (Soft) Soften(v, nr, n - n % 3, Creases.ANGLE, ROOF);
            var m = new Mesh { name = "Boat " + b.Type };
            m.vertices = v; m.normals = nr; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        void UpdateVisible()
        {
            var bay = View.Folk != null ? View.Folk.Bay : null;
            var list = View.Sites != null ? View.Sites.List : null;
            foreach (var (b, go, site) in shown)
            {
                bool on = go == boards && bay != null ? bay.BoardsShown : go == crates && bay != null ? bay.CratesShown : go == boat || BuildingMesh.Shown(View.Land, View.Lands, b);
                if (on && b.Ruin && list != null && site >= 0 && site < list.Count && !list[site].Ruin) on = false;   // restored: SiteView draws it
                if (go.activeSelf != on) go.SetActive(on);
            }
        }

        // updateBayBoat(): the boat at its place, bobbing (y WATER + .04 + sin(2t)·.025) and rolling (sin(1.3t)·.028)
        void PlaceBoat()
        {
            var bay = View.Folk != null ? View.Folk.Bay : null;
            if (boat == null || bay == null) return;
            bay.Pose(out double x, out double z, out double angle);
            float t = Time.time;
            var pos = LandView.ToWorld(x + TerraMath.Wdx(x, z), LandShape.WATER + .04 + Mathf.Sin(t * 2) * .025, z + TerraMath.Wdz(x, z));
            var rot = Quaternion.Euler(0, -(float)(angle * Mathf.Rad2Deg), Mathf.Sin(t * 1.3f) * .028f * Mathf.Rad2Deg);
            for (int k = 0; k < 2; k++)
            {
                var go = k == 0 ? boat : crates; if (go == null) continue;
                go.transform.SetPositionAndRotation(pos, rot);
                go.transform.localScale = Vector3.one * boatScale;
            }
        }

        // updateBayBoat(): the fishers walk along the cape's boardwalk, sway a little, and turn round at its ends
        void PlaceFishers()
        {
            float t = Time.time;
            for (int i = 0; i < 2; i++)
            {
                if (fishers[i] == null) continue;
                Bay.FisherPose(i, t, out double x, out double y, out double z, out double ry, out double rz);
                fishers[i].transform.SetPositionAndRotation(LandView.ToWorld(x, y, z), Quaternion.Euler(0, -(float)(ry * Mathf.Rad2Deg), (float)(rz * Mathf.Rad2Deg)));
                fishers[i].transform.localScale = Vector3.one * fisherScale[i];
            }
        }

        void Update() { UpdateVisible(); PlaceBoat(); PlaceFishers(); }
    }
}
