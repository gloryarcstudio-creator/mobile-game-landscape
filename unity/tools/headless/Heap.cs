// heap=N (step U864): what the game itself keeps in memory at the end of the run, by the field that leads to it; the N largest. Meshes and pictures, which a phone keeps outside the scripts' memory, are counted apart.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

static class Heap
{
    static readonly MethodInfo SIZE = typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf)); static readonly Dictionary<Type, int> sizes = new(); static readonly Dictionary<Type, FieldInfo[]> fields = new(); static readonly Dictionary<Type, bool> plain = new();
    static int Size(Type t) { if (!sizes.TryGetValue(t, out int s)) sizes[t] = s = t.IsValueType ? (int)SIZE.MakeGenericMethod(t).Invoke(null, null) : 8; return s; }
    static FieldInfo[] Fields(Type t)
    {
        if (fields.TryGetValue(t, out var f)) return f; var l = new List<FieldInfo>();
        for (var b = t; b != null && b != typeof(object); b = b.BaseType) l.AddRange(b.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly));
        return fields[t] = l.ToArray();
    }
    // nothing in it leads on
    static bool Plain(Type t) { if (t.IsPrimitive || t.IsEnum || t.IsPointer || t == typeof(string)) return true; if (!t.IsValueType) return false; if (plain.TryGetValue(t, out bool p)) return p; plain[t] = true; return plain[t] = Fields(t).All(f => f.FieldType != typeof(string) && Plain(f.FieldType)); }

    public static void Tell(int most)
    {
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance); var queue = new Queue<(object, string)>(); var by = new Dictionary<string, (long bytes, int n)>(); var made = new Dictionary<string, (long bytes, int n)>(); int lost = 0; long twice = 0, mesh = 0, corners = 0, all = 0;
        void Root(object o, string owner) { if (o != null && !o.GetType().IsPointer && !(o is Delegate) && !(o is Type) && !(o is MemberInfo) && seen.Add(o)) queue.Enqueue((o, owner)); }
        foreach (var t in new[] { typeof(TerraMir.LandView).Assembly, typeof(TerraMir.Core.LandShape).Assembly }.Distinct().SelectMany(a => a.GetTypes()).Where(t => t.Namespace != null && t.Namespace.StartsWith("TerraMir") && !t.ContainsGenericParameters))
            foreach (var f in t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)) if (!f.IsLiteral) { object v; try { v = f.GetValue(null); } catch { continue; } Root(v, t.Name + "." + f.Name); }
        foreach (var m in Engine.All.OfType<MonoBehaviour>()) if (seen.Add(m)) foreach (var f in Fields(m.GetType())) if (!Plain(f.FieldType)) Root(f.GetValue(m), m.GetType().Name + "." + f.Name);
        while (queue.Count > 0)
        {
            var (o, owner) = queue.Dequeue(); var t = o.GetType(); if (o is Mesh q) { if (q.dead) { lost++; continue; } corners += q.V.Length; long b = q.V.LongLength * 12 + (q.N?.LongLength ?? 0) * 12 + (q.C?.LongLength ?? 0) * (q.Bytes ? 4 : 16) + (q.UV?.LongLength ?? 0) * 8 + q.U4.Sum(u => (u?.LongLength ?? 0) * 16) + q.Sub.Sum(s => s.LongLength * (q.V.Length > 65535 ? 4 : 2)); mesh += b; string kin = (q.isReadable ? "" : "* ") + string.Join(" ", q.name.Split(new[] { ' ', '_' }).Take(2)).TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9', ','); made.TryGetValue(kin, out var had); made[kin] = (had.bytes + b, had.n + 1); if (q.isReadable) twice += b; continue; }
            if (o is UnityEngine.Object && !(o is MonoBehaviour)) continue; long size;
            if (o is string s) size = 22 + s.Length * 2;
            else if (o is Array a) { var e = t.GetElementType(); size = 16 + a.LongLength * Size(e); if (!Plain(e) || e == typeof(string)) foreach (var x in a) if (x != null) Lead(x, owner); }
            else { size = 16; foreach (var f in Fields(t)) { size += f.FieldType.IsPointer ? 8 : Size(f.FieldType); if (!Plain(f.FieldType) || f.FieldType == typeof(string)) { var v = f.GetValue(o); if (v != null) Lead(v, owner); } } }
            by.TryGetValue(owner, out var sum); by[owner] = (sum.bytes + size, sum.n + 1); all += size;
        }
        void Lead(object x, string owner) { var t = x.GetType(); if (!t.IsValueType) { Root(x, owner); return; } foreach (var f in Fields(t)) if (!Plain(f.FieldType) || f.FieldType == typeof(string)) { var v = f.GetValue(x); if (v != null) Lead(v, owner); } }
        Console.WriteLine($"heap: {all / 1048576.0:0.0} MB in {seen.Count} things; meshes: {corners} corners, {mesh / 1048576.0:0.0} MB for drawing, {twice / 1048576.0:0.0} MB more for reading; {lost} are destroyed but still known to somebody"); foreach (var part in new[] { by, made }) { if (part == made) Console.WriteLine("meshes by name (*: only for drawing):"); foreach (var kv in part.OrderByDescending(k => k.Value.bytes).Take(most)) Console.WriteLine($"  {kv.Value.bytes / 1024.0,9:0} KB {kv.Value.n,7} {kv.Key}"); }
    }
}
