// Step U1250: the yard for rings as a place to visit (Runtime/YardPanel): the player throws against a neighbour (Core/Ringlife). The finger leads the point where the ring comes down, a row of dots shows the first part of its way, and it
// is thrown when the finger is lifted. The score stands on the card below; the best one is kept on the phone (Core/Quoits.Ringbook). Seen from the other sides the neighbours play on and the finger turns the camera.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Ringview : Yardview
    {
        public const int GAME = 0, LOOKERS = 1; public readonly Ringlife Life; readonly Ringbook book; bool comes = true;
        public Ringview(LandView view, Building b)
        {
            At = b; book = view.Ringed; Life = view.Rings[0].At(b) ? view.Rings[0] : view.Rings[1].At(b) ? view.Rings[1] : view.Rings[0].On ? view.Rings[1] : view.Rings[0]; Hint = "Ведите пальцем к столбику и отпустите: кольцо полетит туда"; Times = "TerraMir.Ringtimes"; Names = new[] { "Игра", "Зрители" }; Goes = new[] { "К игре", "К зрителям" }; All = "Вся площадка"; Sides = new[] { .62, .29, .36 }; Tilts = new[] { .40, .76, .30 };
        }
        public override double[] Seen(int k) => k < 0 ? new[] { .0, .32, .05 } : k == GAME ? new[] { .02, .33, .02 } : new[] { .0, .30, -.58 };
        public override float Wide(int k, bool upright) => k < 0 ? upright ? 1.05f : .86f : k == GAME ? upright ? .80f : .60f : upright ? .74f : .50f;
        public override bool Stays(int k) => k == GAME;
        public override double[] Opens(int k) => k < 0 ? null : new[] { -.66, .61, .33, -.08, .78 };      // step U1254: the awning is parted and hangs at the posts on both sides: the neighbour who throws is seen
        public override string Says(int k) { string s = Life.Tells(k == LOOKERS ? 1 : 0); return k != LOOKERS && Life.Mine && Life.Show == "over" && book.Best > 0 ? s + ". Лучший счёт: " + book.Best : s; }
        public override string Name(int k) => k == LOOKERS ? Names[1] : Life.Score();
        public override IEnumerable<Folk.Person> People(int k) { if (k != LOOKERS) for (int q = 1; q >= 0; q--) if (Life.Thrower(q) is Gathering.Actor t && t.H == null) yield return t.F; if (k != GAME) foreach (var a in Life.Actors) if (a.H == null && a.K >= Ringyard.THROWERS && a.St != "way") yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; if (!on) { Life.Quit(); return; } if (!comes) return; comes = false; if (Life.Start(true, At)) Life.Play(true); }
    }

    public sealed partial class EarthTool
    {
        public const string RINGS = "TerraMir.Rings"; bool ringHeld; Vector2 ringAt, ringFrom; double ringX, ringZ; float ringMoved, ringSince, ringBegan; string ringShow = ""; bool ringAimed; Texture2D ringDot;

        // the yard nearest to what the player looks at
        void PlayRings(Building at)
        {
            if (at == null) { float least = 1e9f; foreach (var b in View.Sites.List) { if (b.T != Ringyard.KIND || YardOf(b) == null || View.Lands.Hidden(View.Land.Idx(b.I, b.J))) continue; float d = Vector2.Distance(new Vector2(b.I + 1, b.J + 1), new Vector2(Rig.tx, Rig.tz)); if (d < least) { least = d; at = b; } } } if (at == null) { Toast("Нужна готовая площадка для колец", false, 3); return; } SeeYard(at);
        }
        void SeeRings(Ringview y) { ringHeld = ringAimed = false; ringShow = ""; ringBegan = Time.unscaledTime; Played(Amusements.Do.Rings); y.Sight = Ringview.GAME; y.Life.Ended += RingsOver; }
        void LeaveRings() { if (!(yard is Ringview y)) return; y.Life.Ended -= RingsOver; ringHeld = false; Rig.Scope = null; if (ringDot != null) Destroy(ringDot); ringDot = null; }
        void RingsOver(int mine, int theirs) { bool best = View.Ringed.Note(mine, theirs); PlayerPrefs.SetString(RINGS, View.Ringed.Saved); PlayerPrefs.Save(); yardNext = 0; if (mine > theirs) SoundView.Now?.Sounds.Fanfare(); else SoundView.Now?.Sounds.Done(); if (best && View.Ringed.Played > 1) Toast("Новый лучший счёт: " + mine, false, 4); }

        // the finger, the dots, the key for another game. True: something was pressed
        bool DrawRings(float u, float left, float right, float top, Rect again)
        {
            var life = ((Ringview)yard).Life; bool plays = life.Mine && yard.Sight == Ringview.GAME; if (Event.current.type == EventType.Layout) { string now = life.Show + life.Match.Turn + life.Lately + (life.Ring != null ? life.Ring.St : ""); if (now != ringShow) { ringShow = now; yardNext = 0; } if (plays) Rig.Scope ??= NOTURN; else if (Rig.Scope == NOTURN) Rig.Scope = null; if (!plays) ringHeld = false; }
            if (life.Both && (!life.Mine || life.Show == "over") && Key(again, "again", life.Mine || life.Games > 0 ? "Ещё раз" : "Сыграть", true)) { ringHeld = false; if (yard.Sight != Ringview.GAME) YardStep(Ringview.GAME); life.Play(); yardNext = 0; SoundView.Now?.Sounds.Tap(); return true; }
            if (plays) { Ringing(life, u); if (life.Aims && Event.current.type == EventType.Repaint) Ringdots(life, u); } float since = Time.unscaledTime - ringBegan; if (since < UNVEILS && Event.current.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; } return false;
        }
        static readonly System.Action<Vector2> NOTURN = _ => { };
        Vector2 Ringpoint(double x, double y, double z) { var o = Evening.Origin(View.Land, yard.At.I, yard.At.J); var p = cam.WorldToScreenPoint(LandView.ToWorld(o[0] + x, o[1] + y, o[2] + z)); return new Vector2(p.x, Screen.height - p.y); }
        // the point where the ring comes down goes with the finger
        void Ringled(Ringlife life, Vector2 to)
        {
            const double E = .1; var p0 = Ringpoint(0, Ringyard.TOP, -.2); var px = Ringpoint(E, Ringyard.TOP, -.2) - p0; var pz = Ringpoint(0, Ringyard.TOP, -.2 + E) - p0; var d = to - ringFrom; float det = px.x * pz.y - px.y * pz.x; if (Mathf.Abs(det) < 1e-3f) return; double a = (d.x * pz.y - d.y * pz.x) / det * E, b = (px.x * d.y - px.y * d.x) / det * E; life.Aim(ringX + a, ringZ + b);
        }
        void Ringing(Ringlife life, float u)
        {
            var e = Event.current; if (e.type == EventType.MouseDown && !ringHeld) { foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; ringHeld = true; ringAimed = false; ringAt = e.mousePosition; e.Use(); }
            if (!ringHeld) return; if (!ringAimed && life.Aims) { ringAimed = true; ringFrom = ringAt; ringX = life.Tox; ringZ = life.Toz; ringMoved = 0; ringSince = Time.unscaledTime; } if (e.type == EventType.MouseDrag) { ringMoved += (e.mousePosition - ringAt).magnitude; ringAt = e.mousePosition; if (ringAimed) Ringled(life, ringAt); e.Use(); return; }
            if (e.type == EventType.MouseUp || e.rawType == EventType.MouseUp) { ringHeld = false; if (ringAimed && life.Aims && ringMoved > 10 * u) { life.Fire(); yardNext = 0; } ringAimed = false; }
        }
        // the first part of the way: where it ends one has to guess
        void Ringdots(Ringlife life, float u)
        {
            if (ringDot == null) { const int N = 32; var px = new Color32[N * N]; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float r = Mathf.Sqrt((i + .5f - N * .5f) * (i + .5f - N * .5f) + (j + .5f - N * .5f) * (j + .5f - N * .5f)); px[j * N + i] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(N * .5f - 1 - r))); } ringDot = new Texture2D(N, N, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave }; ringDot.SetPixels32(px); ringDot.Apply(false, true); }
            var was = GUI.color; const int DOTS = 11; double run = Time.unscaledTime * .9 % 1, most = Quoit.FLIES * .68; for (int k = 0; k < DOTS; k++)
            {
                double q = (k + run) / DOTS; var at = life.Path(q * most); if (at == null) break; var p = Ringpoint(at[0], at[1], at[2]); float s = Mathf.Lerp(11, 6, (float)q) * u, a = Mathf.Clamp01((float)((1 - q) * 3.2)) * Mathf.Clamp01((float)(q * 9)); GUI.color = new Color(.10f, .25f, .27f, .55f * a); GUI.DrawTexture(new Rect(p.x - s * .5f - 1.2f * u, p.y - s * .5f - .6f * u, s + 2.4f * u, s + 2.4f * u), ringDot); GUI.color = new Color(1, .97f, .88f, a); GUI.DrawTexture(new Rect(p.x - s * .5f, p.y - s * .5f, s, s), ringDot);
            }
            GUI.color = was;
        }
    }
}
