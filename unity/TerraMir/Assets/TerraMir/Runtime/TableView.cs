// Draws the checkers and the samovar's steam (step U52) with Core/Tables, from tablemesh.bytes: on each checkers table
// not under the clouds its pieces (pieceM, white and dark, hopping as they move) and over the samovars the steam puffs
// (teaPuffM: white, half see-through, no depth writes, like the Blob shader draws). It moves the games and the steam on
// each frame and tells Tables where the camera is; the residents' part (the places, the leaning) is in Core/Folk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class TableView : MonoBehaviour
    {
        public LandView View;
        public CameraRig Rig;

        Mesh white, dark, puff; DecorView wares; bool told;
        Material mat, puffMat;
        readonly Matrix4x4[] whiteM = new Matrix4x4[Tables.MAX_PIECES], darkM = new Matrix4x4[Tables.MAX_PIECES], puffM = new Matrix4x4[Tables.MAX_PUFFS];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/tablemesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var blob = Shader.Find("TerraMir/Blob");
            if (bytes == null || smooth == null || blob == null) { Debug.LogError("TerraMir: tablemesh.bytes or the Smooth/Blob shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "piece_w") white = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "piece_b") dark = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "puff") puff = BuildingView.ToMesh(b, gamma);
            }
            if (white == null || dark == null || puff == null) { Debug.LogError("TerraMir: tablemesh.bytes lacks the pieces or the puff"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            puffMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 };
            puffMat.SetVector("_Color", new Vector4(1, 1, 1, .5f));   // white at half opacity (linear white is 1)
        }

        // step U1036: two cups on every tea table; whoever drinks lifts one of them (Core/Handwork.Cup)
        readonly Matrix4x4[] cupM = new Matrix4x4[96];
        void Cups()
        {
            if ((wares ??= View.GetComponent<DecorView>()) == null || !wares.Moving("teacup", out var cup, out var with)) return;
            int n = 0; var folk = View.Folk;
            foreach (int c in folk.CellsOf(Folk.T_SAMOVAR))
            {
                if (View.Lands.Hidden(c) || c == View.Decor.Lifted) continue;
                View.Decor.Pose(c, out double x, out double y, out double z, out double rot); var stand = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up), Vector3.one);
                for (int side = 0; side < 2 && n < cupM.Length; side++)
                {
                    int own = side; var f = folk.People.Find(o => o.Rest && o.Tea && o.RestC == c && o.Teas == own);
                    cupM[n++] = f != null && Handwork.Sip(Time.time, f.Ph) > 0 ? FolkView.InHand(f, Handwork.Cup(View.Decor, f, Time.time))
                        : stand * Matrix4x4.TRS(new Vector3((float)(side == 1 ? Teatime.CUP_X : -Teatime.CUP_X), (float)Teatime.CLOTH + .0032f, -(float)Teatime.CUP_Z), Quaternion.AngleAxis(side == 1 ? 0 : 180, Vector3.up), Vector3.one);
                }
            }
            if (n > 0) Draws.Instanced(cup, 0, with, cupM, n, null, ShadowCastingMode.Off, true);
        }

        void LateUpdate()
        {
            var folk = View.Folk; var tb = View.Tables;
            if (folk == null || tb == null) return;
            if (Rig != null) { tb.CamX = Rig.tx; tb.CamZ = Rig.tz; tb.CamDist = Rig.dist; tb.CamYaw = Rig.yaw; tb.CamPitch = Rig.pitch; }
            double dt = Mathf.Min(Time.deltaTime, .05f);
            tb.UpdateCheckers(dt);
            tb.UpdateTea(dt);

            int nw = 0, nd = 0;
            foreach (int c in folk.CellsOf(Folk.T_CHECKERS))
            {
                if (View.Lands.Hidden(c) || !tb.Chk.TryGetValue(c, out var S)) continue;
                View.Decor.Pose(c, out _, out _, out _, out double rot);
                var turn = Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
                foreach (var p in S.P)
                {
                    if (!p.On || nw + nd >= Tables.MAX_PIECES) continue;
                    tb.PieceAt(c, S, p, out double x, out double y, out double z);
                    var m = Matrix4x4.TRS(LandView.ToWorld(x, y, z), turn, Vector3.one);
                    if (p.W) whiteM[nw++] = m; else darkM[nd++] = m;
                }
            }
            // step U1035: turned pieces (Core/Yardgames); the notebook knows them by the page's names
            Mesh pale = white, brown = dark; Material wood = mat; if (Handwork.On(View.Land) && (wares ??= View.GetComponent<DecorView>()) != null && wares.Moving("checkerw", out var one, out var with) && wares.Moving("checkerb", out var other, out _)) { if (!told) { told = true; one.name = white.name; other.name = dark.name; } pale = one; brown = other; wood = with; }
            if (nw > 0) Draws.Instanced(pale, 0, wood, whiteM, nw, null, ShadowCastingMode.Off, false);
            if (nd > 0) Draws.Instanced(brown, 0, wood, darkM, nd, null, ShadowCastingMode.Off, false);

            if (Handwork.On(View.Land)) Cups();
            int k = 0;
            foreach (var p in tb.Puffs)
            {
                if (k >= puffM.Length) break;
                puffM[k++] = Matrix4x4.TRS(LandView.ToWorld(Tables.PuffX(p), p.Y, p.Z), Quaternion.identity, Vector3.one * (float)Tables.PuffScale(p));
            }
            if (k > 0) Draws.Instanced(puff, 0, puffMat, puffM, k, null, ShadowCastingMode.Off, false);
        }
    }
}
