// Step U1187 (Core/Rooms, Core/HouseLife): a look into a house, begun with «Заглянуть» on its card. The roof comes off, the camera stands before it as beside a companion of a walk (CameraRig.WalkWith) and can be turned
// round the room; below stands who is at home and what they do. A touch on somebody there: they wave.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const string PEEKED = "TerraMir.Peeked", LOOK_HINT = "Проведите пальцем, чтобы обойти дом. Коснитесь жителя, чтобы поздороваться"; Building lookedIn; string homeSays = ""; float homeSaysNext;

        void LookIn(Building b)
        {
            if (sites == null || !sites.OpenUp(b)) { Toast("В этот дом не заглянуть", false, 2.5f); return; } bool first = Rig.Walk == null; HushStroll(); walker = null; walkerKid = null; beast = null; Draws.Mate = null; lookedIn = b; homeSaysNext = 0; View.Lantern?.With(null, null, null);
            var at = new Company { Room = RoomFar(b), Size = 1, Hides = sites.Hides(b) }; if (b.T == "school" && Screen.height > Screen.width) at.Aside = .2; Rig.WalkWith(p => { sites.RoomAt(b, p); at.Turn = p[3]; at.Room = RoomFar(b); }, sites.Round(b), at); if (first && PlayerPrefs.GetInt(PEEKED, 0) < 3) { PlayerPrefs.SetInt(PEEKED, PlayerPrefs.GetInt(PEEKED, 0) + 1); Toast(LOOK_HINT, false, 5); }
        }
        // on an upright screen the room is as wide as the picture only from farther away
        static double RoomFar(Building b) => (b.T != "school" ? 1 : Screen.height > Screen.width ? 1.30 : 1.72) * System.Math.Max(2.35, 1.80 / (.85 * Mathf.Max(.3f, (float)Screen.width / Mathf.Max(1, Screen.height))));
        void LeaveHouse() { if (lookedIn == null) return; lookedIn = null; if (sites != null) sites.OpenUp(null); if (toastMsg == LOOK_HINT) toastUntil = 0; }
        void EndLook() { var b = lookedIn; LeaveHouse(); Rig.WalkEnd(); selB = b; }

        // the nearest house that was not looked into lately; first those where somebody is at home
        readonly Queue<Building> looked = new Queue<Building>();
        void NextHouse()
        {
            var from = lookedIn; if (looked.Count >= 8 || looked.Count >= View.Sites.List.FindAll(b => sites.CanLook(b)).Count - 1) looked.Dequeue(); looked.Enqueue(from); Building best = null; double least = 1e9; if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>();
            foreach (var b in View.Sites.List) { if (b == from || !sites.CanLook(b) || looked.Contains(b) || View.Lands.Hidden(View.Land.Idx(b.I, b.J))) continue; double far = TerraMath.JsHypot(b.I - from.I, b.J - from.J) + (folkView != null && folkView.AnyHome(b) ? 0 : 30); if (far < least) { least = far; best = b; } }
            if (best == null) Toast("Других домов рядом нет", false, 2.5f); else LookIn(best);
        }

        void TapHouse(Vector2 screen)
        {
            var home = View.AtHome; if (home == null || !sites.Within(lookedIn, out var room, out _)) return; HouseLife.One who = null; float best = 34 * U * 34 * U;
            foreach (var o in home.List) { var p = cam.WorldToScreenPoint(room.MultiplyPoint3x4(LandView.ToWorld(o.U, o.Lift + (o.Child ? .16 : .26), o.W))); float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); if (p.z > 0 && d < best) { best = d; who = o; } }
            if (home.Cat != null) { var c = home.Cat; var p = cam.WorldToScreenPoint(room.MultiplyPoint3x4(LandView.ToWorld(c.U, c.Lift + .05, c.W))); float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); if (p.z > 0 && d < best) { home.Stroke(); if (c.Bird) SoundView.Now?.Sounds.Tap(); else SoundView.Now?.Voice("Purr"); return; } }
            if (who == null) { if (HouseUnder(screen) is Building other && other != lookedIn) { SoundView.Now?.Sounds.Tap(); LookIn(other); } return; } who.Greets = 2.4; SoundView.Now?.Sounds.Tap(); AnswerView.Now?.Greet(who.K, who.Child);
        }

        // the nearest house under the finger that can be looked into
        Building HouseUnder(Vector2 screen)
        {
            Building best = null; float near = 1e9f; foreach (var b in View.Sites.List)
            {
                if (!sites.CanLook(b) || View.Lands.Hidden(View.Land.Idx(b.I, b.J)) || TerraMath.JsHypot(b.I - lookedIn.I, b.J - lookedIn.J) > 30) continue; double x = b.I + 1 + TerraMath.Wdx(b.I + 1, b.J + 1), z = b.J + 1 + TerraMath.Wdz(b.I + 1, b.J + 1); var mid = LandView.ToWorld(x, View.Land.StandY(b.I + 1, b.J + 1) + .55, z);
                var p = cam.WorldToScreenPoint(mid); var side = cam.WorldToScreenPoint(mid + cam.transform.right * .72f); if (p.z <= 0 || p.z >= near) continue; float r = Mathf.Abs(side.x - p.x); if ((p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y) < r * r) { near = p.z; best = b; }
            }
            return best;
        }

        void DrawLook(float u, float left, float right, float top, float bottom)
        {
            var b = lookedIn; bool lays = Event.current.type == EventType.Layout; if (sites == null || !sites.CanLook(b) || !View.Sites.List.Contains(b)) { if (lays) EndLook(); return; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndLook(); return; }
            float s = 44 * u, w = 178 * u; if (Key(new Rect(right - w, bottom - s, w, s), "next", "Другой дом")) { NextHouse(); return; }
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            CardStyles(u); var home = View.AtHome; if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); if (lays && Time.unscaledTime >= homeSaysNext) { homeSaysNext = Time.unscaledTime + .5f; homeSays = Said(b, home); }
            var who = home != null ? home.List : null; int faces = who == null ? 0 : Mathf.Min(4, who.Count); float pic = 42 * u, pad = 7 * u, most = right - w - 24 * u - s - left - 3 * pad - 6 * u, side = faces * (pic + 3 * u); if (side > most * .5f) { faces = Mathf.Max(0, (int)(most * .5f / (pic + 3 * u))); side = faces * (pic + 3 * u); }
            string name = Construction.DisplayName(b); float tw = Mathf.Min(most - side, Mathf.Max(titleStyle.CalcSize(new GUIContent(name)).x, bcardLine.CalcSize(new GUIContent(homeSays)).x + 2 * u)), lh = bcardLine.CalcHeight(new GUIContent(homeSays), tw), h = Mathf.Max(pic, 22 * u + lh) + 2 * pad;
            var bar = new Rect(left, bottom - h, side + tw + 2 * pad + (faces > 0 ? pad : 0) + 6 * u, h); drawn.Add(bar); IslandUI.Lay(bar, box);
            for (int k = 0; k < faces; k++) { var o = who[k]; var face = folkView == null ? null : o.Child ? folkView.Face(o.H) : folkView.Face(o.K); if (face != null) GUI.DrawTexture(new Rect(left + pad + k * (pic + 3 * u), bar.y + (h - pic) * .5f, pic, pic), face); }
            float x = left + side + (faces > 0 ? 2 * pad : pad) + 2 * u, y = bar.y + (h - 22 * u - lh) * .5f - 1 * u; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, tw, Lettering.High(titleStyle, 22 * u)), name, titleStyle); GUI.Label(new Rect(x, y + 22 * u, tw, lh), homeSays, bcardLine);
        }
        // who is at home and what they do; of the others who live there what they are busy with
        string Said(Building b, HouseLife home)
        {
            if (home != null && home.List.Count > 0) return home.Words(); if (b.T == "school") return EveningView.Eve < .45 ? "В классе пока никого: дети ещё гуляют" : "Уроки закончились, в классе тихо"; var live = View.Sites.HomeFolk(b); if (live.Count == 0) return "Здесь пока никто не живёт"; var busy = new List<string>(); foreach (int k in live) if (busy.Count < 2) busy.Add(Folk.Name(k) + " " + View.Doings.Now(View.Folk.People[k])); return "Никого нет дома: " + string.Join(", ", busy);
        }
    }
}
