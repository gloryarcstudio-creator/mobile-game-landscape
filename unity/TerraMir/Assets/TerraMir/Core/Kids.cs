// The children (step U72), the base of the prototype's updateKids without their games: every 2.5 s each upgraded house
// (level 2 and up, finished, not under the clouds) keeps a child, a third-level house two, eight at most in the valley
// (homeOut); the first child goes into the chronicle and is told (kid1), eight children too (kid8). A child appears by
// its house, runs to a spot in front of it now and then and stands bobbing in between, walks back when it has strayed,
// goes in at the door in the evening (shrinking away inside) and comes out again in the morning, and runs to the hall to
// cheer at a festival. The games (sandpits, slides, swings and the rest) come in the next steps; the rain also sends
// them in (rainNow, step U79); the may tree and the school come with the seasons.
// Step U73 adds their games on the playground decorations that need no moving parts of their own: now and then a child
// at home runs (16 steps at most) to a sandbox, slide, haystack, boat on the shore, tree house, kids' hut, rabbit hutch
// or a story bench with a teller on it that has room (KID_CAP), plays there 14..28 s (the story 12 s longer) in its own
// place (slot) as kidPose has it, and runs home after; the carousel, seesaw, goat, rocking horse, swing boat, giant
// strides, rope swing, stilts and ring toss come with their own movements in the next steps.
// Step U74: the carousel turns (carAng) and the children ride its horses; the seesaw's beam (updateSeesaws) rests on
// one end, tips toward a lone child's end and see-saws under two, the first time told in the chronicle (saw1).
// Step U75: two children stand by the tethered goat (Pens), either side of it, and watch it.
// Step U76: a child rides the rocking horse in its saddle, two stand at the swing boat's ends facing each other (Rides).
// Step U77: children run round the giant strides on its ropes, flying up, and stride round the stilts' stand (Strides).
// Step U78: two children take turns at the ring toss's line, the thrower swinging, the other cheering a ring on a peg.
// Step U102: the named games begin with soap bubbles (kidBubble): on a free cell of land a child dips the wand, turns to
// the wind and blows six bubbles (Core/Bubbles) every 4.2 s, jumping after them. The winter games before it in
// kidTryPlay (leaves, potatoes, sleds, snowmen, snow angels) never start in v540's summer.
// Step U103: hopscotch (kidHop): a child joins a friend's squares or chalks new ones (Core/Hops) on level land, best on a
// path, and hops along them to the half-moon and back, then stands aside for the other.
// Step U105: ice cream (kidCream): up to three children go to a cart with a seller (Core/IceCream), stand beside it facing
// it, get a cone after 2.6 s and turn about with it.
// Step U106: butterfly nets (kidNet): two children run about a free cell of meadow after butterflies in the morning and
// early afternoon, swinging the net every 5.2 s (Core/Nets).
// Step U107: the jump rope (kidRope): two children side by side on a cell, the rope turning nine times in 5.6 s over
// their heads and under their feet as they jump, then a rest; the twelfth jump goes into the chronicle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Kids : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const int KID_N = 8;
        public const int T_CAROUSEL = 35, T_SEESAW = 47;   // carCells, sawCells: listed by Folk.CellsOf (step U74)
        public static readonly int[] KID_COL = { 0xf2a65a, 0x6fb3e0, 0xf06f8f, 0x8cc65a, 0xb58be0, 0xf2d04f, 0x5fc7b5, 0xe8845a };
        public const string TOAST = "В улучшенном доме подрос ребёнок. Дети бегают у дома, а песочницы и горки из списка украшений им особенно нравятся";
        // KID_CAP: how many children a decoration takes at once
        public static readonly Dictionary<int, int> KID_CAP = new Dictionary<int, int> {
            { 27, 3 }, { 28, 2 }, { 29, 2 }, { 33, 2 }, { 35, 4 }, { 47, 2 }, { 48, 3 }, { 61, 3 }, { 65, 2 }, { 66, 2 },
            { 82, 1 }, { 83, 2 }, { 87, 4 }, { 88, 4 }, { 89, 2 }, { 90, 3 }, { 92, 2 }, { PK_PUDDLE, 2 }, { PK_BUBBLE, 2 }, { PK_HOP, 2 }, { PK_POTATO, 3 }, { PK_CREAM, 3 }, { PK_NET, 2 }, { PK_ROPE, 2 }, { PK_LEAP, 2 }, { PK_HOOP, 2 }, { PK_TOP, 2 }, { PK_PLANE, 2 }, { PK_BALL, 4 }, { PK_TAG, 8 }, { PK_BLIND, 10 }, { PK_PUPPET, 4 }, { PK_HIDE, 5 }, { PK_PAPER, 3 }, { PK_ORGAN, 4 } };
        public const int PK_ORGAN = 1042;                // h.pk 'organ': dancing by the organ grinder (step U578)
        public OrganGrinder Grinder;                     // null: none
        public const int PK_BALLOON = 1043;              // h.pk 'bln': at the balloon seller's (step U612)
        public BalloonSeller Seller;                     // null: none
        public const int PK_LUZ = 1044;                  // h.pk 'luz': jumping in the puddles the rain has left (step U621)
        public RainPuddles Rainy;                        // null: none
        public const int PK_SCHOOL = 1045;               // h.pk 'school': at the school (step U648)
        public const int PK_POTATO = 1046;               // h.pk 'potato': baking potatoes in a fire (step U652)
        public School School;                            // null: nobody goes there
        public PotatoFire Fire;                          // the fire with the potatoes (LandView sets it, step U652)
        public const int PK_PUDDLE = 1001;               // h.pk 'puddle': jumping in a puddle after the rain (step U83)
        public const int PK_BUBBLE = 1002;               // h.pk 'bubble': soap bubbles (step U102)
        public const int PK_HOP = 1003;                  // h.pk 'hop': hopscotch (step U103)
        public const int PK_CREAM = 1004;                // h.pk 'cream': ice cream at the cart (step U105)
        public const int PK_NET = 1005;                  // h.pk 'net': butterflies with a net (step U106)
        public const int PK_ROPE = 1006;                 // h.pk 'jrope': the jump rope (step U107)
        public const string ROPE_CHRON = "jrope1";       // «Дети впервые прыгали через скакалку»
        public const string ROPE_TOAST = "Дети прыгают через скакалку";
        public const int PK_LEAP = 1007;                 // h.pk 'leap': leapfrog (step U108)
        public const string LEAP_CHRON = "leap1";        // «Дети впервые играли в чехарду»
        public const string LEAP_TOAST = "Дети играют в чехарду";
        public const double LF_D = .34;                  // LF_D: one leap along the cell's axis
        public const int PK_HOOP = 1008;                 // h.pk 'hoop': a hoop rolled with a stick (step U109)
        public const string HOOP_CHRON = "hoop1";        // «Дети впервые катали обруч с палочкой»
        public const string HOOP_TOAST = "Дети катают обруч";
        public const int HP_N = 3;                       // HP_N: hoops drawn at most
        public const int PK_TOP = 1009;                  // h.pk 'top': spinning tops (step U110, Core/Tops)
        public const int PK_PLANE = 1010;                // h.pk 'plane': paper planes (step U111)
        public const string PLANE_CHRON = "plane1";      // «Дети впервые запускали бумажные самолётики»
        public const string PLANE_TOAST = "Дети запускают бумажные самолётики";
        public const int PL_N = 2;                       // PL_N: planes at a time
        public static readonly int[] PL_COL = { 0xf7f6ef, 0xdcecfb, 0xfbf0c6 };   // by the order they are drawn in
        public const int PK_BALL = 1011;                 // h.pk 'ball': a ball kicked about the lawn (step U112)
        public const string BALL_CHRON = "ball1";        // «Дети впервые пасовали друг другу мяч на лужайке»
        public const string BALL_TOAST = "Дети играют в мяч";
        public const int MJ_N = 2;                       // MJ_N: ball games at a time
        public const int PK_TAG = 1012;                  // h.pk 'tag': tag on the lawn (step U113)
        public const string TAG_CHRON = "tag1";          // «Дети впервые играли на лужайке в салки»
        public const string TAG_TOAST = "Дети играют в салки";
        public const int TG_N = 2;                       // TG_N: tag games at a time, the caps drawn
        static readonly int[] HDX = { 1, -1, 0, 0 }, HDZ = { 0, 0, 1, -1 };   // DIRS
        public static readonly double[][] STB_KID = { new[] { -.13, .1 }, new[] { .13, .1 }, new[] { -.29, .27 }, new[] { .29, .27 } };
        static readonly double[][] SAND = { new[] { -.15, -.12 }, new[] { .16, .04 }, new[] { -.04, .19 } }, TREE = { new[] { -.16, .17 }, new[] { .06, .2 }, new[] { -.05, .04 } };

        public Action<Kid, double> Sidestep;      // step U1281: round what stands in the way (the game only)
        public sealed class Kid
        {
            public Building B;                           // h.b: its house
            public int K, Pi, Play = -1, Slot, Col;
            public int Booth = -1;       // h.booth: the puppet booth it watches (step U115)
            public double X, Z, Y, Gy, Tx, Tz, Wait, Rot, Ph, Grow, Think, Pt, T0, Tilt;
            public bool Lgh;                             // h.lgh: laughed at this joke of the puppets
            public bool Ok, Fested, Shown;               // Shown: drawn this frame (grow over .01)
            public double DX, DZ, LX, LZ;                // step U1281: drawn so far beside its way, and where it was a frame ago (Core/Elbows)
            public double Wx, Wz;                        // the warp it is drawn with (its play cell's while it plays)
            public double StlPh;                         // h.stlPh: its stride on stilts
            public int Slide;                            // on the slide: 1 climbs, 2 sits at the top, 3 slides down, 0 runs round (step U697, for Core/Figure)
            public int Pk;                               // h.pk: the decoration kind it plays on (or PK_PUDDLE)
            public double Pn = double.NaN;               // h.pn: the jump it is at in the puddle
            public double Baked = double.NaN;            // h.kbv: how far it is with its potato (step U652)
            public double Hop;                           // step U1213: how high it stands or hops where a party has it (St guest)
            public double Lc = -1;                       // h.lc: the last round of bubbles it blew
            public double KiteE = -1;                    // h.kite.e: how far its kite has climbed (-1: h.kite null; step U142)
            public int Cart = -1, Cone;                  // h.cart: the ice-cream cart it stands at; h.cone: its cone (1..3, the scoop's colour + 1)
            public Nets.Fly Nb;                          // h.nb: the butterfly it chases (step U106)
            public int Sw;                               // h.sw: 1 while it swings the net
            public double Np = -.75;                     // h.np: how the net is tipped
            public bool Got;                             // h.got: this swing caught the butterfly
            public double Jp = 1.2 * Math.PI;            // h.jp: where the jump rope is in its turn (step U107)
            public double Lf0 = double.NaN, LfT;         // h.lf0, h.lfT: the game it was set up for, how far it bends over (step U108)
            public double Hx = double.NaN, Hz, Hr, Hs;   // h.hx, h.hz, h.hr, h.hs: where its hoop rolls, which way, how far it has turned (step U109)
            public Tops.Top Tq;                          // h.tq: its spinning top (step U110)
            public double[] PlA, PlB, Pp;                // h.plA, h.plB: the ends of its throw line; h.pp: its plane (x, y, z, yaw, pitch, roll) (step U111)
            public int Plk = -1;                         // h.plk: the last throw counted
            public double Zx = double.NaN, Zz, Zh;       // h.zx, h.zz, h.zh: where it chases the sunbeam, when it last stamped (step U132)
            public int Zc = -1;                          // h.zc: the cell it chases it on
            public int TdpPh = -1;                       // h.tdp[0]: its phase at the tadpoles (TDP_SCOOP..TDP_REST; -1 not posed yet) (step U139)
            public double TdpE, TdE;                     // h.tdp[1]: how far in the phase; h.tdE: from it to the water's edge
            public BalloonSeller.Balloon Bln;            // h.bln: the balloon it carries (step U612)
            public int LuzK = -1;                        // h.luzK: the last jump that has splashed (step U621)
            public bool BlnG; public double BlnU;        // h.blnG, h.blnU: it has got one from the seller, how long after it came
            public bool SchIn, SchE, SchX; public double SchOut;   // h.schIn: in the classroom; h.schE, schX: has come into the yard, may leave it; h.schOut: how long the day is over (step U648)
            public string St = "home", Next = "";
            public List<int> Path;
        }

        public readonly List<Kid> List = new List<Kid>();
        public Func<double> Eve;                         // eve
        public Func<bool> RainNow;                       // rainNow(): it rains hard (Core/Weather, step U79)
        public Func<double, bool> Rain;                  // weather.cur==='rain'&&weather.k>over
        public Puddles Puddles;                          // the puddles after the rain (step U83)
        public Clods Clods;                              // their splashes
        public int PudJumps;                             // pudJumps
        public Func<int, bool> Busy;                     // the earthworks' cells (op.cells)
        public Pens Pens;                                // the goats they watch (goatS, step U75)
        public Rides Rides;                              // the rocking horses and swing boats they ride (step U76)
        public Strides Strides;                          // the giant strides they fly on, the stilts they walk on (step U77)
        public RingToss RingToss;                        // the ring toss they play (step U78)
        public RopeSwings RopeSwings;                    // the rope swings over the ponds (step U620; null: nobody plays there)
        public Bubbles Bubbles;                          // the soap bubbles they blow (step U102)
        public Wind Wind;                                // wind.a: they blow with it
        public Hops Hops;                                // the hopscotch they chalk (step U103)
        public IceCream IceCream;                        // the ice-cream carts they buy at (step U105)
        public Nets Nets;                                // their catches with the net (step U106)
        public int JrN;                                  // jrN: jumps over the rope (step U107)
        // LF: the leapfrog on each cell (step U108): the pair's two places along the cell's axis, the way they go, a leap or
        // a turn, how long it has gone on, the leaps made, who leaps (J) over whom (H), from where to where
        public sealed class LeapGame
        {
            public readonly double[] S = { -1.5 * LF_D, -.5 * LF_D };
            public int Dir = 1, N, J, H = 1;
            public string St = "leap";
            public double E, Lt = -1, From, To;
            public bool Go, Land;
        }
        public readonly Dictionary<int, LeapGame> LF = new Dictionary<int, LeapGame>();
        public int LfN;                                  // lfN: leaps landed
        public bool Leapfrog;                            // kidTryPlay tries leapfrog (LandView sets it; tests without it keep their random sequence)
        public int HpN;                                  // hpN: laps the hoops have rolled (step U109)
        public bool RollHoops;                           // kidTryPlay tries the hoop (LandView sets it, as Leapfrog)
        public Tops Tops;                                // step U110: the spinning tops
        public int PlN;                                  // plN: paper planes thrown (step U111)
        public bool PaperPlanes;                         // kidTryPlay tries paper planes (LandView sets it, as Leapfrog)
        // MJ: the ball game on each cell (step U112): the passing axis (A), the lone child's start (A0), when one and when two
        // began to play (T1, T2), how many play (M), the last kick counted (Kk); worked out once a frame (Ct): where each
        // child stands (K) and the ball (Bx, Bz, its heading and spin)
        public sealed class BallPose { public double X, Z, Rot, Tilt, Hop; }
        public sealed class BallGame
        {
            public double A, A0, T1, T2, Ct = -1, Kk = -1;
            public int M;
            public readonly Dictionary<Kid, BallPose> K = new Dictionary<Kid, BallPose>();
            public bool HasBall;
            public double Bx, Bz, Bry, Bspin;
        }
        public readonly Dictionary<int, BallGame> MJ = new Dictionary<int, BallGame>();
        public int MjN;                                  // mjN: kicks
        public bool Balls;                               // kidTryPlay tries the ball (LandView sets it, as Leapfrog)
        public double Now;                               // time: when kidBall starts a game (Update sets it)
        // TG: the game of tag on each cell (step U113): who is «it» and who was before, when «it» may chase (Fr), the tags
        // made; each child's place about the cell's middle, its speed, heading and wandering angle (P); stepped once a frame (Ct)
        public sealed class TagPos { public double X, Z, Vx, Vz, Ry, Wa; }
        public sealed class TagGame
        {
            public Kid It, Prev;
            public readonly Dictionary<Kid, TagPos> P = new Dictionary<Kid, TagPos>();
            public double Ct = -1, Fr;
            public int N;
        }
        public readonly Dictionary<int, TagGame> TG = new Dictionary<int, TagGame>();
        public int TgN;                                  // tgN: tags
        public bool PlayTag;                             // kidTryPlay tries tag (LandView sets it, as Leapfrog)
        public Func<double> Rnd;                         // Math.random of the games stepped each frame (tag); the children's own when unset
        public Func<double> CamX = () => 0, CamZ = () => 0;   // cam.tx, cam.tz: a lone child waits facing the camera's target
        public event Action<string, float> Toast;
        readonly Folk folk; readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Random rnd;
        double kidT;
        double pdt = .05;                                // kidPose's dt: the frame's, .05 when posed on its own

        public Kids(Folk folk, LandShape land, Lands lands, Construction sites, int seed = 71)
        {
            this.folk = folk; this.land = land; this.lands = lands; this.sites = sites; rnd = new Random(seed);
            for (int k = 0; k < KID_N; k++) List.Add(new Kid { K = k, Ph = k * 2.3, Col = KID_COL[k] });
        }

        double R() => rnd.NextDouble();
        double Mr() => Rnd != null ? Rnd() : rnd.NextDouble();
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        double EveNow() => Eve != null ? Eve() : 0;
        static double Clamp(double x, double a, double b) => Math.Max(a, Math.Min(b, x));
        int Hgt(int c) => land.Heights[c];

        // kidLand(c, b): a free cell of land on the house's level or next to it
        public bool Land(int c, Building b) =>
            Hgt(c) >= 2 && Math.Abs(Hgt(c) - Hgt(land.Idx(b.I, b.J))) <= 1 && land.Bld[c] == 0 && !lands.Hidden(c) && land.BridgeAt[c] == 0
            && land.StairCell[c] == 0 && (land.Obj[c] == 0 || land.Obj[c] == 10) && !(Busy != null && Busy(c));

        // kidSpot(b): somewhere to stand by the house, mostly in front of it; else any free cell close by
        public double[] Spot(Building b)
        {
            for (int n = 0; n < 14; n++)
            {
                bool front = R() < .75;
                double x = front ? b.I - .6 + R() * 3.2 : (R() < .5 ? b.I - 1 : b.I + 2) + R();
                double z = front ? b.J + 2 + R() * .95 : b.J + R() * 2.9;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j) || !Land(land.Idx(i, j), b)) continue;
                return new[] { Clamp(x, i + .15, i + .85), Clamp(z, j + .15, j + .85) };
            }
            var L = new List<int[]>();
            for (int j = b.J - 2; j <= b.J + 3; j++)
                for (int i = b.I - 2; i <= b.I + 3; i++)
                    if (land.Inb(i, j) && Land(land.Idx(i, j), b)) L.Add(new[] { i, j });
            if (L.Count == 0) return null;
            var q = L[(int)Math.Floor(R() * L.Count)];
            return new[] { q[0] + .2 + R() * .6, q[1] + .2 + R() * .6 };
        }

        // inRing(c, b): the ring of cells round the building
        bool InRing(int c, Building b)
        {
            int g = Construction.Big(b.T) ? 1 : 0, i = c % land.W, j = c / land.W;
            return i >= b.I - 1 - g && i <= b.I + 2 + g && j >= b.J - 1 - g && j <= b.J + 2 + g && land.Bld[c] == 0;
        }

        Func<int, bool> Door(Kid h) { var b = h.B; return x => { int i = x % land.W, j = x / land.W; return j == b.J + 2 && (i == b.I || i == b.I + 1) && land.Bld[x] == 0; }; }
        Func<int, bool> Near(Kid h) { var b = h.B; return x => InRing(x, b) && Land(x, b); }

        // kidFest72(): the two rows before the hall, or before the people's hall (step U97), whichever is reached first
        public Func<int, bool> Fest()
        {
            Building hb = sites.Hall, nb = sites.Of70("nhall");
            return x =>
            {
                if (land.Bld[x] != 0 || Hgt(x) < 2) return false;
                int i = x % land.W, j = x / land.W;
                return hb != null && j >= hb.J + 2 && j <= hb.J + 3 && i >= hb.I - 1 && i <= hb.I + 2
                       || nb != null && j >= nb.J + 3 && j <= nb.J + 4 && i >= nb.I - 2 && i <= nb.I + 3;
            };
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // kidGo(h, goal, next, max)
        bool Go(Kid h, Func<int, bool> goal, string next, int max)
        {
            var p = folk.BfsPath(CellAt(h.X, h.Z), goal, folk.Steps(max));
            if (p == null || p.Count > max) return false;
            h.Path = folk.Ways != null ? folk.Ways.Pull(h.X, h.Z, CellAt(h.X, h.Z), p) : p; h.Pi = 0; h.Next = next; h.St = "walk";
            return true;
        }

        // step U1291: another way to where it is going, if the one it has leads through a place somebody looks at from close by (Core/Wayfinder)
        public void Rounds() { if (folk.Ways == null) return; foreach (var h in List) { if (h.St != "walk" || h.Path == null || h.Pi >= h.Path.Count || !folk.Ways.Disturbs(h.X, h.Z, h.Path, h.Pi)) continue; var p = folk.PathTo(CellAt(h.X, h.Z), h.Path[h.Path.Count - 1], 200); if (p == null || p.Count == 0 || folk.Ways.Disturbs(h.X, h.Z, p, 0)) continue; h.Path = folk.Ways.Pull(h.X, h.Z, CellAt(h.X, h.Z), p); h.Pi = 0; } }
        // kidArrive(h, t)
        void Arrive(Kid h, double t)
        {
            h.Path = null;
            if (h.Next == "play")
            {
                h.St = "play"; h.Pt = 14 + R() * 14; h.T0 = t;
                var used = new HashSet<int>();
                foreach (var o in List) if (o != h && o.St == "play" && o.Play == h.Play) used.Add(o.Slot);
                int q = 0; while (used.Contains(q)) q++;
                h.Slot = q;
                if (h.Pk == PK_BALLOON) h.Pt = 6;
                if (h.Pk == PK_LUZ) h.Pt += 8;
                if (h.Pk == PK_POTATO) h.Pt += 14;
                if (h.Pk == 88) h.Pt += 12;
                if (h.Pk == 89) h.Pt += 10;
                if (h.Pk == PK_SACK) h.Pt += 16;
                if (h.Pk == PK_MOR) h.Pt += 24;
                if (h.Pk == PK_REZ) h.Pt += 26;
                if (h.Pk == PK_KAR) h.Pt += 28;
                if (h.Pk == PK_RUC) h.Pt += 30;
                if (h.Pk == PK_GUS) h.Pt += 45;
                if (h.Pk == PK_TEL) h.Pt += 36;
                if (h.Pk == PK_SHT) h.Pt += 36;
                if (h.Pk == PK_CEP) h.Pt += 36;
                if (h.Pk == PK_UDO) h.Pt += 36;
                if (h.Pk == PK_KOSH) h.Pt += 36;
                if (h.Pk == PK_LAP) h.Pt += 40;
                if (h.Pk == PK_GRL) h.Pt += 36;
                if (h.Pk == PK_ZAY) h.Pt += 10;
                if (h.Pk == PK_VYB) h.Pt += 16;
                if (h.Pk == PK_MEL) h.Pt += 16;
                if (h.Pk == PK_HUT) h.Pt += 34;
                if (h.Pk == PK_LSH) h.Pt += 22;
                if (h.Pk == PK_WHB) h.Pt += 26;
                if (h.Pk == PK_BRZ) h.Pt += 10;
                if (h.Pk == PK_TDP) h.Pt += 8;
                if (h.Pk == PK_CASTLE) h.Pt += 6;
                if (h.Pk == PK_KITE) { h.Pt += 12; h.KiteE = -1; }
                if (h.Pk == PK_CHZ) h.Pt += 12;
            }
            else if (h.Next == "fest") { h.St = "fest"; h.Wait = 1 + R(); }
            else if (h.Next == GUEST) { h.St = GUEST; h.Hop = 0; }      // step U1213 (Core/KidGuests)
            else if (h.Next == "in") h.St = "in";
            else { h.St = "home"; h.Tx = h.X; h.Tz = h.Z; h.Wait = 1 + R() * 3; }
        }

        // kidPlayKind(c): what a child can play on here (no winter: v540 keeps the seasons off)
        public int PlayKind(int c)
        {
            if (lands.Hidden(c)) return 0;
            int k = land.Obj[c];
            if (k == 27 || k == 28 || k == 29 || k == 33 || k == 35 || k == 47 || k == 48 || k == 61 || k == 65 || k == 66 || k == 82 || k == 83 || k == 87 || k == 90 || k == 92) return k;
            if (k == 88) return folk.People.Exists(f => f.Rest && f.Story && f.RestC == c) ? 88 : 0;   // storyOn
            if (k == 89) return RopeSwings != null && RopeSwings.Warm() ? 89 : 0;   // swimOk
            return 0;
        }

        // kidAt(c, me): the other children playing there or on their way
        public int At(int c, Kid me)
        {
            int n = 0;
            foreach (var o in List) if (o != me && o.B != null && o.Ok && o.Play == c && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            return n;
        }

        static bool Toy(int k) => k >= 27 && k <= 29 || k == 33 || k == 35 || k == 47 || k == 48 || k == 61 || k == 65 || k == 66 || k == 82 || k == 83
                                  || k == 87 || k == 88 || k == 89 || k == 90 || k == 92;

        // kidPuddle(h): after the rain, not in it nor late in the evening, to a puddle grown past .45 with room; four at most
        public bool Puddle(Kid h)
        {
            if (Puddles == null || RainNow != null && RainNow() || Rain != null && Rain(.3) || EveNow() > .6) return false;
            if (!Puddles.List.Exists(p => p.S > .45)) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_PUDDLE && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= 4) return false;
            if (!Go(h, x => Puddles.At(x) > .45 && At(x, h) < KID_CAP[PK_PUDDLE], "play", 14)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_PUDDLE; h.Pn = double.NaN;
            return true;
        }

        // kidBubble(h): soap bubbles, not late in the evening nor in the rain, two at a time at most, on a free cell of land
        // (no path, stair or bridge) 10 steps away at most
        public bool Bubble(Kid h)
        {
            if (Bubbles == null || EveNow() > .6 || Rain != null && Rain(.4)) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_BUBBLE && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= KID_CAP[PK_BUBBLE]) return false;
            if (!Go(h, x => Hgt(x) >= 2 && land.Obj[x] == 0 && land.Bld[x] == 0 && land.Path[x] == 0 && land.StairCell[x] == 0 && land.BridgeAt[x] == 0, "play", 10)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_BUBBLE; h.Lc = -1;
            return true;
        }

        // hopCell(x): level land with room for the squares, the cells before and behind it on its level (the may tree's
        // cell is left out in the prototype; the may tree is not ported)
        public bool HopCell(int x)
        {
            if (Hgt(x) < 2 || land.Obj[x] != 0 || land.Bld[x] != 0 || land.BridgeAt[x] != 0 || land.StairCell[x] != 0 || lands.Hidden(x)) return false;
            int i = x % land.W, j = x / land.W;
            if (!land.Inb(i, j - 1) || !land.Inb(i, j + 1)) return false;
            return Hgt(land.Idx(i, j - 1)) == Hgt(x) && Hgt(land.Idx(i, j + 1)) == Hgt(x);
        }

        // kidHop(h): hopscotch, not late in the evening nor in the rain, two at a time: to a friend's squares (16 steps at
        // most), else to a cell fit for squares on a path (12), else anywhere (8), with no one else there
        public bool Hop(Kid h)
        {
            if (Hops == null || EveNow() > .6 || Rain != null && Rain(.3)) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_HOP && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= KID_CAP[PK_HOP]) return false;
            var mate = List.Find(o => o != h && o.Pk == PK_HOP && o.Play >= 0 && (o.St == "play" || o.St == "walk" && o.Next == "play"));
            bool went = mate != null ? Go(h, x => x == mate.Play, "play", 16)
                                     : Go(h, x => land.Path[x] != 0 && HopCell(x) && At(x, h) < 1, "play", 12) || Go(h, x => HopCell(x) && At(x, h) < 1, "play", 8);
            if (!went) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_HOP;
            return true;
        }

        // the squares' rows along the chalk, from the first (-.38) to the sixth
        static double HopRow(int k) => -.38 + k * .152;

        // whether a child hops on the chalk at c now (updateHops)
        public bool Hopping(int c) => List.Exists(h => h.Pk == PK_HOP && h.St == "play" && h.Play == c);

        // kidCream(h): ice cream, three at a time, from a cart with a seller (not late in the day nor in the rain): to a free
        // cell of land beside it, not more than a step up or down, two children a cell at most, 20 steps away at most
        public bool Cream(Kid h)
        {
            if (IceCream == null || !folk.CreamOk()) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_CREAM && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= KID_CAP[PK_CREAM]) return false;
            var carts = folk.CellsOf(Folk.T_ICECART).FindAll(q => !lands.Hidden(q) && folk.People.Exists(p => p.Rest && p.Icv == 1 && p.RestC == q));
            if (carts.Count == 0) return false;
            int cart = -1;
            bool went = Go(h, x =>
            {
                if (Hgt(x) < 2 || land.Obj[x] != 0 || land.Bld[x] != 0 || land.BridgeAt[x] != 0 || land.StairCell[x] != 0) return false;
                int xi = x % land.W, xj = x / land.W;
                foreach (int q in carts)
                    if (Math.Abs(q % land.W - xi) + Math.Abs(q / land.W - xj) == 1 && Math.Abs(Hgt(q) - Hgt(x)) <= 1 && At(x, h) < 2) { cart = q; return true; }
                return false;
            }, "play", 20);
            if (!went) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Cart = cart; h.Pk = PK_CREAM; h.Cone = 0;
            return true;
        }

        // netOk(): in the morning and early afternoon, not in the rain (summer is v540's only season)
        public bool NetOk() => EveNow() < .45 && !(Rain != null && Rain(.3));

        // kidNet(h): butterflies, two at a time, on a free cell of meadow (no decoration, building, path, stair, bridge or
        // rock; the maypole's cell is not ported) with no other child, 12 steps away at most
        public bool Net(Kid h)
        {
            if (Nets == null || !NetOk()) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_NET && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= KID_CAP[PK_NET]) return false;
            if (!Go(h, x => Hgt(x) >= 2 && land.Obj[x] == 0 && land.Bld[x] == 0 && land.Path[x] == 0 && land.StairCell[x] == 0 && land.BridgeAt[x] == 0 && land.Rock[x] == 0 && At(x, h) < 1, "play", 12)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_NET;
            h.Nb = new Nets.Fly { St = 1, X = h.X, Y = 0, Z = h.Z, K = 0 }; h.Sw = 0; h.Np = -.75; h.Lc = -1;
            return true;
        }

        // ropeOk(): not late in the day nor in the rain (summer is v540's only season)
        public bool RopeOk() => EveNow() < .62 && !(Rain != null && Rain(.3));

        // kidRope(h): the jump rope, two at a time: to a friend's rope near (12 steps at most), else to a free cell of land
        // (no decoration, building, stair, bridge or rock; the maypole's cell is not ported) with no other child
        public bool Rope(Kid h)
        {
            if (Nets == null || !RopeOk()) return false;   // the rope is drawn with the nets, as updateNets draws it
            var going = List.FindAll(o => o != h && o.Pk == PK_ROPE && o.Play >= 0 && (o.St == "play" || o.St == "walk" && o.Next == "play"));
            if (going.Count >= KID_CAP[PK_ROPE]) return false;
            var mate = going.Find(o => At(o.Play, h) < 2);
            bool went = mate != null ? Go(h, x => x == mate.Play, "play", 12)
                                     : Go(h, x => Hgt(x) >= 2 && land.Obj[x] == 0 && land.Bld[x] == 0 && land.StairCell[x] == 0 && land.BridgeAt[x] == 0 && land.Rock[x] == 0 && At(x, h) < 1, "play", 12);
            if (!went) return false;
            h.Play = mate != null ? mate.Play : h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_ROPE; h.Jp = 1.2 * Math.PI; h.Lc = -1;
            return true;
        }

        // leapOk(): not late in the day nor in the rain (v540 is always summer, so no snow either)
        public bool LeapOk() => EveNow() < .62 && !(Rain != null && Rain(.3));

        // kidLeap(h): leapfrog, a pair at a time: to a friend's game near (12 steps at most); else with a grown child at home
        // within 5 to a free cell of land (no decoration, building, stair, bridge or rock; the maypole's cell is not ported)
        // with no other child, the friend following (14 steps at most)
        public bool Leap(Kid h)
        {
            if (!LeapOk()) return false;
            var going = List.FindAll(o => o != h && o.Pk == PK_LEAP && o.Play >= 0 && (o.St == "play" || o.St == "walk" && o.Next == "play"));
            if (going.Count >= KID_CAP[PK_LEAP]) return false;
            var mate = going.Find(o => At(o.Play, h) < 2);
            if (mate != null) { if (!Go(h, x => x == mate.Play, "play", 12)) return false; h.Play = mate.Play; h.Pk = PK_LEAP; return true; }
            var m = List.Find(o => o != h && o.B != null && o.Ok && o.St == "home" && o.Grow > .9 && Math.Sqrt((o.X - h.X) * (o.X - h.X) + (o.Z - h.Z) * (o.Z - h.Z)) < 5);
            if (m == null) return false;
            if (!Go(h, x => Hgt(x) >= 2 && land.Obj[x] == 0 && land.Bld[x] == 0 && land.StairCell[x] == 0 && land.BridgeAt[x] == 0 && land.Rock[x] == 0 && At(x, h) < 1, "play", 12)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_LEAP; LF.Remove(h.Play);
            int g = h.Play;
            if (Go(m, x => x == g, "play", 14)) { m.Play = g; m.Pk = PK_LEAP; }
            return true;
        }

        // lfStay(h, t): while its friend plays there too, or for six seconds waiting for one
        public bool LfStay(Kid h, double t)
        {
            if (!LeapOk() || land.Obj[h.Play] != 0 || land.Bld[h.Play] != 0) return false;
            return List.Exists(o => o != h && o.Pk == PK_LEAP && o.Play == h.Play && o.Ok && (o.St == "play" || o.St == "walk" && o.Next == "play")) || t - h.T0 < 6;
        }

        // lfRoles(S): the one behind leaps over the one ahead and lands a step in front of it
        static void Roles(LeapGame g)
        {
            int d = g.Dir;
            g.J = g.S[0] * d < g.S[1] * d ? 0 : 1; g.H = 1 - g.J; g.From = g.S[g.J]; g.To = g.S[g.H] + LF_D * d; g.Land = false;
        }

        // lfPose: one bends over (the horse), the other runs up and leaps over its back to land in front and bend over; after
        // two leaps both turn round and leap back, so the pair stays on its cell. The game goes on once a frame (lt), with
        // kidPose's dt; the first leap of each four goes into the chronicle at the fourth.
        void LeapPose(Kid h, double t, int c, double cx, double cz, int i, int j, out double lift, out double hop)
        {
            double dt = pdt;
            if (h.Lf0 != h.T0) { h.Lf0 = h.T0; h.Pt += 8; h.LfT = 0; }
            if (!LF.TryGetValue(c, out var g)) { g = new LeapGame(); LF[c] = g; }
            int n = 0;
            foreach (var o in List) if (o.Pk == PK_LEAP && o.St == "play" && o.Play == c && o.Ok) n++;
            bool pair = n >= 2;
            int q = Math.Min(1, h.Slot);
            double a = TerraMath.Hash(i + 3, j + 11) * 6.283, sa = Math.Sin(a), ca = Math.Cos(a);
            if (g.Lt != t)
            {
                g.Lt = t;
                if (!pair) { g.St = "leap"; g.E = 0; g.Go = false; }
                else
                {
                    if (!g.Go) { g.Go = true; g.St = "leap"; g.E = 0; Roles(g); }
                    g.E += dt;
                    if (g.St == "leap" && !g.Land && g.E >= 1.05) { g.Land = true; LfN++; if (NearCam != null && NearCam(c)) this.Beep(240, .06, .006, "triangle", 170); if (LfN >= 4 && folk.ChronOnce(LEAP_CHRON)) Toast?.Invoke(LEAP_TOAST, 3f); }
                    if (g.St == "leap" && g.E >= 1.7) { g.S[g.J] = g.To; g.N++; g.E = 0; if (g.N % 2 == 0) g.St = "turn"; else Roles(g); }
                    else if (g.St == "turn" && g.E >= 1.4) { g.Dir = -g.Dir; g.St = "leap"; g.E = 0; Roles(g); }
                }
            }
            int d = g.Dir;
            double face = d > 0 ? a : a + Math.PI, e = g.E, s = g.S[q], tg = 0, rot = face;
            lift = double.NaN; hop = 0;
            if (!pair) hop = Math.Sin(t * 1.3 + h.Ph) > .5 ? Math.Abs(Math.Sin(t * 7 + h.Ph)) * .03 : 0;
            else if (g.St == "leap")
            {
                if (q == g.J)
                {
                    if (e < .5) { s = g.From; tg = e > .38 ? .3 : 0; hop = e > .15 && e < .38 ? Math.Abs(Math.Sin((e - .15) * 13.6)) * .03 : 0; }
                    else if (e < 1.05)
                    {
                        double p = (e - .5) / .55, k = p * p * (3 - 2 * p);
                        s = g.From + (g.To - g.From) * k; lift = land.StandY(cx + sa * s, cz + ca * s) + .27 * Math.Sin(Math.PI * p); tg = .5 * Math.Sin(Math.PI * p);
                    }
                    else { s = g.To; tg = e < 1.2 ? .25 : .85; if (e < 1.2) lift = land.StandY(cx + sa * s, cz + ca * s) - .02; }
                }
                else tg = e < 1.05 ? .85 : 0;
            }
            else
            {
                double k = Math.Min(1, Math.Max(0, (e - .3) / .6)), sk = k * k * (3 - 2 * k);
                rot = face + Math.PI * sk; tg = g.S[q] * d > g.S[1 - q] * d ? 0 : e > .9 ? .85 : 0;
            }
            h.LfT += (tg - h.LfT) * Math.Min(1, dt * 9); h.Tilt = h.LfT; h.Rot = rot; h.X = cx + sa * s; h.Z = cz + ca * s;
            if (double.IsNaN(lift) && h.LfT > .5) lift = land.StandY(h.X, h.Z) - .03 * Math.Min(1, h.LfT / .85);
        }

        // hoopOk(): not late in the evening nor in the rain (v540 is always summer)
        public bool HoopOk() => EveNow() < .65 && !(Rain != null && Rain(.3));

        // hpCell(x, h): a free cell of land, not a shore, hidden, nor the maypole's (not ported), with no child; its four
        // neighbours on the map, as high, no building or water, no child
        public bool HpCell(int x, Kid h)
        {
            if (Hgt(x) < 2 || land.Obj[x] != 0 || land.Bld[x] != 0 || land.StairCell[x] != 0 || land.BridgeAt[x] != 0 || land.Rock[x] != 0
                || lands.Hidden(x) || folk.IsShore(x) || At(x, h) > 0) return false;
            int i = x % land.W, j = x / land.W;
            for (int q = 0; q < 4; q++)
            {
                int ni = i + HDX[q], nj = j + HDZ[q];
                if (!land.Inb(ni, nj)) return false;
                int n = land.Idx(ni, nj);
                if (land.Bld[n] != 0 || sites.WaterAt(n) || Hgt(n) != Hgt(x) || At(n, h) > 0) return false;
            }
            return true;
        }

        // kidHoop(h): two at a time, each on a cell of its own 14 steps away at most
        public bool Hoop(Kid h)
        {
            if (!HoopOk()) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_HOOP && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= KID_CAP[PK_HOOP]) return false;
            if (!Go(h, x => HpCell(x, h), "play", 14)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_HOOP; h.Lc = 0; h.Hx = double.NaN;
            return true;
        }

        // the grinder's call: with .8 one of the children at home within 8 of him, kidOrgan(h), four at most (step U578)
        public void CallOrgan(double x, double z)
        {
            var L = List.FindAll(o => o.B != null && o.Ok && o.St == "home" && o.Grow > .9 && TerraMath.JsHypot(o.X - x, o.Z - z) < 8); if (L.Count == 0 || !(R() < .8)) return;
            Organ(L[(int)Math.Floor(R() * L.Count)]);
        }
        public bool Organ(Kid h)
        {
            if (Grinder == null || Grinder.St != "play" || h.Grow < .9 || TerraMath.JsHypot(h.X - Grinder.X, h.Z - Grinder.Z) > 8) return false;
            if (List.FindAll(o => o != h && o.Pk == PK_ORGAN && (o.St == "play" || o.St == "walk" && o.Next == "play")).Count >= KID_CAP[PK_ORGAN] || !Go(h, x => x == Grinder.C, "play", 14)) return false;
            h.Play = Grinder.C; h.Pk = PK_ORGAN; return true;
        }
        // kidBln(h): to the balloon seller, who has called it (step U612)
        public bool Balloon(Kid h)
        {
            if (Seller == null || Seller.St != "sell" || h.Bln != null || h.Grow < .9 || !Go(h, x => x == Seller.C, "play", 16)) return false;
            h.Play = Seller.C; h.Pk = PK_BALLOON; h.BlnG = false; return true;
        }
        // kidLuz(h): after the rain to a puddle more than half full with room for two (step U621)
        public bool Luz(Kid h)
        {
            if (Rainy == null || !Rainy.JumpOk || !Rainy.List.Exists(p => p.S > .5) || !Go(h, x => { var p = Rainy.Here(x); return p != null && p.S > .5 && At(x, h) < 2; }, "play", 14)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_LUZ; h.LuzK = -1; return true;
        }

        // kidBake(h): to the fire with the potatoes, three at most, or to a lawn cell where one may be lit (step U652)
        public bool Bake(Kid h)
        {
            if (Fire == null || !Fire.Room || List.FindAll(o => o != h && o.Pk == PK_POTATO && (o.St == "play" || o.St == "walk" && o.Next == "play")).Count >= KID_CAP[PK_POTATO]) return false;
            if (Fire.C >= 0) { if (!Go(h, x => x == Fire.C, "play", 14)) return false; }
            else { if (Fire.Rest > 0 || !Go(h, x => HpCell(x, h), "play", 14)) return false; Fire.Choose(h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z)); }
            h.Play = Fire.C; h.Pk = PK_POTATO; return true;
        }

        // hpPose: round the cell's middle (.42 out, one way or the other by the cell's hash), the hoop .38 rad ahead on the same
        // circle and turning as it rolls; each lap counted, the third told
        void HoopPose(Kid h, double t, int i, int j, double cx, double cz, double u, out double lift, out double hop)
        {
            const double RAD = .42, w = 1.7;
            double dir = TerraMath.Hash(i + 5, j + 9) < .5 ? 1 : -1, a = u * w * dir, b = a + .38 * dir;
            h.X = cx + Math.Sin(a) * RAD; h.Z = cz + Math.Cos(a) * RAD; h.Rot = Math.Atan2(Math.Cos(a) * dir, -Math.Sin(a) * dir);
            h.Hx = cx + Math.Sin(b) * RAD; h.Hz = cz + Math.Cos(b) * RAD; h.Hr = Math.Atan2(Math.Cos(b) * dir, -Math.Sin(b) * dir); h.Hs = u * w * RAD / .085;
            double lap = Math.Floor(u * w / 6.283);
            if (lap > h.Lc) { h.Lc = lap; HpN++; if (NearCam != null && NearCam(j * land.W + i)) this.Beep(900, .04, .004, "triangle", 700); if (HpN >= 3 && folk.ChronOnce(HOOP_CHRON)) Toast?.Invoke(HOOP_TOAST, 3f); }
            lift = double.NaN; hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .04;
        }

        // updateHoop129: the hoop stands on the ground where it rolls (x, y, z), the stick goes from the child's right hand
        // (px, py, pz) to the back of the hoop (tx, y, tz)
        public bool HoopAt(Kid h, out double x, out double y, out double z, out double px, out double py, out double pz, out double tx, out double tz)
        {
            x = y = z = px = py = pz = tx = tz = 0;
            if (!(h.Pk == PK_HOOP && h.St == "play" && h.Grow > .5 && !double.IsNaN(h.Hx))) return false;
            int c = h.Play, ci = c % land.W, cj = c / land.W;
            double wx = TerraMath.Wdx(ci + .5, cj + .5), wz = TerraMath.Wdz(ci + .5, cj + .5), g = h.Grow, rx = Math.Cos(h.Rot), rz = -Math.Sin(h.Rot);
            x = h.Hx + wx; y = land.StandY(h.Hx, h.Hz) + .085 * g; z = h.Hz + wz;
            px = h.X + wx + rx * .045 * g; pz = h.Z + wz + rz * .045 * g; py = (h.Y != 0 ? h.Y : land.StandY(h.X, h.Z)) + .1 * g;
            tx = h.Hx + wx - Math.Sin(h.Hr) * .07 * g; tz = h.Hz + wz - Math.Cos(h.Hr) * .07 * g;
            return true;
        }

        // topOk(): not late in the evening nor in the rain (v540 is always summer)
        public bool TopOk() => EveNow() < .65 && !(Rain != null && Rain(.3));

        // kidTop(h): two at a time on one cell: to the other one's cell if it has room (14 steps at most), standing across
        // from it; else, when no one plays, to a cell as the hoop takes (hpCell)
        public bool Top(Kid h)
        {
            if (Tops == null || !TopOk()) return false;
            var G = List.FindAll(o => o != h && o.Pk == PK_TOP && (o.St == "play" || o.St == "walk" && o.Next == "play"));
            if (G.Count >= 2) return false;
            var mate = G.Count == 1 && At(G[0].Play, h) < 2 ? G[0] : null;
            if (mate != null) { if (!Go(h, x => x == mate.Play, "play", 14)) return false; h.Slot = 1 - mate.Slot; }
            else { if (G.Count > 0 || !Go(h, x => HpCell(x, h), "play", 14)) return false; h.Slot = 0; }
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_TOP; h.Tq = null;
            return true;
        }

        // tpPose: the two stand .24 either side of the cell's middle along the cell's own axis, facing each other; a child
        // bobs while it winds its top, and now and then while its top spins
        void TopPose(Kid h, double t, int i, int j, double cx, double cz, out double lift, out double hop)
        {
            double a = TerraMath.Hash(i + 3, j + 11) * Math.PI, sg = h.Slot != 0 ? 1 : -1, ax = Math.Sin(a), az = Math.Cos(a);
            h.X = cx + ax * .24 * sg; h.Z = cz + az * .24 * sg; h.Rot = Math.Atan2(-ax * sg, -az * sg);
            var q = h.Tq;
            lift = double.NaN;
            hop = q != null && q.St == "wind" ? Math.Abs(Math.Sin(t * 14 + h.Ph)) * .012
                : q != null && q.St == "spin" && Math.Sin(t * 1.7 + h.Ph) > .85 ? Math.Abs(Math.Sin(t * 9 + h.Ph)) * .035 : 0;
        }

        // planeOk(): as the hoop, with some wind
        public bool PlaneOk() => HoopOk() && Wind != null && Wind.S > .3;

        // kidPlane(h): two at a time, each on a cell as the hoop takes, 14 steps away at most
        public bool Plane(Kid h)
        {
            if (!PlaneOk()) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_PLANE && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= PL_N) return false;
            if (!Go(h, x => HpCell(x, h), "play", 14)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_PLANE; h.PlA = null; h.Plk = -1; h.Pp = null;
            return true;
        }

        // plPose: the throw line runs with the wind through the cell (from .5 upwind to .55 downwind), set at the first pose.
        // Every 4.6 s: turn round, lean back, throw; the plane climbs and glides banking to the far end (2 s) and lies there,
        // the child runs to it, bends down and picks it up; the next throw goes back the other way. Each throw is counted,
        // the third told.
        void PlanePose(Kid h, double t, int i, int j, double cx, double cz, double u, out double lift, out double hop)
        {
            if (h.PlA == null)
            {
                double wa = Wind != null ? Wind.A : 0, wx = Math.Sin(wa), wz = Math.Cos(wa);
                h.PlA = new[] { cx - wx * .5, cz - wz * .5 }; h.PlB = new[] { cx + wx * .55, cz + wz * .55 };
            }
            const double PER = 4.6;
            double k = Math.Floor(u / PER), v = u - k * PER;
            bool back = k % 2 != 0;
            double[] fr = back ? h.PlB : h.PlA, to = back ? h.PlA : h.PlB;
            double ex = to[0] - fr[0], ez = to[1] - fr[1], el = Math.Sqrt(ex * ex + ez * ez);
            if (el == 0) el = 1;
            double dx = ex / el, dz = ez / el, rot = Math.Atan2(dx, dz), g = h.Grow, sd = TerraMath.Hash(i + k * 7, j + 3) < .5 ? 1 : -1;
            double sx = fr[0] + dx * .1, sz = fr[1] + dz * .1, gx = to[0] - dx * .1, gz = to[1] - dz * .1;
            hop = 0; lift = double.NaN;
            if (v < 2.6) { h.X = sx; h.Z = sz; h.Rot = rot + (k > 0 && v < .35 ? Math.PI * (1 - v / .35) : 0); h.Tilt = v > .3 && v < .6 ? -.2 : v >= .6 && v < .95 ? .28 * (1 - (v - .6) / .35) : 0; }
            else if (v < 4) { double e = (v - 2.6) / 1.4, s3 = e * e * (3 - 2 * e); h.X = sx + (gx - sx) * s3; h.Z = sz + (gz - sz) * s3; h.Rot = rot; hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .04; }
            else { h.X = gx; h.Z = gz; h.Rot = rot; h.Tilt = Math.Sin(Math.PI * (v - 4) / .6) * .55; }
            double rx = Math.Cos(h.Rot), rz = -Math.Sin(h.Rot), hy = land.StandY(h.X, h.Z);
            if (v < .6)
            {
                double b = v > .3 ? .03 : 0;
                h.Pp = new[] { h.X + rx * .05 * g - dx * b, hy + (.15 + (v > .3 ? .03 : 0)) * g, h.Z + rz * .05 * g - dz * b, rot, -.3, 0 };
            }
            else if (v < 2.6)
            {
                double e = (v - .6) / 2, f = 1 - Math.Pow(1 - e, 1.5), lat = Math.Sin(Math.PI * e) * .16 * sd, px = fr[0] + ex * f + dz * lat, pz = fr[1] + ez * f - dx * lat;
                double gy = land.StandY(px, pz) + .012, y0 = (1 - e) * (.15 * g + hy - gy) + .3 * Math.Sin(Math.PI * Math.Pow(e, .8));
                double e2 = Math.Min(1, e + .02), f2 = 1 - Math.Pow(1 - e2, 1.5), y2 = (1 - e2) * (.15 * g + hy - gy) + .3 * Math.Sin(Math.PI * Math.Pow(e2, .8)), hd = Math.Max(.001, (f2 - f) * el);
                h.Pp = new[] { px, gy + y0, pz, rot + Math.Cos(Math.PI * e) * .5 * sd, -Math.Atan2(y2 - y0, hd) * .8, Math.Cos(Math.PI * e) * .5 * sd };
                if (h.Plk < k) { h.Plk = (int)k; PlN++; if (NearCam != null && NearCam(h.Play)) this.Beep(600, .2, .003, "sine", 1100); if (PlN >= 3 && folk.ChronOnce(PLANE_CHRON)) Toast?.Invoke(PLANE_TOAST, 3f); }
            }
            else if (v < 4.4) h.Pp = new[] { to[0], land.StandY(to[0], to[1]) + .014, to[1], rot + .4 * sd, .08, .3 * sd };
            else
            {
                double e = (v - 4.4) / .2;
                h.Pp = new[] { to[0] + (h.X + rx * .05 * g - to[0]) * e, land.StandY(to[0], to[1]) + .014 + .13 * g * e, to[1] + (h.Z + rz * .05 * g - to[1]) * e, rot + .4 * sd * (1 - e), .08, .3 * sd * (1 - e) };
                if (v > 4.5) hop = 0;
            }
        }

        // updatePlane131: where the plane is drawn (the cell's warp added), turned YXZ by (pitch, yaw, roll), scaled by the child
        public bool PlaneAt(Kid h, out double x, out double y, out double z)
        {
            x = y = z = 0;
            if (!(h.Pk == PK_PLANE && h.St == "play" && h.Grow > .5 && h.Pp != null)) return false;
            int c = h.Play, ci = c % land.W, cj = c / land.W;
            x = h.Pp[0] + TerraMath.Wdx(ci + .5, cj + .5); y = h.Pp[1]; z = h.Pp[2] + TerraMath.Wdz(ci + .5, cj + .5);
            return true;
        }

        // kidBall(h): four at most in two games; to a lone child's game 10 steps away at most, else (while there are fewer
        // than two games) to a cell as the hoop takes with no game, 14 steps away at most
        public bool Ball(Kid h)
        {
            if (!HoopOk()) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_BALL && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= MJ_N * 2) return false;
            Func<int, bool> join = x => MJ.ContainsKey(x) && At(x, h) == 1 && List.Exists(o => o != h && o.Pk == PK_BALL && o.Play == x);
            if (!Go(h, join, "play", 10) && (MJ.Count >= MJ_N || !Go(h, x => HpCell(x, h) && !MJ.ContainsKey(x), "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_BALL;
            if (!MJ.ContainsKey(c)) { int i = c % land.W, j = c / land.W; MJ[c] = new BallGame { A = TerraMath.Hash(i + 9, j + 4) * Math.PI, T1 = Now, T2 = Now }; }
            return true;
        }

        // mjCalc(c, t): alone, a child runs round the cell (.38 out, 1.5 rad/s) kicking the ball every 1.2 s, the ball going
        // ahead to where the next kick comes; two stand .42 either side along the cell's axis and pass every 2.2 s (wind-up,
        // the kick at .35 s, the ball rolling to the other's feet by 1.5 s, stopped with a tap). Each kick is counted; a pass
        // once there are four kicks goes into the chronicle.
        public BallGame BallCalc(int c, double t)
        {
            if (!MJ.TryGetValue(c, out var S)) return null;
            if (S.Ct == t) return S;
            int i = c % land.W, j = c / land.W;
            double cx = i + .5, cz = j + .5;
            var P = new List<Kid>();
            foreach (var o in List) if (o.Pk == PK_BALL && o.St == "play" && o.Play == c) P.Add(o);
            for (int a = 1; a < P.Count; a++)   // by slot, keeping the order otherwise (the prototype's sort is stable)
            {
                var y = P[a]; int b = a - 1;
                while (b >= 0 && P[b].Slot > y.Slot) { P[b + 1] = P[b]; b--; }
                P[b + 1] = y;
            }
            int m = Math.Min(2, P.Count);
            S.K.Clear(); S.HasBall = false;
            if (m != S.M)
            {
                if (m == 1) { var h0 = P[0]; S.A0 = Math.Atan2(h0.X - cx, h0.Z - cz); if (double.IsNaN(S.A0) || double.IsInfinity(S.A0)) S.A0 = 0; S.T1 = t; }
                if (m == 2) S.T2 = t;
                S.M = m; S.Kk = -1;
            }
            if (m == 1)
            {
                var h = P[0];
                const double W1 = 1.5, PER = 1.2, RAD = .38;
                double d = TerraMath.Hash(i + 5, j + 9) < .5 ? 1 : -1, uu = t - S.T1, k = Math.Floor(uu / PER), x = (uu - k * PER) / PER;
                double A = S.A0 + d * W1 * uu, B = S.A0 + d * (W1 * k * PER + .2 + W1 * PER * (1 - (1 - x) * (1 - x)));
                S.K[h] = new BallPose { X = cx + Math.Sin(A) * RAD, Z = cz + Math.Cos(A) * RAD, Rot = Math.Atan2(Math.Cos(A) * d, -Math.Sin(A) * d), Tilt = x < .12 ? .18 : 0, Hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .04 };
                S.HasBall = true; S.Bx = cx + Math.Sin(B) * RAD; S.Bz = cz + Math.Cos(B) * RAD; S.Bry = Math.Atan2(Math.Cos(B) * d, -Math.Sin(B) * d); S.Bspin = (B - S.A0) * d * RAD / .05;
                if (k != S.Kk) { S.Kk = k; if (k > 0) { MjN++; if (NearCam != null && NearCam(c)) this.Beep(170, .05, .006, "triangle", 120); } }
            }
            else if (m == 2)
            {
                const double PER2 = 2.2;
                double ax = Math.Sin(S.A), az = Math.Cos(S.A), uu = t - S.T2, n = Math.Floor(uu / PER2), q = uu - n * PER2;
                int odd = (int)(n % 2);
                Kid H = P[odd], Rv = P[1 - odd];
                double s1 = odd != 0 ? 1 : -1, kpx = cx + ax * .42 * s1, kpz = cz + az * .42 * s1, rpx = cx + ax * .42 * -s1, rpz = cz + az * .42 * -s1;
                double ddx = rpx - kpx, ddz = rpz - kpz, dl = Math.Sqrt(ddx * ddx + ddz * ddz);
                if (dl == 0) dl = 1;
                double ux = (rpx - kpx) / dl, uz = (rpz - kpz) / dl, L = dl - .2;
                double f = q < .35 ? 0 : q < 1.5 ? 1 - Math.Pow(1 - (q - .35) / 1.15, 2) : 1;
                S.K[H] = new BallPose { X = kpx, Z = kpz, Rot = Math.Atan2(ux, uz), Tilt = q > .12 && q < .35 ? -.15 : q >= .35 && q < .6 ? .22 * (1 - (q - .35) / .25) : 0, Hop = q > .6 && q < 1.2 ? Math.Abs(Math.Sin(t * 9 + H.Ph)) * .02 : 0 };
                S.K[Rv] = new BallPose { X = rpx, Z = rpz, Rot = Math.Atan2(-ux, -uz), Tilt = q > 1.35 && q < 1.6 ? .14 : 0, Hop = q > .5 && q < 1.3 ? Math.Abs(Math.Sin(t * 10 + Rv.Ph)) * .04 : 0 };
                S.HasBall = true; S.Bx = kpx + ux * (.1 + L * f); S.Bz = kpz + uz * (.1 + L * f); S.Bry = Math.Atan2(ux, uz); S.Bspin = (n * L + L * f) / .05;
                if (q >= .35 && n != S.Kk) { S.Kk = n; MjN++; if (NearCam != null && NearCam(c)) this.Beep(170, .05, .006, "triangle", 120); if (MjN >= 4 && folk.ChronOnce(BALL_CHRON)) Toast?.Invoke(BALL_TOAST, 3f); }
            }
            foreach (var o in P)
                if (!S.K.ContainsKey(o)) S.K[o] = new BallPose { X = cx + (o.Slot % 2 != 0 ? .25 : -.25), Z = cz + .3, Rot = 0, Tilt = 0, Hop = Math.Abs(Math.Sin(t * 6 + o.Ph)) * .04 };
            S.Ct = t;
            return S;
        }

        // mjPose
        void BallKid(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            var S = BallCalc(c, t);
            lift = double.NaN;
            if (S == null || !S.K.TryGetValue(h, out var q)) { h.X = cx; h.Z = cz; hop = 0; return; }
            h.X = q.X; h.Z = q.Z; h.Rot = q.Rot; h.Tilt = q.Tilt; hop = q.Hop;
        }

        // updateBall136: a game no child plays or goes to any more is dropped
        public void DropBalls()
        {
            var gone = new List<int>();
            foreach (var kv in MJ)
                if (!List.Exists(o => o.Pk == PK_BALL && o.Play == kv.Key && (o.St == "play" || o.St == "walk" && o.Next == "play"))) gone.Add(kv.Key);
            foreach (var g in gone) MJ.Remove(g);
        }

        // updateBall136: the ball on the ground where it rolls (the cell's warp added), heading ry and rolled by spin, as big
        // as the smallest child playing there
        public bool BallAt(int c, double t, out double x, out double y, out double z, out double ry, out double spin, out double g)
        {
            x = y = z = ry = spin = 0; g = double.PositiveInfinity;
            var S = BallCalc(c, t);
            if (S == null || !S.HasBall) return false;
            foreach (var o in List) if (o.Pk == PK_BALL && o.Play == c && o.St == "play") g = Math.Min(g, o.Grow);
            int i = c % land.W, j = c / land.W;
            x = S.Bx + TerraMath.Wdx(i + .5, j + .5); y = land.StandY(S.Bx, S.Bz) + .05 * g; z = S.Bz + TerraMath.Wdz(i + .5, j + .5); ry = S.Bry; spin = S.Bspin;
            return true;
        }

        // tagOk(): as the hoop (the winter's middle, when it would not be played, never comes in v540's summer)
        public bool TagOk() => EveNow() < .65 && !(Rain != null && Rain(.3));

        // kidTag(h): eight at most in two games; to a game with one to three children 12 steps away at most, else (while there
        // are fewer than two games) to a cell as the hoop takes with no game, 14 steps away at most
        public bool Tag(Kid h)
        {
            if (!TagOk()) return false;
            int n = 0;
            foreach (var o in List) if (o != h && o.Pk == PK_TAG && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            if (n >= TG_N * 4) return false;
            Func<int, bool> join = x => TG.ContainsKey(x) && At(x, h) >= 1 && At(x, h) < 4;
            if (!Go(h, join, "play", 12) && (TG.Count >= TG_N || !Go(h, x => HpCell(x, h) && !TG.ContainsKey(x), "play", 14))) return false;
            int c = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = c; h.Pk = PK_TAG;
            if (!TG.ContainsKey(c)) TG[c] = new TagGame();
            return true;
        }

        // tgCalc(c, t, dt): each newcomer starts somewhere within .45 of the middle; one alone drifts to the middle facing the
        // camera's target. Of two or more, one is «it» (chosen at random); after .9 s it runs at .95 to the nearest (not the
        // one who just tagged it, for 1.5 s, while there are three); those within .75 of it run off at .8, along the edge
        // when it is near, the rest wander at .25; all within .62 of the middle. A touch (.12) passes «it» on; the third tag
        // goes into the chronicle.
        public TagGame TagCalc(int c, double t, double dt)
        {
            if (!TG.TryGetValue(c, out var S)) return null;
            if (S.Ct == t) return S;
            S.Ct = t;
            int i = c % land.W, j = c / land.W;
            double cx = i + .5, cz = j + .5;
            const double RAD = .62;
            var P = new List<Kid>();
            foreach (var o in List) if (o.Pk == PK_TAG && o.St == "play" && o.Play == c) P.Add(o);
            var gone = new List<Kid>();
            foreach (var o in S.P.Keys) if (!P.Contains(o)) gone.Add(o);
            foreach (var o in gone) S.P.Remove(o);
            foreach (var o in P)
                if (!S.P.ContainsKey(o)) { double a = Mr() * 6.283, r = .15 + Mr() * .3; S.P[o] = new TagPos { X = Math.Sin(a) * r, Z = Math.Cos(a) * r, Ry = a, Wa = Mr() * 6.283 }; }
            if (P.Count < 2)
            {
                S.It = null;
                foreach (var o in P) { var q0 = S.P[o]; q0.X *= 1 - Math.Min(1, dt * 2); q0.Z *= 1 - Math.Min(1, dt * 2); q0.Vx = q0.Vz = 0; q0.Ry = Math.Atan2(CamX() - cx, CamZ() - cz); }
                return S;
            }
            if (S.It == null || !P.Contains(S.It)) { S.It = P[(int)Math.Floor(Mr() * P.Count)]; S.Fr = t + .9; }
            var it = S.It; var qi = S.P[it]; dt = Math.Min(dt, .1);
            foreach (var h in P)
            {
                var q = S.P[h]; double dx = 0, dz = 0, sp = 0;
                if (h == it)
                {
                    if (t > S.Fr)
                    {
                        TagPos best = null; double bd = 1e9;
                        foreach (var o in P)
                        {
                            if (o == it || o == S.Prev && t < S.Fr + 1.5 && P.Count > 2) continue;
                            var p = S.P[o]; double d = Hyp(p.X - q.X, p.Z - q.Z);
                            if (d < bd) { bd = d; best = p; }
                        }
                        if (best != null) { dx = best.X - q.X; dz = best.Z - q.Z; sp = .95; }
                    }
                }
                else
                {
                    double ex = q.X - qi.X, ez = q.Z - qi.Z, d = Hyp(ex, ez);
                    if (d < .75 && t > S.Fr - .5)
                    {
                        double dd = d != 0 ? d : 1;
                        dx = ex / dd; dz = ez / dd;
                        double r = Hyp(q.X, q.Z);
                        if (r > RAD * .7)
                        {
                            double tx = -q.Z / r, tz = q.X / r, sg = tx * dx + tz * dz >= 0 ? 1 : -1;
                            dx = dx * .3 + tx * sg; dz = dz * .3 + tz * sg; dx -= q.X / r * .6; dz -= q.Z / r * .6;
                        }
                        sp = .8;
                    }
                    else { q.Wa += (Mr() - .5) * dt * 3; dx = Math.Sin(q.Wa) - q.X * 1.5; dz = Math.Cos(q.Wa) - q.Z * 1.5; sp = .25; }
                }
                double dl = Hyp(dx, dz);
                if (dl > 1e-4) { dx /= dl; dz /= dl; }
                double k = Math.Min(1, dt * 6);
                q.Vx += (dx * sp - q.Vx) * k; q.Vz += (dz * sp - q.Vz) * k; q.X += q.Vx * dt; q.Z += q.Vz * dt;
                double rr = Hyp(q.X, q.Z);
                if (rr > RAD) { q.X *= RAD / rr; q.Z *= RAD / rr; }
                if (Hyp(q.Vx, q.Vz) > .05) q.Ry = Math.Atan2(q.Vx, q.Vz);
            }
            if (t > S.Fr)
            {
                foreach (var o in P)
                {
                    if (o == it || o == S.Prev && t < S.Fr + 1.5) continue;
                    var p = S.P[o];
                    if (Hyp(p.X - qi.X, p.Z - qi.Z) < .12)
                    {
                        S.Prev = it; S.It = o; S.Fr = t + .9; S.N++; TgN++; p.Vx = p.Vz = 0;
                        if (NearCam != null && NearCam(c)) { this.Beep(1250, .12, .006, "triangle", 1650); this.Beep(1500, .1, .004, "triangle", 1900, .12); }
                        if (TgN >= 3 && folk.ChronOnce(TAG_CHRON)) Toast?.Invoke(TAG_TOAST, 3f);
                        break;
                    }
                }
            }
            return S;
        }

        // tgPose: «it» stands bobbing before it may chase; with no «it» (alone) they bob in place; running leans with speed
        void TagPose(Kid h, double t, int c, double cx, double cz, out double lift, out double hop)
        {
            lift = double.NaN;
            var S = TagCalc(c, t, pdt);
            if (S == null || !S.P.TryGetValue(h, out var q)) { h.X = cx; h.Z = cz; hop = 0; return; }
            h.X = cx + q.X; h.Z = cz + q.Z; h.Rot = q.Ry;
            double v = Hyp(q.Vx, q.Vz);
            if (S.It == h && t < S.Fr) { h.Tilt = 0; hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .03; return; }
            if (S.It == null) { hop = Math.Abs(Math.Sin(t * 7 + h.Ph)) * .05; return; }
            h.Tilt = Math.Min(.18, v * .2); hop = Math.Abs(Math.Sin(t * 14 + h.Ph)) * Math.Min(.05, v * .06);
        }

        // updateTag137: a game no child plays or goes to any more is dropped
        public void DropTags()
        {
            var gone = new List<int>();
            foreach (var kv in TG)
                if (!List.Exists(o => o.Pk == PK_TAG && o.Play == kv.Key && (o.St == "play" || o.St == "walk" && o.Next == "play"))) gone.Add(kv.Key);
            foreach (var g in gone) TG.Remove(g);
        }

        // updateTag137: the red cap on «it»'s head (.235 up, the cell's warp added), leaning and turned with it, as big as it
        public bool TagCap(int c, out double x, out double y, out double z, out double tilt, out double rot, out double g)
        {
            x = y = z = tilt = rot = g = 0;
            if (!TG.TryGetValue(c, out var S)) return false;
            var h = S.It;
            if (h == null || h.St != "play" || h.Grow < .5) return false;
            int i = c % land.W, j = c / land.W;
            g = h.Grow;
            x = h.X + TerraMath.Wdx(i + .5, j + .5); y = (h.Y != 0 ? h.Y : land.StandY(h.X, h.Z)) + .235 * g; z = h.Z + TerraMath.Wdz(i + .5, j + .5);
            tilt = h.Tilt; rot = h.Rot;
            return true;
        }

        // whether a child waits at the cart on c for its cone (icFolk: the seller bends over the cart)
        public bool ConeWait(int c, double t) => List.Exists(h => h.Pk == PK_CREAM && h.St == "play" && h.Cart == c && h.Cone == 0 && t - h.T0 > 1.2);

        // kidTryPlay(h): the puddles six times in ten (the school, the maypole and the ice before them are not ported or
        // wintry), soap bubbles three times in ten (step U102; the winter games between never start), then a playground
        // decoration with room (the other named games come in the next steps)
        // kidSchool (step U648)
        // step U901: on the campaign's islands the school often stands across a bridge or two, farther than the page's sixty cells, and then it stayed empty: no lesson, no bell, no break
        int SchoolWay => folk.Climbs ? 120 : 60;
        bool GoSchool(Kid h)
        {
            var S = School.House(); if (S == null) return false; var gates = School.Gates(S); if (!Go(h, gates.Contains, "play", SchoolWay)) return false;
            h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = PK_SCHOOL; h.SchIn = h.SchE = h.SchX = false; return true;
        }

        bool TryPlay(Kid h)
        {
            if (Fair) return TryFair(h);   // step U674
            if (School != null && School.Time && R() < .75 && GoSchool(h)) return true;
            if (Fire != null && Fire.Room && R() < .5 && Bake(h)) return true;   // step U652
            if (Puddles != null && Puddles.List.Count > 0 && R() < .6 && Puddle(h)) return true;
            if (Bubbles != null && R() < .3 && Bubble(h)) return true;
            if (Hops != null && R() < .3 && Hop(h)) return true;   // step U103
            if (IceCream != null && R() < .5 && Cream(h)) return true;   // step U105
            if (Nets != null && R() < .3 && Net(h)) return true;   // step U106
            if (Nets != null && R() < .3 && Rope(h)) return true;   // step U107
            if (Leapfrog && R() < .3 && Leap(h)) return true;       // step U108
            if (RollHoops && R() < .3 && Hoop(h)) return true;      // step U109
            if (Tops != null && R() < .3 && Top(h)) return true;     // step U110
            if (PaperPlanes && R() < .3 && Plane(h)) return true;    // step U111
            if (Balls && R() < .3 && Ball(h)) return true;           // step U112
            if (PlayTag && R() < .35 && Tag(h)) return true;         // step U113 (the glider before it needs the winter)
            if (PlayBlind && R() < .3 && Blind(h)) return true;      // step U114 (Core/KidsLawn)
            if (Puppets != null && R() < .6 && Puppet(h)) return true;   // step U115
            if (StoryWalk && R() < .7 && StoryBench(h)) return true;      // step U116 (Maslenitsa before it is in late winter)
            if (PlayHide && R() < .25 && Hide(h)) return true;       // step U117
            if (Papers != null && R() < .35 && Paper(h)) return true;    // step U118
            if (PlaySack && R() < .3 && Sack(h)) return true;           // step U119
            if (PlayMor && R() < .3 && Mor(h)) return true;             // step U120
            if (PlayRez && R() < .3 && Rez(h)) return true;             // step U121
            if (PlayKar && R() < .3 && Kar(h)) return true;             // step U122
            if (PlayRuc && R() < .3 && Ruc(h)) return true;             // step U123
            if (PlayGus && R() < .3 && Gus(h)) return true;             // step U124 (the winter hockey before it is left out)
            if (PlayTel && R() < .3 && Tel(h)) return true;             // step U125
            if (PlaySht && R() < .3 && Sht(h)) return true;             // step U126
            if (PlayCep && R() < .3 && Cep(h)) return true;             // step U127
            if (PlayUdo && R() < .3 && Udo(h)) return true;             // step U128
            if (PlayKosh && R() < .3 && Kosh(h)) return true;           // step U129
            if (PlayLap && R() < .3 && Lap(h)) return true;             // step U130
            if (PlayGrl && R() < .3 && Grl(h)) return true;             // step U131
            if (PlayZay && R() < .35 && Zay(h)) return true;            // step U132
            if (Rainy != null && R() < .6 && Luz(h)) return true;       // step U621
            if (PlayVyb && R() < .3 && Vyb(h)) return true;             // step U133
            if (PlayMel && R() < .3 && Mel(h)) return true;             // step U134 (kidTsg before it is a winter game)
            if (PlayHut && R() < .25 && Hut(h)) return true;            // step U135
            if (PlayLsh && R() < .3 && Lsh(h)) return true;             // step U136
            if (PlayWhb && R() < (WHB.Count > 0 ? .85 : .25) && Whb(h)) return true;   // step U137
            if (PlayChz && R() < .3 && Chz(h)) return true;   // step U143
            if (PlayBrz && R() < .4 && Brz(h)) return true;   // step U138
            if (PlayTdp && R() < .35 && Tdp(h)) return true;   // step U139
            if (PlayCastle && R() < .35 && Castle(h)) return true;   // step U140 (kidSnf before it, a winter game, is left out)
            if (PlaySkip && R() < .35 && Skip(h)) return true;       // step U141
            if (PlayKite && R() < .4 && Kite(h)) return true;        // step U142 (the fair after it is not ported)
            bool any = false;
            for (int c = 0; c < land.N && !any; c++) if (Toy(land.Obj[c])) any = true;
            if (!any) return false;
            if (!Go(h, x => { int pk = PlayKind(x); return pk != 0 && At(x, h) < KID_CAP[pk]; }, "play", 16)) return false;
            int g = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z);
            h.Play = g; h.Pk = PlayKind(g);
            return true;
        }

        // carAng(c, t): how far the carousel has turned
        public static double CarAng(int c, int w, double t) => t * .8 + TerraMath.Hash(c % w + 3, c / w + 7) * 6.283;

        public readonly Dictionary<int, double> SawTh = new Dictionary<int, double>();   // sawTh: each seesaw's tilt

        // updateSeesaws (the beam's part): with two on it the beam goes up and down, with one it tips down at that child's
        // end, empty it rests on one end; it eases toward that four times a second
        public void UpdateSeesaws(double dt, double t)
        {
            foreach (int c in folk.CellsOf(T_SEESAW))
            {
                if (lands.Hidden(c)) continue;
                int i = c % land.W, j = c / land.W, n = 0; Kid one = null;
                foreach (var h in List) if (h.B != null && h.Ok && h.St == "play" && h.Pk == 47 && h.Play == c) { if (n == 0) one = h; n++; }
                double hs = TerraMath.Hash(i + 3, j + 11);
                double tg = n >= 2 ? .27 * Math.Sin(t * 1.9 + hs * 6) : n == 1 ? -(one.Slot % 2 == 1 ? 1 : -1) * .27 : (hs > .5 ? .27 : -.27);
                if (!SawTh.TryGetValue(c, out double th)) th = tg;
                th += (tg - th) * Math.Min(1, dt * 4); SawTh[c] = th;
                if (n >= 2) folk.ChronOnce("saw1");
            }
        }

        // kidPose(h, t, dt): where it is while it plays; lift NaN stands it on the ground
        public void Pose(Kid h, double t, out double lift, out double hop)
        {
            int c = h.Play, i = c % land.W, j = c / land.W;
            double cx = i + .5, cz = j + .5, u = t - h.T0, cy = land.CurY[c];
            lift = double.NaN; hop = 0;
            if (h.Pk == PK_PUDDLE)
            {
                var p = Puddles?.Find(c);
                double px = p != null ? p.X : cx, pz = p != null ? p.Z : cz, a = u * .5 + h.Slot * Math.PI + h.Ph, o = .16;
                h.X = px + Math.Sin(a) * o; h.Z = pz + Math.Cos(a) * o; h.Rot = a + Math.PI / 2;
                double ph = Math.Floor((t * 4.4 + h.Ph) / Math.PI);
                if (h.Pn != ph)
                {
                    if (!double.IsNaN(h.Pn) && p != null && p.S > .25)
                    {
                        Clods?.Puff(h.X + TerraMath.Wdx(cx, cz), land.StandY(h.X, h.Z) + .03, h.Z + TerraMath.Wdz(cx, cz));
                        PudJumps++; folk.ChronOnce(Puddles.CHRON);
                    }
                    h.Pn = ph;
                }
                hop = Math.Abs(Math.Sin(t * 4.4 + h.Ph)) * .17;
                return;
            }
            if (h.Pk == PK_BUBBLE)   // step U102: side by side, facing the wind; the wand dips for a second, then six bubbles
            {
                double o = h.Slot % 2 == 1 ? .18 : -.18, cyc = Math.Floor((u + h.Slot * 1.9) / 4.2), v = (u + h.Slot * 1.9) % 4.2;
                h.X = cx + o; h.Z = cz + (h.Slot % 2 == 1 ? .1 : -.1); h.Rot = (Wind != null ? Wind.A : 0) + Math.Sin(t * .7 + h.Ph) * .4;
                if (v < 1) { lift = land.StandY(h.X, h.Z) - .03; return; }
                if (h.Lc != cyc && v >= 1.1) { h.Lc = cyc; Bubbles?.Blow(h.X + Math.Sin(h.Rot) * .13, land.StandY(h.X, h.Z) + .26, h.Z + Math.Cos(h.Rot) * .13); }
                if (v > 2.8 && v < 3.6) hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .05;
                return;
            }
            if (h.Pk == PK_HOP)   // step U103: hop square by square to the half-moon, turn, hop back, then wait aside
            {
                var D = Hops != null ? Hops.Find(c) ?? Hops.Draw(c) : null;
                double a = D != null ? D.A : 0, v = (u + h.Slot * 6.5) % 13, s0 = -.56, lx = 0, hp = 0;
                h.Rot = a;
                if (v < 1.2) { s0 = -.56; hp = v > .6 && v < .8 ? .03 : 0; }
                else if (v < 3.9)
                {
                    double q = (v - 1.2) / .45; int k = (int)Math.Min(5, Math.Floor(q));
                    double e = q - k, A0 = k != 0 ? HopRow(k - 1) : -.56;
                    s0 = A0 + (HopRow(k) - A0) * e; hp = Math.Sin(Math.PI * e) * .12;
                }
                else if (v < 4.5) { s0 = HopRow(5); h.Rot = a + Math.PI * Math.Min(1, (v - 3.9) / .4); }
                else if (v < 7.2)
                {
                    double q = (v - 4.5) / .45; int k = (int)Math.Min(5, Math.Floor(q));
                    double e = q - k, A0 = HopRow(5 - k), B0 = k < 5 ? HopRow(4 - k) : -.56;
                    s0 = A0 + (B0 - A0) * e; hp = Math.Sin(Math.PI * e) * .12; h.Rot = a + Math.PI;
                }
                else { s0 = -.1 + (h.Slot % 2 == 1 ? .14 : -.14); lx = .3; h.Rot = a - Math.PI / 2; hp = Math.Sin(t * .9 + h.Ph) > .5 ? Math.Abs(Math.Sin(t * 6 + h.Ph)) * .05 : 0; }
                h.X = cx + Math.Sin(a) * s0 + Math.Cos(a) * lx; h.Z = cz + Math.Cos(a) * s0 - Math.Sin(a) * lx;
                hop = hp; return;
            }
            if (h.Pk == PK_ROPE)   // step U107: side by side across the cell's own turn; the rope over and under nine times in 5.6 s, then a rest
            {
                double ra = TerraMath.Hash(i + 3, j + 11) * 6.283, ro = h.Slot % 2 == 1 ? .2 : -.2, rw = u + h.Slot * 1.7, rcyc = Math.Floor(rw / 7.6), rv = rw % 7.6;
                h.X = cx + Math.Cos(ra) * ro; h.Z = cz - Math.Sin(ra) * ro; h.Rot = ra;
                if (rv >= 5.6) { h.Jp = 1.2 * Math.PI; hop = rv > 5.6 + .6 && rv < 5.6 + 1.1 ? Math.Abs(Math.Sin((rv - 5.6) * 9)) * .025 : 0; return; }
                double rph = 1.2 * Math.PI + rv / 5.6 * 9 * 2 * Math.PI, pass = Math.Floor((rph - Math.PI) / (2 * Math.PI)), key = rcyc * 20 + pass;
                h.Jp = rph;
                if (pass >= 1 && h.Lc != key) { h.Lc = key; JrN++; if (NearCam != null && NearCam(c)) this.Beep(1500, .025, .0045, "triangle", 1100); if (JrN >= 12 && folk.ChronOnce(ROPE_CHRON)) Toast?.Invoke(ROPE_TOAST, 3f); }
                hop = .075 * Math.Pow(Math.Max(0, -Math.Cos(rph)), 3);
                return;
            }
            if (h.Pk == PK_SCHOOL && School != null) { School.Pose(h, t, pdt, out lift, out hop); return; }   // step U648
            if (h.Pk == PK_POTATO && Fire != null) { Fire.Pose(h, t, c, cx, cz, out lift, out hop); return; }   // step U652
            if (h.Pk == PK_LEAP) { LeapPose(h, t, c, cx, cz, i, j, out lift, out hop); return; }   // step U108
            if (h.Pk == PK_ORGAN && Grinder != null) { Grinder.Dance(h.Slot, t - h.T0, t, cx, cz, out h.X, out h.Z, out h.Rot, out hop); return; }   // step U578
            if (h.Pk == PK_BALLOON && Seller != null) { Seller.Pose(h, t, cx, cz, out hop); return; }   // step U612
            if (h.Pk == PK_LUZ && Rainy != null) { Rainy.Pose(h, t, cx, cz, out hop); return; }         // step U621
            if (h.Pk == PK_HOOP) { HoopPose(h, t, i, j, cx, cz, u, out lift, out hop); return; }   // step U109
            if (h.Pk == PK_TOP) { TopPose(h, t, i, j, cx, cz, out lift, out hop); return; }        // step U110
            if (h.Pk == PK_PLANE) { PlanePose(h, t, i, j, cx, cz, u, out lift, out hop); return; }  // step U111
            if (h.Pk == PK_BALL) { BallKid(h, t, c, cx, cz, out lift, out hop); return; }          // step U112
            if (h.Pk == PK_TAG) { TagPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U113
            if (h.Pk == PK_BLIND) { BlindPose(h, t, c, cx, cz, out lift, out hop); return; }       // step U114
            if (h.Pk == PK_PUPPET) { PuppetPose(h, t, cx, cz, out lift, out hop); return; }        // step U115
            if (h.Pk == PK_HIDE) { HidePose(h, t, pdt, out lift, out hop); return; }               // step U117
            if (h.Pk == PK_PAPER) { PaperPose(h, t, c, cx, cz, u, out lift, out hop); return; }    // step U118
            if (h.Pk == PK_SACK) { SackPose(h, t, pdt, c, cx, cz, out lift, out hop); return; }   // step U119
            if (h.Pk == PK_MOR) { MorPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U120
            if (h.Pk == PK_REZ) { RezPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U121
            if (h.Pk == PK_KAR) { KarPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U122
            if (h.Pk == PK_RUC) { RucPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U123
            if (h.Pk == PK_GUS) { GusPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U124
            if (h.Pk == PK_TEL) { TelPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U125
            if (h.Pk == PK_SHT) { ShtPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U126
            if (h.Pk == PK_CEP) { CepPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U127
            if (h.Pk == PK_UDO) { UdoPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U128
            if (h.Pk == PK_KOSH) { KoshPose(h, t, c, cx, cz, out lift, out hop); return; }         // step U129
            if (h.Pk == PK_LAP) { LapPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U130
            if (h.Pk == PK_GRL) { GrlPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U131
            if (h.Pk == PK_ZAY) { ZayPose(h, t, pdt, c, cx, cz, out lift, out hop); return; }      // step U132
            if (h.Pk == PK_VYB) { VybPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U133
            if (h.Pk == PK_MEL) { MelPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U134
            if (h.Pk == PK_HUT) { HutPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U135
            if (h.Pk == PK_LSH) { LshPose(h, t, c, cx, cz, i, j, u, out lift, out hop); return; }  // step U136
            if (h.Pk == PK_WHB) { WhbPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U137
            if (h.Pk == PK_BRZ) { BrzPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U138
            if (h.Pk == PK_TDP) { TdpPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U139
            if (h.Pk == PK_CASTLE) { ZcPose(h, t, c, cx, cz, out lift, out hop); return; }         // step U140
            if (h.Pk == PK_SKIP) { SkipPose(h, t, c, cx, cz, out lift, out hop); return; }         // step U141
            if (h.Pk == PK_KITE) { KitePose(h, t, cx, cz, out lift, out hop); return; }            // step U142
            if (h.Pk == PK_CHZ) { ChzPose(h, t, c, cx, cz, out lift, out hop); return; }           // step U143
            if (h.Pk == PK_NET)   // step U106: after the butterfly in a figure of eight, then a swing of the net; every 5.2 s
            {
                var fly = h.Nb ?? (h.Nb = new Nets.Fly { St = 1, X = cx, Y = 0, Z = cz, K = 0 });
                double nw = u + h.Slot * 2.3, ncyc = Math.Floor(nw / 5.2), nv = nw % 5.2, na = u * 1.15 + h.Slot * 2 + h.Ph;
                if (nv < 3.4)
                {
                    if (fly.St != 1) { fly.St = 1; fly.K = 0; }
                    h.X = cx + Math.Sin(na) * .4; h.Z = cz + Math.Sin(2 * na) * .24; h.Rot = Math.Atan2(Math.Cos(na) * .4, 2 * Math.Cos(2 * na) * .24); h.Sw = 0;
                    double nb = na + .6;
                    fly.X = cx + Math.Sin(nb) * .4 + Math.Sin(t * 2.7 + h.Ph) * .05; fly.Z = cz + Math.Sin(2 * nb) * .24 + Math.Cos(t * 2.3 + h.Ph) * .05;
                    fly.Y = land.StandY(h.X, h.Z) + .3 + Math.Sin(t * 3.6 + h.Ph) * .08; fly.K = Math.Min(1, fly.K + pdt * 2);
                    hop = Math.Abs(Math.Sin(t * 11 + h.Ph)) * .06;
                    return;
                }
                h.Sw = 1;
                if (h.Lc != ncyc) { h.Lc = ncyc; h.Got = Nets != null && Nets.Swing(c); }
                if (h.Got && nv < 4.6) fly.St = 2;
                else { fly.St = 3; fly.Y += pdt * .55; fly.X += Math.Sin(t * 1.7 + h.Ph) * pdt * .3; fly.Z += Math.Cos(t * 1.3 + h.Ph) * pdt * .3; }
                return;
            }
            if (h.Pk == PK_CREAM)   // step U105: beside the cart facing it, side by side; the cone after 2.6 s, then turning about with it
            {
                int ci = h.Cart % land.W, cj = h.Cart / land.W, di = Math.Sign(ci - i), dj = Math.Sign(cj - j);
                double lat = (h.Slot % 3 - 1) * .2;
                h.X = cx + di * .2 + (dj != 0 ? lat : 0); h.Z = cz + dj * .2 + (di != 0 ? lat : 0); h.Rot = Math.Atan2(ci + .5 - h.X, cj + .5 - h.Z);
                if (u > 2.6 && h.Cone == 0) { h.Cone = 1 + h.K % 3; IceCream?.KidCone(c); }
                if (h.Cone != 0 && u > 3.4) h.Rot += Math.Sin(u * .5 + h.Ph) * .9;
                hop = h.Cone != 0 ? (Math.Sin(t * 1.3 + h.Ph) > .6 ? Math.Abs(Math.Sin(t * 8 + h.Ph)) * .05 : 0) : Math.Abs(Math.Sin(t * 5 + h.Ph)) * .025;
                return;
            }
            if (h.Pk == 33)
            {
                double rr = folk.ShoreRot != null ? folk.ShoreRot(c) : folk.DecRot(c), lz = h.Slot % 2 == 1 ? .16 : -.12;
                h.X = cx + lz * Math.Sin(rr); h.Z = cz + lz * Math.Cos(rr); h.Rot = rr + (h.Slot % 2 == 1 ? Math.PI : 0);
                lift = cy + .06 + Math.Sin(t * 1.6 + h.Ph) * .012; return;
            }
            if (h.Pk == 35)
            {
                double a = CarAng(c, land.W, t) + (h.Slot % 4) * Math.PI / 2;
                h.X = cx + Math.Sin(a) * .3; h.Z = cz + Math.Cos(a) * .3; h.Rot = a + Math.PI / 2;
                lift = cy + .25 + Math.Sin(t * 2.6 + h.Slot * 1.6) * .025; return;
            }
            if (h.Pk == 29)
            {
                double a = u * 1.1 + h.Slot * Math.PI;
                h.X = cx + Math.Sin(a) * .42; h.Z = cz + Math.Cos(a) * .42; h.Rot = a + Math.PI / 2;
                hop = Math.Abs(Math.Sin(t * 5 + h.Ph)) * .14; return;
            }
            if (h.Pk == 89 && RopeSwings != null) { RopeSwings.Pose(h, t, out lift, out hop); return; }
            double r = land.DecorTurn(land.Idx(i, j)) * Math.PI / 2, cs = Math.Cos(r), sn = Math.Sin(r);
            void P(double lx, double lz) { h.X = cx + lx * cs + lz * sn; h.Z = cz - lx * sn + lz * cs; }
            void F(double a) { h.Rot = a + r; }
            if (h.Pk == 88)
            {
                var q = STB_KID[h.Slot % 4]; folk.BanLocal(c, q[0], q[1], out h.X, out h.Z);
                h.Rot = folk.DecRot(c) + Math.PI + Math.Sin(t * .4 + h.Ph) * .15;
                lift = cy - .05; hop = Math.Sin(t * .9 + h.Ph * 3) > .93 ? Math.Abs(Math.Sin(t * 14)) * .03 : 0; return;
            }
            if (h.Pk == 65)
            {
                bool o = h.Slot % 2 == 1; P(o ? .18 : -.14, o ? .52 : .53); F(Math.PI + (o ? -.2 : .2));
                double v = (u + h.Slot * 1.7) % 6;
                if (v < 3.6) lift = cy - .04; else hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .05;
                return;
            }
            if (h.Pk == 92)
            {
                var s = RingToss?.BoardAt(c); int q = h.Slot % 2;
                folk.BanLocal(c, q == 1 ? .12 : -.12, -.42, out h.X, out h.Z); h.Rot = folk.DecRot(c);
                bool me = s != null && s.Turn == q && s.Ph == "throw";
                h.Tilt = me && s.T < .35 ? -.15 + s.T * .9 : 0;
                lift = cy; hop = !me && s != null && s.Cheer > 0 ? Math.Abs(Math.Sin(t * 10 + h.Ph)) * .07 : 0; return;
            }
            if (h.Pk == 90)
            {
                double a = u * .32 + h.Slot * 2.094, ph = u * 4.4 + h.Ph;
                h.X = cx + Math.Sin(a) * .62; h.Z = cz + Math.Cos(a) * .62; h.Rot = a + Math.PI / 2; h.Tilt = Math.Sin(ph) * .06; h.StlPh = ph;
                lift = land.StandY(h.X, h.Z) + .2 + Math.Abs(Math.Sin(ph)) * .02; return;
            }
            if (h.Pk == 87)
            {
                var s = Strides?.GiantAt(c);
                double a = (s != null ? s.Ang : 0) + h.Slot * Math.PI / 2, L = s != null ? Strides.Lift(s, h.Slot) : 0, rr = .52 + L * .4;
                h.X = cx + Math.Sin(a) * rr; h.Z = cz + Math.Cos(a) * rr; h.Rot = Math.Atan2(Math.Cos(a), -Math.Sin(a));
                lift = land.StandY(h.X, h.Z) + L; return;
            }
            if (h.Pk == 82)
            {
                var s = Rides?.HorseAt(c);
                h.Rot = folk.DecRot(c);
                if (s == null || !s.Ok) { h.X = cx; h.Z = cz; lift = cy + .37; return; }
                h.X = s.Sx - TerraMath.Wdx(cx, cz); h.Z = s.Sz - TerraMath.Wdz(cx, cz); h.Tilt = s.Ang; lift = s.Sy - .07; return;
            }
            if (h.Pk == 83)
            {
                var s = Rides?.BoatAt(c); int q = h.Slot % 2; double rr = folk.DecRot(c);
                h.Rot = q == 1 ? rr : rr + Math.PI;
                if (s == null || !s.Ok) { h.X = cx; h.Z = cz; lift = cy + .27; return; }
                var p = s.Pts[q];
                h.X = p[0] - TerraMath.Wdx(cx, cz); h.Z = p[2] - TerraMath.Wdz(cx, cz); h.Tilt = q == 1 ? s.Ang : -s.Ang; lift = p[1]; return;
            }
            if (h.Pk == 66)
            {
                double gx = .3, gz = 0;
                if (Pens != null && Pens.Goats.TryGetValue(c, out var g)) { gx = g.X; gz = g.Z; }
                double a = Math.Atan2(gx, gz) + (h.Slot % 2 == 1 ? .55 : -.55), rr = Math.Sqrt(gx * gx + gz * gz) + .2, kx = Math.Sin(a) * rr, kz = Math.Cos(a) * rr;
                P(kx, kz); F(Math.Atan2(gx - kx, gz - kz));
                hop = Math.Sin(t * .9 + h.Ph) > .7 ? Math.Abs(Math.Sin(t * 9 + h.Ph)) * .05 : 0; return;
            }
            if (h.Pk == 61)
            {
                double v = (u + h.Slot * 2.9) % 9;
                if (v < 1) { P(0, .46); F(Math.PI); lift = cy; hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .04; return; }
                if (v < 1.6) { double e = (v - 1) / .6; P(0, .46 - .46 * e); F(Math.PI); lift = cy - .06 * e; return; }
                if (v < 4.4) { P(0, 0); F(Math.PI); lift = cy - .06; return; }
                if (v < 5) { double e = (v - 4.4) / .6; P(0, .46 * e); F(0); lift = cy - .06 * (1 - e); return; }
                if (v < 5.8) { P(0, .46); F(Math.Sin(t * 2 + h.Ph) * .8); lift = cy; return; }
                double a = (v - 5.8) * 1.9 + h.Slot * 2.1; P(Math.Sin(a) * .5, Math.Cos(a) * .5); F(a + Math.PI / 2);
                hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .06; return;
            }
            if (h.Pk == 47)
            {
                double sd = h.Slot % 2 == 1 ? 1 : -1, th = SawTh.TryGetValue(c, out double v0) ? v0 : 0;
                P(sd * .37, 0); F(sd > 0 ? -Math.PI / 2 : Math.PI / 2);
                lift = cy + .25 + Math.Sin(th) * sd * .37; hop = At(c, h) == 0 ? Math.Abs(Math.Sin(t * 5 + h.Ph)) * .05 : 0; return;
            }
            if (h.Pk == 48)
            {
                double v = (u + h.Slot * 2.7) % 8.4;
                if (v < 1.3) { P(.2, .43); F(Math.PI); lift = cy + .8 * (v / 1.3); hop = Math.Abs(Math.Sin(t * 10 + h.Ph)) * .02; return; }
                if (v < 6.9)
                {
                    var s = TREE[h.Slot % 3]; P(s[0], s[1]); F(Math.Sin(t * .5 + h.Ph) * .6);
                    lift = cy + .8; hop = Math.Sin(t * 1.5 + h.Ph) > .5 ? Math.Abs(Math.Sin(t * 6 + h.Ph)) * .06 : 0; return;
                }
                if (v < 7.9) { P(.2, .43); F(Math.PI); lift = cy + .8 * (1 - (v - 6.9)); return; }
                P(.26, .46); F(0); hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .05; return;
            }
            if (h.Pk == 27)
            {
                var s = SAND[h.Slot % 3]; P(s[0], s[1]); F(Math.Atan2(-s[0], -s[1]));
                bool dig = Math.Sin(t * 1.3 + h.Ph) > .6;
                lift = cy + .03; hop = dig ? Math.Abs(Math.Sin(t * 9 + h.Ph)) * .1 : Math.Abs(Math.Sin(t * 7 + h.Ph)) * .012; return;
            }
            // the slide: climb the ladder, sit at the top, slide down, run round to the ladder again
            double w = (u + h.Slot * 2.15) % 4.3; h.Slide = w < 1 ? 1 : w < 1.4 ? 2 : w < 2 ? 3 : 0;
            if (w < 1) { P(0, -.47 + .1 * w); F(0); lift = cy + .56 * w; return; }
            if (w < 1.4) { P(0, -.27); F(0); lift = cy + .58; return; }
            if (w < 2) { double e = (w - 1.4) / .6; e *= e; P(0, -.17 + .59 * e); F(0); lift = cy + .58 - .51 * e; return; }
            if (w < 2.3) { P(0, .5); F(0); lift = cy; hop = Math.Abs(Math.Sin((w - 2) / .3 * Math.PI)) * .1; return; }
            const double L1 = .37, L2 = .86, L3 = .36;
            double d = (w - 2.3) / 2 * (L1 + L2 + L3);
            if (d < L1) { double e = d / L1; P(-.36 * e, .5 - .1 * e); F(Math.Atan2(-.36, -.1)); }
            else if (d < L1 + L2) { double e = (d - L1) / L2; P(-.36, .4 - .86 * e); F(Math.PI); }
            else { double e = Math.Min(1, (d - L1 - L2) / L3); P(-.36 + .36 * e, -.46); F(Math.PI / 2); }
            hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .05;
        }

        // its house has gone to another place, and the child with it (step U847)
        public void Moved(Building was, Building now) { foreach (var h in List) if (h.B == was) { h.B = now; h.Ok = false; } }

        // homeOut(list, cap, kids): a child keeps its house while the house stands and has room; the others take one with room
        void HomeOut(List<Building> list, Func<Building, int> cap)
        {
            var n = new Dictionary<Building, int>();
            foreach (var h in List)
            {
                if (h.B == null) continue;
                n.TryGetValue(h.B, out int m);
                if (list.Contains(h.B) && m < cap(h.B)) n[h.B] = m + 1;
                else { h.B = null; h.Ok = false; }
            }
            foreach (var h in List)
            {
                if (h.B != null) continue;
                var b = list.Find(x => (n.TryGetValue(x, out int m) ? m : 0) < cap(x));
                if (b != null) { h.B = b; h.Ok = false; n[b] = (n.TryGetValue(b, out int m2) ? m2 : 0) + 1; }
            }
        }

        static int Lvl(Building b) => b.Lvl > 0 ? b.Lvl : 1;
        // whoever leaves the school from inside it, or from where no step leads on, starts from its cell at the yard's edge
        void LeaveSchool(Kid h)
        {
            int c = CellAt(h.X, h.Z), ci = c % land.W, cj = c / land.W; bool stuck = land.Bld[c] != 0;
            for (int k = 0; k < 4 && stuck; k++) { int i = ci + (k == 0 ? 1 : k == 1 ? -1 : 0), j = cj + (k == 2 ? 1 : k == 3 ? -1 : 0); if (land.Inb(i, j) && folk.CanStep(c, land.Idx(i, j))) stuck = false; }
            if (h.Grow < .5 || stuck) { h.X = h.Play % land.W + .5; h.Z = h.Play / land.W + .5; }
            h.SchIn = false;
        }

        public int WithHome() { int k = 0; foreach (var h in List) if (h.B != null) k++; return k; }

        // updateKids(dt, t)
        public void Update(double dt, double t)
        {
            Now = t; if (School != null) School.Now = t;
            if ((kidT -= dt) <= 0)
            {
                kidT = 2.5;
                HomeOut(sites.List.FindAll(b => b.T == "house" && b.Done && Lvl(b) >= 2 && !lands.Hidden(land.Idx(b.I, b.J))), b => Lvl(b) >= 3 ? 2 : 1);
                if (!folk.ChronKeys.Contains("kid1") && WithHome() > 0) { folk.ChronOnce("kid1"); Toast?.Invoke(TOAST, 6f); }
                if (WithHome() >= KID_N) folk.ChronOnce("kid8");
            }
            bool wantIn = EveNow() > .7 || RainNow != null && RainNow(), fest = folk.FestT > 2 && sites.Hall != null;
            foreach (var h in List)
            {
                h.Shown = false;
                if (h.B == null) { h.St = "home"; h.Play = -1; continue; }
                var b = h.B;
                if (!h.Ok)
                {
                    var p = Spot(b); if (p == null) continue;
                    h.X = h.Tx = p[0]; h.Z = h.Tz = p[1]; h.Ok = true; h.Grow = 0; h.St = wantIn ? "in" : "home"; h.Path = null; h.Play = -1;
                    h.Wait = 1 + R() * 3; h.Think = R();
                }
                if (!fest) h.Fested = false;
                if ((h.Think -= dt) <= 0)
                {
                    h.Think = .8 + R() * .6;
                    if (wantIn && h.St != "in" && !Asked(h) && !(h.St == "walk" && h.Next == "in") && !(h.St == "play" && h.Pk == PK_SCHOOL && EveNow() < .7)) { h.Play = -1; if (!Go(h, Door(h), "in", h.Pk == PK_SCHOOL ? SchoolWay + 4 : 40)) h.St = "in"; }
                    else if (!wantIn && h.St == "in" && h.Grow <= .01 && R() < .35)
                    {
                        var p = Land(CellAt(b.I + 1, b.J + 2.15), b) ? new double[] { b.I + 1, b.J + 2.15 } : Spot(b);
                        if (p != null)
                        {
                            h.X = p[0]; h.Z = p[1]; h.St = "home";
                            var q = Spot(b); h.Tx = q != null ? q[0] : h.X; h.Tz = q != null ? q[1] : h.Z; h.Wait = 0;
                        }
                    }
                    else if (fest && !wantIn && (h.St == "home" || h.St == "play" && h.Pk != PK_SCHOOL) && !h.Fested)
                    {
                        // too far from the hall: a child at play stops and goes home (its place kept for the rest of this frame: -1 is no cell)
                        int was = h.Play; h.Fested = true; h.Play = -1;
                        if (!Go(h, Fest(), "fest", 30) && h.St == "play") { h.Play = was; h.Pt = 0; }
                    }
                }
                double hop = 0, lift = double.NaN; h.Tilt = 0;
                if (h.St == "walk")
                {
                    if (h.Pi >= h.Path.Count) Arrive(h, t);
                    else
                    {
                        int tc = h.Path[h.Pi];
                        if (!folk.Walkable(tc) || land.Bld[tc] != 0 || lands.Hidden(tc)) { h.Ok = false; continue; }
                        bool last = h.Pi == h.Path.Count - 1;
                        double o = last ? (h.Next == "play" ? 0 : .3) : .15, tx = tc % land.W + .5 + Math.Sin(h.Ph) * o, tz = tc / land.W + .5 + Math.Cos(h.Ph) * o;
                        double dx = tx - h.X, dz = tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz), sp = 1.7 * (land.Path[tc] != 0 ? 1.3 : 1) * dt;
                        if (d <= sp) { h.X = tx; h.Z = tz; if (++h.Pi >= h.Path.Count) Arrive(h, t); }
                        else { h.X += dx / d * sp; h.Z += dz / d * sp; h.Rot = Math.Atan2(dx, dz); }
                        hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .05;
                    }
                }
                else if (h.St == "home")
                {
                    double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz);
                    if (d < .03)
                    {
                        if ((h.Wait -= dt) <= 0)
                        {
                            h.Wait = 2 + R() * 5;
                            double hx = h.X - b.I - 1, hz = h.Z - b.J - 1;
                            if (Math.Sqrt(hx * hx + hz * hz) > 4.5) { if (!Go(h, Near(h), "home", 40)) h.Ok = false; }
                            else if (!(R() < .5 && !wantIn && !fest && TryPlay(h)))
                            {
                                var p = Spot(b);
                                if (p != null && Math.Sqrt((p[0] - h.X) * (p[0] - h.X) + (p[1] - h.Z) * (p[1] - h.Z)) < 3.2 && Land(CellAt((h.X + p[0]) / 2, (h.Z + p[1]) / 2), b)) { h.Tx = p[0]; h.Tz = p[1]; }
                                else if (p == null) h.Ok = false;
                            }
                        }
                        else hop = Math.Sin(t * .5 + h.Ph) > .3 ? Math.Max(0, Math.Sin(t * 5 + h.Ph)) * .07 : 0;
                    }
                    else
                    {
                        double sp = Math.Min(d, 1.1 * dt); h.X += dx / d * sp; h.Z += dz / d * sp; h.Rot = Math.Atan2(dx, dz);
                        hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .05;
                    }
                }
                else if (h.St == "play")
                {
                    h.Pt -= dt;
                    bool ok = h.Pk == PK_SCHOOL ? School != null && School.Stay(h, dt)
                            : h.Pk == PK_PUDDLE ? Puddles != null && Puddles.At(h.Play) > .2 && EveNow() < .7
                            : h.Pk == PK_NET ? NetOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_ROPE ? RopeOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_LEAP ? LfStay(h, t)
                            : h.Pk == PK_POTATO ? Fire != null && Fire.Stays(h)
                            : h.Pk == PK_ORGAN ? Grinder != null && Grinder.St == "play" && Grinder.Rep < 3 && h.Play == Grinder.C
                            : h.Pk == PK_BALLOON ? Seller != null && Seller.Stays(h)
                            : h.Pk == PK_LUZ ? Rainy != null && Rainy.JumpOk && Rainy.Here(h.Play) is RainPuddles.Puddle left && left.S > .25
                            : h.Pk == PK_HOOP ? HoopOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_TOP ? TopOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_PLANE ? PlaneOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_BALL ? HoopOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && MJ.ContainsKey(h.Play)
                            : h.Pk == PK_TAG ? TagOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && TG.ContainsKey(h.Play)
                            : h.Pk == PK_BLIND ? TagOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && JM.ContainsKey(h.Play)
                            : h.Pk == PK_PUPPET ? EveNow() < .75 && Puppets != null && Puppets.Master(h.Booth) != null
                            : h.Pk == PK_HIDE ? HsAlive(h)
                            : h.Pk == PK_SACK ? SkStay(h, t)
                            : h.Pk == PK_MOR ? HoopOk() && MOR.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_REZ ? HoopOk() && REZ.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_KAR ? HoopOk() && KAR.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_RUC ? HoopOk() && RUC.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_GUS ? HoopOk() && GUS.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_TEL ? HoopOk() && TEL.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_SHT ? HoopOk() && SHT.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_CEP ? HoopOk() && CEP.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_UDO ? HoopOk() && UDO.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_KOSH ? HoopOk() && KOSH.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_LAP ? HoopOk() && LAP.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_GRL ? HoopOk() && GRL.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_ZAY ? ZayOk() && ZAY.ContainsKey(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_VYB ? VybOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && VYB.ContainsKey(h.Play)
                            : h.Pk == PK_MEL ? MelOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && MelAt(h.Play) != null
                            : h.Pk == PK_HUT ? HutOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && HutAt(h.Play) != null
                            : h.Pk == PK_LSH ? LshOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_WHB ? WhbOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && WhbStay(h)
                            : h.Pk == PK_BRZ ? BrzOk() && folk.LowShore != null && folk.LowShore(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_TDP ? TdpOk() && folk.LowShore != null && folk.LowShore(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_CASTLE ? CastleOk() && folk.LowShore != null && folk.LowShore(h.Play) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_SKIP ? EveNow() < .7 && folk.LowShore != null && folk.LowShore(h.Play) && land.Obj[h.Play] == 0
                            : h.Pk == PK_KITE ? KiteOk(.22) && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : h.Pk == PK_CHZ ? ChzOk() && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0 && CZ.ContainsKey(h.Play)
                            : h.Pk == PK_PAPER ? EveNow() < .7 && folk.LowShore != null && folk.LowShore(h.Play) && land.Obj[h.Play] == 0
                            : h.Pk == PK_CREAM ? folk.CreamOk() && h.Cart >= 0 && land.Obj[h.Cart] == Folk.T_ICECART && folk.People.Exists(p => p.Rest && p.Icv == 1 && p.RestC == h.Cart)
                            : h.Pk == PK_BUBBLE || h.Pk == PK_HOP ? EveNow() < .65 && !(Rain != null && Rain(.4)) && Hgt(h.Play) >= 2 && land.Obj[h.Play] == 0 && land.Bld[h.Play] == 0
                            : PlayKind(h.Play) == h.Pk;
                    if (!ok || h.Pt <= 0)
                    {
                        if (h.Pk == PK_SCHOOL && h.Play >= 0) LeaveSchool(h);   // step U648
                        h.Play = -1; if (!Go(h, Near(h), "home", h.Pk == PK_SCHOOL ? SchoolWay + 4 : 40)) { h.Ok = false; h.St = "home"; continue; }   // step U831: no longer at play, or the games below would look for it at cell −1
                    }
                    else { pdt = dt; Pose(h, t, out lift, out hop); pdt = .05; }
                }
                else if (h.St == "fest")
                {
                    var hb = sites.FestHall(h.X, h.Z);   // festHall72: the hall or the people's hall, whichever is nearer (step U97)
                    if (hb != null) h.Rot = Math.Atan2(hb.I + 1 - h.X, hb.J + 1 - h.Z);
                    hop = Math.Abs(Math.Sin(t * 6.5 + h.Ph)) * .16;
                    if (!fest && (h.Wait -= dt) <= 0 && !Go(h, Near(h), "home", 40)) h.Ok = false;
                }
                else if (h.St == GUEST) { if (Invited != null && Invited(h) || Flown != null && Flown(h)) hop = h.Hop; else if (!Go(h, Near(h), "home", 40)) { h.Ok = false; h.St = "home"; continue; } }      // step U1213
                else if (h.St == "in")
                {
                    double dx = b.I + 1 - h.X, dz = b.J + 2.02 - h.Z, d = Math.Sqrt(dx * dx + dz * dz);
                    if (d > .05 && h.Grow > .01 && d < 1.6)
                    {
                        double sp = Math.Min(d, 1.2 * dt); h.X += dx / d * sp; h.Z += dz / d * sp; h.Rot = Math.Atan2(dx, dz);
                        hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .04;
                    }
                    else h.Grow = Math.Max(0, h.Grow - dt * 2.5);
                }
                if (h.St == "play" && h.Pk == PK_SCHOOL && h.SchIn) h.Grow = Math.Max(0, h.Grow - dt * 2.5);   // in the classroom
                else if (h.St != "in") h.Grow = Math.Min(1, h.Grow + dt * 2);
                if (h.Grow <= .01) continue;
                bool yard = h.St == "play" && h.Pk == PK_SCHOOL;
                if (h.St == "play" && !yard) { int pi = h.Play % land.W, pj = h.Play / land.W; h.Wx = TerraMath.Wdx(pi + .5, pj + .5); h.Wz = TerraMath.Wdz(pi + .5, pj + .5); }
                else { h.Wx = TerraMath.Wdx(h.X, h.Z); h.Wz = TerraMath.Wdz(h.X, h.Z); }
                if (Sidestep != null) { Sidestep(h, dt); if (h.St == "play") h.DX = h.DZ = 0; h.Wx += h.DX; h.Wz += h.DZ; }
                h.Gy = yard && !double.IsNaN(lift) ? lift : land.StandY(h.X + h.DX, h.Z + h.DZ); h.Y = (double.IsNaN(lift) ? h.Gy : lift) + hop; h.Shown = true;
            }
            UpdateSeesaws(dt, t);
            Rides?.Update(dt, this);   // updateRockHorses, updateSwingBoats: after the children, as in the prototype's frame
            Strides?.Update(dt, this); // updateGiantSteps, updateStilts
            RingToss?.Update(dt, this);
            UpdateHide(dt, t);         // updateLife66's updateHide (step U117)
            UpdateSacks(dt);           // updateSack207's bookkeeping (step U119)
            DropMors();                // updateMore246 (step U120)
            DropRez();                 // updateRez248 drops the games no one plays (step U121; NetView draws the elastic)
            DropKar();                 // updateKar250 likewise (step U122; NetView draws the arm bars and the crown)
            DropRuc();                 // updateRuc252 likewise (step U123; NetView draws the arches)
            DropGus();                 // updateGus256 likewise (step U124; NetView draws the flapping arms)
            DropTel();                 // updateTel259 likewise (step U125; NetView draws the cupped hand)
            DropSht();                 // updateSht260 likewise (step U126; NetView draws the arms and the ball)
            DropCep();                 // updateCep263 likewise (step U127; NetView draws the joined hands)
            DropUdo();                 // updateUdo266 likewise (step U128; NetView draws the rope and the bag)
            DropKosh();                // updateKosh268 likewise (step U129; NetView draws the ring's arms)
            DropLap();                 // updateLap271 likewise (step U130; NetView draws the ball, the bat and the lines)
            DropGrl();                 // updateGrl273 likewise (step U131; NetView draws the pairs' hands)
            UpdateZay(dt, t);          // updateZay242 (step U132; ZayView draws the spot and the mirror)
            DropVyb();                 // updateDodge239 likewise (step U133; NetView draws the balls)
            UpdateMel(dt, t);          // updateMel320 (step U134; MelView draws the drawings)
            UpdateHut(dt, t);          // updateHut328 (step U135; NetView draws the huts)
            UpdateWhb();               // updateWhb340 (step U137)
            UpdateBrz(dt, t);          // updateSplash225 (step U138; NetView draws the drops)
            UpdateTdp(dt, t);          // updateTadp206 (step U139; NetView draws the jars, the tadpoles and the drops)
            UpdateCastle(dt, t);       // updateCastle141 (step U140; NetView draws the castles and the buckets)
            UpdateKites(dt, t);        // updateKites (step U142; after the children in the prototype's loop; NetView draws them)
            UpdateStones(dt);          // updateStones (step U141; after the kites in the prototype's loop; NetView draws them)
            UpdateChz(t);              // updateChiz228 (step U143; later in the prototype's loop; NetView draws the pegs, rings and sticks)
            DropBalls();               // updateBall136 drops the games no one plays (step U112)
            DropTags();                // updateTag137 (step U113)
            DropBlinds();              // updateBlind145 (step U114)
        }
    }
}
