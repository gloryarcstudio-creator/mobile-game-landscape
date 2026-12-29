// Step U1088: dust round a building that has just been finished and golden stars over it (Core/Ovation). What was finished behind a sheet, or while the camera was still on its way, waits until it can be seen.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class OvationView : MonoBehaviour
    {
        public LandView View; public CameraRig Rig; public SmokeView Smoke; public SiteView Sites; public System.Func<bool> Waits;
        sealed class Show { public Building Of; public float T; public bool Stars; }
        readonly List<Show> shows = new List<Show>(); const int MOST = 4;
        Mesh star; Material mat; MaterialPropertyBlock props; readonly Matrix4x4[] at = new Matrix4x4[MOST * Ovation.STARS]; readonly Vector4[] tint = new Vector4[MOST * Ovation.STARS]; Vector4[] cols; Color dust;

        void Start()
        {
            if (View.Land.ArtRevision < 455 || !View.Sites.Campaign.Active) { enabled = false; return; }
            View.Sites.Finished += b => Begin(b); View.Sites.Moved += (was, now) => Begin(now, false); known = View.Sites.List.Count;
        }
        public void Begin(Building b, bool stars = true) { if (b == null || b.Ruin) return; shows.RemoveAll(s => s.Of == b); if (shows.Count >= MOST) shows.RemoveAt(0); shows.Add(new Show { Of = b, T = 0, Stars = stars }); }

        // step U1089: where a building is laid out, or set down at another place, the dust rolls out too, without the stars
        int known = -1;
        void Laid()
        {
            var all = View.Sites.List; if (known == all.Count) return; if (known >= 0 && all.Count == known + 1 && !all[known].Done) Begin(all[known], false); known = all.Count;
        }

        void Prepare()
        {
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; star = HeadlandArt.Shape("star of a finished house", gamma, (p, n, c, t) => { Ovation.Shape(p, n, c, t); return true; });
            mat = new Material(Shader.Find("TerraMir/Person")) { enableInstancing = true }; props = new MaterialPropertyBlock(); cols = new Vector4[Ovation.STARS];
            for (int k = 0; k < cols.Length; k++) { var c = Evening.Lin(Ovation.Colour(k)); cols[k] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1); }
            var d = Evening.Lin(0xe9dcc0); dust = new Color((float)d[0], (float)d[1], (float)d[2]);
        }

        void LateUpdate()
        {
            Laid(); if (shows.Count == 0 || Rig != null && Rig.Arriving > 0 || Waits != null && Waits()) return; float dt = Mathf.Min(Time.deltaTime, .05f); int n = 0; if (star == null) Prepare();
            for (int i = shows.Count - 1; i >= 0; i--)
            {
                var s = shows[i]; s.T += dt; if (s.T >= Ovation.LASTS || !View.Sites.List.Contains(s.Of)) { shows.RemoveAt(i); continue; }
                if (!Sites.Above(s.Of, out var top) || !Sites.Reach(s.Of, out float hx, out float hz)) { s.T -= dt; continue; }
                double x = s.Of.I + 1, z = s.Of.J + 1; x += TerraMath.Wdx(x, z); z += TerraMath.Wdz(s.Of.I + 1, z); double y = System.Math.Max(View.Land.StandY(s.Of.I + 1, s.Of.J + 1), LandShape.WATER), high = System.Math.Max(.6, top.y - y);
                if (Smoke != null) for (int k = 0; k < Ovation.DUST; k++) if (Ovation.Dust(k, s.T, hx, hz, out double dx, out double dy, out double dz, out double r, out double part)) Smoke.Soft(x + dx, y + dy, z + dz, r, part, dust, .75f, k + 1);
                float far = Rig != null ? Mathf.Clamp(Rig.dist / 18, .8f, 1.9f) : 1;      // from high above they would be dots
                if (s.Stars) for (int k = 0; k < Ovation.STARS && n < at.Length; k++)
                    if (Ovation.Star(k, s.T, hx, hz, high, out double sx, out double sy, out double sz, out double size, out double turn))
                    { at[n] = Matrix4x4.TRS(LandView.ToWorld(x + sx, y + sy, z + sz), Quaternion.Euler((float)turn * 31, (float)turn * 57, (float)turn * 23), Vector3.one * (float)size * (k % 2 == 0 ? .165f : .120f) * far); tint[n++] = cols[k]; }
            }
            if (n > 0) { props.SetVectorArray("_Color", tint); Draws.Instanced(star, 0, mat, at, n, props, ShadowCastingMode.Off, false); }
        }
    }
}
