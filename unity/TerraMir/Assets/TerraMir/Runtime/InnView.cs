// Draws the travellers at the inn (step U93) with Core/Inn, from meshes.bytes: the body (gstBodyM, a capsule in the
// traveller's colour), the head with its hat (GEO.gst70), the soft shadow disc (blob70) and, on the one playing, the
// fiddle (GEO.fid70); a little bob at each step while walking, the player's sway; they grow in as they come and shrink
// away at the door (k). The inn's life runs here each frame. Step U991 (Core/Strangers): they are people with packs and hats.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class InnView : MonoBehaviour
    {
        public LandView View;

        Mesh body, head, fid, blob, hat, pack, mug, fiddle, bow; Figures people;
        Material bodyMat, headMat, blobMat;
        Vector4[] cols;
        MaterialPropertyBlock props;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            props = new MaterialPropertyBlock();
        }

        void Start()
        {
            var models = Models.All();
            var tinted = Shader.Find("TerraMir/Tinted");
            var smooth = Shader.Find("TerraMir/Smooth");
            var blobShader = Shader.Find("TerraMir/Blob");
            if (models == null || tinted == null || smooth == null || blobShader == null) { Debug.LogError("TerraMir: meshes.bytes or the Tinted/Smooth/Blob shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var d in models.meshes)
            {
                if (d.name == "gst_body") body = FloraView.ToMesh(d, false);
                else if (d.name == "gst_head") head = SiteView.Flat(d, gamma);
                else if (d.name == "gst_fid") fid = SiteView.Flat(d, gamma);
                else if (d.name == "gst_blob") blob = FloraView.ToMesh(d, false);
            }
            if (body == null || head == null || fid == null || blob == null) { Debug.LogError("TerraMir: meshes.bytes has no traveller meshes"); enabled = false; return; }
            bodyMat = new Material(tinted);    // MeshLambertMaterial white, each traveller in its own colour (setColorAt)
            headMat = new Material(smooth);    // matNoSnow: vertex colours, flat
            blobMat = new Material(blobShader);
            var b = Lin(0x10201c); b.a = .2f; blobMat.SetVector(ColorId, b);
            if (View.Land.ArtRevision >= 455 && BuildingView.Soft)
            {
                hat = BuildingView.Figure("own_trv_hat", gamma); pack = BuildingView.Figure("own_trv_pack", gamma); mug = BuildingView.Figure("own_trv_mug", gamma); fiddle = BuildingView.Figure("own_trv_fiddle", gamma); bow = BuildingView.Figure("own_trv_bow", gamma); people = new Figures(Inn.COL.Length, false, Strangers.Guest);
            }
            cols = new Vector4[Inn.COL.Length];
            for (int q = 0; q < cols.Length; q++) cols[q] = Lin(Inn.COL[q]);
        }

        // three.js colours are linear; Unity's Color fields are used as they are by these shaders
        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        void LateUpdate()
        {
            var inn = View.Inn;
            if (inn == null) return;
            float dt = Mathf.Min(Time.deltaTime, .1f);
            double t = Time.time;
            var s = inn.Update(dt);
            if (s == null) return;
            var p = Evening.Origin(View.Land, s.I, s.J);
            int own = View.Sites.List.IndexOf(s) + 1, n = 0;
            foreach (var g in inn.List)
            {
                if (g.K <= .01 || n >= Inn.MAX) continue;
                double x = g.X + TerraMath.Wdx(g.X, g.Z), z = g.Z + TerraMath.Wdz(g.X, g.Z), gy = inn.Surf(g.X, g.Z, p, own);
                bool walk = g.St == "go" && g.Delay <= 0, play = inn.Play && g.St == "sit" && g.Seat == 0;
                double y = gy + g.Sy * .13 + (walk ? System.Math.Abs(System.Math.Sin(t * 10 + g.Ph)) * .03 : 0), sway = play ? System.Math.Sin(t * 3.2) * .07 : 0;
                // put68: rotation (0, a, sway) in the order YXZ, mirrored in z, scaled by k
                var q = Quaternion.AngleAxis(-(float)(g.A * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis((float)(sway * Mathf.Rad2Deg), Vector3.forward);
                var m = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)g.K);
                if (people != null) { Person(g, m, q, gy, x, z, dt, t, walk, play); n++; Draws.One(blob, Matrix4x4.TRS(LandView.ToWorld(x, gy, z), Quaternion.identity, new Vector3((float)g.K, 1, (float)g.K)), blobMat, 0, null, 0, null, ShadowCastingMode.Off, false); continue; }
                props.SetVector(ColorId, cols[g.Col % cols.Length]);
                Draws.One(body, m, bodyMat, 0, null, 0, props, ShadowCastingMode.On, true);
                Draws.One(head, m, headMat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (play)
                {
                    // kid68(gstFidM, 0, base, [-.075, .36, .07], 1.1, .35): on the shoulder, tilted (x 1.1, z .35)
                    var fq = Quaternion.AngleAxis(-1.1f * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(.35f * Mathf.Rad2Deg, Vector3.forward);
                    var fm = m * Matrix4x4.TRS(new Vector3((float)Inn.FIDDLE[0], (float)Inn.FIDDLE[1], -(float)Inn.FIDDLE[2]), fq, Vector3.one);
                    Draws.One(fid, fm, headMat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
                // blobAt70: the shadow, k wide
                Draws.One(blob, Matrix4x4.TRS(LandView.ToWorld(x, gy, z), Quaternion.identity, new Vector3((float)g.K, 1, (float)g.K)), blobMat, 0, null, 0, null, ShadowCastingMode.Off, false);
                n++;
            }
            people?.Draw();
        }

        // a direction of the page's space as a turn: a thing whose length lies along z points there
        internal static Quaternion Along(double[] d) => Quaternion.LookRotation(new Vector3(-(float)d[0], -(float)d[1], (float)d[2]), Vector3.up);
        static Matrix4x4 Put(double x, double y, double z) => Matrix4x4.Translate(LandView.ToWorld(x, y, z));

        // step U991: a traveller who walks with a pack, sits at the table with a mug or plays the fiddle
        void Person(Inn.Guest g, Matrix4x4 m, Quaternion q, double gy, double x, double z, float dt, double t, bool walk, bool play)
        {
            int k = g.Col % Inn.COL.Length; bool sits = g.St == "sit"; Grips.At? right = null, left = null; double tilt = 0; if (play) { left = Strangers.Fingers; right = Strangers.Frog(t); } else if (sits) { right = Strangers.Mug(t, g.Ph, out tilt); left = Strangers.REST; }
            if (walk) m = Matrix4x4.TRS(LandView.ToWorld(x, gy + g.Sy * .13, z), q, Vector3.one * (float)g.K); var f = people[k]; f.Update(dt, x, z, 0, t * 10 + g.Ph, sits ? Figure.Stance.Sit : Figure.Stance.Stand, right != null ? Figure.Hands.Hold : Figure.Hands.Down);
            people.Hold(k, right, left, dt); people.Add(k, m, m, Strangers.CLOTH[k], Strangers.FELT[k]); var d = m * Put(0, -f.Drop, 0); if (Strangers.FELT[k]) Draws.One(hat, d, headMat, 0, null, 0, null, ShadowCastingMode.On, true);
            var p = Strangers.Pack(g.Sy, g.Sy * .13 - f.Drop); Draws.One(pack, d * Put(p[0], p[1], p[2]), headMat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (play)
            {
                var c = Strangers.CHIN; var r = right.Value; Draws.One(fiddle, d * Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), Along(Strangers.NECK), Vector3.one), headMat, 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(bow, d * Matrix4x4.TRS(LandView.ToWorld(r.X, r.Y, r.Z), Along(Strangers.BOW), Vector3.one), headMat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            else if (sits && right is Grips.At h) Draws.One(mug, d * Matrix4x4.TRS(LandView.ToWorld(h.X + .030, h.Y - .022, h.Z), Quaternion.AngleAxis(-(float)(tilt * Mathf.Rad2Deg), Vector3.right), Vector3.one), headMat, 0, null, 0, null, ShadowCastingMode.On, true);
        }
    }
}
