// busy=x0,z0,x1,z1: where a thing of three cells by three could stand (level ground, nothing on it), with what the scenes put there in the whole run: the fewest first
using System;
using System.Collections.Generic;
using System.Linq;
using TerraMir;
using TerraMir.Core;
using UnityEngine;

static class Busy
{
    public static bool On; static int[] box; static LandView view; static Dictionary<string, HashSet<int>> last = new(); static readonly Dictionary<int, HashSet<string>> at = new();
    static readonly string[] GROUND = { "grass", "blade", "pebble", "shell", "tuft", "flower", "bloom", "petal", "land", "sea", "cloud", "shadow", "ring", "foam", "spray", "dust", "leaf", "wave", "drift", "stone" };

    public static void Begin(LandView v, string where)
    {
        On = true; view = v; box = where.Split(',').Select(int.Parse).ToArray();
        Rec.Watch += (m, mats, n) =>
        {
            var size = m.bounds.size; if (size.x > 6 || size.z > 6 || m.V.Length < 12) return; string name = m.name; if (GROUND.Any(g => name.ToLowerInvariant().Contains(g))) return;
            for (int k = 0; k < n; k++)
            {
                var p = mats[k].MultiplyPoint3x4(m.bounds.center); TerraMath.Unwarp(p.x, -p.z, out double x, out double z); if (x < box[0] || z < box[1] || x >= box[2] || z >= box[3] || p.y > view.Land.SampleY(x, z) + 1.6) continue;
                int c = view.Land.Idx((int)x, (int)z); if (!at.TryGetValue(c, out var set)) at[c] = set = new(); if (set.Count < 60) set.Add(name);
            }
        };
    }

    public static void Show()
    {
        var land = view.Land; var L = new List<(int n, int x, int z, string who)>();
        for (int z = box[1] + 1; z < box[3] - 1; z++) for (int x = box[0] + 1; x < box[2] - 1; x++)
        {
            int c = land.Idx(x, z), h = land.Heights[c]; if (h < 2) continue; bool ok = true; var who = new HashSet<string>();
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int a = land.Idx(x + i, z + j); if (land.Heights[a] != h || land.Bld[a] != 0 || land.Path[a] != 0 || land.Obj[a] != 0 && land.Obj[a] != Flora.T_BUSH || land.Rock[a] != 0 || land.Protected[a] != 0) ok = false; if (at.TryGetValue(a, out var s)) who.UnionWith(s); }
            if (ok) L.Add((who.Count, x, z, string.Join(" ", who.Take(8))));
        }
        foreach (var q in L.OrderBy(q => q.n).Take(16)) Console.WriteLine($"free {q.x},{q.z} level {land.Heights[land.Idx(q.x, q.z)]}: {q.n} {q.who}");
    }
}
