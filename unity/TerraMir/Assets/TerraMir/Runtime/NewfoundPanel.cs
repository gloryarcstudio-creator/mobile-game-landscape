// Step U1206: once the player has seen the shore of a new land (Runtime/ShorePanel) a page tells what it has in store: what the explorers have brought, whom one may meet there, the old building that waits for a master
// and the bridge that is wanted. It is opened again from the land's card on the map. Before, a message of three dense lines and another one eight seconds later told of it. Whoever has not been met yet is an empty frame of the album; a touch tells where it lives.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        int foundK, foundOne = -1; bool foundJoined, foundAgain; GUIStyle foundHint, foundWhom;      // again: opened from the map; the land whose page is open in the place of a stage's (stageOpen), 0: none; the entry of the notebook that was touched

        void OpenFound(int k, bool again = false) { foundK = k; stageAgain = false; foundAgain = again; foundOne = -1; foundJoined = Newfound.Joined(View.Sites, k); stageOpen = true; stageScroll = Vector2.zero; stageFrom = Time.unscaledTime; news.Drop(Voyage.BROUGHT); View.Voyage.RuinNote = null; SoundView.Now?.Sounds.Hello(); }

        // step U1292: the land as a painted picture with those who live there and its name on a ribbon (as the page of a stage has it, Runtime/StagePanel); under them the album of whom one may meet, and as tiles what has been brought and what there is to do
        void DrawFound(float u, float left, float right, float top, float bottom)
        {
            Stagestyles(u); AlbumStyles(u); var L = Voyage.LANDS[foundK]; var book = View.Notebook; var ruin = Newfound.Ruin(View.Sites, foundK); float t = Time.unscaledTime - stageFrom, wide = Mathf.Min(right - left, 660 * u), pad = 14 * u, side = 74 * u, gap = 8 * u, names = 32 * u, tile = 104 * u, pic = 150 * u, under = 32 * u, room = bottom - top - 34 * u;
            if (foundHint == null || foundHint.fontSize != rowSub.fontSize) { foundHint = new GUIStyle(rowSub) { wordWrap = true, alignment = TextAnchor.UpperCenter }; foundWhom = new GUIStyle(rowText) { wordWrap = false, alignment = TextAnchor.MiddleCenter }; } string hint = foundOne >= 0 && book != null ? book.List[foundOne].h : null; float told = hint == null ? 0 : foundHint.CalcHeight(new GUIContent(hint), wide - 90 * u) + 6 * u; if (book != null) foreach (string key in Newfound.DWELLERS[foundK]) { int k = book.Index(key); if (k >= 0) names = Mathf.Max(names, albumName.CalcHeight(new GUIContent(book.List[k].n), Mathf.Min(side + 26 * u, (wide - 2 * pad - 24 * u) / Newfound.DWELLERS[foundK].Length) - 2 * u) + 4 * u); } int tiles = (foundAgain ? 0 : 1) + (ruin != null ? 1 : 0) + (foundJoined ? 0 : 1);
            float list = (book != null ? 28 * u + side + names + told : 0) + (tiles > 0 ? tile + 5 * u : 0), high = pic + under + list + pad + 3 * u; if (high > room) { pic = Mathf.Max(100 * u, pic - (high - room)); high = Mathf.Min(room, pic + under + list + pad + 3 * u); } var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all); Shade(all, .14f, .22f, .23f, .65f); var panel = new Rect((left + right - wide) / 2, SheetTop(top, bottom, high, u), wide, high); IslandUI.Lay(panel, box);
            var face = Stagehead(panel, pic, StageArt.LAND + foundK, false, t, u); if (GUI.Button(new Rect(panel.xMax - 102 * u, panel.y + 10 * u, 87 * u, 36 * u), "Закрыть", btn)) { stageOpen = false; foundK = 0; return; } Stageribbon(panel, face, foundAgain ? "ЗЕМЛЯ АРХИПЕЛАГА" : "НОВАЯ ЗЕМЛЯ", L.Name, t, u);
            var view = new Rect(panel.x + pad, face.yMax + under, wide - 2 * pad, panel.yMax - pad - face.yMax - under); bool slides = list > view.height + 1; float inner = slides ? Inner(view, list, u) : view.width, y = 0; if (slides) { Draw(view, ref stageScroll, 0, list); stageScroll = GUI.BeginScrollView(view, stageScroll, new Rect(0, 0, inner, list)); } else GUI.BeginGroup(view); var was = GUI.color;
            if (book != null)
            {
                GUI.Label(new Rect(0, y, inner, 24 * u), "Кого здесь можно встретить", foundWhom); y += 28 * u; var who = Newfound.DWELLERS[foundK]; float cell = Mathf.Min(side + 26 * u, (inner - 4 * u) / who.Length), x = (inner - cell * who.Length) / 2;
                foreach (string key in who)
                {
                    int k = book.Index(key); if (k < 0) continue; var r = new Rect(x + (cell - side) / 2, y, side, side); bool has = AlbumView.Now != null && AlbumView.Now.Has(k), seen = book.When[k] >= 0; Print(r, has ? AlbumView.Now.Photo(k) : null, 4 * u, has || !seen);
                    if (!seen && Event.current.type == EventType.Repaint) Glyph(new Rect(r.x + side * .28f, r.y + side * .28f, side * .44f, side * .44f), "paw", false, .5f); if (k == foundOne) Outlined(r, 2 * u);
                    GUI.Label(new Rect(x + 1 * u, r.yMax + 3 * u, cell - 2 * u, names), book.List[k].n, albumName); if (GUI.Button(new Rect(x, y, cell, side + names), GUIContent.none, GUIStyle.none)) { foundOne = foundOne == k ? -1 : k; SoundView.Now?.Sounds.Tap(); } x += cell;
                }
                y += side + names; if (hint != null) { GUI.Label(new Rect(30 * u, y, inner - 60 * u, told), hint, foundHint); y += told; }
            }
            if (tiles > 0) y += 5 * u; float tw = tiles == 0 ? 0 : Mathf.Min((inner - gap * (tiles - 1)) / tiles, tiles == 1 ? 330 * u : 9999), from = (inner - tw * tiles - gap * (tiles - 1)) / 2; int nth = 0; bool narrow = tiles > 2; Rect Next(out bool ready) { float q = Mathf.Clamp01((t - .45f - .1f * nth) / .3f); ready = q >= .5f; GUI.color = new Color(1, 1, 1, q); return new Rect(from + nth++ * (tw + gap), y + (1 - q) * (1 - q) * 16 * u, tw, tile); } bool on;
            if (!foundAgain) Stagetile(Next(out on), AnyPicture("boat"), null, "Разведчики привезли", Voyage.GiftText(Voyage.VOY_GIFT[foundK]), "", narrow, u);
            if (ruin != null && Stagetile(Next(out on), AnyPicture(ruin.T), null, Construction.Kinds[ruin.T].Name, "старая постройка", "Осмотреть", narrow, u) && on) { stageOpen = false; selB = ruin; Rig.FlyTo(ruin.I + 1, ruin.J + 1, 16); }
            if (!foundJoined && Stagetile(Next(out on), null, "bridge", "Мост", "по нему сюда придут жители", "Построить", narrow, u) && on) { stageOpen = false; Rig.FlyTo((float)L.Cx, (float)L.Cz, 38); SetBuild(true); SetBridge(true); }
            GUI.color = was; if (slides) GUI.EndScrollView(); else GUI.EndGroup(); if (!stageOpen) foundK = 0;
        }

        static void Outlined(Rect r, float w, Color? c = null) { var was = GUI.color; var of = c ?? new Color(.11f, .45f, .47f); GUI.color = new Color(of.r, of.g, of.b, was.a); foreach (var q in new[] { new Rect(r.x - w, r.y - w, r.width + 2 * w, w), new Rect(r.x - w, r.yMax, r.width + 2 * w, w), new Rect(r.x - w, r.y, w, r.height), new Rect(r.xMax, r.y, w, r.height) }) GUI.DrawTexture(q, Texture2D.whiteTexture); GUI.color = was; }
    }
}
