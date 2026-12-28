// Draws gorodki (step U63) with Core/Gorodki, from gorodkimesh.bytes: the five skittles of each town standing, flying
// and lying (gorSkM), and the bat (gorBatM) lying by the line, swung back in the player's hand, flying at the town
// (turning over) or lying where it fell. It lets the bat and the skittles fly on each frame; the player's round is in
// Gorodki.GorFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class GorodkiView : MonoBehaviour
    {
        public LandView View;

        Mesh skittle, bat;
        Material mat; DecorView wares; bool told;
        readonly Matrix4x4[] skM = new Matrix4x4[150], batM = new Matrix4x4[60];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/gorodkimesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: gorodkimesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "skittle") skittle = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bat") { bat = BuildingView.ToMesh(b, gamma); bat.name = "Building gorodki_bat"; }   // a name of its own (step U642, Core/Notebook)
            }
            if (skittle == null || bat == null) { Debug.LogError("TerraMir: gorodkimesh.bytes lacks the skittle or the bat"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        // put61: a point and a turn (yaw, then pitch) on the decoration
        static Matrix4x4 On(Matrix4x4 w, double x, double y, double z, double yaw, double pitch) =>
            w * Matrix4x4.TRS(new Vector3((float)x, (float)y, (float)-z), Turn(yaw) * AboutX(pitch), Vector3.one);

        void LateUpdate()
        {
            var folk = View.Folk; var gor = View.Gorodki; var decor = View.Decor;
            if (folk == null || gor == null || decor == null) return;
            gor.Update(Mathf.Min(Time.deltaTime, .05f));

            int ns = 0, nb = 0;
            foreach (int c in folk.CellsOf(Folk.T_GORODKI))
            {
                if (View.Lands.Hidden(c) || !gor.GorS.TryGetValue(c, out var S)) continue;
                decor.Pose(c, out double px, out double py, out double pz, out double rot);
                var w = Matrix4x4.TRS(LandView.ToWorld(px, py, pz), Turn(rot), Vector3.one);
                var B = S.Bat;
                if (nb < batM.Length)
                {
                    if (B.St == 2) { Gorodki.BatAt(B, out double x, out double y, out double z, out double yaw); batM[nb++] = On(w, x, y, z, yaw, 0); }
                    else if (B.St == 0 || B.St == 3) batM[nb++] = On(w, B.X, B.Y, B.Z, B.Ry, 0);
                    else if (B.St == 1 && S.Hand != null)
                        batM[nb++] = Handwork.On(View.Land) ? FolkView.InHand(S.Hand, Handwork.Bat(S.Hand.Gw)) : FolkView.Body(S.Hand) * Matrix4x4.TRS(new Vector3(-.12f, .24f, -.03f), Turn(System.Math.PI / 2) * AboutX(-.3 + S.Hand.Gw * 1.3), Vector3.one);
                }
                foreach (var q in S.Sk)
                    if (ns < skM.Length) skM[ns++] = On(w, q.X, q.Y, q.Z, q.Ry, q.Rx);
            }
            // step U1035: turned skittles and bound bats (Core/Yardgames)
            Mesh pin = skittle, club = bat; Material wood = mat; if (Handwork.On(View.Land) && (wares ??= View.GetComponent<DecorView>()) != null && wares.Moving("skittlewood", out var one, out var with) && wares.Moving("batwood", out var other, out _)) { if (!told) { told = true; one.name = skittle.name; other.name = bat.name; } pin = one; club = other; wood = with; }
            if (ns > 0) Draws.Instanced(pin, 0, wood, skM, ns, null, ShadowCastingMode.On, true);
            if (nb > 0) Draws.Instanced(club, 0, wood, batM, nb, null, ShadowCastingMode.On, true);
        }
    }
}
