// Draws the archery target (step U59) with Core/Archery, from archerymesh.bytes: the bow (arcBowM) in the archer's hand,
// raised while shooting and held low while walking, or lying by the target when no one shoots; its string in two halves
// from the bow's tips to where it is drawn back (arcStrM); the arrow on the string while it is drawn, and the arrows
// flying to the straw and stuck in it (arcArrM). It lets the arrows fly on each frame; the archer's round is in
// Archery.ArcFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class ArcheryView : MonoBehaviour
    {
        public LandView View;

        Mesh bow, str, arrow;
        Material mat; DecorView wares; bool told;
        readonly Matrix4x4[] bowM = new Matrix4x4[60], strM = new Matrix4x4[120], arrM = new Matrix4x4[160];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/archerymesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: archerymesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "bow") bow = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "string") str = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "arrow") arrow = BuildingView.ToMesh(b, gamma);
            }
            if (bow == null || str == null || arrow == null) { Debug.LogError("TerraMir: archerymesh.bytes lacks the bow, its string or the arrow"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x
        static Quaternion AboutZ(double a) => Quaternion.AngleAxis((float)(a * Mathf.Rad2Deg), Vector3.forward);  // three.js rotation.z

        void LateUpdate()
        {
            var folk = View.Folk; var ar = View.Archery; var decor = View.Decor;
            if (folk == null || ar == null || decor == null) return;
            ar.Update(Mathf.Min(Time.deltaTime, .05f));

            // step U1033: Core/Toolyard's bow and arrows
            bool held = Handwork.On(View.Land); if (held && wares == null) wares = View.GetComponent<DecorView>(); Mesh yew = null, shaft = null; Material wood = null; bool made = held && wares != null && wares.Moving("yewbow", out yew, out wood) && wares.Moving("fletched", out shaft, out _);
            if (made && !told) { told = true; yew.name = bow.name; shaft.name = arrow.name; }      // the notebook knows them by the page's names

            int nb = 0, ns = 0, na = 0;
            foreach (int c in folk.CellsOf(Folk.T_ARCHERY))
            {
                if (View.Lands.Hidden(c) || !ar.ArcS.TryGetValue(c, out var S)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                var f = S.Shooter; double d = 0; Matrix4x4 B;
                if (f != null && held) { B = FolkView.InHand(f, Handwork.Bow(f)); d = f.Aw ? f.Ad : 0; }      // step U1027
                else if (f != null && f.Aw) { B = FolkView.Body(f) * Matrix4x4.Translate(new Vector3(-.04f, .3f, -.06f)); d = f.Ad; }   // BOW_T
                else if (f != null) B = FolkView.Body(f) * Matrix4x4.TRS(new Vector3(-.11f, .2f, -.05f), AboutX(.95), Vector3.one);   // BOW_LOW
                else
                {
                    decor.Local(c, .3, .21, .47, out double x, out double y, out double z);
                    B = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot) * Turn(1.3) * AboutZ(.12), Vector3.one);
                }
                if (nb < bowM.Length)
                {
                    bowM[nb++] = B;
                    float L = Mathf.Sqrt(.1294f * .1294f + (float)(d * d));
                    for (int sd = 1; sd >= -1; sd -= 2)
                        strM[ns++] = B * Matrix4x4.TRS(new Vector3(0, 0, -(float)(.0536 - d)), AboutX(System.Math.Atan2(d, sd * .1294)), new Vector3(1, L, 1));
                    if (f != null && f.AN && na < arrM.Length) arrM[na++] = B * Matrix4x4.Translate(new Vector3(0, 0, -(float)(.1836 - d)));
                }
                foreach (var A in S.Arrows)
                {
                    if (na >= arrM.Length) break;
                    Archery.At(A, out double ax, out double ay, out double az);
                    decor.Local(c, ax, ay, az, out double x, out double y, out double z);
                    arrM[na++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot) * Turn(A.Yw) * AboutX(A.Pt), Vector3.one);
                }
            }
            if (nb > 0)
            {
                Draws.Instanced(made ? yew : bow, 0, made ? wood : mat, bowM, nb, null, ShadowCastingMode.Off, true);
                Draws.Instanced(str, 0, mat, strM, ns, null, ShadowCastingMode.Off, true);
            }
            if (na > 0) Draws.Instanced(made ? shaft : arrow, 0, made ? wood : mat, arrM, na, null, ShadowCastingMode.Off, true);
        }
    }
}
