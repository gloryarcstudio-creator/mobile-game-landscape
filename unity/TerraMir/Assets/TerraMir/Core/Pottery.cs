// Step U1234: an hour at the potter's wheel, begun with «Слепить горшок» on the card of the wheel. A resident sits at it and holds the clay, the finger of the player leads the wall; then the pot is painted and fired, and stands
// on the shelf beside the wheel. The last dozen is kept (Claypot).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Pottery
    {
        public enum Stage { Off, Shape, Paint, Kiln, Done }
        public const int KEPT = 12, SHELF = 4; public const double FIRES = 3.4, HOTTEST = .42, HEAD = .2100, MIDDLE = .0800;      // how long the kiln takes, and when in that time it glows most; where the clay stands on the wheel
        public Stage St { get; private set; } = Stage.Off; public int C { get; private set; } = -1; public Claypot Now { get; private set; } public readonly List<Claypot> Made = new List<Claypot>(); public int Ever;
        public Folk.Person Who { get; private set; } public double Since { get; private set; } public double Angle { get; private set; } double speed; public int Shape { get; private set; }      // Shape: goes up with every change of its form
        public double Hand { get; private set; } = .45; double held; public bool Touched { get; private set; }
        public bool On => St != Stage.Off; public bool Fired => St == Stage.Done || St == Stage.Kiln && Since > FIRES * HOTTEST;
        // how it glows: 0 … 1
        public double Heat { get { if (St != Stage.Kiln) return 0; double t = Since / FIRES; return t < HOTTEST ? Ease(t / HOTTEST) : 1 - Ease((t - HOTTEST) / (1 - HOTTEST)); } }
        static double Ease(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }

        public void Begin(int c, Folk.Person who) { C = c; Who = who; Angle = 0; speed = 0; Fresh(); }
        void Fresh() { Now = Claypot.Lump(); if (Made.Count > 0) { Now.Glaze = (Made[Made.Count - 1].Glaze + 1) % Claypot.GLAZES.Length; Now.Motif = (Made[Made.Count - 1].Motif + 1) % Claypot.MOTIFS.Length; } else { Now.Glaze = 3; Now.Motif = 4; } Go(Stage.Shape); Hand = .45; held = 0; Touched = false; Shape++; }
        void Go(Stage s) { St = s; Since = 0; }
        void Keep() { Now.Nth = Ever++; Made.Add(Now); while (Made.Count > KEPT) Made.RemoveAt(0); }
        public void End() { if (St == Stage.Kiln) Keep(); if (Who != null && Who.Rest && Who.RestC == C) Who.Wait = Math.Min(Who.Wait, 2.5); Who = null; Now = null; C = -1; St = Stage.Off; }

        // the finger on the wall: how high up, and how far it has gone outwards and upwards
        public void Draw(double t, double outward, double up) { if (St != Stage.Shape) return; held = .35; Hand += (Math.Max(.08, Math.Min(.96, t)) - Hand) * .35; if (outward == 0 && up == 0) return; Now.Draw(t, outward, up); Touched = true; Shape++; }
        public bool Again() { if (St == Stage.Off || St == Stage.Kiln) return false; Fresh(); return true; }
        public bool Ready() { if (St != Stage.Shape) return false; Go(Stage.Paint); return true; }
        public bool Back() { if (St != Stage.Paint) return false; Go(Stage.Shape); return true; }
        public void Glaze(int k) { if (St == Stage.Paint) Now.Glaze = Math.Max(0, Math.Min(Claypot.GLAZES.Length - 1, k)); }
        public void Motif(int k) { if (St == Stage.Paint) Now.Motif = Math.Max(0, Math.Min(Claypot.MOTIFS.Length - 1, k)); }
        public bool Fire() { if (St != Stage.Paint) return false; Go(Stage.Kiln); return true; }

        // true: it has just come out of the kiln
        public bool Update(double dt)
        {
            if (St == Stage.Off) return false; Since += dt; held = Math.Max(0, held - dt); double goal = St == Stage.Shape ? held > 0 ? 8.5 : 6 : .55; speed += (goal - speed) * Math.Min(1, dt * 2.2); Angle = (Angle + speed * dt) % (2 * Math.PI); if (St == Stage.Shape && held <= 0) Hand += (.45 - Hand) * Math.Min(1, dt * 1.5);
            if (Who != null) { if (Who.Rest && Who.Potter && Who.RestC == C) Who.Wait = Math.Max(Who.Wait, 1.5); else Who = null; } if (St != Stage.Kiln || Since < FIRES) return false; Keep(); Go(Stage.Done); return true;
        }

        // what stands on the shelf: the last ones, each in the place it has had from the beginning; the newest as soon as it is off the wheel
        public IEnumerable<(Claypot pot, int slot)> Shelf() { int taken = 0; for (int k = Made.Count - 1; k >= 0; k--) { if (St == Stage.Done && Made[k] == Now) continue; int slot = Made[k].Nth % SHELF; if ((taken >> slot & 1) != 0) continue; taken |= 1 << slot; yield return (Made[k], slot); } }

        // step U1235: the pot on the wheel goes to a house; it is no longer among the player's own
        public bool Give(Building b) { if (St != Stage.Done || b == null || !Made.Remove(Now)) return false; b.Pot = Now.Saved; return true; }
        // who could be given one: houses with a room one can look into where somebody lives, first those that have none yet, then the nearer ones
        public List<Building> Neighbours(Construction town, Func<Building, int> living, Func<Building, bool> room, double x, double z, int most = 6) => town.List.Where(b => b.T == "house" && b.Done && !b.Ruin && living(b) > 0 && room(b)).OrderBy(b => b.Pot != null ? 1 : 0).ThenBy(b => (b.I + 1 - x) * (b.I + 1 - x) + (b.J + 1 - z) * (b.J + 1 - z)).Take(most).ToList();
        public static string Given(Claypot p) => p == null ? "" : p.Open ? "Ваш подарок. Хозяева насыпали сюда яблок" : "Ваш подарок. Хозяева поставили сюда луговые цветы";
        static readonly string[] THANKS = { "Какая красота! Поставим сюда цветы", "Спасибо! Самое место на нашем сундуке", "Вот это подарок! Гости будут завидовать", "Спасибо! Такого больше ни у кого нет" };
        public static string Thanks(Claypot p, int k) => p.Open && k % THANKS.Length == 0 ? "Какая красота! Насыплем сюда яблок" : THANKS[k % THANKS.Length];
        // so much smaller on the shelf, that it fits between the boards and beside its neighbour
        public static double Fits(Claypot p) => Math.Min(1, Math.Min(.0740 / p.Wide, .1560 / p.H));

        // where the hands are: at the clay, or on the rim of the pan; in the space of the wheel
        public void Hands(double t, out double[] right, out double[] left)
        {
            if (St != Stage.Shape) { right = new[] { -.1450, .1900, .0250 }; left = new[] { .1450, .1900, .0250 }; return; }
            double w = Now.At(Hand) + .0060 + .0012 * Math.Sin(t * 3.3), y = HEAD + Now.H * Hand + .003 * Math.Sin(t * 2.1); right = new[] { -w, y, MIDDLE - .0180 }; left = new[] { w, y, MIDDLE - .0180 };
        }

        public string Headline => St == Stage.Shape ? "Гончарный круг" : St == Stage.Paint ? Now.Name : St == Stage.Kiln ? "Обжиг" : St == Stage.Done ? Now.Name : "";
        public string Tells()
        {
            switch (St)
            {
                case Stage.Shape: return !Touched ? "Коснитесь глины и ведите пальцем: в стороны и вверх" : "Получается " + char.ToLowerInvariant(Now.Name[0]) + Now.Name.Substring(1);
                case Stage.Paint: return Claypot.GLAZES[Now.Glaze].Name + " · " + Claypot.MOTIFS[Now.Motif].ToLowerInvariant();
                case Stage.Kiln: return Since < FIRES * HOTTEST ? "Печь разгорается…" : "Остывает…";
                case Stage.Done: return Ever == 1 ? "Ваш первый горшок! Он встанет на полку у круга" : "Ваша работа номер " + Ever + ". Она встанет на полку у круга";
            }
            return "";
        }

        public string Saved => Ever + (Made.Count > 0 ? ";" + string.Join(";", Made.Select(p => p.Saved + ":" + p.Nth)) : "");
        public void Read(string s) { Made.Clear(); Ever = 0; var q = (s ?? "").Split(';'); for (int k = 1; k < q.Length; k++) { var two = q[k].Split(':'); if (!(Claypot.Read(two[0]) is Claypot p)) continue; if (two.Length < 2 || !int.TryParse(two[1], out p.Nth) || p.Nth < 0) p.Nth = k - 1; Made.Add(p); } while (Made.Count > KEPT) Made.RemoveAt(0); int.TryParse(q[0], out Ever); foreach (var p in Made) Ever = Math.Max(Ever, p.Nth + 1); }
    }
}
