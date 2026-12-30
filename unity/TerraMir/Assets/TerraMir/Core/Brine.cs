// Step U1139: which water is the sea. On the page starfish, anemones and an octopus settled in any shallows near the view, in the hippo's pond as well. The sea is what the water at the map's edge reaches, under bridges and
// piers too; a pond that the player joins to it by a ditch is sea from then on.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Brine
    {
        readonly LandShape land; readonly Func<int> ground; int at; bool[] sea; readonly Stack<int> open = new Stack<int>();
        // ground: a number that changes whenever the land was dug
        public Brine(LandShape land, Func<int> ground) { this.land = land; this.ground = ground; }

        public bool Sea(int c) { if (sea == null || at != ground()) Flood(); return sea[c]; }

        void Flood()
        {
            at = ground(); if (sea == null) sea = new bool[land.N]; else Array.Clear(sea, 0, sea.Length); int w = land.W, h = land.N / w;
            for (int i = 0; i < w; i++) { Reach(i); Reach((h - 1) * w + i); }
            for (int j = 0; j < h; j++) { Reach(j * w); Reach(j * w + w - 1); }
            while (open.Count > 0) { int c = open.Pop(), i = c % w; if (i > 0) Reach(c - 1); if (i < w - 1) Reach(c + 1); if (c >= w) Reach(c - w); if (c + w < land.N) Reach(c + w); }
        }
        void Reach(int c) { if (sea[c] || land.Heights[c] > 1) return; sea[c] = true; open.Push(c); }
    }
}
