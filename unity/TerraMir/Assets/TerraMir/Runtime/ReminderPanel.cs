// Step U720: messages of the phone when an expedition or a long building has ended (Core/Reminders, Runtime/Phone). The first time something takes
// long a sheet asks whether they are wanted, and only then does the phone ask; the menu turns them on and off.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const string REMIND = "TerraMir.Remind";   // 0: not asked yet, 1: wanted, -1: not
        bool remindOpen; float remindNext; int? remind;
        int Remind { get => remind ??= PlayerPrefs.GetInt(REMIND, 0); set { remind = value; PlayerPrefs.SetInt(REMIND, value); PlayerPrefs.Save(); } }

        // the game goes to the background, or comes back
        void Remember(bool away)
        {
            if (!Phone.Tells) return; if (!away || Remind != 1) { Phone.Clear(); return; }
            var trip = View.Voyage; long now = View.Sites.NowSeconds(); string town = View.Chronicle != null && View.Chronicle.Town != "" ? View.Chronicle.Town : "Синий пролив";
            Phone.Plan(town, Reminders.Of(View.Sites, trip.Exploring ? trip.Goal : 0, trip.Due, now, (long)DateTimeOffset.Now.Offset.TotalSeconds, d => View.Birthdays != null && View.Birthdays.In(d, out int k, out bool kid) ? kid ? Doings.KidName(k) : Folk.Name(k) : null));
        }

        void RemindTurn()
        {
            if (Remind != 0 || !Phone.Tells || Time.unscaledTime < remindNext) return; remindNext = Time.unscaledTime + 4;
            if (Rig.Walk != null || Placing || fingerDown || earthMode || clearMode || buildMode || Works.Op != null || brOp != null || stOp != null || View.Photo || stageNew != 0 || stageOpen || helloOpen || welcomeOpen || Reading || shopOpen || stocksOpen || settingsOpen) return;
            var trip = View.Voyage; if (Reminders.Worth(View.Sites, trip.Exploring ? trip.Goal : 0, trip.Due, View.Sites.NowSeconds())) { remindOpen = true; SoundView.Now?.Sounds.Hello(); }
        }

        void DrawRemind(float u, float left, float right, float top, float bottom)
        {
            const string WORDS = "Экспедиции и большие стройки идут часами, даже когда игра закрыта. Прислать уведомление, когда всё будет готово? Ночью телефон молчит.";
            JournalStyles(u); float wide = Mathf.Min(right - left, 520 * u), pic = 84 * u, tw = wide - 30 * u - pic - 14 * u, th = label.CalcHeight(new GUIContent(WORDS), tw), high = Mathf.Max(pic, th) + 12 * u; bool stay = true;
            if (!(SheetOf("Напомнить об окончании?", wide, high + 42 * u, left, right, top, bottom, u, ref stay) is Rect view)) { Answer(false); return; }
            var box = new Rect(view.x, view.y, pic, pic); GUI.Box(box, GUIContent.none, hintStyle); var tex = AnyPicture("boat"); if (tex != null) GUI.DrawTexture(new Rect(box.x + 6 * u, box.y + 6 * u, pic - 12 * u, pic - 12 * u), tex);
            GUI.Label(new Rect(view.x + pic + 14 * u, view.y, tw, th), WORDS, label); float half = (view.width - 6 * u) / 2, y = view.y + high;
            if (GUI.Button(new Rect(view.x, y, half, 42 * u), "Напоминать", btnOn)) { Answer(true); return; }
            if (GUI.Button(new Rect(view.x + half + 6 * u, y, half, 42 * u), "Не нужно", btn)) Answer(false);
        }

        void Answer(bool yes, bool menu = false)
        {
            remindOpen = false; Remind = yes ? 1 : -1; if (!yes) { Phone.Clear(); Toast(menu ? "Напоминания выключены" : "Включить напоминания можно в меню", false, 3); return; }
            StartCoroutine(Phone.Ask(ok => { if (!ok) { Remind = -1; if (menu) Phone.Settings(); } Toast(ok ? "Телефон сообщит, когда всё будет готово" : "Уведомления для игры выключены в настройках телефона", !ok, 3.6f); }));
        }

        // the menu's button
        void RemindSwitch() => Answer(Remind != 1, true);   // the phone does not ask again once it was refused, so then its settings are opened
    }
}
