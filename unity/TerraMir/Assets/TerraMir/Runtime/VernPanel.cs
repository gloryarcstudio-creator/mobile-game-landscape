// Step U1287: the neighbours look at a picture of the player's on its easel (Core/Vernissage): a touch takes the cloth off, then they say what they think of it, one after the other; whoever is touched says something else.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class Vernview : Yardview
    {
        public readonly Vernissage Life; readonly double[] at; readonly double turn;
        public Vernview(LandView view)
        {
            Life = view.Vernissage; At = new Building { T = "", I = Life.Cell % view.Land.W, J = Life.Cell / view.Land.W, Done = true }; Hint = ""; Times = "TerraMir.Verntimes"; Names = Goes = new string[0]; All = ""; var o = Evening.Origin(view.Land, At.I, At.J); Life.Middle(out double x, out double y, out double z, out double t); turn = System.Math.Abs(t) < 1e-3 ? 1e-3 : t; at = new[] { x - o[0], y - o[1], z - o[2] };
            double far = Company.Far(Wide(-1, false)), best = -1, lean = 0; foreach (double a in new[] { 0, .16, -.16, .32, -.32 }) { double s = turn + a, open = view.Open(x, y + .05, z, System.Math.Sin(s) * System.Math.Cos(Vernissage.UP), System.Math.Sin(Vernissage.UP), System.Math.Cos(s) * System.Math.Cos(Vernissage.UP), far) - System.Math.Abs(a) * .1; if (open > best + .02) { best = open; lean = a; } } Sides = new[] { turn + lean }; Tilts = new[] { Vernissage.UP };
        }
        public override double Front(int k) => turn; public override bool Stays(int k) => true; public override double Nearest => .9;
        public override double[] Seen(int k) => at; public override float Wide(int k, bool upright) => upright ? .74f : .47f;
        public override string Name(int k) => "«" + Sketches.NAMES[Life.Sheet] + "»";
        public override string Says(int k) => Life.Veiled ? "Соседи собрались. Снимите покрывало!" : Life.Over ? "Всем понравилось. Коснитесь соседа, он скажет ещё." : Life.Heard == 0 ? "Ах!" : "Высказались: " + Life.Heard + " из " + Life.Actors.Count;
        public override IEnumerable<Folk.Person> People(int k) { foreach (var a in Life.Actors) if (a.H == null) yield return a.F; }
        public override void Watched(bool on) { Life.Watched = on; }
    }

    public sealed partial class EarthTool
    {
        float vernFrom, vernU, vernSince; GUIStyle vernCaps, vernText; string vernLine = "";

        // the neighbours are called to the easel on this cell
        void PlayShow(int cell)
        {
            var life = View.Vernissage; var p = Book1.At(cell); if (life == null || p == null) return; var sheet = new Watercolour(p.Sheet, 160).Painted(Watercolour.Read(p.Deeds)); View.Decor.Pose(cell, out double x, out double y, out double z, out double turn);
            if (!life.Start(cell, x, y, z, turn, p.Sheet, Artbook.Says(sheet.Most(), p.Sheet, p.Id * 7 + Daynumber()))) { Toast("Все сейчас заняты. Загляните чуть позже", false, 3); return; }
            life.Greet = a => SoundView.Now?.Greet(a.H != null ? a.H.K : View.Folk.People.IndexOf(a.F), a.H != null); SoundView.Now?.Sounds.Tap(); ClosePlace(); selB = null; View.Picked = null; View.PickedKid = null; vernFrom = vernSince = Time.unscaledTime; vernLine = ""; Sit(new Vernview(View)); Rig.Sudden();
        }
        void LeaveShow() { if (yard is Vernview y) y.Life.Stop(); }
        void Vernstyles(float u) { if (vernCaps != null && vernU == u) return; vernU = u; CardStyles(u); vernCaps = new GUIStyle(bcardNote) { fontSize = Mathf.RoundToInt(10.5f * u), wordWrap = false, alignment = TextAnchor.MiddleLeft }; vernText = new GUIStyle(bcardLine) { fontSize = Mathf.RoundToInt(15 * u), wordWrap = true, alignment = TextAnchor.UpperLeft }; }

        void DrawShow(float u, float left, float right, float top, float bottom)
        {
            var y = (Vernview)yard; var life = y.Life; var e = Event.current; bool lays = e.type == EventType.Layout; Vernstyles(u); if (Key(new Rect(left, top, 128 * u, 38 * u), "home", "Закончить")) { EndYard(); return; } float s = 44 * u; if (Key(new Rect(right - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (!life.On) { if (lays) EndYard(); return; }
            float since = Time.unscaledTime - vernFrom, x = right - s - 8 * u; if (since < UNVEILS && e.type == EventType.Repaint) { var was = GUI.color; Veil(1 - since / UNVEILS); GUI.color = was; }
            if (life.Veiled) { float w = 196 * u; x -= w; if (Key(new Rect(x, bottom - s, w, s), "up", "Снять покрывало", true)) { life.Unveil(); yardNext = 0; return; } }
            else if (life.Over) { float w = 132 * u; x -= w; if (Key(new Rect(x, bottom - s, w, s), "gift", "Подарить")) { var p = Book1.At(life.Cell); EndYard(); if (p != null) { PlayArt(p.Cell); ArtShow(p); ArtGive(p); } return; } }
            else if (life.Heard > 0) { float w = 118 * u; x -= w; if (Key(new Rect(x, bottom - s, w, s), "next", "Дальше")) { life.Next(); yardNext = 0; return; } }
            YardWords(u, left, x - 8 * u, bottom, lays, y.Name(-1), -1); if (life.Line != vernLine) { vernLine = life.Line; vernSince = Time.unscaledTime; yardNext = 0; } if (life.Who != null && life.Line != "") Vernwords(u, left, right, top, life.Who, life.Line);
            if (e.type == EventType.MouseDown)
            {
                foreach (var r in drawn) if (r.Contains(e.mousePosition)) return; var ray = cam.ScreenPointToRay(new Vector3(e.mousePosition.x, Screen.height - e.mousePosition.y, 0)); if (life.Veiled) { if (life.Covers(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z)) { life.Unveil(); yardNext = 0; e.Use(); } return; }
                if (life.Ask(life.Touch(ray.origin.x, ray.origin.y, -ray.origin.z, ray.direction.x, ray.direction.y, -ray.direction.z))) { yardNext = 0; e.Use(); }
            }
        }
        // the words of who speaks, over its head
        void Vernwords(float u, float left, float right, float top, Gathering.Actor a, string line)
        {
            if (Event.current.type != EventType.Repaint) return; Gathering.Drawn(a, out double ax, out double ay, out double az); var at = Wallpoint(ax, ay + (a.H != null ? .40 : .64), az); string name = (a.H != null ? Doings.KidName(a.H.K) : Folk.Name(View.Folk.People.IndexOf(a.F))).ToUpper(); var words = new GUIContent(line);
            float pad = 11 * u, tw = Mathf.Min(250 * u, vernText.CalcSize(words).x + 3 * u); tw = Mathf.Max(Lettering.Even(vernText, line, tw), vernCaps.CalcSize(new GUIContent(name)).x + 2 * u); float th = vernText.CalcHeight(words, tw), w = tw + 2 * pad, h = th + 15 * u + 2 * pad - 4 * u, come = Mathf.Clamp01((Time.unscaledTime - vernSince) / .22f); come = 1 - (1 - come) * (1 - come);
            var r = new Rect(Mathf.Clamp(at.x - w / 2, left, right - w), Mathf.Max(top + 44 * u, at.y - h - 24 * u) + (1 - come) * 10 * u, w, h); var was = GUI.color; GUI.color = new Color(was.r, was.g, was.b, was.a * come); IslandUI.Lay(r, box); foreach (var (size, off) in new[] { (9f, 3f), (5.5f, 16f) }) { float d = size * u, px = Mathf.Lerp(Mathf.Clamp(at.x, r.x + 24 * u, r.xMax - 24 * u), at.x, off / 20), py = r.yMax + off * u; if (py > at.y + 14 * u) continue; GUI.color = new Color(.52f, .33f, .17f, was.a * come); GUI.DrawTexture(new Rect(px - d / 2 - 1.5f * u, py - 1.5f * u, d + 3 * u, d + 3 * u), Racedot, ScaleMode.StretchToFill, true); GUI.color = new Color(.99f, .96f, .88f, was.a * come); GUI.DrawTexture(new Rect(px - d / 2, py, d, d), Racedot, ScaleMode.StretchToFill, true); GUI.color = new Color(was.r, was.g, was.b, was.a * come); }
            GUI.Label(new Rect(r.x + pad, r.y + pad - 3 * u, tw, 14 * u), name, vernCaps); GUI.Label(new Rect(r.x + pad, r.y + pad + 12 * u, tw + 2 * u, th + 2 * u), words, vernText); GUI.color = was;
        }
    }
}
