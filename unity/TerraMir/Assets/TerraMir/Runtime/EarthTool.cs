// On-screen controls for stage 2, laid out like the prototype's bottom bar (version 74, Glory's touch design):
// «Осмотр» / «Земля» (a second press on «Земля» returns to the camera and drops an unconfirmed change),
// in earth mode the tools «Протянуть», «Поднять», «Опустить», «↶ Назад», «Кисть», the confirm bar with the cost and
// «Отмена» / «Готово», a hint line and toasts; the arrow buttons turn the camera.
// One finger changes the land in earth mode; a second finger cancels that stroke and moves the camera instead.
// «Убрать» (step U10, the prototype's Стройка → Расчистить): a tap marks the nearest tree, bush or boulder for
// the residents to clear, or takes the mark away; one finger still moves the camera. The top line shows the store.
// «Стройка» (step U11, the prototype's quick menu v122): «Дом с крыльцом», «Дом лесорубов», «Хижина собирателя».
// A choice shows the outline on a suggested place and flies the camera there; one finger moves the outline;
// the bar shows the cost and the reason a place does not fit, «Готово» pays and starts the building site.
// «Осмотр» (step U12): a tap on a building opens its panel (name, state, workers «−» / «+», as selectAt and pInfo).
// The journal (step U22, openJournal): the guide's last chapter opens the sheet of goals, deeds and finds; «Показать»
// on the current goal takes the camera there as showGoal() does.
// «Дорожка» (step U23, the prototype's «Дороги и инструменты» → «Дорожка»): in the build menu, one finger draws a path
// over the ground (PathStroke), a stroke from a path takes paths away; a second finger moves the camera instead.
// «Мост» (step U32, «Дороги и инструменты» → «Мост»): one finger from a shore over the water shows the bridge in green
// or red, the bar shows «Дерево N» and whether it fits, «Готово» builds it (Bridges).
// «Лестница» (step U33): one finger from a cell to the next one 2 or 3 levels higher or lower shows the stair (Stairs).
// The rules live in TerraMir.Core (Earthworks, Folk, Clearing, Construction). The look is plain IMGUI for now;
// the storybook style comes in stage 5.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool : MonoBehaviour
    {
        public const string Cycle = "U1293";

        public LandView View;
        public CameraRig Rig;
        public IslandLook Look;
        Earthworks Works => View.Works;
        Camera cam;

        bool earthMode, clearMode, buildMode;
        bool stocksOpen, settingsOpen, shopOpen;   // shopOpen: step U509 «Лавка купца»
        Vector2 shopScroll;
        Vector2 stockScroll;
        enum BuildTab { Homes, Work, Town, Paths }
        BuildTab buildTab;
        static readonly string[] BuildTabNames = { "Дома", "Работа", "Город", "Дороги и декор" };
        static BuildTab TabFor(string kind)
        {
            if(IslandCampaign.Venue(kind)!=null) return BuildTab.Town;
            if (Construction.Designs.ContainsKey(kind)) return BuildTab.Homes;
            switch (kind)
            {
                case "teahouse": case "portbank": case "market": case "museum": case "school":
                case "inn": case "nhall": case "boats": return BuildTab.Town;
                default: return BuildTab.Work;
            }
        }

        SiteView sites; DecorView decorView;
        Building demolishB;               // op = {type:'demolish', k, back}: the building asked about in the «Убрать» mode
        string placeKind; Building placeMove; int placeI, placeJ; string placeWhy = ""; Groundwork.Plan placeWork;   // placeWork: what has to be done there first (step U885); op = {type:'place', kind, i, j, ok, why}
        Building selB;                    // the building whose panel is open
        bool fingerDown, locked;          // locked: a second finger came, wait until every finger is up
        Vector2 downAt; float moved;      // moved: in dp (the prototype's CSS pixels)
        string toastMsg; bool toastBad; float toastUntil;
        // step U29: toasts that come later (setTimeout) and the finds' queue (noteFind/nextFind: one after another)
        struct LaterToast { public float At, Secs; public string Msg; public bool Queued; }
        readonly List<LaterToast> later = new List<LaterToast>();
        readonly Queue<KeyValuePair<string, float>> findQ = new Queue<KeyValuePair<string, float>>();
        float findFree;
        float resetArm = -1;              // «Начать мир заново» asks again until this time
        readonly List<Rect> uiRects = new List<Rect>(), drawn = new List<Rect>();
        Rect rotL, rotR;
        GUIStyle btn, btnOn, box, label, labelBold, toastStyle, hintStyle, taskStyle, headStyle, titleStyle, titleBeside, trough, filled, whole, rim, rowDone, rowCur, sideStyle, toastBadStyle, countStyle, cardStyle, cardTime, cardName, cardWhy;
        bool journalOpen, jGoals, jFinds; Vector2 jScroll;   // the journal sheet; jGoals unfolds the goals once all are done; jFinds scrolls to the finds
        bool tradeOpen;                               // the market's sheet (#trade, step U38)
        bool shipOpen;                                // the trade ship's sheet (#ship, step U91)
        bool pathMode; PathStroke paths;              // tool.build === 'path'
        bool bridgeMode, brStroke; int brAi, brAj;    // tool.build === 'bridge'; stroke = {a}
        BridgeCheck brOp;                             // op = {type:'bridge', ok, why, br}
        bool stairMode, stStroke; int stAi, stAj;     // tool.build === 'stair'; stroke = {a, stair}
        StairCheck stOp;                              // op = {type:'stair', ok, why, lo, hi, cost}
        string decorKind;                             // tool.build === 'decor': the decoration chosen (step U42)
        bool decorOpen; Vector2 dScroll;              // the catalogue's «Украшения» tab
        bool moveMode, tipMove;                       // tool.build === 'move'; tipMove (step U43)
        Vector2 dragOff, dragAt;                      // dragD.ox, oy (Unity screen y grows upward) and sx, sy
        bool eveSaid;                                 // the first evening's toast was said (step U44)
        float styleUnit;

        void Start()
        {
            cam = Rig.GetComponent<Camera>(); if (Phone.Tells) Phone.Clear();   // step U720
            paths = new PathStroke(View.Land, View.Lands, View.Surface);
            Works.Toast += (msg, bad) => Toast(msg, bad, msg.StartsWith("Под землёй") ? 4f : 2.3f);
            View.Folk.Toast += (msg, bad) => Told(msg, bad, msg == "Отметка снята" ? 1f : msg.StartsWith("Новоселье") ? 3.8f : msg == Folk.FoundCText ? 5.2f : bad ? 2.6f : 2.3f);
            sites = View.GetComponent<SiteView>(); if (sites != null) { View.Peeks.Inside = sites.RoomKind; View.Peeks.Home = b => { if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); return folkView != null && folkView.AnyHome(b); }; } View.Folk.Gained += Brought;   // step U732
            View.Sites.Toast += (msg, bad) => { SiteSays(msg); Told(msg, bad, SiteToastTime(msg, bad)); }; if (View.Art != null && View.Decor != null) View.Decor.Moved += (was, now) => { if (View.Art.At(was) is Artbook.Picture p) { p.Cell = now; ArtKeep(); } }; View.Sites.Moved += (was, now) => { movedNow = now; if (selB == was) selB = now; }; View.Sites.Finished += SiteDone; if (View.Groundwork != null) View.Groundwork.Toast = (msg, bad) => Told(msg, bad, SiteToastTime(msg, bad)); if (View.Sites.Access != null) View.Sites.Access.Toast = (msg, bad) => Told(msg, bad, SiteToastTime(msg, bad));   // step U829: a touch on the message shows the building
            var ovation = View.GetComponent<OvationView>(); if (ovation != null) ovation.Waits = () => welcomeOpen || helloOpen || stageOpen || finaleOpen || Reading || Rig.Flying || Rig.Walk != null;   // step U1088
            View.Folk.Bay.Toast += (msg, bad) => Told(msg, bad, bad ? 2.6f : 3.2f);
            View.Folk.Journal.Toast += msg => Told(msg, false, 5.2f);
            View.Discovery.Toast += msg => Told(msg, false, msg == Discovery.FoundText ? 4.2f : msg == Discovery.IsleText ? 6.4f : 4.8f);
            View.Bridges.Toast += (msg, bad) => Toast(msg, bad);
            View.Stairs.Toast += (msg, bad) => Toast(msg, bad);
            View.Decor.Toast += (msg, bad) => Toast(msg, bad, msg == "Убрано, ресурсы вернулись" ? 1.4f : bad ? 2.6f : 2.3f);
            View.Roosters.Toast += msg => Scene(msg, 3f);   // step U46: the first crow
            View.Turkeys.Toast += msg => Scene(msg, 3f);    // step U47: the first display
            View.FirePits.Toast += msg => Scene(msg, 4.2f); // step U50: the first accordion at a fire pit
            View.Tables.Toast += (msg, secs) => Scene(msg, secs);   // step U52: tea at the samovar, a game of checkers
            View.FishRacks.Toast += (msg, secs) => Scene(msg, secs);   // step U53: fish on the rack
            View.Crafts.Toast += (msg, secs) => Scene(msg, secs);      // step U54: a jug, a skein
            View.Smithy.Toast += (msg, secs) => Scene(msg, secs);      // step U55: a horseshoe, a sharp axe
            View.Workbench.Toast += (msg, secs) => Scene(msg, secs);   // step U56: shavings off the plane
            View.Weaving.Toast += (msg, secs) => Scene(msg, secs);     // step U57: a runner, a basket
            View.Sweep.Toast += (msg, secs) => Scene(msg, secs);       // step U58: water from the well
            View.Archery.Toast += (msg, secs) => Scene(msg, secs);     // step U59: a bullseye
            View.Easel.Toast += (msg, secs) => Scene(msg, secs);       // step U61: a painting done
            View.Stage.Toast += (msg, secs) => Scene(msg, secs);       // step U62: a dance to the balalaika
            View.Gorodki.Toast += (msg, secs) => Scene(msg, secs);     // step U63: all skittles out
            View.Puppets.Toast += (msg, secs) => Scene(msg, secs);     // step U64: a puppet show
            View.IceCream.Toast += (msg, secs) => Scene(msg, secs);    // step U104: ice cream at the cart
            View.Oven.Toast += (msg, secs) => Scene(msg, secs);        // step U65: bread from the oven
            View.Kids.Toast += (msg, secs) => Scene(msg, secs);        // step U72: the first child
            View.Hops.Toast += (msg, secs) => Scene(msg, secs);        // step U103: the chalked hopscotch
            View.Nets.Toast += (msg, secs) => Scene(msg, secs);        // step U106: a butterfly in the net
            View.Tops.Toast += (msg, secs) => Scene(msg, secs);        // step U110: the third top thrown
            View.RingToss.Toast += (msg, secs) => Scene(msg, secs);    // step U78: a ring on a peg
            View.RainBarrel.Toast += (msg, secs) => Scene(msg, secs);  // step U81: watering from the rain barrel
            View.Rainbow.Toast += (msg, secs) => Scene(msg, secs);     // step U82: the rainbow
            View.Voyage.Toast += (msg, bad, secs) => { if (yard is Aboardview) Toast(msg, bad, secs); else Told(msg, bad, secs); };   // step U87: the shipyard's voyages
            View.Ship.Toast += (msg, bad) => Told(msg, bad, 5.6f);           // step U91: the trade ship at the pier
            View.Stable.Toast += (msg, secs) => Scene(msg, secs);      // step U94: the horse rolls
            View.Storks.Toast += (msg, secs) => Scene(msg, secs);      // step U158: the storks come to the nest
            View.Fox.Toast += (msg, secs) => Scene(msg, secs);         // step U163: the fox mousing and catching a mouse
            View.Dogs.Toast += (msg, secs) => Scene(msg, secs);        // step U164: the first dog settles in
            View.Dolphins.Toast += (msg, secs) => Scene(msg, secs);    // step U173: the first dolphins
            View.Whale.Toast += (msg, secs) => Scene(msg, secs);       // step U520: the whale's first spout
            View.Beaver.Toast += (msg, secs) => Scene(msg, secs);      // step U174: the beaver's first trip
            View.Swans.Toast += (msg, secs) => Scene(msg, secs);       // step U176: the swans, their cygnets, the heart
            View.Crows.Toast += (msg, secs) => Scene(msg, secs);       // step U177: the crows, the scarecrow
            View.Bear.Toast += (msg, secs) => Scene(msg, secs);        // step U178: the bear first seen
            View.Boar.Toast += (msg, secs) => Scene(msg, secs);        // step U179: the boars seen, startled
            View.Cows.Toast += (msg, secs) => Scene(msg, secs);        // step U180: the first moo heard
            View.Cuckoo.Toast += (msg, secs) => Scene(msg, secs);      // step U181: how many times the cuckoo called
            View.Lark.Toast += (msg, secs) => Scene(msg, secs);        // step U182: the lark sang
            View.Magpie.Toast += (msg, secs) => Scene(msg, secs);      // step U183: the magpie took the coin
            View.Nightingale.Toast += (msg, secs) => Scene(msg, secs); // step U184: the nightingale sings
            View.Otter.Toast += (msg, secs) => Scene(msg, secs);       // step U185: the otter eats a fish
            View.Kestrel.Toast += (msg, secs) => Scene(msg, secs);     // step U186: the kestrel hovers
            View.Blackbird.Toast += (msg, secs) => Scene(msg, secs);   // step U187: the blackbird's worm
            View.Kingfisher.Toast += (msg, secs) => Scene(msg, secs);  // step U188: the kingfisher sits, catches a fish
            View.Wagtail.Toast += (msg, secs) => Scene(msg, secs);     // step U189: the wagtail snaps midges
            View.Oriole.Toast += (msg, secs) => Scene(msg, secs);      // step U190: the oriole sings
            View.Hoopoe.Toast += (msg, secs) => Scene(msg, secs);      // step U191: the hoopoe fans its crest
            View.Crabs.Toast += (msg, secs) => Scene(msg, secs);       // step U192: crabs on the bank
            View.Cormorant.Toast += (msg, secs) => Scene(msg, secs);   // step U193: the cormorant dries its wings
            View.Sparrows.Toast += (msg, secs) => Scene(msg, secs);    // step U194: sparrows bathe in the dust
            View.Lapwing.Toast += (msg, secs) => Scene(msg, secs);     // step U195: the lapwing's display
            View.Pheasant.Toast += (msg, secs) => Scene(msg, secs);    // step U196: the pheasant at the wood's edge
            View.Striders.Toast += (msg, secs) => Scene(msg, secs);    // step U197: the water striders
            View.Terns.Toast += (msg, secs) => Scene(msg, secs);       // step U198: the terns' catch
            View.Osprey.Toast += (msg, secs) => Scene(msg, secs);      // step U199: the osprey's catch
            View.Puddling.Toast += (msg, secs) => Scene(msg, secs);    // step U200: butterflies at the water
            View.Raccoon.Toast += (msg, secs) => Scene(msg, secs);     // step U201: the raccoon at the water
            View.Mobbing.Toast += (msg, secs) => Scene(msg, secs);     // step U202: crows mob a kite
            View.Sousliks.Toast += (msg, secs) => Scene(msg, secs);    // step U203: ground squirrels
            View.CatHunt.Toast += (msg, secs) => Scene(msg, secs);     // step U204: the cat and the sparrows
            View.Grebes.Toast += (msg, secs) => Scene(msg, secs);      // step U205: great crested grebes
            View.MooseSwim.Toast += (msg, secs) => Scene(msg, secs);   // step U206: a moose swims across
            View.DogSwim.Toast += (msg, secs) => Scene(msg, secs);     // step U207: the dog has a swim
            View.CatKittens.Toast += (msg, secs) => Scene(msg, secs);  // step U208: a cat carries her kittens
            View.MagpieTease.Toast += (msg, secs) => Scene(msg, secs); // step U209: magpies tease a dog
            View.Roe.Toast += (msg, secs) => Scene(msg, secs);         // step U210: the roe doe and her fawn
            View.Pelicans.Toast += (msg, secs) => Scene(msg, secs);    // step U211: the pelicans fish in a horseshoe
            View.DuckDabble.Toast += (msg, secs) => Scene(msg, secs);  // step U212: a duck up-ends to feed
            View.Loon.Toast += (msg, secs) => Scene(msg, secs);        // step U213: the loon calls on the evening water
            View.Midges.Toast += (msg, secs) => Scene(msg, secs);      // step U214: midge columns over the grass
            View.SquirrelTag.Toast += (msg, secs) => Scene(msg, secs); // step U215: squirrels play tag round a tree
            View.Coots.Toast += (msg, secs) => Scene(msg, secs);       // step U216: coots fight by a bank
            View.LogTurtles.Toast += (msg, secs) => Scene(msg, secs);  // step U217: turtles bask on a log
            View.Peacock.Toast += (msg, secs) => Scene(msg, secs);     // step U218: a peacock courts a peahen
            View.CatUpTree.Toast += (msg, secs) => Scene(msg, secs);   // step U219: a dog chases a cat up a tree
            View.FrogTraveller.Toast += (msg, secs) => Scene(msg, secs);   // step U220: the frog traveller
            View.PassingShower.Toast += (msg, secs) => Scene(msg, secs);   // step U221: a passing shower
            View.Whitecaps.Toast += (msg, secs) => Scene(msg, secs);   // step U222: whitecaps
            View.PinePollen.Toast += (msg, secs) => Scene(msg, secs);   // step U223: pine pollen
            View.Wisps.Toast += (msg, secs) => Scene(msg, secs);   // step U224: will-o'-the-wisps
            View.DogHedgehog.Toast += (msg, secs) => Scene(msg, secs);   // step U225: the dog and the hedgehog
            View.SquirrelMushrooms.Toast += (msg, secs) => Scene(msg, secs);   // step U226: the squirrel's mushrooms
            View.Waterspout.Toast += (msg, secs) => Scene(msg, secs);   // step U227: the waterspout
            View.Jellyfish.Toast += (msg, secs) => Scene(msg, secs);   // step U228: the jellyfish
            View.PoplarFluff.Toast += (msg, secs) => Scene(msg, secs);   // step U229: the poplar fluff
            View.Nuthatch.Toast += (msg, secs) => Scene(msg, secs);   // step U230: the nuthatch
            View.Nightjar.Toast += (msg, secs) => Scene(msg, secs);   // step U231: the nightjar
            View.Chipmunk.Toast += (msg, secs) => Scene(msg, secs);   // step U232: the chipmunk
            View.Owlets.Toast += (msg, secs) => Scene(msg, secs);   // step U233: the owlets
            View.Martins.Toast += (msg, secs) => Scene(msg, secs);   // step U234: the sand martins
            View.Sandpipers.Toast += (msg, secs) => Scene(msg, secs);   // step U235: the sandpipers
            View.Goldeneye.Toast += (msg, secs) => Scene(msg, secs);   // step U236: the goldeneye
            View.Puffins.Toast += (msg, secs) => Scene(msg, secs);   // step U237: the puffins
            View.Glider.Toast += (msg, secs) => Scene(msg, secs);    // step U238: the flying squirrel
            View.Swifts.Toast += (msg, secs) => Scene(msg, secs);    // step U239: the swifts
            View.Woodcock.Toast += (msg, secs) => Scene(msg, secs);  // step U240: the woodcock
            View.Chafers.Toast += (msg, secs) => Scene(msg, secs);   // step U241: the cockchafers
            View.Snake.Toast += (msg, secs) => Scene(msg, secs);     // step U242: the grass snake
            View.Bittern.Toast += (msg, secs) => Scene(msg, secs);   // step U243: the bittern
            View.Badger.Toast += (msg, secs) => Scene(msg, secs);    // step U244: the badger
            View.Lynx.Toast += (msg, secs) => Scene(msg, secs);      // step U245: the lynx
            View.Goldfinch.Toast += (msg, secs) => Scene(msg, secs); // step U246: the goldfinches
            View.Dew.Toast += (msg, secs) => Scene(msg, secs);       // step U247: the morning dew
            View.SunShower.Toast += (msg, secs) => Scene(msg, secs); // step U248: the sun shower
            View.CloudShadows.Toast += (msg, secs) => Scene(msg, secs);   // step U249: the cloud shadows
            View.Monarchs.Toast += (msg, secs) => Scene(msg, secs);   // step U250: the monarch butterflies
            View.Albatross.Toast += (msg, secs) => Scene(msg, secs);   // step U251: the albatross
            View.Surf.Toast += (msg, secs) => Scene(msg, secs);   // step U252: the surf
            View.Mantas.Toast += (msg, secs) => Scene(msg, secs);   // step U253: the manta rays
            View.FlyingFish.Toast += (msg, secs) => Scene(msg, secs);   // step U254: the flying fish
            View.Starfish.Toast += (msg, secs) => Scene(msg, secs);   // step U255: the starfish
            View.Lotuses.Toast += (msg, secs) => Scene(msg, secs);   // step U256: the lotuses
            View.Capybaras.Toast += (msg, secs) => Scene(msg, secs);   // step U257: the capybaras
            View.Bustards.Toast += (msg, secs) => Scene(msg, secs);   // step U258: the bustards
            View.Rheas.Toast += (msg, secs) => Scene(msg, secs);   // step U259: the rheas
            View.Octopus.Toast += (msg, secs) => Scene(msg, secs);   // step U260: the octopus
            View.Geyser.Toast += (msg, secs) => Scene(msg, secs);   // step U262: the geyser
            View.FeatherGrass.Toast += (msg, secs) => Scene(msg, secs);   // step U263: the feather grass
            View.Tortoise.Toast += (msg, secs) => Scene(msg, secs);   // step U264: the tortoise
            View.Iguanas.Toast += (msg, secs) => Scene(msg, secs);   // step U265: the marine iguanas
            View.Penguins.Toast += (msg, secs) => Scene(msg, secs);   // step U266: the penguins
            View.Cicada.Toast += (msg, secs) => Scene(msg, secs);     // step U267: the cicada
            View.Orcas.Toast += (msg, secs) => Scene(msg, secs);      // step U268: the orcas
            View.WhaleShark.Toast += (msg, secs) => Scene(msg, secs); // step U269: the whale shark
            View.Frigatebirds.Toast += (msg, secs) => Scene(msg, secs); // step U270: the frigatebirds
            View.Condors.Toast += (msg, secs) => Scene(msg, secs); // step U271: the condors
            View.Hummingbirds.Toast += (msg, secs) => Scene(msg, secs); // step U272: the hummingbirds
            View.Armadillos.Toast += (msg, secs) => Scene(msg, secs); // step U273: the armadillos
            View.Anteaters.Toast += (msg, secs) => Scene(msg, secs); // step U274: the anteater
            View.Ibises.Toast += (msg, secs) => Scene(msg, secs); // step U275: the ibises
            View.Toucans.Toast += (msg, secs) => Scene(msg, secs); // step U276: the toucans
            View.Capuchins.Toast += (msg, secs) => Scene(msg, secs); // step U277: the capuchins
            View.Tapirs.Toast += (msg, secs) => Scene(msg, secs); // step U278: the tapirs
            View.Coatis.Toast += (msg, secs) => Scene(msg, secs); // step U279: the coatis
            View.GoldenTrees.Toast += (msg, secs) => Scene(msg, secs); // step U280: the golden trees
            View.Jaguar.Toast += (msg, secs) => Scene(msg, secs); // step U281: the jaguar
            View.LeafcutterAnts.Toast += (msg, secs) => Scene(msg, secs); // step U282: the leafcutter ants
            View.Macaws.Toast += (msg, secs) => Scene(msg, secs); // step U283: the macaws
            View.Howlers.Toast += (msg, secs) => Scene(msg, secs); // step U284: the howler monkeys
            View.RiverDolphins.Toast += (msg, secs) => Scene(msg, secs); // step U285: the pink river dolphins
            View.Sloth.Toast += (msg, secs) => Scene(msg, secs); // step U286: the sloth
            View.BurrowingOwls.Toast += (msg, secs) => Scene(msg, secs); // step U287: the burrowing owls
            View.Harpy.Toast += (msg, secs) => Scene(msg, secs); // step U288: the harpy eagle
            View.SmokingHill.Toast += (msg, secs) => Scene(msg, secs); // step U289: the smoking hill
            View.CoralReef.Toast += (msg, secs) => Scene(msg, secs); // step U290: the reef fish
            View.WarmSpring.Toast += (msg, secs) => Scene(msg, secs); // step U291: the warm spring
            View.HermitCrabs.Toast += (msg, secs) => Scene(msg, secs); // step U292: the hermit crabs
            View.FieryBrook.Toast += (msg, secs) => Scene(msg, secs); // step U293: the fiery brook
            View.Chameleon.Toast += (msg, secs) => Scene(msg, secs); // step U294: the chameleon
            View.ReefShark.Toast += (msg, secs) => Scene(msg, secs); // step U295: the reef shark
            View.HillLightning.Toast += (msg, secs) => Scene(msg, secs); // step U296: the lightning in the smoke
            View.GlowMushrooms.Toast += (msg, secs) => Scene(msg, secs); // step U297: the glowing mushrooms
            View.Pufferfish.Toast += (msg, secs) => Scene(msg, secs); // step U298: the pufferfish
            View.Hippo.Toast += (msg, secs) => Scene(msg, secs); // step U299: the hippo
            View.MorayEel.Toast += (msg, secs) => Scene(msg, secs); // step U300: the moray eel
            View.Elephants.Toast += (msg, secs) => Scene(msg, secs); // step U301: the elephants
            View.Zebras.Toast += (msg, secs) => Scene(msg, secs); // step U302: the zebras
            View.Giraffes.Toast += (msg, secs) => Scene(msg, secs); // step U303: the giraffes
            View.ClownFish.Toast += (msg, secs) => Scene(msg, secs); // step U304: the clownfish
            View.Meerkats.Toast += (msg, secs) => Scene(msg, secs); // step U305: the meerkats
            View.Cuttlefish.Toast += (msg, secs) => Scene(msg, secs); // step U306: the cuttlefish
            View.Rhino.Toast += (msg, secs) => Scene(msg, secs); // step U307: the rhino
            View.Dugong.Toast += (msg, secs) => Scene(msg, secs); // step U308: the dugong
            View.Warthogs.Toast += (msg, secs) => Scene(msg, secs); // step U309: the warthogs
            View.Weavers.Toast += (msg, secs) => Scene(msg, secs);  // step U310: the weaver birds
            View.Parrotfish.Toast += (msg, secs) => Scene(msg, secs); // step U311: the parrotfish
            View.Scarab.Toast += (msg, secs) => Scene(msg, secs);   // step U312: the dung beetle
            View.CoconutCrab.Toast += (msg, secs) => Scene(msg, secs);   // step U313: the coconut crab
            View.Lioness.Toast += (msg, secs) => Scene(msg, secs);   // step U314: the lioness and her cubs
            View.GardenEels.Toast += (msg, secs) => Scene(msg, secs);   // step U315: the garden eels
            View.Impalas.Toast += (msg, secs) => Scene(msg, secs);   // step U316: the impalas
            View.GobyShrimp.Toast += (msg, secs) => Scene(msg, secs);   // step U317: the goby and the pistol shrimp
            View.Hornbill.Toast += (msg, secs) => Scene(msg, secs);   // step U318: the hornbill
            View.Stingrays.Toast += (msg, secs) => Scene(msg, secs);   // step U319: the stingrays
            View.SecretaryBird.Toast += (msg, secs) => Scene(msg, secs);   // step U320: the secretary bird
            View.Lionfish.Toast += (msg, secs) => Scene(msg, secs);   // step U321: the lionfish
            View.BeeEaters.Toast += (msg, secs) => Scene(msg, secs);   // step U322: the bee-eaters
            View.MantisShrimp.Toast += (msg, secs) => Scene(msg, secs);   // step U323: the mantis shrimp
            View.Baboons.Toast += (msg, secs) => Scene(msg, secs);   // step U324: the baboons
            View.FlyingFoxes.Toast += (msg, secs) => Scene(msg, secs);   // step U325: the flying foxes
            View.FishEagle.Toast += (msg, secs) => Scene(msg, secs);   // step U326: the fish eagle
            View.FiddlerCrabs.Toast += (msg, secs) => Scene(msg, secs);   // step U327: the fiddler crabs
            View.Jacanas.Toast += (msg, secs) => Scene(msg, secs);   // step U328: the jacanas
            View.Triggerfish.Toast += (msg, secs) => Scene(msg, secs);   // step U329: the triggerfish
            View.Agamas.Toast += (msg, secs) => Scene(msg, secs);   // step U330: the agamas
            View.Tropicbirds.Toast += (msg, secs) => Scene(msg, secs);   // step U331: the tropicbirds
            View.Sunbirds.Toast += (msg, secs) => Scene(msg, secs);   // step U332: the sunbirds
            View.CleanerStation.Toast += (msg, secs) => Scene(msg, secs);   // step U333: the cleaner station
            View.Porcupine.Toast += (msg, secs) => Scene(msg, secs);   // step U334: the porcupine
            View.Seahorses.Toast += (msg, secs) => Scene(msg, secs);   // step U335: the seahorses
            View.Pangolin.Toast += (msg, secs) => Scene(msg, secs);   // step U336: the pangolin
            View.GiantClam.Toast += (msg, secs) => Scene(msg, secs);   // step U337: the giant clam
            View.Leopard.Toast += (msg, secs) => Scene(msg, secs);   // step U338: the leopard
            View.Barracudas.Toast += (msg, secs) => Scene(msg, secs);   // step U339: the barracudas
            View.BlackHeron.Toast += (msg, secs) => Scene(msg, secs);   // step U340: the black heron
            View.SeaKrait.Toast += (msg, secs) => Scene(msg, secs);   // step U341: the sea krait
            View.Galago.Toast += (msg, secs) => Scene(msg, secs);   // step U342: the galago
            View.Squid.Toast += (msg, secs) => Scene(msg, secs);   // step U343: the reef squid
            View.Hyraxes.Toast += (msg, secs) => Scene(msg, secs);   // step U344: the rock hyraxes
            View.SpinnerDolphins.Toast += (msg, secs) => Scene(msg, secs);   // step U345: the spinner dolphins
            View.Okapi.Toast += (msg, secs) => Scene(msg, secs);   // step U346: the okapi
            View.Hatchlings.Toast += (msg, secs) => Scene(msg, secs);   // step U347: the turtle hatchlings
            View.Turacos.Toast += (msg, secs) => Scene(msg, secs);   // step U348: the turacos
            View.Sunfish.Toast += (msg, secs) => Scene(msg, secs);   // step U349: the sunfish
            View.Colobus.Toast += (msg, secs) => Scene(msg, secs);   // step U350: the colobus
            View.Tuna.Toast += (msg, secs) => Scene(msg, secs);   // step U351: the tuna boil
            View.Klipspringers.Toast += (msg, secs) => Scene(msg, secs);   // step U352: the klipspringers
            View.Shearwaters.Toast += (msg, secs) => Scene(msg, secs);   // step U353: the shearwaters
            View.Vultures.Toast += (msg, secs) => Scene(msg, secs);   // step U354: the vultures
            View.Sailfish.Toast += (msg, secs) => Scene(msg, secs);   // step U355: the sailfish
            View.Mongooses.Toast += (msg, secs) => Scene(msg, secs);   // step U356: the mongooses
            View.GhostCrabs.Toast += (msg, secs) => Scene(msg, secs);  // step U357: the ghost crabs
            View.Aardvark.Toast += (msg, secs) => Scene(msg, secs);    // step U358: the aardvark
            View.GlowingSurf.Toast += (msg, secs) => Scene(msg, secs); // step U359: the glowing surf
            View.Serval.Toast += (msg, secs) => Scene(msg, secs);      // step U360: the serval
            View.YellowTangs.Toast += (msg, secs) => Scene(msg, secs); // step U361: the yellow tangs
            View.Cheetahs.Toast += (msg, secs) => Scene(msg, secs);    // step U362: the cheetahs
            View.CoralSpawning.Toast += (msg, secs) => Scene(msg, secs);   // step U363: the coral spawning
            View.Gazelles.Toast += (msg, secs) => Scene(msg, secs);    // step U364: the gazelles
            View.ManOWars.Toast += (msg, secs) => Scene(msg, secs);    // step U365: the man o' war
            View.Lovebirds.Toast += (msg, secs) => Scene(msg, secs);   // step U366: the lovebirds
            View.HumpheadWrasse.Toast += (msg, secs) => Scene(msg, secs);   // step U367: the humphead wrasse
            View.Guineafowl.Toast += (msg, secs) => Scene(msg, secs);   // step U368: the guineafowl
            View.HammerheadSharks.Toast += (msg, secs) => Scene(msg, secs);   // step U369: the hammerheads
            View.Chimpanzees.Toast += (msg, secs) => Scene(msg, secs);   // step U370: the chimpanzees
            View.Mudskippers.Toast += (msg, secs) => Scene(msg, secs);   // step U371: the mudskippers
            View.Turnstones.Toast += (msg, secs) => Scene(msg, secs);   // step U372: the turnstones
            View.Caracal.Toast += (msg, secs) => Scene(msg, secs);   // step U373: the caracal
            View.Geckos.Toast += (msg, secs) => Scene(msg, secs);   // step U374: the geckos
            View.LeopardTortoise.Toast += (msg, secs) => Scene(msg, secs);   // step U375: the leopard tortoise
            View.WhiteTerns.Toast += (msg, secs) => Scene(msg, secs);   // step U376: the white terns
            View.CattleEgrets.Toast += (msg, secs) => Scene(msg, secs);   // step U377: the cattle egrets
            View.Drongo.Toast += (msg, secs) => Scene(msg, secs);   // step U378: the drongo
            View.CrabPlover.Toast += (msg, secs) => Scene(msg, secs);   // step U379: the crab plover
            View.Oxpeckers.Toast += (msg, secs) => Scene(msg, secs);   // step U380: the oxpeckers
            View.ReefHeron.Toast += (msg, secs) => Scene(msg, secs);   // step U381: the reef heron
            View.BatEaredFoxes.Toast += (msg, secs) => Scene(msg, secs);   // step U382: the bat-eared foxes
            View.BrownNoddies.Toast += (msg, secs) => Scene(msg, secs);   // step U383: the brown noddies
            View.PiedKingfisher.Toast += (msg, secs) => Scene(msg, secs);   // step U384: the pied kingfisher
            View.Remoras.Toast += (msg, secs) => Scene(msg, secs);   // step U385: the remoras
            View.NileMonitor.Toast += (msg, secs) => Scene(msg, secs);   // step U386: the Nile monitor
            View.Sanderlings.Toast += (msg, secs) => Scene(msg, secs);   // step U387: the sanderlings
            View.Ostriches.Toast += (msg, secs) => Scene(msg, secs);   // step U388: the ostriches
            View.PilotWhales.Toast += (msg, secs) => Scene(msg, secs);   // step U389: the pilot whales
            View.Hyenas.Toast += (msg, secs) => Scene(msg, secs);   // step U390: the hyenas
            View.Lorikeets.Toast += (msg, secs) => Scene(msg, secs);   // step U391: the lorikeets
            View.DikDiks.Toast += (msg, secs) => Scene(msg, secs);   // step U392: the dik-diks
            View.FrigateRobber.Toast += (msg, secs) => Scene(msg, secs);   // step U393: the frigate
            View.Termites.Toast += (msg, secs) => Scene(msg, secs);   // step U394: the termites
            View.NicobarPigeons.Toast += (msg, secs) => Scene(msg, secs);   // step U395: the pigeons
            View.FiscalShrike.Toast += (msg, secs) => Scene(msg, secs);   // step U396: the shrike
            View.SeaTurtle.Toast += (msg, secs) => Scene(msg, secs);   // step U397: the turtle
            View.Baobab.Toast += (msg, secs) => Scene(msg, secs);   // step U398: the baobab's bats
            View.Cassiopea.Toast += (msg, secs) => Scene(msg, secs);   // step U399: the jellies
            View.Mousebirds.Toast += (msg, secs) => Scene(msg, secs);   // step U400: the mousebirds
            View.Boxfish.Toast += (msg, secs) => Scene(msg, secs);   // step U401: the boxfish
            View.Sandgrouse.Toast += (msg, secs) => Scene(msg, secs);   // step U402: the sandgrouse
            View.MonkSeal.Toast += (msg, secs) => Scene(msg, secs);   // step U403: the monk seal
            View.Roller.Toast += (msg, secs) => Scene(msg, secs);   // step U404: the roller
            View.SpinyLobsters.Toast += (msg, secs) => Scene(msg, secs);   // step U405: the spiny lobsters
            View.GroundSquirrels.Toast += (msg, secs) => Scene(msg, secs);   // step U406: the ground squirrels
            View.EagleRay.Toast += (msg, secs) => Scene(msg, secs);   // step U407: the eagle ray
            View.Hamerkop.Toast += (msg, secs) => Scene(msg, secs);   // step U408: the hamerkop
            View.Trumpetfish.Toast += (msg, secs) => Scene(msg, secs);   // step U409: the trumpetfish
            View.Sengis.Toast += (msg, secs) => Scene(msg, secs);   // step U410: the sengis
            View.SeaCucumber.Toast += (msg, secs) => Scene(msg, secs);   // step U411: the sea cucumber
            View.Queleas.Toast += (msg, secs) => Scene(msg, secs);   // step U412: the queleas
            View.Needlefish.Toast += (msg, secs) => Scene(msg, secs);   // step U413: the needlefish
            View.Kudu.Toast += (msg, secs) => Scene(msg, secs);   // step U414: the kudu
            View.SeaHare.Toast += (msg, secs) => Scene(msg, secs);   // step U415: the sea hare
            View.WildDogs.Toast += (msg, secs) => Scene(msg, secs);   // step U416: the wild dogs
            View.Calf.Toast += (msg, secs) => Scene(msg, secs);   // step U417: the calf
            View.Trout.Toast += (msg, secs) => Scene(msg, secs);   // step U423: the trout
            View.DeerDrink.Toast += (msg, secs) => Scene(msg, secs);   // step U424: the deer at the brook
            View.BrookSpring.Toast += (msg, secs) => Scene(msg, secs);   // step U425: the spring
            View.GreySeals.Toast += (msg, secs) => Scene(msg, secs);   // step U426: the grey seals
            View.Skua.Toast += (msg, secs) => Scene(msg, secs);   // step U427: the skua
            View.Gannets.Toast += (msg, secs) => Scene(msg, secs);   // step U428: the gannets
            View.Eiders.Toast += (msg, secs) => Scene(msg, secs);   // step U429: the eiders
            View.GuillemotChick.Toast += (msg, secs) => Scene(msg, secs);   // step U430: the guillemot chick
            View.SprayRainbow.Toast += (msg, secs) => Scene(msg, secs);   // step U431: the rainbow in the spray
            View.EagleOwl.Toast += (msg, secs) => Scene(msg, secs);   // step U432: the eagle owl
            View.FawnPlay.Toast += (msg, secs) => Scene(msg, secs);   // step U433: the fawn at play
            View.BrookBear.Toast += (msg, secs) => Scene(msg, secs);   // step U434: the bear at the fall
            View.SeaOtters.Toast += (msg, secs) => Scene(msg, secs);   // step U435: the sea otters
            View.Mouflons.Toast += (msg, secs) => Scene(msg, secs);   // step U436: the mouflons
            View.Peregrines.Toast += (msg, secs) => Scene(msg, secs);   // step U437: the peregrines
            View.Pikas.Toast += (msg, secs) => Scene(msg, secs);   // step U438: the pikas
            View.Dipper.Toast += (msg, secs) => Scene(msg, secs);   // step U439: the dipper
            View.Lambs.Toast += (msg, secs) => Scene(msg, secs);   // step U440: the lambs
            View.FarmPigs.Toast += (msg, secs) => Scene(msg, secs);   // step U522: the sow with piglets
            View.Hawk.Toast += (msg, secs) => Scene(msg, secs);   // step U521: the hawk over the farm
            View.Catfly.Toast += (msg, secs) => Scene(msg, secs);   // step U523: the cat and the butterfly
            View.RoosterFight.Toast += (msg, secs) => Scene(msg, secs);   // step U524: the rooster fight
            View.FoxCubs.Toast += (msg, secs) => Scene(msg, secs);   // step U525: the fox cubs
            View.CrowFox.Toast += (msg, secs) => Scene(msg, secs);   // step U526: the crow and the fox
            View.GoatKids.Toast += (msg, secs) => Scene(msg, secs);   // step U527: the goat kids
            View.CuckooChick.Toast += (msg, secs) => Scene(msg, secs);   // step U528: the cuckoo chick
            View.Capercaillie.Toast += (msg, secs) => Scene(msg, secs);   // step U529: the capercaillie lek
            View.HareBox.Toast += (msg, secs) => Scene(msg, secs);   // step U530: the boxing hares
            View.Grouse.Toast += (msg, secs) => Scene(msg, secs);   // step U531: the black grouse lek
            View.JayCache.Toast += (msg, secs) => Scene(msg, secs);   // step U532: the jay caching acorns
            View.Fieldfares.Toast += (msg, secs) => Scene(msg, secs);   // step U533: the fieldfares
            View.Rooks.Toast += (msg, secs) => Scene(msg, secs);   // step U534: the rooks
            View.HillWolf.Toast += (msg, secs) => Scene(msg, secs);   // step U535: the wolf on a hill
            View.DeerRut.Toast += (msg, secs) => Scene(msg, secs);   // step U536: the red deer rut
            View.MapleSeeds.Toast += (msg, secs) => Scene(msg, secs);   // step U537: maple seeds
            View.Whirlwind.Toast += (msg, secs) => Scene(msg, secs);   // step U538: the whirlwind
            View.Jackdaws.Toast += (msg, secs) => Scene(msg, secs);   // step U539: jackdaws on a chimney
            View.GlowSea.Toast += (msg, secs) => Scene(msg, secs);   // step U540: the glowing sea
            View.Thunderstorm.Toast += (msg, secs) => Scene(msg, secs);   // step U542: the summer thunderstorm
            View.Balloon.Toast += (msg, secs) => Scene(msg, secs);   // step U543: the hot-air balloon
            View.Salute.Toast += (msg, secs) => Scene(msg, secs);   // step U636: the salute over the hall
            View.Sailboat.Toast += (msg, secs) => Scene(msg, secs);   // step U544: the sailing boat
            View.MoonPath.Toast += (msg, secs) => Scene(msg, secs);   // step U545: the moon path
            View.LogRaft.Toast += (msg, secs) => Scene(msg, secs);   // step U546: the log raft
            View.BoatRace.Toast += (msg, secs) => Scene(msg, secs);   // step U547: the rowing race
            View.MarketDay.Toast += (msg, secs) => Scene(msg, secs);   // step U548: market day
            View.LunarEclipse.Toast += (msg, secs) => Scene(msg, secs);   // step U549: the lunar eclipse
            View.Hail.Toast += (msg, secs) => Scene(msg, secs);   // step U550: hail
            View.Comet.Toast += (msg, secs) => Scene(msg, secs);   // step U551: the comet
            View.MushroomString.Toast += (msg, secs) => Scene(msg, secs);   // step U552: drying mushrooms
            View.TreeHammock.Toast += (msg, secs) => Scene(msg, secs);   // step U553: the hammock between two trees
            View.BedWatering.Toast += (msg, secs) => Scene(msg, secs);   // step U554: watering a flower bed
            View.TightRope.Toast += (msg, secs) => Scene(msg, secs);   // step U555: the tightrope walker
            foreach (var one in View.Scenes) { var scene = one; scene.Toast += (msg, secs) => { if (scene is Landfall || scene is Gathering) { if (scene is Squarelife square && square.Watched) Toast(msg, false, 4f); else Told(msg, false, 4f); return; } SceneSays(scene, msg); Scene(msg, secs); }; }   // step U556 and on: the resident scenes
            View.Brood.Toast += (msg, secs) => Scene(msg, secs);   // step U441: the brood hen
            View.Sites.Campaign.Reached += s => { stageNew = s; stageAt = Time.unscaledTime + .9f; toastUntil = 0; };   // step U713: the sheet tells it
            View.Folk.Journal.Finished += () => finaleAt = Time.unscaledTime + .9f;   // step U646
            View.Wishes.Toast += (msg, secs) => Told(msg, false, secs);      // step U644: the residents' wishes
            if (View.Plays != null) View.Plays.Called = DayCalled;      // step U1280
            View.Wishes.Busy = () => Works.Op != null || Placing || journalOpen || tradeOpen || shipOpen || decorOpen || stocksOpen || settingsOpen || campaignOpen || welcomeOpen || stageOpen || dayShow || artOn || helloOpen || howOpen || moveOpen || dressOpen || lifeOpen || petOpen;
            if (View.Notebook != null)                                       // step U642: the notebook of sightings
            {
                View.Notebook.Toast += (msg, secs) => { if (!Engaged) Scene(msg, secs); else if (Outlooks) Toast(msg, false, secs); else Told(msg, false, secs); albumMsg = msg; };
                View.Notebook.Quiet = () => Time.unscaledTime >= toastUntil && later.Count == 0;
            }
            View.Anthills.Toast += (msg, secs) => Scene(msg, secs);   // step U442: the anthills
            OldPlaces();   // step U841
            View.Voyage.Nears = k => ShowShore(k); View.Voyage.FlyTo = (x, z) => { if (shoreK > 0) return; if (!earthMode && !clearMode && !buildMode && !pathMode && !bridgeMode && !stairMode) Rig.FlyTo((float)x, (float)z, Mathf.Max(Rig.dist, 38)); };
            View.Folk.Journal.GoalReached += msg => { if (View.Land.ArtRevision >= 455 || Time.unscaledTime >= toastUntil) Told(msg, false, 3.4f); };
            View.Folk.Journal.Later += (msg, secs, delay, queued) =>
                later.Add(new LaterToast { At = Time.unscaledTime + (float)delay, Secs = (float)secs, Msg = msg, Queued = queued });
            Rig.OverUI = OverUI;   // a press on a button does not move the camera
            if (LandView.PendingToast != null) { Toast(LandView.PendingToast, false); LandView.PendingToast = null; }
            if (View.Loaded && !Welcome(View.Welcome)) AwayToast(0, toastMsg == null ? 0 : 4, true);   // step U464: what the tills earned while the game was closed
        }

        // step U476: once a second, a till that has just filled up during play is pointed out
        int fullSeen = -1, bankSeen = -1, boostSeen = -1; float fullCheck;
        void FullTillWatch()
        {
            if (Time.unscaledTime < fullCheck) return;
            fullCheck = Time.unscaledTime + 1f;
            var campaign = View.Sites.Campaign; if (!campaign.Active) return;
            int full = campaign.FullVenues(View.Sites.NowSeconds());
            if (fullSeen >= 0 && full > fullSeen && !campaignOpen) Told(IslandCampaign.FullNote(full), false, 4.2f);
            fullSeen = full;
            bool bankFull = View.Sites.ReadySeals(View.Sites.NowSeconds()) >= 2;   // step U489: the port bank holds two seals and stops
            if (bankFull && bankSeen == 0 && !campaignOpen) Told("Портовый банк полон: заберите марки, чтобы он продолжил работу", false, 4.2f);
            bankSeen = bankFull ? 1 : 0;
            int boosted = View.Sites.OutputBoosted ? 1 : 0;   // step U519: say when the double-output hour runs out
            if (boosted == 0 && boostSeen == 1) Told("Двойная добыча закончилась. Продлить можно в листе «Монеты»", false, 4.2f);
            boostSeen = boosted;
        }

        // step U475: the port bank's button says how many seals it holds
        static string BankAct(int ready) => ready <= 0 ? "Забрать" : "Забрать " + ready + (ready == 1 ? " марку" : " марки");

        // step U464: on return (a loaded save, or the app back from the background) say what the leisure tills hold
        int awayHeld = -1;
        void AwayToast(int before, float delay, bool fromLoad)
        {
            var campaign = View.Sites.Campaign; if (!campaign.Active) return;
            long now = View.Sites.NowSeconds(); int held = campaign.Waiting(now);
            int seals = View.Sites.ReadySeals(now);   // step U486
            if (held <= before && !(fromLoad && seals > 0)) return;   // on resume only new coins speak
            string note = IslandCampaign.AwayNote(held, campaign.FullVenues(now), seals);
            later.Add(new LaterToast { At = Time.unscaledTime + delay, Secs = 5.2f, Msg = note, Queued = false });
        }
        // step U736: what the menu tells of the game itself, for whoever reports how it runs on their phone
        static string Pacing => "Версия " + Cycle + (PaceView.PerSecond > 0 ? "\nКадров в секунду: " + PaceView.PerSecond : "") + (IslandQuality.Sharpness < 1 ? ", чёткость " + Mathf.RoundToInt(IslandQuality.Sharpness * 100) + "%" : "");

        void OnApplicationPause(bool paused)
        {
            if (View == null || View.Sites == null || !View.Sites.Campaign.Active) return;
            long now = View.Sites.NowSeconds(); var trip = View.Voyage; Remember(paused);   // step U720
            if (paused) { awayHeld = View.Sites.Campaign.Waiting(now); pausedAt = now; }
            else if (awayHeld >= 0) { if (!Welcome(Away.Of(View.Sites, trip.Exploring && trip.LeftSeconds <= 0 ? trip.Goal : 0, now - pausedAt))) AwayToast(awayHeld, .5f, false); awayHeld = -1; }   // step U710
        }

        public void Toast(string msg, bool bad, float seconds = 2.3f)
        {
            var item = new News.Item { Text = msg, Bad = bad, Scene = scene, Self = town, Seconds = seconds, At = Time.unscaledTime };
            if (!pressing && Engaged && (town || scene)) { if (!welcomeOpen || !msg.StartsWith("Достроено: ")) news.Add(item); return; }   // step U1254
            if (!pressing && Engaged && shown.Self && Time.unscaledTime < toastUntil) { if (Time.unscaledTime < toastFrom + News.LEAST) news.Add(shown); Say(item); return; }      // what the game says does not wait for the news that was on the screen when it began
            if ((stageOpen || helloOpen || remindOpen || dayShow || artOn) && Rig.Walk == null || Shown) { news.Add(item); return; }   // step U713; a sheet that waits for the end of a walk holds nothing back
            if (welcomeOpen && !welcomeSays && Rig.Walk == null) { if (!msg.StartsWith("Достроено: ")) news.Add(item); return; }   // step U710: the sheet itself tells what has been built; the rest after it
            if (!pressing && !bad && Still) { if (!scene) news.Add(item); return; }   // step U922
            if (!pressing && (Later || scene && news.OwnWaits)) { news.Add(item); return; }   // step U718
            Say(item);
        }
        // step U1254: what the settlement tells by itself (a building is ready, a letter, a wish) waits while the player is in a game or looks into a place, and comes afterwards
        bool town; void Told(string msg, bool bad, float seconds = 2.3f) { bool was = town; town = true; try { Toast(msg, bad, seconds); } finally { town = was; } }
        bool Engaged => seekOn || artOn || View.Land.ArtRevision >= 455 && Rig.Walk != null && (yard != null || lookedIn != null || scope != null || Bakes || afar != null);
        bool Outlooks => scope != null || afar != null || yard is Cruiseview || yard is Skyview || yard is Castview || yard is Aboardview || yard is Campview || yard is Teaview;      // from there the valley is looked at: an animal seen is told at once
        News.Item shown; void Say(News.Item item)
        {
            shown = item;
            string msg = item.Text; bool bad = item.Bad; toastMsg = msg; toastBad = bad; toastFrom = Time.unscaledTime; toastUntil = toastFrom + item.Seconds; toastTells = pressing || !item.Scene; Hear(msg, bad);
            if (bad) SoundView.Now?.Sounds.Bad();   // step U628
        }

        // step U848: with «Крупный вид» the interface takes the room that a wide phone has beside it. Until the player has chosen, the size of the letters in the hand decides
        const string LARGE = "TerraMir.Large"; static int large = -1;
        static bool Large
        {
            get { if (large < 0) large = PlayerPrefs.GetInt(LARGE, Sizes.Small(Sizes.Unit(IslandQuality.Safe.width, IslandQuality.Safe.height, false) / IslandQuality.Sharpness, Screen.dpi) ? 1 : 0); return large == 1; }
            set { large = value ? 1 : 0; PlayerPrefs.SetInt(LARGE, large); PlayerPrefs.Save(); }
        }
        static float U => Sizes.Unit(IslandQuality.Safe.width, IslandQuality.Safe.height, Large);

        void SetEarth(bool on)
        {
            if (on == earthMode) return;
            bool drop = Works.Op != null && Works.Op.Cells.Count > 0;
            Works.Rollback(); Works.Cancel();
            fingerDown = false;
            earthMode = on;
            if (on) { clearMode = false; SetBuild(false); }
            if (drop) Toast("Изменение земли отменено: его не подтвердили кнопкой «Готово»", false, 2.6f);
        }

        void SetBuild(bool on)
        {
            buildMode = on; if (!on) SeenNew();
            if (!on) { CancelPlace(); SetPath(false); SetBridge(false); SetStair(false); decorKind = null; SetMove(false); }
        }

        void SetPath(bool on)
        {
            if (!on && paths != null) paths.End();
            pathMode = on; if (on && paths != null) { laneRub = false; laneFrom = paths.Changed; }
            if (on) { buildTab = BuildTab.Paths; CancelPlace(); SetBridge(false); SetStair(false); decorKind = null; SetMove(false); }
        }

        void SetBridge(bool on)
        {
            bridgeMode = on; brStroke = false;
            CancelBridge();
            if (on) { buildTab = BuildTab.Paths; CancelPlace(); SetPath(false); SetStair(false); decorKind = null; SetMove(false); }
        }

        void SetStair(bool on)
        {
            stairMode = on; stStroke = false;
            CancelStair();
            if (on) { buildTab = BuildTab.Paths; CancelPlace(); SetPath(false); SetBridge(false); decorKind = null; SetMove(false); }
        }

        // tool.build = 'move' (step U43): a decoration under the finger follows it to a new cell
        void SetMove(bool on)
        {
            if (!on) View.Decor.Drop(false);
            moveMode = on;
            if (on) { buildTab = BuildTab.Paths; CancelPlace(); SetPath(false); SetBridge(false); SetStair(false); decorKind = null; }
        }

        void CancelStair()
        {
            stOp = null;
            if (sites != null) sites.GhostStairLo = sites.GhostStairHi = -1;
        }

        // toolDown 'stair'
        void StairDown(Vector2 pos)
        {
            if (!PickCell(pos, out int i, out int j)) return; Lit(ref i, ref j);
            CancelStair();
            stAi = i; stAj = j; stStroke = true;
        }

        // toolMove 'stair': stairCheck to the start's neighbour towards the finger, shown green or red
        void StairMove(Vector2 pos)
        {
            if (!stStroke || !PickCell(pos, out int i, out int j)) return;
            var r = View.Stairs.Toward(stAi, stAj, i, j);
            if (r == null) return;
            if (!r.HasCells) { Toast(r.Why, true); return; }
            ShowStair(r);
        }

        void ShowStair(StairCheck r)
        {
            stOp = r;
            if (sites != null) { sites.GhostStairLo = r.Lo; sites.GhostStairHi = r.Hi; sites.GhostStairOk = r.Ok; }
        }

        void ConfirmStair()
        {
            if (stOp == null) return;
            if (View.Stairs.Build(stOp)) { CancelStair(); SoundView.Now?.Sounds.Set(); View.Discovery.AfterChange(); }
        }

        void CancelBridge()
        {
            brOp = null;
            if (sites != null) sites.GhostBridge = null;
        }

        // toolDown 'bridge': a bridge starts on land
        void BridgeDown(Vector2 pos)
        {
            if (!PickCell(pos, out int i, out int j)) return; Lit(ref i, ref j);
            CancelBridge();
            brAi = i; brAj = j; brStroke = true;
            if (View.Land.Heights[View.Land.Idx(i, j)] < 2) { Toast(Bridges.StartOnLand, true); brStroke = false; }
        }

        // toolMove 'bridge': bridgeCheck from the start to the cell under the finger, shown green or red
        void BridgeMove(Vector2 pos)
        {
            if (!brStroke || !PickCell(pos, out int i, out int j)) return;
            var r = View.Bridges.Check(brAi, brAj, i, j);
            if (r.Br == null) { if (brOp != null) CancelBridge(); return; }
            ShowBridge(r);
        }

        void ShowBridge(BridgeCheck r)
        {
            brOp = r;
            if (sites != null) { sites.GhostBridge = r.Br; sites.GhostBridgeOk = r.Ok; }
        }

        void ConfirmBridge()
        {
            if (brOp == null) return;
            if (View.Bridges.Build(brOp)) { CancelBridge(); SoundView.Now?.Sounds.Set(); View.Discovery.AfterChange(); }
        }

        static string Side(string kind) => Construction.Big(kind) ? "4×4" : "2×2";   // step U671

        void CancelPlace()
        {
            placeKind = null; placeMove = null; placeWork = null;
            if (sites != null) { sites.GhostKind = null; sites.GhostOf = null; }
        }

        // baySuggest(kind): choose a building, put its outline on a free place near the hall and look there
        void ChooseKind(string kind)
        {
            string why = View.Sites.LockReason(kind);
            if (why.Length > 0) { Toast(why, true); return; }
            SetPath(false); SetBridge(false); SetStair(false); decorKind = null; SetMove(false);
            buildTab = TabFor(kind);
            placeKind = kind;
            if (View.Sites.SuggestSpot(kind, View.Covered(Rig.yaw, Rig.pitch, kind), out int si, out int sj))
            {
                SetHouse(si + 1, sj + 1);
                Lay(si + 1, sj + 1, Mathf.Min(Rig.dist, 26));
            }
            else
            {
                if (sites != null) sites.GhostKind = null; if (Ready(kind, 26)) return;
                Toast("Выберите ровное место "+Side(kind)+". Если тесно, расчистите деревья или расширьте берег.", false, 5.5f);
            }
        }

        // nextStep122(): the card does the chapter's next step. A site being built: show it and its panel. The
        // shore: the earth tool with a first stroke already made (earthDemo). A building: choose it as in the menu.
        void NextStep()
        {
            var info = Guide.Phase(Works, View.Sites);
            string k = info[3];
            var waiting = Guide.Waiting(View.Sites, k);
            if (waiting != null)
            {
                SetEarth(false); clearMode = false; SetBuild(false);
                selB = waiting;
                Rig.FlyTo(waiting.I + 1, waiting.J + 1, 23);
                return;
            }
            if (k == "earth")
            {
                clearMode = false; SetBuild(false); selB = null;
                SetEarth(true);
                if (Guide.EarthDemo(View.Land, View.Lands, Works, out double ax, out double az, out double bx, out double bz))
                {
                    Works.Demo(Guide.CellAt(View.Land, bx, bz));
                    Lay((float)ax, (float)az, Mathf.Min(Rig.dist, 24));
                }
                else
                {
                    Works.Rollback(); Works.Cancel(); Works.Mode = EarthMode.Extend;   // showGoal(0)
                    Rig.FlyTo(Guide.HallI + 1, Guide.HallJ + 1, Mathf.Min(Rig.dist, 24));
                }
                return;
            }
            if (k == "house" || k == "lumber" || k == "gather" || k == "pier" || IslandCampaign.Venue(k) != null)
            {
                SetEarth(false); clearMode = false; selB = null;
                SetBuild(true);
                ChooseKind(k);
                return;
            }
            if (k == "archipelago" || k == "stonecircle")
            {
                selectedWonder = k == "stonecircle" ? 0 : -1;
                OpenCampaign(2);
                return;
            }
            if (k == "sail") { Sail(); return; }
            if (k == "port" || k == "boat")
            {
                // bayAction: «Показать лодку» flies to the boat, «Показать причал» / «Показать гавань» to the pier
                SetEarth(false); clearMode = false; SetBuild(false); selB = null;
                if (k == "boat")
                {
                    View.Folk.Bay.Pose(out double x, out double z, out _);
                    Rig.FlyTo((float)(x + TerraMath.Wdx(x, z)), (float)(z + TerraMath.Wdz(x, z)), 22);
                }
                else
                {
                    var p = View.Folk.Bay.Port();
                    if (p != null) Rig.FlyTo(p.I + 1, p.J + 1, 22);
                }
                return;
            }
            if (k == "office") { View.Folk.Bay.StartOffice(); return; }
            if (k == "journal") { if (Onward.Over(View.Sites) && View.Onward.Now != Onward.What.None) DoOnward(); else OpenJournal(); return; }
            if (k == "campaign") { OpenCampaign(View.Voyage.Exploring ? 2 : 0); return; }   // step U478
            Toast(info[0] + ": эта часть появится в следующих циклах переноса", false, 3.5f);
        }

        // step U702: the line under the card
        void DoMeanwhile()
        {
            var m = View.Meanwhile; var what = m.Now; SetEarth(false); clearMode = false; SetBuild(false); selB = null;
            if (what == Meanwhile.What.Wonder) { selectedWonder = m.K; OpenCampaign(2); }
            else if (what == Meanwhile.What.Place) ToPlace(m.K);
            else if (what == Meanwhile.What.Build || what == Meanwhile.What.Trade) { SetBuild(true); ChooseKind(m.Kind); }
            else if (what == Meanwhile.What.Goal) ShowGoal(m.K);
            else if (what == Meanwhile.What.Wish) ShowWish();
            else if (what == Meanwhile.What.Deed) ShowDeed(m.Way);
            else if (what == Meanwhile.What.Letter) OpenLetters();      // step U896
            else if (what == Meanwhile.What.Party) ShowFeast(View.FeastNow);      // step U1214
            else if (what == Meanwhile.What.Play) PlayAt((Amusements.Do)m.K, m.At);      // step U1236
            else if (what == Meanwhile.What.Peek) LookIn(m.At);      // step U1199
            else if (what == Meanwhile.What.Sight) GoSee(View.Notebook, m.K);
            else if (what == Meanwhile.What.Fell) { if (m.Fell()) { Toast("Жители рубят деревья у ратуши", false); SoundView.Now?.Sounds.Set(); } }      // step U887
            else if (m.At != null) { if (what == Meanwhile.What.Staff) View.Folk.AddWorker(m.At, Construction.MaxW(m.At)); selB = m.At; Rig.FlyTo(selB.I + 1, selB.J + 1, Mathf.Min(Rig.dist, 18)); }
        }

        void OpenJournal() { jGoals = false; jTab = 0; bookOpen = chronOpen = false; jScroll = Vector2.zero; journalOpen = true; jFinds = false; }

        // showGoal(k): «Показать» in the journal takes the camera to the place and picks the mode and tool for the goal
        void ShowGoal(int k)
        {
            journalOpen = false;
            SetEarth(false); clearMode = false; SetBuild(false); selB = null;
            if (k == 0)
            {
                SetEarth(true); Works.Mode = EarthMode.Extend;
                bool demo = Guide.EarthDemo(View.Land, View.Lands, Works, out double ax, out double az, out _, out _);
                Lay(demo ? (float)ax : Guide.HallI + 1, demo ? (float)az : Guide.HallJ + 1, Mathf.Min(Rig.dist, 24));
            }
            else if (k >= 1 && k <= 3) GoalPlace(k == 1 ? "house" : k == 2 ? "lumber" : "gather");
            else if (k == 4)
            {
                SetBuild(true); SetBridge(true);
                Lay(23.5f, 10.5f, 20, .2f);
                Toast("Ведите мост от берега к берегу через пролив. Можно и засыпать мелководье в режиме «Земля»", false, 5.2f);
            }
            else if (k == 5)
            {
                SetBuild(true); SetPath(true);
                Lay(Guide.HallI + 1, Guide.HallJ + 2, Mathf.Min(Rig.dist, 18));
                Toast("Проведите пальцем по земле, например от ратуши к лесорубам", false, 4.2f);
            }
            else if (k == 6) GoalPlace("sawmill");
            else if (k == 7)
            {
                if (PickB(b => b.T == "house" && b.Done && b.Lvl < 2)) Toast("Нажмите «Улучшить» в панели дома", false, 4.2f);
                else Toast("Сначала достройте жилой дом", false, 3.2f);
            }
            else if (k == 8)
            {
                if (PickB(b => b.T != "house" && b.T != "market" && Construction.UpCost(b) != null)) Toast("Нажмите «Улучшить» в панели здания", false, 4.2f);
                else Toast("Улучшать можно лесорубов, собирателей, рыбаков, каменоломню, лесопилку, ферму и склад", false, 5.2f);
            }
            else if (k == 9)
            {
                if (PickB(b => b.Ruin && (b.T == "mill" || b.T == "garden") && !View.Lands.Hidden(View.Land.Idx(b.I, b.J)))) Toast("Нажмите «Восстановить» в панели руин", false, 4.2f);
                else Toast("Руины лежат на островах: сначала откройте путь к ним", false, 4.2f);
            }
            else if (k == 10) GoalPlace("explorer");
            else if (k == 11)
            {
                SetBuild(true); SetBridge(true);
                Lay(35.5f, 10.5f, 22, .2f);
                Toast("Проложите мост через восточный пролив: исследователи сами дойдут и откроют землю", false, 5.2f);
            }
            else if (k == 12)
            {
                if (PickB(b => b.Ruin && b.T == "oldq" && !View.Lands.Hidden(View.Land.Idx(b.I, b.J)))) Toast("Нажмите «Восстановить» в панели каменоломни", false, 4.2f);
                else Toast("Каменоломня стоит на нагорье: сначала откройте землю на востоке", false, 4.2f);
            }
            else if (k == 13)
            {
                SetBuild(true);
                Toast("Уют " + View.Sites.Comfort() + " из " + 2 * View.Sites.ComfortNeed() + ". Ставьте украшения рядом с домами: они в списке «Здания». Мебель делает столярная, ткань ткацкая", false, 6.5f);
            }
            else Toast("Эта цель откроется в следующих циклах переноса", false, 3.5f);
        }

        // how long the prototype shows the toasts of building and restoring
        static float SiteToastTime(string msg, bool bad)
        {
            if (msg == Construction.NoWayText) return 4.2f;
            if (bad) return 2.6f;
            if (msg.StartsWith("Причал готов")) return 3.5f;
            if (msg == Construction.SCHOOL_OPEN) return 6f;          // steps U89–U94: the big buildings' own toasts
            if (msg == Windmill.READY) return 5.2f;
            if (msg == Construction.INN_OPEN) return 6.4f;
            if (msg == Construction.STABLE_OPEN) return 5.6f;
            if (msg == Construction.NHALL_OPEN || msg == Construction.BOATS_OPEN) return 6f;
            if (msg.StartsWith("Мельница снова") || msg.StartsWith("Старая каменоломня снова")) return 4f;
            if (msg.StartsWith("Маяк снова")) return 5f;
            if (msg.StartsWith("Беседка") || msg.StartsWith("Смотровая башня") || msg.StartsWith("Сад ожил")) return 4.5f;
            if (msg.StartsWith("Обсерватория") || msg.Contains(" восстановлен")) return 5.2f;
            return 3.2f;
        }

        // step U703: a strait to be bridged stands above the build menu, not under it; step U835: so do a building's place and the shore; step U856: also where the map is turned
        void Lay(float x, float z, float dist, float share = .1f)
        {
            if (View.Land.ArtRevision >= 455) { float down = dist * share; x += down * Mathf.Sin(Rig.yaw); z += down * Mathf.Cos(Rig.yaw); }
            Rig.FlyTo(x, z, dist);
        }

        // pickB(fn): open the panel of the first building that fits and look at it
        bool PickB(System.Predicate<Building> fn)
        {
            var b = View.Sites.List.Find(fn);
            if (b == null) return false;
            selB = b;
            Rig.FlyTo(b.I + 1, b.J + 1, Mathf.Min(Rig.dist, 18));
            return true;
        }

        // showGoal's place(kind): choose the building and put its outline on a suggested place
        // showWish(): flies to the building and takes up the tool the wish needs (step U644)
        void ShowWish()
        {
            var w = View.Wishes.Now; if (w == null) return;
            journalOpen = false; SetEarth(false); clearMode = false; SetBuild(false); selB = null;
            if (w.bt != "") Rig.FlyTo(w.i + 1, w.j + 1, Mathf.Min(Rig.dist, 18));
            if (w.dk != "")
            {
                SetBuild(true); CancelPlace(); SetPath(false); SetBridge(false); SetStair(false); SetMove(false); buildTab = BuildTab.Paths;
                decorKind = w.dk;
                Toast("Выбрано: " + View.Decor.Kinds[w.dk].name + ". " + (w.ty == "jetty" ? "Нажмите на низкий берег у самой воды рядом с отмеченным зданием" : w.ty == "shore" ? "Нажмите на свободное место у самой воды"
                      : "Нажмите на свободное место рядом с отмеченным зданием"), false, 5.2f);
            }
            else if (w.ty == "path") { SetBuild(true); SetPath(true); Toast("Проведите пальцем дорожку вплотную к отмеченному зданию", false, 4.8f); }
            else
            {
                SetEarth(true); Works.Mode = w.ty == "pond" ? EarthMode.Lower : EarthMode.Raise;
                Toast(w.ty == "pond" ? "Опустите землю рядом с домом до воды: нужно 3 клетки" : "Поднимите землю рядом с ратушей: нужно 3 клетки", false, 5.2f);
            }
        }

        void GoalPlace(string kind, int land = -1)      // land: the one to build on (step U858), or anywhere
        {
            var d = Construction.Kinds[kind];
            string why = View.Sites.LockReason(kind);
            SetBuild(true);
            if (why.Length > 0) { Toast(d.Name + ": " + char.ToLower(why[0]) + why.Substring(1), false, 4.2f); return; }
            SetPath(false); SetBridge(false); SetStair(false); decorKind = null; SetMove(false);
            buildTab = TabFor(kind);
            placeKind = kind;
            int si, sj; bool sp = land > 0 ? View.Sites.SuggestOn(land, kind, out si, out sj) : View.Sites.SuggestSpot(kind, View.Covered(Rig.yaw, Rig.pitch, kind), out si, out sj);
            if (sp) { SetHouse(si + 1, sj + 1); Lay(si + 1, sj + 1, Mathf.Min(Rig.dist, 20)); }
            else { if (sites != null) sites.GhostKind = null; if (land <= 0 && Ready(kind, 20)) return; }
            Toast(sp ? "Выбрано: " + d.Name + (land > 0 ? ". Земля: " + Voyage.LANDS[land].Name : ". Нажмите на свободное ровное место")
                     : "Выбрано: " + d.Name + ". Ровного свободного места "+Side(kind)+" сейчас нет: выровняйте землю или расчистите место", false, sp ? 4.2f : 6f);
        }

        // step U885: no free level place is left near the hall; the outline goes where the residents have the least to do for one
        bool Ready(string kind, float near)
        {
            var p = View.Groundwork?.Suggest(kind, placeMove); if (p == null) return false; SetHouse(p.I + 1, p.J + 1); Lay(p.I + 1, p.J + 1, Mathf.Min(Rig.dist, near));
            Toast("Свободной площадки рядом нет. Здесь её подготовят жители", false, 5); return true;
        }

        // baySail(): set off for the fishers' cape, or mend their boardwalk there; without a pier, choose one
        void Sail()
        {
            string r = View.Folk.Bay.Sail();
            if (r == "pier") { SetEarth(false); clearMode = false; selB = null; SetBuild(true); ChooseKind("pier"); }
            else if (r == "sail") { selB = null; Rig.FlyTo(23, 16, 35); }
        }

        // setHouse(p): the outline's corner under the finger, and whether the place fits
        void SetHouse(double x, double z)
        {
            var land = View.Land;
            placeI = Mathf.Clamp((int)System.Math.Round(x - 1, System.MidpointRounding.AwayFromZero), 1, land.W - 3);
            placeJ = Mathf.Clamp((int)System.Math.Round(z - 1, System.MidpointRounding.AwayFromZero), 1, land.H - 3);
            placeWhy = placeMove != null ? View.Sites.MoveCheck(placeMove, placeI, placeJ) : View.Sites.PlaceCheck(placeI, placeJ, placeKind);
            placeWork = placeWhy.Length > 0 ? View.Groundwork?.Of(placeKind, placeI, placeJ, placeMove) : null;
            if (sites != null) { sites.GhostOf = placeMove; sites.GhostKind = placeKind; sites.GhostI = placeI; sites.GhostJ = placeJ; sites.GhostOk = placeWhy.Length == 0 || placeWork != null; }
        }

        bool Placing => buildMode && placeKind != null;

        void PlaceAt(Vector2 screen)
        {
            if (View.Pick(cam.ScreenPointToRay(screen), out double gx, out double gz)) SetHouse(gx, gz);
        }

        void ConfirmPlace()
        {
            if (placeWork != null)
            {
                bool move = placeMove != null; movedNow = null; if (!View.Groundwork.Order(placeWork)) return;
                CancelPlace(); SoundView.Now?.Sounds.Set(); if (move) { SetBuild(false); selB = movedNow; if (movedNow != null) { View.Discovery.AfterChange(); View.SaveNow(); } } else Laid(); return;
            }
            if (placeWhy.Length > 0) { Toast(placeWhy, true); return; }
            if (placeMove != null) { MoveThere(); return; }      // step U847
            if (View.Sites.Place(placeI, placeJ, placeKind) != null) { CancelPlace(); SoundView.Now?.Sounds.Set(); View.Discovery.AfterChange(); Laid(); }
        }

        // step U1089: the cards of the houses came back over the site that had just been laid out; now it is seen, with its dust, its sign and the builders on their way
        void Laid() { if (View.Sites.Campaign.Active) SetBuild(false); }

        // the later toasts whose time has come; a queued one waits until the find before it has been read
        void LaterToasts()
        {
            float now = Time.unscaledTime;
            for (int k = 0; k < later.Count;)
            {
                var q = later[k];
                if (now < q.At) { k++; continue; }
                later.RemoveAt(k);
                if (q.Queued) findQ.Enqueue(new KeyValuePair<string, float>(q.Msg, q.Secs)); else Told(q.Msg, false, q.Secs);
            }
            if (findQ.Count > 0 && now >= findFree)
            {
                var f = findQ.Dequeue();
                Told(f.Key, false, f.Value); findFree = now + f.Value + .25f;
            }
        }

        void Update()
        {
            ScopeStep(); BakeStep(); AfarStep(); LaterToasts(); SayHeld(); finds?.Update(); FreeStep(); DressPicture(); LifePicture();
            FullTillWatch();
            HelloTurn(); LandingTurn(); ShoreTurn(); FeastTurn(); SeekTurn(); DayTurn(); ArtTurn(); TrophyTurn(); StageTurn(); RemindTurn(); UpdatesTurn(); PhotoTurn();                                     // step U646
            if (!eveSaid && Evening.EveSay(EveningView.Eve)) { eveSaid = true; Told(Evening.EveText(View.Land, View.Decor.Lifted), false, 3.8f); }
            pressing = true; try { BackKey(); Fingers(); } finally { pressing = false; }   // steps U647, U718
        }

        void Fingers()
        {
            Rig.PanEnabled = !earthMode && !(Placing && placeHeld) && !pathMode && !bridgeMode && !stairMode && View.Decor.Lifted < 0;
            int tc = Input.touchCount;
            Vector2 held = default; bool holding = false;
            if (tc >= 2)
            {
                if (fingerDown) { Works.Rollback(); paths.End(); brStroke = stStroke = false; View.Decor.Drop(false); fingerDown = placeHeld = false; }
                locked = true;
            }
            else if (tc == 1)
            {
                var t = Input.GetTouch(0);
                held = t.position; holding = t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled;
                if (t.phase == TouchPhase.Began) Down(t.position);
                else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) Move(t.position);
                else if (t.phase == TouchPhase.Ended) Up(true, t.position);
                else if (t.phase == TouchPhase.Canceled) Up(false, t.position);
            }
            else if (Input.touchSupported)
            {
                locked = false;   // every finger is up
                if (fingerDown) Up(false, downAt);
            }
            else
            {
                if (locked && !Input.GetMouseButton(0)) locked = false;
                Vector2 mp = Input.mousePosition;
                if (Input.GetMouseButtonDown(0)) Down(mp);
                else if (Input.GetMouseButton(0)) Move(mp);
                if (Input.GetMouseButtonUp(0)) Up(true, mp);
                held = mp; holding = Input.GetMouseButton(0);
            }
            if ((View.Decor.Lifted >= 0 || Placing && placeHeld) && fingerDown && !locked) DragEdge(Time.unscaledDeltaTime);
            Rig.PanEnabled = !earthMode && !(Placing && placeHeld) && !pathMode && !bridgeMode && !stairMode && View.Decor.Lifted < 0;
            // the arrow buttons turn the camera while they are held
            Vector2 g = new Vector2(held.x, Screen.height - held.y);
            Rig.Spin = holding && rotL.Contains(g) ? 1 : holding && rotR.Contains(g) ? -1 : 0;
        }

        void Down(Vector2 pos)
        {
            if (OverUI(pos)) return;
            fingerDown = true; downAt = pos; moved = Rig.Rolling ? 99 : 0;   // step U689: a touch that stops the map is no tap on what is under it
            if (Placing && !locked) { PlaceHold(pos); return; }      // step U849
            if (pathMode && !locked) { LanePen(); if (PickCell(pos, out int pi, out int pj)) paths.Begin(pi, pj); return; }
            if (bridgeMode && !locked) { BridgeDown(pos); return; }
            if (stairMode && !locked) { StairDown(pos); return; }
            if (moveMode && !locked && DragStart(pos)) return;   // step U43
            if (carry >= 0 && !locked && !earthMode && Carry(pos)) return;   // step U722
            PressSight(pos);   // step U721
            if (!earthMode || locked) return;
            Works.SaveCheckpoint();
            if (PickCell(pos, out int i, out int j)) Works.BeginStroke(View.Land.Idx(i, j));
        }

        void Move(Vector2 pos)
        {
            if (!fingerDown || locked) return;
            moved = Mathf.Max(moved, (pos - downAt).magnitude / U);
            if (View.Decor.Lifted >= 0) { DragMove(pos); return; }
            if (Placing) { if (placeHeld) PlaceDrag(pos); return; }
            if (pathMode) { if (PickCell(pos, out int pi, out int pj)) paths.Move(pi, pj, moved); return; }
            if (bridgeMode) { BridgeMove(pos); return; }
            if (stairMode) { StairMove(pos); return; }
            if (!earthMode) return;
            if (PickCell(pos, out int i, out int j)) Works.MoveStroke(i, j, moved);
        }

        void Up(bool normal, Vector2 pos)
        {
            if (!fingerDown) return;
            fingerDown = false;
            if (locked) return;
            if (Placing) { if (!placeHeld && normal && moved < 9) PlaceAt(pos); placeHeld = false; return; }
            if (pathMode) { paths.End(); return; }
            if (bridgeMode)
            {
                if (normal && brStroke && brOp == null && !(moved < 9 && TapBridge())) Toast(Bridges.DragHint, false);
                brStroke = false;
                return;
            }
            if (stairMode)
            {
                if (normal && stStroke && stOp == null && !(moved < 9 && TapStair())) Toast(Stairs.DragHint, false);
                stStroke = false;
                return;
            }
            if (View.Decor.Lifted >= 0) { Dropped(normal); return; }   // dragEnd (step U43)
            if (moveMode) { if (normal && moved < 9) Toast(View.Decor.AnyPlaced() ? Decor.MOVE_TAP : Decor.MOVE_NONE, false); return; }
            if (clearMode) { if (normal && moved < 9) ClearAt(pos); return; }   // a tap, not a drag of the camera
            if (buildMode && decorKind != null) { if (normal && moved < 9) DecorAt(pos); return; }   // step U42
            if (View.Photo) { if (normal && moved < 9) { if (snapHid) SnapBar(true); else if (!snapBar) SetPhoto(false); } return; }   // step U646
            if (landing > 0) { if (normal && moved < 9) EndLanding(); return; }      // step U1203
            if (shoreK > 0) { if (normal && moved < 9) SkipShore(); return; }      // step U1205
            if (seekOn) { if (normal && moved < 9) SeekTap(pos); return; }      // step U1278
            if (feastOn) { if (normal && moved < 9) EndFeast(); return; }      // step U1209
            if (Rig.Walk != null) { if (normal && moved < 9) TapStroll(pos); return; }      // steps U875, U877
            if (!earthMode && !buildMode) { if (normal && moved < 9) SelectAt(pos); return; }
            if (!earthMode) return;
            if (normal) Works.EndStroke(); else Works.Rollback();
        }

        // clearAt(sx,sy): the nearest object on the screen within 40 dp; a building nearer than any object is
        // the tap's target instead (it cannot be taken down in a new game)
        void ClearAt(Vector2 screen)
        {
            float max = (float)Clearing.MaxDp * U;
            int best = -1; float bd = max * max;
            Clearing.ObjectPoints(View.Land, View.Lands, (c, x, y, z) =>
            {
                var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z));
                if (p.z <= 0) return;
                float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y);
                if (d < bd) { bd = d; best = c; }
            });
            float dObj = best >= 0 ? bd : float.MaxValue;
            demolishB = null;   // a new tap drops the question (cancelOp)
            {
                int kb = -1; float bb = max * max;
                Clearing.BuildingPoints(View.Land, View.Lands, View.Sites.List, (q, x, y, z) =>
                {
                    var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z));
                    if (p.z <= 0) return;
                    float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y);
                    if (d < bb) { bb = d; kb = q; }
                });
                if (kb >= 0 && bb < dObj) { DemolishAsk(View.Sites.List[kb]); return; }
            }
            if (best < 0) { Toast("Здесь нечего убирать", false); return; }
            if (View.Land.Obj[best] >= 10 && View.Decor.Remove(best)) return;   // a decoration: away, with its wood and stone (step U42)
            View.Folk.ToggleMark(best);
        }

        // decorAt(sx,sy): the chosen decoration on the cell under the finger; the first one brings the move tool's tip
        void DecorAt(Vector2 screen)
        {
            if (!PickCell(screen, out int i, out int j)) return;
            string k = decorKind; if (Decor.Shore(View.Decor.Kinds[k].t)) Lit(ref i, ref j);      // step U851: the shore is narrow
            if (!View.Decor.Place(View.Land.Idx(i, j), k)) return;
            if (View.Decor.Kinds[k].rare && View.Decor.Rare(k) <= 0) SetMove(true);   // decorPay: the last one from the store, then the move tool
            if (!tipMove) { tipMove = true; Toast(Decor.MOVE_TIP, false, 3.6f); }
        }

        // dragStart(sx,sy): the nearest decoration on the screen within 44 dp is lifted; it keeps its offset from the finger
        bool DragStart(Vector2 screen)
        {
            float max = 44 * U;
            int best = -1; float bd = max * max;
            View.Decor.Points((c, x, y, z) =>
            {
                var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z));
                if (p.z <= 0) return;
                float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y);
                if (d < bd) { bd = d; best = c; }
            });
            if (best < 0 || !View.Decor.Lift(best)) return false;
            int bi = best % View.Land.W, bj = best / View.Land.W;
            double cx = bi + .5, cz = bj + .5;
            var v = cam.WorldToScreenPoint(LandView.ToWorld(cx + TerraMath.Wdx(cx, cz), View.Land.CurY[best] + .05, cz + TerraMath.Wdz(cx, cz)));
            dragOff = new Vector2(v.x - screen.x, v.y - screen.y); dragAt = screen;
            return true;
        }

        // dragMove(sx,sy): the cell under the decoration's point; on a touch screen it rides up to 30 dp above the finger
        void DragMove(Vector2 pos)
        {
            dragAt = pos;
            float lift = Input.touchCount > 0 ? Mathf.Min(moved, 30) * U : 0;
            if (PickCell(pos + dragOff + new Vector2(0, lift), out int i, out int j)) View.Decor.Hover(View.Land.Idx(i, j));
        }

        // dragEdge(dt): a finger within 46 dp of the screen's edge moves the camera that way
        void DragEdge(float dt)
        {
            float m = 46 * U;
            int dx = dragAt.x < m ? -1 : dragAt.x > Screen.width - m ? 1 : 0;
            int dy = dragAt.y > Screen.height - m ? -1 : dragAt.y < m ? 1 : 0;   // the prototype's y grows downward
            if (dx == 0 && dy == 0) return;
            var mid = new Vector2(Screen.width * .5f, Screen.height * .5f);
            if (!Rig.GroundAt(mid, out var g0) || !Rig.GroundAt(mid + new Vector2(dx * 60 * U, -dy * 60 * U), out var g1)) return;
            Rig.tx += (g1.x - g0.x) * dt * 2.2f; Rig.tz += (g1.y - g0.y) * dt * 2.2f;
            Rig.Apply();
            if (placeHeld) PlaceDrag(dragAt); else DragMove(dragAt);
        }

        // demolishAsk(k): the hall and the old places stay; any other building gets the confirm bar (step U27)
        void DemolishAsk(Building b)
        {
            string why = Construction.DemolishRefusal(b);
            if (why.Length > 0) { Toast(why, true); return; }
            demolishB = b;
        }

        // selectAt(sx,sy): the building nearest to the finger within 46 dp, or nothing (closes the panel)
        void SelectAt(Vector2 screen)
        {
            if (View.FallingStars.Tap(screen.x / U, (Screen.height - screen.y) / U, Screen.width / U, Screen.height / U)) { SoundView.Now?.Sounds.Wish(); return; }   // a wish (step U626)
            if (ShipNear(screen)) { selB = null; shipOpen = true; return; }   // the waiting trade ship (step U91)
            if (PickCell(screen, out int i, out int j))
            {
                int cell = View.Land.Idx(i,j);
                int old = Old != null ? Old.At(cell) : -1; if (old >= 0 && Old.Open(old)) { SoundView.Now?.Sounds.Tap(); ToPlace(old); return; }   // step U841
                int wonder=IslandCampaign.WonderAt(i,j);
                if(wonder>=0 && !View.Lands.Hidden(cell))
                { selectedWonder=wonder; selB=null; OpenCampaign(2); return; }
                if (View.Land.NeighbourAt(cell) && !View.Lands.Hidden(cell))
                {
                    selB = null;
                    shipOpen = false;
                    Toast(View.Land.NeighbourName(cell) + " · соседнее поселение", false, 3f);
                    return;
                }
            }
            float max = (float)Clearing.SelectDp * U;
            int kb = -1; float bb = max * max;
            Clearing.BuildingPoints(View.Land, View.Lands, View.Sites.List, (q, x, y, z) =>
            {
                var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z));
                if (p.z <= 0) return;
                float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y);
                if (d < bb) { bb = d; kb = q; }
            });
            // a resident within 24 dp, then a dog, then a child: the nearer of them and the building (step U645)
            float On(double x, double y, double z)
            {
                var p = cam.WorldToScreenPoint(LandView.ToWorld(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z)));
                return p.z <= 0 ? float.MaxValue : (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y);
            }
            float near = 24 * U * 24 * U, fd = near, dd = near, cd = near; Folk.Person who = null; Dog dog = null; Kids.Kid kid = null;
            foreach (var f in View.Folk.People) if (!f.Away && !View.Lands.Hidden(View.Folk.CellOf(f))) { float d = On(f.X + f.DX, (f.Set ? f.Y : View.Land.StandY(f.X, f.Z)) + .22, f.Z + f.DZ); if (d < fd) { fd = d; who = f; } }
            if (who == null)
            {
                foreach (var q in View.Dogs.List) if (q.C >= 0 && q.Ok && q.Grow > .5 && !View.Lands.Hidden(q.C)) { float d = On(q.X, q.Y + .15, q.Z); if (d < dd) { dd = d; dog = q; } }
                if (dog != null && (kb < 0 || dd < bb) && View.Touch == null) { SoundView.Now?.Sounds.Tap(); selB = null; Toast(View.Doings.Of(dog), false, 3.6f); return; }
                foreach (var q in View.Kids.List) if (q.B != null && q.Ok && q.Grow > .5) { float d = On(q.X, q.Y + .15, q.Z); if (d < cd) { cd = d; kid = q; } }
                if (kid != null && (kb < 0 || cd < bb) && View.Land.ArtRevision >= 455) { SoundView.Now?.Sounds.Tap(); selB = null; View.Picked = null; View.PickedKid = kid; rcardNext = 0; AnswerView.Now?.Greet(kid.K, true); return; }   // step U716
                if (kid != null && (kb < 0 || cd < bb)) { SoundView.Now?.Sounds.Tap(); selB = null; Toast(View.Doings.Of(kid), false, 4.2f); return; }
            }
            if (who != null && (kb < 0 || fd <= 14 * U * 14 * U && fd <= bb)) { SoundView.Now?.Sounds.Tap(); selB = null; View.Picked = who; pickT = 0; AnswerView.Now?.Greet(View.Folk.People.IndexOf(who), false); return; }
            View.Picked = null; View.PickedKid = null; Rig.FollowOn(null);
            if (SandTap(screen, kb < 0 ? float.MaxValue : bb)) return;      // step U1286
            if (View.Touch != null && (kb < 0 || bb > 12 * U * 12 * U)) { int pc = PlaceNear(screen, out float pd); if (pd > bb) pc = -1; TapSight(kb >= 0 && pc < 0 ? View.Sites.List[kb] : null, pc, screen); return; }   // steps U721, U722: SightPanel, PlacePanel
            selB = kb >= 0 ? View.Sites.List[kb] : null;
        }

        // the panel of a resident: the name, what it is doing now, «Следить» (step U645)
        float pickT; string pickInfo = "";
        void DrawPicked(float u, float left, float right, float gap, ref float above)
        {
            var f = View.Picked; if (f == null) { if (Rig.Follow != null) Rig.FollowOn(null); return; }
            int k = View.Folk.People.IndexOf(f);
            if (k < 0 || selB != null || earthMode || clearMode || buildMode) { View.Picked = null; if (Rig.Follow != null) Rig.FollowOn(null); return; }
            if (Rig.Follow != null && Rig.Follow != f) Rig.FollowOn(null);
            if (Time.unscaledTime >= pickT) { pickT = Time.unscaledTime + .4f; pickInfo = View.Doings.Of(f); }
            string act = Rig.Follow == f ? "Не следить" : "Следить";
            float bw = Mathf.Min(right - left, 620 * u), ub = W("Не следить"), cb = 40 * u, tw = bw - ub - cb - 5 * gap;
            float bh = Mathf.Max(52 * u, 30 * u + label.CalcHeight(new GUIContent(pickInfo), tw)), by = above - bh, cy = by + (bh - 40 * u) * .5f;
            var bar = new Rect(left, by, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box);
            labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(left + gap, by + 4 * u, tw, 22 * u), Folk.Name(k), titleStyle);
            GUI.Label(new Rect(left + gap, by + 24 * u, tw, bh - 26 * u), pickInfo, label);
            if (Button(new Rect(left + bw - ub - cb - 2 * gap, cy, ub, 40 * u), act, true)) Rig.FollowOn(Rig.Follow == f ? null : f);
            if (Button(new Rect(left + bw - cb - gap, cy, cb, 40 * u), "×", false)) { View.Picked = null; Rig.FollowOn(null); }
            above = by - gap;
        }

        bool PickCell(Vector2 screen, out int i, out int j)
        {
            i = j = 0;
            if (!View.Pick(cam.ScreenPointToRay(screen), out double gx, out double gz)) return false;
            i = (int)System.Math.Floor(gx); j = (int)System.Math.Floor(gz);
            return View.Land.Inb(i, j);
        }

        bool OverUI(Vector2 screen)
        {
            if(dayShow || artOn || campaignOpen || welcomeOpen || stageOpen || helloOpen || remindOpen || howOpen || moveOpen || dressOpen || lifeOpen || petOpen) return true;
            var p = new Vector2(screen.x, Screen.height - screen.y);
            foreach (var r in uiRects) if (r.Contains(p)) return true;
            return false;
        }

        // ---------- drawing ----------

        void Styles()
        {
            float u = U;
            if (btn != null && styleUnit == u) return;
            styleUnit = u;
            int fs = Mathf.RoundToInt(15 * u);
            Lettering.Dress(); IslandUI.Unit(u); btn = new GUIStyle(GUI.skin.button) { fontSize = fs, wordWrap = false };
            btn.padding = new RectOffset((int)(10 * u), (int)(10 * u), (int)(6 * u), (int)(6 * u));
            btnOn = new GUIStyle(btn) { font = Lettering.Strong, fontStyle = Lettering.Fat };
            btnOn.normal.textColor = btnOn.hover.textColor = new Color(1f, .85f, .4f);
            box = new GUIStyle(GUI.skin.box);
            label = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(15 * u), wordWrap = true };
            label.normal.textColor = IslandUI.Ink;
            labelBold = new GUIStyle(label) { fontSize = fs, font = Lettering.Strong, fontStyle = Lettering.Fat, wordWrap = false };
            hintStyle = new GUIStyle(label);                                   // step U671: on a plate of its own
            hintStyle.padding = new RectOffset((int)(10 * u), (int)(10 * u), (int)(6 * u), (int)(6 * u));
            toastStyle = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(15 * u), wordWrap = true, alignment = TextAnchor.MiddleCenter };
            toastStyle.padding = new RectOffset((int)(12 * u), (int)(12 * u), (int)(8 * u), (int)(8 * u));
            taskStyle = new GUIStyle(btn) { wordWrap = true, alignment = TextAnchor.MiddleLeft, richText = true, font = Lettering.Strong, fontStyle = Lettering.Fat };   // #taskBtn
            headStyle = Lettering.Head(label, Mathf.RoundToInt(16 * u));    // .lh
            titleStyle = Lettering.Head(labelBold, Mathf.RoundToInt(17.5f * u));   // step U826: the names of panels
            titleBeside = new GUIStyle(titleStyle) { alignment = TextAnchor.MiddleLeft };    // beside a button
            rowDone = new GUIStyle(label);                                      // .goal.done
            rowDone.normal.textColor = new Color(.38f, .48f, .43f);
            rowCur = new GUIStyle(label) { font = Lettering.Strong, fontStyle = Lettering.Fat };       // .goal.cur
            rowCur.normal.textColor = new Color(.12f, .40f, .38f);
            IslandUI.Style(btn); IslandUI.Style(btnOn, true); IslandUI.Sheet(box); IslandUI.Rails(u); IslandUI.Bar(trough = new GUIStyle(), 0); IslandUI.Bar(filled = new GUIStyle(), 1); IslandUI.Bar(whole = new GUIStyle(), 2); IslandUI.Rim(rim = new GUIStyle());
            IslandUI.Card(hintStyle); IslandUI.Note(toastStyle); IslandUI.Style(taskStyle);
            toastBadStyle = new GUIStyle(toastStyle); IslandUI.Alarm(toastBadStyle); toastWithEye = new GUIStyle(toastStyle); toastWithEye.padding.right = (int)(50 * u);
            countStyle = new GUIStyle(label) { alignment = TextAnchor.UpperRight, wordWrap = false };
            cardTime = new GUIStyle(label) { alignment = TextAnchor.UpperCenter, fontSize = Mathf.RoundToInt(12.5f * u) }; cardStyle = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, richText = true }; cardName = new GUIStyle(label) { alignment = TextAnchor.UpperCenter, font = Lettering.Strong, fontStyle = Lettering.Fat, fontSize = Mathf.RoundToInt(14 * u) }; cardWhy = new GUIStyle(label) { alignment = TextAnchor.UpperCenter, fontSize = Mathf.RoundToInt(13 * u) }; cardWhy.normal.textColor = new Color(.373f, .478f, .439f);   // step U671: the words of a building's card
            sideStyle = new GUIStyle(label) { alignment = TextAnchor.MiddleRight, wordWrap = false };   // .item .c
        }

        readonly Dictionary<string, float> wide = new Dictionary<string, float>(); float wideU;   // step U675: each text is measured once
        float W(string text)
        {
            if (wideU != U || wide.Count > 300) { wide.Clear(); wideU = U; }
            if (wide.TryGetValue(text, out float w)) return w;
            var t = new GUIContent(text); return wide[text] = Mathf.Max(64 * U, Mathf.Max(btn.CalcSize(t).x, btnOn.CalcSize(t).x) + 4 * U);   // the pressed look is bold
        }

        bool Button(Rect r, string text, bool on = false, bool enabled = true)
        {
            drawn.Add(r);
            bool was = GUI.enabled; GUI.enabled = was && enabled;
            bool hit = GUI.Button(r, text, on ? btnOn : btn);
            GUI.enabled = was; if (hit) SoundView.Now?.Sounds.Tap();   // step U628
            return hit;
        }

        // step U675: the till's button and the next-step card, kept for a quarter of a second
        float tillNext, cardNext, cardU, cardWide; int tillCoins; string tillText = "", whileShows = ""; bool cardAsked, whileOn, tillFull; GUIContent cardText, whileText; Vector2 cardSize, whileSize; float cardRight, cardLow;   // where the card and the line under it end

        static readonly string[] MODES = { "Осмотр", "Земля", "Убрать", "Стройка" }, MODE_GLYPHS = { "look", "land", "clear", "build" }, TOOL_GLYPHS = { "pull", "up", "down" }, TAB_GLYPHS = { "home", "work", "town", "paths" }; string cardShows = "";

        void OnGUI()
        {
            var hears = SoundView.Now?.Sounds; bool up = Event.current.type == EventType.MouseUp && hears != null; int heard = up ? hears.Pressed : 0; if (up) GUI.changed = false;
            pressing = true; try { DrawAll(); } finally { pressing = false; row = 1; Out(); }
            if (up && GUI.changed && hears.Pressed == heard) hears.Tap();      // step U844: every button answers the finger, those too that say nothing themselves
        }
        void DrawAll()
        {
            Styles();
            drawn.Clear(); badgeN = 0; cardBox = default;
            float u = U, pad = 8 * u, gap = 6 * u, h = 40 * u;
            var sa = IslandQuality.Safe;
            float left = sa.xMin + pad, right = sa.xMax - pad, bottom = Screen.height - sa.yMin - pad, top = Screen.height - sa.yMax + pad;

            if (View.Photo) { snapRoom = 0; if (snapBar) DrawSnap(u, left, right, top, bottom); if (snapRoom > 0) DrawToast(u, left, right, top, Sheet.Beside, snapRoom); else DrawToast(u, left, right, top); Finish(); return; }   // step U646; step U842
            if (landing > 0) { DrawLanding(u, left, right, top, bottom); Finish(); return; }   // step U1203
            if (shoreK > 0) { DrawShore(u, left, right, top, bottom); Finish(); return; }   // step U1205
            if (seekOn) { DrawSeek(u, left, right, top, bottom); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }   // step U1278
            if (feastOn) { DrawFeast(u, left, right, top, bottom); Finish(); return; }   // step U1209
            if (Rig.Walk != null) { DrawStroll(u, left, right, top, bottom); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }   // step U875
            if (finaleOpen) { In(Slot.Sheet, "finale", 0, 0, RISE * u); DrawFinale(u, left, right, top, bottom); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }
            if (dayShow) { DrawDaycard(u, left, right, top, bottom); Finish(); return; }   // step U1279
            if (artOn) { DrawArt(u, left, right, top, bottom); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }   // step U1283
            if(View.IsArtPreview) GUI.Label(new Rect(left+280*u,top+8*u,330*u,30*u),"U455 · Осмотр без сохранения",labelBold);
            // top left: build name and the store
            var st = View.Stock;
            if (welcomeOpen) { In(Slot.Sheet, "welcome", 0, 0, RISE * u); DrawWelcome(u,left,right,top,bottom); Out(); DrawToast(u,left,right,top,Sheet.Middle); Finish(); return; }   // step U710
            if (helloOpen) { In(Slot.Sheet, "hello", 0, 0, RISE * u); DrawHello(u,left,right,top,bottom); Finish(); return; }   // step U714
            if (stageOpen) { In(Slot.Sheet, "stage", 0, 0, RISE * u); if (foundK > 0) DrawFound(u, left, right, top, bottom); else DrawStage(u,left,right,top,bottom); Finish(); return; }   // step U713
            if (remindOpen) { In(Slot.Sheet, "remind", 0, 0, RISE * u); DrawRemind(u,left,right,top,bottom); Finish(); return; }   // step U720
            if (campaignOpen) { In(Slot.Sheet, "campaign", 0, 0, RISE * u); DrawCampaign(left,right,top,bottom,u); Out(); DrawToast(u,left,right,top,Sheet.Middle); Finish(); return; }
            if (!Row()) { DrawToast(u, left, right, top); Finish(); return; } Lifts(); DrawBadges(u);   // step U711: under everything else
            bool lively = !View.IsArtPreview && View.Sites.Campaign.Active, boosted = lively && View.Sites.OutputBoosted;
            if (lively && Time.unscaledTime >= tillNext)   // step U467: coins waiting in the leisure tills, one tap to the Досуг tab; step U675: four times a second is enough
            {
                tillNext = Time.unscaledTime + .25f; long nowS = View.Sites.NowSeconds(); tillCoins = View.Sites.Campaign.Waiting(nowS); tillFull = View.Sites.Campaign.FullVenues(nowS) > 0;   // step U472: a full till stops earning
                tillText = Pictured ? (tillFull ? "Касса полна +" : "Касса +") + tillCoins : (tillFull ? "Касса полна  +" : "Касса  +") + tillCoins;
            }
            // step U730: a picture beside the words; step U731: the stores beside the coins. Where the row has no room, the settlement's button is only its number
            string boostText = boosted ? (Pictured ? "×2 · " : "×2 добыча · ") + Construction.LeftText(View.Sites.OutputBoostLeft) : "", folk = "Поселение · " + View.Folk.People.Count; float purseW = 132*u, folkW = 130*u, tillW = lively && tillCoins > 0 ? SideW(tillText) : 0, boostW = boosted ? SideW(boostText) : 0;
            if (Pictured)
            {
                Stores(); purseW = PricesW(APART*u) + 38*u; folkW = SideW(folk); float rest = right - left - purseW - 8*u - (tillW > 0 ? tillW + 8*u : 0) - (boostW > 0 ? boostW + 8*u : 0) - 240*u;
                if (folkW > rest) { folk = Num(View.Folk.People.Count); folkW = SideW(folk); }
                if (Purse(new Rect(left, top, purseW, 42*u), stocksOpen)) { stocksOpen = !stocksOpen; settingsOpen = false; }
            }
            else if (Button(new Rect(left, top, purseW, 42*u), "Монеты  "+st.Coins+"  ▾", stocksOpen)) { stocksOpen = !stocksOpen; settingsOpen = false; }
            float tillX = left + purseW + folkW + 16*u;
            if (Key(new Rect(left+purseW+8*u, top, folkW, 42*u), "people", folk, false, true, false, "Поселение"))
            { OpenCampaign(0); stocksOpen = settingsOpen = false; }
            if (tillW > 0 && Key(new Rect(tillX, top, tillW, 42*u), "coin", tillText))
            { OpenCampaign(1); stocksOpen = settingsOpen = false; }
            if (boosted && Key(new Rect(tillX + (tillW > 0 ? tillW + 8*u : 0), top, boostW, 42*u), "clock", boostText, stocksOpen))   // step U502: the double-output hour shows on the top bar and opens the store sheet
            { stocksOpen = !stocksOpen; settingsOpen = false; }
            float menuW = Pictured ? Mathf.Max(88*u, SideW("Меню")) : 72*u;
            if (Key(new Rect(right-menuW, top, menuW, 42*u), "menu", "Меню", settingsOpen))
            { settingsOpen = !settingsOpen; stocksOpen = shopOpen = false; }
            if (!View.IsArtPreview && View.Sites.Campaign.Active)   // step U509: the amber shop
            {
                string shopText = Pictured ? "Лавка · " + st.Amber : "Лавка · янтарь " + st.Amber; float shopW = SideW(shopText);
                if (Key(new Rect(right-menuW-8*u-shopW, top, shopW, 42*u), "amber", shopText, shopOpen, true, false, "янтарь"))
                { shopOpen = !shopOpen; stocksOpen = settingsOpen = false; }
            }
            else shopOpen = false;
            if (shopOpen)
            {
                drawn.Add(new Rect(0,0,Screen.width,Screen.height));
                float sw = Mathf.Min(460*u,right-left), sh = Mathf.Min(470*u,bottom-top-58*u);
                In(Slot.Sheet, "shop", 0, RISE * u, 0); var sp = new Rect(right-sw,top+50*u,sw,sh); IslandUI.Lay(sp, box);
                float sx=sp.x+18*u, sy0=sp.y+16*u, siw=sw-36*u;
                GUI.Label(new Rect(sx,sy0,siw,30*u),"Лавка купца · янтарь "+st.Amber,titleStyle); sy0+=32*u;
                var town = View.Sites; float rowH = 72*u, inner = siw-20*u;
                float RowOf(string words) => Mathf.Max(rowH, 30*u + label.CalcHeight(new GUIContent(words), inner*.62f)); string Words(AmberGood g) { string why = AmberShop.Why(town,g); return why.Length>0 && !why.StartsWith("не хватает") ? why : g.Desc; }   // step U731: a row is as high as its words
                float shopAll = 4*rowH; foreach (var g in AmberShop.Goods) shopAll += RowOf(Words(g)); if (!st.StarterBought) shopAll += RowOf(AmberShop.StarterText) - rowH;
                var sclip = new Rect(sx,sy0,siw,sp.yMax-52*u-sy0);
                Draw(sclip, ref shopScroll, 0, shopAll);
                shopScroll = GUI.BeginScrollView(sclip,shopScroll,new Rect(0,0,inner,shopAll));
                bool was = GUI.enabled; float shopY = 0;
                bool gift = AmberShop.GiftReady(town);   // step U512: the merchant's daily gift
                GUI.enabled = was && gift;
                if (GUI.Button(new Rect(0,shopY,inner,36*u),gift ? "Подарок купца: +"+AmberShop.GiftAmber+" янтарь" : "Подарок купца · завтра снова",btn) && AmberShop.TakeGift(town))
                { Toast("Подарок купца: янтарь +"+AmberShop.GiftAmber,false); View.SaveNow(); }
                GUI.enabled = was; shopY += 44*u;
                if (!st.StarterBought)   // step U510: the one-time starter pack on top
                {
                    GUI.Label(new Rect(0,shopY,inner,24*u),"Набор новосёла",labelBold);
                    GUI.Label(new Rect(0,shopY+22*u,inner*.62f,RowOf(AmberShop.StarterText)-26*u),AmberShop.StarterText,label);
                    int size = Lettering.Fit(btn, "Тестовая покупка", inner*.36f); bool bought = GUI.Button(new Rect(inner*.64f,shopY+6*u,inner*.36f,40*u),"Тестовая покупка",btn); btn.fontSize = size;
                    if (bought && AmberShop.BuyStarter(town))
                    { Toast("Набор новосёла: янтарь +30, монеты +50, материалы. Оплата появится с магазином приложений",false,3.5f); View.SaveNow(); }
                    shopY += RowOf(AmberShop.StarterText);
                }
                foreach (var g in AmberShop.Goods)
                {
                    string why = AmberShop.Why(town,g); int price = AmberShop.Price(town,g);
                    GUI.Label(new Rect(0,shopY,inner*.62f,24*u),g.Name,labelBold);
                    string words = Words(g); float high = RowOf(words); GUI.Label(new Rect(0,shopY+22*u,inner*.62f,high-26*u),words,label);
                    GUI.enabled = was && why.Length == 0;
                    if (GUI.Button(new Rect(inner*.64f,shopY+6*u,inner*.36f,40*u),price+" "+AmberShop.Word(price),btn))
                    { string done = AmberShop.Buy(town,g.Key); if (done != null) { Toast(done,false); View.SaveNow(); } }
                    GUI.enabled = was; shopY += high;
                }
                GUI.Label(new Rect(0,shopY,inner,24*u),"Получить янтарь",labelBold);
                GUI.enabled = was && town.AdsLeft > 0;
                if (GUI.Button(new Rect(0,shopY+26*u,inner,36*u),"Реклама: +"+AmberShop.AdAmber+" "+AmberShop.Word(AmberShop.AdAmber)+" · "+town.AdsLeft+" из "+Construction.AdsPerDay,btn) && AmberShop.AdAmberGift(town))
                { Toast("Янтарь +"+AmberShop.AdAmber,false); View.SaveNow(); }
                GUI.enabled = was; shopY += rowH;
                if (GUI.Button(new Rect(0,shopY,inner,36*u),"+"+AmberShop.TestPack+" "+AmberShop.Word(AmberShop.TestPack)+" · тестовая покупка",btn))
                { AmberShop.TestPurchase(town); Toast("Тестовая покупка: янтарь +"+AmberShop.TestPack+". Оплата появится с магазином приложений",false,3.5f); View.SaveNow(); }
                GUI.Label(new Rect(0,shopY+38*u,inner,24*u),"Также: 3 янтаря за этап, 2 за изученный памятник",label);
                GUI.EndScrollView();
                if(Button(new Rect(sp.xMax-100*u,sp.yMax-46*u,82*u,34*u),"Закрыть")) shopOpen=false;
                Out(); DrawToast(u,left,right,top,Sheet.Right,sw);
                Finish(); return;
            }
            if (settingsOpen)   // step U840: Runtime/SettingsPanel.cs
            {
                drawn.Add(new Rect(0,0,Screen.width,Screen.height)); In(Slot.Sheet, "menu", 0, RISE*u, 0); DrawSettings(u, left, right, top, bottom); Out(); DrawToast(u,left,right,top,Sheet.Right,440*u); Finish(); return;
            }
            if (petOpen) { In(Slot.Sheet, "pet", 0, 0, RISE * u); DrawPet(u, left, right, top, bottom); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }   // step U866
            if (dressOpen) { In(Slot.Sheet, "dress", 0, 0, RISE * u); DrawWardrobe(u, left, right, top, bottom); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }   // step U854
            if (lifeOpen) { In(Slot.Sheet, "life", 0, 0, RISE * u); DrawLife(u, left, right, top, bottom); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }   // step U1212
            if (howOpen || moveOpen) { In(Slot.Sheet, howPlay ? "free" : howOpen ? "how" : "move", 0, 0, RISE * u); if (howOpen && howPlay) DrawFreetime(u, left, right, top, bottom); else if (howOpen && howNew) DrawUpdates(u, left, right, top, bottom); else if (howOpen) DrawHow(u, left, right, top, bottom); else DrawMove(u, left, right, top, bottom); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }
            if (stocksOpen)
            {
                // Block map gestures behind the sheet, including its empty padding.
                drawn.Add(new Rect(0,0,Screen.width,Screen.height));
                float pw = Mathf.Min(540*u,right-left), ph = Mathf.Min(640*u,bottom-top-58*u);
                In(Slot.Sheet, "stocks", 0, -RISE * u, 0); var panel = new Rect(left,top+50*u,pw,ph); IslandUI.Lay(panel, box);
                float px=panel.x+18*u, py=panel.y+16*u, iw=pw-36*u;
                GUI.Label(new Rect(px,py,iw,30*u),"Запасы поселения",titleStyle); py+=29*u;
                var clip = new Rect(px,py,iw,panel.yMax-52*u-py); var content = new Rect(0,0,iw-20*u,StocksHigh(u));   // step U707: Runtime/SuppliesPanel.cs
                Draw(clip, ref stockScroll, 0, content.height);
                stockScroll = GUI.BeginScrollView(clip,stockScroll,content); StocksSheet(content.width,u);
                GUI.EndScrollView();
                if(Button(new Rect(panel.xMax-100*u,panel.yMax-46*u,82*u,34*u),"Закрыть")) stocksOpen=false;
                Out(); DrawToast(u,left,right,top,Sheet.Left,pw);
                Finish(); return;
            }

            if (journalOpen) { In(Slot.Sheet, "journal", 0, 0, RISE * u); DrawJournal(u, left, right, top, bottom); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }
            if (tradeOpen) { In(Slot.Sheet, "trade", 0, 0, RISE * u); if (View.Land.ArtRevision >= 455) DrawTradeCards(u, left, right, top, bottom); else DrawTrade(u, left, right, top, bottom); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }
            if (shipOpen) { In(Slot.Sheet, "ship", 0, 0, RISE * u); if (View.Land.ArtRevision >= 455) DrawShipCards(u, left, right, top, bottom); else DrawShip(u, left, right, top); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }
            if (decorOpen) { In(Slot.Sheet, "decor", 0, 0, RISE * u); DrawShowcase(u, left, right, top, bottom); Out(); DrawToast(u, left, right, top, Sheet.Middle); Finish(); return; }

            // the next-step card under the store (#taskBtn); hidden while a place or a change of land waits for «Готово»
            cardRight = cardLow = 0;
            if (!Placing && Works.Op == null)
            {
                if (Time.unscaledTime >= cardNext || cardU != u || cardWide != right - left)   // step U675: written anew four times a second, not in every frame
                {
                    cardNext = Time.unscaledTime + .25f; cardU = u; cardWide = right - left;
                    string aim = Guide.Card(Works, View.Sites, out string tl, out string tt)[3];
                    cardAsked = View.Wishes.Now != null && aim == "journal";   // step U644: nothing else to do: the residents' wish
                    if (cardAsked) { tl = "ПРОСЬБА ЖИТЕЛЯ"; tt = View.Wishes.Now.t; }
                    bool more = aim == "journal" && Onward.Over(View.Sites); if (more) { View.Onward.Update(Time.unscaledTime); more = View.Onward.Now != Onward.What.None; } bool on = more && !cardAsked; if (on) { tl = View.Onward.Label; tt = View.Onward.Line; }   // step U853
                    cardText = new GUIContent("<size=" + Mathf.RoundToInt(11 * u) + ">" + tl + "  ›</size>\n" + tt);
                    cardShows = !Pictured ? "" : on ? View.Onward.Picture : CardShows(aim); if (Pictured) GlyphStyles(u); var task = cardShows != "" ? taskPic : taskStyle;   // step U730
                    float tw = Mathf.Min(right - left - 2 * (48 * u + gap), Mathf.Max(220 * u, CardWide(task, tt, 24 * u, u)));
                    cardSize = new Vector2(tw, Mathf.Max((cardShows != "" ? 56 : 48) * u, task.CalcHeight(cardText, tw)));
                    whileText = null; whileOn = cardAsked && more; whileShows = "";
                    if (!cardAsked || more)   // step U702: something to do while it only waits; step U853: or besides the residents' wish
                    {
                        if (!whileOn) View.Meanwhile.Update(Time.unscaledTime, aim);
                        if (whileOn || View.Meanwhile.Now != Meanwhile.What.None)
                        {
                            whileText = new GUIContent("<size=" + Mathf.RoundToInt(11 * u) + ">" + (whileOn ? View.Onward.Label : View.Meanwhile.Label) + "  ›</size>\n" + (whileOn ? View.Onward.Line : View.Meanwhile.Line));
                            whileShows = !Pictured ? "" : whileOn ? View.Onward.Picture : View.Meanwhile.Picture; var look = whileShows != "" ? taskPic : taskStyle;      // step U860: a picture here too
                            whileSize = new Vector2(Mathf.Max(220 * u, Mathf.Min(right - left - 2 * (48 * u + gap), Pictured ? CardWide(look, whileOn ? View.Onward.Line : View.Meanwhile.Line, 2 * u, u) : look.CalcSize(whileText).x + 2 * u)), 0); whileSize.y = Mathf.Max((whileShows != "" ? 50 : 44) * u, look.CalcHeight(whileText, whileSize.x));
                        }
                    }
                }
                var tr = new Rect(left, top + 50 * u, cardSize.x, cardSize.y);
                drawn.Add(tr);
                if (!buildMode && !cardAsked) Nudge(tr, u);   // step U714
                bool step = GUI.Button(tr, cardText, cardShows != "" ? taskPic : taskStyle); if (cardShows != "") CardPicture(tr, cardShows);
                if (step) { cardNext = 0; if (cardAsked && View.Wishes.Now != null) ShowWish(); else NextStep(); return; }
                cardRight = tr.xMax; cardLow = tr.yMax;
                if (whileText != null)
                {
                    var wr = new Rect(left, tr.yMax + gap, whileSize.x, whileSize.y); drawn.Add(wr); cardRight = Mathf.Max(cardRight, wr.xMax); cardLow = wr.yMax;
                    bool go = GUI.Button(wr, whileText, whileShows != "" ? taskPic : taskStyle); if (whileShows != "") CardPicture(wr, whileShows);
                    if (go) { cardNext = 0; if (whileOn) DoOnward(); else DoMeanwhile(); return; }
                }
            }

            // bottom row: modes, then the earth tools
            float hr = Pictured ? TALL * u : h, x = left, y = bottom - hr;   // step U730: the picture over the word
            var modes = MODES;
            int now = earthMode ? 1 : clearMode ? 2 : buildMode ? 3 : 0;
            for (int k = 0; k < modes.Length; k++)
            {
                float w = TallW(modes[k]);
                if (Key(new Rect(x, y, w, hr), MODE_GLYPHS[k], modes[k], now == k))
                {
                    if (k == 1) SetEarth(!earthMode);
                    else
                    {
                        SetEarth(false); fingerDown = false; selB = null; demolishB = null;
                        bool clear = k == 2 && !clearMode, build = k == 3 && !buildMode;
                        clearMode = clear; SetBuild(build);
                    }
                }
                if (k == 3 && !buildMode) NewCount(new Rect(x, y, w, hr), NewIn(null), u); x += w + gap;
            }
            if (now == 0 && Freely) { x += gap * 2; var r = new Rect(x, y, TallW("Занятия"), hr); if (Key(r, "kite", "Занятия")) { OpenFreetime(); return; } if (freeNew == 0 && Invited) NewCount(r, 1, u); else NewCount(r, freeNew, u); x = r.xMax + gap; }      // step U1241
            if (earthMode)
            {
                x += gap * 2; In(Slot.Bar, "earth", 0, -RISE * u, 0);
                string[] tools = { "Протянуть", "Поднять", "Опустить" };
                for (int k = 0; k < 3; k++)
                {
                    float w = TallW(tools[k]);
                    if (Key(new Rect(x, y, w, hr), TOOL_GLYPHS[k], tools[k], (int)Works.Mode == k)) Works.Mode = (EarthMode)k;
                    x += w + gap;
                }
                string back = (Pictured ? "Назад" : "↶ Назад") + (Works.UndoCount > 0 ? " " + Works.UndoCount : "");
                float wb = TallW(back);
                if (Key(new Rect(x, y, wb, hr), "undo", back, false, Works.UndoCount > 0 && !fingerDown)) Works.Undo();
                x += wb + gap;
                string brush = "Кисть " + Works.Brush + "×" + Works.Brush;
                float wr = TallW(brush);
                if (Key(new Rect(x, y, wr, hr), Works.Brush == 3 ? "brush3" : "brush1", brush, Works.Brush == 3)) Toast(Works.ToggleBrush(), false, 2.2f);
                x += wr + gap; Out();
            }

            // the confirm bar above the row
            float above = y - gap;
            if (buildMode)
            {
                // the quick menu: one button per building with its cost, a locked one left out (the pier until the
                // first lodge is finished); the buttons wrap upwards on a narrow screen
                float bx = left, by = above - h; In(Slot.Bar, "build", Placing ? 1 : 0, 0, RISE * u);
                float tabWidth = Mathf.Min((Pictured ? 168 : 154) * u, (right - left - 3 * gap) / 4);
                bool laid = Pictured && (bridgeMode && brOp != null || stairMode && stOp != null), alone = laid || Pictured && (Placing || pathMode);   // step U836: while a place is being chosen there is nothing to open: the tabs leave the map to the building; step U857: the kinds of path stand in their place
                for (int k = 0; k < BuildTabNames.Length && !alone; k++)
                {
                    if (Key(new Rect(left + k * (tabWidth + gap), by, tabWidth, h), TAB_GLYPHS[k], BuildTabNames[k], (int)buildTab == k) && (int)buildTab != k)
                    {
                        SetBuild(false);
                        buildMode = true;
                        buildTab = (BuildTab)k;
                    }
                    if ((int)buildTab != k) NewCount(new Rect(left + k * (tabWidth + gap), by, tabWidth, h), NewIn((BuildTab)k), u);
                }
                if (!alone) by -= h + gap;
                if (!Placing) BuildCards(u, left, right, gap, h, ref by);   // while a place is being chosen, the map stays clear
                var decK = decorKind != null && View.Decor.Kinds.TryGetValue(decorKind, out var decD) ? decD : null;
                if (buildTab == BuildTab.Paths)
                {
                    // «Дороги и инструменты» → «Дорожка» (clearing is the «Убрать» mode here); «Украшения»: the catalogue's second tab, the chosen decoration's name while one is being put down
                    float hp = Pictured ? TALL * u : h;   // step U731: the picture over the word
                    // step U836: beside the modes, as the tools of the earth are, where there is room: a row less over the map
                    string kept = decK != null ? decK.name : "Украшения"; float from = x + 2 * gap; bool beside = Pictured && from + TallW("Дорожка") + TallW("Мост") + TallW("Лестница") + TallW(kept) + TallW("Переставить") + 4 * gap <= right;
                    float free = by; if (beside) { bx = from; by = y; } else by -= hp - h;
                    bool Tool(string glyph, string words, bool on)
                    {
                        float w = TallW(words); if (bx > left && bx + w > right) { bx = left; by -= hp + gap; }
                        bool hit = Key(new Rect(bx, by, w, hp), glyph, words, on); bx += w + gap; return hit;
                    }
                    if (Tool("path", "Дорожка", pathMode)) SetPath(!pathMode);
                    if (Tool("bridge", "Мост", bridgeMode)) SetBridge(!bridgeMode);
                    if (Tool("stair", "Лестница", stairMode)) SetStair(!stairMode);
                    if (Tool("decor", kept, decK != null)) { dScroll = Vector2.zero; decorOpen = true; }
                    if (Tool("move", "Переставить", moveMode)) SetMove(!moveMode);
                    if (beside) by = free; else by -= h + gap;
                }
                above = by + h;
                if (pathMode && Pictured) DrawLanes(left, right, gap, ref above);      // step U857
                string toolHint = pathMode ? Pictured ? paths.Changed != laneFrom ? null : laneRub ? PathStroke.HintRub : PathStroke.HintKinds : PathStroke.Hint : bridgeMode ? Pictured ? Bridges.HintTap : Bridges.Hint : stairMode ? Pictured ? Stairs.HintTap : Stairs.Hint : decK != null ? (decK.rare && Pictured ? Decor.HINT_RARE : Decor.CostText(decK) + Decor.HINT_TAIL) : moveMode ? Decor.MOVE_HINT : null;
                if (Pictured && toolHint != null && !pathMode && sites != null && sites.RoomNone) toolHint = "Рядом нет подходящего места. Передвиньте карту" + (bridgeMode || stairMode ? " двумя пальцами" : "");      // step U851
                int lacks = decK != null && !decK.rare ? Buying(decK.wood, decK.planks, decK.stone) : 0; if (lacks > 0)      // step U860: a decoration that cannot be paid for: what is missing is bought right here
                {
                    bool can = View.Stock.Coins >= lacks; var r = new Rect(left, above - h, BuyW(lacks), h); drawn.Add(r); above -= h + gap; price.Clear(); price.Add(new Cost { Glyph = "coin", Text = Num(lacks), Tone = can ? 0 : 1 }); if (Paid(r, "Докупить", can, can)) Bought(decK.wood, decK.planks, decK.stone);
                }
                if (Pictured && decK != null && !decK.rare && View.Decor.Lack(decK.k) is string miss && miss != "") toolHint = decK.name + ". " + miss;
                if (toolHint != null && !laid)
                {
                    Hint(toolHint, left, right, gap, ref above);
                }
                if (bridgeMode && brOp != null)
                {
                    // the confirm bar of op 'bridge': «Дерево N» (red when short) and «Мост соединит берега» or why not
                    int a = OpBar(ref above, left, right, View.Bridges.CostText(brOp), View.Bridges.Short(brOp), Bridges.Note(brOp), brOp.Ok || View.Land.ArtRevision < 455, Pictured ? Ask(Bridges.Cost(brOp.Br), 0, 0) : null, null, brOp.Ok ? Buying(Bridges.Cost(brOp.Br), 0, 0) : 0);   // step U703: not to be pressed where it cannot stand
                    if (a == 3) Bought(Bridges.Cost(brOp.Br), 0, 0); else if (a == 1) CancelBridge(); else if (a == 2) ConfirmBridge();
                }
                if (stairMode && stOp != null)
                {
                    // op 'stair': «Дерево N» and «Жители смогут подняться» or why not
                    int a = OpBar(ref above, left, right, Stairs.CostText(stOp), View.Stairs.Short(stOp), Stairs.Note(stOp), stOp.Ok || View.Land.ArtRevision < 455, Pictured ? Ask(stOp.Cost, 0, 0) : null, null, stOp.Ok ? Buying(stOp.Cost, 0, 0) : 0);
                    if (a == 3) Bought(stOp.Cost, 0, 0); else if (a == 1) CancelStair(); else if (a == 2) ConfirmStair();
                }
            }
            Out(); if (View.Land.ArtRevision >= 455) { DrawSight(u, left, right, gap, ref above); DrawPlace(u, left, right, gap, ref above); DrawResident(u, left, right, gap, ref above); } else DrawPicked(u, left, right, gap, ref above);
            if (selB != null && !earthMode && !clearMode && !buildMode && View.Sites.Campaign.Active) { bool paint = Painting(); In(Slot.Card, paint ? paintSlot : selB, 0, 0, LIFT * u); if (paint) DrawPainting(u, left, right, gap, ref above); else DrawBuildingCard(u, left, right, gap, ref above); Out(); }   // steps U712, U856
            else if (selB != null && !earthMode && !clearMode && !buildMode)
            {
                // the building panel: name, what it is doing, «Восстановить» or «Улучшить» (pAct) and workers − / + for a workplace
                var d = Construction.Kinds.TryGetValue(selB.T, out var kd) ? kd : null;
                bool w = selB.Done && !selB.Ruin && d != null && d.Max > 0 && !(selB.T == "explorer" && View.Lands.FoundC);
                int n = w ? View.Folk.WorkersOf(selB) : 0;
                bool ruin = selB.Ruin && d != null && d.Restore != null;
                bool up = Construction.UpCost(selB) != null && selB.T != "market", trade = selB.Done && !selB.Ruin && selB.T == "market";
                bool bank = selB.T == "portbank" && selB.Done;
                bool tea = selB.T == "teahouse" && selB.Done && selB.Lvl == 1;
                bool yd = View.Voyage.CanSail(selB);   // step U87: «Снарядить плавание» at the finished shipyard
                bool mus = selB.T == "museum" && selB.Done;   // step U88: «Коллекции» opens the journal at the finds
                bool shp = selB.T == "pier" && selB.Done && View.Ship != null && View.Ship.St == "dock";   // step U91: «Торговый корабль»
                // pAct: «Восстановить» on a ruin, «Улучшить», «Торговать» on a finished market, or on a finished pier
                // «Плыть к рыбакам» (bay.phase home) / «Починить настил» (visit)
                string bayPhase = View.Folk.Bay.Phase;
                bool entertainment=selB.Done && IslandCampaign.Venue(selB.T)!=null;
                int venueCoins = entertainment ? View.Sites.Campaign.Batches(selB, View.Sites.NowSeconds()) * IslandCampaign.Venue(selB.T).Coins * selB.Lvl : 0;   // step U474: take the till right from the building
                string act = entertainment ? (venueCoins > 0 ? "Забрать +" + venueCoins : "Доход") : bank ? BankAct(View.Sites.ReadySeals(View.Sites.NowSeconds())) : tea ? (View.Stock.Seals > 0 ? "Терраса · 1 марка" : "Терраса · нет марок") : ruin ? "Восстановить" : mus ? "Коллекции" : yd ? "Снарядить плавание" : up ? "Улучшить" : trade ? "Торговать" : selB.T == "pier" && selB.Done && bayPhase == "home" ? "Плыть к рыбакам" : selB.T == "pier" && selB.Done && bayPhase == "visit" ? "Починить настил" : shp ? "Торговый корабль" : null;
                string info = View.Sites.Info(selB) + (shp ? TradeShip.AT_PIER : "");
                float bw = Mathf.Min(right - left, 620 * u), bx = left;
                float pb = w ? 48 * u : 0, ub = act != null ? W(act) : 0, tw = bw - 2 * pb - ub - 5 * gap;
                float bh = Mathf.Max(52 * u, 30 * u + label.CalcHeight(new GUIContent(info), tw)), by = above - bh;
                var bar = new Rect(bx, by, bw, bh);
                drawn.Add(bar);
                IslandUI.Lay(bar, box);
                labelBold.normal.textColor = IslandUI.Ink;
                GUI.Label(new Rect(bx + gap, by + 4 * u, tw, 22 * u), Construction.DisplayName(selB), titleStyle);
                GUI.Label(new Rect(bx + gap, by + 24 * u, tw, bh - 26 * u), info, label);
                if (!selB.Done && !selB.Ruin && View.Sites.Campaign.Active)   // step U499: speed a site up with coins or a rewarded ad
                {
                    var sites0 = View.Sites;
                    string fast = "Готово сейчас · " + sites0.SkipCost(selB) + " " + IslandCampaign.CoinWord(sites0.SkipCost(selB));
                    fast += sites0.Campaign.CoinsShort(sites0.SkipCost(selB));   // step U505: how many coins are missing
                    string adText = "Реклама: −30 мин · " + sites0.AdsLeft + " из " + Construction.AdsPerDay;
                    float fw = W(fast), aw = W(adText), sy = by - 46 * u;
                    if (Button(new Rect(bx, sy, fw, 40 * u), fast, false, sites0.CanSkip(selB)) && sites0.Skip(selB)) { Toast("Стройка завершена за монеты", false); View.SaveNow(); }
                    if (Button(new Rect(bx + fw + gap, sy, aw, 40 * u), adText, false, sites0.CanAdBoost(selB)) && sites0.AdBoost(selB)) { Toast(selB.Done ? "Стройка завершена" : "Стройка ускорена на 30 минут", false); View.SaveNow(); }
                }
                float cy = by + (bh - 40 * u) * .5f;
                if (act != null && Button(new Rect(bx + bw - 2 * pb - ub - 3 * gap, cy, ub, 40 * u), act, true, (!bank || View.Sites.ReadySeals(View.Sites.NowSeconds()) > 0) && (!tea || View.Stock.Seals > 0)))
                {
                    if(entertainment && venueCoins > 0) { int got = View.Sites.Campaign.Collect(selB); if (got > 0) { Toast("Выручка: +" + got + " " + IslandCampaign.CoinWord(got), false); View.SaveNow(); } }
                    else if(entertainment) OpenCampaign(1);
                    else if (bank) { int got = View.Sites.CollectSeals(); if (got > 0) { Toast("Получено марок: " + got, false); View.SaveNow(); } }
                    else if (tea) { if (View.Sites.OpenTeaTerrace(selB)) { Toast("Летняя терраса открыта · уют +5", false); View.SaveNow(); } }
                    else if (ruin) View.Sites.Restore(selB);
                    else if (mus) { OpenJournal(); jFinds = true; }
                    else if (yd) View.Voyage.Start(View.Voyage.NextLand());
                    else if (up) View.Sites.Upgrade(selB);
                    else if (trade) tradeOpen = true;
                    else if (shp && bayPhase != "home" && bayPhase != "visit") shipOpen = true;
                    else Sail();
                }
                if (w)
                {
                    if (Button(new Rect(bx + bw - 2 * pb - 2 * gap, by + 6 * u, pb, bh - 12 * u), "−", false, n > 0)) View.Folk.RemoveWorker(selB);
                    if (Button(new Rect(bx + bw - pb - gap, by + 6 * u, pb, bh - 12 * u), "+", false, n < Construction.MaxW(selB) && View.Folk.FreeFolk() > 0)) View.Folk.AddWorker(selB, Construction.MaxW(selB));
                }
                above = by - gap;
            }
            if (Placing && placeMove != null && sites != null) DrawMoving(u, left, right, gap, ref above);      // step U847
            else if (Placing && sites != null)
            {
                var d = Construction.Kinds[placeKind];
                int stone = d.Stone + (placeWork?.Stone ?? 0); bool put = sites.GhostKind != null, fits = put && (placeWhy.Length == 0 || placeWork != null); string lack = View.Sites.Lack(d.Wood, d.Planks, stone);   // step U671: no free place was found: the bar stays, with «Отмена»
                string cost = Construction.CostText(placeKind) + (View.Sites.Campaign.Active ? " · стройка " + Construction.LeftText(View.Sites.NextTimer(placeKind)) : "");   // step U504: how long it will build
                if (Pictured) { Ask(d.Wood, d.Planks, stone); if (View.Sites.Campaign.Active) TimeToo(placeKind); }
                int a = OpBar(ref above, left, right, cost, lack.Length > 0, !put ? d.Name + ": нажмите на ровное место " + Side(placeKind) : !fits ? placeWhy : Pictured && lack.Length > 0 ? lack : placeWork != null ? View.Groundwork.Words(placeWork) : d.Name + ": место подходит", fits && lack.Length == 0, Pictured ? price : null, Pictured ? sites.Preview(placeKind) : null, fits ? Buying(d.Wood, d.Planks, stone) : 0);
                if (a == 3) Bought(d.Wood, d.Planks, stone); else if (a == 1) CancelPlace(); else if (a == 2) ConfirmPlace();
                if (d.Desc.Length > 0) Hint(d.Desc, left, right, gap, ref above);   // the cost already stands in the bar
            }
            if (earthMode && Works.Op != null)
            {
                var cut = View.Sites.Access?.Cuts();      // step U887
                int a = OpBar(ref above, left, right, Works.CostText, Works.Short, cut != null ? "Отрежет дорогу: " + Construction.DisplayName(cut) : Works.NoteText, !Works.Short, Pictured ? Ask(0, 0, Works.Op.Stone) : null, null, Buying(0, 0, Works.Op.Stone));
                if (a == 3) Bought(0, 0, Works.Op.Stone); else if (a == 1) Works.Cancel(); else if (a == 2 && Works.Confirm()) View.Discovery.AfterChange();
            }
            else if (earthMode && Works.Hint.Length > 0)
            {
                Hint(Works.Hint, left, right, gap, ref above);
            }
            else if (clearMode && demolishB != null && View.Sites.List.Contains(demolishB))
            {
                // the confirm bar of op 'demolish': «Вернётся: …» and «Разобрать: name»
                var dBack = Construction.DemolishBack(demolishB);
                string dCost = Construction.CostText(dBack[0], dBack[1], dBack[2]);
                string dTxt = dCost.Length > 0 ? "Вернётся: " + dCost : "Ничего не вернётся";
                string dNote = "Разобрать: " + (Construction.Kinds.TryGetValue(demolishB.T, out var dk) ? dk.Name : demolishB.T);
                int a = OpBar(ref above, left, right, Pictured && dCost.Length > 0 ? "Вернётся:" : dTxt, false, dNote, true, Pictured ? Ask(dBack[0], dBack[1], dBack[2], true) : null);
                if (a == 1) demolishB = null;
                if (a == 2)
                {
                    var gone = demolishB; demolishB = null;
                    if (selB == gone) selB = null;
                    if (View.Sites.Demolish(gone)) View.Discovery.AfterChange();
                }
            }
            else if (clearMode)
            {
                if (demolishB != null) demolishB = null;
                Hint(Clearing.Hint, left, right, gap, ref above);
            }

            // camera arrows on the right
            bool lean = Pictured && !buildMode && !earthMode && !clearMode && !Placing; float s = 48 * u, ry = (Screen.height - s * (lean ? 3 : 2) - gap * (lean ? 2 : 1)) * .5f; if (buildMode && !Placing && cardsRight > right - s) ry = Mathf.Min(ry, cardsTop - 2 * (s + gap));   // step U671: above the cards
            rotL = new Rect(right - s, ry, s, s); rotR = new Rect(right - s, ry + s + gap, s, s);
            if (Pictured) { Key(rotL, "left", "", false, true, false, "↺"); Key(rotR, "right", "", false, true, false, "↻"); } else { Button(rotL, "↺"); Button(rotR, "↻"); }
            if (lean) LeanKey(new Rect(right - s, rotR.yMax + gap, s, s));

            if (paper) { float since = Time.unscaledTime - stageFrom; if (since > 5.5f) paper = false; else Confetti(since, u); }   // step U841: a place stands again
            DrawToast(u, left, right, top);
            Finish();
        }

        // Step U671: the buildings of the open tab as cards in one row that a finger draws along: the picture, the name, the cost
        // or why it is still closed. Before, up to six rows of buttons covered half of the map.
        Vector2 cardScroll; BuildTab cardTab; float cardsTop, cardsRight;
        void BuildCards(float u, float left, float right, float gap, float h, ref float by)
        {
            const float WIDE = 136, HIGH = 130, PIC = 64;
            if (cardTab != buildTab) { cardTab = buildTab; cardScroll = Vector2.zero; }
            int n = 0; foreach (var kind in Construction.Menu) if (Offered(kind)) n++;
            cardsRight = 0; if (n == 0) return;
            float cw = WIDE * u, ch = HIGH * u, all = n * (cw + gap) - gap, wide = Mathf.Min(right - left, all), top = by + h - ch, x = 0;
            var view = new Rect(left, top, wide, ch); drawn.Add(view); cardsTop = top; cardsRight = view.xMax;
            AimMenu(all, wide, cw, gap); Draw(view, ref cardScroll, all, 0);
            cardScroll = GUI.BeginScrollView(view, cardScroll, new Rect(0, 0, all, ch), GUIStyle.none, GUIStyle.none);
            foreach (var kind in Construction.Menu)
            {
                if (!Offered(kind)) continue;
                var r = new Rect(x, 0, cw, ch); x += cw + gap;
                if (r.xMax < cardScroll.x || r.x > cardScroll.x + wide) continue;
                string why = View.Sites.LockReason(kind), lack = why.Length == 0 && View.Sites.Campaign.Active ? View.Sites.ShortText(kind) : "";
                if (GUI.Button(r, GUIContent.none, btn)) { SoundView.Now?.Sounds.Tap(); ChooseKind(kind); }
                if (kind == "house") Nudge(new Rect(r.x + 7 * u, r.y + 7 * u, r.width - 14 * u, r.height - 14 * u), u);
                var pic = sites != null ? sites.Preview(kind) : null; var was = GUI.color; if (why.Length > 0) GUI.color = Pale(.5f);
                bool timed = Pictured && why.Length == 0 && View.Sites.Campaign.Active;   // step U731: beside the picture how long it is built, under the name what it costs
                if (pic != null) GUI.DrawTexture(new Rect(timed ? r.x + 8 * u : r.x + (cw - PIC * u) * .5f, 4 * u, PIC * u, PIC * u), pic, ScaleMode.ScaleToFit, true);
                GUI.color = was;
                if (Pictured)
                {
                    if (timed) { float tx = r.x + (12 + PIC) * u, tw = r.xMax - tx - 4 * u; if (Event.current.type == EventType.Repaint) Glyph(new Rect(tx + (tw - 18 * u) * .5f, 12 * u, 18 * u, 18 * u), "clock"); GUI.Label(new Rect(tx, 32 * u, tw, 34 * u), Construction.LeftText(View.Sites.NextTimer(kind)), cardTime); }
                    NewTag(kind, r, u); if (why.Length > 0) { int dot = why.IndexOf(". "); Named(new Rect(r.x + 3 * u, (PIC + 4) * u, cw - 6 * u, ch - (PIC + 7) * u), Construction.Kinds[kind].Name, dot > 0 ? why.Substring(0, dot) : why); continue; }
                    Named(new Rect(r.x + 3 * u, (PIC + 3) * u, cw - 6 * u, 38 * u), Construction.Kinds[kind].Name, ""); Ask(kind); Prices(new Rect(r.x + 4 * u, ch - 27 * u, cw - 8 * u, 22 * u), true); continue;
                }
                string text = "<b>" + Construction.Kinds[kind].Name + "</b>\n<size=" + Mathf.RoundToInt(13 * u) + ">" + (why.Length > 0 ? "<color=#5f7a70>" + why + "</color>" : lack.Length > 0 ? "<color=#b43c2a>" + lack + "</color>" : Construction.CostText(kind).Replace(' ', '\u00a0').Replace("·\u00a0", "· ")) + "</size>";
                GUI.Label(new Rect(r.x + 3 * u, (PIC + 4) * u, cw - 6 * u, ch - (PIC + 7) * u), text, cardStyle);
            }
            GUI.EndScrollView();
            by = top - gap - h;
        }

        // a building the menu shows: a closed one only when it is a landmark or already belongs to this stage
        bool Offered(string kind) => TabFor(kind) == buildTab && (View.Sites.LockReason(kind).Length == 0 || kind == "teahouse" || kind == "portbank" || IslandCampaign.Venue(kind) != null && IslandCampaign.Venue(kind).Stage <= View.Sites.Campaign.Stage);

        // the confirm bar: the cost (red when short), the note (as many lines as it needs), «Отмена» (1) and «Готово» (2)
        float BuyW(int n) { float u = U; Tones(u); return WordW("Докупить") + (COIN + 4) * u + PriceW(Num(n)) + 32 * u; }
        int Buying(int wood, int planks, int stone) => Pictured ? Purchase.Missing(View.Sites, wood, planks, stone) : 0;
        int OpBar(ref float above, float left, float right, string cost, bool shortOf, string note, bool ready = true, List<Cost> pay = null, Texture pic = null, int buy = 0)      // buy: step U859, the coins for what is missing: «Докупить» instead of «Готово» (3)
        {
            float u = U, gap = 6 * u, edge = Pictured ? 7 * u : 0, lead = pic != null ? 58 * u : 0, yes = buy > 0 ? BuyW(buy) : W("Готово"), no = W("Отмена"), bw = Mathf.Min(right - left, (520 + (pic != null ? 50 : 0) + (buy > 0 ? 70 : 0)) * u), tw = bw - yes - no - 4 * gap - 2 * edge - lead;   // step U836: clear of the wooden frame, and with the building's picture
            float bh = Mathf.Max((Pictured ? 58 : 52) * u, 30 * u + edge + label.CalcHeight(new GUIContent(note), tw)), bx = left, by = above - bh, cy = by + (bh - 40 * u) * .5f;
            var bar = new Rect(bx, by, bw, bh);
            drawn.Add(bar);
            IslandUI.Lay(bar, box);
            if (pic != null) GUI.DrawTexture(new Rect(bx + gap, by + (bh - 52 * u) * .5f, 52 * u, 52 * u), pic, ScaleMode.ScaleToFit, true);
            bx += edge + lead; by += edge * .5f; bw -= 2 * edge + lead;
            labelBold.normal.textColor = shortOf ? new Color(.72f, .24f, .17f) : IslandUI.Ink;
            if (pay == null || pay.Count == 0 || cost.EndsWith(":")) GUI.Label(new Rect(bx + gap, by + 4 * u, tw, 22 * u), cost, labelBold);
            if (pay != null && pay.Count > 0) { float word = cost.EndsWith(":") ? W(cost) - 12 * u : 0; Prices(new Rect(bx + gap + 2 * u + word, by + 4 * u, tw - word, 22 * u)); }   // step U731
            labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(bx + gap, by + 25 * u, tw, bh - 27 * u - edge * .5f), note, label);
            int r = 0;
            if (Button(new Rect(bx + bw - yes - no - 2 * gap, cy, no, 40 * u), "Отмена")) r = 1;
            var go = new Rect(bx + bw - yes - gap, cy, yes, 40 * u); if (ready && placeKind == "house") Nudge(go, u);
            if (buy > 0) { bool can = View.Stock.Coins >= buy; price.Clear(); price.Add(new Cost { Glyph = "coin", Text = Num(buy), Tone = can ? 0 : 1 }); if (Paid(go, "Докупить", can, can)) r = 3; }
            else if (Button(go, "Готово", true, ready)) r = 2;
            above = bar.y - gap;
            return r;
        }

        void Finish()
        {
            Out();
            if (sites != null) Rooms();      // steps U847, U851
            Beside();
            if (sites != null) sites.Chosen = placeMove != null ? placeMove : View.Sites.Campaign.Active && !earthMode && !clearMode && !buildMode && !campaignOpen && !journalOpen && !painting ? selB : null;   // step U712
            PurseFlights(U);      // step U1087
            if (Event.current.type == EventType.Repaint) { uiRects.Clear(); uiRects.AddRange(drawn); badgeHud.Clear(); for (int k = badgeN; k < drawn.Count; k++) badgeHud.Add(drawn[k]); if (toastPlate.width > 0) badgeHud.Add(toastPlate); }
        }

        // Step U671: the message never covers a button or a sheet's heading. Over the map it stands under the top row, between the
        // next-step card and its mirror; over a sheet in the middle, in the strip above it; beside a sheet at a side.
        enum Sheet { None, Middle, Left, Right, Beside }   // Beside: in the narrow strip at the left of a photograph's frame (step U922)
        Rect toastPlate;      // where the message stands (step U924)
        // step U1287: in an activity the message stands under the cards that are there already (a child's wish, the faces of those who hide), not over them
        float Under(Rect plate, float u) { float y = plate.y; for (int n = 0; n < 4; n++) { bool free = true; foreach (var r in drawn) if (r.height < 150 * u && r.yMin < 130 * u && r.Overlaps(new Rect(plate.x, y, plate.width, plate.height))) { y = r.yMax + 6 * u; free = false; } if (free) return y; } return y < plate.y + 170 * u ? y : plate.y; }
        void DrawToast(float u, float left, float right, float top, Sheet sheet = Sheet.None, float sheetWide = 0)
        {
            toastPlate = default; if (toastMsg == null || Time.unscaledTime >= toastUntil) { Unheard(); return; }
            bool eye = sheet == Sheet.None && Shows(); var st = toastBad ? toastBadStyle : eye ? toastWithEye : toastStyle; var text = new GUIContent(toastMsg);
            float from = left, to = right, y = top + 50 * u, most = 560 * u;
            if (sheet == Sheet.Middle) { y = top - 4 * u; most = right - left; if (Rig.Walk != null) { from += 136 * u; to -= 136 * u; } }      // on a walk beside «Закончить» (step U923)
            else if (sheet == Sheet.Left) from += sheetWide + 8 * u;
            else if (sheet == Sheet.Right) to -= sheetWide + 8 * u;
            else if (sheet == Sheet.Beside) { to = left + sheetWide; y = top + 46 * u; }
            else if (right - left > 900 * u) from = Mathf.Max(left + 220 * u, cardRight) + 8 * u;   // step U702: beside the card, however wide it is
            else y = Mathf.Max(y + 56 * u, cardLow + 6 * u);              // a narrow screen: under the card
            float tw = Mathf.Min(Mathf.Min(to - from, most), Mathf.Ceil(st.CalcSize(text).x) + 2 * u); if (Pictured && sheet != Sheet.Beside) tw = Lettering.Even(st, toastMsg, tw);
            var plate = new Rect(Mathf.Max(from, ((sheet == Sheet.None ? left : from) + to - tw) * .5f), y, tw, eye ? Mathf.Max(st.CalcHeight(text, tw), 44 * u) : st.CalcHeight(text, tw)); if (sheet == Sheet.Middle && (Rig.Walk != null || seekOn || artOn)) plate.y = Under(plate, u); toastPlate = plate; In(Slot.Say, toastMsg, toastFrom, 0, -LIFT * u); Fades(toastUntil - Time.unscaledTime); GUI.Box(plate, toastMsg, st);
            if (eye)                                           // step U829: a touch shows what it tells of
            {
                var key = new Rect(plate.xMax - 40 * u, plate.center.y - 17 * u, 34 * u, 34 * u); GUI.Box(key, GUIContent.none, btn); Glyph(new Rect(key.center.x - 13 * u, key.center.y - 13 * u, 26 * u, 26 * u), "eye"); drawn.Add(plate);
                if (GUI.Button(plate, GUIContent.none, GUIStyle.none)) { ShowTiding(); return; }
            }
            if (sheet == Sheet.None && toastMsg == albumMsg) Prints(plate, u);   // step U715
            else if (sheet == Sheet.None) { FoundPrint(plate, u); OpenedPrint(plate, u); StatuePrint(plate, u); }                  // steps U837, U839
            Out();
        }

        // a card's name and, smaller, why it cannot be had yet, in the middle of their place
        void Named(Rect r, string name, string why)
        {
            var head = new GUIContent(name); var rest = why == "" ? null : new GUIContent(why); float h = cardName.CalcHeight(head, r.width), k = rest == null ? 0 : cardWhy.CalcHeight(rest, r.width), y = r.y + Mathf.Max(0, (r.height - h - k) * .5f);
            GUI.Label(new Rect(r.x, y, r.width, h), head, cardName); if (rest != null) GUI.Label(new Rect(r.x, y + h, r.width, k), rest, cardWhy);
        }

        // a hint on its plate, above what is already there
        void Hint(string text, float left, float right, float gap, ref float above)
        {
            var t = new GUIContent(text); float w = Mathf.Min(Mathf.Min(right - left, 640 * U), Mathf.Ceil(hintStyle.CalcSize(t).x) + 2 * U), h = hintStyle.CalcHeight(t, w);
            GUI.Label(new Rect(left, above - h, w, h), text, hintStyle); above -= h + gap;
        }

        // Step U671: a finger draws a list along; once it has gone a little way, the button under it is let go of. Call before the list.
        // Step U688: after the finger the list goes on a little; a touch stops it and presses nothing.
        float drawnBy; bool drawing; readonly Core.Fling listFling = new Core.Fling(); Vector2 drawnNow; Rect drawnIn;
        float Inner(Rect view, float high, float u) => high > view.height + .5f ? view.width - 20 * u : view.width;   // step U833: the place of the scrollbar is kept free only where there is one
        void Draw(Rect view, ref Vector2 at, float wide, float high)
        {
            var e = Event.current;
            if (e.type == EventType.MouseDown && view.Contains(e.mousePosition))
            {
                bool rolled = listFling.On; drawnBy = 0; drawing = high <= view.height || e.mousePosition.x < view.xMax - 10 * U; drawnIn = view; drawnNow = Vector2.zero; listFling.Stop();
                if (rolled) e.Use();
            }
            else if (e.type == EventType.MouseDown && view == drawnIn) drawing = false;
            if (e.rawType == EventType.MouseUp && drawing && view == drawnIn) { drawing = false; if (drawnBy >= 8 * U) listFling.Let(40 * U, 4000 * U); else listFling.Stop(); }
            if (e.type == EventType.Repaint && view == drawnIn)
            {
                if (drawing) { listFling.Held(drawnNow.x, drawnNow.y, Time.unscaledDeltaTime); drawnNow = Vector2.zero; }
                else if (listFling.Step(Time.unscaledDeltaTime, out double dx, out double dy)) at = new Vector2(Mathf.Clamp(at.x + (float)dx, 0, Mathf.Max(0, wide - view.width)), Mathf.Clamp(at.y + (float)dy, 0, Mathf.Max(0, high - view.height)));
            }
            if (e.type != EventType.MouseDrag || !drawing || view != drawnIn) return;
            drawnBy += e.delta.magnitude; if (drawnBy < 8 * U) return;
            GUIUtility.hotControl = 0; drawnNow -= e.delta;
            at.x = Mathf.Clamp(at.x - e.delta.x, 0, Mathf.Max(0, wide - view.width)); at.y = Mathf.Clamp(at.y - e.delta.y, 0, Mathf.Max(0, high - view.height)); e.Use();
        }

        // openJournal(): the sheet over a dimmed screen; a finger drag scrolls the list
        void DrawJournal(float u, float left, float right, float top, float bottom)
        {
            if (bookOpen && View.Notebook != null && View.Land.ArtRevision >= 455) { DrawAlbum(u, left, right, top, bottom); return; }   // step U715
            if (bookOpen && View.Notebook != null) { DrawBook(u, left, right, top, bottom); return; }   // step U642
            if (chronOpen && snapsOpen) { DrawSnaps(u, left, right, top, bottom); return; }      // step U1219
            if (chronOpen && View.Chronicle != null && View.Chronicle.History) { DrawHistory(u, left, right, top, bottom); return; }   // step U719
            if (chronOpen && View.Chronicle != null) { DrawChronicle(u, left, right, top, bottom); return; }   // step U643
            if (View.Land.ArtRevision >= 455) { DrawJournalCards(u, left, right, top, bottom); return; }   // step U708
            var jr = View.Folk.Journal;
            var all = new Rect(0, 0, Screen.width, Screen.height);
            drawn.Add(all);
            Shade(all, 0, 0, 0, .45f);
            float pad = 12 * u, cw = Mathf.Min(right - left, 560 * u), ch = Mathf.Min(bottom - top - 34 * u, 720 * u), closeH = 40 * u;
            var card = new Rect((Screen.width - cw) * .5f, top + 30 * u, cw, ch);
            IslandUI.Lay(card, box);
            labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(card.x + pad, card.y + pad, cw - 2 * pad, 26 * u), jr.Title(), titleStyle);
            float rowH2 = JournalButtons(card.x + pad, card.y + pad + 32 * u, cw - 2 * pad, u);
            var view = new Rect(card.x + pad, card.y + pad + 32 * u + rowH2, cw - 2 * pad, ch - 2 * pad - 32 * u - rowH2 - closeH - 8 * u);
            var rows = jr.Rows(jGoals);
            float iw = view.width - 20 * u, markW = 20 * u, gapR = 6 * u;
            string showT = "Показать", foldT = jGoals ? "Свернуть" : "Показать цели";
            var hs = new float[rows.Count];
            float total = 0;
            for (int k = 0; k < rows.Count; k++)
            {
                var r = rows[k];
                float bw = r.Show >= 0 ? W(showT) + gapR : r.Fold ? W(foldT) + gapR : 0;
                hs[k] = r.Head ? headStyle.CalcHeight(new GUIContent(r.Text), iw) + 10 * u
                               : Mathf.Max(bw > 0 ? 40 * u : 0, label.CalcHeight(new GUIContent(r.Text), iw - markW - bw)) + 6 * u + (r.Wish ? 42 * u : 0);
                total += hs[k];
            }
            if (jFinds)   // openFinds(): the finds' heading at the top (scrollIntoView, block start)
            {
                int fk = rows.FindIndex(r => r.Head && r.Text.StartsWith("Коллекции находок"));
                float at = 0;
                for (int k = 0; k < fk; k++) at += hs[k];
                if (fk >= 0) jScroll.y = Mathf.Clamp(at, 0, Mathf.Max(0, total - view.height));
                jFinds = false;
            }
            Draw(view, ref jScroll, 0, total);
            jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, iw, total));
            float y = 0;
            for (int k = 0; k < rows.Count; k++)
            {
                var r = rows[k];
                if (r.Head) GUI.Label(new Rect(0, y + 8 * u, iw, hs[k] - 10 * u), r.Text, headStyle);
                else
                {
                    var st = r.Cls == "done" ? rowDone : r.Cls == "cur" ? rowCur : label;
                    float bw = r.Show >= 0 ? W(showT) : r.Fold ? W(foldT) : 0;
                    GUI.Label(new Rect(0, y + 3 * u, markW, 24 * u), r.Mark, st);
                    GUI.Label(new Rect(markW, y + 3 * u, iw - markW - (bw > 0 ? bw + gapR : 0), hs[k] - 6 * u), r.Text, st);
                    var br = new Rect(iw - bw, y + 3 * u, bw, 36 * u);
                    if (r.Show >= 0 && GUI.Button(br, showT, btnOn)) { ShowGoal(r.Show); GUI.EndScrollView(); return; }
                    if (r.Fold && GUI.Button(br, foldT, btn)) jGoals = !jGoals;
                    if (r.Wish)                                              // step U644
                    {
                        float sw = W(showT), nw = W("Не сейчас"), by = y + hs[k] - 42 * u;
                        if (GUI.Button(new Rect(markW, by, sw, 36 * u), showT, btnOn)) { ShowWish(); GUI.EndScrollView(); return; }
                        if (GUI.Button(new Rect(markW + sw + gapR, by, nw, 36 * u), "Не сейчас", btn)) { journalOpen = false; View.Wishes.Skip(); GUI.EndScrollView(); return; }
                    }
                }
                y += hs[k];
            }
            GUI.EndScrollView();
            if (GUI.Button(new Rect(card.x + pad, card.yMax - pad - closeH, cw - 2 * pad, closeH), "Закрыть", btn)) journalOpen = false;
        }

        // openTrade(): the trades (three more once a market is upgraded), each pressable while the store has what it
        // gives, then «Расширить рынок» with its cost when the market whose panel opened the sheet can be upgraded
        void DrawTrade(float u, float left, float right, float top, float bottom)
        {
            var all = new Rect(0, 0, Screen.width, Screen.height);
            drawn.Add(all);
            Shade(all, 0, 0, 0, .45f);
            var offers = Market.Offers(View.Sites.List);
            var uc = selB != null && selB.T == "market" ? Construction.UpCost(selB) : null;
            float pad = 12 * u, gapR = 6 * u, rowH = 44 * u, upH = 64 * u, closeH = 40 * u, cw = Mathf.Min(right - left, 520 * u);
            float ch = pad + 32 * u + offers.Count * (rowH + gapR) + (uc != null ? upH + gapR : 0) + closeH + pad;
            var card = new Rect((Screen.width - cw) * .5f, top + 30 * u, cw, ch);
            IslandUI.Lay(card, box);
            labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(card.x + pad, card.y + pad, cw - 2 * pad, 26 * u), Market.Title, titleStyle);
            float x = card.x + pad, y = card.y + pad + 32 * u, iw = cw - 2 * pad, cWide = W("Обменять");
            var st = View.Stock;
            foreach (var t in offers)
            {
                bool can = Market.CanDo(st, t);
                var row = new Rect(x, y, iw, rowH);
                bool was = GUI.enabled; GUI.enabled = was && can;
                if (GUI.Button(row, t.Text, taskStyle)) Market.Do(st, t);
                GUI.Label(new Rect(row.xMax - cWide - 10 * u, row.y, cWide, rowH), "Обменять", sideStyle);
                GUI.enabled = was;
                y += rowH + gapR;
            }
            if (uc != null)
            {
                string cost = Construction.CostText(uc[0], uc[1], uc[2]);
                float costW = sideStyle.CalcSize(new GUIContent(cost)).x;
                var row = new Rect(x, y, iw, upH);
                string tx = Market.Expand + "\n<size=" + Mathf.RoundToInt(14 * u) + ">" + Market.ExpandDesc + "</size>";
                if (GUI.Button(row, tx, taskStyle) && View.Sites.Upgrade(selB)) tradeOpen = false;
                GUI.Label(new Rect(row.xMax - costW - 10 * u, row.y, costW, upH), cost, sideStyle);
            }
            if (GUI.Button(new Rect(x, card.yMax - pad - closeH, iw, closeH), "Закрыть", btn)) tradeOpen = false;
        }

        // shipNear(sx, sy): the waiting trade ship within 40 dp of the tap, half a unit above the water (step U91)
        bool ShipNear(Vector2 screen)
        {
            var s = View.Ship;
            if (s == null || s.St != "dock") return false;
            double px = s.X + TerraMath.Wdx(s.X, s.Z), pz = s.Z + TerraMath.Wdz(s.X, s.Z);
            var p = cam.WorldToScreenPoint(LandView.ToWorld(px, LandShape.WATER + .5, pz));
            return p.z > 0 && (new Vector2(p.x, p.y) - screen).magnitude < 40 * U;
        }

        // openShip(): what the merchant brought, what he asks and what the store has; «Обменять», or what is short
        void DrawShip(float u, float left, float right, float top)
        {
            var s = View.Ship;
            if (s == null || s.St != "dock" || s.Off == null) { shipOpen = false; return; }
            var all = new Rect(0, 0, Screen.width, Screen.height);
            drawn.Add(all);
            Shade(all, 0, 0, 0, .45f);
            var d = View.Decor.Kinds[s.Off.K];
            string text = TradeShip.OfferText(d.name, d.desc), ask = "Купец просит: " + TradeShip.PriceText(s.Off), have = "У вас есть: " + s.HaveText(), miss = s.Lack();
            float pad = 12 * u, gapR = 6 * u, closeH = 40 * u, btnH = 44 * u, cw = Mathf.Min(right - left, 520 * u), iw = cw - 2 * pad;
            float th = label.CalcHeight(new GUIContent(text), iw), ah = label.CalcHeight(new GUIContent(ask), iw), hh = label.CalcHeight(new GUIContent(have), iw);
            float ch = pad + 32 * u + th + gapR + ah + hh + 2 * gapR + btnH + gapR + closeH + pad;
            var card = new Rect((Screen.width - cw) * .5f, top + 30 * u, cw, ch);
            IslandUI.Lay(card, box);
            labelBold.normal.textColor = IslandUI.Ink;
            GUI.Label(new Rect(card.x + pad, card.y + pad, iw, 26 * u), "Торговый корабль", titleStyle);
            float x = card.x + pad, y = card.y + pad + 32 * u;
            GUI.Label(new Rect(x, y, iw, th), text, label); y += th + gapR;
            GUI.Label(new Rect(x, y, iw, ah), ask, label); y += ah;
            GUI.Label(new Rect(x, y, iw, hh), have, label); y += hh + 2 * gapR;
            bool was = GUI.enabled; GUI.enabled = was && miss.Length == 0;
            if (GUI.Button(new Rect(x, y, iw, btnH), miss.Length > 0 ? miss : "Обменять", btnOn))
            {
                BuyRare(s);
            }
            GUI.enabled = was;
            if (GUI.Button(new Rect(x, card.yMax - pad - closeH, iw, closeH), "Закрыть", btn)) shipOpen = false;
        }
    }
}
