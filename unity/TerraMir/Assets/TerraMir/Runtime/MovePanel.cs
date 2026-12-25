// Step U840: «Перенос мира»: the game as a text (Core/WorldCopy) for another phone, a game that was sent, and the one that was here before. The game whose place is taken is always kept.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool moveOpen; string moveSent, moveSays = "", moveBefore, moveTells = "";      // a game out of the buffer that may be opened, what is said of the buffer; the game before this one and what it is

        void OpenMove()
        {
            moveOpen = true; settingsOpen = false; jScroll = Vector2.zero; moveSent = null; moveSays = ""; moveBefore = SaveStore.Before(); var was = View.Fits(moveBefore); if (was == null) moveBefore = null; else moveTells = WorldCopy.Tells(was);
        }

        void DrawMove(float u, float left, float right, float top, float bottom)
        {
            JournalStyles(u); if (!(SheetOf("Перенос мира", 620 * u, jHigh, left, right, top, bottom, u, ref moveOpen) is Rect view)) return;
            float w = Inner(view, jHigh, u), y = 0; Draw(view, ref jScroll, 0, jHigh); jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, w, jHigh)); bool sends = Phone.Shares; float from = y;
            bool first = Card(ref y, w, view.height, u, "boat", "Забрать мир с собой", "Весь мир станет одним текстом. Пришлите его себе и откройте в этом же окне на другом телефоне. Фотографии блокнота останутся здесь.", -1, sends ? "Отправить" : "Копировать", false, sends ? 92 : 50);
            bool copy = sends ? Act(new Rect(w - 108 * u, from + 49 * u, 102 * u, 36 * u), "Копировать") : first, send = sends && first;
            bool paste = Card(ref y, w, view.height, u, "mailbox", "Открыть присланный мир", moveSays != "" ? moveSays : "Скопируйте присланный текст целиком и нажмите «Вставить».", -1, "Вставить", false), take = false;
            if (moveSent != null) { if (GUI.Button(new Rect(0, y, w, 42 * u), "Открыть этот мир вместо нынешнего", btnOn)) take = true; y += 48 * u; }
            bool back = moveBefore != null && Card(ref y, w, view.height, u, "tower", "Прежний мир", moveTells + ". Нынешний займёт его место, и его тоже можно будет вернуть.", -1, "Вернуть", false);
            jHigh = y; GUI.EndScrollView();

            if (copy || send)
            {
                View.SaveNow(); string text = SaveStore.Current(); if (text == null) { Toast("Не получилось прочитать сохранение", true); return; } text = WorldCopy.Pack(text);
                if (!send || !Phone.Share("Мир «Синего пролива»", text)) { GUIUtility.systemCopyBuffer = text; Toast("Мир скопирован. Вставьте его в письмо или сообщение себе", false, 4); }
            }
            if (paste)
            {
                string json = WorldCopy.Open(GUIUtility.systemCopyBuffer, out moveSays); var s = View.Fits(json); moveSent = s != null ? json : null;
                if (s != null) moveSays = "В буфере: " + WorldCopy.Tells(s); else if (json != null) moveSays = "Этот текст не подходит к нынешней версии игры";
            }
            if (take) { if (View.Take(moveSent, "Мир открыт. Прежний можно вернуть: «Меню», «Перенести мир»")) moveOpen = false; else Toast("Не получилось записать мир, нынешний остался", true); }
            if (back) { if (View.Take(moveBefore, "Прежний мир возвращён")) moveOpen = false; else Toast("Не получилось записать мир, нынешний остался", true); }
        }
    }
}
