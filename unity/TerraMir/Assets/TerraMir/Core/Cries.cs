// Which of a scene's tones are the voice of its animal (step U928). The scenes speak in the page's tones; here a tone of the right height and wave begins
// a call of Core/Throats, and the rest of the tones the page made that call of are left out. Hooves, wings and splashes sound as they did.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Cries
    {
        // the scene, then for each voice: from hertz, to hertz, wave (* any), voice, how high
        static readonly string[] TABLE =
        {
            "Bear 60 140 sawtooth Roar 1", "BrookBear 60 140 sawtooth Roar 1.1", "BisonHerd 60 120 sawtooth Moo .72", "Cows 60 200 * Moo 1", "Calf 100 320 * Moo 1.5", "DeerRut 120 340 sawtooth Roar 1.35",
            "RedDeer 250 320 sawtooth Bark .6", "Roe 240 400 * Bark .7", "Kudu 200 300 sawtooth Bark .55", "Impalas 280 360 sawtooth Snort 1",
            "Boar 850 1100 sawtooth Squeal 1, 120 170 square Grunt 1", "FarmPigs 70 140 sawtooth Grunt 1.1, 1000 1900 * Squeal 1.3", "Warthogs 130 260 square Grunt .95", "Hippo 60 100 * Grunt .55, 200 260 sawtooth Snort .6",
            "Lambs 650 720 triangle Baa 1.6", "GoatKids 600 720 sawtooth Baa 1.9", "Pens 400 440 sawtooth Baa 1.25", "SheepShearing 360 400 sawtooth Baa 1",
            "DogTeam 500 570 square Bark 1.15", "CamelTrain 90 155 sawtooth Moo .82", "Reindeer 100 140 sawtooth Grunt .85", "Ptarmigans 340 440 square Cluck .9", "HorseHerd 800 1000 sawtooth Neigh 1", "Stable 740 920 sawtooth Neigh 1", "HorseBath 740 1000 sawtooth Neigh 1, 140 190 sawtooth Snort .9", "HorseRider 140 160 sawtooth Snort .9", "Ploughing 140 160 sawtooth Snort .9, 500 700 sawtooth Caw 1",
            "Kids 700 1300 sawtooth Neigh 1.3", "StubbornDonkey 140 730 * Bray 1", "Zebras 470 530 square Neigh 1.35", "Elephants 230 330 sawtooth Trumpet 1",
            "CatUpTree 490 530 square Bark 1", "StickFetch 490 530 square Bark 1", "DogHedgehog 870 960 triangle Bark 1.6", "CatKittens 1000 1800 sine Meow 1.8, 40 50 sawtooth Purr 1",
            "Howlers 60 130 * Roar 1.25", "Leopard 170 190 sawtooth Roar 1.25", "Lioness 70 80 sawtooth Roar 1.1", "Hyenas 50 60 sawtooth Roar 1.1, 600 860 triangle Chitter .6",
            "Roosters 500 2000 * Crow 1", "RoosterFight 500 2000 sawtooth Crow 1, 1900 2000 square Crow 1, 290 420 square Cluck .9", "Brood 390 440 square Cluck .85", "HenFeeder 550 650 square Cluck 1", "Turkeys 230 370 sawtooth Gobble 1", "Peacock 1100 1200 sawtooth Meow 1.4",
            "FarmGeese 380 530 square Honk 1", "Swans 540 720 * Honk .85", "Jerboas 2300 2550 sine Squeak 1.6", "Ibexes 400 800 sawtooth Baa .8", "Marmots 2200 2400 sine Whistle .9", "Flamingos 510 570 sawtooth Honk .9", "CraneDance 550 630 triangle Honk 1.35", "Penguins 500 580 sawtooth Honk .8", "DuckDabble 440 480 sawtooth Quack 1", "DuckFeeder 390 440 square Quack 1", "Goldeneye 370 390 square Quack 1.2", "Grebes 330 570 sawtooth Quack .85",
            "FrogTraveller 520 570 sawtooth Quack 1, 130 160 sawtooth Croak .9", "Frogs 120 160 square Croak 1", "Woodcock 130 200 sawtooth Croak .7", "Puffins 140 160 sawtooth Grunt 1.3", "Eiders 280 440 sine Coo .7",
            "Crows 500 700 sawtooth Caw 1", "Rooks 500 700 sawtooth Caw 1.1", "Jackdaws 850 1060 square Caw 1.4", "JayCache 880 1320 * Caw 1.35", "Magpie 1600 1950 square Chitter 1.3", "MagpieTease 1600 1950 square Chitter 1.3", "Pheasant 800 1100 sawtooth Caw 1.3", "Toucans 320 370 square Caw .7", "Ibises 230 250 sawtooth Honk .75",
            "Hawk 2350 2500 triangle Scream 1, 540 780 square Cluck 1", "PeakEagles 1700 1950 triangle Scream .8", "FishEagle 1100 1550 triangle Scream .7", "Kestrel 2100 2350 sawtooth Kee 1", "Peregrines 2250 2550 square Kee .95",
            "Terns 2000 3200 sawtooth Gull 1.4", "Skua 600 680 square Gull .75, 1450 2050 sawtooth Gull .75", "SeabirdColony 300 3000 triangle Gull 1.1", "Gannets 230 320 sawtooth Caw .7",
            "Owl 360 400 sine Hoot 1", "EagleOwl 240 310 sine Hoot .78", "Owlets 320 340 sine Hoot 1.15", "Cuckoo 570 720 sine Cuckoo 1",
        };

        sealed class Cry { public double From, To, High; public string Wave, Voice; }
        static readonly Dictionary<string, Cry[]> of = Read();
        static Dictionary<string, Cry[]> Read()
        {
            double D(string s) => double.Parse(s, CultureInfo.InvariantCulture); var all = new Dictionary<string, Cry[]>(); foreach (string line in TABLE)
            {
                int cut = line.IndexOf(' '); var rows = line.Substring(cut + 1).Split(','); var made = new Cry[rows.Length];
                for (int k = 0; k < rows.Length; k++) { var w = rows[k].Trim().Split(' '); if (w.Length != 5) throw new ArgumentException(line); made[k] = new Cry { From = D(w[0]), To = D(w[1]), Wave = w[2], Voice = w[3], High = D(w[4]) }; }
                all.Add(line.Substring(0, cut), made);
            }
            return all;
        }
        public static IEnumerable<string> Scenes => of.Keys;
        public static bool Has(string scene) => of.ContainsKey(scene);
        public static IEnumerable<string> Voices(string scene) { foreach (var c in of[scene]) yield return c.Voice; }

        // the page's loudness (.005 a murmur, .03 a call before one's eyes) as that of a throat
        public static double Loud(double vol) => Math.Min(.85, .2 + 18 * Math.Max(0, vol));

        readonly Cry[] mine; readonly double[] until;
        public Cries(string scene) { of.TryGetValue(scene, out mine); until = new double[mine?.Length ?? 0]; }

        // whether this tone, called for at `now` and heard `after` seconds later, belongs to a voice; `say` is called when it begins a new call
        public bool Takes(double f, double vol, string wave, double after, double now, Action<string, double, double, double> say)
        {
            if (mine == null) return false;
            for (int k = 0; k < mine.Length; k++)
            {
                var c = mine[k]; if (f < c.From || f > c.To || c.Wave != "*" && c.Wave != (wave ?? "sine")) continue; double at = now + Math.Max(0, after); if (at < until[k]) return true;
                double lasts = Throats.Lasts(c.Voice); for (int q = 0; q < mine.Length; q++) if (mine[q].Voice == c.Voice) until[q] = at + lasts; say(c.Voice, c.High, Loud(vol), after); return true;
            }
            return false;
        }
    }
}
