// Draws the light that the player points from the lighthouse (step U1277, Core/Beaconlife): a long soft beam from the lamp to the water, where it lies as a bright patch on the waves (Shaders/Water: _Beacon), the glare of the lamp, and on some evenings a bank of fog out at
// sea (shader TerraMir/Mist). Called by NightLightsView, whose own turning beam this lighthouse does not have meanwhile.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class BeaconView
    {
        static readonly int ColorId = Shader.PropertyToID("_Color"), PlaceId = Shader.PropertyToID("_Beacon"), WideId = Shader.PropertyToID("_BeaconWide"), ThickId = Shader.PropertyToID("_Thick"), DriftId = Shader.PropertyToID("_Drift"); const float NARROW = .05f; const int ALONG = 24, ACROSS = 10, FOGU = 16, FOGV = 8;
        Mesh beam, bank; Material bright, core, fog; float now, drift; bool lies; readonly MaterialPropertyBlock props = new MaterialPropertyBlock(), sheet = new MaterialPropertyBlock();

        static float Ease(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }
        // u along x, 0..1, widening to 1; brightest at the lamp, softly gone where it meets the water
        static Mesh Beam()
        {
            var p = new List<Vector3>(); var c = new List<Color>(); var tri = new List<int>(); for (int i = 0; i <= ALONG; i++) for (int j = 0; j <= ACROSS; j++) { float u = Mathf.Pow((float)i / ALONG, 1.5f), v = 2f * j / ACROSS - 1, e = 1 - v * v, b = e * e * (.24f + .50f * Mathf.Pow(1 - u, 1.6f)) * Ease(-.01f, .10f, u) * (1 - Ease(.80f, 1, u)); p.Add(new Vector3(u, v * Mathf.Lerp(NARROW, 1, u), 0)); c.Add(new Color(b, b, b, 1)); }
            for (int i = 0; i < ALONG; i++) for (int j = 0; j < ACROSS; j++) { int a = i * (ACROSS + 1) + j, b = a + ACROSS + 1; tri.Add(a); tri.Add(b); tri.Add(a + 1); tri.Add(a + 1); tri.Add(b); tri.Add(b + 1); } var m = new Mesh { name = "Lighthouse beam" }; m.SetVertices(p); m.SetColors(c); m.SetTriangles(tri, 0); m.RecalculateBounds(); return m;
        }
        // a sheet −1..1 both ways, thin at its rim
        static Mesh Bank()
        {
            var p = new List<Vector3>(); var c = new List<Color>(); var tri = new List<int>(); for (int i = 0; i <= FOGU; i++) for (int j = 0; j <= FOGV; j++) { float u = 2f * i / FOGU - 1, v = 2f * j / FOGV - 1, a = (1 - Ease(.45f, 1, Mathf.Abs(u))) * (1 - Ease(.25f, 1, Mathf.Abs(v))); p.Add(new Vector3(u, 0, v)); c.Add(new Color(1, 1, 1, a)); } for (int i = 0; i < FOGU; i++) for (int j = 0; j < FOGV; j++) { int a = i * (FOGV + 1) + j, b = a + FOGV + 1; tri.Add(a); tri.Add(a + 1); tri.Add(b); tri.Add(b); tri.Add(a + 1); tri.Add(b + 1); }
            var m = new Mesh { name = "Fog bank" }; m.SetVertices(p); m.SetColors(c); m.SetTriangles(tri, 0); m.RecalculateBounds(); return m;
        }
        void Made()
        {
            var glow = Shader.Find("TerraMir/Glow"); var mist = Shader.Find("TerraMir/Mist"); if (glow == null || mist == null) { Debug.LogError("TerraMir: the Glow or Mist shader is missing; no beam of the lighthouse"); return; } bright = new Material(glow) { renderQueue = 3005 }; core = new Material(glow) { renderQueue = 3005 }; fog = new Material(mist) { renderQueue = 3004 }; fog.SetTexture("_MainTex", MistView.Picture()); beam = Beam(); bank = Bank();
        }

        public void Draw(Beaconlife life, Mesh disc, Material dot, Camera cam)
        {
            if (beam == null) Made(); if (beam == null) return; var p = life.Play; now = Mathf.MoveTowards(now, p.Shutter > 0 ? 0 : 1, Time.deltaTime * (p.Shutter > 0 ? 22 : 12)); life.Light1(out double bx, out double bz, out double wide, out _); Vector3 lamp = LandView.ToWorld(life.LampX, life.LampY, life.LampZ), spot = LandView.ToWorld(bx, LandShape.WATER + .05, bz), eye = cam.transform.position, way = spot - lamp; float far = way.magnitude; var dir = way / far; var warm = Evening.Lin(Evening.BEAM);
            for (int k = 0; k < 2; k++)
            {
                var side = Vector3.Cross(dir, (eye - Vector3.Lerp(lamp, spot, .35f)).normalized); if (side.sqrMagnitude < 1e-5f) continue; side = side.normalized; float w = (float)wide * (k == 0 ? 1.05f : .46f), a = (k == 0 ? .58f : .42f) * now; var m = Matrix4x4.identity; m.SetColumn(0, way); m.SetColumn(1, side * w); m.SetColumn(2, Vector3.Cross(dir, side)); m.SetColumn(3, new Vector4(lamp.x, lamp.y, lamp.z, 1)); var mat = k == 0 ? bright : core; mat.SetVector(ColorId, new Vector4((float)warm[0], (float)warm[1], (float)warm[2], a)); Draws.One(beam, m, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            var look = (eye - lamp).normalized; props.SetVector(ColorId, new Vector4((float)warm[0], (float)warm[1], (float)warm[2], 1) * (.25f + .75f * now)); Draws.One(disc, Matrix4x4.TRS(lamp + look * .45f, cam.transform.rotation, Vector3.one * 2.3f), dot, 0, null, 0, props, ShadowCastingMode.Off, false);
            var flat = new Vector2(way.x, way.z) / Mathf.Max(.01f, Mathf.Sqrt(way.x * way.x + way.z * way.z)); lies = true; Shader.SetGlobalVector(PlaceId, new Vector4(spot.x, spot.z, flat.x, flat.y)); Shader.SetGlobalVector(WideId, new Vector4((float)wide * 1.45f, (float)wide, now, 0)); if (p.Fog) Fog(life);
        }
        void Fog(Beaconlife life)
        {
            drift += Time.deltaTime * .12f; var p = life.Play; double e = EveningView.Eve; var h = Dusk.Hemi(e); float light = (float)(1.10 - .12 * e); var c = new Color((float)h[0] * light, (float)h[1] * light, (float)h[2] * light, 1); fog.SetVector(ColorId, QualitySettings.activeColorSpace == ColorSpace.Gamma ? c : c.linear); double mid = (p.FogNear + p.FogFar) / 2, half = (p.FogFar - p.FogNear) / 2 + 4; float turn = (float)life.Axis;
            for (int k = 0; k < 4; k++) { life.World(Mathf.Sin(drift * .3f + k) * 1.5f, mid + (k - 1.5) * .8, out double x, out double z); sheet.SetFloat(ThickId, 1.35f); sheet.SetVector(DriftId, new Vector4(drift * (1 + k * .2f), k * 5.1f, .6f, .8f)); Draws.One(bank, Matrix4x4.TRS(LandView.ToWorld(x, LandShape.WATER + .22 + k * .34, z), Quaternion.Euler(0, 180 - turn * Mathf.Rad2Deg, 0), new Vector3(30, 1, (float)half)), fog, 0, null, 0, sheet, ShadowCastingMode.Off, false); }
        }
        public void Gone() { if (!lies) return; lies = false; now = 0; Shader.SetGlobalVector(WideId, Vector4.zero); }
    }
}
