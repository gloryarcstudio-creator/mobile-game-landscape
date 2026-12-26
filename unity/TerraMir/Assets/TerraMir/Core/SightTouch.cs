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
        const double NEXT = 45, TINY = .25;                      // the next one is no farther than this; a grasshopper has to be twice as near as a hen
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
            public int K = -1; public double X, Y, Z, Size, Gone, Turn = double.NaN, Pace; double near, nx, ny, nz, ns, nt; bool put;
            public void Begin() { near = LEAP * LEAP; ns = -1; }
            public void Meet(double x, double y, double z, double size, double turn)
            {
                double d = (x - X) * (x - X) + (y - Y) * (y - Y) + (z - Z) * (z - Z); if (d < near) { near = d; nx = x; ny = y; nz = z; ns = size; nt = turn; }
            }
            public void Put(double x, double y, double z, double size, double turn) { nx = x; ny = y; nz = z; ns = size; nt = turn; put = true; }
            public void Here(int k, double x, double y, double z, double size, double turn) { K = k; X = x; Y = y; Z = z; Size = size; Turn = turn; Gone = Pace = 0; }
            public void End(double dt)
            {
                if (K < 0) return; if (ns < 0) { Gone += dt; return; } if (put) { put = false; Pace = 0; } else if (dt > 0) Pace += (Math.Min(8, Math.Sqrt((nx - X) * (nx - X) + (nz - Z) * (nz - Z)) / dt) - Pace) * (1 - Math.Exp(-3 * dt)); X = nx; Y = ny; Z = nz; Size = ns; Turn = nt; Gone = 0;
            }
        }
        Spot open = new Spot(), under = new Spot();              // the one whose card is open; the one the finger lies on, followed until it is lifted

        public int K => open.K;                                  // the entry whose card is open
        public double X => open.X; public double Y => open.Y; public double Z => open.Z; public double Size => open.Size;
        public double Turn => open.Turn; public double Pace => open.Pace;   // step U877: which way it faces, NaN: not known; how fast it goes
        public double Gone => open.Gone;                         // for so long it has not been drawn
        public bool Lost => Gone > AWAY;
        public bool Looking { get; private set; }                // this frame is watched

        // step U829: what the message on the screen tells of (Core/Tidings): the nearest of its kind to where the camera looks, and then that one as long as it is drawn
        Spot told = new Spot(); bool seek; double nearest;
        public int Told => told.K >= 0 && !seek && told.Gone <= AWAY ? told.K : -1;   // the entry, once it is known where that is
        public double ToldX => told.X; public double ToldY => told.Y; public double ToldZ => told.Z;
        public void Hear(int k) { told.K = k; told.Gone = 0; seek = k >= 0; }
        public void ShowTold() { if (Told < 0) return; var was = open; open = told; told = was; told.K = -1; }   // its card is opened

        bool waits, asking, tapped, beside; double fx, fy, best, held;

        public SightTouch(Notebook book)
        {
            this.book = book; none = new bool[book.List.Length];
            for (int k = 0; k < none.Length; k++) none[k] = NOTHING.Contains(book.List[k].k) || Notebook.OfSky(book.List[k].k);
        }

        // the finger is put down so many dp from the left and the bottom: what is there is looked for at once, since a swallow is elsewhere when it is lifted
        public void Press(double x, double y) { waits = true; other = false; tapped = false; fx = x; fy = y; under.K = -1; held = 0; }

        // it was a tap: what lay under it is opened, now or when the frame has been looked at. near: a building is there as well
        public void Tap(bool near) { beside = near; if (waits || asking) tapped = true; else Open(); }

        // step U877: on a walk: the nearest to where the camera looks of those that may be, and of another entry than the one there is; it is opened as if it had been touched
        bool other; Func<int, bool> may;
        public void Another(Func<int, bool> may) { this.may = may; other = waits = tapped = true; beside = false; under.K = -1; held = 0; }

        void Open()
        {
            tapped = false; bool hit = under.K >= 0 && (!beside || best < BESIDE); if (hit) { var was = open; open = under; under = was; } under.K = -1; Answer?.Invoke(hit);
        }
        public void Close() { open.K = -1; open.Gone = 0; }

        // of the entries one mesh is drawn for the last is the plainest: «Олени» after «Олени на водопое»
        int Of(List<int> entries) { for (int n = entries.Count - 1; n >= 0; n--) if (!none[entries[n]]) return entries[n]; return -1; }
        public bool Cares(List<int> entries) => entries != null && (asking && Of(entries) >= 0 || open.K >= 0 && entries.Contains(open.K) || under.K >= 0 && entries.Contains(under.K) || told.K >= 0 && entries.Contains(told.K));
        public bool Wants(int k) => k >= 0 && (asking && !none[k] || open.K == k || under.K == k || told.K == k);

        // before the views draw
        public bool Begin()
        {
            asking = waits; waits = false; if (asking) best = other ? NEXT * NEXT : 1; open.Begin(); under.Begin(); told.Begin(); nearest = double.MaxValue; return Looking = asking || open.K >= 0 || under.K >= 0 || told.K >= 0;
        }

        // something drawn, by its middle and its size across; 0: not known
        public void Thing(List<int> entries, double x, double y, double z, double size, double turn = double.NaN)
        {
            if (told.K >= 0 && entries.Contains(told.K)) Met(x, y, z, size, turn); if (open.K >= 0 && entries.Contains(open.K)) open.Meet(x, y, z, size, turn); if (asking) Find(Of(entries), x, y, z, size, turn); else if (under.K >= 0 && entries.Contains(under.K)) under.Meet(x, y, z, size, turn);
        }
        public void Thing(int k, double x, double y, double z)
        {
            if (told.K == k) Met(x, y, z, 0, NONE); if (open.K == k) open.Meet(x, y, z, 0, NONE); if (asking) Find(k >= 0 && !none[k] ? k : -1, x, y, z, 0, NONE); else if (under.K == k) under.Meet(x, y, z, 0, NONE);
        }

        const double NONE = double.NaN;
        void Met(double x, double y, double z, double size, double turn)
        {
            if (!seek) { told.Meet(x, y, z, size, turn); return; }
            double dx = x - book.AimX, dz = z - book.AimZ, d = dx * dx + dz * dz; if (d < nearest && book.Reach(x, y, z)) { nearest = d; told.Put(x, y, z, size, turn); }
        }

        // the children at their games and the residents at their pastimes: no mesh says what they do, and a touch on one of them opens a card of their own
        public void People() { if (open.K >= 0) Those(open.K); if (told.K >= 0) Those(told.K); }
        void Those(int k)
        {
            var s = book.List[k];
            if (s.kid > 0) { if (book.Kids != null) foreach (var h in book.Kids.List) if (h.Pk == s.kid && h.St == "play" && h.Play >= 0 && h.Grow > .01) Goes(k, h.X, h.Y + .2, h.Z, h.Rot); }
            else if (!string.IsNullOrEmpty(s.man) && book.Folk != null) foreach (var f in book.Folk.People) if (Notebook.Does(f, s.man)) Goes(k, f.X, f.Y + .3, f.Z, f.Rot);
        }
        void Goes(int k, double x, double y, double z, double turn) { if (told.K == k) Met(x, y, z, 0, turn); if (open.K == k) open.Meet(x, y, z, 0, turn); }

        void Find(int k, double x, double y, double z, double size, double turn)
        {
            if (k < 0) return;
            if (other)
            {
                double ax = x - book.AimX, az = z - book.AimZ, d = (ax * ax + az * az) * (size > 0 && size < TINY ? 4 : 1); if (k == open.K || d >= best || !may(k) || !book.Reach(x, y, z)) return; best = d; under.Here(k, x, y, z, size, turn); return;
            }
            var p = OnGlass(x, y, z); if (p[2] <= 0) return; double dx = p[0] - fx, dy = p[1] - fy, reach = REACH + Math.Min(size * .5 * p[2] * WIDE, MOST), s = Math.Sqrt(dx * dx + dy * dy) / reach;
            if (s >= best || !book.Reach(x, y, z) || !Clear(x, y, z)) return; best = s; under.Here(k, x, y, z, size, turn);
        }

        // after everything of the frame is drawn
        public void End(double dt)
        {
            Looking = false; open.End(dt); told.End(dt); if (told.Gone == 0 && nearest < double.MaxValue) seek = false; if (asking) { asking = other = false; if (tapped) Open(); return; }
            under.End(dt); if (under.K >= 0 && (held += dt) > HELD) under.K = -1;
        }

        // what the card says of an entry: the first sentence of its hint; one that grows long ends where its first thought does, as a sentence of its own (step U922: some broke off with three dots)
        public const int LONG = 150;
        public static string Brief(string hint)
        {
            int n = hint.IndexOf(". ", StringComparison.Ordinal); if (n > 0) hint = hint.Substring(0, n); hint = hint.TrimEnd('.'); if (hint.Length <= LONG) return hint + ".";
            n = hint.LastIndexOfAny(new[] { ':', ';' }, LONG); if (n < LONG / 5) { n = hint.IndexOf('—', LONG / 4); if (n > LONG) n = -1; } if (n < 0) n = hint.LastIndexOf(',', LONG);
            if (n >= LONG / 5) return hint.Substring(0, n).TrimEnd() + "."; n = hint.LastIndexOf(' ', LONG); return hint.Substring(0, n) + "…";
        }
    }
}
