// robot=… eager=1 (step U895): a player who does not sit and wait. While the campaign's own step only takes its time (Core/Meanwhile.Waits), the robot does what
// the row «Пока ждёте» can lead to: the journal's goals, better buildings, what the residents ask for, the settlement's deeds. The coins of the next expedition are kept.
using TerraMir; using TerraMir.Core;
static partial class Robot
{
    public static bool Eager;
    static void Eagerly(bool timber, bool skip)
    {
        if (!Meanwhile.Waits(S, Guide.Phase(v.Works, S)[3])) return; string left = wait; var M = v.Meanwhile;
        if (M.Now == Meanwhile.What.Improve && C.Improve(M.At)) Say("improves " + M.At.T);
        if (M.Now == Meanwhile.What.Store && S.Upgrade(M.At)) Say("makes the store better");
        if (M.Now == Meanwhile.What.Trade) Want(M.Kind, timber);
        if (M.Now == Meanwhile.What.Letter) Letters();
        if (M.Now == Meanwhile.What.Deed) { wait = ""; string line = M.Line; int k = M.K; if (Work(k, M.Way, timber)) Once("works at the deed «" + line + "»"); else Once("CANNOT work at the deed offered «" + line + "»: " + wait); }
        v.Wishes.Busy = () => v.Works.Op != null; Fulfil(timber); Further(timber, skip); wait = left;
    }

    // the letters of the neighbours (step U896): reads the answers and sends what lies in the store
    static void Letters()
    {
        var m = C.Letters; if (m == null || !m.Open) return;
        for (int k = 0; k < Neighbours.LIST.Length; k++)
        {
            string who = Neighbours.LIST[k].Name; if (m.State[k] == Neighbours.BACK) { m.Take(k, out var came); Say("reads the answer of " + who + (came != null ? " with " + string.Join(", ", came.ConvertAll(q => Souvenirs.LIST[q].Key)) : "")); }
            else if (m.State[k] == Neighbours.ASKS) { string goods = m.Goods(k); if (m.Send(k)) Say("sends " + who + ": " + goods); else Once(who + " waits for " + m.Lack(k)); }
        }
    }
}
