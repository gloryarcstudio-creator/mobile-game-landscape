// Living flames (step U724). The page's fires are cones of one colour: the fire pits, the bonfires, the torches, the fire under a kettle or a tar barrel, the balloon's
// burner. From ArtRevision 455 none of these meshes is drawn: Draws hands each of their places over, and a flame of the same size burns there (Shaders/Fire).
// It runs after the views, so it also draws the soft puffs that they have handed to SmokeView (step U725) and the drops of DropletView (step U729)
// and the rings of RippleView (step U742).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    [DefaultExecutionOrder(29000)]                             // after every view's LateUpdate, before NotebookView's
    public sealed class FlameView : MonoBehaviour
    {
        public LandView View;
        const int MOST = 128; const float WIDER = 1.75f, HIGHER = 1.45f;   // the shader's tongue does not fill its quad
        readonly Dictionary<Mesh, bool> burns = new Dictionary<Mesh, bool>(); readonly Matrix4x4[] at = new Matrix4x4[MOST]; int n; Mesh quad, coals; Material fire, glowing; readonly Matrix4x4[] bed = new Matrix4x4[8]; int beds; Quaternion turn; Vector3 up, on; int frame = -1;
        public int Drawn { get; private set; }

        void Start()
        {
            var shader = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Fire") : null; if (shader == null) { enabled = false; return; } fire = new Material(shader) { enableInstancing = true };
            quad = new Mesh { name = "Fire quad" }; quad.vertices = new[] { new Vector3(-.5f, 0, 0), new Vector3(.5f, 0, 0), new Vector3(-.5f, 1, 0), new Vector3(.5f, 1, 0) };
            quad.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }; quad.triangles = new[] { 0, 2, 1, 2, 3, 1 }; quad.RecalculateBounds(); Draws.Flames = this;
        }

        internal void Sweep() { Draws.Sweep(burns); Draws.Sweep(logs); }
        public bool Takes(Mesh mesh) { if (mesh == null) return false; if (!burns.TryGetValue(mesh, out bool yes)) burns[mesh] = yes = mesh.name.Contains("flame") || Logs(mesh) > 0; return yes; }

        // step U1174: the page's fires are two or three cones one in another; one flame stands for them all. 1: the bonfire by the hall, 2: a cone within another, 3: under a pot, low and broad, or it burns before the pot
        readonly Dictionary<Mesh, int> logs = new Dictionary<Mesh, int>();
        int Logs(Mesh mesh)
        {
            if (logs.TryGetValue(mesh, out int k)) return k; string n = mesh.name; n = n.Substring(n.LastIndexOf(' ') + 1);
            return logs[mesh] = n == "rs_dec_flame" ? 1 : n == "rs_uha_flame" || n == "rs_smb_flame" ? 3 : System.Array.IndexOf(INNER, n) >= 0 ? 2 : 0;
        }
        static readonly string[] INNER = { "rs_dec_flame2", "rs_dec_flame3", "kb_flame_b", "kb_flame_c", "rs_uha_core", "rs_fkl_core" };
        public void Add(Mesh mesh, in Matrix4x4 m)
        {
            if (n >= MOST) return; Aim(); if (Camera.main == null) return;
            int among = Logs(mesh); if (among == 2) return; if (among == 1) { float size = ((Vector3)m.GetColumn(0)).magnitude; Heap(m.MultiplyPoint3x4(new Vector3(0, .010f, 0)), .50f * size, .60f * size); if (beds < bed.Length) bed[beds++] = Matrix4x4.TRS(m.MultiplyPoint3x4(new Vector3(0, .012f, 0)), Quaternion.identity, Vector3.one * (size * 1.25f)); return; }      // step U1174: it burns from the coals up, among its logs
            if (!Forge.Up(mesh)) return; var b = mesh.bounds; float x = ((Vector3)m.GetColumn(0)).magnitude, y = ((Vector3)m.GetColumn(1)).magnitude, z = ((Vector3)m.GetColumn(2)).magnitude, wide = Mathf.Max(b.size.x * x, b.size.z * z) * WIDER, high = b.size.y * y * HIGHER; if (high < .01f || wide < .005f) return; if (among == 3) { wide *= 1.35f; high *= .56f; }
            var foot = m.MultiplyPoint3x4(new Vector3(b.center.x, b.min.y, b.center.z)); int own = (int)(Mathf.Abs(foot.x * 7.3f + foot.z * 3.1f) % 19) + n % 3; at[n++] = Matrix4x4.TRS(foot - on * wide * .3f, turn, new Vector3(wide, Mathf.Max(high, wide * (among == 3 ? .55f : .8f)), 1 + own));
        }

        // step U794: a fire that has no mesh of its own, such as the one on the fort's great tower: its foot, how wide and how high it is
        // looked: it is what the player looks at (the candles of a birthday cake, step U1213): it does not go out before the lens as other flames do
        public void Burn(Vector3 foot, float wide, float high, bool looked = false)
        {
            if (n >= MOST || high < .01f) return; Aim(); if (Camera.main == null) return; at[n++] = Matrix4x4.TRS(foot - on * wide * .3f, turn, new Vector3(wide, high, (looked ? LOOKED : 1) + (int)(Mathf.Abs(foot.x * 7.3f + foot.z * 3.1f) % 19)));
        }
        const float LOOKED = 101;      // Shaders/Fire asks for more than 90
        // step U1028: a fire over a heap of logs, so wide and high: the logs and the stones that lie before its middle hide its foot, a smaller flame burns this side of it
        public void Heap(Vector3 foot, float wide, float high)
        {
            if (n + 1 >= MOST || high < .01f) return; Aim(); if (Camera.main == null) return; int own = 1 + (int)(Mathf.Abs(foot.x * 7.3f + foot.z * 3.1f) % 19);
            at[n++] = Matrix4x4.TRS(foot, turn, new Vector3(wide, high, own)); at[n++] = Matrix4x4.TRS(foot - on * wide * .24f + turn * Vector3.right * wide * .05f, turn, new Vector3(wide * .66f, high * .60f, own + 23));
        }
        void Aim() { if (frame == Time.frameCount) return; var cam = Camera.main; if (cam == null) return; frame = Time.frameCount; turn = cam.transform.rotation; up = turn * Vector3.up; on = turn * Vector3.forward; }

        void LateUpdate() { Drawn = n; if (n > 0) Graphics.DrawMeshInstanced(quad, 0, fire, at, n, null, ShadowCastingMode.Off, false); n = 0;
            if (beds > 0)
            {
                if (coals == null) { coals = HeadlandArt.Shape("Bonfire coals", QualitySettings.activeColorSpace == ColorSpace.Gamma, Core.Blaze.Coals); glowing = new Material(Shader.Find("TerraMir/Flame")) { enableInstancing = true }; }
                Graphics.DrawMeshInstanced(coals, 0, glowing, bed, beds, null, ShadowCastingMode.Off, false); beds = 0;
            }
            if (Draws.Ripples != null) Draws.Ripples.Draw(); if (Draws.Drops != null) Draws.Drops.Draw(); if (Draws.Puffs != null) Draws.Puffs.DrawSoft(); Draws.Rest(); }
        void OnDestroy() { if (Draws.Flames == this) Draws.Flames = null; }
    }
}
