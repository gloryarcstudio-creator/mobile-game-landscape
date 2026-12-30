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
        // step U845: the sign of each section (Core/Glyphs), for what has no photograph yet: the last ones are the flags of the lands on the chart
        static readonly string[] SIGNS = { "paw", "people", "moon", "boat", "land5", "land6", "land7", "land8" };
        public static string Sign(int group) => SIGNS[Math.Max(0, Math.Min(SIGNS.Length - 1, group))];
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

        // Step U685: what goes on right now and is not noted yet. A place that is out of the picture or too far is kept; the sheet offers
        // the three nearest to where the player looks. A place counts while the looks find it again and again, so that a fish that has
        // jumped is not offered; the lights and shades of the sky (SKY) are where the camera looks from and are never offered.
        public const int NOW = 3;
        const double HOLD = 1.3, STEADY = 2;
        static readonly HashSet<string> SKY = new HashSet<string> { "eclipse243", "comet178", "moon90", "storm76", "heatflash", "rainbow", "murmur", "star", "cloudsh245", "brk323" };
        public static bool OfSky(string key) => SKY.Contains(key);
        public Func<double, double, double, bool> Reach = (x, y, z) => true;   // whether the place is on open land or in its waters, not under them
        public double AimX, AimZ;                              // where the camera looks
        readonly double[] spotX, spotY, spotZ, spotT, since; double clock;
        public readonly List<int> Offers = new List<int>();    // the entries offered, −1: one that is over with nothing to take its place

        // Step U715: the album (Runtime/AlbumView). A sight that has been noted waits for its photograph while Bare says so; null: none are taken. Of all the
        // places seen in one look one is kept for the next photograph: that of the sight noted last, since much lasts only a moment, and of its places the
        // nearest to the middle of the picture.
        public bool[] Bare;
        public int Shot = -1; public double ShotX, ShotY, ShotZ, ShotS, ShotTurn = double.NaN;   // S: how large the thing is, 0: not known; Turn: which way it faces, NaN: not known
        public Func<int, double, double, double, double, bool> Hidden;   // whether something stands before the entry's thing at x, y, z, so large
        double midX, midY, midZ, midS, midT, shotOff;
        public Album.Pose Pose(int k, double x, double y, double z, double size) => Album.Of(CamX, CamY, CamZ, x, y, z, size, List[k].f != 0, List[k].g == 1, Album.WideOf(List[k].k));

        // the middle and the size of what Look is asked about next; what is too large for one thing is taken by its place
        public void Middle(double x, double y, double z, double size, double turn = double.NaN) { midX = x; midY = y; midZ = z; midS = size > 0 && size < Album.HUGE ? size : 0; midT = turn; }
        bool Done(int k) => When[k] >= 0 && (Bare == null || !Bare[k]);

        // step U1173: the lens opens a frame after a thing was seen, and what flies or runs is elsewhere by then: in that frame it is looked for once more, no farther than AWAY. Now: its place then
        const double AWAY = 1.2; int follow = -1; double wasX, wasY, wasZ, wasOff; public double NowX, NowY, NowZ;
        public void Follow(int k, double x, double y, double z) { follow = k; wasX = NowX = x; wasY = NowY = y; wasZ = NowZ = z; wasOff = AWAY * AWAY; }

        // who is busy there: the nearest resident or child, no farther than BY
        const double BY = 1.2;
        public bool Whom(double x, double y, double z, out double px, out double feet, out double pz, out double turn)
        {
            double best = BY * BY; bool some = false; double fx = 0, fy = 0, fz = 0, to = 0; void Ask(double ax, double ay, double az, double rot) { double d = (ax - x) * (ax - x) + (az - z) * (az - z); if (d < best && Math.Abs(ay - y) < 1) { best = d; some = true; fx = ax; fy = ay; fz = az; to = rot; } }
            if (Folk != null) foreach (var f in Folk.People) { Core.Folk.Drawn(f, out double ax, out double ay, out double az); Ask(ax, ay, az, f.Rot); }
            if (Kids != null) foreach (var h in Kids.List) if (h.Grow > .5) Ask(h.X + h.Wx, h.Y, h.Z + h.Wz, h.Rot);
            px = fx; feet = fy; pz = fz; turn = to; return some;
        }

        void Frame(int k, double x, double y, double z, double size, double turn)
        {
            if (k == follow) { double d = (x - wasX) * (x - wasX) + (y - wasY) * (y - wasY) + (z - wasZ) * (z - wasZ); if (d < wasOff) { wasOff = d; NowX = x; NowY = y; NowZ = z; } }
            if (Bare == null || !Bare[k]) return; if (List[k].f == 0 && Hidden != null && Hidden(k, x, y, z, size)) return;   // it waits for a better look
            var p = OnScreen(x, y, z); double off = p[0] * p[0] + p[1] * p[1];
            if (Shot >= 0 && (When[k] < When[Shot] || When[k] == When[Shot] && off >= shotOff)) return;
            Shot = k; ShotX = x; ShotY = y; ShotZ = z; ShotS = size; ShotTurn = turn; shotOff = off;
        }

        // a place of an entry: noted when it is in the picture, else kept for «Показать»; true: there is nothing more to look for
        bool Meets(int k, double x, double y, double z, bool mesh)
        {
            if (!InView(x, y, z, List[k].f != 0)) { if (When[k] < 0) Spot(k, x, y, z); return false; }
            Mark(k); if (mesh && midS > 0) Frame(k, midX, midY, midZ, midS, midT); else Frame(k, x, y, z, 0, double.NaN);
            return Done(k);
        }

        public Notebook(SightSet set)
        {
            Groups = set.groups; List = set.list; When = new int[List.Length];
            int n = List.Length; spotX = new double[n]; spotY = new double[n]; spotZ = new double[n]; spotT = new double[n]; since = new double[n];
            for (int k = 0; k < n; k++) spotT[k] = -9;
            for (int k = 0; k < List.Length; k++)
            {
                When[k] = -1; at[List[k].k] = k;
                if (List[k].m == null) continue;
                foreach (var m in List[k].m) { if (!drawn.TryGetValue(m, out var l)) drawn[m] = l = new List<int>(); l.Add(k); }
            }
        }

        public int Index(string key) => at.TryGetValue(key, out int k) ? k : -1;
        public bool Seen(string key) { int k = Index(key); return k >= 0 && When[k] >= 0; }
        public bool Wants(string key) { int k = Index(key); return k >= 0 && !Done(k); }   // not noted yet, or without its photograph
        public bool Open => Folk != null && Folk.ChronKeys.Contains(OPEN);

        // the entries a mesh is drawn for, or null; by its name in the game's mesh files
        public List<int> Of(string mesh) => mesh != null && drawn.TryGetValue(mesh, out var l) ? l : null;

        // whether anything of these is still to be noted
        public bool Wanted(List<int> entries) { foreach (int k in entries) if (!Done(k)) return true; return false; }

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
            foreach (int k in entries) if (!Done(k) && !Meets(k, x, y, z, true)) all = false;
            return all;
        }

        void Spot(int k, double x, double y, double z)
        {
            if (spotT[k] == clock && Off(x, z) >= Off(spotX[k], spotZ[k]) || SKY.Contains(List[k].k) || !Reach(x, y, z)) return;
            if (clock - spotT[k] > HOLD) since[k] = clock;
            spotT[k] = clock; spotX[k] = x; spotY[k] = y; spotZ[k] = z;
        }

        double Off(double x, double z) => (x - AimX) * (x - AimX) + (z - AimZ) * (z - AimZ);
        public bool GoesOn(int k) => k >= 0 && When[k] < 0 && clock - spotT[k] < HOLD && spotT[k] - since[k] >= STEADY;
        public void Place(int k, out double x, out double y, out double z) { x = spotX[k]; y = spotY[k]; z = spotZ[k]; }

        // the nearest to where the camera looks, −1: nothing (step U702)
        public int Nearest() { int best = -1; for (int k = 0; k < List.Length; k++) if (GoesOn(k) && (best < 0 || Off(spotX[k], spotZ[k]) < Off(spotX[best], spotZ[best]))) best = k; return best; }

        // anew: as the sheet opens; else only what is over gives its row to another, so that no button moves under the finger
        public void Offer(bool anew)
        {
            if (anew) Offers.Clear();
            for (int n = 0; n < NOW; n++)
            {
                if (n < Offers.Count && GoesOn(Offers[n])) continue;
                if (!anew && n >= Offers.Count) return;
                int best = -1;
                for (int k = 0; k < List.Length; k++) if (GoesOn(k) && !Offers.Contains(k) && (best < 0 || Off(spotX[k], spotZ[k]) < Off(spotX[best], spotZ[best]))) best = k;
                if (n < Offers.Count) Offers[n] = best; else if (best >= 0) Offers.Add(best); else return;
            }
        }

        public void See(string key, double x, double y, double z)
        {
            int k = Index(key);
            if (k >= 0 && !Done(k)) Meets(k, x, y, z, false);
        }

        // the residents at their pastimes and the children at their games
        public void Scan()
        {
            for (int k = 0; k < List.Length; k++)
            {
                var s = List[k];
                if (Done(k)) continue;
                if (s.kid > 0 && Kids != null)
                {
                    foreach (var h in Kids.List) if (h.Pk == s.kid && h.St == "play" && h.Play >= 0 && h.Grow > .01) if (Meets(k, h.X, h.Y + .2, h.Z, false)) break;
                }
                else if (!string.IsNullOrEmpty(s.man) && Folk != null)
                {
                    foreach (var f in Folk.People) if (Does(f, s.man)) if (Meets(k, f.X, f.Y + .3, f.Z, false)) break;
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
                case "Cab": return f.Cab;                  // step U910
                case "Ski": return f.Ski != null && f.Ski.U > .1;
                default: throw new ArgumentException("sights.json: " + what);
            }
        }

        // obsMark(k)
        public void Mark(int k, bool tell = true)                // tell: with a message; not when its card is open (step U721)
        {
            if (When[k] >= 0) return;
            When[k] = (int)Math.Floor(Math.Max(0, PlayT()) + .5); Count++;
            if (Open && tell) news.Add(k);
            if (Count >= 10) Folk?.ChronOnce(TEN);
        }

        // updateObs(dt) but for the looking
        public void Update(double dt)
        {
            clock += dt;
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
            foreach (int k in news) names.Add(Small(List[k].n)); Told.Clear(); Told.AddRange(news);
            news.Clear(); int more = names.Count > TELL + 1 ? names.Count - TELL : 0; if (more > 0) names.RemoveRange(TELL, more);   // step U675: a new screen of animals could name thirty at once
            Toast?.Invoke((names.Count > 1 ? "Новые наблюдения: " : "Новое наблюдение: ") + string.Join(", ", names) + (more > 0 ? " и ещё " + more : "") + ". В блокноте " + Count + " из " + List.Length, 4.2f);
            Tone?.Invoke(1568, .12, .018, "sine", 0, 0); Tone?.Invoke(2093, .16, .014, "sine", 0, .1);
        }

        public readonly List<int> Told = new List<int>();   // the entries of the last message: their photographs are shown with it (step U715)
        public const int TELL = 4;                     // so many names in a message, or one more
        static string Small(string n) => n.StartsWith(KUPALA) ? n : char.ToLowerInvariant(n[0]) + n.Substring(1);

        public const string HELP = "Чтобы заметить птицу, зверя или событие, приблизьте к нему камеру, пока оно на экране. Подсказки говорят, где и когда искать.";
        public const string GOING = "Прямо сейчас, ещё не замечено", OVER = "Уже закончилось";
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
