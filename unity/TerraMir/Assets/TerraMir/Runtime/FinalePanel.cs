// The sheet after the last goal and the view without buttons (step U646): openFinale() and setPhoto() of the prototype. Step U852: the camera goes to the settlement, takes its postcard, and the sheet
// shows it with what has been achieved in pictures; it can be kept, sent, and opened again from the journal.
using System;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool finaleOpen, finaleShown, finaleNaming, finaleWhole, finaleFeast; float finaleAt = -1, finaleShot = -1, finaleFrom;      // finaleAt: when it opens, 0.9 s after the last goal; finaleShot: when the postcard is taken, afterwards until when it is waited for
        System.Collections.Generic.List<Outcome.Tile> finaleTiles; Vector2 finaleScroll; GUIStyle tileNumber, tileWords; float tileU;
        float photoIdle;

        void SetPhoto(bool on)
        {
            View.Photo = on; photoIdle = 0; snapBar = false;
            if (!on) { EveningView.Hold = -1; LeaveSnap(); Toast("Кнопки вернулись", false, 1.2f); return; }
            if (finaleOpen) CloseFinale(); journalOpen = tradeOpen = shipOpen = decorOpen = stocksOpen = settingsOpen = shopOpen = campaignOpen = false;
            SetEarth(false); clearMode = false; SetBuild(false); selB = null; View.Picked = null; View.PickedKid = null; CloseSight();
            Toast("Кнопки спрятаны. Двигайте карту как обычно, а короткое нажатие вернёт кнопки", false, 4.2f);
        }

        // while the buttons are hidden and nobody touches the map, the camera slowly goes round
        void PhotoTurn()
        {
            if (finaleAt > 0 && Time.unscaledTime >= finaleAt && Rig.Walk == null && !Placing && !fingerDown && Works.Op == null && brOp == null && stOp == null && !stageOpen && !welcomeOpen && !helloOpen && !remindOpen) { finaleAt = -1; OpenFinale(true); }
            FinaleTurn(); if (!View.Photo || snapBar) return;
            if (Input.touchCount > 0 || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.mouseScrollDelta.y != 0) photoIdle = 0;
            else if ((photoIdle += Mathf.Min(Time.unscaledDeltaTime, .1f)) > 2.5f) Rig.yaw += Mathf.Min(Time.deltaTime, .1f) * .035f;
        }

        // feast: right after the last goal, with the great festival at the hall
        void OpenFinale(bool feast)
        {
            if (View.Photo) SetPhoto(false);
            journalOpen = tradeOpen = shipOpen = decorOpen = stocksOpen = settingsOpen = shopOpen = campaignOpen = howOpen = moveOpen = false; if (dressOpen) CloseWardrobe(); if (lifeOpen) CloseLife(); if (petOpen) ClosePet();
            SetEarth(false); clearMode = false; SetBuild(false); selB = null; View.Picked = null; View.PickedKid = null; CloseSight();
            finaleOpen = true; finaleShown = finaleNaming = finaleWhole = snapKept = false; snapPlace = ""; finaleFeast = feast; finaleScroll = Vector2.zero; if (feast) View.Folk.StartFest(22);
            var (x, z, dist) = Outcome.Middle(View.Sites, Guide.HallI + 1, Guide.HallJ + 1); Rig.FlyTo((float)x, (float)z, (float)dist, false, true); finaleShot = Time.unscaledTime + 1.7f;
        }

        void FinaleTurn()
        {
            if (!finaleOpen || finaleShown || Time.unscaledTime < finaleShot) return; var snap = SnapView.Now;
            if (snap != null && !finaleWhole)      // the first time: the postcard; it is put together beside the game
            {
                HearSnap(snap); finaleWhole = true; finaleShot = Time.unscaledTime + 5; var q = Postcard.Window(Postcard.Of.Card, Screen.width, Screen.height, 9 * U);
                if (snap.Take(Postcard.Of.Card, q.H, Town, View.Folk.People.Count, DateTime.Now)) { snapFlash = Time.unscaledTime; SoundView.Now?.Sounds.Shutter(); return; }
            }
            ShowFinale();
        }
        void ShowFinale()
        {
            finaleWhole = false; if (finaleShown) return; finaleShown = true; finaleFrom = Time.unscaledTime; finaleTiles = Outcome.Of(View.Land, View.Sites, View.Folk.People.Count, View.Folk.Journal, View.Notebook); SoundView.Now?.Sounds.Hello();
        }
        void CloseFinale() { finaleOpen = finaleShown = finaleNaming = finaleWhole = false; SnapView.Now?.Leave(); }

        void DrawFinale(float u, float left, float right, float top, float bottom)
        {
            var all = new Rect(0, 0, Screen.width, Screen.height); if (!finaleShown) { drawn.Add(all); Flash(); return; }      // on the way to the settlement: only the view
            var snap = SnapView.Now; var print = snap != null ? snap.Print : null;
            if (finaleWhole && print != null)
            {
                drawn.Add(all); Shade(all, .05f, .10f, .11f, 1); float a = print.width / (float)print.height, pw = Mathf.Min(Screen.width, Screen.height * a); GUI.DrawTexture(new Rect((Screen.width - pw) / 2, (Screen.height - pw / a) / 2, pw, pw / a), print); if (GUI.Button(all, GUIContent.none, GUIStyle.none)) finaleWhole = false; return;
            }
            Aim(u); if (tileNumber == null || tileU != u) { tileU = u; tileNumber = new GUIStyle(aimName) { fontSize = Mathf.RoundToInt(17 * u), alignment = TextAnchor.LowerLeft, wordWrap = false }; tileWords = new GUIStyle(label) { fontSize = Mathf.RoundToInt(13 * u), alignment = TextAnchor.UpperLeft, wordWrap = false }; tileNumber.padding = tileWords.padding = new RectOffset(0, 0, 0, 0); }
            int across = Outcome.Across(finaleTiles.Count), rows = (finaleTiles.Count + across - 1) / across; float gap = 6 * u, tile = 48 * u, foot = 50 * u, below = 10 * u + rows * (tile + gap) - gap;
            float wide = Mathf.Min(right - left, 680 * u), iw = wide - 30 * u, card = print != null ? Mathf.Min(Mathf.Min(270 * u, iw * .44f), Mathf.Max(210 * u, (bottom - top - 106 * u - foot - below) * 1.5f)) : 0, tx = card > 0 ? card + 14 * u : 0; string one = View.Folk.Journal.FinaleText(), two = Journal.FINALE_AFTER;
            float h1 = label.CalcHeight(new GUIContent(one), iw - tx), h2 = label.CalcHeight(new GUIContent(two), iw - tx), high = Mathf.Max(card / 1.5f + 4 * u, h1 + 8 * u + h2); float total = high + below;
            if (!(SheetOf((Town != "" ? "«" + Town + "»" : "Поселение") + " расцвело", 680 * u, total + foot, left, right, top, bottom, u, ref finaleOpen) is Rect view)) { CloseFinale(); return; }
            var keys = new Rect(view.x, view.yMax - 44 * u, view.width, 42 * u); view.height -= foot; float w = Inner(view, total, u); Draw(view, ref finaleScroll, 0, total); finaleScroll = GUI.BeginScrollView(view, finaleScroll, new Rect(0, 0, w, total));
            if (card > 0) { var at = new Rect(1 * u, 1 * u, card, card / 1.5f); if (GUI.Button(at, GUIContent.none, GUIStyle.none)) finaleWhole = true; var was = GUI.color; for (int k = 1; k < 4; k++) { GUI.color = new Color(.22f, .15f, .08f, .10f * was.a); GUI.DrawTexture(new Rect(at.x - (3 - k) * u, at.y + k * u, at.width + (5 - k) * u, at.height + (3.5f - k * .5f) * u), Texture2D.whiteTexture); } GUI.color = was; GUI.DrawTexture(at, print); }
            float ty = Mathf.Max(0, (high - h1 - 8 * u - h2) / 2); GUI.Label(new Rect(tx, ty, iw - tx, h1), one, label); GUI.Label(new Rect(tx, ty + h1 + 8 * u, iw - tx, h2), two, label);
            float y = high + 10 * u, since = Time.unscaledTime - finaleFrom;
            for (int k = 0; k < finaleTiles.Count; k++)
            {
                var t = finaleTiles[k]; int beside = Mathf.Min(across, finaleTiles.Count - k / across * across); float each = (w - gap * (beside - 1)) / beside; var r = new Rect(k % across * (each + gap), y + k / across * (tile + gap), each, tile); GUI.Box(r, GUIContent.none, hintStyle); var pic = new Rect(r.x + 6 * u, r.y + 5 * u, 38 * u, 38 * u);
                if (t.Picture[0] == '@') Glyph(new Rect(pic.x + 2 * u, pic.y + 2 * u, 34 * u, 34 * u), t.Picture.Substring(1), false); else { var tex = AnyPicture(t.Picture); if (tex != null) GUI.DrawTexture(pic, tex); }
                float part = Mathf.Clamp01((since - .25f - .07f * k) / .9f); part = 1 - (1 - part) * (1 - part); GUI.Label(new Rect(r.x + 50 * u, r.y + 3 * u, each - 54 * u, 23 * u), t.Text ?? Mathf.RoundToInt(t.N * part).ToString(), tileNumber); GUI.Label(new Rect(r.x + 50 * u, r.y + 26 * u, each - 54 * u, 20 * u), t.Words, tileWords);      // the numbers run up
            }
            GUI.EndScrollView();
            if (finaleNaming)
            {
                if (nameStyle == null || nameStyle.fontSize != btn.fontSize) nameStyle = new GUIStyle(GUI.skin.textField) { fontSize = btn.fontSize, alignment = TextAnchor.MiddleLeft }; float ok = W("Готово");
                nameIn = GUI.TextField(new Rect(keys.x, keys.y, keys.width - ok - gap, keys.height), nameIn, Chronicle.NAME_MAX, nameStyle);
                if (GUI.Button(new Rect(keys.xMax - ok, keys.y, ok, keys.height), "Готово", btnOn))
                {
                    finaleNaming = false; GUI.FocusControl(null); string told = View.Chronicle.SetTown(nameIn); if (told != null) { Toast(told, false, 3.2f); View.SaveNow(); snapKept = false; snap?.Rename(Town, View.Folk.People.Count, DateTime.Now); }
                }
            }
            else
            {
                bool send = print != null && Phone.Keeps, name = View.Chronicle != null; int n = (print != null ? 1 : 0) + (send ? 1 : 0) + (name ? 1 : 0), at = 0; float kw = (keys.width - gap * (n - 1)) / Mathf.Max(1, n); Rect Next() => new Rect(keys.x + at++ * (kw + gap), keys.y, kw, keys.height);
                if (print != null && Key(Next(), "keep", snapKept ? "Сохранено ✓" : "Сохранить открытку", !snapKept, !snapKept)) { if (Phone.Gallery) Keep(snap); else { finaleWhole = true; Toast("Сделайте снимок экрана кнопками телефона", false, 4); } }
                if (send && Key(Next(), "letter", "Отправить") && (snapKept || Keep(snap)) && !Phone.Send(snapPlace, "Открытка из поселения")) Toast("Не получилось открыть список приложений", true, 3);
                if (name && Key(Next(), "home", Town != "" ? "Переименовать" : "Дать имя")) { finaleNaming = true; nameIn = Town; }
            }
            if (finaleFeast) Confetti(since, u); Flash();
        }
        // the white of the shutter
        void Flash() { float since = Time.unscaledTime - snapFlash; if (Event.current.type != EventType.Repaint || since >= .45f) return; var was = GUI.color; GUI.color = new Color(1, 1, 1, .85f * (1 - since / .45f)); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = was; }
    }
}
