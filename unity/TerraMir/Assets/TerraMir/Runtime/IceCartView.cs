// Draws the ice-cream cart of step U104 (Core/IceCream) from creammesh.bytes, as the prototype's umbM, coneM and scoopM:
// each shown cart's red and white umbrella over it, opening out and folding up tall and narrow, and the cone in each
// buyer's hand with its scoop in the buyer's colour, then in each child's (step U105). It runs the carts' umbrellas each frame; the seller's and the
// buyers' parts are in IceCream.IcFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class IceCartView : MonoBehaviour
    {
        public LandView View;

        Mesh umb, cone;
        readonly Mesh[] scoop = new Mesh[3], made = new Mesh[3];
        Material mat;
        readonly Matrix4x4[] umbM = new Matrix4x4[60], coneM = new Matrix4x4[IceCream.MAX_CONES];
        readonly Matrix4x4[][] scoopM = { new Matrix4x4[IceCream.MAX_CONES], new Matrix4x4[IceCream.MAX_CONES], new Matrix4x4[IceCream.MAX_CONES] };
        readonly int[] sn = new int[3]; DecorView wares; bool told;

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/creammesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: creammesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "icumb") umb = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "cone") cone = BuildingView.ToMesh(b, gamma);
                else if (b.Type.Length == 6 && b.Type.StartsWith("scoop"))
                {
                    int k = b.Type[5] - '0';
                    if (k >= 0 && k < 3) scoop[k] = BuildingView.ToMesh(b, gamma);
                }
            }
            if (umb == null || cone == null || scoop[0] == null || scoop[1] == null || scoop[2] == null) { Debug.LogError("TerraMir: creammesh.bytes lacks the umbrella, the cone or a scoop"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Matrix4x4 Base(Decor decor, int c)
        {
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            return Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up), Vector3.one);
        }

        void LateUpdate()
        {
            var folk = View != null ? View.Folk : null; var ic = View != null ? View.IceCream : null; var decor = View != null ? View.Decor : null;
            if (folk == null || ic == null || decor == null || mat == null) return;
            ic.Update(Mathf.Min(Time.deltaTime, .05f));
            int n = 0;
            foreach (int c in folk.CellsOf(Folk.T_ICECART))
            {
                if (n >= umbM.Length) break;
                if (View.Lands.Hidden(c)) continue;
                ic.Umb(c, out double sx, out double sy);
                umbM[n++] = Base(decor, c) * Matrix4x4.TRS(new Vector3(.05f, 1.09f, 0), Quaternion.identity, new Vector3((float)sx, (float)sy, (float)sx));
            }
            int k = 0; sn[0] = sn[1] = sn[2] = 0;
            foreach (var f in folk.People)
            {
                if (k >= IceCream.MAX_CONES) break;
                if (!(f.Rest && f.Cone && f.Icv == 2)) continue;
                var m = Handwork.On(View.Land) ? FolkView.InHand(f, Handwork.Cone(f, Time.time)) : FolkView.Body(f) * Matrix4x4.TRS(new Vector3(.1f, .25f, -.11f), Quaternion.identity, new Vector3(1.6f, 1.6f, 1.6f));
                coneM[k++] = m;
                int s = Mathf.Clamp(f.ConeC, 0, 2);
                scoopM[s][sn[s]++] = m;
            }
            var kids = View.Kids;
            if (kids != null)
                foreach (var h in kids.List)
                {
                    if (k >= IceCream.MAX_CONES) break;
                    if (!(h.Pk == Kids.PK_CREAM && h.St == "play" && h.Cone != 0 && h.Grow > .5)) continue;
                    IceCream.KidConeAt(h.X, h.Z, h.Y, h.Rot, out double x, out double y, out double z);
                    var m = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(h.Rot * Mathf.Rad2Deg), Vector3.up), new Vector3(1.25f, 1.25f, 1.25f));
                    coneM[k++] = m;
                    int s = (h.Cone - 1) % 3;
                    scoopM[s][sn[s]++] = m;
                }
            // step U1036: an umbrella with a scalloped edge, cones of waffle (Core/Teatime); the notebook knows them by the page's names
            Mesh top = umb, waffle = cone; var balls = scoop; Material with = mat;
            if (Handwork.On(View.Land) && (wares ??= View.GetComponent<DecorView>()) != null && wares.Moving("creamtop", out var shade, out var paint) && wares.Moving("creamcone", out var horn, out _) && wares.Moving("creamscoop0", out var pink, out _) && wares.Moving("creamscoop1", out var pale, out _) && wares.Moving("creamscoop2", out var dark, out _))
            {
                if (!told) { told = true; shade.name = umb.name; horn.name = cone.name; pink.name = scoop[0].name; pale.name = scoop[1].name; dark.name = scoop[2].name; made[0] = pink; made[1] = pale; made[2] = dark; }
                top = shade; waffle = horn; balls = made; with = paint;
            }
            if (n > 0) Draws.Instanced(top, 0, with, umbM, n, null, ShadowCastingMode.On, true);
            if (k > 0) Draws.Instanced(waffle, 0, with, coneM, k, null, ShadowCastingMode.Off, true);
            for (int s = 0; s < 3; s++)
                if (sn[s] > 0) Draws.Instanced(balls[s], 0, with, scoopM[s], sn[s], null, ShadowCastingMode.Off, true);
        }
    }
}
