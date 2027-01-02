// Step U712: the panel of a touched building in the campaign (Core/BuildingCard): its picture, name, state and bar, the workers with − and +, and a row of buttons
// for all that can be done with it. The building itself stands in a light frame on the map while its panel is open.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        BuildingCard bcard; Building bcardOf; float bcardNext, bcardU; GUIStyle bcardLine, bcardNote;

        void CardStyles(float u)
        {
            if (bcardLine == null || bcardU != u) { bcardU = u; bcardLine = new GUIStyle(label) { fontSize = Mathf.RoundToInt(14 * u), wordWrap = true }; bcardNote = new GUIStyle(bcardLine) { fontSize = Mathf.RoundToInt(13 * u) }; bcardNote.normal.textColor = new Color(.30f, .40f, .40f); }
        }

        void DrawBuildingCard(float u, float left, float right, float gap, ref float above)
        {
            if (bcard == null || bcardOf != selB || Event.current.type == EventType.Layout && Time.unscaledTime >= bcardNext) { bcardOf = selB; bcardNext = Time.unscaledTime + .25f; bcard = BuildingCard.Of(selB, View.Sites, View.Voyage.CanSail(selB), View.Folk.Bay.Phase, View.Ship != null && View.Ship.St == "dock", View.Kids.List, look: sites != null && (sites.CanLook(selB) || sites.Yards(selB)), away: AboardFrom() == selB, fly: CanFly(selB), help: !selB.Done && View.Wallcrew != null && View.Sites.LeftSeconds(selB) >= 8 && View.Wallcrew.Fits(selB), berries: selB.T == "gather" && selB.Done && View.Berrylife != null && View.Berrylife.Calls, jam: selB.T == "gather" && selB.Done && View.Jamlife != null && Jamkinds() >= 0, beacon: selB.T == Core.Rooms.BEACON && selB.Done && !selB.Ruin && View.Beaconlife != null, salute: selB.T == "hall" && selB.Done && !selB.Ruin && View.Skyfirelife != null && View.Skyfirelife.Calls, stones: selB.T == "quarry" && selB.Done && !selB.Ruin && View.Geodelife != null && View.Geodelife.Calls, mow: selB.T == "stable" && selB.Done && View.Mowlife != null && View.Mowlife.Calls, boat: (selB.T == "pier" || selB.T == "boats") && View.Boatberth != null && View.Boatberth.Quay != null); if (cancelB == selB && Time.unscaledTime < cancelArm) bcard.Reword(BuildingCard.Do.Cancel, "Точно?"); if (selB.T == Shorecast.KIND && View.Fishmet() > 0) bcard.Tally(BuildingCard.Do.Peek, "fish", View.Fishmet() + " из " + Catch.Of); }
            CardStyles(u);
            var c = bcard; var tex = sites != null ? sites.Portrait(selB) : null; float pad = 8 * u, pic = 64 * u, all = 2 * pad - gap; foreach (var a in c.Acts) all += ActW(a) + gap; float bw = Mathf.Min(right - left, all > 640 * u && all <= 860 * u ? all + 1 : 640 * u) /* step U1290: a wider card rather than a second row for one button */, tx = left + pad + pic + 10 * u, shut = 40 * u + gap, crew = c.Places > 0 ? 2 * 46 * u + 60 * u : 0, tw = left + bw - tx - pad - crew - shut;      // step U845: shut: the cross, as on the other cards
            float lh = bcardLine.CalcHeight(new GUIContent(c.Line), tw), nh = c.Note == "" ? 0 : bcardNote.CalcHeight(new GUIContent(c.Note), tw), body = Mathf.Max(pic, 22 * u + lh + nh + (c.Part >= 0 ? 12 * u : 0));
            // the buttons, in as many rows as they need
            float inner = bw - 2 * pad, x = 0; int faces = c.Who.Count + c.Children.Count, rows = c.Acts.Count + faces > 0 ? 1 : 0; void Wide(float w) { if (x > 0 && x + w > inner) { rows++; x = 0; } x += w + gap; }
            foreach (var a in c.Acts) Wide(Mathf.Min(inner, ActW(a))); int least = rows; float from = x, small = 44 * u; void Named() { rows = least; x = from; foreach (int k in c.Who) Wide(ChipW(Folk.Name(k))); foreach (var h in c.Children) Wide(ChipW(Doings.NameOf(h))); }
            // step U873: a card as low as may be: where the faces with their names would need one more row they stand there without, or beside the building's name
            bool bare = false, beside = false; Named(); if (rows > least) { bare = true; rows = least; x = from; for (int n = 0; n < faces; n++) Wide(small); }
            if (rows > least)
            {
                float says = Mathf.Max(titleStyle.CalcSize(new GUIContent(c.Name)).x, Mathf.Max(bcardLine.CalcSize(new GUIContent(c.Line)).x, c.Note == "" ? 0 : bcardNote.CalcSize(new GUIContent(c.Note)).x)) + 6 * u, need = faces * (small + gap);
                if (says + need <= tw) { beside = true; rows = least; tw -= need; } else { bare = false; Named(); }
            }
            float bh = pad + body + (rows > 0 ? 4 * u + rows * (40 * u + gap) - gap + pad : pad), by = above - bh - 4 * u; var bar = new Rect(left, by, bw, bh); drawn.Add(bar); cardBox = bar; IslandUI.Lay(bar, box);
            if (tex != null) GUI.DrawTexture(new Rect(left + pad, by + pad + (body - pic) * .5f, pic, pic), tex);
            float y = by + pad - 1 * u; labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(tx, y, tw, Lettering.High(titleStyle, 22 * u)), c.Name, titleStyle); y += 22 * u; GUI.Label(new Rect(tx, y, tw, lh), c.Line, bcardLine); y += lh;
            if (nh > 0) { GUI.Label(new Rect(tx, y, tw, nh), c.Note, bcardNote); y += nh; } if (c.Part >= 0) Bar(new Rect(tx + 3 * u, y + 4 * u, tw - 6 * u, 6 * u), (float)c.Part);
            if (crew > 0)
            {
                float cx = left + bw - pad - crew - shut, cy = by + pad + (body - 44 * u) * .5f; if (Button(new Rect(cx, cy, 46 * u, 44 * u), "−", false, c.Workers > 0)) { View.Folk.RemoveWorker(selB); bcardNext = 0; }
                GUI.Label(new Rect(cx + 46 * u, cy - 1 * u, 60 * u, 26 * u), c.Workers + " из " + c.Places, CrewCount(u)); GUI.Label(new Rect(cx + 46 * u, cy + 20 * u, 60 * u, 20 * u), "работают", crewWord);
                if (Button(new Rect(cx + 106 * u, cy, 46 * u, 44 * u), "+", c.Workers == 0 && c.Free > 0, c.Workers < c.Places && c.Free > 0)) { View.Folk.AddWorker(selB, c.Places); bcardNext = 0; }
            }
            x = 0; y = by + pad + body + 4 * u;
            foreach (var a in c.Acts)
            {
                float w = Mathf.Min(inner, ActW(a)); if (x > 0 && x + w > inner) { x = 0; y += 40 * u + gap; }
                if (a.Price == null || !Pictured ? Button(new Rect(left + pad + x, y, w, 40 * u), a.Text, a.First, a.Can) : Priced(new Rect(left + pad + x, y, w, 40 * u), a)) { bcardNext = 0; Do(a.What); break; } x += w + gap;
            }
            if (beside) { x = tx + tw + gap - left - pad; y = by + pad + (crew > 0 ? (body - 40 * u) * .5f : 0); inner = bw; }
            for (int n = 0; n < faces; n++)      // step U845: who lives or works here; a touch goes to them
            {
                int k = n < c.Who.Count ? c.Who[n] : -1; var h = k < 0 ? c.Children[n - c.Who.Count] : null; if (k >= View.Folk.People.Count) continue; string name = k >= 0 ? Folk.Name(k) : Doings.NameOf(h); float w = bare ? small : ChipW(name); if (x > 0 && x + w > inner) { x = 0; y += 40 * u + gap; }
                if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); if (Chip(new Rect(left + pad + x, y, w, 40 * u), folkView == null ? null : k >= 0 ? folkView.Face(k) : folkView.Face(h), name, bare)) { Visit(k, h); break; } x += w + gap;
            }
            if (selB != null && Button(new Rect(left + bw - pad - 40 * u, by + pad, 40 * u, 40 * u), "×", false)) selB = null;
            above = by - gap;
        }

        // a button with a face and a name
        GUIStyle chip; float chipU;
        float ChipW(string name) { float u = U; if (chip == null || chipU != u) { GlyphStyles(u); chipU = u; chip = new GUIStyle(sideBtn); chip.padding = new RectOffset((int)(41 * u), (int)(12 * u), sideBtn.padding.top, sideBtn.padding.bottom); chip.wordWrap = false; } return Mathf.Ceil(chip.CalcSize(new GUIContent(name)).x + 2 * u); }
        bool Chip(Rect r, Texture face, string name, bool bare = false)
        {
            float u = U; drawn.Add(r); bool hit = GUI.Button(r, bare ? "" : name, chip); if (face != null) { float s = (bare ? 34 : 32) * u; GUI.BeginGroup(new Rect(bare ? r.center.x - s * .5f : r.x + 6 * u, r.y + (bare ? 2 : 3) * u, s, s)); GUI.DrawTexture(new Rect(-s * .13f, -s * .02f, s * 1.26f, s * 1.26f), face); GUI.EndGroup(); }      // the head and the shoulders
            if (hit) SoundView.Now?.Sounds.Tap(); return hit;
        }
        // the view goes to a resident or a child, and their card opens; who is at home is looked for there
        void Visit(int k, Kids.Kid h)
        {
            var home = selB; selB = null; View.Picked = k >= 0 ? View.Folk.People[k] : null; View.PickedKid = h; rcardNext = 0; bool inside = h != null && ResidentCard.Inside(h);
            float x = k >= 0 ? (float)View.Picked.X : inside ? home.I + 1 : (float)h.X, z = k >= 0 ? (float)View.Picked.Z : inside ? home.J + 1 : (float)h.Z; Rig.FlyTo(x, z, Mathf.Min(Rig.dist, 14));
        }

        // step U732: the price of an upgrade, of a site finished at once, what a till holds: pictures with numbers after the words
        void PriceOf(BuildingCard.Act a) { price.Clear(); foreach (var q in a.Price) price.Add(new Cost { Glyph = q.Glyph, Text = q.Text, Tone = q.Lack ? 1 : 0 }); }
        float ActW(BuildingCard.Act a) { if (a.Price == null || !Pictured) return W(a.Text); GlyphStyles(U); PriceOf(a); return WordW(a.Word) + PricesW(9 * U) + 32 * U; }
        bool Priced(Rect r, BuildingCard.Act a) { PriceOf(a); return Paid(r, a.Word, a.First, a.Can); }
        // a button with words and, after them, what stands in the list of prices
        bool Paid(Rect r, string word, bool first, bool can)
        {
            float u = U; GlyphStyles(u); drawn.Add(r); bool was = GUI.enabled; GUI.enabled = was && can; bool hit = GUI.Button(r, word, first ? wordBtnOn : wordBtn); GUI.enabled = was;
            float x = r.x + 20 * u + WordW(word); Prices(new Rect(x, r.y, r.xMax - x - 8 * u, r.height), false, can ? 1 : .7f, first); if (hit) SoundView.Now?.Sounds.Tap(); return hit;
        }

        GUIStyle crewCount, crewWord;
        GUIStyle CrewCount(float u)
        {
            if (crewCount == null || crewCount.fontSize != Mathf.RoundToInt(15 * u)) { crewCount = new GUIStyle(label) { fontSize = Mathf.RoundToInt(15 * u), font = Lettering.Strong, fontStyle = Lettering.Fat, alignment = TextAnchor.MiddleCenter, wordWrap = false }; crewCount.padding = new RectOffset(0, 0, 0, 0); crewWord = new GUIStyle(crewCount) { fontSize = Mathf.RoundToInt(11 * u), font = null, fontStyle = FontStyle.Normal }; }
            return crewCount;
        }

        void Do(BuildingCard.Do what)
        {
            var town = View.Sites; var b = selB;
            switch (what)
            {
                case BuildingCard.Do.Finish: if (town.Skip(b)) { Toast("Стройка завершена за монеты", false); View.SaveNow(); } break;
                case BuildingCard.Do.Hurry: if (town.AdBoost(b)) { Toast(b.Done ? "Стройка завершена" : "Стройка ускорена на 30 минут", false); View.SaveNow(); } break;
                case BuildingCard.Do.Collect: int got = town.Campaign.Collect(b); if (got > 0) { if (sites != null && sites.Above(b, out var top)) { if (Pictured) Rise(top, got, "coin"); else rising.Add((top, "+" + got + " " + IslandCampaign.CoinWord(got), null, Time.unscaledTime)); } View.SaveNow(); } break;
                case BuildingCard.Do.Peek: LookIn(b); break;      // step U1187
                case BuildingCard.Do.Improve: if (town.Campaign.Improve(b)) { Toast("Доход удвоен", false); View.SaveNow(); } break;
                case BuildingCard.Do.Leisure: OpenCampaign(1); break;
                case BuildingCard.Do.Aims: OpenCampaign(0); break;
                case BuildingCard.Do.Seals: int seals = town.CollectSeals(); if (seals > 0) { Toast("Получено марок: " + seals, false); View.SaveNow(); } break;
                case BuildingCard.Do.Terrace: if (town.OpenTeaTerrace(b)) { Toast("Летняя терраса открыта · уют +5", false); View.SaveNow(); } break;
                case BuildingCard.Do.Move: StartMoving(b); break;
                case BuildingCard.Do.Cancel: CancelSite(b); break;
                case BuildingCard.Do.Paint: StartPainting(b); break;
                case BuildingCard.Do.Restore: town.Restore(b); break;
                case BuildingCard.Do.Bridge: BridgeTo(b); break;
                case BuildingCard.Do.Way: if (town.Access.Make(b)) { SoundView.Now?.Sounds.Set(); View.Discovery.AfterChange(); View.SaveNow(); } break;      // step U887
                case BuildingCard.Do.Buy: Bought(bcard.Cost[0], bcard.Cost[1], bcard.Cost[2]); break;
                case BuildingCard.Do.Upgrade: town.Upgrade(b); break;
                case BuildingCard.Do.Finds: OpenJournal(); jFinds = true; break;
                case BuildingCard.Do.Voyage: View.Voyage.Start(View.Voyage.NextLand()); break;
                case BuildingCard.Do.Beacon: PlayBeacon(); break;      // step U1277
                case BuildingCard.Do.Skyfire: PlaySkyfire(); break;      // step U1271
                case BuildingCard.Do.Stones: Rig.FlyTo(b.I + 1, b.J + 1, Rig.dist); PlayStones(b); break;      // step U1269
                case BuildingCard.Do.Mow: Rig.FlyTo(b.I + 1, b.J + 1, Rig.dist); PlayMowing(b.I + 1, b.J + 1); break;      // step U1268
                case BuildingCard.Do.Jam: Rig.FlyTo(b.I + 1, b.J + 1, Rig.dist); PlayJam(); break;      // step U1265
                case BuildingCard.Do.Berries: Rig.FlyTo(b.I + 1, b.J + 1, Rig.dist); PlayBerries(-1, b); break;      // step U1264
                case BuildingCard.Do.Help: PlayWalls(b); break;      // step U1263
                case BuildingCard.Do.Boat: PlayBoat(); break;      // step U1256
                case BuildingCard.Do.Fly: Ascend(b); break;      // step U1240
                case BuildingCard.Do.Aboard: GoAboard(); break;      // step U1237
                case BuildingCard.Do.Trade: tradeOpen = true; break;
                case BuildingCard.Do.Ship: shipOpen = true; break;
                case BuildingCard.Do.Fishers: Sail(); break;
            }
        }
    }
}
