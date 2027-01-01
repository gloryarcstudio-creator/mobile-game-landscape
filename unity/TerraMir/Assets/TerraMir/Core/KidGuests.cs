// Step U1213: a child may be asked to a party (Core/BirthdayFeast): it runs there from the yard or from its game, and as long as it is asked the party says where it stands, how it is turned and how
// high it hops. Dusk does not call it home before the party ends.
using System;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public const string GUEST = "guest";                                                    // Kid.St there, Kid.Next on the way
        public Func<Kid, bool> Invited;                                                         // whether the party still has it; null: there is none
        public Func<Kid, bool> Flown;                                                            // step U1239: the one with the player's kite and those who look on (Core/Kiteflight)
        public static bool Asked(Kid h) => h.St == GUEST || h.St == "walk" && h.Next == GUEST;
        // it is out of doors and neither at a lesson nor on its way
        public bool Idle(Kid h) => h.Ok && h.B != null && h.Grow > .9 && (h.St == "home" || h.St == "play" && h.Pk != PK_SCHOOL);
        public bool Invite(Kid h, int cell, int most = 40) { int was = h.Play; h.Play = -1; if (Go(h, c => c == cell, GUEST, most)) return true; h.Play = was; return false; }
    }
}
