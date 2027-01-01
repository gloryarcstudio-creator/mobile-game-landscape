// Step U839: messages that have to wait for the one on the screen or for a sheet. What the settlement itself has to say (a building is ready, a deed is done, a new building
// can be put up) goes before the little scenes of the valley, which are many: before, they pushed it out. Of the scenes the last few are kept, and not for long, for they pass.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class News
    {
        public const int OWN = 6, SCENES = 3; public const double PASSES = 15;   // so many of each kind wait; a scene for so many seconds at most
        public const float LEAST = 2;                                            // so long a scene is read before the next message comes
        public const int MANY = 2; public const float SHORT = 3;                 // step U1254: when more than so many have waited for a game to end, each of them stands no longer than this
        public struct Item { public string Text; public bool Bad, Scene, Self; public float Seconds; public double At; }      // Self: the settlement tells it by itself; such news waits for the end of a game

        readonly List<Item> own = new List<Item>(), scenes = new List<Item>(), town = new List<Item>(); bool many;
        public bool OwnWaits => own.Count + town.Count > 0;
        public bool Any => own.Count + scenes.Count + town.Count > 0;
        public int Waits => town.Count;

        public void Add(Item item)
        {
            var L = item.Self ? town : item.Scene ? scenes : own; foreach (var q in L) if (q.Text == item.Text) return;
            L.Add(item); if (L.Count > (item.Scene ? SCENES : OWN)) L.RemoveAt(0);
        }

        // step U1206: what a page has told by now is not said once more
        public void Drop(string part) { own.RemoveAll(q => q.Text.Contains(part)); town.RemoveAll(q => q.Text.Contains(part)); }

        // the next one to be said; false when nothing is left worth saying. Step U1254: while the player is in a game or looks into a place (away) the news of the settlement stay here
        public bool Next(double now, out Item item, bool away = false)
        {
            if (town.Count == 0) many = false; else if (away && town.Count > MANY) many = true;
            if (own.Count > 0) { item = own[0]; own.RemoveAt(0); return true; }
            if (town.Count > 0 && !away) { item = town[0]; town.RemoveAt(0); if (many && item.Seconds > SHORT) item.Seconds = SHORT; return true; }
            while (scenes.Count > 0 && !away) { item = scenes[0]; scenes.RemoveAt(0); if (now - item.At <= PASSES) return true; }
            item = default; return false;
        }
    }
}
