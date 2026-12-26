// Step U841: the old places of the archipelago (Core/Mysteries) in the interface: a touch on one, its sign on the map or the line «Пока ждёте» shows it with its card (Core/PlaceCard); the «Острова»
// tab has a card for each and how many stand again.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        Mysteries Old => View.Sites?.Campaign.Places;
        Texture OldPicture(int k) => sites != null ? sites.Place(k, Old != null && Old.Stage[k] >= Mysteries.READY) : null;
        void OldPlaces() { if (Mail != null) Mail.Came += k => View.Folk.Journal.Note(MailNews(k), Openings.SHOWN, 0, true); if (Old != null) Old.Finished = k => Toast(OldNews(k), false, 5f); }
        static string OldNews(int k) => "Восстановлено: " + Mysteries.LIST[k].Name + ". Там ждёт подарок";

        // the camera goes there and its card is opened
        void ToPlace(int k)
        {
            if (Old == null || !Old.Open(k)) return; campaignOpen = journalOpen = chronOpen = false; SetEarth(false); clearMode = false; SetBuild(false); selB = null; View.Picked = null; View.PickedKid = null; View.Touch?.Close(); if (Rig.Follow != null) Rig.FollowOn(null);
            int c = Old.Cell[k]; ClosePlace(); View.PickedCell = c; Rig.FlyTo(c % View.Land.W + .5f, c / View.Land.W + .5f, Mathf.Min(Rig.dist, 14));
        }

        bool DoPlace(PlaceCard.Do what, int k)
        {
            var old = Old; if (old == null || k < 0) return false; string name = Mysteries.LIST[k].Name;
            switch (what)
            {
                case PlaceCard.Do.Study: if (old.Study(k)) SoundView.Now?.Sounds.Found(); break;
                case PlaceCard.Do.Work: if (old.Work(k)) { SoundView.Now?.Sounds.Set(); Toast(name + ": работа началась", false, 3f); } else Toast(old.Lack(k), true, 3f); break;
                case PlaceCard.Do.Buy: var q = Mysteries.LIST[k]; Bought(q.Wood, q.Planks, q.Stone); return true;      // step U860
                case PlaceCard.Do.Skip: if (!old.Skip(k)) { int need = old.SkipCost(k) - View.Stock.Coins; if (need > 0) Toast("Не хватает " + need + " " + IslandCampaign.CoinGen(need), true, 3f); } break;
                case PlaceCard.Do.Watch: if (old.AdBoost(k)) { if (old.Stage[k] == Mysteries.WORK) Toast("Работа ускорена на 30 минут", false); } else Toast("На сегодня просмотры закончились", true); break;
                case PlaceCard.Do.Take: string gift = old.GiftText(k); if (old.Take(k)) { SoundView.Now?.Sounds.Done(); stageFrom = Time.unscaledTime; paper = true; Toast("Получено: " + gift, false, 6f); } break;
                case PlaceCard.Do.List: chartLand = Mysteries.LIST[k].Land; int land = chartLand; OpenCampaign(2); chartLand = land; return true;
                default: return false;
            }
            View.SaveNow(); return true;
        }
        bool paper;      // slips of paper over the map: a place stands again

        // on the «Острова» tab
        int keyMain = -1;
        void OldCard(int k, bool open, float wide, float u)
        {
            var old = Old; if (old == null || !old.Placed(k)) return; open = open && old.Open(k); var card = open ? PlaceCard.Of(old.Cell[k], View.Land, View.Folk, View.Decor, View.Sites) : null; int stage = old.Stage[k];
            string name = open ? card.Name + (stage == Mysteries.DONE ? " ✓" : "") : "Тайна архипелага", sub = open ? card.Line + (stage == Mysteries.DONE || stage == Mysteries.UNSEEN ? "" : " " + card.Note) : "На этом берегу скрыто древнее место. Откройте берег, чтобы его осмотреть.";
            keys.Clear(); keyMain = -1; if (open && stage != Mysteries.DONE) foreach (var a in card.Acts) { if (a.First && keyMain < 0) keyMain = keys.Count; keys.Add((KeyOf(a.What), a.Text)); } if (open) keys.Add(("pin", "Показать"));
            float inner = wide - 2 * EDGE * u, bar = stage == Mysteries.WORK && open ? 20 * u : 0, body = Mathf.Max((PICTURE + 14) * u, 37 * u + SubHigh(sub, wide, u)), rows = KeysHigh(inner, u); var r = Paper(body + bar + (rows > 0 ? rows + 12 * u : 0), wide, u);
            var tex = OldPicture(k); if (tex != null) { var was = GUI.color; if (!open) GUI.color = new Color(.12f, .22f, .24f, .55f * was.a); GUI.DrawTexture(Frame(r, u), tex, ScaleMode.ScaleToFit, true); GUI.color = was; } Words(r, name, sub, u); if (bar > 0) Bar(new Rect(r.x + EDGE * u, r.y + body + 2 * u, inner, 9 * u), (float)old.Part(k));
            if (keys.Count == 0) return; int hit = Keys(new Rect(r.x + EDGE * u, r.y + body + bar + 4 * u, inner, rows), u); keyMain = -1; if (hit < 0) return; if (hit == keys.Count - 1) { ToPlace(k); return; } var what = card.Acts[hit].What; if (what == PlaceCard.Do.Study || what == PlaceCard.Do.Take) ToPlace(k); DoPlace(what, k);
        }
        static string KeyOf(PlaceCard.Do what) => what == PlaceCard.Do.Study ? "look" : what == PlaceCard.Do.Work ? "build" : what == PlaceCard.Do.Skip || what == PlaceCard.Do.Buy ? "coin" : what == PlaceCard.Do.Watch ? "screen" : "gift";

        // on the card of all the shores: seven small pictures; a touch chooses the land
        const float OLD_ROW = 74;
        void OldRow(Rect r, float u, Action<int> choose)
        {
            var old = Old; int n = Mysteries.LIST.Length; float cell = r.width / n, side = Mathf.Min(cell - 2 * u, 44 * u); GUI.Label(new Rect(r.x, r.y, r.width, 22 * u), "Восстановлено тайн архипелага: " + old.Restored + " из " + old.Count, rowText);
            for (int k = 0; k < n; k++)
            {
                var at = new Rect(r.x + k * cell, r.y + 24 * u, cell, 48 * u); var tex = OldPicture(k); bool open = old.Open(k); if (tex != null) { var was = GUI.color; GUI.color = !open ? new Color(.12f, .22f, .24f, .4f * was.a) : old.Stage[k] < Mysteries.READY ? new Color(.72f, .76f, .76f, .85f * was.a) : was; GUI.DrawTexture(new Rect(at.center.x - side / 2, at.y, side, side), tex, ScaleMode.ScaleToFit, true); GUI.color = was; }
                if (GUI.Button(at, new GUIContent("", open ? Mysteries.LIST[k].Name : "Тайна архипелага"), GUIStyle.none)) choose(Mysteries.LIST[k].Land);
            }
        }

        // the sign over a place: where to look, what is left of the work, the present
        bool OldSign(Badge b, out Vector3 top)
        {
            top = default; var old = Old; if (old == null || !old.Open(b.Place)) return false; int c = old.Cell[b.Place]; double x = c % View.Land.W + .5, z = c / View.Land.W + .5; top = LandView.ToWorld(x + TerraMath.Wdx(x, z), View.Land.SampleY(x, z) + (b.Kind == Badge.Of.Gift || b.Kind == Badge.Of.Work ? 1.95 : 1.55), z + TerraMath.Wdz(x, z)); return true;
        }
    }
}
