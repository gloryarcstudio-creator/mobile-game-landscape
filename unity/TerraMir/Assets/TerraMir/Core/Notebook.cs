// The notebook of sightings (step U642), the prototype's «блокнот наблюдений» (SIGHT, obsSee, obsHit, obsMark, obsScan, updateObs,
// openObs): a bird, an animal or an event is noted when it is on the screen and the camera is near enough (23 from it, 95 for what
// is seen from afar). The list, with the hints on where and when to look, is Resources/TerraMir/sights.json, made by
// tools/export-sights.py. Twice a second the game looks: the views report what they draw (Runtime/Draws: Look), Scan() asks after
// the residents and the children, and Runtime/NotebookView gives the places of the rest (See). What is noted before the notebook
// opens (with the eighth goal) counts too, without a word; afterwards a message names the new ones.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // k: the key; n, h: the name and the hint; g: the group; f 1: seen from afar; m: the meshes drawn for it, kid: the children's game,
    // man: what a resident does, at 1: a place of its own
    [Serializable] public sealed class Sight { public string k, n, h, man; public int g, f, kid, at; public string[] m; }
    [Serializable] public sealed class SightSet { public string[] groups; public Sight[] list; }

    public sealed class Notebook : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }

        public const double NEAR = 23, FAR = 95, EVERY = .5;   // OBS_NEAR; how often it looks, s
        public const int LOOK = 24;                            // so many of a mesh's places are looked at
        public const string OPEN = "obsOpen", TEN = "obs10", ALL = "obsAll", KUPALA = "Иван Купала";

        public readonly string[] Groups;
        public readonly Sight[] List;
        public readonly int[] When;                            // obsSeen: seconds in the valley when each was noted, −1: not yet
        public int Count { get; private set; }
        readonly Dictionary<string, int> at = new Dictionary<string, int>();
        readonly Dictionary<string, List<int>> drawn = new Dictionary<string, List<int>>();
        readonly List<int> news = new List<int>();             // obsQ
        double wait;                                           // obsQT

        public Folk Folk; public Kids Kids;
        public double CamX, CamY, CamZ;                        // the camera's own place
        public Func<double, double, double, double[]> OnScreen;   // a point to the screen (x, y in −1..1; z 1 or more: behind or too far)
        public Func<double> PlayT = () => 0;
        public Func<bool> Opens = () => false;                 // goalIdx() >= WISH_FROM
        public Func<bool> Quiet = () => true;                  // no message is on the screen
        public event Action<string, float> Toast;

        public Notebook(SightSet set)
        {
            Groups = set.groups; List = set.list; When = new int[List.Length];
            for (int k = 0; k < List.Length; k++)
            {
                When[k] = -1; at[List[k].k] = k;
                if (List[k].m == null) continue;
                foreach (var m in List[k].m) { if (!drawn.TryGetValue(m, out var l)) drawn[m] = l = new List<int>(); l.Add(k); }
            }
        }

        public int Index(string key) => at.TryGetValue(key, out int k) ? k : -1;
        public bool Seen(string key) { int k = Index(key); return k >= 0 && When[k] >= 0; }
        public bool Open => Folk != null && Folk.ChronKeys.Contains(OPEN);

        // the entries a mesh is drawn for, or null; by its name in the game's mesh files
        public List<int> Of(string mesh) => mesh != null && drawn.TryGetValue(mesh, out var l) ? l : null;

        // whether anything of these is still to be noted
        public bool Wanted(List<int> entries) { foreach (int k in entries) if (When[k] < 0) return true; return false; }

        // obsSee(p, far)
        public bool InView(double x, double y, double z, bool far)
        {
            double dx = x - CamX, dy = y - CamY, dz = z - CamZ, r = far ? FAR : NEAR;
            if (dx * dx + dy * dy + dz * dz > r * r || OnScreen == null) return false;
            var p = OnScreen(x, y, z);
            return p[2] < 1 && Math.Abs(p[0]) < .86 && Math.Abs(p[1]) < .82;
        }

        // one of a mesh's places, size2 its size squared: true once there is nothing more to note for the mesh
        public bool Look(List<int> entries, double x, double y, double z, double size2)
        {
            if (size2 < 1e-4) return false;
            bool all = true;
            foreach (int k in entries)
            {
                if (When[k] >= 0) continue;
                if (InView(x, y, z, List[k].f != 0)) Mark(k); else all = false;
            }
            return all;
        }

        public void See(string key, double x, double y, double z)
        {
            int k = Index(key);
            if (k >= 0 && When[k] < 0 && InView(x, y, z, List[k].f != 0)) Mark(k);
        }

        // the residents at their pastimes and the children at their games
        public void Scan()
        {
            for (int k = 0; k < List.Length; k++)
            {
                var s = List[k];
                if (When[k] >= 0) continue;
                if (s.kid > 0 && Kids != null)
                {
                    foreach (var h in Kids.List) if (h.Pk == s.kid && h.St == "play" && h.Play >= 0 && h.Grow > .01 && InView(h.X, h.Y + .2, h.Z, false)) { Mark(k); break; }
                }
                else if (!string.IsNullOrEmpty(s.man) && Folk != null)
                {
                    foreach (var f in Folk.People) if (Does(f, s.man) && InView(f.X, f.Y + .3, f.Z, false)) { Mark(k); break; }
                }
            }
        }

        public static bool Does(Folk.Person f, string what)
        {
            if (what == "Hw") return f.Hw;
            if (!f.Rest) return false;
            switch (what)
            {
                case "Swim": return f.Swim && f.SwP >= 1 && f.SwP <= 4;
                case "Paint": return f.Paint;
                case "Wb": return f.Wb;
                case "Shd": return f.Shd;
                case "Gor": return f.Gor;
                case "Pup": return f.Pup == 1;
                case "Loom": return f.Loom;
                case "Arch": return f.Arch;
                case "Gz": return f.Gz;
                case "Bask": return f.Bask;
                case "Bal": return f.Bal;
                case "Grind": return f.Grind;
                case "Story": return f.Story;
                case "Tea": return f.Tea;
                case "Pour": return f.Water && f.Pour;
                case "Rack": return f.Rack;
                case "Spin": return f.Spin;
                case "Chk": return f.Chk;
                case "Tele": return f.Tele;
                default: throw new ArgumentException("sights.json: " + what);
            }
        }

        // obsMark(k)
        public void Mark(int k)
        {
            if (When[k] >= 0) return;
            When[k] = (int)Math.Floor(Math.Max(0, PlayT()) + .5); Count++;
            if (Open) news.Add(k);
            if (Count >= 10) Folk?.ChronOnce(TEN);
        }

        // updateObs(dt) but for the looking
        public void Update(double dt)
        {
            if (Folk == null) return;
            if (!Open)
            {
                if (!Opens()) return;
                Folk.ChronOnce(OPEN); news.Clear(); wait = 9;
                Toast?.Invoke("В журнале появился блокнот наблюдений: птицы, звери и события долины с подсказками, где их искать. Приблизьте к ним камеру, и они запишутся" + (Count > 0 ? ". Уже замечено: " + Count : ""), 7);
                return;
            }
            if ((wait -= dt) > 0) return;
            if (news.Count == 0 && !(Count >= List.Length && !Folk.ChronKeys.Contains(ALL))) return;
            if (!Quiet()) { wait = 1.2; return; }
            wait = 7;
            if (news.Count == 0) { Folk.ChronOnce(ALL); Toast?.Invoke("Блокнот наблюдений заполнен: замечены все птицы, звери и события долины", 5.2f); return; }
            var names = new List<string>();
            foreach (int k in news) names.Add(Small(List[k].n));
            news.Clear(); int more = names.Count > TELL + 1 ? names.Count - TELL : 0; if (more > 0) names.RemoveRange(TELL, more);   // step U675: a new screen of animals could name thirty at once
            Toast?.Invoke((names.Count > 1 ? "Новые наблюдения: " : "Новое наблюдение: ") + string.Join(", ", names) + (more > 0 ? " и ещё " + more : "") + ". В блокноте " + Count + " из " + List.Length, 4.2f);
            Tone?.Invoke(1568, .12, .018, "sine", 0, 0); Tone?.Invoke(2093, .16, .014, "sine", 0, .1);
        }

        public const int TELL = 4;                     // so many names in a message, or one more
        static string Small(string n) => n.StartsWith(KUPALA) ? n : char.ToLowerInvariant(n[0]) + n.Substring(1);

        public const string HELP = "Чтобы заметить птицу, зверя или событие, приблизьте к нему камеру, пока оно на экране. Подсказки говорят, где и когда искать.";
        public string Summary() => "Замечено " + Count + " из " + List.Length;
        public int SeenIn(int group) { int n = 0; for (int k = 0; k < List.Length; k++) if (List[k].g == group && When[k] >= 0) n++; return n; }
        public int SizeOf(int group) { int n = 0; foreach (var s in List) if (s.g == group) n++; return n; }
        public string Line(int k) => (When[k] >= 0 ? "Замечено через " + Stamp(When[k]) + " игры. " : "") + List[k].h;

        // playStamp283(t)
        public static string Stamp(double t) { int m = (int)Math.Floor(Math.Max(0, t) / 60); return m >= 60 ? m / 60 + " ч " + m % 60 + " мин" : m + " мин"; }

        // ob, obT of the save
        public void Save(SaveData s)
        {
            var keys = new List<string>(); var times = new List<int>();
            for (int k = 0; k < List.Length; k++) if (When[k] >= 0) { keys.Add(List[k].k); times.Add(When[k]); }
            s.ob = keys.ToArray(); s.obT = times.ToArray();
        }

        public void Load(SaveData s)
        {
            for (int k = 0; k < When.Length; k++) When[k] = -1;
            Count = 0; news.Clear();
            if (s.ob == null) return;
            for (int n = 0; n < s.ob.Length; n++)
            {
                int k = Index(s.ob[n]);
                if (k < 0 || When[k] >= 0) continue;
                When[k] = Math.Max(0, s.obT != null && n < s.obT.Length ? s.obT[n] : 0); Count++;
            }
        }
    }
}
