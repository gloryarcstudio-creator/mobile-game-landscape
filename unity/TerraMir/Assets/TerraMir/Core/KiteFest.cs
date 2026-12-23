// The kite festival (step U610), the prototype's updateKiteFest81: once each summer, on a day (eve under .35) with a good wind (over .5) and no rain
// over .2, after 40 s of the summer: for 100 s ten kites may be up at once instead of three, and every 2.5 s two children who are at home run out with
// theirs. The rain, the evening or the time ends it. The start and the end are told, the first one goes in the chronicle. A summer is 1440 s of play,
// as in the prototype's year. Nobody is called and no cell is taken; the kites themselves are the children's (KidsSky).
using System;

namespace TerraMir.Core
{
    public sealed class KiteFest : ResidentScene
    {
        public const int CAP = 3, MANY = 10;           // KID_CAP.kite: on other days, at the festival
        protected override string Hook => "kf81";
        public Func<double> PlayT = () => 0;
        public bool On, Done;                          // KF.on, KF.done: this summer's has been
        public double Left, Wait = 40, Send;           // KF.t, KF.wait, KF.send
        public int Times;                              // KF.n
        readonly Kids kids; int year = -1;

        public KiteFest(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int seed = 81) : base(land, lands, sites, folk, seed) { this.kids = kids; X = Z = -1e3; }

        bool Good() => kids.PlayKite && kids.KiteOk(.5) && EveNow < .35 && kids.List.Exists(h => h.B != null && h.Ok);   // kfOk

        public void Begin()   // kfStart
        {
            On = true; Left = 100; Send = 0; Done = true; Times++; ChronOnce?.Invoke("kf1");   // «В ветреный летний день в долине прошёл праздник воздушных змеев»
            Say("Ветреный день: праздник воздушных змеев! Дети выбегают запускать змеев");
        }

        public override void Update(double dt, double t)
        {
            int y = (int)Math.Floor(Math.Max(0, PlayT()) / 1440); if (y != year) { year = y; Done = false; Wait = 40; }
            if (!On) { kids.KiteCap = CAP; if (!Done && (Wait -= dt) <= 0 && Good()) Begin(); return; }
            kids.KiteCap = MANY; Left -= dt;
            if ((Send -= dt) <= 0 && kids.KiteOk())
            {
                Send = 2.5; int n = 0;
                foreach (var h in kids.List) { if (n >= 2) break; if (h.B != null && h.Ok && h.St == "home" && kids.Kite(h)) n++; }
            }
            if (Left <= 0 || Wet > .3 || EveNow > .5) { On = false; kids.KiteCap = CAP; Say("Праздник воздушных змеев закончился"); }
        }
    }
}
