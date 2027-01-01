// Runs the game without Unity.  Game.dll [seconds=N] [mid|late] [decor=N] [tour|round=N] [poke] [cam=x,z,dist] [warm=N] [save] [size=WxH] [tap=words;@x,y shot=DIR]: late: all lands open, every kind of building, 60 residents; tour: the camera visits the whole map
using System; using System.Collections.Generic; using System.Diagnostics; using System.Globalization; using System.Linq; using System.Reflection; using UnityEngine; using TerraMir; using TerraMir.Core;
static class Play
{
    static string Opt(string[] a, string k, string d) { foreach (var x in a) if (x == k) return "1"; else if (x.StartsWith(k + "=")) return x.Substring(k.Length + 1); return d; }
    static bool poke; static readonly Dictionary<string, int> busy = new Dictionary<string, int>(); static readonly HashSet<string> ran = new HashSet<string>(); static double Num(string s) => double.Parse(s, CultureInfo.InvariantCulture);
    // fest=1: the feast of the islands was held (the flags before the hall)
    // known=N: which monuments were studied (7: all three)
    // near=x,z;x,z: the cells round these: height, what stands there (T_TREE …), a building, a path
    static void Near(LandShape land, int x, int z) { Console.WriteLine("near " + x + "," + z); for (int j = z - 5; j <= z + 6; j++) { var l = j.ToString().PadLeft(4) + ":"; for (int i = x - 5; i <= x + 5; i++) if (land.Inb(i, j)) { int c = land.Idx(i, j); l += (" " + land.Heights[c] + (land.Obj[c] != 0 ? "o" + land.Obj[c] : "") + (land.Bld[c] != 0 ? "B" : "") + (land.Path[c] != 0 ? "p" : "")).PadRight(7); } Console.WriteLine(l); } }
    static readonly List<string> pushes = new List<string>();      // what the phone's small motor would have done (step U844)
    static void Main(string[] a)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (System.IO.Directory.Exists(Application.persistentDataPath) && Opt(a, "save", "") == "") System.IO.Directory.Delete(Application.persistentDataPath, true); System.IO.Directory.CreateDirectory(Application.persistentDataPath);
        foreach (var q in Opt(a, "prefs", "").Split('|')) if (q.Split('~') is var kv && kv.Length == 2) { if (int.TryParse(kv[1], out int whole)) PlayerPrefs.SetInt(kv[0], whole); else PlayerPrefs.SetString(kv[0], kv[1].TrimStart('=')); }      // prefs=KEY~NUMBER|KEY~TEXT: what the player's phone remembers; ~=12 is a text (step U1241)
        if (Opt(a, "large", "") is string lg && lg != "") PlayerPrefs.SetInt("TerraMir.Large", (int)Num(lg));      // large=1|0: with or without «Крупный вид» (step U848); otherwise the size of the screen decides
        if (Opt(a, "size", "") is string sz && sz != "") { var v = sz.Split('x').Select(Num).ToArray(); Screen.width = (int)v[0]; Screen.height = (int)v[1]; Screen.notch = v[0] / v[1] > 1.9 ? 90 : 0; }
        Phone.Pushed = f => pushes.Add(f.ToString()); Phone.Shares = Phone.Tells = Phone.Feels = Opt(a, "phone", "") != "";   // phone=1: the phone's reminders are there, and the tap #away tells what is planned (step U720)
        if (Opt(a, "robot", "") is string how && how != "") { long at = Robot.Begins(how, Math.Max(0, (int)Num(Opt(a, "session", "0")))); Construction.Clock = () => at; } else { EarthTool.Greets = Opt(a, "news", "") != ""; } PlayerPrefs.SetInt(EarthTool.SEEN, (int)Num(Opt(a, "news", "9999")));   // the save is read by the robot's clock
        FloraView.Fine = (float)Num(Opt(a, "trees", "0"));                       // trees=METRES: so near the trees are drawn whole, farther ones coarse (step U871)
        CameraRig.Arrives = Opt(a, "arrive", "") != "";                         // arrive=1: the camera comes down to the island as at the start on a phone (step U737)
        PaceView.Works = Opt(a, "pace", "") != ""; if (int.TryParse(Opt(a, "pace", ""), out int eased) && eased > 1) IslandQuality.Keeper = new Smoothness((Easing)eased);                              // pace=1: the frames are as slow as dt says, and the game makes itself cheaper (step U736); pace=N: begins with these Easings
        Forge.Beside = Opt(a, "beside", Opt(a, "shot", "") == "" ? "1" : "0") != "0";     // in a picture the animals have their skins at once (step U747); beside=1: made beside the game as on a phone, beside=0: at once; plain=1: none
        if (Opt(a, "meshes", "") != "" || Opt(a, "used", "") != "") { Mesh.Every = new List<Mesh>(); Mesh.Shown = new HashSet<Mesh>(); } Slim.Works = Opt(a, "slim", "") != "0";      // slim=0: the models keep all their bytes (step U868)
        Skins.Works = Opt(a, "plain", "") == ""; Torsos.Works = Opt(a, "trunks", "") != "0"; Gaits.Works = Opt(a, "gait", "") != "0";
        var sw = Stopwatch.StartNew(); typeof(Faults).GetMethod("Hear", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null); typeof(Bootstrap).GetMethod("Boot", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null); Console.WriteLine("boot " + sw.ElapsedMilliseconds + " ms, " + Engine.Lives.Count + " behaviours");
        var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var rig = UnityEngine.Object.FindFirstObjectByType<CameraRig>(); float dt = (float)Num(Opt(a, "dt", ".0333"));
        if (Opt(a, "starts", "") != "") Prof.On = Engine.Clock = true; for (int k = 0; k < 5; k++) { if (k == 1 && Prof.On) { Prof.Show(1); Prof.On = false; } long first = Stopwatch.GetTimestamp(); var jit = System.Runtime.JitInfo.GetCompilationTime(true); Step(dt); jit = System.Runtime.JitInfo.GetCompilationTime(true) - jit; if (Opt(a, "starts", "") != "") Console.WriteLine($"frame {k + 1}: {(Stopwatch.GetTimestamp() - first) * 1000.0 / Stopwatch.Frequency - jit.TotalMilliseconds:0} ms, and {jit.TotalMilliseconds:0} ms of compiling"); if (k == 0 && Opt(a, "starts", "") != "") foreach (var l in Engine.Lives.Where(l => l.ms + l.lateMs > 20).OrderByDescending(l => l.ms + l.lateMs).Take(8)) Console.WriteLine($"    {l.ms:0} + {l.lateMs:0} ms {l.b.GetType().Name}.Update + LateUpdate, the first"); }
        if (Opt(a, "meshes", "") is string all && all != "")   // step U863: every mesh made at the start with the sum of its numbers, to compare two versions
        {
            foreach (var m in Mesh.Every.ToArray()) Forge.Wake(m); for (int k = 0; k < 200; k++) Step(dt);
            // the buildings and decorations nobody has asked for yet as well
            void Whole(object o, string shelf, string ask) { var type = o.GetType(); var by = (System.Collections.IDictionary)type.GetField(shelf, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(o); var how = type.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic).First(q => q.Name == ask && q.GetParameters().Length == 1); foreach (var key in by.Keys.Cast<object>().ToArray()) how.Invoke(o, new[] { key }); }
            Whole(view.GetComponent<SiteView>(), "meshes", "Model"); Whole(view.GetComponent<DecorView>(), "kinds", "Of");
            string Sum(Mesh m)
            {
                ulong h = 14695981039346656037; void F(float x) => I(BitConverter.SingleToInt32Bits(x)); void I(int x) => h = (h ^ (uint)x) * 1099511628211; foreach (var q in m.V) { F(q.x); F(q.y); F(q.z); } I(-1); if (m.N != null) foreach (var q in m.N) { F(q.x); F(q.y); F(q.z); } I(-1); if (m.C != null) foreach (var q in m.C) { F(q.r); F(q.g); F(q.b); F(q.a); }
                I(-1); if (m.UV != null) foreach (var q in m.UV) { F(q.x); F(q.y); } foreach (var u in m.U4) { I(-1); if (u != null) foreach (var q in u) { F(q.x); F(q.y); F(q.z); F(q.w); } } foreach (var t in m.Sub) foreach (int q in t) I(q); return m.name + "\t" + m.V.Length + "\t" + m.Sub.Sum(t => t.Length) + "\t" + h.ToString("x16");
            }
            System.IO.File.WriteAllLines(all, Mesh.Every.Where(m => m != null && m.V.Length > 0).Select(Sum).OrderBy(q => q, StringComparer.Ordinal)); return;
        }
        if (Opt(a, "starts", "") != "") { foreach (var q in Engine.Starts.OrderByDescending(q => q.Value).Take(24)) Console.WriteLine($"  {q.Value,6:0} ms {q.Key}"); return; }
        if (Opt(a, "late", "") != "") Late(view); if (Opt(a, "mid", "") != "") Mid(view); if (Opt(a, "fest", "") != "") view.Sites.Campaign.FestivalHeld = true; if (Opt(a, "guests", "") is var guests && guests != "") for (int g = 0; g < (int)Num(guests); g++) { var who = (Folk.Person)typeof(Folk).GetMethod("Add", ALL).Invoke(view.Folk, new object[] { view.Folk.HallI + .5, view.Folk.HallJ + 2.5 }); Console.WriteLine("guest " + g + ": " + view.Folk.Ferried?.Invoke(who) + " to " + view.Landfall.C); }      // guests=N: N newcomers (step U1202)
        if (Opt(a, "feast", "") != "") view.Folk.StartFest(Num(Opt(a, "feast", "14")));  if (Opt(a, "known", "") != "") view.Sites.Campaign.Discoveries = (int)Num(Opt(a, "known", "7")); if (Opt(a, "as", "") is var other && other.Contains(":")) foreach (var home in view.Sites.List) if (home.T == other.Split(':')[0]) { home.T = other.Split(':')[1]; break; } if (Opt(a, "lvl", "") == "2") foreach (var home in view.Sites.List) if (home.Lvl == 1 && Opt(a, "who", "") == "bld" + home.T) home.Lvl = 2; if (Opt(a, "pier", "") is string quay && quay != "") Pier(view, quay); if (Opt(a, "decor", "") is string dn && dn != "") Decorate(view, rig, (int)Num(dn)); if (Opt(a, "statues", "") != "") Pedestals(view, rig, Opt(a, "statues", "") == "2"); if (Opt(a, "dyes", "") is string dy && dy != "") Dyed(view, rig, (int)Num(dy)); Prof.On = false;
        if (Opt(a, "put", "") is var put && put.Contains(":")) { foreach (var one in put.Split('|')) foreach (var p in one.Split(':')[1].Split(';')) { var q = p.Split(',').Select(Num).ToArray(); view.Land.Obj[view.Land.Idx((int)q[0], (int)q[1])] = (byte)int.Parse(one.Split(':')[0]); } view.Land.ObjVersion++; }   // put=11:12,14;16,17|13:8,53 decorations of a kind on these cells
        var cam = Opt(a, "cam", ""); if (cam != "") { var v = cam.Split(',').Select(Num).ToArray(); rig.tx = (float)v[0]; rig.tz = (float)v[1]; if (v.Length > 2) rig.dist = (float)v[2]; if (v.Length > 3) rig.pitch = (float)v[3]; if (v.Length > 4) rig.yaw = (float)v[4]; }
        if (Opt(a, "film", "") is string fl && fl != "") Texture2D.Film = System.IO.File.ReadAllBytes(fl);   // film=FILE: what a photograph of the valley shows, four bytes a point, the lowest row first (step U842)
        photos = Opt(a, "photos", ""); towns = Opt(a, "towns", ""); most = (int)Num(Opt(a, "most", "12")); after = Num(Opt(a, "after", "0"));
        folkNear = Num(Opt(a, "folk", "0")); hold = Num(Opt(a, "hold", "0")); natural = Opt(a, "natural", "") != ""; seen = Opt(a, "seen", "") != ""; if (Opt(a, "seen", "") == "page") foreach (var q in view.Scenes) q.Shown = null;
        ways = Opt(a, "ways", "") != ""; if (Opt(a, "ways", "") == "page") view.Folk.Ways = null;
        Draws.Sparing = Opt(a, "sparing", "1") == "1"; Distant.Works = Opt(a, "distant", "1") == "1"; if (Opt(a, "cube", "") is var cu && cu != "") Coarse.Cube = double.Parse(cu, System.Globalization.CultureInfo.InvariantCulture); Distant.Beside = Forge.Beside; string crowd = Opt(a, "crowd", ""); if (crowd == "page") typeof(FolkView).GetField("still", ALL).SetValue(view.GetComponent<FolkView>() ?? UnityEngine.Object.FindFirstObjectByType<FolkView>(), (Func<int, bool>)(k => true));
        if (Opt(a, "paint", "") is string pa && pa != "") { var luck = new System.Random(3); var sv = UnityEngine.Object.FindFirstObjectByType<SiteView>(); foreach (var b in view.Sites.List) if (sv.Paint(b) is Paintwork.Plan plan) { if (pa.Contains(',')) { var q = pa.Split(','); b.Wall = int.Parse(q[0]); b.Roof = int.Parse(q[1]); } else Paintwork.Chance(plan, b, luck); } }   // paint=1: every house and workshop in other colours; paint=WALL,ROOF: in these (step U856)
        foreach (var row1 in Opt(a, "path", "").Split(';', StringSplitOptions.RemoveEmptyEntries)) { var q = row1.Split(',').Select(int.Parse).ToArray(); var pen = new PathStroke(view.Land, view.Lands, view.Surface); pen.Kind = q.Length > 4 ? q[4] : 0; pen.Rub = false; pen.Begin(q[0], q[1]); pen.Move(q[2], q[3], 99); Console.WriteLine("path: " + pen.Changed + " cells"); }   // path=I0,J0,I1,J1[,KIND];…: paths laid from cell to cell (KIND: Core/Lanes)
        if (Opt(a, "dress", "") != "") { var luck = new System.Random(3); for (int k = 0; k < view.Folk.People.Count; k++) Wardrobe.Chance(k, false, Figure.Of(k, false), luck); for (int k = 0; k < Kids.KID_N; k++) Wardrobe.Chance(k, true, Figure.Of(k, true), luck); }   // step U854: everyone in other clothes
        bool row = Opt(a, "row", "") != ""; Grip.On = Opt(a, "grips", "") != ""; if (Opt(a, "zoo", "") is string zo && zo != "") Zoo.Begin(view, zo); if (Opt(a, "throw", "") != "") Throw.Begin(view); if (Opt(a, "board", "") is string bd && bd != "") Board.Begin(view, bd); if (Opt(a, "meshes", "") is string mf && mf != "") Grip.Dump(mf);
        poke = Opt(a, "poke", "") != ""; int stay = (int)(Num(Opt(a, "stay", "60")) / dt), step = (int)Num(Opt(a, "step", "12")); float homeX = rig.tx, homeZ = rig.tz; double secs = Num(Opt(a, "seconds", "20")), warm = Num(Opt(a, "warm", "5")); var tour = new List<(int i, int j)>(); if (Opt(a, "round", "") is string rd && rd != "") { int R = (int)Num(rd); float x0 = rig.tx, z0 = rig.tz; for (int j = -R; j <= R; j += 5) for (int i = -R; i <= R; i += 5) if (view.Land.Inb((int)x0 + i, (int)z0 + j)) tour.Add(((int)x0 + i, (int)z0 + j)); } if (Opt(a, "tour", "") != "") for (int j = 5; j < view.Land.H; j += step) for (int i = 5; i < view.Land.W; i += step) tour.Add((i, j));
        if (Opt(a, "old", "") is string od && od != "")   // old=STAGE[,K[,DIST]]: the old places of the archipelago all so far on (0 unseen … 4 restored); the camera at the K-th
        {
            var q = od.Split(',').Select(Num).ToArray(); var p = view.Sites.Campaign.Places; for (int k = 0; k < p.Stage.Length; k++) { p.Stage[k] = (int)q[0]; p.Ends[k] = view.Sites.NowSeconds() + p.Seconds(k) * 2 / 3; Console.WriteLine($"old {k} {Mysteries.LIST[k].Key} at {p.Cell[k] % view.Land.W},{p.Cell[k] / view.Land.W} open {p.Open(k)}"); }
            if (q.Length > 1) { int c = p.Cell[(int)q[1]]; rig.tx = c % view.Land.W + .5f; rig.tz = c / view.Land.W + .5f; rig.dist = q.Length > 2 ? (float)q[2] : 9; }
        }
        if (Opt(a, "stage", "") is string sg && sg != "") { view.Sites.Campaign.Stage = int.Parse(sg); view.Stock.Coins = 200; view.Stock.Food = 50; }
        if (Opt(a, "robot", "") is string rb && rb != "") { Robot.Carelessness = Opt(a, "careless", ""); Robot.Eager = Opt(a, "eager", "") != ""; Robot.Run(view, rb, Opt(a, "timber", "1") != "0", Opt(a, "skip", "") != "", Opt(a, "ads", "") != "", (int)Num(Opt(a, "session", "-1")), dt, Opt(a, "shot", "") != "", (int)Num(Opt(a, "on", "0"))); if (Opt(a, "shot", "") is string rs && rs != "") { foreach (var word in Opt(a, "tap", "").Split(';', StringSplitOptions.RemoveEmptyEntries)) Tap(word, dt); for (int k = 0; k < 12; k++) Step(.1f); Rec.Keep = true; Step(dt); Shot.Write(rs); } return; }
        if (Opt(a, "monkey", "") is string mk && mk != "") { if (Opt(a, "cuts", "") != "") GUI.Cuts = new SortedDictionary<string, string>(); Monkey.Anew = Opt(a, "anew", "") != ""; Monkey.Run(view, int.Parse(mk), (int)Num(Opt(a, "presses", "600")), dt, Opt(a, "all", "") != "" || Opt(a, "shot", "") != "", Opt(a, "shot", "") != ""); if (GUI.Cuts != null) foreach (var q in GUI.Cuts) Console.WriteLine("cut off: " + q.Key + " " + q.Value); Console.WriteLine("errors: " + Engine.Errors.Count); if (Opt(a, "shot", "") == "") return; }      // step U899: Monkey.cs
        if (Opt(a, "stock", "") is var sk && sk != "") { var q = view.Stock; q.Wood = q.Stone = q.Planks = q.Food = int.Parse(sk); }   // stock=N: so much of everything in the store
        if (Opt(a, "sail", "") != "") { var c = view.Sites.Campaign; c.Stage = Math.Max(2, c.Stage); view.Stock.Coins += 60; view.Stock.Food += 8; int to2 = view.Voyage.NextLand(); Console.WriteLine($"sail to {to2}: {view.Voyage.SendCharter(to2)}"); }   // sail=1: an expedition leaves for the next shore
        if (Opt(a, "weather", "") is var we && we != "" && view.Weather != null) { view.Weather.Kind = view.Weather.Cur = we; view.Weather.K = we == "clear" ? 0 : 1; view.Weather.Left = 1e9; }   // weather=fog|rain|clear: such weather all the time
        if (Opt(a, "eve", "") is var light && light != "") EveningView.Hold = double.Parse(light, System.Globalization.CultureInfo.InvariantCulture);      // eve=0…1: such an hour all the time, 1 the evening (step U903)
        for (double t = 0; t < warm; t += dt) Step(dt);
        foreach (var l in Engine.Lives) { l.ms = l.lateMs = l.guiMs = l.max = 0; l.bytes = 0; l.heavy = 0; } Engine.Clock = Opt(a, "clock", "1") == "1"; Prof.On = Engine.Clock && Opt(a, "prof", "1") == "1"; double sum = 0, max = 0; int slow = 0, n = (int)(secs / dt), g0 = GC.CollectionCount(0); long calls = 0, tris = 0; var worst = new List<(double, float)>();
        if (Opt(a, "guimem", "") != "") GUI.Mem = new Dictionary<string, long>();
        if (Opt(a, "cuts", "") != "") GUI.Cuts = new SortedDictionary<string, string>();      // which texts Unity would cut off (step U888)
        var allocs = Opt(a, "alloc", "") != "" ? new Allocs { On = true } : null;
        if (Opt(a, "games", "") is var gm && gm.Contains(":")) Games.Begin(view, gm);      // games=28:20,17|27:9,8: such decorations stand there and children play on each of them all the time (step U1023)
        if (Opt(a, "loads", "") is var hauls && hauls.Contains(",")) Loads.Begin(view, hauls);      // loads=20,17: a row of residents, each with another load on the back
        if (Opt(a, "reach", "") != "") Plot.Reach(view, Opt(a, "reach", ""));      // who can walk where (step U1175)
        if (Opt(a, "plot", "") != "") { Plot.Print(view.Land, Opt(a, "plot", "")); Sorts.Print(view.GetComponent<FloraView>()); }      // Plot.cs
        if (Opt(a, "wade", "") != "") Wade.Begin(view);
        if (Opt(a, "feet", "") == "2") Feet.BeginWet(view.Land); else if (Opt(a, "feet", "") != "") Feet.Begin(view.Land); if (Opt(a, "hid", "") != "") Hid.Begin(view); if (Opt(a, "huddle", "") != "") Huddle.Begin(Opt(a, "huddle", "") == "2");
        if (Opt(a, "close", "") != "") Close(); if (Opt(a, "busy", "") is var bz && bz != "") Busy.Begin(view, bz);
        bool told = Opt(a, "tidings", "") != "";   // tidings=1: the messages, and whether a touch on them shows something and where
        // moves=N: every N seconds of the game some building goes to another place near it (step U847)
        int every = (int)(Num(Opt(a, "moves", "0")) / dt), moved = 0, begun = 0, off = 0; var dice = new System.Random(7);
        if (Opt(a, "field", "") is var fd && fd != "") Acre.Begin(view, rig, fd);
        for (int k = 0; k < n; k++)
        {
            if (k % 5 == 0) Acre.Look(); if (every > 0 && k % every == every - 1)
            {
                // and every third time a site is begun or one is called off (step U850)
                if (k / every % 3 == 2) { var site = view.Sites.List.Find(Construction.CanCancel); if (site != null && dice.Next(2) == 0) { if (view.Sites.Cancel(site)) off++; } else { var st = view.Sites.Stock; st.Wood = Math.Max(st.Wood, 60); st.Stone = Math.Max(st.Stone, 60); st.Planks = Math.Max(st.Planks, 60); var kinds = Construction.Kinds.Keys.Where(q => view.Sites.LockReason(q) == "").ToList(); if (kinds.Count > 0) { string q = kinds[dice.Next(kinds.Count)]; if (view.Sites.SuggestSpot(q, out int si, out int sj) && view.Sites.Place(si, sj, q) != null) begun++; } } }
                var may = view.Sites.List.FindAll(b => Construction.MoveRefusal(b) == ""); if (may.Count > 0) { var b = may[dice.Next(may.Count)]; for (int q = 0; q < 200; q++) { int i = b.I + dice.Next(-9, 10), j = b.J + dice.Next(-9, 10); if (view.Land.Inb(i, j) && view.Land.Inb(i + 1, j + 1) && view.Sites.MoveCheck(b, i, j) == "") { if (view.Sites.Move(b, i, j) != null) moved++; break; } } }
            }
            if (tour.Count > 0 && !(Wanted(view, Opt(a, "catch", ""))?.St != "off" && Opt(a, "catch", "") != "")) { var q = tour[k / stay % tour.Count]; rig.tx = q.i; rig.tz = q.j; }
            Wade.Look(dt);
            if (Catch(view, rig, Opt(a, "catch", ""), k)) { n = k + 1; break; }
            if (Opt(a, "blow", "") is string blown && blown.Contains(",") && k % 24 == 0) { double blowX = Num(blown.Split(',')[0]), blowZ = Num(blown.Split(',')[1]); view.Bubbles.Blow(blowX, view.Land.StandY(blowX, blowZ) + .3, blowZ); }      // blow=X,Z: soap bubbles there
            if (Sit(view, rig, Opt(a, "sit", ""), k)) { n = k + 1; break; }
            if (Who(view, rig, Opt(a, "who", ""))) { n = k + 1; break; }
            Smithing(view, Opt(a, "smith", ""));
            if (Ringed(rig, Opt(a, "ring", ""), dt) || Seen(view, rig, Opt(a, "see", ""), dt) || k * dt >= Num(Opt(a, "from", "0")) && When(view, Opt(a, "when", ""), dt) && Drawn(rig, Opt(a, "mesh", ""), dt)) { n = k + 1; break; }
            if (Opt(a, "until", "") is var un && un != "" && GUI.Out.Any(q => q.text != null && q.text.Contains(un))) { for (int e = 0; e < 8; e++) Step(dt); n = k + 1; break; }   // until=WORDS: stops when the interface says them
            if (row) Row(view, rig); Rec.Keep = k == n - 1; double ms = Step(dt); if (told) Told(view, rig); sum += ms; if (ms > max) max = ms; if (ms > 8) { slow++; worst.Add((ms, Time.time)); } if (k % 50 == 0) Oks(view); if (seen) Starts(view); if (Grip.On && k % 2 == 0) Grip.Look(view); if (ways) Walks(view); if (crowd != "") { Crowd(view); if (k % 10 == 0) Groups(view, k % (int)(60 / dt) == 0); } foreach (var q in view.Scenes) if (q.St != "off") { string qn = q.GetType().Name; ran.Add(qn); busy.TryGetValue(qn + ":" + q.St, out int bn); busy[qn + ":" + q.St] = bn + 1; } calls += Rec.Calls; tris += Rec.Tris; foreach (var h in view.Kids.List) if (h.St == "play" && (!kidT0.TryGetValue(h, out double h0) || h0 != h.T0)) { kidT0[h] = h.T0; plays.TryGetValue(h.Pk, out int hn); plays[h.Pk] = hn + 1; }
        }
        if (allocs != null) { allocs.On = false; allocs.Show(n); } if (Grip.On) Grip.Show(); if (Feet.On) Feet.ShowBoth(); if (Hid.On) Hid.Show(); if (Busy.On) Busy.Show(); if (Opt(a, "places", "") != "") Feet.Places(view); foreach (var spot in Opt(a, "near", "").Split(';')) if (spot.Contains(",")) Near(view.Land, (int)Num(spot.Split(',')[0]), (int)Num(spot.Split(',')[1]));
        if (told) { foreach (var q in tidings) Console.WriteLine($"told: {q.Value.how} «{q.Key}» {q.Value.where}"); Console.WriteLine("messages: " + string.Join(", ", tidings.Values.GroupBy(q => q.how).Select(g => g.Key + " " + g.Count()))); }
        if (GUI.Mem != null) foreach (var q in GUI.Mem.OrderByDescending(q => q.Value).Take(25)) Console.WriteLine($"gui {q.Value / 1024.0 / n:0.00} KB a frame before «{q.Key.Replace("\n", "/")}»");
        if (Opt(a, "swipe", "") is var sw0 && sw0 != "")   // swipe=x0,y0,x1,y1[,seconds]: a finger drawn over the picture and lifted: where the camera goes
        {
            var q = sw0.Split(',').Select(Num).ToArray(); double over = q.Length > 4 ? q[4] : .2; int m = Math.Max(2, (int)(over / dt)); float x0 = rig.tx, z0 = rig.tz;
            for (int k = 0; k <= m; k++) { float x = (float)(q[0] + (q[2] - q[0]) * k / m), y = Screen.height - (float)(q[1] + (q[3] - q[1]) * k / m); Input.Put((x, y, k == 0 ? TouchPhase.Began : k == m ? TouchPhase.Ended : TouchPhase.Moved)); Step(dt); }
            Input.Put(); Console.Write($"swipe: from {x0:0.0}, {z0:0.0}; lifted at {rig.tx:0.0}, {rig.tz:0.0};"); for (double t = 0; t < 2; t += dt) { Step(dt); if ((int)(t / .25) != (int)((t + dt) / .25)) Console.Write($" {rig.tx:0.0}, {rig.tz:0.0};"); } Console.WriteLine();
        }
        if (crowd != "") Console.WriteLine($"groups: one who stands about is in a group of {gSum / Math.Max(1, gN):0.0} on average, {gMost} at most; {view.Meets.Met} talks");
        if (crowd != "") Console.WriteLine($"crowd: {cPairs / (double)cFrames:0.000} pairs closer than .15 a frame, {cClose / (double)cFrames:0.000} closer than .08; aside {cSum / cFrames / Math.Max(1, view.Folk.People.Count):0.0000} on average, {cMost:0.000} at most, the longest step {cStep:0.000}; {string.Join(", ", cWho.OrderByDescending(q => q.Value).Take(8).Select(q => q.Key + " " + q.Value))}");
        if (Opt(a, "kids", "") != "") Console.WriteLine("children: " + string.Join(" ", view.Kids.List.Select(h => $"{h.St}/{h.Next} ok={h.Ok} home={(h.B == null ? "-" : h.B.I + "," + h.B.J)} at {h.X:0.0},{h.Z:0.0} wait {h.Wait:0.0} pk {h.Pk};")) + $" eve {view.Kids.Eve?.Invoke():0.00} fest {view.Folk.FestT:0.0} rain {view.Weather.RainNow()}");
        if (thinned.Count > 0) Console.WriteLine("thinned: " + string.Join(", ", thinned.OrderByDescending(q => q.Value).Select(q => q.Key.Replace("Building ", "") + " " + q.Value)));
        foreach (var q in close.OrderByDescending(q => q.Value.n).Take(Opt(a, "mesh", "") == "all" ? 100000 : 60)) Console.WriteLine($"close: {q.Key} {q.Value.n} draws, {q.Value.big:0.00} of the picture's height, at {q.Value.near:0.00} of the way");
        if (rings.Count > 0) Console.WriteLine("rings: " + string.Join(", ", rings.OrderByDescending(q => q.Value).Select(q => q.Key + " " + q.Value)));
        if (Opt(a, "zones", "") != "") Zones(view);
        if (Opt(a, "ever", "") != "")   // ever=1: the entries of the notebook that were neither seen nor drawn anywhere on the open lands in the whole run
        {
            var bk = view.Notebook; var last = (double[])typeof(Notebook).GetField("spotT", ALL).GetValue(bk); var not = Enumerable.Range(0, bk.List.Length).Where(k => bk.When[k] < 0 && last[k] < 0).ToList(); Console.WriteLine($"never there ({not.Count}): " + string.Join(", ", not.Select(k => bk.List[k].k + " " + bk.List[k].n)));
        }
        foreach (var kind in Opt(a, "where", "").Split(',')) if (kind != "") Console.WriteLine($"where {kind}: " + string.Join("; ", view.Sites.List.Where(b => b.T == kind).Select(b => $"{b.I},{b.J}{(b.Done ? "" : " not done")}")));   // where=farm,school: where these buildings stand
        if (Opt(a, "panes", "") != "")   // panes=1: how many windows of each kind of building light up in the evening, and its lanterns (step U998)
        {
            var sv = UnityEngine.Object.FindFirstObjectByType<SiteView>(); var lit = new List<Quayside.Light>(); sv.Lanterns(lit);
            foreach (var g in view.Sites.List.Where(b => b.Done && !b.Ruin).GroupBy(b => b.T + (b.Lvl > 1 ? b.Lvl.ToString() : "") + (string.IsNullOrEmpty(b.Style) ? "" : " " + b.Style)).OrderBy(g => g.Key)) Console.WriteLine($"panes: {g.Key} {string.Join(" ", g.Select(b => $"{sv.Panes(b)?.Count ?? 0}{(sv.Lamps(b) ? "*" : "")}/{lit.Count(l => Math.Abs(l.X - b.I - .5) < 2.2 && Math.Abs(l.Z - b.J - .5) < 2.2)}"))}");
        }
        if (Opt(a, "inits", "") != "")   // inits=1: the animals of LandView that found no place on this island, and those whose search goes on in every frame
            foreach (var q in typeof(LandView).GetProperties(ALL).Where(q => q.GetIndexParameters().Length == 0)) { object o; try { o = q.GetValue(view); } catch { continue; } var f = o?.GetType().GetField("Init", ALL); if (f != null && f.FieldType == typeof(bool) && !(bool)f.GetValue(o)) Console.WriteLine("no place: " + q.Name); }
        if (Opt(a, "pics", "") != "")   // pics=1: the decorations of the catalogue with their meshes: name, triangles, size
        {
            var dv = UnityEngine.Object.FindFirstObjectByType<DecorView>(); var pm = typeof(DecorView).GetMethod("Picture", ALL);
            foreach (var d in view.Decor.Set.kinds) { var (m, mt) = ((Mesh, Material))pm.Invoke(dv, new object[] { d.k }); Console.WriteLine($"{d.k} {d.t} «{d.name}»{(d.rare ? " rare" : "")}: {(m == null ? "no picture" : m.triangles.Length / 3 + " triangles, " + m.bounds.size)}"); }
        }
        if (Opt(a, "now", "") is var nw && nw != "")   // now=N: the notebook's «Показать» pressed N times: whether the thing is noted then
        {
            var bk = view.Notebook; var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); int ok = 0, of = 0;
            for (int k = 0; k < Num(nw); k++)
            {
                for (float t = 0; t < 8; t += dt) Step(dt); bk.Offer(true); if (bk.Offers.Count == 0) { Console.WriteLine("nothing to offer"); continue; }
                int e = bk.Offers[k % bk.Offers.Count]; bk.Place(e, out double px, out double py, out double pz); typeof(EarthTool).GetMethod("GoSee", ALL).Invoke(tool, new object[] { bk, e }); float w = 0; for (; w < 5 && bk.When[e] < 0; w += dt) Step(dt);
                of++; if (bk.When[e] >= 0) ok++; Console.WriteLine($"{bk.List[e].k} {bk.List[e].n} at {px:0.0}, {py:0.0}, {pz:0.0}: {(bk.When[e] >= 0 ? $"noted after {w:0.0} s" : "NOT noted")}; offered {string.Join(", ", bk.Offers.Select(q => bk.List[q].k))}");
            }
            Console.WriteLine($"noted {ok} of {of}");
        }
        if (Opt(a, "walks", "") != "") Console.WriteLine($"walks: {view.Walks.Walks}; walking {view.Folk.People.Count(f => f.State == "walk" && f.Next == HomeWalks.NEXT)}; within 12 of the view {view.Folk.People.Count(f => Math.Abs(f.X - rig.tx) < 12 && Math.Abs(f.Z - rig.tz) < 12)}; at home (4) {view.Folk.People.Count(f => view.Walks.Home(f) is Building h && Math.Abs(h.I + 1 - f.X) < 4 && Math.Abs(h.J + 1 - f.Z) < 4)}; homes: {string.Join(" ", view.Folk.People.Select(view.Walks.Home).GroupBy(h => h == null ? "-" : h.I + "," + h.J).Select(g => g.Key + "x" + g.Count()))}; houses {string.Join(" ", view.Sites.List.Where(b => b.T == "house").Select(b => b.I + "," + b.J + (b.Done ? "" : "!") + "L" + b.Lvl))}");
        if (Opt(a, "kids", "") != "") Console.WriteLine($"children's games: {plays.Values.Sum()} times, {plays.Count} kinds: " + string.Join("; ", plays.OrderByDescending(p => p.Value).Select(p => $"{(Doings.PLAY.TryGetValue(p.Key, out var pw) ? pw : "")} ({p.Key}) {p.Value}")));
        if (Opt(a, "rehearse", "") != "")   // rehearse=1: the steps with which the real game tries itself out (Runtime/RehearsalPanel)
        {
            int steps = 0; var names = new List<string>(); foreach (var t in UnityEngine.Object.FindFirstObjectByType<EarthTool>().Rehearsal()) { steps++; names.Add(t.Name); try { t.Do(); } catch (Exception e) { Console.WriteLine("EXCEPTION in " + t.Name + ": " + e); } int was = Engine.Errors.Count + UnityEngine.Debug.Bad.Count; for (int fr = 0; fr < t.Frames; fr++) { Step(.1f); if (t.Until != null && fr > 10 && t.Until()) break; } int now = Engine.Errors.Count + UnityEngine.Debug.Bad.Count; if (now > was) Console.WriteLine("mistakes in " + t.Name + ": " + (now - was)); if (t.Name == Opt(a, "rehearse", "")) break; }
            if (SoundView.Now != null) Console.WriteLine(SoundView.Now.Heard()); Console.WriteLine("rehearsed: " + steps + " steps"); if (Opt(a, "rehearse", "") == "2") Console.WriteLine("steps: " + string.Join(" ", names));
        }
        if (Opt(a, "sheet", "") is string sh && sh != "")   // a sheet opened as its building does: trade (the market), ship (with a cargo)
        {
            var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); if (sh == "ship") { view.Ship.St = "dock"; view.Ship.Off ??= view.Ship.MakeOffer(); }
            if (sh == "trade") typeof(EarthTool).GetField("selB", ALL).SetValue(tool, view.Sites.List.Find(b => b.T == "market" && b.Done)); if (sh == "finale") { typeof(EarthTool).GetMethod("OpenFinale", ALL).Invoke(tool, new object[] { true }); var shown = typeof(EarthTool).GetField("finaleShown", ALL); for (int k = 0; k < 900 && !(bool)shown.GetValue(tool); k++) { Rec.Keep = true; Step(dt); System.Threading.Thread.Sleep(2); } for (int k = 0; k < 40; k++) { Rec.Keep = true; Step(dt); } } else typeof(EarthTool).GetField(sh + "Open", ALL).SetValue(tool, true); for (int k = 0; k < 6; k++) { Rec.Keep = true; Step(dt); }
        }
        if (Opt(a, "works", "") != "")      // works=1 (step U914): what Core/Worksite makes of every building
        {
            var sv = UnityEngine.Object.FindAnyObjectByType<SiteView>(); var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var models = (Dictionary<string, Mesh>)typeof(SiteView).GetField("meshes", F).GetValue(sv); var ask = typeof(SiteView).GetMethod("WorkOf", F); var model = typeof(SiteView).GetMethods(F).First(m => m.Name == "Model" && m.GetParameters().Length == 1);
            foreach (var kind in models.Keys.Where(k => k.StartsWith("bld_")).OrderBy(k => k).ToArray()) { var m = (Mesh)model.Invoke(sv, new object[] { kind }); var clock = Stopwatch.StartNew(); var w = (Worksite)ask.Invoke(sv, new object[] { m, kind.Substring(4).TrimEnd('2') }).GetType().GetField("Item1").GetValue(ask.Invoke(sv, new object[] { m, kind.Substring(4).TrimEnd('2') })); Console.WriteLine(w == null ? kind + ": unreadable" : $"{kind,-24} high {w.High:0.00} x {w.X0:0.00}..{w.X1:0.00} z {w.Z0:0.00}..{w.Z1:0.00} floors {w.Floors} " + (w.Walled ? $"walls {w.Wx0:0.00}..{w.Wx1:0.00} {w.Wz0:0.00}..{w.Wz1:0.00} floor {w.Floor:0.00} eaves {w.Eaves:0.00}" : "no walls") + (w.Turned != 0 ? $" turned {w.Turned * 57.3:0}" : "") + $" {clock.ElapsedMilliseconds} ms, {m.triangles.Length / 3} triangles"); }
            return;
        }
        if (Opt(a, "sites", "") is string laid && laid != "")      // sites=P,P,… (step U914): the finished buildings nearest to the camera are being built and stand at these parts of their work; sites=KIND:P,KIND:P only such ones
        {
            var had = new HashSet<Building>(); foreach (var part in laid.Split(','))
            {
                var q = part.Split(':'); double p = Num(q[q.Length - 1]); var b = view.Sites.List.Skip(1).Where(x => x.Done && !x.Ruin && !had.Contains(x) && (q.Length == 1 || x.T == q[0] || Construction.Kinds.TryGetValue(x.T, out var kd) && x.T + x.Style == q[0])).OrderBy(x => Math.Pow(x.I + 1 - rig.tx, 2) + Math.Pow(x.J + 1 - Math.Abs(rig.tz), 2)).FirstOrDefault(); if (b == null) { Console.WriteLine("no building for " + part); continue; }
                had.Add(b); b.Done = false; b.BuildSince = 0; b.Prog = p; b.Nb = 0; Console.WriteLine($"site {b.T}{b.Style} at {b.I},{b.J}: {p}"); if (Opt(a, "crew", "") == "") continue;      // crew=SECONDS (step U915): somebody works at each of them, for so long
                var who = view.Folk.People.FirstOrDefault(x => x.Role == null && !x.Rest && !x.Seek && x.JobKind == null && x.State != "work"); int stand = -1; view.Sites.Ring(b.T, b.I, b.J, c => { if (view.Land.Bld[c] != 0 || view.Land.Obj[c] != 0 || view.Land.Heights[c] != view.Land.Heights[view.Land.Idx(b.I, b.J)]) return false; stand = c; return true; });
                if (who == null || stand < 0) { Console.WriteLine($"nobody for it ({who != null}, {stand})"); continue; } who.X = stand % view.Land.W + .5; who.Z = stand / view.Land.W + .5; who.Path = null; who.State = "work"; who.JobKind = "build"; who.JobB = b; who.Shift = 0; b.Nb = 1; Console.WriteLine("builder at " + stand % view.Land.W + "," + stand / view.Land.W);
            }
            view.Sites.Version++; for (double left = Num(Opt(a, "crew", "3")); left > 0; left -= .1) { Step(.1f); if (Opt(a, "crew", "") != "" && (int)(left / 2) != (int)((left - .1) / 2)) foreach (var f in view.Folk.People) if (f.Builds != 0) Console.WriteLine($"  {left:0}: {view.Folk.People.IndexOf(f)} at {f.X + f.DX:0.00},{f.Z + f.DZ:0.00} up {f.DY + f.Y - view.Land.StandY(f.X, f.Z):0.00} {(f.Builds == 2 ? "knocks" : "")}"); }
        }
        if (Opt(a, "rooms", "") != "") { if (Opt(a, "rooms", "") == "2") Rooms.Hits = Console.WriteLine; var sv = view.GetComponent<SiteView>(); foreach (var b in view.Sites.List) if (sv.RoomOf(b) is { } r) Console.WriteLine($"room {b.I},{b.J} {r.Model} turn {r.Turn:0.00} u {r.U0:0.000}..{r.U1:0.000} w {r.W0:0.000}..{r.W1:0.000} floor {r.Floor:0.000} windows " + string.Join(" ", r.Windows.ConvertAll(q => $"[{q[0]} {q[1]:0.00} {q[2]:0.00} {q[3]:0.00}x{q[4]:0.00}]"))); }      // rooms=1 (step U1187): the rooms of the houses as measured
        if (Opt(a, "among", "") != "") { Among.Walls = Opt(a, "walls", "") == "1"; Among.Thorns = Opt(a, "thorns", "") == "1"; Among.Stones = Opt(a, "stones", "") == "1"; Among.Plants = Opt(a, "plants", "") == "1"; } if (Opt(a, "among", "") != "") Among.Watch(view, (float)Num(Opt(a, "among", "120")), d => Step(d));
        if (Opt(a, "bury", "") == "panes") Bury.Panes(view, d => Step(d)); else if (Opt(a, "bury", "") == "plants") Bury.Plants(view, d => Step(d)); else if (Opt(a, "bury", "") == "walls") Bury.Walls(view, d => Step(d)); else if (Opt(a, "bury", "") != "") Bury.Tell(view, d => Step(d), Opt(a, "bury", "") == "houses");      // how decorations stand on uneven ground (Bury.cs)
        if (Opt(a, "leaves", "") != "") Leaves.Tell(view, d => Step(d), Opt(a, "leaves", ""), rig.tx, rig.tz);      // Leaves.cs
        if (Opt(a, "tarns", "") != "") Tarns.Watch(view, rig, (float)Num(Opt(a, "tarns", "40")), (int)Num(Opt(a, "only", "0")), Opt(a, "brine", "") == "1", d => Step(d));      // Tarns.cs
        if (Opt(a, "dwellers", "") != "") Dwellers.Watch(view, rig, (float)Num(Opt(a, "dwellers", "20")), (int)Num(Opt(a, "only", "0")), d => Step(d));      // Dwellers.cs
        if (Opt(a, "climes", "") != "") Climes.Watch(view, rig, (float)Num(Opt(a, "climes", "20")), (int)Num(Opt(a, "only", "0")), d => Step(d));      // Climes.cs
        if (Opt(a, "rocks", "") != "") Rocks.Tell(view);
        if (Opt(a, "hills", "") != "")      // hills=1 (step U1169): the hilltops where the wolf may howl, and how many places of the map it finds one from
        {
            var w = view.HillWolf; var L = view.Land; var beside = typeof(HillWolf).GetMethod("NearB", ALL); var tops = new List<int>(); int low = 0, close = 0; for (int c = 0; c < L.W * L.H; c++) { int i = c % L.W, j = c / L.W, h = L.Heights[c]; if (h < 2 || L.Obj[c] != 0 || L.Bld[c] != 0 || L.Path[c] != 0 || L.StairCell[c] != 0 || L.BridgeAt[c] != 0 || view.Lands.Hidden(c)) continue; bool top = true; for (int y = j - 1; y <= j + 1; y++) for (int x = i - 1; x <= i + 1; x++) if (L.Inb(x, y) && L.Heights[L.Idx(x, y)] > h) top = false; if (!top) continue; if ((bool)beside.Invoke(w, new object[] { c })) { close++; continue; } if (!w.Hill(i, j)) { low++; continue; } tops.Add(c); }
            int seen = 0, asked = 0; for (int j = 4; j < L.H; j += 4) for (int i = 4; i < L.W; i += 4) { asked++; if (tops.Any(c => Math.Sqrt(Math.Pow(c % L.W + .5 - i, 2) + Math.Pow(c / L.W + .5 - j, 2)) is >= 8 and <= 20)) seen++; }
            Console.WriteLine($"hills: {tops.Count}, near houses {close}, low or wet {low}; from {seen} of {asked} places; " + string.Join(" ", tops.Take(60).Select(c => $"{c % L.W},{c / L.W}:{L.Heights[c]}")));
        }
        if (Opt(a, "sunk", "") != "") Sunk.Watch(view, (float)Num(Opt(a, "sunk", "300")), d => Step(d)); if (Opt(a, "trample", "") != "") Trample.Watch(view, (float)Num(Opt(a, "trample", "120")), d => Step(d));
        if (Opt(a, "beasts", "") != "") Beasts(view, rig, (float)Num(Opt(a, "beasts", "4")), (int)Num(Opt(a, "many", "40")), Opt(a, "shot", "") != "", Opt(a, "only", ""));      // beasts=SECONDS [many=N] (step U877): the same beside up to N animals, the nearest first; with shot=… the picture is beside the last one; only=KEY,KEY: these, waited for up to two minutes
        MANY = (int)Num(Opt(a, "many", "20")); if (Opt(a, "each", "") != "") WALKS = (float)Num(Opt(a, "each", ""));
        if (Opt(a, "stare", "") is var st0 && st0 != "")      // stare=DISTANCE[,UP[,TURN]]: with mesh= or see=, the picture is taken from this near, UP over the thing, TURN radians round it (step U1009)
        {
            var q = st0.Split(',').Select(Num).ToArray(); var at = drawnAt != null ? new Vector3(drawnAt[0], drawnAt[1], drawnAt[2]) : caughtAt != null ? LandView.ToWorld(caughtAt[0], view.Land.StandY(caughtAt[0], caughtAt[1]) + .3, caughtAt[1]) : LandView.ToWorld(rig.tx, view.Land.StandY(rig.tx, rig.tz) + .3, rig.tz); double way = rig.yaw + (q.Length > 2 ? q[2] : 0); rig.enabled = false; var lens = Camera.main; float x = at.x + (float)(q[0] * Math.Sin(way)), z = at.z - (float)(q[0] * Math.Cos(way));
            lens.fieldOfView = 40; lens.nearClipPlane = .05f; Draws.Ground = null; void Look() { lens.transform.position = new Vector3(x, at.y + (float)(q.Length > 1 ? q[1] : .2), z); lens.transform.LookAt(at); } Look(); Step(dt); Look();
            if (Opt(a, "chase", "") != "" && drawnAt != null) { drawnFor = 0; for (double left = Num(Opt(a, "chase", "0")); left >= 0; left -= dt) { var was = at; Step(dt); at = new Vector3(drawnAt[0], drawnAt[1], drawnAt[2]); if (left < dt) at += at - was; x += at.x - was.x; z += at.z - was.z; Look(); } drawnFor = 2; }      // chase=SECONDS (step U1168): goes along with a thing that moves for so long
            Rec.Keep = true; Step(dt); Rec.Keep = false;
        }
        if (Opt(a, "shot", "") is string to && to != "") { foreach (var word in Opt(a, "tap", "").Split(';', StringSplitOptions.RemoveEmptyEntries)) { soon = (float)Num(Opt(a, "soon", "0")); Tap(word, dt); } if (Opt(a, "gaze", "") is var gz && gz != "") { var g = gz.Split(',').Select(Num).ToArray(); rig.enabled = false; Camera.main.transform.rotation = Quaternion.Euler((float)-g[1], (float)g[0], 0); Step(dt); }      // gaze=DEGREES,UP (step U1168): with a tap that begins a walk, the camera of the walk looks there, 0 is the north
            if (pushes.Count > 0) Console.WriteLine("pushes: " + string.Join(" ", pushes)); if (GUIUtility.systemCopyBuffer.Length is > 0 and < 3000) Console.WriteLine("copied: " + GUIUtility.systemCopyBuffer); Rec.Keep = true; Step(soon > 0 ? .001f : dt); What(Opt(a, "what", "")); if (Opt(a, "herds", "") != "") { foreach (var q in typeof(LandView).GetProperties(ALL)) if (q.GetValue(view) is object o && new[] { "BodyAt", "HogAt", "BodyM", "B" }.Select(f => o.GetType().GetField(f, ALL)).FirstOrDefault(f => f != null)?.GetValue(o) is object held && (held is double[] one ? new[] { one } : held as double[][]) is double[][] at && at.Length > 0 && at[0]?.Length > 2 && (o.GetType().GetField("Shown", ALL)?.GetValue(o) ?? o.GetType().GetField("BodyShown", ALL)?.GetValue(o) ?? o.GetType().GetProperty("Shown", ALL)?.GetValue(o)) is true) Console.WriteLine($"beast: {q.Name} {at[0][at[0].Length == 16 ? 12 : 0]:F1},{at[0][at[0].Length == 16 ? 14 : 2]:F1}"); foreach (var h in view.Flock.List) { view.Flock.Pose(h, out double hx, out double hy, out double hz); Console.WriteLine($"herd: sheep {h.Ok} {hx:F1},{hz:F1}"); } foreach (var h in view.DeerHerd.List) { view.DeerHerd.Pose(h, out double hx, out double hy, out double hz); Console.WriteLine($"herd: deer {h.Ok} {hx:F1},{hz:F1}"); } for (int k = 0; k < view.Dogs.Shown; k++) Console.WriteLine($"herd: dog {view.Dogs.At[k][0]:F1},{view.Dogs.At[k][2]:F1}"); foreach (var h in view.Cats.List) { view.Cats.Pose(h, out double hx, out double hy, out double hz); Console.WriteLine($"herd: cat {hx:F1},{hz:F1}"); } foreach (var h in view.Hares.List) { view.Hares.Pose(h, out double hx, out double hy, out double hz); Console.WriteLine($"herd: hare {hx:F1},{hz:F1}"); } if (view.Hens != null) foreach (var o in view.Hens.List) if (o.B != null && o.Ok) Console.WriteLine($"herd: hen {o.X:F1},{o.Z:F1}"); if (view.Turkeys != null) foreach (var o in view.Turkeys.List) if (o.B != null && o.Ok) Console.WriteLine($"herd: turkey {o.X:F1},{o.Z:F1} fan {o.Fan:F1}"); if (view.Roosters != null) foreach (var o in view.Roosters.List) if (o.B != null && o.Ok) Console.WriteLine($"herd: rooster {o.X:F1},{o.Z:F1}"); if (view.Ducks != null) foreach (var o in view.Ducks.List) if (o.Ok) Console.WriteLine($"herd: duck {o.X:F1},{o.Z:F1}"); if (view.Zebras.Shown) for (int k = 0; k < view.Zebras.NShown; k++) Console.WriteLine($"herd: zebra {view.Zebras.ZebraAt[k][0]:F1},{view.Zebras.ZebraAt[k][2]:F1}"); if (view.Impalas.Shown) foreach (var o in view.Impalas.BodyAt) Console.WriteLine($"herd: impala {o[0]:F1},{o[2]:F1}"); if (view.Gazelles.Shown) for (int k = 0; k < view.Gazelles.NBody; k++) Console.WriteLine($"herd: gazelle {view.Gazelles.BodyAt[k][0]:F1},{view.Gazelles.BodyAt[k][2]:F1}"); if (view.Roe.Shown) Console.WriteLine($"herd: roe {view.Roe.BodyAt(0)[0]:F1},{view.Roe.BodyAt(0)[2]:F1}"); Console.WriteLine($"herd: fox {view.Fox.Shown} {view.Fox.X:F1},{view.Fox.Z:F1}"); for (int k = 0; k < view.Cows.Shown; k++) Console.WriteLine($"herd: cow {view.Cows.At[k][0]:F1},{view.Cows.At[k][2]:F1}"); } if (Opt(a, "breakers", "") != "") { var B = view.Breakers; var q = B.Pos; for (int k = 0; k < q.Count; k += 3) { double g = view.Land.Below(q[k], q[k + 2]); if (q[k + 1] < g - .002) Console.WriteLine($"under: {k / 3} at {q[k]:F3},{q[k + 2]:F3} strip {q[k + 1]:F3} ground {g:F3} row {k / 3 % 4}"); } } if (Opt(a, "who_walks", "") != "") foreach (var g in Gaits.known) foreach (var w in g.Value.all) if (w.Reach > .01) Console.WriteLine($"walks: {g.Key.name} at {w.X:F2},{-w.Z:F2} turn {w.Turn:F2} reach {w.Reach:F3}"); Shot.Write(to); return; }
        Console.WriteLine($"{n} frames: mean {sum / n:f2} ms, max {max:f1}, over 8 ms: {slow}; a frame {calls / (double)n:f0} calls, {tris / n} triangles; last: {Rec.Calls} calls, {Rec.Instances} instances; {view.Folk.People.Count} residents, {view.Sites.List.Count} buildings, collections {GC.CollectionCount(0) - g0}; coarse copies {Distant.Spent.TotalMilliseconds:f0} ms for {Distant.Made} models");
        foreach (var l in Engine.Lives.OrderByDescending(l => l.ms + l.lateMs + l.guiMs).Take(12)) Console.WriteLine($"{l.b.GetType().Name,-16} update {l.ms / n:f3} late {l.lateMs / n:f3} gui {l.guiMs / n:f3} max {l.max:f1} ms, {l.bytes / (double)n / 1024:f1} KB a frame{(l.heavy > 0 ? $", over 16 KB in {l.heavy} of {n}" : "")}");
        if (Opt(a, "strolls", "") != "") { Strolls(view, rig, (float)Num(Opt(a, "strolls", "20"))); }      // strolls=SECONDS (step U875): a walk of so long beside each of twenty residents: how far, how high the camera is, how fast it goes and turns, how often something is in its way
        if (Wade.On) Wade.Tell();
        if (Huddle.On) Huddle.Tell();
        if (Opt(a, "crowds", "") != "")      // crowds=1 (step U861): how many idle residents share a cell, and stand among the flowers of a decoration
        {
            var idle = view.Folk.People.Where(f => f.State == "idle" && !f.Rest && f.SitY == 0).ToList(); var cells = idle.GroupBy(f => view.Folk.CellOf(f)).ToList();
            Console.WriteLine($"crowds: {idle.Count} idle of {view.Folk.People.Count}, on {cells.Count} cells, most together {(cells.Count == 0 ? 0 : cells.Max(g => g.Count()))}, three or more: {cells.Where(g => g.Count() > 2).Sum(g => g.Count())}, on decorations: {cells.Where(g => view.Land.Obj[g.Key] >= 10).Sum(g => g.Count())}");
            foreach (var g in cells.Where(g => g.Count() > 2).OrderByDescending(g => g.Count()).Take(6)) Console.WriteLine($"  {g.Count()} at {g.Key % view.Land.W},{g.Key / view.Land.W} (thing {view.Land.Obj[g.Key]}): " + string.Join("; ", g.Take(6).Select(f => $"waits {f.Wait:f1} {f.Next} {f.Stroll} {(f.Role != null ? "works at " + f.Role.T : "")} {view.Doings?.SceneOf?.Invoke(f)?.GetType().Name}")));
        }
        if (Opt(a, "crowds", "") is var cw && cw.Length > 1)      // crowds=SECONDS (step U973): who stands so long in a bush, a tree or a boulder, and how near to its middle
        {
            var ins = new Dictionary<string, (int n, double near)>(); int fr = 0, st = 0; for (float t = 0; t < float.Parse(cw); t += .1f) { Step(.1f); fr++; foreach (var f in view.Folk.People) { if (f.State == "walk" || f.Rest || f.SitY != 0 || f.Swim) continue; st++; int c = view.Folk.CellOf(f), o = view.Land.Obj[c]; if (o == 0 || o >= 10) continue; Folk.Drawn(f, out double x, out _, out double z); var i = Flora.Place(view.Land, c, 1); double d = Math.Sqrt((x - i.X) * (x - i.X) + (z - i.Z) * (z - i.Z)); if (d > (o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY ? .34 : o == Flora.T_BOULDER ? .3 : .2) * i.Scale) continue; string key = $"{(o == Flora.T_TREE ? "tree" : o == Flora.T_BOULDER ? "boulder" : o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY ? "bush" : "thing " + o)} {c % view.Land.W},{c / view.Land.W} {Folk.Name(view.Folk.People.IndexOf(f))} {f.State} {f.Role?.T} {view.Doings?.SceneOf?.Invoke(f)?.GetType().Name}"; ins.TryGetValue(key, out var was); ins[key] = (was.n + 1, was.n == 0 ? d : Math.Min(d, was.near)); } }
            Console.WriteLine($"in the plants: {ins.Values.Sum(v => v.n) / (double)fr:0.00} of {st / (double)fr:0.0} at a time"); foreach (var k in ins.OrderByDescending(k => k.Value.n).Take(24)) Console.WriteLine($"  {k.Key}: {100.0 * k.Value.n / fr:0}% of the time, {k.Value.near:0.00} from its middle");
        }
        if (Opt(a, "beds", "") is var bs && bs != "")      // beds=SECONDS (step U979): who stands in the flowers of a bed, by what they do
        {
            var ins = new Dictionary<string, (int n, string at)>(); int fr = 0, st = 0, many = 0; for (float t = 0; t < float.Parse(bs); t += .1f) { Step(.1f); fr++; foreach (var f in view.Folk.People) { if (f.State == "walk" || f.Rest || f.Swim) continue; st++; Folk.Drawn(f, out double x, out _, out double z); TerraMath.Unwarp(x, z, out double gx, out double gz); if (view.Land.Kerbs == null || view.Land.Kerbs.Up(gx, gz) < Kerbs.HIGH * .8) continue; many++; string key = $"{f.State} {view.Doings?.SceneOf?.Invoke(f)?.GetType().Name ?? f.Next}"; ins.TryGetValue(key, out var was); ins[key] = (was.n + 1, was.at ?? $"{gx:0.0},{gz:0.0}"); } }
            Console.WriteLine($"in the beds: {many / (double)fr:0.00} of {st / (double)fr:0.0} at a time"); foreach (var k in ins.OrderByDescending(k => k.Value.n).Take(30)) Console.WriteLine($"  {k.Key}: {k.Value.n / (double)fr:0.00} at a time, at {k.Value.at}");
        }
        if (Opt(a, "mesh", "") != "") foreach (var p in Rec.By.OrderByDescending(p => p.Value[2]).Take(Opt(a, "mesh", "") == "all" ? 100000 : 60)) Console.WriteLine($"  {p.Key}: {p.Value[0]} calls, {p.Value[1]} instances, {p.Value[2]} triangles");
        if (Prof.On) Prof.Show(n); if (poke) Console.WriteLine("places seen: " + placed.Count + " of " + places.Count + "; never: " + string.Join(" ", places.Keys.Where(k => !placed.ContainsKey(k))));
        Console.WriteLine($"notebook: {view.Notebook.Count} of {view.Notebook.List.Length} seen; not: " + string.Join(", ", view.Notebook.List.Where((e, k) => view.Notebook.When[k] < 0).Select(e => e.k + " " + e.n))); Console.WriteLine("scenes that ran: " + ran.Count + " of " + view.Scenes.Count + "; never: " + string.Join(" ", view.Scenes.Select(x => x.GetType().Name).Where(x => !ran.Contains(x)))); Console.WriteLine($"of {fN / oN:f0} residents free {fFree / oN:f1}, idle {fIdle / oN:f1}, with a role {fRole / oN:f1}; lawn cells within 6 of the view {lawns / oN:f1}; " + string.Join("; ", states.OrderByDescending(p => p.Value).Take(14).Select(p => $"{p.Key} {p.Value / (double)oN:f1}")));
        Rings(view); Console.WriteLine("busy, % of the time: " + string.Join("; ", busy.OrderByDescending(p => p.Value).Take(40).Select(p => $"{p.Key} {100.0 * p.Value / n:f0}")));
        if (Opt(a, "state", "") == "") foreach (var q in view.Scenes) { string sn = q.GetType().Name; if (ran.Contains(sn)) continue; var m = q.GetType().GetMethod("Start", ALL, null, new[] { typeof(bool) }, null); if (m == null) continue; okd.TryGetValue(sn, out var c); int went = 0; for (int k = 0; k < 81 && went == 0; k++) { rig.tx = homeX + (k % 9 - 4) * 4; rig.tz = homeZ + (k / 9 - 4) * 4; Step(dt); try { if ((bool)m.Invoke(q, new object[] { true })) went = k + 1; } catch (Exception e) { Console.WriteLine(sn + " start: " + (e.InnerException ?? e).Message); break; } } Console.WriteLine($"  {sn}: ok {(c == null ? -1 : 100.0 * c[1] / c[0]):f0} %, start at place {went}, cool {q.Cool:f0} {q.Why}"); }
        if (Opt(a, "map", "") is var mp && mp != "") { var q = mp.Split(',').Select(int.Parse).ToArray(); var ld = view.Land; for (int j = q[1]; j <= q[3]; j++) Console.WriteLine($"{j,4} " + string.Join("", Enumerable.Range(q[0], q[2] - q[0] + 1).Select(i => $"{ld.Heights[ld.Idx(i, j)],3}" + (view.CoralReef.Cells.Contains(ld.Idx(i, j)) ? "*" : ld.Region[ld.Idx(i, j)] == 0 ? " " : ((int)ld.Region[ld.Idx(i, j)]).ToString())))); }
        if (Opt(a, "turf", "") is var tq && tq != "") { var q = tq.Split(',').Select(int.Parse).ToArray(); var ld = view.Land; for (int j = q[1]; j <= q[3]; j++) Console.WriteLine($"{j,4} " + string.Join("", Enumerable.Range(q[0], q[2] - q[0] + 1).Select(i => { int c = ld.Idx(i, j); return ld.Bld[c] != 0 ? "H" : ld.Heights[c] < 2 ? "~" : ld.Obj[c] != 0 ? "t" : ld.Rock[c] != 0 ? "r" : ld.Green(c) ? "\"" : "."; }))); }
        if (Opt(a, "bounds", "") != "")
        {
            var gd = view.GetComponent<HeadlandGarden>(); var art = view.GetComponent<HeadlandArt>(); var bt = (Dictionary<string, List<Matrix4x4>>)typeof(HeadlandGarden).GetField("batches", ALL).GetValue(gd);
            foreach (var p in bt) if (art.Meshes.TryGetValue(p.Key, out var m)) Console.WriteLine($"garden {p.Key}: {p.Value.Count} of {m.bounds.min.x:0.00}..{m.bounds.max.x:0.00}, {m.bounds.min.y:0.00}..{m.bounds.max.y:0.00}, {m.bounds.min.z:0.00}..{m.bounds.max.z:0.00}");
            var fv = view.GetComponent<FloraView>(); var ks = (System.Collections.IDictionary)typeof(FloraView).GetField("kinds", ALL).GetValue(fv);
            foreach (System.Collections.DictionaryEntry e in ks) { var ms = (Mesh)e.Value.GetType().GetField("Mesh", ALL).GetValue(e.Value); var mm = (Matrix4x4[])e.Value.GetType().GetField("Mats", ALL).GetValue(e.Value); if (mm.Length > 0) Console.WriteLine($"flora {e.Key}: {mm.Length} of {ms.bounds.min.x:0.00}..{ms.bounds.max.x:0.00}, {ms.bounds.min.y:0.00}..{ms.bounds.max.y:0.00}"); }
        }
        if (ways) Console.WriteLine($"ways: residents {wSteps} steps, {100.0 * wIn / Math.Max(1, wSteps):0.0}% through things, {100.0 * wSlant / Math.Max(1, wSteps):0.0}% aslant, a turn each {wSteps * dt / Math.Max(1, wTurn):0.0} s; children {kSteps} steps, {100.0 * kIn / Math.Max(1, kSteps):0.0}%; thing/what for: {string.Join(" ", wKinds.OrderByDescending(p => p.Value).Take(14).Select(p => p.Key + ":" + p.Value))}");
        if (seen) Console.WriteLine($"starts: {began.Count}, hidden from the camera {began.Count(b => b.hid)}, in a plant of the garden {began.Count(b => b.pl)}: " + string.Join(" ", began.Where(b => b.hid || b.pl).GroupBy(b => b.n).Select(g => g.Key + ":" + g.Count())));
        if (Opt(a, "sight", "") is var gq && gq != "")   // sight=i0,j0,i1,j1: the cells seen from the camera's direction (. seen, # hidden, P in a plant), and what an answer costs
        {
            var q = gq.Split(',').Select(int.Parse).ToArray(); var vl = (ViewLine)typeof(LandView).GetMethod("SightNow", ALL).Invoke(view, null); var sc = view.Scenes[0]; double ux = sc.CamPX() - sc.CamX(), uy = sc.CamPY() - 1.2, uz = sc.CamPZ() - sc.CamZ(); int cells = 0; var w = Stopwatch.StartNew();
            for (int r = 0; r < 20; r++) for (int c = 0; c < view.Land.N; c++) if (view.Land.Heights[c] >= 2) { vl.Seen(c % view.Land.W + .5, c / view.Land.W + .5, .3, ux, uy, uz); cells++; }
            Console.WriteLine($"{vl.Count} things; an answer takes {w.Elapsed.TotalMilliseconds * 1000 / cells:0.0} us"); w.Restart(); for (int r = 0; r < 20; r++) { vl.Clear(); view.GetComponent<FloraView>().Into(vl); view.GetComponent<HeadlandGarden>().Into(vl); } Console.WriteLine($"put together in {w.Elapsed.TotalMilliseconds / 20:0.00} ms");
            for (int j = q[1]; j <= q[3]; j++) Console.WriteLine($"{j,4} " + string.Join("", Enumerable.Range(q[0], q[2] - q[0] + 1).Select(i => { int c = view.Land.Idx(i, j); return view.Land.Heights[c] < 2 ? "~" : view.Land.Bld[c] != 0 ? "H" : view.Land.Obj[c] != 0 ? "t" : vl.Planted(c) ? "P" : vl.Seen(i + .5, j + .5, .3, ux, uy, uz) ? "." : "#"; })));
        }
        if (Opt(a, "deep", "") is var dq && dq != "") { var q = dq.Split(',').Select(int.Parse).ToArray(); for (double z = q[1] + .25; z < q[3] + 1; z += .5) Console.WriteLine($"{z,6:0.0} " + string.Join("", Enumerable.Range(0, (q[2] - q[0] + 1) * 2).Select(k => $"{(LandShape.WATER - view.Land.SampleY(q[0] + .25 + k * .5, z)) * 100,5:0}"))); }
        foreach (var nm in Opt(a, "state", "").Split(',', StringSplitOptions.RemoveEmptyEntries)) { var pr = typeof(LandView).GetProperty(nm); var ob = pr?.GetValue(view); if (ob == null) { Console.WriteLine(nm + ": none"); continue; } Console.WriteLine(nm + ": " + string.Join(" ", ob.GetType().GetFields(ALL).Where(f => f.FieldType == typeof(bool) || f.FieldType == typeof(int) || f.FieldType == typeof(double) || f.FieldType == typeof(string) || f.FieldType == typeof(int[])).Where(f => !f.IsLiteral && !f.IsStatic).Select(f => f.Name + "=" + (f.GetValue(ob) is double dv ? dv.ToString("0.##") : f.GetValue(ob) is int[] ia ? string.Join(";", ia) : f.GetValue(ob)))) + string.Concat(ob.GetType().GetFields(ALL).Where(f => f.FieldType.IsClass && f.GetValue(ob) is object at && at.GetType().GetField("X", ALL)?.GetValue(at) is double && at.GetType().GetField("Z", ALL)?.GetValue(at) is double).Select(f => { var at = f.GetValue(ob); return $" {f.Name}@{at.GetType().GetField("X", ALL).GetValue(at):0.0},{at.GetType().GetField("Z", ALL).GetValue(at):0.0}"; }))); }
        if (UnityEngine.Object.FindFirstObjectByType<SoundView>() is SoundView heard && typeof(SoundView).GetField("bustle", ALL).GetValue(heard) is TerraMir.Core.Bustle near) Console.WriteLine($"heard of the work near the view: {near.Strokes} strokes, {near.Saws} of a saw, {near.Crackles} crackles, {near.Ripples} of the brook");
        if (every > 0) Console.WriteLine("moved: " + moved + ", begun: " + begun + ", called off: " + off);
        if (Opt(a, "heap", "") is string hp && hp != "") Heap.Tell((int)Num(hp));      // step U864
        if (Opt(a, "used", "") != "") Used();      // used=1 (step U876): how many of the models have been drawn at all
        if (GUI.Cuts != null) { Console.WriteLine("texts cut off: " + GUI.Cuts.Count); foreach (var q in GUI.Cuts) Console.WriteLine("cut: " + q.Key + " | " + q.Value); }
        Console.WriteLine("errors: " + Engine.Errors.Count + ", bad logs: " + UnityEngine.Debug.Bad.Count); Console.WriteLine($"thirty pictures a second for {slowly:0} s of {Time.unscaledTime:0}");
    }
    // tidings=1: of every message whether the game knew what it is about, found it, and how far that is from the middle of the picture
    static readonly Dictionary<string, (string how, string where)> tidings = new Dictionary<string, (string, string)>();
    static void Told(LandView v, CameraRig rig)
    {
        var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); object Of(string f) => typeof(EarthTool).GetField(f, ALL).GetValue(tool); string msg = (string)Of("toastMsg"); if (msg == null || Time.unscaledTime >= (float)Of("toastUntil")) return;
        bool eye = (bool)typeof(EarthTool).GetMethod("Shows", ALL).Invoke(tool, null); var at = (Vector3)Of("toastAt"); if (tidings.TryGetValue(msg, out var was) && was.how == "SHOWS") return;
        tidings[msg] = eye ? ("SHOWS", (bool)Of("toastSeen") && (int)Of("toastK") is int k ? $"{v.Notebook.List[k].n} at {at.x:0.0}, {at.y:0.0}, {at.z:0.0}, {Math.Sqrt((at.x - rig.tx) * (at.x - rig.tx) + (at.z - rig.tz) * (at.z - rig.tz)):0.0} from the middle{(v.Touch.Told < 0 ? " (its scene)" : "")}" : "") : (v.Tidings.Of(msg) >= 0 ? "not found" : (bool)Of("toastBad") ? "bad" : "nothing to show", "");
    }
    // ways=1 (ways=page: as on the page): how the residents and the children walk: the share of steps in a cell with a tree, a rock or a plant in it, the cells a way has and the turns
    static bool ways; static readonly Dictionary<string, int> wKinds = new Dictionary<string, int>(); static int wSlant, wSteps, wIn, wTurn, kSteps, kIn; static readonly Dictionary<Folk.Person, double> wRot = new Dictionary<Folk.Person, double>(); static bool[] wSolid;
    static void Walks(LandView v)
    {
        if (v.Folk.Ways != null) wSolid = v.Folk.Ways.Solid; else { wSolid ??= new bool[v.Land.N]; if (Time.frameCount % 50 == 0) v.GetComponent<HeadlandGarden>().Fill(wSolid, v.Land); }
        bool In(double x, double z) { int c = Guide.CellAt(v.Land, x, z); if (v.Land.Obj[c] == 0 && !wSolid[c] || v.Land.Bld[c] != 0) return false; double fx = x - Math.Floor(x) - .5, fz = z - Math.Floor(z) - .5; return fx * fx + fz * fz < .09; }
        foreach (var f in v.Folk.People) if (f.State == "walk") { wSteps++; if (Math.Abs(Math.IEEERemainder(f.Rot, Math.PI / 2)) > .12) wSlant++; if (In(f.X, f.Z)) { wIn++; int o = v.Land.Obj[Guide.CellAt(v.Land, f.X, f.Z)]; string wk = o + "/" + f.Next; wKinds.TryGetValue(wk, out int wn); wKinds[wk] = wn + 1; } if (wRot.TryGetValue(f, out double r) && Math.Abs(Math.IEEERemainder(r - f.Rot, 2 * Math.PI)) > .3) wTurn++; wRot[f] = f.Rot; }
        foreach (var h in v.Kids.List) if (h.St == "walk") { kSteps++; if (In(h.X, h.Z)) kIn++; }
    }
    // where the scenes start: whether the camera sees the place (seen=1; seen=page: with the page's rules only)
    static bool seen; static readonly Dictionary<ResidentScene, int> runs = new Dictionary<ResidentScene, int>(); static readonly List<(string n, bool hid, bool pl)> began = new List<(string, bool, bool)>();
    static void Starts(LandView view)
    {
        var vl = (ViewLine)typeof(LandView).GetMethod("SightNow", ALL).Invoke(view, null);
        foreach (var q in view.Scenes)
        {
            runs.TryGetValue(q, out int was); if (q.K == was) continue; runs[q] = q.K; if (q.C < 0 || q.St == "off") continue;
            if (q is SummerBonfire) continue; began.Add((q.GetType().Name, Hides(q), vl.Planted(q.C)));   // the fire counts its guests
        }
    }
    // folk=r: who is near the caught scene and what they do
    static void People(double x, double z)
    {
        var view = UnityEngine.Object.FindFirstObjectByType<LandView>();
        foreach (var f in view.Folk.People) if (Math.Abs(f.X - x) < folkNear && Math.Abs(f.Z - z) < folkNear) Console.WriteLine($"person {view.Folk.People.IndexOf(f)} at {f.X:0.00}, {f.Z:0.00}: {f.State} next={f.Next} job={f.JobKind} rest={f.Rest} scene={string.Join(",", view.Scenes.Where(q => q.F == f).Select(q => q.GetType().Name + ":" + q.St))}");
    }
    static bool Hides(ResidentScene q)
    {
        var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var vl = (ViewLine)typeof(LandView).GetMethod("SightNow", ALL).Invoke(view, null); if (q.C < 0) return false;
        double x = q.C % view.Land.W + .5, z = q.C / view.Land.W + .5; return !vl.Seen(x, z, .3, q.CamPX() - q.CamX(), q.CamPY() - 1.2, q.CamPZ() - q.CamZ());
    }
    static readonly Dictionary<Kids.Kid, double> kidT0 = new Dictionary<Kids.Kid, double>(); static readonly Dictionary<int, int> plays = new Dictionary<int, int>();
    static Dictionary<string, Action<Action<double, double, double>>> places; static readonly Dictionary<string, int> placed = new Dictionary<string, int>(); static readonly HashSet<string> bad = new HashSet<string>(); static LandView V;
    // every place of the notebook is asked once a second, seen or not
    static void Poke()
    {
        V ??= UnityEngine.Object.FindFirstObjectByType<LandView>(); places ??= (Dictionary<string, Action<Action<double, double, double>>>)typeof(NotebookView).GetMethod("Places", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { V });
        foreach (var p in places) try { p.Value((x, y, z) => { placed.TryGetValue(p.Key, out int n); placed[p.Key] = n + 1; if (double.IsNaN(x + y + z) || x < -40 || x > V.Land.W + 60 || y < -5 || y > 120 || z < -60 || z > V.Land.H + 60) if (bad.Add(p.Key)) Console.WriteLine("PLACE " + p.Key + " at " + x + ", " + y + ", " + z); }); } catch (Exception e) { if (bad.Add(p.Key)) Console.WriteLine("PLACE " + p.Key + " throws " + e.Message); }
    }
    // why the scenes that never ran do not: how often Ok() holds, and what Start(true) says now (why: the scene's Why, when it has one)
    static readonly Dictionary<string, int[]> okd = new Dictionary<string, int[]>(); static readonly BindingFlags ALL = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static double fN, fFree, fIdle, fRole, lawns, yards; static int oN; static readonly Dictionary<string, int> states = new Dictionary<string, int>();
    // the ring cells of the finished houses near the view: what rules them out
    static void Rings(LandView v)
    {
        var L = v.Land; var q0 = v.Scenes[0]; var pl = typeof(ResidentScene).GetMethod("PlCell", ALL); int tot = 0, free = 0, shore = 0, flat = 0, good = 0, path = 0, obj = 0, bld = 0, hid = 0, homes = 0;
        foreach (var b in v.Sites.List) if (b.T == "house" && b.Done)
        {
            homes++; Console.Write($"house {b.I},{b.J} h{L.Heights[L.Idx(b.I, b.J)]}: ");
            for (int j = b.J - 1; j <= b.J + 2; j++) { for (int i = b.I - 1; i <= b.I + 2; i++) { int c = L.Idx(i, j); if (!L.Inb(i, j)) continue; char ch; bool f = true; foreach (var d in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) if (L.Inb(i + d.Item1, j + d.Item2) && L.Heights[L.Idx(i + d.Item1, j + d.Item2)] != L.Heights[c]) f = false;
                if (L.Bld[c] != 0) { bld++; ch = 'B'; } else { tot++; if (v.Lands.Hidden(c)) { hid++; ch = '?'; } else if (L.Obj[c] != 0) { obj++; ch = 'o'; } else if (L.Path[c] != 0) { path++; ch = 'p'; } else if (!(bool)pl.Invoke(q0, new object[] { c })) ch = 'x'; else if (v.Folk.IsShore(c)) { shore++; ch = 's'; } else if (!f) { flat++; ch = '/'; } else { good++; ch = '.'; } } Console.Write(ch); } Console.Write(" "); }
            Console.WriteLine();
        }
        Console.WriteLine($"rings of {homes} houses: {tot} cells, hidden {hid}, things {obj}, paths {path}, shore {shore}, not flat {flat}, good {good}");
    }
    static void Oks(LandView v)
    {
        oN++; var q0 = v.Scenes[0]; var lawn = typeof(ResidentScene).GetMethod("Lawn", ALL); int ci = (int)v.Tables.CamX, cj = (int)v.Tables.CamZ; fN += v.Folk.People.Count;
        foreach (var f in v.Folk.People) { if (v.Folk.SceneFree(f)) fFree++; if (f.State == "idle") fIdle++; if (f.Role != null) fRole++; string st = f.State + "/" + f.Next; states.TryGetValue(st, out int sn); states[st] = sn + 1; }
        for (int j = cj - 6; j <= cj + 6; j++) for (int i = ci - 6; i <= ci + 6; i++) if (v.Land.Inb(i, j) && (bool)lawn.Invoke(q0, new object[] { v.Land.Idx(i, j) })) lawns++;
 foreach (var q in v.Scenes) { var m = q.GetType().GetMethod("Ok", ALL, null, Type.EmptyTypes, null); if (m == null || m.ReturnType != typeof(bool)) continue; if (!okd.TryGetValue(q.GetType().Name, out var c)) okd[q.GetType().Name] = c = new int[4]; c[0]++; if ((bool)m.Invoke(q, null)) c[1]++; } }
    // catch=Class or Class:state,dist: the scene is started as soon as it can be, and the run ends with the camera on it a moment after it comes to the
    // state (hold=N: so many seconds later; without one: as soon as the resident is there). With tour or round the camera looks for a place where it can start
    static int caught; static double[] caughtAt; static double folkNear, hold; static bool natural;        // natural=1: the scene is let to start by itself
    static ResidentScene Wanted(LandView v, string what) => what == "" ? null : v.Scenes.FirstOrDefault(x => x.GetType().Name == what.Split(',', ':')[0]);
    // what=x,y,r: with shot=, the meshes drawn within r pixels of this place of the picture
    static void What(string at)
    {
        if (at == "") return; var q = at.Split(',').Select(Num).ToArray(); var cam = Camera.main; foreach (var d in Rec.Draws) for (int k = 0; k < d.n; k++)
        {
            var m = d.mesh.bounds.center; var p = d.at[k].MultiplyPoint3x4(m); var s = cam.WorldToScreenPoint(p); if (s.z > 0 && Math.Abs(s.x - q[0]) < q[2] && Math.Abs(Screen.height - s.y - q[1]) < q[2]) Console.WriteLine($"there: {d.mesh.name} at {p.x:0.00}, {p.y:0.00}, {-p.z:0.00}, {s.x:0},{Screen.height - s.y:0}, {s.z:0.0} away");
        }
    }
    // see=PROPERTY,dist,seconds: the run ends with the camera on this animal or weather of LandView, so many seconds after it has begun (St is no longer "off")
    static double seenFor;
    static bool Seen(LandView v, CameraRig rig, string what, float dt)
    {
        if (what == "") return false; var q = what.Split(','); if (q[0] == "FallingStars") return v.FallingStars.S != null && v.FallingStars.S.T > Num(q[1]);   // see=FallingStars,AGE: a star that has gone so much of its way (0 to 1)
        var o = typeof(LandView).GetProperty(q[0], ALL)?.GetValue(v); if (o == null) { Console.WriteLine("no " + q[0]); return true; }
        var t = o.GetType(); if (seenFor == 0 && t.GetField("Cool", ALL) is FieldInfo cool && cool.FieldType == typeof(double) && (double)cool.GetValue(o) > 5) cool.SetValue(o, 5.0); if (t.GetField("Shown", ALL)?.GetValue(o) is false || t.GetProperty("Shown", ALL)?.GetValue(o) is false) { seenFor = 0; return false; } if (t.GetField("St", ALL)?.GetValue(o) as string == "off") { seenFor = 0; return false; } double? Of(string n) => t.GetField(n, ALL)?.GetValue(o) as double?;
        if ((seenFor += dt) < (q.Length > 2 ? Num(q[2]) : 3)) return false; var first = (t.GetField("BodyAt", ALL)?.GetValue(o) as double[][])?[0]; if (t.GetField("FigShown", ALL)?.GetValue(o) is false) { seenFor = 0; return false; }
        foreach (string n in new[] { "FigM", "Man", "Rower", "M" }) { var at = t.GetField(n, ALL)?.GetValue(o); var m = at as double[] ?? (at as double[][])?[0]; if (first == null && m != null && m.Length == 16 && m[12] != 0) first = new[] { m[12], 0, m[14] }; }   // whoever stands there by a matrix (three.js)
        if (first == null && t.GetField("CloudAt", ALL)?.GetValue(o) is double[] cloud) first = new[] { cloud[0], 0, cloud[2] - 4 };   // a passing cloud, and the ground under it
        if (first == null && t.GetField("List", ALL)?.GetValue(o) is System.Collections.IEnumerable flock) foreach (var one in flock) { var k = one.GetType(); if (k.GetField("Ok", ALL)?.GetValue(one) is false || !(k.GetField("X", ALL)?.GetValue(one) is double fx) || !(k.GetField("Z", ALL)?.GetValue(one) is double fz) || fx == 0) continue; first = new[] { fx, 0, fz }; break; }   // Hens, Ducks: the first of the flock
        if (first == null && Of("X") == null) first = Someone(o); if (first == null && (Of("Cx") ?? Of("X") ?? Of("Px")) == null) { seenFor = 0; return false; }   // not in its place yet
        rig.tx = (float)((first != null ? null : Of("Cx") ?? Of("X") ?? Of("Px")) ?? first?[0] ?? rig.tx); rig.tz = (float)((first != null ? null : Of("Cz") ?? Of("Z") ?? Of("Pz")) ?? first?[2] ?? rig.tz); rig.dist = q.Length > 1 ? (float)Num(q[1]) : 8; rig.Apply();
        if (seenFor < (q.Length > 2 ? Num(q[2]) : 3) + .5) return false; Console.WriteLine($"{q[0]} at {rig.tx:0.0}, {rig.tz:0.0}"); return true;
    }
    // close=1: what comes between the camera and the place it looks at: nearer than half of the way and larger than a tenth of the picture
    static readonly Dictionary<string, (int n, double big, double near)> close = new Dictionary<string, (int, double, double)>();
    static readonly Dictionary<string, int> thinned = new Dictionary<string, int>();   // and what Draws thins out there (Core/Passing)
    static void Close() { Rec.Made += (m, a) => { if (a.shader.name.EndsWith("Passing")) thinned[m.name] = thinned.GetValueOrDefault(m.name) + 1; }; Rec.Watch += Closer; }
    static void Closer(Mesh m, Matrix4x4[] at, int n)
    {
        var cam = Camera.main; if (cam == null) return; var r = cam.GetComponent<CameraRig>(); double tan = Math.Tan(cam.fieldOfView * Math.PI / 360); var b = m.bounds; for (int k = 0; k < n; k++)
        {
            var c = at[k].MultiplyPoint3x4(b.center); float size = (at[k].MultiplyPoint3x4(b.max) - at[k].MultiplyPoint3x4(b.min)).magnitude; if (size > 30) continue; var s = cam.WorldToScreenPoint(c); if (s.z < .3f || s.z > r.dist * .5f || s.x < 0 || s.x > Screen.width || s.y < 0 || s.y > Screen.height) continue; double big = size / (2 * tan * s.z); if (big < .1) continue;
            var was = close.TryGetValue(m.name, out var w) ? w : (0, 0, 1); close[m.name] = (was.Item1 + 1, Math.Max(was.Item2, big), Math.Min(was.Item3, s.z / r.dist));
        }
    }
    // smith=I,J,KIND: a thing from the smithy is brought to this house as soon as somebody is free (step U1227); with when=Smithcall.K,1,SECONDS mesh=own_if_shoe stare=…
    static bool smithing;
    static void Smithing(LandView v, string what) { if (what == "" || smithing) return; var q = what.Split(',').Select(int.Parse).ToArray(); var b = v.Sites.List.Find(h => h.I == q[0] && h.J == q[1]); b.Iron = 0; smithing = v.Scenes.OfType<Smithcall>().First().Start(b, q[2]); }
    // mesh=NAME,dist: the run ends with the camera on the first mesh of this name that is drawn (with `tour`: wherever that is)
    static float[] drawnAt; static float drawnFor = -1;
    // when=Class.Field,VALUE[,SECONDS]: with mesh=, so many seconds after a number of that scene (or the first of a row of them) has come to the value
    static float since = -1;
    static bool When(LandView v, string what, float dt)
    {
        if (what == "") return true; var q = what.Split(','); var p = q[0].Split('.'); var s = (object)Wanted(v, p[0]) ?? typeof(LandView).GetProperty(p[0], ALL)?.GetValue(v); var o = s?.GetType().GetField(p[1], ALL)?.GetValue(s); double x = o is double[] row ? row[0] : o is bool b ? b ? 1 : 0 : o == null ? 0 : Convert.ToDouble(o);
        if (since < 0 && x >= Num(q[1])) since = 0; if (since < 0) return false; since += dt; return since >= (q.Length > 2 ? Num(q[2]) : 0);
    }
    static bool Drawn(CameraRig rig, string what, float dt)
    {
        if (what == "") return false; var q = what.Split(','); if (drawnFor < 0) { drawnFor = 0; Rec.Watch += (m, at, n) => { if (n == 0 || drawnFor > 0 || !m.name.Split(' ').Contains(q[0])) return; var c = at[0].MultiplyPoint3x4(m.bounds.center); if (at[0].MultiplyPoint3x4(m.bounds.max) - at[0].MultiplyPoint3x4(m.bounds.min) is Vector3 e && e.magnitude > .01f) drawnAt = new[] { c.x, c.y, c.z }; }; }
        if (drawnAt == null) return false; if (drawnFor == 0) Console.WriteLine($"{q[0]} at {drawnAt[0]:0.0}, {drawnAt[1]:0.00}, {-drawnAt[2]:0.0}"); rig.dist = q.Length > 1 ? (float)Num(q[1]) : 4; float back = (drawnAt[1] - (float)typeof(CameraRig).GetField("level", ALL).GetValue(rig)) / Mathf.Tan(rig.pitch); rig.tx = drawnAt[0] - back * Mathf.Sin(rig.yaw); rig.tz = -drawnAt[2] - back * Mathf.Cos(rig.yaw); rig.Apply(); return (drawnFor += dt) > 1;
    }
    // where the first beast of a scene stands that keeps its beasts in fields or lists of its own: anything with X and Z
    static double[] Someone(object o)
    {
        double[] Has(object one) { if (one == null) return null; var k = one.GetType(); return k.Namespace?.StartsWith("TerraMir") == true && k.GetField("X", ALL)?.GetValue(one) is double x && k.GetField("Z", ALL)?.GetValue(one) is double z && (x != 0 || z != 0) ? new[] { x, 0, z } : null; }
        foreach (var f in o.GetType().GetFields(ALL)) { if (f.IsStatic || !f.DeclaringType.Namespace.StartsWith("TerraMir")) continue; var v = f.GetValue(o); if (v is LandShape || v is LandView || v == null || f.FieldType.IsPrimitive) continue; if (f.FieldType.DeclaringType == o.GetType() && Has(v) is double[] p) return p; if (v is System.Collections.IEnumerable many && !(v is string) && f.FieldType.ToString().Contains(o.GetType().Name + "+")) foreach (var one in many) if (Has(one) is double[] q) return q; }
        return null;
    }
    // ring=MESH,dist: the run ends with the camera on a ring on the water (Core/WaterRings) that this mesh stood for, .3 s old; ring=all counts the rings of each mesh
    static readonly Dictionary<string, int> rings = new Dictionary<string, int>(); static WaterRings.Ring ringed;
    static bool Ringed(CameraRig rig, string what, float dt)
    {
        var rv = Draws.Ripples; if (what == "" || rv == null) return false; var pond = (WaterRings.Pond)typeof(RippleView).GetField("pond", ALL).GetValue(rv); var names = new Dictionary<int, string>();
        foreach (System.Collections.DictionaryEntry e in (System.Collections.IDictionary)typeof(RippleView).GetField("looks", ALL).GetValue(rv)) names[(int)e.Value.GetType().GetField("Kind").GetValue(e.Value)] = ((Mesh)e.Key).name.Split(' ')[^1];
        foreach (var r in pond.Rings) if (r.Age <= dt * 1.5) rings[names[r.Kind]] = rings.GetValueOrDefault(names[r.Kind]) + 1;
        if (what == "all") return false; var q = what.Split(','); ringed ??= pond.Rings.Find(r => names[r.Kind] == q[0]); if (ringed == null) return false; rig.tx = (float)ringed.X; rig.tz = -(float)ringed.Z; rig.dist = q.Length > 1 ? (float)Num(q[1]) : 5; rig.Apply();
        if (ringed.Age < .3 && ringed.Gone == 0) return false; Console.WriteLine($"a ring of {q[0]} at {ringed.X:0.0}, {-ringed.Z:0.0}, radius {ringed.R:0.00}, {pond.Rings.Count} on the water"); return true;
    }
    // sit=T,SECONDS[,HOWMANY]: residents with nothing to do go to the first decoration of type T at once, and SECONDS later the run ends with the camera on it (step U910)
    static double satAt = -1;
    static bool Sit(LandView v, CameraRig rig, string what, int k)
    {
        if (what == "" || k < 20) return false; var q = what.Split(',').Select(Num).ToArray(); int t = (int)q[0], many = q.Length > 2 ? (int)q[2] : 1; var at = v.Folk.CellsOf(t); if (at.Count == 0) { if (k == 20) Console.WriteLine("no decoration " + t); return false; } int c = at[0], w = v.Land.W;
        if (satAt < 0)
        {
            satAt = Time.time; foreach (var f in v.Folk.People) { if (many == 0) break; if (f.State != "idle" || f.Role != null || f.CarryR != null || f.RestC >= 0) continue; f.X = c % w + .5; f.Z = c / w + .5; f.RestC = c; v.Folk.Resting[c] = (v.Folk.Resting.TryGetValue(c, out int r) ? r : 0) + 1; v.Folk.Sit(f); Console.WriteLine($"sat: {f.Rest}, {f.Wait:0.0} s"); many--; }
        }
        return Time.time - satAt >= q[1] && Who(v, rig, "dec" + t);
    }
    static bool Catch(LandView v, CameraRig rig, string what, int k)
    {
        var q = Wanted(v, what); if (q == null) { if (what != "" && k == 0) Console.WriteLine("no scene " + what); return false; } bool named = what.Contains(':');
        if (q.St == "off") { caught = 0; if (natural) return false; var ok = q.GetType().GetMethod("Ok", ALL, null, Type.EmptyTypes, null); if (k % 20 == 19 && (ok == null || ok.ReturnType != typeof(bool) || (bool)ok.Invoke(q, null))) q.GetType().GetMethod("Start", ALL, null, new[] { typeof(bool) }, null)?.Invoke(q, new object[] { true }); return false; }
        double x = q.X, z = q.Z; if (q.F != null && (x < 1 && z < 1 || q.St.StartsWith("go"))) { x = q.F.X; z = q.F.Z; } if (x < 1 && z < 1) return false;
        double up = (v.Land.SampleY(x, z) + .4 - 1.2) / Math.Tan(rig.pitch); rig.tx = (float)(x - up * Math.Sin(rig.yaw)); rig.tz = (float)(z - up * Math.Cos(rig.yaw)); rig.Apply();
        if (named ? q.St != what.Split(',', ':')[1] : q.St.StartsWith("go") || q.St == "walk" || q.St == "come" || q.St == "gather") return false;
        rig.dist = (float)(what.Contains(',') ? Num(what.Split(',')[^1]) : 8); caughtAt = new[] { x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z) }; if (caught++ == 0) { People(x, z); Console.WriteLine($"caught {q.GetType().Name} {q.St} at {x:0.0}, {z:0.0}, frame {k}, day {Time.time % 300:0}{(Hides(q) ? ", hidden from the camera" : "")}"); } return caught > (named ? Math.Max(4, hold / Time.deltaTime) : 1.5 / Time.deltaTime);
    }
    // who=Sit, who=Up …: the run ends with the camera on a resident that sits (Core/Figure's stances and hands) or, who=Sit:3, rests at the third such place;
    // who=kid27: on a child at that game (Kids.Kid.Pk); who=dec82: on a placed decoration; who=bldtools: on a building of that kind
    static int held; static object whom;
    static bool Who(LandView v, CameraRig rig, string what)
    {
        if (what == "") return false; double x = 0, z = 0, t = Time.time; object at = null; if (what.StartsWith("bld")) { var home = v.Sites.List.Find(q => q.T == what.Substring(3)); if (home == null) { Console.WriteLine("no " + what + "; there are " + string.Join(" ", v.Sites.List.Select(q => q.T).Distinct())); return true; } double ux = home.I + 1, uz = home.J + 1, uq = (v.Land.SampleY(ux, uz) + .4 - 1.2) / Math.Tan(rig.pitch); rig.tx = (float)(ux - uq * Math.Sin(rig.yaw)); rig.tz = (float)(uz - uq * Math.Cos(rig.yaw)); rig.dist = 3.8f; rig.Apply(); if (held++ <= 5) return false; Console.WriteLine($"{what}: cam={rig.tx:0.00},{rig.tz:0.00},{rig.dist:0.0}"); return true; }
        if (what.StartsWith("dec")) { int dt = (int)Num(what.Substring(3)); for (int c = 0; c < v.Land.N; c++) if (v.Land.Obj[c] == dt) { double ux = c % v.Land.W + .5, uz = c / v.Land.W + .5, uq = (v.Land.CurY[c] + .4 - 1.2) / Math.Tan(rig.pitch); rig.tx = (float)(ux - uq * Math.Sin(rig.yaw)); rig.tz = (float)(uz - uq * Math.Cos(rig.yaw)); rig.dist = 3.4f; rig.Apply(); return held++ > 5; } Console.WriteLine("no " + what); return true; } var places = new HashSet<int>(); int nth = what.Contains(':') ? (int)Num(what.Split(':')[1]) : 1; string kind = what.Split(':')[0];
        var man = (Manners)typeof(FolkView).GetField("manners", ALL).GetValue(UnityEngine.Object.FindFirstObjectByType<FolkView>()); if (kind == "Wave") { if (whom != null) v.Picked = whom as Folk.Person; else kind = "Talk"; }
        if (kind == "Talk" || kind == "Wave") { for (int k = 0; k < v.Folk.People.Count; k++) { var f = v.Folk.People[k]; if (f == whom || at == null && man.Speaks(k)) { at = f; x = f.X + f.DX; z = f.Z + f.DZ; } } }
        else if (kind.StartsWith("kid")) foreach (var h in v.Kids.List) { if (h.Shown && h.St == "play" && h.Pk == (int)Num(kind.Substring(3)) && (at == null || h == whom)) { at = h; x = h.X; z = h.Z; } }
        else foreach (var f in v.Folk.People)
        {
            Figure.Of(f, v.Doings.SceneOf(f)?.GetType().Name, v.Folk.FestT > 0, v.Folk.HwT > 0, t, out var s, out var h, out _); if (s.ToString() != kind && h.ToString() != kind) continue; int c = f.RestC >= 0 ? v.Land.Obj[f.RestC] : -1; places.Add(c);
            if (f == whom || at == null && places.Count == nth) { at = f; x = f.X; z = f.Z; }
        }
        if (at == null || whom != null && at != whom) { held = 0; whom = at; return false; }
        whom = at; double up = (v.Land.SampleY(x, z) + .4 - 1.2) / Math.Tan(rig.pitch); rig.tx = (float)(x - up * Math.Sin(rig.yaw)); rig.tz = (float)(z - up * Math.Cos(rig.yaw)); rig.dist = 2.6f; rig.Apply();
        if (held++ * Time.deltaTime < 1.5) return false; Console.WriteLine($"{what}: at {x:0.0}, {z:0.0}, {(at is Folk.Person p ? v.Doings.Now(p) : v.Doings.Kid((Kids.Kid)at))}"); return true;
    }
    // crowd=1: how many residents are drawn in each other, and how far they stand aside; crowd=page: none does
    static long cFrames, cPairs, cClose; static double cMost, cSum, cStep; static readonly Dictionary<Folk.Person, (double x, double z)> cWas = new Dictionary<Folk.Person, (double x, double z)>(); static readonly Dictionary<string, int> cWho = new Dictionary<string, int>();
    static void Crowd(LandView v)
    {
        var L = v.Folk.People; cFrames++; for (int a = 0; a < L.Count; a++)
        {
            var f = L[a]; double o = Math.Sqrt(f.DX * f.DX + f.DZ * f.DZ); cMost = Math.Max(cMost, o); cSum += o; if (cWas.TryGetValue(f, out var w)) cStep = Math.Max(cStep, Math.Sqrt((f.DX - w.x) * (f.DX - w.x) + (f.DZ - w.z) * (f.DZ - w.z))); cWas[f] = (f.DX, f.DZ);
            for (int b = a + 1; b < L.Count; b++) { var g = L[b]; double x = f.X + f.DX - g.X - g.DX, z = f.Z + f.DZ - g.Z - g.DZ, d = Math.Sqrt(x * x + z * z); if (d < .15) { cPairs++; if (d < .08) cClose++; string k = What(v, f) + " + " + What(v, g); cWho.TryGetValue(k, out int n); cWho[k] = n + 1; } }
        }
    }
    // a line a minute: the groups of residents who stand about without work (next to next closer than .8) and the free ones who stand on each cell
    static double gSum, gN; static int gMost;
    static void Groups(LandView v, bool say)
    {
        var L = v.Folk.People.Where(f => What(v, f) == "idle").ToList(); var seen = new HashSet<int>(); var sizes = new List<int>(); int at = 0; for (int a = 0; a < L.Count; a++)
        {
            if (!seen.Add(a)) continue; var q = new List<int> { a }; for (int h = 0; h < q.Count; h++) for (int b = 0; b < L.Count; b++) if (Math.Pow(L[b].X - L[q[h]].X, 2) + Math.Pow(L[b].Z - L[q[h]].Z, 2) < .64 && Math.Abs(L[b].Y - L[q[h]].Y) < .3 && seen.Add(b)) q.Add(b);
            sizes.Add(q.Count); if (q.Count == sizes.Max()) at = a;
        }
        if (L.Count == 0) return; foreach (int z in sizes) gSum += z * z; gN += L.Count; gMost = Math.Max(gMost, sizes.Max());
        if (say) Console.WriteLine($"{Time.time,5:0} s: {L.Count} of {v.Folk.People.Count} stand about in groups of {string.Join(" ", sizes.OrderByDescending(z => z).Take(12))}; the largest at {L[at].X:0},{L[at].Z:0}");
    }
    static string What(LandView v, Folk.Person f) => v.Doings.SceneOf(f)?.GetType().Name ?? (f.Rest ? "rest" : f.State);
    // row=1: residents in three rows before the camera, each doing something else (step U690)
    static void Row(LandView v, CameraRig rig)
    {
        var L = v.Folk.People; double sn = Math.Sin(rig.yaw), cs = Math.Cos(rig.yaw); for (int k = 0; k < L.Count && k < 24; k++)
        {
            var f = L[k]; double x = (k % 8 - 3.5) * .42, z = (k / 8 - 1) * .7; f.X = rig.tx + x * cs + z * sn; f.Z = rig.tz - x * sn + z * cs; f.Rot = k % 8 == 7 ? rig.yaw + 2.4 : rig.yaw + .5 * (k % 3 - 1); f.State = "idle"; f.Wait = 99; f.RotX = f.RotZ = 0; f.CarryR = null; f.Path = null;
            f.SitY = 0; if (f.RestC >= 0) v.Folk.EndRest(f); f.Wd = k % 8 == 1; if (k >= 16) { f.X += Math.Sin(f.Rot) * (Time.time * .8 % 1 - .5); f.Z += Math.Cos(f.Rot) * (Time.time * .8 % 1 - .5); }
        }
    }
    static double slowly;                                                       // seconds nobody touched the game and the view stood (step U879)
    internal static double Step(float dt)
    {
        if (Application.targetFrameRate == 30) slowly += dt;
        if (poke && Time.frameCount % 20 == 7) Poke(); if (photos != "" && Time.time > after) Rec.Keep = true; double ms = Engine.Frame(dt); Engine.Gui(EventType.Layout); Engine.Gui(EventType.Repaint);
        if (photos != "" && AlbumView.Now is { Taking: >= 0 } al && al.Lens.enabled && Time.time > after) { var b = UnityEngine.Object.FindFirstObjectByType<LandView>().Notebook; bool town = al.Taking == AlbumView.TOWN; if (towns == "" || town && (towns == "1" || al.Taken.Contains(towns))) { Console.WriteLine($"photo {al.Taken} {(town ? "" : b.List[al.Taking].n)}: {(al.Close ? "close, " : "")}{al.Lens.fieldOfView:0} degrees, from {(al.Lens.transform.position - LandView.ToWorld(b.NowX, b.NowY, b.NowZ)).magnitude:0.0}, in {ms:0} ms, {Rec.Draws.Sum(d => (long)d.n * d.mesh.triangles.Length / 3) / 1000}k triangles"); if (most-- > 0) { al.Sift(true); Shot.Write(System.IO.Path.Combine(photos, al.Taken), al.Lens); al.Sift(false); } } }
        return ms;
    }
    static string photos = ""; static string towns = ""; static int most; static double after;   // photos=DIR [most=12] [after=SECONDS] [towns=1: only those of the history; towns=WORD: only those with it in the name]: what the album photographs, each written down for shot.js
    // a finger put on the scene for a moment, at a point of the picture (y down)
    static void Touch(float x, float y, float dt) { float q = Screen.height - y; Input.Put((x, q, TouchPhase.Began)); Step(dt); Input.Put((x, q, TouchPhase.Ended)); Step(dt); Input.Put(); for (float t = 0; t < (soon > 0 ? soon : .5f); t += dt) Step(dt); }
    // a tap on the button with these words (or, for «@x,y», on the scene), then half a second
    static void Lists(string when)
    {
        var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); Console.WriteLine(when + ": " + string.Join(", ", typeof(EarthTool).GetFields(ALL).Where(f => f.FieldType == typeof(Vector2) && f.Name.EndsWith("Scroll")).Select(f => (f.Name, v: (Vector2)f.GetValue(tool))).Where(f => f.v.x != 0 || f.v.y != 0).Select(f => $"{f.Name} {f.v.x:0},{f.v.y:0}")));
    }
    static void Tap(string word, float dt)
    {
        if (word[0] == 'v' && float.TryParse(word.Substring(1), out float down)) { GUI.Nudge = down; for (int n = 0; n < 3; n++) Step(dt); return; }   // v600: the open list goes down by so many points
        if (word.StartsWith("until:")) { for (int n = 0; n < 60 / dt && !GUI.Out.Any(q => q.text != null && q.text.Contains(word.Substring(6))); n++) Step(dt); for (int n = 0; n < 5; n++) Step(dt); return; }   // until the interface says the words, a minute at most
        if (word.StartsWith("&"))   // &x0,y0,x1,y1: a finger drawn over the scene in half a second; &DEG: two fingers in the middle turned by so many degrees, against the clock (step U849)
        {
            var q = word.Substring(1).Split(',').Select(Num).ToArray(); var rg = UnityEngine.Object.FindFirstObjectByType<CameraRig>(); int m = Math.Max(4, (int)(.5f / dt)); float yaw0 = rg.yaw, d0 = rg.dist, x0 = rg.tx, z0 = rg.tz; var under = new Vector2[2];
            for (int k = 0; k <= m; k++)
            {
                float f = k / (float)m; var ph = k == 0 ? TouchPhase.Began : k == m ? TouchPhase.Ended : TouchPhase.Moved;
                if (q.Length > 1) { Input.Put(((float)(q[0] + (q[2] - q[0]) * f), Screen.height - (float)(q[1] + (q[3] - q[1]) * f), ph)); Step(dt); continue; }
                double an = q[0] * f * Math.PI / 180; float cx = Screen.width / 2f, cy = Screen.height / 2f, ex = 300 * (float)Math.Cos(an), ey = 300 * (float)Math.Sin(an); Input.Put((cx - ex, cy - ey, ph), (cx + ex, cy + ey, ph)); Step(dt);
                if (k == m / 2) { rg.GroundAt(new Vector2(cx - ex, cy - ey), out under[0]); rg.GroundAt(new Vector2(cx + ex, cy + ey), out under[1]); } if (k == m) { rg.GroundAt(new Vector2(cx - ex, cy - ey), out var g0); rg.GroundAt(new Vector2(cx + ex, cy + ey), out var g1); Console.WriteLine($"the ground under the fingers has slipped by {(g0 - under[0]).magnitude:0.00} and {(g1 - under[1]).magnitude:0.00} cells of {(g1 - g0).magnitude:0.0}"); }
            }
            Input.Put(); Step(dt); Console.WriteLine($"{word}: turned by {(rg.yaw - yaw0) * 180 / Math.PI:0.0} degrees, distance {d0:0.0} to {rg.dist:0.0}, middle {x0:0.0}, {z0:0.0} to {rg.tx:0.0}, {rg.tz:0.0}"); for (float t = 0; t < .5f; t += dt) Step(dt); return;
        }
        if (word == "wait") { System.Threading.Thread.Sleep(1500); for (float t = 0; t < .5f; t += dt) Step(dt); return; }   // real time, for what is made beside the game
        if (word.StartsWith("~"))   // ~x0,y0,x1,y1: a list drawn along by the finger in a fifth of a second; where the lists stand as it is lifted and a second later
        {
            var q = word.Substring(1).Split(',').Select(Num).ToArray(); Vector2 from = new Vector2((float)q[0], (float)q[1]), to = new Vector2((float)q[2], (float)q[3]), at = from; int m = Math.Max(2, (int)(.2 / dt)); Engine.Gui(EventType.MouseDown, from);
            for (int k = 1; k <= m; k++) { var p = from + (to - from) * (k / (float)m); Engine.Gui(EventType.MouseDrag, p, p - at); at = p; Step(dt); }
            Engine.Gui(EventType.MouseUp, at); Lists("lifted"); for (float t = 0; t < 1; t += dt) Step(dt); Lists("a second later"); return;
        }
        if (word.StartsWith("="))   // =x0,y0,x1,y1: a finger put on the scene, drawn along and left there: the bridge, the stair or the path being laid
        {
            var q = word.Substring(1).Split(',').Select(Num).ToArray(); for (int k = 0; k <= 8; k++) { Input.Put(((float)(q[0] + (q[2] - q[0]) * k / 8), Screen.height - (float)(q[1] + (q[3] - q[1]) * k / 8), k == 0 ? TouchPhase.Began : TouchPhase.Moved)); Step(dt); }
            return;
        }
        if (word.StartsWith("#"))   // #k, #ck: the k-th resident or child touched, wherever they are; #wish, #ship, #voyage: the camera on the building wished for, on the trade ship, on the ship of the voyages; #see, #seeKEY: what of the notebook answers to a touch in this picture, and a touch on that entry; #tree, #rock, #bush, #decor: a touch on the nearest one to the middle; #decor:14: the card of the nearest one of that kind, whatever stands before it; #ready: the outline of what is placed goes where the ground has to be made ready; #away: the game goes to the background; #view: says where the camera is
        {
            if (word.StartsWith("#build:"))   // a building of a kind stands at once on the place the game suggests
            {
                var w = UnityEngine.Object.FindFirstObjectByType<LandView>(); string kind = word.Substring(7).Split(',')[0]; var near = word.Split(','); if (kind == "explorer") w.Lands.Found = true; w.Stock.Wood = w.Stock.Planks = w.Stock.Stone = 300; int i = -1, j = -1; if (near.Length > 2) { int ni = int.Parse(near[1]), nj = int.Parse(near[2]); double best = 1e9; for (int y = 0; y < w.Land.H - 2; y++) for (int x = 0; x < w.Land.W - 2; x++) { double d = Math.Pow(x - ni, 2) + Math.Pow(y - nj, 2); if (d < best && d < 400 && w.Sites.PlaceCheck(x, y, kind) == "") { best = d; i = x; j = y; } } } if ((near.Length > 2 ? i >= 0 : w.Sites.SuggestSpot(kind, out i, out j)) && w.Sites.Place(i, j, kind) is Building b) { b.Prog = 1; w.Sites.Finish(b); Console.WriteLine($"built: {kind} at {i},{j}"); } else Console.WriteLine("no place for " + kind + ": " + w.Sites.LockReason(kind));
                for (int k = 0; k < 4; k++) Step(dt); return;
            }
            if (word == "#view") { var eye = UnityEngine.Object.FindFirstObjectByType<CameraRig>(); Console.WriteLine($"the view: {eye.tx:0.00},{eye.tz:0.00} from {eye.dist:0.0}, yaw {eye.yaw:0.00}, moved {eye.Moves} times" + (eye.Flying ? ", on its way" : "")); var seen = UnityEngine.Object.FindFirstObjectByType<LandView>(); if (seen.PickedCell is int pc && pc >= 0) { var (fx, fz) = Flora.Foot(seen.Land, pc); var p = Camera.main.WorldToScreenPoint(LandView.ToWorld(fx, seen.Land.CurY[pc], fz)); Console.WriteLine($"touched: {seen.Land.Obj[pc]} in the cell {pc % seen.Land.W},{pc / seen.Land.W}, stands at {fx:0.00},{fz:0.00}, seen at {(int)p.x},{(int)(Screen.height - p.y)}"); } return; }      // where the camera is (step U874)
            if (word.StartsWith("#wall:"))      // a building behind a wall five levels high: nobody can walk to it any more (step U887)
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var land = view.Land; view.Works.Stock.Stone += 999;
                foreach (var b in view.Sites.List.Where(q => q.T == word.Substring(6) && q.Done && view.Sites.Reached(q, view.Sites.Reach())).ToList())
                {
                    var cells = new Dictionary<int, int>(); var things = (byte[])land.Obj.Clone(); int level = land.Heights[land.Idx(b.I, b.J)] + 3;
                    for (int j = b.J - 2; j <= b.J + 3; j++) for (int i = b.I - 2; i <= b.I + 3; i++) if (i == b.I - 2 || i == b.I + 3 || j == b.J - 2 || j == b.J + 3) { int c = land.Idx(i, j); land.Obj[c] = 0; if (view.Works.EarthReason(c, level, true) == "") cells[c] = level; }
                    var was = cells.Keys.ToDictionary(c => c, c => land.Heights[c]); foreach (var q in cells) land.Heights[q.Key] = q.Value; bool cut = !view.Sites.Reached(b, view.Sites.Reach()); foreach (var q in was) land.Heights[q.Key] = q.Value;
                    if (!cut) { Array.Copy(things, land.Obj, land.N); continue; }
                    land.ObjVersion++; view.Works.Even(cells); Console.WriteLine($"a wall round {b.T} at {b.I},{b.J}: {cells.Count} cells, cut off: {view.Sites.Access?.Cut(b)}"); var rig = UnityEngine.Object.FindFirstObjectByType<CameraRig>(); rig.tx = b.I + 1; rig.tz = b.J + 1; typeof(EarthTool).GetField("selB", ALL).SetValue(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), b); return;
                }
                Console.WriteLine("nothing of that kind can be walled in"); return;
            }
            if (word == "#bow") { var sky = UnityEngine.Object.FindFirstObjectByType<LandView>().Rainbow; var eye = UnityEngine.Object.FindFirstObjectByType<CameraRig>(); sky.T = Rainbow.LEN - 6; sky.X = eye.tx; sky.Z = eye.tz; return; }      // the rainbow stands over the place (step U902)
            if (word.StartsWith("#sky:")) { var rig2 = UnityEngine.Object.FindFirstObjectByType<CameraRig>(); var to = SunPath.At(Time.time); var how = word.Substring(5).Split(',').Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); double round = how[0] * Math.PI / 180 + Math.Atan2(to[0], to[2]); rig2.enabled = false; rig2.transform.position += Vector3.up * (how.Length > 2 ? (float)how[2] : 1.6f); rig2.transform.rotation = Quaternion.LookRotation(new Vector3((float)Math.Sin(round), how.Length > 1 ? (float)how[1] : .06f, (float)Math.Cos(round)), Vector3.up); return; }      // on a walk: the camera stays where it is, a little higher (or HIGH metres), and looks at the sky (or UP, below 0 down at the sea) so many degrees beside the sun or the moon: #sky:DEG[,UP[,HIGH]] (step U903)
            if (word == "#stroke") { UnityEngine.Object.FindFirstObjectByType<LandView>().AtHome?.Stroke(9); for (float t = 0; t < 1.6f; t += dt) Step(dt); return; }      // step U1188: the cat of the house one looks into
            if (word.StartsWith("#turn:")) { var by = word.Substring(6).Split(',').Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture) * Math.PI / 180).ToArray(); UnityEngine.Object.FindFirstObjectByType<CameraRig>().Walk?.Turn(by[0], by.Length > 1 ? by[1] : 0); return; }      // on a walk: so many degrees round, and up (step U903)
            if (word == "#short") { Application.Short(); return; }      // the phone runs short of memory (step U864)
            if (word == "#next") { typeof(EarthTool).GetMethod("NextHouse", ALL).Invoke(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), null); return; }      // step U1199: «Другой дом»
            if (word.StartsWith("#room:")) { var q = word.Substring(6).Split(',').Select(Num).ToArray(); var town = UnityEngine.Object.FindFirstObjectByType<LandView>().Sites; var b = town.List.Find(o => o.I == (int)q[0] && o.J == (int)q[1]); typeof(EarthTool).GetMethod("LookIn", ALL).Invoke(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), new object[] { b }); for (float t = 0, told = 0; t < (q.Length > 2 ? q[2] : 3); t += dt) { Step(dt); if (q.Length > 3 && t >= told) { told += (float)q[3]; Console.WriteLine(t.ToString("0.0") + " " + UnityEngine.Object.FindFirstObjectByType<LandView>().AtHome?.Words()); } } Console.WriteLine("at home: " + UnityEngine.Object.FindFirstObjectByType<LandView>().AtHome?.Words()); return; }      // step U1187: a look into a house, so many seconds long
            if (word.StartsWith("#party"))      // step U1209: a housewarming; «#party» says before which houses there is room, «#party:I,J,SECONDS» holds one and stops so long after they all have come (less than 0: before it)
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var feast = view.Housewarming; if (word == "#party") { foreach (var h in view.Sites.List) if (h.T == "house") { bool room = feast.Welcome(h); if (room) Console.WriteLine("room for a party: " + h.I + "," + h.J + " " + h.Style + " L" + h.Lvl + " side " + feast.Side(h)); } return; }
                var q = word.Substring(7).Split(',').Select(Num).ToArray(); var b = view.Sites.List.Find(o => o.I == (int)q[0] && o.J == (int)q[1]); view.Folk.HwStart(b); Console.WriteLine("a party: " + feast.Expects(b)); float t0 = 0; for (; t0 < 90 && (feast.St == "off" || feast.St == "go"); t0 += dt) Step(dt); Console.WriteLine($"they have come: {t0:0.0} s, {feast.St}, {feast.Message}"); if (q.Length > 3) Console.WriteLine("beside them: " + typeof(EarthTool).GetMethod("ShowFeast", ALL).Invoke(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), new object[] { feast }));
                for (float t = 0; t < q[2]; t += dt) { string was = feast.St; Step(dt); if (feast.St != was) Console.WriteLine($"party {t:0.0} s: {was} -> {feast.St}"); } foreach (var a in feast.Actors) { Grips.At? gr, gl; if (a.H != null) feast.Grasp(a.H, out gr, out gl); else feast.Grasp(a.F, out gr, out gl); string At(Grips.At? h) => h is Grips.At o ? $"{o.X:0.00},{o.Y:0.00},{o.Z:0.00}" : "free"; Console.WriteLine($"  {(a.Host ? "host" : (a.H != null ? "child " : "guest ") + a.K)} {a.St} {a.U:0.00},{a.V:0.00} «{(a.H != null ? feast.Says(a.H) : feast.Says(a.F))}» y {(a.H != null ? a.H.Y : a.F.Y):0.000} rot {(a.H != null ? a.H.Rot : a.F.Rot):0.00} right {At(gr)} left {At(gl)}"); } foreach (var g in feast.Presents) Console.WriteLine("  present " + g.Kind + " " + g.At); return;
            }
            // step U1213: a birthday: #birthday:K,STAGE,SECONDS[,0|1[,1]]: of the K-th resident (or the first after them who has the time; -K: whose house has a yard; the fifth number 1: of the K-th child), up to that time of a stage (go gifts ring cake slices bow after); 1: the camera beside it
            if (word.StartsWith("#birthday:"))
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var party = view.Birthday; var q = word.Substring(10).Split(','); int k0 = Math.Max(0, int.Parse(q[0])); bool yard = q[0].StartsWith("-"), kid = q.Length > 4 && q[4] == "1", beside = q.Length > 3 && q[3] == "1"; double until = Num(q[2]); int many = kid ? view.Kids.List.Count : view.Folk.People.Count; bool begun = false;
                for (float t = 0; t < 60 && !begun; t += dt) { for (int k = 0; k < many && !begun; k++) { int at = kid ? view.Kids.List[(k0 + k) % many].K : (k0 + k) % many; if (yard) { var home = kid ? view.Kids.List.Find(h => h.K == at)?.B : party.Home(view.Folk.People[at]); if (home == null || Construction.Stilt(home) || party.Side(home) < 0) continue; } begun = party.Begin(at, kid); } if (!begun) Step(dt); } if (!begun) { Console.WriteLine("nobody has the time"); return; }
                Console.WriteLine($"birthday of {(kid ? "child " : "")}{party.StarK} at {party.X},{party.Z} house {party.House?.I},{party.House?.J} guests {party.Actors.Count - 1}"); float all = 0; bool shown = false; for (; all < 200 && party.St != "off" && !(party.St == q[1] && party.U >= until && (party.St != "ring" || party.Dancing)); all += dt) { string was = party.St; Step(dt); if (party.St != was) Console.WriteLine($"birthday {all:0.0} s: {was} -> {party.St} {party.Message}"); if (beside && !shown && party.St != "go") { shown = true; Console.WriteLine("beside them: " + typeof(EarthTool).GetMethod("ShowFeast", ALL).Invoke(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), new object[] { party })); } }
                foreach (var a in party.Actors) { Grips.At? gr, gl; if (a.H != null) party.Grasp(a.H, out gr, out gl); else party.Grasp(a.F, out gr, out gl); string At(Grips.At? h) => h is Grips.At o ? $"{o.X:0.00},{o.Y:0.00},{o.Z:0.00}" : "free"; Console.WriteLine($"  {(a.Host ? "star" : a.H != null ? "child" : "guest")} {a.K} {a.St} {a.U:0.00},{a.V:0.00} «{(a.H != null ? party.Says(a.H) : party.Says(a.F))}» rot {a.Rot:0.00} right {At(gr)} left {At(gl)}"); } foreach (var o in view.Folk.People) if (!party.Holds(o) && Math.Abs(o.X + TerraMath.Wdx(o.X, o.Z) - party.X) < 1.3 && Math.Abs(o.Z + TerraMath.Wdz(o.X, o.Z) - party.Z) < 1.3) Console.WriteLine($"  beside {view.Folk.People.IndexOf(o)} {o.X:0.00},{o.Z:0.00} y {o.Y:0.00} state {o.State} rest {o.Rest} role {o.Role} says «{view.Doings?.Now(o)}»"); foreach (var h in view.Kids.List) if (Math.Abs(h.X + h.Wx - party.X) < 1.3 && Math.Abs(h.Z + h.Wz - party.Z) < 1.3) Console.WriteLine($"  beside child {h.K} {h.X + h.Wx:0.00},{h.Z + h.Wz:0.00} y {h.Y:0.00} state {h.St} grow {h.Grow:0.00} of the party {party.Actors.Exists(q => q.H == h)}"); Console.WriteLine($"  flames {party.Flames.Count} drawn {Draws.Flames?.Drawn} first {(party.Flames.Count > 0 ? string.Join(",", party.Flames[0]) : "")}, presents {string.Join(" ", party.Presents.Select(o => o.Kind + ":" + o.At))}"); return;
            }
            if (word.StartsWith("#case:")) { var hud = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); if (typeof(EarthTool).GetField("yard", ALL).GetValue(hud) != null) { typeof(EarthTool).GetMethod("YardStep", ALL).Invoke(hud, new object[] { int.Parse(word.Substring(6)) }); for (float t = 0; t < 3; t += dt) Step(dt); var w3 = ((CameraRig)typeof(EarthTool).GetField("Rig", ALL).GetValue(hud)).Walk; if (w3 != null) Console.WriteLine($"camera: yaw {w3.Yaw:0.00} pitch {w3.Pitch:0.00} dist {w3.Dist:0.00}"); return; } typeof(EarthTool).GetMethod("Showcase", ALL).Invoke(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), new object[] { int.Parse(word.Substring(6)) }); for (float t = 0; t < 4; t += dt) Step(dt); return; }      // step U1191: up to a case of the museum
            if (word.StartsWith("#mates:")) { var mates = UnityEngine.Object.FindFirstObjectByType<LandView>().Stablemates; int horse = 0; foreach (var n in word.Substring(7).Split(',')) { for (int d = 0; d < int.Parse(n); d++) mates.Give(horse, d + 1, out _); horse++; } return; }      // step U1221: so many apples the horses have had
            // step U1227: #iron:I,J,BITS = what the smith has put up on a house (I -1: on all of them); #smith:I,J,KIND[,STATE,SECONDS[,BITS]] = a thing is brought to a house (0 horseshoe, 1 weathercock, 2 lantern), up to that time of a stage (go take carry up fix down look off)
            if (word.StartsWith("#iron:")) { var q = word.Substring(6).Split(',').Select(int.Parse).ToArray(); foreach (var h in UnityEngine.Object.FindFirstObjectByType<LandView>().Sites.List) if (h.T == "house" && (q[0] < 0 || h.I == q[0] && h.J == q[1])) h.Iron = q[2]; for (float t = 0; t < 1; t += dt) Step(dt); return; }
            if (word.StartsWith("#smith:"))
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var call = view.Scenes.OfType<Smithcall>().First(); var q = word.Substring(7).Split(','); var b = view.Sites.List.Find(h => h.I == int.Parse(q[0]) && h.J == int.Parse(q[1])); bool begun = false; if (b != null) b.Iron = q.Length > 5 ? int.Parse(q[5]) : 0; for (float t = 0; t < 12 && !begun; t += dt) { begun = call.Start(b, int.Parse(q[2])); if (!begun) Step(dt); }
                Console.WriteLine($"the smith: {(begun ? "goes" : "does not go")} to {b?.I},{b?.J} with {call.Kind} {call.Why}"); if (!begun && b != null) for (int d = 0; d < 4; d++) { var c = Ironfits.Reach(call.Own(b), call.Fits(b)?[int.Parse(q[2])], d); Console.WriteLine($"  side {d}: {(c == null ? "none" : $"from {c.Way[0][0]:0.00},{c.Way[0][2]:0.00}")}"); }
                string until = q.Length > 3 ? q[3] : "off"; float all = 0; for (; begun && all < 300 && call.St != "off" && !(call.St == until && call.U >= (q.Length > 4 ? Num(q[4]) : 0)); all += dt) { string was = call.St; Step(dt); if (call.St != was) Console.WriteLine($"smith {all:0.0} s: {was} -> {call.St}"); }
                if (call.F != null) { call.Grasp(out var gr, out var gl); Folk.Drawn(call.F, out double x, out double y, out double z); Console.WriteLine($"smith {call.St} {call.U:0.00} along {call.Along:0.00} at {x:0.00},{y:0.00},{z:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{call.Says(call.F)}»"); } return;
            }
            // #fish:K[,STAGE[,SECONDS]] (after #sail): fish K bites next; lets time go until that stage (Wait, Bite, Show, Miss …), then for so long
            if (word.StartsWith("#fish"))
            {
                var all = UnityEngine.Object.FindFirstObjectByType<LandView>(); Angling trip = all.Shorecast != null && all.Shorecast.On ? all.Shorecast : all.Cruise; if (!trip.Crewed) { Console.WriteLine("fish: nobody is there to fish"); return; } var q = word.Length > 6 ? word.Substring(6).Split(',') : new string[0]; if (q.Length > 0) trip.Lure(int.Parse(q[0])); var aim = q.Length > 1 ? Enum.Parse<Angling.Bout>(q[1]) : Angling.Bout.Show; if (trip.Fishing == Angling.Bout.None) Console.WriteLine("fish: begins " + trip.Angle()); else if (trip.Fishing != Angling.Bout.Wait) trip.Again();
                for (float t = 0; t < 40 && trip.Fishing != aim && trip.Fishing != Angling.Bout.None; t += dt) { Step(dt); if (trip.Fishing == Angling.Bout.Bite && aim != Angling.Bout.Bite && aim != Angling.Bout.Miss && trip.Bouts > .2) trip.Strike(); } for (float t = 0; t < (q.Length > 2 ? Num(q[2]) : 1); t += dt) Step(dt);
                Console.WriteLine("fish: " + trip.Fishing + " " + trip.Headline() + ": " + trip.Tells() + " log " + trip.Log.Saved + $" casts {trip.Facing:0.00} seen from {trip.Eye:0.00} wanted {trip.Watches(double.NaN):0.00} angler {trip.Angler?.Rot:0.00}"); return;
            }
            if (word.StartsWith("#sail"))      // step U1231: the trip under sail: #sail:CELLS[,SECONDS]
            {
                var trip = UnityEngine.Object.FindFirstObjectByType<LandView>().Cruise; var q = word.Length > 6 ? word.Substring(6).Split(',').Select(Num).ToArray() : new double[0]; if (trip.Line == null) { Console.WriteLine("sail: no boat"); return; }
                if (q.Length == 0) { /*MAP*/ { var land = UnityEngine.Object.FindFirstObjectByType<LandView>().Land; var sea = (Seaway)typeof(Cruise).GetField("sea", ALL).GetValue(trip); var from = sea.From(land.Idx((int)trip.Line[0][0], (int)trip.Line[0][1]), null, null); var on = new HashSet<int>(trip.Line.Select(p => land.Idx((int)p[0], (int)p[1]))); for (int j = 0; j < 80; j++) { var s = ""; for (int i = 0; i < land.W; i++) { int c = land.Idx(i, j); s += on.Contains(c) ? '*' : land.BridgeAt[c] != 0 ? '=' : from[c] < 1e8 ? (from[c] < 60 ? '-' : ' ') : sea.Near[c] > 0 ? '~' : land.Heights[c] >= 2 ? '#' : 'x'; } Console.WriteLine("map: " + j.ToString("00") + " " + s); } } Console.WriteLine("sail: " + trip.Long.ToString("0.0") + " cells, guests " + trip.Guests.Count + ": " + string.Join(" ", trip.Line.Where((p, k) => k % 16 == 0).Select(p => p[0].ToString("0") + "," + p[1].ToString("0")))); foreach (var p in trip.Sights) Console.WriteLine("sail: at " + p.S.ToString("0.0") + " " + p.Name + " " + p.X + "," + p.Z + " " + p.Says); return; }
                trip.Skip(q[0]); for (float t = 0; t < (q.Length > 1 ? q[1] : 4); t += dt) Step(dt); Console.WriteLine("sail: " + trip.S.ToString("0.0") + " of " + trip.Long.ToString("0.0") + " " + trip.St + " " + (trip.Now != null ? trip.Now.Name + " " + trip.Side(trip.Now) : "-") + (trip.Waits ? " waits" : "")); return;
            }
            if (word.StartsWith("#afar"))      // step U1230: the explorers' telescope: #afar:LAND[,DWELLER[,SECONDS]]
            {
                var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); const System.Reflection.BindingFlags ANY = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic; var q = word.Substring(6).Split(','); object Field(string name) => typeof(EarthTool).GetField(name, ANY).GetValue(tool); if (Field("afar") == null) typeof(EarthTool).GetMethod("OpenAfar", ANY).Invoke(tool, null);
                var far = (Longview)Field("afar"); if (far == null) { Console.WriteLine("no telescope: look into the camp first"); return; } typeof(EarthTool).GetMethod("AfarTurn", ANY).Invoke(tool, new object[] { int.Parse(q[0]) }); float all = q.Length > 2 ? float.Parse(q[2], System.Globalization.CultureInfo.InvariantCulture) : 6; for (float s = 0; s < 2.5f; s += dt) Step(dt);
                if (q.Length > 1 && q[1] != "") { int k = view.Notebook.Index(q[1]); view.Touch.Close(); typeof(EarthTool).GetField("afarWants", ANY).SetValue(tool, k); view.Touch.Another(n => n == k); } for (float s = 0; s < all; s += dt) Step(dt); int now = view.Touch.K; Console.WriteLine($"afar: land {far.K} at {far.X:0.0},{far.Y:0.00},{far.Z:0.0} pitch {far.Pitch:0.00} yaw {far.Yaw:0.00} angle {far.Angle:0.0}{(far.Kept ? " kept" : "")}: {(now >= 0 ? view.Notebook.List[now].k + " " + view.Notebook.List[now].n + $" size {view.Touch.Size:0.00}" : "nobody")}"); return;
            }
            if (word.StartsWith("#camp"))      // step U1229: the explorers meet and time goes by until so many are at their places (#camp:N), until a story of a land is so far (#camp:tell,LAND,SECONDS) or somebody is at a place (#camp:at,POST,SECONDS)
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var camp = view.Camplife; var q = word.Length > 6 ? word.Substring(6).Split(',') : new[] { "1" }; bool open = camp.On; for (float t = 0; t < 12 && !open; t += dt) { open = camp.Start(); if (!open) Step(dt); } Console.WriteLine($"camp: {(open ? "opens" : "stays empty")} {camp.Why}"); float all = 0; if (q[0] == "tell") { camp.Watched = true; camp.Wish = int.Parse(q[1]); }
                bool There() => int.TryParse(q[0], out int many) ? camp.Actors.Count(a => a.St is "at" or "write") >= many : q[0] == "tell" ? camp.Teller != null && camp.Land == int.Parse(q[1]) && camp.Told >= Num(q[2]) : camp.Actors.Any(a => a.Post == int.Parse(q[1]) && a.St is "at" or "write" && a.T >= Num(q[2]));
                for (; open && all < 320 && camp.On && !There(); all += dt) Step(dt); foreach (var a in camp.Actors) { camp.Grasp(a.F, out var gr, out var gl); Folk.Drawn(a.F, out double x, out double y, out double z); Console.WriteLine($"camp {all:0.0} s: post {a.Post} {a.St} {a.T:0.00} at {a.U:0.00},{a.V:0.00} ({x:0.00},{z:0.00}) rot {a.F.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{camp.Says(a.F)}»"); } return;
            }
            if (word.StartsWith("#tea"))      // step U1228: the tea house is opened and time goes by until the keeper is in a state (#tea:STATE,SECONDS) or so many drink (#tea:N)
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tea = view.Tealife; var q = word.Length > 5 ? word.Substring(5).Split(',') : new[] { "1" }; bool open = tea.On; for (float t = 0; t < 12 && !open; t += dt) { open = tea.Start(); if (!open) Step(dt); } Console.WriteLine($"tea house: {(open ? "opens" : "stays shut")} {tea.Why}"); float all = 0; string was = "";
                bool There() => int.TryParse(q[0], out int many) ? tea.Actors.Count(a => a.St == "tea") >= many : tea.Keeper != null && tea.Keeper.St == q[0] && tea.Keeper.T >= (q.Length > 1 ? Num(q[1]) : 0) || q[0] == "sip" && tea.Actors.Any(a => a.Sip >= (q.Length > 1 ? Num(q[1]) : 1.3f));
                for (; open && all < 320 && tea.On && !There(); all += dt) { Step(dt); string now = tea.Keeper?.St ?? "-"; if (now != was) Console.WriteLine($"tea {all:0.0} s: keeper {was} -> {now}, guests {string.Join(" ", tea.Actors.Where(a => !a.Keeps).Select(a => a.Seat + a.St))}, cups {string.Join("", tea.Cups.Select(c => c.St))}"); was = now; }
                foreach (var a in tea.Actors) { tea.Grasp(a.F, out var gr, out var gl); Folk.Drawn(a.F, out double x, out double y, out double z); Console.WriteLine($"tea {all:0.0} s: {(a.Keeps ? "keeper" : "seat " + a.Seat)} {a.St} {a.T:0.00} at {a.U:0.00},{a.V:0.00} ({x:0.00},{z:0.00}) rot {a.F.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{tea.Says(a.F)}»"); } return;
            }
            if (word == "#fable" || word.StartsWith("#fable:"))      // step U1249: in the storytellers' court; #fable[:TALE[,LINE[,SECONDS[,I,J]]]]: the fable is asked for and told up to that line (99: to the end), then so long
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 7 ? word.Substring(7).Split(',') : new string[0]; var at = q.Length > 4 ? view.Sites.List.Find(b => b.I == int.Parse(q[3]) && b.J == int.Parse(q[4])) : null; typeof(EarthTool).GetMethod("HearFable", ALL).Invoke(tool, new object[] { at }); var life = Array.Find(view.Fables, l => l.Watched); if (life == null) { Console.WriteLine("fable: no court"); return; } Console.WriteLine($"fable: people {view.Folk.People.Count}, free {view.Folk.People.Count(view.Folk.SceneFree)}, children {view.Kids.List.Count(h => h.Ok)}, idle {view.Kids.List.Count(view.Kids.Idle)}");
                if (q.Length > 0 && life.On) { life.Ask(int.Parse(q[0])); int line = q.Length > 1 ? int.Parse(q[1]) : 0; for (float t = 0; t < 14 && life.Show != "tell"; t += dt) Step(dt); while (life.Show == "tell" && life.Play.Line < line) { for (float t = 0; t < .5f; t += dt) Step(dt); life.Skip(); } } for (double t = 0, till = q.Length > 2 ? Num(q[2]) : 1; t < till; t += dt) Step(dt);
                Console.WriteLine($"fable: {life.Show} {life.ShowT:0.0} «{life.Name}» line {life.Play.Line} {life.Why} dolls {string.Join(" ", life.Play.Dolls.Select(d => $"{d.Kind}@{d.X:0.00},{Playlet.High(d):0.00}"))}"); foreach (var a in life.Actors) { Grips.At? gr, gl; if (a.H != null) life.Grasp(a.H, out gr, out gl); else life.Grasp(a.F, out gr, out gl); Console.WriteLine($"fable: {(a.Host ? "teller" : (a.H != null ? "child " : "seat ") + a.K)} {a.St} at {a.U:0.00},{a.V:0.00} rise {a.Rise:0.00} rot {a.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{(a.H != null ? life.Says(a.H) : life.Says(a.F))}»"); } return;
            }
            if (word == "#rings" || word.StartsWith("#rings:"))      // step U1250: in the yard for rings; #rings[:THROWS[,SHOW[,SECONDS[,I,J]]]]: so many rings are thrown (the player's at the posts by turns), then until SHOW comes (turn, aim, swing, fly, after, over, gather, lay; aim: the player's), then so long
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 7 ? word.Substring(7).Split(',') : new string[0]; var at = q.Length > 4 ? view.Sites.List.Find(b => b.I == int.Parse(q[3]) && b.J == int.Parse(q[4])) : null; typeof(EarthTool).GetMethod("PlayRings", ALL).Invoke(tool, new object[] { at }); var life = Array.Find(view.Rings, l => l.Watched); if (life == null) { Console.WriteLine("rings: no yard"); return; } int many = q.Length > 0 ? int.Parse(q[0]) : 0, post = 0; string show = q.Length > 1 ? q[1] : "aim"; float all = 0;
                bool Mines() { if (!life.Aims || life.AimT < .4) return false; return true; } void Cast() { var to = Ringyard.POSTS[post++ % 3]; life.Aim(to[0], to[1]); life.Fire(); } for (; all < 90 && life.Match.Thrown < many; all += dt) { if (Mines()) Cast(); Step(dt); } for (; all < 120 && !(life.Show == show && (show != "aim" || life.Aims)); all += dt) { if (show != "aim" && Mines()) Cast(); Step(dt); } for (double t = 0, till = q.Length > 2 ? Num(q[2]) : .5; t < till; t += dt) { if (show != "aim" && Mines()) Cast(); Step(dt); }
                Console.WriteLine($"rings: {life.Show} {life.ShowT:0.00} after {all:0.0} s, {life.Score()} «{life.Tells(0)}» «{life.Tells(1)}» {life.Why} rings {string.Join(" ", life.Match.Rings.Select(r => $"{r.Whose}{r.St}@{r.X:0.00},{r.Y:0.00},{r.Z:0.00}"))}"); foreach (var a in life.Actors) { Grips.At? gr, gl; if (a.H != null) life.Grasp(a.H, out gr, out gl); else life.Grasp(a.F, out gr, out gl); Console.WriteLine($"rings: {(a.H != null ? "child " : "at ") + a.K} {a.St} at {a.U:0.00},{a.V:0.00} rot {a.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{(a.H != null ? life.Says(a.H) : life.Says(a.F))}»"); } return;
            }
            if (word == "#grove" || word.StartsWith("#grove:"))      // step U1251: a dinner in the festive grove; #grove[:SERVED[,SHOW[,SECONDS[,I,J]]]]: so many guests get what they wish, then until SHOW comes (ask, carry = what they wish is half way in the player's hand, wrong = they got something else, pass, thanks, toast, over, clear, none), then so long
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 7 ? word.Substring(7).Split(',') : new string[0]; var at = q.Length > 4 ? view.Sites.List.Find(b => b.I == int.Parse(q[3]) && b.J == int.Parse(q[4])) : null; typeof(EarthTool).GetMethod("PlayGrove", ALL).Invoke(tool, new object[] { at }); var life = Array.Find(view.Dinners, l => l.Watched); if (life == null) { Console.WriteLine("grove: no grove"); return; } int many = q.Length > 0 ? int.Parse(q[0]) : 0, done = 0; string show = q.Length > 1 ? q[1] : "ask"; float all = 0;
                bool Serve() { if (!life.Asks || life.ShowT < .3) return false; life.Give(life.Want, life.Who.K); done++; return true; } string until = show is "carry" or "wrong" ? "ask" : show; for (; all < 120 && done < many && life.Show != "toast"; all += dt) { Serve(); Step(dt); } for (; all < 180 && !(life.Show == until && (until != "ask" || life.Asks)); all += dt) { if (until != "ask") Serve(); Step(dt); }
                if (show == "wrong") life.Give((life.Want + 2) % Grovefare.ALL, life.Who.K); for (double t = 0, till = q.Length > 2 ? Num(q[2]) : .5; t < till; t += dt) { if (show == "carry") { var d = Grovefare.DISH[life.Want]; var g = Grovetable.PLATES[life.Who.K]; life.Carry(life.Want, (d[0] + g[0]) / 2, Grovetable.CLOTH + .085, (d[2] + g[1]) / 2); } else if (until != "ask") Serve(); Step(dt); }
                Console.WriteLine($"grove: {life.Show} {life.ShowT:0.00} after {all:0.0} s, {life.Score} «{life.Tells(0)}» «{life.Tells(1)}» {life.Why}"); foreach (var a in life.Actors) { Grips.At? gr, gl; if (a.H != null) life.Grasp(a.H, out gr, out gl); else life.Grasp(a.F, out gr, out gl); Console.WriteLine($"grove: {(a.H != null ? "child " : "at ") + a.K} {a.St} at {a.U:0.00},{a.V:0.00} rot {a.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{(a.H != null ? life.Says(a.H) : life.Says(a.F))}»"); } return;
            }
            if (word.StartsWith("#scarf:"))      // step U1253: somebody wears a scarf of the player's; #scarf:K[c]:SAVED[:dress|walk]: K-th resident (Kc: child), SAVED with + and . for ; and , (2+1.62+2.62); then their clothes are opened, or a walk beside them begins
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Substring(7).Split(':'); bool kid = q[0].EndsWith("c"); int k = int.Parse(q[0].TrimEnd('c')); var h = kid ? view.Kids.List.Find(x => x.K == k) ?? view.Kids.List[0] : null; if (kid) k = h.K; Wardrobe.Tie(k, kid, q[1].Replace('+', ';').Replace('.', ',')); if (q.Length > 2 && q[2] == "dress") typeof(EarthTool).GetMethod("OpenWardrobe", ALL).Invoke(tool, new object[] { k, h }); if (q.Length > 2 && q[2] == "walk") typeof(EarthTool).GetMethod("BeginStroll", ALL).Invoke(tool, new object[] { kid ? null : view.Folk.People[k], h }); Console.WriteLine("scarf: " + Wardrobe.Scarf(k, kid)); return;
            }
            if (word.StartsWith("#course:"))      // step U1257: the course of a race from there, on a map of the water; #course:X,Z (X −1: where the boat lies)
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var q = word.Substring(8).Split(','); double cx = Num(q[0]), cz = Num(q[1]); if (cx < 0) { cx = view.Boatberth.Px; cz = view.Boatberth.Pz; } bool Wet(int c) => view.Sites.Navigable(c) && view.Land.Obj[c] == 0 && !view.Land.Planked(c) && !view.Lands.Hidden(c);
                var watch = System.Diagnostics.Stopwatch.StartNew(); var sw = new Seaway(view.Land, Wet, view.Regatta.Posts()); long t0 = watch.ElapsedMilliseconds; var line = sw.Course(cx, cz, Regatta.SHORTEST, Regatta.LONGEST); Console.WriteLine($"course: from {cx:0.0},{cz:0.0}: {t0} + {watch.ElapsedMilliseconds - t0} ms, {(line == null ? "none" : $"{line.Count * Seaway.STEP:0.0} cells, bends {Seaway.Bends(line):0.0}, ends {line[line.Count - 1][0]:0.0},{line[line.Count - 1][1]:0.0}")}");
                int bi = (int)cx, bj = (int)cz; for (int j = bj - 30; j <= bj + 30; j++) { string row = ""; for (int i = 0; i < view.Land.W; i++) row += !view.Land.Inb(i, j) ? " " : i == bi && j == bj ? "@" : line != null && line.Exists(p => (int)p[0] == i && (int)p[1] == j) ? "o" : sw.Near[view.Land.Idx(i, j)] is byte nr && nr == 0 ? "#" : nr.ToString(); Console.WriteLine("map: " + row); } return;
            }
            if (word == "#hoard" || word.StartsWith("#hoard:"))      // step U1259: after #undersail; #hoard:LAND[,SECONDS[,bow|keep|wait[,slow]]]: ashore at the cross of that land, so many seconds; bow: the figure goes to the bow, wait: nobody chooses; slow: nobody touches anything
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var q = word.Length > 7 ? word.Substring(7).Split(',') : new[] { "0" }; var c = view.Freesail; if (!c.On) { Console.WriteLine("hoard: no trip"); return; } var watch = System.Diagnostics.Stopwatch.StartNew();
                foreach (var o in c.Hoards.List) Console.WriteLine($"hoard: {o.Land} {o.Name} at {o.X},{o.Z} landing {o.Lx},{o.Lz} to {o.Ux:0.00},{o.Uz:0.00} edge {o.Edge:0.00} lies {o.Lies} crossed {o.Crossed} found {o.Found}"); var h = c.Hoards.Of((int)Num(q[0])); if (h == null || !h.Lies) { Console.WriteLine("hoard: none there"); return; }
                h.Crossed = true; h.Found = false; var m = c.Me.Helm; double s = 1; while (s < 4 && !c.Free(h.Bx + h.Ux * s, h.Bz + h.Uz * s)) s += .2; m.X = h.Bx + h.Ux * s; m.Z = h.Bz + h.Uz * s; m.Yaw = h.Yaw + 1.2; c.Halts = false; Step(dt); Console.WriteLine($"hoard: near {c.Beach != null}, lands {c.Lands(h)}"); string ph = ""; double at = 0, next = 0; for (double t = 0, till = q.Length > 1 ? Num(q[1]) : 30; t < till; t += dt)
                {
                    Step(dt); if (c.Ph != ph) { ph = c.Ph; at = t; Console.WriteLine($"hoard: {t:0.0} {(ph == "" ? "over" : ph)}"); } if (t > next && !(q.Length > 3)) { next = t + .5; if (ph != "lid" || t - at > 1) c.Touch(); } if (ph == "show" && t - at > 1.5 && !(q.Length > 2 && q[2] == "wait")) c.Choose(q.Length > 2 && q[2] == "bow"); if (ph == "" && t > 1) break;
                }
                Console.WriteLine($"hoard: prow {c.Me.Craft.Prow}, found {c.Hoards.Found}, kept {c.Hoards.Saved}"); for (double t = 0; t < .3; t += dt) Step(dt); return;
            }
            if (word == "#cast" || word.StartsWith("#cast:"))      // step U1262: after #undersail; #cast:LAND[,STAGE[,SECONDS[,FISH]]]: the boat is put near the fishing place of that land (0: stays); STAGE: near (nobody fishes yet), or until wait, bite, show, rest, away (they sail on) and so many seconds more; FISH: that one bites
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var q = word.Length > 6 ? word.Substring(6).Split(',') : new[] { "0" }; var c = view.Freesail; var rod = view.Boatcast; if (!c.On) { Console.WriteLine("cast: no trip"); return; } foreach (var g in c.Grounds) Console.WriteLine($"cast: ground of {g.Land} at {g.X},{g.Z}, known {c.Charts(g)}");
                int land = (int)Num(q[0]); string stage = q.Length > 1 ? q[1] : "show"; var place = c.Ground(land); if (place != null) { var m = c.Me.Helm; for (int k = 0; k < 24; k++) { double a = k * .7, d = 1.7 + k * .06; if (!c.Free(place.X + Math.Sin(a) * d, place.Z + Math.Cos(a) * d)) continue; m.X = place.X + Math.Sin(a) * d; m.Z = place.Z + Math.Cos(a) * d; m.Yaw = a + Math.PI + .9; break; } c.Halts = true; }
                double all = 0; void Goes(double till) { for (double t = 0; t < till; t += dt) Step(dt); } Goes(stage == "near" ? (q.Length > 2 ? Num(q[2]) : 2) : 1.2); if (stage != "near")
                {
                    if (!rod.Takes1()) { Console.WriteLine($"cast: no, guests {c.Guests.Count}"); return; } if (q.Length > 3) rod.Lure((int)Num(q[3])); var want = stage == "wait" ? Angling.Bout.Wait : stage == "bite" ? Angling.Bout.Bite : stage == "rest" ? Angling.Bout.Rest : Angling.Bout.Show; for (; all < 40 && rod.Fishing != want; all += dt) { Step(dt); if (rod.Fishing == Angling.Bout.Bite && rod.Bouts > .3 && want == Angling.Bout.Show) rod.Strike(); } if (stage == "away") rod.Away(); Goes(q.Length > 2 ? Num(q[2]) : 1);
                }
                Console.WriteLine($"cast: {rod.Fishing} {rod.Bouts:0.0} after {all:0.0} s, fish {rod.Fish}, {rod.Cm} cm, boat {c.Me.Helm.X:0.0},{c.Me.Helm.Z:0.0} v {c.Me.Helm.V:0.00} halts {c.Halts}, {rod.Headline()} «{rod.Tells()}», lives {string.Join(" ", new[] { 1, 2, 3, 4, 5, 6, 7, 8 }.Select(k => rod.Log.Times[TerraMir.Core.Catch.Native(k)]))}"); return;
            }
            if (word == "#undersail" || word.StartsWith("#undersail:"))      // step U1258: the own boat; #undersail[:SECONDS[,X,Z[,chart]]]: so many seconds, by itself to X,Z; chart: then the sea chart is opened
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 11 ? word.Substring(11).Split(',') : new string[0]; var c = view.Freesail; Step(dt); if (!c.On) typeof(EarthTool).GetMethod("PlayFreesail", ALL).Invoke(tool, null); if (!c.On) { Console.WriteLine("undersail: no"); return; }
                if (q.Length > 2 && q[1] != "") Console.WriteLine($"undersail: to {q[1]},{q[2]}: {c.Sails(Num(q[1]), Num(q[2]))}, {(c.Way == null ? 0 : c.Way.Count * Seaway.STEP):0.0} cells"); for (double t = 0, till = q.Length > 0 ? Num(q[0]) : 6; t < till; t += dt) { string was = c.Now?.Name; Step(dt); if (c.Now != null && c.Now.Name != was) Console.WriteLine($"undersail: {t:0.0} {c.Now.Name} ({c.Now.Key}) at {c.Now.X:0.0},{c.Now.Z:0.0}"); }
                Console.WriteLine($"undersail: at {c.Me.Helm.X:0.0},{c.Me.Helm.Z:0.0}, {c.Me.Helm.V:0.00} a second, sailed {c.Sailed:0.0}, on the chart {c.Share:0.000}, places {c.Charted} of {c.Count}: {string.Join(", ", c.Spots.ConvertAll(p => p.Key))}; guests {c.Guests.Count}"); Console.WriteLine("undersail: met " + string.Join(", ", System.Linq.Enumerable.Select((System.Collections.Generic.HashSet<int>)typeof(EarthTool).GetField("freeHad", ALL).GetValue(tool), k => view.Notebook.List[k].k))); if (q.Length > 3) { typeof(EarthTool).GetMethod("OpenSeachart", ALL).Invoke(tool, null); for (double t = 0; t < 1.5; t += dt) Step(dt); } return;
            }
            if (word == "#regatta" || word.StartsWith("#regatta:"))      // step U1257: the race; #regatta[:SECONDS[,AUTO[,TRACE]]]: so many seconds from the start of the count-down, AUTO 1 (default) the boat finds its way, 0 it goes straight on; TRACE: every so many seconds where it is
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 9 ? word.Substring(9).Split(',') : new string[0]; var rg = view.Regatta; Step(dt); typeof(EarthTool).GetMethod("PlayRegatta", ALL).Invoke(tool, null); Console.WriteLine($"regatta: {rg.St}, from {view.Boatberth.Px:0.0},{view.Boatberth.Pz:0.0}, {rg.Long:0.0} cells, {rg.Gates.Count} gates, {rg.Breezes.Count} breezes"); if (!rg.On) return; { string l = $"regatta: bends {Seaway.Bends(rg.Line):0.0}:"; for (double d = 0; d < rg.Long; d += 4) { var p = rg.Point(d); l += $" {p[0]:0},{p[1]:0}"; } Console.WriteLine(l); if (q.Length > 2) { var sw = (Seaway)typeof(Regatta).GetField("sea", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(rg); int bi = (int)view.Boatberth.Px, bj = (int)view.Boatberth.Pz; for (int j = bj - 32; j <= bj + 32; j++) { string row = ""; for (int i = bi - 34; i <= bi + 50; i++) row += !view.Land.Inb(i, j) ? " " : i == bi && j == bj ? "@" : rg.Line.Exists(p => (int)p[0] == i && (int)p[1] == j) ? "o" : sw.Near[view.Land.Idx(i, j)] is byte nr && nr == 0 ? (view.Sites.Navigable(view.Land.Idx(i, j)) ? "x" : "#") : nr.ToString(); Console.WriteLine("map: " + row); } } } rg.Auto = q.Length < 2 || q[1] != "0";
                double tr = 0; for (double t = 0, till = q.Length > 0 ? Num(q[0]) : 6; t < till; t += dt) { Step(dt); if (q.Length > 2 && (tr -= dt) <= 0) { tr = Num(q[2]); var hm = rg.Me.Helm; var pt = rg.Point(rg.Me.S); Console.WriteLine($"track: {rg.Clock:0.0} s at {hm.X:0.0},{hm.Z:0.0} way {hm.Yaw:0.00} goal {hm.Goal:0.00} v {hm.V:0.00}{(hm.Bumped ? " bumped" : "")}; {rg.Me.S:0.0} = {pt[0]:0.0},{pt[1]:0.0} course {rg.Way(rg.Me.S):0.00}; {rg.All[1].S:0.0} {rg.All[2].S:0.0}"); } } foreach (var b in rg.All) Console.WriteLine($"regatta: {b.Craft.Name} at {b.Helm.X:0.0},{b.Helm.Z:0.0}, {b.S:0.0} of {rg.Long:0.0}, {b.Helm.V:0.00} a second, place {rg.Place(b)}, in {b.Fin:0.0}, {rg.Who(b)}"); Console.WriteLine($"regatta: {rg.St} {rg.Clock:0.0} s, gates {rg.Passed}"); return;
            }
            if (word == "#boat" || word.StartsWith("#boat:"))      // step U1256: the player's boat at anchor; #boat[:SIGHT[,HUE,MOTIF,HULL,NAME[,SECONDS]]]: SIGHT −1 all of it, 0 sail, 1 side, 2 name; −2: only where it lies, the camera over it on the map
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 6 ? word.Substring(6).Split(',') : new string[0]; var b = view.Boatberth; var c = view.Ownboat; int sight = q.Length > 0 ? int.Parse(q[0]) : -1; if (q.Length > 4) { c.Hue = int.Parse(q[1]); c.Motif = int.Parse(q[2]); c.Hull = int.Parse(q[3]); c.Name = Ownboat.Clean(q[4]); c.Own = true; }
                Step(dt); Console.WriteLine($"boat: {(b.Quay == null ? "no anchorage" : b.Quay.T + " " + b.Quay.I + "," + b.Quay.J)} at {b.Px:0.0},{b.Pz:0.0} looked at from {b.Side:0.00}, there {b.K:0.00}, painted {c.Dressed}, «{c.Saved}»"); if (b.Quay == null) return; if (sight < -1) UnityEngine.Object.FindFirstObjectByType<CameraRig>().FlyTo((float)b.Px, (float)b.Pz, 9); else { typeof(EarthTool).GetMethod("PlayBoat", ALL).Invoke(tool, null); if (sight >= 0) typeof(EarthTool).GetMethod("YardStep", ALL).Invoke(tool, new object[] { sight }); }
                for (double t = 0, till = q.Length > 5 ? Num(q[5]) : 3; t < till; t += dt) Step(dt); Console.WriteLine($"boat: there {b.K:0.00}, sail up {b.Hoist:0.00}, painted {c.Dressed}"); return;
            }
            if (word == "#shipback" || word.StartsWith("#shipback:"))      // step U1261: a ship comes back; #shipback[:ENTRY[,STATE[,SECONDS[,look|deck|map]]]]: ENTRY name.side.band, then until STATE comes (come, near, lies, turned, goes), then so long; look, deck: the player looks at it, map: the camera flies there
            {
                var w = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var h = w.Homecoming; var q = word.Contains(':') ? word.Substring(word.IndexOf(':') + 1).Split(',') : new string[0]; string entry = q.Length > 0 && q[0] != "" ? q[0] : "3.2.1", state = q.Length > 1 ? q[1] : "lies"; var book = w.Shipwrights.Ship; if (book.Log.Count == 0) { book.Log.Add(entry); book.Gone = 1; } Step(dt);
                if (!h.Comes1(entry)) { Console.WriteLine("shipback: " + h.Why); return; } bool there() => state == "come" ? h.St == "come" : state == "near" ? h.St != "come" || TerraMath.JsHypot(h.Of(0, 0, .7)[0] - h.X, h.Of(0, 0, .7)[2] - h.Z) < 4 : state == "lies" ? h.St == "lies" : state == "turned" ? h.St == "goes" || h.T > 40 : h.St == "goes"; double all = 0; string how = q.Length > 3 ? q[3] : ""; for (; all < 260 && !there(); all += dt) { if (state == "goes" && h.St == "lies") h.Bids(); w.Homecoming.Cool = 999; h.Update(.1, all); }
                if (how is "look" or "deck") typeof(EarthTool).GetMethod("PlayShipback", ALL).Invoke(tool, null); if (how == "deck") typeof(EarthTool).GetMethod("YardStep", ALL).Invoke(tool, new object[] { 0 }); if (how == "map") tool.Rig.FlyTo((float)h.X, (float)h.Z, 9); for (double t = 0, till = q.Length > 2 ? Num(q[2]) : 2; t < till; t += dt) Step(dt); var at = h.Of(0, 0, .7); Console.WriteLine($"shipback: {h.St} {h.T:0.0} after {all:0} s, {h.Ship.Called} with {h.Cargo1} at {at[0]:0.0},{at[2]:0.0}, anchors at {h.X:0.0},{h.Z:0.0}, yaw {h.Yaw:0.00} «{h.Says}» {h.Why}"); return;
            }
            if (word.StartsWith("#site:"))      // step U1263: #site:KIND[,PROGRESS[,I,J]]: a building site, so far along
            {
                var w = UnityEngine.Object.FindFirstObjectByType<LandView>(); var q = word.Substring(6).Split(','); w.Stock.Wood = w.Stock.Planks = w.Stock.Stone = 300; w.Stock.Coins += 200; int i = -1, j = -1; if (q.Length > 3) { i = int.Parse(q[2]); j = int.Parse(q[3]); } else w.Sites.SuggestSpot(q[0], out i, out j); if (i >= 0 && w.Sites.Place(i, j, q[0]) is Building b) { double p = q.Length > 1 ? Num(q[1]) : .3; b.BuildSince = w.Sites.NowSeconds() - (long)(p * w.Sites.TimerSeconds(b)); b.Prog = p; Console.WriteLine($"site: {q[0]} at {i},{j}, {w.Sites.LeftSeconds(b)} s left, {w.Sites.TimerSeconds(b)} in all"); } else Console.WriteLine("site: no place for " + q[0] + ": " + w.Sites.LockReason(q[0])); for (int k = 0; k < 20; k++) Step(dt); return;
            }
            if (word == "#walls" || word.StartsWith("#walls:"))      // step U1263: help beside a site; #walls[:WALLS.BOARDS[,SHOW[,SECONDS[,SWING]]]]: so many walls and boards are done, then until SHOW comes (pick, fetch, wrong, nail, lift, grow), then so long; SWING: the hammer is held up so far
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 7 ? word.Substring(7).Split(',') : new string[0]; var life = view.Wallcrew; typeof(EarthTool).GetMethod("PlayWalls", ALL).Invoke(tool, new object[] { null }); if (!life.On) { Console.WriteLine("walls: nobody helps"); foreach (var b in view.Sites.List) if (!b.Done) Console.WriteLine($"walls: {b.T} {b.I},{b.J} left {view.Sites.LeftSeconds(b)} fits {life.Fits(b)}"); foreach (var f in view.Folk.People) Console.WriteLine($"walls: {view.Folk.People.IndexOf(f)} {f.State} {f.JobKind} {f.JobB?.T} free {view.Folk.SceneFree(f)} spares {view.Folk.Spares(f)} hw {f.Hw} ham {f.Ham} load {f.Load} builds {f.Builds} away {f.Away} rest {f.Rest}"); return; } string show = q.Length > 1 ? q[1] : "pick"; var upto = q.Length > 0 ? q[0].Split('.') : new[] { "0" }; int walls = int.Parse(upto[0]), boards = upto.Length > 1 ? int.Parse(upto[1]) : 0; double all = 0;
                while (all < 400 && life.On && (life.Walls < walls || life.Wall.Done < boards)) { if (life.Picks) life.Take1(life.Wall.Right); if (life.Nails) { life.Raise(); if (life.Swing >= .9) life.Release(); } Step(dt); all += dt; } while (all < 420 && life.On && life.Show != show) { if (life.Picks && show != "pick") life.Take1(show == "wrong" ? (life.Wall.Right + 1) % 3 : life.Wall.Right); if (life.Nails && show == "lift") { life.Raise(); if (life.Swing >= .9) life.Release(); } Step(dt); all += dt; }
                double upTo = q.Length > 3 ? Num(q[3]) : 0; for (double t = 0, till = q.Length > 2 ? Num(q[2]) : .6; t < till; t += dt) { if (upTo > 0 && life.Nails && life.Swing < upTo) life.Raise(); Step(dt); all += dt; } Console.WriteLine($"walls: {life.Show} {life.ShowT:0.00} after {all:0.0} s, wall {life.Walls} «{life.Wall.Now.Name}» board {life.Wall.Done} of {life.Wall.Now.Gaps.Length}, hand {life.Wall.Hand}, lawn {life.Lawn} «{life.Tells()}», {(life.House == null ? 0 : view.Sites.LeftSeconds(life.House))} s left"); foreach (var a in life.Actors) { life.Grasp(a.F, out var gr, out var gl); Console.WriteLine($"walls: {a.K} {a.St} at {a.U:0.00},{a.V:0.00} rot {a.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{life.Says(a.F)}»"); } return;
            }
            if (word == "#slip" || word.StartsWith("#slip:"))      // step U1260: the shipyard; #slip[:STEP[,SHOW[,SECONDS[,SIGHT[,SIDE,BAND,NAME]]]]]: so many steps of the ship are done, then until SHOW comes (work, ready, knock, slide, mast, sail, away, keel), then so long
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 6 ? word.Substring(6).Split(',') : new string[0]; var life = view.Shipwrights; if (q.Length > 0) life.Ship.Step = int.Parse(q[0]); string show = q.Length > 1 ? q[1] : "work"; if (show != "work") life.Ship.Step = Shipbook.ALL; if (q.Length > 6) { life.Ship.Side = int.Parse(q[4]); life.Ship.Band = int.Parse(q[5]); life.Ship.Name = int.Parse(q[6]); }
                typeof(EarthTool).GetMethod("PlayShip", ALL).Invoke(tool, new object[] { null }); if (!life.Watched) { Console.WriteLine("slip: no shipyard"); return; } if (q.Length > 3) typeof(EarthTool).GetMethod("YardStep", ALL).Invoke(tool, new object[] { int.Parse(q[3]) }); for (double t = 0; t < 2.6; t += dt) Step(dt); float all = 0; if (show is not ("work" or "ready")) { if (!life.Launch()) Console.WriteLine("slip: it does not go"); for (; all < 60 && life.Show != show; all += dt) Step(dt); } for (double t = 0, till = q.Length > 2 ? Num(q[2]) : .5; t < till; t += dt, all += dt) Step(dt);
                Console.WriteLine($"slip: {life.Show} {life.ShowT:0.00} after {all:0.0} s, step {life.Ship.Step}.{life.Ship.Stroke} {life.Ship.Called} gone {life.Ship.Gone} «{life.Tells()}» {life.Why}"); { var yd = (Yardview)typeof(EarthTool).GetField("yard", ALL).GetValue(tool); var wk = tool.Rig.Walk; Console.WriteLine($"slip: turn {yd.Front(0):0.00} sides {string.Join(" ", yd.Sides.Select(v => (v - yd.Front(0)).ToString("0.00")))} camera {(wk == null ? 9 : Stroll.Wrap(wk.Yaw - yd.Front(0))):0.00} pitch {wk?.Pitch:0.00}"); } foreach (var a in life.Actors) { Grips.At? gr, gl; if (a.H != null) life.Grasp(a.H, out gr, out gl); else life.Grasp(a.F, out gr, out gl); Console.WriteLine($"slip: {(a.H != null ? "child " : "at ") + a.K} {a.St} at {a.U:0.00},{a.V:0.00} rot {a.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{(a.H != null ? life.Says(a.H) : life.Says(a.F))}»"); } return;
            }
            if (word == "#stall" || word.StartsWith("#stall:"))      // step U1255: behind the counter of the market; #stall[:SERVED[,SHOW[,SECONDS[,I,J]]]]: so many are served, then until SHOW comes (call, ask, weigh, half = the first piece lies in the pan, heavy = too much, wrong = the right weight of something else, right, pack, over, none; work, workweigh … = the player only looks on), then so long
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 7 ? word.Substring(7).Split(',') : new string[0]; var at = q.Length > 4 ? view.Sites.List.Find(b => b.I == int.Parse(q[3]) && b.J == int.Parse(q[4])) : null; typeof(EarthTool).GetMethod("PlayStall", ALL).Invoke(tool, new object[] { at }); var life = Array.Find(view.Stallkeepers, l => l.Watched); if (life == null) { Console.WriteLine("stall: no market"); return; } int many = q.Length > 0 ? int.Parse(q[0]) : 0; string show = q.Length > 1 ? q[1] : "weigh"; float all = 0, last = 0; var sc = life.Scale; bool work = show.StartsWith("work"); if (work) life.Quit();
                int Lacking() { var have = new int[Weighing.ALL]; foreach (var p in sc.Pan) have[p.Kind]++; foreach (var p in sc.Coming) have[p.Kind]++; for (int k = Weighing.ALL - 1; k >= 0; k--) if (have[k] < sc.Plan[k]) return k; return -1; } void Serve() { if (life.Serves && all - last > .5 && Lacking() is int k && k >= 0) { life.Send(k, 0); last = all; } }
                string until = work ? show.Substring(4) : show is "half" or "heavy" or "wrong" ? "weigh" : show; if (until == "") until = "weigh"; for (; all < 200 && life.Done < many && life.Show != "over"; all += dt) { if (!work) Serve(); Step(dt); } for (; all < 320 && life.Show != until; all += dt) { if (!work && until is not ("weigh" or "ask" or "call")) Serve(); Step(dt); }
                if (show == "half") life.Send(Lacking(), 0); if (show == "heavy") { life.Send(Weighing.PUMPKIN, 0); life.Send(Weighing.PUMPKIN, 0); life.Send(Weighing.CABBAGE, 0); } if (show == "wrong") for (int k = 0; k < Math.Min(Weighing.MOST, sc.Total); k++) life.Send(Weighing.APPLE, 0); for (double t = 0, till = q.Length > 2 ? Num(q[2]) : .5; t < till; t += dt, all += dt) Step(dt);
                Console.WriteLine($"stall: {life.Show} {life.ShowT:0.00} after {all:0.0} s, {life.Done}/{life.Neat} «{sc.Wish}» load {sc.Load} of {sc.Total} tilt {sc.Tilt:0.000} «{life.Tells(0)}» «{life.Tells(1)}» {life.Why}"); foreach (var a in life.Actors) { Grips.At? gr, gl; if (a.H != null) life.Grasp(a.H, out gr, out gl); else life.Grasp(a.F, out gr, out gl); Console.WriteLine($"stall: {(a.H != null ? "child " : "at ") + a.K} {a.St} at {a.U:0.00},{a.V:0.00} rot {a.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{(a.H != null ? life.Says(a.H) : life.Says(a.F))}»"); } return;
            }
            if (word == "#vats" || word.StartsWith("#vats:"))      // step U1252: a scarf is dyed at the weavers' fair; #vats[:SHOW[,FOLD[,DIPS[,SECONDS[,I,J]]]]]: the cloth is folded so (0-5) and dipped (DIPS like 0-2: one vat after another), until SHOW comes (fold, held, soak = in the last of the vats, show, hang, rail, gift = whose shall it be, given[K] = the one at place K has got it (step U1253); work-ST: the player only looks on, until the first dyer's job is ST), then so long
            {
                var view = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 6 ? word.Substring(6).Split(',') : new string[0]; var at = q.Length > 5 ? view.Sites.List.Find(b => b.I == int.Parse(q[4]) && b.J == int.Parse(q[5])) : null; typeof(EarthTool).GetMethod("PlayVats", ALL).Invoke(tool, new object[] { at }); var life = Array.Find(view.Vats, l => l.Watched); if (life == null) { Console.WriteLine("vats: no fair"); return; } string show = q.Length > 0 ? q[0] : "fold"; float all = 0; void Till(Func<bool> done, double most) { for (double t = 0; t < most && !done(); t += dt, all += dt) Step(dt); }
                if (show.StartsWith("work")) { life.Quit(); string st = show.Length > 5 ? show.Substring(5) : "dip"; Till(() => life.Jobs[0].St == st, 60); }
                else
                {
                    Till(() => life.Folds, 20); if (q.Length > 1) life.Fold(int.Parse(q[1])); var dips = q.Length > 2 && q[2] != "" ? q[2].Split('-') : new string[0]; for (int k = 0; k < dips.Length; k++) { Till(() => life.Own.St == "fold", 8); life.Dips(int.Parse(dips[k])); if (show == "soak" && k == dips.Length - 1) Till(() => life.Own.St == "soak", 8); else Till(() => life.Own.St == "back", 12); } if (show == "held") { Till(() => life.Own.St == "fold", 8); life.Hold(-.22, .60); }
                    bool gift = show.StartsWith("gi"); if (gift || show is "show" or "hang" or "rail" or "open") { Till(() => life.Own.St == "fold", 8); life.Unfold(); if (show != "open") Till(() => life.Own.St == "show", 8); } if (gift) { life.Offer(); if (show.StartsWith("given")) { Till(() => life.Own.T > .6, 2); int to = show.Length > 5 ? int.Parse(show.Substring(5)) : 0; var who = life.Actors.Find(x => x.K == to) ?? life.Lead; Till(() => life.Takes2(who), 12); Console.WriteLine("vats: given " + life.Give(who)); Till(() => life.Own.St == "given", 4); } } if (show is "hang" or "rail") { life.Hang(); typeof(EarthTool).GetMethod("YardStep", ALL).Invoke(tool, new object[] { 1 }); if (show == "rail") Till(() => life.Own.St == "rail", 8); }
                }
                for (double t = 0, till = q.Length > 3 ? Num(q[3]) : .5; t < till; t += dt) { if (show == "held") life.Hold(-.22, .60); Step(dt); } Console.WriteLine($"vats: {life.Own.St} {life.Own.Cloth.Name} «{life.Own.Cloth.Saved}» after {all:0.0} s, «{life.Tells(0)}» «{life.Tells(1)}» {life.Why}; jobs {life.Jobs[0].St} {life.Jobs[1].St}"); foreach (var a in life.Actors) { Grips.At? gr, gl; if (a.H != null) life.Grasp(a.H, out gr, out gl); else life.Grasp(a.F, out gr, out gl); Console.WriteLine($"vats: {(a.H != null ? "child " : a.Host ? "lead " : "at ") + a.K} {a.St} at {a.U:0.00},{a.V:0.00} rot {a.Rot:0.00} right {gr?.X:0.00},{gr?.Y:0.00},{gr?.Z:0.00} left {gl?.X:0.00},{gl?.Y:0.00},{gl?.Z:0.00} «{(a.H != null ? life.Says(a.H) : life.Says(a.F))}»"); } return;
            }
            if (word.StartsWith("#wait:")) { for (float t = 0, till = float.Parse(word.Substring(6), CultureInfo.InvariantCulture); t < till; t += dt) Step(dt); return; }      // so many seconds go by
            if (word.StartsWith("#aboard"))      // step U1237: on the expedition's ship; #aboard[:SECONDS of sailing[,SIGHT[,LOG]]]
            {
                var q = word.Contains(":") ? word.Substring(8).Split(',') : new string[0]; double sail = q.Length > 0 ? double.Parse(q[0], System.Globalization.CultureInfo.InvariantCulture) : 400; var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var y = UnityEngine.Object.FindFirstObjectByType<LandView>().Voyage; for (double t = 0; t < sail; t += .1) y.Update(.1); Console.WriteLine("aboard: " + y.St + " " + y.TripLine() + " at " + y.X.ToString("0.0") + "," + y.Z.ToString("0.0") + " of " + (y.Path == null ? 0 : y.Path.Count) + " way " + y.Pi);
                typeof(EarthTool).GetMethod("GoAboard", ALL).Invoke(tool, new object[] { q.Length > 2 }); if (q.Length > 1 && int.Parse(q[1]) >= 0) typeof(EarthTool).GetMethod("YardStep", ALL).Invoke(tool, new object[] { int.Parse(q[1]) }); return;
            }
            if (word == "#bake" || word.StartsWith("#bake:"))      // step U1242: baking in the bakery; #bake[:STAGE[,BASE[,SECONDS[,BAKED]]]]: STAGE 0 the dough half kneaded, 1 on the table with its ornaments, 2 in the oven until BAKED (1 = brown), 3 done; BASE 0 loaf, 1 pie, 2 kalach; then SECONDS go by
            {
                var all = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var h = all.Bakehour; var q = word.Length > 6 ? word.Substring(6).Split(',') : new string[0]; if (!h.On) { var b = all.Sites.List.Find(x => x.T == "bakery" && x.Done); if (b == null) { Console.WriteLine("bake: no bakery"); return; } typeof(EarthTool).GetMethod("PlayAt", ALL).Invoke(tool, new object[] { Amusements.Do.Bake, b }); for (float t = 0; t < 12 && !h.On; t += dt) Step(dt); }
                int stage = q.Length > 0 ? int.Parse(q[0]) : 0; for (int k = 0; k < 400 && h.On && h.St == Bakehour.Stage.Knead && (stage > 0 || h.Kneaded < .5); k++) { h.Stroke(.018 * Math.Sin(k * .5), .012 * Math.Cos(k * .5)); Step(dt); }
                if (stage > 0)
                {
                    int form = q.Length > 1 ? int.Parse(q[1]) : 0; h.Base((Ownbread.Base)form); void On(Ownbread.Bit what, double r, double a) { h.Bit = what; h.Touch(r, a); Step(dt); h.Touch(r, a + .01); Step(dt); h.Lift(); } if (form == 0) { On(Ownbread.Bit.Plait, .050, 0); On(Ownbread.Bit.Ear, .034, 0); On(Ownbread.Bit.Flower, .020, .4); On(Ownbread.Bit.Rose, 0, 0); } else if (form == 1) { On(Ownbread.Bit.Leaf, .031, 0); On(Ownbread.Bit.Bird, .016, .3); On(Ownbread.Bit.Curl, .050, 0); } else { On(Ownbread.Bit.Leaf, .046, 0); On(Ownbread.Bit.Berry, .032, .1); On(Ownbread.Bit.Poppy, .040, .1); }
                }
                if (stage > 1) { h.Bake(); double till = q.Length > 3 ? Num(q[3]) : 1; for (float t = 0; t < 40 && h.St == Bakehour.Stage.Oven && h.Now.Baked < till; t += dt) Step(dt); } if (stage > 2) { h.Take(); for (float t = 0; t < 6 && h.St == Bakehour.Stage.Oven; t += dt) Step(dt); }
                for (float t = 0; t < (q.Length > 2 ? Num(q[2]) : 1.5f); t += dt) Step(dt); Console.WriteLine("bake: " + h.St + " " + h.Headline + ": " + h.Tells() + " " + h.Saved); return;
            }
            if (word == "#treat" || word.StartsWith("#treat:"))      // step U1243: what #bake:3 has brought out goes to a household; #treat[:SECONDS[,AGE[,NTH]]]: then SECONDS go by; AGE: as if it had been brought so many seconds before; NTH of those who can be given it
            {
                var all = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 7 ? word.Substring(7).Split(',') : new string[0]; typeof(EarthTool).GetMethod("OpenTreat", ALL).Invoke(tool, new object[] { all.Bakehour }); var to = (List<Building>)typeof(EarthTool).GetField("giftTo", ALL).GetValue(tool); if (to == null || to.Count == 0) { Console.WriteLine("treat: nobody"); return; }
                var b = to[Math.Min(to.Count - 1, q.Length > 2 ? int.Parse(q[2]) : 0)]; typeof(EarthTool).GetMethod("GiveLoaf", ALL).Invoke(tool, new object[] { all.Bakehour, b }); if (q.Length > 1) { var t = Treatloaf.Read(b.Loaf); b.Loaf = Treatloaf.Of(t.Bread, t.Since - (long)Num(q[1])); } for (float t = 0; t < (q.Length > 0 ? Num(q[0]) : 4); t += dt) Step(dt); Console.WriteLine($"treat: {b.I},{b.J} of {to.Count} {b.Loaf} gone {Treatloaf.Read(b.Loaf).Gone(Construction.Clock())}: {all.AtHome?.Words()}"); return;
            }
            if (word == "#pot" || word.StartsWith("#pot:"))      // step U1234: at the potter's wheel; #pot:FORM[,GLAZE,PATTERN[,STAGE[,SECONDS]]]: FORM 0 a lump, 1 a vase, 2 a bowl, 3 a jug, 4 a goblet
            {
                var all = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var p = all.Pottery; if (!p.On) { int at = Array.FindIndex(all.Land.Obj, k => k == Folk.T_POTTER); Console.WriteLine($"pot: the wheel at {at % all.Land.W},{at / all.Land.W}"); if (at < 0) return; typeof(EarthTool).GetMethod("SitAtWheel", ALL).Invoke(tool, new object[] { at }); } var q = word.Length > 5 ? word.Substring(5).Split(',').Select(t => t.Trim()).ToArray() : new string[0];
                if (q.Length > 0) { if (p.St != Pottery.Stage.Shape) p.Again(); var moves = new[] { new (double, double, double)[0], new[] { (.9, 0.0, .07), (.9, -.022, 0), (.35, .012, 0), (1.0, .016, 0) }, new[] { (1.0, .030, 0.0), (.7, .018, 0), (.1, -.020, 0) }, new[] { (.9, 0, .05), (.3, .022, 0.0), (.8, -.030, 0), (1.0, .006, 0) }, new[] { (.9, 0, .06), (.3, -.034, 0.0), (.9, .018, 0), (.05, .012, 0) } }[int.Parse(q[0])]; foreach (var (t, o, up) in moves) for (int k = 0; k < 20; k++) { p.Draw(t, o / 20, up / 20); Step(dt); } }
                if (q.Length > 2) { p.Ready(); p.Glaze(int.Parse(q[1])); p.Motif(int.Parse(q[2])); } var aim = q.Length > 3 ? Enum.Parse<Pottery.Stage>(q[3]) : p.St; if (aim == Pottery.Stage.Kiln || aim == Pottery.Stage.Done) p.Fire(); for (float t = 0; t < 20 && p.St != aim; t += dt) Step(dt); for (float t = 0; t < (q.Length > 4 ? Num(q[4]) : 1); t += dt) Step(dt); Console.WriteLine("pot: " + p.St + " " + p.Headline + ": " + p.Tells() + " who " + (p.Who != null) + " " + p.Saved); return;
            }
            if (word == "#balloon" || word.StartsWith("#balloon:"))      // step U1240: the flight in the balloon; #balloon[:CELLS or @SIGHT[,WITHIN[,HIGH[,SECONDS[,YAW,TILT]]]]]: so far along the way (-1: as it rises; @light: where it is told of that), WITHIN 1: seen from the basket, HIGH cells over the sea; then SECONDS go by; YAW from the course, TILT: how one looks
            {
                var all = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var sky = all.Skyride; if (!sky.On) { var tent = all.Sites.List.Find(b => b.T == Skyride.KIND && b.Done); if (tent != null) typeof(EarthTool).GetMethod("Ascend", ALL).Invoke(tool, new object[] { tent }); } if (!sky.On) { Console.WriteLine("balloon: none"); return; } var q = word.Length > 9 ? word.Substring(9).Split(',') : new string[0];
                if (q.Length > 2) sky.Goal = Num(q[2]); if (q.Length > 0 && q[0] != "-1") sky.Skip(q[0][0] == '@' ? sky.Sights.Find(p => p.Key == q[0].Substring(1)).S - 2 : Num(q[0])); if (q.Length > 1) typeof(EarthTool).GetField("skyWithin", ALL).SetValue(tool, q[1] == "1"); void Look() { if (q.Length < 6) return; typeof(EarthTool).GetField("skyLooks", ALL).SetValue(tool, 5f); typeof(EarthTool).GetField("skyYaw", ALL).SetValue(tool, sky.Course() + (double)Num(q[4])); typeof(EarthTool).GetField("skyTilt", ALL).SetValue(tool, (double)Num(q[5])); } Look();
                for (float t = 0; t < (q.Length > 3 ? Num(q[3]) : 2); t += dt) { Look(); Step(dt); } Console.WriteLine($"balloon: lawn {sky.C % all.Land.W},{sky.C / all.Land.W}; {sky.Long:0} cells, at {sky.S:0.0} {sky.St}, {sky.Bx:0.0},{sky.By:0.0},{sky.Bz:0.0}, {sky.Metres:0} m, speed {sky.V:0.00}, guests {sky.Guests.Count}, tells {sky.Now?.Key}, sights {string.Join(" ", sky.Sights.Select(p => p.Key + "@" + p.S.ToString("0")))}"); return;
            }
            if (word == "#harp" || word.StartsWith("#harp:"))      // step U1244: the table harp; #harp[:TUNE[,NOTES[,SECONDS]]]: TUNE −1 free, −2 what is offered, so many notes at the pace of the song (999: to the end), then so long nothing
            {
                var all = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var q = word.Length > 6 ? word.Substring(6).Split(',') : new string[0]; typeof(EarthTool).GetMethod("PlayHarp", ALL).Invoke(tool, new object[] { q.Length > 0 ? int.Parse(q[0]) : -2 }); var lawn = all.Songlawn; if (!lawn.On) { Console.WriteLine("harp: none"); return; } var p = lawn.Play; for (float t = 0; t < 1.4f; t += dt) Step(dt); var touch = typeof(EarthTool).GetMethod("Plucked", ALL);
                int notes = q.Length > 1 ? int.Parse(q[1]) : 0; for (int k = 0; k < notes && !p.Ended; k++) { int s = p.Free ? (k * 3 + k / 4) % p.Strings.Length : p.Next; double wait = p.Free ? .5 : p.Tune.Steps[p.At].Long * 60 / p.Tune.Song.Tempo; touch.Invoke(tool, new object[] { p, s, false }); if (k == notes - 1) break; for (double t = 0; t < wait; t += dt) Step(dt); } for (float t = 0; t < (q.Length > 2 ? Num(q[2]) : .1f); t += dt) Step(dt);
                Console.WriteLine($"harp: at {lawn.C % all.Land.W},{lawn.C / all.Land.W} face {lawn.Face:0.00}; {p.Tune?.Name ?? "free"}, note {p.At}, {p.Strings.Length} strings, pace {p.Pace:0.00}, mood {p.Mood:0.00}, beat {p.Beat:0.0}, slips {p.Slips}, people {lawn.Actors.Count}: {string.Join(" ", lawn.Actors.Select(o => o.Does + "@" + o.L.ToString("0.00") + "," + o.D.ToString("0.00") + "," + o.W.ToString("0.0")))}"); return;
            }
            if (word.StartsWith("#pluck:"))      // step U1245: #pluck:NOTES[,GAP]: so many strings of the harp that is played, so many seconds apart (each third one comes sooner)
            {
                var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var p = UnityEngine.Object.FindFirstObjectByType<LandView>().Songlawn.Play; var q = word.Substring(7).Split(','); double gap = q.Length > 1 ? Num(q[1]) : .45; var touch = typeof(EarthTool).GetMethod("Plucked", ALL); int[] tune = { 2, 4, 5, 4, 7, 5, 4, 2, 3, 4, 5, 7, 8, 7, 5, 4 };
                for (int k = 0; k < int.Parse(q[0]) && p != null; k++) { touch.Invoke(tool, new object[] { p, p.Tune != null && p.Next >= 0 ? p.Next : tune[k % tune.Length], false }); for (double t = 0; t < (k % 4 == 1 || k % 4 == 2 ? gap / 2 : gap); t += dt) Step(dt); } var owns = UnityEngine.Object.FindFirstObjectByType<LandView>().Owns; Console.WriteLine($"plucked: {p?.Plucks}, kept {owns?.Saved}"); return;
            }
            if (word == "#kite" || word.StartsWith("#kite:"))      // step U1239: the player's kite; #kite[:SECONDS[,SIDE,STEEP[,LENGTH[,ABOVE]]]]: after the start so long towards that place in the sky (radians), on so long a string, ABOVE 1: seen from over the kite
            {
                var all = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var kite = all.Kite; if (!kite.On) typeof(EarthTool).GetMethod("FlyKite", ALL).Invoke(tool, new object[] { null }); if (!kite.On) { Console.WriteLine("kite: none"); return; } var q = word.Length > 6 ? word.Substring(6).Split(',') : new string[0]; for (float t = 0; t < 3.4f && !kite.Up; t += dt) Step(dt);
                if (q.Length > 4) typeof(EarthTool).GetField("kiteAbove", ALL).SetValue(tool, q[4] == "1"); if (q.Length > 3) while (kite.Goal < Num(q[3]) - 1.3f ? kite.Longer(1) : kite.Goal > Num(q[3]) + 1.3f && kite.Longer(-1)) { } for (float t = 0; t < (q.Length > 0 ? Num(q[0]) : 1); t += dt) { if (q.Length > 2) { double a = kite.Face + Num(q[1]), e = Num(q[2]); kite.Steer(new[] { Math.Sin(a) * Math.Cos(e), Math.Sin(e), Math.Cos(a) * Math.Cos(e) }); } Step(dt); }
                Console.WriteLine($"kite: {Doings.NameOf(kite.Flier)} at {kite.C % all.Land.W},{kite.C / all.Land.W} wind {kite.Face:0.00}, side {kite.Azimuth:0.00} steep {kite.Steep:0.00} string {kite.L:0.0} high {kite.Metres:0} m, speed {kite.Speed:0.0}, roll {kite.Roll:0.00}, look on {kite.Lookers.Count}"); return;
            }
            if (word == "#bed" || word.StartsWith("#bed:"))      // step U1238: at a flower bed; #bed:MIX[,SECONDS[,WAIT]]: MIX which planting (-1: as it is), SECONDS sown so long ago (without them it is still being planned)
            {
                var all = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); if (all.Bedside == null) { all.Beds.Calls(out int at); Console.WriteLine($"bed: at {at % all.Land.W},{at / all.Land.W}, of them {Enumerable.Range(0, all.Land.N).Count(c => Ownbed.Can(all.Land, c))}"); if (at < 0) return; all.PickedCell = at; typeof(EarthTool).GetMethod("TendBed", ALL).Invoke(tool, new object[] { at }); } var p = all.Bedside; var q = word.Length > 5 ? word.Substring(5).Split(',').Select(t => t.Trim()).ToArray() : new string[0];
                if (q.Length > 0 && int.Parse(q[0]) >= 0) { p.Replan(); p.Plan = Ownbed.Mixed(int.Parse(q[0])); } if (q.Length > 1) { p.Sow(); if (p.Bed != null) p.Bed.Sown -= (long)Num(q[1]); } for (float t = 0; t < (q.Length > 2 ? Num(q[2]) : 1.5f); t += dt) Step(dt); Console.WriteLine("bed: " + (p.Plans ? "planned " + string.Concat(p.Plan) : all.Beds.Headline(p.Bed) + ": " + all.Beds.Tells(p.Bed)) + " side " + p.Side.ToString("0.00")); return;
            }
            if (word.StartsWith("#scope:"))      // step U1218: the telescope turned to the K-th thing (Core/Eyepiece); #scope:-1: all of them found
            {
                var scope = (TerraMir.Core.Eyepiece)typeof(EarthTool).GetField("scope", ALL).GetValue(UnityEngine.Object.FindFirstObjectByType<EarthTool>()); int k = int.Parse(word.Substring(7)); if (scope == null) { Console.WriteLine("nobody looks through the telescope"); return; } if (k < 0) scope.Found = (1 << TerraMir.Core.Eyepiece.KINDS) - 1; else { scope.X = TerraMir.Core.Eyepiece.SKY[k][0] + .3; scope.Y = TerraMir.Core.Eyepiece.SKY[k][1] - .15; } for (float t = 0; t < 4; t += dt) Step(dt); return;
            }
            if (word.StartsWith("#snaps"))      // step U1219: «Мои снимки» over the chronicle; #snaps:K: the K-th of them large
            {
                var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); typeof(EarthTool).GetMethod("OpenJournal", ALL).Invoke(tool, null); typeof(EarthTool).GetField("chronOpen", ALL).SetValue(tool, true); typeof(EarthTool).GetMethod("OpenSnaps", ALL).Invoke(tool, null); if (word.Length > 7) typeof(EarthTool).GetField("snapsBig", ALL).SetValue(tool, Snapshots.All[int.Parse(word.Substring(7))]); for (int k = 0; k < 40; k++) Step(dt); return;
            }
            if (word.StartsWith("#parts:"))      // step U1220: the pieces of which a building's model consists: #parts:KIND[,LEAST]: where each lies in the model's own space, how many triangles it has
            {
                var q = word.Substring(7).Split(','); var town = UnityEngine.Object.FindFirstObjectByType<LandView>().Sites; var sites = UnityEngine.Object.FindFirstObjectByType<SiteView>(); var b = town.List.Find(o => o.T == q[0]); var call = new object[] { typeof(SiteView).GetMethod("Called", ALL).Invoke(sites, new object[] { b }), null }; typeof(SiteView).GetMethod("Whole", ALL).Invoke(sites, call); var m = (Mesh)call[1]; var pt = m.vertices; var tri = m.triangles; var root = new int[pt.Length]; var seen = new Dictionary<(int, int, int), int>(); double least = q.Length > 1 ? Num(q[1]) : .2;
                for (int k = 0; k < pt.Length; k++) { root[k] = k; var key = ((int)Math.Round(pt[k].x * 2000), (int)Math.Round(pt[k].y * 2000), (int)Math.Round(pt[k].z * 2000)); if (seen.TryGetValue(key, out int same)) root[k] = same; else seen[key] = k; } int Root(int k) { while (root[k] != k) k = root[k] = root[root[k]]; return k; } for (int t = 0; t < tri.Length; t += 3) { root[Root(tri[t + 1])] = Root(tri[t]); root[Root(tri[t + 2])] = Root(tri[t]); }
                Console.WriteLine($"{call[0]} at {b.I},{b.J}, {tri.Length / 3} triangles"); foreach (var g in Enumerable.Range(0, pt.Length).GroupBy(Root)) { double x0 = g.Min(k => pt[k].x), x1 = g.Max(k => pt[k].x), y0 = g.Min(k => pt[k].y), y1 = g.Max(k => pt[k].y), z0 = g.Min(k => -pt[k].z), z1 = g.Max(k => -pt[k].z); if (Math.Max(x1 - x0, Math.Max(y1 - y0, z1 - z0)) >= least) Console.WriteLine($"  part x {x0:0.000}..{x1:0.000} y {y0:0.000}..{y1:0.000} z {z0:0.000}..{z1:0.000} corners {g.Count()}"); } return;
            }
            if (word == "#ways") { var w = UnityEngine.Object.FindFirstObjectByType<CameraRig>().Walk; Console.WriteLine($"yaw {w.Yaw:0.00} pitch {w.Pitch:0.00} dist {w.Dist:0.00} lift {w.Lift:0.00}"); for (double p = .45; p < 1.3; p += .27) { var l = $"pitch {p:0.00}:"; for (int k = 0; k < 12; k++) { double y = k * Math.PI / 6, c = Math.Cos(p); l += $" {w.Open(w.X, w.Y, w.Z, Math.Sin(y) * c, Math.Sin(p), Math.Cos(y) * c, 2.6):0.0}"; } Console.WriteLine(l); } { var cost = typeof(Stroll).GetMethod("Cost", ALL); var veil = typeof(Stroll).GetMethod("Veiled", ALL); foreach (double p in new[] { .72, .98 }) { var l = $"cost {p:0.00}:"; for (int k = 0; k < 16; k++) l += $" {k * Math.PI / 8:0.0}={(double)cost.Invoke(w, new object[] { k * Math.PI / 8, p }):0.0}+{(double)veil.Invoke(w, new object[] { k * Math.PI / 8, p }):0.0}"; Console.WriteLine(l); } } foreach (double yw in new[] { 0, .8, 1.37, 1.6, 2.4 }) { double p = .85, d = w.Dist, ex = w.X + d * Math.Cos(p) * Math.Sin(yw), ey = w.Y + d * Math.Sin(p), ez = w.Z + d * Math.Cos(p) * Math.Cos(yw); var l = $"hit {yw}:"; for (int k = 0; k < 5; k++) { double tx = w.X + (k == 4 ? 0 : (k & 1) * 2 - 1) * 1.32, tz = w.Z + (k == 4 ? 0 : (k >> 1) * 2 - 1) * .64, dx = tx - ex, dy = w.Y - .07 - ey, dz = tz - ez, n = Math.Sqrt(dx * dx + dy * dy + dz * dz), o = w.Open(ex, ey, ez, dx / n, dy / n, dz / n, n); l += o < n - .01 ? $" [{k} {ex + dx / n * o:0.00},{ey + dy / n * o:0.00},{ez + dz / n * o:0.00}]" : " -"; } Console.WriteLine(l + $" from {w.X:0.00},{w.Y:0.00},{w.Z:0.00}"); } return; }      // step U1187: how far the camera could go on each side
            if (word.StartsWith("#cut:")) { var q = word.Substring(5).Split(',').Select(Num).ToArray(); var town = UnityEngine.Object.FindFirstObjectByType<LandView>().Sites; var sites = UnityEngine.Object.FindFirstObjectByType<SiteView>(); var b = town.List.Find(o => o.T == "house" && o.I == (int)q[0] && o.J == (int)q[1]); Console.WriteLine("opened: " + sites.OpenUp(b)); for (float t = 0; t < (q.Length > 2 ? q[2] : 2.5); t += dt) Step(dt); return; }      // step U1187: the roof is taken off a house, so many seconds long
            if (word == "#topped") { Topped.Now(UnityEngine.Object.FindFirstObjectByType<LandView>()); for (float t = 0; t < (soon > 0 ? soon : .5f); t += dt) Step(dt); return; }      // step U1088; soon= tells how long after it the picture is taken
            if (word.StartsWith("#clock:")) { var town = UnityEngine.Object.FindFirstObjectByType<LandView>().Sites; var was = town.NowSeconds; var ms = town.Folk.Bay.NowMs; long by = long.Parse(word.Substring(7)); town.NowSeconds = () => was() + by; town.Folk.Bay.NowMs = () => ms() + by * 1000.0; for (int k = 0; k < 8; k++) Step(dt); return; }   // step U860: the phone's clock is put on or back by so many seconds
            if (word.StartsWith("#done:")) { var town = UnityEngine.Object.FindFirstObjectByType<LandView>().Sites; var what = town.List.Find(b => b.T == word.Substring(6)); if (what.Ruin) { what.Ruin = what.Done = false; what.Prog = 1; } town.Finish(what); for (int k = 0; k < 4; k++) Step(dt); return; }   // a building of a kind is finished now
            if (word.StartsWith("#old:")) { typeof(EarthTool).GetMethod("ToPlace", ALL).Invoke(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), new object[] { int.Parse(word.Substring(5)) }); for (float t = 0; t < 2; t += dt) Step(dt); return; }   // the card of an old place
            if (word == "#told") { typeof(EarthTool).GetMethod("ShowTiding", ALL).Invoke(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), null); for (float t = 0; t < 2.5f; t += dt) Step(dt); return; }   // a touch on the message that is on the screen
            if (word.StartsWith("#see")) { See(word.Substring(4), dt); return; }
            // #strolls:SECONDS,K,T (step U909): the same walks as strolls=SECONDS, up to the time T of the K-th
            if (word.StartsWith("#book:"))   // #book:GROUP[,Y]: the notebook at one of its sections, scrolled so many pixels down (step U911)
            {
                var q = word.Substring(6).Split(',').Select(Num).ToArray(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); typeof(EarthTool).GetMethod("OpenBook", ALL).Invoke(tool, null); typeof(EarthTool).GetField("bookGroup", ALL).SetValue(tool, (int)q[0]); Step(dt); typeof(EarthTool).GetField("groupScroll", ALL).SetValue(tool, new Vector2(0, q.Length > 1 ? (float)q[1] : 0)); return;
            }
            if (word.StartsWith("#strolls:")) { var says = word.Substring(9).Split(','); Strolls(UnityEngine.Object.FindFirstObjectByType<LandView>(), UnityEngine.Object.FindFirstObjectByType<CameraRig>(), (float)Num(says[0]), int.Parse(says[1]), Num(says[2])); return; }
            // #kid (step U1017): a walk beside the first child who is out of doors; #kid:home: beside a child who goes in a second later
            if (word.StartsWith("#kid"))
            {
                var kids = UnityEngine.Object.FindFirstObjectByType<LandView>().Kids.List; var h = kids.Find(o => o.B != null && o.Ok && o.Grow > .9); if (h == null) { Console.WriteLine("no child is out"); return; }
                typeof(EarthTool).GetMethod("BeginStroll", ALL).Invoke(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), new object[] { null, h }); for (int q = 0; q < 120; q++) Step(1 / 30f);
                if (word == "#kid:home") { h.St = "in"; h.Grow = 0; for (int q = 0; q < 45; q++) { Step(1 / 30f); if (q < 5) { h.St = "in"; h.Grow = 0; } } } return;
            }
            if (word.StartsWith("#meet:")) { var valley = UnityEngine.Object.FindFirstObjectByType<LandView>(); bool got = false; valley.Touch.Answer = hit => got = hit; valley.Touch.Another(k => valley.Notebook.List[k].k == word.Substring(6)); Step(dt); Step(dt); if (got) UnityEngine.Object.FindFirstObjectByType<CameraRig>().FlyTo((float)valley.Touch.X, (float)valley.Touch.Z, 7); else Console.WriteLine("no " + word); for (int k = 0; k < 20; k++) Step(.1f); return; }      // #meet:KEY (step U930): its card opens and the camera goes to it
            if (word.StartsWith("#go:")) { var valley = UnityEngine.Object.FindFirstObjectByType<LandView>(); var by = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); bool got = false; valley.Touch.Answer = hit => got = hit; valley.Touch.Another(k => valley.Notebook.List[k].k == word.Substring(4)); Step(dt); Step(dt); if (!got) Console.WriteLine("no " + word); typeof(EarthTool).GetMethod("BeginStrollSight", ALL).Invoke(by, null); Step(dt); return; }      // #go:KEY (step U877): beside the nearest of an entry of the notebook
            if (word == "#ready")      // while a building is placed or moved: the outline goes to the nearest place that the residents could make ready, with trees and with uneven ground (step U898)
            {
                var valley = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); object Of(string f) => typeof(EarthTool).GetField(f, ALL).GetValue(tool); string kind = (string)Of("placeKind"); var goes = (Building)Of("placeMove"); if (kind == null) { Console.WriteLine("nothing is placed"); return; }
                int pi = (int)Of("placeI"), pj = (int)Of("placeJ"); Groundwork.Plan best = null; double bd = 1e9; for (int j = pj - 16; j <= pj + 16; j++) for (int i = pi - 16; i <= pi + 16; i++) { double d = Math.Pow(i - pi, 2) + Math.Pow(j - pj, 2); if (d >= bd || valley.Groundwork.Of(kind, i, j, goes) is not Groundwork.Plan p || p.Clear.Count == 0 || p.Stone == 0) continue; bd = d; best = p; }
                if (best == null) { Console.WriteLine("no place to be made ready"); return; } Console.WriteLine($"to be made ready: {best.I},{best.J}: {valley.Groundwork.Words(best)}"); typeof(EarthTool).GetMethod("SetHouse", ALL).Invoke(tool, new object[] { best.I + 1.0, best.J + 1.0 }); typeof(EarthTool).GetMethod("Lay", ALL).Invoke(tool, new object[] { best.I + 1f, best.J + 1f, 15f, .1f }); for (float t = 0; t < 1.5f; t += dt) Step(dt); return;
            }
            if (word is "#tree" or "#rock" or "#bush" or "#decor" || word.StartsWith("#decor:")) { On(word, dt); return; }
            var v = UnityEngine.Object.FindFirstObjectByType<LandView>(); var r = UnityEngine.Object.FindFirstObjectByType<CameraRig>(); r.dist = 14;
            if (word[1] == 'c') { var h = v.Kids.List.Where(q => q.B != null && q.Ok).Skip(int.Parse(word.Substring(2))).FirstOrDefault(); if (h == null) { Console.WriteLine("no such child: " + word); return; } r.tx = (float)h.X; r.tz = (float)h.Z; v.PickedKid = h; }
            else if (word == "#away")
            {
                var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var pause = typeof(EarthTool).GetMethod("OnApplicationPause", ALL); pause.Invoke(tool, new object[] { true });
                Console.WriteLine("planned: " + Phone.Planned.Count); foreach (var q in Phone.Planned) Console.WriteLine("  " + DateTimeOffset.FromUnixTimeSeconds(q.At).ToString("dd HH:mm") + " " + q.Text); pause.Invoke(tool, new object[] { false }); return;
            }
            else if (word == "#wish") { if (v.Wishes.Now == null || v.Wishes.Now.bt == "") for (int n = 0; n < 40; n++) { var w = v.Wishes.Make(); if (w != null && w.bt != "") { v.Wishes.Set(w); break; } } var q = v.Wishes.Now; if (q == null || q.bt == "") { Console.WriteLine("no wish"); return; } r.tx = q.i + 1; r.tz = q.j - 3; }
            else if (word.StartsWith("#paint:")) { var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var b = (Building)typeof(EarthTool).GetField("selB", ALL).GetValue(tool); var q = word.Substring(7).Split(',').Select(int.Parse).ToArray(); b.Wall = q[0]; b.Roof = q[1]; Console.WriteLine("painted: " + Construction.DisplayName(b) + $" at {b.I},{b.J}; camera {r.tx:0.0},{r.tz:0.0},{r.dist:0.0}"); }   // #paint:WALL,ROOF: the building whose panel is open (step U856)
            else if (word.StartsWith("#wear:"))   // #wear:HAIR,GARB,CLOTH: whom «Имя и наряд» shows (step U854)
            {
                var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var w = word.Substring(6).Split(',').Select(int.Parse).ToArray(); int k = (int)typeof(EarthTool).GetField("dressK", ALL).GetValue(tool); bool kid = (bool)typeof(EarthTool).GetField("dressKid", ALL).GetValue(tool); var o = Figure.Of(k, kid); Wardrobe.Wear(k, kid, w[0], Wardrobe.Tint(w[0], o.HairCol), o.Skin, w[1], Wardrobe.CLOTHS[w[2]]); Console.WriteLine("wears: " + Wardrobe.HAIR_NAMES[w[0]] + ", " + Wardrobe.GARB_NAMES[w[1]]);
            }
            else if (word.StartsWith("#b:"))   // #b:KIND: the panel of the first building of that kind (#b:KIND?: one that is still being built, #b:KIND!: a ruin)
            {
                bool site = word.EndsWith("?"), old = word.EndsWith("!"); string kind = word.Substring(3).TrimEnd('?', '!'); var b = v.Sites.List.Find(q => q.T == kind && (old ? q.Ruin : !q.Ruin && q.Done == !site)); if (b == null) { Console.WriteLine("no such building: " + word); return; }
                r.tx = b.I + 1; r.tz = b.J + 1; typeof(EarthTool).GetField("selB", ALL).SetValue(UnityEngine.Object.FindFirstObjectByType<EarthTool>(), b);
            }
            else if (word == "#voyage") { var y = v.Voyage; y.St = "land"; y.Wait = 9999; y.X = 4.5; y.Z = 46; y.Rot = 1.2; r.tx = 4.5f; r.tz = 46; }      // step U882: the ship of the voyages at sea, as it looks
            else if (word == "#ship") { for (float t = 0; t < 600 && v.Ship.St != "dock"; t += .1f) { if (v.Ship.St == "away") v.Ship.T = 0; v.Ship.Update(.1); } if (v.Ship.St != "dock") { Console.WriteLine("no ship: " + v.Ship.MarketLine()); return; } r.tx = (float)v.Ship.X; r.tz = (float)v.Ship.Z; }
            else { var f = v.Folk.People[int.Parse(word.Substring(1))]; r.tx = (float)f.X; r.tz = (float)f.Z; v.Picked = f; }
            for (float t = 0; t < .5f; t += dt) Step(dt); return;
        }
        if (word.StartsWith("!"))   // !x,y: a press on the interface at a point, for a button without words
        {
            var q = word.Substring(1).Split(',').Select(Num).ToArray(); var p = new Vector2((float)q[0], (float)q[1]); Engine.Gui(EventType.MouseDown, p); Engine.Gui(EventType.MouseUp, p); for (float t = 0; t < .5f; t += dt) Step(dt); return;
        }
        if (word.Length > 1 && word[0] != '#') word = word.Replace('_', ' ');      // the options of a run hold no spaces
        bool Is(GUI.Item q) => q.on && q.text != null && (q.text.Contains(word) || q.tip != null && q.tip.Contains(word)) && q.clip.Contains(q.r.center); var hit = GUI.Out.LastOrDefault(q => q.kind == "button" && Is(q)); if (hit.text == null) hit = GUI.Out.LastOrDefault(Is); if (word.StartsWith("@")) { var at = word.Substring(1).Split(',').Select(Num).ToArray(); Touch((float)at[0], (float)at[1], dt); return; } if (hit.text == null) { Console.WriteLine("no button «" + word + "»; there are: " + string.Join(" | ", GUI.Out.Where(q => q.kind == "button").Select(q => (q.tip != null ? q.tip + " " : "") + q.text?.Replace("\n", "/")))); return; }
        Engine.Gui(EventType.MouseDown, hit.r.center); Engine.Gui(EventType.MouseUp, hit.r.center); if (soon > 0) { Step(.001f); Step(soon); return; } for (float t = 0; t < .5f; t += dt) Step(dt);
    }
    static float soon;   // soon=.05: the picture so long after the press, while a sheet still comes in (step U830)
    static void On(string word, float dt)
    {
        var v = UnityEngine.Object.FindFirstObjectByType<LandView>(); var L = v.Land; double bd = 1e9; float px = 0, py = 0; int which = -1;
        for (int c = 0; c < L.N; c++)
        {
            int k = L.Obj[c]; if (k == 0 || v.Lands.Hidden(c) || !(word == "#tree" ? k == Flora.T_TREE : word == "#rock" ? k == Flora.T_BOULDER : word == "#bush" ? k == Flora.T_BUSH || k == Flora.T_BUSH_EMPTY : word.Length > 7 ? k == int.Parse(word.Substring(7)) : k >= 10)) continue;
            double x = c % L.W + .5, z = c / L.W + .5; var p = Camera.main.WorldToScreenPoint(LandView.ToWorld(x + TerraMath.Wdx(x, z), L.CurY[c] + PlaceCard.Up(k), z + TerraMath.Wdz(x, z))); if (p.z <= 0 || p.x < 0 || p.y < 0 || p.x > Screen.width || p.y > Screen.height) continue;
            double d = Math.Pow(p.x - Screen.width / 2, 2) + Math.Pow(p.y - Screen.height / 2, 2); if (d < bd) { bd = d; px = p.x; py = Screen.height - p.y; which = c; }
        }
        if (bd > 1e8) { Console.WriteLine("none: " + word); return; } if (word.Length > 7) { v.PickedCell = which; Console.WriteLine($"the cell of {L.Obj[which]} at {which % L.W},{which / L.W}"); return; } Touch(px, py, .03f); Console.WriteLine($"touched at {(int)px},{(int)py}: " + (v.PickedCell >= 0 ? "the cell of " + L.Obj[v.PickedCell] : v.Touch.K >= 0 ? v.Notebook.List[v.Touch.K].n : v.Picked != null ? "a resident" : typeof(EarthTool).GetField("selB", ALL).GetValue(UnityEngine.Object.FindFirstObjectByType<EarthTool>()) is Building b ? "the building " + b.T : "nothing"));
    }
    static void Used()
    {
        var known = Mesh.Shown; foreach (var kind in Mesh.Every.Where(m => m != null && m.V.Length > 0).GroupBy(m => Kind(m.name ?? "")).OrderByDescending(g => g.Sum(m => (long)m.V.Length)).Take(14))
        {
            var drawn = kind.Where(m => known.Contains(m)).ToList(); Console.WriteLine($"{kind.Key,-22} {kind.Count(),5} models, {kind.Sum(m => (long)m.V.Length) / 1000,6} thousand corners; drawn: {drawn.Count,5}, {drawn.Sum(m => (long)m.V.Length) / 1000,6} thousand");
        }
        Console.WriteLine("asleep: " + Forge.Asleep + ", woken: " + Forge.Woken + "; made and never drawn: " + string.Join(", ", Mesh.Every.Where(m => m != null && m.V.Length > 0 && (m.name ?? "").StartsWith("Building ") && !known.Contains(m)).GroupBy(m => m.name).OrderByDescending(g => g.Sum(m => m.V.Length)).Take(40).Select(g => g.Key.Substring(9) + (g.Count() > 1 ? "×" + g.Count() : "") + " " + g.Sum(m => m.V.Length))));
        static string Kind(string n) { int at = n.IndexOf(' '); if (at < 0) return n; string rest = n.Substring(at + 1); int u = rest.IndexOf('_'); return n.Substring(0, at) + (rest.StartsWith("dec_") ? " dec" : ""); }
    }

    static int MANY = 20; static float WALKS = 1 / 30f;      // how many residents, and how long a frame is
    // step U923: whether the camera stands inside a house: over its cells, under its roof
    static bool Indoors(LandView v, Vector3 at)
    {
        TerraMath.Unwarp(at.x, -at.z, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!v.Land.Inb(i, j)) return false; int c = v.Land.Idx(i, j), b = v.Land.Bld[c]; if (b <= 0) return false; if (b > v.Sites.List.Count) return at.y < v.Land.CurY[c] + .8; var h = v.Sites.List[b - 1];      // a house of the neighbours (step U980)
        return h.Done && Array.IndexOf(ViewLine.AIRY, h.T) < 0 && Math.Min(Math.Min(gx - h.I, h.I + 2 - gx), Math.Min(gz - h.J, h.J + 2 - gz)) > .15 && at.y < v.Land.CurY[c] + .75 * v.GetComponent<SiteView>().Tall(h);
    }
    // step U1097: how deep a corner of the lens is in the ground: there the land has a hole, and one sees what lies under it
    static double Buried(LandView v, Camera cam)
    {
        var t = cam.transform; float n = cam.nearClipPlane, h = n * Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad * .5f), w = h * Screen.width / Mathf.Max(1, Screen.height); double most = 0;
        foreach (float a in new[] { -1f, 0, 1f }) foreach (float b in new[] { -1f, 0, 1f }) { var p = t.position + t.forward * n + t.right * (a * w) + t.up * (b * h); TerraMath.Unwarp(p.x, -p.z, out double gx, out double gz); if (v.Land.Inb((int)Math.Floor(gx), (int)Math.Floor(gz))) most = Math.Max(most, v.Land.SampleY(gx, gz) - p.y); }
        return most;
    }
    static void Strolls(LandView v, CameraRig rig, float seconds, int stay = -1, double until = 0)
    {
        var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var begin = typeof(EarthTool).GetMethod("BeginStroll", ALL); var all = new List<double>(); float dt = WALKS; int bad = 0, frames = 0, shuts = 0, hids = 0, nears = 0, behinds = 0, highs = 0, indoors = 0, askedAll = 0, cuts = 0; var culprits = new Dictionary<string, int>(); var cam = rig.GetComponent<Camera>();
        for (int k = 0; k < Math.Min(MANY, v.Folk.People.Count); k++)
        {
            var f = v.Folk.People[k]; begin.Invoke(tool, new object[] { f, null }); for (int q = 0; q < 45; q++) Step(dt); var was = rig.transform.position; var turned = rig.transform.rotation; double fast = 0, spin = 0, dist = 0, pitch = 0; int n = 0, inside = 0, near = 0, shut = 0, hid = 0, behind = 0; int high = 0, unseen = 0; var hiders = new Dictionary<string, int>(); double worst = 0, when = 0, most = 0, whenHigh = 0, off = 0, whenOff = 0; int gone = 0; var fasts = new List<double>(); int cut = 0; double cutMost = 0, whenCut = 0;
            for (float t = 0; t < seconds; t += dt)
            {
                bool ask = stay < 0 && (int)(t * 2) != (int)((t + dt) * 2); Rec.Keep = ask; Step(dt); Rec.Keep = false; if (rig.Walk == null || k == stay && t >= until) break; var at = rig.transform.position;
                if (ask) { askedAll++; Folk.Drawn(f, out double ax, out double ay, out double az); if (Before(cam, LandView.ToWorld(ax, ay + .24, az), .42) is string by) { unseen++; hiders[by] = hiders.GetValueOrDefault(by) + 1; culprits[by] = culprits.GetValueOrDefault(by) + 1; } } var r = rig.transform.rotation; double go = (at - was).magnitude / dt, turn = 2 * Math.Acos(Math.Min(1, Math.Abs(r.x * turned.x + r.y * turned.y + r.z * turned.z + r.w * turned.w))) * 180 / Math.PI / dt; was = at; turned = r; fast = Math.Max(fast, go); spin = Math.Max(spin, turn); fasts.Add(turn);
                n++; if (Indoors(v, at)) indoors++; dist += rig.Walk.Dist; pitch += rig.Walk.Pitch; if (rig.Walk.Dist < 1.2) near++; if (rig.Walk.Pitch > .9) { high++; if (rig.Walk.Pitch > most) { most = rig.Walk.Pitch; whenHigh = t; } } if (v.Open(at.x, at.y, -at.z, 0, 1, 0, .2) < .1) inside++;
                double deep = Buried(v, cam); if (deep > 0) { cut++; if (deep > cutMost) { cutMost = deep; whenCut = t; } }      // step U1097
                // step U909: how much of the picture is something close before the lens, and whether whoever is walked with can be seen
                double full = 0; for (int gx = -2; gx <= 2; gx++) for (int gy = -1; gy <= 1; gy++) { var u = (rig.transform.forward + rig.transform.right * (gx * .4f * .943f) + rig.transform.up * (gy * .6f * .4245f)).normalized; if (v.Open(at.x, at.y, -at.z, u.x, u.y, -u.z, 1.1) < 1.0) full += 1 / 15.0; }
                var fv = UnityEngine.Object.FindFirstObjectByType<FolkView>(); var th = (List<float>)typeof(Figures).GetField("there", ALL).GetValue(typeof(FolkView).GetField("figures", ALL).GetValue(fv)); var mt = ((Matrix4x4[])typeof(FolkView).GetField("mats", ALL).GetValue(fv))[k]; Folk.Drawn(f, out double gx2, out double gy2, out double gz2); double apart = (new Vector3(mt.m03, 0, mt.m13 * 0 + mt.m23) - new Vector3((float)gx2, 0, -(float)gz2)).magnitude; if (th[k] < .5f || apart > .4 || mt.m11 < .3) { gone++; if (gone % 20 == 1) Console.WriteLine($"  {Folk.Name(k)} at {t:0.0}: there {th[k]:0.0}, {apart:0.00} apart, size {mt.m11:0.00}, high {rig.Walk.Pitch:0.00}, {rig.Walk.Dist:0.0} away, {v.Doings.Now(f)}, {f.State} {v.Doings.SceneOf?.Invoke(f)?.GetType().Name}"); }
                if (full > .3) shut++; if (full > worst) { worst = full; when = t; } Folk.Drawn(f, out double hx, out double hy, out double hz); var to = LandView.ToWorld(hx, hy + .3, hz) - at; double tl = to.magnitude; double aside = Math.Acos(Math.Max(-1, Math.Min(1, Vector3.Dot(to, rig.transform.forward) / tl))) * 180 / Math.PI; if (aside > off) { off = aside; whenOff = t; } if (v.Open(at.x, at.y, -at.z, to.x / tl, to.y / tl, -to.z / tl, tl) < tl - .35) hid++; else if (v.Land.Around != null && v.Land.Around.Hide(at.x, at.y, -at.z, hx, hy + .3, hz) > .5) behind++;
            }
            if (k == stay) return; shuts += shut; hids += hid; cuts += cut; nears += near; behinds += behind; highs += high;
            if (n == 0) continue; fasts.Sort(); bad += inside; frames += n; Console.WriteLine($"{Folk.Name(k),-12} {f.State,-5} {v.Doings.Now(f),-36} {dist / n:0.0} away, {pitch / n:0.00} high; at most {fast:0.0} a second, turns {spin:0} (mostly under {fasts[n * 95 / 100]:0}) degrees; too near {near * 100 / n}%, among something {inside * 100 / n}%, up to {off:0}° off the middle at {whenOff:0.0}, from high above {high * 100 / n}% (most {most:0.00} at {whenHigh:0.0}), shut in {shut * 100 / n}% (worst {worst * 100:0}% at {when:0.0}), not seen {hid * 100 / n}%, in the ground {cut * 100 / n}% (most {cutMost:0.00} at {whenCut:0.0}), behind somebody {behind * 100 / n}%, hidden by {string.Join(", ", hiders.OrderByDescending(p => p.Value).Take(3).Select(p => p.Key + " " + p.Value))}");
        }
        Console.WriteLine($"walks: behind something drawn {100.0 * culprits.Values.Sum() / Math.Max(1, askedAll):0.0}% of {askedAll} looks: {string.Join(", ", culprits.OrderByDescending(p => p.Value).Take(24).Select(p => p.Key + " " + p.Value))}");
        rig.WalkEnd(); double of = 100.0 / Math.Max(1, frames); Console.WriteLine($"walks: among something {bad * of:0.0}%, too near {nears * of:0.0}%, shut in {shuts * of:0.0}%, not seen {hids * of:0.0}%, in the ground {cuts * of:0.0}%, behind somebody {behinds * of:0.0}%, from high above {highs * of:0.0}%, inside a house {indoors * of:0.0}% of {frames} pictures");
    }
    static void Beasts(LandView v, CameraRig rig, float seconds, int many, bool stay, string only)
    {
        var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var begin = typeof(EarthTool).GetMethod("BeginStrollSight", ALL); var t = v.Touch; var been = new HashSet<int>(); const float dt = 1 / 30f; int all = 0, bad = 0, unseen = 0, lost = 0, looks = 0, blind = 0, indoors = 0; var culprits = new Dictionary<string, int>(); var cam = rig.GetComponent<Camera>();
        for (int q = 0; q < many; q++)
        {
            t.Close(); bool found = false; t.Answer = hit => found = hit; var keys = only.Split(',', StringSplitOptions.RemoveEmptyEntries); for (int w = 0; w < (keys.Length > 0 ? 600 : 1) && !found; w++) { t.Another(k => !been.Contains(k) && (keys.Length > 0 ? keys.Contains(v.Notebook.List[k].k) : Company.Stays(v.Notebook.List[k].k))); Step(w > 0 ? .2f : dt); Step(dt); } if (!found) { if (keys.Length > 0) Console.WriteLine("never there: " + only); break; }
            been.Add(t.K); var e = v.Notebook.List[t.K]; begin.Invoke(tool, null); for (int c = 0; c < 45; c++) Step(dt); var was = rig.transform.position; var turned = rig.transform.rotation; double fast = 0, share = 0, off = 0, dist = 0, pitch = 0; int frames = 0, inside = 0, hid = 0, away = 0, asked = 0, behind = 0; var hiders = new Dictionary<string, int>(); string then = ""; double longest = 0, ended = -1; var spins = new List<double>(); 
            for (float s = 0; s < seconds; s += dt)
            {
                bool ask = (int)(s / 1.5f) != (int)((s + dt) / 1.5f); Rec.Keep = ask; Step(dt); Rec.Keep = false; if (rig.Walk == null || t.K < 0 || v.Notebook.List[t.K] != e) { lost++; ended = s; then = rig.Walk == null ? "the walk ended" : t.K < 0 ? "nobody" : v.Notebook.List[t.K].k; for (int c = 0; c < 60 && then != "the walk ended"; c++) Step(dt); break; } if (t.Gone > 0) { away++; longest = Math.Max(longest, t.Gone); } var at = rig.transform.position; var r = rig.transform.rotation; frames++; fast = Math.Max(fast, (at - was).magnitude / dt); spins.Add(2 * Math.Acos(Math.Min(1, Math.Abs(r.x * turned.x + r.y * turned.y + r.z * turned.z + r.w * turned.w))) * 180 / Math.PI / dt); was = at; turned = r;
                var to = LandView.ToWorld(t.X, t.Y, t.Z) - at; double l = to.magnitude, deg = Math.Acos(Math.Max(-1, Math.Min(1, Vector3.Dot(to, rig.transform.forward) / l))) * 180 / Math.PI; off = Math.Max(off, deg); share += t.Size / (2 * l * Math.Tan(23 * Math.PI / 180)); dist += rig.Walk.Dist; pitch += rig.Walk.Pitch;
                if (ask && t.Gone == 0) { asked++; if ((deg > 24 ? "aside" : Before(cam, LandView.ToWorld(t.X, t.Y, t.Z), t.Size)) is string by) { behind++; hiders[by] = hiders.GetValueOrDefault(by) + 1; culprits[by] = culprits.GetValueOrDefault(by) + 1; } }
                if (Indoors(v, at)) indoors++; if (v.Open(at.x, at.y, -at.z, 0, 1, 0, .2) < .1) inside++; if (deg > 24 || v.Open(at.x, at.y, -at.z, to.x / l, to.y / l, -to.z / l, l) < l - Math.Max(.45, t.Size)) hid++;
            }
            if (frames == 0) { Console.WriteLine($"{e.k,-14} {e.n}: gone at once"); continue; } spins.Sort(); all += frames; bad += inside; unseen += hid;
            Console.WriteLine($"{e.k,-14} {e.n,-26} at {t.X:0},{t.Z:0}, {t.Size:0.00} large, {dist / frames:0.0} away, {pitch / frames:0.00} high, {share * 100 / frames:0}% of the picture, up to {off:0}° off; at most {fast:0.0} a second, turns {spins[spins.Count - 1]:0} (mostly under {spins[spins.Count * 95 / 100]:0}); among something {inside * 100 / frames}%, not seen {hid * 100 / frames}%{(ended >= 0 ? $", lost after {ended - SightTouch.AWAY:0.0}, then {then}" : "")}{(away > 0 ? $", away {away * 100 / frames}%, up to {longest:0.0} s" : "")}{(behind > 0 ? $", BEHIND {behind * 100 / asked}%: {string.Join(", ", hiders.OrderByDescending(p => p.Value).Take(3).Select(p => p.Key + " " + p.Value))}" : "")}"); looks += asked; blind += behind;
        }
        if (!stay) rig.WalkEnd(); Console.WriteLine($"beside {been.Count} animals: inside a house {indoors * 100.0 / Math.Max(1, all):0.0}%, among something {bad * 100.0 / Math.Max(1, all):0.0}% and not seen {unseen * 100.0 / Math.Max(1, all):0.0}% of {all} pictures, lost {lost}; behind something {blind * 100.0 / Math.Max(1, looks):0.0}% of {looks}: {string.Join(", ", culprits.OrderByDescending(p => p.Value).Take(14).Select(p => p.Key + " " + p.Value))}");
    }
    // step U916: what stands between the eye and a thing of this size: five looks at it through all the triangles of the frame; null: some of it is seen. Water and leaves (they are sifted out) hide nothing
    static string Before(Camera cam, Vector3 to, double size)
    {
        var eye = cam.transform.position; var hides = new Dictionary<string, int>(); double r = Math.Max(.05, size * .22); foreach (var (a, b) in new[] { (0.0, 0.0), (-1, 0), (1, 0), (0, 1), (0, -.7) })
        {
            var goal = to + cam.transform.right * (float)(a * r) + cam.transform.up * (float)(b * r); var way = goal - eye; float far = way.magnitude, near = far - (float)Math.Max(.12, size * .55); way = way / far; string first = null;
            foreach (var d in Rec.Draws)
            {
                string sh = d.mat.shader?.name ?? ""; if (sh.Contains("Water") || sh.Contains("Fire") || sh.Contains("Glow") || sh.Contains("Spark") || sh.Contains("Shade") || sh.Contains("Cloud") || d.mat.renderQueue >= 2900) continue; var box = d.mesh.bounds; float wide = box.extents.magnitude; var v = d.mesh.V; var tri = d.mesh.Sub[d.part]; bool tree = sh.Contains("Foliage"); var paint = tree ? d.mesh.C : null; var card = tree ? d.mesh.U4[1] : null;
                for (int k = 0; k < d.n; k++)
                {
                    var m = d.at[k]; var c = m.MultiplyPoint3x4(box.center) - eye; float scale = Math.Max(((Vector3)m.GetColumn(0)).magnitude, Math.Max(((Vector3)m.GetColumn(1)).magnitude, ((Vector3)m.GetColumn(2)).magnitude)), t = Vector3.Dot(c, way), q = wide * scale; if (t < -q || t > near + q || c.sqrMagnitude - t * t > q * q) continue;
                    var inv = m.inverse; var o = inv.MultiplyPoint3x4(eye); var u = inv.MultiplyPoint3x4(eye + way) - o; for (int i = 0; i + 2 < tri.Length; i += 3)
                    {
                        if (tree) { int q0 = tri[i]; if (paint != null && paint[q0].r * 1.16f <= paint[q0].g || card != null && card[q0].z > .45f) continue; }      // the leaves of a crown are sifted out before a companion (step U909); its wood too since step U941, but it is told
                        var p = v[tri[i]]; var e1 = v[tri[i + 1]] - p; var e2 = v[tri[i + 2]] - p; var h = Vector3.Cross(u, e2); float det = Vector3.Dot(e1, h); if (Math.Abs(det) < 1e-9f) continue; var w = o - p; float x = Vector3.Dot(w, h) / det; if (x < 0 || x > 1) continue; var g = Vector3.Cross(w, e1); float y = Vector3.Dot(u, g) / det; if (y < 0 || x + y > 1) continue;
                        float hit = Vector3.Dot(e2, g) / det; if (hit > .02f && hit < near) { near = hit; first = d.mesh.name; }
                    }
                }
            }
            if (first == null) return null; hides[first] = hides.GetValueOrDefault(first) + 1;
        }
        return hides.OrderByDescending(p => p.Value).First().Key;
    }
    // step U721: points all over the picture are asked for what is under them, then what was wanted is touched as a finger would
    static void See(string key, float dt)
    {
        var v = UnityEngine.Object.FindFirstObjectByType<LandView>(); var tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); var t = v.Touch; var there = new Dictionary<string, int>(); float px = -1, py = -1; if (t == null) { Console.WriteLine("nothing can be touched"); return; }
        t.OnGlass = (Func<double, double, double, double[]>)Delegate.CreateDelegate(typeof(Func<double, double, double, double[]>), tool, typeof(EarthTool).GetMethod("OnGlass", ALL)); var far = t.OnGlass(0, 0, 0);
        for (int n = 0; n < 96 && px < 0; n++)
        {
            bool hit = false; double u = (float)typeof(EarthTool).GetProperty("U", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null); t.Answer = f => hit = f; t.Press((n % 12 + .5) / 12 * .7 * Screen.width / u, (.2 + .6 * (n / 12 + .5) / 8) * Screen.height / u); t.Tap(false); Step(.03f); Step(.03f); if (!hit) continue; string k = v.Notebook.List[t.K].k; there[k] = there.GetValueOrDefault(k) + 1;
            if (key != "" && k == key) { var p = Camera.main.WorldToScreenPoint(LandView.ToWorld(t.X, t.Y, t.Z)); px = p.x; py = Screen.height - p.y; }
        }
        t.Close(); Step(.03f);   // its card, open for a frame, is gone from under the finger
        Console.WriteLine("under a finger: " + string.Join(", ", there.OrderByDescending(q => q.Value).Select(q => q.Key + " " + q.Value))); if (px < 0) return;
        Touch(px, py, .03f); Console.WriteLine("touched at " + (int)px + "," + (int)py + ": " + (t.K >= 0 ? v.Notebook.List[t.K].n : typeof(EarthTool).GetField("selB", ALL).GetValue(tool) is Building b ? "the building " + b.T : v.Picked != null ? "a resident" : "nothing"));
    }
    // so many of every decoration round the view
    // statues=1: all ten statues stand round the place the camera looks at, two cells apart
    // dyes=K: one of each decoration that can be painted round the place the camera looks at, the first in the colour K, the next in the one after it (0: all as they came); two pieces of a fence
    static void Dyed(LandView view, CameraRig rig, int first)
    {
        var land = view.Land; var list = new List<int>(TerraMir.Core.Dyes.KINDS.Keys); list.Sort(); int n = TerraMir.Core.Dyes.COLOURS.Length, at = 0; var used = new List<int>();
        foreach (int c in Enumerable.Range(0, land.N).OrderBy(c => Math.Pow(c % land.W + .5 - rig.tx, 2) + Math.Pow(c / land.W + .5 - rig.tz, 2)))
        {
            if (at >= list.Count) break; int i = c % land.W, j = c / land.W, t = list[at]; if ((i + j) % 2 != 0 || view.Decor.Spot(c, t) != "") continue; land.Obj[c] = (byte)t; land.Dye[c] = (byte)(first == 0 ? 0 : (first - 1 + at) % n + 1); used.Add(c);
            if (t == TerraMir.Core.Dyes.FENCE && land.Inb(i + 1, j) && view.Decor.Spot(c + 1, t) == "") { land.Obj[c + 1] = (byte)t; land.Dye[c + 1] = land.Dye[c]; }
            Console.WriteLine($"dyed {t} {view.Decor.ByT[t].name}: colour {land.Dye[c]} at {i},{j}"); at++;
        }
        land.ObjVersion++;
    }

    static void Pedestals(LandView v, CameraRig rig, bool presents)
    {
        var L = v.Land; var at = new List<int>(); foreach (string key in presents ? Souvenirs.LIST.Select(q => q.Key) : Statues.LIST.Select(q => q.Key))
        {
            int best = -1; double near = 1e9; for (int c = 0; c < L.N; c++) { int i = c % L.W, j = c / L.W; double d = Math.Abs(i + .5 - rig.tx) + 1.3 * Math.Abs(j + .5 - rig.tz); if (d >= near || at.Any(q => Math.Abs(q % L.W - i) + Math.Abs(q / L.W - j) < 2)) continue; v.Decor.RareN[key] = 1; if (v.Decor.Why(c, key) != "") continue; near = d; best = c; }
            if (best >= 0 && v.Decor.Place(best, key)) at.Add(best); else Console.WriteLine("no place for " + key);
        }
        Console.WriteLine("statues: " + string.Join(" ", at.Select(c => c % L.W + "," + c / L.W)));
    }
    static void Decorate(LandView v, CameraRig rig, int each)
    {
        var R = new System.Random(3); int n = 0; string miss = ""; var L = v.Land; int ci = (int)rig.tx, cj = (int)rig.tz;
        for (int k = 0; k < each; k++) foreach (var key in v.Decor.Kinds.Keys.ToArray())
        {
            v.Sites.Stock.Wood = v.Sites.Stock.Planks = v.Sites.Stock.Stone = 300; v.Decor.RareN[key] = 3; bool done = false; string why = "";
            for (int t = 0; t < 1500 && !done; t++) { int r = 4 + t / 100, i = ci + R.Next(-r, r + 1), j = cj + R.Next(-r, r + 1); if (!L.Inb(i, j)) continue; int c = L.Idx(i, j); why = v.Decor.Why(c, key) ?? ""; if (why == "" && v.Decor.Place(c, key)) done = true; }
            if (done) n++; else miss += key + " (" + why + ") "; if (n % 8 == 0) Step(.05f);
        }
        Console.WriteLine("decorations: " + n + ", not: " + miss);
    }
    // a village of the middle of the game: 22 residents, the first workplaces and seven houses
    static void Mid(LandView v)
    {
        var S = v.Sites; v.Folk.Spawn(22); int no = 0; string miss = ""; v.Lands.Open[1] = true; v.Lands.Found = true; for (int k = 0; k < 10; k++) Step(.05f);
        foreach (var kind in "house lumber gather house quarry house sawmill fisher house farm store house market house pier bakery museum tools house teahouse".Split(' '))
        {
            S.Stock.Wood = S.Stock.Planks = S.Stock.Stone = S.Stock.Food = 300; if (kind == "bakery") foreach (var m in S.List) if (m.T == "mill" && m.Ruin) { m.Ruin = false; S.Finish(m); }
            string why = S.LockReason(kind); if (why == "" && S.SuggestSpot(kind, out int i, out int j)) { var b = S.Place(i, j, kind); if (b != null) { S.Finish(b); if (kind == "house" && no % 3 == 0) b.Lvl = 2; no++; Step(.05f); continue; } } miss += kind + " (" + why + ") ";
        }
        S.Settle(); Console.WriteLine("mid: " + no + " built, not: " + miss);
    }
    // bridges, as a player lays them: from the residents' piece of land to the nearest others of sixty cells and more, one after another
    static void Bridge(LandView v)
    {
        var F = v.Folk; var L = v.Land; var S = v.Sites; int laid = 0; var no = new HashSet<string>();
        for (int round = 0; round < 14; round++)
        {
            for (int k = 0; k < 2; k++) Step(.05f); F.Zones = true; S.Version++; F.Reaches(0, 1); var z = (int[])typeof(Folk).GetField("zone", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(F);
            int home = F.People.Select(f => z[F.CellOf(f)]).Where(q => q > 0).GroupBy(q => q).OrderByDescending(g => g.Count()).First().Key; var size = new Dictionary<int, int>(); foreach (int q in z) size[q] = size.TryGetValue(q, out int n0) ? n0 + 1 : 1;
            BridgeCheck best = null; int len = 99; var D = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
            for (int c = 0; c < L.N; c++)
            {
                if (z[c] != home) continue; int i = c % L.W, j = c / L.W;
                foreach (var (dx, dz) in D) for (int n = 2; n < len && n < 16; n++)
                {
                    int bi = i + dx * n, bj = j + dz * n; if (!L.Inb(bi, bj)) break; int q = z[L.Idx(bi, bj)]; if (q == home) break; if (q == 0 || size[q] < 60) continue;
                    S.Stock.Wood = 900; var r = v.Bridges.Check(i, j, bi, bj); if (r.Ok) { best = r; len = n; } else no.Add(r.Why); break;
                }
            }
            if (best == null || !v.Bridges.Build(best)) break; laid++;
        }
        Console.WriteLine("bridges: " + laid + "; " + string.Join("; ", no.Take(6)));
    }
    // as=KIND:OTHER: the first building of the one kind is one of the other kind (a place that is not in the save yet)
    // lvl=2 with who=bldKIND: the buildings of that kind are of the second level
    // pier=N[,office|,build]: the pier stands at another place, the Nth of those that differ in height and in the way they look (use who=bldpier to look at it), with the office or half built; pier=none: there is none yet
    static void Pier(LandView v, string what)
    {
        var S = v.Sites; var old = S.List.Find(b => b.T == "pier"); if (old != null) S.Demolish(old); if (what == "none") return; var L = v.Land; var spots = new Dictionary<string, (int i, int j)>(); S.Stock.Wood = 900; var parts = what.Split(',');
        for (int c = 0; c < L.N; c++) { int i = c % L.W, j = c / L.W; if (S.PlaceCheck(i, j, "pier") != "" || S.PierBerth(i, j, out double w) < 0) continue; string key = L.Heights[c] + "/" + Math.Round(w / Math.PI * 4); if (!spots.ContainsKey(key)) spots[key] = (i, j); }
        var at = spots.ElementAt(int.Parse(parts[0]) % spots.Count); Console.WriteLine("pier: " + string.Join(" ", spots.Select(k => k.Key + "@" + k.Value.i + "," + k.Value.j)) + "; here " + at.Key); var b = S.Place(at.Value.i, at.Value.j, "pier"); if (b == null) return; if (parts.Contains("build")) { b.Prog = .6; return; } S.Finish(b); if (parts.Contains("office")) v.Folk.Bay.ProjectDone = true; for (int k = 0; k < 20; k++) Step(.05f);
    }
    // zones=1: the pieces of land the residents can walk about in: cells, residents, houses beside them, and the free residents
    static void Zones(LandView v)
    {
        var F = v.Folk; var L = v.Land; F.Reaches(0, 1); var z = (int[])typeof(Folk).GetField("zone", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(F);
        foreach (var g in Enumerable.Range(0, L.N).Where(c => z[c] > 0).GroupBy(c => z[c]).OrderByDescending(g => g.Count()).Take(14))
        {
            var men = F.People.Where(f => z[F.CellOf(f)] == g.Key).ToList();
            Console.WriteLine($"zone {g.Key}: {g.Count()} cells, i {g.Min(c => c % L.W)}..{g.Max(c => c % L.W)}, j {g.Min(c => c / L.W)}..{g.Max(c => c / L.W)}, heights {g.Min(c => L.Heights[c])}..{g.Max(c => L.Heights[c])}; residents {men.Count}, free {men.Count(F.SceneFree)}; houses {v.Sites.List.Count(b => b.T == "house" && b.Done && g.Any(c => v.Sites.InRing(c, b)))}");
        }
        foreach (var g in Enumerable.Range(0, L.N).Where(c => L.Heights[c] >= 2).GroupBy(c => LandSurface.BayRegion(c % L.W + .5, c / L.W + .5, L.ArtRevision))) Console.WriteLine($"region {g.Key}: {g.Count()} cells, of them {g.Count(c => z[c] == 1)} where residents go, i {g.Min(c => c % L.W)}..{g.Max(c => c % L.W)}, j {g.Min(c => c / L.W)}..{g.Max(c => c / L.W)}, free ones " + string.Join(" ", g.Where(c => z[c] == 1 && L.Obj[c] == 0 && L.Bld[c] == 0).Where((c, k) => k % 12 == 0).Take(14).Select(c => c % L.W + "," + c / L.W + "h" + L.Heights[c])));      // step U910
        Console.WriteLine("zones " + z.Max() + "; residents in none " + F.People.Count(f => z[F.CellOf(f)] == 0) + "; roles: " + string.Join(" ", F.People.GroupBy(f => f.Role?.T ?? "-").Select(g => g.Key + " " + g.Count())) + "; states: " + string.Join(" ", F.People.GroupBy(f => f.State + "/" + (f.JobKind ?? f.Next ?? "") + (f.Rest ? "/rest" : "")).OrderByDescending(g => g.Count()).Select(g => g.Key + " " + g.Count())));
    }
    static void Late(LandView v)
    {
        for (int k = 0; k < v.Lands.Open.Length; k++) v.Lands.Open[k] = true; v.Lands.Found = v.Lands.FoundC = v.Lands.FoundD = true; for (int k = 0; k < 40; k++) Step(.05f);
        var S = v.Sites; int no = 0; var miss = new HashSet<string>(); if (v.Folk.People.Count < 30) v.Folk.Spawn(30 - v.Folk.People.Count);
        void Rich() { S.Stock.Wood = S.Stock.Planks = S.Stock.Stone = S.Stock.Food = 900; }
        foreach (var b in S.List.ToArray()) if (b.Ruin) { b.Ruin = false; S.Finish(b); }
        for (int round = 0; round < 5; round++) foreach (var kind in Construction.Kinds.Keys.Concat(Construction.Designs.Keys)) { if (kind == "hall") continue; Rich(); string why = S.LockReason(kind); if (why == "" && !S.SuggestSpot(kind, out int i, out int j)) why = "no spot"; else if (why == "") { S.SuggestSpot(kind, out i, out j); var b = S.Place(i, j, kind); if (b != null) { S.Finish(b); no++; Step(.05f); continue; } why = "refused"; } miss.Add(kind + ": " + why); }
        if (v.Folk.People.Count < 60) v.Folk.Spawn(60 - v.Folk.People.Count); int hs = 0; foreach (var b in S.List) if (b.T == "house" && b.Done) b.Lvl = 1 + hs++ % 2; S.Settle(); Bridge(v); Rich(); Console.WriteLine("late: " + no + " built; " + string.Join("; ", miss.Take(30)));
    }
}
