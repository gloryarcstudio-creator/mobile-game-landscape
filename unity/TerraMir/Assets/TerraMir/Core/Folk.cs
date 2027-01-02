// The residents (step U9): a port of the prototype's spawnFolk, hallSpot, canStep, wander, go, arrive, rescue
// and the walking part of updateFolk. A new game has five residents without work; they stroll around the
// hall one cell at a time, as in the prototype.
// Step U10 adds clearing: the player marks trees, bushes and boulders (clearAt), free residents walk there by
// the cheapest route (bfsPath), work 2.2 s, carry wood, food or stone to the hall and put it in the store.
// Step U11: free residents build the player's building sites first, two to a site.
// Step U12: workplaces. A finished woodcutters' lodge or gatherers' hut takes a free resident as its worker
// (more with «+»); woodcutters fell grown trees within 10 cells (17 s) and bring wood, gatherers pick bushes
// (5 s) and bring food. Felled trees grow again from a sapling (regrowT, growS), picked bushes fill again (bushT).
// Step U13: every 12 s a new resident comes when a house has room and the store has the food (tickWorld),
// and forests slowly spread from their edges.
// Step U48: free residents rest at a bench, a well, a fountain or a swing within 10 cells (seekRest, sit, endRest,
// unseat). Step U49: the hammock (lying in it while the evening has not come) and the rocking chair (rocking with it).
// Step U50: the fire pit (four round it, sought first in the evening; FirePits lights it and picks the accordion player).
// Step U51: the picnic table (four), the chopping block (Core/Pastimes swings the axe) and the telescope (in the evening).
// Step U52: the checkers table and the samovar table, two facing each other at each (Core/Tables plays and pours).
// Step U53: the fish rack, one at a time (Core/FishRacks hangs and dries the fish).
// Step U54: the pottery wheel and the spinning wheel, one at a time (Core/Crafts turns them).
// Step U55: the anvil and the grindstone, one at a time (Core/Smithy strikes, grinds and throws the sparks).
// Step U56: the workbench, one at a time, not late in the evening (Core/Workbench planes the board).
// Step U57: the loom (not late in the evening) and the basket maker's bench, one at a time (Core/Weaving weaves).
// Step U58: the well sweep, one at a time, not late in the evening (Core/Sweep draws the water).
// Step U59: the archery target, one at a time, not in the evening (Core/Archery shoots and fetches the arrows).
// Step U61: the easel (not late in the evening) and the greenhouse, one at a time (Core/Easel paints, Core/Greenhouse waters).
// Step U62: the gazebo (four on its benches, talking) and the stage (a balalaika player on the stool, up to two dancers
// before it who stamp, spin and squat while the music plays, hopping as they dance): Core/Gazebo, Core/Stage.
// Step U63: gorodki, one at a time and not late in the evening; an untidy town is tidied first (Core/Gorodki plays).
// Step U64: the puppet theatre: the first in the booth plays, up to two watch before it and laugh (Core/Puppets).
// Step U65: the outdoor oven, one baker at a time (Core/Oven bakes).
// Step U66: the bath house, two at a time inside (Core/Banya puffs the steam and the chimney's smoke).
// Step U67: the storyteller's bench, one reader at a time (Core/Story turns the pages).
// Step U68: the water wheel on the low shore, one resident at a time watching it turn (Core/Waterwheel turns it).
// Step U70: fishing from the jetty on the low shore, one at a time (Core/Jetty lands the fish).
// The many other pastimes come in later steps.
using System;
using System.Collections.Generic;
using static TerraMir.Core.TerraMath;

namespace TerraMir.Core
{
    public sealed partial class Folk
    {
        public static readonly int[] Cols = { 0xd9694f, 0x4f86c6, 0xe0b24a, 0x7a5ea8, 0x4fa58c, 0xd98fb3, 0x6c8f3f, 0xc7773a };   // FOLK_COLS
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };                                                     // DIRS

        public sealed class Person
        {
            public double X, Z;          // position in cells
            public double OX, OZ;        // own small offset inside a cell, so people do not stand on one spot
            public bool Away;            // not here yet: it waits for the boat (step U1202, Core/Landfall)
            public bool Swing;           // on the swing (step U1024, Core/Swings)
            public double DX, DZ, DY;    // drawn so far aside, for others stand there (step U691, Core/Elbows; the page: 0)
            public double Rot;           // facing: atan2(dx, dz), three.js rotation.y
            public double Wait, Ph;
            public string Stroll;        // where a walk of its own goes, in words (step U677, Core/HomeWalks)
            public double Y;             // ground height + hop, set by Update
            public string State = "idle";
            public List<int> Path;
            public int Pi, Stuck;
            public bool Climb;           // its way goes over ledges (step U887, Core/Homeward)
            public double Lost = -1;     // since when it has been cut off from where it belongs; below 0: it is not
            public bool SegOK;
            public int Col;              // body colour, 0xRRGGBB
            public string Next = "idle"; // what to do on arrival: idle, work, deposit
            public bool Chat;            // stands talking to others (step U694, set by Core/Manners)
            public string JobKind;       // f.job.kind ("clear" or "build"), null without a job
            public int JobC = -1;        // f.job.c: the cell worked on
            public Building JobB;        // f.job.b: the building site for "build"
            public double Shift;         // seconds it has built there (step U701)
            public int Builds;           // moved on its site by Core/Builders (step U915); 2: and knocks just now
            public double Wt;            // work time left
            public string CarryR;        // f.carry.r: wood, stone or food; null when empty-handed
            public int CarryN;
            public Building Role;        // f.role: the workplace, null for a free resident
            public bool Hw;              // f.hw: at a housewarming, hopping while the party lasts (step U17)
            public bool Wd;              // f.wd while the wedding is on: a guest, hopping (step U603)
            public bool BayParcel;       // f.bayParcel: carries the fishers' basket from the pier (step U20)
            public bool Load;            // f.load: a workshop's worker carries its raw stuff from the store (step U25)
            public string JobPr;         // f.job.pr: the workshop kind whose raw stuff is being worked
            public bool Cheer;           // f.cheer: at the festival by the hall, hopping while it lasts (step U28)
            public bool FN;              // f.fN: the festival it goes to is at the people's hall (step U97)
            public int FindS = -1, FindI; // f.find: a piece of a collection carried home with the load (step U29)
            public string FindWho;
            public bool Seek;            // out for a find alone while the store is full (step U884)
            public double SeekAt;        // rests till then
            public int RestC = -1;       // f.restC: the decoration it rests at or walks to, -1 without (step U48)
            public bool Rest;            // f.rest: sitting there
            public double SitY;          // f.sitY: how high it sits above the ground
            public bool Ham, Rock;       // f.ham, f.rock: lying in a hammock, sitting in a rocking chair (step U49)
            public double RotX;          // f.g.rotation.x: leaning back (the rocking chair) or lying (the hammock)
            public bool Fpit, Acc;       // f.fpit, f.acc: sitting at a fire pit, playing the accordion there (step U50)
            public int Seat = -1;        // f.seat: which of the four places round the fire pit
            public double RotZ;          // f.g.rotation.z: swaying to the accordion
            public bool Chop, Tele;      // f.chop, f.tele: chopping wood at the block, looking through the telescope (step U51)
            public double Ct;            // f.ct: where in its swing the axe starts
            public int Hit;              // f.hit: 1 while the axe is down
            public bool Chk, Tea;        // f.chk, f.tea: playing checkers, drinking tea at the samovar (step U52)
            public int Chs = -1, Teas = -1; // f.chs, f.teas: which side of the table (0 or 1)
            public bool Rack, RkDone;    // f.rack: tending a fish rack (step U53); f.rkDone: its first fish told (once a resident)
            public double Rk;            // f.rk: time to the next fish
            public int RkN;              // f.rkN: fish hung this visit
            public bool Potter, Spin;    // f.potter, f.spin: at the pottery wheel, at the spinning wheel (step U54)
            public bool YarnDone;        // f.yarnDone: this visit's skein told
            public bool Smith, ShoeDone; // f.smith: at the anvil (step U55); f.shoeDone: this visit's horseshoe told
            public double HamP;          // f.hamP: where in its swing the hammer was
            public bool Grind, GrDone, GrOn;   // f.grind: at the grindstone; f.grDone: its axe told; f.grOn: the blade on the stone
            public double GrSp;          // f.grSp: time to the next sparks
            public bool Wb, WbS;         // f.wb: at the workbench (step U56); f.wbS: pushing the plane (a stroke to finish)
            public double WbT;           // f.wbT: time at the plane
            public bool Loom, LStop, Bask, BStop;   // f.loom, f.bask: at the loom, at the basket (step U57); f.lStop, f.bStop: the last row is done
            public double LT, BT;        // f.lT, f.bT: time at the loom, at the basket
            public int Lc = -1, Bc = -1; // f.lc, f.bc: the pass whose row is counted
            public bool Shd;             // f.shd: at the well sweep (step U58)
            public double ShT;           // f.shT: time at it
            public int ShC = -1;         // f.shC: the draw whose bucket is counted
            public bool Arch, AStop, Aw, AN;   // f.arch: at the archery target (step U59); f.aStop: the last round is done; f.aw: the bow up; f.aN: an arrow on the string
            public double AT, Ad;        // f.aT: time at it; f.ad: how far the string is drawn
            public int Ac = -1, Ak = -1, AP;   // f.ac: the round; f.ak: the shot made; f.aP: arrows pulled out this round
            public bool Paint, Gh;       // f.paint: at the easel; f.gh: in the greenhouse (step U61)
            public double GhR;           // f.ghR: which way along the greenhouse's aisle the resident faces
            public bool Gz, Bal, BDn, Dance;   // f.gz: in the gazebo; f.bal: playing the balalaika; f.bDn: dancing before the stage; f.dance: hopping (step U62)
            public double GzT, BBase;    // f.gzT: time in the gazebo; f.bBase: which way a dancer faces the stage
            public double Umb;           // f.umb: how far its umbrella is open, 0..1 (step U80, Core/Umbrellas)
            public bool Water, Pour, WDone;   // f.water: at the rain barrel with the can (step U81); f.pour: pouring; f.wDone: counted
            public double WtE;           // time - f.wt0: how long it has been there
            public bool Gor, GStop;      // f.gor: playing gorodki (step U63); f.gStop: the last round is done
            public double GT, Gw;        // f.gT: time at it; f.gw: how far the bat is swung back
            public int Gc = -1;          // f.gc: the round whose throw is made
            public int Pup, Pus;         // f.pup: 1 playing in the puppet booth, 2 watching (step U64); f.pus: which side the watcher stands
            public bool Oven, Baked;     // f.oven: baking at the outdoor oven (step U65); f.baked: this visit's loaf is out
            public bool Ban;             // f.ban: steaming in the bath house (step U66)
            public bool Story;           // f.story: reading on the storyteller's bench (step U67)
            public double StT;           // f.stT: time reading
            public bool WwW;             // f.wwW: watching the water wheel (step U68)
            public bool Fishing;         // f.fishing: fishing from the jetty (step U70)
            public bool Set; public double SetX, SetZ;   // at a decoration: drawn shifted like it, not like the ground under the feet, or it sat beside its stool (step U1035)
            public bool Edge;            // sits on the end of the jetty, the legs over the water (step U1034)
            public bool Jam, JarDone;    // f.jam: stirring the jam (step U623); f.jarDone: this visit's jar is on the shelf
            public bool Cab, CabDone; public double CabA;   // f.cab: chopping cabbage (step U910, Core/CabbageTub); f.cabDone: it is in the tub; f.cabA: where the chopper is in its stroke, 0..1
            public SkiRack.Run Ski;      // f.ski: on skis from the rack (step U910, Core/SkiRack)
            public bool App, AppDone;    // f.app: on the ladder at an apple tree (step U654); f.appDone: this basket is counted
            public double Pk;            // f.pk: how full the basket is
            public bool Swim; public int SwP; public double SwT, SwR, SwA, SwD;   // f.swim, swP, swT, swR, swA: swimming from the jetty, how far it is (step U619); where the jetty points
            public int Icv, Ics, ConeC;  // f.icv: 1 selling at the ice-cream cart, 2 buying (step U104); f.ics: the buyer's side; f.coneC: its scoop's colour
            public double IcT;           // f.icT: how long the buyer has been there
            public bool Cone;            // f.cone: the buyer has its ice cream
            public double FishT;         // f.fishT: till the next fish bites
        }

        // PROC: a workshop's worker takes n of its raw stuff from the store while the store keeps at least `keep`, works
        // it by the workshop and brings m of what it makes (step U25: the sawmill, 2 wood -> 2 planks, under 20 planks;
        // step U39: the bakery; step U41: the carpenter's, 2 planks -> 1 furniture, up to goodsCap)
        public sealed class Proc { public string In, Out, Job; public int N, Keep, M; public Func<Folk, bool> Full; }
        public static readonly Dictionary<string, Proc> PROC = new Dictionary<string, Proc>
        {
            { "sawmill", new Proc { In = "wood", N = 2, Keep = 12, Out = "planks", M = 2, Job = "saw", Full = fk => fk.Stock.Planks >= 20 } },
            { "bakery", new Proc { In = "food", N = 2, Keep = 6, Out = "food", M = 5, Job = "bake" } },   // step U39
            { "carpenter", new Proc { In = "planks", N = 2, Keep = 4, Out = "furn", M = 1, Job = "craft", Full = fk => fk.Stock.Furn >= fk.GoodsCap() } },   // step U41
        };

        // a tree, bush or boulder that was just removed and shrinks away (dying, t += dt * 5)
        public sealed class Dying { public int C, Type; public double T; }

        public const int GAIN_TREE = 2, GAIN_ROCK = 3, GAIN_BUSH = 2, MaxMarks = 60;
        public const double WORK_CLEAR = 2.2;
        public static readonly Dictionary<string, double> WORK_T = new Dictionary<string, double> { { "clear", 2.2 }, { "chop", 17 }, { "pick", 5 }, { "seek", 6 }, { "fish", 4.8 }, { "mine", 8 }, { "farm", 5 }, { "saw", 5 }, { "bake", 4 }, { "craft", 6 }, { "weave", 7 }, { "explore", 12 }, { "build", 0 } };
        public static readonly Dictionary<string, string> RES_OF = new Dictionary<string, string> { { "lumber", "wood" }, { "gather", "food" }, { "fisher", "food" }, { "farm", "food" }, { "quarry", "stone" }, { "sawmill", "planks" }, { "bakery", "food" } };
        public readonly float[] GrowS;      // growS: how grown a tree is, 1 for every tree of a new game
        public readonly float[] RegrowT;    // regrowT: seconds until a felled tree comes back as a sapling
        public readonly float[] BushT;      // bushT: seconds until a picked bush has berries again
        double slowT, growT, treeT;
        public const int START_FOLK = 5, FOOD_PER_FOLK = 3;
        public const double GROW_EVERY = 12;
        public Func<int, bool> Festive;     // a party is held on that cell (step U1213, Core/Gathering): whoever is not of it keeps off it
        public Func<int, bool> EarthBusy;   // a cell in the unconfirmed earth change: no sapling there
        public event Action<Person> Arrived;
        public Func<Person, bool> Ferried;           // a boat brings the newcomer and tells of it (step U1202, Core/Landfall; null: it stands by the hall)
        public static readonly Dictionary<string, int> PackCol = new Dictionary<string, int>
            { { "wood", 0xa9825a }, { "stone", 0xa9aeab }, { "food", 0xd9455a }, { "planks", 0xe6ca93 }, { "furn", 0xc79a62 }, { "cloth", 0xe8e2f0 } };   // PACK_COL

        public readonly List<Person> People = new List<Person>();
        public readonly HashSet<int> Called = new HashSet<int>();      // the marked cells a building waits for (Core/Groundwork)
        public readonly byte[] Mark;                            // 1 on cells the player marked for clearing
        public readonly Dictionary<int, string> Homes = new Dictionary<int, string>();   // bay.homes: resident -> "i,j" of the house
        public readonly HashSet<string> ChronKeys = new HashSet<string>();               // chronKeys: things that happen once (saved as lk)

        // the housewarming (HW, step U17): the new house, seconds left, whether the guests have come, how many were invited
        public Building HwB; public double HwT; public bool HwArr; public int HwN, HwCount;
        public event Action<Building> PartyBegan;   // the first guest came: confetti (hwArrive)
        static readonly string[] FOLK_NAMES = { "Мила", "Тихон", "Ива", "Савва", "Лада", "Матвей", "Вера", "Яков", "Нина", "Фома", "Зоя", "Лука", "Ася", "Прохор", "Тая", "Клим", "Уля", "Назар", "Рада", "Ефим", "Даша", "Глеб", "Поля", "Остап", "Майя", "Демид", "Варя", "Игнат" };

