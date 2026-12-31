// The settlement's chronicle and its name (step U643), the prototype's chron, chronKeys, chronAdd, chronOnce, chronList, chronScan,
// chronStart, setTownName: what happens for the first time in the valley is written down with the time. The events themselves are the
// ones the scenes already tell of (Folk.ChronOnce); their texts are Resources/TerraMir/chronicle.json, made by
// tools/export-chronicle.py. Every two seconds the settlement's own steps are looked at: buildings, lands, residents, goals.
// A game that went on before it had a chronicle finds what it had already seen under «До начала летописи».
using System;
using System.Collections.Generic;
using System.Text;

namespace TerraMir.Core
{
    [Serializable] public sealed class ChronicleTexts { public string[] k, t; }   // the events' keys and their texts

    public sealed partial class Chronicle
    {
        public const int BEFORE = -1, NAME_MAX = 24;           // Entry.T of what came before the chronicle; a name's letters
        public const string BEGAN = "Летопись начата. В поселении ", FIRST = "Первые жители пришли в долину и поставили Дом управления";

        public sealed class Entry { public int T; public string Text, Key; }   // T: seconds in the valley; Key: null for a text of its own
        public readonly List<Entry> List = new List<Entry>();
        public string Town = "";                               // townName
        public int Version;                                    // goes up with every entry
        readonly Dictionary<string, string> text = new Dictionary<string, string>();
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk;
        double wait;                                           // chronT
        bool started;

        public Decor Decor; public TradeShip Ship;             // null: no rare decorations, no ship

        public Chronicle(ChronicleTexts all, LandShape land, Lands lands, Construction sites, Folk folk)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk;
            for (int k = 0; k < all.k.Length; k++) text[all.k[k]] = all.t[k];
            if (History) Campaign();
            folk.Chronicled += key => { if (started && text.TryGetValue(key, out var t)) Put(Now, t, key); };
        }

        int Now => folk.Journal != null ? (int)Math.Floor(Math.Max(0, folk.Journal.PlayT) + .5) : 0;
        void Put(int at, string t, string key) { List.Add(new Entry { T = at, Text = t, Key = key }); Version++; }
        public void Add(string t) => Put(Now, t, null);        // chronAdd

        // chronList(): the settlement's own steps that are made
        IEnumerable<KeyValuePair<string, string>> Steps()
        {
            var L = new List<KeyValuePair<string, string>>(); var j = folk.Journal;
            void Ok(string k, bool v, string t) { if (v) L.Add(new KeyValuePair<string, string>(k, t)); }
            foreach (var b in sites.List)
            {
                if (!b.Done || b.Ruin) continue;
                if (text.TryGetValue("b:" + b.T, out var t)) Ok("b:" + b.T, true, t);
                if (b.T != "house") continue;
                Ok("h2", b.Lvl >= 2, "Первый жилой дом улучшен до второго уровня"); Ok("h3", b.Lvl >= 3, "Первый жилой дом улучшен до третьего уровня");
            }
            Ok("i2", lands.Found, "Жители добрались до острова с садом"); Ok("i3", lands.FoundC, "Исследователи открыли землю на востоке"); Ok("i4", lands.FoundD, "С башни заметили дальний островок на юге");
            for (int n = 10; n <= 50; n += 10) Ok("p" + n, folk.People.Count >= n, "В поселении уже " + n + " жителей");
            if (j != null)
            {
                Ok("fin", j.GoalIdx() >= j.Goals.Length, Label() + " расцвело: выполнены все " + j.Goals.Length + " целей"); Ok("deeds", j.DeedsDone() >= j.Deeds.Length, "Сделаны все дела поселения");
                Ok("set1", j.SetsDone() >= 1, "Собрана первая коллекция находок"); Ok("set5", j.SetsDone() >= 5, "Собраны все пять коллекций находок");
                Ok("w1", j.WishN >= 1, "Выполнена первая просьба жителей"); Ok("w10", j.WishN >= 10, "Выполнено 10 просьб жителей"); Ok("w25", j.WishN >= 25, "Выполнено 25 просьб жителей");
                int h = Now / 3600; Ok("hour283_" + h, h >= 1 && !History, "В долине проведено " + Notebook.Stamp(j.PlayT));
            }
            Ok("br1", land.Bridges.Count >= 1, "Через воду перекинули первый мост"); Ok("pond", Dug() >= 3, "Жители выкопали первый пруд");
            Ok("ship", Ship != null && Ship.St == "dock", "К причалу впервые пришёл торговый корабль");
            if (Decor != null) foreach (var r in Decor.RareN) if (r.Value > 0) { Ok("rare1", true, "Купец с корабля привёз первую диковину"); break; }
            Ok("play1", folk.CellsOf(27).Count > 0 || folk.CellsOf(28).Count > 0, "Для детей устроили первую площадку"); Ok("carou1", folk.CellsOf(Kids.T_CAROUSEL).Count > 0, "Для детей поставили карусель");
            if (History) CampaignSteps(Ok);
            Ok("hive1", folk.CellsOf(30).Count > 0, "Поставили первый улей: над цветами летают пчёлы");
            return L;
        }
        int Dug() { int n = 0; for (int c = 0; c < land.N; c++) if (lands.BaseH[c] >= 2 && land.Heights[c] <= 1) n++; return n; }

