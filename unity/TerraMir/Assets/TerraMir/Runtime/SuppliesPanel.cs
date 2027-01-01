// Step U707: the «Запасы» sheet. The purse stands on top (a touch leads to the tills and the bank), under it a row for each good: its picture, how much of it
// the stores hold, who brings it and one button that helps. It was a list of nine numbers.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        void Aim(float u)
        {
            if (aimName != null && aimU == u) return;
            aimU = u; aimName = new GUIStyle(label) { fontSize = Mathf.RoundToInt(15 * u), font = Lettering.Strong, fontStyle = Lettering.Fat, alignment = TextAnchor.MiddleLeft, wordWrap = false };
            aimNote = new GUIStyle(aimName) { fontSize = Mathf.RoundToInt(13 * u), font = null, fontStyle = FontStyle.Normal, alignment = TextAnchor.MiddleRight }; aimTick = new GUIStyle(aimName) { fontSize = Mathf.RoundToInt(20 * u), alignment = TextAnchor.MiddleCenter }; aimTick.normal.textColor = new Color(.12f, .40f, .43f);
        }
        GUIStyle AimTick(float u) { Aim(u); return aimTick; }

        // a row of a sheet: picture, name, a word on the right, a bar (none when below 0), a button or a tick
        bool SheetRow(Rect r, Texture pic, string name, string more, float part, string act, bool can, bool tick, float u)
        {
            Aim(u);
            GUI.Box(r, GUIContent.none, hintStyle); if (pic != null) GUI.DrawTexture(new Rect(r.x + 6 * u, r.y + 2 * u, 46 * u, 46 * u), pic);
            float x = r.x + 60 * u, right = r.xMax - (act != "" ? 136 : tick ? 60 : 14) * u, h = part >= 0 ? 22 * u : r.height - 8 * u;
            GUI.Label(new Rect(x, r.y + 4 * u, right - x, h), name, aimName); if (more != "") GUI.Label(new Rect(x, r.y + 4 * u, right - x, h), more, aimNote);
            if (tick) GUI.Label(new Rect(r.xMax - 46 * u, r.y, 40 * u, r.height), "✓", aimTick); if (part >= 0) Bar(new Rect(x, r.y + 32 * u, right - x, 7 * u), part);
            if (act == "") return false; bool was = GUI.enabled; GUI.enabled = was && can; bool hit = GUI.Button(new Rect(r.xMax - 120 * u, r.y + 7 * u, 114 * u, 36 * u), act, btn); GUI.enabled = was; return hit;
        }

        Texture GoodPicture(string res)
        {
            if (Pictured && res != "store") return IslandUI.Glyph(res, Mathf.RoundToInt(46 * U), false);   // step U833: the same sign as in the row on top
            if (decorView == null) decorView = View.GetComponent<DecorView>() ?? UnityEngine.Object.FindFirstObjectByType<DecorView>();
            string d = res == "wood" ? "woodpile" : res == "food" ? "basket" : res == "furn" ? "rocker" : res == "cloth" ? "laundry" : "";
            return d != "" ? decorView != null ? decorView.Preview(d) : null : sites != null ? sites.Preview(res == "stone" ? "quarry" : res == "planks" ? "sawmill" : res) : null;
        }

        // step U859: four goods for coins; one that is not sold yet, or finds no room, says so
        float ForCoins(float y, float w, float gap, float u)
        {
            float each = (w - gap * (Purchase.LOTS.Length - 1)) / Purchase.LOTS.Length; GlyphStyles(u);
            for (int k = 0; k < Purchase.LOTS.Length; k++)
            {
                var (res, n) = Purchase.LOTS[k]; string why = Purchase.Why(View.Sites, res, n); var r = new Rect(k * (each + gap), y, each, 35 * u); bool was = GUI.enabled; GUI.enabled = was && why == ""; if (GUI.Button(r, GUIContent.none, btn) && Purchase.Buy(View.Sites, res, n)) View.SaveNow(); GUI.enabled = was; if (why != "" && GUI.Button(r, GUIContent.none, GUIStyle.none)) Toast(why, true, 2.4f);
                price.Clear(); price.Add(new Cost { Glyph = res, Text = "+" + Num(n) }); price.Add(new Cost { Glyph = "coin", Text = Num(Purchase.Price(res, n)), Tone = View.Stock.Coins < Purchase.Price(res, n) ? 1 : 0 }); Prices(new Rect(r.x + 4 * u, r.y, r.width - 8 * u, r.height), true, why == "" ? 1 : .55f);
            }
            return y + 42 * u;
        }
        void Bought(int wood, int planks, int stone) { string said = Purchase.BuyMissing(View.Sites, wood, planks, stone); if (said == "") return; Toast(said, false, 3f); View.SaveNow(); }

        // the sheet's height without a scroll
        float StocksHigh(float u) => (46 + 7 * 55 + 6 + (View.Sites.Campaign.Active ? 160 : 42)) * u;

        // inside the sheet's scroll view: w wide; true when a button has closed the sheet
        void StocksSheet(float w, float u)
        {
            var town = View.Sites; var st = View.Stock; bool active = town.Campaign.Active; long now = town.NowSeconds(); int till = active ? town.Campaign.Waiting(now) : 0, seals = town.ReadySeals(now); float y = 0;   // steps U469, U480
            int cells = active ? 3 : 2; float gap = 6 * u, cw = (w - gap * (cells - 1)) / cells;
            string coins = "Монеты " + st.Coins + (till > 0 ? " · +" + till : ""); float first = cw; if (Pictured) { GlyphStyles(u); first = Mathf.Clamp(wideBtnOn.CalcSize(new GUIContent(coins)).x + 2 * u, cw, w * .5f); }      // step U888: the coins have as much room as they need, and the others what is left
            float rest = (w - first - gap * (cells - 1)) / Mathf.Max(1, cells - 1);
            bool Purse(int k, string text, bool on) { var r = new Rect(k == 0 ? 0 : first + gap + (k - 1) * (rest + gap), 0, k == 0 ? first : rest, 40 * u); if (!Pictured) return GUI.Button(r, text, on ? btnOn : btn); GlyphStyles(u); bool hit = GUI.Button(r, text, on ? wideBtnOn : wideBtn); if (Event.current.type == EventType.Repaint) Glyph(new Rect(r.x + 9 * u, r.y + 8 * u, SIDE * u, SIDE * u), k == 0 ? "coin" : k == 1 ? "seal" : "amber"); return hit; }
            if (Purse(0, coins, till > 0) && active) { stocksOpen = false; OpenCampaign(1); return; }
            string marks = "Марки " + st.Seals + (seals > 0 ? " · +" + seals : ""); if (Pictured && seals > 0) { GlyphStyles(u); if (wideBtnOn.CalcSize(new GUIContent(marks)).x > rest) marks = st.Seals + " · +" + seals; }      // step U1249: the picture says what they are
            if (Purse(1, marks, seals > 0)) { var bank = town.List.Find(b => b.T == "portbank" && b.Done); if (bank != null) { stocksOpen = false; selB = bank; Rig.FlyTo(bank.I + 1, bank.J + 1, 18); return; } Toast("Марки даёт портовый банк и памятники", false, 3f); }
            if (active && Purse(2, "Янтарь " + st.Amber, false)) { stocksOpen = false; shopOpen = true; return; }
            y = 46 * u; bool sold = Pictured && active; if (sold) y = ForCoins(y, w, gap, u);
            foreach (var s in Supplies.Of(town))
            {
                string act = s.Act == Supply.Do.Build ? "Построить" : s.Act == Supply.Do.Worker ? "+ Работник" : s.Act == Supply.Do.Show ? s.At.Done ? "Расширить" : "Показать" : "";
                bool hit = SheetRow(new Rect(0, y, w, 50 * u), GoodPicture(s.Res), s.Name, s.Res == "store" ? s.Line : s.Line + " · " + s.Have + " из " + s.Cap, s.Res == "store" ? -1 : (float)s.Part, act, s.Can, false, u); y += 55 * u; if (!hit) continue;
                if (s.Act == Supply.Do.Worker) { if (View.Folk.AddWorker(s.At, Construction.MaxW(s.At))) { Toast(Construction.Kinds[s.At.T].Name + ": работников " + View.Folk.WorkersOf(s.At) + " из " + Construction.MaxW(s.At), false, 2.6f); View.SaveNow(); } continue; }
                stocksOpen = false; if (s.Act == Supply.Do.Show) { selB = s.At; Rig.FlyTo(selB.I + 1, selB.J + 1, 18); } else { SetEarth(false); clearMode = false; selB = null; GoalPlace(s.Kind); } return;
            }
            y += 6 * u; bool was = GUI.enabled;
            if (!sold)
            {
                GUI.enabled = was && st.Coins >= 5 && st.Wood + 5 <= town.StoreCap(); if (GUI.Button(new Rect(0, y, w, 35 * u), "5 брёвен за 5 монет", btn) && town.Campaign.BuyTimber()) View.SaveNow(); GUI.enabled = was; y += 42 * u;
            }
            if (!active) return;   // step U501: double output for coins or an ad
            GUI.Label(new Rect(0, y, w, 28 * u), town.OutputBoosted ? "Двойная добыча · осталось " + Construction.LeftText(town.OutputBoostLeft) : "Двойная добыча на 1 ч: дерево, камень, еда, доски", label); y += 30 * u; float half = (w - gap) / 2;
            GUI.enabled = was && town.CanBoostOutput && st.Coins >= Construction.OutputBoostCoins;
            if (GUI.Button(new Rect(0, y, half, 35 * u), "+1 ч за " + Construction.OutputBoostCoins + " монет" + (town.CanBoostOutput ? town.Campaign.CoinsShort(Construction.OutputBoostCoins) : " · уже 4 ч"), btn) && town.BuyOutputBoost()) { Toast("Двойная добыча на 1 ч", false); View.SaveNow(); }
            GUI.enabled = was && town.CanBoostOutput && town.AdsLeft > 0;
            if (GUI.Button(new Rect(half + gap, y, half, 35 * u), "+1 ч за рекламу · " + town.AdsLeft + " из " + Construction.AdsPerDay, btn) && town.AdOutputBoost()) { Toast("Двойная добыча на 1 ч", false); View.SaveNow(); }
            GUI.enabled = was;
        }
    }
}
