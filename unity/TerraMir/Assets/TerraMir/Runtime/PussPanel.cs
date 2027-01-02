// Step U1275: the player strokes one of the village's cats (Core/Pusslife): first the finger comes to its nose, then it strokes the brow, the cheeks, behind the ears … Each cat loves one place most. A cat that purrs is a friend: it gets a heart, and a collar of one's own choice.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Pussview : Yardview
    {
        public readonly Pusslife Life; readonly double[] at; readonly double turn; public string Next = "";
        public Pussview(LandView view)
        {
            Life = view.Pusslife; At = new Building { T = "", I = Life.CellI, J = Life.CellJ, Done = true }; Hint = "Сначала кошка нюхает руку, потом можно гладить"; Times = "TerraMir.Cattimes"; Names = Goes = new[] { "" }; All = ""; Sight = 0; var o = Evening.Origin(view.Land, At.I, At.J); Life.Look(out double x, out double y, out double z, out double t); at = new[] { x - o[0], y - o[1], z - o[2] };
            double up = Life.Tilt(0), far = Company.Far(Wide(0, false)) - Nigh(0), best = -9, lean = 0; foreach (double a in new[] { Life.Lean1(0), -Life.Lean1(0), .12, -.12, .5, -.5 }) { double s = t + a, open = System.Math.Min(far, view.Open(x, y + .10, z, System.Math.Sin(s) * System.Math.Cos(up), System.Math.Sin(up), System.Math.Cos(s) * System.Math.Cos(up), far)) - System.Math.Abs(a - Life.Lean1(0)) * .2; if (open > best) { best = open; lean = a; } }
            turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; Sides = new[] { t + lean, t + lean }; Tilts = new[] { up, up };
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .46; public override double Nigh(int k) => .46; public override double[] Seen(int k) => at; public override float Wide(int k, bool upright) => .15f;
        public string Who => Life.On ? PetNames.Name(PetNames.CAT, Life.Cat) : ""; public override string Name(int k) => Life.On ? Who : Life.Title; public override string Says(int k) => !Life.On ? "" : Life.Play.St == "done" && Life.Play.T > 6 && !Life.Held1 && Next != "" ? Next : Life.Play.Tells(Who);
        public override IEnumerable<Folk.Person> People(int k) { yield break; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string CATS = "TerraMir.Cats"; bool pussHeld, pussCollar, pussAgain; float pussFrom, pussBeat; Vector2 pussAt; string pussShow = ""; readonly Vector4[] pussHearts = new Vector4[16]; int pussNext; static readonly string[] PUSSCHARMS = Catbook.CHARM;

        // cat: this one, −1: one that is no friend yet, or the next
        void PlayCat(int cat = -1)
        {
            var life = View.Pusslife; if (life == null) return; life.Book = Catbook.Read(PlayerPrefs.GetString(CATS, "")); bool back = freeBack; pussAgain = true; int was = life.Cat; bool begun = life.Start(cat); pussAgain = false;
            if (!begun) { if (yard is Pussview) EndYard(); Toast(life.Lodgers == 0 ? "Кошки поселятся в деревне вместе с первыми домами" : "Рядом с домом нужна ровная свободная лужайка", false, 3); return; }
            SoundView.Now?.Sounds.Tap(); Played(Amusements.Do.Cat); ClosePlace(); CloseSight(); selB = null; pussHeld = pussCollar = false; pussShow = ""; pussFrom = Time.unscaledTime; yardNext = 0; for (int k = 0; k < pussHearts.Length; k++) pussHearts[k] = Vector4.zero; life.Finished = Pussdone; life.Learnt = p => { yardNext = 0; KeepCats(life); SoundView.Now?.Sounds.Found(); Pusslove(6); Toast("Вот оно, любимое место! " + Purrname(life) + " любит, когда " + Purring.Loves(p.Cat), false, 4); }; life.Minded = () => yardNext = 0; life.Voices = high => SoundView.Now?.Voice("meow", high);
            pussAgain = true; Sit(new Pussview(View)); pussAgain = false; freeBack = back && freeBack; Rig.Sudden();
        }
        static string Purrname(Pusslife life) => PetNames.Name(PetNames.CAT, life.Cat);
        void KeepCats(Pusslife life) { PlayerPrefs.SetString(CATS, life.Book.Saved); PlayerPrefs.Save(); }
        float purrPush; void LeaveCats() { if (!(yard is Pussview y)) return; pussHeld = pussCollar = false; Rig.Scope = null; SoundView.Now?.Purr(0); if (pussAgain) return; y.Life.Finished = y.Life.Learnt = null; y.Life.Minded = null; y.Life.Stop(); }
        void Pussdone(Purring p)
        {
            var life = View.Pusslife; var f = life.Book.Of[p.Cat]; bool more = life.Book.Add(p.Cat, View.Sites.NowSeconds()); KeepCats(life); yardNext = 0; Pusslove(10); string who = Purrname(life); if (more) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Ok();
            Toast(!more ? f.Hearts >= Catbook.MOST ? who + " любит вас всем сердцем" : who + " мурлычет. Новое сердечко появится чуть позже" : f.Hearts == 1 ? who + " теперь ваш друг! Можно надеть ошейник" : f.Hearts == Catbook.MOST ? "Все " + Catbook.MOST + " сердечек! " + who + " любит вас всем сердцем" : who + ": дружба крепче, сердечек " + f.Hearts + " из " + Catbook.MOST, false, 4);
        }
        // hearts rise from its head
        void Pusslove(int n) { for (int k = 0; k < n; k++) pussHearts[pussNext++ % pussHearts.Length] = new Vector4(Time.unscaledTime + k * .11f, Random.value * 2 - 1, .7f + .6f * Random.value, 1); }
        bool Pusstouch(Pusslife life, Vector2 at, bool first) { var r = cam.ScreenPointToRay(new Vector3(at.x, Screen.height - at.y, 0)); return life.Touch(r.origin.x, r.origin.y, -r.origin.z, r.direction.x, r.direction.y, -r.direction.z, Mathf.Clamp(Time.unscaledDeltaTime, .004f, .1f), first); }

        void DrawCat(float u, float left, float right, float top, float bottom)
        {
            var y = (Pussview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u, room = right - 8 * u - s; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; } var p = life.Play; var mine = life.Book.Of[life.Cat];
            if (lays) { if (pussHeld) Pusstouch(life, pussAt, false); string now = y.Says(0); if (now != pussShow) { pussShow = now; yardNext = 0; } SoundView.Now?.Purr((float)p.Purr); if (pussHeld && p.Purr > .05 && Time.unscaledTime > purrPush) { purrPush = Time.unscaledTime + Mathf.Lerp(.17f, .075f, (float)p.Purr); SoundView.Now?.Sounds.Press(Sound.Feel.Cell); }      /* step U1282: one feels it purr */
                if (p.Warm > .35 && pussHeld && Time.unscaledTime > pussBeat) { pussBeat = Time.unscaledTime + 1.5f - .8f * (float)p.Warm; Pusslove(1); } }
            float ky = bottom - s, kw = 168 * u, kx = right - s - 8 * u - kw; bool keys = false; if (mine.Hearts > 0) { if (Key(new Rect(kx, ky, kw, s), "bell", "Ошейник", pussCollar)) { pussCollar = !pussCollar; SoundView.Now?.Sounds.Tap(); } ky -= s + 8 * u; keys = true; } if (life.Lodgers > 1) { if (Key(new Rect(kx, ky, kw, s), "paw", "Другая кошка")) { PlayCat(); return; } keys = true; } if (keys) room -= kw + 8 * u;
            {
                float w = 148 * u, h = 44 * u; var at = new Rect(right - w, top, w, h); GUI.Box(at, GUIContent.none, box); drawn.Add(at); if (e.type == EventType.Repaint) { for (int q = 0; q < Catbook.MOST; q++) Glyph(new Rect(at.x + 12 * u + q * 25 * u, at.y + 6 * u, 20 * u, 20 * u), "heart", false, q < mine.Hearts ? 1 : .22f); Bar(new Rect(at.x + 12 * u, at.yMax - 13 * u, w - 24 * u, 7 * u), (float)(p.St == "smell" ? p.Smelt * .08 : .08 + .92 * p.Share)); }
            }
            float low = bottom; if (pussCollar && mine.Hearts > 0)
            {
                float pad = 9 * u, row = 42 * u, none1 = 44 * u, bw = Mathf.Min(room - left, 2 * pad + none1 + 8 * u + Catbook.DYES * 46 * u), bh = 2 * row + 2 * pad + 6 * u; var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); if (Key(new Rect(bar.x + pad, bar.y + pad, none1, row), "none", "", mine.Dye < 0, true, false, "Без ошейника") && mine.Dye >= 0) { mine.Dye = -1; Chosen(); }
                int hit = Swatches(new Rect(bar.x + pad + none1 + 8 * u, bar.y + pad, bw - 2 * pad - none1 - 8 * u, row), Catbook.DYE, Catbook.DYE[Mathf.Max(0, mine.Dye)], u, mine.Dye >= 0); if (hit >= 0 && (mine.Dye < 0 || Catbook.DYE[mine.Dye] != hit)) { mine.Dye = System.Array.IndexOf(Catbook.DYE, hit); Chosen(); }
                float cw = (bw - 2 * pad - 3 * 6 * u) / 4; for (int k = 0; k < Catbook.CHARMS; k++) if (Button(new Rect(bar.x + pad + k * (cw + 6 * u), bar.y + pad + row + 6 * u, cw, row), PUSSCHARMS[k], mine.Dye >= 0 && mine.Charm == k) && (mine.Dye < 0 || mine.Charm != k)) { mine.Charm = k; if (mine.Dye < 0) mine.Dye = 0; Chosen(); } low = bar.y - 16 * u; void Chosen() { KeepCats(life); SoundView.Now?.Sounds.Cell(); yardNext = 0; }
            }
            if (e.type == EventType.Repaint) { Pusslift(life, u); if (p.Hints && !pussHeld && !pussCollar) Pusshint(life, u); }
            float since = Time.unscaledTime - pussFrom; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } YardWords(u, left, room, low, lays, y.Name(-1), -1);
            if (pussHeld && (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp)) { pussHeld = false; Rig.Scope = null; life.Lift1(); yardNext = 0; return; }
            if (e.type == EventType.MouseDown) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; if (Pusstouch(life, e.mousePosition, true)) { pussHeld = true; pussAt = e.mousePosition; Rig.Scope = NOTURN; yardNext = 0; e.Use(); } } else if (pussHeld && e.type == EventType.MouseDrag) { pussAt = e.mousePosition; e.Use(); }
        }
        void Pusslift(Pusslife life, float u)
        {
            life.Spot(Purring.EAR, out double x, out double hy, out double z); var from = Wallpoint(x, hy + .03, z); life.Spot(Purring.BROW, out x, out _, out z); from.x = Wallpoint(x, hy, z).x; foreach (var h in pussHearts) { float t = Time.unscaledTime - h.x; if (h.w <= 0 || t < 0 || t > 1.7f) continue; float size = 20 * h.z * u * Mathf.Min(1, t * 5); Glyph(new Rect(from.x + h.y * (46 + 26 * t) * u + Mathf.Sin(t * 4 + h.y * 9) * 6 * u - size * .5f, from.y - t * 74 * u - size * .5f, size, size), "heart", false, Mathf.Clamp01((1.7f - t) * 2)); }
        }
        // a light spot: at the nose, then over the brow, and where the cat loves it if one knows that
        void Pusshint(Pusslife life, float u)
        {
            var p = life.Play; float t = Mathf.Repeat(Time.unscaledTime * .55f, 1.4f); if (t > 1) return; int spot = p.St == "smell" ? Purring.NOSE : p.Known ? Purring.LOVES[p.Cat] : Purring.BROW; life.Spot(spot, out double x, out double hy, out double z); var at = Wallpoint(x, hy, z); if (p.St != "smell") at += new Vector2((t - .5f) * 26 * u, (t - .5f) * (spot == Purring.BROW ? -34 : 40) * u);
            var was = GUI.color; float a = Mathf.Sin(Mathf.PI * t); foreach (var (wide, alpha) in new[] { (46f, .22f), (30f, .34f), (15f, .75f) }) { GUI.color = new Color(1, .97f, .84f, alpha * a * was.a); GUI.DrawTexture(new Rect(at.x - wide * u / 2, at.y - wide * u / 2, wide * u, wide * u), Swatch()); } GUI.color = was;
        }
    }
}
