// The sheet after the last goal and the view without buttons (step U646): openFinale() and setPhoto() of the prototype.
using UnityEngine;
using TerraMir.Core;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool finaleOpen, finaleNaming; float finaleAt = -1;      // finaleAt: when it opens, 0.9 s after the last goal
        float photoIdle;

        void SetPhoto(bool on)
        {
            View.Photo = on; photoIdle = 0;
            if (!on) { Toast("Кнопки вернулись", false, 1.2f); return; }
            journalOpen = tradeOpen = shipOpen = decorOpen = stocksOpen = settingsOpen = shopOpen = campaignOpen = finaleOpen = false;
            SetEarth(false); clearMode = false; SetBuild(false); selB = null; View.Picked = null; View.PickedKid = null; CloseSight();
            Toast("Кнопки спрятаны. Двигайте карту как обычно, а короткое нажатие вернёт кнопки", false, 4.2f);
        }

        // while the buttons are hidden and nobody touches the map, the camera slowly goes round
        void PhotoTurn()
        {
            if (finaleAt > 0 && Time.unscaledTime >= finaleAt && !Placing && Works.Op == null) { finaleAt = -1; OpenFinale(); }
            if (!View.Photo) return;
            if (Input.touchCount > 0 || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.mouseScrollDelta.y != 0) photoIdle = 0;
            else if ((photoIdle += Mathf.Min(Time.unscaledDeltaTime, .1f)) > 2.5f) Rig.yaw += Mathf.Min(Time.deltaTime, .1f) * .035f;
        }

        void OpenFinale()
        {
            if (View.Photo) SetPhoto(false);
            journalOpen = tradeOpen = shipOpen = decorOpen = stocksOpen = settingsOpen = shopOpen = campaignOpen = false;
            finaleOpen = true; finaleNaming = false; View.Folk.StartFest(22);
        }

        void DrawFinale(float u, float left, float right, float top, float bottom)
        {
            var all = new Rect(0, 0, Screen.width, Screen.height);
            drawn.Add(all);
            var oldC = GUI.color;
            GUI.color = new Color(0, 0, 0, .45f); GUI.DrawTexture(all, Texture2D.whiteTexture); GUI.color = oldC;
            var J = View.Folk.Journal; var ch = View.Chronicle; string town = ch != null ? ch.Town : "";
            float pad = 14 * u, cw = Mathf.Min(right - left, 520 * u), iw = cw - 2 * pad, gap = 6 * u;
            string a = J.FinaleText(), b = Journal.FINALE_AFTER; var rows = J.FinaleRows();
            float ah = label.CalcHeight(new GUIContent(a), iw), bh = label.CalcHeight(new GUIContent(b), iw), rh = 22 * u;
            float sh = pad + 30 * u + ah + 8 * u + rows.Count * rh + 8 * u + bh + 12 * u + 2 * (40 * u + gap) + pad;
            var card = new Rect((Screen.width - cw) * .5f, Mathf.Max(top, (top + bottom - sh) * .5f), cw, sh);
            GUI.Box(card, GUIContent.none, box); GUI.Box(card, GUIContent.none, box);
            float x = card.x + pad, y = card.y + pad;
            labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(x, y, iw, 26 * u), (town != "" ? "«" + town + "»" : "Поселение") + " расцвело", titleStyle); y += 30 * u;
            GUI.Label(new Rect(x, y, iw, ah), a, label); y += ah + 8 * u;
            foreach (var r in rows) { GUI.Label(new Rect(x, y, iw, rh), "·  " + r, label); y += rh; }
            y += 8 * u; GUI.Label(new Rect(x, y, iw, bh), b, label); y += bh + 12 * u;
            if (finaleNaming)
            {
                if (nameStyle == null || nameStyle.fontSize != btn.fontSize) nameStyle = new GUIStyle(GUI.skin.textField) { fontSize = btn.fontSize, alignment = TextAnchor.MiddleLeft };
                float ok = W("Готово");
                nameIn = GUI.TextField(new Rect(x, y, iw - ok - gap, 40 * u), nameIn, Chronicle.NAME_MAX, nameStyle);
                if (GUI.Button(new Rect(x + iw - ok, y, ok, 40 * u), "Готово", btnOn))
                {
                    finaleNaming = false; GUI.FocusControl(null); string told = ch.SetTown(nameIn);
                    if (told != null) { Toast(told, false, 3.2f); View.SaveNow(); }
                }
            }
            else if (GUI.Button(new Rect(x, y, iw, 40 * u), "Продолжить", btnOn)) finaleOpen = false;
            y += 40 * u + gap;
            bool name = ch != null && town == "" && !finaleNaming; string look = "Полюбоваться без кнопок";
            float half = name ? (iw - gap) * .5f : iw;
            if (name && GUI.Button(new Rect(x, y, half, 40 * u), "Дать имя", btn)) { finaleNaming = true; nameIn = ""; }
            if (GUI.Button(new Rect(x + (name ? half + gap : 0), y, half, 40 * u), look, btn)) SetPhoto(true);
        }
    }
}
