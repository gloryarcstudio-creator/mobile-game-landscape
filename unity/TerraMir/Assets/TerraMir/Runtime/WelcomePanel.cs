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
        bool welcomeSays; Away welcome; bool welcomeOpen; Vector2 welcomeScroll; long pausedAt; float welcomeFrom = -1; int welcomeHour, welcomeAs = -1; string welcomeWords = ""; Folk.Person welcomeWho; GUIStyle welcomeLine, welcomeBy;

        bool Welcome(Away a, int hour = -1) { welcomeAs = hour; if (a == null) return false; welcome = a; welcomeOpen = true; welcomeScroll = Vector2.zero; welcomeFrom = -1; return true; }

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
            // step U1293: the settlement in the light of the hour, a neighbour's words, the tills, and what has happened meanwhile on tiles. It was a list of rows
            var town = View.Sites; var campaign = town.Campaign; var a = welcome; long now = town.NowSeconds(); int coins = campaign.Waiting(now), seals = town.ReadySeals(now); string trip = View.Voyage.Goal != a.Land ? View.Voyage.TripLine() : ""; a.Going.RemoveAll(b => b.Done || !town.List.Contains(b));
            Stagestyles(u); if (welcomeFrom < 0) { welcomeFrom = Time.unscaledTime; var clock = DateTime.Now; welcomeHour = welcomeAs >= 0 ? welcomeAs : Vista.HourOf(clock.Hour); int seed = clock.DayOfYear * 24 + clock.Hour; var who = View.Folk.People; welcomeWho = who.Count > 0 ? who[seed % who.Count] : null; welcomeWords = Greetings.Words(welcomeHour, a.Gone, a.Built.Count, seed); }
            if (welcomeLine == null || welcomeLine.fontSize != Mathf.RoundToInt(15 * u)) { welcomeLine = new GUIStyle(rowText) { fontSize = Mathf.RoundToInt(15 * u), wordWrap = true, alignment = TextAnchor.UpperLeft }; welcomeBy = new GUIStyle(rowSub) { wordWrap = false, alignment = TextAnchor.UpperLeft }; }
            int shown = Mathf.Min(a.Built.Count, 5), tiles = shown + a.Places.Count + a.Boats.Count + (a.Built.Count > shown ? 1 : 0) + (a.Land > 0 ? 1 : 0) + (seals > 0 ? 1 : 0) + (a.Going.Count > 0 ? 1 : 0) + (trip != "" ? 1 : 0); float t = Time.unscaledTime - welcomeFrom, wide = Mathf.Min(right - left, 660 * u), pad = 14 * u, gap = 8 * u, tile = 94 * u, pic = 150 * u, under = 30 * u, room = bottom - top - 34 * u; int across = wide < 560 * u || tiles == 4 || tiles == 2 ? 2 : tiles == 1 ? 1 : 3, lines = (tiles + across - 1) / across;
            float says = welcomeWho != null ? 54 * u : 0, till = coins > 0 ? 66 * u : 0, list = says + (till > 0 ? till + gap : 0) + (tiles > 0 ? lines * (tile + gap) - gap : 0), high = pic + under + list + pad + 3 * u; if (high > room) { pic = Mathf.Max(100 * u, pic - (high - room)); high = Mathf.Min(room, pic + under + list + pad + 3 * u); }
            var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all); Shade(all, .14f, .22f, .23f, .65f); var panel = new Rect((left + right - wide) / 2, SheetTop(top, bottom, high, u), wide, high); IslandUI.Lay(panel, box); var face = Stagehead(panel, pic, StageArt.HOME + Mathf.Max(1, campaign.Stage) * Vista.HOURS + welcomeHour, welcomeHour == Vista.NIGHT, t, u);
            if (GUI.Button(new Rect(panel.xMax - 102 * u, panel.y + 10 * u, 87 * u, 36 * u), "Закрыть", btn)) { welcomeOpen = false; return; } Stageribbon(panel, face, "С ВОЗВРАЩЕНИЕМ", Vista.Greeting(welcomeHour), t, u);
            var view = new Rect(panel.x + pad, face.yMax + under, wide - 2 * pad, panel.yMax - pad - face.yMax - under); bool slides = list > view.height + 1; float inner = slides ? Inner(view, list, u) : view.width, y = 0; if (slides) { Draw(view, ref welcomeScroll, 0, list); welcomeScroll = GUI.BeginScrollView(view, welcomeScroll, new Rect(0, 0, inner, list)); } else GUI.BeginGroup(view); var was = GUI.color;
            void See(Building b) { welcomeOpen = false; selB = b; Rig.FlyTo(b.I + 1, b.J + 1, 18); }
            if (welcomeWho != null)
            {
                string gone = Away.Text(a.Gone); float gw = welcomeBy.CalcSize(new GUIContent(gone)).x + 2, tx = 58 * u; if (Manface(welcomeWho) is Texture head) GUI.DrawTexture(new Rect(6 * u, y - 2 * u, 46 * u, 46 * u), head, ScaleMode.ScaleToFit, true); GUI.Label(new Rect(tx, y + 2 * u, inner - tx - gw - 12 * u, 18 * u), Folk.Name(View.Folk.People.IndexOf(welcomeWho)), welcomeBy); GUI.Label(new Rect(inner - gw - 4 * u, y + 2 * u, gw, 18 * u), gone, welcomeBy); GUI.Label(new Rect(tx, y + 19 * u, inner - tx - 4 * u, 24 * u), welcomeWords, welcomeLine); y += says;
            }
            if (coins > 0)
            {
                var r = new Rect(0, y, inner, till); GUI.Box(r, GUIContent.none, hintStyle); float half = Mathf.Min(150 * u, inner * .25f), x = 10 * u; if (AnyPicture("songcourt") is Texture court) GUI.DrawTexture(new Rect(x, y + 6 * u, 54 * u, 54 * u), court, ScaleMode.ScaleToFit, true); x += 64 * u; GUI.Label(new Rect(x, y + 9 * u, inner - 2 * half - x - 20 * u, 20 * u), "Места досуга накопили", welcomeBy);
                string sum = Mathf.RoundToInt(coins * (1 - Mathf.Pow(1 - Mathf.Clamp01((t - .3f) / .9f), 3))).ToString(); Glyph(new Rect(x, y + 31 * u, 24 * u, 24 * u), "coin"); GUI.Label(new Rect(x + 30 * u, y + 29 * u, 120 * u, 28 * u), sum, stageGain); bool could = GUI.enabled;
                if (GUI.Button(new Rect(inner - 2 * half - 16 * u, y + 13 * u, half, 40 * u), "Забрать " + coins, btnOn)) { int got = campaign.CollectAll(); View.SaveNow(); Toast("Выручка собрана: +" + got + " " + IslandCampaign.CoinWord(got), false, 2.6f); }
                GUI.enabled = could && town.AdsLeft > 0; if (GUI.Button(new Rect(inner - half - 8 * u, y + 13 * u, half, 40 * u), "×2 за рекламу", btn)) { int got = campaign.CollectAllDoubled(); if (got > 0) { View.SaveNow(); Toast("Выручка удвоена: +" + got + " " + IslandCampaign.CoinWord(got), false, 2.6f); } } GUI.enabled = could; y += till + gap;
            }
            int nth = 0; float tw = across == 1 ? Mathf.Min(inner, 330 * u) : (inner - gap * (across - 1)) / across;
            bool Tile(Texture of, string name, string more, string act)
            {
                float q = Mathf.Clamp01((t - .45f - .08f * nth) / .3f), up = (1 - q) * (1 - q) * 16 * u; int line = nth / across, last = Mathf.Min(across, tiles - line * across); float shift = (inner - last * tw - (last - 1) * gap) / 2; GUI.color = new Color(1, 1, 1, q); bool hit = Stagetile(new Rect(shift + nth % across * (tw + gap), y + line * (tile + gap) + up, tw, tile), of, null, name, more, act, across > 2, u) && q >= .5f; nth++; return hit;
            }
            if (a.Land > 0 && Tile(AnyPicture("boat"), Voyage.LANDS[a.Land].Name, "берег разведан", "Показать")) { welcomeOpen = false; if (!ShowShore(a.Land)) Rig.FlyTo((float)Voyage.LANDS[a.Land].Cx, (float)Voyage.LANDS[a.Land].Cz, 34); }
            foreach (int p in a.Places) if (Tile(OldPicture(p), Mysteries.LIST[p].Name, "там ждёт подарок", "Показать")) { welcomeOpen = false; ToPlace(p); }
            foreach (int p in a.Boats) if (Tile(AnyPicture(Neighbours.LIST[p].Pic), Neighbours.LIST[p].Name, "лодка вернулась с ответом", "Прочесть")) { welcomeOpen = false; OpenLetters(); }      // step U896
            for (int k = 0; k < shown; k++) { var b = a.Built[k]; if (Tile(AnyPicture(b.T), Construction.DisplayName(b), b.Lvl >= 2 ? "улучшено" : "достроено", "Показать")) See(b); }
            if (a.Built.Count > shown) Tile(AnyPicture("hall"), "И ещё построек: " + (a.Built.Count - shown), "", "");
            if (seals > 0 && Tile(AnyPicture("portbank"), "Портовый банк", "готово марок: " + seals, "Забрать")) { int got = town.CollectSeals(); if (got > 0) { View.SaveNow(); Toast("Получено марок: " + got, false); } }
            if (a.Going.Count > 0 && Tile(AnyPicture(a.Going[0].T), "Строится: " + a.Going.Count, "ближайшее через " + Construction.LeftText(Math.Max(1, town.LeftSeconds(a.Going[0]))), "Показать")) See(a.Going[0]);
            if (trip != "" && Tile(AnyPicture("boat"), "Экспедиция", trip, "На карту")) { welcomeOpen = false; OpenCampaign(2); }
            GUI.color = was; if (slides) GUI.EndScrollView(); else GUI.EndGroup();
        }
    }
}
