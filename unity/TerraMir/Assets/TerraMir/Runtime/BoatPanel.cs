// Step U1256: «Ваша лодка» on the card of the pier and of the boat station, on the page «Занятия», or with a touch on the boat itself (Core/Boatberth, Core/Ownboat). One looks at it from over the water; three keys lead to the sail, to
// the side and to the name, and by each of them lies what there is to choose. The old sail comes down and the new one goes up. Nothing is paid for it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Boatview : Yardview
    {
        public const int SAIL = 0, SIDE = 1, NAME = 2, PROW = 3; readonly LandView view; readonly Boatberth b; readonly double side;
        public Boatview(LandView view)
        {
            this.view = view; b = view.Boatberth; At = b.Quay; Times = "TerraMir.Boatlook"; Hint = "Выберите парус, цвет борта и имя"; Names = new[] { "Парус", "Борт", "Имя на борту", "Фигура" }; Goes = new[] { "К парусу", "К борту", "К имени", "К фигуре" }; All = "Вся лодка"; side = System.Math.Abs(b.Side) < 1e-3 ? 1e-3 : b.Side;
            Sides = new[] { side + .22, side - .10, side - .12, side - .30, side + .50 }; Tilts = new[] { .16, .05, .14, .10, .12 };
        }
        public override double Front(int k) => side;
        public override double[] Opens(int k) { var o = Evening.Origin(view.Land, At.I, At.J); double x = b.Bx - o[0], z = b.Bz - o[2]; return new[] { x - 1.4, 2.9, z - 1.4, x + 1.4, z + 1.4 }; }
        public override double[] Seen(int k)
        {
            var o = Evening.Origin(view.Land, At.I, At.J); double[] p; if (k == SAIL) p = b.Of(0, Ownboat.LOW + .40, Skiffs.FERRYMAST - .30); else if (k == SIDE) p = b.Of(.1, .17, .06); else if (k == NAME) { var m = Ownboat.Boardmiddle(1); p = b.Of(m[0], m[1] + .010, m[2]); } else if (k == PROW) p = b.Of(0, .40, 1.02); else p = b.Of(0, .72, .02); double right = ASIDE[k + 1], low = UNDER[k + 1]; return new[] { p[0] - o[0] - right * System.Math.Cos(side), p[1] - o[1] - low, p[2] - o[2] + right * System.Math.Sin(side) };
        }
        static readonly double[] ASIDE = { .15, .60, .22, .14, .14 }, UNDER = { .08, .26, .12, .070, .215 };      // the keys and the panel lie to the left and below: the boat stands so far beside them
        public override double Nearest => .78;
        public override float Wide(int k, bool upright) => k == SAIL ? .92f : k == SIDE ? .90f : k == NAME ? .07f : k == PROW ? .34f : 1.45f;
        public override string Says(int k) { var c = b.Craft; return k == SAIL ? Ownboat.CLOTHS[c.Hue].Name + " парус. " + Ownboat.MOTIFS[c.Motif] : k == SIDE ? Ownboat.SIDES[c.Hull].Name + " борт" : k == NAME ? "До " + Ownboat.LONGEST + " букв, видно с берега" : k == PROW ? view.Freesail.Hoards.Found == 0 ? "Фигуры лежат в кладах на берегах. Ищите крестики на морской карте" : c.Prow < 0 ? "Найдено " + view.Freesail.Hoards.Found + " из " + Figureheads.Count + ". Выберите фигуру" : "«" + Figureheads.NAMES[c.Prow] + "». Найдено " + view.Freesail.Hoards.Found + " из " + Figureheads.Count : "На ней приплывают новосёлы и ходят на прогулку"; }
        public override string Name(int k) => "Лодка " + b.Craft.Called;
        public override IEnumerable<Folk.Person> People(int k) { yield break; }
        public override void Watched(bool on) { b.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        public const string BOAT = "TerraMir.Boat"; internal static Boatcloth Boatcloths; string boatName = ""; int[] boatDyes, boatSides; static readonly int[] BOATKEYS = { 3, 2, 1, 0 }; Toyshelf prowShelf; string[] prowKeys;

        void PlayBoat()
        {
            var b = View.Boatberth; if (b == null || b.Quay == null) { Toast("Лодке пока негде встать на якорь", false, 3); return; } SoundView.Now?.Sounds.Tap(); ClosePlace(); selB = null; View.Picked = null; View.PickedKid = null; Sit(new Boatview(View)); if (!(yard is Boatview)) return; Played(Amusements.Do.Boat); boatName = b.Craft.Name; Boatcloths ??= new Boatcloth();
        }
        void LeaveBoat() { if (!(yard is Boatview)) return; KeepBoat(); Boatcloths?.Forget(); prowShelf?.Destroy(); prowShelf = null; }
        void KeepBoat() { var c = View.Ownboat; if (!c.Own) return; PlayerPrefs.SetString(BOAT, c.Saved); PlayerPrefs.Save(); }
        void Chosen() { View.Ownboat.Own = true; View.Boatberth.Rock(); yardNext = 0; SoundView.Now?.Sounds.Tap(); }
        // a touch on the boat as it lies at anchor
        bool TouchBoat(Vector2 screen)
        {
            var b = View.Boatberth; if (b == null || !b.Here || View.Lands.Hidden(View.Land.Idx((int)b.Px, (int)b.Pz))) return false; float best = 30 * U * 30 * U; for (int k = 0; k < 4; k++) { var p = k == 0 ? b.Of(0, .1, 0) : k == 1 ? b.Of(0, .15, .5) : k == 2 ? b.Of(0, .15, -.5) : b.Of(0, .95, .15); if (Offscreen(screen, p[0], p[1], p[2]) < best) { PlayBoat(); return true; } } return false;
        }

        void DrawBoat(float u, float left, float right, float top, float bottom)
        {
            var b = View.Boatberth; bool lays = Event.current.type == EventType.Layout; if (b == null || b.Quay != yard.At || !View.Sites.List.Contains(yard.At)) { if (lays) EndYard(); return; } if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; }
            float s = 44 * u, w = 150 * u, gap = 8 * u, x = right - w, y = bottom - s; int at = yard.Sight; foreach (int k in BOATKEYS) { if (Key(new Rect(x, y, w, s), k == Boatview.SAIL ? "boat" : k == Boatview.SIDE ? "brush" : k == Boatview.PROW ? "swan" : "plate", k == 2 ? "Имя" : yard.Names[k], at == k)) { YardStep(at == k ? -1 : k); boatName = b.Craft.Name; return; } y -= s + gap; }
            if (Key(new Rect(x, y, w, s), "race", "Регата")) { PlayRegatta(); return; } y -= s + gap; if (Key(new Rect(x, y, w, s), "chart", "В плавание")) { PlayFreesail(); return; } if (Key(new Rect(x - gap - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } float most = x - 2 * gap - s; YardWords(u, left, most, bottom, lays, yard.Name(at), at); if (at >= 0) DrawBoatpaint(b.Craft, at, u, left, most, bottom - 66 * u);
        }
        // what there is to choose: cloth and picture, the colour of the side, the name
        void DrawBoatpaint(Ownboat c, int at, float u, float left, float right, float bottom)
        {
            float pad = 8 * u, gap = 5 * u, row = 40 * u; Boatcloths ??= new Boatcloth(); if (at == Boatview.SAIL)
            {
                int n = Ownboat.MOTIFS.Length; float cell = Mathf.Min(56 * u, (right - left - 2 * pad - (n - 1) * gap) / n), high = cell * 1.06f, bw = 2 * pad + n * cell + (n - 1) * gap, bh = 2 * pad + row + gap + high; var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box);
                boatDyes ??= System.Array.ConvertAll(Ownboat.CLOTHS, d => d.A); int hit = Swatches(new Rect(bar.x + pad, bar.y + pad, bw - 2 * pad, row), boatDyes, boatDyes[c.Hue], u); if (hit >= 0 && boatDyes[c.Hue] != hit) { c.Hue = System.Array.IndexOf(boatDyes, hit); Chosen(); }
                for (int m = 0; m < n; m++) { var r = new Rect(bar.x + pad + m * (cell + gap), bar.y + pad + row + gap, cell, high); if (GUI.Button(r, new GUIContent("", Ownboat.MOTIFS[m]), m == c.Motif ? btnOn : btn) && m != c.Motif) { c.Motif = m; Chosen(); } GUI.DrawTexture(new Rect(r.x + 5 * u, r.y + 5 * u, cell - 10 * u, high - 10 * u), Boatcloths.Small(c.Hue, m), ScaleMode.ScaleToFit, true); }
            }
            else if (at == Boatview.SIDE)
            {
                boatSides ??= System.Array.ConvertAll(Ownboat.SIDES, d => d.Top); float bw = 2 * pad + boatSides.Length * 46 * u; var bar = new Rect(left, bottom - row - 2 * pad, bw, row + 2 * pad); drawn.Add(bar); IslandUI.Lay(bar, box); int hit = Swatches(new Rect(bar.x + pad, bar.y + pad, bw - 2 * pad, row), boatSides, boatSides[c.Hull], u); if (hit >= 0 && boatSides[c.Hull] != hit) { c.Hull = System.Array.IndexOf(boatSides, hit); Chosen(); }
            }
            else if (at == Boatview.PROW)
            {
                prowShelf ??= new Toyshelf(-58, 10); prowShelf.Update(); prowKeys ??= System.Array.ConvertAll(Figureheads.NAMES, q => Figureheads.Model(System.Array.IndexOf(Figureheads.NAMES, q))); int n = Figureheads.Count + 1; float cell = Mathf.Min(62 * u, (right - left - 2 * pad - (n - 1) * gap) / n), high = cell * 1.1f, bw = 2 * pad + n * cell + (n - 1) * gap, bh = 2 * pad + high; var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box);
                for (int m = -1; m < n - 1; m++)
                {
                    var r = new Rect(bar.x + pad + (m + 1) * (cell + gap), bar.y + pad, cell, high); bool has = m < 0 || View.Freesail.Hoards.Has(m); if (GUI.Button(r, new GUIContent("", m < 0 ? "Без фигуры" : has ? Figureheads.NAMES[m] : "Ещё не найдена"), m == c.Prow ? btnOn : btn) && m != c.Prow) { if (has) { c.Prow = m; Chosen(); } else Toast("Эта фигура ещё лежит в сундуке на берегу", false, 3); }
                    var pic = new Rect(r.x + 4 * u, r.y + 4 * u, cell - 8 * u, high - 8 * u); float g = 24 * u; if (m < 0) Glyph(new Rect(r.center.x - g * .5f, r.center.y - g * .5f, g, g), "none"); else if (!has) { var was = GUI.color; GUI.color = new Color(1, 1, 1, .45f); Glyph(new Rect(r.center.x - g * .5f, r.center.y - g * .5f, g, g), "chest"); GUI.color = was; } else if (prowShelf.Of(prowKeys[m]) is Texture tex) GUI.DrawTexture(pic, tex, ScaleMode.ScaleToFit, true);
                }
            }
            else
            {
                if (dressField == null || dressField.fontSize != btn.fontSize) dressField = new GUIStyle(GUI.skin.textField) { fontSize = btn.fontSize, alignment = TextAnchor.MiddleLeft }; float tw = 176 * u, kw = 148 * u, bw = Mathf.Min(right - left, 2 * pad + tw + gap + kw); var bar = new Rect(left, bottom - row - 2 * pad, bw, row + 2 * pad); drawn.Add(bar); IslandUI.Lay(bar, box); string was = boatName; boatName = GUI.TextField(new Rect(bar.x + pad, bar.y + pad, bw - 2 * pad - gap - kw, row), boatName, Ownboat.LONGEST, dressField);
                if (Key(new Rect(bar.xMax - pad - kw, bar.y + pad, kw, row), "dice", "Другое имя")) { boatName = c.Name = Ownboat.Another(c.Name, () => Random.value * .9999f); Chosen(); } else if (was != boatName && Ownboat.Clean(boatName) is string given && given != "" && given != c.Name) { c.Name = given; c.Own = true; yardNext = 0; }
            }
        }
    }
}
