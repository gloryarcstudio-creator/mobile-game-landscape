using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // Step U874: the voice of an animal that has been touched. The animals call by themselves too, each scene in its own way; here one short call for whoever the notebook knows, by the entry's key.
    // The number after a voice is how high it is: 1 is the dog, the cow, the crow; a calf lows at 1.5.
    public static class Calls
    {
        public delegate void Tone(double f, double dur, double vol, string type, double to, double delay);
        public delegate void Noise(double f, double to, double dur, double vol, double q);

        static readonly string[] TABLE =
        {
            "Bark 1 dog kps293 ezh295 mgd302", "Bark .9 lcn540", "Bark 1.5 fox", "Bark 1.9 foxcub200", "Bark 1.15 dogsled", "Moo .82 camel", "Bark 1.7 otc505", "Bark .6 gsl358 mns527", "Howl 1 wolf86",
            "Meow 1 cat ktn306 kvr299 kdr292 catfly167", "Meow .7 lynx151 krk497", "Meow .8 srv483", "Meow .6 cht485", "Meow 1.2 pvl330",
            "Roar 1 bear84 brf368 jgr402", "Roar 1.15 leo461", "Roar 1.5 lns437", "Roar 1.25 hwl405",
            "Moo 1 cow106", "Moo 1.5 calf219", "Moo .75 bison", "Moo .8 moose mooseswim237", "Moo 1.35 deer deer347 drk356 rut202",
            "Baa 1 sheep", "Baa 1.6 lamb184 kzt301", "Baa 1.25 goat", "Baa 1.1 mfl370", "Baa .8 ibex", "Neigh 1 horse hrl334 horsebath187 stable ride95", "Neigh 1.35 zbr425",
            "Grunt 1 pigs211 boar91 wtg432", "Grunt .6 bgm422 rhn430", "Grunt 1.5 badger140 dkb457", "Grunt 1.8 pgl459 arm394", "Grunt 1.1 ost511 rha390", "Grunt 1.3 puffin267", "Grunt .85 reindeer", "Trumpet 1 ele424",
            "Snort 1 kdu538 gzl487 imp439 okp469 atr395 ory481", "Snort 1.3 dkd515 klp475", "Snort .8 grf426", "Snort 1.2 roe262 fwn366",
            "Squeak 1 squirrel bgd307 bsg290 mng479 glg465 xrs530", "Squeak 1.2 chip253 sng534 glider222", "Squeak 1.6 bat fbt448 jerboa", "Squeak .8 hog mole kln369 otter118 hare harebox133 nsh400", "Squeak .6 beaver78 cpb389 dgn431", "Squeak .9 dmn467 srk428 sus298", "Squeak 1.1 pka374",
            "Chitter 1 kpc398", "Chitter 1.15 ent284", "Chitter .7 bbn447 cmp493 klb473", "Chitter .6 hyn513", "Chitter 1.3 magpie120",
            "Chirp 1 nightingale117 sandpiper214 sparrow183 nuthatch254 wvr433", "Chirp 1.1 swallow lark113 martin209 nest156 wagtail181 psk510 qla536", "Chirp 1.2 gold247 kingfisher130 pgz507 kkn303 duckling", "Chirp 1.4 nkt455 hmb393 swift189", "Chirp .9 blackbird149 olp280 murmur shk445 lvb489 oxp503 msb524 kms496 drm502", "Chirp .75 oriole172 srp519 drg501 jcn451 wtn500 crane rks528", "Chirp .5 gko498",
            "Cuckoo 1 cuckoo110", "Caw 1 kry300 vrk294 frg391 frb516", "Caw 1.1 rook115 jay142 klo441 tcn397", "Caw 1.35 jackdaw241 mcw404 trk471", "Caw 1.7 lrk514", "Caw .6 heron pel275 cormorant199 rfh504 cpl463 egr495 hmk532", "Caw .85 pheasant227",
            "Gull 1 gull brv476", "Gull 1.3 tern277 bcl346 nod506 krn363 ftn454", "Gull .75 sku359 gnt361 alb375", "Honk 1 geese108", "Honk .75 swan85 ibs396 png385", "Honk .9 flamingo", "Honk 1.2 lys326",
            "Quack 1 duck dtp310", "Quack 1.2 goldeneye264", "Quack .8 grebe205", "Cluck 1 hen brood153", "Cluck .75 turkey144 drf378", "Cluck 1.15 csr491 rbk526", "Cluck .9 ptarmigan", "Crow 1 rooster102",
            "Coo 1 dove", "Coo .7 npg518", "Coo .85 eid362 grouse132", "Hoot 1 owl", "Hoot 1.4 owlet269 hoopoe194 syc408", "Hoot .8 fil365 loon272", "Hoot .45 bittern176",
            "Scream 1 eagles hawk174 orl449 hpy409", "Scream 1.2 osp283 prg372", "Scream 1.4 kestrel148", "Scream .75 skt443", "Knock 1 woodpecker glh297", "Knock .8 stork",
            "Croak 1 frog lgk321", "Croak .7 nightjar257 woodcock162", "Hiss 1 snake169 gyp477 cnd392 plh464", "Hiss .8 crp329 tts382 ltr499 trt521 vrn509 igu383", "Hiss 1.3 chm417 agm453 htc470",
            "Buzz 1 bee swarm75 apb348", "Buzz .75 chafer158 scb435", "Buzz 1.4 dragonfly ccd384 trm517", "Chirr 1 grasshopper",
            "Whistle 1 dolph77 vrt468", "Whistle .9 bto406 marmot", "Whistle .7 grn512 kas367", "Whistle .6 tpr399 slv407", "Song 1 whale98", "Song .8 wsh387",
            "Click 1 crab182 ghc480 skr450 ots415", "Click .7 kkr436 lng529", "Click 1.4 rkb446",
            "Splash 1 fishjump pik285 frt355 lrb373 krl413 amf427 tng484 prf434 srg537 trb533 kzv525 spn452 lnf444 fgu421 kon458 gel438 mdk494 chs456 gby440", "Splash .7 mnt376 aet531 hvk442 hmr492 akl418 npl490 slf478 tun474 mol472 brc462 rmr508 mrn423", "Splash 1.3 jelly234 csp523 fzl488 osm379 sqd466 krt429 apl539",
        };
        static readonly Dictionary<string, (string voice, double high)> of = new Dictionary<string, (string, double)>();
        static Calls()
        {
            foreach (string line in TABLE) { var w = line.Split(' '); double high = double.Parse(w[1], System.Globalization.CultureInfo.InvariantCulture); for (int k = 2; k < w.Length; k++) of.Add(w[k], (w[0], high)); }
        }
        public static IEnumerable<string> Keys => of.Keys;
        public static bool Of(string key, out string voice, out double high) { voice = null; high = 1; if (key == null || !of.TryGetValue(key, out var v)) return false; voice = v.voice; high = v.high; return true; }
        public static bool Has(string key) => key != null && of.ContainsKey(key);

        public static bool Say(string key, Tone t, Noise n) { if (key == null || !of.TryGetValue(key, out var v)) return false; Voice(v.voice, v.high, t, n); return true; }

        public static void Voice(string voice, double p, Tone t, Noise n)
        {
            void Many(int times, double every, Action<int, double> one) { for (int k = 0; k < times; k++) one(k, k * every); }
            switch (voice)
            {
                case "Bark": Many(2, .21, (k, at) => { t(520 * p, .08, .030, "square", 320 * p, at); t(270 * p, .10, .024, "sawtooth", 170 * p, at); }); break;
                case "Howl": t(300 * p, .35, .035, "triangle", 520 * p, 0); t(520 * p, .95, .035, "triangle", 390 * p, .33); break;
                case "Meow": t(610 * p, .13, .040, "triangle", 900 * p, 0); t(900 * p, .32, .042, "triangle", 470 * p, .12); t(1800 * p, .30, .008, "sine", 950 * p, .12); break;
                case "Roar": t(98 * p, .75, .030, "sawtooth", 58 * p, 0); t(150 * p, .60, .018, "sawtooth", 84 * p, .06); n(420 * p, 210 * p, .7, .030, 1.2); break;
                case "Moo": t(150 * p, .28, .018, "sawtooth", 182 * p, 0); t(182 * p, .85, .020, "sawtooth", 120 * p, .24); t(91 * p, .95, .016, "triangle", 62 * p, .2); break;
                case "Baa": Many(7, .068, (k, at) => t((430 - 9 * k) * p, .062, .022 - .0015 * k, "sawtooth", (400 - 9 * k) * p, at)); break;
                case "Neigh": Many(8, .075, (k, at) => t((980 - 62 * k) * p, .07, .017, "sawtooth", (860 - 62 * k) * p, at)); break;
                case "Grunt": Many(3, .17, (k, at) => t((118 - 8 * k) * p, .12, .034, "sawtooth", 78 * p, at)); n(330 * p, 190 * p, .30, .022, 1.5); break;
                case "Trumpet": t(330 * p, .22, .022, "sawtooth", 640 * p, 0); t(640 * p, .55, .024, "sawtooth", 540 * p, .2); t(1280 * p, .50, .006, "square", 1080 * p, .22); break;
                case "Snort": n(900 * p, 380 * p, .16, .055, 1); t(140 * p, .10, .016, "sawtooth", 95 * p, .03); break;
                case "Squeak": Many(3, .10, (k, at) => t((2100 + 130 * k) * p, .055, .022, "sine", (2750 + 130 * k) * p, at)); break;
                case "Chitter": Many(6, .075, (k, at) => t((980 + (k % 2) * 260) * p, .05, .013, "square", (1350 + (k % 2) * 260) * p, at)); break;
                case "Chirp": t(2500 * p, .07, .026, "sine", 3300 * p, 0); t(3050 * p, .06, .024, "sine", 2500 * p, .11); t(2700 * p, .10, .026, "sine", 3600 * p, .21); break;
                case "Cuckoo": t(660 * p, .19, .050, "sine", 650 * p, 0); t(523 * p, .30, .050, "sine", 515 * p, .27); break;
                case "Caw": Many(2, .24, (k, at) => { t(640 * p, .17, .020, "sawtooth", 470 * p, at); t(320 * p, .17, .014, "square", 240 * p, at); }); break;
                case "Gull": Many(3, .21, (k, at) => t((1180 - 60 * k) * p, .19, .016, "sawtooth", (800 - 40 * k) * p, at)); break;
                case "Honk": Many(2, .23, (k, at) => { t(430 * p, .17, .024, "sawtooth", 370 * p, at); t(860 * p, .15, .008, "square", 740 * p, at); }); break;
                case "Quack": Many(3, .15, (k, at) => t((540 - 25 * k) * p, .10, .026, "sawtooth", 370 * p, at)); break;
                case "Cluck": Many(3, .13, (k, at) => t(700 * p, .05, .030, "triangle", 510 * p, at)); t(720 * p, .16, .034, "triangle", 960 * p, .41); break;
                case "Crow": t(620 * p, .14, .022, "sawtooth", 860 * p, 0); t(860 * p, .16, .024, "sawtooth", 1120 * p, .17); t(1120 * p, .52, .024, "sawtooth", 700 * p, .35); break;
                case "Coo": t(400 * p, .16, .042, "sine", 450 * p, 0); t(450 * p, .34, .046, "sine", 370 * p, .19); break;
                case "Hoot": t(370 * p, .24, .050, "sine", 350 * p, 0); t(360 * p, .14, .046, "sine", 355 * p, .36); t(370 * p, .38, .050, "sine", 330 * p, .54); break;
                case "Scream": t(2350 * p, .10, .012, "sawtooth", 2700 * p, 0); t(2700 * p, .42, .013, "sawtooth", 1650 * p, .09); break;
                case "Knock": Many(7, .055, (k, at) => t(1050 * p, .022, .034, "triangle", 620 * p, at)); break;
                case "Croak": Many(5, .055, (k, at) => t(205 * p, .04, .026, "square", 165 * p, at)); Many(5, .055, (k, at) => t(215 * p, .04, .026, "square", 170 * p, .40 + at)); break;
                case "Hiss": n(4200 * p, 2900 * p, .42, .038, 1.4); break;
                case "Buzz": t(205 * p, .22, .012, "sawtooth", 235 * p, 0); t(235 * p, .30, .012, "sawtooth", 195 * p, .20); break;
                case "Chirr": Many(9, .045, (k, at) => t(4200 * p, .03, .012, "sine", 4300 * p, at)); break;
                case "Whistle": t(1900 * p, .18, .024, "sine", 3500 * p, 0); t(3500 * p, .24, .024, "sine", 2000 * p, .17); break;
                case "Song": t(170 * p, .70, .050, "sine", 330 * p, 0); t(330 * p, .90, .050, "sine", 215 * p, .66); break;
                case "Click": Many(5, .07, (k, at) => t((1700 + (k % 2) * 500) * p, .016, .026, "square", 1300 * p, at)); break;
                case "Splash": n(1100 * p, 430 * p, .28, .060, 1); t(420 * p, .09, .034, "sine", 900 * p, .05); break;
                case "Tree": n(3000 * p, 1500 * p, .50, .045, .9); n(2300 * p, 1300 * p, .35, .030, .9); break;
                case "Stone": t(230 * p, .06, .060, "triangle", 150 * p, 0); break;
            }
        }

        // a resident or a child greets: three syllables of a voice of their own
        public static void Greet(int who, bool child, Tone t)
        {
            uint h = (uint)(who * 2654435761 + (child ? 77 : 0)); h ^= h >> 13; double p = (child ? 1.55 : (h & 1) == 0 ? .82 : 1.12) * (1 + ((int)((h >> 3) % 9) - 4) * .022); double[] way = (h >> 7) % 3 == 0 ? new[] { 1, 1.12, 1.33 } : (h >> 7) % 3 == 1 ? new[] { 1.12, 1, 1.26 } : new[] { 1, 1.26, 1.12 };
            for (int k = 0; k < 3; k++) { double f = 262 * p * way[k], at = k * .115; t(f, .10, .046, "triangle", f * 1.06, at); t(f * 2, .08, .010, "sine", f * 2.1, at); }
        }
    }
}
