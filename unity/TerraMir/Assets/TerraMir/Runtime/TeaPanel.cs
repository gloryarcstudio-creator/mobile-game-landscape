// Step U1228: «Заглянуть» on the card of the tea house (Core/Tealife): the camera stands low before its boards while the tea is served; a touch on a table or on the samovar, or the button, goes up to it, a
// touch on somebody greets them. When it is shut and a neighbour has time, they come and open it at once.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const string TEATIMES = "TerraMir.Teatimes", TEA_HINT = "Коснитесь столика или самовара, чтобы подойти ближе"; const int URN = Teahouse.TABLES; static readonly string[] TEANAMES = { "Столик под зонтом", "Дальний столик", "Столик у цветов", "Самовар" }, TEAGOES = { "К столику", "К дальнему", "К цветам", "К самовару" };
        Building teaAt; int teaSight = -1; float teaNext; string teaSays = ""; Company teaSeat; double teaX, teaY, teaZ, teaWide, teaAims; static readonly double[] TEASIDE = { .24, .10, .74, -.30, -.50 };      // from which side one looks at all of it, at each table, at the samovar

        void SeeTea(Building b)
        {
            var tea = View.Tealife; if (tea == null || b == null || !b.Done || b.Ruin) { Toast("В чайную пока не заглянуть", false, 2.5f); return; } HushStroll(); walker = null; walkerKid = null; beast = null; Draws.Mate = null; teaAt = b; teaSight = -1; teaNext = 0; tea.Watched = true; if (!tea.On) tea.Start();
            if (View.Peeks.Note(View.Peeks.Inside(b))) { PlayerPrefs.SetString(INSIDES, View.Peeks.Saved); PlayerPrefs.Save(); } View.Lantern?.With(null, null, null); teaSeat = new Company { Tower = true, Perched = true, Aside = TEASIDE[0], Tilt = .33, Closes = true }; teaAims = 0; TeaGoal(out teaX, out teaY, out teaZ, out teaWide);
            Rig.WalkWith(p =>
            {
                TeaGoal(out double x, out double y, out double z, out double wide); double k = 1 - System.Math.Exp(-3.2 * Time.deltaTime); teaX += (x - teaX) * k; teaY += (y - teaY) * k; teaZ += (z - teaZ) * k; teaWide += (wide - teaWide) * k; if (teaAims > 0 && Rig.Walk != null) { teaAims -= Time.deltaTime; Rig.Walk.Turn(Stroll.Wrap(TEASIDE[teaSight + 1] - Rig.Walk.Yaw) * k, 0); } teaSeat.Set(teaX, teaY, teaZ, teaWide, teaY - .4, 0, 0, Time.deltaTime); p[0] = teaSeat.X; p[1] = teaSeat.Y; p[2] = teaSeat.Z; p[3] = 0;
            }, View.Open, teaSeat);
            int n = PlayerPrefs.GetInt(TEATIMES, 0); if (n < 2) { PlayerPrefs.SetInt(TEATIMES, n + 1); Toast(TEA_HINT, false, 5); }
        }
        // what the camera looks at: all of it, a table or the samovar
        void TeaGoal(out double x, out double y, out double z, out double wide)
        {
            var o = Evening.Origin(View.Land, teaAt.I, teaAt.J); var at = Sighting(teaSight); x = o[0] + at[0]; y = o[1] + at[1]; z = o[2] + at[2]; wide = teaSight < 0 ? Screen.height > Screen.width ? .95 : .68 : .27;
        }
        static double[] Sighting(int k) => k < 0 ? new[] { .06, .40, .30 } : k == URN ? new[] { Teahouse.URNAT[0], .33, .330 } : new[] { Teahouse.TABLE[k][0], .33, Teahouse.TABLE[k][1] };
        void LeaveTea() { if (teaAt == null) return; teaAt = null; teaSeat = null; if (View.Tealife != null) View.Tealife.Watched = false; if (toastMsg == TEA_HINT) toastUntil = 0; }
        void EndTea() { var b = teaAt; LeaveTea(); Rig.WalkEnd(); selB = b; }
        void TeaStep(int k) { if (k == teaSight) return; teaSight = k; teaNext = 0; teaAims = 1.3; SoundView.Now?.Sounds.Tap(); }

        void TapTea(Vector2 screen)
        {
            var tea = View.Tealife; if (tea == null || teaAt == null) return; float best = 34 * U * 34 * U; Folk.Person who = null; float Off(double x, double y, double z) { var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z)); return p.z <= 0 ? 1e9f : (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); }
            foreach (var a in tea.Actors) { Folk.Drawn(a.F, out double x, out double y, out double z); float d = Off(x, View.Land.StandY(a.F.X, a.F.Z) + a.F.SitY + .30, z); if (d < best) { best = d; who = a.F; } } if (who != null) { AnswerView.Now?.Greet(View.Folk.People.IndexOf(who), false); SoundView.Now?.Sounds.Tap(); return; }
            var o = Evening.Origin(View.Land, teaAt.I, teaAt.J); int set = -1; best = 60 * U * 60 * U; for (int k = 0; k <= URN; k++) { var s = Sighting(k); float d = Off(o[0] + s[0], o[1] + s[1], o[2] + s[2]); if (d < best) { best = d; set = k; } } TeaStep(set == teaSight ? -1 : set);
        }

        void DrawTea(float u, float left, float right, float top, float bottom)
        {
            var tea = View.Tealife; bool lays = Event.current.type == EventType.Layout; if (tea == null || !View.Sites.List.Contains(teaAt) || !teaAt.Done) { if (lays) EndTea(); return; } if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndTea(); return; }
            float s = 44 * u, w = 178 * u; int next = teaSight < 0 ? 0 : teaSight == URN ? -1 : teaSight + 1; if (Key(new Rect(right - w, bottom - s, w, s), next < 0 ? "home" : "next", next < 0 ? "Вся чайная" : TEAGOES[next])) { TeaStep(next); return; } if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            CardStyles(u); if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); if (lays && Time.unscaledTime >= teaNext) { teaNext = Time.unscaledTime + .5f; teaSays = tea.Told(teaSight); } string name = teaSight < 0 ? Construction.DisplayName(teaAt) : TEANAMES[teaSight];
            var faces = new System.Collections.Generic.List<Texture>(); foreach (var a in tea.Actors) if (faces.Count < 4 && a.St != "way" && (teaSight < 0 || (teaSight == URN ? a.Keeps : a.Seat >= 0 && Teahouse.TableOf(a.Seat) == teaSight)) && folkView != null && folkView.Face(View.Folk.People.IndexOf(a.F)) is Texture face) faces.Add(face);
            float pic = 42 * u, pad = 7 * u, most = right - w - 24 * u - s - left - 3 * pad - 6 * u, side = faces.Count * (pic + 3 * u); while (faces.Count > 0 && side > most * .5f) { faces.RemoveAt(faces.Count - 1); side = faces.Count * (pic + 3 * u); } float tw = Mathf.Min(most - side, Mathf.Max(titleStyle.CalcSize(new GUIContent(name)).x, bcardLine.CalcSize(new GUIContent(teaSays)).x + 2 * u)), lh = bcardLine.CalcHeight(new GUIContent(teaSays), tw), h = Mathf.Max(pic, 22 * u + lh) + 2 * pad;
            var bar = new Rect(left, bottom - h, side + tw + 2 * pad + (faces.Count > 0 ? pad : 0) + 6 * u, h); drawn.Add(bar); IslandUI.Lay(bar, box); for (int k = 0; k < faces.Count; k++) GUI.DrawTexture(new Rect(left + pad + k * (pic + 3 * u), bar.y + (h - pic) * .5f, pic, pic), faces[k]);
            float x = left + side + (faces.Count > 0 ? 2 * pad : pad) + 2 * u, y = bar.y + (h - 22 * u - lh) * .5f - 1 * u; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(x, y, tw, Lettering.High(titleStyle, 22 * u)), name, titleStyle); GUI.Label(new Rect(x, y + 22 * u, tw, lh), teaSays, bcardLine);
        }
    }
}
