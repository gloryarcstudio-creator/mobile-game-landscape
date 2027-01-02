// Step U1206: once the player has seen the shore of a new land (Runtime/ShorePanel) a page tells what it has in store: what the explorers have brought, whom one may meet there, the old building that waits for a master
// and the bridge that is wanted. It is opened again from the land's card on the map. Before, a message of three dense lines and another one eight seconds later told of it. Whoever has not been met yet is an empty frame of the album; a touch tells where it lives.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        int foundK, foundOne = -1; bool foundJoined, foundAgain; GUIStyle foundHint;      // again: opened from the map; the land whose page is open in the place of a stage's (stageOpen), 0: none; the entry of the notebook that was touched

        void OpenFound(int k, bool again = false) { foundK = k; stageAgain = false; foundAgain = again; foundOne = -1; foundJoined = Newfound.Joined(View.Sites, k); stageOpen = true; stageScroll = Vector2.zero; stageFrom = Time.unscaledTime; news.Drop(Voyage.BROUGHT); View.Voyage.RuinNote = null; SoundView.Now?.Sounds.Hello(); }

        void DrawFound(float u, float left, float right, float top, float bottom)
        {
            Aim(u); JournalStyles(u); AlbumStyles(u); var L = Voyage.LANDS[foundK]; var book = View.Notebook; var ruin = Newfound.Ruin(View.Sites, foundK); float step = 56 * u, side = 78 * u, gap = 12 * u, names = 34 * u, wideMost = 640 * u;
            if (foundHint == null || foundHint.fontSize != rowSub.fontSize) foundHint = new GUIStyle(rowSub) { wordWrap = true, alignment = TextAnchor.UpperCenter }; string hint = foundOne >= 0 && book != null ? book.List[foundOne].h : null; float told = hint == null ? 0 : foundHint.CalcHeight(new GUIContent(hint), wideMost - 70 * u) + 8 * u;
            float total = (foundAgain ? 0 : step) + (book != null ? 30 * u + side + names + told : 0) + (ruin != null ? step : 0) + (foundJoined ? 0 : step) + 2 * u;
            if (!(SheetOf(L.Name, wideMost, total, left, right, top, bottom, u, ref stageOpen, foundAgain ? "Что есть на этой земле" : "Новая земля открыта") is Rect view)) return; float wide = Inner(view, total, u), y = 0; Draw(view, ref stageScroll, 0, total); stageScroll = GUI.BeginScrollView(view, stageScroll, new Rect(0, 0, wide, total));
            if (!foundAgain) { SheetRow(new Rect(0, y, wide, 50 * u), AnyPicture("boat"), "Разведчики привезли", Voyage.GiftText(Voyage.VOY_GIFT[foundK]), -1, "", true, true, u); y += step; }
            if (book != null)
            {
                GUI.Label(new Rect(0, y, wide, 26 * u), "Кого здесь можно встретить", rowText); y += 30 * u; var all = Newfound.DWELLERS[foundK]; float cell = Mathf.Min(side + gap + 12 * u, (wide - 4 * u) / all.Length), x = (wide - cell * all.Length) / 2;
                foreach (string key in all)
                {
                    int k = book.Index(key); if (k < 0) continue; var r = new Rect(x + (cell - side) / 2, y, side, side); bool has = AlbumView.Now != null && AlbumView.Now.Has(k), seen = book.When[k] >= 0; Print(r, has ? AlbumView.Now.Photo(k) : null, 4 * u, has || !seen);
                    if (!seen && Event.current.type == EventType.Repaint) Glyph(new Rect(r.x + side * .28f, r.y + side * .28f, side * .44f, side * .44f), "paw", false, .5f); if (k == foundOne) Outlined(r, 2 * u);
                    GUI.Label(new Rect(x + 1 * u, r.yMax + 3 * u, cell - 2 * u, Lettering.High(albumName, 30 * u)), book.List[k].n, albumName); if (GUI.Button(new Rect(x, y, cell, side + names), GUIContent.none, GUIStyle.none)) { foundOne = foundOne == k ? -1 : k; SoundView.Now?.Sounds.Tap(); } x += cell;
                }
                y += side + names; if (hint != null) { GUI.Label(new Rect(20 * u, y, wide - 40 * u, told), hint, foundHint); y += told; }
            }
            if (ruin != null) { if (SheetRow(new Rect(0, y, wide, 50 * u), AnyPicture(ruin.T), Construction.Kinds[ruin.T].Name, "старая постройка ждёт мастеров", -1, "Осмотреть", true, false, u)) { stageOpen = false; selB = ruin; Rig.FlyTo(ruin.I + 1, ruin.J + 1, 16); } y += step; }
            if (!foundJoined)
            {
                var r = new Rect(0, y, wide, 50 * u); bool build = SheetRow(r, null, "Мост", "по нему сюда пойдут строители и жители", -1, "Построить", true, false, u); if (Event.current.type == EventType.Repaint) Glyph(new Rect(r.x + 13 * u, r.y + 9 * u, 32 * u, 32 * u), "bridge"); y += step;
                if (build) { stageOpen = false; Rig.FlyTo((float)L.Cx, (float)L.Cz, 38); SetBuild(true); SetBridge(true); }
            }
            GUI.EndScrollView(); if (!stageOpen) foundK = 0;
        }

        static void Outlined(Rect r, float w, Color? c = null) { var was = GUI.color; var of = c ?? new Color(.11f, .45f, .47f); GUI.color = new Color(of.r, of.g, of.b, was.a); foreach (var q in new[] { new Rect(r.x - w, r.y - w, r.width + 2 * w, w), new Rect(r.x - w, r.yMax, r.width + 2 * w, w), new Rect(r.x - w, r.y, w, r.height), new Rect(r.xMax, r.y, w, r.height) }) GUI.DrawTexture(q, Texture2D.whiteTexture); GUI.color = was; }
    }
}
