// Draws the salute over the hall (step U636, Core/Salute) as the prototype's fwPts: every light an additive disc facing the camera, as large as a point of
// size .42 with glowTex shows under the prototype's 32° view, in its own colour and brightness, over everything but what stands nearer.
// Step U1175: this game's own shells (Core/Rockets) are drawn by Shaders/Rocket, one mesh for every spark: a ribbon along its way and the glow of its head; a burst's light falls on the village (Burstlight).
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class SaluteView : MonoBehaviour
    {
        public LandView View;
        public Camera Cam;

        Mesh light; Material mat; MaterialPropertyBlock props; Vector4[] cols;
        readonly Matrix4x4[] lights = new Matrix4x4[Salute.N]; readonly Vector4[] tint = new Vector4[Salute.N];
        static readonly int ColorId = Shader.PropertyToID("_Color"), BurstId = Shader.PropertyToID("_Burst"), TintId = Shader.PropertyToID("_BurstTint");
        Mesh spark; Material rocket; bool lit; const int STEPS = 7, MOST = 1000; readonly Matrix4x4[] heads = new Matrix4x4[MOST]; readonly Vector4[] hue = new Vector4[MOST];

        void Start()
        {
            var shader = Shader.Find("TerraMir/Spark");
            if (shader == null) { Debug.LogError("TerraMir: the Spark shader is missing"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true, renderQueue = 3006 }; props = new MaterialPropertyBlock();   // fwPts.renderOrder 6
            light = FireView.Disc((float)Salute.SIZE * .1434f, 8);
            cols = new Vector4[Salute.Cols.Length];
            for (int k = 0; k < cols.Length; k++) { var c = Evening.Lin(Salute.Cols[k]); cols[k] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1); }
            if (View.Salute == null || !View.Salute.Grand) return; shader = Shader.Find("TerraMir/Rocket"); if (shader == null) { Debug.LogError("TerraMir: the Rocket shader is missing"); return; }
            rocket = new Material(shader) { enableInstancing = true }; spark = Spark();
        }

        // a ribbon of STEPS pieces, x across and y along it, and the four corners of the glow (z 1)
        static Mesh Spark()
        {
            var at = new Vector3[STEPS * 2 + 6]; var tri = new int[STEPS * 6 + 6]; int n = 0;
            for (int k = 0; k <= STEPS; k++) { at[k * 2] = new Vector3(-1, (float)k / STEPS, 0); at[k * 2 + 1] = new Vector3(1, (float)k / STEPS, 0); if (k == STEPS) break; foreach (int q in new[] { 0, 1, 2, 1, 3, 2 }) tri[n++] = k * 2 + q; }
            int o = STEPS * 2 + 2; for (int k = 0; k < 4; k++) at[o + k] = new Vector3(k % 2 * 2 - 1, k / 2 * 2 - 1, 1); foreach (int q in new[] { 0, 1, 2, 1, 3, 2 }) tri[n++] = o + q;
            return new Mesh { name = "Salute spark", vertices = at, triangles = tri, bounds = new Bounds(Vector3.zero, Vector3.one * 5) };
        }

        // a spark has no turn and no size: the columns of its matrix carry the rest to Shaders/Rocket
        static Matrix4x4 Packed(Vector3 at, Vector3 speed, float tail, float drag, float fall, float wide, float glow, float white)
            => new Matrix4x4(new Vector4(speed.x, speed.y, speed.z, 0), new Vector4(tail, drag, fall, 0), new Vector4(wide, glow, white, 0), new Vector4(at.x, at.y, at.z, 1));

        void Sparks(Salute s)
        {
            int n = 0; double t = Time.time;
            for (int k = 0; k < s.Lights.Count && n < MOST; k++)
            {
                var q = s.Lights[k]; float bright = (float)s.Bright(k, t), young = (float)System.Math.Max(0, 1 - q.L / .28); if (bright < .01f) continue; var c = cols[q.C];
                if (q.Kind == Salute.Shell.Willow || q.R || q.Kind == Salute.Shell.Ember) c = new Vector4(1, .60f, .16f, 1);
                if (n == MOST - 60) { props.SetVectorArray(ColorId, hue); Graphics.DrawMeshInstanced(spark, 0, rocket, heads, n, props, ShadowCastingMode.Off, false); n = 0; } hue[n] = new Vector4(c.x * bright, c.y * bright, c.z * bright, 1);
                heads[n++] = Packed(LandView.ToWorld(q.X, q.Y, q.Z), new Vector3((float)q.VX, (float)q.VY, -(float)q.VZ), (float)System.Math.Min(q.Tail, q.L), (float)q.Drag, (float)q.Fall, (float)q.Wide, (float)q.Wide * 4.6f, q.Kind == Salute.Shell.Crumb ? 1 : young * .9f);
            }
            for (int k = 0; k < s.Flares.Count && n < MOST; k++)
            {
                var f = s.Flares[k]; if (f.L > Salute.FLASH) continue; float u = (float)(f.L / Salute.FLASH), v = (1 - u) * (1 - u); var c = cols[f.C];
                hue[n] = new Vector4(c.x * v, c.y * v, c.z * v, 1); heads[n++] = Packed(LandView.ToWorld(f.X, f.Y, f.Z), Vector3.zero, 0, 1, 0, 0, 1.1f + 1.0f * u, .7f);
            }
            if (n > 0) { props.SetVectorArray(ColorId, hue); Graphics.DrawMeshInstanced(spark, 0, rocket, heads, n, props, ShadowCastingMode.Off, false); }
            var bay = View.Skyfirelife; bool over = bay != null && bay.On; Sea(over ? bay : null);      // step U1271
            int best = s.Brightest(out double light); if (best < 0) { if (lit) Shader.SetGlobalVector(BurstId, Vector4.zero); lit = false; return; }
            var b = s.Flares[best]; var at = LandView.ToWorld(b.X, b.Y, b.Z); if (over) { at = Vector3.Lerp(LandView.ToWorld(bay.X, bay.Yard + 1.2, bay.Z), at, .40f); light *= 2.2; } lit = true; Shader.SetGlobalVector(BurstId, new Vector4(at.x, at.y, at.z, (float)light * .85f)); Shader.SetGlobalVector(TintId, cols[b.C]);
        }
        // step U1271: the four brightest shells over the bay lie on the water as long paths of glints (Shaders/Water)
        static readonly int[] SeaId = { Shader.PropertyToID("_BayA"), Shader.PropertyToID("_BayB"), Shader.PropertyToID("_BayC"), Shader.PropertyToID("_BayD") }, SeaTint = { Shader.PropertyToID("_BayTintA"), Shader.PropertyToID("_BayTintB"), Shader.PropertyToID("_BayTintC"), Shader.PropertyToID("_BayTintD") }; static readonly int SeaOn = Shader.PropertyToID("_BayOn"); bool sea; readonly System.Collections.Generic.List<Skyfirelife.Glow> seas = new System.Collections.Generic.List<Skyfirelife.Glow>();
        void Sea(Skyfirelife bay)
        {
            seas.Clear(); if (bay != null) foreach (var g in bay.Glows) if (g.Now > .01) seas.Add(g); if (seas.Count == 0) { if (sea) Shader.SetGlobalFloat(SeaOn, 0); sea = false; return; } seas.Sort((a, b) => b.Now.CompareTo(a.Now)); sea = true; Shader.SetGlobalFloat(SeaOn, 1);
            for (int k = 0; k < SeaId.Length; k++) { if (k >= seas.Count) { Shader.SetGlobalVector(SeaId[k], Vector4.zero); continue; } var g = seas[k]; var at = LandView.ToWorld(g.X, g.Y - .5 * g.T, g.Z); Shader.SetGlobalVector(SeaId[k], new Vector4(at.x, at.y, at.z, (float)g.Now)); Shader.SetGlobalVector(SeaTint[k], cols[g.Tint]); }
        }
        void OnDisable() { if (sea) Shader.SetGlobalFloat(SeaOn, 0); sea = false; if (lit) Shader.SetGlobalVector(BurstId, Vector4.zero); lit = false; }

        void LateUpdate()
        {
            var s = View.Salute; var hall = View.Sites.Hall; var land = View.Land;
            if (s == null) return;
            double x = 0, y = 0, z = 0; bool up = hall != null && !View.Lands.Hidden(land.Idx(hall.I, hall.J));
            if (up) { x = hall.I + 1; z = hall.J + 1; x += TerraMath.Wdx(x, z); z += TerraMath.Wdz(hall.I + 1, z); y = LandShape.LevelY(land.Heights[land.Idx(hall.I, hall.J)]) + 1.9; }
            s.Update(Mathf.Min(Time.deltaTime, .05f), up, x, y, z);
            if (rocket != null) { Sparks(s); return; }
            int n = Mathf.Min(s.Lights.Count, Salute.N); if (n == 0) return;
            var face = Cam != null ? Cam.transform.rotation : Quaternion.identity; double t = Time.time;
            for (int k = 0; k < n; k++)
            {
                var q = s.Lights[k]; lights[k] = Matrix4x4.TRS(LandView.ToWorld(q.X, q.Y, q.Z), face, Vector3.one); tint[k] = cols[q.C] * (float)s.Bright(k, t);
            }
            props.SetVectorArray(ColorId, tint);
            Draws.Instanced(light, 0, mat, lights, n, props, ShadowCastingMode.Off, false);
        }
    }
}