        // step U858: the page's 28 names began again with «Мила 2»; in the campaign 72 more come after them, women and men by turns as above
        static readonly string[] MORE_NAMES = { "Агата", "Борис", "Стеша", "Макар", "Злата", "Архип", "Луша", "Егор", "Марта", "Захар", "Дуня", "Родион", "Алёна", "Кузьма", "Груня", "Семён", "Лиза", "Гордей", "Фрося", "Мирон", "Настя", "Влас", "Ксеня", "Данила", "Оля", "Тимофей", "Устя", "Лев", "Люба", "Степан", "Глаша", "Никита", "Тоня", "Пахом", "Яна", "Роман",
            "Ника", "Трофим", "Аня", "Богдан", "Клава", "Филипп", "Надя", "Емельян", "Катя", "Артём", "Юля", "Харитон", "Таня", "Олег", "Лена", "Фёдор", "Алина", "Илья", "Света", "Герман", "Галя", "Павел", "Инна", "Денис", "Маруся", "Кирилл", "Нюра", "Антон", "Олеся", "Юрий", "Василиса", "Иван", "Рита", "Леонид", "Зина", "Платон" };
        public static bool Many;      // set with the world
        // folkName(k)
        public static string Name(int k)
        {
            string own = Wardrobe.NameOf(k, false); if (own != null) return own; int all = FOLK_NAMES.Length + (Many ? MORE_NAMES.Length : 0), q = k % all; return (q < FOLK_NAMES.Length ? FOLK_NAMES[q] : MORE_NAMES[q - FOLK_NAMES.Length]) + (k >= all ? " " + (k / all + 1) : "");
        }
        public readonly HashSet<int> Reserved = new HashSet<int>();
        public readonly Dictionary<int, int> Resting = new Dictionary<int, int>();   // resting: residents at or going to a decoration
        public const int T_BENCH = 12, T_WELL = 13, T_FOUNTAIN = 15, T_SWING = 22, T_HAMMOCK = 44, T_ROCKER = 50, T_FIREPIT = 51, T_PICNIC = 45, T_CHOP = 54, T_TELESCOPE = 67,
                         T_CHECKERS = 62, T_SAMOVAR = 72, T_CHIMES = 64, T_RACK = 73,
                         T_POTTER = 59, T_SPIN = 69, T_ANVIL = 68, T_GRIND = 91, T_BENCHWORK = 74, T_LOOM = 79, T_BASKET = 84, T_SWEEP = 76, T_ARCHERY = 80, T_EASEL = 57, T_GREENHOUSE = 58, T_GAZEBO = 81, T_STAGE = 85, T_GORODKI = 77, T_PUPPETS = 78, T_OVEN = 60, T_BANYA = 53, T_STORY = 88, T_WATERWHEEL = 86, T_JETTY = 32, T_BARREL = 71, T_ICECART = 75;
        public Func<int> Lifted;         // the decoration being moved (dragD.c), not counted for restN
        public Func<double> Eve;         // eve: how far the evening has come (the hammock is not for the evening)
        public Func<double, bool> Rain;  // weather.cur === 'rain' && weather.k > over (Core/Weather, steps U79, U80)
        public Func<int, double> BarrelLv;               // how full the rain barrel on cell c is, -1 unseen (Core/RainBarrel, step U81)
        public Action<Person, double, double> WaterFolk; // waterFolk(f, dt, t)
        public Func<Person, double, double> ChkLean;   // chkFolk: how a checkers player leans, by its game (Core/Tables)
        public Action<int> TeaMet;       // teaMet(c): a second one sat down to tea at the samovar on cell c (Core/Tables)
        public Func<int, bool> RackNeed; // rackNeed(c): the rack has work (Core/FishRacks)
        public Action<int> RackSat;      // a resident came to the rack on cell c (its hooks, the first time)
        public Action<Person, double> RackFolk;   // rackFolk(f, dt)
        public Action<int> PotSat, SpinSat;       // a resident sat down at the pottery wheel or the spinning wheel on cell c (Core/Crafts)
        public Action<Person, double, double> PotFolk, SpinFolk;   // potFolk(f, dt, t), spinFolk(f, dt, t)
        public Action<int> AnvSat;       // a resident came to the anvil on cell c (Core/Smithy)
        public Action<Person, double, double> SmithFolk, GrindFolk;   // smithFolk(f, dt, t), grindFolk(f, dt, t)
        public Action<Person, double> WbFolk;     // wbFolk(f, dt) (Core/Workbench)
        public Action<Person, double> LoomFolk, BaskFolk;   // loomFolk(f, dt), baskFolk(f, dt) (Core/Weaving)
        public Action<Person, double> ShdFolk;    // shdFolk(f, dt) (Core/Sweep)
        public Action<Person, double, double> ArcFolk;   // arcFolk(f, dt, t) (Core/Archery)
        public Func<int, bool> Hangs;    // step U1287: a picture of the player's stands on this cell's easel: who comes only looks at it, without a brush
        public Action<int> PaintSat;     // paintStart(c): a resident came to the easel on cell c (Core/Easel)
        public Action<Person, double, double> PaintFolk, GhFolk;   // paintFolk(f, dt, t) (Core/Easel), ghFolk(f, dt, t) (Core/Greenhouse)
        public Action<Person, double, double> GazFolk, BalFolk, DanceFolk;   // gazFolk (Core/Gazebo), balFolk, danceFolk (Core/Stage): (f, dt, t)
        public Action<Person, double, double> GorFolk;   // gorFolk(f, dt, t) (Core/Gorodki)
        public Func<int, bool> GorDirty;                 // the town on cell c is untidy (Core/Gorodki)
        public Action<Person, double, double> PupFolk;   // pupFolk(f, dt, t) (Core/Puppets)
        public Action<Person, double, double> OvenFolk;  // ovenFolk(f, dt, t) (Core/Oven)
        public Action<int, int> BanSteam;                // banSteam(c, n): n puffs of steam at the bath house's door (Core/Banya)
        public Action<Person, double, double> StoryFolk; // storyFolk(f, dt, t) (Core/Story)
        public Action<Person, double, double> IcFolk;    // icFolk(f, dt, t) (Core/IceCream, step U104)
        public Func<int, double> ShoreRot;               // waterRot(c): how the shore ones face the water (Decor.WaterRot)
        public Func<int, bool> LowShore;                 // lowShore(c) (Decor.LowShore)
        public Action<Person, double, double> FishFolk;  // fishFolk(f, dt, t) (Core/Jetty)
        public Func<Person, int, double, bool> SwimSit;  // whoever has come to the jetty jumps in instead of fishing (step U619, Core/JettySwim; null: nobody)
        public Action<Person, double, double> SwimFolk;  // swimFolk(f, dt, t)
        public Func<bool> JamFine;                       // the weather for cooking jam outside (step U623, Core/JamPot; null: nobody does)
        public Action<Person, double, double> JamFolk;   // jamFolk(f, dt, t)
        public Func<bool> CabFine;                       // the weather for chopping cabbage outside (step U910, Core/CabbageTub; null: nobody does)
        public Action<Person, double, double> CabFolk;   // cabFolk(f, dt, t)
        public Func<int, bool> SkiFine;                  // from the rack on cell c one can ski now (step U910, Core/SkiRack; null: nobody does)
        public Func<int, int> SkiRoom;                   // how many can ski from there at once
        public Func<int, SkiRack.Run> SkiRun;            // the line to ski on from there; null: none
        public Func<bool> SkiWish;                       // now and then somebody free walks to the snow to ski, however far (null: never)
        public Action<Person, double, double> SkiFolk;   // skiFolk(f, dt, t)
        public Func<int, bool> AppleRipe;                // the apple tree on cell c has ripe apples to pick (step U654, Core/AppleTrees; null: none)
        public Action<Person, double, double> AppleFolk; // appFolk(f, dt, t)
        public readonly Dictionary<int, double> RockA = new Dictionary<int, double>();   // rockA: each rocking chair's tilt
        static readonly int[] CELL_KINDS = { T_ROCKER, T_FIREPIT, T_CHOP, T_TELESCOPE, T_CHECKERS, T_SAMOVAR, T_CHIMES, T_RACK, T_POTTER, T_SPIN, T_ANVIL, T_GRIND, T_BENCHWORK, T_LOOM, T_BASKET, T_SWEEP, T_ARCHERY, T_EASEL, T_GREENHOUSE, T_GAZEBO, T_STAGE, T_GORODKI, T_PUPPETS, T_OVEN, T_BANYA, T_STORY, T_WATERWHEEL, T_JETTY, T_BARREL, Kids.T_CAROUSEL, Kids.T_SEESAW, Pens.T_HUTCH, Pens.T_GOAT, Rides.T_HORSE, Rides.T_SWINGBOAT, Strides.T_GIANT, RingToss.T_RINGTOSS, T_ICECART, RopeSwings.T_SWING, Postman.T_BOX, JamPot.T_JAM, AppleTrees.T_APPLE, CabbageTub.T_CABBAGE, SkiRack.T_SKIS, PumpkinPatch.T_PUMPKINS, T_FOUNTAIN, WindDecor.T_VANE, WindDecor.T_SUNFLOWERS, WindDecor.T_PINWHEEL, WindDecor.T_BELL, T_SWING };   // rockCells, fpCells, chopCells, telCells, chkCells, samCells, chmCells, rackCells, potCells, spinCells, anvCells, grCells, wbCells, loomCells, bskCells, shCells, arcCells, easCells, ghCells
        readonly Dictionary<int, List<int>> cells = new Dictionary<int, List<int>>();
        int restV = -1, restN;
        public readonly List<Dying> DyingList = new List<Dying>();
        public readonly Stock Stock;
        public Construction Sites;                              // building sites to work on (step U11)
        public event Action<string, bool> Toast;
        public event Action<Person, int, int> Brought;        // step U1212: a resident brought a rare find that was not there yet: the collection, the piece
        public event Action<Person, string, int> Gained;       // a resident put n of r into the store (floatText)
        readonly LandShape land;
        readonly Lands lands;
        readonly Random rnd;
        public int HallI, HallJ;         // buildings[0], the hall

