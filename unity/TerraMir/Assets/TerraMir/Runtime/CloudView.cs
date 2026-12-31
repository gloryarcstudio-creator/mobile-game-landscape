// Clouds over the lands that are not open yet and around the edge of the known world: a port of the prototype's
// buildClouds() / updateClouds(t). The puffs themselves are exported from the prototype (world.json "puffs":
// x, y, z, size, phase, group, bank), so their places match exactly. Group 0 is the ring around the map and the
// weather banks, 1..3 the old-garden island, the east land and the far islet, 4..11 the lands 1..8.
// When a land opens its puffs drift outward and shrink, as in the prototype (foundXT / foundT timers).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class CloudView : MonoBehaviour
    {
        public LandView View;
        public Camera Cam;

        struct Puff { public float x, y, z, s, ph; public int b; public bool bank; }
        readonly List<Puff> puffs = new List<Puff>();
        readonly float[] landT = new float[9];   // foundXT: seconds since each land opened (99 = open from the start)
        float foundT, foundCT, foundDT;
        Matrix4x4[] mats;
        readonly Matrix4x4[] batch = new Matrix4x4[1023];
        CameraRig rig; const float CLOSE = 3.5f, NEAR = 10, FAR = 20; bool clear;   // how far from the camera a cloud is gone and is whole
        Mesh quad;
        Material mat;

        void Start()
        {
            var w = View.World;
            var p = w.puffs;
            if (p != null)
                for (int k = 0; k + 6 < p.Length; k += 7)
                {
                    var q = new Puff { x = (float)p[k], y = (float)p[k + 1], z = (float)p[k + 2], s = (float)p[k + 3], ph = (float)p[k + 4], b = (int)p[k + 5], bank = p[k + 6] != 0 };
                    // updateClouds leaves these puffs out (thinner cover where the prototype found it too heavy)
                    if (!q.bank && ((q.b > 3 && (q.s < 2.05f || q.ph < 3.6f)) || (q.b == 1 && (q.z > 9 || q.ph > 2.3f)) || (q.b == 2 && q.ph > 2.7f) || (q.b == 3 && q.z < 23) || (q.b == 0 && q.ph > .61f))) continue;
                    puffs.Add(q);
                }
            mats = new Matrix4x4[puffs.Count + BANK];
            var L = View.Lands;
            for (int k = 1; k <= 8; k++) landT[k] = L.LandOpen(k) ? 99 : 0;
            foundT = L.Found ? 99 : 0; foundCT = L.FoundC ? 99 : 0; foundDT = L.FoundD ? 99 : 0;

            quad = new Mesh { name = "Cloud quad" };
            quad.vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0) };
            quad.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
            quad.triangles = new[] { 0, 2, 1, 2, 3, 1 };
            quad.RecalculateBounds();
            var shader = Shader.Find("TerraMir/Cloud");
            if (shader == null) { Debug.LogError("TerraMir: shader TerraMir/Cloud not found"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true };
            var tex = Resources.Load<Texture2D>("TerraMir/Textures/cloud");
            if (tex == null) Debug.LogError("TerraMir: Resources/TerraMir/Textures/cloud.png is missing");
            mat.mainTexture = tex; clear = View.Land.ArtRevision >= 455; if (clear) mat.SetFloat("_Light", .42f);   // step U733: whiter clouds
        }

        // step U1205: the clouds over a land that has been found stay, or come again, until they are let go (0)
        public static CloudView Now { get; private set; } int held; float parts = 99; Vector3 bank;      // parts: seconds since the bank before the ship began to part; bank: the ship's place and the way to the land
        public void Hold(int k, double x = 0, double z = 0, double to = 0) { if (held > 0 && k == 0) parts = 0; held = k; if (k > 0) { landT[k] = 0; parts = 0; bank = new Vector3((float)x, (float)to, (float)z); } }
        const int BANK = 33; const float APART = 3.4f;
        void OnEnable() => Now = this;

        static float Smooth(float g) => g * g * (3 - 2 * g);

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f), t = Time.time;
            var L = View.Lands;
            for (int k = 1; k <= 8; k++) if (L.LandOpen(k) && landT[k] < 10 && k != held) landT[k] += dt;
            if (L.Found && foundT < 10) foundT += dt;
            if (L.FoundC && foundCT < 10) foundCT += dt;
            if (L.FoundD && foundDT < 10) foundDT += dt;
            var lc = View.World.landC;
            Quaternion rot = Cam.transform.rotation; var eye = Cam.transform.position; if (rig == null) rig = Cam.GetComponent<CameraRig>(); float walk = rig != null ? rig.WalkK : 0;      // step U903: seen from the ground these low clouds would lie on the sea; the sky of a walk has its own
            int n = 0;
            foreach (var p in puffs)
            {
                float s = p.s * (p.bank ? 1 : p.b != 0 ? .73f : .76f), x = p.x, z = p.z;
                if (p.b > 3)
                {
                    int k = p.b - 3; float cx = lc != null && lc.Length > k * 2 + 1 ? (float)lc[k * 2] : x, cz = lc != null && lc.Length > k * 2 + 1 ? (float)lc[k * 2 + 1] : z;
                    float e = Smooth(Mathf.Clamp(landT[k] - (p.ph / 6.28f) * 1.6f, 0, 2.2f) / 2.2f);
                    s *= 1 - e; x += e * (p.x - cx) * .9f + e * 2; z += e * (p.z - cz) * .9f;
                    if (s < .02f) continue;
                }
                else if (p.b != 0)
                {
                    float T = p.b == 2 ? foundCT : p.b == 3 ? foundDT : foundT;
                    float e = Smooth(Mathf.Clamp(T - (p.ph / 6.28f) * .9f, 0, 1.6f) / 1.6f);
                    float cx = p.b == 2 ? 42 : p.b == 3 ? 28.6f : 29.5f, cz = p.b == 2 ? 12 : p.b == 3 ? 21.3f : 11.5f;
                    s *= 1 - e; x += e * (p.x - cx) * 1.1f + e * 2; z += e * (p.z - cz) * 1.1f;
                    if (s < .02f) continue;
                }
                x += Mathf.Sin(t * .024f + p.ph) * .66f; z += Mathf.Cos(t * .017f + p.ph) * .30f;
                float y = p.y + (p.bank ? 0 : 1.85f) + Mathf.Sin(t * .17f + p.ph) * .08f;
                int tile = 1 + Mathf.FloorToInt(p.ph * .634f) % 4;
                var at = LandView.ToWorld(x, y, z); float melt = 0;
                if (clear && p.b == 0)   // step U733: a cloud between the camera and the land melts away, it does not turn into a murky blot; what hides a closed land stays
                {
                    melt = Mathf.Max(walk, 1 - Mathf.SmoothStep(0, 1, (Vector3.Distance(at, eye) - NEAR) / (FAR - NEAR))); if (melt > .98f) continue;
                }
                else if (clear) melt = .78f * (1 - Mathf.SmoothStep(0, 1, (Vector3.Distance(at, eye) - CLOSE) / (NEAR - CLOSE)));   // step U934: right before the lens such a cloud filled the whole picture; there it is a thin haze
                mats[n++] = Matrix4x4.TRS(at, rot, new Vector3(s * (2.62f + .22f * Mathf.Sin(p.ph)), s * 1.64f, tile + melt * .4f));
            }
            // step U1205: a bank of cloud lies before the shore of the land that is found and parts to both sides, the middle first
            if (held > 0) parts = 0; else if (parts < APART) parts += dt;
            if (parts < APART) for (int k = 0; k < BANK; k++)
            {
                int row = 2 - k / 11; float ph = (float)Sculpt.Dice(k, 1205) * 6.28f, side = (k % 11 - 5 + (row == 1 ? .5f : 0)) * 1.75f, e = Smooth(Mathf.Clamp01((parts - Mathf.Abs(side) * .12f) / 2.2f)), s = (1.55f + .35f * row) * (1 - e); if (s < .02f) continue;
                float on = 2.6f + 1.9f * row + .36f * Mathf.Min(0, side), sin = Mathf.Sin(bank.y), cos = Mathf.Cos(bank.y); side += (side < 0 ? -1 : 1) * e * 4.5f + Mathf.Sin(t * .3f + ph) * .12f - 2.6f; mats[n++] = Matrix4x4.TRS(LandView.ToWorld(bank.x + sin * on + cos * side, 1.10f + 1.15f * row + .22f * Mathf.Sin(ph), bank.z + cos * on - sin * side), rot, new Vector3(s * 2.5f, s * 1.64f, 1 + k % 4));
            }
            for (int a = 0; a < n; a += batch.Length)
            {
                int m = Mathf.Min(batch.Length, n - a);
                System.Array.Copy(mats, a, batch, 0, m);
                Draws.Instanced(quad, 0, mat, batch, m, null, UnityEngine.Rendering.ShadowCastingMode.Off, false);
            }
        }
    }
}
