// Step U1230: a look through the explorers' telescope (Core/Longview), begun with «В трубу» in their camp or with a second touch on it. Round brass, and in it the shore of another land, near enough to see who lives there: what
// comes into the middle is named, goes into the notebook of sightings and is kept in the middle until the finger moves the tube again. On the right the dwellers of that land; a touch looks for one of them.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // the pictures of the ring and of the chart behind it: painted beside the game (Hands) when the camp is visited, given back afterwards
    static class Tubering
    {
        static readonly Hands.Job[] jobs = new Hands.Job[2]; static readonly byte[][] drawn = new byte[2][]; static readonly Texture2D[] made = new Texture2D[2]; static int round; static readonly int[] WIDE = { Longview.RING, Longview.CHARTW };
        public static void Begin(LandView view)
        {
            if (jobs[0] != null) return; int mine = ++round; var open = new bool[Voyage.LANDS.Length]; for (int k = 1; k < open.Length; k++) open[k] = view.Lands.LandOpen(k); var land = view.Land; jobs[0] = Hands.Begin("the ring of the spyglass", () => { var px = Longview.Ring(); if (mine == round) drawn[0] = px; }); jobs[1] = Hands.Begin("the sea chart", () => { var px = Longview.Chart(land, k => open[k]); if (mine == round) drawn[1] = px; });
        }
        public static Texture2D Of(int k)
        {
            if (made[k] != null) return made[k]; if (jobs[k] == null || !Hands.Need(jobs[k]) || drawn[k] == null) return null; var from = drawn[k]; var px = new Color32[from.Length / 4]; for (int i = 0; i < px.Length; i++) px[i] = new Color32(from[i * 4], from[i * 4 + 1], from[i * 4 + 2], from[i * 4 + 3]);
            var t = new Texture2D(WIDE[k], px.Length / WIDE[k], TextureFormat.RGBA32, true) { name = "Spyglass " + k, hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; t.SetPixels32(px); t.Apply(true, true); drawn[k] = null; made[k] = t; return t;
        }
        public static void Clear() { round++; for (int k = 0; k < 2; k++) { jobs[k] = null; drawn[k] = null; if (made[k] != null) Object.Destroy(made[k], .5f); made[k] = null; } }
    }

    public sealed partial class EarthTool
    {
        const string AFARLAND = "TerraMir.Afar", AFAR_HOW = "Ведите трубу пальцем. Картинки справа подскажут, кого здесь искать", AFAR_NONE = "Сейчас не видно. ", AFAR_POOR = "Отсюда видно плохо. ";
        Longview afar; Vector2 afarBy; float afarR = 1, afarAsk, afarStill; bool afarHeld; GUIStyle afarName; int afarWants = -1, afarGone = -1, afarFirst; float afarTold; readonly float[] afarGlass = new float[8];      // Ask: seconds until it is asked again what stands in the middle; Still: since the finger has been lifted; Wants: the dweller that was touched; Gone: the one that is not there, of whom it is told for a while where to look; First: a land has just come into view, and the tube goes to one of its dwellers (2) or, when none is there, to any animal (1)

        void OpenAfar()
        {
            if (yard == null) return; Played(Amusements.Do.Tube); var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); afar = new Longview(View.Land, o[0] + Wayboard.EYE[0], o[2] + Wayboard.EYE[2], View.Lands.LandOpen, View.Voyage.NextLand()) { Open = View.Open }; int k = PlayerPrefs.GetInt(AFARLAND, 0); if (!afar.Shores.Contains(k) || !View.Lands.LandOpen(k)) { k = 0; foreach (int q in afar.Shores) if (View.Lands.LandOpen(q) && (k == 0 || q < k)) k = q; if (k == 0) k = afar.Shores[0]; }
            afar.Begin(k); afarBy = Vector2.zero; afarAsk = .35f; afarFirst = 2; afarStill = 0; afarWants = afarGone = -1; toastUntil = 0; Tubering.Begin(View); Rig.Scope = d => afarBy += d; if (View.Touch != null) { View.Touch.Close(); View.Touch.Answer = AfarFound; } SoundView.Now?.Sounds.Tap(); AfarStep();
        }
        void CloseAfar() { if (afar == null) return; afar = null; Rig.Scope = null; Rig.Glass = null; NotebookView.Afar = false; if (View.Touch != null) { View.Touch.Close(); View.Touch.Answer = Touched; } }

        // once a frame
        void AfarStep()
        {
            if (afar == null) return; float dt = Mathf.Min(Time.unscaledDeltaTime, .1f); var t = View.Touch; afarHeld = Rig.Pressed; if (afarHeld) afarStill = 0; else afarStill += dt; if (afarBy.sqrMagnitude > .5f) { afar.Drag(afarBy.x / afarR, afarBy.y / afarR); afarBy = Vector2.zero; afarStill = 0; afarFirst = 0; afarGone = -1; if (t != null && t.K >= 0 && Off(t) > 1.8) t.Close(); }
            if ((afarTold -= dt) <= 0) afarGone = -1; bool was = afar.Turning; afar.Update(dt); if (was && !afar.Turning) { afarAsk = .35f; afarStill = 1; afarFirst = 2; PlayerPrefs.SetInt(AFARLAND, afar.K); }
            if (afar.Clouded) { if (t != null && t.K >= 0) t.Close(); afarFirst = 0; }      // step U1236: who lives under the clouds is not told yet, and the lens stays above them
            else if (t != null && !afar.Turning)
            {
                if (t.K >= 0 && t.Lost) { t.Close(); afar.Free(); } if (t.K >= 0 && t.Gone == 0 && !afarHeld && (afarStill > .5f || afar.Waits)) afar.Keep(t.X, t.Y, t.Z, t.Size); if ((afarAsk -= dt) <= 0 && afarWants < 0 && afarGone < 0 && !afarHeld && afarStill > .35f && t.K < 0) { afarAsk = afar.Waits ? .25f : .7f; if (afarFirst == 2 && View.Lands.LandOpen(afar.K)) { var all = Newfound.DWELLERS[afar.K]; t.Another(k => System.Array.IndexOf(all, View.Notebook.List[k].k) >= 0); } else t.Another(k => Company.Stays(View.Notebook.List[k].k)); }
            }
            afarGlass[0] = (float)afar.X; afarGlass[1] = (float)afar.Y; afarGlass[2] = (float)afar.Z; afarGlass[3] = (float)Longview.FAR; afarGlass[4] = (float)afar.Pitch; afarGlass[5] = (float)afar.Yaw; afarGlass[6] = (float)afar.Angle; afarGlass[7] = (float)afar.Fore; Rig.Glass = afarGlass; NotebookView.Afar = true;
        }
        double Off(SightTouch t) => TerraMath.JsHypot(t.X - afar.X, t.Z - afar.Z);
        void AfarFound(bool found)
        {
            var t = View.Touch; if (afar == null || t == null) return; bool asked = afarWants >= 0, first = afarFirst > 0; if (afar.Clouded) { t.Close(); afarWants = -1; return; } if (!asked && first) { if (!afar.Waits || afarFirst == 1) afarFirst--; } else afarFirst = 0; if (found && !afar.Within(t.X, t.Z)) { t.Close(); found = false; } if (found && !asked && !first && Off(t) > afar.Reach * .42) { t.Close(); return; } if (found) { afarFirst = 0; afarGone = -1; } if (!found) { if (asked) { afarGone = afarWants; afarTold = 9; SoundView.Now?.Sounds.Tap(); } afarWants = -1; return; }
            afarWants = -1; bool fresh = View.Notebook.When[t.K] < 0; View.Notebook.Mark(t.K, false); if (fresh) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Tap(); afarStill = 1;
        }
        void AfarTurn(int k) { if (!afar.Turn(k)) return; View.Touch?.Close(); afarWants = afarGone = -1; toastUntil = 0; SoundView.Now?.Sounds.Tap(); }

        // all round the glass the chart; the corners of its square belong to the ring's picture, which is clear there: strips of the chart as fine as the circle needs lie under them
        void AfarBack(Rect glass, float W, float H)
        {
            var chart = Tubering.Of(1); float high = Mathf.Max(H, W * Longview.CHARTH / Longview.CHARTW), wide = high * Longview.CHARTW / Longview.CHARTH, x0 = (W - wide) / 2, y0 = (H - high) / 2; var tex = chart != null ? chart : Texture2D.whiteTexture; GUI.color = chart != null ? Color.white : new Color((float)Longview.LEATHER[0], (float)Longview.LEATHER[1], (float)Longview.LEATHER[2]);
            void Lay(float x, float y, float w, float h) { if (w > 0 && h > 0) GUI.DrawTextureWithTexCoords(new Rect(x, y, w, h), tex, new Rect((x - x0) / wide, 1 - (y + h - y0) / high, w / wide, h / high)); }
            Lay(0, 0, glass.x, H); Lay(glass.xMax, 0, W - glass.xMax, H); Lay(glass.x, 0, glass.width, glass.y); Lay(glass.x, glass.yMax, glass.width, H - glass.yMax); const int N = 40; float half = glass.width / 2, r = half * .955f;
            for (int k = -1; k <= N; k++) { float a = k < 0 ? half : Mathf.Cos(Mathf.PI * k / N) * r, b = k >= N ? -half : Mathf.Cos(Mathf.PI * (k + 1) / N) * r, far = Mathf.Min(r, Mathf.Max(Mathf.Abs(a), Mathf.Abs(b))), w = half - Mathf.Sqrt(Mathf.Max(0, r * r - far * far)); float from = Mathf.Round(glass.y + half - a), y1 = Mathf.Round(glass.y + half - b); Lay(glass.x, from, Mathf.Ceil(w), y1 - from); Lay(glass.xMax - Mathf.Ceil(w), from, Mathf.Ceil(w), y1 - from); }
        }

        void DrawAfar(float u, float left, float right, float top, float bottom)
        {
            bool paints = Event.current.type == EventType.Repaint; float W = Screen.width, H = Screen.height, side = Mathf.Round(Mathf.Min(H * .985f, W * .62f)), half = side / 2; afarR = half * (float)Longview.SEEN; var glass = new Rect(Mathf.Round(W / 2 - half), Mathf.Round(H / 2 - half), side, side); var was = GUI.color; bool open = View.Lands.LandOpen(afar.K); var book = View.Notebook; var t = View.Touch;
            if (paints)
            {
                AfarBack(glass, W, H);
                if (afar.Dark > .004) { GUI.color = new Color(.030f, .022f, .018f, (float)afar.Dark); GUI.DrawTexture(glass, Texture2D.whiteTexture); } GUI.color = Color.white; var ring = Tubering.Of(0); if (ring != null) GUI.DrawTexture(glass, ring); GUI.color = was;
            }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "prev", "Назад")) { CloseAfar(); return; }

            // what stands in the middle, or which land it is
            CardStyles(u); int seen = open && t != null ? t.K : -1; if (seen < 0 && open && afarGone >= 0) seen = afarGone; string name = seen >= 0 ? book.List[seen].n : open ? Voyage.LANDS[afar.K].Name : "За облаками", says = seen >= 0 ? (seen == afarGone ? AFAR_NONE : afar.Kept && afar.Behind ? AFAR_POOR : "") + SightTouch.Brief(book.List[seen].h) : open ? AFAR_HOW : View.Voyage.Exploring && View.Voyage.Goal == afar.K ? "Корабль уже в пути. " + View.Voyage.TripLine() : "Эту землю ещё не открыли: из-под облаков виден только берег";
            float pad = 9 * u, wide = Mathf.Min(232 * u, glass.x - 10 * u - left), tw = wide - 2 * pad - 6 * u; afarName ??= new GUIStyle(titleStyle) { wordWrap = true }; afarName.fontSize = titleStyle.fontSize; afarName.normal.textColor = titleStyle.normal.textColor; float th = afarName.CalcHeight(new GUIContent(name), tw), lh = bcardLine.CalcHeight(new GUIContent(says), tw), h = th + lh + 2 * pad + 2 * u; var bar = new Rect(left, bottom - h, wide, h); drawn.Add(bar); IslandUI.Lay(bar, box); labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(bar.x + pad + 3 * u, bar.y + pad, tw, th), name, afarName); GUI.Label(new Rect(bar.x + pad + 3 * u, bar.y + pad + th + 2 * u, tw, lh), says, bcardLine);

            // who lives there, and the way to the next land
            float s = 44 * u, w = Mathf.Min(178 * u, right - glass.xMax - 6 * u); if (Key(new Rect(right - w, bottom - s, w, s), "next", "Другой остров")) { AfarTurn(afar.After()); return; } if (Key(new Rect(right - s, bottom - 2 * s - 8 * u, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            if (!open && View.Voyage.Goal == afar.K && AboardFrom() != null && View.Voyage.St != "none" && Key(new Rect(right - w, bottom - 3 * s - 16 * u, w, s), "boat", "К кораблю")) { GoAboard(); return; }      // step U1237
            if (open && Key(new Rect(right - 2 * s - 8 * u, bottom - 2 * s - 8 * u, s, s), "pin", "", false, true, false, "Показать на карте")) { float x = (float)afar.X, z = (float)afar.Z; EndYard(); selB = null; Rig.FlyTo(x, z, 16); return; }
            if (!open || book == null) return; AlbumStyles(u); var all = Newfound.DWELLERS[afar.K]; float cell = Mathf.Min(66 * u, (bottom - top - 2 * s - 58 * u) / 3), face = cell - 9 * u, x0 = right - 2 * cell - 6 * u, y0 = top + 32 * u; var sheet = new Rect(x0 - 6 * u, top, 2 * cell + 12 * u, 3 * cell + 38 * u); drawn.Add(sheet); IslandUI.Lay(sheet, box); int met = 0; foreach (string key in all) { int k = book.Index(key); if (k >= 0 && book.When[k] >= 0) met++; }
            scopeCount ??= new GUIStyle(labelBold) { alignment = TextAnchor.MiddleCenter }; scopeCount.fontSize = labelBold.fontSize; scopeCount.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(sheet.x, sheet.y + 6 * u, sheet.width, 24 * u), "Встречено " + met + " из " + all.Length, scopeCount);
            for (int q = 0; q < all.Length; q++)
            {
                int k = book.Index(all[q]); if (k < 0) continue; var r = new Rect(x0 + q % 2 * cell + 4.5f * u, y0 + q / 2 * cell + 2 * u, face, face); bool has = AlbumView.Now != null && AlbumView.Now.Has(k), known = book.When[k] >= 0; Print(r, has ? AlbumView.Now.Photo(k) : null, 3 * u, has || !known); if (!known && paints) Glyph(new Rect(r.x + face * .28f, r.y + face * .28f, face * .44f, face * .44f), "paw", false, .5f); if (k == seen) Outlined(r, 2 * u);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && t != null && !afar.Turning) { if (k == seen && k != afarGone) { afarStill = 1; return; } afarGone = -1; afarWants = k; t.Close(); t.Another(n => n == k); SoundView.Now?.Sounds.Tap(); }
            }
        }
    }
}
