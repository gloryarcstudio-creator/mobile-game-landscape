// Step U1234: «Слепить горшок» on the card of the potter's wheel. The camera looks at the wheel from before it, over the clay at the one who sits there; the finger on the clay leads its wall (Core/Claypot). Then the glaze and
// the pattern are chosen, the pot is fired and stands on the shelf; «Мои горшки» shows the last dozen.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Potview : Yardview
    {
        readonly LandView view; public readonly int C;
        public Potview(LandView view, int c) { this.view = view; C = c; Times = "TerraMir.Wheels"; Hint = "Ведите стенку пальцем: в стороны — шире или уже, вверх — выше"; Names = Goes = new string[0]; All = ""; Sides = new[] { 0.0 }; Tilts = new[] { .3 }; }
        public override double[] Seen(int k) => new double[] { 0, .3, 0 };
        public override float Wide(int k, bool upright) => 1;
        public override string Says(int k) => view.Pottery.Tells();
        public override string Name(int k) => view.Pottery.Headline;
        public override IEnumerable<Folk.Person> People(int k) { if (view.Pottery.Who != null) yield return view.Pottery.Who; }
        public override void Watched(bool on) { if (!on) view.Pottery.End(); }
    }

    public sealed partial class EarthTool
    {
        public const string POTS = "TerraMir.Pots"; const float POTFAR = 1.25f, POTSEES = 23; readonly float[] potGlass = new float[8]; double potTurn, potShift, potHigh; float potFrom, potSide, potT; bool potHeld, potsOpen, giftOpen; List<Building> giftTo; Vector2 potAt; Pictures potPictures; Material potPaint; Texture2D[] potBelts; int potGlaze = -1;

        // the first wheel that can be seen, or −1
        int PotterWheel() => View.Potterswheel();
        void SitAtWheel(int c)
        {
            var p = View.Pottery; if (p == null || View.Land.Obj[c] != Folk.T_POTTER) return; HushStroll(); walker = null; walkerKid = null; beast = null; Draws.Mate = null; var who = View.Folk.Invite(c); p.Begin(c, who); Played(Amusements.Do.Clay); var y = new Potview(View, c); yard = y; yardNext = 0; campLand = 0; potFrom = Time.unscaledTime; potHeld = potsOpen = giftOpen = false; potShift = 0; potHigh = .07;
            View.Lantern?.With(null, null, null); View.Decor.Pose(c, out _, out _, out _, out double rot); potTurn = Before(c, rot); yardSeat = new Company { Perched = true, Aside = 0, Least = .9, Closes = true }; Rig.WalkWith(WheelAlong, View.Open, yardSeat); Rig.Sudden(); Rig.Scope = _ => { }; int n = PlayerPrefs.GetInt(y.Times, 0); if (n < 3) { PlayerPrefs.SetInt(y.Times, n + 1); Toast(y.Hint, false, 6); }
        }
        // from which side: from before the wheel, or past what stands there
        double Before(int c, double rot)
        {
            double best = 0, least = 1e9; View.Decor.Local(c, 0, 0, Pottery.MIDDLE, out double x, out double y, out double z); foreach (double off in new[] { -.12, .10, -.40, -.75, .35 })
            {
                double a = rot + off, worth = System.Math.Abs(off) + (off > .2 ? 3 : 0);      // on the right stands the shelf
                for (double d = .55; d < 1.45; d += .3)
                {
                    double px = x + System.Math.Sin(a) * d, pz = z + System.Math.Cos(a) * d; TerraMath.Unwarp(px, pz, out px, out pz); int i = (int)System.Math.Floor(px), j = (int)System.Math.Floor(pz); if (!View.Land.Inb(i, j)) continue; int q = View.Land.Idx(i, j); if (q != c && (View.Land.Bld[q] != 0 || View.Land.Obj[q] != 0)) worth += 2; if (View.Land.StandY(px, pz) > y + .30) worth += 4;
                }
                if (worth < least) { least = worth; best = off; }
            }
            return rot + best;
        }
        void WheelAlong(double[] at)
        {
            var p = View.Pottery; if (p == null || !p.On || !(yard is Potview v)) return; float dt = Mathf.Min(Time.deltaTime, .1f); View.Decor.Local(v.C, 0, Pottery.HEAD, Pottery.MIDDLE, out double x, out double y, out double z);
            if (p.Update(dt)) { PlayerPrefs.SetString(POTS, p.Saved); PlayerPrefs.Save(); SoundView.Now?.Sounds.Found(); yardNext = 0; } double k = 1 - System.Math.Exp(-4 * dt), aside = p.St == Pottery.Stage.Paint ? -.115 : 0; potShift += (aside - potShift) * k; potHigh += (p.Now.H * .5 + .012 - potHigh) * k;
            x += System.Math.Cos(potTurn) * potShift; z -= System.Math.Sin(potTurn) * potShift; potGlass[0] = (float)x; potGlass[1] = (float)(y + potHigh + .030); potGlass[2] = (float)z; potGlass[3] = POTFAR; potGlass[4] = .30f; potGlass[5] = (float)(potTurn + System.Math.PI); potGlass[6] = POTSEES; potGlass[7] = POTFAR - .30f; Rig.Glass = potGlass; yardSeat.Set(x, y, z, .3, y - .5, potTurn, 0, dt); at[0] = yardSeat.X; at[1] = yardSeat.Y; at[2] = yardSeat.Z; at[3] = 0; potPictures?.Update();
        }
        void LeaveWheel() { if (!(yard is Potview)) return; if (View.Pottery.St == Pottery.Stage.Kiln) { View.Pottery.End(); PlayerPrefs.SetString(POTS, View.Pottery.Saved); PlayerPrefs.Save(); } Rig.Glass = null; Rig.Scope = null; potsOpen = potHeld = giftOpen = false; giftTo = null; View.Potware.Leave(); View.Potware.Keep(View.Pottery); potPictures?.Destroy(); potPictures = null; if (potPaint != null) Destroy(potPaint); potPaint = null; if (potBelts != null) foreach (var t in potBelts) if (t != null) Destroy(t); potBelts = null; potGlaze = -1; }

        void DrawPottery(float u, float left, float right, float top, float bottom)
        {
            var p = View.Pottery; bool lays = Event.current.type == EventType.Layout; if (!p.On || View.Land.Obj[p.C] != Folk.T_POTTER) { if (lays) EndYard(); return; } float now = Time.unscaledTime - potFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, w = 178 * u; var main = new Rect(right - w, bottom - s, w, s); var second = new Rect(right - w, bottom - 2 * s - 8 * u, w, s); var st = p.St;
            bool Say(bool done) { if (done) { SoundView.Now?.Sounds.Tap(); yardNext = 0; potsOpen = giftOpen = false; potHeld = false; } return done; }
            if (st == Pottery.Stage.Shape) { if (Key(main, "brush", "Раскрасить", false, p.Touched)) { Say(p.Ready()); return; } if (Key(second, "again", "Новый ком", false, p.Touched)) { Say(p.Again()); return; } }
            else if (st == Pottery.Stage.Paint) { if (Key(main, "kiln", "Обжечь")) { Say(p.Fire()); return; } if (Key(second, "prev", "Лепить дальше")) { Say(p.Back()); return; } }
            else if (st == Pottery.Stage.Kiln) Key(main, "kiln", "В печи…", false, false);
            else if (Key(main, "pot", "Слепить ещё")) { Say(p.Again()); return; }
            else if (Key(second, "gift", "Подарить", giftOpen)) { if (giftOpen) giftOpen = false; else OpenGift(p); SoundView.Now?.Sounds.Tap(); return; }
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } float most = right - w - 24 * u - s;
            if ((st == Pottery.Stage.Shape || st == Pottery.Stage.Done) && p.Made.Count > 0 && Key(new Rect(right - w - 8 * u - s, bottom - 2 * s - 8 * u, s, s), "pot", "", potsOpen, true, false, "Мои горшки")) { potsOpen = !potsOpen; giftOpen = false; SoundView.Now?.Sounds.Tap(); return; }
            if (giftOpen) { DrawGift(p, u, left, most, bottom); return; } if (potsOpen) { DrawPots(p, u, left, most, bottom); return; } YardWords(u, left, most, bottom, lays, p.Headline, 0); if (st == Pottery.Stage.Paint) DrawGlazes(p, u, left, most, bottom - 62 * u); if (st == Pottery.Stage.Shape) Fingers(p);
        }

        // the finger on the clay: the wall goes with it
        void Fingers(Pottery p)
        {
            var e = Event.current; View.Decor.Local(p.C, 0, Pottery.HEAD, Pottery.MIDDLE, out double x, out double y, out double z); var foot = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z)); var head = cam.WorldToScreenPoint(LandView.ToWorld(x, y + p.Now.H, z)); var side = cam.WorldToScreenPoint(LandView.ToWorld(x + System.Math.Cos(potTurn) * .05, y, z - System.Math.Sin(potTurn) * .05));
            float each = Mathf.Abs(side.x - foot.x) / .05f, tall = Mathf.Max(1, head.y - foot.y); if (each < 1) return; float High(Vector2 at) => (Screen.height - at.y - foot.y) / tall;
            if (e.type == EventType.MouseDown && !potHeld)
            {
                float off = e.mousePosition.x - foot.x, t = High(e.mousePosition); foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (Mathf.Abs(off) > (float)(p.Now.Wide + .07) * each || t < -.35f || t > 1.5f) return;
                potHeld = true; potAt = e.mousePosition; potSide = Mathf.Abs(off) < (float)p.Now.At(Mathf.Clamp01(t)) * .35f * each ? 0 : off < 0 ? -1 : 1; potT = Mathf.Clamp01(t); p.Draw(potT, 0, 0); e.Use(); return;
            }
            if (!potHeld) return; if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { potHeld = false; return; } if (e.type == EventType.Repaint) { p.Draw(potT, 0, 0); return; } if (e.type != EventType.MouseDrag) return;
            var d = e.mousePosition - potAt; potAt = e.mousePosition; if (potSide == 0 && Mathf.Abs(d.x) > .5f) potSide = d.x < 0 ? -1 : 1; p.Draw(potT, Mathf.Clamp(d.x * potSide / each, -.012f, .012f), Mathf.Clamp(-d.y / tall * (float)p.Now.H, -.012f, .012f)); potT = Mathf.Clamp01(High(potAt)); yardNext = Mathf.Min(yardNext, Time.unscaledTime + .2f); e.Use();
        }

        // the glazes and the patterns, each pattern in the glaze that is chosen
        void DrawGlazes(Pottery p, float u, float left, float right, float bottom)
        {
            JournalStyles(u); Aim(u); float pad = 9 * u, row = 42 * u, chip = 58 * u, gap = 6 * u, name = Mathf.Max(W("Глазурь"), W("Узор")) + 4 * u, bw = Mathf.Min(right - left, 2 * pad + name + 6 * chip + 5 * gap), bh = 2 * pad + 2 * row + gap; var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); float x = bar.x + pad + 2 * u + name, y = bar.y + pad, wide = bar.xMax - pad - x;
            GUI.Label(new Rect(bar.x + pad + 2 * u, y, name, row), "Глазурь", aimName); GUI.Label(new Rect(bar.x + pad + 2 * u, y + row + gap, name, row), "Узор", aimName); potInks ??= System.Array.ConvertAll(Claypot.GLAZES, g => g.Hex); int hit = Swatches(new Rect(x, y, wide, row), potInks, potInks[p.Now.Glaze], u); if (hit >= 0) { p.Glaze(System.Array.IndexOf(potInks, hit)); SoundView.Now?.Sounds.Tap(); yardNext = 0; }
            if (potGlaze != p.Now.Glaze) { potGlaze = p.Now.Glaze; potBelts ??= new Texture2D[Claypot.MOTIFS.Length]; for (int k = 0; k < potBelts.Length; k++) { if (potBelts[k] != null) Destroy(potBelts[k]); var px = Claypot.Sample(potGlaze, k, 96, 64); var c = new Color32[96 * 64]; for (int q = 0; q < c.Length; q++) c[q] = new Color32(px[q * 4], px[q * 4 + 1], px[q * 4 + 2], 255); var t = new Texture2D(96, 64, TextureFormat.RGBA32, false) { name = "Belt " + k, hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; t.SetPixels32(c); t.Apply(false, false); potBelts[k] = t; } }
            float each = (wide - 5 * gap) / 6; for (int k = 0; k < potBelts.Length; k++) { var at = new Rect(x + k * (each + gap), y + row + gap, each, row); drawn.Add(at); if (GUI.Button(at, new GUIContent("", Claypot.MOTIFS[k]), k == p.Now.Motif ? btnOn : btn)) { p.Motif(k); SoundView.Now?.Sounds.Tap(); yardNext = 0; } GUI.DrawTexture(new Rect(at.x + 5 * u, at.y + 5 * u, at.width - 10 * u, at.height - 11 * u), potBelts[k]); }
        }
        int[] potInks;

        // step U1235: whom to give it to: the households, each with its faces; the pot moves into their house, and one goes to look
        void OpenGift(Pottery p)
        {
            View.Decor.Pose(p.C, out double x, out _, out double z, out _); giftTo = p.Neighbours(View.Sites, b => View.Lives == null ? 0 : View.Lives.Household(b).Count, b => sites != null && sites.RoomOf(b) != null && sites.RoomOf(b).Lived, x, z); potsOpen = false; giftOpen = giftTo.Count > 0; if (!giftOpen) Toast("Дарить пока некому: постройте дома", false, 3);
        }
        void GiveTo(Pottery p, Building to)
        {
            var pot = p.Now; int who = View.Lives.Household(to)[0]; if (!p.Give(to)) return; View.Lives.Potted(to, pot); PlayerPrefs.SetString(POTS, p.Saved); PlayerPrefs.Save(); View.SaveNow(); SoundView.Now?.Sounds.Found(); EndYard(); ClosePlace(); LookIn(to); Showcase(0); Toast(Folk.Name(who) + ": «" + Pottery.Thanks(pot, p.Ever + who) + "»", false, 6);
        }
        void DrawGift(Pottery p, float u, float left, float right, float bottom, Bakehour h = null, int jam = -1, int honey = -1, Artbook.Picture art = null)      // p: the pot, h: the loaf (step U1243), jam: a jar of it (step U1267), honey: the same (step U1274), none of them: the nosegay
        {
            bool feeds = h != null || jam >= 0 || honey >= 0; CardStyles(u); JournalStyles(u); Aim(u); if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); int n = giftTo.Count, across = Mathf.Min(3, n), rows = (n + across - 1) / across; float pad = 9 * u, head = 24 * u, gap = 6 * u, cell = Mathf.Min((right - left - 2 * pad - (across - 1) * gap) / across, 196 * u), high = 56 * u, pic = 38 * u, bw = Mathf.Max(2 * pad + across * cell + (across - 1) * gap, 250 * u), bh = 2 * pad + head + rows * high + (rows - 1) * gap;
            var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad - 3 * u, bw - 2 * pad, head), feeds ? "Кого угостить?" : "Кому подарить?", aimName); Building to = null; bool wrap = bcardLine.wordWrap; bcardLine.wordWrap = false;
            for (int k = 0; k < n; k++)
            {
                var b = giftTo[k]; var at = new Rect(bar.x + pad + k % across * (cell + gap), bar.y + pad + head + k / across * (high + gap), cell, high); var home = View.Lives.Household(b); if (GUI.Button(at, new GUIContent("", feeds ? "Угостить" : "Подарить"), btn)) to = b; float x = at.x + 7 * u; int faces = Mathf.Min(home.Count, 2); for (int q = 0; q < faces; q++) { if (folkView != null && folkView.Face(home[q]) is Texture face) GUI.DrawTexture(new Rect(x, at.y + (high - pic) * .5f - u, pic, pic), face); x += pic * .82f; }
                x += 9 * u; float w = at.xMax - 6 * u - x; string names = home.Count == 1 ? Folk.Name(home[0]) : home.Count == 2 ? Folk.Name(home[0]) + " и " + Folk.Name(home[1]) : Folk.Name(home[0]) + " и ещё " + (home.Count - 1), note = feeds ? Treatloaf.Read(b.Loaf) is Treatloaf t && t.Gone(Construction.Clock()) is int gone && gone < Treatloaf.PIECES ? (Treatloaf.PIECES - gone == 1 ? "осталось " : "ещё есть ") + t.Bits(Treatloaf.PIECES - gone) : "к чаю в самый раз" : art != null ? b.Pic > 0 ? "вместо прежней" : "ещё нет картины" : p == null ? b.Posy != null ? "вместо прежнего" : "ещё нет букета" : b.Pot != null ? "вместо прежнего" : "ещё нет горшка"; foreach (var (word, row) in new[] { (names, 0), (note, 1) }) { int size = Lettering.Fit(bcardLine, word, w, .6f); GUI.Label(new Rect(x, at.y + 8 * u + row * 18 * u, w, 19 * u), word, bcardLine); bcardLine.fontSize = size; }
            }
            bcardLine.wordWrap = wrap; if (to != null) { if (art != null) GivePicture(art, to); else if (jam >= 0) GiveJam(jam, to); else if (honey >= 0) GiveHoney(honey, to); else if (h != null) GiveLoaf(h, to); else if (p == null) GivePosy(to); else GiveTo(p, to); }
        }

        // the last dozen, the newest first
        void DrawPots(Pottery p, float u, float left, float right, float bottom)
        {
            int EACH = Mathf.Clamp(p.Made.Count, 3, 6); potPictures ??= new Pictures(key => { foreach (var m in p.Made) if (m.Saved == key && View.Potware.Fired(m, out var form, out var with)) { if (potPaint != null) Destroy(potPaint); potPaint = Pictures.Paint(with.mainTexture, false); return (form, potPaint); } return (null, null); }, 150, 20, 192, false);
            CardStyles(u); JournalStyles(u); Aim(u); int n = p.Made.Count, rows = Mathf.Max(1, (n + EACH - 1) / EACH); float pad = 9 * u, head = 24 * u, bw = Mathf.Min(right - left, 2 * pad + EACH * 97 * u), cell = (bw - 2 * pad) / EACH, pic = Mathf.Min(cell - 6 * u, 84 * u), name = 17 * u, high = pic + 2 * name + 3 * u, bh = 2 * pad + head + rows * high;
            var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad - 3 * u, bw - 2 * pad, head), p.Ever > n ? "Мои горшки: последние " + n + " из " + p.Ever : "Мои горшки: " + n, aimName); var was = bcardLine.alignment; bool wrap = bcardLine.wordWrap; bcardLine.alignment = TextAnchor.MiddleCenter; bcardLine.wordWrap = false;
            for (int k = 0; k < n; k++)
            {
                var m = p.Made[n - 1 - k]; var at = new Rect(bar.x + pad + k % EACH * cell, bar.y + pad + head + k / EACH * high, cell, high); if (potPictures.Get(m.Saved) is Texture t) GUI.DrawTexture(new Rect(at.x + (cell - pic) * .5f, at.y, pic, pic), t, ScaleMode.ScaleToFit, true); string all = m.Name; int cut = all.IndexOf(' ');
                for (int q = 0; q < 2; q++) { string word = q == 0 ? all.Substring(0, cut) : all.Substring(cut + 1); int size = Lettering.Fit(bcardLine, word, cell - 4 * u, .6f); GUI.Label(new Rect(at.x, at.y + pic + q * (name - 2 * u), cell, name), word, bcardLine); bcardLine.fontSize = size; }
            }
            bcardLine.alignment = was; bcardLine.wordWrap = wrap;
        }
    }
}
