// Step U1249: the storytellers' court as a place to visit (Runtime/YardPanel): a neighbour tells a fable with wooden figures over the painted screen (Core/Fablelife), and every line of it stands on the card below. A touch on the
// card goes on to the next line; «Сказки» opens the list of all ten, where those heard to the end have a star (Core/Fables.Heard, kept on the phone).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Fableview : Yardview
    {
        public const int STAGE = 0, SEATS = 1; public readonly Fablelife Life; bool comes = true;
        public Fableview(LandView view, Building b)
        {
            At = b; Life = view.Fables[0].At(b) ? view.Fables[0] : view.Fables[1].At(b) ? view.Fables[1] : view.Fables[0].On ? view.Fables[1] : view.Fables[0]; Hint = "Коснитесь карточки со словами, чтобы сказка шла дальше"; Times = "TerraMir.Fabletimes"; Names = new[] { "Сцена", "Зрители" }; Goes = new[] { "К сцене", "К зрителям" }; All = "Весь двор"; Sides = new[] { .16, .10, 2.55 }; Tilts = new[] { .36, .12, .34 };
        }
        public override double[] Seen(int k) => k < 0 ? new[] { -.02, .34, .02 } : k == STAGE ? new[] { Fableyard.MIDU, Fableyard.TOP + .055, Fableyard.SCREENW } : new[] { .0, .33, .36 };
        public override float Wide(int k, bool upright) => k < 0 ? upright ? 1.0f : .80f : k == STAGE ? upright ? .42f : .30f : upright ? .80f : .56f;
        public override bool Stays(int k) => k == STAGE;
        public override string Says(int k) => Life.Tells(k == SEATS ? 1 : 0);
        public override string Name(int k) => k == SEATS ? Names[1] : Life.Show is "tell" or "bow" ? "«" + Life.Name + "»" : Construction.DisplayName(At);
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) if (a.H == null && a.St != "way" && (k < 0 || a.Host == (k == STAGE))) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; if (!on || !comes) return; comes = false; Life.Start(true, At); }
    }

    public sealed partial class EarthTool
    {
        public const string FABLES = "TerraMir.Fables"; bool fableList; int fableLine = -2, fableTold = -1; float fableFrom; Rect fableCard; string fableShow = ""; Pictures fablePics; Material fablePaint; Mesh fableLast;

        // the court nearest to what the player looks at
        Building Fablecourt(Building at) { if (at != null) return at; Building best = null; float least = 1e9f; foreach (var b in View.Sites.List) { if (b.T != Fableyard.KIND || YardOf(b) == null || View.Lands.Hidden(View.Land.Idx(b.I, b.J))) continue; float d = Vector2.Distance(new Vector2(b.I + 1, b.J + 1), new Vector2(Rig.tx, Rig.tz)); if (d < least) { least = d; best = b; } } return best; }
        void HearFable(Building at) { var b = Fablecourt(at); if (b == null) { Toast("Нужен готовый двор сказителей", false, 3); return; } SeeYard(b); }

        void SeeFables(Fableview y) { fableList = false; fableLine = -2; fableTold = y.Life.Told; fableFrom = Time.unscaledTime; fableCard = default; Played(Amusements.Do.Tale); y.Life.Chooses = View.Heard.Next; y.Sight = Fableview.STAGE; }
        void LeaveFables() { fableList = false; fablePics?.Destroy(); fablePics = null; if (fablePaint != null) Destroy(fablePaint); fablePaint = null; if (fableLast != null) Destroy(fableLast); fableLast = null; }
        void Heardnow(int tale) { if (!View.Heard.Note(tale)) return; PlayerPrefs.SetString(FABLES, View.Heard.Saved); PlayerPrefs.Save(); SoundView.Now?.Sounds.Found(); if (View.Heard.Count == Fables.ALL.Length) Toast("Все " + Fables.ALL.Length + " сказок услышаны. Любую можно попросить снова", false, 5); }

        // over the keys of the yard: the list of the fables. True: something was pressed
        bool DrawFables(u_ q)
        {
            float u = q.U; var life = ((Fableview)yard).Life; if (Event.current.type == EventType.Layout) { fablePics?.Update(); int line = life.Show == "tell" ? life.Play.Line : -1; if (line != fableLine || life.Show != fableShow) { fableLine = line; fableShow = life.Show; yardNext = 0; } if (life.Told != fableTold) { if (life.Told > fableTold) Heardnow(life.Tale); fableTold = life.Told; } }
            if (Key(q.At, "book", "Сказки · " + View.Heard.Count + " из " + Fables.ALL.Length, fableList)) { fableList = !fableList; SoundView.Now?.Sounds.Tap(); return true; } if (fableList && DrawTales(q, life)) return true;
            if (!fableList && life.Ready && fableCard.width > 0 && GUI.Button(fableCard, GUIContent.none, GUIStyle.none)) { life.Skip(); yardNext = 0; SoundView.Now?.Sounds.Tap(); return true; } float now = Time.unscaledTime - fableFrom; if (now < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - now / UNVEILS); GUI.color = was; } return false;
        }
        readonly struct u_ { public readonly float U, Left, Right, Top; public readonly Rect At; public u_(float u, float left, float right, float top, Rect at) { U = u; Left = left; Right = right; Top = top; At = at; } }
        bool DrawTales(u_ q, Fablelife life)
        {
            float u = q.U, pad = 10 * u, gap = 6 * u, cw = Mathf.Min(252 * u, (q.Right - q.Left - 2 * pad - gap) * .5f), ch = 46 * u, w = 2 * cw + gap + 2 * pad; int all = Fables.ALL.Length; float h = (all + 1) / 2 * (ch + gap) - gap + 2 * pad; var bar = new Rect(q.Right - w, q.Top, w, h); drawn.Add(bar); IslandUI.Lay(bar, box); JournalStyles(u);
            fablePics ??= new Pictures(key => { if (fablePaint == null) fablePaint = Pictures.Paint(null, false); if (fableLast != null) Destroy(fableLast); fableLast = HeadlandArt.Shape(key, QualitySettings.activeColorSpace == ColorSpace.Gamma, (v, n, c, t) => Herds.Cutface(int.Parse(key), v, n, c, t)); return (fableLast, fablePaint); }, 0, 6, 128, false);
            for (int k = 0; k < all; k++)
            {
                var t = Fables.ALL[k]; var at = new Rect(bar.x + pad + k % 2 * (cw + gap), bar.y + pad + k / 2 * (ch + gap), cw, ch); bool mine = life.Tale == k && (life.Show is "tell" or "bow"), has = View.Heard.Has(k); if (GUI.Button(at, GUIContent.none, mine ? btnOn : btn)) { life.Ask(k); fableList = false; yardNext = 0; SoundView.Now?.Sounds.Tap(); return true; } if (Event.current.type != EventType.Repaint) continue;
                float s = 38 * u; var pic = fablePics.Get(t.Cover.ToString()); if (pic != null) GUI.DrawTexture(new Rect(at.x + 6 * u, at.y + (ch - s) * .5f, s, s), pic, ScaleMode.ScaleToFit, true); float x = at.x + 50 * u, tw = cw - 58 * u - (has ? 22 * u : 0); var c0 = rowText.normal.textColor; rowText.normal.textColor = mine ? Color.white : IslandUI.Ink; int f0 = Lettering.Fit(rowText, t.Name, tw); GUI.Label(new Rect(x, at.y + (ch - 24 * u) * .5f, tw, 24 * u), t.Name, rowText); rowText.fontSize = f0; rowText.normal.textColor = c0; if (has) Glyph(new Rect(at.xMax - 28 * u, at.y + (ch - 20 * u) * .5f, 20 * u, 20 * u), "news", mine);
            }
            return false;
        }
    }
}
