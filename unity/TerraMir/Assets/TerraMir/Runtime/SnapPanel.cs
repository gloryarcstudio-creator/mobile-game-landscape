// Step U842: the screen for a photograph of the valley. The buttons are gone, the map moves as always; at the left the shapes a picture can have (what will not be on it is dark, a postcard lies as it will
// be), at the right the light, the turning and the round button. Afterwards the picture is shown, to be kept in the phone's gallery or sent.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        static readonly string[] HOURS = { "sun", "dusk", "moon" }, HOUR = { "День", "Закат", "Ночь" }; const string SNAP = "TerraMir.Snap"; bool snapBar, snapHid, snapOpen, snapWhole, snapKept, snapHeard; string snapPlace = ""; float snapFlash = -9; Postcard.Of? snapKind;
        Postcard.Of SnapKind { get => snapKind ??= (Postcard.Of)Mathf.Clamp(PlayerPrefs.GetInt(SNAP, (int)Postcard.Of.Card), 0, 3); set { snapKind = value; PlayerPrefs.SetInt(SNAP, (int)value); PlayerPrefs.Save(); } }
        string Town => View.Chronicle?.Town ?? "";

        void OpenSnap() { SetPhoto(true); SnapBar(true); bool was = pressing; pressing = true; Toast("Двигайте карту. Круглая кнопка делает снимок", false, 4.2f); pressing = was; }
        // step U922: while a photograph is chosen nothing lies on it: what happens in the valley is not told, what concerns the player is told afterwards, and a hint stands beside the frame
        bool Still => View.Photo && View.Land.ArtRevision >= 455; float snapRoom;
        void SnapBar(bool on) { snapBar = on; snapHid = !on; photoIdle = 0; }
        void LeaveSnap() { ShutSnaps(); snapBar = snapHid = snapOpen = snapWhole = false; SnapView.Now?.Leave(); }
        void HearSnap(SnapView snap)
        {
            if (snapHeard) return; snapHeard = true;
            snap.Taken += ok => { if (finaleOpen) { ShowFinale(); return; } if (!View.Photo) { snap.Leave(); return; } snapOpen = ok; snapKept = false; snapPlace = ""; if (!ok) Toast("Снимок не получился. Попробуйте ещё раз", true, 3); };      // step U852: the finale takes one too
        }
        void DropPrint() { snapOpen = snapWhole = snapKept = false; snapPlace = ""; SnapView.Now?.Drop(); }

        void DrawSnap(float u, float left, float right, float top, float bottom)
        {
            var snap = SnapView.Now; if (snap == null) return; HearSnap(snap);
            if (snapOpen && snap.Print != null) { DrawPrint(snap, u, left, right, top, bottom); return; } if (snapsOpen) { DrawSnaps(u, left, right, top, bottom); return; }      // step U1219
            float sw = Screen.width, sh = Screen.height; var kind = SnapKind; var q = Postcard.Window(kind, sw, sh, 9 * u, left + 152 * u); var window = new Rect((float)q.X, (float)q.Y, (float)q.W, (float)q.H); bool paint = Event.current.type == EventType.Repaint;
            if (kind == Postcard.Of.Card) snap.Lay(Town, View.Folk.People.Count, DateTime.Now);
            var whole = window; if (kind == Postcard.Of.Card) { float k = window.width / Postcard.SEEN; whole = new Rect(window.x - Postcard.LEFT * k, window.y - Postcard.TOP * k, Postcard.WIDE * k, Postcard.HIGH * k); }
            snapRoom = kind == Postcard.Of.Screen ? 190 * u : Mathf.Clamp(whole.x - left - 10 * u, 128 * u, 240 * u); if (paint && !snap.Busy)
            {
                var was = GUI.color; GUI.color = new Color(.05f, .10f, .11f, .55f); void Dim(float x, float y, float w, float h) { if (w > 0 && h > 0) GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture); }
                if (kind != Postcard.Of.Screen) { Dim(0, 0, sw, whole.y); Dim(0, whole.yMax, sw, sh - whole.yMax); Dim(0, whole.y, whole.x, whole.height); Dim(whole.xMax, whole.y, sw - whole.xMax, whole.height); }
                GUI.color = was; if (kind == Postcard.Of.Card && snap.Frame != null) GUI.DrawTexture(whole, snap.Frame);
                else if (kind != Postcard.Of.Screen) { GUI.color = new Color(1, .97f, .90f, .9f); float e = Mathf.Max(1, 1.5f * u); Dim(whole.x - e, whole.y - e, whole.width + 2 * e, e); Dim(whole.x - e, whole.yMax, whole.width + 2 * e, e); Dim(whole.x - e, whole.y, e, whole.height); Dim(whole.xMax, whole.y, e, whole.height); GUI.color = was; }
            }

            float wide = 128 * u, row = 44 * u, y = bottom - 4 * row + 6 * u; if (Key(new Rect(left, top, wide, 38 * u), "home", "Закрыть")) { SetPhoto(false); return; }
            foreach (var k in Postcard.ALL) { if (Key(new Rect(left, y, wide, 38 * u), Postcard.Sign(k), Postcard.Name(k), k == kind) && k != kind) SnapKind = k; y += row; }

            double light = EveningView.Hold >= 0 ? EveningView.Hold : EveningView.Eve; int hour = light < .2 ? 0 : light < .7 ? 1 : 2;      // step U904: a day, a sunset or a night
            for (int k = 0; k < 3; k++) if (Key(new Rect(right - (142 - 49 * k) * u, top, 44 * u, 38 * u), HOURS[k], "", k == hour, true, false, HOUR[k])) EveningView.Hold = k == 0 ? 0 : k == 1 ? SunPath.SUNSET : 1;
            if (Key(new Rect(right - 44 * u, bottom - 38 * u, 44 * u, 38 * u), "eye", "", false, true, false, "Без кнопок")) { SnapBar(false); Toast("Кнопки спрятаны. Короткое нажатие вернёт их", false, 3); } LastSnap(new Rect(right - 100 * u, bottom - 46 * u, 46 * u, 46 * u), u);
            float s = 44 * u, big = 78 * u, mid = (top + bottom) / 2; rotL = new Rect(right - s, mid - big / 2 - s - 10 * u, s, s); rotR = new Rect(right - s, mid + big / 2 + 10 * u, s, s); Key(rotL, "left", "", false, true, false, "↺"); Key(rotR, "right", "", false, true, false, "↻"); if (Rig.Walk == null) LeanKey(new Rect(right - s, rotR.yMax + 10 * u, s, s));
            var round = new Rect(right - big, mid - big / 2, big, big); drawn.Add(round); if (GUI.Button(round, new GUIContent("", "Снять"), GUIStyle.none) && snap.Take(kind, window.height, Town, View.Folk.People.Count, DateTime.Now)) { snapFlash = Time.unscaledTime; SoundView.Now?.Sounds.Shutter(); toastMsg = null; }
            if (paint) Glyph(round, "shutter", false, 1, snap.Busy ? .90f : 1);
            Flash();
        }

        // step U907: the view from the shore or from above
        void LeanKey(Rect r) { bool low = Rig.Low; if (Key(r, low ? "above" : "horizon", "", false, true, false, low ? "Вид сверху" : "Наклон")) { Rig.Lean(!low); SoundView.Now?.Sounds.Tap(); } }

        // the photograph on the table, and what to do with it
        void DrawPrint(SnapView snap, float u, float left, float right, float top, float bottom)
        {
            var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all); Shade(all, .05f, .10f, .11f, snapWhole ? 1 : .86f); float column = snapWhole ? 0 : 168 * u, a = snap.Print.width / (float)snap.Print.height, edge = snapWhole || snap.Kind == Postcard.Of.Card ? 0 : 6 * u;
            float aw = (snapWhole ? Screen.width : right - left - column), ah = snapWhole ? Screen.height : bottom - top - 12 * u, w = Mathf.Min(aw - 2 * edge, (ah - 2 * edge) * a), h = w / a; var at = snapWhole ? new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h) : new Rect(left + (aw - w) / 2 - edge, (top + bottom - h) / 2 - edge, w + 2 * edge, h + 2 * edge);
            if (snapWhole) { GUI.DrawTexture(at, snap.Print); if (GUI.Button(all, GUIContent.none, GUIStyle.none)) snapWhole = false; return; }
            In(Slot.Sheet, "print", 0, 0, RISE * u); if (GUI.Button(at, GUIContent.none, GUIStyle.none)) snapWhole = true; Print(at, snap.Print, edge);
            float x = right - column + 14 * u, wide = column - 14 * u, row = 48 * u, y = (top + bottom) / 2 - (Phone.Keeps ? 2 : 1.5f) * row;
            if (Key(new Rect(x, y, wide, 42 * u), "keep", snapKept ? "Сохранено ✓" : "Сохранить", !snapKept, !snapKept)) Keep(snap); y += row;
            if (Phone.Keeps) { if (Key(new Rect(x, y, wide, 42 * u), "letter", "Отправить")) { if ((snapKept || Keep(snap)) && !Phone.Send(snapPlace, "Снимок долины")) Toast("Не получилось открыть список приложений", true, 3); } y += row; }
            if (Key(new Rect(x, y, wide, 42 * u), "camera", "Ещё снимок")) DropPrint(); y += row; if (Key(new Rect(x, y, wide, 42 * u), "home", "Закрыть")) SetPhoto(false);
        }

        bool Keep(SnapView snap)
        {
            string place = ""; var now = DateTime.Now; if (Phone.Gallery) try { place = Phone.Keep(snap.Print.EncodeToJPG(92), Postcard.File(now)); } catch (Exception e) { Debug.LogWarning("TerraMir: the photograph: " + e.Message); }
            bool own = Snapshots.Keep(snap.Print, snap.Kind, now, place); snapKept = place != "" || own; snapPlace = place; Toast(snapKept ? place == "" ? "Снимок сохранён в «Моих снимках»" : own ? "Снимок сохранён в галерее телефона и в «Моих снимках»" : "Снимок сохранён в галерее, в альбоме «Синий пролив»" : "Не получилось сохранить снимок. Проверьте, есть ли место в телефоне", !snapKept, 4); return snapKept;
        }
    }
}
