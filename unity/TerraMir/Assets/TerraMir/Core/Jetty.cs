// Fishing from the jetty (step U70), the prototype's fishFolk without the ice: a resident on the jetty at the low shore
// (one at a time, 16..30 s) holds a rod over the water; every 7..17 s (the first after 4..11) a fish leaps from .62
// ahead to his hands with a splash ring where it leaves the water, and the first catch goes into the chronicle
// (chronOnce fish1). The place is in Core/Folk, the leap in Core/FishJumps. Swimming from the jetty and fishing through
// the ice come with the seasons.
using System;

namespace TerraMir.Core
{
    public sealed class Jetty
    {
        public int Caught;                               // fishCaught
        readonly Folk folk; readonly FishJumps fish; readonly Random rnd;
        // step U1034: whoever fishes sits on the end of the jetty with the legs over the water (from the middle of its cell, over its ground);
        // the float lies so far ahead and goes under when a fish bites, a moment before it leaps
        public const double SEAT = .900, HIGH = .020, AHEAD = .62, BITE = .9;
        public static double Float(Folk.Person f, double t) => Waterwheel.WaterY(t) + .010 - (f.FishT < BITE ? .045 * Math.Abs(Math.Sin(f.FishT * 9)) : 0);

        public Jetty(Folk folk, FishJumps fish, int seed = 61)
        {
            this.folk = folk; this.fish = fish; rnd = new Random(seed);
            folk.FishFolk = FishFolk;
        }

        // fishFolk(f, dt): a bite now and then, the fish flying from the water to the fisher
        public void FishFolk(Folk.Person f, double dt, double t)
        {
            if ((f.FishT -= dt) > 0) return;
            f.FishT = 7 + rnd.NextDouble() * 10;
            double a = f.Rot, bx = f.X + Math.Sin(a) * .62, bz = f.Z + Math.Cos(a) * .62;
            fish.Jump(bx, bz, f.X + Math.Sin(a) * .12, f.Z + Math.Cos(a) * .12, Waterwheel.WaterY(t), f.Y + .3, .8, .35, true);
            Caught++; folk.ChronOnce("fish1");
        }

        // who fishes from the jetties now, as the rods are drawn (twelve at most)
        public void Fishers(System.Collections.Generic.List<Folk.Person> into)
        {
            into.Clear();
            foreach (var f in folk.People) { if (into.Count >= 12) break; if (f.Rest && f.Fishing) into.Add(f); }
        }
    }
}
