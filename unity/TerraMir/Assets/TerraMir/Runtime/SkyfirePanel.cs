// Step U1271: «Салют над заливом» (Core/Skyfire, Core/Skyfirelife). One looks over the heads of the neighbours on the shore to the raft and into the evening sky; at the left the shells, at the right the colours, and where the finger touches the sky
// a rocket opens. Above it is said what somebody wishes for. It is evening as long as one is there, whatever the hour.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Fireview : Yardview
    {
        public readonly Skyfirelife Life; public Fireview(LandView view)
        {
            Life = view.Skyfirelife; At = new Building { T = "", I = Life.Spot % view.Land.W, J = Life.Spot / view.Land.W, Done = true }; Times = "TerraMir.Firetimes"; Hint = "Выберите заряд и коснитесь неба"; Names = Goes = new string[0]; All = ""; Sides = new[] { Life.Heading }; Tilts = new[] { .1 };
        }
        public override double[] Seen(int k) => new double[] { 0, .5, 0 }; public override float Wide(int k, bool upright) => 1.7f; public override string Name(int k) => Life.Title; public override string Says(int k) => Life.On ? Life.Play.Tells() : "";
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) if (a.F != null) yield return a.F; } public override void Watched(bool on) { Life.Watched = on; if (!on) Life.Stop(); }
    }

    public sealed partial class EarthTool
    {
        public const string SKYFIRE = "TerraMir.Skyfire"; const double FIREHOUR = .95; static readonly float[] FIREIN = { 1.6f, .28f }; readonly float[] fireGlass = new float[8]; float fireFrom, fireSaid; int fireKind, fireTint; string fireShow = ""; readonly Firepics firePics = new Firepics();
        Skybook Firebook => Skybook.Read(PlayerPrefs.GetString(SKYFIRE, "")); void KeepFire(System.Action<Skybook> with) { var b = Firebook; with(b); PlayerPrefs.SetString(SKYFIRE, b.Saved); PlayerPrefs.Save(); }

        void PlaySkyfire()
        {
            var life = View.Skyfirelife; if (life == null) return; if (yard is Fireview && life.On) { life.Start(Firebook.Evenings); fireSaid = Time.unscaledTime; fireKind = Mathf.Max(0, life.Play.Fresh); return; }
            if (!life.Calls) { Toast("Нужен берег с видом на открытую воду", false, 3); return; } ClosePlace(); HushStroll(); selB = null; View.Picked = null; View.PickedKid = null; if (!life.Start(Firebook.Evenings)) { Toast("Все жители сейчас заняты. Загляните чуть позже", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Skyfire); walker = null; walkerKid = null; beast = null; Draws.Mate = null; yard = new Fireview(View); life.Watched = true; yardNext = 0; campLand = 0; fireFrom = fireSaid = Time.unscaledTime; fireKind = Mathf.Max(0, life.Play.Fresh); fireTint = 0; fireShow = ""; View.Lantern?.With(null, null, null); life.Opened = Firesmoke;
            yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(FireAlong, View.Open, yardSeat); Rig.Scope = _ => { }; Rig.Sudden();
        }
        void LeaveSkyfire() { if (!(yard is Fireview y)) return; if (y.Life.On && y.Life.Play.Fired > 0) { int rockets = y.Life.Play.Fired, wishes = y.Life.Play.Granted; bool over = y.Life.Play.St == "done"; if (!over) KeepFire(b => { b.Rockets += rockets; b.Wishes += wishes; }); } y.Life.Opened = null; y.Life.Stop(); Rig.Glass = null; Rig.Lensing = 0; Rig.Scope = null; if (!View.Photo) EveningView.Hold = -1; smokes.Clear(); }
        void FireAlong(double[] at)
        {
            var life = View.Skyfirelife; if (life == null || !life.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); if (!View.Photo && EveningView.Hold != FIREHOUR) EveningView.Hold = FIREHOUR; life.Eye(out double x, out double y, out double z, out double far, out double tilt, out double yaw); float since = Time.unscaledTime - fireFrom, e = 1 - Mathf.Exp(-since * 1.5f); var g = fireGlass;
            g[0] = (float)x; g[1] = (float)y; g[2] = (float)z; g[3] = (float)far; g[4] = (float)tilt + .16f * (1 - e); g[5] = (float)yaw; g[6] = 56; g[7] = (float)far - .24f; Rig.Lensing = .4f; Rig.Glass = g; yardSeat.Set(x, y, z, .4, y - .6, yaw, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0; Smokes(dt);
        }

        // ---- the smoke that stays where a shell has opened, and over the tube
        struct Smoke1 { public double X, Y, Z; public float T, Long, Size; public int N; } readonly List<Smoke1> smokes = new List<Smoke1>(); int smokeN;
        void Firesmoke(Skyfire.Shot s) { var g = View.Skyfirelife.Glows; if (g.Count == 0) return; var at = g[g.Count - 1]; for (int k = 0; k < 3 && smokes.Count < 60; k++) { smokeN++; float a = smokeN * 2.4f; smokes.Add(new Smoke1 { X = at.X + .5 * Mathf.Cos(a), Y = at.Y + .35 * Mathf.Sin(a * 1.7f), Z = at.Z + .5 * Mathf.Sin(a), T = -.35f - .1f * k, Long = 5.5f + k, Size = .42f + .10f * k, N = smokeN }); } }
        void Smokes(float dt) { for (int k = smokes.Count - 1; k >= 0; k--) { var s = smokes[k]; s.T += dt; if (s.T > s.Long) { smokes.RemoveAt(k); continue; } smokes[k] = s; if (s.T <= 0) continue; float p = s.T / s.Long; Draws.Puffs?.Soft(s.X + .22 * s.T, s.Y - .05 * s.T, s.Z + .08 * s.T, s.Size + .7f * p, p, new Color(.11f, .13f, .25f), .09f, s.N); } }

        // the finger on the sky
        bool Skytouch(Vector2 at) { var life = View.Skyfirelife; var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); return life.Aim(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z, out double u, out double y) && life.Play.Fire(fireKind, fireTint, u, y); }

        void DrawSkyfire(float u, float left, float right, float top, float bottom)
        {
            var life = View.Skyfirelife; var e = Event.current; bool lays = e.type == EventType.Layout, paints = e.type == EventType.Repaint; if (life == null || !life.On) { if (lays) EndYard(); return; } var p = life.Play; float since = Time.unscaledTime - fireFrom; if (since < FIREIN[0] && paints) { var was = GUI.color; Veil(Mathf.Clamp01((FIREIN[0] - since) / (FIREIN[0] - FIREIN[1]))); GUI.color = was; }
            float s = 44 * u; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } CardStyles(u); JournalStyles(u); Aim(u); string now = p.St + p.Granted + p.Wish; if (lays && now != fireShow) { if (p.St == "done" && fireShow.StartsWith("finale")) { int rockets = p.Fired, wishes = p.Granted; KeepFire(b => { b.Evenings++; b.Rockets += rockets; b.Wishes += wishes; }); SoundView.Now?.Sounds.Fanfare(); } fireShow = now; fireSaid = Time.unscaledTime; }
            if (p.St != "finale") { DrawShells(p, u, left, bottom); DrawDyes(p, u, right, bottom - s - 12 * u); }
            float mid = (left + right) * .5f; if (p.St == "last") { float w = 230 * u, beat = 1 + .02f * Mathf.Sin(Time.unscaledTime * 4); if (Key(new Rect(mid - w * beat * .5f, bottom - 52 * u, w * beat, 50 * u), "play", "Большой финал", true, true, true)) { p.Finale(); SoundView.Now?.Sounds.Fanfare(); return; } }
            else if (p.St == "done") { float w = 190 * u; if (Key(new Rect(mid - w * .5f, bottom - s, w, s), "again", "Ещё салют", true, true, true)) { SoundView.Now?.Sounds.Tap(); PlaySkyfire(); return; } }
            DrawWish(life, u, left + 136 * u, right, top, paints);
            if (e.type == EventType.MouseDown && p.St != "finale") { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (Skytouch(e.mousePosition)) e.Use(); }
        }
        // the shells: two columns in the left corner
        void DrawShells(Skyfire p, float u, float left, float bottom)
        {
            float s = 46 * u, gap = 5 * u; int rows = (p.Open + 1) / 2; for (int k = 0; k < p.Open; k++)
            {
                var r = new Rect(left + k % 2 * (s + gap), bottom - (rows - k / 2) * (s + gap) + gap, s, s); drawn.Add(r); bool on = k == fireKind; if (Event.current.type == EventType.Repaint) { Ringed(r, on, u); GUI.DrawTexture(r, firePics.Of(k, k == 1 ? Skyfire.GOLD : fireTint)); } if (GUI.Button(r, new GUIContent("", Skyfire.NAMES[k]), GUIStyle.none)) { fireKind = k; SoundView.Now?.Sounds.Tap(); }
            }
        }
        void DrawDyes(Skyfire p, float u, float right, float bottom)
        {
            float s = 32 * u, gap = 6 * u; int n = Salute.Cols.Length; for (int k = 0; k < n; k++)
            {
                var r = new Rect(right - s - 6 * u, bottom - (n - k) * (s + gap) + gap, s, s); drawn.Add(r); bool on = k == (fireKind == 1 ? Skyfire.GOLD : fireTint), may = fireKind != 1; if (Event.current.type == EventType.Repaint) { var was = GUI.color; Ringed(r, on, u); int hex = Salute.Cols[k]; GUI.color = new Color((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f, was.a * (may || on ? 1 : .35f)); GUI.DrawTexture(r, Swatch()); GUI.color = was; }
                if (GUI.Button(r, new GUIContent("", Skyfire.COLOURS[k]), GUIStyle.none) && may) { fireTint = k; SoundView.Now?.Sounds.Tap(); }
            }
        }
        // a round edge: of cream, and of gold round what is chosen
        void Ringed(Rect r, bool on, float u) { var was = GUI.color; float w = on ? 4.5f * u : 2.2f * u; GUI.color = on ? new Color(1, .80f, .30f, was.a) : new Color(.98f, .94f, .84f, was.a * .85f); GUI.DrawTexture(new Rect(r.x - w, r.y - w, r.width + 2 * w, r.height + 2 * w), Swatch()); GUI.color = was; }
        // what somebody wishes for: the picture of it, who it is, the words, and a light for every wish that has come true
        void DrawWish(Skyfirelife life, float u, float left, float right, float top, bool paints)
        {
            var p = life.Play; if (!paints) return; bool asks = p.Asking; string who = asks ? life.Wisher : p.St == "done" ? "Салют окончен" : life.Title, words = asks && p.Fired == 0 && Time.unscaledTime - fireSaid > 5 ? yard.Hint : p.Tells(); float pad = 8 * u, pic = asks ? 40 * u : 0, h = 54 * u, dots = Skyfire.WISHES * 13 * u, text = Mathf.Max(aimName.CalcSize(new GUIContent(who)).x + dots + 10 * u, bcardLine.CalcSize(new GUIContent(words)).x), w = Mathf.Min(right - left, text + 2 * pad + (pic > 0 ? pic + 8 * u : 0) + 4 * u);
            var bar = new Rect(left + Mathf.Max(0, (right - 136 * u - left - w) * .5f), top, w, h); drawn.Add(bar); IslandUI.Lay(bar, box); float x = bar.x + pad; if (asks) { var r = new Rect(x, bar.y + 7 * u, pic, pic); GUI.DrawTexture(r, firePics.Of(p.Wish, p.Wish == 1 ? Skyfire.GOLD : p.Dye)); x += pic + 8 * u; } float room = bar.xMax - pad - x;
            GUI.Label(new Rect(x, bar.y + 5 * u, room, 24 * u), who, aimName); bool wrap = bcardLine.wordWrap; bcardLine.wordWrap = false; int size = Lettering.Fit(bcardLine, words, room, .7f); GUI.Label(new Rect(x, bar.y + 27 * u, room, 22 * u), words, bcardLine); bcardLine.fontSize = size; bcardLine.wordWrap = wrap;
            var was = GUI.color; for (int k = 0; k < Skyfire.WISHES; k++) { bool lit = k < p.Granted; float d = lit ? 10 * u : 7 * u, at = bar.xMax - pad - dots + (k + .5f) * 13 * u; GUI.color = lit ? new Color(.95f, .66f, .16f, was.a) : new Color(.45f, .36f, .24f, .35f * was.a); GUI.DrawTexture(new Rect(at - d * .5f, bar.y + 16 * u - d * .5f, d, d), Swatch()); } GUI.color = was;
        }
    }

    // small round pictures of the shells in the evening sky, painted once each; tint −1: any colour
    public sealed class Firepics
    {
        public const int UNLIT = -2; const int SIDE = 128; readonly Dictionary<int, Texture2D> made = new Dictionary<int, Texture2D>();
        public Texture2D Of(int kind, int tint)
        {
            int key = kind * 10 + tint + 2; bool unlit = tint == UNLIT; if (made.TryGetValue(key, out var t) && t != null) return t; var c = new float[SIDE * SIDE * 3]; float half = SIDE * .5f; for (int y = 0; y < SIDE; y++) for (int x = 0; x < SIDE; x++) { float v = (float)y / SIDE; int o = (y * SIDE + x) * 3; c[o] = .145f - .075f * v + .03f; c[o + 1] = .20f - .11f * v + .02f; c[o + 2] = .42f - .18f * v; }
            if (unlit) for (int q = 0; q < c.Length; q++) c[q] *= .55f; int hex = unlit ? 0x3c4660 : tint < 0 ? 0xfff0cf : Salute.Cols[tint], other = unlit ? 0x333c54 : tint < 0 ? 0xffd166 : Salute.Cols[(tint + 1 + kind) % Salute.Cols.Length]; void Dot(double px, double py, int of, float r = 3.4f, float k = 1)
            {
                float cx = half + (float)px * half * .74f, cy = half + (float)py * half * .74f, far = r * 2.6f; float cr = (of >> 16 & 255) / 255f, cg = (of >> 8 & 255) / 255f, cb = (of & 255) / 255f; for (int y = Mathf.Max(0, (int)(cy - far)); y <= Mathf.Min(SIDE - 1, (int)(cy + far) + 1); y++) for (int x = Mathf.Max(0, (int)(cx - far)); x <= Mathf.Min(SIDE - 1, (int)(cx + far) + 1); x++) { float d = Mathf.Sqrt((x + .5f - cx) * (x + .5f - cx) + (y + .5f - cy) * (y + .5f - cy)) / r, a = k * Mathf.Clamp01(1.15f - d), b = k * .34f * Mathf.Exp(-d * d * .55f); int o = (y * SIDE + x) * 3; c[o] += (cr - c[o]) * a + cr * b * (1 - a); c[o + 1] += (cg - c[o + 1]) * a + cg * b * (1 - a); c[o + 2] += (cb - c[o + 2]) * a + cb * b * (1 - a); }
            }
            void Arc(double w, double reach, double rise, double falls, int of, float r) { for (int k = 1; k <= 11; k++) { double q = k / 11.0; Dot(System.Math.Cos(w) * reach * q, System.Math.Sin(w) * rise * q - falls * q * q + .12, of, r * (float)(.45 + .55 * q), .35f + .65f * (float)q); } }
            switch (kind)
            {
                case 0: for (int ring = 0; ring < 4; ring++) { int n = 20 - 5 * ring; double r = .98 - .27 * ring; for (int k = 0; k < n; k++) Dot(r * System.Math.Cos(6.2832 * (k + .5 * ring) / n), r * System.Math.Sin(6.2832 * (k + .5 * ring) / n), ring < 2 ? hex : other, 3.6f); } break;
                case 1: for (int k = 0; k < 9; k++) { double w = .10 + k * (System.Math.PI - .2) / 8; Arc(w, .92, .95, 1.25, hex, 3.0f); } break;
                case 2: for (int k = 0; k < 30; k++) { double w = 6.2832 * k / 30, x = System.Math.Cos(w), y = .46 * System.Math.Sin(w); Dot(x * .94 - y * .34, y * .94 + x * .34, hex, 3.6f); } for (int k = 0; k < 7; k++) Dot(.24 * System.Math.Cos(.9 * k), .24 * System.Math.Sin(.9 * k) * (k == 0 ? 0 : 1), other, 3.2f); break;
                case 3: for (int k = 0; k < 26; k++) { double r = .22 + .80 * ((k * 37 % 26) / 25.0), w = k * 2.39996; Dot(r * System.Math.Cos(w), r * System.Math.Sin(w), hex, 2.6f); for (int q = 0; q < 4; q++) Dot(r * System.Math.Cos(w) + .085 * System.Math.Cos(1.57 * q + k), r * System.Math.Sin(w) + .085 * System.Math.Sin(1.57 * q + k), unlit ? 0x333c54 : 0xffe9b0, 1.5f, .9f); } break;
                case 4: for (int k = 0; k < 7; k++) { double w = .05 + k * (System.Math.PI - .1) / 6; Arc(w, 1.0, 1.05, .75, hex, 5.0f); } for (int k = 1; k < 8; k++) Dot(0, .10 - .15 * k, 0xffc45a, 2.2f, .8f); break;
                default: foreach (var d in Salute.Drawn(Skyfire.SHELLS[kind])) Dot(d[0] * .84, d[1] * .84, d[2] > 0 ? other : hex, 3.3f); break;
            }
            t = new Texture2D(SIDE, SIDE, TextureFormat.RGBA32, true) { name = "Shell " + kind, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; var px1 = new Color32[SIDE * SIDE]; for (int y = 0; y < SIDE; y++) for (int x = 0; x < SIDE; x++) { float d = Mathf.Sqrt((x + .5f - half) * (x + .5f - half) + (y + .5f - half) * (y + .5f - half)); int o = (y * SIDE + x) * 3; px1[y * SIDE + x] = new Color32((byte)(255 * Mathf.Clamp01(c[o])), (byte)(255 * Mathf.Clamp01(c[o + 1])), (byte)(255 * Mathf.Clamp01(c[o + 2])), (byte)(255 * Mathf.Clamp01(half - d))); }
            t.SetPixels32(px1); t.Apply(true, false); made[key] = t; return t;
        }
        public void Destroy() { foreach (var t in made.Values) if (t != null) Object.Destroy(t); made.Clear(); }
    }
}
