// Step U1278: «Прятки» (scene: Core/Seeklife, rules: Core/Seeking). The children of the village stand together, the player counts to five with the eyes shut, then looks for them on the map, which moves and turns as always. Above stand their faces, dark as
// long as somebody is not found. A touch on a hiding place finds who is in it; any other touch says how near it was. Who is called answers from where it sits. In the end all of them stand together again and a card tells who was where. Nothing is paid for it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        public const string SEEK = "TerraMir.Seek"; const float SEEKDIST = 6.4f, FOUNDDIST = 5.4f, NEAREST = 4.6f, BLINKS = .45f; bool seekOn, seekMet, seekDark; float seekFrom, seekOver, seekUntil, seekAt = -9, seekNumber; string seekName = "", seekSays = "", seekWarm = ""; int seekHeat; Vector2 seekSpot; Vector4 seekHome; readonly List<int> seekNew = new List<int>(); GUIStyle seekBig, seekSmall;

        void PlaySeek()
        {
            var life = View.Seeklife; if (life == null) return; life.Book = Seekbook.Read(PlayerPrefs.GetString(SEEK, "")); bool back = freeBack; if (seekOn) LeaveSeek(); ClosePlace(); HushStroll(); CloseSight(); selB = null; View.Picked = null; View.PickedKid = null; if (yard != null) LeaveYard(); if (Rig.Walk != null) Rig.WalkEnd();
            var was = (int[])life.Book.Times.Clone(); if (!life.Start()) { Toast(life.Players == 0 ? "В прятки играют с детьми, а их пока нет" : "Здесь негде спрятаться: нужны свободные лужайки", false, 4); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Seek); Rig.Here(); seekHome = new Vector4(Rig.tx, Rig.tz, Rig.dist, Rig.yaw); seekOn = true; Rig.Least = NEAREST; seekMet = seekDark = false; seekFrom = Time.unscaledTime; seekOver = 0; seekUntil = 0; seekName = seekSays = seekWarm = ""; seekNew.Clear(); foreach (var n in life.Nests) if (was[n.Child.Kind] == 0) seekNew.Add(n.Child.Kind);
            life.Called = b => Construction.DisplayName(b); life.Heard = Sought; life.Kept = () => { PlayerPrefs.SetString(SEEK, life.Book.Saved); PlayerPrefs.Save(); }; Rig.FlyTo((float)life.X, (float)life.Z, SEEKDIST); freeBack = back;
        }
        void LeaveSeek() { if (!seekOn) return; seekOn = false; Rig.Hush = false; Rig.Least = 9; var life = View.Seeklife; life.Heard = null; life.Stop(); life.Kept = null; if (!View.Photo) EveningView.Hold = -1; }
        void EndSeek() { if (!seekOn) return; bool over = View.Seeklife.On && View.Seeklife.Play.Over; LeaveSeek(); if (!over) Rig.FlyTo(seekHome.x, seekHome.y, seekHome.z); else Rig.FlyTo(Rig.tx, Rig.tz, Mathf.Max(Rig.dist, 14)); BackToFree(); }

        // every frame: the finger opens the eyes a little while one counts; it is day as long as one plays
        void SeekTurn()
        {
            if (!seekOn) return; var life = View.Seeklife; if (!life.On) { EndSeek(); return; } Rig.Hush = true; var p = life.Play; p.Peeps = p.St == "count" && (Input.touchCount > 0 || Input.GetMouseButton(0)); if (p.St == "count" && p.Shut > .98) seekDark = true; if (seekDark && !View.Photo && EveningView.Hold != 0) EveningView.Hold = 0;
            if (!p.Over) return; if (seekOver == 0) seekOver = Time.unscaledTime; if (!seekMet && Time.unscaledTime - seekOver > BLINKS) { seekMet = true; life.Together(); Vector3 side = cam.transform.right; side.y = 0; side = side.normalized * 1.15f; Rig.At((float)life.X + side.x, (float)life.Z - side.z, 5f); }
        }
        void Sought(string what, Seeklife.Nest n)
        {
            var now = SoundView.Now; switch (what)
            {
                case "shut": now?.Sounds.Tap(); break; case "number": now?.Sounds.Cell(); seekNumber = Time.unscaledTime; break; case "peeps": now?.Sounds.Bad(); Seekwords("Чур, не подглядывать!", "Отпустите палец, и счёт пойдёт дальше", 2.5f); break; case "opens": now?.Sounds.Done(); seekNumber = Time.unscaledTime; seekUntil = 0; break;
                case "tells": if (Seeknear(n)) { if (n.Child.Kind is 0 or 3 or 5 or 7) now?.Hiss(420, 260, .09f, .014f, 2.5); else now?.Hiss(1500, 900, .22f, .008f, 1); } break; case "answers": now?.Greet(n.H.K, true); Seekwords(Seeklife.Name(n) + ": «Ку-ку!»", n.By == "" ? "Голос слышен где-то рядом" : "Голос слышен оттуда, где " + Lowered(n.By), 5); break;
                case "found": now?.Sounds.Found(); now?.Greet(n.H.K, true); { var place = Seeking.PLACES[n.Child.Kind]; Seekwords(Seeklife.Name(n) + ": " + place.In + "!", place.Says, 7); } Rig.FlyTo((float)n.X, (float)n.Z, Mathf.Min(Rig.dist, FOUNDDIST)); break; case "over": now?.Sounds.Fanfare(); break;
            }
        }
        static string Lowered(string s) => s == "" ? s : char.ToLower(s[0]) + s.Substring(1);
        void Seekwords(string name, string says, float seconds) { seekName = name; seekSays = says; seekUntil = Time.unscaledTime + seconds; }
        bool Seeknear(Seeklife.Nest n) { double dx = n.X - Rig.tx, dz = n.Z - Rig.tz; return dx * dx + dz * dz < 9 * 9; }

        // a touch on the map: somebody is found, or it is warm or cold there
        void SeekTap(Vector2 screen)
        {
            var life = View.Seeklife; if (!life.On || !life.Play.Seeks && life.Play.St != "opens") return; var p = life.Play; var at = new Vector2(screen.x, Screen.height - screen.y); Seeklife.Nest best = null; float least = 1e9f, u = U; var eye = cam.transform.position; foreach (var n in life.Nests)
            {
                if (n.Child.Found) continue; life.At(n, out double x, out double y, out double z); var w = LandView.ToWorld(x, y, z); if (Vector3.Dot(w - eye, cam.transform.forward) < .3f) continue; float wide = Mathf.Max(30 * u, (Wallpoint(x, y + .20, z) - Wallpoint(x, y, z)).magnitude * 1.1f), d = (Wallpoint(x, y, z) - at).magnitude; if (d < wide && d < least) { least = d; best = n; }
            }
            if (best != null && life.Plain(best, eye.x, eye.y, -eye.z)) { p.Find(best.Child); seekWarm = ""; return; } if (!Rig.GroundAt(screen, out var g)) return; if (best != null) { Warm(at, "Кто-то хихикает за домом. Поверните карту", 3); return; }
            var near = life.Closest(g.x, g.y); if (near == null) return; double far = System.Math.Sqrt((near.X - g.x) * (near.X - g.x) + (near.Z - g.y) * (near.Z - g.y)); SoundView.Now?.Sounds.Tap(); if (far < 2.5) Warm(at, "Горячо!", 3); else if (far < 5) Warm(at, "Тепло", 2); else if (far < 9) Warm(at, "Прохладно", 1); else Warm(at, "Холодно", 0);
        }
        void Warm(Vector2 at, string says, int heat) { seekSpot = at; seekWarm = says; seekHeat = heat; seekAt = Time.unscaledTime; }
        void SeekCall() { var life = View.Seeklife; var n = life.Closest(Rig.tx, Rig.tz); if (n != null && !life.Play.Call(n.Child)) return; }

        void DrawSeek(float u, float left, float right, float top, float bottom)
        {
            var life = View.Seeklife; var e = Event.current; bool paints = e.type == EventType.Repaint; if (!life.On) return; var p = life.Play; CardStyles(u); rotL = rotR = default; float since = Time.unscaledTime, s = 44 * u;
            if (p.Over && seekOver > 0) { float k = since - seekOver; if (paints && k < BLINKS * 2.4f) Lids(k < BLINKS ? k / BLINKS : 1 - (k - BLINKS) / (BLINKS * 1.4f)); if (k > BLINKS * 2.4f + .5f && Seekcard(life, u, left, right, top, bottom)) return; if (k > BLINKS * 2) { if (Key(new Rect(left, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) OpenSnap(); } return; }
            float shut = (float)p.Shut; if (paints && shut > 0) Lids(shut * (p.Peeps ? .72f : 1)); if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndSeek(); return; }
            if (p.St is "count" or "opens") { if (paints) Counted(p, u, left, right, top, bottom, shut); if (p.St == "count" && since < seekUntil) Seekline(u, left, right, bottom, seekName, seekSays); if (p.St == "count") return; }
            if (p.Seeks && Key(new Rect(right - s, top, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } Seekfaces(life, u, left + 136 * u, right - s - 8 * u, top);
            if (p.Seeks && p.Found < p.All) { float w = 168 * u, h = 60 * u, ry = bottom - h - 12 * u - 2 * s - 6 * u; rotL = new Rect(right - s, ry, s, s); rotR = new Rect(right - s, ry + s + 6 * u, s, s); Key(rotL, "left", "", false, true, false, "↺"); Key(rotR, "right", "", false, true, false, "↻"); if (Key(new Rect(right - w, bottom - h, w, h), "sound", "Где вы?", false, p.Calm)) { SeekCall(); return; } if (paints) foreach (var n in life.Nests) if (!n.Child.Found && n.Child.Calls > 0) Cuckoo(life, n, u, left, right, top, bottom); }
            bool told = since < seekUntil; if (p.St != "opens") Seekline(u, left, right - 184 * u, bottom, told ? seekName : "Прятки", told ? seekSays : p.Tells());
            if (paints && seekWarm != "") { float t = since - seekAt, life1 = seekHeat == 3 && seekWarm.Length > 12 ? 2.6f : 1.1f; if (t > life1) seekWarm = ""; else { float a = Mathf.Clamp01(t / .10f) * Mathf.Clamp01((life1 - t) / .3f), w = W(seekWarm) + 10 * u; var r = new Rect(Mathf.Clamp(seekSpot.x - w / 2, left, right - w), Mathf.Max(top + 48 * u, seekSpot.y - 58 * u - 10 * u * Mathf.Min(1, t * 2)), w, 34 * u); var was = GUI.color; GUI.color = new Color(1, 1, 1, a); IslandUI.Lay(r, box); var c = seekHeat == 3 ? new Color(.72f, .16f, .06f) : seekHeat == 2 ? new Color(.74f, .40f, .05f) : seekHeat == 1 ? new Color(.05f, .36f, .40f) : new Color(.14f, .30f, .52f); var st = Seeksmall(u); st.normal.textColor = c; GUI.Label(r, seekWarm, st); GUI.color = was; } }
        }
        GUIStyle Seeksmall(float u) { if (seekSmall == null || seekSmall.fontSize != Mathf.RoundToInt(16 * u)) seekSmall = new GUIStyle(labelBold) { fontSize = Mathf.RoundToInt(16 * u), alignment = TextAnchor.MiddleCenter, wordWrap = false }; return seekSmall; }
        // the lids of the player's own eyes: warm dark, a little light comes through them
        static void Lids(float k)
        {
            k = Mathf.Clamp01(k); k = k * k * (3 - 2 * k); var was = GUI.color; float W1 = Screen.width, H1 = Screen.height; GUI.color = new Color(.085f, .045f, .060f, Mathf.Min(1, k * 1.02f)); GUI.DrawTexture(new Rect(0, 0, W1, H1), Texture2D.whiteTexture, ScaleMode.StretchToFill, true); for (int q = 0; q < 5; q++) { float g = H1 * (1.9f - q * .32f); GUI.color = new Color(.46f, .15f, .08f, k * .060f); GUI.DrawTexture(new Rect(W1 * .5f - g * .85f, H1 * .46f - g * .5f, g * 1.7f, g), Racedot, ScaleMode.StretchToFill, true); } GUI.color = was;
        }
        // the numbers, one after the other, then «я иду искать»
        void Counted(Seeking p, float u, float left, float right, float top, float bottom, float shut)
        {
            ShownStyles(u); if (seekBig == null || seekBig.fontSize != Mathf.RoundToInt(74 * u)) seekBig = new GUIStyle(landTitle) { fontSize = Mathf.RoundToInt(74 * u) }; var was = GUI.color; float t = Time.unscaledTime - seekNumber, y = top + (bottom - top) * .32f; string now = p.St == "opens" ? "Я иду искать!" : p.Said == 0 ? "" : Seeking.RHYME[p.Said - 1] + (p.Said < Seeking.COUNTS ? "…" : "!");
            if (now != "") { float a = Mathf.Clamp01(t / .12f) * (p.St == "opens" ? shut : Mathf.Clamp01(1.6f - t)), rise = 8 * u * (1 - Mathf.Clamp01(t / .25f)); Written(new Rect(left, y + rise, right - left, 100 * u), now, seekBig, a, 2.4f * u); } if (p.St == "count" && p.Said == 0) Written(new Rect(left, y + 30 * u, right - left, 40 * u), "Глаза закрыты. Считаем до пяти", landWords, shut, 1.4f * u);
            for (int k = 0; k < Seeking.COUNTS && p.St == "count"; k++) { float d = 13 * u, x = (left + right) * .5f + (k - (Seeking.COUNTS - 1) * .5f) * 26 * u - d / 2; GUI.color = k < p.Said ? new Color(1, .80f, .36f, shut) : new Color(1, .92f, .84f, .22f * shut); GUI.DrawTexture(new Rect(x, y + 124 * u, d, d), Racedot, ScaleMode.StretchToFill, true); } GUI.color = was;
        }
        void Seekline(float u, float left, float right, float bottom, string name, string says)
        {
            float pad = 9 * u, tw = Mathf.Min(right - left - 2 * pad - 6 * u, Mathf.Max(titleStyle.CalcSize(new GUIContent(name)).x, bcardLine.CalcSize(new GUIContent(says)).x + 2 * u)), lh = bcardLine.CalcHeight(new GUIContent(says), tw), h = 24 * u + lh + 2 * pad; var bar = new Rect(left, bottom - h, tw + 2 * pad + 6 * u, h); drawn.Add(bar); IslandUI.Lay(bar, box); labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad - 1 * u, tw, Lettering.High(titleStyle, 24 * u)), name, titleStyle); GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad + 23 * u, tw, lh), says, bcardLine);
        }
        Texture Manface(Folk.Person f) { if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); return folkView == null || f == null ? null : folkView.Face(View.Folk.People.IndexOf(f)); }
        Texture Kidface(Kids.Kid h) { if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); return folkView == null ? null : folkView.Face(h); }
        // who plays: a face for each, dark until it has been found
        void Seekfaces(Seeklife life, float u, float left, float right, float top)
        {
            int n = life.Nests.Count; float each = 46 * u, w = n * each + 14 * u, h = 54 * u; var bar = new Rect(Mathf.Clamp((Screen.width - w) * .5f, left, Mathf.Max(left, right - w)), top, w, h); drawn.Add(bar); IslandUI.Lay(bar, box); if (Event.current.type != EventType.Repaint) return; var was = GUI.color; for (int k = 0; k < n; k++)
            {
                var q = life.Nests[k]; var r = new Rect(bar.x + 7 * u + k * each + 2 * u, bar.y + 6 * u, 42 * u, 42 * u); var face = Kidface(q.H); float glad = q.Child.Found && q.Child.T < .5f ? 1 + .22f * Mathf.Sin(Mathf.PI * (float)q.Child.T / .5f) : 1; if (face != null) { GUI.color = q.Child.Found ? Color.white : new Color(.13f, .17f, .17f, .46f); GUI.DrawTexture(new Rect(r.center.x - r.width / 2 * glad, r.center.y - r.height / 2 * glad, r.width * glad, r.height * glad), face, ScaleMode.ScaleToFit, true); } GUI.color = was; if (q.Child.Found) { GUI.color = new Color(.98f, .95f, .86f); GUI.DrawTexture(new Rect(r.xMax - 15 * u, r.yMax - 16 * u, 18 * u, 18 * u), Racedot, ScaleMode.StretchToFill, true); GUI.color = was; Glyph(new Rect(r.xMax - 13 * u, r.yMax - 14 * u, 14 * u, 14 * u), "tick"); }
            }
            GUI.color = was;
        }
        // «Ку-ку!» over whoever answers, or at the edge of the screen on that side
        void Cuckoo(Seeklife life, Seeklife.Nest n, float u, float left, float right, float top, float bottom)
        {
            life.At(n, out double x, out double y, out double z); var w = LandView.ToWorld(x, y + .30, z); var eye = cam.transform.position; bool ahead = Vector3.Dot(w - eye, cam.transform.forward) > .3f; Vector2 at = ahead ? Wallpoint(x, y + .30, z) : new Vector2(Screen.width * .5f + 9 * Vector3.Dot(w - eye, cam.transform.right) * 100, Screen.height * 2); float a = Mathf.Clamp01((float)n.Child.Calls / .4f) * Mathf.Clamp01((float)(Seeking.ANSWERS - n.Child.Calls) / .15f), bw = 92 * u, bh = 36 * u, beat = 1 + .06f * Mathf.Sin(Time.unscaledTime * 9); var area = new Rect(left + 6 * u, top + 62 * u, right - left - 66 * u, bottom - top - 140 * u); bool inside = ahead && area.Contains(at); var mid = new Vector2(Screen.width * .5f, Screen.height * .5f); Vector2 to = at - mid; if (!inside) { float k = Mathf.Min(Mathf.Abs(to.x) < 1 ? 1e9f : (to.x > 0 ? area.xMax - bw / 2 - mid.x : mid.x - area.xMin - bw / 2) / Mathf.Abs(to.x), Mathf.Abs(to.y) < 1 ? 1e9f : (to.y > 0 ? area.yMax - bh / 2 - mid.y : mid.y - area.yMin - bh / 2) / Mathf.Abs(to.y)); at = mid + to * k; }
            else at.y -= bh * .7f; var was = GUI.color; GUI.color = new Color(1, 1, 1, a); var r = new Rect(at.x - bw / 2 * beat, at.y - bh / 2 * beat, bw * beat, bh * beat); IslandUI.Lay(r, box); var st = Seeksmall(u); st.normal.textColor = new Color(.05f, .36f, .40f); GUI.Label(r, "Ку-ку!", st);
            if (!inside) { float far = to.magnitude; var d = far < 1 ? new Vector2(0, 1) : to / far; for (int k = 0; k < 3; k++) { float q = (bw * .5f * Mathf.Abs(d.x) + bh * .5f * Mathf.Abs(d.y)) + (11 + k * 11) * u, o = (9 - 2 * k) * u; GUI.color = new Color(1, .80f, .36f, a * (1 - k * .22f)); GUI.DrawTexture(new Rect(at.x + d.x * q - o / 2, at.y + d.y * q - o / 2, o, o), Racedot, ScaleMode.StretchToFill, true); } } GUI.color = was;
        }
        // who was where
        bool Seekcard(Seeklife life, float u, float left, float right, float top, float bottom)
        {
            var all = life.Nests; float pad = 14 * u, row = 48 * u, kh = 42 * u, w = Mathf.Min(400 * u, right - left), h = 2 * pad + 36 * u + all.Count * row + 8 * u + kh; var bar = new Rect(right - w, Mathf.Max(top, bottom - h), w, h); drawn.Add(bar); IslandUI.Lay(bar, box); float x = bar.x + pad, y = bar.y + pad, wide = w - 2 * pad; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, wide, Lettering.High(titleStyle, 26 * u)), life.Play.Calls == 0 && all.Count > 2 ? "Нашлись все, и без подсказок!" : "Нашлись все!", titleStyle); y += 36 * u;
            for (int k = 0; k < all.Count; k++) { var n = all[k]; var face = Kidface(n.H); if (face != null && Event.current.type == EventType.Repaint) GUI.DrawTexture(new Rect(x, y, 42 * u, 42 * u), face, ScaleMode.ScaleToFit, true); float lh = bcardLine.CalcHeight(new GUIContent("Ая"), wide); GUI.Label(new Rect(x + 52 * u, y + 1 * u, wide - 52 * u, lh), Seeklife.Name(n) + ": " + Seeking.PLACES[n.Child.Kind].In, bcardLine); GUI.Label(new Rect(x + 52 * u, y + lh - 1 * u, wide - 52 * u, lh), seekNew.Contains(n.Child.Kind) ? "Новое укрытие для коллекции" : n.By == "" ? "На лужайке" : "Там, где " + Lowered(n.By), bcardNote); y += row; }
            y += 8 * u; float half = (wide - 8 * u) / 2; if (Key(new Rect(x, y, half, kh), "again", "Ещё раз")) { bool back = freeBack; PlaySeek(); freeBack = back && seekOn; return true; } if (Key(new Rect(x + half + 8 * u, y, half, kh), "home", "Домой")) { EndSeek(); return true; } return false;
        }
    }
}
