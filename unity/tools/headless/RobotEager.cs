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
        if (M.Now == Meanwhile.What.Deed) { wait = ""; string line = M.Line; int k = M.K; if (Work(k, M.Way, timber)) Once("works at the deed «" + line + "»"); else Once("CANNOT work at the deed offered «" + line + "»: " + wait); }
        v.Wishes.Busy = () => v.Works.Op != null; Fulfil(timber); Further(timber, skip); wait = left;
    }
}
