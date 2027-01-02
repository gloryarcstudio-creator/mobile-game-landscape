// Draws the ground and the sea. The rules and heights live in TerraMir.Core (prototype coordinates);
// this class turns them into Unity meshes.
// Unity is left-handed and three.js right-handed, so prototype z becomes -z here (see ToWorld): that keeps
// the map the same way round as in the browser version.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class LandView : MonoBehaviour
    {
        public const int ChunkCells = 10;   // a chunk is 10 x 10 cells = 71 x 71 vertices
        public const int StartFolk = 5;     // startWorld: spawnFolk(5)

        public WorldData World { get; private set; }
        public LandShape Land { get; private set; }
        public LandSurface Surface { get; private set; }
        public Lands Lands { get; private set; }
        public Earthworks Works { get; private set; }
        public Folk Folk { get; private set; }
        public Construction Sites { get; private set; }
        public Discovery Discovery { get; private set; }   // step U24
        public Bridges Bridges { get; private set; }       // step U32
        public Stairs Stairs { get; private set; }         // step U33
        public Decor Decor { get; private set; }           // step U42
        public Hens Hens { get; private set; }             // step U45: the hens by the farm
        public Hawk Hawk { get; private set; }             // step U521: a hawk circling over the farm
        public FarmPigs FarmPigs { get; private set; }     // step U522: a sow with piglets by the farm
        public CatButterfly Catfly { get; private set; }   // step U523: a cat hunting a butterfly
        public RoosterFight RoosterFight { get; private set; }   // step U524: two roosters fighting by a farm
        public FoxCubs FoxCubs { get; private set; }       // step U525: a vixen and her cubs playing at a den
        public CrowFox CrowFox { get; private set; }       // step U526: the fable of the crow and the fox at a boulder
        public GoatKids GoatKids { get; private set; }     // step U527: goat kids play king of the hill on a boulder
        public CuckooChick CuckooChick { get; private set; }   // step U528: a warbler feeds a cuckoo chick on a boulder
        public Capercaillie Capercaillie { get; private set; }   // step U529: the capercaillie lek
        public HareBox HareBox { get; private set; }   // step U530: the boxing hares
        public Grouse Grouse { get; private set; }   // step U531: the black grouse lek
        public JayCache JayCache { get; private set; }   // step U532: the jay caching acorns
        public Fieldfares Fieldfares { get; private set; }   // step U533: the fieldfares
        public Rooks Rooks { get; private set; }   // step U534: the rooks
        public HillWolf HillWolf { get; private set; }   // step U535: a wolf howling on a far hill
        public DeerRut DeerRut { get; private set; }   // step U536: the red deer rut
        public MapleSeeds MapleSeeds { get; private set; }   // step U537: maple seeds in the wind
        public Whirlwind Whirlwind { get; private set; }   // step U538: a dust whirlwind
        public Jackdaws Jackdaws { get; private set; }   // step U539: jackdaws on a chimney
        public GlowSea GlowSea { get; private set; }     // step U540: the glowing sea on summer nights
        public HeatLightning HeatLightning { get; private set; }   // step U541: heat lightning on warm evenings
        public Thunderstorm Thunderstorm { get; private set; }     // step U542: the summer thunderstorm's bolts
        public Balloon Balloon { get; private set; }               // step U543: the hot-air balloon
        public Salute Salute { get; private set; }                 // step U636: the salute over the hall
        public Sailboat Sailboat { get; private set; }             // step U544: the sailing boat
        public MoonPath MoonPath { get; private set; }             // step U545: the moon path on the sea
        public LogRaft LogRaft { get; private set; }               // step U546: the log raft
        public LampLighter LampLighter { get; private set; }       // step U604: EveningView draws the lanterns he has not lit yet dark
        public BoatRace BoatRace { get; private set; }             // step U547: the rowing race
        public MarketDay MarketDay { get; private set; }           // step U548: market day
        public Tealife Tealife { get; private set; }   // step U1228
        public Fablelife[] Fables { get; private set; }            // step U1249: the two troupes that go round the storytellers' courts; null on the page
        public Core.Fables.Heard Heard { get; private set; }
        public Boatcast Boatcast { get; private set; }      // step U1262: fishing from the player's boat
        public Freesail Freesail { get; private set; } public Regatta Regatta { get; private set; } public Ownboat Ownboat { get; private set; } public Boatberth Boatberth { get; private set; }      // step U1256: the player's boat, and where it lies at anchor
        // the ways of the ships, which the anchorage keeps off
        IEnumerable<List<int>> Shipways() { yield return Ship?.Route(); if (Voyage == null) yield break; yield return Voyage.Path; int next = Voyage.NextLand(); if (next > 0) foreach (var b in Sites.List) if (b.T == "shipyard" && b.Done && !b.Ruin) yield return Voyage.Route(b, next); }
        public Vernissage Vernissage { get; private set; }      // step U1287: the neighbours look at a picture of the player's
        public Sandlife Sandlife { get; private set; }      // step U1285: a castle of sand on the beach
        public Seeklife Seeklife { get; private set; }      // step U1278: hide-and-seek with the children
        public Beaconlife Beaconlife { get; private set; }      // step U1277: an evening at the lighthouse
        public Skimlife Skimlife { get; private set; }      // step U1290: a flat stone hops over the bay
        public Garlandlife Garlandlife { get; private set; }      // step U1289: a wreath for a neighbour
        public Wooflife Wooflife { get; private set; }      // step U1276: a dog one plays with
        public Pusslife Pusslife { get; private set; }      // step U1275: a cat that is stroked
        public Honeylife Honeylife { get; private set; }      // step U1273: honey from one's own beehive
        int Combs() => Honeylife == null || Honeylife.Hives().Count == 0 ? -1 : Honeylife.Calls ? 1 : 0;
        public Skyfirelife Skyfirelife { get; private set; }      // step U1271: an evening with fireworks over the bay
        public Geodelife Geodelife { get; private set; }      // step U1269: opening stones at the quarry
        public Mowlife Mowlife { get; private set; }      // step U1268: mowing a meadow
        public Jamlife Jamlife { get; private set; }      // step U1265: cooking jam
        public Berrylife Berrylife { get; private set; }      // step U1264: picking berries
        public Wallcrew Wallcrew { get; private set; }      // step U1263: a wall beside a building site
        public Shipwrights Shipwrights { get; private set; }      // step U1260: the shipyard builds a ship
        public Marketlife[] Stallkeepers { get; private set; }      // step U1255: trade at the markets
        public Vatlife[] Vats { get; private set; } internal Vatcloths Vatcloths { get; private set; }      // step U1252: the weavers' fairs; the scarves drawn
        public Grovelife[] Dinners { get; private set; } public Hostbook Hosting { get; private set; }      // step U1251: the dinners in the festive groves; the player as their host
        public Ringlife[] Rings { get; private set; } public Ringbook Ringed { get; private set; }      // step U1250: those who throw rings in the yards for it; the player's own games
        // something under way on the water near a point: the trip's boat lets it pass (step U1231)
        bool Sails(double x, double z) => Passes(x, z) || Launched(x, z) || Returned(x, z);
        bool Launched(double x, double z) => Shipwrights != null && Shipwrights.Sails(out double a, out double b) && TerraMath.JsHypot(a - x, b - z) < 1.6;      // the ship that leaves the slip, and the one that has come back (steps U1260, U1261)
        List<double[]> Berthed() { var all = Moored(); if (Homecoming != null && Homecoming.Lies(out double x, out double z)) all.Add(new[] { x, z, Homecoming.OFF1 }); return all; }      // with a ship that has come back
        bool Returned(double x, double z) => Homecoming != null && Homecoming.St != "lies" && Homecoming.Here(out double a, out double b) && TerraMath.JsHypot(a - x, b - z) < 1.6;
        public Homecoming Homecoming { get; private set; }      // step U1261: the ships built here come back
        bool Passes(double x, double z)
        {
            bool By(double a, double b, double r) => TerraMath.JsHypot(a - x, b - z) < r; if (Ship != null && Ship.St != "away" && By(Ship.X, Ship.Z, 1.9) || Voyage != null && Voyage.St != "none" && By(Voyage.X, Voyage.Z, 1.9) || Landfall != null && Landfall.Boat != "" && By(Landfall.Bx, Landfall.Bz, 1.4) || Sailboat != null && Sailboat.K > .1 && By(Sailboat.X, Sailboat.Z, 1.4)) return true;
            if (Rowing != null) foreach (var b in Rowing.B) if (Rowing.On(b) && By(b.X, b.Z, .95)) return true; return false;
        }
        public Bakehour Bakehour { get; private set; }      // step U1242: the player bakes in the bakery
        public Pottery Pottery { get; private set; } public Potware Potware { get; private set; }     // step U1234: the player's own pots at the potter's wheel
        public Cruise Cruise { get; private set; }     // step U1231: the trip under sail from the boat station
        public Shorecast Shorecast { get; private set; }     // step U1233: fishing by the fishers' hut
        System.Collections.Generic.List<double[]> Anchored() { var all = Moored(); if (Boatberth != null && Boatberth.Quay != null) all.Add(new[] { Boatberth.Px, Boatberth.Pz, .85 }); if (Homecoming != null && Homecoming.Lies(out double x, out double z)) all.Add(new[] { x, z, Homecoming.OFF1 }); return all; }      // with the player's own boat
        System.Collections.Generic.List<double[]> Moored() { var all = new List<double[]>(); if (Fairway != null) foreach (var b in Fairway.Buoys) all.Add(new[] { b.X, b.Z, .72 }); if (Rowing != null) foreach (var b in Rowing.B) if (b.St == "moor") all.Add(new[] { b.X, b.Z, .85 }); return all; }      // what lies at anchor: x, z, how far one keeps off
        public Camplife Camplife { get; private set; }   // step U1229
        public Housewarming Housewarming { get; private set; }   // step U1209
        public BirthdayFeast Birthday { get; private set; } public Birthdays Birthdays { get; private set; } float bornAt;   // step U1213
        // step U1215: the party that has asked a child, null: none
        public Gathering FeastOf(Kids.Kid h) => Birthday != null && Birthday.Has(h) ? Birthday : Housewarming != null && Housewarming.Has(h) ? (Gathering)Housewarming : Sandlife != null && Sandlife.Has(h) ? Sandlife : Garlandlife != null && Garlandlife.Has(h) ? Garlandlife : Skimlife != null && Skimlife.Has(h) ? Skimlife : Vernissage != null && Vernissage.Has(h) ? Vernissage : Wooflife != null && Wooflife.Has(h) ? Wooflife : (Gathering)Square(h); Squarelife Square(Kids.Kid h) { if (Fables != null) foreach (var l in Fables) if (l.Has(h)) return l; if (Rings != null) foreach (var l in Rings) if (l.Has(h)) return l; if (Dinners != null) foreach (var l in Dinners) if (l.Has(h)) return l; if (Vats != null) foreach (var l in Vats) if (l.Has(h)) return l; if (Stallkeepers != null) foreach (var l in Stallkeepers) if (l.Has(h)) return l; if (Shipwrights != null && Shipwrights.Has(h)) return Shipwrights; return null; }
        // step U1214: the party that goes on now and can still be looked at, null: none
        public Gathering FeastNow => Birthday != null && Birthday.St != "off" && Birthday.St != "after" && Birthday.St != "bow" ? Birthday : Housewarming != null && Housewarming.St != "off" && Housewarming.St != "after" && Housewarming.St != "bow" ? (Gathering)Housewarming : null;
        public Landfall Landfall { get; private set; }   // step U1202: the boat that brings the newcomers
        public readonly List<ResidentScene> Scenes = new List<ResidentScene>();   // step U556 and on: scenes with one resident, drawn alike
        public TightRope TightRope { get; private set; }           // step U555: a resident walks a rope between two trees
        public BedWatering BedWatering { get; private set; }       // step U554: a resident waters a flower bed
        public TreePairs TreePairs { get; private set; }           // step U553: two trees to hang something between
        public TreeHammock TreeHammock { get; private set; }       // step U553: a resident swings in a hammock between two trees
        public Chronicle Chronicle { get; private set; }           // step U643: the settlement's chronicle and name
        public School School { get; private set; }                 // step U648: the lessons and the breaks
        public Lifestory Lives { get; private set; }               // step U1212: what is remembered of the residents and children
        public Doings Doings { get; private set; }                 // step U645: what a resident, a child or a dog is doing, in words
        public bool Signs;                                        // the signs of the map stand in for the page's yellow pins (step U717)
        public bool Photo;                                        // photo: the buttons and the markers are hidden (step U646)
        public HouseLife AtHome;                                  // those in the house whose roof is off (step U1187, Runtime/HomeView); null: no house is open
        public bool Quiet;                                        // a walk beside a resident: no ring and no markers either (step U875)
        public bool Unringed;                                      // step U1212: no ring round who is picked, their likeness is taken
        public Folk.Person Picked;                                // selF: the resident whose panel is open
        public Kids.Kid PickedKid;                                // or the child (step U716)
        public SightTouch Touch;                                  // or the animal (step U721), from ArtRevision 455
        public Tidings Tidings;                                   // what the messages tell of (step U829), as well
        public int PickedCell = -1;                               // or the cell of a touched tree or decoration (step U722)
        public Openings Openings { get; private set; }             // step U839: the buildings that have become possible
        public Wishes Wishes { get; private set; }                 // step U644: what the residents ask for
        public Onward Onward { get; private set; }                 // step U853: what to do after the campaign's feast
        public Groundwork Groundwork { get; private set; }         // step U885: a place made ready for a building; null on the page
        public Meanwhile Meanwhile { get; private set; }           // step U702: what to do while the clocks run
        public Barnfriends Stablemates { get; private set; }       // step U1221: the horses that know the player
        public Skyride Skyride { get; private set; }      // step U1240: the flight in the balloon
        // step U1265: a wedding or another scene is going on there
        bool Crowded(double x, double z) { foreach (var s in Scenes) { if (s.St == "off" || s == Jamlife || s == Mowlife || s == Geodelife || s == Skyfirelife || s == Honeylife || s == Pusslife || s == Wooflife || s == Seeklife || s == Sandlife || s == Garlandlife || s == Skimlife || s == Vernissage) continue; double a = s.X - x, b = s.Z - z; if (s is Wedding w) { a = w.Mx - x; b = w.Mz - z; } if (a * a + b * b < 3.2 * 3.2) return true; } return false; }
        // step U1265: a basket of berries for a jam has been picked, and there is a place for the fire
        bool Juicy() { if (Jamlife == null || !Jamlife.Calls) return false; var b = Berrybook.Read(PlayerPrefs.GetString(EarthTool.BERRIES, "")); for (int k = 0; k < Jamming.KINDS; k++) if (b.Of[k] > 0) return true; return false; }
        static readonly Amusements.Do[] FREEPLAYS = { Amusements.Do.Fly, Amusements.Do.Sail, Amusements.Do.Fish, Amusements.Do.Kite, Amusements.Do.Clay, Amusements.Do.Bed, Amusements.Do.Tube, 0, 0, Amusements.Do.Log, 0, 0, Amusements.Do.Bake, Amusements.Do.Harp, Amusements.Do.Tale, Amusements.Do.Rings, Amusements.Do.Dinner, Amusements.Do.Scarf, Amusements.Do.Stall, Amusements.Do.Boat, Amusements.Do.Regatta, Amusements.Do.Freesail, Amusements.Do.Ship, Amusements.Do.Walls, Amusements.Do.Berries, Amusements.Do.Jam, Amusements.Do.Mow, Amusements.Do.Stones, Amusements.Do.Skyfire, Amusements.Do.Honey, Amusements.Do.Cat, Amusements.Do.Dog, Amusements.Do.Beacon, Amusements.Do.Seek, Amusements.Do.Paint, Amusements.Do.Sand, Amusements.Do.Garland, Amusements.Do.Skim };      // in the order of Freetime.What
        public static Amusements.Do? Playable(int what) => what >= 0 && what < FREEPLAYS.Length && (what == 0 || FREEPLAYS[what] != 0) ? (Amusements.Do?)FREEPLAYS[what] : null;      // step U1280: and the other way round; null: the lines do not lead there
        public static int Freeplay(Amusements.Do what) => System.Array.IndexOf(FREEPLAYS, what);      // step U1279: which of them it is on the page «Занятия»
        public Artbook Art { get; private set; }      // step U1283: the player's own pictures; null before the new art
        // the cells of the easels one can see
        public List<int> Easels() { var L = new List<int>(); if (Folk != null && Lands != null) foreach (int c in Folk.CellsOf(Folk.T_EASEL)) if (!Lands.Hidden(c)) L.Add(c); return L; }
        internal Building ArtComes;      // step U1284: the house a picture is brought to just now
        internal System.Action<Artbook.Picture> ArtNew; public void ArtChanged(Artbook.Picture p) => ArtNew?.Invoke(p);
        int Freecount(Freetime.What w)
        {
            switch (w)
            {
                case Freetime.What.Fly: return Skyride != null ? Skyride.Log.Count : 0;
                case Freetime.What.Fish: return Fishmet();
                case Freetime.What.Kite: return Kite != null ? Kite.Book.Count : 0;
                case Freetime.What.Bake: return Bakehour != null ? Bakehour.Ever : 0;
                case Freetime.What.Harp: return Tunes != null ? Tunes.Count : 0;
                case Freetime.What.Tale: return Heard != null ? Heard.Count : 0;
                case Freetime.What.Rings: return Ringed != null ? Ringed.Best : 0;
                case Freetime.What.Dinner: return Hosting != null ? Hosting.Best : 0;
                case Freetime.What.Scarf: return Vats != null ? Vats[0].Book.Kinds : 0;
                case Freetime.What.Dog: return Woofbook.Read(PlayerPrefs.GetString(EarthTool.DOGS, "")).Tricks;
                case Freetime.What.Cat: return Catbook.Read(PlayerPrefs.GetString(EarthTool.CATS, "")).Friends;
                case Freetime.What.Honey: return Honeybook.Read(PlayerPrefs.GetString(EarthTool.HONEY, "")).Jars;
                case Freetime.What.Seek: return Seekbook.Read(PlayerPrefs.GetString(EarthTool.SEEK, "")).Finds;
                case Freetime.What.Skim: return Skimbook.Read(PlayerPrefs.GetString(EarthTool.SKIMS, "")).Throws;
                case Freetime.What.Garland: return Garlandbook.Read(PlayerPrefs.GetString(EarthTool.GARLANDS, "")).Woven;
                case Freetime.What.Sand: return Sandbook.Read(PlayerPrefs.GetString(EarthTool.SAND, "")).Castles;
                case Freetime.What.Paint: return Art != null ? Art.Painted : 0;
                case Freetime.What.Beacon: return Beaconbook.Read(PlayerPrefs.GetString(EarthTool.BEACON, "")).Ships;
                case Freetime.What.Skyfire: return Skybook.Read(PlayerPrefs.GetString(EarthTool.SKYFIRE, "")).Evenings;
                case Freetime.What.Stones: return Geodebook.Read(PlayerPrefs.GetString(EarthTool.STONES, "")).Stones;
                case Freetime.What.Mow: return Mowbook.Read(PlayerPrefs.GetString(EarthTool.MOWN, "")).Stacks;
                case Freetime.What.Jam: return Jambook.Read(PlayerPrefs.GetString(EarthTool.JAMS, "")).Jars;
                case Freetime.What.Berries: return Berrybook.Read(PlayerPrefs.GetString(EarthTool.BERRIES, "")).Bushes;
                case Freetime.What.Walls: return PlayerPrefs.GetInt(EarthTool.WALLED, 0);
                case Freetime.What.Ship: return Shipwrights != null ? Shipwrights.Ship.Gone : 0;
                case Freetime.What.Stall: return Stallkeepers != null ? Stallkeepers[0].Book.Served : 0;
                case Freetime.What.Clay: return Pottery != null ? Pottery.Ever : 0;
                case Freetime.What.Stars: return new Eyepiece(PlayerPrefs.GetInt(EarthTool.HEAVENS, 0)).Count;
                case Freetime.What.Horses: return Stablemates.Hearts(0) + Stablemates.Hearts(1) + Stablemates.Hearts(2);
                case Freetime.What.Log: return EarthTool.Lognews(Voyage);
                case Freetime.What.Rooms: return Peeks.Rooms;
                default: return 0;
            }
        }
        public Freetime Freetime { get; private set; }      // step U1241: everything the player can do with own hands
        public Ownbook Owns { get; private set; }      // step U1245: the player's own tunes
        IEnumerable<int> Lairs() { foreach (var s in Scenes) if (s is Dweller d) foreach (int c in d.Homes) yield return c; }      // step U1244
        public Kiteflight Kite { get; private set; }      // step U1239: the player's kite
        public Songlawn Songlawn { get; private set; } public Tunebook Tunes { get; private set; }      // step U1244: the player at the table harp, and what has been played
        public Ownbed Beds { get; private set; } public Bedplay Bedside { get; set; }      // step U1238: the flower beds the player has planted, and the one being looked at
        public Amusements Plays { get; private set; } string fishes; int fishmet;      // step U1236: what the player can do with own hands
        public int Fishmet() { string s = PlayerPrefs.GetString(EarthTool.CAUGHT, ""); if (s != fishes) { fishes = s; fishmet = Catch.Read(s).Met; } return fishmet; }
        int wheelCell = -1; float wheelNext;      // the first potter's wheel that can be seen, or −1; looked for anew every other second
        int bedcalls = -1; float bedcallsNext; int Bedcalls() { if (Time.unscaledTime < bedcallsNext) return bedcalls; bedcallsNext = Time.unscaledTime + 2; if (Beds == null) return bedcalls = -1; int call = Beds.Calls(out int c); return bedcalls = c < 0 ? -1 : call > 0 || Beds.At(c) == null ? call : -1; }
        public int Potterswheel() { if (wheelCell >= 0 && Land.Obj[wheelCell] == Folk.T_POTTER && !Lands.Hidden(wheelCell)) return wheelCell; if (Time.unscaledTime < wheelNext) return -1; wheelNext = Time.unscaledTime + 2; wheelCell = -1; for (int c = 0; c < Land.N && wheelCell < 0; c++) if (Land.Obj[c] == Folk.T_POTTER && !Lands.Hidden(c)) wheelCell = c; return wheelCell; }
        public Peeks Peeks { get; private set; }                   // step U1199: the houses seen from within
        public Notebook Notebook { get; private set; }             // step U642: the notebook of sightings
        public Meetings Meets { get; private set; }                // step U694: they come up to each other to talk
        public HomeWalks Walks { get; private set; }               // step U677: the free residents' walks home and to the neighbours
        public FallingStars FallingStars { get; private set; }     // step U626: a tap on one makes a wish
        public MushroomString MushroomString { get; private set; } // step U552: a resident hangs mushrooms to dry
        public Comet Comet { get; private set; }                   // step U551: a comet once a year (EveningView draws it)
        public Hail Hail { get; private set; }                     // step U550: hail in a summer thunderstorm
        public LunarEclipse LunarEclipse { get; private set; }     // step U549: the lunar eclipse (EveningView updates it after the moon)
        public Roosters Roosters { get; private set; }     // step U46: a rooster at each of those farms
        public Turkeys Turkeys { get; private set; }       // step U47: and a turkey
        public Hares Hares { get; private set; }           // step U144: the hares in the meadows
        public DeerHerd DeerHerd { get; private set; }     // step U145: the deer at the edge of the woods
        public Cats Cats { get; private set; }             // step U146: the cats by the houses
        public Flock Flock { get; private set; }           // step U147: the sheep by the weaver's and the farms
        public Ducks Ducks { get; private set; }           // step U148: the ducks by the shore
        public DuckFeeder DuckFeeder { get; private set; } // step U588: a resident who feeds them, the ones that eat dip their heads
        public Pigeons Pigeons { get; private set; }       // step U149: the doves over the dovecotes
        public Squirrels Squirrels { get; private set; }   // step U150: the squirrels on the trees near the camera
        public Swallows Swallows { get; private set; }     // step U151: the swallows over the summer meadows
        public Heron Heron { get; private set; }           // step U152: the heron at the low shore
        public Dragonflies Dragonflies { get; private set; }   // step U153: the dragonflies over the ponds
        public Woodpecker Woodpecker { get; private set; }     // step U154: the woodpecker on a tree near the houses
        public Gulls Gulls { get; private set; }               // step U155: the gulls over the water
        public Lilies Lilies { get; private set; }             // step U156: the water lilies on dug ponds
        public Frogs Frogs { get; private set; }               // step U157: the frogs on the lilies
        public Storks Storks { get; private set; }             // step U158: the storks at the stork nests
        public Owl Owl { get; private set; }                   // step U159: the owl in the evening
        public Bats Bats { get; private set; }                 // step U160: the bats over the hall
        public Hogs Hogs { get; private set; }                 // step U161: the hedgehogs by the bushes
        public Moths Moths { get; private set; }               // step U162: the moths round the lanterns
        public Fox Fox { get; private set; }                   // step U163: the fox mousing on the meadows
        public Dogs Dogs { get; private set; }                 // step U164: the dogs at the doghouses
        public Grasshoppers Grasshoppers { get; private set; } // step U165: the grasshoppers in the summer grass
        public Snails Snails { get; private set; }             // step U166: the snails after the rain
        public Bees Bees { get; private set; }                 // step U167: the bees at the beehives
        public Mushrooms Mushrooms { get; private set; }       // step U168: the mushrooms after the rain
        public SkyBirds SkyBirds { get; private set; }         // step U169: the birds over the village
        public Feeders Feeders { get; private set; }           // step U170: the birds at the feeders
        public Ducklings Ducklings { get; private set; }       // step U171: the ducklings
        public Murmur Murmur { get; private set; }             // step U172: the starlings' murmuration
        public Dolphins Dolphins { get; private set; }         // step U173: the dolphins
        public Whale Whale { get; private set; }               // step U520: a whale crossing the open sea
        public Beaver Beaver { get; private set; }             // step U174: the beaver at a dug pond
        public Reeds Reeds { get; private set; }               // step U175: the reeds at small ponds
        public Swans Swans { get; private set; }               // step U176: the swans
        public Crows Crows { get; private set; }               // step U177: the crows on the farm fields
        public Bear Bear { get; private set; }                 // step U178: the brown bear
        public Boar Boar { get; private set; }                 // step U179: the wild boars
        public Cows Cows { get; private set; }                 // step U180: the cows at the farms
        public Cuckoo Cuckoo { get; private set; }             // step U181: the cuckoo
        public Lark Lark { get; private set; }                 // step U182: the skylark
        public Magpie Magpie { get; private set; }             // step U183: the magpie and the coin
        public Nightingale Nightingale { get; private set; }   // step U184: the nightingale
        public Otter Otter { get; private set; }               // step U185: the otter
        public Kestrel Kestrel { get; private set; }           // step U186: the kestrel
        public Blackbird Blackbird { get; private set; }       // step U187: the blackbird
        public Kingfisher Kingfisher { get; private set; }     // step U188: the kingfisher
        public Wagtail Wagtail { get; private set; }           // step U189: the wagtail
        public Oriole Oriole { get; private set; }             // step U190: the golden oriole
        public Hoopoe Hoopoe { get; private set; }             // step U191: the hoopoe
        public Crabs Crabs { get; private set; }               // step U192: the crabs
        public Cormorant Cormorant { get; private set; }       // step U193: the cormorant
        public Sparrows Sparrows { get; private set; }         // step U194: the sparrows' dust bath
        public Lapwing Lapwing { get; private set; }           // step U195: the lapwing
        public Pheasant Pheasant { get; private set; }         // step U196: the pheasant
        public Striders Striders { get; private set; }         // step U197: the water striders
        public Terns Terns { get; private set; }               // step U198: the terns
        public Osprey Osprey { get; private set; }             // step U199: the osprey
        public Puddling Puddling { get; private set; }         // step U200: butterflies drinking at the water
        public Raccoon Raccoon { get; private set; }           // step U201: the raccoon washing its food
        public Mobbing Mobbing { get; private set; }           // step U202: crows mobbing a kite
        public Sousliks Sousliks { get; private set; }         // step U203: ground squirrels
        public CatHunt CatHunt { get; private set; }           // step U204: the cat and the sparrows
        public Grebes Grebes { get; private set; }             // step U205: great crested grebes
        public MooseSwim MooseSwim { get; private set; }       // step U206: a moose swims across
        public DogSwim DogSwim { get; private set; }           // step U207: the dog has a swim
        public CatKittens CatKittens { get; private set; }     // step U208: a cat carries her kittens
        public MagpieTease MagpieTease { get; private set; }   // step U209: magpies tease a dog
        public Roe Roe { get; private set; }                   // step U210: the roe doe and her fawn
        public Pelicans Pelicans { get; private set; }         // step U211: the pelicans fish in a horseshoe
        public DuckDabble DuckDabble { get; private set; }     // step U212: a duck up-ends to feed
        public Loon Loon { get; private set; }                 // step U213: the loon calls on the evening water
        public Midges Midges { get; private set; }             // step U214: midge columns over the grass
        public SquirrelTag SquirrelTag { get; private set; }   // step U215: squirrels play tag round a tree
        public Coots Coots { get; private set; }               // step U216: coots fight by a bank
        public LogTurtles LogTurtles { get; private set; }     // step U217: turtles bask on a log
        public Peacock Peacock { get; private set; }           // step U218: a peacock courts a peahen
        public CatUpTree CatUpTree { get; private set; }       // step U219: a dog chases a cat up a tree
        public FrogTraveller FrogTraveller { get; private set; }   // step U220: ducks carry the frog traveller on a twig
        public PassingShower PassingShower { get; private set; }   // step U221: a small cloud passes with a shower
        public Whitecaps Whitecaps { get; private set; }       // step U222: whitecaps run on the water in a strong wind
        public PinePollen PinePollen { get; private set; }     // step U223: the wind blows pollen off the conifers
        public Wisps Wisps { get; private set; }               // step U224: will-o'-the-wisps over the water at night
        public DogHedgehog DogHedgehog { get; private set; }   // step U225: the dog pricks its nose on a hedgehog
        public SquirrelMushrooms SquirrelMushrooms { get; private set; }   // step U226: a squirrel hangs mushrooms on a tree to dry
        public Waterspout Waterspout { get; private set; }     // step U227: a waterspout over the water
        public Jellyfish Jellyfish { get; private set; }       // step U228: jellyfish pulse under the water by the shore
        public PoplarFluff PoplarFluff { get; private set; }   // step U229: poplar fluff drifts and gathers
        public Nuthatch Nuthatch { get; private set; }         // step U230: the nuthatch runs head down a trunk
        public Nightjar Nightjar { get; private set; }         // step U231: the nightjar churrs at dusk
        public Chipmunk Chipmunk { get; private set; }         // step U232: the chipmunk stuffs its cheeks on a stump
        public Owlets Owlets { get; private set; }             // step U233: the owl feeds her owlets on a branch
        public Martins Martins { get; private set; }           // step U234: sand martins nest in a steep bank over the water
        public Sandpipers Sandpipers { get; private set; }     // step U235: a flock of sandpipers runs with the little waves
        public Goldeneye Goldeneye { get; private set; }       // step U236: goldeneye ducklings jump from a tree hole
        public Puffins Puffins { get; private set; }           // step U237: puffins on a sea bank fly out for fish
        public Glider Glider { get; private set; }             // step U238: a flying squirrel glides from tree to tree at dusk
        public Swifts Swifts { get; private set; }             // step U239: swifts race screaming over the roofs at dusk
        public Woodcock Woodcock { get; private set; }         // step U240: a woodcock rodes over the trees at dusk
        public Chafers Chafers { get; private set; }           // step U241: cockchafers buzz round a tree at dusk
        public Snake Snake { get; private set; }               // step U242: a grass snake basks on a boulder
        public Bittern Bittern { get; private set; }           // step U243: a bittern booms in the reeds
        public Badger Badger { get; private set; }             // step U244: a badger comes out of its sett at dusk
        public Lynx Lynx { get; private set; }                 // step U245: a lynx at the forest edge at dusk
        public Goldfinch Goldfinch { get; private set; }       // step U246: goldfinches on a thistle in late summer
        public Dew Dew { get; private set; }                   // step U247: dew on the morning grass
        public SunShower SunShower { get; private set; }       // step U248: a sun shower on a clear day
        public CloudShadows CloudShadows { get; private set; } // step U249: cloud shadows on a windy clear day
        public Monarchs Monarchs { get; private set; }         // step U250: monarch butterflies streaming over the Far land
        public Albatross Albatross { get; private set; }       // step U251: an albatross skimming the southern sea
        public Surf Surf { get; private set; }                 // step U252: surf on the southern beaches
        public Mantas Mantas { get; private set; }             // step U253: manta rays leaping off the southern shores
        public FlyingFish FlyingFish { get; private set; }     // step U254: flying fish gliding off the southern shores
        public Starfish Starfish { get; private set; }         // step U255: starfish, anemones and a crab in the southern shallows
        public Lotuses Lotuses { get; private set; }           // step U256: lotuses on the Far land lake
        public Capybaras Capybaras { get; private set; }       // step U257: a capybara family swimming in the Far land lake
        public Bustards Bustards { get; private set; }         // step U258: great bustards displaying on a Far land meadow
        public Rheas Rheas { get; private set; }               // step U259: a rhea father running with his chicks on a Far land meadow
        public Octopus Octopus { get; private set; }           // step U260: an octopus that inks and jets in the southern shallows
        public Brook Brook { get; private set; }               // step U261: the mountain brook of the Far land
        public Geyser Geyser { get; private set; }             // step U262: a geyser on the rocks of the Far land
        public FeatherGrass FeatherGrass { get; private set; } // step U263: feather grass on a meadow of the Far land
        public Tortoise Tortoise { get; private set; }         // step U264: a tortoise on a meadow of the Far land
        public Iguanas Iguanas { get; private set; }           // step U265: marine iguanas on the Bird Island beach
        public Penguins Penguins { get; private set; }         // step U266: penguins on the Bird Island going bathing in single file
        public Cicada Cicada { get; private set; }             // step U267: a cicada leaving its skin on a tree of the Far land
        public Orcas Orcas { get; private set; }               // step U268: orcas passing off the southern lands
        public WhaleShark WhaleShark { get; private set; }     // step U269: a whale shark feeding on plankton off the southern lands
        public Frigatebirds Frigatebirds { get; private set; } // step U270: frigatebirds displaying red pouches on the Bird Island
        public Condors Condors { get; private set; }           // step U271: a kettle of condors circling over the Far land
        public Hummingbirds Hummingbirds { get; private set; } // step U272: hummingbirds at the flowers of the Far land
        public Armadillos Armadillos { get; private set; }     // step U273: armadillos digging on a meadow of the Far land
        public Anteaters Anteaters { get; private set; }       // step U274: a giant anteater at termite mounds on the Far land
        public Ibises Ibises { get; private set; }             // step U275: scarlet ibises wading on the Far land shores
        public Toucans Toucans { get; private set; }           // step U276: toucans in the Far land trees
        public Capuchins Capuchins { get; private set; }       // step U277: capuchins cracking nuts in the Far land trees
        public Tapirs Tapirs { get; private set; }             // step U278: a tapir and her calf bathing on the Far land sea shore
        public Coatis Coatis { get; private set; }             // step U279: coatis walking the Far land meadow in single file
        public GoldenTrees GoldenTrees { get; private set; }   // step U280: golden ipe trees blooming on the Far land
        public Jaguar Jaguar { get; private set; }             // step U281: a jaguar fishing in the Far land shallows
        public LeafcutterAnts LeafcutterAnts { get; private set; }   // step U282: leafcutter ants carrying leaves on the Far land
        public Macaws Macaws { get; private set; }             // step U283: scarlet macaws at a clay lick on the Far land bank
        public Howlers Howlers { get; private set; }           // step U284: howler monkeys roaring in the Far land trees
        public RiverDolphins RiverDolphins { get; private set; }   // step U285: pink river dolphins in the Far land lake
        public Sloth Sloth { get; private set; }               // step U286: a sloth climbing down a Far land tree
        public BurrowingOwls BurrowingOwls { get; private set; }   // step U287: burrowing owls at their burrows on the Far land meadow
        public Harpy Harpy { get; private set; }               // step U288: a harpy eagle feeding its chick in a Far land tree
        Volcano volcano;                                      // step U972
        public Villagers Villagers { get; private set; }      // step U988: the people of the neighbouring villages; null in the world of the page's tests
        public Fairway Fairway { get; private set; }          // step U935; null in the world of the page's tests
        public ShipLamps ShipLamps { get; private set; }      // step U1207: the evening lights of the two ships
        public StrollLantern Lantern { get; private set; }    // step U973: of an evening walk; null in the world of the page's tests
        public SmokingHill SmokingHill { get; private set; }   // step U289: the smoking hill of the warm land
        public CoralReef CoralReef { get; private set; }       // step U290: corals and reef fish in the atoll's lagoon
        public WarmSpring WarmSpring { get; private set; }     // step U291: a warm spring at the foot of the smoking hill
        public HermitCrabs HermitCrabs { get; private set; }   // step U292: hermit crabs on the atoll's shore
        public FieryBrook FieryBrook { get; private set; }     // step U293: the fiery brook on the smoking hill
        public Chameleon Chameleon { get; private set; }       // step U294: a chameleon at the warm land's forest edge
        public ReefShark ReefShark { get; private set; }       // step U295: a reef shark in the atoll's lagoon
        public HillLightning HillLightning { get; private set; }   // step U296: little lightnings in the smoking hill's smoke
        public GlowMushrooms GlowMushrooms { get; private set; }   // step U297: glowing mushrooms in the warm land's forest
        public Pufferfish Pufferfish { get; private set; }     // step U298: a pufferfish in the atoll's lagoon
        public Hippo Hippo { get; private set; }               // step U299: a hippo in the warm land's lake
        public MorayEel MorayEel { get; private set; }         // step U300: a moray eel in the atoll's reef
        public Elephants Elephants { get; private set; }       // step U301: a cow elephant and her calf at the warm land's lake
        public Zebras Zebras { get; private set; }             // step U302: a herd of zebras on the warm land's meadow
        public Giraffes Giraffes { get; private set; }         // step U303: a giraffe and her young at the warm land's forest edges
        public ClownFish ClownFish { get; private set; }       // step U304: clownfish in a sea anemone in the atoll's lagoon
        public Meerkats Meerkats { get; private set; }         // step U305: meerkats at their burrows on the warm land's meadow
        public Cuttlefish Cuttlefish { get; private set; }     // step U306: a cuttlefish in the atoll's lagoon
        public Rhino Rhino { get; private set; }               // step U307: a rhinoceros and its oxpeckers on the warm land's meadow
        public Dugong Dugong { get; private set; }             // step U308: a dugong grazing seagrass in the atoll's lagoon
        public Warthogs Warthogs { get; private set; }         // step U309: a warthog sow and piglets at their burrow on the warm land's meadow
        public Weavers Weavers { get; private set; }           // step U310: weaver birds weaving hanging nests on a tree of the warm land
        public Parrotfish Parrotfish { get; private set; }     // step U311: two parrotfish biting the corals in the atoll's lagoon
        public Scarab Scarab { get; private set; }             // step U312: a dung beetle rolling its ball on the warm land's meadow
        public CoconutCrab CoconutCrab { get; private set; }   // step U313: a coconut crab cutting a coconut off the atoll's palm
        public Lioness Lioness { get; private set; }           // step U314: a lioness resting under a tree on the warm land while her cubs play
        public GardenEels GardenEels { get; private set; }     // step U315: garden eels rising out of the atoll lagoon's sand
        public Impalas Impalas { get; private set; }           // step U316: an impala herd leaping between two grounds on the warm land
        public GobyShrimp GobyShrimp { get; private set; }     // step U317: a goby and a pistol shrimp sharing a burrow in the atoll lagoon
        public Hornbill Hornbill { get; private set; }         // step U318: a hornbill feeding his mate walled up in a tree hollow on the warm land
        public Stingrays Stingrays { get; private set; }       // step U319: two stingrays buried in the atoll lagoon's sand
        public SecretaryBird SecretaryBird { get; private set; }   // step U320: a secretary bird stamping on grasshoppers on the warm land
        public Lionfish Lionfish { get; private set; }         // step U321: a lionfish by a coral in the atoll lagoon
        public BeeEaters BeeEaters { get; private set; }       // step U322: carmine bee-eaters on a dead tree on the warm land
        public MantisShrimp MantisShrimp { get; private set; } // step U323: a peacock mantis shrimp breaking snail shells in the atoll lagoon
        public Baboons Baboons { get; private set; }           // step U324: a baboon troop at a boulder on the warm land
        public FlyingFoxes FlyingFoxes { get; private set; }   // step U325: flying foxes hanging from the coconut crab's palm on the atoll
        public FishEagle FishEagle { get; private set; }       // step U326: an African fish eagle by the warm land's lake
        public FiddlerCrabs FiddlerCrabs { get; private set; } // step U327: fiddler crabs waving at their burrows on the atoll's beach
        public Jacanas Jacanas { get; private set; }           // step U328: jacanas on lily pads in the warm land's lake
        public Triggerfish Triggerfish { get; private set; }   // step U329: a triggerfish blowing over sea urchins in the atoll's lagoon
        public Agamas Agamas { get; private set; }             // step U330: agamas on boulders at the foot of the smoking hill
        public Tropicbirds Tropicbirds { get; private set; }   // step U331: tropicbirds diving for fish over the coral atoll
        public Sunbirds Sunbirds { get; private set; }         // step U332: sunbirds at a lion's-ear shrub on the warm land
        public CleanerStation CleanerStation { get; private set; }   // step U333: a grouper at the wrasses' cleaner station in the atoll's lagoon
        public Porcupine Porcupine { get; private set; }       // step U334: a porcupine chasing off a jackal in a warm-land clearing
        public Seahorses Seahorses { get; private set; }       // step U335: seahorses dancing in a seagrass tuft in the atoll's lagoon
        public Pangolin Pangolin { get; private set; }         // step U336: a pangolin at a termite mound that a honey badger cannot open
        public GiantClam GiantClam { get; private set; }       // step U337: a giant clam snapping shut in the atoll's lagoon
        public Leopard Leopard { get; private set; }           // step U338: a leopard on an acacia limb in the warm land's forest
        public Barracudas Barracudas { get; private set; }     // step U339: barracudas off the atoll's reef striking a sardine ball
        public BlackHeron BlackHeron { get; private set; }     // step U340: a black heron fishing under its wings in the warm lake
        public SeaKrait SeaKrait { get; private set; }         // step U341: a banded sea krait basking on the atoll shore's rocks
        public Galago Galago { get; private set; }             // step U342: a galago leaping between two trees of the warm land's forest at dusk
        public Squid Squid { get; private set; }               // step U343: reef squid off the atoll inking and jetting away from a jack
        public Hyraxes Hyraxes { get; private set; }           // step U344: rock hyraxes on the Smoky Hill hiding from a black eagle
        public SpinnerDolphins SpinnerDolphins { get; private set; }   // step U345: spinner dolphins off the atoll leaping and spinning
        public Okapi Okapi { get; private set; }               // step U346: an okapi stepping out of the warm land's forest to strip leaves
        public Hatchlings Hatchlings { get; private set; }     // step U347: sea turtle hatchlings running down the atoll's beach at dusk
        public Turacos Turacos { get; private set; }           // step U348: turacos hopping and flying between the warm land's crowns
        public Sunfish Sunfish { get; private set; }           // step U349: an ocean sunfish basking off the atoll, a gull pecking at it
        public Colobus Colobus { get; private set; }           // step U350: colobus monkeys leaping between the warm land's crowns
        public Tuna Tuna { get; private set; }                 // step U351: a tuna boil off the atoll, baitfish spraying out
        public Klipspringers Klipspringers { get; private set; }   // step U352: klipspringers hopping between tall rocks on the Smoky Hill
        public Shearwaters Shearwaters { get; private set; }   // step U353: shearwaters skimming the waves off the atoll, rafting on the sea
        public Vultures Vultures { get; private set; }         // step U354: vultures perching on the warm land's crowns and soaring
        public Sailfish Sailfish { get; private set; }         // step U355: a sailfish off the atoll, its sail up, leaping
        public Mongooses Mongooses { get; private set; }       // step U356: dwarf mongooses foraging round an old termite mound
        public GhostCrabs GhostCrabs { get; private set; }     // step U357: ghost crabs dashing about the atoll's beach
        public Aardvark Aardvark { get; private set; }         // step U358: an aardvark digging for ants at dusk
        public Breakers Breakers { get; private set; }         // step U762: the sea laps the beaches
        public GlowingSurf GlowingSurf { get; private set; }   // step U359: the atoll's surf glowing blue at dusk
        public Serval Serval { get; private set; }             // step U360: a serval pouncing in tall grass
        public YellowTangs YellowTangs { get; private set; }   // step U361: yellow tangs grazing on the atoll's outer reef
        public ManOWars ManOWars { get; private set; }         // step U365: a fleet of Portuguese man o' war drifting off the atoll
        public HumpheadWrasse HumpheadWrasse { get; private set; }   // step U367: a humphead wrasse swimming the atoll's outer reef, crunching urchins
        public Guineafowl Guineafowl { get; private set; }   // step U368: guineafowl pecking on the Smoky Hill's slope, dashing off in a race
        public HammerheadSharks HammerheadSharks { get; private set; }   // step U369: a school of hammerheads circling off the atoll, wheeling round
        public Chimpanzees Chimpanzees { get; private set; }   // step U370: a chimpanzee family on a warm-land crown, the youngster playing, a nest at dusk
        public Mudskippers Mudskippers { get; private set; }   // step U371: mudskippers skipping on the atoll's wet sand, males displaying
        public Turnstones Turnstones { get; private set; }   // step U372: turnstones running on the atoll's wet strip, flipping shells
        public Caracal Caracal { get; private set; }   // step U373: a caracal stalking the guineafowl, leaping after a fluttering bird
        public Geckos Geckos { get; private set; }   // step U374: day geckos on the coconut crab's palm, snapping up flies
        public LeopardTortoise LeopardTortoise { get; private set; }   // step U375: a leopard tortoise by the zebras, hiding in its shell
        public WhiteTerns WhiteTerns { get; private set; }   // step U376: white terns on an atoll tree, changing places on their egg
        public CattleEgrets CattleEgrets { get; private set; }   // step U377: cattle egrets walking by the elephant cow and riding her back
        public Drongo Drongo { get; private set; }   // step U378: a drongo by the meerkats, stealing their grubs with a false alarm
        public CrabPlover CrabPlover { get; private set; }   // step U379: a crab plover chasing the ghost crabs into their burrows
        public Oxpeckers Oxpeckers { get; private set; }   // step U380: oxpeckers riding the zebras
        public ReefHeron ReefHeron { get; private set; }   // step U381: a reef heron fishing in the shallows by the mudskippers
        public BatEaredFoxes BatEaredFoxes { get; private set; }   // step U382: two bat-eared foxes at the aardvark's burrow
        public BrownNoddies BrownNoddies { get; private set; }   // step U383: brown noddies fishing over the tuna boil
        public PiedKingfisher PiedKingfisher { get; private set; }   // step U384: a pied kingfisher hovering and plunging at the warm land's lake
        public Remoras Remoras { get; private set; }   // step U385: remoras riding the hammerheads
        public NileMonitor NileMonitor { get; private set; }   // step U386: a Nile monitor raiding the mongooses' mound
        public Sanderlings Sanderlings { get; private set; }   // step U387: sanderlings chasing the waves on the atoll
        public Ostriches Ostriches { get; private set; }   // step U388: a pair of ostriches with the zebras, the male dancing
        public PilotWhales PilotWhales { get; private set; }   // step U389: a family of pilot whales off the atoll
        public Hyenas Hyenas { get; private set; }   // step U390: two hyenas slinking up to the lioness and her cubs
        public Lorikeets Lorikeets { get; private set; }   // step U391: rainbow lorikeets in an atoll tree
        public DikDiks DikDiks { get; private set; }   // step U392: dik-diks at the giraffes' forest edge
        public FrigateRobber FrigateRobber { get; private set; }   // step U393: a frigatebird robbing the tropicbirds over the atoll
        public Termites Termites { get; private set; }   // step U394: a termite flight from the mongooses' mound
        public NicobarPigeons NicobarPigeons { get; private set; }   // step U395: Nicobar pigeons feeding under an atoll tree
        public FiscalShrike FiscalShrike { get; private set; }   // step U396: a fiscal shrike impaling grasshoppers on a warm-land bush
        public SeaTurtle SeaTurtle { get; private set; }   // step U397: a sea turtle laying her eggs on the hatchlings' beach at dusk
        public Baobab Baobab { get; private set; }   // step U398: a baobab on the warm meadow, its flowers visited by fruit bats at dusk
        public Cassiopea Cassiopea { get; private set; }   // step U399: upside-down jellyfish pulsing on the atoll lagoon's sand
        public Mousebirds Mousebirds { get; private set; }   // step U400: speckled mousebirds flying between three warm-land bushes
        public Boxfish Boxfish { get; private set; }   // step U401: yellow boxfish circling a coral head and blowing the lagoon's sand
        public Sandgrouse Sandgrouse { get; private set; }   // step U402: sandgrouse drinking at the warm spring, a male soaking his breast
        public MonkSeal MonkSeal { get; private set; }   // step U403: a monk seal sleeping on the hatchlings' beach and swimming now and then
        public Roller Roller { get; private set; }   // step U404: a lilac-breasted roller hunting from a warm-land bush and tumbling in display
        public SpinyLobsters SpinyLobsters { get; private set; }   // step U405: spiny lobsters marching in a queue between two lagoon corals
        public GroundSquirrels GroundSquirrels { get; private set; }   // step U406: Cape ground squirrels foraging by their burrows, tails up as sunshades
        public EagleRay EagleRay { get; private set; }   // step U407: a spotted eagle ray gliding round the atoll lagoon and digging in the sand
        public Hamerkop Hamerkop { get; private set; }   // step U408: a hamerkop wading the warm land's shallows and building its big nest
        public Trumpetfish Trumpetfish { get; private set; }   // step U409: a trumpetfish riding a parrotfish in the atoll lagoon and darting at damselfish
        public Sengis Sengis { get; private set; }   // step U410: two sengis dashing along bare trails between warm-land bushes and sweeping leaves off them
        public SeaCucumber SeaCucumber { get; private set; }   // step U411: a sea cucumber crawling on the atoll lagoon's floor with a pearlfish lodger
        public Queleas Queleas { get; private set; }   // step U412: a quelea flock rolling along a warm-land meadow
        public Needlefish Needlefish { get; private set; }   // step U413: needlefish cruising the atoll lagoon's surface and skipping across it
        public Kudu Kudu { get; private set; }   // step U414: greater kudu browsing at a warm-land forest edge and bounding to the trees
        public SeaHare SeaHare { get; private set; }   // step U415: a sea hare grazing on the atoll lagoon's floor, inking when a wrasse nips it
        public WildDogs WildDogs { get; private set; }   // step U416: a pack of wild dogs resting on a warm-land meadow and running a lap of it
        public Calf Calf { get; private set; }   // step U417: a calf following a farm's cow, bucking and suckling
        public SeabirdColony SeabirdColony { get; private set; }   // step U418: gulls and guillemots on the Bird Island's ledges, flying round it
        public RedDeer RedDeer { get; private set; }   // step U419: a stag, two hinds and a fawn grazing on the Far land, running from the view
        public ApiaryBees ApiaryBees { get; private set; }   // step U420: bees flying from the restored apiary's hives to the flowers
        public Beekeeper Beekeeper { get; private set; }   // step U421: the beekeeper working the restored apiary's hives
        public BirdWatcher BirdWatcher { get; private set; }   // step U422: the watcher at the restored bird station, following the colony's birds
        public Trout Trout { get; private set; }               // step U423: the trout leaping up the falls of the mountain brook
        public DeerDrink DeerDrink { get; private set; }       // step U424: the red deer led to drink at the mountain brook
        public FawnPlay FawnPlay { get; private set; }         // step U433: the red deer's fawn running laps round its mother, then suckling
        public BrookSpring BrookSpring { get; private set; }   // step U425: the spring at the source of the mountain brook
        public GreySeals GreySeals { get; private set; }       // step U426: grey seals lying, diving and calling on the Bird Island's shore
        public Skua Skua { get; private set; }                 // step U427: a skua robbing a gull of its fish over the Bird Island
        public Gannets Gannets { get; private set; }           // step U428: gannets diving for fish off the Bird Island
        public Eiders Eiders { get; private set; }             // step U429: eiders with their ducklings along the Bird Island's shore
        public GuillemotChick GuillemotChick { get; private set; }   // step U430: a guillemot chick jumping off the cliff to its father
        public EagleOwl EagleOwl { get; private set; }         // step U432: an eagle owl hooting on the Far land's highest rock near the view at dusk
        public BrookBear BrookBear { get; private set; }       // step U434: a brown bear catching the leaping trout at a fall of the mountain brook
        public SeaOtters SeaOtters { get; private set; }       // step U435: a raft of sea otters floating on their backs by the shore of the southern lands
        public Mouflons Mouflons { get; private set; }         // step U436: a band of mouflons on the Far land whose rams duel
        public Peregrines Peregrines { get; private set; }     // step U437: a pair of peregrines passing food in the air over the Bird Island
        public Pikas Pikas { get; private set; }               // step U438: two pikas making hay under a rock of the Far land
        public Dipper Dipper { get; private set; }             // step U439: a dipper diving in the mountain brook of the Far land
        public Lambs Lambs { get; private set; }               // step U440: lambs following the ewes at the weaver's or a farm
        public Brood Brood { get; private set; }               // step U441: a brood hen leading her chicks at the farm nearest the view
        public Anthills Anthills { get; private set; }         // step U442: anthills at the forest edges near the view
        public SprayRainbow SprayRainbow { get; private set; }   // step U431: a small rainbow in the spray of the brook's biggest fall near the view
        public Lovebirds Lovebirds { get; private set; }       // step U366: lovebirds preening in pairs on a warm-land crown, whirling round it
        public Cheetahs Cheetahs { get; private set; }         // step U362: a cheetah mother on a boulder, her cubs playing round it
        public CoralSpawning CoralSpawning { get; private set; }   // step U363: the lagoon's corals spawning at dusk
        public Gazelles Gazelles { get; private set; }         // step U364: Thomson's gazelles grazing and stotting on the Smoky Hill
        public FirePits FirePits { get; private set; }     // step U50: the fire pits in the evening
        public Pastimes Pastimes { get; private set; }     // step U51: the axes and the telescopes
        public Tables Tables { get; private set; }         // step U52: the checkers and the samovar
        public FishRacks FishRacks { get; private set; }   // step U53: the fish racks and the wind chimes
        public Crafts Crafts { get; private set; }         // step U54: the pottery wheel and the spinning wheel
        public Smithy Smithy { get; private set; }         // step U55: the anvil and the grindstone
        public Workbench Workbench { get; private set; }   // step U56: the workbench
        public Weaving Weaving { get; private set; }       // step U57: the loom and the basket maker's bench
        public Drops Drops { get; private set; }           // step U58: drops of water
        public Sweep Sweep { get; private set; }           // step U58: the well sweep
        public Archery Archery { get; private set; }       // step U59: the archery target
        public Easel Easel { get; private set; }           // step U61: the easel
        public Greenhouse Greenhouse { get; private set; } // step U61: the greenhouse
        public Gazebo Gazebo { get; private set; }         // step U62: the gazebo
        public Stage Stage { get; private set; }           // step U62: the stage with the balalaika
        public Gorodki Gorodki { get; private set; }       // step U63: gorodki
        public Puppets Puppets { get; private set; }       // step U64: the puppet theatre
        public IceCream IceCream { get; private set; }     // step U104: the ice-cream cart
        public Smoke Smoke { get; private set; }           // step U65: smoke puffs
        public Oven Oven { get; private set; }             // step U65: the outdoor oven
        public Banya Banya { get; private set; }           // step U66: the bath house
        public Chimneys Chimneys { get; private set; }     // step U71: chimney smoke
        public Story Story { get; private set; }           // step U67: the storyteller's bench
        public Waterwheel Waterwheel { get; private set; } // step U68: the water wheel
        public FishJumps FishJumps { get; private set; }   // step U69: jumping fish, splash rings
        public Jetty Jetty { get; private set; }           // step U70: fishing from the jetty
        public Kids Kids { get; private set; }             // step U72: the children
        public Bubbles Bubbles { get; private set; }       // step U102: the soap bubbles they blow
        public Hops Hops { get; private set; }             // step U103: the hopscotch they chalk
        public Nets Nets { get; private set; }             // step U106: the butterflies they catch
        public Tops Tops { get; private set; }             // step U110: their spinning tops
        public PaperBoats Papers { get; private set; }     // step U118: their paper boats
        public Pens Pens { get; private set; }             // step U75: the rabbits and the goat
        public Rides Rides { get; private set; }           // step U76: the rocking horse and the swing boat
        public Strides Strides { get; private set; }       // step U77: the giant strides and the stilts
        public RingToss RingToss { get; private set; }     // step U78: the ring toss
        public Weather Weather { get; private set; }       // step U79: rain and fog, the wind
        public Umbrellas Umbrellas { get; private set; }   // step U80: the residents' umbrellas
        public RainBarrel RainBarrel { get; private set; } // step U81: the rain barrel and the watering can
        public Rainbow Rainbow { get; private set; }       // step U82: the rainbow after the rain
        public Puddles Puddles { get; private set; }       // step U83: the puddles after the rain
        public Clods Clods { get; private set; }           // step U83: splashes, and the clods of step U84
        public Voyage Voyage { get; private set; }         // step U86: the shipyard's voyages to the lands under the clouds
        public Windmill Windmill { get; private set; }     // step U89: the windmill's cap and sails
        public TradeShip Ship { get; private set; }        // step U91: the trade ship with its rare decorations
        public Inn Inn { get; private set; }               // step U93: the travellers at the inn
        public Stable Stable { get; private set; }         // step U94: the stable's paddock horse
        public NHall NHall { get; private set; }           // step U96: the people's hall's flag and accordion player
        public Rowing Rowing { get; private set; }         // step U99: the boat station's rowing boats
        public int StartBuildings { get; private set; }   // the hall and the ruins; the player's buildings follow
        public Stock Stock => Works.Stock;
        public bool Loaded { get; private set; }          // the game came from a save
        IEnumerable<(int, bool)> Everybody() { for (int k = 0; k < Folk.People.Count; k++) if (!Folk.People[k].Away) yield return (k, false); foreach (var h in Kids.List) if (h.B != null) yield return (h.K, true); }      // step U1213
        public Away Welcome { get; private set; }         // step U710: what went on while the game was closed, null: nothing to tell
        public static string PendingToast;                // said by the next EarthTool, after «Начать мир заново»

        float saveT; string lastSave; bool saveOff;

        Material landMat, waterMat;
        Texture2D biomeMap;

        void BindBiomeMap()
        {
            biomeMap = new Texture2D(Land.W,Land.H,TextureFormat.RGBA32,false,true) {
                name = "Климат островов", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[Land.N];
            var weights = new double[4];
            for (int j=0; j<Land.H; j++)
                for (int i=0; i<Land.W; i++)
                {
                    LandSurface.BayWeights(i+.5,j+.5,weights,Land.ArtRevision);
                    pixels[Land.Idx(i,j)] = new Color((float)weights[1],(float)weights[2],(float)weights[3],(float)weights[0]);
                }
            biomeMap.SetPixels32(pixels);
            biomeMap.Apply(false,true);
            var inverseSize = new Vector4(1f/Land.W,1f/Land.H,0,0);
            foreach (var material in new[]{landMat,waterMat})
            {
                material.SetTexture("_Biomes",biomeMap);
                material.SetVector("_MapScale",inverseSize);
            }
        }

        // step U857 (Core/Lanes): what the paths are of, for Land.shader: the kind of every cell, and which way its planks lie
        Texture2D laneMap; Color32[] lanePx; byte[] laneKind, laneAcross; int laneVer = -1;
        void DrawLanes()
        {
            if (laneVer == Land.LaneVersion || landMat == null) return; laneVer = Land.LaneVersion;
            if (laneMap == null)
            {
                laneMap = new Texture2D(Land.W, Land.H, TextureFormat.RGBA32, false, true) { name = "Дорожки", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point }; lanePx = new Color32[Land.N]; laneKind = new byte[Land.N]; laneAcross = new byte[Land.N]; landMat.SetTexture("_LaneMap", laneMap);
            }
            Lanes.Fill(Land, laneKind, laneAcross); for (int c = 0; c < Land.N; c++) lanePx[c] = new Color32((byte)(laneKind[c] * 50), (byte)(laneAcross[c] * 255), 0, 255); laneMap.SetPixels32(lanePx); laneMap.Apply(false, false);
        }

        // step U982 (Core/Turf.Dry): how far inland each cell lies, for Land.shader, and how full of poppies and of cornflowers it is (Core/Glades), and in the fourth, the other way round, of golden grass (U985); looked over again when the ground has been raised or dug, or something built
        Texture2D inlandMap; Color32[] inlandPx; uint inlandOf;
        void DrawInland()
        {
            if (turf == null || landMat == null || inlandMap != null && Time.frameCount % 15 != 0) return; uint h = 2166136261; var heights = Land.Heights; for (int c = 0; c < heights.Length; c++) h = (h ^ (uint)(heights[c] + (Land.Bld[c] != 0 || Land.Path[c] != 0 ? 64 : 0))) * 16777619; if (inlandMap != null && h == inlandOf) return; inlandOf = h;
            if (inlandMap == null) { inlandMap = new Texture2D(Land.W, Land.H, TextureFormat.RGBA32, false, true) { name = "Вглубь от моря", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; inlandPx = new Color32[Land.N]; landMat.SetTexture("_Inland", inlandMap); }
            for (int c = 0; c < Land.N; c++) { double rich = Glades.Rich(Land, c, out int kind); if (rich <= 0 && (rich = Glades.Torches(Land, c)) > 0) kind = Lawn.POPPY;      // step U1011: the shader paints that field pink in the jungle
                byte v = Land.Bld[c] != 0 || Land.Path[c] != 0 ? (byte)0 : (byte)(rich * 255); inlandPx[c] = new Color32((byte)(turf.Dry(c) * 255), kind == Lawn.POPPY ? v : (byte)0, kind == Lawn.CORNFLOWER ? v : (byte)0, Land.Bld[c] != 0 || Land.Path[c] != 0 ? (byte)255 : (byte)(255 - 255 * Glades.Golden(Land, c))); } inlandMap.SetPixels32(inlandPx); inlandMap.Apply(false, false);
        }

        // step U750: the climate of the lands for one more material (the boulders'); false: not known yet
        public bool Climate(Material m) { if (biomeMap == null) return false; m.SetTexture("_Biomes", biomeMap); m.SetVector("_MapScale", new Vector4(1f / Land.W, 1f / Land.H, 0, 0)); return true; }

        // step U1105: whether an animal of the reef lives at a place
        bool ReefHome(double x, double z)
        {
            bool At(bool there, double hx, double hz, double r) => there && TerraMath.JsHypot(hx - x, hz - z) < r;
            return ClownFish != null && At(ClownFish.Init, ClownFish.X, ClownFish.Z, .30) || MorayEel != null && At(MorayEel.Init, MorayEel.Rx, MorayEel.Rz, .55) || GiantClam != null && At(GiantClam.Init, GiantClam.X, GiantClam.Z, .40) || Seahorses != null && At(Seahorses.Init, Seahorses.X, Seahorses.Z, .30)
                || GobyShrimp != null && At(GobyShrimp.Init, GobyShrimp.X, GobyShrimp.Z, .22) || MantisShrimp != null && At(MantisShrimp.Init, MantisShrimp.X, MantisShrimp.Z, .22) || Triggerfish != null && At(Triggerfish.Init, Triggerfish.X, Triggerfish.Z, .30);
        }

        void OnDestroy()
        {
            Potware?.Destroy(); Vatcloths?.Destroy();
            if (biomeMap != null) Destroy(biomeMap); if (laneMap != null) Destroy(laneMap); if (inlandMap != null) Destroy(inlandMap);
            if (seaMap != null) Destroy(seaMap);
            if (waterMat != null) Destroy(waterMat);
            if (landMat != null) Destroy(landMat);
        }
        readonly List<Chunk> chunks = new List<Chunk>();
        int chunksX, chunksZ;

        // step U864: what the pieces of the ground are written with; pieces of one size share it, for each has a copy of its own in its mesh
        sealed class Net { public Vector3[] V, Nrm; public Color32[] Col; public Vector2[] Uv; }
        readonly Dictionary<(int, int), Net> nets = new Dictionary<(int, int), Net>();
        Net NetOf(int na, int nb)
        {
            if (nets.TryGetValue((na, nb), out var net)) return net;
            return nets[(na, nb)] = new Net { V = new Vector3[na * nb], Nrm = new Vector3[na * nb], Col = new Color32[na * nb], Uv = new Vector2[na * nb] };
        }

        // step U892: every triangle of a piece; how its squares are cut follows the slopes (LandSurface.CutAcross)
        readonly List<int> whole = new List<int>();
        int CutsOf(Chunk ch)
        {
            int S = LandSurface.S, h = 17;
            for (int b = ch.J0 * S; b < ch.J1 * S; b++) for (int a = ch.I0 * S; a < ch.I1 * S; a++) h = unchecked(h * 31 + (Surface.CutAcross(b * Surface.NX + a) ? 7 : 1));
            return h;
        }
        void Whole(Chunk ch)
        {
            int S = LandSurface.S, na = (ch.I1 - ch.I0) * S + 1; whole.Clear();
            for (int b = ch.J0 * S; b < ch.J1 * S; b++) for (int a = ch.I0 * S; a < ch.I1 * S; a++) GroundNet.Two(whole, (b - ch.J0 * S) * na + a - ch.I0 * S, na, Surface.CutAcross(b * Surface.NX + a));
            ch.Mesh.SetTriangles(whole, 0, false);
        }

        sealed class Chunk
        {
            public int I0, J0, I1, J1;          // cells (I1, J1 exclusive)
            public Mesh Mesh;
            public Net Net;
            public int Cuts;                    // how the squares were cut when the triangles were given over
        }

        public static Vector3 ToWorld(double x, double y, double z) => new Vector3((float)x, (float)y, (float)-z);

        // Vector3.project(camera) for the prototype's checks of what is on screen: x and y from -1 to 1 across the view, z 1 when
        // the point is behind the camera or past its far plane (the prototype's z >= 1), else 0
        public static double[] OnScreen(double x, double y, double z)
        {
            var cam = Camera.main;
            if (cam == null) return new double[] { 0, 0, 0 };
            var v = cam.WorldToViewportPoint(ToWorld(x, y, z));
            return new double[] { v.x * 2 - 1, v.y * 2 - 1, v.z < cam.nearClipPlane || v.z > cam.farClipPlane ? 1 : 0 };
        }

        Turf turf;

        // step U683: what hides a place from the camera, put together again when something was asked after the land's things had changed
        ViewLine sight; int sightAs = -1; FloraView floraView; HeadlandGarden garden;
        // step U875: how far a camera can go from a point as drawn in a direction before it meets something
        SiteView siteView; DecorView decorView; double[] tallOf = new double[0]; float tallNext; System.Func<int, double> tall; System.Func<int, bool> walled;
        public double Open(double x, double y, double z, double ux, double uy, double uz, double far)
        {
            var s = SightNow(); return s == null ? far : s.Open(x, y, z, ux, uy, uz, far, .2, Tallness(), walled ??= c => Land.Bld[c] > 0 && Land.Bld[c] <= Sites.List.Count && System.Array.IndexOf(ViewLine.AIRY, Sites.List[Land.Bld[c] - 1].T) < 0);
        }
        // step U1097: the ground or the water at a place as drawn
        public double Floor(double x, double z) { TerraMath.Unwarp(x, z, out double gx, out double gz); return Land.Inb((int)System.Math.Floor(gx), (int)System.Math.Floor(gz)) ? System.Math.Max(LandShape.WATER, Land.SampleY(gx, gz)) : double.NaN; }
        public bool Barred(double x, double y, double z, double ux, double uz) { var s = SightNow(); return s != null && s.Barred(x, y, z, ux, uz); }      // step U1091
        public double Post(double x, double y, double z, out double px, out double pz) { px = pz = 0; var s = SightNow(); return s == null ? 9 : s.Post(x, y, z, out px, out pz); }
        public double Over(double x, double z, double r) { var s = SightNow(); return s == null ? LandShape.WATER : s.Over(x, z, r, Tallness()); }      // step U907
        // step U1090: how much of a place for a building is not seen from where the camera looks now
        // (kind: what shall stand there; a camp or a tea house to which nobody finds a way counts as far off, step U1246)
        public System.Func<int, int, double> Covered(double yaw, double pitch, string kind = null)
        {
            var s = Sites.Campaign.Active ? SightNow() : null; pitch = System.Math.Max(.6, pitch); System.Func<int, int, double> seen = null; if (s != null) seen = (i, j) => s.Covered(i, j, yaw, pitch);
            System.Func<int, int, bool> way = null; if (s != null && kind == Wayboard.KIND && Camplife != null) way = Camplife.Reached; if (s != null && kind == Teahouse.KIND && Tealife != null) way = Tealife.Reached; if (s != null && kind == Fableyard.KIND && Fables != null) way = Fables[0].Reached; if (s != null && kind == Ringyard.KIND && Rings != null) way = Rings[0].Reached; if (s != null && kind == Grovetable.KIND && Dinners != null) way = Dinners[0].Reached; if (s != null && kind == Vatyard.KIND && Vats != null) way = Vats[0].Reached; if (way == null) return seen; return (i, j) => seen(i, j) + (way(i, j) ? 0 : 3);
        }
        System.Func<int, double> Tallness()
        {
            if (siteView == null) siteView = GetComponent<SiteView>(); if (decorView == null) decorView = GetComponent<DecorView>();
            if (Time.time >= tallNext || tallOf.Length != Sites.List.Count) { tallNext = Time.time + 2; if (tallOf.Length != Sites.List.Count) tallOf = new double[Sites.List.Count]; for (int k = 0; k < tallOf.Length; k++) tallOf[k] = siteView != null ? siteView.Tall(Sites.List[k]) : 1.5; }
            tall ??= c => Land.Bld[c] > 0 ? Land.Bld[c] <= tallOf.Length ? tallOf[Land.Bld[c] - 1] : 1.5 : Land.Obj[c] >= 10 ? decorView != null ? decorView.Tall(Land.Obj[c]) : .55 : 0;
            return tall;
        }

        ViewLine SightNow()
        {
            if (Land.ArtRevision < 455) return null;
            if (floraView == null) floraView = GetComponent<FloraView>(); if (garden == null) garden = GetComponent<HeadlandGarden>(); if (siteView == null) siteView = GetComponent<SiteView>(); if (decorView == null) decorView = GetComponent<DecorView>();
            if (sight == null) sight = new ViewLine(Land);
            int now = (floraView != null ? floraView.Placed : 0) * 1009 + (garden != null ? garden.Placed : 0) + (decorView != null ? decorView.Placed : 0) * 7919 + Sites.Version * 104729; if (now == sightAs) return sight;
            sightAs = now; sight.Clear(); if (floraView != null) floraView.Into(sight); if (garden != null) garden.Into(sight); if (decorView != null) decorView.Into(sight); if (siteView != null) siteView.Into(sight); return sight;
        }

        void Awake()
        {
            var json = Resources.Load<TextAsset>("TerraMir/world-u455");
            if (json == null) { Debug.LogError("TerraMir: Resources/TerraMir/world.json is missing"); enabled = false; return; }
            World = JsonUtility.FromJson<WorldData>(json.text);
            Land = LandShape.FromWorld(World);
            BuildingView.Soft = Land.ArtRevision >= 455;   // step U696
            if (BuildingView.Soft) PeltView.Lay();         // step U996
            if (Land.ArtRevision >= 455) { turf = new Turf(Land); Land.Turf = turf.Green; Land.Dry = turf.Dry; Land.Pads = new Pads(Land); Land.Under = new Undergrowth(Land); Land.Roomy = true; Land.Planks = c => Sites != null && Sites.Works.VillageCell(c); }   // step U682: the beach is not a meadow
            Surface = new LandSurface(Land, false); Land.Sound(0, Land.W - 1, 0, Land.H - 1);
            Lands = Lands.FromWorld(World, Land); if (Land.ArtRevision >= 455) Land.Garden = HeadlandPlanting.Cells(Land, Lands);
            // A new game starts with wood 10, stone 0, food 6 (as in the prototype); stone for the earthworks comes
            // from boulders the residents clear (step U10).
            Works = new Earthworks(Land, Lands, Surface);
            // buildings[] of a new game in the prototype's order: the hall first, then the ruins
            Sites = new Construction(Land, Lands, Works);
            var bytes = Resources.Load<TextAsset>("TerraMir/buildings448");
            if (bytes == null) Debug.LogError("TerraMir: Resources/TerraMir/buildings.bytes is missing");
            else
            {
                foreach (var b in BuildingMesh.Read(bytes.bytes))
                    if (b.I >= 0) Sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            }
            StartBuildings = Sites.List.Count;
            int hallI = Sites.Hall != null ? Sites.Hall.I : 12, hallJ = Sites.Hall != null ? Sites.Hall.J : 13;
            Folk = new Folk(Land, Lands, hallI, hallJ, 74, Works.Stock) { Sites = Sites };
            Sites.Folk = Folk;
            Folk.EarthBusy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c);
            Folk.Bay = new Bay(Land, Sites, Works.Stock) { Folk = Folk };   // step U20: the crossing to the fishers
            Folk.Journal = new Journal(Land, Lands, Works, Sites, Folk);    // step U22: goals and deeds
            Discovery = new Discovery(Land, Lands, Sites, Works.Stock);     // step U24: the island behind the clouds
            Bridges = new Bridges(Land, Lands, Works.Stock);                // step U32
            Stairs = new Stairs(Land, Lands, Works.Stock) { GateLast = cs => Sites.GateLast(cs) };                  // step U33
            var decorJson = Resources.Load<TextAsset>("TerraMir/decor");     // step U42: the decorations
            if (decorJson == null) Debug.LogError("TerraMir: Resources/TerraMir/decor.json is missing");
            Decor = new Decor(decorJson != null ? JsonUtility.FromJson<DecorSet>(decorJson.text) : new DecorSet { kinds = new DecorKind[0], groups = new DecorGroup[0], fresh = new string[0] }, Land, Lands, Sites);
            Decor.Unseat = Folk.Unseat; Folk.Lifted = () => Decor.Lifted;   // step U48: resting at the decorations
            Folk.ShoreRot = Decor.WaterRot; Folk.LowShore = Decor.LowShore;  // step U68: the water wheel faces the water
            Folk.Eve = () => EveningView.Eve;                               // step U49: the hammock is not for the evening
            Weather = new Weather();                                        // step U79
            Folk.Rain = Weather.Rain;                                       // step U80: the residents' doings in the rain
            Umbrellas = new Umbrellas(Folk);                                // step U80
            Rainbow = new Rainbow();                                        // step U82
            Puddles = new Puddles(Land, Lands, Sites) { RainNow = Weather.RainNow };   // step U83
            Clods = new Clods(); Works.Clods = Clods;                       // step U83, U84
            FirePits = new FirePits(Folk, Land, Lands) { Rain = Weather.Rain };   // step U50
            Pastimes = new Pastimes(Folk, Lands);                           // step U51
            Tables = new Tables(Folk, Land, Lands, Decor);                  // step U52
            FishRacks = new FishRacks(Folk, Lands, Decor) { NearCam = Tables.NearCam, Wind = Tables.Wind, Rain = () => Weather.IsRain && Weather.K >= .3 };   // step U53
            Crafts = new Crafts(Folk, Lands) { NearCam = Tables.NearCam };                                   // step U54
            if (Land.ArtRevision >= 455) { Bakehour = new Bakehour(); Bakehour.Read(PlayerPrefs.GetString(EarthTool.LOAVES, "")); Pottery = new Pottery(); Pottery.Read(PlayerPrefs.GetString(EarthTool.POTS, "")); Crafts.Lesson = Pottery; Potware = new Potware(); Beds = new Ownbed(Land, () => Sites.NowSeconds()) { Open = c => !Lands.Hidden(c) }; Decor.Moved = Beds.Moved; Decor.Laid = Beds.Laid; }      // steps U1234, U1238
            Smithy = new Smithy(Folk, Lands, Decor) { NearCam = Tables.NearCam };                            // step U55
            Workbench = new Workbench(Folk, Land, Lands, Decor) { NearCam = Tables.NearCam };                // step U56
            Weaving = new Weaving(Folk, Lands) { NearCam = Tables.NearCam }; if (Land.ArtRevision >= 455) Weaving.Season = () => UnityEngine.Random.Range(0, 3);   // step U910: flowers, berries, apples
                                                                                                                                   // step U57
            Drops = new Drops();                                                                             // step U58
            Sweep = new Sweep(Folk, Land, Lands, Decor) { NearCam = Tables.NearCam, Drops = Drops };         // step U58
            RainBarrel = new RainBarrel(Folk, Land, Lands, Decor) { RainK = () => Weather.IsRain ? Weather.K : 0, NearBy = Tables.NearBy, NearCam = Tables.NearCam, Drops = Drops };   // step U81
            Archery = new Archery(Folk, Land, Lands) { NearCam = Tables.NearCam };                           // step U59
            Easel = new Easel(Folk) { NearCam = Tables.NearCam }; if (Land.ArtRevision >= 455) { Easel.Subject = (c, before) => Canvases.Next(Land, c, EveningView.Eve, before); Art = Artbook.Read(PlayerPrefs.GetString(EarthTool.ART, "")); Easel.Own = c => Art.At(c) != null; Folk.Hangs = Easel.Own; }   // step U1029
                                                                                                             // step U61
            Greenhouse = new Greenhouse(Folk);                                                               // step U61
            Gazebo = new Gazebo(Folk);                                                                       // step U62
            Stage = new Stage(Folk, Lands) { NearCam = Tables.NearCam };                                     // step U62
            Gorodki = new Gorodki(Folk, Lands) { NearCam = Tables.NearCam };                                 // step U63
            Puppets = new Puppets(Folk, Lands) { NearCam = Tables.NearCam };                                 // step U64
            IceCream = new IceCream(Folk, Lands) { NearCam = Tables.NearCam };                               // step U104
            Smoke = new Smoke(Land.ArtRevision >= 455 ? 110 : Smoke.SMOKE_N) { Wind = Tables.Wind };                                                        // step U65
            Oven = new Oven(Folk, Land, Lands) { NearCam = Tables.NearCam, Smoke = Smoke };                  // step U65
            Banya = new Banya(Folk, Land, Lands) { Smoke = Smoke };                                          // step U66
            var eveJson = Resources.Load<TextAsset>("TerraMir/evening");                                    // step U71: CHIMNEY
            Chimneys = new Chimneys(eveJson != null ? JsonUtility.FromJson<EveningSet>(eveJson.text) : null, Sites, Land, Lands) { Smoke = Smoke };
            Story = new Story(Folk) { Told = c => Kids.List.Exists(h => h.St == "play" && h.Pk == 88 && h.Play == c) };                                                                         // step U67
            FishJumps = new FishJumps(Land, Lands, Sites) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ };   // step U69
            Jetty = new Jetty(Folk, FishJumps);                                                              // step U70
            Pens = new Pens(Folk, Land, Lands) { NearCam = Tables.NearCam, Rain = Weather.Rain };           // step U75
            Rides = new Rides(Folk, Land, Lands);                                                             // step U76
            Strides = new Strides(Folk, Land, Lands) { NearCam = Tables.NearCam };                          // step U77
            RingToss = new RingToss(Folk, Lands) { NearCam = Tables.NearCam };                              // step U78
            Bubbles = new Bubbles { Wind = Tables.Wind, ChronOnce = Folk.ChronOnce };                        // step U102
            Hops = new Hops(Land, Lands) { ChronOnce = Folk.ChronOnce, NearCam = Tables.NearCam, Rain = Weather.Rain };   // step U103
            Nets = new Nets { ChronOnce = Folk.ChronOnce, NearCam = Tables.NearCam };                        // step U106
            Tops = new Tops(Land) { ChronOnce = Folk.ChronOnce };                                             // step U110
            Papers = new PaperBoats(Land, Sites, Tables.Wind) { ChronOnce = Folk.ChronOnce, Ripple = FishJumps.Ripple };   // step U118
            Kids = new Kids(Folk, Land, Lands, Sites) { Sidestep = Land.ArtRevision >= 455 ? new Elbows(Land).Child : null, Fair = true, Eve = () => EveningView.Eve, RainNow = Weather.RainNow, Rain = Weather.Rain, Puddles = Puddles, Clods = Clods, Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c), Pens = Pens, Rides = Rides, Strides = Strides, RingToss = RingToss, Bubbles = Bubbles, Wind = Tables.Wind, Hops = Hops, IceCream = IceCream, Nets = Nets, Leapfrog = true, RollHoops = true, Tops = Tops, PaperPlanes = true, Balls = true, PlayTag = true, PlayBlind = true, Puppets = Puppets, StoryWalk = true, PlayHide = true, NearCam = Tables.NearCam, Papers = Papers, PlaySack = true, PlayMor = true, PlayRez = true, PlayKar = true, PlayRuc = true, PlayGus = true, PlayTel = true, PlaySht = true, PlayCep = true, PlayUdo = true, PlayKosh = true, PlayLap = true, PlayGrl = true, PlayZay = true, Murk = Weather.Murk, PlayVyb = true, PlayMel = true, PlayHut = true, PlayLsh = true, PlayWhb = true, PlayBrz = true, PlayTdp = true, PlayCastle = true, PlaySkip = true, PlayKite = true, PlayChz = true, RainK = () => Weather.IsRain ? Weather.K : 0, SummerSp = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), Ripple = FishJumps.Ripple, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ, CamYaw = () => Tables.CamYaw, CamDist = () => Tables.CamDist, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ };   // step U72
            IceCream.KidWaits = Kids.ConeWait;                                                             // step U105: the seller serves the children too
            Waterwheel = new Waterwheel(Folk, Lands) { NearCam = Tables.NearCam, Ripple = FishJumps.Ripple, Decor = Decor };   // step U68, U69
            Hens = new Hens(Land, Lands, Sites) { Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c) };
            Hawk = new Hawk(Land, Lands, Sites, Hens) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPitch = () => Tables.CamPitch,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Clock = () => Time.time, ChronOnce = Folk.ChronOnce };   // step U521
            Hens.Hiding = Hawk.Hides;
            FarmPigs = new FarmPigs(Land, Lands, Sites, Folk, Hens) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, Clock = () => Time.time,
                Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c), FolkNear = (x, z) => Folk.People.FindAll(f => System.Math.Sqrt((f.X - x) * (f.X - x) + (f.Z - z) * (f.Z - z)) < 1.2).Count, ChronOnce = Folk.ChronOnce };   // step U522
            Roosters = new Roosters(Hens) { ChronOnce = Folk.ChronOnce };
            Turkeys = new Turkeys(Hens)
            {
                ChronOnce = Folk.ChronOnce, Talks = true,   // Talks: step U632
                Walker = (tx, tz) => Folk.People.Exists(f => f.State == "walk" && (f.X - tx) * (f.X - tx) + (f.Z - tz) * (f.Z - tz) < 1.2 * 1.2)
            };
            Hares = new Hares(Land, Lands, Folk) { Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c) };   // step U144
            DeerHerd = new DeerHerd(Land, Lands, Folk) { Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c), Eve = () => EveningView.Eve };   // step U145
            Cats = new Cats(Land, Lands, Sites) { Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c) };   // step U146
            Catfly = new CatButterfly(Land, Lands, Sites, Cats) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U523
            Cats.Hunting = Catfly.Hunt;
            Flock = new Flock(Land, Lands, Sites) { Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c) };   // step U147
            Ducks = new Ducks(Land, Lands, hallI, hallJ) { Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c) };   // step U148
            Pigeons = new Pigeons(Land, Lands) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Rot = Decor.Rot, ChronOnce = Folk.ChronOnce };   // step U149
            Squirrels = new Squirrels(Land, Lands, Folk) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, ChronOnce = Folk.ChronOnce };   // step U150
            Swallows = new Swallows(Land) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, Ok = Hares.Ok, ChronOnce = Folk.ChronOnce }; if (Land.ArtRevision >= 455) Swallows.Over = Over;   // steps U151, U923
            Heron = new Heron(Land, Lands, Folk) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, LowShore = Decor.LowShore, WaterRot = Decor.WaterRot, ChronOnce = Folk.ChronOnce };   // step U152
            Dragonflies = new Dragonflies(Land, Lands) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, Water = Sites.WaterAt, ChronOnce = Folk.ChronOnce };   // step U153
            Woodpecker = new Woodpecker(Land, Lands, Folk, Squirrels) { CamDist = () => Tables.CamDist, Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamYaw = () => Tables.CamYaw, ChronOnce = Folk.ChronOnce };   // step U154
            Gulls = new Gulls(Land, Lands) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, Water = Sites.WaterAt, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U155
            Lilies = new Lilies(Land, Lands) { Water = Sites.WaterAt };   // step U156
            Frogs = new Frogs(Land, Lilies) { Eve = () => EveningView.Eve, Splash = c => Clods.Spawn(Land, c), ChronOnce = Folk.ChronOnce };   // step U157
            Storks = new Storks(Land, Lands) { Eve = () => EveningView.Eve, ChronOnce = Folk.ChronOnce };   // step U158
            Owl = new Owl(Land, Lands, Folk) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, ChronOnce = Folk.ChronOnce };   // step U159
            Bats = new Bats(Land, hallI, hallJ) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, ChronOnce = Folk.ChronOnce };   // step U160
            Hogs = new Hogs(Land, Lands) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, ChronOnce = Folk.ChronOnce };   // step U161
            Moths = new Moths(Land, Lands) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, ChronOnce = Folk.ChronOnce };   // step U162
            Fox = new Fox(Land, Folk, Hares) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Grass = Clods.Grass, ChronOnce = Folk.ChronOnce };   // step U163
            Dogs = new Dogs(Land, Lands, Folk, Kids) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c), Lifted = () => Decor.Lifted, ChronOnce = Folk.ChronOnce };   // step U164
            Grasshoppers = new Grasshoppers(Land, Lands) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U165
            Snails = new Snails(Land, Lands, Sites) { Raining = () => Weather.IsRain, RainK = () => Weather.IsRain ? Weather.K : 0, ChronOnce = Folk.ChronOnce };   // step U166
            Bees = new Bees(Land, Lands) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0 };   // step U167
            Mushrooms = new Mushrooms(Land, Lands, Sites) { RainK = () => Weather.IsRain ? Weather.K : 0 };   // step U168
            SkyBirds = new SkyBirds { RainK = () => Weather.IsRain ? Weather.K : 0 };   // step U169
            Feeders = new Feeders(Land, Lands, Folk) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0 };   // step U170
            Ducklings = new Ducklings(Ducks) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), ChronOnce = Folk.ChronOnce };   // step U171
            Murmur = new Murmur { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U172
            Dolphins = new Dolphins(Land, Lands, Sites) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, Ripple = FishJumps.Ripple, Drops = Drops, ChronOnce = Folk.ChronOnce };   // step U173
            Whale = new Whale(Land, Lands, Sites) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WindA = () => Tables.Wind.A, WindS = () => Tables.Wind.S, DolphinsOut = () => Dolphins.Pod != null, Project = OnScreen, Ripple = FishJumps.Ripple, Drops = Drops, ChronOnce = Folk.ChronOnce };   // step U520
            Beaver = new Beaver(Land, Lands, Sites, Decor, Lilies) { NearCam = Tables.NearCam, WorldV = () => Works.Version + Sites.Version + Land.BridgeVersion, Ripple = FishJumps.Ripple, Splash = (x, z) => Dolphins.Splash(x, z, Waterwheel.WaterY(Time.time)), ChronOnce = Folk.ChronOnce };   // step U174
            Reeds = new Reeds(Land, Lands) { WorldV = () => Works.Version + Sites.Version + Land.BridgeVersion, Wind = Tables.Wind, ChronOnce = Folk.ChronOnce };   // step U175
            Swans = new Swans(Land, Lands, Reeds) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U176
            Crows = new Crows(Land, Lands, Sites, Folk) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U177
            Bear = new Bear(Land, Lands) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U178
            Boar = new Boar(Land, Folk, Bear) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), Eve = () => EveningView.Eve, ChronOnce = Folk.ChronOnce };   // step U179
            Cows = new Cows(Land, Lands, Sites, Flock) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U180
            double room = Land.ArtRevision >= 455 ? .55 : 1;   // step U901
            RoosterFight = new RoosterFight(Land, Lands, Sites, Hens, Roosters)
            {
                Eager = Land.ArtRevision >= 455,
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen,
                FolkNear = (x, z) => Folk.People.Exists(f => TerraMath.JsHypot(f.X - x, f.Z - z) < 1.2 * room),
                Crowded = (x, z) => Turkeys.List.Exists(q => q.B != null && q.Ok && TerraMath.JsHypot(q.X - x, q.Z - z) < .8 * room) || Cows.List.Exists(q => q.B != null && q.Ok && TerraMath.JsHypot(q.X - x, q.Z - z) < 1.1 * room)
                                    || Flock.List.Exists(q => q.B != null && q.Ok && TerraMath.JsHypot(q.X - x, q.Z - z) < .9 * room),
                BearNear = (x, z) => Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < 3.5, ChronOnce = Folk.ChronOnce
            };   // step U524
            Roosters.Fighting = RoosterFight.Fighting;
            Cuckoo = new Cuckoo(Land, Lands, Folk, Sites, Squirrels, Owl, Woodpecker) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, ChronOnce = Folk.ChronOnce };   // step U181
            Lark = new Lark(Land, Lands, Folk) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Wind = Tables.Wind, ChronOnce = Folk.ChronOnce };   // step U182
            Magpie = new Magpie(Land, Lands, Folk, Owl) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce };   // step U183
            Nightingale = new Nightingale(Land, Lands, Folk) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce };   // step U184
            Otter = new Otter(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U185
            Kestrel = new Kestrel(Land, Lands, Folk) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Storm = () => Weather.Cur == "storm", CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, Wind = Tables.Wind, ChronOnce = Folk.ChronOnce };   // step U186
            Blackbird = new Blackbird(Land, Lands, Folk) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Storm = () => Weather.Cur == "storm", CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U187
            Kingfisher = new Kingfisher(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U188
            Wagtail = new Wagtail(Land, Lands, Folk) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U189
            Oriole = new Oriole(Land, Lands, Folk, Squirrels, Owl, Woodpecker, Cuckoo) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, ChronOnce = Folk.ChronOnce };   // step U190
            Hoopoe = new Hoopoe(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Storm = () => Weather.Cur == "storm", CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U191
            Crabs = new Crabs(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, WaterRot = Decor.WaterRot, ChronOnce = Folk.ChronOnce };   // step U192
            Cormorant = new Cormorant(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U193
            Sparrows = new Sparrows(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, DampK = () => Weather.IsRain || Weather.Cur == "storm" || Weather.Cur == "fog" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U194
            Lapwing = new Lapwing(Land, Lands, Folk, Sites) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Storm = () => Weather.Cur == "storm", CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U195
            Pheasant = new Pheasant(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Storm = () => Weather.Cur == "storm", CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U196
            Striders = new Striders(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, Wind = Tables.Wind, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U197
            Terns = new Terns(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, SwanNear = (x, z) => Swans != null && Swans.St != "off" && (TerraMath.JsHypot(Swans.A.X - x, Swans.A.Z - z) < 3 || TerraMath.JsHypot(Swans.B.X - x, Swans.B.Z - z) < 3), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U198
            Osprey = new Osprey(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Crowded = (x, z) => Swans != null && Swans.St != "off" && (TerraMath.JsHypot(Swans.A.X - x, Swans.A.Z - z) < 3 || TerraMath.JsHypot(Swans.B.X - x, Swans.B.Z - z) < 3) || Terns != null && Terns.St != "off" && TerraMath.JsHypot(Terns.Cx - x, Terns.Cz - z) < 4, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U199
            Puddling = new Puddling(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ReedNear = (x, z) => Reeds != null && Reeds.List.Exists(r => TerraMath.JsHypot(r.X - x, r.Z - z) < 1.1), ChronOnce = Folk.ChronOnce };   // step U200
            Raccoon = new Raccoon(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U201
            Mobbing = new Mobbing(Land) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U202
            Sousliks = new Sousliks(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, ChronOnce = Folk.ChronOnce };   // step U203
            CatHunt = new CatHunt(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, Busy = (x, z) => Sousliks != null && Sousliks.St != "off" && TerraMath.JsHypot(Sousliks.Mx - x, Sousliks.Mz - z) < 4, ChronOnce = Folk.ChronOnce };   // step U204
            Grebes = new Grebes(Land, Lands, Sites) { Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, SwanNear = (x, z) => Swans != null && Swans.St != "off" && (TerraMath.JsHypot(Swans.A.X - x, Swans.A.Z - z) < 2.2 || TerraMath.JsHypot(Swans.B.X - x, Swans.B.Z - z) < 2.2), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U205
            MooseSwim = new MooseSwim(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U206
            DogSwim = new DogSwim(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, Busy = (x, z) => Raccoon != null && Raccoon.St != "off" && TerraMath.JsHypot(Raccoon.Ex - x, Raccoon.Ez - z) < 4, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U207
            CatKittens = new CatKittens(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, Busy = (x, z) => Dogs != null && Dogs.List.Exists(d => d.Ok && TerraMath.JsHypot(d.X - x, d.Z - z) < 3) || CatHunt != null && CatHunt.St != "off" && TerraMath.JsHypot(CatHunt.M[0] - x, CatHunt.M[1] - z) < 4 || Sousliks != null && Sousliks.St != "off" && TerraMath.JsHypot(Sousliks.Mx - x, Sousliks.Mz - z) < 4, ChronOnce = Folk.ChronOnce };   // step U208 (the paddock horse is not counted)
            MagpieTease = new MagpieTease(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, Busy = (x, z) => CatHunt != null && CatHunt.St != "off" && TerraMath.JsHypot(CatHunt.M[0] - x, CatHunt.M[1] - z) < 4 || Sousliks != null && Sousliks.St != "off" && TerraMath.JsHypot(Sousliks.Mx - x, Sousliks.Mz - z) < 4, ChronOnce = Folk.ChronOnce };   // step U209 (the paddock horse is not counted)
            Roe = new Roe(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, BoarWithin = (x, z, r) => Boar != null && Boar.St != "off" && TerraMath.JsHypot(Boar.X - x, Boar.Z - z) < r, ChronOnce = Folk.ChronOnce };   // step U210 (the wild horses are not ported)
            Pelicans = new Pelicans(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Busy = (x, z) => Swans != null && Swans.St != "off" && (TerraMath.JsHypot(Swans.A.X - x, Swans.A.Z - z) < 3 || TerraMath.JsHypot(Swans.B.X - x, Swans.B.Z - z) < 3) || Grebes != null && Grebes.St != "off" && TerraMath.JsHypot(Grebes.Cx - x, Grebes.Cz - z) < 3.5 || Loon != null && Loon.St != "off" && TerraMath.JsHypot(Loon.Cx - x, Loon.Cz - z) < 4, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U211 (the loon: U213)
            DuckDabble = new DuckDabble(Ducks, Land) { Eve = () => EveningView.Eve, RainK = () => Weather.Cur == "rain" ? Weather.K : 0, Storm = () => Weather.Cur == "storm", CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U212
            Ducks.Skip = DuckDabble.Taken;
            Loon = new Loon(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Busy = (x, z) => Swans != null && Swans.St != "off" && (TerraMath.JsHypot(Swans.A.X - x, Swans.A.Z - z) < 2.4 || TerraMath.JsHypot(Swans.B.X - x, Swans.B.Z - z) < 2.4) || Grebes != null && Grebes.St != "off" && TerraMath.JsHypot(Grebes.Cx - x, Grebes.Cz - z) < 3, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U213
            Midges = new Midges(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindA = () => Tables.Wind.A, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPY = () => Camera.main != null ? Camera.main.transform.position.y : 30, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U214
            SquirrelTag = new SquirrelTag(Squirrels, Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, DogWithin = (x, z, r) => Dogs != null && Dogs.List.Exists(d => d.Ok && TerraMath.JsHypot(d.X - x, d.Z - z) < r), BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, ChronOnce = Folk.ChronOnce };   // step U215
            Coots = new Coots(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U216
            LogTurtles = new LogTurtles(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U217
            Peacock = new Peacock(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, ChronOnce = Folk.ChronOnce };   // step U218
            CatUpTree = new CatUpTree(Squirrels, Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, ChronOnce = Folk.ChronOnce };   // step U219
            FrogTraveller = new FrogTraveller(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U220
            PassingShower = new PassingShower(Land, Sites) { Above = Land.ArtRevision >= 455 ? 2.7 : (double?)null, Eve = () => EveningView.Eve, Clear = () => Weather.Fine, WindS = () => Tables.Wind.S, WindA = () => Tables.Wind.A, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U221
            Whitecaps = new Whitecaps(Land, Lands, Sites) { WindS = () => Tables.Wind.S, WindA = () => Tables.Wind.A, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce };   // step U222
            PinePollen = new PinePollen(Land, Lands, Sites, Folk, Squirrels) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) < .12, WindS = () => Tables.Wind.S, WindA = () => Tables.Wind.A, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time), Project = OnScreen, NearCam = Tables.NearCam, ChronOnce = Folk.ChronOnce };   // step U223
            Wisps = new Wisps(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, Fog = () => Weather.Cur == "fog" && Weather.K > .3, Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) > .55, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time), NearCam = Tables.NearCam, ChronOnce = Folk.ChronOnce };   // step U224
            DogHedgehog = new DogHedgehog(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) > .6, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, BearWithin = (x, z, r) => Bear != null && Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r, Busy = () => CatUpTree != null && CatUpTree.St != "off" || DogSwim != null && DogSwim.St != "off", ChronOnce = Folk.ChronOnce };   // step U225
            SquirrelMushrooms = new SquirrelMushrooms(Squirrels, Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) > .7, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, NearCam = Tables.NearCam, ChronOnce = Folk.ChronOnce };   // step U226
            Squirrels.Skip = c => CatUpTree.Taken(c) || SquirrelMushrooms.Taken(c); SquirrelTag.Skip = Squirrels.Skip; CatUpTree.Skip = SquirrelMushrooms.Taken;
            Waterspout = new Waterspout(Land, Lands, Sites) { Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, WindA = () => Tables.Wind.A, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, WaterY = () => Waterwheel.WaterY(Time.time), Project = OnScreen, NearCam = Tables.NearCam, ChronOnce = Folk.ChronOnce };   // step U227
            Jellyfish = new Jellyfish(Land, Lands, Sites) { Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) > .35, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time), Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U228
            PoplarFluff = new PoplarFluff(Land, Lands, Sites) { Much = Land.ArtRevision >= 455 ? .42 : 1, Here = Land.Climate == null ? null : c => Land.Climate[c] == 0 && !Sites.WaterAt(c), Season = () => Weather.On, Sp = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0), RainK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindS = () => Tables.Wind.S, WindA = () => Tables.Wind.A, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce };   // step U229
            Nuthatch = new Nuthatch(Land, Lands, Folk, Squirrels, Owl, Woodpecker) { Eve = () => EveningView.Eve, Storm = () => Weather.Cur == "storm", RainK = () => Weather.Cur == "rain" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U230
            Nightjar = new Nightjar(Land, Lands, Folk, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U231
            Chipmunk = new Chipmunk(Land, Lands, Folk, Sites) { Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) >= .5, Eve = () => EveningView.Eve, Storm = () => Weather.Cur == "storm", RainK = () => Weather.Cur == "rain" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U232
            Owlets = new Owlets(Land, Lands, Folk, Squirrels, Nuthatch) { Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) < .7, Eve = () => EveningView.Eve, Storm = () => Weather.Cur == "storm", RainK = () => Weather.Cur == "rain" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U233
            Martins = new Martins(Land, Lands, Sites) { Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce };   // step U234
            Sandpipers = new Sandpipers(Land, Lands, Folk, Sites) { Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) > .5, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U235
            Goldeneye = new Goldeneye(Land, Lands, Folk, Sites, Squirrels, Nuthatch) { Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) < .35, Eve = () => EveningView.Eve, Storm = () => Weather.Cur == "storm", RainK = () => Weather.Cur == "rain" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U236
            Puffins = new Puffins(Land, Lands, Folk, Sites) { Season = () => true, Eve = () => EveningView.Eve, Storm = () => Weather.Cur == "storm", RainK = () => Weather.Cur == "rain" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U237
            Glider = new Glider(Land, Lands, Folk, Squirrels, Nuthatch) { Season = () => true, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U238
            Swifts = new Swifts(Land, Lands, Sites) { Season = () => true, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" || Weather.Cur == "fog" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U239
            Woodcock = new Woodcock(Land, Squirrels) { Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) < .25, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce };   // step U240
            Chafers = new Chafers(Land, Lands, Squirrels) { Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) < .15, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U241
            Snake = new Snake(Land, Lands, Folk, Sites) { Season = () => true, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Children = () => Kids.List.FindAll(h => h.Ok && h.St != "home").ConvertAll(h => new[] { h.X, h.Z }), ChronOnce = Folk.ChronOnce };   // step U242
            Bittern = new Bittern(Land, Lands, Folk, Sites, Reeds) { Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) < .3, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindS = () => Tables.Wind.S, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce };   // step U243
            Badger = new Badger(Land, Folk, Bear, Boar) { Season = () => true, Eve = () => EveningView.Eve, RainK = () => Weather.Cur == "rain" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce };   // step U244
            FoxCubs = new FoxCubs(Land, Lands, Sites, Bear)
            {
                Season = () => true, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen,
                FolkNear = (x, z, r) => Folk.People.Exists(f => TerraMath.JsHypot(f.X - x, f.Z - z) < r),
                Scare = (x, z) => Folk.People.Exists(f => f.State == "walk" && TerraMath.JsHypot(f.X - x, f.Z - z) < 2.6 || TerraMath.JsHypot(f.X - x, f.Z - z) < 1.5) || Kids.List.Exists(h => TerraMath.JsHypot(h.X - x, h.Z - z) < 2),
                BearAt = (x, z, r) => Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r,
                BoarAt = (x, z, r) => Boar.St != "off" && TerraMath.JsHypot(Boar.X - x, Boar.Z - z) < r,
                BadgerAt = (x, z, r) => Badger.St != "off" && TerraMath.JsHypot(Badger.Sx - x, Badger.Sz - z) < r,
                Throw = (x, y, z, vx, vy, vz) => { if (Boar.Dirt.Count >= Boar.DIRT) Boar.Dirt.RemoveAt(0); Boar.Dirt.Add(new Clod { X = x, Y = y, Z = z, Vx = vx, Vy = vy, Vz = vz, T = 1 }); },
                ChronOnce = Folk.ChronOnce
            };   // step U525
            CrowFox = new CrowFox(Land, Lands, Sites)
            {
                Season = () => true, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen,
                FolkNear = (x, z, r) => Folk.People.Exists(f => TerraMath.JsHypot(f.X - x, f.Z - z) < r),
                BearWithin = (x, z, r) => Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r,
                Busy = (x, z) => DogHedgehog != null && DogHedgehog.St != "off" && TerraMath.JsHypot(DogHedgehog.M[0] - x, DogHedgehog.M[1] - z) < 4 || Sousliks != null && Sousliks.St != "off" && TerraMath.JsHypot(Sousliks.Mx - x, Sousliks.Mz - z) < 4
                                 || CatHunt != null && CatHunt.St != "off" && TerraMath.JsHypot(CatHunt.M[0] - x, CatHunt.M[1] - z) < 4
                                 || Capercaillie != null && Capercaillie.St != "off" && TerraMath.JsHypot(Capercaillie.M[0] - x, Capercaillie.M[1] - z) < 4,
                ChronOnce = Folk.ChronOnce
            };   // step U526
            GoatKids = new GoatKids(Land, Lands, Sites)
            {
                Season = () => true, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen,
                FolkNear = CrowFox.FolkNear, BearWithin = CrowFox.BearWithin, Busy = CrowFox.Busy, Taken = c => CrowFox.St != "off" && CrowFox.C == c,
                ChronOnce = Folk.ChronOnce
            };   // step U527
            CuckooChick = new CuckooChick(Land, Lands, Sites)
            {
                Season = () => true, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen,
                FolkNear = CrowFox.FolkNear, BearWithin = CrowFox.BearWithin,
                Busy = (x, z) => MagpieTease != null && MagpieTease.St != "off" && TerraMath.JsHypot(MagpieTease.D[0] - x, MagpieTease.D[1] - z) < 4,
                Taken = c => CrowFox.St != "off" && CrowFox.C == c || GoatKids.St != "off" && GoatKids.C == c,
                ChronOnce = Folk.ChronOnce
            };   // step U528
            CrowFox.Taken = c => GoatKids.St != "off" && GoatKids.C == c || CuckooChick.St != "off" && CuckooChick.C == c;
            GoatKids.Taken = c => CrowFox.St != "off" && CrowFox.C == c || CuckooChick.St != "off" && CuckooChick.C == c;
            Capercaillie = new Capercaillie(Land, Lands, Sites)
            {
                Season = () => true, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen,
                FolkNear = CrowFox.FolkNear, BearWithin = CrowFox.BearWithin,
                Busy = (x, z) => DogHedgehog != null && DogHedgehog.St != "off" && TerraMath.JsHypot(DogHedgehog.M[0] - x, DogHedgehog.M[1] - z) < 5,
                ChronOnce = Folk.ChronOnce
            };   // step U529
            HareBox = new HareBox(Land, Sites, Folk, Hares)
            {
                Season = () => true, Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, FolkNear = CrowFox.FolkNear,
                Busy = (x, z) => Capercaillie.St != "off" && TerraMath.JsHypot(Capercaillie.M[0] - x, Capercaillie.M[1] - z) < 4,
                ChronOnce = Folk.ChronOnce
            };   // step U530
            Grouse = new Grouse(Land, Lands, Sites, Folk)
            {
                Season = () => true, Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                Busy = (x, z) => Capercaillie.St != "off" && TerraMath.JsHypot(Capercaillie.M[0] - x, Capercaillie.M[1] - z) < 4
                                 || HareBox.St != "off" && TerraMath.JsHypot(HareBox.Cx - x, HareBox.Cz - z) < 3,
                ChronOnce = Folk.ChronOnce
            };   // step U531
            JayCache = new JayCache(Land, Lands, Folk)
            {
                Season = () => true, Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, StormK = () => Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                Throw = (x, y, z, vx, vy, vz, life) => { if (Boar.Dirt.Count >= Boar.DIRT) Boar.Dirt.RemoveAt(0); Boar.Dirt.Add(new Clod { X = x, Y = y, Z = z, Vx = vx, Vy = vy, Vz = vz, T = life }); },
                ChronOnce = Folk.ChronOnce
            };   // step U532
            Fieldfares = new Fieldfares(Land, Lands, Sites, Folk)
            {
                Season = () => true, Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                Taken = c => Owl != null && Owl.C == c || Woodpecker != null && Woodpecker.On && Woodpecker.C == c || Cuckoo != null && Cuckoo.On && Cuckoo.C == c
                             || Squirrels != null && Squirrels.List.Exists(o => o.On && o.C == c) || JayCache.On && JayCache.Tree == c,
                ChronOnce = Folk.ChronOnce
            };   // step U533
            Rooks = new Rooks(Land, Lands, Sites, Folk)
            {
                Season = () => true, Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                Taken = c => Owl != null && Owl.C == c || Woodpecker != null && Woodpecker.On && Woodpecker.C == c || Cuckoo != null && Cuckoo.On && Cuckoo.C == c
                             || Squirrels != null && Squirrels.List.Exists(o => o.On && o.C == c) || JayCache.On && JayCache.Tree == c || Fieldfares.St != "off" && Fieldfares.Trees.Contains(c),
                ChronOnce = Folk.ChronOnce
            };   // step U534
            HillWolf = new HillWolf(Land, Lands)
            {
                Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                Project = OnScreen, ChronOnce = Folk.ChronOnce
            };   // step U535
            DeerRut = new DeerRut(Land, Lands, Sites, Bear)
            {
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen,
                FolkNear = (x, z, r) => Folk.People.Exists(f => TerraMath.JsHypot(f.X - x, f.Z - z) < r),
                Scare = (x, z) => Folk.People.Exists(f => f.State == "walk" && TerraMath.JsHypot(f.X - x, f.Z - z) < 3 || TerraMath.JsHypot(f.X - x, f.Z - z) < 2),
                BearAt = (x, z, r) => Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r,
                BoarAt = (x, z, r) => Boar.St != "off" && TerraMath.JsHypot(Boar.X - x, Boar.Z - z) < r,
                BadgerAt = (x, z, r) => Badger.St != "off" && TerraMath.JsHypot(Badger.Sx - x, Badger.Sz - z) < r,
                FoxDen = (x, z) => FoxCubs.St != "off" && TerraMath.JsHypot(FoxCubs.Px - x, FoxCubs.Pz - z) < 6,
                ChronOnce = Folk.ChronOnce
            };   // step U536
            MapleSeeds = new MapleSeeds(Land, Lands, Squirrels)
            {
                Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Storm = () => Weather.Cur == "storm", Wind = Tables.Wind,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                ChronOnce = Folk.ChronOnce
            };   // step U537
            Whirlwind = new Whirlwind(Land, Lands, Sites)
            {
                Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Storm = () => Weather.Cur == "storm", Wind = Tables.Wind,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce
            };   // step U538
            Jackdaws = new Jackdaws(Land, Lands, Sites, Chimneys)
            {
                Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce
            };   // step U539
            GlowSea = new GlowSea(Land, Lands, Sites)
            {
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce
            };   // step U540
            HeatLightning = new HeatLightning
            {
                Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                ChronOnce = Folk.ChronOnce
            };   // step U541
            Thunderstorm = new Thunderstorm(Land, Lands)
            {
                Cur = () => Weather.Cur, K = () => Weather.K, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                Project = OnScreen, ChronOnce = Folk.ChronOnce
            };   // step U542
            Balloon = new Balloon(Land)
            {
                Eve = () => EveningView.Eve, WeatherK = () => Weather.K, Wind = Tables.Wind,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce
            };   // step U543
            Salute = new Salute { Eve = () => EveningView.Eve, Fest = () => Folk.FestT, RainK = () => Weather.IsRain ? Weather.K : 0, ChronOnce = Folk.ChronOnce, Grand = Land.ArtRevision >= 455 };   // step U636; its own shells: step U1175
            Sailboat = new Sailboat(Land, Sites, Dolphins)
            {
                Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, Wind = Tables.Wind,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time),
                Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce
            };   // step U544
            Whale.SailOn = () => Sailboat.On;   // step U544: the whale waits while the boat is out
            MoonPath = new MoonPath(Land, Lands)
            {
                Eve = () => EveningView.Eve, WeatherK = () => Weather.K, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPY = () => Camera.main != null ? Camera.main.transform.position.y : 20,
                CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce
            };   // step U545
            LunarEclipse = new LunarEclipse(MoonPath) { ChronOnce = Folk.ChronOnce };   // step U549
            MoonPath.Cover = () => LunarEclipse.Cov;
            LogRaft = new LogRaft(Land, Lands, Sites)
            {
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, Wind = Tables.Wind,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                WaterY = () => Waterwheel.WaterY(Time.time), Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce
            };   // step U546
            BoatRace = new BoatRace(Land, LogRaft)
            {
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                WaterY = () => Waterwheel.WaterY(Time.time), Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce
            };   // step U547
            MarketDay = new MarketDay(Land, Lands, Sites)
            {
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c), ChronOnce = Folk.ChronOnce
            };   // step U548
            Hail = new Hail(Land, Lands)
            {
                StormK = () => Thunderstorm != null ? Thunderstorm.Sk : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce
            };   // step U550
            Comet = new Comet
            {
                Eve = () => EveningView.Eve, PlayT = () => Folk.Journal != null ? Folk.Journal.PlayT : 0,
                SeasonPos = () => 1 + Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0),
                Cloudy = () => (Weather.Cur == "rain" || Weather.Cur == "storm" || Weather.Cur == "fog") && Weather.K > .3,
                CamYaw = () => Tables.CamYaw, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce
            };   // step U551
            MushroomString = new MushroomString(Land, Lands, Sites, Folk)
            {
                Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) > .6,
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                Project = OnScreen, Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c), ChronOnce = Folk.ChronOnce
            };   // step U552
            TreePairs = new TreePairs(Land, Lands, Sites, Folk, Squirrels)
            {
                TreeOk = c => Nuthatch.TreeOk(c) && !Nuthatch.Taken(c), Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c),
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                Project = OnScreen
            };
            TreeHammock = new TreeHammock(Land, Lands, Sites, Folk, TreePairs)
            {
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindS = () => Tables.Wind.S,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce
            };   // step U553
            TightRope = new TightRope(Land, Lands, Folk, TreePairs)
            {
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindS = () => Tables.Wind.S,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce
            };   // step U555
            TreeHammock.Clear = () => TightRope.St == "off";
            Nuthatch.Skip = c => TreeHammock.Holds(c) || TightRope.Holds(c);   // nbTree: their trees are taken, for each other too
            BedWatering = new BedWatering(Land, Lands, Sites, Folk)
            {
                Watered = c => Beds?.Water(Beds.At(c)),      // step U1238
                Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1,
                Project = OnScreen, Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c), ChronOnce = Folk.ChronOnce
            };   // step U554
            // step U556 and on: the resident scenes, all with the same hooks
            Scenes.Clear();
            Scenes.Add(new Scythe(Land, Lands, Sites, Folk));   // step U556
            Scenes.Add(new FishSoup(Land, Lands, Sites, Folk));   // step U557
            Scenes.Add(new TreeReader(Land, Lands, Sites, Folk) { TreeTaken = c => TreeHammock.Holds(c) || TightRope.Holds(c) || SquirrelTag.St != "off" && SquirrelTag.C == c });   // step U558
            Scenes.Add(new Watermelon(Land, Lands, Sites, Folk));   // step U559
            Scenes.Add(new HedgehogMilk(Land, Lands, Sites, Folk) { BearNear = (x, z, r) => Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r });   // step U560
            Scenes.Add(new RugBeating(Land, Lands, Sites, Folk));   // step U561
            Scenes.Add(new ClothDyeing(Land, Lands, Sites, Folk));   // step U562
            Scenes.Add(new Strongman(Land, Lands, Sites, Folk));   // step U563
            Scenes.Add(new StubbornDonkey(Land, Lands, Sites, Folk));   // step U564
            Scenes.Add(new NightFishing(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple });   // step U565
            Scenes.Add(new Conjurer(Land, Lands, Sites, Folk));   // step U566
            Scenes.Add(new BrassBand(Land, Lands, Sites, Folk));   // step U567
            Scenes.Add(new BucketChain(Land, Lands, Sites, Folk));   // step U568
            Scenes.Add(new TugOfWar(Land, Lands, Sites, Folk));   // step U569
            Scenes.Add(new ShellSeeker(Land, Lands, Sites, Folk));   // step U570
            Scenes.Add(new ButterChurn(Land, Lands, Sites, Folk));   // step U571
            Scenes.Add(new SpoonCarver(Land, Lands, Sites, Folk));   // step U572
            Scenes.Add(new NetMender(Land, Lands, Sites, Folk));   // step U573
            Scenes.Add(new Cooper(Land, Lands, Sites, Folk));   // step U574
            Scenes.Add(new MorningExercise(Land, Lands, Sites, Folk));   // step U575
            Scenes.Add(new Picnic(Land, Lands, Sites, Folk));   // step U576
            Scenes.Add(new BikeRide(Land, Lands, Sites, Folk));   // step U577
            var grinder = new OrganGrinder(Land, Lands, Sites, Folk) { CallKid = (x, z) => Kids.CallOrgan(x, z) }; Kids.Grinder = grinder; Scenes.Add(grinder);   // step U578
            Scenes.Add(new NightWatch(Land, Lands, Sites, Folk));   // step U579
            Scenes.Add(new Juggler(Land, Lands, Sites, Folk));   // step U580
            Scenes.Add(new Photographer(Land, Lands, Sites, Folk));   // step U581
            Scenes.Add(new BenchTalk(Land, Lands, Sites, Folk));   // step U582
            Scenes.Add(new StickFetch(Land, Lands, Sites, Folk));   // step U583
            Scenes.Add(new Laundry(Land, Lands, Sites, Folk));   // step U584
            Scenes.Add(new BathBrooms(Land, Lands, Sites, Folk) { TreeTaken = c => Fieldfares.Taken != null && Fieldfares.Taken(c) });   // step U585
            Scenes.Add(new SeineFishing(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Leap = (x, z, x1, z1, h) => { double y = Waterwheel.WaterY(Time.time); FishJumps.Jump(x, z, x1, z1, y, y, .55, h, false); } });   // step U586
            System.Func<System.Func<double>, int> edge = r => turf == null ? Bear.Spot(r, out _) : turf.Edge(() => Bear.Spot(r, out _));   // step U682
            Scenes.Add(new BerryPicker(Land, Lands, Sites, Folk) { Edge = edge });   // step U587
            DuckFeeder = new DuckFeeder(Land, Lands, Sites, Folk, Ducks); Scenes.Add(DuckFeeder);   // step U588
            Scenes.Add(new YokeCarrier(Land, Lands, Sites, Folk));   // step U589
            Scenes.Add(new ClothRinser(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple });   // step U590
            Scenes.Add(new HenFeeder(Land, Lands, Sites, Folk, Hens) { Alarm = Hawk.AlarmAt });   // step U591
            var knitter = new Knitter(Land, Lands, Sites, Folk, Cats); Cats.Playing = knitter.Play; Scenes.Add(knitter);   // step U592
            Scenes.Add(new WreathMakers(Land, Lands, Sites, Folk));   // step U593
            Scenes.Add(new HatChase(Land, Lands, Sites, Folk));   // step U594
            Scenes.Add(new FarmMilking(Land, Lands, Sites, Folk, Cows, Flock));   // step U595
            Scenes.Add(new ShepherdHorn(Land, Lands, Sites, Folk, Flock));   // step U596
            Scenes.Add(new Badminton(Land, Lands, Sites, Folk));   // step U597
            Scenes.Add(new PramWalk(Land, Lands, Sites, Folk));   // step U598
            Scenes.Add(new CrayfishCatcher(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple });   // step U599
            Scenes.Add(new WildHoney(Land, Lands, Sites, Folk) { TreeTaken = c => TreeHammock.Holds(c) || TightRope.Holds(c) || SquirrelTag.St != "off" && SquirrelTag.C == c || Fieldfares.Taken != null && Fieldfares.Taken(c) });   // step U600
            Scenes.Add(new HorseBath(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple });   // step U601
            Scenes.Add(new HorseRider(Land, Lands, Sites, Folk) { SkyK = () => Weather.K });   // step U602
            Scenes.Add(new Wedding(Land, Lands, Sites, Folk) { SkyK = () => Weather.K, PlayT = () => Folk.Journal != null ? Folk.Journal.PlayT : 0 });   // step U603
            Scenes.Add(LampLighter = new LampLighter(Land, Lands, Sites, Folk));   // step U604
            Scenes.Add(new Kupala(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Will = () => Sites.Hall != null && Sites.Hall.Done && (Sites.Campaign.Active ? Sites.Campaign.Stage >= 1 : Folk.Journal != null && Folk.Journal.GoalIdx() >= 3) });   // step U605
            Scenes.Add(new Haymaking(Land, Lands, Sites, Folk));   // step U606
            Scenes.Add(new BeeSwarm(Land, Lands, Sites, Folk) { Hives = () => Bees.Hives });   // step U607
            Scenes.Add(new HiveKeeper(Land, Lands, Sites, Folk) { Hives = () => Bees.Hives, Puff = (x, y, z, l) => Smoke.At(x, y, z, l) });   // step U608
            Scenes.Add(new Dandelions(Land, Lands, Sites, Folk) { Rocky = (i, j) => Agamas != null && Agamas.Init && Agamas.R.Exists(r => TerraMath.JsHypot(i + .5 - r.X, j + .5 - r.Z) < .5 + r.R)
                                                                              || Baboons != null && Baboons.Init && i == (int)Baboons.X && j == (int)Baboons.Z });   // step U609
            Scenes.Add(new KiteFest(Land, Lands, Sites, Folk, Kids) { PlayT = () => Folk.Journal != null ? Folk.Journal.PlayT : 0 });   // step U610
            Scenes.Add(new MarketBuyers(Land, Lands, Sites, Folk, MarketDay));   // step U611
            var seller = new BalloonSeller(Land, Lands, Sites, Folk, Kids); Kids.Seller = seller; Scenes.Add(seller);   // step U612
            School = new School(Land, Lands, Sites, Folk, Kids); Kids.School = School; Scenes.Add(School);   // step U648
            var fire = new PotatoFire(Land, Lands, Sites, Folk, Kids) { Smoke = (x, y, z, l) => Smoke.At(x, y, z, l) }; Kids.Fire = fire; Scenes.Add(fire);   // step U652
            var geese = new FarmGeese(Land, Lands, Sites, Folk, Hens) { Pond = Lilies.Enclosed }; Scenes.Add(geese);   // step U613
            Scenes.Add(new BullyGander(Land, Lands, Sites, Folk, geese));   // step U614
            Scenes.Add(new RainPuddles(Land, Lands, Sites, Folk, Kids) { Sky = () => Weather.Sky(EveningView.Eve, Weather.Cur == "storm" ? "rain" : Weather.Cur, Weather.K) });   // steps U615, U621
            double swanAway = Land.ArtRevision >= 455 ? 1.2 : 3;   // step U901: on the island's small ponds the swans never were farther off
            Scenes.Add(new PondPike(Land, Lands, Sites, Folk) { Pond = Lilies.Enclosed, Ripple = FishJumps.Ripple, StormK = () => Weather.Cur == "storm" ? Weather.K : 0,
                                                                Crowded = (x, z) => Swans != null && Swans.St != "off" && (TerraMath.JsHypot(Swans.A.X - x, Swans.A.Z - z) < swanAway || TerraMath.JsHypot(Swans.B.X - x, Swans.B.Z - z) < swanAway)
                                                                    || Osprey.St != "off" && TerraMath.JsHypot(Osprey.Cx - x, Osprey.Cz - z) < 3.5 || Loon.St != "off" && TerraMath.JsHypot(Loon.Cx - x, Loon.Cz - z) < 3.5
                                                                    || Terns.St != "off" && TerraMath.JsHypot(Terns.Cx - x, Terns.Cz - z) < 3.5 });   // step U616
            Scenes.Add(new Threshing(Land, Lands, Sites, Folk) { Meadow = Flock.Land, Mud = c => FarmPigs.On && c == FarmPigs.Pc,
                                                                 Beasts = (b, x, z) => Flock.List.FindAll(h => h.B == b && TerraMath.JsHypot(h.X - x, h.Z - z) < 1).Count + Cows.List.FindAll(h => h.B == b && TerraMath.JsHypot(h.X - x, h.Z - z) < 1).Count
                                                                     + Hens.List.FindAll(h => h.B == b && TerraMath.JsHypot(h.X - x, h.Z - z) < 1).Count });   // step U617
            Scenes.Add(new SummerBonfire(Land, Lands, Sites, Folk) { Dug = c => Works.Op != null && Works.Op.Cells.ContainsKey(c), RainK = () => Weather.IsRain ? Weather.K : 0, Will = () => Sites.Campaign.Active || Folk.Journal != null && Folk.Journal.GoalIdx() >= 2 });   // step U618
            var jettySwim = new JettySwim(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Drops = Drops }; Scenes.Add(jettySwim);   // step U619
            Scenes.Add(new RopeSwings(Land, Lands, Sites, Folk, Kids) { Ripple = FishJumps.Ripple, Warm = () => jettySwim.Fine });   // step U620
            Scenes.Add(new Postman(Land, Lands, Sites, Folk));   // step U622
            Scenes.Add(new JamPot(Land, Lands, Sites, Folk) { Puff = (x, y, z, l) => Smoke.At(x, y, z, l) });   // step U623
            Scenes.Add(new AppleTrees(Land, Lands, Sites, Folk));   // step U654
            if (Land.ArtRevision >= 455) { Scenes.Add(new CabbageTub(Land, Lands, Sites, Folk)); Scenes.Add(new SkiRack(Land, Lands, Sites, Folk)); Scenes.Add(new PumpkinPatch(Land, Lands, Sites, Folk)); Scenes.Add(Fairway = new Fairway(Land, Lands, Sites, Folk) { Way = () => Ship?.Route(), Sea = c => Sites.Navigable(c) && !Shipwrights.Lane(Sites, Land, c) }); Scenes.Add(Villagers = new Villagers(Land, Lands, Sites, Folk)); }   // step U910: the page keeps them for the other seasons; step U935: the buoys
            Scenes.Add(new SheepShearing(Land, Lands, Sites, Folk, Flock));   // step U655
            Scenes.Add(new WoodSplitter(Land, Lands, Sites, Folk));   // step U656
            Scenes.Add(new TwoManSaw(Land, Lands, Sites, Folk));   // step U658
            Scenes.Add(new WattleFence(Land, Lands, Sites, Folk));   // step U659
            Scenes.Add(new BedDigging(Land, Lands, Sites, Folk));   // step U660
            Scenes.Add(new PotatoDigging(Land, Lands, Sites, Folk));   // step U661
            Scenes.Add(new BoatTarring(Land, Lands, Sites, Folk));   // step U662
            bool meadow(int c) => LandSurface.BayRegion(c % Land.W, c / Land.W, Land.ArtRevision) == "meadow";
            Scenes.Add(new Whitewash(Land, Lands, Sites, Folk) { Suits = c => meadow(c) && (Land.Obj[c] != Flora.T_TREE || Flora.TreeZone(c, Land.W, Land.ArtRevision) == "meadow") });   // step U663: a birch is white already
            Scenes.Add(new Moles(Land, Lands, Sites, Folk) { Meadow = meadow });   // step U664
            var field = new Ploughing(Land, Lands, Sites, Folk) { Tilled = Land.ArtRevision >= 455, BearNear = (x, z, r) => Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r }; Scenes.Add(field);   // step U665
            Scenes.Add(new Sower(Land, Lands, Sites, Folk, field));   // step U666
            Scenes.Add(new Brushwood(Land, Lands, Sites, Folk) { Edge = edge });   // step U667
            Scenes.Add(new WindDecor(Land, Lands, Sites, Folk));   // step U624
            Scenes.Add(new Fireflies(Land, Lands, Sites, Folk) { Soft = Land.ArtRevision >= 455 });   // step U625
            Scenes.Add(new Butterflies(Land, Lands, Sites, Folk));   // step U625
            Scenes.Add(new PondMist(Land, Lands, Sites, Folk));   // step U627
            Scenes.Add(new WaterStars(Land, Lands, Sites, Folk));   // step U627
            Scenes.Add(new HorseHerd(Land, Lands, Sites, Folk));   // step U637
            Scenes.Add(new MooseFamily(Land, Lands, Sites, Folk));   // step U638
            Scenes.Add(new BisonHerd(Land, Lands, Sites, Folk));   // step U639
            Scenes.Add(new CraneDance(Land, Lands, Sites, Folk));   // step U640
            Scenes.Add(new PeakEagles(Land, Lands, Sites, Folk));   // step U641
            if (Land.ArtRevision >= 455) { var sled = new DogTeam(Land, Lands, Sites, Folk); var reindeer = new Reindeer(Land, Lands, Sites, Folk) { Beside = new Dweller[] { sled } }; var covey = new Ptarmigans(Land, Lands, Sites, Folk) { Beside = new Dweller[] { sled, reindeer } }; sled.Round = new Dweller[] { reindeer, covey }; Scenes.Add(sled); Scenes.Add(reindeer); Scenes.Add(covey); var train = new CamelTrain(Land, Lands, Sites, Folk); var hole = new Jerboas(Land, Lands, Sites, Folk) { Beside = new Dweller[] { train } }; train.Round = new Dweller[] { hole }; Scenes.Add(train); Scenes.Add(hole); Scenes.Add(new Flamingos(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Over = Over, Comes = (x, z, r) => LogRaft.On && TerraMath.JsHypot(LogRaft.X - x, LogRaft.Z - z) < r }); var climbers = new Climbers(Land, Lands, Sites, Folk); var ibexes = new Ibexes(Land, Lands, Sites, Folk) { Guests = climbers }; Scenes.Add(ibexes); Scenes.Add(new Marmots(Land, Lands, Sites, Folk) { Beside = new Dweller[] { ibexes } }); Scenes.Add(climbers); Scenes.Add(new Morphos(Land, Lands, Sites, Folk)); }   // steps U942 to U951: the snowy valley, the sands, the rocks, the jungle
            SiteView seen = null; SiteView houses() => seen != null ? seen : seen = GetComponent<SiteView>();   // it draws the houses; added after this view
            OwnHouse own(Building b) => houses()?.Own(b);   // step U680
            Scenes.Add(new Herbalist(Land, Lands, Sites, Folk) { Plain = b => houses() == null || houses().Plain(b), Own = Land.ArtRevision >= 455 ? own : null });   // step U649
            Scenes.Add(new WindowWasher(Land, Lands, Sites, Folk) { Plain = b => houses() == null || houses().Plain(b), Own = Land.ArtRevision >= 455 ? own : null });   // step U650
            if (Land.ArtRevision >= 455) { Chimneys.Steady = true; Chimneys.CamX = () => Tables.CamX; Chimneys.CamZ = () => Tables.CamZ; Chimneys.Eve = () => EveningView.Eve; }   // step U723
            HeadlandGarden theirs = null; if (Land.ArtRevision >= 455) Chimneys.Others = () => theirs != null || (theirs = GetComponent<HeadlandGarden>()) != null ? theirs.Flues() : new List<double[]>();      // step U987
            if (Land.ArtRevision >= 455) Chimneys.Own = b => { if (siteView != null && siteView.Within(b, out _, out _)) return new double[0]; var h = own(b); return h == null ? null : h.Flue ?? new double[0]; };   // step U680: the island's houses have chimneys of their own
            if (Land.ArtRevision >= 455) Scenes.Add(Tealife = new Tealife(Land, Lands, Sites, Folk));   // step U1228
            if (Land.ArtRevision >= 455) { Heard = Core.Fables.Heard.From(PlayerPrefs.GetString(EarthTool.FABLES, "")); Fables = new[] { new Fablelife(Land, Lands, Sites, Folk, Kids, 0), new Fablelife(Land, Lands, Sites, Folk, Kids, 1) }; Fables[0].Mate = Fables[1]; Fables[1].Mate = Fables[0]; Scenes.AddRange(Fables); }      // step U1249
            if (Land.ArtRevision >= 455) { Ringed = Ringbook.From(PlayerPrefs.GetString(EarthTool.RINGS, "")); Rings = new[] { new Ringlife(Land, Lands, Sites, Folk, Kids, 0), new Ringlife(Land, Lands, Sites, Folk, Kids, 1) }; Rings[0].Mate = Rings[1]; Rings[1].Mate = Rings[0]; Scenes.AddRange(Rings); }      // step U1250
            if (Land.ArtRevision >= 455) { Hosting = Hostbook.From(PlayerPrefs.GetString(EarthTool.DINNERS, "")); Dinners = new[] { new Grovelife(Land, Lands, Sites, Folk, Kids, 0), new Grovelife(Land, Lands, Sites, Folk, Kids, 1) }; Dinners[0].Mate = Dinners[1]; Dinners[1].Mate = Dinners[0]; Scenes.AddRange(Dinners); }      // step U1251
            if (Land.ArtRevision >= 455) { Vats = new[] { new Vatlife(Land, Lands, Sites, Folk, Kids, 0), new Vatlife(Land, Lands, Sites, Folk, Kids, 1) }; Vats[0].Mate = Vats[1]; Vats[1].Mate = Vats[0]; Vats[0].Book = Vats[1].Book = Dyebook.From(PlayerPrefs.GetString(EarthTool.SCARVES, "")); Vatcloths = new Vatcloths(); Scenes.AddRange(Vats); }      // step U1252
            if (Land.ArtRevision >= 455) { Stallkeepers = new[] { new Marketlife(Land, Lands, Sites, Folk, Kids, 0), new Marketlife(Land, Lands, Sites, Folk, Kids, 1) }; Stallkeepers[0].Mate = Stallkeepers[1]; Stallkeepers[1].Mate = Stallkeepers[0]; Stallkeepers[0].Book = Stallkeepers[1].Book = Weighbook.From(PlayerPrefs.GetString(EarthTool.STALL, "")); Scenes.AddRange(Stallkeepers); }      // step U1255
            if (Land.ArtRevision >= 455) { Verge verge = null; Scenes.Add(Sandlife = new Sandlife(Land, Lands, Sites, Folk, Kids) { Crowd = Crowded, Sees = Open, Beach = (x, z, y) => { if (turf == null) return 0; verge ??= new Verge(Land, turf); int i = (int)x, j = (int)z; if (x < 0 || z < 0 || i >= Land.W || j >= Land.H) return 0; verge.Look(Land.Idx(i, j)); return verge.Sand(x, z, y); }, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round), Growing = all => { if (Reeds != null) foreach (var r in Reeds.List) all.Add(r.C); }, Old = PlayerPrefs.GetString(EarthTool.SANDS, ""), Changed = () => { PlayerPrefs.SetString(EarthTool.SANDS, Sandlife.Kept); PlayerPrefs.Save(); } }); }      // step U1285
            if (Land.ArtRevision >= 455) Scenes.Add(Vernissage = new Vernissage(Land, Lands, Sites, Folk, Kids));      // step U1287
            if (Land.ArtRevision >= 455 && Kids != null) Scenes.Add(Seeklife = new Seeklife(Land, Lands, Sites, Folk, Kids) { Book = Seekbook.Read(PlayerPrefs.GetString(EarthTool.SEEK, "")), Crowd = Crowded, Sees = Open, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1278
            if (Land.ArtRevision >= 455) Scenes.Add(Beaconlife = new Beaconlife(Land, Lands, Sites, Folk) { Book = Beaconbook.Read(PlayerPrefs.GetString(EarthTool.BEACON, "")), Ripple = FishJumps.Ripple, Sees = Open });      // step U1277
            if (Land.ArtRevision >= 455) Scenes.Add(Skimlife = new Skimlife(Land, Lands, Sites, Folk, Kids, () => Skyfirelife) { Crowd = Crowded });      // step U1290
            if (Land.ArtRevision >= 455) Scenes.Add(Garlandlife = new Garlandlife(Land, Lands, Sites, Folk, Kids) { Crowd = Crowded, Sees = Open, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1289
            if (Land.ArtRevision >= 455) Scenes.Add(Wooflife = new Wooflife(Land, Lands, Sites, Folk, Kids) { Book = Woofbook.Read(PlayerPrefs.GetString(EarthTool.DOGS, "")), Crowd = Crowded, Sees = Open, Home1 = k => { var d = Dogs != null && k >= 0 && k < Dogs.List.Count ? Dogs.List[k] : null; return d != null && d.Ok && !Lands.Hidden(d.C) ? d.C : -1; }, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1276
            if (Land.ArtRevision >= 455) Scenes.Add(Pusslife = new Pusslife(Land, Lands, Sites, Folk) { Book = Catbook.Read(PlayerPrefs.GetString(EarthTool.CATS, "")), Crowd = Crowded, Sees = Open, Home1 = k => { var c = Cats != null && k >= 0 && k < Cats.List.Count ? Cats.List[k] : null; return c != null && c.B != null && c.Ok ? c.B : null; }, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1275
            if (Land.ArtRevision >= 455) Scenes.Add(Honeylife = new Honeylife(Land, Lands, Sites, Folk) { Crowd = Crowded, Sees = Open, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1273
            if (Land.ArtRevision >= 455) Scenes.Add(Skyfirelife = new Skyfirelife(Land, Lands, Sites, Folk, Kids) { Crowd = Crowded, Sees = Open, Salute = Salute, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1271
            if (Land.ArtRevision >= 455) Scenes.Add(Geodelife = new Geodelife(Land, Lands, Sites, Folk) { Crowd = Crowded, Sees = Open, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1269
            if (Land.ArtRevision >= 455) Scenes.Add(Mowlife = new Mowlife(Land, Lands, Sites, Folk) { Crowd = Crowded, Sees = Open, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round), Old = PlayerPrefs.GetString(EarthTool.RICKS, ""), Ricked = () => { PlayerPrefs.SetString(EarthTool.RICKS, Mowlife.Kept); PlayerPrefs.Save(); } });      // step U1268
            if (Land.ArtRevision >= 455) Scenes.Add(Jamlife = new Jamlife(Land, Lands, Sites, Folk) { Crowd = Crowded, Sees = Open, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1265
            if (Land.ArtRevision >= 455) Scenes.Add(Berrylife = new Berrylife(Land, Lands, Sites, Folk) { Sees = Open, Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1264
            if (Land.ArtRevision >= 455) Scenes.Add(Wallcrew = new Wallcrew(Land, Lands, Sites, Folk) { Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round) });      // step U1263
            if (Land.ArtRevision >= 455) { var built = Shipwrights = new Shipwrights(Land, Lands, Sites, Folk, Kids) { Ripple = FishJumps.Ripple, Before = (x, z) => Passes(x, z) || Returned(x, z), Posts = Anchored, Ship = Shipbook.Read(PlayerPrefs.GetString(EarthTool.SHIPS, "")) }; built.Kept = () => { PlayerPrefs.SetString(EarthTool.SHIPS, built.Ship.Saved); PlayerPrefs.Save(); }; Scenes.Add(built); Scenes.Add(Homecoming = new Homecoming(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Book = () => built.Ship, Leaves = () => built.Sails(out _, out _), Before = (x, z) => Passes(x, z) || Launched(x, z), Posts = Anchored, Ways = Shipways, Busy = () => Regatta != null && Regatta.On || Freesail != null && Freesail.On || Cruise != null && Cruise.On || Landfall != null && Landfall.Boat != "" }); }      // steps U1260, U1261
            if (Land.ArtRevision >= 455) Scenes.Add(Camplife = new Camplife(Land, Lands, Sites, Folk) { Trip = () => Voyage != null && Voyage.Exploring ? (Voyage.Goal, Voyage.Over) : (0, 0) });   // step U1229
            if (Land.ArtRevision >= 455) Scenes.Add(new Smithcall(Land, Lands, Sites, Folk) { Own = own, Fits = b => houses()?.Fits(b) });   // step U1227
            Scenes.Add(new ChimneySweep(Land, Lands, Sites, Folk) { Flue = key => Chimneys?.Offset(key), Plain = b => houses() == null || houses().Plain(b), Own = Land.ArtRevision >= 455 ? own : null });   // steps U657 and U680
            Scenes.Add(new SwallowNest(Land, Lands, Sites, Folk) { Walls = b => houses() != null && houses().Plain(b) ? houses().Walls(b) : null, Own = Land.ArtRevision >= 455 ? own : null });   // step U651
            if (field.Tilled) Scenes.Add(new Reaping(Land, Lands, Sites, Folk, field));   // step U900
            if (Land.ArtRevision >= 455) { Tunes = Tunebook.Read(PlayerPrefs.GetString(EarthTool.TUNES, "")); Owns = Ownbook.Read(PlayerPrefs.GetString(EarthTool.OWNTUNES, "")); Scenes.Add(Songlawn = new Songlawn(Land, Lands, Sites, Folk) { Flat = (x, z, cos, sin, deep, wide, round) => Draws.Spread?.Tell(x, 0, z, cos, sin, deep, wide, round), Lairs = Lairs }); }      // step U1244
            if (Land.ArtRevision >= 455) Scenes.Add(Kite = new Kiteflight(Land, Lands, Sites, Folk, Kids, Tables.Wind) { Craft = Kitecraft.Read(PlayerPrefs.GetString(EarthTool.KITE, "")), Book = Kitebook.Read(PlayerPrefs.GetString(EarthTool.KITEBOOK, "")) });      // step U1239
            if (Beds != null) Scenes.Add(new Bedlamp(Land, Lands, Sites, Folk, Decor, () => Bedside));      // step U1238
            if (Pottery != null) Scenes.Add(new Potlamp(Land, Lands, Sites, Folk, Decor, Pottery));      // step U1234
            if (Land.ArtRevision >= 455) Ownboat = Ownboat.Read(PlayerPrefs.GetString(EarthTool.BOAT, ""));      // step U1256
            if (Land.ArtRevision >= 455) { Scenes.Add(Landfall = new Landfall(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Afloat = (x, z) => { if (Fairway != null) foreach (var b in Fairway.Buoys) if (TerraMath.JsHypot(b.X - x, b.Z - z) < .5) return true; if (Homecoming != null && Homecoming.Lies(out double hx, out double hz) && TerraMath.JsHypot(hx - x, hz - z) < Homecoming.OFF1) return true; if (Rowing != null) foreach (var b in Rowing.B) if (b.St == "moor" && TerraMath.JsHypot(b.X - x, b.Z - z) < 1) return true; return false; } }); Folk.Ferried = Landfall.Expect; Landfall.Home = f => Walks == null ? null : Walks.Home(f); Scenes.Add(Cruise = new Cruise(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Home = Landfall.Home, Before = Sails, Posts = Berthed }); Landfall.Craft = Cruise.Craft = Ownboat; Landfall.Taken = () => Cruise.On || Regatta != null && Regatta.On || Freesail != null && Freesail.On; Scenes.Add(Boatberth = new Boatberth(Land, Lands, Sites, Folk, Ownboat) { Ripple = FishJumps.Ripple, Posts = Moored, Ways = Shipways, Away = () => Landfall.Boat != "" || Cruise.On || Regatta != null && Regatta.On || Freesail != null && Freesail.On, Ready = cloth => EarthTool.Boatcloths == null || EarthTool.Boatcloths.Ready(cloth) }); Scenes.Add(Regatta = new Regatta(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Posts = Moored, Before = Sails, Book = Racebook.From(PlayerPrefs.GetString(EarthTool.REGATTA, "")) }); Scenes.Add(Freesail = new Freesail(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Home = Landfall.Home, Before = Sails, Posts = Berthed, Chart = Seachart.From(PlayerPrefs.GetString(EarthTool.CHART, ""), Land.W, Land.H), Hoards = Hoards.Read(PlayerPrefs.GetString(EarthTool.HOARDS, "")) }); Scenes.Add(Boatcast = new Boatcast(Land, Lands, Sites, Folk, Freesail) { Ripple = FishJumps.Ripple }); Freesail.Leaps = (x0, z0, x1, z1) => FishJumps.Jump(x0, z0, x1, z1, LandShape.WATER, LandShape.WATER, .75, .22 + .22 * UnityEngine.Random.value, false);      // step U1257
            Scenes.Add(Skyride = new Skyride(Land, Lands, Sites, Folk) { Home = Landfall.Home, Log = Skylog.Read(PlayerPrefs.GetString(EarthTool.SKYLOG, "")) }); Scenes.Add(Shorecast = new Shorecast(Land, Lands, Sites, Folk) { Ripple = FishJumps.Ripple, Posts = Moored }); Scenes.Add(Housewarming = new Housewarming(Land, Lands, Sites, Folk, Kids) { Home = Landfall.Home }); Folk.Welcomes = Housewarming.Welcome; Birthdays = new Birthdays(); Scenes.Add(Birthday = new BirthdayFeast(Land, Lands, Sites, Folk, Kids) { Home = Landfall.Home, Calendar = Birthdays }); }   // steps U1202, U1209, U1213
            var nestBox = new NestBox(Land, Lands, Sites, Folk);   // step U653
            nestBox.TreeTaken = c => Owl != null && Owl.C == c || Woodpecker != null && Woodpecker.On && Woodpecker.C == c || Cuckoo != null && Cuckoo.On && Cuckoo.C == c || TreeHammock.Holds(c) || TightRope.Holds(c) || SquirrelTag.St != "off" && SquirrelTag.C == c || Fieldfares.Taken != null && Fieldfares.Taken(c);
            var othersSkip = Squirrels.Skip; Squirrels.Skip = SquirrelTag.Skip = c => othersSkip != null && othersSkip(c) || nestBox.Has(c); Woodpecker.Skip = nestBox.Has; Scenes.Add(nestBox);
            Scenes.Add(FallingStars = new FallingStars(Land, Lands, Sites, Folk)   // step U626
            {
                CamPY = () => Camera.main != null ? Camera.main.transform.position.y : 24, Aspect = () => Camera.main != null ? Camera.main.aspect : 1.6,
                Tan = () => Camera.main != null ? System.Math.Tan(Camera.main.fieldOfView * System.Math.PI / 360) : .2867
            });
            if (Volcano.On(Land)) Scenes.Add(volcano = new Volcano(Land, Lands, Sites, Folk) { Breathes = () => SmokingHill != null && SmokingHill.Breath > 0, Brook = () => FieryBrook?.Pts });   // step U972
            // step U973: whoever is in a scene with a light of its own that is carried (the night watch) needs no lantern
            if (Land.ArtRevision >= 455) Scenes.Add(ShipLamps = new ShipLamps(Land, Lands, Sites, Folk) { Voyages = () => Voyage, Trades = () => Ship, Stage = () => ShipView.Stage is Vector3 q ? new double[] { q.x, q.y, q.z } : null });      // step U1207
            if (Land.ArtRevision >= 455) Scenes.Add(Lantern = new StrollLantern(Land, Lands, Sites, Folk)
            {
                Walks = () => Quiet, Engaged = f => Doings?.SceneOf?.Invoke(f) != null, Plays = h => h.St == "play" || h.St == "fest",
                Lit = f => { if (Doings?.SceneOf?.Invoke(f) is ResidentScene q) foreach (var l in q.Lights) if (l.Walks && l.On) return true; return false; }
            });
            bool Bulky(ResidentScene s) => s is RugBeating || s is ClothDyeing || s is Strongman;
            // another scene at work holds the cell or is within r of a point; asked for hundreds of cells when a scene looks for a place, so without
            // anything new in memory (step U676)
            bool Taken(ResidentScene not, int c) { foreach (var s in Scenes) if (s != not && s.St != "off" && s.Takes(c)) return true; return false; }
            bool Near(ResidentScene not, double x, double z, double r) { foreach (var s in Scenes) if (s != not && s.St != "off" && TerraMath.JsHypot(s.X - x, s.Z - z) < r) return true; return false; }
            if (Land.ArtRevision >= 455) Folk.Ways = new Wayfinder(Land, Lands);   // step U686
            Folk.Shifts = Sites.Campaign.Active;   // step U701
            Folk.Climbs = Sites.Campaign.Active;   // step U887
            Folk.Zones = true; Folk.Eye = () => Guide.CellAt(Land, Tables.CamX, Tables.CamZ);   // step U676
            // every scene looks for a place ten to forty seconds after its last try, so most of them did in the same frame, which could take thirty
            // times as long as any other: now each has a moment of its own
            for (int k = 0; k < Scenes.Count; k++) Scenes[k].Cool += k * 7 % 97 * .1;
            foreach (var scene in Scenes)
            {
                scene.Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0);
                scene.Eve = () => EveningView.Eve; scene.WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0; scene.WindS = () => Tables.Wind.S; scene.WindA = () => Tables.Wind.A; scene.WaterY = () => Waterwheel.WaterY(Time.time);
                scene.CamX = () => Tables.CamX; scene.CamZ = () => Tables.CamZ; scene.CamDist = () => Tables.CamDist;
                scene.CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX; scene.CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1; scene.CamPY = () => Camera.main != null ? Camera.main.transform.position.y : 24;
                scene.Project = OnScreen; scene.ChronOnce = Folk.ChronOnce;
                scene.CamQ = () => { var q = Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity; return new double[] { -q.x, -q.y, q.z, q.w }; };   // the same turn with z the other way
                scene.Busy = c => Works.Op != null && Works.Op.Cells.ContainsKey(c) || MushroomString.St != "off" && MushroomString.C == c || Taken(scene, c) || Land.Garden != null && Land.Garden[c] || SightNow() != null && SightNow().Planted(c);
                if (Land.ArtRevision >= 455) { scene.Clock = () => Time.time; scene.Shown = (x, z, up) => SightNow().Seen(x, z, up, scene.CamPX() - scene.CamX(), scene.CamPY() - 1.2, scene.CamPZ() - scene.CamZ()); }   // step U683
                if (scene is BenchTalk talk && Land.ArtRevision >= 455) talk.Plain = (x, y, z) => { var c = Camera.main; if (c == null || !(SightNow() is ViewLine v)) return true; var p = c.transform.position; if ((p - ToWorld(x, y, z)).sqrMagnitude < 1.7f) return false; return v.Between(x, y, z, p.x, p.y, -p.z, .06); };      // step U1123; step U1217: right before the lens of a walk three of them filled a third of the picture
                scene.KidAt = c => Kids.At(c, null);
                scene.KidsNear = (x, z, r) => { int n = 0; foreach (var k in Kids.List) if (TerraMath.JsHypot(k.X - x, k.Z - z) < r) n++; return n; };
                scene.SceneNear = (x, z, r) => Near(scene, x, z, r);
                scene.BankTaken = (x, z) => Raccoon.St != "off" && TerraMath.JsHypot(Raccoon.Ex - x, Raccoon.Ez - z) < 2.5 || Otter.St != "off" && Otter.S >= 0 && TerraMath.JsHypot(Otter.S % Land.W + .5 - x, Otter.S / Land.W + .5 - z) < 2.5
                                            || DogSwim.St != "off" && DogSwim.C >= 0 && TerraMath.JsHypot(DogSwim.C % Land.W + .5 - x, DogSwim.C / Land.W + .5 - z) < 2.5;
                scene.Clod = Clods.Bit; scene.HomeReach = 4;   // step U670
                scene.DogsNear = (x, z, r) => { int n = 0; foreach (var d in Dogs.List) if (TerraMath.JsHypot(d.X - x, d.Z - z) < r) n++; return n; };
                if (scene is YardScene yard)
                {
// polOk, kraOk, slcOk: the rug, the dyeing and the strongman wait for one another (step U669: until then every yard scene waited
                    // for all the others, and the hay meadow, which stays all the summer, kept eleven of them from ever starting)
                    if (Bulky(scene)) yard.YardFree = () => !Scenes.Exists(s => s != scene && Bulky(s) && s.St != "off");
                    yard.BearNear = (x, z, r) => Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < r;
                    yard.BeastNear = (x, z) => Bear.St != "off" && TerraMath.JsHypot(Bear.X - x, Bear.Z - z) < 6;
                }
            }
            // the scenes that borrow a resident: none takes another's, and each takes its own on arrival
            bool HeldBy(Folk.Person f) { foreach (var s in Scenes) if (s.Holds(f)) return true; return false; }   // step U676: asked for every resident whenever a scene looks for one
            Folk.Yields = () => { foreach (var s in Scenes) if (s is Squarelife q && q.Yield() is Folk.Person f) return f; return null; };      // step U1250
            Folk.SceneHolds = f => f == MushroomString.F || f == TreeHammock.F || f == BedWatering.F || f == TightRope.F || HeldBy(f);
            if (Birthday != null || Housewarming != null) Folk.Festive = c => Fables != null && (Fables[0].Takes(c) || Fables[1].Takes(c)) || Rings != null && (Rings[0].Takes(c) || Rings[1].Takes(c)) || Dinners != null && (Dinners[0].Takes(c) || Dinners[1].Takes(c)) || Vats != null && (Vats[0].Takes(c) || Vats[1].Takes(c)) || Stallkeepers != null && (Stallkeepers[0].Takes(c) || Stallkeepers[1].Takes(c)) || Shipwrights != null && Shipwrights.Takes(c) || Birthday != null && Birthday.Takes(c) || Housewarming != null && Housewarming.Takes(c);      // step U1213
            Walks = new HomeWalks(Land, Lands, Sites, Folk) { Rain = () => Weather.Cur == "rain" || Weather.Cur == "storm", Eve = () => EveningView.Eve };
            Meets = new Meetings(Folk) { Rain = Walks.Rain, Work = Walks.Work }; Folk.Meet = Meets.Stay; Folk.Strolls = f => Walks.Stroll(f) || Meets.Come(f);   // steps U677 and U694
            Folk.SceneWander = f => Scenes.Exists(s => s is OutingScene o && o.Wander(f));   // step U605
            Folk.SceneArrive = f => MushroomString.Arrive(f) || TreeHammock.Arrive(f) || BedWatering.Arrive(f) || TightRope.Arrive(f) || Scenes.Exists(s => s.Arrive(f));
            JayCache.Taken = c => Fieldfares.St != "off" && Fieldfares.Trees.Contains(c) || Rooks.St != "off" && Rooks.Birds.Exists(r => r.C == c);
            var ffTaken = Fieldfares.Taken;
            Fieldfares.Taken = c => ffTaken(c) || Rooks.St != "off" && Rooks.Birds.Exists(r => r.C == c);
            HareBox.Busy = (x, z) => Capercaillie.St != "off" && TerraMath.JsHypot(Capercaillie.M[0] - x, Capercaillie.M[1] - z) < 4
                                     || Grouse.St != "off" && TerraMath.JsHypot(Grouse.Cx - x, Grouse.Cz - z) < 3;
            Lynx = new Lynx(Land, Folk, Bear) { Season = () => true, Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Grass = Clods.Grass, ChronOnce = Folk.ChronOnce };   // step U245
            Goldfinch = new Goldfinch(Land, Lands, Folk, Sites) { Season = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0) > .5, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WindA = () => Tables.Wind.A, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, KidPlays = c => Kids.List.Exists(h => h.Play == c), ChronOnce = Folk.ChronOnce };   // step U246
            Dew = new Dew(Land, Lands, Folk, Sites) { Season = () => Weather.On, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U247
            SunShower = new SunShower(Land, Sites) { Season = () => Weather.On, Clear = () => Weather.Fine, Eve = () => EveningView.Eve, WaterY = () => Waterwheel.WaterY(Time.time), WindA = () => Tables.Wind.A, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Ripple = FishJumps.Ripple, Rainbow = Rainbow, ChronOnce = Folk.ChronOnce };   // step U248
            CloudShadows = new CloudShadows(Land) { Eve = () => EveningView.Eve, Murk = () => Weather.Cur != "clear" ? Weather.K : 0, WindA = () => Tables.Wind.A, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U249
            Monarchs = new Monarchs(Land, Lands) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), WindA = () => Tables.Wind.A, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U250
            Albatross = new Albatross(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, ChronOnce = Folk.ChronOnce };   // step U251
            Surf = new Surf(Land, Lands, Sites) { Eve = () => EveningView.Eve, RainK = () => Weather.Cur == "rain" ? Weather.K : 0, WindS = () => Tables.Wind.S, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U252
            if (Land.ArtRevision >= 455) { Breakers = new Breakers(Land, Lands, Sites) { WindS = () => Tables.Wind.S, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen }; Surf.Shore = Breakers.Take; }   // step U762
            Mantas = new Mantas(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U253
            FlyingFish = new FlyingFish(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U254
            if (Land.ArtRevision >= 455) Brine = new Brine(Land, () => GroundVersion);      // step U1139
            Starfish = new Starfish(Land, Lands, Sites) { Salt = Brine == null ? null : Brine.Sea, Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U255
            Lotuses = new Lotuses(Land, Lands, Sites) { Eve = () => EveningView.Eve, WindS = () => Tables.Wind.S, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U256
            Capybaras = new Capybaras(Land, Lands, Sites) { WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U257
            Bustards = new Bustards(Land, Lands) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U258
            Rheas = new Rheas(Land, Lands, Bustards) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U259
            Octopus = new Octopus(Land, Lands, Sites, Starfish) { Salt = Brine == null ? null : Brine.Sea, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U260
            Brook = new Brook(Land, Lands) { WorldV = () => Works.Version + Sites.Version + Land.BridgeVersion, Busy = () => Surface.Moving, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U261
            Geyser = new Geyser(Land, Lands) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, BrookCells = () => Brook.Cells, Wind = Tables.Wind, ChronOnce = Folk.ChronOnce };   // step U262
            FeatherGrass = new FeatherGrass(Land, Lands, Bustards) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, Wind = Tables.Wind, ChronOnce = Folk.ChronOnce };   // step U263
            Tortoise = new Tortoise(Land, Lands, Bustards) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U264
            Iguanas = new Iguanas(Land, Lands) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce };   // step U265
            Penguins = new Penguins(Land, Lands, Iguanas) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U266
            Cicada = new Cicada(Land, Lands, Folk) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U267
            Orcas = new Orcas(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), DolphinsOut = () => Dolphins.Pod != null, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U268
            WhaleShark = new WhaleShark(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), DolphinsOut = () => Dolphins.Pod != null, OrcasOut = () => Orcas.St != "off", Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U269
            Frigatebirds = new Frigatebirds(Land, Lands, Iguanas, Penguins) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U270
            Condors = new Condors(Land, Lands, Sites) { Apart = Land.ArtRevision >= 455, Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce };   // step U271
            Hummingbirds = new Hummingbirds(Land, Lands, Lotuses) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, ChronOnce = Folk.ChronOnce };   // step U272
            Armadillos = new Armadillos(Land, Lands, Bustards, Rheas) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U273
            Anteaters = new Anteaters(Land, Lands, Bustards, Rheas, Armadillos) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U274
            Armadillos.AnteatersAt = () => Anteaters.Has ? new[] { Anteaters.Cx, Anteaters.Cz } : null;   // the armadillos keep 4.5 from the anteater's place
            Ibises = new Ibises(Land, Lands, Sites, Bustards, Capybaras) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U275
            Toucans = new Toucans(Land, Lands, Folk) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U276
            Capuchins = new Capuchins(Land, Lands, Bustards, Toucans) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U277
            Toucans.CapuchinsAt = () => Capuchins.C; Toucans.Taken = c => Capuchins.Holds(c) || Howlers != null && Howlers.Holds(c) || Sloth != null && Sloth.Holds(c) || Harpy != null && Harpy.Holds(c);   // the toucans keep 6 from the capuchins' grove and off their trees
            Tapirs = new Tapirs(Land, Lands, Sites, Bustards, Capybaras) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U278
            Tapirs.IbisPatchAt = () => Ibises.L && Ibises.P != null ? new[] { Ibises.P.X, Ibises.P.Z } : null; Tapirs.AnvilAt = () => Capuchins.Anv;
            Ibises.TapirsAt = () => Tapirs.E;   // the ibises keep 4 from the tapirs' shore
            Coatis = new Coatis(Land, Lands, Bustards) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce };   // step U279
            Coatis.IbisPatchAt = () => Ibises.P != null ? new[] { Ibises.P.X, Ibises.P.Z } : null; Coatis.AnvilAt = () => Capuchins.Anv;   // the coatis' route keeps clear of the others
            Coatis.AnteaterAt = () => Anteaters.Has ? new[] { Anteaters.Cx, Anteaters.Cz } : null; Coatis.MoundNear = (x, z, r) => Anteaters.M.Exists(o => TerraMath.JsHypot(x - o.X, z - o.Z) < r);
            Coatis.ArmadillosAt = () => Armadillos.Has ? new[] { Armadillos.Cx, Armadillos.Cz } : null; Coatis.TapirsAt = () => Tapirs.E != null ? new[] { Tapirs.E, Tapirs.F } : null;
            GoldenTrees = new GoldenTrees(Land, Lands, Toucans) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce };   // step U280
            Jaguar = new Jaguar(Land, Lands, Sites, Bustards, Capybaras) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U281
            if (Land.ArtRevision >= 455) Jaguar.Deeper = .3;   // step U673
            Jaguar.IbisPatchAt = () => Ibises.P != null ? new[] { Ibises.P.X, Ibises.P.Z } : null; Jaguar.TapirsAt = () => Tapirs.E; Jaguar.CoatisAt = () => Coatis.R;   // its walk keeps clear of the others
            LeafcutterAnts = new LeafcutterAnts(Land, Lands, Bustards) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U282
            LeafcutterAnts.AnteaterAt = () => Anteaters.Has ? new[] { Anteaters.Cx, Anteaters.Cz } : null; LeafcutterAnts.MoundNear = (x, z, r) => Anteaters.M.Exists(o => TerraMath.JsHypot(x - o.X, z - o.Z) < r);
            LeafcutterAnts.AnvilAt = () => Capuchins.Anv; LeafcutterAnts.ArmadillosAt = () => Armadillos.Has ? new[] { Armadillos.Cx, Armadillos.Cz } : null;
            LeafcutterAnts.CoatisAt = () => Coatis.R; LeafcutterAnts.TapirsAt = () => Tapirs.E != null ? new[] { Tapirs.E, Tapirs.F } : null;   // the trail keeps clear of the others
            Macaws = new Macaws(Land, Lands, Sites, Bustards, Capybaras, Toucans) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce };   // step U283
            Macaws.IbisPatchAt = () => Ibises.P != null ? new[] { Ibises.P.X, Ibises.P.Z } : null; Macaws.TapirsAt = () => Tapirs.E; Macaws.JaguarAt = () => Jaguar.C; Macaws.JaguarWalk = () => Jaguar.P;
            Jaguar.MacawsAt = () => Macaws.C;   // the jaguar keeps 4 from the lick
            Howlers = new Howlers(Land, Lands, Toucans, Capuchins, GoldenTrees) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U284
            Capuchins.Taken = c => Howlers.Holds(c) || Sloth != null && Sloth.Holds(c) || Harpy != null && Harpy.Holds(c);   // the capuchins (and the toucans, above) keep off the howlers' trees
            RiverDolphins = new RiverDolphins(Land, Lands, Capybaras, Lotuses) { WaterY = () => Waterwheel.WaterY(Time.time), CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U285
            if (Land.ArtRevision >= 455) { RiverDolphins.Water = () => IslandWaters.FarBay(Land); RiverDolphins.AtX = 38; RiverDolphins.AtZ = 93; }   // step U673
            Sloth = new Sloth(Land, Lands, Toucans, Capuchins, GoldenTrees, Howlers) { StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, ChronOnce = Folk.ChronOnce };   // step U286
            BurrowingOwls = new BurrowingOwls(Land, Lands, Coatis) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U287
            BurrowingOwls.PlacesAt = () => new[] { LeafcutterAnts.C, Rheas.Has ? new[] { Rheas.Cx, Rheas.Cz } : null, Tortoise.C, Bustards.Has ? new[] { Bustards.Cx, Bustards.Cz } : null, FeatherGrass.C };
            BurrowingOwls.DiggersAt = () => new[] { Anteaters.Has ? new[] { Anteaters.Cx, Anteaters.Cz } : null, Armadillos.Has ? new[] { Armadillos.Cx, Armadillos.Cz } : null };
            BurrowingOwls.CapyRestAt = () => Capybaras.Site != null ? new[] { Capybaras.Site.Rx, Capybaras.Site.Rz } : null; BurrowingOwls.SlothAt = () => Sloth.Tree >= 0 ? new[] { Sloth.X, Sloth.Z } : null;
            Coatis.SycAt = () => BurrowingOwls.C;   // the coatis keep 2.5 from the owls
            Harpy = new Harpy(Land, Lands, Toucans, Capuchins, GoldenTrees, Howlers) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U288
            Harpy.SlothAt = () => Sloth.Tree >= 0 ? new[] { Sloth.X, Sloth.Z } : null;   // the nest keeps 3 from the sloth's tree
            SmokingHill = new SmokingHill(Land, Lands) { Eve = () => EveningView.Eve, WindA = () => Tables.Wind.A, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U289
            if (volcano != null) SmokingHill.Lake = () => volcano.Top;   // step U972
            CoralReef = new CoralReef(Land, Lands) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U290
            if (Land.ArtRevision >= 455) { CoralReef.Bay = c => CoralReef.Cove(Land, c); CoralReef.Beds = true; CoralReef.Lived = ReefHome; }   // step U672; step U1105: the reef's heads
            WarmSpring = new WarmSpring(Land, Lands) { WindA = () => Tables.Wind.A, WindS = () => Tables.Wind.S, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U291
            HermitCrabs = new HermitCrabs(Land, Lands) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U292
            FieryBrook = new FieryBrook(Land, Lands) { Front = Volcano.On(Land), Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U293
            Chameleon = new Chameleon(Land, Lands) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U294 (no rhino or warthogs yet)
            ReefShark = new ReefShark(Land, CoralReef) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U295
            HillLightning = new HillLightning(Land, Lands, SmokingHill) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPY = () => Camera.main != null ? Camera.main.transform.position.y : 30, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce };   // step U296
            GlowMushrooms = new GlowMushrooms(Land, Lands) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U297
            Pufferfish = new Pufferfish(Land, CoralReef, ReefShark) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U298
            Hippo = new Hippo(Land, Lands) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U299
            MorayEel = new MorayEel(Land, CoralReef, ReefShark) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U300
            Elephants = new Elephants(Land, Lands) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U301
            Zebras = new Zebras(Land, Lands, Elephants, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U302
            Giraffes = new Giraffes(Land, Lands, Elephants, Zebras, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U303
            ClownFish = new ClownFish(Land, CoralReef, ReefShark, MorayEel) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U304
            Meerkats = new Meerkats(Land, Lands, Elephants, Zebras, Giraffes, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U305
            Cuttlefish = new Cuttlefish(Land, CoralReef, ReefShark) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U306
            Rhino = new Rhino(Land, Lands, Elephants, Zebras, Giraffes, Meerkats, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U307
            Chameleon.RhinoPool = () => Rhino.Init ? Rhino.P : null;   // the chameleon keeps 1.3 from the wallow
            Dugong = new Dugong(Land, CoralReef, ReefShark, MorayEel, ClownFish) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U308
            Warthogs = new Warthogs(Land, Lands, Elephants, Zebras, Giraffes, Meerkats, Rhino, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U309
            Chameleon.Room = (x, z) => Land.ArtRevision < 455 || !(Leopard.Init && TerraMath.JsHypot(x - Leopard.X, z - Leopard.Z) < 2.2) && !(Sunbirds.Init && TerraMath.JsHypot(x - Sunbirds.X, z - Sunbirds.Z) < 1.6) && !(Baobab != null && Baobab.Init && TerraMath.JsHypot(x - Baobab.X, z - Baobab.Z) < 1.7) && Land.Around.Free(x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), .6);      // step U986: its tree stood in the sunbirds' shrub
            Chameleon.WarthogNest = () => Warthogs.Init ? Warthogs.N : null;   // the chameleon keeps 1.3 from the burrow
            Weavers = new Weavers(Land, Lands, Folk, Elephants, Zebras, Giraffes, Meerkats, Rhino, Warthogs, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U310
            Parrotfish = new Parrotfish(Land, CoralReef, ReefShark) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U311
            Scarab = new Scarab(Land, Lands, Elephants, Zebras, Giraffes, Meerkats, Rhino, Warthogs, Weavers, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U312
            CoconutCrab = new CoconutCrab(Land, Lands) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U313
            Lioness = new Lioness(Land, Lands, Elephants, Zebras, Giraffes, Meerkats, Rhino, Warthogs, Weavers, Scarab, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U314
            GardenEels = new GardenEels(Land, CoralReef, ReefShark, MorayEel, ClownFish, Dugong, Parrotfish) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U315
            Impalas = new Impalas(Land, Lands, Elephants, Zebras, Giraffes, Meerkats, Rhino, Warthogs, Weavers, Scarab, Lioness, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U316
            GobyShrimp = new GobyShrimp(Land, CoralReef, ReefShark, MorayEel, ClownFish, Dugong, Parrotfish, GardenEels) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U317
            Hornbill = new Hornbill(Land, Lands, Folk, Elephants, Zebras, Giraffes, Meerkats, Rhino, Warthogs, Weavers, Scarab, Lioness, Impalas, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U318
            Stingrays = new Stingrays(Land, CoralReef, ReefShark, MorayEel, ClownFish, Parrotfish, GardenEels, GobyShrimp) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U319
            SecretaryBird = new SecretaryBird(Land, Lands, Elephants, Zebras, Giraffes, Meerkats, Rhino, Warthogs, Weavers, Scarab, Lioness, Impalas, Hornbill, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U320
            Lionfish = new Lionfish(Land, CoralReef, ReefShark, MorayEel, ClownFish, Dugong, Parrotfish, GardenEels, GobyShrimp) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U321
            BeeEaters = new BeeEaters(Land, Lands, Meerkats, SecretaryBird) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U322
            MantisShrimp = new MantisShrimp(Land, CoralReef, ReefShark, MorayEel, ClownFish, Dugong, Parrotfish, GardenEels, GobyShrimp, Lionfish) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U323
            Triggerfish = new Triggerfish(Land, CoralReef, ReefShark, MorayEel, ClownFish, Dugong, Parrotfish, GardenEels, GobyShrimp, Lionfish, MantisShrimp) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U329
            Baboons = new Baboons(Land, Lands, Meerkats, BeeEaters) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U324
            FlyingFoxes = new FlyingFoxes(Land, Lands, CoconutCrab) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U325
            FishEagle = new FishEagle(Land, Lands, Folk, Elephants, Hippo, Weavers, Lioness, Hornbill, BeeEaters) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U326
            FiddlerCrabs = new FiddlerCrabs(Land, Lands, CoconutCrab) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U327
            Jacanas = new Jacanas(Land, Lands, Elephants, Hippo, FishEagle) { Shallows = Land.ArtRevision >= 455 ? IslandWaters.WarmCove : (System.Func<LandShape, System.Collections.Generic.List<int>>)null, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U328
            Hippo.Block = Jacanas.Block; FishEagle.NearJacanas = (x, z) => Jacanas.Near(x, z, 1);   // jcnBlock; the eagle fishes 1 from the pads
            Agamas = new Agamas(Land, Lands, SecretaryBird, BeeEaters, Baboons, WarmSpring, FieryBrook) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U330
            Tropicbirds = new Tropicbirds(Land, Lands, CoralReef, ReefShark, CoconutCrab, FiddlerCrabs, FlyingFoxes) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U331
            Sunbirds = new Sunbirds(Land, Lands, Folk, Meerkats, Agamas) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U332
            CleanerStation = new CleanerStation(Land, CoralReef, ReefShark, MorayEel, ClownFish, Dugong, Parrotfish, GardenEels, GobyShrimp, Lionfish, MantisShrimp, Triggerfish) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U333
            Porcupine = new Porcupine(Land, Lands, Agamas, Sunbirds, FishEagle, WarmSpring, FieryBrook) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U334
            Seahorses = new Seahorses(Land, CoralReef, ReefShark, Dugong, Parrotfish, CleanerStation) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U335
            Pangolin = new Pangolin(Land, Lands, Agamas, Sunbirds, Porcupine) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U336
            GiantClam = new GiantClam(Land, CoralReef, ReefShark, Parrotfish, CleanerStation, Seahorses) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U337
            Leopard = new Leopard(Land, Lands, Agamas, Sunbirds, Pangolin) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U338
            Barracudas = new Barracudas(Land, CoralReef, Tropicbirds) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U339
            BlackHeron = new BlackHeron(Land, Lands, Hippo, Elephants, Jacanas) { Shallows = Jacanas.Shallows, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U340
            Hippo.Block = (x0, z0, x1, z1) => BlackHeron.Block(x0, z0, x1, z1) || Jacanas.Block(x0, z0, x1, z1);   // jcnBlock asks cplBlock first
            SeaKrait = new SeaKrait(Land, Lands, CoralReef, ReefShark, CoconutCrab, FiddlerCrabs, FlyingFoxes, HermitCrabs, Tropicbirds, Barracudas) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U341
            Galago = new Galago(Land, Lands, FishEagle, Porcupine, Leopard, Pangolin) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U342
            Squid = new Squid(Land, CoralReef, Tropicbirds, Barracudas, Seahorses, GiantClam, SeaKrait) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U343
            Hyraxes = new Hyraxes(Land, Lands, Agamas, Pangolin, Porcupine, Sunbirds, Leopard) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX, CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, ChronOnce = Folk.ChronOnce };   // step U344
            SpinnerDolphins = new SpinnerDolphins(Land, Lands, CoralReef, Tropicbirds, Barracudas, Squid, Seahorses, GiantClam, SeaKrait) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U345
            Okapi = new Okapi(Land, Lands, FishEagle, Leopard, Hyraxes, Galago) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U346
            Hatchlings = new Hatchlings(Land, Lands, ReefShark, SeaKrait, Tropicbirds, CoconutCrab, FiddlerCrabs, FlyingFoxes, HermitCrabs, SpinnerDolphins, Squid) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U347
            Turacos = new Turacos(Land, Lands, FishEagle, Hornbill, Weavers, Galago, Okapi, Porcupine, Leopard) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U348
            Sunfish = new Sunfish(Land, CoralReef, Tropicbirds, Barracudas, SpinnerDolphins, Squid, Hatchlings, SeaKrait) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U349
            Colobus = new Colobus(Land, Lands, FishEagle, Turacos) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U350
            Tuna = new Tuna(Land, CoralReef, Tropicbirds, Barracudas, SpinnerDolphins, Sunfish, Squid) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U351
            Klipspringers = new Klipspringers(Land, Lands, Agamas, Hyraxes) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U352
            Shearwaters = new Shearwaters(Land, CoralReef, Tropicbirds, Barracudas, SpinnerDolphins, Sunfish, Tuna, Squid) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U353
            Vultures = new Vultures(Land, Lands, FishEagle, Turacos, Colobus) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U354
            Sailfish = new Sailfish(Land, CoralReef, Tropicbirds, Barracudas, SpinnerDolphins, Sunfish, Tuna, Shearwaters, Squid) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U355
            Mongooses = new Mongooses(Land, Lands, Sunbirds, Pangolin, Okapi, Galago, Leopard, Hyraxes, Klipspringers, Warthogs, Elephants) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U356
            GhostCrabs = new GhostCrabs(Land, Lands, Hatchlings, SeaKrait, Tropicbirds, CoconutCrab, FiddlerCrabs, FlyingFoxes) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U357
            Aardvark = new Aardvark(Land, Lands, Sunbirds, Mongooses) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U358
            GlowingSurf = new GlowingSurf(Land, Lands, Hatchlings, GhostCrabs, SeaKrait, Tropicbirds, CoconutCrab, FiddlerCrabs, FlyingFoxes) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U359
            Serval = new Serval(Land, Lands, Sunbirds, Mongooses, Aardvark) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U360
            YellowTangs = new YellowTangs(Land, CoralReef, ReefShark, Barracudas, SeaKrait, Hatchlings, GhostCrabs, GlowingSurf, Squid, Tropicbirds, SpinnerDolphins, Sunfish, Tuna, Shearwaters, Sailfish) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U361
            ManOWars = new ManOWars(Land, CoralReef, Tropicbirds, Barracudas, SpinnerDolphins, Sunfish, Tuna, Shearwaters, Sailfish, Squid, YellowTangs) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U365
            HumpheadWrasse = new HumpheadWrasse(Land, CoralReef, YellowTangs, Barracudas, SeaKrait, Hatchlings, GhostCrabs, GlowingSurf, Squid, Tropicbirds, SpinnerDolphins, Sunfish, Tuna, Shearwaters, Sailfish, ManOWars) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U367
            HammerheadSharks = new HammerheadSharks(Land, CoralReef, Tropicbirds, Barracudas, SpinnerDolphins, Sunfish, Tuna, Shearwaters, Sailfish, ManOWars, Squid, YellowTangs, HumpheadWrasse) { Spread = Land.ArtRevision >= 455 ? 2.6 : 1, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U369
            Mudskippers = new Mudskippers(Land, Lands, FiddlerCrabs, GhostCrabs, Hatchlings, GlowingSurf, SeaKrait, CoconutCrab, Tropicbirds, FlyingFoxes) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U371
            Turnstones = new Turnstones(Land, Lands, Mudskippers, FiddlerCrabs, GhostCrabs, Hatchlings, GlowingSurf, SeaKrait, CoconutCrab, Tropicbirds, FlyingFoxes) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U372
            Geckos = new Geckos(Lands, CoconutCrab) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U374
            WhiteTerns = new WhiteTerns(Land, Lands, Folk, CoconutCrab, Tropicbirds, GhostCrabs, Hatchlings, Mudskippers, Turnstones) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U376
            Cheetahs = new Cheetahs(Land, Lands, Agamas, Hyraxes, Klipspringers) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U362
            CoralSpawning = new CoralSpawning(Land, CoralReef, ReefShark, GiantClam, ClownFish, CleanerStation, Seahorses, GardenEels) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U363
            Gazelles = new Gazelles(Land, Lands, Agamas, Hyraxes, Klipspringers, Cheetahs) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U364
            Lovebirds = new Lovebirds(Land, Lands, FishEagle, Turacos, Colobus, Vultures) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U366
            Guineafowl = new Guineafowl(Land, Lands, Agamas, Hyraxes, Klipspringers, Cheetahs, Gazelles) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U368
            Caracal = new Caracal(Land, Lands, Guineafowl, Agamas) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U373
            LeopardTortoise = new LeopardTortoise(Land, Lands, Zebras, Meerkats, Elephants, Lioness, Rhino, Warthogs, Mongooses, Aardvark, Serval, Giraffes, Scarab) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U375
            CattleEgrets = new CattleEgrets(Land, Lands, Elephants) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U377
            Drongo = new Drongo(Land, Lands, Meerkats, LeopardTortoise) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U378
            CrabPlover = new CrabPlover(Land, Lands, GhostCrabs) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U379
            Oxpeckers = new Oxpeckers(Land, Lands, Zebras) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U380
            ReefHeron = new ReefHeron(Land, Lands, Mudskippers) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U381
            BatEaredFoxes = new BatEaredFoxes(Land, Lands, Aardvark) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U382
            BrownNoddies = new BrownNoddies(Tuna, Tropicbirds) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U383
            PiedKingfisher = new PiedKingfisher(Land, Lands, Elephants, Hippo, Jacanas, BlackHeron, FishEagle) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U384
            Remoras = new Remoras(HammerheadSharks) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U385
            NileMonitor = new NileMonitor(Land, Lands, Mongooses) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U386
            Sanderlings = new Sanderlings(Land, Lands, Turnstones, Mudskippers, GhostCrabs, Hatchlings, GlowingSurf, FiddlerCrabs, SeaKrait, CoconutCrab, Tropicbirds, FlyingFoxes) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U387
            Ostriches = new Ostriches(Land, Lands, Zebras) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U388
            Zebras.Busy = Ostriches.Busy;   // step U388: the zebras keep their spots clear of the ostriches
            PilotWhales = new PilotWhales(Land, Lands, CoralReef, Barracudas, Tropicbirds, HammerheadSharks, SpinnerDolphins, Sunfish, Tuna, Shearwaters, Sailfish,
                ManOWars, Squid, YellowTangs, HumpheadWrasse) { Spread = Land.ArtRevision >= 455 ? 1.8 : 1, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U389
            Hyenas = new Hyenas(Land, Lands, Lioness, Elephants, Zebras, Giraffes, Meerkats, Rhino, Warthogs, Weavers, Scarab) { Others = () => Land.ArtRevision >= 455 && Baboons.Init ? new[] { Baboons.X, Baboons.Z } : null, Again = Land.ArtRevision >= 455 ? 2 : 0, Radii = Land.ArtRevision >= 455 ? new[] { 4, 3.6, 4.4, 4.8, 3.2, 5.2, 5.6, 6, 6.4 } : new[] { 4, 3.6, 4.4 }, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U390
            Lorikeets = new Lorikeets(Land, Lands, WhiteTerns, CoconutCrab, Tropicbirds, GhostCrabs, Hatchlings, Mudskippers, Turnstones) { CamX = () => Tables.CamX,
                CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U391
            DikDiks = new DikDiks(Land, Lands, Giraffes) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U392
            FrigateRobber = new FrigateRobber(Land, Tropicbirds) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U393
            Termites = new Termites(Land, Mongooses) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U394
            NicobarPigeons = new NicobarPigeons(Land, Lands, WhiteTerns, Lorikeets, CoconutCrab, FlyingFoxes, Tropicbirds, GhostCrabs, Hatchlings, Mudskippers, Turnstones,
                FiddlerCrabs) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U395
            FiscalShrike = new FiscalShrike(Land, Lands, Pangolin, Meerkats, Mongooses, Aardvark, Lioness, NileMonitor, Cheetahs, Gazelles, Guineafowl, Hyenas,
                Caracal) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U396
            SeaTurtle = new SeaTurtle(Land, Lands, Hatchlings, Tropicbirds) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                ChronOnce = Folk.ChronOnce };   // step U397
            Baobab = new Baobab(Land, Lands, Sunbirds, Mongooses, FiscalShrike, Aardvark, Lioness, NileMonitor, Cheetahs, Gazelles, Guineafowl, Hyenas, Caracal,
                Warthogs, DikDiks) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U398
            Baobab.Room = (x, z) => Land.ArtRevision < 455 || !(Chameleon.C != null && TerraMath.JsHypot(x - Chameleon.C[0], z - Chameleon.C[1]) < 1.7) && !(Leopard.Init && TerraMath.JsHypot(x - Leopard.X, z - Leopard.Z) < 2.4);      // step U1118: the chameleon's acacia grew in its crown
            Cassiopea = new Cassiopea(Land, CoralReef, ReefShark, Parrotfish, GardenEels, GobyShrimp, Lionfish, MorayEel, ClownFish, MantisShrimp, Triggerfish,
                CleanerStation, Seahorses, GiantClam, CoralSpawning, Dugong) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U399
            Mousebirds = new Mousebirds(Land, Lands, Pangolin, Mongooses, Aardvark, Lioness, NileMonitor, Cheetahs, Gazelles, Guineafowl, FiscalShrike, Baobab,
                Hyenas, Caracal) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U400
            Boxfish = new Boxfish(Land, CoralReef, ReefShark, Parrotfish, Cassiopea, GardenEels, GobyShrimp, Lionfish, MorayEel, ClownFish, MantisShrimp, Triggerfish,
                CleanerStation, Seahorses, GiantClam, CoralSpawning, Dugong) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U401
            Sandgrouse = new Sandgrouse(Land, Lands, WarmSpring) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U402
            MonkSeal = new MonkSeal(Land, Lands, ReefShark, Hatchlings, SeaTurtle, SeaKrait, Tropicbirds, CoconutCrab, FiddlerCrabs, FlyingFoxes, SpinnerDolphins, Squid,
                HermitCrabs) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U403
            Roller = new Roller(Land, Lands, Meerkats, Pangolin, Mongooses, Aardvark, Lioness, NileMonitor, Cheetahs, Gazelles, Guineafowl, FiscalShrike, Baobab,
                Hyenas, Caracal, Mousebirds) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U404
            SpinyLobsters = new SpinyLobsters(Land, CoralReef, ReefShark, Parrotfish, Cassiopea, GardenEels, GobyShrimp, Lionfish, MorayEel, ClownFish, MantisShrimp,
                Triggerfish, CleanerStation, Seahorses, GiantClam, CoralSpawning, Dugong, Boxfish) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U405
            GroundSquirrels = new GroundSquirrels(Land, Lands, Meerkats, Agamas, Pangolin, Mongooses, Aardvark, NileMonitor, Cheetahs, Gazelles, Guineafowl, FiscalShrike,
                Baobab, Roller, Lioness, Hyenas, Caracal, Mousebirds) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U406
            EagleRay = new EagleRay(Land, CoralReef, ReefShark, Parrotfish, Cassiopea, SpinyLobsters) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                ChronOnce = Folk.ChronOnce };   // step U407
            Hamerkop = new Hamerkop(Land, Lands, PiedKingfisher, WarmSpring, FieryBrook, FishEagle) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                ChronOnce = Folk.ChronOnce };   // step U408
            Trumpetfish = new Trumpetfish(Land, Parrotfish) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U409
            Sengis = new Sengis(Land, Lands, Agamas, Pangolin, PiedKingfisher, FiscalShrike, FishEagle, Mongooses, Aardvark, NileMonitor, Cheetahs, Gazelles, Guineafowl, Baobab,
                Roller, GroundSquirrels, Lioness, Hyenas, Caracal, Mousebirds, Hamerkop) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                ChronOnce = Folk.ChronOnce };   // step U410
            SeaCucumber = new SeaCucumber(Land, CoralReef, ReefShark, Parrotfish, Cassiopea, SpinyLobsters, EagleRay) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U411
            Queleas = new Queleas(Land, Lands, Meerkats, Agamas, Mongooses, Aardvark, NileMonitor, Cheetahs, Gazelles, Guineafowl, FiscalShrike, Baobab, Roller,
                GroundSquirrels, Lioness, Hyenas, Caracal, Sengis, Hamerkop) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                ChronOnce = Folk.ChronOnce };   // step U412
            Needlefish = new Needlefish(Land, CoralReef, ReefShark, Parrotfish, SpinyLobsters, EagleRay) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U413
            Kudu = new Kudu(Land, Lands, Meerkats, Agamas, Elephants, FishEagle, Mongooses, Aardvark, NileMonitor, Cheetahs, Gazelles, Guineafowl, FiscalShrike, Baobab,
                Roller, GroundSquirrels, Lioness, Hyenas, Caracal, Sengis, Hamerkop, Queleas) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U414
            if (Land.ArtRevision >= 455) Kudu.Crowd = (x, z) => { double near = 9; void By(bool there, double bx, double bz, double r) { if (there) near = System.Math.Min(near, TerraMath.JsHypot(bx - x, bz - z) - r); } By(Porcupine.Init, Porcupine.Nx, Porcupine.Nz, .7); By(Pangolin.Init, Pangolin.X, Pangolin.Z, .3); if (Warthogs.Init) By(true, Warthogs.N[0], Warthogs.N[1], .3); return near; };      // step U1159: the porcupine dug beneath their feet
            SeaHare = new SeaHare(Land, CoralReef, ReefShark, Parrotfish, Cassiopea, SpinyLobsters, EagleRay, SeaCucumber) { Narrow = Land.ArtRevision >= 455, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U415
            WildDogs = new WildDogs(Land, Lands, Meerkats, Agamas, Elephants, Mongooses, Aardvark, NileMonitor, Cheetahs, Gazelles, Guineafowl, FiscalShrike, Baobab,
                Roller, GroundSquirrels, Lioness, Hyenas, Caracal, Sengis, Hamerkop, Queleas, Kudu) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U416
            Calf = new Calf(Land, Lands, Cows, Flock) { Eve = () => EveningView.Eve, Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0),
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamPX = () => Camera.main != null ? Camera.main.transform.position.x : Tables.CamX,
                CamPZ = () => Camera.main != null ? -Camera.main.transform.position.z : Tables.CamZ + 1, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U417
            SeabirdColony = new SeabirdColony(Land, Lands) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX,
                CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U418
            RedDeer = new RedDeer(Land, Lands) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                ChronOnce = Folk.ChronOnce };   // step U419
            ApiaryBees = new ApiaryBees(Land, Lands, Sites) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX,
                CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist };   // step U420
            Beekeeper = new Beekeeper(Land, Lands, Sites) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0, CamX = () => Tables.CamX,
                CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U421
            BirdWatcher = new BirdWatcher(Land, Lands, Sites, SeabirdColony) { Eve = () => EveningView.Eve, RainK = () => Weather.IsRain ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U422
            Trout = new Trout(Lands, Brook) { Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U423
            DeerDrink = new DeerDrink(RedDeer, Brook) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U424
            FawnPlay = new FawnPlay(Land, RedDeer) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U433
            RedDeer.Fawn = FawnPlay;
            BrookSpring = new BrookSpring(Brook) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U425
            GreySeals = new GreySeals(Land, Lands, Sites) { CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time),
                WaterRot = Decor.WaterRot, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U426
            Skua = new Skua(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, WaterY = () => Waterwheel.WaterY(Time.time), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U427
            Gannets = new Gannets(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, WaterY = () => Waterwheel.WaterY(Time.time), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U428
            Eiders = new Eiders(Land, Lands, Sites) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw,
                WaterY = () => Waterwheel.WaterY(Time.time), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U429
            GuillemotChick = new GuillemotChick(Land, Lands, Sites, SeabirdColony) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time), Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce };   // step U430
            SprayRainbow = new SprayRainbow(Lands, Brook, Trout) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, ChronOnce = Folk.ChronOnce };   // step U431
            EagleOwl = new EagleOwl(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.Cur == "rain" || Weather.Cur == "storm" ? Weather.K : 0, WaterY = () => Waterwheel.WaterY(Time.time),
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, SpringC = () => BrookSpring.C, ChronOnce = Folk.ChronOnce };   // step U432
            BrookBear = new BrookBear(Land, Lands, Brook, Trout) { Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX,
                CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, ChronOnce = Folk.ChronOnce };   // step U434
            SeaOtters = new SeaOtters(Land, Lands, Sites) { Eve = () => EveningView.Eve, StormK = () => Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, WaterY = () => Waterwheel.WaterY(Time.time), Project = OnScreen, Ripple = FishJumps.Ripple, ChronOnce = Folk.ChronOnce,
                Taken = (x, z) => LogTurtles.LogShown && System.Math.Abs(x - LogTurtles.Px) < 3 && System.Math.Abs(z - LogTurtles.Pz) < 3 };   // step U435; U824: not across the turtles' log
            Mouflons = new Mouflons(Land, Lands) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U436
            Peregrines = new Peregrines(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, CamPitch = () => Tables.CamPitch, WaterY = () => Waterwheel.WaterY(Time.time), ChronOnce = Folk.ChronOnce };   // step U437
            Pikas = new Pikas(Land, Lands, Sites) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, CamYaw = () => Tables.CamYaw, Project = OnScreen, GeyC = () => Geyser.C, ChronOnce = Folk.ChronOnce };   // step U438
            Dipper = new Dipper(Lands, Brook) { Eve = () => EveningView.Eve, WetK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ,
                CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U439
            Lambs = new Lambs(Land, Lands, Sites, Flock) { Eve = () => EveningView.Eve, Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0),
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Project = OnScreen, ChronOnce = Folk.ChronOnce };   // step U440
            Brood = new Brood(Land, Lands, Sites, Hens, Folk) { Eve = () => EveningView.Eve, Phase = () => Weather.SummerPhase(Folk.Journal != null ? Folk.Journal.PlayT : 0),
                Rain = () => (Weather.IsRain || Weather.Cur == "storm") && Weather.K > .25, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist,
                ChronOnce = Folk.ChronOnce };   // step U441
            Brood.Alarm = Hawk.AlarmAt;   // step U521: the brood hen sits while the hawk is over her farm
            Anthills = new Anthills(Land, Lands, Sites, Folk, Bear) { Settled = Land.ArtRevision >= 455, Eve = () => EveningView.Eve, RainK = () => Weather.IsRain || Weather.Cur == "storm" ? Weather.K : 0,
                CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, Sett = () => Badger.C, ChronOnce = Folk.ChronOnce };   // step U442
            Chimpanzees = new Chimpanzees(Land, Lands, FishEagle, Turacos, Colobus, Vultures, Lovebirds) { Eve = () => EveningView.Eve, CamX = () => Tables.CamX, CamZ = () => Tables.CamZ, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce };   // step U370
            Bear.Busy = (x, z) => Boar.St != "off" && System.Math.Sqrt((Boar.X - x) * (Boar.X - x) + (Boar.Z - z) * (Boar.Z - z)) < 8;
            Voyage = new Voyage(Land, Lands, Sites, Works.Stock, Folk);     // step U86
            var texts = Resources.Load<TextAsset>("TerraMir/chronicle");
            if (texts == null) Debug.LogError("TerraMir: Resources/TerraMir/chronicle.json is missing");
            else Chronicle = new Chronicle(JsonUtility.FromJson<ChronicleTexts>(texts.text), Land, Lands, Sites, Folk) { Decor = Decor };   // step U643
            Doings = new Doings(Land, Sites, Folk, Kids)              // step U645
                { SceneOf = f => f == MushroomString.F ? MushroomString : f == TreeHammock.F ? TreeHammock : f == BedWatering.F ? BedWatering : f == TightRope.F ? TightRope : (object)Scenes.Find(s => s.Holds(f)) };
            Picked = null; PickedKid = null; Touch = null; PickedCell = -1;
            Wishes = new Wishes(Land, Lands, Sites, Folk) { Kids = Kids, Decor = Decor, Eve = () => EveningView.Eve, Opens = () => Folk.Journal.Settled, AllDone = () => Folk.Journal.GoalIdx() >= Folk.Journal.Goals.Length };   // step U644
            Folk.Journal.Wishes = Wishes; Lives = Land.ArtRevision >= 455 ? new Lifestory(Sites, Folk, Kids, Doings, Wishes) { Home = f => Walks.Home(f) } : null;   // step U1212
            if (Birthday != null) { Birthday.Lives = Lives; Doings.Guest = h => FeastOf(h)?.Says(h) ?? Kite?.Says(h); Birthday.Kept += Lives.Feasted; Birthday.Greeted += Lives.Greeted; Birthday.Ready = () => Time.time > 20 && Folk.FestT <= 0 && (Housewarming == null || Housewarming.St == "off") && (Landfall == null || Landfall.St == "off"); }      // step U1213
            Sites.Moved = (was, now) => { Kids.Moved(was, now); Wishes.Moved(was, now); };      // step U847
            Openings = Land.ArtRevision >= 455 ? new Openings(Sites) { Say = m => Folk.Journal.Note(m, Openings.SHOWN, Openings.DELAY, true) } : null;   // step U839
            var sights = Resources.Load<TextAsset>("TerraMir/sights");
            if (sights == null) Debug.LogError("TerraMir: Resources/TerraMir/sights.json is missing");
            else Notebook = new Notebook(JsonUtility.FromJson<SightSet>(sights.text))   // step U642: NotebookView looks for it
            {
                Folk = Folk, Kids = Kids, OnScreen = OnScreen, PlayT = () => Folk.Journal.PlayT, Opens = () => Folk.Journal.Settled,
                Hidden = (k, x, y, z, size) => { var p = Notebook.Pose(k, x, y, z, size); return SightNow() is ViewLine v && !v.Between(x, y, z, p.X, p.Y, p.Z, System.Math.Min(.3, p.Wide * .12)); },   // step U715
                Reach = (x, y, z) =>                              // step U685
                {
                    int i = Mathf.FloorToInt((float)x), j = Mathf.FloorToInt((float)z);
                    return Land.Inb(i, j) && !Lands.Hidden(Land.Idx(i, j)) && y > Land.SampleY(x, z) - .5 && y < 40;
                }
            };
            if (Notebook != null && Land.ArtRevision >= 455) Touch = new SightTouch(Notebook)   // step U721
            {
                Whole = true, Clear = (x, y, z) => { var c = Camera.main; if (c == null || !(SightNow() is ViewLine v)) return true; var p = c.transform.position; return v.Between(x, y, z, p.x, p.y, -p.z, .1); }
            };
            var tidings = Touch == null ? null : Resources.Load<TextAsset>("TerraMir/tidings");
            if (Touch != null && tidings == null) Debug.LogError("TerraMir: Resources/TerraMir/tidings.json is missing");
            Tidings = tidings == null ? null : new Tidings(JsonUtility.FromJson<TidingSet>(tidings.text), Notebook);   // step U829: a message is touched, and the camera shows what it tells of
            Sites.Campaign.Places = Land.ArtRevision >= 455 ? new Mysteries(Sites) { Decor = Decor } : null; Sites.Campaign.Letters = Land.ArtRevision >= 455 ? new Neighbours(Sites) { Decor = Decor } : null;   // steps U841, U896
            Sites.YardInfo = Voyage.Info;
            Sites.PierInfo = Voyage.BoatLine;   // step U514
            Sites.TripInfo = Voyage.TripLine;   // step U700
            Stablemates = new Barnfriends(PlayerPrefs.GetString(EarthTool.STABLEMATES, "")); Peeks = new Peeks(PlayerPrefs.GetString(EarthTool.INSIDES, "")); Plays = new Amusements(Sites, PlayerPrefs.GetString(EarthTool.PLAYS, "")) { Day = EarthTool.Daynumber, Young = () => Seeklife != null && Seeklife.Players > 0, Wheel = Potterswheel, Seen = kind => !Peeks.New(kind), Met = Fishmet, Heard = () => Heard != null ? Heard.Count : 0, Hits = () => Ringed != null ? Ringed.Best : 0, Row = () => Hosting != null ? Hosting.Best : 0, Dyed = () => Vats != null ? Vats[0].Book.Kinds : 0, Weighed = () => Stallkeepers != null ? Stallkeepers[0].Book.Served : 0, Boat = () => Boatberth == null || Boatberth.Quay == null ? null : Ownboat.Own ? Ownboat.Name : "", Site = () => Wallcrew != null && Wallcrew.Calls, Bush = () => Berrylife != null && Berrylife.Calls, Picked = Juicy, Hays = () => Mowlife != null && Mowlife.Calls, Geodes = () => Geodelife != null && Geodelife.Calls, Shore = () => Skyfirelife != null && Skyfirelife.Calls, Comb = Combs, Puss = () => Pusslife != null && Pusslife.Lodgers > 0, Easel1 = () => Easels().Count > 0, Beach1 = () => Sandlife != null && Sandlife.Calls, Meadow1 = () => Garlandlife != null && Garlandlife.Calls, Skims1 = () => Skimlife != null && Skimlife.Calls, Kennel1 = () => Wooflife != null && Wooflife.Lodgers > 0, Ships = () => Shipwrights != null ? Shipwrights.Ship.Gone : 0, Won = () => Regatta != null ? Regatta.Book.Wins : 0, Chart = () => Freesail != null ? Freesail.Chart.Places.Count : 0, News = () => EarthTool.Lognews(Voyage), Beds = Bedcalls, Lawn = () => Songlawn != null && !(Weather.IsRain && Weather.K > .3), Kites = () => Kite != null && !(Weather.IsRain && Weather.K > .3) && Kite.Whom() != null }; Onward = new Onward(Sites, Lands, Land) { Peeks = Peeks, Plays = Plays, Book = Notebook, Journal = Folk.Journal, Treats = () => Stablemates.Waits(EarthTool.Daynumber()), Wish = () => Wishes.Now != null, Docked = () => Ship != null && Ship.St == "dock" && Ship.Off != null };   // step U853
            if (Land.ArtRevision >= 455 && Sites.Campaign.Active) Freetime = new Freetime(Sites, PlayerPrefs.GetInt(EarthTool.FREETIME, 0), PlayerPrefs.GetInt(EarthTool.FREETIME + "2", 0))      // step U1241
            {
                Count = Freecount, Most = w => w == Freetime.What.Fly ? Skylog.LANDS : w == Freetime.What.Fish ? Catch.Of : w == Freetime.What.Kite ? Kitebook.TRICKS.Length : w == Freetime.What.Stars ? Eyepiece.KINDS : w == Freetime.What.Horses ? 3 * Barnfriends.HEARTS : w == Freetime.What.Rooms ? Peeks.ROOMS : w == Freetime.What.Harp ? Guslitune.ALL.Length : w == Freetime.What.Tale ? Core.Fables.ALL.Length : w == Freetime.What.Rings ? Ringbook.MOST : w == Freetime.What.Cat ? Purring.CATS : w == Freetime.What.Dog ? Woofing.DOGS * Woofing.TRICKS : 0,
                Dry = () => !(Weather.IsRain && Weather.K > .3), Child = () => Kite != null && Kite.Whom() != null, Aboard = () => Voyage.Exploring && Voyage.St != "none", Wheel = Potterswheel, Moored = () => Boatberth != null && Boatberth.Quay != null, Site = () => Wallcrew != null && Wallcrew.Calls, Bush = () => Berrylife != null && Berrylife.Calls, Picked = Juicy, Hays = () => Mowlife != null && Mowlife.Calls, Geodes = () => Geodelife != null && Geodelife.Calls, Shore = () => Skyfirelife != null && Skyfirelife.Calls, Comb = Combs, Puss = () => Pusslife != null && Pusslife.Lodgers > 0, Easel1 = () => Easels().Count > 0, Beach1 = () => Sandlife != null && Sandlife.Calls, Meadow1 = () => Garlandlife != null && Garlandlife.Calls, Skims1 = () => Skimlife != null && Skimlife.Calls, Kennel1 = () => Wooflife != null && Wooflife.Lodgers > 0, Shown = b => !Lands.Hidden(Land.Idx(b.I, b.J)), Tried = w => w == Freetime.What.Style ? false : w < Freetime.What.Stars || w == Freetime.What.Log || w == Freetime.What.Bake || w == Freetime.What.Harp || w == Freetime.What.Tale || w == Freetime.What.Rings || w == Freetime.What.Dinner || w == Freetime.What.Scarf || w == Freetime.What.Stall || w == Freetime.What.Boat || w == Freetime.What.Regatta || w == Freetime.What.Freesail || w == Freetime.What.Ship || w == Freetime.What.Walls || w == Freetime.What.Berries || w == Freetime.What.Jam || w == Freetime.What.Mow || w == Freetime.What.Stones || w == Freetime.What.Skyfire ? Plays.Tried(FREEPLAYS[(int)w]) : Freecount(w) > 0,
                Beds = () => { if (Beds == null) return (-1, 0); int call = Beds.Calls(out int c); return c < 0 ? (-1, 0) : call > 0 ? (call, 0) : Beds.At(c) is Ownbed.Bed own ? (3, Beds.Left(own)) : (0, 0); }
            };
            Groundwork = Sites.Campaign.Active ? new Groundwork(Sites, Land, Works) : null;
            Sites.Access = Sites.Campaign.Active ? new Approach(Sites, Land, Works, Stairs) { Bridge = b => Crossing.Toward(Bridges, Land, Lands, Sites.Reach(), Crossing.Doorstep(Sites, b).Contains, out int all) is BridgeCheck way ? Bridges.Cost(way.Br) * all : 0 } : null;   // step U887
            Meanwhile = new Meanwhile(Sites) { Plays = Plays, Party = () => FeastNow is Gathering g ? g is BirthdayFeast b ? "День рождения: " + (b.StarKid ? Doings.KidName(b.StarK) : Folk.Name(b.StarK)) : "Новоселье: заглянуть на праздник" : null, Ground = Groundwork, Book = Notebook, Wishes = Wishes, Journal = Folk.Journal, Peeks = Peeks, Docked = () => Onward.Docked() && Ship.Lack() == "", Keep = () => { int next = Voyage.NextLand(); return Sites.Campaign.Stage >= 2 && next != 0 && !Voyage.Exploring ? Voyage.Fare(next) : 0; } };   // step U702
            Windmill = new Windmill(Land, Lands, Sites) { Wind = Tables.Wind, ChronOnce = Folk.ChronOnce };   // step U89
            Ship = new TradeShip(Land, Lands, Sites, Works.Stock, Decor, Folk);                         // step U91
            Sites.MarketInfo = Ship.MarketLine;   // step U517
            Inn = new Inn(Land, Lands, Sites, Folk, Ship) { Eve = () => EveningView.Eve, Rain = () => Weather.IsRain && Weather.K > .45, NearBy = Tables.NearBy };   // step U93
            Sites.InnGuests = Inn.Guests;
            Stable = new Stable(Land, Lands, Sites) { Wind = Tables.Wind, NearBy = Tables.NearBy, CamDist = () => Tables.CamDist, ChronOnce = Folk.ChronOnce,
                                                      Eve = () => EveningView.Eve, Rain = () => Weather.IsRain && Weather.K > .5 };   // steps U94, U95
            Sites.CartInfo = Stable.Cart.Info;
            NHall = new NHall(Land, Lands, Sites) { Wind = Tables.Wind, Eve = () => EveningView.Eve, Rain = () => Weather.IsRain && Weather.K > .35, NearBy = Tables.NearBy, ChronOnce = Folk.ChronOnce };   // step U96
            Rowing = new Rowing(Land, Lands, Sites) { Eve = () => EveningView.Eve, Rain = () => Weather.IsRain && Weather.K > .35, NearBy = Tables.NearBy, ChronOnce = Folk.ChronOnce, Kept = c => Boatberth != null && Boatberth.Kept(c) };   // step U99
            Sites.BoatsInfo = Rowing.Info;
            // step U14: the saved game, if there is one (load() in the prototype); otherwise a new game
            bool readable = true;
#if UNITY_EDITOR
            bool districtPreview = UnityEditor.SessionState.GetBool("TerraMir.District447", false);
            if (districtPreview || UnityEditor.SessionState.GetBool("TerraMir.ArtReview445",false)) { saveOff = true; artPreview = true; }
#endif
            starts = Sites.List.Count; var save = artPreview ? null : SaveStore.Read(out readable); bool spared = false;
            if (!readable || save != null && SaveGame.Refusal(save, Land, Sites).Length > 0)   // step U737: the game as it was at the last good start instead of a new world
            {
                var spare = SaveStore.Spare(); if (spare != null && SaveGame.Refusal(spare, Land, Sites).Length == 0) { SaveStore.PutAside(); save = spare; readable = spared = true; Debug.LogWarning("TerraMir: the save could not be used, the one of the last start is taken"); }
            }
            Wardrobe.Clear(); PetNames.Clear(); Folk.Many = Land.ArtRevision >= 455;   // steps U854, U858
            if (save != null && SaveGame.Apply(save, Land, Lands, Works, Sites, Folk))
            {
                Wardrobe.Load(save.wd); PetNames.Load(save.pn); Folk.ClearMonuments();
                if (!spared) SaveStore.KeepSpare();
                Loaded = true; Voyage.Charter=save.charter; Voyage.Due = save.vy > 0 ? System.Math.Max(0, save.vyDue) : 0;
                Voyage.Pend = Mathf.Clamp(save.vy, 0, 8);   // voyLoad: the voyage under way sets out again (the prototype clamps to 4)
                LoadShip(save);                               // step U91
                FallingStars.Wishes = Mathf.Max(0, save.starN);   // step U626
                Notebook?.Load(save);                             // step U642
                Chronicle?.Load(save);                            // step U643
                Wishes.Load(save);                                // step U644
                Lives?.Load(save.lv);                             // step U1212
                Birthdays?.Load(save.bd);                         // step U1213
                Beds?.Load(save.gb);                              // step U1238
                Walks.AtHome();                                   // step U677
                clockSeen = Sites.NowSeconds(); long back = ClockBack.By(save.seen, clockSeen); ClockBack.Shift(Sites, Voyage, back); if (back > 0) PendingToast = ClockBack.SAID;   // step U860
                if (save.seen > 0) Welcome = Away.Of(Sites, Voyage.Exploring && Voyage.LeftSeconds <= 0 ? Voyage.Goal : 0, Sites.NowSeconds() - save.seen);   // step U710
            }
            else
            {
                if (save != null || !readable)
                {
                    Debug.LogWarning("TerraMir: the save does not fit this world (" + (save != null ? SaveGame.Refusal(save, Land, Sites) : "unreadable") + "), a new game starts");
                    SaveStore.PutAside();
                }
                Folk.Spawn(StartFolk);
            }
#if UNITY_EDITOR
            if (districtPreview) DistrictPreview.Populate(Sites);
#endif
            if (Land.ArtRevision >= 455) Stature.Set(Lioness, Hyenas, Cheetahs, Aardvark, Caracal, BatEaredFoxes, Pangolin, Serval, Fox, Heron, Anteaters, BrookBear, Elephants, Condors);      // step U1119
            Land.Pads?.Look(); Surface.RebuildAll(); GroundVersion++;      // step U1083: once, when all that stands on it is known; it was built three times over
            if (!artPreview) Sites.Campaign.Places?.Settle();   // step U841
            // unlockReady: what is already reached when the game starts is marked without gifts or toasts
            Folk.Journal.Check();
            Folk.Journal.Ready = true;
            if (Chronicle != null) { Chronicle.Ship = Ship; Chronicle.Start(); }   // step U643

            var landShader = Shader.Find("TerraMir/Land");
            var waterShader = Shader.Find("TerraMir/Water");
            if (landShader == null || waterShader == null) Debug.LogError("TerraMir: shaders TerraMir/Land or TerraMir/Water not found");
            landMat = new Material(landShader != null ? landShader : Shader.Find("Standard")); Draws.Turf = landShader != null ? landMat : null;      // step U1112
            waterMat = new Material(waterShader != null ? waterShader : Shader.Find("Standard"));

            BindBiomeMap(); landMat.SetFloat("_Terraces", Land.ArtRevision >= 452 ? (float)LandShape.STEP : 0);   // step U892
            if (Land.ArtRevision >= 455) DrawSeaFloor();
            waterMat.SetTexture("_Ripples", Resources.Load<Texture2D>("TerraMir/Textures/HeadlandWater"));
            landMat.SetTexture("_Snow", Resources.Load<Texture2D>("TerraMir/Textures/LivingSnow"));
            landMat.SetTexture("_Grass", Resources.Load<Texture2D>("TerraMir/Textures/LivingGrass"));
            landMat.SetTexture("_Rock", Resources.Load<Texture2D>("TerraMir/Textures/LivingRock"));
            landMat.SetTexture("_Seabed",Resources.Load<Texture2D>("TerraMir/Textures/LivingSand"));
            landMat.SetTexture("_Paving", Resources.Load<Texture2D>("TerraMir/Textures/HeadlandPaving")); landMat.SetTexture("_Lanes", Resources.Load<Texture2D>("TerraMir/Textures/Lanes")); DrawLanes(); DrawInland();
            chunksX = (Land.W + ChunkCells - 1) / ChunkCells; chunksZ = (Land.H + ChunkCells - 1) / ChunkCells;
            for (int cz = 0; cz < chunksZ; cz++)
                for (int cx = 0; cx < chunksX; cx++)
                    chunks.Add(MakeChunk(cx * ChunkCells, cz * ChunkCells));
            MakeWater();
        }

        Chunk MakeChunk(int i0, int j0)
        {
            var ch = new Chunk { I0 = i0, J0 = j0, I1 = Mathf.Min(Land.W, i0 + ChunkCells), J1 = Mathf.Min(Land.H, j0 + ChunkCells) };
            int S = LandSurface.S, na = (ch.I1 - ch.I0) * S + 1, nb = (ch.J1 - ch.J0) * S + 1;
            ch.Net = NetOf(na, nb);
            ch.Mesh = new Mesh { name = $"Land {i0},{j0}" };
            ch.Mesh.indexFormat = IndexFormat.UInt16;
            ch.Mesh.MarkDynamic();
            Fill(ch);
            ch.Cuts = CutsOf(ch); Whole(ch);
            ch.Mesh.RecalculateBounds();
            var go = new GameObject(ch.Mesh.name);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = ch.Mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = landMat; mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true;
            return ch;
        }

        void Fill(Chunk ch)
        {
            int S = LandSurface.S, NX = Surface.NX, na = (ch.I1 - ch.I0) * S + 1, nb = (ch.J1 - ch.J0) * S + 1; var net = ch.Net;
            for (int b = 0; b < nb; b++)
                for (int a = 0; a < na; a++)
                {
                    int v = b * na + a, g = (ch.J0 * S + b) * NX + ch.I0 * S + a;
                    net.V[v] = new Vector3(Surface.PosX[g], Surface.Hgt[g], -Surface.PosZ[g]);
                    net.Nrm[v] = new Vector3(Surface.Nor[g * 3], Surface.Nor[g * 3 + 1], -Surface.Nor[g * 3 + 2]);
                    // The textured land shader reads the vertex colour as the brush marks: r = preview, g = bad cells, b = refusal flash; a = how fast the terraces climb (step U892).
                    net.Col[v] = new Color(Surface.Mark[g * 3], Surface.Mark[g * 3 + 1], Surface.Mark[g * 3 + 2], Mathf.Min(1, Surface.Rise[g] * .25f));
                    net.Uv[v] = new Vector2(Surface.Layer[g], Surface.Paving[g]);
                }
            ch.Mesh.vertices = net.V; ch.Mesh.normals = net.Nrm; ch.Mesh.colors32 = net.Col; ch.Mesh.uv = net.Uv;
        }

        // step U796 (Core/GroundNet): seen from high above, the flat parts of the ground are drawn with larger squares
        GroundNet net; bool sparse; int oldA0 = 0, oldA1 = int.MaxValue / 2, oldB0 = 0, oldB1 = int.MaxValue / 2;      // what has changed since the net was looked at
        void Thin()
        {
            var cam = Camera.main; if (cam == null || Land == null || Land.ArtRevision < 455) return; var album = AlbumView.Now; float half = cam.fieldOfView * .5f * Mathf.Deg2Rad, down = (float)System.Math.Asin(Mathf.Clamp(-cam.transform.forward.y, -1, 1)) + half, near = cam.transform.position.y / Mathf.Max(.1f, Mathf.Sin(Mathf.Min(down, Mathf.PI / 2)));
            bool now = Distant.Works && !(album != null && album.Opens) && GroundNet.Far(Screen.height / (2 * Mathf.Tan(half) * Mathf.Max(1, near)) / LandSurface.S, sparse); if (now == sparse && !(now && oldA1 >= oldA0)) return; bool all = now != sparse; sparse = now; if (now && net == null) net = new GroundNet(Surface);
            if (now && oldA1 >= oldA0) net.Look(oldA0, oldA1, oldB0, oldB1); int S = LandSurface.S; const int BY = GroundNet.BIG;
            foreach (var ch in chunks)
            {
                if (!all && (ch.I1 * S + BY < oldA0 || ch.I0 * S - BY > oldA1 || ch.J1 * S + BY < oldB0 || ch.J0 * S - BY > oldB1)) continue;
                var b = ch.Mesh.bounds; if (now) ch.Mesh.triangles = net.Piece(ch.I0 * S, ch.J0 * S, (ch.I1 - ch.I0) * S + 1, (ch.J1 - ch.J0) * S + 1); else { ch.Cuts = CutsOf(ch); Whole(ch); } ch.Mesh.bounds = b;
            }
            if (now) { oldA0 = oldB0 = int.MaxValue / 2; oldA1 = oldB1 = -1; }
        }

        // Goes up each time the drawn ground changes, so trees and bushes can settle on it again.
        public Brine Brine { get; private set; }
        public int GroundVersion { get; private set; } int soakedAt = -1;

        // step U684: the depth of the sea for Water.shader; while the ground moves the picture is sent ten times a second
        SeaFloor seaFloor; Texture2D seaMap; Color32[] seaPx; bool seaOld; float seaAt;
        void DrawSeaFloor()
        {
            if (seaFloor == null)
            {
                seaFloor = new SeaFloor(Surface); seaPx = new Color32[seaFloor.W * seaFloor.H];
                seaMap = new Texture2D(seaFloor.W, seaFloor.H, TextureFormat.RGBA32, false, true) { name = "Глубина моря", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                waterMat.SetTexture("_SeaFloor", seaMap); float w = Land.W + 2 * SeaFloor.PAD, h = Land.H + 2 * SeaFloor.PAD; waterMat.SetVector("_SeaMap", new Vector4(1 / w, 1 / h, SeaFloor.PAD / w, SeaFloor.PAD / h));
            }
            DrawSeaRim(); for (int k = 0; k < seaPx.Length; k++) { seaPx[k] = new Color32(seaFloor.Depth[k], seaFloor.Wide[k], seaFloor.Steep[k], 255); }
            seaMap.SetPixels32(seaPx); seaMap.Apply(false, false); seaOld = false; seaAt = Time.time;
        }

        // step U773: the bottom of the sea beyond the map (Core/SeaRim)
        SeaRim seaRim; readonly List<Mesh> rimMeshes = new List<Mesh>();
        void DrawSeaRim()
        {
            bool first = seaRim == null; if (first) seaRim = new SeaRim(Surface);
            for (int i = 0; i < seaRim.Pieces.Count; i++)
            {
                var p = seaRim.Pieces[i]; if (!first && !seaRim.Fill(p)) continue; int n = p.Pos.Count / 3; var v = new Vector3[n]; var nrm = new Vector3[n];
                for (int k = 0; k < n; k++) { v[k] = new Vector3((float)p.Pos[k * 3], (float)p.Pos[k * 3 + 1], -(float)p.Pos[k * 3 + 2]); nrm[k] = new Vector3((float)p.Nor[k * 3], (float)p.Nor[k * 3 + 1], -(float)p.Nor[k * 3 + 2]); }
                if (first)
                {
                    var tri = new int[p.Tri.Count]; for (int k = 0; k + 2 < tri.Length; k += 3) { tri[k] = p.Tri[k]; tri[k + 1] = p.Tri[k + 2]; tri[k + 2] = p.Tri[k + 1]; }
                    var m = new Mesh { name = "Sea floor " + i }; m.MarkDynamic(); m.vertices = v; m.normals = nrm; m.colors = new Color[n]; m.uv = new Vector2[n]; m.triangles = tri; rimMeshes.Add(m);
                    var go = new GameObject(m.name); go.transform.SetParent(transform, false); go.AddComponent<MeshFilter>().sharedMesh = m; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = landMat; mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true;
                }
                else { rimMeshes[i].vertices = v; rimMeshes[i].normals = nrm; }
                rimMeshes[i].RecalculateBounds();
            }
        }

        // After Surface.Rebuild: refresh the chunks that overlap the changed vertices.
        public void RefreshChanged()
        {
            GroundVersion++; oldA0 = Mathf.Min(oldA0, Surface.ChangedA0); oldA1 = Mathf.Max(oldA1, Surface.ChangedA1); oldB0 = Mathf.Min(oldB0, Surface.ChangedB0); oldB1 = Mathf.Max(oldB1, Surface.ChangedB1); if (seaFloor != null) { seaFloor.Changed(); seaOld = true; }
            int S = LandSurface.S;
            foreach (var ch in chunks)
            {
                if (ch.I1 * S < Surface.ChangedA0 || ch.I0 * S > Surface.ChangedA1 || ch.J1 * S < Surface.ChangedB0 || ch.J0 * S > Surface.ChangedB1) continue;
                Fill(ch); int cuts = sparse ? ch.Cuts : CutsOf(ch); if (cuts != ch.Cuts) { ch.Cuts = cuts; Whole(ch); }      // seen from afar Thin() gives the triangles
                ch.Mesh.RecalculateBounds();
            }
        }

        void MakeWater()
        {
            var m = new Mesh { name = "Sea" };
            float y = (float)LandShape.WATER, pad = Land.ArtRevision >= 455 ? 170 : 60;      // from the farthest camera the sea of the page ended in the upper corners (step U796)
            m.vertices = new[] { new Vector3(-pad, y, pad), new Vector3(Land.W + pad, y, pad), new Vector3(-pad, y, -Land.H - pad), new Vector3(Land.W + pad, y, -Land.H - pad) };
            m.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            m.triangles = new[] { 0, 1, 2, 1, 3, 2 };
            m.RecalculateBounds();
            var go = new GameObject("Sea");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = waterMat; mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
        }

        double chapterCheck;
        // Step U672: the water over the reef's cove is clear, so its corals and fish are seen from above; it turns clear with the reef itself.
        float reefClear;
        void ClearReef()
        {
            float to = CoralReef != null && CoralReef.Bay != null && CoralReef.Cells.Count > 0 ? 1 : 0;
            if (waterMat == null || reefClear == to) return;
            reefClear = Mathf.MoveTowards(reefClear, to, Time.deltaTime / 3);
            foreach (var m in new[] { waterMat, landMat }) { m.SetVector("_Reef", new Vector4(42.5f, -124, 7.2f, 2.2f)); m.SetFloat("_ReefClear", reefClear); }
        }

        int solidAs = -1;
        long clockSeen;      // step U860: the clock as it was in the last frame
        void WatchClock()
        {
            if (artPreview || Sites == null || Sites.NowSeconds == null) return; long now = Sites.NowSeconds(), by = ClockBack.By(clockSeen, now); clockSeen = now;
            if (by > 0) { ClockBack.Shift(Sites, Voyage, by); FindFirstObjectByType<EarthTool>()?.Toast(ClockBack.SAID, false, 6f); SaveSoon(); }
        }

        // step U1197: the bank that comes into a room that is looked into is dug away, and comes back
        public void Dig(Pads.Cellar room, bool open) { if (Surface == null || Land.Pads == null || room == null) return; if (open ? Land.Pads.Dig(room) : Land.Pads.Fill(room)) foreach (int c in Land.Pads.Changed) Surface.Activate(c); }

        void Update()
        {
            WatchClock();
            if (Folk?.Ways != null)                          // step U686: the garden's rocks and trees moved
            {
                if (garden == null) garden = GetComponent<HeadlandGarden>();
                if (garden != null && garden.Placed != solidAs) { solidAs = garden.Placed; garden.Fill(Folk.Ways.Solid, Land); if (Land.ArtRevision >= 455) Land.Garden = Folk.Ways.Solid; }
            }
            Thin(); DrawLanes(); DrawInland(); ClearReef(); Walks?.Update(Mathf.Min(Time.deltaTime, .1f)); Meets?.Update(Mathf.Min(Time.deltaTime, .1f));
            if (Surface != null && Land.Pads != null && Land.Pads.Look()) foreach (int c in Land.Pads.Changed) Surface.Activate(c);      // step U918
            if (Surface != null && Surface.Step(Mathf.Min(Time.deltaTime, .05f))) RefreshChanged();
            if (seaOld && (Time.time > seaAt + .1f || !Surface.Moving)) DrawSeaFloor();
            if (Surface != null && Folk != null && soakedAt != GroundVersion && !Surface.Moving) { Folk.Drown(soakedAt < 0); soakedAt = GroundVersion; }   // step U901: no trees in the sea
            Folk?.Journal?.Tick(Time.unscaledDeltaTime);
            Chronicle?.Update(Time.unscaledDeltaTime);   // step U643
            Lives?.Update(Time.deltaTime);               // step U1212
            if (Birthdays != null && Folk != null && Time.unscaledTime >= bornAt) { bornAt = Time.unscaledTime + 2; Birthdays.Give(Everybody(), !Loaded); }      // step U1213
            Wishes?.Update(Mathf.Min(Time.deltaTime, .1f));   // step U644
            Discovery?.Update(Mathf.Min(Time.deltaTime, .1f));   // step U838
            if (!artPreview) Openings?.Update(Mathf.Min(Time.deltaTime, .1f));
            if (!artPreview && Notebook != null && Notebook.Count != statuesAt && Folk.Journal.Heard && Notebook.Open) { statuesAt = Notebook.Count; if (Statues.Give(Decor, Land, Notebook.Count, Notebook.List.Length) is List<int> came) { StatuesNew = came; StatuesSaid = Statues.Said(came); Folk.Journal.Note(StatuesSaid, Openings.SHOWN, Openings.DELAY, true); SaveSoon(); } }      // step U865
            if(!artPreview && Sites!=null)
            {
                Sites.Campaign.TickCrews(Time.deltaTime); Sites.Campaign.Places?.Update(); Sites.Campaign.Letters?.Update();
                chapterCheck+=Time.deltaTime;
                if(chapterCheck>=.5){chapterCheck=0;Sites.Campaign.Advance();}
            }
            // the prototype checked every 5 s and saved when something had changed
            if ((saveT += Time.unscaledDeltaTime) > 5) { saveT = 0; SaveSoon(); }
        }

        // ra and so: the rare decorations in the store and the ship's offer while it sails in or waits (step U91)
        public List<int> StatuesNew { get; private set; } public string StatuesSaid { get; private set; }      // those given last, and what is said of them
        int statuesAt = -1;      // the entries of the notebook the last time statues were given out
        void SaveShip(SaveData data)
        {
            var ks = new List<string>(); var ns = new List<int>();
            foreach (var k in TradeShip.RARE) if (Decor.Rare(k) > 0) { ks.Add(k); ns.Add(Decor.Rare(k)); }
            foreach (var s in Statues.LIST) if (Decor.Rare(s.Key) > 0) { ks.Add(s.Key); ns.Add(1); }      // step U865
            foreach (var s in Souvenirs.LIST) if (Decor.Rare(s.Key) > 0) { ks.Add(s.Key); ns.Add(1); }      // step U896
            foreach (var s in Trophies.LIST) if (Decor.Rare(s.Key) > 0) { ks.Add(s.Key); ns.Add(1); }      // step U1280
            data.raK = ks.ToArray(); data.raN = ns.ToArray();
            var o = Ship != null && (Ship.St == "in" || Ship.St == "dock") ? Ship.Off : null;
            data.soK = o != null ? o.K : null; data.soR = o != null ? o.R : null; data.soN = o != null ? o.N : null;
        }

        // load(): rareN (at most 30 of each), the offer if it is a sound one; the ship waits away, 5 s with an offer, else 90 s
        void LoadShip(SaveData save)
        {
            Decor.RareN.Clear();
            if (save.raK != null && save.raN != null)
                for (int q = 0; q < save.raK.Length && q < save.raN.Length; q++)
                    if (save.raN[q] > 0 && (Statues.Of(save.raK[q]) >= 0 || Souvenirs.Of(save.raK[q]) >= 0 || Trophies.Of(save.raK[q]) >= 0)) Decor.RareN[save.raK[q]] = 1; else if (System.Array.IndexOf(TradeShip.RARE, save.raK[q]) >= 0 && save.raN[q] > 0) Decor.RareN[save.raK[q]] = Mathf.Min(save.raN[q], 30);
            var o = new TradeShip.Offer { K = save.soK, R = save.soR, N = save.soN };
            Ship.Off = TradeShip.OfferOk(o) ? o : null;
            Ship.St = "away"; Ship.Path = null; Ship.T = Ship.Off != null ? 5 : 90;
        }

        // save(): the snapshot is written only when it differs from the last one written
        bool artPreview;
        public bool IsArtPreview => artPreview;
        public void EnterArtPreview()
        {
            saveOff = true; artPreview = true;
            for(int k=0;k<Lands.Open.Length;k++) Lands.Open[k]=true;
            Lands.Found=Lands.FoundC=Lands.FoundD=true;
        }

        // what the player has done is written at once; the save every five seconds is put together here and written beside the game, so that
        // the picture does not stop for the phone's storage (step U675)
        public void SaveNow() { Saved(); var data = Snapshot(); if (data != null) Keep(data); }
        internal void SaveSoon()
        {
            if (saving != null && !saving.IsCompleted) return;
            var data = Snapshot(); if (data != null) saving = System.Threading.Tasks.Task.Run(() => Keep(data));
        }
        System.Threading.Tasks.Task saving;
        void Saved() { try { saving?.Wait(); } catch (System.Exception e) { Debug.LogWarning("TerraMir: " + e.Message); } saving = null; }   // the one being written has to end first
        void Keep(SaveData data)
        {
            string json = JsonUtility.ToJson(data);
            if (json == lastSave) return;
            if (SaveStore.Write(json)) lastSave = json;
        }

        SaveData Snapshot()
        {
            if (saveOff || Folk == null) return null;
            var data = SaveGame.Capture(Land, Lands, Works, Sites, Folk);
            data.charter=Voyage!=null && Voyage.SaveK>0 && Voyage.Charter;
            data.vy = Voyage != null ? Voyage.SaveK : 0;   // vy (step U87)
            data.seen = Sites.NowSeconds();                 // step U710
            data.vyDue = data.vy > 0 ? Voyage.Due : 0;     // step U700
            SaveShip(data);                                 // ra, so (step U91)
            data.starN = FallingStars != null ? FallingStars.Wishes : 0;   // step U626
            Notebook?.Save(data);                                          // step U642
            data.wd = Wardrobe.Save(); PetNames.Keep(c => Land.Inb(c % Land.W, c / Land.W) && Land.Obj[c] == Pens.T_GOAT); data.pn = PetNames.Save();                                     // step U854
            Chronicle?.Save(data);                                         // step U643
            Wishes?.Save(data);                                            // step U644
            data.lv = Lives?.Save();                                       // step U1212
            data.bd = Birthdays?.Save();                                   // step U1213
            data.gb = Beds?.Save();                                        // step U1238
            return data;
        }

        void OnApplicationPause(bool paused) { if (paused) SaveNow(); }   // the page was hidden
        void OnApplicationQuit() => SaveNow();

        // «Начать мир заново»: the save is removed and the scene starts again (Bootstrap builds a new game)
        public void NewWorld()
        {
            if (artPreview) { Debug.Log("U455: остановите осмотр перед созданием новой игры."); return; }
            SaveNow(); SaveStore.KeepBefore(); saveOff = true; SaveStore.Delete(); PlayerPrefs.SetString(EarthTool.RICKS, ""); if (Art != null) { foreach (var p in Art.All) p.Cell = -1; PlayerPrefs.SetString(EarthTool.ART, Art.Saved); }
            Again("Мир создан заново. Прежний можно вернуть: «Меню», «Перенести мир»");
        }

        void Again(string say)
        {
            PendingToast = say; var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0) UnityEngine.SceneManagement.SceneManager.LoadScene(scene.buildIndex);
            else UnityEngine.SceneManagement.SceneManager.LoadScene(scene.name);
        }

        // step U840: another game takes the place of this one, which is kept beside it (Runtime/MovePanel)
        int starts;
        public SaveData Fits(string json)      // the game in this text when it is one of this world, or null
        {
            if (string.IsNullOrEmpty(json)) return null;
            try { var s = JsonUtility.FromJson<SaveData>(json); return SaveGame.Refusal(s, Land, Sites, starts).Length == 0 ? s : null; }
            catch (System.Exception) { return null; }
        }
        public bool Take(string json, string say)
        {
            if (artPreview || Fits(json) == null) return false; SaveNow(); Saved(); SaveStore.KeepBefore(); if (!SaveStore.Write(json)) return false;
            saveOff = true; Again(say); return true;
        }

        // Where a screen ray meets the ground, in prototype coordinates (grid x, z before the warp).
        public bool Pick(Ray ray, out double gx, out double gz)
        {
            gx = gz = 0;
            float t = 0, step = .25f, far = 400;
            bool prevAbove = true;
            for (; t < far; t += step)
            {
                Vector3 p = ray.origin + ray.direction * t;
                TerraMath.Unwarp(p.x, -p.z, out double ux, out double uz);
                if (ux < 0 || uz < 0 || ux > Land.W || uz > Land.H) continue;
                bool above = p.y > Land.SampleY(ux, uz);
                if (!above && prevAbove && t > 0)
                {
                    float lo = t - step, hi = t;   // refine between the last point above and this one
                    for (int k = 0; k < 12; k++)
                    {
                        float mid = (lo + hi) * .5f; Vector3 q = ray.origin + ray.direction * mid;
                        TerraMath.Unwarp(q.x, -q.z, out double qx, out double qz);
                        if (q.y > Land.SampleY(qx, qz)) lo = mid; else hi = mid;
                    }
                    Vector3 r = ray.origin + ray.direction * hi;
                    TerraMath.Unwarp(r.x, -r.z, out gx, out gz);
                    return true;
                }
                prevAbove = above;
            }
            return false;
        }
    }
}
