// Step U715: the notebook of sightings as an album (AlbumView takes the photographs). First what goes on right now and the eight sections with their bars; in a
// section the photographs, five in a row, and below them what is still to be found, with its hint. A photograph that is touched opens large. The page's list
// (NotebookPanel) stays for older worlds.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const int ACROSS = 5;
        int albumBig = -1; string albumKey; float[] albumH; readonly List<int> albumSeen = new List<int>(), albumNot = new List<int>(); GUIStyle albumName, albumMark; Vector2 groupScroll;

        // step U911: what time it is for the notebook, and how long till an entry can be met
        double SummerIn(double s) => View.Weather.SummerPhase((View.Folk.Journal != null ? View.Folk.Journal.PlayT : 0) + s);
        static double EveIn(double s) => Evening.At(Time.time + s);
        string SkyNow() => View.Weather.K < .3 ? "ясно" : View.Weather.Cur == "rain" ? "дождь" : View.Weather.Cur == "storm" ? "гроза" : View.Weather.Cur == "fog" ? "туман" : "ясно";
        GUIStyle albumSoon, albumWaits; string momentNow = "", momentNext = ""; float momentAt = -9; readonly Dictionary<int, double> waits = new Dictionary<int, double>();
        double WaitOf(Notebook book, int k) { if (!waits.TryGetValue(k, out double w)) waits[k] = w = Moments.Wait(book.List[k].k, SummerIn, EveIn); return w; }
        void Moment()
        {
            if (Time.unscaledTime - momentAt < 2 && momentAt <= Time.unscaledTime) return; momentAt = Time.unscaledTime; waits.Clear(); momentNow = Moments.Now(SummerIn(0), EveIn(0), SkyNow()); momentNext = Moments.Next(SummerIn, EveIn);
        }

        void AlbumStyles(float u)
        {
            if (albumName == null || albumName.fontSize != Mathf.RoundToInt(12 * u)) { albumName = new GUIStyle(label) { fontSize = Mathf.RoundToInt(12 * u), alignment = TextAnchor.UpperCenter, wordWrap = true, clipping = TextClipping.Clip }; albumMark = new GUIStyle(label) { fontSize = Mathf.RoundToInt(26 * u), alignment = TextAnchor.MiddleCenter }; }
        }
        void DrawAlbum(float u, float left, float right, float top, float bottom)
        {
            var book = View.Notebook; bool stay = true; int g = bookGroup; float wide = 650 * u, step = 56 * u;
            AlbumStyles(u);
            JournalStyles(u); book.Offer(false); Moment(); if (albumSoon == null || albumSoon.fontSize != Mathf.RoundToInt(12.5f * u)) { albumWaits = new GUIStyle(rowText) { fontSize = Mathf.RoundToInt(12.5f * u) }; albumWaits.normal.textColor = new Color(.13f, .25f, .26f, .62f); albumSoon = new GUIStyle(albumWaits); albumSoon.normal.textColor = new Color(.06f, .46f, .48f); }
            string title = g < 0 ? "Блокнот наблюдений: " + book.Count + " из " + book.List.Length : book.Groups[g] + ": " + book.SeenIn(g) + " из " + book.SizeOf(g);
            float high = g < 0 ? 54 * u + (book.Offers.Count > 0 ? 30 * u + book.Offers.Count * step : 0) + (StatueRow(book, out _, out _) ? step : 0) + book.Groups.Length * step + 60 * u : (ROOMY - 66) * u;
            if (!(SheetOf(title, wide, high, left, right, top, bottom, u, ref stay, null, ROOMY) is Rect view)) { CloseAlbum(); return; }
            if (albumBig >= 0) { BigPhoto(book, view, u); return; }
            if (g >= 0) { Section(book, g, view, u); return; }

            float w = Inner(view, high, u), y = 0; Draw(view, ref bookScroll, 0, high); bookScroll = GUI.BeginScrollView(view, bookScroll, new Rect(0, 0, w, high));
            Glyph(new Rect(3 * u, 6 * u, 30 * u, 30 * u), EveIn(0) >= Moments.DUSK ? "moon" : "sun"); GUI.Label(new Rect(44 * u, 0, w - 44 * u, 24 * u), momentNow, rowText); GUI.Label(new Rect(44 * u, 22 * u, w - 44 * u, 24 * u), momentNext, rowSub); y = 54 * u;
            if (book.Offers.Count > 0)
            {
                GUI.Label(new Rect(0, y, w, 26 * u), Notebook.GOING, rowText); y += 30 * u;
                foreach (int k in book.Offers) { bool hit = SheetRow(new Rect(0, y, w, 50 * u), null, k < 0 ? Notebook.OVER : book.List[k].n, "", -1, k < 0 ? "" : "Показать", true, false, u); if (k >= 0) Sign(book.List[k].g, y, 50 * u, false, u); y += step; if (!hit) continue; GUI.EndScrollView(); CloseAlbum(); journalOpen = false; GoSee(book, k); return; }
            }
            if (StatueRow(book, out int st, out bool waits))      // step U865: the statue that waits in the store, or the one that comes next
            {
                var s = Statues.LIST[st]; int all = book.List.Length; bool hit = SheetRow(new Rect(0, y, w, 50 * u), decorView != null ? decorView.Preview(s.Key) : null, waits ? "Готова статуя: " + s.Name : "Дальше: " + s.Name, waits ? "" : Statues.Left(st, book.Count, all), waits ? -1 : book.Count / (float)Statues.Asks(st, all), waits ? "Поставить" : "Статуи", true, false, u); y += step;
                if (hit) { GUI.EndScrollView(); CloseAlbum(); journalOpen = false; SetEarth(false); clearMode = false; if (!buildMode) SetBuild(true); buildTab = BuildTab.Paths; if (waits) ChooseDecor(s.Key); else { dScroll = Vector2.zero; decorShelf = Statues.SHELF; decorOpen = true; } return; }
            }
            for (int n = 0; n < book.Groups.Length; n++, y += step)
            {
                int seen = book.SeenIn(n), size = book.SizeOf(n); var cover = Cover(book, n);
                if (SheetRow(new Rect(0, y, w, 50 * u), cover, book.Groups[n], seen + " из " + size, seen / (float)size, "Открыть", true, false, u)) { bookGroup = n; groupScroll = Vector2.zero; albumKey = null; }
                if (cover == null) Sign(n, y, 50 * u, true, u);
            }
            GUI.Label(new Rect(0, y + 4 * u, w, 56 * u), Notebook.HELP, rowSub); GUI.EndScrollView();
        }

        bool StatueRow(Notebook book, out int k, out bool waits)
        {
            waits = false; k = -1; if (!View.Decor.Kinds.ContainsKey(Statues.LIST[0].Key)) return false; if (decorView == null) decorView = View.GetComponent<DecorView>() ?? UnityEngine.Object.FindFirstObjectByType<DecorView>();
            k = Statues.Waits(View.Decor); waits = k >= 0; if (!waits) k = Statues.Next(book.Count, book.List.Length); return k >= 0;
        }

        // step U845: the sign of a section where there is no photograph; paler for what has not been seen yet
        void Sign(int group, float y, float high, bool bright, float u) { if (Event.current.type == EventType.Repaint) Glyph(new Rect(13 * u, y + (high - 32 * u) / 2, 32 * u, 32 * u), Notebook.Sign(group), false, bright ? 1 : .42f); }

        void CloseAlbum() { bookOpen = false; bookGroup = albumBig = -1; if (AlbumView.Now != null) AlbumView.Now.Forget(); }

        // under the message of a new sighting: its photograph, three at most; a touch opens it in the notebook
        string albumMsg;
        void Prints(Rect plate, float u)
        {
            if (buildMode) return;      // step U1089: they lay over the cards of the houses
            var book = View.Notebook; var al = AlbumView.Now; if (al == null) return; float side = 108 * u, gap = 8 * u; int n = 0; foreach (int k in book.Told) if (n < 3 && al.Has(k)) n++; if (n == 0) return;
            float x = plate.center.x - (n * side + (n - 1) * gap) / 2; albumMark ??= new GUIStyle(label) { fontSize = Mathf.RoundToInt(26 * u), alignment = TextAnchor.MiddleCenter };
            foreach (int k in book.Told)
            {
                if (n == 0) return; if (!al.Has(k)) continue; n--; var r = new Rect(x, plate.yMax + 8 * u, side, side); x += side + gap; drawn.Add(r); Print(r, al.Photo(k), 5 * u);
                if (!GUI.Button(r, GUIContent.none, GUIStyle.none)) continue; OpenEntry(k); return;
            }
        }

        // the photograph taken last in a section, for its row
        Texture Cover(Notebook book, int g)
        {
            if (AlbumView.Now == null) return null; int best = -1;
            for (int k = 0; k < book.List.Length; k++) if (book.List[k].g == g && AlbumView.Now.Has(k) && (best < 0 || book.When[k] > book.When[best])) best = k;
            return best < 0 ? null : AlbumView.Now.Photo(best);
        }

        // white paper, the photograph on it, or a tick where the thing was noted without one
        void Print(Rect r, Texture photo, float edge, bool comes = false)      // comes: its file is still to be read, one a frame
        {
            var was = GUI.color; GUI.color = new Color(.10f, .16f, .16f, .20f * was.a); GUI.DrawTexture(new Rect(r.x + edge * .5f, r.y + edge * .7f, r.width, r.height), Texture2D.whiteTexture); GUI.color = new Color(1, 1, 1, was.a); GUI.DrawTexture(r, Texture2D.whiteTexture);
            var inner = new Rect(r.x + edge, r.y + edge, r.width - 2 * edge, r.height - 2 * edge); if (photo != null) GUI.DrawTexture(inner, photo); else { GUI.color = new Color(.80f, .84f, .78f, was.a); GUI.DrawTexture(inner, Texture2D.whiteTexture); }
            GUI.color = was; if (photo == null && !comes) GUI.Label(inner, "✓", albumMark);
        }

        // which of a section are seen, the latest first, and how high the hints of the others are
        void Sort(Notebook book, int g, float w, float u)
        {
            string key = g + "/" + book.Count + "/" + w; if (albumKey == key) return; float x = 60 * u;
            albumKey = key; albumSeen.Clear(); albumNot.Clear(); for (int k = 0; k < book.List.Length; k++) if (book.List[k].g == g) (book.When[k] >= 0 ? albumSeen : albumNot).Add(k);
            albumNot.Sort((a, b) => { bool p = WaitOf(book, a) == 0, q = WaitOf(book, b) == 0; return p != q ? q.CompareTo(p) : a.CompareTo(b); });      // step U911: first what can be met now
            albumSeen.Sort((a, b) => book.When[a] != book.When[b] ? book.When[b].CompareTo(book.When[a]) : a.CompareTo(b)); albumH = new float[albumNot.Count];
            for (int n = 0; n < albumH.Length; n++) { var s = book.List[albumNot[n]]; albumH[n] = Mathf.Max(50 * u, rowText.CalcHeight(new GUIContent(s.n), w - x - 14 * u) + rowSub.CalcHeight(new GUIContent(s.h), w - x - 14 * u) + 12 * u + (WaitOf(book, albumNot[n]) >= 0 ? 19 * u : 0)); }
        }

        void Section(Notebook book, int g, Rect view, float u)
        {
            float w = view.width - 20 * u, gap = 10 * u, side = (w - gap * (ACROSS - 1)) / ACROSS, cell = side + 40 * u, x = 60 * u; Sort(book, g, w, u);
            float first = 44 * u, grid = first + (albumSeen.Count + ACROSS - 1) / ACROSS * cell, total = grid + (albumNot.Count > 0 ? 34 * u : 0); foreach (float h in albumH) total += h + 6 * u;
            Draw(view, ref groupScroll, 0, total); groupScroll = GUI.BeginScrollView(view, groupScroll, new Rect(0, 0, w, total)); float from = groupScroll.y, to = from + view.height;
            if (GUI.Button(new Rect(0, 0, 150 * u, 36 * u), "Все разделы", btn)) { bookGroup = -1; GUI.EndScrollView(); return; }
            for (int n = 0; n < albumSeen.Count; n++)
            {
                var r = new Rect(n % ACROSS * (side + gap), first + n / ACROSS * cell, side, side); if (r.yMax + 40 * u < from || r.y > to) continue; int k = albumSeen[n];
                Print(r, AlbumView.Now != null ? AlbumView.Now.Photo(k) : null, 5 * u, AlbumView.Now != null && AlbumView.Now.Has(k)); string longest = ""; foreach (string word in book.List[k].n.Split(' ')) if (word.Length > longest.Length) longest = word; int letters = Lettering.Fit(albumName, longest, side + 8 * u, .7f); GUI.Label(new Rect(r.x - 5 * u, r.yMax + 3 * u, side + 10 * u, Lettering.High(albumName, 32 * u)), book.List[k].n, albumName); albumName.fontSize = letters;      // step U1291: a word as long as «Лягушка-путешественница»
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) albumBig = k;
            }
            float y = grid; if (albumNot.Count > 0) { GUI.Label(new Rect(0, y + 2 * u, w, 26 * u), "Ещё не замечено: " + albumNot.Count, rowText); y += 34 * u; }
            for (int n = 0; n < albumNot.Count; n++)
            {
                float h = albumH[n]; if (y + h >= from && y <= to)
                {
                    var s = book.List[albumNot[n]]; float th = rowText.CalcHeight(new GUIContent(s.n), w - x - 14 * u); GUI.Box(new Rect(0, y, w, h), GUIContent.none, hintStyle); Sign(s.g, y, h, false, u);
                    GUI.Label(new Rect(x, y + 5 * u, w - x - 14 * u, th), s.n, rowText); double soon = WaitOf(book, albumNot[n]); GUI.Label(new Rect(x, y + 6 * u + th, w - x - 14 * u, h - th - 8 * u - (soon >= 0 ? 19 * u : 0)), s.h, rowSub); if (soon >= 0) GUI.Label(new Rect(x, y + h - 24 * u, w - x - 14 * u, 22 * u), Moments.Chip(soon), soon == 0 ? albumSoon : albumWaits);
                }
                y += h + 6 * u;
            }
            GUI.EndScrollView();
        }

        // one photograph large, with what is written about it; the arrows go on to the next one
        void BigPhoto(Notebook book, Rect view, float u)
        {
            Sort(book, book.List[albumBig].g, view.width - 20 * u, u); var s = book.List[albumBig]; float side = Mathf.Min(view.height - 6 * u, view.width * .58f); var photo = AlbumView.Now != null ? AlbumView.Now.Photo(albumBig) : null; Print(new Rect(view.x, view.y, side, side), photo, 9 * u, AlbumView.Now != null && AlbumView.Now.Has(albumBig));
            float x = view.x + side + 18 * u, w = view.xMax - x, h = labelBold.CalcHeight(new GUIContent(s.n), w), y = view.y + 4 * u; GUI.Label(new Rect(x, y, w, h), s.n, labelBold); y += h + 6 * u;
            bool has = AlbumView.Now != null && AlbumView.Now.Has(albumBig); string text = "Замечено через " + Notebook.Stamp(book.When[albumBig]) + " игры.\n" + s.h + "." + (!has ? "\nСнимка пока нет: он появится при следующей встрече." : book.Bare[albumBig] ? "\nНовый снимок появится при следующей встрече." : ""); GUI.Label(new Rect(x, y, w, rowSub.CalcHeight(new GUIContent(text), w)), text, rowSub);
            int at = albumSeen.IndexOf(albumBig); float bw = (w - 8 * u) / 2, by = view.y + side - 84 * u; bool was = GUI.enabled;
            GUI.enabled = was && at > 0; if (GUI.Button(new Rect(x, by, bw, 38 * u), "Назад", btn)) albumBig = albumSeen[at - 1]; GUI.enabled = was && at >= 0 && at < albumSeen.Count - 1; if (GUI.Button(new Rect(x + bw + 8 * u, by, bw, 38 * u), "Дальше", btn)) albumBig = albumSeen[at + 1]; GUI.enabled = was;
            if (GUI.Button(new Rect(x, by + 44 * u, has ? bw : w, 38 * u), "К снимкам", btn)) { albumBig = -1; return; }
            if (!has) return; GUI.enabled = was && !book.Bare[albumBig]; if (GUI.Button(new Rect(x + bw + 8 * u, by + 44 * u, bw, 38 * u), "Переснять", btn)) book.Bare[albumBig] = true; GUI.enabled = was;
        }
    }
}
