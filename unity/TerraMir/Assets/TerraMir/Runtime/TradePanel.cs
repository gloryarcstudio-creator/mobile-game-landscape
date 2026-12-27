// Step U709: the market's trades and the merchant's ship as cards, in the campaign's worlds: what is given and what is got stand side by side as pictures,
// with what the stores hold. The page's sheets (DrawTrade, DrawShip) stay for older worlds.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        static readonly string[] GOODS = { "wood", "stone", "food", "planks", "furn", "cloth" }, GOODS_NAME = { "дерево", "камень", "еда", "доски", "мебель", "ткань" };
        static string GoodName(string r) { int k = Array.IndexOf(GOODS, r); return k < 0 ? r : GOODS_NAME[k]; }

        const float ROOMY = Sizes.ROOMY, TYPING = Sizes.TYPING;      // step U971
        static float SheetTop(float top, float bottom, float h, float u, float steady = 0) => Sizes.SheetTop(top, bottom, h, u, steady);

        // the dimmed land, the paper, the title and «Закрыть»; what is left for the content, or null when it has been closed
        Rect? SheetOf(string title, float wide, float high, float left, float right, float top, float bottom, float u, ref bool open, string under = null, float steady = 0)      // under: a second line, and the painted strip of Core/Vista behind both (step U967)
        {
            Aim(u); var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all); Shade(all, .14f, .22f, .23f, .65f);
            float w = Mathf.Min(right - left, wide), head = (under == null ? 54 : 72) * u, h = Mathf.Min(bottom - top - 34 * u, high + head + 12 * u + 1); var panel = new Rect((left + right - w) / 2, SheetTop(top, bottom, h, u, steady * u), w, h); IslandUI.Lay(panel, box); labelBold.normal.textColor = IslandUI.Ink;
            if (under != null) { IslandUI.Head(new Rect(panel.x, panel.y, w, 64 * u)); GUI.Label(new Rect(panel.x + 18 * u, panel.y + 2 * u, w - 131 * u, 25 * u), title, titleBeside); GUI.Label(new Rect(panel.x + 18 * u, panel.y + 25 * u, w - 131 * u, 18 * u), under, underStyle ?? (underStyle = new GUIStyle(label) { alignment = TextAnchor.MiddleLeft, wordWrap = false })); underStyle.fontSize = Mathf.RoundToInt(13 * u); }
            else GUI.Label(new Rect(panel.x + 15 * u, panel.y + 10 * u, w - 128 * u, 34 * u), title, titleBeside);
            if (GUI.Button(new Rect(panel.xMax - 102 * u, panel.y + 10 * u, 87 * u, 36 * u), "Закрыть", btn)) { open = false; return null; }
            return new Rect(panel.x + 15 * u, panel.y + head, w - 30 * u, h - head - 12 * u);
        }
        GUIStyle underStyle;

        // so much of a good: its picture and «6 дерева» beside it
        void Good(Rect r, string res, string words, float u) { var pic = GoodPicture(res); if (pic != null) GUI.DrawTexture(new Rect(r.x, r.y + (r.height - 46 * u) / 2, 46 * u, 46 * u), pic); GUI.Label(new Rect(r.x + 52 * u, r.y, r.width - 52 * u, r.height), words, aimName); }

        void DrawTradeCards(float u, float left, float right, float top, float bottom)
        {
            var town = View.Sites; var st = View.Stock; var offers = Market.Offers(town.List); var up = selB != null && selB.T == "market" ? Construction.UpCost(selB) : null; float row = 56 * u, total = offers.Count * row + (up != null ? row : 0);
            if (!(SheetOf(Market.Title, 600 * u, total, left, right, top, bottom, u, ref tradeOpen) is Rect view)) return; float wide = Inner(view, total, u), y = 0; Draw(view, ref tradeScroll, 0, total); tradeScroll = GUI.BeginScrollView(view, tradeScroll, new Rect(0, 0, wide, total));
            foreach (var t in offers)
            {
                var r = new Rect(0, y, wide, 50 * u); y += row; GUI.Box(r, GUIContent.none, hintStyle); float part = (wide - 124 * u) / 2; var words = t.Text.Split(new[] { " → " }, StringSplitOptions.None); Good(new Rect(8 * u, r.y, part - 26 * u, r.height), t.Give, words[0], u); GUI.Label(new Rect(part - 22 * u, r.y, 24 * u, r.height), "→", aimTick); Good(new Rect(part + 14 * u, r.y, part - 14 * u, r.height), t.Get, words[words.Length - 1], u);
                bool can = Market.CanDo(st, t), was = GUI.enabled; if (!can) GUI.Label(new Rect(wide - 116 * u, r.y, 104 * u, r.height), "нужно ещё " + (t.GiveN - st.Get(t.Give)), aimNote);
                else if (GUI.Button(new Rect(wide - 108 * u, r.y + 7 * u, 102 * u, 36 * u), "Обменять", btn) && Market.Do(st, t)) { View.SaveNow(); Toast(GoodName(t.Give) + ": " + st.Get(t.Give) + ", " + GoodName(t.Get) + ": " + st.Get(t.Get), false, 2.2f); }
            }
            if (up != null)
            {
                string lack = town.Lack(up[0], up[1], up[2]); bool pics = lack == "" && Pictured, hit = SheetRow(new Rect(0, y, wide, 50 * u), AnyPicture("market"), Market.Expand, lack != "" ? lack : pics ? "" : "+3 обмена · " + Construction.CostText(up[0], up[1], up[2]), -1, lack == "" ? "Расширить" : "", true, false, u);
                if (pics) { GlyphStyles(u); Ask(up[0], up[1], up[2]); float end = wide - 136 * u, w = PricesW(9 * u) + 2 * u; Prices(new Rect(end - w, y, w, 50 * u)); GUI.Label(new Rect(60 * u, y + 4 * u, end - w - 74 * u, 42 * u), "+3 обмена", aimNote); }      // step U977: its cost as pictures, like everywhere else
                if (hit && town.Upgrade(selB)) { tradeOpen = false; View.SaveNow(); }
            }
            GUI.EndScrollView();
        }
        Vector2 tradeScroll;

        void DrawShipCards(float u, float left, float right, float top, float bottom)
        {
            var s = View.Ship; if (s == null || s.St != "dock" || s.Off == null) { shipOpen = false; return; }
            var d = View.Decor.Kinds[s.Off.K]; string text = d.desc + " В поселении таких не делают. Корабль подождёт, сколько нужно."; float wide = Mathf.Min(right - left, 560 * u), pic = 120 * u, tw = wide - 30 * u - pic - 14 * u;
            float th = label.CalcHeight(new GUIContent(text), tw), high = Mathf.Max(pic, th + 34 * u) + 10 * u + s.Off.R.Length * 56 * u + 50 * u;
            if (!(SheetOf("Торговый корабль", wide, high, left, right, top, bottom, u, ref shipOpen) is Rect view)) return; float x = view.x, y = view.y; var tex = AnyPicture(s.Off.K); GUI.Box(new Rect(x, y, pic, pic), GUIContent.none, hintStyle); if (tex != null) GUI.DrawTexture(new Rect(x + 4 * u, y + 4 * u, pic - 8 * u, pic - 8 * u), tex);
            GUI.Label(new Rect(x + pic + 14 * u, y, tw, 28 * u), "Диковина: " + d.name, labelBold); GUI.Label(new Rect(x + pic + 14 * u, y + 32 * u, tw, th), text, label); y += Mathf.Max(pic, th + 34 * u) + 10 * u;
            for (int q = 0; q < s.Off.R.Length; q++)
            {
                string r = s.Off.R[q]; int need = s.Off.N[q], have = View.Stock.Get(r); SheetRow(new Rect(x, y, view.width, 50 * u), GoodPicture(r), char.ToUpperInvariant(GoodName(r)[0]) + GoodName(r).Substring(1), "нужно " + need + " · есть " + have, Mathf.Min(1, have / (float)need), "", true, have >= need, u); y += 56 * u;
            }
            string miss = s.Lack(); bool was = GUI.enabled; GUI.enabled = was && miss == ""; bool hit = GUI.Button(new Rect(x, y, view.width, 44 * u), miss != "" ? miss : "Обменять", btnOn); GUI.enabled = was; if (hit) BuyRare(s);
        }

        // shipBuy: the build mode with the decoration chosen
        void BuyRare(TradeShip s)
        {
            string k = s.Buy(); if (k == null) return; shipOpen = false; SetEarth(false); clearMode = false; selB = null; if (!buildMode) SetBuild(true); CancelPlace(); SetPath(false); SetBridge(false); SetStair(false); SetMove(false); decorKind = k;
            Toast(TradeShip.BoughtText(View.Decor.Kinds[k].name), false, 6.2f);
        }
    }
}
