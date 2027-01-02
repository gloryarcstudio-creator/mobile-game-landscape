// What a resident, a child or a dog is doing, in words (step U645): folkStatus, kidAct and dogAct of the prototype, which answer a tap on one of
// them. The scenes ported since U550 have words of their own here, for the prototype said «гуляет и ждёт дел» of most of them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Doings
    {
        readonly LandShape land; readonly Construction sites; readonly Folk folk; readonly Kids kids;
        public Func<Kids.Kid, string> Guest;             // what a child does at a party it was asked to (step U1213; null: none)
        public Func<Folk.Person, object> SceneOf;       // the scene that has the resident (null: none)

        public Doings(LandShape land, Construction sites, Folk folk, Kids kids) { this.land = land; this.sites = sites; this.folk = folk; this.kids = kids; }

        // JOB_TXT, RES_TXT
        static readonly Dictionary<string, string> JOB = new Dictionary<string, string>
        {
            { "clear", "расчищает место" }, { "chop", "рубит дерево" }, { "pick", "собирает еду" }, { "fish", "ловит рыбу" }, { "mine", "добывает камень" }, { "saw", "пилит доски" },
            { "bake", "печёт хлеб" }, { "craft", "делает мебель" }, { "weave", "ткёт ткань" }, { "explore", "ищет новую землю" }, { "farm", "работает на грядках" }, { "dig", "помогает с землёй" }, { "build", "строит" },
        };
        static readonly string[] SOUGHT = { "ракушки", "перья", "камни" };       // Folk.FindsOf, from 2
        public static string Sought(string kind) => SOUGHT[Math.Max(0, Folk.FindsOf(kind) - 2)] + " для коллекции";
        static readonly Dictionary<string, string> RES = new Dictionary<string, string>
            { { "wood", "дерево" }, { "stone", "камень" }, { "food", "еду" }, { "planks", "доски" }, { "furn", "мебель" }, { "cloth", "ткань" } };

        // what a resident does at each decoration
        static readonly Dictionary<int, string> REST = new Dictionary<int, string>
        {
            { Folk.T_WELL, "отдыхает у колодца" }, { Folk.T_FOUNTAIN, "отдыхает у фонтана" }, { Folk.T_BENCH, "отдыхает на скамье" }, { Folk.T_SWING, "качается на качелях" }, { Folk.T_HAMMOCK, "дремлет в гамаке" },
            { Folk.T_PICNIC, "пьёт чай за столом" }, { Folk.T_ROCKER, "качается в кресле-качалке" }, { Folk.T_BANYA, "парится в бане" }, { Folk.T_CHOP, "колет дрова" }, { Folk.T_EASEL, "пишет картину у мольберта" },
            { Folk.T_GREENHOUSE, "поливает рассаду в теплице" }, { Folk.T_POTTER, "лепит кувшин на гончарном круге" }, { Folk.T_OVEN, "печёт хлеб в уличной печи" }, { Folk.T_CHECKERS, "играет в шашки" },
            { Folk.T_TELESCOPE, "смотрит в телескоп на звёзды" }, { Folk.T_ANVIL, "куёт подкову у наковальни" }, { Folk.T_SPIN, "прядёт пряжу" }, { Folk.T_BARREL, "поливает из лейки дождевой водой" },
            { Folk.T_SAMOVAR, "пьёт чай из самовара" }, { Folk.T_RACK, "развешивает рыбу сушиться" }, { Folk.T_BENCHWORK, "строгает доску на верстаке" }, { Folk.T_SWEEP, "набирает воду колодцем-журавлём" },
            { Folk.T_GORODKI, "играет в городки" }, { Folk.T_LOOM, "ткёт половик на станке" }, { Folk.T_GRIND, "точит топор на точильном круге" }, { Folk.T_WATERWHEEL, "смотрит, как крутится водяное колесо" },
            { Folk.T_BASKET, "плетёт корзину из ивовых прутьев" }, { Folk.T_ARCHERY, "стреляет из лука по мишени" }, { JamPot.T_JAM, "варит варенье" }, { CabbageTub.T_CABBAGE, "рубит капусту для кадки" }, { SkiRack.T_SKIS, "катается на лыжах" }, { AppleTrees.T_APPLE, "собирает яблоки с лестницы" }, { Folk.T_JETTY, "отдыхает на мостках" },
        };

        // each scene: what they go to do (null: they do it on the way as well), what they do there
        public static readonly Dictionary<string, string[]> SCENE = new Dictionary<string, string[]>
        {
            { "Housewarming", new[] { "праздновать новоселье", "празднует новоселье" } }, { "BirthdayFeast", new[] { "праздновать день рождения", "празднует день рождения" } }, { "Landfall", new[] { "встречать лодку", "встречает новосёлов" } }, { "Honeylife", new[] { "собирать мёд", "собирает мёд вместе с вами" } }, { "Skyfirelife", new[] { "смотреть салют", "смотрит салют над заливом" } }, { "Geodelife", new[] { "открывать камни", "открывает камни вместе с вами" } }, { "Mowlife", new[] { "косить сено", "косит сено вместе с вами" } }, { "Jamlife", new[] { "варить варенье", "варит варенье вместе с вами" } }, { "Berrylife", new[] { "собирать ягоды", "собирает ягоды вместе с вами" } }, { "Wallcrew", new[] { "сколачивать стену", "сколачивает стену для стройки" } }, { "Shipwrights", new[] { "строить корабль", "строит корабль" } }, { "Freesail", new[] { "плыть под парусом", "плывёт под парусом" } }, { "Regatta", new[] { "участвовать в регате", "плывёт в регате" } }, { "Skyride", new[] { "летать на воздушном шаре", "летит на воздушном шаре" } }, { "Cruise", new[] { "кататься под парусом", "катается под парусом" } }, { "Shorecast", new[] { "ловить рыбу с берега", "ловит рыбу с берега" } }, { "MushroomString", new[] { "нанизывать грибы", "нанизывает грибы на нитку, чтобы высушить" } }, { "TreeHammock", new[] { "вешать гамак", "отдыхает в гамаке между деревьями" } },
            { "Tealife", new[] { "посидеть в чайной", "сидит в чайной" } },
            { "Fablelife", new[] { "слушать сказку", "слушает сказку" } }, { "Ringlife", new[] { "бросать кольца", "бросает кольца" } }, { "Grovelife", new[] { "обедать в роще", "обедает в роще" } }, { "Vatlife", new[] { "красить платки", "красит платки" } }, { "Marketlife", new[] { "торговать на рынке", "торгует на рынке" } },
            { "Camplife", new[] { "зайти в лагерь исследователей", "в лагере исследователей" } },
            { "Smithcall", new[] { "украсить дом кованой обновкой", "несёт в дом обновку от кузнеца" } },
            { "Ploughing", new[] { "пахать землю", "пашет землю на лошади" } }, { "Reaping", new[] { "жать рожь", "убирает спелую рожь" } }, { "Brushwood", new[] { "собирать хворост", "собирает хворост на опушке" } }, { "Sower", new[] { "сеять зерно", "сеет зерно по бороздам" } }, { "Whitewash", new[] { "белить деревья", "белит стволы деревьев известью" } }, { "BoatTarring", new[] { "смолить лодку", "смолит лодку на берегу" } }, { "PotatoDigging", new[] { "копать картошку", "копает картошку у дома" } }, { "BedDigging", new[] { "вскопать грядку", "вскапывает грядку у дома" } }, { "SheepShearing", new[] { "стричь овцу", "стрижёт овцу" } }, { "WattleFence", new[] { "плести плетень", "плетёт плетень у дома" } }, { "TwoManSaw", new[] { "пилить дрова", "пилит дрова двуручной пилой" } }, { "ChimneySweep", new[] { "чистить трубу", "чистит печную трубу. Встретить трубочиста — к удаче" } }, { "WoodSplitter", new[] { "колоть дрова", "колет дрова колуном" } }, { "BedWatering", new[] { "поливать грядки", "поливает грядки из лейки" } }, { "TightRope", new[] { "натягивать канат", "ходит по натянутому канату" } },
            { "Scythe", new[] { "косить траву", "косит траву и правит косу" } }, { "FishSoup", new[] { "варить уху", "варит уху на берегу" } }, { "TreeReader", new[] { "читать под деревом", "читает под деревом" } },
            { "Watermelon", new[] { "есть арбуз", "ест спелый арбуз" } }, { "HedgehogMilk", new[] { "угощать ёжика", "угощает ёжика молоком" } }, { "RugBeating", new[] { "выбивать половик", "выбивает половик" } },
            { "ClothDyeing", new[] { "красить холсты", "красит холсты" } }, { "Strongman", new[] { "поднимать штангу", "поднимает тяжёлую штангу" } }, { "StubbornDonkey", new[] { "уговаривать ослика", "уговаривает упрямого ослика морковкой" } },
            { "NightFishing", new[] { "ловить рыбу при факеле", "ловит рыбу острогой при свете факела" } }, { "Conjurer", new[] { "смотреть фокусы", "смотрит на фокусы" } }, { "BrassBand", new[] { "играть в оркестре", "играет марш в духовом оркестре" } },
            { "Skimlife", new[] { "пускать блинчики", "пускает блинчики по воде" } }, { "Garlandlife", new[] { "примерить венок", "примеряет венок" } }, { "Sandlife", new[] { "строить замок из песка", "строит замок из песка" } }, { "Wooflife", new[] { "смотреть собачий цирк", "смотрит собачий цирк" } }, { "Vernissage", new[] { "смотреть вашу картину", "смотрит вашу картину" } }, { "BucketChain", new[] { "передавать вёдра", "передаёт вёдра по цепочке" } }, { "TugOfWar", new[] { "перетягивать канат", "перетягивает канат" } }, { "ShellSeeker", new[] { "искать ракушки", "ищет на берегу ракушки" } },
            { "ButterChurn", new[] { "сбивать масло", "сбивает масло в маслобойке" } }, { "SpoonCarver", new[] { "вырезать ложку", "вырезает деревянную ложку" } }, { "NetMender", new[] { "чинить сеть", "чинит рыболовную сеть" } },
            { "Cooper", new[] { "собирать бочку", "собирает новую бочку" } }, { "MorningExercise", new[] { "делать зарядку", "делает утреннюю зарядку" } }, { "Picnic", new[] { "на пикник", "сидит на пикнике" } },
            { "BikeRide", new[] { "кататься на велосипеде", "катается на велосипеде" } }, { "NightWatch", new[] { null, "сторожит: обходит дома с фонарём и колотушкой" } }, { "Juggler", new[] { "смотреть жонглёра", "смотрит, как летают мячики" } },
            { "Photographer", new[] { "фотографироваться", "фотографируется на память" } }, { "BenchTalk", new[] { "посидеть на лавочке", "сидит на лавочке и обсуждает новости" } }, { "OrganGrinder", new[] { "играть на шарманке", "играет на шарманке" } },
            { "StickFetch", new[] { "играть с собакой", "бросает собаке палку" } }, { "BathBrooms", new[] { "вязать банные веники", "вяжет банные веники" } }, { "SeineFishing", new[] { "тянуть невод", "тянет невод с рыбаками" } },
            { "BerryPicker", new[] { "собирать землянику", "собирает землянику" } }, { "DuckFeeder", new[] { "кормить уток", "кормит уток" } }, { "HenFeeder", new[] { "кормить кур", "кормит кур" } },
            { "WreathMakers", new[] { "плести венки", "плетёт венок из цветов" } }, { "Knitter", new[] { "вязать", "вяжет, а рядом играет кошка" } }, { "Badminton", new[] { "играть в бадминтон", "играет в бадминтон" } },
            { "PramWalk", new[] { null, "гуляет с детской коляской" } }, { "CrayfishCatcher", new[] { "ловить раков", "ловит раков с фонарём" } }, { "WildHoney", new[] { "за диким мёдом", "достаёт мёд из борти" } },
            { "HorseBath", new[] { "купать коня", "купает коня" } }, { "HorseRider", new[] { null, "скачет верхом по деревне" } }, { "LampLighter", new[] { null, "фонарщик, зажигает фонари" } },
            { "Kupala", new[] { "пускать венок по воде", "пускает по воде венок на Ивана Купалу" } }, { "Haymaking", new[] { "косить траву на лугу", "косит траву на лугу" } }, { "BeeSwarm", new[] { "ловить пчелиный рой", "ловит пчелиный рой в плетёную роевню" } },
            { "HiveKeeper", new[] { "к улью", "достаёт соты из улья" } }, { "KiteFest", new[] { "запускать воздушного змея", "запускает воздушного змея" } }, { "BalloonSeller", new[] { "продавать воздушные шары", "продаёт детям воздушные шары" } },
            { "MarketBuyers", new[] { "на базар", "выбирает покупки на базаре" } }, { "BullyGander", new[] { null, "спасается от гуся-забияки" } }, { "Threshing", new[] { "молотить снопы", "молотит снопы цепом" } },
            { "SummerBonfire", new[] { "к летнему костру", "греется у летнего костра" } }, { "Postman", new[] { null, "разносит письма" } }, { "JettySwim", new[] { "купаться", "купается у мостков" } },
            { "Wedding", new[] { "на свадьбу", "гуляет на свадьбе" } }, { "ShepherdHorn", new[] { "с рожком к овцам", "играет на рожке, сзывает овец" } }, { "ClothRinser", new[] { "полоскать бельё", "полощет бельё у воды" } },
            { "Herbalist", new[] { "собирать травы", "собирает травы и развешивает их сушиться под крышей" } }, { "WindowWasher", new[] { "мыть окно", "моет окно дома" } }, { "NestBox", new[] { "вешать скворечник", "прибивает к дереву скворечник" } },
        };
        // MarketBuyers' stalls (BZR_ACT)
        static readonly string[] STALL = { "выбирает пироги на базаре", "разглядывает деревянные игрушки на базаре", "пробует мёд на базаре" };

        string InScene(Folk.Person f, object scene)
        {
            string key = scene.GetType().Name, st = (scene as ResidentScene)?.St ?? "";
            bool walks = f.State == "walk";
            switch (scene)
            {
                case Laundry _: return st == "go" ? "несёт бельё развешивать" : st == "hang" ? "развешивает бельё на верёвке" : st == "back" ? "идёт снимать бельё" : st == "take" ? "снимает бельё с верёвки" : "несёт бельё домой";
                case FarmMilking _: return st == "go" ? "идёт доить корову" : st == "milk" ? "доит корову" : "несёт молоко на ферму";
                case HatChase _: return st == "go" || st == "stand" ? "гуляет в соломенной шляпе" : st == "chase" ? "бежит за шляпой" : "поднимает шляпу";
                case YokeCarrier _: return st == "carry" || st == "pour" ? "несёт воду на коромысле" : "идёт за водой с коромыслом";
                case Wedding w when w.Band.IndexOf(f) == 0: return "невеста, у неё сегодня свадьба";
                case Wedding w when w.Band.IndexOf(f) == 1: return "жених, у него сегодня свадьба";
                case Conjurer c when c.Band.IndexOf(f) == 0: return walks ? "идёт показывать фокусы" : "показывает фокусы";
                case Photographer p when p.Band.IndexOf(f) == 0: return walks ? "идёт фотографировать соседей" : "фотографирует соседей";
                case Landfall l: return l.Says(f);
                case Cruise l: return l.Says(f);
                case Skyride l: return l.Says(f);
                case Songlawn l: return l.Says(f);
                case Shorecast n: return n.Says(f);
                case Housewarming h: return h.Says(f);
                case Smithcall s: return s.Says(f);
                case Tealife t: return t.Says(f);
                case Camplife c: return c.Says(f);
                case Squarelife l: return l.Says(f);
                case BirthdayFeast b: return b.Says(f);
                case Juggler j when j.F == f: return walks ? "идёт жонглировать" : "жонглирует тремя мячиками";
                case MarketBuyers m when !walks && m.StallOf(f) >= 0: return STALL[Math.Min(m.StallOf(f), STALL.Length - 1)];
                case HiveKeeper h when !walks: { double u = h.Been(f); return u < 3 ? "окуривает улей дымарём" : u < 10 ? "достаёт соты из улья" : "любуется сотами с мёдом"; }
            }
            if (!SCENE.TryGetValue(key, out var w2)) return null;
            if (!walks || w2[0] == null) return w2[1];
            return st == "home" || st == "back" || st == "left" ? "возвращается домой" : "идёт " + w2[0];
        }

        string Resting(Folk.Person f)
        {
            int k = f.RestC >= 0 ? land.Obj[f.RestC] : 0;
            if (f.Swim) return f.SwP >= 2 && f.SwP <= 4 ? "плавает у мостков" : "купается у мостков";
            if (f.Fishing) return "рыбачит с мостков";
            if (k == Folk.T_ICECART) return f.Icv == 1 ? "продаёт мороженое" : "ест мороженое";
            if (k == Folk.T_PUPPETS) return f.Pup == 1 ? "показывает кукольный театр" : "смотрит кукольный театр";
            if (k == Folk.T_EASEL && f.Rest && !f.Paint) return "любуется вашей картиной";      // step U1287
            if (k == Folk.T_STORY) return kids != null && kids.List.Exists(h => h.St == "play" && h.Pk == Folk.T_STORY && h.Play == f.RestC) ? "читает детям сказку" : "читает книгу на скамье сказочника";
            if (k == Folk.T_STAGE) return f.Bal ? "играет на балалайке" : "пляшет под балалайку";
            if (k == Folk.T_GAZEBO) return folk.Wet(.3) ? "пережидает дождь в беседке" : "беседует с соседями в беседке";
            if (k == Folk.T_FIREPIT) return f.Acc ? "играет на гармошке у костра" : "греется у костра";
            return REST.TryGetValue(k, out string s) ? s : "отдыхает";
        }

        // folkStatus(f), what comes after «Сейчас»
        public string Now(Folk.Person f)
        {
            var scene = SceneOf?.Invoke(f); string a = scene != null ? InScene(f, scene) : null; if (a != null) return a;
            var hb = f.Role; bool walks = f.State == "walk";
            if (f.Rest) return Resting(f);
            string load = land.ArtRevision >= 455 ? Burdens.Words(f) : null;      // step U1025
            if (f.CarryR != null) return load ?? "несёт " + (RES.TryGetValue(f.CarryR, out string r) ? r : "груз") + " на склад";
            if (f.Seek && f.JobKind != null) return (f.State == "work" ? "ищет " : "идёт искать ") + Sought(hb?.T);   // step U884
            if (f.State == "work" && f.JobKind != null)
                return (JOB.TryGetValue(f.JobKind, out string j) ? j : "работает") + (f.JobKind == "build" && f.JobB != null ? ": " + Low(Construction.Kinds[f.JobB.T].Name) : "");
            if (walks && f.Next == "rest") return "идёт отдохнуть";
            if (walks && f.Next == "fest") return f.FN ? "идёт на праздник к Народному дому" : "идёт на праздник к ратуше";
            if (walks && (f.Next == HomeWalks.NEXT || f.Next == Meetings.NEXT) && f.Stroll != null) return f.Stroll;   // step U677
            if (walks && f.Next == "wdg") return "идёт на свадьбу";
            if (f.Wd) return "гуляет на свадьбе";
            if (walks && f.Next == "hw") return "идёт на новоселье";
            if (f.Hw && folk.HwT > 0) return "поздравляет соседей с новосельем";
            if (f.Cheer && folk.FestT > 0) return f.FN ? "празднует у Народного дома" : "празднует у ратуши";
            if (walks && f.Next == "deposit") return "идёт на склад";
            if (walks && f.Load && load != null) return load;
            if (walks && f.JobKind != null) return f.JobKind == "build" ? "идёт на стройку" : f.JobKind == "take" ? "идёт за сырьём" : f.JobKind == "bayCargo" ? "идёт к причалу за корзиной рыбаков" : "идёт на работу";
            if (f.Load) return load ?? "несёт сырьё в мастерскую";
            if (f.Chat && f.State == "idle") return "беседует с соседями";   // step U694
            return hb == null ? "гуляет и ждёт дел" : folk.FullOf(hb.T) ? "отдыхает, потому что склад полон" : "ждёт работы";
        }
        static string Low(string s) => s.ToLowerInvariant();
        public string Of(Folk.Person f) => (f.Role != null ? "Работа: " + Low(Construction.Kinds[f.Role.T].Name) : "Свободный житель: строит, расчищает и носит землю") + ". Сейчас " + Now(f) + ".";

        // ---------- the children (kidAct) ----------

        public static readonly string[] KID_NM = { "Тёма", "Маша", "Лёва", "Соня", "Ваня", "Даша", "Миша", "Варя" }, DOG_NM = { "Дружок", "Шарик", "Жучка", "Полкан", "Тузик", "Бим" };
        public static readonly Dictionary<int, string> PLAY = new Dictionary<int, string>
        {
            { 27, "лепит куличики в песочнице" }, { 28, "катается с горки" }, { 29, "прыгает вокруг стога сена" }, { 33, "играет в моряков в лодке" }, { Kids.T_CAROUSEL, "катается на карусели" },
            { Kids.T_SEESAW, "качается на балансире" }, { 48, "играет в домике на дереве" }, { 61, "играет в шалаше" }, { Pens.T_HUTCH, "смотрит на кроликов" }, { Pens.T_GOAT, "гладит козу" },
            { Rides.T_HORSE, "качается на лошадке-качалке" }, { Rides.T_SWINGBOAT, "качается на качелях-лодочке" }, { Strides.T_GIANT, "летает на «гигантских шагах»" }, { Folk.T_STORY, "слушает сказку" },
            { RopeSwings.T_SWING, "прыгает с тарзанки в пруд" }, { Strides.T_STILTS, "ходит на ходулях" }, { RingToss.T_RINGTOSS, "бросает кольца на колышки" },
            { Kids.PK_ORGAN, "танцует под шарманку" }, { Kids.PK_POTATO, "печёт картошку в костре" }, { Kids.PK_BALLOON, "берёт воздушный шарик" }, { Kids.PK_LUZ, "прыгает по лужам" }, { Kids.PK_PUDDLE, "прыгает по лужам" }, { Kids.PK_BUBBLE, "пускает мыльные пузыри" },
            { Kids.PK_HOP, "прыгает в классики" }, { Kids.PK_CREAM, "ест мороженое у тележки" }, { Kids.PK_NET, "ловит бабочек сачком" }, { Kids.PK_ROPE, "прыгает через скакалку" }, { Kids.PK_LEAP, "играет в чехарду" },
            { Kids.PK_HOOP, "катает обруч палочкой" }, { Kids.PK_TOP, "запускает юлу" }, { Kids.PK_PLANE, "пускает бумажный самолётик" }, { Kids.PK_BALL, "гоняет мяч" }, { Kids.PK_TAG, "играет в салки" },
            { Kids.PK_BLIND, "играет в жмурки" }, { Kids.PK_PUPPET, "смотрит кукольный театр" }, { Kids.PK_PAPER, "пускает бумажный кораблик" }, { Kids.PK_SACK, "бегает в мешке наперегонки" },
            { Kids.PK_MOR, "играет в «Море волнуется раз»" }, { Kids.PK_REZ, "играет в резиночку" }, { Kids.PK_KAR, "водит «Каравай»" }, { Kids.PK_RUC, "играет в «Ручеёк»" }, { Kids.PK_GUS, "играет в «Гуси-лебеди»" },
            { Kids.PK_TEL, "играет в «Испорченный телефон»" }, { Kids.PK_SHT, "играет в «Штандер»" }, { Kids.PK_CEP, "играет в «Цепи кованые»" }, { Kids.PK_UDO, "играет в «Удочку»" }, { Kids.PK_KOSH, "играет в «Кошки-мышки»" },
            { Kids.PK_LAP, "играет в лапту" }, { Kids.PK_GRL, "играет в горелки" }, { Kids.PK_ZAY, "играет с солнечным зайчиком" }, { Kids.PK_VYB, "играет в вышибалы" }, { Kids.PK_MEL, "рисует мелом" },
            { Kids.PK_LSH, "скачет на лошадке" }, { Kids.PK_WHB, "играет в «тачку»" }, { Kids.PK_BRZ, "брызгается водой на мелководье" }, { Kids.PK_TDP, "ловит головастиков" }, { Kids.PK_CASTLE, "строит замок из песка" },
            { Kids.PK_SKIP, "пускает блинчики по воде" }, { Kids.PK_KITE, "запускает воздушного змея" }, { Kids.PK_CHZ, "играет в чижика" },
        };

        public string Kid(Kids.Kid h)
        {
            if (h.St == "play" && h.Pk == Kids.PK_HIDE)      // hsSay
            {
                var G = kids.HsG; int i = G == null ? -1 : G.Team.IndexOf(h);
                return i < 0 ? "играет в прятки" : i == 0 ? (G.Ph == "count" ? "считает до десяти, водит в прятках" : "водит в прятках, ищет друзей") : i < G.St.Count && G.St[i] == "hid" ? "прячется" : "играет в прятки";
            }
            if (h.Pk == Kids.PK_SCHOOL && kids.School != null)
            {
                if (h.St == "walk" && h.Next == "play") return kids.School.Lesson ? "спешит на урок в школу" : "идёт в школу";
                if (h.St == "play") return h.SchIn ? "на уроке в школе" : !kids.School.Time ? "уроки кончились, идёт со школьного двора" : kids.School.Lesson ? "бежит в класс, звенит звонок" : "бегает по школьному двору на переменке";
            }
            if (h.St == "play" && h.Pk == Kids.PK_HUT) return kids.HUT.Exists(q => q.C == h.Play && q.G >= 1) ? "сидит в шалаше" : "строит шалаш";
            if (h.St == "play") return PLAY.TryGetValue(h.Pk, out string s) ? s : "играет";
            if (Kids.Asked(h) && Guest?.Invoke(h) is string party) return party;      // step U1213
            if (h.St == "fest")                              // festHall72: at the nearer of the two
            {
                Building n = sites.Of70("nhall"), a = sites.Hall; double Far(Building b) => TerraMath.JsHypot(b.I + 1 - h.X, b.J + 1 - h.Z);
                return n != null && (a == null || Far(n) < Far(a)) ? "празднует у Народного дома" : "празднует у ратуши";
            }
            if (h.St == "walk") return h.Next == "play" ? "бежит играть" : h.Next == "in" ? "бежит домой" : h.Next == "fest" ? "бежит на праздник" : "возвращается к дому";
            return "играет у дома";
        }
        public static string KidName(int k) => Wardrobe.NameOf(k, true) ?? KID_NM[k % KID_NM.Length];
        public static string NameOf(Kids.Kid h) => KidName(h.K);
        public string Of(Kids.Kid h) => KidName(h.K) + " " + Kid(h) + ". Дети растут в домах второго " + (land.ArtRevision >= 455 ? "" : "и третьего ") + "уровня";

        // ---------- the dogs (dogAct) ----------

        public string Of(Dog d) => NameOf(d) + " " + Now(d);
        public static string NameOf(Dog d) => "Пёс " + PetNames.Name(PetNames.DOG, d.K);      // step U866: the player may have given another
        public string Now(Dog d) => d.St == "sleep" ? "спит у своей будки" : d.St == "play" ? "играет с детьми" : TerraMath.JsHypot(d.Tx - d.X, d.Tz - d.Z) > .05 ? "бегает по округе" : "сидит у будки и виляет хвостом";
    }
}
