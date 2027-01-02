// Step U1212: what the game remembers of each resident and child, for the page «О жителе» (Runtime/LifePanel). Nobody is given a character here: it is what really happened to them on the island. One of them
// is looked at each moment, and written down are what they do in their free time and how often, whom they do it or talk with (after a few times these are their friends), and the days worth remembering: they came
// by the boat, got a home, took up work, their wish was granted, they brought a rare find.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // as it stands in the save
    [Serializable] public sealed class Life { public int k; public bool kid; public string[] did, ev; public int[] n, fr, fn, at; }

    public sealed class Lifestory
    {
        public const int FOUNDERS = 5, LIKES = 3, FRIENDS = 4, NOTES = 6, KEPT = 6, CLOSE = 2;      // the first five were there from the start; so many are shown; so many are kept of each; so often together and they are friends
        public const double EACH = .04, BESIDE = 1.7, PAUSE = 60;                                    // seconds from one of them to the next; how near is together; who comes back to the same thing sooner has not begun it anew
        public const string POTTED = "Подарок от вас: ";
        public const string ARRIVED = "Приезд на остров", HOUSED = "Новый дом: ", EMPLOYED = "Новая работа: ", GRANTED = "Исполнена просьба", FEASTED = "Праздник в день рождения", GREETED = FEASTED + ", вы поздравили", FOUND = "Находка: ", FOUNDER = "Среди первых жителей острова", PUPIL = "учится в школе";

        public struct Note { public int T; public string Text; }      // T: seconds in the valley
        sealed class One
        {
            public readonly Dictionary<string, int> Did = new Dictionary<string, int>(); public readonly Dictionary<int, int> With = new Dictionary<int, int>(); public readonly List<Note> Notes = new List<Note>();
            public Building Home, Work; public bool Known, Talks; public object At; public double Till = -1e9;      // At: the scene or the words of what they were last seen doing in their free time, Till: when
        }

        public Func<Folk.Person, Building> Home = f => null;
        readonly Dictionary<int, One> all = new Dictionary<int, One>(); readonly Construction town; readonly Folk folk; readonly Kids kids; readonly Doings doings; readonly Wishes wishes; double wait, clock; int at; bool begun;
        static int Key(int k, bool kid) => k * 2 + (kid ? 1 : 0);
        One Of(int key) { if (!all.TryGetValue(key, out var o)) all[key] = o = new One(); return o; }
        int Now => folk.Journal != null ? (int)Math.Max(0, folk.Journal.PlayT) : 0;

        public Lifestory(Construction town, Folk folk, Kids kids, Doings doings, Wishes wishes)
        {
            this.town = town; this.folk = folk; this.kids = kids; this.doings = doings; this.wishes = wishes; folk.Brought += (f, s, i) => { int k = folk.People.IndexOf(f); if (k >= 0) Put(Of(Key(k, false)), FOUND + Low(Journal.FINDS[s].Items[i])); };
            if (wishes != null) wishes.Granted += w => { for (int k = 0; k < folk.People.Count; k++) if (Folk.Name(k) == w.who) { string what = Asked(w); Put(Of(Key(k, false)), GRANTED + (what == "" ? "" : ": " + Low(what))); return; } };
        }
        string Asked(Wish w) => w.dk != "" && wishes.Decor != null && wishes.Decor.Kinds.TryGetValue(w.dk, out var d) ? d.name : w.bt != "" && Construction.Kinds.TryGetValue(w.bt, out var b) ? b.Name : "";

        // ---------- what is seen ----------

        public void Update(double dt)
        {
            if (!begun) { begun = true; for (int k = 0; k < folk.People.Count; k++) { var f = folk.People[k]; if (f.Away) continue; var o = Of(Key(k, false)); o.Known = true; o.Home = Home(f); o.Work = f.Role; } }      // who is there already did not come just now
            clock += dt; wait = Math.Min(wait + dt, 1); for (; wait >= EACH; wait -= EACH) Next();
        }
        void Next()
        {
            int n = folk.People.Count, m = kids != null ? kids.List.Count : 0; if (n + m == 0) return; at = (at + 1) % (n + m); if (at < n) Look(folk.People[at], at); else Look(kids.List[at - n]);
        }

        void Look(Folk.Person f, int k)
        {
            if (f.Away) return; var o = Of(Key(k, false)); if (!o.Known) { o.Known = true; if (k >= FOUNDERS) Put(o, ARRIVED); }
            var h = Home(f); if (h != o.Home) { if (h != null && (o.Home == null || town.List.Contains(o.Home))) Put(o, HOUSED + Low(Construction.DisplayName(h))); o.Home = h; }      // a house that was moved is a new one with the old one gone
            if (f.Role != o.Work) { if (f.Role != null && !o.Notes.Exists(q => q.Text.StartsWith(EMPLOYED, StringComparison.Ordinal))) Put(o, EMPLOYED + Low(Construction.DisplayName(f.Role))); o.Work = f.Role; }
            bool talks = f.Chat; if (talks && !o.Talks) for (int q = 0; q < folk.People.Count; q++) { var g = folk.People[q]; if (g != f && g.Chat && Near(f, g) && all.TryGetValue(Key(q, false), out var t) && t.Talks) { Met(o, q); Met(t, k); } } o.Talks = talks;

            object scene = doings.SceneOf?.Invoke(f); if (f.State == "walk" || scene == null && !f.Rest) return; string s = Pastime(f, scene); if (s == null) return; object what = scene ?? s;
            if (!Begins(o, what, s)) return;
            for (int q = 0; q < folk.People.Count; q++)
            {
                var g = folk.People[q]; if (g == f || !all.TryGetValue(Key(q, false), out var t) || clock - t.Till > PAUSE) continue;
                if (scene != null ? t.At == scene && Near(f, g, 3) : g.Rest && Near(f, g)) { Met(o, q); Met(t, k); }
            }
        }
        void Look(Kids.Kid h)
        {
            if (!h.Ok || h.St != "play") return; string s = Game(h); if (s == null) return; var o = Of(Key(h.K, true)); if (!Begins(o, s, s)) return;
            foreach (var g in kids.List) if (g != h && g.St == "play" && g.Pk == h.Pk && all.TryGetValue(Key(g.K, true), out var t) && (t.At as string) == s && clock - t.Till <= PAUSE && (g.X - h.X) * (g.X - h.X) + (g.Z - h.Z) * (g.Z - h.Z) < 9) { Met(o, g.K); Met(t, h.K); }
        }
        // true: they were not at it a moment ago
        bool Begins(One o, object what, string s)
        {
            bool same = Equals(o.At, what) && clock - o.Till < PAUSE; o.At = what; o.Till = clock; if (same) return false; o.Did.TryGetValue(s, out int n); o.Did[s] = n + 1; Trim(o.Did); return true;
        }
        static void Met(One o, int k) { o.With.TryGetValue(k, out int n); o.With[k] = n + 1; Trim(o.With); }
        // only the most frequent are kept, but a new one always finds a place
        static void Trim<T>(Dictionary<T, int> d) { while (d.Count > 2 * KEPT) { bool any = false; T least = default; int n = 0; foreach (var e in d) if (!any || e.Value < n) { any = true; least = e.Key; n = e.Value; } d.Remove(least); } }
        static bool Near(Folk.Person f, Folk.Person g, double far = BESIDE) => (f.X - g.X) * (f.X - g.X) + (f.Z - g.Z) * (f.Z - g.Z) < far * far;

        // in the words of the scene as a whole, not of what is done in it just now; null: they only wait or are on the way
        string Pastime(Folk.Person f, object scene)
        {
            string s = scene != null && Doings.SCENE.TryGetValue(scene.GetType().Name, out var w) ? w[1] : doings.Now(f); if (string.IsNullOrEmpty(s) || scene is Landfall) return null;
            foreach (var p in PASSING) if (s.StartsWith(p, StringComparison.Ordinal)) return null; int end = s.IndexOf(". ", StringComparison.Ordinal); return end > 0 ? s.Substring(0, end) : s;      // «чистит печную трубу. Встретить трубочиста — к удаче»
        }
        static readonly string[] PASSING = { "идёт ", "возвращается ", "несёт ", "спешит ", "ждёт ", "пережидает ", "гуляет и ждёт" };
        static string Game(Kids.Kid h) => h.Pk == Kids.PK_HIDE ? "играет в прятки" : h.Pk == Kids.PK_SCHOOL ? PUPIL : h.Pk == Kids.PK_HUT ? "строит шалаш" : Doings.PLAY.TryGetValue(h.Pk, out string s) ? s : null;

        public void Flowered(Building b) { const string TEXT = POTTED + "букет из вашего цветника"; foreach (int k in Household(b)) { var o = Of(Key(k, false)); o.Notes.RemoveAll(n => n.Text == TEXT); Put(o, TEXT); } }      // step U1238: only the last one is told of
        public void Served(Building b, Ownbread bread) { if (bread != null) Served(b, bread.Name); } public void Served(Building b, string what) { const string TEXT = "Угощение от вас: "; foreach (int k in Household(b)) { var o = Of(Key(k, false)); o.Notes.RemoveAll(n => n.Text.StartsWith(TEXT, StringComparison.Ordinal)); Put(o, TEXT + Low(what)); } }      // step U1243: only the last one
        // step U1253: a scarf; only the last one is told of
        public void Scarved(int k, bool kid, Knotdye c) { const string TEXT = POTTED + "платок «"; var o = Of(Key(k, kid)); o.Notes.RemoveAll(n => n.Text.StartsWith(TEXT, StringComparison.Ordinal)); Put(o, TEXT + c.Name + "»"); }
        public void Pictured(Building b, string name) { const string TEXT = POTTED + "картина «"; foreach (int k in Household(b)) { var o = Of(Key(k, false)); o.Notes.RemoveAll(n => n.Text.StartsWith(TEXT, StringComparison.Ordinal)); Put(o, TEXT + name + "»"); } }      // step U1284
        public void Potted(Building b, Claypot pot) { if (pot != null) foreach (int k in Household(b)) Put(Of(Key(k, false)), POTTED + Low(pot.Name)); }      // step U1235
        public void Feasted(int k, bool kid) => Put(Of(Key(k, kid)), FEASTED);      // step U1213
        // step U1214: the player congratulated them: it stands with the day itself
        public void Greeted(int k, bool kid) { var L = Of(Key(k, kid)).Notes; for (int n = L.Count - 1; n >= 0; n--) if (L[n].Text == FEASTED) { L[n] = new Note { T = L[n].T, Text = GREETED }; return; } }
        public static bool Feast(string text) => text.StartsWith(FEASTED, StringComparison.Ordinal);
        void Put(One o, string text) { o.Notes.Add(new Note { T = Now, Text = text }); if (o.Notes.Count > NOTES) o.Notes.RemoveAt(o.Notes[0].Text == ARRIVED ? 1 : 0); }      // the day they came stays

        // ---------- what the page shows ----------

        // the most frequent first: «пьёт чай из самовара», how many times
        public List<KeyValuePair<string, int>> Likes(int k, bool kid) { var L = all.TryGetValue(Key(k, kid), out var o) ? new List<KeyValuePair<string, int>>(o.Did) : new List<KeyValuePair<string, int>>(); L.Sort((a, b) => a.Value != b.Value ? b.Value.CompareTo(a.Value) : string.CompareOrdinal(a.Key, b.Key)); if (L.Count > LIKES) L.RemoveRange(LIKES, L.Count - LIKES); return L; }
        public static string Likes(List<KeyValuePair<string, int>> L)
        {
            if (L.Count == 0) return ""; var o = new List<string>(); foreach (var e in L) o.Add(e.Key + (e.Value > 1 && e.Key != PUPIL ? " (" + e.Value + " " + (e.Value % 10 >= 2 && e.Value % 10 <= 4 && (e.Value % 100 < 12 || e.Value % 100 > 14) ? "раза" : "раз") + ")" : "")); return ResidentCard.Upper(string.Join(", ", o));
        }

        // whom they are often with, but for those of their own house; numbers of residents, for a child of children
        public List<int> Friends(int k, bool kid)
        {
            var L = new List<int>(); if (!all.TryGetValue(Key(k, kid), out var o)) return L; var home = kid ? null : k < folk.People.Count ? Home(folk.People[k]) : null;
            foreach (var e in o.With) if (e.Value >= CLOSE && (kid ? kids.List.Exists(h => h.K == e.Key && h.Ok) : e.Key < folk.People.Count && (home == null || Home(folk.People[e.Key]) != home))) L.Add(e.Key);
            L.Sort((a, b) => o.With[a] != o.With[b] ? o.With[b].CompareTo(o.With[a]) : a.CompareTo(b)); if (L.Count > FRIENDS) L.RemoveRange(FRIENDS, L.Count - FRIENDS); return L;
        }

        // who lives in the house besides them
        public List<int> Household(Building b, int but = -1) { var L = new List<int>(); if (b != null) for (int k = 0; k < folk.People.Count; k++) if (k != but && !folk.People[k].Away && Home(folk.People[k]) == b) L.Add(k); return L; }
        public List<Kids.Kid> Children(Building b, Kids.Kid but = null) => b == null || kids == null ? new List<Kids.Kid>() : kids.List.FindAll(h => h.Ok && h.B == b && h != but);
        // who works at the same place
        public List<int> Mates(int k) { var L = new List<int>(); var b = folk.People[k].Role; if (b != null) for (int q = 0; q < folk.People.Count; q++) if (q != k && folk.People[q].Role == b) L.Add(q); return L; }

        // the days worth remembering, the latest first; of the first five it is said that they are the first
        public List<Note> Days(int k, bool kid) { var L = new List<Note>(); if (all.TryGetValue(Key(k, kid), out var o)) { L.AddRange(o.Notes); L.Reverse(); } if (!kid && k < FOUNDERS) L.Add(new Note { T = 0, Text = FOUNDER }); return L; }

        static string Low(string s) => s == "" ? s : char.ToLowerInvariant(s[0]) + s.Substring(1);

        // ---------- the save ----------

        public Life[] Save()
        {
            var L = new List<Life>(); foreach (var e in all)
            {
                var o = e.Value; if (o.Did.Count + o.With.Count + o.Notes.Count == 0) continue; var v = new Life { k = e.Key / 2, kid = e.Key % 2 == 1 };
                Most(o.Did, out v.did, out v.n); Most(o.With, out v.fr, out v.fn); v.ev = o.Notes.ConvertAll(q => q.Text).ToArray(); v.at = o.Notes.ConvertAll(q => q.T).ToArray(); L.Add(v);
            }
            L.Sort((a, b) => Key(a.k, a.kid).CompareTo(Key(b.k, b.kid))); return L.Count > 0 ? L.ToArray() : null;
        }
        static void Most<T>(Dictionary<T, int> d, out T[] keys, out int[] n)
        {
            var L = new List<KeyValuePair<T, int>>(d); L.Sort((a, b) => a.Value != b.Value ? b.Value.CompareTo(a.Value) : Comparer<T>.Default.Compare(a.Key, b.Key)); if (L.Count > KEPT) L.RemoveRange(KEPT, L.Count - KEPT); keys = L.ConvertAll(e => e.Key).ToArray(); n = L.ConvertAll(e => e.Value).ToArray();
        }
        public void Load(Life[] from)
        {
            all.Clear(); begun = false; if (from == null) return;
            foreach (var v in from)
            {
                if (v == null || v.k < 0) continue; var o = Of(Key(v.k, v.kid)); for (int q = 0; v.did != null && v.n != null && q < Math.Min(v.did.Length, v.n.Length); q++) o.Did[v.did[q]] = v.n[q];
                for (int q = 0; v.fr != null && v.fn != null && q < Math.Min(v.fr.Length, v.fn.Length); q++) o.With[v.fr[q]] = v.fn[q]; for (int q = 0; v.ev != null && v.at != null && q < Math.Min(v.ev.Length, v.at.Length); q++) o.Notes.Add(new Note { T = v.at[q], Text = v.ev[q] });
            }
        }
    }
}
