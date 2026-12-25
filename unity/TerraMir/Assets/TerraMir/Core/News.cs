// Step U839: messages that have to wait for the one on the screen or for a sheet. What the settlement itself has to say (a building is ready, a deed is done, a new building
// can be put up) goes before the little scenes of the valley, which are many: before, they pushed it out. Of the scenes the last few are kept, and not for long, for they pass.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class News
    {
        public const int OWN = 6, SCENES = 3; public const double PASSES = 15;   // so many of each kind wait; a scene for so many seconds at most
        public const float LEAST = 2;                                            // so long a scene is read before the next message comes
        public struct Item { public string Text; public bool Bad, Scene; public float Seconds; public double At; }

        readonly List<Item> own = new List<Item>(), scenes = new List<Item>();
        public bool OwnWaits => own.Count > 0;
        public bool Any => own.Count + scenes.Count > 0;

        public void Add(Item item)
        {
            var L = item.Scene ? scenes : own; foreach (var q in L) if (q.Text == item.Text) return;
            L.Add(item); if (L.Count > (item.Scene ? SCENES : OWN)) L.RemoveAt(0);
        }

        // the next one to be said; false when nothing is left worth saying
        public bool Next(double now, out Item item)
        {
            if (own.Count > 0) { item = own[0]; own.RemoveAt(0); return true; }
            while (scenes.Count > 0) { item = scenes[0]; scenes.RemoveAt(0); if (now - item.At <= PASSES) return true; }
            item = default; return false;
        }
    }
}
