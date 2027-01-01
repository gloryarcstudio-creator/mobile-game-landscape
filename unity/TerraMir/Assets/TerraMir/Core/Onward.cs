// Step U853: what the next-step card tells once the great festival has been held. The card stood at «Гавань открыта» from then on, although half of the journal's goals, the old places and most deeds
// were still to be done. Now it goes on with them: a present that waits, then the goals that can be worked at, the old places, the deeds nearest to their end, the notebook. One stays on the card
// until it is done; whoever leaves it alone for some minutes is offered the next. EarthTool draws the card, and a touch leads there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Onward
    {
        public enum What { None, Goal, Place, Deed, Book, Letter, Peek, Treat, Play }
        public What Now; public int K = -1; public string Label = "", Line = "", Picture = ""; public DeedWays.Way Way;      // Way: where a deed's touch leads

        public const double STAY = 300, AGAIN = 2; public const int DEEDS = 4;      // how long one stays on the card, how often it is looked at anew (seconds), how many deeds are offered by turns
        public Journal Journal; public Notebook Book; public Peeks Peeks; public Amusements Plays; public Building At;      // At: the house to look into
         public Func<bool> Wish = () => false, Docked = () => false, Treats = () => false;
        readonly Construction town; readonly Lands lands; readonly LandShape land; readonly List<(What what, int k, DeedWays.Way way)> can = new List<(What, int, DeedWays.Way)>(); double next = double.NegativeInfinity, till; long seen = -1;
        public Onward(Construction town, Lands lands, LandShape land) { this.town = town; this.lands = lands; this.land = land; }

        public static bool Over(Construction town) => town.Campaign.Active && town.Campaign.FestivalHeld;

        // t: seconds of any clock that only goes forward
        public void Update(double t)
        {
            if (!Over(town) || Journal == null) { Now = What.None; return; } long now = town.Version * 100003L + Journal.Version; if (t < next && now == seen) return; next = t + AGAIN; seen = now; Collect();
            if (can.Count == 0) { Now = What.None; K = -1; return; }
            int at = can.FindIndex(c => c.what == Now && c.k == K); bool present = can[0].what == What.Place && town.Campaign.Places.Stage[can[0].k] == Mysteries.READY || can[0].what == What.Letter && town.Campaign.Letters.State[can[0].k] == Neighbours.BACK;
            if (at < 0 || present) at = 0; else if (t >= till) { at = (at + 1) % can.Count; till = t + STAY; } if (can[at].what != Now || can[at].k != K) till = t + STAY; Show(can[at]);
        }

        void Collect()
        {
            can.Clear(); var p = town.Campaign.Places; void Places(int stage) { if (p != null) for (int k = 0; k < Mysteries.LIST.Length; k++) if (p.Open(k) && p.Stage[k] == stage && (stage != Mysteries.KNOWN || p.CanWork(k))) can.Add((What.Place, k, default)); }
            Places(Mysteries.READY); var mail = town.Campaign.Letters; void Letters(int state) { if (mail != null && mail.Open) for (int k = 0; k < Neighbours.LIST.Length; k++) if (mail.State[k] == state && (state == Neighbours.BACK || mail.Lack(k) == "")) can.Add((What.Letter, k, default)); }
            Letters(Neighbours.BACK); foreach (int k in Journal.GoalOrder()) if (!Journal.GoalDone(k) && Journal.Why(k) == "") can.Add((What.Goal, k, default)); Places(Mysteries.UNSEEN); Letters(Neighbours.ASKS); Places(Mysteries.KNOWN);
            int deeds = 0; byte[] reach = null; foreach (int k in Journal.DeedOrder()) { if (Journal.DDone[k]) continue; if (deeds >= DEEDS) break; var way = DeedWays.Of(k, town, lands, land, Wish(), Docked(), reach ??= town.Reach()); if (way.What == DeedWays.Do.None || way.What == DeedWays.Do.Finds) continue; can.Add((What.Deed, k, way)); deeds++; }
            if (Peeks?.Next(town.List, out string room) != null) can.Add((What.Peek, Array.IndexOf(Peeks.KINDS, room), default));      // step U1201: a room the player has never seen
            if (Peeks != null && Treats() && !Peeks.New("stable") && Peeks.Find(town.List, "stable") != null) can.Add((What.Treat, 0, default));      // step U1221: a horse that waits for its apple
            if (Plays != null) foreach (var it in Plays.Offers()) can.Add((What.Play, (int)it, default));      // step U1236
            if (Book != null && Book.Count < Book.List.Length) can.Add((What.Book, 0, default));
        }

        void Show((What what, int k, DeedWays.Way way) c)
        {
            Now = c.what; K = c.k; Way = c.way;
            if (Now == What.Goal) { string s = Journal.Goals[K].T; int cut = s.IndexOf(':'); Label = "ЦЕЛЬ · СДЕЛАНО " + Journal.GoalsDone() + " ИЗ " + Journal.Goals.Length; Line = cut > 0 ? s.Substring(0, cut) : s; Picture = Journal.GOAL_PIC[K]; }
            else if (Now == What.Place) { int stage = town.Campaign.Places.Stage[K]; Label = "ТАЙНЫ АРХИПЕЛАГА"; Line = (stage == Mysteries.READY ? "Забрать подарок: " : stage == Mysteries.UNSEEN ? "Осмотреть: " : "Восстановить: ") + Mysteries.LIST[K].Name; Picture = "&" + K; }
            else if (Now == What.Deed) { Label = "ДЕЛО ПОСЕЛЕНИЯ · " + Math.Min(Journal.DeedVals[K], Journal.Deeds[K].N) + " ИЗ " + Journal.Deeds[K].N; Line = Journal.Deeds[K].T; Picture = Journal.DEED_PIC[K]; }
            else if (Now == What.Letter) { var mail = town.Campaign.Letters; Label = "ПИСЬМА СОСЕДЕЙ"; Line = mail.State[K] == Neighbours.BACK ? "Лодка вернулась из " + Neighbours.LIST[K].From : mail.Wants(K); Picture = Neighbours.LIST[K].Pic; }      // step U896
            else if (Now == What.Peek) { At = Peeks.Find(town.List, Peeks.KINDS[K]); Label = "В ГОСТИ"; Line = Peeks.Line(Peeks.KINDS[K]); Picture = At.T; }
            else if (Now == What.Treat) { At = Peeks.Find(town.List, "stable"); Label = "КОНЮШНЯ"; Line = "Угостить лошадей яблоком"; Picture = "stable"; }
            else if (Now == What.Play) { var it = (Amusements.Do)K; At = Plays.Where(it); Label = "НА ДОСУГЕ"; Line = Plays.Line(it); Picture = Plays.Picture(it); }
            else { Label = "БЛОКНОТ"; Line = Book.Summary(); Picture = "@paw"; }
        }
    }
}
