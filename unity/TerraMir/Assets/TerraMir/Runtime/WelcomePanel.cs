// Step U710: the sheet «С возвращением», opened when the game has been closed for ten minutes or more: the coins in the tills with their two buttons, what has
// been built, the shore that was explored, the seals of the port bank, and what is still going on. Before, a message of five seconds told of the coins only.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        readonly News news = new News(); bool scene;   // said while a sheet was open, or while another message is read (Core/News)
        bool welcomeSays; Away welcome; bool welcomeOpen; Vector2 welcomeScroll; long pausedAt;

        bool Welcome(Away a) { if (a == null) return false; welcome = a; welcomeOpen = true; welcomeScroll = Vector2.zero; return true; }

        // the messages that came while the sheet was open, one after another once it is closed
        // step U718: news of the valley waits while a sheet in the middle is read or an answer to the player's press stands, and lets the news before it be read;
        // the last few of it are kept. What answers a press is said at once
        // step U839: what the settlement itself says stands for its whole time and goes before the valley's scenes
        bool pressing, toastTells; float toastFrom;
        void Scene(string msg, float seconds) { scene = true; try { Toast(msg, false, seconds); } finally { scene = false; } }
        bool Later => View.Land.ArtRevision >= 455 && (Reading || Time.unscaledTime < toastUntil && (toastTells || Time.unscaledTime < toastFrom + News.LEAST));
        bool Reading => View.Land.ArtRevision >= 455 && (View.Photo || campaignOpen || journalOpen || tradeOpen || shipOpen || decorOpen || finaleOpen || howOpen || moveOpen || dressOpen || lifeOpen || petOpen);
        void SayHeld()
        {
            bool away = Engaged; if (!news.Any || (welcomeOpen || stageOpen || helloOpen || remindOpen) && Rig.Walk == null || Shown || Reading) return; if (Time.unscaledTime < toastUntil && (toastTells || !news.OwnWaits || Time.unscaledTime < toastFrom + News.LEAST)) return;
            if (news.Next(Time.unscaledTime, out var item, away)) Say(item);
        }

        void DrawWelcome(float u, float left, float right, float top, float bottom) { welcomeSays = true; WelcomeRows(u, left, right, top, bottom); welcomeSays = false; }
        void WelcomeRows(float u, float left, float right, float top, float bottom)
        {
            var town = View.Sites; var campaign = town.Campaign; var a = welcome; long now = town.NowSeconds(); int coins = campaign.Waiting(now), seals = town.ReadySeals(now); string trip = View.Voyage.Goal != a.Land ? View.Voyage.TripLine() : ""; a.Going.RemoveAll(b => b.Done || !town.List.Contains(b));
            int shown = Mathf.Min(a.Built.Count, 5), rows = shown + a.Places.Count + a.Boats.Count + (a.Built.Count > shown ? 1 : 0) + (a.Land > 0 ? 1 : 0) + (seals > 0 ? 1 : 0) + (a.Going.Count > 0 ? 1 : 0) + (trip != "" ? 1 : 0); float step = 56 * u, total = rows * step + (coins > 0 ? 100 * u : 0) + 4 * u;
            if (!(SheetOf("С возвращением!", 600 * u, total, left, right, top, bottom, u, ref welcomeOpen, Away.Text(a.Gone)) is Rect view)) return; float wide = Inner(view, total, u), y = 0; Draw(view, ref welcomeScroll, 0, total); welcomeScroll = GUI.BeginScrollView(view, welcomeScroll, new Rect(0, 0, wide, total));
            bool Row(Texture pic, string name, string more, string act, bool tick) { bool hit = SheetRow(new Rect(0, y, wide, 50 * u), pic, name, more, -1, act, true, tick, u); y += step; return hit; }
            void See(Building b) { welcomeOpen = false; selB = b; Rig.FlyTo(b.I + 1, b.J + 1, 18); }
            if (coins > 0)
            {
                Row(AnyPicture("songcourt"), "Кассы досуга", "накопилось " + coins + " " + IslandCampaign.CoinWord(coins), "", false); y -= 4 * u; float half = (wide - 6 * u) / 2; bool was = GUI.enabled;
                if (GUI.Button(new Rect(0, y, half, 38 * u), "Забрать " + coins, btnOn)) { int got = campaign.CollectAll(); View.SaveNow(); Toast("Выручка собрана: +" + got + " " + IslandCampaign.CoinWord(got), false, 2.6f); }
                GUI.enabled = was && town.AdsLeft > 0; if (GUI.Button(new Rect(half + 6 * u, y, half, 38 * u), "×2 за рекламу · +" + 2 * coins, btn)) { int got = campaign.CollectAllDoubled(); if (got > 0) { View.SaveNow(); Toast("Выручка удвоена: +" + got + " " + IslandCampaign.CoinWord(got), false, 2.6f); } }
                GUI.enabled = was; y += 48 * u;
            }
            if (a.Land > 0 && Row(AnyPicture("boat"), Voyage.LANDS[a.Land].Name, "берег разведан", "Показать", false)) { welcomeOpen = false; if (!ShowShore(a.Land)) Rig.FlyTo((float)Voyage.LANDS[a.Land].Cx, (float)Voyage.LANDS[a.Land].Cz, 34); }
            foreach (int p in a.Places) if (Row(OldPicture(p), Mysteries.LIST[p].Name, "место восстановлено, там ждёт подарок", "Показать", false)) { welcomeOpen = false; ToPlace(p); }
            foreach (int p in a.Boats) if (Row(AnyPicture(Neighbours.LIST[p].Pic), Neighbours.LIST[p].Name, "лодка вернулась с ответом", "Прочесть", false)) { welcomeOpen = false; OpenLetters(); }      // step U896
            for (int k = 0; k < shown; k++) { var b = a.Built[k]; if (Row(AnyPicture(b.T), Construction.DisplayName(b), b.Lvl >= 2 ? "улучшено" : "достроено", "Показать", false)) See(b); }
            if (a.Built.Count > shown) Row(AnyPicture("hall"), "И ещё построек: " + (a.Built.Count - shown), "", "", true);
            if (seals > 0 && Row(AnyPicture("portbank"), "Портовый банк", "готово марок: " + seals, "Забрать", false)) { int got = town.CollectSeals(); if (got > 0) { View.SaveNow(); Toast("Получено марок: " + got, false); } }
            if (a.Going.Count > 0 && Row(AnyPicture(a.Going[0].T), "Строится: " + a.Going.Count, "ближайшее через " + Construction.LeftText(Math.Max(1, town.LeftSeconds(a.Going[0]))), "Показать", false)) See(a.Going[0]);
            if (trip != "" && Row(AnyPicture("boat"), "Экспедиция", trip, "На карту", false)) { welcomeOpen = false; OpenCampaign(2); }
            GUI.EndScrollView();
        }
    }
}
