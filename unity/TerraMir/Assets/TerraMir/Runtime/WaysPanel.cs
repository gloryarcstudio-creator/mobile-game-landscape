// Step U851: the light cells also for decorations, bridges and stairs, and a bridge or a stair by one touch: the finger had to be drawn from cell to cell, and
// where that would do had to be guessed.
using System.Collections.Generic;
using TerraMir.Core;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        readonly HashSet<int> farShore = new HashSet<int>(); int farFrom = -1;

        // which cells are asked about now
        void Rooms()
        {
            int from = View.Decor.Lifted;
            if (Placing) sites.Room(placeKind, placeMove, Rig);
            else if (from >= 0) { int t = View.Decor.LiftedT; sites.Room("lifted " + t + " " + from, c => View.Decor.Spot(c, t, from) == "", Rig, Decor.Shore(t)); }
            else if (buildMode && decorKind != null && View.Decor.Kinds.TryGetValue(decorKind, out var d)) { int t = d.t; sites.Room("decor " + t, c => View.Decor.Spot(c, t) == "", Rig, Decor.Shore(t)); }
            else if (buildMode && bridgeMode)
            {
                int at = brStroke ? View.Land.Idx(brAi, brAj) : -1;      // while a finger leads a bridge: where it can end
                if (at >= 0) { if (farFrom != at) { farFrom = at; farShore.Clear(); farShore.Add(at); foreach (var r in View.Bridges.From(brAi, brAj)) farShore.Add(View.Bridges.End(r.Br)); } sites.Room("bridge from " + at, farShore.Contains, Rig); }
                else { farFrom = -1; sites.Room("bridge", c => View.Bridges.From(c % View.Land.W, c / View.Land.W).Count > 0, Rig); }
            }
            else if (buildMode && stairMode) sites.Room("stair", c => View.Stairs.From(c % View.Land.W, c / View.Land.W).Count > 0, Rig);
            else sites.Room(null, (Building)null, Rig);
        }

        // the light cell beside the finger, when it is not on one
        void Lit(ref int i, ref int j) { int c = sites == null ? -1 : sites.RoomNear(i + .5, j + .5, 1.5); if (c >= 0) { i = c % View.Land.W; j = c / View.Land.W; } }

        // the shortest bridge, the lowest stair from the touched cell; another one is drawn with the finger
        bool TapBridge() { var a = View.Bridges.From(brAi, brAj); if (a.Count == 0) return false; ShowBridge(a[0]); SoundView.Now?.Sounds.Tap(); return true; }
        bool TapStair() { var a = View.Stairs.From(stAi, stAj); if (a.Count == 0) return false; ShowStair(a[0]); SoundView.Now?.Sounds.Tap(); return true; }
    }
}
