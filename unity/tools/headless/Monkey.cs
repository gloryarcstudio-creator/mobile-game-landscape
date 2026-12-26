// monkey=SEED [presses=N] [all=1] [anew=1]: a player who presses whatever there is (step U899): buttons, the land, lists, two fingers, «Back», the phone put away for hours. After every
// press the valley is looked over (stores, places, residents), and now and then «Back» has to lead to the bare valley again. What goes wrong is said with the last presses before it.
// monkey.sh runs it several times over one save. With shot=FOLDER the picture is taken where the last press led. Without all=1 the animals and the garden are not drawn, which changes nothing here and saves half the time.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TerraMir;
using TerraMir.Core;
using UnityEngine;

static class Monkey
{
    static readonly BindingFlags ALL = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static LandView v; static EarthTool tool; static System.Random dice; static float dt; static readonly Queue<string> trail = new Queue<string>(); static readonly HashSet<string> told = new HashSet<string>(); static int errors, pressed;
    public static bool Anew; static readonly string[] NEW = { "Точно заново?", "Вернуть", "Открыть этот мир вместо нынешнего" };      // anew=1: these too; the run ends with them
    static readonly SortedDictionary<string, int> words = new SortedDictionary<string, int>(StringComparer.Ordinal);

    public static void Run(LandView view, int seed, int presses, float step, bool all, bool stay)
    {
        v = view; dt = step; dice = new System.Random(seed); tool = UnityEngine.Object.FindFirstObjectByType<EarthTool>(); errors = Engine.Errors.Count; long add = 0; var town = v.Sites; var was = town.NowSeconds; var ms = town.Folk.Bay.NowMs; town.NowSeconds = () => was() + add; town.Folk.Bay.NowMs = () => ms() + add * 1000.0;
        if (!all) foreach (string n in new[] { "HenView", "FloraView", "HeadlandGarden", "HabitatView", "CloudView", "WaterView", "EveningView" }) Engine.Lives.RemoveAll(l => l.b.GetType().Name == n);
        Console.WriteLine("monkey " + seed + " begins: " + State()); Idle(2);
        for (pressed = 0; pressed < presses; pressed++)
        {
            int what = dice.Next(100);
            if (what < 58) Button();
            else if (what < 74) Land(false);
            else if (what < 79) Land(true);
            else if (what < 83) { Say("two fingers"); Fingers(); }
            else if (what < 87) { Say("list"); List(); }
            else if (what < 92) { Say("Back"); Back(); }
            else if (what < 93) { int hours = 1 + dice.Next(9); Say("away for " + hours + " h"); var pause = typeof(EarthTool).GetMethod("OnApplicationPause", ALL); pause.Invoke(tool, new object[] { true }); add += hours * 3600; pause.Invoke(tool, new object[] { false }); Idle(.5); }
            else { double s = 1 + dice.NextDouble() * 12; Say($"waits {s:0} s"); Idle(s); }
            Look(); if (pressed % 40 == 39) Home();
            if (UnityEngine.SceneManagement.SceneManager.Asked) { Console.WriteLine("monkey " + seed + ": the game starts anew after " + string.Join(" > ", trail)); return; }      // another world, or a new one
        }
        if (stay) return; Home(); v.SaveNow(); Console.WriteLine("monkey " + seed + " ends: " + State()); Console.WriteLine("pressed most: " + string.Join(", ", words.OrderByDescending(q => q.Value).Take(40).Select(q => q.Key + " " + q.Value))); Console.WriteLine("other buttons: " + words.Count);
    }

    static string State() => $"{v.Sites.List.Count} buildings, {v.Folk.People.Count} residents, wood {v.Stock.Wood} stone {v.Stock.Stone} planks {v.Stock.Planks} food {v.Stock.Food} coins {v.Stock.Coins} seals {v.Stock.Seals} amber {v.Stock.Amber}, stage {v.Sites.Campaign.Stage}, decorations {v.Land.Obj.Count(o => o >= 10)}";
    static void Say(string s) { trail.Enqueue(s); while (trail.Count > 14) trail.Dequeue(); }
    static void Wrong(string s) { if (told.Add(s.Split(':')[0])) Console.WriteLine($"MONKEY after {pressed} presses: {s}\n    before it: " + string.Join(" > ", trail)); }
    static void Idle(double s) { for (double t = 0; t < s; t += dt) Play.Step(dt); }
    static string Clean(string s) => s == null ? "" : System.Text.RegularExpressions.Regex.Replace(System.Text.RegularExpressions.Regex.Replace(s, "<[^>]*>", ""), "\\s+", " ").Trim();

