// Runs and draws the pens' animals (step U75) with Core/Pens, from penmesh.bytes: the rabbits in their four colours on
// the hutch's pen, and the tethered goat (1.4 times its mesh) with its head and the rope from its peg to its collar.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class PenView : MonoBehaviour
    {
        public LandView View;

        Mesh goat, head, rope; public Mesh Goat => goat; public Mesh Head => head; public Mesh Rabbit(int k) => rabbit[k];
        readonly Mesh[] rabbit = new Mesh[4];
        Material mat;
        readonly Matrix4x4[] goatM = new Matrix4x4[60], headM = new Matrix4x4[60], ropeM = new Matrix4x4[60];
        readonly Matrix4x4[][] rabM = { new Matrix4x4[120], new Matrix4x4[120], new Matrix4x4[120], new Matrix4x4[120] };
        readonly int[] rabN = new int[4];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/penmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: penmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            BuildingView.Living = true;                                  // step U727
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "goatbody") goat = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "goathead") head = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rope") rope = BuildingView.ToMesh(b, gamma);
                else if (b.Type.StartsWith("rabbit")) { int k = b.Type[6] - '0'; if (k >= 0 && k < 4) rabbit[k] = BuildingView.ToMesh(b, gamma); }
            }
            BuildingView.Living = false;
            if (goat == null || head == null || rope == null || rabbit[0] == null || rabbit[1] == null || rabbit[2] == null || rabbit[3] == null)
            { Debug.LogError("TerraMir: penmesh.bytes lacks the goat, its rope or a rabbit"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);        // three.js rotation.y
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x
        // a point on the decoration in the prototype's own (x, y, z), as Unity places it
        static Vector3 L(double x, double y, double z) => new Vector3((float)x, (float)y, (float)-z);

        Matrix4x4 W56(Decor decor, int c)   // decW56: the decoration's place and turn
        {
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            return Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one);
        }

        void Update()
        {
            var pens = View.Pens; var folk = View.Folk; var decor = View.Decor;
            if (pens == null || folk == null || decor == null) return;
            double t = Time.time;
            pens.Update(Mathf.Min(Time.deltaTime, .1f), t, EveningView.Eve);

            for (int k = 0; k < 4; k++) rabN[k] = 0;
            foreach (int c in folk.CellsOf(Pens.T_HUTCH))
            {
                if (View.Lands.Hidden(c) || !pens.Rabbits.TryGetValue(c, out var rb)) continue;
                var w = W56(decor, c);
                foreach (var b in rb)
                {
                    if (b.Vis <= .02 || rabN[b.Col] >= 120) continue;
                    rabM[b.Col][rabN[b.Col]++] = w * Matrix4x4.TRS(L(b.X, Pens.Hop(b), b.Z), Turn(b.R) * AboutX(Pens.Nib(b, t, c)), Vector3.one * (float)b.Vis);
                }
            }
            for (int k = 0; k < 4; k++) if (rabN[k] > 0) Draws.Instanced(rabbit[k], 0, mat, rabM[k], rabN[k], null, ShadowCastingMode.On, true);

            int n = 0;
            foreach (int c in folk.CellsOf(Pens.T_GOAT))
            {
                if (n >= goatM.Length) break;
                if (View.Lands.Hidden(c) || !pens.Goats.TryGetValue(c, out var g)) continue;
                var w = W56(decor, c);
                double face = Pens.Face(g), ly = Pens.LieY(g);
                var body = w * Matrix4x4.TRS(L(g.X, ly, g.Z), Turn(face), Vector3.one * 1.4f);
                goatM[n] = body;
                headM[n] = body * Matrix4x4.TRS(L(0, .2, .1), AboutX(Pens.Nod(g, t, c)), Vector3.one);
                // the rope from the peg (.13 up) to the collar (.126 ahead, .24 up), a thin box between them
                Vector3 a = w.MultiplyPoint3x4(L(0, .13, 0)), e = w.MultiplyPoint3x4(L(g.X + System.Math.Sin(face) * .126, .24 + ly, g.Z + System.Math.Cos(face) * .126));
                var dir = e - a;
                ropeM[n] = Matrix4x4.TRS((a + e) * .5f, dir.sqrMagnitude > 1e-8f ? Quaternion.LookRotation(dir) : Quaternion.identity, new Vector3(.007f, .007f, Mathf.Max(.01f, dir.magnitude)));
                n++;
            }
            if (n > 0)
            {
                Draws.Instanced(goat, 0, mat, goatM, n, null, ShadowCastingMode.On, true);
                Draws.Instanced(head, 0, mat, headM, n, null, ShadowCastingMode.On, true);
                Draws.Instanced(rope, 0, mat, ropeM, n, null, ShadowCastingMode.On, true);
            }
        }
    }
}
