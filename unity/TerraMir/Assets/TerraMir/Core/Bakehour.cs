// Step U1242: an hour in the bakery, begun with «Испечь» beside the look into it. The finger kneads the dough and the baker's hands go with it; then it rises and is made into a loaf, a pie or a kalach, and the finger puts ornaments on it
// (Core/Ownbread). It goes into the oven on the peel and turns brown while one looks on; whenever one likes it is taken out. Nothing can be spoilt: too early it is soft, too late it is crisp. The last dozen is kept.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Bakehour
    {
        public enum Stage { Off, Knead, Deck, Oven, Done }
        public const int KEPT = 12; public const double NEEDS = 1.25, RISES = 1.15, SLIDES = 1.7, LEAVES = 1.5, BAKES = 15, LATEST = 1.36, EARLIEST = .16;      // how far the finger goes until the dough is ready; how long it rises, goes in and comes out; how long it bakes until it is brown; when the baker takes it out by themselves
        public Stage St { get; private set; } = Stage.Off; public Building At { get; private set; } public Ownbread Now { get; private set; } public readonly List<Ownbread> Made = new List<Ownbread>(); public int Ever;
        public double Since { get; private set; } public double Kneaded { get; private set; } public double Press { get; private set; } public double Way { get; private set; } public double Turned { get; private set; }      // Press: how flat the dough is under the finger, Way: along which line, Turned: how far the hands have gone
        public Ownbread.Bit Bit = Ownbread.Bit.Leaf; public Ownbread.Round Held { get; private set; } public int Shape { get; private set; }      // Held: the round under the finger; Shape: goes up with every change of what lies on it
        public double Slide { get; private set; } public bool Leaves { get; private set; } public bool Late { get; private set; }
        public bool On => St != Stage.Off; public bool Slides => St == Stage.Oven && (Leaves || Since < SLIDES + .2);
        static double Ease(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }

        public void Begin(Building b) { At = b; Fresh(); }
        void Fresh() { Now = new Ownbread { Kind = Made.Count == 0 ? Ownbread.Base.Loaf : (Ownbread.Base)(((int)Made[Made.Count - 1].Kind + 1) % Ownbread.BASES) }; Kneaded = Press = Slide = 0; Held = null; Leaves = Late = false; Shape++; Go(Stage.Knead); }
        void Go(Stage s) { St = s; Since = 0; }
        void Keep() { Now.Nth = Ever++; Made.Add(Now); while (Made.Count > KEPT) Made.RemoveAt(0); }
        // what is in the oven when one goes is taken out by the baker
        public void End() { if (St == Stage.Oven) { Now.Baked = Math.Max(Now.Baked, 1); Keep(); } Now = null; Held = null; At = null; St = Stage.Off; }

        // the finger over the dough, so far to the right and to the front
        public void Stroke(double du, double dw)
        {
            if (St != Stage.Knead) return; double l = Math.Sqrt(du * du + dw * dw); if (l < 1e-6) return; l = Math.Min(l, .05); Kneaded = Math.Min(1, Kneaded + l / NEEDS); Turned += l * 26; Press = Math.Min(1, Press + l * 14); double way = Math.Atan2(du, dw), off = way - Way; while (off > Math.PI / 2) off -= Math.PI; while (off < -Math.PI / 2) off += Math.PI; Way += off * Math.Min(1, l * 30); if (Kneaded >= 1) Go(Stage.Deck);
        }
        // how large the loaf is while it rises from the dough: 0 … 1, a little more on the way
        public double Risen { get { if (St != Stage.Deck) return 1; double t = Math.Min(1, Since / RISES); return 1 + 2.2 * Math.Pow(t - 1, 3) + 1.2 * Math.Pow(t - 1, 2); } }
        public void Base(Ownbread.Base kind)
        {
            if (St != Stage.Deck || kind == Now.Kind) return; var was = Now.Rounds.ToList(); Now.Kind = kind; Now.Rounds.Clear(); foreach (var o in was) { if (Math.Abs(Ownbread.Within(kind, o.R) - o.R) < .008) Now.Put(Now.Laid(o.What, o.R, o.A)); } Shape++;
        }
        public bool Full => Now != null && Now.Rounds.Count >= Ownbread.MOST;
        public void Touch(double r, double a) { if (St != Stage.Deck || Full && Held == null) return; Held = Now.Laid(Bit, r, a); }
        // the finger is lifted: what it held stays; true: something did
        public bool Lift() { if (Held == null) return false; bool put = St == Stage.Deck && Now.Put(Held); Held = null; if (put) Shape++; return put; }
        public void Drop() => Held = null;
        public bool Undo() { if (St != Stage.Deck || Now.Rounds.Count == 0) return false; Now.Rounds.RemoveAt(Now.Rounds.Count - 1); Held = null; Shape++; return true; }
        public bool Bake() { if (St != Stage.Deck) return false; Lift(); Now.Baked = 0; Slide = 0; Leaves = Late = false; Go(Stage.Oven); return true; }
        public bool Ready => St == Stage.Oven && !Leaves && Now.Baked >= EARLIEST;
        public bool Take() { if (!Ready) return false; Leaves = true; Since = 0; return true; }
        public bool Again() { if (St != Stage.Done) return false; Fresh(); return true; }

        // true: it has just been taken out
        public bool Update(double dt)
        {
            if (St == Stage.Off) return false; Since += dt; if (St == Stage.Knead) Press = Math.Max(0, Press - dt * 1.9); if (St != Stage.Oven) return false;
            if (!Leaves) { Slide = Ease(Since / SLIDES); if (Since > SLIDES) { Now.Baked = Math.Min(LATEST, Now.Baked + dt / BAKES); if (Now.Baked >= LATEST) { Leaves = Late = true; Since = 0; } } return false; }
            Slide = 1 - Ease(Since / LEAVES); if (Since < LEAVES) return false; Keep(); Go(Stage.Done); return true;
        }

        // where it is, in the room's own frame
        public double[] Place() { var on = Rooms.OWNBREAD; if (St == Stage.Oven) return Rooms.Peelpath(Slide, Rooms.OWNSLOT()); return new[] { on[0], on[1], on[2] }; }

        public string Headline => St == Stage.Knead ? "Тесто" : St == Stage.Deck || St == Stage.Done ? Now.Name : St == Stage.Oven ? "В печи" : "";
        public string Tells()
        {
            switch (St)
            {
                case Stage.Knead: return Kneaded <= 0 ? "Ведите пальцем по тесту, его надо вымесить" : Kneaded < .55 ? "Тесто ещё липкое. Ведите дальше" : "Становится мягким и гладким";
                case Stage.Deck: return Full ? "Весь в узорах. Пора в печь!" : Now.Rounds.Count == 0 ? "Выберите украшение и проведите по тесту: оно ляжет по кругу" : "Добавьте ещё или отправляйте в печь";
                case Stage.Oven: return Leaves ? Late ? "Пекарь успевает достать хлеб вовремя" : "Осторожно, горячо!" : Since < SLIDES ? "Хлеб отправляется в печь" : Now.Done == 0 ? "Тесто поднимается…" : Now.Done == 1 ? "Корочка золотится. Ещё немного" : Now.Done == 2 ? "Румяный! Можно доставать" : "Темнеет! Доставайте скорее";
                case Stage.Done: return (Ever == 1 ? "Ваш первый хлеб! " : "") + Now.Crust;
            }
            return "";
        }

        public string Saved => Ever + (Made.Count > 0 ? ";" + string.Join(";", Made.Select(b => b.Saved + ":" + b.Nth)) : "");
        public void Read(string s) { Made.Clear(); Ever = 0; var q = (s ?? "").Split(';'); int.TryParse(q[0], out Ever); for (int k = 1; k < q.Length; k++) { var two = q[k].Split(':'); if (!(Ownbread.Read(two[0]) is Ownbread b)) continue; if (two.Length < 2 || !int.TryParse(two[1], out b.Nth) || b.Nth < 0) b.Nth = k - 1; Made.Add(b); Ever = Math.Max(Ever, b.Nth + 1); } while (Made.Count > KEPT) Made.RemoveAt(0); }
    }

    public static partial class Rooms
    {
        // where the player's own loaf is made, and where it stands in the oven, beside the fire
        public static readonly double[] OWNBREAD = { -.212, KNEADTOP + .0006, -.100 }; public static double[] OWNSLOT() => Ovenpoint(.068, HEARTHAT, .028);
        // the way on the peel: from before the mouth down to the place, s: 0 … 1
        public static double[] Peelpath(double s, double[] into) { var before = Ovenpoint(0, HEARTHAT + .012, .300); return new[] { before[0] + (into[0] - before[0]) * s, before[1] + (into[1] + .0010 - before[1]) * Math.Min(1, s * 2), before[2] + (into[2] - before[2]) * s }; }
    }
}
