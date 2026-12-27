// Draws the people's hall's flag and accordion player (step U96) with Core/NHall, from meshes.bytes: the flag (NH_FLAG:
// three stripes, green, gold and green, each a strip of ten pieces) bent each frame as it hangs and ripples and turned
// downwind, both faces lit; and the accordion player (GEO.acc72) on the bench by the porch, his bellows (accB72) opening
// and closing between the two ends (accE72) while he plays, fading in at dusk and out at night's end. The hall's life
// runs here each frame. Step U991 (Core/Strangers): the player is a person with an accordion.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class NHallView : MonoBehaviour
    {
        public LandView View;

        Mesh flag, body, bel, end; Figures player;
        Material mat;
        float[] bx, by;       // the flag's points as built (three.js frame)
        Vector3[] fv, fn;     // the flag's points and normals now, front then back
        int n;

        void Start()
        {
            var models = Models.All();
            var smooth = Shader.Find("TerraMir/Smooth");
            if (models == null || smooth == null) { Debug.LogError("TerraMir: meshes.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            MeshData fd = null;
            foreach (var d in models.meshes)
            {
                if (d.name == "nh_flag") fd = d;
                else if (d.name == "acc_body") body = SiteView.Flat(d, gamma);
                else if (d.name == "acc_bel") bel = SiteView.Flat(d, gamma);
                else if (d.name == "acc_end") end = SiteView.Flat(d, gamma);
            }
            if (fd == null || body == null || bel == null || end == null) { Debug.LogError("TerraMir: meshes.bytes has no people's hall meshes"); enabled = false; return; }
            mat = new Material(smooth);   // matNoSnow, and the flag's Lambert with vertex colours
            if (View.Land.ArtRevision >= 455 && BuildingView.Soft) { bel = BuildingView.Figure("own_acc_bel", gamma); end = BuildingView.Figure("own_acc_end", gamma); player = new Figures(1, false, k => Strangers.Player); }
            // the flag: its own copy of the cloth for each face, so that both are lit
            n = fd.n - fd.n % 3;
            bx = new float[n]; by = new float[n]; fv = new Vector3[2 * n]; fn = new Vector3[2 * n];
            var col = new Color[2 * n]; var tri = new int[2 * n];
            for (int k = 0; k < n; k++)
            {
                bx[k] = fd.pos[k * 3]; by[k] = fd.pos[k * 3 + 1];
                var c = fd.col != null && fd.col.Length >= n * 3 ? new Color(fd.col[k * 3], fd.col[k * 3 + 1], fd.col[k * 3 + 2], 1) : Color.white;
                col[k] = col[n + k] = gamma ? c.gamma : c;
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                tri[t] = t; tri[t + 1] = t + 2; tri[t + 2] = t + 1;                 // the front, as SiteView.Flat winds it (z mirrored)
                tri[n + t] = n + t; tri[n + t + 1] = n + t + 1; tri[n + t + 2] = n + t + 2;   // the back
            }
            flag = new Mesh { name = "People's hall flag" };
            flag.MarkDynamic();
            Bend(View.NHall);
            flag.vertices = fv; flag.normals = fn; flag.colors = col; flag.triangles = tri;
            flag.bounds = new Bounds(new Vector3(.3f, -.2f, 0), new Vector3(1.4f, 1.4f, 1.4f));
        }

        // the cloth as it hangs and ripples now (nhFP, nhDroop), with flat normals on each face; as built without the hall's life
        void Bend(NHall h)
        {
            for (int k = 0; k < n; k++)
            {
                double x = bx[k], y = by[k], z = 0;
                if (h != null) h.Bend(bx[k], by[k], out x, out y, out z);
                fv[k] = fv[n + k] = new Vector3((float)x, (float)y, -(float)z);
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                var f = Vector3.Cross(fv[t + 2] - fv[t], fv[t + 1] - fv[t]).normalized;
                fn[t] = fn[t + 1] = fn[t + 2] = f;
                fn[n + t] = fn[n + t + 1] = fn[n + t + 2] = -f;
            }
        }

        void LateUpdate()
        {
            var h = View.NHall;
            if (h == null) return;
            float dt = Mathf.Min(Time.deltaTime, .1f), t = Time.time;
            var s = h.Update(dt);
            if (s == null) return;
            var p = Evening.Origin(View.Land, s.I, s.J);
            // the flag: rotation.y = wind.a − π/2, mirrored in z
            Bend(h);
            flag.vertices = fv; flag.normals = fn;
            var fm = Matrix4x4.TRS(LandView.ToWorld(p[0] + NHall.FLAG[0], p[1] + NHall.FLAG[1], p[2] + NHall.FLAG[2]),
                                   Quaternion.AngleAxis(-(float)((h.Wind.A + NHall.FLAG_ROT) * Mathf.Rad2Deg), Vector3.up), Vector3.one);
            Draws.One(flag, fm, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            // the accordion player: scale k, swaying (rotation.z) while he plays; the bellows open (scale.x) between the ends
            if (h.K <= .01) return;
            var am = Matrix4x4.TRS(LandView.ToWorld(p[0] + NHall.PLAYER[0], p[1] + NHall.PLAYER[1], p[2] + NHall.PLAYER[2]),
                                   Quaternion.AngleAxis((float)(h.Sway(t) * Mathf.Rad2Deg), Vector3.forward), Vector3.one * (float)h.K);
            if (player != null) { Play(h, am * Matrix4x4.Translate(new Vector3(0, (float)Strangers.SEAT, 0)), p, dt, t); return; }
            Draws.One(body, am, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            float bw = (float)h.Bellows(t), by0 = (float)NHall.BELLOWS[1], bz = -(float)NHall.BELLOWS[2];
            Draws.One(bel, am * Matrix4x4.TRS(new Vector3(0, by0, bz), Quaternion.identity, new Vector3(bw, 1, 1)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(end, am * Matrix4x4.Translate(new Vector3(-(.06f * bw + .02f), by0, bz)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            Draws.One(end, am * Matrix4x4.Translate(new Vector3(.06f * bw + .02f, by0, bz)), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }

        void Play(NHall h, Matrix4x4 at, double[] p, float dt, float t)
        {
            double wide = h.Bellows(t); var f = player[0]; f.Update(dt, p[0], p[2], 0, t * 6, Figure.Stance.Sit, Figure.Hands.Hold); player.Hold(0, Strangers.Squeezes(wide, -1), Strangers.Squeezes(wide, 1), dt); player.Add(0, at, at, Strangers.PLAYER_CLOTH); player.Draw(); var d = at * Matrix4x4.Translate(new Vector3(0, -(float)f.Drop, 0)); var c = Strangers.CHEST;
            Draws.One(bel, d * Matrix4x4.TRS(LandView.ToWorld(c[0], c[1], c[2]), Quaternion.identity, new Vector3((float)wide, 1, 1)), mat, 0, null, 0, null, ShadowCastingMode.On, true); foreach (int e in SIDES) Draws.One(end, d * Matrix4x4.Translate(LandView.ToWorld(c[0] + e * Strangers.EndX(wide), c[1], c[2])), mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }
        static readonly int[] SIDES = { -1, 1 };
    }
}
