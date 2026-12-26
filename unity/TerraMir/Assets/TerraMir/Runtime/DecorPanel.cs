// Step U781: the catalogue «Украшения» as a showcase. A tab for each shelf (Core/Shelves), on it cards with a large picture, the name, a few words
// and the price in pictures, red where the store has not got so much. Before, about eighty rows with small pictures stood in one long list.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        string decorShelf = ""; List<Shelf> shelves; Dictionary<int, int> standing; int shelvesAt = -1; float standingAt;
        GUIStyle decorName, decorSays, decorNew, decorHave, cozyName, cozySays; float decorU;

        void DecorStyles(float u)
        {
            if (decorName != null && decorU == u) return; decorU = u;
            GUIStyle Of(float size, FontStyle face, TextAnchor at, bool wrap = false) => new GUIStyle(label) { fontSize = Mathf.RoundToInt(size * u), font = face == FontStyle.Bold ? Lettering.Strong : null, fontStyle = face == FontStyle.Bold ? Lettering.Fat : face, alignment = at, wordWrap = wrap };
            decorName = Of(14, FontStyle.Bold, TextAnchor.MiddleCenter); decorSays = Of(12, FontStyle.Normal, TextAnchor.UpperCenter, true);
            cozyName = Of(14, FontStyle.Bold, TextAnchor.MiddleLeft); cozySays = Of(12.5f, FontStyle.Normal, TextAnchor.MiddleLeft);
            decorNew = Of(12, FontStyle.Bold, TextAnchor.MiddleCenter); IslandUI.Gold(decorNew); decorHave = Of(12, FontStyle.Bold, TextAnchor.MiddleCenter); IslandUI.Note(decorHave); decorNew.padding = decorHave.padding = new RectOffset(0, 0, 0, 0);
        }

        void DrawShowcase(float u, float left, float right, float top, float bottom)
        {
            var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all);
            Shade(all, 0, 0, 0, .45f);
            DecorStyles(u);
            if (decorView == null) decorView = View.GetComponent<DecorView>() ?? UnityEngine.Object.FindFirstObjectByType<DecorView>();
            if (shelves == null || shelvesAt != Time.frameCount) { var bay = View.Folk.Bay; shelves = Shelves.Of(View.Decor, bay != null ? bay.Deliveries : 0, bay != null && bay.Stones, View.Notebook != null && View.Notebook.Open); shelvesAt = Time.frameCount; }
            if (standing == null || Time.unscaledTime - standingAt > 1 || Time.unscaledTime < standingAt) { standing = Shelves.Standing(View.Land); standingAt = Time.unscaledTime; }

            // the open shelf and how high its cards are: the sheet is no higher than they ask
            float gap = 8 * u, w = Mathf.Min(right - left, 940 * u), iw = w - 30 * u, gw = iw - 18 * u; int across = Shelves.Across(gw, gap, 164 * u), open = Mathf.Max(0, shelves.FindIndex(s => s.Name == decorShelf));
            var things = shelves.Count > 0 ? shelves[open].Things : NOTHING; int rows = (things.Count + across - 1) / across; float cw = (gw - gap * (across - 1)) / across, total = rows == 0 ? 0 : -gap; for (int row = 0; row < rows; row++) total += RowHigh(things, row, across, cw, u) + gap;
            float h = Mathf.Min(Mathf.Min(bottom - top - 34 * u, 640 * u), Mathf.Max(400 * u, total + 113 * u)); var panel = new Rect((left + right - w) * .5f, top + 30 * u, w, h);
            GUI.Box(panel, GUIContent.none, box); float x = panel.x + 15 * u, y = panel.y + 10 * u;
            GUI.Label(new Rect(x, y, 130 * u, 36 * u), "Украшения", titleStyle);
            if (GUI.Button(new Rect(panel.xMax - 102 * u, y, 87 * u, 36 * u), "Закрыть", btn)) { SoundView.Now?.Sounds.Tap(); decorOpen = false; }
            // the comfort: how much of it there is, and what it is good for
            int has = View.Sites.Comfort(), need = View.Sites.ComfortNeed(); float bx = x + 128 * u, bw = panel.xMax - 112 * u - bx;
            GUI.Label(new Rect(bx, y - 2 * u, bw, 20 * u), "Уют " + has + " из " + need, cozyName); Bar(new Rect(bx + 104 * u, y + 5 * u, bw - 112 * u, 7 * u), Mathf.Min(1, has / (float)Mathf.Max(1, need)));
            GUI.Label(new Rect(bx, y + 17 * u, bw, 20 * u), has >= need ? "Уюта хватает: новому жителю нужно меньше еды." : "Украшения у домов добавляют уют: тогда новому жителю нужно меньше еды.", cozySays);
            y += 44 * u;
            if (shelves.Count == 0) return;
            // the tabs, each as wide as its words ask
            float sum = 0; foreach (var s in shelves) sum += W(s.Name); float more = (iw - 6 * u * (shelves.Count - 1)) / sum, tx = x;
            for (int k = 0; k < shelves.Count; k++)
            {
                float tw = W(shelves[k].Name) * more; var at = new Rect(tx, y, tw, 38 * u); tx += tw + 6 * u;
                var tab = k == open ? btnOn : btn; int size = Lettering.Fit(tab, shelves[k].Name, tw - 2 * u, .7f); bool hit = GUI.Button(at, shelves[k].Name, tab); tab.fontSize = size; if (hit && k != open) { SoundView.Now?.Sounds.Tap(); decorShelf = shelves[k].Name; dScroll = Vector2.zero; }
                if (shelves[k].Fresh && k != open) GUI.Box(new Rect(at.xMax - 15 * u, at.y + 4 * u, 11 * u, 11 * u), GUIContent.none, decorNew);
            }
            y += 46 * u;
            var view = new Rect(x, y, iw, panel.yMax - y - 12 * u);
            Draw(view, ref dScroll, 0, total); dScroll = GUI.BeginScrollView(view, dScroll, new Rect(0, 0, gw, total)); float ry = 0;
            for (int row = 0; row < rows; row++)
            {
                float high = RowHigh(things, row, across, cw, u);
                if (ry + high > dScroll.y && ry < dScroll.y + view.height)
                    for (int k = row * across; k < things.Count && k < (row + 1) * across; k++)
                        if (DecorCard(things[k], new Rect(k % across * (cw + gap), ry, cw, high), u)) { GUI.EndScrollView(); if ((Statues.Is(things[k].t) || Souvenirs.Is(things[k].t)) && View.Decor.Rare(things[k].k) == 0) AskStatue(things[k].t); else ChooseDecor(things[k].k); return; }
                ry += high + gap;
            }
            GUI.EndScrollView();
        }

        static readonly List<DecorKind> NOTHING = new List<DecorKind>();

        // a row is as high as the longest words on it ask; each is measured once
        readonly Dictionary<string, float> decorHigh = new Dictionary<string, float>(); float decorWide;
        float RowHigh(List<DecorKind> things, int row, int across, float cw, float u)
        {
            if (decorWide != cw) { decorWide = cw; decorHigh.Clear(); } float words = 34 * u;
            for (int k = row * across; k < things.Count && k < (row + 1) * across; k++)
            {
                var d = things[k]; if (!decorHigh.TryGetValue(d.k, out float h)) decorHigh[d.k] = h = decorSays.CalcHeight(new GUIContent(d.desc), cw - 14 * u);
                words = Mathf.Max(words, h);
            }
            return words + 144 * u;
        }

        bool DecorCard(DecorKind d, Rect r, float u)
        {
            const float PIC = 92; var bg = GUI.backgroundColor; if (d.k == decorKind) GUI.backgroundColor = new Color(1f, .85f, .4f);   // the one being put down
            bool hit = GUI.Button(r, new GUIContent("", d.name), btn); GUI.backgroundColor = bg;
            bool statue = Statues.Is(d.t), mine = !statue || View.Decor.Rare(d.k) > 0 || standing.ContainsKey(d.t); var tint = GUI.color; if (!mine) GUI.color = new Color(tint.r, tint.g, tint.b, tint.a * .5f);
            if (decorView != null && decorView.Preview(d.k) is Texture pic) GUI.DrawTexture(new Rect(r.center.x - PIC * .5f * u, r.y + 4 * u, PIC * u, PIC * u), pic, ScaleMode.ScaleToFit, true); GUI.color = tint;
            GUI.Label(new Rect(r.x + 3 * u, r.y + 96 * u, r.width - 6 * u, 20 * u), d.name, decorName);
            GUI.Label(new Rect(r.x + 7 * u, r.y + 115 * u, r.width - 14 * u, r.height - 144 * u), d.desc, decorSays);
            if (d.rare) GUI.Label(new Rect(r.x, r.yMax - 25 * u, r.width, 20 * u), statue && View.Decor.Rare(d.k) == 0 ? (mine ? "стоит в долине" : Statues.Left(d.t - Statues.FIRST, View.Notebook.Count, View.Notebook.List.Length)) : Souvenirs.Is(d.t) && View.Decor.Rare(d.k) == 0 ? "стоит в долине" : "в запасе: " + View.Decor.Rare(d.k), decorName);
            else { Ask(d.wood, d.planks, d.stone); Prices(new Rect(r.x + 4 * u, r.yMax - 26 * u, r.width - 8 * u, 22 * u), true); }
            if (View.Decor.IsNew(d.k)) GUI.Box(new Rect(r.xMax - 56 * u, r.y + 6 * u, 50 * u, 20 * u), "новое", decorNew);
            if (standing.TryGetValue(d.t, out int n)) GUI.Box(new Rect(r.x + 6 * u, r.y + 6 * u, 30 * u, 20 * u), Num(n), decorHave);
            return hit;
        }

        // step U866: the statues themselves under the message that they have come; a touch takes one to be put down
        List<string> printKeys; string printSaid;      // the same for the presents of the neighbours (step U896)
        void StatuePrint(Rect plate, float u)
        {
            bool present = printSaid != null && toastMsg == printSaid; var all = present ? printKeys : View.StatuesNew?.ConvertAll(q => Statues.LIST[q].Key); if (all == null || !present && toastMsg != View.StatuesSaid || buildMode) return; if (decorView == null) decorView = View.GetComponent<DecorView>(); if (decorView == null) return; int n = Mathf.Min(3, all.Count); float side = 84 * u, gap = 8 * u, x = plate.center.x - (n * side + (n - 1) * gap) / 2;
            for (int k = 0; k < n; k++, x += side + gap)
            {
                string key = all[all.Count - n + k]; var r = new Rect(x, plate.yMax + 8 * u, side, side); drawn.Add(r); GUI.Box(r, GUIContent.none, hintStyle); var pic = decorView.Preview(key); if (pic != null) GUI.DrawTexture(new Rect(r.x + 5 * u, r.y + 5 * u, side - 10 * u, side - 10 * u), pic, ScaleMode.ScaleToFit, true);
                if (!GUI.Button(r, GUIContent.none, GUIStyle.none)) continue; toastUntil = 0; ClosePlace(); View.Picked = null; View.PickedKid = null; if (View.Decor.Rare(key) > 0) { SetBuild(true); buildTab = BuildTab.Paths; ChooseDecor(key); } return;
            }
        }

        // step U865: a statue that cannot be put down just now: it is shown where it stands, or it is said what it takes
        void AskStatue(int t)
        {
            var land = View.Land; for (int c = 0; c < land.N; c++) if (land.Obj[c] == t) { SoundView.Now?.Sounds.Tap(); decorOpen = false; SetBuild(false); Rig.FlyTo(c % land.W + .5f, c / land.W + .5f, 16); View.PickedCell = c; return; }
            Toast("Блокнот наблюдений: " + Statues.Left(t - Statues.FIRST, View.Notebook.Count, View.Notebook.List.Length) + ", и статуя ваша", true);
        }

        // choose it: tool.build = 'decor' in the build mode
        void ChooseDecor(string key)
        {
            SetEarth(false); clearMode = false; selB = null; if (!buildMode) SetBuild(true);
            CancelPlace(); SetPath(false); SetBridge(false); SetStair(false); SetMove(false);
            decorKind = key; View.Decor.WayOf = ""; decorOpen = false; SoundView.Now?.Sounds.Tap();
        }
    }
}
