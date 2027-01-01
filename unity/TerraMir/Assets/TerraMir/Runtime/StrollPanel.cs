// Step U875 (Core/Stroll): a walk through the valley beside a resident or a child, begun with «Пройтись» on their card. The camera is low behind them (CameraRig.Walk); the buttons are gone but for the
// way back, the next companion and the photograph; below stands with whom the player walks and what they are doing.
// Step U877 (Core/Company): beside an animal too, or whatever else the notebook of sightings knows: up to it, or along with a bird or a fish. A touch on somebody during a walk goes over to them.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const string STROLLED = "TerraMir.Strolled", STROLL_HINT = "Проведите пальцем, чтобы осмотреться. Двумя пальцами: ближе и дальше", STROLL_TOUCH = "Коснитесь жителя или зверя, чтобы пойти с ним"; Folk.Person walker; Kids.Kid walkerKid; Company beast; bool seeking; string parted, beastName = ""; readonly System.Collections.Generic.Queue<int> met = new System.Collections.Generic.Queue<int>(); string walkerDoes = ""; float walkerNext;

        void BeginStroll(Folk.Person f, Kids.Kid h)
        {
            if (f == null && h == null) return; bool first = Rig.Walk == null; walker = f; walkerKid = f == null ? h : null; beast = null; walkerNext = 0; HushStroll(); Draws.Mate = (object)walker ?? walkerKid;
            if (f != null) Rig.WalkWith(p => { Folk.Drawn(f, out p[0], out p[1], out p[2]); p[1] = System.Math.Max(View.Land.StandY(f.X, f.Z) + System.Math.Max(-.1, System.Math.Min(.2, f.SitY)), f.Y - .3) + f.DY; p[3] = f.Rot; if (View.Folk.SwingMiddle(f, out double mx, out double mz)) { p[0] = mx; p[2] = mz; } }, View.Open);
            else Rig.WalkWith(p => { p[0] = h.X + h.Wx; p[1] = System.Math.Min(h.Gy, h.Y) - .12; p[2] = h.Z + h.Wz; p[3] = h.Rot; if (View.Folk.SwingMiddle(h, out double mx, out double mz)) { p[0] = mx; p[2] = mz; } }, View.Open);
            View.Lantern?.With(walker, walkerKid, null); AnswerView.Now?.Greet(f != null ? View.Folk.People.IndexOf(f) : h.K, f == null);
            if (first) StrollHint();
        }
        void StrollHint() { int n = PlayerPrefs.GetInt(STROLLED, 0); if (n >= 4) return; PlayerPrefs.SetInt(STROLLED, n + 1); Toast(n % 2 == 0 ? STROLL_HINT : STROLL_TOUCH, false, 5); }

        // what has its card open, or was touched during a walk
        void BeginStrollSight()
        {
            var t = View.Touch; if (t == null || t.K < 0) return; t.Answer = Touched; LeaveHouse(); LeaveYard(); bool first = Rig.Walk == null; walker = null; walkerKid = null; Draws.Mate = null; walkerNext = 0; selB = null; View.Picked = null; View.PickedKid = null; View.PickedCell = -1;
            if (met.Count >= 6) met.Dequeue(); met.Enqueue(t.K); beast = Beast(new Company { Snug = View.Land.ArtRevision >= 455 && Company.Alone(View.Notebook.List[t.K].n) }, 0); var b = beast; Rig.WalkWith(p => { Beast(b, Time.deltaTime); p[0] = b.X; p[1] = b.Y; p[2] = b.Z; p[3] = double.IsNaN(b.Turn) ? 0 : b.Turn; }, View.Open, b); View.Lantern?.With(null, null, b); AnswerView.Now?.Sight();
            if (first) StrollHint();
        }
        // as the notebook sees it just now (Core/SightTouch)
        Company Beast(Company b, double dt)
        {
            var t = View.Touch; if (t == null || t.K < 0) return b; TerraMath.Unwarp(t.X, t.Z, out double gx, out double gz); double floor = View.Land.Inb((int)System.Math.Floor(gx), (int)System.Math.Floor(gz)) ? View.Land.SampleY(gx, gz) : 0; double turn = t.Turn; b.Perched = false; if (t.Size < .6 && t.Pace <= Company.GOES && t.Y > floor + .12 && View.Land.Boles != null && View.Land.Boles.Holds(t.X, t.Y, t.Z, out double bark)) { turn = bark; b.Perched = true; } b.Set(t.X, t.Y, t.Z, t.Size, floor, turn, t.Pace, dt); return b;
        }
        // the nearest animal that has not been visited lately
        void NextBeast() { var t = View.Touch; if (t == null) return; seeking = true; t.Answer = Touched; t.Another(k => !met.Contains(k) && Company.Stays(View.Notebook.List[k].k)); }
        void Met(bool found)
        {
            bool asked = seeking; seeking = false; if (parted != null && (found || met.Count <= 1)) { Toast(parted + ": больше не видно" + (found ? ". Рядом: " + Low(View.Notebook.List[View.Touch.K].n) : ""), false, 3.5f); parted = null; if (!found) { View.Touch.Close(); EndStroll(); return; } }
            if (found) { if (View.Notebook.When[View.Touch.K] < 0) View.Notebook.Mark(View.Touch.K, false); BeginStrollSight(); } else if (asked && beast != null && met.Count > 1) { met.Clear(); met.Enqueue(View.Touch.K); NextBeast(); } else if (asked) Toast(beast != null ? "Рядом больше никого" : "Рядом никого не видно", false, 2.5f);
        }
        static string Low(string name) => name.Length > 1 && char.IsLower(name[1]) ? char.ToLowerInvariant(name[0]) + name.Substring(1) : name;

        // a touch on the land during a walk: a resident or a child who is seen there, or else an animal
        void TapStroll(Vector2 screen)
        {
            if (lookedIn != null) { TapHouse(screen); return; } if (yard != null) { TapYard(screen); return; } float best = 24 * U * 24 * U; Folk.Person who = null; Kids.Kid kid = null; var e = cam.transform.position;
            bool Hit(double x, double y, double z)
            {
                var at = LandView.ToWorld(x, y, z); var p = cam.WorldToScreenPoint(at); if (p.z <= 0) return false; float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); if (d >= best) return false;
                var u = at - e; float l = u.magnitude; if (l < .5f || View.Open(e.x, e.y, -e.z, u.x / l, u.y / l, -u.z / l, l) < l - .5f) return false; best = d; return true;
            }
            foreach (var f in View.Folk.People) if (f != walker && !f.Ham && !View.Lands.Hidden(View.Folk.CellOf(f))) { Folk.Drawn(f, out double x, out double y, out double z); if (Hit(x, View.Land.StandY(f.X, f.Z) + f.DY + .3, z)) who = f; }
            foreach (var h in View.Kids.List) if (h != walkerKid && h.B != null && h.Ok && h.Grow > .5 && !ResidentCard.Inside(h) && Hit(h.X + h.Wx, h.Y + .15, h.Z + h.Wz)) { kid = h; who = null; }
            if (who != null || kid != null) { SoundView.Now?.Sounds.Tap(); BeginStroll(who, kid); } else View.Touch?.Tap(false);
        }

        // from the menu: with somebody close to the middle of the picture, better with one who is on the way
        void StrollNear()
        {
            BeginStroll(Stroll.Near(View.Folk.People, Rig.tx, Rig.tz, 8), null);
        }
        void HushStroll() { freeBack = false; LeaveHouse(); LeaveYard(); selB = null; View.Picked = null; View.PickedKid = null; View.PickedCell = -1; View.Touch?.Close(); }

        // back to the usual view over the same place, with the card of the companion
        void EndStroll() { if (scope != null) { CloseScope(); return; } if (Bakes) { CloseBake(); return; } if (afar != null) { CloseAfar(); return; } if (lookedIn != null) { EndLook(); return; } if (yard != null) { EndYard(); return; } Rig.WalkEnd(); beast = null; parted = null; met.Clear(); if (toastMsg == STROLL_HINT || toastMsg == STROLL_TOUCH) toastUntil = 0; View.Picked = walker; View.PickedKid = walkerKid; walker = null; walkerKid = null; Draws.Mate = null; rcardNext = 0; }

        // the next one who is on the way somewhere; nobody is: just the next
        void NextStroll()
        {
            var all = View.Folk.People; int n = all.Count, at = walker != null ? all.IndexOf(walker) : -1; if (n == 0) return;
            for (int pass = 0; pass < 2; pass++) for (int k = 1; k <= n; k++) { var f = all[(at + k) % n]; if (f != walker && !f.Swim && !f.Ham && (pass == 1 || Stroll.OnTheWay(f))) { BeginStroll(f, null); return; } }
        }

        void DrawStroll(float u, float left, float right, float top, float bottom)
        {
            if (lookedIn != null) { DrawLook(u, left, right, top, bottom); return; } if (yard != null) { DrawYard(u, left, right, top, bottom); return; }      // step U1228
            // step U916: an animal that has left does not end the walk: it goes on with the nearest one
            var t = View.Touch; bool lays = Event.current.type == EventType.Layout; if (beast != null && (t == null || t.K < 0)) { if (lays) EndStroll(); return; }
            if (beast != null && t.Lost && !seeking && lays) { parted = View.Notebook.List[t.K].n; NextBeast(); }
            bool gone = beast != null ? false : walker != null ? View.Folk.People.IndexOf(walker) < 0 : walkerKid == null || walkerKid.B == null || !walkerKid.Ok || ResidentCard.Inside(walkerKid);
            if (lays && gone)
            {
                // step U1017: nor does a child who has gone home: whoever is near takes their place
                var near = Stroll.Near(View.Folk.People, Rig.Walk.X, Rig.Walk.Z, 2, 30, walker); string bye = walkerKid != null ? Doings.NameOf(walkerKid) + ": пора домой" : null;
                if (near != null) { if (bye != null) Toast(bye + ". Рядом: " + Folk.Name(View.Folk.People.IndexOf(near)), false, 3.5f); BeginStroll(near, null); } else { if (bye != null) Toast(bye, false, 2.5f); walkerKid = null; EndStroll(); return; }
            }
            else if (gone) return;
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndStroll(); return; }
            float s = 44 * u, w = 178 * u; if (Key(new Rect(right - w, bottom - s, w, s), "next", beast != null ? "Кто ещё рядом" : "Другой житель")) { if (beast != null) NextBeast(); else NextStroll(); return; }
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), beast != null ? "people" : "paw", "", false, true, false, beast != null ? "К жителям" : "К животным")) { if (beast != null) StrollNear(); else NextBeast(); return; }
            if (Key(new Rect(right - w - 2 * (8 * u + s), bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }

            // with whom, and what they are doing
            if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); CardStyles(u); int k = walker != null ? View.Folk.People.IndexOf(walker) : -1;
            if (Event.current.type == EventType.Layout && Time.unscaledTime >= walkerNext) { walkerNext = Time.unscaledTime + .5f; if (beast != null) SightTold(t, out beastName, out walkerDoes, out _, out _); else walkerDoes = ResidentCard.Upper(walker != null ? View.Doings.Now(walker) : View.Doings.Kid(walkerKid)); }
            string name = beast != null ? beastName : walker != null ? Folk.Name(k) : Doings.NameOf(walkerKid); var face = beast != null ? AlbumView.Now != null ? AlbumView.Now.Photo(t.K) : null : folkView == null ? null : walker != null ? folkView.Face(k) : folkView.Face(walkerKid); float pic = beast != null && face == null ? 0 : 52 * u, pad = 7 * u, most = right - w - 24 * u - 2 * s - left - pic - 3 * pad - 6 * u, tw = Mathf.Min(most, Mathf.Max(titleStyle.CalcSize(new GUIContent(name)).x, bcardLine.CalcSize(new GUIContent(walkerDoes)).x + 2 * u));
            float lh = bcardLine.CalcHeight(new GUIContent(walkerDoes), tw), h = Mathf.Max(52 * u, 22 * u + lh) + 2 * pad; var bar = new Rect(left, bottom - h, pic + tw + (pic > 0 ? 3 : 2) * pad + 6 * u, h); drawn.Add(bar); IslandUI.Lay(bar, box);
            if (face != null) GUI.DrawTexture(new Rect(left + pad, bar.y + (h - pic) * .5f, pic, pic), face);
            float x = left + pic + (pic > 0 ? 2 * pad : pad) + 2 * u, y = bar.y + (h - 22 * u - lh) * .5f - 1 * u; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, tw, Lettering.High(titleStyle, 22 * u)), name, titleStyle); GUI.Label(new Rect(x, y + 22 * u, tw, lh), walkerDoes, bcardLine);
        }
    }
}
