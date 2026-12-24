// Step U766: the birds of the farm and of the pond. On the page a hen is a ball with a smaller ball on it, a beak and a board for a tail: she has no eyes and no wings, the rooster and the turkey neither.
// This adds what is missing to the models as they are (their bodies stay, Core/Skins joins them): eyes with a ring, folded wings with rows of feathers that lie along the body, a collar of pointed
// neck feathers, tails of single feathers in place of the boards, wattles, toes, the coloured mirror on a duck's wing. The models look along +z; lengths as in them.
// Step U767: eyes for about forty beasts and birds that have none, folded wings for the small birds, a bat's wings with fingers.
// Step U772: the birds of the water's edge and of the warm lands; those that sit upright (Tilt); a body of balls where the page has boxes; caps, bibs and cheeks that lie on the head.
// Step U771: the birds of the wood, who sit on the crowns in plain sight since step U770: folded wings for them too, tails of feathers that open like a fan, the swallow's fork.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fowl
    {
        sealed class Bird
        {
            public double[] Head, Eye = { .012, .010, .010 }, Ring;          // the head: height, forward, its radius
            public double Look = .20, Big = 1;                               // how high on the head the eyes are, how large
            public double[] Body, Cover, Tip, Mirror; public double Front, Back, Low = 1;      // the body: height, forward, half its width, height and length; the wings' colours, where they begin and end
            public double[] Neck, Hackle;                                    // the collar: from height, forward, radius to height, forward, radius; its colour
            public double[] Feet, Leg;                                       // to the side, forward, how long the toes are; their colour
            public double[] Wattle;                                          // height, forward, size
            public int Tail; public double Cut = -9;                         // 1 a hen's, 2 a rooster's, 3 a drake's, 4 a blackcock's; boards behind this place are taken away for it
            // step U767: a head that is no ball (half its width, height, length), where on it the eyes look, a model that looks along +x, boards farther from the middle than this are taken away, a bat's wings in their place
            public double[] Half, Way; public bool X, Bat, Strip; public double Shed = 9;    // Strip: also what is no board is taken away behind Cut
            // step U771: a tail of seven feathers (height, forward, length, how far it opens, how wide each is, how much longer the outer ones are: less than 0 a wedge, more a fork), its colours; the feathers at the shoulder; plain small balls for eyes (smaller than this) give way
            public double[] Fan, FanCol, FanTip, Shoulder; public double Blind, Late = 2; public bool Plate, Plain;       // Late: how near the end the tail's second colour begins; Plate: a board across the back is taken away too; Plain: no white bars beside the mirror
            // step U772: parts whose middle is here (height, forward) are taken away; balls in their place (height, forward, halves, colour); patches on the head (direction, how wide in degrees, colour); how far the body stands up;
            // bars across the wing (how many, from where, colour); the wing in three colours one behind the other; a light place across the tail (where, colour); a crest of feathers
            public double[] Off, Bars, Rows, Band, Beak, Outer;   // Beak: where it begins (height, forward), how long and thick, colour; Outer: the colour of the tail's outermost feathers
            public double[][] Balls, Patch; public double Tilt; public bool Crest;
        }
        static Bird Look(double height, double forward, double radius, double[] ring = null, double big = 1, double[] way = null, bool x = false, double[] half = null) => new Bird { Head = C(height, forward, radius), Ring = ring, Big = big, Way = way, X = x, Half = half };
        static double[] C(params double[] c) => c;
        static readonly double[] RED = { .69, .05, .04 }, AMBER = { .85, .42, .04 }, YELLOW = { .90, .68, .05 }, WOOL = { .78, .58, .24 };
        static readonly Dictionary<string, Bird> THESE = new Dictionary<string, Bird>
        {
            ["hen"] = new Bird { Head = C(.185, .085, .042), Ring = AMBER, Body = C(.10, 0, .075, .0675, .0975), Cover = C(.93, .87, .74), Tip = C(.80, .70, .52), Front = .055, Back = -.115, Neck = C(.180, .080, .037, .122, .048, .066), Hackle = C(.95, .89, .76), Feet = C(.03, 0, .034), Leg = C(.87, .40, .06), Wattle = C(.158, .122, .013), Tail = 1, Cut = -.09 },
            ["rooster"] = new Bird { Head = C(.215, .095, .047), Ring = AMBER, Body = C(.125, 0, .085, .081, .1065), Neck = C(.208, .092, .042, .135, .052, .082), Hackle = C(.78, .30, .03), Feet = C(.032, 0, .038), Leg = C(.75, .40, .06), Wattle = C(.176, .134, .016), Tail = 2, Cut = -.10 },
            ["ptb_black"] = new Bird { Head = C(.215, .095, .047), Ring = AMBER, Body = C(.125, 0, .085, .081, .1065), Neck = C(.208, .092, .042, .135, .052, .082), Hackle = C(.74, .42, .07), Feet = C(.032, 0, .038), Leg = C(.75, .40, .06), Wattle = C(.176, .134, .016), Tail = 2, Cut = -.10 },
            ["turkey"] = new Bird { Head = C(.32, .12, .029), Ring = C(.62, .70, .80), Body = C(.15, 0, .1, .095, .125), Feet = C(.04, 0, .042), Leg = C(.58, .28, .26) },
            ["duck"] = new Bird { Head = C(.15, .11, .055), Body = C(.05, 0, .10, .062, .145), Cover = C(.74, .69, .60), Tip = C(.44, .38, .31), Mirror = C(.03, .10, .55), Front = .075, Back = -.155, Neck = C(.118, .094, .042, .104, .088, .050), Hackle = C(.95, .94, .90), Tail = 3, Cut = -.10 },
            ["duckling"] = new Bird { Head = C(.085, .05, .032), Big = 1.15, Body = C(.03, 0, .05, .0375, .065), Cover = C(.80, .52, .07), Tip = C(.62, .36, .05), Front = .022, Back = -.050 },
            ["swan"] = new Bird { Body = C(.055, -.015, .062, .055, .118), Cover = C(.93, .92, .88), Tip = C(.84, .82, .77), Front = .075, Back = -.165 },
            ["coot"] = new Bird { Body = C(.03, 0, .07, .0505, .1225), Cover = C(.045, .045, .05), Tip = C(.02, .02, .025), Front = .05, Back = -.135 },
            ["grebe"] = new Bird { Body = C(.03, 0, .064, .042, .13), Cover = C(.13, .10, .07), Tip = C(.07, .05, .035), Front = .055, Back = -.125 },
            ["tt_hen"] = new Bird { Head = C(.17, .095, .033), Body = C(.10, 0, .07, .0595, .0875), Cover = C(.24, .135, .055), Tip = C(.11, .055, .025), Front = .045, Back = -.105, Feet = C(.026, 0, .030), Leg = C(.16, .13, .10) },
            ["eid_duck"] = new Bird { Head = C(.10, .085, .042), Body = C(.035, 0, .07, .0505, .105), Cover = C(.24, .125, .06), Tip = C(.10, .05, .025), Front = .045, Back = -.125 },
            ["eid_drake"] = new Bird { Head = C(.105, .085, .043), Body = C(.04, 0, .072, .052, .108), Cover = C(.92, .90, .85), Tip = C(.03, .03, .03), Front = .045, Back = -.120 },
            // step U767: beasts and birds that have no eyes on the page
            ["hare"] = Look(.135, .085, .046, null, 1.1, C(.86, .26, .44), false, C(.046, .046, .053)), ["deer"] = Look(.56, .24, .052, null, 1.05, C(.90, .42, .10), false, C(.040, .044, .070)), ["squirrel"] = Look(.09, .065, .034, null, 1.35, C(.80, .28, .52)), ["fox"] = Look(.17, .14, .05, null, .95, C(.62, .34, .70), false, C(.050, .045, .0525)),
            ["sheep"] = Look(.22, .17, .046, WOOL, 1, C(.86, .36, .36), false, C(.042, .046, .060)), ["rs_sh_sheep"] = Look(.22, .17, .046, WOOL, 1, C(.86, .36, .36), false, C(.042, .046, .060)),
            ["swim_dog"] = Look(.18, .13, .0475, null, .95, C(.56, .36, .74)), ["stick_dog"] = Look(.18, .13, .0475, null, .95, C(.56, .36, .74)), ["rs_sbk_dog"] = Look(.18, .13, .0475, null, .95, C(.56, .36, .74)),
            ["heron"] = Look(.60, .14, .033, YELLOW), ["gull"] = Look(.028, .085, .034, YELLOW, .9), ["stork"] = Look(.33, .075, .028, C(.03, .03, .03)), ["stork_flying"] = Look(0, .20, .026, C(.03, .03, .03)), ["tern"] = Look(.012, .066, .022, null, 1.1), ["kite"] = new Bird { Head = C(.012, .10, .032), Ring = YELLOW, Cut = -.11, Fan = C(.002, -.074, .098, .30, .0125, .75), FanCol = C(.30, .125, .045), FanTip = C(.17, .075, .03) },
            ["hunt_sparrow"] = Look(.042, .022, .014, null, 1.1),
            ["dove"] = Look(.025, .05, .024, C(.80, .36, .10)), ["ppz_body"] = Look(.030, .036, .0195, null, 1.2), ["bgv_body"] = Look(0, 0, .024, null, .8, C(.62, .30, .76), false, C(.024, .021, .048)), ["ggl_duckling"] = Look(.045, .022, .016, null, 1.1),
            ["bittern_neck"] = Look(.14, 0, .029, YELLOW, .95, C(.80, .14, .58)), ["glh_head"] = Look(.09, .015, .029, C(.30, .24, .16), 1.1, C(.84, .06, .54), false, C(.029, .029, .037)), ["tt_male"] = new Bird { Head = C(.19, .11, .038), Way = C(.84, .10, .54), Body = C(.11, 0, .08, .068, .104), Cover = C(.055, .040, .032), Tip = C(.028, .020, .016), Mirror = C(.92, .92, .92), Front = .050, Back = -.115, Feet = C(.03, 0, .032), Leg = C(.12, .10, .09), Tail = 4, Cut = -.10, Strip = true, Shed = .06 }, ["rs_og_parrot"] = Look(.06, .012, .017, C(.92, .92, .88), 1.1),
            ["jcn_chick"] = Look(.145, .045, .024, null, 1.1, null, true), ["qla_body"] = Look(.006, .016, .008, null, 1.2, null, true), ["kms_body"] = Look(.074, .036, .016, C(.70, .10, .03), 1.1, null, true), ["shk_bird"] = Look(.016, .045, .019, null, 1, null, true, C(.017, .018, .020)),
            ["feeder_bird"] = new Bird { Head = C(.07, .035, .0235), Big = 1.1, Ring = C(.10, .09, .09), Body = C(.035, 0, .034, .0315, .0445), Cover = C(.40, .42, .46), Tip = C(.10, .10, .12), Front = .018, Back = -.048, Shed = .03 },
            ["goldfinch"] = new Bird { Head = C(.056, .035, .021), Big = 1.1, Body = C(.026, 0, .025, .024, .043), Cover = C(.05, .045, .04), Tip = C(.02, .02, .02), Mirror = C(.92, .60, .02), Front = .020, Back = -.050, Shed = .02 },
            ["nh_hen"] = new Bird { Head = C(.19, .09, .044), Ring = AMBER, Body = C(.10, 0, .08, .072, .104), Cover = C(.40, .15, .045), Tip = C(.15, .05, .02), Front = .055, Back = -.120, Neck = C(.186, .085, .039, .126, .050, .070), Hackle = C(.62, .27, .07), Feet = C(.03, 0, .034), Leg = C(.87, .40, .06), Wattle = C(.163, .128, .013), Tail = 1, Cut = -.09, Shed = .065 },
            // step U771: the birds of the wood
            ["swallow"] = new Bird { Head = C(.004, .06, .0165), Big = 1.2, Cut = -.07, Fan = C(.001, -.040, .062, .40, .0075, 1.35), FanCol = C(.02, .03, .08), FanTip = C(.015, .02, .05) },
            ["magpie"] = new Bird { Head = C(.03, .058, .030), Ring = C(.10, .08, .07), Body = C(0, 0, .036, .036, .061), Cover = C(.012, .035, .085), Tip = C(.010, .055, .075), Shoulder = C(.90, .90, .87), Front = .034, Back = -.074, Shed = .030, Cut = -.10, Fan = C(.010, -.048, .165, .13, .0125, -.55), FanCol = C(.012, .05, .07), FanTip = C(.02, .03, .10) },
            ["jy_body"] = new Bird { Head = C(.03, .058, .032), Ring = C(.62, .66, .72), Body = C(0, 0, .0385, .037, .0585), Cover = C(.40, .22, .14), Tip = C(.02, .02, .03), Mirror = C(.05, .22, .78), Front = .034, Back = -.070, Shed = .034, Cut = -.10, Fan = C(.010, -.060, .105, .22, .0125, -.12), FanCol = C(.015, .015, .02), FanTip = C(.012, .012, .016) },
            ["crow"] = new Bird { Head = C(.095, .07, .0235), Ring = C(.10, .09, .09), Body = C(.060, 0, .036, .034, .074), Cover = C(.026, .028, .042), Tip = C(.012, .012, .018), Front = .044, Back = -.092, Shed = .018, Cut = -.07, Fan = C(.066, -.050, .085, .30, .0145, -.20), FanCol = C(.018, .018, .028), FanTip = C(.010, .010, .015) },
            ["ff_body"] = new Bird { Head = C(.095, .07, .0235), Body = C(.060, 0, .036, .034, .074), Cover = C(.25, .10, .045), Tip = C(.07, .045, .035), Front = .040, Back = -.084, Shed = .018, Cut = -.07, Fan = C(.066, -.050, .085, .24, .0130, -.10), FanCol = C(.045, .035, .035), FanTip = C(.025, .02, .02) },
            ["cuckoo"] = new Bird { Head = C(.036, .07, .033), Ring = AMBER, Body = C(0, 0, .0375, .040, .0725), Cover = C(.17, .19, .22), Tip = C(.075, .085, .10), Front = .042, Back = -.105, Shed = .030, Blind = .02, Cut = -.10, Fan = C(.004, -.060, .150, .20, .0145, -.45), FanCol = C(.10, .115, .135), FanTip = C(.82, .80, .75), Late = 9 },
            ["oriole"] = new Bird { Head = C(.03, .052, .031), Eye = C(.16, .015, .012), Body = C(0, 0, .0355, .0355, .0545), Cover = C(.018, .016, .014), Tip = C(.012, .011, .010), Mirror = C(.89, .58, .01), Front = .032, Back = -.076, Shed = .030, Cut = -.09, Fan = C(.004, -.046, .100, .22, .0120, -.08), FanCol = C(.015, .014, .012), FanTip = C(.89, .58, .01), Late = 7, Plain = true },
            ["blackbird"] = new Bird { Body = C(.060, 0, .030, .030, .056), Cover = C(.024, .022, .022), Tip = C(.040, .032, .026), Front = .032, Back = -.076, Cut = -.07, Fan = C(.068, -.046, .085, .22, .0115, -.10), FanCol = C(.014, .013, .013), FanTip = C(.012, .011, .011) },
            ["sparrow"] = new Bird { Body = C(.045, 0, .022, .021, .0365), Cover = C(.26, .13, .05), Tip = C(.11, .06, .03), Shoulder = C(.36, .17, .06), Front = .021, Back = -.050, Cut = -.045, Fan = C(.049, -.030, .050, .22, .0075, .10), FanCol = C(.13, .08, .045), FanTip = C(.09, .055, .035), Plate = true },
            ["nightingale"] = new Bird { Body = C(0, 0, .0335, .0355, .0545), Cover = C(.29, .14, .06), Tip = C(.17, .085, .04), Front = .032, Back = -.070, Cut = -.08, Fan = C(.014, -.046, .072, .26, .0110, -.06), FanCol = C(.38, .14, .05), FanTip = C(.32, .11, .04) },
            ["lark"] = new Bird { Head = C(.03, .055, .027), Ring = C(.72, .60, .42), Body = C(0, 0, .032, .032, .054), Cover = C(.33, .20, .09), Tip = C(.16, .10, .05), Front = .030, Back = -.066, Cut = -.07, Fan = C(.004, -.044, .062, .24, .0095, .06), FanCol = C(.19, .11, .05), FanTip = C(.24, .15, .08) },
            ["mob_crow"] = new Bird { Head = C(.008, .06, .022), Ring = C(.10, .09, .09), Big = 1.1, Cut = -.07, Fan = C(.001, -.050, .060, .34, .0115, -.20), FanCol = C(.018, .018, .028), FanTip = C(.010, .010, .015) },
            ["kry_crow"] = new Bird { Head = C(.056, .058, .022), Ring = C(.10, .09, .09), Big = 1.1, Body = C(.045, 0, .027, .0255, .061), Cover = C(.026, .028, .042), Tip = C(.012, .012, .018), Front = .034, Back = -.084, Cut = -.07, Fan = C(.042, -.050, .062, .28, .0110, -.20), FanCol = C(.018, .018, .028), FanTip = C(.010, .010, .015) },
            // step U772: the water's edge, the garden, the warm lands
            ["wagtail"] = new Bird { Head = C(.085, .045, .022), Big = 1.05, Off = C(.072, -.012, .103, .038, .067, .058, .090, .052), Patch = new[] { C(0, .95, -.32, 60, .012, .012, .013), C(0, -.72, .55, 48, .012, .012, .013) }, Body = C(.055, 0, .023, .023, .045), Cover = C(.055, .060, .070), Tip = C(.018, .018, .020), Mirror = C(.84, .84, .80), Plain = true, Front = .024, Back = -.054 },
            ["kingfisher"] = new Bird { Head = C(.066, .044, .0215), Off = C(.035, 0, .020, .005, .065, .045, .058, .050, .030, -.056, .057, -.004, .072, .058, .062, .088), Beak = C(.062, .060, .058, .0078, .012, .012, .014), Balls = new[] { C(.037, -.002, .0235, .0215, .041, .02, .26, .56), C(.030, .007, .0215, .0175, .035, .78, .22, .02), C(.052, .026, .0190, .0170, .0230, .022, .29, .60), C(.066, .044, .0215, .0205, .0235, .025, .33, .65), C(.0535, -.010, .0075, .0055, .036, .20, .78, .98) }, Patch = new[] { C(.90, -.22, .20, 30, .80, .25, .03), C(0, -.80, .55, 34, .88, .85, .78) }, Body = C(.037, -.002, .0235, .0215, .041), Cover = C(.015, .20, .42), Tip = C(.010, .09, .22), Front = .020, Back = -.050, Fan = C(.036, -.030, .032, .20, .0062, .05), FanCol = C(.012, .16, .37), FanTip = C(.010, .10, .26) },
            ["rs_sl_body"] = new Bird { Head = C(.030, .055, .028), Off = C(.004, -.066, .012, .016, .004, -.014), Body = C(0, 0, .0325, .0305, .057), Cover = C(.035, .045, .045), Tip = C(.075, .045, .025), Front = .034, Back = -.072, Fan = C(.008, -.044, .046, .24, .0085, .02), FanCol = C(.020, .018, .030), FanTip = C(.07, .045, .03) },
            ["hoopoe"] = new Bird { Head = C(.078, .058, .026), Off = C(.070, -.014, .068, -.044, .065, -.062, .058, -.100, .058, -.094, .083, .068), Body = C(.050, 0, .029, .024, .060), Cover = C(.020, .018, .018), Tip = C(.015, .014, .014), Shoulder = C(.60, .25, .12), Bars = C(8, .30, .88, .84, .77), Front = .034, Back = -.086, Fan = C(.056, -.046, .076, .17, .0085, -.02), FanCol = C(.015, .014, .014), FanTip = C(.015, .014, .014), Band = C(.6, .88, .84, .77) },
            ["hoopoe_crest"] = new Bird { Cut = 9, Crest = true },
            ["trk_body"] = new Bird { X = true, Off = C(.040, -.100), Body = C(.045, 0, .030, .030, .055), Cover = C(.035, .028, .22), Tip = C(.50, .012, .02), Front = .034, Back = -.076, Fan = C(.046, -.040, .112, .15, .0100, -.10), FanCol = C(.028, .022, .20), FanTip = C(.018, .014, .12) },
            ["lvb_body"] = new Bird { X = true, Off = C(.032, -.065), Body = C(.035, 0, .025, .025, .045), Cover = C(.085, .42, .045), Tip = C(.020, .07, .035), Front = .028, Back = -.062, Fan = C(.034, -.044, .042, .24, .0068, -.08), FanCol = C(.045, .36, .08), FanTip = C(.03, .24, .06) },
            ["lrk_body"] = new Bird { X = true, Off = C(.030, -.060), Body = C(.035, 0, .019, .017, .032), Cover = C(.028, .29, .045), Tip = C(.015, .13, .03), Front = .020, Back = -.046, Fan = C(.032, -.024, .070, .09, .0050, -.50), FanCol = C(.025, .27, .04), FanTip = C(.20, .34, .03) },
            ["klo_body"] = new Bird { X = true, Off = C(.005, -.120, .005, -.170), Fan = C(.005, -.055, .130, .13, .0125, -.06), FanCol = C(.012, .012, .014), FanTip = C(.88, .85, .78), Late = 6 },
            ["wvr_bird"] = new Bird { X = true, Off = C(.004, -.060), Fan = C(.004, -.034, .050, .20, .0085, -.02), FanCol = C(.24, .18, .012), FanTip = C(.15, .11, .01) },
            ["tcn_body"] = new Bird { Tilt = 80, Off = C(.030, -.050), Body = C(.12, 0, .050, .055, .085), Cover = C(.014, .015, .020), Tip = C(.022, .024, .034), Front = .050, Back = -.105, Fan = C(.148, -.040, .125, .10, .0145, -.08), FanCol = C(.012, .012, .016), FanTip = C(.018, .018, .024) },
            ["owl"] = new Bird { Tilt = 86, Off = C(.090, -.005), Body = C(.080, 0, .075, .0715, .094), Cover = C(.19, .115, .055), Tip = C(.085, .052, .028), Bars = C(9, .36, .34, .235, .125), Front = .058, Back = -.100, Fan = C(.115, -.050, .060, .16, .0180, -.05), FanCol = C(.17, .105, .05), FanTip = C(.09, .055, .03) },
            ["hpy_body"] = new Bird { Tilt = 26, Off = C(.190, -.030, .120, -.200, .120, -.160, .120, -.240), Body = C(.17, 0, .085, .100, .120), Cover = C(.045, .046, .056), Tip = C(.016, .016, .022), Front = .075, Back = -.160, Fan = C(.195, -.070, .230, .11, .0230, -.05), FanCol = C(.040, .040, .050), FanTip = C(.030, .030, .036), Band = C(.6, .34, .34, .37) },
            ["woodpecker"] = new Bird { Tilt = 88, Off = C(-.085, -.020), Head = C(.075, .010, .032), Way = C(.72, .12, .68), Body = C(0, 0, .036, .034, .0675), Cover = C(.020, .020, .026), Tip = C(.012, .012, .015), Shoulder = C(.88, .85, .79), Bars = C(8, .50, .82, .80, .74), Front = .036, Back = -.080, Fan = C(.016, -.045, .068, .09, .0100, -.30), FanCol = C(.015, .015, .020), FanTip = C(.010, .010, .012) },
            ["mcw_fold"] = new Bird { Cut = 9, Body = C(0, 0, .090, .080, .210), Cover = C(.66, .02, .02), Tip = C(.03, .11, .58), Rows = C(.62, .02, .018, .84, .50, .012, .028, .11, .56), Front = .125, Back = -.285 },
            ["mcw_body"] = new Bird { Head = C(.045, .170, .061), Way = C(.80, .24, .55), Big = .8, Off = C(-.010, -.270, -.012, -.410, .050, -.100, .050, .200, .060, .200), Patch = new[] { C(.84, .02, .54, 34, .88, .85, .79) }, Body = C(0, 0, .090, .080, .210), Fan = C(.004, -.150, .340, .045, .0210, -.55), FanCol = C(.60, .018, .012), FanTip = C(.03, .10, .55) },
            ["rs_pg_rook"] = new Bird { Head = C(.098, .066, .0245), Off = C(.060, 0, .095, .070, .070, -.080, .100, .085, .090, .110), Beak = C(.095, .084, .050, .0110, .46, .43, .36), Balls = new[] { C(.060, 0, .032, .031, .064, .018, .018, .028), C(.080, .040, .0225, .0225, .032, .017, .017, .026), C(.098, .066, .0245, .0245, .0275, .016, .016, .024) }, Ring = C(.40, .38, .34), Body = C(.060, 0, .032, .031, .064), Cover = C(.024, .026, .042), Tip = C(.012, .012, .018), Front = .038, Back = -.086, Fan = C(.066, -.044, .068, .26, .0125, -.10), FanCol = C(.018, .018, .028), FanTip = C(.010, .010, .015) },
            // tails that move are models of their own; three more birds with boards on their sides
            ["kestrel_tail"] = new Bird { Cut = 9, Fan = C(0, .010, .118, .15, .0135, -.08), FanCol = C(.25, .29, .33), FanTip = C(.86, .84, .78), Late = 14, Band = C(.8, .02, .02, .02) },
            ["wagtail_tail"] = new Bird { Cut = 9, Fan = C(0, .006, .098, .055, .0052, -.03), FanCol = C(.012, .012, .013), FanTip = C(.012, .012, .013), Outer = C(.86, .86, .82) },
            ["srp_tail"] = new Bird { X = true, Cut = 9, Fan = C(0, .004, .116, .07, .0066, -.22), FanCol = C(.012, .012, .013), FanTip = C(.012, .012, .013), Outer = C(.86, .86, .82) },
            ["msb_tail"] = new Bird { X = true, Cut = 9, Fan = C(0, .004, .176, .035, .0050, -.45), FanCol = C(.23, .18, .12), FanTip = C(.33, .26, .18) },
            ["rks_tail"] = new Bird { X = true, Cut = 9, Fan = C(0, .004, .090, .14, .0072, .55), FanCol = C(.03, .12, .36), FanTip = C(.012, .02, .08) },
            ["srp_body"] = new Bird { X = true, Off = C(.012, -.005, .014, .100), Body = C(0, 0, .025, .025, .050), Cover = C(.018, .018, .020), Tip = C(.012, .012, .014), Shoulder = C(.90, .90, .87), Front = .026, Back = -.062 },
            ["msb_body"] = new Bird { X = true, Body = C(0, 0, .023, .0225, .0425), Cover = C(.27, .22, .15), Tip = C(.16, .125, .085), Front = .022, Back = -.052 },
            ["rks_body"] = new Bird { X = true, Off = C(.012, -.010), Body = C(0, 0, .025, .025, .050), Cover = C(.24, .17, .085), Tip = C(.02, .06, .30), Mirror = C(.02, .16, .60), Plain = true, Front = .028, Back = -.062 },
            ["ftn_body"] = new Bird { Head = C(.022, .075, .036), Way = C(.85, .16, .50), X = true, Off = C(.012, -.020, .012, -.075, .004, -.075), Body = C(0, 0, .031, .030, .065), Cover = C(.90, .90, .87), Tip = C(.80, .80, .78), Bars = C(5, .62, .012, .012, .012), Front = .036, Back = -.088, Fan = C(.004, -.050, .060, .22, .0095, -.10), FanCol = C(.90, .90, .87), FanTip = C(.86, .86, .83) },
            // step U795: the large birds of the air
            ["hk_body"] = new Bird { Head = C(.022, .08, .032), Ring = AMBER, Way = C(.82, .10, .56), Off = C(.034, .080, .026, .096, .020, .104, .012, .120, .004, -.140, .005, -.110, .005, -.155, .005, -.200), Beak = C(.016, .106, .032, .0100, .035, .034, .038), Patch = new[] { C(.66, .62, .28, 14, .80, .75, .66) }, Fan = C(.004, -.064, .142, .17, .0150, .04), FanCol = C(.17, .11, .065), FanTip = C(.10, .065, .04), Band = C(.80, .045, .03, .02) },
            ["rs_egl_body"] = new Bird { Head = C(.018, .160, .031), Ring = AMBER, Off = C(0, 0, .015, .160, 0, .210, 0, -.170), Balls = new[] { C(0, .005, .0385, .0345, .135, .10, .05, .02), C(.010, .100, .0290, .0275, .060, .20, .105, .04), C(.018, .160, .031, .030, .040, .27, .14, .05) }, Beak = C(.014, .186, .050, .0140, .75, .43, .03), Fan = C(.002, -.095, .130, .30, .0190, -.10), FanCol = C(.11, .06, .035), FanTip = C(.045, .025, .02), Late = 1.2 },
            ["swan_fly"] = new Bird { Head = C(.026, .335, .0215), Way = C(.80, .30, .52), Off = C(0, 0, .02, .22, .025, .340, .02, .390, 0, -.160), Balls = new[] { C(0, -.005, .0600, .0460, .150, .90, .89, .84), C(.006, .115, .0380, .0330, .115, .90, .89, .84), C(.012, .170, .0245, .0235, .110, .90, .89, .84), C(.020, .245, .0175, .0175, .120, .90, .89, .84), C(.026, .335, .0215, .0205, .036, .91, .90, .85) }, Beak = C(.023, .358, .056, .0125, .81, .25, .02), Fan = C(.002, -.125, .080, .36, .0170, -.12), FanCol = C(.88, .87, .82), FanTip = C(.86, .85, .80) },
            ["pelican"] = new Bird { Off = C(.040, -.085, .040, -.170, .088, .020), Body = C(.030, 0, .085, .062, .160), Cover = C(.90, .88, .82), Tip = C(.045, .045, .045), Front = .090, Back = -.185, Fan = C(.045, -.125, .075, .34, .0170, -.10), FanCol = C(.84, .81, .73), FanTip = C(.82, .79, .71) },
            ["bat"] = new Bird { Head = C(.004, .006, .025), Half = C(.031, .028, .040), Way = C(.48, .36, .80), Big = 1.1, Shed = .05, Bat = true },
        };
        public static bool Is(string type) => THESE.ContainsKey(type);

        // step U767: another thing may bear the same name (a toy kite, the bat of the game of gorodki): there is a head where one is looked for
        public static bool Fits(string type, float[] p)
        {
            if (!THESE.TryGetValue(type, out var b)) return false; if (b.Head == null || b.Balls != null) return true; int n = 0; var h = Half(b); for (int k = 0; k + 2 < p.Length; k += 3) { double x = b.X ? p[k + 2] : p[k], z = b.X ? p[k] : p[k + 2], u = x / h[0], v = (p[k + 1] - b.Head[0]) / h[1], w = (z - b.Head[1]) / h[2], far = Math.Sqrt(u * u + v * v + w * w); if (far > .5 && far < 1.35) n++; } return n >= 24;
        }
        static double[] Half(Bird b) => b.Half ?? C(b.Head[2], b.Head[2], b.Head[2]);

        // rest: the corners of the model that stay; the others as in Dugouts: what is added
        public static bool Dress(string type, float[] p, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!THESE.TryGetValue(type, out var b)) return false; var m = new Sculpt(pos, nor, col, tri); double[] o = new double[3], x = new double[3], y = new double[3], z = new double[3]; int n = p.Length / 3, k = 0;
            int fore = b.X ? 0 : 2, side = 2 - fore; var off = new HashSet<int>(); if (b.Strip) foreach (var q in Sculpt.Split(p, p)) if (q.Mid(2) < b.Cut) off.UnionWith(q.At);
            if (b.Off != null) foreach (var q in Sculpt.Split(p, p)) for (int i = 0; i < b.Off.Length; i += 2) if (Math.Abs(q.Mid(1) - b.Off[i]) < .004 && Math.Abs(q.Mid(fore) - b.Off[i + 1]) < .004) off.UnionWith(q.At);
            if (b.Blind > 0) foreach (var q in Sculpt.Split(p, p)) if (q.Mid(2) > b.Head[1] && Math.Abs(q.Mid(0)) > .4 * b.Head[2] && Math.Max(q.Hi[0] - q.Lo[0], Math.Max(q.Hi[1] - q.Lo[1], q.Hi[2] - q.Lo[2])) < b.Blind) off.UnionWith(q.At);
            while (k + 2 < n) { bool box = Rounding.Box(p, k, o, x, y, z), gone = box && (o[fore] < b.Cut || Math.Abs(o[side]) > b.Shed || b.Plate && Across(b, o, x, y, z)); for (int i = box ? Rounding.CORNERS : 3; i > 0; i--, k++) if (!gone && !off.Contains(k)) rest.Add(k); }
            if (b.Balls != null) foreach (var c in b.Balls) Ball(m, C(0, c[0], c[1]), C(c[2], c[3], c[4]), C(c[5], c[6], c[7]), c[2] > .022 ? 12 : c[2] > .01 ? 10 : 8, c[2] > .022 ? 7 : c[2] > .01 ? 6 : 5); if (b.Patch != null) foreach (var c in b.Patch) foreach (int s in c[0] == 0 ? new[] { 1 } : new[] { 1, -1 }) Cap(m, b, c, s);
            if (b.Beak != null) { var c = b.Beak; m.Stick(new List<double[]> { C(0, c[0], c[1]), C(0, c[0] - .01 * c[2], c[1] + .5 * c[2]), C(0, c[0] - .08 * c[2], c[1] + c[2]) }, new List<double> { c[3], c[3] * .68, c[3] * .10 }, C(c[4], c[5], c[6]), _ => 1, 8); }
            int flat = pos.Count; if (b.Cover != null) foreach (int s in new[] { 1, -1 }) Wing(m, b, s); if (b.Fan != null) Spread(m, b); if (b.Tilt != 0) Rise(pos, nor, flat, b);
            foreach (int s in new[] { 1, -1 })
            {
                if (b.Head != null) Eye(m, b, s); if (b.Feet != null) Toes(m, b, s);
                if (b.Wattle != null) Ball(m, C(s * b.Wattle[2] * .42, b.Wattle[0], b.Wattle[1]), C(b.Wattle[2] * .36, b.Wattle[2] * .95, b.Wattle[2] * .6), RED, 8, 5);
            }
            if (b.Hackle != null) Collar(m, b); if (b.Tail == 1) Hen(m, b); else if (b.Tail == 2) Rooster(m); else if (b.Tail == 3) Drake(m); else if (b.Tail == 4) Lyre(m); if (b.Crest) Crest(m);
            if (b.Bat) foreach (int s in new[] { 1, -1 }) Leaflets.Bat(m, C(s * .012, .002, .030), C(s * .180, .002, -.046), C(.055, .038, .048));
            if (b.X) for (int i = 0; i + 2 < pos.Count; i += 3) { (pos[i], pos[i + 2]) = (pos[i + 2], -pos[i]); (nor[i], nor[i + 2]) = (nor[i + 2], -nor[i]); }
            return true;
        }

        internal static void Ball(Sculpt m, double[] at, double[] half, double[] c, int around, int rows)
        {
            int from = m.Count; for (int r = 0; r <= rows; r++) for (int k = 0; k < around; k++) { double u = Math.PI * r / rows, w = 2 * Math.PI * k / around, s = Math.Sin(u); double[] d = { s * Math.Cos(w), Math.Cos(u), s * Math.Sin(w) }; m.Corner(C(at[0] + d[0] * half[0], at[1] + d[1] * half[1], at[2] + d[2] * half[2]), C(d[0] / half[0], d[1] / half[1], d[2] / half[2]), c); }
            for (int r = 0; r < rows; r++) for (int k = 0; k < around; k++) { int a = from + r * around + k, b = from + r * around + (k + 1) % around; m.Face(a, b, a + around); m.Face(b, b + around, a + around); }
        }

        static void Eye(Sculpt m, Bird b, int s)
        {
            double r = b.Head[2], big = r * .20 * b.Big; var h = Half(b); var d = Sculpt.Unit(b.Way == null ? C(s * .80, b.Look, .55) : C(s * b.Way[0], b.Way[1], b.Way[2])); double[] On(double far) => C(d[0] * h[0] * far, b.Head[0] + d[1] * h[1] * far, b.Head[1] + d[2] * h[2] * far); var q = Sculpt.Unit(C(d[0] / h[0], d[1] / h[1], d[2] / h[2]));
            if (b.Ring != null) Disc(m, On(.985), q, big * 1.5, b.Ring); var at = On(.97); Ball(m, at, C(big, big, big), b.Eye, 8, 5);
            var g = Sculpt.Unit(C(q[0], q[1] + .5, q[2] + .25)); Ball(m, C(at[0] + g[0] * big * .86, at[1] + g[1] * big * .86, at[2] + g[2] * big * .86), C(big * .24, big * .24, big * .24), C(.95, .95, .95), 5, 3);
        }
        static void Disc(Sculpt m, double[] at, double[] d, double r, double[] c)
        {
            var side = Sculpt.Unit(Rounding.Cross(C(0, 1, 0), d)); var up = Rounding.Cross(d, side); int mid = m.Corner(C(at[0] + d[0] * r * .35, at[1] + d[1] * r * .35, at[2] + d[2] * r * .35), d, c); const int N = 10;
            for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, cs = Math.Cos(w) * r, sn = Math.Sin(w) * r; m.Corner(C(at[0] + side[0] * cs + up[0] * sn - d[0] * r * .15, at[1] + side[1] * cs + up[1] * sn - d[1] * r * .15, at[2] + side[2] * cs + up[2] * sn - d[2] * r * .15), d, c); }
            for (int k = 0; k < N; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % N);
        }

        // a folded wing over the side of the body: s along it (0 at the shoulder, 1 at the tip), v across it (0 on the back, 1 below). Three rows of feathers lie one over the other
        static void Wing(Sculpt m, Bird b, int side)
        {
            const int ALONG = 14, ACROSS = 6; double y0 = b.Body[0], z0 = b.Body[1], hx = b.Body[2], hy = b.Body[3], hz = b.Body[4]; int from = m.Count, begin = m.Tri.Count;
            for (int i = 0; i <= ALONG; i++) for (int j = 0; j <= ACROSS; j++)
            {
                double s = i / (double)ALONG, v = j / (double)ACROSS, z = b.Front + (b.Back - b.Front) * s, round = Math.Sqrt(Math.Max(0, 1 - Math.Pow(1 - Math.Min(1, s / .30), 2))), taper = s < .35 ? 1 : 1 - .86 * Math.Pow((s - .35) / .65, 1.5);
                double middle = (74 - 14 * s) * Math.PI / 180, half = (36 * round * taper + 1.5) * Math.PI / 180, a = middle + (v - .5) * 2 * half; double t = Math.Max(-1, Math.Min(1, (z - z0) / hz)), r = Math.Max(.36 + .1 * (1 - s), Math.Sqrt(Math.Max(0, 1 - t * t)));
                double edge = Math.Min(1, 5 * Math.Min(v, 1 - v) + (i == ALONG ? 1 : 0)), lift = .84 + .18 * Math.Min(1, v * 6) + (.115 - .03 * s) * edge * Math.Min(1, s * 6 + .1), row = s * 3.4, comb = Math.Abs(Math.Sin(v * Math.PI * (s < .34 ? 3 : s < .62 ? 4 : 5))), step = row + .30 * comb; step -= Math.Floor(step); lift += edge * .030 * (step - .5);
                var c = Mixed(b.Cover, b.Tip, Math.Min(1, .15 + .85 * s * s + (s > .4 ? .12 * (1 - comb) : 0))); if (b.Rows != null) { int at = row + .25 * comb < 1.15 ? 0 : row + .25 * comb < 2.05 ? 3 : 6; c = C(b.Rows[at], b.Rows[at + 1], b.Rows[at + 2]); } double shade = (.90 + .16 * step) * (.86 + .14 * edge); if (b.Shoulder != null && s < .46 && v < .5) c = Mixed(b.Shoulder, c, Math.Max(0, Math.Min(1, (s - .34) / .12))); if (b.Bars != null && s > b.Bars[1] && ((int)Math.Floor(s * b.Bars[0] * 2 + .5 * comb) & 1) == 1) c = C(b.Bars[2], b.Bars[3], b.Bars[4]); if (b.Mirror != null && s > .50 && s < .72 && v > .45) c = !b.Plain && (s < .54 || s > .68) ? C(.92, .92, .9) : b.Mirror;
                m.Corner(C(side * Math.Sin(a) * hx * r * lift, y0 + Math.Cos(a) * hy * r * lift, z), C(side * Math.Sin(a), Math.Cos(a) * hx / hy, 0), c, shade);
            }
            int w = ACROSS + 1; for (int i = 0; i < ALONG; i++) for (int j = 0; j < ACROSS; j++) { int a = from + i * w + j; m.Face(a, a + 1, a + w); m.Face(a + 1, a + w + 1, a + w); } m.Light(from, begin);
        }
        // step U772: what was made for a lying body stands up with it: forward becomes up, up becomes back
        static void Rise(List<double> pos, List<double> nor, int from, Bird b)
        {
            double a = b.Tilt * Math.PI / 180, sn = Math.Sin(a), cs = Math.Cos(a); for (int i = from; i + 2 < pos.Count; i += 3)
            {
                double y = pos[i + 1] - b.Body[0], z = pos[i + 2] - b.Body[1]; pos[i + 1] = b.Body[0] + y * cs + z * sn; pos[i + 2] = b.Body[1] + z * cs - y * sn; (nor[i + 1], nor[i + 2]) = (nor[i + 1] * cs + nor[i + 2] * sn, nor[i + 2] * cs - nor[i + 1] * sn);
            }
        }
        // step U772: a cap, a bib or a cheek of another colour: a piece of the head's ball, a little larger, whose edge dips into the head
        static void Cap(Sculpt m, Bird b, double[] c, int s)
        {
            const int N = 14, ROWS = 3; var h = Half(b); var d = Sculpt.Unit(C(s * c[0], c[1], c[2])); var side = Sculpt.Unit(Rounding.Cross(Math.Abs(d[1]) > .9 ? C(0, 0, 1) : C(0, 1, 0), d)); var up = Rounding.Cross(d, side); var tint = C(c[4], c[5], c[6]);
            int Point(double a, double w, double far) { double cs = Math.Cos(a), x = Math.Sin(a) * Math.Cos(w), y = Math.Sin(a) * Math.Sin(w); var q = C(d[0] * cs + side[0] * x + up[0] * y, d[1] * cs + side[1] * x + up[1] * y, d[2] * cs + side[2] * x + up[2] * y); return m.Corner(C(q[0] * h[0] * far, b.Head[0] + q[1] * h[1] * far, b.Head[1] + q[2] * h[2] * far), C(q[0] / h[0], q[1] / h[1], q[2] / h[2]), tint); }
            int mid = Point(0, 0, 1.05), from = m.Count; for (int r = 1; r <= ROWS; r++) for (int k = 0; k < N; k++) Point(c[3] * Math.PI / 180 * r / ROWS, 2 * Math.PI * k / N, r == ROWS ? .90 : 1.055);
            for (int k = 0; k < N; k++) { int n = (k + 1) % N; m.Face(mid, from + k, from + n); for (int r = 0; r + 1 < ROWS; r++) { int a = from + r * N + k, e = from + r * N + n; m.Face(a, a + N, e); m.Face(e, a + N, e + N); } }
        }
        // step U772: the hoopoe's crest, a fan of feathers with black ends that stands along the head
        static void Crest(Sculpt m)
        {
            for (int k = 0; k < 7; k++) { double u = k / 6.0, a = (-14 + 104 * u) * Math.PI / 180, l = .050 + .012 * Math.Sin(Math.PI * u), sn = Math.Sin(a), cs = Math.Cos(a), x = (k & 1) == 0 ? .0012 : -.0012; Feather(m, Bow(C(x, .002, .004 - .010 * u), C(x, .002 + cs * l * .55, .004 - .010 * u - sn * l * .5), C(x, .002 + cs * l, -.002 - .008 * u - sn * l), 6), Sculpt.Unit(C(0, sn, cs)), .0062, C(.80, .29, .10), C(.012, .010, .010), .4, 6); }
        }
        static double[] Mixed(double[] a, double[] b, double k) => C(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);

        // pointed feathers that hang from the neck over the shoulders; a short one is a plain ring
        static void Collar(Sculpt m, Bird b)
        {
            var q = b.Neck; const int N = 32; int from = m.Count, begin = m.Tri.Count; double drop = q[0] - q[3]; bool ring = drop < .03; double[] at = { 0, .35, .72, 1 };
            for (int r = 0; r < 4; r++) for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * k / N, u = at[r], tooth = ring || r < 3 ? 0 : (k & 1) == 0 ? .16 : -.10, e = u + tooth, wide = q[2] + (q[5] - q[2]) * Math.Pow(Math.Max(0, e), .8) + (r == 3 && !ring ? .002 : 0), y = q[0] - drop * e, z = q[1] + (q[4] - q[1]) * e; double cs = Math.Cos(w), sn = Math.Sin(w);
                m.Corner(C(cs * wide, y + (ring ? 0 : .012 * sn * u), z + sn * wide), C(cs, .5, sn), b.Hackle, ring ? 1 : (r == 3 ? .86 : 1.04 - .06 * u) * ((k & 1) == 0 ? 1.04 : .94));
            }
            for (int r = 0; r < 3; r++) for (int k = 0; k < N; k++) { int a = from + r * N + k, c = from + r * N + (k + 1) % N; m.Face(a, c, a + N); m.Face(c, c + N, a + N); } m.Light(from, begin);
        }

        // one feather along these points, seen from both sides; way: across it
        internal static void Feather(Sculpt m, IList<double[]> at, double[] way, double wide, double[] c, double[] tip, double blunt = .45, double late = 2, double[] band = null)
        {
            int n = at.Count; for (int up = 1; up >= -1; up -= 2)
            {
                int from = m.Count, begin = m.Tri.Count; for (int k = 0; k < n; k++)
                {
                    double u = k / (n - 1.0), w = wide * (u < .7 ? .45 + .55 * Math.Sin(Math.PI / 2 * u / .7) : Math.Max(blunt * .5, Math.Sqrt(Math.Max(0, 1 - Math.Pow((u - .7) / (.3 + blunt * .12), 2))))); var d = Sculpt.Unit(Sculpt.Less(at[Math.Min(n - 1, k + 1)], at[Math.Max(0, k - 1)])); var g = Sculpt.Unit(Rounding.Cross(way, d));
                    for (int e = -1; e <= 1; e++) { double fold = (e == 0 ? wide * .16 : 0) + up * wide * .03; m.Corner(C(at[k][0] + way[0] * e * w + g[0] * fold, at[k][1] + way[1] * e * w + g[1] * fold, at[k][2] + way[2] * e * w + g[2] * fold), C(g[0] * up, g[1] * up, g[2] * up), band != null && Math.Abs(u - band[0]) < .09 ? C(band[1], band[2], band[3]) : Mixed(c, tip, Math.Pow(u, late)), e == 0 ? .82 : 1.04); }
                }
                for (int k = 0; k + 1 < n; k++) for (int e = 0; e < 2; e++) { int a = from + k * 3 + e; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); } m.Light(from, begin);
            }
        }
        internal static List<double[]> Bow(double[] a, double[] b, double[] c, int n) { var r = new List<double[]>(); for (int k = 0; k <= n; k++) { double u = k / (double)n, p = (1 - u) * (1 - u), q = 2 * u * (1 - u), s = u * u; r.Add(C(a[0] * p + b[0] * q + c[0] * s, a[1] * p + b[1] * q + c[1] * s, a[2] * p + b[2] * q + c[2] * s)); } return r; }

        // a fan of upright feathers that leans back
        static void Hen(Sculpt m, Bird b)
        {
            for (int k = -4; k <= 4; k++) { double a = k * .17, x = Math.Sin(a), far = Math.Abs(k) / 4.0; Feather(m, Bow(C(x * .030, .118, -.068), C(x * .050, .165 - .012 * far, -.108), C(x * .118, .214 - .034 * far * far, -.128 + .012 * far), 5), Sculpt.Unit(C(Math.Cos(a), -.55 * Math.Sin(a), .25 * Math.Sin(a))), .0155, Mixed(b.Cover, C(1, 1, 1), .25), b.Tip); }
        }
        // long feathers in bows, green in the light, the uppermost ones the longest
        static void Rooster(Sculpt m)
        {
            double[] dark = { .012, .050, .040 }, green = { .02, .17, .12 }, blue = { .02, .08, .20 };
            for (int k = 0; k < 11; k++)
            {
                int s = k == 0 ? 0 : (k & 1) == 0 ? -1 : 1; double r = (k + 1) / 2 / 5.0, x = s * (.006 + .026 * r), up = 1 - .62 * r; Feather(m, Bow(C(x, .165, -.070), C(s * .040 * r + x, .235 + .105 * up, -.115 - .02 * r), C(s * (.050 * r + .012), .245 + .030 * up - .085 * r, -.205 - .050 * up + .035 * r), 8), Sculpt.Unit(C(1, -.35 * s * r, s * .25)), .0135, dark, k % 3 == 2 ? blue : green, .25);
            }
            for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 3; k++) Feather(m, Bow(C(s * (.018 + .014 * k), .178 - .012 * k, -.052), C(s * (.040 + .016 * k), .180 - .02 * k, -.105), C(s * (.044 + .016 * k), .105 - .010 * k, -.128), 5), Sculpt.Unit(C(1, 0, -.4 * s)), .0085, C(.70, .22, .03), C(.85, .42, .06), .2);
        }
        // a short pointed tail and two black curls
        static void Drake(Sculpt m)
        {
            for (int k = -2; k <= 2; k++) Feather(m, Bow(C(k * .014, .072, -.120), C(k * .019, .086, -.158), C(k * .026, .094 - .003 * k * k, -.196 + .007 * k * k), 4), Sculpt.Unit(C(1, 0, .12 * k)), .0155, C(.90, .87, .79), C(.72, .67, .58), .3);
            for (int s = -1; s <= 1; s += 2) Feather(m, new List<double[]> { C(s * .010, .092, -.128), C(s * .012, .108, -.152), C(s * .014, .126, -.158), C(s * .015, .134, -.146), C(s * .015, .128, -.136) }, C(1, 0, 0), .0085, C(.02, .03, .03), C(.02, .06, .05), .5);
        }
        // step U768: a white fan behind, in front of it black feathers that bend out to both sides
        static void Lyre(Sculpt m)
        {
            for (int k = -3; k <= 3; k++) { double a = k * .30, x = Math.Sin(a), y = Math.Cos(a); Feather(m, Bow(C(x * .030, .118, -.085), C(x * .060, .130 + .040 * y, -.125), C(x * .098, .132 + .085 * y, -.142), 5), Sculpt.Unit(C(Math.Cos(a), -Math.Sin(a), 0)), .0195, C(.93, .93, .91), C(.97, .97, .95), .5); }
            for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 4; k++) Feather(m, Bow(C(s * (.008 + .009 * k), .140 - .004 * k, -.080), C(s * (.016 + .014 * k), .262 - .022 * k, -.122), C(s * (.088 + .016 * k), .262 - .036 * k, -.112), 8), Sculpt.Unit(C(1, -.55 * s, 0)), .0125, C(.016, .016, .022), C(.022, .022, .030), .4);
        }
        // step U771: a thin board on the back, as wide as the body
        static bool Across(Bird b, double[] o, double[] x, double[] y, double[] z) { double wide = Math.Abs(x[0]) + Math.Abs(y[0]) + Math.Abs(z[0]), high = Math.Abs(x[1]) + Math.Abs(y[1]) + Math.Abs(z[1]); return Math.Abs(o[0]) < .002 && o[1] > b.Body[0] && high < .004 && wide > .9 * b.Body[2]; }
        static void Spread(Sculpt m, Bird b)
        {
            var f = b.Fan; for (int k = 0; k < 7; k++)
            {
                int i = (k + 1) / 2 * ((k & 1) == 0 ? -1 : 1); double u = i / 3.0, a = u * f[3], far = Math.Abs(u), l = f[2] * (1 + f[5] * (f[5] > 0 ? far * far - .45 : far)), x = u * Math.Max(f[4] * .8, .55 * (b.Body != null ? b.Body[2] : f[4] * 2)), y = f[0] - .0016 * Math.Abs(i), sn = Math.Sin(a), cs = Math.Cos(a);
                Feather(m, Bow(C(x * .55, y, f[1]), C(x * .8 + sn * l * .5, y + l * .03, f[1] - cs * l * .5), C(x * .8 + sn * l, y - l * .02, f[1] - cs * l), 5), C(cs, 0, sn), f[4], b.Outer != null && k > 4 ? b.Outer : b.FanCol, b.Outer != null && k > 4 ? b.Outer : b.FanTip, .3, b.Late, b.Band);
            }
        }
        static void Toes(Sculpt m, Bird b, int s)
        {
            double x = s * b.Feet[0], z = b.Feet[1], l = b.Feet[2]; foreach (double w in new[] { -.55, 0, .55, Math.PI }) { double far = w > 2 ? l * .5 : l, dx = Math.Sin(w), dz = Math.Cos(w); m.Stick(new List<double[]> { C(x, l * .20, z), C(x + dx * far * .55, l * .17, z + dz * far * .55), C(x + dx * far, l * .05, z + dz * far) }, new List<double> { l * .13, l * .11, l * .05 }, b.Leg, _ => 1, 4); }
        }
    }
}
