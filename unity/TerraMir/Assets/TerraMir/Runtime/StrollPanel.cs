// Step U875 (Core/Stroll): a walk through the valley beside a resident or a child, begun with «Пройтись» on their card. The camera is low behind them (CameraRig.Walk); the buttons are gone but for the
// way back, the next companion and the photograph; below stands with whom the player walks and what they are doing.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const string STROLLED = "TerraMir.Strolled", STROLL_HINT = "Проведите пальцем, чтобы осмотреться. Двумя пальцами: ближе и дальше"; Folk.Person walker; Kids.Kid walkerKid; string walkerDoes = ""; float walkerNext;

        void BeginStroll(Folk.Person f, Kids.Kid h)
        {
            if (f == null && h == null) return; bool first = Rig.Walk == null; walker = f; walkerKid = f == null ? h : null; walkerNext = 0; HushStroll();
            if (f != null) Rig.WalkWith(p => { Folk.Drawn(f, out p[0], out p[1], out p[2]); p[1] = System.Math.Max(View.Land.StandY(f.X, f.Z), f.Y - .3) + f.DY; p[3] = f.Rot; }, View.Open);
            else Rig.WalkWith(p => { p[0] = h.X + h.Wx; p[1] = System.Math.Min(h.Gy, h.Y) - .12; p[2] = h.Z + h.Wz; p[3] = h.Rot; }, View.Open);
            AnswerView.Now?.Greet(f != null ? View.Folk.People.IndexOf(f) : h.K, f == null);
            if (first && PlayerPrefs.GetInt(STROLLED, 0) < 2) { PlayerPrefs.SetInt(STROLLED, PlayerPrefs.GetInt(STROLLED, 0) + 1); Toast(STROLL_HINT, false, 5); }
        }
        // from the menu: with somebody close to the middle of the picture, better with one who is on the way
        void StrollNear()
        {
            Folk.Person best = null; double least = 1e9; foreach (var f in View.Folk.People) { if (f.Swim || f.Ham) continue; double x = f.X - Rig.tx, z = f.Z - Rig.tz, far = System.Math.Sqrt(x * x + z * z) - (OnTheWay(f) ? 8 : 0); if (far < least) { least = far; best = f; } }
            BeginStroll(best, null);
        }
        static bool OnTheWay(Folk.Person f) => f.State == "walk" && f.Path != null && f.Path.Count - f.Pi > 3;
        void HushStroll() { selB = null; View.Picked = null; View.PickedKid = null; View.PickedCell = -1; View.Touch?.Close(); }

        // back to the usual view over the same place, with the card of the companion
        void EndStroll() { Rig.WalkEnd(); if (toastMsg == STROLL_HINT) toastUntil = 0; View.Picked = walker; View.PickedKid = walkerKid; walker = null; walkerKid = null; rcardNext = 0; }

        // the next one who is on the way somewhere; nobody is: just the next
        void NextStroll()
        {
            var all = View.Folk.People; int n = all.Count, at = walker != null ? all.IndexOf(walker) : -1; if (n == 0) return;
            for (int pass = 0; pass < 2; pass++) for (int k = 1; k <= n; k++) { var f = all[(at + k) % n]; if (f != walker && !f.Swim && !f.Ham && (pass == 1 || OnTheWay(f))) { BeginStroll(f, null); return; } }
        }

        void DrawStroll(float u, float left, float right, float top, float bottom)
        {
            bool gone = walker != null ? View.Folk.People.IndexOf(walker) < 0 : walkerKid == null || walkerKid.B == null || !walkerKid.Ok || ResidentCard.Inside(walkerKid);
            if (Event.current.type == EventType.Layout && gone) { if (walkerKid != null) { walkerKid = null; Toast("Ребёнок ушёл домой", false, 2.5f); } EndStroll(); return; } if (gone) return;
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndStroll(); return; }
            float s = 44 * u, w = 178 * u; if (Key(new Rect(right - w, bottom - s, w, s), "next", "Другой житель")) { NextStroll(); return; }
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }

            // with whom, and what they are doing
            if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); CardStyles(u); int k = walker != null ? View.Folk.People.IndexOf(walker) : -1;
            if (Event.current.type == EventType.Layout && Time.unscaledTime >= walkerNext) { walkerNext = Time.unscaledTime + .5f; walkerDoes = ResidentCard.Upper(walker != null ? View.Doings.Now(walker) : View.Doings.Kid(walkerKid)); }
            string name = walker != null ? Folk.Name(k) : Doings.NameOf(walkerKid); float pic = 52 * u, pad = 7 * u, most = right - w - 16 * u - s - left - pic - 3 * pad - 6 * u, tw = Mathf.Min(most, Mathf.Max(titleStyle.CalcSize(new GUIContent(name)).x, bcardLine.CalcSize(new GUIContent(walkerDoes)).x + 2 * u));
            float lh = bcardLine.CalcHeight(new GUIContent(walkerDoes), tw), h = Mathf.Max(pic, 22 * u + lh) + 2 * pad; var bar = new Rect(left, bottom - h, pic + tw + 3 * pad + 6 * u, h); drawn.Add(bar); GUI.Box(bar, GUIContent.none, box);
            var face = folkView == null ? null : walker != null ? folkView.Face(k) : folkView.Face(walkerKid); if (face != null) GUI.DrawTexture(new Rect(left + pad, bar.y + (h - pic) * .5f, pic, pic), face);
            float x = left + pic + 2 * pad + 2 * u, y = bar.y + (h - 22 * u - lh) * .5f - 1 * u; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, tw, 22 * u), name, titleStyle); GUI.Label(new Rect(x, y + 22 * u, tw, lh), walkerDoes, bcardLine);
        }
    }
}
