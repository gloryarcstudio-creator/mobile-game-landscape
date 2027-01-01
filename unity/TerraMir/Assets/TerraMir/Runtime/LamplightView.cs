// Gathers the lamps that burn in the evening and hands their light (Core/Lamplight, step U792) to the shaders as one small map: lanterns, doors and windows, the huts' lanterns, the fires, the lights of the squares,
// of the feast and of the monuments. On: the pale discs of the page's evening are not drawn.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class LamplightView : MonoBehaviour
    {
        public LandView View; public static bool On { get; private set; }
        static readonly int MapId = Shader.PropertyToID("_LampMap"), RoomId = Shader.PropertyToID("_LampRoom"), HandId = Shader.PropertyToID("_LampHand"), HandFarId = Shader.PropertyToID("_LampHandFar");
        const float OFTEN = .15f; readonly List<Vector3> fires = new List<Vector3>();
        Lamplight light; Texture2D map; float wait; bool lit; readonly List<(long, Lamplight.Source)> want = new List<(long, Lamplight.Source)>(); readonly List<double[]> huts = new List<double[]>(), nooks = new List<double[]>(); readonly List<(double x, double y, double z, double far, double power)> more = new List<(double x, double y, double z, double far, double power)>(); HeadlandGarden garden;

        void OnDisable() { On = false; Shader.SetGlobalVector(RoomId, Vector4.zero); }
        void OnDestroy() { if (map != null) Destroy(map); }

        // step U797: what of it is a flame or a pane that the sea can mirror (GlimmerView), and the lanterns of the harbour (EveningView draws their shine)
        public readonly List<GlimmerView.Flame> Flames = new List<GlimmerView.Flame>(); public static readonly List<Quayside.Light> Quay = new List<Quayside.Light>(); readonly List<Quayside.Light> panes = new List<Quayside.Light>(); BuildingView harbour; SiteView sites;
        void Add(int kind, long k, double x, double y, double z, double far, double power) => want.Add((kind * 1000000L + k, new Lamplight.Source(x, y, z, far, power)));
        void Mirror(long name, double x, double y, double z, double power, double nx = 0, double nz = 0, int own = 0) => Flames.Add(new GlimmerView.Flame { Own = own, Name = name, X = (float)x, Y = (float)y, Z = (float)z, Power = (float)power, Nx = (float)nx, Nz = (float)nz });
        void Harbour()
        {
            Quay.Clear(); panes.Clear(); if (harbour == null) harbour = View.GetComponent<BuildingView>(); if (sites == null) sites = View.GetComponent<SiteView>(); if (harbour != null) harbour.Lights(panes); if (sites != null) sites.Lanterns(panes); double eve = EveningView.Eve;
            for (int k = 0; k < panes.Count; k++)
            {
                var l = panes[k]; long name = 10 * 1000000L + k; if (l.Kind == Quayside.LANTERN) { Quay.Add(l); Add(10, k, l.X, l.Y, l.Z, 2.9, 1); Mirror(name, l.X, l.Y, l.Z, 1.1); continue; }
                double turn = .12 + Quayside.Turn(l.X, l.Y, l.Z) * .5, on = System.Math.Max(0, System.Math.Min(1, (eve - turn) / .18)); if (on <= 0) continue; Add(10, k, l.X + l.Nx * .30, l.Y, l.Z + l.Nz * .30, 1.4, .38 * on); Mirror(name, l.X, l.Y, l.Z, .55 * on, l.Nx, l.Nz);
            }
        }

        void Gather()
        {
            want.Clear(); fires.Clear(); Flames.Clear(); Harbour(); var land = View.Land; int lifted = View.Decor != null ? View.Decor.Lifted : -1;
            foreach (var l in Evening.Lamps(land, lifted)) Add(1, (long)l[4], l[0], l[1], l[2], 2.7, 1.05 * (View.LampLighter != null ? View.LampLighter.Glow((int)l[4]) : 1));
            if (View.Decor != null && View.Folk != null) { Nooks.Lamps(land, View.Decor, View.Folk, View.Lands.Hidden, EveningView.Eve, nooks); if (View.Oven != null && View.Smithy != null) Nooks.Hearths(land, View.Decor, View.Folk, View.Lands.Hidden, EveningView.Eve, View.Oven.Heat, c => View.Smithy.AnvS.TryGetValue(c, out var a) ? a.Heat : 0, nooks); for (int k = 0; k < nooks.Count; k++) Add(11, k, nooks[k][0], nooks[k][1], nooks[k][2], 2.1, .95 * nooks[k][3]); }      // step U1022
            for (int k = 0; k < want.Count; k++) if (want[k].Item1 / 1000000L == 1) Mirror(want[k].Item1, want[k].Item2.X, want[k].Item2.Y, want[k].Item2.Z, want[k].Item2.Power);
            var eve = EveningView.Lights; if (eve != null)
            {
                for (int k = 0; k < eve.Doors.Count; k++) { var d = eve.Doors[k]; Add(2, (long)(d[0] * 10) * 2000 + (long)(d[2] * 10), d[0], d[1] + .45, d[2], 1.6, .60); }
                for (int k = 0; k < eve.Windows.Count; k++) { var w = eve.Windows[k]; double a = eve.WinTurn[k]; long at = (long)(w[0] * 10) * 2000 + (long)(w[2] * 10); Add(3, at, w[0] + System.Math.Sin(a) * .30, w[1], w[2] + System.Math.Cos(a) * .30, 1.25, .34); Mirror(3 * 1000000L + at, w[0], w[1], w[2], .5, System.Math.Sin(a), System.Math.Cos(a)); }
            }
            NightLights.Huts(land, View.Lands, huts); for (int k = 0; k < huts.Count; k++) { Add(4, k, huts[k][0], huts[k][1], huts[k][2], 2.2, .9); Mirror(4 * 1000000L + k, huts[k][0], huts[k][1], huts[k][2], .8); }
            if (View.Folk != null && View.FirePits != null) foreach (int c in View.Folk.FireCells())
            {
                if (View.Lands.Hidden(c) || !View.FirePits.K.TryGetValue(c, out double v) || v < .05) continue; int i = c % land.W, j = c / land.W; Add(5, c, i + .5 + TerraMath.Wdx(i + .5, j + .5), land.CurY[c] + .45, j + .5 + TerraMath.Wdz(i + .5, j + .5), 3.4, 1.15 * System.Math.Min(1, v));
            }
            foreach (var b in View.Sites.List)
            {
                if (b.T == "fort" && b.Done && !b.Ruin && !View.Lands.Hidden(land.Idx(b.I, b.J)))      // step U794: the fire on its great tower (Core/Garrison)
                {
                    var o = Evening.Origin(land, b.I, b.J); double x = o[0] + Garrison.FIRE[0], y = o[1] + Garrison.FIRE[1], z = o[2] + Garrison.FIRE[2]; Add(9, land.Idx(b.I, b.J), x, y + .3, z, 3.6, 1); fires.Add(LandView.ToWorld(x, y, z));
                }
                if (!b.Done || b.Ruin || View.Lands.Hidden(land.Idx(b.I, b.J)) || !Festivities.Glows(b.T, out double high, out double far, out double power)) continue;
                var at = Evening.Origin(land, b.I, b.J); Add(6, land.Idx(b.I, b.J), at[0], at[1] + high, at[2], far, power);
            }
            for (int n = 0; n < View.Scenes.Count; n++)
            {
                var all = View.Scenes[n].Lights; for (int k = 0; k < all.Count; k++) { var l = all[k]; if (!l.On || l.Power <= 0) continue; if (!l.Walks && l.Far > 0) Add(8, n * 1000 + k, l.X, l.Y + (l.Flat ? .45 : .05), l.Z, l.Far, l.Power); if (!l.Flat) Mirror(8 * 1000000L + n * 1000 + k, l.X, l.Y, l.Z, l.Power, l.Nx, l.Nz, l.Own ? l.Colour : 0); }
            }
            if (garden == null) garden = View.GetComponent<HeadlandGarden>(); if (garden == null) return; garden.Lights(more); foreach (var (x, y, z, far, power) in more) Add(7, (long)(x * 4) * 2000 + (long)(z * 4), x, y, z, far, power);
        }

        // the lamp that somebody carries, the nearest to the middle of the picture: it goes where they go, so it is not in the map
        void Hand()
        {
            ResidentScene.Light best = null; double near = 1e9; var rig = Camera.main; if (rig != null)
            {
                var eye = rig.transform.position; var look = rig.transform.forward; float down = look.y < -.05f ? (float)(1.5 - eye.y) / look.y : 0; Vector3 mid = eye + look * down;
                foreach (var scene in View.Scenes) foreach (var l in scene.Lights) if (l.On && l.Walks && l.Power > 0) { double d = (l.X - mid.x) * (l.X - mid.x) + (-l.Z - mid.z) * (-l.Z - mid.z); if (l.Meant) d -= 1e6; if (d < near) { near = d; best = l; } }
                if (View.Lantern != null && View.Lantern.Glow.On) best = View.Lantern.Glow;      // step U973: on a walk it is that of the companion
                if (sites != null && sites.RoomLamp() is ResidentScene.Light home) best = home;      // step U1187: in the house that is looked into
            }
            var at = best == null ? Vector3.zero : LandView.ToWorld(best.X, best.Y, best.Z); Shader.SetGlobalVector(HandId, new Vector4(at.x, at.y, at.z, best == null ? 0 : (float)best.Power)); Shader.SetGlobalVector(HandFarId, new Vector4(best == null ? 1 : 1f / (float)(best.Far * best.Far), 0, 0, 0));
        }

        void LateUpdate()
        {
            if (View == null || View.Sites == null || View.Land == null || View.Land.ArtRevision < 455) return; double eve = EveningView.Eve;
            if (!Evening.LightsOn(eve)) { if (lit) { lit = false; light?.Clear(); Shader.SetGlobalVector(RoomId, Vector4.zero); } On = map != null; return; }
            if (light == null)
            {
                light = new Lamplight(View.Land.W, View.Land.H); map = new Texture2D(light.W, light.H, TextureFormat.RGBA32, false, true) { name = "Lamplight", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; Shader.SetGlobalTexture(MapId, map); wait = 0;
            }
            On = true; if ((wait -= Time.deltaTime) <= 0) { Gather(); if (light.Follow(want, OFTEN - wait, !lit)) { map.LoadRawTextureData(light.Map); map.Apply(false); } wait = OFTEN; lit = true; }
            float seen = Mathf.Min(1, (float)eve * 1.6f); if (Draws.Flames != null) foreach (var foot in fires) Draws.Flames.Burn(foot, .40f * seen, .46f * seen);
            Hand(); Shader.SetGlobalVector(RoomId, new Vector4(1f / View.Land.W, 1f / View.Land.H, (float)(Mathf.Min(1, (float)eve * 1.25f) * Evening.Flicker(Time.time)), 0));
        }
    }
}
