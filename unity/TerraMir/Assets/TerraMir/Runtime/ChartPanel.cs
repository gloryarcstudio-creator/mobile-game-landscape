// Step U704: the «Острова» tab. On the left the map of the archipelago (Core/ArchipelagoMap) with the lands' banners (step U793), the boat on its way and
// the name of the land that is chosen; on the right that land alone, as cards: how it stands there, its building sites, its wonder, the next expedition.
using System;
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        Texture2D chart; string chartKey = ""; int chartLand = -1; GUIStyle chartName; float chartU;
        const int NAMES = 9; static readonly string[] FLAG = { "land0", "land1", "land2", "land3", "land4", "land5", "land6", "land7", "land8" };      // Core/Glyphs
        static string LandName(int k) => k == 0 ? "Родная бухта" : Voyage.LANDS[k].Name;

        // the land the tab opens on: the wonder's, the one being explored, the next one, the last one
        int ChartLand()
        {
            if (chartLand >= 0) return chartLand; var v = View.Voyage; int next = v.NextLand();
            return chartLand = selectedWonder >= 0 ? IslandCampaign.Wonders[selectedWonder].Region : v.Exploring ? v.Goal : next > 0 ? next : 0;
        }

        // Step U827: the map is painted beside the game while the sheet is open, and shown when it is done; until then the last one stays
        System.Threading.Tasks.Task<byte[]> chartWork; string chartNext = ""; float chartFrom;
        void ChartWork()
        {
            if (chartWork != null)
            {
                if (!chartWork.IsCompleted) return; var img = chartWork.IsFaulted ? null : chartWork.Result; if (chartWork.IsFaulted) Debug.LogError(chartWork.Exception); chartWork = null; chartKey = chartNext; if (img == null) return;
                if (chart == null) chartFrom = Distant.Beside ? Time.unscaledTime : -9; if (chart == null) chart = new Texture2D(View.Land.W * ArchipelagoMap.S, View.Land.H * ArchipelagoMap.S, TextureFormat.RGBA32, false) { name = "Archipelago", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                chart.LoadRawTextureData(img); chart.Apply(false);
            }
            string key = View.Lands.VisibilityMask() + "," + View.Sites.Version; if (chart != null && chartKey == key) return;   // felled trees and moved earth show when the tab is opened again
            chartNext = key; var art = new ChartArt().Take(View.Land, View.Lands); if (Distant.Beside) chartWork = System.Threading.Tasks.Task.Run(art.Paint); else { chartWork = System.Threading.Tasks.Task.FromResult(art.Paint()); ChartWork(); }
        }

        Vector2 chartScroll; int chartSeen = -1; float chartAim = -1; bool chartPress; const float MAP = .385f;   // the map's part of the sheet
        void ChartMap(Rect room, float u, out float wide)
        {
            var land = View.Land; wide = room.width * MAP; float high = wide * land.H / land.W; var view = new Rect(room.x, room.y + Mathf.Max(0, (room.height - high) * .5f), wide, Mathf.Min(room.height, high)); float most = high - view.height;
            if (chartName == null || chartU != u) { chartU = u; chartNote = null; chartName = new GUIStyle(label) { fontSize = Mathf.RoundToInt(13 * u), font = Lettering.Strong, fontStyle = Lettering.Fat, alignment = TextAnchor.MiddleCenter, wordWrap = false }; chartName.normal.textColor = Color.white; chartName.padding = new RectOffset(0, 0, 0, 0); IslandUI.Note(chartName); }
            if (chartLand < 0) chartSeen = -1; int chosen = ChartLand(), next = View.Voyage.NextLand(); var voyage = View.Voyage; var e = Event.current;
            // the map goes to the land that was chosen on the cards; a finger draws it along, a touch without drawing chooses
            if (chartSeen != chosen) { chartAim = Mathf.Clamp((float)(ArchipelagoMap.Z(chosen) / land.H) * high - view.height * .5f, 0, most); if (chartSeen < 0) { chartScroll.y = chartAim; chartAim = -1; } chartSeen = chosen; }
            if (e.type == EventType.MouseDown) chartPress = false; Draw(view, ref chartScroll, wide, high); if (e.type == EventType.MouseDown && view.Contains(e.mousePosition)) { chartPress = true; chartAim = -1; }
            if (e.type == EventType.ScrollWheel && view.Contains(e.mousePosition)) { chartAim = -1; chartScroll.y = Mathf.Clamp(chartScroll.y + e.delta.y * 20 * u, 0, most); e.Use(); }
            if (e.type == EventType.Repaint && chartAim >= 0) { chartScroll.y = Mathf.Lerp(chartScroll.y, chartAim, 1 - Mathf.Exp(-9 * Time.unscaledDeltaTime)); if (Mathf.Abs(chartScroll.y - chartAim) < .5f) { chartScroll.y = chartAim; chartAim = -1; } }
            float under = Mathf.Round(3.6f * u); GUI.BeginGroup(new Rect(view.x + under, view.y + under, view.width - 2 * under, view.height - 2 * under)); var r = new Rect(-under, -under - Mathf.Round(chartScroll.y), wide, high);     // its corners are hidden by the frame's
            Vector2 On(double x, double z) => new Vector2(r.x + (float)(x / land.W) * r.width, r.y + (float)(z / land.H) * r.height);
            float shown = chart == null ? 0 : Mathf.Clamp01((Time.unscaledTime - chartFrom) / .35f); var sea = GUI.color; if (shown < 1) { GUI.color = new Color(.165f, .427f, .694f, comes); GUI.DrawTexture(new Rect(0, 0, wide, view.height), Texture2D.whiteTexture); }   // open sea, out of which the islands come up
            if (shown > 0) { GUI.color = Pale(shown); GUI.DrawTexture(r, chart); } GUI.color = sea;
            if (voyage.Exploring && voyage.St != "none" && voyage.Path != null)
            {
                var was = GUI.color; GUI.color = Pale(.85f); for (int k = 0; k < voyage.Path.Count; k += 2) { var at = On(voyage.Path[k] % land.W + .5, voyage.Path[k] / land.W + .5); GUI.DrawTexture(new Rect(at.x - 1.5f * u, at.y - 1.5f * u, 3 * u, 3 * u), Texture2D.whiteTexture); } GUI.color = was;
            }
            // step U793: each land under its own banner; the names lay over one another. Pale: under the clouds, and not the next one
            float Side(int k) => (k == chosen ? 50 : 36) * u;
            Rect Pole(int k) { var at = On(ArchipelagoMap.X(k), ArchipelagoMap.Z(k)); float side = Side(k); return new Rect(Mathf.Clamp(at.x - side * .5f, r.x, r.xMax - side), Mathf.Clamp(at.y - side * .5f, r.y, r.yMax - side), side, side); }
            for (int k = 0; k < NAMES; k++) if (k != chosen) Glyph(Pole(k), FLAG[k], false, k == 0 || k == next || View.Lands.LandOpen(k) ? 1 : .5f);
            if (voyage.Exploring && voyage.St != "none") { var boat = On(voyage.X, voyage.Z); Glyph(new Rect(Mathf.Clamp(boat.x - 14 * u, r.x, r.xMax - 28 * u), Mathf.Clamp(boat.y - 16 * u, r.y, r.yMax - 28 * u), 28 * u, 28 * u), "boat"); }
            var mine = Pole(chosen); var name = LandName(chosen); float nw = Mathf.Min(view.width - 2 * under - 8 * u, chartName.CalcSize(new GUIContent(name)).x + 14 * u), nh = 21 * u; bool over = mine.yMax + nh + 2 * u > r.yMax; var plate = new Rect(Mathf.Clamp(mine.center.x - nw * .5f, 4 * u, view.width - 2 * under - 4 * u - nw), over ? mine.y - nh - 1 * u : mine.yMax + 1 * u, nw, nh);
            var had = GUI.color; GUI.Label(plate, name, chartName); Glyph(mine, FLAG[chosen]);
            if (most > 1) { float part = view.height / high; GUI.color = Pale(.55f); GUI.DrawTexture(new Rect(view.width - 2 * under - 6 * u, 5 * u + (view.height - 2 * under - 10 * u) * chartScroll.y / high, 3 * u, (view.height - 2 * under - 10 * u) * part), Texture2D.whiteTexture); GUI.color = had; }   // how far down it is
            if (e.type == EventType.MouseUp && chartPress)
            {
                chartPress = false; if (new Rect(0, 0, wide, view.height).Contains(e.mousePosition) && drawnIn == view && drawnBy < 8 * U)
                {
                    int hit = -1; for (int k = 0; k < NAMES && hit < 0; k++) if (Pole(k).Contains(e.mousePosition)) hit = k;
                    if (hit < 0) hit = ArchipelagoMap.At(land, (e.mousePosition.x - r.x) / r.width * land.W, (e.mousePosition.y - r.y) / r.height * land.H);
                    if (hit >= 0) { chartLand = hit; selectedWonder = -1; campaignScroll = Vector2.zero; } e.Use();
                }
            }
            GUI.EndGroup();
            GUI.Box(new Rect(view.x + 4 * u, view.y + 4 * u, view.width - 8 * u, view.height - 8 * u), GUIContent.none, rim);   // a wooden frame
        }

        // step U793: cards in place of the lines and like buttons: the land with its banner, its expedition, its monument, and all the shores
        void IslandsTab(float wide, float u)
        {
            JournalStyles(u); int k = ChartLand(), next = View.Voyage.NextLand(); bool open = k == 0 || View.Lands.LandOpen(k);
            LandCard(k, open, wide, u); if (!campaignOpen) return; if (!open) { TripCard(k, next, wide, u); if (!campaignOpen) return; }
            for (int id = 0; id < IslandCampaign.Wonders.Length; id++) if (IslandCampaign.Wonders[id].Region == k) { WonderCard(id, open, wide, u); if (!campaignOpen) return; }
            if (Old != null) for (int q = 0; q < Mysteries.LIST.Length; q++) if (Mysteries.LIST[q].Land == k) { OldCard(q, open, wide, u); if (!campaignOpen) return; }      // step U841
            ShoresCard(k, wide, u);
        }

        // the small buttons of a card, in rows as wide as it is
        readonly List<(string glyph, string text)> keys = new List<(string, string)>(); const float KEY = 38, EDGE = 12;
        float KeysHigh(float wide, float u) { if (keys.Count == 0) return 0; float x = 0; int rows = 1; foreach (var q in keys) { float w = Mathf.Min(wide, SideW(q.text)); if (x > 0 && x + w > wide) { x = 0; rows++; } x += w + 6 * u; } return rows * KEY * u + (rows - 1) * 6 * u; }
        int Keys(Rect at, float u)
        {
            float x = 0, y = at.y; int hit = -1; for (int k = 0; k < keys.Count; k++) { float w = Mathf.Min(at.width, SideW(keys[k].text)); if (x > 0 && x + w > at.width) { x = 0; y += (KEY + 6) * u; } if (Key(new Rect(at.x + x, y, w, KEY * u), keys[k].glyph, keys[k].text, k == keyMain)) hit = k; x += w + 6 * u; } return hit;
        }
        // the paper of a card with its picture's place at the left, its name and its words; y: where the rest begins
        Rect Paper(float high, float wide, float u) { var r = GUILayoutUtility.GetRect(wide, high, GUILayout.Width(wide)); GUILayout.Space(8 * u); GUI.Box(r, GUIContent.none, hintStyle); return r; }
        const float PICTURE = 66; float WordsWide(float wide, float u) => wide - (PICTURE + 2 * EDGE) * u; float SubHigh(string t, float wide, float u) => t == "" ? 0 : rowSub.CalcHeight(new GUIContent(t), WordsWide(wide, u));
        float Words(Rect r, string name, string sub, float u)
        {
            float x = r.x + (PICTURE + EDGE + 6) * u, w = WordsWide(r.width, u), h = SubHigh(sub, r.width, u); GUI.Label(new Rect(x, r.y + 9 * u, w, 22 * u), name, rowText); if (h > 0) GUI.Label(new Rect(x, r.y + 30 * u, w, h), sub, rowSub); return r.y + 31 * u + h;
        }
        Rect Frame(Rect r, float u) => new Rect(r.x + 8 * u, r.y + 8 * u, PICTURE * u, PICTURE * u);

        void LandCard(int k, bool open, float wide, float u)
        {
            var town = View.Sites; var campaign = town.Campaign; string about = open ? ArchipelagoMap.ABOUT[k] : "Берег лежит под облаками."; var site = open && k > 0 ? campaign.FirstSite(k) : null; keys.Clear();
            if (open) { keys.Add(("eye", k == 0 ? "Посмотреть бухту" : "Посмотреть")); if (k > 0) { keys.Add(("home", "Место для дома")); if (View.Notebook != null) keys.Add(("paw", "Кто здесь живёт")); } if (site != null) keys.Add(("build", "Показать стройку")); }
            float sub = SubHigh(about, wide, u), inner = wide - 2 * EDGE * u, rows = KeysHigh(inner, u), body = Mathf.Max((PICTURE + 10) * u, 31 * u + sub + (open ? 28 * u : 0)); var r = Paper(body + (rows > 0 ? rows + 14 * u : 6 * u), wide, u);
            Glyph(Frame(r, u), FLAG[k], false, open ? 1 : .55f); float y = Words(r, LandName(k), about, u);
            if (open)
            {
                price.Clear(); if (k == 0) { int people = View.Folk.People.Count, built = town.List.FindAll(b => b.Done && !b.Ruin).Count; price.Add(new Cost { Glyph = "people", Text = people + " " + Chronicle.Plur(people, "житель", "жителя", "жителей") }); price.Add(new Cost { Glyph = "home", Text = built + " " + Chronicle.Plur(built, "постройка", "постройки", "построек") }); }
                else { int homes = campaign.HousesOn(k), sites = campaign.SitesOn(k); price.Add(new Cost { Glyph = "home", Text = homes > 0 ? homes + " " + Chronicle.Plur(homes, "дом", "дома", "домов") : "Домов пока нет" }); if (sites > 0) price.Add(new Cost { Glyph = "build", Text = "Строится: " + sites }); }
                Prices(new Rect(r.x + (PICTURE + EDGE + 6) * u, y + 2 * u, WordsWide(wide, u), 24 * u), false, 1, false, 14);
            }
            if (keys.Count == 0) return; int hit = Keys(new Rect(r.x + EDGE * u, r.y + body + 4 * u, inner, rows), u); if (hit < 0) return;
            switch (keys[hit].glyph)
            {
                case "eye": campaignOpen = false; if (k == 0) Rig.FlyTo(Guide.HallI + .5f, Guide.HallJ + .5f, 28); else Rig.FlyTo((float)Voyage.LANDS[k].Cx, (float)Voyage.LANDS[k].Cz, 29); break;
                case "paw": campaignOpen = false; OpenFound(k, true); break;      // step U1206
                case "build": campaignOpen = false; Rig.FlyTo(site.I + 1, site.J + 1, 18); break;   // step U492: one tap to the land's building site
                default:
                    if (campaign.FindPlot(k, out int hx, out int hz))
                    {
                        campaignOpen = false; SetEarth(false); clearMode = false; SetBuild(true); buildTab = BuildTab.Homes;
                        placeKind = "house"; SetHouse(hx + 1, hz + 1); Lay(hx + 1, hz + 1, 19);
                    }
                    else Toast("Свободной площадки сейчас нет. Подготовьте ровный участок 2×2.", true, 4f); break;
            }
        }

        static string Doing(string boat) { int end = boat.IndexOf(" · осталось", StringComparison.Ordinal); return boat == "" ? "Лодка в пути" : end > 0 ? boat.Substring(0, end) : boat; }      // the time stands beside the bar
        void Gifts(int k) { price.Clear(); for (int q = 0; q < 4; q++) if (Voyage.VOY_GIFT[k][q] > 0) price.Add(new Cost { Glyph = GIFT[q], Text = "+" + Voyage.VOY_GIFT[k][q] }); }
        static readonly string[] GIFT = { "wood", "planks", "stone", "food" };

        // the expedition to a shore that is still under the clouds: before it, on its way, or not yet
        void TripCard(int k, int next, float wide, float u)
        {
            var voyage = View.Voyage; var town = View.Sites; bool sailing = voyage.Exploring && voyage.Goal == k, now = !sailing && k == next; string why = !now ? "" : voyage.St == "back" || voyage.St == "land" ? "Лодка ещё возвращается к причалу" : voyage.CharterReason(k);
            string sub = sailing ? Doing(voyage.BoatLine()) + "." : now ? (why != "" ? why : "Лодка с причала разведает этот берег") + "." : "Сначала откройте берег «" + LandName(next > 0 ? next : k) + "»."; keys.Clear();
            if (sailing) keys.Add(("screen", "Реклама: −30 мин · " + town.AdsLeft + " из " + Construction.AdsPerDay)); else if (!now && next > 0) keys.Add((FLAG[next], "Показать этот берег"));
            float inner = wide - 2 * EDGE * u, body = Mathf.Max((PICTURE + 10) * u, 31 * u + SubHigh(sub, wide, u) + 28 * u), bar = sailing ? 30 * u : 0, main = sailing || now ? 46 * u : 0, rows = KeysHigh(inner, u); var r = Paper(body + bar + main + (rows > 0 ? rows + 6 * u : 0) + 6 * u, wide, u);
            var tex = AnyPicture("boat"); if (tex != null) GUI.DrawTexture(Frame(r, u), tex, ScaleMode.ScaleToFit, true); float y = Words(r, sailing ? "Экспедиция в пути" : "Экспедиция", sub, u), x = r.x + (PICTURE + EDGE + 6) * u; const string BRINGS = "Привезёт"; Tones(u);
            GUI.Label(new Rect(x, y + 2 * u, 90 * u, 24 * u), BRINGS, tones[0]); Gifts(k); Prices(new Rect(x + PriceW(BRINGS) + 10 * u, y + 2 * u, WordsWide(wide, u) - 90 * u, 24 * u)); y = r.y + body;
            if (sailing)   // step U700: the exploring goes by the clock, sped up as a building site is
            {
                int all = Math.Max(1, Pace.Trip(k, voyage.Charter)); string left = Construction.LeftText(Math.Max(1, voyage.LeftSeconds)); price.Clear(); price.Add(new Cost { Glyph = "clock", Text = left }); float lw = PricesW(0) + 4 * u;
                Bar(new Rect(r.x + EDGE * u, y + 9 * u, inner - lw - 10 * u, 9 * u), Mathf.Min(.999f, 1 - voyage.LeftSeconds / (float)all)); Prices(new Rect(r.xMax - EDGE * u - lw, y + 2 * u, lw, 24 * u)); y += bar;
                price.Clear(); Pay("coin", voyage.SkipCost, View.Stock.Coins); if (Paid(new Rect(r.x + EDGE * u, y, inner, 40 * u), "Открыть сейчас", voyage.CanSkip, voyage.CanSkip) && voyage.Skip()) { campaignOpen = false; View.SaveNow(); return; }
            }
            else if (now)
            {
                price.Clear(); Pay("coin", voyage.Fare(k), View.Stock.Coins); Pay("food", 4, View.Stock.Food); if (Pace.Trip(k, true) > 0) price.Add(new Cost { Glyph = "clock", Text = Construction.LeftText(Pace.Trip(k, true)) });
                if (Paid(new Rect(r.x + EDGE * u, y, inner, 40 * u), "Отправить лодку", why == "", why == ""))
                {
                    string error = voyage.SendCharter(k);
                    if (error == "") { campaignOpen = false; View.SaveNow(); Toast("Лодка отправилась к берегу «" + Voyage.LANDS[k].Name + "»" + (voyage.LeftSeconds > 0 ? ". Разведка займёт " + Construction.LeftText(voyage.LeftSeconds) : ""), false, 4f); /* step U496 */ return; } Toast(error, true, 4f);
                }
            }
            if (keys.Count == 0 || Keys(new Rect(r.x + EDGE * u, y + main, inner, rows), u) < 0) return;
            if (!sailing) { chartLand = next; campaignScroll = Vector2.zero; } else if (town.AdsLeft > 0 && voyage.AdBoost()) { View.SaveNow(); Toast("Разведка ускорена на 30 минут", false); } else Toast("На сегодня просмотры закончились", true);
        }

        void WonderCard(int id, bool open, float wide, float u)
        {
            var w = IslandCampaign.Wonders[id]; var campaign = View.Sites.Campaign; bool known = campaign.Known(id), can = campaign.CanStudy(id); string sub = known ? w.Story : open ? "Древний памятник занесло землёй. Исследователи вернут ему прежний вид." : "Древний памятник. Откройте берег, чтобы его изучить."; keys.Clear(); if (open) keys.Add(("eye", "Показать памятник"));
            float inner = wide - 2 * EDGE * u, body = Mathf.Max((PICTURE + 10) * u, 31 * u + SubHigh(sub, wide, u) + (known ? 6 : 28) * u), show = open ? SideW("Показать памятник") : 0, all = 0; if (open && !known) { price.Clear(); Pay("coin", w.Fee, View.Stock.Coins); all = WordW("Исследовать") + PricesW(9 * u) + 40 * u; }
            var r = Paper(body + (open ? 46 * u : 0) + 4 * u, wide, u); WonderPicture(id, Frame(r, u)); float y = Words(r, w.Name + (known ? " ✓" : ""), sub, u), x = r.x + (PICTURE + EDGE + 6) * u; const string PRIZE = "Награда"; Tones(u);
            if (!known) { GUI.Label(new Rect(x, y + 2 * u, 90 * u, 24 * u), PRIZE, tones[0]); price.Clear(); price.Add(new Cost { Glyph = "coin", Text = "+" + w.Prize }); if (w.Marks > 0) price.Add(new Cost { Glyph = "seal", Text = "+" + w.Marks }); price.Add(new Cost { Glyph = "amber", Text = "+" + AmberShop.WonderAmber }); Prices(new Rect(x + PriceW(PRIZE) + 10 * u, y + 2 * u, WordsWide(wide, u) - 90 * u, 24 * u)); }
            if (!open) return; y = r.y + body; float bx = r.x + EDGE * u;
            if (!known)
            {
                price.Clear(); Pay("coin", w.Fee, View.Stock.Coins); if (Paid(new Rect(bx, y, all, 40 * u), "Исследовать", can, can) && campaign.Study(id)) { View.SaveNow(); Toast(w.Story + " Награда: +" + w.Prize + " " + IslandCampaign.CoinWord(w.Prize) + (w.Marks > 0 ? ", марок +" + w.Marks : "") + ", янтарь +" + AmberShop.WonderAmber + ".", false, 6.5f); }   // step U495
                bx += all + 6 * u;
            }
            float rest = r.xMax - EDGE * u - bx; string see = show <= rest ? "Показать памятник" : "Показать"; if (Key(new Rect(bx, y, Mathf.Min(SideW(see), rest), 40 * u), "eye", see)) { campaignOpen = false; Rig.FlyTo(w.X + .5f, w.Z + .5f, 15); }
        }
        void WonderPicture(int id, Rect at) { var tex = sites != null ? sites.Wonder(id) : null; if (tex == null) return; var was = GUI.color; if (!View.Sites.Campaign.Known(id)) GUI.color = new Color(.62f, .66f, .66f, .75f); GUI.DrawTexture(at, tex, ScaleMode.ScaleToFit, true); GUI.color = was; }

        // all the shores and monuments, what is found in full colour; a touch chooses the land
        void ShoresCard(int chosen, float wide, float u)
        {
            var voyage = View.Voyage; int lands = 0; for (int q = 1; q < View.Lands.Open.Length; q++) if (View.Lands.LandOpen(q)) lands++; bool away = voyage.TripLine() != "" && voyage.Goal != chosen;
            float cell = (wide - 2 * EDGE * u) / 8, flag = Mathf.Min(cell, 40 * u), third = (wide - 2 * EDGE * u) / 3, high = (34 + (away ? 22 : 0) + 34 + 56 + 38 + (Old != null ? OLD_ROW : 0)) * u + flag; var r = Paper(high, wide, u); float x = r.x + EDGE * u, y = r.y + 9 * u;
            GUI.Label(new Rect(x, y, wide, 22 * u), "Открыто берегов: " + lands + " из 8", rowText); y += 25 * u; if (away) { GUI.Label(new Rect(x, y - 3 * u, wide - 2 * EDGE * u, Lettering.High(rowSub, 20 * u)), "Лодка в пути: " + voyage.TripLine(), rowSub); y += 22 * u; }
            void Choose(int k) { chartLand = k; campaignScroll = Vector2.zero; SoundView.Now?.Sounds.Tap(); }
            for (int k = 1; k <= 8; k++) { var at = new Rect(x + (k - 1) * cell + (cell - flag) * .5f, y, flag, flag); Glyph(at, FLAG[k], false, View.Lands.LandOpen(k) ? 1 : .4f); if (GUI.Button(new Rect(x + (k - 1) * cell, y - 3 * u, cell, flag + 6 * u), new GUIContent("", LandName(k)), GUIStyle.none)) Choose(k); } y += flag + 10 * u;
            GUI.Label(new Rect(x, y, wide, 22 * u), "Изучено памятников: " + View.Sites.Campaign.KnownCount + " из " + IslandCampaign.Wonders.Length, rowText); y += 24 * u;
            for (int id = 0; id < IslandCampaign.Wonders.Length; id++)
            {
                var at = new Rect(x + id * third, y, third, 92 * u); WonderPicture(id, new Rect(at.center.x - 28 * u, at.y, 56 * u, 56 * u)); GUI.Label(new Rect(at.x + 4 * u, at.y + 56 * u, at.width - 8 * u, Lettering.High(rowSub, 34 * u)), IslandCampaign.Wonders[id].Name, chartNote ??= new GUIStyle(rowSub) { alignment = TextAnchor.UpperCenter }); if (GUI.Button(at, GUIContent.none, GUIStyle.none)) Choose(IslandCampaign.Wonders[id].Region);
            }
            if (Old != null) OldRow(new Rect(x, y + 94 * u, wide - 2 * EDGE * u, OLD_ROW * u), u, Choose);
        }
        GUIStyle chartNote;
    }
}