        public Folk(LandShape land, Lands lands, int hallI, int hallJ, int seed, Stock stock = null)
        {
            this.land = land; this.lands = lands; HallI = hallI; HallJ = hallJ; rnd = new Random(seed);
            Mark = new byte[land.N]; Stock = stock ?? new Stock();
            GrowS = new float[land.N]; RegrowT = new float[land.N]; BushT = new float[land.N];
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_TREE) GrowS[c] = 1;
        }

        double R() => rnd.NextDouble();

        public bool Walkable(int c) => !land.NeighbourAt(c) && (land.Heights[c] >= 2 || land.BridgeAt[c] == 1);   // walkable(c,realH)
        public bool NoStair;   // noStair70: the stable's cart looks for a way without staircases (step U95)
        public bool CanStep(int a, int b) => Walkable(b) && land.Bld[b] == 0 && !lands.Hidden(b) && !(NoStair && land.StairCell[b] != 0)
                                             && (Math.Abs(land.Lvl(b) - land.Lvl(a)) <= 1.01 || !NoStair && land.StairJoins(a, b));
        public int CellOf(Person f) => land.Idx(Math.Min(Math.Max((int)Math.Floor(f.X), 0), land.W - 1), Math.Min(Math.Max((int)Math.Floor(f.Z), 0), land.H - 1));

        // hallSpot(k): the k-th free land cell in the ring around the hall
        public void HallSpot(int k, out double x, out double z)
        {
            var spots = new List<int>();
            for (int j = HallJ - 1; j <= HallJ + 2; j++)
                for (int i = HallI - 1; i <= HallI + 2; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    if (i >= HallI && i <= HallI + 1 && j >= HallJ && j <= HallJ + 1) continue;
                    int c = land.Idx(i, j);
                    if (Walkable(c) && land.Bld[c] == 0) spots.Add(c);
                }
            if (spots.Count == 0) { x = HallI + 1; z = HallJ + 2.6; return; }
            int s = spots[k % spots.Count];
            x = s % land.W + .5; z = s / land.W + .5;
        }

        public void Spawn(int n)
        {
            People.Clear(); Homes.Clear(); Resting.Clear(); HwB = null; HwT = 0; HwArr = false;
            for (int k = 0; k < n; k++) { HallSpot(k * 3 + 5, out double x, out double z); Add(x, z); }
        }

        // the residents' part of load() and spawnFolk(loadedPop) (step U14): every tree is grown, picked bushes
        // fill again in 10..30 s, felled trees (rg) come back in 12..32 s, and each finished workplace takes
        // back its saved number of workers from the new residents
        public void Restore(int pop, int[] rg, int[] workers)
        {
            Reserved.Clear(); DyingList.Clear();
            for (int c = 0; c < land.N; c++)
            {
                GrowS[c] = 1; RegrowT[c] = 0;
                BushT[c] = land.Obj[c] == Flora.T_BUSH_EMPTY ? (float)(10 + R() * 20) : 0;
            }
            if (rg != null) foreach (int c in rg) if (c >= 0 && c < land.N) RegrowT[c] = (float)(12 + R() * 20);
            Spawn(pop);
            var list = Sites != null ? Sites.List : null;
            if (list == null || workers == null) return;
            for (int k = 0; k < list.Count && k < workers.Length; k++)
            {
                var b = list[k]; int w = workers[k];
                if (!b.Done || !Construction.Kinds.TryGetValue(b.T, out var d) || d.Max <= 0) continue;
                foreach (var f in People) { if (w <= 0) break; if (f.Role == null) { f.Role = b; w--; } }
            }
        }

        Person Add(double x, double z)
        {
            var f = new Person { X = x, Z = z, OX = (R() - .5) * .36, OZ = (R() - .5) * .36, Wait = R() * 1.5, Ph = R() * 6, Col = Cols[People.Count % Cols.Length] };
            People.Add(f);
            return f;
        }

        public Wayfinder Ways;                        // step U686: round the trees and straight over the meadow (null: as on the page)
        void Go(Person f, List<int> path, string next = "idle") { f.Path = Ways != null ? Ways.Pull(f.X, f.Z, CellOf(f), path, f.OX, f.OZ) : path; f.Pi = 0; f.SegOK = f.Climb = false; f.Next = next; f.State = "walk"; if (path.Count == 0) Arrive(f); }
        // step U1290: another way to where it is going, for the nearest one is hushed now
        public void Rounds(Person f) { if (f.State != "walk" || f.Path == null || f.Pi >= f.Path.Count) return; int end = f.Path[f.Path.Count - 1]; var p = PathTo(CellOf(f), end); if (p != null && p.Count > 0 && !Ways.Disturbs(f.X, f.Z, p, 0)) Go(f, p, f.Next); }
        // Whether the next stretch of its way is still open. A straight stretch over several cells may go down a slope of several low steps, so the
        // levels of its ends say nothing: until step U699 such a resident gave its way up, looked for one, found the same and stood there for ever
        bool CanGo(Person f, int c, int tc, double tx, double tz) => f.Climb ? Enters(tc) :
            Ways != null && Math.Abs(c % land.W - tc % land.W) + Math.Abs(c / land.W - tc / land.W) > 1 ? Ways.Clear(f.X, f.Z, c, tx, tz, tc) : CanStep(c, tc);
        public void Send(Person f, List<int> path, string next) => Go(f, path, next);   // go(f, path, next) for a scene (step U552)
        public Func<Person, bool> SceneHolds;    // a scene holds the resident (step U553; null: none)
        public Func<Person> Yields;              // somebody whom a scene can do without is set free, the player waits for them elsewhere (step U1250; null: none)
        // wdFree, as far as the game's residents go: a free idle resident no scene holds
        public bool SceneFree(Person f) => f.Role == null && f.State == "idle" && f.CarryR == null && !f.Load && f.JobKind == null && !f.Rest && !f.Hw && !f.Ham
            && !(SceneHolds != null && SceneHolds(f));
        public Func<Person, bool> SceneArrive;   // a scene's own f.next on arrival: true when it took the resident (step U552)
        public Func<Person, bool> Strolls;       // a walk of its own for one with nothing to do: true when it has set off (step U677; null: none)
        public Func<Person, bool> Indoors;       // one who is seen in the open house and stays there while there is nothing to do (step U1187; null: nobody)
        public Func<Person, double> Meet;        // come to another to talk: how many seconds it stays (step U694)
        public Func<Person, bool> SceneWander;   // a resident with nothing to do: true when a scene has sent it somewhere (step U605; null: none)

        void Arrive(Person f)
        {
            if (SceneArrive != null && SceneArrive(f)) return;
            if (f.Next == "bayCargo") { CollectBayFish(f); return; }
            if (f.Next == "take")   // at the store: take the workshop's raw stuff if it is still there
            {
                f.Path = null; f.JobKind = null; f.State = "idle"; f.Wait = .15;
                var pr = f.Role != null && PROC.TryGetValue(f.Role.T, out var q) ? q : null;
                if (pr != null && Stock.Get(pr.In) >= pr.N) { Stock.Add(pr.In, -pr.N); f.Load = true; }
                return;
            }
            if (f.Next == "work")
            {
                // a site ignores wt; with the tools workshop every job takes a quarter less (step U40)
                f.State = "work"; f.Wt = (f.JobKind != null && WORK_T.TryGetValue(f.JobKind, out double wt) ? wt : WORK_CLEAR) * (Works("tools") ? .75 : 1);
                if (f.JobC >= 0) { int tc = f.JobC; f.Rot = Math.Atan2(tc % land.W + .5 - f.X, tc / land.W + .5 - f.Z); }
            }
            else if (f.Next == "deposit") { Deposit(f); f.State = "idle"; f.Wait = .25; }
            else if (f.Next == "fest")   // at the festival: face the hall and cheer for 1.4..3 s
            {
                f.State = "idle"; f.Next = "idle"; f.Cheer = true; f.Wait = 1.4 + R() * 1.6;
                var h = (f.FN ? Sites?.Of70("nhall") : null) ?? Sites?.Hall;   // f.fN && nhB72() || buildings[0] (step U97)
                if (h != null) f.Rot = Math.Atan2(h.I + 1 - f.X, h.J + 1 - f.Z) + (R() - .5) * .8;
            }
            else if (f.Next == "rest")   // at the decoration: work first, otherwise sit down (step U48)
            {
                f.State = "idle"; f.Next = "idle";
                if (AssignWork(f)) { EndRest(f); return; }
                Sit(f);
            }
            else if (f.Next == "hw")
            {
                f.State = "idle"; f.Next = "idle"; f.Hw = true; f.Wait = 9 + R() * 4;
                if (HwB != null) f.Rot = Math.Atan2(HwB.I + 1 - f.X, HwB.J + 1 - f.Z) + (R() - .5) * .5;
                HwArrive();
            }
            else if (f.Next == HomeWalks.NEXT) { f.State = "idle"; f.Next = "idle"; f.Wait = 2 + R() * 4; }   // step U677
            else if (f.Next == Meetings.NEXT) { f.State = "idle"; f.Next = "idle"; f.Wait = Meet != null ? Meet(f) : 1; }   // step U694
            else f.State = "idle";
        }

        // ---------- the fishers' basket (step U20) ----------

        public Bay Bay;
        public Journal Journal;   // step U22: the settlement's journal (saved with the folk, like the bay)

        public bool HasBayParcel() { foreach (var f in People) if (f.BayParcel) return true; return false; }
        public bool HasJob(string kind) { foreach (var f in People) if (f.JobKind == kind) return true; return false; }

        // deliverBayFish(): the first free idle resident who can walk to the pier goes for the basket
        public void DeliverBayFish(Building pier)
        {
            if (Sites == null || pier == null) return;
            for (int late = land.ArtRevision >= 455 && SceneHolds != null ? 0 : 1; late < 2; late++) foreach (var f in People)      // step U1228: rather one who is in no scene: the keeper of the tea house was called away from her guests
            {
                if (f.Role != null || f.JobKind != null || f.CarryR != null || f.State != "idle" || f.Hw || f.Rest || late == 0 && SceneHolds(f)) continue;
                var path = Search(CellOf(f), c => Sites.InRing(c, pier), land.Idx(pier.I, pier.J), RING);
                if (path == null) continue;
                f.JobKind = "bayCargo"; Go(f, path, "bayCargo");
                return;
            }
        }

        // collectBayFish(f): the basket becomes what the resident carries to the store
        void CollectBayFish(Person f)
        {
            f.JobKind = null;
            if (Bay == null || Bay.Cargo == 0) { f.State = "idle"; return; }
            f.Path = null; f.Next = "idle"; f.CarryR = "food"; f.CarryN = Bay.Cargo; f.BayParcel = true; Bay.Cargo = 0;
            f.State = "idle"; f.Wait = 0;
        }

        // abortJob(f)
        void Abort(Person f)
        {
            EndRest(f);
            if (f.JobC >= 0) Reserved.Remove(f.JobC);
            if (f.JobKind == "build" && f.JobB != null) f.JobB.Nb = Math.Max(0, f.JobB.Nb - 1);
            f.JobKind = null; f.JobC = -1; f.JobB = null; f.JobPr = null; f.Path = null; f.State = "idle"; f.Wait = .4;
        }

        // step U1233: whoever is at the work of their place, with empty hands, leaves it for a while; false: they can't just now
        public bool Spares(Person f) => !(f.Role == null || f.CarryR != null || f.Load || f.Away || f.Rest || f.Hw || f.Ham || f.JobKind == "build" || SceneHolds != null && SceneHolds(f));
        public bool Leaves(Person f)
        {
            if (!Spares(f)) return false;
            if (f.JobKind != null) Abort(f); return true;
        }

        // step U1263: a builder puts the work down for a while, to help beside the site (Core/Wallcrew)
        public bool Callsaway(Person f) { if (f.JobKind != "build") return false; Abort(f); return true; }

        // demolish(k): whoever builds the building stops, its workers go free, and a housewarming there ends
        public void Forget(Building b)
        {
            foreach (var f in People)
            {
                if (f.JobKind == "build" && f.JobB == b) Abort(f);
                if (f.Role == b) Unassign(f, b);
            }
            if (HwB == b)
            {
                foreach (var f in People) { if (f.Next == "hw" && f.State == "walk") f.Next = "idle"; if (f.Hw) f.Wait = Math.Min(f.Wait, .5); }
                HwB = null; HwT = 0; HwArr = false;
            }
        }

        // unassign(f, b): the worker goes free; raw stuff on the way to the workshop goes back to the store
        void Unassign(Person f, Building b)
        {
            Abort(f); f.Role = null;
            if (f.Load) { f.Load = false; if (PROC.TryGetValue(b.T, out var pr)) Stock.Add(pr.In, pr.N); }
        }

        // ---------- the festival by the hall (step U28) ----------

        public double FestT;   // festT: seconds the festival still lasts
        public event Action Fanfare;   // a festival begins (step U636: four notes)

        // startFest(sec): the festival lasts at least sec seconds; free idle residents set off soon
        public void StartFest(double sec = 12)
        {
            if (Sites == null || Sites.Hall == null) return;
            FestT = Math.Max(FestT, sec); Fanfare?.Invoke();
            foreach (var f in People)
                if (f.Role == null && f.State == "idle" && !f.Rest && f.CarryR == null) f.Wait = Math.Min(f.Wait, .2 + R() * 1.2);
        }

        // seekFest(f): walk to a free cell in front of the hall (or round it), at most 26 steps away; with the people's
        // hall (step U97) the nearer of the two is tried first
        public bool SeekFest(Person f)
        {
            var h0 = Sites != null ? Sites.Hall : null;
            if (h0 == null) return false;
            var nb = Sites.Of70("nhall");
            var hs = new List<Building> { h0 };
            if (nb != null)
            {
                if (Math.Sqrt((nb.I + 1 - f.X) * (nb.I + 1 - f.X) + (nb.J + 1 - f.Z) * (nb.J + 1 - f.Z)) < Math.Sqrt((h0.I + 1 - f.X) * (h0.I + 1 - f.X) + (h0.J + 1 - f.Z) * (h0.J + 1 - f.Z))) hs.Insert(0, nb);
                else hs.Add(nb);
            }
            int c0 = CellOf(f);
            if (Many) foreach (var h in hs) { var way = FestSpot(f, c0, h); if (way != null) { f.FN = h == nb; Go(f, way, "fest"); return true; } }
            foreach (var h in hs)
            {
                var p = BfsPath(c0, x => FestNear(land, h, x, true), Steps(26));
                if (p == null || p.Count > 26) p = BfsPath(c0, x => FestNear(land, h, x, false), Steps(26));
                if (p != null && p.Count <= 26) { f.FN = h == nb; Go(f, p, "fest"); return true; }
            }
            return false;
        }

        // step U883: a large settlement stands round the building in rows, one to a cell and none in the flower beds; on the page thirty of them stood on the same two cells. The way to such a cell
        // (an empty one: the resident stands well already), null: there is none so near
        public const int FEST_FAR = 4; readonly HashSet<int> festFull = new HashSet<int>();
        List<int> FestSpot(Person f, int c0, Building h)
        {
            festFull.Clear(); foreach (var q in People) if (q != f) festFull.Add(q.Path != null && q.Path.Count > 0 ? q.Path[q.Path.Count - 1] : CellOf(q));
            bool Good(int x, int far) => !festFull.Contains(x) && land.Obj[x] == 0 && land.Rock[x] == 0 && land.StairCell[x] == 0 && land.BridgeAt[x] == 0 && land.Heights[x] >= 2 && FestAway(land, h, x) is int a && a > 0 && a <= far;
            if (Good(c0, FEST_FAR)) return new List<int>(); foreach (int far in new[] { 2, FEST_FAR }) { var p = BfsPath(c0, x => Good(x, far), Steps(26)); if (p != null && p.Count <= 26) return p; } return null;
        }
        // how many cells from the walls of a building; 0: in it, or in another
        public static int FestAway(LandShape land, Building h, int x)
        {
            if (land.Bld[x] != 0) return 0; int i = x % land.W, j = x / land.W, g = Construction.Big(h.T) ? 1 : 0; return Math.Max(Math.Max(Math.Max(h.I - g - i, 0), i - h.I - 1 - g), Math.Max(Math.Max(h.J - g - j, 0), j - h.J - 1 - g));
        }

        // ---------- the housewarming (step U17) ----------

        // chronOnce(k): true the first time only
        public event Action<string> Chronicled;                                          // a key is told for the first time (step U643, Core/Chronicle)
        public bool ChronOnce(string key) { if (!ChronKeys.Add(key)) return false; Chronicled?.Invoke(key); return true; }

        // festNear72(h, x, front): a free cell in the two rows in front of a building, or anywhere up to 2 cells round it
        public static bool FestNear(LandShape land, Building h, int x, bool front)
        {
            int i = x % land.W, j = (x - i) / land.W, g = Construction.Big(h.T) ? 1 : 0;
            if (land.Bld[x] != 0) return false;
            int dx = Math.Max(Math.Max(h.I - g - i, 0), i - h.I - 1 - g), dz = Math.Max(Math.Max(h.J - g - j, 0), j - h.J - 1 - g);
            return front ? j > h.J + 1 + g && dz <= 2 && dx <= 1 : Math.Max(dx, dz) <= 2 && dz + dx > 0;
        }

        // hwStart(k): up to four free residents within 22 cells, the nearest first, walk to the new house;
        // with fewer than two there is no party
        public Func<Building, bool> Welcomes;        // a scene takes the housewarming over (step U1209, Core/Housewarming; null: as on the page)
        public void Party(Building b) { HwCount++; PartyBegan?.Invoke(b); }      // paper flies over the house
        public event Action<double, double, double> PaperFlies; public void Cheer(double x, double y, double z) => PaperFlies?.Invoke(x, y, z);      // the same over a table, low and in small pieces: at a place of the drawn map (step U1213)
        public int HwStart(Building b, bool plain = false)
        {
            if (!plain && Welcomes != null && Welcomes(b)) return 0;
            var taken = new HashSet<int>(); int n = 0;
            HwB = b; HwT = 40; HwArr = false;
            var list = new List<Person>();
            foreach (var f in People)
                if (f.Role == null && f.State == "idle" && f.CarryR == null && f.JobKind == null && !f.Hw && !f.Rest && Dist(f, b) < 22) list.Add(f);
            list = StableByDist(list, b);   // the nearest first; ties keep the residents' order, as JavaScript's sort does
            foreach (var f in list)
            {
                if (n >= 4) break;
                int c0 = CellOf(f);
                var p = BfsPath(c0, x => !taken.Contains(x) && FestNear(land, b, x, true) && land.Heights[x] >= 2, Steps(30));
                if (p == null || p.Count > 30) p = BfsPath(c0, x => !taken.Contains(x) && FestNear(land, b, x, false) && land.Heights[x] >= 2, Steps(30));
                if (p == null || p.Count > 30) continue;
                taken.Add(p.Count > 0 ? p[p.Count - 1] : c0);
                Go(f, p, "hw"); n++;
            }
            if (n < 2)
            {
                foreach (var f in People) { if (f.Next == "hw" && f.State == "walk") f.Next = "idle"; if (f.Hw) f.Wait = Math.Min(f.Wait, .5); }
                HwB = null; HwT = 0; HwArr = false;
                return 0;
            }
            HwN = n; HwCount++;
            foreach (var f in People) if (f.Hw && f.State == "idle") { HwArrive(); break; }
            return n;
        }

        static double Dist(Person f, Building b) { double dx = f.X - b.I - 1, dz = f.Z - b.J - 1; return Math.Sqrt(dx * dx + dz * dz); }

        static List<Person> StableByDist(List<Person> list, Building b)
        {
            var idx = new List<(double d, int k, Person f)>();
            for (int k = 0; k < list.Count; k++) idx.Add((Dist(list[k], b), k, list[k]));
            idx.Sort((x, y) => x.d != y.d ? x.d.CompareTo(y.d) : x.k.CompareTo(y.k));
            var r = new List<Person>();
            foreach (var e in idx) r.Add(e.f);
            return r;
        }

        // hwArrive(): the first guest is there; the party lasts 14 s more
        void HwArrive()
        {
            if (HwArr || HwB == null) return;
            HwArr = true; HwT = 14;
            PartyBegan?.Invoke(HwB);
            if (ChronOnce("hw1")) Toast?.Invoke("Новоселье: соседи пришли поздравить хозяев нового дома", false);
        }

        // wakeFolk(): idle residents without a workplace look for work right away
        public void Wake() { foreach (var f in People) if (f.State == "idle" && f.Role == null) f.Wait = Math.Min(f.Wait, .15); }

        // ---------- clearing ----------

        public int FreeFolk() { int n = 0; foreach (var f in People) if (f.Role == null) n++; return n; }   // freeFolk()
        public int WorkersOf(Building b) { int n = 0; foreach (var f in People) if (f.Role == b) n++; return n; }
        public bool FullOf(string t) => RES_OF.TryGetValue(t, out string r) && Stock.Get(r) >= StoreCap();   // fullOf(t)
        // Step U884. On the page the gatherers rest while the store is full, and with them rest the finds: in a late settlement with a full larder the
        // shells could never be collected (the robot player got stuck there). In the campaign those whose collection still lacks something go out all
        // the same, now and then, and look for it alone: the tree stays, nothing goes to the store.
        const double SEEK = 30;
        public static int FindsOf(string t) => t == "fisher" ? 2 : t == "lumber" ? 3 : t == "quarry" ? 4 : -1;
        public bool Seeks(string t) { int s = FindsOf(t); return Shifts && s >= 0 && Journal != null && Journal.Finds[s] != 15; }
        public int StoreCap() => Sites != null ? Sites.StoreCap() : STORE_BASE;   // storeCap() (step U37)
        public int GoodsCap() => Sites != null ? Sites.GoodsCap() : 0;           // goodsCap() (step U41)

        // changeWorkers(+1): a free resident (one without a job or a load if there is one) goes to work there
        public bool AddWorker(Building b, int maxW)
        {
            if (b == null || !b.Done || WorkersOf(b) >= maxW) return false;
            Person f = Climbs ? Handiest(b) : null;
            if (f == null) foreach (var x in People) if (x.Role == null && x.JobKind == null && x.CarryR == null) { f = x; break; }
            if (f == null) foreach (var x in People) if (x.Role == null) { f = x; break; }
            if (f == null) { Toast?.Invoke("Свободных жителей нет", true); return false; }
            if (f.JobKind != null) Abort(f);
            f.Role = b; f.Wait = 0;
            return true;
        }

        // step U716: this very resident goes to work there; and is let go again
        public bool Employ(Person f, Building b, int maxW)
        {
            if (b == null || !b.Done || f.Role != null || WorkersOf(b) >= maxW) return false;
            if (f.JobKind != null) Abort(f);
            f.Role = b; f.Wait = 0; return true;
        }
        public bool Dismiss(Person f) { if (f.Role == null) return false; Unassign(f, f.Role); return true; }

        // changeWorkers(-1) / unassign(f, b)
        public bool RemoveWorker(Building b)
        {
            foreach (var f in People) if (f.Role == b) { Unassign(f, b); return true; }
            return false;
        }

        // upgradeB: every worker of b goes free (unassign), and their number is kept for when it is done
        public int ReleaseWorkers(Building b)
        {
            int n = 0;
            foreach (var f in People) if (f.Role == b) { Unassign(f, b); n++; }
            return n;
        }

        // finishBuilding for a workplace: need = max(1, keepW) workers, from residents without a job or a load first
        public int Staff(Building b, int need, int maxW)
        {
            int got = 0;
            while (got < need && got < maxW)
            {
                Person f = null;
                foreach (var x in People) if (x.Role == null && x.JobKind == null && x.CarryR == null) { f = x; break; }
                if (f == null) foreach (var x in People) if (x.Role == null && x.CarryR == null) { f = x; break; }
                if (f == null) break;
                Abort(f); f.Role = b; f.Wait = 0; got++;
            }
            return got;
        }
        public const int STORE_BASE = 40;
        readonly HashSet<string> fullSaid = new HashSet<string>();
        static readonly Dictionary<string, string> ResName = new Dictionary<string, string> { { "wood", "дерево" }, { "stone", "камень" }, { "food", "еда" }, { "planks", "доски" } };
        public int MarkCount() { int n = 0; for (int c = 0; c < Mark.Length; c++) n += Mark[c]; return n; }

        // clearAt, once the object nearest to the finger is known: mark it, or take the mark away
        public void ToggleMark(int c)
        {
            int k = land.Obj[c];
            if (k == Flora.T_ORCHARD || k == Flora.T_ARCH || k == Flora.T_FRUIT) { Toast?.Invoke(land.Protected[c] != 0 ? "Древнее место лучше сохранить" : "Старый сад лучше сохранить", false); return; }
            if (k == 0) { Toast?.Invoke("Здесь нечего убирать", false); return; }
            if (Mark[c] != 0) { Mark[c] = 0; Toast?.Invoke("Отметка снята", false); return; }
            if (MarkCount() >= MaxMarks) { Toast?.Invoke("Слишком много отметок: дайте жителям закончить", true); return; }
            Mark[c] = 1;
            if (FreeFolk() == 0) Toast?.Invoke("Свободных жителей нет: снимите работника со здания", true);
            Wake();
        }

        // nearStorage(c): the free cells right around the hall or a finished store (step U37)
        public bool NearStorage(int c)
        {
            int i = c % land.W, j = c / land.W;
            if (i >= HallI - 1 && i <= HallI + 2 && j >= HallJ - 1 && j <= HallJ + 2 && land.Bld[c] == 0) return true;
            if (Sites != null)
                foreach (var b in Sites.List)
                    if (b.T == "store" && b.Done && Sites.InRing(c, b)) return true;
            return false;
        }

        // bfsPath(s, goal): the cheapest route (a step costs 5, on a path 3), with the prototype's own heap so
        // ties break the same way; null when there is none, empty when s itself is a goal
        int[] parA; double[] distA;
        readonly List<double> heapD = new List<double>(); readonly List<int> heapC = new List<int>();

        void HPush(double d, int c)
        {
            heapD.Add(d); heapC.Add(c);
            int i = heapD.Count - 1;
            while (i > 0) { int q = (i - 1) >> 1; if (heapD[q] <= heapD[i]) break; Swap(q, i); i = q; }
        }

        void HPop(out double d, out int c)
        {
            d = heapD[0]; c = heapC[0];
            int last = heapD.Count - 1;
            double ld = heapD[last]; int lc = heapC[last];
            heapD.RemoveAt(last); heapC.RemoveAt(last);
            if (heapD.Count > 0)
            {
                heapD[0] = ld; heapC[0] = lc;
                int i = 0;
                for (;;)
                {
                    int l = 2 * i + 1, r = l + 1, m = i;
                    if (l < heapD.Count && heapD[l] < heapD[m]) m = l;
                    if (r < heapD.Count && heapD[r] < heapD[m]) m = r;
                    if (m == i) break;
                    Swap(m, i); i = m;
                }
            }
        }

        void Swap(int a, int b) { double td = heapD[a]; heapD[a] = heapD[b]; heapD[b] = td; int tc = heapC[a]; heapC[a] = heapC[b]; heapC[b] = tc; }

        public double Far(int c) => distA[c];   // dist[c]: how far the last search went to a cell, 3 a step on a path, 5 off it (step U566)
        // far: the search ends at that distance (step U676): what is beyond is not found, and Far tells less than that only of cells within it
        public List<int> BfsPath(int s, Func<int, bool> goal, double far = double.MaxValue)
        {
            int n = land.N;
            if (parA == null || parA.Length != n) { parA = new int[n]; distA = new double[n]; }
            for (int c = 0; c < n; c++) { parA[c] = -2; distA[c] = 1e9; }
            heapD.Clear(); heapC.Clear();
            parA[s] = -1; distA[s] = 0; HPush(0, s);
            int g = -1;
            while (heapD.Count > 0)
            {
                HPop(out double d, out int c);
                if (d > distA[c]) continue;
                if (d > far) break;
                if (goal(c)) { g = c; break; }
                int i = c % land.W, j = c / land.W;
                for (int q = 0; q < 4; q++)
                {
                    int ni = i + DX[q], nj = j + DZ[q];
                    if (!land.Inb(ni, nj)) continue;
                    int nc = land.Idx(ni, nj);
                    if (!CanStep(c, nc)) continue;
                    double nd = d + (land.Path[nc] != 0 ? 3 : 5); if (Ways != null) nd += Ways.Toll(nc);
                    if (nd < distA[nc]) { distA[nc] = nd; parA[nc] = c; HPush(nd, nc); }
                }
            }
            if (g < 0) return null;
            var p = new List<int>();
            for (int c = g; c != s; c = parA[c]) p.Add(c);
            p.Reverse();
            return p;
        }

        // how far each of these residents is from a cell, for Far: the search ends when it has come to the last of them (step U955)
        public void Measure(int s, Predicate<Person> who, double far)
        {
            wanted.Clear(); foreach (var f in People) if (who(f)) wanted.Add(CellOf(f));
            int left = wanted.Count; BfsPath(s, c => left == 0 || wanted.Contains(c) && --left == 0, far);
        }
        readonly HashSet<int> wanted = new HashSet<int>();

        // The most a way of n steps costs: a search for no more than n may end there (step U687)
        public double Steps(int n) => n * (Ways != null ? 5 + Wayfinder.AROUND : 5);
        // BfsPath for a goal known to be within r cells of cell at, each way (at < 0: anywhere). A search that finds nothing goes over all the land one
        // can walk to, and the residents at leisure asked for one every second or so: for a mark to clear, a free seat. So first the cells there are
        // looked at, and with Zones whether anything in them can be reached. The answer is the same (step U687).
        // far: as in BfsPath (step U698)
        public List<int> Search(int s, Func<int, bool> goal, int at, int r, double far = double.MaxValue)
        {
            int w = land.W, i0 = 0, i1 = w - 1, j0 = 0, j1 = land.H - 1;
            if (at >= 0) { i0 = Math.Max(0, at % w - r); i1 = Math.Min(w - 1, at % w + r); j0 = Math.Max(0, at / w - r); j1 = Math.Min(land.H - 1, at / w + r); }
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++) { int c = j * w + i; if (goal(c) && (c == s || !Zones || Reaches(s, c))) return BfsPath(s, goal, far); }
            return null;
        }
        const int RING = 4;                            // a building with the cells round it, from its first cell

        // The way to one cell. The game's land goes in steps, and most of the scenes' tries for a place ended after searching everything a resident
        // can reach for a cell it cannot; with Zones on (the game; off as on the page) the cells are first told apart by the piece of land they
        // are on (step U676). The answer is the same.
        public bool Zones;
        // most: a way of more steps is of no use to who asks and need not be found (with Zones; null then)
        public List<int> PathTo(int s, int goal, int most = int.MaxValue) =>
            Zones && s != goal && !Reaches(s, goal) ? null : BfsPath(s, x => x == goal, Zones && most < 1000 ? Steps(most) : double.MaxValue);
        int[] zone; double clock, zoneAt = -1e9; int zoneSites, zoneStairs, zoneBridges;
        readonly List<int> zoneQ = new List<int>();
        bool Enters(int c) => Walkable(c) && land.Bld[c] == 0 && !lands.Hidden(c);
        // whether a resident on cell s could walk to a cell, as the land was up to five seconds ago
        public bool Reaches(int s, int goal)
        {
            if (NoStair) return true;                  // the stable's cart: other ways
            Zoned();
            int z = zone[goal]; if (z == 0) return false;
            if (zone[s] != 0) return zone[s] == z;
            int i = s % land.W, j = s / land.W;        // it stands where nobody can walk to: any neighbour it can step to
            for (int q = 0; q < 4; q++) { int ni = i + DX[q], nj = j + DZ[q]; if (land.Inb(ni, nj)) { int n = land.Idx(ni, nj); if (zone[n] == z && CanStep(s, n)) return true; } }
            return false;
        }
        void Zoned()
        {
            int at = Sites != null ? Sites.Version : 0;
            if (zone == null || zone.Length != land.N || clock - zoneAt > 5 || at != zoneSites || land.StairVersion != zoneStairs || land.BridgeVersion != zoneBridges)
            { zoneAt = clock; zoneSites = at; zoneStairs = land.StairVersion; zoneBridges = land.BridgeVersion; Divide(); homeZone = -1; }
        }
        public bool CutOff(int s, int goal) => Zones && s != goal && (!Reaches(s, goal) && zone[goal] != 0 || TooFar(s, goal));   // it cannot get there though others can, or not in forty steps

        // Forty steps are the most a scene asks of a resident, and the nearest one is often across the water, a long way round by the bridge. The
        // distances from the cell in the middle of the view tell so at once: from a to b it is at least as far as from the middle to a less that to b.
        public Func<int> Eye;                          // the cell the view is on, −1 outside the map (null: none)
        const double AROUND = 320, FORTY = 40 * 5 + 4;
        double[] eyeD; int eyeAt = -1; double eyeT = -1e9;
        bool TooFar(int s, int goal)
        {
            if (Eye == null || zone[s] == 0) return false;
            int e = Eye(); if (eyeD == null || eyeD.Length != land.N || clock - eyeT > 6 || e != eyeAt && clock - eyeT > 2)
            {
                eyeT = clock; eyeAt = e; if (eyeD == null || eyeD.Length != land.N) eyeD = new double[land.N];
                int from = -1; double least = 1e9; if (e >= 0) for (int dj = -7; dj <= 7; dj++) for (int di = -7; di <= 7; di++)
                { int i = e % land.W + di, j = e / land.W + dj; if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); double d = di * di + dj * dj; if (d < least && zone[c] != 0) { least = d; from = c; } }
                if (from < 0) for (int c = 0; c < eyeD.Length; c++) eyeD[c] = 1e9; else { BfsPath(from, x => false, AROUND); Array.Copy(distA, eyeD, eyeD.Length); }
            }
            double g = eyeD[goal]; return g < AROUND && Math.Min(eyeD[s], AROUND) > g + FORTY;
        }
        void Divide()                                  // a step that can be made can be made back, so the pieces are what one flood reaches
        {
            int n = land.N, k = 0; if (zone == null || zone.Length != n) zone = new int[n]; else Array.Clear(zone, 0, n);
            for (int c0 = 0; c0 < n; c0++)
            {
                if (zone[c0] != 0 || !Enters(c0)) continue;
                zone[c0] = ++k; zoneQ.Clear(); zoneQ.Add(c0);
                for (int h = 0; h < zoneQ.Count; h++)
                {
                    int c = zoneQ[h], i = c % land.W, j = c / land.W;
                    for (int q = 0; q < 4; q++)
                    {
                        int ni = i + DX[q], nj = j + DZ[q]; if (!land.Inb(ni, nj)) continue;
                        int nc = land.Idx(ni, nj); if (zone[nc] == 0 && CanStep(c, nc)) { zone[nc] = k; zoneQ.Add(nc); }
                    }
                }
            }
        }

        static int Cheb(int c, int w, int bi, int bj) => Math.Max(Math.Abs(c % w - bi), Math.Abs(c / w - bj));

        // takeTarget(f,p,kind,stand): reserve the goal cell and stop next to it
        // takeTarget(f, p, kind, stand): stand on the target (a quarry's rock side) or stop next to it
        void TakeTarget(Person f, List<int> p, string kind, bool stand = false)
        {
            int c = CellOf(f), t = p.Count > 0 ? p[p.Count - 1] : c;
            Reserved.Add(t);
            if (p.Count > 0 && !stand) p.RemoveAt(p.Count - 1);
            f.JobKind = kind; f.JobC = t;
            Go(f, p, "work");
        }

        // Step U701. In the campaign a site is built by the clock, for hours, once somebody has begun it. On the page's rule two builders would stand at
        // it all that time: with three or four sites the whole village hammered, the next site was not begun and a worker lent to a site did not come
        // back. So they come for a while, go about their own affairs, and somebody comes again later; a site that is not begun goes first.
        public bool Shifts;                            // off: as on the page
        public Func<Person, bool> Aloft;               // stands on the scaffold and comes down first (step U915, Core/Builders); null: nobody does
        const double START = 6, SHIFT = 45, QUIET = 90, LAST = 60;
        static bool Going(Building b) => b.BuildSince > 0;
        bool ShiftOver(Person f, Building b, double dt)
        {
            f.Shift += dt; if (!Going(b) || f.Role == null && Sites.LeftSeconds(b) < LAST) return false;     // the last minute is built to the end
            if (f.Shift <= START || Aloft != null && Aloft(f)) return false; if (f.Role != null || f.Shift > SHIFT) return true;
            foreach (var x in Sites.List) if (!x.Done && !x.Ruin && !x.LocalCrew && x.Nb == 0 && !Going(x) && Sites.Ring(x.T, x.I, x.J, c => land.Bld[c] == 0 && Reaches(CellOf(f), c))) return true;
            return false;
        }

        // assignWork(f) for residents without a workplace: bring home what they carry, else clear a mark
        public bool AssignWork(Person f)
        {
            int c = CellOf(f); f.Seek = false;
            if (f.CarryR != null)
            {
                var p = BfsPath(c, NearStorage);
                if (p != null) Go(f, p, "deposit"); else { Deposit(f); f.Wait = .3; }
                return true;
            }
            if (f.Role != null && !f.Load && FreeFolk() == 0 && Sites != null)   // nobody is free: a worker steps away to start a waiting site
                foreach (var b in Sites.List)
                {
                    if (b.Done || b.LocalCrew || b.Nb >= 1 || Shifts && Going(b)) continue;
                    var p = Search(c, x => Sites.InRing(x, b), land.Idx(b.I, b.J), RING);
                    if (p != null) { b.Nb++; f.JobKind = "build"; f.JobB = b; f.JobC = -1; f.Shift = 0; Go(f, p, "work"); return true; }
                }
            if (Called.Count > 0 && !f.Load && (f.Role == null || FreeFolk() == 0))      // step U885: first of all the trees that stand where the player wants to build
            {
                var tree = Search(c, x => Mark[x] == 1 && Called.Contains(x) && !Reserved.Contains(x), -1, 0); if (tree != null) { TakeTarget(f, tree, "clear"); return true; }
            }
            if (f.Role != null)
            {
                var b = f.Role;
                if (!b.Done) { f.Role = null; return false; }
                if (FullOf(b.T) && !f.Load) { if (!Seeks(b.T) || clock < f.SeekAt) return false; f.Seek = true; }
                int far = b.T == "lumber" || b.T == "gather" ? 10 : 7, w = land.W;
                List<int> p = null; string kind = ""; bool stand = false;
                if (b.T == "lumber") { kind = f.Seek ? "seek" : "chop"; p = Search(c, x => land.Obj[x] == Flora.T_TREE && GrowS[x] >= .6 && !Reserved.Contains(x) && Cheb(x, w, b.I, b.J) <= far, land.Idx(b.I, b.J), far); }
                else if (b.T == "gather") { kind = "pick"; p = Search(c, x => (land.Obj[x] == Flora.T_BUSH || land.Obj[x] == Flora.T_FRUIT) && !Reserved.Contains(x) && Cheb(x, w, b.I, b.J) <= far, land.Idx(b.I, b.J), far); }
                else if (b.T == "fisher") { kind = "fish"; stand = true; p = Search(c, x => IsShore(x) && !Reserved.Contains(x) && Cheb(x, w, b.I, b.J) <= far, land.Idx(b.I, b.J), far); }   // step U35
                else if (b.T == "farm" && Sites != null) { kind = "farm"; stand = true; p = Search(c, x => Sites.InRing(x, b) && !Reserved.Contains(x), land.Idx(b.I, b.J), RING); }   // step U36
                else if (b.T == "quarry") { kind = "mine"; stand = true; p = Search(c, x => IsRockSide(x) && !Reserved.Contains(x) && Cheb(x, w, b.I, b.J) <= far, land.Idx(b.I, b.J), far); }   // step U34
                else if (PROC.TryGetValue(b.T, out var pr))
                {
                    if (f.Load)   // with the raw stuff: work it by the workshop
                    {
                        var q = Search(c, x => Sites.InRing(x, b), land.Idx(b.I, b.J), RING);
                        if (q != null) { f.JobKind = pr.Job; f.JobPr = b.T; f.JobC = -1; Go(f, q, "work"); return true; }
                    }
                    else if (!(pr.Full != null && pr.Full(this)) && Stock.Get(pr.In) >= pr.Keep)   // fetch it from the store
                    {
                        var q = BfsPath(c, NearStorage);
                        if (q != null) { f.JobKind = "take"; f.JobC = -1; Go(f, q, "take"); return true; }
                    }
                }
                else if (b.T == "weaver" && Sites != null)   // step U41: by the weaver's, with flax from a working farm
                {
                    if (Stock.Cloth < GoodsCap() && Works("farm")) { kind = "weave"; stand = true; p = Search(c, x => Sites.InRing(x, b) && !Reserved.Contains(x), land.Idx(b.I, b.J), RING); }
                }
                else if (b.T == "explorer")   // step U31: to the edge of the clouds over the east
                {
                    if (!lands.FoundC)
                    {
                        var q = BfsPath(c, EdgeOfC);
                        if (q != null) { f.JobKind = "explore"; f.JobC = -1; Go(f, q, "work"); return true; }
                    }
                }
                if (p != null) { TakeTarget(f, p, kind, stand); return true; }
                if (Cheb(c, w, b.I, b.J) > 3 && Sites != null)   // nothing to do: wait by the workplace
                {
                    var p2 = Search(c, x => Sites.InRing(x, b), land.Idx(b.I, b.J), RING);
                    if (p2 != null && p2.Count > 0) { Go(f, p2, "idle"); f.Wait = 1.5; return true; }
                }
                return false;
            }
            if (Shifts && Sites != null)   // first of all the site nobody has begun
                foreach (var b in Sites.List)
                {
                    if (b.Done || b.LocalCrew || b.Nb >= 1 || Going(b)) continue;
                    var p = Search(c, x => Sites.InRing(x, b), land.Idx(b.I, b.J), RING);
                    if (p != null) { b.Nb++; f.JobKind = "build"; f.JobB = b; f.JobC = -1; f.Shift = 0; Go(f, p, "work"); return true; }
                }
            if (Sites != null)   // building sites first, at most two builders each
                foreach (var b in Sites.List)
                {
                    if (b.Done || b.LocalCrew || b.Nb >= 2 || Shifts && Going(b) && clock < b.Quiet) continue;
                    var p = Search(c, x => Sites.InRing(x, b), land.Idx(b.I, b.J), RING);
                    if (p != null) { b.Nb++; f.JobKind = "build"; f.JobB = b; f.JobC = -1; f.Shift = 0; Go(f, p, "work"); return true; }
                }
            var m = Search(c, x => Mark[x] == 1 && !Reserved.Contains(x), -1, 0);
            if (m != null) { TakeTarget(f, m, "clear"); return true; }
            return false;
        }

        // removeObj(c)
        int RemoveObj(int c)
        {
            int k = land.Obj[c];
            land.Obj[c] = 0; Mark[c] = 0; if (k < 10) land.Wilder(); else land.ObjVersion++;
            DyingList.Add(new Dying { C = c, Type = k, T = 0 });
            return k;
        }

        // finishGather(f) for clearing
        void FinishGather(Person f)
        {
            if (f.JobKind == "explore")   // j.kind 'explore': the explorers have found the way
            {
                f.JobKind = null; f.JobC = -1; f.State = "idle"; f.Wait = 0;
                DiscoverC(f);
                return;
            }
            if (f.JobPr != null)   // j.pr: the raw stuff is worked, the worker brings what the workshop makes
            {
                var pr = PROC[f.JobPr];
                f.JobPr = null; f.JobKind = null; f.JobC = -1; f.State = "idle"; f.Wait = 0;
                f.Load = false; f.CarryR = pr.Out; f.CarryN = pr.M;
                return;
            }
            int c = f.JobC, k = c >= 0 ? land.Obj[c] : 0;
            if (c >= 0) Reserved.Remove(c);
            string kind = f.JobKind;
            f.JobKind = null; f.JobC = -1; f.State = "idle"; f.Wait = 0;
            if (c < 0) return;
            if (kind == "clear")
            {
                if (Mark[c] == 0 || k == 0) return;
                RemoveObj(c);
                if (k == Flora.T_TREE) { f.CarryR = "wood"; f.CarryN = GAIN_TREE; }
                else if (k == Flora.T_BOULDER) { f.CarryR = "stone"; f.CarryN = GAIN_ROCK; }
                else { f.CarryR = "food"; f.CarryN = k == Flora.T_BUSH ? GAIN_BUSH : 1; }
                if (k == Flora.T_TREE) Fnd(f, 3, 1 / 18.0, 30, "Жители нашли при расчистке");
                else if (k == Flora.T_BOULDER) Fnd(f, 4, 1 / 7.0, 12, "Жители нашли под валуном");
            }
            else if (kind == "chop")
            {
                if (k != Flora.T_TREE) return;
                RemoveObj(c); RegrowT[c] = (float)(26 + R() * 14);   // lumberjacks replant what they cut
                f.CarryR = "wood"; f.CarryN = GAIN_TREE;
                Fnd(f, 3, 1 / 18.0, 30, "Лесорубы нашли в лесу");
            }
            else if (kind == "seek") Fnd(f, 3, 1 / 18.0, 30, "Лесорубы нашли в лесу");   // step U884
            else if (kind == "fish") { if (!f.Seek) { f.CarryR = "food"; f.CarryN = 2 + (Works("pier") ? 1 : 0); } Fnd(f, 2, 1 / 12.0, 20, "Рыбаки нашли в сетях"); }   // step U35
            else if (kind == "farm") { var fb = f.Role; f.CarryR = "food"; f.CarryN = 3 + (fb != null && WellNear(fb) ? 1 : 0) + (fb != null && fb.Lvl >= 2 ? 1 : 0); }   // step U36
            else if (kind == "mine") { if (!f.Seek) { f.CarryR = "stone"; f.CarryN = 2; } Fnd(f, 4, 1 / 14.0, 24, "Каменотёсы нашли в породе"); }   // step U34
            else if (kind == "weave") { f.CarryR = "cloth"; f.CarryN = 1; }   // step U41
            else if (k == Flora.T_FRUIT) { land.Obj[c] = Flora.T_ORCHARD; BushT[c] = (float)(34 + R() * 10); land.Wilder(); f.CarryR = "food"; f.CarryN = 3; }
            else
            {
                if (k != Flora.T_BUSH) return;
                land.Obj[c] = Flora.T_BUSH_EMPTY; BushT[c] = (float)(26 + R() * 8); land.Wilder();
                f.CarryR = "food"; f.CarryN = GAIN_BUSH;
            }
        }

        // wellNear(b): a well (obj 13) by the farm gives one more food a harvest (step U36)
        public bool WellNear(Building b)
        {
            for (int j = b.J - 4; j <= b.J + 5; j++)
                for (int i = b.I - 4; i <= b.I + 5; i++)
                    if (land.Inb(i, j) && land.Obj[land.Idx(i, j)] == 13) return true;
            return false;
        }

        // isShore(c): land next to water, where the fishers stand (step U35)
        public bool IsShore(int c)
        {
            if (land.Heights[c] < 2 || Sites == null) return false;
            int i = c % land.W, j = c / land.W;
            for (int q = 0; q < 4; q++)
            {
                int ni = i + DX[q], nj = j + DZ[q];
                if (land.Inb(ni, nj) && Sites.WaterAt(land.Idx(ni, nj))) return true;
            }
            return false;
        }

        // isRockSide(c): land on a rock or next to one, where the quarry's stonecutters work (step U34)
        public bool IsRockSide(int c)
        {
            if (land.Heights[c] < 2) return false;
            if (land.Rock[c] != 0) return true;
            int i = c % land.W, j = c / land.W;
            for (int q = 0; q < 4; q++)
            {
                int ni = i + DX[q], nj = j + DZ[q];
                if (land.Inb(ni, nj) && land.Rock[land.Idx(ni, nj)] == 1) return true;
            }
            return false;
        }

        // ---------- the house of explorers (step U31) ----------

        public const string FoundCText = "Исследователи нашли дорогу: облака расходятся над скалистым нагорьем. Награда: 12 камня и 4 доски";

        // edgeOfC(x): a land cell of the east (regionC) next to x, without a building, at most one level away
        public bool EdgeOfC(int x)
        {
            int i = x % land.W, j = x / land.W; double l = land.Lvl(x);
            for (int q = 0; q < 4; q++)
            {
                int ni = i + DX[q], nj = j + DZ[q];
                if (!land.Inb(ni, nj)) continue;
                int nc = land.Idx(ni, nj);
                if (lands.RegionC[nc] == 1 && land.Heights[nc] >= 2 && land.BridgeAt[nc] == 0 && land.Bld[nc] == 0 && Math.Abs(land.Heights[nc] - l) <= 1.01) return true;
            }
            return false;
        }

        // discoverC(f): the clouds over the east part, 12 stone and 4 planks; the explorers are free again
        void DiscoverC(Person f)
        {
            if (lands.FoundC) return;
            lands.FoundC = true; Stock.Stone += 12; Stock.Planks += 4;
            foreach (var x in People)
                if (x.Role != null && x.Role.T == "explorer") { if (x != f && x.JobKind != null) Abort(x); x.Role = null; }
            Toast?.Invoke(FoundCText, false);
        }

        // finishGather's fnd: a piece of a collection may turn up; it goes home with the load (step U29)
        void Fnd(Person f, int s, double ch, int pity, string who)
        {
            if (Journal == null) return;
            int q = Journal.RollFind(s, ch, pity); if (f.Seek) { f.SeekAt = clock + SEEK; if (q >= 0) Journal.GainFind(s, q, who); return; }      // empty-handed: told on the spot
            if (q >= 0) { f.FindS = s; f.FindI = q; f.FindWho = who; }
        }

        // deposit(f)
        void Deposit(Person f)
        {
            if (f.CarryR == null) return;
            if (f.BayParcel) { f.BayParcel = false; if (Bay != null) Bay.Deliveries++; ChronOnce("bay-first-delivery"); }
            // the restored places give one more (step U26): the mill for food, the old quarry for stone, the forest lodge
            // for wood; the lighthouse for the fishers' food, the apiary for the gatherers' (and the windmill for the farms')
            string r = f.CarryR, rt = f.Role != null ? f.Role.T : null;
            int n = f.CarryN + (r == "food" && Works("mill") ? 1 : 0) + (r == "stone" && Works("oldq") ? 1 : 0) + (r == "wood" && Works("lodge") ? 1 : 0)
                    + (r == "food" && rt == "farm" && Works("windmill") ? 1 : 0) + (r == "food" && rt == "fisher" && Works("light") ? 1 : 0)
                    + (r == "food" && rt == "gather" && Works("apiary") ? 1 : 0);
            if (Sites != null) n = Sites.Boosted(r, n);   // step U501: double output for an hour
            Stock.Add(r, n);
            Gained?.Invoke(f, r, n);
            if (ResName.ContainsKey(r) && Stock.Get(r) >= StoreCap() && fullSaid.Add(r))   // furniture and cloth have no chip
                Toast?.Invoke("Склад полон: " + ResName[f.CarryR] + ". Добытчики отдыхают. Постройте или улучшите склад", false);
            f.CarryR = null; f.CarryN = 0;
            if (f.FindS >= 0) { int s = f.FindS; f.FindS = -1; bool fresh = Journal != null && (Journal.Finds[s] >> f.FindI & 1) == 0; Journal?.GainFind(s, f.FindI, f.FindWho); if (fresh) Brought?.Invoke(f, s, f.FindI); }
        }

        public void Rescue(Person f)
        {
            Abort(f);
            HallSpot((int)Math.Floor(R() * 12), out f.X, out f.Z);
            f.Stuck = 0;
        }

        // wander(f): one step to a random neighbouring cell that can be walked to, then a pause
        public void Wander(Person f)
        {
            if (FestT > 3 && f.Role == null && f.CarryR == null && SeekFest(f)) return;   // the festival first
            if (Indoors != null && Indoors(f)) { f.Wait = 1; return; }
            if (f.Role == null && f.CarryR == null && SeekGaz(f)) return;                  // in the rain, to the gazebo (step U80)
            if (f.Role == null && f.CarryR == null && SceneWander != null && SceneWander(f)) return;   // to a scene that takes those who have nothing to do (step U605)
            if (SkiWish != null && f.Role == null && f.CarryR == null && SkiWish() && SeekSki(f)) return;   // to the snow (step U910)
            if ((RestN() > 0 || MusB() != null) && f.Role == null && f.CarryR == null && R() < .3 && SeekRest(f)) return;   // now and then a rest (step U48), or the museum (U88)
            if (f.Role == null && f.CarryR == null && Strolls != null && Strolls(f)) return;   // home, to the neighbours (step U677)
            int c = CellOf(f), i = c % land.W, j = c / land.W;
            var opts = new List<int>(4);
            for (int d = 0; d < 4; d++)
            {
                int ni = i + DX[d], nj = j + DZ[d];
                if (land.Inb(ni, nj) && CanStep(c, land.Idx(ni, nj))) opts.Add(land.Idx(ni, nj));
            }
            if (opts.Count == 0) { if (++f.Stuck > 3) Rescue(f); f.Wait = 1; return; }
            if (InFlowers(f) && opts.TrueForAll(x => Full(x) > 2)) { var away = BfsPath(c, x => Full(x) == 0, Steps(8)); if (away != null && away.Count > 0 && away.Count <= 8) { f.Stuck = 0; f.Wait = .5 + R() * 2.6; Go(f, away); return; } }      // step U917: bed beside bed: out of all of them
            if (Many && opts.Count > 1) Roomy(opts); if (opts.Count > 1) Dry(opts); if (Ways != null && Ways.Quiet && opts.Exists(x => !Ways.Hushed(x))) opts.RemoveAll(Ways.Hushed);
            f.Stuck = 0; f.Wait = .5 + R() * 2.6;
            Go(f, new List<int> { opts[(int)Math.Floor(R() * opts.Count)] });
        }

        // step U1176: where one stands in a cell: a little beside its middle, each on their own side, but at the shore not in the water there
        public void Foothold(Person f, int c, out double x, out double z) { x = c % land.W + .5 + f.OX; z = c / land.W + .5 + f.OZ; if (land.Drowned(x, z)) { x -= f.OX; z -= f.OZ; } }

        // and of the cells beside those where one does not stand in the sea (on the page nobody asks)
        void Dry(List<int> opts) { int wet = 0; foreach (int x in opts) if (land.Drowned(x)) wet++; if (wet == 0 || wet == opts.Count) return; for (int k = opts.Count - 1; k >= 0; k--) if (land.Drowned(opts[k])) opts.RemoveAt(k); }

        // step U861: of the cells beside, those where there is room: no bed of flowers or table, and nobody else. On the page any of them will do, and with a hundred residents they stood in crowds
        void Roomy(List<int> opts)
        {
            int least = int.MaxValue; foreach (int c in opts) least = Math.Min(least, Full(c)); opts.RemoveAll(c => Full(c) > least);
        }
        int Full(int c) => (land.Obj[c] >= 10 || land.Burns(c) || land.Thorny(c) || land.Scree != null && land.Obj[c] == Flora.T_BOULDER ? 3 : land.Obj[c] != 0 ? 1 : 0) + (land.Drowned(c) ? 2 : 0) + (Festive != null && Festive(c) ? 4 : 0) + Standing(c);
        public bool InFlowers(Person f) { int c = CellOf(f); return land.Planted(c) || land.Kerbs != null && land.Obj[c] >= 10 || Festive != null && Festive(c); }      // step U917: on a bed of flowers of the campaign, or where the bonfire is; step U924: or in the middle of a table, a kennel, sunflowers
        // how many are on the cell, or on their way to it
        public int Standing(int c) { int n = 0; foreach (var f in People) if ((f.Path != null && f.Path.Count > 0 ? f.Path[f.Path.Count - 1] : CellOf(f)) == c) n++; return n; }

        // ---------- resting (step U48) ----------

        public static bool RestKind(int k) => k == T_BENCH || k == T_WELL || k == T_FOUNTAIN || k == T_SWING || k == T_HAMMOCK || k == T_ROCKER || k == T_FIREPIT
                                             || k == T_PICNIC || k == T_CHOP || k == T_TELESCOPE || k == T_CHECKERS || k == T_SAMOVAR || k == T_RACK
                                             || k == T_POTTER || k == T_SPIN || k == T_ANVIL || k == T_GRIND || k == T_BENCHWORK
                                             || k == T_LOOM || k == T_BASKET || k == T_SWEEP || k == T_ARCHERY
                                             || k == T_EASEL || k == T_GREENHOUSE || k == T_GAZEBO || k == T_STAGE || k == T_GORODKI || k == T_PUPPETS || k == T_OVEN || k == T_BANYA || k == T_STORY || k == T_WATERWHEEL || k == T_JETTY || k == T_BARREL || k == T_ICECART || k == JamPot.T_JAM || k == AppleTrees.T_APPLE || k == CabbageTub.T_CABBAGE || k == SkiRack.T_SKIS;

        // refreshObjects' restN and its lists of cells: the decorations residents rest at; the rocking chairs, fire pits,
        // chopping blocks and telescopes (the one being moved is left out)
        void Scan()
        {
            if (restV == land.ObjVersion) return;
            restV = land.ObjVersion; restN = 0;
            foreach (int k in CELL_KINDS) { if (!cells.ContainsKey(k)) cells[k] = new List<int>(); cells[k].Clear(); }
            int lifted = Lifted != null ? Lifted() : -1;
            for (int c = 0; c < land.N; c++)
            {
                if (c == lifted) continue;
                int k = land.Obj[c];
                if (RestKind(k)) restN++;
                if (cells.TryGetValue(k, out var list)) list.Add(c);
            }
        }

        public int RestN() { Scan(); return restN; }

        // musB(): the finished museum, where idle residents come to look at the finds (step U88)
        public Building MusB() => Sites?.List.Find(b => b.T == "museum" && b.Done && !b.Ruin);
        public List<int> CellsOf(int k) { Scan(); return cells.TryGetValue(k, out var list) ? list : new List<int>(); }
        public List<int> RockCells() => CellsOf(T_ROCKER);
        public List<int> FireCells() => CellsOf(T_FIREPIT);

        // picOk(): the picnic table is not for the rain (k > .3; nor for winter, which comes with the seasons)
        public bool PicOk() => !Wet(.3);

        // the rain: weather.cur === 'rain' && weather.k > over (and not winter, which comes with the seasons)
        public bool Wet(double over) => Rain != null && Rain(over);

        // seekGaz(f): in the rain (k > .3), six times in ten, to the nearest gazebo with a place left of the four, 18 steps
        // at most; the place is held at once
        public bool SeekGaz(Person f)
        {
            if (CellsOf(T_GAZEBO).Count == 0 || !Wet(.3) || R() >= .6) return false;
            int c0 = CellOf(f);
            var p = Search(c0, x => land.Obj[x] == T_GAZEBO && !lands.Hidden(x) && (Resting.TryGetValue(x, out int n) ? n : 0) < 4, -1, 0);
            if (p == null || p.Count > 18) return false;
            int g = p.Count > 0 ? p[p.Count - 1] : c0;
            Resting.TryGetValue(g, out int m); Resting[g] = m + 1;
            f.RestC = g; Go(f, p, "rest");
            return true;
        }

        // banLocal(c, lx, lz): a place on a decoration's cell, given across and along it as the decoration is turned
        public void BanLocal(int c, double lx, double lz, out double x, out double z)
        {
            int i = c % land.W, j = c / land.W;
            double r = DecRot(c);
            x = i + .5 + lx * Math.Cos(r) + lz * Math.Sin(r); z = j + .5 - lx * Math.Sin(r) + lz * Math.Cos(r);
        }
        // decRot(c) for the places residents use, as Decor.Rot: the shore ones face the water, the easel stands at .45, the
        // rest a quarter turn by the cell's hash
        public double DecRot(int c) => land.Obj[c] == T_EASEL ? .45 + (land.Turned[c] > 0 ? (land.Turned[c] - 1) * Math.PI / 2 : 0) : Decor.Shore(land.Obj[c]) && ShoreRot != null ? ShoreRot(c)
                                     : land.DecorTurn(c) * Math.PI / 2;
        double EveNow() => Eve != null ? Eve() : 0;

        // hamOk(), gorOk(), arcOk(): not in the evening nor in the rain (k > .3); pupOk(): not late in the evening nor in
        // the rain (k > .4). Winter comes with the seasons.
        public bool HamOk() => EveNow() < .75 && !Wet(.3);
        public bool GorOk() => EveNow() < .75 && !Wet(.3);
        public bool ArcOk() => EveNow() < .75 && !Wet(.3);
        public bool PupOk() => EveNow() < .8 && !Wet(.4);
        // creamOk(): the ice-cream cart opens in summer (v540's only season), not late in the day nor in the rain (step U104)
        public bool CreamOk() => EveNow() < .6 && !Wet(.3);

        // fireRest(f): in the evening, to a fire pit within 12 cells each way with a place left of the four
        public bool FireRest(Person f)
        {
            int c0 = CellOf(f), i0 = c0 % land.W, j0 = c0 / land.W;
            var p = Search(c0, x => land.Obj[x] == T_FIREPIT && !lands.Hidden(x) && (Resting.TryGetValue(x, out int n) ? n : 0) < 4
                                     && Math.Abs(x % land.W - i0) <= 12 && Math.Abs(x / land.W - j0) <= 12, c0, 12);
            if (p == null) return false;
            int g = p.Count > 0 ? p[p.Count - 1] : c0;
            Resting.TryGetValue(g, out int m); Resting[g] = m + 1;
            f.RestC = g; Go(f, p, "rest");
            return true;
        }

        // The snow lies on one island, farther away than anybody looks for a rest: to a ski rack there, however long the way (step U910)
        public bool SeekSki(Person f)
        {
            int c0 = CellOf(f); if (SkiFine == null) return false; bool Goal(int x) => land.Obj[x] == SkiRack.T_SKIS && !lands.Hidden(x) && SkiFine(x) && (Resting.TryGetValue(x, out int n) ? n : 0) < SkiRoom(x);
            if (!CellsOf(SkiRack.T_SKIS).Exists(x => Reaches(c0, x) && Goal(x))) return false; var p = Search(c0, Goal, -1, 0, Steps(SkiRack.FAR)); if (p == null || p.Count == 0 || p.Count > SkiRack.FAR) return false;
            int g = p[p.Count - 1]; Resting.TryGetValue(g, out int m); Resting[g] = m + 1; f.RestC = g; Go(f, p, "rest"); return true;
        }

        // seekRest(f): by the cheapest route to the nearest one within 10 cells each way that has room (one on a bench
        // or a swing, two at a well or a fountain); it is held for the resident at once
        public bool SeekRest(Person f)
        {
            if (EveNow() > .35 && FireCells().Count > 0 && R() < .75 && FireRest(f)) return true;   // the evening's fire first
            int c0 = CellOf(f), i0 = c0 % land.W, j0 = c0 / land.W;
            var mb = MusB();
            bool mOk = mb != null && People.FindAll(o => o.RestC >= 0 && Sites.InRing(o.RestC, mb)).Count < 3;   // three at most round the museum
            var p = Search(c0, x =>
            {
                int k = land.Obj[x], i = x % land.W;
                if (Math.Abs(i - i0) > 10 || Math.Abs(x / land.W - j0) > 10) return false;
                Resting.TryGetValue(x, out int n);
                if (k == 0) return mOk && land.BridgeAt[x] == 0 && Sites.InRing(x, mb) && n == 0;   // a free cell round the museum (step U88)
                if (!RestKind(k)) return false;
                if (k == T_HAMMOCK) return HamOk() && n == 0;
                if (k == T_ROCKER) return n == 0;
                if (k == T_FIREPIT) return n < 4;
                if (k == T_PICNIC) return PicOk() && n < 4;
                if (k == T_CHOP) return n == 0 && !Wet(.4);
                if (k == T_TELESCOPE) return EveNow() > .4 && n == 0 && !Wet(.3);
                if (k == T_CHECKERS) return n < 2;
                if (k == T_SAMOVAR) return n < 2 && !Wet(.4);   // tea is not for the rain (step U80), nor the rack, the spinning wheel, the anvil...
                if (k == T_RACK) return n == 0 && (RackNeed == null || RackNeed(x)) && !Wet(.4);
                if (k == T_SPIN || k == T_ANVIL) return n == 0 && !Wet(.4);
                if (k == T_POTTER || k == T_GRIND) return n == 0;
                if (k == T_BENCHWORK) return n == 0 && EveNow() < .8 && !Wet(.4);
                if (k == T_LOOM) return n == 0 && EveNow() < .85 && !Wet(.4);
                if (k == T_BASKET) return n == 0;
                if (k == T_SWEEP) return n == 0 && EveNow() < .85;      // nor the well sweep
                if (k == T_ARCHERY) return n == 0 && ArcOk();
                if (k == T_EASEL) return n == 0 && EveNow() < .8 && !Wet(.4);
                if (k == T_GREENHOUSE) return n == 0;
                if (k == T_GAZEBO) return n < 4;
                if (k == T_STAGE) return n < 3;
                if (k == T_GORODKI) return n == 0 && GorOk();
                if (k == T_PUPPETS) return PupOk() && n < 3;
                if (k == T_ICECART) return CreamOk() && n < 3;
                if (k == T_OVEN) return n == 0 && !Wet(.5);
                if (k == JamPot.T_JAM) return n == 0 && JamFine != null && JamFine();
                if (k == CabbageTub.T_CABBAGE) return n == 0 && CabFine != null && CabFine();
                if (k == SkiRack.T_SKIS) return SkiFine != null && SkiFine(x) && n < SkiRoom(x);
                if (k == AppleTrees.T_APPLE) return n == 0 && AppleRipe != null && AppleRipe(x);
                if (k == T_BARREL) return n == 0 && BarrelLv != null && BarrelLv(x) > .35 && EveNow() < .8 && !Wet(.2);   // and not in winter (the seasons)
                if (k == T_BANYA) return n < 2;
                if (k == T_STORY) return n == 0;
                if (k == T_WATERWHEEL) return n == 0 && LowShore != null && LowShore(x);
                if (k == T_JETTY) return n == 0 && LowShore != null && LowShore(x);   // swimming from it comes with the summer
                return n < (k == T_BENCH || k == T_SWING ? 1 : 2);
            }, c0, 10);
            if (p == null) return false;
            int g = p.Count > 0 ? p[p.Count - 1] : c0;
            Resting.TryGetValue(g, out int m); Resting[g] = m + 1;
            f.RestC = g; Go(f, p, "rest");
            return true;
        }

        // sit(f): on the swing in the middle, across it (6..14 s); on the bench at one end, by the resident's phase,
        // facing the way the bench is turned (8..17 s); by the well or the fountain on one side, the second one on the
        // other, facing it (5..11 s). In the hammock it lies across, a little to one side (14..26 s, not when the evening
        // has come by then); in the rocking chair, one at a time, it rocks (12..24 s). When the decoration has gone,
        // the resident stands up at once.
        public void Sit(Person f)
        {
            SitDown(f); if (!f.Rest || f.RestC < 0 || !Handwork.On(land) || land.Obj[f.RestC] == 0 || f.Swim || f.Ski != null) return;
            f.Set = true; f.SetX = Wdx(f.RestC % land.W + .5, f.RestC / land.W + .5); f.SetZ = Wdz(f.RestC % land.W + .5, f.RestC / land.W + .5);      // step U1035
        }
        void SitDown(Person f)
        {
            int c = f.RestC, k = land.Obj[c], i = c % land.W, j = c / land.W;
            double a = DecRot(c);
            if (k == T_HAMMOCK)
            {
                if (!HamOk()) { EndRest(f); f.Wait = .3; return; }
                f.Ham = true; f.X = i + .5 + Math.Cos(a) * .2; f.Z = j + .5 - Math.Sin(a) * .2; f.Rot = a + Math.PI / 2; f.RotX = -Math.PI / 2 + .12;
                f.SitY = .36; f.Wait = 14 + R() * 12; f.Rest = true;
                ChronOnce("ham1");
                return;
            }
            if (k == T_ROCKER)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                f.Rock = true; f.Rot = a; f.X = i + .5; f.Z = j + .5; f.SitY = .23; f.Wait = 12 + R() * 12; f.Rest = true;
                ChronOnce("rock1");
                return;
            }
            if (k == T_PICNIC)   // the first free place of four, two on each bench, facing across the table (10..19 s)
            {
                int q = 0;
                while (People.Exists(o => o != f && o.Rest && o.RestC == c && o.Seat == q)) q++;
                if (q > 3 || !PicOk()) { EndRest(f); f.Wait = .3; return; }
                int others = People.FindAll(o => o != f && o.Rest && o.RestC == c).Count;
                f.Seat = q;
                double lx = q % 2 == 1 ? .17 : -.17, lz = q < 2 ? .34 : -.34, cs = Math.Cos(a), sn = Math.Sin(a);
                f.X = i + .5 + lx * cs + lz * sn; f.Z = j + .5 - lx * sn + lz * cs; f.Rot = Math.Atan2(-lz * sn, -lz * cs);
                f.SitY = .13; f.Wait = 10 + R() * 9; f.Rest = true;
                if (others >= 1) ChronOnce("pic1");
                return;
            }
            if (k == T_CHOP)   // one at a time, standing before the block (10..18 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                f.Chop = true; f.X = i + .5 - Math.Sin(a) * .31; f.Z = j + .5 - Math.Cos(a) * .31; f.Rot = a; f.SitY = 0;
                f.Wait = 10 + R() * 8; f.Rest = true; f.Ct = R();
                return;
            }
            if (k == T_TELESCOPE)   // one at a time, behind it, looking up (14..22 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, -.3, out f.X, out f.Z); f.Rot = a; f.SitY = 0; f.Tele = true; f.Wait = 14 + R() * 8; f.Rest = true;
                return;
            }
            if (k == T_EASEL)   // one at a time, before the canvas, a little to the side (14..22 s); a new painting if the last is done
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, -.12, .32, out f.X, out f.Z); f.Rot = a + Math.Atan2(.12, -.27); f.SitY = 0; f.Paint = Hangs == null || !Hangs(c); f.Wait = 14 + R() * 8; f.Rest = true;
                PaintSat?.Invoke(c);
                return;
            }
            if (k == T_GREENHOUSE)   // one at a time, in the aisle facing along it, either way (10..16 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, 0, out f.X, out f.Z); f.GhR = a + (R() < .5 ? Math.PI / 2 : -Math.PI / 2); f.Rot = f.GhR; f.SitY = .08; f.Gh = true; f.Wait = 10 + R() * 6; f.Rest = true;
                return;
            }
            if (k == T_GAZEBO)   // the first free place of four, two on each bench facing in (10..19 s; the rain comes with the weather)
            {
                int q = 0;
                while (People.Exists(o => o != f && o.Rest && o.RestC == c && o.Seat == q)) q++;
                if (q > 3) { EndRest(f); f.Wait = .3; return; }
                bool talk = People.Exists(o => o != f && o.Rest && o.RestC == c);
                double lx = q < 2 ? -.27 : .27, lz = q % 2 == 1 ? .13 : -.15;
                BanLocal(c, lx, lz, out f.X, out f.Z); f.Seat = q; f.Rot = a + (lx < 0 ? Math.PI / 2 : -Math.PI / 2); f.SitY = .17;
                f.Gz = true; f.GzT = 0; f.Wait = 10 + R() * 9; f.Rest = true;
                if (talk) ChronOnce("gaz1");
                return;
            }
            if (k == T_STAGE)   // a player on the stool first (22..32 s), then up to two dancers before the stage (9..16 s)
            {
                int others = People.FindAll(o => o != f && o.Rest && o.RestC == c).Count;
                if (others >= 3) { EndRest(f); f.Wait = .3; return; }
                if (!People.Exists(o => o != f && o.Rest && o.RestC == c && o.Bal))
                {
                    BanLocal(c, 0, -.27, out f.X, out f.Z); f.Rot = a; f.SitY = .215; f.Bal = true; f.Wait = 22 + R() * 10; f.Rest = true;
                    return;
                }
                int q = 0;
                while (People.Exists(o => o != f && o.Rest && o.RestC == c && o.BDn && o.Seat == q)) q++;
                if (q > 1) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, q == 1 ? .2 : -.2, .27, out f.X, out f.Z); f.Seat = q; f.BBase = a + Math.PI; f.Rot = f.BBase; f.SitY = 0;
                f.BDn = true; f.Wait = 9 + R() * 7; f.Rest = true;
                return;
            }
            if (k == T_GORODKI)   // one at a time, at the line facing the town (15..21 s); an untidy town is tidied first
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c) || !GorOk()) { EndRest(f); f.Wait = .3; return; }
                bool dirty = GorDirty != null && GorDirty(c);
                f.Gor = true; f.GStop = false; f.GT = dirty ? 2.5 : 0; f.Gc = -1;
                BanLocal(c, 0, .42, out f.X, out f.Z); f.Rot = a + Math.PI; f.SitY = 0; f.Wait = 15 + R() * 6; f.Rest = true;
                return;
            }
            if (k == T_PUPPETS)   // the first hides in the booth and plays (28..38 s), up to two watch before it (12..18 s)
            {
                var watch = People.FindAll(o => o != f && o.Rest && o.RestC == c);
                var M = watch.Find(o => o.Pup == 1);
                if (watch.Count >= 3 || !PupOk() || M == null && watch.Count > 0) { EndRest(f); f.Wait = .3; return; }
                if (M == null) { BanLocal(c, 0, -.15, out f.X, out f.Z); f.Rot = a; f.Pup = 1; f.Wait = 28 + R() * 10; }
                else
                {
                    int sl = watch.Exists(o => o.Pup == 2 && o.Pus == 0) ? 1 : 0;
                    BanLocal(c, sl == 1 ? .2 : -.2, .44, out f.X, out f.Z); f.Rot = a + Math.PI + (sl == 1 ? .25 : -.25);
                    f.Pup = 2; f.Pus = sl; f.Wait = 12 + R() * 6; M.Wait = Math.Max(M.Wait, 8);
                }
                f.SitY = 0; f.Rest = true;
                return;
            }
            if (k == T_ICECART)   // the first sells behind the cart (30..44 s), up to two buy before it (11..15 s), each on a side (step U104)
            {
                var buy = People.FindAll(o => o != f && o.Rest && o.RestC == c);
                var V = buy.Find(o => o.Icv == 1);
                if (buy.Count >= 3 || !CreamOk() || V == null && buy.Count > 0) { EndRest(f); f.Wait = .3; return; }
                if (V == null) { BanLocal(c, 0, -.36, out f.X, out f.Z); f.Rot = a; f.Icv = 1; f.Wait = 30 + R() * 14; }
                else
                {
                    int sl = buy.Exists(o => o.Icv == 2 && o.Ics == 0) ? 1 : 0;
                    BanLocal(c, sl == 1 ? .2 : -.2, .44, out f.X, out f.Z); f.Rot = a + Math.PI;
                    f.Icv = 2; f.Ics = sl; f.IcT = 0; f.ConeC = (int)(R() * 3); f.Wait = 11 + R() * 4; V.Wait = Math.Max(V.Wait, 8);
                }
                f.SitY = 0; f.Rest = true;
                return;
            }
            if (k == T_BANYA)   // two at a time, inside (13..20 s), a puff of steam at the door
            {
                int n = People.FindAll(o => o != f && o.Rest && o.RestC == c).Count;
                if (n >= 2) { EndRest(f); f.Wait = .3; return; }
                f.Ban = true; f.X = i + .5 + (n > 0 ? .12 : -.1); f.Z = j + .5 - (n > 0 ? .08 : 0); f.SitY = 0; f.Rot = a;
                f.Wait = 13 + R() * 7; f.Rest = true; BanSteam?.Invoke(c, 3);
                return;
            }
            if (k == T_STORY)   // one at a time, on the bench with the book (24..32 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, -.29, out f.X, out f.Z); f.Rot = a; f.SitY = .175; f.Story = true; f.StT = 0; f.Wait = 24 + R() * 8; f.Rest = true;
                return;
            }
            if (k == T_JETTY)   // at the end of the jetty with a rod, over the water (16..30 s)
            {
                if (LowShore == null || !LowShore(c)) { EndRest(f); f.Wait = .3; return; }
                if (SwimSit != null && SwimSit(f, c, a)) return;
                f.X = i + .5 + Math.Sin(a) * .66; f.Z = j + .5 + Math.Cos(a) * .66; f.Rot = a; f.Fishing = true; f.FishT = 4 + R() * 7;
                f.SitY = land.CurY[c] - .035 - land.StandY(f.X, f.Z); f.Wait = 16 + R() * 14; f.Rest = true;
                if (Handwork.On(land)) { f.X = i + .5 + Math.Sin(a) * Jetty.SEAT; f.Z = j + .5 + Math.Cos(a) * Jetty.SEAT; f.SitY = land.CurY[c] + Jetty.HIGH - land.StandY(f.X, f.Z); f.Edge = true; }
                return;
            }
            if (k == T_WATERWHEEL)   // one at a time, beside the wheel looking at it (8..14 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, .38, .3, out f.X, out f.Z); f.Rot = a + Math.Atan2(-.38, .32); f.SitY = 0; f.WwW = true; f.Wait = 8 + R() * 6; f.Rest = true;
                return;
            }
            if (k == JamPot.T_JAM)   // one at a time, behind the copper (16..24 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, -.36, out f.X, out f.Z); f.Rot = a; f.SitY = 0; f.Jam = true; f.JarDone = false; f.Wait = 16 + R() * 8; f.Rest = true;
                return;
            }
            if (k == CabbageTub.T_CABBAGE)   // one at a time, before the trough (14..19 s)
            {
                if (CabFine == null || !CabFine() || People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, -.1, -.12, out f.X, out f.Z); f.Rot = a; f.SitY = 0; f.Cab = true; f.CabDone = false; f.CabA = 0; f.Wait = 14 + R() * 5; f.Rest = true;
                return;
            }
            if (k == SkiRack.T_SKIS)   // two at most, each on a line of its own (20..28 s)
            {
                var run = SkiRun == null || SkiFine == null || !SkiFine(c) || People.FindAll(o => o != f && o.Rest && o.RestC == c).Count > 1 ? null : SkiRun(c); if (run == null) { EndRest(f); f.Wait = .3; return; }
                f.Ski = run; f.X = run.Ax; f.Z = run.Az; f.Rot = run.A; f.SitY = 0; f.Wait = 20 + R() * 8; f.Rest = true;
                return;
            }
            if (k == AppleTrees.T_APPLE)   // one at a time, up a ladder facing the tree (12..18 s)
            {
                if (AppleRipe == null || !AppleRipe(c) || People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, .45, out f.X, out f.Z); f.Rot = a + Math.PI; f.SitY = .25; f.App = true; f.AppDone = false; f.Pk = 0; f.Wait = 12 + R() * 6; f.Rest = true;
                return;
            }
            if (k == T_OVEN)   // one at a time, before the oven's mouth (12..18 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, -.04, .46, out f.X, out f.Z); f.Rot = a + Math.PI; f.SitY = 0; f.Oven = true; f.Baked = false; f.Wait = 12 + R() * 6; f.Rest = true;
                return;
            }
            if (k == T_ARCHERY)   // one at a time, at the line facing the target (18..26 s; a round keeps the archer longer)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c) || EveNow() >= .75) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, .44, out f.X, out f.Z); f.Rot = a + Math.PI; f.SitY = 0;
                f.Arch = true; f.AStop = false; f.AT = 0; f.Ac = -1; f.Ak = -1; f.AP = 0; f.Wait = 18 + R() * 8; f.Rest = true;
                return;
            }
            if (k == T_SWEEP)   // one at a time, beside the post, facing along the pole (15..20 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, Handwork.On(land) ? .25 : .27, .235, out f.X, out f.Z); f.Rot = a - Math.PI / 2; f.SitY = 0; f.Shd = true; f.ShT = 0; f.ShC = -1; f.Wait = 15 + R() * 5; f.Rest = true;
                return;
            }
            if (k == T_LOOM || k == T_BASKET)   // one at a time, on the loom's stool or the basket maker's bench, facing it (18..26 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                if (k == T_LOOM) { BanLocal(c, 0, Handwork.On(land) ? .27 : .37, out f.X, out f.Z); f.SitY = .14; f.Loom = true; f.LStop = false; f.LT = 0; f.Lc = -1; }
                else { BanLocal(c, 0, .3, out f.X, out f.Z); f.SitY = .1; f.Bask = true; f.BStop = false; f.BT = 0; f.Bc = -1; }
                f.Rot = a + Math.PI; f.Wait = 18 + R() * 8; f.Rest = true;
                return;
            }
            if (k == T_BENCHWORK)   // one at a time, before the bench (13..19 s); the plane moves it along the board; not in the rain
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c) || Wet(.4)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, Handwork.On(land) ? -.22 : -.34, out f.X, out f.Z); f.Rot = a; f.SitY = 0; f.Wb = true; f.WbT = 0; f.WbS = false; f.Wait = 13 + R() * 6; f.Rest = true;
                return;
            }
            if (k == T_ANVIL || k == T_GRIND)   // one at a time: before the anvil (14..22 s, a new horseshoe; not in the rain), or on the grindstone's seat (12..18 s)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c) || k == T_ANVIL && Wet(.4)) { EndRest(f); f.Wait = .3; return; }
                if (k == T_ANVIL)
                {
                    BanLocal(c, 0, -.3, out f.X, out f.Z); f.Rot = a; f.SitY = 0; f.Smith = true; f.HamP = 0; f.ShoeDone = false; f.Wait = 14 + R() * 8; f.Rest = true;
                    AnvSat?.Invoke(c);
                }
                else
                {
                    BanLocal(c, 0, Handwork.On(land) ? Toolyard.SEAT_Z : -.29, out f.X, out f.Z); f.Rot = a; f.SitY = .17; f.Grind = true; f.GrDone = false; f.GrSp = 0; f.Wait = 12 + R() * 6; f.Rest = true;
                }
                return;
            }
            if (k == T_POTTER || k == T_SPIN)   // one at a time: on the stool before the pottery wheel (14..22 s), or at the spinning wheel (18..28 s, a new skein)
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c)) { EndRest(f); f.Wait = .3; return; }
                if (k == T_POTTER)
                {
                    BanLocal(c, 0, Handwork.On(land) ? -.17 : -.24, out f.X, out f.Z); f.Rot = a; f.SitY = .11; f.Potter = true; f.Wait = 14 + R() * 8; f.Rest = true;
                    PotSat?.Invoke(c);
                }
                else
                {
                    BanLocal(c, 0, -.3, out f.X, out f.Z); f.Rot = a; f.SitY = .1; f.Spin = true; f.YarnDone = false; f.Wait = 18 + R() * 10; f.Rest = true;
                    SpinSat?.Invoke(c);
                }
                return;
            }
            if (k == T_BARREL)   // one at a time, behind the barrel facing it (11..15 s); only with water in it, not in the rain
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c) || BarrelLv == null || BarrelLv(c) < .2 || Wet(.3)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, .32, out f.X, out f.Z); f.Rot = a + Math.PI; f.SitY = 0; f.Water = true; f.WtE = 0; f.WDone = false; f.Wait = 11 + R() * 4; f.Rest = true;
                return;
            }
            if (k == T_RACK)   // one at a time, before the poles (12..17 s); the first fish after 1.2 s; not in the rain
            {
                if (People.Exists(o => o != f && o.Rest && o.RestC == c) || Wet(.4)) { EndRest(f); f.Wait = .3; return; }
                BanLocal(c, 0, Handwork.On(land) ? -.2 : -.3, out f.X, out f.Z); f.Rot = a; f.SitY = 0; f.Rack = true; f.Rk = 1.2; f.RkN = 0; f.Wait = 12 + R() * 5; f.Rest = true;
                RackSat?.Invoke(c);
                return;
            }
            if (k == T_CHECKERS || k == T_SAMOVAR)   // two, across the table from each other; the first one waits for the second
            {
                var o = People.FindAll(x => x != f && x.Rest && x.RestC == c);
                if (o.Count >= 2) { EndRest(f); f.Wait = .3; return; }
                bool chk = k == T_CHECKERS;
                int sd = o.Count > 0 && (chk ? o[0].Chs : o[0].Teas) == 0 ? 1 : 0;
                double off = chk ? .3 : .32;
                BanLocal(c, sd == 1 ? off : -off, 0, out f.X, out f.Z);
                f.Rot = a + (sd == 1 ? -Math.PI / 2 : Math.PI / 2); f.Rest = true;
                if (chk)   // 26..38 s, and the other one stays for the game (22..32 s at least)
                {
                    f.SitY = .1; f.Chk = true; f.Chs = sd; f.Wait = 26 + R() * 12;
                    if (o.Count > 0) o[0].Wait = Math.Max(o[0].Wait, 22 + R() * 10);
                }
                else   // 24..36 s, and the other one stays for the tea (20..30 s at least)
                {
                    f.SitY = .12; f.Tea = true; f.Teas = sd; f.Wait = 24 + R() * 12;
                    if (o.Count > 0) { o[0].Wait = Math.Max(o[0].Wait, 20 + R() * 10); TeaMet?.Invoke(c); }
                }
                return;
            }
            if (k == T_FIREPIT)   // the first free place of four round it, facing the fire (18..32 s in the evening, else 10..18 s)
            {
                int q = 0;
                while (People.Exists(o => o != f && o.Rest && o.RestC == c && o.Seat == q)) q++;
                if (q > 3) { EndRest(f); f.Wait = .3; return; }
                f.Seat = q;
                double fa = q * Math.PI / 2 + Math.PI / 4 + a;
                f.X = i + .5 + Math.Sin(fa) * .46; f.Z = j + .5 + Math.Cos(fa) * .46; f.Rot = fa + Math.PI; f.SitY = .09;
                f.Fpit = true; f.Wait = EveNow() > .3 ? 18 + R() * 14 : 10 + R() * 8; f.Rest = true;
                return;
            }
            if (Swung(k)) { SitSwing(f, c, a); return; }      // step U1024
            if (k == T_SWING) { f.X = i + .5; f.Z = j + .5; f.Rot = a + Math.PI / 2; f.SitY = .12; f.Wait = 6 + R() * 8; f.Rest = true; return; }
            if (k != T_BENCH && k != T_WELL && k != T_FOUNTAIN)
            {
                // by the museum, looking at its middle (6..14 s; step U88)
                var mb = k == 0 ? MusB() : null;
                if (mb != null && Sites.InRing(c, mb)) { f.X = i + .5; f.Z = j + .5; f.Rot = Math.Atan2(mb.I + 1 - f.X, mb.J + 1 - f.Z); f.SitY = 0; f.Wait = 6 + R() * 8; f.Rest = true; return; }
                EndRest(f); f.Wait = .3; return;
            }
            if (k == T_BENCH)
            {
                double u = f.Ph > 3 ? .13 : -.13;
                f.X = i + .5 + Math.Cos(a) * u + Math.Sin(a) * .03; f.Z = j + .5 - Math.Sin(a) * u + Math.Cos(a) * .03;
                f.Rot = a; f.SitY = .1; f.Wait = 8 + R() * 9;
            }
            else
            {
                int sd = (Resting.TryGetValue(c, out int n) ? n : 1) > 1 ? -1 : 1;
                f.X = i + .5 + sd * .4; f.Z = j + .5 + sd * .12;
                f.Rot = Math.Atan2(i + .5 - f.X, j + .5 - f.Z); f.SitY = 0; f.Wait = 5 + R() * 6;
            }
            f.Rest = true;
        }

        // endRest(f): the place is free again
        // f.wet: over the water at the end of the jetty, or in it, on purpose (step U1034: they were brought back to the hall at once)
        static bool InWater(Person f) => f.Swim || f.Fishing;
        public void EndRest(Person f)
        {
            if (f.Set) { TerraMath.Unwarp(f.X + f.SetX, f.Z + f.SetZ, out f.X, out f.Z); f.Set = false; }
            if (InWater(f) && f.RestC >= 0) { f.X = f.RestC % land.W + .5; f.Z = f.RestC / land.W + .5; }   // f.wet: back on the jetty
            f.Swim = false; f.SwP = 0; f.Jam = false; f.App = false; f.Cab = false; f.Ski = null;
            if (f.RestC >= 0)
            {
                int n = (Resting.TryGetValue(f.RestC, out int m) ? m : 1) - 1;
                if (n > 0) Resting[f.RestC] = n; else Resting.Remove(f.RestC);
            }
            f.RestC = -1; f.Rest = false; f.SitY = 0; f.Ham = false; f.Rock = false; f.Swing = false; f.RotX = 0;
            f.Fpit = false; f.Acc = false; f.Seat = -1; f.RotZ = 0; f.Chop = false; f.Tele = false;
            f.Chk = false; f.Chs = -1; f.Tea = false; f.Teas = -1; f.Rack = false; f.Potter = false; f.Spin = false;
            f.Smith = false; f.Grind = false; f.GrDone = false; f.Wb = false; f.Loom = false; f.Bask = false; f.Shd = false; f.Arch = false; f.Paint = false; f.Gh = false;
            f.Gz = false; f.Bal = false; f.BDn = false; f.Dance = false; f.Gor = false; f.Pup = 0; f.Oven = false; f.Ban = false; f.Story = false; f.WwW = false; f.Fishing = false; f.Edge = false;
            f.Water = false; f.Pour = false; f.Icv = 0; f.Cone = false;
        }

        // fireFolk(f): the others at the fire sway to the accordion
        public void FireFolk(Person f, double t)
        {
            f.RotZ = !f.Acc && People.Exists(o => o.Acc && o.RestC == f.RestC) ? Math.Sin(t * 2.6 + f.Ph) * .07 : 0;
        }

        // updateRockers: a rocking chair with someone in it rocks (.13 each way at 1.7 a second, by its own phase), an
        // empty one settles slowly
        public void UpdateRockers(double dt, double t)
        {
            foreach (int c in RockCells())
            {
                int i = c % land.W, j = c / land.W;
                bool on = People.Exists(f => f.Rest && f.Rock && f.RestC == c);
                double tg = on ? .13 * Math.Sin(t * 1.7 + Hash(i + 7, j + 3) * 6) : 0;
                double a = RockA.TryGetValue(c, out double v) ? v : 0;
                RockA[c] = a + (tg - a) * Math.Min(1, dt * (on ? 6 : 1.5));
            }
        }

        // rockFolk(f): the resident rocks with the chair, leaning back and rising a little
        public void RockFolk(Person f)
        {
            int c = f.RestC, i = c % land.W, j = c / land.W;
            double r = land.DecorTurn(c) * Math.PI / 2, a = RockA.TryGetValue(c, out double v) ? v : 0, zz = .25 * Math.Sin(a) - .03 * Math.Cos(a);
            f.X = i + .5 + Math.Sin(r) * zz; f.Z = j + .5 + Math.Cos(r) * zz; f.RotX = a; f.SitY = .23 + .35 * (1 - Math.Cos(a));
        }

        // unseat(c): whoever sits at a decoration being moved or removed gets up
        // step U1234: somebody sits down at this decoration at once: whoever is there already, or the nearest one with nothing to do; null: nobody has time
        public Person Invite(int c)
        {
            Person best = People.Find(f => f.Rest && f.RestC == c); if (best != null) return best; double least = 45; int by = -1; foreach (int d in new[] { 1, -1, land.W, -land.W }) if (by < 0 && c + d >= 0 && c + d < land.N && Walkable(c + d)) by = c + d; foreach (var f in People) if (SceneFree(f) && !f.Away) { double d = Math.Sqrt((f.X - c % land.W) * (f.X - c % land.W) + (f.Z - c / land.W) * (f.Z - c / land.W)); if (d < least && !(by >= 0 && CutOff(CellOf(f), by))) { least = d; best = f; } }
            if (best == null) return null; best.Path = null; best.State = "idle"; best.Next = "idle"; best.RestC = c; Resting.TryGetValue(c, out int m); Resting[c] = m + 1; Sit(best); return best.Rest ? best : null;
        }
        public void Unseat(int c) { foreach (var f in People) if (f.RestC == c && f.Rest) f.Wait = 0; }

        // updateFolk(dt,t), the parts a new game uses
        public void Update(double dt, double t)
        {
            clock += dt;
            for (int k = DyingList.Count - 1; k >= 0; k--) { DyingList[k].T += dt * 5; if (DyingList[k].T >= 1) { DyingList.RemoveAt(k); land.GrowVersion++; } }
            if (FestT > 0) FestT -= dt;
            if (HwT > 0) { HwT -= dt; if (HwT <= 0) { HwB = null; HwArr = false; } }   // updateHouse89
            Arrivals(dt);
            Grow(dt);
            Spread(dt);
            Bay?.Update(dt); UpdateSwings(dt);
            foreach (var f in People)
            {
                int c = CellOf(f);
                if (!Walkable(c) && land.Bld[c] == 0 && !InWater(f) && !(SceneHolds != null && SceneHolds(f))) { Rescue(f); c = CellOf(f); }   // one whom a scene has in the water stays (step U586)
                if (f.State == "idle") { if ((f.Wait -= dt) <= 0) { f.Cheer = false; f.Hw = false; if (f.RestC >= 0) EndRest(f); if (!AssignWork(f) && !GoHome(f)) Wander(f); } }
                else if (f.State == "walk")
                {
                    int tc = f.Path[f.Pi];
                    Foothold(f, tc, out double tx, out double tz);
                    double dx = tx - f.X, dz = tz - f.Z, d = Math.Sqrt(dx * dx + dz * dz);
                    if (c != tc && !f.SegOK) { if (!CanGo(f, c, tc, tx, tz)) { Abort(f); continue; } f.SegOK = true; }
                    double sp = (f.CarryR != null || f.Load ? 2.0 : 2.6) * (land.Path[c] != 0 ? 1.5 : 1) * dt; if (f.Climb && c != tc && !CanStep(c, tc)) sp *= SLOWLY;
                    if (d <= sp) { f.X = tx; f.Z = tz; f.SegOK = false; if (++f.Pi >= f.Path.Count) Arrive(f); }
                    else
                    {
                        f.X += dx / d * sp; f.Z += dz / d * sp; f.Rot = Math.Atan2(dx, dz);
                        if (Ways != null) { int now = CellOf(f); if (now != c && now != tc && !f.Climb && !CanStep(c, now)) Abort(f); }   // built upon or dug since it set out
                    }
                }
                else if (f.State == "work")
                {
                    if (f.JobKind == "build")
                    {
                        var b = f.JobB;
                        if (b == null || b.Done) { f.JobKind = null; f.JobB = null; f.State = "idle"; f.Wait = .2; }
                        else if (Shifts && ShiftOver(f, b, dt)) { b.Nb = Math.Max(0, b.Nb - 1); b.Quiet = clock + QUIET * (.7 + .6 * f.Ph % 1); f.JobKind = null; f.JobB = null; f.State = "idle"; f.Wait = .2; }
                        else if (Sites.AddWork(b, dt)) { f.JobKind = null; f.JobB = null; f.State = "idle"; f.Wait = .2; Sites.Finish(b); }
                    }
                    else if ((f.Wt -= dt) <= 0) FinishGather(f);
                }
                if (f.Rest && f.Rock) RockFolk(f); else if (f.Rest && f.Swing) SwingFolk(f); else if (f.Rest && f.Fpit) FireFolk(f, t);
                else if (f.Rest && f.Chk) f.RotX = ChkLean != null ? ChkLean(f, t) : .06;
                else if (f.Rest && f.Tele) f.RotX = .3;
                else if (f.Rest && f.Tea) f.RotX = Handwork.On(land) ? Handwork.Leaning(t, f.Ph) : Tables.TeaLean(t, f.Ph);
                else if (f.Rest && f.Rack) RackFolk?.Invoke(f, dt);
                else if (f.Rest && f.Potter) PotFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Spin) SpinFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Smith) SmithFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Grind) GrindFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Wb) WbFolk?.Invoke(f, dt);
                else if (f.Rest && f.Icv > 0) IcFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Loom) LoomFolk?.Invoke(f, dt);
                else if (f.Rest && f.Bask) BaskFolk?.Invoke(f, dt);
                else if (f.Rest && f.Shd) ShdFolk?.Invoke(f, dt);
                else if (f.Rest && f.Water) WaterFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Arch) ArcFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Paint) PaintFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Gh) GhFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Gz) GazFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Bal) BalFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.BDn) DanceFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Gor) GorFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Pup > 0) PupFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Oven) OvenFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Story) StoryFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Jam) JamFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.App) AppleFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Cab) CabFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.Ski != null) SkiFolk?.Invoke(f, dt, t);
                else if (f.Rest && f.WwW) f.RotZ = Math.Sin(t * .8 + f.Ph) * .03;
                if (f.Rest && f.Fishing) FishFolk?.Invoke(f, dt, t); else if (f.Rest && f.Swim) SwimFolk?.Invoke(f, dt, t);   // the prototype's second chain (skating comes with the seasons)
                double hop = f.State == "walk" ? Math.Abs(Math.Sin(t * 11 + f.Ph)) * .035 : f.State == "work" ? Math.Abs(Math.Sin(t * 9 + f.Ph)) * .06
                           : (f.Cheer && FestT > 0 || f.Hw && HwT > 0) && !(land.ArtRevision >= 455 && SceneHolds != null && SceneHolds(f)) || f.Wd ? Math.Abs(Math.Sin(t * 6.5 + f.Ph)) * .16
                           : f.Dance && f.Rest ? Math.Abs(Math.Sin(t * 6 + f.Ph)) * .12 : 0;
                f.Y = (f.Swing ? land.StandY(f.RestC % land.W + .5, f.RestC / land.W + .5) : land.StandY(f.X, f.Z)) + hop + f.SitY;
            }
            UpdateRockers(dt, t);   // after the residents, as the prototype's frame does
            if (Many) Elbows(dt);
        }

        // step U883: those who stand about in one cell give each other room, a small step to the side, and stay in the cell. A place of their own inside it (OX, OZ) is a matter of chance, so two could stand
        // in each other. In a very large settlement not everybody is looked at in every frame
        public const double ELBOW = .30, SIDE = .22; int elbowTurn;
        bool Stands(Person f) => f.State == "idle" && !f.Rest && !f.Ham && !(SceneHolds != null && SceneHolds(f));
        void Elbows(double dt)
        {
            int n = People.Count, slices = (n + 79) / 80; if (slices == 0) return; elbowTurn = (elbowTurn + 1) % slices; double most = SIDE * dt * slices;
            for (int k = elbowTurn; k < n; k += slices)
            {
                var f = People[k]; if (f.State != "idle") continue; double px = 0, pz = 0;
                for (int q = 0; q < n; q++)
                {
                    if (q == k) continue; var o = People[q]; double dx = f.X - o.X, dz = f.Z - o.Z; if (dx >= ELBOW || dx <= -ELBOW || dz >= ELBOW || dz <= -ELBOW || o.State != "idle") continue;
                    double d = Math.Sqrt(dx * dx + dz * dz); if (d >= ELBOW || Math.Abs(f.Y - o.Y) > .5) continue; if (d < .01) { double w = 2.4 * k; dx = Math.Cos(w); dz = Math.Sin(w); d = 1; px += dx * ELBOW; pz += dz * ELBOW; } else { px += dx / d * (ELBOW - d); pz += dz / d * (ELBOW - d); }
                }
                double l = Math.Sqrt(px * px + pz * pz); if (l < .004 || !Stands(f)) continue; double go = Math.Min(most, l * .5) / l; int c = CellOf(f), i = c % land.W, j = c / land.W;
                double nx = Math.Max(i + .06, Math.Min(i + .94, f.X + px * go)), nz = Math.Max(j + .06, Math.Min(j + .94, f.Z + pz * go)); if (land.Drowned(nx, nz) && !land.Drowned(f.X, f.Z)) continue;      // step U1176: nobody is pushed into the sea
                f.X = nx; f.Z = nz;
            }
        }

        // tickWorld: a new resident every GROW_EVERY seconds while there is room and food
        void Arrivals(double dt)
        {
            if ((growT += dt) <= GROW_EVERY) return;
            growT = 0;
            if (Sites == null) return;
            int price = Sites.FolkPrice();
            if (People.Count < Sites.PopCap() && Stock.Food >= price)
            {
                Stock.Food -= price;
                HallSpot(People.Count * 3 + 1, out double x, out double z);
                var f = Add(x, z);
                if (Ferried == null || !Ferried(f)) Toast?.Invoke("Пришёл новый житель", false);
                Arrived?.Invoke(f);
            }
        }

        // tickWorld: forests slowly spread from their own edges (a sapling next to a grown tree, every 12 s)
        void Spread(double dt)
        {
            if ((treeT += dt) <= 12) return;
            treeT = 0; Reseed();
            var trees = new List<int>();
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_TREE && GrowS[c] >= 1 && !lands.Hidden(c)) trees.Add(c);
            int limit = 130 + (lands.LandOpen(1) ? 80 : 0) + (lands.LandOpen(2) ? 15 : 0) + (lands.LandOpen(3) ? 105 : 0) + (lands.LandOpen(4) ? 165 : 0)
                        + (lands.LandOpen(5) ? 150 : 0) + (lands.LandOpen(6) ? 10 : 0) + (lands.LandOpen(7) ? 120 : 0) + (lands.LandOpen(8) ? 12 : 0);
            if (trees.Count == 0 || trees.Count >= limit) return;
            int s = trees[(int)Math.Floor(R() * trees.Count)], d = (int)Math.Floor(R() * 4);
            int i = s % land.W + DX[d], j = s / land.W + DZ[d];
            if (!land.Inb(i, j)) return;
            int nc = land.Idx(i, j);
            if (!Sprouts(nc, i, j)) return;
            land.Obj[nc] = Flora.T_TREE; GrowS[nc] = .12f; land.Wilder();
        }

        // step U867: where no tree of the wood comes up: on a path, at a bridge or a stair, on a monument or an old place of the archipelago
        public bool Kept(int c) => land.Path[c] != 0 || land.BridgeEnd[c] != 0 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || Antique(c);
        // step U1249: an old monument stands on that cell: it is no building and no decoration, so whoever looks for a lawn has to ask
        public bool Antique(int c) => IslandCampaign.WonderAt(c % land.W, c / land.W) >= 0 || Sites?.Campaign?.Places != null && Sites.Campaign.Places.At(c) >= 0;
        // those that had grown on a monument before are gone; returns how many
        public int ClearMonuments()
        {
            int n = 0; if (land.ArtRevision < 455) return 0; foreach (var w in IslandCampaign.Wonders) for (int j = w.Z - 1; j <= w.Z + 1; j++) for (int i = w.X - 1; i <= w.X + 1; i++) if (land.Inb(i, j) && land.Obj[land.Idx(i, j)] == Flora.T_TREE) { land.Obj[land.Idx(i, j)] = 0; n++; }
            if (n > 0) land.ObjVersion++; return n;
        }

        bool Works(string t) => Sites != null && Sites.WorksAs(t);

        // finishBuilding for the garden house: every orchard bears fruit in 2..10 s
        public void GardenBlooms()
        {
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_ORCHARD) BushT[c] = (float)(2 + R() * 8);
        }

        // the slow part of tickWorld (every half second): felled trees come back as saplings and grow up in 18 s,
        // picked bushes fill again, and once the garden house is restored the orchards bear fruit again (step U26)
        void Grow(double dt)
        {
            if ((slowT += dt) <= .5) return;
            float st = (float)slowT; bool ch = false, grown = false, gardenOn = Works("garden");
            for (int c = 0; c < land.N; c++)
            {
                if (RegrowT[c] > 0)
                {
                    if (land.Obj[c] != 0 || land.Bld[c] != 0 || land.Path[c] != 0 || land.Heights[c] < 2 || land.BridgeEnd[c] != 0 || land.StairCell[c] != 0 || (EarthBusy != null && EarthBusy(c)) || Soaked(c)) RegrowT[c] = 0;
                    else if ((RegrowT[c] -= st) <= 0) { RegrowT[c] = 0; land.Obj[c] = Flora.T_TREE; GrowS[c] = .12f; ch = true; }
                }
                if (land.Obj[c] == Flora.T_BUSH_EMPTY) { if ((BushT[c] -= st) <= 0) { land.Obj[c] = Flora.T_BUSH; ch = true; } }
                else if (gardenOn && land.Obj[c] == Flora.T_ORCHARD) { if ((BushT[c] -= st) <= 0) { land.Obj[c] = Flora.T_FRUIT; ch = true; } }
                else if (land.Obj[c] == Flora.T_TREE && GrowS[c] < 1) { GrowS[c] = Math.Min(1, GrowS[c] + st / 18); grown = true; }
            }
            slowT = 0;
            if (ch) land.Wilder(); if (grown) land.GrowVersion++;   // step U832: a sapling grows all the time somewhere; whatever stands on the land need not be laid out anew for it
        }

        // where the figure stands on the drawn ground (the ground mesh is warped like this)
        public static void Drawn(Person f, out double x, out double y, out double z)
        {
            double px = f.X + f.DX, pz = f.Z + f.DZ; x = px + (f.Set ? f.SetX : Wdx(px, pz)); y = f.Y + f.DY; z = pz + (f.Set ? f.SetZ : Wdz(px, pz));
        }
    }
}
