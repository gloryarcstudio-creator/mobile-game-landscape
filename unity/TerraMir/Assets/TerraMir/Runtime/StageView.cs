// Draws the stage's balalaika and the gazebo's lantern (step U62) with Core/Stage and Core/Gazebo, from stagemesh.bytes:
// the balalaika (balM) in the player's hands, its strings trembling, or lying on the stool when no one plays; the
// lantern under the gazebo's roof (gazLampM: plain warm yellow, without light) once the evening has come. It tells the
// dance on each frame; the player's and the dancers' part is in Stage.BalFolk and Stage.DanceFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class StageView : MonoBehaviour
    {
        public LandView View;

        Mesh bal, lamp;
        Material mat, lampMat;
        readonly Matrix4x4[] balM = new Matrix4x4[60], lampM = new Matrix4x4[120], paneM = new Matrix4x4[40]; DecorView wares;

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/stagemesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var unlit = Shader.Find("TerraMir/Unlit");
            if (bytes == null || smooth == null || unlit == null) { Debug.LogError("TerraMir: stagemesh.bytes or the Smooth/Unlit shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "bal") bal = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lamp") lamp = BuildingView.ToMesh(b, gamma);
            }
            if (bal == null || lamp == null) { Debug.LogError("TerraMir: stagemesh.bytes lacks the balalaika or the lantern"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            lampMat = new Material(unlit) { enableInstancing = true };
            if (View.Land.ArtRevision >= 455) lamp = BuildingView.Glass(Herds.GAZEBO_LAMP, gamma);      // step U1022: the glass of the new lantern
            var l = Evening.Lin(0xffd27a);
            lampMat.SetVector("_Color", new Vector4((float)l[0], (float)l[1], (float)l[2], 1));
        }

        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x
        static Quaternion AboutZ(double a) => Quaternion.AngleAxis((float)(a * Mathf.Rad2Deg), Vector3.forward);  // three.js rotation.z

        static Matrix4x4 Base(Decor decor, int c)
        {
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            return Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up), Vector3.one);
        }

        void LateUpdate()
        {
            var folk = View.Folk; var st = View.Stage; var decor = View.Decor;
            if (folk == null || st == null || decor == null) return;
            st.Update(Mathf.Min(Time.deltaTime, .05f));
            double t = Time.time;

            // updateStages: in the player's hands (.02, .24, .11 on the figure, tilted, the strings trembling) or on the
            // stool (.31, .16, -.39 on the stage)
            int n = 0;
            foreach (int c in folk.CellsOf(Folk.T_STAGE))
            {
                if (View.Lands.Hidden(c) || n >= balM.Length) continue;
                var P = st.Player(c);
                balM[n++] = P != null && Handwork.On(View.Land) ? FolkView.InHand(P, Handwork.Balalaika(t)) : P != null      // step U1027
                    ? FolkView.Body(P) * Matrix4x4.TRS(new Vector3(.02f, .24f, -.11f), AboutX(-.25) * AboutZ(.8 + System.Math.Sin(t * 38) * .03), Vector3.one)
                    : Base(decor, c) * Matrix4x4.TRS(new Vector3(.31f, .16f, .39f), AboutX(-.2) * AboutZ(.35), Vector3.one);
            }
            if (View.Songlawn?.Strummer is Folk.Person plays && n < balM.Length) balM[n++] = FolkView.InHand(plays, Handwork.Balalaika(View.Songlawn.Play.Goes ? t : 0));      // step U1244
            if (n > 0) Draws.Instanced(bal, 0, mat, balM, n, null, ShadowCastingMode.On, true);

            double foot = View.Land.ArtRevision >= 455 ? Nooks.Lit(EveningView.Eve) : 0;      // step U1028: the candles of the footlights
            if (foot > 0 && Draws.Flames != null)
                foreach (int c in folk.CellsOf(Folk.T_STAGE))
                    for (int k = 0; k < Nooks.FOOTLIGHTS && !View.Lands.Hidden(c); k++) { decor.Local(c, Nooks.FootX(k), Nooks.FOOT_Y, Nooks.FOOT_Z, out double x, out double y, out double z); Draws.Flames.Burn(LandView.ToWorld(x, y, z), .030f, .052f * (float)foot); }

            // updateGazebos: the lantern
            int m = 0;
            if (Gazebo.Lit(EveningView.Eve))
                foreach (int c in folk.CellsOf(Folk.T_GAZEBO))
                    if (!View.Lands.Hidden(c) && m < lampM.Length) lampM[m++] = Base(decor, c) * Matrix4x4.Translate(new Vector3(0, (float)Gazebo.LAMP_Y, 0));
            // step U1033: those of the storyteller, of the greenhouse and beside the telescope
            if (View.Land.ArtRevision >= 455 && Nooks.Lit(EveningView.Eve) > .3)
            {
                void Glow(int kind, double x, double y, double z, double size) { foreach (int c in folk.CellsOf(kind)) if (!View.Lands.Hidden(c) && m < lampM.Length) lampM[m++] = Base(decor, c) * Matrix4x4.TRS(new Vector3((float)x, (float)y, -(float)z), Quaternion.identity, Vector3.one * (float)(size / Herds.GAZEBO_LAMP)); }
                Glow(Folk.T_STORY, Herds.STORY_X, Herds.STORY_Y, Herds.STORY_Z, Herds.STORY_LAMP); Glow(Folk.T_JETTY, Bathhouse.PILE_X, Bathhouse.LAMP_Y, Bathhouse.PILE_Z, Bathhouse.LAMP); Glow(Folk.T_TELESCOPE, Toolyard.LAMP_X, Toolyard.LAMP_Y, Toolyard.LAMP_Z, Toolyard.LAMP); foreach (int s in new[] { -1, 1 }) Glow(Folk.T_GREENHOUSE, s * Herds.LANTERN_X, Herds.LANTERN_Y, 0, Herds.LANTERN);
            }
            // step U1034: the window of the bath house; step U1037: and of the mill
            if (View.Land.ArtRevision >= 455 && Nooks.Lit(EveningView.Eve) > .3 && (wares != null || (wares = View.GetComponent<DecorView>()) != null) && wares.Moving("bathpane", out var pane, out _))
            {
                int w = 0; foreach (int c in folk.CellsOf(Folk.T_BANYA)) if (!View.Lands.Hidden(c) && w < paneM.Length) paneM[w++] = Base(decor, c) * Matrix4x4.Translate(new Vector3((float)Bathhouse.PANE_X, (float)Bathhouse.PANE_Y, -(float)Bathhouse.PANE_Z));
                foreach (int c in folk.CellsOf(Folk.T_WATERWHEEL)) if (!View.Lands.Hidden(c) && w < paneM.Length) paneM[w++] = Base(decor, c) * Matrix4x4.TRS(new Vector3((float)Farmyard.PANE_X, (float)Farmyard.PANE_Y, -(float)Farmyard.PANE_Z), Quaternion.identity, Vector3.one * (float)Farmyard.PANE);
                if (w > 0) Draws.Instanced(pane, 0, lampMat, paneM, w, null, ShadowCastingMode.Off, false);
            }
            if (m > 0) Draws.Instanced(lamp, 0, lampMat, lampM, m, null, ShadowCastingMode.Off, false);
        }
    }
}
