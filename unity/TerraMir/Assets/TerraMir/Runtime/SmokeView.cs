// Draws the smoke (step U65) with Core/Smoke, from ovenmesh.bytes' puff: pale see-through balls (smokeMesh: 0xf4f3ee at
// .6, no depth writes), each grown and faded by its age. It lets the puffs rise and drift on each frame, and runs the
// bath houses' chimneys (step U66) and the houses' and the bakery's (step U71) first. From step U723 (ArtRevision 455) smoke and steam are soft
// puffs (Shaders/Puff) that thin away; the smoking hill, the warm spring and the geyser hand theirs in through Soft.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class SmokeView : MonoBehaviour
    {
        public LandView View;

        Mesh puff;
        Material mat;
        readonly Matrix4x4[] puffM = new Matrix4x4[Smoke.SMOKE_N];

        // the soft puffs of one frame, from all views; drawn at the end of the frame
        const int MOST = 240; Mesh quad; Material soft; int softN; readonly Matrix4x4[] softM = new Matrix4x4[MOST]; readonly Vector4[] softC = new Vector4[MOST]; MaterialPropertyBlock softProps;
        public bool Softens => soft != null;

        // a puff at x, y, z, r its radius, part of its life behind it, in a linear colour, so thick; own: any number that stays its own
        public void Soft(double x, double y, double z, double r, double part, Color c, float thick, int own)
        {
            float a = (float)Smoke.Thin(part) * thick; var cam = Camera.main; if (soft == null || softN >= MOST || a < .01f || cam == null) return; float s = (float)r * 2.7f; var turn = cam.transform.rotation;
            softM[softN] = Matrix4x4.TRS(LandView.ToWorld(x, y, z) - turn * Vector3.forward * (float)r * .5f, turn, new Vector3(s, s, 1 + own % 23)); softC[softN++] = new Vector4(c.r, c.g, c.b, a);
        }

        // a mesh of Core/Hazes.cs comes here from Draws in place of being drawn (step U725): its look, then each of its places
        sealed class Look { public float Thick, Most; public bool Tinted; public Color Own; public Vector3 Half, Mid; public Hazes.Billow[] Cloud; }
        readonly System.Collections.Generic.Dictionary<Mesh, Look> looks = new System.Collections.Generic.Dictionary<Mesh, Look>(); Look look; Color lookC; int heaps; static readonly int ColorId = Shader.PropertyToID("_Color");
        internal void Sweep() => Draws.Sweep(looks);

        // step U938: a mesh that is not shaped yet is asked for and drawn a moment later, as everywhere else (look is null till then); shaping it on the spot was a hitch when the first shower came by, and with the first smoke, flame and spray
        public bool Takes(Mesh mesh, Material mat)
        {
            if (mesh == null || soft == null) return false;
            if (!looks.TryGetValue(mesh, out look))
            {
                float thick = (float)Hazes.Of(mesh.name); if (thick > 0 && !Forge.Up(mesh)) return true; look = new Look { Thick = thick, Own = Color.white, Half = mesh.bounds.extents, Mid = mesh.bounds.center }; if (Hazes.CLOUDS.TryGetValue(mesh.name.Substring(mesh.name.LastIndexOf(' ') + 1), out int puffs)) look.Cloud = Hazes.Billows(puffs);
                if (look.Thick > 0) { var c = mesh.colors; if (c.Length > 0) { float r = 0, g = 0, b = 0; foreach (var q in c) { r += q.r; g += q.g; b += q.b; } look.Own = new Color(r / c.Length, g / c.Length, b / c.Length); } look.Tinted = mat != null && mat.HasProperty(ColorId); } looks[mesh] = look;
            }
            if (look.Thick <= 0) return false; lookC = look.Own; lookC.a = look.Thick;
            if (look.Tinted) { var v = mat.GetVector(ColorId); look.Most = Mathf.Max(look.Most, v.w); lookC = new Color(v.x * lookC.r, v.y * lookC.g, v.z * lookC.b, look.Most > 0 ? look.Thick * v.w / look.Most : 0); }   // a spout that fades keeps fading
            return true;
        }

        public void Add(in Matrix4x4 m)
        {
            var cam = Camera.main; if (look == null || cam == null || softN >= MOST) return; var turn = cam.transform.rotation; if (look.Cloud != null) { Heap(m, turn); return; } Vector3 on = turn * Vector3.forward; float w = Reach(m, turn * Vector3.right), h = Reach(m, turn * Vector3.up), r = Mathf.Min(w, h); if (r < .004f) return;
            var at = m.MultiplyPoint3x4(look.Mid); int own = (int)(Mathf.Abs(at.x * 5.3f + at.z * 2.9f) % 3) * 7 + softN % 7; softM[softN] = Matrix4x4.TRS(at - on * r * .5f, turn, new Vector3(w * 2.7f, h * 2.7f, 1 + own)); softC[softN++] = new Vector4(lookC.r, lookC.g, lookC.b, lookC.a);
        }

        // a cloud: its puffs one by one
        void Heap(in Matrix4x4 m, Quaternion turn)
        {
            float size = Reach(m, turn * Vector3.right), high = Reach(m, turn * Vector3.up); if (size < .02f) return;
            heaps++; for (int k = look.Cloud.Length - 1; k >= 0 && softN < MOST; k--)   // from below, as the camera looks down
            {
                var b = look.Cloud[k]; var at = m.MultiplyPoint3x4(look.Mid + Vector3.Scale(look.Half, new Vector3((float)b.X, (float)b.Y, (float)b.Z))); float r = (float)b.R * Mathf.Sqrt(size * high) * 2.7f, t = (float)b.Tone;
                softM[softN] = Matrix4x4.TRS(at, turn, new Vector3(r, r * .92f, 1 + (k * 5 + heaps * 3) % 23)); softC[softN++] = new Vector4(lookC.r * t, lookC.g * t, lookC.b * t, lookC.a);
            }
        }

        // how far a ball stretched by m reaches along a direction
        float Reach(in Matrix4x4 m, Vector3 to) => Reach(m, to, look.Half);
        internal static float Reach(in Matrix4x4 m, Vector3 to, Vector3 half)
        {
            float x = Vector3.Dot(m.GetColumn(0), to) * half.x, y = Vector3.Dot(m.GetColumn(1), to) * half.y, z = Vector3.Dot(m.GetColumn(2), to) * half.z; return Mathf.Sqrt(x * x + y * y + z * z);
        }

        public void DrawSoft()
        {
            heaps = 0; if (softN == 0) return; softProps.Clear(); softProps.SetVectorArray("_Color", softC); Draws.Instanced(quad, 0, soft, softM, softN, softProps, ShadowCastingMode.Off, false); softN = 0;
        }

        void Start()
        {
            var fluffy = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Puff") : null;
            if (fluffy != null)
            {
                soft = new Material(fluffy) { enableInstancing = true }; softProps = new MaterialPropertyBlock(); quad = new Mesh { name = "Puff quad" };
                quad.vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0) }; quad.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
                quad.triangles = new[] { 0, 2, 1, 2, 3, 1 }; quad.RecalculateBounds(); Draws.Puffs = this;
            }

            var bytes = Resources.Load<TextAsset>("TerraMir/ovenmesh");
            var blob = Shader.Find("TerraMir/Blob");
            if (bytes == null || blob == null) { Debug.LogError("TerraMir: ovenmesh.bytes or the Blob shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
                if (b.Type == "smoke") puff = BuildingView.ToMesh(b, gamma);
            if (puff == null) { Debug.LogError("TerraMir: ovenmesh.bytes lacks the smoke puff"); enabled = false; return; }
            mat = new Material(blob) { enableInstancing = true, renderQueue = 3004 };
            var l = Evening.Lin(0xf4f3ee);
            mat.SetVector("_Color", new Vector4((float)l[0], (float)l[1], (float)l[2], .6f));
        }

        void OnDestroy() { if (Draws.Puffs == this) Draws.Puffs = null; }

        void LateUpdate()
        {
            var sm = View.Smoke;
            if (sm == null) return;
            View.Banya?.Update(Mathf.Min(Time.deltaTime, .05f));
            View.Chimneys?.Update(Mathf.Min(Time.deltaTime, .05f));
            sm.Update(Mathf.Min(Time.deltaTime, .05f));
            if (soft != null)
            {
                var l = Evening.Lin(0xf4f3ee); var c = new Color((float)l[0], (float)l[1], (float)l[2]); float r = puff.bounds.extents.x;
                for (int k = 0; k < sm.List.Length; k++) { var p = sm.List[k]; if (p.A < p.L) Soft(p.X, p.Y, p.Z, r * Smoke.Wide(p.A / p.L), p.A / p.L, c, .75f, k); }
                return;     // drawn by FlameView, when every view has handed its puffs in
            }
            int n = 0;
            foreach (var p in sm.List)
            {
                double s = Smoke.Scale(p);
                if (s <= 0) continue;
                puffM[n++] = Matrix4x4.TRS(LandView.ToWorld(p.X, p.Y, p.Z), Quaternion.identity, Vector3.one * (float)s);
            }
            if (n > 0) Draws.Instanced(puff, 0, mat, puffM, n, null, ShadowCastingMode.Off, false);
        }
    }
}
