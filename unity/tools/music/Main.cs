// The game's music and nature without the game (step U925): writes them as raw stereo (float, 48000 a second), to be measured or turned into mp3.
//   dotnet build -c Release -v q -nologo -o /tmp/music music.csproj;  dotnet /tmp/music/Music.dll FOLDER [SEED [songs|stems|solo|wild|cries|sfx|old]]
//   sh loud.sh FOLDER/*.f32 = how loud each is (LUFS);  python3 spec.py OUT.jpg FILE@0-30 … = spectrograms;  python3 theory.py = notes of the tunes outside their chords
//   ffmpeg -f f32le -ar 48000 -ac 2 -i song0.f32 -af volume=8dB,alimiter=limit=.95 -b:a 160k song0.mp3
using System; using System.IO; using System.Linq; using System.Collections.Generic; using TerraMir.Core;
static class Program
{
    static void Write(string f, float[] a) { var b = new byte[a.Length * 4]; Buffer.BlockCopy(a, 0, b, 0, b.Length); File.WriteAllBytes(f, b); }
    static void Main(string[] args)
    {
        int rate = 48000; string outDir = args[0]; int seed = args.Length > 1 ? int.Parse(args[1]) : 1;
        if (args.Length > 2 && args[2] == "old")
        {
            var sy = new Synth(rate); var r = new Random(3); int[] SC = { 0, 2, 4, 7, 9 }, RO = { 12, 9, 5, 7 }, ST = { -2, -1, -1, 1, 1, 2 }; int deg = 5; double H(double q) => 130.81 * Math.Pow(2, q / 12); sy.Music = .8f;
            for (int bar = 0; bar < 8; bar++) { double at = bar * 4.8 + .1; int root = RO[bar % 4]; sy.Note(H(root), at, 4.8 * 1.2, .034, "triangle", 1.5); sy.Note(H(root + 7), at + .35, 4.8 * 1.1, .022, "sine", 1.7); if (bar % 8 == 7) continue; for (int q = 0; q < 8; q += 3) { deg = Math.Max(0, Math.Min(9, deg + ST[r.Next(6)])); sy.Note(H(SC[deg % 5] + 12 * (deg / 5) + 12), at + q * .6, 1.7, .04, "triangle", .012); } }
            var o = new float[rate * 40 * 2]; var p = new float[1024]; for (int i = 0; i + 1024 <= o.Length; i += 1024) { Array.Clear(p, 0, 1024); sy.Render(p, 2); Array.Copy(p, 0, o, i, 1024); } Write(outDir + "/old.f32", o); return;
        }
        if (args.Length > 2 && args[2] == "sfx")
        {
            foreach (float g in new[] { 1f, 2.4f }) foreach (string what in new[] { "wind", "sea", "rain", "tap", "done", "ok", "coin" })
            {
                var sy = new Synth(rate) { Gain = g }; if (what == "wind") sy.Wind = .03f; if (what == "sea") sy.Sea = .03f; if (what == "rain") { sy.Rain = .085f; sy.Wind = .05f; }
                var o = new float[rate * 6 * 2]; var p = new float[1024]; int nx = 0; for (int i = 0; i + 1024 <= o.Length; i += 1024) { if (sy.Now >= nx) { nx++; if (what == "tap") sy.Tone(620, .05, .05, "triangle", 0, 0); if (what == "ok") { sy.Tone(120, .2, .28, "sine", 52, 0); sy.Tone(240, .1, .06, "triangle", 160, .02); } if (what == "coin") sy.Tone(880, .09, .035, "sine", 1250, 0); if (what == "done") { sy.Tone(523, .2, .1, "triangle", 0, 0); sy.Tone(659, .2, .1, "triangle", 0, .11); sy.Tone(784, .34, .1, "triangle", 0, .22); } } Array.Clear(p, 0, 1024); sy.Render(p, 2); Array.Copy(p, 0, o, i, 1024); }
                Write(outDir + "/sfx-" + what + (g > 1 ? "-loud" : "") + ".f32", o); Console.WriteLine(what + " x" + g + " peak " + o.Max(x => Math.Abs(x)).ToString("0.000"));
            }
            return;
        }
        if (args.Length > 2 && args[2] == "wild")
        {
            foreach (string what in new[] { "surf", "leaves", "wind", "rain", "crickets", "birds", "shoreday", "forestday", "evening" })
            {
                var w = new Ambience(rate, seed); bool Is(params string[] q) => q.Contains(what); w.Surf = Is("surf", "shoreday") ? 1 : Is("evening") ? .4f : 0; w.SurfSide = .5f; w.Leaves = Is("leaves", "forestday") ? 1 : Is("shoreday", "evening") ? .3f : 0; w.Wind = Is("wind") ? 1 : Is("shoreday", "forestday", "evening") ? .3f : 0; w.Rain = Is("rain") ? 1 : 0; w.Crickets = Is("crickets", "evening") ? 1 : 0; w.Birds = Is("birds", "forestday") ? 1 : Is("shoreday") ? .5f : 0;
                var sw = System.Diagnostics.Stopwatch.StartNew(); var o = new float[rate * 60 * 2]; var p = new float[1024]; for (int i = 0; i + 1024 <= o.Length; i += 1024) { Array.Clear(p, 0, 1024); w.Render(p, 2); Array.Copy(p, 0, o, i, 1024); } Write(outDir + "/wild-" + what + ".f32", o); Console.WriteLine(what + " peak " + o.Max(x => Math.Abs(x)).ToString("0.000") + " " + (sw.Elapsed.TotalSeconds / 60 * 100).ToString("0.00") + " % of a core");
            }
            return;
        }
        if (args.Length > 2 && args[2] == "cries")      // every animal's voice, a file each
        {
            foreach (string name in Throats.Names)
            {
                var w = new Throats(rate, seed); w.Say(name, 1, 1, 0, .05); w.Say(name, 1.25, 1, 0, Throats.Lasts(name) + .4); var o = new float[(int)(rate * (2 * Throats.Lasts(name) + 1.4)) * 2 / 1024 * 1024]; var p = new float[1024]; for (int i = 0; i + 1024 <= o.Length; i += 1024) { Array.Clear(p, 0, 1024); w.Render(p, 2); Array.Copy(p, 0, o, i, 1024); }
                Write(outDir + "/cry-" + name + ".f32", o); double q = 0; int n = 0; foreach (float x in o) if (Math.Abs(x) > .001) { q += x * x; n++; } Console.WriteLine(name + " peak " + o.Max(x => Math.Abs(x)).ToString("0.000") + " strength " + Math.Sqrt(q / Math.Max(1, n)).ToString("0.000"));
            }
            var all = new Throats(rate, seed); int who = 0; var many = new float[(int)(rate * 14.0) * 2 / 1024 * 1024]; var bit = new float[1024]; for (int i = 0; i + 1024 <= many.Length; i += 1024) { if (who < 12 && i >= rate * 2.2 * who) { string call = Throats.Greeting(who < 8 ? who : who - 8, who >= 8, out double tall); all.Say(call, tall, .8); who++; } Array.Clear(bit, 0, 1024); all.Render(bit, 2); Array.Copy(bit, 0, many, i, 1024); } Write(outDir + "/hellos.f32", many);      // eight residents and four children
            var talk = new Throats(rate, seed); int turns = 0; var said = new float[(int)(rate * 17.5) * 2 / 1024 * 1024]; for (int i = 0; i + 1024 <= said.Length; i += 1024)      // three pairs who talk (Core/Babble)
            {
                if (turns < 6 && i >= rate * 2 * 2.8 * turns) { int speaker = turns; Throats.Greeting(speaker, false, out double own); foreach (var (sound, at, high) in Babble.Phrase(speaker, turns + 11, out _, out _)) talk.Say(sound, own * high, .8, 0, at); turns++; }
                Array.Clear(bit, 0, 1024); talk.Render(bit, 2); Array.Copy(bit, 0, said, i, 1024);
            }
            Write(outDir + "/talk.f32", said);
            return;
        }
        if (args.Length > 2 && args[2] == "solo")
        {
            foreach (Instrument by in Enum.GetValues(typeof(Instrument)))
            {
                var e = new Ensemble(rate); bool low = by == Instrument.Bass, dr = by >= Instrument.Shaker; int[] tune = { 60, 64, 67, 72, 76, 79 }; for (int n = 0; n < 12; n++) e.Send(new Played { By = by, At = .1 + n * .4, F = Songbook.Hertz(dr ? 45 + n % 2 * 7 : tune[n % 6] - (low ? 24 : by == Instrument.Guitar || by == Instrument.Strings ? 8 : 0)), Long = .38, Loud = .9f });
                var o = new float[rate * 6 * 2]; var p = new float[1024]; for (int i = 0; i + 1024 <= o.Length; i += 1024) { Array.Clear(p, 0, 1024); e.Render(p, 2); Array.Copy(p, 0, o, i, 1024); } Write(outDir + "/solo-" + by + ".f32", o);
            }
            return;
        }
        if (args.Length > 2 && args[2] == "stems")
        {
            int z = 0; foreach (var s in Songbook.ALL) { var score = Minstrel.Arrange(s, new Random(seed * 100 + z)); foreach (string part in new[] { "guitar", "bass", "beat", "strings", "rest" }) {
                var e = new Ensemble(rate); int n = 0; var o = new float[(int)(rate * (score.Ends + .5)) * 2 / 1024 * 1024]; var p = new float[1024];
                bool In(Instrument b) => part == "guitar" ? b == Instrument.Guitar : part == "bass" ? b == Instrument.Bass : part == "beat" ? b >= Instrument.Shaker : part == "strings" ? b == Instrument.Strings : b >= Instrument.Kalimba && b <= Instrument.Reed;
                for (int i = 0; i + 1024 <= o.Length; i += 1024) { while (n < score.Notes.Count && score.Notes[n].At < e.Now + 1) { if (In(score.Notes[n].By)) e.Send(score.Notes[n]); n++; } Array.Clear(p, 0, 1024); e.Render(p, 2); Array.Copy(p, 0, o, i, 1024); } Write(outDir + "/stem" + z + "-" + part + ".f32", o); } z++; }
            return;
        }
        int k = 0; foreach (var s in Songbook.ALL)
        {
            var e = new Ensemble(rate); var score = Minstrel.Arrange(s, new Random(seed * 100 + k)); int n = 0; var o = new float[(int)(rate * (score.Ends + .5)) * 2 / 1024 * 1024]; var p = new float[1024]; int most = 0; var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i + 1024 <= o.Length; i += 1024) { while (n < score.Notes.Count && score.Notes[n].At < e.Now + 1) e.Send(score.Notes[n++]); Array.Clear(p, 0, 1024); e.Render(p, 2); Array.Copy(p, 0, o, i, 1024); most = Math.Max(most, e.Ringing); }
            Write(outDir + "/song" + k + ".f32", o); Console.WriteLine(k + " " + s.Name + ": " + score.Ends.ToString("0") + " s, " + score.Notes.Count + " notes, at most " + most + " at once, " + (sw.Elapsed.TotalSeconds / score.Ends * 100).ToString("0.00") + " % of a core, peak " + o.Max(x => Math.Abs(x)).ToString("0.000") + " by " + string.Join(",", score.Notes.Select(q => q.By).Distinct())); k++;
        }
    }
}
