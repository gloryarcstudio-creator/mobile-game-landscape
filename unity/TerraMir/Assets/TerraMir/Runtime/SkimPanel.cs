// Step U1290: «Пускать блинчики» (Core/Skimming, Core/Skimlife). One stands behind a child at the edge of the water. The finger draws back: a row of rings shows where the stone would touch, over the hand the stone rocks on an arc of beads; let go when it lies
// even and it hops on for a long time. Below the stones that were found so far; above what somebody wishes for.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Skimview : Yardview
    {
        public readonly Skimlife Life; public Skimview(LandView view) { Life = view.Skimlife; At = new Building { T = "", I = Life.Spot % view.Land.W, J = Life.Spot / view.Land.W, Done = true }; Times = "TerraMir.Skimtimes"; Hint = ""; Names = Goes = new string[0]; All = ""; Sides = new[] { Life.Turn }; Tilts = new[] { .1 }; }
        public override double[] Seen(int k) => new double[] { 0, .5, 0 }; public override float Wide(int k, bool upright) => 1.4f; public override string Name(int k) => Life.Title; public override string Says(int k) => Life.On ? Life.Play.Tells() : "";
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) if (a.F != null) yield return a.F; } public override void Watched(bool on) { Life.Watched = on; if (!on) Life.Stop(); }
    }

    public sealed partial class EarthTool
    {
        public const string SKIMS = "TerraMir.Skims"; static readonly string[] SKIMPICS = { "own_sk_s0", "own_sk_s1", "own_sk_s2", "own_sk_s3", "own_sk_s4", "own_sk_s5", "own_sk_s6", "own_sk_s7", "own_sk_s8", "own_sk_s9" }, SKIMGOALS = { "", "own_sk_bell", "own_sk_hoop", "own_sk_cask", "own_sk_flag" };
        readonly float[] skimGlass = new float[8]; float skimFrom, skimU, skimAt, skimSaid, skimFound; Vector2 skimPress; float skimFull; bool skimHeld; int skimCount, skimNew = -1; double skimX, skimY, skimZ; string skimLine = ""; Toyshelf skimPics; GUIStyle skimSmall, skimBig, skimMany;

        void PlaySkim()
        {
            var life = View.Skimlife; if (life == null || yard is Skimview && life.On) return; if (!life.Calls) { Toast("Нужен берег с видом на открытую воду", false, 3); return; } ClosePlace(); HushStroll(); selB = null; View.Picked = null; View.PickedKid = null; var book = Skimbook.Read(PlayerPrefs.GetString(SKIMS, ""));
            life.Greet = a => { if (a != null) SoundView.Now?.Greet(a.H != null ? a.H.K : View.Folk.People.IndexOf(a.F), a.H != null); }; if (!life.Start(book.Met, book.Best)) { Toast("Все сейчас заняты. Загляните чуть позже", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Skim); walker = null; walkerKid = null; beast = null; Draws.Mate = null; yard = new Skimview(View); life.Watched = true; yardNext = 0; campLand = 0; skimFrom = Time.unscaledTime; skimHeld = false; skimCount = 0; skimNew = -1; skimLine = ""; skimPics ??= new Toyshelf(0, 12); View.Lantern?.With(null, null, null); life.Ended = Skimmed;
            life.Counted = n => { skimCount = n; skimAt = Time.unscaledTime; life.Stone1(out skimX, out skimY, out skimZ); }; yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(SkimAlong, View.Open, yardSeat); Rig.Scope = _ => { }; Rig.Sudden();
        }
        void LeaveSkim() { if (!(yard is Skimview y)) return; y.Life.Ended = null; y.Life.Counted = null; y.Life.Stop(); skimHeld = false; Rig.Glass = null; Rig.Lensing = 0; Rig.Scope = null; }
        void SkimAlong(double[] at)
        {
            var life = View.Skimlife; if (life == null || !life.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); life.Eye(out double x, out double y, out double z, out double far, out double tilt, out double yaw); float e = 1 - Mathf.Exp(-(Time.unscaledTime - skimFrom) * 1.8f); var g = skimGlass;
            g[0] = (float)x; g[1] = (float)y; g[2] = (float)z; g[3] = (float)far; g[4] = (float)tilt - .10f * (1 - e); g[5] = (float)yaw; g[6] = (float)Skimlife.ANGLE; g[7] = (float)far - .24f; Rig.Lensing = .4f; Rig.Glass = g; yardSeat.Set(x, y, z, .4, y - .6, yaw, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0;
        }
        // a throw is over: into the book; a wave may have brought another stone
        void Skimmed(bool met)
        {
            var p = View.Skimlife.Play; var book = Skimbook.Read(PlayerPrefs.GetString(SKIMS, "")); int had = book.Throws == 0 ? 1 : Skimbook.Finds(book.Met); book.Throws++; book.Best = Mathf.Max(book.Best, p.Best); book.Met = p.Met; PlayerPrefs.SetString(SKIMS, book.Saved); PlayerPrefs.Save(); skimSaid = vernSince = Time.unscaledTime; skimLine = p.Answers(); int now = Skimbook.Finds(p.Met);
            if (now > had) { skimNew = now - 1; skimFound = Time.unscaledTime; SoundView.Now?.Sounds.Found(); } else if (met) SoundView.Now?.Sounds.Ok();
        }
        void Skimstyles(float u)
        {
            Vernstyles(u); if (skimSmall != null && skimU == u) return; skimU = u; skimSmall = new GUIStyle(bcardLine) { alignment = TextAnchor.MiddleCenter, wordWrap = false }; skimBig = new GUIStyle(skimSmall) { fontSize = Mathf.RoundToInt(40 * u), fontStyle = FontStyle.Bold }; skimBig.normal.textColor = Color.white; skimMany = new GUIStyle(skimSmall) { fontSize = Mathf.RoundToInt(22 * u), fontStyle = FontStyle.Bold };
        }

        void DrawSkim(float u, float left, float right, float top, float bottom)
        {
            var life = View.Skimlife; var e = Event.current; bool lays = e.type == EventType.Layout, paints = e.type == EventType.Repaint; if (life == null || !life.On) { if (lays) EndYard(); return; } var p = life.Play; Skimstyles(u); float since = Time.unscaledTime - skimFrom, s = 44 * u; if (since < UNVEILS && paints) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            Skimwish(life, u, left + 136 * u, right, top, paints); Skimstones(p, u, left, right - s - 8 * u, bottom, out float above); if (paints) { if (p.St == "wind") { Skimpath(p, life, u); Skimbeads(p, life, u); } Skimnumber(u); }
            if (paints) { string line = p.St is "rest" or "take" or "hold" && skimNew >= 0 && Time.unscaledTime - skimFound < 5 ? "Волна принесла новый камешек: " + Skimming.NAMES[skimNew] : p.St == "wind" ? p.Power < Skimming.FEEBLE ? "Тяните назад: чем дальше, тем сильнее бросок" : p.Lies ? "Ровно! Отпускайте!" : "Отпустите, когда камешек ляжет ровно" : p.St == "rest" && p.Record && p.Now.Count > 2 ? "Новый рекорд: " + p.Best + " " + Skimming.Times(p.Best) + "!" : p.St is "hold" or "take" ? p.Casts < 2 ? "Коснитесь воды и тяните палец назад, как рогатку" : Skimming.NAMES[p.Kind] : ""; if (line != "") { float w = skimSmall.CalcSize(new GUIContent(line)).x + 24 * u, h = 26 * u; var at = new Rect(right - w, above - h - 11 * u, w, h); IslandUI.Lay(at, box); GUI.Label(at, line, skimSmall); } }
            if (skimHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { skimHeld = false; if (life.Loose()) yardNext = 0; e.Use(); return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (life.Wind()) { skimHeld = true; skimPress = e.mousePosition; skimFull = Mathf.Clamp(bottom - skimPress.y - 4 * u, 80 * u, 150 * u); e.Use(); } } else if (skimHeld && e.type == EventType.MouseDrag) { Skimdraw(life, e.mousePosition, u); e.Use(); }
        }
        void Skimdraw(Skimlife life, Vector2 at, float u) { var d = at - skimPress; float back = Mathf.Max(0, d.y), pull = Mathf.Max(0, Mathf.Sqrt(back * back + d.x * d.x * .25f) - 8 * u) / (skimFull - 8 * u); life.Play.Draw(d.x / (back + 70 * u) * .62f, pull); }

        // where the stone would touch if it lay even: rings on the water, beads between them
        void Skimpath(Skimming p, Skimlife life, float u)
        {
            if (p.Power < Skimming.FEEBLE) return; var t = p.Cast(p.Kind, p.Aim, p.Power, 0, false); var was = GUI.color; int most = Mathf.Min(4, t.Path.Count); float until = (float)(t.Path[most - 1].At + t.Path[most - 1].T); for (float q = .05f; q < until; q += .045f) { if (!t.At(q, out double a, out double b, out double c)) break; life.World(a, b, c, out double x, out double y, out double z); var at = Wallpoint(x, y, z); float k = 1 - q / until, d = (2.2f + 2.6f * k) * u; GUI.color = new Color(1, .98f, .90f, .25f + .55f * k); GUI.DrawTexture(new Rect(at.x - d / 2, at.y - d / 2, d, d), Racedot, ScaleMode.StretchToFill, true); }
            for (int n = 0; n < most; n++) { var h = t.Path[n]; life.World(h.U, h.V, 0, out double x, out double y, out double z); var at = Wallpoint(x, y, z); life.World(h.U + .11, h.V, 0, out x, out y, out z); float w = Mathf.Max(4 * u, Mathf.Abs(Wallpoint(x, y, z).x - at.x)), k = 1 - n / 5f; GUI.color = new Color(1, .84f, .40f, .80f * k); GUI.DrawTexture(new Rect(at.x - w, at.y - w * .34f, 2 * w, w * .68f), Skimhalo, ScaleMode.StretchToFill, true); } GUI.color = was;
        }
        static Texture2D skimhalo; static Texture2D Skimhalo { get { if (skimhalo != null) return skimhalo; const int N = 64; var px = new Color32[N * N]; for (int k = 0; k < px.Length; k++) { float x = k % N - N / 2f + .5f, y = k / N - N / 2f + .5f, d = Mathf.Sqrt(x * x + y * y); px[k] = new Color(1, 1, 1, Mathf.Clamp01(N / 2f - .5f - d) * (.22f + .78f * Mathf.Clamp01(d - N * .36f))); } skimhalo = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; skimhalo.SetPixels32(px); skimhalo.Apply(false, true); return skimhalo; } }
        // the stone rocks over the hand: an arc of beads, the middle ones golden
        void Skimbeads(Skimming p, Skimlife life, float u)
        {
            if (!life.Stone1(out double x, out double y, out double z)) return; var at = Wallpoint(x, y, z); at.y -= 6 * u; at.x = Mathf.Max(at.x, 80 * u); const int N = 15; const float R = 62; var was = GUI.color; for (int k = 0; k < N; k++)
            {
                float q = k / (N - 1f) * 2 - 1, a = q * 1.05f; bool good = Mathf.Abs(q) <= (float)Skimming.EVEN + .09f; float d = (good ? 9 : 5.5f) * u; var c = at + new Vector2(Mathf.Sin(a), -Mathf.Cos(a)) * R * u; GUI.color = new Color(.16f, .10f, .05f, .45f); GUI.DrawTexture(new Rect(c.x - d / 2 - 1 * u, c.y - d / 2, d + 2 * u, d + 2 * u), Racedot, ScaleMode.StretchToFill, true); GUI.color = good ? p.Lies ? new Color(1, .86f, .30f) : new Color(.96f, .74f, .26f) : new Color(1, .97f, .88f, .9f); GUI.DrawTexture(new Rect(c.x - d / 2, c.y - d / 2, d, d), Racedot, ScaleMode.StretchToFill, true);
            }
            GUI.color = was; float turn = (float)p.Rock * 1.05f, size = (p.Lies ? 40 : 34) * u; var o = at + new Vector2(Mathf.Sin(turn), -Mathf.Cos(turn)) * R * u; if (skimPics.Of(SKIMPICS[p.Kind]) is Texture pic) GUI.DrawTexture(new Rect(o.x - size / 2, o.y - size / 2, size, size), pic, ScaleMode.ScaleToFit, true);
        }
        // the last hop that was counted, over its ring
        void Skimnumber(float u)
        {
            float q = (Time.unscaledTime - skimAt) / .85f; if (skimCount == 0 || q >= 1) return; var at = Wallpoint(skimX, skimY, skimZ); if (at.x < 0 || at.x > Screen.width) return; float big = q < .18f ? .6f + .5f * (q / .18f) : 1.1f - .1f * Mathf.Min(1, (q - .18f) / .2f), w = 90 * u, h = 52 * u; int was = skimBig.fontSize; var ink = GUI.color; skimBig.fontSize = Mathf.RoundToInt(38 * u * big); var r = new Rect(at.x - w / 2, at.y - h - (10 + 16 * q) * u, w, h); string n = skimCount.ToString(); float seen = Mathf.Clamp01((1 - q) * 2.5f);
            GUI.color = new Color(.10f, .22f, .26f, .55f * seen); foreach (var d in new[] { new Vector2(-1.5f, 0), new Vector2(1.5f, 0), new Vector2(0, -1.5f), new Vector2(0, 2.2f) }) GUI.Label(new Rect(r.x + d.x * u, r.y + d.y * u, w, h), n, skimBig); GUI.color = new Color(1, 1, 1, seen); GUI.Label(r, n, skimBig); GUI.color = ink; skimBig.fontSize = was;
        }
        // the stones: what was found can be picked
        void Skimstones(Skimming p, float u, float left, float right, float bottom, out float above)
        {
            var e = Event.current; float pad = 5 * u, mark = 92 * u, each = Mathf.Min(54 * u, (right - left - mark - 10 * u - 2 * pad) / Skimming.KINDS), high = each + 2 * pad; int open = Skimbook.Finds(p.Met); var best = new Rect(left, bottom - high, mark, high); drawn.Add(best); var bar = new Rect(left + mark + 8 * u, bottom - high, each * Skimming.KINDS + 2 * pad, high); drawn.Add(bar); above = bar.y;
            if (e.type == EventType.Repaint) { IslandUI.Lay(best, box); GUI.Label(new Rect(best.x, best.y + 7 * u, mark, 16 * u), "РЕКОРД", new GUIStyle(vernCaps) { alignment = TextAnchor.MiddleCenter }); GUI.Label(new Rect(best.x, best.y + 21 * u, mark, high - 27 * u), p.Best > 0 ? p.Best.ToString() : "–", skimMany); IslandUI.Lay(bar, box); }
            for (int k = 0; k < Skimming.KINDS; k++)
            {
                var r = new Rect(bar.x + pad + k * each, bar.y + pad, each, each); bool has = k < open, on = has && k == p.Kind; if (e.type == EventType.Repaint)
                {
                    var was = GUI.color; if (on) { GUI.color = new Color(1, .80f, .36f, .62f); GUI.DrawTexture(new Rect(r.x + 1 * u, r.y + 1 * u, r.width - 2 * u, r.height - 2 * u), Swatch(), ScaleMode.StretchToFill, true); GUI.color = was; }
                    if (has) { float fresh = k == skimNew ? Mathf.Clamp01(1 - (Time.unscaledTime - skimFound) / 1.2f) : 0, big = each * (on ? 1.02f : .88f) * (1 + .35f * Mathf.Sin(Mathf.PI * fresh)); if (skimPics.Of(SKIMPICS[k]) is Texture pic) GUI.DrawTexture(new Rect(r.center.x - big / 2, r.center.y - big / 2, big, big), pic, ScaleMode.ScaleToFit, true); } else { float d = each * .34f; GUI.color = new Color(.45f, .33f, .20f, .22f); GUI.DrawTexture(new Rect(r.center.x - d / 2, r.center.y - d / 2, d, d), Racedot, ScaleMode.StretchToFill, true); GUI.color = was; }
                }
                if (e.type == EventType.MouseDown && r.Contains(e.mousePosition)) { if (has) { if (p.Pick(k)) SoundView.Now?.Sounds.Tap(); } else { int more = Skimming.FOUNDAT[k] - p.Met; Toast("Этот камешек волна принесёт после исполненных просьб: ещё " + more, false, 3); } e.Use(); return; }
            }
        }
        // what somebody would like: the face, the words, what to throw at
        void Skimwish(Skimlife life, float u, float left, float right, float top, bool paints)
        {
            var p = life.Play; var a = life.Teller; if (p.Wish == null || a == null) return; bool met = p.Granted; string says = p.St == "rest" && p.T > .15 && skimLine != "" ? skimLine : met ? "Спасибо! Вот это бросок!" : p.Tells(); float pad = 8 * u, face = 46 * u, pic = 44 * u, tw = Mathf.Min(Mathf.Min(right - left, 430 * u) - face - pic - 4 * pad, bcardLine.CalcSize(new GUIContent(says)).x + 2 * u), lh = bcardLine.CalcHeight(new GUIContent(says), tw), h = Mathf.Max(face, lh + 15 * u) + 2 * pad, w = tw + face + pic + 4 * pad; var bar = new Rect(right - w, top, w, h); drawn.Add(bar); if (!paints) return;
            float q = Time.unscaledTime - skimSaid, beat = met && q < .6f ? 1 + .05f * Mathf.Sin(Mathf.PI * q / .6f) : 1; IslandUI.Lay(new Rect(bar.center.x - w * beat / 2, bar.center.y - h * beat / 2, w * beat, h * beat), box); Texture head = a.H != null ? Kidface(a.H) : Manface(a.F); if (head != null) GUI.DrawTexture(new Rect(bar.x + pad, bar.y + (h - face) / 2, face, face), head, ScaleMode.ScaleToFit, true);
            float x = bar.x + 2 * pad + face, ty = bar.y + (h - lh - 15 * u) / 2; GUI.Label(new Rect(x, ty - 1 * u, tw, 14 * u), life.Called(a).ToUpper(), vernCaps); GUI.Label(new Rect(x, ty + 14 * u, tw, lh), says, bcardLine); var at = new Rect(bar.xMax - pad - pic, bar.y + (h - pic) / 2, pic, pic);
            if (p.Wish.Kind == Skimming.COUNT) { var was = GUI.color; GUI.color = new Color(.10f, .44f, .46f); GUI.DrawTexture(new Rect(at.x + 2 * u, at.y + 2 * u, pic - 4 * u, pic - 4 * u), Racedot, ScaleMode.StretchToFill, true); GUI.color = was; var ink = skimMany.normal.textColor; skimMany.normal.textColor = new Color(1, .97f, .88f); GUI.Label(at, p.Wish.Many.ToString(), skimMany); skimMany.normal.textColor = ink; } else if (skimPics.Of(SKIMGOALS[p.Wish.Kind]) is Texture t) GUI.DrawTexture(at, t, ScaleMode.ScaleToFit, true); if (met) Glyph(new Rect(at.xMax - 15 * u, at.yMax - 15 * u, 18 * u, 18 * u), "tick");
        }
    }
}
