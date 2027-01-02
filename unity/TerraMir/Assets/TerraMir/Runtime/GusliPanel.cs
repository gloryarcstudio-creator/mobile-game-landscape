// Step U1244: «Сыграть на гуслях» (Core/Guslitune, Core/Songlawn): the table harp lies in the lower part of the screen, above it the neighbours dance on the lawn. Amber beads slide down the strings: the one that has come to the bridge is the
// next note. Any string may be touched, also several at once, or the finger goes over all of them. A page lists the tunes; «Свободная игра» has five tones in the octave. Nothing is paid for it.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Harpview : Yardview
    {
        readonly LandView view;
        public Harpview(LandView view) { this.view = view; Times = "TerraMir.Harps"; Hint = "Трогайте струну, к которой спустилась янтарная бусина"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .1 }; }
        public override double[] Seen(int k) => new double[] { 0, .3, 0 };
        public override float Wide(int k, bool upright) => 1;
        public override string Says(int k)
        {
            var s = view.Songlawn; var p = s.Play; if (p == null) return ""; if (p.Told != null) return p.Ended ? "Соседи хлопают вашей мелодии" : s.Dancing > 1 ? "Соседи запомнили вашу мелодию" : "Ваша мелодия"; if (p.Free) return p.Plucks == 0 ? "Любые струны звучат вместе" : s.Dancing > 1 ? "Под вашу музыку уже пляшут" : p.Goes ? "Ведите пальцем по струнам" : "Соседи ждут музыку"; if (p.Ended) return p.Clean ? "Без единой ошибки! Вам хлопают" : "Вам хлопают и просят ещё";
            return p.At == 0 ? p.Tune.Mood : !p.Goes ? "Не спешите: мелодия вас подождёт" : s.Dancing > 1 ? p.Tune.Dance == Guslitune.Kind.Ring ? "Соседи водят хоровод" : p.Tune.Dance == Guslitune.Kind.Waltz ? "Соседи кружатся в вальсе" : "Соседи пляшут" : "Соседи слушают";
        }
        public override string Name(int k) => view.Songlawn.Play?.Tune?.Name ?? view.Songlawn.Play?.Told?.Name ?? "Свободная игра";
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in view.Songlawn.Actors) yield return a.F; }
        public override void Watched(bool on) { }
    }

    public sealed partial class EarthTool
    {
        public const string TUNES = "TerraMir.Tunes"; const int BOARDW = 1536, PEGS = 64, BEADS = 64, GLOWS = 64; const float SPAN = 2.3f, PLUCKAT = .083f; readonly float[] harpGlass = new float[8]; readonly double[] harpGoal = new double[8]; float harpFrom, harpFlow, harpEnds; bool harpList, harpFresh, harpMouse; int harpTune = -1, harpFrame = -1; Rect harpAt;
        Texture2D harpBoard, harpPeg, harpBead, harpWire, harpGlow; Task<byte[]> harpWork; readonly Dictionary<int, float> harpFingers = new Dictionary<int, float>(); struct Fleck { public float X, Y, T, Turn; public Color C; } readonly List<Fleck> harpFlecks = new List<Fleck>();

        // step U1245: what is played without a tune can be kept (Core/Owntune)
        public const string OWNTUNES = "TerraMir.Owntunes"; const int OWN = 100; const float SURE = 3; Owntune harpRec; float harpRecAt, harpBegan, harpSure = -99;
        Gusliplay Harpplay(int tune) => tune >= OWN ? new Gusliplay(View.Owns.All[tune - OWN]) : new Gusliplay(tune < 0 ? null : Guslitune.ALL[tune]);
        void KeepOwns() { PlayerPrefs.SetString(OWNTUNES, View.Owns.Saved); PlayerPrefs.Save(); }
        // what has been played is kept, and the neighbours play it at once. leaves: the player goes away in the middle of it
        void Recorded(bool leaves)
        {
            var t = harpRec; harpRec = null; if (t == null) return; if (!View.Owns.Keep(t)) { if (!leaves) Toast("Слишком коротко для мелодии: тронете хотя бы шесть струн", false, 3); return; } KeepOwns(); SoundView.Now?.Sounds.Done(); if (leaves) Toast("Мелодия «" + t.Name + "» сохранена", false, 3); else Retune(OWN + View.Owns.All.Count - 1);
        }
        static Texture2D Sprite(byte[] from, int w, int h, string name) { var t = new Texture2D(w, h, TextureFormat.RGBA32, h > 1) { name = name, wrapMode = TextureWrapMode.Clamp, filterMode = h > 1 ? FilterMode.Trilinear : FilterMode.Bilinear }; var px = new Color32[w * h]; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { int o = ((h - 1 - j) * w + i) * 4; px[j * w + i] = new Color32(from[o], from[o + 1], from[o + 2], from[o + 3]); } t.SetPixels32(px); t.Apply(h > 1, true); return t; }
        static int Boardhigh => Mathf.RoundToInt(BOARDW * (float)Guslipaint.HIGH);
        // what fits the hour comes first among those nobody has played yet
        bool Suits(int k) { var s = Guslitune.ALL[k].Song; return s.For == SongFor.Day || s.For == SongFor.Feast || s.For == SongFor.Evening && EveningView.Eve > .45; }

        void PlayHarp(int tune = -2)
        {
            var s = View.Songlawn; HushStroll(); if (s == null) return; if (!KiteDry) { Toast("В дождь на лужайке не сыграть. Дождитесь ясного неба", false, 3); return; } if (tune == -2) tune = View.Tunes.Next(Suits); if (!s.Begin(Harpplay(tune))) { Toast("Рядом с посёлком нет открытой лужайки", false, 3); return; }
            Played(Amusements.Do.Harp); walker = null; walkerKid = null; beast = null; Draws.Mate = null; View.Picked = null; View.PickedKid = null; var y = new Harpview(View); yard = y; yardNext = 0; campLand = 0; harpList = false; View.Lantern?.With(null, null, null); Tuned(tune); harpFrom = Time.unscaledTime; harpFresh = true;
            if (harpBoard == null && harpWork == null) harpWork = Distant.Beside ? Task.Run(() => Guslipaint.Board(BOARDW, Boardhigh)) : Task.FromResult(Guslipaint.Board(BOARDW, Boardhigh)); if (SoundView.Now != null) SoundView.Now.Solo = true;
            yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(HarpAlong, View.Open, yardSeat); Rig.Scope = _ => { }; Rig.Sudden(); int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 3) { PlayerPrefs.SetInt(y.Times, n + 1); Toast(SoundView.Now != null && !SoundView.Now.On ? "Звук выключен. Включите его в меню, чтобы слышать гусли" : tune == -1 ? "Любые струны звучат вместе: трогайте их или ведите пальцем" : y.Hint, false, 5); }
        }
        // another tune, or the same one once more
        void Tuned(int tune) { harpTune = tune; var p = View.Songlawn.Play; p.Send = q => SoundView.Now?.Ring(q); harpFlow = 0; harpEnds = 0; yardNext = 0; harpFlecks.Clear(); harpFingers.Clear(); harpMouse = false; }
        void Retune(int tune) { harpRec = null; harpSure = -99; View.Songlawn.Change(Harpplay(tune)); Tuned(tune); harpList = false; SoundView.Now?.Sounds.Tap(); }
        void HarpAlong(double[] at)
        {
            var s = View.Songlawn; if (s == null || !s.On) return; float dt = Mathf.Min(Time.deltaTime, .1f); s.Eye(harpGoal); double by = harpFresh ? 1 : 1 - System.Math.Exp(-5 * dt); harpFresh = false; for (int q = 0; q < 8; q++) harpGlass[q] += (float)((harpGoal[q] - harpGlass[q]) * by); Rig.Glass = harpGlass; Rig.Lensing = .9f;
            yardSeat.Set(s.X + TerraMath.Wdx(s.X, s.Z), s.Gy + Songlawn.EYE, s.Z + TerraMath.Wdz(s.X, s.Z), .4, s.Gy - .5, s.Face, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0; var p = s.Play; p.Update(dt);
            if (p.Tune != null) { double to = p.Ended ? p.Tune.Beats + 2 : p.Tune.Steps[p.At].At; harpFlow += (float)(to - harpFlow) * (1 - Mathf.Exp(-13 * dt)); } for (int k = harpFlecks.Count - 1; k >= 0; k--) { var f = harpFlecks[k]; f.T += dt; harpFlecks[k] = f; if (f.T > 1.5f) harpFlecks.RemoveAt(k); }
            if (p.Ended && harpEnds == 0) { harpEnds = Time.unscaledTime; yardNext = 0; if (p.Tune == null) return; bool news = View.Tunes.Note(harpTune, p.Clean); PlayerPrefs.SetString(TUNES, View.Tunes.Saved); PlayerPrefs.Save(); if (news) SoundView.Now?.Sounds.Done(); }
        }
        void LeaveHarp() { if (!(yard is Harpview)) return; Recorded(true); View.Songlawn.End(); if (SoundView.Now != null) SoundView.Now.Solo = false; Rig.Glass = null; Rig.Lensing = 0; Rig.Scope = null; harpList = false; harpFlecks.Clear(); harpFingers.Clear(); harpMouse = false; if (harpBoard != null) { Destroy(harpBoard); harpBoard = null; } }

        void DrawHarp(float u, float left, float right, float top, float bottom)
        {
            var s = View.Songlawn; bool lays = Event.current.type == EventType.Layout, paints = Event.current.type == EventType.Repaint; if (s == null || !s.On) { if (lays) EndYard(); return; } if (!KiteDry) { if (lays) { EndYard(); Toast("Пошёл дождь: соседи разошлись по домам", false, 4); } return; }
            var p = s.Play; float wide = Mathf.Min(right - left, Mathf.Min(880 * u, Screen.height * .47f / (float)Guslipaint.HIGH)), high = wide * (float)Guslipaint.HIGH; harpAt = new Rect(Mathf.Round((left + right - wide) * .5f), Screen.height - high, wide, high); drawn.Add(harpAt); if (paints) DrawStrings(p, u); CardStyles(u);
            float now = Time.unscaledTime - harpFrom; if (now < UNVEILS && paints) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; } float gap = 8 * u, tall = 38 * u; if (Key(new Rect(left, top, 128 * u, tall), "home", "Закончить")) { EndYard(); return; }
            float kw = 130 * u; if (Key(new Rect(right - kw, top, kw, tall), "music", "Мелодии", harpList)) { harpList = !harpList; SoundView.Now?.Sounds.Tap(); return; } if (Key(new Rect(right - kw - gap - tall, top, tall, tall), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            if (lays && Time.unscaledTime >= yardNext) { yardNext = Time.unscaledTime + .5f; yardSays = yard.Says(0); } float cw = 236 * u, ch = p.Free ? 48 * u : 58 * u; var bar = new Rect(right - cw, top + tall + gap, cw, ch);      // under the keys at the right, where nobody sits higher than the others: the messages of the game come in the middle
            if (!harpList) Titled(p, u, bar);
            if (harpList) { DrawTunes(u, left, right, top + tall + gap); if (!harpList) return; }
            else if (p.Tune == null) { if (Ownkeys(p, u, (left + right) * .5f, top + tall + 2 * gap)) return; }
            else if (p.Ended && p.Over > 1.6)
            {
                int next = View.Tunes.Next(Suits); if (next == harpTune) next = (next + 1) % Guslitune.ALL.Length; float w = 146 * u, y = top + tall + 2 * gap, x = (left + right - 2 * w - gap) * .5f; if (Key(new Rect(x, y, w, 44 * u), "again", "Ещё раз")) { Retune(harpTune); return; } if (Key(new Rect(x + w + gap, y, w, 44 * u), "next", "Следующая")) { Retune(next); return; }
            }
            Fingers(p, u, lays);
        }

        // step U1245: under the messages: keep what is played now; a tune of one's own once more, by another name, or away with it. True: something was pressed
        bool Ownkeys(Gusliplay p, float u, float mid, float y)
        {
            float w = 146 * u, h = 44 * u, gap = 8 * u; if (p.Free)
            {
                bool on = harpRec != null; if (Event.current.type == EventType.Layout && on && harpRec.Full) { Recorded(false); return true; } if (!Key(new Rect(mid - w * .5f, y, w, h), on ? "stop" : "rec", on ? "Готово" : "Записать", on)) return false;
                if (on) Recorded(false); else if (View.Owns.Full) Toast("Уже записано " + Ownbook.MOST + " мелодии. Чтобы записать новую, удалите одну из них", false, 4); else { harpRec = new Owntune(); harpBegan = harpRecAt = Time.unscaledTime; SoundView.Now?.Sounds.Tap(); yardNext = 0; } return true;
            }
            bool again = p.Ended && p.Over > 1.6, sure = Time.unscaledTime - harpSure < SURE; int n = again ? 3 : 2, k = 0; float x = mid - (n * w + (n - 1) * gap) * .5f; Rect Next() => new Rect(x + k++ * (w + gap), y, w, h); int own = View.Owns.All.IndexOf(p.Told);
            if (again && Key(Next(), "again", "Ещё раз")) { Retune(harpTune); return true; } if (Key(Next(), "dice", "Другое имя")) { View.Owns.Rename(p.Told); KeepOwns(); SoundView.Now?.Sounds.Tap(); return true; }
            if (!Key(Next(), "bin", sure ? "Точно?" : "Удалить", sure)) return false; if (!sure) { harpSure = Time.unscaledTime; SoundView.Now?.Sounds.Tap(); return true; } if (own >= 0) { View.Owns.Drop(p.Told); KeepOwns(); Toast("Мелодия удалена", false, 2.5f); } Retune(-1); return true;
        }

        // what is played, what the neighbours do and how far it has come
        void Titled(Gusliplay p, float u, Rect bar)
        {
            float cw = bar.width; drawn.Add(bar); IslandUI.Lay(bar, box); if (harpRec != null) yardSays = harpRec.Notes.Count == 0 ? "Играйте: мелодия запоминается" : "Записываю · " + Mathf.FloorToInt(Time.unscaledTime - harpBegan) + " с";
            var middle = titleStyle.alignment; titleStyle.alignment = TextAnchor.UpperCenter; labelBold.normal.textColor = IslandUI.Ink; string name = yard.Name(0); int size = Lettering.Fit(titleStyle, name, cw - 20 * u); GUI.Label(new Rect(bar.x + 8 * u, bar.y + 4 * u, cw - 16 * u, Lettering.High(titleStyle, 22 * u)), name, titleStyle); titleStyle.fontSize = size; titleStyle.alignment = middle;
            var line = bcardLine.alignment; bcardLine.alignment = TextAnchor.UpperCenter; size = Lettering.Fit(bcardLine, yardSays, cw - 20 * u); GUI.Label(new Rect(bar.x + 8 * u, bar.y + 25 * u, cw - 16 * u, Lettering.High(bcardLine, 20 * u)), yardSays, bcardLine); bcardLine.fontSize = size; bcardLine.alignment = line; if (!p.Free) { JournalStyles(u); Bar(new Rect(bar.x + 14 * u, bar.yMax - 11 * u, cw - 28 * u, 6 * u), (float)p.Part); }
        }

        // ---- the harp
        void DrawStrings(Gusliplay p, float u)
        {
            if (harpWork != null && harpWork.IsCompleted) { if (harpWork.Status == TaskStatus.RanToCompletion) harpBoard = Sprite(harpWork.Result, BOARDW, Boardhigh, "Harp"); else Debug.LogError("TerraMir: the harp was not painted: " + harpWork.Exception?.InnerException?.Message); harpWork = null; }
            if (harpPeg == null) { harpPeg = Sprite(Guslipaint.Peg(PEGS), PEGS, PEGS, "Harp peg"); harpBead = Sprite(Guslipaint.Bead(BEADS), BEADS, BEADS, "Harp bead"); harpWire = Sprite(Guslipaint.Wire(16), 16, 1, "Harp wire"); harpGlow = Sprite(Guslipaint.Glow(GLOWS), GLOWS, GLOWS, "Harp glow"); }
            var was = GUI.color; float dusk = (float)EveningView.Eve; var day = Color.Lerp(Color.white, new Color(.80f, .74f, .78f), dusk); GUI.color = new Color(0, 0, 0, .34f); GUI.DrawTexture(new Rect(harpAt.x - 10 * u, harpAt.y - 4 * u, harpAt.width + 20 * u, harpAt.height * .6f), harpGlow); GUI.color = day; if (harpBoard != null) GUI.DrawTexture(harpAt, harpBoard);
            int n = p.Strings.Length, next = p.Next; float time = Time.unscaledTime, foot = harpAt.yMax - harpAt.width * (float)Guslipaint.BAR, pluck = harpAt.yMax - harpAt.width * PLUCKAT;
            for (int k = 0; k < n; k++)
            {
                float x = StringAt(k, n, out float head), part = k / (float)(n - 1), thick = Mathf.Lerp(3.6f, 2.2f, part) * u, ring = (float)p.Rings[k], swing = ring * Mathf.Lerp(4.6f, 2.6f, part) * u; var metal = Color.Lerp(new Color(1, .76f, .46f), new Color(.95f, .96f, 1), Mathf.Clamp01(part * 1.6f)) * day; metal.a = 1;
                if (k == next) { float beat = .5f + .5f * Mathf.Sin(time * 5.2f); GUI.color = new Color(1, .80f, .34f, .46f + .22f * beat); GUI.DrawTexture(new Rect(x - 15 * u, head - 6 * u, 30 * u, foot - head + 12 * u), harpGlow); } if (k == p.Wrong && p.WrongT < .5) { GUI.color = new Color(.80f, .22f, .16f, .55f * (1 - (float)p.WrongT * 2)); GUI.DrawTexture(new Rect(x - 12 * u, head, 24 * u, foot - head), harpGlow); }
                GUI.color = new Color(.10f, .05f, .02f, .30f); GUI.DrawTexture(new Rect(x + 1.2f * u, head, thick, foot - head), harpWire); if (swing < .25f * u) { GUI.color = metal; GUI.DrawTexture(new Rect(x - thick * .5f, head, thick, foot - head), harpWire); }
                else
                {
                    const int PARTS = 9; float each = (foot - head) / PARTS; for (int q = 0; q < PARTS; q++) { float belly = Mathf.Sin(Mathf.PI * (q + .5f) / PARTS) * swing, w = thick + 2 * belly; var blur = metal; blur.a = Mathf.Clamp(1.25f * thick / w, .20f, 1); GUI.color = blur; GUI.DrawTexture(new Rect(x - w * .5f, head + q * each, w, each + .5f), harpWire); float off = belly * Mathf.Sin(time * 61 + k); blur.a = .75f; GUI.color = blur; GUI.DrawTexture(new Rect(x + off - thick * .35f, head + q * each, thick * .7f, each + .5f), harpWire); }
                }
                float peg = Mathf.Clamp(harpAt.width * .030f, 12 * u, 27 * u); GUI.color = day; GUI.DrawTexture(new Rect(x - peg * .5f, head - peg * .5f, peg, peg), harpPeg);
            }
            if (p.Tune != null && !p.Ended)
            {
                var steps = p.Tune.Steps; int last = p.At; while (last < steps.Length && steps[last].At - harpFlow < SPAN) last++; for (int k = last - 1; k >= p.At; k--)
                {
                    float far = Mathf.Max(0, (float)steps[k].At - harpFlow), x = StringAt(steps[k].String, n, out float head), y = Mathf.Lerp(pluck, head + 12 * u, far / SPAN), seen = Mathf.Clamp01((SPAN - far) / .5f), big = (k == p.At ? 27 + 2.5f * Mathf.Sin(time * 5.2f) : Mathf.Lerp(21, 15, far / SPAN)) * u;
                    if (k == p.At) { GUI.color = new Color(1, .84f, .42f, .85f); float halo = big * 2.3f; GUI.DrawTexture(new Rect(x - halo * .5f, y - halo * .5f, halo, halo), harpGlow); } GUI.color = new Color(1, 1, 1, seen * (k == p.At ? 1 : .88f)); GUI.DrawTexture(new Rect(x - big * .5f, y - big * .5f, big, big), harpBead);
                }
            }
            foreach (var f in harpFlecks) { float t = f.T / 1.5f, size = (17 + 7 * t) * u, x = f.X + Mathf.Sin(f.T * 3.4f + f.Turn) * 9 * u, y = f.Y - (18 + 96 * t) * u; var ink = IslandUI.Glyph("music", Mathf.RoundToInt(size), true); if (ink == null) continue; var c = f.C; c.a = Mathf.Clamp01(t * 8) * (1 - t); GUI.color = c; GUI.DrawTexture(new Rect(x - size * .5f, y - size * .5f, size, size), ink); } GUI.color = was;
        }
        // where a string is on the screen, and how high its peg
        float StringAt(int k, int n, out float head) { double x = Guslipaint.StringX(k, n); head = harpAt.yMax - harpAt.width * (float)Guslipaint.PegY(x); return harpAt.x + harpAt.width * (float)x; }
        static readonly Color[] FLECKS = { new Color(1, .93f, .66f), new Color(.72f, .93f, .90f), new Color(1, .76f, .62f), new Color(.93f, .84f, 1) };
        void Plucked(Gusliplay p, int k, bool swept) { bool right = p.Pluck(k, swept); if (!right) return; SoundView.Now?.Sounds.Press(Sound.Feel.Cell); if (harpRec != null) { float now = Time.unscaledTime; if (harpRec.Notes.Count == 0) harpBegan = now; harpRec.Add(k, now - harpRecAt); harpRecAt = now; } float x = StringAt(k, p.Strings.Length, out float head); if (harpFlecks.Count < 24) harpFlecks.Add(new Fleck { X = x, Y = head, Turn = k * 1.7f, C = FLECKS[p.Plucks % FLECKS.Length] }); yardNext = Mathf.Min(yardNext, Time.unscaledTime + .2f); }

        // ---- the fingers: each of them by itself; where there are none, the mouse
        int Nearest(float x, int n) => Mathf.Clamp(Mathf.RoundToInt(((x - harpAt.x) / harpAt.width - (float)Guslipaint.FIRST) / (float)(Guslipaint.LAST - Guslipaint.FIRST) * (n - 1)), 0, n - 1);
        bool OnHarp(Vector2 at) { if (at.y < harpAt.y - 6 * U || at.x < harpAt.x - 20 * U || at.x > harpAt.xMax + 20 * U) return false; foreach (var r in drawn) if (r != harpAt && r.Contains(at)) return false; return true; }
        // from x to x: every string that lies between is touched, in the order in which the finger comes over it
        void Swept(Gusliplay p, float from, float to) { int n = p.Strings.Length; for (int q = 0; q < n; q++) { int k = to > from ? q : n - 1 - q; float x = StringAt(k, n, out _); if (to > from ? x > from && x <= to : x < from && x >= to) Plucked(p, k, true); } }
        void Fingers(Gusliplay p, float u, bool lays)
        {
            if (lays && harpFrame != Time.frameCount)
            {
                harpFrame = Time.frameCount; for (int q = 0; q < Input.touchCount; q++)
                {
                    var t = Input.GetTouch(q); var at = new Vector2(t.position.x, Screen.height - t.position.y); if (t.phase == TouchPhase.Began) { if (OnHarp(at)) { harpFingers[t.fingerId] = at.x; Plucked(p, Nearest(at.x, p.Strings.Length), false); } }
                    else if (harpFingers.TryGetValue(t.fingerId, out float was)) { if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) harpFingers.Remove(t.fingerId); else if (Mathf.Abs(at.x - was) > .5f) { Swept(p, was, at.x); harpFingers[t.fingerId] = at.x; } }
                }
            }
            var e = Event.current; if (e.type == EventType.MouseDown && OnHarp(e.mousePosition)) { if (Input.touchCount == 0) { harpMouse = true; harpFingers[-1] = e.mousePosition.x; Plucked(p, Nearest(e.mousePosition.x, p.Strings.Length), false); } e.Use(); return; }
            if (!harpMouse) return; if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { harpMouse = false; harpFingers.Remove(-1); return; } if (e.type == EventType.MouseDrag && harpFingers.TryGetValue(-1, out float from)) { Swept(p, from, e.mousePosition.x); harpFingers[-1] = e.mousePosition.x; e.Use(); }
        }

        // ---- the page of the tunes
        void DrawTunes(float u, float left, float right, float top)
        {
            int own = View.Owns.All.Count, all = Guslitune.ALL.Length + 1 + own; float pad = 10 * u, gap = 6 * u, cw = Mathf.Min(262 * u, (right - left - 2 * pad - gap) * .5f), ch = 50 * u, w = 2 * cw + gap + 2 * pad, h = (all + 1) / 2 * (ch + gap) - gap + 2 * pad; var bar = new Rect(right - w, top, w, h); drawn.Add(bar); IslandUI.Lay(bar, box); JournalStyles(u);
            for (int k = 0; k < all; k++)
            {
                int tune = k == Guslitune.ALL.Length ? -1 : k > Guslitune.ALL.Length ? OWN + k - Guslitune.ALL.Length - 1 : k; bool free = tune < 0; var mine1 = tune >= OWN ? View.Owns.All[tune - OWN] : null; var at = new Rect(bar.x + pad + k % 2 * (cw + gap), bar.y + pad + k / 2 * (ch + gap), cw, ch); bool mine = harpTune == tune; if (GUI.Button(at, GUIContent.none, mine ? btnOn : btn)) { Retune(tune); return; } if (Event.current.type != EventType.Repaint) continue;
                float s = 30 * u; Glyph(new Rect(at.x + 9 * u, at.y + (ch - s) * .5f, s, s), free ? "music" : mine1 != null ? "heart" : View.Tunes.Star(k) ? "news" : View.Tunes.Has(k) ? "tick" : "play", mine); float x = at.x + 46 * u, tw = cw - 54 * u; string name = free ? "Свободная игра" : mine1 != null ? mine1.Name : Guslitune.ALL[k].Name, what = free ? "Наиграйте и запишите свою" : mine1 != null ? "Ваша мелодия · " + Mathf.CeilToInt((float)mine1.Long) + " с" : View.Tunes.Star(k) ? "Сыграна без единой ошибки" : Guslitune.ALL[k].Mood; var ink = mine ? Color.white : IslandUI.Ink;
                var c0 = rowText.normal.textColor; var c1 = rowSub.normal.textColor; rowText.normal.textColor = ink; if (mine) rowSub.normal.textColor = new Color(1, 1, 1, .88f); int f0 = Lettering.Fit(rowText, name, tw), f1 = Lettering.Fit(rowSub, what, tw); GUI.Label(new Rect(x, at.y + 6 * u, tw, 21 * u), name, rowText); GUI.Label(new Rect(x, at.y + 26 * u, tw, 19 * u), what, rowSub); rowText.fontSize = f0; rowSub.fontSize = f1; rowText.normal.textColor = c0; rowSub.normal.textColor = c1;
            }
        }
    }
}
