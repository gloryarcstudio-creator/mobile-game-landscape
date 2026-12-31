// Step U1219: the page «Мои снимки» (Core/Snaps): all the photographs of the player, the newest first, from the chronicle and from the screen where one is taken; a touch shows one large, to be sent, put away or looked through one after the other.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool snapsOpen, snapsSure; string snapsBig; Vector2 snapsScroll; const string SNAPS_NONE = "Здесь будут ваши фотографии. Нажмите «Снимок» в меню, на прогулке или в гостях, выберите кадр и сохраните его";

        void OpenSnaps() { snapsOpen = true; snapsSure = false; snapsBig = null; snapsScroll = Vector2.zero; }
        void ShutSnaps() { if (!snapsOpen) return; snapsOpen = snapsSure = false; snapsBig = null; Snapshots.Forget(); }

        void DrawSnaps(float u, float left, float right, float top, float bottom)
        {
            var all = Snapshots.All; if (snapsBig != null) { if (all.Contains(snapsBig)) { DrawOwn(all, u, left, right, top, bottom); return; } snapsBig = null; } bool stay = true; JournalStyles(u); AlbumStyles(u); const int ACROSS = 4; float wide = 650 * u, step = 124 * u, high = all.Count == 0 ? 116 * u : ((all.Count + ACROSS - 1) / ACROSS) * step + 4 * u;
            if (!(SheetOf("Мои снимки", wide, high, left, right, top, bottom, u, ref stay, Snaps.Count(all.Count)) is Rect view)) { ShutSnaps(); return; }
            if (all.Count == 0) { GUI.Label(new Rect(view.x, view.y + 4 * u, view.width, 48 * u), SNAPS_NONE, rowSub); if (!View.Photo && Key(new Rect(view.x, view.y + 60 * u, 190 * u, 42 * u), "camera", "Сделать снимок")) { ShutSnaps(); OpenSnap(); } return; }
            float w = Inner(view, high, u), cell = w / ACROSS; Draw(view, ref snapsScroll, 0, high); snapsScroll = GUI.BeginScrollView(view, snapsScroll, new Rect(0, 0, w, high)); var now = DateTime.Now;
            for (int k = 0; k < all.Count; k++)
            {
                var r = new Rect(k % ACROSS * cell + 3 * u, k / ACROSS * step + 2 * u, cell - 6 * u, step - 6 * u); if (r.yMax < snapsScroll.y || r.y > snapsScroll.y + view.height || !Snaps.Read(all[k], out var taken, out var kind)) continue; var pic = Snapshots.Photo(all[k], true); float a = pic != null ? pic.width / (float)Mathf.Max(1, pic.height) : kind == Postcard.Of.Square ? 1 : kind == Postcard.Of.Story ? .5625f : 1.5f, edge = kind == Postcard.Of.Card ? 0 : 4 * u, room = r.height - 20 * u, ph = Mathf.Min(room - 2 * edge, (r.width - 2 * edge) / a), pw = ph * a;
                Print(new Rect(r.x + (r.width - pw) / 2 - edge, r.y + (room - ph) / 2 - edge, pw + 2 * edge, ph + 2 * edge), pic, edge, true); GUI.Label(new Rect(r.x, r.yMax - 18 * u, r.width, 18 * u), Snaps.When(taken, now), albumName); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { snapsBig = all[k]; snapsSure = false; SoundView.Now?.Sounds.Tap(); }
            }
            GUI.EndScrollView();
        }

        // one of them large, and what to do with it
        void DrawOwn(System.Collections.Generic.List<string> all, float u, float left, float right, float top, float bottom)
        {
            JournalStyles(u); int at = all.IndexOf(snapsBig); Snaps.Read(snapsBig, out var taken, out var kind); var whole = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(whole); Shade(whole, .05f, .10f, .11f, .90f); var pic = Snapshots.Photo(snapsBig, false); if (pic == null) pic = Snapshots.Photo(snapsBig, true); float column = 178 * u, edge = kind == Postcard.Of.Card ? 0 : 6 * u, aw = right - left - column, ah = bottom - top - 12 * u, a = pic != null ? pic.width / (float)pic.height : 1.5f, w = Mathf.Min(aw - 2 * edge, (ah - 2 * edge) * a), h = w / a;
            Print(new Rect(left + (aw - w) / 2 - edge, (top + bottom - h) / 2 - edge, w + 2 * edge, h + 2 * edge), pic, edge, true);
            float x = right - column + 14 * u, wide = column - 14 * u, row = 48 * u, half = (wide - 8 * u) / 2, y = (top + bottom) / 2 - (Phone.Keeps ? 2.4f : 1.9f) * row; snapsDay ??= new GUIStyle(rowText) { alignment = TextAnchor.MiddleCenter, wordWrap = true }; snapsDay.fontSize = rowText.fontSize; snapsDay.normal.textColor = new Color(.98f, .95f, .87f); GUI.Label(new Rect(x, y, wide, 40 * u), Snaps.When(taken, DateTime.Now), snapsDay); y += row;
            if (Key(new Rect(x, y, half, 42 * u), "prev", "", false, at > 0, false, "Новее")) { snapsBig = all[at - 1]; snapsSure = false; return; } if (Key(new Rect(x + half + 8 * u, y, half, 42 * u), "next", "", false, at < all.Count - 1, false, "Раньше")) { snapsBig = all[at + 1]; snapsSure = false; return; } y += row;
            if (Phone.Keeps) { if (Key(new Rect(x, y, wide, 42 * u), "letter", "Отправить")) SendOwn(snapsBig); y += row; }
            if (Key(new Rect(x, y, wide, 42 * u), "rub", snapsSure ? "Точно убрать?" : "Убрать", snapsSure)) { if (!snapsSure) snapsSure = true; else { string next = at + 1 < all.Count ? all[at + 1] : at > 0 ? all[at - 1] : null; Snapshots.Remove(snapsBig); snapsBig = next; snapsSure = false; Toast("Снимок убран из игры. В галерее телефона он остаётся", false, 3); return; } } y += row;
            if (Key(new Rect(x, y, wide, 42 * u), "home", "Все снимки")) { snapsBig = null; snapsSure = false; }
        }
        GUIStyle snapsDay;

        // where the gallery still has it, that one is sent; else it is put there once more
        void SendOwn(string name)
        {
            string place = Snapshots.Place(name); if (place == "" || !Phone.There(place)) { place = ""; try { var jpg = Snapshots.Bytes(name); Snaps.Read(name, out var taken, out _); if (jpg != null) place = Phone.Keep(jpg, Postcard.File(taken)); } catch (Exception e) { Debug.LogWarning("TerraMir: the photograph: " + e.Message); } if (place != "") Snapshots.Note(name, place); }
            if (place == "" || !Phone.Send(place, "Снимок долины")) Toast("Не получилось открыть список приложений", true, 3);
        }

        // the last photograph beside the round button leads to all of them
        void LastSnap(Rect r, float u)
        {
            var all = Snapshots.All; if (all.Count == 0) return; drawn.Add(r); if (Event.current.type == EventType.Repaint) { var pic = Snapshots.Photo(all[0], true); float e = 2.5f * u; var was = GUI.color; GUI.color = new Color(1, .98f, .92f, was.a); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = was; if (pic != null) { float a = pic.width / (float)Mathf.Max(1, pic.height), cx = a > 1 ? 1 / a : 1, cy = a > 1 ? 1 : a; GUI.DrawTextureWithTexCoords(new Rect(r.x + e, r.y + e, r.width - 2 * e, r.height - 2 * e), pic, new Rect((1 - cx) / 2, (1 - cy) / 2, cx, cy)); } }
            if (GUI.Button(r, new GUIContent("", "Мои снимки"), GUIStyle.none)) { OpenSnaps(); SoundView.Now?.Sounds.Tap(); }
        }
    }
}
