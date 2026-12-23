// Step U721: what of the valley's life is under the finger. The page knows only the residents, the children and the dogs; here a touch on any animal or happening of
// the notebook of sightings is answered with a card. The game has no list of them all, so one whole frame is watched (Runtime/Draws): everything that is drawn for
// an entry of the notebook is measured against the finger. While its card is open it is watched on, so that the camera can go with it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SightTouch
    {
        public const double REACH = 20, WIDE = .45, MOST = 46;   // dp round the middle of a small thing, of a large one so much of its half more, but no more than this
        public const double BESIDE = .55;                        // where a building is near the finger as well, the thing has to be nearer than this part of its reach
        public const double LEAP = 1.6, AWAY = 2.5;              // how far it can get from one frame to the next, and how long it may be out of sight before it is gone
        const double HELD = 2;                                   // a finger that lies longer is no tap
        // what lies over a whole shore or meadow, falls from the sky, or belongs to a building with a card of its own
        static readonly HashSet<string> NOTHING = new HashSet<string>
        {
            "prb377", "lum482", "glowsea236", "knr486", "dew232", "sunrain231", "hail104", "pyl288", "fluff229", "mist", "windmill", "waterwheel", "bell", "smith",
        };

        readonly Notebook book; readonly bool[] none;
        public Func<double, double, double, double[]> OnGlass;   // a place on the screen in dp and how many dp a metre is there, 0: behind the camera
        public Func<double, double, double, bool> Clear = (x, y, z) => true;   // nothing stands before it
        public Action<bool> Answer;                              // after a tap: whether something was there, it is K then

        sealed class Spot
        {
            public int K = -1; public double X, Y, Z, Size, Gone; double near, nx, ny, nz, ns;
            public void Begin() { near = LEAP * LEAP; ns = -1; }
            public void Meet(double x, double y, double z, double size)
            {
                double d = (x - X) * (x - X) + (y - Y) * (y - Y) + (z - Z) * (z - Z); if (d < near) { near = d; nx = x; ny = y; nz = z; ns = size; }
            }
            public void End(double dt) { if (K < 0) return; if (ns < 0) { Gone += dt; return; } X = nx; Y = ny; Z = nz; Size = ns; Gone = 0; }
        }
        Spot open = new Spot(), under = new Spot();              // the one whose card is open; the one the finger lies on, followed until it is lifted

        public int K => open.K;                                  // the entry whose card is open
        public double X => open.X; public double Y => open.Y; public double Z => open.Z; public double Size => open.Size;
        public double Gone => open.Gone;                         // for so long it has not been drawn
        public bool Lost => Gone > AWAY;
        public bool Looking { get; private set; }                // this frame is watched

        bool waits, asking, tapped, beside; double fx, fy, best, held;

        public SightTouch(Notebook book)
        {
            this.book = book; none = new bool[book.List.Length];
            for (int k = 0; k < none.Length; k++) none[k] = NOTHING.Contains(book.List[k].k) || Notebook.OfSky(book.List[k].k);
        }

        // the finger is put down so many dp from the left and the bottom: what is there is looked for at once, since a swallow is elsewhere when it is lifted
        public void Press(double x, double y) { waits = true; tapped = false; fx = x; fy = y; under.K = -1; held = 0; }

        // it was a tap: what lay under it is opened, now or when the frame has been looked at. near: a building is there as well
        public void Tap(bool near) { beside = near; if (waits || asking) tapped = true; else Open(); }

        void Open()
        {
            tapped = false; bool hit = under.K >= 0 && (!beside || best < BESIDE); if (hit) { var was = open; open = under; under = was; } under.K = -1; Answer?.Invoke(hit);
        }
        public void Close() { open.K = -1; open.Gone = 0; }

        // of the entries one mesh is drawn for the last is the plainest: «Олени» after «Олени на водопое»
        int Of(List<int> entries) { for (int n = entries.Count - 1; n >= 0; n--) if (!none[entries[n]]) return entries[n]; return -1; }
        public bool Cares(List<int> entries) => entries != null && (asking && Of(entries) >= 0 || open.K >= 0 && entries.Contains(open.K) || under.K >= 0 && entries.Contains(under.K));
        public bool Wants(int k) => k >= 0 && (asking && !none[k] || open.K == k || under.K == k);

        // before the views draw
        public bool Begin()
        {
            asking = waits; waits = false; if (asking) best = 1; open.Begin(); under.Begin(); return Looking = asking || open.K >= 0 || under.K >= 0;
        }

        // something drawn, by its middle and its size across; 0: not known
        public void Thing(List<int> entries, double x, double y, double z, double size)
        {
            if (open.K >= 0 && entries.Contains(open.K)) open.Meet(x, y, z, size); if (asking) Find(Of(entries), x, y, z, size); else if (under.K >= 0 && entries.Contains(under.K)) under.Meet(x, y, z, size);
        }
        public void Thing(int k, double x, double y, double z)
        {
            if (open.K == k) open.Meet(x, y, z, 0); if (asking) Find(k >= 0 && !none[k] ? k : -1, x, y, z, 0); else if (under.K == k) under.Meet(x, y, z, 0);
        }

        void Find(int k, double x, double y, double z, double size)
        {
            if (k < 0) return; var p = OnGlass(x, y, z); if (p[2] <= 0) return; double dx = p[0] - fx, dy = p[1] - fy, reach = REACH + Math.Min(size * .5 * p[2] * WIDE, MOST), s = Math.Sqrt(dx * dx + dy * dy) / reach;
            if (s >= best || !book.Reach(x, y, z) || !Clear(x, y, z)) return; best = s; under.K = k; under.X = x; under.Y = y; under.Z = z; under.Size = size; under.Gone = 0;
        }

        // after everything of the frame is drawn
        public void End(double dt)
        {
            Looking = false; open.End(dt); if (asking) { asking = false; if (tapped) Open(); return; }
            under.End(dt); if (under.K >= 0 && (held += dt) > HELD) under.K = -1;
        }

        // what the card says of an entry: the first sentence of its hint, cut where it grows long
        public const int LONG = 150;
        public static string Brief(string hint)
        {
            int n = hint.IndexOf(". ", StringComparison.Ordinal); if (n > 0) hint = hint.Substring(0, n); hint = hint.TrimEnd('.'); if (hint.Length <= LONG) return hint + ".";
            for (n = LONG; n > LONG / 3 && !(hint[n] == ',' || hint[n] == ':' || hint[n] == ';' || hint[n] == '—'); n--) { }
            if (n > LONG / 3) return hint.Substring(0, n).TrimEnd() + "…"; n = hint.LastIndexOf(' ', LONG); return hint.Substring(0, n) + "…";
        }
    }
}
