// Step U829: what a message tells of. «Лиса поймала мышь» passes over the screen, but the fox may be anywhere: here every message about an animal, a game or a
// pastime is joined to its entry in the notebook of sightings (Resources/TerraMir/tidings.json), so that Core/SightTouch can look where that is drawn right now and a
// touch on the message shows it. Messages about what is everywhere, or in the sky (rain, dew, the moon), have no entry and stay as they were.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // k: the entry's key; t: its messages, one with … at its end stands for all that begin so
    [Serializable] public sealed class Tiding { public string k; public string[] t; }
    [Serializable] public sealed class TidingSet { public Tiding[] list; }

    public sealed class Tidings
    {
        readonly Dictionary<string, int> whole = new Dictionary<string, int>();
        readonly List<KeyValuePair<string, int>> begun = new List<KeyValuePair<string, int>>();

        public Tidings(TidingSet set, Notebook book)
        {
            foreach (var one in set.list)
            {
                int k = book.Index(one.k); if (k < 0) throw new ArgumentException("tidings.json: " + one.k);
                foreach (var t in one.t) if (t.EndsWith("…", StringComparison.Ordinal)) begun.Add(new KeyValuePair<string, int>(t.Substring(0, t.Length - 1), k)); else whole.Add(t, k);
            }
        }

        // the entry a message tells of, −1: none
        public int Of(string message)
        {
            if (message == null) return -1; if (whole.TryGetValue(message, out int k)) return k;
            foreach (var b in begun) if (message.StartsWith(b.Key, StringComparison.Ordinal)) return b.Value; return -1;
        }
    }
}
