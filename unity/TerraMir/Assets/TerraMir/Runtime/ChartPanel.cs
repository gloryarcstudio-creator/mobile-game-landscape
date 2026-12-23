// Step U704: the «Острова» tab. On the left the map of the archipelago (Core/ArchipelagoMap) with the lands' names, the boat on its way and a frame
// round the land that is chosen; on the right that land alone: how it stands there, its building sites, its wonder, the next expedition.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        Texture2D chart; string chartKey = ""; int chartLand = -1; GUIStyle chartName, chartBack; float chartU;
        static readonly string[] CHART = { "Родная\nбухта", "Южная\nземля", "Горный\nостров", "Лесной\nостров", "Большой\nостров", "Дальняя\nземля", "Птичий\nостров", "Тёплая\nземля", "Коралловый\nатолл" };

        // the land the tab opens on: the wonder's, the one being explored, the next one, the last one
        int ChartLand()
        {
            if (chartLand >= 0) return chartLand; var v = View.Voyage; int next = v.NextLand();
            return chartLand = selectedWonder >= 0 ? IslandCampaign.Wonders[selectedWonder].Region : v.Exploring ? v.Goal : next > 0 ? next : 0;
        }

        void ChartMap(Rect room, float u, out float wide)
        {
            var land = View.Land; wide = Mathf.Min(room.width * .42f, room.height * land.W / land.H); float high = wide * land.H / land.W; var r = new Rect(room.x, room.y + (room.height - high) * .5f, wide, high);
            string key = View.Lands.VisibilityMask() + "," + View.Sites.Version;   // felled trees and moved earth show when the tab is opened again
            if (chart == null || chartKey != key)
            {
                chartKey = key; int w = land.W * ArchipelagoMap.S, h = land.H * ArchipelagoMap.S; var img = ArchipelagoMap.Paint(land, View.Lands); var px = new Color32[w * h];
                for (int k = 0; k < px.Length; k++) px[k] = new Color32(img[4 * k], img[4 * k + 1], img[4 * k + 2], 255);
                if (chart == null) chart = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "Archipelago", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                chart.SetPixels32(px); chart.Apply(false, false);
            }
            if (chartName == null || chartU != u)
            {
                chartU = u; chartName = new GUIStyle(label) { fontSize = Mathf.RoundToInt(11 * u), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = false }; chartName.normal.textColor = Color.white;
                chartBack = new GUIStyle(chartName); chartBack.normal.textColor = new Color(.05f, .14f, .16f, .85f);
            }
            Vector2 On(double x, double z) => new Vector2(r.x + (float)(x / land.W) * r.width, r.y + (float)(z / land.H) * r.height);
            GUI.DrawTexture(r, chart); int chosen = ChartLand(); float s = u;
            void Dot(Vector2 at, float size, Color c) { var was = GUI.color; GUI.color = c; GUI.DrawTexture(new Rect(at.x - size * .5f, at.y - size * .5f, size, size), Texture2D.whiteTexture); GUI.color = was; }
            var voyage = View.Voyage;
            if (voyage.Exploring && voyage.St != "none" && voyage.Path != null)
            {
                for (int k = 0; k < voyage.Path.Count; k += 3) Dot(On(voyage.Path[k] % land.W + .5, voyage.Path[k] / land.W + .5), 2 * s, new Color(1, 1, 1, .85f));
                var boat = On(voyage.X, voyage.Z); Dot(boat, 9 * s, new Color(.05f, .14f, .16f, .9f)); Dot(boat, 6 * s, new Color(1f, .78f, .25f));
            }
            for (int k = 0; k < CHART.Length; k++)
            {
                var at = On(ArchipelagoMap.X(k), ArchipelagoMap.Z(k)); var size = chartName.CalcSize(new GUIContent(CHART[k])); bool open = k == 0 || View.Lands.LandOpen(k); var box = new Rect(at.x - 44 * u, at.y - 16 * u, 88 * u, 32 * u);
                float spare = (box.width - size.x) * .5f - 4 * u; box.x = Mathf.Clamp(box.x, r.x - spare, r.xMax - box.width + spare);
                if (k == chosen) { var was = GUI.color; GUI.color = new Color(.12f, .40f, .43f, .92f); GUI.DrawTexture(new Rect(box.center.x - size.x * .5f - 4 * u, box.center.y - size.y * .5f - 2 * u, size.x + 8 * u, size.y + 4 * u), Texture2D.whiteTexture); GUI.color = was; }
                else if (open) for (int q = 0; q < 4; q++) GUI.Label(new Rect(box.x + (q < 2 ? q * 2 - 1 : 0) * u * .8f, box.y + (q < 2 ? 0 : q * 2 - 5) * u * .8f, box.width, box.height), CHART[k], chartBack);
                chartName.normal.textColor = open || k == chosen ? Color.white : new Color(.30f, .42f, .50f); GUI.Label(box, CHART[k], chartName);
            }
            var e = Event.current;
            if (e.type == EventType.MouseDown && r.Contains(e.mousePosition))
            {
                int hit = ArchipelagoMap.At(land, (e.mousePosition.x - r.x) / r.width * land.W, (e.mousePosition.y - r.y) / r.height * land.H);
                if (hit >= 0) { chartLand = hit; selectedWonder = -1; campaignScroll = Vector2.zero; } e.Use();
            }
        }

        void IslandsTab(float wide, float u, Action<string, bool> line, Func<string, bool, bool> action)
        {
            var voyage = View.Voyage; var town = View.Sites; var campaign = town.Campaign; int next = voyage.NextLand(), k = ChartLand(); void Line(string t, bool bold = false) => line(t, bold); bool Do(string t, bool on = true) => action(t, on);
            bool open = k == 0 || View.Lands.LandOpen(k), sailing = voyage.Exploring && voyage.Goal == k;
            Line(k == 0 ? "Родная бухта" : Voyage.LANDS[k].Name, true);
            if (open) Line(ArchipelagoMap.ABOUT[k]);
            if (k == 0) Line("Жителей: " + View.Folk.People.Count + ", построек: " + town.List.FindAll(b => b.Done && !b.Ruin).Count + ".");
            else if (open) { int homes = campaign.HousesOn(k), sites = campaign.SitesOn(k); Line((homes > 0 ? "Домов: " + homes : "Домов пока нет") + (sites > 0 ? ", строится: " + sites : "") + "."); }
            else if (sailing) Line((voyage.BoatLine() != "" ? voyage.BoatLine() : "Лодка в пути") + ". Экспедиция привезёт: " + ArchipelagoMap.Gift(k) + ".");
            else if (k == next) Line("Следующий берег. Лежит под облаками: его разведает экспедиция с причала. Она привезёт: " + ArchipelagoMap.Gift(k) + ".");
            else Line("Лежит под облаками. Экспедиция привезёт отсюда: " + ArchipelagoMap.Gift(k) + ". Сначала откройте берег «" + Voyage.LANDS[next > 0 ? next : k].Name + "».");
            if (sailing)   // step U700: the exploring goes by the clock, sped up as a building site is
            {
                GUILayout.Space(3 * u); var bar = GUILayoutUtility.GetRect(wide, 12 * u, GUILayout.Width(wide)); var was = GUI.color; int all = Math.Max(1, Pace.Trip(k, voyage.Charter)); float done = Mathf.Clamp01(1 - voyage.LeftSeconds / (float)all);
                GUI.color = new Color(.13f, .25f, .26f, .18f); GUI.DrawTexture(bar, Texture2D.whiteTexture); GUI.color = new Color(.12f, .40f, .43f); GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * done, bar.height), Texture2D.whiteTexture); GUI.color = was; GUILayout.Space(6 * u);
                if (Do("Открыть сейчас · " + voyage.SkipCost + " " + IslandCampaign.CoinWord(voyage.SkipCost) + campaign.CoinsShort(voyage.SkipCost), voyage.CanSkip) && voyage.Skip()) { campaignOpen = false; View.SaveNow(); }
                if (Do("Реклама: −30 мин · " + town.AdsLeft + " из " + Construction.AdsPerDay, town.AdsLeft > 0) && voyage.AdBoost()) { View.SaveNow(); Toast("Разведка ускорена на 30 минут", false); }
            }
            if (!open && !sailing && k == next)
            {
                string why = voyage.St == "back" || voyage.St == "land" ? "Лодка ещё возвращается к причалу" : voyage.CharterReason(k); if (why != "") Line(why);
                if (Do("Отправить лодку · " + voyage.Fare(k) + " монет и 4 еды" + (Pace.Trip(k, true) > 0 ? " · разведка " + Construction.LeftText(Pace.Trip(k, true)) : ""), why == ""))
                {
                    string error = voyage.SendCharter(k);
                    if (error == "") { campaignOpen = false; View.SaveNow(); Toast("Лодка отправилась к берегу «" + Voyage.LANDS[k].Name + "»" + (voyage.LeftSeconds > 0 ? ". Разведка займёт " + Construction.LeftText(voyage.LeftSeconds) : ""), false, 4f); /* step U496 */ } else Toast(error, true, 4f);
                }
            }
            if (open)
            {
                if (Do(k == 0 ? "Посмотреть бухту" : "Посмотреть остров")) { campaignOpen = false; if (k == 0) Rig.FlyTo(Guide.HallI + .5f, Guide.HallJ + .5f, 28); else Rig.FlyTo((float)Voyage.LANDS[k].Cx, (float)Voyage.LANDS[k].Cz, 29); }
                var site = k == 0 ? null : campaign.FirstSite(k);   // step U492: one tap to the land's building site
                if (site != null && Do("Показать стройку")) { campaignOpen = false; Rig.FlyTo(site.I + 1, site.J + 1, 18); }
                if (k != 0 && Do("Выбрать участок для дома"))
                {
                    if (campaign.FindPlot(k, out int hx, out int hz))
                    {
                        campaignOpen = false; SetEarth(false); clearMode = false; SetBuild(true); buildTab = BuildTab.Homes;
                        placeKind = "house"; SetHouse(hx + 1, hz + 1); Rig.FlyTo(hx + 1, hz + 1, 19);
                    }
                    else Toast("Свободной площадки сейчас нет. Подготовьте ровный участок 2×2.", true, 4f);
                }
            }
            for (int id = 0; id < IslandCampaign.Wonders.Length; id++)
            {
                var w = IslandCampaign.Wonders[id]; if (w.Region != k) continue; GUILayout.Space(8 * u); Line(w.Name + (campaign.Known(id) ? " · изучено" : ""), true);
                if (campaign.Known(id)) Line(w.Story);
                else if (open)
                {
                    Line("Снарядить исследователей за " + w.Fee + " монет. Награда: " + w.Prize + " монет и портовых марок: " + w.Marks + ".");
                    if (Do("Исследовать · " + w.Fee + " монет" + campaign.CoinsShort(w.Fee), campaign.CanStudy(id)) && campaign.Study(id)) { View.SaveNow(); Toast(w.Story + " Награда: +" + w.Prize + " " + IslandCampaign.CoinWord(w.Prize) + (w.Marks > 0 ? ", марок +" + w.Marks : "") + ", янтарь +" + AmberShop.WonderAmber + ".", false, 6.5f); }   // step U495
                }
                else Line("На этом берегу стоит древний памятник. Откройте землю, чтобы его изучить.");
                if (open && Do("Показать памятник")) { campaignOpen = false; Rig.FlyTo(w.X + .5f, w.Z + .5f, 15); }
            }
            GUILayout.Space(8 * u); int lands = 0; for (int q = 1; q < View.Lands.Open.Length; q++) if (View.Lands.LandOpen(q)) lands++;
            Line("Открыто берегов: " + lands + " из 8. Изучено памятников: " + campaign.KnownCount + " из " + IslandCampaign.Wonders.Length + "." + (sailing || voyage.TripLine() == "" ? "" : " Лодка в пути: " + voyage.TripLine() + "."));
        }
    }
}
