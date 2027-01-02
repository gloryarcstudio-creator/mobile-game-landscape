// Step U1277: «На маяке» (scene: Core/Beaconlife, rules: Core/Beaconing, the light itself: Runtime/BeaconView). One looks over the head of the lighthouse out to the evening sea. The beam goes to where the finger lies on the water; a key covers the lamp for a moment, to
// answer a ship with as many flashes as it gave. Above a ship that asks stand its flashes and the answer; above one that has lost the light, a horn. In the end a card tells who has come home. Nothing is paid for it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Beaconview : Yardview
    {
        readonly LandView view; public int Says1 = -1; public float Until1; public bool Knows; public Beaconview(LandView view) { this.view = view; At = view.Beaconlife.Tower; Times = "TerraMir.Beacontimes"; Hint = ""; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .3 }; }
        public override double[] Seen(int k) => new double[] { 0, 2, 0 }; public override float Wide(int k, bool upright) => 1.7f; public override IEnumerable<Folk.Person> People(int k) { yield break; }
        bool Tells1 => Says1 >= 0 && Time.unscaledTime < Until1;      // who has just come in, or has just been understood
        public override string Name(int k) => Tells1 ? Beaconing.CRAFTS[Says1].Name : "Вахта на маяке";
        public override string Says(int k) { var p = view.Beaconlife.Play; if (p == null) return ""; if (Tells1) { var s = p.Ships.Find(q => q.Kind == Says1); return s != null && s.St == "moored" ? Beaconing.CRAFTS[Says1].Says : Beaconing.CRAFTS[Says1].Calls; } return p.Tells(Knows); }
        public override void Watched(bool on) { if (!on) view.Beaconlife.Stop(); }
    }

    public sealed partial class EarthTool
    {
        public const string BEACON = "TerraMir.Beacon"; const double BEACONHOUR = .97; readonly float[] beaconGlass = new float[8]; float beaconFrom, beaconOver; bool beaconHeld; Vector2 beaconAt; string beaconShow = ""; readonly List<int> beaconNew = new List<int>();

        void PlayBeacon()
        {
            var life = View.Beaconlife; if (life == null) return; life.Book = Beaconbook.Read(PlayerPrefs.GetString(BEACON, "")); bool back = freeBack; ClosePlace(); HushStroll(); CloseSight(); selB = null; View.Picked = null; View.PickedKid = null; if (yard != null) LeaveYard(); if (!life.Start()) { if (yard != null) EndYard(); Toast(life.Lighthouse() == null ? "Сначала отстройте старый маяк" : "С этого маяка не видно открытого моря", false, 4); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Beacon); walker = null; walkerKid = null; beast = null; Draws.Mate = null; var y = new Beaconview(View) { Knows = life.Book.Evenings > 0 }; yard = y; yardNext = 0; campLand = 0; beaconFrom = Time.unscaledTime; beaconOver = 0; beaconHeld = false; beaconShow = ""; beaconNew.Clear(); foreach (var s in life.Order) if (life.Book.Times[s.Kind] == 0) beaconNew.Add(s.Kind); View.Lantern?.With(null, null, null); life.Heard = Beaconed; life.Kept = () => { PlayerPrefs.SetString(BEACON, life.Book.Saved); PlayerPrefs.Save(); };
            yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(BeaconAlong, View.Open, yardSeat); Rig.Scope = _ => { }; Rig.Sudden(); freeBack = back;
        }
        void LeaveBeacon() { if (!(yard is Beaconview)) return; var life = View.Beaconlife; life.Heard = null; life.Stop(); life.Kept = null; Rig.Glass = null; Rig.Lensing = 0; Rig.Scope = null; beaconHeld = false; if (!View.Photo) EveningView.Hold = -1; }
        void BeaconAlong(double[] at)
        {
            var life = View.Beaconlife; if (life == null || !life.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); if (!View.Photo && EveningView.Hold != BEACONHOUR) EveningView.Hold = BEACONHOUR; life.Eye(dt, beaconGlass); Rig.Glass = beaconGlass; Rig.Lensing = .2f; yardSeat.Set(life.LampX, life.LampY, life.LampZ, .4, life.LampY - 2, beaconGlass[5], 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0; if (beaconHeld) BeaconTo(beaconAt);
        }
        // the light goes to where the finger lies on the water; over the horizon: far out that way
        void BeaconTo(Vector2 at)
        {
            var life = View.Beaconlife; var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); double dx = ray.direction.x, dy = ray.direction.y, dz = -ray.direction.z, far = dy < -.02 ? System.Math.Min(Beaconing.FAR + 8, (LandShape.WATER - ray.origin.y) / dy) : Beaconing.FAR + 8; life.Aim(ray.origin.x + dx * far, -ray.origin.z + dz * far);
        }
        // what happens out there is heard
        void Beaconed(string what, Beaconing.Ship s)
        {
            var now = SoundView.Now; var y = yard as Beaconview; yardNext = 0; void Tells(float seconds) { if (y == null) return; y.Says1 = s.Kind; y.Until1 = Time.unscaledTime + seconds; } switch (what)
            {
                case "seen": now?.Sounds.Pop(); break; case "flash": now?.Sounds.Cell(); break; case "blink": now?.Sounds.Tap(); break; case "again": now?.Sounds.Bad(); break; case "aye": Shiphorn(1.15f); now?.Sounds.Ok(); Tells(5); break; case "lost": Shiphorn(.85f); break; case "moored": now?.Sounds.Found(); Shiphorn(1); Tells(7); break; case "over": now?.Sounds.Fanfare(); beaconOver = Time.unscaledTime; beaconHeld = false; break;
            }
        }
        // a small ship's horn: two low notes a fifth apart, soft at both ends
        void Shiphorn(float high) { var now = SoundView.Now; now?.Hiss(190 * high, 178 * high, 1.1f, .10f, 9); now?.Hiss(285 * high, 268 * high, 1.0f, .06f, 9); }
        void Beaconblink() { var life = View.Beaconlife; if (life == null || !life.On || life.Play.Over) return; life.Play.Blink(); }

        void DrawBeacon(float u, float left, float right, float top, float bottom)
        {
            var life = View.Beaconlife; var e = Event.current; bool lays = e.type == EventType.Layout, paints = e.type == EventType.Repaint; if (life == null || !life.On) { if (lays) EndYard(); return; } var p = life.Play; var y = (Beaconview)yard; float since = Time.unscaledTime - beaconFrom; if (since < UNVEILS && paints) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u; if (Key(new Rect(p.Over ? left : right - s, p.Over ? bottom - s : top, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            if (lays) { string now = y.Name(0) + y.Says(0); if (now != beaconShow) { beaconShow = now; yardNext = 0; } } if (paints && !p.Over) foreach (var q in p.Ships) Shipsign(life, q, u); Fleetbar(p, u, left + 136 * u, right - s - 8 * u, top);
            if (p.Over) { if (p.T > 1.6) { if (Homeward1(life, u, left, right, top, bottom)) return; } return; }
            bool asks = p.Listening != null; float w = 168 * u, h = 60 * u; if (Key(new Rect(right - w, bottom - h, w, h), "beam", "Мигнуть", asks)) { Beaconblink(); return; }
            YardWords(u, left, right - w - 16 * u, bottom, lays, y.Name(0), 0); if (since > 1 && p.Ships.Count > 0 && !beaconHeld && !y.Knows && p.Ships[0].St == "far" && paints) Beaconhint(life, p.Ships[0], u);
            if (e.type == EventType.MouseDown && !beaconHeld) { foreach (var q in drawn) if (q.Contains(e.mousePosition)) return; beaconHeld = true; beaconAt = e.mousePosition; BeaconTo(beaconAt); e.Use(); return; } if (!beaconHeld) return; if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { beaconHeld = false; return; } if (e.type == EventType.MouseDrag) { beaconAt = e.mousePosition; e.Use(); }
        }
        // how many are home: a small ship for each
        void Fleetbar(Beaconing p, float u, float left, float right, float top)
        {
            int n = p.All; float each = 34 * u, w = n * each + 20 * u, h = 44 * u; var bar = new Rect(Mathf.Clamp((Screen.width - w) * .5f, left, Mathf.Max(left, right - w)), top, w, h); drawn.Add(bar); IslandUI.Lay(bar, box); if (Event.current.type != EventType.Repaint) return; for (int k = 0; k < n; k++) { bool home = k < p.Moored; Glyph(new Rect(bar.x + 10 * u + k * each + 3 * u, bar.y + 8 * u, 28 * u, 28 * u), "boat", false, home ? 1 : .24f); }
        }
        // over a ship: its flashes and the answer; or a horn, when it has lost the light
        void Shipsign(Beaconlife life, Beaconing.Ship s, float u)
        {
            bool asks = s.St is "asks" or "listens", lost = s.St == "sails" && s.Out > (s.Foggy ? Beaconing.FOGGED : Beaconing.REMEMBERS); if (!asks && !lost) return; life.Lampat(s, out double x, out double hy, out double z); if (Vector3.Dot(LandView.ToWorld(x, hy, z) - cam.transform.position, cam.transform.forward) < 1) return; var at = Wallpoint(x, hy, z); float d = 17 * u, gap = 7 * u, pad = 9 * u; int n = asks ? 3 : 1; float w = lost ? 38 * u : 2 * pad + n * d + (n - 1) * gap, h = lost ? 38 * u : asks && s.St == "listens" ? 2 * pad + 2 * d + gap * .7f : 2 * pad + d; var r = new Rect(Mathf.Clamp(at.x - w / 2, 6 * u, Screen.width - w - 6 * u), Mathf.Max(56 * u, at.y - h - 16 * u), w, h); IslandUI.Lay(r, box); var was = GUI.color;
            if (lost) { float beat = 1 + .10f * Mathf.Sin(Time.unscaledTime * 7); float g = 24 * u * beat; Glyph(new Rect(r.center.x - g / 2, r.center.y - g / 2, g, g), "sound"); return; }
            void Dot(float cx, float cy, Color c, float k = 1) { GUI.color = new Color(c.r, c.g, c.b, c.a * was.a); GUI.DrawTexture(new Rect(cx - d * k / 2, cy - d * k / 2, d * k, d * k), Racedot, ScaleMode.StretchToFill, true); }
            float all = s.Shown > 0 && s.St == "listens" ? s.Shown : 3, x0 = r.center.x - (all - 1) * (d + gap) / 2; for (int k = 0; k < all; k++) { float cx = x0 + k * (d + gap), cy = r.y + pad + d / 2; bool lit = k < s.Shown; Dot(cx, cy, new Color(.55f, .42f, .25f, .35f)); if (lit) Dot(cx, cy, new Color(.98f, .68f, .14f), s.Bright && k == s.Shown - 1 ? 1.25f : .86f); if (s.St != "listens") continue; cy += d + gap * .7f; Dot(cx, cy, new Color(.11f, .45f, .47f, .30f)); if (k < s.Given) Dot(cx, cy, new Color(.11f, .50f, .52f), .86f); } GUI.color = was;
        }
        // a light spot goes from the middle of the sea to the first ship, until a finger has pointed the beam
        void Beaconhint(Beaconlife life, Beaconing.Ship s, float u)
        {
            float t = Mathf.Repeat(Time.unscaledTime * .5f, 1.4f); if (t > 1) return; life.Light1(out double bx, out double bz, out _, out _); life.World(s.U, s.V, out double sx, out double sz); Vector2 a = Wallpoint(bx, LandShape.WATER, bz), b = Wallpoint(sx, LandShape.WATER + .5, sz), at = Vector2.Lerp(a, b, t * t * (3 - 2 * t)); var was = GUI.color; float k = Mathf.Sin(Mathf.PI * t); foreach (var (wide, alpha) in new[] { (46f, .22f), (30f, .34f), (15f, .75f) }) { GUI.color = new Color(1, .97f, .84f, alpha * k * was.a); GUI.DrawTexture(new Rect(at.x - wide * u / 2, at.y - wide * u / 2, wide * u, wide * u), Swatch()); } GUI.color = was;
        }
        // who has come home
        bool Homeward1(Beaconlife life, float u, float left, float right, float top, float bottom)
        {
            CardStyles(u); var all = life.Order; float pad = 14 * u, row = 42 * u, kh = 42 * u, w = Mathf.Min(430 * u, right - left), h = 2 * pad + 34 * u + all.Count * row + 10 * u + kh; var bar = new Rect(right - w, Mathf.Max(top, bottom - h), w, h); drawn.Add(bar); IslandUI.Lay(bar, box); float x = bar.x + pad, y = bar.y + pad, wide = w - 2 * pad; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, wide, Lettering.High(titleStyle, 26 * u)), "Все корабли дома", titleStyle); y += 34 * u;
            for (int k = 0; k < all.Count; k++) { var c = Beaconing.CRAFTS[all[k].Kind]; if (Event.current.type == EventType.Repaint) { int q = Shipbook.SIDES[c.Side].Rgb; var was = GUI.color; GUI.color = new Color((q >> 16 & 255) / 255f, (q >> 8 & 255) / 255f, (q & 255) / 255f); GUI.DrawTexture(new Rect(x, y + 11 * u, 18 * u, 18 * u), Racedot, ScaleMode.StretchToFill, true); GUI.color = was; } float lh = bcardLine.CalcHeight(new GUIContent("Ая"), wide); bool fresh = beaconNew.Contains(all[k].Kind); GUI.Label(new Rect(x + 28 * u, y, wide - 28 * u, lh), c.Name + (fresh ? ": впервые у нас" : ""), bcardLine); GUI.Label(new Rect(x + 28 * u, y + lh - 2 * u, wide - 28 * u, lh), c.Calls, bcardNote); y += row; }
            y += 10 * u; float half = (wide - 8 * u) / 2; if (Key(new Rect(x, y, half, kh), "again", "Ещё вечер")) { bool back = freeBack; PlayBeacon(); freeBack = back && yard is Beaconview; return true; } if (Key(new Rect(x + half + 8 * u, y, half, kh), "home", "Домой")) { EndYard(); return true; } return false;
        }
    }
}
