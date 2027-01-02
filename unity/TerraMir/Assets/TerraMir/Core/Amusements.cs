// Step U1236: what the player can do with own hands while something is built or sails by the clock: a trip under sail, a cast of the rod, a pot at the wheel, a look through the explorers' telescope (steps U1230 to U1235).
// Each is behind a building's card, and who never opens that card never finds it. The lines «Пока ждёте» (Core/Meanwhile) and, after the great festival, the next-step card (Core/Onward) offer them by turns: first what
// was never tried, then what was not done today. What has been done is kept by the day.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Amusements
    {
        public enum Do { Sail, Fish, Clay, Tube, Log, Bed, Kite, Fly, Bake, Harp, Tale, Rings, Dinner, Scarf, Stall, Boat, Regatta, Freesail, Ship, Walls, Berries, Jam, Mow, Stones, Skyfire, Honey, Cat, Dog, Beacon, Seek, Paint, Sand, Garland, Skim }
        public static readonly int ALL = Enum.GetValues(typeof(Do)).Length;
        static readonly string[] KINDS = { "boats", "fisher", "", "explorer", "", "", "", "explorer", "bakery", "", Fableyard.KIND, Ringyard.KIND, Grovetable.KIND, Vatyard.KIND, Marketstall.KIND, "pier", "pier", "pier", Shipwrights.KIND, "", "", "", "", "quarry", "", "", "", "", Rooms.BEACON, "", "", "", "", "" }, PICTURES = { "sail", "fish", "clay", "tube", "log", "bed", "kite", "fly", "bake", "harp", "tale", "rings", "grove", "vat", "market", "boat", "regatta", "freesail", "ship", "wall", "berries", "jam", "hay", "geode", "fire", "honey", "cat", "dog", "beacon", "seek", "paint", "sand", "garland", "skim" };

        readonly Construction town; readonly int[] last = new int[ALL];      // the day it was done for the last time, one more than its number; 0: never
        public Func<int> Day = () => 0;
        public Func<int> Wheel = () => -1;                 // the cell of a potter's wheel one can sit down at, −1: none
        public Func<string, bool> Seen = kind => true;      // whether the player has been there: before, the line «Загляните» (Core/Peeks) names the place
        public Func<int> News = () => 0;                   // step U1237: entries of the ship's log nobody has read yet
        public Func<int> Beds = () => -1;                  // step U1238: a flower bed calls: 2 one of the player's own is in bloom, 1 one is dry, 0 there is a bed that could be planted, −1 nothing to do there
        public Func<bool> Kites = () => false;             // step U1239: there is a child and dry weather for the kite
        public Func<bool> Lawn = () => false;              // step U1244: dry weather for music on the lawn
        public Func<int> Heard = () => 0;                  // step U1249: fables heard to the end
        public Func<int> Hits = () => 0;                   // step U1250: the player's best score in the yard for rings
        public Func<string> Boat = () => null;             // step U1256: the name of the player's boat where it lies at anchor; "": it has none yet; null: no boat there
        public Func<int> Chart = () => 0;                  // step U1258: how many places are on the player's sea chart
        public Func<bool> Site = () => false;              // step U1263: something is being built where the player can help
        public Func<bool> Shore = () => false;             // step U1271: there is a shore from which one sees far over the water
        public Func<bool> Kennel1 = () => false;           // step U1276: a dog lives in the village
        // step U1280: whom a neighbour asks to today (Core/Daycard) is offered first, and the line says who asks: null: nobody, or the card has come
        public Func<(Do What, string Line)?> Called = () => null;
        public Func<bool> Skims1 = () => false;            // step U1290: there is a shore from which a stone can hop
        public Func<bool> Meadow1 = () => false;           // step U1289: there is a lawn for weaving a wreath
        public Func<bool> Beach1 = () => false;            // step U1285: there is a beach for a castle of sand
        public Func<bool> Easel1 = () => false;            // step U1283: an easel stands in the village
        public Func<bool> Young = () => false;             // step U1278: there are children to play with
        public Func<bool> Puss = () => false;              // step U1275: a cat lives in the village
        public Func<int> Comb = () => -1;                 // step U1273: see Freetime
        public Func<bool> Geodes = () => false;            // step U1269: there is room beside a quarry
        public Func<bool> Hays = () => false;              // step U1268: there is a lawn to mow
        public Func<bool> Picked = () => false;            // step U1265: berries for a jam have been picked
        public Func<bool> Bush = () => false;              // step U1264: somewhere a bush with berries can be got at
        public Func<int> Ships = () => 0;                  // step U1260: how many ships have left the slip
        public Func<int> Won = () => 0;                    // step U1257: how many regattas the player has won
        public Func<int> Weighed = () => 0;                // step U1255: so many buyers were served at the market
        public Func<int> Dyed = () => 0;                   // step U1252: so many kinds of scarves were dyed at the weavers' fair
        public Func<int> Row = () => 0;                    // step U1251: the most wishes guessed in a row in the festive grove
        public Func<int> Met = () => 0;                    // kinds of fish that were caught
        public Amusements(Construction town, string saved = "") { this.town = town; var q = (saved ?? "").Split(','); for (int k = 0; k < ALL && k < q.Length; k++) last[k] = int.TryParse(q[k], out int d) ? Math.Max(0, d) : 0; }
        public string Saved => string.Join(",", last);

        public bool Tried(Do what) => last[(int)what] > 0;
        // false: it was done today already
        public bool Done(Do what) { int d = Day() + 1; if (last[(int)what] == d) return false; last[(int)what] = d; return true; }

        // where it is done; null: nowhere (the wheel is not a building: see Wheel)
        public Building Where(Do what) => KINDS[(int)what] == "" ? null : town.List.Find(b => b.T == KINDS[(int)what] && b.Done && !b.Ruin);
        public bool Can(Do what) => what == Do.Log ? News() > 0 : what == Do.Bed ? Beds() is int call && (call > 0 || call == 0 && !Tried(what)) : last[(int)what] != Day() + 1 && (what == Do.Clay ? Wheel() >= 0 : what == Do.Kite ? Kites() : what == Do.Harp ? Lawn() : what == Do.Walls ? Site() : what == Do.Berries ? Bush() : what == Do.Jam ? Picked() : what == Do.Mow ? Hays() : what == Do.Stones ? Geodes() : what == Do.Skyfire ? Shore() : what == Do.Honey ? Comb() > 0 : what == Do.Cat ? Puss() : what == Do.Dog ? Kennel1() : what == Do.Seek ? Young() : what == Do.Paint ? Easel1() : what == Do.Sand ? Beach1() : what == Do.Garland ? Meadow1() : what == Do.Skim ? Skims1() : what == Do.Boat ? Boat() == "" : what == Do.Regatta || what == Do.Freesail ? Boat() != null : Seen(KINDS[(int)what]) && Where(what) != null);

        // those that can be offered now: what was never tried comes first, then what was done longest ago
        public List<Do> Offers() { var L = new List<Do>(); for (int k = 0; k < ALL; k++) if (Can((Do)k)) L.Add((Do)k); L.Sort((a, b) => (a == Do.Walls && !Tried(a)) != (b == Do.Walls && !Tried(b)) ? (b == Do.Walls).CompareTo(a == Do.Walls) : (a == Do.Berries && !Tried(a)) != (b == Do.Berries && !Tried(b)) ? (b == Do.Berries).CompareTo(a == Do.Berries) : a == Do.Log || b == Do.Log ? (b == Do.Log).CompareTo(a == Do.Log) : last[(int)a] != last[(int)b] ? last[(int)a].CompareTo(last[(int)b]) : a.CompareTo(b)); if (Called() is (Do, string) asked && L.Remove(asked.What)) L.Insert(0, asked.What); return L; }

        public string Picture(Do what) => "own_toy_" + PICTURES[(int)what];      // step U1241: the small scenes of Core/Toybox
        public string Line(Do what)
        {
            if (Called() is (Do, string) asked && asked.What == what) return asked.Line;
            switch (what)
            {
                case Do.Sail: return "Прокатиться под парусом";
                case Do.Fish: return Met() is int met && met > 0 && met < Catch.Of ? "Порыбачить: поймано " + met + " из " + Catch.Of : "Порыбачить с берега";
                case Do.Clay: return Tried(what) ? "Слепить горшок в подарок" : "Слепить свой горшок";
                case Do.Bed: return Beds() switch { 2 => "Срезать букет в своём цветнике", 1 => "Полить свой цветник", _ => "Посадить свой цветник" };
                case Do.Kite: return "Запустить воздушного змея";
                case Do.Fly: return "Полететь на воздушном шаре";
                case Do.Bake: return Tried(what) ? "Испечь хлеб в пекарне" : "Испечь свой каравай";
                case Do.Harp: return Tried(what) ? "Сыграть соседям на гуслях" : "Сыграть на гуслях";
                case Do.Tale: return Heard() is int h && h > 0 && h < Fables.ALL.Length ? "Послушать сказку: " + h + " из " + Fables.ALL.Length : "Послушать сказку";
                case Do.Rings: return Hits() is int best && best > 0 ? "Побросать кольца: лучший счёт " + best : "Побросать кольца с соседями";
                case Do.Beacon: return "Провести корабли домой";
                case Do.Seek: return "Поиграть с детьми в прятки";
                case Do.Skim: return Tried(what) ? "Пустить ещё несколько блинчиков" : "Пускать камешки по воде залива";
                case Do.Garland: return Tried(what) ? "Сплести ещё один венок" : "Сплести соседу венок из цветов";
                case Do.Sand: return Tried(what) ? "Построить ещё один замок из песка" : "Построить с детьми замок из песка";
                case Do.Paint: return Tried(what) ? "Нарисовать ещё одну картину" : "Нарисовать картину красками";
                case Do.Dog: return "Поиграть с собакой";
                case Do.Cat: return "Погладить кошку";
                case Do.Honey: return "Собрать мёд из своего улья";
                case Do.Skyfire: return "Запустить салют над заливом";
                case Do.Stones: return "Узнать, что внутри камня";
                case Do.Mow: return "Выйти на сенокос";
                case Do.Jam: return "Сварить варенье";
                case Do.Berries: return "Пойти по ягоды";
                case Do.Walls: return "Помочь на стройке";
                case Do.Ship: return Ships() > 0 ? "Построить ещё один корабль" : "Достроить корабль на верфи";
                case Do.Freesail: return Chart() > 0 ? "Морская карта: мест " + Chart() : "Плыть под своим парусом";
                case Do.Regatta: return Won() > 0 ? "Регата: побед " + Won() : "Обогнать соседей под парусом";
                case Do.Boat: return "Выбрать парус и имя лодке";
                case Do.Stall: return Weighed() > 0 ? "Встать за прилавок на рынке" : "Взвесить покупку на рынке";
                case Do.Scarf: return Dyed() is int kinds && kinds > 0 ? "Покрасить платок: узоров " + kinds + " из " + Knotdye.KINDS : "Покрасить платок на ярмарке";
                case Do.Dinner: return Row() is int most && most > 1 ? "Накормить гостей: угадано подряд " + most : "Накормить гостей в роще";
                case Do.Log: return Tried(what) ? "Новая запись в судовом журнале" : "Побывать на корабле экспедиции";
                default: return "Посмотреть в подзорную трубу";
            }
        }
    }
}