    static void Button()
    {
        var L = GUI.Out.Where(q => q.kind == "button" && q.on && q.clip.Contains(q.r.center) && q.r.center.x > 0 && q.r.center.y > 0 && q.r.center.x < Screen.width && q.r.center.y < Screen.height && (Anew || !NEW.Contains(Clean(q.text)))).ToList(); if (L.Count == 0) { Say("no button"); Idle(.3); return; }
        string Name(GUI.Item q) => Clean(!string.IsNullOrEmpty(q.text) ? q.text : q.tip); string Kind(GUI.Item q) => System.Text.RegularExpressions.Regex.Replace(Name(q), "[0-9]+", "#"); int Known(GUI.Item q) => words.TryGetValue(Kind(q), out int m) ? m : 0;
        var ways = L.Select(q => 1.0 / (1 + Known(q))).ToArray(); double at = dice.NextDouble() * ways.Sum(); int k = 0; while (k < L.Count - 1 && (at -= ways[k]) > 0) k++; var b = L[k]; Say("«" + Name(b) + "»"); words[Kind(b)] = Known(b) + 1;      // what was seldom pressed goes first
        Engine.Gui(EventType.MouseDown, b.r.center); Engine.Gui(EventType.MouseUp, b.r.center); Idle(dice.Next(4) == 0 ? .1 : .5);
    }
    static void Land(bool drag)
    {
        float x = dice.Next(Screen.width), y = dice.Next(Screen.height), x1 = x + dice.Next(-600, 600), y1 = y + dice.Next(-400, 400); Say((drag ? "drag" : "land") + $" {x:0},{y:0}"); if (GUIUtility.hotControl != 0) GUIUtility.hotControl = 0;
        Engine.Gui(EventType.MouseDown, new Vector2(x, y)); int m = drag ? 6 : 1; for (int k = 0; k <= m; k++) { float f = k / (float)m; Input.Put((drag ? x + (x1 - x) * f : x, Screen.height - (drag ? y + (y1 - y) * f : y), k == 0 ? TouchPhase.Began : k == m ? TouchPhase.Ended : TouchPhase.Moved)); Play.Step(dt); }
        Input.Put(); Engine.Gui(EventType.MouseUp, new Vector2(drag ? x1 : x, drag ? y1 : y)); Idle(.4);
    }
    static void Fingers()
    {
        double turn = (dice.NextDouble() - .5) * 2, wide = .5 + dice.NextDouble() * 1.5; float cx = Screen.width / 2f, cy = Screen.height / 2f; for (int k = 0; k <= 6; k++) { double f = k / 6.0, a = turn * f, r = 250 * (1 + (wide - 1) * f); var ph = k == 0 ? TouchPhase.Began : k == 6 ? TouchPhase.Ended : TouchPhase.Moved; float ex = (float)(r * Math.Cos(a)), ey = (float)(r * Math.Sin(a)); Input.Put((cx - ex, cy - ey, ph), (cx + ex, cy + ey, ph)); Play.Step(dt); }
        Input.Put(); Idle(.3);
    }
    static void List()
    {
        Vector2 from = new Vector2(Screen.width * (.3f + .4f * (float)dice.NextDouble()), Screen.height * (.3f + .5f * (float)dice.NextDouble())), by = new Vector2(dice.Next(3) == 0 ? dice.Next(-500, 500) : 0, dice.Next(-400, 400)), at = from; Engine.Gui(EventType.MouseDown, from);
        for (int k = 1; k <= 4; k++) { var p = from + by * (k / 4f); Engine.Gui(EventType.MouseDrag, p, p - at); at = p; Play.Step(dt); } Engine.Gui(EventType.MouseUp, at); Idle(.5);
    }
    static void Back() { Input.Back = true; Play.Step(dt); Input.Back = false; Idle(.3); }

