// Draws the easel and the greenhouse (step U61) with Core/Easel and Core/Greenhouse, from studiomesh.bytes: on each easel
// with a painting begun its bands on the canvas (paintM: the meadow, the hills and the sky growing up from their lines,
// the sun growing round, in the picture's colours), and the brush and the palette in each painter's hands (brushM, palM);
// on each greenhouse its glass (ghGlass: see-through, glowing warm in the evening) and in each gardener's hand the
// watering can (canM), tipping, with water running from the spout while it is well tipped (dropM). The residents' part
// is in Easel.PaintFolk and Greenhouse.GhFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class StudioView : MonoBehaviour
    {
        public LandView View;

        readonly Mesh[] band = new Mesh[4];
        Mesh brush, palette, glass, can, stream;
        Material mat, glassMat, streamMat;
        readonly Material[] bandMat = new Material[4];
        Vector4[][] paintCol;
        readonly Matrix4x4[][] bandM = { new Matrix4x4[60], new Matrix4x4[60], new Matrix4x4[60], new Matrix4x4[60] };
        readonly Vector4[][] bandC = { new Vector4[60], new Vector4[60], new Vector4[60], new Vector4[60] };
        MaterialPropertyBlock[] bandProps;
        readonly Matrix4x4[] brushM = new Matrix4x4[12], palM = new Matrix4x4[12], glassM = new Matrix4x4[60], canM = new Matrix4x4[12], streamM = new Matrix4x4[12];
        static readonly int ColorId = Shader.PropertyToID("_Color"), GlowId = Shader.PropertyToID("_Glow"), ClearId = Shader.PropertyToID("_Clear");
        readonly int[] n = new int[4];
        CanvasView canvases; DecorView wares; bool begun; Material lampMat; Mesh lamp; readonly Matrix4x4[] lampM = new Matrix4x4[120];      // step U1029: real pictures; the glass one sees through

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            bandProps = new MaterialPropertyBlock[] { new MaterialPropertyBlock(), new MaterialPropertyBlock(), new MaterialPropertyBlock(), new MaterialPropertyBlock() };
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/studiomesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var tinted = Shader.Find("TerraMir/Tinted"); var glassShader = Shader.Find("TerraMir/Glass"); var blob = Shader.Find("TerraMir/Blob");
            if (bytes == null || smooth == null || tinted == null || glassShader == null || blob == null) { Debug.LogError("TerraMir: studiomesh.bytes or the Smooth/Tinted/Glass/Blob shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                var m = BuildingView.ToMesh(b, gamma);
                if (b.Type.StartsWith("band") && int.TryParse(b.Type.Substring(4), out int k) && k >= 0 && k < 4) band[k] = m;
                else if (b.Type == "brush") brush = m; else if (b.Type == "palette") palette = m; else if (b.Type == "glass") glass = m;
                else if (b.Type == "can") can = m; else if (b.Type == "stream") stream = m;
            }
            if (band[0] == null || band[1] == null || band[2] == null || band[3] == null || brush == null || palette == null || glass == null || can == null || stream == null)
            { Debug.LogError("TerraMir: studiomesh.bytes lacks a part of the easel or the greenhouse"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            for (int k = 0; k < 4; k++) bandMat[k] = new Material(tinted) { enableInstancing = true };
            glassMat = new Material(glassShader) { enableInstancing = true, renderQueue = 3002 };
            streamMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 };
            var w = Evening.Lin(0x9fd3ef);
            streamMat.SetVector(ColorId, new Vector4((float)w[0], (float)w[1], (float)w[2], .7f));
            paintCol = new Vector4[Easel.PAINT_COL.Length][];
            for (int q = 0; q < paintCol.Length; q++)
            {
                paintCol[q] = new Vector4[4];
                for (int k = 0; k < 4; k++) { var l = Evening.Lin(Easel.PAINT_COL[q][k]); paintCol[q][k] = new Vector4((float)l[0], (float)l[1], (float)l[2], 1); }
            }
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        static Matrix4x4 Base(Decor decor, int c)
        {
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            return Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one);
        }

        // the canvas of the easel on cell c: m53W (the decoration) times CANV_M (up .52, leaning back .12, the picture's
        // lower edge), the painted bands standing on it
        public static Matrix4x4 CanvasAt(Decor decor, int c) =>
            Base(decor, c) * Matrix4x4.Translate(new Vector3(0, .52f, -.055f)) * Matrix4x4.Rotate(AboutX(-.12)) * Matrix4x4.Translate(new Vector3(0, -.138f, -.009f));

        void LateUpdate()
        {
            var folk = View.Folk; var ea = View.Easel; var decor = View.Decor;
            if (folk == null || ea == null || decor == null) return;
            double t = Time.time;

            // updatePaintings
            System.Array.Clear(n, 0, 4); if (View.Land.ArtRevision >= 455) { canvases ??= new CanvasView(); canvases.Begin(); } bool pictures = canvases != null && canvases.On;
            foreach (int c in folk.CellsOf(Folk.T_EASEL))
            {
                if (pictures && !begun && !ea.PaintS.ContainsKey(c)) ea.PaintS[c] = new Easel.Painting { P = 1, K = Canvases.Next(View.Land, c, 0, -1) };      // step U1029: somebody has painted there before the game was opened
                if (View.Lands.Hidden(c)) continue; if (pictures && View.Art?.At(c) is Artbook.Picture own) { canvases.Own(View, CanvasAt(decor, c), own); continue; }      // step U1290: the player's picture is there at once, also on an easel nobody has painted at yet
                if (!ea.PaintS.TryGetValue(c, out var q)) continue;
                var cv = CanvasAt(decor, c); if (pictures) { canvases.Add(cv, q.K, q.P); continue; }
                for (int k = 0; k < 4; k++)
                {
                    if (n[k] >= 60) continue;
                    float v = (float)Easel.Band(q, k);
                    if (v <= 0) continue;
                    bandM[k][n[k]] = k == 3 ? cv * Matrix4x4.TRS(new Vector3(.1f, .215f, -.004f), Quaternion.identity, new Vector3(v, v, v))
                                            : cv * Matrix4x4.TRS(new Vector3(0, (float)Easel.PAINT_BAND[k][0], 0), Quaternion.identity, new Vector3(1, v, 1));
                    bandC[k][n[k]++] = paintCol[q.K][k];
                }
            }
            begun = true; if (pictures) canvases.Draw();
            for (int k = 0; k < 4; k++)
                if (n[k] > 0) { bandProps[k].Clear(); bandProps[k].SetVectorArray(ColorId, bandC[k]); Draws.Instanced(band[k], 0, bandMat[k], bandM[k], n[k], bandProps[k], ShadowCastingMode.Off, true); }

            // the painters' brushes and palettes, the gardeners' cans and water
            int p = 0, g = 0, s = 0; bool held = Handwork.On(View.Land);
            foreach (var f in folk.People)
            {
                if (!f.Rest || f.RestC < 0) continue;
                if (f.Paint && p < brushM.Length)
                {
                    if (held) { brushM[p] = FolkView.InHand(f, Handwork.Brush(f, t)); palM[p++] = FolkView.InHand(f, Handwork.Palette); continue; }      // step U1027
                    var body = FolkView.Body(f);
                    brushM[p] = body * Matrix4x4.TRS(new Vector3(.11f, .32f, -.1f), AboutX(Easel.BrushA(t, f.Ph)), Vector3.one);
                    palM[p++] = body * Matrix4x4.Translate(new Vector3(-.13f, .26f, -.07f));
                }
                else if (f.Gh && g < canM.Length)
                {
                    double pour = Greenhouse.Pour(t, f.Ph);
                    var cm = held ? FolkView.InHand(f, Handwork.Can(f, t)) : FolkView.Body(f) * Matrix4x4.TRS(new Vector3(.12f, .2f, -.08f), AboutX(pour), Vector3.one);
                    canM[g++] = cm;
                    if (pour > .45) streamM[s++] = Matrix4x4.TRS(cm.MultiplyPoint3x4(new Vector3(0, .06f, -.125f)), Quaternion.identity, new Vector3(1, (float)Greenhouse.Stream(pour), 1));
                }
            }
            if (held && wares == null) wares = View.GetComponent<DecorView>(); void Hold(string own, Mesh page, Matrix4x4[] at, int many)      // step U1029: a real brush, palette and watering can
            {
                if (many == 0) return; if (held && wares != null && wares.Moving(own, out var better, out var with)) Draws.Instanced(better, 0, with, at, many, null, ShadowCastingMode.On, true); else Draws.Instanced(page, 0, mat, at, many, null, ShadowCastingMode.Off, true);
            }
            Hold("paintbrush", brush, brushM, p); Hold("paintpalette", palette, palM, p); Hold("gardencan", can, canM, g);
            if (s > 0) Draws.Instanced(stream, 0, streamMat, streamM, s, null, ShadowCastingMode.Off, false);

            // the greenhouses' glass, glowing in the evening
            int gl = 0;
            foreach (int c in folk.CellsOf(Folk.T_GREENHOUSE))
                if (!View.Lands.Hidden(c) && gl < glassM.Length) glassM[gl++] = Base(decor, c);
            if (gl > 0)
            {
                Greenhouse.Glow(EveningView.Eve, out double r, out double gg, out double bb); if (View.Land.ArtRevision >= 455) glassMat.SetFloat(ClearId, 1);
                glassMat.SetVector(GlowId, new Vector4((float)r, (float)gg, (float)bb, 0));
                Draws.Instanced(glass, 0, glassMat, glassM, gl, null, ShadowCastingMode.Off, true);
                if (View.Land.ArtRevision >= 455 && Nooks.Lit(EveningView.Eve) > 0)      // step U1029: the lanterns under the ridge
                {
                    var unlit = lampMat == null ? Shader.Find("TerraMir/Unlit") : null; if (unlit != null) { lampMat = new Material(unlit) { enableInstancing = true }; var l = Evening.Lin(0xffd98a); lampMat.SetVector(ColorId, new Vector4((float)l[0], (float)l[1], (float)l[2], 1)); lamp = BuildingView.Glass(Herds.LANTERN, QualitySettings.activeColorSpace == ColorSpace.Gamma); }
                    if (lampMat != null) { for (int k = 0; k < 2 * gl; k++) lampM[k] = glassM[k / 2] * Matrix4x4.Translate(new Vector3((k % 2 * 2 - 1) * (float)Herds.LANTERN_X, (float)Herds.LANTERN_Y, 0)); Draws.Instanced(lamp, 0, lampMat, lampM, 2 * gl, null, ShadowCastingMode.Off, false); }
                }
            }
        }
    }
}
