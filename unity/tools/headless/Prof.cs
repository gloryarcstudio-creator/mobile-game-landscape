using System; using System.Collections.Generic; using System.Linq;
public static class Prof
{
    sealed class R { public double ms, max, m2, m3, m4, m5; public long b; public int n, calls; } static readonly Dictionary<string, R> D = new Dictionary<string, R>(); public static bool On; static readonly List<(double ms, string n, float t, double kb)> Big = new List<(double, string, float, double)>();
    public static void Go(string n, Action a)
    {
        if (!On) { a(); return; } if (!D.TryGetValue(n, out var r)) D[n] = r = new R(); int c0 = UnityEngine.Rec.Calls; long m = GC.GetAllocatedBytesForCurrentThread(), t = System.Diagnostics.Stopwatch.GetTimestamp(); a();
        double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; long made = GC.GetAllocatedBytesForCurrentThread() - m; if (!UnityEngine.Rec.Keep) r.b += made; r.ms += ms; if (ms > r.max) { r.m5 = r.m4; r.m4 = r.m3; r.m3 = r.m2; r.m2 = r.max; r.max = ms; } else if (ms > r.m2) { r.m5 = r.m4; r.m4 = r.m3; r.m3 = r.m2; r.m2 = ms; } else if (ms > r.m3) { r.m5 = r.m4; r.m4 = r.m3; r.m3 = ms; } else if (ms > r.m4) { r.m5 = r.m4; r.m4 = ms; } else if (ms > r.m5) r.m5 = ms; r.n++; if (ms > (n == "ResidentScenes" ? 4 : 1.2)) Big.Add((ms, n, UnityEngine.Time.time, (GC.GetAllocatedBytesForCurrentThread() - m) / 1024.0)); r.calls += UnityEngine.Rec.Calls - c0;
    }
    public static void Show(int frames)
    {
        Console.WriteLine($"PROFILE: {D.Count} parts, {D.Values.Sum(r => r.ms) / frames:f2} ms, {D.Values.Sum(r => r.b) / 1024.0 / frames:f1} KB, {D.Values.Sum(r => r.calls) / (double)frames:f1} calls a frame");
        Console.WriteLine("time:   " + string.Join("; ", D.OrderByDescending(p => p.Value.ms).Take(30).Select(p => $"{p.Key} {p.Value.ms / frames * 1000:f0}us")));
        Console.WriteLine("memory: " + string.Join("; ", D.OrderByDescending(p => p.Value.b).Take(40).Select(p => $"{p.Key} {p.Value.b / 1024.0 / frames:f1}")));
        Console.WriteLine("5th worst: " + string.Join("; ", D.OrderByDescending(p => p.Value.m5).Take(40).Select(p => $"{p.Key} {p.Value.m5:f2}")));
        Console.WriteLine("spikes: " + string.Join("; ", Big.OrderByDescending(b => b.ms).Take(400).Select(b => $"{b.n} {b.ms:f1}@{b.t:f0} {b.kb:f0}K")));
        Console.WriteLine("calls:  " + string.Join("; ", D.OrderByDescending(p => p.Value.calls).Take(20).Select(p => $"{p.Key} {p.Value.calls / (double)frames:f1}")));
    }
}
// alloc=1: what the memory of a frame goes to, by type: the runtime tells of about one in 100 KB
public sealed class Allocs : System.Diagnostics.Tracing.EventListener
{
    public readonly Dictionary<string, double> By = new Dictionary<string, double>(); public volatile bool On;
    protected override void OnEventSourceCreated(System.Diagnostics.Tracing.EventSource s) { if (s.Name == "Microsoft-Windows-DotNETRuntime") EnableEvents(s, System.Diagnostics.Tracing.EventLevel.Verbose, (System.Diagnostics.Tracing.EventKeywords)1); }
    protected override void OnEventWritten(System.Diagnostics.Tracing.EventWrittenEventArgs e)
    {
        if (!On || e.EventName == null || !e.EventName.StartsWith("GCAllocationTick")) return; int t = e.PayloadNames.IndexOf("TypeName"), n = e.PayloadNames.IndexOf("AllocationAmount64"); if (t < 0 || n < 0) return;
        string k = (string)e.Payload[t]; lock (By) { By.TryGetValue(k, out double v); By[k] = v + Convert.ToDouble(e.Payload[n]); }
    }
    public void Show(int frames) { lock (By) Console.WriteLine($"memory by type, KB a frame: " + string.Join("; ", By.OrderByDescending(p => p.Value).Take(25).Select(p => $"{p.Key} {p.Value / 1024 / frames:0.0}"))); }
}
