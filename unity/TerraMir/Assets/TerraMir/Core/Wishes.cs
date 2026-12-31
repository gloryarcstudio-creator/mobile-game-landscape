// The residents' wishes (step U644), the prototype's makeWish, wishVal, setWish, wishDone, updateWish, skipWish: from the eighth goal
// on a resident asks for something small now and then: a bench or a swing by the house, a path to a building, a pond, a hill, flowers
// at the hall. There is no hurry and no penalty; when it is there the resident gives a present. The wishes of other seasons than
// summer (a feeder, a fir, the bath house) are left out, as this game keeps the summer; the order and the chances are the page's.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // ty: what is wished; dk: the decoration's key (or ""); i, j, bt: the building it is for; r: how near; need: how many more;
    // was: how many there were (base); who, t: the resident and the whole sentence; gr, gn: the present
    [Serializable] public sealed class Wish { public string ty = "", dk = "", bt = "", who = "", t = "", gr = ""; public int i, j, r, need, was, gn; }

    public sealed class Wishes
    {
        public const string NONE = "Сейчас просьб нет. Жители скоро о чём-нибудь попросят", LATER = "Хорошо, не сейчас. Жители попросят о чём-нибудь другом позже";

        // a decoration near a building that has none of the kinds within near and room for it: by default a finished house
        sealed class Want
        {
            public readonly string Ty, Dk, Text; public readonly int Near, Room; public readonly int[] Kinds;
            public string[] At = HOUSE; public bool Level2, Shore, Children, Evening, FewBells, Fishers;
            public Want(string ty, string dk, int near, int room, string text, params int[] kinds) { Ty = ty; Dk = dk; Near = near; Room = room; Text = text; Kinds = kinds; }
        }
        static readonly string[] HOUSE = { "house" }, FARM = { "farm" }, FARM_HOUSE = { "farm", "house" }, FARM_GARDEN = { "farm", "garden" };
        static readonly Want HIVE = new Want("hive", "beehive", 3, 2, "просит улей у {0}: пчёлы опылят цветы", 30) { At = FARM_GARDEN };
        static readonly Want[] WANTS =
        {
            new Want("mail", "mailbox", 3, 2, "ждёт письмо от родных: поставьте у дома почтовый ящик", 49),
            new Want("rocker", "rocker", 3, 2, "просит кресло-качалку у дома: посидеть и покачаться после работы", 50),
            new Want("barrow", "barrow", 3, 2, "просит тачку с цветами у дома", 55),
            new Want("apple", "apple", 3, 2, "мечтает о яблоне у дома: и цветы, и яблоки", 56),
            new Want("easel", "easel", 3, 2, "хочет мольберт у дома: написать нашу долину", 57),
            new Want("workbench", "workbench", 4, 2, "хочет мастерить: нужен верстак", 74),
            new Want("icecart", "icecart", 5, 2, "хочет угощать детей мороженым: нужна тележка с мороженым", 75) { Children = true },
            new Want("shadoof", "shadoof", 4, 2, "хочет носить воду из своего колодца: нужен колодец-журавль", 76, 13),
            new Want("ringtoss", "ringtoss", 5, 2, "хочет, чтобы дети бросали кольца: нужен кольцеброс", 92) { Children = true },
            new Want("ropeswing", "ropeswing", 4, 2, "хочет, чтобы дети прыгали в пруд с каната: нужна тарзанка на берегу", 89) { Shore = true, Children = true },
            new Want("stilts", "stilts", 5, 2, "хочет, чтобы дети ходили на ходулях: нужна стойка с ходулями", 90) { Children = true },
            new Want("grindstone", "grindstone", 5, 2, "хочет наточить топор: нужен точильный круг", 91),
            new Want("waterwheel", "waterwheel", 4, 2, "хочет смотреть, как крутится водяное колесо: поставьте его на берегу", 86) { Shore = true },
            new Want("giantsteps", "giantsteps", 5, 2, "хочет, чтобы дети летали по кругу: нужны «гигантские шаги»", 87) { Children = true },
            new Want("storybench", "storybench", 5, 2, "хочет читать детям сказки: нужна скамья сказочника", 88) { Children = true },
            new Want("swingboat", "swingboat", 5, 2, "хочет, чтобы дети качались вдвоём: нужны качели-лодочка", 83) { Children = true },
            new Want("basket", "basket", 5, 2, "хочет плести корзины: нужна скамья корзинщика", 84),
            new Want("stage", "stage", 6, 2, "хочет поплясать под балалайку: нужна сцена", 85),
            new Want("archery", "archery", 5, 2, "хочет научиться стрелять из лука: нужна мишень", 80),
            new Want("gazebo", "gazebo", 5, 2, "хочет сидеть с соседями под крышей, даже в дождь: нужна беседка", 81),
            new Want("rockhorse", "rockhorse", 4, 2, "хочет порадовать детей: нужна лошадка-качалка", 82) { Children = true },
            new Want("gorodki", "gorodki", 5, 2, "хочет поиграть с соседями в городки: нужны городки", 77),
            new Want("puppet", "puppet", 6, 2, "хочет показывать детям спектакли: нужен кукольный театр", 78) { Children = true },
            new Want("loom", "loom", 4, 2, "хочет ткать половики: нужен ткацкий станок", 79),
            new Want("rainbarrel", "rainbarrel", 4, 2, "хочет собирать дождевую воду для полива: нужна бочка для дождя", 71),
            new Want("samovar", "samovar", 4, 2, "хочет звать соседей на чай: нужен стол с самоваром", 72) { Level2 = true },
            new Want("fishrack", "fishrack", 5, 2, "хочет вялить рыбу: нужны вешала для рыбы", 73) { Fishers = true },
            new Want("anvil", "anvil", 4, 2, "хочет ковать подковы: нужна наковальня", 68),
            new Want("spinwheel", "spinwheel", 3, 2, "мечтает прясть пряжу долгими вечерами: нужна прялка", 69) { Level2 = true, Evening = true },
            new Want("bell", "bell", 5, 2, "просит повесить колокол, чтобы он звонил по вечерам", 70) { FewBells = true },
            new Want("hutch", "hutch", 3, 2, "просит крольчатник: дети мечтают о кроликах", 65) { Level2 = true },
            new Want("goat", "goat", 3, 2, "хочет держать у дома козу", 66),
            new Want("telescope", "telescope", 3, 2, "мечтает смотреть на звёзды: нужен телескоп", 67),
            new Want("checkers", "checkers", 3, 2, "зовёт соседа сыграть в шашки: нужен столик у дома", 62),
            new Want("jam", "jam", 3, 2, "хочет варить во дворе варенье: нужен медный таз", 63),
            new Want("chimes", "chimes", 3, 1, "просит повесить у дома музыку ветра", 64),
            new Want("potwheel", "potwheel", 3, 2, "хочет гончарный круг у дома: лепить кувшины", 59),
            new Want("kidhut", "kidhut", 3, 2, "просит построить детям шалаш", 61) { Level2 = true },
            new Want("hammock", "hammock", 3, 2, "мечтает о гамаке у дома: подремать в тени летним днём", 44),
            new Want("picnic", "picnic", 3, 2, "просит поставить у дома стол для пикника: пить чай с соседями", 45),
            new Want("stork", "storknest", 4, 2, "мечтает о гнезде аиста у {0}: аисты приносят счастье", 42) { At = FARM_HOUSE },
            new Want("dog", "doghouse", 3, 2, "просит собачью будку у дома: дети давно мечтают о щенке", 38) { Level2 = true },
            new Want("sunflower", "sunflowers", 3, 2, "просит посадить подсолнухи у {0}: будут семечки", 40) { At = FARM_HOUSE },
            new Want("pumpkin", "pumpkins", 3, 2, "просит грядку с тыквами у фермы: к ярмарке", 37) { At = FARM },
            new Want("hay", "haystack", 3, 2, "просит сложить стог сена у фермы: овцам про запас", 29) { At = FARM },
            new Want("scare", "scarecrow", 3, 2, "просит пугало у фермы: вороны клюют урожай", 23) { At = FARM },
        };
        static readonly string[] SMALL = { "bench", "lantern", "flower", "blossom", "well", "swing", "birdbath", "woodpile", "barrel", "laundry", "bunting", "dovecote" };
        static readonly string[] SMALL_ACC = { "скамью", "фонарь", "клумбу", "цветущее дерево", "колодец", "качели", "поилку для птиц", "поленницу", "бочку с цветами", "верёвку для белья", "гирлянду флажков", "голубятню" };
        static readonly string[] PLAY = { "sandbox", "slide", "carousel" }, PLAY_ACC = { "песочницу", "детскую горку", "карусель" };
        static readonly string[] GIFT = { "wood", "stone", "food", "planks" }; static readonly int[] GIFT_N = { 6, 5, 8, 3 };

        public Wish Now;                                       // wish
        public double Till = 25;                               // wishT
        public string Last = "";                               // wishLast
        public Func<double> Rand, Eve = () => 0;
        public Func<bool> Opens = () => false, Busy = () => false;   // the notebook's goal is reached; a sheet is open or the land is changing
        public Func<bool> AllDone = () => false;               // every goal is reached: they ask more often
        public Kids Kids; public Decor Decor;
        public event Action<string, float> Toast;
        public event Action Asked, Thanked;                    // SFX.hello, SFX.done
        public event Action<Wish> Granted;                     // step U1212: which one
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk;
        double clock;                                          // wishC

        public Wishes(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 644)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk; Rand = new Random(seed).NextDouble;
        }

        int Count(int i, int j, int r, Func<int, bool> fn)     // nearCnt: the cells within r of a building
        {
            int n = 0;
            for (int y = j - r; y <= j + 1 + r; y++) for (int x = i - r; x <= i + 1 + r; x++) if (land.Inb(x, y) && fn(land.Idx(x, y))) n++;
            return n;
        }
        int Room(Building b, int r) => Count(b.I, b.J, r, c => land.Heights[c] >= 2 && land.Bld[c] == 0 && land.Obj[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c));
        int Kinds(Building b, int r, params int[] kinds) => Count(b.I, b.J, r, c => Array.IndexOf(kinds, (int)land.Obj[c]) >= 0);
        bool ShoreBy(Building b) => Count(b.I, b.J, 3, c => Decor.LowShore(c) && land.Obj[c] == 0 && land.Bld[c] == 0 && !lands.Hidden(c)) >= 1;
        bool Soft(int c) => land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.BridgeEnd[c] == 0 && land.StairCell[c] == 0;
        bool Wet(int c) => land.Heights[c] <= 1 && land.BridgeAt[c] == 0 && land.Bld[c] == 0;   // waterAt
        bool WaterNear(int x, int y)
        {
            for (int b = y - 2; b <= y + 2; b++) for (int a = x - 2; a <= x + 2; a++) if (land.Inb(a, b) && Wet(land.Idx(a, b))) return true;
            return false;
        }

        // wishVal(w): how much of it there is
        public int Value(Wish w)
        {
            if (w.dk != "" && w.ty != "shore") { int t = Decor.Kinds[w.dk].t; return Count(w.i, w.j, w.r, c => land.Obj[c] == t); }
            if (w.ty == "path") return Count(w.i, w.j, 1, c => land.Path[c] == 1);
            if (w.ty == "pond") return Count(w.i, w.j, 4, c => land.Heights[c] <= 1 && lands.BaseH[c] >= 2);
            if (w.ty == "hill") return Count(w.i, w.j, 4, c => lands.BaseH[c] >= 2 && land.Heights[c] > lands.BaseH[c]);
            int n = 0;
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == 12 && !lands.Hidden(c) && WaterNear(c % land.W, c / land.W)) n++;   // benches by the water
            return n;
        }

        // makeWish(only); null when there is nobody to ask
        public Wish Make(string only = null)
        {
            var hall = sites.Hall; if (hall == null || folk.People.Count == 0) return null;
            var done = sites.List.FindAll(b => b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J))); var houses = done.FindAll(b => b.T == "house");
            if (houses.Count == 0) return null;
            T Pick<T>(IList<T> a) => a[(int)(Rand() * a.Count)];
            string who = Folk.Name((int)(Rand() * folk.People.Count)); var h = Pick(houses); var L = new List<Wish>(); bool children = Kids != null && Kids.List.Exists(k => k.B != null && k.Ok);
            void Ask(Building b, string ty, string dk, int r, int need, string text) => L.Add(new Wish { i = b.I, j = b.J, bt = b.T, ty = ty, dk = dk, r = r, need = need, t = who + " " + text });
            void Try(Want w)
            {
                if (w.Children && !children || w.Evening && !(Eve() > .3) || w.FewBells && folk.CellsOf(70).Count >= 2 || w.Fishers && !sites.List.Exists(b => b.T == "fisher" && b.Done)) return;
                var at = done.FindAll(b => Array.IndexOf(w.At, b.T) >= 0 && (!w.Level2 || b.Lvl >= 2) && Room(b, 3) >= w.Room && Kinds(b, w.Near, w.Kinds) == 0 && (!w.Shore || ShoreBy(b)));
                if (at.Count == 0) return;
                var g = Pick(at); Ask(g, w.Ty, w.Dk, 3, 1, w.Text.Replace("{0}", g.T == "farm" ? "фермы" : g.T == "garden" ? "старого сада" : "дома"));
            }

            if (Room(h, 3) >= 2) { int k = (int)(Rand() * SMALL.Length); Ask(h, "decor", SMALL[k], 3, 1, "просит " + SMALL_ACC[k] + " возле своего дома"); }
            var far = done.FindAll(b => b != hall && Count(b.I, b.J, 1, c => land.Path[c] == 1) == 0 && Room(b, 1) >= 1);
            if (far.Count > 0) { var b = Pick(far); Ask(b, "path", "", 0, 1, "просит дорожку к зданию «" + (Construction.Kinds.TryGetValue(b.T, out var d) ? d.Name : b.T) + "»"); }
            var low = houses.FindAll(b => Count(b.I, b.J, 4, c => land.Heights[c] == 2 && land.Path[c] == 0 && Soft(c)) >= 5);
            if (low.Count > 0) Ask(Pick(low), "pond", "", 0, 3, "мечтает о пруде у своего дома: опустите рядом 3 клетки земли до воды");
            if (Count(hall.I, hall.J, 4, c => land.Heights[c] >= 2 && land.Heights[c] < LandShape.MAXL && Soft(c)) >= 5) Ask(hall, "hill", "", 0, 3, "хочет холм с видом на ратушу: поднимите рядом с ней 3 клетки земли");
            var wet = done.FindAll(b => (b.T == "house" || b.T == "fisher" || b.T == "pier") && Kinds(b, 3, 32) == 0 && ShoreBy(b));
            if (wet.Count > 0) Ask(Pick(wet), "jetty", "jetty", 3, 1, "просит мостки у воды рядом: порыбачить на закате");
            var play = houses.FindAll(b => b.Lvl >= 2 && Room(b, 3) >= 2 && Kinds(b, 3, 27, 28, 35) == 0);
            if (play.Count > 0) { int k = (int)(Rand() * PLAY.Length); Ask(Pick(play), "play", PLAY[k], 3, 1, "просит " + PLAY_ACC[k] + " для детей возле дома"); }
            Try(HIVE);
            var kid = houses.FindAll(b => b.Lvl >= 2 && Room(b, 3) >= 2 && Kinds(b, 3, 47, 48) == 0);
            if (kid.Count > 0) { bool saw = Rand() < .5; Ask(Pick(kid), "kidplay", saw ? "seesaw" : "treehouse", 3, 1, "просит поставить детям у дома " + (saw ? "качели-балансир" : "домик на дереве")); }
            foreach (var w in WANTS) Try(w);
            var field = done.FindAll(b => b.T == "farm" && Room(b, 3) >= 5);
            if (field.Count > 0) Ask(Pick(field), "fence", "fence", 3, 4, "просит оградить поле у фермы: 4 секции ограды рядом с ней");
            if (done.Exists(b => b.T == "quarry") && Kinds(hall, 4, 15) == 0 && Room(hall, 4) >= 2) Ask(hall, "square", "fountain", 4, 1, "просит фонтан на площади у ратуши");
            if (Room(hall, 4) >= 4) Ask(hall, "flowers", "flower", 4, 3, "просит три клумбы у ратуши");
            L.Add(new Wish { ty = "shore", dk = "bench", need = 1, t = who + " хочет скамью у воды: посидеть и посмотреть на волны" });

            var pool = L.FindAll(o => only != null ? o.ty == only : o.ty != Last); if (pool.Count == 0) pool = L;
            var got = Pick(pool); int g2 = (int)(Rand() * GIFT.Length);
            got.who = who; got.gr = GIFT[g2]; got.gn = got.need >= 3 ? (int)Math.Floor(GIFT_N[g2] * 1.5 + .5) : GIFT_N[g2]; got.was = Value(got);
            return got;
        }

        public void Set(Wish w) { Now = w; if (w == null) return; Last = w.ty; Asked?.Invoke(); Toast?.Invoke(w.t + ". Просьба записана в журнале", 5.2f); }

        void Done()
        {
            var w = Now; Now = null; folk.Journal.WishN++; Till = AllDone() ? 45 : 120; sites.Stock.Add(w.gr, w.gn); Thanked?.Invoke(); Granted?.Invoke(w);
            Toast?.Invoke("Просьба выполнена. " + w.who + " благодарит и дарит: " + Journal.GiftText(w.gr, w.gn), 4.8f);
        }

        // a building has gone to another place: what is asked for beside it is asked for there (step U847)
        public void Moved(Building was, Building now) { if (Now != null && Now.bt != "" && Now.bt == was.T && Now.i == was.I && Now.j == was.J) { Now.i = now.I; Now.j = now.J; } }

        public void Skip() { if (Now == null) return; Now = null; Till = 60; Toast?.Invoke(LATER, 3.6f); }

        public void Update(double dt) { if ((clock += dt) < 1) return; clock = 0; Second(); }

        // updateWish(): once a second
        public void Second()
        {
            if (!Opens()) return;
            if (Now != null)
            {
                if (Now.bt != "" && !sites.List.Exists(b => b.T == Now.bt && b.I == Now.i && b.J == Now.j && b.Done)) { Now = null; Till = 20; }   // its building is gone
                else if (Value(Now) >= Now.was + Now.need) Done();
                return;
            }
            if ((Till -= 1) > 0 || Busy()) return;
            var w = Make(); if (w == null) { Till = 30; return; }
            Set(w);
        }

        public string Head() => "Просьбы жителей: выполнено " + folk.Journal.WishN;
        public string Line() => Now == null ? NONE : Now.t + " · подарок: " + Journal.GiftText(Now.gr, Now.gn);

        // wi, wn of the save; wishOk: a wish that cannot be is dropped
        public void Save(SaveData s) { s.wi = Now != null ? new[] { Now } : new Wish[0]; s.wn = folk.Journal.WishN; }
        public void Load(SaveData s)
        {
            folk.Journal.WishN = Math.Max(0, s.wn); Now = null;
            var w = s.wi != null && s.wi.Length > 0 ? s.wi[0] : null;
            if (w == null || string.IsNullOrEmpty(w.ty) || string.IsNullOrEmpty(w.t) || w.need <= 0 || w.gn <= 0 || Array.IndexOf(GIFT, w.gr) < 0) return;
            if (!string.IsNullOrEmpty(w.dk) && !Decor.Kinds.ContainsKey(w.dk) || w.ty != "shore" && !(land.Inb(w.i, w.j) && land.Inb(w.i + 1, w.j + 1))) return;
            w.dk = w.dk ?? ""; w.bt = w.bt ?? ""; Now = w; Last = w.ty;
        }
    }
}
