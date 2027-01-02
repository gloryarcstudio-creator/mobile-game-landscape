// Draws the lights of Core/NightLights (step U689) with the Glow and Spark shaders, all of them added to what is behind.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class NightLightsView : MonoBehaviour
    {
        public LandView View;
        static readonly int ColorId = Shader.PropertyToID("_Color");
        const int HUTS = 64;
        Mesh beam, pool, disc; Material beamMat, glowMat;
        readonly List<double[]> lamps = new List<double[]>(), huts = new List<double[]>();
        readonly Matrix4x4[] glowM = new Matrix4x4[HUTS], coreM = new Matrix4x4[HUTS], poolM = new Matrix4x4[HUTS];
        readonly Vector4[] glowC = new Vector4[HUTS], coreC = new Vector4[HUTS], poolC = new Vector4[HUTS];
        BeaconView pointing; MaterialPropertyBlock props, many; int hutsAs = -1, ground = -1;

        void Start()
        {
            Shader glow = Shader.Find("TerraMir/Glow"), spark = Shader.Find("TerraMir/Spark");
            if (glow == null || spark == null) { Debug.LogError("TerraMir: the Glow or Spark shader is missing; no lights by the huts"); enabled = false; return; }
            beamMat = new Material(glow) { renderQueue = 3004 }; glowMat = new Material(spark) { enableInstancing = true, renderQueue = 3004 };
            props = new MaterialPropertyBlock(); many = new MaterialPropertyBlock(); beam = Beam(); disc = Soft(); pool = Flat(disc);
        }

        // u along x, 0..1, widening; v across along y
        static Mesh Beam()
        {
            const int U = 12, V = 8; var p = new List<Vector3>(); var c = new List<Color>(); var tri = new List<int>();
            for (int i = 0; i <= U; i++) for (int j = 0; j <= V; j++)
            {
                float u = (float)i / U, v = 2f * j / V - 1, b = (float)NightLights.Beam(u, v);
                p.Add(new Vector3(u, v * Mathf.Lerp((float)NightLights.NARROW, (float)NightLights.WIDE, u), 0)); c.Add(new Color(b, b, b, 1));
            }
            for (int i = 0; i < U; i++) for (int j = 0; j < V; j++) { int a = i * (V + 1) + j, b = a + V + 1; tri.Add(a); tri.Add(b); tri.Add(a + 1); tri.Add(a + 1); tri.Add(b); tri.Add(b + 1); }
            var m = new Mesh { name = "Soft beam" }; m.SetVertices(p); m.SetColors(c); m.SetTriangles(tri, 0); m.RecalculateBounds(); return m;
        }
        // a round light half a unit wide, fading out without an edge
        internal static Mesh Soft() => Round(new[] { .06f, .13f, .22f, .34f, .5f }, new[] { .78f, .46f, .22f, .07f, 0 });
        // step U1139: a point of light with a glow. Light is added as light, and the eye sees a tenth of it as a third: what faded evenly was a yellow disc with a rim. This one falls steeply and ends in nothing
        internal static Mesh Shine() => Round(new[] { .025f, .055f, .095f, .15f, .22f, .31f, .40f, .5f }, new[] { .80f, .42f, .20f, .085f, .034f, .0115f, .0032f, 0 });
        static Mesh Round(float[] r, float[] l)
        {
            const int N = 20;
            var v = new List<Vector3> { Vector3.zero }; var c = new List<Color> { Color.white }; var tri = new List<int>();
            for (int q = 0; q < r.Length; q++) for (int k = 0; k < N; k++) { float a = 2 * Mathf.PI * k / N; v.Add(new Vector3(Mathf.Cos(a) * r[q], Mathf.Sin(a) * r[q], 0)); c.Add(new Color(l[q], l[q], l[q], 1)); }
            for (int k = 0; k < N; k++)
            {
                int b = (k + 1) % N; tri.Add(0); tri.Add(1 + b); tri.Add(1 + k);
                for (int q = 0; q + 1 < r.Length; q++) { int i = 1 + q * N, o = i + N; tri.Add(i + k); tri.Add(i + b); tri.Add(o + b); tri.Add(i + k); tri.Add(o + b); tri.Add(o + k); }
            }
            var m = new Mesh { name = "Soft light" }; m.SetVertices(v); m.SetColors(c); m.SetTriangles(tri, 0); m.RecalculateBounds(); return m;
        }
        static Mesh Flat(Mesh up)
        {
            var v = up.vertices; for (int k = 0; k < v.Length; k++) v[k] = new Vector3(v[k].x, 0, v[k].y);
            var m = new Mesh { name = "Lantern light" }; m.vertices = v; m.colors = up.colors; m.triangles = up.triangles; m.RecalculateBounds(); return m;
        }

        void LateUpdate()
        {
            if (View == null || View.Sites == null || View.Land.ArtRevision < 455) return;
            double eve = EveningView.Eve; var cam = Camera.main; if (eve <= .05 || cam == null) { pointing?.Gone(); EveningView.Keeps = false; return; }
            float t = Time.time; Vector3 eye = cam.transform.position; var turn = cam.transform.rotation;
            var warm = Evening.Lin(Evening.BEAM);
            NightLights.Lighthouses(View.Sites, View.Land, View.Lands, eve, lamps);
            var life = View.Beaconlife; bool pointed = EveningView.Keeps = life != null && life.On; if (pointed) (pointing ??= new BeaconView()).Draw(life, disc, glowMat, cam); else pointing?.Gone();      // step U1277: the player points this one
            foreach (var l in lamps)
            {
                if (pointed && System.Math.Abs(l[0] - life.LampX) + System.Math.Abs(l[2] - life.LampZ) < .5) continue;
                double yaw = NightLights.Yaw(t, l[0], l[2]); var dir = new Vector3(Mathf.Cos((float)yaw), -.03f, Mathf.Sin((float)yaw)).normalized;
                Vector3 at = LandView.ToWorld(l[0], l[1], l[2]), look = (eye - at).normalized, side = Vector3.Cross(dir, look);
                float a = (float)NightLights.BeamLight(eve), flat = side.magnitude;      // seen from its end it is a glare, not a line
                if (flat > .02f)
                {
                    side /= flat; var m = Matrix4x4.identity; m.SetColumn(0, dir * (float)NightLights.LONG); m.SetColumn(1, side); m.SetColumn(2, Vector3.Cross(dir, side)); m.SetColumn(3, new Vector4(at.x, at.y, at.z, 1));
                    beamMat.SetVector(ColorId, new Vector4((float)warm[0], (float)warm[1], (float)warm[2], a * Mathf.Min(1, flat * 1.6f)));
                    Draws.One(beam, m, beamMat, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
                var over = new Vector3(look.x, 0, look.z).normalized; float flare = (float)NightLights.Flare(Vector3.Dot(new Vector3(dir.x, 0, dir.z).normalized, over)), size = 1.5f + 3f * flare, lit = a * (1.6f + 1.6f * flare);
                props.SetVector(ColorId, new Vector4((float)warm[0] * lit, (float)warm[1] * lit, (float)warm[2] * lit, 1));
                Draws.One(disc, Matrix4x4.TRS(at + look * .4f, turn, Vector3.one * size), glowMat, 0, null, 0, props, ShadowCastingMode.Off, false);
            }

            int now = View.Lands.VisibilityMask(); if (now != hutsAs || ground != View.GroundVersion) { hutsAs = now; ground = View.GroundVersion; NightLights.Huts(View.Land, View.Lands, huts); }
            int n = Mathf.Min(huts.Count, HUTS); if (n == 0) return;
            for (int k = 0; k < n; k++)
            {
                var h = huts[k]; float b = (float)NightLights.Lantern(eve, t, k); var at = LandView.ToWorld(h[0], h[1], h[2]); at += (eye - at).normalized * .12f;
                glowM[k] = Matrix4x4.TRS(at, turn, Vector3.one * 1.5f); glowC[k] = new Vector4(.75f * b, .42f * b, .13f * b, 1);
                coreM[k] = Matrix4x4.TRS(at, turn, Vector3.one * .22f); coreC[k] = new Vector4(1.1f * b, .85f * b, .45f * b, 1);
                poolM[k] = Matrix4x4.TRS(LandView.ToWorld(h[3], h[4], h[5]), Quaternion.identity, Vector3.one * (float)(4 * NightLights.POOL)); poolC[k] = new Vector4(.4f * b, .27f * b, .1f * b, 1);
            }
            // Step U897: a block in which a name was given for one keeps the size of one (real Unity only): in one block with the lighthouse the huts' lanterns took its glare.
            if (!LamplightView.On) { many.SetVectorArray(ColorId, poolC); Draws.Instanced(pool, 0, glowMat, poolM, n, many, ShadowCastingMode.Off, false); }
            many.SetVectorArray(ColorId, glowC); Draws.Instanced(disc, 0, glowMat, glowM, n, many, ShadowCastingMode.Off, false);
            many.SetVectorArray(ColorId, coreC); Draws.Instanced(disc, 0, glowMat, coreM, n, many, ShadowCastingMode.Off, false);
        }
    }
}
