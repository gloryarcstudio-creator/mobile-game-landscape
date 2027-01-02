using System;

namespace TerraMir.Core
{
    // Step U877: a walk beside an animal, or beside anything else that is known by its place alone (Core/SightTouch goes with it). What the player does there: goes up to it, flies or swims along;
    // and how the camera of a walk (Core/Stroll) is set for it: a hen from two steps, an elephant from five; a bird may be seen from below, a fish from above through the water.
    public sealed class Company
    {
        public enum Way { Go, Swim, Fly }
        public const double GOES = .12; const double UP = .9, DOWN = .45, FLOWN = .25;    // so high over the ground it flies, below that no longer; so fast it is one that flies and not one that sits on a roof; so fast it is on its way
        const double LEAST = 1.25, MOST = 9, SMALL = .32, PERCH = .55, TINY = .25, CLOSEST = .5;

        bool high, flown; double sank;
        public Way How { get; private set; }
        public bool High => high;                                       // it is in the air just now
        public bool Under { get; private set; }                         // it is under the water
        public bool Perched;                                            // step U1014: it sits on a trunk or a bough (Boles.Holds), and Turn is outwards
        public double Pace, Size, Turn = double.NaN, X, Y, Z, Above;          // how fast it goes; how large it is, 0: not known; which way it faces, NaN: not known; the point the camera looks at; how high over the ground or the water it is

        // its middle at x, y, z; floor: the ground there, or the bottom of the water
        public void Set(double x, double y, double z, double size, double floor, double turn, double pace, double dt)
        {
            Size = size > 0 ? Snug && known ? Math.Max(Size, size) : size : 1; known = size > 0; Pace = pace; if (!double.IsNaN(turn)) Turn = turn; bool wet = floor < LandShape.WATER - .02; double low = Math.Max(floor, LandShape.WATER), over = y - Math.Min(Size * .5, .8) - low;
            high = over > (high ? DOWN : UP); if (high && pace > FLOWN) flown = true; else if (!high) flown = false;
            sank = wet ? sank + ((y < low - .03 ? 1 : 0) - sank) * (dt > 0 ? 1 - Math.Exp(-2 * dt) : 1) : 0; Under = sank > .5; How = flown ? Way.Fly : wet && !high ? Way.Swim : Way.Go;
            Above = y - low; X = x; Z = z; Y = Math.Max(y + Math.Min(.15 * Size, .3), low + (Snug ? Math.Min(.1, Size * .5) : .1));
        }

        bool known;                                                      // one that comes out of its burrow is small at first: it is taken for as large as it has been
        public bool Snug;      // step U1178: the camera comes quite close to a grasshopper or a snail: from a step away it was a green dot in the grass
        public Func<double, double, double, double, double, double, double> Hides;      // and how much of it is hidden from an eye
        public Func<double, double, double, double, double, bool> Barred;      // step U1191: whether a trunk stands right before the lens there; null: nobody asks
        public bool Closes;      // step U1213: the camera goes nearer and farther as its Size does (a party, Runtime/FeastPanel)
        public double Least = LEAST;      // step U1229: how near the camera comes at most
        public double Room;      // step U1187: over 0: a house without its roof, looked into from that far, over the walls
        public double Dist => Room > 0 ? Room : Snug && Size < TINY ? Math.Max(CLOSEST, 4.2 * Size + .175) : Math.Max(Least, Math.Min(MOST, Far(Size)) - Nigh); public double Nigh;      /* step U1273: so much nearer than its size asks for */ public static double Far(double size) => 2.5 * size + .6;
        // step U1182: half the height of one that small flowers hide as well (Shaders/Lawn); 0: it stands above them, or flies, or swims
        public const double LOW = .70;
        public double Low => Size < LOW && !High && !Under && Above < PERCH ? Math.Max(.04, .5 * Size) : 0;
        public static bool Alone(string name) => !name.Contains(" и ") && !name.Contains(" с ");      // «Кошка и бабочка»: from beside the butterfly nothing is seen of the cat
        public bool Tower;      // step U1195: what is looked into is a tower that is cut open: from the front, and not from above
        public double Swing => Tower ? .80 : 0;      // so far to both sides of its front the camera may go; 0: all round
        public double Tilt = .24;      // step U1228: how steeply one looks at what is seen from the front
        public double Pitch => Tower ? Tilt : Room > 0 ? .72 : High ? .12 : Under ? .62 : Above > PERCH ? .08 : Size < SMALL ? .34 : Stroll.PITCH;      // small ones among the grass from a little higher, a nest under the eaves from below
        public double Lowest => Tower ? .04 : Room > 0 ? .42 : High ? -.5 : Under ? .3 : Above > PERCH ? -.3 : Stroll.LOWEST;

        public double Aside = Stroll.ASIDE;      // how far beside the face; step U1190: a long room on an upright screen is looked at almost along
        // on which side the camera begins, as Stroll.Yaw: behind one that is on its way; before the face of one that stands, on the side the player saw it from; yaw: where the camera is now
        public double From(double yaw)
        {
            if (double.IsNaN(Turn)) return yaw; if (Pace > GOES) return Stroll.Wrap(Turn + Math.PI); double a = Stroll.Wrap(Turn + Aside), b = Stroll.Wrap(Turn - Aside); return Math.Abs(Stroll.Wrap(a - yaw)) < Math.Abs(Stroll.Wrap(b - yaw)) ? a : b;
        }

        // step U916: whether one can go with it for a while; a fish that leaps is gone before the camera is there
        public static bool Stays(string k) => k != "fishjump" && Calls.Has(k);

        public string Verb => How == Way.Fly ? "Полететь" : How == Way.Swim ? "Поплыть" : "Подойти";
    }
}