        // chronScan(): the steps not told yet
        void Scan(int at) { foreach (var s in Steps()) if (folk.ChronKeys.Add(s.Key)) Put(at, s.Value, text.ContainsKey(s.Key) ? s.Key : null); }

        // chronStart(): once the game is loaded, or a new one is set up
        public void Start()
        {
            if (started) return;
            started = true;
            if (List.Count > 0) { if (History) Late(); return; }
            int n = folk.People.Count;
            if (Now < 5 && folk.ChronKeys.Count == 0)              // a new game: what stands there at its start is no event
            {
                foreach (var s in Steps()) folk.ChronKeys.Add(s.Key);
                if (History && !sites.List.Exists(b => b.T == "house" && b.Done)) Put(Now, FIRST, Townalbum.LANDING); else Add(sites.List.Exists(b => b.T == "house" && b.Done) ? BEGAN + n + " " + Plur(n, "житель", "жителя", "жителей") : FIRST);
                return;
            }
            foreach (var k in new List<string>(folk.ChronKeys)) if (text.TryGetValue(k, out var t)) Put(BEFORE, t, k);
            Scan(BEFORE);
            Add(BEGAN + n + " " + Plur(n, "житель", "жителя", "жителей"));
        }

        public void Update(double dt) { if (!started || (wait -= dt) > 0) return; wait = 2; Scan(Now); }

        public static string Plur(int n, string one, string few, string many) => n % 10 == 1 && n % 100 != 11 ? one : n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 12 || n % 100 > 14) ? few : many;

        public string Label() => Town != "" ? "«" + Town + "»" : "Поселение";                                        // townLabel()
        public string Title() => Town != "" ? "Летопись: «" + Town + "»" : "Летопись поселения";
        public string Count() => List.Count + " " + Plur(List.Count, "запись", "записи", "записей");
        // openChron()'s heading over the entries of an hour, and an entry's line
        public static string Heading(Entry e) => e.T < 0 ? "До начала летописи" : "Час игры " + (e.T / 3600 + 1);
        public static string Line(Entry e) => e.T < 0 ? e.Text : Notebook.Stamp(e.T) + ". " + e.Text;

        public static string Clean(string v)
        {
            var s = new StringBuilder(); bool gap = false;
            foreach (char c in v ?? "")
            {
                if (char.IsWhiteSpace(c)) { gap = true; continue; }
                if (char.IsControl(c) || c == '<' || c == '>') continue;
                if (gap && s.Length > 0) s.Append(' ');
                gap = false; s.Append(c);
            }
            string t = s.ToString();
            return t.Length > NAME_MAX ? t.Substring(0, char.IsHighSurrogate(t[NAME_MAX - 1]) ? NAME_MAX - 1 : NAME_MAX).TrimEnd() : t;
        }

        // setTownName(v): what is told of it, or null when it is the same
        public string SetTown(string v)
        {
            v = Clean(v);
            if (v == Town) return null;
            string old = Town; Town = v; Version++;
            if (v != "") Add(old != "" ? "Поселение переименовали: теперь оно «" + v + "»" : "Поселение получило имя «" + v + "»");
            return v != "" ? "Теперь поселение зовётся «" + v + "»" : "Имя поселения убрано";
        }

        // the save: the name, the times, and the keys or («=» before it) the texts
        public void Save(SaveData s)
        {
            s.nm = Town; s.chT = new int[List.Count]; s.chK = new string[List.Count];
            for (int k = 0; k < List.Count; k++) { s.chT[k] = List[k].T; s.chK[k] = List[k].Key ?? "=" + List[k].Text; }
        }

        public void Load(SaveData s)
        {
            List.Clear(); Town = Clean(s.nm);
            if (s.chK == null || s.chT == null) return;
            for (int k = 0; k < s.chK.Length && k < s.chT.Length; k++)
            {
                string e = s.chK[k];
                if (string.IsNullOrEmpty(e)) continue;
                if (e[0] == '=') List.Add(new Entry { T = s.chT[k], Text = e.Substring(1) });
                else if (text.TryGetValue(e, out var t)) List.Add(new Entry { T = s.chT[k], Text = t, Key = e });
            }
        }
    }
}
