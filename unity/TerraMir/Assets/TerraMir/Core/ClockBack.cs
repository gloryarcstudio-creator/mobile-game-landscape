// Step U860: the phone's clock was put back. Buildings, expeditions, tills and the old places run by the clock (steps U499, U700), so after a clock that was a week ahead had been put right,
// a house of twenty minutes said «осталось 168 ч». Everything that was begun is moved back as far as the clock was: what was left to wait stays the same. What still lies in the future after
// that (an older save, written after such a change) starts anew from now, so nothing ever takes longer than it does from its beginning.
using System;

namespace TerraMir.Core
{
    public static class ClockBack
    {
        public const long SLACK = 90;      // seconds: a phone sets its clock right by a little all the time
        public const string SAID = "Часы телефона перевели назад: стройки и экспедиции идут дальше с того же места";

        // by how much it was, 0: it was not; before: the last time that was seen
        public static long By(long before, long now) => before > 0 && before - now > SLACK ? before - now : 0;

        public static void Shift(Construction town, Voyage voyage, long by)
        {
            long now = town.NowSeconds(), day = now / 86400; if (by < 0) by = 0; long Since(long t) => t <= 0 ? t : Math.Max(1, Math.Min(now, t - by)); long Until(long t, long longest) => t <= 0 ? t : Math.Max(1, Math.Min(now + longest, t - by));
            foreach (var b in town.List) { b.BuildSince = Since(b.BuildSince); b.VenueSince = Since(b.VenueSince); }
            town.BankSince = Since(town.BankSince); town.OutputBoostUntil = Until(town.OutputBoostUntil, Construction.OutputBoostMax);
            if (voyage != null) voyage.Due = Until(voyage.Due, Pace.Trip(voyage.Goal, voyage.Charter));
            var old = town.Campaign.Places; if (old != null) for (int k = 0; k < old.Ends.Length; k++) if (old.Stage[k] == Mysteries.WORK) old.Ends[k] = Until(old.Ends[k], old.Seconds(k));
            town.Campaign.Letters?.Shift(Until);
            var bay = town.Folk?.Bay; if (bay != null && bay.HasProject && !bay.ProjectDone) bay.ProjectEnds = Math.Min(bay.NowMs() + Bay.OFFICE_MS, bay.ProjectEnds - by * 1000.0);
            if (town.AdsDay > day) town.AdsDay = (int)day; if (town.Stock.GiftDay > day) town.Stock.GiftDay = (int)day;      // today's advertisements and present are not given twice
            town.Version++;
        }
    }
}
