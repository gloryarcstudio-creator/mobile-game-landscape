// Draws and runs the children (step U72) with Core/Kids: the residents' own figures (capsule body, round head, shadow
// disc from meshes.bytes) at .6 of their size (the head at .76), each child in its own colour (KID_COL), growing in as it
// comes out and shrinking away as it goes in, bobbing as it runs and cheers; up the slide, the tree house and the rest
// where its game puts it (step U73).
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class KidView : MonoBehaviour
    {
        public LandView View;

        Mesh body, head, blob;
        Material bodyMat, headMat, blobMat;
        readonly Matrix4x4[] bodyM = new Matrix4x4[Kids.KID_N], headM = new Matrix4x4[Kids.KID_N], blobM = new Matrix4x4[Kids.KID_N];
        readonly Vector4[] cols = new Vector4[Kids.KID_N];
        MaterialPropertyBlock props; Figures figures;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            props = new MaterialPropertyBlock();
        }

        void Start()
        {
            var models = Models.All();
            var tinted = Shader.Find("TerraMir/Tinted"); var blobShader = Shader.Find("TerraMir/Blob");
            if (models == null || tinted == null || blobShader == null) { Debug.LogError("TerraMir: meshes.bytes or the Tinted/Blob shaders are missing"); enabled = false; return; }
            foreach (var d in models.meshes)
            {
                if (d.name == "folkBody") body = FloraView.ToMesh(d, false);
                else if (d.name == "folkHead") head = FloraView.ToMesh(d, false);
                else if (d.name == "folkBlob") blob = FloraView.ToMesh(d, false);
            }
            if (body == null || head == null || blob == null) { Debug.LogError("TerraMir: meshes.bytes has no resident meshes"); enabled = false; return; }
            bodyMat = new Material(tinted) { enableInstancing = true };
            headMat = new Material(tinted) { enableInstancing = true };
            headMat.SetVector(ColorId, Lin(0xf0c9a0));
            blobMat = new Material(blobShader) { enableInstancing = true };
            var b = Lin(0x10201c); b.a = .2f; blobMat.SetVector(ColorId, b);
        }

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;
        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);       // three.js rotation.y
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        readonly bool[] held = new bool[Kids.KID_N];      // step U1034: whose hands were on stilts a moment ago (U1038: or on a rope of the giant strides)
        void Update()
        {
            var kids = View.Kids;
            if (kids == null) return;
            kids.Update(Mathf.Min(Time.deltaTime, .05f), Time.time);
            int n = 0; bool people = View.Land.ArtRevision >= 455; if (people) figures ??= new Figures(Kids.KID_N, true);   // step U690
            foreach (var h in kids.List)
            {
                if (!h.Shown || View.AtHome != null && View.AtHome.Of(h) != null) continue;
                double g = h.Grow, x = h.X + h.Wx, z = h.Z + h.Wz;   // warped by its play cell while it plays (step U73)
                bool high = people && Stiltwalk.On(h); bool swung = people && Stagecraft.On(h); double tilt = high ? 0 : h.Tilt;   // step U1034: upright between its stilts
                bodyM[n] = Matrix4x4.TRS(LandView.ToWorld(x, h.Y, z), Turn(h.Rot) * AboutX(tilt), Vector3.one * (float)(.6 * g));
                headM[n] = Matrix4x4.TRS(LandView.ToWorld(x, h.Y - .05 * g, z), Turn(h.Rot) * AboutX(tilt), Vector3.one * (float)(.76 * g));
                blobM[n] = Matrix4x4.TRS(LandView.ToWorld(x, System.Math.Min(h.Gy, h.Y), z), Turn(h.Rot), Vector3.one * (float)(.6 * g));
                cols[n] = Lin(h.Col);
                if (people) { Figure.Of(h, Time.time, out var stance, out var hands, out double beat); var asks = Kids.Asked(h) ? View.FeastOf(h) : null; var party = h.St == Kids.GUEST ? asks : null; bool flies = h.St == Kids.GUEST && View.Kite != null && View.Kite.Has(h); if (flies) { View.Kite.Pose(h, ref stance, ref hands); beat = Time.time * 7 + h.Ph; } if (party != null) { party.Pose(h, ref stance, ref hands); beat = Time.time * (hands == Figure.Hands.Wave ? 9 : 6.5) + h.Ph; } figures[h.K].Update(Mathf.Min(Time.deltaTime, .1f), x, z, party != null && h.Hop < 0 ? h.Hop / Gathering.CHILD : 0, beat, stance, hands); if (high) figures[h.K].Tread(Stiltwalk.Swing(h.StlPh, 1), Stiltwalk.Swing(h.StlPh, 0)); Grips.At? right = null, left = null; if (flies) { View.Kite.Grasp(h, out right, out left); figures.Hold(h.K, right, left, Mathf.Min(Time.deltaTime, .1f)); held[h.K] = true; } else if (asks != null) { asks.Grasp(h, out right, out left); figures.Hold(h.K, right, left, Mathf.Min(Time.deltaTime, .1f)); held[h.K] = true; }      // step U1213
                    else if (View.Lantern != null || high || swung || held[h.K]) figures.Hold(h.K, high ? Stiltwalk.Hand(h.StlPh, 1) : swung ? Stagecraft.Hand(1) : View.Lantern != null && View.Lantern.Carries(h) ? View.Lantern.Grip : (Grips.At?)null, high ? Stiltwalk.Hand(h.StlPh, 0) : swung ? Stagecraft.Hand(0) : (Grips.At?)null, Mathf.Min(Time.deltaTime, .1f), high || swung); if (!Kids.Asked(h)) held[h.K] = high || swung; figures.Mate = ReferenceEquals(h, Draws.Mate); figures.Add(h.K, bodyM[n], headM[n], h.Col); }
                n++;
            }
            if (n == 0) return;
            props.Clear(); props.SetVectorArray(ColorId, cols);
            if (people) figures.Draw();
            else { Draws.Instanced(body, 0, bodyMat, bodyM, n, props, ShadowCastingMode.On, true); Draws.Instanced(head, 0, headMat, headM, n, null, ShadowCastingMode.On, true); }
            Draws.Instanced(blob, 0, blobMat, blobM, n, null, ShadowCastingMode.Off, false);
        }
    }
}
