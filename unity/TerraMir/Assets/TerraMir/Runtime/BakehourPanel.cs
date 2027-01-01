// Step U1242 (Core/Bakehour, Core/Ownbread): «Испечь» in the bakery that is looked into. The camera comes down over the table, the finger kneads the dough and puts ornaments on the loaf; then it goes over to the oven, and one says when
// the loaf is taken out. «Мои хлеба» shows the last dozen.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        public const string LOAVES = "TerraMir.Loaves"; const float BAKEFAR = 1.30f; readonly float[] bakeGlass = new float[8]; float bakeAsks, bakeFrom, bakeOver, bakeNext, bakeRubs, bakeShut = -9; string bakeSays = ""; bool bakeHeld, bakeShelf; double bakeU, bakeW; Pictures bakePictures, bakeBits; Material bakePaint; static readonly string[] BAKEBITS = { "leaf", "flower", "rose", "ear", "bird", "curl", "berry", "plait", "cut", "poppy" };
        bool Bakes => View.Bakehour != null && View.Bakehour.On;

        void OpenBake()
        {
            var h = View.Bakehour; if (h == null || h.On || lookedIn == null || lookedIn.T != "bakery" || !sites.Within(lookedIn, out _, out _)) return; ShutOrder(); showcase = -1; h.Begin(lookedIn); Played(Amusements.Do.Bake); toastUntil = 0; bakeFrom = Time.unscaledTime; bakeOver = bakeNext = 0; bakeHeld = bakeShelf = giftOpen = false; Rig.Scope = _ => { }; Rig.Lensing = .9f; BakeStep(); Rig.Sudden(); SoundView.Now?.Sounds.Tap();
        }
        void CloseBake()
        {
            if (!Bakes) return; var h = View.Bakehour; bool kept = h.St == Bakehour.Stage.Oven; h.End(); View.AtHome?.Host(null); if (kept) KeepLoaves(); Rig.Glass = null; Rig.Scope = null; Rig.Lensing = 0; bakeHeld = bakeShelf = giftOpen = false; bakeShut = Time.unscaledTime; homeSaysNext = 0; sites?.Unbake(); bakePictures?.Destroy(); bakeBits?.Destroy(); bakePictures = bakeBits = null; if (bakePaint != null) Destroy(bakePaint); bakePaint = null; if (Rig.Walk != null) Rig.Sudden();
        }
        void KeepLoaves() { PlayerPrefs.SetString(LOAVES, View.Bakehour.Saved); PlayerPrefs.Save(); }

        // every frame: the dough, the baker beside it, the camera over the table or before the oven
        void BakeStep()
        {
            if (bakeAsks > 0) { bakeAsks -= Time.unscaledDeltaTime; if (lookedIn == null || lookedIn.T != "bakery") bakeAsks = 0; else if (sites.Bared(lookedIn)) { bakeAsks = 0; OpenBake(); } }      // the roof has to be off first
            if (!Bakes) return; var h = View.Bakehour; if (lookedIn != h.At || Rig.Walk == null || !sites.Within(h.At, out var room, out _)) { CloseBake(); return; } float dt = Mathf.Min(Time.deltaTime, .1f); var was = h.St; if (h.Update(dt)) { KeepLoaves(); SoundView.Now?.Sounds.Found(); } if (h.St != was) { bakeNext = 0; bakeHeld = false; } View.AtHome?.Host(h);
            bakeOver = Mathf.MoveTowards(bakeOver, h.St == Bakehour.Stage.Oven ? 1 : 0, dt * .85f); float e = Mathf.SmoothStep(0, 1, bakeOver), near = h.St == Bakehour.Stage.Done ? .88f : 1; var t = Core.Rooms.OWNBREAD; var f = Core.Rooms.OWNSLOT(); float deck = h.St == Bakehour.Stage.Deck ? 1 : 0; bakeDeck += (deck - bakeDeck) * (1 - Mathf.Exp(-4 * dt)); bakeNear += (near - bakeNear) * (1 - Mathf.Exp(-3 * dt));
            double x = t[0] - .020 * bakeDeck + (f[0] - .035 - t[0]) * e, y = t[1] + .006 + (f[1] + .030 - t[1]) * e, z = t[2] + .012 + (f[2] + .020 - t[2]) * e; var to = room.MultiplyPoint3x4(LandView.ToWorld(x, y, z)); var ahead = room.MultiplyVector(Vector3.back);
            bakeGlass[0] = to.x; bakeGlass[1] = to.y; bakeGlass[2] = -to.z; bakeGlass[3] = BAKEFAR; bakeGlass[4] = Mathf.Lerp(.98f, .96f, e); bakeGlass[5] = Mathf.Atan2(-ahead.x, ahead.z) + .10f * e; bakeGlass[6] = Mathf.Lerp(11.5f * bakeNear, 15, e); bakeGlass[7] = BAKEFAR - .42f; Rig.Glass = bakeGlass; Rig.Lensing = Mathf.Lerp(.9f, 1.25f, e); bakePictures?.Update(); bakeBits?.Update();
        }
        float bakeDeck, bakeNear = 1;

        void DrawBake(float u, float left, float right, float top, float bottom)
        {
            var h = View.Bakehour; bool lays = Event.current.type == EventType.Layout; float now = Time.unscaledTime - bakeFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var c = GUI.color; Veil(1 - now / UNVEILS); GUI.color = c; } if (Key(new Rect(left, top, 128 * u, 38 * u), "prev", "Назад")) { CloseBake(); return; }
            float s = 44 * u, w = 178 * u; var main = new Rect(right - w, bottom - s, w, s); var second = new Rect(right - w, bottom - 2 * s - 8 * u, w, s); var st = h.St; void Did() { SoundView.Now?.Sounds.Tap(); bakeNext = 0; bakeShelf = giftOpen = false; }
            if (st == Bakehour.Stage.Deck) { if (Key(main, "kiln", "В печь")) { h.Bake(); Did(); return; } if (Key(second, "undo", "Убрать", false, h.Now.Rounds.Count > 0)) { h.Undo(); Did(); return; } }
            else if (st == Bakehour.Stage.Oven) { if (Key(main, "bread", h.Leaves ? "Достаём…" : "Достать хлеб", h.Ready && h.Now.Done == 2, h.Ready)) { h.Take(); Did(); return; } }
            else if (st == Bakehour.Stage.Done) { if (Key(main, "gift", "Угостить", giftOpen || !bakeShelf)) { if (giftOpen) giftOpen = false; else OpenTreat(h); SoundView.Now?.Sounds.Tap(); return; } if (Key(second, "again", "Испечь ещё")) { h.Again(); Did(); return; } }
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; }
            if (st != Bakehour.Stage.Deck && st != Bakehour.Stage.Oven && h.Made.Count > 0 && (st == Bakehour.Stage.Done ? Key(new Rect(right - w - 8 * u - s, bottom - 2 * s - 8 * u, s, s), "bread", "", bakeShelf, true, false, "Мои хлеба") : Key(second, "bread", "Мои хлеба", bakeShelf))) { bakeShelf = !bakeShelf; giftOpen = false; SoundView.Now?.Sounds.Tap(); return; }
            float most = right - w - 24 * u - s; if (giftOpen && st == Bakehour.Stage.Done) { DrawGift(null, u, left, most, bottom, h); return; } if (bakeShelf) { DrawLoaves(h, u, left, most, bottom); return; }

            // what it is and how it goes
            CardStyles(u); if (lays && Time.unscaledTime >= bakeNext) { bakeNext = Time.unscaledTime + .3f; bakeSays = h.Tells(); } bool goes = st == Bakehour.Stage.Knead || st == Bakehour.Stage.Oven; string name = h.Headline; float pad = 9 * u, tw = Mathf.Min(most - left - 2 * pad - 6 * u, Mathf.Max(goes ? 250 * u : 0, Mathf.Max(titleStyle.CalcSize(new GUIContent(name)).x, bcardLine.CalcSize(new GUIContent(bakeSays)).x + 2 * u))), lh = bcardLine.CalcHeight(new GUIContent(bakeSays), tw), high = 22 * u + lh + 2 * pad + (goes ? 13 * u : 0); var bar = new Rect(left, bottom - high, tw + 2 * pad + 6 * u, high);
            drawn.Add(bar); IslandUI.Lay(bar, box); labelBold.normal.textColor = IslandUI.Ink; float x = bar.x + pad + 3 * u, y = bar.y + pad - u; GUI.Label(new Rect(x, y, tw, Lettering.High(titleStyle, 22 * u)), name, titleStyle); GUI.Label(new Rect(x, y + 22 * u, tw, lh), bakeSays, bcardLine);
            if (goes)
            {
                JournalStyles(u); var line = new Rect(x, y + 25 * u + lh, tw - 2 * u, 8 * u); float all = (float)Bakehour.LATEST; Bar(line, st == Bakehour.Stage.Knead ? (float)h.Kneaded : Mathf.Min(.995f, (float)h.Now.Baked / all)); if (st == Bakehour.Stage.Oven && Event.current.type == EventType.Repaint) { var c = GUI.color; GUI.color = new Color(.96f, .70f, .20f, h.Now.Done == 2 ? .95f : .55f); float a = line.width * (float)Ownbread.GOLDEN / all, b = line.width * (float)Ownbread.BROWN / all; foreach (float at in new[] { a, b }) GUI.DrawTexture(new Rect(line.x + at - 1.5f * u, line.y - 2 * u, 3 * u, line.height + 4 * u), Texture2D.whiteTexture); GUI.color = c; }
            }
            if (st == Bakehour.Stage.Deck) DrawBits(h, u, left, right, top + 46 * u, bar.y - 8 * u, second.y - 8 * u); if (Bakes && (st == Bakehour.Stage.Knead || st == Bakehour.Stage.Deck)) Dough(h);
        }

        // on the left the ornaments, on the right what it is going to be
        void DrawBits(Bakehour h, float u, float left, float right, float top, float bottom, float low)
        {
            JournalStyles(u); Aim(u); bakeBits ??= new Pictures(key => (HeadlandArt.Shape(key, QualitySettings.activeColorSpace == ColorSpace.Linear, (p, n, c, t) => Herds.Shape(key, p, n, c, t)), BakePaint()), 0, 62, 128, false); float pad = 7 * u, head = 22 * u, cell = Mathf.Min(54 * u, (bottom - top - head - 2 * pad) / 5); var bar = new Rect(left, bottom - 5 * cell - head - 2 * pad, 2 * cell + 2 * pad, 5 * cell + head + 2 * pad); drawn.Add(bar); IslandUI.Lay(bar, box);
            GUI.Label(new Rect(bar.x + pad + 3 * u, bar.y + pad - 3 * u, bar.width, head), "Узор", aimName); for (int k = 0; k < Ownbread.BITS; k++) if (Chip(new Rect(bar.x + pad + k % 2 * cell + 2 * u, bar.y + pad + head + k / 2 * cell + 2 * u, cell - 4 * u, cell - 4 * u), "own_bk_" + BAKEBITS[k], Ownbread.BITNAMES[k], (int)h.Bit == k, .9f)) { h.Bit = (Ownbread.Bit)k; SoundView.Now?.Sounds.Tap(); }
            float wide = 178 * u, each = (wide - 2 * pad) / 3; var form = new Rect(right - wide, low - each - head - 2 * pad, wide, each + head + 2 * pad); drawn.Add(form); IslandUI.Lay(form, box); GUI.Label(new Rect(form.x + pad + 3 * u, form.y + pad - 3 * u, wide, head), Ownbread.BASENAMES[(int)h.Now.Kind], aimName); for (int k = 0; k < Ownbread.BASES; k++) if (Chip(new Rect(form.x + pad + k * each + 2 * u, form.y + pad + head + 2 * u, each - 4 * u, each - 4 * u), "own_bk_base_" + k, Ownbread.BASENAMES[k], (int)h.Now.Kind == k, .88f) && (int)h.Now.Kind != k) { h.Base((Ownbread.Base)k); bakeNext = 0; SoundView.Now?.Sounds.Pop(); }
        }
        bool Chip(Rect at, string pic, string tip, bool on, float part) { bool hit = GUI.Button(at, new GUIContent("", tip), on ? btnOn : btn); if (bakeBits.Get(pic) is Texture t) { float q = at.width * part; GUI.DrawTexture(new Rect(at.center.x - q / 2, at.center.y - q / 2 - U, q, q), t, ScaleMode.ScaleToFit, true); } return hit; }
        Material BakePaint() { if (bakePaint == null) bakePaint = Pictures.Paint(null, false); return bakePaint; }

        // the finger on the dough: it is kneaded, or a round of ornaments goes with it
        void Dough(Bakehour h)
        {
            var e = Event.current; var type = e.rawType == EventType.MouseUp ? EventType.MouseUp : e.type; if (type != EventType.MouseDown && type != EventType.MouseDrag && type != EventType.MouseUp) return; if (type == EventType.MouseUp) { if (!bakeHeld) return; bakeHeld = false; if (h.Lift()) { SoundView.Now?.Sounds.Pop(); bakeNext = 0; if (h.Full) SoundView.Now?.Sounds.Ok(); } return; }
            if (!Ondough(e.mousePosition, h, out double du, out double dw)) return; double r = System.Math.Sqrt(du * du + dw * dw);
            if (type == EventType.MouseDown) { foreach (var q in drawn) if (q.Contains(e.mousePosition)) return; if (r > (h.St == Bakehour.Stage.Knead ? .105 : .080)) return; bakeHeld = true; bakeU = du; bakeW = dw; if (h.St == Bakehour.Stage.Deck) { if (h.Full) { bakeHeld = false; Toast("Места больше нет. Лишнее можно убрать", false, 2.5f); return; } h.Touch(r, System.Math.Atan2(du, dw)); } e.Use(); return; }
            if (!bakeHeld) return; if (h.St == Bakehour.Stage.Knead) { double l = System.Math.Sqrt((du - bakeU) * (du - bakeU) + (dw - bakeW) * (dw - bakeW)); if (r < .13) { h.Stroke(du - bakeU, dw - bakeW); bakeRubs += (float)l; if (bakeRubs > .07f) { bakeRubs = 0; SoundView.Now?.Hiss(260, 150, .16, .05, 2); } } if (h.St == Bakehour.Stage.Deck) { bakeHeld = false; SoundView.Now?.Sounds.Ok(); } } else if (r > .105) h.Drop(); else h.Touch(r, System.Math.Atan2(du, dw)); bakeU = du; bakeW = dw; e.Use();
        }
        // where the finger is over the table, from the middle of the loaf
        bool Ondough(Vector2 at, Bakehour h, out double du, out double dw)
        {
            du = dw = 0; if (!sites.Within(h.At, out var room, out _)) return false; var ray = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); var back = room.inverse; var o = back.MultiplyPoint3x4(ray.origin); var d = back.MultiplyVector(ray.direction); if (d.y > -.01f) return false; var on = Core.Rooms.OWNBREAD; double r = .03; for (int k = 0; k < 3; k++) { float high = (float)(on[1] + (h.St == Bakehour.Stage.Knead ? .022 : Ownbread.Top(h.Now.Kind, r))), t = (high - o.y) / d.y; var p = o + d * t; du = p.x - on[0]; dw = -p.z - on[2]; r = System.Math.Min(Ownbread.WIDE * .95, System.Math.Sqrt(du * du + dw * dw)); } return true;
        }

        // the last dozen, the newest first
        void DrawLoaves(Bakehour h, float u, float left, float right, float bottom)
        {
            int EACH = Mathf.Clamp(h.Made.Count, 3, 6); bakePictures ??= new Pictures(key => { foreach (var m in h.Made) if (m.Saved == key) return (SiteView.Ownshape(m), BakePaint()); return (null, null); }, 0, 48, 192, false);
            CardStyles(u); JournalStyles(u); Aim(u); int n = h.Made.Count, rows = Mathf.Max(1, (n + EACH - 1) / EACH); float pad = 9 * u, head = 24 * u, bw = Mathf.Min(right - left, 2 * pad + EACH * 97 * u), cell = (bw - 2 * pad) / EACH, pic = Mathf.Min(cell - 6 * u, 84 * u), name = 17 * u, high = pic + 2 * name + 3 * u, bh = 2 * pad + head + rows * high;
            var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad - 3 * u, bw - 2 * pad, head), h.Ever > n ? "Мои хлеба: последние " + n + " из " + h.Ever : "Мои хлеба: " + n, aimName); var was = bcardLine.alignment; bool wrap = bcardLine.wordWrap; bcardLine.alignment = TextAnchor.MiddleCenter; bcardLine.wordWrap = false;
            for (int k = 0; k < n; k++)
            {
                var m = h.Made[n - 1 - k]; var at = new Rect(bar.x + pad + k % EACH * cell, bar.y + pad + head + k / EACH * high, cell, high); if (bakePictures.Get(m.Saved) is Texture t) GUI.DrawTexture(new Rect(at.x + (cell - pic) * .5f, at.y, pic, pic), t, ScaleMode.ScaleToFit, true); string all = m.Name; int cut = all.IndexOf(' '); string first = cut > 0 ? all.Substring(0, cut) : all, rest = cut > 0 ? all.Substring(cut + 1) : "";
                for (int q = 0; q < 2; q++) { string word = q == 0 ? first : rest; if (word == "") continue; int size = Lettering.Fit(bcardLine, word, cell - 4 * u, .6f); GUI.Label(new Rect(at.x, at.y + pic + q * (name - 2 * u) - 2 * u, cell, name + 4 * u), word, bcardLine); bcardLine.fontSize = size; }
            }
            bcardLine.alignment = was; bcardLine.wordWrap = wrap;
        }
    }
}
