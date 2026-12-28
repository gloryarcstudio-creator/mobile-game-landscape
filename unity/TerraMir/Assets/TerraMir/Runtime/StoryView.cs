// Draws the storyteller's bench (step U67) with Core/Story, from storymesh.bytes: the open book in the reader's hands
// (stBookM), its page turning over at the end of each 5 s (stPageM), and the bench's lamp (stLampM: plain warm yellow,
// without light) once the evening has come. The reader's part is in Story.StoryFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class StoryView : MonoBehaviour
    {
        public LandView View;

        Mesh book, page, lamp;
        Material mat, lampMat;
        readonly Matrix4x4[] bookM = new Matrix4x4[60], pageM = new Matrix4x4[60], lampM = new Matrix4x4[60];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/storymesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var unlit = Shader.Find("TerraMir/Unlit");
            if (bytes == null || smooth == null || unlit == null) { Debug.LogError("TerraMir: storymesh.bytes or the Smooth/Unlit shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "book") book = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "page") page = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "lamp") lamp = BuildingView.ToMesh(b, gamma);
            }
            if (book == null || page == null || lamp == null) { Debug.LogError("TerraMir: storymesh.bytes lacks the book, the page or the lamp"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            lampMat = new Material(unlit) { enableInstancing = true };
            if (View.Land.ArtRevision >= 455) lamp = BuildingView.Glass(Herds.STORY_LAMP, gamma);      // step U1022: the glass of the new lantern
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
            var folk = View.Folk; var st = View.Story; var decor = View.Decor;
            if (folk == null || st == null || decor == null) return;

            // updateStory: the lamp at .42, .64, -.38 on the bench; the book at 0, .24, .13 on the reader, tipped toward
            // him, its page over it, turned about its spine
            bool lit = Story.Lit(EveningView.Eve);
            int n = 0, nl = 0;
            foreach (int c in folk.CellsOf(Folk.T_STORY))
            {
                if (View.Lands.Hidden(c)) continue;
                if (lit && nl < lampM.Length) lampM[nl++] = Base(decor, c) * Matrix4x4.Translate(new Vector3(.42f, .64f, .38f));
                var P = st.Reader(c);
                if (P == null || n >= bookM.Length) continue;
                var bm = FolkView.Body(P) * Matrix4x4.TRS(new Vector3(0, .24f, -.13f), AboutX(-.55), Vector3.one);
                bookM[n] = bm;
                pageM[n] = bm * Matrix4x4.TRS(new Vector3(0, .015f, 0), AboutZ(Story.Flip(P.StT) * System.Math.PI), Vector3.one);
                n++;
            }
            if (n > 0)
            {
                Draws.Instanced(book, 0, mat, bookM, n, null, ShadowCastingMode.On, true);
                Draws.Instanced(page, 0, mat, pageM, n, null, ShadowCastingMode.On, true);
            }
            if (nl > 0) Draws.Instanced(lamp, 0, lampMat, lampM, nl, null, ShadowCastingMode.Off, false);
        }
    }
}