    // «Back» closes all that is open; then the menu's button is there and the walk, the photograph and the tools are over
    static void Home()
    {
        int n = 0; bool Bare() => GUI.Out.Any(q => q.kind == "button" && q.on && Clean(q.text).Contains("Меню")) && !v.Photo && !(bool)typeof(EarthTool).GetField("buildMode", ALL).GetValue(tool) && !(bool)typeof(EarthTool).GetField("earthMode", ALL).GetValue(tool);
        var back = typeof(EarthTool).GetMethod("Back", ALL); for (; n < 30; n++) { if (!(bool)back.Invoke(tool, null)) break; Idle(.4); } Idle(.6); Say("home after " + n); if (n >= 30) Wrong("STUCK: «Back» goes on and on"); if (!Bare()) Wrong("STUCK: no menu; there are: " + string.Join(" | ", GUI.Out.Where(q => q.kind == "button").Select(q => Clean(q.text)).Take(20)));
    }

    static void Look()
    {
        bool Out(GUI.Item q) => q.kind == "button" && q.on && Clean(q.text) != "" && !Clean(q.text).StartsWith("+") && q.clip.width >= Screen.width && q.clip.height >= Screen.height && (q.r.x < -1 || q.r.y < -1 || q.r.xMax > Screen.width + 1 || q.r.yMax > Screen.height + 1);
        if (GUI.Out.Any(Out)) { Idle(.8); foreach (var q in GUI.Out) if (Out(q)) Wrong("OUTSIDE «" + Clean(q.text) + $"»: {q.r.x:0},{q.r.y:0} {q.r.width:0}×{q.r.height:0}"); }      // a sheet that slides in is outside for a moment; «+12» goes with its house
        if (Engine.Errors.Count > errors) { errors = Engine.Errors.Count; Wrong("EXCEPTION " + errors + ": " + Engine.Errors[errors - 1].Split('\n')[0]); }
        if (UnityEngine.Debug.Bad.Count > 0 && told.Add("bad")) Console.WriteLine("MONKEY: a bad log: " + UnityEngine.Debug.Bad[0] + "\n    before it: " + string.Join(" > ", trail));
        var K = v.Stock; if (K.Wood < 0 || K.Stone < 0 || K.Planks < 0 || K.Food < 0 || K.Coins < 0 || K.Seals < 0 || K.Amber < 0) Wrong("BELOW NOTHING: " + State());
        var S = v.Sites; var L = v.Land; var want = new byte[L.N]; for (int k = 0; k < S.List.Count; k++) { var b = S.List[k]; foreach (int c in S.Cells(b.T, b.I, b.J)) { if (want[c] != 0) Wrong("TWO IN ONE PLACE: " + b.T + " and " + S.List[want[c] - 1].T + " at " + c % L.W + "," + c / L.W); want[c] = (byte)Math.Min(254, k + 1); if (L.Obj[c] >= 10) Wrong("A DECORATION IN A BUILDING: " + L.Obj[c] + " in " + b.T); } }
        for (int c = 0; c < L.N; c++) if (want[c] != L.Bld[c]) { Wrong("THE INDEX: " + L.Bld[c] + " instead of " + want[c] + " at " + c % L.W + "," + c / L.W); break; }
        foreach (var f in v.Folk.People) if (double.IsNaN(f.X + f.Z) || f.X < -5 || f.Z < -5 || f.X > L.W + 5 || f.Z > L.H + 5) Wrong("A RESIDENT IS NOWHERE: " + f.X + "," + f.Z);
        foreach (var f in v.Folk.People) if (f.Role != null && !S.List.Contains(f.Role)) Wrong("WORKS NOWHERE: " + f.Role.T); if (v.Rig() is CameraRig r && (float.IsNaN(r.tx + r.tz + r.dist + r.yaw) || r.tx < -20 || r.tz < -20 || r.tx > L.W + 20 || r.tz > L.H + 20)) Wrong("THE CAMERA: " + r.tx + "," + r.tz + "," + r.dist);
    }
    static CameraRig rig; static CameraRig Rig(this LandView _) => rig ??= UnityEngine.Object.FindFirstObjectByType<CameraRig>();
}
